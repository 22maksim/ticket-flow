using TicketFlow.App.Domain.Enums;

namespace TicketFlow.App.UI.Screens;

public class CustomerMenu : MenuScreen
{
    private bool _exit;

    public CustomerMenu(AppContext app) : base(app) { }

    public override string Title => "Меню клиента";

    public bool ShouldExit => _exit;

    protected override IReadOnlyList<string> MenuItems() => new[]
    {
        "Создать новую заявку",
        "Мои заявки",
        "Найти заявку по номеру",
        "Поиск по ключевому слову",
        "Добавить комментарий к заявке",
        "Сменить пароль (выход не реализован)"
    };

    protected override void HandleChoice(int choice)
    {
        switch (choice)
        {
            case 1: CreateTicket(); break;
            case 2: ListMyTickets(); break;
            case 3: FindByNumber(); break;
            case 4: SearchByKeyword(); break;
            case 5: AddComment(); break;
            case 6: ConsoleHelper.WriteInfo("Функция в разработке."); ConsoleHelper.Pause(); break;
        }
    }

    protected override void OnExit()
    {
        App.CurrentUser = null;
        _exit = true;
    }

    private void CreateTicket()
    {
        ConsoleHelper.WriteSubHeader("Новая заявка");
        var title = InputValidator.ReadNonEmpty("Заголовок: ");
        var description = InputValidator.ReadNonEmpty("Описание: ");
        var category = InputValidator.ReadEnum<TicketCategory>("Категория");
        var priority = InputValidator.ReadEnum<Priority>("Приоритет");
        var ticket = App.Tickets.Create(title, description, category, priority, App.CurrentUser!.Id);
        ConsoleHelper.WriteSuccess($"Заявка #{ticket.Number} создана.");
        ConsoleHelper.Pause();
    }

    private void ListMyTickets()
    {
        var list = App.Tickets.SearchByCustomer(App.CurrentUser!.Id);
        TicketListScreen.Render(App, list, "Мои заявки");
        ConsoleHelper.Pause();
    }

    private void FindByNumber()
    {
        var num = InputValidator.ReadInt("Номер заявки: ", 1);
        var ticket = App.Tickets.GetByNumber(num);
        if (ticket == null)
        {
            ConsoleHelper.WriteError("Заявка не найдена.");
        }
        else if (!App.Tickets.CanUserView(App.CurrentUser!, ticket))
        {
            ConsoleHelper.WriteError("Доступ запрещён: это не ваша заявка.");
        }
        else
        {
            TicketDetailScreen.Render(App, ticket);
        }
        ConsoleHelper.Pause();
    }

    private void SearchByKeyword()
    {
        var keyword = InputValidator.ReadNonEmpty("Ключевое слово: ");
        var found = App.Tickets.Search(keyword)
            .Where(t => t.CustomerId == App.CurrentUser!.Id)
            .ToList();
        TicketListScreen.Render(App, found, $"Поиск '{keyword}'");
        ConsoleHelper.Pause();
    }

    private void AddComment()
    {
        var num = InputValidator.ReadInt("Номер заявки: ", 1);
        var ticket = App.Tickets.GetByNumber(num);
        if (ticket == null || !App.Tickets.CanUserView(App.CurrentUser!, ticket))
        {
            ConsoleHelper.WriteError("Заявка недоступна.");
            ConsoleHelper.Pause();
            return;
        }
        var text = InputValidator.ReadNonEmpty("Комментарий: ");
        App.Comments.Add(ticket.Id, App.CurrentUser!.Id, text);
        ConsoleHelper.WriteSuccess("Комментарий добавлен.");
        ConsoleHelper.Pause();
    }
}
