using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class DoubleBufferedListBox : ListBox
	{
		public DoubleBufferedListBox()
		{
			this.DoubleBuffered = true;
		}
	}
}
