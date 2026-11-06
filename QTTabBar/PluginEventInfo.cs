using System;
using System.Windows.Forms;
using QTPlugin;

namespace QTTabBarLib
{
	sealed class PluginEventInfo
	{
		public PluginEvents PluginEvents { get; set; }

		public int Index { get; set; }

		public byte[] IDL { get; set; }

		public string Path { get; set; }

		public ExplorerWindowActions ExplorerWindowActions { get; set; }

		public Keys Keys { get; set; }

		public bool Repeat { get; set; }

		public PluginEventInfo(PluginEvents pluginEvents, IPluginClient instance = null)
		{
			this.PluginEvents = pluginEvents;
			this.Instance = instance;
		}

		public PluginEventInfo(PluginEvents pluginEvents, int index, byte[] idl, string path)
		{
			this.PluginEvents = pluginEvents;
			this.Index = index;
			this.IDL = idl;
			this.Path = path;
		}

		public PluginEventInfo(PluginEvents pluginEvents, ExplorerWindowActions windowAction)
		{
			this.PluginEvents = pluginEvents;
			this.ExplorerWindowActions = windowAction;
		}

		public PluginEventInfo(PluginEvents pluginEvents, Keys keyData, int index, bool fRepeat, IPluginClient clientInstance)
		{
			this.PluginEvents = pluginEvents;
			this.Keys = keyData;
			this.Index = index;
			this.Repeat = fRepeat;
			this.Instance = clientInstance;
		}

		public IPluginClient Instance { get; set; }

		public TargetView TargetView { get; set; }
	}
}
