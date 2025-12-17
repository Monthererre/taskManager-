using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TaskProjectTracker.Services;
using TaskProjectTracker.Models;
using TaskProjectTracker.Enums;
using TaskProjectTracker.Utilities;
using TaskProjectTracker.Exceptions;

namespace TaskProjectTracker.UI
{
    /// <summary>
    /// Main menu system for the console application
    /// Handles user interaction and navigation
    /// </summary>
    public class MenuSystem
    {
        private readonly TaskService _taskService;
        private readonly ReportService _reportService;
        private readonly Logger _logger;
        private bool _isRunning;

        public MenuSystem(TaskService taskService, ReportService reportService)
        {
            _taskService = taskService ?? throw new ArgumentNullException(nameof(taskService));
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
            _logger = Logger.GetInstance();
            _isRunning = true;
        }

        /// <summary>
        /// Starts the main menu loop
        /// </summary>
        public void Run()
        {
            _logger.LogInfo("Application started");
            
            while (_isRunning)
            {
                try
                {
                    ShowMainMenu();
                }
                catch (Exception ex)
                {
                    ConsoleHelper.DisplayError($"An unexpected error occurred: {ex.Message}");
                    _logger.LogError("Unexpected error in main menu", ex);
                    ConsoleHelper.WaitForKey();
                }
            }

            _logger.LogInfo("Application closed");
        }

        private void ShowMainMenu()
        {
            string[] options = {
                "Create New Task",
                "View All Tasks",
                "Search Tasks",
                "Update Task",
                "Delete Task",
                "View Statistics",
                "Generate Reports",
                "Load Sample Data",
                "Exit"
            };

            int choice = ConsoleHelper.DisplayMenu("TASK & PROJECT TRACKER - Main Menu", options);

            switch (choice)
            {
                case 1:
                    CreateTask();
                    break;
                case 2:
                    ViewAllTasks();
                    break;
                case 3:
                    SearchTasks();
                    break;
                case 4:
                    UpdateTask();
                    break;
                case 5:
                    DeleteTask();
                    break;
                case 6:
                    ViewStatistics();
                    break;
                case 7:
                    GenerateReports();
                    break;
                case 8:
                    LoadSampleData();
                    break;
                case 9:
                    Exit();
                    break;
            }
        }

        private void CreateTask()
        {
            ConsoleHelper.DisplayHeader("Create New Task");

            try
            {
                string name = ConsoleHelper.GetInput("Task Name");
                string description = ConsoleHelper.GetInput("Description", allowEmpty: true);
                DateTime dueDate = ConsoleHelper.GetDateInput("Due Date");
                
                Console.WriteLine("\nPriority Levels:");
                Console.WriteLine("  1. Low");
                Console.WriteLine("  2. Medium");
                Console.WriteLine("  3. High");
                Console.WriteLine("  4. Critical");
                int priorityChoice = ConsoleHelper.GetIntInput("Select Priority", 1, 4);
                TaskPriority priority = (TaskPriority)priorityChoice;

                string assignee = ConsoleHelper.GetInput("Assigned To");
                string? projectId = ConsoleHelper.GetInput("Project ID (optional, press Enter to skip)", allowEmpty: true);
                
                if (string.IsNullOrWhiteSpace(projectId))
                    projectId = null;

                var task = _taskService.CreateTask(name, description, dueDate, priority, assignee, projectId);
                
                ConsoleHelper.DisplaySuccess($"Task created successfully! ID: {task.TaskId}");
                Console.WriteLine(task.GetDetailedInfo());
            }
            catch (Exception ex)
            {
                ConsoleHelper.DisplayError(ex.Message);
                _logger.LogError("Error creating task", ex);
            }

            ConsoleHelper.WaitForKey();
        }

