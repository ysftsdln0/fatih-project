using fatih_project.Services;

namespace fatih_project.Forms;

public partial class RegisterForm : Form
{
    private readonly AuthService _auth = new();

    public RegisterForm()
    {
        InitializeComponent();
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        var (success, error) = _auth.Register(
            txtName.Text.Trim(),
            txtEmail.Text.Trim(),
            txtPassword.Text,
            txtPhone.Text.Trim());

        if (!success)
        {
            MessageBox.Show(error, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show("Kayıt başarılı! Giriş yapabilirsiniz.", "Başarılı",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }

    private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        Close();
    }
}
