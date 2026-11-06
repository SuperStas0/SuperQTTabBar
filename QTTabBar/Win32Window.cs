using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class Win32Window : IWin32Window
	{
		public Win32Window(IntPtr hwnd)
		{
			this.Handle = hwnd;
		}

		public IntPtr Handle { get; set; }

		public int Style
		{
			get
			{
				return (int)((long)PInvoke.GetWindowLongPtr(this.Handle, GWL.STYLE));
			}
			set
			{
				PInvoke.SetWindowLongPtr(this.Handle, GWL.STYLE, (IntPtr)value);
			}
		}

		public int ExStyle
		{
			get
			{
				return (int)((long)PInvoke.GetWindowLongPtr(this.Handle, GWL.EXSTYLE));
			}
			set
			{
				PInvoke.SetWindowLongPtr(this.Handle, GWL.EXSTYLE, (IntPtr)value);
			}
		}

		public Rectangle Bounds
		{
			get
			{
				return PInvoke.GetWindowRect(this.Handle);
			}
		}
	}
}
