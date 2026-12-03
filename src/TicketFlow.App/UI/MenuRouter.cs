using TicketFlow.App.Domain.Enums;
using TicketFlow.App.UI.Screens;
using AppContext = TicketFlow.App.UI.Screens.AppContext;

namespace TicketFlow.App.UI;

public class MenuRouter
{
    private readonly AppContext _app;

    public MenuRouter(AppContext app)
    {
        _app = app;
    }

    public void Run()
    {
        while (true)
        {
            if (_app.CurrentUser == null)
            {
                var login = new LoginScreen(_app);
                login.Render();
                if (_app.CurrentUser == null)
                {
                    if (!InputValidator.Confirm("Выйти из приложения?"))
                    {
                        continue;
                    }
                    return;
                }
            }
            else
            {
                MenuScreen menu = _app.CurrentUser.Role switch
                {
                    UserRole.Customer => new CustomerMenu(_app),
                    UserRole.Agent => new AgentMenu(_app),
                    UserRole.Admin => new AdminMenu(_app),
                    _ => throw new InvalidOperationException("Unknown role")
                };

                while (_app.CurrentUser != null)
                {
                    menu.Render();
                    var shouldExit = menu switch
                    {
                        CustomerMenu c => c.ShouldExit,
                        AgentMenu a => a.ShouldExit,
                        AdminMenu d => d.ShouldExit,
                        _ => true
                    };
                    if (shouldExit) break;
                }
            }
        }
    }
}
