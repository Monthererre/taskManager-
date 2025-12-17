namespace TaskProjectTracker.Enums
{
    /// <summary>
    /// Represents the current status of a task
    /// </summary>
    public enum TaskStatus
    {
        /// <summary>Task has not been started yet</summary>
        ToDo = 0,
        
        /// <summary>Task is currently being worked on</summary>
        InProgress = 1,
        
        /// <summary>Task has been completed</summary>
        Done = 2
    }
}
