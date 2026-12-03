using TicketFlow.App.Domain.Enums;
using TicketFlow.App.Storage;
using TicketFlow.App.UI;
using TicketFlow.App.UI.Screens;
using AppContext = TicketFlow.App.UI.Screens.AppContext;

namespace TicketFlow.App;

public static class Program
{
    public static int Main(string[] args)
    {
        try
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
        }
        catch
        {
            /* окружение может не поддерживать смену кодировки */
        }

        var dataDir = ResolveDataDirectory(args);
        var data = new DataContext(dataDir);
        var app = new AppContext(data);

        Seeder.SeedIfEmpty(app);

        ConsoleHelper.WriteHeader("TicketFlow — Учёт заявок в техподдержку");
        ConsoleHelper.WriteInfo($"Данные хранятся в: {data.DataDirectory}");
        if (Seeder.LastSeedReport.Count > 0)
        {
            ConsoleHelper.WriteSubHeader("Стартовые данные");
            foreach (var line in Seeder.LastSeedReport)
            {
                ConsoleHelper.WriteInfo($"  {line}");
            }
        }
        Console.WriteLine();
        ConsoleHelper.WriteInfo("Подсказка для первого входа: admin / admin123, agent1 / agent123, customer1 / customer123");
        ConsoleHelper.Pause();

        var router = new MenuRouter(app);
        router.Run();

        ConsoleHelper.WriteSuccess("До свидания!");
        return 0;
    }

    private static string ResolveDataDirectory(string[] args)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == "--data") return args[i + 1];
        }
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var search = baseDir;
        for (int depth = 0; depth < 6; depth++)
        {
            var candidate = Path.Combine(search, "data");
            var sln = Path.Combine(search, "TicketFlow.slnx");
            var slnLegacy = Path.Combine(search, "TicketFlow.sln");
            if (File.Exists(sln) || File.Exists(slnLegacy))
            {
                if (!Directory.Exists(candidate)) Directory.CreateDirectory(candidate);
                return candidate;
            }
            var parent = Directory.GetParent(search)?.FullName;
            if (string.IsNullOrEmpty(parent)) break;
            search = parent;
        }
        return Path.Combine(baseDir, "data");
    }
}

internal static class Seeder
{
    public static List<string> LastSeedReport { get; } = new();

    public static void SeedIfEmpty(AppContext app)
    {
        LastSeedReport.Clear();
        if (app.Data.Users.GetAll().Count > 0) return;

        var admin = app.Auth.Register("admin", "admin123", "Администратор Системы", "admin@ticketflow.local", UserRole.Admin);
        var agent = app.Auth.Register("agent1", "agent123", "Иван Поддержкин", "agent1@ticketflow.local", UserRole.Agent);
        var agent2 = app.Auth.Register("agent2", "agent123", "Мария Решалкина", "agent2@ticketflow.local", UserRole.Agent);
        var customer = app.Auth.Register("customer1", "customer123", "Пётр Заявкин", "petr@example.com", UserRole.Customer);
        var customer2 = app.Auth.Register("customer2", "customer123", "Анна Клиенткина", "anna@example.com", UserRole.Customer);

        var t1 = app.Tickets.Create("Не работает принтер на 3 этаже", "Принтер HP LaserJet выдаёт ошибку 'Paper jam', хотя бумаги нет.", TicketCategory.Hardware, Priority.Medium, customer.Id);
        var t2 = app.Tickets.Create("Забыл пароль от корпоративной почты", "Не могу войти в Outlook уже второй день.", TicketCategory.Account, Priority.High, customer.Id);
        var t3 = app.Tickets.Create("Очень медленно работает 1С", "1С грузится более 5 минут, операции выполняются с задержкой.", TicketCategory.Software, Priority.High, customer2.Id);

        app.Tickets.AssignTo(t2.Id, agent.Id);
        app.Comments.Add(t2.Id, agent.Id, "Сбросил пароль, временный отправлен на личный email.");

        LastSeedReport.Add("Создано пользователей: 5 (1 admin, 2 agent, 2 customer)");
        LastSeedReport.Add("Создано демо-заявок: 3");
        LastSeedReport.Add("Логины: admin/admin123, agent1/agent123, agent2/agent123, customer1/customer123, customer2/customer123");
    }
}
