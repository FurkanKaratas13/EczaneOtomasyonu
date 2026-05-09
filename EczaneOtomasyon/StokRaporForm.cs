using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EczaneOtomasyon
{
    public partial class StokRaporForm : Form
    {
        EczaneContext db = new EczaneContext();

        public StokRaporForm()
        {
            InitializeComponent();
            FormuAyarla();
        }

        DataGridView grid;
        Label lblToplamIlac, lblKritikStok, lblStokYok, lblToplamDeger;

        private void FormuAyarla()
        {
            this.Text = "Stok Raporu";
            this.Size = new Size(1050, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            // Başlık paneli
            Panel pnlBaslik = new Panel();
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Height = 60;
            pnlBaslik.BackColor = Color.FromArgb(40, 167, 69);

            Label lblBaslik = new Label();
            lblBaslik.Text = "📦 Stok Raporu";
            lblBaslik.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.AutoSize = true;
            pnlBaslik.Controls.Add(lblBaslik);

            // Özet kartlar paneli
            Panel pnlKartlar = new Panel();
            pnlKartlar.Dock = DockStyle.Top;
            pnlKartlar.Height = 110;
            pnlKartlar.BackColor = Color.FromArgb(245, 247, 250);
            pnlKartlar.Padding = new Padding(10);

            lblToplamIlac = OzetKartOlustur(pnlKartlar, "Toplam İlaç", "0", 20, Color.FromArgb(0, 123, 255));
            lblKritikStok = OzetKartOlustur(pnlKartlar, "Kritik Stok", "0", 220, Color.FromArgb(255, 140, 0));
            lblStokYok = OzetKartOlustur(pnlKartlar, "Stok Yok", "0", 420, Color.FromArgb(220, 53, 69));
            lblToplamDeger = OzetKartOlustur(pnlKartlar, "Toplam Stok Değeri", "₺0", 620, Color.FromArgb(40, 167, 69));

            // Filtre paneli
            Panel pnlFiltre = new Panel();
            pnlFiltre.Dock = DockStyle.Top;
            pnlFiltre.Height = 50;
            pnlFiltre.BackColor = Color.White;

            Label lblFiltre = new Label();
            lblFiltre.Text = "Filtre:";
            lblFiltre.Location = new Point(15, 15);
            lblFiltre.AutoSize = true;
            lblFiltre.ForeColor = Color.FromArgb(60, 60, 60);

            Button btnTumu = new Button();
            btnTumu.Text = "Tümü";
            btnTumu.Location = new Point(60, 10);
            btnTumu.Size = new Size(80, 30);
            btnTumu.BackColor = Color.FromArgb(0, 123, 255);
            btnTumu.ForeColor = Color.White;
            btnTumu.FlatStyle = FlatStyle.Flat;
            btnTumu.FlatAppearance.BorderSize = 0;
            btnTumu.Cursor = Cursors.Hand;
            btnTumu.Click += (s, e) => RaporuYukle("tumu");

            Button btnKritik = new Button();
            btnKritik.Text = "Kritik Stok (≤10)";
            btnKritik.Location = new Point(150, 10);
            btnKritik.Size = new Size(130, 30);
            btnKritik.BackColor = Color.FromArgb(255, 140, 0);
            btnKritik.ForeColor = Color.White;
            btnKritik.FlatStyle = FlatStyle.Flat;
            btnKritik.FlatAppearance.BorderSize = 0;
            btnKritik.Cursor = Cursors.Hand;
            btnKritik.Click += (s, e) => RaporuYukle("kritik");

            Button btnStokYok = new Button();
            btnStokYok.Text = "Stok Yok";
            btnStokYok.Location = new Point(290, 10);
            btnStokYok.Size = new Size(100, 30);
            btnStokYok.BackColor = Color.FromArgb(220, 53, 69);
            btnStokYok.ForeColor = Color.White;
            btnStokYok.FlatStyle = FlatStyle.Flat;
            btnStokYok.FlatAppearance.BorderSize = 0;
            btnStokYok.Cursor = Cursors.Hand;
            btnStokYok.Click += (s, e) => RaporuYukle("stokyok");

            Button btnYenile = new Button();
            btnYenile.Text = "🔄 Yenile";
            btnYenile.Location = new Point(400, 10);
            btnYenile.Size = new Size(90, 30);
            btnYenile.BackColor = Color.FromArgb(108, 117, 125);
            btnYenile.ForeColor = Color.White;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.Click += (s, e) => { db = new EczaneContext(); RaporuYukle("tumu"); };

            pnlFiltre.Controls.Add(lblFiltre);
            pnlFiltre.Controls.Add(btnTumu);
            pnlFiltre.Controls.Add(btnKritik);
            pnlFiltre.Controls.Add(btnStokYok);
            pnlFiltre.Controls.Add(btnYenile);

            // Grid
            Panel pnlGrid = new Panel();
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Padding = new Padding(10);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Font = new Font("Segoe UI", 9.5f);
            grid.RowTemplate.Height = 36;
            grid.GridColor = Color.FromArgb(230, 230, 230);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 167, 69);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            grid.ColumnHeadersHeight = 40;
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, 167, 69);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            grid.CellFormatting += Grid_CellFormatting;

            pnlGrid.Controls.Add(grid);

            this.Controls.Add(pnlGrid);
            this.Controls.Add(pnlFiltre);
            this.Controls.Add(pnlKartlar);
            this.Controls.Add(pnlBaslik);

            this.Load += (s, e) => RaporuYukle("tumu");
        }

        private Label OzetKartOlustur(Panel parent, string baslik, string deger, int x, Color renk)
        {
            Panel kart = new Panel();
            kart.Location = new Point(x, 10);
            kart.Size = new Size(185, 80);
            kart.BackColor = Color.White;

            Panel serit = new Panel();
            serit.Size = new Size(6, 80);
            serit.Location = new Point(0, 0);
            serit.BackColor = renk;

            Label lblBaslik = new Label();
            lblBaslik.Text = baslik;
            lblBaslik.Font = new Font("Segoe UI", 8.5f);
            lblBaslik.ForeColor = Color.Gray;
            lblBaslik.Location = new Point(15, 15);
            lblBaslik.AutoSize = true;

            Label lblDeger = new Label();
            lblDeger.Text = deger;
            lblDeger.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
            lblDeger.ForeColor = renk;
            lblDeger.Location = new Point(15, 35);
            lblDeger.AutoSize = true;

            kart.Controls.Add(serit);
            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(lblDeger);
            parent.Controls.Add(kart);

            return lblDeger;
        }

        private void RaporuYukle(string filtre)
        {
            grid.Columns.Clear();
            grid.Rows.Clear();

            // ✅ DÜZELTME: db field yerine yerel using bloğu
            using (var raporDb = DbHelper.Yeni())
            {
                var ilaclar = raporDb.Ilaclar.Include("Kategori").ToList();

                // Özet kartları güncelle
                lblToplamIlac.Text = ilaclar.Count.ToString();
                lblKritikStok.Text = ilaclar.Count(x => x.StokAdedi > 0 && x.StokAdedi <= 10).ToString();
                lblStokYok.Text = ilaclar.Count(x => x.StokAdedi <= 0).ToString();
                decimal toplamDeger = ilaclar.Sum(x => x.Fiyat * x.StokAdedi);
                lblToplamDeger.Text = "₺" + toplamDeger.ToString("N0");

                // Filtreye göre listele
                switch (filtre)
                {
                    case "kritik":
                        ilaclar = ilaclar.Where(x => x.StokAdedi > 0 && x.StokAdedi <= 10).ToList();
                        break;
                    case "stokyok":
                        ilaclar = ilaclar.Where(x => x.StokAdedi <= 0).ToList();
                        break;
                }

                grid.Columns.Add("IlacAdi", "İlaç Adı");
                grid.Columns.Add("Kategori", "Kategori");
                grid.Columns.Add("Barkod", "Barkod");
                grid.Columns.Add("StokAdedi", "Stok");
                grid.Columns.Add("Fiyat", "Fiyat (₺)");
                grid.Columns.Add("StokDegeri", "Stok Değeri");
                grid.Columns.Add("Durum", "Durum");

                grid.Columns["IlacAdi"].Width = 220;
                grid.Columns["Kategori"].Width = 130;
                grid.Columns["Barkod"].Width = 110;
                grid.Columns["StokAdedi"].Width = 70;
                grid.Columns["Fiyat"].Width = 90;
                grid.Columns["StokDegeri"].Width = 110;
                grid.Columns["Durum"].Width = 100;

                foreach (var ilac in ilaclar.OrderBy(x => x.StokAdedi))
                {
                    string durum = ilac.StokAdedi <= 0 ? "Stok Yok" :
                                   ilac.StokAdedi <= 10 ? "Kritik" : "Normal";
                    string kategori = ilac.Kategori != null ? ilac.Kategori.KategoriAdi : "-";

                    grid.Rows.Add(
                        ilac.IlacAdi,
                        kategori,
                        ilac.Barkod ?? "-",
                        ilac.StokAdedi,
                        "₺" + ilac.Fiyat.ToString("N2"),
                        "₺" + (ilac.Fiyat * ilac.StokAdedi).ToString("N2"),
                        durum
                    );
                }
            }
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (grid.Columns[e.ColumnIndex].Name == "Durum")
            {
                string deger = e.Value?.ToString();
                if (deger == "Stok Yok")
                {
                    e.CellStyle.BackColor = Color.FromArgb(220, 53, 69);
                    e.CellStyle.ForeColor = Color.White;
                }
                else if (deger == "Kritik")
                {
                    e.CellStyle.BackColor = Color.FromArgb(255, 140, 0);
                    e.CellStyle.ForeColor = Color.White;
                }
                else
                {
                    e.CellStyle.BackColor = Color.FromArgb(40, 167, 69);
                    e.CellStyle.ForeColor = Color.White;
                }
            }
        }
    }
}