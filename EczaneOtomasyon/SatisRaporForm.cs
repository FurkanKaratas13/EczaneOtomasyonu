using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EczaneOtomasyon
{
    public class SatisRaporForm : Form
    {
        EczaneContext db = new EczaneContext();
        DateTimePicker dtpBaslangic, dtpBitis;
        Label lblToplamSatis, lblToplamCiro, lblOrtSepet, lblEnYuksek;
        DataGridView gridGunluk, gridKategori, gridEnCok;
        Panel pnlGrafik;
        List<GunlukVeri> gunlukVeriler = new List<GunlukVeri>();

        class GunlukVeri
        {
            public DateTime Tarih { get; set; }
            public decimal Ciro { get; set; }
            public int SatisSayisi { get; set; }
        }

        public SatisRaporForm()
        {
            FormuAyarla();
        }

        private void FormuAyarla()
        {
            this.Text = "Satış Raporu";
            this.Size = new Size(1200, 780);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9f);
            this.MinimizeBox = true;
            this.MaximizeBox = true;

            // Başlık
            Panel pnlBaslik = new Panel();
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Height = 60;
            pnlBaslik.BackColor = Color.FromArgb(111, 66, 193);

            Label lblBaslik = new Label();
            lblBaslik.Text = "📊 Satış Raporu";
            lblBaslik.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.AutoSize = true;
            pnlBaslik.Controls.Add(lblBaslik);

            // Filtre paneli
            Panel pnlFiltre = new Panel();
            pnlFiltre.Dock = DockStyle.Top;
            pnlFiltre.Height = 55;
            pnlFiltre.BackColor = Color.White;

            Label lblBas = new Label();
            lblBas.Text = "Başlangıç:";
            lblBas.Location = new Point(15, 17);
            lblBas.AutoSize = true;
            lblBas.ForeColor = Color.FromArgb(60, 60, 60);

            dtpBaslangic = new DateTimePicker();
            dtpBaslangic.Location = new Point(90, 13);
            dtpBaslangic.Size = new Size(140, 28);
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Value = DateTime.Now.AddMonths(-1);

            Label lblBit = new Label();
            lblBit.Text = "Bitiş:";
            lblBit.Location = new Point(245, 17);
            lblBit.AutoSize = true;
            lblBit.ForeColor = Color.FromArgb(60, 60, 60);

            dtpBitis = new DateTimePicker();
            dtpBitis.Location = new Point(290, 13);
            dtpBitis.Size = new Size(140, 28);
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Value = DateTime.Now;

            Button btnFiltrele = new Button();
            btnFiltrele.Text = "🔍 Rapor Oluştur";
            btnFiltrele.Location = new Point(445, 11);
            btnFiltrele.Size = new Size(140, 32);
            btnFiltrele.BackColor = Color.FromArgb(111, 66, 193);
            btnFiltrele.ForeColor = Color.White;
            btnFiltrele.FlatStyle = FlatStyle.Flat;
            btnFiltrele.FlatAppearance.BorderSize = 0;
            btnFiltrele.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnFiltrele.Cursor = Cursors.Hand;
            btnFiltrele.Click += (s, e) => RaporuYukle();

            Button btnBuAy = new Button();
            btnBuAy.Text = "Bu Ay";
            btnBuAy.Location = new Point(600, 11);
            btnBuAy.Size = new Size(75, 32);
            btnBuAy.BackColor = Color.FromArgb(0, 123, 255);
            btnBuAy.ForeColor = Color.White;
            btnBuAy.FlatStyle = FlatStyle.Flat;
            btnBuAy.FlatAppearance.BorderSize = 0;
            btnBuAy.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnBuAy.Cursor = Cursors.Hand;
            btnBuAy.Click += (s, e) =>
            {
                dtpBaslangic.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                dtpBitis.Value = DateTime.Now;
                RaporuYukle();
            };

            Button btnBuHafta = new Button();
            btnBuHafta.Text = "Bu Hafta";
            btnBuHafta.Location = new Point(685, 11);
            btnBuHafta.Size = new Size(80, 32);
            btnBuHafta.BackColor = Color.FromArgb(40, 167, 69);
            btnBuHafta.ForeColor = Color.White;
            btnBuHafta.FlatStyle = FlatStyle.Flat;
            btnBuHafta.FlatAppearance.BorderSize = 0;
            btnBuHafta.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnBuHafta.Cursor = Cursors.Hand;
            btnBuHafta.Click += (s, e) =>
            {
                dtpBaslangic.Value = DateTime.Now.AddDays(-7);
                dtpBitis.Value = DateTime.Now;
                RaporuYukle();
            };

            Button btnBugun = new Button();
            btnBugun.Text = "Bugün";
            btnBugun.Location = new Point(775, 11);
            btnBugun.Size = new Size(70, 32);
            btnBugun.BackColor = Color.FromArgb(255, 140, 0);
            btnBugun.ForeColor = Color.White;
            btnBugun.FlatStyle = FlatStyle.Flat;
            btnBugun.FlatAppearance.BorderSize = 0;
            btnBugun.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnBugun.Cursor = Cursors.Hand;
            btnBugun.Click += (s, e) =>
            {
                dtpBaslangic.Value = DateTime.Today;
                dtpBitis.Value = DateTime.Now;
                RaporuYukle();
            };

            pnlFiltre.Controls.AddRange(new Control[] {
                lblBas, dtpBaslangic, lblBit, dtpBitis,
                btnFiltrele, btnBuAy, btnBuHafta, btnBugun
            });

            // Özet kartlar
            Panel pnlOzet = new Panel();
            pnlOzet.Dock = DockStyle.Top;
            pnlOzet.Height = 90;
            pnlOzet.BackColor = Color.FromArgb(245, 247, 250);
            pnlOzet.Padding = new Padding(10, 10, 10, 5);

            Panel k1 = OzetKartOlustur("💰", "Toplam Ciro", "₺0,00", Color.FromArgb(40, 167, 69), 10);
            Panel k2 = OzetKartOlustur("🛒", "Toplam Satış", "0", Color.FromArgb(0, 123, 255), 230);
            Panel k3 = OzetKartOlustur("📦", "Ort. Sepet", "₺0,00", Color.FromArgb(255, 140, 0), 450);
            Panel k4 = OzetKartOlustur("🏆", "En Yüksek", "₺0,00", Color.FromArgb(111, 66, 193), 670);

            lblToplamCiro = (Label)k1.Controls.Find("lblDeger", true)[0];
            lblToplamSatis = (Label)k2.Controls.Find("lblDeger", true)[0];
            lblOrtSepet = (Label)k3.Controls.Find("lblDeger", true)[0];
            lblEnYuksek = (Label)k4.Controls.Find("lblDeger", true)[0];

            pnlOzet.Controls.AddRange(new Control[] { k1, k2, k3, k4 });

            // Ana içerik — tab
            TabControl tab = new TabControl();
            tab.Dock = DockStyle.Fill;
            tab.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            tab.Padding = new Point(15, 5);

            // Tab 1 — Günlük Ciro Grafiği
            TabPage tabGrafik = new TabPage("  📈 Ciro Grafiği  ");
            tabGrafik.BackColor = Color.White;
            tabGrafik.Padding = new Padding(10);

            pnlGrafik = new Panel();
            pnlGrafik.Dock = DockStyle.Fill;
            pnlGrafik.BackColor = Color.White;
            pnlGrafik.Paint += PnlGrafik_Paint;
            tabGrafik.Controls.Add(pnlGrafik);

            // Tab 2 — Günlük Döküm
            TabPage tabGunluk = new TabPage("  📅 Günlük Döküm  ");
            tabGunluk.BackColor = Color.White;
            tabGunluk.Padding = new Padding(10);

            gridGunluk = GridOlustur(Color.FromArgb(0, 123, 255));
            gridGunluk.Dock = DockStyle.Fill;
            tabGunluk.Controls.Add(gridGunluk);

            // Tab 3 — En Çok Satan
            TabPage tabEnCok = new TabPage("  🏆 En Çok Satan  ");
            tabEnCok.BackColor = Color.White;

            gridEnCok = GridOlustur(Color.FromArgb(111, 66, 193));
            gridEnCok.Dock = DockStyle.Fill;
            tabEnCok.Controls.Add(gridEnCok);

            // Tab 4 — Kategori Bazlı
            TabPage tabKategori = new TabPage("  📂 Kategori Bazlı  ");
            tabKategori.BackColor = Color.White;

            gridKategori = GridOlustur(Color.FromArgb(40, 167, 69));
            gridKategori.Dock = DockStyle.Fill;
            tabKategori.Controls.Add(gridKategori);

            tab.TabPages.Add(tabGrafik);
            tab.TabPages.Add(tabGunluk);
            tab.TabPages.Add(tabEnCok);
            tab.TabPages.Add(tabKategori);

            this.Controls.Add(tab);
            this.Controls.Add(pnlOzet);
            this.Controls.Add(pnlFiltre);
            this.Controls.Add(pnlBaslik);

            this.Load += (s, e) => RaporuYukle();
        }

        private Panel OzetKartOlustur(string ikon, string baslik, string deger, Color renk, int x)
        {
            Panel kart = new Panel();
            kart.Size = new Size(205, 68);
            kart.Location = new Point(x, 10);
            kart.BackColor = Color.White;

            Panel serit = new Panel();
            serit.Size = new Size(205, 4);
            serit.Location = new Point(0, 0);
            serit.BackColor = renk;

            Label lblIkon = new Label();
            lblIkon.Text = ikon;
            lblIkon.Font = new Font("Segoe UI Emoji", 16f);
            lblIkon.Location = new Point(10, 12);
            lblIkon.AutoSize = true;

            Label lblBaslik2 = new Label();
            lblBaslik2.Text = baslik;
            lblBaslik2.Font = new Font("Segoe UI", 8f);
            lblBaslik2.ForeColor = Color.Gray;
            lblBaslik2.Location = new Point(50, 14);
            lblBaslik2.AutoSize = true;

            Label lblDeger = new Label();
            lblDeger.Name = "lblDeger";
            lblDeger.Text = deger;
            lblDeger.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblDeger.ForeColor = renk;
            lblDeger.Location = new Point(10, 38);
            lblDeger.AutoSize = true;

            kart.Controls.AddRange(new Control[] { serit, lblIkon, lblBaslik2, lblDeger });
            return kart;
        }

        private DataGridView GridOlustur(Color headerRenk)
        {
            var g = new DataGridView();
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.RowHeadersVisible = false;
            g.AllowUserToAddRows = false;
            g.ReadOnly = true;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.Font = new Font("Segoe UI", 9.5f);
            g.RowTemplate.Height = 34;
            g.GridColor = Color.FromArgb(230, 230, 230);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersDefaultCellStyle.BackColor = headerRenk;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            g.ColumnHeadersHeight = 38;
            g.EnableHeadersVisualStyles = false;
            g.DefaultCellStyle.SelectionBackColor = headerRenk;
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            return g;
        }

        private void RaporuYukle()
        {
            try
            {
                // ✅ DÜZELTME: db field'ı yerine using bloğu — her rapor güncellemesinde
                //    yeni bağlam açılır, işlem bitince kapanır.
                using (var raporDb = DbHelper.Yeni())
                {
                    DateTime bas = dtpBaslangic.Value.Date;
                    DateTime bit = dtpBitis.Value.Date.AddDays(1);

                    var satislar = raporDb.Satislar
                        .Where(x => x.SatisTarihi >= bas && x.SatisTarihi < bit)
                        .ToList();

                    // Özet kartlar
                    decimal toplamCiro = satislar.Sum(x => x.ToplamTutar);
                    decimal ortSepet = satislar.Count > 0 ? toplamCiro / satislar.Count : 0;
                    decimal enYuksek = satislar.Count > 0 ? satislar.Max(x => x.ToplamTutar) : 0;

                    lblToplamCiro.Text = "₺" + toplamCiro.ToString("N2");
                    lblToplamSatis.Text = satislar.Count.ToString();
                    lblOrtSepet.Text = "₺" + ortSepet.ToString("N2");
                    lblEnYuksek.Text = "₺" + enYuksek.ToString("N2");

                    // Günlük veri
                    gunlukVeriler = satislar
                        .GroupBy(x => x.SatisTarihi.Date)
                        .Select(g => new GunlukVeri
                        {
                            Tarih = g.Key,
                            Ciro = g.Sum(x => x.ToplamTutar),
                            SatisSayisi = g.Count()
                        })
                        .OrderBy(x => x.Tarih)
                        .ToList();

                    pnlGrafik.Invalidate();

                    // Günlük döküm grid
                    gridGunluk.Columns.Clear();
                    gridGunluk.Rows.Clear();
                    gridGunluk.Columns.Add("Tarih", "Tarih");
                    gridGunluk.Columns.Add("SatisSayisi", "Satış Sayısı");
                    gridGunluk.Columns.Add("Ciro", "Ciro");
                    gridGunluk.Columns.Add("OrtSepet", "Ort. Sepet");
                    gridGunluk.Columns["Tarih"].Width = 150;
                    gridGunluk.Columns["SatisSayisi"].Width = 120;
                    gridGunluk.Columns["Ciro"].Width = 150;
                    gridGunluk.Columns["OrtSepet"].Width = 150;

                    foreach (var g in gunlukVeriler)
                    {
                        decimal ort = g.SatisSayisi > 0 ? g.Ciro / g.SatisSayisi : 0;
                        gridGunluk.Rows.Add(
                            g.Tarih.ToString("dd.MM.yyyy dddd"),
                            g.SatisSayisi,
                            "₺" + g.Ciro.ToString("N2"),
                            "₺" + ort.ToString("N2")
                        );
                    }

                    // ✅ DÜZELTME: En çok satan — tüm ilacları tek sorguda çek, döngüde Find() yok
                    var satisIdler = satislar.Select(x => x.SatisId).ToList();
                    var detaylar = raporDb.SatisDetaylar
                        .Where(x => satisIdler.Contains(x.SatisId))
                        .ToList();

                    // İlgili ilaçları tek sorguda çek → dictionary'e al
                    var ilacIdler = detaylar.Select(x => x.IlacId).Distinct().ToList();
                    var ilacMap = raporDb.Ilaclar
                        .Include("Kategori")
                        .Where(x => ilacIdler.Contains(x.IlacId))
                        .ToDictionary(x => x.IlacId);

                    var enCok = detaylar
                        .GroupBy(x => x.IlacId)
                        .Select(g => new
                        {
                            IlacId = g.Key,
                            ToplamAdet = g.Sum(x => x.Adet),
                            ToplamCiro = g.Sum(x => x.Adet * x.BirimFiyat)
                        })
                        .OrderByDescending(x => x.ToplamAdet)
                        .Take(20)
                        .ToList();

                    gridEnCok.Columns.Clear();
                    gridEnCok.Rows.Clear();
                    gridEnCok.Columns.Add("Sira", "#");
                    gridEnCok.Columns.Add("IlacAdi", "İlaç Adı");
                    gridEnCok.Columns.Add("Kategori", "Kategori");
                    gridEnCok.Columns.Add("ToplamAdet", "Satılan Adet");
                    gridEnCok.Columns.Add("ToplamCiro", "Ciro");
                    gridEnCok.Columns["Sira"].Width = 45;
                    gridEnCok.Columns["IlacAdi"].Width = 250;
                    gridEnCok.Columns["Kategori"].Width = 150;
                    gridEnCok.Columns["ToplamAdet"].Width = 120;
                    gridEnCok.Columns["ToplamCiro"].Width = 130;

                    int sira = 1;
                    foreach (var item in enCok)
                    {
                        ilacMap.TryGetValue(item.IlacId, out Ilac ilac);
                        string ad = ilac != null ? ilac.IlacAdi : "-";
                        string kat = ilac?.Kategori != null ? ilac.Kategori.KategoriAdi : "-";
                        gridEnCok.Rows.Add(sira++, ad, kat,
                            item.ToplamAdet, "₺" + item.ToplamCiro.ToString("N2"));
                    }

                    // ✅ DÜZELTME: Kategori bazlı rapor — artık ilac dictionary'den geliyor,
                    //    her satır için ayrı db sorgusu yok (eski kodda her eleman için
                    //    db.Ilaclar.Find() + db.Kategoriler.Find() çağrılıyordu).
                    var kategoriRapor = detaylar
                        .GroupBy(x =>
                        {
                            ilacMap.TryGetValue(x.IlacId, out Ilac ilac);
                            return ilac?.Kategori?.KategoriAdi ?? "Kategorisiz";
                        })
                        .Select(g => new
                        {
                            Kategori = g.Key,
                            ToplamAdet = g.Sum(x => x.Adet),
                            ToplamCiro = g.Sum(x => x.Adet * x.BirimFiyat)
                        })
                        .OrderByDescending(x => x.ToplamCiro)
                        .ToList();

                    gridKategori.Columns.Clear();
                    gridKategori.Rows.Clear();
                    gridKategori.Columns.Add("Kategori", "Kategori");
                    gridKategori.Columns.Add("ToplamAdet", "Satılan Adet");
                    gridKategori.Columns.Add("ToplamCiro", "Ciro");
                    gridKategori.Columns.Add("Pay", "Ciro Payı %");
                    gridKategori.Columns["Kategori"].Width = 200;
                    gridKategori.Columns["ToplamAdet"].Width = 130;
                    gridKategori.Columns["ToplamCiro"].Width = 150;
                    gridKategori.Columns["Pay"].Width = 130;

                    decimal genelCiro = kategoriRapor.Sum(x => x.ToplamCiro);
                    foreach (var item in kategoriRapor)
                    {
                        double pay = genelCiro > 0
                            ? Math.Round((double)(item.ToplamCiro / genelCiro * 100), 1) : 0;
                        gridKategori.Rows.Add(
                            item.Kategori,
                            item.ToplamAdet,
                            "₺" + item.ToplamCiro.ToString("N2"),
                            "%" + pay.ToString("N1")
                        );
                    }

                    db = raporDb; // SelectionChanged gibi event'ler için tut
                } // ← raporDb.Dispose()
            }
            catch (Exception ex)
            {
                DbHelper.HataGoster(ex, "Rapor Hatası");
            }
        }

        // ===== BAR GRAFİK =====
        private void PnlGrafik_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (gunlukVeriler == null || gunlukVeriler.Count == 0)
            {
                g.DrawString("Bu tarih aralığında satış verisi bulunamadı.",
                    new Font("Segoe UI", 12f), Brushes.Gray,
                    new PointF(pnlGrafik.Width / 2 - 180, pnlGrafik.Height / 2));
                return;
            }

            int sol = 80, sag = 30, ust = 30, alt = 60;
            int genislik = pnlGrafik.Width - sol - sag;
            int yukseklik = pnlGrafik.Height - ust - alt;

            decimal maxCiro = gunlukVeriler.Max(x => x.Ciro);
            if (maxCiro == 0) maxCiro = 1;

            // Izgara çizgileri
            int izgara = 5;
            Pen izgaraKalem = new Pen(Color.FromArgb(230, 230, 230), 1);
            Font kucukFont = new Font("Segoe UI", 7.5f);
            Brush grayBrush = new SolidBrush(Color.FromArgb(120, 120, 120));

            for (int i = 0; i <= izgara; i++)
            {
                int y = ust + (int)(yukseklik * i / izgara);
                g.DrawLine(izgaraKalem, sol, y, sol + genislik, y);
                decimal deger = maxCiro * (izgara - i) / izgara;
                g.DrawString("₺" + deger.ToString("N0"), kucukFont, grayBrush,
                    new PointF(2, y - 8));
            }

            // Eksenler
            Pen eksenKalem = new Pen(Color.FromArgb(180, 180, 180), 1);
            g.DrawLine(eksenKalem, sol, ust, sol, ust + yukseklik);
            g.DrawLine(eksenKalem, sol, ust + yukseklik, sol + genislik, ust + yukseklik);

            // Bar'lar
            int n = gunlukVeriler.Count;
            float barGenislik = Math.Max(8, Math.Min(50, (float)genislik / n * 0.65f));
            float aralik = (float)genislik / n;

            Color barRenk = Color.FromArgb(111, 66, 193);
            Color barHover = Color.FromArgb(140, 100, 220);

            for (int i = 0; i < n; i++)
            {
                var veri = gunlukVeriler[i];
                float x = sol + i * aralik + (aralik - barGenislik) / 2;
                float barYukseklik = (float)(veri.Ciro / maxCiro) * yukseklik;
                float y = ust + yukseklik - barYukseklik;

                // Bar gölge
                using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new RectangleF(x, y, barGenislik, barYukseklik),
                    barHover, barRenk,
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical))
                {
                    g.FillRectangle(brush, x, y, barGenislik, barYukseklik);
                }

                // Ciro değeri bar üstünde
                if (barGenislik > 20)
                {
                    string ciroText = "₺" + veri.Ciro.ToString("N0");
                    SizeF textSize = g.MeasureString(ciroText, kucukFont);
                    g.DrawString(ciroText, kucukFont, new SolidBrush(Color.FromArgb(80, 80, 80)),
                        x + barGenislik / 2 - textSize.Width / 2, y - 16);
                }

                // X ekseni tarih
                string tarihText = n <= 15
                    ? veri.Tarih.ToString("dd.MM")
                    : veri.Tarih.ToString("dd/MM");
                SizeF ts = g.MeasureString(tarihText, kucukFont);
                g.DrawString(tarihText, kucukFont, grayBrush,
                    x + barGenislik / 2 - ts.Width / 2,
                    ust + yukseklik + 8);
            }

            // Başlık
            Font baslikFont = new Font("Segoe UI", 11f, FontStyle.Bold);
            g.DrawString("Günlük Ciro Grafiği", baslikFont,
                new SolidBrush(Color.FromArgb(60, 60, 60)), new PointF(sol, 5));
        }
    }
}
