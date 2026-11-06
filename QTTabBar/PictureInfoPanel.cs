using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class PictureInfoPanel : PictureBox
	{
		public PictureInfoPanel()
		{
			this.DoubleBuffered = true;
		}

		public string InfoText
		{
			get
			{
				return this.infoText;
			}
			set
			{
				this.infoText = value;
				base.Invalidate();
			}
		}

		protected override void OnPaint(PaintEventArgs pe)
		{
			pe.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			pe.Graphics.CompositingQuality = CompositingQuality.HighQuality;
			base.OnPaint(pe);
			Point point = new Point(0, base.Height - 15);
			if (!string.IsNullOrEmpty(this.InfoText))
			{
				TextFormatFlags textFormatFlags = TextFormatFlags.ExpandTabs | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl;
				Size size = TextRenderer.MeasureText(pe.Graphics, this.InfoText, this.Font, base.Size, textFormatFlags);
				Rectangle rct = new Rectangle(0, base.Height - size.Height, size.Width, size.Height);
				Graphic.DrawTextWithShadow(pe.Graphics, this.InfoText, this.Font, rct, Color.White, Color.Black, Color.Transparent, textFormatFlags);
				point.X += size.Width + 16;
			}
			if (this.Paused)
			{
				pe.Graphics.DrawImage(Resources_Image.mediaPause11Inv, point);
				point.X += 24;
			}
			if (this.Locked)
			{
				point.Y += 2;
				pe.Graphics.DrawImage(Resources_Image.mediaLock11, point);
			}
			if (this.Orientation != ExifOrientaion.Horizontal)
			{
				point.X += 24;
				pe.Graphics.DrawImage((this.Orientation == ExifOrientaion.Rotate90) ? this.bmpRotate90 : ((this.Orientation == ExifOrientaion.Rotate180) ? this.bmpRotate180 : this.bmpRotate270), new Rectangle(point.X, base.Height - 24, 24, 24));
			}
		}

		public void DisposeImage()
		{
			Image image = base.Image;
			base.Image = null;
			if (image != null)
			{
				image.Dispose();
			}
		}

		public bool Paused
		{
			get
			{
				return this.fPaused;
			}
			set
			{
				this.fPaused = value;
				base.Invalidate();
			}
		}

		public bool Locked
		{
			get
			{
				return this.fLocked;
			}
			set
			{
				this.fLocked = value;
				base.Invalidate();
			}
		}

		public ExifOrientaion Orientation { get; set; }

		string infoText;

		bool fPaused;

		bool fLocked;

		Bitmap bmpRotate90 = Resources_Image.rotate90;

		Bitmap bmpRotate270 = Resources_Image.rotate270;

		Bitmap bmpRotate180 = Resources_Image.rotate180;
	}
}
