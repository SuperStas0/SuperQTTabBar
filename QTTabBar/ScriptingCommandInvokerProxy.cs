using System;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;
using QTPlugin;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class ScriptingCommandInvokerProxy
	{
		public static object Invoke(CommandInfoBase info, object arg1, object arg2, object arg3, object arg4, object arg5, object arg6, object arg7, object arg8)
		{
			ScriptingCommand scriptingCommand = info.ScriptingCommand;
			if (scriptingCommand <= ScriptingCommand.CreateApplicationLauncher)
			{
				if (scriptingCommand == ScriptingCommand.CreateGroup)
				{
					info.Strs = ScriptingHelper.MakeStringArrayFromArg(arg1);
					info.Str = ScriptingHelper.EnsureArg<string>(arg2);
					CommandInvoker.InvokeNeutral(info, info.Hwnd);
					return info.ReturnString;
				}
				if (scriptingCommand == ScriptingCommand.CreateApplicationLauncher)
				{
					info.Strs = ScriptingHelper.MakeStringArrayFromArg(arg1);
					info.Bool = ScriptingHelper.EnsureArg<bool>(arg2);
					CommandInvoker.InvokeNeutral(info, info.Hwnd);
					return info.ReturnString;
				}
			}
			else if (scriptingCommand != ScriptingCommand.ComputeFileHash)
			{
				switch (scriptingCommand)
				{
				case ScriptingCommand.CopyFile:
				case ScriptingCommand.MoveFile:
					if (arg1 == null || arg2 == null)
					{
						if (info.Scripting)
						{
							throw new ArgumentNullException();
						}
						ScriptingCommandInvokerProxy.alertArgNull(info.Hwnd);
						return null;
					}
					else
					{
						info.Strs = ScriptingHelper.MakeStringArrayFromArg(arg1);
						info.Str = arg2.ToString();
						info.Int = ((info.ScriptingCommand == ScriptingCommand.MoveFile) ? 1 : 0);
						info.Ints = new int[]
						{
							(int)ScriptingHelper.ParseEnum<FileOperationOptions>(arg3, true)
						};
						CommandInvoker.InvokeNeutral(info, info.Hwnd);
					}
					break;
				case ScriptingCommand.DeleteFile:
					if (arg1 == null)
					{
						if (info.Scripting)
						{
							throw new ArgumentNullException();
						}
						ScriptingCommandInvokerProxy.alertArgNull(info.Hwnd);
						return null;
					}
					else
					{
						info.Strs = ScriptingHelper.MakeStringArrayFromArg(arg1);
						FileOperationOptions fileOperationOptions = FileOperationOptions.Normal;
						if (arg2 is bool || arg3 is bool)
						{
							if (ScriptingHelper.EnsureArg<bool>(arg2))
							{
								fileOperationOptions |= FileOperationOptions.Nuke;
							}
							if (ScriptingHelper.EnsureArg<bool>(arg3))
							{
								fileOperationOptions |= FileOperationOptions.Silent;
							}
						}
						else
						{
							fileOperationOptions = ScriptingHelper.ParseEnum<FileOperationOptions>(arg2, true);
						}
						info.Ints = new int[]
						{
							(int)fileOperationOptions
						};
						info.Int = 2;
						CommandInvoker.InvokeNeutral(info, info.Hwnd);
					}
					break;
				case ScriptingCommand.PasteToFolder:
					if (arg1 == null)
					{
						if (info.Scripting)
						{
							throw new ArgumentNullException();
						}
						ScriptingCommandInvokerProxy.alertArgNull(info.Hwnd);
						return null;
					}
					else
					{
						info.Str = arg1.ToString();
						info.Int = 3;
						CommandInvoker.InvokeNeutral(info, info.Hwnd);
					}
					break;
				case ScriptingCommand.WriteText:
					if (arg1 == null || arg2 == null)
					{
						if (info.Scripting)
						{
							throw new ArgumentNullException();
						}
						ScriptingCommandInvokerProxy.alertArgNull(info.Hwnd);
						return null;
					}
					else
					{
						info.Strs = new string[]
						{
							arg1.ToString(),
							arg2.ToString()
						};
						info.Ints = new int[]
						{
							(int)ScriptingHelper.ParseEnum<ScriptingTextFileModes>(arg3, true),
							ScriptingHelper.EnsureArg<int>(arg4)
						};
						CommandInvoker.InvokeNeutral(info, info.Hwnd);
					}
					break;
				case ScriptingCommand.EmptyRecycleBin:
					PInvoke.SHEmptyRecycleBin(info.Hwnd, null, 0);
					break;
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
					break;
				case ScriptingCommand.OpenFileDialog:
					info.Int = (int)ScriptingHelper.ParseEnum<ScriptingDialogOptions>(arg4, true);
					info.Strs = new string[]
					{
						ScriptingHelper.EnsureArg<string>(arg1),
						ScriptingHelper.EnsureArg<string>(arg3),
						ScriptingHelper.EnsureArg<string>(arg2)
					};
					CommandInvoker.InvokeNeutral(info, info.Hwnd);
					if ((info.Int & 1) == 0)
					{
						return info.ReturnString;
					}
					if (info.ReturnStringArray == null)
					{
						return null;
					}
					return new Scripting.QCollection(info.ReturnStringArray);
				case ScriptingCommand.SaveFileDialog:
					info.Int = (int)ScriptingHelper.ParseEnum<ScriptingDialogOptions>(arg4, true);
					info.Strs = new string[]
					{
						ScriptingHelper.EnsureArg<string>(arg1),
						ScriptingHelper.EnsureArg<string>(arg3),
						ScriptingHelper.EnsureArg<string>(arg2)
					};
					CommandInvoker.InvokeNeutral(info, info.Hwnd);
					return info.ReturnString;
				case ScriptingCommand.FolderBrowserDialog:
					info.Int = (int)ScriptingHelper.ParseEnum<ScriptingDialogOptions>(arg3, true);
					info.Strs = new string[]
					{
						ScriptingHelper.EnsureArg<string>(arg1),
						ScriptingHelper.EnsureArg<string>(arg2)
					};
					CommandInvoker.InvokeNeutral(info, info.Hwnd);
					return info.ReturnString;
				case ScriptingCommand.RenameMultiple:
					info.Strs = ScriptingHelper.MakeStringArrayFromArg(arg1);
					info.Object = ScriptingHelper.MakeStringArrayFromArg(arg2);
					info.Int = (int)ScriptingHelper.ParseEnum<ScriptingFileOperations>(arg3, true);
					CommandInvoker.InvokeNeutral(info, info.Hwnd);
					return info.ReturnBoolean;
				case ScriptingCommand.GetVersion:
					return QEnvironment.CurrentVersion.Major;
				case ScriptingCommand.GetPluginLibVersion:
				{
					Assembly assembly = Assembly.GetAssembly(typeof(IPluginClient));
					if (assembly != null)
					{
						object[] customAttributes = assembly.GetCustomAttributes(typeof(AssemblyFileVersionAttribute), false);
						if (customAttributes != null && customAttributes.Length != 0)
						{
							return ((AssemblyFileVersionAttribute)customAttributes[0]).Version;
						}
					}
					break;
				}
				case ScriptingCommand.GetSystemDpi:
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
					{
						if (registryKey != null)
						{
							IntPtr intPtr = RegistryUtil.ReadPtr("MessageListenerWindow", registryKey);
							if (intPtr != IntPtr.Zero)
							{
								return (int)PInvoke.SendMessage(intPtr, 32803, 0, 0);
							}
						}
					}
					return null;
				default:
					if (scriptingCommand == ScriptingCommand.GetOSVersion)
					{
						return Environment.OSVersion.Version.ToString();
					}
					break;
				}
			}
			else
			{
				string text = ScriptingHelper.EnsureArg<string>(arg1);
				if (!string.IsNullOrEmpty(text))
				{
					return QHash.GetForPathSync(text, ScriptingHelper.EnsureArg<int>(arg2));
				}
			}
			return null;
		}

		static void alertArgNull(IntPtr hwnd)
		{
			MessageForm.Show(hwnd, "Argument(s) null.", "QTTabBar", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}
}
