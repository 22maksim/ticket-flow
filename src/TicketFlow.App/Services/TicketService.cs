using TicketFlow.App.Domain.Entities;
using TicketFlow.App.Domain.Enums;
using TicketFlow.App.Storage;

namespace TicketFlow.App.Services;

public class TicketService
{
    private readonly DataContext _context;

    public TicketService(DataContext context)
    {
        _context = context;
    }

    public Ticket Create(string title, string description, TicketCategory category, Priority priority, Guid customerId)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.", nameof(title));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required.", nameof(description));

        var ticket = new Ticket(title, description, category, priority, customerId)
        {
            Number = _context.NextTicketNumber()
        };
        _context.Tickets.Add(ticket);
        return ticket;
    }

    public IReadOnlyList<Ticket> GetAll() => _context.Tickets.GetAll();

    public Ticket? GetById(Guid id) => _context.Tickets.GetById(id);

    public Ticket? GetByNumber(int number) =>
        _context.Tickets.GetAll().FirstOrDefault(t => t.Number == number);

    public IReadOnlyList<Ticket> GetForUser(User user)
    {
        return user.Role switch
        {
            UserRole.Customer => _context.Tickets.GetAll().Where(t => t.CustomerId == user.Id).ToList().AsReadOnly(),
            UserRole.Agent or UserRole.Admin => _context.Tickets.GetAll(),
            _ => Array.Empty<Ticket>()
        };
    }

    public bool CanUserView(User user, Ticket ticket)
    {
        if (user.Role == UserRole.Admin || user.Role == UserRole.Agent) return true;
        return ticket.CustomerId == user.Id;
    }

    public IReadOnlyList<Ticket> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return Array.Empty<Ticket>();
        var k = keyword.Trim();
        return _context.Tickets.GetAll()
            .Where(t => t.Title.Contains(k, StringComparison.OrdinalIgnoreCase)
                     || t.Description.Contains(k, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Ticket> Search(TicketStatus status) =>
        _context.Tickets.GetAll().Where(t => t.Status == status).ToList().AsReadOnly();

    public IReadOnlyList<Ticket> Search(Priority priority) =>
        _context.Tickets.GetAll().Where(t => t.Priority == priority).ToList().AsReadOnly();

    public IReadOnlyList<Ticket> SearchByCustomer(Guid customerId) =>
        _context.Tickets.GetAll().Where(t => t.CustomerId == customerId).ToList().AsReadOnly();

    public IReadOnlyList<Ticket> SearchByAssignee(Guid assigneeId) =>
        _context.Tickets.GetAll().Where(t => t.AssigneeId == assigneeId).ToList().AsReadOnly();

    public void AssignTo(Guid ticketId, Guid agentId)
    {
        var ticket = Require(ticketId);
        ticket.AssigneeId = agentId;
        if (ticket.Status == TicketStatus.New) ticket.Status = TicketStatus.InProgress;
        ticket.Touch();
        _context.Tickets.Update(ticket);
    }

    public void ChangeStatus(Guid ticketId, TicketStatus newStatus)
    {
        var ticket = Require(ticketId);
        ticket.Status = newStatus;
        if (newStatus == TicketStatus.Closed)
        {
            ticket.ClosedAt = DateTime.UtcNow;
        }
        ticket.Touch();
        _context.Tickets.Update(ticket);
    }

    public void ChangePriority(Guid ticketId, Priority newPriority)
    {
        var ticket = Require(ticketId);
        ticket.Priority = newPriority;
        ticket.Touch();
        _context.Tickets.Update(ticket);
    }

    public bool Delete(Guid ticketId)
    {
        foreach (var c in _context.Comments.GetAll().Where(c => c.TicketId == ticketId).ToList())
        {
            _context.Comments.Delete(c.Id);
        }
        return _context.Tickets.Delete(ticketId);
    }

    private Ticket Require(Guid id) =>
        _context.Tickets.GetById(id)
        ?? throw new InvalidOperationException($"Ticket {id} not found.");
}
