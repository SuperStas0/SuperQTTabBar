using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	interface IOverlayImageRenderer
	{
		void NotifyOnPaint(Keys modifierKeys, DropDownMenuBase dropDownMenu);
	}
}
