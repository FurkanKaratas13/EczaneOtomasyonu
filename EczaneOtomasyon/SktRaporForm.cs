using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EczaneOtomasyon
{
    public partial class SktRaporForm : Form
    {
        EczaneContext db = new EczaneContext();

        public SktRaporForm()
        {
            InitializeComponent();
            FormuAyarla();
        }

        DataGridView grid;
        Label lblToplamIlac, lblBuAy, lblGecmis, lblYakinda;

        private void FormuAyarla()
        {
            this.Text = "Son Kullanma Tarihi Raporu";
            this.Size = new Size(1050, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            // Başlık paneli
            Panel pnlBaslik = new Panel();
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Height = 60;
            pnlBaslik.BackColor = Color.FromArgb(111, 66, 193);

            Label lblBaslik = new Label();
            lblBaslik.Text = "📅 Son Kullanma Tarihi Raporu";
            lblBaslik.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.AutoSize = true;
            pnlBaslik.Controls.Add(lblBaslik);

            // Özet kartlar
            Panel pnlKartlar = new Panel();
            pnlKartlar.Dock = DockStyle.Top;
            pnlKartlar.Height = 110;
            pnlKartlar.BackColor = Color.FromArgb(245, 247, 250);

            lblToplamIlac = OzetKartOlustur(pnlKartlar, "SKT Tanımlı İlaç", "0", 20, Color.FromArgb(0, 123, 255));
            lblGecmis = OzetKartOlustur(pnlKartlar, "Tarihi Geçmiş", "0", 220, Color.FromArgb(220, 53, 69));
            lblBuAy = OzetKartOlustur(pnlKartlar, "Bu Ay Dolacak", "0", 420, Color.FromArgb(255, 140, 0));
            lblYakinda = OzetKartOlustur(pnlKartlar, "3 Ay İçinde Dolacak", "0", 620, Color.FromArgb(111, 66, 193));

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

            Button btnGecmis = new Button();
            btnGecmis.Text = "Tarihi Geçmiş";
            btnGecmis.Location = new Point(150, 10);
            btnGecmis.Size = new Size(120, 30);
            btnGecmis.BackColor = Color.FromArgb(220, 53, 69);
            btnGecmis.ForeColor = Color.White;
            btnGecmis.FlatStyle = FlatStyle.Flat;
            btnGecmis.FlatAppearance.BorderSize = 0;
            btnGecmis.Cursor = Cursors.Hand;
            btnGecmis.Click += (s, e) => RaporuYukle("gecmis");

            Button btnBuAy = new Button();
            btnBuAy.Text = "Bu Ay Dolacak";
            btnBuAy.Location = new Point(280, 10);
            btnBuAy.Size = new Size(120, 30);
            btnBuAy.BackColor = Color.FromArgb(255, 140, 0);
            btnBuAy.ForeColor = Color.White;
            btnBuAy.FlatStyle = FlatStyle.Flat;
            btnBuAy.FlatAppearance.BorderSize = 0;
            btnBuAy.Cursor = Cursors.Hand;
            btnBuAy.Click += (s, e) => RaporuYukle("buay");

            Button btn3Ay = new Button();
            btn3Ay.Text = "3 Ay İçinde";
            btn3Ay.Location = new Point(410, 10);
            btn3Ay.Size = new Size(110, 30);
            btn3Ay.BackColor = Color.FromArgb(111, 66, 193);
            btn3Ay.ForeColor = Color.White;
            btn3Ay.FlatStyle = FlatStyle.Flat;
            btn3Ay.FlatAppearance.BorderSize = 0;
            btn3Ay.Cursor = Cursors.Hand;
            btn3Ay.Click += (s, e) => RaporuYukle("3ay");

            Button btnYenile = new Button();
            btnYenile.Text = "🔄 Yenile";
            btnYenile.Location = new Point(530, 10);
            btnYenile.Size = new Size(90, 30);
            btnYenile.BackColor = Color.FromArgb(108, 117, 125);
            btnYenile.ForeColor = Color.White;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.Click += (s, e) => { db = new EczaneContext(); RaporuYukle("tumu"); };

            pnlFiltre.Controls.Add(lblFiltre);
            pnlFiltre.Controls.Add(btnTumu);
            pnlFiltre.Controls.Add(btnGecmis);
            pnlFiltre.Controls.Add(btnBuAy);
            pnlFiltre.Controls.Add(btn3Ay);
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
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(111, 66, 193);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            grid.ColumnHeadersHeight = 40;
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(111, 66, 193);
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

            // ✅ DÜZELTME: using bloğu ile db yönetimi
            using (var raporDb = DbHelper.Yeni())
            {
                DateTime bugun = DateTime.Today;
                DateTime buAySonu = new DateTime(bugun.Year, bugun.Month,
                    DateTime.DaysInMonth(bugun.Year, bugun.Month));
                DateTime uc_ay = bugun.AddMonths(3);

                var ilaclar = raporDb.Ilaclar.Include("Kategori")
                    .Where(x => x.SonKullanmaTarihi != null)
                    .ToList();

                // Özet kartları güncelle
                lblToplamIlac.Text = ilaclar.Count.ToString();
                lblGecmis.Text = ilaclar.Count(x => x.SonKullanmaTarihi.Value < bugun).ToString();
                lblBuAy.Text = ilaclar.Count(x => x.SonKullanmaTarihi.Value >= bugun
                    && x.SonKullanmaTarihi.Value <= buAySonu).ToString();
                lblYakinda.Text = ilaclar.Count(x => x.SonKullanmaTarihi.Value >= bugun
                    && x.SonKullanmaTarihi.Value <= uc_ay).ToString();

                // Filtreye göre
                switch (filtre)
                {
                    case "gecmis":
                        ilaclar = ilaclar.Where(x => x.SonKullanmaTarihi.Value < bugun).ToList();
                        break;
                    case "buay":
                        ilaclar = ilaclar.Where(x => x.SonKullanmaTarihi.Value >= bugun
                            && x.SonKullanmaTarihi.Value <= buAySonu).ToList();
                        break;
                    case "3ay":
                        ilaclar = ilaclar.Where(x => x.SonKullanmaTarihi.Value >= bugun
                            && x.SonKullanmaTarihi.Value <= uc_ay).ToList();
                        break;
                }

                grid.Columns.Add("IlacAdi", "İlaç Adı");
                grid.Columns.Add("Kategori", "Kategori");
                grid.Columns.Add("Barkod", "Barkod");
                grid.Columns.Add("StokAdedi", "Stok");
                grid.Columns.Add("SKT", "Son Kullanma Tarihi");
                grid.Columns.Add("KalanGun", "Kalan Gün");
                grid.Columns.Add("Durum", "Durum");

                grid.Columns["IlacAdi"].Width = 220;
                grid.Columns["Kategori"].Width = 130;
                grid.Columns["Barkod"].Width = 110;
                grid.Columns["StokAdedi"].Width = 70;
                grid.Columns["SKT"].Width = 140;
                grid.Columns["KalanGun"].Width = 100;
                grid.Columns["Durum"].Width = 120;

                foreach (var ilac in ilaclar.OrderBy(x => x.SonKullanmaTarihi))
                {
                    int kalanGun = (ilac.SonKullanmaTarihi.Value - bugun).Days;
                    string durum = kalanGun < 0 ? "Tarihi Geçmiş" :
                                   kalanGun == 0 ? "Bugün Doluyor" :
                                   kalanGun <= 30 ? "Bu Ay Dolacak" :
                                   kalanGun <= 90 ? "Yakında Dolacak" : "Normal";
                    string kategori = ilac.Kategori != null ? ilac.Kategori.KategoriAdi : "-";

                    grid.Rows.Add(
                        ilac.IlacAdi,
                        kategori,
                        ilac.Barkod ?? "-",
                        ilac.StokAdedi,
                        ilac.SonKullanmaTarihi.Value.ToString("dd.MM.yyyy"),
                        kalanGun < 0 ? "Geçti" : kalanGun + " gün",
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
                switch (deger)
                {
                    case "Tarihi Geçmiş":
                        e.CellStyle.BackColor = Color.FromArgb(220, 53, 69);
                        e.CellStyle.ForeColor = Color.White;
                        break;
                    case "Bugün Doluyor":
                        e.CellStyle.BackColor = Color.FromArgb(220, 53, 69);
                        e.CellStyle.ForeColor = Color.White;
                        break;
                    case "Bu Ay Dolacak":
                        e.CellStyle.BackColor = Color.FromArgb(255, 140, 0);
                        e.CellStyle.ForeColor = Color.White;
                        break;
                    case "Yakında Dolacak":
                        e.CellStyle.BackColor = Color.FromArgb(111, 66, 193);
                        e.CellStyle.ForeColor = Color.White;
                        break;
                    default:
                        e.CellStyle.BackColor = Color.FromArgb(40, 167, 69);
                        e.CellStyle.ForeColor = Color.White;
                        break;
                }
            }
        }
    }
}