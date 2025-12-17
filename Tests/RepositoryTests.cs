using System;
using System.Linq;
using TaskProjectTracker.Models;
using TaskProjectTracker.Enums;
using TaskProjectTracker.Repositories;
using TaskProjectTracker.Exceptions;

namespace TaskProjectTracker.Tests
{
    /// <summary>
    /// Unit tests for TaskRepository class
    /// Tests CRUD operations and search functionality
    /// </summary>
    public class RepositoryTests
    {
        public static void RunAllTests()
        {
            Console.WriteLine("Running Repository Tests...\n");
            
            TestAddTask();
            TestGetTask();
            TestUpdateTask();
            TestDeleteTask();
            TestSearchByPriority();
            TestSortByPriority();
            
            Console.WriteLine("\nAll repository tests completed!");
        }

        private static void TestAddTask()
        {
            Console.Write("Test: Add Task... ");
            
            try
            {
                var repo = new TaskRepository();
                int initialCount = repo.Count();

                var task = new TaskItem(
                    "Test Task",
                    "Description",
                    DateTime.Now.AddDays(7),
                    TaskPriority.High,
                    "John Doe"
                );

                repo.Add(task);
                
                Assert(repo.Count() == initialCount + 1, "Count should increase by 1");
                Assert(repo.GetById(task.TaskId) != null, "Task should be retrievable");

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

        private static void TestGetTask()
        {
            Console.Write("Test: Get Task... ");
            
            try
            {
                var repo = new TaskRepository();
                
                var task = new TaskItem(
                    "Retrievable Task",
                    "Description",
                    DateTime.Now.AddDays(5),
                    TaskPriority.Medium,
                    "Jane Doe"
                );

                repo.Add(task);
                
                var retrieved = repo.GetById(task.TaskId);
                
                Assert(retrieved != null, "Task should be retrieved");
                Assert(retrieved.Name == "Retrievable Task", "Retrieved task should have correct name");
                Assert(retrieved.Priority == TaskPriority.Medium, "Retrieved task should have correct priority");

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

        private static void TestUpdateTask()
        {
            Console.Write("Test: Update Task... ");
            
            try
            {
                var repo = new TaskRepository();
                
                var task = new TaskItem(
                    "Original Name",
                    "Description",
                    DateTime.Now.AddDays(5),
                    TaskPriority.Low,
                    "John Doe"
                );

                repo.Add(task);
                
                task.Name = "Updated Name";
                task.Priority = TaskPriority.Critical;
                repo.Update(task);
                
                var updated = repo.GetById(task.TaskId);
                
                Assert(updated != null, "Updated task should exist");
                Assert(updated.Name == "Updated Name", "Name should be updated");
                Assert(updated.Priority == TaskPriority.Critical, "Priority should be updated");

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

        private static void TestDeleteTask()
        {
            Console.Write("Test: Delete Task... ");
            
            try
            {
                var repo = new TaskRepository();
                
                var task = new TaskItem(
                    "To Delete",
                    "Description",
                    DateTime.Now.AddDays(3),
                    TaskPriority.Low,
                    "John Doe"
                );

                repo.Add(task);
                int countBefore = repo.Count();
                
                bool deleted = repo.Delete(task.TaskId);
                
                Assert(deleted, "Delete should return true");
                Assert(repo.Count() == countBefore - 1, "Count should decrease by 1");
                Assert(repo.GetById(task.TaskId) == null, "Deleted task should not be retrievable");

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

        private static void TestSearchByPriority()
        {
            Console.Write("Test: Search by Priority... ");
            
            try
            {
                var repo = new TaskRepository();
                
                // Add tasks with different priorities
                repo.Add(new TaskItem("High 1", "Desc", DateTime.Now.AddDays(1), TaskPriority.High, "John"));
                repo.Add(new TaskItem("High 2", "Desc", DateTime.Now.AddDays(2), TaskPriority.High, "Jane"));
                repo.Add(new TaskItem("Low 1", "Desc", DateTime.Now.AddDays(3), TaskPriority.Low, "Bob"));
                
                var highPriorityTasks = repo.SearchByPriority(TaskPriority.High);
                
                Assert(highPriorityTasks.Count >= 2, "Should find at least 2 high priority tasks");
                Assert(highPriorityTasks.All(t => t.Priority == TaskPriority.High), "All results should be high priority");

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

        private static void TestSortByPriority()
        {
            Console.Write("Test: Sort by Priority... ");
            
            try
            {
                var repo = new TaskRepository();
                
                // Add tasks with different priorities
                repo.Add(new TaskItem("Low Task", "Desc", DateTime.Now.AddDays(1), TaskPriority.Low, "John"));
                repo.Add(new TaskItem("Critical Task", "Desc", DateTime.Now.AddDays(2), TaskPriority.Critical, "Jane"));
                repo.Add(new TaskItem("Medium Task", "Desc", DateTime.Now.AddDays(3), TaskPriority.Medium, "Bob"));
                repo.Add(new TaskItem("High Task", "Desc", DateTime.Now.AddDays(4), TaskPriority.High, "Alice"));
                
                var sorted = repo.SortByPriority(descending: true);
                
                Assert(sorted.Count >= 4, "Should have at least 4 tasks");
                
                // Verify descending order (Critical -> High -> Medium -> Low)
                bool isDescending = true;
                for (int i = 0; i < sorted.Count - 1; i++)
                {
                    if (sorted[i].Priority < sorted[i + 1].Priority)
                    {
                        isDescending = false;
                        break;
                    }
                }
                
                Assert(isDescending, "Tasks should be sorted in descending priority order");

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
