using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class CommandInvoker
	{
		public CommandInvoker(ICommandInvokerWindow commandInvokerWindow, TargetView targetViewCommandInfo, TargetView targetViewEnvironment, QTabItem tabSource = null)
		{
			this.commandInvokerWindow = commandInvokerWindow;
			this.explorerManager = (commandInvokerWindow as ExplorerManager);
			this.targetViewInit = CommandInvoker.MakeTargetViewFromCommandAndEnvironment(targetViewCommandInfo, targetViewEnvironment);
			this.tabSource = tabSource;
			this.tokenReplacer = ((tabSource != null) ? new TokenReplacer(tabSource) : new TokenReplacer(commandInvokerWindow.GetView(this.targetViewInit)));
			this.EnvironmentTargetView = targetViewEnvironment;
		}

		public string UserEventDataStr { get; set; }

		public int UserEventDataKey { get; set; }

		TargetView EnvironmentTargetView { get; set; }

		TargetView GetTargetViewFromCommandAndEnvironment(CommandButtonInfo cbi)
		{
			if (cbi.TargetView == TargetView.None)
			{
				return this.EnvironmentTargetView;
			}
			return cbi.TargetView;
		}

		public static TargetView MakeTargetViewFromCommandAndEnvironment(TargetView tvCommand, TargetView tvEnvironment)
		{
			if (tvCommand != TargetView.None)
			{
				return tvCommand;
			}
			return tvEnvironment;
		}

		static bool IsPathScriptingFile(string path)
		{
			string ext = PathString.GetExtension(path);
			string text = PathString.GetAssocString(ext).ToLower();
			return text.IndexOf("wscript.exe") != -1 || text.IndexOf("cscript.exe") != -1 || text.IndexOf("powershell.exe") != -1 || CommandInvoker.getActiveScriptExtensions().Any((string e) => e.Equals(ext, StringComparison.OrdinalIgnoreCase));
		}

		static IList<string> getActiveScriptExtensions()
		{
			if (CommandInvoker.activeScriptExtensios == null)
			{
				try
				{
					List<string> list = new List<string>();
					foreach (string text in Registry.ClassesRoot.GetSubKeyNames())
					{
						if (text.StartsWith("."))
						{
							try
							{
								using (RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey(text))
								{
									string text2 = registryKey.GetValue(string.Empty, null) as string;
									if (!string.IsNullOrEmpty(text2))
									{
										using (RegistryKey registryKey2 = Registry.ClassesRoot.OpenSubKey(text2 + "\\ScriptEngine"))
										{
											if (registryKey2 != null)
											{
												list.Add(text.ToLower());
											}
										}
									}
								}
							}
							catch (Exception ex)
							{
								MessageBox.Show(ex.Message);
							}
						}
					}
					CommandInvoker.activeScriptExtensios = list;
				}
				catch
				{
				}
				if (CommandInvoker.activeScriptExtensios == null || CommandInvoker.activeScriptExtensios.Count == 0)
				{
					CommandInvoker.activeScriptExtensios = new List<string>
					{
						".js",
						".vbs",
						".ps1"
					};
				}
			}
			return CommandInvoker.activeScriptExtensios;
		}

		public object Perform(CommandButtonInfo cbi, bool fInvokedByKeyShortcut, PopupMenuCommand menuCommand = PopupMenuCommand.Min, MouseButtons mouseButton = MouseButtons.Left)
		{
			switch (cbi.Type)
			{
			case CommandType.BuiltIn:
				return this.PerformBuiltinCommand(cbi, fInvokedByKeyShortcut);
			case CommandType.ScriptingCommand:
				return this.PerformScriptingCommand(cbi, fInvokedByKeyShortcut, mouseButton, menuCommand);
			case CommandType.File:
				return this.PerformFileCommand(cbi, fInvokedByKeyShortcut, mouseButton, menuCommand);
			case CommandType.Group:
				return this.PerformGroupCommand(cbi, fInvokedByKeyShortcut, mouseButton, menuCommand);
			}
			return null;
		}

		object PerformBuiltinCommand(CommandButtonInfo cbi, bool fKey)
		{
			CommandInfo commandInfo = null;
			switch (cbi.CommandID)
			{
			case 1:
				commandInfo = new CommandInfo(BarCommand.GoBack);
				break;
			case 2:
				commandInfo = new CommandInfo(BarCommand.GoForward);
				break;
			case 3:
			case 4:
			case 5:
			case 9:
			case 20:
			{
				ExplorerManager explorerManager = this.explorerManager;
				if (explorerManager != null)
				{
					explorerManager.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.PerformClickFromID(cbi.ID));
				}
				return null;
			}
			case 6:
				commandInfo = new CommandInfo(BarCommand.NewWindow);
				break;
			case 7:
				commandInfo = new CommandInfo(BarCommand.CloneTab, BarCommandArg.Current, (BarCommandOptions)0);
				if (fKey)
				{
					commandInfo.Options |= BarCommandOptions.IgnoreModKeys;
				}
				break;
			case 8:
				commandInfo = new CommandInfo(BarCommand.ToggleLockTab, BarCommandArg.Current, (BarCommandOptions)0);
				break;
			case 10:
				commandInfo = new CommandInfo(BarCommand.ToggleTopmost);
				break;
			case 11:
				commandInfo = new CommandInfo(BarCommand.CloseTab, BarCommandArg.Current, (BarCommandOptions)0);
				break;
			case 12:
				commandInfo = new CommandInfo(BarCommand.CloseTab, BarCommandArg.AllButCurrent, (BarCommandOptions)0);
				break;
			case 13:
				commandInfo = new CommandInfo(BarCommand.CloseWindow);
				break;
			case 14:
				commandInfo = new CommandInfo(BarCommand.CloseTab, BarCommandArg.Left, (BarCommandOptions)0);
				break;
			case 15:
				commandInfo = new CommandInfo(BarCommand.CloseTab, BarCommandArg.Right, (BarCommandOptions)0);
				break;
			case 16:
				commandInfo = new CommandInfo(BarCommand.GoUpOneLevel);
				break;
			case 17:
				commandInfo = new CommandInfo(BarCommand.ViewRefresh);
				break;
			case 18:
				commandInfo = new CommandInfo(BarCommand.OpenSearchFolder, 0, (Control.ModifierKeys == Keys.Control) ? BarCommandOptions.Window : ((BarCommandOptions)0));
				break;
			case 19:
				commandInfo = new CommandInfo(BarCommand.GlobalOption, -1, (BarCommandOptions)0);
				break;
			case 22:
				commandInfo = new CommandInfo(BarCommand.PreviewStopFor);
				commandInfo.Bool = !Config.Bool(Scts.PreviewStop);
				break;
			}
			if (commandInfo != null)
			{
				commandInfo.TargetView = this.GetTargetViewFromCommandAndEnvironment(cbi);
				if (cbi.BuiltinCommand == BuiltinCommandID.ShellSearch)
				{
					commandInfo.TargetView = TargetView.Default;
				}
				if (this.commandInvokerWindow.InvokeCommand(commandInfo))
				{
					return commandInfo.MakeReturnValue();
				}
			}
			return null;
		}

		object PerformFileCommand(CommandButtonInfo cbi, bool fKey, MouseButtons mouseButton, PopupMenuCommand menuCommand)
		{
			TargetView targetView = this.GetTargetViewFromCommandAndEnvironment(cbi);
			using (ShellItem shellItem = cbi.CreateShellItem(this.commandInvokerWindow.CommandWindowHandle, ResolveOption.ModalUI, cbi.ResolutionTimeout, true, true))
			{
				if (shellItem.Available)
				{
					if (menuCommand == PopupMenuCommand.OpenParent)
					{
						using (ShellItem parent = shellItem.Parent)
						{
							this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
							{
								TargetView = targetView
							});
							return this.InvokeCommandAndReturn(new CommandInfo(BarCommand.NewTab, parent.IDL, (fKey && !cbi.UseModifierKeys) ? BarCommandOptions.IgnoreModKeys : ((BarCommandOptions)0), 0, CommandReturnType.Int)
							{
								TargetView = targetView
							});
						}
					}
					if (menuCommand == PopupMenuCommand.OpenNewWindow)
					{
						return this.InvokeCommandAndReturn(new CommandInfo(BarCommand.NewWindow, shellItem.IDL, BarCommandOptions.IgnoreModKeys, 0, CommandReturnType.Object)
						{
							TargetView = targetView
						});
					}
					if (shellItem.IsFolder && cbi.FileAction != CommandFileAction.ShellExecute)
					{
						if (menuCommand == PopupMenuCommand.OpenInPlace)
						{
							this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
							{
								TargetView = targetView
							});
							this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
							{
								TargetView = targetView
							});
						}
						else
						{
							if (menuCommand == PopupMenuCommand.OpenBackground)
							{
								this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
								{
									TargetView = targetView
								});
								return this.InvokeCommandAndReturn(new CommandInfo(BarCommand.NewTab, shellItem.IDL, BarCommandOptions.NoActivate | BarCommandOptions.IgnoreModKeys, 0, CommandReturnType.Int)
								{
									TargetView = targetView
								});
							}
							int num = 0;
							if (menuCommand == PopupMenuCommand.InvokedAsRoot)
							{
								num = UserEvents.GetInteractiveValueFrom(mouseButton, UserEvents.CommandButtonClick, UserEvents.CommandButtonMiddleClick, null, null, false, fKey);
								switch (num)
								{
								case 3:
									num = 0;
									targetView = TargetView.Second;
									break;
								case 4:
									num = 1;
									targetView = TargetView.Second;
									break;
								case 5:
									num = 2;
									targetView = TargetView.Second;
									break;
								case 6:
									num = 0;
									targetView = TargetView.Third;
									break;
								case 7:
									num = 1;
									targetView = TargetView.Third;
									break;
								case 8:
									num = 2;
									targetView = TargetView.Third;
									break;
								case 9:
									num = 0;
									targetView = TargetView.Priority;
									break;
								case 10:
									num = 1;
									targetView = TargetView.Priority;
									break;
								case 11:
									num = 2;
									targetView = TargetView.Priority;
									break;
								}
							}
							switch (cbi.FileAction)
							{
							case CommandFileAction.NewTab:
								num = 0;
								break;
							case CommandFileAction.NewTabBackground:
								num = 1;
								break;
							case CommandFileAction.InPlace:
								num = 2;
								break;
							case CommandFileAction.NewWindow:
								num = 12;
								break;
							case CommandFileAction.NewTabIn2ndView:
								num = 0;
								targetView = TargetView.Second;
								break;
							case CommandFileAction.NewTabBackgroundIn2ndView:
								num = 1;
								targetView = TargetView.Second;
								break;
							case CommandFileAction.InPlaceIn2ndView:
								num = 2;
								targetView = TargetView.Second;
								break;
							case CommandFileAction.NewTabIn3rdView:
								num = 0;
								targetView = TargetView.Third;
								break;
							case CommandFileAction.NewTabBackgroundIn3rdView:
								num = 1;
								targetView = TargetView.Third;
								break;
							case CommandFileAction.InPlaceIn3rdView:
								num = 2;
								targetView = TargetView.Third;
								break;
							case CommandFileAction.NewTabInPriorityView:
								num = 0;
								targetView = TargetView.Priority;
								break;
							case CommandFileAction.NewTabBackgroundInPriorityView:
								num = 1;
								targetView = TargetView.Priority;
								break;
							case CommandFileAction.InPlaceInPriorityView:
								num = 2;
								targetView = TargetView.Priority;
								break;
							}
							switch (num)
							{
							case 0:
								this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
								{
									TargetView = targetView
								});
								return this.InvokeCommandAndReturn(new CommandInfo(BarCommand.NewTab, shellItem.IDL, BarCommandOptions.IgnoreModKeys, 0, CommandReturnType.Int)
								{
									TargetView = targetView
								});
							case 1:
								return this.InvokeCommandAndReturn(new CommandInfo(BarCommand.NewTab, shellItem.IDL, BarCommandOptions.NoActivate | BarCommandOptions.IgnoreModKeys, 0, CommandReturnType.Int)
								{
									TargetView = targetView
								});
							case 2:
								this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
								{
									TargetView = targetView
								});
								this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
								{
									TargetView = targetView
								});
								break;
							default:
								switch (num)
								{
								case 12:
									this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.NewWindow, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
									break;
								case 13:
									this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.ShowProperties, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
									break;
								case 14:
									return this.InvokeCommandAndReturn(new CommandInfo(BarCommand.ClipboardPath, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.Str));
								}
								break;
							}
						}
					}
					else
					{
						if (CommandInvoker.IsPathScriptingFile(shellItem.Path) && !cbi.NoWaitForReturnValue && cbi.MaxWaitForReturnValue > 0)
						{
							return this.PerformScriptingFileAndReturn(shellItem, this.ProcessArguments(cbi, fKey, true) as string[], cbi.MaxWaitForReturnValue);
						}
						CommandInfo info = new CommandInfo(BarCommand.LaunchApplicationByIDL, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
						{
							Strs = (this.ProcessArguments(cbi, fKey, true) as string[]),
							Str = cbi.Verb,
							Int = (int)CommandButtonInfo.windowSizeFromOpton(cbi.WindowSize)
						};
						this.commandInvokerWindow.InvokeCommand(info);
					}
				}
				else
				{
					string str = (!string.IsNullOrEmpty(cbi.Path)) ? PathString.GetFileName(cbi.Path) : cbi.DisplayText;
					ErrorDialog.Show(ErrorKind.FileNotFound, this.commandInvokerWindow.CommandWindowHandle, str, null, cbi.Path);
				}
			}
			return null;
		}

		unsafe object PerformScriptingFileAndReturn(ShellItem si, string[] args, int msecTimeOut)
		{
			string text = null;
			string text2 = null;
			if (args != null && args.Length != 0)
			{
				text = args[0];
				if (args.Length > 1)
				{
					text2 = PathString.Unquote(args[1]);
				}
			}
			SHELLEXECUTEINFO shellexecuteinfo = default(SHELLEXECUTEINFO);
			shellexecuteinfo.cbSize = Marshal.SizeOf<SHELLEXECUTEINFO>(shellexecuteinfo);
			shellexecuteinfo.nShow = SHOWWINDOW.SHOWNORMAL;
			shellexecuteinfo.fMask = (SEEMASK.IDLIST | SEEMASK.NOCLOSEPROCESS);
			shellexecuteinfo.hwnd = this.commandInvokerWindow.CommandWindowHandle;
			shellexecuteinfo.lpIDList = si;
			if (!string.IsNullOrEmpty(text))
			{
				shellexecuteinfo.lpParameters = Marshal.StringToCoTaskMemUni(text);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				shellexecuteinfo.lpDirectory = Marshal.StringToCoTaskMemUni(text2);
			}
			else
			{
				text2 = PathString.MakeDefaultWorkingDirectoryStr(si.Path);
				if (text2.Length > 0)
				{
					shellexecuteinfo.lpDirectory = Marshal.StringToCoTaskMemUni(text2);
				}
			}
			try
			{
				if (PInvoke.ShellExecuteEx(ref shellexecuteinfo))
				{
					try
					{
						Config.Get(Scts.SaveRecentFile);
						if ((int)shellexecuteinfo.hInstApp > 32 && shellexecuteinfo.hProcess != IntPtr.Zero)
						{
							int num;
							do
							{
								num = PInvoke.MsgWaitForMultipleObjects(1, shellexecuteinfo.hProcess.AsArray<IntPtr>(), false, msecTimeOut, 72);
								if (num == -1 || num == 258)
								{
									break;
								}
								if (num == 1)
								{
									MSG* ptr = stackalloc MSG[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(MSG))];
									while (PInvoke.PeekMessage(ptr, IntPtr.Zero, 49152, 65535, 1) != 0)
									{
										PInvoke.DispatchMessage(ptr);
									}
								}
							}
							while (num != 0);
							if (num == 0)
							{
								int processId = PInvoke.GetProcessId(shellexecuteinfo.hProcess);
								if (processId != 0)
								{
									return CommandDataSlot.GetReturn(processId);
								}
							}
						}
					}
					finally
					{
						if (shellexecuteinfo.hProcess != IntPtr.Zero)
						{
							PInvoke.CloseHandle(shellexecuteinfo.hProcess);
						}
					}
				}
			}
			finally
			{
				if (shellexecuteinfo.lpParameters != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(shellexecuteinfo.lpParameters);
				}
				if (shellexecuteinfo.lpDirectory != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(shellexecuteinfo.lpDirectory);
				}
			}
			return null;
		}

		object PerformGroupCommand(CommandButtonInfo cbi, bool fKey, MouseButtons mouseButton, PopupMenuCommand menuCommand)
		{
			TargetView targetView = this.GetTargetViewFromCommandAndEnvironment(cbi);
			if (menuCommand != PopupMenuCommand.OpenBackground)
			{
				if (menuCommand == PopupMenuCommand.OpenNewWindow)
				{
					this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.Group, cbi.GroupNames, BarCommandOptions.Window | BarCommandOptions.IgnoreModKeys));
				}
				else
				{
					int num = 0;
					BarCommandOptions barCommandOptions = (BarCommandOptions)0;
					if (fKey && !cbi.UseModifierKeys)
					{
						barCommandOptions |= BarCommandOptions.IgnoreModKeys;
					}
					if (menuCommand == PopupMenuCommand.InvokedAsRoot)
					{
						num = UserEvents.GetInteractiveValueFrom(mouseButton, UserEvents.CommandButtonClick, UserEvents.CommandButtonMiddleClick, null, null, false, fKey);
						targetView = this.EnvironmentTargetView;
						barCommandOptions |= BarCommandOptions.IgnoreModKeys;
						switch (num)
						{
						case 3:
							num = 0;
							targetView = TargetView.Second;
							break;
						case 4:
							num = 1;
							targetView = TargetView.Second;
							break;
						case 5:
							num = 2;
							targetView = TargetView.Second;
							break;
						case 6:
							num = 0;
							targetView = TargetView.Third;
							break;
						case 7:
							num = 1;
							targetView = TargetView.Third;
							break;
						case 8:
							num = 2;
							targetView = TargetView.Third;
							break;
						case 9:
							num = 0;
							targetView = TargetView.Other;
							break;
						case 10:
							num = 1;
							targetView = TargetView.Other;
							break;
						case 11:
							num = 2;
							targetView = TargetView.Other;
							break;
						}
						targetView = ((cbi.TargetView == TargetView.None) ? targetView : cbi.TargetView);
					}
					switch (cbi.GroupAction)
					{
					case CommandGroupAction.Background:
						num = 1;
						break;
					case CommandGroupAction.NewWindow:
						return null;
					case CommandGroupAction.Replace:
						num = 2;
						break;
					}
					if (num > 2)
					{
						switch (num)
						{
						case 12:
							barCommandOptions |= BarCommandOptions.Window;
							this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.Group, cbi.GroupNames, barCommandOptions));
							break;
						case 13:
							return null;
						case 14:
							GroupManager.SendToClipboardPaths(cbi.GroupNames);
							break;
						case 15:
							return null;
						default:
							return null;
						}
					}
					else
					{
						if (num == 1)
						{
							barCommandOptions |= BarCommandOptions.NoActivate;
						}
						this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
						{
							TargetView = targetView
						});
						this.commandInvokerWindow.InvokeCommand(new CommandInfo((num == 2) ? BarCommand.ReplaceByGroup : BarCommand.Group, cbi.GroupNames, barCommandOptions)
						{
							TargetView = targetView
						});
					}
				}
			}
			else
			{
				this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
				{
					TargetView = targetView
				});
				this.commandInvokerWindow.InvokeCommand(new CommandInfo(BarCommand.Group, cbi.GroupNames, BarCommandOptions.NoActivate | BarCommandOptions.IgnoreModKeys)
				{
					TargetView = targetView
				});
			}
			return null;
		}

		object PerformScriptingCommand(CommandButtonInfo cbi, bool fKey, MouseButtons mouseButton = MouseButtons.Left, PopupMenuCommand menuCommand = PopupMenuCommand.Min)
		{
			if (this.explorerManager != null)
			{
				try
				{
					return new WindowCommandTranslator(new CommandBarScriptingObject(this.explorerManager, fKey && !cbi.UseModifierKeys), CommandSite.Explorer).InvokeCommand(Scripting.Window.Instance(this.explorerManager.Handle), (ScriptingCommand)cbi.CommandID, this.GetTargetViewFromCommandAndEnvironment(cbi), this.ProcessArguments(cbi, fKey, false));
				}
				catch (Exception ex)
				{
					ErrorDialog.Show(ErrorKind.CommandItemException, this.explorerManager.ExplorerHandle, "Command error : " + ex.Message + "\r\n" + ex.StackTrace, "Error - " + cbi.DisplayText, null);
					goto IL_10F;
				}
			}
			try
			{
				return new DesktopCommandTranslator(ScriptingRemoteClient.GetObject(true), CommandSite.Explorer).InvokeCommand((ScriptingCommand)cbi.CommandID, this.commandInvokerWindow.CommandWindowHandle, this.ProcessArguments(cbi, fKey, false));
			}
			catch (Exception ex2)
			{
				ErrorDialog.Show(ErrorKind.CommandItemException, this.commandInvokerWindow.CommandWindowHandle, "Command error : " + ex2.Message + "\r\n" + ex2.StackTrace, "Error in Desktop - " + cbi.DisplayText, null);
			}
			IL_10F:
			return null;
		}

		object InvokeCommandAndReturn(CommandInfo info)
		{
			if (this.commandInvokerWindow.InvokeCommand(info))
			{
				return info.MakeReturnValue();
			}
			return null;
		}

		object[] ProcessArguments(CommandButtonInfo cbi, bool fKey, bool fString = false)
		{
			if (cbi.Arguments == null || cbi.Arguments.Length == 0)
			{
				return cbi.Arguments;
			}
			object[] array = new object[cbi.Arguments.Length];
			int[] array2 = null;
			if (cbi.Type == CommandType.ScriptingCommand)
			{
				if (cbi.ScriptingCommand == ScriptingCommand.Condition)
				{
					return this.EvaluateCondition(cbi, fKey);
				}
				if (cbi.ScriptingCommand == ScriptingCommand.Negative)
				{
					return this.EvaluateFirstArgAsBoolean(cbi, fKey);
				}
				if (cbi.ScriptingCommand == ScriptingCommand.EvaluateByModifierKeys)
				{
					return this.EvaluateArgByModKeys(cbi, fKey);
				}
				if (cbi.ScriptingCommand == ScriptingCommand.Evaluate)
				{
					return this.EvaluateAndReturnsFirstNonNull(cbi, fKey);
				}
				if (cbi.ScriptingCommand == ScriptingCommand.Equals)
				{
					return this.EvaluateEqual(cbi, fKey);
				}
				if (cbi.ScriptingCommand == ScriptingCommand.LargerThan)
				{
					return this.EvaluateLargerThan(cbi, false, fKey);
				}
				if (cbi.ScriptingCommand == ScriptingCommand.LargerOrEqual)
				{
					return this.EvaluateLargerThan(cbi, true, fKey);
				}
				if ((ScriptingCommand)ScriptingArgumentMaskTable.Mask.Length > cbi.ScriptingCommand)
				{
					array2 = ScriptingArgumentMaskTable.Mask[(int)cbi.ScriptingCommand];
				}
				else
				{
					array2 = new int[0];
				}
			}
			for (int i = 0; i < cbi.Arguments.Length; i++)
			{
				if (cbi.Arguments[i] != null)
				{
					if (array2 == null || array2.Contains(i))
					{
						string text = cbi.Arguments[i];
						object obj;
						if (this.ReplaceTokensAndEvaluate(ref text, cbi, i, fKey, out obj))
						{
							array[i] = obj;
						}
						else
						{
							array[i] = text;
						}
					}
					else
					{
						array[i] = cbi.Arguments[i];
					}
				}
			}
			if (fString)
			{
				return array.Select(delegate(object o)
				{
					if (o != null)
					{
						return o.ToString();
					}
					return "null";
				}).ToArray<string>();
			}
			return array;
		}

		object[] EvaluateCondition(CommandButtonInfo cbi, bool fKey)
		{
			if (cbi.Arguments.Length == 0)
			{
				return null;
			}
			string text = cbi.Arguments[0];
			object arg;
			bool flag;
			if (text != null && this.ReplaceTokensAndEvaluate(ref text, cbi, 0, fKey, out arg))
			{
				flag = ScriptingHelper.EnsureArg<bool>(arg);
			}
			else
			{
				flag = ScriptingHelper.EnsureArg<bool>(text);
			}
			string text2;
			if (flag)
			{
				text2 = ((cbi.Arguments.Length > 1) ? cbi.Arguments[1] : null);
			}
			else
			{
				text2 = ((cbi.Arguments.Length > 2) ? cbi.Arguments[2] : null);
			}
			int index = flag ? 1 : 2;
			object obj;
			if (text2 != null && this.ReplaceTokensAndEvaluate(ref text2, cbi, index, fKey, out obj))
			{
				return obj.AsArray<object>();
			}
			return text2.AsArray<string>();
		}

		object[] EvaluateAndReturnsFirstNonNull(CommandButtonInfo cbi, bool fKey)
		{
			object[] array = new object[cbi.Arguments.Length];
			for (int i = 0; i < cbi.Arguments.Length; i++)
			{
				string text = cbi.Arguments[i];
				object obj;
				if (text != null && this.ReplaceTokensAndEvaluate(ref text, cbi, 0, fKey, out obj))
				{
					array[i] = obj;
				}
				else
				{
					array[i] = text;
				}
				if (array[i] != null)
				{
					break;
				}
			}
			return array;
		}

		object[] EvaluateFirstArgAsBoolean(CommandButtonInfo cbi, bool fKey)
		{
			bool flag = false;
			if (cbi.Arguments.Length != 0)
			{
				string text = cbi.Arguments[0];
				object arg;
				if (text != null && this.ReplaceTokensAndEvaluate(ref text, cbi, 0, fKey, out arg))
				{
					flag = ScriptingHelper.EnsureArg<bool>(arg);
				}
				else
				{
					flag = ScriptingHelper.EnsureArg<bool>(text);
				}
			}
			return new object[]
			{
				flag
			};
		}

		object[] EvaluateArgByModKeys(CommandButtonInfo cbi, bool fKey)
		{
			int num = ScriptingHelper.ArgIndexFromModifierKeys(Control.ModifierKeys);
			if (cbi.Arguments.Length <= num)
			{
				return null;
			}
			string text = cbi.Arguments[num];
			object obj;
			if (text != null && this.ReplaceTokensAndEvaluate(ref text, cbi, num, fKey, out obj))
			{
				return obj.AsArray<object>();
			}
			return text.AsArray<string>();
		}

		object[] EvaluateEqual(CommandButtonInfo cbi, bool fKey)
		{
			if (cbi.Arguments.Length != 0)
			{
				string text = cbi.Arguments[0];
			}
			if (cbi.Arguments.Length > 1)
			{
				string text2 = cbi.Arguments[1];
			}
			throw new NotImplementedException();
		}

		object[] EvaluateLargerThan(CommandButtonInfo cbi, bool fAllowEquality, bool fKey)
		{
			throw new NotImplementedException();
		}

		bool ReplaceTokensAndEvaluate(ref string input, CommandButtonInfo cbi, int index, bool fKey, out object objRet)
		{
			object obj;
			if (cbi.SubItems != null && this.TryReplaceWithCommandRetOrDataSlot(ref input, cbi.Arguments[index], RegexLib.SubCommand, cbi.SubItems, -1, fKey, false, out obj) && !(obj is string))
			{
				objRet = obj;
				return true;
			}
			object obj2;
			if (cbi.Parent != null && cbi.Parent.SubItems != null && this.TryReplaceWithCommandRetOrDataSlot(ref input, cbi.Arguments[index], RegexLib.SiblingCommand, cbi.Parent.SubItems, cbi.Parent.SubItems.IndexOf(cbi), fKey, false, out obj2) && !(obj2 is string))
			{
				objRet = obj2;
				return true;
			}
			object obj3;
			if (this.TryReplaceWithCommandRetOrDataSlot(ref input, cbi.Arguments[index], RegexLib.DataSlot, null, -1, fKey, true, out obj3) && !(obj3 is string))
			{
				objRet = obj3;
				return true;
			}
			this.tokenReplacer.UserEventDataKey = this.UserEventDataKey;
			this.tokenReplacer.UserEventDataStr = this.UserEventDataStr;
			this.tokenReplacer.SourceTabID = ((this.tabSource != null) ? this.tabSource.ID : -1);
			this.tokenReplacer.SourceTabPath = ((this.tabSource != null) ? this.tabSource.CurrentPath : null);
			this.tokenReplacer.Process(ref input);
			objRet = null;
			return false;
		}

		bool TryReplaceWithCommandRetOrDataSlot(ref string input, string originalArg, Regex re, IList<CommandButtonInfo> sutItems, int indexForbidden, bool fKey, bool fDataSlot, out object objRet)
		{
			objRet = null;
			bool fReplaced = false;
			object objRetTemp = null;
			input = re.Replace(input, delegate(Match m)
			{
				int num;
				if (int.TryParse(m.Groups[1].Value, out num))
				{
					if (!fDataSlot)
					{
						num--;
					}
					if (-1 < num && (sutItems == null || num < sutItems.Count) && num != indexForbidden)
					{
						object obj;
						if (fDataSlot)
						{
							Tuple<SlotDataType, object> slotdata = CommandDataSlot.GetSlotdata(num);
							if (slotdata == null || !ScriptingHelper.TryDeserializeData(slotdata.Item2, slotdata.Item1, out obj))
							{
								return string.Empty;
							}
						}
						else
						{
							if (this.InvokerCacheInstance == null)
							{
								this.InvokerCacheInstance = new CommandInvoker.InvokerCache(this);
							}
							obj = this.InvokerCacheInstance.Get(sutItems[num].TargetView).Perform(sutItems[num], fKey, PopupMenuCommand.Min, MouseButtons.Left);
						}
						if (m.Groups[0].Value == originalArg.Trim())
						{
							objRetTemp = obj;
							fReplaced = true;
						}
						if (obj != null)
						{
							return obj.ToString();
						}
						return "null";
					}
				}
				return string.Empty;
			});
			if (fReplaced)
			{
				objRet = objRetTemp;
			}
			return fReplaced;
		}

		CommandInvoker.InvokerCache InvokerCacheInstance { get; set; }

		public static bool InvokeNeutral(CommandInfoBase info, IntPtr hwnd)
		{
			BarCommand command = info.Command;
			if (command > BarCommand.SetFolderOptions)
			{
				if (command <= BarCommand.Import)
				{
					if (command == BarCommand.GetFolderOptions)
					{
						info.ReturnBoolean = ShellSettings.GetFolderOptions((FolderOptionValues)info.Int);
						return false;
					}
					switch (command)
					{
					case BarCommand.ShowKeyFinder:
						break;
					case BarCommand.Alert:
						MessageBox.Show(new Win32Window(hwnd), info.Str ?? "null", "QTTabBar");
						return true;
					case BarCommand.MessageBox:
					{
						string text = (info.Str == null) ? "null" : info.Str;
						MessageBoxButtons buttons = MessageBoxButtons.OK;
						MessageBoxIcon icon = MessageBoxIcon.None;
						if (info.Ints != null)
						{
							if (info.Ints.Length != 0)
							{
								buttons = EnumValidator.GetValueSafe<MessageBoxButtons>(info.Ints[0], MessageBoxButtons.OK);
							}
							if (info.Ints.Length > 1)
							{
								icon = EnumValidator.GetValueSafe<MessageBoxIcon>(info.Ints[1], MessageBoxIcon.None);
							}
						}
						info.ReturnInt32 = (int)MessageBox.Show(new Win32Window(hwnd), text, "QTTabBar", buttons, icon);
						return true;
					}
					case BarCommand.InputBox:
					{
						string text2 = "null";
						string defaultText = string.Empty;
						if (info.Strs != null)
						{
							if (info.Strs.Length != 0)
							{
								text2 = (info.Strs[0] ?? "null");
							}
							if (info.Strs.Length > 1)
							{
								defaultText = (info.Strs[1] ?? string.Empty);
							}
						}
						info.ReturnString = InputBox.Show(new Win32Window(hwnd), text2, defaultText, info.Bool);
						return true;
					}
					case BarCommand.PlaySound:
					{
						string text3 = info.Object as string;
						if (!string.IsNullOrEmpty(text3) && File.Exists(text3))
						{
							FileOperationSound.Play(text3, info.Bool);
							return true;
						}
						ScriptingSystemSound scriptingSystemSound = ScriptingHelper.ParseEnum<ScriptingSystemSound>(info.Object, true);
						switch (scriptingSystemSound)
						{
						case ScriptingSystemSound.Beep:
							SystemSounds.Beep.Play();
							return false;
						case ScriptingSystemSound.Asterinsk:
							SystemSounds.Asterisk.Play();
							return false;
						case ScriptingSystemSound.Error:
							SystemSounds.Hand.Play();
							return false;
						case ScriptingSystemSound.Question:
							SystemSounds.Question.Play();
							return false;
						case ScriptingSystemSound.Exclamation:
							SystemSounds.Exclamation.Play();
							return false;
						default:
							switch (scriptingSystemSound)
							{
							case ScriptingSystemSound.Copy:
								FileOperationSound.Play(OperationSound.Copy, info.Scripting, info.Scripting);
								return false;
							case ScriptingSystemSound.Cut:
								FileOperationSound.Play(OperationSound.Cut, info.Scripting, info.Scripting);
								return false;
							case ScriptingSystemSound.Paste:
								FileOperationSound.Play(OperationSound.Paste, info.Scripting, info.Scripting);
								return false;
							case ScriptingSystemSound.Delete:
								FileOperationSound.Play(OperationSound.Delete, info.Scripting, info.Scripting);
								return false;
							default:
								return false;
							}
							break;
						}
						break;
					}
					case BarCommand.RefreshIconCache:
						ShellCleaner.ClearIconCache();
						return false;
					case BarCommand.RefreshFolderSettings:
						ShellCleaner.ClearFolderStates();
						return false;
					case BarCommand.SaveDesktopIconPos:
					case BarCommand.LoadDesktopIconPos:
						return false;
					case BarCommand.DeleteMRU:
						ShellCleaner.DeleteMRU((ShellMRU)info.Int);
						return false;
					default:
					{
						bool result;
						switch (command)
						{
						case BarCommand.RenameItem:
							if (ShellMethods.IsIDLNullOrEmpty(info.IDL) && info.Strs != null && info.Strs.Length > 1 && !string.IsNullOrEmpty(info.Strs[0]) && !string.IsNullOrEmpty(info.Strs[1]))
							{
								using (ShellItem shellItem = new ShellItem(PathString.Unquote(info.Strs[0])))
								{
									info.IDL = shellItem.IDL;
								}
								info.Str = PathString.Unquote(info.Strs[1]);
							}
							if (!ShellMethods.IsIDLNullOrEmpty(info.IDL) && PathString.IsValidFileName(info.Str))
							{
								ScriptingFileOperations @int = (ScriptingFileOperations)info.Int;
								if (@int.HasFlag(ScriptingFileOperations.NoOpForReadOnly))
								{
									try
									{
										using (ShellItem shellItem2 = new ShellItem(info.IDL, false))
										{
											if (new FileInfo(shellItem2.Path).Attributes.HasFlag(FileAttributes.ReadOnly))
											{
												result = false;
												break;
											}
										}
									}
									catch
									{
										result = false;
										break;
									}
								}
								using (FileOperationProgressSink fileOperationProgressSink = new FileOperationProgressSink(true))
								{
									if (ShellMethods.Rename(info.IDL, info.Str, hwnd, fileOperationProgressSink, @int.HasFlag(ScriptingFileOperations.RenameCollision)))
									{
										using (ShellItem shellItem3 = new ShellItem(fileOperationProgressSink.PIDL, false))
										{
											if (shellItem3.HasPath)
											{
												info.ReturnString = shellItem3.Path;
											}
										}
									}
								}
							}
							return false;
						case BarCommand.RenameDialogSelection:
						case BarCommand.RenameDialogAll:
						case BarCommand.CopyFolderSkelton:
						case BarCommand.AnalyzeFolder:
						case BarCommand.EditAttributes:
						case BarCommand.CreateSymbolicLink:
						case BarCommand.SetViewSync:
						case BarCommand.GetViewSync:
							return false;
						case BarCommand.FileOperation:
						{
							string[] strs = info.Strs;
							string str = info.Str;
							switch (info.Int)
							{
							case 0:
							case 1:
								if (strs != null && strs.Length != 0 && !string.IsNullOrWhiteSpace(str))
								{
									FileOperationOptions fileOperationOptions = (FileOperationOptions)((info.Ints != null && info.Ints.Length != 0) ? info.Ints[0] : 0);
									bool flag = info.Int == 0;
									ShellFileOperationArgs shellFileOperationArgs = new ShellFileOperationArgs(flag, null, null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default);
									List<IntPtr> list = new List<IntPtr>();
									try
									{
										string[] array = strs;
										for (int i = 0; i < array.Length; i++)
										{
											IntPtr intPtr = PInvoke.SHParseDisplayName(array[i]);
											if (intPtr != IntPtr.Zero)
											{
												list.Add(intPtr);
											}
										}
										if (list.Count > 0)
										{
											using (ShellItem shellItem4 = new ShellItem(str))
											{
												if (shellItem4.Available)
												{
													IShellItemArray shellItemArray = null;
													try
													{
														if (PInvoke.SHCreateShellItemArrayFromIDLists(list.Count, list.ToArray(), out shellItemArray) == 0)
														{
															if (flag && !fileOperationOptions.HasFlag(FileOperationOptions.NoCopyCreationTime))
															{
																if (fileOperationOptions.HasFlag(FileOperationOptions.CopyCreationTime))
																{
																	ShellFileOperationArgs shellFileOperationArgs2 = shellFileOperationArgs;
																	shellFileOperationArgs2.PostOperation = (FileOperationEventHandler)Delegate.Combine(shellFileOperationArgs2.PostOperation, ShellFileOperation.ExplicitCopyCreationTimeCallback);
																}
																else
																{
																	ShellFileOperationArgs shellFileOperationArgs3 = shellFileOperationArgs;
																	shellFileOperationArgs3.PostOperation = (FileOperationEventHandler)Delegate.Combine(shellFileOperationArgs3.PostOperation, ShellFileOperation.CopyCreationTimeCallback);
																}
															}
															if (fileOperationOptions.HasFlag(FileOperationOptions.NoVerify))
															{
																shellFileOperationArgs.PreOperation = null;
															}
															else if (fileOperationOptions.HasFlag(FileOperationOptions.Verify))
															{
																shellFileOperationArgs.PreOperation = ShellFileOperation.ExplicitCheckHashOnPreMoveCallback;
																ShellFileOperationArgs shellFileOperationArgs4 = shellFileOperationArgs;
																shellFileOperationArgs4.PostOperation = (FileOperationEventHandler)Delegate.Combine(shellFileOperationArgs4.PostOperation, ShellFileOperation.ExplicitCheckHashOnPostOperationCallback);
															}
															else
															{
																ShellFileOperationArgs shellFileOperationArgs5 = shellFileOperationArgs;
																shellFileOperationArgs5.PostOperation = (FileOperationEventHandler)Delegate.Combine(shellFileOperationArgs5.PostOperation, ShellFileOperation.CheckHashOnPostOperationCallback);
															}
															ShellFileOperation.Copy(shellItemArray, shellItem4, shellFileOperationArgs);
														}
													}
													finally
													{
														if (shellItemArray != null)
														{
															Marshal.ReleaseComObject(shellItemArray);
														}
													}
												}
											}
										}
										break;
									}
									finally
									{
										list.FreePidls();
									}
								}
								SystemSounds.Asterisk.Play2();
								break;
							case 2:
								if (strs != null && strs.Length != 0)
								{
									FileOperationOptions opt = (FileOperationOptions)info.Ints[0];
									IntPtr[] pidls = strs.AllocatePidls();
									IShellItemArray shellItemArray2 = ShellMethods.CreateShellItemArray(pidls);
									try
									{
										ShellFileOperation.Delete(shellItemArray2, hwnd, opt, OperationLogger.LogSite.Unknown);
										break;
									}
									finally
									{
										if (shellItemArray2 != null)
										{
											Marshal.ReleaseComObject(shellItemArray2);
										}
										pidls.FreePidls();
									}
								}
								SystemSounds.Asterisk.Play2();
								break;
							case 3:
								if (!string.IsNullOrEmpty(str))
								{
									if (!ShellMethods.ClipboardContainsFileDropList(true, true))
									{
										break;
									}
									using (ShellItem shellItem5 = new ShellItem(str))
									{
										if (shellItem5.Available)
										{
											FileOperationSound.Play(OperationSound.Paste, false, false);
											shellItem5.PasteInto(OperationLogger.LogSite.Unknown);
										}
										break;
									}
								}
								SystemSounds.Asterisk.Play2();
								break;
							}
							return true;
						}
						case BarCommand.EmptyRecycleBin:
							PInvoke.SHEmptyRecycleBin(hwnd, null, 0);
							return true;
						case BarCommand.OpenFileDialog:
							using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
							{
								ScriptingDialogOptions int2 = (ScriptingDialogOptions)info.Int;
								string[] array2 = new string[]
								{
									string.Empty,
									string.Empty,
									string.Empty
								};
								if (info.Strs != null && info.Strs.Length > 2)
								{
									array2 = new string[]
									{
										info.Strs[0] ?? string.Empty,
										info.Strs[1] ?? string.Empty,
										info.Strs[2] ?? string.Empty
									};
								}
								openFileDialog.CheckFileExists = !int2.HasFlag(ScriptingDialogOptions.NoCheckFileExists);
								openFileDialog.CheckPathExists = !int2.HasFlag(ScriptingDialogOptions.NoCheckPathExists);
								openFileDialog.Multiselect = int2.HasFlag(ScriptingDialogOptions.Multiple);
								try
								{
									openFileDialog.Filter = array2[0];
								}
								catch
								{
								}
								openFileDialog.InitialDirectory = array2[1];
								openFileDialog.Title = array2[2];
								openFileDialog.RestoreDirectory = true;
								if (DialogResult.OK == openFileDialog.ShowDialog(new Win32Window(info.Hwnd)))
								{
									if (openFileDialog.Multiselect)
									{
										info.ReturnStringArray = openFileDialog.FileNames;
									}
									else
									{
										info.ReturnString = openFileDialog.FileName;
									}
								}
							}
							return true;
						case BarCommand.SaveFileDialog:
							using (System.Windows.Forms.SaveFileDialog saveFileDialog = new System.Windows.Forms.SaveFileDialog())
							{
								ScriptingDialogOptions int3 = (ScriptingDialogOptions)info.Int;
								string[] array3 = new string[]
								{
									string.Empty,
									string.Empty,
									string.Empty
								};
								if (info.Strs != null && info.Strs.Length > 2)
								{
									array3 = new string[]
									{
										info.Strs[0] ?? string.Empty,
										info.Strs[1] ?? string.Empty,
										info.Strs[2] ?? string.Empty
									};
								}
								try
								{
									saveFileDialog.Filter = array3[0];
								}
								catch
								{
								}
								saveFileDialog.InitialDirectory = array3[1];
								saveFileDialog.Title = array3[2];
								saveFileDialog.OverwritePrompt = !int3.HasFlag(ScriptingDialogOptions.NoOverwirtePrompt);
								saveFileDialog.RestoreDirectory = true;
								if (DialogResult.OK == saveFileDialog.ShowDialog(new Win32Window(info.Hwnd)))
								{
									info.ReturnString = saveFileDialog.FileName;
								}
							}
							return true;
						case BarCommand.FolderBrowserDialog:
							using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
							{
								ScriptingDialogOptions int4 = (ScriptingDialogOptions)info.Int;
								string[] array4 = new string[]
								{
									info.Strs[0] ?? string.Empty,
									info.Strs[1] ?? string.Empty
								};
								folderBrowserDialog.Description = array4[0];
								folderBrowserDialog.SelectedPath = array4[1];
								folderBrowserDialog.ShowNewFolderButton = !int4.HasFlag(ScriptingDialogOptions.NoShowNewFolderButton);
								if (DialogResult.OK == folderBrowserDialog.ShowDialog(new Win32Window(info.Hwnd)))
								{
									info.ReturnString = folderBrowserDialog.SelectedPath;
								}
							}
							return true;
						case BarCommand.RenameMultiple:
							if (info.Strs == null || info.Strs.Length == 0)
							{
								info.ReturnBoolean = false;
							}
							else
							{
								ScriptingFileOperations int5 = (ScriptingFileOperations)info.Int;
								FileOperationCollision collision = int5.HasFlag(ScriptingFileOperations.NoOpForIfCollision) ? FileOperationCollision.Confirm : FileOperationCollision.Rename;
								bool fPreserveExt = int5.HasFlag(ScriptingFileOperations.PreserveExtension);
								string[] array5 = info.Object as string[];
								if (array5 == null || array5.Length == 0)
								{
									info.ReturnBoolean = FileOperationHelper.RenameMultipleClipboard(info.Strs, fPreserveExt, collision, info.Hwnd);
								}
								else
								{
									info.ReturnBoolean = FileOperationHelper.RenameMultiple(info.Strs, array5, fPreserveExt, collision, info.Hwnd, null);
								}
							}
							return true;
						case BarCommand.Export:
							if (info.Int == 0)
							{
								info.Int = 65535;
							}
							if (string.IsNullOrEmpty(info.Str))
							{
								using (System.Windows.Forms.SaveFileDialog saveFileDialog2 = new System.Windows.Forms.SaveFileDialog())
								{
									saveFileDialog2.Filter = "XML file (*.xml)|*.xml";
									saveFileDialog2.FileName = "QTTabBarConfig";
									saveFileDialog2.RestoreDirectory = true;
									if (DialogResult.OK != saveFileDialog2.ShowDialog(new Win32Window(hwnd)))
									{
										result = true;
										break;
									}
									info.Str = saveFileDialog2.FileName;
								}
							}
							if (!string.IsNullOrEmpty(info.Str))
							{
								Config.Serialize(info.Str, (ConfigExportParts)info.Int);
							}
							return true;
						case BarCommand.Import:
							if (info.Int == 0)
							{
								info.Int = 65535;
							}
							if (string.IsNullOrEmpty(info.Str))
							{
								using (System.Windows.Forms.OpenFileDialog openFileDialog2 = new System.Windows.Forms.OpenFileDialog())
								{
									openFileDialog2.Filter = "XML file (*.xml)|*.xml";
									openFileDialog2.RestoreDirectory = true;
									if (DialogResult.OK != openFileDialog2.ShowDialog(new Win32Window(hwnd)))
									{
										result = false;
										break;
									}
									info.Str = openFileDialog2.FileName;
								}
							}
							return !string.IsNullOrEmpty(info.Str) && Config.Deserialize(info.Str, (ConfigExportParts)info.Int);
						default:
							return false;
						}
						return result;
					}
					}
				}
				else
				{
					if (command == BarCommand.ShowMessageForm)
					{
						MessageForm.ShowWithoutStringResource(hwnd, info.Str, "QTTabBar", (MessageBoxIcon)info.Ints[1], info.Ints[0], true, false);
						return true;
					}
					if (command != BarCommand.GetClipboardString)
					{
						if (command != BarCommand.SetClipboardString)
						{
							return false;
						}
					}
					else
					{
						try
						{
							info.ReturnString = Clipboard.GetText();
							return false;
						}
						catch
						{
							return false;
						}
					}
					try
					{
						if (info.Str == null)
						{
							info.Str = string.Empty;
						}
						Clipboard.SetText(info.Str);
						return false;
					}
					catch
					{
						return false;
					}
				}
				KeyboardShortcutFinder.ShowFinder();
				return true;
			}
			if (command <= BarCommand.WriteText)
			{
				switch (command)
				{
				case BarCommand.CreateNewGroupFromPath:
					if (info.Strs != null)
					{
						string text4 = PathString.LimitLength(info.Str, 128);
						List<byte[]> list2 = new List<byte[]>();
						string[] array = info.Strs;
						for (int i = 0; i < array.Length; i++)
						{
							using (ShellItem shellItem6 = new ShellItem(array[i]))
							{
								if (shellItem6.Available)
								{
									list2.Add(shellItem6.IDL);
									if (string.IsNullOrEmpty(text4))
									{
										text4 = shellItem6.DisplayName;
									}
								}
							}
						}
						string text5 = NewGroupOrLibraryForm.Create(text4, list2);
						if (text5 != null)
						{
							info.ReturnString = text5;
							return true;
						}
					}
					return false;
				case BarCommand.CreateNewLibraryFromTab:
				case BarCommand.CreateNewLibraryFromPath:
					break;
				case BarCommand.CreateNewApplicationLauncher:
					if (info.Strs != null && info.Strs.Length > 1)
					{
						List<string> list3 = new List<string>();
						list3.Add(info.Strs[0]);
						list3.Add(info.Strs[1]);
						if (info.Strs.Length > 2)
						{
							list3.Add(info.Strs[2]);
						}
						else
						{
							list3.Add(string.Empty);
						}
						if (info.Strs.Length > 3)
						{
							list3.Add(info.Strs[3]);
						}
						else
						{
							list3.Add(string.Empty);
						}
						info.ReturnString = LauncherManager.AddFile(list3.ToArray(), info.Bool);
					}
					return true;
				case BarCommand.GetApplicationLauncher:
					if (!string.IsNullOrEmpty(info.Str))
					{
						info.ReturnStringArray = LauncherManager.Get(info.Str);
					}
					return true;
				case BarCommand.DeleteApplicationLauncher:
					if (!string.IsNullOrEmpty(info.Str))
					{
						LauncherManager.Delete(info.Str);
					}
					return true;
				case BarCommand.LaunchApplication:
					if (!string.IsNullOrEmpty(info.Str))
					{
						AppLauncher.Execute(info.Str, IntPtr.Zero, TokenReplacer.Null);
					}
					return true;
				default:
					if (command == BarCommand.WriteText)
					{
						if (info.Strs != null && info.Strs.Length > 1)
						{
							int mode = 0;
							int codePage = 0;
							if (info.Ints != null && info.Ints.Length > 1)
							{
								mode = info.Ints[0];
								codePage = info.Ints[1];
							}
							FileOperationHelper.WriteText(info.Strs[0], info.Strs[1], (ScriptingTextFileModes)mode, null, codePage);
						}
						return true;
					}
					break;
				}
			}
			else
			{
				if (command == BarCommand.ClipboardPath || command == BarCommand.ClipboardName)
				{
					try
					{
						using (ShellItem shellItem7 = new ShellItem(info.IDL, false))
						{
							if (shellItem7.Available)
							{
								string text6 = (info.Command == BarCommand.ClipboardName) ? shellItem7.DisplayName : shellItem7.Path;
								if (!string.IsNullOrEmpty(text6))
								{
									ShellMethods.SetStringClipboard(text6, true);
								}
								info.ReturnString = text6;
							}
						}
					}
					catch
					{
					}
					return true;
				}
				if (command == BarCommand.SetFolderOptions)
				{
					if (info.Ints != null && info.Ints.Length > 1)
					{
						ShellSettings.SetFolderOptions((FolderOptionValues)info.Ints[0], (FolderOptionValues)info.Ints[1]);
					}
				}
			}
			return false;
		}

		ExplorerManager explorerManager;

		ICommandInvokerWindow commandInvokerWindow;

		TokenReplacer tokenReplacer;

		TargetView targetViewInit;

		QTabItem tabSource;

		static IList<string> activeScriptExtensios;

		sealed class InvokerCache
		{
			public InvokerCache(CommandInvoker initInvoker)
			{
				this.initInvoker = initInvoker;
				this.dic = new Dictionary<TargetView, CommandInvoker>();
				this.dic[this.initInvoker.targetViewInit] = initInvoker;
			}

			public CommandInvoker Get(TargetView targetViewCommand)
			{
				targetViewCommand = CommandInvoker.MakeTargetViewFromCommandAndEnvironment(targetViewCommand, this.initInvoker.EnvironmentTargetView);
				CommandInvoker commandInvoker;
				if (this.dic.TryGetValue(targetViewCommand, out commandInvoker))
				{
					return commandInvoker;
				}
				commandInvoker = new CommandInvoker(this.initInvoker.commandInvokerWindow, targetViewCommand, this.initInvoker.EnvironmentTargetView, this.initInvoker.tabSource)
				{
					UserEventDataKey = this.initInvoker.UserEventDataKey,
					UserEventDataStr = this.initInvoker.UserEventDataStr,
					InvokerCacheInstance = this
				};
				this.dic[targetViewCommand] = commandInvoker;
				return commandInvoker;
			}

			IDictionary<TargetView, CommandInvoker> dic;

			CommandInvoker initInvoker;
		}
	}
}
