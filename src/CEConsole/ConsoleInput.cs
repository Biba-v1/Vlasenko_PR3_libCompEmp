using System;

namespace CEConsole
{
    public static class ConsoleInput
    {
        public static string? ReadString(string prompt)
        {
            if (!string.IsNullOrEmpty(prompt))
            {
                Console.Write(prompt);
            }
            return Console.ReadLine();
        }

        public static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            int result;

            while (true)
            {
                string? input = Console.ReadLine();

                if (input == null)
                {
                    return 0;
                }

                if (int.TryParse(input, out result))
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Введите корректное целое число.");
                Console.ResetColor();
                Console.Write(prompt);
            }

            return result;
        }

        public static bool Confirm(string prompt)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim().ToLower();

            return input == "д" || input == "да" || input == "y" || input == "yes";
        }
    }
}
