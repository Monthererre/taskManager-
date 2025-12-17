# UML Design Documentation

## Class Diagram Overview

### Core Domain Models

#### Task Class
```
+----------------------------------+
|            Task                  |
+----------------------------------+
| - taskId: string                 |
| - name: string                   |
| - description: string            |
| - dueDate: DateTime              |
| - priority: TaskPriority         |
| - status: TaskStatus             |
| - assignedTo: string             |
| - projectId: string              |
| - createdDate: DateTime          |
| - lastModified: DateTime         |
+----------------------------------+
| + Task(name, description, ...)   |
| + UpdateStatus(status): void     |
| + UpdatePriority(priority): void |
| + IsOverdue(): bool              |
| + ToString(): string             |
+----------------------------------+
```

#### Project Class
```
+----------------------------------+
|           Project                |
+----------------------------------+
| - projectId: string              |
| - name: string                   |
| - description: string            |
| - startDate: DateTime            |
| - endDate: DateTime              |
| - tasks: List<string>            |
+----------------------------------+
| + Project(name, description)     |
| + AddTask(taskId): void          |
| + RemoveTask(taskId): void       |
| + GetTaskCount(): int            |
+----------------------------------+
```

#### User Class
```
+----------------------------------+
|            User                  |
+----------------------------------+
| - userId: string                 |
| - username: string               |
| - email: string                  |
| - assignedTasks: List<string>    |
+----------------------------------+
| + User(username, email)          |
| + AssignTask(taskId): void       |
| + UnassignTask(taskId): void     |
+----------------------------------+
```

### Design Patterns

#### Repository Pattern
```
+----------------------------------+
|      IRepository<T>              |
+----------------------------------+
| + Add(item: T): void             |
| + Update(item: T): void          |
| + Delete(id: string): bool       |
| + GetById(id: string): T         |
| + GetAll(): List<T>              |
| + SaveChanges(): void            |
+----------------------------------+
         ▲
         |
         | implements
         |
+----------------------------------+
|    TaskRepository                |
+----------------------------------+
| - tasks: List<Task>              |
| - filePath: string               |
+----------------------------------+
| + SearchByName(name): List<Task> |
| + SearchByAssignee(user): ...    |
| + SortByPriority(): List<Task>   |
| + SortByDueDate(): List<Task>    |
| + GetOverdueTasks(): List<Task>  |
+----------------------------------+
```

#### Singleton Pattern (Logger)
```
+----------------------------------+
|           Logger                 |
+----------------------------------+
| - instance: Logger (static)      |
| - logFilePath: string            |
| - lock: object                   |
+----------------------------------+
| - Logger()                       |
| + GetInstance(): Logger (static) |
| + LogInfo(message): void         |
| + LogWarning(message): void      |
| + LogError(message): void        |
+----------------------------------+
```

### Enumerations

#### TaskStatus
```
<<enumeration>>
TaskStatus
------------------
ToDo
InProgress
Done
```

#### TaskPriority
```
<<enumeration>>
TaskPriority
------------------
Low = 1
Medium = 2
High = 3
Critical = 4
```

## Sequence Diagram: Create Task Flow

```
User -> UI: SelectCreateTask()
UI -> TaskService: CreateTask(taskData)
TaskService -> TaskFactory: CreateTask(taskData)
TaskFactory -> Task: new Task()
TaskFactory --> TaskService: task
TaskService -> TaskRepository: Add(task)
TaskRepository -> FileManager: SaveToFile(tasks)
FileManager --> TaskRepository: success
TaskRepository --> TaskService: success
TaskService -> Logger: LogInfo("Task created")
TaskService --> UI: taskId
UI --> User: DisplaySuccess(taskId)
```

## Class Relationships

- Task **belongs to** Project (Many-to-One)
- User **has many** Tasks (One-to-Many)
- TaskRepository **manages** Task entities
- TaskService **uses** TaskRepository
- Logger **is used by** all services (Singleton)
- FileManager **is used by** all repositories

## SOLID Principles Applied

1. **Single Responsibility**: Each class has one reason to change
2. **Open/Closed**: Open for extension, closed for modification
3. **Liskov Substitution**: Repository implementations are interchangeable
4. **Interface Segregation**: Small, focused interfaces
5. **Dependency Inversion**: Depend on abstractions (IRepository)
