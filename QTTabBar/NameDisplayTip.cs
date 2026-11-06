using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class NameDisplayTip : DpiAwareForm
	{
		public NameDisplayTip()
		{
			this.InitializeComponent();
			this.Font = SystemFonts.IconTitleFont;
			base.SetStyle(ControlStyles.ResizeRedraw, true);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			int num = QEnvironment.LaterThan7 ? 0 : 1;
			TextRenderer.DrawText(e.Graphics, base.Name, this.Font, new Rectangle(2, num, base.Width, base.Height - num), QEnvironment.InNightMode ? ShellColors.Text : this.ForeColor, NameDisplayTip.TextFormatFlags);
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			if (QEnvironment.InNightMode)
			{
				using (Pen pen = new Pen(ShellColors.Border))
				{
					using (SolidBrush solidBrush = new SolidBrush(ShellColors.Default))
					{
						Graphic.DrawRectangleWithBorder(e.Graphics, solidBrush, pen, base.Size);
						return;
					}
				}
			}
			if (Graphic.IsVisualStyleEnabled)
			{
				try
				{
					new VisualStyleRenderer(VisualStyleElement.ToolTip.Standard.Normal).DrawBackground(e.Graphics, new Rectangle(0, 0, base.Width, base.Height));
					return;
				}
				catch
				{
					return;
				}
			}
			Graphic.DrawRectangleWithBorder(e.Graphics, SystemBrushes.Info, SystemPens.InfoText, base.Size);
		}

		protected override void OnShown(EventArgs e)
		{
			PInvoke.SetWindowLongPtr(base.Handle, GWL.EXSTYLE, PInvoke.Ptr_OP_OR(PInvoke.GetWindowLongPtr(base.Handle, GWL.EXSTYLE), 524320));
			base.OnShown(e);
		}

		protected override void OnDpiChanged(DpiChangedEventArgs e)
		{
			using (Font iconTitleFont = SystemFonts.IconTitleFont)
			{
				this.Font = new Font(iconTitleFont.FontFamily, iconTitleFont.SizeInPoints * (float)e.NewDpi / (float)DpiManager.DefaultDpi);
			}
		}

		protected override float AbsoluteFontSize
		{
			get
			{
				float sizeInPoints;
				using (Font iconTitleFont = SystemFonts.IconTitleFont)
				{
					sizeInPoints = iconTitleFont.SizeInPoints;
				}
				return sizeInPoints;
			}
		}

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}

		public void Show(string str, Rectangle rct, int width)
		{
			base.Name = str;
			PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
			base.Bounds = new Rectangle(rct.X, rct.Y, width, rct.Height);
			this.Refresh();
			base.Show();
		}

		public void HideTip()
		{
			base.Hide();
		}

		public static TextFormatFlags TextFormatFlags
		{
			get
			{
				return TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
			}
		}
	}
}
