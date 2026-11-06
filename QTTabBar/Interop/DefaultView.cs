using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using SHDocVw;

namespace QTTabBarLib.Interop
{
	sealed class DefaultView : CustomViewBase
	{
		public DefaultView(ExplorerManager explorerManager)
		{
			base.ExplorerHandle = explorerManager.ExplorerHandle;
			this.ShellBrowser = explorerManager.ShellBrowser;
			base.TargetView = TargetView.Default;
			new ComAwareEventInfo(typeof(DWebBrowserEvents2_Event), "NavigateComplete2").AddEventHandler(explorerManager.Explorer, new DWebBrowserEvents2_NavigateComplete2EventHandler(this, (UIntPtr)ldftn(Explorer_NavigateComplete2)));
			new ComAwareEventInfo(typeof(DWebBrowserEvents2_Event), "NavigateError").AddEventHandler(explorerManager.Explorer, new DWebBrowserEvents2_NavigateErrorEventHandler(this, (UIntPtr)ldftn(Explorer_NavigateError)));
		}

		void Explorer_NavigateComplete2(object pDisp, ref object URL)
		{
			using (ShellItem shellItem = this.ShellItem)
			{
				this.OnNavigationComplete(shellItem, (string)URL);
			}
		}

		void Explorer_NavigateError(object pDisp, ref object URL, ref object Frame, ref object StatusCode, ref bool Cancel)
		{
			this.OnNavigationFailed(IntPtr.Zero, 0, (string)URL, StatusCode);
		}

		public override IShellView ShellView
		{
			get
			{
				IShellView result;
				if (this.ShellBrowser.QueryActiveShellView(out result) == 0)
				{
					return result;
				}
				return null;
			}
			protected set
			{
				throw new InvalidOperationException("Setting a value to this property is not allowed.");
			}
		}

