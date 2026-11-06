using System;

namespace QTTabBarLib
{
	sealed class TabPopupMenu
	{
		public static PopupMenuCommand[] DefaultItems
		{
			get
			{
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.Close,
					PopupMenuCommand.CloseRight,
					PopupMenuCommand.CloseLeft,
					PopupMenuCommand.CloseAllButThis,
					PopupMenuCommand.CloseAllTab,
					PopupMenuCommand.Separator,
					PopupMenuCommand.CloseGroup,
					PopupMenuCommand.CloseAllButThisGroup,
					PopupMenuCommand.OpenThisGroupInWindow,
					PopupMenuCommand.Separator,
					PopupMenuCommand.AddToGroup,
					PopupMenuCommand.CreateGroup,
					PopupMenuCommand.Separator,
					PopupMenuCommand.AddToLibrary,
					PopupMenuCommand.CreateLibrary,
					PopupMenuCommand.Separator,
					PopupMenuCommand.Lock,
					PopupMenuCommand.Clone,
					PopupMenuCommand.OpenThisTabInWindow,
					PopupMenuCommand.CopyPath,
					PopupMenuCommand.TabAlias,
					PopupMenuCommand.Separator,
					PopupMenuCommand.ActionsToView,
					PopupMenuCommand.EmptyRecycle,
					PopupMenuCommand.CutView,
					PopupMenuCommand.CopyView,
					PopupMenuCommand.PasteToView,
					PopupMenuCommand.PasteShortcut,
					PopupMenuCommand.DeleteView,
					PopupMenuCommand.RenameView,
					PopupMenuCommand.PropertiesOfView,
					PopupMenuCommand.Separator,
					PopupMenuCommand.TabHistoryMenu
				};
			}
		}

		public static PopupMenuCommand[] ActionsToViewItems
		{
			get
			{
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.SelectAll,
					PopupMenuCommand.InvertSelection,
					PopupMenuCommand.Separator,
					PopupMenuCommand.CreateLink,
					PopupMenuCommand.CopyToFolder,
					PopupMenuCommand.MoveToFolder,
					PopupMenuCommand.Separator,
					PopupMenuCommand.CopyToTab,
					PopupMenuCommand.MoveToTab,
					PopupMenuCommand.LinkToTab,
					PopupMenuCommand.Separator,
					PopupMenuCommand.CopyFromFolder,
					PopupMenuCommand.MoveFromFolder,
					PopupMenuCommand.LinkFromFolder,
					PopupMenuCommand.ExtendedRename
				};
			}
		}

		public bool IsDirty
		{
			get
			{
				return this.fDirty;
			}
			set
			{
				this.fDirty = value;
			}
		}

		bool fDirty = true;
	}
}
