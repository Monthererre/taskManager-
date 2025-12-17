using System;

namespace TaskProjectTracker.Exceptions
{
    /// <summary>
    /// Custom exception thrown when data persistence operations fail
    /// </summary>
    public class DataPersistenceException : Exception
    {
        public string FilePath { get; }

        public DataPersistenceException(string filePath, string message)
            : base($"Data persistence error for '{filePath}': {message}")
        {
            FilePath = filePath;
        }

        public DataPersistenceException(string filePath, string message, Exception innerException)
            : base($"Data persistence error for '{filePath}': {message}", innerException)
        {
            FilePath = filePath;
        }
    }
}
