using System;
using TaskProjectTracker.Repositories;
using TaskProjectTracker.Services;
using TaskProjectTracker.UI;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker
{
    /// <summary>
    /// Main entry point for the Task & Project Tracker application
    /// Demonstrates dependency injection and application architecture
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Display welcome screen
                DisplayWelcomeScreen();

                // Ask if user wants to run tests first
                Console.Write("Would you like to run unit tests first? (y/n): ");
                string runTests = Console.ReadLine()?.ToLower() ?? "n";
                
                if (runTests == "y" || runTests == "yes")
                {
                    Console.Clear();
                    Tests.TestRunner.RunAllTests();
                    Console.WriteLine("\nPress any key to continue to main application...");
                    Console.ReadKey();
                }

                // Initialize logger (Singleton pattern)
                var logger = Logger.GetInstance();
                logger.LogInfo("Application initializing...");

                // Clean old logs (keep last 30 days)
                logger.CleanOldLogs(30);

                // Initialize repositories (Repository pattern)
                var taskRepository = new TaskRepository();

                // Initialize services
                var taskService = new TaskService(taskRepository);
                var reportService = new ReportService(taskService);

                // Initialize and run menu system
                var menuSystem = new MenuSystem(taskService, reportService);
                menuSystem.Run();

                // Cleanup
                logger.LogInfo("Application shutting down normally");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n\nCRITICAL ERROR: {ex.Message}");
                Console.WriteLine($"Details: {ex.StackTrace}");
                Console.ResetColor();
                
                var logger = Logger.GetInstance();
                logger.LogError("Critical application error", ex);
                
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }

        private static void DisplayWelcomeScreen()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            
            Console.WriteLine(@"
╔═══════════════════════════════════════════════════════════════╗
║                                                               ║
║          TASK & PROJECT TRACKER SYSTEM v1.0                   ║
║                                                               ║
║          Console-Based Task Management Solution               ║
║                                                               ║
╚═══════════════════════════════════════════════════════════════╝
");
            
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Gray;
            
            Console.WriteLine(@"
Features:
  • Create and manage tasks with priorities and deadlines
  • Track task status (To-Do, In Progress, Done)
  • Search and filter tasks by multiple criteria
  • Sort tasks by priority, due date, or status
  • Generate comprehensive reports
  • Persistent data storage with JSON
  • Comprehensive logging and error handling

Technical Highlights:
  ✓ Object-Oriented Programming (OOP)
  ✓ Design Patterns (Repository, Singleton, Factory)
  ✓ Custom Sorting Algorithms (QuickSort)
  ✓ Exception Handling
  ✓ File I/O and Data Persistence
  ✓ Logging and Auditing
");
            
            Console.ResetColor();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("Press any key to start...");
            Console.ResetColor();
            Console.ReadKey(true);
        }
    }
}
