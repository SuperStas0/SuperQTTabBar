using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Schedulers;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("BE01D817-0157-4951-82AD-2067C44C5312")]
	public sealed class Scripting
	{
		internal static string RemotingPortName
		{
			get
			{
				if (Scripting.portName == null)
				{
					Scripting.portName = "QTTaBarScripting_" + Environment.UserName.GetMD5Hash();
				}
				return Scripting.portName;
			}
		}

		public Scripting()
		{
			Application.EnableVisualStyles();
			try
			{
				this.initialWindow = this.ActiveWindow;
			}
			catch
			{
			}
		}

		Scripting.Window findFirstWindow()
		{
			Scripting.QCollection windows = this.Windows;
			if (windows.Count > 0)
			{
				return (Scripting.Window)windows.Item(0);
			}
			return null;
		}

		public void Alert(object s, object window = null)
		{
			string text = ScriptingHelper.IsArgNull(s) ? "null" : ScriptingHelper.ObjectToString(s);
			Scripting.Window window2 = window as Scripting.Window;
			if (window2 == null)
			{
				System.Windows.Forms.MessageBox.Show(text, "QTTabBar", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
				return;
			}
			System.Windows.Forms.MessageBox.Show(new Win32Window(window2.ExplorerHandle), text, "QTTabBar");
		}

		public int MessageBox(object text, object buttons = null, object icon = null, object window = null)
		{
			string text2 = ScriptingHelper.IsArgNull(text) ? "null" : text.ToString();
			Scripting.Window window2 = window as Scripting.Window;
			if (window2 == null)
			{
				return (int)System.Windows.Forms.MessageBox.Show(text2, "QTTabBar", ScriptingHelper.ParseEnum<MessageBoxButtons>(buttons, true), ScriptingHelper.ParseEnum<MessageBoxIcon>(icon, true));
			}
			return (int)System.Windows.Forms.MessageBox.Show(new Win32Window(window2.ExplorerHandle), text2, "QTTabBar", ScriptingHelper.ParseEnum<MessageBoxButtons>(buttons, true), ScriptingHelper.ParseEnum<MessageBoxIcon>(icon, true));
		}

		public object InputBox(object text, object defaultText = null, object fPassword = null, object window = null)
		{
			IWin32Window window2 = null;
			Scripting.Window window3 = window as Scripting.Window;
			if (window3 != null)
			{
				window2 = new Win32Window(window3.ExplorerHandle);
			}
			return QTTabBarLib.InputBox.Show(window2, ScriptingHelper.EnsureArg<string>(text), ScriptingHelper.EnsureArg<string>(defaultText), ScriptingHelper.EnsureArg<bool>(fPassword));
		}

		public void MessageForm(object text, object duration = null, object icon = null, object window = null)
		{
			string text2 = ScriptingHelper.IsArgNull(text) ? "null" : text.ToString();
			int num = ScriptingHelper.IsArgNull(duration) ? 10000 : ScriptingHelper.EnsureArg<int>(duration);
			MessageBoxIcon messageBoxIcon = ScriptingHelper.ParseEnum<MessageBoxIcon>(icon, true);
			Scripting.Window window2 = window as Scripting.Window;
			if (window2 == null)
			{
				Config.Initialize(false);
				QTTabBarLib.MessageForm.ShowWithoutStringResource(IntPtr.Zero, text2, "QTTabBar", messageBoxIcon, num, true, true);
				return;
			}
			window2.InvokeCommand(ScriptingCommand.ShowMessageForm, text2, num, messageBoxIcon, null, null, null, null, null);
		}

		public void Sleep(object msec)
		{
			Thread.Sleep(ScriptingHelper.EnsureArg<int>(msec));
		}

		public Scripting.Window ActiveWindow
		{
			get
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						IntPtr intPtr = RegistryUtil.ReadPtr("ExplorerManager", registryKey);
						if (intPtr != IntPtr.Zero && PInvoke.IsWindow(intPtr))
						{
							return Scripting.Window.Instance(intPtr);
						}
					}
				}
				return null;
			}
		}

		public object FocusedWindow
		{
			get
			{
				if (WindowUtil.DesktopHasFocus)
				{
					return this.DesktopWindow;
				}
				Scripting.Window activeWindow = this.ActiveWindow;
				if (activeWindow != null && (IntPtr)activeWindow.InvokeCommand(ScriptingCommand.GetExplorer, null, null, null, null, null, null, null, null) == PInvoke.GetForegroundWindow())
				{
					return activeWindow;
				}
				return null;
			}
		}

		public Scripting.Desktop DesktopWindow
		{
			get
			{
				return Scripting.Desktop.Instance;
			}
		}

		public Scripting.QCollection Windows
		{
			get
			{
				return new Scripting.WindowCollection();
			}
		}

		public Scripting.QCollection Arguments
		{
			get
			{
				return new Scripting.QCollection(Environment.GetCommandLineArgs());
			}
		}

		public string CurrentDirectory
		{
			get
			{
				return Environment.CurrentDirectory;
			}
		}

		public Scripting.QCollection NewCollection()
		{
			return new Scripting.QCollection(null);
		}

		public Scripting.QCollection NewCollectionFromItems(params object[] obj)
		{
			return new Scripting.QCollection(obj);
		}

		public Scripting.Window Open(object arg, object view = null)
		{
			return this.OpenCore(arg, false, view);
		}

		public Scripting.Window OpenWindow(object arg, object view = null)
		{
			return this.OpenCore(arg, true, view);
		}

		Scripting.Window OpenCore(object arg, bool fNewWindow, object view)
		{
			List<string> list = null;
			Scripting.QCollection qcollection;
			if (ScriptingHelper.TryCastArgument<Scripting.QCollection>(arg, out qcollection))
			{
				list = new List<string>(qcollection.ToStringList());
			}
			else
			{
				string[] array = ScriptingHelper.SplitQuotedStrings(arg);
				if (array != null)
				{
					list = array.ToList<string>();
				}
				else
				{
					string text = ScriptingHelper.EnsureArg<string>(arg);
					if (!string.IsNullOrEmpty(text))
					{
						list = new List<string>
						{
							text
						};
					}
				}
			}
			if (list == null)
			{
				throw new ArgumentException("The parameter is not valid for the command.");
			}
			if (list.Count > 0)
			{
				List<ItemIDList> idls = new List<ItemIDList>();
				foreach (string path in list)
				{
					using (ShellItem shellItem = new ShellItem(path, IntPtr.Zero, ResolveOption.ModalUI, Resolver.InitializeResolverLongTimeout()))
					{
						if (shellItem.Available && shellItem.IsFolder)
						{
							idls.Add(shellItem);
						}
					}
				}
				if (idls.Count > 0)
				{
					TargetView targetView = (TargetView)(ScriptingHelper.IsArgNull(view) ? ScriptingView.None : ScriptingHelper.ParseEnum<ScriptingView>(view, true));
					Task<IntPtr> task = Task<IntPtr>.Factory.StartNew(delegate()
					{
						IntPtr zero = IntPtr.Zero;
						Config.Initialize(false);
						bool flag = Config.Bool(Scts.MoveCaptorWindow);
						Point pntScreen = flag ? Control.MousePosition : Point.Empty;
						if ((fNewWindow || !ExplorerOpener.Delegate(idls, pntScreen, out zero, targetView, (BarCommandOptions)0)) && ExplorerOpener.PerformAndGet(idls, out zero, targetView) && flag)
						{
							WindowUtil.MoveWindow(zero, pntScreen);
						}
						return zero;
					}, CancellationToken.None, TaskCreationOptions.None, StaTaskScheduler.One);
					if (task.Result != IntPtr.Zero)
					{
						return Scripting.Window.Instance(task.Result);
					}
				}
			}
			return null;
		}

		public Scripting.Window OpenGroup(object groupName, object view = null)
		{
			return this.OpenGroupCore(groupName, false, view);
		}

		public Scripting.Window OpenGroupWindow(object groupName, object view = null)
		{
			return this.OpenGroupCore(groupName, true, view);
		}

		Scripting.Window OpenGroupCore(object arg, bool fNewWindow, object view)
		{
			List<string> groups = null;
			Scripting.QCollection qcollection;
			if (ScriptingHelper.TryCastArgument<Scripting.QCollection>(arg, out qcollection))
			{
				groups = new List<string>(qcollection.ToStringList());
			}
			else
			{
				string text = ScriptingHelper.EnsureArg<string>(arg);
				if (!string.IsNullOrEmpty(text))
				{
					groups = new List<string>
					{
						text
					};
				}
			}
			if (groups != null && groups.Count > 0)
			{
				TargetView targetView = (TargetView)(ScriptingHelper.IsArgNull(view) ? ScriptingView.None : ScriptingHelper.ParseEnum<ScriptingView>(view, true));
				Task<IntPtr> task = Task<IntPtr>.Factory.StartNew(delegate()
				{
					Config.Initialize(false);
					bool flag = Config.Bool(Scts.MoveCaptorWindow);
					Point pntScreen = flag ? Control.MousePosition : Point.Empty;
					IntPtr intPtr;
					if ((fNewWindow || !ExplorerOpener.Delegate(groups, pntScreen, out intPtr, targetView, (BarCommandOptions)0)) && ExplorerOpener.PerformAndGet(groups, out intPtr, targetView) && flag)
					{
						WindowUtil.MoveWindow(intPtr, pntScreen);
					}
					return intPtr;
				}, CancellationToken.None, TaskCreationOptions.None, StaTaskScheduler.One);
				if (task.Result != IntPtr.Zero)
				{
					return Scripting.Window.Instance(task.Result);
				}
			}
			return null;
		}

		public void CloseAllWindows()
		{
			this.Windows.InnerCollection.ForEach(delegate(object w)
			{
				((Scripting.Window)w).Close();
			});
		}

		public object InvokeCommand(object oCommand, object arg1 = null, object arg2 = null, object arg3 = null, object arg4 = null, object arg5 = null, object arg6 = null, object arg7 = null, object arg8 = null)
		{
			object[] array = new object[]
			{
				arg1,
				arg2,
				arg3,
				arg4,
				arg5,
				arg6,
				arg7,
				arg8
			};
			ScriptingCommand scriptingCommand = ScriptingHelper.ParseEnum<ScriptingCommand>(oCommand, false);
			if (!ScriptingHelper.IsValidCommad(scriptingCommand))
			{
				return null;
			}
			if (scriptingCommand <= ScriptingCommand.GetClipboard)
			{
				if (scriptingCommand <= ScriptingCommand.CloseWindow)
				{
					switch (scriptingCommand)
					{
					case ScriptingCommand.NewTab:
						return this.Open(arg1, ScriptingHelper.ParseEnum<ScriptingView>(arg3, true));
					case ScriptingCommand.NewWindow:
						return this.Open(arg1, ScriptingHelper.ParseEnum<ScriptingView>(arg2, true));
					case ScriptingCommand.OpenInPlace:
					{
						Scripting.Window window = this.findFirstWindow();
						if (window != null)
						{
							window.InvokeCommand(oCommand, arg1, arg2, null, null, null, null, null, null);
						}
						return null;
					}
					case ScriptingCommand.BrowseFolder:
					case ScriptingCommand.BrowseFolderAndOpenNew:
						using (ShellItem shellItem = new ShellItem(ScriptingHelper.EnsureArg<string>(arg1)))
						{
							using (FolderBrowserDialogEx folderBrowserDialogEx = new FolderBrowserDialogEx())
							{
								folderBrowserDialogEx.InitialFolder = shellItem.PIDL;
								if (DialogResult.OK == folderBrowserDialogEx.ShowDialog(IntPtr.Zero))
								{
									using (ShellItem shellItem2 = new ShellItem(folderBrowserDialogEx.PIDL, true))
									{
										if (shellItem2.HasPath)
										{
											ScriptingView scriptingView = ScriptingHelper.ParseEnum<ScriptingView>(arg2, true);
											if (scriptingCommand == ScriptingCommand.BrowseFolder)
											{
												return this.Open(shellItem2.Path, scriptingView);
											}
											return this.OpenWindow(shellItem2.Path, scriptingView);
										}
									}
								}
							}
						}
						return null;
					case ScriptingCommand.GoUpOneLevel:
					case ScriptingCommand.SetActiveTab:
					case ScriptingCommand.ActivateTabByIndex:
					case ScriptingCommand.ActivateRecentTab:
					case ScriptingCommand.UndoClosedTab:
						goto IL_9FC;
					case ScriptingCommand.SearchFolder:
						this.Open("::{9343812E-1C37-4A49-A12E-4B2D810D956B}", null);
						goto IL_9FC;
					case ScriptingCommand.Group:
						return this.OpenGroupCore(arg1, ScriptingHelper.EnsureArg<bool>(arg2), ScriptingHelper.IsArgNull(arg3) ? ScriptingView.None : ScriptingHelper.ParseEnum<ScriptingView>(arg3, true));
					case ScriptingCommand.ReplaceByGroup:
					{
						Scripting.Window window2 = this.findFirstWindow();
						if (window2 != null)
						{
							window2.InvokeCommand(oCommand, arg1, arg2, null, null, null, null, null, null);
							goto IL_9FC;
						}
						goto IL_9FC;
					}
					case ScriptingCommand.RestoreTabs:
						Process.Start(QEnvironment.RestoreWindowExePath);
						return null;
					default:
					{
						if (scriptingCommand != ScriptingCommand.CloseWindow)
						{
							goto IL_9FC;
						}
						Scripting.Window window3 = arg1 as Scripting.Window;
						if (window3 != null)
						{
							window3.InvokeCommand(scriptingCommand, null, null, null, null, null, null, null, null);
							goto IL_9FC;
						}
						goto IL_9FC;
					}
					}
				}
				else
				{
					switch (scriptingCommand)
					{
					case ScriptingCommand.CreateGroup:
					case ScriptingCommand.CreateApplicationLauncher:
						break;
					case ScriptingCommand.CreateGroupFromTab:
						goto IL_9FC;
					case ScriptingCommand.GetApplicationLauncher:
					{
						string text = ScriptingHelper.EnsureArg<string>(arg1);
						if (!string.IsNullOrEmpty(text))
						{
							return LauncherManager.Get(text);
						}
						goto IL_9FC;
					}
					case ScriptingCommand.LaunchApplication:
						CommandInvoker.InvokeNeutral(new CommandInfoBase(BarCommand.LaunchApplication, IntPtr.Zero, ScriptingCommand.LaunchApplication)
						{
							Str = ScriptingHelper.EnsureArg<string>(arg1)
						}, IntPtr.Zero);
						goto IL_9FC;
					default:
						if (scriptingCommand != ScriptingCommand.GetClipboard)
						{
							goto IL_9FC;
						}
						return Clipboard.GetText();
					}
				}
			}
			else if (scriptingCommand <= ScriptingCommand.GetOSVersion)
			{
				if (scriptingCommand != ScriptingCommand.SetClipboard)
				{
					switch (scriptingCommand)
					{
					case ScriptingCommand.CreateNewFolder:
					{
						string text2 = ScriptingHelper.EnsureArg<string>(arg1);
						if (string.IsNullOrEmpty(text2))
						{
							text2 = ShellMethods.MakeNewItemName(FileItemType.Folder);
						}
						DirectoryInfo directoryInfo = Directory.CreateDirectory(text2);
						if (ScriptingHelper.EnsureArg<bool>(arg2))
						{
							this.Open(directoryInfo.FullName, ScriptingHelper.ParseEnum<ScriptingView>(arg3, true));
						}
						return directoryInfo.FullName;
					}
					case ScriptingCommand.CreateNewFile:
					{
						string text3 = ScriptingHelper.EnsureArg<string>(arg1);
						if (string.IsNullOrEmpty(text3))
						{
							text3 = ShellMethods.MakeNewItemName(FileItemType.TextFile);
						}
						if (Path.IsPathRooted(text3))
						{
							return FileOperationHelper.CreateNewFileFromPath(null, text3, ScriptingHelper.EnsureArg<bool>(arg3), true);
						}
						return FileOperationHelper.CreateNewFileFromPath(this.CurrentDirectory, text3, ScriptingHelper.EnsureArg<bool>(arg3), true);
					}
					case ScriptingCommand.ShowProperties:
					{
						string text4 = ScriptingHelper.EnsureArg<string>(arg1);
						if (string.IsNullOrEmpty(text4))
						{
							goto IL_9FC;
						}
						using (ShellItem shellItem3 = new ShellItem(text4))
						{
							if (shellItem3.Available)
							{
								ShellMethods.ShowProperties(shellItem3.IDL, IntPtr.Zero);
							}
							goto IL_9FC;
						}
						break;
					}
					case ScriptingCommand.DeleteSelectedFiles:
					case ScriptingCommand.RenameTab:
					case ScriptingCommand.DeleteTab:
					case ScriptingCommand.ClipboardTab:
					case ScriptingCommand.GetCurrentView:
					case ScriptingCommand.SetCurrentView:
					case ScriptingCommand.Export:
					case ScriptingCommand.Import:
					case ScriptingCommand.Option:
					case ScriptingCommand.SelectFromCursor:
					case ScriptingCommand.GetData:
					case ScriptingCommand.SetData:
					case ScriptingCommand.Sort:
					case ScriptingCommand.NoOp:
					case ScriptingCommand.PasteInto:
					case ScriptingCommand.GetSort:
					case ScriptingCommand.GetSortDirection:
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
					case ScriptingCommand.GetCommandName:
					case ScriptingCommand.GetColumnWidth:
					case ScriptingCommand.SetColumnWidth:
					case ScriptingCommand.ClearPreviewCache:
					case ScriptingCommand.ScrollView:
					case ScriptingCommand.GetWindowDpi:
					case ScriptingCommand.GetDpiFromPoint:
					case ScriptingCommand.CreateSymbolicLink:
					case ScriptingCommand.SetClipboardSelectionPathsUNC:
					case ScriptingCommand.SetClipboardCurrentPathUNC:
					case ScriptingCommand.SetClipboardAllTabPathsUNC:
						goto IL_9FC;
					case ScriptingCommand.ComputeFileHash:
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
					case ScriptingCommand.GetVersion:
					case ScriptingCommand.GetPluginLibVersion:
					case ScriptingCommand.GetSystemDpi:
					case ScriptingCommand.GetOSVersion:
						goto IL_97C;
					case ScriptingCommand.Run:
						break;
					case ScriptingCommand.Rename:
						return Task<string>.Factory.StartNew(delegate()
						{
							CommandInfoBase commandInfoBase = new CommandInfoBase(BarCommand.RenameItem);
							commandInfoBase.Strs = new string[]
							{
								ScriptingHelper.EnsureArg<string>(arg1),
								ScriptingHelper.EnsureArg<string>(arg2)
							};
							commandInfoBase.Int = (int)ScriptingHelper.ParseEnum<ScriptingFileOperations>(arg3, true);
							CommandInvoker.InvokeNeutral(commandInfoBase, IntPtr.Zero);
							return commandInfoBase.ReturnString;
						}, CancellationToken.None, TaskCreationOptions.None, StaTaskScheduler.One).Result;
					case ScriptingCommand.Evaluate:
						foreach (object obj in array)
						{
							if (!ScriptingHelper.IsArgNull(obj))
							{
								return obj;
							}
						}
						return null;
					case ScriptingCommand.EvaluateAll:
						return null;
					case ScriptingCommand.Condition:
						if (ScriptingHelper.EnsureArg<bool>(arg1))
						{
							return arg2;
						}
						return arg3;
					case ScriptingCommand.Negative:
						return !ScriptingHelper.EnsureArg<bool>(arg1);
					case ScriptingCommand.Alert:
						this.Alert(arg1, null);
						goto IL_9FC;
					case ScriptingCommand.MessageBox:
						return this.MessageBox(arg1, arg2, arg3, null);
					case ScriptingCommand.InputBox:
						return this.InputBox(arg1, arg2, arg3, null);
					case ScriptingCommand.PlaySound:
						CommandInvoker.InvokeNeutral(new CommandInfoBase(BarCommand.PlaySound, IntPtr.Zero, ScriptingCommand.PlaySound)
						{
							Object = arg1,
							Bool = true
						}, IntPtr.Zero);
						goto IL_9FC;
					case ScriptingCommand.RefreshIconCache:
						ShellCleaner.ClearIconCache();
						goto IL_9FC;
					case ScriptingCommand.RefreshFolderSettings:
						ShellCleaner.ClearFolderStates();
						goto IL_9FC;
					case ScriptingCommand.SetHiddenFileVisible:
						ShellSettings.SetFolderOptions(ScriptingHelper.EnsureArg<bool>(arg1) ? FolderOptionValues.ShowHidden : ((FolderOptionValues)0), FolderOptionValues.ShowHidden);
						goto IL_9FC;
					case ScriptingCommand.SetSuperHiddenFileVisible:
						ShellSettings.SetFolderOptions(ScriptingHelper.EnsureArg<bool>(arg1) ? FolderOptionValues.ShowSuperHidden : ((FolderOptionValues)0), FolderOptionValues.ShowSuperHidden);
						goto IL_9FC;
					case ScriptingCommand.IsHiddenFileVisible:
						return ShellSettings.GetFolderOptions(FolderOptionValues.ShowHidden);
					case ScriptingCommand.IsSuperHiddenFileVisible:
						return ShellSettings.GetFolderOptions(FolderOptionValues.ShowSuperHidden);
					case ScriptingCommand.SaveDesktopIconPos:
						ShellExtHelper.InitializeStringResource();
						ShellUtils.SaveDesktopIconPositions(null, ScriptingHelper.EnsureArg<string>(arg1));
						goto IL_9FC;
					case ScriptingCommand.LoadDesktopIconPos:
						ShellExtHelper.InitializeStringResource();
						ShellUtils.LoadDesktopIconPositions(null, ScriptingHelper.EnsureArg<string>(arg1));
						goto IL_9FC;
					case ScriptingCommand.DeleteMRU:
						ShellCleaner.DeleteMRU(ScriptingHelper.ParseEnum<ShellMRU>(arg1, true));
						goto IL_9FC;
					case ScriptingCommand.EvaluateByModifierKeys:
						return array[ScriptingHelper.ArgIndexFromModifierKeys(Control.ModifierKeys)];
					case ScriptingCommand.GetModifierKeys:
						return ScriptingHelper.ArgIndexFromModifierKeys(Control.ModifierKeys);
					case ScriptingCommand.AnalyzeFolder:
						AppLauncher.ExecuteDirectoryAnalyzer(ScriptingHelper.EnsureArg<string>(arg1));
						goto IL_9FC;
					case ScriptingCommand.EditAttributes:
						AppLauncher.ExecuteAttributeEditor(ScriptingHelper.EnsureArg<string>(arg1));
						goto IL_9FC;
					case ScriptingCommand.Equals:
					{
						if (arg1 == null)
						{
							return arg2 == null;
						}
						if (arg2 == null)
						{
							return false;
						}
						string a;
						string b;
						if (ScriptingHelper.TryCastArgument<string>(arg1, out a) && ScriptingHelper.TryCastArgument<string>(arg2, out b))
						{
							return string.Equals(a, b, StringComparison.CurrentCulture);
						}
						int num;
						int num2;
						if (ScriptingHelper.TryCastArgument<int>(arg1, out num) && ScriptingHelper.TryCastArgument<int>(arg2, out num2))
						{
							return num == num2;
						}
						return arg1 == arg2;
					}
					case ScriptingCommand.LargerThan:
					case ScriptingCommand.LargerOrEqual:
					{
						if (arg1 == null || arg2 == null)
						{
							return false;
						}
						int num3;
						int num4;
						if (ScriptingHelper.TryCastArgument<int>(arg1, out num3) && ScriptingHelper.TryCastArgument<int>(arg2, out num4))
						{
							return (scriptingCommand == ScriptingCommand.LargerThan) ? (num3 > num4) : (num3 >= num4);
						}
						throw new ArgumentException("The parameter is not valid for the command.");
					}
					default:
						goto IL_9FC;
					}
					string[] array3 = ScriptingHelper.ExtractQCollectionToStrings(arg1);
					if (array3 == null)
					{
						string text5 = ScriptingHelper.EnsureArg<string>(arg1);
						if (string.IsNullOrWhiteSpace(text5))
						{
							throw new ArgumentException("The first parameter is not valid for the command.");
						}
						array3 = new string[]
						{
							text5
						};
					}
					else if (array3.Length == 0 || string.IsNullOrEmpty(array3[0]))
					{
						throw new ArgumentException("The first parameter is not valid for the command.");
					}
					return AppLauncher.Execute(new MenuItemArguments(array3[0], (array3.Length > 1) ? (ScriptingHelper.EnsureArg<string>(array3[1]) ?? string.Empty) : string.Empty, (array3.Length > 2) ? (ScriptingHelper.EnsureArg<string>(array3[2]) ?? string.Empty) : string.Empty, 0, MenuGenre.None)
					{
						WindowStyle = (ScriptingHelper.IsArgNull(arg2) ? SHOWWINDOW.SHOWNORMAL : ScriptingHelper.ParseEnum<SHOWWINDOW>(arg2, false)),
						WaitOnReturn = ScriptingHelper.EnsureArg<bool>(arg3),
						Scripting = true
					}, IntPtr.Zero, TokenReplacer.Null);
				}
				Clipboard.SetText(ScriptingHelper.EnsureArg<string>(arg1));
				goto IL_9FC;
			}
			else
			{
				if (scriptingCommand != ScriptingCommand.Undo && scriptingCommand != ScriptingCommand.Redo)
				{
					goto IL_9FC;
				}
				IntPtr desktopShellView = WindowUtil.GetDesktopShellView();
				if (desktopShellView != IntPtr.Zero)
				{
					PInvoke.SendMessage(desktopShellView, 273, (int)scriptingCommand, 0);
					goto IL_9FC;
				}
				goto IL_9FC;
			}
			IL_97C:
			return ScriptingCommandInvokerProxy.Invoke(new CommandInfoBase(ScriptingCommandTable.Items[(int)scriptingCommand], IntPtr.Zero, scriptingCommand)
			{
				Scripting = true
			}, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
			IL_9FC:
			return null;
		}

		public object GetSystemInformation(string name)
		{
			try
			{
				PropertyInfo property = typeof(SystemInformation).GetProperty(name, BindingFlags.Static | BindingFlags.Public);
				if (property != null)
				{
					return property.GetValue(null, null);
				}
			}
			catch
			{
			}
			return null;
		}

		public string GetFolderPath(object folder)
		{
			if (folder is int)
			{
				if (Enum.IsDefined(typeof(Environment.SpecialFolder), folder))
				{
					return Environment.GetFolderPath((Environment.SpecialFolder)folder);
				}
				return null;
			}
			else
			{
				string text = folder as string;
				Environment.SpecialFolder folder2;
				if (text != null && Enum.TryParse<Environment.SpecialFolder>(text, true, out folder2))
				{
					return Environment.GetFolderPath(folder2);
				}
				return null;
			}
		}

		public object GetEventData(object eventDataKey)
		{
			Scripting.Window activeWindow = this.ActiveWindow;
			if (activeWindow != null)
			{
				return activeWindow.InvokeCommand(ScriptingCommand.GetEventData, eventDataKey, null, null, null, null, null, null, null);
			}
			return null;
		}

		public object GetEventSource(object eventDatakey)
		{
			Scripting.Window activeWindow = this.ActiveWindow;
			if (activeWindow != null)
			{
				return activeWindow.InvokeCommand(ScriptingCommand.GetEventSource, eventDatakey, null, null, null, null, null, null, null);
			}
			return EventSource.NotAvailable;
		}

		public object GetEventSourceString(object eventDatakey)
		{
			Scripting.Window activeWindow = this.ActiveWindow;
			if (activeWindow != null)
			{
				return activeWindow.InvokeCommand(ScriptingCommand.GetEventSourceStr, eventDatakey, null, null, null, null, null, null, null);
			}
			return EventSource.NotAvailable.ToString();
		}

		public object GetEventKeyState(object eventDataKey)
		{
			Scripting.Window activeWindow = this.ActiveWindow;
			if (activeWindow != null)
			{
				return activeWindow.InvokeCommand(ScriptingCommand.GetEventKeyState, eventDataKey, null, null, null, null, null, null, null);
			}
			return 0;
		}

		public object GetEventTargetView(object eventDataKey)
		{
			Scripting.Window activeWindow = this.ActiveWindow;
			if (activeWindow != null)
			{
				return activeWindow.InvokeCommand(ScriptingCommand.GetEventTargetView, eventDataKey, null, null, null, null, null, null, null);
			}
			return -1;
		}

		public Scripting.QCollection GetSubItems(object path, object fDisplayName = null)
		{
			return new Scripting.FileCollection(path.ToString(), ScriptingHelper.EnsureArg<bool>(fDisplayName));
		}

		public Scripting.QCollection GetSubFolders(object path, object fDisplayName = null)
		{
			return new Scripting.FileCollection(path.ToString(), ScriptingHelper.EnsureArg<bool>(fDisplayName)).Folders;
		}

		public Scripting.QCollection GetSubFiles(object path, object fDisplayName = null)
		{
			return new Scripting.FileCollection(path.ToString(), ScriptingHelper.EnsureArg<bool>(fDisplayName)).Files;
		}

		public void SetReturn(object obj)
		{
			Scripting.Window window = this.initialWindow ?? this.ActiveWindow;
			if (window != null && window.Alive)
			{
				window.InvokeCommand(ScriptingCommand.SetReturn, obj, PInvoke.GetCurrentProcessId(), null, null, null, null, null, null);
			}
		}

		public string GetTypeString(object obj)
		{
			if (ScriptingHelper.IsArgNull(obj))
			{
				return "null";
			}
			return obj.GetType().ToString();
		}

		static WindowCommandTranslator CommandTranslator
		{
			get
			{
				if (Scripting.translator == null)
				{
					Scripting.translator = new WindowCommandTranslator(ScriptingRemoteClient.GetObject(false), CommandSite.Scripting);
				}
				return Scripting.translator;
			}
		}

		static DesktopCommandTranslator DesktopCommandTranslator
		{
			get
			{
				if (Scripting.translatorForDesktop == null)
				{
					Scripting.translatorForDesktop = new DesktopCommandTranslator(ScriptingRemoteClient.GetObject(true), CommandSite.Scripting);
				}
				return Scripting.translatorForDesktop;
			}
		}

		[Conditional("DEBUG")]
		public void _Debug()
		{
		}

		static WindowCommandTranslator translator;

		static DesktopCommandTranslator translatorForDesktop;

		static string portName;

		internal const string ScriptingProviderUri = "ScriptingProvider";

		internal const string ClientName = "QTTabBarScriptingClient";

		internal const string RedirectClientName = "QTTabBarScriptingRedirectClient";

		Scripting.Window initialWindow;

		[ComVisible(true)]
		public sealed class Window
		{
			internal static Scripting.Window Instance(IntPtr hwnd)
			{
				Scripting.Window window;
				if (Scripting.Window.dic.TryGetValue(hwnd, out window))
				{
					return window;
				}
				window = new Scripting.Window(hwnd);
				Scripting.Window.dic[hwnd] = window;
				return window;
			}

			internal Scripting.Tab GetTabByID(int id)
			{
				if (id <= 0)
				{
					return null;
				}
				Scripting.Tab tab;
				if (this.tabs.TryGetValue(id, out tab))
				{
					return tab;
				}
				tab = new Scripting.Tab(id, this);
				this.tabs[id] = tab;
				return tab;
			}

			internal ScriptingView GetViewFromID(int id)
			{
				this.ThrowIfDisposed();
				return (ScriptingView)this.InvokeCommand(ScriptingCommand.GetViewFromID, id, null, null, null, null, null, null, null);
			}

			internal TargetView TargetViewFromArg(object arg, TargetView targetViewPassed)
			{
				if (targetViewPassed != TargetView.Invalid)
				{
					if (targetViewPassed != TargetView.Plugin)
					{
						try
						{
							if (!ScriptingHelper.IsArgNull(arg))
							{
								return (TargetView)ScriptingHelper.ParseEnum<ScriptingView>(arg, false);
							}
						}
						catch
						{
						}
						return targetViewPassed;
					}
					try
					{
						if (!ScriptingHelper.IsArgNull(arg))
						{
							return (TargetView)ScriptingHelper.ParseEnum<ScriptingView>(arg, false);
						}
					}
					catch
					{
					}
					if (ScriptingHelper.Options[0] != 0)
					{
						return TargetView.Default;
					}
					return (TargetView)this.ActiveView;
				}
				if (!ScriptingHelper.IsArgNull(arg))
				{
					return (TargetView)ScriptingHelper.ParseEnum<ScriptingView>(arg, false);
				}
				if (ScriptingHelper.Options[0] != 0)
				{
					return TargetView.Default;
				}
				return (TargetView)this.ActiveView;
			}

			Window(IntPtr hwnd)
			{
				this.Handle = hwnd;
			}

			internal IntPtr Handle { get; set; }

			internal IntPtr ExplorerHandle
			{
				get
				{
					return (IntPtr)this.InvokeCommand(ScriptingCommand.GetExplorer, null, null, null, null, null, null, null, null);
				}
			}

			internal bool Alive
			{
				get
				{
					return PInvoke.IsWindow(this.Handle);
				}
			}

			public object Text
			{
				get
				{
					return this.InvokeCommand(ScriptingCommand.GetWindowText, null, null, null, null, null, null, null, null);
				}
			}

			public Scripting.Tab ActiveTab
			{
				get
				{
					int num = (int)this.InvokeCommand(ScriptingCommand.GetActiveTab, this.ActiveView, null, null, null, null, null, null, null);
					if (num == -2)
					{
						if (Scripting.Window.tabFallback == null)
						{
							Scripting.Window.tabFallback = new Scripting.Tab(num, this);
						}
						return Scripting.Window.tabFallback;
					}
					if (num != -1)
					{
						return this.GetTabByID(num);
					}
					return null;
				}
			}

			public int ActiveView
			{
				get
				{
					return (int)this.InvokeCommand(ScriptingCommand.GetActiveView, null, null, null, null, null, null, null, null);
				}
			}

			public Scripting.QCollection Tabs
			{
				get
				{
					this.ThrowIfDisposed();
					return new Scripting.TabCollection(this, ScriptingView.Default);
				}
			}

			public Scripting.QCollection GetTabs(object view)
			{
				this.ThrowIfDisposed();
				return new Scripting.TabCollection(this, ScriptingHelper.ParseEnum<ScriptingView>(view, true));
			}

			public Scripting.QCollection AllTabs
			{
				get
				{
					this.ThrowIfDisposed();
					return new Scripting.TabCollection(this, ScriptingView.None);
				}
			}

			public void Close()
			{
				this.InvokeCommand(ScriptingCommand.CloseWindow, null, null, null, null, null, null, null, null);
			}

			public object InvokeCommand(object command, object arg1 = null, object arg2 = null, object arg3 = null, object arg4 = null, object arg5 = null, object arg6 = null, object arg7 = null, object arg8 = null)
			{
				this.ThrowIfDisposed();
				return Scripting.CommandTranslator.InvokeCommand(this, ScriptingHelper.ParseEnum<ScriptingCommand>(command, false), TargetView.Invalid, new object[]
				{
					arg1,
					arg2,
					arg3,
					arg4,
					arg5,
					arg6,
					arg7,
					arg8
				});
			}

			public Scripting.Tab Add(string path, object view = null)
			{
				ScriptingView targetView = ScriptingHelper.ParseEnum<ScriptingView>(view, true);
				int num = this.InsertCore(path, -1, true, false, targetView);
				if (num > 0)
				{
					return this.GetTabByID(num);
				}
				return null;
			}

			public Scripting.Tab Insert(string path, int index = -1, bool fActivate = true, bool fForceNew = false, object view = null)
			{
				ScriptingView targetView = ScriptingHelper.ParseEnum<ScriptingView>(view, true);
				int num = this.InsertCore(path, index, fActivate, fForceNew, targetView);
				if (num > 0)
				{
					return this.GetTabByID(num);
				}
				return null;
			}

			public int IndexOfID(int id)
			{
				if (id > 0)
				{
					ScriptingView viewFromID = this.GetViewFromID(id);
					if (viewFromID != ScriptingView.None)
					{
						Scripting.QCollection qcollection = this.GetTabs(viewFromID);
						if (qcollection != null)
						{
							List<object> innerCollection = qcollection.InnerCollection;
							for (int i = 0; i < innerCollection.Count; i++)
							{
								if (((Scripting.Tab)innerCollection[i]).ID == id)
								{
									return i;
								}
							}
						}
					}
				}
				return -1;
			}

			public Scripting.Tab TabFromID(int id)
			{
				if (id > 0)
				{
					ScriptingView viewFromID = this.GetViewFromID(id);
					if (viewFromID != ScriptingView.None)
					{
						Scripting.QCollection qcollection = this.GetTabs(viewFromID);
						if (qcollection != null)
						{
							return qcollection.InnerCollection.Find((object t) => ((Scripting.Tab)t).ID == id) as Scripting.Tab;
						}
					}
				}
				return null;
			}

			public object SelectedItems
			{
				get
				{
					Scripting.Tab activeTab = this.ActiveTab;
					if (activeTab != null)
					{
						return activeTab.SelectedItems;
					}
					return null;
				}
				set
				{
					Scripting.Tab activeTab = this.ActiveTab;
					if (activeTab != null)
					{
						activeTab.SelectedItems = value;
					}
				}
			}

			public string Path
			{
				get
				{
					Scripting.Tab activeTab = this.ActiveTab;
					if (activeTab != null)
					{
						return activeTab.Path;
					}
					return null;
				}
				set
				{
					Scripting.Tab activeTab = this.ActiveTab;
					if (activeTab != null)
					{
						activeTab.Path = value;
					}
				}
			}

			public bool Active
			{
				get
				{
					return PInvoke.GetForegroundWindow() == this.ExplorerHandle;
				}
				set
				{
					IntPtr explorerHandle = this.ExplorerHandle;
					PInvoke.AllowSetForegroundWindow(explorerHandle);
					PInvoke.SetForegroundWindow(explorerHandle);
				}
			}

			int InsertCore(string path, int index, bool fActivate, bool fForceNew, ScriptingView targetView)
			{
				BarCommandOptions barCommandOptions = BarCommandOptions.IgnoreModKeys;
				if (!fActivate)
				{
					barCommandOptions |= BarCommandOptions.NoActivate;
				}
				if (fForceNew)
				{
					barCommandOptions |= BarCommandOptions.New;
				}
				object obj = this.InvokeCommand(ScriptingCommand.NewTabAt, path, index, (int)barCommandOptions, (int)targetView, null, null, null, null);
				if (obj != null)
				{
					return (int)obj;
				}
				return -1;
			}

			internal void ThrowIfDisposed()
			{
				if (!PInvoke.IsWindow(this.Handle))
				{
					throw new InvalidOperationException("The Explorer window seems to be closed already.");
				}
			}

			public object GetData(int slot = 0)
			{
				return this.InvokeCommand(ScriptingCommand.GetData, slot, null, null, null, null, null, null, null);
			}

			public bool SetData(object data, int slot = 0)
			{
				return (bool)this.InvokeCommand(ScriptingCommand.SetData, data, slot, null, null, null, null, null, null);
			}

			public int Dpi
			{
				get
				{
					return (int)this.InvokeCommand(ScriptingCommand.GetWindowDpi, this, null, null, null, null, null, null, null);
				}
			}

			public object Title
			{
				get
				{
					return this.Text;
				}
			}

			static Dictionary<IntPtr, Scripting.Window> dic = new Dictionary<IntPtr, Scripting.Window>();

			Dictionary<int, Scripting.Tab> tabs = new Dictionary<int, Scripting.Tab>();

			static Scripting.Tab tabFallback;
		}

		[ComVisible(true)]
		public sealed class WindowCollection : Scripting.QCollection
		{
			internal WindowCollection()
			{
			}

			internal WindowCollection(IEnumerable<Scripting.Window> wnds) : base(wnds)
			{
			}

			internal override List<object> InnerCollection
			{
				get
				{
					if (this.fRefreshCollectionPending)
					{
						base.InnerCollection = (from hwnd in Scripting.WindowCollection.EnumerateExplorerManagers()
						select Scripting.Window.Instance(hwnd)).ToList<object>();
						this.fRefreshCollectionPending = false;
					}
					return base.InnerCollection;
				}
			}

			static IList<IntPtr> EnumerateExplorerManagers()
			{
				List<IntPtr> lst = new List<IntPtr>();
				EnumWndProc enumWndProc = delegate(IntPtr hwnd, IntPtr lparam)
				{
					string className = PInvoke.GetClassName(hwnd);
					if (string.Equals(className, "CabinetWClass", StringComparison.OrdinalIgnoreCase) || string.Equals(className, "ExploreWClass", StringComparison.OrdinalIgnoreCase))
					{
						IntPtr intPtr = PInvoke.SendMessage(hwnd, RegisteredMessage.GetExplorerManagerWindow, 0, 0);
						if (intPtr != IntPtr.Zero)
						{
							lst.Add(intPtr);
						}
					}
					return true;
				};
				PInvoke.EnumWindows(enumWndProc, IntPtr.Zero);
				GC.KeepAlive(enumWndProc);
				return lst;
			}
		}

		[ComVisible(true)]
		public sealed class Tab
		{
			internal Tab(int id, Scripting.Window window)
			{
				this.ID = id;
				this.Window = window;
			}

			public Scripting.Window Window { get; set; }

			public string Path
			{
				get
				{
					return (string)this.Window.InvokeCommand(ScriptingCommand.GetTabPath, this.ID, null, null, null, null, null, null, null);
				}
				set
				{
					this.NavigateTo(value);
				}
			}

			public string Text
			{
				get
				{
					return (string)this.Window.InvokeCommand(ScriptingCommand.GetTabText, this.ID, null, null, null, null, null, null, null);
				}
			}

			public object SelectedItems
			{
				get
				{
					return new Scripting.QCollection((string[])this.Window.InvokeCommand(ScriptingCommand.GetSelectionForTab, this.ID, null, null, null, null, null, null, null));
				}
				set
				{
					Scripting.QCollection qcollection = value as Scripting.QCollection;
					if (qcollection == null)
					{
						string text = ScriptingHelper.EnsureArg<string>(value);
						if (text != null)
						{
							qcollection = new Scripting.QCollection(text.AsArray<string>());
						}
						if (qcollection == null)
						{
							new ArgumentException("The parameter is not valid for the command.");
						}
					}
					this.Window.InvokeCommand(ScriptingCommand.SetSelectionForTab, this.ID, qcollection.ToStringList().ToArray<string>(), null, null, null, null, null, null);
				}
			}

			public Scripting.QCollection SelectedFolders
			{
				get
				{
					return new Scripting.QCollection((string[])this.Window.InvokeCommand(ScriptingCommand.GetSelectionFoldersForTab, this.ID, 0, null, null, null, null, null, null));
				}
			}

			public Scripting.QCollection SelectedFiles
			{
				get
				{
					return new Scripting.QCollection((string[])this.Window.InvokeCommand(ScriptingCommand.GetSelectionFoldersForTab, this.ID, 1, null, null, null, null, null, null));
				}
			}

			public int ID { get; set; }

			public object Locked
			{
				get
				{
					return this.Window.InvokeCommand(ScriptingCommand.IsTabLocked, this.ID, null, null, null, null, null, null, null);
				}
				set
				{
					this.Window.InvokeCommand(ScriptingCommand.LockTab, this.ID, !ScriptingHelper.IsArgNull(value) && ScriptingHelper.EnsureArg<bool>(value), null, null, null, null, null, null);
				}
			}

			public bool Active
			{
				get
				{
					object obj = this.Window.InvokeCommand(ScriptingCommand.GetActiveTab, this.View, null, null, null, null, null, null, null);
					return obj != null && obj is int && this.ID == (int)obj;
				}
				set
				{
					if (value)
					{
						this.Window.InvokeCommand(ScriptingCommand.SetActiveTab, this.ID, null, null, null, null, null, null, null);
						return;
					}
					if (this.Active)
					{
						this.Window.InvokeCommand(ScriptingCommand.ActivateRecentTab, this.View, null, null, null, null, null, null, null);
					}
				}
			}

			public bool NavigateTo(string path)
			{
				return (bool)this.Window.InvokeCommand(ScriptingCommand.NavigateTabTo, this.ID, path, true, null, null, null, null, null);
			}

			public string GoBack()
			{
				if (ScriptingHelper.EnsureArg<bool>(this.Window.InvokeCommand(ScriptingCommand.GoBackTab, this.ID, null, null, null, null, null, null, null)))
				{
					return this.Path;
				}
				return null;
			}

			public string GoForward()
			{
				if (ScriptingHelper.EnsureArg<bool>(this.Window.InvokeCommand(ScriptingCommand.GoForwardTab, this.ID, null, null, null, null, null, null, null)))
				{
					return this.Path;
				}
				return null;
			}

			public void Close()
			{
				this.Window.InvokeCommand(ScriptingCommand.CloseTab, this.ID, null, null, null, null, null, null, null);
			}

			public int View
			{
				get
				{
					return (int)this.Window.GetViewFromID(this.ID);
				}
			}

			public string Title
			{
				get
				{
					return this.Text;
				}
			}
		}

		[ComVisible(true)]
		public sealed class TabCollection : Scripting.QCollection
		{
			internal TabCollection(Scripting.Window window, ScriptingView view)
			{
				this.Window = window;
				this.View = view;
			}

			internal TabCollection(IEnumerable<Scripting.Tab> tabs) : base(tabs)
			{
				this.View = ScriptingView.None;
			}

			internal override List<object> InnerCollection
			{
				get
				{
					if (this.fRefreshCollectionPending)
					{
						int[] array = (int[])this.Window.InvokeCommand(ScriptingCommand.GetTabs, (int)this.View, null, null, null, null, null, null, null);
						if (array != null)
						{
							base.InnerCollection = (from id in array
							select this.Window.GetTabByID(id)).ToList<object>();
						}
						else
						{
							base.InnerCollection = new List<object>();
						}
						this.fRefreshCollectionPending = false;
					}
					else if (this.Window != null)
					{
						this.Window.ThrowIfDisposed();
					}
					return base.InnerCollection;
				}
			}

			Scripting.Window Window { get; set; }

			internal ScriptingView View { get; set; }
		}

		[ComVisible(true)]
		public class QCollection : IEnumerable
		{
			internal QCollection(IEnumerable<object> objs)
			{
				if (objs == null)
				{
					this.lst = new List<object>();
					return;
				}
				this.lst = new List<object>(objs);
			}

			internal QCollection(IEnumerable<string> strs)
			{
				if (strs == null)
				{
					this.lst = new List<object>();
					return;
				}
				this.lst = new List<object>(strs);
			}

			internal QCollection()
			{
				this.fTabOrWindowCollection = (this.fRefreshCollectionPending = true);
			}

			internal virtual List<object> InnerCollection
			{
				get
				{
					return this.lst;
				}
				set
				{
					this.lst = value;
				}
			}

			public int Count
			{
				get
				{
					return this.InnerCollection.Count;
				}
			}

			public int Length
			{
				get
				{
					return this.Count;
				}
			}

			public int IndexOf(object obj)
			{
				if (this.fTabOrWindowCollection)
				{
					Scripting.Tab tab = obj as Scripting.Tab;
					if (tab != null)
					{
						for (int i = 0; i < this.InnerCollection.Count; i++)
						{
							Scripting.Tab tab2 = this.InnerCollection[i] as Scripting.Tab;
							if (tab2 != null && tab2.ID == tab.ID)
							{
								return i;
							}
						}
						return -1;
					}
					Scripting.Window window = obj as Scripting.Window;
					if (window != null)
					{
						for (int j = 0; j < this.InnerCollection.Count; j++)
						{
							Scripting.Window window2 = this.InnerCollection[j] as Scripting.Window;
							if (window2 != null && window2.Handle == window.Handle)
							{
								return j;
							}
						}
						return -1;
					}
				}
				return this.InnerCollection.IndexOf(obj);
			}

			public int LastIndexOf(object obj)
			{
				if (this.fTabOrWindowCollection)
				{
					Scripting.Tab tab = obj as Scripting.Tab;
					if (tab != null)
					{
						for (int i = this.InnerCollection.Count - 1; i > -1; i--)
						{
							Scripting.Tab tab2 = this.InnerCollection[i] as Scripting.Tab;
							if (tab2 != null && tab2.ID == tab.ID)
							{
								return i;
							}
						}
						return -1;
					}
					Scripting.Window window = obj as Scripting.Window;
					if (window != null)
					{
						for (int j = this.InnerCollection.Count - 1; j > -1; j--)
						{
							Scripting.Window window2 = this.InnerCollection[j] as Scripting.Window;
							if (window2 != null && window2.Handle == window.Handle)
							{
								return j;
							}
						}
						return -1;
					}
				}
				return this.InnerCollection.LastIndexOf(obj);
			}

			public object Item(int index = 0)
			{
				return this.InnerCollection[index];
			}

			public int Push(object obj)
			{
				this.InnerCollection.Add(obj);
				return this.InnerCollection.Count;
			}

			public int Add(object obj)
			{
				return this.Push(obj);
			}

			public object Pop()
			{
				if (this.InnerCollection.Count > 0)
				{
					object result = this.InnerCollection[this.InnerCollection.Count - 1];
					this.InnerCollection.RemoveAt(this.InnerCollection.Count - 1);
					return result;
				}
				return null;
			}

			public object Shift()
			{
				if (this.InnerCollection.Count > 0)
				{
					object result = this.InnerCollection[0];
					this.InnerCollection.RemoveAt(0);
					return result;
				}
				return null;
			}

			public int Unshift(object obj)
			{
				this.InnerCollection.Insert(0, obj);
				return this.InnerCollection.Count;
			}

			public Scripting.QCollection Concat(Scripting.QCollection sc)
			{
				List<object> list = new List<object>(this.InnerCollection);
				list.AddRange(sc.InnerCollection);
				return new Scripting.QCollection(list);
			}

			public string Join(string delimit)
			{
				if (delimit == null)
				{
					delimit = ",";
				}
				string text = string.Empty;
				for (int i = 0; i < this.InnerCollection.Count; i++)
				{
					if (i != this.InnerCollection.Count - 1)
					{
						string str = text;
						object obj = this.InnerCollection[i];
						text = str + ((obj != null) ? obj.ToString() : null) + delimit;
					}
					else
					{
						string str2 = text;
						object obj2 = this.InnerCollection[i];
						text = str2 + ((obj2 != null) ? obj2.ToString() : null);
					}
				}
				return text;
			}

			public Scripting.QCollection Reverse()
			{
				this.InnerCollection.Reverse();
				return this;
			}

			public Scripting.QCollection Slice(int start, int end = 2147483647)
			{
				if (start < 0)
				{
					start = this.Count + start;
				}
				if (end < 0)
				{
					end = this.Count + end;
				}
				return new Scripting.QCollection(this.InnerCollection.Skip(start).Take(end - start));
			}

			public Scripting.QCollection Sort()
			{
				this.InnerCollection.Sort(new ShellFileNameComparer());
				return this;
			}

			public string Expand(int mode)
			{
				if (mode != 1)
				{
					string text = string.Empty;
					foreach (object obj in this.InnerCollection)
					{
						text = text + "\"" + ((obj != null) ? obj.ToString() : null) + "\" ";
					}
					return text.TrimEnd(Array.Empty<char>());
				}
				string text2 = string.Empty;
				foreach (object obj2 in this.InnerCollection)
				{
					text2 = text2 + "'" + ((obj2 != null) ? obj2.ToString() : null) + "' ";
				}
				return text2.TrimEnd(Array.Empty<char>());
			}

			public object RemoveAt(object index)
			{
				int index2 = ScriptingHelper.EnsureArg<int>(index);
				object result = this.InnerCollection[index2];
				this.InnerCollection.RemoveAt(index2);
				return result;
			}

			public void Insert(object index, object obj)
			{
				this.InnerCollection.Insert(ScriptingHelper.EnsureArg<int>(index), obj);
			}

			internal IList<string> ToStringList()
			{
				return (from o in this.InnerCollection
				select o.ToString()).ToList<string>();
			}

			public virtual IEnumerator GetEnumerator()
			{
				if (this.InnerCollection == null)
				{
					this.InnerCollection = new List<object>();
				}
				return ((IEnumerable)this.InnerCollection).GetEnumerator();
			}

			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			List<object> lst;

			bool fTabOrWindowCollection;

			protected bool fRefreshCollectionPending;
		}

		[ComVisible(true)]
		public sealed class FileCollection : Scripting.QCollection
		{
			public FileCollection(string path, bool fDisplayName = false)
			{
				this.Path = path;
				this.fDisplayName = fDisplayName;
			}

			internal override List<object> InnerCollection
			{
				get
				{
					if (this.fRefreshCollectionPending)
					{
						this.InitInfos();
						base.InnerCollection = (from fsi in this.infos
						select fsi.FullName).ToList<object>();
						this.fRefreshCollectionPending = false;
					}
					return base.InnerCollection;
				}
			}

			void InitInfos()
			{
				if (this.infos == null)
				{
					try
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(this.Path);
						if (directoryInfo.Exists)
						{
							this.infos = new List<FileSystemInfo>(directoryInfo.GetFileSystemInfos());
						}
						else
						{
							this.infos = new List<FileSystemInfo>();
						}
					}
					catch
					{
					}
				}
			}

			public Scripting.QCollection Files
			{
				get
				{
					this.InitInfos();
					return new Scripting.QCollection(this.infos.OfType<FileInfo>().Select(delegate(FileInfo fi)
					{
						if (!this.fDisplayName)
						{
							return fi.FullName;
						}
						return fi.Name;
					}).ToList<object>());
				}
			}

			public Scripting.QCollection Folders
			{
				get
				{
					this.InitInfos();
					return new Scripting.QCollection(this.infos.OfType<DirectoryInfo>().Select(delegate(DirectoryInfo di)
					{
						if (!this.fDisplayName)
						{
							return di.FullName;
						}
						return di.Name;
					}).ToList<object>());
				}
			}

			public string Path { get; set; }

			IList<FileSystemInfo> infos;

			bool fDisplayName;
		}

		[ComVisible(true)]
		public sealed class Desktop
		{
			Desktop()
			{
				this.Handle = WindowUtil.GetDesktopHwnd();
			}

			internal static Scripting.Desktop Instance
			{
				get
				{
					return Scripting.Desktop.instance;
				}
			}

			public object InvokeCommand(object command, object arg1 = null, object arg2 = null, object arg3 = null, object arg4 = null, object arg5 = null, object arg6 = null, object arg7 = null, object arg8 = null)
			{
				this.ThrowIfDesktopToolDisabled();
				return Scripting.DesktopCommandTranslator.InvokeCommand(ScriptingHelper.ParseEnum<ScriptingCommand>(command, false), IntPtr.Zero, new object[]
				{
					arg1,
					arg2,
					arg3,
					arg4,
					arg5,
					arg6,
					arg7,
					arg8
				});
			}

			public Scripting.QCollection SelectedItems
			{
				get
				{
					return new Scripting.QCollection((string[])this.InvokeCommand(ScriptingCommand.GetSelectionInDesktop, null, null, null, null, null, null, null, null));
				}
				set
				{
					this.InvokeCommand(ScriptingCommand.SetSelectionInDesktop, ScriptingHelper.IsArgNull(value) ? null : value.ToStringList().ToArray<string>(), null, null, null, null, null, null, null);
				}
			}

			public bool Active
			{
				get
				{
					this.ThrowIfDesktopToolDisabled();
					return WindowUtil.DesktopHasFocus;
				}
				set
				{
					this.ThrowIfDesktopToolDisabled();
					PInvoke.AllowSetForegroundWindow(this.Handle);
					PInvoke.SetForegroundWindow(this.Handle);
				}
			}

			public string Text
			{
				get
				{
					string displayName;
					using (ShellItem desktop = ShellItem.Desktop)
					{
						displayName = desktop.DisplayName;
					}
					return displayName;
				}
			}

			internal IntPtr Handle { get; set; }

			void ThrowIfDesktopToolDisabled()
			{
				if (!PInvoke.IsWindow(WindowUtil.GetDesktopToolWindow()))
				{
					throw new InvalidOperationException("MESSAGE_DESKTOPTOOLDISABLED");
				}
			}

			static Scripting.Desktop instance = new Scripting.Desktop();
		}
	}
}
