using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("D2BF470E-ED1C-487F-A777-2BD8835EB6CE")]
	public sealed class QCommandBar2nd : QCommandBar
	{
		internal override CommandBarType BarType
		{
			get
			{
				return CommandBarType.Horizontal2nd;
			}
		}

		protected override T GetObjectForCommandBar<T>(T first, T second, T vertical)
		{
			return second;
		}

		[ComRegisterFunction]
		static void Register(Type t)
		{
			string text = t.GUID.ToString("B");
			string value = QEnvironment.IsJapanese ? "QT コマンド バー 2" : "QT Command Bar 2";
			using (RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey("CLSID\\" + text))
			{
				registryKey.SetValue(null, value);
				registryKey.SetValue("MenuText", value);
				registryKey.SetValue("HelpText", value);
			}
			using (RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Internet Explorer\\Toolbar"))
			{
				registryKey2.SetValue(text, "QCommandBar2nd");
			}
		}

		[ComUnregisterFunction]
		static void Unregister(Type t)
		{
			string text = t.GUID.ToString("B");
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Internet Explorer\\Toolbar"))
				{
					registryKey.DeleteValue(text, false);
				}
			}
			catch
			{
			}
			try
			{
				using (RegistryKey registryKey2 = Registry.ClassesRoot.CreateSubKey("CLSID"))
				{
					registryKey2.DeleteSubKeyTree(text, false);
				}
			}
			catch
			{
			}
		}
	}
}
