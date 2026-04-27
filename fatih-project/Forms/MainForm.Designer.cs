namespace fatih_project.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    // Top bar
    private Panel pnlTopBar;
    private Label lblWelcome;
    private Button btnLogout;

    // TabControl
    private TabControl tabMain;
    private TabPage tabDashboard;
    private TabPage tabStations;
    private TabPage tabReservation;
    private TabPage tabVehicles;
    private TabPage tabHistory;
    private TabPage tabPayments;

    // Dashboard controls
    private DataGridView dgvDashboard;
    private Label lblTotalSpent;

    // Stations controls
    private ComboBox cmbChargerFilter;
    private Button btnFilterStations;
    private DataGridView dgvStations;

    // Reservation controls
    private GroupBox grpMakeReservation;
    private Label lblResStation;
    private ComboBox cmbReservationStation;
    private Label lblResDate;
    private DateTimePicker dtpReservation;
    private Button btnReserve;
    private GroupBox grpMyReservations;
    private DataGridView dgvReservations;
    private Button btnCancelReservation;

    // Vehicles controls
    private GroupBox grpAddVehicle;
    private Label lblBrand;
    private TextBox txtBrand;
    private Label lblModel;
    private TextBox txtModel;
    private Label lblBattery;
    private TextBox txtBattery;
    private Button btnAddVehicle;
    private DataGridView dgvVehicles;
    private Button btnDeleteVehicle;

    // History controls
    private DataGridView dgvHistory;
    private Label lblTotalEnergy;
    private Label lblTotalCost;

    // Payment controls
    private GroupBox grpPayment;
    private Label lblSessionId;
    private TextBox txtSessionId;
    private Label lblAmount;
    private TextBox txtAmount;
    private Label lblPayMethod;
    private ComboBox cmbPaymentMethod;
    private Button btnPay;
    private DataGridView dgvPayments;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        // Top bar
        pnlTopBar = new Panel();
        lblWelcome = new Label();
        btnLogout = new Button();

        // Tabs
        tabMain = new TabControl();
        tabDashboard = new TabPage();
        tabStations = new TabPage();
        tabReservation = new TabPage();
        tabVehicles = new TabPage();
        tabHistory = new TabPage();
        tabPayments = new TabPage();

        // Dashboard
        dgvDashboard = CreateDGV();
        lblTotalSpent = new Label();

        // Stations
        cmbChargerFilter = new ComboBox();
        btnFilterStations = new Button();
        dgvStations = CreateDGV();

        // Reservation
        grpMakeReservation = new GroupBox();
        lblResStation = new Label();
        cmbReservationStation = new ComboBox();
        lblResDate = new Label();
        dtpReservation = new DateTimePicker();
        btnReserve = new Button();
        grpMyReservations = new GroupBox();
        dgvReservations = CreateDGV();
        btnCancelReservation = new Button();

        // Vehicles
        grpAddVehicle = new GroupBox();
        lblBrand = new Label();
        txtBrand = new TextBox();
        lblModel = new Label();
        txtModel = new TextBox();
        lblBattery = new Label();
        txtBattery = new TextBox();
        btnAddVehicle = new Button();
        dgvVehicles = CreateDGV();
        btnDeleteVehicle = new Button();

        // History
        dgvHistory = CreateDGV();
        lblTotalEnergy = new Label();
        lblTotalCost = new Label();

        // Payments
        grpPayment = new GroupBox();
        lblSessionId = new Label();
        txtSessionId = new TextBox();
        lblAmount = new Label();
        txtAmount = new TextBox();
        lblPayMethod = new Label();
        cmbPaymentMethod = new ComboBox();
        btnPay = new Button();
        dgvPayments = CreateDGV();

        SuspendLayout();

        // ── Top bar ──────────────────────────────────────────────────
        pnlTopBar.BackColor = Color.FromArgb(30, 136, 229);
        pnlTopBar.Dock = DockStyle.Top;
        pnlTopBar.Height = 50;
        pnlTopBar.Controls.Add(lblWelcome);
        pnlTopBar.Controls.Add(btnLogout);

        lblWelcome.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblWelcome.ForeColor = Color.White;
        lblWelcome.Location = new Point(15, 13);
        lblWelcome.Size = new Size(600, 25);

        StyleButton(btnLogout, "Çıkış", Color.FromArgb(211, 47, 47));
        btnLogout.Size = new Size(100, 32);
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.Location = new Point(880, 9);
        btnLogout.Click += btnLogout_Click;

        // ── TabControl ───────────────────────────────────────────────
        tabMain.Dock = DockStyle.Fill;
        tabMain.Font = new Font("Segoe UI", 9F);
        tabMain.Controls.AddRange(new TabPage[] {
            tabDashboard, tabStations, tabReservation,
            tabVehicles, tabHistory, tabPayments });
        tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;

        tabDashboard.Text = "Dashboard";
        tabStations.Text = "İstasyonlar";
        tabReservation.Text = "Rezervasyon";
        tabVehicles.Text = "Araçlarım";
        tabHistory.Text = "Şarj Geçmişi";
        tabPayments.Text = "Ödemeler";
        foreach (var t in tabMain.TabPages.Cast<TabPage>())
            t.Padding = new Padding(10);

        // ── Dashboard Tab ────────────────────────────────────────────
        dgvDashboard.Dock = DockStyle.Fill;
        lblTotalSpent.Dock = DockStyle.Bottom;
        lblTotalSpent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotalSpent.Height = 30;
        lblTotalSpent.TextAlign = ContentAlignment.MiddleLeft;
        tabDashboard.Controls.AddRange(new Control[] { dgvDashboard, lblTotalSpent });

        // ── Stations Tab ─────────────────────────────────────────────
        var pnlStFilter = new Panel { Dock = DockStyle.Top, Height = 40 };
        var lblFilter = new Label { Text = "Şarj Tipi:", Location = new Point(0, 10), Size = new Size(70, 20) };
        cmbChargerFilter.Items.AddRange(new object[] { "Tümü", "AC Type 1", "AC Type 2", "DC Fast Charge" });
        cmbChargerFilter.SelectedIndex = 0;
        cmbChargerFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbChargerFilter.Location = new Point(75, 8);
        cmbChargerFilter.Size = new Size(160, 23);
        StyleButton(btnFilterStations, "Filtrele", Color.FromArgb(30, 136, 229));
        btnFilterStations.Location = new Point(245, 7);
        btnFilterStations.Size = new Size(90, 26);
        btnFilterStations.Click += btnFilterStations_Click;
        pnlStFilter.Controls.AddRange(new Control[] { lblFilter, cmbChargerFilter, btnFilterStations });
        dgvStations.Dock = DockStyle.Fill;
        tabStations.Controls.AddRange(new Control[] { dgvStations, pnlStFilter });

        // ── Reservation Tab ──────────────────────────────────────────
        grpMakeReservation.Text = "Rezervasyon Yap";
        grpMakeReservation.Dock = DockStyle.Top;
        grpMakeReservation.Height = 120;
        grpMakeReservation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        lblResStation.Text = "İstasyon:";
        lblResStation.Location = new Point(10, 25);
        lblResStation.Size = new Size(70, 20);
        cmbReservationStation.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbReservationStation.Location = new Point(85, 22);
        cmbReservationStation.Size = new Size(250, 23);
        lblResDate.Text = "Tarih/Saat:";
        lblResDate.Location = new Point(10, 60);
        lblResDate.Size = new Size(70, 20);
        dtpReservation.Location = new Point(85, 57);
        dtpReservation.Size = new Size(250, 23);
        dtpReservation.Format = DateTimePickerFormat.Custom;
        dtpReservation.CustomFormat = "dd.MM.yyyy HH:mm";
        dtpReservation.ShowUpDown = true;
        StyleButton(btnReserve, "Rezervasyon Yap", Color.FromArgb(76, 175, 80));
        btnReserve.Location = new Point(350, 22);
        btnReserve.Size = new Size(160, 55);
        btnReserve.Click += btnReserve_Click;
        grpMakeReservation.Controls.AddRange(new Control[] {
            lblResStation, cmbReservationStation, lblResDate, dtpReservation, btnReserve });

        grpMyReservations.Text = "Rezervasyonlarım";
        grpMyReservations.Dock = DockStyle.Fill;
        grpMyReservations.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvReservations.Dock = DockStyle.Fill;
        StyleButton(btnCancelReservation, "İptal Et", Color.FromArgb(211, 47, 47));
        btnCancelReservation.Dock = DockStyle.Bottom;
        btnCancelReservation.Height = 35;
        btnCancelReservation.Click += btnCancelReservation_Click;
        grpMyReservations.Controls.AddRange(new Control[] { dgvReservations, btnCancelReservation });
        tabReservation.Controls.AddRange(new Control[] { grpMyReservations, grpMakeReservation });

        // ── Vehicles Tab ─────────────────────────────────────────────
        grpAddVehicle.Text = "Araç Ekle";
        grpAddVehicle.Dock = DockStyle.Top;
        grpAddVehicle.Height = 80;
        grpAddVehicle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        lblBrand.Text = "Marka:"; lblBrand.Location = new Point(10, 25); lblBrand.Size = new Size(50, 20);
        txtBrand.Location = new Point(65, 22); txtBrand.Size = new Size(120, 23);
        lblModel.Text = "Model:"; lblModel.Location = new Point(200, 25); lblModel.Size = new Size(45, 20);
        txtModel.Location = new Point(250, 22); txtModel.Size = new Size(120, 23);
        lblBattery.Text = "Batarya (kWh):"; lblBattery.Location = new Point(385, 25); lblBattery.Size = new Size(95, 20);
        txtBattery.Location = new Point(485, 22); txtBattery.Size = new Size(70, 23);
        StyleButton(btnAddVehicle, "Ekle", Color.FromArgb(76, 175, 80));
        btnAddVehicle.Location = new Point(570, 18);
        btnAddVehicle.Size = new Size(80, 30);
        btnAddVehicle.Click += btnAddVehicle_Click;
        grpAddVehicle.Controls.AddRange(new Control[] {
            lblBrand, txtBrand, lblModel, txtModel, lblBattery, txtBattery, btnAddVehicle });

        dgvVehicles.Dock = DockStyle.Fill;
        StyleButton(btnDeleteVehicle, "Seçili Aracı Sil", Color.FromArgb(211, 47, 47));
        btnDeleteVehicle.Dock = DockStyle.Bottom;
        btnDeleteVehicle.Height = 35;
        btnDeleteVehicle.Click += btnDeleteVehicle_Click;
        tabVehicles.Controls.AddRange(new Control[] { dgvVehicles, btnDeleteVehicle, grpAddVehicle });

        // ── History Tab ──────────────────────────────────────────────
        dgvHistory.Dock = DockStyle.Fill;
        var pnlHistSummary = new Panel { Dock = DockStyle.Bottom, Height = 60 };
        lblTotalEnergy.Location = new Point(10, 10); lblTotalEnergy.Size = new Size(300, 20);
        lblTotalEnergy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotalCost.Location = new Point(10, 35); lblTotalCost.Size = new Size(300, 20);
        lblTotalCost.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        pnlHistSummary.Controls.AddRange(new Control[] { lblTotalEnergy, lblTotalCost });
        tabHistory.Controls.AddRange(new Control[] { dgvHistory, pnlHistSummary });

        // ── Payments Tab ─────────────────────────────────────────────
        grpPayment.Text = "Ödeme Yap";
        grpPayment.Dock = DockStyle.Top;
        grpPayment.Height = 80;
        grpPayment.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        lblSessionId.Text = "Oturum ID:"; lblSessionId.Location = new Point(10, 25); lblSessionId.Size = new Size(75, 20);
        txtSessionId.Location = new Point(90, 22); txtSessionId.Size = new Size(70, 23);
        lblAmount.Text = "Tutar (₺):"; lblAmount.Location = new Point(175, 25); lblAmount.Size = new Size(65, 20);
        txtAmount.Location = new Point(245, 22); txtAmount.Size = new Size(80, 23);
        lblPayMethod.Text = "Yöntem:"; lblPayMethod.Location = new Point(340, 25); lblPayMethod.Size = new Size(55, 20);
        cmbPaymentMethod.Items.AddRange(new object[] { "Kredi Kartı", "Banka Kartı", "Nakit" });
        cmbPaymentMethod.SelectedIndex = 0;
        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentMethod.Location = new Point(400, 22);
        cmbPaymentMethod.Size = new Size(120, 23);
        StyleButton(btnPay, "Öde", Color.FromArgb(30, 136, 229));
        btnPay.Location = new Point(535, 18);
        btnPay.Size = new Size(80, 30);
        btnPay.Click += btnPay_Click;
        grpPayment.Controls.AddRange(new Control[] {
            lblSessionId, txtSessionId, lblAmount, txtAmount,
            lblPayMethod, cmbPaymentMethod, btnPay });

        dgvPayments.Dock = DockStyle.Fill;
        tabPayments.Controls.AddRange(new Control[] { dgvPayments, grpPayment });

        // ── Form ─────────────────────────────────────────────────────
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 680);
        Controls.Add(tabMain);
        Controls.Add(pnlTopBar);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "EV Şarj İstasyonu Yönetim Sistemi";
        Load += MainForm_Load;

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
