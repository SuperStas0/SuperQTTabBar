using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("E3953B73-E529-48F2-A934-3593DB7FFB55")]
	public class DynamicVerbInvocation : IObjectWithSite, IShellExtInit, IContextMenu
	{
		void OnVerbInvoked(ShellContextMenuVerb verb, Point pntInvoked)
		{
			switch (verb)
			{
			case ShellContextMenuVerb.CopyToTab:
			case ShellContextMenuVerb.MoveToTab:
			case ShellContextMenuVerb.LinkInTab:
			case ShellContextMenuVerb.CopyToFolder:
			case ShellContextMenuVerb.MoveToFolder:
				PInvoke.PostMessage(this.hwndSite, RegisteredMessage.ShellContextmenuHandler, (int)verb, 0);
				return;
			case ShellContextMenuVerb.CopyFromFolder:
			case ShellContextMenuVerb.MoveFromFolder:
			case ShellContextMenuVerb.LinkFromFolder:
				using (ShellItem shellItem = new ShellItem(this.pidlFolder, false))
				{
					if (shellItem.Available)
					{
						ShellFileOperation.CopyFrom(shellItem, this.hwndSite, DynamicVerbInvocation.EffectFromVerb(verb), null, DynamicVerbInvocation.DialogStringResources);
					}
					return;
				}
				break;
			case ShellContextMenuVerb.CopySkeltonToTab:
				if (this.Source == VerbSource.DefaultView || this.Source == VerbSource.ExtraView)
				{
					PInvoke.PostMessage(this.hwndSite, RegisteredMessage.ShellContextmenuHandler, (int)verb, 0);
					return;
				}
				this.CopySkeltonTo();
				return;
			case ShellContextMenuVerb.SynchronizeFolder:
			case ShellContextMenuVerb.Tools:
				return;
			case ShellContextMenuVerb.StartRename:
				PInvoke.PostMessage(this.hwndSite, RegisteredMessage.ShellContextmenuHandler, (int)verb, (int)MCR.MAKELPARAM(0, this.ItemMenu ? 1 : 0));
				return;
			case ShellContextMenuVerb.PasteInto:
				ShellUtils.PasteInto(this.lstSelectedPidls, this.hwndSite);
				return;
			case ShellContextMenuVerb.ComputeHash:
			case ShellContextMenuVerb.SendHashToClipboard:
			case ShellContextMenuVerb.AnlyzeDirectory:
			case ShellContextMenuVerb.EditAttributes:
				break;
			case ShellContextMenuVerb.CreateSymbolicLink:
			{
				Point pntLocation = Point.Empty;
				VerbSource source = this.Source;
				IWin32Window window;
				if (source - VerbSource.DefaultView > 1)
				{
					if (source != VerbSource.Desktop)
					{
						window = null;
					}
					else
					{
						pntLocation = pntInvoked;
						window = new Win32Window(this.hwndSite);
					}
				}
				else
				{
					window = new Win32Window(ExplorerManager.ThreadExplorerHandle);
				}
				if (this.lstSelectedPidls.Count > 0)
				{
					using (ShellItem shellItem2 = new ShellItem(this.lstSelectedPidls[0], false))
					{
						Link.CreateFromPath(shellItem2.Path, window, pntLocation);
						return;
					}
				}
				Link.CreateFromPath(null, window, pntLocation);
				return;
			}
			default:
				return;
			}
			PInvoke.PostMessage(this.hwndSite, RegisteredMessage.ShellContextmenuHandler, (int)verb, (int)MCR.MAKELPARAM(0, this.ItemMenu ? 1 : 0));
		}

		void CopySkeltonTo()
		{
			using (ShellItem shellItem = this.currentShellItem())
			{
				using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
				{
					if (shellItem.HasPath)
					{
						folderBrowserDialog.SelectedPath = shellItem.Path;
					}
					if (DialogResult.OK == folderBrowserDialog.ShowDialog(new Win32Window(this.hwndSite)))
					{
						foreach (IntPtr pidl in this.lstSelectedPidls)
						{
							using (ShellItem shellItem2 = new ShellItem(pidl, false))
							{
								if (shellItem2.HasPath)
								{
									FileOperationHelper.CopyFolderSkelton(shellItem2.Path, folderBrowserDialog.SelectedPath, new Win32Window(this.hwndSite), true);
								}
							}
						}
					}
				}
			}
		}

		ShellItem currentShellItem()
		{
			object obj = null;
			ShellItem result;
			try
			{
				_IServiceProvider iserviceProvider = this.site as _IServiceProvider;
				if (iserviceProvider != null && MCR.SUCCEEDED(iserviceProvider.QueryService(COMGUIDS.SID_SShellBrowser, COMGUIDS.IID_IShellBrowser, out obj)))
				{
					IShellBrowser shellBrowser = obj as IShellBrowser;
					if (shellBrowser != null)
					{
						IShellView shellView = null;
						try
						{
							if (MCR.SUCCEEDED(shellBrowser.QueryActiveShellView(out shellView)))
							{
								return new ShellItem(shellView.GetCurFolder(), true);
							}
						}
						finally
						{
							if (shellView != null)
							{
								Marshal.ReleaseComObject(shellView);
							}
						}
					}
				}
				result = new ShellItem(IntPtr.Zero, true);
			}
			finally
			{
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
			}
			return result;
		}

		void CleanUp()
		{
			if (this.pidlFolder != IntPtr.Zero)
			{
				PInvoke.CoTaskMemFree(this.pidlFolder);
				this.pidlFolder = IntPtr.Zero;
			}
			if (this.lstSelectedPidls.Count > 0)
			{
				this.lstSelectedPidls.FreePidls();
				this.lstSelectedPidls.Clear();
			}
			if (this.hMenuPopupSub != IntPtr.Zero)
			{
				PInvoke.DestroyMenu(this.hMenuPopupSub);
				this.hMenuPopupSub = IntPtr.Zero;
			}
			if (this.hMenuPopup != IntPtr.Zero)
			{
				PInvoke.DestroyMenu(this.hMenuPopup);
				this.hMenuPopup = IntPtr.Zero;
			}
			this.offset = 0U;
		}

		DynamicVerbInvocation.VerbTargetState GetTargetState()
		{
			DynamicVerbInvocation.VerbTargetState verbTargetState = (DynamicVerbInvocation.VerbTargetState)0;
			foreach (IntPtr pidl in this.lstSelectedPidls)
			{
				using (ShellItem shellItem = new ShellItem(pidl, false))
				{
					if (shellItem.IsFolder && !shellItem.IsFileSystemFile)
					{
						verbTargetState |= DynamicVerbInvocation.VerbTargetState.Directory;
					}
					else
					{
						verbTargetState |= DynamicVerbInvocation.VerbTargetState.File;
					}
				}
				if (verbTargetState == (DynamicVerbInvocation.VerbTargetState.Directory | DynamicVerbInvocation.VerbTargetState.File))
				{
					break;
				}
			}
			return verbTargetState;
		}

		bool ItemMenu { get; set; }

		static FileOperationVerb EffectFromVerb(ShellContextMenuVerb verb)
		{
			switch (verb)
			{
			case ShellContextMenuVerb.CopyToTab:
			case ShellContextMenuVerb.CopyToFolder:
			case ShellContextMenuVerb.CopyFromFolder:
				return FileOperationVerb.Copy;
			case ShellContextMenuVerb.MoveToTab:
			case ShellContextMenuVerb.MoveToFolder:
			case ShellContextMenuVerb.MoveFromFolder:
				return FileOperationVerb.Move;
			case ShellContextMenuVerb.LinkInTab:
			case ShellContextMenuVerb.LinkFromFolder:
				return FileOperationVerb.Link;
			default:
				return FileOperationVerb.Copy;
			}
		}

		static string[] MenuStringResources
		{
			get
			{
				if (DynamicVerbInvocation.menuStringResouces == null)
				{
					DynamicVerbInvocation.menuStringResouces = ShellExtHelper.LoadStringResources(true);
				}
				return DynamicVerbInvocation.menuStringResouces;
			}
		}

		static string[] DialogStringResources
		{
			get
			{
				if (DynamicVerbInvocation.dialogStringResources == null)
				{
					DynamicVerbInvocation.dialogStringResources = ShellExtHelper.LoadStringResources(false);
				}
				return DynamicVerbInvocation.dialogStringResources;
			}
		}

		IntPtr CreatePopupMenu(uint idCmdLast, out uint lastID)
		{
			IntPtr intPtr = PInvoke.CreatePopupMenu();
			DynamicVerbInvocation.VerbTargetState targetState = this.GetTargetState();
			IList<IntPtr> list = this.lstSelectedPidls;
			bool flag = list != null && list.Count > 1;
			lastID = this.offset;
			uint num = this.offset;
			ShellContextMenuVerb[] array = this.ItemMenu ? DynamicVerbInvocation.ItemMenuCommands : DynamicVerbInvocation.ViewBackgroundMenuCommands;
			for (int i = 0; i < array.Length; i++)
			{
				switch (array[i])
				{
				case ShellContextMenuVerb.CopyToTab:
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION, num++, DynamicVerbInvocation.MenuStringResources[1]);
					break;
				case ShellContextMenuVerb.MoveToTab:
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION, num++, DynamicVerbInvocation.MenuStringResources[2]);
					break;
				case ShellContextMenuVerb.LinkInTab:
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION, num++, DynamicVerbInvocation.MenuStringResources[3]);
					break;
				case ShellContextMenuVerb.CopyToFolder:
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION, num++, DynamicVerbInvocation.MenuStringResources[4]);
					break;
				case ShellContextMenuVerb.MoveToFolder:
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION, num++, DynamicVerbInvocation.MenuStringResources[5]);
					break;
				case ShellContextMenuVerb.CopyFromFolder:
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION, num++, DynamicVerbInvocation.MenuStringResources[7]);
					break;
				case ShellContextMenuVerb.MoveFromFolder:
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION, num++, DynamicVerbInvocation.MenuStringResources[8]);
					break;
				case ShellContextMenuVerb.LinkFromFolder:
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION, num++, DynamicVerbInvocation.MenuStringResources[9]);
					break;
				case ShellContextMenuVerb.CopySkeltonToTab:
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION | ((targetState == DynamicVerbInvocation.VerbTargetState.Directory) ? MenuFlags.BYCOMMAND : MenuFlags.GRAYED), num++, DynamicVerbInvocation.MenuStringResources[10]);
					break;
				case ShellContextMenuVerb.PasteInto:
				{
					MenuFlags menuFlags = (targetState.HasFlag(DynamicVerbInvocation.VerbTargetState.Directory) && ShellMethods.ClipboardContainsFileDropList(true, true)) ? MenuFlags.BYCOMMAND : MenuFlags.GRAYED;
					int[] shortcutKeys = Config.ShortcutKeys;
					int num2 = (shortcutKeys != null && shortcutKeys.Length > 137) ? Config.ShortcutKeys[137] : 0;
					string str = KeyShortcuts.Enabled(num2) ? ("\t" + KeyShortcuts.ToMenuString(num2)) : string.Empty;
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION | menuFlags, num++, DynamicVerbInvocation.MenuStringResources[12] + str);
					break;
				}
				case ShellContextMenuVerb.Tools:
					this.hMenuPopupSub = PInvoke.CreatePopupMenu();
					PInvoke.InsertMenu(this.hMenuPopupSub, -1, MenuFlags.BYPOSITION, num++, DynamicVerbInvocation.MenuStringResources[11]);
					PInvoke.InsertMenu(this.hMenuPopupSub, -1, MenuFlags.BYPOSITION | ((targetState == DynamicVerbInvocation.VerbTargetState.Directory) ? MenuFlags.GRAYED : MenuFlags.BYCOMMAND), num++, DynamicVerbInvocation.MenuStringResources[14]);
					PInvoke.InsertMenu(this.hMenuPopupSub, -1, MenuFlags.BYPOSITION | ((targetState == DynamicVerbInvocation.VerbTargetState.Directory) ? MenuFlags.GRAYED : MenuFlags.BYCOMMAND), num++, DynamicVerbInvocation.MenuStringResources[15]);
					PInvoke.InsertMenu(this.hMenuPopupSub, -1, MenuFlags.BYPOSITION, num++, DynamicVerbInvocation.MenuStringResources[16]);
					PInvoke.InsertMenu(this.hMenuPopupSub, -1, MenuFlags.BYPOSITION, num++, DynamicVerbInvocation.MenuStringResources[17]);
					PInvoke.InsertMenu(this.hMenuPopupSub, -1, MenuFlags.BYPOSITION | (flag ? MenuFlags.GRAYED : MenuFlags.BYCOMMAND), num++, DynamicVerbInvocation.MenuStringResources[18]);
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION | MenuFlags.POPUP, this.hMenuPopupSub, DynamicVerbInvocation.MenuStringResources[13]);
					break;
				case ShellContextMenuVerb.Separator:
					PInvoke.InsertMenu(intPtr, -1, MenuFlags.BYPOSITION | MenuFlags.SEPARATOR, IntPtr.Zero, null);
					break;
				}
				lastID = num;
				if (lastID >= idCmdLast)
				{
					break;
				}
			}
			return intPtr;
		}

		static bool AlreadyInserted(IntPtr hMenu)
		{
			int menuItemCount = PInvoke.GetMenuItemCount(hMenu);
			for (int i = 0; i < menuItemCount; i++)
			{
				int menuString = PInvoke.GetMenuString(hMenu, i, IntPtr.Zero, 0, 1024);
				if (menuString > 0)
				{
					IntPtr intPtr = Marshal.AllocCoTaskMem(menuString * 2 + 2);
					try
					{
						if (PInvoke.GetMenuString(hMenu, i, intPtr, menuString + 1, 1024) > 0 && Marshal.PtrToStringUni(intPtr) == DynamicVerbInvocation.MenuStringResources[0])
						{
							return true;
						}
					}
					finally
					{
						if (intPtr != IntPtr.Zero)
						{
							Marshal.FreeCoTaskMem(intPtr);
						}
					}
				}
			}
			return false;
		}

		static ShellContextMenuVerb[] ItemMenuCommands
		{
			get
			{
				return new ShellContextMenuVerb[]
				{
					ShellContextMenuVerb.Tools,
					ShellContextMenuVerb.Separator,
					ShellContextMenuVerb.CopyToTab,
					ShellContextMenuVerb.MoveToTab,
					ShellContextMenuVerb.LinkInTab,
					ShellContextMenuVerb.Separator,
					ShellContextMenuVerb.CopyToFolder,
					ShellContextMenuVerb.MoveToFolder,
					ShellContextMenuVerb.Separator,
					ShellContextMenuVerb.CopySkeltonToTab,
					ShellContextMenuVerb.Separator,
					ShellContextMenuVerb.PasteInto
				};
			}
		}

		static ShellContextMenuVerb[] ViewBackgroundMenuCommands
		{
			get
			{
				return new ShellContextMenuVerb[]
				{
					ShellContextMenuVerb.Tools,
					ShellContextMenuVerb.Separator,
					ShellContextMenuVerb.CopyFromFolder,
					ShellContextMenuVerb.MoveFromFolder,
					ShellContextMenuVerb.LinkFromFolder
				};
			}
		}

		static ShellContextMenuVerb[] ItemMenuCommandsTable
		{
			get
			{
				return new ShellContextMenuVerb[]
				{
					ShellContextMenuVerb.StartRename,
					ShellContextMenuVerb.ComputeHash,
					ShellContextMenuVerb.SendHashToClipboard,
					ShellContextMenuVerb.AnlyzeDirectory,
					ShellContextMenuVerb.EditAttributes,
					ShellContextMenuVerb.CreateSymbolicLink,
					ShellContextMenuVerb.CopyToTab,
					ShellContextMenuVerb.MoveToTab,
					ShellContextMenuVerb.LinkInTab,
					ShellContextMenuVerb.CopyToFolder,
					ShellContextMenuVerb.MoveToFolder,
					ShellContextMenuVerb.CopySkeltonToTab,
					ShellContextMenuVerb.PasteInto
				};
			}
		}

		static ShellContextMenuVerb[] ViewBackgroundMenuCommandsTable
		{
			get
			{
				return new ShellContextMenuVerb[]
				{
					ShellContextMenuVerb.StartRename,
					ShellContextMenuVerb.ComputeHash,
					ShellContextMenuVerb.SendHashToClipboard,
					ShellContextMenuVerb.AnlyzeDirectory,
					ShellContextMenuVerb.EditAttributes,
					ShellContextMenuVerb.CreateSymbolicLink,
					ShellContextMenuVerb.CopyFromFolder,
					ShellContextMenuVerb.MoveFromFolder,
					ShellContextMenuVerb.LinkFromFolder
				};
			}
		}

		VerbSource Source { get; set; }

		public int Initialize(IntPtr pidlFolder, System.Runtime.InteropServices.ComTypes.IDataObject pdtobj, IntPtr hkeyProgID)
		{
			try
			{
				this.CleanUp();
				int result = 0;
				if (pidlFolder != IntPtr.Zero)
				{
					this.pidlFolder = PInvoke.ILClone(pidlFolder);
					result = ((this.pidlFolder != IntPtr.Zero) ? 0 : -2147024882);
				}
				if (pdtobj != null)
				{
					List<IntPtr> list = pdtobj.ExtractToPidl();
					if (list != null && list.Count > 0)
					{
						this.lstSelectedPidls = list;
					}
					else
					{
						result = -2147467259;
					}
				}
				return result;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return -2147467259;
		}

		public int SetSite(object pUnkSite)
		{
			try
			{
				this.Source = VerbSource.NA;
				if (this.site != null && pUnkSite == null)
				{
					QMarshal.ReleaseComObject(this.site);
					this.site = null;
					this.CleanUp();
				}
				else
				{
					this.site = pUnkSite;
					IOleWindow oleWindow = this.site as IOleWindow;
					if (oleWindow != null)
					{
						oleWindow.GetWindow(out this.hwndSite);
						if (this.hwndSite != IntPtr.Zero)
						{
							this.Source = ShellExtHelper.MakeSourceFromClassName(this.hwndSite);
							if (this.Source != VerbSource.NA)
							{
								using (Process currentProcess = Process.GetCurrentProcess())
								{
									if (!string.Equals(currentProcess.MainModule.FileName, QEnvironment.ExplorerPath, StringComparison.OrdinalIgnoreCase))
									{
										this.Source = VerbSource.NA;
									}
									else if (this.Source == VerbSource.Desktop && !PInvoke.IsWindow(WindowUtil.GetDesktopToolWindow()))
									{
										this.Source = VerbSource.NA;
									}
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return 0;
		}

		public int GetSite(Guid riid, out IntPtr ppvSite)
		{
			try
			{
				if (this.site != null)
				{
					ppvSite = Marshal.GetIUnknownForObject(this.site);
					return 0;
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			ppvSite = IntPtr.Zero;
			return -2147467259;
		}

		public int QueryContextMenu(IntPtr hMenu, int indexMenu, uint idCmdFirst, uint idCmdLast, CMF uFlags)
		{
			try
			{
				if (this.Source == VerbSource.NA)
				{
					return -2147467259;
				}
				if (DynamicVerbInvocation.AlreadyInserted(hMenu))
				{
					return -2147467259;
				}
				if ((uFlags & CMF.DEFAULTONLY) == CMF.NORMAL && (uFlags & CMF.VERBSONLY) == CMF.NORMAL)
				{
					if (this.hMenuPopup != IntPtr.Zero)
					{
						PInvoke.DestroyMenu(this.hMenuPopup);
						this.hMenuPopup = IntPtr.Zero;
					}
					this.ItemMenu = (this.lstSelectedPidls.Count > 0);
					this.offset = idCmdFirst;
					uint num;
					this.hMenuPopup = this.CreatePopupMenu(idCmdLast, out num);
					if (this.hMenuPopup != IntPtr.Zero)
					{
						PInvoke.InsertMenu(hMenu, indexMenu, MenuFlags.BYPOSITION | MenuFlags.POPUP, this.hMenuPopup, DynamicVerbInvocation.MenuStringResources[0]);
						return MCR.MAKE_HRESULT(0, 0, (int)(num - idCmdFirst + 1U));
					}
				}
				return MCR.MAKE_HRESULT(0, 0, 0);
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return -2147467259;
		}

		public unsafe int InvokeCommand(void* info)
		{
			if (MCR.IS_INTRESOURCE(((CMINVOKECOMMANDINFO*)info)->lpVerb))
			{
				int num = (int)((CMINVOKECOMMANDINFO*)info)->lpVerb;
				ShellContextMenuVerb[] array = this.ItemMenu ? DynamicVerbInvocation.ItemMenuCommandsTable : DynamicVerbInvocation.ViewBackgroundMenuCommandsTable;
				if (array.Length != 0 && -1 < num && num < array.Length)
				{
					Point pntInvoked = Point.Empty;
					if (((CMINVOKECOMMANDINFO*)info)->cbSize == Marshal.SizeOf(typeof(CMINVOKECOMMANDINFOEX)))
					{
						pntInvoked = ((CMINVOKECOMMANDINFOEX*)info)->ptInvoke.ToPoint();
					}
					this.OnVerbInvoked(array[num], pntInvoked);
					return 0;
				}
			}
			return -2147467259;
		}

		public int GetCommandString(IntPtr idCmd, uint uFlags, ref int pwReserved, IntPtr commandstring, uint cch)
		{
			return -2147467263;
		}

		object site;

		IntPtr hwndSite;

		IntPtr pidlFolder;

		IList<IntPtr> lstSelectedPidls = new List<IntPtr>();

		IntPtr hMenuPopup;

		IntPtr hMenuPopupSub;

		static string[] menuStringResouces;

		static string[] dialogStringResources;

		uint offset;

		[Flags]
		enum VerbTargetState
		{
			Directory = 1,
			File = 2
		}
	}
}
