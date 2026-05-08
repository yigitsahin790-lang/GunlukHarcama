namespace HarcamaTakip.Forms;

public class FrmHarcamaEkle : Form
{
    private TextBox txtHarcamaAdi;
    private TextBox txtTutar;
    private DateTimePicker dtpTarih;
    private ComboBox cmbKategori;
    private ComboBox cmbOdemeYontemi;
    private TextBox txtAciklama;
    private Button btnKaydet;
    private Button btnIptal;
    private Label lblBaslik;

    private readonly Repositories.HarcamaRepository _harcamaRepo;
    private readonly Repositories.KategoriRepository _kategoriRepo;
    private readonly Models.Harcama? _duzenlemeHarcama;
    private readonly bool _duzenlemeModu;

    public FrmHarcamaEkle(Models.Harcama? harcama = null)
    {
        _harcamaRepo = new Repositories.HarcamaRepository();
        _kategoriRepo = new Repositories.KategoriRepository();
        _duzenlemeHarcama = harcama;
        _duzenlemeModu = harcama != null;

        InitializeComponent();
        KategorileriYukle();

        if (_duzenlemeModu && harcama != null)
        {
            lblBaslik.Text = "HARCMAMI DÜZENLE";
            txtHarcamaAdi.Text = harcama.HarcamaAdi;
            txtTutar.Text = harcama.Tutar.ToString("N2");
            dtpTarih.Value = harcama.Tarih;
            if (harcama.KategoriID.HasValue)
                cmbKategori.SelectedValue = harcama.KategoriID;
            txtAciklama.Text = harcama.Aciklama;
            if (!string.IsNullOrEmpty(harcama.OdemeYontemi))
                cmbOdemeYontemi.SelectedItem = harcama.OdemeYontemi;
        }
    }

    private void InitializeComponent()
    {
        this.Text = _duzenlemeModu ? "Harcama Düzenle" : "Yeni Harcama Ekle";
        this.Size = new Size(500, 520);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.BackColor = Color.FromArgb(240, 240, 245);

        Panel panelHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 70,
            BackColor = Color.FromArgb(52, 73, 94)
        };

        lblBaslik = new Label
        {
            Text = _duzenlemeModu ? "HARCMAMI DÜZENLE" : "YENİ HARCMAMI EKLE",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.White
        };
        panelHeader.Controls.Add(lblBaslik);

        Label lblAd = new Label { Text = "Harcama Adı:", Location = new Point(30, 100), Size = new Size(120, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        txtHarcamaAdi = new TextBox { Location = new Point(30, 125), Size = new Size(420, 30), Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };

        Label lblTutar = new Label { Text = "Tutar (TL):", Location = new Point(30, 165), Size = new Size(120, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        txtTutar = new TextBox { Location = new Point(30, 190), Size = new Size(200, 30), Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
        txtTutar.KeyPress += (s, e) => { e.Handled = !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != (char)8; };

        Label lblTarih = new Label { Text = "Tarih:", Location = new Point(250, 165), Size = new Size(120, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        dtpTarih = new DateTimePicker { Location = new Point(250, 190), Size = new Size(200, 30), Format = DateTimePickerFormat.Short };

        Label lblKategori = new Label { Text = "Kategori:", Location = new Point(30, 230), Size = new Size(120, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        cmbKategori = new ComboBox { Location = new Point(30, 255), Size = new Size(200, 30), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };

        Label lblOdeme = new Label { Text = "Ödeme Yöntemi:", Location = new Point(250, 230), Size = new Size(120, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        cmbOdemeYontemi = new ComboBox { Location = new Point(250, 255), Size = new Size(200, 30), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
        cmbOdemeYontemi.Items.AddRange(new[] { "Nakit", "Kredi Kartı", "Banka Kartı", "Havale/EFT", "Dijital Cüzdan" });
        cmbOdemeYontemi.SelectedIndex = 0;

        Label lblAciklama = new Label { Text = "Açıklama:", Location = new Point(30, 295), Size = new Size(120, 25), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        txtAciklama = new TextBox { Location = new Point(30, 320), Size = new Size(420, 60), Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle, Multiline = true };

        btnKaydet = new Button
        {
            Text = _duzenlemeModu ? "Güncelle" : "Kaydet",
            Location = new Point(250, 410),
            Size = new Size(100, 40),
            BackColor = Color.FromArgb(46, 204, 113),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnKaydet.FlatAppearance.BorderSize = 0;
        btnKaydet.Click += BtnKaydet_Click;

        btnIptal = new Button
        {
            Text = "İptal",
            Location = new Point(360, 410),
            Size = new Size(100, 40),
            BackColor = Color.FromArgb(231, 76, 60),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnIptal.FlatAppearance.BorderSize = 0;
        btnIptal.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

        this.Controls.AddRange(new Control[] { panelHeader, lblAd, txtHarcamaAdi, lblTutar, txtTutar, lblTarih, dtpTarih, lblKategori, cmbKategori, lblOdeme, cmbOdemeYontemi, lblAciklama, txtAciklama, btnKaydet, btnIptal });
    }

    private void KategorileriYukle()
    {
        try
        {
            var kategoriler = _kategoriRepo.GetAll();
            cmbKategori.DataSource = kategoriler;
            cmbKategori.DisplayMember = "KategoriAdi";
            cmbKategori.ValueMember = "KategoriID";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kategoriler yüklenemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnKaydet_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtHarcamaAdi.Text))
        {
            MessageBox.Show("Harcama adı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtHarcamaAdi.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtTutar.Text) || !decimal.TryParse(txtTutar.Text.Replace(",", "."), out decimal tutar) || tutar <= 0)
        {
            MessageBox.Show("Geçerli bir tutar girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTutar.Focus();
            return;
        }

        try
        {
            var harcama = new Models.Harcama
            {
                HarcamaAdi = txtHarcamaAdi.Text.Trim(),
                Tutar = tutar,
                Tarih = dtpTarih.Value,
                KategoriID = cmbKategori.SelectedValue as int?,
                Aciklama = txtAciklama.Text.Trim(),
                OdemeYontemi = cmbOdemeYontemi.SelectedItem?.ToString()
            };

            if (_duzenlemeModu && _duzenlemeHarcama != null)
            {
                harcama.HarcamaID = _duzenlemeHarcama.HarcamaID;
                _harcamaRepo.Update(harcama);
                MessageBox.Show("Harcama başarıyla güncellendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                _harcamaRepo.Add(harcama);
                MessageBox.Show("Harcama başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Kayıt sırasında hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
