using System;

namespace QTTabBarLib
{
	sealed class DirectoryMenuItem : QMenuItem
	{
		public DirectoryMenuItem(string text) : base(text, MenuTarget.Folder, MenuGenre.Application)
		{
		}
	}
}
