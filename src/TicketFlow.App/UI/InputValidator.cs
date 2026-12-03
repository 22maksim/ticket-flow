namespace TicketFlow.App.UI;

public static class InputValidator
{
    public static int ReadInt(string prompt, int? min = null, int? max = null)
    {
        while (true)
        {
            ConsoleHelper.Write(prompt, ConsoleColor.White);
            var input = Console.ReadLine();
            if (int.TryParse(input, out var value))
            {
                if (min.HasValue && value < min.Value)
                {
                    ConsoleHelper.WriteError($"Значение должно быть не меньше {min.Value}.");
                    continue;
                }
                if (max.HasValue && value > max.Value)
                {
                    ConsoleHelper.WriteError($"Значение должно быть не больше {max.Value}.");
                    continue;
                }
                return value;
            }
            ConsoleHelper.WriteError("Введите целое число.");
        }
    }

    public static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            ConsoleHelper.Write(prompt, ConsoleColor.White);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
            ConsoleHelper.WriteError("Поле не может быть пустым.");
        }
    }

    public static string ReadEmail(string prompt)
    {
        while (true)
        {
            var value = ReadNonEmpty(prompt);
            if (value.Contains('@') && value.Contains('.') && value.Length >= 5) return value;
            ConsoleHelper.WriteError("Некорректный email.");
        }
    }

    public static string ReadPassword(string prompt)
    {
        ConsoleHelper.Write(prompt, ConsoleColor.White);
        var pwd = string.Empty;
        ConsoleKeyInfo key;
        while ((key = Console.ReadKey(intercept: true)).Key != ConsoleKey.Enter)
        {
            if (key.Key == ConsoleKey.Backspace)
            {
                if (pwd.Length > 0)
                {
                    pwd = pwd[..^1];
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                pwd += key.KeyChar;
                Console.Write('*');
            }
        }
        Console.WriteLine();
        return pwd;
    }

    public static TEnum ReadEnum<TEnum>(string title) where TEnum : struct, Enum
    {
        var values = Enum.GetValues<TEnum>();
        ConsoleHelper.WriteSubHeader(title);
        for (int i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {values[i]}");
        }
        var choice = ReadInt("Выбор: ", 1, values.Length);
        return values[choice - 1];
    }

    public static bool Confirm(string prompt)
    {
        ConsoleHelper.Write($"{prompt} (y/n): ", ConsoleColor.Yellow);
        var input = Console.ReadLine()?.Trim().ToLowerInvariant();
        return input == "y" || input == "yes" || input == "д" || input == "да";
    }
}
