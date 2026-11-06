using System;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	public struct MSG
	{
		public Message ToMessage()
		{
			return Message.Create(this.hwnd, this.message, this.wParam, this.lParam);
		}

		public static MSG FromMessage(Message m)
		{
			return new MSG
			{
				hwnd = m.HWnd,
				message = m.Msg,
				wParam = m.WParam,
				lParam = m.LParam
			};
		}

		public IntPtr hwnd;

		public int message;

		public IntPtr wParam;

		public IntPtr lParam;

		public uint time;

		public POINT pt;
	}
}
