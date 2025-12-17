using System;
using System.Collections.Generic;
using TaskProjectTracker.Models;
using TaskProjectTracker.Enums;

namespace TaskProjectTracker.Factories
{
    /// <summary>
    /// Factory class for creating TaskItem objects
    /// Demonstrates Factory Design Pattern
    /// Encapsulates object creation logic
    /// </summary>
    public static class TaskFactory
    {
        /// <summary>
        /// Creates a task with default values
        /// </summary>
        public static TaskItem CreateDefaultTask()
        {
            return new TaskItem(
                name: "New Task",
                description: "Task description",
                dueDate: DateTime.Now.AddDays(7),
                priority: TaskPriority.Medium,
                assignedTo: "Unassigned"
            );
        }

        /// <summary>
        /// Creates a high priority task with short deadline
        /// </summary>
        public static TaskItem CreateUrgentTask(string name, string description, string assignedTo)
        {
            return new TaskItem(
                name: name,
                description: description,
                dueDate: DateTime.Now.AddDays(1),
                priority: TaskPriority.Critical,
                assignedTo: assignedTo
            );
        }

        /// <summary>
        /// Creates a low priority task with long deadline
        /// </summary>
        public static TaskItem CreateLongTermTask(string name, string description, string assignedTo)
        {
            return new TaskItem(
                name: name,
                description: description,
                dueDate: DateTime.Now.AddDays(30),
                priority: TaskPriority.Low,
                assignedTo: assignedTo
            );
        }

        /// <summary>
        /// Creates a task from user input with validation
        /// </summary>
        public static TaskItem CreateFromInput(string name, string description, DateTime dueDate,
                                               TaskPriority priority, string assignedTo, string? projectId = null)
        {
            // Additional validation can be added here
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Task name is required");

            if (string.IsNullOrWhiteSpace(assignedTo))
                throw new ArgumentException("Assignee is required");

            if (dueDate < DateTime.Now.Date)
                throw new ArgumentException("Due date cannot be in the past");

            return new TaskItem(name, description, dueDate, priority, assignedTo, projectId);
        }

        /// <summary>
        /// Creates multiple sample tasks for testing/demo purposes
        /// </summary>
        public static List<TaskItem> CreateSampleTasks()
        {
            var tasks = new List<TaskItem>
            {
                new TaskItem(
                    "Implement user authentication",
                    "Add login and registration functionality",
                    DateTime.Now.AddDays(5),
                    TaskPriority.High,
                    "John Doe"
                ),
                new TaskItem(
                    "Design database schema",
                    "Create ERD and table definitions",
                    DateTime.Now.AddDays(3),
                    TaskPriority.Critical,
                    "Jane Smith"
                ),
                new TaskItem(
                    "Write unit tests",
                    "Create unit tests for core modules",
                    DateTime.Now.AddDays(10),
                    TaskPriority.Medium,
                    "Bob Johnson"
                ),
                new TaskItem(
                    "Update documentation",
                    "Update API documentation and README",
                    DateTime.Now.AddDays(15),
                    TaskPriority.Low,
                    "Alice Williams"
                ),
                new TaskItem(
                    "Fix critical bug in payment module",
                    "Users unable to complete checkout",
                    DateTime.Now.AddDays(-2), // Overdue
                    TaskPriority.Critical,
                    "John Doe"
                )
            };

            return tasks;
        }

        /// <summary>
        /// Creates a task clone with modified properties
        /// </summary>
        public static TaskItem CloneTask(TaskItem original, string? newName = null, 
                                        DateTime? newDueDate = null, string? newAssignee = null)
        {
            return new TaskItem(
                name: newName ?? original.Name,
                description: original.Description,
                dueDate: newDueDate ?? original.DueDate,
                priority: original.Priority,
                assignedTo: newAssignee ?? original.AssignedTo,
                projectId: original.ProjectId
            );
        }
    }
}
