using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EczaneOtomasyon
{
    public partial class KategoriForm : Form
    {
        EczaneContext db = new EczaneContext();

        public KategoriForm()
        {
            InitializeComponent();
            FormuAyarla();
        }

        DataGridView grid;
        TextBox txtAdi, txtAciklama;
        Button btnKaydet;
        int seciliId = -1;

        private void FormuAyarla()
        {
            this.Text = "Kategori Yönetimi";
            this.Size = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            Panel pnlBaslik = new Panel();
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Height = 60;
            pnlBaslik.BackColor = Color.FromArgb(111, 66, 193);

            Label lblBaslik = new Label();
            lblBaslik.Text = "🗂 Kategori Yönetimi";
            lblBaslik.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.AutoSize = true;
            pnlBaslik.Controls.Add(lblBaslik);

            Panel pnlSol = new Panel();
            pnlSol.Width = 280;
            pnlSol.Dock = DockStyle.Left;
            pnlSol.BackColor = Color.White;
            pnlSol.Padding = new Padding(20);

            Label lblAdi = new Label();
            lblAdi.Text = "Kategori Adı: *";
            lblAdi.Location = new Point(20, 80);
            lblAdi.AutoSize = true;
            lblAdi.ForeColor = Color.FromArgb(60, 60, 60);
            lblAdi.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            txtAdi = new TextBox();
            txtAdi.Location = new Point(20, 105);
            txtAdi.Size = new Size(230, 30);
            txtAdi.Font = new Font("Segoe UI", 10f);
            txtAdi.BorderStyle = BorderStyle.FixedSingle;
            txtAdi.MaxLength = 50;
            txtAdi.Enter += (s, e) => txtAdi.BackColor = Color.White;

            Label lblAciklama = new Label();
            lblAciklama.Text = "Açıklama:";
            lblAciklama.Location = new Point(20, 150);
            lblAciklama.AutoSize = true;
            lblAciklama.ForeColor = Color.FromArgb(60, 60, 60);
            lblAciklama.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            txtAciklama = new TextBox();
            txtAciklama.Location = new Point(20, 175);
            txtAciklama.Size = new Size(230, 80);
            txtAciklama.Font = new Font("Segoe UI", 10f);
            txtAciklama.BorderStyle = BorderStyle.FixedSingle;
            txtAciklama.Multiline = true;
            txtAciklama.MaxLength = 200;

            btnKaydet = new Button();
            btnKaydet.Text = "💾 Kaydet";
            btnKaydet.Location = new Point(20, 275);
            btnKaydet.Size = new Size(110, 38);
            btnKaydet.BackColor = Color.FromArgb(111, 66, 193);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.Click += BtnKaydet_Click;

            Button btnTemizle = new Button();
            btnTemizle.Text = "🔄 Temizle";
            btnTemizle.Location = new Point(140, 275);
            btnTemizle.Size = new Size(110, 38);
            btnTemizle.BackColor = Color.FromArgb(108, 117, 125);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Font = new Font("Segoe UI", 10f);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.Click += BtnTemizle_Click;

            Button btnSil = new Button();
            btnSil.Text = "🗑 Seçiliyi Sil";
            btnSil.Location = new Point(20, 325);
            btnSil.Size = new Size(230, 38);
            btnSil.BackColor = Color.FromArgb(220, 53, 69);
            btnSil.ForeColor = Color.White;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnSil.Cursor = Cursors.Hand;
            btnSil.Click += BtnSil_Click;

            // Bilgi etiketi
            Label lblBilgi = new Label();
            lblBilgi.Text = "💡 Düzenlemek için\ngride tıklayın";
            lblBilgi.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);
            lblBilgi.ForeColor = Color.Gray;
            lblBilgi.Location = new Point(20, 380);
            lblBilgi.AutoSize = true;

            pnlSol.Controls.Add(lblAdi);
            pnlSol.Controls.Add(txtAdi);
            pnlSol.Controls.Add(lblAciklama);
            pnlSol.Controls.Add(txtAciklama);
            pnlSol.Controls.Add(btnKaydet);
            pnlSol.Controls.Add(btnTemizle);
            pnlSol.Controls.Add(btnSil);
            pnlSol.Controls.Add(lblBilgi);

            Panel pnlSag = new Panel();
            pnlSag.Dock = DockStyle.Fill;
            pnlSag.Padding = new Padding(10);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.Font = new Font("Segoe UI", 10f);
            grid.RowTemplate.Height = 38;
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
            grid.SelectionChanged += Grid_SelectionChanged;

            pnlSag.Controls.Add(grid);

            this.Controls.Add(pnlSag);
            this.Controls.Add(pnlSol);
            this.Controls.Add(pnlBaslik);

            this.Load += KategoriForm_Load;

            this.KeyPreview = true;
            this.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Escape) Temizle();
            };
        }

        private void KategoriForm_Load(object sender, EventArgs e)
        {
            KategorileriYukle();
        }

        private void KategorileriYukle()
        {
            db = DbHelper.Yeni();
            grid.Columns.Clear();
            grid.Rows.Clear();

            grid.Columns.Add("KategoriId", "ID");
            grid.Columns.Add("KategoriAdi", "Kategori Adı");
            grid.Columns.Add("Aciklama", "Açıklama");
            grid.Columns.Add("IlacSayisi", "İlaç Sayısı");

            grid.Columns["KategoriId"].Width = 50;
            grid.Columns["KategoriAdi"].Width = 180;
            grid.Columns["Aciklama"].Width = 250;
            grid.Columns["IlacSayisi"].Width = 100;

            var kategoriler = db.Kategoriler.ToList();
            foreach (var k in kategoriler)
            {
                int ilacSayisi = db.Ilaclar.Count(x => x.KategoriId == k.KategoriId);
                grid.Rows.Add(k.KategoriId, k.KategoriAdi, k.Aciklama ?? "-", ilacSayisi);
            }

            // ✅ DÜZELTME: Grid yüklenince otomatik ilk satır seçilip alanları dolduruyordu.
            // ClearSelection() ile seçim kaldırılır, Temizle() ile sol panel sıfırlanır.
            grid.ClearSelection();
            Temizle();
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;

            seciliId = (int)grid.SelectedRows[0].Cells["KategoriId"].Value;
            txtAdi.Text = grid.SelectedRows[0].Cells["KategoriAdi"].Value.ToString();
            txtAciklama.Text = grid.SelectedRows[0].Cells["Aciklama"].Value.ToString();
            if (txtAciklama.Text == "-") txtAciklama.Text = "";
            btnKaydet.Text = "💾 Güncelle";
            btnKaydet.BackColor = Color.FromArgb(255, 140, 0);
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            // Boş kontrolü
            if (string.IsNullOrWhiteSpace(txtAdi.Text))
            {
                txtAdi.BackColor = Color.FromArgb(255, 220, 220);
                MessageBox.Show("Kategori adı boş olamaz!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdi.Focus();
                return;
            }

            // Mükerrer kontrolü
            string adiTemiz = txtAdi.Text.Trim().ToLower();
            bool mukerrer = seciliId == -1
                ? db.Kategoriler.Any(x => x.KategoriAdi.ToLower() == adiTemiz)
                : db.Kategoriler.Any(x => x.KategoriAdi.ToLower() == adiTemiz
                    && x.KategoriId != seciliId);

            if (mukerrer)
            {
                txtAdi.BackColor = Color.FromArgb(255, 220, 220);
                MessageBox.Show($"'{txtAdi.Text.Trim()}' adında bir kategori zaten mevcut!",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAdi.Focus();
                return;
            }

            try
            {
                if (seciliId == -1)
                {
                    Kategori yeni = new Kategori();
                    yeni.KategoriAdi = txtAdi.Text.Trim();
                    yeni.Aciklama = txtAciklama.Text.Trim();
                    db.Kategoriler.Add(yeni);
                    db.SaveChanges();
                    MessageBox.Show("✅ Kategori başarıyla eklendi!", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    Kategori mevcut = db.Kategoriler.Find(seciliId);
                    mevcut.KategoriAdi = txtAdi.Text.Trim();
                    mevcut.Aciklama = txtAciklama.Text.Trim();
                    db.SaveChanges();
                    MessageBox.Show("✅ Kategori başarıyla güncellendi!", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Temizle();
                KategorileriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (seciliId == -1)
            {
                MessageBox.Show("Lütfen silinecek kategoriyi seçin!", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ilacSayisi = db.Ilaclar.Count(x => x.KategoriId == seciliId);
            if (ilacSayisi > 0)
            {
                MessageBox.Show(
                    $"Bu kategoriye ait {ilacSayisi} ilaç var!\nÖnce ilaçları silin veya başka kategoriye taşıyın.",
                    "Silinemez", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string katAdi = txtAdi.Text;
            if (MessageBox.Show($"'{katAdi}' kategorisini silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    Kategori silinecek = db.Kategoriler.Find(seciliId);
                    db.Kategoriler.Remove(silinecek);
                    db.SaveChanges();

                    // ✅ DÜZELTME: Silme sonrası ID'yi sıfırla
                    // Örn: 1,2,3 varken 3'ü silip tekrar ekleyince 4 değil 3 alır.
                    try
                    {
                        using (var reseedDb = DbHelper.Yeni())
                        {
                            int maxId = reseedDb.Kategoriler.Any()
                                ? reseedDb.Kategoriler.Max(x => x.KategoriId)
                                : 0;
                            reseedDb.Database.ExecuteSqlCommand(
                                $"DBCC CHECKIDENT ('Kategori', RESEED, {maxId})");
                        }
                    }
                    catch { }

                    Temizle();
                    KategorileriYukle();
                    MessageBox.Show("Kategori silindi!", "Bilgi",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    DbHelper.HataGoster(ex, "Silme Hatası");
                }
            }
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            txtAdi.Clear();
            txtAciklama.Clear();
            txtAdi.BackColor = Color.White;
            seciliId = -1;
            btnKaydet.Text = "💾 Kaydet";
            btnKaydet.BackColor = Color.FromArgb(111, 66, 193);
            grid.ClearSelection();
            txtAdi.Focus();
        }
    }
}