namespace fatih_project.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    private Panel pnlCard;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblPassword;
    private TextBox txtPassword;
    private Button btnLogin;
    private LinkLabel lnkRegister;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlCard = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        btnLogin = new Button();
        lnkRegister = new LinkLabel();
        pnlCard.SuspendLayout();
        SuspendLayout();

        // pnlCard
        pnlCard.BackColor = Color.White;
        pnlCard.BorderStyle = BorderStyle.FixedSingle;
        pnlCard.Controls.AddRange(new Control[] {
            lblTitle, lblSubtitle, lblEmail, txtEmail,
            lblPassword, txtPassword, btnLogin, lnkRegister });
        pnlCard.Location = new Point(90, 70);
        pnlCard.Size = new Size(400, 380);

        // lblTitle
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 136, 229);
        lblTitle.Location = new Point(20, 25);
        lblTitle.Size = new Size(360, 35);
        lblTitle.Text = "EV Şarj İstasyonu";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // lblSubtitle
        lblSubtitle.ForeColor = Color.Gray;
        lblSubtitle.Location = new Point(20, 60);
        lblSubtitle.Size = new Size(360, 20);
        lblSubtitle.Text = "Yönetim Sistemi";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

        // lblEmail
        lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblEmail.Location = new Point(30, 100);
        lblEmail.Size = new Size(340, 18);
        lblEmail.Text = "E-Posta";

        // txtEmail
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.Location = new Point(30, 120);
        txtEmail.Size = new Size(340, 26);

        // lblPassword
        lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPassword.Location = new Point(30, 160);
        lblPassword.Size = new Size(340, 18);
        lblPassword.Text = "Şifre";

        // txtPassword
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(30, 180);
        txtPassword.PasswordChar = '*';
        txtPassword.Size = new Size(340, 26);

        // btnLogin
        btnLogin.BackColor = Color.FromArgb(30, 136, 229);
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(30, 230);
        btnLogin.Size = new Size(340, 42);
        btnLogin.Text = "Giriş Yap";
        btnLogin.Click += btnLogin_Click;

        // lnkRegister
        lnkRegister.Location = new Point(30, 290);
        lnkRegister.Size = new Size(340, 20);
        lnkRegister.Text = "Hesabın yok mu? Kayıt ol";
        lnkRegister.TextAlign = ContentAlignment.MiddleCenter;
        lnkRegister.LinkClicked += lnkRegister_LinkClicked;

        // LoginForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(240, 244, 248);
        ClientSize = new Size(580, 520);
        Controls.Add(pnlCard);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "EV Şarj İstasyonu Yönetim Sistemi";
        AcceptButton = btnLogin;

        pnlCard.ResumeLayout(false);
        ResumeLayout(false);
    }
}
