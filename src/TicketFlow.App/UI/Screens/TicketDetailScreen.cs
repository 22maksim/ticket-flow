using TicketFlow.App.Domain.Entities;
using TicketFlow.App.Domain.Enums;

namespace TicketFlow.App.UI.Screens;

public static class TicketDetailScreen
{
    public static void Render(AppContext app, Ticket ticket)
    {
        var customer = app.Users.GetById(ticket.CustomerId);
        var assignee = ticket.AssigneeId.HasValue ? app.Users.GetById(ticket.AssigneeId.Value) : null;

        ConsoleHelper.WriteSubHeader($"Заявка #{ticket.Number}");
        Console.WriteLine($"  Заголовок:  {ticket.Title}");
        Console.Write("  Статус:     ");
        ConsoleHelper.WriteLine(ticket.Status.ToString(), ConsoleHelper.StatusColor(ticket.Status));
        Console.Write("  Приоритет:  ");
        ConsoleHelper.WriteLine(ticket.Priority.ToString(), ConsoleHelper.PriorityColor(ticket.Priority));
        Console.WriteLine($"  Категория:  {ticket.Category}");
        Console.WriteLine($"  Клиент:     {customer?.FullName ?? "—"} ({customer?.Login ?? "—"})");
        Console.WriteLine($"  Исполнитель:{(assignee == null ? " не назначен" : $" {assignee.FullName} ({assignee.Login})")}");
        Console.WriteLine($"  Создана:    {ticket.CreatedAt.ToLocalTime():dd.MM.yyyy HH:mm}");
        Console.WriteLine($"  Обновлена:  {ticket.UpdatedAt.ToLocalTime():dd.MM.yyyy HH:mm}");
        if (ticket.ClosedAt.HasValue)
        {
            Console.WriteLine($"  Закрыта:    {ticket.ClosedAt.Value.ToLocalTime():dd.MM.yyyy HH:mm}");
        }
        Console.WriteLine();
        Console.WriteLine("  Описание:");
        Console.WriteLine($"    {ticket.Description}");

        var comments = app.Comments.GetForTicket(ticket.Id);
        ConsoleHelper.WriteSubHeader($"Комментарии ({comments.Count})");
        if (comments.Count == 0)
        {
            ConsoleHelper.WriteInfo("  Пока нет комментариев.");
        }
        else
        {
            foreach (var c in comments)
            {
                var author = app.Users.GetById(c.AuthorId);
                var roleColor = author?.Role switch
                {
                    UserRole.Agent => ConsoleColor.Cyan,
                    UserRole.Admin => ConsoleColor.Magenta,
                    _ => ConsoleColor.White
                };
                ConsoleHelper.Write($"  [{c.CreatedAt.ToLocalTime():dd.MM HH:mm}] ", ConsoleColor.DarkGray);
                ConsoleHelper.Write($"{author?.FullName ?? "—"} ", roleColor);
                ConsoleHelper.WriteLine($"({author?.Role.ToString() ?? "?"})", ConsoleColor.DarkGray);
                Console.WriteLine($"    {c.Text}");
            }
        }
    }
}
