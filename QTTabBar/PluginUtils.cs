using System;
using QTPlugin;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class PluginUtils
	{
		public static IntPtr AddressToPIDL(Address address)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (!ShellMethods.IsIDLNullOrEmpty(address.ITEMIDLIST))
			{
				intPtr = ShellMethods.CreateIDL(address.ITEMIDLIST);
			}
			if (intPtr == IntPtr.Zero && !string.IsNullOrEmpty(address.Path))
			{
				PInvoke.SHParseDisplayName(address.Path, out intPtr);
			}
			return intPtr;
		}

		public static byte[] AddressToIDL(Address address)
		{
			if (!ShellMethods.IsIDLNullOrEmpty(address.ITEMIDLIST))
			{
				return address.ITEMIDLIST;
			}
			IntPtr intPtr;
			if (!string.IsNullOrEmpty(address.Path) && PInvoke.SHParseDisplayName(address.Path, out intPtr) == 0 && intPtr != IntPtr.Zero)
			{
				byte[] idldata = ShellMethods.GetIDLData(intPtr);
				PInvoke.CoTaskMemFree(intPtr);
				return idldata;
			}
			return null;
		}

		public static string AddressToPath(Address address)
		{
			if (string.IsNullOrEmpty(address.Path))
			{
				using (ShellItem shellItem = new ShellItem(PluginUtils.AddressToPIDL(address), true))
				{
					if (shellItem.Available)
					{
						return shellItem.Path;
					}
				}
				return string.Empty;
			}
			return address.Path;
		}

		public static ShellItem AddressToIDLW(Address address)
		{
			ShellItem shellItem = new ShellItem(address.ITEMIDLIST, false);
			if (!shellItem.Available)
			{
				shellItem = new ShellItem(address.Path);
			}
			return shellItem;
		}
	}
}
