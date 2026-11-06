using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class CommandBarRenderer : ToolStripSystemRenderer
	{
		protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
		{
		}

		protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
		{
			ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB = e.Item as ToolStripSplitDropDownButtonSB;
			if (toolStripSplitDropDownButtonSB != null && (!toolStripSplitDropDownButtonSB.ButtonEnabled || (toolStripSplitDropDownButtonSB.UseAltImage && toolStripSplitDropDownButtonSB.Checked)))
			{
				ToolStripRendererHelper.DrawDisabledImage(e);
				return;
			}
			base.OnRenderItemImage(e);
		}
	}
}
