using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class DoubleBufferedListView : ListView
	{
		public DoubleBufferedListView()
		{
			this.DoubleBuffered = true;
		}
	}
}
