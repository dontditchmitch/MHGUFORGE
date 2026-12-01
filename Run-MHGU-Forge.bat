@echo off
setlocal
 title MHGU Forge Launcher
cd /d "%~dp0"

 echo ========================================
 echo            MHGU FORGE 5.28 RC1 LAUNCHER
 echo ========================================
 echo.

if exist "%~dp0MHGUForge.exe" (
    echo Starting the packaged MHGU Forge application...
    start "MHGU Forge Server" /D "%~dp0" cmd /k ""%~dp0MHGUForge.exe" --urls http://127.0.0.1:5180 --no-browser"
) else (
    where dotnet >nul 2>nul
    if errorlevel 1 (
        echo ERROR: .NET was not found.
        echo Install the .NET 10 SDK to run from source.
        echo https://dotnet.microsoft.com/download/dotnet/10.0
        echo.
        pause
        exit /b 1
    )
    dotnet --list-sdks | findstr /b "10." >nul
    if errorlevel 1 (
        echo ERROR: The .NET 10 SDK is required to run from source.
        echo Install the SDK from https://dotnet.microsoft.com/download/dotnet/10.0
        echo The .NET Runtime alone is not sufficient.
        echo.
        pause
        exit /b 1
    )
    echo Starting MHGU Forge from source...
    start "MHGU Forge Server" /D "%~dp0" cmd /k "dotnet run --no-launch-profile --urls http://127.0.0.1:5180 --no-browser"
)

echo Waiting for the server health check before opening your browser.
echo.

powershell -NoLogo -NoProfile -ExecutionPolicy Bypass -Command "$ready=$false; $until=(Get-Date).AddMinutes(15); while ((Get-Date) -lt $until) { try { $r=Invoke-WebRequest -UseBasicParsing -Uri 'http://127.0.0.1:5180/api/health' -TimeoutSec 2; if ($r.StatusCode -eq 200) { $ready=$true; break } } catch {}; Start-Sleep -Seconds 1 }; if ($ready) { Start-Process 'http://127.0.0.1:5180'; Write-Host 'MHGU Forge is ready.' -ForegroundColor Green; exit 0 } else { Write-Host 'ERROR: The server did not become ready within 15 minutes.' -ForegroundColor Red; Write-Host 'Check the MHGU Forge Server window for the actual error.'; exit 1 }"
if errorlevel 1 (
    echo.
    echo The server did not start. Read the error in the MHGU Forge Server window.
    echo Common causes: .NET 10 SDK missing, build error, or port 5180 already in use.
    echo.
    pause
    exit /b 1
)

echo.
echo MHGU Forge is running. Keep the server window open.
echo Close the server window or press Ctrl+C there to stop it.
echo.
endlocal
