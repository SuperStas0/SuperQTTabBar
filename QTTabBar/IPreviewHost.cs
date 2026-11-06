using System;
using System.Drawing;

namespace QTTabBarLib
{
	interface IPreviewHost
	{
		bool ResizableTo(Size contentSize);

		void ShowMe(Rectangle rct, IPreviewContent content);
	}
}
