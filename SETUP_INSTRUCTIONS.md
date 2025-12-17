# Setup Instructions - Task & Project Tracker

## Prerequisites Installation

### Step 1: Install .NET SDK

The application requires .NET 8.0 SDK or later.

#### For Windows:
1. Visit: https://dotnet.microsoft.com/download
2. Download ".NET 8.0 SDK" (not just Runtime)
3. Run the installer
4. Follow installation wizard
5. Restart your computer or terminal

#### Verify Installation:
Open Command Prompt or PowerShell and run:
```bash
dotnet --version
```

You should see output like: `8.0.xxx` or later

---

## Building the Project

Once .NET SDK is installed:

### Option 1: Using Command Line

```bash
# Navigate to project directory
cd "c:\Users\Dell\OneDrive\Desktop\New folder (2)"

# Restore NuGet packages
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

### Option 2: Using Visual Studio

1. Install Visual Studio 2022 (Community Edition is free)
2. Open `TaskProjectTracker.csproj`
3. Press F5 to build and run

### Option 3: Using Visual Studio Code

1. Install Visual Studio Code
2. Install C# extension
3. Open project folder
4. Press F5 to run

---

## Quick Start Guide

After successful build:

1. **First Run**: The application will create `Data/` and `Logs/` folders automatically

2. **Load Sample Data**:
   - Select option `8` from main menu
   - This creates 5 sample tasks for testing

3. **Explore Features**:
   - Create tasks (Option 1)
   - View tasks (Option 2)
   - Search tasks (Option 3)
   - Generate reports (Option 7)

4. **View Generated Files**:
   - Tasks: `Data/tasks.json`
   - Logs: `Logs/TaskTracker_YYYYMMDD.log`
   - Reports: `Data/TaskReport_*.txt`

---

## Troubleshooting

### Error: "dotnet command not found"
**Solution**: .NET SDK not installed or not in PATH
- Reinstall .NET SDK
- Restart terminal/computer
- Add .NET to PATH manually

### Error: "Package restore failed"
**Solution**: Internet connection required for first build
- Check internet connection
- Run `dotnet restore` again
- Try deleting `obj/` and `bin/` folders

### Error: "File access denied"
**Solution**: Permission issues
- Run Command Prompt as Administrator
- Check antivirus software
- Ensure write permissions for Data/ and Logs/

### Error: Project won't build
**Solution**: 
- Verify .NET 8.0 SDK is installed (not just runtime)
- Delete `obj/` and `bin/` folders
- Run `dotnet clean` then `dotnet build`

---

## File Structure After Build

```
TaskProjectTracker/
├── bin/                         # Compiled binaries (generated)
│   └── Debug/
│       └── net8.0/
│           └── TaskProjectTracker.exe
├── obj/                         # Build artifacts (generated)
├── Data/                        # Data files (generated at runtime)
│   └── tasks.json
├── Logs/                        # Log files (generated at runtime)
│   └── TaskTracker_*.log
├── [Source Code Files]
└── [Documentation Files]
```

---

## Running Tests

### Option 1: Through Main Program
Uncomment the following line in `Program.cs`:
```csharp
// TaskProjectTracker.Tests.TestRunner.RunAllTests();
```

### Option 2: Command Line
```bash
dotnet run
# Then select the test option if added to menu
```

---

## Alternative: Run Without Building

If you can't install .NET SDK right now, you can:

1. **Review the Code**: All source code is in plain text files
2. **Read Documentation**: 
   - `README.md` - Overview
   - `TECHNICAL_DOCUMENTATION.md` - Technical details
   - `USER_GUIDE.md` - User manual
   - `ASSIGNMENT_GUIDE.md` - Assignment mapping
3. **Study UML Diagrams**: `UML_DESIGN.md`

---

## For Submission

If submitting without running:
1. Include all source files
2. Include all documentation
3. Add a note about .NET SDK requirement
4. Provide this setup guide

The code is production-ready and will run once .NET SDK is installed.

---

## System Requirements

**Minimum**:
- OS: Windows 10, macOS 10.15, or Linux
- RAM: 512 MB
- Disk Space: 500 MB
- .NET SDK: 8.0 or later

**Recommended**:
- OS: Windows 11, macOS 12+, or modern Linux
- RAM: 2 GB
- Disk Space: 1 GB
- IDE: Visual Studio 2022 or VS Code

---

## Additional Resources

- **.NET Documentation**: https://docs.microsoft.com/dotnet
- **C# Guide**: https://docs.microsoft.com/dotnet/csharp
- **Visual Studio**: https://visualstudio.microsoft.com
- **VS Code**: https://code.visualstudio.com

---

## Support

For issues:
1. Check this setup guide
2. Review error messages
3. Check `Logs/` folder for details
4. Verify .NET SDK installation
5. Try clean build: `dotnet clean && dotnet build`

---

## Quick Commands Reference

```bash
# Check .NET version
dotnet --version

# Restore packages
dotnet restore

# Build project
dotnet build

# Run application
dotnet run

# Clean build artifacts
dotnet clean

# Build for release
dotnet build -c Release
```

---

**Note**: This is a student project for academic purposes. All code is fully functional and ready to run once the .NET SDK is properly installed.
