using System;

namespace QTTabBarLib
{
	interface IObjectWithDpi
	{
		int Dpi { get; set; }

		float Scaling { get; }
	}
}
