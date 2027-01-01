@echo off
setlocal
cd /d "%~dp0"
if exist "%~dp0AI Game Jam ARPG\AI Game Jam ARPG.exe" (
  start "" "%~dp0AI Game Jam ARPG\AI Game Jam ARPG.exe"
  exit /b 0
)
echo Could not find the game. Unzip the whole folder, then double-click this file again.
pause
exit /b 1
