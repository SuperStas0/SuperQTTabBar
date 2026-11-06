using System;
using System.Text.RegularExpressions;

namespace QTTabBarLib
{
	sealed class RegexProvider : IObjectWithRegex
	{
		public RegexProvider(PluginManager pluginManager)
		{
			this.pluginManager = pluginManager;
		}

		public Regex Regex(string input)
		{
			Regex result = null;
			if (this.pluginManager != null)
			{
				this.pluginManager.IFilterQueryRegex(input, out result);
			}
			return result;
		}

		PluginManager pluginManager;
	}
}
