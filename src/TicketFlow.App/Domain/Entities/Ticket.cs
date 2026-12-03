using TicketFlow.App.Domain.Enums;

namespace TicketFlow.App.Domain.Entities;

public class Ticket : IEntity
{
    public Guid Id { get; init; }
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public Priority Priority { get; set; }
    public TicketStatus Status { get; set; }
    public Guid CustomerId { get; set; }
    public Guid? AssigneeId { get; set; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public Ticket()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
        Status = TicketStatus.New;
    }

    public Ticket(string title, string description, TicketCategory category, Priority priority, Guid customerId)
        : this()
    {
        Title = title;
        Description = description;
        Category = category;
        Priority = priority;
        CustomerId = customerId;
    }

    public void Touch() => UpdatedAt = DateTime.UtcNow;

    public override string ToString() => $"#{Number} [{Status}] {Title}";
}
