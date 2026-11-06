using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;
using Shell32;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("07E520A6-15F9-4D0F-A577-74945ABDC1DE")]
	public class QSecondViewBar : TabBarBase
	{
		public QSecondViewBar()
		{
			try
			{
				Initializer.DoIt();
				this.InitializeComponent();
				this.tabManager = new QSecondViewBar.TabManagerSecond(this);
				this.eventProxy = new ExtraViewEventProxy();
				this.eventProxy.NavigationComplete += this.EventProxy_NavigationComplete;
				this.eventProxy.ContentEnumerationComplete += this.EventProxy_ContentEnumerationComplete;
				this.eventProxy.NavigationFailed += this.EventProxy_NavigationFailed;
				this.eventProxy.Renamed += this.EventProxy_Renamed;
				this.eventProxy.CustomViewEvent += this.EventProxy_CustomViewEvent;
				this.eventProxy.TipControlEvent += this.EventProxy_TipControlEvent;
				this.eventProxy.DynamicVerbInvoked += this.EventProxy_DynamicVerbInvoked;
				this.eventProxy.Scrolled += this.EventProxy_Scrolled;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		void InitializeComponent()
		{
			if (QEnvironment.RightToLeft)
			{
				this.RightToLeft = RightToLeft.Yes;
			}
			this.viewContainer = new Panel();
			this.controlContainer = new Panel();
			this.addressBarContainer = new SplitContainer();
			this.splitContainer = new SplitContainer();
			this.components = new Container();
			this.tabControl = new QTabControl(this, true);
			this.breadCrumbs = new BreadcrumbsAddressBar(QEnvironment.IsWindows7);
			this.filterBox = new FilterBox(this.components);
			this.buttonNavHistoryMenu = new ToolStripDropDownButtonSB();
			base.InitializeContextMenus();
			this.viewContainer.SuspendLayout();
			this.controlContainer.SuspendLayout();
			((ISupportInitialize)this.addressBarContainer).BeginInit();
			this.addressBarContainer.Panel1.SuspendLayout();
			this.addressBarContainer.Panel2.SuspendLayout();
			this.addressBarContainer.SuspendLayout();
			((ISupportInitialize)this.splitContainer).BeginInit();
			this.splitContainer.Panel1.SuspendLayout();
			this.splitContainer.Panel2.SuspendLayout();
			this.splitContainer.SuspendLayout();
			this.tabControl.SuspendTabLayout(false);
			this.breadCrumbs.SuspendLayout();
			base.SuspendLayout();
			this.viewContainer.BackColor = Color.Transparent;
			this.viewContainer.Dock = DockStyle.Fill;
			this.viewContainer.Location = new Point(0, 0);
			this.viewContainer.Size = new Size(256, 256);
			this.viewContainer.Padding = Graphic.Translate(new Padding(0, 0, 6, 2));
			this.viewContainer.Margin = Padding.Empty;
			this.viewContainer.TabIndex = 0;
			this.viewContainer.Text = "ViewContainer";
			this.viewContainer.MouseDoubleClick += this.viewContainer_MouseDoubleClick;
			this.viewContainer.MouseClick += this.viewContainer_MouseClick;
			this.controlContainer.BackColor = Color.Transparent;
			this.controlContainer.Controls.Add(this.tabControl);
			this.controlContainer.Dock = this.ControlContainerDock;
			this.controlContainer.Location = new Point(0, 256);
			this.controlContainer.Size = new Size(256, this.CalcBandHeight(1));
			this.controlContainer.Margin = Padding.Empty;
			this.controlContainer.Padding = this.ControlContainerPadding;
			this.controlContainer.TabIndex = 1;
			this.controlContainer.Text = "ControlContainer";
			this.controlContainer.Visible = !this.GetObjectForExtraViewBar<bool>(Config.Bool(Scts.ExtraViewNoTab2nd), Config.Bool(Scts.ExtraViewNoTab3rd));
			this.addressBarContainer.ForeColor = Color.Transparent;
			this.addressBarContainer.Dock = this.AddressBarContainerDock;
			this.addressBarContainer.Location = new Point(0, 256);
			this.addressBarContainer.Size = this.AddressBarSize;
			this.addressBarContainer.Margin = Padding.Empty;
			this.addressBarContainer.TabIndex = 2;
			this.addressBarContainer.Text = "AddressBarContainer";
			this.addressBarContainer.Visible = (this.addressBarContainer.Dock > DockStyle.None);
			this.addressBarContainer.SplitterMoved += this.addressBarContainer_SplitterMoved;
			this.addressBarContainer.Panel1.Controls.Add(this.breadCrumbs);
			this.addressBarContainer.Panel2.Controls.Add(this.filterBox);
			this.addressBarContainer.SplitterDistance = this.FilterBoxSpliterDistance;
			this.splitContainer.BackColor = (this.IsVertical ? base.VerticalExplorerBarBackgroundColor : Color.Transparent);
			this.splitContainer.Dock = DockStyle.Fill;
			this.splitContainer.FixedPanel = FixedPanel.Panel1;
			this.splitContainer.Location = new Point(0, 0);
			this.splitContainer.Margin = Padding.Empty;
			this.splitContainer.Panel1.Padding = new Padding(0, Graphic.SelectValueByScaling<int>(ExplorerManager.WindowScaling, 16, 11, 6), 0, 0);
			this.splitContainer.Panel1Collapsed = this.CommandContainerCollapsed;
			this.splitContainer.Panel2.Controls.Add(this.viewContainer);
			this.splitContainer.Panel2.Controls.Add(this.addressBarContainer);
			this.splitContainer.Panel2.Controls.Add(this.controlContainer);
			this.splitContainer.Panel2.Padding = (this.IsVertical ? Graphic.Translate(new Padding(2, 0, 0, 0)) : Padding.Empty);
			this.splitContainer.Size = new Size(256, 256);
			this.splitContainer.Margin = Padding.Empty;
			this.splitContainer.SplitterDistance = 48;
			this.splitContainer.SplitterWidth = Graphic.ScaleBy(ExplorerManager.WindowScaling, 6);
			this.splitContainer.TabIndex = 0;
			this.splitContainer.SplitterMoving += this.splitContainer_SplitterMoving;
			this.splitContainer.SplitterMoved += this.splitContainer_SplitterMoved;
			this.buttonNavHistoryMenu.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.buttonNavHistoryMenu.AutoSize = false;
			this.buttonNavHistoryMenu.DisplayStyle = ToolStripItemDisplayStyle.None;
			this.buttonNavHistoryMenu.Enabled = false;
			this.buttonNavHistoryMenu.Size = new Size(13, 21);
			this.buttonNavHistoryMenu.ToolTipText = StringResources.ButtonBar.Tooltip[2];
			this.buttonNavHistoryMenu.DropDown = new DropDownMenuBase(this.components, true, true, true);
			this.buttonNavHistoryMenu.DropDown.ItemClicked += base.travelLogDropDown_ItemClicked;
			this.buttonNavHistoryMenu.DropDownOpening += base.travelLogDropDownItem_DropDownOpening;
			this.buttonNavHistoryMenu.DropDown.ImageList = Graphic.ImageList;
			this.tabControl.RefreshOptions(true);
			this.tabControl.BackColor = Color.Transparent;
			this.tabControl.ContextMenuStrip = this.contextMenuTab;
			this.tabControl.Dock = DockStyle.Fill;
			this.tabControl.Location = new Point(0, 0);
			this.tabControl.TabIndex = 0;
			this.tabControl.Text = "QTTabBar TabControl";
			this.tabControl.GotFocus += this.controls_GotFocus;
			this.tabControl.Deselecting += this.tabControl_Deselecting;
			this.tabControl.Selecting += this.tabControl_Selecting;
			this.tabControl.SelectedIndexChanged += this.tabControl_SelectedIndexChanged;
			this.tabControl.TabLayoutChanged += this.tabControl_TabLayoutChanged;
			this.tabControl.MouseUp += this.tabControl_MouseUp;
			this.tabControl.MouseDoubleClick += this.tabControl_MouseDoubleClick;
			this.tabControl.MouseEnter += base.tabControl_MouseEnter;
			this.tabControl.MouseLeave += base.tabControl_MouseLeave;
			this.tabControl.PointedTabChanged += base.tabControl_PointedTabChanged;
			this.tabControl.RowCountChanged += this.tabControl_RowCountChanged;
			this.tabControl.TabCountChanged += this.tabControl_TabCountChanged;
			this.tabControl.MultipleTabCountChanged += this.tabControl_MultipleTabCountChanged;
			this.tabControl.TabAdded += this.tabControl_TabAdded;
			this.tabControl.CloseButtonClicked += this.tabControl_CloseButtonClicked;
			this.tabControl.TabIconMouseDown += this.tabControl_TabIconMouseDown;
			this.tabControl.ItemDrag += this.tabControl_ItemDrag;
			this.tabControl.QueryContinueDrag += this.tabControl_QueryContinueDrag;
			this.tabControl.GiveFeedback += this.tabControl_GiveFeedback;
			this.tabControl.PlusButtonClicked += base.tabControl_PlusButtonClicked;
			this.tabControl.PlusButtonTooltipRequired += base.tabControl_PlusButtonTooltipRequired;
			this.breadCrumbs.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.breadCrumbs.ImageList = Graphic.ImageList;
			this.breadCrumbs.Size = new Size(this.addressBarContainer.SplitterDistance - 2, Graphic.ScaleBy(ExplorerManager.WindowScaling, QEnvironment.IsWindows7 ? 24 : 22));
			this.breadCrumbs.Location = new Point(1, (this.addressBarContainer.Height - this.breadCrumbs.Height) / 2 + 1);
			this.breadCrumbs.TabIndex = 0;
			this.breadCrumbs.Navigating += this.breadCrumbs_Navigating;
			this.breadCrumbs.NodeClick += this.breadCrumbs_NodeClick;
			this.breadCrumbs.MenuOpening += this.breadCrumbs_MenuOpening;
			this.breadCrumbs.MenuClosing += this.breadCrumbs_MenuClosing;
			this.breadCrumbs.IconDragStart += this.breadCrumbs_IconDragStart;
			this.filterBox.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.filterBox.AutoSize = false;
			using (Font iconTitleFont = SystemFonts.IconTitleFont)
			{
				this.filterBox.Font = new Font(iconTitleFont.FontFamily, Graphic.GetFontPixelSize(9f, ExplorerManager.WindowScaling), FontStyle.Regular, GraphicsUnit.Pixel);
			}
			if (QEnvironment.InNightMode)
			{
				this.filterBox.BorderStyle = BorderStyle.FixedSingle;
			}
			this.filterBox.ForeColor = (QEnvironment.InNightMode ? ShellColors.Text : SystemColors.WindowText);
			this.filterBox.BackColor = (QEnvironment.InNightMode ? ShellColors.Default : SystemColors.Window);
			this.filterBox.Size = new Size(this.addressBarContainer.Width - this.addressBarContainer.SplitterDistance - this.addressBarContainer.SplitterWidth - Graphic.ScaleBy(ExplorerManager.WindowScaling, 6) - (QEnvironment.RightToLeft ? (this.filterBox.Location.X + 4) : 0), Graphic.ScaleBy(ExplorerManager.WindowScaling, QEnvironment.IsWindows7 ? 24 : 22));
			this.filterBox.Location = new Point(QEnvironment.RightToLeft ? (this.addressBarContainer.SplitterWidth + this.splitContainer.Panel2.Padding.Right + 1 + ((this.TargetView == TargetView.Second) ? 2 : 0)) : 0, (this.addressBarContainer.Height - this.filterBox.Height) / 2 + 1);
			this.filterBox.TabIndex = 1;
			this.filterBox.SearchStart += this.filterBox_SearchStart;
			this.filterBox.Escaped += this.filterBox_Escaped;
			this.filterBox.AutoCompleteSourceUpdated += this.filterBox_AutoCompleteSourceUpdated;
			base.Controls.Add(this.splitContainer);
			base.MinSize = new Size(16, 64);
			base.MaxSize = new Size(base.MaxSize.Width, -1);
			base.Margin = (base.Padding = Padding.Empty);
			this.Font = Graphic.CreateDefaultFont();
			this.Text = this.WindowTitle;
			base.MouseDoubleClick += this.QSecondViewBar_MouseDoubleClick;
			this.addressBarContainer.Panel1.ResumeLayout(false);
			this.addressBarContainer.Panel2.ResumeLayout(false);
			this.addressBarContainer.Panel2.PerformLayout();
			((ISupportInitialize)this.addressBarContainer).EndInit();
			this.addressBarContainer.ResumeLayout(false);
			this.controlContainer.ResumeLayout(false);
			this.viewContainer.ResumeLayout(false);
			this.splitContainer.Panel1.ResumeLayout(false);
			this.splitContainer.Panel1.PerformLayout();
			this.splitContainer.Panel2.ResumeLayout(false);
			this.splitContainer.Panel2.PerformLayout();
			((ISupportInitialize)this.splitContainer).EndInit();
			this.splitContainer.ResumeLayout(false);
			this.breadCrumbs.ResumeLayout();
			this.tabControl.ResumeTabLayout();
			base.ResumeLayout(false);
		}

		void InstallHooks()
		{
			try
			{
				if (!this.fHookInstalled)
				{
					this.fHookInstalled = true;
					this.baseBarWindowSubclass = new WindowSubclass(PInvoke.GetWindowLongPtr(this.hwndRebar, GWL.HWNDPARENT), new WindowSubclass.SubclassingProcedure(this.baseBarSubclassProc));
					this.rebarWindowSubclass = new WindowSubclass(this.hwndRebar, new WindowSubclass.SubclassingProcedure(this.rebarSubclassProc));
					WindowUtil.HideBasebarCloseButton(this.hwndRebar);
					base.InitializeDropTarget();
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		void UninstallHooks()
		{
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
		}

		void ActivateEvents(bool fActive)
		{
			if (fActive)
			{
				if (!this.fEventsActivated)
				{
					this.explorerManager.MouseHookProc += this.explorerManager_MouseHookProc;
					this.explorerManager.KeyDown += this.explorerManager_KeyDown;
					this.explorerManager.KeyUp += this.explorerManager_KeyUp;
					this.explorerManager.ExplorerManagerEvent += this.explorerManager_ExplorerManagerEvent;
					this.explorerManager.SubFolderMenuEvents += this.explorerManager_SubFolderMenuEvents;
					this.fEventsActivated = true;
					return;
				}
			}
			else if (this.fEventsActivated)
			{
				this.explorerManager.MouseHookProc -= this.explorerManager_MouseHookProc;
				this.explorerManager.KeyDown -= this.explorerManager_KeyDown;
				this.explorerManager.KeyUp -= this.explorerManager_KeyUp;
				this.explorerManager.ExplorerManagerEvent -= this.explorerManager_ExplorerManagerEvent;
				this.explorerManager.SubFolderMenuEvents -= this.explorerManager_SubFolderMenuEvents;
				this.fEventsActivated = false;
			}
		}

		void ProcessStartups()
		{
			TargetView targetView = ExplorerOpener.ReadTargetView();
			if (targetView != this.TargetView && (targetView != TargetView.None || this.TargetView != (TargetView)Config.Get(Scts.CapturingView)))
			{
				return;
			}
			ExplorerOpenerData explorerOpenerData = ExplorerOpener.Read();
			if (explorerOpenerData != null)
			{
				if (explorerOpenerData.IDLs != null)
				{
					for (int i = 0; i < explorerOpenerData.IDLs.Count; i++)
					{
						if (QSecondViewBar.IsUnnavigatablePath(explorerOpenerData.IDLs[i]))
						{
							if (this.explorerManager.PendingFoldersDefaultProcessed)
							{
								this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, explorerOpenerData.IDLs[i], BarCommandOptions.NoActivate, 0, CommandReturnType.None));
							}
							else if (this.explorerManager.PendingFoldersDefault != null)
							{
								this.explorerManager.PendingFoldersDefault.Add(explorerOpenerData.IDLs[i]);
							}
							else
							{
								this.explorerManager.PendingFoldersDefault = new List<ItemIDList>
								{
									explorerOpenerData.IDLs[i]
								};
							}
						}
						else
						{
							using (ShellItem shellItem = new ShellItem(explorerOpenerData.IDLs[i], false))
							{
								this.tabManager.OpenNewTab(shellItem, i != explorerOpenerData.ActiveIndex, false, -1, null);
							}
						}
					}
				}
				if (explorerOpenerData.Groups != null)
				{
					bool flag = Config.Bool(Scts.NoSameTab);
					for (int j = 0; j < explorerOpenerData.Groups.Count; j++)
					{
						for (int k = 0; k < explorerOpenerData.Groups[j].Items.Count; k++)
						{
							using (ShellItem shellItem2 = new ShellItem(explorerOpenerData.Groups[j].Items[k], false))
							{
								if (shellItem2.Available)
								{
									QTabItem qtabItem;
									if (!flag || !this.tabManager.TabExists(shellItem2.IDL, null, out qtabItem))
									{
										QTabItem qtabItem2 = this.tabManager.Open(shellItem2, -1);
										qtabItem2.Group = explorerOpenerData.Groups[j];
										if (explorerOpenerData.Groups[j].ItemIsLocked(k))
										{
											qtabItem2.Locked = true;
										}
										if (explorerOpenerData.IDLs == null && explorerOpenerData.ActiveGroupIndex == j && explorerOpenerData.ActiveIndex == k)
										{
											qtabItem2.Activate();
										}
									}
									else
									{
										if (qtabItem != null)
										{
											if (explorerOpenerData.Groups[j].ItemIsLocked(k))
											{
												qtabItem.Locked = true;
											}
											qtabItem.Group = explorerOpenerData.Groups[j];
										}
										if (explorerOpenerData.IDLs == null && explorerOpenerData.ActiveGroupIndex == j && explorerOpenerData.ActiveIndex == k)
										{
											qtabItem.Activate();
										}
									}
								}
							}
						}
					}
				}
			}
		}

		void ProcessStartups1()
		{
			try
			{
				if (this.explorerManager.PendingTabExtraView != null)
				{
					this.ReparentTab(this.explorerManager.PendingTabExtraView);
					this.explorerManager.PendingTabExtraView = null;
					this.NowRestoringWindow = false;
				}
				else
				{
					QTabItem objectForExtraViewBar = this.GetObjectForExtraViewBar<QTabItem>(this.explorerManager.PendingModifyTabExtraView2nd, this.explorerManager.PendingModifyTabExtraView3rd);
					if (objectForExtraViewBar != null)
					{
						this.ModifyActiveTab(objectForExtraViewBar, false);
					}
					else
					{
						if (this.NowRestoringWindow || this.GetObjectForExtraViewBar<bool>(Config.Bool(Scts.ExtraViewAlwaysAddStartups2nd), Config.Bool(Scts.ExtraViewAlwaysAddStartups3rd)))
						{
							this.tabManager.RestoreTabsOnStartUp();
							this.NowRestoringWindow = false;
						}
						if (this.tabControl.TabCount == 0 && !Config.Bool(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewNoDefaultLocation2nd, Scts.ExtraViewNoDefaultLocation3rd)))
						{
							using (ShellItem shellItem = this.CreateDefaultLocation())
							{
								if (shellItem.Available)
								{
									this.tabManager.Add(new QTabItemWithView(this, shellItem));
									this.tabControl.SelectedIndex = 0;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		ShellItem CreateDefaultLocation()
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						byte[] idl = registryKey.GetValue(this.GetObjectForExtraViewBar<string>("DefaultTabLocationExtra2nd", "DefaultTabLocationExtra3rd")) as byte[];
						if (!ShellMethods.IsIDLNullOrEmpty(idl))
						{
							return new ShellItem(idl, true);
						}
					}
				}
			}
			catch
			{
			}
			return new ShellItem(COMGUIDS.FOLDERID_Desktop);
		}

		void UpdateNavigationControl(bool fSyncTravelState)
		{
			int num = Config.Get(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewNavButtons2nd, Scts.ExtraViewNavButtons3rd));
			if (num != 3)
			{
				if (this.toolStrip == null)
				{
					base.InitializeNavButtons(false, num, true);
				}
				this.toolStrip.Dock = ((num == 0) ? DockStyle.Right : DockStyle.Left);
				this.toolStrip.ShowItemToolTipsEx = Config.Bool(Scts.ShowTooltip);
				this.controlContainer.Controls.Add(this.toolStrip);
				this.controlContainer.Padding = ((num == 0 ^ QEnvironment.RightToLeft) ? QSecondViewBar.RemovePaddingHorizontal(this.ControlContainerPadding) : this.ControlContainerPadding);
				if (fSyncTravelState)
				{
					this.SyncTravelState();
					return;
				}
			}
			else
			{
				if (this.toolStrip != null)
				{
					this.controlContainer.Controls.Remove(this.toolStrip);
				}
				this.controlContainer.Padding = this.ControlContainerPadding;
			}
		}

		Padding ControlContainerPadding
		{
			get
			{
				int left = QEnvironment.LaterThan7 ? 1 : 0;
				if (this.IsVertical && Config.Get(Scts.ExtraViewTabBarPos3rd) == 1)
				{
					if (!QEnvironment.RightToLeft)
					{
						return new Padding(left, 2, 5, 0);
					}
					return new Padding(5, 2, 0, 0);
				}
				else
				{
					if (!QEnvironment.RightToLeft)
					{
						return new Padding(left, 1, 5, 0);
					}
					return new Padding(5, 1, 0, 0);
				}
			}
		}

		static Padding RemovePaddingHorizontal(Padding padding)
		{
			return new Padding(QEnvironment.RightToLeft ? 0 : (QEnvironment.LaterThan7 ? 1 : 0), padding.Top, 0, padding.Bottom);
		}

		protected virtual string WindowTitle
		{
			get
			{
				return "Second View";
			}
		}

		protected virtual DockStyle ControlContainerDock
		{
			get
			{
				if (Config.Get(Scts.ExtraViewTabBarPos2nd) != 0)
				{
					return DockStyle.Top;
				}
				return DockStyle.Bottom;
			}
		}

		public void RefreshControlContainerDock()
		{
			this.controlContainer.Dock = this.ControlContainerDock;
		}

		DockStyle AddressBarContainerDock
		{
			get
			{
				int num = Config.Get(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewAddressBar2nd, Scts.ExtraViewAddressBar3rd));
				if (num == 0)
				{
					return DockStyle.Top;
				}
				if (num != 1)
				{
					return DockStyle.None;
				}
				return DockStyle.Bottom;
			}
		}

		protected virtual bool CommandContainerCollapsed
		{
			get
			{
				return true;
			}
		}

		protected virtual bool IsTabBarBottom
		{
			get
			{
				return true;
			}
		}

		bool IsTabBarVisible
		{
			get
			{
				return this.controlContainer.Visible;
			}
		}

		bool IsCommandBarVisible
		{
			get
			{
				return this.IsVertical && !this.CommandContainerCollapsed && this.CommandControl != null;
			}
		}

		unsafe bool baseBarSubclassProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 <= 123)
			{
				if (msg2 == 20)
				{
					Rectangle rectangle = new Rectangle(Point.Empty, PInvoke.GetWindowRect(msg.HWnd).Size);
					if (this.IsVertical)
					{
						if (QEnvironment.RightToLeft)
						{
							Graphic.FillRectangleRTL(msg.WParam, base.VerticalExplorerBarBackgroundColor, rectangle);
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
								using (SolidBrush solidBrush = new SolidBrush(base.VerticalExplorerBarBackgroundColor))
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
					}
					else
					{
						if (QEnvironment.RightToLeft)
						{
							Graphic.FillRectangleRTL(msg.WParam, base.HorizontalExplorerBarBackgroundColor, rectangle);
						}
						else
						{
							using (Graphics graphics2 = Graphics.FromHdc(msg.WParam))
							{
								using (SolidBrush solidBrush2 = new SolidBrush(base.HorizontalExplorerBarBackgroundColor))
								{
									graphics2.FillRectangle(solidBrush2, 0, 0, rectangle.Width, rectangle.Height);
								}
							}
						}
						msg.Result = (IntPtr)1;
					}
					return true;
				}
				if (msg2 != 70)
				{
					if (msg2 != 123)
					{
						return false;
					}
					return true;
				}
			}
			else
			{
				if (msg2 == 163)
				{
					this.OnBaseBarBorderDoubleClick((int)((long)msg.WParam));
					return false;
				}
				if (msg2 == 561)
				{
					this.UserResizing = true;
					return false;
				}
				if (msg2 != 562)
				{
					return false;
				}
				try
				{
					if (this.IsVertical)
					{
						this.BaseBarPreferredSize = PInvoke.GetWindowRect(base.Handle).Width;
						this.baseBarWindowSubclass.DefaultWindowProcedure(ref msg);
						base.RefreshRebar();
						if (this.explorerManager.Toolbars.IsTopTabBarVisible)
						{
							this.explorerManager.Toolbars.TabBar.StayAboveDefaultView();
						}
						return true;
					}
					this.BaseBarPreferredSize = PInvoke.GetWindowRect(base.Handle).Height;
					return false;
				}
				finally
				{
					this.UserResizing = false;
				}
			}
			WINDOWPOS* ptr = (WINDOWPOS*)((void*)msg.LParam);
			if (!this.UserResizing && this.BaseBarPreferredSize != 0 && !ptr->flags.HasFlag(SWP.NOSIZE))
			{
				Rectangle bounds = this.explorerManager.Bounds;
				if (this.IsVertical)
				{
					if (bounds.X > -30000)
					{
						this.BaseBarPreferredSize = Math.Min(this.BaseBarPreferredSize, (int)((float)bounds.Width * 0.75f));
					}
					ptr->cx = this.BaseBarPreferredSize;
					if (this.explorerManager.Toolbars.IsTopTabBarVisible)
					{
						this.baseBarWindowSubclass.DefaultWindowProcedure(ref msg);
						this.explorerManager.Toolbars.TabBar.StayAboveDefaultView();
						return true;
					}
				}
				else
				{
					if (bounds.X > -30000)
					{
						this.BaseBarPreferredSize = Math.Min(this.BaseBarPreferredSize, (int)((float)bounds.Height * 0.75f));
					}
					ptr->cy = this.BaseBarPreferredSize;
				}
			}
			else if (!ptr->flags.HasFlag(SWP.NOSIZE))
			{
				Rectangle bounds2 = this.explorerManager.Bounds;
				if (bounds2.X > -32000 && bounds2.Y > -32000)
				{
					if (this.IsVertical)
					{
						ptr->cx = Math.Min(ptr->cx, (int)((float)bounds2.Width * 0.75f));
					}
					else
					{
						ptr->cy = Math.Min(ptr->cy, (int)((float)bounds2.Height * 0.75f));
					}
				}
			}
			return false;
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
			RECT rect;
			PInvoke.GetWindowRect(msg.HWnd, out rect);
			Rectangle rct = new Rectangle(0, 0, rect.Width, rect.Height);
			Graphic.FillRectangleRTL(msg.WParam, this.IsVertical ? base.VerticalExplorerBarBackgroundColor : base.HorizontalExplorerBarBackgroundColor, rct, QEnvironment.RightToLeft, false);
			msg.Result = (IntPtr)1;
			return true;
		}

		IntPtr explorerManager_MouseHookProc(int nCode, IntPtr wParam, IntPtr lParam)
		{
			if ((int)wParam == 522 && this.HandleMOUSEWHEEL(lParam))
			{
				return new IntPtr(1);
			}
			return IntPtr.Zero;
		}

		unsafe bool HandleMOUSEWHEEL(IntPtr lParam)
		{
			MOUSEHOOKSTRUCTEX* ptr = (MOUSEHOOKSTRUCTEX*)((void*)lParam);
			int num = MCR.HIWORD(ptr->mouseData);
			IntPtr intPtr = PInvoke.WindowFromPoint(new Point(ptr->mhs.pt.x, ptr->mhs.pt.y));
			Control control = Control.FromHandle(intPtr);
			if (control != null && !Config.Bool(Scts.NoWheelTabChange) && (control == this.tabControl || intPtr == base.Handle))
			{
				return this.OnTabWheel(num < 0);
			}
			if (this.IsActiveTabAvailable && this.ActiveTab.View.ListViewHandle == intPtr)
			{
				this.ActiveTab.View.HideSubDirTip(true, true, false);
				this.ActiveTab.View.HidePreviewTip(true);
			}
			return false;
		}

		protected unsafe override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 70)
			{
				if (msg == 123)
				{
					if (!MenuUtility.InMenuLoop)
					{
						Point point = MCR.GET_POINT_LPARAM(m.LParam);
						if (this.HitTest(point))
						{
							this.OnCommandContainerContextMenu(point);
							return;
						}
						if (point.X == -1 && point.Y == -1)
						{
							Rectangle windowRect = PInvoke.GetWindowRect(m.HWnd);
							point = new Point(windowRect.Right - 4, windowRect.Bottom - 4);
						}
						this.contextMenuBar.Show(point);
					}
					return;
				}
			}
			else
			{
				WINDOWPOS* ptr = (WINDOWPOS*)((void*)m.LParam);
				if (this.IsVertical)
				{
					if (!ptr->flags.HasFlag(SWP.NOMOVE))
					{
						int num = QEnvironment.IsWindows7 ? 28 : 25;
						ptr->y -= num;
						ptr->cy += num;
						ptr->cx += 4;
					}
				}
				else
				{
					int num2 = ptr->x - 2;
					ptr->x = 2;
					ptr->cx += num2;
				}
			}
			base.WndProc(ref m);
		}

		protected override void OnExplorerAttached()
		{
			try
			{
				this.explorerManager = InstanceManager.Register(this, this.bandObjectSite);
				this.InitializeWidth();
				this.viewContainer.CreateControl();
				this.InstallHooks();
				this.ProcessStartups();
				this.ProcessStartups1();
				this.fProcessingStartups = false;
				base.OnExplorerAttached();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		protected virtual void InitializeWidth()
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
			{
				if (registryKey != null)
				{
					float num = Config.StringToSingle(registryKey.GetValue("ExtraViewWidthRatio2nd") as string, 0.3f);
					this.BaseBarPreferredSize = QMath.Round((float)this.explorerManager.Bounds.Height * num);
				}
			}
		}

		public override int ShowDW(bool fShow)
		{
			try
			{
				if (fShow ^ this.fShownDW)
				{
					if (this.IsVertical)
					{
						if (Config.Bool(Scts.ExtraViewBarEnabled3rd) ^ fShow)
						{
							Config.Set(Scts.ExtraViewBarEnabled3rd, fShow);
							Config.Sync();
							this.explorerManager.OnTabBarEnabledChanged();
						}
						if (fShow)
						{
							if (Config.Get(Scts.ExtraViewVisibleMode3rd) == 2)
							{
								this.ShowVerticalCommandBar();
							}
							else
							{
								this.HideVerticalCommandBar();
							}
						}
					}
					else
					{
						bool flag = false;
						if (Config.Bool(Scts.ExtraViewBarEnabled2nd) ^ fShow)
						{
							Config.Set(Scts.ExtraViewBarEnabled2nd, fShow);
							flag = true;
							this.explorerManager.OnTabBarEnabledChanged();
						}
						if (fShow)
						{
							Config.Set(Scts.BottomTabBarEnabled, false);
							flag = true;
						}
						if (flag)
						{
							Config.Sync();
						}
					}
					this.UpdateView(fShow);
					this.ActivateEvents(fShow);
					int result = base.ShowDW(fShow);
					if (fShow)
					{
						this.OpenPendingTabs();
						if (!this.IsVertical)
						{
							this.SetRebarVariableHeight();
						}
						this.UpdateNavigationControl(false);
					}
					if (this.rebarWindowSubclass != null)
					{
						this.rebarWindowSubclass.Disabled = !fShow;
					}
					if (this.baseBarWindowSubclass != null)
					{
						this.baseBarWindowSubclass.Disabled = !fShow;
					}
					return result;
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
				this.SaveTabs();
				if (this.IsVertical)
				{
					this.CommandBarWidth = this.splitContainer.SplitterDistance;
				}
				InstanceManager.Unregister(this, this.hwndExplorer);
				this.viewContainer.Controls.Clear();
				foreach (QTabItem qtabItem in this.tabControl.Tabs)
				{
					qtabItem.OnClose();
				}
				if (this.IsVertical)
				{
					this.explorerManager.Toolbars.ThirdViewBar = null;
				}
				else
				{
					this.explorerManager.Toolbars.SecondViewBar = null;
				}
				this.UninstallHooks();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "extra view closing");
			}
			return base.CloseDW(dwReserved);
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
				if (this.fNowResizing && (dbi.dwMask & DBIM.MINSIZE) != (DBIM)0)
				{
					dbi.ptMinSize.X = this.prefSize;
					dbi.ptMinSize.Y = this.prefSize;
					this.fNowResizing = false;
				}
				if ((dbi.dwMask & DBIM.MODEFLAGS) != (DBIM)0)
				{
					dbi.dwModeFlags = (DBIMF.VARIABLEHEIGHT | DBIMF.NOMARGINS);
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 0;
		}

		public override int TranslateAcceleratorIO(ref MSG msg)
		{
			try
			{
				bool isCommandBarVisible = this.IsCommandBarVisible;
				if (msg.message == 256)
				{
					bool flag = Control.ModifierKeys == Keys.Shift;
					Keys keys = MCR.KEYSFROMWPARAM(msg.wParam);
					MCR.KEYMESSAGEFLAGS_REPEAT(msg.lParam);
					if (keys != Keys.Tab)
					{
						if (keys - Keys.Left > 3)
						{
							if (keys != Keys.F6)
							{
								goto IL_38D;
							}
						}
						else
						{
							if (this.breadCrumbs != null && this.breadCrumbs.Focused)
							{
								this.breadCrumbs.NotifyArrowKey(keys);
								return 0;
							}
							goto IL_38D;
						}
					}
					if (!this.IsTabSubFolderMenuVisible)
					{
						if (isCommandBarVisible && this.CommandControl.ContainsFocus)
						{
							if (this.CommandControl.OnTranslateAcceleratorIO(ref msg) == 0)
							{
								return 0;
							}
							if (flag)
							{
								return 1;
							}
							if (this.IsTabBarVisible)
							{
								this.tabControl.OnUIActivate(false);
								return 0;
							}
							return this.FocusRingFromViewAndAddressBar(false);
						}
						else if (this.tabControl.ContainsFocus)
						{
							if (this.tabControl.FocusNextTab(flag, false))
							{
								return 0;
							}
							if (!flag)
							{
								return this.FocusRingFromNavigationControl(false);
							}
							if (isCommandBarVisible)
							{
								this.CommandControl.OnUIActivateIO(true);
								return 0;
							}
							return 1;
						}
						else if (this.toolStrip != null && this.toolStrip.Focused)
						{
							if (flag)
							{
								if (!this.toolStrip.SelectNextItem(true))
								{
									this.tabControl.OnUIActivate(true);
								}
								return 0;
							}
							if (this.toolStrip.SelectNextItem(false))
							{
								return 0;
							}
							return this.FocusRingFromViewAndAddressBar(false);
						}
						else if (Config.Get(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewAddressBar2nd, Scts.ExtraViewAddressBar3rd)) == 1 && this.breadCrumbs != null)
						{
							if (this.breadCrumbs.ContainsFocus)
							{
								if (flag)
								{
									return this.FocusRingFromNavigationControl(true);
								}
								if (this.IsActiveTabAvailable && this.filterBox != null)
								{
									this.filterBox.Focus();
									return 0;
								}
								return 1;
							}
							else if (this.filterBox != null && this.filterBox.Focused)
							{
								if (flag)
								{
									this.breadCrumbs.OnUIActivateIO();
									return 0;
								}
								if (this.IsActiveTabAvailable)
								{
									this.ActiveTab.View.Focus();
									return 0;
								}
								return 1;
							}
						}
						else if (this.IsActiveTabAvailable && this.ActiveTab.View.Focused)
						{
							if (flag)
							{
								return this.FocusRingFromViewAndAddressBar(true);
							}
							if (Config.Get(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewAddressBar2nd, Scts.ExtraViewAddressBar3rd)) == 0 && this.breadCrumbs != null)
							{
								this.breadCrumbs.OnUIActivateIO();
								return 0;
							}
							return 1;
						}
						else if (Config.Get(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewAddressBar2nd, Scts.ExtraViewAddressBar3rd)) == 0 && this.breadCrumbs != null && this.breadCrumbs.ContainsFocus)
						{
							if (flag)
							{
								if (this.IsActiveTabAvailable)
								{
									this.ActiveTab.View.Focus();
									return 0;
								}
								return 1;
							}
							else
							{
								if (this.filterBox != null)
								{
									this.filterBox.Focus();
									return 0;
								}
								return 1;
							}
						}
						else if (Config.Get(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewAddressBar2nd, Scts.ExtraViewAddressBar3rd)) == 0 && this.filterBox != null)
						{
							if (!flag)
							{
								return 1;
							}
							if (this.breadCrumbs != null)
							{
								this.breadCrumbs.OnUIActivateIO();
								return 0;
							}
							if (this.IsActiveTabAvailable)
							{
								this.ActiveTab.View.Focus();
								return 0;
							}
							return 1;
						}
					}
					return 1;
				}
				IL_38D:
				if (isCommandBarVisible && this.CommandControl.ContainsFocus)
				{
					return this.CommandControl.OnTranslateAcceleratorIO(ref msg);
				}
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
				if (fActivate && msg != null && msg->message == 256)
				{
					if (Control.ModifierKeys == Keys.Shift)
					{
						if (Config.Get(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewAddressBar2nd, Scts.ExtraViewAddressBar3rd)) == 0 && this.breadCrumbs != null)
						{
							if (this.filterBox != null)
							{
								this.filterBox.Focus();
							}
							else
							{
								this.breadCrumbs.OnUIActivateIO();
							}
						}
						else if (this.IsActiveTabAvailable)
						{
							this.ActiveTab.View.Focus();
						}
					}
					else if (this.IsVertical && !this.CommandContainerCollapsed && this.CommandControl != null)
					{
						this.CommandControl.OnUIActivateIO(fActivate);
					}
					else if (this.IsTabBarVisible)
					{
						this.tabControl.OnUIActivate(false);
					}
					else if (Config.Get(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewAddressBar2nd, Scts.ExtraViewAddressBar3rd)) == 1 && this.breadCrumbs != null)
					{
						this.breadCrumbs.OnUIActivateIO();
					}
					else if (this.IsActiveTabAvailable)
					{
						this.ActiveTab.View.Focus();
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 0;
		}

		public override int HasFocusIO()
		{
			try
			{
				return (base.IsHandleCreated && (base.ContainsFocus || (this.IsActiveTabAvailable && this.ActiveTab.View.Focused))) ? 0 : 1;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 1;
		}

		internal override bool IsBottomBar
		{
			get
			{
				return true;
			}
		}

		protected override bool IsExplorerBar
		{
			get
			{
				return true;
			}
		}

		protected override int CalcBandHeight(int count)
		{
			return count * (Graphic.ScaleBy(ExplorerManager.WindowScaling, Config.TabHeight) - 3) + 3 + this.ControlContainerPadding.Vertical;
		}

		protected virtual void OnCommandContainerContextMenu(Point pnt)
		{
		}

		protected override void OpenGroups(IList<string> groupNames, bool fNewWindow = false, bool fNoActivate = false, bool fNoCloseOthers = false, int insertPos = -1, bool fForceRemoveAll = false)
		{
			if (fNewWindow)
			{
				ExplorerOpener.Perform(groupNames, this.TargetView, 0, 0);
				return;
			}
			insertPos = base.MakeMultipleTabsInsertionPoint(insertPos);
			bool flag = false;
			bool flag2 = insertPos != -1;
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>(groupNames);
			bool flag3 = false;
			QTabItem qtabItem = null;
			bool flag4 = !this.fUnderStartUpProcess && (fForceRemoveAll || (Config.Bool(Scts.GroupCloseAllOnOpening) && !fNoCloseOthers));
			bool flag5 = Config.Bool(Scts.NoSameTab);
			bool flag6 = Config.Bool(Scts.ActivateNewTab);
			if ((this.tabControl.Tabs.Exists((QTabItem t) => t.Locked) && flag4) || (!fNoActivate && flag6 && base.CanNotActivateAnotherTab))
			{
				ExplorerOpener.Perform(groupNames, this.TargetView, 0, 0);
				return;
			}
			this.tabControl.SuspendTabLayout(true);
			try
			{
				QTabItem[] array = this.tabControl.Tabs.ToArray();
				for (int i = 0; i < list4.Count; i++)
				{
					string text = list4[i];
					GroupItemInfo groupItemInfo;
					if (GroupManager.TryGet(text, out groupItemInfo))
					{
						bool flag7 = false;
						flag = false;
						for (int j = 0; j < groupItemInfo.Items.Count; j++)
						{
							using (ShellItem shellItem = new ShellItem(groupItemInfo.Items[j], IntPtr.Zero, fNoActivate ? ResolveOption.None : ResolveOption.UI, Config.ResolverLongTimeout, true))
							{
								if (shellItem.Available && shellItem.IsReadyIfDrive)
								{
									flag7 = true;
									QTabItem qtabItem2;
									if (flag4 || !flag5 || !this.tabManager.TabExists(groupItemInfo.Items[j], null, out qtabItem2))
									{
										int num;
										if (!flag2)
										{
											num = -1;
										}
										else
										{
											insertPos = (num = insertPos) + 1;
										}
										int insertPos2 = num;
										QTabItem qtabItem3 = this.tabManager.Open(shellItem, insertPos2);
										qtabItem3.Group = groupItemInfo;
										if (groupItemInfo.ItemIsLocked(j))
										{
											qtabItem3.Locked = true;
										}
										if (qtabItem == null)
										{
											qtabItem = qtabItem3;
										}
										flag3 = true;
									}
									else if (qtabItem2 != null)
									{
										if (qtabItem == null)
										{
											qtabItem = qtabItem2;
											if (groupItemInfo.ItemIsLocked(j))
											{
												qtabItem2.Locked = true;
											}
										}
										qtabItem2.Group = groupItemInfo;
									}
									flag5 = Config.Bool(Scts.NoSameTab);
								}
								else
								{
									flag = true;
								}
							}
						}
						if (!flag7)
						{
							list2.Add(text);
						}
						else if (flag)
						{
							list3.Add(text);
						}
					}
					else
					{
						list.Add(text);
					}
				}
				if (flag4 && flag3)
				{
					List<LogData> list5 = new List<LogData>();
					for (int k = 0; k < array.Length; k++)
					{
						QTabItem qtabItem4 = array[k];
						if (!ShellMethods.IsIDLNullOrEmpty(qtabItem4.CurrentLogData.IDL))
						{
							list5.Add(qtabItem4.CurrentLogData);
						}
						this.tabControl.Tabs.Remove(array[k]);
					}
					RecentTabManager.AddOnClose(list5, true, IntPtr.Zero, this.TargetView);
				}
				if ((flag4 || (!fNoActivate && (flag6 || this.tabControl.SelectedIndex == -1))) && qtabItem != null)
				{
					QTabItemWithView activeTab = this.ActiveTab;
					this.tabControl.SelectTab(qtabItem);
				}
			}
			finally
			{
				this.tabControl.ResumeTabLayout();
			}
			if (list.Count > 0)
			{
				string text2 = string.Empty;
				foreach (string str in list)
				{
					text2 = text2 + "\t" + str + "\n";
				}
				ErrorDialog.Show(ErrorKind.UnknownGroupName, this.hwndExplorer, text2, null, null);
			}
			if (list2.Count > 0)
			{
				string text3 = string.Empty;
				foreach (string str2 in list2)
				{
					text3 = text3 + "\t" + str2 + "\n";
				}
				ErrorDialog.Show(ErrorKind.EmptyGroup, this.hwndExplorer, text3, null, null);
			}
			if (list3.Count > 0)
			{
				string text4 = string.Empty;
				foreach (string str3 in list3)
				{
					text4 = text4 + "\t" + str3 + "\n";
				}
				ErrorDialog.Show(ErrorKind.InvalidGroupMember, this.hwndExplorer, text4, null, null);
			}
		}

		internal void OpenCapturedGroups(IList<string> groups, BarCommandOptions opt)
		{
			bool flag = PInvoke.IsIconic(this.hwndExplorer);
			this.explorerManager.RestoreFromTray();
			WindowUtil.BringExplorerToFront(this.hwndExplorer);
			if (flag)
			{
				Application.DoEvents();
			}
			bool blockSelecting = opt.HasFlag(BarCommandOptions.NoActivate) || (!opt.HasFlag(BarCommandOptions.IgnoreModKeys) && (Control.ModifierKeys & Keys.Shift) == Keys.Shift);
			this.OpenGroups(groups, false, blockSelecting, false, -1, false);
		}

		protected override bool IsTabSubFolderMenuVisible
		{
			get
			{
				return this.tabManager.Items.OfType<QTabItemWithView>().Any(delegate(QTabItemWithView t)
				{
					SubDirTip subDirTip = t.View.SubDirTip;
					return subDirTip != null && subDirTip.GetMenuIsVisible(this.TabTipSource);
				});
			}
		}

		protected override void HideTabSubFolderMenu()
		{
			if (this.IsTabSubFolderMenuVisible)
			{
				this.tabManager.Items.OfType<QTabItemWithView>().ForEach(delegate(QTabItemWithView t)
				{
					SubDirTip subDirTip = t.View.SubDirTip;
					if (subDirTip != null)
					{
						subDirTip.HideMenu();
					}
				});
			}
		}

		internal override TargetView TargetView
		{
			get
			{
				return TargetView.Second;
			}
		}

		internal override CustomViewBase GetViewFromTab(QTabItem tab)
		{
			QTabItemWithView qtabItemWithView = tab as QTabItemWithView;
			if (qtabItemWithView != null)
			{
				return qtabItemWithView.View;
			}
			return null;
		}

		internal override SubFolderTipSource BarTipSource
		{
			get
			{
				return SubFolderTipSource.SecondViewBarMenu;
			}
		}

		internal override SubFolderTipSource TabTipSource
		{
			get
			{
				return SubFolderTipSource.TabSecondBar;
			}
		}

		void SetRebarVariableHeight()
		{
		}

		protected virtual T GetObjectForExtraViewBar<T>(T second, T third)
		{
			return second;
		}

		internal override QTabItem ActiveTabBase
		{
			get
			{
				if (this.IsActiveTabAvailable)
				{
					return this.ActiveTab;
				}
				return null;
			}
		}

		protected override void OnDpiChanged(int oldDpi, int newDpi)
		{
			this.addressBarContainer.Size = this.AddressBarSize;
			this.filterBox.Height = Graphic.ScaleBy(ExplorerManager.WindowScaling, QEnvironment.IsWindows7 ? 24 : 22);
			this.filterBox.Font = new Font(this.filterBox.Font.FontFamily, Graphic.GetFontPixelSize(9f, ExplorerManager.WindowScaling), GraphicsUnit.Pixel);
			if (this.IsActiveTabAvailable)
			{
				this.ActiveTab.View.Refresh();
			}
			this.OnTabControlRowCountChanged(this.tabControl.RowCount);
		}

		public Size AddressBarSize
		{
			get
			{
				return new Size(256, Graphic.ScaleBy(ExplorerManager.WindowScaling, QEnvironment.IsWindows7 ? 33 : 28));
			}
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
				else if (Config.Bool(Scts.DrawHorizontalExplorerBarBgColor))
				{
					return Config.ExplorerBarHrztBGColor;
				}
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		void UpdateView(bool fShow)
		{
			try
			{
				this.viewContainer.SuspendLayout();
				if (fShow && this.IsActiveTabAvailable)
				{
					this.ActiveTab.View.OnViewUpdating(this);
					this.viewContainer.Controls.Add(this.ActiveTab.View.BrowserControl);
				}
				while (this.viewContainer.Controls.Count > 1)
				{
					this.viewContainer.Controls.RemoveAt(0);
				}
				this.viewContainer.ResumeLayout();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, ((this != null) ? this.ToString() : null) + ".UpdateView");
			}
			finally
			{
				this.tabControl.ParentLayoutInit = true;
			}
		}

		void OpenPendingTabs()
		{
			try
			{
				if (this.explorerManager.PendingGroupsExtraView != null)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.Group, this.explorerManager.PendingGroupsExtraView.ToArray<string>(), (BarCommandOptions)0));
					this.explorerManager.PendingGroupsExtraView = null;
				}
				if (this.explorerManager.PendingFoldersExtraView != null)
				{
					this.tabManager.OpenMultipleTabs((from idl in this.explorerManager.PendingFoldersExtraView
					where idl.IsValid
					select ShellMethods.CreateIDL(idl)).ToList<IntPtr>(), false, false, false, -1, null);
					this.explorerManager.PendingFoldersExtraView = null;
				}
				if (this.explorerManager.PendingCommandExtraView != null)
				{
					this.explorerManager.InvokeCommand(this.explorerManager.PendingCommandExtraView);
					this.explorerManager.PendingCommandExtraView = null;
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		internal override void ReparentTab(QTabItem tab)
		{
			QTabItemWithView qtabItemWithView = tab as QTabItemWithView;
			if (qtabItemWithView != null)
			{
				qtabItemWithView = (QTabItemWithView)tab.Duplicate(false);
			}
			else
			{
				qtabItemWithView = QTabItemWithView.CreateFromLog(tab.NavigationLog.Clone(), tab.Locked, this.TargetView);
			}
			qtabItemWithView.ResetOwner(this.tabControl, false);
			qtabItemWithView.RefreshRectangle();
			this.tabManager.Add(qtabItemWithView);
			this.tabControl.SelectedIndex = this.tabControl.Tabs.IndexOf(qtabItemWithView);
		}

		internal QTabItemWithView ActiveTab
		{
			get
			{
				return (QTabItemWithView)this.tabManager.ActiveTab;
			}
			set
			{
				this.tabManager.ActiveTab = value;
			}
		}

		internal bool IsActiveTabAvailable
		{
			get
			{
				return this.ActiveTab != null && !this.ActiveTab.IsClosed;
			}
		}

		internal bool NoTab
		{
			get
			{
				return this.GetObjectForExtraViewBar<bool>(Config.Bool(Scts.ExtraViewNoTab2nd), Config.Bool(Scts.ExtraViewNoTab3rd));
			}
		}

		internal bool IsActiveTabNavigatable
		{
			get
			{
				return this.NoTab || !this.IsActiveTabAvailable || !this.ActiveTab.Locked || !Config.Bool(Scts.LockedTabCanNotNavigate);
			}
		}

		void SaveTabs()
		{
			bool flag = Config.Bool(Scts.RestoreTabs) && Config.Bool(Scts.RestoreLockedTabs) && !Config.Bool(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewNoTab2nd, Scts.ExtraViewNoTab3rd));
			List<LogData> list = new List<LogData>();
			List<bool> list2 = new List<bool>();
			List<GroupItemInfo> list3 = new List<GroupItemInfo>();
			foreach (QTabItem qtabItem in this.tabControl.Tabs)
			{
				if ((!flag || qtabItem.Locked) && !ShellMethods.IsIDLNullOrEmpty(qtabItem.CurrentIDL))
				{
					qtabItem.CurrentLogData.Active = (qtabItem == this.ActiveTab);
					list.Add(qtabItem.CurrentLogData);
					list2.Add(qtabItem.Locked);
					list3.Add(qtabItem.Group);
				}
			}
			RestorationData.Save(list, list2, list3, this.TargetView);
		}

		internal QTabControl TabControl
		{
			get
			{
				return this.tabControl;
			}
		}

		void SyncTravelState()
		{
			this.navBtnsFlag = (this.IsActiveTabAvailable ? ((this.ActiveTab.NavigationLog.CanNavigateBackward ? 1 : 0) | (this.ActiveTab.NavigationLog.CanNavigateForward ? 2 : 0)) : 0);
			if (this.GetObjectForExtraViewBar<bool>(Config.Positive(Scts.ExtraViewNavButtons2nd), Config.Positive(Scts.ExtraViewNavButtons3rd)) && this.toolStrip != null)
			{
				this.buttonBack.Enabled = ((this.navBtnsFlag & 1) != 0);
				this.buttonForward.Enabled = ((this.navBtnsFlag & 2) != 0);
				this.buttonNavHistoryMenu.Enabled = (this.navBtnsFlag != 0);
				this.buttonBack.ToolTipText = this.MakeTravelBtnTooltipText(true);
				this.buttonForward.ToolTipText = this.MakeTravelBtnTooltipText(false);
			}
			this.explorerManager.SyncTabBarAndCommandBars(BuiltinButtonRefreshes.DisableGoUpOneLevel, this.GetObjectForExtraViewBar<BuiltinButtonRefreshSource>(BuiltinButtonRefreshSource.Second, BuiltinButtonRefreshSource.Third), null);
			this.tabControl.OnTabLayoutChanged(TabLayoutChanges.ActivePosition | TabLayoutChanges.ActiveHistory | TabLayoutChanges.TabText);
		}

		string MakeTravelBtnTooltipText(bool fBack)
		{
			if (this.IsActiveTabAvailable)
			{
				LogData log = null;
				if (fBack)
				{
					LogData[] logBack = this.ActiveTab.NavigationLog.GetLogBack();
					if (logBack.Length > 1)
					{
						log = logBack[1];
					}
				}
				else
				{
					LogData[] logForward = this.ActiveTab.NavigationLog.GetLogForward();
					if (logForward.Length != 0)
					{
						log = logForward[0];
					}
				}
				return TabBarBase.MakeTravelBtnTooltipText(fBack, log);
			}
			return string.Empty;
		}

		internal static bool IsUnnavigatablePath(ItemIDList idl)
		{
			using (ShellItem shellItem = new ShellItem(idl, false))
			{
				string path = shellItem.Path;
				using (ShellItem shellItem2 = new ShellItem("::{26EE0668-A00A-44D7-9371-BEB064C98683}"))
				{
					if (!string.Equals("::{26EE0668-A00A-44D7-9371-BEB064C98683}\\0", path) && !string.Equals(shellItem2.Path, path, StringComparison.OrdinalIgnoreCase) && PInvoke.ILIsParent(shellItem2, shellItem, false))
					{
						return true;
					}
				}
				if (string.Equals(path, "::{9343812E-1C37-4A49-A12E-4B2D810D956B}", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		internal override void Filter(string str)
		{
			if (this.IsActiveTabAvailable && this.filterBox != null && this.filterBox.IsHandleCreated && this.filterBox.Visible)
			{
				this.filterBox.Text = str;
			}
		}

		internal override CustomViewBase ActiveView
		{
			get
			{
				if (this.IsActiveTabAvailable)
				{
					return this.ActiveTab.View;
				}
				return null;
			}
		}

		void filterBox_SearchStart(object sender, EventArgs e)
		{
			if (this.IsActiveTabAvailable)
			{
				if (Config.Bool(Scts.ExtraViewNotFilterButSearch))
				{
					if (!this.IsActiveTabAvailable || this.ActiveTab.Searching)
					{
						return;
					}
					ShellItem shellItem;
					if (this.ActiveTab.CurrentLogData.SearchLocation == null)
					{
						shellItem = this.ActiveTab.View.ShellItem.Clone();
					}
					else
					{
						shellItem = new ShellItem(this.ActiveTab.CurrentLogData.SearchLocation, false);
						if (string.IsNullOrEmpty(this.filterBox.Text))
						{
							using (shellItem)
							{
								this.ActiveTab.Searching = false;
								this.ActiveTab.View.BrowseTo(shellItem, SBSP.DEFBROWSER);
								return;
							}
						}
					}
					using (shellItem)
					{
						object obj;
						this.ActiveTab.View.ShellView.GetItemObject(SVGIO.BACKGROUND, COMGUIDS.IID_IDispatch, out obj);
						try
						{
							IShellFolderViewDual3 shellFolderViewDual = obj as IShellFolderViewDual3;
							if (shellFolderViewDual != null)
							{
								this.ActiveTab.Searching = true;
								this.ActiveTab.SearchString = this.filterBox.Text;
								this.ActiveTab.SearchLocation = shellItem.ItemIDList;
								this.breadCrumbs.Searching = true;
								try
								{
									shellFolderViewDual.FilterView(this.filterBox.Text);
								}
								catch (Exception)
								{
									SystemSounds.Asterisk.Play();
									this.ActiveTab.Searching = false;
									this.ActiveTab.SearchString = null;
									this.ActiveTab.SearchLocation = null;
									this.breadCrumbs.Searching = false;
								}
							}
							return;
						}
						finally
						{
							if (obj != null)
							{
								Marshal.ReleaseComObject(obj);
							}
						}
					}
				}
				ViewFilter.Filter(this.explorerManager, this.ActiveTab.View, this.filterBox.Text);
			}
		}

		void filterBox_Escaped(object sender, EventArgs e)
		{
			if (this.IsActiveTabAvailable)
			{
				if (Config.Bool(Scts.ExtraViewNotFilterButSearch))
				{
					this.filterBox.Clear();
					return;
				}
				this.ActiveTab.View.Focus();
			}
		}

		void filterBox_AutoCompleteSourceUpdated(object sender, EventArgs e)
		{
			InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.SearchBoxACUpdated, base.Handle, 0);
			InstanceManager.SyncProcesses(32770, (IntPtr)6, IntPtr.Zero, true);
		}

		void addressBarContainer_SplitterMoved(object sender, SplitterEventArgs e)
		{
			if (this.fShownDW)
			{
				float num = (this.addressBarContainer.Width == 0) ? Config.Default.FilterBoxWidth : ((float)this.addressBarContainer.SplitterDistance / (float)this.addressBarContainer.Width);
				float num2;
				if (this.IsVertical)
				{
					num2 = Config.FilterBoxWidth3rd;
					Config.FilterBoxWidth3rd = num;
				}
				else
				{
					num2 = Config.FilterBoxWidth2nd;
					Config.FilterBoxWidth2nd = num;
				}
				try
				{
					if (num != num2)
					{
						using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
						{
							if (registryKey != null)
							{
								registryKey.SetValue("FilterBoxWidth2nd", Config.FilterBoxWidth2nd.ToString(null, CultureInfo.InvariantCulture));
								registryKey.SetValue("FilterBoxWidth3rd", Config.FilterBoxWidth3rd.ToString(null, CultureInfo.InvariantCulture));
							}
						}
					}
				}
				catch
				{
				}
			}
		}

		int FilterBoxSpliterDistance
		{
			get
			{
				return Math.Max(32, (int)((float)this.addressBarContainer.Width * this.GetObjectForExtraViewBar<float>(Config.FilterBoxWidth2nd, Config.FilterBoxWidth3rd)));
			}
		}

		internal void FocusFilterBox()
		{
			if (this.filterBox != null && this.filterBox.IsHandleCreated && this.filterBox.Enabled)
			{
				this.filterBox.Focus();
			}
		}

		internal bool FilterBoxFocused
		{
			get
			{
				return this.filterBox != null && this.filterBox.IsHandleCreated && this.filterBox.Focused;
			}
		}

		int FocusRingFromNavigationControl(bool fBack)
		{
			if (this.toolStrip != null && this.toolStrip.Dock != DockStyle.None && this.toolStrip.Items.Count > 0 && this.toolStrip.OnUIActivate(fBack))
			{
				return 0;
			}
			if (!fBack)
			{
				return this.FocusRingFromViewAndAddressBar(false);
			}
			if (this.IsTabBarVisible)
			{
				this.tabControl.OnUIActivate(true);
				return 0;
			}
			if (this.IsCommandBarVisible)
			{
				this.CommandControl.OnUIActivateIO(true);
				return 0;
			}
			return 1;
		}

		int FocusRingFromViewAndAddressBar(bool fBack)
		{
			if (Config.Get(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewAddressBar2nd, Scts.ExtraViewAddressBar3rd)) == 1 && this.breadCrumbs != null && this.breadCrumbs.Enabled)
			{
				if (fBack && this.filterBox != null)
				{
					this.filterBox.Focus();
				}
				else
				{
					this.breadCrumbs.OnUIActivateIO();
				}
				return 0;
			}
			if (fBack)
			{
				return this.FocusRingFromNavigationControl(true);
			}
			if (this.IsActiveTabAvailable)
			{
				this.ActiveTab.View.Focus();
				return 0;
			}
			return 1;
		}

		public bool SetFocusToBreadcrums()
		{
			if (Config.Positive(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewAddressBar2nd, Scts.ExtraViewAddressBar3rd)) && this.breadCrumbs != null)
			{
				this.breadCrumbs.FocusTextBox();
				return true;
			}
			return false;
		}

		public bool BreadcrumsHasFocus
		{
			get
			{
				return Config.Positive(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewAddressBar2nd, Scts.ExtraViewAddressBar3rd)) && this.breadCrumbs != null && this.breadCrumbs.TextboxFocused;
			}
		}

		void explorerManager_KeyDown(object sender, KeyHookEventArgs e)
		{
			if (e.KeyCode == Keys.Menu && !e.Repeat && Config.Bool(Scts.TabCloseButton) && Config.Bool(Scts.TabCloseButtonWithAlt))
			{
				this.tabControl.ShowCloseButton(true);
			}
		}

		void explorerManager_KeyUp(object sender, KeyHookEventArgs e)
		{
			if (e.KeyCode == Keys.Menu && Config.Bool(Scts.TabCloseButton) && Config.Bool(Scts.TabCloseButtonWithAlt))
			{
				this.tabControl.ShowCloseButton(false);
			}
		}

		void explorerManager_ExplorerManagerEvent(object sender, ExplorerManagerEventArgs e)
		{
			if (e.Kind == ExplorerManagerEventKind.WindowDeactivated && Config.Bool(Scts.TabCloseButton) && Config.Bool(Scts.TabCloseButtonWithAlt))
			{
				this.tabControl.ShowCloseButton(false);
			}
		}

		void explorerManager_SubFolderMenuEvents(object sender, ExplorerManagerEventArgs e)
		{
			if (e.Source == this.TabTipSource && e.SubFolderTipEventKind == SubFolderTipEventKind.MenuItemClickedOpenInPlace)
			{
				this.OnTabSubFolderMenuItemClicked(e.TipControlEventArgs.SourceTab, e.IDL);
			}
		}

		void QSecondViewBar_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.HandleBarClickEvent(e.Button, true);
		}

		void viewContainer_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (this.tabManager.Count == 0)
			{
				this.HandleBarClickEvent(e.Button, true);
			}
		}

		void viewContainer_MouseClick(object sender, MouseEventArgs e)
		{
			if (this.tabManager.Count == 0 && e.Button != MouseButtons.Left)
			{
				this.HandleBarClickEvent(e.Button, false);
			}
		}

		void controls_GotFocus(object sender, EventArgs e)
		{
			this.OnGotFocus(e);
		}

		void tabControl_Deselecting(object sender, QEventArgs e)
		{
			CustomViewBase associatedView = e.Tab.AssociatedView;
			if (associatedView != null)
			{
				associatedView.HideSubDirTip(true, false, false);
			}
		}

		void tabControl_Selecting(object sender, QEventArgs e)
		{
			if (base.CanNotActivateAnotherTab)
			{
				base.DelegateOpen(e.Tab, true);
				e.Cancel = true;
			}
		}

		void tabControl_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.UpdateView(true);
			this.SyncTravelState();
			this.HideMenuOnTabEvent();
			if (this.ActiveTab != null)
			{
				if (PathString.IsUnderControlPanel(this.ActiveTab.CurrentPath))
				{
					QSecondViewBar.FocusControlPanel(this.ActiveTab);
				}
				else
				{
					this.ActiveTab.View.Focus();
				}
				using (ShellItem shellItem = this.ActiveTab.View.ShellItem)
				{
					if (this.addressBarContainer.Visible)
					{
						this.breadCrumbs.Initialize(shellItem.ItemIDList, this.ActiveTab.ImageKey);
						if (!string.IsNullOrEmpty(this.ActiveTab.CurrentLogData.SearchString) && Config.Bool(Scts.ExtraViewNotFilterButSearch))
						{
							this.filterBox.RefreshText(this.ActiveTab.CurrentLogData.SearchString);
						}
						else
						{
							this.filterBox.SetSearchLocation(this.ActiveTab.Text);
							this.filterBox.RefreshText(this.ActiveTab.View.FilterString);
						}
					}
					this.explorerManager.ViewSyncManager.OnTabChanged();
					if (UserEvents.TabChanged != 0)
					{
						UserEvents.Fire(UserEvents.TabChanged, this.explorerManager, this.ActiveTab, EventSource.TabChanged, this.TargetView);
					}
					this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.TabChanged, this.ActiveTab.Index, shellItem.ItemIDList, shellItem.Path)
					{
						TargetView = this.TargetView
					});
				}
			}
		}

		void tabControl_TabLayoutChanged(object sender, TabLayoutChnagedEventArgs e)
		{
			base.OnTabLayoutChanged(e.Changes);
		}

		void tabControl_MouseUp(object sender, MouseEventArgs e)
		{
			if (this.explorerManager != null && !this.explorerManager.IsClosing)
			{
				QTabItem tabMouseOn = this.tabControl.GetTabMouseOn();
				if (tabMouseOn != null)
				{
					MouseButtons button = e.Button;
					if (button == MouseButtons.Left || button == MouseButtons.Middle)
					{
						this.HandleTabClickEvent(tabMouseOn, e.Button, false);
						return;
					}
				}
				else if (e.Button == MouseButtons.Middle)
				{
					this.HandleBarClickEvent(MouseButtons.Middle, false);
				}
			}
		}

		void tabControl_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				QTabItem tabMouseOn = this.tabControl.GetTabMouseOn();
				if (tabMouseOn != null)
				{
					if (tabMouseOn == this.ActiveTab)
					{
						this.HandleTabClickEvent(tabMouseOn, MouseButtons.Left, true);
						return;
					}
				}
				else
				{
					this.OnMouseDoubleClick(e);
				}
			}
		}

		void tabControl_RowCountChanged(object sender, QEventArgs e)
		{
			this.OnTabControlRowCountChanged(e.NewValue);
		}

		void OnTabControlRowCountChanged(int count)
		{
			int height = this.controlContainer.Height;
			this.controlContainer.Height = this.CalcBandHeight(count);
			if (this.ControlContainerDock == DockStyle.Bottom)
			{
				this.controlContainer.Top -= this.controlContainer.Height - height;
			}
			if (this.toolStrip != null)
			{
				this.toolStrip.Height = this.controlContainer.Height;
			}
		}

		void tabControl_TabCountChanged(object sender, QEventArgs e)
		{
			if (this.tabManager.Count == 0)
			{
				this.SyncTravelState();
				this.breadCrumbs.Clear();
				if (!this.fProcessingStartups && Config.Bool(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewHideBarOnLastTabClosed2nd, Scts.ExtraViewHideBarOnLastTabClosed3rd)) && !Config.Bool(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewDefaultTabOnClose2nd, Scts.ExtraViewDefaultTabOnClose3rd)))
				{
					this.explorerManager.Toolbars.ShowExtraView(this.TargetView, false);
				}
			}
			this.filterBox.Enabled = (this.tabManager.Count != 0);
			if (e.Action == TabControlAction.Selected)
			{
				this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.TabAdded, e.Index, e.Tab.CurrentIDL, e.Tab.CurrentPath)
				{
					TargetView = this.TargetView
				});
				return;
			}
			if (e.Action == TabControlAction.Deselected)
			{
				this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.TabRemoved, e.Index, e.Tab.CurrentIDL, e.Tab.CurrentPath)
				{
					TargetView = this.TargetView
				});
			}
		}

		void tabControl_MultipleTabCountChanged(object sender, QEventArgs e)
		{
			if (this.tabManager.Count == 0)
			{
				this.SyncTravelState();
				this.breadCrumbs.Clear();
				if (!this.fProcessingStartups && Config.Bool(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewHideBarOnLastTabClosed2nd, Scts.ExtraViewHideBarOnLastTabClosed3rd)))
				{
					this.explorerManager.Toolbars.ShowExtraView(this.TargetView, false);
				}
			}
			this.filterBox.Enabled = (this.tabManager.Count != 0);
			foreach (QTabItem qtabItem in e.TabItems)
			{
				int num = this.tabControl.Tabs.IndexOf(qtabItem);
				if (num != -1)
				{
					this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.TabAdded, num, qtabItem.CurrentIDL, qtabItem.CurrentPath)
					{
						TargetView = this.TargetView
					});
				}
				else
				{
					this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.TabRemoved, -1, qtabItem.CurrentIDL, qtabItem.CurrentPath)
					{
						TargetView = this.TargetView
					});
				}
			}
		}

		void tabControl_TabAdded(object sender, QEventArgs e)
		{
			QTabItemWithView qtabItemWithView = (QTabItemWithView)e.Tab;
			qtabItemWithView.EventProxy = this.eventProxy;
			qtabItemWithView.View.Initialize(this);
		}

		void tabControl_TabIconMouseDown(object sender, QEventArgs e)
		{
			this.ShowTabSubFolderMenu((QTabItemWithView)e.Tab, e.Action == TabControlAction.Selecting, e.Index, e.ByKey, e.Cancel, false);
		}

		void tabControl_CloseButtonClicked(object sender, QEventArgs e)
		{
			this.tabManager.Close(e.Tab, false, false, false, false);
		}

		internal void OnCustomViewEvent(QTabItemWithView tab, CustomViewEventArgs e)
		{
			switch (e.Kind)
			{
			case CustomViewEventKind.EnterKeyDown:
				e.Handled = this.OnViewEnterKeyDown();
				return;
			case CustomViewEventKind.SelectionChanged:
				this.OnSelectionChanged(tab);
				return;
			case CustomViewEventKind.EnterModal:
			case CustomViewEventKind.ExitModal:
			case CustomViewEventKind.XButtonDown:
			case CustomViewEventKind.XButtonUp:
				break;
			case CustomViewEventKind.BrowserRefresh:
				if (this.IsActiveTabAvailable)
				{
					this.ActiveTab.View.ClearFilter();
					if (this.addressBarContainer.Visible && (this.ActiveTab.CurrentLogData.SearchString == null || !Config.Bool(Scts.ExtraViewNotFilterButSearch)))
					{
						this.filterBox.RefreshText(null);
					}
				}
				break;
			case CustomViewEventKind.ViewDoubleClicked:
				e.Handled = this.OnViewDoubleClick(e);
				return;
			case CustomViewEventKind.ViewMiddleClicked:
				e.Handled = this.OnViewMiddleClick(e);
				return;
			case CustomViewEventKind.BrowsingBack:
			case CustomViewEventKind.BrowsingForward:
				if (tab == this.ActiveTab && this.explorerManager.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation))
				{
					this.explorerManager.ViewSyncManager.OnBrowsingBack(this.ActiveTab.View, e.Kind == CustomViewEventKind.BrowsingBack);
					return;
				}
				break;
			case CustomViewEventKind.BrowsingBackPending:
				if (tab == this.ActiveTab)
				{
					base.InvokeCommand(BarCommand.GoBack);
					return;
				}
				break;
			case CustomViewEventKind.BrowsingForwardPending:
				if (tab == this.ActiveTab)
				{
					base.InvokeCommand(BarCommand.GoForward);
					return;
				}
				break;
			default:
				return;
			}
		}

		void OnSelectionChanged(QTabItemWithView tab)
		{
			this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.SelectionChanged, tab.Index, tab.CurrentIDL, tab.CurrentPath)
			{
				TargetView = this.TargetView
			});
			this.explorerManager.NotifySelectionChangeToFileRenamer(this.TargetView);
		}

		internal bool OnViewEnterKeyDown()
		{
			if (this.IsActiveTabAvailable)
			{
				if (Control.ModifierKeys != Keys.None)
				{
					IList<ItemIDList> selectionItemIDList = this.ActiveTab.View.GetSelectionItemIDList(true, (ShellItem si) => si.IsFolder);
					if (selectionItemIDList != null && selectionItemIDList.Count > 0)
					{
						using (ShellItem shellItem = new ShellItem(selectionItemIDList[0], false))
						{
							return this.OnViewItemClick(shellItem, EventClick.Enter);
						}
					}
				}
				this.ActiveTab.View.UpdateRecentFileFromSelection();
			}
			return false;
		}

		bool OnViewDoubleClick(CustomViewEventArgs e)
		{
			if (e.IsControlPanel)
			{
				return this.OnViewBackgroundClick(EventClick.LeftDouble);
			}
			bool flag;
			using (ShellItem shellItem = new ShellItem(this.ActiveTab.View.GetPIDLFromMouseEvent(e.Message, out flag), true))
			{
				if (flag)
				{
					return this.OnViewBackgroundClick(EventClick.LeftDouble);
				}
				if (Control.ModifierKeys != Keys.None)
				{
					if (shellItem.IsFolder)
					{
						return this.OnViewItemClick(shellItem, EventClick.LeftDouble);
					}
				}
				else if (!QEnvironment.SingleClickMode && this.IsActiveTabAvailable)
				{
					this.ActiveTab.View.UpdateRecentFileFromSelection();
				}
			}
			return false;
		}

		bool OnViewMiddleClick(CustomViewEventArgs e)
		{
			if (this.IsActiveTabAvailable)
			{
				if (e.IsControlPanel)
				{
					return this.OnViewBackgroundClick(EventClick.Middle);
				}
				bool flag;
				using (ShellItem shellItem = new ShellItem(this.ActiveTab.View.GetPIDLFromMouseEvent(e.Message, out flag), true))
				{
					if (flag || !shellItem.Available)
					{
						return this.OnViewBackgroundClick(EventClick.Middle);
					}
					if (shellItem.Available)
					{
						bool canCreateTab = shellItem.CanCreateTab;
						if ((!canCreateTab && UserEvents.GetInteractiveValue(UserEvents.ViewFileIconMiddleClick) == 4) || (canCreateTab && UserEvents.GetInteractiveValue(UserEvents.ViewIconMiddleClick) == 18))
						{
							return this.OnViewBackgroundClick(EventClick.Middle);
						}
						return (!canCreateTab) ? this.OnViewFileItemClick(shellItem, EventClick.Middle) : this.OnViewItemClick(shellItem, EventClick.Middle);
					}
				}
				return false;
			}
			return false;
		}

		bool OnViewItemClick(ShellItem shellItem, EventClick click)
		{
			int interactiveValueFromClick = UserEvents.GetInteractiveValueFromClick(click, null, UserEvents.ViewIconMiddleClick, null, UserEvents.ViewIconDoubleClick, UserEvents.ViewEnterKey);
			bool flag = UserEvents.IncludeSelectionForViewItemClick(click);
			if (UserEvents.IsIndexPersistentID(interactiveValueFromClick))
			{
				UserEvents.Fire(interactiveValueFromClick, this.explorerManager, ShellUtils.AggregateIDLs(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null), UserEvents.MakeViewIconEventSource(click), this.TargetView);
				return true;
			}
			TargetView targetView = TargetView.Default;
			switch (interactiveValueFromClick)
			{
			case 0:
			case 1:
			case 2:
				targetView = this.TargetView;
				break;
			case 3:
			case 4:
			case 5:
				targetView = TargetView.Second;
				break;
			case 6:
			case 7:
			case 8:
				targetView = TargetView.Third;
				break;
			case 9:
			case 10:
			case 11:
				targetView = this.explorerManager.Toolbars.GetTheOtherView(this.TargetView);
				break;
			}
			switch (interactiveValueFromClick)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
				if (targetView == TargetView.Default)
				{
					if (this.explorerManager.Toolbars.IsTabBarVisible)
					{
						this.explorerManager.Toolbars.TabBar.OnViewItemUserEvent(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null, UserEvents.OptionFromConfig(interactiveValueFromClick));
					}
					else if (shellItem.IsFolder)
					{
						this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
					}
				}
				else
				{
					QSecondViewBar qsecondViewBar;
					if (this.explorerManager.Toolbars.TryGetAvailableExtraViewBar(targetView, out qsecondViewBar))
					{
						qsecondViewBar.OnViewItemUserEvent(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null, UserEvents.OptionFromConfig(interactiveValueFromClick));
					}
					else
					{
						this.explorerManager.PendingFoldersExtraView = ShellUtils.AggregateIDLs(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null);
					}
					this.explorerManager.Toolbars.ShowExtraView(targetView, true);
				}
				return true;
			case 12:
				ExplorerOpener.Perform(ShellUtils.AggregateIDLs(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null), this.TargetView, null, 0, false, false);
				return true;
			case 13:
			case 14:
			{
				bool flag2 = interactiveValueFromClick == 14;
				if (ShellMethods.SetClipboardFileDropPaths(ShellUtils.AggregateIDLs(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null), flag2, this.hwndExplorer))
				{
					FileOperationSound.Play(flag2 ? OperationSound.Cut : OperationSound.Copy, false, false);
				}
				break;
			}
			case 15:
				if (shellItem.IsFolder && ShellMethods.ClipboardContainsFileDropList(true, true))
				{
					FileOperationSound.Play(OperationSound.Paste, false, false);
					shellItem.PasteInto(OperationLogger.LogSite.Unknown);
				}
				break;
			case 16:
				ShellMethods.ShowProperties(ShellUtils.AggregateIDLs(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null), this.hwndExplorer);
				break;
			case 17:
				ShellMethods.SetStringClipboard(from s in ShellUtils.AggregateIDLs(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null).Select(delegate(ItemIDList idl)
				{
					string path;
					using (ShellItem shellItem2 = new ShellItem(idl, false))
					{
						path = shellItem2.Path;
					}
					return path;
				})
				where !string.IsNullOrEmpty(s)
				select s, true);
				break;
			}
			return click != EventClick.Middle;
		}

		bool OnViewFileItemClick(ShellItem shellItem, EventClick click)
		{
			int interactiveValueFromClick = UserEvents.GetInteractiveValueFromClick(click, null, UserEvents.ViewFileIconMiddleClick, null, null, null);
			bool flag = true;
			if (UserEvents.IsIndexPersistentID(interactiveValueFromClick))
			{
				UserEvents.Fire(interactiveValueFromClick, this.explorerManager, ShellUtils.AggregateIDLs(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null), UserEvents.MakeViewFileIconEventSource(click), this.TargetView);
				return true;
			}
			switch (interactiveValueFromClick)
			{
			case 0:
			case 1:
			{
				bool flag2 = interactiveValueFromClick == 1;
				if (ShellMethods.SetClipboardFileDropPaths(ShellUtils.AggregateIDLs(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null), flag2, this.hwndExplorer))
				{
					FileOperationSound.Play(flag2 ? OperationSound.Cut : OperationSound.Copy, false, false);
				}
				break;
			}
			case 2:
				ShellMethods.ShowProperties(ShellUtils.AggregateIDLs(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null), this.hwndExplorer);
				break;
			case 3:
				ShellMethods.SetStringClipboard(from s in ShellUtils.AggregateIDLs(shellItem, flag ? this.ActiveTab.View.GetSelectionItemIDList(true, null) : null).Select(delegate(ItemIDList idl)
				{
					string path;
					using (ShellItem shellItem2 = new ShellItem(idl, false))
					{
						path = shellItem2.Path;
					}
					return path;
				})
				where !string.IsNullOrEmpty(s)
				select s, true);
				break;
			}
			return click != EventClick.Middle;
		}

		bool OnViewBackgroundClick(EventClick click)
		{
			int interactiveValueFromClick = UserEvents.GetInteractiveValueFromClick(click, null, UserEvents.ViewBackgroundMiddleClick, null, UserEvents.ViewBackgroundDoubleClick, null);
			if (UserEvents.IsIndexPersistentID(interactiveValueFromClick))
			{
				UserEvents.Fire(interactiveValueFromClick, this.explorerManager, this.ActiveTab.CurrentIDL, (click == EventClick.Middle) ? EventSource.ViewBackgroundMiddleClick : EventSource.ViewBackgroundDoubleClick, this.TargetView);
				return true;
			}
			switch (interactiveValueFromClick)
			{
			case 0:
				base.InvokeCommand(BarCommand.GoUpOneLevel);
				return true;
			case 1:
				this.BrowseFolder(null);
				return true;
			case 2:
				using (ShellItem shellItem = this.ActiveTab.View.ShellItem)
				{
					this.tabManager.OpenWindow(shellItem);
				}
				return true;
			case 3:
				this.InvokeCommand(new CommandInfo(BarCommand.CloneTab, BarCommandArg.Current, BarCommandOptions.IgnoreModKeys));
				break;
			case 4:
				using (ShellItem shellItem2 = this.ActiveTab.View.ShellItem)
				{
					if (shellItem2.HasPath)
					{
						ShellMethods.SetStringClipboard(shellItem2.Path, true);
					}
				}
				return true;
			case 5:
				using (ShellItem shellItem3 = this.ActiveTab.View.ShellItem)
				{
					ShellMethods.SetStringClipboard(shellItem3.DisplayName, true);
				}
				return true;
			case 6:
				using (ShellItem shellItem4 = this.ActiveTab.View.ShellItem)
				{
					ShellMethods.ShowProperties(shellItem4.IDL, this.hwndExplorer);
				}
				return true;
			case 7:
				WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.Normal);
				return true;
			case 8:
				this.InvokeCommand(new CommandInfo(BarCommand.CloseTab, BarCommandArg.Current, (BarCommandOptions)0));
				return true;
			case 9:
				this.InvokeMenuCommand(ExplorerMenuCommand.SelectAll);
				return true;
			case 10:
				this.InvokeMenuCommand(ExplorerMenuCommand.InvertSelection);
				return true;
			case 11:
				base.InvokeCommand(BarCommand.CreateNewFolder);
				return true;
			case 12:
				base.InvokeCommand(BarCommand.CreateNewTxtFile);
				return true;
			case 13:
				base.InvokeCommand(BarCommand.CopyFromFolder);
				return true;
			case 14:
				base.InvokeCommand(BarCommand.MoveFromFolder);
				return true;
			case 15:
				base.InvokeCommand(BarCommand.LinkFromFolder);
				return true;
			case 16:
				this.InvokeMenuCommand(ExplorerMenuCommand.Paste);
				return true;
			}
			return false;
		}

		internal override bool HandleTabClickEvent(QTabItem tab, MouseButtons mb, bool fDoubleClick = false)
		{
			int num = UserEvents.GetInteractiveValueFrom(mb, UserEvents.TabClick, UserEvents.TabMiddleClick, UserEvents.TabRightClick, UserEvents.TabDoubleClick, fDoubleClick, false);
			if (UserEvents.IsIndexPersistentID(num))
			{
				UserEvents.Fire(num, this.explorerManager, tab, UserEvents.MakeTabClickEventSource(mb, fDoubleClick), this.TargetView);
				return true;
			}
			if (fDoubleClick && num > 8)
			{
				num += 3;
			}
			switch (num)
			{
			case 0:
				this.tabManager.Close(tab, false, false, false, false);
				return true;
			case 1:
				this.GoUpOneLevel(tab);
				return true;
			case 2:
				tab.Locked = !tab.Locked;
				if (tab.Locked && this.IsActiveTabAvailable && !this.ActiveTab.Locked && Config.Bool(Scts.LockedTabPreventsSelectionChange))
				{
					this.tabControl.SelectTab(tab);
					return true;
				}
				return true;
			case 3:
				this.tabContextMenued = tab;
				this.contextMenuTab.Show(Control.MousePosition);
				return true;
			case 4:
				using (ShellItem shellItem = new ShellItem(tab.CurrentIDL, true))
				{
					this.tabManager.OpenWindow(shellItem);
				}
				if (Config.Bool(Scts.CloseTabOnSeparated) != (Control.ModifierKeys & Keys.Shift) > Keys.None)
				{
					this.tabManager.Close(tab, false, false, false, false);
					return true;
				}
				return true;
			case 5:
				this.tabManager.Clone(tab, null, Config.Bool(Scts.ActivateNewTab), -1);
				return true;
			case 6:
				ShellMethods.SetStringClipboard(tab.CurrentPath, true);
				return true;
			case 7:
				ShellMethods.ShowProperties(tab.CurrentIDL, this.hwndExplorer);
				return true;
			case 8:
				this.tabControl.PerformFocusedFolderIconClick(false, false);
				return true;
			case 9:
			case 10:
			case 11:
				if (!this.IsActiveTabAvailable)
				{
					return true;
				}
				using (ShellItem shellItem2 = new ShellItem(tab.CurrentIDL, true))
				{
					IList<string> selectionString = this.ActiveTab.View.GetSelectionString(true);
					string str = (selectionString.Count == 1) ? selectionString[0] : StringResources.PluralizeWithFormat(StringResources.Global._Global[0], selectionString.Count);
					ValueSelector valueSelector = new ValueSelector(num, new int[]
					{
						9,
						10,
						11
					});
					if (ShellFileOperation.CopySelection(this.ActiveTab.View.ShellBrowser, shellItem2, valueSelector.Select<FileOperationVerb>(new FileOperationVerb[]
					{
						FileOperationVerb.Copy,
						FileOperationVerb.Move,
						FileOperationVerb.Link
					})))
					{
						base.ShowTabInformation(tab, str, valueSelector.Select<string>(new string[]
						{
							StringResources.Copy,
							StringResources.Move,
							StringResources.Link
						}), 5000, this.iconCache[valueSelector.Select<IconCacheKey>(new IconCacheKey[]
						{
							IconCacheKey.Copy,
							IconCacheKey.Move,
							IconCacheKey.Link
						}), base.Scaling]);
						return true;
					}
					SystemSounds.Asterisk.Play2();
					return true;
				}
				break;
			case 12:
				break;
			case 13:
				if (this.TargetView != TargetView.Third)
				{
					if (this.explorerManager.Toolbars.IsThirdViewBarAvailable)
					{
						this.explorerManager.Toolbars.ThirdViewBar.ReparentTab(tab);
					}
					else
					{
						this.explorerManager.PendingTabExtraView = tab;
					}
					this.explorerManager.Toolbars.ShowThirdView(true);
					this.tabManager.Close(tab, false, false, false, false);
					return true;
				}
				return true;
			case 14:
				if (this.explorerManager.Toolbars.IsTabBarAvailable)
				{
					this.explorerManager.Toolbars.TabBar.ReparentTab(tab);
					this.tabManager.Close(tab, false, false, false, false);
					return true;
				}
				return true;
			case 15:
			case 16:
				base.ClipboardTab(tab, num == 16);
				return true;
			case 17:
				base.PasteToTab(tab);
				return true;
			case 18:
			case 19:
				base.DeleteTab(tab, num == 19);
				return true;
			default:
				return true;
			}
			if (this.TargetView != TargetView.Second)
			{
				if (this.explorerManager.Toolbars.IsSecondViewBarAvailable)
				{
					this.explorerManager.Toolbars.SecondViewBar.ReparentTab(tab);
				}
				else
				{
					this.explorerManager.PendingTabExtraView = tab;
				}
				this.explorerManager.Toolbars.ShowSecondView(true);
				this.tabManager.Close(tab, false, false, false, false);
			}
			return true;
		}

		internal override bool HandleBarClickEvent(MouseButtons mb, bool fDoubleClick = false)
		{
			int interactiveValueFrom = UserEvents.GetInteractiveValueFrom(mb, null, UserEvents.TabBarMiddleClick, UserEvents.TabBarRightClick, UserEvents.TabBarDoubleClick, fDoubleClick, false);
			if (UserEvents.IsIndexPersistentID(interactiveValueFrom))
			{
				UserEvents.Fire(interactiveValueFrom, this.explorerManager, this.TargetView, UserEvents.MakeTabBarClickEventSource(mb), this.TargetView);
				return true;
			}
			switch (interactiveValueFrom)
			{
			case 0:
				this.GoUpOneLevel();
				break;
			case 1:
				this.BrowseFolder(null);
				break;
			case 2:
				base.CloseAllButCurrentTab();
				break;
			case 3:
				base.ToggleTabLock();
				break;
			case 4:
				this.contextMenuBar.Show(Control.MousePosition);
				break;
			case 5:
				base.ReopenLastClosedTabSet();
				break;
			case 6:
				this.explorerManager.OpenOptionDialog(OptionDialogTab.NotSpecified);
				break;
			case 7:
				WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.Normal);
				break;
			case 8:
				if (this.IsActiveTabAvailable)
				{
					this.tabManager.Clone(this.ActiveTab, null, Config.Bool(Scts.ActivateNewTab), -1);
				}
				break;
			case 9:
				base.ActivateLast();
				break;
			default:
				return true;
			}
			return true;
		}

		void breadCrumbs_Navigating(object sender, BreadcrumbsEventArgs e)
		{
			if (this.IsActiveTabAvailable)
			{
				BreadcrumbsEvent eventType = e.EventType;
				if (eventType == BreadcrumbsEvent.Navigation)
				{
					if (e.Pidl != IntPtr.Zero)
					{
						this.ActiveTab.View.BrowseTo(e.Pidl, false, true, false);
					}
					else if (!string.IsNullOrEmpty(e.Path))
					{
						using (ShellItem shellItem = new ShellItem(e.Path, this.hwndExplorer, ResolveOption.ModalUI, Config.ResolverLongTimeout))
						{
							if (shellItem.Available && !QSecondViewBar.IsUnnavigatablePath(shellItem))
							{
								this.ActiveTab.View.BrowseTo(shellItem, false, true, false);
							}
							else
							{
								SystemSounds.Asterisk.Play2();
							}
						}
					}
					this.ActiveTab.View.Focus();
					return;
				}
				if (eventType == BreadcrumbsEvent.Refresh)
				{
					this.ActiveTab.View.Refresh();
					return;
				}
				if (eventType != BreadcrumbsEvent.Stop)
				{
					return;
				}
				if (this.IsActiveTabAvailable && this.ActiveTab.CurrentLogData.SearchLocation != null)
				{
					using (ShellItem shellItem2 = new ShellItem(this.ActiveTab.CurrentLogData.SearchLocation, false))
					{
						this.ActiveTab.View.BrowseTo(shellItem2, SBSP.DEFBROWSER);
					}
				}
			}
		}

		void breadCrumbs_NodeClick(object sender, BreadcrumbsEventArgs e)
		{
			EventSource source = (e.Button == MouseButtons.Middle) ? EventSource.BreadcrumbsMiddleClick : EventSource.BreadcrumbsClick;
			int num = UserEvents.GetInteractiveValueFrom((e.Button == MouseButtons.Middle) ? MouseButtons.Middle : MouseButtons.Left, UserEvents.BreadcrumbsClick, UserEvents.BreadcrumbsMiddleClick, null, null, false, false);
			TargetView targetView = this.makeTargetViewFromConfig(num);
			switch (num)
			{
			case 3:
			case 6:
			case 9:
				num = 0;
				break;
			case 4:
			case 7:
			case 10:
				num = 1;
				break;
			case 5:
			case 8:
			case 11:
				num = 2;
				break;
			}
			using (ShellItem shellItem = new ShellItem(e.Pidl, false))
			{
				if (shellItem.Available)
				{
					if (UserEvents.IsIndexPersistentID(num))
					{
						UserEvents.Fire(num, this.explorerManager, shellItem.Path, source, this.TargetView);
					}
					else if (num > 1)
					{
						if (num != 2)
						{
							switch (num)
							{
							case 12:
								this.InvokeCommand(new CommandInfo(BarCommand.NewWindow, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
								break;
							case 13:
								this.InvokeCommand(new CommandInfo(BarCommand.ShowProperties, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
								break;
							case 14:
								this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.ClipboardPath, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
								break;
							}
						}
						else if (e.IsLastNode && targetView == this.TargetView)
						{
							this.ActiveTab.View.Refresh();
						}
						else
						{
							this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem.IDL, BarCommandOptions.IgnoreModKeys, 0, CommandReturnType.None)
							{
								TargetView = targetView
							});
						}
					}
					else
					{
						BarCommandOptions options = ((num == 1) ? BarCommandOptions.NoActivate : ((BarCommandOptions)0)) | BarCommandOptions.IgnoreModKeys;
						this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, shellItem.IDL, options, 0, CommandReturnType.None)
						{
							TargetView = targetView
						});
					}
				}
			}
		}

		void breadCrumbs_MenuOpening(object sender, BreadcrumbsEventArgs e)
		{
			if (this.IsActiveTabAvailable)
			{
				Point location = e.Location;
				Rectangle workingArea = Screen.FromPoint(location).WorkingArea;
				bool flag = workingArea.Bottom - location.Y < location.Y - this.breadCrumbs.Height - workingArea.Top;
				if (flag)
				{
					location.Y -= this.breadCrumbs.Height;
				}
				SubDirTip subDirTip = this.ActiveTab.View.CreateSubFolderTip();
				subDirTip.CurrentTargetView = this.TargetView;
				if (e.EventType == BreadcrumbsEvent.RootMenu)
				{
					subDirTip.ShowMenuForBreadcrumbsRoot(location, flag, SubFolderTipSource.Breadcrumbs, e.Pidl);
					return;
				}
				subDirTip.ShowMenu(ShellMethods.GetIDLData(e.Pidl), location, false, flag, false, true, SubFolderTipSource.Breadcrumbs, this.TargetView, ShellMethods.GetIDLData(e.ChildPidl));
			}
		}

		void breadCrumbs_MenuClosing(object sender, EventArgs e)
		{
			if (this.IsActiveTabAvailable && this.ActiveTab.View.SubDirTip != null)
			{
				this.ActiveTab.View.SubDirTip.HideMenu();
			}
		}

		void breadCrumbs_IconDragStart(object sender, BreadcrumbsEventArgs e)
		{
			ShellMethods.DoDragDrop(new ShellItem(e.Pidl, false), DragDropEffects.Copy | DragDropEffects.Move | DragDropEffects.Link);
		}

		protected virtual void splitContainer_SplitterMoving(object sender, SplitterCancelEventArgs e)
		{
		}

		protected virtual void splitContainer_SplitterMoved(object sender, SplitterEventArgs e)
		{
		}

		TargetView makeTargetViewFromConfig(int config)
		{
			TargetView result = this.TargetView;
			switch (config)
			{
			case 3:
			case 4:
			case 5:
				result = TargetView.Second;
				break;
			case 6:
			case 7:
			case 8:
				result = TargetView.Third;
				break;
			case 9:
			case 10:
			case 11:
				result = TargetView.Default;
				break;
			}
			return result;
		}

		void ShowControlPanelNavigationFailedMessage(string path)
		{
			string text = path;
			using (ShellItem shellItem = new ShellItem(path))
			{
				if (shellItem.HasPath)
				{
					text = shellItem.DisplayName;
				}
			}
			MessageForm.Show(this.hwndExplorer, string.Format(StringResources.Dialogs.Error[18], text), string.Empty, MessageBoxIcon.Asterisk, 10000, false, false, text);
		}

		void HideMenuOnTabEvent()
		{
			if (this.contextMenuTab != null && this.contextMenuTab.Visible)
			{
				this.contextMenuTab.Hide();
			}
			if (this.contextMenuBar != null && this.contextMenuBar.Visible)
			{
				this.contextMenuBar.Hide();
			}
			if (this.IsTabSubFolderMenuVisible)
			{
				this.tabManager.Items.OfType<QTabItemWithView>().ForEach(delegate(QTabItemWithView t)
				{
					SubDirTip subDirTip = t.View.SubDirTip;
					if (subDirTip != null)
					{
						subDirTip.HideMenu();
					}
				});
			}
		}

		void EventProxy_NavigationComplete(object sender, QEventArgs e)
		{
			this.OnNavigationComplete(e);
		}

		void EventProxy_ContentEnumerationComplete(object sender, QEventArgs e)
		{
			if (this.breadCrumbs.IsHandleCreated)
			{
				this.breadCrumbs.Searching = false;
			}
		}

		void EventProxy_NavigationFailed(object sender, NavigationFailedEventArgs e)
		{
			QTabItemWithView qtabItemWithView = (QTabItemWithView)sender;
			if (qtabItemWithView == this.ActiveTab && this.explorerManager.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation))
			{
				this.explorerManager.ViewSyncManager.OnNavigationFailed(this.ActiveTab.View);
			}
			ShellItem shellItem = e.ShellItem;
			this.OnNavigationFailed((shellItem != null) ? shellItem.Path : null, qtabItemWithView);
		}

		void EventProxy_Renamed(object sender, QEventArgs e)
		{
			if (this.addressBarContainer.Visible && e.Tab == this.ActiveTab)
			{
				this.breadCrumbs.Initialize(e.ShellItem, this.IsActiveTabAvailable ? this.ActiveTab.ImageKey : null);
				this.filterBox.SetSearchLocation(this.IsActiveTabAvailable ? this.ActiveTab.Text : null);
				this.filterBox.RefreshText(this.IsActiveTabAvailable ? this.ActiveTab.View.FilterString : null);
			}
		}

		void EventProxy_CustomViewEvent(object sender, CustomViewEventArgs e)
		{
			this.OnCustomViewEvent((QTabItemWithView)sender, e);
		}

		void EventProxy_TipControlEvent(object sender, TipControlEventArgs e)
		{
			switch (e.Kind)
			{
			case TipControlEventKind.MenuItemClicked:
				this.explorerManager.OnSubFolderMenuItemClicked(e);
				return;
			case TipControlEventKind.MenuItemRightClicked:
				this.OnSubFolderMenuItemRightClicked(e);
				return;
			case TipControlEventKind.MenuClosed:
				this.OnSubFolderMenuClosed(e.Source, (ToolStripDropDownClosedEventArgs)e.InnerEventArgs);
				return;
			case TipControlEventKind.MouseLeaving:
				this.OnSubFolderMenuMouseLeaving(e.Source);
				return;
			default:
				return;
			}
		}

		void EventProxy_DynamicVerbInvoked(object sender, ExplorerBrowserEventArgs e)
		{
			this.explorerManager.OnDynamicVerbInvoked(e.Message, this.TargetView);
		}

		void EventProxy_Scrolled(object sender, ViewScrollEventArgs e)
		{
			if (this.explorerManager.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Scroll))
			{
				this.explorerManager.ViewSyncManager.OnScroll(((QTabItemWithView)sender).View, e);
			}
		}

		internal override void ShowTabSubFolderMenu(QTabItem tab, bool fShow, int offsetX, bool fKey, bool fParent, bool fDropHilitedOpen)
		{
			if (!fShow)
			{
				this.CloseAllSubFolderMenus();
				return;
			}
			foreach (QTabItem qtabItem in this.tabManager.Items)
			{
				((QTabItemWithView)qtabItem).View.HideSubDirTip(false, false, false);
			}
			string currentPath = tab.CurrentPath;
			byte[] currentIDL = tab.CurrentIDL;
			bool flag;
			if (fParent || ExplorerManager.TryMakeSubFolderTipPath(ref currentPath, ref currentIDL, true, true, out flag, this.hwndExplorer))
			{
				SubDirTip subDirTip = ((QTabItemWithView)tab).View.CreateSubFolderTip();
				subDirTip.SourceTab = (QTabItemWithView)tab;
				this.tabContextMenued = tab;
				if (tab.CurrentIDL != null && tab.CurrentIDL.Length == 2 && currentPath == Environment.GetFolderPath(Environment.SpecialFolder.Desktop))
				{
					fParent = false;
				}
				bool flag2 = this.IsTabBarBottom && (!fParent || (!PInvoke.IsZoomed(this.hwndExplorer) && !WindowUtil.IsAtBottomOfScreen(this.hwndExplorer)));
				Point pnt = this.tabControl.PointToScreen(new Point((QEnvironment.RightToLeft ? tab.Bounds.Right : tab.Bounds.X) + offsetX, (fParent ^ flag2) ? tab.Bounds.Top : (tab.Bounds.Bottom - 3)));
				if (tab != this.ActiveTab)
				{
					pnt.X += (QEnvironment.RightToLeft ? -2 : 2);
				}
				if (fDropHilitedOpen)
				{
					subDirTip.StartDropHilitedOpen();
				}
				this.tabControl.NotifySubFolderMenu(subDirTip.ShowMenu(currentIDL, pnt, fParent, flag2, fKey, true, this.TabTipSource, this.TargetView, null));
				return;
			}
			this.tabControl.NotifySubFolderMenu(false);
			this.CloseAllSubFolderMenus();
		}

		void CloseAllSubFolderMenus()
		{
			this.tabManager.Items.OfType<QTabItemWithView>().ForEach(delegate(QTabItemWithView t)
			{
				SubDirTip subDirTip = t.View.SubDirTip;
				if (subDirTip != null)
				{
					subDirTip.HideMenu();
				}
			});
		}

		void OnTabSubFolderMenuItemClicked(QTabItemWithView tab, byte[] idl)
		{
			if (this.ActiveTab.Locked && tab == this.ActiveTab)
			{
				this.tabManager.Clone(this.ActiveTab, idl, true, -1);
				return;
			}
			if (tab == this.ActiveTab)
			{
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					tab.View.BrowseTo(shellItem, SBSP.DEFBROWSER);
				}
				return;
			}
			if (tab.Locked)
			{
				this.tabManager.Clone(tab, idl, true, this.tabControl.Tabs.IndexOf(tab) + 1);
				return;
			}
			using (ShellItem shellItem2 = new ShellItem(idl, false))
			{
				tab.View.BrowseTo(shellItem2, SBSP.DEFBROWSER);
				this.tabManager.ActiveTab = tab;
			}
		}

		internal void OnSubFolderMenuItemRightClicked(TipControlEventArgs tce)
		{
			ItemRightClickedEventArgs itemRightClickedEventArgs = (ItemRightClickedEventArgs)tce.InnerEventArgs;
			if (!itemRightClickedEventArgs.MultipleItemClicked)
			{
				QMenuItem qmenuItem = itemRightClickedEventArgs.ClickedItem as QMenuItem;
				if (qmenuItem == null)
				{
					return;
				}
				using (ShellItem shellItem = new ShellItem(qmenuItem.IDL, false))
				{
					if (shellItem.Available)
					{
						PopupMenuCommand popupMenuCommand = ShellMethods.PopUpContextMenu(shellItem, itemRightClickedEventArgs.MakeRightClickedLocation(), ref itemRightClickedEventArgs.MessageHandlerObject.ContextMenu2, itemRightClickedEventArgs.MessageHandlerObject.Hwnd, SubDirTip.GetContextMenuCommands(this.TargetView), null);
						if (popupMenuCommand <= PopupMenuCommand.RenameItem)
						{
							if (popupMenuCommand != PopupMenuCommand.OpenInPlace)
							{
								if (popupMenuCommand != PopupMenuCommand.OpenParent)
								{
									if (popupMenuCommand == PopupMenuCommand.RenameItem)
									{
										DropDownMenuEx dropDownMenuEx = qmenuItem.Owner as DropDownMenuEx;
										if (dropDownMenuEx != null)
										{
											dropDownMenuEx.RenameItem(qmenuItem);
										}
									}
								}
								else
								{
									using (ShellItem parent = shellItem.Parent)
									{
										this.InvokeCommand(new CommandInfo(BarCommand.NewTab, parent.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
									}
									itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
								}
							}
							else
							{
								this.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
								itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
							}
						}
						else if (popupMenuCommand <= PopupMenuCommand.UserCancel)
						{
							switch (popupMenuCommand)
							{
							case PopupMenuCommand.OpenInNewTabDef:
								this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
								{
									TargetView = TargetView.Default
								});
								itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
								break;
							case PopupMenuCommand.OpenInNewTab2nd:
								this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
								{
									TargetView = TargetView.Second
								});
								itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
								break;
							case PopupMenuCommand.OpenInNewTab3rd:
								this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
								{
									TargetView = TargetView.Third
								});
								itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
								break;
							default:
								if (popupMenuCommand != PopupMenuCommand.UserCancel)
								{
								}
								break;
							}
						}
						else if (popupMenuCommand != PopupMenuCommand.ShellContextMenuInvoked)
						{
							if (popupMenuCommand != PopupMenuCommand.Error)
							{
							}
						}
						else
						{
							itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
						}
					}
					return;
				}
			}
			if (PopupMenuCommand.ShellContextMenuInvoked == ShellMethods.PopUpContextMenu(tce.ExecutedIDLs, itemRightClickedEventArgs.MakeRightClickedLocation(), ref itemRightClickedEventArgs.MessageHandlerObject.ContextMenu2, itemRightClickedEventArgs.MessageHandlerObject.Hwnd))
			{
				itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
			}
		}

		internal void OnSubFolderMenuClosed(SubFolderTipSource source, ToolStripDropDownClosedEventArgs e)
		{
			if (source == this.TabTipSource)
			{
				this.tabControl.NotifySubFolderMenu(false);
				this.tabControl.RefreshFolderImage();
				return;
			}
			if (source == SubFolderTipSource.Breadcrumbs && e.CloseReason == ToolStripDropDownCloseReason.Keyboard)
			{
				this.breadCrumbs.NotifyEscPress();
			}
		}

		internal void OnSubFolderMenuMouseLeaving(SubFolderTipSource source)
		{
			if (source == this.TabTipSource)
			{
				this.tabControl.NotifySubFolderMenu(false);
				this.tabControl.RefreshFolderImage();
			}
		}

		void tabControl_ItemDrag(object sender, ItemDragEventArgs e)
		{
			base.OnItemDrag(e);
		}

		protected override void OnItemDragSavingSelection()
		{
		}

		protected override void OnItemDragSeparatingTab(bool fDoNotCloseWindow = false)
		{
			this.tabManager.Close(this.tabDragSource, false, false, false, false);
		}

		void tabControl_GiveFeedback(object sender, GiveFeedbackEventArgs e)
		{
			base.OnDragSourceGiveFeedback(e);
		}

		void tabControl_QueryContinueDrag(object sender, QueryContinueDragEventArgs e)
		{
			base.OnDragSourceQueryContinueDrag(e);
		}

		protected override bool HandleTabDropFromOtherTabBar(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, int insertPos)
		{
			using (GlobalMemoryObject globalMemoryObject = dataObject.Extract(ClipboardFormats.Tab))
			{
				if (globalMemoryObject != null)
				{
					QTabItemWithView qtabItemWithView = QTabItem.Deserialize(globalMemoryObject.Pointer, true, this.TargetView) as QTabItemWithView;
					if (qtabItemWithView != null)
					{
						if (base.CanNotActivateAnotherTab || Control.ModifierKeys == (Keys.Shift | Keys.Control))
						{
							base.DelegateOpen(qtabItemWithView, true);
						}
						else
						{
							qtabItemWithView.ResetOwner(this.tabControl, false);
							qtabItemWithView.UpdateIcon(false);
							this.tabManager.Insert(insertPos, qtabItemWithView);
							this.tabControl.SelectTab(qtabItemWithView);
							WindowUtil.BringExplorerToFront(this.hwndExplorer);
						}
						return true;
					}
				}
			}
			return false;
		}

		internal override bool OnTabTraveling(QTabItem tab, bool fBack, int n = 1, bool fNoFocusView = false)
		{
			if (tab.NavigationLog.CanTravel(fBack))
			{
				if (((ExtraView)tab.AssociatedView).BrowserControl.Busy)
				{
					return false;
				}
				if (tab == this.tabManager.ActiveTab)
				{
					if (tab.Locked && Config.Bool(Scts.LockedTabCanNotNavigate))
					{
						if (base.CanNotActivateAnotherTab)
						{
							QTabItem qtabItem = tab.Duplicate(false);
							qtabItem.Go(fBack, n);
							this.BanishTab(qtabItem);
							return true;
						}
						tab = this.tabManager.Clone(tab, null, true, -1);
					}
				}
				else if (this.tabManager.ActiveTab.Locked)
				{
					if (base.CanNotActivateAnotherTab)
					{
						QTabItem qtabItem2 = tab.Duplicate(false);
						qtabItem2.Go(fBack, n);
						this.BanishTab(qtabItem2);
						return true;
					}
					if (tab.Locked && Config.Bool(Scts.LockedTabCanNotNavigate))
					{
						tab = this.tabManager.Clone(tab, null, true, -1);
					}
				}
				else if (tab.Locked && Config.Bool(Scts.LockedTabCanNotNavigate))
				{
					tab = this.tabManager.Clone(tab, null, true, -1);
				}
				if (tab.Go(fBack, n) != null)
				{
					tab.Activate();
					return true;
				}
				ErrorDialog.ShowOnNavigationCanceled("(unknown path)", false, this.hwndExplorer);
				if (fBack)
				{
					tab.NavigationLog.GoForward(n);
				}
				else
				{
					tab.NavigationLog.GoBackward(n);
				}
			}
			return false;
		}

		internal override void OnTabClosing(QTabItem tab, bool fDoNotCloseWindow)
		{
			this.tabManager.Close(tab, false, false, false, false);
		}

		void BanishTab(QTabItem tab)
		{
			base.DelegateOpen(tab, true);
		}

		internal void Open(ShellItem shellItem)
		{
			this.InvokeCommand(new CommandInfo(BarCommand.NewTab, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
		}

		bool NoCloseDefaultTab()
		{
			return Config.Bool(this.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewNoCloseDefaultTab2nd, Scts.ExtraViewNoCloseDefaultTab3rd)) && Control.ModifierKeys != Keys.Shift;
		}

		public override int BrowseFolder(byte[] idlInitial)
		{
			this.explorerManager.InModal = true;
			bool isTopMost = this.explorerManager.IsTopMost;
			if (isTopMost)
			{
				this.explorerManager.ToggleTopMost();
			}
			try
			{
				using (FolderBrowserDialogEx folderBrowserDialogEx = new FolderBrowserDialogEx())
				{
					using (ShellItem shellItem = new ShellItem(idlInitial ?? (this.IsActiveTabAvailable ? this.ActiveTab.CurrentIDL : null), false))
					{
						folderBrowserDialogEx.InitialFolder = shellItem.PIDL;
						if (DialogResult.OK == folderBrowserDialogEx.ShowDialog(this.hwndExplorer))
						{
							using (ShellItem shellItem2 = new ShellItem(folderBrowserDialogEx.PIDL, true))
							{
								CommandInfo commandInfo = new CommandInfo(BarCommand.NewTab, shellItem2.IDL, (BarCommandOptions)0, 0, CommandReturnType.None);
								this.InvokeCommand(commandInfo);
								return commandInfo.ReturnInt32;
							}
						}
					}
				}
			}
			finally
			{
				this.explorerManager.InModal = false;
				if (isTopMost)
				{
					this.explorerManager.ToggleTopMost();
				}
			}
			return -1;
		}

		public override void GoUpOneLevel()
		{
			if (this.IsActiveTabAvailable && this.ActiveTab.CurrentIDL.Length > 2)
			{
				if (this.ActiveTab.Locked)
				{
					using (ShellItem shellItem = new ShellItem(this.ActiveTab.CurrentIDL, false))
					{
						using (ShellItem parent = shellItem.Parent)
						{
							this.OnNavigateToWithPreprocess(this.ActiveTab, parent, null);
							return;
						}
					}
				}
				this.explorerManager.OnGoingUp();
				this.ActiveTab.GoUp();
			}
		}

		void GoUpOneLevel(QTabItem tab)
		{
			if (tab == this.tabManager.ActiveTab)
			{
				this.GoUpOneLevel();
				return;
			}
			using (ShellItem shellItem = new ShellItem(tab.CurrentIDL, false))
			{
				if (shellItem.Available)
				{
					using (ShellItem parent = shellItem.Parent)
					{
						if (parent.Available)
						{
							QTabItemWithView tv = (QTabItemWithView)tab;
							if (tv.Locked && Config.Bool(Scts.LockedTabCanNotNavigate))
							{
								if (base.CanNotActivateAnotherTab)
								{
									this.tabManager.OpenWindow(parent);
								}
								else
								{
									this.tabManager.OpenNewTab(parent, false, false, -1, null);
								}
							}
							else if (base.CanNotActivateAnotherTab)
							{
								this.tabManager.OpenWindow(parent);
							}
							else if (tv.FirstNavigationComplete)
							{
								tab.Activate();
								tab.NavigateTo(parent, (BarCommandOptions)0);
							}
							else
							{
								byte[] idl = parent.IDL;
								tv.NavigationCompleteAction = delegate()
								{
									using (ShellItem shellItem2 = new ShellItem(idl, false))
									{
										tv.NavigateTo(shellItem2, (BarCommandOptions)0);
									}
								};
								tab.Activate();
							}
						}
					}
				}
			}
		}

		internal override bool OnNavigateToWithPreprocess(QTabItem tab, ShellItem shellItem, IList<ItemIDList> lst = null)
		{
			if (tab == this.ActiveTab)
			{
				if (tab.Locked && Config.Bool(Scts.LockedTabCanNotNavigate))
				{
					if (base.CanNotActivateAnotherTab)
					{
						this.tabManager.OpenWindow(shellItem);
					}
					else
					{
						this.tabManager.Clone(tab, shellItem.IDL, true, -1);
					}
					return true;
				}
			}
			else
			{
				if (base.CanNotActivateAnotherTab)
				{
					this.tabManager.OpenWindow(shellItem);
					return true;
				}
				if (tab.Locked && Config.Bool(Scts.LockedTabCanNotNavigate))
				{
					this.tabManager.Clone(tab, shellItem.IDL, true, -1);
					return true;
				}
			}
			QTabItemWithView qtabItemWithView = (QTabItemWithView)tab;
			if (tab != this.ActiveTab)
			{
				this.ActiveTab = qtabItemWithView;
			}
			qtabItemWithView.View.BrowseTo(shellItem, SBSP.DEFBROWSER);
			return true;
		}

		internal override void ModifyActiveTab(QTabItem tab, bool fNavComp = false)
		{
			if (this.IsActiveTabAvailable)
			{
				this.ActiveTab.InitializeWith(tab);
				this.UpdateNavigationControl(true);
			}
		}

		void OnNavigationComplete(QEventArgs e)
		{
			RecentTabManager.AddOnNavigation(e.Tab.CurrentLogData.Clone(), this.TargetView);
			if (e.Tab == this.ActiveTab)
			{
				this.SyncTravelState();
				this.tabControl.EnsureVisible(e.Tab);
				if (this.explorerManager.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation))
				{
					using (ShellItem shellItem = this.ActiveTab.View.ShellItem)
					{
						this.explorerManager.ViewSyncManager.OnNavigationComplete(this.ActiveTab.View, shellItem);
					}
				}
				if (this.ActiveTab.Searching)
				{
					this.ActiveTab.Searching = false;
					this.ActiveTab.CurrentLogData.SearchString = this.ActiveTab.SearchString;
					this.ActiveTab.CurrentLogData.SearchLocation = this.ActiveTab.SearchLocation;
				}
				else if (this.addressBarContainer.Visible)
				{
					if (!string.IsNullOrEmpty(this.ActiveTab.CurrentLogData.SearchString) && Config.Bool(Scts.ExtraViewNotFilterButSearch))
					{
						this.filterBox.RefreshText(this.ActiveTab.CurrentLogData.SearchString);
					}
					else
					{
						this.filterBox.SetSearchLocation(this.ActiveTab.Text);
						this.filterBox.RefreshText(null);
					}
				}
				if (this.addressBarContainer.Visible)
				{
					this.breadCrumbs.Initialize(this.ActiveTab.View.ItemIDList, this.ActiveTab.ImageKey);
				}
				if (ExplorerProcessCaptor.ReadSelectionView() == this.TargetView)
				{
					this.fStartUpSelectionPending = true;
				}
				if (this.fStartUpSelectionPending || this.explorerManager.StartUpSelectionPendingExtraView)
				{
					this.fStartUpSelectionPending = false;
					this.explorerManager.StartUpSelectionPendingExtraView = false;
					string text = ExplorerProcessCaptor.ReadSelection(false);
					if (!string.IsNullOrEmpty(text))
					{
						this.ActiveTab.SetSelectedItems(ShellUtils.ParseSelectionData(text.AsList<string>(), null, this.ActiveTab.View.ShellBrowser), null);
					}
				}
				if (PathString.IsUnderControlPanel(e.Tab.CurrentPath))
				{
					Task.Factory.StartNew(delegate()
					{
						Thread.Sleep(300);
					}).ContinueWith(delegate(Task t)
					{
						QSecondViewBar.FocusControlPanel(e.Tab);
					}, TaskScheduler.FromCurrentSynchronizationContext());
				}
				if (this.fFirstNavigationComplete)
				{
					this.explorerManager.NotifyNavigationToFileRenamer(e.Tab.CurrentIDL, this.TargetView);
				}
				else
				{
					if (Config.Get(Scts.FocusOnStartUp) == this.GetObjectForExtraViewBar<int>(5, 6))
					{
						e.Tab.AssociatedView.Focus();
					}
					this.fFirstNavigationComplete = true;
				}
			}
			try
			{
				if (UserEvents.NavigationComplete != 0)
				{
					UserEvents.Fire(UserEvents.NavigationComplete, this.explorerManager, e.Tab.CurrentPath, EventSource.NavigationComplete, this.TargetView);
				}
				this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.NavigationComplete, 0, e.Tab.CurrentIDL, e.Tab.CurrentPath)
				{
					TargetView = this.TargetView
				});
			}
			catch
			{
			}
			QTabItemWithView qtabItemWithView = e.Tab as QTabItemWithView;
			if (qtabItemWithView != null && qtabItemWithView.PendingIDListOnClone != null)
			{
				ItemIDList pendingIDListOnClone = qtabItemWithView.PendingIDListOnClone;
				qtabItemWithView.PendingIDListOnClone = null;
				qtabItemWithView.fFirstNavigationOnCloned = false;
				this.InvokeCommand(new CommandInfo(BarCommand.NavigateTabTo, qtabItemWithView.ID, (BarCommandOptions)0)
				{
					IDL = pendingIDListOnClone
				});
			}
		}

		static void FocusControlPanel(QTabItem tab)
		{
			((ExtraView)tab.AssociatedView).ForceFocus();
		}

		void OnNavigationFailed(string path, QTabItemWithView tab)
		{
			bool flag = false;
			try
			{
				if (UserEvents.NavigationFailed != 0)
				{
					flag = ScriptingHelper.EnsureArg<bool>(UserEvents.Fire(UserEvents.NavigationFailed, this.explorerManager, tab, EventSource.NavigationFailed, this.TargetView));
				}
			}
			catch
			{
			}
			if (!flag)
			{
				if (path != null && path.StartsWith("::{26EE0668-A00A-44D7-9371-BEB064C98683}\\", StringComparison.OrdinalIgnoreCase))
				{
					this.ShowControlPanelNavigationFailedMessage(path);
				}
				else
				{
					ErrorDialog.ShowOnNavigationCanceled(path, true, this.hwndExplorer);
				}
			}
			using (ShellItem shellItem = tab.View.ShellItem)
			{
				if (!shellItem.Available)
				{
					this.tabManager.Close(tab, true, true, true, false);
				}
			}
		}

		internal override bool InvokeCommand(CommandInfo info)
		{
			bool result;
			if (base.InvokeCommandBase(info, out result))
			{
				return result;
			}
			BarCommand command = info.Command;
			if (command <= BarCommand.Group)
			{
				switch (command)
				{
				case BarCommand.GoBack:
					if (this.IsActiveTabAvailable)
					{
						this.ActiveTab.Travel(true, info.Int + 1, info.Options.HasFlag(BarCommandOptions.NoFocusView));
						return false;
					}
					return false;
				case BarCommand.GoForward:
					if (this.IsActiveTabAvailable)
					{
						this.ActiveTab.Travel(false, info.Int + 1, info.Options.HasFlag(BarCommandOptions.NoFocusView));
						return false;
					}
					return false;
				case BarCommand.GoBackToFirst:
				{
					if (!this.IsActiveTabAvailable)
					{
						return false;
					}
					LogData[] logBack = this.ActiveTab.NavigationLog.GetLogBack();
					if (logBack != null && logBack.Length > 1)
					{
						this.ActiveTab.GoBackward(logBack.Length - 1);
						return false;
					}
					return false;
				}
				case BarCommand.GoForwardToLast:
				{
					if (!this.IsActiveTabAvailable)
					{
						return false;
					}
					LogData[] logForward = this.ActiveTab.NavigationLog.GetLogForward();
					if (logForward != null && logForward.Length != 0)
					{
						this.ActiveTab.GoForward(logForward.Length);
						return false;
					}
					return false;
				}
				case BarCommand.Branch:
					if (this.IsActiveTabAvailable)
					{
						int index = (info.Mia == null) ? info.Int : info.Mia.Index;
						base.NavigateBranches(this.ActiveTab, index);
						return false;
					}
					return false;
				case BarCommand.NewTab:
				{
					CommandInfo commandInfo = new CommandInfo(BarCommand.NewTabAt, info.IDL, info.Options, -1, CommandReturnType.None);
					this.InvokeCommand(commandInfo);
					info.ReturnInt32 = commandInfo.ReturnInt32;
					return false;
				}
				case BarCommand.NewTabAt:
					if (this.IsActiveTabAvailable || !ShellMethods.IsIDLNullOrEmpty(info.IDL))
					{
						using (ShellItem shellItem = ShellItem.Strict(info.ItemIDList, this.hwndExplorer))
						{
							if (shellItem.Available)
							{
								if (!shellItem.IsReadyIfDrive)
								{
									ErrorDialog.ShowOnDriveError(shellItem.Path, this.hwndExplorer);
									return false;
								}
								bool flag = info.Options.HasFlag(BarCommandOptions.IgnoreModKeys);
								if (flag || (Control.ModifierKeys & Keys.Control) == Keys.None)
								{
									bool flag2 = info.Options.HasFlag(BarCommandOptions.Activate);
									bool fForceNew = info.Options.HasFlag(BarCommandOptions.New);
									bool flag3 = info.Options.HasFlag(BarCommandOptions.NoActivate);
									if (!info.Options.HasFlag(BarCommandOptions.NoFocusView) && this.fFirstNavigationComplete)
									{
										WindowUtil.BringExplorerToFront(this.hwndExplorer);
									}
									info.ReturnInt32 = this.tabManager.OpenNewTab(shellItem, flag3 || (!flag && !flag2 && (Control.ModifierKeys & Keys.Shift) == Keys.Shift), fForceNew, info.Int, null);
									return false;
								}
								this.InvokeCommand(new CommandInfo(BarCommand.NewWindow, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
								info.ReturnInt32 = -1;
								return false;
							}
							else
							{
								using (ShellItem shellItem2 = new ShellItem(info.IDL, false))
								{
									ErrorDialog.ShowOnNavigationCanceled(shellItem2.DisplayName, false, this.hwndExplorer);
									return false;
								}
							}
						}
					}
					if (info.Scripting)
					{
						return false;
					}
					return false;
				case BarCommand.NewWindow:
				{
					ItemIDList itemIDList = ShellMethods.IsIDLNullOrEmpty(info.ItemIDList) ? (this.IsActiveTabAvailable ? this.ActiveTab.View.ItemIDList : ItemIDList.Root) : info.ItemIDList;
					if (itemIDList != null)
					{
						ExplorerOpener.Perform(itemIDList.AsArray<ItemIDList>(), this.TargetView, null, 0, false, false);
						return false;
					}
					return false;
				}
				case BarCommand.NewTabs:
				case BarCommand.BrowseFolder:
				case BarCommand.ActivateTabByID:
				case BarCommand.ActivateTab:
				case BarCommand.ActivateRecentTab:
				case BarCommand.SwapTab:
				case BarCommand.DuplicateTabByID:
				case BarCommand.CloneTab:
				case BarCommand.ToggleLockTabByID:
				case BarCommand.ToggleLockTab:
				case BarCommand.LockTabByID:
				case BarCommand.IsTabLocked:
					return false;
				case BarCommand.OpenInPlace:
					using (ShellItem shellItem3 = ShellItem.Strict(info.ItemIDList, this.hwndExplorer))
					{
						if (shellItem3.Available)
						{
							if (!shellItem3.IsReadyIfDrive)
							{
								ErrorDialog.ShowOnDriveError(shellItem3.Path, this.hwndExplorer);
								return false;
							}
							if (this.IsActiveTabAvailable)
							{
								this.OnNavigateToWithPreprocess(this.ActiveTab, shellItem3, null);
								return false;
							}
							this.tabManager.Open(shellItem3, -1);
							return false;
						}
						else
						{
							using (ShellItem shellItem4 = new ShellItem(info.IDL, false))
							{
								ErrorDialog.ShowOnNavigationCanceled(shellItem4.DisplayName, false, this.hwndExplorer);
								return false;
							}
						}
					}
					break;
				case BarCommand.NavigateTabTo:
					break;
				case BarCommand.CloseTabByID:
					goto IL_656;
				case BarCommand.CloseTab:
					if (info.Int == 65540)
					{
						if (this.IsActiveTabAvailable)
						{
							this.tabManager.Close(this.ActiveTab, false, false, false, false);
							return false;
						}
						return false;
					}
					else
					{
						if (info.Int == 65542)
						{
							base.CloseAllButCurrentTab();
							return false;
						}
						if (info.Int == 65543)
						{
							base.CloseLeftRight(true, -1);
							return false;
						}
						if (info.Int == 65544)
						{
							base.CloseLeftRight(false, -1);
							return false;
						}
						if (this.tabControl.IsValidIndex(info.Int))
						{
							QTabItem tabClosing = this.tabControl.Tabs[info.Int];
							this.tabManager.Close(tabClosing, false, false, false, false);
							return false;
						}
						return false;
					}
					break;
				case BarCommand.CloseAllButOne:
				case BarCommand.CloseAllButOneByID:
					if (info.Command == BarCommand.CloseAllButOneByID)
					{
						info.Tab = ((info.Int == -1) ? this.tabManager.ActiveTab : this.tabControl.GetTabFromID(info.Int));
						if (info.Tab == null)
						{
							return false;
						}
					}
					if (info.Tab != null && this.tabControl.Tabs.Contains(info.Tab))
					{
						QTabItem qtabItem = null;
						foreach (QTabItem qtabItem2 in this.tabControl.Tabs)
						{
							if (qtabItem2 != info.Tab)
							{
								if (qtabItem2 == this.tabManager.ActiveTab)
								{
									qtabItem = this.tabManager.ActiveTab;
								}
								else
								{
									this.tabManager.Close(qtabItem2, false, false, false, false);
								}
							}
						}
						if (qtabItem != null)
						{
							this.tabManager.Close(qtabItem, false, false, false, false);
						}
						info.ReturnBoolean = true;
						return false;
					}
					return false;
				default:
				{
					if (command != BarCommand.Group)
					{
						return false;
					}
					bool blockSelecting = info.Options.HasFlag(BarCommandOptions.NoActivate);
					bool fNewWindow = info.Options.HasFlag(BarCommandOptions.Window);
					if (!string.IsNullOrEmpty(info.Str))
					{
						this.OpenGroups(info.Str.AsArray<string>(), fNewWindow, blockSelecting, false, -1, false);
					}
					else
					{
						this.OpenGroups(info.Strs, fNewWindow, blockSelecting, false, -1, false);
					}
					if (!info.Options.HasFlag(BarCommandOptions.NoFocusView) && this.tabManager.IsActiveTabAvailable)
					{
						this.ActiveTab.View.Focus();
						return false;
					}
					return false;
				}
				}
				QTabItem tabFromIDOrDefault = this.tabControl.GetTabFromIDOrDefault(info.Int);
				if (tabFromIDOrDefault == null)
				{
					return false;
				}
				try
				{
					using (ShellItem shellItem5 = new ShellItem(info.IDL, false))
					{
						if (shellItem5.Available)
						{
							if (tabFromIDOrDefault == this.tabManager.ActiveTab)
							{
								this.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem5.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
							}
							else
							{
								tabFromIDOrDefault.NavigateTo(shellItem5, (BarCommandOptions)0);
								if (info.Bool)
								{
									tabFromIDOrDefault.Activate();
								}
							}
							info.ReturnBoolean = true;
						}
					}
					return false;
				}
				catch (Exception)
				{
					return false;
				}
				IL_656:
				QTabItem tabFromIDOrDefault2 = this.tabControl.GetTabFromIDOrDefault(info.Int);
				if (tabFromIDOrDefault2 != null)
				{
					this.tabManager.Close(tabFromIDOrDefault2, false, false, false, false);
				}
				info.ReturnInt32 = this.tabControl.TabCount;
			}
			else if (command != BarCommand.ReplaceByGroup)
			{
				if (command != BarCommand.FocusListView)
				{
					if (command - BarCommand.CreateNewFolder <= 1)
					{
						info.TargetView = this.TargetView;
						return this.explorerManager.InvokeCommand(info);
					}
				}
				else if (this.IsActiveTabAvailable)
				{
					this.ActiveTab.View.Focus();
				}
			}
			else if (!string.IsNullOrEmpty(info.Str))
			{
				this.OpenGroups(info.Str.AsArray<string>(), false, false, false, -1, true);
			}
			else
			{
				this.OpenGroups(info.Strs, false, false, false, -1, true);
			}
			return false;
		}

		void InvokeMenuCommand(ExplorerMenuCommand explorerMenuCommand)
		{
			if (this.tabManager.IsActiveTabAvailable)
			{
				this.ActiveTab.View.InvokeMenuCommand(explorerMenuCommand);
			}
		}

		internal override BuiltinButtonRefreshes MakeSyncFlagsFromMask(BuiltinButtonRefreshes mask)
		{
			BuiltinButtonRefreshes builtinButtonRefreshes = (BuiltinButtonRefreshes)0;
			int selectedIndex = this.tabControl.SelectedIndex;
			int tabCount = this.tabControl.TabCount;
			if ((this.navBtnsFlag & 1) != 0)
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.TravelBack;
			}
			if ((this.navBtnsFlag & 2) != 0)
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.TravelForward;
			}
			if (selectedIndex > 0)
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.CloseLeft;
			}
			if (tabCount - selectedIndex > 1)
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.CloseRight;
			}
			if (tabCount > 1)
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.CloseAllButActive;
			}
			if (!this.IsActiveTabAvailable || !this.ActiveTab.Locked)
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.CloseActive;
			}
			if (mask.HasFlag(BuiltinButtonRefreshes.CloseWindow))
			{
				if (Config.Bool(Scts.LockedTabLocksWindow))
				{
					if (!this.tabControl.Tabs.Exists((QTabItem t) => !t.Locked))
					{
						goto IL_C5;
					}
				}
				builtinButtonRefreshes |= BuiltinButtonRefreshes.CloseWindow;
			}
			IL_C5:
			if (this.explorerManager.IsTopMost)
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.Topmost;
			}
			if (mask.HasFlag(BuiltinButtonRefreshes.DisableGoUpOneLevel) && this.IsActiveTabAvailable && this.ActiveTab.CurrentIDL != null && this.ActiveTab.CurrentIDL.Length == 2)
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.DisableGoUpOneLevel;
			}
			return builtinButtonRefreshes;
		}

		public virtual void RefreshOptions()
		{
			base.SuspendLayout();
			this.tabControl.SuspendTabLayout(false);
			try
			{
				this.tabControl.RefreshOptions(false);
				foreach (QTabItem qtabItem in this.tabManager.Items)
				{
					((QTabItemWithView)qtabItem).View.OnSettingChanged();
				}
				this.addressBarContainer.Dock = this.AddressBarContainerDock;
				this.addressBarContainer.Visible = (this.addressBarContainer.Dock > DockStyle.None);
				if (this.addressBarContainer.Dock != DockStyle.None && !this.breadCrumbs.Initialized && this.IsActiveTabAvailable)
				{
					this.breadCrumbs.Initialize(this.ActiveTab.View.ItemIDList, this.ActiveTab.ImageKey);
					this.ActiveTab.View.ClearFilter();
					this.filterBox.SetSearchLocation(this.ActiveTab.Text);
					this.filterBox.RefreshText(null);
				}
				this.UpdateNavigationControl(true);
				this.controlContainer.Dock = this.ControlContainerDock;
				this.controlContainer.Visible = !this.GetObjectForExtraViewBar<bool>(Config.Bool(Scts.ExtraViewNoTab2nd), Config.Bool(Scts.ExtraViewNoTab3rd));
				foreach (QTabItem qtabItem2 in this.tabControl.Tabs)
				{
					if (qtabItem2.Group != null)
					{
						GroupItemInfo group = null;
						GroupManager.TryGet(qtabItem2.Group.Name, out group);
						qtabItem2.Group = group;
					}
				}
				this.Refresh();
			}
			finally
			{
				this.tabControl.ResumeTabLayout();
				base.ResumeLayout(true);
				if (this.IsActiveTabAvailable)
				{
					this.tabControl.EnsureVisible(this.ActiveTab);
				}
			}
		}

		internal override void RefreshThemeColors()
		{
			BreadcrumbsAddressBar breadcrumbsAddressBar = this.breadCrumbs;
			if (breadcrumbsAddressBar != null)
			{
				breadcrumbsAddressBar.RefreshThemeColors();
			}
			FilterBox filterBox = this.filterBox;
			if (filterBox != null)
			{
				filterBox.RefreshThemeColors();
			}
			base.RefreshThemeColors();
			CustomViewBase activeView = this.ActiveView;
			if (activeView == null)
			{
				return;
			}
			activeView.RefreshBorders();
		}

		public void ResetSize(int size)
		{
			this.prefSize = size;
			this.fNowResizing = true;
			base.RefreshRebar();
			Application.DoEvents();
			base.RefreshRebar();
		}

		public int RestoreWidth { get; set; }

		internal virtual CommandControl CommandControl
		{
			get
			{
				return null;
			}
		}

		internal virtual void ShowVerticalCommandBar()
		{
		}

		internal virtual void HideVerticalCommandBar()
		{
		}

		public bool HitTest(Point pnt)
		{
			return !this.splitContainer.Panel1Collapsed && this.splitContainer.RectangleToScreen(this.splitContainer.Panel1.Bounds).Contains(pnt);
		}

		protected int CommandBarWidth
		{
			get
			{
				try
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
					{
						if (registryKey != null)
						{
							return RegistryUtil.GetValueSafe<int>(registryKey, "CommandBarWidthVertInExtraViewBar", 0);
						}
					}
				}
				catch
				{
				}
				return 0;
			}
			set
			{
				try
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
					{
						if (registryKey != null)
						{
							registryKey.SetValue("CommandBarWidthVertInExtraViewBar", value);
						}
					}
				}
				catch
				{
				}
			}
		}

		public bool HasFocus
		{
			get
			{
				return base.ContainsFocus || (this.IsActiveTabAvailable && this.ActiveTab.View.Focused);
			}
		}

		public bool MouseCursorIsOnFolderBand()
		{
			return this.IsActiveTabAvailable && WindowUtil.mouseCursorIsInFolderBandCore(this.ActiveTab.View.ShellTabWindowHandle, this.ActiveTab.View.ListViewHandle);
		}

		internal virtual bool NowRestoringWindow
		{
			get
			{
				return InstanceManager.NowRestoringWindow2nd;
			}
			set
			{
				InstanceManager.NowRestoringWindow2nd = value;
			}
		}

		internal Rectangle ViewBarBounds
		{
			get
			{
				return base.RectangleToScreen(this.splitContainer.Panel2.Bounds);
			}
		}

		protected IntPtr BaseBarWnd
		{
			get
			{
				return PInvoke.GetWindowLongPtr(this.hwndRebar, GWL.HWNDPARENT);
			}
		}

		protected Rectangle BaseBarBounds
		{
			get
			{
				return PInvoke.GetWindowRect(this.BaseBarWnd);
			}
		}

		internal virtual int BaseBarSize
		{
			get
			{
				return this.BaseBarBounds.Height;
			}
			set
			{
				this.BaseBarPreferredSize = value;
				PInvoke.SetWindowPos(this.BaseBarWnd, IntPtr.Zero, 0, 0, this.BaseBarBounds.Width, value, SWP.NOMOVE | SWP.NOZORDER | SWP.NOACTIVATE);
				PInvoke.SendMessage(this.BaseBarWnd, 561, 0, 0);
				PInvoke.SendMessage(this.BaseBarWnd, 562, 0, 0);
			}
		}

		internal int BaseBarPreferredSize { get; set; }

		public IntPtr ViewContainerHWnd
		{
			get
			{
				return this.viewContainer.Handle;
			}
		}

		protected virtual void OnBaseBarBorderDoubleClick(int hittest)
		{
			if (hittest == 12)
			{
				this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.SetExtraviewSize)
				{
					Ints = new int[]
					{
						50,
						1,
						1
					}
				});
			}
		}

		[Conditional("DEBUG")]
		public void DebugButtonPressed()
		{
		}

		[ComRegisterFunction]
		static void Register(Type t)
		{
			string str = t.GUID.ToString("B");
			string value = QEnvironment.IsJapanese ? "エクストラ ビュー (下)" : "Extra View (bottom)";
			string value2 = QEnvironment.IsJapanese ? "下にさらにビューを追加します。" : "Extra View (bottom)";
			using (RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey("CLSID\\" + str))
			{
				registryKey.SetValue(null, value);
				registryKey.SetValue("MenuText", value);
				registryKey.SetValue("HelpText", value2);
				registryKey.CreateSubKey("Implemented Categories\\{00021494-0000-0000-C000-000000000046}");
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

		Panel viewContainer;

		Panel controlContainer;

		SplitContainer addressBarContainer;

		protected SplitContainer splitContainer;

		BreadcrumbsAddressBar breadCrumbs;

		FilterBox filterBox;

		WindowSubclass rebarWindowSubclass;

		WindowSubclass baseBarWindowSubclass;

		const int VIEW_MIN_HEIGHT = 64;

		bool fNowResizing;

		int prefSize;

		bool fFirstNavigationComplete;

		ExtraViewEventProxy eventProxy;

		bool UserResizing;

		sealed class TabManagerSecond : TabManagerBase
		{
			public TabManagerSecond(QSecondViewBar secondBar) : base(secondBar.tabControl)
			{
				this.secondBar = secondBar;
			}

			public override QTabItem Open(ShellItem shellItem, int insertPos = -1)
			{
				if (this.NoTab && base.IsActiveTabAvailable)
				{
					this.ActiveTab.NavigateTo(shellItem, (BarCommandOptions)0);
					return this.ActiveTab;
				}
				QTabItemWithView qtabItemWithView = new QTabItemWithView(this.secondBar, shellItem);
				if (insertPos < 0)
				{
					this.Add(qtabItemWithView);
				}
				else
				{
					if (insertPos > this.tabControl.TabCount)
					{
						insertPos = this.tabControl.TabCount;
					}
					this.tabControl.Tabs.Insert(insertPos, qtabItemWithView);
				}
				RecentTabManager.AddOnOpen(new LogData[]
				{
					new LogData(shellItem.IDL, shellItem.Path)
				}, this.TargetView);
				return qtabItemWithView;
			}

			public override void OpenWindow(ShellItem shellItem)
			{
				this.secondBar.InvokeCommand(new CommandInfo(BarCommand.NewWindow, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
			}

			public override void Add(QTabItem tab)
			{
				if (this.NoTab && base.IsActiveTabAvailable)
				{
					if (tab.AssociatedView == null)
					{
						return;
					}
					using (ShellItem shellItem = tab.AssociatedView.ShellItem)
					{
						this.ActiveTab.NavigateTo(shellItem, (BarCommandOptions)0);
						return;
					}
				}
				base.AddCore(tab);
			}

			public override void Insert(int index, QTabItem tab)
			{
				if (this.NoTab && base.IsActiveTabAvailable && tab.AssociatedView != null)
				{
					this.Add(tab);
					return;
				}
				if (index < 0 || this.tabControl.TabCount < index)
				{
					base.AddCore(tab);
					return;
				}
				this.tabControl.Tabs.Insert(index, tab);
			}

			public override bool Close(QTabItem tabClosing, bool fIgnoreLock = false, bool fNoSaveSync = false, bool fNoAddToStack = false, bool fNoCloseLast = false)
			{
				if (this.NoTab || tabClosing == null || (!fIgnoreLock && tabClosing.Locked) || (fNoCloseLast && this.tabControl.TabCount == 1) || (tabClosing.IsDefault && this.tabControl.TabCount == 1 && this.secondBar.NoCloseDefaultTab()))
				{
					return false;
				}
				int num = this.tabControl.Tabs.IndexOf(tabClosing);
				if (num == -1)
				{
					return false;
				}
				bool flag = tabClosing == this.ActiveTab;
				bool flag2 = flag && tabClosing.AssociatedView.Focused;
				bool isDefault = tabClosing.IsDefault;
				this.tabControl.Tabs.Remove(tabClosing);
				tabClosing.OnClose();
				if (!fNoAddToStack)
				{
					this.stckClosedTabs.Push(Tuple.Create<QTabItem[], int>(tabClosing.AsArray<QTabItem>(), flag ? 0 : -1));
				}
				if (flag)
				{
					this.ActiveTab = null;
					if (this.tabControl.TabCount > 0)
					{
						this.tabControl.SelectTab(base.GetNextTab(num));
						if (flag2 && base.IsActiveTabAvailable)
						{
							this.ActiveTab.AssociatedView.Focus();
						}
					}
					else if (Config.Bool(this.secondBar.GetObjectForExtraViewBar<BitVectorArray.Section>(Scts.ExtraViewDefaultTabOnClose2nd, Scts.ExtraViewDefaultTabOnClose3rd)) && !isDefault)
					{
						using (ShellItem shellItem = this.secondBar.CreateDefaultLocation())
						{
							if (shellItem.Available)
							{
								bool value = Config.Bool(Scts.ActivateNewTab);
								Config.Set(Scts.ActivateNewTab, true);
								base.OpenNewTab(shellItem, false, true, -1, null);
								Config.Set(Scts.ActivateNewTab, value);
								if (this.secondBar.IsActiveTabAvailable)
								{
									this.secondBar.ActiveTab.IsDefault = true;
								}
							}
						}
					}
				}
				return true;
			}

			public override QTabItem Clone(QTabItem tab, byte[] idl = null, bool fSelect = true, int insertPos = -1)
			{
				QTabItem result;
				using (ShellItem shellItem = new ShellItem(idl, true))
				{
					if (shellItem.Available && shellItem.IsDeadLink(IntPtr.Zero, ResolveOption.Silent))
					{
						result = null;
					}
					else
					{
						QTabItemWithView qtabItemWithView = (QTabItemWithView)((QTabItemWithView)tab).Duplicate(false);
						if (fSelect && this.secondBar.CanNotActivateAnotherTab)
						{
							if (shellItem.Available)
							{
								this.OpenWindow(shellItem);
							}
							else
							{
								using (ShellItem shellItem2 = new ShellItem(qtabItemWithView.CurrentIDL, false))
								{
									this.OpenWindow(shellItem2);
								}
							}
							result = null;
						}
						else
						{
							if (-1 < insertPos && insertPos < this.tabControl.TabCount + 1)
							{
								this.Insert(insertPos, qtabItemWithView);
							}
							else if (insertPos == -2)
							{
								if (this.tabControl.SelectedIndex != -1)
								{
									this.Insert(this.tabControl.SelectedIndex, qtabItemWithView);
								}
								else
								{
									this.Add(qtabItemWithView);
								}
							}
							else
							{
								this.Add(qtabItemWithView);
							}
							if (shellItem.Available && shellItem.IsFolder)
							{
								qtabItemWithView.PendingIDListOnClone = shellItem;
								RecentTabManager.AddOnOpen(new LogData[]
								{
									new LogData(shellItem.IDL)
								}, this.TargetView);
								qtabItemWithView.View.BrowserControl.CreateControl();
							}
							if (fSelect)
							{
								this.tabControl.SelectTab(qtabItemWithView);
							}
							else
							{
								this.tabControl.Refresh();
							}
							result = qtabItemWithView;
						}
					}
				}
				return result;
			}

			public override QTabItem ActiveTab
			{
				get
				{
					return this.tabControl.SelectedTab;
				}
				set
				{
					this.tabControl.SelectedIndex = this.tabControl.Tabs.IndexOf(value);
				}
			}

			protected override TargetView TargetView
			{
				get
				{
					return this.secondBar.TargetView;
				}
			}

			protected override IntPtr DialogParentWindow
			{
				get
				{
					return this.secondBar.hwndExplorer;
				}
			}

			public override ShellItem CreateDefaultLocation()
			{
				return this.secondBar.CreateDefaultLocation();
			}

			bool NoTab
			{
				get
				{
					return this.secondBar.GetObjectForExtraViewBar<bool>(Config.Bool(Scts.ExtraViewNoTab2nd), Config.Bool(Scts.ExtraViewNoTab3rd));
				}
			}

			QSecondViewBar secondBar;
		}
	}
}
