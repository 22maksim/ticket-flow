using TicketFlow.App.Domain.Entities;
using TicketFlow.App.Domain.Enums;
using TicketFlow.App.Storage;

namespace TicketFlow.App.Services;

public class UserService
{
    private readonly DataContext _context;

    public UserService(DataContext context)
    {
        _context = context;
    }

    public IReadOnlyList<User> GetAll() => _context.Users.GetAll();

    public User? GetById(Guid id) => _context.Users.GetById(id);

    public User? FindByLogin(string login) =>
        _context.Users.GetAll().FirstOrDefault(u => string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<User> GetByRole(UserRole role) =>
        _context.Users.GetAll().Where(u => u.Role == role).ToList().AsReadOnly();

    public void UpdateRole(Guid userId, UserRole newRole)
    {
        var user = _context.Users.GetById(userId)
            ?? throw new InvalidOperationException("User not found.");
        user.Role = newRole;
        _context.Users.Update(user);
    }

    public void UpdateFullName(Guid userId, string fullName)
    {
        var user = _context.Users.GetById(userId)
            ?? throw new InvalidOperationException("User not found.");
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("FullName is required.");
        user.FullName = fullName;
        _context.Users.Update(user);
    }

    public void UpdateEmail(Guid userId, string email)
    {
        var user = _context.Users.GetById(userId)
            ?? throw new InvalidOperationException("User not found.");
        user.Email = email;
        _context.Users.Update(user);
    }

    public bool Delete(Guid userId)
    {
        var deleted = _context.Users.Delete(userId);
        if (!deleted) return false;

        foreach (var ticket in _context.Tickets.GetAll().Where(t => t.AssigneeId == userId).ToList())
        {
            ticket.AssigneeId = null;
            ticket.Touch();
            _context.Tickets.Update(ticket);
        }

        return true;
    }
}
