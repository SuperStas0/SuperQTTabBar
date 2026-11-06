using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	abstract class DefaultCommandTranslator
	{
		public DefaultCommandTranslator(ScriptingObject remoteObject, CommandSite site)
		{
			this.RemoteObject = remoteObject;
			this.site = site;
		}

		public object InvokeCommand(ScriptingCommand command, IntPtr hwnd, params object[] args)
		{
			if (this.ProcessMenuCommand(command, hwnd, null, TargetView.None))
			{
				return null;
			}
			ScriptingHelper.AssertCommand((int)command, true);
			return this.InvokeInternal(new CommandInfoBase(ScriptingCommandTable.Items[(int)command], hwnd, command)
			{
				Scripting = (this.site == CommandSite.Scripting)
			}, hwnd, args);
		}

		protected virtual bool ProcessMenuCommand(ScriptingCommand command, IntPtr hwnd, object[] args = null, TargetView targetView = TargetView.None)
		{
			if (command > (ScriptingCommand)28672)
			{
				TargetView targetView2 = targetView;
				if (args != null && args.Length != 0)
				{
					targetView2 = (TargetView)ScriptingHelper.ParseEnum<ScriptingView>(args[0], true);
				}
				if (targetView2 == TargetView.None)
				{
					targetView2 = TargetView.Default;
				}
				this.InvokeCore(new CommandInfoBase((BarCommand)command, hwnd, command)
				{
					TargetView = targetView2
				});
				return true;
			}
			return false;
		}

		protected object InvokeInternal(CommandInfoBase info, IntPtr hwnd, params object[] args)
		{
			object obj = null;
			object obj2 = null;
			object obj3 = null;
			object obj4 = null;
			object arg = null;
			object arg2 = null;
			object arg3 = null;
			object arg4 = null;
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
					obj3 = args[2];
				}
				if (args.Length > 3)
				{
					obj4 = args[3];
				}
				if (args.Length > 4)
				{
					arg = args[4];
				}
				if (args.Length > 5)
				{
					arg2 = args[5];
				}
				if (args.Length > 6)
				{
					arg3 = args[6];
				}
				if (args.Length > 7)
				{
					arg4 = args[7];
				}
			}
			ScriptingCommand scriptingCommand = info.ScriptingCommand;
			switch (scriptingCommand)
			{
			case ScriptingCommand.NewWindow:
				return new Scripting().OpenWindow(obj, ScriptingHelper.ParseEnum<ScriptingView>(obj2, true));
			case ScriptingCommand.OpenInPlace:
			case ScriptingCommand.BrowseFolder:
			case ScriptingCommand.GoUpOneLevel:
			case ScriptingCommand.SearchFolder:
			case ScriptingCommand.Group:
			case ScriptingCommand.ReplaceByGroup:
			case ScriptingCommand.SetActiveTab:
			case ScriptingCommand.ActivateTabByIndex:
			case ScriptingCommand.ActivateRecentTab:
			case ScriptingCommand.UndoClosedTab:
			case ScriptingCommand.RestoreTabs:
			case ScriptingCommand.SwapTabs:
			case ScriptingCommand.CloneTab:
			case ScriptingCommand.LockTab:
			case ScriptingCommand.IsTabLocked:
			case ScriptingCommand.CloseTab:
			case ScriptingCommand.CloseAllButOne:
			case ScriptingCommand.CloseLeftRight:
			case ScriptingCommand.CloseWindow:
			case ScriptingCommand.SetWindowTopmost:
			case ScriptingCommand.IsWindowTopmost:
			case ScriptingCommand.Maximize:
			case ScriptingCommand.Minimize:
			case ScriptingCommand.WindowState:
			case ScriptingCommand.Restore:
			case ScriptingCommand.MinimizeToTasktray:
			case ScriptingCommand.IsWindowInTasktray:
			case ScriptingCommand.MergeAllWindows:
			case ScriptingCommand.MaximizeHorizontaly:
			case ScriptingCommand.SetWindowTransparency:
			case ScriptingCommand.SetFocusTo:
			case ScriptingCommand.ShowToolbar:
			case ScriptingCommand.ShrinkToolbar:
			case ScriptingCommand.ExpandToolbar:
			case ScriptingCommand.IsToolbarVisible:
			case ScriptingCommand.ToggleTabBarUpDown:
			case ScriptingCommand.GetTabText:
			case ScriptingCommand.GetTabPath:
			case ScriptingCommand.CreateGroupFromTab:
			case ScriptingCommand.CreateLibraryFromTab:
			case ScriptingCommand.Search:
			case ScriptingCommand.Filter:
			case ScriptingCommand.SetClipboardAllTabPaths:
			case ScriptingCommand.CopyToTab:
			case ScriptingCommand.MoveToTab:
			case ScriptingCommand.CreateLinkInTab:
			case ScriptingCommand.CopyFromFolder:
			case ScriptingCommand.MoveFromFolder:
			case ScriptingCommand.LinkFromFolder:
			case ScriptingCommand.RenameTab:
			case ScriptingCommand.DeleteTab:
			case ScriptingCommand.ClipboardTab:
			case ScriptingCommand.GetCurrentView:
			case ScriptingCommand.SetCurrentView:
			case ScriptingCommand.SelectFromCursor:
			case ScriptingCommand.SetViewSync:
			case ScriptingCommand.GetViewSync:
			case ScriptingCommand.GetFocusedView:
			case ScriptingCommand.GetOtherView:
			case ScriptingCommand.GetFocusedViewPath:
			case ScriptingCommand.GetOtherViewPath:
			case ScriptingCommand.GetViewPath:
			case ScriptingCommand.GetSearchText:
			case ScriptingCommand.ShowRenameDialog:
			case ScriptingCommand.MoveTabToView:
			case ScriptingCommand.OrderTab:
			case ScriptingCommand.EnsureItemVisible:
			case ScriptingCommand.SetExtraViewSize:
			case ScriptingCommand.GetIconSize:
			case ScriptingCommand.SetIconSize:
			case ScriptingCommand.GetColumnWidth:
			case ScriptingCommand.SetColumnWidth:
			case ScriptingCommand.ScrollView:
			case ScriptingCommand.GetWindowDpi:
			case ScriptingCommand.GetDpiFromPoint:
			case ScriptingCommand.SetClipboardAllTabPathsUNC:
				goto IL_DC1;
			case ScriptingCommand.BrowseFolderAndOpenNew:
				return new Scripting().InvokeCommand(ScriptingCommand.BrowseFolderAndOpenNew, null, ScriptingHelper.ParseEnum<ScriptingView>(obj2, true), null, null, null, null, null, null);
			case ScriptingCommand.GetWindowText:
			case ScriptingCommand.GetCurrentPath:
				this.InvokeCore(info);
				return this.RemoteObject.ReturnString;
			case ScriptingCommand.CreateGroup:
				if (!ScriptingHelper.IsArgNull(obj))
				{
					info.Strs = ScriptingHelper.MakeStringArrayFromArg(obj);
					info.Str = ScriptingHelper.EnsureArg<string>(obj2);
				}
				this.InvokeCore(info);
				return this.RemoteObject.ReturnString;
			case ScriptingCommand.CreateApplicationLauncher:
			{
				string[] array = ScriptingHelper.ExtractQCollectionToStrings(obj);
				if (array != null && array.Length > 1)
				{
					info.Strs = array;
					info.Bool = ScriptingHelper.EnsureArg<bool>(obj2);
					this.InvokeCore(info);
					return this.RemoteObject.ReturnString;
				}
				throw new ArgumentException("The parameter is not valid for the command.");
			}
			case ScriptingCommand.GetApplicationLauncher:
				info.Str = ScriptingHelper.EnsureArg<string>(obj);
				if (string.IsNullOrWhiteSpace(info.Str))
				{
					throw new ArgumentException("The parameter is not valid for the command.");
				}
				this.InvokeCore(info);
				return new Scripting.QCollection(this.RemoteObject.ReturnStringArray);
			case ScriptingCommand.LaunchApplication:
				info.Str = ScriptingHelper.EnsureArg<string>(obj);
				info.TargetView = (TargetView)ScriptingHelper.ParseEnum<ScriptingView>(obj2, true);
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.DeleteApplicationLauncher:
			case ScriptingCommand.SaveDesktopIconPos:
			case ScriptingCommand.LoadDesktopIconPos:
			case ScriptingCommand.AnalyzeFolder:
			case ScriptingCommand.EditAttributes:
				info.Str = ScriptingHelper.EnsureArg<string>(obj);
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.CreateLibrary:
			{
				List<byte[]> list = ScriptingHelper.ExtractQCollectionToIDLists(obj);
				if (list == null)
				{
					string text = ScriptingHelper.EnsureArg<string>(obj);
					if (string.IsNullOrWhiteSpace(text))
					{
						throw new ArgumentException("The first parameter is not valid for the command.");
					}
					list = new List<byte[]>();
					using (ShellItem shellItem = new ShellItem(text))
					{
						if (shellItem.Available)
						{
							list.Add(shellItem.IDL);
						}
					}
				}
				if (list.Count == 0)
				{
					throw new ArgumentException("The first parameter is not valid for the command.");
				}
				info.IDLs = list;
				info.Str = ScriptingHelper.EnsureArg<string>(obj2);
				info.Bool = ScriptingHelper.EnsureArg<bool>(obj3);
				this.InvokeCore(info);
				return this.RemoteObject.ReturnString;
			}
			case ScriptingCommand.GetClipboard:
				this.InvokeCore(info);
				return this.RemoteObject.ReturnString;
			case ScriptingCommand.SetClipboard:
				if (ScriptingHelper.IsArgNull(obj))
				{
					obj = string.Empty;
				}
				info.Str = ScriptingHelper.EnsureArg<string>(obj);
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.SetClipboardSelectionPaths:
			case ScriptingCommand.SetClipboardSelectionNames:
			case ScriptingCommand.SetClipboardCurrentPath:
			case ScriptingCommand.SetClipboardCurrentName:
			case ScriptingCommand.SetClipboardSelectionHashes:
			case ScriptingCommand.RefreshIconCache:
			case ScriptingCommand.RefreshFolderSettings:
			case ScriptingCommand.PasteInto:
			case ScriptingCommand.SetClipboardSelectionPathsUNC:
			case ScriptingCommand.SetClipboardCurrentPathUNC:
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.CreateNewFolder:
			case ScriptingCommand.CreateNewFile:
				info.Str = ScriptingHelper.EnsureArg<string>(obj);
				this.InvokeCore(info);
				return this.RemoteObject.ReturnString;
			case ScriptingCommand.ShowProperties:
			{
				string text2 = obj as string;
				if (text2 != null)
				{
					info.Str = text2;
					this.InvokeCore(info);
					goto IL_DC1;
				}
				goto IL_DC1;
			}
			case ScriptingCommand.DeleteSelectedFiles:
				info.Bool = ScriptingHelper.EnsureArg<bool>(obj);
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.ComputeFileHash:
			case ScriptingCommand.CopyFile:
			case ScriptingCommand.MoveFile:
			case ScriptingCommand.DeleteFile:
			case ScriptingCommand.PasteToFolder:
			case ScriptingCommand.WriteText:
			case ScriptingCommand.EmptyRecycleBin:
			case ScriptingCommand.RenameMultiple:
			case ScriptingCommand.GetVersion:
			case ScriptingCommand.GetPluginLibVersion:
			case ScriptingCommand.GetSystemDpi:
			case ScriptingCommand.GetOSVersion:
				return ScriptingCommandInvokerProxy.Invoke(info, obj, obj2, obj3, obj4, arg, arg2, arg3, arg4);
			case ScriptingCommand.Run:
			{
				string[] array2 = ScriptingHelper.ExtractQCollectionToStrings(obj);
				if (array2 == null)
				{
					string text3 = ScriptingHelper.EnsureArg<string>(obj);
					if (string.IsNullOrWhiteSpace(text3))
					{
						throw new ArgumentException("The first parameter is not valid for the command.");
					}
					array2 = new string[]
					{
						text3
					};
				}
				else if (array2.Length == 0 || string.IsNullOrEmpty(array2[0]))
				{
					throw new ArgumentException("The first parameter is not valid for the command.");
				}
				info.Strs = new string[]
				{
					array2[0],
					(array2.Length > 1) ? array2[1] : null,
					(array2.Length > 2) ? array2[2] : null
				};
				info.TargetView = (TargetView)ScriptingHelper.ParseEnum<ScriptingView>(obj4, true);
				this.InvokeCore(info);
				if (this.RemoteObject.ReturnStringArray != null && this.RemoteObject.ReturnStringArray.Length == 3)
				{
					return AppLauncher.Execute(new MenuItemArguments(this.RemoteObject.ReturnStringArray[0], this.RemoteObject.ReturnStringArray[1], this.RemoteObject.ReturnStringArray[2], 0, MenuGenre.None)
					{
						WindowStyle = (ScriptingHelper.IsArgNull(obj2) ? SHOWWINDOW.SHOWNORMAL : ScriptingHelper.ParseEnum<SHOWWINDOW>(obj2, false)),
						WaitOnReturn = ScriptingHelper.EnsureArg<bool>(obj3),
						Scripting = true
					}, hwnd);
				}
				throw new Exception("Internal error.");
			}
			case ScriptingCommand.Export:
			case ScriptingCommand.Import:
				info.Str = ScriptingHelper.EnsureArg<string>(obj);
				if (!string.IsNullOrEmpty(info.Str) && !Path.IsPathRooted(info.Str))
				{
					info.Str = Environment.CurrentDirectory + "\\" + info.Str;
				}
				info.Int = (int)ScriptingHelper.ParseEnum<ConfigExportParts>(obj2, true);
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.Option:
				info.Int = ScriptingHelper.EnsureArg<int>(obj);
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.Rename:
				info.Strs = new string[]
				{
					ScriptingHelper.EnsureArg<string>(obj),
					ScriptingHelper.EnsureArg<string>(obj2)
				};
				info.Int = (int)ScriptingHelper.ParseEnum<ScriptingFileOperations>(obj3, true);
				this.InvokeCore(info);
				return this.RemoteObject.ReturnString;
			case ScriptingCommand.Evaluate:
				if (args != null)
				{
					foreach (object obj5 in args)
					{
						if (!ScriptingHelper.IsArgNull(obj5))
						{
							return obj5;
						}
					}
				}
				return null;
			case ScriptingCommand.EvaluateAll:
				if (this.site == CommandSite.Scripting)
				{
					return null;
				}
				if (args == null)
				{
					return null;
				}
				return args[args.Length - 1];
			case ScriptingCommand.Condition:
				if (this.site != CommandSite.Scripting)
				{
					return obj;
				}
				if (ScriptingHelper.EnsureArg<bool>(obj))
				{
					return obj2;
				}
				return obj3;
			case ScriptingCommand.Negative:
				return !ScriptingHelper.EnsureArg<bool>(obj);
			case ScriptingCommand.GetData:
			{
				Tuple<int, object> tuple = this.InvokeInternal(new CommandInfoBase(BarCommand.GetDataInternal, hwnd, ScriptingCommand.GetDataInternal), hwnd, args) as Tuple<int, object>;
				object result;
				if (tuple != null && tuple.Item2 != null && ScriptingHelper.TryDeserializeData(tuple.Item2, (SlotDataType)tuple.Item1, out result))
				{
					return result;
				}
				return null;
			}
			case ScriptingCommand.SetData:
			{
				SlotDataType slotDataType;
				object obj6;
				if (!ScriptingHelper.TrySerializeData(obj, out slotDataType, out obj6))
				{
					throw new ArgumentException("The parameter is not valid for the command.");
				}
				return (bool)this.InvokeInternal(new CommandInfoBase(BarCommand.SetDataInternal, hwnd, ScriptingCommand.SetDataInternal), hwnd, new object[]
				{
					obj6,
					ScriptingHelper.EnsureArg<int>(obj2),
					(int)slotDataType
				});
			}
			case ScriptingCommand.Alert:
				info.Str = ScriptingHelper.ObjectToString(obj);
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.MessageBox:
				info.Str = ScriptingHelper.EnsureArg<string>(obj);
				info.Ints = new int[]
				{
					(int)ScriptingHelper.ParseEnum<MessageBoxButtons>(obj2, true),
					(int)ScriptingHelper.ParseEnum<MessageBoxIcon>(obj3, true)
				};
				this.InvokeCore(info);
				return this.RemoteObject.ReturnInt32;
			case ScriptingCommand.InputBox:
				info.Str = ScriptingHelper.EnsureArg<string>(obj);
				info.Strs = new string[]
				{
					info.Str,
					ScriptingHelper.EnsureArg<string>(obj2)
				};
				info.Bool = ScriptingHelper.EnsureArg<bool>(obj3);
				this.InvokeCore(info);
				return this.RemoteObject.ReturnString;
			case ScriptingCommand.PlaySound:
				info.Object = obj;
				info.Bool = info.Scripting;
				CommandInvoker.InvokeNeutral(info, hwnd);
				goto IL_DC1;
			case ScriptingCommand.SetHiddenFileVisible:
				info.Ints = new int[]
				{
					ScriptingHelper.EnsureArg<bool>(obj) ? 1 : 0,
					1
				};
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.SetSuperHiddenFileVisible:
				info.Ints = new int[]
				{
					ScriptingHelper.EnsureArg<bool>(obj) ? 3 : 0,
					3
				};
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.IsHiddenFileVisible:
				info.Int = 1;
				this.InvokeCore(info);
				return this.RemoteObject.ReturnBoolean;
			case ScriptingCommand.IsSuperHiddenFileVisible:
				info.Int = 3;
				this.InvokeCore(info);
				return this.RemoteObject.ReturnBoolean;
			case ScriptingCommand.Sort:
				info.Str = ScriptingHelper.EnsureArg<string>(obj);
				info.Int = ScriptingHelper.EnsureArg<int>(obj2);
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.NoOp:
				return null;
			case ScriptingCommand.DeleteMRU:
				info.Int = (int)ScriptingHelper.ParseEnum<ShellMRU>(obj, true);
				this.InvokeCore(info);
				goto IL_DC1;
			case ScriptingCommand.EvaluateByModifierKeys:
				if (this.site == CommandSite.Scripting)
				{
					if (args != null)
					{
						int num = ScriptingHelper.ArgIndexFromModifierKeys(Control.ModifierKeys);
						if (args.Length > num)
						{
							return args[num];
						}
					}
					return null;
				}
				return obj;
			case ScriptingCommand.GetModifierKeys:
				return ScriptingHelper.ArgIndexFromModifierKeys(Control.ModifierKeys);
			case ScriptingCommand.GetSort:
				info.Int = ScriptingHelper.EnsureArg<int>(obj);
				info.TargetView = (TargetView)ScriptingHelper.ParseEnum<ScriptingView>(obj2, true);
				this.InvokeCore(info);
				return this.RemoteObject.ReturnString;
			case ScriptingCommand.GetSortDirection:
				info.TargetView = (TargetView)ScriptingHelper.ParseEnum<ScriptingView>(obj, true);
				this.InvokeCore(info);
				return this.RemoteObject.ReturnInt32;
			case ScriptingCommand.OpenFileDialog:
				info.Int = (int)ScriptingHelper.ParseEnum<ScriptingDialogOptions>(obj4, true);
				info.Strs = new string[]
				{
					ScriptingHelper.EnsureArg<string>(obj),
					ScriptingHelper.EnsureArg<string>(obj3),
					ScriptingHelper.EnsureArg<string>(obj2)
				};
				this.InvokeCore(info);
				if ((info.Int & 1) == 0)
				{
					return this.RemoteObject.ReturnString;
				}
				if (this.RemoteObject.ReturnStringArray == null)
				{
					return null;
				}
				return new Scripting.QCollection(this.RemoteObject.ReturnStringArray);
			case ScriptingCommand.SaveFileDialog:
				info.Int = (int)ScriptingHelper.ParseEnum<ScriptingDialogOptions>(obj4, true);
				info.Strs = new string[]
				{
					ScriptingHelper.EnsureArg<string>(obj),
					ScriptingHelper.EnsureArg<string>(obj3),
					ScriptingHelper.EnsureArg<string>(obj2)
				};
				this.InvokeCore(info);
				return this.RemoteObject.ReturnString;
			case ScriptingCommand.FolderBrowserDialog:
				info.Int = (int)ScriptingHelper.ParseEnum<ScriptingDialogOptions>(obj3, true);
				info.Strs = new string[]
				{
					ScriptingHelper.EnsureArg<string>(obj),
					ScriptingHelper.EnsureArg<string>(obj2)
				};
				this.InvokeCore(info);
				return this.RemoteObject.ReturnString;
			case ScriptingCommand.GetCommandName:
				try
				{
					return ScriptingHelper.ParseEnum<ScriptingCommand>(obj, false).ToString();
				}
				catch
				{
					goto IL_DC1;
				}
				break;
			case ScriptingCommand.ClearPreviewCache:
				break;
			case ScriptingCommand.Equals:
				return ScriptingHelper.ArgsEquals(obj, obj2);
			case ScriptingCommand.LargerThan:
			case ScriptingCommand.LargerOrEqual:
				return ScriptingHelper.CompareArgs(obj, obj2, info.ScriptingCommand == ScriptingCommand.LargerOrEqual);
			case ScriptingCommand.CreateSymbolicLink:
			{
				string pathLink = ScriptingHelper.EnsureArg<string>(obj);
				string pathTarget = ScriptingHelper.EnsureArg<string>(obj2);
				LinkType type = ScriptingHelper.ParseEnum<LinkType>(obj3, LinkType.SymbolicLink, true);
				Link.Create(pathLink, pathTarget, type);
				return null;
			}
			default:
				switch (scriptingCommand)
				{
				case ScriptingCommand.GetSelectionInDesktop:
					this.InvokeCore(info);
					return this.RemoteObject.ReturnStringArray;
				case ScriptingCommand.SetSelectionInDesktop:
					info.Strs = ScriptingHelper.EnsureArg<string[]>(obj);
					this.InvokeCore(info);
					return null;
				case ScriptingCommand.GetDataInternal:
					info.Int = ScriptingHelper.EnsureArg<int>(obj);
					this.InvokeCore(info);
					if (this.RemoteObject.ReturnBoolean)
					{
						return Tuple.Create<int, object>(this.RemoteObject.ReturnInt32, this.RemoteObject.ReturnObject);
					}
					return null;
				case ScriptingCommand.SetDataInternal:
					info.Object = obj;
					info.Ints = new int[]
					{
						ScriptingHelper.EnsureArg<int>(obj2),
						ScriptingHelper.EnsureArg<int>(obj3)
					};
					this.InvokeCore(info);
					return this.RemoteObject.ReturnBoolean;
				case ScriptingCommand.DebugGetType:
					MessageBox.Show(obj.GetType().ToString());
					goto IL_DC1;
				case ScriptingCommand.GetEventData:
				{
					info.Int = ScriptingHelper.EnsureArg<int>(obj);
					this.InvokeCore(info);
					if (!this.RemoteObject.ReturnBoolean)
					{
						return null;
					}
					Tuple<int, object> tuple2 = Tuple.Create<int, object>(this.RemoteObject.ReturnInt32, this.RemoteObject.ReturnObject);
					object result2;
					if (tuple2.Item2 != null && ScriptingHelper.TryDeserializeData(tuple2.Item2, (SlotDataType)tuple2.Item1, out result2))
					{
						return result2;
					}
					return null;
				}
				case ScriptingCommand.GetEventSource:
				case ScriptingCommand.GetEventKeyState:
				case ScriptingCommand.GetEventTargetView:
					info.Int = ScriptingHelper.EnsureArg<int>(obj);
					this.InvokeCore(info);
					return this.RemoteObject.ReturnInt32;
				case ScriptingCommand.GetEventSourceStr:
					info.Int = ScriptingHelper.EnsureArg<int>(obj);
					this.InvokeCore(info);
					return this.RemoteObject.ReturnString;
				case ScriptingCommand.SetReturn:
				{
					SlotDataType slotDataType2;
					object @object;
					if (!ScriptingHelper.TrySerializeData(obj, out slotDataType2, out @object))
					{
						throw new ArgumentException("The parameter is not valid for the command.");
					}
					info.Object = @object;
					info.Ints = new int[]
					{
						ScriptingHelper.EnsureArg<int>(obj2),
						(int)slotDataType2
					};
					this.InvokeCore(info);
					return null;
				}
				default:
					goto IL_DC1;
				}
				break;
			}
			this.InvokeCore(info);
			return null;
			IL_DC1:
			return null;
		}

		protected abstract void InvokeCore(CommandInfoBase info);

		protected ScriptingObject RemoteObject { get; set; }

		public static object[] TranslatePluginArgs(object[] args)
		{
			if (args == null)
			{
				return null;
			}
			object[] array = new object[args.Length];
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i] != null)
				{
					TabBarBase.TabWrapper tabWrapper = args[i] as TabBarBase.TabWrapper;
					if (tabWrapper != null)
					{
						array[i] = tabWrapper.ID;
					}
					else if (args[i] is IntPtr)
					{
						IntPtr intPtr = InstanceManager.ExplorerManagerFromExplorer((IntPtr)args[i]);
						if (intPtr != IntPtr.Zero)
						{
							array[i] = Scripting.Window.Instance(intPtr);
						}
					}
					else if (args[i] is string)
					{
						array[i] = args[i];
					}
					else
					{
						IEnumerable enumerable = args[i] as IEnumerable;
						if (enumerable != null)
						{
							List<string> list = new List<string>();
							foreach (object obj in enumerable)
							{
								list.Add((obj != null) ? obj.ToString() : "null");
							}
							array[i] = new Scripting.QCollection(list);
						}
						else
						{
							array[i] = args[i];
						}
					}
				}
			}
			return array;
		}

		public static object TranslateScriptingReturn(object ret, ExplorerManager em)
		{
			Scripting.Tab tab = ret as Scripting.Tab;
			if (tab != null)
			{
				if (em != null && em.Toolbars.IsTabBarAvailable)
				{
					return TabBarBase.TabWrapper.CreateTabWrapper(tab.ID, em.Toolbars.TabBar);
				}
				return null;
			}
			else
			{
				Scripting.Window window = ret as Scripting.Window;
				if (window != null)
				{
					return window.Handle;
				}
				Scripting.TabCollection tabCollection = ret as Scripting.TabCollection;
				if (tabCollection != null)
				{
					if (em != null && em.Toolbars.IsTabBarAvailable)
					{
						return (from t in tabCollection.InnerCollection.OfType<Scripting.Tab>()
						select TabBarBase.TabWrapper.CreateTabWrapper(t.ID, em.Toolbars.TabBar)).ToList<TabBarBase.TabWrapper>();
					}
					return null;
				}
				else
				{
					Scripting.WindowCollection windowCollection = ret as Scripting.WindowCollection;
					if (windowCollection != null)
					{
						return (from w in windowCollection.InnerCollection.OfType<Scripting.Window>()
						select w.Handle).ToList<IntPtr>();
					}
					return ret;
				}
			}
		}

		protected static int makeIDFromArg(object arg)
		{
			Scripting.Tab tab = arg as Scripting.Tab;
			int result;
			if (tab != null)
			{
				result = tab.ID;
			}
			else if (ScriptingHelper.IsArgNullOrEmpty(arg))
			{
				result = -1;
			}
			else
			{
				result = ScriptingHelper.EnsureArg<int>(arg);
			}
			return result;
		}

		protected CommandSite site;
	}
}
