@echo off
title Building Subnet Calculator EXE
echo.
echo Building Subnet Calculator executable...
echo.

REM Create output directory
if not exist "EXE_OUTPUT" mkdir EXE_OUTPUT

REM Build the executable
dotnet publish --configuration Release --runtime win-x64 --self-contained true --output EXE_OUTPUT --property:PublishSingleFile=true --property:PublishTrimmed=true --property:EnableCompressionInSingleFile=true

if %ERRORLEVEL% neq 0 (
    echo.
    echo ERROR: Build failed!
    echo Make sure .NET 6.0 SDK is installed.
    pause
    exit /b 1
)

echo.
echo ========================================
echo   BUILD SUCCESSFUL!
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
echo The EXE is ready to distribute!
echo Just copy SubnetCalculator.exe to any Windows PC and run it.
echo.
pause
