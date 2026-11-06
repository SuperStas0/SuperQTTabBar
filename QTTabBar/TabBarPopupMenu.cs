using System;

namespace QTTabBarLib
{
	sealed class TabBarPopupMenu
	{
		public static PopupMenuCommand[] DefaultItems
		{
			get
			{
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.GroupMenu,
					PopupMenuCommand.RecentTabMenu,
					PopupMenuCommand.RecentFileMenu,
					PopupMenuCommand.LastActiveTab,
					PopupMenuCommand.Separator,
					PopupMenuCommand.BrowseFolder,
					PopupMenuCommand.CloseAllButActive,
					PopupMenuCommand.CloseWindow,
					PopupMenuCommand.Merge,
					PopupMenuCommand.RestoreTabs,
					PopupMenuCommand.LastClosedTab,
					PopupMenuCommand.TabArrangeMenu,
					PopupMenuCommand.Separator,
					PopupMenuCommand.Sync,
					PopupMenuCommand.Separator,
					PopupMenuCommand.Toolbars,
					PopupMenuCommand.LockToolBars,
					PopupMenuCommand.Autohide,
					PopupMenuCommand.StayAboveDefView,
					PopupMenuCommand.Separator,
					PopupMenuCommand.KeyFinder,
					PopupMenuCommand.ExtendedRename,
					PopupMenuCommand.FolderOptions,
					PopupMenuCommand.Options,
					PopupMenuCommand.Help
				};
			}
		}
	}
}
