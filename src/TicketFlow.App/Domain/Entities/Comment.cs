namespace TicketFlow.App.Domain.Entities;

public class Comment : IEntity
{
    public Guid Id { get; init; }
    public Guid TicketId { get; set; }
    public Guid AuthorId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; init; }

    public Comment()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    public Comment(Guid ticketId, Guid authorId, string text)
        : this()
    {
        TicketId = ticketId;
        AuthorId = authorId;
        Text = text;
    }

    public override string ToString() => $"[{CreatedAt:g}] {Text}";
}