		public override void OnViewCreated(IShellView shellView)
		{
			try
			{
				PreviewTip.Hide(IntPtr.Zero, true);
				IntPtr listViewHandle;
				IntPtr shellViewHandle;
				base.VistaLayout = WindowUtil.GetListView(this.ShellBrowser, out listViewHandle, out shellViewHandle);
				base.ListViewHandle = listViewHandle;
				base.ShellViewHandle = shellViewHandle;
				ExplorerManager.ThreadInstance.PreviousMarkedItem = null;
				base.Initialize();
				if (QEnvironment.LaterThan7)
				{
					this.OnFocusChanged(true, IntPtr.Zero);
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public override bool ReleaseShellView
		{
			get
			{
				return true;
			}
		}

		public override bool Focused
		{
			get
			{
				IShellView shellView = this.ShellView;
				bool result;
				try
				{
					IInputObject inputObject = shellView as IInputObject;
					if (inputObject != null)
					{
						if (inputObject.HasFocusIO() == 0)
						{
							result = true;
						}
						else
						{
							result = WindowUtil.ControlPanelHasFocus(this.ShellBrowser);
						}
					}
					else
					{
						result = false;
					}
				}
				finally
				{
					if (shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
				return result;
			}
		}

		public override void OnFocusChanged(bool fGotFocus, IntPtr hwnd)
		{
			if (!Config.Bool(Scts.ViewNoFocusedBorder))
			{
				this.BorderColor = ColorTranslator.FromWin32(fGotFocus ? Config.ListViewFocusedBorderColor : Config.ListViewBorderColor);
			}
			base.OnFocusChanged(fGotFocus, hwnd);
		}

		public override void InvokeMenuCommand(ExplorerMenuCommand command)
		{
			if (command == ExplorerMenuCommand.Paste && Config.Bool(Scts.CopyCreationTime))
			{
				if (ShellMethods.ClipboardContainsFileDropList(true, true))
				{
					using (ShellItem shellItem = this.ShellItem)
					{
						FileOperationSound.Play(OperationSound.Paste, false, false);
						shellItem.PasteInto(OperationLogger.LogSite.Unknown);
					}
				}
				return;
			}
			switch (command)
			{
			case ExplorerMenuCommand.Cut:
				FileOperationSound.Play(OperationSound.Cut, false, false);
				break;
			case ExplorerMenuCommand.Copy:
				FileOperationSound.Play(OperationSound.Copy, false, false);
				break;
			case ExplorerMenuCommand.Paste:
			case ExplorerMenuCommand.PasteShortcut:
				if (ShellMethods.ClipboardContainsFileDropList(true, true))
				{
					FileOperationSound.Play(OperationSound.Paste, false, false);
				}
				break;
			}
			IntPtr hWnd = base.ShellTabWindowHandle;
			if (QEnvironment.IsWindows10AndLater && (command == ExplorerMenuCommand.Undo || command == ExplorerMenuCommand.Redo))
			{
				hWnd = base.ShellViewHandle;
			}
			PInvoke.SendMessage(hWnd, 273, (IntPtr)((int)command), IntPtr.Zero);
			if (command == ExplorerMenuCommand.Delete)
			{
				FileOperationSound.Play(OperationSound.Delete, false, false);
			}
		}

		protected override void SetView(QFolderViewMode viewMode)
		{
			ExplorerMenuCommand command;
			switch (viewMode)
			{
			case QFolderViewMode.ExtraLargeIcon:
				command = ExplorerMenuCommand.ExtraLargeIcon;
				break;
			case QFolderViewMode.LargeIcon:
				command = ExplorerMenuCommand.LargeIcon;
				break;
			case QFolderViewMode.Icon:
				command = ExplorerMenuCommand.Icon;
				break;
			case QFolderViewMode.SmallIcon:
				command = ExplorerMenuCommand.SmallIcon;
				break;
			case QFolderViewMode.List:
				command = ExplorerMenuCommand.List;
				break;
			default:
				command = ExplorerMenuCommand.Details;
				break;
			case QFolderViewMode.Tile:
				command = ExplorerMenuCommand.Tiles;
				break;
			case QFolderViewMode.Content:
				command = ExplorerMenuCommand.Contents;
				break;
			}
			this.InvokeMenuCommand(command);
		}

		public override int BrowseTo(IntPtr pidl, bool fRelative = false, bool fNoSound = false, bool fNoFocus = false)
		{
			SBSP sbsp = (fRelative ? SBSP.RELATIVE : SBSP.DEFBROWSER) | SBSP.SAMEBROWSER;
			if (fNoSound || Config.Get(Scts.PlaySoundOnNavigation) == 2)
			{
				sbsp |= SBSP.PLAYNOSOUND;
			}
			if (fNoFocus)
			{
				sbsp |= SBSP.MinimumOptionsWithoutFocus;
			}
			return this.ShellBrowser.BrowseObject(pidl, sbsp);
		}

		public override int BrowseTo(ShellItem shellItem, SBSP flags = SBSP.SAMEBROWSER)
		{
			return this.ShellBrowser.BrowseObject(shellItem, flags & ~SBSP.RELATIVE);
		}

		protected override bool Browsable(ViewSyncAction action)
		{
			if (ExplorerManager.ThreadInstance.Toolbars.IsTabBarAvailable)
			{
				if (action == ViewSyncAction.GoingBack)
				{
					QTabItem activeTabBase = ExplorerManager.ThreadInstance.Toolbars.TabBar.ActiveTabBase;
					bool? flag;
					if (activeTabBase == null)
					{
						flag = null;
					}
					else
					{
						NavigationLog navigationLog = activeTabBase.NavigationLog;
						flag = ((navigationLog != null) ? new bool?(navigationLog.CanNavigateBackward) : null);
					}
					bool? flag2 = flag;
					return flag2.GetValueOrDefault();
				}
				if (action == ViewSyncAction.GoingForward)
				{
					QTabItem activeTabBase2 = ExplorerManager.ThreadInstance.Toolbars.TabBar.ActiveTabBase;
					bool? flag3;
					if (activeTabBase2 == null)
					{
						flag3 = null;
					}
					else
					{
						NavigationLog navigationLog2 = activeTabBase2.NavigationLog;
						flag3 = ((navigationLog2 != null) ? new bool?(navigationLog2.CanNavigateForward) : null);
					}
					bool? flag2 = flag3;
					return flag2.GetValueOrDefault();
				}
			}
			return true;
		}

		protected override void OnLeftClick(Message msg)
		{
			try
			{
				if (!base.VistaLayout && (((int)((long)msg.WParam) & 4) == 0 || ExplorerManager.ThreadInstance.PreviousMarkedItem == null))
				{
					bool flag;
					using (ShellItem shellItem = new ShellItem(base.GetPIDLFromMouseEvent(msg, out flag), true))
					{
						if (shellItem.Available)
						{
							ExplorerManager.ThreadInstance.PreviousMarkedItem = (ItemIDList)ShellMethods.GetIDLData(shellItem.LastPIDL);
						}
						else
						{
							ExplorerManager.ThreadInstance.PreviousMarkedItem = null;
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		public override NavigationPane NavigationPane
		{
			get
			{
				ExplorerManager threadInstance = ExplorerManager.ThreadInstance;
				if (threadInstance == null)
				{
					return null;
				}
				return threadInstance.NavigationPane;
			}
		}
	}
}
