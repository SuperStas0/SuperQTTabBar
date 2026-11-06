using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class WheelableTabControl : TabControl
	{
		public unsafe int HitTest(Point pnt)
		{
			WheelableTabControl.TCHITTESTINFO* ptr = stackalloc WheelableTabControl.TCHITTESTINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(WheelableTabControl.TCHITTESTINFO))];
			ptr->pt = pnt;
			return (int)PInvoke.SendMessage(base.Handle, 4877, null, (void*)ptr);
		}

		protected override void OnMouseWheel(MouseEventArgs e)
		{
			if (this.HitTest(e.Location) != -1 && base.TabCount > 1)
			{
				if (e.Delta > 0)
				{
					base.SelectedIndex = ((base.SelectedIndex == 0) ? (base.TabCount - 1) : (base.SelectedIndex - 1));
				}
				else
				{
					base.SelectedIndex = ((base.SelectedIndex == base.TabCount - 1) ? 0 : (base.SelectedIndex + 1));
				}
			}
			base.OnMouseWheel(e);
		}

		struct TCHITTESTINFO
		{
			public Point pt;

			public int flags;
		}
	}
}
