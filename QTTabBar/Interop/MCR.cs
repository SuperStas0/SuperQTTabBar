using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	static class MCR
	{
		public static bool SUCCEEDED(int hresult)
		{
			return hresult >= 0;
		}

		public static bool FAILED(int hresult)
		{
			return hresult < 0;
		}

		public static short HRESULT_CODE(int hr)
		{
			return (short)(hr & 65535);
		}

		public static IntPtr MAKELPARAM(int l, int h)
		{
			return (IntPtr)((l & 65535) | (h & 65535) << 16);
		}

		public static IntPtr MAKEWPARAM(int l, int h)
		{
			return MCR.MAKELPARAM(l, h);
		}

		public static IntPtr MAKELPARAM(Point pnt)
		{
			return MCR.MAKELPARAM(pnt.X, pnt.Y);
		}

		public static int GET_X_LPARAM(IntPtr lParam)
		{
			return (int)((short)((int)((long)lParam) & 65535));
		}

		public static int GET_Y_LPARAM(IntPtr lParam)
		{
			return (int)((short)((int)((long)lParam) >> 16 & 65535));
		}

		public static int MAKELONG(int loword, int hiword)
		{
			return (int)((ushort)((long)loword & 65535L)) | (int)((ushort)((long)hiword & 65535L)) << 16;
		}

		public static int HIWORD(IntPtr p)
		{
			return (int)((short)((int)((long)p) >> 16 & 65535));
		}

		public static int LOWORD(IntPtr p)
		{
			return (int)((short)((int)((long)p) & 65535));
		}

		public static int HIWORD(int i)
		{
			return (int)((short)(i >> 16 & 65535));
		}

		public static int LOWORD(int i)
		{
			return (int)((short)(i & 65535));
		}

		public static Point GET_POINT_LPARAM(IntPtr lParam)
		{
			return new Point(MCR.GET_X_LPARAM(lParam), MCR.GET_Y_LPARAM(lParam));
		}

		public static Color MakeColor(int colorref)
		{
			return Color.FromArgb(colorref & 255, colorref >> 8 & 255, colorref >> 16 & 255);
		}

		public static int MakeCOLORREF(Color clr)
		{
			return (int)clr.R | (int)clr.G << 8 | (int)clr.B << 16;
		}

		public static int GET_APPCOMMAND_LPARAM(IntPtr lParam)
		{
			return (int)((long)lParam) >> 16 & 65535 & -61441;
		}

		public static int CTL_CODE(int DeviceType, int Function, int Method, int Access)
		{
			return DeviceType << 16 | Access << 14 | Function << 2 | Method;
		}

		public static bool IsReparseTagMicrosoft(int tag)
		{
			return ((long)tag & (long)((ulong)int.MinValue)) != 0L;
		}

		public static IntPtr MAKEINTRESOURCE(int wInteger)
		{
			return (IntPtr)((int)((ushort)wInteger));
		}

		public static bool IS_INTRESOURCE(IntPtr p)
		{
			if (IntPtr.Size == 4)
			{
				return (uint)((int)p) >> 16 == 0U;
			}
			return (ulong)((long)p) >> 16 == 0UL;
		}

		public static bool KEYMESSAGEFLAGS_REPEAT(IntPtr lParam)
		{
			return ((long)lParam & 1073741824L) == 1073741824L;
		}

		public static Keys KEYSFROMWPARAM(IntPtr wParam)
		{
			return (Keys)((long)wParam);
		}

		public static int RGB(byte r, byte g, byte b)
		{
			return (int)r | (int)g << 8 | (int)b << 16;
		}

		public static int MAKE_HRESULT(int sev, int fac, int code)
		{
			return sev << 31 | fac << 16 | code;
		}

		public static uint MAKELCID(uint lgid, uint srtid)
		{
			return (uint)((int)((ushort)srtid) << 16 | (int)((ushort)lgid));
		}

		public static uint MAKELANGID(uint p, uint s)
		{
			return (uint)((int)((ushort)s) << 10 | (int)((ushort)p));
		}
	}
}
