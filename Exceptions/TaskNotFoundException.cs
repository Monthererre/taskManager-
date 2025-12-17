using System;

namespace TaskProjectTracker.Exceptions
{
    /// <summary>
    /// Custom exception thrown when a task is not found
    /// Demonstrates custom exception handling
    /// </summary>
    public class TaskNotFoundException : Exception
    {
        public string TaskId { get; }

        public TaskNotFoundException(string taskId)
            : base($"Task with ID '{taskId}' was not found in the system.")
        {
            TaskId = taskId;
        }

        public TaskNotFoundException(string taskId, string message)
            : base(message)
        {
            TaskId = taskId;
        }

        public TaskNotFoundException(string taskId, string message, Exception innerException)
            : base(message, innerException)
        {
            TaskId = taskId;
        }
    }
}
