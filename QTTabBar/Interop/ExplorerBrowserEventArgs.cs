using System;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	sealed class ExplorerBrowserEventArgs : EventArgs
	{
		public ExplorerBrowserEventArgs(ExplorerBrowserEventAction action)
		{
			this.Action = action;
		}

		public ExplorerBrowserEventAction Action { get; set; }

		public Message Message { get; set; }
	}
}
