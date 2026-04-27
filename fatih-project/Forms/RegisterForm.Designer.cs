namespace fatih_project.Forms;

partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlCard;
    private Label lblTitle;
    private Label lblName;
    private TextBox txtName;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblPassword;
    private TextBox txtPassword;
    private Label lblPhone;
    private TextBox txtPhone;
    private Button btnRegister;
    private LinkLabel lnkLogin;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlCard = new Panel();
        lblTitle = new Label();
        lblName = new Label();
        txtName = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        btnRegister = new Button();
        lnkLogin = new LinkLabel();
        pnlCard.SuspendLayout();
        SuspendLayout();

        // pnlCard
        pnlCard.BackColor = Color.White;
        pnlCard.BorderStyle = BorderStyle.FixedSingle;
        pnlCard.Controls.AddRange(new Control[] {
            lblTitle, lblName, txtName, lblEmail, txtEmail,
            lblPassword, txtPassword, lblPhone, txtPhone,
            btnRegister, lnkLogin });
        pnlCard.Location = new Point(90, 50);
        pnlCard.Size = new Size(400, 460);

        // lblTitle
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 136, 229);
        lblTitle.Location = new Point(20, 20);
        lblTitle.Size = new Size(360, 30);
        lblTitle.Text = "Yeni Hesap Oluştur";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // Helper to position label+textbox pairs
        int y = 70;

        lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblName.Location = new Point(30, y); lblName.Size = new Size(340, 18); lblName.Text = "Ad Soyad"; y += 20;
        txtName.Font = new Font("Segoe UI", 10F);
        txtName.Location = new Point(30, y); txtName.Size = new Size(340, 26); y += 40;

        lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblEmail.Location = new Point(30, y); lblEmail.Size = new Size(340, 18); lblEmail.Text = "E-Posta"; y += 20;
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.Location = new Point(30, y); txtEmail.Size = new Size(340, 26); y += 40;

        lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPassword.Location = new Point(30, y); lblPassword.Size = new Size(340, 18); lblPassword.Text = "Şifre"; y += 20;
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(30, y); txtPassword.Size = new Size(340, 26);
        txtPassword.PasswordChar = '*'; y += 40;

        lblPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPhone.Location = new Point(30, y); lblPhone.Size = new Size(340, 18); lblPhone.Text = "Telefon"; y += 20;
        txtPhone.Font = new Font("Segoe UI", 10F);
        txtPhone.Location = new Point(30, y); txtPhone.Size = new Size(340, 26); y += 40;

        // btnRegister
        btnRegister.BackColor = Color.FromArgb(76, 175, 80);
        btnRegister.FlatAppearance.BorderSize = 0;
        btnRegister.FlatStyle = FlatStyle.Flat;
        btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnRegister.ForeColor = Color.White;
        btnRegister.Location = new Point(30, y);
        btnRegister.Size = new Size(340, 42);
        btnRegister.Text = "Kayıt Ol";
        btnRegister.Click += btnRegister_Click;

        // lnkLogin
        lnkLogin.Location = new Point(30, y + 55);
        lnkLogin.Size = new Size(340, 20);
        lnkLogin.Text = "Zaten hesabın var mı? Giriş yap";
        lnkLogin.TextAlign = ContentAlignment.MiddleCenter;
        lnkLogin.LinkClicked += lnkLogin_LinkClicked;

        // RegisterForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(240, 244, 248);
        ClientSize = new Size(580, 560);
        Controls.Add(pnlCard);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Kayıt Ol";
        AcceptButton = btnRegister;

        pnlCard.ResumeLayout(false);
        ResumeLayout(false);
    }
}
