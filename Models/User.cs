using System;
using System.Collections.Generic;

namespace TaskProjectTracker.Models
{
    /// <summary>
    /// Represents a user/assignee in the system
    /// </summary>
    public class User
    {
        private string _userId;
        private string _username;
        private string _email;
        private List<string> _assignedTaskIds;

        // Properties
        public string UserId
        {
            get => _userId;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("User ID cannot be empty");
                _userId = value;
            }
        }

        public string Username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username cannot be empty");
                if (value.Length < 3)
                    throw new ArgumentException("Username must be at least 3 characters");
                _username = value;
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email cannot be empty");
                if (!value.Contains("@"))
                    throw new ArgumentException("Invalid email format");
                _email = value;
            }
        }

        public List<string> AssignedTaskIds => _assignedTaskIds;

        // Constructors
        public User(string username, string email)
        {
            _userId = GenerateUserId();
            _username = username;
            _email = email;
            _assignedTaskIds = new List<string>();
        }

        public User()
        {
            _userId = GenerateUserId();
            _username = string.Empty;
            _email = string.Empty;
            _assignedTaskIds = new List<string>();
        }

        // Methods

        /// <summary>
        /// Assigns a task to this user
        /// </summary>
        public void AssignTask(string taskId)
        {
            if (string.IsNullOrWhiteSpace(taskId))
                throw new ArgumentException("Task ID cannot be empty");

            if (_assignedTaskIds.Contains(taskId))
                throw new InvalidOperationException("Task already assigned to this user");

            _assignedTaskIds.Add(taskId);
        }

        /// <summary>
        /// Unassigns a task from this user
        /// </summary>
        public bool UnassignTask(string taskId)
        {
            return _assignedTaskIds.Remove(taskId);
        }

        /// <summary>
        /// Gets the number of tasks assigned to this user
        /// </summary>
        public int GetAssignedTaskCount()
        {
            return _assignedTaskIds.Count;
        }

        /// <summary>
        /// Generates a unique user ID
        /// </summary>
        private static string GenerateUserId()
        {
            return $"USR-{DateTime.Now:yyyyMMddHHmmss}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";
        }

        public override string ToString()
        {
            return $"[{UserId}] {Username} ({Email}) - {GetAssignedTaskCount()} tasks";
        }

        public string GetDetailedInfo()
        {
            return $@"
========================================
User ID: {UserId}
Username: {Username}
Email: {Email}
Assigned Tasks: {GetAssignedTaskCount()}
========================================";
        }
    }
}
