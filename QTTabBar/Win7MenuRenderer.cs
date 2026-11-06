using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	class Win7MenuRenderer : ToolStripSystemRenderer, IOverlayImageRenderer, IDpiAwareObject
	{
		protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
		{
			using (SolidBrush solidBrush = new SolidBrush(this.BackColor))
			{
				e.Graphics.FillRectangle(solidBrush, e.AffectedBounds);
			}
		}

		protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
		{
			QMenuItem qmenuItem = e.Item as QMenuItem;
			ToolStripRendererHelper.RenderItemSpecialColors(qmenuItem, e, this.scaling);
			ToolStripMenuItem toolStripMenuItem = e.Item as ToolStripMenuItem;
			int num = Graphic.ScaleBy(this.scaling, 3);
			if (toolStripMenuItem != null && toolStripMenuItem.Checked && e.ToolStrip is FolderDropDownMenu)
			{
				Graphic.DrawImageWithSizingMargin(ToolStripRendererHelper.ImageCache[BmpCacheKey.MenuSelectionWin7Hot], e.Graphics, new Padding(3), new Rectangle(num, 0, e.Item.Size.Width - num * 2, e.Item.Size.Height));
			}
			else if (e.Item.Selected)
			{
				Graphic.DrawImageWithSizingMargin(ToolStripRendererHelper.ImageCache[e.Item.Enabled ? BmpCacheKey.MenuSelectionWin7 : BmpCacheKey.MenuSelectionWin7Disabled], e.Graphics, new Padding(3), new Rectangle(num, 0, e.Item.Size.Width - num * 2, e.Item.Size.Height));
			}
			if (qmenuItem != null && qmenuItem.IsDeadLink)
			{
				bool flag = e.ToolStrip.RightToLeft == RightToLeft.Yes;
				this.OnRenderArrow(new ToolStripArrowRenderEventArgs(e.Graphics, e.Item, new Rectangle(flag ? 11 : (e.Item.Width - 15), e.Item.Height / 2 - 3, 4, 4), Color.Red, flag ? ArrowDirection.Left : ArrowDirection.Right));
			}
		}

		protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
		{
			if (e.ToolStrip.RightToLeft == RightToLeft.Yes)
			{
				using (Pen pen = new Pen(this.LightColor))
				{
					e.Graphics.DrawLine(pen, new Point(e.ToolStrip.Width - Graphic.ScaleBy(this.scaling, 29), 0), new Point(e.ToolStrip.Width - Graphic.ScaleBy(this.scaling, 29), e.AffectedBounds.Height));
				}
				using (Pen pen2 = new Pen(this.LightLightColor))
				{
					e.Graphics.DrawLine(pen2, new Point(e.ToolStrip.Width - Graphic.ScaleBy(this.scaling, 29) - 1, 0), new Point(e.ToolStrip.Width - Graphic.ScaleBy(this.scaling, 29) - 1, e.AffectedBounds.Height));
					return;
				}
			}
			using (Pen pen3 = new Pen(this.LightColor))
			{
				e.Graphics.DrawLine(pen3, new Point(Graphic.ScaleBy(this.scaling, 29), 0), new Point(Graphic.ScaleBy(this.scaling, 29), e.AffectedBounds.Height));
			}
			using (Pen pen4 = new Pen(this.LightLightColor))
			{
				e.Graphics.DrawLine(pen4, new Point(Graphic.ScaleBy(this.scaling, 29) + 1, 0), new Point(Graphic.ScaleBy(this.scaling, 29) + 1, e.AffectedBounds.Height));
			}
		}

		protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
		{
			bool flag = e.ToolStrip.RightToLeft == RightToLeft.Yes;
			QMenuItem qmenuItem = e.Item as QMenuItem;
			if (qmenuItem != null && qmenuItem.HasValidColor && qmenuItem.GroupItemInfo != null && qmenuItem.GroupItemInfo.HasValidColor)
			{
				int x = flag ? (e.ImageRectangle.X - Graphic.ScaleBy(this.scaling, 4)) : Graphic.ScaleBy(this.scaling, 2);
				Graphic.DrawGroupColor(e.Graphics, new Rectangle(new Point(x, 0), e.Item.Size), qmenuItem.Selected, qmenuItem.GroupItemInfo.Color, true, false, this.scaling);
			}
			this.RenderItemImageCore(new ToolStripItemImageRenderEventArgs(e.Graphics, e.Item, e.Image, new Rectangle(flag ? (e.ImageRectangle.X - Graphic.ScaleBy(this.scaling, 2)) : (e.ImageRectangle.X + Graphic.ScaleBy(this.scaling, 2)), e.ImageRectangle.Y, e.ImageRectangle.Width, e.ImageRectangle.Height)), flag);
		}

		protected void RenderItemImageCore(ToolStripItemImageRenderEventArgs e, bool fRtl)
		{
			try
			{
				QMenuItem qmenuItem = e.Item as QMenuItem;
				if (qmenuItem != null)
				{
					Bitmap bitmap = null;
					if (DropDownMenuBase.IsQmiNavigation(qmenuItem))
					{
						if (qmenuItem.Selected && this.modifierKeys == Keys.None)
						{
							bitmap = ToolStripRendererHelper.ImageCache[(qmenuItem.MenuItemArguments.IsBack ^ fRtl) ? BmpCacheKey.Back16 : BmpCacheKey.Fwrd16];
							if (QEnvironment.InNightMode)
							{
								bitmap = Graphic.CreateInvertImage(bitmap);
							}
						}
					}
					else if (qmenuItem.ImageKey == "current" && QEnvironment.InNightMode)
					{
						bitmap = Graphic.CreateInvertImage(e.Image);
					}
					if (bitmap != null)
					{
						using (bitmap)
						{
							e.Graphics.DrawImage(bitmap, e.ImageRectangle, 0, 0, bitmap.Width, bitmap.Height, GraphicsUnit.Pixel);
							if (this.modifierKeys != Keys.None)
							{
								goto IL_D0;
							}
							return;
						}
					}
					if (ToolStripRendererHelper.RenderMenuItemImageInCut(qmenuItem, e))
					{
						goto IL_D0;
					}
				}
				base.OnRenderItemImage(e);
				IL_D0:
				if (qmenuItem != null && qmenuItem.Selected && qmenuItem.Owner == this.dropDownMenu && (this.modifierKeys == Keys.Control || this.modifierKeys == Keys.Shift) && DropDownMenuBase.IsQmiToRespond(qmenuItem))
				{
					e.Graphics.DrawImage(ToolStripRendererHelper.ImageCache[(this.modifierKeys == Keys.Control) ? BmpCacheKey.NewWindow16 : BmpCacheKey.NewTab16], e.ImageRectangle, 0, 0, 16, 16, GraphicsUnit.Pixel);
				}
			}
			catch (Exception)
			{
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
				int num = Graphic.SelectValueByScaling<int>(this.scaling, 1, 0, -2);
				int x = flag ? (e.ImageRectangle.X - Graphic.ScaleBy(this.scaling, 2) - Graphic.ScaleBy(this.scaling, 6) / 2 + num) : Graphic.ScaleBy(this.scaling, 3);
				Rectangle rectangle = new Rectangle(x, 0, Graphic.ScaleBy(this.scaling, 22), Math.Min(Graphic.ScaleBy(this.scaling, 22), e.Item.Size.Height));
				Bitmap bmp = ToolStripRendererHelper.ImageStripCache[(this.scaling > 1f) ? ImageStripKey.MenuCheck7Medium : ImageStripKey.MenuCheck7Small][flag3 ? (flag2 ? 0 : 1) : (flag2 ? 2 : 3)];
				Graphic.DrawImageWithSizingMargin(ToolStripRendererHelper.ImageCache[BmpCacheKey.MenuCheckBackground7], e.Graphics, new Padding(3), rectangle);
				Graphic.DrawImage(bmp, e.Graphics, rectangle);
			}
		}

		protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
		{
			QMenuItem qmenuItem = e.Item as QMenuItem;
			if (qmenuItem != null && qmenuItem.HasSpecialColor && !qmenuItem.SpecialForeColor.IsEmpty)
			{
				e.TextColor = qmenuItem.SpecialForeColor;
			}
			else
			{
				e.TextColor = (e.Item.Enabled ? this.ForeColor : Win7MenuRenderer.clrGray);
			}
			if (e.ToolStrip.RightToLeft != RightToLeft.Yes)
			{
				int x = Graphic.SelectValueByScaling<int>(this.scaling, 0, 2, 4);
				Rectangle textRectangle = e.TextRectangle;
				DrawingUtil.ShrinkLeft(ref textRectangle, x);
				e.TextRectangle = textRectangle;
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

		protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
		{
			if (e.ArrowColor != Color.Red)
			{
				e.ArrowColor = (e.Item.Enabled ? this.ForeColor : Win7MenuRenderer.clrGray);
			}
			if (this.scaling > 1f)
			{
				Graphic.DrawArrow(e.Graphics, e.ArrowRectangle, e.Direction, e.ArrowColor, Graphic.GetArrowPixelSizeFromScaling(this.scaling), 0, this.scaling);
				return;
			}
			base.OnRenderArrow(e);
		}

		protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
		{
			bool flag = false;
			ToolStripSeparatorEx toolStripSeparatorEx = e.Item as ToolStripSeparatorEx;
			if (toolStripSeparatorEx != null)
			{
				flag = toolStripSeparatorEx.Emphasized;
			}
			bool flag2 = e.ToolStrip.RightToLeft == RightToLeft.Yes;
			Rectangle rectangle = new Rectangle(Point.Empty, e.Item.Size);
			if (flag2)
			{
				rectangle.Width = e.ToolStrip.Width - Graphic.ScaleBy(this.scaling, 29) - 2 - e.ToolStrip.Padding.Left - this.SeparatorNearPadding;
			}
			else
			{
				rectangle.X += Graphic.ScaleBy(this.scaling, 29) + this.SeparatorNearPadding;
				if (!this.UseLightLight)
				{
					rectangle.X--;
					rectangle.Width++;
				}
			}
			int num = rectangle.Height / 2;
			using (Pen pen = new Pen(flag ? Color.FromArgb(192, 192, 192) : this.LightColor))
			{
				e.Graphics.DrawLine(pen, new Point(rectangle.X, num), new Point(rectangle.Width, num));
			}
			if (this.UseLightLight)
			{
				using (Pen pen2 = new Pen(this.LightLightColor))
				{
					e.Graphics.DrawLine(pen2, new Point(rectangle.X, num + 1), new Point(rectangle.Width, num + 1));
				}
			}
		}

		protected virtual bool UseLightLight
		{
			get
			{
				return true;
			}
		}

		protected virtual Color LightColor
		{
			get
			{
				return Color.FromArgb(227, 227, 227);
			}
		}

		protected virtual Color LightLightColor
		{
			get
			{
				return Color.White;
			}
		}

		protected virtual int SeparatorNearPadding
		{
			get
			{
				return 0;
			}
		}

		protected virtual Color ForeColor
		{
			get
			{
				return SystemColors.ControlText;
			}
		}

		protected virtual Color BackColor
		{
			get
			{
				return Color.FromArgb(240, 240, 240);
			}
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

		public const int AdditionalImageMargin = 6;

		protected static Color clrGray = Color.FromArgb(128, 128, 128);

		Keys modifierKeys;

		DropDownMenuBase dropDownMenu;

		protected float scaling = DpiManager.SystemScaling;
	}
}
