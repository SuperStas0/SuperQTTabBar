using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("61F5361B-3010-405D-8D5B-C9C34E69FFA4")]
	public sealed class CommandButtonFile : IInitializeWithItem, IExtractIconUnsafe
	{
		static bool readIconPathAndIndex(string path, out string pathIcon, out int index)
		{
			try
			{
				using (ShellItem shellItem = new ShellItem(path, IntPtr.Zero, ResolveOption.Silent, 200))
				{
					if (shellItem.Available)
					{
						using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
						{
							XElement xelement = XElement.Load(fileStream);
							if (xelement != null)
							{
								XElement xelement2 = xelement.Element("CommandButton");
								if (xelement2 != null)
								{
									XElement xelement3 = xelement2.Element("IconResource");
									if (xelement3 != null)
									{
										return Graphic.TryParseIconResourceToPathIndex(xelement3.Value, out pathIcon, out index);
									}
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			pathIcon = null;
			index = -1;
			return false;
		}

		internal static void InitializeUser()
		{
		}

		public int Initialize(object psi, int grfMode)
		{
			using (ShellItem shellItem = new ShellItem(psi as IShellItem, false))
			{
				this.path = shellItem.Path;
			}
			return 0;
		}

		public unsafe int GetIconLocation(int uFlags, char* pszIconFile, int cchMax, out int piIndex, out int pwFlags)
		{
			if (CommandButtonFile.readIconPathAndIndex(this.path, out this.pathIcon, out this.iconIndex))
			{
				UnsafeMethods.CopyStringToBuffer(pszIconFile, cchMax, PathString.ExpandEnvironmentVariables(this.pathIcon));
				piIndex = this.iconIndex;
				pwFlags = 0;
				return 0;
			}
			piIndex = -1;
			pwFlags = 0;
			return 1;
		}

		public unsafe int Extract(string pszFile, int nIconIndex, IntPtr* phiconLarge, IntPtr* phiconSmall, uint nIconSize)
		{
			return 1;
		}

		[ComRegisterFunction]
		static void Register(Type t)
		{
			string value = t.GUID.ToString("B");
			using (RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey(".QTTabBarCommand"))
			{
				registryKey.SetValue(string.Empty, "QTTabBarLib.CommandButtonFile");
				registryKey.SetValue("PerceivedType", "text");
			}
			using (RegistryKey registryKey2 = Registry.ClassesRoot.CreateSubKey("QTTabBarLib.CommandButtonFile"))
			{
				registryKey2.SetValue(string.Empty, QEnvironment.IsJapanese ? "QTTabBar コマンドボタンファイル" : "QTTabBar Command button file");
				registryKey2.SetValue("NoOpen", string.Empty);
				using (RegistryKey registryKey3 = registryKey2.CreateSubKey("shellex"))
				{
					using (RegistryKey registryKey4 = registryKey3.CreateSubKey("IconHandler"))
					{
						registryKey4.SetValue(string.Empty, value);
					}
				}
			}
		}

		[ComUnregisterFunction]
		static void Unregister(Type t)
		{
			string subkey = t.GUID.ToString("B");
			try
			{
				using (RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey("CLSID", true))
				{
					registryKey.DeleteSubKeyTree(subkey, false);
				}
			}
			catch
			{
			}
			try
			{
				Registry.ClassesRoot.DeleteSubKeyTree(".QTTabBarCommand", false);
			}
			catch
			{
			}
			try
			{
				Registry.ClassesRoot.DeleteSubKeyTree("QTTabBarLib.CommandButtonFile", false);
			}
			catch
			{
			}
		}

		internal const string Extension = ".QTTabBarCommand";

		string path;

		string pathIcon;

		int iconIndex;
	}
}
