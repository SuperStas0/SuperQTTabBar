using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	[DefaultProperty("Active")]
	sealed class Switch : Control
	{
		public Switch()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			this.BackColor = Color.FromArgb(241, 245, 251);
			this.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
		}

		protected override Size DefaultSize
		{
			get
			{
				return new Size(142, 30);
			}
		}

		[DefaultValue(typeof(Color), "241, 245, 251")]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		[DefaultValue(false)]
		public bool Active
		{
			get
			{
				return this.fActive;
			}
			set
			{
				bool flag = this.fActive ^ value;
				this.fActive = value;
				if (flag)
				{
					base.Invalidate();
				}
			}
		}

		[DefaultValue(typeof(Image), "null")]
		public Image Image
		{
			get
			{
				return this.img;
			}
			set
			{
				this.img = value;
			}
		}

		public void SetImageWithoutOwning(Image img)
		{
			this.img = img;
		}

		[DefaultValue(typeof(ContentAlignment), "MiddleRight")]
		public ContentAlignment TextImageAlign
		{
			get
			{
				return this.textImageAlign;
			}
			set
			{
				this.textImageAlign = value;
			}
		}

		[DefaultValue(typeof(AnchorStyles), "Top, Left, Right")]
		public override AnchorStyles Anchor
		{
			get
			{
				return base.Anchor;
			}
			set
			{
				base.Anchor = value;
			}
		}

		public void PerformClick()
		{
			this.OnClick(EventArgs.Empty);
		}

		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(false)]
		public bool NewOption { get; set; }

		[DefaultValue(false)]
		public bool NoRestoreButton { get; set; }

		protected override void Dispose(bool disposing)
		{
			if (this.imageCache != null)
			{
				this.imageCache.Dispose();
				this.imageCache = null;
			}
			base.Dispose(disposing);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Color color = ColorTranslator.FromWin32(ViewColorManager.SetColorLuminosity(ViewColorManager.AccentColorCache.ColorRef, 0.8));
			Color color2 = ViewColorManager.AccentColorCache.Color;
			Color foreColor = SystemColors.ControlText;
			if (QEnvironment.InNightMode)
			{
				color = ShellColors.ViewSelection;
				color2 = ShellColors.Border;
				foreColor = ShellColors.Text;
			}
			if (this.fPressed || this.fActive)
			{
				using (SolidBrush solidBrush = new SolidBrush(color))
				{
					e.Graphics.FillRectangle(solidBrush, new Rectangle(0, 0, base.Width, base.Height));
				}
			}
			if (this.fPressed || this.fActive || this.fHot || this.Focused)
			{
				using (Pen pen = new Pen(color2))
				{
					e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, base.Width - 1, base.Height - 1));
				}
			}
			if (base.DesignMode)
			{
				e.Graphics.DrawRectangle(Pens.SkyBlue, new Rectangle(0, 0, base.Width - 1, base.Height - 1));
			}
			if (this.NewOption)
			{
				Bitmap bitmap = this.imageCache[BmpCacheKey.NewOption];
				e.Graphics.DrawImage(bitmap, new Rectangle(Graphic.ScaleBy(OptionDialog.WindowScaling, 32), 2, bitmap.Width, bitmap.Height));
			}
			TextFormatFlags textFormatFlags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
			int num = Graphic.ScaleBy(OptionDialog.WindowScaling, 8);
			if (this.textImageAlign == ContentAlignment.MiddleRight)
			{
				textFormatFlags |= TextFormatFlags.Right;
				TextRenderer.DrawText(e.Graphics, this.Text, this.Font, new Rectangle(0, 0, base.Width - num, base.Height), foreColor, textFormatFlags);
			}
			else
			{
				int num2 = Graphic.ScaleBy(OptionDialog.WindowScaling, (this.Image != null) ? 32 : base.Padding.Left);
				TextRenderer.DrawText(e.Graphics, this.Text, this.Font, new Rectangle(num2, 0, base.Width - num - num2, base.Height), foreColor, textFormatFlags);
			}
			try
			{
				if (this.Image != null)
				{
					Size size = Graphic.ScaleBy(OptionDialog.WindowScaling, this.Image.Size);
					e.Graphics.DrawImage(this.Image, new Rectangle(num, (base.Height - size.Height) / 2, size.Width, size.Height));
				}
			}
			catch
			{
			}
		}

		protected override void OnMouseEnter(EventArgs e)
		{
			this.fHot = true;
			base.Invalidate();
			base.OnMouseEnter(e);
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.Focus();
			this.fPressed = true;
			base.Invalidate();
			base.OnMouseDown(e);
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.fPressed = false;
			base.Invalidate();
			base.OnMouseUp(e);
			if (base.DesignMode)
			{
				this.OnClick(EventArgs.Empty);
			}
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			this.fHot = (this.fPressed = false);
			base.Invalidate();
			base.OnMouseLeave(e);
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Return)
			{
				this.PerformClick();
				return;
			}
			if (e.KeyCode == Keys.Home)
			{
				if (base.Parent != null)
				{
					base.Parent.Controls[0].Select();
					return;
				}
			}
			else if (e.KeyCode == Keys.End)
			{
				if (base.Parent != null && base.Parent.Controls.Count > 0)
				{
					base.Parent.Controls[base.Parent.Controls.Count - 1].Select();
					return;
				}
			}
			else if ((e.KeyData == (Keys.LButton | Keys.Back | Keys.Control) || e.KeyData == (Keys.LButton | Keys.Back | Keys.Shift | Keys.Control)) && base.Parent != null)
			{
				int num = base.Parent.Controls.IndexOf(this);
				if (-1 < num && num < base.Parent.Controls.Count)
				{
					if (e.KeyData.HasFlag(Keys.Shift))
					{
						if (num == 0)
						{
							num = base.Parent.Controls.Count - 1;
						}
						else
						{
							num--;
						}
					}
					else if (num == base.Parent.Controls.Count - 1)
					{
						num = 0;
					}
					else
					{
						num++;
					}
					if (-1 < num && num < base.Parent.Controls.Count)
					{
						Switch @switch = base.Parent.Controls[num] as Switch;
						if (@switch != null)
						{
							@switch.Focus();
							@switch.PerformClick();
						}
					}
				}
			}
		}

		protected override void OnGotFocus(EventArgs e)
		{
			base.Invalidate();
			base.OnGotFocus(e);
		}

		protected override void OnLostFocus(EventArgs e)
		{
			base.Invalidate();
			base.OnLostFocus(e);
		}

		protected override Padding DefaultMargin
		{
			get
			{
				return new Padding(6, 1, 6, 1);
			}
		}

		bool fPressed;

		bool fHot;

		bool fActive;

		ContentAlignment textImageAlign = ContentAlignment.MiddleRight;

		Image img;

		ResourceCache<BmpCacheKey, Bitmap> imageCache = new ResourceCache<BmpCacheKey, Bitmap>(new Func<BmpCacheKey, Bitmap>(KeyResourceConverters.ToBitmap), true);
	}
}
