using System;
using System.Drawing;

namespace QTTabBarLib.Interop
{
	struct SHDRAGIMAGE
	{
		public Size sizeDragImage;

		public Point ptOffset;

		public IntPtr hbmpDragImage;

		public int crColorKey;
	}
}
