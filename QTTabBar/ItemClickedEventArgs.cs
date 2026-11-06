using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class ItemClickedEventArgs : ToolStripItemClickedEventArgs
	{
		public ItemClickedEventArgs(ToolStripItem clickedItem, bool fMultiple, MouseButtons buttons, TargetView targetView = TargetView.Default) : base(clickedItem)
		{
			this.MultipleItemClicked = fMultiple;
			this.Button = buttons;
			this.TargetView = targetView;
		}

		public bool MultipleItemClicked { get; set; }

		public MouseButtons Button { get; set; }

		public TargetView TargetView { get; set; }
	}
}
