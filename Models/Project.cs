using System;
using System.Collections.Generic;

namespace TaskProjectTracker.Models
{
    /// <summary>
    /// Represents a project that contains multiple tasks
    /// Demonstrates composition - Project contains Task IDs
    /// </summary>
    public class Project
    {
        private string _projectId;
        private string _name;
        private string _description;
        private DateTime _startDate;
        private DateTime? _endDate;
        private List<string> _taskIds;

        // Properties
        public string ProjectId
        {
            get => _projectId;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Project ID cannot be empty");
                _projectId = value;
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Project name cannot be empty");
                if (value.Length > 100)
                    throw new ArgumentException("Project name cannot exceed 100 characters");
                _name = value;
            }
        }

        public string Description
        {
            get => _description;
            set => _description = value ?? string.Empty;
        }

        public DateTime StartDate
        {
            get => _startDate;
            set => _startDate = value;
        }

        public DateTime? EndDate
        {
            get => _endDate;
            set => _endDate = value;
        }

        public List<string> TaskIds => _taskIds;

        // Constructors
        public Project(string name, string description, DateTime startDate, DateTime? endDate = null)
        {
            _projectId = GenerateProjectId();
            _name = name;
            _description = description;
            _startDate = startDate;
            _endDate = endDate;
            _taskIds = new List<string>();
        }

        public Project()
        {
            _projectId = GenerateProjectId();
            _name = string.Empty;
            _description = string.Empty;
            _startDate = DateTime.Now;
            _taskIds = new List<string>();
        }

        // Methods
        
        /// <summary>
        /// Adds a task to the project
        /// </summary>
        public void AddTask(string taskId)
        {
            if (string.IsNullOrWhiteSpace(taskId))
                throw new ArgumentException("Task ID cannot be empty");

            if (_taskIds.Contains(taskId))
                throw new InvalidOperationException("Task already exists in this project");

            _taskIds.Add(taskId);
        }

        /// <summary>
        /// Removes a task from the project
        /// </summary>
        public bool RemoveTask(string taskId)
        {
            return _taskIds.Remove(taskId);
        }

        /// <summary>
        /// Gets the number of tasks in the project
        /// </summary>
        public int GetTaskCount()
        {
            return _taskIds.Count;
        }

        /// <summary>
        /// Checks if the project contains a specific task
        /// </summary>
        public bool ContainsTask(string taskId)
        {
            return _taskIds.Contains(taskId);
        }

        /// <summary>
        /// Generates a unique project ID
        /// </summary>
        private static string GenerateProjectId()
        {
            return $"PRJ-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";
        }

        public override string ToString()
        {
            return $"[{ProjectId}] {Name} ({GetTaskCount()} tasks)";
        }

        public string GetDetailedInfo()
        {
            return $@"
========================================
Project ID: {ProjectId}
Name: {Name}
Description: {Description}
Start Date: {StartDate:yyyy-MM-dd}
End Date: {EndDate?.ToString("yyyy-MM-dd") ?? "N/A"}
Task Count: {GetTaskCount()}
========================================";
        }
    }
}
