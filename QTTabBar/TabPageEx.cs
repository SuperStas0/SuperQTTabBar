using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class TabPageEx : TabPage
	{
		public event DefWndProc Command;

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 273 && this.Command != null)
			{
				this.Command(ref m);
			}
			base.WndProc(ref m);
		}
	}
}
