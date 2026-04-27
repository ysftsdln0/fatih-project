namespace fatih_project.Forms;

partial class AdminForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlTopBar;
    private Label lblAdminWelcome;
    private Button btnAdminLogout;
    private TabControl tabAdmin;
    private TabPage tabStationMgmt;
    private TabPage tabUsers;
    private TabPage tabRevenue;
    private TabPage tabStats;

    // Station management
    private DataGridView dgvAdminStations;
    private GroupBox grpStationForm;
    private Label lblAdminStationName;
    private TextBox txtAdminStationName;
    private Label lblAdminLocation;
    private TextBox txtAdminLocation;
    private Label lblAdminChargerType;
    private ComboBox cmbAdminChargerType;
    private Label lblAdminSlots;
    private NumericUpDown numAdminSlots;
    private Label lblAdminPrice;
    private NumericUpDown numAdminPrice;
    private Button btnAdminAdd;
    private Button btnAdminUpdate;
    private Button btnAdminDelete;

    // Users
    private DataGridView dgvUsers;

    // Revenue
    private Panel pnlRevFilter;
    private Label lblRevStart;
    private DateTimePicker dtpRevenueStart;
    private Label lblRevEnd;
    private DateTimePicker dtpRevenueEnd;
    private Button btnGenerateRevenue;
    private DataGridView dgvRevenue;
    private Label lblTotalRevenue;

    // Stats
    private Button btnRefreshStats;
    private DataGridView dgvStats;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlTopBar = new Panel();
        lblAdminWelcome = new Label();
        btnAdminLogout = new Button();
        tabAdmin = new TabControl();
        tabStationMgmt = new TabPage();
        tabUsers = new TabPage();
        tabRevenue = new TabPage();
        tabStats = new TabPage();

        dgvAdminStations = CreateDGV();
        grpStationForm = new GroupBox();
        lblAdminStationName = new Label(); txtAdminStationName = new TextBox();
        lblAdminLocation = new Label(); txtAdminLocation = new TextBox();
        lblAdminChargerType = new Label(); cmbAdminChargerType = new ComboBox();
        lblAdminSlots = new Label(); numAdminSlots = new NumericUpDown();
        lblAdminPrice = new Label(); numAdminPrice = new NumericUpDown();
        btnAdminAdd = new Button(); btnAdminUpdate = new Button(); btnAdminDelete = new Button();

        dgvUsers = CreateDGV();

        pnlRevFilter = new Panel();
        lblRevStart = new Label(); dtpRevenueStart = new DateTimePicker();
        lblRevEnd = new Label(); dtpRevenueEnd = new DateTimePicker();
        btnGenerateRevenue = new Button();
        dgvRevenue = CreateDGV();
        lblTotalRevenue = new Label();

        btnRefreshStats = new Button();
        dgvStats = CreateDGV();

        SuspendLayout();

        // ── Top bar ──────────────────────────────────────────────────
        pnlTopBar.BackColor = Color.FromArgb(183, 28, 28);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Height = 50;
        lblAdminWelcome.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblAdminWelcome.ForeColor = Color.White;
        lblAdminWelcome.Location = new Point(15, 13);
        lblAdminWelcome.Size = new Size(500, 25);
        StyleButton(btnAdminLogout, "Çıkış", Color.FromArgb(211, 47, 47));
        btnAdminLogout.Size = new Size(100, 32);
        btnAdminLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAdminLogout.Location = new Point(880, 9);
        btnAdminLogout.Click += btnAdminLogout_Click;
        pnlTopBar.Controls.AddRange(new Control[] { lblAdminWelcome, btnAdminLogout });

        // ── TabControl ───────────────────────────────────────────────
        tabAdmin.Dock = DockStyle.Fill;
        tabAdmin.Font = new Font("Segoe UI", 9F);
        tabAdmin.Controls.AddRange(new TabPage[] { tabStationMgmt, tabUsers, tabRevenue, tabStats });
        tabAdmin.SelectedIndexChanged += tabAdmin_SelectedIndexChanged;

        tabStationMgmt.Text = "İstasyon Yönetimi";
        tabUsers.Text = "Kullanıcılar";
        tabRevenue.Text = "Gelir Raporu";
        tabStats.Text = "İstatistikler";
        foreach (var t in tabAdmin.TabPages.Cast<TabPage>())
            t.Padding = new Padding(8);

        // ── Station Management Tab ───────────────────────────────────
        grpStationForm.Text = "İstasyon Formu";
        grpStationForm.Dock = DockStyle.Top;
        grpStationForm.Height = 120;
        grpStationForm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        int x = 10;
        void AddAdminField(Label lbl, string text, Control ctrl, int width)
        {
            lbl.Text = text; lbl.Location = new Point(x, 22); lbl.Size = new Size(80, 18);
            lbl.Font = new Font("Segoe UI", 8F);
            ctrl.Location = new Point(x, 42); ctrl.Size = new Size(width, 23);
            x += width + 15;
        }

        AddAdminField(lblAdminStationName, "İstasyon Adı", txtAdminStationName, 150);
        AddAdminField(lblAdminLocation, "Konum", txtAdminLocation, 150);
        AddAdminField(lblAdminChargerType, "Şarj Tipi", cmbAdminChargerType, 130);
        cmbAdminChargerType.Items.AddRange(new object[] { "AC Type 1", "AC Type 2", "DC Fast Charge" });
        cmbAdminChargerType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAdminChargerType.SelectedIndex = 0;
        AddAdminField(lblAdminSlots, "Slot Sayısı", numAdminSlots, 60);
        numAdminSlots.Minimum = 1; numAdminSlots.Maximum = 50; numAdminSlots.Value = 1;
        AddAdminField(lblAdminPrice, "Fiyat (₺/kWh)", numAdminPrice, 70);
        numAdminPrice.Minimum = 0; numAdminPrice.Maximum = 99; numAdminPrice.DecimalPlaces = 2; numAdminPrice.Value = 3;

        StyleButton(btnAdminAdd, "Ekle", Color.FromArgb(76, 175, 80));
        btnAdminAdd.Location = new Point(10, 80); btnAdminAdd.Size = new Size(80, 28);
        btnAdminAdd.Click += btnAdminAdd_Click;

        StyleButton(btnAdminUpdate, "Güncelle", Color.FromArgb(255, 152, 0));
        btnAdminUpdate.Location = new Point(100, 80); btnAdminUpdate.Size = new Size(90, 28);
        btnAdminUpdate.Click += btnAdminUpdate_Click;

        StyleButton(btnAdminDelete, "Sil", Color.FromArgb(211, 47, 47));
        btnAdminDelete.Location = new Point(200, 80); btnAdminDelete.Size = new Size(80, 28);
        btnAdminDelete.Click += btnAdminDelete_Click;

        grpStationForm.Controls.AddRange(new Control[] {
            lblAdminStationName, txtAdminStationName,
            lblAdminLocation, txtAdminLocation,
            lblAdminChargerType, cmbAdminChargerType,
            lblAdminSlots, numAdminSlots,
            lblAdminPrice, numAdminPrice,
            btnAdminAdd, btnAdminUpdate, btnAdminDelete });

        dgvAdminStations.Dock = DockStyle.Fill;
        dgvAdminStations.SelectionChanged += dgvAdminStations_SelectionChanged;
        tabStationMgmt.Controls.AddRange(new Control[] { dgvAdminStations, grpStationForm });

        // ── Users Tab ────────────────────────────────────────────────
        dgvUsers.Dock = DockStyle.Fill;
        tabUsers.Controls.Add(dgvUsers);

        // ── Revenue Tab ──────────────────────────────────────────────
        pnlRevFilter.Dock = DockStyle.Top;
        pnlRevFilter.Height = 45;
        lblRevStart.Text = "Başlangıç:"; lblRevStart.Location = new Point(5, 12); lblRevStart.Size = new Size(70, 20);
        dtpRevenueStart.Location = new Point(80, 10); dtpRevenueStart.Size = new Size(140, 23);
        dtpRevenueStart.Format = DateTimePickerFormat.Short;
        dtpRevenueStart.Value = DateTime.Now.AddMonths(-1);
        lblRevEnd.Text = "Bitiş:"; lblRevEnd.Location = new Point(235, 12); lblRevEnd.Size = new Size(40, 20);
        dtpRevenueEnd.Location = new Point(280, 10); dtpRevenueEnd.Size = new Size(140, 23);
        dtpRevenueEnd.Format = DateTimePickerFormat.Short;
        StyleButton(btnGenerateRevenue, "Rapor Oluştur", Color.FromArgb(30, 136, 229));
        btnGenerateRevenue.Location = new Point(435, 8); btnGenerateRevenue.Size = new Size(130, 28);
        btnGenerateRevenue.Click += btnGenerateRevenue_Click;
        pnlRevFilter.Controls.AddRange(new Control[] {
            lblRevStart, dtpRevenueStart, lblRevEnd, dtpRevenueEnd, btnGenerateRevenue });

        dgvRevenue.Dock = DockStyle.Fill;
        lblTotalRevenue.Dock = DockStyle.Bottom;
        lblTotalRevenue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotalRevenue.Height = 30;
        lblTotalRevenue.TextAlign = ContentAlignment.MiddleLeft;
        tabRevenue.Controls.AddRange(new Control[] { dgvRevenue, lblTotalRevenue, pnlRevFilter });

        // ── Stats Tab ────────────────────────────────────────────────
        StyleButton(btnRefreshStats, "Yenile", Color.FromArgb(30, 136, 229));
        btnRefreshStats.Dock = DockStyle.Top;
        btnRefreshStats.Height = 35;
        btnRefreshStats.Click += (s, e) => LoadStats();
        dgvStats.Dock = DockStyle.Fill;
        tabStats.Controls.AddRange(new Control[] { dgvStats, btnRefreshStats });

        // ── Form ─────────────────────────────────────────────────────
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 680);
        Controls.Add(tabAdmin);
        Controls.Add(pnlTopBar);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "EV Şarj - Admin Panel";
        Load += AdminForm_Load;

        ResumeLayout(false);
    }

    private static DataGridView CreateDGV() => new()
    {
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        ReadOnly = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None,
        RowHeadersVisible = false,
        Font = new Font("Segoe UI", 9F)
    };

    private static void StyleButton(Button btn, string text, Color backColor)
    {
        btn.BackColor = backColor;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatStyle = FlatStyle.Flat;
        btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btn.ForeColor = Color.White;
        btn.Text = text;
    }
}
