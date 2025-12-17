# User Guide - Task & Project Tracker

## Quick Start Guide

### Installation & Setup

1. **Prerequisites**
   - .NET 8.0 SDK or later
   - Windows, macOS, or Linux
   - Terminal/Command Prompt

2. **Installation Steps**
   ```bash
   # Navigate to project directory
   cd "c:\Users\Dell\OneDrive\Desktop\New folder (2)"
   
   # Restore dependencies
   dotnet restore
   
   # Build the project
   dotnet build
   
   # Run the application
   dotnet run
   ```

3. **First Launch**
   - The application will create `Data/` and `Logs/` folders automatically
   - Sample data can be loaded from the main menu

---

## Main Menu Options

### 1. Create New Task
Creates a new task with full details.

**Steps**:
1. Enter task name (required, max 100 characters)
2. Enter description (optional)
3. Set due date (format: yyyy-mm-dd)
4. Select priority:
   - `1` = Low
   - `2` = Medium
   - `3` = High
   - `4` = Critical
5. Enter assignee name (required)
6. Enter project ID (optional)

**Example**:
```
Task Name: Implement user authentication
Description: Add login and registration functionality
Due Date: 2024-12-25
Select Priority: 3
Assigned To: John Doe
Project ID: [Enter to skip]
```

**Result**: Task created with unique ID (e.g., `TSK-20241217140530-A3F2`)

---

### 2. View All Tasks
Displays all tasks with sorting options.

**Sort Options**:
1. **Priority** (High to Low) - Shows critical tasks first
2. **Due Date** (Earliest first) - Shows urgent tasks first
3. **Status** (To-Do → In Progress → Done)
4. **Name** (Alphabetical A-Z)

**Display Format**:
```
✓ [TSK-20241217140530-A3F2] Implement authentication [OVERDUE]
   Priority: High | Status: InProgress | Due: 2024-12-20 | Assignee: John Doe
```

**Legend**:
- `✓` = Done
- `▶` = In Progress
- `○` = To-Do
- `[OVERDUE]` = Past due date
- `[DUE SOON]` = Due within 3 days
- Red text = Critical priority
- Yellow text = High priority

---

### 3. Search Tasks
Search tasks by multiple criteria.

**Search Types**:

#### A. By Name/Description
- Enter any keyword
- Case-insensitive
- Searches both name and description fields
- Partial matches included

**Example**: Search "auth" finds "Implement authentication"

#### B. By Status
Options:
- `0` = To-Do
- `1` = In Progress
- `2` = Done

**Use Case**: Find all completed tasks

#### C. By Priority
Options:
- `1` = Low
- `2` = Medium
- `3` = High
- `4` = Critical

**Use Case**: View all critical priority tasks

#### D. By Assignee
- Enter name or partial name
- Case-insensitive

**Example**: Search "john" finds tasks assigned to "John Doe"

#### E. By Task ID
- Enter exact task ID
- Returns single task details

**Use Case**: Quick lookup of specific task

---

### 4. Update Task
Modify existing task properties.

**Update Options**:
1. Task Name
2. Description
3. Due Date
4. Priority
5. Status
6. Assignee

**Important Notes**:
- ⚠️ Cannot change Done → To-Do (business rule)
- All changes are logged
- Last Modified timestamp updates automatically

**Example Workflow**:
```
Enter Task ID: TSK-20241217140530-A3F2
[Current details displayed]

What would you like to update?
Select option: 5 (Status)

New Status:
  0. To-Do
  1. In Progress
  2. Done
Select new status: 2

✓ Task updated successfully!
```

---

### 5. Delete Task
Permanently removes a task.

**Steps**:
1. Enter task ID
2. Review task details
3. Confirm deletion (y/n)

**Warning**: This action cannot be undone!

**Best Practice**: Export reports before deleting important tasks

---

### 6. View Statistics
Shows comprehensive task statistics and quick views.

**Statistics Displayed**:
- Total Tasks
- To-Do count
- In Progress count
- Done count
- Overdue count
- High Priority count
- Critical count

**Quick Views**:
1. **Overdue Tasks** - All tasks past due date (excluding Done)
2. **Upcoming Tasks** - Tasks due in next 7 days
3. **Critical Tasks** - All critical priority tasks

**Example Output**:
```
=== Task Statistics ===
Total Tasks: 25
To-Do: 10
In Progress: 8
Done: 7
Overdue: 3
High Priority: 5
Critical: 2
=======================
```

---

### 7. Generate Reports
Create detailed reports for analysis.

**Report Types**:

#### A. Full Task Report
Comprehensive overview including:
- Overall statistics
- Overdue tasks (sorted by priority)
- Upcoming tasks (sorted by due date)
- Critical priority tasks
- System health summary

**Best For**: Weekly/monthly reviews, stakeholder updates

#### B. Priority Report
Tasks grouped by priority level:
- Critical Priority (4)
- High Priority (3)
- Medium Priority (2)
- Low Priority (1)

