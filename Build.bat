@echo off
setlocal
pushd "%~dp0"
set "GAME="
set /p "GAME=SPT game root (e.g. C:\Games\SPT): "
if not defined GAME goto missing
if not exist "%GAME%\SPT_Runtime\SPT_Data\" goto missing
if not exist "%GAME%\BepInEx\interop\Assembly-CSharp.dll" goto missing
if not exist "%GAME%\BepInEx\interop\BSG.GameSettings.dll" goto missing
if not exist "%GAME%\BepInEx\plugins\sptushonka\SPTushonka.Reflection.dll" goto missing
where dotnet >nul 2>&1
if errorlevel 1 goto missing
set "DLL=bin\Release\net10.0\Dasuantou.FOVUnlocker.dll"
set "DEST=%GAME%\BepInEx\plugins\Dasuantou.FOVUnlocker"
dotnet build Dasuantou.FOVUnlocker.csproj -c Release -t:Rebuild "-p:GameDir=%GAME%" --configfile NuGet.Config
if errorlevel 1 goto fail
if not exist "%DLL%" goto fail
echo BUILD OK. Close the game before installing. Server can remain running.
choice /c YN /n /m "Install V1.0.0 into the test game now? [Y/N] "
if errorlevel 2 goto end
if not errorlevel 1 goto end
tasklist /FI "IMAGENAME eq EscapeFromTarkov.exe" /NH | find /I "EscapeFromTarkov.exe" >nul
if not errorlevel 1 goto running
if not exist "%DEST%\" mkdir "%DEST%"
if not exist "%DEST%\" goto installfail
if exist "%DEST%\Dasuantou.FOVUnlocker.dll" (
    if not exist "backup\" mkdir "backup"
    if not exist "backup\Dasuantou.FOVUnlocker.previous.dll" (
        copy /Y "%DEST%\Dasuantou.FOVUnlocker.dll" "backup\Dasuantou.FOVUnlocker.previous.dll" >nul
        if errorlevel 1 goto installfail
    )
)
copy /Y "%DLL%" "%DEST%\Dasuantou.FOVUnlocker.dll" >nul
if errorlevel 1 goto installfail
fc /b "%DLL%" "%DEST%\Dasuantou.FOVUnlocker.dll" >nul
if errorlevel 1 goto installfail
echo INSTALL OK: "%DEST%\Dasuantou.FOVUnlocker.dll"
echo Previous DLL, if any, is backed up outside the game under backup\.
goto end
:running
echo Close EscapeFromTarkov.exe first, then rerun this script.
goto end
:missing
echo Missing game references or .NET SDK. Check the path.
goto end
:fail
echo BUILD FAILED. No files installed. Send the compiler errors.
goto end
:installfail
echo INSTALL FAILED. Check file permissions and backup before launching.
:end
popd
pause
