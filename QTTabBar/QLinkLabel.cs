using System;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class QLinkLabel : LinkLabel
	{
		protected override void WndProc(ref Message msg)
		{
			if (msg.Msg == 32)
			{
				this.WmSetCursor(ref msg);
				return;
			}
			base.WndProc(ref msg);
		}

		void WmSetCursor(ref Message msg)
		{
			if (msg.WParam == base.Handle && MCR.LOWORD(msg.LParam) == 1)
			{
				PInvoke.SetCursor(PInvoke.LoadCursor(IntPtr.Zero, (IntPtr)32649));
				msg.Result = IntPtr.Zero;
				return;
			}
			this.DefWndProc(ref msg);
		}
	}
}
