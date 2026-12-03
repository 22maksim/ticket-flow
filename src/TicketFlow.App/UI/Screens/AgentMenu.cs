using TicketFlow.App.Domain.Enums;

namespace TicketFlow.App.UI.Screens;

public class AgentMenu : MenuScreen
{
    private bool _exit;

    public AgentMenu(AppContext app) : base(app) { }

    public override string Title => "Меню агента техподдержки";

    public bool ShouldExit => _exit;

    protected override IReadOnlyList<string> MenuItems() => new[]
    {
        "Все новые заявки",
        "Мои заявки в работе",
        "Все заявки",
        "Открыть заявку по номеру",
        "Назначить заявку себе",
        "Сменить статус заявки",
        "Добавить комментарий",
        "Поиск по ключевому слову"
    };

    protected override void HandleChoice(int choice)
    {
        switch (choice)
        {
            case 1: ListNew(); break;
            case 2: ListMine(); break;
            case 3: ListAll(); break;
            case 4: OpenByNumber(); break;
            case 5: AssignToSelf(); break;
            case 6: ChangeStatus(); break;
            case 7: AddComment(); break;
            case 8: SearchByKeyword(); break;
        }
    }

    protected override void OnExit()
    {
        App.CurrentUser = null;
        _exit = true;
    }

    private void ListNew()
    {
        var list = App.Tickets.Search(TicketStatus.New);
        TicketListScreen.Render(App, list, "Новые заявки");
        ConsoleHelper.Pause();
    }

    private void ListMine()
    {
        var list = App.Tickets.SearchByAssignee(App.CurrentUser!.Id);
        TicketListScreen.Render(App, list, "Мои заявки");
        ConsoleHelper.Pause();
    }

    private void ListAll()
    {
        TicketListScreen.Render(App, App.Tickets.GetAll(), "Все заявки");
        ConsoleHelper.Pause();
    }

    private void OpenByNumber()
    {
        var ticket = AskTicket();
        if (ticket == null) { ConsoleHelper.Pause(); return; }
        TicketDetailScreen.Render(App, ticket);
        ConsoleHelper.Pause();
    }

    private void AssignToSelf()
    {
        var ticket = AskTicket();
        if (ticket == null) { ConsoleHelper.Pause(); return; }
        App.Tickets.AssignTo(ticket.Id, App.CurrentUser!.Id);
        ConsoleHelper.WriteSuccess($"Заявка #{ticket.Number} назначена вам.");
        ConsoleHelper.Pause();
    }

    private void ChangeStatus()
    {
        var ticket = AskTicket();
        if (ticket == null) { ConsoleHelper.Pause(); return; }
        var status = InputValidator.ReadEnum<TicketStatus>("Новый статус");
        App.Tickets.ChangeStatus(ticket.Id, status);
        ConsoleHelper.WriteSuccess($"Статус изменён на {status}.");
        ConsoleHelper.Pause();
    }

    private void AddComment()
    {
        var ticket = AskTicket();
        if (ticket == null) { ConsoleHelper.Pause(); return; }
        var text = InputValidator.ReadNonEmpty("Текст: ");
        App.Comments.Add(ticket.Id, App.CurrentUser!.Id, text);
        ConsoleHelper.WriteSuccess("Комментарий добавлен.");
        ConsoleHelper.Pause();
    }

    private void SearchByKeyword()
    {
        var keyword = InputValidator.ReadNonEmpty("Ключевое слово: ");
        var found = App.Tickets.Search(keyword);
        TicketListScreen.Render(App, found, $"Поиск '{keyword}'");
        ConsoleHelper.Pause();
    }

    private Domain.Entities.Ticket? AskTicket()
    {
        var num = InputValidator.ReadInt("Номер заявки: ", 1);
        var ticket = App.Tickets.GetByNumber(num);
        if (ticket == null) ConsoleHelper.WriteError("Заявка не найдена.");
        return ticket;
    }
}
