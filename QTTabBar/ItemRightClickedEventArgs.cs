using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class ItemRightClickedEventArgs : EventArgs
	{
		public ItemRightClickedEventArgs(ToolStripItem clickedItem, bool fKey, Point pnt, Control control = null)
		{
			this.clickedItem = clickedItem;
			this.isKey = fKey;
			this.pnt = pnt;
			this.Control = control;
		}

		public ToolStripItem ClickedItem
		{
			get
			{
				return this.clickedItem;
			}
		}

		public bool IsKey
		{
			get
			{
				return this.isKey;
			}
		}

		public Point Point
		{
			get
			{
				return this.pnt;
			}
		}

		public Control Control { get; set; }

		public bool MultipleItemClicked
		{
			get
			{
				return this.fMultiple;
			}
			set
			{
				this.fMultiple = value;
			}
		}

		public RightClickedPostProcess PostProcess { get; set; }

		public ContextMenuMessageHandler MessageHandlerObject { get; set; }

		public IntPtr ShieldWindow { get; set; }

		bool isKey;

		bool fMultiple;

		Point pnt;

		ToolStripItem clickedItem;
	}
}
