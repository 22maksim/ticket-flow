using TicketFlow.App.Domain.Enums;

namespace TicketFlow.App.UI.Screens;

public class AdminMenu : MenuScreen
{
    private bool _exit;

    public AdminMenu(AppContext app) : base(app) { }

    public override string Title => "Меню администратора";

    public bool ShouldExit => _exit;

    protected override IReadOnlyList<string> MenuItems() => new[]
    {
        "Список пользователей",
        "Создать пользователя",
        "Сменить роль пользователя",
        "Удалить пользователя",
        "Все заявки",
        "Удалить заявку",
        "Отчёт: по статусам",
        "Отчёт: по приоритетам",
        "Отчёт: по категориям",
        "Отчёт: топ-агенты + среднее время"
    };

    protected override void HandleChoice(int choice)
    {
        switch (choice)
        {
            case 1: ListUsers(); break;
            case 2: CreateUser(); break;
            case 3: ChangeRole(); break;
            case 4: DeleteUser(); break;
            case 5: ListAllTickets(); break;
            case 6: DeleteTicket(); break;
            case 7: ReportByStatus(); break;
            case 8: ReportByPriority(); break;
            case 9: ReportByCategory(); break;
            case 10: ReportTopAgents(); break;
        }
    }

    protected override void OnExit()
    {
        App.CurrentUser = null;
        _exit = true;
    }

    private void ListUsers()
    {
        ConsoleHelper.WriteSubHeader("Пользователи");
        var users = App.Users.GetAll();
        var rows = users.Select(u => new[]
        {
            u.Login,
            u.FullName,
            u.Email,
            u.Role.ToString(),
            u.CreatedAt.ToLocalTime().ToString("dd.MM.yyyy")
        });
        ConsoleHelper.WriteTable(new[] { "Логин", "ФИО", "Email", "Роль", "Создан" }, rows);
        ConsoleHelper.Pause();
    }

    private void CreateUser()
    {
        ConsoleHelper.WriteSubHeader("Новый пользователь");
        var login = InputValidator.ReadNonEmpty("Логин: ");
        var password = InputValidator.ReadPassword("Пароль: ");
        var fullName = InputValidator.ReadNonEmpty("ФИО: ");
        var email = InputValidator.ReadEmail("Email: ");
        var role = InputValidator.ReadEnum<UserRole>("Роль");
        try
        {
            App.Auth.Register(login, password, fullName, email, role);
            ConsoleHelper.WriteSuccess("Пользователь создан.");
        }
        catch (Exception ex)
        {
            ConsoleHelper.WriteError(ex.Message);
        }
        ConsoleHelper.Pause();
    }

    private void ChangeRole()
    {
        var login = InputValidator.ReadNonEmpty("Логин пользователя: ");
        var user = App.Users.FindByLogin(login);
        if (user == null) { ConsoleHelper.WriteError("Не найден."); ConsoleHelper.Pause(); return; }
        var role = InputValidator.ReadEnum<UserRole>("Новая роль");
        App.Users.UpdateRole(user.Id, role);
        ConsoleHelper.WriteSuccess($"Роль изменена на {role}.");
        ConsoleHelper.Pause();
    }

    private void DeleteUser()
    {
        var login = InputValidator.ReadNonEmpty("Логин пользователя: ");
        var user = App.Users.FindByLogin(login);
        if (user == null) { ConsoleHelper.WriteError("Не найден."); ConsoleHelper.Pause(); return; }
        if (user.Id == App.CurrentUser!.Id) { ConsoleHelper.WriteError("Нельзя удалить самого себя."); ConsoleHelper.Pause(); return; }
        if (!InputValidator.Confirm($"Удалить пользователя '{user.Login}'?")) return;
        if (App.Users.Delete(user.Id))
        {
            ConsoleHelper.WriteSuccess("Пользователь удалён, его назначения сняты с заявок.");
        }
        else
        {
            ConsoleHelper.WriteError("Не удалось удалить.");
        }
        ConsoleHelper.Pause();
    }

    private void ListAllTickets()
    {
        TicketListScreen.Render(App, App.Tickets.GetAll(), "Все заявки");
        ConsoleHelper.Pause();
    }

    private void DeleteTicket()
    {
        var num = InputValidator.ReadInt("Номер заявки: ", 1);
        var ticket = App.Tickets.GetByNumber(num);
        if (ticket == null) { ConsoleHelper.WriteError("Заявка не найдена."); ConsoleHelper.Pause(); return; }
        if (!InputValidator.Confirm($"Удалить заявку #{ticket.Number}?")) return;
        App.Tickets.Delete(ticket.Id);
        ConsoleHelper.WriteSuccess("Удалено.");
        ConsoleHelper.Pause();
    }

    private void ReportByStatus()
    {
        ConsoleHelper.WriteSubHeader("Отчёт: количество заявок по статусам");
        var report = App.Reports.CountByStatus();
        var rows = report.Select(kv => new[] { kv.Key.ToString(), kv.Value.ToString() });
        ConsoleHelper.WriteTable(new[] { "Статус", "Кол-во" }, rows);
        ConsoleHelper.Pause();
    }

    private void ReportByPriority()
    {
        ConsoleHelper.WriteSubHeader("Отчёт: количество заявок по приоритетам");
        var report = App.Reports.CountByPriority();
        var rows = report.Select(kv => new[] { kv.Key.ToString(), kv.Value.ToString() });
        ConsoleHelper.WriteTable(new[] { "Приоритет", "Кол-во" }, rows);
        ConsoleHelper.Pause();
    }

    private void ReportByCategory()
    {
        ConsoleHelper.WriteSubHeader("Отчёт: количество заявок по категориям");
        var report = App.Reports.CountByCategory();
        var rows = report.Select(kv => new[] { kv.Key.ToString(), kv.Value.ToString() });
        ConsoleHelper.WriteTable(new[] { "Категория", "Кол-во" }, rows);
        ConsoleHelper.Pause();
    }

    private void ReportTopAgents()
    {
        ConsoleHelper.WriteSubHeader("Отчёт: эффективность агентов");
        var top = App.Reports.TopAgents();
        if (top.Count == 0) ConsoleHelper.WriteInfo("Нет агентов.");
        else
        {
            var rows = top.Select(x => new[] { x.Agent.Login, x.Agent.FullName, x.ResolvedCount.ToString() });
            ConsoleHelper.WriteTable(new[] { "Логин", "ФИО", "Решено/Закрыто" }, rows);
        }
        var avg = App.Reports.AverageResolutionTime();
        if (avg.HasValue)
        {
            ConsoleHelper.WriteInfo($"Среднее время до закрытия: {avg.Value.TotalHours:F1} ч.");
        }
        else
        {
            ConsoleHelper.WriteInfo("Закрытых заявок ещё нет.");
        }
        ConsoleHelper.Pause();
    }
}
