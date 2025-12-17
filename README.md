# Task & Project Tracker System

## Overview
A console-based Task and Project Tracking System designed for small teams to organize their work efficiently.

## Features
- ✅ Create and manage tasks with unique IDs, due dates, priorities, and assignees
- ✅ Update task statuses (To-Do, In Progress, Done)
- ✅ Search tasks by ID, name, or assignee
- ✅ Sort tasks by priority, deadline, or status
- ✅ Persistent data storage using JSON files
- ✅ Export reports highlighting overdue and upcoming tasks
- ✅ Comprehensive logging system for auditing

## Technical Highlights
- **OOP Principles**: Encapsulation, Inheritance, Polymorphism, Abstraction
- **Design Patterns**: Repository Pattern, Singleton Pattern, Factory Pattern
- **Data Structures**: Generic collections, custom sorting algorithms
- **Exception Handling**: Custom exceptions with proper error management
- **File I/O**: JSON serialization for data persistence
- **Testing**: Unit tests with xUnit framework

## Project Structure
```
TaskProjectTracker/
├── Models/              # Domain models (Task, Project, User)
├── Enums/              # Enumerations (TaskStatus, TaskPriority)
├── Repositories/       # Data access layer (Repository Pattern)
├── Services/           # Business logic layer
├── Utilities/          # Helper classes (Logger, FileManager)
├── Exceptions/         # Custom exception classes
├── UI/                 # Console user interface
├── Data/               # JSON data files (generated at runtime)
└── Logs/               # Application logs (generated at runtime)
```

## How to Run
1. Ensure .NET 8.0 SDK is installed
2. Navigate to project directory
3. Run: `dotnet restore`
4. Run: `dotnet build`
5. Run: `dotnet run`

## Design Patterns Used
1. **Repository Pattern**: Abstracts data access logic
2. **Singleton Pattern**: Logger instance management
3. **Factory Pattern**: Task and Report creation

## Author
Developed as part of CET2007 Software Engineering Module
