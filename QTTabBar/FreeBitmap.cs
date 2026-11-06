using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace QTTabBarLib
{
	sealed class FreeBitmap : IDisposable
	{
		public FreeBitmap(string path)
		{
			try
			{
				this.fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
				this.bmp = (Bitmap)Image.FromStream(this.fs, false, false);
			}
			catch
			{
			}
		}

		public void Dispose()
		{
			if (this.bmp != null)
			{
				this.bmp.Dispose();
				this.bmp = null;
			}
			if (this.fs != null)
			{
				this.fs.Dispose();
				this.fs = null;
			}
		}

		public Size Size
		{
			get
			{
				if (this.bmp != null)
				{
					return this.bmp.Size;
				}
				return Size.Empty;
			}
		}

		public Bitmap Clone(Rectangle rct, PixelFormat pixelFormat = PixelFormat.Format32bppArgb)
		{
			try
			{
				if (this.bmp != null)
				{
					return this.bmp.Clone(rct, pixelFormat);
				}
			}
			catch
			{
			}
			return null;
		}

		public Bitmap Clone()
		{
			try
			{
				if (this.bmp != null)
				{
					return this.bmp.Clone(new Rectangle(Point.Empty, this.bmp.Size), PixelFormat.Format32bppArgb);
				}
			}
			catch
			{
			}
			return null;
		}

		FileStream fs;

		Bitmap bmp;
	}
}
