using System.Security.Cryptography;
using System.Text;
using fatih_project.Data;
using fatih_project.Models;

namespace fatih_project.Services;

public class AuthService
{
    private readonly UserRepository _users = new();

    public User? Login(string email, string password)
    {
        var user = _users.FindByEmail(email);
        return user?.PasswordHash == Hash(password) ? user : null;
    }

    public (bool Success, string Error) Register(string name, string email, string password, string phone)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return (false, "Tüm alanları doldurun.");
        if (_users.EmailExists(email))
            return (false, "Bu e-posta zaten kayıtlı.");
        _users.Insert(new User
        {
            Name = name, Email = email,
            PasswordHash = Hash(password),
            PhoneNumber = phone, Role = "user"
        });
        return (true, string.Empty);
    }

    public static string Hash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLower();
    }
}
