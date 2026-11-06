using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class FileOperationSnatcher
	{
		public static bool OnKeyDown(Keys keys, CustomViewBase view, OperationLogger.LogSite site = OperationLogger.LogSite.Unknown)
		{
			try
			{
				SFGAO sfgaoMask = SFGAO.CANCOPY;
				if (keys <= (Keys.RButton | Keys.MButton | Keys.Back | Keys.Space | Keys.Shift))
				{
					if (keys == Keys.Delete || keys == (Keys.RButton | Keys.MButton | Keys.Back | Keys.Space | Keys.Shift))
					{
						if (!Config.Bool(Scts.PlaySoundOnDelete) && !Config.Bool(Scts.LogFileOperations))
						{
							return false;
						}
						sfgaoMask = SFGAO.CANDELETE;
						goto IL_B6;
					}
				}
				else if (keys != (Keys)131139)
				{
					if (keys != (Keys)131158)
					{
						if (keys == (Keys)131160)
						{
							if (!Config.Bool(Scts.PlaySoundOnCut))
							{
								return false;
							}
							sfgaoMask = SFGAO.CANMOVE;
							goto IL_B6;
						}
					}
					else
					{
						if (!Config.Bool(Scts.PlaySoundOnPaste) && !Config.Bool(Scts.LogFileOperations) && !Config.Bool(Scts.CopyCreationTime))
						{
							return false;
						}
						goto IL_B6;
					}
				}
				else
				{
					if (!Config.Bool(Scts.PlaySoundOnCopy))
					{
						return false;
					}
					goto IL_B6;
				}
				return false;
				IL_B6:
				if (!MenuUtility.InMenuLoop && view.ListViewHandle == PInvoke.GetFocus())
				{
					if (keys == (Keys)131158)
					{
						using (ShellItem shellItem = view.ShellItem)
						{
							if (shellItem.Available && !shellItem.IsReadOnly && ShellMethods.ClipboardContainsFileDropList(true, true))
							{
								if (Config.Bool(Scts.LogFileOperations) || Config.Bool(Scts.CopyCreationTime))
								{
									if (Config.Bool(Scts.PlaySoundOnPaste))
									{
										FileOperationSound.Play(OperationSound.Paste, false, false);
									}
									view.Paste(site);
									return true;
								}
								FileOperationSound.Play(OperationSound.Paste, false, false);
							}
							goto IL_23C;
						}
					}
					IShellView shellView = view.ShellView;
					IShellItemArray shellItemArray = null;
					try
					{
						IFolderView folderView = shellView as IFolderView;
						if (folderView != null && folderView.GetShellItemArray(SVGIO.SELECTION, out shellItemArray) == 0)
						{
							SFGAO sfgao;
							if (shellItemArray.GetAttributes(SIATTRIBFLAGS.AND, sfgaoMask, out sfgao) != 0)
							{
								return false;
							}
							if (keys <= (Keys.RButton | Keys.MButton | Keys.Back | Keys.Space | Keys.Shift))
							{
								if (keys == Keys.Delete || keys == (Keys.RButton | Keys.MButton | Keys.Back | Keys.Space | Keys.Shift))
								{
									FileOperationOptions opt = (keys == (Keys.RButton | Keys.MButton | Keys.Back | Keys.Space | Keys.Shift)) ? FileOperationOptions.Nuke : FileOperationOptions.Normal;
									if (ShellFileOperation.Delete(shellItemArray, view.ListViewHandle, opt, site))
									{
										if (Config.Bool(Scts.PlaySoundOnDelete))
										{
											FileOperationSound.Play(OperationSound.Delete, false, false);
										}
										if (view.VistaLayout)
										{
											folderView.SelectItem(0, SVSIF.SELECT | SVSIF.DESELECTOTHERS);
											folderView.SelectItem(0, SVSIF.DESELECTOTHERS);
										}
										return true;
									}
								}
							}
							else if (keys != (Keys)131139)
							{
								if (keys == (Keys)131160)
								{
									FileOperationSound.Play(OperationSound.Cut, false, false);
								}
							}
							else
							{
								FileOperationSound.Play(OperationSound.Copy, false, false);
							}
						}
					}
					finally
					{
						if (shellItemArray != null)
						{
							Marshal.ReleaseComObject(shellItemArray);
						}
						if (shellView != null && view.ReleaseShellView)
						{
							Marshal.ReleaseComObject(shellView);
						}
					}
				}
				IL_23C:;
			}
			catch (Exception)
			{
			}
			return false;
		}
	}
}
