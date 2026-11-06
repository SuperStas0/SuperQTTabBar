using System;

namespace QTTabBarLib
{
	[Serializable]
	struct PluginKey
	{
		public PluginKey(string pluginID, int[] keys)
		{
			this.PluginID = pluginID;
			this.Keys = keys;
		}

		public string PluginID;

		public int[] Keys;
	}
}
