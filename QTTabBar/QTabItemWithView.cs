using System;
using System.Collections.Generic;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class QTabItemWithView : QTabItem
	{
		public QTabItemWithView(QSecondViewBar secondBar, ShellItem shellItem) : this(secondBar, shellItem, null, false)
		{
		}

		QTabItemWithView(QSecondViewBar secondBar, ShellItem shellItem, NavigationLog navigationLog, bool fCloned = false) : base(PathString.MakeDisplayText(shellItem.Path, shellItem.IDL, 64, true), secondBar.TabControl)
		{
			this.OwnerBar = secondBar;
			if (navigationLog != null)
			{
				this.NavigationLog = navigationLog;
			}
			this.fFirstNavigationOnCloned = fCloned;
			this.InitializeView(secondBar.TargetView);
			if (shellItem != null)
			{
				this.View.BrowseTo(shellItem, SBSP.DEFBROWSER);
				if (!fCloned)
				{
					base.ToolTipText = PathString.MakeTooltipText(shellItem.Path, shellItem.IDL);
				}
			}
		}

		QTabItemWithView(NavigationLog navigationLog, bool fLocked, TargetView targetView, string toolTipText = null) : base(navigationLog, fLocked)
		{
			this.fFirstNavigationOnCloned = true;
			this.InitializeView(targetView);
			base.ToolTipText = toolTipText;
			using (ShellItem shellItem = new ShellItem(this.NavigationLog.Current.IDL, false))
			{
				if (shellItem.Available)
				{
					this.View.BrowseTo(shellItem, SBSP.DEFBROWSER);
					if (this.tooltipText == null)
					{
						this.tooltipText = PathString.MakeTooltipText(shellItem.Path, shellItem.IDL);
					}
				}
			}
		}

		void InitializeView(TargetView tv)
		{
			IntPtr hwndOwner = IntPtr.Zero;
			if (this.OwnerBar != null)
			{
				hwndOwner = this.OwnerBar.ViewContainerHWnd;
			}
			this.View = new ExtraView(this.NavigationLog, tv, hwndOwner, this);
			this.View.NavigationComplete += this.View_NavigationComplete;
			this.View.NavigationFailed += this.View_NavigationFailed;
			this.View.ExplorerBrowserEvents += this.View_ExplorerBrowserEvents;
			this.View.CustomViewEvent += this.View_CustomViewEvent;
			this.View.TipControlEvent += this.View_TipControlEvent;
			this.View.Scrolled += this.View_Scrolled;
		}

		public ExtraViewEventProxy EventProxy { get; set; }

		void View_CustomViewEvent(object sender, CustomViewEventArgs e)
		{
			ExtraViewEventProxy eventProxy = this.EventProxy;
			if (eventProxy == null)
			{
				return;
			}
			eventProxy.OnCustomViewEvent(this, e);
		}

		void View_TipControlEvent(object sender, TipControlEventArgs e)
		{
			ExtraViewEventProxy eventProxy = this.EventProxy;
			if (eventProxy == null)
			{
				return;
			}
			eventProxy.OnTipControlEvent(this, e);
		}

		void View_NavigationComplete(object sender, ExplorerBrowserNavigationEventArgs e)
		{
			if (this.TravelingIDL != null)
			{
				using (ShellItem shellItem = new ShellItem(this.TravelingIDL, false))
				{
					if (!shellItem.Compare(e.ShellItem))
					{
						this.NavigationLog.OnNavigationComplete(e.ShellItem.IDL, null);
					}
				}
				this.TravelingIDL = null;
			}
			else if (!this.fFirstNavigationOnCloned)
			{
				this.NavigationLog.OnNavigationComplete(e.ShellItem.IDL, null);
			}
			base.Text = e.ShellItem.DisplayName;
			base.OnPathChanged();
			ExtraViewEventProxy eventProxy = this.EventProxy;
			if (eventProxy != null)
			{
				eventProxy.OnNavigationComplete(this);
			}
			base.Refresh();
			if (this.NavigationCompleteAction != null)
			{
				Action navigationCompleteAction = this.NavigationCompleteAction;
				this.NavigationCompleteAction = null;
				navigationCompleteAction();
			}
			this.fFirstNavigationOnCloned = false;
		}

		void View_NavigationFailed(object sender, ExplorerBrowserNavigationEventArgs e)
		{
			this.TravelingIDL = null;
			this.NavigationLog.OnNavigationFailed();
			ExtraViewEventProxy eventProxy = this.EventProxy;
			if (eventProxy != null)
			{
				eventProxy.OnNavigationFailed(this, new NavigationFailedEventArgs
				{
					ShellItem = e.ShellItem
				});
			}
			this.NavigationCompleteAction = null;
			this.fFirstNavigationOnCloned = false;
		}

		void View_ExplorerBrowserEvents(object sender, ExplorerBrowserEventArgs e)
		{
			switch (e.Action)
			{
			case ExplorerBrowserEventAction.GoingBack:
				this.GoBackward(1);
				return;
			case ExplorerBrowserEventAction.GoingForward:
				this.GoForward(1);
				return;
			case ExplorerBrowserEventAction.DynamicVerbInvoked:
			{
				ExtraViewEventProxy eventProxy = this.EventProxy;
				if (eventProxy == null)
				{
					return;
				}
				eventProxy.OnDynamicVerbInvoked(e.Message);
				return;
			}
			default:
				return;
			}
		}

		void View_Scrolled(object sender, ViewScrollEventArgs e)
		{
			ExtraViewEventProxy eventProxy = this.EventProxy;
			if (eventProxy == null)
			{
				return;
			}
			eventProxy.OnScrolled(this, e);
		}

		public ExtraView View { get; set; }

		public QSecondViewBar OwnerBar { get; set; }

		public override void OnClose()
		{
			base.OnClose();
			if (this.View != null)
			{
				this.View.Dispose();
				this.View = null;
			}
			this.OwnerBar = null;
		}

		public override QTabItem Duplicate(bool fDeep = false)
		{
			if (this.OwnerBar == null)
			{
				return new QTabItemWithView(this.NavigationLog.Clone(), base.Locked, TargetView.Second, this.tooltipText);
			}
			QTabItem result;
			using (ShellItem shellItem = new ShellItem(this.NavigationLog.Current.IDL, false))
			{
				QTabItemWithView qtabItemWithView = new QTabItemWithView(this.OwnerBar, shellItem, this.NavigationLog.Clone(), true);
				qtabItemWithView.Bounds = base.Bounds;
				qtabItemWithView.comment = base.Comment;
				qtabItemWithView.tooltipText = this.tooltipText;
				qtabItemWithView.tooltipText2 = this.tooltipText2;
				qtabItemWithView.fNowSlowTip = this.fNowSlowTip;
				qtabItemWithView.ImageKey = base.ImageKey;
				qtabItemWithView.status = TabStatus.Cloned;
				if (fDeep)
				{
					qtabItemWithView.fLocked = this.fLocked;
					qtabItemWithView.Group = base.Group;
				}
				base.Hash = (qtabItemWithView.Hash = this.GetHashCode());
				result = qtabItemWithView;
			}
			return result;
		}

		public override void ResetOwner(QTabControl owner, bool fAdd)
		{
			this.OwnerBar = (QSecondViewBar)owner.OwnerToolbar;
			if (this.View != null)
			{
				this.View.TargetView = this.OwnerBar.TargetView;
			}
			if (this.fClosed && this.View == null)
			{
				this.InitializeView(this.OwnerBar.TargetView);
				using (ShellItem shellItem = new ShellItem(base.CurrentIDL, false))
				{
					if (shellItem.Available)
					{
						if (this.NavigationLog.Count > 0)
						{
							this.TravelingIDL = (ItemIDList)base.CurrentIDL;
						}
						this.View.BrowseTo(shellItem, SBSP.DEFBROWSER);
					}
				}
			}
			base.ResetOwner(owner, fAdd);
		}

		public override TabStatus Status
		{
			get
			{
				return TabStatus.None;
			}
			set
			{
			}
		}

		public void GoUp()
		{
			if (!base.Locked)
			{
				this.View.GoUp();
			}
		}

		public static QTabItemWithView CreateFromLog(NavigationLog navigationLog, bool fLocked, TargetView targetView = TargetView.Second)
		{
			return new QTabItemWithView(navigationLog, fLocked, targetView, null);
		}

		public override List<byte[]> GetSelectedItems(out byte[] focused)
		{
			return this.View.ShellView.GetSelectionIDL(out focused, true);
		}

		public override void SetSelectedItems(List<byte[]> selectedItems, byte[] focused)
		{
			this.View.ShellBrowser.TrySetSelection(selectedItems, focused, null);
		}

		public override bool Rename(IntPtr pidlOld, IntPtr pidlNew, out bool fCurrentRenamed)
		{
			bool flag = false;
			fCurrentRenamed = false;
			LogData logData = this.NavigationLog.Current;
			foreach (LogData logData2 in this.NavigationLog.GetLogBack())
			{
				bool flag2 = base.renameHistoryCore(pidlOld, pidlNew, logData2);
				if (logData2 == logData)
				{
					fCurrentRenamed = flag2;
				}
				flag = (flag || flag2);
			}
			foreach (LogData log in this.NavigationLog.GetLogForward())
			{
				flag |= base.renameHistoryCore(pidlOld, pidlNew, log);
			}
			if (this.NavigationLog.PendingItemIDList != null)
			{
				fCurrentRenamed = base.renameHistoryCore(pidlOld, pidlNew, logData);
			}
			if (fCurrentRenamed)
			{
				using (ShellItem shellItem = new ShellItem(pidlNew, false))
				{
					base.Text = shellItem.DisplayName;
					base.ToolTipText = shellItem.Path;
					this.View.BrowserControl.OnRenamed(pidlNew);
					ExtraViewEventProxy eventProxy = this.EventProxy;
					if (eventProxy != null)
					{
						eventProxy.OnRename(this, shellItem);
					}
				}
				if (this.owner != null)
				{
					this.owner.OnTabLayoutChanged(TabLayoutChanges.TabText);
				}
			}
			return flag;
		}

		public override void InitializeWith(QTabItem tab)
		{
			this.NavigationLog.Swap(tab.NavigationLog);
		}

		public override bool FirstNavigationComplete
		{
			get
			{
				return this.NavigationLog.Count > 0;
			}
			set
			{
			}
		}

		public override IList<ShellItem> GetSelection()
		{
			return this.View.GetSelection();
		}

		public override IntPtr GetCurrentFolder()
		{
			return this.View.GetCurrentFolder();
		}

		public override bool NavigatedTo(string path, byte[] idl)
		{
			if (ShellMethods.IsIDLNullOrEmpty(idl))
			{
				idl = ShellMethods.GetIDLData(path);
			}
			if (!ShellMethods.IsIDLNullOrEmpty(idl))
			{
				if (!new LogData(idl, path).Equals(this.NavigationLog.Current))
				{
					base.OnPathChanged();
				}
				return true;
			}
			return false;
		}

		public override LogData GoBackward(int nCount = 1)
		{
			if (nCount == -1)
			{
				nCount = this.NavigationLog.GetLogBack().Length - 1;
			}
			LogData logData = base.GoBackward(nCount);
			this.TravelingIDL = (ItemIDList)logData.IDL;
			using (ShellItem shellItem = new ShellItem(logData.IDL, false))
			{
				if (!base.NavigateTo(shellItem, (BarCommandOptions)0))
				{
					return null;
				}
			}
			return logData;
		}

		public override LogData GoForward(int nCount = 1)
		{
			if (nCount == -1)
			{
				nCount = this.NavigationLog.GetLogForward().Length;
			}
			LogData logData = base.GoForward(nCount);
			this.TravelingIDL = (ItemIDList)logData.IDL;
			using (ShellItem shellItem = new ShellItem(logData.IDL, false))
			{
				if (!base.NavigateTo(shellItem, (BarCommandOptions)0))
				{
					return null;
				}
			}
			return logData;
		}

		public ShellItem PendingShellItem
		{
			get
			{
				return this.View.BrowserControl.PendingShellItem;
			}
		}

		public Action NavigationCompleteAction { get; set; }

		ItemIDList TravelingIDL
		{
			get
			{
				return this.travelingIDL;
			}
			set
			{
				if (value != null)
				{
					this.View.BrowserControl.OnTraveling();
				}
				this.travelingIDL = value;
			}
		}

		public ItemIDList PendingIDListOnClone { get; set; }

		public string SearchString { get; set; }

		public ItemIDList SearchLocation { get; set; }

		public bool Searching { get; set; }

		internal bool fFirstNavigationOnCloned;

		ItemIDList travelingIDL;
	}
}
