using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EczaneOtomasyon
{
    public partial class IlacEkleDuzeltForm : Form
    {
        EczaneContext db = new EczaneContext(); // DbHelper.Yeni() ile aynı, constructor'da kullanılıyor
        Ilac mevcutIlac;
        bool yeniKayit;

        public IlacEkleDuzeltForm(Ilac ilac)
        {
            InitializeComponent();
            mevcutIlac = ilac;
            yeniKayit = (ilac == null);
            FormuAyarla();
        }

        TextBox txtIlacAdi, txtBarkod, txtFiyat, txtStok;
        DateTimePicker dtpSKT;
        ComboBox cmbKategori;
        CheckBox chkSKT;

        private void FormuAyarla()
        {
            this.Text = yeniKayit ? "Yeni İlaç Ekle" : "İlaç Düzenle";
            this.Size = new Size(500, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Başlık paneli
            Panel pnlBaslik = new Panel();
            pnlBaslik.Dock = DockStyle.Top;
            pnlBaslik.Height = 65;
            pnlBaslik.BackColor = yeniKayit ?
                Color.FromArgb(40, 167, 69) : Color.FromArgb(255, 140, 0);

            Label lblBaslik = new Label();
            lblBaslik.Text = yeniKayit ? "➕ Yeni İlaç Ekle" : "✏ İlaç Düzenle";
            lblBaslik.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(20, 18);
            lblBaslik.AutoSize = true;
            pnlBaslik.Controls.Add(lblBaslik);

            int y = 90;
            int labelX = 30, inputX = 180, inputW = 260;

            // İlaç Adı
            txtIlacAdi = AlanOlustur("İlaç Adı: *", labelX, inputX, y, inputW);
            txtIlacAdi.MaxLength = 100;
            y += 52;

            // Barkod
            txtBarkod = AlanOlustur("Barkod:", labelX, inputX, y, inputW);
            txtBarkod.MaxLength = 50;

            // Barkod sağında bilgi etiketi
            Label lblBarkodBilgi = new Label();
            lblBarkodBilgi.Text = "ℹ Boş bırakılabilir";
            lblBarkodBilgi.Font = new Font("Segoe UI", 8f);
            lblBarkodBilgi.ForeColor = Color.Gray;
            lblBarkodBilgi.Location = new Point(inputX, y + 32);
            lblBarkodBilgi.AutoSize = true;
            this.Controls.Add(lblBarkodBilgi);
            y += 62;

            // Kategori
            Label lblKat = new Label();
            lblKat.Text = "Kategori:";
            lblKat.Location = new Point(labelX, y + 5);
            lblKat.AutoSize = true;
            lblKat.ForeColor = Color.FromArgb(60, 60, 60);
            lblKat.Font = new Font("Segoe UI", 9.5f);

            cmbKategori = new ComboBox();
            cmbKategori.Location = new Point(inputX, y);
            cmbKategori.Size = new Size(inputW, 30);
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.Font = new Font("Segoe UI", 10f);
            cmbKategori.BackColor = Color.White;

            var kategoriler = db.Kategoriler.ToList();
            cmbKategori.Items.Add("-- Kategori Seçin --");
            foreach (var k in kategoriler)
                cmbKategori.Items.Add(k);
            cmbKategori.SelectedIndex = 0;

            this.Controls.Add(lblKat);
            this.Controls.Add(cmbKategori);
            y += 52;

            // Fiyat
            txtFiyat = AlanOlustur("Fiyat (₺): *", labelX, inputX, y, inputW);
            txtFiyat.MaxLength = 12;
            txtFiyat.KeyPress += (s, ev) =>
            {
                if (!char.IsDigit(ev.KeyChar) && ev.KeyChar != ',' &&
                    ev.KeyChar != '.' && ev.KeyChar != (char)Keys.Back)
                    ev.Handled = true;
            };
            y += 52;

            // Stok
            txtStok = AlanOlustur("Stok Adedi: *", labelX, inputX, y, inputW);
            txtStok.MaxLength = 8;
            txtStok.KeyPress += (s, ev) =>
            {
                if (!char.IsDigit(ev.KeyChar) && ev.KeyChar != (char)Keys.Back)
                    ev.Handled = true;
            };
            y += 52;

            // SKT
            chkSKT = new CheckBox();
            chkSKT.Text = "Son Kullanma Tarihi:";
            chkSKT.Location = new Point(labelX, y + 5);
            chkSKT.AutoSize = true;
            chkSKT.Font = new Font("Segoe UI", 9.5f);
            chkSKT.ForeColor = Color.FromArgb(60, 60, 60);
            chkSKT.CheckedChanged += (s, ev) =>
            {
                dtpSKT.Enabled = chkSKT.Checked;
                dtpSKT.BackColor = chkSKT.Checked ? Color.White : Color.FromArgb(240, 240, 240);
            };

            dtpSKT = new DateTimePicker();
            dtpSKT.Location = new Point(inputX, y);
            dtpSKT.Size = new Size(inputW, 30);
            dtpSKT.Format = DateTimePickerFormat.Short;
            dtpSKT.Enabled = false;
            dtpSKT.Value = DateTime.Now.AddYears(2);
            dtpSKT.MinDate = DateTime.Today;

            this.Controls.Add(chkSKT);
            this.Controls.Add(dtpSKT);
            y += 62;

            // Zorunlu alan açıklaması
            Label lblZorunlu = new Label();
            lblZorunlu.Text = "* Zorunlu alanlar";
            lblZorunlu.Font = new Font("Segoe UI", 8.5f, FontStyle.Italic);
            lblZorunlu.ForeColor = Color.Gray;
            lblZorunlu.Location = new Point(labelX, y);
            lblZorunlu.AutoSize = true;
            this.Controls.Add(lblZorunlu);
            y += 30;

            // Ayırıcı çizgi
            Panel pnlCizgi = new Panel();
            pnlCizgi.Location = new Point(0, y);
            pnlCizgi.Size = new Size(500, 1);
            pnlCizgi.BackColor = Color.FromArgb(220, 220, 220);
            this.Controls.Add(pnlCizgi);
            y += 12;

            // Butonlar
            Button btnKaydet = new Button();
            btnKaydet.Text = yeniKayit ? "💾 Kaydet" : "💾 Güncelle";
            btnKaydet.Location = new Point(inputX, y);
            btnKaydet.Size = new Size(130, 40);
            btnKaydet.BackColor = yeniKayit ?
                Color.FromArgb(40, 167, 69) : Color.FromArgb(255, 140, 0);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.Click += BtnKaydet_Click;

            Button btnIptal = new Button();
            btnIptal.Text = "✕ İptal";
            btnIptal.Location = new Point(inputX + 140, y);
            btnIptal.Size = new Size(100, 40);
            btnIptal.BackColor = Color.FromArgb(108, 117, 125);
            btnIptal.ForeColor = Color.White;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Font = new Font("Segoe UI", 10f);
            btnIptal.Cursor = Cursors.Hand;
            btnIptal.Click += (s, ev) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.Controls.Add(btnKaydet);
            this.Controls.Add(btnIptal);
            this.Controls.Add(pnlBaslik);

            if (!yeniKayit) VeriyiDoldur();

            this.KeyPreview = true;
            this.KeyDown += (s, ev) =>
            {
                if (ev.KeyCode == Keys.Escape) btnIptal.PerformClick();
                if (ev.KeyCode == Keys.Enter) btnKaydet.PerformClick();
            };

            // Tab sırası
            txtIlacAdi.TabIndex = 0;
            txtBarkod.TabIndex = 1;
            cmbKategori.TabIndex = 2;
            txtFiyat.TabIndex = 3;
            txtStok.TabIndex = 4;
            chkSKT.TabIndex = 5;
            dtpSKT.TabIndex = 6;
            btnKaydet.TabIndex = 7;
            btnIptal.TabIndex = 8;
        }

        private TextBox AlanOlustur(string etiket, int labelX, int inputX, int y, int inputW)
        {
            Label lbl = new Label();
            lbl.Text = etiket;
            lbl.Location = new Point(labelX, y + 6);
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 9.5f);
            lbl.ForeColor = Color.FromArgb(60, 60, 60);

            TextBox txt = new TextBox();
            txt.Location = new Point(inputX, y);
            txt.Size = new Size(inputW, 30);
            txt.Font = new Font("Segoe UI", 10f);
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = Color.White;

            // Hata rengini temizle odaklanınca
            txt.Enter += (s, e) => txt.BackColor = Color.White;

            this.Controls.Add(lbl);
            this.Controls.Add(txt);
            return txt;
        }

        private void AlanHata(TextBox txt, string mesaj)
        {
            txt.BackColor = Color.FromArgb(255, 220, 220);
            txt.Focus();
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void VeriyiDoldur()
        {
            txtIlacAdi.Text = mevcutIlac.IlacAdi;
            txtBarkod.Text = mevcutIlac.Barkod ?? "";
            txtFiyat.Text = mevcutIlac.Fiyat.ToString("N2");
            txtStok.Text = mevcutIlac.StokAdedi.ToString();

            if (mevcutIlac.KategoriId.HasValue)
            {
                foreach (var item in cmbKategori.Items)
                {
                    if (item is Kategori k && k.KategoriId == mevcutIlac.KategoriId)
                    {
                        cmbKategori.SelectedItem = k;
                        break;
                    }
                }
            }

            if (mevcutIlac.SonKullanmaTarihi.HasValue)
            {
                chkSKT.Checked = true;
                // Geçmiş tarihse MinDate'i kaldır
                if (mevcutIlac.SonKullanmaTarihi.Value < DateTime.Today)
                    dtpSKT.MinDate = DateTimePicker.MinimumDateTime;
                dtpSKT.Value = mevcutIlac.SonKullanmaTarihi.Value;
            }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            // 1. İlaç adı boş kontrolü
            if (string.IsNullOrWhiteSpace(txtIlacAdi.Text))
            {
                AlanHata(txtIlacAdi, "İlaç adı boş olamaz!");
                return;
            }

            // 2. İlaç adı mükerrer kontrolü
            string ilacAdiTemiz = txtIlacAdi.Text.Trim().ToLower();
            bool adMukerrer = yeniKayit
                ? db.Ilaclar.Any(x => x.IlacAdi.ToLower() == ilacAdiTemiz)
                : db.Ilaclar.Any(x => x.IlacAdi.ToLower() == ilacAdiTemiz
                    && x.IlacId != mevcutIlac.IlacId);
            if (adMukerrer)
            {
                AlanHata(txtIlacAdi, $"'{txtIlacAdi.Text.Trim()}' adında bir ilaç zaten mevcut!");
                return;
            }

            // 3. Barkod mükerrer kontrolü (boş değilse)
            string barkod = txtBarkod.Text.Trim();
            if (!string.IsNullOrWhiteSpace(barkod))
            {
                bool barkodMukerrer = yeniKayit
                    ? db.Ilaclar.Any(x => x.Barkod == barkod)
                    : db.Ilaclar.Any(x => x.Barkod == barkod
                        && x.IlacId != mevcutIlac.IlacId);
                if (barkodMukerrer)
                {
                    AlanHata(txtBarkod, $"'{barkod}' barkodu başka bir ilaca ait!");
                    return;
                }
            }

            // 4. Fiyat kontrolü
            string fiyatStr = txtFiyat.Text.Replace(",", ".")
                .Replace(" ", "");
            if (!decimal.TryParse(fiyatStr,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out decimal fiyat) || fiyat < 0)
            {
                AlanHata(txtFiyat, "Geçerli bir fiyat girin! (örn: 12,50)");
                return;
            }
            if (fiyat == 0)
            {
                if (MessageBox.Show("Fiyat 0 olarak girdiniz. Devam etmek istiyor musunuz?",
                    "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                {
                    txtFiyat.Focus();
                    return;
                }
            }

            // 5. Stok kontrolü
            if (!int.TryParse(txtStok.Text.Trim(), out int stok) || stok < 0)
            {
                AlanHata(txtStok, "Geçerli bir stok adedi girin!");
                return;
            }

            // 6. SKT geçmiş tarih kontrolü (yeni kayıtta)
            if (chkSKT.Checked && yeniKayit && dtpSKT.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Son kullanma tarihi bugünden önce olamaz!",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpSKT.Focus();
                return;
            }

            try
            {
                if (yeniKayit)
                {
                    Ilac yeni = new Ilac();
                    yeni.IlacAdi = txtIlacAdi.Text.Trim();
                    yeni.Barkod = string.IsNullOrWhiteSpace(barkod) ? null : barkod;
                    yeni.Fiyat = fiyat;
                    yeni.StokAdedi = stok;
                    yeni.KategoriId = (cmbKategori.SelectedItem is Kategori k)
                        ? k.KategoriId : (int?)null;
                    yeni.SonKullanmaTarihi = chkSKT.Checked
                        ? dtpSKT.Value.Date : (DateTime?)null;
                    db.Ilaclar.Add(yeni);
                }
                else
                {
                    mevcutIlac.IlacAdi = txtIlacAdi.Text.Trim();
                    mevcutIlac.Barkod = string.IsNullOrWhiteSpace(barkod) ? null : barkod;
                    mevcutIlac.Fiyat = fiyat;
                    mevcutIlac.StokAdedi = stok;
                    mevcutIlac.KategoriId = (cmbKategori.SelectedItem is Kategori k)
                        ? k.KategoriId : (int?)null;
                    mevcutIlac.SonKullanmaTarihi = chkSKT.Checked
                        ? dtpSKT.Value.Date : (DateTime?)null;
                }

                db.SaveChanges();

                MessageBox.Show(
                    yeniKayit ? "✅ İlaç başarıyla eklendi!" : "✅ İlaç başarıyla güncellendi!",
                    "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                DbHelper.HataGoster(ex, "Kaydetme Hatası");
            }
        }
    }
}