@echo off
cd /d "%~dp0"
for %%f in (*.sln) do (
    dotnet build "%%f" -c Release
    if errorlevel 1 exit /b 1
)
powershell -NoProfile -Command "$f = Get-ChildItem -Path '%~dp0' -Recurse -Filter QTTabBar.dll | Where-Object { $_.FullName -like '*\bin\Release\*' } | Select-Object -First 1; if (!$f) { exit 1 }; $f.FullName; [Reflection.AssemblyName]::GetAssemblyName($f.FullName).FullName"
