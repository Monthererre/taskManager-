using System;
using System.IO;
using Newtonsoft.Json;
using TaskProjectTracker.Exceptions;

namespace TaskProjectTracker.Utilities
{
    /// <summary>
    /// Manages file I/O operations for data persistence
    /// Demonstrates file handling and JSON serialization
    /// </summary>
    public static class FileManager
    {
        private static readonly Logger _logger = Logger.GetInstance();
        private static readonly string _dataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

        static FileManager()
        {
            // Ensure data directory exists
            if (!Directory.Exists(_dataDirectory))
            {
                Directory.CreateDirectory(_dataDirectory);
                _logger.LogInfo($"Created data directory: {_dataDirectory}");
            }
        }

        /// <summary>
        /// Gets the full path for a data file
        /// </summary>
        public static string GetDataFilePath(string fileName)
        {
            return Path.Combine(_dataDirectory, fileName);
        }

        /// <summary>
        /// Saves data to a JSON file
        /// Generic method demonstrating type parameters
        /// </summary>
        public static void SaveToFile<T>(string fileName, T data)
        {
            string filePath = GetDataFilePath(fileName);
            
            try
            {
                // Serialize with formatting for readability
                string json = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(filePath, json);
                
                _logger.LogInfo($"Data saved successfully to {fileName}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to save data to {fileName}", ex);
                throw new DataPersistenceException(filePath, "Failed to save data", ex);
            }
        }

        /// <summary>
        /// Loads data from a JSON file
        /// Generic method with default value if file doesn't exist
        /// </summary>
        public static T LoadFromFile<T>(string fileName) where T : new()
        {
            string filePath = GetDataFilePath(fileName);

            try
            {
                if (!File.Exists(filePath))
                {
                    _logger.LogWarning($"File not found: {fileName}. Returning default value.");
                    return new T();
                }

                string json = File.ReadAllText(filePath);
                
                if (string.IsNullOrWhiteSpace(json))
                {
                    _logger.LogWarning($"File is empty: {fileName}. Returning default value.");
                    return new T();
                }

                T? data = JsonConvert.DeserializeObject<T>(json);
                
                if (data == null)
                {
                    _logger.LogWarning($"Failed to deserialize {fileName}. Returning default value.");
                    return new T();
                }

                _logger.LogInfo($"Data loaded successfully from {fileName}");
                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to load data from {fileName}", ex);
                throw new DataPersistenceException(filePath, "Failed to load data", ex);
            }
        }

        /// <summary>
        /// Checks if a data file exists
        /// </summary>
        public static bool FileExists(string fileName)
        {
            string filePath = GetDataFilePath(fileName);
            return File.Exists(filePath);
        }

        /// <summary>
        /// Deletes a data file
        /// </summary>
        public static void DeleteFile(string fileName)
        {
            string filePath = GetDataFilePath(fileName);

            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _logger.LogInfo($"File deleted: {fileName}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to delete file: {fileName}", ex);
                throw new DataPersistenceException(filePath, "Failed to delete file", ex);
            }
        }

        /// <summary>
        /// Creates a backup of a data file
        /// </summary>
        public static void BackupFile(string fileName)
        {
            string filePath = GetDataFilePath(fileName);
            
            try
            {
                if (File.Exists(filePath))
                {
                    string backupFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_backup_{DateTime.Now:yyyyMMddHHmmss}.json";
                    string backupPath = GetDataFilePath(backupFileName);
                    
                    File.Copy(filePath, backupPath);
                    _logger.LogInfo($"Backup created: {backupFileName}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to backup file: {fileName}", ex);
            }
        }
    }
}
