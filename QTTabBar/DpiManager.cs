using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class DpiManager
	{
		public static bool PerMonitorDpiIsSupported
		{
			get
			{
				return QEnvironment.LaterThan8_1;
			}
		}

		public static int GetDpiFromPoint(Point pnt)
		{
			int result;
			int num;
			if (DpiManager.PerMonitorDpiIsSupported && MCR.SUCCEEDED(PInvoke.GetDpiForMonitor(PInvoke.MonitorFromPoint(pnt, 2), 0, out result, out num)))
			{
				return result;
			}
			return DpiManager.DefaultDpi;
		}

		public static float GetScalingFromPoint(Point pnt)
		{
			return (float)DpiManager.GetDpiFromPoint(pnt) / 96f;
		}

		public static int GetDpiForWindow(IntPtr hwnd)
		{
			if (DpiManager.PerMonitorDpiIsSupported)
			{
				if (QEnvironment.IsWindows10AndLater)
				{
					try
					{
						return PInvoke.GetDpiForWindow(hwnd);
					}
					catch
					{
					}
				}
				int result;
				int num;
				if (MCR.SUCCEEDED(PInvoke.GetDpiForMonitor(PInvoke.MonitorFromWindow(hwnd, 2), 0, out result, out num)))
				{
					return result;
				}
			}
			return DpiManager.DefaultDpi;
		}

		public static float GetScalingForWindow(IntPtr hwnd)
		{
			return (float)DpiManager.GetDpiForWindow(hwnd) / 96f;
		}

		public static float GetScalingForWindow(IWin32Window wnd)
		{
			return (float)DpiManager.GetDpiForWindow(wnd.Handle) / 96f;
		}

		public static int GetDpiForControl(Control control)
		{
			if (DpiManager.PerMonitorDpiIsSupported && control.IsHandleCreated)
			{
				return DpiManager.GetDpiForWindow(control.Handle);
			}
			return DpiManager.DefaultDpi;
		}

		public static IObjectWithDpi GetDPIAwareParent(Control control)
		{
			for (Control parent = control.Parent; parent != null; parent = parent.Parent)
			{
				IObjectWithDpi objectWithDpi = parent as IObjectWithDpi;
				if (objectWithDpi != null)
				{
					return objectWithDpi;
				}
			}
			return null;
		}

		public static int DefaultDpi
		{
			get
			{
				if (!DpiManager.PerMonitorDpiIsSupported)
				{
					IntPtr dc = PInvoke.GetDC(IntPtr.Zero);
					try
					{
						return PInvoke.GetDeviceCaps(dc, 88);
					}
					finally
					{
						PInvoke.ReleaseDC(IntPtr.Zero, dc);
					}
				}
				int result;
				int num;
				if (MCR.SUCCEEDED(PInvoke.GetDpiForMonitor(PInvoke.MonitorFromPoint(Screen.PrimaryScreen.Bounds.Location, 1), 0, out result, out num)))
				{
					return result;
				}
				return 96;
			}
		}

		public static float SystemScaling
		{
			get
			{
				return (float)DpiManager.DefaultDpi / 96f;
			}
		}

		public static int MaxDpi
		{
			get
			{
				if (!DpiManager.PerMonitorDpiIsSupported)
				{
					return DpiManager.DefaultDpi;
				}
				int num = 96;
				Screen[] allScreens = Screen.AllScreens;
				for (int i = 0; i < allScreens.Length; i++)
				{
					int num2;
					int num3;
					if (MCR.SUCCEEDED(PInvoke.GetDpiForMonitor(PInvoke.MonitorFromPoint(allScreens[i].Bounds.Location, 1), 0, out num2, out num3)) && num < num2)
					{
						num = num2;
					}
				}
				return num;
			}
		}

		public static float MaxScaling
		{
			get
			{
				return (float)DpiManager.MaxDpi / 96f;
			}
		}
	}
}
