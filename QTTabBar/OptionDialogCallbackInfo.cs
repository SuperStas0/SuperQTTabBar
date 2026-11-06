using System;

namespace QTTabBarLib
{
	sealed class OptionDialogCallbackInfo
	{
		public OptionDialogCallbackInfo(OptionCallbackKind callBackKind, string pluginID = null)
		{
			this.CallBackKind = callBackKind;
			this.PluginID = pluginID;
		}

		public bool LanguageFileChanged;

		public bool ReBarBackgroundColorChanged;

		public string PluginID;

		public OptionCallbackKind CallBackKind;
	}
}
