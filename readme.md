<p align="center"><img src="showcase.png" alt="Super groups editor"/></p>

# QTTabBar

Modified build of QTTabBar 2048 beta 2: super groups, merging of externally opened Explorer windows, continuous tab saving, a maximize guard, maximized file dialogs, a navigation pane switch, no folder type detection and a fix for URIs passed to `explorer.exe`.

This is not the original project. QTTabBar was written by Quizo and is continued by its maintainers, including the authors of the 2048 build, and all credit for QTTabBar goes to them. This repository only adds the changes below. The rest of QTTabBar is the original code and binary, and the repository is not affiliated with its authors.

- Super groups: folder based tab groups with titles, colors, ordering and optional own rows, with an editor window.
- Window merging: Explorer windows opened by other programs become tabs of an existing window.
- Tab saving: open tabs are saved while Explorer runs, not only when it closes.
- Maximize guard: a maximized window stays maximized when Explorer reuses it.
- File dialogs: open, save and folder dialogs of other programs open maximized.
- `sidebar.bat`: turns off the forced navigation pane for the `explore` verb.
- Folder types: Explorer no longer detects folder types, folders use the general items view.
- URI launches: `explorer.exe` started with a URI that is not a folder runs normally instead of opening Libraries in a tab.

QTTabBar is GPL-3.0 and this repository contains its code. If the QTTabBar authors or rights holders want the repository removed, contact the repository owner through the GitHub profile and it will be taken down.

