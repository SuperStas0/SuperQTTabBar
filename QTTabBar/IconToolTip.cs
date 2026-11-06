using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class IconToolTip : ToolTip
	{
		public IconToolTip(IContainer container, bool fRightToLeft) : base(container)
		{
			this.rtl = fRightToLeft;
		}

		public IconToolTip(bool fRightToLeft)
		{
			this.rtl = fRightToLeft;
		}

		public void SetIcon(Icon icon)
		{
			if (icon == null)
			{
				base.ToolTipIcon = ToolTipIcon.None;
				return;
			}
			IntPtr handle = icon.Handle;
			if (handle != IntPtr.Zero)
			{
				IntPtr toolTipHandle = ReflectionUtil.GetToolTipHandle(this);
				if (toolTipHandle != IntPtr.Zero)
				{
					IntPtr intPtr = Marshal.StringToCoTaskMemUni((!string.IsNullOrEmpty(base.ToolTipTitle)) ? base.ToolTipTitle : " ");
					PInvoke.SendMessage(toolTipHandle, 1057, handle, intPtr);
					PInvoke.SendMessage(toolTipHandle, 1053, IntPtr.Zero, IntPtr.Zero);
					Marshal.FreeCoTaskMem(intPtr);
				}
			}
		}

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				if (this.rtl)
				{
					createParams.ExStyle |= 4194304;
				}
				return createParams;
			}
		}

		public Size Measure(Graphics g, string text, float scaling)
		{
			Size size = default(Size);
			Size size2 = default(Size);
			if (!string.IsNullOrEmpty(base.ToolTipTitle))
			{
				using (Font font = new Font(SystemFonts.SmallCaptionFont, FontStyle.Bold))
				{
					size = TextRenderer.MeasureText(g, base.ToolTipTitle, font, new Size(1024, 512), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				using (Font smallCaptionFont = SystemFonts.SmallCaptionFont)
				{
					size2 = TextRenderer.MeasureText(g, text, smallCaptionFont, new Size(1024, 512), TextFormatFlags.NoPrefix);
				}
			}
			int num = Graphic.ScaleBy(scaling, 6);
			return new Size(Math.Max(size.Width, size2.Width) + num, size.Height + size2.Height + num);
		}

		bool rtl;
	}
}
