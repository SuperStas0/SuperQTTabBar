using System;
using System.Collections.Generic;
using System.Linq;

namespace QTTabBarLib
{
	sealed class CommandButtonMenuFactory : PopupMenuFactory
	{
		public CommandButtonMenuFactory(CommandButtonInfo cbi, IList<PopupMenuNode> nodes = null)
		{
			IList<PopupMenuNode> items = nodes;
			if (nodes == null)
			{
				items = (from pmc in CommandButtonMenuFactory.MakeDefaultMenuItems(cbi)
				select new PopupMenuNode(pmc)).ToList<PopupMenuNode>();
			}
			this.popupMenu = new CommandButtonPopupMenu(cbi, items);
		}

		public override PopupMenu Create()
		{
			return this.popupMenu;
		}

		static IEnumerable<PopupMenuCommand> MakeDefaultMenuItems(CommandButtonInfo cbi)
		{
			switch (cbi.Type)
			{
			default:
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.RenameItem,
					PopupMenuCommand.ToggleTextLabel,
					PopupMenuCommand.Separator,
					PopupMenuCommand.SetIcon,
					PopupMenuCommand.RemoveIcon,
					PopupMenuCommand.Separator,
					PopupMenuCommand.EditThis,
					PopupMenuCommand.ExportThis,
					PopupMenuCommand.Separator,
					PopupMenuCommand.RemoveThis
				};
			case CommandType.ScriptingCommand:
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.Execute,
					PopupMenuCommand.Separator,
					PopupMenuCommand.RenameItem,
					PopupMenuCommand.ToggleTextLabel,
					PopupMenuCommand.Separator,
					PopupMenuCommand.SetIcon,
					PopupMenuCommand.RemoveIcon,
					PopupMenuCommand.Separator,
					PopupMenuCommand.EditThis,
					PopupMenuCommand.ExportThis,
					PopupMenuCommand.Separator,
					PopupMenuCommand.RemoveThis
				};
			case CommandType.PlugIn:
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.RenameItem,
					PopupMenuCommand.ToggleTextLabel,
					PopupMenuCommand.Separator,
					PopupMenuCommand.SetIcon,
					PopupMenuCommand.RemoveIcon,
					PopupMenuCommand.Separator,
					PopupMenuCommand.EditThis,
					PopupMenuCommand.ExportThis,
					PopupMenuCommand.Separator,
					PopupMenuCommand.RemoveThis
				};
			case CommandType.File:
				if (cbi.IsFolder)
				{
					return new PopupMenuCommand[]
					{
						PopupMenuCommand.OpenInPlace,
						PopupMenuCommand.OpenBackground,
						PopupMenuCommand.OpenNewWindow,
						PopupMenuCommand.OpenParent,
						PopupMenuCommand.Separator,
						PopupMenuCommand.RenameItem,
						PopupMenuCommand.ToggleTextLabel,
						PopupMenuCommand.Separator,
						PopupMenuCommand.SetIcon,
						PopupMenuCommand.RemoveIcon,
						PopupMenuCommand.Separator,
						PopupMenuCommand.EditThis,
						PopupMenuCommand.ExportThis,
						PopupMenuCommand.Separator,
						PopupMenuCommand.ShellContextMenuItemsInSubItem,
						PopupMenuCommand.Separator,
						PopupMenuCommand.RemoveThis
					};
				}
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.OpenParent,
					PopupMenuCommand.Separator,
					PopupMenuCommand.RenameItem,
					PopupMenuCommand.ToggleTextLabel,
					PopupMenuCommand.Separator,
					PopupMenuCommand.SetIcon,
					PopupMenuCommand.RemoveIcon,
					PopupMenuCommand.Separator,
					PopupMenuCommand.EditThis,
					PopupMenuCommand.ExportThis,
					PopupMenuCommand.Separator,
					PopupMenuCommand.ShellContextMenuItemsInSubItem,
					PopupMenuCommand.Separator,
					PopupMenuCommand.RemoveThis
				};
			case CommandType.Group:
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.OpenNewWindow,
					PopupMenuCommand.OpenBackground,
					PopupMenuCommand.Separator,
					PopupMenuCommand.RenameItem,
					PopupMenuCommand.ToggleTextLabel,
					PopupMenuCommand.Separator,
					PopupMenuCommand.SetIcon,
					PopupMenuCommand.RemoveIcon,
					PopupMenuCommand.Separator,
					PopupMenuCommand.EditThis,
					PopupMenuCommand.ExportThis,
					PopupMenuCommand.Separator,
					PopupMenuCommand.GroupSubItems,
					PopupMenuCommand.Separator,
					PopupMenuCommand.RemoveThis
				};
			}
		}

		CommandButtonPopupMenu popupMenu;
	}
}
