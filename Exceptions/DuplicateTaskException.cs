using System;

namespace TaskProjectTracker.Exceptions
{
    /// <summary>
    /// Custom exception thrown when attempting to add a duplicate task
    /// </summary>
    public class DuplicateTaskException : Exception
    {
        public string TaskId { get; }

        public DuplicateTaskException(string taskId)
            : base($"Task with ID '{taskId}' already exists in the system.")
        {
            TaskId = taskId;
        }

        public DuplicateTaskException(string taskId, string message)
            : base(message)
        {
            TaskId = taskId;
        }

        public DuplicateTaskException(string taskId, string message, Exception innerException)
            : base(message, innerException)
        {
            TaskId = taskId;
        }
    }
}
