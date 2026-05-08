namespace HarcamaTakip.Forms;

public class FrmAnaForm : Form
{
    private DataGridView dgvHarcamalar;
    private DateTimePicker dtpBaslangic;
    private DateTimePicker dtpBitis;
    private Label lblToplam;
    private Label lblToplamTutari;
    private Button btnYeniHarcama;
    private Button btnDuzenle;
    private Button btnSil;
    private Button btnRapor;
    private Button btnYenile;
    private Button btnFiltrele;
    private ComboBox cmbFiltreDonem;
    private Label lblBaslik;
    private Panel panelUst;

    private readonly Repositories.HarcamaRepository _harcamaRepo;

    public FrmAnaForm()
    {
        _harcamaRepo = new Repositories.HarcamaRepository();
        InitializeComponent();
        this.Load += FrmAnaForm_Load;
    }

    private void InitializeComponent()
    {
        this.Text = "Harcama Takip Sistemi";
        this.Size = new Size(1100, 700);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(240, 240, 245);

        panelUst = new Panel
        {
            Dock = DockStyle.Top,
            Height = 120,
            BackColor = Color.FromArgb(52, 73, 94)
        };

        lblBaslik = new Label
        {
            Text = "HARCAMA TAKİP SİSTEMİ",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(20, 20),
            AutoSize = true
        };

        Label lblTarihBas = new Label
        {
            Text = "Başlangıç:",
            Location = new Point(20, 70),
            Size = new Size(70, 25),
            ForeColor = Color.White
        };

        dtpBaslangic = new DateTimePicker
        {
            Location = new Point(90, 68),
            Size = new Size(120, 25),
            Format = DateTimePickerFormat.Short
        };

        Label lblTarihBit = new Label
        {
            Text = "Bitiş:",
            Location = new Point(220, 70),
            Size = new Size(40, 25),
            ForeColor = Color.White
        };

        dtpBitis = new DateTimePicker
        {
            Location = new Point(260, 68),
            Size = new Size(120, 25),
            Format = DateTimePickerFormat.Short
        };

        cmbFiltreDonem = new ComboBox
        {
            Location = new Point(400, 68),
            Size = new Size(130, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        cmbFiltreDonem.Items.AddRange(new[] { "Tümü", "Bugün", "Bu Hafta", "Bu Ay", "Özel Tarih" });
        cmbFiltreDonem.SelectedIndex = 0;
        cmbFiltreDonem.SelectedIndexChanged += CmbFiltreDonem_SelectedIndexChanged;

        btnFiltrele = new Button
        {
            Text = "Filtrele",
            Location = new Point(540, 66),
            Size = new Size(80, 28),
            BackColor = Color.FromArgb(46, 204, 113),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnFiltrele.FlatAppearance.BorderSize = 0;
        btnFiltrele.Click += BtnFiltrele_Click;

        lblToplam = new Label
        {
            Text = "Toplam Harcama:",
            Location = new Point(750, 70),
            Size = new Size(110, 25),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

        lblToplamTutari = new Label
        {
            Text = "0,00 TL",
            Location = new Point(860, 68),
            Size = new Size(150, 30),
            ForeColor = Color.FromArgb(231, 76, 60),
            Font = new Font("Segoe UI", 14, FontStyle.Bold)
        };

        panelUst.Controls.AddRange(new Control[] { lblBaslik, lblTarihBas, dtpBaslangic, lblTarihBit, dtpBitis, cmbFiltreDonem, btnFiltrele, lblToplam, lblToplamTutari });

        Panel panelButon = new Panel
        {
            Location = new Point(20, 140),
            Size = new Size(200, 500)
        };

        btnYeniHarcama = new Button
        {
            Text = "+ Yeni Harcama Ekle",
            Location = new Point(0, 0),
            Size = new Size(180, 45),
            BackColor = Color.FromArgb(41, 128, 185),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(15, 0, 0, 0)
        };
        btnYeniHarcama.FlatAppearance.BorderSize = 0;
        btnYeniHarcama.Click += BtnYeniHarcama_Click;

        btnDuzenle = new Button
        {
            Text = "  Düzenle",
            Location = new Point(0, 55),
            Size = new Size(180, 40),
            BackColor = Color.FromArgb(155, 89, 182),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(15, 0, 0, 0)
        };
        btnDuzenle.FlatAppearance.BorderSize = 0;
        btnDuzenle.Click += BtnDuzenle_Click;

        btnSil = new Button
        {
            Text = "  Sil",
            Location = new Point(0, 100),
            Size = new Size(180, 40),
            BackColor = Color.FromArgb(231, 76, 60),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(15, 0, 0, 0)
        };
        btnSil.FlatAppearance.BorderSize = 0;
        btnSil.Click += BtnSil_Click;

        btnRapor = new Button
        {
            Text = "  Rapor & Grafik",
            Location = new Point(0, 145),
            Size = new Size(180, 40),
            BackColor = Color.FromArgb(22, 160, 133),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(15, 0, 0, 0)
        };
        btnRapor.FlatAppearance.BorderSize = 0;
        btnRapor.Click += BtnRapor_Click;

        btnYenile = new Button
        {
            Text = "  Yenile",
            Location = new Point(0, 190),
            Size = new Size(180, 40),
            BackColor = Color.FromArgb(52, 73, 94),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(15, 0, 0, 0)
        };
        btnYenile.FlatAppearance.BorderSize = 0;
        btnYenile.Click += BtnYenile_Click;

        panelButon.Controls.AddRange(new Control[] { btnYeniHarcama, btnDuzenle, btnSil, btnRapor, btnYenile });

        dgvHarcamalar = new DataGridView
        {
            Location = new Point(240, 140),
            Size = new Size(820, 500),
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 35,
            RowTemplate = { Height = 35 }
        };

        dgvHarcamalar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
        dgvHarcamalar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvHarcamalar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        dgvHarcamalar.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 250);
        dgvHarcamalar.SelectionChanged += DgvHarcamalar_SelectionChanged;

        Panel panelAlt = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 40,
            BackColor = Color.FromArgb(52, 73, 94)
        };

        Label lblDurum = new Label
        {
            Text = "© 2024 Harcama Takip Sistemi",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9)
        };
        panelAlt.Controls.Add(lblDurum);

        this.Controls.AddRange(new Control[] { panelAlt, dgvHarcamalar, panelButon, panelUst });
    }

    private void FrmAnaForm_Load(object? sender, EventArgs e)
    {
        TarihFiltresiAyarla("Bu Ay");
        HarcamalariYukle();
    }

    private void TarihFiltresiAyarla(string donem)
    {
        DateTime today = DateTime.Today;

        switch (donem)
        {
            case "Bugün":
                dtpBaslangic.Value = today;
                dtpBitis.Value = today.AddDays(1).AddSeconds(-1);
                break;
            case "Bu Hafta":
                int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
                dtpBaslangic.Value = today.AddDays(-diff);
                dtpBitis.Value = today;
                break;
            case "Bu Ay":
                dtpBaslangic.Value = new DateTime(today.Year, today.Month, 1);
                dtpBitis.Value = new DateTime(today.Year, today.Month, DateTime.DaysInMonth(today.Year, today.Month));
                break;
            case "Tümü":
                dtpBaslangic.Value = DateTime.MinValue;
                dtpBitis.Value = DateTime.MaxValue;
                break;
        }
    }

    private void CmbFiltreDonem_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbFiltreDonem.SelectedItem?.ToString() == "Özel Tarih")
            return;
        TarihFiltresiAyarla(cmbFiltreDonem.SelectedItem?.ToString() ?? "Tümü");
    }

    private void BtnFiltrele_Click(object? sender, EventArgs e)
    {
        HarcamalariYukle();
    }

    private void HarcamalariYukle()
    {
        try
        {
            var harcamaList = _harcamaRepo.GetByDateRange(dtpBaslangic.Value, dtpBitis.Value.AddDays(1).AddSeconds(-1));

            dgvHarcamalar.DataSource = null;
            dgvHarcamalar.DataSource = harcamaList;

            if (dgvHarcamalar.Columns.Count > 0)
            {
                dgvHarcamalar.Columns["HarcamaID"].Visible = false;
                dgvHarcamalar.Columns["KategoriID"].Visible = false;
                dgvHarcamalar.Columns["OlusturmaTarihi"].Visible = false;
                dgvHarcamalar.Columns["HarcamaAdi"].HeaderText = "Harcama Adı";
                dgvHarcamalar.Columns["Tutar"].HeaderText = "Tutar (TL)";
                dgvHarcamalar.Columns["Tutar"].DefaultCellStyle.Format = "N2";
                dgvHarcamalar.Columns["Tarih"].HeaderText = "Tarih";
                dgvHarcamalar.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dgvHarcamalar.Columns["KategoriAdi"].HeaderText = "Kategori";
                dgvHarcamalar.Columns["Aciklama"].HeaderText = "Açıklama";
                dgvHarcamalar.Columns["OdemeYontemi"].HeaderText = "Ödeme Yöntemi";
            }

            decimal toplam = _harcamaRepo.GetToplamHarcama(dtpBaslangic.Value, dtpBitis.Value.AddDays(1).AddSeconds(-1));
            lblToplamTutari.Text = $"{toplam:N2} TL";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Veriler yüklenirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnYeniHarcama_Click(object? sender, EventArgs e)
    {
        using var form = new FrmHarcamaEkle();
        if (form.ShowDialog() == DialogResult.OK)
        {
            HarcamalariYukle();
        }
    }

    private void BtnDuzenle_Click(object? sender, EventArgs e)
    {
        if (dgvHarcamalar.SelectedRows.Count == 0)
        {
            MessageBox.Show("Düzenlemek için bir harcama seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var harcama = (Models.Harcama)dgvHarcamalar.SelectedRows[0].DataBoundItem;
        using var form = new FrmHarcamaEkle(harcama);
        if (form.ShowDialog() == DialogResult.OK)
        {
            HarcamalariYukle();
        }
    }

    private void BtnSil_Click(object? sender, EventArgs e)
    {
        if (dgvHarcamalar.SelectedRows.Count == 0)
        {
            MessageBox.Show("Silmek için bir harcama seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var harcama = (Models.Harcama)dgvHarcamalar.SelectedRows[0].DataBoundItem;

        var result = MessageBox.Show(
            $"'{harcama.HarcamaAdi}' adlı harcamayı silmek istediğinizden emin misiniz?\nTutar: {harcama.Tutar:N2} TL",
            "Silme Onayı",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            try
            {
                _harcamaRepo.Delete(harcama.HarcamaID);
                MessageBox.Show("Harcama başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HarcamalariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Silme işlemi sırasında hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnRapor_Click(object? sender, EventArgs e)
    {
        using var form = new FrmRapor();
        form.ShowDialog();
    }

    private void BtnYenile_Click(object? sender, EventArgs e)
    {
        HarcamalariYukle();
    }

    private void DgvHarcamalar_SelectionChanged(object? sender, EventArgs e)
    {
        btnDuzenle.Enabled = dgvHarcamalar.SelectedRows.Count > 0;
        btnSil.Enabled = dgvHarcamalar.SelectedRows.Count > 0;
    }
}
