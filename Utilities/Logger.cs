using System;
using System.IO;
using System.Linq;

namespace TaskProjectTracker.Utilities
{
    /// <summary>
    /// Singleton Logger class for application-wide logging
    /// Demonstrates the Singleton Design Pattern
    /// Thread-safe implementation using lock
    /// </summary>
    public sealed class Logger
    {
        private static Logger? _instance;
        private static readonly object _lock = new object();
        private readonly string _logDirectory;
        private readonly string _logFilePath;

        // Private constructor to prevent instantiation
        private Logger()
        {
            _logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
            
            // Create logs directory if it doesn't exist
            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }

            // Create log file with date in filename
            string logFileName = $"TaskTracker_{DateTime.Now:yyyyMMdd}.log";
            _logFilePath = Path.Combine(_logDirectory, logFileName);
        }

        /// <summary>
        /// Gets the singleton instance of the Logger
        /// Thread-safe lazy initialization
        /// </summary>
        public static Logger GetInstance()
        {
            // Double-check locking for thread safety
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Logger();
                    }
                }
            }
            return _instance;
        }

        /// <summary>
        /// Logs an informational message
        /// </summary>
        public void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        /// <summary>
        /// Logs a warning message
        /// </summary>
        public void LogWarning(string message)
        {
            WriteLog("WARNING", message);
        }

        /// <summary>
        /// Logs an error message
        /// </summary>
        public void LogError(string message)
        {
            WriteLog("ERROR", message);
        }

        /// <summary>
        /// Logs an error with exception details
        /// </summary>
        public void LogError(string message, Exception ex)
        {
            string fullMessage = $"{message}\nException: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace: {ex.StackTrace}";
            WriteLog("ERROR", fullMessage);
        }

        /// <summary>
        /// Core method to write log entries to file
        /// Thread-safe implementation
        /// </summary>
        private void WriteLog(string level, string message)
        {
            lock (_lock)
            {
                try
                {
                    string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
                    File.AppendAllText(_logFilePath, logEntry + Environment.NewLine);
                    
                    // Also output to console for immediate feedback
                    if (level == "ERROR")
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"[LOG] {logEntry}");
                        Console.ResetColor();
                    }
                }
                catch (Exception ex)
                {
                    // Fallback: Write to console if file write fails
                    Console.WriteLine($"[LOG ERROR] Failed to write to log file: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Gets the path to the current log file
        /// </summary>
        public string GetLogFilePath()
        {
            return _logFilePath;
        }

        /// <summary>
        /// Clears old log files (keeps last 30 days)
        /// </summary>
        public void CleanOldLogs(int daysToKeep = 30)
        {
            try
            {
                var directory = new DirectoryInfo(_logDirectory);
                var oldFiles = directory.GetFiles("*.log")
                    .Where(f => f.CreationTime < DateTime.Now.AddDays(-daysToKeep));

                foreach (var file in oldFiles)
                {
                    file.Delete();
                    LogInfo($"Deleted old log file: {file.Name}");
                }
            }
            catch (Exception ex)
            {
                LogError("Failed to clean old logs", ex);
            }
        }
    }
}
