using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	static class CompatibleViewDrawHelper
	{
		public static void DrawItemBackground(IntPtr hdc, Rectangle rct, int color, bool fRemoveEdge = false)
		{
			if (QEnvironment.RightToLeft)
			{
				Graphic.FillRectangleRTL(hdc, ColorTranslator.FromWin32(color), rct, true, fRemoveEdge);
				return;
			}
			using (Graphics graphics = Graphics.FromHdc(hdc))
			{
				using (SolidBrush solidBrush = new SolidBrush(ColorTranslator.FromWin32(color)))
				{
					if (fRemoveEdge)
					{
						Graphic.FillRectangleWithoutCorners(graphics, solidBrush, rct);
					}
					else
					{
						graphics.FillRectangle(solidBrush, rct);
					}
				}
			}
		}

		public static void DrawFocusRectangle(IntPtr hdc, Rectangle rct, bool fSelected = false)
		{
			if (!Config.Bool(Scts.NoOriginalFocusRectangle))
			{
				using (Graphics graphics = Graphics.FromHdc(hdc))
				{
					if (QEnvironment.RightToLeft || QEnvironment.LaterThan7)
					{
						rct.Height--;
						rct.Width--;
						Color color;
						if (QEnvironment.InNightMode)
						{
							color = ShellColors.ViewSelection;
						}
						else if (fSelected)
						{
							color = Color.FromArgb(136, 192, 238);
						}
						else
						{
							color = Color.FromArgb(153, 209, 255);
						}
						Graphic.DrawRectangleRTL(hdc, rct, color, QEnvironment.RightToLeft);
					}
					else
					{
						using (Bitmap focusRectangle = Resources_Image.focusRectangle7)
						{
							Graphic.DrawImageWithSizingMargin(focusRectangle, graphics, new Padding(3), rct);
						}
					}
				}
			}
		}

		const float factor_deepcolor = 0.9775f;

		public static Color GridLineColor = Color.FromArgb(20, 0, 113, 239);
	}
}