Each section shows:
- Task count
- Tasks sorted by due date
- Status and assignee

**Best For**: Resource allocation, prioritization meetings

#### C. Status Report
Tasks grouped by status:
- To-Do
- In Progress
- Done

Each section shows:
- Task count
- Tasks sorted by priority
- Due date and assignee

**Best For**: Stand-up meetings, progress tracking

#### D. Export All Reports
Generates all three reports and saves to a timestamped file.

**File Location**: `Data/TaskReport_YYYYMMDD_HHMMSS.txt`

**Example Filename**: `TaskReport_20241217_143045.txt`

---

### 8. Load Sample Data
Creates 5 demonstration tasks.

**Sample Tasks Include**:
- High priority task
- Critical priority task
- Medium priority task
- Low priority task
- Overdue task (for testing)

**Use Cases**:
- Learning the system
- Testing features
- Demonstrations
- Training new users

**Note**: Can be loaded multiple times (creates unique IDs)

---

### 9. Exit
Safely closes the application.

**On Exit**:
- Saves all pending changes
- Closes log file
- Displays farewell message

**Data Safety**: All data is auto-saved throughout usage

---

## Task Properties Explained

### Task ID
- **Format**: `TSK-YYYYMMDDHHMMSS-XXXX`
- **Example**: `TSK-20241217143045-A3F2`
- **Components**:
  - `TSK` = Task identifier
  - `YYYYMMDDHHMMSS` = Creation timestamp
  - `XXXX` = Random unique suffix
- **Uniqueness**: Guaranteed unique across all tasks
- **Purpose**: Primary identifier for all operations

### Task Name
- **Required**: Yes
- **Max Length**: 100 characters
- **Validation**: Cannot be empty
- **Searchable**: Yes
- **Purpose**: Brief task description

### Description
- **Required**: No
- **Max Length**: Unlimited
- **Default**: Empty string
- **Searchable**: Yes
- **Purpose**: Detailed task information

### Due Date
- **Format**: `yyyy-mm-dd` or `yyyy-mm-dd HH:mm`
- **Validation**: Must be valid date
- **Comparison**: Used for overdue/upcoming detection
- **Timezone**: Local system time

### Priority
Four levels of urgency:

| Level | Value | Color | Use Case |
|-------|-------|-------|----------|
| Low | 1 | White | Future improvements |
| Medium | 2 | White | Regular tasks |
| High | 3 | Yellow | Important deadlines |
| Critical | 4 | Red | Urgent/blocking issues |

### Status
Task lifecycle states:

| Status | Value | Symbol | Description |
|--------|-------|--------|-------------|
| To-Do | 0 | ○ | Not started |
| In Progress | 1 | ▶ | Currently working |
| Done | 2 | ✓ | Completed |

**Valid Transitions**:
- To-Do → In Progress ✅
- To-Do → Done ✅
- In Progress → Done ✅
- In Progress → To-Do ✅
- Done → To-Do ❌ (Not allowed)
- Done → In Progress ❌ (Not allowed)

### Assignee
- **Required**: Yes
- **Format**: Free text
- **Example**: "John Doe", "Team Lead", "john.doe@email.com"
- **Searchable**: Yes
- **Purpose**: Identifies responsible person

### Project ID
- **Required**: No
- **Format**: Free text (typically `PRJ-*` format)
- **Purpose**: Groups related tasks
- **Future Use**: Can link to Project entities

### Timestamps

#### Created Date
- Auto-generated on task creation
- Never changes
- Used for: Historical tracking, reporting

#### Last Modified
- Auto-updated on any property change
- Used for: Audit trail, change tracking

---

## Best Practices

### Task Management

1. **Use Descriptive Names**
   - ✅ Good: "Implement user authentication module"
   - ❌ Bad: "Task 1"

2. **Set Realistic Deadlines**
   - Add buffer time for unexpected issues
   - Consider dependencies

3. **Use Priority Wisely**
   - Reserve Critical for truly urgent items
   - Most tasks should be Medium
   - Don't make everything High priority

4. **Update Status Regularly**
   - Move to In Progress when starting work
   - Mark Done immediately upon completion

5. **Add Detailed Descriptions**
   - Include acceptance criteria
   - List dependencies
   - Add relevant links/references

### Search & Filter

1. **Quick Daily View**
   - View All Tasks → Sort by Due Date
   - Shows today's and upcoming tasks first

2. **Focus on Your Work**
   - Search by Assignee → Your name
   - View only your assigned tasks

3. **Priority Management**
   - View Statistics → Critical Tasks
   - Address critical items first

4. **Weekly Planning**
   - View Statistics → Upcoming Tasks
   - Plan next 7 days

### Reporting

1. **Regular Reports**
   - Generate Full Report weekly
   - Export for stakeholder review

2. **Team Stand-ups**
   - Use Status Report
   - Shows progress across all tasks

