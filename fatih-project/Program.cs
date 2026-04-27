using fatih_project.Data;
using fatih_project.Forms;

namespace fatih_project;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        DatabaseInitializer.Initialize();

        bool run = true;
        while (run)
        {
            Application.Run(new LoginForm());

            if (Session.CurrentUser == null) break;

            if (Session.IsAdmin)
                Application.Run(new AdminForm());
            else
                Application.Run(new MainForm());

            run = Session.RestartApp;
            Session.Clear();
        }
    }
}
