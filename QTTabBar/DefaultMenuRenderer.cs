using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class DefaultMenuRenderer : ToolStripProfessionalRenderer, IOverlayImageRenderer, IDpiAwareObject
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

		protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
		{
			QMenuItem qmenuItem = e.Item as QMenuItem;
			if (qmenuItem != null && qmenuItem.HasSpecialColor && !qmenuItem.SpecialForeColor.IsEmpty)
			{
				e.TextColor = qmenuItem.SpecialForeColor;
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
			base.OnRenderItemText(e);
			ToolStripRendererHelper.RenderShortcutKeyDisplayStringForDropDownOwnerItem(e);
		}

		protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
		{
			QMenuItem qmenuItem = e.Item as QMenuItem;
			if (qmenuItem != null)
			{
				if (qmenuItem.Selected && this.modifierKeys == Keys.None && DropDownMenuBase.IsQmiNavigation(qmenuItem))
				{
					e.Graphics.DrawImage(qmenuItem.MenuItemArguments.IsBack ? ToolStripRendererHelper.ImageCache[BmpCacheKey.Back16] : ToolStripRendererHelper.ImageCache[BmpCacheKey.Fwrd16], e.ImageRectangle, 0, 0, 16, 16, GraphicsUnit.Pixel);
					return;
				}
				if (ToolStripRendererHelper.RenderMenuItemImageInCut(qmenuItem, e))
				{
					goto IL_77;
				}
			}
			base.OnRenderItemImage(e);
			IL_77:
			if (qmenuItem != null && qmenuItem.Selected && qmenuItem.Owner == this.dropDownMenu && (this.modifierKeys == Keys.Control || this.modifierKeys == Keys.Shift) && DropDownMenuBase.IsQmiToRespond(qmenuItem))
			{
				e.Graphics.DrawImage((this.modifierKeys == Keys.Control) ? ToolStripRendererHelper.ImageCache[BmpCacheKey.NewWindow16] : ToolStripRendererHelper.ImageCache[BmpCacheKey.NewTab16], e.ImageRectangle, 0, 0, 16, 16, GraphicsUnit.Pixel);
			}
		}

		protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
		{
			QMenuItem qmenuItem = e.Item as QMenuItem;
			if (qmenuItem != null && qmenuItem.HasSpecialColor && !qmenuItem.SpecialBackColor.IsEmpty)
			{
				using (SolidBrush solidBrush = new SolidBrush(qmenuItem.SpecialBackColor))
				{
					e.Graphics.FillRectangle(solidBrush, new Rectangle(Point.Empty, e.Item.Size));
				}
			}
			base.OnRenderMenuItemBackground(e);
			if (qmenuItem != null && qmenuItem.HasValidColor && qmenuItem.GroupItemInfo != null && qmenuItem.GroupItemInfo.HasValidColor)
			{
				Graphic.DrawGroupColor(e.Graphics, new Rectangle(Point.Empty, e.Item.Size), qmenuItem.Selected, qmenuItem.GroupItemInfo.Color, true, false, this.scaling);
			}
			if (qmenuItem != null && qmenuItem.IsDeadLink)
			{
				bool flag = e.ToolStrip.RightToLeft == RightToLeft.Yes;
				this.OnRenderArrow(new ToolStripArrowRenderEventArgs(e.Graphics, e.Item, new Rectangle(flag ? 11 : (e.Item.Width - 15), 9, 4, 4), Color.Red, flag ? ArrowDirection.Left : ArrowDirection.Right)
				{
					ArrowColor = Color.Red
				});
			}
		}

		protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
		{
			if (e.ToolStrip.RightToLeft == RightToLeft.Yes)
			{
				e = new ToolStripItemImageRenderEventArgs(e.Graphics, e.Item, e.Image, new Rectangle(e.ImageRectangle.X + 1, e.ImageRectangle.Y, e.ImageRectangle.Width, e.ImageRectangle.Height));
			}
			base.OnRenderItemCheck(e);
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
