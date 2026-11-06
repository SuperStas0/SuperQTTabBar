using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	class Win10MenuRenderer : Win7MenuRenderer
	{
		protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
		{
			using (SolidBrush solidBrush = new SolidBrush(this.BackColor))
			{
				e.Graphics.FillRectangle(solidBrush, e.AffectedBounds);
			}
			using (Pen pen = new Pen(ShellColors.Border))
			{
				e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1));
			}
		}

		protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
		{
			if (!QEnvironment.InNightMode)
			{
				base.OnRenderToolStripBorder(e);
			}
		}

		protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
		{
			ToolStripMenuItem toolStripMenuItem = e.Item as ToolStripMenuItem;
			if (e.Item.Selected || (toolStripMenuItem != null && toolStripMenuItem.Checked && e.ToolStrip is FolderDropDownMenu))
			{
				int num = 2;
				int num2 = (e.ToolStrip.RightToLeft == RightToLeft.Yes) ? 1 : 0;
				num += this.SelectionBackgroundOSFactor;
				Graphic.FillRectangleRTL(e.Graphics, ShellColors.MenuSelection, new Rectangle(num + num2, 0, e.Item.Width - num * 2 - num2, e.Item.Height), QEnvironment.RightToLeft);
			}
			ToolStripRendererHelper.RenderItemSpecialColors(e.Item as QMenuItem, e, this.scaling);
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
				Rectangle rctTarget = new Rectangle(flag ? (e.Item.Width - Graphic.ScaleBy(this.scaling, 25) + 1) : Graphic.ScaleBy(this.scaling, 5), 1, Graphic.ScaleBy(this.scaling, 22), Math.Min(Graphic.ScaleBy(this.scaling, 22), e.Item.Size.Height - 1));
				Graphic.DrawImage(ToolStripRendererHelper.ImageStripCache[QEnvironment.InNightMode ? Graphic.SelectValueByScaling<ImageStripKey>(this.scaling, ImageStripKey.MenuCheck10SmallDark, ImageStripKey.MenuCheck10MediumDark, ImageStripKey.MenuCheck10LargeDark) : Graphic.SelectValueByScaling<ImageStripKey>(this.scaling, ImageStripKey.MenuCheck10Small, ImageStripKey.MenuCheck10Medium, ImageStripKey.MenuCheck10Large)][flag3 ? (flag2 ? 0 : 1) : (flag2 ? 2 : 3)], e.Graphics, rctTarget);
			}
		}

		protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
		{
			Graphic.DrawArrow10(e.Graphics, e.ArrowRectangle, this.scaling, false, this.ArrowOSFactor);
		}

		protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
		{
			bool flag = e.ToolStrip.RightToLeft == RightToLeft.Yes;
			QMenuItem qmenuItem = e.Item as QMenuItem;
			if (qmenuItem != null && qmenuItem.HasValidColor && qmenuItem.GroupItemInfo != null && qmenuItem.GroupItemInfo.HasValidColor)
			{
				int x = flag ? (e.ImageRectangle.X - 4) : Graphic.ScaleBy(this.scaling, 5);
				Graphic.DrawGroupColor(e.Graphics, new Rectangle(new Point(x, 0), e.Item.Size), qmenuItem.Selected, qmenuItem.GroupItemInfo.Color, true, false, this.scaling);
			}
			if (flag)
			{
				base.OnRenderItemImage(e);
				return;
			}
			base.RenderItemImageCore(new ToolStripItemImageRenderEventArgs(e.Graphics, e.Item, new Rectangle(e.ImageRectangle.X + Graphic.ScaleBy(this.scaling, 5), e.ImageRectangle.Y, e.ImageRectangle.Width, e.ImageRectangle.Height)), flag);
		}

		protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
		{
		}

		protected override int SeparatorNearPadding
		{
			get
			{
				return Graphic.ScaleBy(this.scaling, 6);
			}
		}

		protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
		{
			Rectangle bounds = e.Item.Bounds;
			int y = bounds.Height / 2;
			using (Pen pen = new Pen(this.Separator))
			{
				e.Graphics.DrawLine(pen, new Point(Graphic.ScaleBy(this.scaling, 9), y), new Point(bounds.Width - Graphic.ScaleBy(this.scaling, 10), y));
			}
		}

		protected override Color BackColor
		{
			get
			{
				if (QEnvironment.InNightMode)
				{
					return ShellColors.Light;
				}
				return Color.FromArgb(242, 242, 242);
			}
		}

		protected override Color ForeColor
		{
			get
			{
				if (QEnvironment.InNightMode)
				{
					return ShellColors.Text;
				}
				return base.ForeColor;
			}
		}

		protected virtual Color Separator
		{
			get
			{
				return Color.FromArgb(145, 145, 145);
			}
		}

		protected virtual int ArrowOSFactor
		{
			get
			{
				return 6;
			}
		}

		protected virtual int SelectionBackgroundOSFactor
		{
			get
			{
				return 0;
			}
		}
	}
}
