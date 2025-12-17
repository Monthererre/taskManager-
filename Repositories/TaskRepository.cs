using System;
using System.Collections.Generic;
using System.Linq;
using TaskProjectTracker.Models;
using TaskProjectTracker.Enums;
using TaskProjectTracker.Exceptions;
using TaskProjectTracker.Utilities;

namespace TaskProjectTracker.Repositories
{
    /// <summary>
    /// Repository for managing TaskItem entities
    /// Implements Repository Pattern with custom search and sort methods
    /// Demonstrates data structure management and algorithms
    /// </summary>
    public class TaskRepository : IRepository<TaskItem>
    {
        private List<TaskItem> _tasks;
        private readonly string _fileName = "tasks.json";
        private readonly Logger _logger;

        public TaskRepository()
        {
            _logger = Logger.GetInstance();
            _tasks = new List<TaskItem>();
            LoadFromFile();
        }

        // IRepository implementation

        public void Add(TaskItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Task cannot be null");

            if (_tasks.Any(t => t.TaskId == item.TaskId))
                throw new DuplicateTaskException(item.TaskId);

            _tasks.Add(item);
            _logger.LogInfo($"Task added: {item.TaskId} - {item.Name}");
        }

        public void Update(TaskItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Task cannot be null");

            var existingTask = GetById(item.TaskId);
            if (existingTask == null)
                throw new TaskNotFoundException(item.TaskId);

            // Remove old and add updated
            _tasks.Remove(existingTask);
            _tasks.Add(item);
            
            _logger.LogInfo($"Task updated: {item.TaskId} - {item.Name}");
        }

        public bool Delete(string id)
        {
            var task = GetById(id);
            if (task == null)
                return false;

            bool removed = _tasks.Remove(task);
            if (removed)
            {
                _logger.LogInfo($"Task deleted: {id}");
            }
            return removed;
        }

        public TaskItem? GetById(string id)
        {
            return _tasks.FirstOrDefault(t => t.TaskId == id);
        }

        public List<TaskItem> GetAll()
        {
            return new List<TaskItem>(_tasks);
        }

        public void SaveChanges()
        {
            try
            {
                FileManager.SaveToFile(_fileName, _tasks);
                _logger.LogInfo($"Tasks saved to file. Total: {_tasks.Count}");
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to save tasks", ex);
                throw;
            }
        }

        public int Count()
        {
            return _tasks.Count;
        }

        // Custom search methods

        /// <summary>
        /// Searches tasks by name (case-insensitive, partial match)
        /// Demonstrates linear search algorithm
        /// </summary>
        public List<TaskItem> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<TaskItem>();

            string searchTerm = name.ToLower();
            return _tasks.Where(t => t.Name.ToLower().Contains(searchTerm)).ToList();
        }

        /// <summary>
        /// Searches tasks by assignee (case-insensitive, partial match)
        /// </summary>
        public List<TaskItem> SearchByAssignee(string assignee)
        {
            if (string.IsNullOrWhiteSpace(assignee))
                return new List<TaskItem>();

            string searchTerm = assignee.ToLower();
            return _tasks.Where(t => t.AssignedTo.ToLower().Contains(searchTerm)).ToList();
        }

        /// <summary>
        /// Searches tasks by status
        /// </summary>
        public List<TaskItem> SearchByStatus(TaskStatus status)
        {
            return _tasks.Where(t => t.Status == status).ToList();
        }

        /// <summary>
        /// Searches tasks by priority
        /// </summary>
        public List<TaskItem> SearchByPriority(TaskPriority priority)
        {
            return _tasks.Where(t => t.Priority == priority).ToList();
        }

        /// <summary>
        /// Searches tasks by project ID
        /// </summary>
        public List<TaskItem> SearchByProject(string projectId)
        {
            if (string.IsNullOrWhiteSpace(projectId))
                return new List<TaskItem>();

            return _tasks.Where(t => t.ProjectId == projectId).ToList();
        }

        // Custom filter methods

        /// <summary>
        /// Gets all overdue tasks
        /// </summary>
        public List<TaskItem> GetOverdueTasks()
        {
            return _tasks.Where(t => t.IsOverdue()).ToList();
        }

        /// <summary>
        /// Gets tasks due within specified number of days
        /// </summary>
        public List<TaskItem> GetUpcomingTasks(int days = 7)
        {
            return _tasks.Where(t => t.IsDueSoon(days)).ToList();
        }

