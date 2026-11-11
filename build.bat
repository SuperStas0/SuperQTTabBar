@echo off
setlocal
cd /d "%~dp0"
for %%a in (%*) do (
    echo x%%a| findstr /r /x "x-[cirnh][cirnh]*" >nul
    if errorlevel 1 (
        echo Unknown flag: %%a ^(see build.bat -h^)
        exit /b 1
    )
)
set "clean="
set "install="
set "release="
set "nobuild="
set "help="
set "flags=- %*"
if not "%flags:c=%"=="%flags%" set "clean=1"
if not "%flags:i=%"=="%flags%" set "install=1"
if not "%flags:r=%"=="%flags%" set "release=1"
if not "%flags:n=%"=="%flags%" set "nobuild=1"
if not "%flags:h=%"=="%flags%" set "help=1"
if defined help echo Usage: build.bat [-c] [-i] [-r] [-n] [-h]
if defined help echo   -c  clean: delete previous build output first
if defined help echo   -i  install: replace the dll in the GAC (asks for administrator rights, restarts Explorer)
if defined help echo   -r  release: package QTTabBar.dll, install.ps1, install.bat and sidebar.bat into release\QTTabBar.zip
if defined help echo   -n  nobuild: skip the build, reuse existing output (needs -i and/or -r, not with -c)
if defined help echo   -h  show this help
if defined help echo Build output: %~dp0bin\QTTabBar.dll
if defined help echo Install:      %windir%\Microsoft.NET\assembly\GAC_MSIL\QTTabBar\v4.0_1.0.0.0__78a0cde69b47ca25\QTTabBar.dll
if defined help echo Release:      %~dp0release
if defined help exit /b 0
if defined nobuild if defined clean (
    echo -n cannot be used with -c
    exit /b 1
)
if defined nobuild if not defined install if not defined release (
    echo -n needs -i and/or -r
    exit /b 1
)
if defined nobuild if not exist "bin\QTTabBar.dll" (
    echo -n needs an existing build: bin\QTTabBar.dll not found
    exit /b 1
)
if defined clean for %%d in (bin QTTabBar\bin QTTabBar\obj patcher\bin patcher\obj) do if exist "%%d" rmdir /s /q "%%d"
if not defined nobuild (
    dotnet build QTTabBar.sln -c Release -nologo
    if errorlevel 1 exit /b 1
    dotnet build patcher\Patcher.csproj -c Release -nologo
    if errorlevel 1 exit /b 1
    if not exist bin mkdir bin
    patcher\bin\Release\Patcher.exe original\QTTabBar.dll QTTabBar\bin\Release\QTTabBar.dll bin\QTTabBar.dll "%windir%\Microsoft.NET\assembly\GAC_MSIL\QTPluginLib\v4.0_1.0.0.0__78a0cde69b47ca25"
    if errorlevel 1 exit /b 1
)
if defined install (
    powershell -NoProfile -ExecutionPolicy Bypass -File install.ps1
    if errorlevel 1 exit /b 1
)
if defined release (
    powershell -NoProfile -Command "New-Item -ItemType Directory -Force release | Out-Null; Compress-Archive -Force -DestinationPath release\QTTabBar.zip -Path bin\QTTabBar.dll, install.ps1, install.bat, sidebar.bat"
    if errorlevel 1 exit /b 1
)
exit /b 0
