using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class SubDirTip : DpiAwareForm
	{
		public static int GetTipSize(Point pnt)
		{
			return Graphic.GetValueDPI<int>((float)DpiManager.GetDpiFromPoint(pnt) / 96f, SubDirTip.sizeTable[0], SubDirTip.sizeTable[1], SubDirTip.sizeTable[2], SubDirTip.sizeTable[3]);
		}

		static Color AncestorHiliteColor
		{
			get
			{
				if (!QEnvironment.InNightMode || !RendererProvider.ModeCanBeDark)
				{
					return SubDirTip.color_HilitedAncesctor;
				}
				return ShellColors.Default;
			}
		}

		public event EventHandler<ItemClickedEventArgs> MenuItemClicked;

		public event EventHandler<ItemRightClickedEventArgs> MenuItemRightClicked;

		public event EventHandler MouseLeaving;

		public event ToolStripDropDownClosedEventHandler MenuClosed;

		public event MouseEventHandler MouseWheelOnTip;

		public SubDirTip(IntPtr hwndTopLevelOnTheThread, IObjectWithRegex objectWithRegex = null)
		{
			this.hwndFocusOnMenu = hwndTopLevelOnTheThread;
			this.hwndDialogParent = hwndTopLevelOnTheThread;
			this.InitializeComponent();
			this.UpdateImages(DpiManager.DefaultDpi);
			this.contextMenuSubDir.ImageList = Graphic.ImageList;
			this.contextMenuSubDir.ThumbnailOwnerHandle = base.Handle;
			this.incrementalSelector = new IncrementalSelector(this.components, objectWithRegex);
			this.contextMenuSubDir.IncrementalSelector = this.incrementalSelector;
			PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, 0, 0, this.tipSize, this.tipSize, SWP.NOMOVE | SWP.NOACTIVATE);
		}

		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg == 33)
			{
				if (((int)((long)m.LParam) >> 16 & 65535) == 513)
				{
					if (Config.Bool(Scts.SubDirTipForInactiveWindow) && this.hwndFocusOnMenu != PInvoke.GetForegroundWindow())
					{
						PInvoke.SetFocus(this.hwndFocusOnMenu);
					}
					this.ToggleMenu();
				}
				m.Result = (IntPtr)4;
				return;
			}
			if (msg == 274 && m.WParam == (IntPtr)61472)
			{
				m.Result = IntPtr.Zero;
				return;
			}
			base.WndProc(ref m);
		}

		protected override void OnClick(EventArgs e)
		{
			if (Config.Bool(Scts.SubDirTipForInactiveWindow) && this.hwndFocusOnMenu != PInvoke.GetForegroundWindow())
			{
				PInvoke.SetFocus(this.hwndFocusOnMenu);
			}
			this.ToggleMenu();
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.DrawImage(this.Pressed ? (this.fQTG ? this.bmpQTGPressed : this.bmpPressed) : (this.fQTG ? this.bmpQTGNormal : this.bmpNormal), new Rectangle(0, 0, this.rctBmpSource.Width, this.rctBmpSource.Height), this.rctBmpSource, GraphicsUnit.Pixel);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			if (this.MouseLeaving != null && !this.Pressed)
			{
				this.MouseLeaving(this, EventArgs.Empty);
			}
			base.OnMouseLeave(e);
		}

		protected override void OnMouseWheel(MouseEventArgs e)
		{
			if (this.NotifyMouseWheel && this.MouseWheelOnTip != null)
			{
				this.MouseWheelOnTip(this, e);
			}
			base.OnMouseWheel(e);
		}

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ClassStyle |= 131072;
				createParams.ExStyle |= 134217728;
				return createParams;
			}
		}

		protected override void OnVisibleChanged(EventArgs e)
		{
			base.Opacity = 1.0;
			base.OnVisibleChanged(e);
			if (!base.Visible)
			{
				this.OwnerListViewWindow = IntPtr.Zero;
			}
		}

		protected override void OnDpiChanged(DpiChangedEventArgs e)
		{
			this.tipSize = Graphic.GetValueDPI<int>((float)e.NewDpi / 96f, SubDirTip.sizeTable[0], SubDirTip.sizeTable[1], SubDirTip.sizeTable[2], SubDirTip.sizeTable[3]);
			base.Bounds = e.NewBounds;
			this.UpdateImages(e.NewDpi);
		}

		public void ShowSubDirTip(byte[] idl, Point pnt, bool fQTG, SubFolderTipSource source, TargetView targetView = TargetView.Default)
		{
			this.SetPressed(false, fQTG);
			this.fPathIsQTG = fQTG;
			this.pntCommanded = pnt;
			this.contextMenuSubDir.IDL = idl;
			this.GroupItemInfos = null;
			this.Source = source;
			this.NotifyMouseWheel = SubDirTip.SourceIsCommandBar(this.Source);
			this.CurrentTargetView = targetView;
			PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
			base.Location = pnt;
			base.Show();
		}

		public void ShowSubDirTip(GroupItemInfo[] gis, Point pnt, SubFolderTipSource source, TargetView targetView = TargetView.Default)
		{
			this.SetPressed(false, true);
			this.fPathIsQTG = true;
			this.pntCommanded = pnt;
			this.contextMenuSubDir.IDL = null;
			this.Source = source;
			this.GroupItemInfos = gis;
			this.NotifyMouseWheel = SubDirTip.SourceIsCommandBar(this.Source);
			this.CurrentTargetView = targetView;
			PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
			base.Location = pnt;
			base.Show();
		}

		public void HideSubDirTip(bool fForce)
		{
			if (fForce)
			{
				this.fShownByKey = false;
			}
			this.contextMenuSubDir.IDL = null;
			if (this.fMenuIsVisible)
			{
				this.contextMenuSubDir.Close(ToolStripDropDownCloseReason.ItemClicked);
			}
			base.Visible = false;
		}

		public void PerformClickByKey()
		{
			if (base.Visible && !this.fMenuIsVisible)
			{
				this.fShownByKey = true;
				this.ToggleMenu();
			}
		}

		public bool ShowMenu(byte[] idl, Point pnt, bool fParent, bool fUpward, bool fByKey, bool fCropWindow, SubFolderTipSource source, TargetView targetView = TargetView.Default, byte[] idlChild = null)
		{
			this.contextMenuSubDir.Close(ToolStripDropDownCloseReason.ItemClicked);
			this.CurrentTargetView = targetView;
			if (!ShellMethods.IsIDLNullOrEmpty(idl))
			{
				this.Source = source;
				this.contextMenuSubDir.IDL = (fParent ? null : idl);
				List<ToolStripItem> list = null;
				using (ShellItem shellItem = new ShellItem(idl, true))
				{
					if (fParent)
					{
						list = this.CreateParentMenu(shellItem, null);
						list.Reverse();
					}
					else
					{
						list = new List<ToolStripItem>(this.CreateMenuItems(shellItem, idlChild));
					}
				}
				if (list != null)
				{
					this.contextMenuSubDir.SuspendLayout();
					if (list.Count > 0)
					{
						this.contextMenuSubDir.AddItemsRangeVirtual(list.ToArray());
					}
					else
					{
						if (fParent)
						{
							return false;
						}
						ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(StringResources.Global.Menu[16]);
						toolStripMenuItem.Enabled = false;
						this.contextMenuSubDir.AddItemsRangeVirtual(new ToolStripItem[]
						{
							toolStripMenuItem
						});
					}
					this.contextMenuSubDir.SetAwareDpiBeforeShowing(pnt);
					this.contextMenuSubDir.ResumeLayout();
					if (fCropWindow)
					{
						pnt = this.CropWindow(pnt, fParent ^ fUpward, (list.Count > 0) ? list[0].Height : 22);
					}
					this.contextMenuSubDir.ReferencePoint = pnt;
					this.contextMenuSubDir.SetShowingByKey(fByKey);
					this.contextMenuSubDir.Show(pnt);
					if (fParent)
					{
						this.contextMenuSubDir.Items[list.Count - 1].Select();
					}
					else if (list.Count > 0)
					{
						this.contextMenuSubDir.Items[0].Select();
					}
					this.fMenuIsVisible = true;
					return true;
				}
			}
			return false;
		}

		Point CropWindow(Point pnt, bool fUpward, int itemHeight)
		{
			Screen screen = Screen.FromPoint(pnt);
			if (fUpward)
			{
				int y = pnt.Y;
				pnt.Y -= this.contextMenuSubDir.Height;
				if (screen.Bounds.Top > pnt.Y)
				{
					if (y - screen.Bounds.Top < itemHeight * 4 + 18)
					{
						pnt.X += (QEnvironment.RightToLeft ? -26 : 26);
					}
					else
					{
						this.contextMenuSubDir.MaximumSize = new Size(0, y - screen.Bounds.Top - 8);
						pnt.Y = screen.Bounds.Top + 8;
					}
				}
			}
			else
			{
				this.contextMenuSubDir.MaximumSize = new Size(0, screen.WorkingArea.Bottom - pnt.Y);
			}
			return pnt;
		}

		public void ShowMenuForDropHilited(int iconSize, TargetView targetView = TargetView.Default)
		{
			if (base.Visible)
			{
				this.CurrentTargetView = targetView;
				this.fDropHilitedOpened = true;
				this.iconSizeDropHilited = iconSize;
				this.ToggleMenu();
			}
		}

		public void ShowMenuForBreadcrumbsRoot(Point pnt, bool fUpward, SubFolderTipSource source, IntPtr pidlDisplayedRoot)
		{
			this.contextMenuSubDir.Close(ToolStripDropDownCloseReason.ItemClicked);
			this.Source = source;
			this.contextMenuSubDir.IDL = ShellItem.RootIDL;
			List<ToolStripItem> list;
			using (ShellItem shellItem = new ShellItem(pidlDisplayedRoot, false))
			{
				list = this.CreateParentMenu(shellItem, null);
			}
			if (list.Count > 0)
			{
				list.Add(new ToolStripSeparatorEx());
			}
			using (ShellItem desktop = ShellItem.Desktop)
			{
				list.AddRange(this.CreateMenuItems(desktop, null));
			}
			if (list.Count > 0)
			{
				this.contextMenuSubDir.SuspendLayout();
				this.contextMenuSubDir.AddItemsRangeVirtual(list.ToArray());
				this.contextMenuSubDir.ResumeLayout();
				pnt = this.CropWindow(pnt, fUpward, list[0].Height);
				this.contextMenuSubDir.ReferencePoint = pnt;
				this.contextMenuSubDir.SetShowingByKey(false);
				this.contextMenuSubDir.Show(pnt);
				this.fMenuIsVisible = true;
			}
		}

		public void HideMenu()
		{
			if (this.fMenuIsVisible)
			{
				this.contextMenuSubDir.Close(ToolStripDropDownCloseReason.ItemClicked);
			}
		}

		public void OnExplorerInactivated()
		{
			if (!this.fMenuIsVisible)
			{
				this.HideSubDirTip(false);
				return;
			}
			Point mousePosition = Control.MousePosition;
			if (!this.contextMenuSubDir.Bounds.Contains(mousePosition))
			{
				foreach (Rectangle rectangle in this.lstRcts)
				{
					if (rectangle.Contains(mousePosition))
					{
						return;
					}
				}
				this.HideSubDirTip(false);
			}
		}

		public bool MouseIsOnThis()
		{
			return base.Bounds.Contains(Control.MousePosition);
		}

		public void StartDropHilitedOpen()
		{
			if (this.timerDropHilited == null)
			{
				this.timerDropHilited = new Timer(this.components);
				this.timerDropHilited.Interval = 100;
				this.timerDropHilited.Tick += this.timerDropHilited_Tick;
			}
			this.timerDropHilited.Enabled = false;
			this.timerDropHilited.Enabled = true;
		}

		void timerDropHilited_Tick(object sender, EventArgs e)
		{
			MouseButtons mouseButtons = Control.MouseButtons;
			if ((mouseButtons & MouseButtons.Left) != MouseButtons.Left && (mouseButtons & MouseButtons.Right) != MouseButtons.Right)
			{
				this.timerDropHilited.Enabled = false;
				this.HideMenu();
			}
		}

		public void FocusMenu()
		{
			this.contextMenuSubDir.Focus();
			this.contextMenuSubDir.SendToBack();
			PInvoke.SetForegroundWindow(this.contextMenuSubDir.Handle);
		}

		public static bool DirectoryHasSubItems(string path, bool fIncludeHidden, bool fIncludeSystem, bool fIncludeFiles)
		{
			try
			{
				if (PathString.IsDrive(path) && !DriveMonitor.IsReady(path))
				{
					return false;
				}
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				if (fIncludeFiles)
				{
					using (IEnumerator<FileSystemInfo> enumerator = directoryInfo.EnumerateFileSystemInfos().GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							FileSystemInfo fileSystemInfo = enumerator.Current;
							if ((fIncludeHidden || (fileSystemInfo.Attributes & FileAttributes.Hidden) == (FileAttributes)0) && (fIncludeSystem || (fileSystemInfo.Attributes & FileAttributes.System) == (FileAttributes)0))
							{
								return true;
							}
						}
						goto IL_B7;
					}
				}
				foreach (DirectoryInfo directoryInfo2 in directoryInfo.EnumerateDirectories())
				{
					if ((fIncludeHidden || (directoryInfo2.Attributes & FileAttributes.Hidden) == (FileAttributes)0) && (fIncludeSystem || (directoryInfo2.Attributes & FileAttributes.System) == (FileAttributes)0))
					{
						return true;
					}
				}
				IL_B7:;
			}
			catch
			{
			}
			return false;
		}

		public static bool SourceIsTabBar(SubFolderTipSource source)
		{
			return source == SubFolderTipSource.TabBar || source == SubFolderTipSource.SecondViewBarMenu || source == SubFolderTipSource.ThirdViewBarMenu;
		}

		public static bool SourceIsTab(SubFolderTipSource source)
		{
			return source == SubFolderTipSource.Tab || source == SubFolderTipSource.TabSecondBar || source == SubFolderTipSource.TabThirdBar;
		}

		public static bool SourceIsCommandBar(SubFolderTipSource source)
		{
			return source == SubFolderTipSource.CommandBar1st || source == SubFolderTipSource.CommandBar2nd || source == SubFolderTipSource.CommandBarVrt;
		}

		public bool IsShownByKey
		{
			get
			{
				return this.fShownByKey;
			}
		}

		public bool MenuIsVisible
		{
			get
			{
				return this.fMenuIsVisible;
			}
		}

		public bool GetMenuIsVisible(SubFolderTipSource source)
		{
			return this.fMenuIsVisible && (source == this.Source || source == SubFolderTipSource.AnySource);
		}

		public List<byte[]> ExecutedIDLs
		{
			get
			{
				return new List<byte[]>(this.lstTmepIDLs);
			}
		}

		public IList<string> ExecutedGroups
		{
			get
			{
				return this.lstTempGrps;
			}
		}

		public bool IsMouseOnMenus
		{
			get
			{
				if (!this.contextMenuSubDir.Visible)
				{
					return false;
				}
				Point mousePosition = Control.MousePosition;
				if (!this.contextMenuSubDir.Bounds.Contains(mousePosition))
				{
					foreach (Rectangle rectangle in this.lstRcts)
					{
						if (rectangle.Contains(mousePosition))
						{
							return true;
						}
					}
					return false;
				}
				return true;
			}
		}

		public bool NotifyMouseWheel { get; set; }

		public SubFolderTipSource Source { get; set; }

		public QTabItemWithView SourceTab { get; set; }

		GroupItemInfo[] GroupItemInfos { get; set; }

		public static bool DropHiliteMenuEnabled
		{
			get
			{
				return Config.Get(Scts.SubDirTip) > 0 && Config.Bool(Scts.SubDirMenuForDropHilited);
			}
		}

		public static PopupMenuCommand[] GetContextMenuCommands(TargetView viewSource)
		{
			switch (viewSource)
			{
			case TargetView.None:
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.Separator,
					PopupMenuCommand.RenameItem,
					PopupMenuCommand.OpenParent
				};
			default:
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.Separator,
					PopupMenuCommand.RenameItem,
					PopupMenuCommand.OpenParent,
					PopupMenuCommand.OpenInPlace,
					PopupMenuCommand.OpenInNewTab2nd,
					PopupMenuCommand.OpenInNewTab3rd
				};
			case TargetView.Second:
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.Separator,
					PopupMenuCommand.RenameItem,
					PopupMenuCommand.OpenParent,
					PopupMenuCommand.OpenInPlace,
					PopupMenuCommand.OpenInNewTabDef,
					PopupMenuCommand.OpenInNewTab3rd
				};
			case TargetView.Third:
				return new PopupMenuCommand[]
				{
					PopupMenuCommand.Separator,
					PopupMenuCommand.RenameItem,
					PopupMenuCommand.OpenParent,
					PopupMenuCommand.OpenInPlace,
					PopupMenuCommand.OpenInNewTabDef,
					PopupMenuCommand.OpenInNewTab2nd
				};
			}
		}

		public TargetView CurrentTargetView { get; set; }

		public IntPtr OwnerListViewWindow { get; set; }

		void contextMenuSubDir_BeforeAddItemsRangeVirtual(object sender, EventArgs e)
		{
			this.contextMenuSubDir.MaximumSize = Size.Empty;
			this.contextMenuSubDir.DisposeAllItems();
		}

		void contextMenuSubDir_Opening(object sender, CancelEventArgs e)
		{
			this.contextMenuSubDir.Alpha = Config.SubFolderMenuOpacity;
			this.rootDropDown = this.contextMenuSubDir;
		}

		void contextMenuSubDir_Closed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			this.fMenuIsVisible = false;
			this.contextMenuSubDir.DragStarted = false;
			this.fDropHilitedOpened = false;
			this.qmiDragged = null;
			this.lstRcts.Clear();
			this.HideThumbnailTooltip(true);
			this.iThumbnailIndex = -1;
			this.iToolTipIndex = -1;
			this.SetPressed(false, this.fPathIsQTG);
			base.Location = this.pntCommanded;
			if (!this.fClickClose)
			{
				this.GroupItemInfos = null;
				this.fShownByKey = false;
				this.HideSubDirTip(false);
			}
			this.fClickClose = false;
			MenuUtility.ExitMenuMode();
			if (this.MenuClosed != null)
			{
				this.MenuClosed(this, e);
			}
		}

		void ddmr_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			if (this.MenuItemClicked != null)
			{
				QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
				if (qmenuItem != null)
				{
					if (qmenuItem.Checked)
					{
						if (!qmenuItem.InTrashBin)
						{
							this.CheckedItemsClick(true);
							FolderDropDownMenu folderDropDownMenu = this.rootDropDown;
							if (folderDropDownMenu == null)
							{
								return;
							}
							folderDropDownMenu.Close(ToolStripDropDownCloseReason.ItemClicked);
							return;
						}
					}
					else
					{
						FolderDropDownMenu folderDropDownMenu2 = this.rootDropDown;
						if (folderDropDownMenu2 != null)
						{
							folderDropDownMenu2.Close(ToolStripDropDownCloseReason.ItemClicked);
						}
						this.MenuItemClicked(this, new ItemClickedEventArgs(qmenuItem, false, MouseButtons.Left, this.CurrentTargetView));
					}
				}
			}
		}

		void ddmr_ItemRightClicked(object sender, ItemRightClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null && qmenuItem.Genre != MenuGenre.SubDirTip_QTGRootItem)
			{
				FolderDropDownMenu folderDropDownMenu = (FolderDropDownMenu)sender;
				this.HideThumbnailTooltip(true);
				if (qmenuItem.Checked)
				{
					this.OnCheckedItemsRightClick(folderDropDownMenu, e);
				}
				else if (!ShellMethods.IsIDLNullOrEmpty(qmenuItem.IDL))
				{
					this.OnMenuItemRightClicked(folderDropDownMenu, e);
				}
				folderDropDownMenu.DragStarted = false;
				this.qmiDragged = null;
			}
		}

		void ddmr_ItemMiddleClicked(object sender, ItemRightClickedEventArgs e)
		{
			if (this.MenuItemClicked != null)
			{
				QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
				if (qmenuItem != null)
				{
					if (qmenuItem.Checked)
					{
						if (!qmenuItem.InTrashBin)
						{
							this.CheckedItemsClick(false);
							FolderDropDownMenu folderDropDownMenu = this.rootDropDown;
							if (folderDropDownMenu == null)
							{
								return;
							}
							folderDropDownMenu.Close(ToolStripDropDownCloseReason.ItemClicked);
							return;
						}
					}
					else
					{
						FolderDropDownMenu folderDropDownMenu2 = this.rootDropDown;
						if (folderDropDownMenu2 != null)
						{
							folderDropDownMenu2.Close(ToolStripDropDownCloseReason.ItemClicked);
						}
						this.MenuItemClicked(this, new ItemClickedEventArgs(qmenuItem, false, MouseButtons.Middle, this.CurrentTargetView));
					}
				}
			}
		}

		void ddmr_Opening(object sender, CancelEventArgs e)
		{
			DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
			QMenuItem qmenuItem = (QMenuItem)dropDownMenuEx.OwnerItem;
			dropDownMenuEx.SuspendLayout();
			try
			{
				if (qmenuItem is DirectoryMenuItem && !Directory.Exists(qmenuItem.TargetPath))
				{
					qmenuItem.OnceOpened = false;
					dropDownMenuEx.DisposeAllItems();
					dropDownMenuEx.Items.Add(new ToolStripMenuItem());
				}
				else
				{
					if (qmenuItem.OnceOpened)
					{
						if (qmenuItem.TargetModifiedDate == DateTime.MinValue)
						{
							return;
						}
						try
						{
							DateTime lastWriteTime = Directory.GetLastWriteTime(qmenuItem.TargetPath);
							if (qmenuItem.TargetModifiedDate == lastWriteTime)
							{
								return;
							}
							qmenuItem.TargetModifiedDate = lastWriteTime;
							dropDownMenuEx.DisposeAllItems();
						}
						catch
						{
							return;
						}
					}
					qmenuItem.OnceOpened = true;
					List<ToolStripItem> list = null;
					if (!ShellMethods.IsIDLNullOrEmpty(qmenuItem.IDLTarget))
					{
						using (ShellItem shellItem = new ShellItem(qmenuItem.IDLTarget, IntPtr.Zero, ResolveOption.Silent, 300, false))
						{
							if (shellItem.Available)
							{
								list = new List<ToolStripItem>(this.CreateMenuItems(shellItem, qmenuItem.IDLChild));
							}
						}
					}
					if (list != null)
					{
						dropDownMenuEx.DisposeAllItems();
						if (list.Count > 0)
						{
							dropDownMenuEx.AddItemsRangeVirtual(list.ToArray());
						}
						else
						{
							e.Cancel = true;
						}
					}
					else
					{
						dropDownMenuEx.DisposeAllItems();
						e.Cancel = true;
					}
				}
			}
			finally
			{
				dropDownMenuEx.ResumeLayout();
			}
		}

		void ddmr_CommandBarItem_Opening(object sender, CancelEventArgs e)
		{
			DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
			QMenuItem qmenuItem = dropDownMenuEx.OwnerItem as QMenuItem;
			ICommandButton commandButton = dropDownMenuEx.OwnerItem as ICommandButton;
			bool flag = dropDownMenuEx.OwnerItem != null && !(dropDownMenuEx.OwnerItem.Owner is ToolStripDropDown);
			dropDownMenuEx.SuspendLayout();
			try
			{
				if (qmenuItem != null)
				{
					if (qmenuItem is DirectoryMenuItem && !Directory.Exists(qmenuItem.TargetPath))
					{
						qmenuItem.OnceOpened = false;
						dropDownMenuEx.DisposeAllItems();
						dropDownMenuEx.Items.Add(new ToolStripMenuItem());
						return;
					}
					if (qmenuItem.OnceOpened)
					{
						if (qmenuItem.TargetModifiedDate == DateTime.MinValue)
						{
							return;
						}
						try
						{
							DateTime lastWriteTime = Directory.GetLastWriteTime(qmenuItem.TargetPath);
							if (qmenuItem.TargetModifiedDate == lastWriteTime)
							{
								return;
							}
							qmenuItem.TargetModifiedDate = lastWriteTime;
							dropDownMenuEx.DisposeAllItems();
						}
						catch
						{
							return;
						}
					}
					qmenuItem.OnceOpened = true;
				}
				List<ToolStripItem> list = null;
				if (commandButton != null && commandButton.ButtonInfo != null)
				{
					using (ShellItem shellItem = commandButton.ButtonInfo.CreateShellItem(IntPtr.Zero, ResolveOption.Silent, commandButton.ButtonInfo.ResolutionTimeout, true, false))
					{
						if (shellItem.Available)
						{
							list = new List<ToolStripItem>(this.CreateMenuItems(shellItem, null));
						}
						goto IL_18A;
					}
				}
				if (!ShellMethods.IsIDLNullOrEmpty(qmenuItem.IDLTarget))
				{
					using (ShellItem shellItem2 = new ShellItem(qmenuItem.IDLTarget, IntPtr.Zero, ResolveOption.Silent, 300, false))
					{
						if (shellItem2.Available)
						{
							list = new List<ToolStripItem>(this.CreateMenuItems(shellItem2, qmenuItem.IDLChild));
						}
					}
				}
				IL_18A:
				if (list != null)
				{
					dropDownMenuEx.DisposeAllItems();
					if (list.Count > 0)
					{
						dropDownMenuEx.AddItemsRangeVirtual(list.ToArray());
					}
					else if (flag)
					{
						dropDownMenuEx.Items.Add(MenuUtility.CreateDummyItem(true));
					}
					else
					{
						e.Cancel = true;
					}
				}
				else
				{
					dropDownMenuEx.DisposeAllItems();
					e.Cancel = true;
				}
			}
			finally
			{
				dropDownMenuEx.ResumeLayout();
			}
		}

		void ddmr_Opened(object sender, EventArgs e)
		{
			this.lstRcts.Add(((DropDownMenuEx)sender).Bounds);
		}

		void ddmr_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
			if (Keys.Left <= e.KeyCode && e.KeyCode <= Keys.Down)
			{
				if (this.timerToolTipByKey != null)
				{
					this.timerToolTipByKey.Enabled = false;
				}
				if (this.iToolTipIndex != -1 && (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down))
				{
					((DropDownMenuEx)sender).UpdateToolTipEx(null);
				}
				this.iToolTipIndex = -1;
				return;
			}
			if (e.KeyCode == Keys.Escape)
			{
				this.HideThumbnailTooltip(true);
			}
		}

		void ddmr_KeyUp(object sender, KeyEventArgs e)
		{
			if ((Keys.Left <= e.KeyCode && e.KeyCode <= Keys.Down) || e.KeyCode == Keys.End || e.KeyCode == Keys.Home || e.KeyCode == Keys.Prior || e.KeyCode == Keys.Next)
			{
				DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
				dropDownMenuEx.UpdateToolTipEx(null);
				foreach (object obj in dropDownMenuEx.Items)
				{
					ToolStripItem toolStripItem = (ToolStripItem)obj;
					if (toolStripItem.Selected)
					{
						if (e.KeyCode == (QEnvironment.RightToLeft ? Keys.Left : Keys.Right) && e.Modifiers == Keys.None)
						{
							QMenuItem qmenuItem = toolStripItem as QMenuItem;
							if (qmenuItem != null && qmenuItem.Target == MenuTarget.Folder && qmenuItem.IsDeadLink && !qmenuItem.HasDropDownItems)
							{
								this.CreateDropDownFor(qmenuItem);
								if (qmenuItem.HasDropDownItems)
								{
									qmenuItem.IsDeadLink = false;
									qmenuItem.ShowDropDown();
									break;
								}
								break;
							}
						}
						SubDirTip.ToolStripMenuItemEx toolStripMenuItemEx = toolStripItem as SubDirTip.ToolStripMenuItemEx;
						if (toolStripMenuItemEx != null)
						{
							dropDownMenuEx.SuppressMouseMoveOnce = true;
							if (!this.ShowThumbnailTooltip(toolStripMenuItemEx, true, false))
							{
								if (toolStripMenuItemEx.ThumbnailIndex != this.iToolTipIndex)
								{
									if (this.timerToolTipByKey == null)
									{
										this.timerToolTipByKey = new Timer(this.components);
										this.timerToolTipByKey.Interval = SystemInformation.MouseHoverTime;
										this.timerToolTipByKey.Tick += this.timerToolTipByKey_Tick;
									}
									this.timerToolTipByKey.Tag = toolStripMenuItemEx;
									this.timerToolTipByKey.Enabled = false;
									this.timerToolTipByKey.Enabled = true;
								}
							}
							return;
						}
						break;
					}
				}
				this.HideThumbnailTooltip(true);
			}
		}

		void ddmr_MenuScroll(object sender, EventArgs e)
		{
			this.HideThumbnailTooltip(true);
		}

		void ddmr_MenuMouseMove(object sender, QMenuMouseEventArgs e)
		{
			QMenuItem item = e.Item;
			if (item != null)
			{
				SubDirTip.ToolStripMenuItemEx toolStripMenuItemEx = item as SubDirTip.ToolStripMenuItemEx;
				if (toolStripMenuItemEx != null)
				{
					this.ShowThumbnailTooltip(toolStripMenuItemEx, false, true);
					return;
				}
				this.HideThumbnailTooltip(4);
			}
		}

		void ddmr_Renaming(object sender, QCancelEventArgs e)
		{
			this.HideThumbnailTooltip(true);
		}

		void timerToolTipByKey_Tick(object sender, EventArgs e)
		{
			try
			{
				this.timerToolTipByKey.Enabled = false;
				SubDirTip.ToolStripMenuItemEx toolStripMenuItemEx = this.timerToolTipByKey.Tag as SubDirTip.ToolStripMenuItemEx;
				if (toolStripMenuItemEx != null && !toolStripMenuItemEx.IsDisposed && this.fMenuIsVisible)
				{
					DropDownMenuEx dropDownMenuEx = toolStripMenuItemEx.Owner as DropDownMenuEx;
					if (dropDownMenuEx != null && dropDownMenuEx.Visible && !dropDownMenuEx.IsDisposed && !dropDownMenuEx.Disposing)
					{
						dropDownMenuEx.UpdateToolTipEx(toolStripMenuItemEx);
						this.iToolTipIndex = toolStripMenuItemEx.ThumbnailIndex;
					}
				}
				this.timerToolTipByKey.Tag = null;
			}
			catch (Exception)
			{
			}
		}

		void qmi_BeforeMouseHover(object sender, EventArgs e)
		{
			QMenuItem qmenuItem = (QMenuItem)sender;
			if (qmenuItem.ForceToolTip || Control.ModifierKeys == Keys.Shift)
			{
				if (qmenuItem.ToolTipText == null || qmenuItem.ToolTipText == qmenuItem.OriginalTitle)
				{
					string text = qmenuItem.OriginalTitle;
					using (ShellItem shellItem = new ShellItem(qmenuItem.IDL, false))
					{
						string shellInfoTipText = ShellMethods.GetShellInfoTipText(shellItem.PIDL, true);
						if (shellInfoTipText != null)
						{
							if (string.IsNullOrEmpty(text))
							{
								text = shellInfoTipText;
							}
							else
							{
								text = text + "\r\n" + shellInfoTipText;
							}
						}
					}
					qmenuItem.ToolTipText = text;
					return;
				}
			}
			else if (qmenuItem.OriginalTitle != null)
			{
				qmenuItem.ToolTipText = qmenuItem.OriginalTitle;
			}
		}

		void qmi_QueryVirtualMenu(object sender, EventArgs e)
		{
			QMenuItem qmenuItem = (QMenuItem)sender;
			qmenuItem.BeforeMouseHover += this.qmi_BeforeMouseHover;
			if (qmenuItem.IsDeadLink || qmenuItem.InTrashBin)
			{
				return;
			}
			bool flag = qmenuItem.TargetPath != null && PathString.IsFloppyDrive(qmenuItem.TargetPath);
			bool flag2 = !flag;
			if (qmenuItem.IsFileSystemDirectory && !flag)
			{
				flag2 = (PathString.IsGodModesRoot(qmenuItem.Path) || SubDirTip.DirectoryHasSubItems(qmenuItem.TargetPath, Config.Bool(Scts.SubDirTipMenuIncludeHiddens), Config.Bool(Scts.SubDirTipMenuIncludeSystems), Config.Bool(Scts.SubDirTipMenuIncludeFiles)));
			}
			if (qmenuItem.Target == MenuTarget.Folder)
			{
				if (flag2)
				{
					this.CreateDropDownFor(qmenuItem);
					return;
				}
				qmenuItem.FileDrop += this.qmi_FileDrop;
			}
		}

		void qmi_FileDrop(object sender, EventArgs e)
		{
			QMenuItem qmenuItem = (QMenuItem)sender;
			if (!qmenuItem.OnceDropDownCreated)
			{
				this.CreateDropDownFor(qmenuItem);
			}
		}

		public void CreateDropDownFor(QMenuItem qmi)
		{
			FolderDropDownMenu folderDropDownMenu = new FolderDropDownMenu(null, false, false, false, this.hwndDialogParent, false, true, true);
			folderDropDownMenu.SuspendLayout();
			folderDropDownMenu.CheckOnEdgeClick = true;
			folderDropDownMenu.ImageList = Graphic.ImageList;
			folderDropDownMenu.Items.Add(new ToolStripMenuItem("dummy"));
			folderDropDownMenu.SpaceKeyExecute = true;
			folderDropDownMenu.IDL = qmi.IDL;
			folderDropDownMenu.ThumbnailOwnerHandle = base.Handle;
			folderDropDownMenu.IncrementalSelector = this.incrementalSelector;
			folderDropDownMenu.Opening += this.ddmr_Opening;
			folderDropDownMenu.Opened += this.ddmr_Opened;
			folderDropDownMenu.ItemClicked += this.ddmr_ItemClicked;
			folderDropDownMenu.ItemRightClicked += this.ddmr_ItemRightClicked;
			folderDropDownMenu.ItemMiddleClicked += this.ddmr_ItemMiddleClicked;
			folderDropDownMenu.MouseLeave += this.ddmr_MouseLeave;
			folderDropDownMenu.MenuScroll += this.ddmr_MenuScroll;
			folderDropDownMenu.MenuMouseMove += this.ddmr_MenuMouseMove;
			folderDropDownMenu.MenuDragEnter += this.ddmr_MenuDragEnter;
			folderDropDownMenu.MenuDragMove += this.ddmr_MenuDragMove;
			folderDropDownMenu.MenuMouseUpBeforeDragStart += this.ddmr_MenuMouseUpBeforeDragStart;
			folderDropDownMenu.MenuMouseDown += this.ddmr_MenuMouseDown;
			folderDropDownMenu.MenuMouseUp += this.ddmr_MenuMouseUp;
			folderDropDownMenu.Renaming += this.ddmr_Renaming;
			if (qmi.IsFileSystem || qmi.IsStorage)
			{
				folderDropDownMenu.KeyUp += this.ddmr_KeyUp;
				folderDropDownMenu.PreviewKeyDown += this.ddmr_PreviewKeyDown;
			}
			qmi.DropDown = folderDropDownMenu;
			qmi.OnceDropDownCreated = true;
			folderDropDownMenu.ResumeLayout();
		}

		void groupRootMenuItem_QueryVirtualMenu(object sender, EventArgs e)
		{
			ToolStripDropDownItem toolStripDropDownItem = (QMenuItem)sender;
			FolderDropDownMenu folderDropDownMenu = new FolderDropDownMenu(null, false, false, false, this.hwndDialogParent, false, true, true);
			folderDropDownMenu.SuspendLayout();
			folderDropDownMenu.CheckOnEdgeClick = true;
			folderDropDownMenu.ImageList = Graphic.ImageList;
			folderDropDownMenu.Items.Add(new ToolStripMenuItem("dummy"));
			folderDropDownMenu.SpaceKeyExecute = true;
			folderDropDownMenu.IncrementalSelector = this.incrementalSelector;
			folderDropDownMenu.Opening += this.groupRootDropDown_Opening;
			folderDropDownMenu.Opened += this.ddmr_Opened;
			folderDropDownMenu.ItemClicked += this.ddmr_ItemClicked;
			folderDropDownMenu.ItemRightClicked += this.ddmr_ItemRightClicked;
			folderDropDownMenu.ItemMiddleClicked += this.ddmr_ItemMiddleClicked;
			folderDropDownMenu.MenuDragEnter += this.ddmr_MenuDragEnter;
			folderDropDownMenu.ResumeLayout();
			toolStripDropDownItem.DropDown = folderDropDownMenu;
		}

		void groupRootDropDown_Opening(object sender, CancelEventArgs e)
		{
			FolderDropDownMenu folderDropDownMenu = (FolderDropDownMenu)sender;
			QMenuItem qmenuItem = (QMenuItem)folderDropDownMenu.OwnerItem;
			folderDropDownMenu.SuspendLayout();
			try
			{
				folderDropDownMenu.Items[0].Dispose();
				folderDropDownMenu.Opening -= this.groupRootDropDown_Opening;
				if (qmenuItem.GroupItemInfo != null && qmenuItem.GroupItemInfo.Items.Count > 0)
				{
					QMenuItem[] array = this.CreateGroupSubItems(qmenuItem.GroupItemInfo);
					if (array != null && array.Length != 0)
					{
						DropDownMenuEx dropDownMenuEx = folderDropDownMenu;
						ToolStripItem[] lstItems = array;
						dropDownMenuEx.AddItemsRangeVirtual(lstItems);
						return;
					}
				}
				e.Cancel = true;
			}
			finally
			{
				folderDropDownMenu.ResumeLayout();
			}
		}

		void groupFileMenuItem_QueryVirtualMenu(object sender, EventArgs e)
		{
			QMenuItem qmenuItem = (QMenuItem)sender;
			FolderDropDownMenu folderDropDownMenu = new FolderDropDownMenu(null, false, false, false, this.hwndDialogParent, false, true, true);
			folderDropDownMenu.SuspendLayout();
			folderDropDownMenu.CheckOnEdgeClick = true;
			folderDropDownMenu.ImageList = Graphic.ImageList;
			folderDropDownMenu.Items.Add(new ToolStripMenuItem("dummy"));
			folderDropDownMenu.SpaceKeyExecute = true;
			folderDropDownMenu.IncrementalSelector = this.incrementalSelector;
			folderDropDownMenu.GroupFileResolver = new GroupFileResolver(qmenuItem.TargetPath);
			folderDropDownMenu.Opening += this.groupFileDropDown_Opening;
			folderDropDownMenu.Opened += this.ddmr_Opened;
			folderDropDownMenu.ItemClicked += this.ddmr_ItemClicked;
			folderDropDownMenu.ItemRightClicked += this.ddmr_ItemRightClicked;
			folderDropDownMenu.ItemMiddleClicked += this.ddmr_ItemMiddleClicked;
			folderDropDownMenu.MenuDragEnter += this.ddmr_MenuDragEnter;
			qmenuItem.DropDown = folderDropDownMenu;
			folderDropDownMenu.ResumeLayout();
		}

		void groupFileDropDown_Opening(object sender, CancelEventArgs e)
		{
			FolderDropDownMenu folderDropDownMenu = (FolderDropDownMenu)sender;
			folderDropDownMenu.SuspendLayout();
			folderDropDownMenu.DisposeAllItems();
			folderDropDownMenu.Opening -= this.groupFileDropDown_Opening;
			if (folderDropDownMenu.GroupFileResolver != null)
			{
				folderDropDownMenu.Items.AddRange(this.CreateGroupItems(folderDropDownMenu.GroupFileResolver.Resolve()));
			}
			folderDropDownMenu.ResumeLayout();
		}

		void ddmr_MenuMouseDown(object sender, QMenuMouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
			{
				QMenuItem item = e.Item;
				if (item != null && item.Genre != MenuGenre.SubDirTip_QTGRootItem)
				{
					DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
					dropDownMenuEx.SuppressStartIndex = dropDownMenuEx.Items.IndexOf(item);
					dropDownMenuEx.DragStarted = true;
					this.qmiDragged = item;
					this.pntDragStart = e.Location;
				}
			}
		}

		void ddmr_MenuMouseUp(object sender, QMenuMouseEventArgs e)
		{
			this.qmiDragged = null;
		}

		void ddmr_MenuDragMove(object sender, MouseEventArgs e)
		{
			if ((e.Button == MouseButtons.Left || e.Button == MouseButtons.Right) && this.qmiDragged != null)
			{
				FolderDropDownMenu folderDropDownMenu = (FolderDropDownMenu)sender;
				if (DragDropUtils.OutOfSystemDragSize(this.pntDragStart, e.Location, folderDropDownMenu.Scaling))
				{
					folderDropDownMenu.DragStarted = false;
					this.HideThumbnailTooltip(0);
					if (this.qmiDragged.Checked)
					{
						this.DoDragDropCheckedItems(folderDropDownMenu);
						return;
					}
					folderDropDownMenu.StartWatchingShellChange(new QMenuItem[]
					{
						this.qmiDragged
					});
					ShellMethods.DoDragDrop(this.qmiDragged.IDL, DragDropEffects.Copy | DragDropEffects.Move | DragDropEffects.Link, true);
					this.qmiDragged = null;
					return;
				}
			}
		}

		void ddmr_MouseLeave(object sender, EventArgs e)
		{
			DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
			dropDownMenuEx.DragStarted = false;
			if (!dropDownMenuEx.Bounds.Contains(Control.MousePosition))
			{
				DropDownMenuBase dropDownMenuBase = Control.FromHandle(PInvoke.WindowFromPoint(Control.MousePosition)) as DropDownMenuBase;
				if (dropDownMenuBase == null || dropDownMenuBase.OwnerItem == null || dropDownMenuBase.OwnerItem.Owner != dropDownMenuEx)
				{
					this.HideThumbnailTooltip(1);
				}
			}
		}

		void ddmr_MenuMouseUpBeforeDragStart(object sender, EventArgs e)
		{
			this.qmiDragged = null;
			this.HideThumbnailTooltip(2);
		}

		void ddmr_MenuDragEnter(object sender, EventArgs e)
		{
			if (this.hwndFocusOnMenu != IntPtr.Zero && this.hwndFocusOnMenu != PInvoke.GetFocus())
			{
				PInvoke.SetFocus(this.hwndFocusOnMenu);
			}
		}

		void ddmr_Directory_Opened(object sender, EventArgs e)
		{
			this.fMenuIsVisible = true;
			this.rootDropDown = (FolderDropDownMenu)sender;
		}

		void ddmr_Directory_Closed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			this.fMenuIsVisible = false;
			this.qmiDragged = null;
			this.lstRcts.Clear();
			this.HideThumbnailTooltip(true);
			this.iThumbnailIndex = -1;
			this.iToolTipIndex = -1;
			((DropDownMenuEx)sender).UncheckChildren();
			this.rootDropDown = this.contextMenuSubDir;
		}

		void ddmr_DesktopContents_Opening(object sender, CancelEventArgs e)
		{
			FolderDropDownMenu folderDropDownMenu = (FolderDropDownMenu)sender;
			folderDropDownMenu.SuspendLayout();
			try
			{
				if (folderDropDownMenu.OnceOpened)
				{
					try
					{
						DateTime lastWriteTime = Directory.GetLastWriteTime(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
						if (folderDropDownMenu.ModifiiedDate == lastWriteTime)
						{
							return;
						}
						folderDropDownMenu.ModifiiedDate = lastWriteTime;
						folderDropDownMenu.DisposeAllItems();
					}
					catch
					{
						return;
					}
				}
				folderDropDownMenu.OnceOpened = true;
				List<ToolStripItem> list = null;
				using (ShellItem desktop = ShellItem.Desktop)
				{
					if (desktop.Available)
					{
						list = new List<ToolStripItem>(this.CreateMenuItems(desktop, null));
					}
				}
				if (list != null)
				{
					folderDropDownMenu.DisposeAllItems();
					if (list.Count > 0)
					{
						folderDropDownMenu.AddItemsRangeVirtual(list.ToArray());
					}
					else
					{
						e.Cancel = true;
					}
				}
				else
				{
					folderDropDownMenu.DisposeAllItems();
					e.Cancel = true;
				}
			}
			finally
			{
				folderDropDownMenu.ResumeLayout();
			}
		}

		public void NotifyDekstopContentsVisibleChange(bool fVisible)
		{
			this.fMenuIsVisible = fVisible;
			if (fVisible)
			{
				this.Source = SubFolderTipSource.DesktopContents;
				this.rootDropDown = null;
			}
		}

		public FolderDropDownMenu CreateDirectoryDropDown(byte[] idl, SubFolderTipSource source, GroupFileResolver groupFileResolver = null, TargetView targetView = TargetView.Default)
		{
			this.Source = source;
			this.CurrentTargetView = targetView;
			FolderDropDownMenu folderDropDownMenu = new FolderDropDownMenu(null, false, false, true, this.hwndDialogParent, false, true, true);
			folderDropDownMenu.CheckOnEdgeClick = true;
			folderDropDownMenu.ImageList = Graphic.ImageList;
			folderDropDownMenu.Items.Add(new ToolStripMenuItem("dummy"));
			folderDropDownMenu.SpaceKeyExecute = true;
			folderDropDownMenu.IDL = idl;
			folderDropDownMenu.ThumbnailOwnerHandle = base.Handle;
			folderDropDownMenu.IncrementalSelector = this.incrementalSelector;
			if (groupFileResolver != null)
			{
				folderDropDownMenu.GroupFileResolver = groupFileResolver;
				folderDropDownMenu.Opening += this.groupFileDropDown_Opening;
			}
			else
			{
				SubFolderTipSource source2 = this.Source;
				if (source2 - SubFolderTipSource.CommandBar1st > 2)
				{
					if (source2 != SubFolderTipSource.DesktopContents)
					{
						folderDropDownMenu.Opening += this.ddmr_Opening;
					}
					else
					{
						folderDropDownMenu.Opening += this.ddmr_DesktopContents_Opening;
					}
				}
				else
				{
					folderDropDownMenu.Opening += this.ddmr_CommandBarItem_Opening;
				}
			}
			folderDropDownMenu.Opened += this.ddmr_Opened;
			folderDropDownMenu.Opened += this.ddmr_Directory_Opened;
			folderDropDownMenu.Closed += this.ddmr_Directory_Closed;
			folderDropDownMenu.ItemClicked += this.ddmr_ItemClicked;
			folderDropDownMenu.ItemRightClicked += this.ddmr_ItemRightClicked;
			folderDropDownMenu.ItemMiddleClicked += this.ddmr_ItemMiddleClicked;
			folderDropDownMenu.MouseLeave += this.ddmr_MouseLeave;
			folderDropDownMenu.MenuScroll += this.ddmr_MenuScroll;
			folderDropDownMenu.MenuMouseMove += this.ddmr_MenuMouseMove;
			folderDropDownMenu.MenuDragEnter += this.ddmr_MenuDragEnter;
			folderDropDownMenu.MenuDragMove += this.ddmr_MenuDragMove;
			folderDropDownMenu.MenuMouseUpBeforeDragStart += this.ddmr_MenuMouseUpBeforeDragStart;
			folderDropDownMenu.MenuMouseDown += this.ddmr_MenuMouseDown;
			folderDropDownMenu.MenuMouseUp += this.ddmr_MenuMouseUp;
			folderDropDownMenu.KeyUp += this.ddmr_KeyUp;
			folderDropDownMenu.PreviewKeyDown += this.ddmr_PreviewKeyDown;
			return folderDropDownMenu;
		}

		public IEnumerable<ToolStripItem> CreateDesktopItems()
		{
			this.Source = SubFolderTipSource.DesktopContents;
			using (ShellItem desktop = ShellItem.Desktop)
			{
				if (desktop.Available)
				{
					return this.CreateMenuItems(desktop, null);
				}
			}
			throw new Exception("Failed to enumerate desktop itmes. this would be critical error.");
		}

		public ToolStripDropDown CreateGroupFileDropDown(GroupFileResolver groupFileResolver, SubFolderTipSource source)
		{
			return this.CreateDirectoryDropDown(null, source, groupFileResolver, TargetView.Default);
		}

		ToolStripItem[] CreateGroupItems(GroupItemInfo[] groupItemInfos)
		{
			if (QGroupOpener.ExpandsToRoot)
			{
				List<ToolStripItem> list = new List<ToolStripItem>();
				EventPack ep = new EventPack(() => this, this.Source)
				{
					TargetView = this.CurrentTargetView
				};
				for (int i = 0; i < groupItemInfos.Length; i++)
				{
					list.AddRange(MenuUtility.MakeGroupSubItems(groupItemInfos[i], true, ep));
					if (i < groupItemInfos.Length - 1)
					{
						list.Add(new ToolStripSeparatorEx());
					}
				}
				return list.ToArray();
			}
			List<ToolStripItem> list2 = new List<ToolStripItem>();
			for (int j = 0; j < groupItemInfos.Length; j++)
			{
				QMenuItem qmenuItem = new QMenuItem(groupItemInfos[j].Name, MenuGenre.SubDirTip_QTGRootItem);
				qmenuItem.Name = groupItemInfos[j].Name;
				qmenuItem.GroupItemInfo = groupItemInfos[j];
				qmenuItem.SetImageReservationKey(groupItemInfos[j].EnsurePath(0), null);
				qmenuItem.QueryVirtualMenu += this.groupRootMenuItem_QueryVirtualMenu;
				list2.Add(qmenuItem);
			}
			return list2.ToArray();
		}

		QMenuItem[] CreateGroupSubItems(GroupItemInfo gi)
		{
			List<QMenuItem> list = new List<QMenuItem>();
			for (int i = 0; i < gi.Items.Count; i++)
			{
				using (ShellItem shellItem = new ShellItem(gi.Items[i], IntPtr.Zero, ResolveOption.Silent, 3000, false))
				{
					if (shellItem.Available)
					{
						string displayName = shellItem.DisplayName;
						bool flag;
						string title = PathString.MakeMenuEllipsis(displayName, out flag, false);
						string str = string.IsNullOrEmpty(gi.Name) ? string.Empty : (gi.Name + ", ");
						QMenuItem qmenuItem = new QMenuItem(title, MenuTarget.Folder, MenuGenre.SubDirTip_QTGItem);
						qmenuItem.Path = (qmenuItem.TargetPath = gi.EnsurePath(i));
						qmenuItem.IDL = (qmenuItem.IDLTarget = gi.Items[i]);
						qmenuItem.ForceToolTip = PathString.IsNamespace(qmenuItem.TargetPath);
						qmenuItem.OriginalTitle = (flag ? displayName : null);
						qmenuItem.ToolTipText = str + (qmenuItem.ForceToolTip ? qmenuItem.Text : qmenuItem.Path);
						qmenuItem.IsFileSystem = shellItem.IsFileSystem;
						qmenuItem.IsFileSystemDirectory = Directory.Exists(qmenuItem.Path);
						qmenuItem.Exists = false;
						qmenuItem.SetImageReservationKey(qmenuItem.Path, null);
						qmenuItem.QueryVirtualMenu += this.qmi_QueryVirtualMenu;
						list.Add(qmenuItem);
					}
				}
			}
			return list.ToArray();
		}

		public void UpdateEventInfo(SubFolderTipSource source, TargetView targetView)
		{
			this.Source = source;
			this.CurrentTargetView = targetView;
		}

		static SHCONTF MakeSHCONTF()
		{
			SHCONTF shcontf = SHCONTF.FOLDERS | SHCONTF.ENABLE_ASYNC;
			if (Config.Bool(Scts.SubDirTipMenuIncludeFiles))
			{
				shcontf |= SHCONTF.NONFOLDERS;
			}
			if (Config.Bool(Scts.SubDirTipMenuIncludeHiddens))
			{
				shcontf |= SHCONTF.INCLUDEHIDDEN;
				if (Config.Bool(Scts.SubDirTipMenuIncludeSystems))
				{
					shcontf |= SHCONTF.INCLUDESUPERHIDDEN;
				}
			}
			return shcontf;
		}

		public IEnumerable<ToolStripItem> CreateMenuItems(ShellItem shellItem, byte[] idlChild = null)
		{
			if (shellItem == null || !shellItem.Available)
			{
				return new List<ToolStripItem>();
			}
			if (!Config.Bool(Scts.SubDirMenuNoSortLibraray) && shellItem.HasPath && PathString.IsLibraryItemRoot(shellItem.Path))
			{
				IShellLibrary shellLibrary = null;
				object obj = null;
				try
				{
					if (PInvoke.SHCreateLibrary(out shellLibrary) == 0 && shellLibrary.LoadLibraryFromItem(shellItem.ComObject, 0) == 0 && shellLibrary.GetFolders(LIBRARYFOLDERFILTER.LFF_ALLITEMS, COMGUIDS.IID_IShellItemArray, out obj) == 0)
					{
						IShellItemArray shellItemArray = obj as IShellItemArray;
						if (shellItemArray != null)
						{
							List<IntPtr> list = shellItemArray.ExtractToPidl();
							if (list.Count > 0)
							{
								List<ToolStripItem> list2 = new List<ToolStripItem>();
								foreach (IntPtr pidl in list)
								{
									using (ShellItem shellItem2 = new ShellItem(pidl, true))
									{
										List<QMenuItem> list3 = this.CreateMenuItemsCore(shellItem2, idlChild);
										if (list3 != null && list3.Count > 0)
										{
											if (list2.Count > 0)
											{
												list2.Add(new ToolStripSeparatorEx(true));
											}
											list2.AddRange(list3);
										}
									}
								}
								return list2;
							}
						}
					}
				}
				finally
				{
					if (shellLibrary != null)
					{
						Marshal.ReleaseComObject(shellLibrary);
					}
					if (obj != null)
					{
						Marshal.ReleaseComObject(obj);
					}
				}
			}
			return this.CreateMenuItemsCore(shellItem, idlChild);
		}

		List<QMenuItem> CreateMenuItemsCore(ShellItem shellItem, byte[] idlChild)
		{
			List<QMenuItem> list = new List<QMenuItem>();
			List<QMenuItem> list2 = new List<QMenuItem>();
			IShellFolder shellFolder = null;
			IEnumIDList enumIDList = null;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr pidl = IntPtr.Zero;
			if (idlChild != null)
			{
				intPtr = ShellMethods.CreateIDL(idlChild);
				pidl = PInvoke.ILFindLastID(intPtr);
			}
			bool specialColorPending = !Config.Bool(Scts.SubDirMenuIgnoreCustomColors);
			try
			{
				shellFolder = shellItem.ShellFolder;
				if (shellFolder == null || shellFolder.EnumObjects(IntPtr.Zero, SubDirTip.MakeSHCONTF(), out enumIDList) != 0)
				{
					return list;
				}
				bool flag = ShellMethods.IsTrashBin(shellItem.PIDL);
				bool flag2 = PathString.IsDrive(shellItem.Path);
				IntPtr intPtr2;
				int num;
				while (enumIDList.Next(1, out intPtr2, out num) == 0)
				{
					using (ShellItem shellItem2 = new ShellItem(PInvoke.ILCombine(shellItem.PIDL, intPtr2), true))
					{
						try
						{
							FileAttributes fileAttributes = (FileAttributes)0;
							DateTime modifiedDate = DateTime.MinValue;
							DateTime targetModifiedDate = DateTime.MinValue;
							SFGAO sfgao = SFGAO.STORAGE | SFGAO.LINK | SFGAO.STREAM | SFGAO.BROWSABLE | SFGAO.FOLDER | SFGAO.FILESYSTEM;
							if (shellFolder.GetAttributesOf(1, new IntPtr[]
							{
								intPtr2
							}, ref sfgao) == 0)
							{
								string displayName = ShellMethods.GetDisplayName(shellFolder, intPtr2, false);
								string text = displayName;
								byte[] idl = shellItem2.IDL;
								byte[] idltarget = idl;
								string displayName2 = ShellMethods.GetDisplayName(shellFolder, intPtr2, true);
								bool flag3;
								string title = PathString.MakeMenuEllipsis(displayName2, out flag3, flag);
								bool flag4 = (sfgao & SFGAO.LINK) == SFGAO.LINK && !flag;
								bool flag5 = (sfgao & SFGAO.BROWSABLE) == SFGAO.BROWSABLE;
								bool flag6 = (sfgao & SFGAO.STREAM) == SFGAO.STREAM;
								bool flag7 = (sfgao & SFGAO.STORAGE) == SFGAO.STORAGE;
								bool flag8 = (sfgao & SFGAO.FOLDER) == SFGAO.FOLDER;
								bool flag9 = (sfgao & SFGAO.FILESYSTEM) == SFGAO.FILESYSTEM;
								bool flag10 = false;
								bool flag11 = PathString.IsDrive(displayName);
								if (flag9 && !flag)
								{
									try
									{
										if (flag11 && !DriveMonitor.IsReady(displayName))
										{
											fileAttributes = FileAttributes.Directory;
											targetModifiedDate = (modifiedDate = DateTime.Now);
										}
										else
										{
											WIN32_FIND_DATA win32_FIND_DATA = default(WIN32_FIND_DATA);
											IntPtr intPtr3 = PInvoke.FindFirstFile(displayName, ref win32_FIND_DATA);
											if (W32.INVALID_HANDLE_VALUE != intPtr3)
											{
												try
												{
													fileAttributes = win32_FIND_DATA.dwFileAttributes;
													targetModifiedDate = (modifiedDate = DateTime.FromFileTimeUtc((long)((ulong)win32_FIND_DATA.ftLastWriteTime_dwHighDateTime << 32 | (ulong)win32_FIND_DATA.ftLastWriteTime_dwLowDateTime)).ToLocalTime());
												}
												finally
												{
													PInvoke.FindClose(intPtr3);
												}
											}
										}
									}
									catch (Exception)
									{
									}
								}
								bool flag12 = flag11 || (fileAttributes & FileAttributes.Directory) > (FileAttributes)0;
								bool flag13 = flag12;
								if (!flag2 || (!fileAttributes.HasFlag(FileAttributes.Hidden) && !fileAttributes.HasFlag(FileAttributes.System)) || !SubDirTip.PathIsExcluded(displayName2))
								{
									if (flag4)
									{
										using (ShellItem shellItem3 = shellItem2.ResolveLink(IntPtr.Zero, ResolveOption.Silent, 300))
										{
											if (shellItem3.Available)
											{
												IShellFolder shellFolder2 = null;
												try
												{
													idltarget = shellItem3.IDL;
													text = shellItem3.Path;
													IntPtr obj;
													if (ShellMethods.TryBindToParent(shellItem3, out shellFolder2, out obj))
													{
														fileAttributes = (FileAttributes)0;
														SFGAO sfgao2 = SFGAO.STORAGE | SFGAO.STREAM | SFGAO.BROWSABLE | SFGAO.FOLDER | SFGAO.FILESYSTEM;
														if (shellFolder2.GetAttributesOf(1, obj.AsArray<IntPtr>(), ref sfgao2) == 0)
														{
															flag5 = ((sfgao2 & SFGAO.BROWSABLE) == SFGAO.BROWSABLE);
															flag6 = ((sfgao2 & SFGAO.STREAM) == SFGAO.STREAM);
															flag7 = ((sfgao2 & SFGAO.STORAGE) == SFGAO.STORAGE);
															flag8 = ((sfgao2 & SFGAO.FOLDER) == SFGAO.FOLDER);
															flag9 = ((sfgao2 & SFGAO.FILESYSTEM) == SFGAO.FILESYSTEM);
															flag11 = PathString.IsDrive(text);
															if (flag9)
															{
																try
																{
																	if (flag11 && !DriveMonitor.IsReady(text))
																	{
																		fileAttributes = FileAttributes.Directory;
																		targetModifiedDate = (modifiedDate = DateTime.Now);
																	}
																	else
																	{
																		WIN32_FIND_DATA win32_FIND_DATA2 = default(WIN32_FIND_DATA);
																		IntPtr intPtr4 = PInvoke.FindFirstFile(text, ref win32_FIND_DATA2);
																		if (W32.INVALID_HANDLE_VALUE != intPtr4)
																		{
																			try
																			{
																				fileAttributes = win32_FIND_DATA2.dwFileAttributes;
																				targetModifiedDate = DateTime.FromFileTimeUtc((long)((ulong)win32_FIND_DATA2.ftLastWriteTime_dwHighDateTime << 32 | (ulong)win32_FIND_DATA2.ftLastWriteTime_dwLowDateTime)).ToLocalTime();
																			}
																			finally
																			{
																				PInvoke.FindClose(intPtr4);
																			}
																		}
																	}
																}
																catch (Exception)
																{
																}
															}
															flag13 = (flag11 || (fileAttributes & FileAttributes.Directory) > (FileAttributes)0);
														}
													}
													goto IL_3B3;
												}
												finally
												{
													if (shellFolder2 != null)
													{
														Marshal.ReleaseComObject(shellFolder2);
													}
												}
											}
											flag10 = true;
											IL_3B3:;
										}
									}
									if (Config.Bool(Scts.SubDirTipMenuIncludeSystems) || fileAttributes == (FileAttributes)(-1) || text.Length == 3 || (fileAttributes & FileAttributes.System) == (FileAttributes)0)
									{
										if (flag9)
										{
											string text2 = PathString.GetExtension(displayName).ToLower();
											if (flag12 || flag13 || (flag8 && !flag6))
											{
												QMenuItem qmenuItem = new QMenuItem(title, MenuTarget.Folder, MenuGenre.SubDirTip);
												qmenuItem.Path = displayName;
												qmenuItem.TargetPath = text;
												qmenuItem.IDL = idl;
												qmenuItem.IDLTarget = idltarget;
												qmenuItem.ForceToolTip = PathString.IsNamespace(qmenuItem.TargetPath);
												qmenuItem.OriginalTitle = (flag3 ? displayName2 : null);
												qmenuItem.IsFileSystem = true;
												qmenuItem.IsFileSystemDirectory = true;
												qmenuItem.IsLink = flag4;
												qmenuItem.IsDeadLink = flag10;
												qmenuItem.ModifiedDate = modifiedDate;
												qmenuItem.TargetModifiedDate = targetModifiedDate;
												qmenuItem.Exists = true;
												qmenuItem.HasIcon = ((flag4 && !flag10) || !flag12 || (fileAttributes & FileAttributes.ReadOnly) != (FileAttributes)0 || (fileAttributes & FileAttributes.System) != (FileAttributes)0 || PathString.IsDrive(displayName));
												qmenuItem.SpecialColorPending = specialColorPending;
												qmenuItem.SetImageReservationKey(displayName, (flag4 && !flag12) ? text2 : null);
												qmenuItem.QueryVirtualMenu += this.qmi_QueryVirtualMenu;
												if (flag)
												{
													qmenuItem.IDLRealative = ShellMethods.GetIDLData(intPtr2);
													qmenuItem.InTrashBin = true;
												}
												if (idlChild != null && ShellMethods.CompareIDs(intPtr2, pidl, shellFolder))
												{
													qmenuItem.BackColor = SubDirTip.AncestorHiliteColor;
												}
												list.Add(qmenuItem);
											}
											else if (!flag8)
											{
												if (string.Equals(PathString.GetExtension(text).ToLower(), ".QTTabGroup", StringComparison.OrdinalIgnoreCase))
												{
													QMenuItem qmenuItem2 = new QMenuItem(title, MenuTarget.File, MenuGenre.SubDirTip_QTG);
													qmenuItem2.Path = displayName;
													qmenuItem2.TargetPath = text;
													qmenuItem2.IDL = idl;
													qmenuItem2.IDLTarget = idltarget;
													qmenuItem2.Name = displayName2;
													qmenuItem2.Extension = text2;
													qmenuItem2.OriginalTitle = (flag3 ? displayName2 : null);
													qmenuItem2.IsLink = flag4;
													qmenuItem2.IsDeadLink = flag10;
													qmenuItem2.ModifiedDate = modifiedDate;
													qmenuItem2.TargetModifiedDate = targetModifiedDate;
													qmenuItem2.Exists = true;
													qmenuItem2.SpecialColorPending = specialColorPending;
													qmenuItem2.SetImageReservationKey(displayName, text2);
													qmenuItem2.BeforeMouseHover += this.qmi_BeforeMouseHover;
													if (flag)
													{
														qmenuItem2.IDLRealative = ShellMethods.GetIDLData(intPtr2);
														qmenuItem2.InTrashBin = true;
													}
													else
													{
														qmenuItem2.QueryVirtualMenu += this.groupFileMenuItem_QueryVirtualMenu;
													}
													list2.Add(qmenuItem2);
												}
												else if (!shellItem.IsDesktop || !(displayName2 == "desktop.ini") || !fileAttributes.HasFlag(FileAttributes.Hidden | FileAttributes.System))
												{
													SubDirTip.ToolStripMenuItemEx toolStripMenuItemEx = new SubDirTip.ToolStripMenuItemEx(title);
													toolStripMenuItemEx.Path = displayName;
													toolStripMenuItemEx.ThumbnailPath = text;
													toolStripMenuItemEx.ThumbnailIndex = SubDirTip.previewSerialNum++;
													toolStripMenuItemEx.IDL = idl;
													toolStripMenuItemEx.IDLTarget = idltarget;
													toolStripMenuItemEx.Name = displayName2;
													toolStripMenuItemEx.Extension = text2;
													toolStripMenuItemEx.OriginalTitle = (flag3 ? displayName2 : null);
													toolStripMenuItemEx.IsLink = flag4;
													toolStripMenuItemEx.ModifiedDate = modifiedDate;
													toolStripMenuItemEx.TargetModifiedDate = targetModifiedDate;
													toolStripMenuItemEx.Exists = true;
													toolStripMenuItemEx.SpecialColorPending = specialColorPending;
													toolStripMenuItemEx.SetImageReservationKey(displayName, text2);
													if (flag)
													{
														toolStripMenuItemEx.IDLRealative = ShellMethods.GetIDLData(intPtr2);
														toolStripMenuItemEx.InTrashBin = true;
													}
													list2.Add(toolStripMenuItemEx);
												}
											}
											else
											{
												QMenuItem qmenuItem3 = new QMenuItem(title, flag8 ? MenuTarget.Folder : MenuTarget.File, MenuGenre.SubDirTip);
												qmenuItem3.Path = displayName;
												qmenuItem3.TargetPath = text;
												qmenuItem3.IDL = idl;
												qmenuItem3.IDLTarget = idltarget;
												qmenuItem3.ForceToolTip = true;
												qmenuItem3.IsFileSystem = true;
												qmenuItem3.IsLink = flag4;
												qmenuItem3.IsDeadLink = flag10;
												qmenuItem3.ModifiedDate = modifiedDate;
												qmenuItem3.TargetModifiedDate = targetModifiedDate;
												qmenuItem3.Name = displayName2;
												qmenuItem3.Exists = true;
												qmenuItem3.Extension = text2;
												qmenuItem3.SpecialColorPending = specialColorPending;
												qmenuItem3.SetImageReservationKey(displayName, qmenuItem3.Extension);
												if (flag)
												{
													qmenuItem3.IDLRealative = ShellMethods.GetIDLData(intPtr2);
													qmenuItem3.InTrashBin = true;
												}
												if (flag8 && idlChild != null && ShellMethods.CompareIDs(intPtr2, pidl, shellFolder))
												{
													qmenuItem3.BackColor = SubDirTip.AncestorHiliteColor;
												}
												if (!flag && flag8 && flag6 && SubDirTip.IsValidItemWithStream(text))
												{
													qmenuItem3.ForceToolTip = false;
													qmenuItem3.QueryVirtualMenu += this.qmi_QueryVirtualMenu;
												}
												else
												{
													qmenuItem3.BeforeMouseHover += this.qmi_BeforeMouseHover;
												}
												list2.Add(qmenuItem3);
											}
										}
										else
										{
											string text3 = PathString.GetExtension(displayName).ToLower();
											DateTime dateTime;
											if (flag6 && Config.Bool(Scts.SubDirTipAndMenuForCompressed) && PreviewTip.PathIsInCompressedFolder(displayName, text3, out dateTime))
											{
												SubDirTip.ToolStripMenuItemEx toolStripMenuItemEx2 = new SubDirTip.ToolStripMenuItemEx(title);
												toolStripMenuItemEx2.Path = displayName;
												toolStripMenuItemEx2.ThumbnailPath = displayName;
												toolStripMenuItemEx2.ThumbnailIndex = SubDirTip.previewSerialNum++;
												toolStripMenuItemEx2.IDL = idl;
												toolStripMenuItemEx2.IDLTarget = idltarget;
												toolStripMenuItemEx2.Name = displayName2;
												toolStripMenuItemEx2.Extension = text3;
												toolStripMenuItemEx2.OriginalTitle = (flag3 ? displayName2 : null);
												toolStripMenuItemEx2.Exists = true;
												toolStripMenuItemEx2.SetImageReservationKey(displayName, text3);
												list2.Add(toolStripMenuItemEx2);
											}
											else
											{
												bool flag14 = flag4 && text3 == ".url";
												QMenuItem qmenuItem4 = new QMenuItem(title, (!flag14 && (flag8 || flag5)) ? MenuTarget.Folder : MenuTarget.File, MenuGenre.SubDirTip);
												qmenuItem4.Path = displayName;
												qmenuItem4.TargetPath = text;
												qmenuItem4.IDL = idl;
												qmenuItem4.IDLTarget = idltarget;
												qmenuItem4.ForceToolTip = true;
												qmenuItem4.IsFileSystem = false;
												qmenuItem4.ModifiedDate = modifiedDate;
												qmenuItem4.TargetModifiedDate = targetModifiedDate;
												qmenuItem4.Exists = true;
												qmenuItem4.IsDeadLink = flag10;
												qmenuItem4.SetImageReservationKey(displayName, (flag4 && !flag10) ? text3 : null);
												qmenuItem4.InTrashBin = flag;
												if (flag8 && idlChild != null && ShellMethods.CompareIDs(intPtr2, pidl, shellFolder))
												{
													qmenuItem4.BackColor = SubDirTip.AncestorHiliteColor;
												}
												if (qmenuItem4.Target == MenuTarget.File)
												{
													qmenuItem4.Name = displayName2;
													qmenuItem4.Extension = text3;
													qmenuItem4.BeforeMouseHover += this.qmi_BeforeMouseHover;
													list2.Add(qmenuItem4);
												}
												else
												{
													if (flag7 && Config.Bool(Scts.SubDirTipAndMenuForCompressed) && PathString.IsCompressedFileOrInCompressedFolder(displayName, true))
													{
														qmenuItem4.IsStorage = true;
													}
													qmenuItem4.QueryVirtualMenu += this.qmi_QueryVirtualMenu;
													list.Add(qmenuItem4);
												}
											}
										}
									}
								}
							}
						}
						catch (UnauthorizedAccessException)
						{
						}
						finally
						{
							if (intPtr2 != IntPtr.Zero)
							{
								PInvoke.CoTaskMemFree(intPtr2);
							}
						}
					}
				}
				if (flag)
				{
					list.AddRange(list2);
					using (TrashBinItemComparer trashBinItemComparer = new TrashBinItemComparer(shellFolder as IShellFolder2))
					{
						list.Sort(trashBinItemComparer);
						return list;
					}
				}
				if (!shellItem.HasPath || !SubDirTip.NoSort(shellItem.Path))
				{
					SubDirTip.SortMenuItemList(true, list);
				}
				if (!SubDirTip.NoSort(shellItem.Path))
				{
					SubDirTip.SortMenuItemList(false, list2);
				}
				list.AddRange(list2);
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
				if (enumIDList != null)
				{
					Marshal.ReleaseComObject(enumIDList);
				}
				if (intPtr != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(intPtr);
				}
			}
			return list;
		}

		List<ToolStripItem> CreateParentMenu(ShellItem shellItem, List<ToolStripItem> lst = null)
		{
			if (lst == null)
			{
				lst = new List<ToolStripItem>();
			}
			if (!shellItem.Available)
			{
				return lst;
			}
			using (ShellItem parent = shellItem.Parent)
			{
				if (parent.HasPath)
				{
					QMenuItem qmenuItem = new QMenuItem(parent.DisplayName, MenuTarget.Folder, MenuGenre.SubDirTip);
					if (!Graphic.ImageList.Images.ContainsKey(parent.Path))
					{
						Graphic.ImageList.Images.Add(parent.Path, Graphic.GetIcon(null, parent.IDL, SHIL.SMALL));
					}
					qmenuItem.ImageKey = (qmenuItem.Path = (qmenuItem.TargetPath = parent.Path));
					qmenuItem.IDL = (qmenuItem.IDLTarget = parent.IDL);
					qmenuItem.IDLChild = shellItem.IDL;
					qmenuItem.BeforeMouseHover += this.qmi_BeforeMouseHover;
					FolderDropDownMenu folderDropDownMenu = new FolderDropDownMenu(null, false, false, false, this.hwndDialogParent, false, true, true);
					folderDropDownMenu.SuspendLayout();
					folderDropDownMenu.CheckOnEdgeClick = true;
					folderDropDownMenu.ImageList = Graphic.ImageList;
					folderDropDownMenu.Items.Add(new ToolStripMenuItem("dummy"));
					folderDropDownMenu.SpaceKeyExecute = true;
					folderDropDownMenu.IDL = parent.IDL;
					folderDropDownMenu.ThumbnailOwnerHandle = base.Handle;
					folderDropDownMenu.IncrementalSelector = this.incrementalSelector;
					folderDropDownMenu.Opening += this.ddmr_Opening;
					folderDropDownMenu.Opened += this.ddmr_Opened;
					folderDropDownMenu.ItemClicked += this.ddmr_ItemClicked;
					folderDropDownMenu.ItemRightClicked += this.ddmr_ItemRightClicked;
					folderDropDownMenu.ItemMiddleClicked += this.ddmr_ItemMiddleClicked;
					folderDropDownMenu.MouseLeave += this.ddmr_MouseLeave;
					folderDropDownMenu.MenuDragEnter += this.ddmr_MenuDragEnter;
					folderDropDownMenu.MenuDragMove += this.ddmr_MenuDragMove;
					folderDropDownMenu.MenuMouseUpBeforeDragStart += this.ddmr_MenuMouseUpBeforeDragStart;
					folderDropDownMenu.MenuMouseMove += this.ddmr_MenuMouseMove;
					folderDropDownMenu.MenuMouseDown += this.ddmr_MenuMouseDown;
					folderDropDownMenu.MenuMouseUp += this.ddmr_MenuMouseUp;
					if (parent.IsFileSystem || (parent.IsStorage && Config.Bool(Scts.SubDirTipAndMenuForCompressed) && PathString.IsCompressedFileOrInCompressedFolder(parent.Path, true)))
					{
						folderDropDownMenu.KeyUp += this.ddmr_KeyUp;
						folderDropDownMenu.PreviewKeyDown += this.ddmr_PreviewKeyDown;
						folderDropDownMenu.MenuScroll += this.ddmr_MenuScroll;
					}
					qmenuItem.DropDown = folderDropDownMenu;
					lst.Add(qmenuItem);
					folderDropDownMenu.ResumeLayout();
					if (PInvoke.ILGetSize(parent.PIDL) != 2)
					{
						this.CreateParentMenu(parent, lst);
					}
				}
			}
			return lst;
		}

		static void SortMenuItemList(bool fFolder, List<QMenuItem> lst)
		{
			switch (Config.Get(Scts.SubDirMenuSort))
			{
			case 0:
				if (fFolder)
				{
					lst.Sort(SubDirTip.titleComparer);
					return;
				}
				lst.Sort(SubDirTip.extComparer);
				return;
			case 1:
				lst.Sort(SubDirTip.titleComparer);
				return;
			case 2:
				lst.Sort(SubDirTip.modifiedDateComparer);
				return;
			case 3:
				lst.Sort(SubDirTip.modifiedDateComparerDescending);
				return;
			default:
				return;
			}
		}

		void ToggleMenu()
		{
			if (!this.fMenuIsVisible)
			{
				if (!ShellMethods.IsIDLNullOrEmpty(this.contextMenuSubDir.IDL) || this.GroupItemInfos != null)
				{
					this.contextMenuSubDir.Close(ToolStripDropDownCloseReason.ItemClicked);
					List<ToolStripItem> list;
					if (this.GroupItemInfos != null)
					{
						list = new List<ToolStripItem>(this.CreateGroupItems(this.GroupItemInfos));
					}
					else
					{
						using (ShellItem shellItem = new ShellItem(this.contextMenuSubDir.IDL, false))
						{
							if (this.fPathIsQTG)
							{
								list = new List<ToolStripItem>(this.CreateGroupItems(GroupItemInfo.FromNames(QGroupOpener.ReadGroupFiles(shellItem.Path.AsArray<string>(), true, IntPtr.Zero).ToArray())));
							}
							else
							{
								list = new List<ToolStripItem>(this.CreateMenuItems(shellItem, null));
							}
						}
					}
					if (list.Count > 0)
					{
						Rectangle windowRect = PInvoke.GetWindowRect(base.Handle);
						PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, QEnvironment.RightToLeft ? (windowRect.Left - 1) : (windowRect.Left + 1), windowRect.Top + 1, 0, 0, SWP.NOSIZE | SWP.NOACTIVATE);
						Point referencePoint = new Point(QEnvironment.RightToLeft ? (windowRect.Left - 1) : (windowRect.Left + 1), windowRect.Top + 1);
						this.SetPressed(true, this.fPathIsQTG);
						this.contextMenuSubDir.SuspendLayout();
						this.contextMenuSubDir.AddItemsRangeVirtual(list.ToArray());
						this.contextMenuSubDir.ResumeLayout();
						Rectangle workingArea = Screen.FromHandle(base.Handle).WorkingArea;
						Size size = this.contextMenuSubDir.Size;
						Point screenLocation;
						if (QEnvironment.RightToLeft)
						{
							screenLocation = new Point(windowRect.Left - 1, windowRect.Bottom + 1);
							if (screenLocation.X < workingArea.Left)
							{
								screenLocation.X = windowRect.Right + 1;
								if (this.fDropHilitedOpened)
								{
									Point mousePosition = Control.MousePosition;
									if (screenLocation.X < mousePosition.X && mousePosition.X < screenLocation.X + size.Width)
									{
										screenLocation.X = mousePosition.X + this.iconSizeDropHilited / 2;
									}
									else
									{
										screenLocation.X += this.iconSizeDropHilited;
									}
								}
							}
						}
						else
						{
							screenLocation = new Point(windowRect.Right + 1, windowRect.Bottom + 1);
							if (screenLocation.X + size.Width > workingArea.Right)
							{
								screenLocation.X -= size.Width + 16;
								if (this.fDropHilitedOpened)
								{
									Point mousePosition2 = Control.MousePosition;
									if (screenLocation.X < mousePosition2.X && mousePosition2.X < screenLocation.X + size.Width)
									{
										screenLocation.X = mousePosition2.X - size.Width - this.iconSizeDropHilited / 2;
									}
									else
									{
										screenLocation.X -= this.iconSizeDropHilited;
									}
								}
							}
						}
						this.contextMenuSubDir.ReferencePoint = referencePoint;
						this.contextMenuSubDir.SetShowingByKey(this.fShownByKey);
						this.contextMenuSubDir.Show(screenLocation);
						this.contextMenuSubDir.Items[0].Select();
						this.fMenuIsVisible = true;
						return;
					}
				}
			}
			else
			{
				this.SetPressed(false, this.fPathIsQTG);
				Rectangle windowRect2 = PInvoke.GetWindowRect(base.Handle);
				PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, QEnvironment.RightToLeft ? (windowRect2.Left + 1) : (windowRect2.Left - 1), windowRect2.Top - 1, 0, 0, SWP.NOSIZE | SWP.NOACTIVATE);
				this.fClickClose = true;
				this.contextMenuSubDir.Close(ToolStripDropDownCloseReason.ItemClicked);
			}
		}

		public bool ShowThumbnailTooltip(SubDirTip.ToolStripMenuItemEx tsmi, bool fKey, bool fUseDelay)
		{
			if (!this.fMenuIsVisible || this.qmiDragged != null)
			{
				return false;
			}
			if (!Config.Bool(Scts.SubDirTipMenuShowPreview) || !(!Config.Bool(Scts.PreviewWithShiftKeyDown) ^ Control.ModifierKeys == Keys.Shift) || Config.Bool(Scts.PreviewStop) || !PreviewTip.ExtIsSupportedAndEnabled(PathString.GetExtension(tsmi.ThumbnailPath).ToLower()) || (!Config.Bool(Scts.PreviewForFileInNetwork) && PathString.IsNetwork(tsmi.ThumbnailPath)))
			{
				if (tsmi.ToolTipText == null)
				{
					string text = tsmi.OriginalTitle;
					using (ShellItem shellItem = new ShellItem(tsmi.IDL, false))
					{
						string shellInfoTipText = ShellMethods.GetShellInfoTipText(shellItem.PIDL, false);
						if (shellInfoTipText != null)
						{
							if (string.IsNullOrEmpty(text))
							{
								text = shellInfoTipText;
							}
							else
							{
								text = text + "\r\n" + shellInfoTipText;
							}
						}
					}
					tsmi.ToolTipText = text;
				}
				this.HideThumbnailTooltip(fKey);
				return false;
			}
			if (this.iThumbnailIndex == tsmi.ThumbnailIndex)
			{
				return false;
			}
			this.iThumbnailIndex = tsmi.ThumbnailIndex;
			if (PreviewTip.IsByKey(base.Handle) && !fKey)
			{
				PreviewTip.fCurrentSourceByKey = false;
				return false;
			}
			if (fUseDelay && Config.PreviewDelayOnMenu > 0)
			{
				if (this.timerPreviewDelay == null)
				{
					this.timerPreviewDelay = new Timer(this.components);
					this.timerPreviewDelay.Tick += this.timerPreviewDelay_Tick;
				}
				this.timerPreviewDelay.Stop();
				this.timerPreviewDelay.Interval = Config.PreviewDelayOnMenu;
				if (!PreviewTip.IsFullScreen && PreviewTip.IsVisibleFor(base.Handle))
				{
					PreviewTip.Hide(base.Handle, false);
				}
				this.thumbnailPendingIndex = tsmi.ThumbnailIndex;
				this.pathThumbnailPending = tsmi.ThumbnailPath;
				this.rctThumbnailPending = tsmi.Owner.RectangleToScreen(tsmi.Bounds);
				this.previewWindowBucket = new PreviewWindowBucket(base.Handle, tsmi.Owner.Handle, this.hwndDialogParent, IntPtr.Zero);
				this.timerPreviewDelay.Tag = (fKey ? new object() : null);
				this.timerPreviewDelay.Start();
				tsmi.ToolTipText = null;
			}
			else
			{
				this.thumbnailPendingIndex = -1;
				PreviewOptions previewOptions = fKey ? (PreviewOptions.ByKey | PreviewOptions.ForMenu) : PreviewOptions.ForMenu;
				Rectangle rctExclude = tsmi.Owner.RectangleToScreen(tsmi.Bounds);
				PreviewTip.Show(tsmi.ThumbnailPath, new Point(QEnvironment.RightToLeft ? (rctExclude.Left - 8) : (rctExclude.Right + 8), rctExclude.Bottom), rctExclude.Location, rctExclude, previewOptions, new PreviewWindowBucket(base.Handle, tsmi.Owner.Handle, this.hwndDialogParent, IntPtr.Zero));
				tsmi.ToolTipText = null;
			}
			return true;
		}

		void timerPreviewDelay_Tick(object sender, EventArgs e)
		{
			this.timerPreviewDelay.Stop();
			if (this.thumbnailPendingIndex == this.iThumbnailIndex && this.iThumbnailIndex != -1)
			{
				PreviewOptions previewOptions = (this.timerPreviewDelay.Tag != null) ? (PreviewOptions.ByKey | PreviewOptions.ForMenu) : PreviewOptions.ForMenu;
				PreviewTip.Show(this.pathThumbnailPending, new Point(QEnvironment.RightToLeft ? (this.rctThumbnailPending.Left - 8) : (this.rctThumbnailPending.Right + 8), this.rctThumbnailPending.Bottom), this.rctThumbnailPending.Location, this.rctThumbnailPending, previewOptions, this.previewWindowBucket);
			}
		}

		void HideThumbnailTooltip(int i)
		{
			if (PreviewTip.Hide(base.Handle, false))
			{
				this.iThumbnailIndex = -1;
			}
		}

		public void HideThumbnailTooltip(bool fKey)
		{
			if (fKey && PreviewTip.IsByKey(base.Handle))
			{
				PreviewTip.fCurrentSourceByKey = false;
			}
			this.HideThumbnailTooltip(3);
		}

		void DoDragDropCheckedItems(FolderDropDownMenu ddmrt)
		{
			List<byte[]> list = new List<byte[]>();
			List<QMenuItem> list2 = new List<QMenuItem>();
			if (SubDirTip.GetCheckedItems(this.rootDropDown, list, list2, true))
			{
				if (list.Count > 0 && SubDirTip.IDLsShareParent(list))
				{
					ddmrt.StartWatchingShellChange(list2);
					ShellMethods.DoDragDrop(list);
					this.qmiDragged = null;
					return;
				}
				SystemSounds.Beep.Play2();
				ddmrt.SetSuppressMouseUp();
			}
		}

		void CheckedItemsClick(bool fLeftClick)
		{
			List<byte[]> lstCheckedIDLs = new List<byte[]>();
			List<QMenuItem> list = new List<QMenuItem>();
			if (SubDirTip.GetCheckedItems(this.rootDropDown, lstCheckedIDLs, list, false))
			{
				this.lstTmepIDLs.Clear();
				this.lstTempGrps.Clear();
				foreach (QMenuItem qmenuItem in list)
				{
					if (qmenuItem.Target == MenuTarget.File)
					{
						this.MenuItemClicked(this, new ItemClickedEventArgs(qmenuItem, false, fLeftClick ? MouseButtons.Left : MouseButtons.Middle, TargetView.Default));
					}
					else if (qmenuItem.Genre == MenuGenre.SubDirTip_QTGRootItem)
					{
						if (!string.IsNullOrEmpty(qmenuItem.Name))
						{
							this.lstTempGrps.Add(qmenuItem.Name);
						}
					}
					else if (!ShellMethods.IsIDLNullOrEmpty(qmenuItem.IDL))
					{
						this.lstTmepIDLs.Add(qmenuItem.IDL);
					}
				}
				if (this.lstTmepIDLs.Count > 0 || this.lstTempGrps.Count > 0)
				{
					this.MenuItemClicked(this, new ItemClickedEventArgs(null, true, fLeftClick ? MouseButtons.Left : MouseButtons.Middle, this.CurrentTargetView));
					this.lstTmepIDLs.Clear();
					this.lstTempGrps.Clear();
				}
			}
		}

		void OnCheckedItemsRightClick(FolderDropDownMenu dropDown, ItemRightClickedEventArgs e)
		{
			List<byte[]> list = new List<byte[]>();
			List<QMenuItem> list2 = new List<QMenuItem>();
			if (SubDirTip.GetCheckedItems(this.rootDropDown, list, list2, false))
			{
				if (list.Count > 1)
				{
					if (SubDirTip.IDLsShareParent(list))
					{
						this.lstTmepIDLs = new List<byte[]>(list);
						this.lstTempItems = new List<QMenuItem>(list2);
						e.MultipleItemClicked = true;
						this.OnMenuItemRightClicked(dropDown, e);
						this.lstTmepIDLs.Clear();
						return;
					}
					SystemSounds.Beep.Play2();
					return;
				}
				else if (list.Count == 1)
				{
					this.OnMenuItemRightClicked(dropDown, e);
				}
			}
		}

		void OnMenuItemRightClicked(FolderDropDownMenu dropDown, ItemRightClickedEventArgs e)
		{
			if (this.MenuItemRightClicked != null)
			{
				this.MenuItemRightClicked(this, e);
			}
		}

		static bool GetCheckedItems(ToolStripDropDown dropDown, List<byte[]> lstCheckedIDLs, List<QMenuItem> lstCheckedItems, bool fDragDrop)
		{
			bool result = false;
			if (dropDown != null)
			{
				DropDownMenuEx dropDownMenuEx = dropDown as DropDownMenuEx;
				IEnumerable<ToolStripItem> enumerable;
				if (dropDownMenuEx != null)
				{
					enumerable = dropDownMenuEx.ItemsVirtual;
				}
				else
				{
					enumerable = dropDown.Items.OfType<ToolStripItem>();
				}
				foreach (ToolStripItem toolStripItem in enumerable)
				{
					QMenuItem qmenuItem = toolStripItem as QMenuItem;
					if (qmenuItem != null)
					{
						if (qmenuItem.Checked)
						{
							result = true;
							lstCheckedItems.Add(qmenuItem);
							if (!ShellMethods.IsIDLNullOrEmpty(qmenuItem.IDL))
							{
								lstCheckedIDLs.Add(qmenuItem.IDL);
							}
							if (fDragDrop)
							{
								continue;
							}
						}
						if (qmenuItem.HasDropDownItems && SubDirTip.GetCheckedItems(qmenuItem.DropDown, lstCheckedIDLs, lstCheckedItems, fDragDrop))
						{
							result = true;
						}
					}
				}
			}
			return result;
		}

		public static bool IDLsShareParent(List<byte[]> lstIDLs)
		{
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				foreach (byte[] idl in lstIDLs)
				{
					using (ShellItem shellItem = new ShellItem(idl, true))
					{
						if (!shellItem.Available)
						{
							return false;
						}
						if (intPtr == IntPtr.Zero)
						{
							intPtr = ShellMethods.GetParentIDL(shellItem.PIDL);
						}
						else if (!PInvoke.ILIsParent(intPtr, shellItem.PIDL, true))
						{
							return false;
						}
					}
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(intPtr);
				}
			}
			return true;
		}

		static bool NoSort(string path)
		{
			return string.Equals(path, "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}", StringComparison.OrdinalIgnoreCase);
		}

		static bool IsValidItemWithStream(string pathTarget)
		{
			return string.Equals(PathString.GetExtension(pathTarget), ".library-ms", StringComparison.OrdinalIgnoreCase) || (Config.Bool(Scts.SubDirTipAndMenuForCompressed) && PathString.IsCompressedFileOrInCompressedFolder(pathTarget, false));
		}

		static bool PathIsExcluded(string path)
		{
			if (SubDirTip.exclusionPathTable == null)
			{
				SubDirTip.exclusionPathTable = new string[]
				{
					"$Recycle.Bin",
					"System Volume Information",
					"pagefile.sys",
					"Config.Msi"
				};
			}
			return SubDirTip.exclusionPathTable.Contains(path, StringComparer.OrdinalIgnoreCase);
		}

		public void SetPressed(bool fPressed, bool fQTG)
		{
			this.Pressed = fPressed;
			this.fQTG = fQTG;
			base.Invalidate();
			base.Update();
		}

		void UpdateImages(int dpi)
		{
			Bitmap[] array = new Bitmap[]
			{
				this.bmpNormal,
				this.bmpPressed,
				this.bmpQTGNormal,
				this.bmpQTGPressed
			};
			if (dpi >= 168)
			{
				this.bmpNormal = Resources_Image.subFolderTipCold30;
				this.bmpPressed = Resources_Image.subFolderTipPress30;
				this.bmpQTGNormal = Resources_Image.subFolderTipQTGCold30;
				this.bmpQTGPressed = Resources_Image.subFolderTipQTGPress30;
				this.rctBmpSource = new Rectangle(0, 0, 30, 30);
			}
			else if (dpi >= 132)
			{
				this.bmpNormal = Resources_Image.subFolderTipCold22;
				this.bmpPressed = Resources_Image.subFolderTipPress22;
				this.bmpQTGNormal = Resources_Image.subFolderTipQTGCold22;
				this.bmpQTGPressed = Resources_Image.subFolderTipQTGPress22;
				this.rctBmpSource = new Rectangle(0, 0, 22, 22);
			}
			else if (dpi >= 108)
			{
				this.bmpNormal = Resources_Image.subFolderTipCold19;
				this.bmpPressed = Resources_Image.subFolderTipPress19;
				this.bmpQTGNormal = Resources_Image.subFolderTipQTGCold19;
				this.bmpQTGPressed = Resources_Image.subFolderTipQTGPress19;
				this.rctBmpSource = new Rectangle(0, 0, 19, 19);
			}
			else
			{
				this.bmpNormal = Resources_Image.subDirTipCold;
				this.bmpPressed = Resources_Image.subDirTipPress;
				this.bmpQTGNormal = Resources_Image.subDirTipQTGCold;
				this.bmpQTGPressed = Resources_Image.subDirTipQTGPress;
				this.rctBmpSource = new Rectangle(0, 0, 15, 15);
			}
			foreach (Bitmap bitmap in array)
			{
				if (bitmap != null)
				{
					bitmap.Dispose();
				}
			}
		}

		static readonly int[] sizeTable = new int[]
		{
			15,
			19,
			22,
			30
		};

		public const int MAX_SHOW_DELAY = 150;

		public const int MAX_SHOW_DELAY_EXPLICIT = 3000;

		public const int MAX_MENU_DELAY = 300;

		bool fMenuIsVisible;

		bool fShownByKey;

		bool fClickClose;

		bool fDropHilitedOpened;

		bool fPathIsQTG;

		Point pntCommanded;

		int iconSizeDropHilited;

		IntPtr hwndFocusOnMenu;

		int iThumbnailIndex = -1;

		static int previewSerialNum;

		List<Rectangle> lstRcts = new List<Rectangle>();

		QMenuItem qmiDragged;

		List<byte[]> lstTmepIDLs = new List<byte[]>();

		List<QMenuItem> lstTempItems = new List<QMenuItem>();

		List<string> lstTempGrps = new List<string>();

		static ExtComparer extComparer = new ExtComparer();

		static TitleComparer titleComparer = new TitleComparer();

		static ModifiedDateComparer modifiedDateComparer = new ModifiedDateComparer(false);

		static ModifiedDateComparer modifiedDateComparerDescending = new ModifiedDateComparer(true);

		const string NAME_DUMMY = "dummy";

		Timer timerToolTipByKey;

		int iToolTipIndex = -1;

		Timer timerDropHilited;

		const int POLLINGINTERVAL_DROPHILITED = 100;

		static readonly Color color_HilitedAncesctor = Graphic.MakeModColor(SystemColors.Highlight);

		FolderDropDownMenu rootDropDown;

		IncrementalSelector incrementalSelector;

		Point pntDragStart;

		PreviewWindowBucket previewWindowBucket;

		Timer timerPreviewDelay;

		int thumbnailPendingIndex = -1;

		string pathThumbnailPending;

		Rectangle rctThumbnailPending;

		static string[] exclusionPathTable;

		bool fQTG;

		bool Pressed;

		Rectangle rctBmpSource = new Rectangle(0, 0, 15, 15);

		Bitmap bmpNormal;

		Bitmap bmpPressed;

		Bitmap bmpQTGNormal;

		Bitmap bmpQTGPressed;

		internal sealed class ToolStripMenuItemEx : QMenuItem
		{
			public ToolStripMenuItemEx(string title) : base(title, MenuTarget.File, MenuGenre.SubDirTip)
			{
			}

			public string ThumbnailPath
			{
				get
				{
					return this.thumbnailPath;
				}
				set
				{
					this.thumbnailPath = value;
				}
			}

			public int ThumbnailIndex
			{
				get
				{
					return this.thumbnailIndex;
				}
				set
				{
					this.thumbnailIndex = value;
				}
			}

			string thumbnailPath;

			int thumbnailIndex;
		}
	}
}
