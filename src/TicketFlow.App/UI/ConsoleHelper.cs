namespace TicketFlow.App.UI;

public static class ConsoleHelper
{
    public static void WriteHeader(string title)
    {
        Console.WriteLine();
        var line = new string('═', Math.Max(title.Length + 4, 40));
        WriteLine(line, ConsoleColor.Cyan);
        WriteLine($"  {title}", ConsoleColor.Cyan);
        WriteLine(line, ConsoleColor.Cyan);
    }

    public static void WriteSubHeader(string title)
    {
        Console.WriteLine();
        WriteLine($"── {title} ──", ConsoleColor.DarkCyan);
    }

    public static void WriteSuccess(string message) => WriteLine("[OK] " + message, ConsoleColor.Green);

    public static void WriteError(string message) => WriteLine("[!!] " + message, ConsoleColor.Red);

    public static void WriteWarn(string message) => WriteLine("[..] " + message, ConsoleColor.Yellow);

    public static void WriteInfo(string message) => WriteLine(message, ConsoleColor.Gray);

    public static void WriteLine(string text, ConsoleColor color)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = prev;
    }

    public static void Write(string text, ConsoleColor color)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ForegroundColor = prev;
    }

    public static void Pause()
    {
        Console.WriteLine();
        WriteInfo("Нажмите Enter для продолжения...");
        Console.ReadLine();
    }

    public static void WriteTable(string[] headers, IEnumerable<string[]> rows)
    {
        var rowList = rows.ToList();
        var widths = new int[headers.Length];
        for (int i = 0; i < headers.Length; i++) widths[i] = headers[i].Length;
        foreach (var row in rowList)
        {
            for (int i = 0; i < row.Length && i < widths.Length; i++)
            {
                if (row[i].Length > widths[i]) widths[i] = row[i].Length;
            }
        }

        WriteRow(headers, widths, ConsoleColor.Cyan);
        WriteSeparator(widths);
        foreach (var row in rowList)
        {
            WriteRow(row, widths, ConsoleColor.Gray);
        }
    }

    private static void WriteRow(string[] cells, int[] widths, ConsoleColor color)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.Write("│ ");
        for (int i = 0; i < widths.Length; i++)
        {
            var cell = i < cells.Length ? cells[i] : string.Empty;
            Console.Write(cell.PadRight(widths[i]));
            Console.Write(" │ ");
        }
        Console.WriteLine();
        Console.ForegroundColor = prev;
    }

    private static void WriteSeparator(int[] widths)
    {
        Console.Write("├");
        for (int i = 0; i < widths.Length; i++)
        {
            Console.Write(new string('─', widths[i] + 2));
            Console.Write(i == widths.Length - 1 ? "┤" : "┼");
        }
        Console.WriteLine();
    }

    public static ConsoleColor StatusColor(Domain.Enums.TicketStatus status) => status switch
    {
        Domain.Enums.TicketStatus.New => ConsoleColor.Yellow,
        Domain.Enums.TicketStatus.InProgress => ConsoleColor.Cyan,
        Domain.Enums.TicketStatus.OnHold => ConsoleColor.DarkYellow,
        Domain.Enums.TicketStatus.Resolved => ConsoleColor.Green,
        Domain.Enums.TicketStatus.Closed => ConsoleColor.DarkGray,
        _ => ConsoleColor.Gray
    };

    public static ConsoleColor PriorityColor(Domain.Enums.Priority p) => p switch
    {
        Domain.Enums.Priority.Low => ConsoleColor.DarkGray,
        Domain.Enums.Priority.Medium => ConsoleColor.White,
        Domain.Enums.Priority.High => ConsoleColor.Yellow,
        Domain.Enums.Priority.Critical => ConsoleColor.Red,
        _ => ConsoleColor.Gray
    };
}