# Installation
Requirements:
- Windows 10 with the .NET Framework 4.8 (tested), or Windows 11 (untested, see [Windows 11](#windows-11))
- QTTabBar 2048 beta 2 installed

1. Download `QTTabBar.zip` from releases and extract it.
2. Run `install.bat`. It asks for administrator rights, restarts Explorer, turns off folder type detection, replaces `QTTabBar.dll` in the GAC, regenerates the native image and prints the hashes of both files.
3. In QTTabBar, enable tabs and set Options > Tabs > `Multi-rows` to `Multi-rows`. Do not use `Multi-rows, active tab in the bottom row`: the own rows of super groups and the new tab button fit only work with `Multi-rows`.
4. For window merging, enable `Capture windows` in Options > Window > Capturing.

The replaced file is kept as `QTTabBar.dll.oldHHmmss`. To go back to it or to install another dll, run `install.ps1 -Dll <path>`.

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
- `Own row` needs `Multi-rows` in Options > Tabs. A row break is made before and after the group, so a group wider than the window wraps onto more rows. Groups without `Own row` share the rows of the other tabs.
- With `Own row` the title is drawn in a label at the left of the row and the tabs start after it. All labels have the same width, that of the longest title (at least 48 and at most 200 pixels at 100% scaling), and the text height follows the tab height. Titles are centered and drawn in white with a black outline.
- In `Multi-rows` mode the last tab moves to a new row when the new tab button would not fit after it.
- Changes apply within a second, no restart.
- `TabColorRules.txt` from older versions is read as groups with `Color tabs` on and the other two off until the first save. The old file is not changed.

# Window merging
An Explorer window opened by another app that bypasses window capture (for example "Show in explorer" in Desktop Plus) is merged into the most recently active Explorer window:

1. The new window is detected on startup: it has one tab and was not opened by QTTabBar.
2. The other window is brought to the front and the new window is hidden.
3. The folder and selected item of the new window are opened as a tab in the other window.
4. The new window is closed without saving.

- Needs `Capture windows` enabled (Options > Window > Capturing), see Installation.
- Not merged when `Ctrl` is held while the window opens, when no other window exists, and for excluded or rooted folders.
- A window opened in a separate `explorer.exe` process (for example `explorer .` from a console or "Open file location" in the Start menu) is merged into a window of another process.
- The new window stays visible until its first navigation completes, then it is hidden.
- If the merge fails, the new window is shown again, restores its startup tabs and keeps working as a normal window.

# Tab saving
The tabs of every window are saved within a second of a change: opened, closed, moved, locked or navigated to another folder. The next start restores them when the QTTabBar option for restoring tabs is on.

| Explorer ends by | Restored tabs |
| --- | --- |
| Closing the last window | Tabs of that window |
| Crash, kill, restart of Explorer, sign-out or shutdown | Tabs of all windows that were open |
| Closing without saving (QTTabBar command) | Tabs saved before |

- A window whose last tab was closed saves the tabs it had before that.
- A window closed while it is still starting does not replace the saved tabs.
- Only the main tab bar is covered. The tab bars of the extra views are saved by the original code when the window closes.

# Maximized windows
A maximized Explorer window stays maximized when a program activates it and Explorer un-maximizes it, for example when Explorer reuses the window for an already open folder. A window is maximized again when it goes from maximized to normal while it is not the active window, or at the moment it becomes the active window. Un-maximizing the active window by hand is not affected.

# URI launches
With `Capture windows` enabled, the original QTTabBar catches every `explorer.exe` call made through the shell. An argument that is not a folder path, for example `x-cmdpal://settings` used by PowerToys to start Command Palette, becomes a Libraries tab and the call never reaches Explorer. Now a call to `explorer.exe` whose argument is a URI (a scheme of two or more letters followed by `:`) that does not resolve to a folder is passed on to Explorer unchanged.

| Argument | Result |
| --- | --- |
| `x-cmdpal:`, `ms-settings:display`, `https://...`, `shell:AppsFolder\<app id>` | Runs normally, the app or page opens |
| `shell:Downloads`, `shell:::{CLSID}` of a folder | Opened as a tab, as before |
| Paths, `/select,`, `/root,`, no argument | Opened as a tab, as before |

# File dialogs
Open, save and folder dialogs of other programs open maximized on their monitor and get a maximize button, so they can be restored to their own size.

- Covers the standard Windows dialogs: open, save and folder pickers of the current style, and the older folder tree dialog.
- Dialogs of programs that draw their own (for example some editors and installers) and dialogs of programs running as administrator are not changed.
- Works after the first Explorer window with QTTabBar has opened since Explorer started.

# Navigation pane
Programs that open a folder with the `explore` verb (for example "Show in explorer" in Desktop Plus) show the navigation pane even when it is turned off in Explorer. The cause is the registry value `HKCR\Folder\shell\explore\LaunchExplorerFlags` (`0x18`). `sidebar.bat` is included in `QTTabBar.zip` and removes or restores that value. It changes the behavior of every program that uses the verb, applies to folders opened afterwards, and needs an administrator command prompt.

| Command | Action |
| --- | --- |
| `sidebar.bat` | Show whether the pane is forced |
| `sidebar.bat -d` | Disable: delete the value, the pane follows the Explorer setting |
| `sidebar.bat -e` | Enable: set the value to `0x18` again |
| `sidebar.bat -h` | Show help |

# Folder types
Explorer detects the type of a folder from its content (music, pictures, videos, documents) and selects the columns and layout by it. Columns such as `Title` or `Date taken` are read from every file, which slows down folders with many media files. `install.ps1` sets the registry value `FolderType` to `NotSpecified` for the current user, so these folders open with the general items view.

- Applies to folders detected before too. Saved views are not deleted.
- A type set by hand in the folder properties (`Customize` tab) is kept.

To turn detection on again, delete the value and restart Explorer. The next install sets it again:

```
reg delete "HKCU\Software\Classes\Local Settings\Software\Microsoft\Windows\Shell\Bags\AllFolders\Shell" /v FolderType /f
```

# Windows 11
Untested. QTTabBar 2048 beta 2 predates the tabs of the Windows 11 Explorer, and all changes of this build run inside the QTTabBar tab bar, so they work only where the original QTTabBar does.

- Some updates of Windows 11 24H2 and 25H2 hide Explorer toolbars, and the QTTabBar bar does not load. A community workaround is to turn off these Windows features with [ViVeTool](https://github.com/thebookisclosed/ViVe/releases) in an administrator command prompt and restart. It is unofficial, changes other Windows features too, and results differ between builds:

```
vivetool /disable /id:57048216
vivetool /disable /id:57048237
vivetool /disable /id:58988972
```

- The Windows tabs and the QTTabBar tabs can both be shown. Hiding the Windows tabs needs a separate tool, for example a Windhawk mod.
- Window merging is skipped for a window that has more than one Windows tab, so a new Windows tab is never merged away.

# Patching
`original\QTTabBar.dll` is the unmodified QTTabBar 2048 beta 2 dll. `QTTabBar\` is its decompiled source, used to write and compile the patch. The dll compiled from it is not shipped, because it lost the first click after switching to Explorer. `patcher\` (Mono.Cecil) takes `original\QTTabBar.dll` and adds only:

- the `SuperGroups`, `SuperGroupsForm`, `WindowMerger`, `LaunchFilter`, `DialogSizer`, `SessionKeeper`, `MaximizeGuard` and `FastPath` types, copied from the compiled source;
- the group drawing hook in `QTabControl.DrawTab`, the row break, row offset and new tab button hooks in `QTabControl.LayoutTabItems`, inserted into the original code;
- the hooks at the start of `QTTabBarClass.ProcessStartups` (group ordering, tab saving, maximize guard, file dialogs), `QTTabBarClass.AddStartUpTabs` (merging) and `ExplorerProcessCaptor.Execute` (URI launches);
- replaced calls: the window count in `QTTabBarClass.AddStartUpTabs`, the hook setup in `ExplorerManager.InstallHooks` (no `WH_CALLWNDPROC` hook unless folder tree colors are on), the tab icon lookup in `QTabControl.DrawTab` (cached) and every read of `MenuUtility.InMenuLoop` (asks Windows instead).

Every other method keeps the original IL. Four members used by the added types are made internal. The patcher stops with an error if the original dll does not match what it expects. `QTTabBar\QTTabBar.pub` is the original public key (token `78a0cde69b47ca25`) used to delay-sign the compiled source.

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
- [GPLv3](LICENSE.md)
- QTTabBar (GPLv3)
- Mono.Cecil (MIT)
