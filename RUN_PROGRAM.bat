@echo off
title Subnet Calculator
if exist "EXE_OUTPUT\SubnetCalculator.exe" (
    start "" "EXE_OUTPUT\SubnetCalculator.exe"
) else (
    echo Building executable first...
    call BUILD_EXE.bat
)
