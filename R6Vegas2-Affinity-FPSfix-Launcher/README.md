# R6 Vegas 2 Affinity FPSfix Launcher

A Windows program to start TeknoR6Vegas2 with automatic CPU affinity settings and FPS limiter.

**Purpose:** Prevents/mitigates the infamous sound bug in multiplayer by limiting the game to a single CPU core and capping FPS.

## Features

- Starts FPSLimiter (if available)
- Starts TeknoR6Vegas2 Launcher
- Waits for the game process (R6Vegas2_Game.exe)
- Sets CPU affinity to CPU0
- Status output with timestamps

## Requirements

- Windows OS
- Administrator rights (for CPU affinity)
- No .NET installation required (self-contained)

## Building

```powershell
dotnet publish R6Vegas2Launcher.csproj -c Release /p:DebugType=None /p:DebugSymbols=false
```

Or simply run:
```
build.bat
```

The executable will be created at:
`build\R6Vegas2 Affinity FPSfix Launcher.exe`

## Usage

1. Copy `R6Vegas2 Affinity FPSfix Launcher.exe` to the same folder as `TeknoR6Vegas2.exe`
2. Optional: Place `fpslimiter32.exe` in the same folder
3. Run `R6Vegas2 Affinity FPSfix Launcher.exe` as Administrator

## Configuration

Default values can be adjusted in the code:

- `LauncherFileName`: Name of TeknoR6Vegas2.exe
- `LauncherArgs`: Arguments for the launcher (default: "1 99 0")
- `TargetProcessName`: Name of the game process (default: "R6Vegas2_Game")
- `AffinityMask`: CPU mask (default: 3 = CPU0 and CPU1)
- `TimeoutSeconds`: Timeout for process detection (default: 300s)
- `FPSLimiterExe`: Name of FPSLimiter file
- `FPSLimit`: FPS limit (default: 90)

## Exit Codes

- 0: Success
- 1: Launcher not found
- 2: Launcher could not be started
- 3: Game process not found (timeout)
- 4: CPU affinity could not be set
