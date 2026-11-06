using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class CommandBarPopupMenu : PopupMenu
	{
		public CommandBarPopupMenu(CommandBarType barType, IList<PopupMenuNode> nodes)
		{
			this.BarType = barType;
			this.Items = (nodes ?? CommandBarPopupMenu.MakeDefaultItems(barType));
		}

		public override PopupMenuCommand Show(PopupMenuInfo info)
		{
			info.ContextMenuStrip.SuspendLayout();
			while (info.ContextMenuStrip.Items.Count > 0)
			{
				info.ContextMenuStrip.Items[0].Dispose();
			}
			foreach (PopupMenuNode node in this.Items)
			{
				info.ContextMenuStrip.Items.Add(this.makeMenuItem(node, info));
			}
			info.ContextMenuStrip.ResumeLayout();
			info.ContextMenuStrip.Show(info.Location);
			return PopupMenuCommand.EnteredMenuMode;
		}

		ToolStripItem makeMenuItem(PopupMenuNode node, PopupMenuInfo info)
		{
			PopupMenuCommand popupMenuCommand = node.PopupMenuCommand;
			CommandBarDelegateProvider commandBarDelegateProvider = (CommandBarDelegateProvider)info.DelegateProvider;
			string title = MenuTextTable.Get(popupMenuCommand);
			MenuGenre genre = MenuGenre.CommandBarContextMenu;
			switch (popupMenuCommand)
			{
			case PopupMenuCommand.CreateNewItem:
			case PopupMenuCommand.FreezeBar:
			case PopupMenuCommand.AddAllGroups:
			case PopupMenuCommand.AddFolderAndFile:
			case PopupMenuCommand.AddDrives:
			case PopupMenuCommand.AddSeparator:
			case PopupMenuCommand.AddPluginItem:
			case PopupMenuCommand.AddCommandVirtualFolder:
			case PopupMenuCommand.ToggleAllTextLabels:
			case PopupMenuCommand.ImageAboveText:
			case PopupMenuCommand.ImageBeforeText:
			case PopupMenuCommand.ImageSizeSmall:
			case PopupMenuCommand.ImageSizeSmall24:
			case PopupMenuCommand.ImageSizeSmall32:
			case PopupMenuCommand.ImageSizeMedium:
			case PopupMenuCommand.ImageSizeLarge:
			case PopupMenuCommand.ImageSizeExtraLarge:
			case PopupMenuCommand.AllowDragItems:
			case PopupMenuCommand.AllowDropToSibling:
				return new QMenuItem(popupMenuCommand, genre, title, null, null);
			case PopupMenuCommand.ExportThis:
			case PopupMenuCommand.OpenInNewTabDef:
			case PopupMenuCommand.OpenInNewTab2nd:
			case PopupMenuCommand.OpenInNewTab3rd:
			case PopupMenuCommand.Help:
			case PopupMenuCommand.ImageSizeJumbo:
				break;
			case PopupMenuCommand.Options:
				return new QMenuItem(popupMenuCommand, genre, title, StringResources.Global.Tooltip[6], "option");
			case PopupMenuCommand.CommadBarOptions:
				return new QMenuItem(popupMenuCommand, genre, title, StringResources.ButtonBar.Tooltip[30], "option");
			case PopupMenuCommand.LockToolBars:
				return new QMenuItem(popupMenuCommand, genre, title, StringResources.Global.Tooltip[1], null);
			case PopupMenuCommand.Toolbars:
			{
				QMenuItem qmi = new QMenuItem(popupMenuCommand, genre, title, StringResources.Global.Tooltip[0], null);
				qmi.DropDown = ContextMenuStripEx.Create(null, MenuUtility.CreateToolbarMenuItems(false, false));
				qmi.DropDown.SuspendLayout();
				qmi.DropDown.ImageList = Graphic.ImageList;
				qmi.DropDown.Opening += delegate(object s, CancelEventArgs e)
				{
					((ContextMenuStripEx)s).Alpha = Config.MenuOpacity;
					commandBarDelegateProvider.OnToolbarMenuOpening(qmi.DropDown.Items);
				};
				qmi.DropDown.ItemClicked += delegate(object s, ToolStripItemClickedEventArgs e)
				{
					commandBarDelegateProvider.OnToolbarMenuItemClicked(e.ClickedItem);
				};
				qmi.DropDown.ResumeLayout();
				return qmi;
			}
			case PopupMenuCommand.Autohide:
				return new QMenuItem(popupMenuCommand, genre, title, StringResources.Global.Tooltip[2], null);
			case PopupMenuCommand.KeyFinder:
				return new QMenuItem(popupMenuCommand, genre, title, StringResources.Global.Tooltip[4], "keyboard");
			case PopupMenuCommand.FolderOptions:
				return new QMenuItem(popupMenuCommand, genre, title, StringResources.Global.Tooltip[5], "folderopt");
			case PopupMenuCommand.AddGroupItem:
			{
				QMenuItem qmi = new QMenuItem(popupMenuCommand, genre, title, null, null);
				qmi.DropDown = new DropDownMenuEx(null, false, false, false);
				qmi.DropDown.SuspendLayout();
				qmi.DropDown.Items.Add(MenuUtility.CreateDummyItem(false));
				qmi.DropDown.Opening += delegate(object s, CancelEventArgs e)
				{
					((DropDownMenuEx)s).Alpha = Config.MenuOpacity;
					if (GroupManager.IsDirtyFor(qmi))
					{
						qmi.ClearAllDropDownItems();
						if (GroupManager.ItemCount > 0)
						{
							qmi.DropDown.SuspendLayout();
							qmi.Enabled = true;
							foreach (GroupItemInfo groupItemInfo in GroupManager.Items)
							{
								if (groupItemInfo.Items.Count != 0)
								{
									ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(groupItemInfo.Name);
									if (string.IsNullOrEmpty(groupItemInfo.IconResource))
									{
										toolStripMenuItem.ImageKey = Graphic.GetImageKey(groupItemInfo.EnsurePath(0), groupItemInfo.Items[0], null, null, Graphic.ImageList, false);
									}
									else
									{
										toolStripMenuItem.ImageKey = Graphic.EnsureImageKeyFromIconResource(groupItemInfo.IconResource, Graphic.ImageList);
									}
									qmi.DropDownItems.Add(toolStripMenuItem);
								}
							}
							qmi.DropDown.ResumeLayout();
							return;
						}
						qmi.Enabled = false;
					}
				};
				qmi.DropDownItemClicked += commandBarDelegateProvider.AddGroupItemClicked;
				qmi.DropDown.ImageList = Graphic.ImageList;
				qmi.DropDown.ResumeLayout();
				return qmi;
			}
			case PopupMenuCommand.AddAppLauncherItem:
			{
				QMenuItem qmi = new QMenuItem(popupMenuCommand, genre, title, null, null);
				qmi.DropDown = new DropDownMenuEx(null, false, false, false);
				qmi.DropDown.ResumeLayout();
				qmi.DropDown.Name = "Software\\Quizo\\QTTabBar\\AppLauncher";
				qmi.DropDown.Items.Add(MenuUtility.CreateDummyItem(false));
				qmi.DropDown.ItemClicked += commandBarDelegateProvider.AddAppLauncherItemClicked;
				qmi.DropDown.Opening += delegate(object s, CancelEventArgs e)
				{
					if (LauncherManager.IsDirtyFor(qmi))
					{
						qmi.DropDown.SuspendLayout();
						qmi.ClearAllDropDownItems();
						qmi.DropDown.Items.AddRange(MenuUtility.CreateAppLauncherItems(new EventPack(commandBarDelegateProvider.AddAppLauncherItemClicked), false).ToArray());
						qmi.DropDown.ResumeLayout();
					}
					((DropDownMenuEx)s).Alpha = Config.MenuOpacity;
				};
				qmi.DropDown.ImageList = Graphic.ImageList;
				qmi.DropDown.ResumeLayout();
				return qmi;
			}
			default:
				if (popupMenuCommand == PopupMenuCommand.Separator)
				{
					return new ToolStripSeparatorEx();
				}
				if (popupMenuCommand == PopupMenuCommand.SubMenu)
				{
					QMenuItem qmenuItem = new QMenuItem(popupMenuCommand, genre, node.DisplayText, node.StatusText, null);
					if (node.SubItems != null && node.SubItems.Count > 0)
					{
						qmenuItem.DropDown = ContextMenuStripEx.Create(null, from n in node.SubItems
						select this.makeMenuItem(n, info));
						qmenuItem.DropDown.SuspendLayout();
						qmenuItem.DropDown.ImageList = Graphic.ImageList;
						qmenuItem.DropDown.Opening += delegate(object s, CancelEventArgs e)
						{
							((ContextMenuStripEx)s).Alpha = Config.MenuOpacity;
						};
						qmenuItem.DropDown.ItemClicked += info.DelegateProvider.DefaultEvent;
						qmenuItem.DropDown.ResumeLayout();
					}
					return qmenuItem;
				}
				break;
			}
			return new QMenuItem(popupMenuCommand, genre, title, null, null)
			{
				Enabled = false
			};
		}

		static IList<PopupMenuNode> MakeDefaultItems(CommandBarType barType)
		{
			List<PopupMenuNode> list = new List<PopupMenuNode>();
			list.Add(new PopupMenuNode(StringResources.VersatileBar.Menu[0], null)
			{
				SubItems = 
				{
					new PopupMenuNode(PopupMenuCommand.CreateNewItem),
					new PopupMenuNode(PopupMenuCommand.Separator),
					new PopupMenuNode(PopupMenuCommand.AddGroupItem),
					new PopupMenuNode(PopupMenuCommand.AddAppLauncherItem),
					new PopupMenuNode(PopupMenuCommand.AddFolderAndFile),
					new PopupMenuNode(PopupMenuCommand.AddDrives),
					new PopupMenuNode(PopupMenuCommand.AddSeparator),
					new PopupMenuNode(PopupMenuCommand.AddPluginItem),
					new PopupMenuNode(PopupMenuCommand.AddCommandVirtualFolder)
				}
			});
			list.Add(new PopupMenuNode(PopupMenuCommand.Separator));
			list.Add(new PopupMenuNode(StringResources.VersatileBar.Menu[7], null)
			{
				SubItems = 
				{
					new PopupMenuNode(PopupMenuCommand.ToggleAllTextLabels),
					new PopupMenuNode(PopupMenuCommand.Separator),
					new PopupMenuNode(PopupMenuCommand.ImageAboveText),
					new PopupMenuNode(PopupMenuCommand.ImageBeforeText)
				}
			});
			list.Add(new PopupMenuNode(StringResources.VersatileBar.Menu[11], null)
			{
				SubItems = 
				{
					new PopupMenuNode(PopupMenuCommand.ImageSizeSmall),
					new PopupMenuNode(PopupMenuCommand.ImageSizeSmall24),
					new PopupMenuNode(PopupMenuCommand.ImageSizeSmall32),
					new PopupMenuNode(PopupMenuCommand.ImageSizeMedium),
					new PopupMenuNode(PopupMenuCommand.ImageSizeLarge),
					new PopupMenuNode(PopupMenuCommand.ImageSizeExtraLarge)
				}
			});
			list.Add(new PopupMenuNode(PopupMenuCommand.Separator));
			list.Add(new PopupMenuNode(PopupMenuCommand.Toolbars));
			if (barType != CommandBarType.Vertical)
			{
				list.Add(new PopupMenuNode(PopupMenuCommand.LockToolBars));
			}
			list.Add(new PopupMenuNode(PopupMenuCommand.Autohide));
			list.Add(new PopupMenuNode(PopupMenuCommand.FreezeBar));
			list.Add(new PopupMenuNode(PopupMenuCommand.Separator));
			list.Add(new PopupMenuNode(PopupMenuCommand.AllowDragItems));
			list.Add(new PopupMenuNode(PopupMenuCommand.AllowDropToSibling));
			list.Add(new PopupMenuNode(PopupMenuCommand.Separator));
			list.Add(new PopupMenuNode(PopupMenuCommand.Options));
			return list;
		}

		public static void OnOpening(ToolStripDropDown contextMenu, bool[] fCheckeds, string[] toolTipText)
		{
			CommandBarPopupMenu.SetChecked(contextMenu, CommandBarPopupMenu.pmcsChecked, fCheckeds);
			CommandBarPopupMenu.SetTooltipText(contextMenu, CommandBarPopupMenu.pmcsTooltip, toolTipText);
		}

		static void SetChecked(ToolStripDropDown contextMenu, PopupMenuCommand[] pmcs, bool[] fCheckeds)
		{
			foreach (object obj in contextMenu.Items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				QMenuItem qmi = toolStripItem as QMenuItem;
				if (qmi != null)
				{
					int num = Array.FindIndex<PopupMenuCommand>(pmcs, (PopupMenuCommand p) => p == qmi.PopupMenuCommand);
					if (num != -1)
					{
						if (fCheckeds[num] && CommandBarPopupMenu.CheckIsIndeterminate(qmi.PopupMenuCommand))
						{
							qmi.CheckState = CheckState.Indeterminate;
						}
						qmi.Checked = fCheckeds[num];
					}
					if (qmi.HasDropDownItems)
					{
						CommandBarPopupMenu.SetChecked(qmi.DropDown, pmcs, fCheckeds);
					}
				}
			}
		}

		static void SetTooltipText(ToolStripDropDown contextMenu, PopupMenuCommand[] pmcs, string[] tooltipTexts)
		{
			foreach (object obj in contextMenu.Items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				QMenuItem qmi = toolStripItem as QMenuItem;
				if (qmi != null)
				{
					int num = Array.FindIndex<PopupMenuCommand>(pmcs, (PopupMenuCommand p) => p == qmi.PopupMenuCommand);
					if (num != -1)
					{
						qmi.ToolTipText = tooltipTexts[num];
					}
					if (qmi.HasDropDownItems)
					{
						CommandBarPopupMenu.SetTooltipText(qmi.DropDown, pmcs, tooltipTexts);
					}
				}
			}
		}

		static bool CheckIsIndeterminate(PopupMenuCommand pmc)
		{
			return pmc == PopupMenuCommand.ImageAboveText || pmc == PopupMenuCommand.ImageBeforeText || pmc == PopupMenuCommand.ImageSizeExtraLarge || pmc == PopupMenuCommand.ImageSizeLarge || pmc == PopupMenuCommand.ImageSizeMedium || pmc == PopupMenuCommand.ImageSizeSmall32 || pmc == PopupMenuCommand.ImageSizeSmall24 || pmc == PopupMenuCommand.ImageSizeSmall;
		}

		CommandBarType BarType;

		IList<PopupMenuNode> Items;

		static PopupMenuCommand[] pmcsChecked = new PopupMenuCommand[]
		{
			PopupMenuCommand.LockToolBars,
			PopupMenuCommand.Autohide,
			PopupMenuCommand.FreezeBar,
			PopupMenuCommand.AllowDragItems,
			PopupMenuCommand.AllowDropToSibling,
			PopupMenuCommand.ImageAboveText,
			PopupMenuCommand.ImageBeforeText,
			PopupMenuCommand.ImageSizeSmall,
			PopupMenuCommand.ImageSizeSmall24,
			PopupMenuCommand.ImageSizeSmall32,
			PopupMenuCommand.ImageSizeMedium,
			PopupMenuCommand.ImageSizeLarge,
			PopupMenuCommand.ImageSizeExtraLarge
		};

		static PopupMenuCommand[] pmcsTooltip = new PopupMenuCommand[]
		{
			PopupMenuCommand.CommadBarOptions,
			PopupMenuCommand.KeyFinder,
			PopupMenuCommand.FolderOptions,
			PopupMenuCommand.Options
		};
	}
}
