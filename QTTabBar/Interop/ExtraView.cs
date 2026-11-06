using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	sealed class ExtraView : CustomViewBase
	{
		public ExtraView(NavigationLog navigationLog, TargetView tv, IntPtr hwndOwner, QTabItemWithView ownerTab)
		{
			base.TargetView = tv;
			this.OwnerTab = ownerTab;
			this.explorerBrowser = new ExplorerBrowser(navigationLog, this, hwndOwner);
			this.explorerBrowser.Dock = DockStyle.Fill;
			this.explorerBrowser.Size = new Size(256, 256);
			bool flag = tv == TargetView.Second;
			this.explorerBrowser.DetailsPaneVisible = (flag ? (!Config.Bool(Scts.ExtraViewNoDetailsPane2nd)) : (!Config.Bool(Scts.ExtraViewNoDetailsPane3rd)));
			this.explorerBrowser.CommandBarVisible = (flag ? Config.Bool(Scts.ExtraViewCommandBar2nd) : Config.Bool(Scts.ExtraViewCommandBar3rd));
			this.explorerBrowser.NavigationPaneEnabled = (flag ? Config.Bool(Scts.ExtraViewTreeVisible2nd) : Config.Bool(Scts.ExtraViewTreeVisible3rd));
			this.explorerBrowser.SetVistaLayout(Config.Bool(Scts.ViewVistaLayout));
		}

		public void Initialize(QSecondViewBar secondViewBar)
		{
			base.ExplorerHandle = ExplorerManager.ThreadExplorerHandle;
			base.TargetView = secondViewBar.TargetView;
		}

		protected override void Dispose(bool disposing)
		{
			if (this.explorerBrowser != null)
			{
				this.explorerBrowser.Dispose();
				this.explorerBrowser = null;
			}
			if (this.ShellView != null)
			{
				QMarshal.ReleaseComObject(this.ShellView);
				this.ShellView = null;
			}
			base.Dispose(disposing);
		}

		public QTabItemWithView OwnerTab { get; set; }

		public ExplorerBrowser BrowserControl
		{
			get
			{
				return this.explorerBrowser;
			}
		}

		public override IShellBrowser ShellBrowser
		{
			get
			{
				if (this.shellBrowser == null)
				{
					this.shellBrowser = this.explorerBrowser.ShellBrowser;
				}
				return this.shellBrowser;
			}
			protected set
			{
			}
		}

		public override bool ReleaseShellView
		{
			get
			{
				return false;
			}
		}

		public override bool Focused
		{
			get
			{
				return this.explorerBrowser.Focused || (PathString.IsUnderControlPanel(base.Path) && PInvoke.GetFocus() == WindowUtil.GetControlPanelView(this.shellBrowser));
			}
		}

		public override NavigationPane NavigationPane
		{
			get
			{
				return this.explorerBrowser.NavigationPane;
			}
		}

		public override void OnViewCreated(IShellView shellView)
		{
			if (this.ShellView != null)
			{
				QMarshal.ReleaseComObject(this.ShellView);
				this.ShellView = null;
			}
			this.ShellView = shellView;
			IntPtr listViewHandle;
			IntPtr shellViewHandle;
			base.VistaLayout = WindowUtil.GetListView(this.ShellView, out listViewHandle, out shellViewHandle);
			base.ListViewHandle = listViewHandle;
			base.ShellViewHandle = shellViewHandle;
			base.Initialize();
			if (base.VistaLayout && QEnvironment.RightToLeft)
			{
				this.compatibleView.ExStyle |= 4202496;
			}
			if (!this.fFirstViewCreated)
			{
				this.fFirstViewCreated = true;
				bool perMonitorDpiIsSupported = DpiManager.PerMonitorDpiIsSupported;
			}
		}

		public override void OnNavigationComplete(IntPtr pidlFolder, string url = null)
		{
			base.OnNavigationComplete(pidlFolder, null);
			if (base.VistaLayout && Config.Bool(Scts.ViewWatermarking))
			{
				base.RefreshViewWatermark(false);
			}
		}

		public override void OnContentEnumerationComplete()
		{
			this.OwnerTab.EventProxy.OnContentEnumerationComplete(this.OwnerTab);
			base.OnContentEnumerationComplete();
		}

		public void NotifyNavigationFailure(string path)
		{
			ExtraViewEventProxy eventProxy = this.OwnerTab.EventProxy;
			if (eventProxy == null)
			{
				return;
			}
			eventProxy.OnNavigationFailed(this.OwnerTab, new NavigationFailedEventArgs
			{
				Path = path
			});
		}

		public override void OnFocusChanged(bool fGotFocus, IntPtr hwnd)
		{
			bool flag = Config.Bool(Scts.ViewNoFocusedBorder);
			this.explorerBrowser.BorderColor = (QEnvironment.LaterThan7 ? (QEnvironment.InNightMode ? ShellColors.ViewBack : SystemColors.Window) : (flag ? SystemColors.Window : (fGotFocus ? Color.Gray : Color.Silver)));
			if (!flag)
			{
				this.BorderColor = ColorTranslator.FromWin32(fGotFocus ? Config.ListViewFocusedBorderColor : Config.ListViewBorderColor);
			}
			else if (QEnvironment.InNightMode)
			{
				this.BorderColor = (fGotFocus ? ShellColors.Border : ShellColors.ViewBack);
			}
			base.OnFocusChanged(fGotFocus, hwnd);
		}

		protected override bool OnMouseWheelWithControlKey(bool fForward)
		{
			switch (base.ViewMode)
			{
			case FOLDERVIEWMODE.FVM_ICON:
			case FOLDERVIEWMODE.FVM_SMALLICON:
				this.IncrementIconSize(fForward);
				break;
			case FOLDERVIEWMODE.FVM_LIST:
				if (fForward)
				{
					IFolderView2 folderView = this.ShellView as IFolderView2;
					if (folderView != null)
					{
						folderView.SetViewModeAndIconSize(FOLDERVIEWMODE.FVM_SMALLICON, 16);
					}
				}
				else
				{
					base.ViewMode = FOLDERVIEWMODE.FVM_DETAILS;
				}
				break;
			case FOLDERVIEWMODE.FVM_DETAILS:
				if (fForward)
				{
					base.ViewMode = FOLDERVIEWMODE.FVM_LIST;
				}
				else
				{
					base.ViewMode = FOLDERVIEWMODE.FVM_TILE;
				}
				break;
			case FOLDERVIEWMODE.FVM_TILE:
				if (fForward)
				{
					base.ViewMode = FOLDERVIEWMODE.FVM_DETAILS;
				}
				else
				{
					base.ViewMode = FOLDERVIEWMODE.FVM_CONTENT;
				}
				break;
			case FOLDERVIEWMODE.FVM_CONTENT:
				if (fForward)
				{
					base.ViewMode = FOLDERVIEWMODE.FVM_TILE;
				}
				break;
			}
			return true;
		}

		public unsafe bool ProcessViewKey(MSG* msg)
		{
			return this.explorerBrowser.ProcessViewKey(msg);
		}

		public void OnViewUpdating(QSecondViewBar secondViewBar)
		{
			bool flag = secondViewBar.TargetView == TargetView.Second;
			this.explorerBrowser.DetailsPaneVisible = (flag ? (!Config.Bool(Scts.ExtraViewNoDetailsPane2nd)) : (!Config.Bool(Scts.ExtraViewNoDetailsPane3rd)));
			this.explorerBrowser.CommandBarVisible = (flag ? Config.Bool(Scts.ExtraViewCommandBar2nd) : Config.Bool(Scts.ExtraViewCommandBar3rd));
		}

		protected override void OnDpiChanged(int dpi)
		{
		}

		public override int BrowseTo(IntPtr pidl, bool fRelative = false, bool fNoSound = false, bool fNoFocus = false)
		{
			int result;
			using (ShellItem shellItem = new ShellItem(pidl, false))
			{
				result = this.explorerBrowser.BrowseTo(shellItem, fRelative, fNoSound, fNoFocus);
			}
			return result;
		}

		public override int BrowseTo(ShellItem shellItem, SBSP flags = SBSP.DEFBROWSER)
		{
			return this.explorerBrowser.BrowseTo(shellItem, false, flags.HasFlag(SBSP.PLAYNOSOUND), flags.HasFlag(SBSP.ACTIVATE_NOFOCUS));
		}

		public void GoUp()
		{
			this.explorerBrowser.GoUp();
		}

		protected override bool Browsable(ViewSyncAction action)
		{
			if (ExplorerManager.ThreadInstance.Toolbars.IsExtraViewAvailable(base.TargetView))
			{
				if (action == ViewSyncAction.GoingBack)
				{
					NavigationLog navigationLog = this.explorerBrowser.NavigationLog;
					return ((navigationLog != null) ? new bool?(navigationLog.CanTravel(true)) : null).GetValueOrDefault();
				}
				if (action == ViewSyncAction.GoingForward)
				{
					NavigationLog navigationLog2 = this.explorerBrowser.NavigationLog;
					return ((navigationLog2 != null) ? new bool?(navigationLog2.CanTravel(false)) : null).GetValueOrDefault();
				}
			}
			return true;
		}

		void IncrementIconSize(bool fIncrement)
		{
			IFolderView2 folderView = this.ShellView as IFolderView2;
			if (folderView != null)
			{
				FOLDERVIEWMODE folderviewmode;
				int iconSize;
				if (MCR.SUCCEEDED(folderView.GetViewModeAndIconSize(out folderviewmode, out iconSize)))
				{
					if (fIncrement)
					{
						int num = CustomViewBase.IconSizeTable.FirstOrDefault((int s) => s > iconSize);
						if (num != 0)
						{
							FOLDERVIEWMODE uViewMode = FOLDERVIEWMODE.FVM_SMALLICON;
							if (num > 31)
							{
								uViewMode = FOLDERVIEWMODE.FVM_ICON;
							}
							folderView.SetViewModeAndIconSize(uViewMode, num);
							return;
						}
					}
					else
					{
						int num2 = CustomViewBase.IconSizeTable.LastOrDefault((int s) => s < iconSize);
						if (num2 != 0)
						{
							FOLDERVIEWMODE uViewMode2 = FOLDERVIEWMODE.FVM_SMALLICON;
							if (num2 > 31)
							{
								uViewMode2 = FOLDERVIEWMODE.FVM_ICON;
							}
							folderView.SetViewModeAndIconSize(uViewMode2, num2);
							return;
						}
						folderView.SetCurrentViewMode(FOLDERVIEWMODE.FVM_LIST);
					}
				}
			}
		}

		public void ForceFocus()
		{
			this.explorerBrowser.ForceFocus();
		}

		public override void InvokeMenuCommand(ExplorerMenuCommand command)
		{
			ExplorerMenuCommandHelper.Invoke(command, this);
		}

		protected override void SetView(QFolderViewMode viewMode)
		{
			FOLDERVIEWMODE uViewMode = FOLDERVIEWMODE.FVM_ICON;
			int iImageSize = -1;
			switch (viewMode)
			{
			case QFolderViewMode.ExtraLargeIcon:
				uViewMode = FOLDERVIEWMODE.FVM_ICON;
				iImageSize = 256;
				break;
			case QFolderViewMode.LargeIcon:
				uViewMode = FOLDERVIEWMODE.FVM_ICON;
				iImageSize = 96;
				break;
			case QFolderViewMode.Icon:
				uViewMode = FOLDERVIEWMODE.FVM_ICON;
				iImageSize = 48;
				break;
			case QFolderViewMode.SmallIcon:
				uViewMode = FOLDERVIEWMODE.FVM_SMALLICON;
				iImageSize = 16;
				break;
			case QFolderViewMode.List:
				uViewMode = FOLDERVIEWMODE.FVM_LIST;
				break;
			case QFolderViewMode.Details:
				uViewMode = FOLDERVIEWMODE.FVM_DETAILS;
				break;
			case QFolderViewMode.Tile:
				uViewMode = FOLDERVIEWMODE.FVM_TILE;
				break;
			case QFolderViewMode.Content:
				uViewMode = FOLDERVIEWMODE.FVM_CONTENT;
				break;
			}
			IFolderView2 folderView = this.ShellView as IFolderView2;
			if (folderView != null)
			{
				folderView.SetViewModeAndIconSize(uViewMode, iImageSize);
			}
		}

		public override void OnSettingChanged()
		{
			this.explorerBrowser.SetVistaLayout(Config.Bool(Scts.ViewVistaLayout));
			this.explorerBrowser.OnSettingChanged();
		}

		[Conditional("DEBUG")]
		public void DebugExtra()
		{
		}

		ExplorerBrowser explorerBrowser;

		IShellBrowser shellBrowser;

		bool fFirstViewCreated;
	}
}
