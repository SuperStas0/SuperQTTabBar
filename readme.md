# QTTabBar

QTTabBar 2048 beta 2 rebuilt from decompiled source, with path-based tab color rules. Personal use.

## Changes from the original

- `QTTabBar\TabColorRules.cs`: rule storage, lookup and the editor window.
- `QTTabBar\QTabControl.cs`: rule colors in `DrawTab`; Ctrl+Shift+left-click on empty tab bar space opens the editor in `OnMouseDown`.
- Everything else only repairs decompiler output so it compiles.

Rules live in `%AppData%\QTTabBar\TabColorRules.txt` as `#RRGGBB|folder` lines. The most specific rule wins; a real tab group color wins over a rule.

## Build

```
build.bat
```

Prints the dll path and identity; the identity must end with `PublicKeyToken=78a0cde69b47ca25` (delay-signed with the original public key in `QTTabBar.pub`).

- `build.bat install`: build, then install.
- `build.bat pack`: build, then write `dist\QTTabBar.zip` (dll, `install.ps1`, `install.bat`) for releases.

## Install

QTTabBar must already be installed. Run `install.bat` next to `QTTabBar.dll` (from a release zip) or `build.bat install` in the repo. It asks for admin rights, restarts Explorer, replaces the dll in the GAC (old one is kept as `QTTabBar.dll.oldHHmmss`), runs `ngen uninstall` and prints both hashes.
