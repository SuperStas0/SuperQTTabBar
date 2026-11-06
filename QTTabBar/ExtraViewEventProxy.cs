using System;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ExtraViewEventProxy
	{
		public event EventHandler<QEventArgs> NavigationComplete;

		public event EventHandler<QEventArgs> ContentEnumerationComplete;

		public event EventHandler<NavigationFailedEventArgs> NavigationFailed;

		public event EventHandler<QEventArgs> Renamed;

		public event EventHandler<CustomViewEventArgs> CustomViewEvent;

		public event EventHandler<TipControlEventArgs> TipControlEvent;

		public event EventHandler<ExplorerBrowserEventArgs> DynamicVerbInvoked;

		public event EventHandler<ViewScrollEventArgs> Scrolled;

		public void OnNavigationComplete(QTabItemWithView tab)
		{
			EventHandler<QEventArgs> navigationComplete = this.NavigationComplete;
			if (navigationComplete == null)
			{
				return;
			}
			navigationComplete(this, new QEventArgs(tab, -1, false, TabControlAction.Selecting, false));
		}

		public void OnContentEnumerationComplete(QTabItemWithView tab)
		{
			EventHandler<QEventArgs> contentEnumerationComplete = this.ContentEnumerationComplete;
			if (contentEnumerationComplete == null)
			{
				return;
			}
			contentEnumerationComplete(this, new QEventArgs(tab, -1, false, TabControlAction.Selecting, false));
		}

		public void OnNavigationFailed(QTabItemWithView tab, NavigationFailedEventArgs e)
		{
			EventHandler<NavigationFailedEventArgs> navigationFailed = this.NavigationFailed;
			if (navigationFailed == null)
			{
				return;
			}
			navigationFailed(tab, e);
		}

		public void OnRename(QTabItemWithView tab, ShellItem si)
		{
			EventHandler<QEventArgs> renamed = this.Renamed;
			if (renamed == null)
			{
				return;
			}
			renamed(this, new QEventArgs(tab, -1, false, TabControlAction.Selecting, false)
			{
				ShellItem = si
			});
		}

		public void OnCustomViewEvent(QTabItemWithView tab, CustomViewEventArgs e)
		{
			EventHandler<CustomViewEventArgs> customViewEvent = this.CustomViewEvent;
			if (customViewEvent == null)
			{
				return;
			}
			customViewEvent(tab, e);
		}

		public void OnTipControlEvent(QTabItemWithView tab, TipControlEventArgs e)
		{
			this.TipControlEvent(tab, e);
		}

		public void OnDynamicVerbInvoked(Message msg)
		{
			EventHandler<ExplorerBrowserEventArgs> dynamicVerbInvoked = this.DynamicVerbInvoked;
			if (dynamicVerbInvoked == null)
			{
				return;
			}
			dynamicVerbInvoked(this, new ExplorerBrowserEventArgs(ExplorerBrowserEventAction.DynamicVerbInvoked)
			{
				Message = msg
			});
		}

		public void OnScrolled(QTabItemWithView tab, ViewScrollEventArgs e)
		{
			EventHandler<ViewScrollEventArgs> scrolled = this.Scrolled;
			if (scrolled == null)
			{
				return;
			}
			scrolled(tab, e);
		}
	}
}
