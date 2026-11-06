using System;
using System.Drawing;

namespace QTTabBarLib
{
	public sealed class DpiChangedEventArgs : EventArgs
	{
		public int OldDpi { get; set; }

		public int NewDpi { get; set; }

		public Rectangle NewBounds { get; set; }
	}
}
