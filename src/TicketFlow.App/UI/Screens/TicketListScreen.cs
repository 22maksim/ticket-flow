using TicketFlow.App.Domain.Entities;

namespace TicketFlow.App.UI.Screens;

public static class TicketListScreen
{
    public static void Render(AppContext app, IReadOnlyList<Ticket> tickets, string title)
    {
        ConsoleHelper.WriteSubHeader($"{title} (всего: {tickets.Count})");
        if (tickets.Count == 0)
        {
            ConsoleHelper.WriteInfo("Список пуст.");
            return;
        }
        var headers = new[] { "№", "Статус", "Приоритет", "Категория", "Заголовок", "Создана", "Клиент" };
        var rows = new List<string[]>();
        foreach (var t in tickets.OrderByDescending(x => x.CreatedAt))
        {
            var customer = app.Users.GetById(t.CustomerId);
            rows.Add(new[]
            {
                t.Number.ToString(),
                t.Status.ToString(),
                t.Priority.ToString(),
                t.Category.ToString(),
                Truncate(t.Title, 40),
                t.CreatedAt.ToLocalTime().ToString("dd.MM.yy HH:mm"),
                customer?.Login ?? "—"
            });
        }
        ConsoleHelper.WriteTable(headers, rows);
    }

    private static string Truncate(string s, int maxLen) =>
        s.Length <= maxLen ? s : s[..(maxLen - 1)] + "…";
}
