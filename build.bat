@echo off
cd /d "%~dp0"
for %%f in (*.sln) do (
    dotnet build "%%f" -c Release
    if errorlevel 1 exit /b 1
)
powershell -NoProfile -Command "$f = Get-ChildItem -Path '%~dp0' -Recurse -Filter QTTabBar.dll | Where-Object { $_.FullName -like '*\bin\Release\*' } | Sort-Object LastWriteTime -Descending | Select-Object -First 1; if (!$f) { exit 1 }; $f.FullName; [Reflection.AssemblyName]::GetAssemblyName($f.FullName).FullName"
if errorlevel 1 exit /b 1
if /i "%~1"=="install" powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0install.ps1"
if /i "%~1"=="pack" powershell -NoProfile -Command "$f = Get-ChildItem -Path '%~dp0' -Recurse -Filter QTTabBar.dll | Where-Object { $_.FullName -like '*\bin\Release\*' } | Sort-Object LastWriteTime -Descending | Select-Object -First 1; New-Item -ItemType Directory -Force '%~dp0dist' | Out-Null; Compress-Archive -Force -DestinationPath '%~dp0dist\QTTabBar.zip' -Path $f.FullName, '%~dp0install.ps1', '%~dp0install.bat'; 'dist\QTTabBar.zip'"
