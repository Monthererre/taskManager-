using System;
using System.Collections.Generic;

namespace TaskProjectTracker.UI
{
    /// <summary>
    /// Helper class for console UI operations
    /// Provides reusable UI utilities
    /// </summary>
    public static class ConsoleHelper
    {
        /// <summary>
        /// Displays a header with formatting
        /// </summary>
        public static void DisplayHeader(string title)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║  {title.PadRight(59)}║");
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.ResetColor();
            Console.WriteLine();
        }

        /// <summary>
        /// Displays a section separator
        /// </summary>
        public static void DisplaySeparator()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("─────────────────────────────────────────────────────────────────");
            Console.ResetColor();
        }

        /// <summary>
        /// Displays a success message
        /// </summary>
        public static void DisplaySuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Displays an error message
        /// </summary>
        public static void DisplayError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✗ Error: {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Displays a warning message
        /// </summary>
        public static void DisplayWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"⚠ Warning: {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Displays an info message
        /// </summary>
        public static void DisplayInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"ℹ {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Prompts user for input with validation
        /// </summary>
        public static string GetInput(string prompt, bool allowEmpty = false)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string? input = Console.ReadLine();

                if (!allowEmpty && string.IsNullOrWhiteSpace(input))
                {
                    DisplayError("Input cannot be empty. Please try again.");
                    continue;
                }

                return input ?? string.Empty;
            }
        }

        /// <summary>
        /// Prompts user for integer input with validation
        /// </summary>
        public static int GetIntInput(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write($"{prompt}: ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int result))
                {
                    if (result >= min && result <= max)
                    {
                        return result;
                    }
                    else
                    {
                        DisplayError($"Please enter a number between {min} and {max}.");
                    }
                }
                else
                {
                    DisplayError("Invalid input. Please enter a valid number.");
                }
            }
        }

        /// <summary>
        /// Prompts user for date input with validation
        /// </summary>
        public static DateTime GetDateInput(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} (yyyy-mm-dd): ");
                string? input = Console.ReadLine();

                if (DateTime.TryParse(input, out DateTime result))
                {
                    return result;
                }
                else
                {
                    DisplayError("Invalid date format. Please use yyyy-mm-dd.");
                }
            }
        }

        /// <summary>
        /// Prompts user for yes/no confirmation
        /// </summary>
        public static bool GetConfirmation(string prompt)
        {
            while (true)
            {
                Console.Write($"{prompt} (y/n): ");
                string? input = Console.ReadLine()?.ToLower();

                if (input == "y" || input == "yes")
                    return true;
                if (input == "n" || input == "no")
                    return false;

                DisplayError("Please enter 'y' or 'n'.");
            }
        }

        /// <summary>
        /// Waits for user to press any key
        /// </summary>
        public static void WaitForKey(string message = "Press any key to continue...")
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(message);
            Console.ResetColor();
            Console.ReadKey(true);
        }

        /// <summary>
        /// Displays a menu and gets user choice
        /// </summary>
        public static int DisplayMenu(string title, string[] options)
        {
            DisplayHeader(title);

            for (int i = 0; i < options.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {options[i]}");
            }

            Console.WriteLine();
            return GetIntInput("Select an option", 1, options.Length);
        }

        /// <summary>
        /// Displays a list of items in a formatted table
        /// </summary>
        public static void DisplayTable<T>(List<T> items, Func<T, string> formatter)
        {
            if (items == null || items.Count == 0)
            {
                DisplayWarning("No items to display.");
                return;
            }

            Console.WriteLine($"\nTotal items: {items.Count}");
            DisplaySeparator();

            foreach (var item in items)
            {
                Console.WriteLine(formatter(item));
            }

            DisplaySeparator();
        }
    }
}
