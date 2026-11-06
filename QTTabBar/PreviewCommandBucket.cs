using System;
using System.Drawing;

namespace QTTabBarLib
{
	sealed class PreviewCommandBucket
	{
		public PreviewCommandBucket(string path, Point pnt, Point pntAnchor, Rectangle rct, PreviewOptions options, PreviewWindowBucket windows)
		{
			this.Path = path;
			this.Point = pnt;
			this.AnchorPoint = pntAnchor;
			this.Rectangle = rct;
			this.PreviewOptions = options;
			this.Windows = windows;
		}

		public PreviewCommandBucket(bool bl)
		{
			this.Bool = bl;
		}

		public PreviewCommandBucket(int i, bool bl = false)
		{
			this.Int = i;
			this.Bool = bl;
		}

		public PreviewCommandBucket(PreviewCommandTarget target)
		{
			this.Target = target;
		}

		public PreviewCommandBucket(PreviewSource source)
		{
			this.Source = source;
		}

		public string Path { get; set; }

		public Point Point { get; set; }

		public Point AnchorPoint { get; set; }

		public Rectangle Rectangle { get; set; }

		public PreviewWindowBucket Windows { get; set; }

		public PreviewOptions PreviewOptions { get; set; }

		public bool Bool { get; set; }

		public int Int { get; set; }

		public PreviewCommandTarget Target { get; set; }

		public PreviewSource Source { get; set; }
	}
}
