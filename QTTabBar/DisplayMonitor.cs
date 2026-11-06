using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class DisplayMonitor
	{
		public DisplayMonitor(string name, string id)
		{
			this.Name = name;
			this.DeviceID = id;
		}

		public string Name { get; set; }

		public string DeviceID { get; set; }

		public static bool GetRectangleFromDeviceID(string id, out Rectangle rct, out bool fPrimary)
		{
			foreach (Screen screen in Screen.AllScreens)
			{
				DISPLAY_DEVICE display_DEVICE = default(DISPLAY_DEVICE);
				display_DEVICE.cb = Marshal.SizeOf<DISPLAY_DEVICE>(display_DEVICE);
				if (PInvoke.EnumDisplayDevices(screen.DeviceName, 0, ref display_DEVICE, 0) && display_DEVICE.StateFlags.HasFlag(DisplayDeviceStates.DISPLAY_DEVICE_ATTACHED_TO_DESKTOP) && id == display_DEVICE.DeviceID)
				{
					rct = screen.Bounds;
					fPrimary = screen.Primary;
					return true;
				}
			}
			rct = Rectangle.Empty;
			fPrimary = false;
			return false;
		}
	}
}
