# QTTabBar

QTTabBar 2048 beta 2 rebuilt from decompiled source, with path-based tab color rules. Personal use.

## Features

- Everything in QTTabBar 2048 beta 2: Explorer tabs, tab groups, preview tips, folder drop-down menus, command bars.
- Path-based tab colors with a live editor.
- Builds from source and replaces the installed dll.

## Coloring rules

Tabs are colored by folder. Rules live in `%AppData%\QTTabBar\TabColorRules.txt`, one `#RRGGBB|folder` per line:

```
#FF0000|C:\home
#0000FF|%USERPROFILE%
```

- A rule applies to the folder and everything below it.
- The most specific folder wins; a real tab group color wins over a rule.
- Environment variables are expanded.
- Changes apply within a second, no restart.
- Ctrl+Shift+left-click on empty tab bar space opens the editor.

## Stall log

Optional debugging aid. Create `%AppData%\QTTabBar\stallwatch.txt` (any content) and restart Explorer. `QTTabBarStalls.log` on the Desktop then records activation and focus messages with their results, foreground window changes and left button state, plus the managed stack of the UI thread when a window stops responding or no window is in the foreground for 300 ms. Delete the marker file to turn it off.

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

Run `install.bat` next to `QTTabBar.dll` (from a release zip) or `build.bat -i` in the repo. It asks for admin rights, restarts Explorer, replaces the dll in the GAC (old one is kept as `QTTabBar.dll.oldHHmmss`), regenerates the native image (`ngen uninstall`, then `ngen install`) and prints both hashes.

# License

MIT

GPL-3.0 (QTTabBar)
