using System;

namespace TaskProjectTracker.Tests
{
    /// <summary>
    /// Test runner for executing all unit tests
    /// In production, use proper testing frameworks like xUnit, NUnit, or MSTest
    /// </summary>
    public static class TestRunner
    {
        public static void RunAllTests()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              TASK TRACKER - UNIT TEST SUITE                   ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();

            try
            {
                // Run Task tests
                Console.WriteLine("═══════════════════════════════════════");
                TaskTests.RunAllTests();
                Console.WriteLine();

                // Run Repository tests
                Console.WriteLine("═══════════════════════════════════════");
                RepositoryTests.RunAllTests();
                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║              ALL TESTS COMPLETED SUCCESSFULLY!                ║");
                Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nTest suite failed with error: {ex.Message}");
                Console.ResetColor();
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
