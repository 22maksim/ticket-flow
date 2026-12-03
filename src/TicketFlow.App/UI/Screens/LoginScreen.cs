using TicketFlow.App.Domain.Enums;

namespace TicketFlow.App.UI.Screens;

public class LoginScreen : MenuScreen
{
    public LoginScreen(AppContext app) : base(app) { }

    public override string Title => "TicketFlow — Вход в систему";

    protected override IReadOnlyList<string> MenuItems() => new[]
    {
        "Войти",
        "Зарегистрироваться (как клиент)"
    };

    protected override void HandleChoice(int choice)
    {
        switch (choice)
        {
            case 1: DoLogin(); break;
            case 2: DoRegister(); break;
        }
    }

    private void DoLogin()
    {
        ConsoleHelper.WriteSubHeader("Вход");
        var login = InputValidator.ReadNonEmpty("Логин: ");
        var password = InputValidator.ReadPassword("Пароль: ");
        var user = App.Auth.Login(login, password);
        if (user == null)
        {
            ConsoleHelper.WriteError("Неверный логин или пароль.");
            ConsoleHelper.Pause();
            return;
        }
        App.CurrentUser = user;
        ConsoleHelper.WriteSuccess($"Здравствуйте, {user.FullName}!");
        ConsoleHelper.Pause();
    }

    private void DoRegister()
    {
        ConsoleHelper.WriteSubHeader("Регистрация клиента");
        var login = InputValidator.ReadNonEmpty("Логин: ");
        var password = InputValidator.ReadPassword("Пароль: ");
        var fullName = InputValidator.ReadNonEmpty("ФИО: ");
        var email = InputValidator.ReadEmail("Email: ");
        try
        {
            var user = App.Auth.Register(login, password, fullName, email, UserRole.Customer);
            App.CurrentUser = user;
            ConsoleHelper.WriteSuccess($"Учётная запись создана. Здравствуйте, {user.FullName}!");
        }
        catch (Exception ex)
        {
            ConsoleHelper.WriteError(ex.Message);
        }
        ConsoleHelper.Pause();
    }
}
