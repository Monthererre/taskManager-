using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using TaskProjectTracker.Models;
using TaskProjectTracker.Enums;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Services
{
    /// <summary>
    /// Service for generating reports
    /// Demonstrates report generation and file export
    /// </summary>
    public class ReportService
    {
        private readonly TaskService _taskService;
        private readonly Logger _logger;

        public ReportService(TaskService taskService)
        {
            _taskService = taskService ?? throw new ArgumentNullException(nameof(taskService));
            _logger = Logger.GetInstance();
        }

        /// <summary>
        /// Generates a comprehensive task report
        /// </summary>
        public string GenerateTaskReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("       TASK TRACKING REPORT");
            sb.AppendLine($"       Generated: {DateTime.Now:yyyy-MM-dd HH:mm}");
            sb.AppendLine("========================================");
            sb.AppendLine();

            // Statistics
            var stats = _taskService.GetStatistics();
            sb.AppendLine(stats.ToString());
            sb.AppendLine();

            // Overdue Tasks
            var overdueTasks = _taskService.GetOverdueTasks();
            sb.AppendLine("=== OVERDUE TASKS ===");
            if (overdueTasks.Any())
            {
                foreach (var task in overdueTasks.OrderByDescending(t => t.Priority))
                {
                    sb.AppendLine($"  • [{task.Priority}] {task.Name}");
                    sb.AppendLine($"    Due: {task.DueDate:yyyy-MM-dd} | Assignee: {task.AssignedTo}");
                }
            }
            else
            {
                sb.AppendLine("  No overdue tasks!");
            }
            sb.AppendLine();

            // Upcoming Tasks
            var upcomingTasks = _taskService.GetUpcomingTasks(7);
            sb.AppendLine("=== UPCOMING TASKS (Next 7 Days) ===");
            if (upcomingTasks.Any())
            {
                foreach (var task in upcomingTasks.OrderBy(t => t.DueDate))
                {
                    sb.AppendLine($"  • [{task.Priority}] {task.Name}");
                    sb.AppendLine($"    Due: {task.DueDate:yyyy-MM-dd} | Assignee: {task.AssignedTo}");
                }
            }
            else
            {
                sb.AppendLine("  No upcoming tasks in the next 7 days.");
            }
            sb.AppendLine();

            // Critical Tasks
            var criticalTasks = _taskService.SearchTasks(priority: TaskPriority.Critical);
            sb.AppendLine("=== CRITICAL PRIORITY TASKS ===");
            if (criticalTasks.Any())
            {
                foreach (var task in criticalTasks)
                {
                    sb.AppendLine($"  • {task.Name} [{task.Status}]");
                    sb.AppendLine($"    Due: {task.DueDate:yyyy-MM-dd} | Assignee: {task.AssignedTo}");
                }
            }
            else
            {
                sb.AppendLine("  No critical tasks.");
            }
            sb.AppendLine();

            sb.AppendLine("========================================");
            
            return sb.ToString();
        }

        /// <summary>
        /// Generates a report by priority
        /// </summary>
        public string GeneratePriorityReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== TASKS BY PRIORITY ===");
            sb.AppendLine();

            foreach (TaskPriority priority in Enum.GetValues(typeof(TaskPriority)))
            {
                var tasks = _taskService.SearchTasks(priority: priority);
                sb.AppendLine($"--- {priority} Priority ({tasks.Count} tasks) ---");
                
                if (tasks.Any())
                {
                    foreach (var task in tasks.OrderBy(t => t.DueDate))
                    {
                        sb.AppendLine($"  • {task.Name} [{task.Status}]");
                        sb.AppendLine($"    Due: {task.DueDate:yyyy-MM-dd} | Assignee: {task.AssignedTo}");
                    }
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        /// <summary>
        /// Generates a report by status
        /// </summary>
        public string GenerateStatusReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine("=== TASKS BY STATUS ===");
            sb.AppendLine();

            foreach (TaskStatus status in Enum.GetValues(typeof(TaskStatus)))
            {
                var tasks = _taskService.SearchTasks(status: status);
                sb.AppendLine($"--- {status} ({tasks.Count} tasks) ---");
                
                if (tasks.Any())
                {
                    foreach (var task in tasks.OrderByDescending(t => t.Priority))
                    {
                        sb.AppendLine($"  • [{task.Priority}] {task.Name}");
                        sb.AppendLine($"    Due: {task.DueDate:yyyy-MM-dd} | Assignee: {task.AssignedTo}");
                    }
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        /// <summary>
        /// Exports report to a text file
        /// </summary>
        public void ExportReportToFile(string reportContent, string fileName = "")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileName))
                {
                    fileName = $"TaskReport_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                }

                string filePath = FileManager.GetDataFilePath(fileName);
                File.WriteAllText(filePath, reportContent);
                
                _logger.LogInfo($"Report exported to: {fileName}");
                Console.WriteLine($"\nReport exported successfully to: {filePath}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to export report: {fileName}", ex);
                throw;
            }
        }

        /// <summary>
        /// Generates and exports a full report
        /// </summary>
        public void GenerateAndExportFullReport()
        {
            var sb = new StringBuilder();
            
            sb.AppendLine(GenerateTaskReport());
            sb.AppendLine();
            sb.AppendLine(GeneratePriorityReport());
            sb.AppendLine();
            sb.AppendLine(GenerateStatusReport());

            ExportReportToFile(sb.ToString());
        }
    }
}
