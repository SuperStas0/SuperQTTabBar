using System;

namespace QTTabBarLib.Interop
{
	static class ComObjectProviders
	{
		public static ComObject<IVirtualDesktopManager> CreateVirtualDesktopManager()
		{
			object obj;
			if (MCR.SUCCEEDED(PInvoke.CoCreateInstance(COMGUIDS.CLSID_VirtualDesktopManager, IntPtr.Zero, CLSCTX.INPROC_SERVER, COMGUIDS.IID_IVirtualDesktopManager, out obj)))
			{
				IVirtualDesktopManager virtualDesktopManager = obj as IVirtualDesktopManager;
				if (virtualDesktopManager != null)
				{
					return new ComObject<IVirtualDesktopManager>(virtualDesktopManager);
				}
				QMarshal.ReleaseComObject(obj);
			}
			return null;
		}
	}
}
