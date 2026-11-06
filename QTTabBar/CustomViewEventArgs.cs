using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class CustomViewEventArgs : EventArgs
	{
		public CustomViewEventKind Kind { get; set; }

		public bool Handled { get; set; }

		public Message Message { get; set; }

		public bool IsControlPanel { get; set; }

		public bool Return { get; set; }
	}
}
