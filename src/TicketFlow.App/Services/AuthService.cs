using System.Security.Cryptography;
using System.Text;
using TicketFlow.App.Domain.Entities;
using TicketFlow.App.Domain.Enums;
using TicketFlow.App.Storage;

namespace TicketFlow.App.Services;

public class AuthService
{
    private readonly DataContext _context;

    public AuthService(DataContext context)
    {
        _context = context;
    }

    public User Register(string login, string password, string fullName, string email, UserRole role = UserRole.Customer)
    {
        if (string.IsNullOrWhiteSpace(login)) throw new ArgumentException("Login is required.", nameof(login));
        if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Password is required.", nameof(password));
        if (_context.Users.GetAll().Any(u => string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException($"Login '{login}' is already taken.");
        }

        var user = new User(login, HashPassword(password), fullName, email, role);
        _context.Users.Add(user);
        return user;
    }

    public User? Login(string login, string password)
    {
        var hash = HashPassword(password);
        return _context.Users.GetAll().FirstOrDefault(u =>
            string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase) &&
            u.PasswordHash == hash);
    }

    public static string HashPassword(string password)
    {
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = SHA256.HashData(bytes);
        var sb = new StringBuilder(hash.Length * 2);
        foreach (var b in hash)
        {
            sb.Append(b.ToString("x2"));
        }
        return sb.ToString();
    }
}
