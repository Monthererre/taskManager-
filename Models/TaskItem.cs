using System;
using TaskProjectTracker.Enums;

namespace TaskProjectTracker.Models
{
    /// <summary>
    /// Represents a task in the project tracking system
    /// Demonstrates OOP principles: Encapsulation, with private fields and public properties
    /// </summary>
    public class TaskItem
    {
        // Private fields - Encapsulation
        private string _taskId;
        private string _name;
        private string _description;
        private DateTime _dueDate;
        private TaskPriority _priority;
        private TaskStatus _status;
        private string _assignedTo;
        private string? _projectId;
        private DateTime _createdDate;
        private DateTime _lastModified;

        // Public Properties with validation
        public string TaskId
        {
            get => _taskId;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Task ID cannot be empty");
                _taskId = value;
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Task name cannot be empty");
                if (value.Length > 100)
                    throw new ArgumentException("Task name cannot exceed 100 characters");
                _name = value;
                _lastModified = DateTime.Now;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                _description = value ?? string.Empty;
                _lastModified = DateTime.Now;
            }
        }

        public DateTime DueDate
        {
            get => _dueDate;
            set
            {
                _dueDate = value;
                _lastModified = DateTime.Now;
            }
        }

        public TaskPriority Priority
        {
            get => _priority;
            set
            {
                _priority = value;
                _lastModified = DateTime.Now;
            }
        }

        public TaskStatus Status
        {
            get => _status;
            private set => _status = value;
        }

        public string AssignedTo
        {
            get => _assignedTo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Assignee cannot be empty");
                _assignedTo = value;
                _lastModified = DateTime.Now;
            }
        }

        public string? ProjectId
        {
            get => _projectId;
            set
            {
                _projectId = value;
                _lastModified = DateTime.Now;
            }
        }

        public DateTime CreatedDate => _createdDate;
        public DateTime LastModified => _lastModified;

        // Constructor
        public TaskItem(string name, string description, DateTime dueDate, 
                       TaskPriority priority, string assignedTo, string? projectId = null)
        {
            _taskId = GenerateTaskId();
            _name = name;
            _description = description;
            _dueDate = dueDate;
            _priority = priority;
            _status = TaskStatus.ToDo;
            _assignedTo = assignedTo;
            _projectId = projectId;
            _createdDate = DateTime.Now;
            _lastModified = DateTime.Now;
        }

        // Parameterless constructor for JSON deserialization
        public TaskItem()
        {
            _taskId = GenerateTaskId();
            _name = string.Empty;
            _description = string.Empty;
            _dueDate = DateTime.Now;
            _priority = TaskPriority.Medium;
            _status = TaskStatus.ToDo;
            _assignedTo = string.Empty;
            _createdDate = DateTime.Now;
            _lastModified = DateTime.Now;
        }

        // Business Logic Methods

        /// <summary>
        /// Updates the status of the task with validation
        /// Demonstrates state transition validation
        /// </summary>
        public void UpdateStatus(TaskStatus newStatus)
        {
            // Validation: Cannot move from Done back to ToDo
            if (_status == TaskStatus.Done && newStatus == TaskStatus.ToDo)
            {
                throw new InvalidOperationException("Cannot move a completed task back to To-Do");
            }

            _status = newStatus;
            _lastModified = DateTime.Now;
        }

        /// <summary>
        /// Updates the priority of the task
        /// </summary>
        public void UpdatePriority(TaskPriority newPriority)
        {
            _priority = newPriority;
            _lastModified = DateTime.Now;
        }

        /// <summary>
        /// Checks if the task is overdue
        /// </summary>
        public bool IsOverdue()
        {
            return _status != TaskStatus.Done && DateTime.Now > _dueDate;
        }

        /// <summary>
        /// Checks if the task is due within the specified number of days
        /// </summary>
        public bool IsDueSoon(int days = 3)
        {
            return _status != TaskStatus.Done && 
                   DateTime.Now <= _dueDate && 
                   _dueDate <= DateTime.Now.AddDays(days);
        }

        /// <summary>
        /// Generates a unique task ID using timestamp and random component
        /// </summary>
        private static string GenerateTaskId()
        {
            return $"TSK-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";
        }

        /// <summary>
        /// Returns a formatted string representation of the task
        /// </summary>
        public override string ToString()
        {
            return $"[{TaskId}] {Name} - {Status} (Priority: {Priority}, Due: {DueDate:yyyy-MM-dd})";
        }

        /// <summary>
        /// Returns detailed information about the task
        /// </summary>
        public string GetDetailedInfo()
        {
            string overdueStatus = IsOverdue() ? " [OVERDUE]" : "";
            string dueSoonStatus = IsDueSoon() ? " [DUE SOON]" : "";
            
            return $@"
========================================
Task ID: {TaskId}
Name: {Name}{overdueStatus}{dueSoonStatus}
Description: {Description}
Status: {Status}
Priority: {Priority}
Due Date: {DueDate:yyyy-MM-dd HH:mm}
Assigned To: {AssignedTo}
Project ID: {ProjectId ?? "N/A"}
Created: {CreatedDate:yyyy-MM-dd HH:mm}
Last Modified: {LastModified:yyyy-MM-dd HH:mm}
========================================";
        }
    }
}
