# QTTabBar

QTTabBar 2048 beta 2 with path-based tab colors and a live rule editor.

# Installation
Requires QTTabBar 2048 beta 2 installed.

1. Download `QTTabBar.zip` from releases and extract it.
2. Run `install.bat`. It asks for administrator rights, restarts Explorer, replaces `QTTabBar.dll` in the GAC, regenerates the native image and prints the hashes of both files.

The replaced file is kept as `QTTabBar.dll.oldHHmmss`. To install another dll, run `install.ps1 -Dll <path>`.

# Usage
| Input | Action |
| --- | --- |
| `Ctrl+Shift+Left click` on empty tab bar space | Open the tab color editor |

# Color rules
Rules are stored in `%AppData%\QTTabBar\TabColorRules.txt`, one `#RRGGBB|folder` per line:

```
#FF0000|C:\home
#0000FF|%USERPROFILE%
```

- A rule applies to the folder and everything below it.
- The most specific folder wins; a real tab group color wins over a rule.
- Environment variables are expanded.
- Changes apply within a second, no restart.

# Patching
`QTTabBar\` is the decompiled source, used to write and compile the patch. The dll compiled from it is not shipped, because it lost the first click after switching to Explorer. `patcher\` (Mono.Cecil) takes `original\QTTabBar.dll` and adds only:

- the `TabColorRules` and `TabColorRulesForm` types, copied from the compiled source;
- the color hook in `QTabControl.DrawTab` and the editor hook in `QTabControl.OnMouseDown`, inserted into the original code.

Every other method keeps the original IL. The patcher stops with an error if the original dll does not match what it expects. `QTTabBar.pub` is the original public key (token `78a0cde69b47ca25`) used to delay-sign the compiled source.

# Building
Requirements:
- .NET SDK
- QTTabBar 2048 beta 2 installed (`QTPluginLib` is referenced from the GAC)
- Windows PowerShell (for `-i` and `-r`)

Run `build.bat [-c] [-i] [-r] [-n] [-h]`. Flags combine in any order, e.g. `build.bat -cir`.

| Flag | Action |
| --- | --- |
| `-c` | Clean: delete previous build output first |
| `-i` | Install: replace the dll in the GAC (asks for administrator rights, restarts Explorer) |
| `-r` | Release: package `QTTabBar.dll`, `install.ps1` and `install.bat` into `release\QTTabBar.zip` |
| `-n` | Nobuild: skip the build, reuse existing output (needs `-i` and/or `-r`, not with `-c`) |
| `-h` | Show this help |

Build output: `bin\QTTabBar.dll`

# License
- [MIT](LICENSE.md)
- QTTabBar (GPL-3.0)
- Mono.Cecil (MIT)
