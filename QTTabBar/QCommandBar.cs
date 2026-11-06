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
	[Guid("d2bf470e-ed1c-487f-a666-2bd8835eb6ce")]
	public class QCommandBar : BandObject, ICommandControlOwner
	{
		static QCommandBar()
		{
			Initializer.DoIt();
		}

		public QCommandBar()
		{
			this.InitializeComponent();
		}

		void InitializeComponent()
		{
			this.components = new Container();
			this.contextMenuForBar = ContextMenuStripEx.Create(this.components, MenuUtility.CreateDummyItem(false).AsArray<ToolStripMenuItem>());
			this.commandControl = new CommandControl(this.components, new QCommandBar.CommandControlProxyImpl(this));
			this.contextMenuForBar.SuspendLayout();
			base.SuspendLayout();
			this.commandControl.Dock = DockStyle.Fill;
			this.commandControl.GotFocus += this.controls_GotFocus;
			this.contextMenuForBar.ImageList = Graphic.ImageList;
			this.contextMenuForBar.Opening += this.contextMenuForBar_Opening;
			this.contextMenuForBar.ItemClicked += this.contextMenuForBar_ItemClicked;
			base.Controls.Add(this.commandControl);
			base.Padding = Padding.Empty;
			this.ContextMenuStrip = this.contextMenuForBar;
			this.contextMenuForBar.ResumeLayout(false);
			this.Text = "QCommandBar";
			base.ResumeLayout();
		}

		public override int ShowDW(bool fShow)
		{
			try
			{
				if (fShow ^ this.fShownDW)
				{
					if (fShow)
					{
						if (this.BarType == CommandBarType.Horizontal1st)
						{
							this.explorerManager.Toolbars.CommandBar1stHandle = base.Handle;
						}
						else if (this.BarType == CommandBarType.Horizontal2nd)
						{
							this.explorerManager.Toolbars.CommandBar2ndHandle = base.Handle;
						}
						if (this.explorerManager.ExplorerIsComplete)
						{
							if (!this.commandControl.ItemCreated)
							{
								this.commandControl.CreateButtons();
								this.explorerManager.InitializeNavigationStatus(false);
							}
						}
						else if (!this.explorerManager.FirstNavigationComplete)
						{
							if (this.BarType == CommandBarType.Horizontal1st)
							{
								if (Config.Bool(Scts.AutoHideCommandBar1st))
								{
									this.explorerManager.ShrinkToolbar(Toolbar.CommandBar1);
								}
							}
							else if (this.BarType == CommandBarType.Horizontal2nd && Config.Bool(Scts.AutoHideCommandBar2nd))
							{
								this.explorerManager.ShrinkToolbar(Toolbar.CommandBar2);
							}
						}
					}
					else if (this.BarType == CommandBarType.Horizontal1st)
					{
						this.explorerManager.Toolbars.CommandBar1stHandle = IntPtr.Zero;
					}
					else if (this.BarType == CommandBarType.Horizontal2nd)
					{
						this.explorerManager.Toolbars.CommandBar2ndHandle = IntPtr.Zero;
					}
					if (this.BarType == CommandBarType.Vertical)
					{
						if (!this.explorerManager.VerticalBarShrunken)
						{
							if (Config.Bool(Scts.CommandBar_VerticalEnabled) ^ fShow)
							{
								Config.Set(Scts.CommandBar_VerticalEnabled, fShow);
								Config.Sync();
							}
							this.explorerManager.Toolbars.CommandBarVrtHandle = (fShow ? base.Handle : IntPtr.Zero);
						}
						else if (fShow)
						{
							this.explorerManager.VerticalBarShrunken = false;
						}
					}
					if (this.rebarWindowSubclass != null)
					{
						this.rebarWindowSubclass.Disabled = !fShow;
					}
					if (this.baseBarWindowSubclass != null)
					{
						this.baseBarWindowSubclass.Disabled = !fShow;
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return base.ShowDW(fShow);
		}

		public override int CloseDW(uint dwReserved)
		{
			if (BandObject.HostedNotByExplorer)
			{
				return base.CloseDW(dwReserved);
			}
			try
			{
				InstanceManager.Unregister(this, this.hwndExplorer);
				switch (this.BarType)
				{
				case CommandBarType.Horizontal1st:
					this.explorerManager.Toolbars.CommandBar1st = null;
					break;
				case CommandBarType.Horizontal2nd:
					this.explorerManager.Toolbars.CommandBar2nd = null;
					break;
				case CommandBarType.Vertical:
					this.explorerManager.Toolbars.CommandBarVrt = null;
					break;
				}
			}
			catch (Exception)
			{
			}
			return base.CloseDW(dwReserved);
		}

		public override int TranslateAcceleratorIO(ref MSG msg)
		{
			try
			{
				return this.commandControl.OnTranslateAcceleratorIO(ref msg);
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return base.TranslateAcceleratorIO(ref msg);
		}

		public unsafe override int UIActivateIO(bool fActivate, MSG* msg)
		{
			try
			{
				if (msg != null)
				{
					return this.commandControl.OnUIActivateIO(fActivate);
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 0;
		}

		public override int GetBandInfo(int dwBandID, uint dwViewMode, ref DESKBANDINFO dbi)
		{
			base.GetBandInfo(dwBandID, dwViewMode, ref dbi);
			try
			{
				if ((dbi.dwMask & DBIM.INTEGRAL) != (DBIM)0)
				{
					dbi.ptIntegral.X = 1;
					dbi.ptIntegral.Y = 1;
				}
				if ((dbi.dwMask & DBIM.ACTUAL) != (DBIM)0)
				{
					dbi.ptActual.X = base.MinSize.Width;
					dbi.ptActual.Y = base.MinSize.Height;
				}
				if ((dbi.dwMask & DBIM.MODEFLAGS) != (DBIM)0)
				{
					dbi.dwModeFlags = ((dwViewMode == 1U) ? (DBIMF.VARIABLEHEIGHT | DBIMF.NOMARGINS) : DBIMF.NOMARGINS);
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 0;
		}

		protected unsafe override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 123)
			{
				if (msg != 70)
				{
					if (msg == 123)
					{
						if (MenuUtility.InMenuMode || MenuUtility.InMenuLoop)
						{
							return;
						}
						Point pnt = MCR.GET_POINT_LPARAM(m.LParam);
						if (this.commandControl.OnContextMenu(pnt))
						{
							return;
						}
						if (pnt.X == -1 && pnt.Y == -1)
						{
							pnt = base.PointToScreen(new Point(QEnvironment.RightToLeft ? base.Width : 0, base.Height));
						}
						this.ShowBarContextMenu(pnt);
					}
				}
				else if (this.IsVertical)
				{
					WINDOWPOS* ptr = (WINDOWPOS*)((void*)m.LParam);
					if (!ptr->flags.HasFlag(SWP.NOMOVE))
					{
						ptr->y = 15;
					}
				}
			}
			else
			{
				switch (msg)
				{
				case 32769:
					if (m.WParam == (IntPtr)1)
					{
						Point pnt2 = MCR.GET_POINT_LPARAM(m.LParam);
						this.commandControl.RaiseMouseDoubleClick(pnt2);
					}
					return;
				case 32770:
					this.commandControl.OnOpacityChanged((int)m.WParam);
					return;
				case 32771:
					this.commandControl.OnFocus();
					break;
				default:
					if (msg == 48649)
					{
						this.commandControl.CreateButtons();
						return;
					}
					break;
				}
			}
			base.WndProc(ref m);
		}

		protected override void OnExplorerAttached()
		{
			try
			{
				this.explorerManager = InstanceManager.Register(this, this.bandObjectSite);
				if (this.IsVertical)
				{
					if (this.baseBarWindowSubclass == null)
					{
						this.baseBarWindowSubclass = new WindowSubclass(PInvoke.GetWindowLongPtr(this.hwndRebar, GWL.HWNDPARENT), new WindowSubclass.SubclassingProcedure(this.baseBarSubclassProc));
					}
					if (this.rebarWindowSubclass == null)
					{
						this.rebarWindowSubclass = new WindowSubclass(this.hwndRebar, new WindowSubclass.SubclassingProcedure(this.rebarSubclassProc));
					}
					if (!Config.Bool(Scts.CommandBar_VerticalEnabled))
					{
						Config.Set(Scts.CommandBar_VerticalEnabled, true);
						Config.Sync();
					}
					WindowUtil.HideBasebarCloseButton(this.hwndRebar);
				}
				else
				{
					this.explorerManager.Initialize(this.hwndRebar);
					base.OnExplorerAttached();
				}
				this.commandControl.Initialize();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			if (this.rebarWindowSubclass != null)
			{
				this.rebarWindowSubclass.ReleaseHandle();
				this.rebarWindowSubclass = null;
			}
			if (this.baseBarWindowSubclass != null)
			{
				this.baseBarWindowSubclass.ReleaseHandle();
				this.baseBarWindowSubclass = null;
			}
			base.Dispose(disposing);
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			if (this.IsVertical)
			{
				if (QEnvironment.InNightMode)
				{
					Graphic.PaintInNightMode(e.Graphics, e.ClipRectangle);
					return;
				}
				if (!Config.Bool(Scts.RebarBackgroundColor) || !Config.Bool(Scts.DrawVerticalExplorerBarBgColor))
				{
					base.PaintBackground(e);
					return;
				}
			}
			else
			{
				base.OnPaintBackground(e);
			}
		}

		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
		}

		public override Color BackColor
		{
			get
			{
				if (this.IsVertical)
				{
					if (Config.Bool(Scts.DrawVerticalExplorerBarBgColor))
					{
						return Config.ExplorerBarVertBGColor;
					}
				}
				else if (Config.Bool(Scts.RebarBackgroundColor))
				{
					return Config.RebarBackgroundColor;
				}
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		public override void Refresh()
		{
			this.commandControl.Refresh();
			base.Refresh();
		}

		internal override void RefreshThemeColors()
		{
			this.commandControl.RefreshInstance(CommandBarSyncGenres.Items);
			this.Refresh();
		}

		internal virtual CommandBarType BarType
		{
			get
			{
				return CommandBarType.Horizontal1st;
			}
		}

		CommandBarType ICommandControlOwner.BarType
		{
			get
			{
				return this.BarType;
			}
		}

		protected virtual T GetObjectForCommandBar<T>(T first, T second, T vertical)
		{
			return first;
		}

		bool IsVertical
		{
			get
			{
				return this.BarType == CommandBarType.Vertical;
			}
		}

		Color VerticalExplorerBarBackgroundColor
		{
			get
			{
				if (Config.Bool(Scts.DrawVerticalExplorerBarBgColor))
				{
					return Config.ExplorerBarVertBGColor;
				}
				if (!QEnvironment.InNightMode)
				{
					return Config.Default.ExplorerBarVertBGColor;
				}
				return ShellColors.Default;
			}
		}

		internal static CommandBarImageCache ImageCache
		{
			get
			{
				return CommandControl.ImageCache;
			}
		}

		bool baseBarSubclassProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 == 20)
			{
				Rectangle rectangle = new Rectangle(Point.Empty, PInvoke.GetWindowRect(msg.HWnd).Size);
				if (QEnvironment.RightToLeft)
				{
					Graphic.FillRectangleRTL(msg.WParam, this.VerticalExplorerBarBackgroundColor, rectangle);
					if (QEnvironment.IsWindows7)
					{
						Graphic.DrawLineRTL(msg.WParam, SystemColors.Control, new Point(rectangle.Width - 1, 0), new Point(rectangle.Width - 1, rectangle.Height));
						Graphic.DrawLineRTL(msg.WParam, SystemColors.ControlDark, new Point(rectangle.Width - 2, 0), new Point(rectangle.Width - 2, rectangle.Height));
					}
				}
				else
				{
					using (Graphics graphics = Graphics.FromHdc(msg.WParam))
					{
						using (SolidBrush solidBrush = new SolidBrush(this.VerticalExplorerBarBackgroundColor))
						{
							graphics.FillRectangle(solidBrush, rectangle);
						}
						if (QEnvironment.IsWindows7)
						{
							graphics.DrawLine(SystemPens.ControlDark, new Point(rectangle.Width - 1, 0), new Point(rectangle.Width - 1, rectangle.Height));
							graphics.DrawLine(SystemPens.Control, new Point(rectangle.Width - 2, 0), new Point(rectangle.Width - 2, rectangle.Height));
						}
					}
				}
				msg.Result = (IntPtr)1;
				return true;
			}
			if (msg2 != 123)
			{
				if (msg2 == 562)
				{
					if (this.IsVertical)
					{
						this.baseBarWindowSubclass.DefaultWindowProcedure(ref msg);
						base.RefreshRebar();
						return true;
					}
				}
				return false;
			}
			Point pnt = MCR.GET_POINT_LPARAM(msg.LParam);
			if (pnt.X == -1 && pnt.Y == -1)
			{
				Rectangle windowRect = PInvoke.GetWindowRect(msg.HWnd);
				pnt = new Point(QEnvironment.RightToLeft ? (windowRect.Left + 4) : (windowRect.Right - 4), windowRect.Bottom - 4);
			}
			this.ShowBarContextMenu(pnt);
			return true;
		}

		bool rebarSubclassProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 == 15)
			{
				msg.Result = PInvoke.DefWindowProc(msg.HWnd, msg.Msg, msg.WParam, msg.LParam);
				return true;
			}
			if (msg2 != 20)
			{
				return false;
			}
			Rectangle rectangle = new Rectangle(Point.Empty, PInvoke.GetWindowRect(msg.HWnd).Size);
			if (QEnvironment.RightToLeft)
			{
				Graphic.FillRectangleRTL(msg.WParam, this.VerticalExplorerBarBackgroundColor, rectangle);
			}
			else
			{
				using (Graphics graphics = Graphics.FromHdc(msg.WParam))
				{
					using (SolidBrush solidBrush = new SolidBrush(this.VerticalExplorerBarBackgroundColor))
					{
						graphics.FillRectangle(solidBrush, rectangle);
					}
				}
			}
			msg.Result = (IntPtr)1;
			return true;
		}

		void controls_GotFocus(object sender, EventArgs e)
		{
			this.OnGotFocus(e);
		}

		internal static void RefreshAll()
		{
			CommandButtonManager.Initialize();
			InstanceManager.SyncCommandBarThreads(CommandBarSyncGenres.All, CommandBarType.All, IntPtr.Zero);
			InstanceManager.SyncProcesses(32796, MCR.MAKELPARAM(7, 7), IntPtr.Zero, true);
		}

		internal static void SaveSettings(CommandBarSyncGenres flags, CommandBarType types)
		{
			if (flags.HasFlag(CommandBarSyncGenres.Config))
			{
				using (RegistryKey registryKey = RegistryUtil.CreateUserRoot(null))
				{
					registryKey.SetValue("CommandBarImagePath", Config.Path_ButtonBarIamge ?? string.Empty);
					if (types.HasFlag(CommandBarType.Horizontal1st))
					{
						registryKey.SetValue("CommandBarIconSize1st", Config.CommandBarIconSize1st);
					}
					if (types.HasFlag(CommandBarType.Horizontal2nd))
					{
						registryKey.SetValue("CommandBarIconSize2nd", Config.CommandBarIconSize2nd);
					}
					if (types.HasFlag(CommandBarType.Vertical))
					{
						registryKey.SetValue("CommandBarIconSizeVrt", Config.CommandBarIconSizeVrt);
					}
					Config.Save(registryKey);
				}
			}
			if (flags.HasFlag(CommandBarSyncGenres.Items))
			{
				CommandButtonManager.Save(types);
			}
		}

		internal static void Sync(CommandBarSyncGenres flags, CommandBarType types, IntPtr hwndExclude)
		{
			InstanceManager.SyncCommandBarThreads(flags, types, hwndExclude);
			InstanceManager.SyncProcesses(32796, MCR.MAKELPARAM((int)flags, (int)types), IntPtr.Zero, true);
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
			return this.commandControl.FocusFilterBox();
		}

		bool ICommandControlOwner.ClearFilterBox(bool fFocusListView)
		{
			return this.commandControl.ClearFilterBox(fFocusListView);
		}

		bool ICommandControlOwner.TrySetFilterBoxText(string str, bool fFiringEvent)
		{
			return this.commandControl.TrySetFilterBoxText(str, fFiringEvent);
		}

		bool ICommandControlOwner.ClearFilterBoxAutoCompleteSource()
		{
			return this.commandControl.ClearFilterBoxAutoCompleteSource();
		}

		bool ICommandControlOwner.PerformClickBuiltInItem(BuiltinCommandID id)
		{
			return this.commandControl.PerformClickBuiltInItem(id);
		}

		bool ICommandControlOwner.PerformClickFromID(int id)
		{
			return this.commandControl.PerformClickFromID(id);
		}

		bool ICommandControlOwner.UpdatePluginButton(IBarButton barButton, bool fEnabled, bool fRefreshImage)
		{
			return this.commandControl.UpdatePluginButton(barButton, fEnabled, fRefreshImage);
		}

		void ICommandControlOwner.RefreshBarState(BuiltinButtonRefreshes flag, BuiltinButtonRefreshes mask, BuiltinButtonRefreshSource source)
		{
			this.commandControl.RefreshBarState(flag, mask, source);
		}

		void ICommandControlOwner.RefreshBarStaticState(CommandBarSyncStaticCommand command, int value)
		{
			this.commandControl.RefreshBarStaticState(command, value);
		}

		void ICommandControlOwner.RefreshInstance(CommandBarSyncGenres flags)
		{
			this.commandControl.RefreshInstance(flags);
		}

		void ICommandControlOwner.RefreshVerticalBar()
		{
			if (this.IsVertical)
			{
				PInvoke.InvalidateRect(PInvoke.FindWindowEx(this.hwndRebar, IntPtr.Zero, "ToolbarWindow32", null), IntPtr.Zero, true);
				PInvoke.InvalidateRect(PInvoke.GetWindowLongPtr(this.hwndRebar, GWL.HWNDPARENT), IntPtr.Zero, true);
				PInvoke.InvalidateRect(this.hwndRebar, IntPtr.Zero, true);
				this.commandControl.RefreshOptions();
				this.Refresh();
			}
		}

		public bool CanScrollTabBarWhenWheeledOnThis(IntPtr hwnd)
		{
			return this.commandControl.CanScrollTabBarWhenWheeledOnThis(hwnd);
		}

		bool ICommandControlOwner.DropdownHasKeyFocus
		{
			get
			{
				return this.commandControl.DropdownsHaveKeyFocus;
			}
		}

		void ICommandControlOwner.NotifyShellChange(ShellNotifyInfo sni, bool fPrimaryInProcess)
		{
			this.commandControl.NotifyShellChange(sni, fPrimaryInProcess);
		}

		internal static Bitmap GetCloseButtons(BuiltinCommandID id)
		{
			return CommandControl.ImageCache.CreateImageForInfo(QCommandBar.MakeCachedInfoForCloseButtons(id), Graphic.GetSmallIconSize(ExplorerManager.WindowScaling).Width, null, false);
		}

		static CommandButtonInfo MakeCachedInfoForCloseButtons(BuiltinCommandID id)
		{
			if (id == BuiltinCommandID.CloseLeft)
			{
				if (QCommandBar.cachedInfoCloseLeft == null)
				{
					QCommandBar.cachedInfoCloseLeft = new CommandButtonInfo();
					QCommandBar.cachedInfoCloseLeft.Type = CommandType.BuiltIn;
					QCommandBar.cachedInfoCloseLeft.CommandID = (int)id;
				}
				return QCommandBar.cachedInfoCloseLeft;
			}
			if (id != BuiltinCommandID.CloseRight)
			{
				if (QCommandBar.cachedInfoCloseCurrent == null)
				{
					QCommandBar.cachedInfoCloseCurrent = new CommandButtonInfo();
					QCommandBar.cachedInfoCloseCurrent.Type = CommandType.BuiltIn;
					QCommandBar.cachedInfoCloseCurrent.CommandID = (int)id;
				}
				return QCommandBar.cachedInfoCloseCurrent;
			}
			if (QCommandBar.cachedInfoCloseRight == null)
			{
				QCommandBar.cachedInfoCloseRight = new CommandButtonInfo();
				QCommandBar.cachedInfoCloseRight.Type = CommandType.BuiltIn;
				QCommandBar.cachedInfoCloseRight.CommandID = (int)id;
			}
			return QCommandBar.cachedInfoCloseRight;
		}

		void ShowBarContextMenu(Point pnt)
		{
			if (this.contextMenuForBar.OnlyDummyItem)
			{
				Graphic.EnsureFileOperationImageKeys();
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
				PopupMenuInfo info = new PopupMenuInfo(pnt, WindowUtil.IsToolbarLocked(this.hwndRebar), ExplorerManager.AnyToolbarAutoHide, this.contextMenuForBar, this.commandBarDelegateProvider);
				new CommandBarMenuFactory(this.BarType, null).Create().Show(info);
				return;
			}
			this.contextMenuForBar.Show(pnt);
		}

		void contextMenuForBar_Opening(object sender, CancelEventArgs e)
		{
			TextImageRelation textImageRelation = this.commandControl.TextImageRelation;
			int iconSize = this.commandControl.IconSize;
			bool[] fCheckeds = new bool[]
			{
				WindowUtil.IsToolbarLocked(this.hwndRebar),
				Config.Bool(this.GetObjectForCommandBar<BitVectorArray.Section>(Scts.AutoHideCommandBar1st, Scts.AutoHideCommandBar2nd, Scts.AutoHideCommandBarV)),
				Config.Bool(this.GetObjectForCommandBar<BitVectorArray.Section>(Scts.CommandBar_Frozen1st, Scts.CommandBar_Frozen2nd, Scts.CommandBar_FrozenVrt)),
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
			CommandBarPopupMenu.OnOpening(this.contextMenuForBar, fCheckeds, toolTipText);
			this.contextMenuForBar.Alpha = Config.MenuOpacity;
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
					OptionDialog.fPluginButtonsInViewRequired = true;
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
		}

		[ComRegisterFunction]
		static void Register(Type t)
		{
			string text = t.GUID.ToString("B");
			string value = QEnvironment.IsJapanese ? "QT コマンド バー" : "QT Command Bar";
			using (RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey("CLSID\\" + text))
			{
				registryKey.SetValue(null, value);
				registryKey.SetValue("MenuText", value);
				registryKey.SetValue("HelpText", value);
			}
			using (RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Internet Explorer\\Toolbar"))
			{
				registryKey2.SetValue(text, "QCommandBar");
			}
		}

		[ComUnregisterFunction]
		static void Unregister(Type t)
		{
			string text = t.GUID.ToString("B");
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Internet Explorer\\Toolbar"))
				{
					registryKey.DeleteValue(text, false);
				}
			}
			catch
			{
			}
			try
			{
				using (RegistryKey registryKey2 = Registry.ClassesRoot.CreateSubKey("CLSID"))
				{
					registryKey2.DeleteSubKeyTree(text, false);
				}
			}
			catch
			{
			}
		}

		CommandControl commandControl;

		ExplorerManager explorerManager;

		ContextMenuStripEx contextMenuForBar;

		IContainer components;

		CommandBarDelegateProvider commandBarDelegateProvider;

		WindowSubclass rebarWindowSubclass;

		WindowSubclass baseBarWindowSubclass;

		static CommandButtonInfo cachedInfoCloseCurrent;

		static CommandButtonInfo cachedInfoCloseLeft;

		static CommandButtonInfo cachedInfoCloseRight;

		sealed class CommandControlProxyImpl : CommandControlProxy
		{
			public CommandControlProxyImpl(QCommandBar commandBar)
			{
				this.CommandBar = commandBar;
			}

			QCommandBar CommandBar { get; set; }

			public override ICommandControlOwner CommandControlOwner
			{
				get
				{
					return this.CommandBar;
				}
			}

			public override ExplorerManager ExplorerManager
			{
				get
				{
					return this.CommandBar.explorerManager;
				}
			}

			public override Size MinSize
			{
				get
				{
					return this.CommandBar.MinSize;
				}
				set
				{
					this.CommandBar.MinSize = value;
				}
			}

			public override Size MaxSize
			{
				get
				{
					return this.CommandBar.MaxSize;
				}
				set
				{
					this.CommandBar.MaxSize = value;
				}
			}

			public override IntPtr Explorer
			{
				get
				{
					return this.CommandBar.hwndExplorer;
				}
			}

			public override CommandBarType BarType
			{
				get
				{
					return this.CommandBar.BarType;
				}
			}

			public override void OnGotFocus()
			{
				this.CommandBar.OnGotFocus(EventArgs.Empty);
			}

			public override bool Shrunken
			{
				get
				{
					return this.CommandBar.Shrunken;
				}
			}

			public override int RestoreHeight
			{
				get
				{
					return this.CommandBar.RestoreHeight;
				}
				set
				{
					this.CommandBar.RestoreHeight = value;
				}
			}

			public override int Height
			{
				get
				{
					return this.CommandBar.Height;
				}
				set
				{
					this.CommandBar.Height = value;
				}
			}

			public override void RefreshRebar()
			{
				this.CommandBar.RefreshRebar();
			}

			public override bool HostedByThirdViewBar
			{
				get
				{
					return false;
				}
			}
		}
	}
}
