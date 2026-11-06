using System;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ContextMenuMessageHandler
	{
		public ContextMenuMessageHandler(Control ctrl)
		{
			this.Control = ctrl;
		}

		public IntPtr Hwnd
		{
			get
			{
				return this.Control.Handle;
			}
		}

		public bool Handle(ref Message m)
		{
			if (this.ContextMenu2 != null)
			{
				this.ContextMenu2.HandleMenuMsg(m.Msg, m.WParam, m.LParam);
				int msg = m.Msg;
				if (msg - 43 > 1)
				{
					if (msg == 279)
					{
						m.Result = IntPtr.Zero;
					}
				}
				else
				{
					m.Result = (IntPtr)1;
				}
				return true;
			}
			return false;
		}

		public IContextMenu2 ContextMenu2;

		Control Control;
	}
}
