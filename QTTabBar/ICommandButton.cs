using System;
using QTPlugin;

namespace QTTabBarLib
{
	interface ICommandButton
	{
		CommandButtonInfo ButtonInfo { get; set; }

		IPluginClient PluginClient { get; set; }

		bool ContextMenued { get; set; }

		int FullTextWidth { get; set; }
	}
}
