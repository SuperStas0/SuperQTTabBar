using System;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class ShellSettings
	{
		public static void SetFolderOptions(FolderOptionValues value, FolderOptionValues mask)
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", true))
			{
				if (registryKey != null)
				{
					if (mask.HasFlag(FolderOptionValues.ShowHidden))
					{
						registryKey.SetValue("Hidden", value.HasFlag(FolderOptionValues.ShowHidden) ? 1 : 2);
					}
					if (mask.HasFlag(FolderOptionValues.ShowSuperHidden))
					{
						registryKey.SetValue("ShowSuperHidden", value.HasFlag(FolderOptionValues.ShowSuperHidden) ? 1 : 0);
					}
				}
			}
			foreach (IntPtr hWnd in WindowUtil.EnumExplorerWindows())
			{
				PInvoke.PostMessage(hWnd, 273, 41504, 0);
				IntPtr hWnd2;
				if (IntPtr.Zero != PInvoke.SendMessageTimeout(hWnd, RegisteredMessage.GetExplorerManagerWindow, IntPtr.Zero, IntPtr.Zero, out hWnd2))
				{
					PInvoke.PostMessage(hWnd2, 47616, MCR.MAKELPARAM(6, 0), IntPtr.Zero);
				}
			}
			PInvoke.PostMessage(WindowUtil.GetDesktopShellView(), 273, 28931, 0);
		}

		public static bool GetFolderOptions(FolderOptionValues mask)
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced", false))
			{
				if (registryKey != null)
				{
					if (mask.HasFlag(FolderOptionValues.ShowSuperHidden))
					{
						return RegistryUtil.GetValueSafe<int>(registryKey, "ShowSuperHidden", 0) != 0 && 2 != RegistryUtil.GetValueSafe<int>(registryKey, "Hidden", 2);
					}
					if (mask.HasFlag(FolderOptionValues.ShowHidden))
					{
						return 2 != RegistryUtil.GetValueSafe<int>(registryKey, "Hidden", 2);
					}
				}
			}
			return false;
		}

		public static bool InNightMode
		{
			get
			{
				if (QEnvironment.OSVersion.Major > 9)
				{
					using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Themes\\Personalize"))
					{
						if (registryKey != null)
						{
							return RegistryUtil.GetValueSafe<int>(registryKey, "AppsUseLightTheme", 1) == 0;
						}
					}
					return false;
				}
				return false;
			}
		}

		public unsafe static int MenuShowDelay
		{
			get
			{
				int* ptr = stackalloc int[(UIntPtr)4];
				if (PInvoke.SystemParametersInfo(SPI.GETMENUSHOWDELAY, 0, (void*)ptr, 0) != 0)
				{
					return *ptr;
				}
				return 400;
			}
			set
			{
				PInvoke.SystemParametersInfo(SPI.SETMENUSHOWDELAY, value, null, 0);
				ReflectionUtil.RefreshMenuShowTimer();
				using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Control Panel\\Desktop"))
				{
					if (registryKey != null)
					{
						registryKey.SetValue("MenuShowDelay", value.ToString());
					}
				}
			}
		}
	}
}
