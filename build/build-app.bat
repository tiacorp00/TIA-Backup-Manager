@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo.
echo Building TIA Backup.exe ...
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-app.ps1"
echo.
pause
