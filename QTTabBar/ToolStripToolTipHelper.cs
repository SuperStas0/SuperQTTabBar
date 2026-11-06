using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ToolStripToolTipHelper : IDisposable
	{
		public ToolStripToolTipHelper(ToolStrip toolStrip)
		{
			this.toolStrip = toolStrip;
		}

		public void OnMouseMove(Point pnt)
		{
			if (this.toolStrip != null)
			{
				ToolStripItem itemAt = this.toolStrip.GetItemAt(pnt);
				if (itemAt != null && !string.IsNullOrEmpty(itemAt.ToolTipText))
				{
					if (itemAt != this.previousMouseHoverItem)
					{
						if (this.iconToolTip == null)
						{
							this.iconToolTip = new IconToolTip(true);
							this.iconToolTip.ShowAlways = true;
						}
						else
						{
							this.iconToolTip.Active = false;
						}
						this.previousMouseHoverItem = itemAt;
						this.iconToolTip.SetToolTip(this.toolStrip, itemAt.ToolTipText);
						this.iconToolTip.Active = true;
						return;
					}
				}
				else
				{
					this.previousMouseHoverItem = null;
					if (this.iconToolTip != null)
					{
						this.iconToolTip.Active = false;
					}
				}
			}
		}

		public void OnMouseLeave()
		{
			this.previousMouseHoverItem = null;
			if (this.iconToolTip != null)
			{
				this.iconToolTip.Active = false;
			}
		}

		public void OnShowNotified(NMHDR nmhdr)
		{
			Rectangle windowRect = PInvoke.GetWindowRect(nmhdr.hwndFrom);
			Cursor cursor = Cursor.Current;
			if (cursor != null)
			{
				Point location = Cursor.Position;
				location.Y += this.toolStrip.Cursor.Size.Height - cursor.HotSpot.Y;
				location.X -= windowRect.Width;
				location = WindowsFormsUtils.ConstrainToScreenBounds(new Rectangle(location, new Size(1, 1))).Location;
				windowRect.Location = location;
			}
			PInvoke.SetWindowPos(nmhdr.hwndFrom, W32.HWND_TOPMOST, windowRect.X, windowRect.Y, 0, 0, SWP.NOSIZE | SWP.NOACTIVATE | SWP.NOOWNERZORDER);
		}

		public void Dispose()
		{
			if (this.iconToolTip != null)
			{
				this.iconToolTip.Dispose();
				this.iconToolTip = null;
			}
			this.toolStrip = null;
			this.previousMouseHoverItem = null;
		}

		IconToolTip iconToolTip;

		ToolStrip toolStrip;

		ToolStripItem previousMouseHoverItem;
	}
}