3. **Resource Planning**
   - Use Priority Report
   - Allocate team members to high-priority items

4. **Archive Important Reports**
   - Export before major changes
   - Keep historical records

---

## Keyboard Shortcuts & Tips

### Input Tips
- **Cancel Input**: Currently requires restart (future: add Cancel option)
- **Date Format**: Use `2024-12-25` or `12/25/2024`
- **Empty Optional Fields**: Just press Enter to skip

### Navigation
- Use number keys for menu selection
- Menus loop back to main menu after each operation

### Efficiency Tips
1. **Batch Operations**: Group similar tasks when creating
2. **Use Sample Data**: Load samples to learn features
3. **Regular Exports**: Export reports before major changes
4. **Search Shortcuts**: Remember your task IDs for quick access

---

## Data Management

### Backup
**Location**: `Data/tasks.json`

**Manual Backup**:
```bash
# Copy tasks.json to backup location
copy "Data\tasks.json" "Backups\tasks_backup_YYYYMMDD.json"
```

**Automatic Backups**: Currently not implemented
**Recommendation**: Regular manual backups before major changes

### Data Recovery
If data is corrupted:
1. Close application
2. Restore from backup
3. Replace `Data/tasks.json`
4. Restart application

### Data Migration
To transfer data between systems:
1. Copy entire `Data/` folder
2. Place in new installation directory
3. Run application

---

## Troubleshooting

### Common Issues

#### "Task not found"
- **Cause**: Incorrect Task ID
- **Solution**: Use Search to find correct ID

#### "Cannot move completed task to To-Do"
- **Cause**: Business rule prevents Done → To-Do
- **Solution**: Create new task instead

#### "File access denied"
- **Cause**: Permission issues
- **Solution**: Run with appropriate permissions

#### Data not saving
- **Check**: `Data/` folder exists
- **Check**: Write permissions
- **Check**: Disk space

### Log Files
**Location**: `Logs/TaskTracker_YYYYMMDD.log`

**What's Logged**:
- All task operations (create, update, delete)
- File I/O operations
- Errors and warnings
- Application start/stop

**Viewing Logs**:
```bash
notepad Logs\TaskTracker_20241217.log
```

---

## Performance Notes

### Recommended Limits
- **Tasks**: Up to 10,000 tasks
- **File Size**: JSON file up to 50MB
- **Search**: Sub-second for <1000 tasks

### If Performance Degrades
1. Archive old completed tasks
2. Split into multiple JSON files by project
3. Consider database migration for >10,000 tasks

---

## Support & Resources

### Documentation Files
- `README.md` - Quick overview
- `TECHNICAL_DOCUMENTATION.md` - Architecture details
- `UML_DESIGN.md` - Design diagrams
- `USER_GUIDE.md` - This file

### For Developers
- Review `TECHNICAL_DOCUMENTATION.md`
- Study design patterns in code
- Run unit tests: `Tests/TestRunner.cs`

### For Users
- Start with Load Sample Data (Option 8)
- Practice with sample tasks
- Export reports to learn report formats
- Review this guide as needed

---

## Frequently Asked Questions (FAQ)

**Q: Can multiple users use the system simultaneously?**
A: No, current version is single-user with file-based storage.

**Q: Can I undo a delete?**
A: No, deletions are permanent. Always export reports before deleting.

**Q: How do I bulk import tasks?**
A: Manually edit `Data/tasks.json` (advanced users only)

**Q: Can I attach files to tasks?**
A: Not in current version. Add file paths in description field.

**Q: Is there a mobile app?**
A: No, console application only.

**Q: Can I customize priority levels?**
A: No, priority levels are fixed (Low, Medium, High, Critical).

**Q: How long are logs kept?**
A: 30 days by default (configurable in Logger.cs)

**Q: Can I change the Task ID format?**
A: Yes, modify `GenerateTaskId()` in `Models/TaskItem.cs`

---

## Glossary

- **Task**: A unit of work to be completed
- **Priority**: Importance level (Low/Medium/High/Critical)
- **Status**: Current state (To-Do/In Progress/Done)
- **Assignee**: Person responsible for the task
- **Overdue**: Past due date and not completed
- **Due Soon**: Due within next 3 days
- **Repository**: Data access layer component
- **Service**: Business logic layer component

---

## Version History

### Version 1.0 (Current)
- Initial release
- Core task management features
- File-based persistence
- Reporting capabilities
- Unit tests

### Planned Features (Future Versions)
- Database integration
- Web interface
- Multi-user support
- Email notifications
- Task attachments
- Subtasks/checklists
- Time tracking
- Calendar integration

---

## Contact & Feedback

This application was developed as part of the CET2007 Software Engineering module.

For educational purposes and demonstration of:
- OOP principles
- Design patterns
- Algorithms
- Exception handling
- File I/O
- Testing practices

---

**Thank you for using Task & Project Tracker!**

Remember to regularly save reports and back up your data.
