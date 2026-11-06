using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class MenuUtility
	{
		public static QMenuItem CreateMenuItem(LogData log, MenuItemArguments mia)
		{
			mia.Path = log.EnsurePath();
			QMenuItem qmenuItem = new QMenuItem(PathString.MakeDisplayText(mia.Path, log.IDL, Config.MaxMenuChar, true), mia);
			qmenuItem.IDL = log.IDL;
			qmenuItem.ToolTipText = (qmenuItem.Details = PathString.MakeTooltipText(mia.Path, log.IDL));
			if (mia.Genre == MenuGenre.RecentlyClosedTab && log.DateTime.Ticks != 0L)
			{
				QMenuItem qmenuItem2 = qmenuItem;
				qmenuItem2.ToolTipText = qmenuItem2.ToolTipText + "\n" + MenuUtility.MakeTimeStampString(log.DateTime);
			}
			if (mia.Genre == MenuGenre.Navigation && mia.IsBack && mia.Index == 0)
			{
				qmenuItem.ImageKey = "current";
			}
			else
			{
				qmenuItem.SetImageReservationKey(log.Path, null);
			}
			return qmenuItem;
		}

		static string MakeTimeStampString(DateTime dt)
		{
			return dt.ToShortDateString() + ", " + dt.ToShortTimeString();
		}

		public static void ExitMenuMode()
		{
			ReflectionUtil.ExitMenuMode();
		}

		public static bool InMenuMode
		{
			get
			{
				return ReflectionUtil.InMenuMode;
			}
		}

		public static bool Visible
		{
			get
			{
				return MenuUtility.InMenuLoop || MenuUtility.InMenuMode;
			}
		}

		static void MakeTitlesUnique(List<ToolStripItem> lstQmi)
		{
			char[] separator = new char[]
			{
				'\\'
			};
			string str = " @ ";
			Dictionary<string, List<QMenuItem>> dictionary = new Dictionary<string, List<QMenuItem>>();
			foreach (ToolStripItem toolStripItem in lstQmi)
			{
				QMenuItem qmenuItem = toolStripItem as QMenuItem;
				if (qmenuItem != null && !PathString.IsNamespace(qmenuItem.Path))
				{
					if (dictionary.ContainsKey(qmenuItem.Text))
					{
						dictionary[qmenuItem.Text].Add(qmenuItem);
					}
					else
					{
						List<QMenuItem> list = new List<QMenuItem>();
						list.Add(qmenuItem);
						dictionary[qmenuItem.Text] = list;
					}
				}
			}
			foreach (string key in dictionary.Keys)
			{
				List<QMenuItem> list2 = dictionary[key];
				if (list2.Count > 1)
				{
					bool flag = true;
					for (int i = 1; i < list2.Count; i++)
					{
						if (!string.Equals(list2[i].Path, list2[0].Path, StringComparison.OrdinalIgnoreCase))
						{
							flag = false;
							break;
						}
					}
					if (!flag)
					{
						foreach (QMenuItem qmenuItem2 in list2)
						{
							string text = string.Empty;
							string[] array = qmenuItem2.Path.Split(separator);
							if (array.Length > 1)
							{
								for (int j = array.Length - 2; j > -1; j--)
								{
									text = array[j];
									bool flag2 = false;
									foreach (QMenuItem qmenuItem3 in list2)
									{
										if (qmenuItem3 != qmenuItem2 && !string.Equals(qmenuItem3.Path, qmenuItem2.Path, StringComparison.OrdinalIgnoreCase))
										{
											string[] array2 = qmenuItem3.Path.Split(separator);
											if (array2.Length > 1)
											{
												for (int k = array2.Length - 2; k > -1; k--)
												{
													if (text == array2[k] && array.Length - j == array2.Length - k)
													{
														flag2 = true;
														text = string.Empty;
														break;
													}
												}
											}
											if (flag2)
											{
												break;
											}
										}
									}
									if (!flag2)
									{
										break;
									}
								}
							}
							if (text.Length > 0)
							{
								if (text.Length == 2 && text[1] == ':')
								{
									text += "\\";
								}
								QMenuItem qmenuItem4 = qmenuItem2;
								qmenuItem4.Text = qmenuItem4.Text + str + text;
							}
							else
							{
								QMenuItem qmenuItem5 = qmenuItem2;
								qmenuItem5.Text = qmenuItem5.Text + str + qmenuItem2.Path;
							}
						}
					}
				}
			}
		}

		public static ToolStripMenuItem CreateDummyItem(bool fSubItem = false)
		{
			return new ToolStripMenuItem(fSubItem ? StringResources.ButtonBar.Menu[14] : "dummy")
			{
				Tag = MenuUtility.DummyObject,
				Enabled = !fSubItem
			};
		}

		public static string RemoveAmps(string str)
		{
			string[] array = str.Split(new string[]
			{
				"&&"
			}, StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				array[0] = array[0].Replace("&", string.Empty);
			}
			return string.Join("&", array);
		}

		public static PopupMenuCommand[] MakePopupMenuCommandForMenuItem(QMenuItem qmi, bool fDesktop = false)
		{
			switch (qmi.Genre)
			{
			case MenuGenre.RecentlyClosedTab:
			case MenuGenre.GroupSubItem:
				if (!fDesktop)
				{
					return new PopupMenuCommand[]
					{
						PopupMenuCommand.Separator,
						PopupMenuCommand.RemoveThis,
						PopupMenuCommand.OpenParent,
						PopupMenuCommand.OpenInPlace,
						PopupMenuCommand.OpenInNewTab2nd,
						PopupMenuCommand.OpenInNewTab3rd
					};
				}
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.Separator,
					PopupMenuCommand.RemoveThis,
					PopupMenuCommand.OpenParent,
					PopupMenuCommand.OpenInPlace
				};
			case MenuGenre.Application:
				if (qmi.MenuItemArguments != null && !string.IsNullOrEmpty(qmi.MenuItemArguments.IconResource))
				{
					return new PopupMenuCommand[]
					{
						PopupMenuCommand.Separator,
						PopupMenuCommand.RemoveThis,
						PopupMenuCommand.OpenParent,
						PopupMenuCommand.RenameItem,
						PopupMenuCommand.SetIcon,
						PopupMenuCommand.RemoveIcon
					};
				}
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.Separator,
					PopupMenuCommand.RemoveThis,
					PopupMenuCommand.OpenParent,
					PopupMenuCommand.RenameItem,
					PopupMenuCommand.SetIcon,
					PopupMenuCommand.RemoveIconDisabled
				};
			case MenuGenre.SubDirTip:
			case MenuGenre.SubDirTip_QTG:
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.Separator,
					PopupMenuCommand.RenameItem,
					PopupMenuCommand.OpenParent
				};
			case MenuGenre.RecentFile:
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.Separator,
					PopupMenuCommand.RemoveThis,
					PopupMenuCommand.OpenParent
				};
			}
			return new PopupMenuCommand[]
			{
				PopupMenuCommand.RemoveThis
			};
		}

		public static Point MakeRightClickedLocation(this ItemRightClickedEventArgs e)
		{
			if (e.IsKey && e.Control != null && e.Control.IsHandleCreated)
			{
				return e.Control.PointToScreen(e.Point);
			}
			return Control.MousePosition;
		}

		public static void CreateGroupItems(ToolStripDropDownItem dropDownItem, EventHandler groupManagementItems_Click, ToolStripItemClickedEventHandler groupSubItems_Click, EventHandler<ItemRightClickedEventArgs> groupSubItems_RightClick, EventPack ep)
		{
			bool flag = Config.Bool(Scts.GroupMenuManagementItems);
			bool flag2 = Config.Bool(Scts.GroupExpandSubItems);
			bool fSubFolderMenu = flag2 && ep != null && ep.SubDirTipCreator != null && Config.Bool(Scts.GroupFolderMenuForSubItems);
			bool fMenuShortcutKeyString = !Config.Bool(Scts.DisableMenuShortcutKeyString);
			if (flag || GroupManager.ItemCount > 0)
			{
				dropDownItem.Enabled = true;
				DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)dropDownItem.DropDown;
				while (dropDownMenuEx.Items.Count > 0)
				{
					dropDownMenuEx.Items[0].Dispose();
				}
				dropDownMenuEx.ItemsClear();
				if (flag)
				{
					QMenuItem qmenuItem = new QMenuItem(StringResources.Global.Menu[17], StringResources.Global.Tooltip[8], MenuGenre.GroupManagement);
					QMenuItem qmenuItem2 = new QMenuItem(StringResources.Global.Menu[18], StringResources.Global.Tooltip[9], MenuGenre.GroupManagement);
					QMenuItem qmenuItem3 = new QMenuItem(StringResources.Global.Menu[19], StringResources.Global.Tooltip[10], MenuGenre.GroupManagement);
					QMenuItem qmenuItem4 = new QMenuItem(StringResources.Global.Menu[20], StringResources.Global.Tooltip[11], MenuGenre.GroupManagement);
					ToolStripSeparatorEx toolStripSeparatorEx = new ToolStripSeparatorEx(true);
					if (Config.Bool(Scts.ShowTooltip) && Config.Bool(Scts.DetailTooltip))
					{
						qmenuItem.ToolTipText = qmenuItem.Details;
						qmenuItem2.ToolTipText = qmenuItem2.Details;
						qmenuItem3.ToolTipText = qmenuItem3.Details;
						qmenuItem4.ToolTipText = qmenuItem4.Details;
					}
					qmenuItem.Click += groupManagementItems_Click;
					qmenuItem2.Click += groupManagementItems_Click;
					qmenuItem4.Click += groupManagementItems_Click;
					qmenuItem3.Click += groupManagementItems_Click;
					qmenuItem.Tag = 0;
					qmenuItem2.Tag = 1;
					qmenuItem4.Tag = 2;
					qmenuItem3.Tag = 3;
					toolStripSeparatorEx.Tag = -1;
					dropDownMenuEx.AddItem(qmenuItem, "groupsManagement");
					dropDownMenuEx.AddItem(qmenuItem2, "groupsManagement");
					dropDownMenuEx.AddItem(qmenuItem3, "groupsManagement");
					dropDownMenuEx.AddItem(qmenuItem4, "groupsManagement");
					dropDownMenuEx.AddItem(toolStripSeparatorEx, "groupsManagement");
				}
				using (IEnumerator<GroupItemInfo> enumerator = GroupManager.Items.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GroupItemInfo groupItemInfo = enumerator.Current;
						if (groupItemInfo.Items.Count == 0)
						{
							dropDownMenuEx.AddItem(new ToolStripSeparatorEx(true), "groups");
						}
						else if (!ShellMethods.IsIDLNullOrEmpty(groupItemInfo.Items[0]))
						{
							QMenuItem qmenuItem5 = MenuUtility.CreateGroupItemCore(dropDownMenuEx, groupItemInfo, groupSubItems_Click, groupSubItems_RightClick, ep, flag2, fSubFolderMenu, fMenuShortcutKeyString);
							if (groupItemInfo.IsStartUp)
							{
								MenuUtility.SetStartUpMenuFont(qmenuItem5);
							}
							dropDownMenuEx.AddItem(qmenuItem5, "groups");
						}
					}
					return;
				}
			}
			dropDownItem.Enabled = false;
		}

		public static QMenuItem CreateGroupItemCore(DropDownMenuEx ddmr, GroupItemInfo gi, ToolStripItemClickedEventHandler groupSubItems_Click, EventHandler<ItemRightClickedEventArgs> groupSubItems_RightClick, EventPack ep, bool fExpandGroupSubItems, bool fSubFolderMenu, bool fMenuShortcutKeyString)
		{
			QMenuItem qmenuItem = new QMenuItem(PathString.MakeMenuEllipsis(gi.Name), MenuGenre.Group);
			qmenuItem.IDL = gi.Items[0];
			if (string.IsNullOrEmpty(gi.IconResource))
			{
				qmenuItem.SetImageReservationKey(gi.EnsurePath(0), null);
			}
			else
			{
				qmenuItem.ImageKey = Graphic.EnsureImageKeyFromIconResource(gi.IconResource, Graphic.ImageList);
			}
			qmenuItem.GroupItemInfo = gi;
			qmenuItem.HasValidColor = (!Config.Bool(Scts.TabGroupColorNoApplyToMenu) && gi.HasValidColor);
			qmenuItem.Details = gi.Name + ((gi.Items.Count > 1) ? (", " + StringResources.PluralizeWithFormat(StringResources.Global._Global[0], gi.Items.Count)) : string.Empty);
			if (fMenuShortcutKeyString && KeyShortcuts.Enabled(qmenuItem.GroupItemInfo.KeyboardShortcut))
			{
				qmenuItem.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(qmenuItem.GroupItemInfo.KeyboardShortcut);
			}
			if (fExpandGroupSubItems && (gi.Items.Count > 1 || fSubFolderMenu))
			{
				DropDownMenuEx dropDownMenuEx = new DropDownMenuEx(null);
				dropDownMenuEx.Name = gi.Name;
				dropDownMenuEx.ImageList = Graphic.ImageList;
				dropDownMenuEx.ExplorerHandle = ddmr.ExplorerHandle;
				dropDownMenuEx.EventPack = ep;
				dropDownMenuEx.ReorderEnabled = ddmr.ReorderEnabled;
				dropDownMenuEx.TargetView = ep.TargetView;
				dropDownMenuEx.Opening += MenuUtility.dropDownSub_Opening;
				dropDownMenuEx.ItemClicked += groupSubItems_Click;
				dropDownMenuEx.ItemRightClicked += groupSubItems_RightClick;
				dropDownMenuEx.ReorderFinished += MenuUtility.dropDownSub_ReorderFinished;
				dropDownMenuEx.Items.Add(MenuUtility.CreateDummyItem(false));
				qmenuItem.DropDown = dropDownMenuEx;
			}
			return qmenuItem;
		}

		public static byte[] TrackGroupContextMenu(string groupName, Point pnt, IntPtr hwndDropDown, bool fNewWindowItem, out PopupMenuCommand menuCommand)
		{
			List<IntPtr> list = new List<IntPtr>();
			byte[] result;
			try
			{
				menuCommand = PopupMenuCommand.UserCancelOrError;
				GroupItemInfo groupItemInfo;
				if (GroupManager.TryGet(groupName, out groupItemInfo))
				{
					using (ContextMenu contextMenu = new ContextMenu())
					{
						if (Config.Bool(Scts.GroupContextMenuManagementItems))
						{
							if (fNewWindowItem)
							{
								PInvoke.AppendMenu(contextMenu.Handle, 0U, PopupMenuCommand.OpenNewWindow, StringResources.Global.Menu[12]);
								PInvoke.AppendMenu(contextMenu.Handle, 0U, PopupMenuCommand.ReplaceWithGroup, StringResources.Global.Menu[30]);
								PInvoke.AppendMenu(contextMenu.Handle, 0U, PopupMenuCommand.OpenInNewTab2nd, StringResources.Global.Menu[32]);
								PInvoke.AppendMenu(contextMenu.Handle, 0U, PopupMenuCommand.OpenInNewTab3rd, StringResources.Global.Menu[33]);
								PInvoke.AppendMenu(contextMenu.Handle, 2048U, IntPtr.Zero, null);
							}
							PInvoke.AppendMenu(contextMenu.Handle, 0U, PopupMenuCommand.CreateGroupFile, StringResources.Global.Menu[11]);
							PInvoke.AppendMenu(contextMenu.Handle, 0U, PopupMenuCommand.RemoveGroupItem, StringResources.Global.Menu[13]);
							IntPtr hbitmap = Graphic.ImageStripCache[Graphic.SelectValueByMaxScaling<ImageStripKey>(ImageStripKey.FileOperations16, ImageStripKey.FileOperations24)][4].GetHbitmap(Color.Black);
							if (hbitmap != IntPtr.Zero)
							{
								list.Add(hbitmap);
								PInvoke.SetMenuItemBitmaps(contextMenu.Handle, 122, 0U, hbitmap, IntPtr.Zero);
							}
							PInvoke.AppendMenu(contextMenu.Handle, 0U, PopupMenuCommand.RenameItem, StringResources.Global.Menu[26]);
							PInvoke.AppendMenu(contextMenu.Handle, 0U, PopupMenuCommand.SetIcon, StringResources.Global.Menu[28]);
							PInvoke.AppendMenu(contextMenu.Handle, string.IsNullOrEmpty(groupItemInfo.IconResource) ? 1U : 0U, PopupMenuCommand.RemoveIcon, StringResources.Global.Menu[29]);
							PInvoke.AppendMenu(contextMenu.Handle, 0U, PopupMenuCommand.EditColor, StringResources.Global.Menu[35]);
							PInvoke.AppendMenu(contextMenu.Handle, groupItemInfo.HasValidColor ? 0U : 1U, PopupMenuCommand.ClearColor, StringResources.Global.Menu[36]);
							PInvoke.AppendMenu(contextMenu.Handle, 2048U, IntPtr.Zero, null);
						}
						List<ToolStripItem> list2 = MenuUtility.MakeGroupSubItems(groupItemInfo, false, null);
						for (int i = 0; i < list2.Count; i++)
						{
							PInvoke.AppendMenu(contextMenu.Handle, 0U, (IntPtr)(i + 131), list2[i].Text);
						}
						List<IntPtr> list3 = new List<IntPtr>();
						try
						{
							for (int j = 0; j < groupItemInfo.Items.Count; j++)
							{
								string imageKey = Graphic.GetImageKey(groupItemInfo.EnsurePath(j), groupItemInfo.Items[j], null, null, Graphic.ImageList, false);
								IntPtr hbitmap2 = ((Bitmap)Graphic.ImageList.Images[imageKey]).GetHbitmap(Color.Black);
								if (hbitmap2 != IntPtr.Zero)
								{
									list3.Add(hbitmap2);
									PInvoke.SetMenuItemBitmaps(contextMenu.Handle, j + 131, 0U, hbitmap2, IntPtr.Zero);
								}
							}
							uint uFlags = (QEnvironment.RightToLeft ? 32776U : 0U) | 256U | 128U;
							menuCommand = (PopupMenuCommand)PInvoke.TrackPopupMenu(contextMenu.Handle, uFlags, pnt.X, pnt.Y, 0, hwndDropDown, IntPtr.Zero);
							int num = menuCommand - PopupMenuCommand.Max;
							if (-1 < num && num < groupItemInfo.Items.Count)
							{
								return groupItemInfo.Items[num];
							}
						}
						finally
						{
							foreach (IntPtr hObject in list3)
							{
								PInvoke.DeleteObject(hObject);
							}
						}
					}
				}
				result = null;
			}
			finally
			{
				foreach (IntPtr intPtr in list)
				{
					foreach (IntPtr hObject2 in list)
					{
						PInvoke.DeleteObject(hObject2);
					}
				}
			}
			return result;
		}

		public static List<ToolStripItem> MakeGroupSubItems(GroupItemInfo gi, bool fSetImageKey, EventPack ep)
		{
			List<ToolStripItem> list = new List<ToolStripItem>();
			bool flag = ep != null && ep.SubDirTipCreator != null && Config.Bool(Scts.GroupFolderMenuForSubItems);
			for (int i = 0; i < gi.Items.Count; i++)
			{
				string name = string.Empty;
				if (PathString.IsNetwork(gi.EnsurePath(i)))
				{
					name = gi.EnsurePath(i);
				}
				else
				{
					using (ShellItem shellItem = new ShellItem(gi.Items[i], false))
					{
						name = shellItem.DisplayName;
					}
				}
				QMenuItem qmenuItem = new QMenuItem(PathString.MakeMenuEllipsis(name), MenuTarget.Folder, MenuGenre.GroupSubItem);
				qmenuItem.Name = name;
				qmenuItem.IDL = (qmenuItem.IDLTarget = gi.Items[i]);
				qmenuItem.Path = gi.EnsurePath(i);
				qmenuItem.GroupItemInfo = gi;
				qmenuItem.Index = i;
				qmenuItem.GroupItemIsLocked = gi.ItemIsLocked(i);
				if (fSetImageKey)
				{
					qmenuItem.SetImageReservationKey(gi.EnsurePath(i), null);
				}
				if (flag)
				{
					qmenuItem.DropDown = ep.SubDirTipCreator().CreateDirectoryDropDown(gi.Items[i], ep.Source, null, ep.TargetView);
				}
				list.Add(qmenuItem);
			}
			MenuUtility.MakeTitlesUnique(list);
			return list;
		}

		public static void GroupMenu_ItemRightClicked(object sender, ItemRightClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				if (qmenuItem.GroupItemInfo == null)
				{
					return;
				}
				DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
				PopupMenuCommand popupMenuCommand;
				byte[] idl = MenuUtility.TrackGroupContextMenu(qmenuItem.GroupItemInfo.Name, e.MakeRightClickedLocation(), dropDownMenuEx.Handle, true, out popupMenuCommand);
				if (!ShellMethods.IsIDLNullOrEmpty(idl))
				{
					ExplorerManager currentExplorerManager = InstanceManager.CurrentExplorerManager;
					if (currentExplorerManager != null)
					{
						currentExplorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, idl, (BarCommandOptions)0, 0, CommandReturnType.None));
						return;
					}
				}
				else
				{
					switch (popupMenuCommand)
					{
					case PopupMenuCommand.OpenNewWindow:
					{
						ExplorerManager currentExplorerManager2 = InstanceManager.CurrentExplorerManager;
						if (currentExplorerManager2 != null)
						{
							currentExplorerManager2.InvokeCommand(new CommandInfo(BarCommand.Group, qmenuItem.GroupItemInfo.Name, BarCommandOptions.Window));
						}
						e.PostProcess = RightClickedPostProcess.CloseAll;
						return;
					}
					case PopupMenuCommand.OpenParent:
					case PopupMenuCommand.RemoveThis:
					case PopupMenuCommand.ToggleTextLabel:
					case PopupMenuCommand.EditThis:
					case PopupMenuCommand.CreateNewItem:
					case PopupMenuCommand.ExportThis:
					case PopupMenuCommand.OpenInNewTabDef:
						return;
					case PopupMenuCommand.ReplaceWithGroup:
					{
						ExplorerManager currentExplorerManager3 = InstanceManager.CurrentExplorerManager;
						if (currentExplorerManager3 != null)
						{
							currentExplorerManager3.InvokeCommand(new CommandInfo(BarCommand.ReplaceByGroup, qmenuItem.GroupItemInfo.Name, (BarCommandOptions)0)
							{
								TargetView = dropDownMenuEx.TargetView
							});
						}
						e.PostProcess = RightClickedPostProcess.CloseAll;
						return;
					}
					case PopupMenuCommand.RenameItem:
						dropDownMenuEx.RenameItem(qmenuItem);
						return;
					case PopupMenuCommand.SetIcon:
					{
						IconPickDialog iconPickDialog = new IconPickDialog();
						iconPickDialog.IconResource = qmenuItem.GroupItemInfo.IconResource;
						if (DialogResult.OK == iconPickDialog.ShowDialog(new Win32Window(e.ShieldWindow)))
						{
							qmenuItem.GroupItemInfo.IconResource = iconPickDialog.IconResource;
							qmenuItem.ImageKey = Graphic.EnsureImageKeyFromIconResource(iconPickDialog.IconResource, dropDownMenuEx.ImageList);
							GroupManager.Save(true);
							return;
						}
						return;
					}
					case PopupMenuCommand.RemoveIcon:
						qmenuItem.GroupItemInfo.IconResource = null;
						qmenuItem.ClearImageLoaded();
						qmenuItem.SetImageReservationKey(qmenuItem.GroupItemInfo.EnsurePath(0), null);
						GroupManager.Save(true);
						return;
					case PopupMenuCommand.EditColor:
						using (ColorDialogEx colorDialogEx = new ColorDialogEx(ColorTranslator.FromWin32(qmenuItem.GroupItemInfo.Color)))
						{
							if (DialogResult.OK == colorDialogEx.ShowDialog(dropDownMenuEx))
							{
								qmenuItem.GroupItemInfo.Color = ColorTranslator.ToWin32(colorDialogEx.Color);
								GroupManager.Save(true);
							}
							dropDownMenuEx.ForceClose();
							return;
						}
						break;
					case PopupMenuCommand.ClearColor:
						break;
					case PopupMenuCommand.OpenInNewTab2nd:
					{
						ExplorerManager currentExplorerManager4 = InstanceManager.CurrentExplorerManager;
						if (currentExplorerManager4 != null)
						{
							currentExplorerManager4.InvokeCommand(new CommandInfo(BarCommand.Group, qmenuItem.GroupItemInfo.Name, (BarCommandOptions)0)
							{
								TargetView = TargetView.Second
							});
						}
						e.PostProcess = RightClickedPostProcess.CloseAll;
						return;
					}
					case PopupMenuCommand.OpenInNewTab3rd:
					{
						ExplorerManager currentExplorerManager5 = InstanceManager.CurrentExplorerManager;
						if (currentExplorerManager5 != null)
						{
							currentExplorerManager5.InvokeCommand(new CommandInfo(BarCommand.Group, qmenuItem.GroupItemInfo.Name, (BarCommandOptions)0)
							{
								TargetView = TargetView.Third
							});
						}
						e.PostProcess = RightClickedPostProcess.CloseAll;
						return;
					}
					default:
						if (popupMenuCommand == PopupMenuCommand.CreateGroupFile)
						{
							dropDownMenuEx.ForceClose();
							QGroupOpener.CreateGroupFile(qmenuItem.GroupItemInfo.Name, InstanceManager.CurrentExplorerManager);
							e.PostProcess = RightClickedPostProcess.CloseAll;
							return;
						}
						if (popupMenuCommand != PopupMenuCommand.RemoveGroupItem)
						{
							return;
						}
						dropDownMenuEx.TryRemoveItem(qmenuItem, string.Format(StringResources.Dialogs.Group[3], qmenuItem.GroupItemInfo.Name), StringResources.Dialogs.Group[4], Scts.NoDialogForRemoveGroupItem, new Action<QMenuItem>(MenuUtility.RemoveGroupItem), false);
						if (dropDownMenuEx.Items.Count == 0)
						{
							e.PostProcess = RightClickedPostProcess.Close;
							return;
						}
						return;
					}
					qmenuItem.GroupItemInfo.Color = -1;
					GroupManager.Save(true);
				}
			}
		}

		public static void RemoveGroupItem(QMenuItem qmi)
		{
			GroupManager.Remove(qmi.GroupItemInfo.Name);
		}

		public static void RemoveGroupSubItem(QMenuItem qmi)
		{
			qmi.GroupItemInfo.RemoveAt(qmi.Index);
			GroupManager.Save(true);
		}

		public static void SetStartUpMenuFont(QMenuItem qmi)
		{
			int num = Config.Get(Scts.GroupStartUpIndicator);
			if (num == 0)
			{
				if (MenuUtility.StartUpTabFont == null)
				{
					MenuUtility.StartUpTabFont = new Font(qmi.Font, FontStyle.Underline);
				}
				qmi.Font = MenuUtility.StartUpTabFont;
				return;
			}
			if (num != 1)
			{
				return;
			}
			if (MenuUtility.StartUpTabFontItalic == null)
			{
				MenuUtility.StartUpTabFontItalic = new Font(qmi.Font, FontStyle.Italic);
			}
			qmi.Font = MenuUtility.StartUpTabFontItalic;
		}

		public static void GroupMenu_Renaming(object sender, QCancelEventArgs e)
		{
			GroupItemInfo groupItemInfo = e.QMenuItem.GroupItemInfo;
			if (groupItemInfo != null)
			{
				e.DisplayName = groupItemInfo.Name;
				return;
			}
			e.Cancel = true;
		}

		public static void GroupMenu_Renamed(object sender, QCancelEventArgs e)
		{
			string text = GroupManager.Rename(e.QMenuItem.GroupItemInfo, e.DisplayName);
			if (!string.IsNullOrEmpty(text))
			{
				e.QMenuItem.Text = PathString.MakeMenuEllipsis(text);
				return;
			}
			e.Cancel = true;
		}

		static void dropDownSub_Opening(object sender, CancelEventArgs e)
		{
			DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
			dropDownMenuEx.Items.Clear();
			dropDownMenuEx.Opening -= MenuUtility.dropDownSub_Opening;
			GroupItemInfo gi;
			if (GroupManager.TryGet(dropDownMenuEx.Name, out gi))
			{
				dropDownMenuEx.AddItemsRange(MenuUtility.MakeGroupSubItems(gi, true, dropDownMenuEx.EventPack).ToArray(), dropDownMenuEx.Name);
			}
		}

		static void dropDownSub_ReorderFinished(object sender, ToolStripItemClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				GroupItemInfo groupItemInfo = qmenuItem.GroupItemInfo;
				groupItemInfo.Clear();
				groupItemInfo.AddRange(((ToolStripDropDown)sender).Items.OfType<QMenuItem>());
				groupItemInfo.Save();
				GroupManager.SetDirty();
				InstanceManager.SyncProcesses(32772, IntPtr.Zero, IntPtr.Zero, true);
			}
		}

		public static List<ToolStripItem> CreateRecentTabItems(ToolStripDropDownItem dropDownItem)
		{
			List<ToolStripItem> list = new List<ToolStripItem>();
			List<LogData> list2 = new List<LogData>();
			if (dropDownItem != null)
			{
				while (dropDownItem.DropDownItems.Count > 0)
				{
					dropDownItem.DropDownItems[0].Dispose();
				}
			}
			LogData[] array;
			using (RecentTabManager.ReadLocker)
			{
				array = RecentTabManager.Items.ToArray<LogData>();
			}
			if (array.Length != 0)
			{
				if (dropDownItem != null)
				{
					dropDownItem.Enabled = true;
				}
				for (int i = array.Length - 1; i >= 0; i--)
				{
					bool flag = array[i].IsEmpty;
					if (!flag && !PathString.IsNetwork(array[i].EnsurePath()))
					{
						using (ShellItem shellItem = new ShellItem(array[i].IDL, true))
						{
							flag = !shellItem.Available;
						}
					}
					if (flag)
					{
						list2.Add(array[i]);
					}
					else
					{
						list.Add(MenuUtility.CreateMenuItem(array[i], new MenuItemArguments(null, MenuTarget.Folder, MenuGenre.RecentlyClosedTab)));
					}
				}
				MenuUtility.MakeTitlesUnique(list);
				if (Config.Get(Scts.RecentTabOrder) == 1)
				{
					list = (from item in list
					orderby item.Text
					select item).ToList<ToolStripItem>();
				}
				if (dropDownItem != null)
				{
					dropDownItem.DropDownItems.AddRange(list.ToArray());
				}
			}
			else if (dropDownItem != null)
			{
				dropDownItem.Enabled = false;
			}
			if (list2.Count > 0)
			{
				RecentTabManager.Remove(list2);
			}
			return list;
		}

		public static List<ToolStripItem> CreateRecentFilesItems()
		{
			List<ToolStripItem> list = new List<ToolStripItem>();
			List<string[]> list2 = new List<string[]>();
			string str = StringResources.ButtonBar.Menu[10];
			int num = RecentFileManager.ItemCount(false);
			int num2 = RecentFileManager.ItemCount(true);
			if (num > 0 || num2 > 0)
			{
				List<string[]> list3 = new List<string[]>();
				List<string[]> list4 = new List<string[]>();
				if (num2 > 0)
				{
					using (RecentFileManager.ReadLocker)
					{
						foreach (string[] item in RecentFileManager.ExeItems)
						{
							list3.Add(item);
						}
					}
					if (Config.Get(Scts.RecentFileOrder) == 1)
					{
						list3 = list3.OrderBy(delegate(string[] arr)
						{
							if (arr.Length > 3)
							{
								return arr[3];
							}
							return PathString.GetFileName(arr[0]);
						}).ToList<string[]>();
					}
					if (num > 0)
					{
						list3.Add(null);
					}
				}
				using (RecentFileManager.ReadLocker)
				{
					foreach (string[] item2 in RecentFileManager.Items)
					{
						list4.Add(item2);
					}
				}
				if (Config.Get(Scts.RecentFileOrder) == 1)
				{
					list4 = list4.OrderBy(delegate(string[] arr)
					{
						if (arr.Length > 3)
						{
							return arr[3];
						}
						return PathString.GetFileName(arr[0]);
					}).ToList<string[]>();
				}
				list3.AddRange(list4);
				foreach (string[] array in list3)
				{
					if (array == null)
					{
						list.Add(new ToolStripSeparatorEx(true));
					}
					else
					{
						string text = string.Empty;
						string text2 = string.Empty;
						string text3 = string.Empty;
						string text4 = string.Empty;
						string text5 = string.Empty;
						if (array.Length != 0)
						{
							text = array[0];
						}
						if (!RecentFileManager.IsExcludedPath(text))
						{
							if (array.Length > 1)
							{
								text2 = array[1];
							}
							if (array.Length > 2)
							{
								text3 = array[2];
							}
							if (array.Length > 3)
							{
								text4 = array[3];
							}
							if (array.Length > 4)
							{
								text5 = array[4];
							}
							MenuItemArguments menuItemArguments = new MenuItemArguments(text, text2, text3, array, MenuGenre.RecentFile);
							if (!string.IsNullOrEmpty(text4))
							{
								menuItemArguments.MenuTitle = text4;
							}
							else
							{
								if (PathString.IsNamespace(text))
								{
									using (ShellItem shellItem = new ShellItem(text))
									{
										text4 = (shellItem.DisplayName ?? text);
										goto IL_25A;
									}
								}
								text4 = PathString.GetFileName(text);
							}
							IL_25A:
							if (PathString.IsNetwork(text) || File.Exists(text) || PathString.IsNamespace(text))
							{
								bool flag = !string.IsNullOrEmpty(text2);
								bool flag2 = !string.IsNullOrEmpty(text3);
								QMenuItem qmenuItem = new QMenuItem(PathString.MakeMenuEllipsis(text4 + (flag ? "*" : string.Empty)), MenuGenre.RecentFile);
								qmenuItem.Path = text;
								qmenuItem.ToolTipText = text + (flag ? (" " + text2) : string.Empty) + (flag2 ? ("\n" + str + ": " + text3) : string.Empty);
								qmenuItem.Details = PathString.GetFileName(text) + (flag ? (", " + text2) : string.Empty);
								qmenuItem.MenuItemArguments = menuItemArguments;
								qmenuItem.SetImageReservationKey(text, PathString.GetExtension(text));
								long num3;
								if (!string.IsNullOrEmpty(text5) && long.TryParse(text5, out num3) && num3 >= DateTime.MinValue.Ticks && num3 <= DateTime.MaxValue.Ticks)
								{
									QMenuItem qmenuItem2 = qmenuItem;
									qmenuItem2.ToolTipText = qmenuItem2.ToolTipText + "\n" + MenuUtility.MakeTimeStampString(new DateTime(num3));
								}
								list.Add(qmenuItem);
								continue;
							}
						}
						list2.Add(array);
					}
				}
			}
			if (list2.Count > 0)
			{
				RecentFileManager.Remove(list2.ToArray());
			}
			return list;
		}

		public static void RecentFileMenu_MenuMouseDown(object sender, QMenuMouseEventArgs e)
		{
			if ((e.Button == MouseButtons.Left || e.Button == MouseButtons.Right) && e.Item != null)
			{
				DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
				dropDownMenuEx.SuppressStartIndex = dropDownMenuEx.Items.IndexOf(e.Item);
				dropDownMenuEx.DragStarted = true;
				dropDownMenuEx.DragSourceItem = e.Item;
				dropDownMenuEx.DragStartPoint = e.Location;
			}
		}

		public static void RecentFileMenu_MenuDragMove(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
			{
				DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
				if (dropDownMenuEx.DragSourceItem != null && DragDropUtils.OutOfSystemDragSize(dropDownMenuEx.DragStartPoint, e.Location, dropDownMenuEx.Scaling))
				{
					dropDownMenuEx.DragStarted = false;
					ShellMethods.DoDragDrop(new ShellItem(dropDownMenuEx.DragSourceItem.Path), DragDropEffects.Copy);
					dropDownMenuEx.Close();
				}
			}
		}

		public static List<ToolStripItem> CreateAppLauncherItems(EventPack ep, bool fReorderEnabled)
		{
			List<ToolStripItem> list = new List<ToolStripItem>();
			foreach (KeyValuePair<string, string[]> keyValuePair in LauncherManager.Items)
			{
				string key = keyValuePair.Key;
				string[] value = keyValuePair.Value;
				if (value != null)
				{
					list.Add(MenuUtility.CreateMenuItem_AppLauncher(key, value, "Software\\Quizo\\QTTabBar\\AppLauncher", ep));
				}
				else
				{
					using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar\\AppLauncher\\" + key))
					{
						if (registryKey != null && registryKey.GetValueNames().Length != 0)
						{
							list.Add(MenuUtility.CreateMenuItem_AppLauncher_Virtual(key, fReorderEnabled, registryKey, "Software\\Quizo\\QTTabBar\\AppLauncher", ep));
						}
					}
				}
			}
			return list;
		}

		static ToolStripItem CreateMenuItem_AppLauncher(string name, string[] appVals, string registryPath, EventPack ep)
		{
			if (appVals[0].Length == 0 || string.Equals(appVals[0], "separator", StringComparison.OrdinalIgnoreCase))
			{
				return new ToolStripSeparatorEx(true)
				{
					Name = "appSep"
				};
			}
			string text = PathString.ExpandEnvironmentVariables(appVals[0]);
			MenuItemArguments menuItemArguments = new MenuItemArguments(text, appVals[1], appVals[2], 0, MenuGenre.Application);
			menuItemArguments.OriginalPath = appVals[0];
			if (appVals.Length > 3)
			{
				int.TryParse(appVals[3], out menuItemArguments.KeyShortcut);
			}
			if (appVals.Length > 4)
			{
				menuItemArguments.IconResource = appVals[4];
			}
			if (PathString.IsNetwork(text) || PathString.IsNamespace(text) || !Directory.Exists(text))
			{
				menuItemArguments.Target = MenuTarget.File;
				QMenuItem qmenuItem = new QMenuItem(PathString.MakeMenuEllipsis(name), menuItemArguments);
				qmenuItem.Name = name;
				qmenuItem.RegistryPath = registryPath;
				qmenuItem.Details = text;
				if (string.IsNullOrEmpty(menuItemArguments.IconResource))
				{
					qmenuItem.SetImageReservationKey(text, PathString.IsNamespace(text) ? null : PathString.GetExtension(text));
				}
				else
				{
					qmenuItem.ImageKey = Graphic.EnsureImageKeyFromIconResource(menuItemArguments.IconResource, Graphic.ImageList);
				}
				qmenuItem.BeforeMouseHover += MenuUtility.qmi_File_BeforeMouseHover;
				if (ep.Source != SubFolderTipSource.Desktop && KeyShortcuts.Enabled(menuItemArguments.KeyShortcut) && !Config.Bool(Scts.DisableMenuShortcutKeyString))
				{
					qmenuItem.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(menuItemArguments.KeyShortcut);
				}
				using (ShellItem shellItem = new ShellItem(ShellMethods.GetSimpleIDListFromPath(text, FileAttributes.Normal), true))
				{
					if (shellItem.Available)
					{
						qmenuItem.IDL = shellItem.ItemIDList;
					}
				}
				return qmenuItem;
			}
			menuItemArguments.Target = MenuTarget.Folder;
			DirectoryMenuItem directoryMenuItem = new DirectoryMenuItem(PathString.MakeMenuEllipsis(name));
			directoryMenuItem.Name = name;
			directoryMenuItem.RegistryPath = registryPath;
			directoryMenuItem.Path = (directoryMenuItem.TargetPath = (directoryMenuItem.Details = text));
			using (ShellItem shellItem2 = new ShellItem(text))
			{
				directoryMenuItem.IDL = (directoryMenuItem.IDLTarget = shellItem2.IDL);
				if (ep.SubDirTipCreator != null)
				{
					directoryMenuItem.DropDown = ep.SubDirTipCreator().CreateDirectoryDropDown(shellItem2.IDL, ep.Source, null, TargetView.Default);
				}
			}
			directoryMenuItem.MenuItemArguments = menuItemArguments;
			directoryMenuItem.Exists = true;
			directoryMenuItem.HasIcon = true;
			if (string.IsNullOrEmpty(menuItemArguments.IconResource))
			{
				directoryMenuItem.SetImageReservationKey(text, null);
			}
			else
			{
				directoryMenuItem.ImageKey = Graphic.EnsureImageKeyFromIconResource(menuItemArguments.IconResource, Graphic.ImageList);
			}
			directoryMenuItem.DoubleClickEnabled = true;
			directoryMenuItem.DoubleClick += ep.DirDoubleClickEventHandler;
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				directoryMenuItem.HasIcon = ((directoryInfo.Attributes & FileAttributes.System) != (FileAttributes)0 || (directoryInfo.Attributes & FileAttributes.ReadOnly) > (FileAttributes)0);
				directoryMenuItem.ModifiedDate = (directoryMenuItem.TargetModifiedDate = directoryInfo.LastWriteTime);
			}
			catch
			{
			}
			return directoryMenuItem;
		}

		static ToolStripItem CreateMenuItem_AppLauncher_Virtual(string name, bool fReorderEnabled, RegistryKey rkSub, string registryPath, EventPack ep)
		{
			FolderDropDownMenu folderDropDownMenu = new FolderDropDownMenu(null, false, false, false, ep.MessageParentHandle, false, true, false);
			folderDropDownMenu.Tag = ep;
			folderDropDownMenu.ReorderEnabled = fReorderEnabled;
			folderDropDownMenu.ExplorerHandle = ep.ExplorerHandle;
			folderDropDownMenu.Renamable = true;
			folderDropDownMenu.ItemRightClicked += ep.ItemRightClickEventHandler;
			folderDropDownMenu.ImageList = Graphic.ImageList;
			folderDropDownMenu.Items.Add(new ToolStripMenuItem());
			folderDropDownMenu.ItemClicked += ((ep.alternateItemClickedEventHandler == null) ? new ToolStripItemClickedEventHandler(virtualDirectory_DropDownItemClicked) : ep.alternateItemClickedEventHandler).Invoke;
			folderDropDownMenu.DirectoryItemClicked += ep.alternateItemClickedEventHandler;
			folderDropDownMenu.ReorderFinished += MenuUtility.virtualDirectory_ReorderFinished;
			folderDropDownMenu.Opening += MenuUtility.virtualDirectoryDropDown_Opening;
			folderDropDownMenu.Renaming += MenuUtility.ApplicationLauncherMenu_Renaming;
			folderDropDownMenu.Renamed += MenuUtility.ApplicationLauncherMenu_Renamed;
			folderDropDownMenu.DropToMenu += ep.DropToMenuEventHandler;
			folderDropDownMenu.QueryDropDescription += ep.QueryDropDescriptionHandler;
			string name2 = rkSub.Name;
			folderDropDownMenu.Name = name2.Substring(name2.IndexOf("Software\\Quizo\\QTTabBar\\AppLauncher\\"));
			QMenuItem qmenuItem = new QMenuItem(PathString.MakeMenuEllipsis(name), new MenuItemArguments(name, MenuTarget.VirtualFolder, MenuGenre.Application));
			qmenuItem.ImageKey = "folder";
			qmenuItem.Name = name;
			qmenuItem.DropDown = folderDropDownMenu;
			qmenuItem.RegistryPath = registryPath;
			using (RegistryKey registryKey = rkSub.OpenParent(false))
			{
				if (registryKey != null)
				{
					string text = registryKey.GetValue(name) as string;
					if (!string.IsNullOrEmpty(text))
					{
						qmenuItem.MenuItemArguments.IconResource = text;
						qmenuItem.ImageKey = Graphic.EnsureImageKeyFromIconResource(text, Graphic.ImageList);
					}
				}
			}
			return qmenuItem;
		}

		static void virtualDirectoryDropDown_Opening(object sender, CancelEventArgs e)
		{
			DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
			EventPack eventPack = (EventPack)dropDownMenuEx.Tag;
			dropDownMenuEx.Opening -= MenuUtility.virtualDirectoryDropDown_Opening;
			while (dropDownMenuEx.Items.Count > 0)
			{
				dropDownMenuEx.Items[0].Dispose();
			}
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(dropDownMenuEx.Name))
			{
				if (registryKey != null)
				{
					List<ToolStripItem> list = new List<ToolStripItem>();
					foreach (string text in registryKey.GetValueNames())
					{
						if (!string.IsNullOrEmpty(text))
						{
							string[] array = registryKey.GetValue(text) as string[];
							if (array != null)
							{
								if (array.Length > 3)
								{
									list.Add(MenuUtility.CreateMenuItem_AppLauncher(text, array, dropDownMenuEx.Name, eventPack));
								}
							}
							else
							{
								using (RegistryKey registryKey2 = registryKey.OpenSubKey(text, false))
								{
									if (registryKey2 != null && registryKey2.GetValueNames().Length != 0)
									{
										list.Add(MenuUtility.CreateMenuItem_AppLauncher_Virtual(text, dropDownMenuEx.ReorderEnabled, registryKey2, dropDownMenuEx.Name, eventPack));
									}
								}
							}
						}
					}
					if (list.Count > 0)
					{
						ToolStripItem[] array2 = list.ToArray();
						if (eventPack.ReplaceTokensCallback != null)
						{
							eventPack.ReplaceTokensCallback(array2, true, eventPack.TargetView);
						}
						if (eventPack.SubscribeStatusTextCallback != null && Config.Bool(Scts.DetailsInStatusText))
						{
							eventPack.SubscribeStatusTextCallback(dropDownMenuEx);
						}
						dropDownMenuEx.AddItemsRange(array2, "userappItem");
					}
				}
			}
		}

		static void virtualDirectory_ReorderFinished(object sender, ToolStripItemClickedEventArgs e)
		{
			DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(dropDownMenuEx.Name, true))
			{
				if (registryKey != null)
				{
					registryKey.DeleteAllValues();
					int num = 1;
					string[] value = new string[]
					{
						string.Empty,
						string.Empty,
						string.Empty,
						string.Empty
					};
					foreach (object obj in dropDownMenuEx.Items)
					{
						ToolStripItem toolStripItem = (ToolStripItem)obj;
						if (toolStripItem is ToolStripSeparator)
						{
							registryKey.SetValue("Separator" + num++.ToString(), value);
						}
						else
						{
							QMenuItem qmenuItem = toolStripItem as QMenuItem;
							if (qmenuItem != null)
							{
								MenuItemArguments menuItemArguments = qmenuItem.MenuItemArguments;
								if (menuItemArguments.Target == MenuTarget.VirtualFolder)
								{
									registryKey.SetValue(toolStripItem.Name, new byte[0]);
								}
								else
								{
									registryKey.SetValue(toolStripItem.Name, new string[]
									{
										menuItemArguments.OriginalPath,
										menuItemArguments.OriginalArgument,
										menuItemArguments.OriginalWorkingDirectory,
										menuItemArguments.KeyShortcut.ToString(),
										menuItemArguments.IconResource ?? string.Empty
									});
								}
							}
						}
					}
					LauncherManager.SetDirty();
					InstanceManager.SyncProcesses(32790, IntPtr.Zero, IntPtr.Zero, true);
				}
			}
		}

		static void virtualDirectory_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null && qmenuItem.Target == MenuTarget.File)
			{
				if (!qmenuItem.MenuItemArguments.TokenReplaced)
				{
					new TokenReplacer((IList<ShellItem>)null, (ShellItem)null).Process(qmenuItem.MenuItemArguments);
				}
				IntPtr hwnd = IntPtr.Zero;
				DropDownMenuEx dropDownMenuEx = sender as DropDownMenuEx;
				if (dropDownMenuEx != null)
				{
					hwnd = dropDownMenuEx.ExplorerHandle;
				}
				AppLauncher.Execute(qmenuItem.MenuItemArguments, hwnd);
			}
		}

		static void qmi_File_BeforeMouseHover(object sender, EventArgs e)
		{
			if (Config.Bool(Scts.ShowTooltip))
			{
				QMenuItem qmenuItem = (QMenuItem)sender;
				if (qmenuItem.ToolTipText == null && !string.IsNullOrEmpty(qmenuItem.Path))
				{
					string text = PathString.IsNamespace(qmenuItem.Path) ? qmenuItem.Name : PathString.GetFileName(qmenuItem.Path);
					string shellInfoTipText = ShellMethods.GetShellInfoTipText(qmenuItem.Path, false);
					if (!string.IsNullOrEmpty(shellInfoTipText))
					{
						if (string.IsNullOrEmpty(text))
						{
							text = shellInfoTipText;
						}
						else
						{
							text = text + "\r\n" + shellInfoTipText;
						}
					}
					qmenuItem.ToolTipText = text;
				}
			}
		}

		public static string RenameAppLauncherItem(QMenuItem qmi, string newName)
		{
			bool flag = false;
			bool flag2 = qmi.RegistryPath == "Software\\Quizo\\QTTabBar\\AppLauncher";
			try
			{
				if (!string.IsNullOrEmpty(newName))
				{
					using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(qmi.RegistryPath, true))
					{
						if (registryKey != null)
						{
							string name = qmi.Name;
							string[] valueNames = registryKey.GetValueNames();
							int num = 2;
							string text = newName;
							while (valueNames.Contains(text))
							{
								text = newName + num++.ToString();
							}
							newName = text;
							List<RegistryUtil.RegistryValuePair> list = new List<RegistryUtil.RegistryValuePair>();
							foreach (string text2 in valueNames)
							{
								list.Add(new RegistryUtil.RegistryValuePair(registryKey, text2));
								registryKey.DeleteValue(text2);
							}
							foreach (RegistryUtil.RegistryValuePair registryValuePair in list)
							{
								if (registryValuePair.Name == name)
								{
									registryKey.SetValue(newName, registryValuePair.Value, registryValuePair.ValueKind);
								}
								else
								{
									registryKey.SetValue(registryValuePair.Name, registryValuePair.Value, registryValuePair.ValueKind);
								}
							}
							if (qmi.Target != MenuTarget.VirtualFolder)
							{
								flag = true;
								return newName;
							}
							if (RegistryUtil.RenameKey(registryKey, name, newName))
							{
								flag = true;
								return newName;
							}
						}
					}
				}
			}
			finally
			{
				if (flag)
				{
					if (flag2)
					{
						LauncherManager.Initialize(true);
					}
					else
					{
						LauncherManager.SetDirty();
					}
					InstanceManager.SyncProcesses(32774, IntPtr.Zero, IntPtr.Zero, true);
				}
			}
			return null;
		}

		public static void ApplicationLauncherMenu_Renaming(object sender, QCancelEventArgs e)
		{
			e.DisplayName = e.QMenuItem.Name;
		}

		public static void ApplicationLauncherMenu_Renamed(object sender, QCancelEventArgs e)
		{
			string text = MenuUtility.RenameAppLauncherItem(e.QMenuItem, e.DisplayName);
			if (!string.IsNullOrEmpty(text))
			{
				e.QMenuItem.Name = text;
				e.QMenuItem.Text = PathString.MakeMenuEllipsis(text);
				return;
			}
			e.Cancel = true;
		}

		public static void RemoveAppLauncherItem(QMenuItem qmi)
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(qmi.RegistryPath, true))
			{
				if (registryKey != null)
				{
					registryKey.DeleteValue(qmi.Name, false);
					if (qmi.Target == MenuTarget.VirtualFolder)
					{
						registryKey.DeleteSubKeyTree(qmi.Name, false);
					}
					if (qmi.RegistryPath == "Software\\Quizo\\QTTabBar\\AppLauncher")
					{
						LauncherManager.Initialize(true);
					}
					else
					{
						LauncherManager.SetDirty();
					}
					InstanceManager.SyncProcesses(32774, IntPtr.Zero, IntPtr.Zero, true);
				}
			}
		}

		public static void SetIconForAppLauncherItem(QMenuItem qmi, string iconResource)
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(qmi.RegistryPath, true))
			{
				if (registryKey != null)
				{
					bool flag = false;
					if (qmi.Target == MenuTarget.VirtualFolder)
					{
						try
						{
							if (string.IsNullOrEmpty(iconResource))
							{
								registryKey.SetValue(qmi.Name, new byte[0]);
							}
							else
							{
								registryKey.SetValue(qmi.Name, iconResource);
								Graphic.EnsureImageKeyFromIconResource(iconResource, Graphic.ImageList);
							}
							flag = true;
							qmi.ImageKey = (iconResource ?? "folder");
							goto IL_EA;
						}
						catch
						{
							goto IL_EA;
						}
					}
					string[] array = registryKey.GetValue(qmi.Name) as string[];
					if (array != null && array.Length > 3 && !string.IsNullOrEmpty(array[0]))
					{
						string[] value = new string[]
						{
							array[0],
							array[1],
							array[2],
							array[3],
							iconResource ?? string.Empty
						};
						registryKey.SetValue(qmi.Name, value);
						if (!string.IsNullOrEmpty(iconResource))
						{
							Graphic.EnsureImageKeyFromIconResource(iconResource, Graphic.ImageList);
							qmi.ImageKey = iconResource;
						}
						flag = true;
					}
					IL_EA:
					if (flag)
					{
						if (qmi.RegistryPath == "Software\\Quizo\\QTTabBar\\AppLauncher")
						{
							LauncherManager.Initialize(true);
						}
						else
						{
							LauncherManager.SetDirty();
						}
						InstanceManager.SyncProcesses(32774, IntPtr.Zero, IntPtr.Zero, true);
					}
				}
			}
		}

		public static List<ToolStripItem> CreateLibraryMenuItems()
		{
			List<ToolStripItem> list = new List<ToolStripItem>();
			IShellFolder shellFolder = null;
			IEnumIDList enumIDList = null;
			IntPtr zero = IntPtr.Zero;
			try
			{
				if (PInvoke.SHGetKnownFolderIDList(COMGUIDS.FOLDERID_UsersLibraries, 0, IntPtr.Zero, out zero) == 0)
				{
					shellFolder = ShellMethods.GetFolder(zero);
					if (shellFolder != null && shellFolder.EnumObjects(IntPtr.Zero, SHCONTF.FOLDERS | SHCONTF.NONFOLDERS, out enumIDList) == 0)
					{
						IntPtr intPtr;
						int num;
						while (enumIDList.Next(1, out intPtr, out num) == 0)
						{
							try
							{
								using (ShellItem shellItem = new ShellItem(PInvoke.ILCombine(zero, intPtr), true))
								{
									QMenuItem qmenuItem = new QMenuItem(shellItem.DisplayName, MenuGenre.None);
									qmenuItem.IDL = shellItem.IDL;
									qmenuItem.SetImageReservationKey(shellItem.Path, null);
									list.Add(qmenuItem);
								}
							}
							finally
							{
								if (intPtr != IntPtr.Zero)
								{
									PInvoke.CoTaskMemFree(intPtr);
								}
							}
						}
					}
				}
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
				if (enumIDList != null)
				{
					Marshal.ReleaseComObject(enumIDList);
				}
				if (zero != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(zero);
				}
			}
			return list;
		}

		public static QMenuItem CreateEmptyRecycleItem()
		{
			string title = StringResources.LoadIndirectString("@SHELL32.dll,-10564", "Empty Recycle &Bin", true);
			string detailInfo = StringResources.LoadIndirectString("@SHELL32.dll,-31332", "Delete all items in the Recycle Bin to free up disk space.", true);
			return new QMenuItem(title, detailInfo, MenuGenre.None)
			{
				ImageKey = "::{645FF040-5081-101B-9F08-00AA002F954E}"
			};
		}

		public static ToolStripItem[] CreateToolbarMenuItems(bool fOptionItem, bool fButtonBarOption)
		{
			List<ToolStripItem> list = new List<ToolStripItem>();
			list.AddRange(new ToolStripItem[]
			{
				new ToolStripMenuItem(StringResources.Global.Toolbar[2], null, null, Toolbar.TabBar.ToString()),
				new ToolStripMenuItem(StringResources.Global.Toolbar[3], null, null, Toolbar.BottomTabBar.ToString()),
				new ToolStripSeparatorEx(),
				new ToolStripMenuItem(StringResources.Global.Toolbar[4], null, null, Toolbar.CommandBar1.ToString()),
				new ToolStripMenuItem(StringResources.Global.Toolbar[5], null, null, Toolbar.CommandBar2.ToString()),
				new ToolStripMenuItem(StringResources.Global.Toolbar[6], null, null, Toolbar.CommandBarVertical.ToString()),
				new ToolStripSeparatorEx(),
				new ToolStripMenuItem(StringResources.Global.Toolbar[7], null, null, Toolbar.SecondViewBar.ToString()),
				new ToolStripMenuItem(StringResources.Global.Toolbar[8], null, null, Toolbar.ThirdViewBar.ToString())
			});
			if (fOptionItem)
			{
				list.Add(new ToolStripSeparatorEx());
				list.Add(new ToolStripMenuItem(StringResources.Global.Menu[6], null, null, "optionItem")
				{
					ImageKey = "option"
				});
				Graphic.EnsureMenuImageKeys();
			}
			if (fButtonBarOption)
			{
				list.Add(new ToolStripSeparatorEx());
				list.Add(new QMenuItem(StringResources.Global.Menu[7], StringResources.ButtonBar.Tooltip[30], MenuGenre.None)
				{
					Name = "buttonBarOption"
				});
			}
			return list.ToArray();
		}

		public const string MENUKEY_GROUPMANAGEMENT = "groupsManagement";

		public const string NAME_OPTIONITEM = "optionItem";

		public const string NAME_BTNBAROPTION = "buttonBarOption";

		public static object DummyObject = new object();

		[ThreadStatic]
		public static bool InMenuLoop;

		static Font StartUpTabFont;

		static Font StartUpTabFontItalic;
	}
}
