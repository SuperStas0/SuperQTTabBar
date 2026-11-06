using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace QTTabBarLib
{
	static class ToolStripRendererHelper
	{
		public static void RenderShortcutKeyDisplayStringForDropDownOwnerItem(ToolStripItemTextRenderEventArgs e)
		{
			ToolStripMenuItem toolStripMenuItem = e.Item as ToolStripMenuItem;
			if (toolStripMenuItem != null && !string.IsNullOrEmpty(toolStripMenuItem.ShortcutKeyDisplayString) && toolStripMenuItem.HasDropDownItems && TextRenderer.MeasureText(e.Graphics, e.Text, e.TextFont).Width + TextRenderer.MeasureText(e.Graphics, toolStripMenuItem.ShortcutKeyDisplayString, e.TextFont).Width < e.TextRectangle.Width)
			{
				TextRenderer.DrawText(e.Graphics, toolStripMenuItem.ShortcutKeyDisplayString, e.TextFont, e.TextRectangle, e.TextColor, TextFormatFlags.NoPrefix | TextFormatFlags.Right);
			}
		}

		public static ResourceCache<BmpCacheKey, Bitmap> ImageCache
		{
			get
			{
				return ToolStripRendererHelper.imageCache;
			}
		}

		public static ResourceCache<ImageStripKey, ImageStrip> ImageStripCache
		{
			get
			{
				return ToolStripRendererHelper.imageStripCache;
			}
		}

		public static void DrawDisabledImage(ToolStripItemImageRenderEventArgs e)
		{
			Rectangle imageRectangle = e.ImageRectangle;
			Image image = e.Image;
			if (imageRectangle != Rectangle.Empty && image != null)
			{
				Image image2;
				image = (image2 = ToolStripRenderer.CreateDisabledImage(image));
				try
				{
					if (e.Item.ImageScaling == ToolStripItemImageScaling.None)
					{
						e.Graphics.DrawImage(image, imageRectangle, new Rectangle(Point.Empty, imageRectangle.Size), GraphicsUnit.Pixel);
					}
					else
					{
						e.Graphics.DrawImage(image, imageRectangle);
					}
				}
				finally
				{
					if (image2 != null)
					{
						((IDisposable)image2).Dispose();
					}
				}
			}
		}

		public static void RenderItemSpecialColors(QMenuItem qmi, ToolStripItemRenderEventArgs e, float scaling = 1f)
		{
			if (qmi != null && qmi.HasSpecialColor && !qmi.SpecialBackColor.IsEmpty)
			{
				using (SolidBrush solidBrush = new SolidBrush(qmi.SpecialBackColor))
				{
					e.Graphics.FillRectangle(solidBrush, new Rectangle(new Point(1, 0), e.Item.Size));
					return;
				}
			}
			if (e.Item.BackColor != e.ToolStrip.BackColor)
			{
				using (SolidBrush solidBrush2 = new SolidBrush(e.Item.BackColor))
				{
					e.Graphics.FillRectangle(solidBrush2, new Rectangle(new Point(1, 0), e.Item.Size));
				}
			}
		}

		public static bool RenderMenuItemImageInCut(QMenuItem qmi, ToolStripItemImageRenderEventArgs e)
		{
			if (qmi.IsCut && e.ImageRectangle != Rectangle.Empty && e.Image != null)
			{
				using (ImageAttributes imageAttributes = new ImageAttributes())
				{
					imageAttributes.SetColorMatrix(new ColorMatrix
					{
						Matrix33 = 0.5f
					});
					e.Graphics.DrawImage(e.Image, e.ImageRectangle, 0, 0, e.Image.Size.Width, e.Image.Size.Height, GraphicsUnit.Pixel, imageAttributes);
					return true;
				}
				return false;
			}
			return false;
		}

		public static Size GetPreferredSize(Size size, ToolStripItem item, out int fullTextWidth)
		{
			fullTextWidth = 0;
			try
			{
				ToolStrip owner = item.Owner;
				if (owner != null)
				{
					bool flag = item.DisplayStyle.HasFlag(ToolStripItemDisplayStyle.Text);
					bool flag2 = !item.DisplayStyle.HasFlag(ToolStripItemDisplayStyle.Image);
					ToolStripDropDownButtonSB toolStripDropDownButtonSB = item as ToolStripDropDownButtonSB;
					int num = (toolStripDropDownButtonSB != null) ? toolStripDropDownButtonSB.ExtraButtonSize : 0;
					Size buttonSize = ToolStripRendererHelper.GetButtonSize(owner);
					int num2 = buttonSize.Width;
					int num3 = buttonSize.Height;
					TextFormatFlags textFlags = ToolStripRendererHelper.GetTextFlags(item.TextImageRelation, item.DisplayStyle, owner.Orientation, owner.ImageScalingSize.Width);
					if (owner.Orientation == Orientation.Vertical)
					{
						using (Graphics graphics = owner.CreateGraphics())
						{
							TextImageRelation textImageRelation = item.TextImageRelation;
							if (textImageRelation != TextImageRelation.ImageAboveText)
							{
								if (textImageRelation == TextImageRelation.ImageBeforeText)
								{
									int num4 = 0;
									Size size2 = Size.Empty;
									if (flag || flag2)
									{
										fullTextWidth = TextRenderer.MeasureText(graphics, item.Text, item.Font).Width;
										size2 = TextRenderer.MeasureText(graphics, item.Text, item.Font, new Size(owner.Width, CommandBarConstants.MaxTextHeight), textFlags);
										num4 = Math.Min(CommandBarConstants.MaxTextWidth, size2.Width);
									}
									if (flag2)
									{
										num2 -= owner.ImageScalingSize.Width;
										num3 = num3 - owner.ImageScalingSize.Height + size2.Height;
									}
									size = new Size(num2 + num4, num3 + num);
								}
							}
							else if (flag || flag2)
							{
								fullTextWidth = TextRenderer.MeasureText(graphics, item.Text, item.Font).Width;
								Size size3 = TextRenderer.MeasureText(graphics, item.Text, item.Font, new Size(owner.Width, CommandBarConstants.MaxTextHeight), textFlags);
								if (flag2)
								{
									num3 -= owner.ImageScalingSize.Height;
								}
								size = new Size(Math.Max(num2, size3.Width), num3 + size3.Height + num);
							}
							else
							{
								size = new Size(num2, num3 + num);
							}
							goto IL_2CA;
						}
					}
					if (flag)
					{
						using (Graphics graphics2 = owner.CreateGraphics())
						{
							Size size4 = TextRenderer.MeasureText(graphics2, item.Text, item.Font, new Size(CommandBarConstants.MaxTextWidth, num3), textFlags);
							TextImageRelation textImageRelation = item.TextImageRelation;
							if (textImageRelation != TextImageRelation.ImageAboveText)
							{
								if (textImageRelation == TextImageRelation.ImageBeforeText)
								{
									if (flag2)
									{
										num2 -= owner.ImageScalingSize.Width;
									}
									size = new Size(num2 + num + size4.Width, num3);
								}
							}
							else
							{
								size = new Size(Math.Max(num2, size4.Width) + num, num3);
							}
							goto IL_2CA;
						}
					}
					size = new Size(num2 + num, num3);
				}
				IL_2CA:;
			}
			catch (Exception)
			{
			}
			return size;
		}

		public static bool OnPaintToolStripButtonCore(PaintEventArgs e, ToolStripItem item, CommandButtonInfo cbi, bool fContextMenued, bool fDragImage = false, float scaling = 1f)
		{
			ToolStrip owner = item.Owner;
			if (owner == null || cbi == null)
			{
				return false;
			}
			bool flag = item.DisplayStyle.HasFlag(ToolStripItemDisplayStyle.Text);
			bool flag2 = !item.DisplayStyle.HasFlag(ToolStripItemDisplayStyle.Image);
			bool flag3 = owner.Orientation == Orientation.Vertical;
			Size buttonSize = ToolStripRendererHelper.GetButtonSize(owner);
			int width = buttonSize.Width;
			int height = buttonSize.Height;
			ToolStripDropDownButtonSB toolStripDropDownButtonSB = item as ToolStripDropDownButtonSB;
			ToolStripSplitDropDownButtonSB toolStripSplitDropDownButtonSB = item as ToolStripSplitDropDownButtonSB;
			int num = (toolStripDropDownButtonSB != null) ? toolStripDropDownButtonSB.ExtraButtonSize : 0;
			ToolStripRenderer toolStripRenderer = owner.Renderer;
			ToolStripItemRenderEventArgs e2 = new ToolStripItemRenderEventArgs(e.Graphics, item);
			if (!fDragImage)
			{
				if (toolStripSplitDropDownButtonSB != null)
				{
					ToolStripRendererHelper.DrawSplitDropDownButton(e.Graphics, toolStripRenderer, toolStripSplitDropDownButtonSB, flag3, scaling);
				}
				else if (toolStripDropDownButtonSB != null)
				{
					toolStripRenderer.DrawDropDownButtonBackground(e2);
					Graphic.DrawArrow(e.Graphics, toolStripDropDownButtonSB.ExtraBounds, ToolStripRendererHelper.MakeArrowDirection(flag3), ToolStripRendererHelper.MakeArrowColor(toolStripDropDownButtonSB.Enabled), Graphic.GetArrowPixelSizeFromScaling(scaling), ToolStripRendererHelper.MakeDropDownButtonArrowOffset(toolStripDropDownButtonSB.IconSize, flag3, scaling), scaling);
				}
				else
				{
					toolStripRenderer.DrawButtonBackground(e2);
				}
			}
			Rectangle rectangle = Rectangle.Empty;
			if (!flag2 && item.Image != null)
			{
				Size imageScalingSize = owner.ImageScalingSize;
				TextImageRelation textImageRelation = item.TextImageRelation;
				if (textImageRelation != TextImageRelation.ImageAboveText)
				{
					if (textImageRelation == TextImageRelation.ImageBeforeText)
					{
						if (!flag3)
						{
							int x = ToolStripRendererHelper.MakeOffset(item.Height, imageScalingSize.Height + owner.GetItemPadding().Horizontal);
							int y = ToolStripRendererHelper.MakeOffset(item.Height, imageScalingSize.Height);
							rectangle = new Rectangle(x, y, imageScalingSize.Width, imageScalingSize.Height);
						}
						else
						{
							int x2 = ToolStripRendererHelper.MakeOffset(item.Height - num, imageScalingSize.Height + owner.Padding.Vertical);
							int y2 = ToolStripRendererHelper.MakeOffset(item.Height - num, imageScalingSize.Height);
							rectangle = new Rectangle(x2, y2, imageScalingSize.Width, imageScalingSize.Height);
						}
						if (QEnvironment.RightToLeft)
						{
							rectangle = Graphic.TranslateClientRectangleRTL(rectangle, item.Width);
						}
					}
				}
				else
				{
					int x3 = ToolStripRendererHelper.MakeOffset(item.Width - (flag3 ? 0 : num), imageScalingSize.Width);
					int y3 = ToolStripRendererHelper.MakeOffset(height, imageScalingSize.Height);
					rectangle = new Rectangle(x3, y3, imageScalingSize.Width, imageScalingSize.Height);
				}
				ToolStripItemImageRenderEventArgs e3 = new ToolStripItemImageRenderEventArgs(e.Graphics, item, rectangle);
				toolStripRenderer.DrawItemImage(e3);
				if (cbi.IsDrive && !flag && !fDragImage)
				{
					try
					{
						using (Font font = new Font(item.Font.FontFamily, Math.Max((float)rectangle.Width / 3f, 11f), FontStyle.Regular, GraphicsUnit.Pixel))
						{
							Rectangle rctDriveInit = new Rectangle(0, 0, item.Width, item.Height);
							if (flag3)
							{
								rctDriveInit.Height -= num;
							}
							else
							{
								rctDriveInit.Width -= num;
							}
							if (QEnvironment.IsWindows10AndLater)
							{
								rctDriveInit.Height--;
							}
							Graphic.DrawDriveLetter(e.Graphics, cbi.Path[0].ToString().ToUpper(), font, rctDriveInit, item.Enabled, TextFormatFlags.Bottom | TextFormatFlags.NoClipping | TextFormatFlags.Right);
						}
					}
					catch
					{
					}
				}
			}
			if (flag || flag2)
			{
				Rectangle empty = Rectangle.Empty;
				TextFormatFlags textFormatFlags = ToolStripRendererHelper.GetTextFlags(item.TextImageRelation, item.DisplayStyle, owner.Orientation, owner.ImageScalingSize.Width);
				bool flag4 = !item.Enabled;
				if (toolStripSplitDropDownButtonSB != null)
				{
					flag4 = !toolStripSplitDropDownButtonSB.ButtonEnabled;
				}
				TextImageRelation textImageRelation = item.TextImageRelation;
				if (textImageRelation != TextImageRelation.ImageAboveText)
				{
					if (textImageRelation == TextImageRelation.ImageBeforeText)
					{
						if (flag3)
						{
							int num2 = item.Width - rectangle.Width;
							if (QEnvironment.RightToLeft)
							{
								empty = new Rectangle(0, 0, num2 - 2, flag2 ? (item.Height - num) : height);
								textFormatFlags |= (TextFormatFlags.Right | TextFormatFlags.RightToLeft);
							}
							else
							{
								empty = new Rectangle(rectangle.Right, 0, num2, flag2 ? (item.Height - num) : height);
							}
						}
						else
						{
							int num3 = item.Width - num - (flag2 ? 0 : width);
							if (QEnvironment.RightToLeft)
							{
								empty = new Rectangle(rectangle.Left - num3, 0, num3, height);
								textFormatFlags |= (TextFormatFlags.Right | TextFormatFlags.RightToLeft);
							}
							else
							{
								empty = new Rectangle(rectangle.Right, 0, num3, height);
								if (flag2)
								{
									textFormatFlags |= TextFormatFlags.HorizontalCenter;
								}
							}
						}
					}
				}
				else if (flag3)
				{
					empty = new Rectangle(0, rectangle.Bottom, item.Width, item.Height - rectangle.Bottom - num);
				}
				else
				{
					empty = new Rectangle(0, rectangle.Bottom, item.Width - num, item.Height - rectangle.Bottom);
				}
				if (fDragImage)
				{
					TextRenderer.DrawText(e.Graphics, item.Text, item.Font, empty, flag4 ? SystemColors.GrayText : (QEnvironment.InNightMode ? ShellColors.Text : SystemColors.ControlText), QEnvironment.InNightMode ? ShellColors.Default : Color.White, textFormatFlags);
				}
				else
				{
					TextRenderer.DrawText(e.Graphics, item.Text, item.Font, empty, flag4 ? SystemColors.GrayText : (QEnvironment.InNightMode ? ShellColors.Text : SystemColors.ControlText), textFormatFlags);
				}
			}
			if (fContextMenued)
			{
				ControlPaint.DrawFocusRectangle(e.Graphics, new Rectangle(Point.Empty, item.Size));
			}
			return true;
		}

		public static void DrawSplitDropDownButton(Graphics g, ToolStripRenderer renderer, ToolStripSplitDropDownButtonSB sdButton, bool fVertical, float scaling)
		{
			VisualStyleElement visualStyleElement = VisualStyleElement.ToolBar.DropDownButton.Normal;
			VisualStyleElement visualStyleElement2 = VisualStyleElement.ToolBar.DropDownButton.Normal;
			if (!fVertical)
			{
				visualStyleElement = (QEnvironment.RightToLeft ? VisualStyleElement.ToolBar.DropDownButton.Normal : VisualStyleElement.ToolBar.SplitButton.Normal);
				if (QEnvironment.InNightMode)
				{
					visualStyleElement2 = (QEnvironment.RightToLeft ? VisualStyleElement.ToolBar.SplitButton.Normal : VisualStyleElement.ToolBar.DropDownButton.Normal);
				}
				else
				{
					visualStyleElement2 = (QEnvironment.RightToLeft ? VisualStyleElement.ToolBar.SplitButton.Normal : VisualStyleElement.ToolBar.SplitButtonDropDown.Normal);
				}
			}
			ToolBarState splitDropDownButtonToolBarState = ToolStripRendererHelper.GetSplitDropDownButtonToolBarState(sdButton, false);
			ToolBarState splitDropDownButtonToolBarState2 = ToolStripRendererHelper.GetSplitDropDownButtonToolBarState(sdButton, true);
			if (ToolStripManager.VisualStylesEnabled && VisualStyleRenderer.IsElementDefined(visualStyleElement) && VisualStyleRenderer.IsElementDefined(visualStyleElement2))
			{
				VisualStyleRenderer visualStyleRenderer = ToolStripRendererHelper.VisualStyleRenderer;
				Rectangle buttonBounds = sdButton.ButtonBounds;
				if (fVertical && ToolStripRendererHelper.SplitDropDownButtonOverwrap(splitDropDownButtonToolBarState, splitDropDownButtonToolBarState2))
				{
					buttonBounds = new Rectangle(Point.Empty, sdButton.Size);
				}
				visualStyleRenderer.SetParameters(visualStyleElement.ClassName, visualStyleElement.Part, (int)splitDropDownButtonToolBarState);
				visualStyleRenderer.DrawBackground(g, buttonBounds);
				visualStyleRenderer.SetParameters(visualStyleElement2.ClassName, visualStyleElement2.Part, (int)splitDropDownButtonToolBarState2);
				visualStyleRenderer.DrawBackground(g, sdButton.DropDownButtonBounds);
				if (fVertical || QEnvironment.RightToLeft || QEnvironment.InNightMode)
				{
					Graphic.DrawArrow(g, sdButton.DropDownButtonBounds, ToolStripRendererHelper.MakeArrowDirection(fVertical), ToolStripRendererHelper.MakeArrowColor(sdButton), Graphic.GetArrowPixelSizeFromScaling(scaling), 0, scaling);
					return;
				}
			}
			else
			{
				if (splitDropDownButtonToolBarState == ToolBarState.Pressed || splitDropDownButtonToolBarState == ToolBarState.Checked)
				{
					ControlPaint.DrawBorder3D(g, sdButton.ButtonBounds, Border3DStyle.SunkenInner);
				}
				else if (splitDropDownButtonToolBarState == ToolBarState.Hot)
				{
					ControlPaint.DrawBorder3D(g, sdButton.ButtonBounds);
				}
				if (splitDropDownButtonToolBarState2 != ToolBarState.Hot)
				{
					if (splitDropDownButtonToolBarState2 == ToolBarState.Pressed)
					{
						ControlPaint.DrawBorder3D(g, sdButton.DropDownButtonBounds, Border3DStyle.SunkenInner);
					}
				}
				else
				{
					ControlPaint.DrawBorder3D(g, sdButton.DropDownButtonBounds);
				}
				Graphic.DrawArrow(g, sdButton.DropDownButtonBounds, ToolStripRendererHelper.MakeArrowDirection(fVertical), ToolStripRendererHelper.MakeArrowColor(sdButton), Graphic.GetArrowPixelSizeFromScaling(scaling), 0, scaling);
			}
		}

		public static void DrawSeparatorInNightMode(ToolStripSeparator item, PaintEventArgs e, bool vertical)
		{
			Rectangle bounds = item.Bounds;
			using (Pen pen = new Pen(ShellColors.Separator))
			{
				if (vertical)
				{
					if (bounds.Height >= 4)
					{
						bounds.Inflate(0, -2);
					}
					int num = bounds.Width / 2;
					e.Graphics.DrawLine(pen, num, bounds.Top, num, bounds.Bottom);
				}
				else
				{
					if (bounds.Width >= 4)
					{
						bounds.Inflate(-2, 0);
					}
					int num2 = bounds.Height / 2;
					e.Graphics.DrawLine(pen, bounds.Left, num2, bounds.Right, num2);
				}
			}
		}

		static TextFormatFlags GetTextFlags(TextImageRelation textImageRelation, ToolStripItemDisplayStyle displayStyle, Orientation orientation, int imageScalingSize)
		{
			TextFormatFlags textFormatFlags = TextFormatFlags.Default;
			bool flag;
			if (orientation == Orientation.Vertical)
			{
				flag = (textImageRelation == TextImageRelation.ImageAboveText || imageScalingSize >= 32);
			}
			else if (textImageRelation == TextImageRelation.ImageBeforeText)
			{
				flag = (imageScalingSize >= 32);
			}
			else
			{
				flag = (displayStyle == ToolStripItemDisplayStyle.Text);
			}
			if (textImageRelation != TextImageRelation.ImageAboveText)
			{
				if (textImageRelation == TextImageRelation.ImageBeforeText)
				{
					textFormatFlags = (TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl | TextFormatFlags.VerticalCenter);
					if (flag)
					{
						textFormatFlags |= TextFormatFlags.WordBreak;
					}
				}
			}
			else
			{
				textFormatFlags = (TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl | TextFormatFlags.VerticalCenter);
				if (flag)
				{
					textFormatFlags |= TextFormatFlags.WordBreak;
				}
			}
			return textFormatFlags;
		}

		static Size GetButtonSize(ToolStrip toolStrip)
		{
			int num;
			int num2;
			if (toolStrip.Orientation == Orientation.Horizontal)
			{
				num = ToolStripRendererHelper.ItemHeight(toolStrip);
				num2 = num - toolStrip.GetItemPadding().Horizontal;
			}
			else
			{
				num2 = ToolStripRendererHelper.ItemWidth(toolStrip);
				num = num2 - toolStrip.GetItemPadding().Vertical;
			}
			return new Size(num2, num);
		}

		static int MakeOffset(int itemSize, int imageSize)
		{
			return Math.Max((itemSize - imageSize) / 2, 0);
		}

		static int ItemHeight(ToolStrip toolStrip)
		{
			return toolStrip.ImageScalingSize.Height + toolStrip.GetPropping() - toolStrip.Padding.Vertical;
		}

		static int ItemWidth(ToolStrip toolStrip)
		{
			return toolStrip.ImageScalingSize.Width + toolStrip.GetPropping() - toolStrip.Padding.Horizontal;
		}

		static int MakeDropDownButtonArrowOffset(int iconSize, bool fVertical, float scaling)
		{
			if (!fVertical)
			{
				return Graphic.ScaleBy(scaling, 2);
			}
			if (iconSize >= 48)
			{
				return Graphic.ScaleBy(scaling, 2);
			}
			return Graphic.ScaleBy(scaling, 3);
		}

		static Color MakeArrowColor(bool fEnabled)
		{
			if (QEnvironment.InNightMode)
			{
				if (!fEnabled)
				{
					return ShellColors.Disabled;
				}
				return ShellColors.Text;
			}
			else
			{
				if (!fEnabled)
				{
					return SystemColors.GrayText;
				}
				return SystemColors.ControlText;
			}
		}

		static Color MakeArrowColor(ToolStripSplitDropDownButtonSB sdButton)
		{
			return ToolStripRendererHelper.MakeArrowColor(sdButton.Enabled && sdButton.DropDownButtonEnabled);
		}

		public static ArrowDirection MakeArrowDirection(bool fVertical)
		{
			if (!fVertical)
			{
				return ArrowDirection.Down;
			}
			if (!QEnvironment.RightToLeft)
			{
				return ArrowDirection.Right;
			}
			return ArrowDirection.Left;
		}

		static VisualStyleRenderer VisualStyleRenderer
		{
			get
			{
				if (Application.RenderWithVisualStyles)
				{
					if (ToolStripRendererHelper.renderer == null && VisualStyleRenderer.IsElementDefined(VisualStyleElement.ToolBar.Button.Normal))
					{
						ToolStripRendererHelper.renderer = new VisualStyleRenderer(VisualStyleElement.ToolBar.Button.Normal);
					}
				}
				else
				{
					ToolStripRendererHelper.renderer = null;
				}
				return ToolStripRendererHelper.renderer;
			}
		}

		static ToolBarState GetSplitDropDownButtonToolBarState(ToolStripSplitDropDownButtonSB sdButton, bool dropDownButton)
		{
			if (!sdButton.Enabled)
			{
				return ToolBarState.Disabled;
			}
			if (dropDownButton)
			{
				if (!sdButton.DropDownButtonEnabled)
				{
					return ToolBarState.Disabled;
				}
				if (sdButton.DropDownButtonPressed || (sdButton.ButtonEnabled && sdButton.ButtonPressed))
				{
					return ToolBarState.Pressed;
				}
				if (sdButton.CurrentItemPart != ToolStripSplitDropDownButtonSB.ItemPart.None)
				{
					return ToolBarState.Hot;
				}
				if (sdButton.Selected)
				{
					return ToolBarState.Hot;
				}
				return ToolBarState.Normal;
			}
			else
			{
				if (sdButton.Checked)
				{
					return ToolBarState.Checked;
				}
				if (!sdButton.ButtonEnabled)
				{
					return ToolBarState.Disabled;
				}
				if (sdButton.ButtonPressed)
				{
					return ToolBarState.Pressed;
				}
				if (sdButton.CurrentItemPart != ToolStripSplitDropDownButtonSB.ItemPart.None || sdButton.DropDownButtonPressed)
				{
					return ToolBarState.Hot;
				}
				if (sdButton.Selected)
				{
					return ToolBarState.Hot;
				}
				return ToolBarState.Normal;
			}
		}

		static bool SplitDropDownButtonOverwrap(ToolBarState buttonState, ToolBarState dropDownButtonState)
		{
			switch (dropDownButtonState)
			{
			case ToolBarState.Normal:
			case ToolBarState.Disabled:
				return false;
			case ToolBarState.Hot:
			case ToolBarState.Pressed:
				return buttonState == ToolBarState.Hot || buttonState == ToolBarState.Pressed || buttonState == ToolBarState.Checked || buttonState == ToolBarState.HotChecked;
			default:
				return false;
			}
		}

		public static void DrawGrip(PaintEventArgs e, ToolStripControlHost controlHost, int width)
		{
			Rectangle bounds = new Rectangle(0, 1, width, controlHost.Height - 2);
			if (Graphic.IsVisualStyleEnabled)
			{
				new VisualStyleRenderer(VisualStyleElement.Rebar.Gripper.Normal).DrawBackground(e.Graphics, bounds);
			}
		}

		static ResourceCache<BmpCacheKey, Bitmap> imageCache = new ResourceCache<BmpCacheKey, Bitmap>(new Func<BmpCacheKey, Bitmap>(KeyResourceConverters.ToBitmap), true);

		static ResourceCache<ImageStripKey, ImageStrip> imageStripCache = new ResourceCache<ImageStripKey, ImageStrip>(new Func<ImageStripKey, ImageStrip>(KeyResourceConverters.ToImageStrip), true);

		[ThreadStatic]
		static VisualStyleRenderer renderer;
	}
}
