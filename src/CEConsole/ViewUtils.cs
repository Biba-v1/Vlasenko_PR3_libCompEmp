using System;

namespace CEConsole
{
    public static class ViewUtils
    {
        public static void ClearScreen()
        {
            Console.Clear();
        }

        public static void PrintHeader(string title)
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════");
            Console.WriteLine($"{title}");
            Console.WriteLine("═══════════════════════════════════════");
        }

        public static void PrintSeparator()
        {
            Console.WriteLine("───────────────────────────────────────");
        }

        public static void PrintMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка: {message}");
            Console.ResetColor();
        }
    }
}