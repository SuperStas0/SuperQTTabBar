using System;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	sealed class DesktopView : CustomViewBase
	{
		public DesktopView(IShellBrowser sb, IntPtr listViewHandle, IntPtr shellViewHandle)
		{
			this.ShellBrowser = sb;
			base.ListViewHandle = listViewHandle;
			base.ShellViewHandle = shellViewHandle;
			base.VistaLayout = true;
			this.compatibleView.IsDesktop = true;
			this.compatibleView.Initialize(listViewHandle, sb);
		}

		public override void OnViewCreated(IShellView shellView)
		{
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
			}
		}

		public override bool ReleaseShellView
		{
			get
			{
				return true;
			}
		}

		public override int BrowseTo(IntPtr pidl, bool fRelative = false, bool fNoSound = false, bool fNoFocus = false)
		{
			throw new NotImplementedException();
		}

		public override int BrowseTo(ShellItem shellItem, SBSP flags = SBSP.SAMEBROWSER)
		{
			throw new NotImplementedException();
		}

		protected override bool Browsable(ViewSyncAction action)
		{
			throw new NotImplementedException();
		}

		protected override void SetView(QFolderViewMode viewMode)
		{
			throw new NotImplementedException();
		}

		public override void InvokeMenuCommand(ExplorerMenuCommand command)
		{
			throw new NotImplementedException();
		}

		public override bool Focused
		{
			get
			{
				return PInvoke.GetFocus() == base.ListViewHandle;
			}
		}

		public override void OnFocusChanged(bool fGotFocus, IntPtr hwnd)
		{
			throw new NotImplementedException();
		}

		public override ItemIDList ItemIDList
		{
			get
			{
				return ShellItem.RootItemIDList;
			}
		}

		public override ShellItem ShellItem
		{
			get
			{
				return ShellItem.Desktop;
			}
		}

		public bool SelectIncrementallyDesktop(char ch, bool fRepeat)
		{
			if (Config.Bool(Scts.IncrementalSearch) && Control.ModifierKeys == Keys.None)
			{
				if (this.incrementalSelector == null)
				{
					this.incrementalSelector = new IncrementalSelector(this.components, new DesktopTool.RegexProvider());
				}
				using (ViewIncrementalSelectionCollection viewIncrementalSelectionCollection = new ViewIncrementalSelectionCollection(this.ShellView, this.ReleaseShellView))
				{
					return this.incrementalSelector.Select(viewIncrementalSelectionCollection, ch, fRepeat);
				}
				return false;
			}
			return false;
		}

		public override NavigationPane NavigationPane
		{
			get
			{
				return null;
			}
		}
	}
}
