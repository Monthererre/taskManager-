using System;
using TaskProjectTracker.Models;
using TaskProjectTracker.Enums;

namespace TaskProjectTracker.Tests
{
    /// <summary>
    /// Unit tests for TaskItem class
    /// Demonstrates testing best practices
    /// 
    /// Note: This is a simple test class. For production, use xUnit, NUnit, or MSTest framework
    /// </summary>
    public class TaskTests
    {
        public static void RunAllTests()
        {
            Console.WriteLine("Running Task Tests...\n");
            
            TestTaskCreation();
            TestTaskValidation();
            TestTaskStatusUpdate();
            TestOverdueDetection();
            TestDueSoonDetection();
            
            Console.WriteLine("\nAll tests completed!");
        }

        private static void TestTaskCreation()
        {
            Console.Write("Test: Task Creation... ");
            
            try
            {
                var task = new TaskItem(
                    "Test Task",
                    "Test Description",
                    DateTime.Now.AddDays(7),
                    TaskPriority.Medium,
                    "John Doe"
                );

                Assert(task.Name == "Test Task", "Task name should match");
                Assert(task.Description == "Test Description", "Description should match");
                Assert(task.Priority == TaskPriority.Medium, "Priority should be Medium");
                Assert(task.Status == TaskStatus.ToDo, "Initial status should be ToDo");
                Assert(task.AssignedTo == "John Doe", "Assignee should match");
                Assert(!string.IsNullOrEmpty(task.TaskId), "Task ID should be generated");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("PASSED");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"FAILED: {ex.Message}");
                Console.ResetColor();
            }
        }

        private static void TestTaskValidation()
        {
            Console.Write("Test: Task Validation... ");
            
            try
            {
                bool exceptionThrown = false;

                try
                {
                    // Should throw exception for empty name
                    var task = new TaskItem(
                        "",
                        "Description",
                        DateTime.Now,
                        TaskPriority.Low,
                        "John Doe"
                    );
                }
                catch (ArgumentException)
                {
                    exceptionThrown = true;
                }

                Assert(exceptionThrown, "Should throw exception for empty task name");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("PASSED");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"FAILED: {ex.Message}");
                Console.ResetColor();
            }
        }

        private static void TestTaskStatusUpdate()
        {
            Console.Write("Test: Task Status Update... ");
            
            try
            {
                var task = new TaskItem(
                    "Test Task",
                    "Description",
                    DateTime.Now.AddDays(7),
                    TaskPriority.High,
                    "John Doe"
                );

                // Update to InProgress
                task.UpdateStatus(TaskStatus.InProgress);
                Assert(task.Status == TaskStatus.InProgress, "Status should be InProgress");

                // Update to Done
                task.UpdateStatus(TaskStatus.Done);
                Assert(task.Status == TaskStatus.Done, "Status should be Done");

                // Try invalid transition (Done -> ToDo)
                bool exceptionThrown = false;
                try
                {
                    task.UpdateStatus(TaskStatus.ToDo);
                }
                catch (InvalidOperationException)
                {
                    exceptionThrown = true;
                }

                Assert(exceptionThrown, "Should not allow Done -> ToDo transition");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("PASSED");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"FAILED: {ex.Message}");
                Console.ResetColor();
            }
        }

        private static void TestOverdueDetection()
        {
            Console.Write("Test: Overdue Detection... ");
            
            try
            {
                // Create overdue task
                var overdueTask = new TaskItem(
                    "Overdue Task",
                    "Description",
                    DateTime.Now.AddDays(-2),
                    TaskPriority.High,
                    "John Doe"
                );

                Assert(overdueTask.IsOverdue(), "Task should be overdue");

                // Create future task
                var futureTask = new TaskItem(
                    "Future Task",
                    "Description",
                    DateTime.Now.AddDays(5),
                    TaskPriority.Low,
                    "Jane Doe"
                );

                Assert(!futureTask.IsOverdue(), "Future task should not be overdue");

                // Completed task should not be overdue
                overdueTask.UpdateStatus(TaskStatus.Done);
                Assert(!overdueTask.IsOverdue(), "Completed task should not be overdue");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("PASSED");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"FAILED: {ex.Message}");
                Console.ResetColor();
            }
        }

        private static void TestDueSoonDetection()
        {
            Console.Write("Test: Due Soon Detection... ");
            
            try
            {
                // Create task due in 2 days
                var dueSoonTask = new TaskItem(
                    "Due Soon Task",
                    "Description",
                    DateTime.Now.AddDays(2),
                    TaskPriority.Medium,
                    "John Doe"
                );

                Assert(dueSoonTask.IsDueSoon(3), "Task should be due soon (within 3 days)");
                Assert(!dueSoonTask.IsDueSoon(1), "Task should not be due soon (within 1 day)");

                // Create task due in 10 days
                var futureTask = new TaskItem(
                    "Future Task",
                    "Description",
                    DateTime.Now.AddDays(10),
                    TaskPriority.Low,
                    "Jane Doe"
                );

                Assert(!futureTask.IsDueSoon(7), "Task should not be due soon (within 7 days)");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("PASSED");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"FAILED: {ex.Message}");
                Console.ResetColor();
            }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new Exception($"Assertion failed: {message}");
            }
        }
    }
}
