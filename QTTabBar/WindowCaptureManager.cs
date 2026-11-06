using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class WindowCaptureManager
	{
		public static void Initialize(bool fRefresh = false)
		{
			object obj = WindowCaptureManager.syncObject;
			lock (obj)
			{
				if (!WindowCaptureManager.fInitialized || fRefresh)
				{
					WindowCaptureManager.fInitialized = true;
					if (WindowCaptureManager.excludedPidls != null)
					{
						WindowCaptureManager.excludedPidls.FreePidls();
						WindowCaptureManager.excludedPidls = null;
					}
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("NoCapturing", false, false))
					{
						if (registryKey != null)
						{
							List<IntPtr> list = new List<IntPtr>();
							foreach (string name in registryKey.GetValueNames())
							{
								byte[] idl = registryKey.GetValue(name) as byte[];
								if (!ShellMethods.IsIDLNullOrEmpty(idl))
								{
									IntPtr intPtr = ShellMethods.CreateIDL(idl);
									if (intPtr != IntPtr.Zero)
									{
										list.Add(intPtr);
									}
								}
							}
							WindowCaptureManager.excludedPidls = list.ToArray();
						}
					}
				}
			}
		}

		public static void Save(IList<byte[]> idls)
		{
			object obj = WindowCaptureManager.syncObject;
			lock (obj)
			{
				using (RegistryKey registryKey = RegistryUtil.CreateUserRoot("NoCapturing"))
				{
					registryKey.DeleteAllValues();
					for (int i = 0; i < idls.Count; i++)
					{
						registryKey.SetValue(i.ToString(), idls[i]);
					}
				}
				WindowCaptureManager.excludedPidls = (from idl in idls
				where !ShellMethods.IsIDLNullOrEmpty(idl)
				select ShellMethods.CreateIDL(idl)).ToArray<IntPtr>();
			}
		}

		public static bool IsExcluded(ShellItem si)
		{
			if (si.Available)
			{
				try
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
					{
						if (registryKey != null && RegistryUtil.GetValueSafe<int>(registryKey, "NoCaptureCheck", 0) != 0)
						{
							return false;
						}
					}
				}
				catch
				{
				}
				if (QEnvironment.IsWindows10AndLater && si.HasPath && PathString.IsUnderControlPanel(si.Path))
				{
					return true;
				}
				object obj = WindowCaptureManager.syncObject;
				lock (obj)
				{
					try
					{
						if (!WindowCaptureManager.fInitialized)
						{
							WindowCaptureManager.Initialize(false);
						}
						IShellFolder shellFolder = null;
						try
						{
							PInvoke.SHGetDesktopFolder(out shellFolder);
							if (shellFolder != null && WindowCaptureManager.excludedPidls != null)
							{
								IntPtr[] array = WindowCaptureManager.excludedPidls;
								for (int i = 0; i < array.Length; i++)
								{
									if (ShellMethods.CompareIDs(array[i], si, shellFolder))
									{
										return true;
									}
								}
							}
						}
						finally
						{
							if (shellFolder != null)
							{
								Marshal.ReleaseComObject(shellFolder);
							}
						}
					}
					catch (Exception)
					{
					}
				}
				return false;
			}
			return false;
		}

		public static IEnumerable<IntPtr> Items
		{
			get
			{
				IEnumerable<IntPtr> enumerable = WindowCaptureManager.excludedPidls;
				return enumerable ?? Enumerable.Empty<IntPtr>();
			}
		}

		static bool fInitialized;

		static IntPtr[] excludedPidls;

		static object syncObject = new object();
	}
}
