using System;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class MenuStripEx : MenuStrip
	{
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 33)
			{
				this.fMouseActivated = false;
				if (513 == MCR.GET_Y_LPARAM(m.LParam))
				{
					base.WndProc(ref m);
					if (2 == (int)m.Result)
					{
						this.fMouseActivated = true;
					}
					return;
				}
			}
			else if (m.Msg == 514)
			{
				if (this.fMouseActivated && base.GetItemAt(MCR.GET_POINT_LPARAM(m.LParam)) != null)
				{
					Message message = m;
					message.Msg = 513;
					this.WndProc(ref message);
				}
				this.fMouseActivated = false;
			}
			base.WndProc(ref m);
		}

		bool fMouseActivated;
	}
}
