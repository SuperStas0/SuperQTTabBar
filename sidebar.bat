@echo off
setlocal
set "key=HKCR\Folder\shell\explore"
set "name=LaunchExplorerFlags"
if not "%~2"=="" (
    echo Only one flag is allowed ^(see sidebar.bat -h^)
    exit /b 1
)
if "%~1"=="" goto status
if "%~1"=="-d" goto disable
if "%~1"=="-e" goto enable
if "%~1"=="-h" goto help
echo Unknown flag: %~1 ^(see sidebar.bat -h^)
exit /b 1

:status
reg query "%key%" /v %name% >nul 2>&1
if errorlevel 1 (
    echo The explore verb does not force the navigation pane
) else (
    echo The explore verb forces the navigation pane ^(%name% is set^)
)
exit /b 0

:disable
reg query "%key%" /v %name% >nul 2>&1
if errorlevel 1 (
    echo Already disabled
    exit /b 0
)
reg delete "%key%" /v %name% /f >nul
if errorlevel 1 (
    echo Failed, run as administrator
    exit /b 1
)
echo Disabled
exit /b 0

:enable
reg add "%key%" /v %name% /t REG_DWORD /d 0x18 /f >nul
if errorlevel 1 (
    echo Failed, run as administrator
    exit /b 1
)
echo Enabled
exit /b 0

:help
echo Usage: sidebar.bat [-d] [-e] [-h]
echo   no flag  show whether the explore verb forces the navigation pane
echo   -d  disable: delete %name% from %key% ^(run as administrator^)
echo   -e  enable: set %name% to 0x18 again ^(run as administrator^)
echo   -h  show this help
exit /b 0
