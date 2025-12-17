using System;
using System.Collections.Generic;
using System.Linq;
using TaskProjectTracker.Models;
using TaskProjectTracker.Enums;
using TaskProjectTracker.Repositories;
using TaskProjectTracker.Utilities;
using TaskProjectTracker.Exceptions;

namespace TaskProjectTracker.Services
{
    /// <summary>
    /// Service layer for task-related business logic
    /// Demonstrates separation of concerns and service layer pattern
    /// </summary>
    public class TaskService
    {
        private readonly TaskRepository _taskRepository;
        private readonly Logger _logger;

        public TaskService(TaskRepository taskRepository)
        {
            _taskRepository = taskRepository ?? throw new ArgumentNullException(nameof(taskRepository));
            _logger = Logger.GetInstance();
        }

        /// <summary>
        /// Creates a new task
        /// </summary>
        public TaskItem CreateTask(string name, string description, DateTime dueDate, 
                                   TaskPriority priority, string assignedTo, string? projectId = null)
        {
            try
            {
                var task = new TaskItem(name, description, dueDate, priority, assignedTo, projectId);
                _taskRepository.Add(task);
                _taskRepository.SaveChanges();
                
                _logger.LogInfo($"Task created successfully: {task.TaskId}");
                return task;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to create task: {name}", ex);
                throw;
            }
        }

        /// <summary>
        /// Updates an existing task's details
        /// </summary>
        public void UpdateTask(string taskId, string? name = null, string? description = null, 
                              DateTime? dueDate = null, TaskPriority? priority = null, 
                              string? assignedTo = null)
        {
            try
            {
                var task = _taskRepository.GetById(taskId);
                if (task == null)
                    throw new TaskNotFoundException(taskId);

                if (!string.IsNullOrWhiteSpace(name))
                    task.Name = name;
                
                if (description != null)
                    task.Description = description;
                
                if (dueDate.HasValue)
                    task.DueDate = dueDate.Value;
                
                if (priority.HasValue)
                    task.Priority = priority.Value;
                
                if (!string.IsNullOrWhiteSpace(assignedTo))
                    task.AssignedTo = assignedTo;

                _taskRepository.Update(task);
                _taskRepository.SaveChanges();
                
                _logger.LogInfo($"Task updated: {taskId}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to update task: {taskId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Updates task status with validation
        /// </summary>
        public void UpdateTaskStatus(string taskId, TaskStatus newStatus)
        {
            try
            {
                var task = _taskRepository.GetById(taskId);
                if (task == null)
                    throw new TaskNotFoundException(taskId);

                var oldStatus = task.Status;
                task.UpdateStatus(newStatus);
                _taskRepository.Update(task);
                _taskRepository.SaveChanges();
                
                _logger.LogInfo($"Task {taskId} status changed from {oldStatus} to {newStatus}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to update task status: {taskId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Updates task priority
        /// </summary>
        public void UpdateTaskPriority(string taskId, TaskPriority newPriority)
        {
            try
            {
                var task = _taskRepository.GetById(taskId);
                if (task == null)
                    throw new TaskNotFoundException(taskId);

                var oldPriority = task.Priority;
                task.UpdatePriority(newPriority);
                _taskRepository.Update(task);
                _taskRepository.SaveChanges();
                
                _logger.LogInfo($"Task {taskId} priority changed from {oldPriority} to {newPriority}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to update task priority: {taskId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Deletes a task
        /// </summary>
        public bool DeleteTask(string taskId)
        {
            try
            {
                bool result = _taskRepository.Delete(taskId);
                if (result)
                {
                    _taskRepository.SaveChanges();
                    _logger.LogInfo($"Task deleted: {taskId}");
                }
                else
                {
                    _logger.LogWarning($"Task not found for deletion: {taskId}");
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to delete task: {taskId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Gets a task by ID
        /// </summary>
        public TaskItem? GetTask(string taskId)
        {
            return _taskRepository.GetById(taskId);
        }

        /// <summary>
        /// Gets all tasks
        /// </summary>
        public List<TaskItem> GetAllTasks()
        {
            return _taskRepository.GetAll();
        }

        /// <summary>
        /// Searches tasks by various criteria
        /// </summary>
        public List<TaskItem> SearchTasks(string? searchTerm = null, TaskStatus? status = null, 
                                         TaskPriority? priority = null, string? assignee = null)
        {
            var results = _taskRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                results = results.Where(t => 
                    t.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    t.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (status.HasValue)
            {
                results = results.Where(t => t.Status == status.Value).ToList();
            }

            if (priority.HasValue)
            {
                results = results.Where(t => t.Priority == priority.Value).ToList();
            }

            if (!string.IsNullOrWhiteSpace(assignee))
            {
                results = results.Where(t => 
                    t.AssignedTo.Contains(assignee, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return results;
        }

        /// <summary>
        /// Gets tasks sorted by priority
        /// </summary>
        public List<TaskItem> GetTasksByPriority(bool descending = true)
        {
            return _taskRepository.SortByPriority(descending);
        }

        /// <summary>
        /// Gets tasks sorted by due date
        /// </summary>
        public List<TaskItem> GetTasksByDueDate(bool ascending = true)
        {
            return _taskRepository.SortByDueDate(ascending);
        }

        /// <summary>
        /// Gets overdue tasks
        /// </summary>
        public List<TaskItem> GetOverdueTasks()
        {
            return _taskRepository.GetOverdueTasks();
        }

        /// <summary>
        /// Gets upcoming tasks
        /// </summary>
        public List<TaskItem> GetUpcomingTasks(int days = 7)
        {
            return _taskRepository.GetUpcomingTasks(days);
        }

        /// <summary>
        /// Gets task statistics
        /// </summary>
        public TaskStatistics GetStatistics()
        {
            var allTasks = _taskRepository.GetAll();
            
            return new TaskStatistics
            {
                TotalTasks = allTasks.Count,
                ToDoTasks = allTasks.Count(t => t.Status == TaskStatus.ToDo),
                InProgressTasks = allTasks.Count(t => t.Status == TaskStatus.InProgress),
                DoneTasks = allTasks.Count(t => t.Status == TaskStatus.Done),
                OverdueTasks = allTasks.Count(t => t.IsOverdue()),
                HighPriorityTasks = allTasks.Count(t => t.Priority >= TaskPriority.High),
                CriticalTasks = allTasks.Count(t => t.Priority == TaskPriority.Critical)
            };
        }
    }

    /// <summary>
    /// Data transfer object for task statistics
    /// </summary>
    public class TaskStatistics
    {
        public int TotalTasks { get; set; }
        public int ToDoTasks { get; set; }
        public int InProgressTasks { get; set; }
        public int DoneTasks { get; set; }
        public int OverdueTasks { get; set; }
        public int HighPriorityTasks { get; set; }
        public int CriticalTasks { get; set; }

        public override string ToString()
        {
            return $@"
=== Task Statistics ===
Total Tasks: {TotalTasks}
To-Do: {ToDoTasks}
In Progress: {InProgressTasks}
Done: {DoneTasks}
Overdue: {OverdueTasks}
High Priority: {HighPriorityTasks}
Critical: {CriticalTasks}
=======================";
        }
    }
}