        /// <summary>
        /// Gets tasks by date range
        /// </summary>
        public List<TaskItem> GetTasksByDateRange(DateTime startDate, DateTime endDate)
        {
            return _tasks.Where(t => t.DueDate >= startDate && t.DueDate <= endDate).ToList();
        }

        // Sorting methods (Demonstrating different sorting algorithms)

        /// <summary>
        /// Sorts tasks by priority using QuickSort algorithm
        /// Demonstrates custom sorting implementation
        /// </summary>
        public List<TaskItem> SortByPriority(bool descending = true)
        {
            var tasksCopy = new List<TaskItem>(_tasks);
            
            if (tasksCopy.Count <= 1)
                return tasksCopy;

            QuickSort(tasksCopy, 0, tasksCopy.Count - 1, 
                (a, b) => descending ? b.Priority.CompareTo(a.Priority) : a.Priority.CompareTo(b.Priority));
            
            return tasksCopy;
        }

        /// <summary>
        /// Sorts tasks by due date
        /// </summary>
        public List<TaskItem> SortByDueDate(bool ascending = true)
        {
            var tasksCopy = new List<TaskItem>(_tasks);
            
            if (tasksCopy.Count <= 1)
                return tasksCopy;

            QuickSort(tasksCopy, 0, tasksCopy.Count - 1,
                (a, b) => ascending ? a.DueDate.CompareTo(b.DueDate) : b.DueDate.CompareTo(a.DueDate));
            
            return tasksCopy;
        }

        /// <summary>
        /// Sorts tasks by status
        /// </summary>
        public List<TaskItem> SortByStatus()
        {
            return _tasks.OrderBy(t => t.Status).ToList();
        }

        /// <summary>
        /// Sorts tasks by name alphabetically
        /// </summary>
        public List<TaskItem> SortByName(bool ascending = true)
        {
            return ascending 
                ? _tasks.OrderBy(t => t.Name).ToList() 
                : _tasks.OrderByDescending(t => t.Name).ToList();
        }

        // QuickSort Algorithm Implementation
        
        /// <summary>
        /// QuickSort algorithm for sorting tasks
        /// Demonstrates classic sorting algorithm implementation
        /// Time Complexity: O(n log n) average case
        /// </summary>
        private void QuickSort(List<TaskItem> list, int low, int high, Comparison<TaskItem> comparison)
        {
            if (low < high)
            {
                int partitionIndex = Partition(list, low, high, comparison);
                QuickSort(list, low, partitionIndex - 1, comparison);
                QuickSort(list, partitionIndex + 1, high, comparison);
            }
        }

        private int Partition(List<TaskItem> list, int low, int high, Comparison<TaskItem> comparison)
        {
            TaskItem pivot = list[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (comparison(list[j], pivot) <= 0)
                {
                    i++;
                    Swap(list, i, j);
                }
            }

            Swap(list, i + 1, high);
            return i + 1;
        }

        private void Swap(List<TaskItem> list, int i, int j)
        {
            var temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }

        // Binary Search (requires sorted list)
        
        /// <summary>
        /// Binary search for task by ID (requires sorted list by ID)
        /// Demonstrates binary search algorithm
        /// Time Complexity: O(log n)
        /// </summary>
        public TaskItem? BinarySearchById(string id)
        {
            var sortedTasks = _tasks.OrderBy(t => t.TaskId).ToList();
            return BinarySearchRecursive(sortedTasks, id, 0, sortedTasks.Count - 1);
        }

        private TaskItem? BinarySearchRecursive(List<TaskItem> list, string id, int low, int high)
        {
            if (low > high)
                return null;

            int mid = low + (high - low) / 2;
            int comparison = string.Compare(list[mid].TaskId, id, StringComparison.Ordinal);

            if (comparison == 0)
                return list[mid];
            else if (comparison > 0)
                return BinarySearchRecursive(list, id, low, mid - 1);
            else
                return BinarySearchRecursive(list, id, mid + 1, high);
        }

        // Private helper methods

        private void LoadFromFile()
        {
            try
            {
                _tasks = FileManager.LoadFromFile<List<TaskItem>>(_fileName);
                _logger.LogInfo($"Tasks loaded from file. Total: {_tasks.Count}");
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to load tasks from file", ex);
                _tasks = new List<TaskItem>();
            }
        }
    }
}
