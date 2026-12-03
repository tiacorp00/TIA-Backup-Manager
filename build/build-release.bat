@echo off
chcp 65001 >nul
cd /d "%~dp0"
echo.
echo Building TIA Backup releases...
echo.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0build-release.ps1"
echo.
pause
