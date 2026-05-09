using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EczaneOtomasyon
{
    public partial class SatisGecmisiForm : Form
    {
        EczaneContext db = new EczaneContext();

        public SatisGecmisiForm()
        {
            InitializeComponent();
            FormuAyarla();
        }

        DataGridView gridSatislar, gridDetay;
        Label lblToplamSatis, lblToplamCiro;
        DateTimePicker dtpBaslangic, dtpBitis;
        TextBox txtArama;

        private void FormuAyarla()
        {
            this.Text = "Satış Geçmişi";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            // Başlık paneli
            Panel pnlBaslik = new Panel();
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Height = 60;
            pnlBaslik.BackColor = Color.FromArgb(0, 123, 255);

            Label lblBaslik = new Label();
            lblBaslik.Text = "📋 Satış Geçmişi";
            lblBaslik.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.AutoSize = true;
            pnlBaslik.Controls.Add(lblBaslik);

            // Filtre paneli
            Panel pnlFiltre = new Panel();
            pnlFiltre.Dock = DockStyle.Top;
            pnlFiltre.Height = 100;
            pnlFiltre.BackColor = Color.White;
            pnlFiltre.Padding = new Padding(10, 8, 10, 8);

            // --- Satır 1: Tarih filtresi ---
            Label lblBas = new Label();
            lblBas.Text = "Başlangıç:";
            lblBas.Location = new Point(15, 12);
            lblBas.AutoSize = true;
            lblBas.ForeColor = Color.FromArgb(60, 60, 60);

            dtpBaslangic = new DateTimePicker();
            dtpBaslangic.Location = new Point(90, 8);
            dtpBaslangic.Size = new Size(140, 28);
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Value = DateTime.Now.AddMonths(-1);

            Label lblBit = new Label();
            lblBit.Text = "Bitiş:";
            lblBit.Location = new Point(245, 12);
            lblBit.AutoSize = true;
            lblBit.ForeColor = Color.FromArgb(60, 60, 60);

            dtpBitis = new DateTimePicker();
            dtpBitis.Location = new Point(290, 8);
            dtpBitis.Size = new Size(140, 28);
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Value = DateTime.Now;

            Button btnFiltrele = new Button();
            btnFiltrele.Text = "🔍 Filtrele";
            btnFiltrele.Location = new Point(445, 6);
            btnFiltrele.Size = new Size(100, 32);
            btnFiltrele.BackColor = Color.FromArgb(0, 123, 255);
            btnFiltrele.ForeColor = Color.White;
            btnFiltrele.FlatStyle = FlatStyle.Flat;
            btnFiltrele.FlatAppearance.BorderSize = 0;
            btnFiltrele.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnFiltrele.Cursor = Cursors.Hand;
            btnFiltrele.Click += BtnFiltrele_Click;

            Button btnTumunu = new Button();
            btnTumunu.Text = "📋 Tümü";
            btnTumunu.Location = new Point(555, 6);
            btnTumunu.Size = new Size(90, 32);
            btnTumunu.BackColor = Color.FromArgb(108, 117, 125);
            btnTumunu.ForeColor = Color.White;
            btnTumunu.FlatStyle = FlatStyle.Flat;
            btnTumunu.FlatAppearance.BorderSize = 0;
            btnTumunu.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnTumunu.Cursor = Cursors.Hand;
            btnTumunu.Click += (s, e) => { SatislariYukle(); };

            lblToplamSatis = new Label();
            lblToplamSatis.Text = "Toplam Satış: 0";
            lblToplamSatis.Location = new Point(680, 12);
            lblToplamSatis.AutoSize = true;
            lblToplamSatis.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblToplamSatis.ForeColor = Color.FromArgb(0, 123, 255);

            lblToplamCiro = new Label();
            lblToplamCiro.Text = "Toplam Ciro: ₺0,00";
            lblToplamCiro.Location = new Point(820, 12);
            lblToplamCiro.AutoSize = true;
            lblToplamCiro.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblToplamCiro.ForeColor = Color.FromArgb(40, 167, 69);

            // --- Satır 2: Arama + butonlar ---
            Label lblArama = new Label();
            lblArama.Text = "Arama:";
            lblArama.Location = new Point(15, 55);
            lblArama.AutoSize = true;
            lblArama.ForeColor = Color.FromArgb(60, 60, 60);

            txtArama = new TextBox();
            txtArama.Location = new Point(68, 51);
            txtArama.Size = new Size(220, 28);
            txtArama.Font = new Font("Segoe UI", 9.5f);
            txtArama.BorderStyle = BorderStyle.FixedSingle;
            txtArama.TextChanged += (s, e) => SatislariYukle();

            Button btnSil = new Button();
            btnSil.Text = "🗑 Satışı Sil";
            btnSil.Location = new Point(305, 49);
            btnSil.Size = new Size(120, 32);
            btnSil.BackColor = Color.FromArgb(220, 53, 69);
            btnSil.ForeColor = Color.White;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnSil.Cursor = Cursors.Hand;
            btnSil.Click += BtnSatisSil_Click;

            Button btnFis = new Button();
            btnFis.Text = "🧾 Fiş Görüntüle";
            btnFis.Location = new Point(435, 49);
            btnFis.Size = new Size(135, 32);
            btnFis.BackColor = Color.FromArgb(40, 167, 69);
            btnFis.ForeColor = Color.White;
            btnFis.FlatStyle = FlatStyle.Flat;
            btnFis.FlatAppearance.BorderSize = 0;
            btnFis.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnFis.Cursor = Cursors.Hand;
            btnFis.Click += BtnFis_Click;

            pnlFiltre.Controls.Add(lblBas);
            pnlFiltre.Controls.Add(dtpBaslangic);
            pnlFiltre.Controls.Add(lblBit);
            pnlFiltre.Controls.Add(dtpBitis);
            pnlFiltre.Controls.Add(btnFiltrele);
            pnlFiltre.Controls.Add(btnTumunu);
            pnlFiltre.Controls.Add(lblToplamSatis);
            pnlFiltre.Controls.Add(lblToplamCiro);
            pnlFiltre.Controls.Add(lblArama);
            pnlFiltre.Controls.Add(txtArama);
            pnlFiltre.Controls.Add(btnSil);
            pnlFiltre.Controls.Add(btnFis);

            // Üst grid — satışlar
            Panel pnlUstGrid = new Panel();
            pnlUstGrid.Dock = DockStyle.Top;
            pnlUstGrid.Height = 260;
            pnlUstGrid.Padding = new Padding(10, 5, 10, 5);
            pnlUstGrid.BackColor = Color.White;

            Label lblSatislar = new Label();
            lblSatislar.Text = "Satışlar — bir satışa tıklayarak detayları görebilirsiniz";
            lblSatislar.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblSatislar.ForeColor = Color.FromArgb(60, 60, 60);
            lblSatislar.Location = new Point(10, 5);
            lblSatislar.AutoSize = true;

            gridSatislar = new DataGridView();
            gridSatislar.Location = new Point(10, 28);
            gridSatislar.Size = new Size(1060, 220);
            gridSatislar.BackgroundColor = Color.White;
            gridSatislar.BorderStyle = BorderStyle.None;
            gridSatislar.RowHeadersVisible = false;
            gridSatislar.AllowUserToAddRows = false;
            gridSatislar.ReadOnly = true;
            gridSatislar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridSatislar.MultiSelect = false;
            gridSatislar.Font = new Font("Segoe UI", 9.5f);
            gridSatislar.RowTemplate.Height = 34;
            gridSatislar.GridColor = Color.FromArgb(230, 230, 230);
            gridSatislar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridSatislar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 123, 255);
            gridSatislar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridSatislar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            gridSatislar.ColumnHeadersHeight = 38;
            gridSatislar.EnableHeadersVisualStyles = false;
            gridSatislar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 123, 255);
            gridSatislar.DefaultCellStyle.SelectionForeColor = Color.White;
            gridSatislar.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            gridSatislar.SelectionChanged += GridSatislar_SelectionChanged;

            pnlUstGrid.Controls.Add(lblSatislar);
            pnlUstGrid.Controls.Add(gridSatislar);

            // Alt grid — detay
            Panel pnlAltGrid = new Panel();
            pnlAltGrid.Dock = DockStyle.Fill;
            pnlAltGrid.Padding = new Padding(10, 5, 10, 10);
            pnlAltGrid.BackColor = Color.FromArgb(245, 247, 250);

            Label lblDetay = new Label();
            lblDetay.Text = "Seçili Satışın Detayı";
            lblDetay.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblDetay.ForeColor = Color.FromArgb(60, 60, 60);
            lblDetay.Location = new Point(10, 5);
            lblDetay.AutoSize = true;

            gridDetay = new DataGridView();
            gridDetay.Location = new Point(10, 28);
            gridDetay.Size = new Size(1060, 200);
            gridDetay.BackgroundColor = Color.White;
            gridDetay.BorderStyle = BorderStyle.None;
            gridDetay.RowHeadersVisible = false;
            gridDetay.AllowUserToAddRows = false;
            gridDetay.ReadOnly = true;
            gridDetay.Font = new Font("Segoe UI", 9.5f);
            gridDetay.RowTemplate.Height = 34;
            gridDetay.GridColor = Color.FromArgb(230, 230, 230);
            gridDetay.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            gridDetay.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 58, 64);
            gridDetay.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridDetay.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            gridDetay.ColumnHeadersHeight = 38;
            gridDetay.EnableHeadersVisualStyles = false;
            gridDetay.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            pnlAltGrid.Controls.Add(lblDetay);
            pnlAltGrid.Controls.Add(gridDetay);

            this.Controls.Add(pnlAltGrid);
            this.Controls.Add(pnlUstGrid);
            this.Controls.Add(pnlFiltre);
            this.Controls.Add(pnlBaslik);

            this.Load += SatisGecmisiForm_Load;
        }

        private void SatisGecmisiForm_Load(object sender, EventArgs e)
        {
            SatislariYukle();
        }

        private void SatislariYukle(DateTime? baslangic = null, DateTime? bitis = null)
        {
            gridSatislar.Columns.Clear();
            gridSatislar.Rows.Clear();

            // ✅ DÜZELTME: Her yükleme kendi using bloğunda çalışır.
            //    Eski kodda db field'ı her seferinde new EczaneContext() ile eziliyordu
            //    ama eskisi dispose edilmiyordu.
            using (var yukleDb = DbHelper.Yeni())
            {
                var satislar = yukleDb.Satislar.OrderByDescending(x => x.SatisTarihi).ToList();

                if (baslangic.HasValue)
                    satislar = satislar.Where(x => x.SatisTarihi >= baslangic.Value).ToList();
                if (bitis.HasValue)
                    satislar = satislar.Where(x => x.SatisTarihi <= bitis.Value.AddDays(1)).ToList();

                // Arama filtresi
                if (!string.IsNullOrWhiteSpace(txtArama?.Text))
                {
                    string aranan = txtArama.Text.ToLower();
                    satislar = satislar.Where(x =>
                        x.SatisId.ToString().Contains(aranan) ||
                        (x.Notlar != null && x.Notlar.ToLower().Contains(aranan))
                    ).ToList();
                }

                gridSatislar.Columns.Add("SatisId", "Satış No");
                gridSatislar.Columns.Add("Tarih", "Tarih");
                gridSatislar.Columns.Add("ToplamTutar", "Toplam Tutar");
                gridSatislar.Columns.Add("UrunSayisi", "Ürün Çeşidi");
                gridSatislar.Columns.Add("Notlar", "Notlar");

                gridSatislar.Columns["SatisId"].Width = 80;
                gridSatislar.Columns["Tarih"].Width = 160;
                gridSatislar.Columns["ToplamTutar"].Width = 130;
                gridSatislar.Columns["UrunSayisi"].Width = 110;
                gridSatislar.Columns["Notlar"].Width = 400;

                // ✅ N+1 düzeltmesi: SatisDetay sayısı ayrı ayrı sorgulanmıyor,
                //    Include ile önceden yükleniyor.
                var satisIdler = satislar.Select(s => s.SatisId).ToList();
                var detaySayilari = yukleDb.SatisDetaylar
                    .Where(d => satisIdler.Contains(d.SatisId))
                    .GroupBy(d => d.SatisId)
                    .Select(g => new { SatisId = g.Key, Sayi = g.Count() })
                    .ToDictionary(x => x.SatisId, x => x.Sayi);

                foreach (var s in satislar)
                {
                    detaySayilari.TryGetValue(s.SatisId, out int urunSayisi);
                    gridSatislar.Rows.Add(
                        s.SatisId,
                        s.SatisTarihi.ToString("dd.MM.yyyy HH:mm"),
                        "₺" + s.ToplamTutar.ToString("N2"),
                        urunSayisi,
                        s.Notlar ?? "-"
                    );
                }

                decimal toplamCiro = satislar.Sum(x => x.ToplamTutar);
                lblToplamSatis.Text = $"Toplam Satış: {satislar.Count}";
                lblToplamCiro.Text = $"Toplam Ciro: ₺{toplamCiro:N2}";

                // db field'ını güncelle — GridSatislar_SelectionChanged için gerekli
                db = yukleDb;
            }
        }

        private void GridSatislar_SelectionChanged(object sender, EventArgs e)
        {
            if (gridSatislar.SelectedRows.Count == 0) return;

            int satisId = (int)gridSatislar.SelectedRows[0].Cells["SatisId"].Value;

            gridDetay.Columns.Clear();
            gridDetay.Rows.Clear();

            gridDetay.Columns.Add("IlacAdi", "İlaç Adı");
            gridDetay.Columns.Add("BirimFiyat", "Birim Fiyat");
            gridDetay.Columns.Add("Adet", "Adet");
            gridDetay.Columns.Add("Toplam", "Toplam");

            gridDetay.Columns["IlacAdi"].Width = 300;
            gridDetay.Columns["BirimFiyat"].Width = 150;
            gridDetay.Columns["Adet"].Width = 100;
            gridDetay.Columns["Toplam"].Width = 150;

            var detaylar = db.SatisDetaylar
                .Include("Ilac")
                .Where(x => x.SatisId == satisId)
                .ToList();

            foreach (var d in detaylar)
            {
                gridDetay.Rows.Add(
                    d.Ilac != null ? d.Ilac.IlacAdi : "-",
                    "₺" + d.BirimFiyat.ToString("N2"),
                    d.Adet,
                    "₺" + (d.BirimFiyat * d.Adet).ToString("N2")
                );
            }
        }

        private void BtnFiltrele_Click(object sender, EventArgs e)
        {
            SatislariYukle(dtpBaslangic.Value, dtpBitis.Value);
        }

        // ===== SATIŞ SİL =====
        private void BtnSatisSil_Click(object sender, EventArgs e)
        {
            if (gridSatislar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek satışı seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int satisId = (int)gridSatislar.SelectedRows[0].Cells["SatisId"].Value;
            string tarih = gridSatislar.SelectedRows[0].Cells["Tarih"].Value.ToString();
            string tutar = gridSatislar.SelectedRows[0].Cells["ToplamTutar"].Value.ToString();

            // ✅ DÜZELTME: Eski kodda "Stok geri yüklenmeyecektir!" uyarısı vardı
            // ama stok gerçekten geri yüklenmiyordu — bu bir iş mantığı hatasıydı.
            // Artık satış silinince ilgili ilaçların stoğu geri yükleniyor.
            if (MessageBox.Show(
                $"Satış No: {satisId}\nTarih: {tarih}\nTutar: {tutar}\n\n" +
                $"Bu satışı silmek istediğinize emin misiniz?\n" +
                $"(İlgili ilaçların stoğu otomatik geri yüklenecektir.)",
                "Satış Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var yeniDb = DbHelper.Yeni())
                    {
                        // 1) Detayları çek (stok geri yükleme için gerekli)
                        var detaylar = yeniDb.SatisDetaylar
                            .Where(x => x.SatisId == satisId).ToList();

                        // 2) Her kalem için stok geri yükle
                        foreach (var detay in detaylar)
                        {
                            var ilac = yeniDb.Ilaclar.Find(detay.IlacId);
                            if (ilac != null)
                                ilac.StokAdedi += detay.Adet;
                        }

                        // 3) Detayları sil
                        yeniDb.SatisDetaylar.RemoveRange(detaylar);

                        // 4) Satışı sil
                        var satis = yeniDb.Satislar.Find(satisId);
                        if (satis != null)
                            yeniDb.Satislar.Remove(satis);

                        // 5) Stok güncellemesi + silme tek transaction'da kaydet
                        yeniDb.SaveChanges();
                    }

                    gridDetay.Rows.Clear();
                    gridDetay.Columns.Clear();
                    SatislariYukle();
                    MessageBox.Show(
                        "Satış başarıyla silindi!\nİlaç stokları geri yüklendi.",
                        "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    DbHelper.HataGoster(ex, "Silme Hatası");
                }
            }
        }

        // ===== FİŞ GÖRÜNTÜLE =====
        private void BtnFis_Click(object sender, EventArgs e)
        {
            if (gridSatislar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir satış seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int satisId = (int)gridSatislar.SelectedRows[0].Cells["SatisId"].Value;
            string tarih = gridSatislar.SelectedRows[0].Cells["Tarih"].Value.ToString();
            string tutar = gridSatislar.SelectedRows[0].Cells["ToplamTutar"].Value.ToString();
            string notlar = gridSatislar.SelectedRows[0].Cells["Notlar"].Value.ToString();

            var detaylar = db.SatisDetaylar
                .Include("Ilac")
                .Where(x => x.SatisId == satisId)
                .ToList();

            // Fiş formu oluştur
            Form fisForm = new Form();
            fisForm.Text = $"Fiş — Satış No: {satisId}";
            fisForm.Size = new Size(420, 520);
            fisForm.StartPosition = FormStartPosition.CenterParent;
            fisForm.BackColor = Color.White;
            fisForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            fisForm.MaximizeBox = false;

            RichTextBox rtb = new RichTextBox();
            rtb.Dock = DockStyle.Fill;
            rtb.Font = new Font("Courier New", 10f);
            rtb.ReadOnly = true;
            rtb.BackColor = Color.White;
            rtb.BorderStyle = BorderStyle.None;

            string fis = "";
            fis += "================================\n";
            fis += "        ECZANE OTOMASYON\n";
            fis += "================================\n";
            fis += $"Satış No : {satisId}\n";
            fis += $"Tarih    : {tarih}\n";
            fis += "--------------------------------\n";
            fis += $"{"İlaç Adı",-22} {"Adet",4} {"Tutar",8}\n";
            fis += "--------------------------------\n";

            foreach (var d in detaylar)
            {
                string ad = d.Ilac != null ? d.Ilac.IlacAdi : "-";
                if (ad.Length > 20) ad = ad.Substring(0, 20);
                fis += $"{ad,-22} {d.Adet,4} {("₺" + (d.BirimFiyat * d.Adet).ToString("N2")),8}\n";
            }

            fis += "================================\n";
            fis += $"TOPLAM         : {tutar,15}\n";
            fis += "================================\n";

            if (notlar != "-")
                fis += $"Not: {notlar}\n";

            fis += "\n   Bizi tercih ettiğiniz için\n";
            fis += "        teşekkür ederiz!\n";
            fis += "================================\n";

            rtb.Text = fis;

            Button btnKapat = new Button();
            btnKapat.Text = "Kapat";
            btnKapat.Dock = DockStyle.Bottom;
            btnKapat.Height = 36;
            btnKapat.BackColor = Color.FromArgb(108, 117, 125);
            btnKapat.ForeColor = Color.White;
            btnKapat.FlatStyle = FlatStyle.Flat;
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnKapat.Click += (s, ev) => fisForm.Close();

            fisForm.Controls.Add(rtb);
            fisForm.Controls.Add(btnKapat);
            fisForm.ShowDialog();
        }
    }
}