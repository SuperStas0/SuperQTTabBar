using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace QTTabBarLib
{
	sealed class ImageStrip : IDisposable
	{
		public ImageStrip(Bitmap bmpSource, int size, float factor, Color colorTransparent)
		{
			this.size = new Size(size, size);
			this.colorTransparent = colorTransparent;
			this.AddStripHorizontal(bmpSource, factor);
		}

		public ImageStrip(Bitmap bmpSource, Size size, bool fVertical = true)
		{
			this.size = size;
			if (fVertical)
			{
				this.AddStripCoreVertical(bmpSource);
				return;
			}
			this.AddStripCoreHorizontal(bmpSource);
		}

		public ImageStrip(IEnumerable<Bitmap> bmps, int size)
		{
			this.size = new Size(size, size);
			foreach (Bitmap imgSource in bmps)
			{
				this.lstImages.Add(Graphic.CreateScaledBitmap(imgSource, size, size, InterpolationMode.HighQualityBicubic));
			}
		}

		void AddStripHorizontal(Bitmap bmpSource, float factor)
		{
			if (factor != 1f)
			{
				if (this.interpolationMode == InterpolationMode.NearestNeighbor)
				{
					using (Bitmap bitmap = Graphic.CreateScaledBitmap(bmpSource, (int)((float)bmpSource.Width * factor), (int)((float)bmpSource.Height * factor), InterpolationMode.NearestNeighbor))
					{
						this.AddStripCoreHorizontal(bitmap);
						return;
					}
				}
				using (Bitmap bitmap2 = new Bitmap(bmpSource, (int)((float)bmpSource.Width * factor), (int)((float)bmpSource.Height * factor)))
				{
					this.AddStripCoreHorizontal(bitmap2);
					return;
				}
			}
			this.AddStripCoreHorizontal(bmpSource);
		}

		void AddStripCoreHorizontal(Bitmap bmp)
		{
			int num = bmp.Width;
			if (num % this.size.Width != 0 || bmp.Height != this.size.Height)
			{
				string str = "input image size is invalid. bmp size is: ";
				string str2 = bmp.Size.ToString();
				string str3 = ", wanted size is :";
				Size size = this.size;
				throw new ArgumentException(str + str2 + str3 + size.ToString());
			}
			Rectangle rect = new Rectangle(Point.Empty, this.size);
			while (num - this.size.Width >= 0)
			{
				Bitmap bitmap = bmp.Clone(rect, PixelFormat.Format32bppArgb);
				if (this.colorTransparent != Color.Empty)
				{
					bitmap.MakeTransparent(this.colorTransparent);
				}
				this.lstImages.Add(bitmap);
				num -= this.size.Width;
				rect.X += this.size.Width;
			}
		}

		void AddStripCoreVertical(Bitmap bmp)
		{
			int num = bmp.Height;
			if (num % this.size.Height != 0 || bmp.Width != this.size.Width)
			{
				string str = "input image size is invalid. bmp size is: ";
				string str2 = bmp.Size.ToString();
				string str3 = ", wanted size is :";
				Size size = this.size;
				throw new ArgumentException(str + str2 + str3 + size.ToString());
			}
			Rectangle rect = new Rectangle(Point.Empty, this.size);
			while (num - this.size.Height >= 0)
			{
				Bitmap bitmap = bmp.Clone(rect, PixelFormat.Format32bppArgb);
				if (this.colorTransparent != Color.Empty)
				{
					bitmap.MakeTransparent(this.colorTransparent);
				}
				this.lstImages.Add(bitmap);
				num -= this.size.Height;
				rect.Y += this.size.Height;
			}
		}

		public Bitmap this[int index]
		{
			get
			{
				return this.lstImages[index];
			}
		}

		public int Count
		{
			get
			{
				return this.lstImages.Count;
			}
		}

		public void Clear()
		{
			this.lstImages.ForEach(delegate(Bitmap b)
			{
				b.Dispose();
			});
			this.lstImages.Clear();
		}

		public void Dispose()
		{
			this.Clear();
		}

		List<Bitmap> lstImages = new List<Bitmap>();

		Color colorTransparent = Color.Empty;

		InterpolationMode interpolationMode = InterpolationMode.Bilinear;

		Size size;
	}
}
