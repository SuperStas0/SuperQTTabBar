using System;
using System.ComponentModel;

namespace QTTabBarLib
{
	sealed class PluginOptionEventArgs : CancelEventArgs
	{
		public PluginOptionEventArgs(PluginViewItem pvi)
		{
			this.pvi = pvi;
		}

		public PluginViewItem PluginViewItem
		{
			get
			{
				return this.pvi;
			}
		}

		public bool HasOption { get; set; }

		PluginViewItem pvi;
	}
}
