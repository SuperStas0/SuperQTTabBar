using System;
using System.IO;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class ShellCleaner
	{
		public static void ClearFolderStates()
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\Shell", true))
			{
				if (registryKey != null)
				{
					registryKey.DeleteSubKeyTree("Bags", false);
					registryKey.DeleteSubKeyTree("BagMRU", false);
				}
			}
			using (RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\ShellNoRoam", true))
			{
				if (registryKey2 != null)
				{
					registryKey2.DeleteSubKeyTree("Bags", false);
					registryKey2.DeleteSubKeyTree("BagMRU", false);
				}
			}
			using (RegistryKey registryKey3 = Registry.CurrentUser.OpenSubKey("Software\\Classes\\Local Settings\\Software\\Microsoft\\Windows\\Shell", true))
			{
				if (registryKey3 != null)
				{
					registryKey3.DeleteSubKeyTree("Bags", false);
					registryKey3.DeleteSubKeyTree("BagMRU", false);
				}
			}
			if (IntPtr.Size == 8)
			{
				using (RegistryKey registryKey4 = Registry.CurrentUser.OpenSubKey("Software\\Classes\\Wow6432Node\\Local Settings\\Software\\Microsoft\\Windows\\Shell", true))
				{
					if (registryKey4 != null)
					{
						registryKey4.DeleteSubKeyTree("Bags", false);
						registryKey4.DeleteSubKeyTree("BagMRU", false);
					}
				}
			}
		}

		public static void ClearIconCache()
		{
			try
			{
				File.Delete(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\AppData\\Local\\IconCache.db");
			}
			catch
			{
			}
			PInvoke.ChangeDisplaySettings(IntPtr.Zero, 1073741824);
		}

		public static void DeleteMRU(ShellMRU shellMRU)
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer", true))
			{
				if (registryKey != null)
				{
					bool flag = false;
					switch (shellMRU)
					{
					case ShellMRU.Run:
						registryKey.DeleteSubKeyTree("RunMRU", false);
						goto IL_132;
					case ShellMRU.TypedPath:
						registryKey.DeleteSubKeyTree("TypedPaths", false);
						flag = true;
						goto IL_132;
					case ShellMRU.SearchBar:
						using (RegistryKey registryKey2 = registryKey.OpenSubKey("WordWheelQuery", true))
						{
							if (registryKey2 != null)
							{
								registryKey2.DeleteValue("MRUListEx", false);
							}
							goto IL_132;
						}
						break;
					case ShellMRU.StartMenuRecentItems:
						break;
					case ShellMRU.StartMenuRecentPrograms:
						goto IL_E2;
					default:
						goto IL_132;
					}
					registryKey.DeleteSubKeyTree("RecentDocs", false);
					try
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(Environment.GetFolderPath(Environment.SpecialFolder.Recent));
						if (directoryInfo.Exists)
						{
							foreach (FileSystemInfo fileSystemInfo in directoryInfo.EnumerateFileSystemInfos())
							{
								fileSystemInfo.Delete();
							}
						}
						flag = true;
						goto IL_132;
					}
					catch
					{
						goto IL_132;
					}
					IL_E2:
					using (RegistryKey registryKey3 = registryKey.OpenSubKey("UserAssist\\{CEBFF5CD-ACE2-4F4F-9178-9926F41749EA}\\Count", true))
					{
						if (registryKey3 != null)
						{
							registryKey3.DeleteAllValues();
						}
					}
					using (RegistryKey registryKey4 = registryKey.OpenSubKey("UserAssist\\{F4E57C4B-2036-45F0-A9AB-443BCFE33D9F}\\Count", true))
					{
						if (registryKey4 != null)
						{
							registryKey4.DeleteAllValues();
						}
					}
					flag = true;
					IL_132:
					if (flag)
					{
						PInvoke.SendMessageTimeout(W32.HWND_BROADCAST, 26, IntPtr.Zero, IntPtr.Zero);
					}
				}
			}
		}
	}
}
