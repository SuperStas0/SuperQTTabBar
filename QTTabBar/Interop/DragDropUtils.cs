using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	static class DragDropUtils
	{
		public static bool OutOfSystemDragSize(Point pntStart, Point pntCurrent, float scaling = 0f)
		{
			if (scaling == 0f)
			{
				scaling = DpiManager.GetScalingFromPoint(pntStart);
			}
			int num = Graphic.ScaleBy(scaling, DragDropUtils.SystemDragSize.Width);
			int num2 = Graphic.ScaleBy(scaling, DragDropUtils.SystemDragSize.Height);
			pntStart.Offset(-num / 2, -num2 / 2);
			return !new Rectangle(pntStart, new Size(num, num2)).Contains(pntCurrent);
		}

		static Size SystemDragSize = SystemInformation.DragSize;
	}
}
