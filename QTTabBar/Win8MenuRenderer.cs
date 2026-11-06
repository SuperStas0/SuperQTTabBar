using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class Win8MenuRenderer : Win7MenuRenderer
	{
		protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
		{
			using (SolidBrush solidBrush = new SolidBrush(this.BackColor))
			{
				e.Graphics.FillRectangle(solidBrush, e.AffectedBounds);
			}
			using (Pen pen = new Pen(Win8MenuRenderer.clrBorder))
			{
				e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1));
			}
		}

		protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
		{
			QMenuItem qmenuItem = e.Item as QMenuItem;
			ToolStripRendererHelper.RenderItemSpecialColors(qmenuItem, e, this.scaling);
			ToolStripMenuItem toolStripMenuItem = e.Item as ToolStripMenuItem;
			int num = Graphic.ScaleBy(this.scaling, 4);
			bool flag = e.ToolStrip.RightToLeft == RightToLeft.Yes;
			int num2 = Graphic.SelectValueByScaling<int>(this.scaling, 0, 0, flag ? -1 : 0);
			Rectangle rctDestination = new Rectangle(num + num2, 1, e.Item.Size.Width - num * 2 - num2 * 2, e.Item.Size.Height - 1);
			if (toolStripMenuItem != null && toolStripMenuItem.Checked && e.ToolStrip is FolderDropDownMenu)
			{
				Graphic.DrawImageWithSizingMargin(ToolStripRendererHelper.ImageCache[BmpCacheKey.MenuSelectionWin8Hot], e.Graphics, new Padding(1), rctDestination);
			}
			else if (e.Item.Selected)
			{
				Graphic.DrawImageWithSizingMargin(e.Item.Enabled ? ToolStripRendererHelper.ImageCache[BmpCacheKey.MenuSelectionWin8] : ToolStripRendererHelper.ImageCache[BmpCacheKey.MenuSelectionWin8Disabled], e.Graphics, new Padding(1), rctDestination);
			}
			if (qmenuItem != null && qmenuItem.IsDeadLink)
			{
				this.OnRenderArrow(new ToolStripArrowRenderEventArgs(e.Graphics, e.Item, new Rectangle(flag ? 11 : (e.Item.Width - 15), e.Item.Height / 2 - 3, 4, 4), Color.Red, flag ? ArrowDirection.Left : ArrowDirection.Right));
			}
		}

		protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
		{
			if (e.ToolStrip is ToolStripDropDownMenu)
			{
				ToolStripMenuItem toolStripMenuItem = e.Item as ToolStripMenuItem;
				if (toolStripMenuItem != null && e.ToolStrip is FolderDropDownMenu)
				{
					return;
				}
				bool flag = e.ToolStrip.RightToLeft == RightToLeft.Yes;
				bool flag2 = true;
				bool flag3 = true;
				if (toolStripMenuItem != null)
				{
					flag2 = toolStripMenuItem.Enabled;
					flag3 = (toolStripMenuItem.CheckState == CheckState.Checked);
				}
				int num = Math.Min(Graphic.ScaleBy(this.scaling, 22), e.Item.Size.Height - 1);
				int x = flag ? (e.ImageRectangle.X - Graphic.ScaleBy(this.scaling, 2) - (num - Graphic.ScaleBy(this.scaling, 16)) / 2) : Graphic.ScaleBy(this.scaling, 4);
				Rectangle rectangle = new Rectangle(x, 1, num, num);
				Bitmap bmp = ToolStripRendererHelper.ImageStripCache[Graphic.SelectValueByScaling<ImageStripKey>(this.scaling, ImageStripKey.MenuCheck8Small, ImageStripKey.MenuCheck8Medium, ImageStripKey.MenuCheck8Large)][flag3 ? (flag2 ? 0 : 1) : (flag2 ? 2 : 3)];
				Graphic.DrawImageWithSizingMargin(ToolStripRendererHelper.ImageCache[BmpCacheKey.MenuCheckBackground8], e.Graphics, new Padding(3), rectangle);
				Graphic.DrawImage(bmp, e.Graphics, rectangle);
			}
		}

		protected override bool UseLightLight
		{
			get
			{
				return false;
			}
		}

		protected override Color LightColor
		{
			get
			{
				return Color.FromArgb(215, 215, 215);
			}
		}

		protected override Color LightLightColor
		{
			get
			{
				return this.BackColor;
			}
		}

		static Color clrBorder = Color.FromArgb(151, 151, 151);
	}
}
