using TicketFlow.App.Domain.Entities;
using TicketFlow.App.Domain.Enums;
using TicketFlow.App.Storage;

namespace TicketFlow.App.Services;

public class ReportService
{
    private readonly DataContext _context;

    public ReportService(DataContext context)
    {
        _context = context;
    }

    public Dictionary<TicketStatus, int> CountByStatus()
    {
        var result = new Dictionary<TicketStatus, int>();
        foreach (TicketStatus status in Enum.GetValues<TicketStatus>())
        {
            result[status] = 0;
        }
        foreach (var ticket in _context.Tickets.GetAll())
        {
            result[ticket.Status]++;
        }
        return result;
    }

    public Dictionary<Priority, int> CountByPriority()
    {
        var result = new Dictionary<Priority, int>();
        foreach (Priority p in Enum.GetValues<Priority>())
        {
            result[p] = 0;
        }
        foreach (var ticket in _context.Tickets.GetAll())
        {
            result[ticket.Priority]++;
        }
        return result;
    }

    public Dictionary<TicketCategory, int> CountByCategory()
    {
        var result = new Dictionary<TicketCategory, int>();
        foreach (TicketCategory c in Enum.GetValues<TicketCategory>())
        {
            result[c] = 0;
        }
        foreach (var ticket in _context.Tickets.GetAll())
        {
            result[ticket.Category]++;
        }
        return result;
    }

    public TimeSpan? AverageResolutionTime()
    {
        var closed = _context.Tickets.GetAll()
            .Where(t => t.ClosedAt.HasValue)
            .ToList();
        if (closed.Count == 0) return null;
        var avgTicks = (long)closed.Average(t => (t.ClosedAt!.Value - t.CreatedAt).Ticks);
        return new TimeSpan(avgTicks);
    }

    public IReadOnlyList<(User Agent, int ResolvedCount)> TopAgents(int top = 5)
    {
        var agents = _context.Users.GetAll().Where(u => u.Role == UserRole.Agent).ToList();
        var resolvedTickets = _context.Tickets.GetAll()
            .Where(t => t.Status == TicketStatus.Resolved || t.Status == TicketStatus.Closed)
            .ToList();

        var result = new List<(User, int)>();
        foreach (var agent in agents)
        {
            int count = resolvedTickets.Count(t => t.AssigneeId == agent.Id);
            result.Add((agent, count));
        }
        return result
            .OrderByDescending(x => x.Item2)
            .Take(top)
            .ToList()
            .AsReadOnly();
    }

    public int TotalTickets() => _context.Tickets.GetAll().Count;

    public int TotalUsers() => _context.Users.GetAll().Count;
}
