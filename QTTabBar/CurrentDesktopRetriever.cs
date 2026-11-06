using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class CurrentDesktopRetriever : Form
	{
		public CurrentDesktopRetriever()
		{
			base.SuspendLayout();
			base.Opacity = 0.0;
			base.ShowInTaskbar = false;
			base.ClientSize = new Size(1, 1);
			base.ControlBox = false;
			base.FormBorderStyle = FormBorderStyle.None;
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "CurrentDesktopRetrieverWindow";
			base.ResumeLayout();
		}

		public new void Show()
		{
			PInvoke.SetWindowPos(base.Handle, W32.HWND_BOTTOM, 0, 0, 0, 0, SWP.NOACTIVATE | SWP.SHOWWINDOW | SWP.NOOWNERZORDER);
		}

		public void Show(Rectangle rct)
		{
			PInvoke.SetWindowPos(base.Handle, W32.HWND_BOTTOM, rct.X, rct.Y, rct.Width, rct.Height, SWP.NOACTIVATE | SWP.SHOWWINDOW | SWP.NOOWNERZORDER);
		}

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}
	}
}
