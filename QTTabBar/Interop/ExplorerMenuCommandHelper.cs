using System;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	static class ExplorerMenuCommandHelper
	{
		public static void Invoke(ExplorerMenuCommand command, ExtraView view)
		{
			if (command <= ExplorerMenuCommand.Contents)
			{
				switch (command)
				{
				case ExplorerMenuCommand.CreateShortcut:
					ShellMethods.CreateShortcutFromSelection(view.ShellView);
					return;
				case ExplorerMenuCommand.Delete:
					goto IL_189;
				case ExplorerMenuCommand.Rename:
				case (ExplorerMenuCommand)28692:
				case (ExplorerMenuCommand)28693:
				case (ExplorerMenuCommand)28694:
				case (ExplorerMenuCommand)28695:
				case (ExplorerMenuCommand)28701:
					return;
				case ExplorerMenuCommand.Properties:
				{
					IShellItemArray selectionArray = view.ShellView.GetSelectionArray();
					if (selectionArray != null)
					{
						ShellMethods.ShowProperties(selectionArray, view.ExplorerHandle);
						return;
					}
					return;
				}
				case ExplorerMenuCommand.Cut:
					if (ShellMethods.SetClipboardFileDropPaths(view.ShellView, true, view.ExplorerHandle))
					{
						view.ShellView.SetCutEffect();
						FileOperationSound.Play(OperationSound.Cut, false, false);
						return;
					}
					return;
				case ExplorerMenuCommand.Copy:
					if (ShellMethods.SetClipboardFileDropPaths(view.ShellView, false, view.ExplorerHandle))
					{
						FileOperationSound.Play(OperationSound.Copy, false, false);
						return;
					}
					return;
				case ExplorerMenuCommand.Paste:
					if (!ShellMethods.ClipboardContainsFileDropList(true, true))
					{
						return;
					}
					using (ShellItem shellItem = view.ShellItem)
					{
						FileOperationSound.Play(OperationSound.Paste, false, false);
						shellItem.PasteInto(OperationLogger.LogSite.Unknown);
						return;
					}
					break;
				case ExplorerMenuCommand.Undo:
				case ExplorerMenuCommand.Redo:
					PInvoke.SendMessage(view.ShellViewHandle, 273, (IntPtr)((int)command), IntPtr.Zero);
					return;
				case ExplorerMenuCommand.PasteShortcut:
					break;
				case ExplorerMenuCommand.CopyToFolder:
					ExplorerMenuCommandHelper.CopyTo(view, true);
					return;
				case ExplorerMenuCommand.MoveToFolder:
					ExplorerMenuCommandHelper.CopyTo(view, false);
					return;
				case ExplorerMenuCommand.SelectAll:
				{
					IShellFolderView shellFolderView = view.ShellView as IShellFolderView;
					if (shellFolderView != null)
					{
						shellFolderView.Select(1);
						return;
					}
					return;
				}
				case ExplorerMenuCommand.InvertSelection:
				{
					IShellFolderView shellFolderView2 = view.ShellView as IShellFolderView;
					if (shellFolderView2 != null)
					{
						shellFolderView2.Select(2);
						return;
					}
					return;
				}
				default:
					switch (command)
					{
					case ExplorerMenuCommand.Details:
						view.ExactViewMode = QFolderViewMode.Details;
						return;
					case ExplorerMenuCommand.Tiles:
						view.ExactViewMode = QFolderViewMode.Tile;
						return;
					case ExplorerMenuCommand.ExtraLargeIcon:
						view.ExactViewMode = QFolderViewMode.ExtraLargeIcon;
						return;
					case ExplorerMenuCommand.Icon:
						view.ExactViewMode = QFolderViewMode.Icon;
						return;
					case ExplorerMenuCommand.LargeIcon:
						view.ExactViewMode = QFolderViewMode.LargeIcon;
						return;
					case ExplorerMenuCommand.SmallIcon:
						view.ExactViewMode = QFolderViewMode.SmallIcon;
						return;
					case ExplorerMenuCommand.List:
						view.ExactViewMode = QFolderViewMode.List;
						return;
					case ExplorerMenuCommand.Contents:
						view.ExactViewMode = QFolderViewMode.Content;
						return;
					default:
						return;
					}
					break;
				}
				if (!ShellMethods.ClipboardContainsFileDropList(true, true))
				{
					return;
				}
				using (ShellItem shellItem2 = view.ShellItem)
				{
					FileOperationSound.Play(OperationSound.Paste, false, false);
					ShellFileOperation.PasteShortcutsTo(shellItem2);
					return;
				}
				IL_189:
				IShellItemArray selectionArray2 = view.ShellView.GetSelectionArray();
				if (selectionArray2 != null && ShellFileOperation.Delete(selectionArray2, view.ExplorerHandle, Control.ModifierKeys.HasFlag(Keys.Shift) ? FileOperationOptions.Nuke : FileOperationOptions.Normal, OperationLogger.LogSite.Unknown))
				{
					FileOperationSound.Play(OperationSound.Delete, false, false);
					return;
				}
				return;
			}
			if (command != ExplorerMenuCommand.Refresh1 && command != ExplorerMenuCommand.Refresh2)
			{
				return;
			}
			view.Refresh();
		}

		static void CopyTo(ExtraView view, bool fCopy = true)
		{
			IShellItemArray selectionArray = view.ShellView.GetSelectionArray();
			try
			{
				int num;
				if (selectionArray != null & selectionArray.GetCount(out num) == 0)
				{
					string itemName = string.Empty;
					if (num > 0)
					{
						if (num == 1)
						{
							IShellItem comShellItem = null;
							if (MCR.SUCCEEDED(selectionArray.GetItemAt(0, out comShellItem)))
							{
								using (ShellItem shellItem = new ShellItem(comShellItem, true))
								{
									itemName = shellItem.DisplayName;
								}
							}
						}
						using (ShellItem shellItem2 = new ShellItem(ShellUtils.OpenCopyToDialog(itemName, num, fCopy, view.ExplorerHandle), true))
						{
							if (shellItem2.Available)
							{
								ShellFileOperation.Copy(selectionArray, shellItem2, new ShellFileOperationArgs(fCopy, ShellFileOperation.DefaultPostOperationsCallback, null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default));
							}
							return;
						}
					}
					SystemSounds.Beep.Play2();
				}
				else
				{
					SystemSounds.Beep.Play2();
				}
			}
			finally
			{
				if (selectionArray != null)
				{
					Marshal.ReleaseComObject(selectionArray);
				}
			}
		}

		const int SFVS_SELECT_NONE = 0;

		const int SFVS_SELECT_ALLITEMS = 1;

		const int SFVS_SELECT_INVERT = 2;
	}
}
