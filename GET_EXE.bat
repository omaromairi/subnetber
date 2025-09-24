@echo off
title Getting Subnet Calculator EXE
echo.
echo ========================================
echo   Subnet Calculator - Omar Ghazal Omairi
echo   Inkluderer: Spil til Tore (Ænde Spil)
echo ========================================
echo.
echo This will create the executable file for you.
echo Includes the Duck Game for Tore!
echo.

REM Check if .NET is available
where dotnet >nul 2>nul
if %ERRORLEVEL% neq 0 (
    echo [!] .NET SDK not found on this computer.
    echo.
    echo You can still use the HTML version:
    echo 1. Double-click START.bat
    echo 2. Program opens in browser
    echo.
    echo Or ask the student to provide the EXE file.
    echo.
    pause
    exit /b 1
)

echo [✓] .NET SDK found
echo.
echo Building executable...
echo This may take a few minutes...
echo.

REM Create output directory
if not exist "EXE_OUTPUT" mkdir EXE_OUTPUT

REM Build the executable
dotnet publish --configuration Release --runtime win-x64 --self-contained true --output EXE_OUTPUT --property:PublishSingleFile=true --property:PublishTrimmed=true --property:EnableCompressionInSingleFile=true

if %ERRORLEVEL% neq 0 (
    echo.
    echo [!] Build failed!
    echo.
    echo You can still use the HTML version:
    echo 1. Double-click START.bat
    echo 2. Program opens in browser
    echo.
    pause
    exit /b 1
)

echo.
echo ========================================
echo   SUCCESS! EXE Created!
echo ========================================
echo.
echo Your executable is ready:
echo.
echo File: EXE_OUTPUT\SubnetCalculator.exe
echo Size: ~50MB (includes everything needed)
echo.
echo This EXE will work on ANY Windows PC:
echo - No .NET installation required
echo - No dependencies needed
echo - Just double-click and run!
echo.

REM Open the output folder
explorer EXE_OUTPUT

echo.
echo The EXE is ready to use!
echo Just double-click SubnetCalculator.exe to run the program.
echo.
pause
