using System;

namespace QTTabBarLib
{
	[Flags]
	enum FolderViewColorConditions
	{
		Folder = 1,
		File = 2,
		Drive = 4,
		Icon = 256,
		SmallIcon = 512,
		List = 1024,
		Details = 2048,
		Tile = 4096,
		Content = 8192,
		Odd = 65536,
		Even = 131072,
		FullPath = 1048576,
		PartialMatch = 4194304,
		FolderWindow = 16777216,
		Desktop = 33554432,
		SubfolderMenu = 67108864,
		TypeMask = 255,
		ViewMask = 65280,
		IndexMask = 983040,
		ParsingMask = 15728640,
		LocMask = 251658240
	}
}
