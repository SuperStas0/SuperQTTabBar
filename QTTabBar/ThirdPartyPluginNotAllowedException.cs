using System;

namespace QTTabBarLib
{
	sealed class ThirdPartyPluginNotAllowedException : Exception
	{
		public ThirdPartyPluginNotAllowedException(string path) : base("Loading thirdparty plugin is not allowed. \r\n" + path)
		{
		}
	}
}
