using System;
using System.Drawing;

namespace QTTabBarLib.Interop
{
	public struct POINT
	{
		public POINT(Point pnt)
		{
			this.x = pnt.X;
			this.y = pnt.Y;
		}

		public POINT(int x, int y)
		{
			this.x = x;
			this.y = y;
		}

		public Point ToPoint()
		{
			return new Point(this.x, this.y);
		}

		public int x;

		public int y;
	}
}
