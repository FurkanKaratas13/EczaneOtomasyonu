using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EczaneOtomasyon
{
    public partial class SatisForm : Form
    {
        EczaneContext db = new EczaneContext();
        List<SatisKalemi> sepet = new List<SatisKalemi>();

        public SatisForm()
        {
            InitializeComponent();
            FormuAyarla();
        }

        public class SatisKalemi
        {
            public int IlacId { get; set; }
            public string IlacAdi { get; set; }
            public int Adet { get; set; }
            public decimal BirimFiyat { get; set; }
            public decimal Toplam => Adet * BirimFiyat;
        }

        DataGridView gridIlaclar, gridSepet;
        TextBox txtIlacAra;
        Label lblToplamTutar, lblSepetBilgi;
        TextBox txtNotlar;

        private void FormuAyarla()
        {
            this.Text = "Satış İşlemi";
            this.Size = new Size(1150, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            // Başlık paneli
            Panel pnlBaslik = new Panel();
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Height = 60;
            pnlBaslik.BackColor = Color.FromArgb(255, 140, 0);

            Label lblBaslik = new Label();
            lblBaslik.Text = "🛒 Satış İşlemi";
            lblBaslik.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.AutoSize = true;

            Label lblTarih = new Label();
            lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy  HH:mm");
            lblTarih.Font = new Font("Segoe UI", 10f);
            lblTarih.ForeColor = Color.FromArgb(255, 220, 180);
            lblTarih.Location = new Point(900, 20);
            lblTarih.AutoSize = true;

            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblTarih);

            // Ana içerik paneli
            Panel pnlIcerik = new Panel();
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Padding = new Padding(10);

            // SOL PANEL
            Panel pnlSol = new Panel();
            pnlSol.Width = 520;
            pnlSol.Dock = DockStyle.Left;
            pnlSol.Padding = new Padding(5);
            pnlSol.BackColor = Color.White;

            Label lblIlaclar = new Label();
            lblIlaclar.Text = "📦 Mevcut İlaçlar";
            lblIlaclar.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblIlaclar.ForeColor = Color.FromArgb(50, 50, 50);
            lblIlaclar.Location = new Point(10, 10);
            lblIlaclar.AutoSize = true;

            txtIlacAra = new TextBox();
            txtIlacAra.Location = new Point(10, 40);
            txtIlacAra.Size = new Size(490, 28);
            txtIlacAra.Font = new Font("Segoe UI", 10f);
            txtIlacAra.BorderStyle = BorderStyle.FixedSingle;
            txtIlacAra.Text = "İlaç ara...";
            txtIlacAra.ForeColor = Color.Gray;
            txtIlacAra.GotFocus += (s, e) => {
                if (txtIlacAra.Text == "İlaç ara...")
                {
                    txtIlacAra.Text = "";
                    txtIlacAra.ForeColor = Color.Black;
                }
            };
            txtIlacAra.LostFocus += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtIlacAra.Text))
                {
                    txtIlacAra.Text = "İlaç ara...";
                    txtIlacAra.ForeColor = Color.Gray;
                }
            };
            txtIlacAra.TextChanged += TxtIlacAra_TextChanged;

            gridIlaclar = new DataGridView();
            gridIlaclar.Location = new Point(10, 78);
            gridIlaclar.Size = new Size(490, 480);
            gridIlaclar.BackgroundColor = Color.White;
            gridIlaclar.BorderStyle = BorderStyle.None;
            gridIlaclar.RowHeadersVisible = false;
            gridIlaclar.AllowUserToAddRows = false;
            gridIlaclar.ReadOnly = true;
            gridIlaclar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridIlaclar.MultiSelect = false;
            gridIlaclar.Font = new Font("Segoe UI", 9.5f);
            gridIlaclar.RowTemplate.Height = 34;
            gridIlaclar.GridColor = Color.FromArgb(230, 230, 230);
            gridIlaclar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridIlaclar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 140, 0);
            gridIlaclar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridIlaclar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            gridIlaclar.ColumnHeadersHeight = 38;
            gridIlaclar.EnableHeadersVisualStyles = false;
            gridIlaclar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 200, 100);
            gridIlaclar.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridIlaclar.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            gridIlaclar.CellDoubleClick += GridIlaclar_CellDoubleClick;

            Button btnSepeteEkle = new Button();
            btnSepeteEkle.Text = "➕ Sepete Ekle (Çift Tıkla veya bu butonu kullan)";
            btnSepeteEkle.Location = new Point(10, 568);
            btnSepeteEkle.Size = new Size(490, 36);
            btnSepeteEkle.BackColor = Color.FromArgb(255, 140, 0);
            btnSepeteEkle.ForeColor = Color.White;
            btnSepeteEkle.FlatStyle = FlatStyle.Flat;
            btnSepeteEkle.FlatAppearance.BorderSize = 0;
            btnSepeteEkle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnSepeteEkle.Cursor = Cursors.Hand;
            btnSepeteEkle.Click += BtnSepeteEkle_Click;

            pnlSol.Controls.Add(lblIlaclar);
            pnlSol.Controls.Add(txtIlacAra);
            pnlSol.Controls.Add(gridIlaclar);
            pnlSol.Controls.Add(btnSepeteEkle);

            // SAĞ PANEL
            Panel pnlSag = new Panel();
            pnlSag.Dock = DockStyle.Fill;
            pnlSag.Padding = new Padding(10, 5, 5, 5);
            pnlSag.BackColor = Color.FromArgb(245, 247, 250);

            Label lblSepet = new Label();
            lblSepet.Text = "🛒 Sepet";
            lblSepet.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblSepet.ForeColor = Color.FromArgb(50, 50, 50);
            lblSepet.Location = new Point(10, 10);
            lblSepet.AutoSize = true;

            lblSepetBilgi = new Label();
            lblSepetBilgi.Text = "Sepet boş";
            lblSepetBilgi.Font = new Font("Segoe UI", 9f);
            lblSepetBilgi.ForeColor = Color.Gray;
            lblSepetBilgi.Location = new Point(120, 13);
            lblSepetBilgi.AutoSize = true;

            gridSepet = new DataGridView();
            gridSepet.Location = new Point(10, 40);
            gridSepet.Size = new Size(580, 330);
            gridSepet.BackgroundColor = Color.White;
            gridSepet.BorderStyle = BorderStyle.None;
            gridSepet.RowHeadersVisible = false;
            gridSepet.AllowUserToAddRows = false;
            gridSepet.ReadOnly = true;
            gridSepet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridSepet.MultiSelect = false;
            gridSepet.Font = new Font("Segoe UI", 9.5f);
            gridSepet.RowTemplate.Height = 34;
            gridSepet.GridColor = Color.FromArgb(230, 230, 230);
            gridSepet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridSepet.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 58, 64);
            gridSepet.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridSepet.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            gridSepet.ColumnHeadersHeight = 38;
            gridSepet.EnableHeadersVisualStyles = false;
            gridSepet.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 53, 69);
            gridSepet.DefaultCellStyle.SelectionForeColor = Color.White;
            gridSepet.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            // Sepet butonları — Artır, Azalt, Sil, Temizle
            Button btnArtir = new Button();
            btnArtir.Text = "➕ Adet Artır";
            btnArtir.Location = new Point(10, 380);
            btnArtir.Size = new Size(130, 34);
            btnArtir.BackColor = Color.FromArgb(40, 167, 69);
            btnArtir.ForeColor = Color.White;
            btnArtir.FlatStyle = FlatStyle.Flat;
            btnArtir.FlatAppearance.BorderSize = 0;
            btnArtir.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnArtir.Cursor = Cursors.Hand;
            btnArtir.Click += BtnArtir_Click;

            Button btnCikar = new Button();
            btnCikar.Text = "➖ Adet Azalt";
            btnCikar.Location = new Point(150, 380);
            btnCikar.Size = new Size(130, 34);
            btnCikar.BackColor = Color.FromArgb(108, 117, 125);
            btnCikar.ForeColor = Color.White;
            btnCikar.FlatStyle = FlatStyle.Flat;
            btnCikar.FlatAppearance.BorderSize = 0;
            btnCikar.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnCikar.Cursor = Cursors.Hand;
            btnCikar.Click += BtnCikar_Click;

            Button btnSepetSil = new Button();
            btnSepetSil.Text = "🗑 Kalemi Sil";
            btnSepetSil.Location = new Point(290, 380);
            btnSepetSil.Size = new Size(130, 34);
            btnSepetSil.BackColor = Color.FromArgb(220, 53, 69);
            btnSepetSil.ForeColor = Color.White;
            btnSepetSil.FlatStyle = FlatStyle.Flat;
            btnSepetSil.FlatAppearance.BorderSize = 0;
            btnSepetSil.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnSepetSil.Cursor = Cursors.Hand;
            btnSepetSil.Click += BtnSepetSil_Click;

            Button btnSepetTemizle = new Button();
            btnSepetTemizle.Text = "🔄 Sepeti Temizle";
            btnSepetTemizle.Location = new Point(430, 380);
            btnSepetTemizle.Size = new Size(150, 34);
            btnSepetTemizle.BackColor = Color.FromArgb(108, 117, 125);
            btnSepetTemizle.ForeColor = Color.White;
            btnSepetTemizle.FlatStyle = FlatStyle.Flat;
            btnSepetTemizle.FlatAppearance.BorderSize = 0;
            btnSepetTemizle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnSepetTemizle.Cursor = Cursors.Hand;
            btnSepetTemizle.Click += BtnSepetTemizle_Click;

            // Notlar
            Label lblNotlar = new Label();
            lblNotlar.Text = "Notlar:";
            lblNotlar.Location = new Point(10, 428);
            lblNotlar.AutoSize = true;
            lblNotlar.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblNotlar.ForeColor = Color.FromArgb(60, 60, 60);

            txtNotlar = new TextBox();
            txtNotlar.Location = new Point(10, 450);
            txtNotlar.Size = new Size(580, 55);
            txtNotlar.Multiline = true;
            txtNotlar.Font = new Font("Segoe UI", 9.5f);
            txtNotlar.BorderStyle = BorderStyle.FixedSingle;

            // Toplam tutar paneli
            Panel pnlToplam = new Panel();
            pnlToplam.Location = new Point(10, 515);
            pnlToplam.Size = new Size(580, 55);
            pnlToplam.BackColor = Color.FromArgb(40, 167, 69);

            lblToplamTutar = new Label();
            lblToplamTutar.Text = "TOPLAM: ₺0,00";
            lblToplamTutar.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            lblToplamTutar.ForeColor = Color.White;
            lblToplamTutar.Location = new Point(15, 12);
            lblToplamTutar.AutoSize = true;
            pnlToplam.Controls.Add(lblToplamTutar);

            // Satışı tamamla butonu
            Button btnTamamla = new Button();
            btnTamamla.Text = "✅ Satışı Tamamla";
            btnTamamla.Location = new Point(10, 580);
            btnTamamla.Size = new Size(580, 45);
            btnTamamla.BackColor = Color.FromArgb(0, 123, 255);
            btnTamamla.ForeColor = Color.White;
            btnTamamla.FlatStyle = FlatStyle.Flat;
            btnTamamla.FlatAppearance.BorderSize = 0;
            btnTamamla.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            btnTamamla.Cursor = Cursors.Hand;
            btnTamamla.Click += BtnTamamla_Click;

            pnlSag.Controls.Add(lblSepet);
            pnlSag.Controls.Add(lblSepetBilgi);
            pnlSag.Controls.Add(gridSepet);
            pnlSag.Controls.Add(btnArtir);
            pnlSag.Controls.Add(btnCikar);
            pnlSag.Controls.Add(btnSepetSil);
            pnlSag.Controls.Add(btnSepetTemizle);
            pnlSag.Controls.Add(lblNotlar);
            pnlSag.Controls.Add(txtNotlar);
            pnlSag.Controls.Add(pnlToplam);
            pnlSag.Controls.Add(btnTamamla);

            pnlIcerik.Controls.Add(pnlSag);
            pnlIcerik.Controls.Add(pnlSol);

            this.Controls.Add(pnlIcerik);
            this.Controls.Add(pnlBaslik);

            this.Load += SatisForm_Load;
        }

        private void SatisForm_Load(object sender, EventArgs e)
        {
            IlaclariYukle();
            SepetGuncelle();
        }

        private void IlaclariYukle(string arama = "")
        {
            gridIlaclar.Columns.Clear();
            gridIlaclar.Rows.Clear();

            gridIlaclar.Columns.Add("IlacId", "ID");
            gridIlaclar.Columns.Add("IlacAdi", "İlaç Adı");
            gridIlaclar.Columns.Add("Fiyat", "Fiyat (₺)");
            gridIlaclar.Columns.Add("Stok", "Stok");

            gridIlaclar.Columns["IlacId"].Width = 40;
            gridIlaclar.Columns["IlacAdi"].Width = 240;
            gridIlaclar.Columns["Fiyat"].Width = 90;
            gridIlaclar.Columns["Stok"].Width = 70;

            var ilaclar = db.Ilaclar.Where(x => x.StokAdedi > 0).ToList();

            if (!string.IsNullOrWhiteSpace(arama) && arama != "İlaç ara...")
                ilaclar = ilaclar.Where(x =>
                    x.IlacAdi.ToLower().Contains(arama.ToLower())).ToList();

            foreach (var ilac in ilaclar)
                gridIlaclar.Rows.Add(
                    ilac.IlacId,
                    ilac.IlacAdi,
                    ilac.Fiyat.ToString("N2"),
                    ilac.StokAdedi);
        }

        private void TxtIlacAra_TextChanged(object sender, EventArgs e)
        {
            IlaclariYukle(txtIlacAra.Text);
        }

        private void GridIlaclar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            SepeteEkle();
        }

        private void BtnSepeteEkle_Click(object sender, EventArgs e)
        {
            SepeteEkle();
        }

        private void SepeteEkle()
        {
            if (gridIlaclar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen eklenecek ilacı seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ilacId = (int)gridIlaclar.SelectedRows[0].Cells["IlacId"].Value;
            string ilacAdi = gridIlaclar.SelectedRows[0].Cells["IlacAdi"].Value.ToString();
            int mevcutStok = (int)gridIlaclar.SelectedRows[0].Cells["Stok"].Value;

            string fiyatStr = gridIlaclar.SelectedRows[0].Cells["Fiyat"].Value
                .ToString().Replace(",", ".").Replace(" ", "");
            if (!decimal.TryParse(fiyatStr,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal fiyat))
            {
                MessageBox.Show("Fiyat okunamadı!", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var mevcutKalem = sepet.FirstOrDefault(x => x.IlacId == ilacId);
            if (mevcutKalem != null)
            {
                if (mevcutKalem.Adet >= mevcutStok)
                {
                    MessageBox.Show("Stok yetersiz!", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                mevcutKalem.Adet++;
                int index = sepet.IndexOf(mevcutKalem);
                SepetGuncelle(index);
            }
            else
            {
                sepet.Add(new SatisKalemi
                {
                    IlacId = ilacId,
                    IlacAdi = ilacAdi,
                    Adet = 1,
                    BirimFiyat = fiyat
                });
                SepetGuncelle(sepet.Count - 1);
            }
        }

        private void SepetGuncelle(int seciliIndex = -1)
        {
            gridSepet.Columns.Clear();
            gridSepet.Rows.Clear();

            gridSepet.Columns.Add("IlacId", "ID");
            gridSepet.Columns.Add("IlacAdi", "İlaç Adı");
            gridSepet.Columns.Add("BirimFiyat", "Birim Fiyat");
            gridSepet.Columns.Add("Adet", "Adet");
            gridSepet.Columns.Add("Toplam", "Toplam");

            gridSepet.Columns["IlacId"].Visible = false;
            gridSepet.Columns["IlacAdi"].Width = 220;
            gridSepet.Columns["BirimFiyat"].Width = 100;
            gridSepet.Columns["Adet"].Width = 70;
            gridSepet.Columns["Toplam"].Width = 110;

            foreach (var kalem in sepet)
                gridSepet.Rows.Add(
                    kalem.IlacId,
                    kalem.IlacAdi,
                    "₺" + kalem.BirimFiyat.ToString("N2"),
                    kalem.Adet,
                    "₺" + kalem.Toplam.ToString("N2"));

            // Seçili satırı koru
            if (gridSepet.Rows.Count > 0)
            {
                int hedef = seciliIndex >= 0 && seciliIndex < gridSepet.Rows.Count
                    ? seciliIndex : gridSepet.Rows.Count - 1;
                gridSepet.ClearSelection();
                gridSepet.Rows[hedef].Selected = true;
                gridSepet.CurrentCell = gridSepet.Rows[hedef].Cells["IlacAdi"];
            }

            decimal toplam = sepet.Sum(x => x.Toplam);
            lblToplamTutar.Text = $"TOPLAM: ₺{toplam:N2}";
            lblSepetBilgi.Text = sepet.Count > 0 ?
                $"{sepet.Count} çeşit, {sepet.Sum(x => x.Adet)} adet" : "Sepet boş";
        }

        private void BtnArtir_Click(object sender, EventArgs e)
        {
            if (gridSepet.SelectedRows.Count == 0) return;
            int seciliIndex = gridSepet.SelectedRows[0].Index;
            int ilacId = (int)gridSepet.SelectedRows[0].Cells["IlacId"].Value;
            var kalem = sepet.FirstOrDefault(x => x.IlacId == ilacId);
            if (kalem == null) return;

            var ilac = db.Ilaclar.Find(ilacId);
            if (ilac != null && kalem.Adet >= ilac.StokAdedi)
            {
                MessageBox.Show("Stok yetersiz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            kalem.Adet++;
            SepetGuncelle(seciliIndex);
        }

        private void BtnCikar_Click(object sender, EventArgs e)
        {
            if (gridSepet.SelectedRows.Count == 0) return;
            int seciliIndex = gridSepet.SelectedRows[0].Index;
            int ilacId = (int)gridSepet.SelectedRows[0].Cells["IlacId"].Value;
            var kalem = sepet.FirstOrDefault(x => x.IlacId == ilacId);
            if (kalem == null) return;

            if (kalem.Adet > 1)
            {
                kalem.Adet--;
                SepetGuncelle(seciliIndex);
            }
            else
            {
                sepet.Remove(kalem);
                int yeniIndex = seciliIndex > 0 ? seciliIndex - 1 : 0;
                SepetGuncelle(yeniIndex);
            }
        }

        private void BtnSepetSil_Click(object sender, EventArgs e)
        {
            if (gridSepet.SelectedRows.Count == 0) return;
            int seciliIndex = gridSepet.SelectedRows[0].Index;
            int ilacId = (int)gridSepet.SelectedRows[0].Cells["IlacId"].Value;
            var kalem = sepet.FirstOrDefault(x => x.IlacId == ilacId);
            if (kalem != null)
            {
                sepet.Remove(kalem);
                int yeniIndex = seciliIndex > 0 ? seciliIndex - 1 : 0;
                SepetGuncelle(yeniIndex);
            }
        }

        private void BtnSepetTemizle_Click(object sender, EventArgs e)
        {
            if (sepet.Count == 0) return;
            if (MessageBox.Show("Sepeti temizlemek istediğinize emin misiniz?",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                sepet.Clear();
                SepetGuncelle();
            }
        }

        private void BtnTamamla_Click(object sender, EventArgs e)
        {
            if (sepet.Count == 0)
            {
                MessageBox.Show("Sepet boş! Önce ilaç ekleyin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal toplam = sepet.Sum(x => x.Toplam);

            if (MessageBox.Show($"Toplam ₺{toplam:N2} tutarında satış yapılacak.\nOnaylıyor musunuz?",
                "Satış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    EczaneContext islemDb = new EczaneContext();

                    Satis yeniSatis = new Satis();
                    yeniSatis.SatisTarihi = DateTime.Now;
                    yeniSatis.ToplamTutar = toplam;
                    yeniSatis.Notlar = txtNotlar.Text.Trim();
                    islemDb.Satislar.Add(yeniSatis);
                    islemDb.SaveChanges();

                    foreach (var kalem in sepet)
                    {
                        SatisDetay detay = new SatisDetay();
                        detay.SatisId = yeniSatis.SatisId;
                        detay.IlacId = kalem.IlacId;
                        detay.Adet = kalem.Adet;
                        detay.BirimFiyat = kalem.BirimFiyat;
                        islemDb.SatisDetaylar.Add(detay);

                        Ilac ilac = islemDb.Ilaclar.Find(kalem.IlacId);
                        if (ilac != null)
                            ilac.StokAdedi -= kalem.Adet;
                    }

                    islemDb.SaveChanges();

                    MessageBox.Show(
                        $"Satış başarıyla tamamlandı!\nSatış No: {yeniSatis.SatisId}\nToplam: ₺{toplam:N2}",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    sepet.Clear();
                    db = new EczaneContext();
                    IlaclariYukle();
                    SepetGuncelle();
                    txtNotlar.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Satış hatası: " + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}