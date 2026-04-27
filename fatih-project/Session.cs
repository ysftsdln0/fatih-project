using fatih_project.Models;

namespace fatih_project;

public static class Session
{
    public static User? CurrentUser { get; set; }
    public static bool IsAdmin => CurrentUser?.Role == "admin";
    public static bool RestartApp { get; set; }

    public static void Clear()
    {
        CurrentUser = null;
        RestartApp = false;
    }
}
