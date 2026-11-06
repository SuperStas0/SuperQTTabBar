using System;

namespace QTTabBarLib
{
	[Flags]
	enum TokenReplacementResults
	{
		CurrentFolder = 1,
		File = 2,
		Folder = 4,
		Name = 8,
		Selection = 6,
		None = 0,
		Single = 16,
		Multiple = 32,
		WorkingDirectory = 256,
		Arguments = 512,
		Exact = 65536
	}
}
