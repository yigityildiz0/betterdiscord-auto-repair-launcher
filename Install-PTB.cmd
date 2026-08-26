@echo off
title BetterDiscord Auto Repair Launcher - Install PTB
powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\install.ps1" -Channel ptb
if errorlevel 1 (pause & exit /b 1)
pause
