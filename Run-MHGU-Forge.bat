@echo off
setlocal EnableExtensions

rem MHGU Forge 6.2 RC23 - development-only build/test runner.
rem Uses a dedicated port so an older 5.8 RC process cannot be mistaken for this build.
rem The application itself is started with --no-browser; this script opens exactly one tab
rem only after the 6.2 RC23 health endpoint responds.

title MHGU Forge 6.2 RC23 - Development Test Runner
cd /d "%~dp0"

set "PROJECT=%~dp0MHGUForge.csproj"
set "APP_URL=http://127.0.0.1:5181"
set "HEALTH_URL=%APP_URL%/api/health"
set "EXPECTED_VERSION=6.2-rc23"

echo.
echo ==================================================
echo       MHGU FORGE 6.2 RC23 - BUILD TEST RUNNER
echo ==================================================
echo.

if not exist "%PROJECT%" (
    echo ERROR: MHGUForge.csproj was not found in:
    echo %~dp0
    goto :fail
)

where dotnet >nul 2>nul
if errorlevel 1 (
    echo ERROR: The .NET SDK is not installed or is not on PATH.
    goto :fail
)

dotnet --list-sdks | findstr /r /c:"^10\." >nul
if errorlevel 1 (
    echo ERROR: The .NET 10 SDK is required.
    goto :fail
)

rem Refuse to start a second copy on the dedicated 6.2 RC23 test port.
powershell -NoLogo -NoProfile -ExecutionPolicy Bypass -Command "$c=New-Object Net.Sockets.TcpClient; try { $a=$c.BeginConnect('127.0.0.1',5181,$null,$null); if ($a.AsyncWaitHandle.WaitOne(700) -and $c.Connected) { exit 1 } else { exit 0 } } catch { exit 0 } finally { $c.Close() }"
if errorlevel 1 (
    echo ERROR: Port 5181 is already in use.
    echo A 6.2 RC23 test instance may already be running.
    echo Close that test server before starting another copy.
    goto :fail
)

echo Source:  %PROJECT%
echo URL:     %APP_URL%
echo Version: %EXPECTED_VERSION%
echo.
echo Building and starting the current source project...
echo The server console will open separately. Keep it open while testing.
echo.

rem Run source directly. --no-browser prevents Program.cs from opening a second tab.
rem --keep-running prevents the development server from shutting down during idle testing.
start "MHGU Forge 6.2 RC23 - Test Server" /D "%~dp0" dotnet run --project "%PROJECT%" --no-launch-profile -- --urls "%APP_URL%" --no-browser --keep-running

 echo Waiting for the 6.2 RC23 health endpoint...
powershell -NoLogo -NoProfile -ExecutionPolicy Bypass -Command "$deadline=(Get-Date).AddMinutes(15); $ready=$false; while ((Get-Date) -lt $deadline) { try { $r=Invoke-RestMethod -Uri '%HEALTH_URL%' -TimeoutSec 2; if ($r.status -eq 'ok' -and $r.version -eq '%EXPECTED_VERSION%') { $ready=$true; break } } catch {}; Start-Sleep -Seconds 1 }; if ($ready) { Start-Process '%APP_URL%'; Write-Host 'Opened one browser tab for MHGU Forge 6.2 RC23.' -ForegroundColor Green; exit 0 } else { Write-Host 'ERROR: 6.2 RC23 did not become healthy within 15 minutes.' -ForegroundColor Red; Write-Host 'The launcher did not open a browser. Check the test-server console.'; exit 1 }"
if errorlevel 1 goto :fail

echo.
echo MHGU Forge 6.2 RC23 is ready at %APP_URL%
echo Only one browser tab was opened by this test runner.
echo Stop the server with Ctrl+C in its console window.
echo.
endlocal
exit /b 0

:fail
echo.
pause
endlocal
exit /b 1
