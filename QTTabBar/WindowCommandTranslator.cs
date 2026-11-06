using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class WindowCommandTranslator : DefaultCommandTranslator
	{
		public WindowCommandTranslator(ScriptingObject scriptingObject, CommandSite site) : base(scriptingObject, site)
		{
		}

		public object InvokeCommand(Scripting.Window window, ScriptingCommand command, TargetView targetView, params object[] args)
		{
			IntPtr handle = window.Handle;
			if (this.ProcessMenuCommand(command, handle, args, targetView))
			{
				return null;
			}
			ScriptingHelper.AssertCommand((int)command, true);
			CommandInfoBase commandInfoBase = new CommandInfoBase(ScriptingCommandTable.Items[(int)command], handle, command);
			commandInfoBase.Scripting = (this.site == CommandSite.Scripting);
			object obj = null;
			object obj2 = null;
			object arg = null;
			object arg2 = null;
			if (args != null)
			{
				if (args.Length != 0)
				{
					obj = args[0];
				}
				if (args.Length > 1)
				{
					obj2 = args[1];
				}
				if (args.Length > 2)
				{
					arg = args[2];
				}
				if (args.Length > 3)
				{
					arg2 = args[3];
				}
			}
			switch (commandInfoBase.ScriptingCommand)
			{
			case ScriptingCommand.GoBack:
			case ScriptingCommand.GoForward:
				commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.GoBackToFirst:
			case ScriptingCommand.GoForwardToLast:
			case ScriptingCommand.GoUpOneLevel:
			case ScriptingCommand.SetClipboardAllTabPaths:
			case ScriptingCommand.ShowRenameDialog:
			case ScriptingCommand.SetClipboardAllTabPathsUNC:
				commandInfoBase.TargetView = window.TargetViewFromArg(obj, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.NewTab:
			{
				List<byte[]> list = ScriptingHelper.ExtractQCollectionToIDLists(obj);
				if (ScriptingHelper.EnsureArg<bool>(obj2))
				{
					commandInfoBase.Options |= BarCommandOptions.NoActivate;
				}
				commandInfoBase.Options |= BarCommandOptions.IgnoreModKeys;
				commandInfoBase.TargetView = window.TargetViewFromArg(arg, targetView);
				if (list != null)
				{
					if (list.Count > 0)
					{
						commandInfoBase.Command = BarCommand.NewTabs;
						commandInfoBase.IDLs = list;
						this.InvokeCore(commandInfoBase);
						return window.GetTabByID(base.RemoteObject.ReturnInt32);
					}
				}
				else
				{
					using (ShellItem shellItem = new ShellItem(ScriptingHelper.EnsureArg<string>(obj)))
					{
						if (shellItem.Available)
						{
							commandInfoBase.IDL = shellItem.IDL;
							this.InvokeCore(commandInfoBase);
							return window.GetTabByID(base.RemoteObject.ReturnInt32);
						}
					}
				}
				return null;
			}
			case ScriptingCommand.NewWindow:
				return new Scripting().OpenWindow(obj, window.TargetViewFromArg(obj2, targetView));
			case ScriptingCommand.OpenInPlace:
				using (ShellItem shellItem2 = new ShellItem(ScriptingHelper.EnsureArg<string>(obj)))
				{
					if (shellItem2.Available)
					{
						commandInfoBase.IDL = shellItem2.IDL;
						commandInfoBase.Options |= BarCommandOptions.IgnoreModKeys;
						commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
						this.InvokeCore(commandInfoBase);
					}
				}
				return null;
			case ScriptingCommand.BrowseFolder:
				using (ShellItem shellItem3 = new ShellItem(ScriptingHelper.EnsureArg<string>(obj)))
				{
					if (shellItem3.Available)
					{
						commandInfoBase.IDL = shellItem3.IDL;
					}
					commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
					this.InvokeCore(commandInfoBase);
					return window.GetTabByID(base.RemoteObject.ReturnInt32);
				}
				break;
			case ScriptingCommand.BrowseFolderAndOpenNew:
				break;
			case ScriptingCommand.SearchFolder:
			case ScriptingCommand.RestoreTabs:
				this.InvokeCore(commandInfoBase);
				return window.GetTabByID(base.RemoteObject.ReturnInt32);
			case ScriptingCommand.Group:
				if (ScriptingHelper.EnsureArg<bool>(obj2))
				{
					return new Scripting().OpenGroupWindow(obj, window.TargetViewFromArg(arg, targetView));
				}
				return new Scripting().OpenGroup(obj, window.TargetViewFromArg(arg, targetView));
			case ScriptingCommand.ReplaceByGroup:
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.SetActiveTab:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				this.InvokeCore(commandInfoBase);
				return window.GetTabByID(base.RemoteObject.ReturnInt32);
			case ScriptingCommand.ActivateTabByIndex:
				commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return window.GetTabByID(base.RemoteObject.ReturnInt32);
			case ScriptingCommand.ActivateRecentTab:
			case ScriptingCommand.UndoClosedTab:
				commandInfoBase.TargetView = window.TargetViewFromArg(obj, targetView);
				this.InvokeCore(commandInfoBase);
				return window.GetTabByID(base.RemoteObject.ReturnInt32);
			case ScriptingCommand.SwapTabs:
				if (!ScriptingHelper.EnsureArg<bool>(obj))
				{
					commandInfoBase.Int = 65536;
				}
				else
				{
					commandInfoBase.Int = 65537;
				}
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.CloneTab:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				commandInfoBase.Bool = ScriptingHelper.EnsureArg<bool>(obj2);
				if (commandInfoBase.Int == -1)
				{
					commandInfoBase.TargetView = window.TargetViewFromArg(null, targetView);
				}
				this.InvokeCore(commandInfoBase);
				return window.GetTabByID(base.RemoteObject.ReturnInt32);
			case ScriptingCommand.LockTab:
			case ScriptingCommand.DeleteTab:
			case ScriptingCommand.ClipboardTab:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				commandInfoBase.Bool = ScriptingHelper.EnsureArg<bool>(obj2);
				if (commandInfoBase.Int == -1)
				{
					commandInfoBase.TargetView = window.TargetViewFromArg(null, targetView);
				}
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.IsTabLocked:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				if (commandInfoBase.Int == -1)
				{
					commandInfoBase.TargetView = window.TargetViewFromArg(null, targetView);
				}
				this.InvokeCore(commandInfoBase);
				if (base.RemoteObject.ReturnInt32 == 0)
				{
					return base.RemoteObject.ReturnBoolean;
				}
				return null;
			case ScriptingCommand.CloseTab:
			case ScriptingCommand.GetItemsCount:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				if (commandInfoBase.Int == -1)
				{
					commandInfoBase.TargetView = window.TargetViewFromArg(null, targetView);
				}
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32;
			case ScriptingCommand.CloseAllButOne:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				if (commandInfoBase.Int == -1)
				{
					commandInfoBase.TargetView = window.TargetViewFromArg(null, targetView);
				}
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnBoolean;
			case ScriptingCommand.CloseLeftRight:
				commandInfoBase.Int = (ScriptingHelper.EnsureArg<bool>(obj) ? 65543 : 65544);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.CloseWindow:
			case ScriptingCommand.Maximize:
			case ScriptingCommand.Minimize:
			case ScriptingCommand.Restore:
			case ScriptingCommand.MergeAllWindows:
			case ScriptingCommand.MaximizeHorizontaly:
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.SetWindowTopmost:
			case ScriptingCommand.MinimizeToTasktray:
				commandInfoBase.Bool = ScriptingHelper.EnsureArg<bool>(obj);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.IsWindowTopmost:
			case ScriptingCommand.IsWindowInTasktray:
			case ScriptingCommand.ToggleTabBarUpDown:
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnBoolean;
			case ScriptingCommand.WindowState:
			case ScriptingCommand.GetViewSync:
			case ScriptingCommand.GetFocusedView:
			case ScriptingCommand.GetOtherView:
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32;
			case ScriptingCommand.SetWindowTransparency:
				commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.SetFocusTo:
				commandInfoBase.Int = (int)ScriptingHelper.ParseEnum<FocusableWindow>(obj, true);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.ShowToolbar:
				commandInfoBase.Int = (int)ScriptingHelper.ParseEnum<Toolbar>(obj, true);
				commandInfoBase.Bool = ScriptingHelper.EnsureArg<bool>(obj2);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.ShrinkToolbar:
			case ScriptingCommand.ExpandToolbar:
			case ScriptingCommand.IsToolbarVisible:
				commandInfoBase.Int = (int)ScriptingHelper.ParseEnum<Toolbar>(obj, true);
				this.InvokeCore(commandInfoBase);
				if (command == ScriptingCommand.IsToolbarVisible)
				{
					return base.RemoteObject.ReturnBoolean;
				}
				return null;
			case ScriptingCommand.GetWindowText:
			case ScriptingCommand.GetCurrentPath:
			case ScriptingCommand.CreateGroup:
			case ScriptingCommand.CreateApplicationLauncher:
			case ScriptingCommand.GetApplicationLauncher:
			case ScriptingCommand.LaunchApplication:
			case ScriptingCommand.DeleteApplicationLauncher:
			case ScriptingCommand.CreateLibrary:
			case ScriptingCommand.GetClipboard:
			case ScriptingCommand.SetClipboard:
			case ScriptingCommand.ComputeFileHash:
			case ScriptingCommand.Run:
			case ScriptingCommand.Export:
			case ScriptingCommand.Import:
			case ScriptingCommand.Option:
			case ScriptingCommand.Rename:
			case ScriptingCommand.Evaluate:
			case ScriptingCommand.EvaluateAll:
			case ScriptingCommand.Condition:
			case ScriptingCommand.Negative:
			case ScriptingCommand.GetData:
			case ScriptingCommand.SetData:
			case ScriptingCommand.Alert:
			case ScriptingCommand.PlaySound:
			case ScriptingCommand.RefreshIconCache:
			case ScriptingCommand.RefreshFolderSettings:
			case ScriptingCommand.SetHiddenFileVisible:
			case ScriptingCommand.SetSuperHiddenFileVisible:
			case ScriptingCommand.IsHiddenFileVisible:
			case ScriptingCommand.IsSuperHiddenFileVisible:
			case ScriptingCommand.NoOp:
			case ScriptingCommand.SaveDesktopIconPos:
			case ScriptingCommand.LoadDesktopIconPos:
			case ScriptingCommand.DeleteMRU:
			case ScriptingCommand.EvaluateByModifierKeys:
			case ScriptingCommand.GetModifierKeys:
			case ScriptingCommand.CopyFile:
			case ScriptingCommand.MoveFile:
			case ScriptingCommand.DeleteFile:
			case ScriptingCommand.PasteToFolder:
			case ScriptingCommand.WriteText:
			case ScriptingCommand.EmptyRecycleBin:
			case ScriptingCommand.OpenFileDialog:
			case ScriptingCommand.SaveFileDialog:
			case ScriptingCommand.FolderBrowserDialog:
			case ScriptingCommand.RenameMultiple:
			case ScriptingCommand.GetCommandName:
			case ScriptingCommand.GetVersion:
			case ScriptingCommand.GetPluginLibVersion:
			case ScriptingCommand.ClearPreviewCache:
			case ScriptingCommand.GetSystemDpi:
			case ScriptingCommand.AnalyzeFolder:
			case ScriptingCommand.EditAttributes:
			case ScriptingCommand.Equals:
			case ScriptingCommand.LargerThan:
			case ScriptingCommand.LargerOrEqual:
			case ScriptingCommand.CreateSymbolicLink:
			case ScriptingCommand.GetOSVersion:
			case ScriptingCommand.HIDDENCOMMAND_FIRST:
			case ScriptingCommand.GetSelectionInDesktop:
			case ScriptingCommand.SetSelectionInDesktop:
			case ScriptingCommand.GetDataInternal:
			case ScriptingCommand.SetDataInternal:
			case ScriptingCommand.DebugGetType:
			case ScriptingCommand.GetEventData:
			case ScriptingCommand.GetEventSource:
			case ScriptingCommand.GetEventSourceStr:
			case ScriptingCommand.GetEventKeyState:
			case ScriptingCommand.GetEventTargetView:
			case ScriptingCommand.SetReturn:
				goto IL_122B;
			case ScriptingCommand.GetTabText:
			case ScriptingCommand.GetTabPath:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnString;
			case ScriptingCommand.CreateGroupFromTab:
			case ScriptingCommand.CreateLibraryFromTab:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj2);
				commandInfoBase.Bool = ScriptingHelper.EnsureArg<bool>(arg);
				if (commandInfoBase.Int == -1)
				{
					commandInfoBase.TargetView = window.TargetViewFromArg(null, targetView);
				}
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnString;
			case ScriptingCommand.Search:
				if (ScriptingHelper.IsArgNull(obj))
				{
					throw new ArgumentException("The parameter is not valid for the command.");
				}
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.Filter:
				if (ScriptingHelper.IsArgNull(obj))
				{
					throw new ArgumentException("The parameter is not valid for the command.");
				}
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.SetClipboardSelectionPaths:
			case ScriptingCommand.SetClipboardSelectionNames:
			case ScriptingCommand.SetClipboardCurrentPath:
			case ScriptingCommand.SetClipboardCurrentName:
			case ScriptingCommand.SetClipboardSelectionHashes:
			case ScriptingCommand.PasteInto:
			case ScriptingCommand.SetClipboardSelectionPathsUNC:
			case ScriptingCommand.SetClipboardCurrentPathUNC:
				commandInfoBase.TargetView = window.TargetViewFromArg(obj, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.CopyToTab:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				commandInfoBase.Ints = new int[]
				{
					(int)ScriptingHelper.ParseEnum<FileOperationOptions>(arg, true)
				};
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.MoveToTab:
			case ScriptingCommand.CreateLinkInTab:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.CopyFromFolder:
			case ScriptingCommand.MoveFromFolder:
			case ScriptingCommand.LinkFromFolder:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.CreateNewFolder:
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj);
				commandInfoBase.Int = (ScriptingHelper.EnsureArg<bool>(obj2) ? 1 : 0);
				commandInfoBase.TargetView = window.TargetViewFromArg(arg, targetView);
				this.InvokeCore(commandInfoBase);
				if (commandInfoBase.Int == 1)
				{
					return window.GetTabByID(base.RemoteObject.ReturnInt32);
				}
				return base.RemoteObject.ReturnString;
			case ScriptingCommand.CreateNewFile:
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnString;
			case ScriptingCommand.ShowProperties:
			{
				string text = obj as string;
				if (text != null)
				{
					commandInfoBase.Str = text;
				}
				else
				{
					commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				}
				this.InvokeCore(commandInfoBase);
				return null;
			}
			case ScriptingCommand.DeleteSelectedFiles:
			case ScriptingCommand.SelectFromCursor:
				commandInfoBase.Bool = ScriptingHelper.EnsureArg<bool>(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.RenameTab:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj2);
				if (commandInfoBase.Int == -1)
				{
					commandInfoBase.TargetView = window.TargetViewFromArg(null, targetView);
				}
				this.InvokeCore(commandInfoBase);
				return true;
			case ScriptingCommand.GetCurrentView:
				commandInfoBase.TargetView = window.TargetViewFromArg(obj, targetView);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32;
			case ScriptingCommand.SetCurrentView:
				switch (ScriptingHelper.ParseEnum<QFolderViewMode>(obj, true))
				{
				case QFolderViewMode.ExtraLargeIcon:
					commandInfoBase.Command = BarCommand.ExtraLargeIcon;
					break;
				case QFolderViewMode.LargeIcon:
					commandInfoBase.Command = BarCommand.LargeIcon;
					break;
				case QFolderViewMode.Icon:
					commandInfoBase.Command = BarCommand.Icon;
					break;
				case QFolderViewMode.SmallIcon:
					commandInfoBase.Command = BarCommand.SmallIcon;
					break;
				case QFolderViewMode.List:
					commandInfoBase.Command = BarCommand.List;
					break;
				default:
					commandInfoBase.Command = BarCommand.Details;
					break;
				case QFolderViewMode.Tile:
					commandInfoBase.Command = BarCommand.Tiles;
					break;
				case QFolderViewMode.Content:
					commandInfoBase.Command = BarCommand.Contents;
					break;
				}
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.MessageBox:
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj);
				commandInfoBase.Ints = new int[]
				{
					(int)ScriptingHelper.ParseEnum<MessageBoxButtons>(obj2, true),
					(int)ScriptingHelper.ParseEnum<MessageBoxIcon>(arg, true)
				};
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32;
			case ScriptingCommand.InputBox:
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj);
				commandInfoBase.Strs = new string[]
				{
					commandInfoBase.Str,
					ScriptingHelper.EnsureArg<string>(obj2)
				};
				commandInfoBase.Bool = ScriptingHelper.EnsureArg<bool>(arg);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnString;
			case ScriptingCommand.Sort:
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj);
				commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj2);
				commandInfoBase.TargetView = window.TargetViewFromArg(arg, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.GetSort:
				commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnString;
			case ScriptingCommand.GetSortDirection:
			case ScriptingCommand.GetIconSize:
				commandInfoBase.TargetView = window.TargetViewFromArg(obj, targetView);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32;
			case ScriptingCommand.SetViewSync:
				commandInfoBase.Int = (int)ScriptingHelper.ParseEnum<ViewSynchronizationLevel>(obj, true);
				this.InvokeCore(commandInfoBase);
				return true;
			case ScriptingCommand.GetFocusedViewPath:
			case ScriptingCommand.GetOtherViewPath:
			case ScriptingCommand.GetSearchText:
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnString;
			case ScriptingCommand.GetViewPath:
				commandInfoBase.Int = (int)ScriptingHelper.ParseEnum<ScriptingView>(obj, true);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnString;
			case ScriptingCommand.MoveTabToView:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				commandInfoBase.TargetView = ScriptingHelper.ParseEnum<TargetView>(obj2, TargetView.None, true);
				commandInfoBase.Bool = ScriptingHelper.EnsureArg<bool>(arg);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.OrderTab:
				commandInfoBase.Int = (int)ScriptingHelper.ParseEnum<TabOrdering>(obj, true);
				if (ScriptingHelper.EnsureArg<bool>(obj2))
				{
					commandInfoBase.Int *= -1;
				}
				commandInfoBase.TargetView = window.TargetViewFromArg(arg, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.EnsureItemVisible:
				commandInfoBase.Ints = new int[]
				{
					ScriptingHelper.EnsureArg<int>(obj),
					8
				};
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.SetExtraViewSize:
				commandInfoBase.Ints = new int[]
				{
					ScriptingHelper.EnsureArg<int>(obj),
					ScriptingHelper.EnsureArg<int>(obj2),
					ScriptingHelper.EnsureArg<int>(arg)
				};
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.SetIconSize:
				commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return true;
			case ScriptingCommand.GetColumnWidth:
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj);
				commandInfoBase.TargetView = window.TargetViewFromArg(obj2, targetView);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32;
			case ScriptingCommand.SetColumnWidth:
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj);
				commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj2);
				commandInfoBase.TargetView = window.TargetViewFromArg(arg, targetView);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.ScrollView:
				commandInfoBase.Ints = new int[]
				{
					ScriptingHelper.EnsureArg<bool>(obj) ? 1 : 0,
					ScriptingHelper.EnsureArg<bool>(obj2) ? 1 : 0
				};
				commandInfoBase.TargetView = window.TargetViewFromArg(arg, targetView);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnBoolean;
			case ScriptingCommand.GetWindowDpi:
			{
				Scripting.Window window2 = ScriptingHelper.EnsureArg<Scripting.Window>(obj);
				if (window2 != null)
				{
					commandInfoBase.Object = window2.Handle;
				}
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32;
			}
			case ScriptingCommand.GetDpiFromPoint:
			{
				int num = ScriptingHelper.EnsureArg<int>(obj);
				int num2 = ScriptingHelper.EnsureArg<int>(obj2);
				commandInfoBase.Ints = new int[]
				{
					num,
					num2
				};
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32;
			}
			case ScriptingCommand.GetTabs:
				commandInfoBase.TargetView = (TargetView)ScriptingHelper.ParseEnum<ScriptingView>(obj, true);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32Array;
			case ScriptingCommand.GetActiveTab:
				commandInfoBase.TargetView = (TargetView)ScriptingHelper.ParseEnum<ScriptingView>(obj, true);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32;
			case ScriptingCommand.GetActiveView:
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32;
			case ScriptingCommand.GetViewFromID:
				commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnInt32;
			case ScriptingCommand.GetSelectionForTab:
				commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnStringArray;
			case ScriptingCommand.SetSelectionForTab:
				commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj);
				commandInfoBase.Strs = ScriptingHelper.EnsureArg<string[]>(obj2);
				this.InvokeCore(commandInfoBase);
				return null;
			case ScriptingCommand.GetSelectionFoldersForTab:
				commandInfoBase.Ints = new int[]
				{
					ScriptingHelper.EnsureArg<int>(obj),
					ScriptingHelper.EnsureArg<int>(obj2)
				};
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnStringArray;
			case ScriptingCommand.NavigateTabTo:
			{
				commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj);
				string text2 = obj2 as string;
				if (!string.IsNullOrEmpty(text2))
				{
					using (ShellItem shellItem4 = new ShellItem(text2))
					{
						if (shellItem4.Available)
						{
							commandInfoBase.IDL = shellItem4.IDL;
						}
					}
					bool @bool = true;
					if (!ScriptingHelper.IsArgNull(arg))
					{
						@bool = ScriptingHelper.EnsureArg<bool>(arg);
					}
					commandInfoBase.Bool = @bool;
					this.InvokeCore(commandInfoBase);
					return base.RemoteObject.ReturnBoolean;
				}
				return false;
			}
			case ScriptingCommand.GoBackTab:
			case ScriptingCommand.GoForwardTab:
				commandInfoBase.Int = DefaultCommandTranslator.makeIDFromArg(obj);
				this.InvokeCore(commandInfoBase);
				return base.RemoteObject.ReturnBoolean;
			case ScriptingCommand.NewTabAt:
				using (ShellItem shellItem5 = new ShellItem(ScriptingHelper.EnsureArg<string>(obj)))
				{
					if (shellItem5.Available)
					{
						commandInfoBase.IDL = shellItem5.IDL;
						if (ScriptingHelper.IsArgNull(obj2))
						{
							commandInfoBase.Int = -1;
						}
						else
						{
							commandInfoBase.Int = ScriptingHelper.EnsureArg<int>(obj2);
						}
						commandInfoBase.Options = ScriptingHelper.ParseEnum<BarCommandOptions>(arg, true);
						commandInfoBase.TargetView = (TargetView)ScriptingHelper.ParseEnum<ScriptingView>(arg2, true);
						this.InvokeCore(commandInfoBase);
						return base.RemoteObject.ReturnInt32;
					}
				}
				return null;
			case ScriptingCommand.GetExplorer:
				this.InvokeCore(commandInfoBase);
				return ((object[])base.RemoteObject.ReturnObject)[0];
			case ScriptingCommand.ShowMessageForm:
				commandInfoBase.Str = ScriptingHelper.EnsureArg<string>(obj);
				commandInfoBase.Ints = new int[]
				{
					ScriptingHelper.EnsureArg<int>(obj2),
					(int)ScriptingHelper.ParseEnum<MessageBoxIcon>(arg, true)
				};
				this.InvokeCore(commandInfoBase);
				return null;
			default:
				goto IL_122B;
			}
			return new Scripting().InvokeCommand(ScriptingCommand.BrowseFolderAndOpenNew, null, window.TargetViewFromArg(obj2, targetView), null, null, null, null, null, null);
			IL_122B:
			if (commandInfoBase.Handled)
			{
				return null;
			}
			return base.InvokeInternal(commandInfoBase, handle, args);
		}

		protected override void InvokeCore(CommandInfoBase info)
		{
			info.Handled = true;
			if (!base.RemoteObject.InvokeCommand(info) && base.RemoteObject.ExceptionString != null)
			{
				throw new Exception(base.RemoteObject.ExceptionString);
			}
		}
	}
}
