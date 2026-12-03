namespace TicketFlow.App.UI.Screens;

public abstract class MenuScreen
{
    protected AppContext App { get; }

    protected MenuScreen(AppContext app)
    {
        App = app;
    }

    public abstract string Title { get; }

    public virtual void Render()
    {
        Console.Clear();
        ConsoleHelper.WriteHeader(Title);
        if (App.CurrentUser != null)
        {
            ConsoleHelper.WriteInfo($"Пользователь: {App.CurrentUser.FullName} [{App.CurrentUser.Role}]");
        }
        Console.WriteLine();
        var items = MenuItems();
        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {items[i]}");
        }
        Console.WriteLine($"  0. Выход / назад");
        Console.WriteLine();
        var choice = InputValidator.ReadInt("Выберите пункт: ", 0, items.Count);
        if (choice == 0)
        {
            OnExit();
            return;
        }
        try
        {
            HandleChoice(choice);
        }
        catch (Exception ex)
        {
            ConsoleHelper.WriteError(ex.Message);
            ConsoleHelper.Pause();
        }
    }

    protected abstract IReadOnlyList<string> MenuItems();
    protected abstract void HandleChoice(int choice);
    protected virtual void OnExit() { }
}
