# QTTabBar

QTTabBar 2048 beta 2 rebuilt from decompiled source, with path-based tab color rules. Personal use.

## Changes from the original

- `QTTabBar\TabColorRules.cs`: rule storage, lookup and the editor window.
- `QTTabBar\QTabControl.cs`: rule colors in `DrawTab`; Ctrl+Shift+left-click on empty tab bar space opens the editor in `OnMouseDown`.
- `QTTabBar\QTTabBar.csproj`: SDK-style, compiles the WPF XAML (`preview\mediapreviewcontrol.xaml`).
- `QTTabBar\MediaPreviewControl.cs`: partial class, generated XAML code removed.
- Everything else only repairs decompiler output so it compiles.

Rules live in `%AppData%\QTTabBar\TabColorRules.txt` as `#RRGGBB|folder` lines. The most specific rule wins; a real tab group color wins over a rule.

## Build

Requires the .NET SDK and an installed QTTabBar (`QTPluginLib` is referenced from the GAC). The dll is delay-signed with the original public key in `QTTabBar.pub`.

```
build.bat [-c] [-i] [-r] [-h]
```

| Flag | Action |
| --- | --- |
| `-c` | clean: delete previous build output first |
| `-i` | install: replace the dll in the GAC |
| `-r` | release: package the build into `release\QTTabBar.zip` |
| `-h` | show help |

Flags combine, e.g. `build.bat -cir`. Output: `QTTabBar\bin\Release\QTTabBar.dll`.

## Install

Run `install.bat` next to `QTTabBar.dll` (from a release zip) or `build.bat -i` in the repo. It asks for admin rights, restarts Explorer, replaces the dll in the GAC (old one is kept as `QTTabBar.dll.oldHHmmss`), runs `ngen uninstall` and prints both hashes.

# License

MIT
