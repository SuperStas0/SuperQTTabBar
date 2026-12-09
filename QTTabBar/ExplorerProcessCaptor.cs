using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("D2BF470E-ED1C-487F-AAAA-2BD8835EB6CE")]
	public class ExplorerProcessCaptor : IShellExecuteHook
	{
		public int Execute(ref SHELLEXECUTEINFO sei)
		{
			if (LaunchFilter.skip(ref sei))
			{
				return 1;
			}
			if (ExplorerProcessCaptor.fEntered)
			{
				return 1;
			}
			try
			{
				ExplorerProcessCaptor.fEntered = true;
				Config.Initialize(false);
				if (!Config.Bool(Scts.CaptureWindow))
				{
					return 1;
				}
				bool flag = sei.fMask.HasFlag(SEEMASK.IDLIST) && sei.lpIDList != IntPtr.Zero;
				if (flag || sei.lpFile != IntPtr.Zero)
				{
					using (ShellItem shellItem = flag ? new ShellItem(sei.lpIDList, false) : new ShellItem(Marshal.PtrToStringUni(sei.lpFile)))
					{
						if (shellItem.IsFolder || string.Equals(shellItem.Path, "::{52205FD8-5DFB-447D-801A-D0B52F2E83E1}", StringComparison.OrdinalIgnoreCase) || string.Equals(shellItem.Path, "shell:::{52205fd8-5dfb-447d-801a-d0b52f2e83e1}", StringComparison.OrdinalIgnoreCase))
						{
							string text = Marshal.PtrToStringUni(sei.lpVerb);
							bool flag2 = false;
							if (string.Equals(text, "opennewprocess", StringComparison.OrdinalIgnoreCase))
							{
								return 1;
							}
							if (string.Equals(text, "opennewwindow", StringComparison.OrdinalIgnoreCase))
							{
								if (QEnvironment.IsWindows10AndLater)
								{
									flag2 = PathString.IsDefaultPath(shellItem.Path);
									if (!flag2 || Config.Bool(Scts.NoCaptureWinKeyAndE))
									{
										if (Config.Bool(Scts.OpenFolderInCurrentMonitor))
										{
											WindowUtil.SetNextWindowScreen(Control.MousePosition);
										}
										return 1;
									}
								}
								else if ((sei.fMask != (SEEMASK.IDLIST | SEEMASK.NOASYNC | SEEMASK.WAITFORINPUTIDLE) || !string.Equals("::{031E4825-7B94-4DC3-B131-E946B44C8DD5}", shellItem.Path, StringComparison.OrdinalIgnoreCase)) && (Config.Bool(Scts.NoCaptureWinKeyAndE) || sei.fMask != (SEEMASK)1048588 || !string.Equals("::{20D04FE0-3AEA-1069-A2D8-08002B30309D}", shellItem.Path, StringComparison.OrdinalIgnoreCase)))
								{
									if (Config.Bool(Scts.OpenFolderInCurrentMonitor))
									{
										WindowUtil.SetNextWindowScreen(Control.MousePosition);
									}
									return 1;
								}
							}
							else
							{
								if (!string.IsNullOrEmpty(text) && !string.Equals(text, "QTTabBar.openInTab", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "QTTabBar.openNewTab", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "open", StringComparison.OrdinalIgnoreCase))
								{
									return 1;
								}
								if ((string.IsNullOrEmpty(text) || string.Equals(text, "open", StringComparison.OrdinalIgnoreCase)) && PathString.IsCompressedFile(shellItem.Path) && !ExplorerProcessCaptor.defaultVerbIsExplore(PathString.GetExtension(shellItem.Path)))
								{
									return 1;
								}
							}
							if (WindowCaptureManager.IsExcluded(shellItem))
							{
								return 1;
							}
							Point pntScreen = Config.Bool(Scts.MoveCaptorWindow) ? Control.MousePosition : Point.Empty;
							ItemIDList[] idls;
							if (flag2)
							{
								int defaultLaunchTo = QEnvironment.DefaultLaunchTo;
								Guid guid;
								if (defaultLaunchTo != 1)
								{
									if (defaultLaunchTo != 3)
									{
										guid = Guid.Empty;
									}
									else
									{
										guid = COMGUIDS.FOLDERID_Downloads;
									}
								}
								else
								{
									guid = COMGUIDS.FOLDERID_ComputerFolder;
								}
								if (guid != Guid.Empty)
								{
									using (ShellItem shellItem2 = new ShellItem(guid))
									{
										idls = shellItem2.ItemIDList.AsArray<ItemIDList>();
										goto IL_2E5;
									}
								}
								using (ShellItem shellItem3 = new ShellItem("shell:::{679f85cb-0220-4080-b29b-5540cc05aab6}"))
								{
									idls = shellItem3.ItemIDList.AsArray<ItemIDList>();
									goto IL_2E5;
								}
							}
							idls = shellItem.ItemIDList.AsArray<ItemIDList>();
							IL_2E5:
							if (ExplorerOpener.Delegate(idls, pntScreen, TargetView.None, (BarCommandOptions)0))
							{
								ShellExtHelper.BroadCastShellFileOpened();
								return 0;
							}
							if (Config.Bool(Scts.OpenFolderInCurrentMonitor))
							{
								WindowUtil.SetNextWindowScreen(Control.MousePosition);
							}
							return 1;
						}
					}
				}
				if (sei.lpFile != IntPtr.Zero)
				{
					string a = Marshal.PtrToStringUni(sei.lpFile);
					if (string.Equals(a, "explorer.exe", StringComparison.OrdinalIgnoreCase) || string.Equals(a, QEnvironment.ExplorerPath, StringComparison.OrdinalIgnoreCase))
					{
						if (WindowUtil.GetShellTrayWnd() == IntPtr.Zero)
						{
							return 1;
						}
						ShellItem shellItem4 = null;
						BarCommandOptions barCommandOptions = (BarCommandOptions)0;
						if (sei.lpParameters != IntPtr.Zero)
						{
							string text2 = Marshal.PtrToStringUni(sei.lpParameters);
							if (!string.IsNullOrEmpty(text2))
							{
								string path;
								string text3;
								if (!ExplorerProcessCaptor.TryParseCommandlineParams(text2, out path, out text3))
								{
									path = text2;
								}
								shellItem4 = new ShellItem(path, sei.hwnd, ResolveOption.UI, Resolver.InitializeResolverLongTimeout());
								if (!shellItem4.Available)
								{
									shellItem4 = null;
									text3 = null;
								}
								else if (!shellItem4.IsFolder)
								{
									ShellItem shellItem5 = shellItem4;
									shellItem4 = shellItem4.Parent;
									shellItem5.Dispose();
									if (!shellItem4.Available || !shellItem4.IsFolder)
									{
										shellItem4.Dispose();
										shellItem4 = null;
										text3 = null;
									}
								}
								if (!string.IsNullOrEmpty(text3))
								{
									ExplorerProcessCaptor.WriteSelection(text3);
									barCommandOptions |= BarCommandOptions.StartUpSelection;
								}
							}
						}
						IntPtr pidl;
						if (shellItem4 == null && PInvoke.SHGetKnownFolderIDList(COMGUIDS.FOLDERID_UsersLibraries, 0, IntPtr.Zero, out pidl) == 0)
						{
							shellItem4 = new ShellItem(pidl, true);
						}
						if (shellItem4 != null && shellItem4.Available)
						{
							using (shellItem4)
							{
								if (WindowCaptureManager.IsExcluded(shellItem4))
								{
									return 1;
								}
								Point point = Config.Bool(Scts.MoveCaptorWindow) ? Control.MousePosition : Point.Empty;
								if (ExplorerOpener.Delegate(shellItem4.ItemIDList.AsArray<ItemIDList>(), point, TargetView.None, barCommandOptions))
								{
									ShellExtHelper.BroadCastShellFileOpened();
									return 0;
								}
								if (Config.Bool(Scts.OpenFolderInCurrentMonitor))
								{
									WindowUtil.SetNextWindowScreen(point);
								}
								if (ExplorerOpener.PerformNew(shellItem4.ItemIDList.AsArray<ItemIDList>(), TargetView.None, (BarCommandOptions)0))
								{
									return 0;
								}
								return 1;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			finally
			{
				ExplorerProcessCaptor.fEntered = false;
			}
			return 1;
		}

		internal static void InitializeUser()
		{
			if (Config.Bool(Scts.CaptureWindowByShellExeHook))
			{
				bool flag = false;
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer"))
				{
					if (registryKey != null)
					{
						object value = registryKey.GetValue("EnableShellExecuteHooks");
						flag = (value != null && value is int && (int)value == 1);
					}
				}
				if (!flag)
				{
					string text = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\QTTabBar\\ShellExt\\ShellExecuteHook\\EnableShellExecuteHook.exe";
					if (!File.Exists(text))
					{
						ErrorDialog.Show(ErrorKind.EnableShellExecuteHooksNotFound, IntPtr.Zero, null, null, null);
					}
					else
					{
						try
						{
							Process.Start(new ProcessStartInfo(text)
							{
								Arguments = "/y"
							}).WaitForExit();
						}
						catch
						{
						}
						using (RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer"))
						{
							if (registryKey2 != null)
							{
								object value2 = registryKey2.GetValue("EnableShellExecuteHooks");
								flag = (value2 != null && value2 is int && (int)value2 == 1);
							}
						}
					}
				}
				using (RegistryKey registryKey3 = RegistryUtil.OpenUserRoot(true))
				{
					if (registryKey3 != null)
					{
						if (flag)
						{
							registryKey3.SetValue("ShellExecuteHookEnabledByQTTabBar", 1);
						}
						else
						{
							registryKey3.SetValue("ShellExecuteHookEnabledByQTTabBar", 0);
							Config.Set(Scts.CaptureWindowByShellExeHook, false);
							Config.Save(registryKey3);
						}
					}
					return;
				}
			}
			using (RegistryKey registryKey4 = RegistryUtil.OpenUserRoot(true))
			{
				if (registryKey4 != null)
				{
					object value3 = registryKey4.GetValue("ShellExecuteHookEnabledByQTTabBar");
					if (value3 != null && value3 is int && (int)value3 != 0)
					{
						bool flag2 = false;
						using (RegistryKey registryKey5 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer"))
						{
							if (registryKey5 != null)
							{
								object value4 = registryKey5.GetValue("EnableShellExecuteHooks");
								flag2 = (value4 != null && value4 is int && (int)value4 == 1);
							}
						}
						if (flag2)
						{
							string text2 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\QTTabBar\\ShellExt\\ShellExecuteHook\\EnableShellExecuteHook.exe";
							if (!File.Exists(text2))
							{
								ErrorDialog.Show(ErrorKind.EnableShellExecuteHooksNotFound, IntPtr.Zero, null, null, null);
							}
							else
							{
								try
								{
									Process.Start(new ProcessStartInfo(text2)
									{
										Arguments = "/n"
									}).WaitForExit();
								}
								catch
								{
								}
								using (RegistryKey registryKey6 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer"))
								{
									if (registryKey6 != null)
									{
										object value5 = registryKey6.GetValue("EnableShellExecuteHooks");
										flag2 = (value5 != null && value5 is int && (int)value5 == 1);
									}
								}
							}
						}
						if (!flag2)
						{
							registryKey4.SetValue("ShellExecuteHookEnabledByQTTabBar", 0);
						}
						else
						{
							registryKey4.SetValue("ShellExecuteHookEnabledByQTTabBar", 1);
							Config.Set(Scts.CaptureWindowByShellExeHook, true);
							Config.Save(registryKey4);
						}
					}
				}
			}
		}

		internal static bool EnabledInLocalMachine
		{
			get
			{
				try
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer"))
					{
						if (registryKey != null)
						{
							object value = registryKey.GetValue("EnableShellExecuteHooks");
							if (value != null && value is int)
							{
								return (int)value != 0;
							}
						}
					}
				}
				catch
				{
				}
				return true;
			}
		}

		static bool defaultVerbIsExplore(string ext)
		{
			if (!string.IsNullOrEmpty(ext))
			{
				StringBuilder stringBuilder = new StringBuilder(260);
				int capacity = stringBuilder.Capacity;
				if (MCR.SUCCEEDED(PInvoke.AssocQueryString(ASSOCF.NONE, ASSOCSTR.COMMAND, ext, null, stringBuilder, ref capacity)))
				{
					return stringBuilder.ToString() == PathString.ExpandEnvironmentVariables("%SystemRoot%\\Explorer.exe /idlist,%I,%L");
				}
			}
			return false;
		}

		static bool TryParseCommandlineParams(string param, out string path, out string selection)
		{
			selection = null;
			Match match = new Regex("( ?(/|,)select, ?((?<SELQ>\"[^\"/]+\")|(?<SEL>[^,/]+))| ?(/|,)root,\\s?((?<ROOTQ>\"[^\"/]+\")|(?<ROOT>[^,/]+)))+", RegexOptions.IgnoreCase).Match(param);
			if (match.Success)
			{
				Group group = match.Groups["SEL"];
				Group group2 = match.Groups["SELQ"];
				Group group3 = match.Groups["ROOT"];
				Group group4 = match.Groups["ROOTQ"];
				try
				{
					if (group3.Success)
					{
						path = group3.Value;
						return true;
					}
					if (group4.Success)
					{
						path = group4.Value.Trim(new char[]
						{
							'"'
						});
						return true;
					}
					if (group.Success)
					{
						selection = group.Value;
						if (PathString.IsDrive(selection))
						{
							path = "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}";
						}
						else
						{
							path = Path.GetDirectoryName(selection);
						}
						return true;
					}
					if (group2.Success)
					{
						selection = group2.Value.Trim(new char[]
						{
							'"'
						});
						if (PathString.IsDrive(selection))
						{
							path = "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}";
						}
						else
						{
							path = Path.GetDirectoryName(selection);
						}
						return true;
					}
				}
				catch
				{
				}
			}
			path = null;
			return false;
		}

		static void WriteSelection(string pathSelection)
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, true))
				{
					registryKey.SetValue("StartUpSelection", PathString.LimitLength(pathSelection, 5120));
				}
			}
			catch
			{
			}
		}

		internal static string ReadSelection(bool fNoDelete = false)
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, false))
				{
					if (registryKey != null)
					{
						string valueSafe = RegistryUtil.GetValueSafe<string>(registryKey, "StartUpSelection", null);
						if (!fNoDelete)
						{
							registryKey.DeleteValue("StartUpSelection", false);
							registryKey.DeleteValue("StartUpSelectionView", false);
						}
						return valueSafe;
					}
				}
			}
			catch
			{
			}
			return null;
		}

		internal static void WriteSelectionView(TargetView targetView)
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, true))
				{
					registryKey.SetValue("StartUpSelectionView", (int)targetView);
				}
			}
			catch
			{
			}
		}

		internal static TargetView ReadSelectionView()
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, false))
				{
					if (registryKey != null)
					{
						return (TargetView)RegistryUtil.GetValueSafe<int>(registryKey, "StartUpSelectionView", -4);
					}
				}
			}
			catch
			{
			}
			return TargetView.Invalid;
		}

		const string VERB_OPEN = "open";

		const string VERB_OPEN_NEWWINDOW = "opennewwindow";

		const string VERB_OPENPROC = "opennewprocess";

		const string REG_ENABLESHELLEXECUTEHOOKS = "Software\\Microsoft\\Windows\\CurrentVersion\\Policies\\Explorer";

		const string VAL_ENABLESHELLEXECUTEHOOKS = "EnableShellExecuteHooks";

		static volatile bool fEntered;
	}
}
