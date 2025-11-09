@echo off
echo Building R6Vegas2 Affinity FPSfix Launcher...
dotnet publish R6Vegas2Launcher.csproj -c Release /p:DebugType=None /p:DebugSymbols=false

if %ERRORLEVEL% EQU 0 (
    echo.
    echo Build successful!
    echo Output: build\R6Vegas2 Affinity FPSfix Launcher.exe
    echo.
    echo Cleaning up bin and obj directories...
    if exist bin rmdir /s /q bin
    if exist obj rmdir /s /q obj
    echo Cleanup complete!
    echo.
    pause
) else (
    echo.
    echo Build failed!
    echo.
    pause
)
