using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using QTPlugin;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("417642BF-B6AF-4790-994C-A39A1C840DFD")]
	public sealed class QThirdViewBar : QSecondViewBar, ICommandControlOwner
	{
		internal override bool IsVertical
		{
			get
			{
				return true;
			}
		}

		internal override bool IsBottomBar
		{
			get
			{
				return false;
			}
		}

		protected override string WindowTitle
		{
			get
			{
				return "Third View";
			}
		}

		protected override T GetObjectForExtraViewBar<T>(T second, T third)
		{
			return third;
		}

		internal override TargetView TargetView
		{
			get
			{
				return TargetView.Third;
			}
		}

		internal override bool NowRestoringWindow
		{
			get
			{
				return InstanceManager.NowRestoringWindow3rd;
			}
			set
			{
				InstanceManager.NowRestoringWindow3rd = value;
			}
		}

		internal override CommandControl CommandControl
		{
			get
			{
				return this.commandControl;
			}
		}

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 32770 && this.IsCommandControlAvailable)
			{
				this.commandControl.OnOpacityChanged((int)m.WParam);
			}
			base.WndProc(ref m);
		}

		internal override SubFolderTipSource BarTipSource
		{
			get
			{
				return SubFolderTipSource.ThirdViewBarMenu;
			}
		}

		internal override SubFolderTipSource TabTipSource
		{
			get
			{
				return SubFolderTipSource.TabThirdBar;
			}
		}

		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible && this.explorerManager.Toolbars.IsTabBarAvailable && !this.explorerManager.Toolbars.TabBar.IsBottomBar)
			{
				this.explorerManager.Toolbars.TabBar.StayAboveDefaultView();
			}
		}

		protected override DockStyle ControlContainerDock
		{
			get
			{
				if (Config.Get(Scts.ExtraViewTabBarPos3rd) != 0)
				{
					return DockStyle.Top;
				}
				return DockStyle.Bottom;
			}
		}

		protected override void InitializeWidth()
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
			{
				if (registryKey != null)
				{
					float num = Config.StringToSingle(registryKey.GetValue("ExtraViewWidthRatio3rd") as string, 0.3f);
					base.BaseBarPreferredSize = QMath.Round((float)this.explorerManager.Bounds.Width * num);
				}
			}
		}

		protected override void OnBaseBarBorderDoubleClick(int hittest)
		{
			if (hittest == 11)
			{
				this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.SetExtraviewSize)
				{
					Ints = new int[]
					{
						50,
						0,
						1
					}
				});
			}
		}

		CommandControl ICommandControlOwner.CommandControl
		{
			get
			{
				return this.commandControl;
			}
		}

		bool ICommandControlOwner.FocusFilterBox()
		{
			return this.commandControl != null && this.commandControl.FocusFilterBox();
		}

		bool ICommandControlOwner.ClearFilterBox(bool fFocusListView)
		{
			return this.commandControl != null && this.commandControl.ClearFilterBox(fFocusListView);
		}

		bool ICommandControlOwner.TrySetFilterBoxText(string str, bool fFiringEvent)
		{
			return this.commandControl != null && this.commandControl.TrySetFilterBoxText(str, fFiringEvent);
		}

		bool ICommandControlOwner.ClearFilterBoxAutoCompleteSource()
		{
			return this.commandControl != null && this.commandControl.ClearFilterBoxAutoCompleteSource();
		}

		bool ICommandControlOwner.PerformClickBuiltInItem(BuiltinCommandID id)
		{
			return this.commandControl != null && this.commandControl.PerformClickBuiltInItem(id);
		}

		bool ICommandControlOwner.PerformClickFromID(int id)
		{
			return this.commandControl != null && this.commandControl.PerformClickFromID(id);
		}

		bool ICommandControlOwner.UpdatePluginButton(IBarButton barButton, bool fEnabled, bool fRefreshImage)
		{
			return this.commandControl != null && this.commandControl.UpdatePluginButton(barButton, fEnabled, fRefreshImage);
		}

		void ICommandControlOwner.RefreshBarState(BuiltinButtonRefreshes flag, BuiltinButtonRefreshes mask, BuiltinButtonRefreshSource source)
		{
			if (this.commandControl != null)
			{
				this.commandControl.RefreshBarState(flag, mask, source);
			}
		}

		void ICommandControlOwner.RefreshBarStaticState(CommandBarSyncStaticCommand command, int value)
		{
			if (this.commandControl != null)
			{
				this.commandControl.RefreshBarStaticState(command, value);
			}
		}

		void ICommandControlOwner.RefreshInstance(CommandBarSyncGenres flags)
		{
			if (this.commandControl != null)
			{
				this.commandControl.RefreshInstance(flags);
			}
		}

		void ICommandControlOwner.RefreshVerticalBar()
		{
			PInvoke.InvalidateRect(PInvoke.FindWindowEx(this.hwndRebar, IntPtr.Zero, "ToolbarWindow32", null), IntPtr.Zero, true);
			PInvoke.InvalidateRect(PInvoke.GetWindowLongPtr(this.hwndRebar, GWL.HWNDPARENT), IntPtr.Zero, true);
			PInvoke.InvalidateRect(this.hwndRebar, IntPtr.Zero, true);
			if (this.IsCommandControlAvailable)
			{
				this.commandControl.RefreshOptions();
			}
		}

		public bool CanScrollTabBarWhenWheeledOnThis(IntPtr hwnd)
		{
			return false;
		}

		bool ICommandControlOwner.DropdownHasKeyFocus
		{
			get
			{
				return this.commandControl != null && this.commandControl.DropdownsHaveKeyFocus;
			}
		}

		CommandBarType ICommandControlOwner.BarType
		{
			get
			{
				return CommandBarType.Vertical;
			}
		}

		void ICommandControlOwner.NotifyShellChange(ShellNotifyInfo sni, bool fPrimaryInProcess)
		{
			this.commandControl.NotifyShellChange(sni, fPrimaryInProcess);
		}

		bool IsCommandControlAvailable
		{
			get
			{
				return this.commandControl != null && this.commandControl.IsHandleCreated && this.commandControl.Visible;
			}
		}

		internal override void ShowVerticalCommandBar()
		{
			try
			{
				if (this.commandControl == null)
				{
					this.SplitterMaxDistance = 1024;
					this.commandControl = new CommandControl(this.components, new QThirdViewBar.CommandControlProxyImpl(this));
					this.commandControl.Dock = DockStyle.Fill;
					this.commandControl.RefreshColors();
					this.splitContainer.SplitterDistance = Math.Max(base.CommandBarWidth, this.commandControl.BarHeight - this.splitContainer.SplitterWidth);
					this.splitContainer.Panel1.Controls.Add(this.commandControl);
					this.commandControl.Initialize();
				}
				Config.Set(Scts.ExtraViewVisibleMode3rd, 2);
				Config.Save();
				this.splitContainer.Panel1Collapsed = false;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		internal override void HideVerticalCommandBar()
		{
			try
			{
				this.splitContainer.Panel1Collapsed = true;
				Config.Set(Scts.ExtraViewVisibleMode3rd, 1);
				Config.Save();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		protected override bool CommandContainerCollapsed
		{
			get
			{
				return Config.Get(Scts.ExtraViewVisibleMode3rd) != 2;
			}
		}

		internal Size CommandBarMaxSize
		{
			get
			{
				return new Size(0, this.SplitterMaxDistance + this.splitContainer.SplitterWidth);
			}
			set
			{
				this.SplitterMaxDistance = value.Height;
				if (this.splitContainer.SplitterDistance > this.SplitterMaxDistance)
				{
					if (this.splitContainer.Panel1MinSize > this.SplitterMaxDistance)
					{
						this.splitContainer.Panel1MinSize = this.SplitterMaxDistance;
					}
					this.splitContainer.SplitterDistance = this.SplitterMaxDistance;
				}
			}
		}

		internal Size CommandBarMinSize
		{
			get
			{
				return new Size(0, this.splitContainer.Panel1MinSize + this.splitContainer.SplitterWidth);
			}
			set
			{
				this.splitContainer.Panel1MinSize = value.Height - this.splitContainer.SplitterWidth;
			}
		}

		int SplitterMaxDistance { get; set; }

		protected override void OnCommandContainerContextMenu(Point pnt)
		{
			if (this.commandControl == null || !this.commandControl.OnContextMenu(pnt))
			{
				if (this.contextMenuCommandBar == null)
				{
					this.contextMenuCommandBar = ContextMenuStripEx.Create(this.components, MenuUtility.CreateDummyItem(false).AsArray<ToolStripMenuItem>());
					this.contextMenuCommandBar.ImageList = Graphic.ImageList;
					this.contextMenuCommandBar.Opening += this.contextMenuForBar_Opening;
					this.contextMenuCommandBar.ItemClicked += this.contextMenuForBar_ItemClicked;
				}
				if (this.contextMenuCommandBar.OnlyDummyItem)
				{
					Graphic.EnsureMenuImageKeys();
					if (this.commandBarDelegateProvider == null)
					{
						this.commandBarDelegateProvider = new CommandBarDelegateProvider(new ToolStripItemClickedEventHandler[]
						{
							new ToolStripItemClickedEventHandler(this.contextMenuForBar_ItemClicked),
							new ToolStripItemClickedEventHandler(this.barmenuHandler_GroupItem),
							new ToolStripItemClickedEventHandler(this.barmenuHandler_AppLauncher)
						}, this.explorerManager);
					}
					PopupMenuInfo info = new PopupMenuInfo(pnt, false, ExplorerManager.AnyToolbarAutoHide, this.contextMenuCommandBar, this.commandBarDelegateProvider);
					new CommandBarMenuFactory(CommandBarType.Vertical, null).Create().Show(info);
					return;
				}
				this.contextMenuCommandBar.Show(pnt);
			}
		}

		void contextMenuForBar_Opening(object sender, CancelEventArgs e)
		{
			TextImageRelation textImageRelation = this.commandControl.TextImageRelation;
			int iconSize = this.commandControl.IconSize;
			bool[] fCheckeds = new bool[]
			{
				WindowUtil.IsToolbarLocked(this.hwndRebar),
				Config.Bool(Scts.AutoHideCommandBarV),
				Config.Bool(Scts.CommandBar_FrozenVrt),
				!Config.Bool(Scts.CommandBar_NoStartDrag),
				!Config.Bool(Scts.CommandBar_NoDropSiblings),
				textImageRelation == TextImageRelation.ImageAboveText,
				textImageRelation == TextImageRelation.ImageBeforeText,
				iconSize == 16,
				iconSize == 24,
				iconSize == 32,
				iconSize == 48,
				iconSize == 96,
				iconSize == 256
			};
			string[] array;
			if (!Config.Bool(Scts.ShowTooltip) || !Config.Bool(Scts.DetailTooltip))
			{
				array = new string[4];
			}
			else
			{
				string[] array2 = new string[4];
				array2[0] = StringResources.ButtonBar.Tooltip[30];
				array2[1] = StringResources.Global.Tooltip[4];
				array2[2] = StringResources.Global.Tooltip[5];
				array = array2;
				array2[3] = StringResources.Global.Tooltip[6];
			}
			string[] toolTipText = array;
			CommandBarPopupMenu.OnOpening(this.contextMenuCommandBar, fCheckeds, toolTipText);
			this.contextMenuCommandBar.Alpha = Config.MenuOpacity;
		}

		void contextMenuForBar_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				switch (qmenuItem.PopupMenuCommand)
				{
				case PopupMenuCommand.CreateNewItem:
					this.commandControl.CreateNewItem();
					return;
				case PopupMenuCommand.ExportThis:
				case PopupMenuCommand.OpenInNewTabDef:
				case PopupMenuCommand.OpenInNewTab2nd:
				case PopupMenuCommand.OpenInNewTab3rd:
				case PopupMenuCommand.Toolbars:
				case PopupMenuCommand.Help:
				case PopupMenuCommand.AddGroupItem:
				case PopupMenuCommand.AddAllGroups:
				case PopupMenuCommand.AddAppLauncherItem:
				case PopupMenuCommand.ImageSizeJumbo:
					return;
				case PopupMenuCommand.Options:
					this.explorerManager.OpenOptionDialog(OptionDialogTab.NotSpecified);
					return;
				case PopupMenuCommand.CommadBarOptions:
					this.explorerManager.OpenOptionDialog(OptionDialogTab.CommandBar);
					return;
				case PopupMenuCommand.LockToolBars:
					WindowUtil.LockToolbar(!WindowUtil.IsToolbarLocked(this.hwndRebar), this.hwndExplorer, this.hwndRebar);
					return;
				case PopupMenuCommand.FreezeBar:
					this.commandControl.IsFrozen = !this.commandControl.IsFrozen;
					return;
				case PopupMenuCommand.Autohide:
					if (this.IsVertical)
					{
						this.explorerManager.ToggleVerticalAutoHideMode();
						return;
					}
					this.explorerManager.ToggleAutoHideMode();
					return;
				case PopupMenuCommand.KeyFinder:
					KeyboardShortcutFinder.ShowFinder();
					return;
				case PopupMenuCommand.FolderOptions:
					this.explorerManager.InvokeMenuCommand(ExplorerMenuCommand.FolderOptions);
					return;
				case PopupMenuCommand.AddFolderAndFile:
					this.commandControl.AddBrowsedFolderAndFile();
					return;
				case PopupMenuCommand.AddDrives:
					try
					{
						this.commandControl.AddItemsFromPIDLs((from di in DriveInfo.GetDrives()
						select PInvoke.SHParseDisplayName(di.Name)).ToList<IntPtr>(), true);
						return;
					}
					catch
					{
						return;
					}
					break;
				case PopupMenuCommand.AddSeparator:
					break;
				case PopupMenuCommand.AddPluginItem:
					this.explorerManager.OpenOptionDialog(OptionDialogTab.CommandBar);
					return;
				case PopupMenuCommand.AddCommandVirtualFolder:
					this.commandControl.CreateVirtaulFolder();
					return;
				case PopupMenuCommand.ToggleAllTextLabels:
					this.commandControl.ToggleAllTextLabels();
					return;
				case PopupMenuCommand.ImageAboveText:
					this.commandControl.SetTextImageRelation(true);
					return;
				case PopupMenuCommand.ImageBeforeText:
					this.commandControl.SetTextImageRelation(false);
					return;
				case PopupMenuCommand.ImageSizeSmall:
				case PopupMenuCommand.ImageSizeSmall24:
				case PopupMenuCommand.ImageSizeSmall32:
				case PopupMenuCommand.ImageSizeMedium:
				case PopupMenuCommand.ImageSizeLarge:
				case PopupMenuCommand.ImageSizeExtraLarge:
					this.commandControl.UpdateIconSize(qmenuItem.PopupMenuCommand);
					return;
				case PopupMenuCommand.AllowDragItems:
					Config.Set(Scts.CommandBar_NoStartDrag, !Config.Bool(Scts.CommandBar_NoStartDrag));
					Config.Sync();
					return;
				case PopupMenuCommand.AllowDropToSibling:
					Config.Set(Scts.CommandBar_NoDropSiblings, !Config.Bool(Scts.CommandBar_NoDropSiblings));
					Config.Sync();
					return;
				default:
					return;
				}
				this.commandControl.AddSeparator();
				return;
			}
		}

		void barmenuHandler_GroupItem(object sender, ToolStripItemClickedEventArgs e)
		{
			this.commandControl.AddFromGroupItem(e.ClickedItem.Text);
		}

		void barmenuHandler_AppLauncher(object sender, ToolStripItemClickedEventArgs e)
		{
			this.commandControl.AddFromAppLauncherItem(e.ClickedItem as QMenuItem);
			this.contextMenuCommandBar.Close(ToolStripDropDownCloseReason.ItemClicked);
		}

		protected override void splitContainer_SplitterMoving(object sender, SplitterCancelEventArgs e)
		{
		}

		protected override void splitContainer_SplitterMoved(object sender, SplitterEventArgs e)
		{
			if (QEnvironment.RightToLeft)
			{
				if (e.X <= this.splitContainer.Width - this.SplitterMaxDistance)
				{
					this.splitContainer.SplitterDistance = this.SplitterMaxDistance;
					return;
				}
			}
			else if (e.X > this.SplitterMaxDistance)
			{
				this.splitContainer.SplitterDistance = this.SplitterMaxDistance;
			}
		}

		internal void FocusCommandBar()
		{
			if (this.commandControl != null)
			{
				this.commandControl.OnUIActivateIO(true);
			}
		}

		public override void RefreshOptions()
		{
			if (this.IsCommandControlAvailable)
			{
				this.commandControl.RefreshOptions();
			}
			this.splitContainer.BackColor = base.VerticalExplorerBarBackgroundColor;
			base.RefreshOptions();
		}

		internal override void RefreshThemeColors()
		{
			if (this.IsCommandControlAvailable)
			{
				this.commandControl.RefreshColors();
			}
			this.splitContainer.BackColor = base.VerticalExplorerBarBackgroundColor;
			base.RefreshThemeColors();
		}

		internal override int BaseBarSize
		{
			get
			{
				return base.BaseBarBounds.Width;
			}
			set
			{
				base.BaseBarPreferredSize = value;
				PInvoke.SetWindowPos(base.BaseBarWnd, IntPtr.Zero, 0, 0, value, base.BaseBarBounds.Height, SWP.NOMOVE | SWP.NOZORDER | SWP.NOACTIVATE);
				PInvoke.SendMessage(base.BaseBarWnd, 561, 0, 0);
				PInvoke.SendMessage(base.BaseBarWnd, 562, 0, 0);
			}
		}

		[ComRegisterFunction]
		static void Register(Type t)
		{
			string str = t.GUID.ToString("B");
			string value = QEnvironment.IsJapanese ? "エクストラ ビュー (左)" : "Extra View (left)";
			string value2 = QEnvironment.IsJapanese ? "左にさらにビューを追加します。" : "Extra View (left)";
			using (RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey("CLSID\\" + str))
			{
				registryKey.SetValue(null, value);
				registryKey.SetValue("MenuText", value);
				registryKey.SetValue("HelpText", value2);
				registryKey.CreateSubKey("Implemented Categories\\{00021493-0000-0000-C000-000000000046}");
			}
		}

		[ComUnregisterFunction]
		static void Unregister(Type t)
		{
			string subkey = t.GUID.ToString("B");
			try
			{
				using (RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey("CLSID", true))
				{
					registryKey.DeleteSubKeyTree(subkey, false);
				}
			}
			catch
			{
			}
		}

		CommandControl commandControl;

		ContextMenuStripEx contextMenuCommandBar;

		CommandBarDelegateProvider commandBarDelegateProvider;

		sealed class CommandControlProxyImpl : CommandControlProxy
		{
			public CommandControlProxyImpl(QThirdViewBar extraViewBar)
			{
				this.ExtraViewBar = extraViewBar;
			}

			QThirdViewBar ExtraViewBar { get; set; }

			public override ICommandControlOwner CommandControlOwner
			{
				get
				{
					return this.ExtraViewBar;
				}
			}

			public override ExplorerManager ExplorerManager
			{
				get
				{
					return this.ExtraViewBar.explorerManager;
				}
			}

			public override Size MinSize
			{
				get
				{
					return this.ExtraViewBar.CommandBarMinSize;
				}
				set
				{
					this.ExtraViewBar.CommandBarMinSize = value;
				}
			}

			public override Size MaxSize
			{
				get
				{
					return this.ExtraViewBar.CommandBarMaxSize;
				}
				set
				{
					this.ExtraViewBar.CommandBarMaxSize = value;
				}
			}

			public override IntPtr Explorer
			{
				get
				{
					return this.ExtraViewBar.hwndExplorer;
				}
			}

			public override CommandBarType BarType
			{
				get
				{
					return CommandBarType.Vertical;
				}
			}

			public override void OnGotFocus()
			{
				this.ExtraViewBar.OnGotFocus(EventArgs.Empty);
			}

			public override bool Shrunken
			{
				get
				{
					return false;
				}
			}

			public override int RestoreHeight
			{
				get
				{
					return this.ExtraViewBar.Width;
				}
				set
				{
				}
			}

			public override int Height
			{
				get
				{
					return 0;
				}
				set
				{
				}
			}

			public override void RefreshRebar()
			{
				this.ExtraViewBar.RefreshRebar();
			}

			public override bool HostedByThirdViewBar
			{
				get
				{
					return true;
				}
			}
		}
	}
}
