using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("D2BF470E-ED1C-487F-A301-2BD8835EB6CE")]
	public sealed class QTHorizontalExplorerBar : QTTabBarClass
	{
		internal override bool IsBottomBar
		{
			get
			{
				return true;
			}
		}

		protected override bool IsExplorerBar
		{
			get
			{
				return true;
			}
		}

		[ComRegisterFunction]
		static void Register(Type t)
		{
			string str = t.GUID.ToString("B");
			string value = QEnvironment.IsJapanese ? "QT タブ バー (下)" : "QTTabBar - Bottom";
			using (RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey("CLSID\\" + str))
			{
				registryKey.SetValue(null, value);
				registryKey.SetValue("MenuText", value);
				registryKey.SetValue("HelpText", value);
				registryKey.CreateSubKey("Implemented Categories\\{00021494-0000-0000-C000-000000000046}");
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
		}
	}
}
