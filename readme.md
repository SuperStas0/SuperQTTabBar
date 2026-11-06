# QTTabBar

Decompiled QTTabBar 2048 beta 2 with path-based tab color rules. Personal use.

## Setup

1. Put the dnSpy export in this folder (`QTTabBar.sln` in the root, project in `QTTabBar\`) and commit it as the clean decompile.
2. Apply the patch (run from the repo root):

```
powershell -ExecutionPolicy Bypass -File apply-patch.ps1
```

   Adds `TabColorRules.cs`, hooks `QTabControl.DrawTab` and `OnMouseDown`, and sets delay-signing with the original public key in the csproj. Safe to re-run.

3. Build:

```
build.bat
```

   Output: `bin\Release\...\QTTabBar.dll`. The printed name must end with `PublicKeyToken=78a0cde69b47ca25`.

## Deploy

Elevated PowerShell, from the repo root:

```powershell
$gac = "C:\Windows\Microsoft.NET\assembly\GAC_MSIL\QTTabBar\v4.0_1.0.0.0__78a0cde69b47ca25\QTTabBar.dll"; $src = (Get-ChildItem . -Recurse -Filter QTTabBar.dll | Where-Object { $_.FullName -like "*\bin\Release\*" } | Select-Object -First 1).FullName; taskkill /f /im explorer.exe; takeown /f $gac; icacls $gac /grant Administrators:F; Unblock-File $src; Move-Item $gac "$gac.old$(Get-Date -Format HHmmss)" -Force; Copy-Item $src $gac -Force; & "$env:windir\Microsoft.NET\Framework64\v4.0.30319\ngen.exe" uninstall "QTTabBar, Version=1.0.0.0, Culture=neutral, PublicKeyToken=78a0cde69b47ca25"; Get-FileHash $src,$gac | Select-Object Hash; Start-Process explorer.exe
```

## Usage

Ctrl+Shift+left-click on empty tab bar space opens the rules editor. Rules live in `%AppData%\QTTabBar\TabColorRules.txt` as `#RRGGBB|folder` lines.
