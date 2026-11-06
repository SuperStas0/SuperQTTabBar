using System;

namespace QTTabBarLib
{
	interface IFileReadReporter
	{
		void Progress(int n, int option = 0);

		long FileSize { get; set; }
	}
}
