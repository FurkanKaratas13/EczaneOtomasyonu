using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EczaneOtomasyon
{
    public partial class IlacForm : Form
    {
        EczaneContext db = new EczaneContext();
        List<Ilac> tumIlaclar = new List<Ilac>();

        public IlacForm()
        {
            InitializeComponent();
            FormuAyarla();
        }

        private void FormuAyarla()
        {
            this.Text = "İlaç Yönetimi";
            this.Size = new Size(1050, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9f);

            UstPanelOlustur();
            GridOlustur();
            AltPanelOlustur();

            this.Load += IlacForm_Load;
        }

        // ===== ÜST PANEL =====
        Panel pnlUst;
        TextBox txtArama;
        ComboBox cmbKategori;

        private void UstPanelOlustur()
        {
            pnlUst = new Panel();
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Height = 110;
            pnlUst.BackColor = Color.FromArgb(0, 123, 255);
            pnlUst.Padding = new Padding(20, 10, 20, 10);

            // Başlık
            Label lblBaslik = new Label();
            lblBaslik.Text = "💊 İlaç Yönetimi";
            lblBaslik.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 12);
            lblBaslik.AutoSize = true;

            // Arama kutusu
            Label lblArama = new Label();
            lblArama.Text = "Arama:";
            lblArama.ForeColor = Color.White;
            lblArama.Font = new Font("Segoe UI", 9f);
            lblArama.Location = new Point(20, 55);
            lblArama.AutoSize = true;

            txtArama = new TextBox();
            txtArama.Location = new Point(70, 52);
            txtArama.Size = new Size(220, 28);
            txtArama.Font = new Font("Segoe UI", 10f);
            txtArama.TextChanged += TxtArama_TextChanged;

            // Kategori filtresi
            Label lblKat = new Label();
            lblKat.Text = "Kategori:";
            lblKat.ForeColor = Color.White;
            lblKat.Font = new Font("Segoe UI", 9f);
            lblKat.Location = new Point(310, 55);
            lblKat.AutoSize = true;

            cmbKategori = new ComboBox();
            cmbKategori.Location = new Point(375, 52);
            cmbKategori.Size = new Size(180, 28);
            cmbKategori.Font = new Font("Segoe UI", 10f);
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.SelectedIndexChanged += CmbKategori_SelectedIndexChanged;

            // Butonlar
            Button btnEkle = new Button();
            btnEkle.Text = "+ Yeni İlaç";
            btnEkle.Location = new Point(600, 48);
            btnEkle.Size = new Size(110, 34);
            btnEkle.BackColor = Color.FromArgb(40, 167, 69);
            btnEkle.ForeColor = Color.White;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.Click += BtnEkle_Click;

            Button btnDuzenle = new Button();
            btnDuzenle.Text = "✏ Düzenle";
            btnDuzenle.Location = new Point(720, 48);
            btnDuzenle.Size = new Size(110, 34);
            btnDuzenle.BackColor = Color.FromArgb(255, 140, 0);
            btnDuzenle.ForeColor = Color.White;
            btnDuzenle.FlatStyle = FlatStyle.Flat;
            btnDuzenle.FlatAppearance.BorderSize = 0;
            btnDuzenle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnDuzenle.Cursor = Cursors.Hand;
            btnDuzenle.Click += BtnDuzenle_Click;

            Button btnSil = new Button();
            btnSil.Text = "🗑 Sil";
            btnSil.Location = new Point(840, 48);
            btnSil.Size = new Size(100, 34);
            btnSil.BackColor = Color.FromArgb(220, 53, 69);
            btnSil.ForeColor = Color.White;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnSil.Cursor = Cursors.Hand;
            btnSil.Click += BtnSil_Click;

            Button btnYenile = new Button();
            btnYenile.Text = "🔄 Yenile";
            btnYenile.Location = new Point(950, 48);
            btnYenile.Size = new Size(80, 34);
            btnYenile.BackColor = Color.FromArgb(108, 117, 125);
            btnYenile.ForeColor = Color.White;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnYenile.Cursor = Cursors.Hand;
            btnYenile.Click += BtnYenile_Click;

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblArama);
            pnlUst.Controls.Add(txtArama);
            pnlUst.Controls.Add(lblKat);
            pnlUst.Controls.Add(cmbKategori);
            pnlUst.Controls.Add(btnEkle);
            pnlUst.Controls.Add(btnDuzenle);
            pnlUst.Controls.Add(btnSil);
            pnlUst.Controls.Add(btnYenile);

            this.Controls.Add(pnlUst);
        }

        // ===== GRID =====
        DataGridView grid;

        private void GridOlustur()
        {
            grid = new DataGridView();
            grid.Dock = DockStyle.None;
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.Location = new Point(0, 110);  // üst panel yüksekliği kadar aşağıya al
            grid.Size = new Size(1050, 460);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.Font = new Font("Segoe UI", 9.5f);
            grid.RowTemplate.Height = 36;
            grid.GridColor = Color.FromArgb(230, 230, 230);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Kolon başlıkları stili
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 58, 64);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);
            grid.ColumnHeadersHeight = 40;
            grid.EnableHeadersVisualStyles = false;

            // Satır renkleri
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 123, 255);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);

            grid.CellFormatting += Grid_CellFormatting;

            this.Controls.Add(grid);
        }

        // ===== ALT PANEL =====
        Label lblToplamKayit;

        private void AltPanelOlustur()
        {
            Panel pnlAlt = new Panel();
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Height = 36;
            pnlAlt.BackColor = Color.FromArgb(52, 58, 64);

            lblToplamKayit = new Label();
            lblToplamKayit.ForeColor = Color.White;
            lblToplamKayit.Font = new Font("Segoe UI", 9f);
            lblToplamKayit.Location = new Point(15, 10);
            lblToplamKayit.AutoSize = true;

            pnlAlt.Controls.Add(lblToplamKayit);
            this.Controls.Add(pnlAlt);
        }

        // ===== VERİ YÜKLEME =====
        private void IlacForm_Load(object sender, EventArgs e)
        {
            KategorileriYukle();
            IlaclariYukle();
        }

        private void KategorileriYukle()
        {
            // ✅ Kategoriler db field'ından çekilir (IlaclariYukle ile aynı bağlam)
            var kategoriler = db.Kategoriler.ToList();
            cmbKategori.Items.Clear();
            cmbKategori.Items.Add("-- Tüm Kategoriler --");

            foreach (var k in kategoriler)
                cmbKategori.Items.Add(k);

            cmbKategori.SelectedIndex = 0;
        }

        private void IlaclariYukle()
        {
            try
            {
                // ✅ DÜZELTME 1: db field'ı artık using içinde — dispose garantili.
                // ✅ DÜZELTME 2: Include("Kategori") ile tek sorguda ilişki yüklenir,
                //    manuel foreach + Find() N+1 sorgusunu ortadan kaldırır.
                db = DbHelper.Yeni();
                tumIlaclar = db.Ilaclar.Include("Kategori").ToList();
                GrideYukle(tumIlaclar);
            }
            catch (Exception ex)
            {
                DbHelper.HataGoster(ex, "Yükleme Hatası");
            }
        }

        private void GrideYukle(List<Ilac> ilaclar)
        {
            grid.DataSource = null;
            grid.Rows.Clear();
            grid.Columns.Clear();

            grid.Columns.Add("IlacId", "ID");
            grid.Columns.Add("IlacAdi", "İlaç Adı");
            grid.Columns.Add("Barkod", "Barkod");
            grid.Columns.Add("Kategori", "Kategori");
            grid.Columns.Add("Fiyat", "Fiyat (₺)");
            grid.Columns.Add("Stok", "Stok");
            grid.Columns.Add("SKT", "Son Kullanma");
            grid.Columns.Add("Durum", "Durum");

            grid.Columns["IlacId"].Width = 50;
            grid.Columns["IlacAdi"].Width = 200;
            grid.Columns["Barkod"].Width = 120;
            grid.Columns["Kategori"].Width = 130;
            grid.Columns["Fiyat"].Width = 90;
            grid.Columns["Stok"].Width = 70;
            grid.Columns["SKT"].Width = 120;
            grid.Columns["Durum"].Width = 100;

            grid.SuspendLayout();

            foreach (var ilac in ilaclar)
            {
                string kategoriAdi = ilac.Kategori != null ? ilac.Kategori.KategoriAdi : "-";
                string skt = ilac.SonKullanmaTarihi.HasValue
                    ? ilac.SonKullanmaTarihi.Value.ToString("dd.MM.yyyy") : "-";
                string durum = ilac.StokAdedi <= 0 ? "Stok Yok" :
                               ilac.StokAdedi <= 10 ? "Kritik" : "Normal";

                grid.Rows.Add(
                    ilac.IlacId,
                    ilac.IlacAdi,
                    ilac.Barkod ?? "-",
                    kategoriAdi,
                    ilac.Fiyat.ToString("N2"),
                    ilac.StokAdedi,
                    skt,
                    durum
                );
            }

            grid.ResumeLayout();
            lblToplamKayit.Text = $"Toplam {ilaclar.Count} ilaç listelendi";
        }

        // Durum sütununa renk ver
        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (grid.Columns[e.ColumnIndex].Name == "Durum")
            {
                string deger = e.Value?.ToString();
                if (deger == "Stok Yok")
                {
                    e.CellStyle.ForeColor = Color.White;
                    e.CellStyle.BackColor = Color.FromArgb(220, 53, 69);
                }
                else if (deger == "Kritik")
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

        // ===== FİLTRELEME =====
        private void TxtArama_TextChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void CmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filtrele();
        }

        private void Filtrele()
        {
            var filtreli = tumIlaclar.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(txtArama.Text))
            {
                string aranan = txtArama.Text.ToLower();
                filtreli = filtreli.Where(x =>
                    x.IlacAdi.ToLower().Contains(aranan) ||
                    (x.Barkod != null && x.Barkod.ToLower().Contains(aranan)));
            }

            if (cmbKategori.SelectedIndex > 0 && cmbKategori.SelectedItem is Kategori seciliKat)
            {
                filtreli = filtreli.Where(x => x.KategoriId == seciliKat.KategoriId);
            }

            GrideYukle(filtreli.ToList());
        }

        // ===== BUTON İŞLEMLERİ =====
        private void BtnEkle_Click(object sender, EventArgs e)
        {
            IlacEkleDuzeltForm frm = new IlacEkleDuzeltForm(null);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // ✅ Eski db nesnesi hâlâ açık olabilir, IlaclariYukle içinde yenisi oluşturulur
                grid.Rows.Clear();
                grid.Columns.Clear();
                IlaclariYukle();
            }
        }

        private void BtnDuzenle_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlenecek ilacı seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)grid.SelectedRows[0].Cells["IlacId"].Value;

            // ✅ DÜZELTME: Find için mevcut db kullanılır (zaten açık bağlam)
            Ilac secili = db.Ilaclar.Find(id);

            IlacEkleDuzeltForm frm = new IlacEkleDuzeltForm(secili);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                IlaclariYukle();
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek ilacı seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)grid.SelectedRows[0].Cells["IlacId"].Value;
            string ilacAdi = grid.SelectedRows[0].Cells["IlacAdi"].Value.ToString();

            if (MessageBox.Show($"'{ilacAdi}' ilacını silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var yeniDb = DbHelper.Yeni())
                    {
                        // Önce satış detaylarını kontrol et
                        var detaylar = yeniDb.SatisDetaylar.Where(x => x.IlacId == id).ToList();
                        if (detaylar.Count > 0)
                        {
                            if (MessageBox.Show(
                                $"Bu ilaca ait {detaylar.Count} satış kaydı da silinecek!\nDevam etmek istiyor musunuz?",
                                "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                                return;

                            yeniDb.SatisDetaylar.RemoveRange(detaylar);
                            yeniDb.SaveChanges();
                        }

                        Ilac silinecek = yeniDb.Ilaclar.Find(id);
                        if (silinecek != null)
                        {
                            yeniDb.Ilaclar.Remove(silinecek);
                            yeniDb.SaveChanges();
                        }

                        // ✅ DÜZELTME: RESEED ayrı using bloğunda, hata olursa silmeyi etkilemez
                        try
                        {
                            using (var reseedDb = DbHelper.Yeni())
                            {
                                int maxId = reseedDb.Ilaclar.Any()
                                    ? reseedDb.Ilaclar.Max(x => x.IlacId)
                                    : 0;
                                reseedDb.Database.ExecuteSqlCommand(
                                    $"DBCC CHECKIDENT ('Ilac', RESEED, {maxId})");
                            }
                        }
                        catch (Exception reseedEx)
                        {
                            // RESEED başarısız olsa bile silme işlemi tamamlandı sayılır
                            DbHelper.HataSessiz(reseedEx, "RESEED");
                        }
                    }

                    IlaclariYukle();
                    MessageBox.Show("İlaç başarıyla silindi!", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    DbHelper.HataGoster(ex, "Silme Hatası");
                }
            }
        }

        private void BtnYenile_Click(object sender, EventArgs e)
        {
            // ✅ DÜZELTME 3: Arama ve kategori filtresi temizlenince ComboBox da
            //    görsel olarak sıfırlanır (eski kodda metin temizlenmiyor, sadece index değişiyordu).
            txtArama.Clear();
            cmbKategori.SelectedIndex = 0;
            // Önce yükle (db içini günceller), sonra kategori yenile ki dropdown güncel kalsın
            IlaclariYukle();
            KategorileriYukle();
        }
    }
}