        private void ViewAllTasks()
        {
            ConsoleHelper.DisplayHeader("All Tasks");

            try
            {
                Console.WriteLine("\nSort by:");
                Console.WriteLine("  1. Priority (High to Low)");
                Console.WriteLine("  2. Due Date (Earliest first)");
                Console.WriteLine("  3. Status");
                Console.WriteLine("  4. Name");
                
                int sortChoice = ConsoleHelper.GetIntInput("Select sorting option", 1, 4);

                List<TaskItem> tasks = sortChoice switch
                {
                    1 => _taskService.GetTasksByPriority(descending: true),
                    2 => _taskService.GetTasksByDueDate(ascending: true),
                    3 => _taskService.GetAllTasks().OrderBy(t => t.Status).ToList(),
                    4 => _taskService.GetAllTasks().OrderBy(t => t.Name).ToList(),
                    _ => _taskService.GetAllTasks()
                };

                if (tasks.Count == 0)
                {
                    ConsoleHelper.DisplayWarning("No tasks found.");
                }
                else
                {
                    Console.WriteLine($"\nTotal Tasks: {tasks.Count}");
                    ConsoleHelper.DisplaySeparator();

                    foreach (var task in tasks)
                    {
                        DisplayTaskSummary(task);
                    }
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.DisplayError(ex.Message);
                _logger.LogError("Error viewing tasks", ex);
            }

            ConsoleHelper.WaitForKey();
        }

        private void SearchTasks()
        {
            ConsoleHelper.DisplayHeader("Search Tasks");

            try
            {
                Console.WriteLine("Search by:");
                Console.WriteLine("  1. Name/Description");
                Console.WriteLine("  2. Status");
                Console.WriteLine("  3. Priority");
                Console.WriteLine("  4. Assignee");
                Console.WriteLine("  5. Task ID");

                int searchType = ConsoleHelper.GetIntInput("Select search type", 1, 5);
                List<TaskItem> results = new List<TaskItem>();

                switch (searchType)
                {
                    case 1:
                        string searchTerm = ConsoleHelper.GetInput("Enter search term");
                        results = _taskService.SearchTasks(searchTerm: searchTerm);
                        break;

                    case 2:
                        Console.WriteLine("\nStatus:");
                        Console.WriteLine("  0. To-Do");
                        Console.WriteLine("  1. In Progress");
                        Console.WriteLine("  2. Done");
                        int statusChoice = ConsoleHelper.GetIntInput("Select status", 0, 2);
                        results = _taskService.SearchTasks(status: (TaskStatus)statusChoice);
                        break;

                    case 3:
                        Console.WriteLine("\nPriority:");
                        Console.WriteLine("  1. Low");
                        Console.WriteLine("  2. Medium");
                        Console.WriteLine("  3. High");
                        Console.WriteLine("  4. Critical");
                        int priorityChoice = ConsoleHelper.GetIntInput("Select priority", 1, 4);
                        results = _taskService.SearchTasks(priority: (TaskPriority)priorityChoice);
                        break;

                    case 4:
                        string assignee = ConsoleHelper.GetInput("Enter assignee name");
                        results = _taskService.SearchTasks(assignee: assignee);
                        break;

                    case 5:
                        string taskId = ConsoleHelper.GetInput("Enter task ID");
                        var task = _taskService.GetTask(taskId);
                        if (task != null)
                            results.Add(task);
                        break;
                }

                if (results.Count == 0)
                {
                    ConsoleHelper.DisplayWarning("No tasks found matching your criteria.");
                }
                else
                {
                    Console.WriteLine($"\nFound {results.Count} task(s):");
                    ConsoleHelper.DisplaySeparator();

                    foreach (var task in results)
                    {
                        DisplayTaskSummary(task);
                    }
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.DisplayError(ex.Message);
                _logger.LogError("Error searching tasks", ex);
            }

            ConsoleHelper.WaitForKey();
        }

        private void UpdateTask()
        {
            ConsoleHelper.DisplayHeader("Update Task");

            try
            {
                string taskId = ConsoleHelper.GetInput("Enter Task ID");
                var task = _taskService.GetTask(taskId);

                if (task == null)
                {
                    ConsoleHelper.DisplayError($"Task with ID '{taskId}' not found.");
                    ConsoleHelper.WaitForKey();
                    return;
                }

                Console.WriteLine("\nCurrent Task Details:");
                Console.WriteLine(task.GetDetailedInfo());

                Console.WriteLine("\nWhat would you like to update?");
                Console.WriteLine("  1. Task Name");
                Console.WriteLine("  2. Description");
                Console.WriteLine("  3. Due Date");
                Console.WriteLine("  4. Priority");
                Console.WriteLine("  5. Status");
                Console.WriteLine("  6. Assignee");
                Console.WriteLine("  7. Cancel");

                int choice = ConsoleHelper.GetIntInput("Select option", 1, 7);

                switch (choice)
                {
                    case 1:
                        string newName = ConsoleHelper.GetInput("New Task Name");
                        _taskService.UpdateTask(taskId, name: newName);
                        break;

                    case 2:
                        string newDesc = ConsoleHelper.GetInput("New Description", allowEmpty: true);
                        _taskService.UpdateTask(taskId, description: newDesc);
                        break;

                    case 3:
                        DateTime newDueDate = ConsoleHelper.GetDateInput("New Due Date");
                        _taskService.UpdateTask(taskId, dueDate: newDueDate);
                        break;

                    case 4:
                        Console.WriteLine("\nPriority:");
                        Console.WriteLine("  1. Low");
                        Console.WriteLine("  2. Medium");
                        Console.WriteLine("  3. High");
                        Console.WriteLine("  4. Critical");
                        int priorityChoice = ConsoleHelper.GetIntInput("Select new priority", 1, 4);
                        _taskService.UpdateTaskPriority(taskId, (TaskPriority)priorityChoice);
                        break;

                    case 5:
                        Console.WriteLine("\nStatus:");
                        Console.WriteLine("  0. To-Do");
                        Console.WriteLine("  1. In Progress");
                        Console.WriteLine("  2. Done");
                        int statusChoice = ConsoleHelper.GetIntInput("Select new status", 0, 2);
                        _taskService.UpdateTaskStatus(taskId, (TaskStatus)statusChoice);
                        break;

                    case 6:
                        string newAssignee = ConsoleHelper.GetInput("New Assignee");
                        _taskService.UpdateTask(taskId, assignedTo: newAssignee);
                        break;

                    case 7:
                        return;
                }

                ConsoleHelper.DisplaySuccess("Task updated successfully!");
            }
            catch (TaskNotFoundException ex)
            {
                ConsoleHelper.DisplayError(ex.Message);
            }
            catch (Exception ex)
            {
                ConsoleHelper.DisplayError(ex.Message);
                _logger.LogError("Error updating task", ex);
            }

            ConsoleHelper.WaitForKey();
        }

        private void DeleteTask()
        {
            ConsoleHelper.DisplayHeader("Delete Task");

            try
            {
                string taskId = ConsoleHelper.GetInput("Enter Task ID to delete");
                var task = _taskService.GetTask(taskId);

                if (task == null)
                {
                    ConsoleHelper.DisplayError($"Task with ID '{taskId}' not found.");
                    ConsoleHelper.WaitForKey();
                    return;
                }

                Console.WriteLine("\nTask to be deleted:");
                Console.WriteLine(task.GetDetailedInfo());

                if (ConsoleHelper.GetConfirmation("Are you sure you want to delete this task?"))
                {
                    bool deleted = _taskService.DeleteTask(taskId);
                    if (deleted)
                    {
                        ConsoleHelper.DisplaySuccess("Task deleted successfully!");
                    }
                    else
                    {
                        ConsoleHelper.DisplayError("Failed to delete task.");
                    }
                }
                else
                {
                    ConsoleHelper.DisplayInfo("Deletion cancelled.");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.DisplayError(ex.Message);
                _logger.LogError("Error deleting task", ex);
            }

            ConsoleHelper.WaitForKey();
        }

        private void ViewStatistics()
        {
            ConsoleHelper.DisplayHeader("Task Statistics");

            try
            {
                var stats = _taskService.GetStatistics();
                Console.WriteLine(stats.ToString());

                Console.WriteLine("\n=== Quick Views ===");
                Console.WriteLine("  1. View Overdue Tasks");
                Console.WriteLine("  2. View Upcoming Tasks (Next 7 days)");
                Console.WriteLine("  3. View Critical Tasks");
                Console.WriteLine("  4. Back to Main Menu");

                int choice = ConsoleHelper.GetIntInput("Select option", 1, 4);

                switch (choice)
                {
                    case 1:
                        var overdue = _taskService.GetOverdueTasks();
                        DisplayTaskList("Overdue Tasks", overdue);
                        break;

                    case 2:
                        var upcoming = _taskService.GetUpcomingTasks(7);
                        DisplayTaskList("Upcoming Tasks (Next 7 Days)", upcoming);
                        break;

                    case 3:
                        var critical = _taskService.SearchTasks(priority: TaskPriority.Critical);
                        DisplayTaskList("Critical Tasks", critical);
                        break;

                    case 4:
                        return;
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.DisplayError(ex.Message);
                _logger.LogError("Error viewing statistics", ex);
            }

            ConsoleHelper.WaitForKey();
        }

        private void GenerateReports()
        {
            ConsoleHelper.DisplayHeader("Generate Reports");

            try
            {
                Console.WriteLine("Select report type:");
                Console.WriteLine("  1. Full Task Report");
                Console.WriteLine("  2. Priority Report");
                Console.WriteLine("  3. Status Report");
                Console.WriteLine("  4. Export All Reports to File");
                Console.WriteLine("  5. Back to Main Menu");

                int choice = ConsoleHelper.GetIntInput("Select option", 1, 5);

                string report = string.Empty;

                switch (choice)
                {
                    case 1:
                        report = _reportService.GenerateTaskReport();
                        Console.WriteLine(report);
                        if (ConsoleHelper.GetConfirmation("Export this report to file?"))
                        {
                            _reportService.ExportReportToFile(report);
                        }
                        break;

                    case 2:
                        report = _reportService.GeneratePriorityReport();
                        Console.WriteLine(report);
                        if (ConsoleHelper.GetConfirmation("Export this report to file?"))
                        {
                            _reportService.ExportReportToFile(report);
                        }
                        break;

                    case 3:
                        report = _reportService.GenerateStatusReport();
                        Console.WriteLine(report);
                        if (ConsoleHelper.GetConfirmation("Export this report to file?"))
                        {
                            _reportService.ExportReportToFile(report);
                        }
                        break;

                    case 4:
                        _reportService.GenerateAndExportFullReport();
                        ConsoleHelper.DisplaySuccess("All reports exported successfully!");
                        break;

                    case 5:
                        return;
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.DisplayError(ex.Message);
                _logger.LogError("Error generating reports", ex);
            }

            ConsoleHelper.WaitForKey();
        }

        private void LoadSampleData()
        {
            ConsoleHelper.DisplayHeader("Load Sample Data");

            try
            {
                if (ConsoleHelper.GetConfirmation("This will create 5 sample tasks. Continue?"))
                {
                    var sampleTasks = Factories.TaskFactory.CreateSampleTasks();
                    
                    foreach (var task in sampleTasks)
                    {
                        _taskService.CreateTask(
                            task.Name,
                            task.Description,
                            task.DueDate,
                            task.Priority,
                            task.AssignedTo,
                            task.ProjectId
                        );
                    }

                    ConsoleHelper.DisplaySuccess($"{sampleTasks.Count} sample tasks created successfully!");
                }
                else
                {
                    ConsoleHelper.DisplayInfo("Operation cancelled.");
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.DisplayError(ex.Message);
                _logger.LogError("Error loading sample data", ex);
            }

            ConsoleHelper.WaitForKey();
        }

        private void Exit()
        {
            ConsoleHelper.DisplayHeader("Exit Application");
            
            if (ConsoleHelper.GetConfirmation("Are you sure you want to exit?"))
            {
                _isRunning = false;
                ConsoleHelper.DisplayInfo("Thank you for using Task & Project Tracker!");
                ConsoleHelper.DisplayInfo("All data has been saved.");
                Thread.Sleep(1500);
            }
        }

        // Helper methods

        private void DisplayTaskSummary(TaskItem task)
        {
            string statusColor = task.Status switch
            {
                TaskStatus.Done => "✓",
                TaskStatus.InProgress => "▶",
                _ => "○"
            };

            string overdueMarker = task.IsOverdue() ? " [OVERDUE]" : "";
            string dueSoonMarker = task.IsDueSoon() ? " [DUE SOON]" : "";

            Console.ForegroundColor = task.Priority switch
            {
                TaskPriority.Critical => ConsoleColor.Red,
                TaskPriority.High => ConsoleColor.Yellow,
                _ => ConsoleColor.White
            };

            Console.WriteLine($"{statusColor} [{task.TaskId}] {task.Name}{overdueMarker}{dueSoonMarker}");
            Console.ResetColor();
            Console.WriteLine($"   Priority: {task.Priority} | Status: {task.Status} | Due: {task.DueDate:yyyy-MM-dd} | Assignee: {task.AssignedTo}");
            Console.WriteLine();
        }

        private void DisplayTaskList(string title, List<TaskItem> tasks)
        {
            Console.WriteLine($"\n{title}:");
            ConsoleHelper.DisplaySeparator();

            if (tasks.Count == 0)
            {
                ConsoleHelper.DisplayInfo("No tasks found.");
            }
            else
            {
                foreach (var task in tasks)
                {
                    DisplayTaskSummary(task);
                }
            }
        }
    }
}
