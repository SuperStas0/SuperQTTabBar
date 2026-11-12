# QTTabBar

QTTabBar 2048 beta 2 with path-based tab groups and colors, a live group editor and merging of externally opened Explorer windows.

# Installation
Requires QTTabBar 2048 beta 2 installed.

1. Download `QTTabBar.zip` from releases and extract it.
2. Run `install.bat`. It asks for administrator rights, restarts Explorer, replaces `QTTabBar.dll` in the GAC, regenerates the native image and prints the hashes of both files.

The replaced file is kept as `QTTabBar.dll.oldHHmmss`. To install another dll, run `install.ps1 -Dll <path>`.

# Usage
| Input | Action |
| --- | --- |
| `Right click` on empty tab bar space, `Super groups` (top item) | Open the super groups editor |

# Super groups
A super group is a folder with a title and a color. Every tab inside that folder or below it belongs to the group. Groups are edited in a window that saves on every change. The list at the left is the group order: drag a group, use the arrow buttons or `Alt+Up` / `Alt+Down` to move it. `Delete` removes the selected group, `Undo` at the bottom right restores it. Folders dropped onto the window are added as groups.

| Setting | Meaning |
| --- | --- |
| Title | Name shown on the first tab of the group, or at the left of the row with `Own row` |
| Folder | Folder the group applies to, environment variables are expanded. Type or paste a path, or use `Browse...` to select a folder or a file (a file selects its folder) |
| Color | Palette, `#RRGGBB` field or the `+` button for the color dialog |
| Color tabs | Draw the tabs of the group in the group color |
| Group tabs | Keep the tabs of the group at the left of the tab bar |
| Own row | Put the tabs of the group on a row of their own, needs `Group tabs` |

Groups are stored in `%AppData%\QTTabBar\SuperGroups.txt`, one `color|color tabs|group tabs|own row|title|folder` per line:

```
#FF0000|1|1|1|Work|C:\home
#0000FF|1|0|0|Profile|%USERPROFILE%
```

- The most specific folder wins.
- A real QTTabBar tab group color wins over a super group color.
- Groups with the same title are one group.
- Grouped tabs are ordered by group, then by their current position. The order is applied within 250 ms of a change and not while a mouse button is held.
- A tab that navigates into or out of a group moves with it.
- `Own row` needs `multiple row` in Options > Tabs. A row break is made before and after the group, so a group wider than the window wraps onto more rows. Groups without `Own row` share the rows of the other tabs.
- With `Own row` the title is drawn in a label at the left of the row and the tabs start after it. All labels have the same width, that of the longest title (at least 48 and at most 200 pixels at 100% scaling), and the text height follows the tab height. Titles are centered and drawn in white with a black outline.
- In `multiple row` mode the last tab moves to a new row when the new tab button would not fit after it.
- Changes apply within a second, no restart.
- `TabColorRules.txt` from older versions is read as groups with `Color tabs` on and the other two off until the first save. The old file is not changed.

# Window merging
An Explorer window opened by another app that bypasses window capture (for example "Show in explorer" in Desktop Plus) is merged into the most recently active Explorer window:

1. The new window is detected on startup: it has one tab and was not opened by QTTabBar.
2. The other window is brought to the front and the new window is hidden.
3. The folder and selected item of the new window are opened as a tab in the other window.
4. The other window's tabs are saved, so they are restored on the next start.
5. The new window is closed without saving.

- Needs `Capture windows` enabled (Options > Window > Capturing).
- Not merged when `Ctrl` is held while the window opens, when no other window exists, and for excluded or rooted folders.
- A window opened in a separate `explorer.exe` process (for example `explorer .` from a console or "Open file location" in the Start menu) is merged into a window of another process. In that case the target's tabs are saved when it closes, not at merge time.
- The new window stays visible until its first navigation completes, then it is hidden.
- If the merge fails, the new window is shown again and keeps working as a normal window.

# Maximized windows
A maximized Explorer window stays maximized when a program activates it and Explorer un-maximizes it, for example when Explorer reuses the window for an already open folder. A window is maximized again when it goes from maximized to normal while it is not the active window, or at the moment it becomes the active window. Un-maximizing the active window by hand is not affected.

# Navigation pane
Programs that open a folder with the `explore` verb (for example "Show in explorer" in Desktop Plus) show the navigation pane even when it is turned off. `sidebar.bat` removes or restores the registry value behind it, `HKCR\Folder\shell\explore\LaunchExplorerFlags`. It changes all programs that use the verb and needs an administrator command prompt.

| Flag | Action |
| --- | --- |
| none | Show whether the pane is forced |
| `-d` | Disable: delete the value |
| `-e` | Enable: set the value to `0x18` again |
| `-h` | Show help |

# Patching
`QTTabBar\` is the decompiled source, used to write and compile the patch. The dll compiled from it is not shipped, because it lost the first click after switching to Explorer. `patcher\` (Mono.Cecil) takes `original\QTTabBar.dll` and adds only:

- the `SuperGroups`, `SuperGroupsForm` and `WindowMerger` types, copied from the compiled source;
- the group drawing hook in `QTabControl.DrawTab`, the row break, row offset and new tab button hooks in `QTabControl.LayoutTabItems`, inserted into the original code;
- the hooks at the start of `QTTabBarClass.ProcessStartups` (group ordering, maximize guard) and `QTTabBarClass.AddStartUpTabs` (merging).

Every other method keeps the original IL. The patcher stops with an error if the original dll does not match what it expects. `QTTabBar\QTTabBar.pub` is the original public key (token `78a0cde69b47ca25`) used to delay-sign the compiled source.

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
| `-r` | Release: package `QTTabBar.dll`, `install.ps1`, `install.bat` and `sidebar.bat` into `release\QTTabBar.zip` |
| `-n` | Nobuild: skip the build, reuse existing output (needs `-i` and/or `-r`, not with `-c`) |
| `-h` | Show this help |

Build output: `bin\QTTabBar.dll`

# License
- [MIT](LICENSE.md)
- QTTabBar (GPL-3.0)
- Mono.Cecil (MIT)
