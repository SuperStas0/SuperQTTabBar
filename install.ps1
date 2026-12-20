param(
    [string]$Dll,
    [switch]$Deploy,
    [string]$Log
)

$ErrorActionPreference = "Stop"
$token = "78a0cde69b47ca25"
$gac = "$env:windir\Microsoft.NET\assembly\GAC_MSIL\QTTabBar\v4.0_1.0.0.0__$token\QTTabBar.dll"
$ngen = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\ngen.exe"
$folderView = "HKEY_CURRENT_USER\Software\Classes\Local Settings\Software\Microsoft\Windows\Shell\Bags\AllFolders\Shell"
$identity = "QTTabBar, Version=1.0.0.0, Culture=neutral, PublicKeyToken=$token"

function Find-Dll {
    $beside = Join-Path $PSScriptRoot "QTTabBar.dll"
    if (Test-Path $beside) {
        return $beside
    }
    $built = Join-Path $PSScriptRoot "bin\QTTabBar.dll"
    if (Test-Path $built) {
        return $built
    }
    throw "QTTabBar.dll not found. Run build.bat or put the dll next to this script."
}

if (!$Deploy) {
    if (!$Dll) {
        $Dll = Find-Dll
    }
    $Dll = (Resolve-Path $Dll).Path
    $name = [Reflection.AssemblyName]::GetAssemblyName($Dll).FullName
    if (!$name.EndsWith("PublicKeyToken=$token")) {
        throw "Unexpected assembly identity: $name"
    }
    if (!(Test-Path $gac)) {
        throw "QTTabBar is not installed in the GAC: $gac"
    }
    $Log = Join-Path $env:TEMP "QTTabBar-install.log"
    Remove-Item $Log -ErrorAction SilentlyContinue
    $argList = "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`" -Deploy -Dll `"$Dll`" -Log `"$Log`""
    [Microsoft.Win32.Registry]::SetValue($folderView, "FolderType", "NotSpecified")
    Start-Process powershell -Verb RunAs -Wait -ArgumentList $argList
    if (!(Get-Process explorer -ErrorAction SilentlyContinue)) {
        Start-Process explorer.exe
    }
    if (Test-Path $Log) {
        Get-Content $Log
        Remove-Item $Log
    }
    return
}

Start-Transcript -Path $Log -Force | Out-Null
try {
    taskkill /f /im explorer.exe | Out-Null
    takeown /f $gac | Out-Null
    icacls $gac /grant "*S-1-5-32-544:F" | Out-Null
    Unblock-File $Dll
    $backup = "$gac.old$(Get-Date -Format HHmmss)"
    Move-Item $gac $backup -Force
    try {
        Copy-Item $Dll $gac -Force
    }
    catch {
        Move-Item $backup $gac -Force
        throw
    }
    & $ngen uninstall $identity | Out-Null
    foreach ($tool in @($ngen, "$env:windir\Microsoft.NET\Framework\v4.0.30319\ngen.exe")) {
        if (Test-Path $tool) {
            & $tool install $identity /nologo | Out-Null
        }
    }
    Write-Host "Backup: $backup"
    Get-FileHash $Dll, $gac | Select-Object Hash, Path | Format-Table -AutoSize | Out-String | Write-Host
}
catch {
    Write-Host "FAILED: $($_.Exception.Message)"
}
finally {
    Stop-Transcript | Out-Null
}
