using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EczaneOtomasyon
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            FormuAyarla();
        }

        private void FormuAyarla()
        {
            this.Text = "Eczane Otomasyon Sistemi";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1200, 750);
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9f);

            MenuOlustur();
            DashboardOlustur();

            this.Shown += Form1_Shown;
        }

        private void MenuOlustur()
        {
            MenuStrip menu = new MenuStrip();
            menu.BackColor = Color.FromArgb(0, 123, 255);
            menu.ForeColor = Color.White;
            menu.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            menu.Padding = new Padding(5, 5, 0, 5);

            ToolStripMenuItem mnuIlac = new ToolStripMenuItem("💊  İlaç Yönetimi");
            mnuIlac.ForeColor = Color.White;
            ToolStripMenuItem mnuIlacListesi = new ToolStripMenuItem("İlaç Listesi");
            ToolStripMenuItem mnuKategori = new ToolStripMenuItem("Kategori Yönetimi");
            mnuIlacListesi.Click += (s, e) => { new IlacForm().ShowDialog(); DashboardYenile(); };
            mnuKategori.Click += (s, e) => new KategoriForm().ShowDialog();
            mnuIlac.DropDownItems.Add(mnuIlacListesi);
            mnuIlac.DropDownItems.Add(mnuKategori);

            ToolStripMenuItem mnuSatis = new ToolStripMenuItem("🛒  Satış");
            mnuSatis.ForeColor = Color.White;
            ToolStripMenuItem mnuSatisYap = new ToolStripMenuItem("Satış Yap");
            ToolStripMenuItem mnuSatisGecmisi = new ToolStripMenuItem("Satış Geçmişi");
            mnuSatisYap.Click += (s, e) => { new SatisForm().ShowDialog(); DashboardYenile(); };
            mnuSatisGecmisi.Click += (s, e) => { new SatisGecmisiForm().ShowDialog(); DashboardYenile(); };
            mnuSatis.DropDownItems.Add(mnuSatisYap);
            mnuSatis.DropDownItems.Add(mnuSatisGecmisi);

            ToolStripMenuItem mnuRapor = new ToolStripMenuItem("📊  Raporlar");
            mnuRapor.ForeColor = Color.White;

            ToolStripMenuItem mnuStokRapor = new ToolStripMenuItem("Stok Raporu");
            ToolStripMenuItem mnuSktRapor = new ToolStripMenuItem("Son Kullanma Tarihi");
            ToolStripMenuItem mnuSatisRapor = new ToolStripMenuItem("Satış Raporu");

            mnuStokRapor.Click += (s, e) => new StokRaporForm().ShowDialog();
            mnuSktRapor.Click += (s, e) => new SktRaporForm().ShowDialog();
            mnuSatisRapor.Click += (s, e) => new SatisRaporForm().ShowDialog();

            mnuRapor.DropDownItems.Add(mnuStokRapor);
            mnuRapor.DropDownItems.Add(mnuSktRapor);
            mnuRapor.DropDownItems.Add(mnuSatisRapor);

            ToolStripMenuItem mnuCikis = new ToolStripMenuItem("🚪  Çıkış");
            mnuCikis.ForeColor = Color.White;
            mnuCikis.Click += MnuCikis_Click;

            menu.Items.Add(mnuIlac);
            menu.Items.Add(mnuSatis);
            menu.Items.Add(mnuRapor);
            menu.Items.Add(mnuCikis);

            this.MainMenuStrip = menu;
            this.Controls.Add(menu);
        }

        // ===== DASHBOARD =====
        Panel pnlDashboard;
        Label lblBugunkuSatis, lblBugunkuCiro, lblToplamIlac, lblKritikStok, lblStokYok, lblSktUyari;
        DataGridView gridSonSatislar, gridEnCokSatan;

        private void DashboardOlustur()
        {
            // Başlık
            Panel pnlBaslik = new Panel();
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Height = 70;
            pnlBaslik.BackColor = Color.FromArgb(0, 123, 255);

            Label lblBaslik = new Label();
            lblBaslik.Text = "🏥 ECZANE OTOMASYON SİSTEMİ";
            lblBaslik.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(20, 18);

            Label lblTarih = new Label();
            lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd");
            lblTarih.Font = new Font("Segoe UI", 10f);
            lblTarih.ForeColor = Color.FromArgb(200, 230, 255);
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(950, 25);

            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblTarih);

            // Ana dashboard paneli
            pnlDashboard = new Panel();
            pnlDashboard.Dock = DockStyle.Fill;
            pnlDashboard.Padding = new Padding(15);
            pnlDashboard.BackColor = Color.FromArgb(245, 247, 250);
            pnlDashboard.AutoScroll = true;

            // ===== ÜSTTE 5 İSTATİSTİK KARTI =====
            // Bugünkü Satış
            Panel kartSatis = StatKartOlustur("🛒", "Bugünkü Satış", "0", Color.FromArgb(0, 123, 255), 15, 15);
            lblBugunkuSatis = (Label)kartSatis.Controls.Find("lblDeger", true)[0];

            // Bugünkü Ciro
            Panel kartCiro = StatKartOlustur("💰", "Bugünkü Ciro", "₺0,00", Color.FromArgb(40, 167, 69), 235, 15);
            lblBugunkuCiro = (Label)kartCiro.Controls.Find("lblDeger", true)[0];

            // Toplam İlaç
            Panel kartIlac = StatKartOlustur("💊", "Toplam İlaç", "0", Color.FromArgb(111, 66, 193), 455, 15);
            lblToplamIlac = (Label)kartIlac.Controls.Find("lblDeger", true)[0];

            // Kritik Stok
            Panel kartKritik = StatKartOlustur("⚠", "Kritik Stok", "0", Color.FromArgb(255, 140, 0), 675, 15);
            lblKritikStok = (Label)kartKritik.Controls.Find("lblDeger", true)[0];

            // Stok Yok
            Panel kartStokYok = StatKartOlustur("🔴", "Stok Yok", "0", Color.FromArgb(220, 53, 69), 895, 15);
            lblStokYok = (Label)kartStokYok.Controls.Find("lblDeger", true)[0];

            pnlDashboard.Controls.Add(kartSatis);
            pnlDashboard.Controls.Add(kartCiro);
            pnlDashboard.Controls.Add(kartIlac);
            pnlDashboard.Controls.Add(kartKritik);
            pnlDashboard.Controls.Add(kartStokYok);

            // ===== SKT UYARI BANDI =====
            Panel pnlUyari = new Panel();
            pnlUyari.Location = new Point(15, 135);
            pnlUyari.Size = new Size(1130, 36);
            pnlUyari.BackColor = Color.FromArgb(255, 243, 205);
            pnlUyari.BorderStyle = BorderStyle.None;
            pnlUyari.Visible = false;

            lblSktUyari = new Label();
            lblSktUyari.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblSktUyari.ForeColor = Color.FromArgb(133, 100, 4);
            lblSktUyari.Location = new Point(12, 9);
            lblSktUyari.AutoSize = true;

            pnlUyari.Controls.Add(lblSktUyari);
            pnlDashboard.Controls.Add(pnlUyari);

            // ===== ALTTA 2 GRID =====
            // Sol — Son Satışlar
            Panel pnlSonSatislar = new Panel();
            pnlSonSatislar.Location = new Point(15, 185);
            pnlSonSatislar.Size = new Size(560, 420);
            pnlSonSatislar.BackColor = Color.White;

            Label lblSonSatisBaslik = new Label();
            lblSonSatisBaslik.Text = "🕐 Son Satışlar";
            lblSonSatisBaslik.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblSonSatisBaslik.ForeColor = Color.FromArgb(50, 50, 50);
            lblSonSatisBaslik.Location = new Point(15, 12);
            lblSonSatisBaslik.AutoSize = true;

            Button btnSatisGecmisi = new Button();
            btnSatisGecmisi.Text = "Tümünü Gör →";
            btnSatisGecmisi.Location = new Point(420, 8);
            btnSatisGecmisi.Size = new Size(120, 28);
            btnSatisGecmisi.BackColor = Color.FromArgb(0, 123, 255);
            btnSatisGecmisi.ForeColor = Color.White;
            btnSatisGecmisi.FlatStyle = FlatStyle.Flat;
            btnSatisGecmisi.FlatAppearance.BorderSize = 0;
            btnSatisGecmisi.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            btnSatisGecmisi.Cursor = Cursors.Hand;
            btnSatisGecmisi.Click += (s, e) => { new SatisGecmisiForm().ShowDialog(); DashboardYenile(); };

            gridSonSatislar = new DataGridView();
            gridSonSatislar.Location = new Point(0, 45);
            gridSonSatislar.Size = new Size(560, 375);
            gridSonSatislar.BackgroundColor = Color.White;
            gridSonSatislar.BorderStyle = BorderStyle.None;
            gridSonSatislar.RowHeadersVisible = false;
            gridSonSatislar.AllowUserToAddRows = false;
            gridSonSatislar.ReadOnly = true;
            gridSonSatislar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridSonSatislar.Font = new Font("Segoe UI", 9.5f);
            gridSonSatislar.RowTemplate.Height = 34;
            gridSonSatislar.GridColor = Color.FromArgb(230, 230, 230);
            gridSonSatislar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridSonSatislar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 123, 255);
            gridSonSatislar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridSonSatislar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridSonSatislar.ColumnHeadersHeight = 36;
            gridSonSatislar.EnableHeadersVisualStyles = false;
            gridSonSatislar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 123, 255);
            gridSonSatislar.DefaultCellStyle.SelectionForeColor = Color.White;
            gridSonSatislar.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            gridSonSatislar.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            pnlSonSatislar.Controls.Add(lblSonSatisBaslik);
            pnlSonSatislar.Controls.Add(btnSatisGecmisi);
            pnlSonSatislar.Controls.Add(gridSonSatislar);

            // Sağ — En Çok Satan
            Panel pnlEnCokSatan = new Panel();
            pnlEnCokSatan.Location = new Point(590, 185);
            pnlEnCokSatan.Size = new Size(555, 420);
            pnlEnCokSatan.BackColor = Color.White;

            Label lblEnCokBaslik = new Label();
            lblEnCokBaslik.Text = "🏆 En Çok Satan İlaçlar";
            lblEnCokBaslik.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblEnCokBaslik.ForeColor = Color.FromArgb(50, 50, 50);
            lblEnCokBaslik.Location = new Point(15, 12);
            lblEnCokBaslik.AutoSize = true;

            Button btnIlacListesi = new Button();
            btnIlacListesi.Text = "İlaç Listesi →";
            btnIlacListesi.Location = new Point(415, 8);
            btnIlacListesi.Size = new Size(120, 28);
            btnIlacListesi.BackColor = Color.FromArgb(111, 66, 193);
            btnIlacListesi.ForeColor = Color.White;
            btnIlacListesi.FlatStyle = FlatStyle.Flat;
            btnIlacListesi.FlatAppearance.BorderSize = 0;
            btnIlacListesi.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            btnIlacListesi.Cursor = Cursors.Hand;
            btnIlacListesi.Click += (s, e) => { new IlacForm().ShowDialog(); DashboardYenile(); };

            gridEnCokSatan = new DataGridView();
            gridEnCokSatan.Location = new Point(0, 45);
            gridEnCokSatan.Size = new Size(555, 375);
            gridEnCokSatan.BackgroundColor = Color.White;
            gridEnCokSatan.BorderStyle = BorderStyle.None;
            gridEnCokSatan.RowHeadersVisible = false;
            gridEnCokSatan.AllowUserToAddRows = false;
            gridEnCokSatan.ReadOnly = true;
            gridEnCokSatan.Font = new Font("Segoe UI", 9.5f);
            gridEnCokSatan.RowTemplate.Height = 34;
            gridEnCokSatan.GridColor = Color.FromArgb(230, 230, 230);
            gridEnCokSatan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridEnCokSatan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(111, 66, 193);
            gridEnCokSatan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridEnCokSatan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridEnCokSatan.ColumnHeadersHeight = 36;
            gridEnCokSatan.EnableHeadersVisualStyles = false;
            gridEnCokSatan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(111, 66, 193);
            gridEnCokSatan.DefaultCellStyle.SelectionForeColor = Color.White;
            gridEnCokSatan.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            gridEnCokSatan.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            gridEnCokSatan.CellFormatting += GridEnCokSatan_CellFormatting;

            pnlEnCokSatan.Controls.Add(lblEnCokBaslik);
            pnlEnCokSatan.Controls.Add(btnIlacListesi);
            pnlEnCokSatan.Controls.Add(gridEnCokSatan);

            pnlDashboard.Controls.Add(pnlSonSatislar);
            pnlDashboard.Controls.Add(pnlEnCokSatan);

            this.Controls.Add(pnlDashboard);
            this.Controls.Add(pnlBaslik);
        }

        private Panel StatKartOlustur(string ikon, string baslik, string deger, Color renk, int x, int y)
        {
            Panel kart = new Panel();
            kart.Size = new Size(210, 105);
            kart.Location = new Point(x, y);
            kart.BackColor = Color.White;
            kart.Cursor = Cursors.Default;

            Panel serit = new Panel();
            serit.Size = new Size(210, 5);
            serit.Location = new Point(0, 0);
            serit.BackColor = renk;

            Label lblIkon = new Label();
            lblIkon.Text = ikon;
            lblIkon.Font = new Font("Segoe UI Emoji", 20f);
            lblIkon.Location = new Point(15, 15);
            lblIkon.AutoSize = true;

            Label lblBaslik2 = new Label();
            lblBaslik2.Text = baslik;
            lblBaslik2.Font = new Font("Segoe UI", 8.5f);
            lblBaslik2.ForeColor = Color.Gray;
            lblBaslik2.Location = new Point(70, 20);
            lblBaslik2.AutoSize = true;

            Label lblDeger = new Label();
            lblDeger.Name = "lblDeger";
            lblDeger.Text = deger;
            lblDeger.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
            lblDeger.ForeColor = renk;
            lblDeger.Location = new Point(15, 55);
            lblDeger.AutoSize = true;

            kart.Controls.Add(serit);
            kart.Controls.Add(lblIkon);
            kart.Controls.Add(lblBaslik2);
            kart.Controls.Add(lblDeger);

            return kart;
        }

        private void DashboardYenile()
        {
            // ✅ DÜZELTME 1: EczaneContext artık using bloğunda → connection sızıntısı yok.
            // ✅ DÜZELTME 2: Boş catch{} yerine DbHelper.HataSessiz() → hata debug'a yazılır.
            try
            {
                using (var db = DbHelper.Yeni())
                {
                    DateTime bugun = DateTime.Today;
                    DateTime otuzGun = bugun.AddDays(30);

                    // İstatistik kartları
                    var bugunkuSatislar = db.Satislar
                        .Where(x => x.SatisTarihi >= bugun).ToList();
                    lblBugunkuSatis.Text = bugunkuSatislar.Count.ToString();
                    lblBugunkuCiro.Text = "₺" + bugunkuSatislar.Sum(x => x.ToplamTutar).ToString("N2");
                    lblToplamIlac.Text = db.Ilaclar.Count().ToString();
                    lblKritikStok.Text = db.Ilaclar.Count(x => x.StokAdedi > 0 && x.StokAdedi <= 10).ToString();
                    lblStokYok.Text = db.Ilaclar.Count(x => x.StokAdedi <= 0).ToString();

                    // SKT uyarı bandı
                    int sktYakin = db.Ilaclar.Count(x => x.SonKullanmaTarihi != null
                        && x.SonKullanmaTarihi <= otuzGun && x.SonKullanmaTarihi >= bugun);
                    int sktGecmis = db.Ilaclar.Count(x => x.SonKullanmaTarihi != null
                        && x.SonKullanmaTarihi < bugun);

                    Panel pnlUyari = (Panel)pnlDashboard.Controls.OfType<Panel>()
                        .FirstOrDefault(p => p.BackColor == Color.FromArgb(255, 243, 205));

                    if (pnlUyari != null)
                    {
                        if (sktGecmis > 0 || sktYakin > 0)
                        {
                            string uyariMetin = "⚠  ";
                            if (sktGecmis > 0) uyariMetin += $"{sktGecmis} ilacın SKT geçmiş!   ";
                            if (sktYakin > 0) uyariMetin += $"{sktYakin} ilacın SKT 30 gün içinde doluyor!";
                            lblSktUyari.Text = uyariMetin;
                            pnlUyari.Visible = true;
                        }
                        else
                        {
                            pnlUyari.Visible = false;
                        }
                    }

                    // Son 10 satış
                    gridSonSatislar.Columns.Clear();
                    gridSonSatislar.Rows.Clear();
                    gridSonSatislar.Columns.Add("SatisNo", "Satış No");
                    gridSonSatislar.Columns.Add("Tarih", "Tarih & Saat");
                    gridSonSatislar.Columns.Add("Tutar", "Tutar");
                    gridSonSatislar.Columns.Add("Urun", "Ürün");
                    gridSonSatislar.Columns["SatisNo"].Width = 70;
                    gridSonSatislar.Columns["Tarih"].Width = 160;
                    gridSonSatislar.Columns["Tutar"].Width = 110;
                    gridSonSatislar.Columns["Urun"].Width = 80;

                    // ✅ DÜZELTME 3: Include ile tek sorguda SatisDetay sayısı — N+1 yok
                    var sonSatislar = db.Satislar
                        .Include("SatisDetaylar")
                        .OrderByDescending(x => x.SatisTarihi)
                        .Take(10).ToList();

                    foreach (var s in sonSatislar)
                    {
                        gridSonSatislar.Rows.Add(
                            "#" + s.SatisId,
                            s.SatisTarihi.ToString("dd.MM.yyyy HH:mm"),
                            "₺" + s.ToplamTutar.ToString("N2"),
                            s.SatisDetaylar.Count + " çeşit"
                        );
                    }

                    // En çok satan 10 ilaç
                    gridEnCokSatan.Columns.Clear();
                    gridEnCokSatan.Rows.Clear();
                    gridEnCokSatan.Columns.Add("Sira", "#");
                    gridEnCokSatan.Columns.Add("IlacAdi", "İlaç Adı");
                    gridEnCokSatan.Columns.Add("ToplamAdet", "Satılan Adet");
                    gridEnCokSatan.Columns.Add("ToplamCiro", "Ciro");
                    gridEnCokSatan.Columns.Add("MevcutStok", "Mevcut Stok");
                    gridEnCokSatan.Columns["Sira"].Width = 40;
                    gridEnCokSatan.Columns["IlacAdi"].Width = 200;
                    gridEnCokSatan.Columns["ToplamAdet"].Width = 100;
                    gridEnCokSatan.Columns["ToplamCiro"].Width = 100;
                    gridEnCokSatan.Columns["MevcutStok"].Width = 95;

                    // ✅ DÜZELTME 4: Ilac join ile tek sorgu — ayrı ayrı Find() yok
                    var enCokSatan = db.SatisDetaylar
                        .GroupBy(x => x.IlacId)
                        .Select(g => new
                        {
                            IlacId = g.Key,
                            ToplamAdet = g.Sum(x => x.Adet),
                            ToplamCiro = g.Sum(x => x.Adet * x.BirimFiyat)
                        })
                        .OrderByDescending(x => x.ToplamAdet)
                        .Take(10)
                        .ToList();

                    // İlaç adı ve stoğunu tek sorguda çek
                    var ilacIdler = enCokSatan.Select(x => x.IlacId).ToList();
                    var ilaclar = db.Ilaclar
                        .Where(x => ilacIdler.Contains(x.IlacId))
                        .ToDictionary(x => x.IlacId);

                    int sira = 1;
                    foreach (var item in enCokSatan)
                    {
                        ilaclar.TryGetValue(item.IlacId, out Ilac ilac);
                        string ad = ilac != null ? ilac.IlacAdi : "-";
                        int stok = ilac != null ? ilac.StokAdedi : 0;
                        gridEnCokSatan.Rows.Add(
                            sira++,
                            ad,
                            item.ToplamAdet,
                            "₺" + item.ToplamCiro.ToString("N2"),
                            stok
                        );
                    }
                } // ← using biter, db.Dispose() otomatik çağrılır
            }
            catch (Exception ex)
            {
                // Dashboard arka planda yenilenir — kullanıcıya popup açmak yerine
                // sessizce debug'a yazıyoruz. Ciddi bir sorunsa açılışta zaten hata verir.
                DbHelper.HataSessiz(ex, "DashboardYenile");
            }
        }

        // En çok satan gridde stok rengini boyar
        private void GridEnCokSatan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (gridEnCokSatan.Columns[e.ColumnIndex].Name == "MevcutStok")
            {
                if (int.TryParse(e.Value?.ToString(), out int stok))
                {
                    if (stok <= 0)
                    {
                        e.CellStyle.ForeColor = Color.White;
                        e.CellStyle.BackColor = Color.FromArgb(220, 53, 69);
                    }
                    else if (stok <= 10)
                    {
                        e.CellStyle.ForeColor = Color.White;
                        e.CellStyle.BackColor = Color.FromArgb(255, 140, 0);
                    }
                    else
                    {
                        e.CellStyle.ForeColor = Color.White;
                        e.CellStyle.BackColor = Color.FromArgb(40, 167, 69);
                    }
                }
            }
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            DashboardYenile();
        }

        private void MnuCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Çıkmak istediğinize emin misiniz?", "Çıkış",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }
    }
}