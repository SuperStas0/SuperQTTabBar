using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class QEnvironment
	{
		public static Version CurrentVersion
		{
			get
			{
				return new Version((int)Math.Pow(2.0, 11.0), 0);
			}
		}

		public static int Revision
		{
			get
			{
				return 0;
			}
		}

		public static int BetaRevision
		{
			get
			{
				return 2;
			}
		}

		public static Version OSVersion
		{
			get
			{
				return QEnvironment.osVersion;
			}
		}

		public static OperatingSystem OS
		{
			get
			{
				if (QEnvironment.IsWindows7)
				{
					return OperatingSystem.Windows7;
				}
				if (QEnvironment.IsWindows8)
				{
					return OperatingSystem.Windows8;
				}
				if (!QEnvironment.IsWindows11)
				{
					return OperatingSystem.Windows10;
				}
				return OperatingSystem.Windows11;
			}
		}

		public static bool IsWindows7
		{
			get
			{
				return QEnvironment.osVersion.Major == 6 && QEnvironment.osVersion.Minor == 1;
			}
		}

		public static bool LaterThan7
		{
			get
			{
				return QEnvironment.osVersion.Major > 6 || (QEnvironment.osVersion.Major == 6 && QEnvironment.osVersion.Minor > 1);
			}
		}

		public static bool IsWindows8
		{
			get
			{
				return QEnvironment.osVersion.Major == 6 && (QEnvironment.osVersion.Minor == 2 || QEnvironment.osVersion.Minor == 3);
			}
		}

		public static bool IsWindows8_0
		{
			get
			{
				return QEnvironment.osVersion.Major == 6 && QEnvironment.osVersion.Minor == 2;
			}
		}

		public static bool IsWindows8_1
		{
			get
			{
				return QEnvironment.osVersion.Major == 6 && QEnvironment.osVersion.Minor == 3;
			}
		}

		public static bool IsWindows10
		{
			get
			{
				return (QEnvironment.osVersion.Major == 10 && QEnvironment.osVersion.Minor >= 0) || (QEnvironment.osVersion.Major == 6 && QEnvironment.osVersion.Minor == 4);
			}
		}

		public static bool IsWindows10AndLater
		{
			get
			{
				return QEnvironment.osVersion.Major >= 10 || (QEnvironment.osVersion.Major == 6 && QEnvironment.osVersion.Minor == 4);
			}
		}

		public static bool IsWindows11
		{
			get
			{
				return QEnvironment.osVersion.Major == 10 && QEnvironment.osVersion.Build >= 22000;
			}
		}

		public static bool LaterThan8_1
		{
			get
			{
				return QEnvironment.IsWindows10AndLater || QEnvironment.IsWindows8_1;
			}
		}

		public static bool LaterThan10Beta17666
		{
			get
			{
				return QEnvironment.IsWindows10AndLater || (QEnvironment.IsWindows10 && QEnvironment.OSVersion.Build >= 17666);
			}
		}

		public static bool RightToLeft
		{
			get
			{
				return QEnvironment.rtl;
			}
		}

		public static bool IsJapanese
		{
			get
			{
				return CultureInfo.CurrentUICulture.Name == "ja-JP";
			}
		}

		public static bool IsShellProcess
		{
			get
			{
				if (!QEnvironment.fShellProcessChecked)
				{
					try
					{
						QEnvironment.fShellProcessChecked = true;
						int currentProcessId = PInvoke.GetCurrentProcessId();
						int windowProcessId = PInvoke.GetWindowProcessId(WindowUtil.GetShellTrayWnd());
						if (currentProcessId != 0 && currentProcessId == windowProcessId)
						{
							QEnvironment.fShellProcess = (Environment.GetCommandLineArgs().Length == 1);
						}
					}
					catch (Exception ex)
					{
						DebugUtil.AppendToCriticalExceptionLog(ex, "QEnvironment.IsShellProcess");
					}
				}
				return QEnvironment.fShellProcess;
			}
		}

		public static bool SingleClickMode { get; set; }

		public static bool ShowInfoTip { get; set; }

		public static bool InNightMode { get; set; }

		public static void RefreshShellStateValues()
		{
			try
			{
				bool singleClickMode = false;
				bool showInfoTip = true;
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer", false))
				{
					if (registryKey != null)
					{
						byte[] array = registryKey.GetValue("ShellState") as byte[];
						if (array != null && array.Length > 3)
						{
							singleClickMode = ((array[4] & 32) == 0);
						}
						using (RegistryKey registryKey2 = registryKey.OpenSubKey("Advanced", false))
						{
							if (registryKey2 != null)
							{
								showInfoTip = (RegistryUtil.GetValueSafe<int>(registryKey2, "ShowInfoTip", 1) != 0);
							}
						}
					}
				}
				QEnvironment.SingleClickMode = singleClickMode;
				QEnvironment.ShowInfoTip = showInfoTip;
				QEnvironment.InNightMode = ShellSettings.InNightMode;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "QEnvironment.RefreshShellStateValues");
			}
		}

		public static bool MultiMonitor
		{
			get
			{
				if (QEnvironment.monitorCount == -1)
				{
					QEnvironment.monitorCount = Screen.AllScreens.Length;
				}
				return QEnvironment.monitorCount > 1;
			}
		}

		public static void OnDeviceChanged()
		{
			QEnvironment.monitorCount = -1;
		}

		public static string RestoreWindowExePath
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\QTTabBar\\Tools\\RestoreWindow.exe";
			}
		}

		public static string UpdaterPath
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\QTTabBar\\Tools\\QTTabBarUpdater.exe";
			}
		}

		public static string DirectoryAnalyzerPath
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\QTTabBar\\Tools\\DirectoryAnalyzer.exe";
			}
		}

		public static string AttributeEditorPath
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\QTTabBar\\Tools\\AttributesEditor.exe";
			}
		}

		public static string ExplorerPath
		{
			get
			{
				return Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\explorer.exe";
			}
		}

		public static string[] GetCompressedFolderExts()
		{
			string[] array = new string[]
			{
				".zip",
				".cab",
				".7z",
				".hfs",
				".rar",
				".tbgz2",
				".xar",
				".arj",
				".iso",
				".swm",
				".tgz",
				".z",
				".dmg",
				".lha",
				".tar",
				".tpz",
				".gz",
				".lzh",
				".taz",
				".txz",
				".gzip",
				".lzma",
				".tbz",
				".wim",
				".apk",
				".jar",
				".ipa",
				".ipg",
				".wgt",
				".wmz",
				".xpi"
			};
			List<string> list = new List<string>();
			list.AddRange(new string[]
			{
				".zip",
				".cab",
				".lzh"
			});
			foreach (string text in array)
			{
				try
				{
					IntPtr intPtr;
					PInvoke.AssocQueryKey(ASSOCF.NONE, ASSOCKEY.CLASS, text, null, out intPtr);
					if (intPtr != IntPtr.Zero)
					{
						using (RegistryKey registryKey = RegistryKey.FromHandle(new SafeRegistryHandle(intPtr, true)))
						{
							if (registryKey != null)
							{
								using (RegistryKey registryKey2 = registryKey.OpenSubKey("CLSID"))
								{
									if (registryKey2 != null && string.Equals(registryKey2.GetValue(null) as string, "{E88DCCE0-B7B3-11d1-A9F0-00AA0060FA31}", StringComparison.OrdinalIgnoreCase))
									{
										if (!list.Contains(text))
										{
											list.Add(text);
										}
										goto IL_2C2;
									}
								}
								using (RegistryKey registryKey3 = registryKey.OpenSubKey("shell"))
								{
									if (registryKey3 != null)
									{
										foreach (string str in registryKey3.GetSubKeyNames())
										{
											using (RegistryKey registryKey4 = registryKey3.OpenSubKey(str + "\\Command"))
											{
												if (registryKey4 != null)
												{
													string text2 = registryKey4.GetValue(null) as string;
													string text3 = registryKey4.GetValue("DelegateExecute") as string;
													if (((!string.IsNullOrEmpty(text2) && text2.EndsWith("Explorer.exe /idlist,%I,%L", StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(text3) && string.Equals(text3, "{11dbb47c-a525-400b-9e80-a54615a090c0}", StringComparison.OrdinalIgnoreCase))) && !list.Contains(text))
													{
														list.Add(text);
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					DebugUtil.AppendToCriticalExceptionLog(ex, null);
				}
				IL_2C2:;
			}
			return list.ToArray();
		}

		public static string WallpaperPath
		{
			get
			{
				try
				{
					using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop"))
					{
						if (registryKey != null)
						{
							return registryKey.GetValue("Wallpaper") as string;
						}
					}
				}
				catch
				{
				}
				return null;
			}
		}

		public static string DefaultFontName
		{
			get
			{
				if (QEnvironment.IsJapanese && QEnvironment.IsWindows10AndLater)
				{
					return "Yu Gothic UI";
				}
				return StringResources.Global.DefaultFont[0];
			}
		}

		public static int ProcessorCount
		{
			get
			{
				return QEnvironment.processorCount;
			}
		}

		public static int DefaultLaunchTo
		{
			get
			{
				int valueSafe;
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", false))
				{
					valueSafe = RegistryUtil.GetValueSafe<int>(registryKey, "LaunchTo", 1);
				}
				return valueSafe;
			}
		}

		const int majorVersion = 11;

		const int minorVersion = 0;

		const int betaRevision = 2;

		const int revision = 0;

		static Version osVersion = Environment.OSVersion.Version;

		public const string ProductName = "QTTabBar";

		public const string DistributorPath = "QTTabBar\\Distributor\\distributor.exe";

		public const string EnableShellExecutePath = "QTTabBar\\ShellExt\\ShellExecuteHook\\EnableShellExecuteHook.exe";

		public static int NTFSCompressionColor;

		public static int NTFSEncryptionColor;

		static bool rtl = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;

		static int monitorCount = -1;

		static bool fShellProcess;

		static bool fShellProcessChecked;

		static int processorCount = Environment.ProcessorCount;
	}
}
