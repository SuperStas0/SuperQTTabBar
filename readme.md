# QTTabBar

QTTabBar 2048 beta 2 with path-based tab color rules. Personal use.

## Features

- Everything in QTTabBar 2048 beta 2: Explorer tabs, tab groups, preview tips, folder drop-down menus, command bars.
- Path-based tab colors with a live editor.
- Installs the patched dll over the one in the GAC.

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

Flags combine, e.g. `build.bat -cir`. Output: `bin\QTTabBar.dll`.

## How it works

The decompiled source in `QTTabBar\` is where the patch is written. A dll compiled from it is not shipped: it behaved differently from the original (the first click after switching to Explorer was lost). Instead `patcher\` (Mono.Cecil) takes `original\QTTabBar.dll` and adds only the patch:

- the `TabColorRules` and `TabColorRulesForm` types, copied from the compiled source;
- the color hook in `QTabControl.DrawTab` and the editor hook in `QTabControl.OnMouseDown`, inserted into the original code.

Every other method keeps the original IL. The patcher stops with an error if the original dll does not match what it expects.

## Install

Run `install.bat` next to `QTTabBar.dll` (from a release zip), `install.ps1 -Dll <path>` for any dll, or `build.bat -i` in the repo. It asks for admin rights, restarts Explorer, replaces the dll in the GAC (old one is kept as `QTTabBar.dll.oldHHmmss`), regenerates the native image (`ngen uninstall`, then `ngen install`) and prints both hashes.

# License

MIT

GPL-3.0 (QTTabBar)

MIT (Mono.Cecil)
