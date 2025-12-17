# Technical Documentation - Task & Project Tracker

## Table of Contents
1. [Architecture Overview](#architecture-overview)
2. [Design Patterns](#design-patterns)
3. [OOP Principles](#oop-principles)
4. [Algorithms](#algorithms)
5. [Exception Handling](#exception-handling)
6. [File I/O and Persistence](#file-io-and-persistence)
7. [Testing Strategy](#testing-strategy)

---

## Architecture Overview

### Layered Architecture
The application follows a **layered architecture** pattern:

```
┌─────────────────────────────────────┐
│     Presentation Layer (UI)         │  ← Console menus and user interaction
├─────────────────────────────────────┤
│     Business Logic Layer            │  ← Services (TaskService, ReportService)
├─────────────────────────────────────┤
│     Data Access Layer               │  ← Repositories (TaskRepository)
├─────────────────────────────────────┤
│     Domain Model Layer              │  ← Models (TaskItem, Project, User)
├─────────────────────────────────────┤
│     Infrastructure Layer            │  ← Utilities (Logger, FileManager)
└─────────────────────────────────────┘
```

### Key Components

#### 1. Models (Domain Layer)
- **TaskItem**: Core entity representing a task
- **Project**: Container for multiple related tasks
- **User**: Represents task assignees

#### 2. Repositories (Data Access Layer)
- **IRepository<T>**: Generic interface for data operations
- **TaskRepository**: Implementation with search and sort capabilities

#### 3. Services (Business Logic Layer)
- **TaskService**: Orchestrates task-related operations
- **ReportService**: Generates various reports

#### 4. Utilities (Infrastructure Layer)
- **Logger**: Singleton for application-wide logging
- **FileManager**: Handles JSON serialization/deserialization

#### 5. UI (Presentation Layer)
- **MenuSystem**: Main console interface
- **ConsoleHelper**: Reusable UI utilities

---

## Design Patterns

### 1. Repository Pattern
**Purpose**: Abstracts data access logic and provides a collection-like interface

**Implementation**:
```csharp
public interface IRepository<T> where T : class
{
    void Add(T item);
    void Update(T item);
    bool Delete(string id);
    T? GetById(string id);
    List<T> GetAll();
    void SaveChanges();
}
```

**Benefits**:
- Decouples business logic from data access
- Makes testing easier (can mock repositories)
- Centralizes data access logic
- Follows Dependency Inversion Principle

**File**: `Repositories/IRepository.cs`, `Repositories/TaskRepository.cs`

---

### 2. Singleton Pattern
**Purpose**: Ensures only one instance of Logger exists throughout the application

**Implementation**:
```csharp
public sealed class Logger
{
    private static Logger? _instance;
    private static readonly object _lock = new object();
    
    private Logger() { } // Private constructor
    
    public static Logger GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)  // Thread-safe
            {
                if (_instance == null)
                {
                    _instance = new Logger();
                }
            }
        }
        return _instance;
    }
}
```

**Benefits**:
- Single point of logging throughout application
- Thread-safe implementation
- Lazy initialization
- Global access point

**File**: `Utilities/Logger.cs`

---

### 3. Factory Pattern
**Purpose**: Encapsulates object creation logic

**Implementation**:
```csharp
public static class TaskFactory
{
    public static TaskItem CreateDefaultTask() { }
    public static TaskItem CreateUrgentTask(...) { }
    public static TaskItem CreateLongTermTask(...) { }
    public static TaskItem CreateFromInput(...) { }
}
```

**Benefits**:
- Centralizes object creation
- Provides pre-configured object templates
- Simplifies complex object creation
- Reduces code duplication

**File**: `Factories/TaskFactory.cs`

---

## OOP Principles

### 1. Encapsulation
**Example**: TaskItem class with private fields and public properties

```csharp
private string _taskId;
private TaskStatus _status;

public string TaskId
{
    get => _taskId;
    private set { /* validation */ }
}

public TaskStatus Status
{
    get => _status;
    private set => _status = value;  // Can only be set internally
}
```

**Benefits**:
- Data hiding and protection
- Controlled access through properties
- Validation in setters
- Implementation details hidden

---

### 2. Abstraction
**Example**: IRepository<T> interface

```csharp
public interface IRepository<T> where T : class
{
    void Add(T item);
    // ... other methods
}
```

**Benefits**:
- Defines contract without implementation
- Allows multiple implementations
- Reduces coupling
- Enables polymorphism

---

### 3. Inheritance
**Example**: Custom exceptions inherit from base Exception class

```csharp
public class TaskNotFoundException : Exception
{
    public string TaskId { get; }
    
    public TaskNotFoundException(string taskId)
        : base($"Task with ID '{taskId}' was not found")
    {
        TaskId = taskId;
    }
}
```

**Benefits**:
- Code reuse
- Hierarchical relationships
- Specialized behavior

---

### 4. Polymorphism
**Example**: Different repository implementations can be used interchangeably

```csharp
IRepository<TaskItem> repo = new TaskRepository();
// Could be swapped with different implementation
```

---

## Algorithms

### 1. QuickSort (O(n log n) average case)
**Purpose**: Efficient sorting of tasks by priority or due date

**Implementation** (`TaskRepository.cs`):
```csharp
private void QuickSort(List<TaskItem> list, int low, int high, 
                       Comparison<TaskItem> comparison)
{
    if (low < high)
    {
        int partitionIndex = Partition(list, low, high, comparison);
        QuickSort(list, low, partitionIndex - 1, comparison);
        QuickSort(list, partitionIndex + 1, high, comparison);
    }
}

private int Partition(List<TaskItem> list, int low, int high, 
                     Comparison<TaskItem> comparison)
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
```

**Time Complexity**:
- Average: O(n log n)
- Worst: O(n²)
- Best: O(n log n)

**Space Complexity**: O(log n) due to recursion

**Usage**:
```csharp
var sortedTasks = repository.SortByPriority(descending: true);
var sortedByDate = repository.SortByDueDate(ascending: true);
```

---

### 2. Binary Search (O(log n))
**Purpose**: Fast searching in sorted lists

**Implementation** (`TaskRepository.cs`):
```csharp
private TaskItem? BinarySearchRecursive(List<TaskItem> list, string id, 
                                        int low, int high)
{
    if (low > high)
        return null;

    int mid = low + (high - low) / 2;
    int comparison = string.Compare(list[mid].TaskId, id, 
                                   StringComparison.Ordinal);

    if (comparison == 0)
        return list[mid];
    else if (comparison > 0)
        return BinarySearchRecursive(list, id, low, mid - 1);
    else
        return BinarySearchRecursive(list, id, mid + 1, high);
}
```

**Time Complexity**: O(log n)
**Space Complexity**: O(log n) due to recursion

**Prerequisite**: List must be sorted by ID

---

### 3. Linear Search
**Purpose**: Flexible searching with complex criteria

**Implementation**:
```csharp
public List<TaskItem> SearchByName(string name)
{
    string searchTerm = name.ToLower();
    return _tasks.Where(t => t.Name.ToLower().Contains(searchTerm)).ToList();
}
```

**Time Complexity**: O(n)
**Space Complexity**: O(k) where k is result size

---

## Exception Handling

### Custom Exceptions

#### 1. TaskNotFoundException
**When thrown**: Task lookup fails
```csharp
throw new TaskNotFoundException(taskId);
```

#### 2. DuplicateTaskException
**When thrown**: Attempting to add duplicate task
```csharp
throw new DuplicateTaskException(taskId);
```

#### 3. DataPersistenceException
**When thrown**: File I/O operations fail
```csharp
throw new DataPersistenceException(filePath, "Failed to save", ex);
```

### Exception Handling Strategy

```csharp
try
{
    // Risky operation
    _taskRepository.Add(task);
    _taskRepository.SaveChanges();
}
catch (DuplicateTaskException ex)
{
    // Specific handling
    ConsoleHelper.DisplayError(ex.Message);
    _logger.LogError("Duplicate task", ex);
}
catch (DataPersistenceException ex)
{
    // File I/O error
    ConsoleHelper.DisplayError("Failed to save data");
    _logger.LogError("Persistence error", ex);
    throw; // Re-throw for higher-level handling
}
catch (Exception ex)
{
    // Catch-all for unexpected errors
    _logger.LogError("Unexpected error", ex);
    throw;
}
```

---

## File I/O and Persistence

### JSON Serialization
**Library**: Newtonsoft.Json

**Data Structure**:
```json
[
  {
    "TaskId": "TSK-20241217140530-A3F2",
    "Name": "Implement authentication",
    "Description": "Add login functionality",
    "DueDate": "2024-12-22T00:00:00",
    "Priority": 3,
    "Status": 1,
    "AssignedTo": "John Doe",
    "ProjectId": null,
    "CreatedDate": "2024-12-17T14:05:30",
    "LastModified": "2024-12-17T14:05:30"
  }
]
```

### File Operations

**Save**:
```csharp
public static void SaveToFile<T>(string fileName, T data)
{
    string json = JsonConvert.SerializeObject(data, Formatting.Indented);
    File.WriteAllText(filePath, json);
}
```

**Load**:
```csharp
public static T LoadFromFile<T>(string fileName) where T : new()
{
    string json = File.ReadAllText(filePath);
    return JsonConvert.DeserializeObject<T>(json) ?? new T();
}
```

### File Structure
```
TaskProjectTracker/
├── Data/
│   ├── tasks.json              # Task data
│   └── TaskReport_*.txt        # Exported reports
├── Logs/
│   └── TaskTracker_YYYYMMDD.log # Daily logs
```

---

## Testing Strategy

### Unit Tests
**Location**: `Tests/` folder

**Test Categories**:
1. **Model Tests** (`TaskTests.cs`)
   - Task creation
   - Validation
   - Status transitions
   - Business logic (overdue, due soon)

2. **Repository Tests** (`RepositoryTests.cs`)
   - CRUD operations
   - Search functionality
   - Sorting algorithms

### Running Tests
```csharp
// Uncomment in Program.cs to run tests
TaskProjectTracker.Tests.TestRunner.RunAllTests();
```

### Test Structure
```csharp
private static void TestTaskCreation()
{
    Console.Write("Test: Task Creation... ");
    
    try
    {
        // Arrange
        var task = new TaskItem(...);
        
        // Act & Assert
        Assert(condition, "message");
        
        Console.WriteLine("PASSED");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"FAILED: {ex.Message}");
    }
}
```

### Production Testing Recommendations
For real projects, use:
- **xUnit** / **NUnit** / **MSTest** frameworks
- **Moq** for mocking
- **FluentAssertions** for readable assertions
- **Code coverage** tools (dotCover, Coverlet)

---

## SOLID Principles Applied

### Single Responsibility Principle (SRP)
- Each class has one reason to change
- `TaskService` handles business logic
- `TaskRepository` handles data access
- `Logger` handles logging
- `FileManager` handles file I/O

### Open/Closed Principle (OCP)
- `IRepository<T>` interface allows extension
- Can create new repository implementations without modifying existing code

### Liskov Substitution Principle (LSP)
- Any `IRepository<T>` implementation can be substituted

### Interface Segregation Principle (ISP)
- Small, focused interfaces
- `IRepository<T>` contains only essential methods

### Dependency Inversion Principle (DIP)
- High-level modules depend on abstractions (IRepository)
- Not on concrete implementations

---

## Performance Considerations

### Time Complexities
| Operation | Complexity | Notes |
|-----------|------------|-------|
| Add Task | O(1) | Direct list add |
| Search by ID (linear) | O(n) | Full scan |
| Search by ID (binary) | O(log n) | Requires sorted list |
| Sort by Priority | O(n log n) | QuickSort |
| Get All Tasks | O(n) | Create copy |
| Save to File | O(n) | JSON serialization |

### Optimization Opportunities
1. **Indexing**: Add Dictionary<string, TaskItem> for O(1) ID lookup
2. **Caching**: Cache frequently accessed data
3. **Lazy Loading**: Load data only when needed
4. **Pagination**: For large datasets, implement paging

---

## Security Considerations

### Current Implementation
- Input validation in model properties
- Exception handling prevents crashes
- Logging tracks all operations

### Production Recommendations
1. **Authentication**: Add user authentication
2. **Authorization**: Role-based access control
3. **Input Sanitization**: Prevent injection attacks
4. **Data Encryption**: Encrypt sensitive data
5. **Audit Trail**: Enhanced logging with user tracking

---

## Future Enhancements

1. **Database Integration**: Replace JSON with SQL/NoSQL
2. **Web API**: RESTful API for multi-client access
3. **Real-time Notifications**: Task deadline alerts
4. **Collaboration**: Multi-user task assignment
5. **Analytics Dashboard**: Visual reports and charts
6. **Mobile App**: Cross-platform mobile client
7. **Integration**: Connect with Jira, Trello, etc.

---

## Conclusion

This application demonstrates professional software engineering practices including:
- ✅ Clean architecture with separation of concerns
- ✅ Multiple design patterns (Repository, Singleton, Factory)
- ✅ SOLID principles
- ✅ Custom algorithms (QuickSort, Binary Search)
- ✅ Comprehensive exception handling
- ✅ File-based persistence
- ✅ Unit testing
- ✅ Extensive documentation

The codebase serves as an excellent foundation for learning C# and software engineering principles.
