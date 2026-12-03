using TicketFlow.App.Domain.Entities;
using TicketFlow.App.Storage;

namespace TicketFlow.App.Services;

public class CommentService
{
    private readonly DataContext _context;

    public CommentService(DataContext context)
    {
        _context = context;
    }

    public Comment Add(Guid ticketId, Guid authorId, string text)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Comment text is required.", nameof(text));

        var ticket = _context.Tickets.GetById(ticketId)
            ?? throw new InvalidOperationException("Ticket not found.");

        var comment = new Comment(ticketId, authorId, text.Trim());
        _context.Comments.Add(comment);

        ticket.Touch();
        _context.Tickets.Update(ticket);

        return comment;
    }

    public IReadOnlyList<Comment> GetForTicket(Guid ticketId) =>
        _context.Comments.GetAll()
            .Where(c => c.TicketId == ticketId)
            .OrderBy(c => c.CreatedAt)
            .ToList()
            .AsReadOnly();
}
