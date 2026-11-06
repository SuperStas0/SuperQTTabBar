using System;

namespace QTTabBarLib
{
	interface IToolStripWithRenderingOptions
	{
		bool UsePrefix { get; set; }

		bool ExpandTabs { get; set; }
	}
}
