using TicketFlow.App.Domain.Enums;

namespace TicketFlow.App.Domain.Entities;

public class User : IEntity
{
    public Guid Id { get; init; }
    public string Login { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; init; }

    public User()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    public User(string login, string passwordHash, string fullName, string email, UserRole role)
        : this()
    {
        Login = login;
        PasswordHash = passwordHash;
        FullName = fullName;
        Email = email;
        Role = role;
    }

    public override string ToString() => $"{FullName} ({Login}) [{Role}]";
}
