using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class CommandButtonPopupMenu : PopupMenu
	{
		public CommandButtonPopupMenu(CommandButtonInfo cbi, IList<PopupMenuNode> items)
		{
			this.cbi = cbi;
			this.Items = items;
		}

		public override PopupMenuCommand Show(PopupMenuInfo info)
		{
			IContextMenu2 contextMenu = null;
			List<ContextMenu> list = new List<ContextMenu>();
			List<IntPtr> list2 = new List<IntPtr>();
			Dictionary<int, ItemIDList> dictionary = new Dictionary<int, ItemIDList>();
			uint uFlags = QEnvironment.RightToLeft ? 33032U : 256U;
			PopupMenuCommand result;
			try
			{
				using (ShellItem shellItem = this.cbi.CreateShellItem(info.Explorer, this.cbi.SkipResolution ? ResolveOption.None : ResolveOption.ModalUI, this.cbi.ResolutionTimeout, false, false))
				{
					using (ContextMenu contextMenu2 = new ContextMenu())
					{
						int num = 131;
						bool flag = this.cbi.Type != CommandType.File || shellItem.Available;
						foreach (PopupMenuNode popupMenuNode in this.Items.Reverse<PopupMenuNode>())
						{
							PopupMenuCommand popupMenuCommand = popupMenuNode.PopupMenuCommand;
							string lpNewItem = MenuTextTable.Get(popupMenuCommand);
							bool flag2 = flag && (info.TargetIsEnabled || !CommandButtonPopupMenu.DisabledWhenItemIsDisabled(popupMenuCommand)) && !info.TargetIsSeparator;
							switch (popupMenuCommand)
							{
							case PopupMenuCommand.Execute:
								PInvoke.InsertMenu(contextMenu2.Handle, 0, CommandButtonPopupMenu.makeMenuFlags(flag2 && !info.TargetIsSeparator, false), popupMenuCommand, lpNewItem);
								break;
							case PopupMenuCommand.OpenNewTab:
							case PopupMenuCommand.ReplaceWithGroup:
							case PopupMenuCommand.EditColor:
							case PopupMenuCommand.ClearColor:
							case PopupMenuCommand.CreateNewItem:
								break;
							case PopupMenuCommand.OpenBackground:
								PInvoke.InsertMenu(contextMenu2.Handle, 0, CommandButtonPopupMenu.makeMenuFlags(flag2 && (this.cbi.Type != CommandType.File || shellItem.IsFolder), false), popupMenuCommand, lpNewItem);
								break;
							case PopupMenuCommand.OpenInPlace:
								PInvoke.InsertMenu(contextMenu2.Handle, 0, CommandButtonPopupMenu.makeMenuFlags(flag2 && shellItem.IsFolder, false), popupMenuCommand, lpNewItem);
								break;
							case PopupMenuCommand.OpenNewWindow:
								PInvoke.InsertMenu(contextMenu2.Handle, 0, CommandButtonPopupMenu.makeMenuFlags(flag2 && (this.cbi.Type != CommandType.File || shellItem.IsFolder), false), popupMenuCommand, lpNewItem);
								break;
							case PopupMenuCommand.OpenParent:
								PInvoke.InsertMenu(contextMenu2.Handle, 0, CommandButtonPopupMenu.makeMenuFlags(flag2 && !shellItem.IsDesktop, false), popupMenuCommand, lpNewItem);
								break;
							case PopupMenuCommand.RemoveThis:
							{
								PInvoke.InsertMenu(contextMenu2.Handle, 0, CommandButtonPopupMenu.makeMenuFlags(!info.BarFrozen, false), popupMenuCommand, lpNewItem);
								IntPtr hbitmap = Graphic.ImageStripCache[Graphic.SelectValueByMaxScaling<ImageStripKey>(ImageStripKey.FileOperations16, ImageStripKey.FileOperations24)][4].GetHbitmap(Color.Black);
								if (hbitmap != IntPtr.Zero)
								{
									list2.Add(hbitmap);
									PInvoke.SetMenuItemBitmaps(contextMenu2.Handle, (int)popupMenuCommand, 0U, hbitmap, IntPtr.Zero);
								}
								break;
							}
							case PopupMenuCommand.RenameItem:
								PInvoke.InsertMenu(contextMenu2.Handle, 0, CommandButtonPopupMenu.makeMenuFlags(!info.TargetIsSeparator, false), popupMenuCommand, lpNewItem);
								break;
							case PopupMenuCommand.ToggleTextLabel:
								PInvoke.InsertMenu(contextMenu2.Handle, 0, CommandButtonPopupMenu.makeMenuFlags(!info.TargetIsSeparator, this.cbi.TextLabelEnabled), popupMenuCommand, lpNewItem);
								break;
							case PopupMenuCommand.SetIcon:
								PInvoke.InsertMenu(contextMenu2.Handle, 0, CommandButtonPopupMenu.makeMenuFlags(!info.TargetIsSeparator, false), popupMenuCommand, lpNewItem);
								break;
							case PopupMenuCommand.RemoveIcon:
								PInvoke.InsertMenu(contextMenu2.Handle, 0, CommandButtonPopupMenu.makeMenuFlags(!info.TargetIsSeparator && this.cbi.UseIconResource, false), popupMenuCommand, lpNewItem);
								break;
							case PopupMenuCommand.EditThis:
								PInvoke.InsertMenu(contextMenu2.Handle, 0, MenuFlags.BYPOSITION, popupMenuCommand, lpNewItem);
								break;
							case PopupMenuCommand.ExportThis:
								PInvoke.InsertMenu(contextMenu2.Handle, 0, CommandButtonPopupMenu.makeMenuFlags(!info.TargetIsSeparator, false), popupMenuCommand, lpNewItem);
								break;
							default:
								switch (popupMenuCommand)
								{
								case PopupMenuCommand.ShellContextMenuItems:
									if (contextMenu == null)
									{
										contextMenu = CommandButtonPopupMenu.CreateComContextMenu(shellItem);
										info.MessageHandlerObject.ContextMenu2 = contextMenu;
									}
									if (contextMenu != null)
									{
										contextMenu.QueryContextMenu(contextMenu2.Handle, 0, (uint)num, uint.MaxValue, Control.ModifierKeys.HasFlag(Keys.Shift) ? CMF.EXTENDEDVERBS : CMF.NORMAL);
									}
									break;
								case PopupMenuCommand.ShellContextMenuItemsInSubItem:
									if (contextMenu == null)
									{
										contextMenu = CommandButtonPopupMenu.CreateComContextMenu(shellItem);
										info.MessageHandlerObject.ContextMenu2 = contextMenu;
									}
									if (contextMenu != null)
									{
										ContextMenu contextMenu3 = new ContextMenu();
										contextMenu.QueryContextMenu(contextMenu3.Handle, 0, (uint)num, uint.MaxValue, Control.ModifierKeys.HasFlag(Keys.Shift) ? CMF.EXTENDEDVERBS : CMF.NORMAL);
										list.Add(contextMenu3);
										PInvoke.InsertMenu(contextMenu2.Handle, 0, MenuFlags.BYPOSITION | MenuFlags.POPUP, contextMenu3.Handle, lpNewItem);
									}
									break;
								case PopupMenuCommand.GroupSubItems:
									if (this.cbi.GroupNames != null)
									{
										for (int i = this.cbi.GroupNames.Length - 1; i > -1; i--)
										{
											GroupItemInfo groupItemInfo;
											if (GroupManager.TryGet(this.cbi.GroupNames[i], out groupItemInfo) && groupItemInfo.Items.Count > 0)
											{
												List<ToolStripItem> list3 = MenuUtility.MakeGroupSubItems(groupItemInfo, false, null);
												for (int j = list3.Count - 1; j > -1; j--)
												{
													PInvoke.InsertMenu(contextMenu2.Handle, 0, MenuFlags.BYPOSITION, (IntPtr)num, list3[j].Text);
													string imageKey = Graphic.GetImageKey(groupItemInfo.EnsurePath(j), groupItemInfo.Items[j], null, null, Graphic.ImageList, false);
													IntPtr hbitmap2 = ((Bitmap)Graphic.ImageList.Images[imageKey]).GetHbitmap(Color.Black);
													if (hbitmap2 != IntPtr.Zero)
													{
														list2.Add(hbitmap2);
														PInvoke.SetMenuItemBitmaps(contextMenu2.Handle, num, 0U, hbitmap2, IntPtr.Zero);
													}
													dictionary[num] = (ItemIDList)groupItemInfo.Items[j];
													num++;
													if (j == 0 && i != 0)
													{
														PInvoke.InsertMenu(contextMenu2.Handle, 0, MenuFlags.BYPOSITION | MenuFlags.SEPARATOR, PopupMenuCommand.Separator, null);
													}
												}
											}
										}
									}
									break;
								case PopupMenuCommand.Separator:
									PInvoke.InsertMenu(contextMenu2.Handle, 0, MenuFlags.BYPOSITION | MenuFlags.SEPARATOR, PopupMenuCommand.Separator, null);
									break;
								}
								break;
							}
						}
						IntPtr intPtr = (info.MessageHandlerObject != null) ? info.MessageHandlerObject.Hwnd : IntPtr.Zero;
						uint num2 = PInvoke.TrackPopupMenu(contextMenu2.Handle, uFlags, info.Location.X, info.Location.Y, 0, intPtr, IntPtr.Zero);
						if (CommandButtonPopupMenu.CommandIDIsPopupMenuCommand(num2))
						{
							result = (PopupMenuCommand)num2;
						}
						else if (131U <= num2 && (ulong)num2 < (ulong)((long)num))
						{
							this.InvokedSubItem = dictionary[(int)num2];
							result = PopupMenuCommand.GroupSubItemInvoked;
						}
						else if (num2 != 0U)
						{
							if (contextMenu != null)
							{
								CMINVOKECOMMANDINFO structure = default(CMINVOKECOMMANDINFO);
								structure.cbSize = Marshal.SizeOf<CMINVOKECOMMANDINFO>(structure);
								structure.fMask = 0;
								structure.hwnd = intPtr;
								structure.lpVerb = MCR.MAKEINTRESOURCE((int)(num2 - (uint)num));
								structure.lpParameters = IntPtr.Zero;
								structure.lpDirectory = IntPtr.Zero;
								structure.nShow = 1;
								structure.dwHotKey = 0;
								structure.hIcon = IntPtr.Zero;
								contextMenu.InvokeCommand(ref structure);
								result = PopupMenuCommand.ShellContextMenuInvoked;
							}
							else
							{
								result = PopupMenuCommand.Error;
							}
						}
						else
						{
							result = PopupMenuCommand.UserCancel;
						}
					}
				}
			}
			catch
			{
				result = PopupMenuCommand.Error;
			}
			finally
			{
				if (contextMenu != null)
				{
					info.MessageHandlerObject.ContextMenu2 = null;
					QMarshal.FinalReleaseComObject(contextMenu);
				}
				foreach (ContextMenu contextMenu4 in list)
				{
					if (contextMenu4 != null)
					{
						contextMenu4.Dispose();
					}
				}
				foreach (IntPtr hObject in list2)
				{
					PInvoke.DeleteObject(hObject);
				}
			}
			return result;
		}

		static IContextMenu2 CreateComContextMenu(ShellItem shellItem)
		{
			IShellFolder shellFolder = null;
			try
			{
				IntPtr obj;
				if (shellItem.Available && ShellMethods.TryBindToParent(shellItem, out shellFolder, out obj))
				{
					object uiobjectOf = shellFolder.GetUIObjectOf(obj.AsArray<IntPtr>(), COMGUIDS.IID_IContextMenu);
					if (uiobjectOf != null)
					{
						IContextMenu2 contextMenu = uiobjectOf as IContextMenu2;
						if (contextMenu != null)
						{
							return contextMenu;
						}
						Marshal.ReleaseComObject(uiobjectOf);
					}
				}
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
			}
			return null;
		}

		public ItemIDList InvokedSubItem { get; set; }

		static bool CommandIDIsPopupMenuCommand(uint commandID)
		{
			return 1U <= commandID && commandID < 131U;
		}

		static bool DisabledWhenItemIsDisabled(PopupMenuCommand pmc)
		{
			return pmc - PopupMenuCommand.Execute <= 6;
		}

		static MenuFlags makeMenuFlags(bool fEnabled, bool fChecked = false)
		{
			MenuFlags menuFlags = fEnabled ? MenuFlags.BYPOSITION : MenuFlags.STRINGBYPOSITIONGRAYED;
			if (fChecked)
			{
				menuFlags |= MenuFlags.CHECKED;
			}
			return menuFlags;
		}

		CommandButtonInfo cbi;

		IList<PopupMenuNode> Items;
	}
}
