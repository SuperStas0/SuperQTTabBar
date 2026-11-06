using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class XPMenuRenderer : ToolStripSystemRenderer, IOverlayImageRenderer, IDpiAwareObject
	{
		protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
		{
			if (this.scaling > 1f)
			{
				Graphic.DrawArrow(e.Graphics, e.ArrowRectangle, e.Direction, e.ArrowColor, Graphic.GetArrowPixelSizeFromScaling(this.scaling), 0, this.scaling);
				return;
			}
			base.OnRenderArrow(e);
		}

		protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
		{
			QMenuItem qmenuItem = e.Item as QMenuItem;
			if (!e.Item.Selected && qmenuItem != null && qmenuItem.HasSpecialColor && !qmenuItem.SpecialBackColor.IsEmpty)
			{
				using (SolidBrush solidBrush = new SolidBrush(qmenuItem.SpecialBackColor))
				{
					e.Graphics.FillRectangle(solidBrush, new Rectangle(Point.Empty, e.Item.Size));
					goto IL_111;
				}
			}
			if (!e.Item.Selected && e.Item.BackColor != e.ToolStrip.BackColor)
			{
				using (SolidBrush solidBrush2 = new SolidBrush(e.Item.BackColor))
				{
					e.Graphics.FillRectangle(solidBrush2, new Rectangle(Point.Empty, e.Item.Size));
					goto IL_111;
				}
			}
			e.Graphics.FillRectangle(e.Item.Selected ? SystemBrushes.MenuHighlight : SystemBrushes.Menu, new Rectangle(Point.Empty, e.Item.Size));
			IL_111:
			if (qmenuItem != null && qmenuItem.HasValidColor && qmenuItem.GroupItemInfo != null && qmenuItem.GroupItemInfo.HasValidColor)
			{
				Graphic.DrawGroupColor(e.Graphics, new Rectangle(Point.Empty, e.Item.Size), qmenuItem.Selected, qmenuItem.GroupItemInfo.Color, true, false, this.scaling);
			}
			if (qmenuItem != null && qmenuItem.IsDeadLink)
			{
				bool flag = e.ToolStrip.RightToLeft == RightToLeft.Yes;
				this.OnRenderArrow(new ToolStripArrowRenderEventArgs(e.Graphics, e.Item, new Rectangle(flag ? 11 : (e.Item.Width - 15), e.Item.Height / 2 - 3, 4, 4), Color.Red, flag ? ArrowDirection.Left : ArrowDirection.Right));
			}
		}

		protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
		{
			ToolStripMenuItem toolStripMenuItem = e.Item as ToolStripMenuItem;
			if (toolStripMenuItem != null && toolStripMenuItem.Checked)
			{
				Rectangle imageRectangle = e.ImageRectangle;
				imageRectangle.Inflate(1, 1);
				using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(128, SystemColors.Highlight)))
				{
					e.Graphics.FillRectangle(solidBrush, imageRectangle);
					e.Graphics.DrawRectangle(SystemPens.Highlight, imageRectangle);
				}
			}
			QMenuItem qmenuItem = e.Item as QMenuItem;
			if (qmenuItem != null)
			{
				if (qmenuItem.Selected && this.modifierKeys == Keys.None && DropDownMenuBase.IsQmiNavigation(qmenuItem))
				{
					e.Graphics.DrawImage(ToolStripRendererHelper.ImageCache[qmenuItem.MenuItemArguments.IsBack ? BmpCacheKey.Back16 : BmpCacheKey.Fwrd16], e.ImageRectangle, 0, 0, 16, 16, GraphicsUnit.Pixel);
					return;
				}
				if (ToolStripRendererHelper.RenderMenuItemImageInCut(qmenuItem, e))
				{
					goto IL_D3;
				}
			}
			base.OnRenderItemImage(e);
			IL_D3:
			if (qmenuItem != null && qmenuItem.Selected && qmenuItem.Owner == this.dropDownMenu && (this.modifierKeys == Keys.Control || this.modifierKeys == Keys.Shift) && DropDownMenuBase.IsQmiToRespond(qmenuItem))
			{
				e.Graphics.DrawImage((this.modifierKeys == Keys.Control) ? ToolStripRendererHelper.ImageCache[BmpCacheKey.NewWindow16] : ToolStripRendererHelper.ImageCache[BmpCacheKey.NewTab16], e.ImageRectangle, 0, 0, 16, 16, GraphicsUnit.Pixel);
			}
		}

		protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
		{
			QMenuItem qmenuItem = e.Item as QMenuItem;
			if (!e.Item.Selected && qmenuItem != null && qmenuItem.HasSpecialColor && !qmenuItem.SpecialForeColor.IsEmpty)
			{
				e.TextColor = qmenuItem.SpecialForeColor;
			}
			else
			{
				e.TextColor = (e.Item.Selected ? SystemColors.HighlightText : SystemColors.MenuText);
			}
			IToolStripWithRenderingOptions toolStripWithRenderingOptions = e.ToolStrip as IToolStripWithRenderingOptions;
			if (toolStripWithRenderingOptions != null)
			{
				if (toolStripWithRenderingOptions.ExpandTabs)
				{
					e.TextFormat |= TextFormatFlags.ExpandTabs;
				}
				if (!toolStripWithRenderingOptions.UsePrefix && (qmenuItem == null || !qmenuItem.UsePrefix))
				{
					e.TextFormat |= TextFormatFlags.NoPrefix;
				}
			}
			Rectangle textRectangle = e.TextRectangle;
			textRectangle.X += -6;
			e.TextRectangle = textRectangle;
			base.OnRenderItemText(e);
			ToolStripRendererHelper.RenderShortcutKeyDisplayStringForDropDownOwnerItem(e);
		}

		public void NotifyOnPaint(Keys modifierKeys, DropDownMenuBase dropDownMenu)
		{
			this.modifierKeys = modifierKeys;
			this.dropDownMenu = dropDownMenu;
		}

		public void NotifyDpiChanged(int oldDpi, int newDpi)
		{
			this.scaling = (float)newDpi / 96f;
		}

		Keys modifierKeys;

		DropDownMenuBase dropDownMenu;

		float scaling = DpiManager.SystemScaling;
	}
}
