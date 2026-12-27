@echo off
rem Double-click this after a new version is in Builds.
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0make.ps1" %*
set code=%errorlevel%
if "%~1"=="" pause
exit /b %code%
