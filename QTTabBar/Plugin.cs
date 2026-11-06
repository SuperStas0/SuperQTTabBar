using System;
using QTPlugin;

namespace QTTabBarLib
{
	sealed class Plugin
	{
		public Plugin(IPluginClient pluginClient, PluginInformation pluginInfo)
		{
			this.pluginClient = pluginClient;
			this.pluginInfo = pluginInfo;
			this.BackgroundButtonSupported = ((pluginInfo.PluginType == PluginType.Background && (pluginClient is IBarButton || pluginClient is IBarCustomItem)) || (pluginInfo.PluginType == PluginType.BackgroundMultiple && pluginClient is IBarMultipleCustomItems));
		}

		public void Close(EndCode code)
		{
			if (this.pluginClient != null)
			{
				try
				{
					this.pluginClient.Close(code);
				}
				catch (Exception ex)
				{
					PluginManager.HandlePluginException(ex, IntPtr.Zero, this.pluginInfo.Name, "Closing plugin.");
				}
				this.pluginClient = null;
			}
			this.pluginInfo = null;
		}

		public IPluginClient Instance
		{
			get
			{
				return this.pluginClient;
			}
		}

		public PluginInformation PluginInformation
		{
			get
			{
				return this.pluginInfo;
			}
		}

		public bool BackgroundButtonSupported { get; set; }

		IPluginClient pluginClient;

		PluginInformation pluginInfo;
	}
}
