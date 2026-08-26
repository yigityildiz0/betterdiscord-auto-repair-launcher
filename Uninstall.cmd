@echo off
title BetterDiscord Auto Repair Launcher - Uninstall
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\uninstall.ps1"
if errorlevel 1 (pause & exit /b 1)
pause
