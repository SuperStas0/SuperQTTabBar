using System;
using System.Drawing;
using System.IO;

namespace QTTabBarLib
{
	sealed class PreviewDataItem : IDisposable
	{
		public PreviewDataItem(Bitmap bmp, MemoryStream memoryStream, long fileSize, string path, Size naturalSize, Size actualSize, bool fFullSize, ExifOrientaion orientation = ExifOrientaion.Horizontal)
		{
			this.Bitmap = bmp;
			this.ms = memoryStream;
			this.Path = path;
			this.NaturalSize = naturalSize;
			this.FullSize = fFullSize;
			this.FileSize = fileSize;
			this.Orientation = orientation;
			this.DataSize = ((memoryStream != null) ? memoryStream.Length : 0L) + (long)(fFullSize ? (naturalSize.Width * naturalSize.Height * 3) : (actualSize.Width * actualSize.Height * 3));
		}

		public bool Enormous { get; set; }

		public void Dispose()
		{
			if (!this.disposed)
			{
				try
				{
					if (this.Bitmap != null)
					{
						this.Bitmap.Dispose();
						this.Bitmap = null;
					}
					if (this.ms != null)
					{
						this.ms.Dispose();
						this.ms = null;
					}
				}
				catch (Exception)
				{
				}
				finally
				{
					this.disposed = true;
				}
			}
		}

		public Bitmap Bitmap;

		MemoryStream ms;

		public long FileSize;

		public long DataSize;

		public string Path;

		public DateTime ModifiedDate;

		public Size NaturalSize;

		public string TooltipText;

		public bool Thumbnail;

		public bool Compressed;

		public bool FullSize;

		public ExifOrientaion Orientation;

		const int BYTESPERPIXEL = 3;

		bool disposed;
	}
}
