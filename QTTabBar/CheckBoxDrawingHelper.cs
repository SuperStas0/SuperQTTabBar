using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace QTTabBarLib
{
	static class CheckBoxDrawingHelper
	{
		public static void Draw(Graphics g, Point glyphLocation, Rectangle textBounds, string checkBoxText, Font font, TextFormatFlags flags, Color colorFore, bool focused, CheckBoxState state)
		{
			Rectangle rectangle = new Rectangle(glyphLocation, CheckBoxDrawingHelper.GetGlyphSize(g, state));
			if (CheckBoxDrawingHelper.RenderWithVisualStyles)
			{
				CheckBoxDrawingHelper.InitializeRenderer((int)state);
				CheckBoxDrawingHelper.visualStyleRenderer.DrawBackground(g, rectangle);
			}
			else
			{
				ControlPaint.DrawCheckBox(g, rectangle, CheckBoxDrawingHelper.ConvertToButtonState(state));
			}
			TextRenderer.DrawText(g, checkBoxText, font, textBounds, colorFore, flags);
			if (focused)
			{
				ControlPaint.DrawFocusRectangle(g, textBounds);
			}
		}

		static Size GetGlyphSize(Graphics g, CheckBoxState state)
		{
			if (CheckBoxDrawingHelper.RenderWithVisualStyles)
			{
				CheckBoxDrawingHelper.InitializeRenderer((int)state);
				return CheckBoxDrawingHelper.visualStyleRenderer.GetPartSize(g, ThemeSizeType.Draw);
			}
			return new Size(13, 13);
		}

		static bool RenderWithVisualStyles
		{
			get
			{
				return Application.RenderWithVisualStyles;
			}
		}

		static void InitializeRenderer(int state)
		{
			if (CheckBoxDrawingHelper.visualStyleRenderer == null)
			{
				CheckBoxDrawingHelper.visualStyleRenderer = new VisualStyleRenderer(CheckBoxDrawingHelper.CheckBoxElement.ClassName, CheckBoxDrawingHelper.CheckBoxElement.Part, state);
				return;
			}
			CheckBoxDrawingHelper.visualStyleRenderer.SetParameters(CheckBoxDrawingHelper.CheckBoxElement.ClassName, CheckBoxDrawingHelper.CheckBoxElement.Part, state);
		}

		static ButtonState ConvertToButtonState(CheckBoxState state)
		{
			switch (state)
			{
			case CheckBoxState.UncheckedPressed:
				return ButtonState.Pushed;
			case CheckBoxState.UncheckedDisabled:
				return ButtonState.Inactive;
			case CheckBoxState.CheckedNormal:
			case CheckBoxState.CheckedHot:
				return ButtonState.Checked;
			case CheckBoxState.CheckedPressed:
				return ButtonState.Checked | ButtonState.Pushed;
			case CheckBoxState.CheckedDisabled:
				return ButtonState.Checked | ButtonState.Inactive;
			case CheckBoxState.MixedNormal:
			case CheckBoxState.MixedHot:
				return ButtonState.Checked;
			case CheckBoxState.MixedPressed:
				return ButtonState.Checked | ButtonState.Pushed;
			case CheckBoxState.MixedDisabled:
				return ButtonState.Checked | ButtonState.Inactive;
			default:
				return ButtonState.Normal;
			}
		}

		public static void Draw(Graphics g, Rectangle checkBoxBounds, Rectangle textBounds, Rectangle focusRectangle, string text, Font font, TextFormatFlags flags, Color colorFore, bool fChecked, bool fEnabled, bool fPressed, bool fHot, bool fEmphasized, bool fFocused, int dpi)
		{
			Size boxSize = CheckBoxDrawingHelper.getBoxSize(dpi);
			Size imgSize = CheckBoxDrawingHelper.getImgSize(dpi);
			Rectangle rect = new Rectangle(checkBoxBounds.X + (checkBoxBounds.Width - boxSize.Width) / 2, checkBoxBounds.Y + (checkBoxBounds.Height - boxSize.Height) / 2, boxSize.Width, boxSize.Height);
			Rectangle destRect = new Rectangle(checkBoxBounds.X + QMath.Round((float)(checkBoxBounds.Width - imgSize.Width) / 2f) + 2, checkBoxBounds.Y + QMath.Round((float)(checkBoxBounds.Height - imgSize.Height) / 2f) + 1, imgSize.Width, imgSize.Height);
			if (fEnabled)
			{
				using (SolidBrush solidBrush = new SolidBrush(SystemColors.Window))
				{
					g.FillRectangle(solidBrush, rect);
				}
				using (Pen pen = new Pen(SystemColors.ControlText))
				{
					g.DrawRectangle(pen, rect);
				}
				if (fChecked)
				{
					g.DrawImage(CheckBoxDrawingHelper.getCheck(dpi), destRect, new Rectangle(Point.Empty, imgSize), GraphicsUnit.Point);
				}
			}
			else
			{
				if (QEnvironment.InNightMode)
				{
					using (SolidBrush solidBrush2 = new SolidBrush(SystemColors.Window))
					{
						g.FillRectangle(solidBrush2, rect);
					}
				}
				using (Pen pen2 = new Pen(Color.Silver))
				{
					g.DrawRectangle(pen2, rect);
				}
				if (fChecked)
				{
					g.DrawImage(CheckBoxDrawingHelper.getCheck(dpi), destRect, new Rectangle(Point.Empty, imgSize), GraphicsUnit.Point);
				}
			}
			TextRenderer.DrawText(g, text, font, textBounds, fEnabled ? colorFore : SystemColors.GrayText, flags);
			if (fEmphasized)
			{
				Graphic.DrawWaveLine(g, Pens.Tomato, new Rectangle(textBounds.X, textBounds.Y, textBounds.Width, textBounds.Height - 6), 1f, 1.5f);
			}
			if (fFocused)
			{
				ControlPaint.DrawFocusRectangle(g, focusRectangle);
			}
		}

		static Bitmap getCheck(int dpi)
		{
			if (dpi <= 96)
			{
				return CheckBoxDrawingHelper.check96[0];
			}
			if (dpi <= 120)
			{
				return CheckBoxDrawingHelper.check120[0];
			}
			return CheckBoxDrawingHelper.check144[0];
		}

		static Size getImgSize(int dpi)
		{
			if (dpi <= 96)
			{
				return new Size(12, 11);
			}
			if (dpi <= 120)
			{
				return new Size(15, 14);
			}
			return new Size(19, 18);
		}

		static Size getBoxSize(int dpi)
		{
			if (dpi <= 96)
			{
				return new Size(13, 13);
			}
			if (dpi <= 120)
			{
				return new Size(16, 16);
			}
			return new Size(20, 20);
		}

		[ThreadStatic]
		static VisualStyleRenderer visualStyleRenderer;

		static readonly VisualStyleElement CheckBoxElement = VisualStyleElement.Button.CheckBox.UncheckedNormal;

		static ImageStrip check96 = new ImageStrip(Resources_Image.check96, new Size(12, 11), true);

		static ImageStrip check120 = new ImageStrip(Resources_Image.check120, new Size(15, 14), true);

		static ImageStrip check144 = new ImageStrip(Resources_Image.check144, new Size(19, 18), true);
	}
}
