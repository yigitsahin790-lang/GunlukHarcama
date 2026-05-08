namespace HarcamaTakip.Forms;

public class FrmRapor : Form
{
    private DataGridView dgvRapor;
    private DateTimePicker dtpBaslangic;
    private DateTimePicker dtpBitis;
    private Label lblToplamTutari;
    private Label lblBaslik;
    private Label lblEnCokHarcama;
    private Label lblEnCokKategori;
    private Button btnRaporGetir;
    private ListView lstKategoriler;
    private Panel panelSol;
    private Panel panelSag;

    private readonly Repositories.HarcamaRepository _harcamaRepo;

    public FrmRapor()
    {
        _harcamaRepo = new Repositories.HarcamaRepository();
        InitializeComponent();
        TarihFiltresiAyarla("Bu Ay");
        RaporuYukle();
    }

    private void InitializeComponent()
    {
        this.Text = "Raporlar ve İstatistikler";
        this.Size = new Size(1000, 650);
        this.StartPosition = FormStartPosition.CenterParent;
        this.BackColor = Color.FromArgb(240, 240, 245);

        Panel panelUst = new Panel
        {
            Dock = DockStyle.Top,
            Height = 100,
            BackColor = Color.FromArgb(52, 73, 94)
        };

        lblBaslik = new Label
        {
            Text = "HARCAMA RAPORLARI",
            Dock = DockStyle.Top,
            Height = 50,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White
        };

        Panel panelTarih = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 0, 20, 10)
        };

        Label lblBas = new Label { Text = "Başlangıç:", Dock = DockStyle.Left, Width = 70, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.White };
        dtpBaslangic = new DateTimePicker { Dock = DockStyle.Left, Width = 120, Format = DateTimePickerFormat.Short };
        Label lblBit = new Label { Text = "Bitiş:", Dock = DockStyle.Left, Width = 50, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.White };
        dtpBitis = new DateTimePicker { Dock = DockStyle.Left, Width = 120, Format = DateTimePickerFormat.Short };

        btnRaporGetir = new Button
        {
            Text = "Raporu Güncelle",
            Dock = DockStyle.Left,
            Width = 120,
            BackColor = Color.FromArgb(46, 204, 113),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Margin = new Padding(20, 0, 0, 0)
        };
        btnRaporGetir.FlatAppearance.BorderSize = 0;
        btnRaporGetir.Click += (s, e) => RaporuYukle();

        lblToplamTutari = new Label
        {
            Text = "0 TL",
            Dock = DockStyle.Right,
            Width = 150,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(231, 76, 60),
            Font = new Font("Segoe UI", 14, FontStyle.Bold)
        };

        Label lblToplam = new Label
        {
            Text = "Toplam:",
            Dock = DockStyle.Right,
            Width = 80,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        panelTarih.Controls.AddRange(new Control[] { lblBas, dtpBaslangic, lblBit, dtpBitis, btnRaporGetir, lblToplam, lblToplamTutari });
        panelUst.Controls.AddRange(new Control[] { lblBaslik, panelTarih });

        panelSol = new Panel
        {
            Location = new Point(20, 120),
            Size = new Size(480, 480),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        Label lblRaporBaslik = new Label
        {
            Text = "KATEGORİ BAZLI RAPOR",
            Dock = DockStyle.Top,
            Height = 40,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            BackColor = Color.FromArgb(41, 128, 185),
            ForeColor = Color.White
        };

        dgvRapor = new DataGridView
        {
            Dock = DockStyle.Fill,
            BackgroundColor = Color.White,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 35,
            RowTemplate = { Height = 32 }
        };

        dgvRapor.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
        dgvRapor.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvRapor.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        dgvRapor.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 250);

        panelSol.Controls.AddRange(new Control[] { lblRaporBaslik, dgvRapor });

        panelSag = new Panel
        {
            Location = new Point(520, 120),
            Size = new Size(450, 480),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        Label lblKategoriBaslik = new Label
        {
            Text = "KATEGORİ DAĞILIMI",
            Dock = DockStyle.Top,
            Height = 40,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            BackColor = Color.FromArgb(22, 160, 133),
            ForeColor = Color.White
        };

        lstKategoriler = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            BackColor = Color.White
        };
        lstKategoriler.Columns.Add("Kategori", 180);
        lstKategoriler.Columns.Add("Tutar (TL)", 120);
        lstKategoriler.Columns.Add("Adet", 60);
        lstKategoriler.Columns.Add("Oran", 70);

        Panel panelIstatistik = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 80,
            BackColor = Color.FromArgb(236, 240, 241)
        };

        lblEnCokHarcama = new Label
        {
            Text = "En Yüksek Harcama: -",
            Location = new Point(20, 10),
            Size = new Size(400, 25),
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        lblEnCokKategori = new Label
        {
            Text = "En Çok Harcama Yapılan Kategori: -",
            Location = new Point(20, 40),
            Size = new Size(400, 25),
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        panelIstatistik.Controls.AddRange(new Control[] { lblEnCokHarcama, lblEnCokKategori });

        panelSag.Controls.AddRange(new Control[] { lblKategoriBaslik, lstKategoriler, panelIstatistik });

        this.Controls.AddRange(new Control[] { panelSag, panelSol, panelUst });
    }

    private void TarihFiltresiAyarla(string donem)
    {
        DateTime today = DateTime.Today;
        dtpBaslangic.Value = new DateTime(today.Year, today.Month, 1);
        dtpBitis.Value = new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
    }

    private void RaporuYukle()
    {
        try
        {
            DateTime baslangic = dtpBaslangic.Value;
            DateTime bitis = dtpBitis.Value.AddDays(1).AddSeconds(-1);

            var raporlar = _harcamaRepo.GetKategoriRaporu(baslangic, bitis);
            decimal toplam = raporlar.Sum(r => r.ToplamTutar);

            dgvRapor.DataSource = null;
            dgvRapor.DataSource = raporlar;

            if (dgvRapor.Columns.Count > 0)
            {
                dgvRapor.Columns["KategoriAdi"].HeaderText = "Kategori";
                dgvRapor.Columns["ToplamTutar"].HeaderText = "Toplam Tutar (TL)";
                dgvRapor.Columns["ToplamTutar"].DefaultCellStyle.Format = "N2";
                dgvRapor.Columns["HarcamaSayisi"].HeaderText = "Harcama Adedi";
            }

            lstKategoriler.Items.Clear();
            foreach (var rapor in raporlar.Where(r => r.ToplamTutar > 0))
            {
                string oran = toplam > 0 ? $"%{(rapor.ToplamTutar / toplam * 100):F1}" : "%0";
                var item = new ListViewItem(rapor.KategoriAdi);
                item.SubItems.Add(rapor.ToplamTutar.ToString("N2"));
                item.SubItems.Add(rapor.HarcamaSayisi.ToString());
                item.SubItems.Add(oran);
                lstKategoriler.Items.Add(item);
            }

            lblToplamTutari.Text = $"{toplam:N2} TL";

            var enCokHarcama = _harcamaRepo.GetByDateRange(baslangic, bitis)
                .OrderByDescending(h => h.Tutar)
                .FirstOrDefault();
            lblEnCokHarcama.Text = enCokHarcama != null
                ? $"En Yüksek Harcama: {enCokHarcama.HarcamaAdi} ({enCokHarcama.Tutar:N2} TL)"
                : "En Yüksek Harcama: -";

            var enCokKategori = raporlar.OrderByDescending(r => r.ToplamTutar).FirstOrDefault(r => r.ToplamTutar > 0);
            lblEnCokKategori.Text = enCokKategori != null
                ? $"En Çok Harcama Yapılan Kategori: {enCokKategori.KategoriAdi} ({enCokKategori.ToplamTutar:N2} TL)"
                : "En Çok Harcama Yapılan Kategori: -";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Rapor yüklenirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
