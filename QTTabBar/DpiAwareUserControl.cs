using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	class DpiAwareUserControl : UserControl, IDpiAwareObject, IObjectWithDpi
	{
		public int Dpi { get; set; } = 96;

		public float Scaling
		{
			get
			{
				return (float)this.Dpi / 96f;
			}
		}

		public void NotifyDpiChanged(int oldDpi, int newDpi)
		{
			this.fNotified = true;
			this.Dpi = newDpi;
			this.OnDpiChanged(oldDpi, newDpi);
		}

		protected virtual void OnDpiChanged(int oldDpi, int newDpi)
		{
		}

		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (!this.fNotified && base.Visible)
			{
				this.Dpi = DpiManager.GetDpiForWindow(base.Handle);
			}
		}

		bool fNotified;
	}
}
