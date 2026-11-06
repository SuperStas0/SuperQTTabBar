using System;
using System.ComponentModel;

namespace QTTabBarLib.Interop
{
	sealed class ExplorerBrowserNavigationEventArgs : CancelEventArgs
	{
		public ExplorerBrowserNavigationEventArgs(ShellItem si, int hresult = 0, string url = null)
		{
			this.ShellItem = si;
			this.HRESULT = hresult;
			this.URL = url;
		}

		public ShellItem ShellItem { get; set; }

		public byte[] IDL { get; set; }

		public int HRESULT { get; set; }

		public string URL { get; set; }

		public object StatusCode { get; set; }
	}
}
