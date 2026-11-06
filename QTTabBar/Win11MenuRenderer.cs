using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	class Win11MenuRenderer : Win10MenuRenderer
	{
		protected override Color BackColor
		{
			get
			{
				if (QEnvironment.InNightMode)
				{
					return ShellColors.Light;
				}
				return Color.FromArgb(249, 249, 249);
			}
		}

		Color Border
		{
			get
			{
				if (QEnvironment.InNightMode)
				{
					return ShellColors.Border;
				}
				return Color.FromArgb(228, 228, 228);
			}
		}

		protected override Color Separator
		{
			get
			{
				if (QEnvironment.InNightMode)
				{
					return ShellColors.Border;
				}
				return base.Separator;
			}
		}

		protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
		{
			using (SolidBrush solidBrush = new SolidBrush(this.Border))
			{
				e.Graphics.FillRectangle(solidBrush, e.AffectedBounds);
			}
			using (SafeGDIHandle safeGDIHandle = new SafeGDIHandle(PInvoke.CreateRoundRectRgn(1, 1, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1, 14, 14)))
			{
				using (Region region = Region.FromHrgn(safeGDIHandle))
				{
					using (SolidBrush solidBrush2 = new SolidBrush(this.BackColor))
					{
						e.Graphics.FillRegion(solidBrush2, region);
					}
				}
			}
		}

		protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
		{
		}

		protected override int ArrowOSFactor
		{
			get
			{
				return 4;
			}
		}

		protected override int SelectionBackgroundOSFactor
		{
			get
			{
				return 4;
			}
		}

		public const int RoundEllipse = 14;
	}
}
