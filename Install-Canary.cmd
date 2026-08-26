@echo off
title BetterDiscord Auto Repair Launcher - Install Canary
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\install.ps1" -Channel canary
if errorlevel 1 (pause & exit /b 1)
pause
