using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class QMenuMouseEventArgs : MouseEventArgs
	{
		public QMenuMouseEventArgs(MouseEventArgs mea, DropDownMenuBase dropDown) : base(mea.Button, mea.Clicks, mea.X, mea.Y, mea.Delta)
		{
			this.dropDown = dropDown;
		}

		public QMenuItem Item
		{
			get
			{
				if (this.dropDown != null)
				{
					return this.dropDown.GetItemAt(base.X, base.Y) as QMenuItem;
				}
				return null;
			}
		}

		DropDownMenuBase dropDown;
	}
}
