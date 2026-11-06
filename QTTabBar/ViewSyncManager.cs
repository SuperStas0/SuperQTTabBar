using System;
using System.Collections.Generic;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ViewSyncManager
	{
		public event EventHandler SyncCanceled;

		public ViewSyncManager(ExplorerManager explorerManager)
		{
			this.explorerManager = explorerManager;
		}

		public void OnNavigationComplete(CustomViewBase viewSource, ShellItem siDestination)
		{
			if (this.flagManager.Cleared)
			{
				bool flag = false;
				foreach (CustomViewBase customViewBase in this.explorerManager.Toolbars.Views)
				{
					if (customViewBase != viewSource)
					{
						this.flagManager.SetFlag(customViewBase);
						ViewSyncAction action = ViewSyncAction.Navigation;
						if (this.fBrowsingBack)
						{
							action = ViewSyncAction.GoingBack;
						}
						else if (this.fBrowsingForward)
						{
							action = ViewSyncAction.GoingForward;
						}
						else if (this.fBrowsingUp)
						{
							action = ViewSyncAction.GoingUp;
						}
						if (!customViewBase.Sync(siDestination, action))
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					this.Cancel();
					return;
				}
			}
			else
			{
				this.flagManager.Unset(viewSource);
				if (this.flagManager.Cleared)
				{
					this.SyncFinished();
				}
			}
		}

		public void OnNavigationFailed(CustomViewBase viewSource)
		{
			if (!this.flagManager.Cleared)
			{
				this.flagManager.Unset(viewSource);
				if (this.flagManager.Cleared)
				{
					this.SyncFinished();
				}
			}
		}

		public void OnBrowsingBack(CustomViewBase viewSource, bool fBack)
		{
			if (this.flagManager.Cleared)
			{
				if (fBack)
				{
					this.fBrowsingBack = true;
					this.fBrowsingForward = false;
				}
				else
				{
					this.fBrowsingBack = false;
					this.fBrowsingForward = true;
				}
				this.fBrowsingUp = false;
			}
		}

		public void OnGoingUp()
		{
			if (this.flagManager.Cleared)
			{
				this.fBrowsingBack = false;
				this.fBrowsingForward = false;
				this.fBrowsingUp = true;
			}
		}

		public void OnScroll(CustomViewBase viewSource, ViewScrollEventArgs e)
		{
			foreach (CustomViewBase customViewBase in this.explorerManager.Toolbars.Views)
			{
				if (customViewBase != viewSource)
				{
					customViewBase.SyncScroll(e);
				}
			}
		}

		public void OnTabChanged()
		{
			this.Cancel();
		}

		void Cancel()
		{
			this.flagManager.Clear();
			this.SyncFinished();
			if (this.SyncCanceled != null)
			{
				this.SyncCanceled(this, EventArgs.Empty);
			}
		}

		void SyncFinished()
		{
			this.fBrowsingBack = (this.fBrowsingForward = (this.fBrowsingUp = false));
		}

		public ViewSynchronizationLevel SynchronizationLevel
		{
			get
			{
				return this.level;
			}
			set
			{
				this.level = value;
				this.SyncFinished();
				foreach (CustomViewBase customViewBase in this.explorerManager.Toolbars.Views)
				{
					customViewBase.SyncLevel = value;
				}
			}
		}

		public void SyncLocation(int mode)
		{
			if (mode == 0 || mode == 1)
			{
				TargetView targetView;
				CustomViewBase focusedView = this.explorerManager.GetFocusedView(out targetView);
				if (focusedView == null)
				{
					return;
				}
				using (ShellItem shellItem = focusedView.ShellItem)
				{
					if (mode == 1)
					{
						using (IEnumerator<CustomViewBase> enumerator = this.explorerManager.Toolbars.Views.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								CustomViewBase customViewBase = enumerator.Current;
								if (customViewBase != focusedView)
								{
									customViewBase.BrowseTo(shellItem, false, false, true);
								}
							}
							return;
						}
					}
					if (targetView == TargetView.Default)
					{
						ExtraView firstExtraView = this.explorerManager.GetFirstExtraView();
						if (firstExtraView != null)
						{
							firstExtraView.BrowseTo(shellItem, false, false, true);
						}
					}
					else
					{
						this.explorerManager.View.BrowseTo(shellItem, false, false, true);
					}
					return;
				}
			}
			TargetView targetView2;
			CustomViewBase focusedView2 = this.explorerManager.GetFocusedView(out targetView2);
			if (focusedView2 != null)
			{
				if (targetView2 == TargetView.Default)
				{
					ExtraView firstExtraView2 = this.explorerManager.GetFirstExtraView();
					if (firstExtraView2 == null)
					{
						return;
					}
					using (ShellItem shellItem2 = firstExtraView2.ShellItem)
					{
						focusedView2.BrowseTo(shellItem2, SBSP.SAMEBROWSER);
						return;
					}
				}
				using (ShellItem shellItem3 = this.explorerManager.View.ShellItem)
				{
					focusedView2.BrowseTo(shellItem3, SBSP.SAMEBROWSER);
				}
			}
		}

		ExplorerManager explorerManager;

		FlagManager flagManager = new FlagManager();

		bool fBrowsingBack;

		bool fBrowsingForward;

		bool fBrowsingUp;

		ViewSynchronizationLevel level;
	}
}
