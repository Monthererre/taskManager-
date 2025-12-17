@echo off
REM Build and Run Script for Task & Project Tracker
REM This script automates the build and run process

echo ============================================
echo   Task & Project Tracker - Build Script
echo ============================================
echo.

REM Check if .NET SDK is installed
echo Checking for .NET SDK...
dotnet --version >nul 2>&1
if errorlevel 1 (
    echo [ERROR] .NET SDK is not installed!
    echo.
    echo Please install .NET 8.0 SDK from:
    echo https://dotnet.microsoft.com/download
    echo.
    pause
    exit /b 1
)

echo [OK] .NET SDK found!
dotnet --version
echo.

REM Navigate to project directory
cd /d "%~dp0"

echo Restoring NuGet packages...
dotnet restore
if errorlevel 1 (
    echo [ERROR] Package restore failed!
    pause
    exit /b 1
)
echo [OK] Packages restored
echo.

echo Building project...
dotnet build
if errorlevel 1 (
    echo [ERROR] Build failed!
    pause
    exit /b 1
)
echo [OK] Build successful
echo.

echo Starting application...
echo ============================================
echo.
dotnet run

echo.
echo ============================================
echo Application closed.
pause
