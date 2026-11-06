using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class PathLabel : Label
	{
		public PathLabel()
		{
			base.AutoEllipsis = true;
			base.AutoSize = false;
		}

		[Browsable(false)]
		public override bool AutoSize
		{
			get
			{
				return false;
			}
			set
			{
				base.AutoSize = false;
			}
		}

		[Browsable(false)]
		public new bool AutoEllipsis
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		[Browsable(false)]
		[DefaultValue(false)]
		public new bool UseMnemonic
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			TextFormatFlags textFormatFlags = TextFormatFlags.NoPrefix | TextFormatFlags.PathEllipsis;
			ContentAlignment textAlign = this.TextAlign;
			if (textAlign <= ContentAlignment.MiddleCenter)
			{
				switch (textAlign)
				{
				case ContentAlignment.TopLeft:
					textFormatFlags |= TextFormatFlags.Default;
					break;
				case ContentAlignment.TopCenter:
					textFormatFlags |= TextFormatFlags.HorizontalCenter;
					break;
				case (ContentAlignment)3:
					break;
				case ContentAlignment.TopRight:
					textFormatFlags |= TextFormatFlags.Right;
					break;
				default:
					if (textAlign != ContentAlignment.MiddleLeft)
					{
						if (textAlign == ContentAlignment.MiddleCenter)
						{
							textFormatFlags |= (TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
						}
					}
					else
					{
						textFormatFlags |= TextFormatFlags.VerticalCenter;
					}
					break;
				}
			}
			else if (textAlign <= ContentAlignment.BottomLeft)
			{
				if (textAlign != ContentAlignment.MiddleRight)
				{
					if (textAlign == ContentAlignment.BottomLeft)
					{
						textFormatFlags |= TextFormatFlags.Bottom;
					}
				}
				else
				{
					textFormatFlags |= (TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
				}
			}
			else if (textAlign != ContentAlignment.BottomCenter)
			{
				if (textAlign == ContentAlignment.BottomRight)
				{
					textFormatFlags |= (TextFormatFlags.Bottom | TextFormatFlags.Right);
				}
			}
			else
			{
				textFormatFlags |= (TextFormatFlags.Bottom | TextFormatFlags.HorizontalCenter);
			}
			Size size = TextRenderer.MeasureText(e.Graphics, this.Text, this.Font, new Size(65536, base.Height), textFormatFlags);
			ReflectionUtil.SetShowToolTip(this, base.ClientRectangle.Width < size.Width || base.ClientRectangle.Height < size.Height);
			TextRenderer.DrawText(e.Graphics, this.Text, this.Font, base.ClientRectangle, this.ForeColor, this.BackColor, textFormatFlags);
		}
	}
}
