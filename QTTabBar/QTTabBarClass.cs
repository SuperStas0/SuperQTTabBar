using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using QTPlugin;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("d2bf470e-ed1c-487f-a333-2bd8835eb6ce")]
	public class QTTabBarClass : TabBarBase
	{
		public QTTabBarClass()
		{
			Initializer.DoIt();
			this.InitializeComponent();
			this.tabManager = new QTTabBarClass.TabManagerFirst(this);
			this.CurrentTab.IncrementActivationSequence();
		}

		void InitializeComponent()
		{
			this.components = new Container();
			this.buttonNavHistoryMenu = new ToolStripDropDownButtonSB();
			this.tabControl = new QTabControl(this, false);
			if (QTTabBarClass.tabToReparentingNewWindow != null)
			{
				this.CurrentTab = QTTabBarClass.tabToReparentingNewWindow;
				this.CurrentTab.ResetOwner(this.tabControl, false);
			}
			else
			{
				this.CurrentTab = new QTabItem(string.Empty, this.tabControl);
			}
			this.CurrentTab.Fixed = true;
			base.InitializeContextMenus();
			base.SuspendLayout();
			this.tabControl.SuspendTabLayout(false);
			bool flag = Config.Positive(Scts.ShowNavigationButtons);
			if (flag)
			{
				base.InitializeNavButtons(false, Config.Get(Scts.ShowNavigationButtons), false);
			}
			this.buttonNavHistoryMenu.AutoSize = false;
			this.buttonNavHistoryMenu.DisplayStyle = ToolStripItemDisplayStyle.None;
			this.buttonNavHistoryMenu.Enabled = false;
			this.buttonNavHistoryMenu.Size = new Size(13, 21);
			this.buttonNavHistoryMenu.ToolTipText = StringResources.ButtonBar.Tooltip[2];
			this.buttonNavHistoryMenu.DropDown = new DropDownMenuBase(this.components, true, true, true);
			this.buttonNavHistoryMenu.DropDown.ItemClicked += base.travelLogDropDown_ItemClicked;
			this.buttonNavHistoryMenu.DropDownOpening += base.travelLogDropDownItem_DropDownOpening;
			this.buttonNavHistoryMenu.DropDown.ImageList = Graphic.ImageList;
			this.tabControl.Tabs.Add(this.CurrentTab);
			this.tabControl.Dock = DockStyle.Fill;
			this.tabControl.ContextMenuStrip = this.contextMenuTab;
			this.tabControl.RefreshOptions(true);
			this.tabControl.RowCountChanged += this.tabControl1_RowCountChanged;
			this.tabControl.Deselecting += this.tabControl_Deselecting;
			this.tabControl.Selecting += this.tabControl_Selecting;
			this.tabControl.SelectedIndexChanged += this.tabControl_SelectedIndexChanged;
			this.tabControl.GotFocus += base.Controls_GotFocus;
			this.tabControl.MouseEnter += base.tabControl_MouseEnter;
			this.tabControl.MouseLeave += base.tabControl_MouseLeave;
			this.tabControl.MouseClick += this.tabControl_MouseClick;
			this.tabControl.MouseDoubleClick += this.tabControl_MouseDoubleClick;
			this.tabControl.ItemDrag += this.tabControl_ItemDrag;
			this.tabControl.PointedTabChanged += base.tabControl_PointedTabChanged;
			this.tabControl.TabCountChanged += this.tabControl_TabCountChanged;
			this.tabControl.MultipleTabCountChanged += this.tabControl_MultipleTabCountChanged;
			this.tabControl.CloseButtonClicked += this.tabControl_CloseButtonClicked;
			this.tabControl.TabIconMouseDown += this.tabControl_TabIconMouseDown;
			this.tabControl.QueryContinueDrag += this.tabControl_QueryContinueDrag;
			this.tabControl.GiveFeedback += this.tabControl_GiveFeedback;
			this.tabControl.TabLayoutChanged += this.tabControl_TabLayoutChanged;
			this.tabControl.PlusButtonClicked += base.tabControl_PlusButtonClicked;
			this.tabControl.PlusButtonTooltipRequired += base.tabControl_PlusButtonTooltipRequired;
			base.Controls.Add(this.tabControl);
			if (flag)
			{
				base.Controls.Add(this.toolStrip);
			}
			int height = this.CalcBandHeight(1);
			base.MinSize = new Size(16, height);
			base.MaxSize = new Size(base.MaxSize.Width, height);
			base.Height = height;
			base.Padding = (this.IsBottomBar ? Padding.Empty : Config.TabBarPadding);
			this.Font = Graphic.CreateDefaultFont();
			if (QEnvironment.LaterThan7)
			{
				this.RefreshThemeColors();
			}
			base.MouseDoubleClick += this.QTTabBarClass_MouseDoubleClick;
			if (flag)
			{
				this.toolStrip.ResumeLayout(false);
				this.toolStrip.PerformLayout();
			}
			base.ResumeLayout(false);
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
					using (ShellItem shellItem = new ShellItem(explorerOpenerData.IDLs[explorerOpenerData.ActiveIndex], false))
					{
						this.CurrentTab.InitializeStartTab(shellItem.IDL, shellItem.Path, false);
					}
					int num = 0;
					for (int i = 1; i < explorerOpenerData.IDLs.Count; i++)
					{
						using (ShellItem shellItem2 = new ShellItem(explorerOpenerData.IDLs[i], false))
						{
							int insertPos;
							if (num++ < explorerOpenerData.ActiveIndex)
							{
								insertPos = this.tabControl.SelectedIndex;
							}
							else
							{
								insertPos = this.tabControl.TabCount;
							}
							this.tabManager.OpenNewTab(shellItem2, true, false, insertPos, null);
						}
					}
				}
				if (explorerOpenerData.Groups != null)
				{
					GroupItemInfo groupItemInfo = explorerOpenerData.Groups[explorerOpenerData.ActiveGroupIndex];
					if (groupItemInfo.Items.Count > 0)
					{
						int activeGroupItemIndex = explorerOpenerData.ActiveGroupItemIndex;
						if (explorerOpenerData.IDLs == null)
						{
							using (ShellItem shellItem3 = new ShellItem(groupItemInfo.Items[activeGroupItemIndex], false))
							{
								if (shellItem3.Available)
								{
									this.CurrentTab.InitializeStartTab(groupItemInfo.Items[activeGroupItemIndex], groupItemInfo.EnsurePath(activeGroupItemIndex), groupItemInfo.ItemIsLocked(activeGroupItemIndex));
									this.CurrentTab.Group = groupItemInfo;
								}
							}
						}
						this.openingGrps = (from g in explorerOpenerData.Groups
						select g.Name).ToArray<string>();
						this.OpenGroupsStartUp(explorerOpenerData.Groups, explorerOpenerData.ActiveGroupIndex, activeGroupItemIndex, explorerOpenerData.IDLs != null);
					}
				}
			}
		}

		void RestoreTabsOnStartup()
		{
			if (InstanceManager.NowRestoringWindow)
			{
				this.tabManager.RestoreTabsOnStartUp();
			}
		}

		void AddStartUpTabs()
		{
			try
			{
				if (!InstanceManager.NowRestoringWindow)
				{
					if (!Config.Bool(Scts.RestoreAlways) && InstanceManager.Count(Toolbar.TabBar) != 1)
					{
						this.fStartUpsSkipped = true;
					}
					else
					{
						IShellFolder shellFolder = null;
						try
						{
							if (Config.Bool(Scts.RestoreTabs))
							{
								int num;
								List<RestorationData> list = RestorationData.Get(true, out num, TargetView.Default);
								if (list.Count > 0)
								{
									int value = Config.Get(Scts.NewTabLocation);
									Config.Set(Scts.NewTabLocation, 0);
									try
									{
										PInvoke.SHGetDesktopFolder(out shellFolder);
										if (Config.Bool(Scts.RestoreLockedTabs))
										{
											using (List<RestorationData>.Enumerator enumerator = list.GetEnumerator())
											{
												while (enumerator.MoveNext())
												{
													RestorationData restorationData = enumerator.Current;
													bool flag = false;
													foreach (QTabItem qtabItem in this.tabControl.Tabs)
													{
														if (ShellMethods.CompareIDs(qtabItem.CurrentIDL, restorationData.IDL, shellFolder) == 0)
														{
															flag = true;
															qtabItem.Locked = true;
															qtabItem.IsRestored = true;
															if (qtabItem == this.CurrentTab)
															{
																while (this.tabControl.SelectedIndex < this.tabControl.TabCount - 1)
																{
																	this.tabControl.Tabs.Swap(this.tabControl.SelectedIndex, this.tabControl.SelectedIndex + 1);
																}
																break;
															}
															break;
														}
													}
													if (!flag)
													{
														using (ShellItem shellItem = new ShellItem(restorationData.IDL, false))
														{
															if (shellItem.Available)
															{
																QTabItem qtabItem2 = this.tabManager.Open(shellItem, -1);
																qtabItem2.Locked = true;
																qtabItem2.IsRestored = true;
															}
														}
													}
												}
												goto IL_2F9;
											}
										}
										foreach (RestorationData restorationData2 in list)
										{
											bool flag2 = false;
											foreach (QTabItem qtabItem3 in this.tabControl.Tabs)
											{
												if (ShellMethods.CompareIDs(qtabItem3.CurrentIDL, restorationData2.IDL, shellFolder) == 0)
												{
													flag2 = true;
													if (restorationData2.Locked)
													{
														qtabItem3.Locked = true;
													}
													qtabItem3.IsRestored = true;
													if (qtabItem3 == this.CurrentTab)
													{
														while (this.tabControl.SelectedIndex < this.tabControl.TabCount - 1)
														{
															this.tabControl.Tabs.Swap(this.tabControl.SelectedIndex, this.tabControl.SelectedIndex + 1);
														}
														break;
													}
													break;
												}
											}
											if (!flag2)
											{
												using (ShellItem shellItem2 = new ShellItem(restorationData2.IDL, false))
												{
													if (shellItem2.Available)
													{
														QTabItem qtabItem4 = this.tabManager.Open(shellItem2, -1);
														qtabItem4.Locked = restorationData2.Locked;
														qtabItem4.IsRestored = true;
													}
												}
											}
										}
									}
									finally
									{
										Config.Set(Scts.NewTabLocation, value);
									}
								}
							}
							IL_2F9:
							if (GroupManager.StartUpExists)
							{
								bool flag3 = Config.Bool(Scts.NoSameTab);
								List<string> list2 = (this.openingGrps == null) ? new List<string>() : new List<string>(this.openingGrps);
								List<LogData> list3 = new List<LogData>();
								if (shellFolder == null)
								{
									PInvoke.SHGetDesktopFolder(out shellFolder);
								}
								foreach (GroupItemInfo groupItemInfo in GroupManager.StartUpGroups)
								{
									if (!list2.Contains(groupItemInfo.Name))
									{
										for (int i = 0; i < groupItemInfo.Items.Count; i++)
										{
											byte[] idl = groupItemInfo.Items[i];
											QTabItem qtabItem5;
											if (flag3 && this.tabManager.TabExists(idl, shellFolder, out qtabItem5))
											{
												this.BringStartUpToEdge(qtabItem5);
												qtabItem5.UnderLine = (Config.Get(Scts.GroupStartUpIndicator) == 0);
												qtabItem5.Italic = (Config.Get(Scts.GroupStartUpIndicator) == 1);
												qtabItem5.Group = groupItemInfo;
												if (groupItemInfo.ItemIsLocked(i))
												{
													qtabItem5.Locked = true;
												}
											}
											else
											{
												using (ShellItem shellItem3 = new ShellItem(idl, false))
												{
													if (shellItem3.Available)
													{
														QTabItem qtabItem6 = new QTabItem(PathString.MakeDisplayText(shellItem3.Path, shellItem3.IDL, 64, true), this.tabControl);
														qtabItem6.NavigatedTo(shellItem3.Path, shellItem3.IDL);
														qtabItem6.ToolTipText = PathString.MakeTooltipText(shellItem3.Path, shellItem3.IDL);
														qtabItem6.UnderLine = (Config.Get(Scts.GroupStartUpIndicator) == 0);
														qtabItem6.Italic = (Config.Get(Scts.GroupStartUpIndicator) == 1);
														qtabItem6.Group = groupItemInfo;
														if (groupItemInfo.ItemIsLocked(i))
														{
															qtabItem6.Locked = true;
														}
														if (Config.Get(Scts.GroupStartUpTabLocation) == 0)
														{
															this.tabControl.Tabs.Add(qtabItem6);
														}
														else
														{
															bool flag4 = false;
															for (int j = 0; j < this.tabControl.TabCount; j++)
															{
																if (!this.tabControl.Tabs[j].IsStartUp)
																{
																	this.tabManager.Insert(j, qtabItem6);
																	flag4 = true;
																	break;
																}
															}
															if (!flag4)
															{
																this.tabControl.Tabs.Add(qtabItem6);
															}
														}
														list3.Add(new LogData(shellItem3.IDL, shellItem3.Path));
													}
												}
											}
										}
									}
								}
								RecentTabManager.AddOnOpen(list3, TargetView.Default);
							}
						}
						finally
						{
							if (shellFolder != null)
							{
								Marshal.ReleaseComObject(shellFolder);
							}
						}
					}
				}
			}
			finally
			{
				this.fProcessingStartups = false;
			}
		}

		void ActivateEvents(bool fActive)
		{
			if (fActive)
			{
				if (!this.fEventsActivated)
				{
					this.explorerManager.ExplorerMessageCaptured += this.explorerListener_MessageCaptured;
					this.explorerManager.ShellTabMessageCaptured += this.shellTabWindowListener_MessageCaptured;
					this.explorerManager.KeyDown += this.explorerManager_KeyDown;
					this.explorerManager.KeyUp += this.explorerManager_KeyUp;
					this.explorerManager.MouseHookProc += this.explorerManager_MouseHookProc;
					this.explorerManager.CloseMessagePosted += this.explorerManager_CloseMessagePosted;
					this.explorerManager.NavigateComplete += this.explorerManager_NavigateComplete2;
					this.explorerManager.NavigateError += this.explorerManager_NavigateError;
					this.explorerManager.ExplorerManagerEvent += this.explorerManager_ExplorerManagerEvent;
					this.fEventsActivated = true;
				}
				if (this.travelToolbarWindowSubclass != null)
				{
					this.travelToolbarWindowSubclass.Disabled = false;
				}
				if (this.upButtonWindowSubclass != null)
				{
					this.upButtonWindowSubclass.Disabled = false;
				}
				if (this.baseBarWindowSubclass != null)
				{
					this.baseBarWindowSubclass.Disabled = false;
				}
				if (this.rebarWindowSubclass != null)
				{
					this.rebarWindowSubclass.Disabled = false;
					return;
				}
			}
			else
			{
				if (this.fEventsActivated)
				{
					this.explorerManager.ExplorerMessageCaptured -= this.explorerListener_MessageCaptured;
					this.explorerManager.ShellTabMessageCaptured -= this.shellTabWindowListener_MessageCaptured;
					this.explorerManager.KeyDown -= this.explorerManager_KeyDown;
					this.explorerManager.KeyUp -= this.explorerManager_KeyUp;
					this.explorerManager.MouseHookProc -= this.explorerManager_MouseHookProc;
					this.explorerManager.CloseMessagePosted -= this.explorerManager_CloseMessagePosted;
					this.explorerManager.NavigateComplete -= this.explorerManager_NavigateComplete2;
					this.explorerManager.NavigateError -= this.explorerManager_NavigateError;
					this.explorerManager.ExplorerManagerEvent -= this.explorerManager_ExplorerManagerEvent;
					this.fEventsActivated = false;
				}
				if (this.travelToolbarWindowSubclass != null)
				{
					this.travelToolbarWindowSubclass.Disabled = true;
				}
				if (this.upButtonWindowSubclass != null)
				{
					this.upButtonWindowSubclass.Disabled = true;
				}
				if (this.baseBarWindowSubclass != null)
				{
					this.baseBarWindowSubclass.Disabled = true;
				}
				if (this.rebarWindowSubclass != null)
				{
					this.rebarWindowSubclass.Disabled = true;
				}
			}
		}

		internal override CustomViewBase ActiveView
		{
			get
			{
				return this.explorerManager.View;
			}
		}

		protected override void OnExplorerAttached()
		{
			try
			{
				this.explorerManager = InstanceManager.Register(this, this.bandObjectSite);
				if (!this.IsBottomBar)
				{
					this.explorerManager.Initialize(this.hwndRebar);
				}
				this.shellBrowser = this.explorerManager.ShellBrowser;
				this.ActivateEvents(true);
				this.InstallHooks();
				this.ProcessStartups();
				this.RestoreTabsOnStartup();
				base.OnExplorerAttached();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public override int ShowDW(bool fShow)
		{
			try
			{
				bool flag = false;
				if (fShow ^ this.fShownDW)
				{
					if (this.IsBottomBar)
					{
						bool flag2 = false;
						if (Config.Bool(Scts.BottomTabBarEnabled) ^ fShow)
						{
							Config.Set(Scts.BottomTabBarEnabled, fShow);
							flag2 = true;
							if (!this.explorerManager.NowTogglingTabBar)
							{
								flag = true;
							}
						}
						if (fShow)
						{
							Config.Set(Scts.ExtraViewVisibleMode2nd, 0);
							flag2 = true;
						}
						if (flag2)
						{
							Config.Sync();
						}
					}
					else
					{
						if (fShow)
						{
							Config.Set(Scts.BottomTabBarEnabled, false);
							Config.Sync();
						}
						if ((ExplorerManager.TabBarEnabled ^ fShow) && !this.explorerManager.NowTogglingTabBar)
						{
							flag = true;
						}
					}
					if (fShow)
					{
						this.explorerManager.Toolbars.TabBarHandle = base.Handle;
						ExplorerManager.TabBarEnabled = true;
						if (!this.fFirstNavigationCompleted)
						{
							if (this.explorerManager.ExplorerIsComplete)
							{
								this.HideOtherTabBar();
								this.explorerManager.InitializeNavigationStatus(true);
								this.tabControl.Refresh();
								if (base.Shrunken && !this.IsBottomBar)
								{
									this.explorerManager.ExpandToolbar(Toolbar.TabBar);
								}
							}
							else if (this.IsBottomBar)
							{
								if (Config.Bool(Scts.AutoHideBottomTabBar))
								{
									this.explorerManager.ShrinkBottomTabBarAuto();
								}
							}
							else if (Config.Bool(Scts.AutoHideTabBar))
							{
								this.explorerManager.ShrinkToolbar(Toolbar.TabBar);
							}
							if (this.explorerManager.PendingFoldersDefault != null)
							{
								foreach (ItemIDList itemIDList in this.explorerManager.PendingFoldersDefault)
								{
									using (ShellItem shellItem = new ShellItem(itemIDList, false))
									{
										this.tabManager.Open(shellItem, -1);
									}
								}
								this.explorerManager.PendingFoldersDefault = null;
							}
							this.explorerManager.PendingFoldersDefaultProcessed = true;
							if (this.explorerManager.PendingGroupsDefault != null)
							{
								this.OpenGroups(this.explorerManager.PendingGroupsDefault, false, true, false, -1, false);
								this.explorerManager.PendingGroupsDefault = null;
							}
						}
						else
						{
							this.ActivateEvents(true);
							this.HideOtherTabBar();
							this.explorerManager.InitializeNavigationStatus(true);
							if (base.Shrunken)
							{
								this.explorerManager.ExpandToolbar(this.IsBottomBar ? Toolbar.BottomTabBar : Toolbar.TabBar);
							}
						}
					}
					else
					{
						this.ActivateEvents(false);
						bool isBottomBar = this.IsBottomBar;
						if (!this.explorerManager.NowTogglingTabBar)
						{
							this.explorerManager.Toolbars.TabBarHandle = IntPtr.Zero;
							ExplorerManager.TabBarEnabled = false;
						}
					}
					if (flag)
					{
						this.explorerManager.OnTabBarEnabledChanged();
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
			this.fClosingDW = true;
			try
			{
				InstanceManager.Unregister(this, this.hwndExplorer);
				if (this.travelToolbarWindowSubclass != null)
				{
					this.travelToolbarWindowSubclass.ReleaseHandle();
					this.travelToolbarWindowSubclass = null;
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
				if (this.upButtonWindowSubclass != null)
				{
					this.upButtonWindowSubclass.ReleaseHandle();
					this.upButtonWindowSubclass = null;
				}
				if (this.qdropTarget != null)
				{
					this.qdropTarget.Dispose();
					this.qdropTarget = null;
				}
				if (this.iconCache != null)
				{
					this.iconCache.Dispose();
					this.iconCache = null;
				}
				this.shellBrowser = null;
				if (this.explorerManager.Toolbars.TabBar == this)
				{
					this.explorerManager.Toolbars.TabBar = null;
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return base.CloseDW(dwReserved);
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
						Point screenLocation = MCR.GET_POINT_LPARAM(m.LParam);
						if (screenLocation.X == -1 && screenLocation.Y == -1)
						{
							Rectangle windowRect = PInvoke.GetWindowRect(m.HWnd);
							screenLocation = new Point(windowRect.Right - 4, windowRect.Bottom - 4);
						}
						this.contextMenuBar.Show(screenLocation);
						return;
					}
				}
				else if (this.IsBottomBar)
				{
					WINDOWPOS* ptr = (WINDOWPOS*)((void*)m.LParam);
					int num = ptr->x - 2;
					ptr->x = 2;
					ptr->cx += num;
				}
			}
			else
			{
				if (msg == 522)
				{
					MOUSEHOOKSTRUCTEX* ptr2 = stackalloc MOUSEHOOKSTRUCTEX[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(MOUSEHOOKSTRUCTEX))];
					ptr2->mouseData = (int)((long)m.WParam & (long)((ulong)-65536));
					ptr2->mhs.pt = new POINT(MCR.GET_POINT_LPARAM(m.LParam));
					ptr2->mhs.hwnd = m.HWnd;
					ptr2->mhs.wHitTestCode = 1U;
					this.HandleMOUSEWHEEL((IntPtr)((void*)ptr2));
					m.Result = IntPtr.Zero;
					return;
				}
				switch (msg)
				{
				case 32768:
				{
					bool flag = m.WParam != IntPtr.Zero;
					bool flag2 = m.LParam != IntPtr.Zero;
					foreach (QTabItem qtabItem in this.tabControl.Tabs)
					{
						if ((!flag || qtabItem.Locked) && !ShellMethods.IsIDLNullOrEmpty(qtabItem.CurrentLogData.IDL))
						{
							if (flag2)
							{
								qtabItem.CurrentLogData.Active = (qtabItem == this.CurrentTab);
							}
							QTTabBarClass.lstEndSession.Add(qtabItem.CurrentLogData);
							QTTabBarClass.lstEndSessionLocked.Add(qtabItem.Locked);
							QTTabBarClass.lstEndSessionGroups.Add(qtabItem.Group);
						}
					}
					return;
				}
				case 32769:
				case 32771:
					break;
				case 32770:
				{
					int num2 = (int)((long)m.WParam);
					if (-1 < num2 && num2 < this.tabControl.TabCount)
					{
						this.tabControl.SelectedIndex = num2;
					}
					return;
				}
				case 32772:
					this.tabControl.SetPseudoHotIndex(-1);
					this.tabControl.Refresh();
					return;
				default:
					if (msg == 48649)
					{
						this.OnSkinChanged(m.WParam == (IntPtr)1);
					}
					break;
				}
			}
			base.WndProc(ref m);
		}

		internal override TargetView TargetView
		{
			get
			{
				return TargetView.Default;
			}
		}

		internal override SubFolderTipSource BarTipSource
		{
			get
			{
				return SubFolderTipSource.TabBar;
			}
		}

		internal override SubFolderTipSource TabTipSource
		{
			get
			{
				return SubFolderTipSource.Tab;
			}
		}

		internal override CustomViewBase GetViewFromTab(QTabItem tab)
		{
			if (this.tabManager.ActiveTab == tab)
			{
				return this.explorerManager.View;
			}
			return null;
		}

		internal override QTabItem ActiveTabBase
		{
			get
			{
				return this.CurrentTab;
			}
		}

		protected override void OnDpiChanged(int oldDpi, int newDpi)
		{
			this.SetBarRows(this.tabControl.RowCount, this.tabControl.RowCount);
		}

		public override Color BackColor
		{
			get
			{
				if (Config.Bool(Scts.RebarBackgroundColor))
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

		void InstallHooks()
		{
			if (this.fHookInstalled)
			{
				return;
			}
			this.fHookInstalled = true;
			this.hwndTravelToolbar = WindowUtil.GetTravelToolbar(this.hwndExplorer);
			if (this.hwndTravelToolbar != IntPtr.Zero)
			{
				this.travelToolbarWindowSubclass = new WindowSubclass(this.hwndTravelToolbar, new WindowSubclass.SubclassingProcedure(this.travelToolbarSubclassProc));
			}
			if (QEnvironment.IsWindows8)
			{
				this.hwndUpButtonToolbar = WindowUtil.GetUpButtonToolbar(this.hwndExplorer);
				if (this.hwndUpButtonToolbar != IntPtr.Zero)
				{
					this.upButtonWindowSubclass = new WindowSubclass(this.hwndUpButtonToolbar, new WindowSubclass.SubclassingProcedure(this.upButtonSubclassProc));
				}
			}
			if (this.IsBottomBar)
			{
				this.baseBarWindowSubclass = new WindowSubclass(PInvoke.GetWindowLongPtr(this.hwndRebar, GWL.HWNDPARENT), new WindowSubclass.SubclassingProcedure(this.baseBarSubclassProc));
				this.rebarWindowSubclass = new WindowSubclass(this.hwndRebar, new WindowSubclass.SubclassingProcedure(this.rebarSubclassProc));
				WindowUtil.HideBasebarCloseButton(this.hwndRebar);
			}
			base.InitializeDropTarget();
		}

		unsafe bool explorerListener_MessageCaptured(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 <= 22)
			{
				if (msg2 == 16)
				{
					return this.HandleCLOSE(msg.LParam);
				}
				if (msg2 == 22)
				{
					if (msg.WParam != IntPtr.Zero && !QTTabBarClass.fEndSessionHandled)
					{
						QTTabBarClass.fEndSessionHandled = true;
						if (QEnvironment.IsShellProcess)
						{
							QTTabBarClass.lstEndSession = new List<LogData>();
							QTTabBarClass.lstEndSessionLocked = new List<bool>();
							QTTabBarClass.lstEndSessionGroups = new List<GroupItemInfo>();
							bool value = Config.Bool(Scts.RestoreTabs) && Config.Bool(Scts.RestoreLockedTabs);
							foreach (IntPtr intPtr in InstanceManager.GetHandles(Toolbar.TabBar))
							{
								PInvoke.SendMessageTimeout(intPtr, 32768, value.ToIntPtr(), (intPtr == base.Handle).ToIntPtr());
							}
							RecentTabManager.AddOnClose(QTTabBarClass.lstEndSession, false, this.explorerManager.Handle, TargetView.Default);
							RestorationData.Save(QTTabBarClass.lstEndSession, QTTabBarClass.lstEndSessionLocked, QTTabBarClass.lstEndSessionGroups, TargetView.Default);
						}
					}
				}
			}
			else if (msg2 != 537)
			{
				if (msg2 == 793)
				{
					bool flag = ((int)((long)msg.LParam) >> 16 & 65535 & 61440) != 32768 || Config.Bool(Scts.MouseXButtonsNavigation);
					int num = MCR.GET_APPCOMMAND_LPARAM(msg.LParam);
					if (num == 1)
					{
						if (flag)
						{
							this.tabManager.ActiveTab.Travel(true, 1, false);
						}
						return true;
					}
					if (num == 2)
					{
						if (flag)
						{
							this.tabManager.ActiveTab.Travel(false, 1, false);
						}
						return true;
					}
					if (num == 31)
					{
						WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.CloseTab);
						return true;
					}
				}
			}
			else if ((int)((long)msg.WParam) == 32772)
			{
				DEV_BROADCAST_HDR* ptr = (DEV_BROADCAST_HDR*)((void*)msg.LParam);
				if (ptr->dbch_devicetype == 2)
				{
					DEV_BROADCAST_VOLUME* ptr2 = (DEV_BROADCAST_VOLUME*)ptr;
					List<string> list = PathString.MakeDriveLettersFromMask(ptr2->dbcv_unitmask);
					List<QTabItem> list2 = new List<QTabItem>();
					foreach (QTabItem qtabItem in this.tabControl.Tabs)
					{
						foreach (string value2 in list)
						{
							if (qtabItem != this.CurrentTab && qtabItem.CurrentPath.StartsWith(value2, StringComparison.OrdinalIgnoreCase))
							{
								list2.Add(qtabItem);
							}
						}
					}
					foreach (QTabItem tabClosing in list2)
					{
						this.tabManager.Close(tabClosing, true, false, false, false);
					}
					if (this.CurrentTab != null)
					{
						foreach (string value3 in list)
						{
							if (this.CurrentTab.CurrentPath.StartsWith(value3, StringComparison.OrdinalIgnoreCase))
							{
								this.tabManager.Close(this.CurrentTab, true, false, false, false);
								break;
							}
						}
					}
					if (this.tabControl.TabCount == 0)
					{
						WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.CloseWindow);
					}
				}
			}
			return false;
		}

		bool shellTabWindowListener_MessageCaptured(ref Message msg)
		{
			if (msg.Msg == 273)
			{
				ExplorerMenuCommand explorerMenuCommand = (ExplorerMenuCommand)((long)msg.WParam) & (ExplorerMenuCommand)65535;
				if (explorerMenuCommand == ExplorerMenuCommand.Close)
				{
					WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.CloseTab);
					return true;
				}
				if (explorerMenuCommand == ExplorerMenuCommand.GoBack)
				{
					this.tabManager.ActiveTab.Travel(true, 1, false);
					return true;
				}
				if (explorerMenuCommand == ExplorerMenuCommand.GoFrwd)
				{
					this.tabManager.ActiveTab.Travel(false, 1, false);
					return true;
				}
			}
			return false;
		}

		unsafe bool travelToolbarSubclassProc(ref Message m)
		{
			if (this.CurrentTab == null)
			{
				return false;
			}
			int msg = m.Msg;
			if (msg <= 78)
			{
				if (msg != 33)
				{
					if (msg == 78)
					{
						NMHDR* ptr = (NMHDR*)((void*)m.LParam);
						if (ptr->code == -530)
						{
							NMTTDISPINFO* ptr2 = (NMTTDISPINFO*)((void*)m.LParam);
							PInvoke.AddWindowStyle(ptr->hwndFrom, GWL.STYLE, 2U);
							if (ptr2->hdr.idFrom == (IntPtr)256)
							{
								UnsafeMethods.CopyStringToBuffer(&ptr2->szText.FixedElementField, 80, this.MakeTravelBtnTooltipText(true));
							}
							else
							{
								if (!(ptr2->hdr.idFrom == (IntPtr)257))
								{
									return false;
								}
								UnsafeMethods.CopyStringToBuffer(&ptr2->szText.FixedElementField, 80, this.MakeTravelBtnTooltipText(false));
							}
							m.Result = IntPtr.Zero;
							return true;
						}
					}
				}
				else if (this.buttonNavHistoryMenu.DropDown.Visible)
				{
					m.Result = (IntPtr)4;
					this.buttonNavHistoryMenu.DropDown.Close();
					return true;
				}
			}
			else
			{
				if (msg - 513 <= 1)
				{
					Point* ptr3 = stackalloc Point[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(Point))];
					*ptr3 = MCR.GET_POINT_LPARAM(m.LParam);
					int num = (int)PInvoke.SendMessage(this.travelToolbarWindowSubclass.Handle, 1093, null, (void*)ptr3);
					bool canNavigateBackward = this.CurrentTab.NavigationLog.CanNavigateBackward;
					bool canNavigateForward = this.CurrentTab.NavigationLog.CanNavigateForward;
					if (m.Msg == 514)
					{
						PInvoke.ReleaseCapture();
						for (int i = 0; i < 3; i++)
						{
							int value = (int)PInvoke.SendMessage(this.travelToolbarWindowSubclass.Handle, 1042, (IntPtr)(256 + i), IntPtr.Zero) & -3;
							PInvoke.SendMessage(this.travelToolbarWindowSubclass.Handle, 1041, (IntPtr)(256 + i), (IntPtr)value);
						}
						if (num == 0)
						{
							if (canNavigateBackward)
							{
								this.tabManager.ActiveTab.Travel(true, 1, false);
							}
						}
						else if (num == 1 && canNavigateForward)
						{
							this.tabManager.ActiveTab.Travel(false, 1, false);
						}
					}
					else
					{
						PInvoke.SetCapture(this.travelToolbarWindowSubclass.Handle);
						if ((canNavigateBackward && num == 0) || (canNavigateForward && num == 1) || ((canNavigateBackward || canNavigateForward) && num == 2))
						{
							int value2 = (int)PInvoke.SendMessage(this.travelToolbarWindowSubclass.Handle, 1042, (IntPtr)(256 + num), IntPtr.Zero) | 2;
							PInvoke.SendMessage(this.travelToolbarWindowSubclass.Handle, 1041, (IntPtr)(256 + num), (IntPtr)value2);
						}
						if (num == 2 && (canNavigateBackward || canNavigateForward))
						{
							IntPtr intPtr = PInvoke.SendMessage(this.travelToolbarWindowSubclass.Handle, 1059, IntPtr.Zero, IntPtr.Zero);
							if (intPtr != IntPtr.Zero)
							{
								PInvoke.SendMessage(intPtr, 1052, IntPtr.Zero, IntPtr.Zero);
							}
							RECT rect;
							PInvoke.GetWindowRect(this.travelToolbarWindowSubclass.Handle, out rect);
							base.travelLogDropDownItem_DropDownOpening(this.buttonNavHistoryMenu, new EventArgs());
							this.buttonNavHistoryMenu.DropDown.Show(new Point(rect.left - 2, rect.bottom + 1));
						}
					}
					m.Result = IntPtr.Zero;
					return true;
				}
				if (msg == 515)
				{
					m.Result = IntPtr.Zero;
					return true;
				}
				if (msg == 1025)
				{
					if (((int)((long)m.LParam) >> 16 & 65535) != 1)
					{
						m.Result = (IntPtr)1;
						return true;
					}
				}
			}
			return false;
		}

		bool upButtonSubclassProc(ref Message msg)
		{
			int value = 256;
			int msg2 = msg.Msg;
			int value2;
			if (msg2 == 513)
			{
				PInvoke.SetCapture(this.upButtonWindowSubclass.Handle);
				value2 = ((int)PInvoke.SendMessage(this.upButtonWindowSubclass.Handle, 1042, (IntPtr)value, IntPtr.Zero) | 2);
				PInvoke.SendMessage(this.upButtonWindowSubclass.Handle, 1041, (IntPtr)value, (IntPtr)value2);
				msg.Result = IntPtr.Zero;
				return true;
			}
			if (msg2 != 514)
			{
				return false;
			}
			PInvoke.ReleaseCapture();
			value2 = ((int)PInvoke.SendMessage(this.upButtonWindowSubclass.Handle, 1042, (IntPtr)value, IntPtr.Zero) & -3);
			PInvoke.SendMessage(this.upButtonWindowSubclass.Handle, 1041, (IntPtr)value, (IntPtr)value2);
			this.GoUpOneLevel();
			msg.Result = IntPtr.Zero;
			return true;
		}

		bool baseBarSubclassProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 == 20)
			{
				Rectangle windowRect = PInvoke.GetWindowRect(msg.HWnd);
				using (Graphics graphics = Graphics.FromHdc(msg.WParam))
				{
					using (SolidBrush solidBrush = new SolidBrush(base.HorizontalExplorerBarBackgroundColor))
					{
						graphics.FillRectangle(solidBrush, 0, 0, windowRect.Width, windowRect.Height);
					}
				}
				msg.Result = (IntPtr)1;
				return true;
			}
			if (msg2 == 123)
			{
				Point screenLocation = MCR.GET_POINT_LPARAM(msg.LParam);
				if (screenLocation.X == -1 && screenLocation.Y == -1)
				{
					Rectangle windowRect2 = PInvoke.GetWindowRect(msg.HWnd);
					screenLocation = new Point(windowRect2.Right - 4, windowRect2.Bottom - 4);
				}
				this.contextMenuBar.Show(screenLocation);
				return true;
			}
			if (msg2 != 132)
			{
				return false;
			}
			this.baseBarWindowSubclass.DefaultWindowProcedure(ref msg);
			if (msg.Result == (IntPtr)12)
			{
				msg.Result = (IntPtr)0;
			}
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
			RECT rect;
			PInvoke.GetWindowRect(msg.HWnd, out rect);
			Rectangle rect2 = new Rectangle(0, 0, rect.Width, rect.Height);
			using (Graphics graphics = Graphics.FromHdc(msg.WParam))
			{
				using (SolidBrush solidBrush = new SolidBrush(base.HorizontalExplorerBarBackgroundColor))
				{
					graphics.FillRectangle(solidBrush, rect2);
				}
			}
			msg.Result = (IntPtr)1;
			return true;
		}

		unsafe IntPtr explorerManager_MouseHookProc(int nCode, IntPtr wParam, IntPtr lParam)
		{
			int num = (int)wParam;
			if (num != 512)
			{
				if (num == 522 && this.HandleMOUSEWHEEL(lParam))
				{
					return new IntPtr(1);
				}
			}
			else if (MenuUtility.InMenuLoop)
			{
				try
				{
					if (this.tabControl.IsHandleCreated && !this.tabControl.Disposing && !this.tabControl.IsDisposed)
					{
						MOUSEHOOKSTRUCT* ptr = (MOUSEHOOKSTRUCT*)((void*)lParam);
						Point pt = ptr->pt.ToPoint();
						PInvoke.MapWindowPoints(IntPtr.Zero, this.tabControl.Handle, ref pt, 1);
						if (this.tabControl.Bounds.Contains(pt))
						{
							PInvoke.PostMessage(this.tabControl.Handle, 32, this.tabControl.Handle, MCR.MAKELPARAM(1, 512));
						}
					}
				}
				catch
				{
				}
			}
			return IntPtr.Zero;
		}

		void explorerManager_CloseMessagePosted(ref MSG msg, ref bool handled)
		{
			if (msg.hwnd == this.explorerManager.ShellTabWindow)
			{
				Task.Factory.StartNew(delegate()
				{
					int num = 500;
					while (!this.fCloseRemovedCurrentPending && !this.fClosingDW && num > 0)
					{
						Thread.Sleep(100);
						num -= 100;
					}
				}).ContinueWith(delegate(Task t)
				{
					this.callBack_Posted_WM_CLOSE();
				}, TaskScheduler.FromCurrentSynchronizationContext());
				handled = true;
			}
		}

		bool HandleCLOSE(IntPtr lParam)
		{
			if (this.tabControl.TabCount == 0 || !base.Visible)
			{
				return false;
			}
			List<LogData> list = new List<LogData>();
			List<bool> list2 = new List<bool>();
			List<GroupItemInfo> list3 = new List<GroupItemInfo>();
			WMCLOSEARG wmclosearg = (WMCLOSEARG)((int)lParam);
			bool flag = this.fStartUpsSkipped;
			switch (wmclosearg)
			{
			case WMCLOSEARG.Normal:
				if (Config.Bool(Scts.LockedTabLocksWindow))
				{
					bool flag2;
					list = this.CloseAllUnlocked(out flag2, out list3);
					if (this.tabControl.TabCount > 0)
					{
						RecentTabManager.AddOnClose(list, true, IntPtr.Zero, TargetView.Default);
						return true;
					}
				}
				else
				{
					foreach (QTabItem qtabItem in this.tabControl.Tabs)
					{
						if (!ShellMethods.IsIDLNullOrEmpty(qtabItem.CurrentLogData.IDL))
						{
							if (qtabItem == this.CurrentTab)
							{
								qtabItem.CurrentLogData.Active = true;
							}
							list.Add(qtabItem.CurrentLogData);
							list3.Add(qtabItem.Group);
							list2.Add(qtabItem.Locked);
						}
					}
				}
				RecentTabManager.AddOnClose(list, true, this.explorerManager.Handle, TargetView.Default);
				if (!flag)
				{
					RestorationData.Save(list, list2, list3, TargetView.Default);
				}
				return false;
			case WMCLOSEARG.CloseWindow:
				foreach (QTabItem qtabItem2 in this.tabControl.Tabs)
				{
					if (!ShellMethods.IsIDLNullOrEmpty(qtabItem2.CurrentLogData.IDL))
					{
						if (qtabItem2 == this.CurrentTab)
						{
							qtabItem2.CurrentLogData.Active = true;
						}
						list.Add(qtabItem2.CurrentLogData);
						list3.Add(qtabItem2.Group);
						list2.Add(qtabItem2.Locked);
					}
				}
				RecentTabManager.AddOnClose(list, true, this.explorerManager.Handle, TargetView.Default);
				if (!flag)
				{
					RestorationData.Save(list, list2, list3, TargetView.Default);
				}
				return false;
			case WMCLOSEARG.CloseTab:
			{
				bool flag3 = true;
				bool flag4 = this.tabControl.TabCount <= 1 && !this.tabControl.Tabs[0].Locked;
				if (flag4)
				{
					this.tabControl.SuspendTabLayout(false);
				}
				else
				{
					this.tabControl.SuspendTabLayout(true);
				}
				try
				{
					QTabItem currentTab = this.CurrentTab;
					if (!ShellMethods.IsIDLNullOrEmpty(currentTab.CurrentLogData.IDL))
					{
						list.Add(currentTab.CurrentLogData);
						list3.Add(currentTab.Group);
						list2.Add(currentTab.Locked);
					}
					if (this.tabManager.Close(currentTab, false, true, false, false))
					{
						RecentTabManager.AddOnClose(list, true, (this.tabControl.TabCount > 0) ? IntPtr.Zero : this.explorerManager.Handle, TargetView.Default);
						if (this.tabControl.TabCount > 0)
						{
							return true;
						}
						if (!flag)
						{
							RestorationData.Save(list, list2, list3, TargetView.Default);
						}
						flag3 = false;
						return false;
					}
				}
				finally
				{
					if (flag3)
					{
						if (flag4)
						{
							this.tabControl.ResumeTabLayout();
						}
						else
						{
							this.tabControl.ResumeTabLayout();
						}
					}
				}
				return true;
			}
			case WMCLOSEARG.CloseWindowWithoutSaving:
				return false;
			}
			return true;
		}

		void explorerManager_KeyDown(object sender, KeyHookEventArgs e)
		{
			e.Handled = this.HandleKEYDOWN(e.KeyData, e.Repeat);
		}

		void explorerManager_KeyUp(object sender, KeyHookEventArgs e)
		{
			if (e.KeyData == Keys.Menu && Config.Bool(Scts.TabCloseButton) && Config.Bool(Scts.TabCloseButtonWithAlt))
			{
				this.tabControl.ShowCloseButton(false);
			}
		}

		bool HandleKEYDOWN(Keys keyData, bool fRepeat)
		{
			try
			{
				if ((keyData & Keys.KeyCode) == Keys.Menu)
				{
					if (!fRepeat && Config.Bool(Scts.TabCloseButton) && Config.Bool(Scts.TabCloseButtonWithAlt))
					{
						this.tabControl.ShowCloseButton(true);
						return true;
					}
					return false;
				}
				else
				{
					if (keyData == (Keys.LButton | Keys.MButton | Keys.Space | Keys.Alt))
					{
						this.tabManager.ActiveTab.Travel(true, 1, false);
						return true;
					}
					if (keyData == (Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt))
					{
						this.tabManager.ActiveTab.Travel(false, 1, false);
						return true;
					}
					if (keyData == (Keys)262259)
					{
						if (!fRepeat)
						{
							WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.Normal);
						}
						return true;
					}
					if ((keyData & Keys.KeyCode) == keyData)
					{
						if (!Config.Bool(Scts.AllowShortcutsWithoutModKeys))
						{
							return false;
						}
						IntPtr focus = PInvoke.GetFocus();
						if (focus != this.tabControl.Handle && focus != base.Handle && focus != this.explorerManager.ListViewHandle && (PInvoke.GetClassName(focus) != "DirectUIHWND" || WindowUtil.SearchBarHasFocus()))
						{
							return false;
						}
						if (MenuUtility.Visible)
						{
							return false;
						}
					}
				}
			}
			catch
			{
			}
			return false;
		}

		unsafe bool HandleMOUSEWHEEL(IntPtr lParam)
		{
			MOUSEHOOKSTRUCTEX* ptr = (MOUSEHOOKSTRUCTEX*)((void*)lParam);
			int num = MCR.HIWORD(ptr->mouseData);
			IntPtr intPtr = PInvoke.WindowFromPoint(new Point(ptr->mhs.pt.x, ptr->mhs.pt.y));
			Control control = Control.FromHandle(intPtr);
			if (control != null && !Config.Bool(Scts.NoWheelTabChange))
			{
				bool flag = control == this.tabControl || intPtr == base.Handle;
				if (!flag && !Config.Bool(Scts.BottomTabBarEnabled))
				{
					if (this.explorerManager.Toolbars.IsCommandBar1stVisible)
					{
						flag = this.explorerManager.Toolbars.CommandBar1st.CanScrollTabBarWhenWheeledOnThis(intPtr);
					}
					if (!flag && this.explorerManager.Toolbars.IsCommandBar2ndVisible)
					{
						flag = this.explorerManager.Toolbars.CommandBar2nd.CanScrollTabBarWhenWheeledOnThis(intPtr);
					}
				}
				if (flag)
				{
					return this.OnTabWheel(num < 0);
				}
			}
			return false;
		}

		internal override bool OnTabWheel(bool fBackward)
		{
			return !this.fNavigatedByTabSelection && !this.explorerManager.ExplorerIsBusy && base.OnTabWheel(fBackward);
		}

		void HandleXBUTTON()
		{
			if (!MenuUtility.Visible)
			{
				MouseButtons mouseButtons = Control.MouseButtons;
				if (mouseButtons == MouseButtons.XButton1 || mouseButtons == MouseButtons.XButton2)
				{
					bool fBack = mouseButtons == MouseButtons.XButton1 ^ Config.Bool(Scts.SwapMouseXButtons);
					if (Control.ModifierKeys == Keys.Control)
					{
						this.NavigateToFirstOrLast(fBack);
						return;
					}
					this.tabManager.ActiveTab.Travel(fBack, 1, false);
				}
			}
		}

		void MayBeBeforeNavigation()
		{
			this.SaveSelectedItems(this.CurrentTab);
		}

		internal string MakeTravelBtnTooltipText(bool fBack)
		{
			LogData log = null;
			if (fBack)
			{
				LogData[] logBack = this.CurrentTab.NavigationLog.GetLogBack();
				if (logBack.Length > 1)
				{
					log = logBack[1];
				}
			}
			else
			{
				LogData[] logForward = this.CurrentTab.NavigationLog.GetLogForward();
				if (logForward.Length != 0)
				{
					log = logForward[0];
				}
			}
			return TabBarBase.MakeTravelBtnTooltipText(fBack, log);
		}

		internal void OnVerbInvoked(IList<ItemIDList> idls, string verb)
		{
			this.SaveSelectedItems(this.CurrentTab);
			base.OnViewItemUserEvent(null, idls, (verb == "QTTabBar.openInTab") ? UserEventOption.InPlace : UserEventOption.NewTab);
		}

		protected override int CalcBandHeight(int count)
		{
			return count * (Graphic.ScaleBy(ExplorerManager.WindowScaling, Config.TabHeight) - 3) + 4 + (this.IsBottomBar ? 0 : Config.TabBarPadding.Vertical);
		}

		void SetBarRows(int oldCount, int count)
		{
			int num = this.CalcBandHeight(count);
			base.MinSize = new Size(base.MinSize.Width, num);
			base.MaxSize = new Size(base.MaxSize.Width, num);
			if (base.Shrunken)
			{
				this.RestoreHeight = num;
				return;
			}
			if (base.Height != num)
			{
				base.Height = num;
				if (this.toolStrip != null)
				{
					this.toolStrip.Height = num;
				}
				if (this.IsBottomBar)
				{
					base.RefreshRebar();
					return;
				}
				base.RefreshRebarBand();
			}
		}

		void HideOtherTabBar()
		{
			this.explorerManager.NowTogglingTabBar = true;
			this.explorerManager.Toolbars.Show(this.IsBottomBar ? Toolbar.TabBar : Toolbar.BottomTabBar, false, false);
			this.explorerManager.NowTogglingTabBar = false;
			this.explorerManager.Toolbars.TabBar = this;
			if (this.explorerManager.Toolbars.AnotherTabBar != null)
			{
				this.fSuppressTabCountChanged = true;
				this.tabControl.SuspendTabLayout(false);
				try
				{
					if (this.explorerManager.Toolbars.AnotherTabBar.tabControl.TabCount > 0)
					{
						this.tabControl.Tabs.Clear();
						foreach (QTabItem qtabItem in this.explorerManager.Toolbars.AnotherTabBar.tabControl.Tabs)
						{
							QTabItem qtabItem2 = qtabItem.Duplicate(true);
							qtabItem2.ResetOwner(this.tabControl, true);
							if (qtabItem == this.explorerManager.Toolbars.AnotherTabBar.CurrentTab)
							{
								this.CurrentTab = qtabItem2;
							}
						}
						this.tabControl.SelectTabDirectly(this.CurrentTab, false);
					}
				}
				finally
				{
					this.tabControl.ResumeTabLayout();
					this.fSuppressTabCountChanged = false;
				}
			}
		}

		void ExpandOnTabChange(bool fCountChanged)
		{
			if (base.Shrunken && (!Config.Bool(Scts.NoExpandToolbarsOnTabChange) || (fCountChanged && this.ShrinkOnlyWhenSoleTab)))
			{
				this.explorerManager.ExpandToolbar(this.IsBottomBar ? Toolbar.BottomTabBar : Toolbar.TabBar);
			}
		}

		public void RebarBeginDrag(bool fBegin)
		{
			if (fBegin)
			{
				this.tabControl.Frozen = true;
				base.SuspendLayout();
				return;
			}
			base.ResumeLayout(true);
			this.tabControl.Frozen = false;
			this.StayAboveDefaultView();
		}

		public void FocusBar()
		{
			this.tabControl.OnUIActivate(false);
		}

		bool ShrinkOnlyWhenSoleTab
		{
			get
			{
				if (!this.IsBottomBar)
				{
					return Config.Bool(Scts.AutoHideTabBar) && Config.Bool(Scts.ShrinkTabBarOnlyWhenSoleTab);
				}
				return Config.Bool(Scts.AutoHideBottomTabBar) && Config.Bool(Scts.ShrinkBtmBarOnlyWhenSoleTab);
			}
		}

		public int ToolbarNearPadding
		{
			get
			{
				if (!this.tabControl.IsRightToLeft)
				{
					return base.Padding.Left;
				}
				return base.Padding.Right;
			}
			set
			{
				if (this.tabControl.IsRightToLeft)
				{
					base.Padding = new Padding(base.Padding.Left, base.Padding.Top, value, base.Padding.Bottom);
					return;
				}
				base.Padding = new Padding(value, base.Padding.Top, base.Padding.Right, base.Padding.Bottom);
			}
		}

		public void StayAboveDefaultView()
		{
			if (!this.IsBottomBar)
			{
				if (Config.Bool(Scts.TopTabBarStayAboveDefaultView) && this.explorerManager.Toolbars.IsThirdViewBarAvailable)
				{
					int num = this.explorerManager.GetCurrentLayoutFromID(base.BandID) & 65535;
					int index = this.explorerManager.Rebar.IDToIndex(base.BandID);
					int num2 = 0;
					if (num == 0)
					{
						if (QEnvironment.LaterThan7)
						{
							num2 = 1;
						}
						this.ToolbarNearPadding = this.explorerManager.Toolbars.ThirdViewBar.BaseBarSize - this.explorerManager.Rebar.GetBorderWidth(index) - this.explorerManager.Rebar.GetMargins().Horizontal + num2 - 1;
						this.tabControl.Refresh();
						return;
					}
					this.ToolbarNearPadding = 0;
					int tailingWidthOfBand = this.explorerManager.Rebar.GetTailingWidthOfBand(index);
					if (QEnvironment.LaterThan7)
					{
						num2 = 1;
					}
					int width = this.explorerManager.Rebar.Bounds.Width - this.explorerManager.Toolbars.ThirdViewBar.BaseBarSize - tailingWidthOfBand - (this.explorerManager.Rebar.GetBorderWidth(index) + this.explorerManager.Rebar.GetMargins().Horizontal) * num - 1 + num2;
					this.explorerManager.Rebar.SetBandWidth(index, width);
					return;
				}
				else
				{
					this.ToolbarNearPadding = 0;
				}
			}
		}

		internal override void ShowTabSubFolderMenu(QTabItem tab, bool fShow, int offsetX, bool fKey, bool fParent, bool fDropHilitedOpen)
		{
			if (!fShow)
			{
				this.HideTabSubFolderMenu();
				return;
			}
			if (this.explorerManager.ExplorerIsBusy || string.IsNullOrEmpty(tab.CurrentPath))
			{
				this.tabControl.NotifySubFolderMenu(false);
				return;
			}
			string currentPath = tab.CurrentPath;
			byte[] currentIDL = tab.CurrentIDL;
			bool flag;
			if (fParent || ExplorerManager.TryMakeSubFolderTipPath(ref currentPath, ref currentIDL, true, true, out flag, this.hwndExplorer))
			{
				if (this.subDirTip == null)
				{
					this.subDirTip = this.explorerManager.View.CreateSubFolderTip();
					this.explorerManager.SubFolderMenuEvents += this.explorerManager_SubFolderMenuEvents;
				}
				this.tabContextMenued = tab;
				if (tab.CurrentIDL != null && tab.CurrentIDL.Length == 2 && currentPath == Environment.GetFolderPath(Environment.SpecialFolder.Desktop))
				{
					fParent = false;
				}
				bool flag2 = this.IsBottomBar && (!fParent || (!PInvoke.IsZoomed(this.hwndExplorer) && !WindowUtil.IsAtBottomOfScreen(this.hwndExplorer)));
				Point pnt = this.tabControl.PointToScreen(new Point((QEnvironment.RightToLeft ? tab.Bounds.Right : tab.Bounds.X) + offsetX, (fParent ^ flag2) ? tab.Bounds.Top : (tab.Bounds.Bottom - 3)));
				if (tab != this.CurrentTab)
				{
					pnt.X += (QEnvironment.RightToLeft ? -2 : 2);
				}
				if (fDropHilitedOpen)
				{
					this.subDirTip.StartDropHilitedOpen();
				}
				this.tabControl.NotifySubFolderMenu(this.subDirTip.ShowMenu(currentIDL, pnt, fParent, flag2, fKey, true, SubFolderTipSource.Tab, TargetView.Default, null));
				return;
			}
			this.tabControl.NotifySubFolderMenu(false);
			this.HideTabSubFolderMenu();
		}

		protected override void HideTabSubFolderMenu()
		{
			if (this.IsTabSubFolderMenuVisible)
			{
				this.subDirTip.HideMenu();
			}
		}

		protected override bool IsTabSubFolderMenuVisible
		{
			get
			{
				return this.subDirTip != null && this.subDirTip.GetMenuIsVisible(SubFolderTipSource.Tab);
			}
		}

		void explorerManager_SubFolderMenuEvents(object sender, ExplorerManagerEventArgs e)
		{
			if (e.Source == this.TabTipSource)
			{
				SubFolderTipEventKind subFolderTipEventKind = e.SubFolderTipEventKind;
				if (subFolderTipEventKind != SubFolderTipEventKind.MenuClosed)
				{
					if (subFolderTipEventKind != SubFolderTipEventKind.MenuItemClickedOpenInPlace)
					{
						return;
					}
					if (this.CurrentTab.Locked && this.tabContextMenued == this.CurrentTab)
					{
						this.tabManager.Clone(this.CurrentTab, e.IDL, true, -1);
						return;
					}
					if (this.tabContextMenued != this.CurrentTab)
					{
						if (this.tabContextMenued != null)
						{
							if (this.tabContextMenued.Locked)
							{
								this.tabManager.Clone(this.tabContextMenued, e.IDL, true, this.tabControl.Tabs.IndexOf(this.tabContextMenued) + 1);
								return;
							}
							if (this.tabContextMenued.NavigatedTo(e.TargetPath, e.IDL))
							{
								int num = Config.Get(Scts.PlaySoundOnNavigation);
								if (num == 1)
								{
									Config.Set(Scts.PlaySoundOnNavigation, 0);
								}
								this.tabControl.SelectTab(this.tabContextMenued);
								Config.Set(Scts.PlaySoundOnNavigation, num);
								return;
							}
							ErrorDialog.ShowOnNavigationCanceled(e.TargetPath, false, this.hwndExplorer);
						}
						return;
					}
					using (ShellItem shellItem = new ShellItem(e.IDL, false))
					{
						this.SaveSelectedItems(this.CurrentTab);
						if (!this.tabManager.ActiveTab.NavigateTo(shellItem, (BarCommandOptions)0))
						{
							ErrorDialog.ShowOnNavigationCanceled(shellItem.Path, false, this.hwndExplorer);
						}
						return;
					}
				}
				this.tabControl.NotifySubFolderMenu(false);
				this.tabControl.RefreshFolderImage();
			}
		}

		internal bool NotifyShellChange(ShellNotifyInfo sni)
		{
			base.HandleShellChange(sni);
			return this.tabControl.TabCount > 0 && (this.tabControl.TabCount != 1 || !this.fCloseRemovedCurrentPending || this.CurrentTab == null || !this.CurrentTab.Status.HasFlag(TabStatus.RemovePending));
		}

		void callBack_Posted_WM_CLOSE()
		{
			try
			{
				if (!this.fClosingDW && base.IsHandleCreated && this.CurrentTab != null)
				{
					if (this.CurrentTab != null && this.CurrentTab.Status.HasFlag(TabStatus.RemovePending))
					{
						this.tabManager.Close(this.CurrentTab, this.fCloseRemovedCurrentPending, false, false, false);
						if (this.tabControl.TabCount == 0)
						{
							WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.CloseWindow);
						}
					}
					this.fCloseRemovedCurrentPending = false;
				}
			}
			catch
			{
			}
		}

		void tabControl_ItemDrag(object sender, ItemDragEventArgs e)
		{
			base.OnItemDrag(e);
		}

		protected override void OnItemDragSavingSelection()
		{
			if (this.tabDragSource == this.CurrentTab)
			{
				this.SaveSelectedItems(this.CurrentTab);
			}
		}

		protected override void OnItemDragSeparatingTab(bool fDoNotCloseWindow = false)
		{
			this.OnTabClosing(this.tabDragSource, fDoNotCloseWindow);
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
					QTabItem qtabItem = QTabItem.Deserialize(globalMemoryObject.Pointer, false, TargetView.Second);
					if (qtabItem != null)
					{
						if (base.CanNotActivateAnotherTab || Control.ModifierKeys == (Keys.Shift | Keys.Control))
						{
							base.DelegateOpen(qtabItem, true);
						}
						else
						{
							qtabItem.ResetOwner(this.tabControl, false);
							qtabItem.UpdateIcon(false);
							this.tabManager.Insert(insertPos, qtabItem);
							this.tabControl.SelectTab(qtabItem);
							WindowUtil.BringExplorerToFront(this.hwndExplorer);
						}
						return true;
					}
				}
			}
			return false;
		}

		void QTTabBarClass_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			this.HandleBarClickEvent(e.Button, true);
		}

		void explorerManager_ExplorerManagerEvent(object sender, ExplorerManagerEventArgs e)
		{
			switch (e.Kind)
			{
			case ExplorerManagerEventKind.DoubleClickOnListView:
				this.MayBeBeforeNavigation();
				return;
			case ExplorerManagerEventKind.SingleClickOnListView:
				this.MayBeBeforeNavigation();
				return;
			case ExplorerManagerEventKind.EnterKeyDownOnListView:
				this.MayBeBeforeNavigation();
				return;
			case ExplorerManagerEventKind.SelectionChanged:
				if (this.CurrentTab != null)
				{
					this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.SelectionChanged, this.tabControl.SelectedIndex, this.CurrentTab.CurrentIDL, this.CurrentTab.CurrentPath));
				}
				e.Handled = true;
				return;
			case ExplorerManagerEventKind.XButtonDown:
				e.Handled = true;
				return;
			case ExplorerManagerEventKind.XButtonUp:
				if (Config.Bool(Scts.MouseXButtonsNavigation))
				{
					this.HandleXBUTTON();
				}
				e.Handled = true;
				return;
			case ExplorerManagerEventKind.WindowDeactivated:
				if (Config.Bool(Scts.TabCloseButton) && Config.Bool(Scts.TabCloseButtonWithAlt))
				{
					this.tabControl.ShowCloseButton(false);
				}
				return;
			default:
				return;
			}
		}

		void explorerManager_NavigateComplete2(object sender, ExplorerManagerEventArgs e)
		{
			this.tabControl.SuspendTabLayout(false);
			try
			{
				bool flag = false;
				if (this.tabControl.SelectedTab.Locked && this.tabControl.SelectedTab.Status == TabStatus.None && Config.Bool(Scts.LockedTabCanNotNavigate))
				{
					this.tabControl.SelectedTab.Status = TabStatus.Loaded;
					this.CurrentTab = this.tabManager.Clone(this.tabControl.SelectedTab, e.IDL, false, -1);
					this.tabControl.SelectTabDirectly(this.CurrentTab, false);
				}
				else
				{
					this.CurrentTab = this.tabControl.SelectedTab;
					flag = (this.CurrentTab.Status == TabStatus.None);
				}
				e.SuppressUserNavCompEvent = (!flag && this.CurrentTab.FirstNavigationComplete);
				if (!this.CurrentTab.Status.HasFlag(TabStatus.Loaded) && !this.fCurrentTabRenamed)
				{
					this.CurrentTab.NavigatedTo(e.TargetPath, e.IDL);
				}
				this.CurrentTab.Text = this.explorerManager.Explorer.LocationName;
				if (PathString.IsNamespace(e.TargetPath))
				{
					this.CurrentTab.ToolTipText = this.CurrentTab.Text;
				}
				else
				{
					this.CurrentTab.ToolTipText = this.CurrentTab.CurrentPath;
				}
				if (this.tabControl.AutoSubText && !this.fNavigatedByTabSelection)
				{
					this.CurrentTab.Comment = string.Empty;
				}
				if ((!flag && !this.CurrentTab.Status.HasFlag(TabStatus.Created) && !this.explorerManager.Initializing) || this.CurrentTab.Status.HasFlag(TabStatus.Dropped))
				{
					this.RestoreSelectedItems(e.IDL);
				}
				if (this.fFirstNavigationCompleted && (!PInvoke.IsWindowVisible(this.hwndExplorer) || PInvoke.IsIconic(this.hwndExplorer)))
				{
					WindowUtil.BringExplorerToFront(this.hwndExplorer);
				}
				if (this.fSelectionChangedEventPending)
				{
					this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.TabChanged, this.tabControl.SelectedIndex, this.CurrentTab.CurrentIDL, this.CurrentTab.CurrentPath));
				}
				if (this.lstReplacedTabsTmp != null)
				{
					if (this.lstReplacedTabsTmp.Count > 0)
					{
						foreach (QTabItem qtabItem in this.lstReplacedTabsTmp)
						{
							qtabItem.OnClose();
						}
						this.tabManager.PushOntoStack(Tuple.Create<QTabItem[], int>(this.lstReplacedTabsTmp.ToArray(), 0));
					}
					this.lstReplacedTabsTmp.Clear();
				}
				if (!this.fFirstNavigationCompleted && !this.explorerManager.Initializing)
				{
					this.AddStartUpTabs();
				}
				this.SyncTravelState();
				bool flag2 = false;
				if (!this.fFirstNavigationCompleted)
				{
					if ((Config.Get(Scts.SaveRecentTabWhen) & 1) != 0)
					{
						RecentTabManager.AddOnOpen(new LogData(e.IDL, e.TargetPath).AsArray<LogData>(), TargetView.Default);
						flag2 = true;
					}
					if (this.explorerManager.PendingTabDefaultView != null)
					{
						this.ModifyActiveTab(this.explorerManager.PendingTabDefaultView, true);
						this.explorerManager.PendingTabDefaultView = null;
					}
					if (!this.IsBottomBar && Config.Bool(Scts.TopTabBarStayAboveDefaultView))
					{
						System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer(this.components);
						timer.Interval = 300;
						timer.Tick += delegate(object s, EventArgs ee)
						{
							this.StayAboveDefaultView();
							timer.Stop();
						};
						timer.Start();
					}
				}
				if (!flag2)
				{
					RecentTabManager.AddOnNavigation(new LogData(e.IDL, e.TargetPath), TargetView.Default);
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.fNavigatedByTabSelection = (this.fSelectionChangedEventPending = (this.fCurrentTabRenamed = false));
				InstanceManager.NowRestoringWindow = false;
				if (!this.fFirstNavigationCompleted)
				{
					this.CurrentTab.Fixed = false;
					this.OnFirstNavigationComplete();
				}
				this.tabControl.ResumeTabLayout();
				this.tabControl.EnsureVisible(this.CurrentTab);
				this.tabControl.ParentLayoutInit = true;
				this.CurrentTab.Status = TabStatus.None;
				this.CurrentTab.FirstNavigationComplete = true;
				this.fFirstNavigationCompleted = true;
				QTTabBarClass.tabToReparentingNewWindow = null;
			}
		}

		void OnFirstNavigationComplete()
		{
			this.tabControl.ResumeTabLayout();
		}

		void explorerManager_NavigateError(object sender, ExplorerManagerEventArgs e)
		{
			QTabItem currentTab = this.CurrentTab;
			if (currentTab != null)
			{
				if (currentTab.Status != TabStatus.None)
				{
					string path = string.IsNullOrEmpty(currentTab.CurrentPath) ? "unknown path" : currentTab.CurrentPath;
					this.CancelFailedNavigation(currentTab, path, true, false);
				}
				currentTab.Fixed = false;
			}
		}

		void tabControl_Deselecting(object sender, QEventArgs e)
		{
			e.Tab.Status = TabStatus.Loaded;
			this.SaveSelectedItems(e.Tab);
		}

		void tabControl_Selecting(object sender, QEventArgs e)
		{
			if (this.fTabSelectingGuard)
			{
				e.Cancel = true;
				return;
			}
			this.fTabSelectingGuard = true;
			try
			{
				if (base.CanNotActivateAnotherTab)
				{
					this.CurrentTab.Status = TabStatus.None;
					base.DelegateOpen(e.Tab, true);
					e.Cancel = true;
				}
				else
				{
					ShellItem shellItem;
					if (ShellMethods.IsIDLNullOrEmpty(e.Tab.CurrentIDL))
					{
						shellItem = new ShellItem(e.Tab.CurrentPath, this.hwndExplorer, ResolveOption.UI, Config.ResolverLongTimeout);
					}
					else
					{
						shellItem = new ShellItem(e.Tab.CurrentIDL, this.hwndExplorer, ResolveOption.UI, Config.ResolverLongTimeout, false);
					}
					if (!shellItem.Available)
					{
						this.CancelFailedNavigation(e.Tab, e.Tab.CurrentPath, false, true);
						e.Cancel = true;
					}
					else if (!shellItem.IsReadyIfDrive)
					{
						ErrorDialog.ShowOnDriveError(e.Tab.CurrentPath, this.hwndExplorer);
						e.Cancel = true;
					}
					else
					{
						using (shellItem)
						{
							this.fSelectionChangedEventPending = true;
							this.fNavigatedByTabSelection = true;
							int num = this.NavigateTab(shellItem);
							if (MCR.FAILED(num))
							{
								this.fSelectionChangedEventPending = false;
								e.Cancel = true;
								if (num != -2147024726)
								{
									this.CancelFailedNavigation(e.Tab, e.Tab.CurrentPath, false, true);
								}
							}
						}
					}
				}
			}
			finally
			{
				this.fTabSelectingGuard = false;
			}
		}

		void tabControl_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.CurrentTab = this.tabControl.SelectedTab;
			this.CurrentTab.Status |= TabStatus.SelectionPending;
			this.explorerManager.FocusListView(TargetView.Default);
			this.HideMenuOnTabEvent();
			this.ExpandOnTabChange(false);
			this.explorerManager.ViewSyncManager.OnTabChanged();
			if (UserEvents.TabChanged != 0)
			{
				UserEvents.Fire(UserEvents.TabChanged, this.explorerManager, this.CurrentTab, EventSource.TabChanged, TargetView.Default);
			}
		}

		void tabControl_TabLayoutChanged(object sender, TabLayoutChnagedEventArgs e)
		{
			base.OnTabLayoutChanged(e.Changes);
		}

		void tabControl_MouseClick(object sender, MouseEventArgs e)
		{
			if (this.explorerManager != null && !this.explorerManager.IsClosing && !this.explorerManager.ExplorerIsBusy)
			{
				QTabItem tabMouseOn = this.tabControl.GetTabMouseOn();
				if (tabMouseOn != null)
				{
					if (e.Button == MouseButtons.Left)
					{
						if (Control.ModifierKeys != Keys.None)
						{
							this.HandleTabClickEvent(tabMouseOn, e.Button, false);
							return;
						}
					}
					else if (e.Button == MouseButtons.Middle)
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
					if (tabMouseOn == this.CurrentTab)
					{
						this.HandleTabClickEvent(tabMouseOn, e.Button, true);
						return;
					}
				}
				else
				{
					this.OnMouseDoubleClick(e);
				}
			}
		}

		void tabControl1_RowCountChanged(object sender, QEventArgs e)
		{
			this.SetBarRows(e.OldValue, e.NewValue);
		}

		void tabControl_TabCountChanged(object sender, QEventArgs e)
		{
			if (!this.explorerManager.IsClosing)
			{
				if (!this.fSuppressTabCountChanged)
				{
					if (e.Action == TabControlAction.Selected)
					{
						this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.TabAdded, e.Index, e.Tab.CurrentIDL, e.Tab.CurrentPath));
					}
					else if (e.Action == TabControlAction.Deselected)
					{
						this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.TabRemoved, e.Index, e.Tab.CurrentIDL, e.Tab.CurrentPath));
					}
				}
				this.ExpandOnTabChange(this.tabControl.TabCount > 1);
				if (this.tabControl.TabCount == 1 && this.ShrinkOnlyWhenSoleTab)
				{
					this.explorerManager.ResetShrinkTimers(this.IsBottomBar ? ShrinkTimerModes.Bottom : ShrinkTimerModes.Horizontal);
				}
			}
		}

		void tabControl_MultipleTabCountChanged(object sender, QEventArgs e)
		{
			if (!this.explorerManager.IsClosing)
			{
				if (!this.fSuppressTabCountChanged)
				{
					foreach (QTabItem qtabItem in e.TabItems)
					{
						int num = this.tabControl.Tabs.IndexOf(qtabItem);
						if (num != -1)
						{
							this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.TabAdded, num, qtabItem.CurrentIDL, qtabItem.CurrentPath));
						}
						else
						{
							this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.TabRemoved, -1, qtabItem.CurrentIDL, qtabItem.CurrentPath));
						}
					}
				}
				this.ExpandOnTabChange(this.tabControl.TabCount > 1);
				if (this.tabControl.TabCount == 1 && this.ShrinkOnlyWhenSoleTab)
				{
					this.explorerManager.ResetShrinkTimers(this.IsBottomBar ? ShrinkTimerModes.Bottom : ShrinkTimerModes.Horizontal);
				}
			}
		}

		void tabControl_CloseButtonClicked(object sender, QEventArgs e)
		{
			this.CloseTabAuto(e.Tab);
		}

		void tabControl_TabIconMouseDown(object sender, QEventArgs e)
		{
			this.ShowTabSubFolderMenu(e.Tab, e.Action == TabControlAction.Selecting, e.Index, e.ByKey, e.Cancel, false);
		}

		protected override void InitializePluginMenuItemsInTabMenu()
		{
			if (this.lstPluginMenuItems_Tab != null && this.lstPluginMenuItems_Tab.Count > 0)
			{
				foreach (ToolStripItem toolStripItem in this.lstPluginMenuItems_Tab)
				{
					toolStripItem.Dispose();
				}
				this.lstPluginMenuItems_Tab = null;
			}
			if (this.explorerManager.PluginManager.dicRegisteredMenu_Tab.Count > 0)
			{
				this.lstPluginMenuItems_Tab = new List<ToolStripItem>();
				ToolStripSeparator toolStripSeparator = new ToolStripSeparatorEx();
				this.contextMenuTab.Items.Add(toolStripSeparator);
				foreach (string text in this.explorerManager.PluginManager.dicRegisteredMenu_Tab.Keys)
				{
					foreach (string text2 in this.explorerManager.PluginManager.dicRegisteredMenu_Tab[text])
					{
						ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(text2);
						toolStripMenuItem.Name = text;
						toolStripMenuItem.Tag = MenuType.Tab;
						PluginInformation pluginInformation;
						if (PluginManager.TryGetPluginInformation(text, out pluginInformation) && pluginInformation.ImageSmall != null)
						{
							toolStripMenuItem.Image = pluginInformation.ImageSmall;
						}
						toolStripMenuItem.Click += this.pluginitems_Click;
						this.contextMenuTab.Items.Add(toolStripMenuItem);
						this.lstPluginMenuItems_Tab.Add(toolStripMenuItem);
					}
				}
				this.lstPluginMenuItems_Tab.Add(toolStripSeparator);
			}
		}

		protected override void InitializePluginMenuItemsInBarMenu()
		{
			if (this.lstPluginMenuItems_Bar != null && this.lstPluginMenuItems_Bar.Count > 0)
			{
				foreach (ToolStripItem toolStripItem in this.lstPluginMenuItems_Bar)
				{
					toolStripItem.Dispose();
				}
				this.lstPluginMenuItems_Bar = null;
			}
			if (this.explorerManager.PluginManager.dicRegisteredMenu_Sys.Count > 0)
			{
				this.lstPluginMenuItems_Bar = new List<ToolStripItem>();
				ToolStripSeparator toolStripSeparator = new ToolStripSeparatorEx();
				this.contextMenuBar.Items.Add(toolStripSeparator);
				foreach (string text in this.explorerManager.PluginManager.dicRegisteredMenu_Sys.Keys)
				{
					foreach (string text2 in this.explorerManager.PluginManager.dicRegisteredMenu_Sys[text])
					{
						ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(text2);
						toolStripMenuItem.Name = text;
						toolStripMenuItem.Tag = MenuType.Bar;
						PluginInformation pluginInformation;
						if (PluginManager.TryGetPluginInformation(text, out pluginInformation) && pluginInformation.ImageSmall != null)
						{
							toolStripMenuItem.Image = pluginInformation.ImageSmall;
						}
						toolStripMenuItem.Click += this.pluginitems_Click;
						this.contextMenuBar.Items.Add(toolStripMenuItem);
						this.lstPluginMenuItems_Bar.Add(toolStripMenuItem);
					}
				}
				this.lstPluginMenuItems_Bar.Add(toolStripSeparator);
			}
		}

		protected override void contextMenuTab_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			if (this.tabContextMenued == null)
			{
				return;
			}
			if (e.ClickedItem == this.tsmiClose)
			{
				this.CloseTabAuto(this.tabContextMenued);
				return;
			}
			if (e.ClickedItem == this.tsmiCreateWindow)
			{
				using (ShellItem shellItem = new ShellItem(this.tabContextMenued.CurrentIDL, false))
				{
					base.OpenNewWindow(shellItem);
				}
				if (Config.Bool(Scts.CloseTabOnSeparated) != (Control.ModifierKeys & Keys.Shift) > Keys.None)
				{
					this.tabManager.Close(this.tabContextMenued, false, false, false, true);
					return;
				}
			}
			else
			{
				base.contextMenuTab_ItemClicked(sender, e);
			}
		}

		void pluginitems_Click(object sender, EventArgs e)
		{
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)sender;
			string name = toolStripMenuItem.Name;
			MenuType menuType = (MenuType)toolStripMenuItem.Tag;
			foreach (Plugin plugin in this.explorerManager.PluginManager.Plugins)
			{
				if (plugin.PluginInformation.PluginID == name)
				{
					try
					{
						if (menuType == MenuType.Tab)
						{
							if (this.tabContextMenued != null)
							{
								plugin.Instance.OnMenuItemClick(menuType, toolStripMenuItem.Text, TabBarBase.TabWrapper.CreateTabWrapper(this.tabContextMenued, this));
							}
						}
						else
						{
							plugin.Instance.OnMenuItemClick(menuType, toolStripMenuItem.Text, null);
						}
						break;
					}
					catch (Exception ex)
					{
						PluginManager.HandlePluginException(ex, this.hwndExplorer, plugin.PluginInformation.Name, "On menu item \"" + toolStripMenuItem.Text + "\"clicked.");
						break;
					}
				}
			}
		}

		void OnSkinChanged(bool fCloseLock)
		{
			if (fCloseLock)
			{
				this.tabControl.OnButtonImageChanged();
				return;
			}
			this.tabControl.OnSkinChanged();
		}

		internal override void OnTabClosing(QTabItem tab, bool fDoNotCloseWindow)
		{
			if (!fDoNotCloseWindow || this.tabControl.TabCount > 1)
			{
				this.CloseTabAuto(tab);
			}
		}

		protected override void OpenGroups(IList<string> groupNames, bool fNewWindow = false, bool fNoActivate = false, bool fNoCloseOthers = false, int insertPos = -1, bool fForceRemoveAll = false)
		{
			if (fNewWindow)
			{
				ExplorerOpener.Perform(groupNames, TargetView.Default, 0, 0);
				return;
			}
			insertPos = base.MakeMultipleTabsInsertionPoint(insertPos);
			bool flag = false;
			QTabItem qtabItem = null;
			bool flag2 = false;
			bool flag3 = insertPos != -1;
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>(groupNames);
			bool flag4 = !this.fUnderStartUpProcess && (fForceRemoveAll || (Config.Bool(Scts.GroupCloseAllOnOpening) && !fNoCloseOthers));
			bool flag5 = Config.Bool(Scts.NoSameTab);
			bool flag6 = Config.Bool(Scts.ActivateNewTab);
			if ((this.tabControl.Tabs.Exists((QTabItem t) => t.Locked) && flag4) || (!fNoActivate && flag6 && base.CanNotActivateAnotherTab))
			{
				ExplorerOpener.Perform(groupNames, TargetView.Default, 0, 0);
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
						flag2 = false;
						for (int j = 0; j < groupItemInfo.Items.Count; j++)
						{
							using (ShellItem shellItem = new ShellItem(groupItemInfo.Items[j], IntPtr.Zero, fNoActivate ? ResolveOption.None : ResolveOption.UI, Config.ResolverLongTimeout, true))
							{
								if (shellItem.Available && shellItem.IsReadyIfDrive)
								{
									flag7 = true;
									if (this.fFirstIDLIsAlreadyOpened)
									{
										flag5 = true;
										this.fFirstIDLIsAlreadyOpened = false;
									}
									QTabItem qtabItem2;
									if (flag4 || !flag5 || !this.tabManager.TabExists(groupItemInfo.Items[j], null, out qtabItem2))
									{
										int num;
										if (!flag3)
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
										flag = true;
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
									flag2 = true;
								}
							}
						}
						if (!flag7)
						{
							list2.Add(text);
						}
						else if (flag2)
						{
							list3.Add(text);
						}
					}
					else
					{
						list.Add(text);
					}
				}
				if (flag4 && flag)
				{
					List<LogData> list5 = new List<LogData>();
					if (this.lstReplacedTabsTmp == null)
					{
						this.lstReplacedTabsTmp = new List<QTabItem>();
					}
					for (int k = 0; k < array.Length; k++)
					{
						QTabItem qtabItem4 = array[k];
						if (!ShellMethods.IsIDLNullOrEmpty(qtabItem4.CurrentLogData.IDL))
						{
							list5.Add(qtabItem4.CurrentLogData);
						}
						this.tabControl.Tabs.Remove(array[k]);
						this.lstReplacedTabsTmp.Add(qtabItem4);
					}
					RecentTabManager.AddOnClose(list5, true, IntPtr.Zero, TargetView.Default);
				}
				if ((flag4 || (!fNoActivate && (flag6 || this.tabControl.SelectedIndex == -1))) && qtabItem != null)
				{
					QTabItem currentTab = this.CurrentTab;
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

		void OpenGroupsStartUp(IList<GroupItemInfo> gis, int activeGroupIndex, int activeIndex, bool fIDLsAreOpened)
		{
			bool flag = Config.Bool(Scts.NoSameTab);
			for (int i = 0; i < gis.Count; i++)
			{
				GroupItemInfo groupItemInfo = gis[i];
				for (int j = 0; j < groupItemInfo.Items.Count; j++)
				{
					if (fIDLsAreOpened || i != activeGroupIndex || j != activeIndex)
					{
						using (ShellItem shellItem = new ShellItem(groupItemInfo.Items[j], false))
						{
							if (shellItem.Available)
							{
								QTabItem qtabItem;
								if (!flag || !this.tabManager.TabExists(groupItemInfo.Items[j], null, out qtabItem))
								{
									int insertPos = (!fIDLsAreOpened && (i < activeGroupIndex || (i == activeGroupIndex && j < activeIndex))) ? this.tabControl.SelectedIndex : this.tabManager.Count;
									QTabItem qtabItem2 = this.tabManager.Open(shellItem, insertPos);
									qtabItem2.Group = groupItemInfo;
									if (groupItemInfo.ItemIsLocked(j))
									{
										qtabItem2.Locked = true;
									}
								}
								else if (qtabItem != null)
								{
									if (groupItemInfo.ItemIsLocked(j))
									{
										qtabItem.Locked = true;
									}
									qtabItem.Group = groupItemInfo;
								}
							}
						}
					}
				}
			}
		}

		void ReplaceByGroup(string[] groupNames)
		{
			bool value = Config.Bool(Scts.GroupCloseAllOnOpening);
			try
			{
				Config.Set(Scts.GroupCloseAllOnOpening, true);
				this.OpenGroups(groupNames, false, false, false, -1, false);
			}
			finally
			{
				Config.Set(Scts.GroupCloseAllOnOpening, value);
			}
		}

		void SwapCurrentWithNext(bool fLeft)
		{
			int selectedIndex = this.tabControl.SelectedIndex;
			if ((fLeft && 0 < selectedIndex) || (!fLeft && selectedIndex < this.tabControl.TabCount - 1))
			{
				this.tabControl.Tabs.Swap(selectedIndex, fLeft ? (selectedIndex - 1) : (selectedIndex + 1));
				this.tabControl.EnsureVisible(this.CurrentTab);
			}
		}

		void OpenSubFolders(ShellItem idlw)
		{
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(idlw.Path);
				if (directoryInfo.Exists)
				{
					DirectoryInfo[] directories = directoryInfo.GetDirectories();
					if (directories.Length + this.tabControl.TabCount < 65)
					{
						this.tabControl.SuspendTabLayout(true);
						try
						{
							foreach (DirectoryInfo directoryInfo2 in directories)
							{
								try
								{
									if (directoryInfo2.Name != "System Volume Information")
									{
										using (ShellItem shellItem = new ShellItem(directoryInfo2.FullName))
										{
											if (shellItem.Available && !shellItem.IsLink)
											{
												this.tabManager.OpenNewTab(shellItem, true, false, -1, null);
											}
										}
									}
								}
								catch
								{
								}
							}
							goto IL_C5;
						}
						finally
						{
							this.tabControl.ResumeTabLayout();
						}
					}
					SystemSounds.Hand.Play2();
				}
				IL_C5:;
			}
			catch
			{
			}
		}

		public override int BrowseFolder(byte[] idlInitial)
		{
			return this.explorerManager.BrowseFolder(idlInitial, TargetView.Default, false);
		}

		void CloseTabAuto(QTabItem tab)
		{
			if (tab != null && !tab.Locked && !this.ActiveView.Navigating)
			{
				if (this.tabControl.TabCount > 1 || (this.tabControl.TabCount == 1 && (!tab.IsDefault || QTTabBarClass.NoCloseDefaultTab()) && Config.Bool(Scts.UseDefaultTab)))
				{
					this.tabManager.Close(tab, false, false, false, false);
					if (this.tabControl.TabCount > 0)
					{
						return;
					}
				}
				WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.CloseWindow);
			}
		}

		List<LogData> CloseAllUnlocked(out bool fCurrentTabClosed, out List<GroupItemInfo> groups)
		{
			List<LogData> list = new List<LogData>();
			List<QTabItem> list2 = new List<QTabItem>();
			groups = new List<GroupItemInfo>();
			fCurrentTabClosed = false;
			bool flag = this.tabControl.Tabs.Any((QTabItem t) => t.Locked);
			if (flag)
			{
				this.tabControl.SuspendTabLayout(true);
				this.tabControl.SetSequentialEstimate(this.tabControl.Tabs.Count((QTabItem t) => !t.Locked));
			}
			else
			{
				this.tabControl.SuspendTabLayout(false);
				this.tabControl.Frozen = true;
			}
			try
			{
				if (this.CurrentTab.Locked)
				{
					foreach (QTabItem qtabItem in this.tabControl.Tabs)
					{
						if (!qtabItem.Locked)
						{
							if (!ShellMethods.IsIDLNullOrEmpty(qtabItem.CurrentLogData.IDL))
							{
								list.Add(qtabItem.CurrentLogData);
								groups.Add(qtabItem.Group);
							}
							list2.Add(qtabItem);
							this.tabControl.Tabs.Remove(qtabItem);
						}
					}
					for (int i = 0; i < list2.Count; i++)
					{
						list2[i].OnClose();
					}
					if (list2.Count > 0)
					{
						this.tabManager.PushOntoStack(Tuple.Create<QTabItem[], int>(list2.ToArray(), -1));
					}
				}
				else
				{
					foreach (QTabItem qtabItem2 in this.tabControl.Tabs)
					{
						if (!qtabItem2.Locked)
						{
							if (!ShellMethods.IsIDLNullOrEmpty(qtabItem2.CurrentLogData.IDL))
							{
								list.Add(qtabItem2.CurrentLogData);
								groups.Add(qtabItem2.Group);
							}
							list2.Add(qtabItem2);
							if (qtabItem2 != this.CurrentTab)
							{
								this.tabControl.Tabs.Remove(qtabItem2);
							}
						}
					}
					QTabItem currentTab = this.CurrentTab;
					LogData currentLogData = this.CurrentTab.CurrentLogData;
					fCurrentTabClosed = this.tabManager.Close(currentTab, false, true, true, false);
					if (!fCurrentTabClosed)
					{
						list2.Remove(currentTab);
					}
					bool flag2 = this.tabControl.TabCount > 0;
					if (!flag2 & fCurrentTabClosed)
					{
						currentLogData.Active = true;
					}
					for (int j = 0; j < list2.Count; j++)
					{
						if (list2[j] != currentTab)
						{
							list2[j].OnClose();
						}
					}
					if (flag2)
					{
						if (fCurrentTabClosed)
						{
							list2.Remove(currentTab);
							list2.Insert(0, currentTab);
						}
						this.tabManager.PushOntoStack(Tuple.Create<QTabItem[], int>(list2.ToArray(), fCurrentTabClosed ? 0 : -1));
					}
				}
			}
			finally
			{
				if (flag)
				{
					this.tabControl.ResumeTabLayout();
				}
				else if (this.tabControl.TabCount > 0)
				{
					this.tabControl.ResumeTabLayout();
				}
			}
			return list;
		}

		internal override void ModifyActiveTab(QTabItem tab, bool fNavComp = false)
		{
			if (this.fFirstNavigationCompleted || fNavComp)
			{
				QTabItem qtabItem;
				if (this.tabManager.TabExists(tab.CurrentIDL, null, out qtabItem))
				{
					qtabItem.InitializeWith(tab);
					this.SyncTravelState();
					return;
				}
			}
			else
			{
				this.explorerManager.PendingTabDefaultView = tab;
			}
		}

		void ReparentTab(QTabItem tab, QTTabBarClass tabBar, IList<ItemIDList> idls = null)
		{
			if (tabBar != this)
			{
				this.tabControl.Tabs.Remove(tab);
				tab.OnClose();
				tabBar.Invoke(new Action(delegate()
				{
					if (tabBar.CanNotActivateAnotherTab)
					{
						QTTabBarClass.tabToReparentingNewWindow = tab;
						using (ShellItem shellItem = new ShellItem(tab.CurrentIDL, false))
						{
							tabBar.OpenNewWindow(shellItem);
							return;
						}
					}
					foreach (QTabItem qtabItem in tabBar.tabControl.Tabs)
					{
						if (qtabItem.Hash == tab.Hash && qtabItem.Hash != 0 && qtabItem.CurrentPath == tab.CurrentPath)
						{
							return;
						}
					}
					tab.ResetOwner(tabBar.tabControl, false);
					tabBar.tabManager.Add(tab);
					tabBar.tabControl.SelectTab(tab);
					if (idls != null)
					{
						foreach (ItemIDList itemIDList in idls)
						{
							using (ShellItem shellItem2 = new ShellItem(itemIDList, true))
							{
								tabBar.tabManager.OpenNewTab(shellItem2, true, false, -1, null);
							}
						}
					}
				}));
			}
		}

		void BringStartUpToEdge(QTabItem tab)
		{
			int i = this.tabControl.Tabs.IndexOf(tab);
			if (i != -1)
			{
				this.tabControl.SuspendTabLayout(false);
				try
				{
					if (Config.Get(Scts.GroupStartUpTabLocation) == 0)
					{
						while (i < this.tabControl.TabCount - 1)
						{
							this.tabControl.Tabs.Swap(i, ++i);
						}
					}
					else
					{
						while (i > 0 && !this.tabControl.Tabs[i - 1].IsStartUp)
						{
							this.tabControl.Tabs.Swap(i, --i);
						}
					}
				}
				finally
				{
					this.tabControl.ResumeTabLayout();
				}
			}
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
				this.subDirTip.HideMenu();
			}
		}

		internal QTabControl.QTabCollection TabItems
		{
			get
			{
				return this.tabControl.Tabs;
			}
		}

		internal QTabItem SelectedTabItem
		{
			get
			{
				return this.CurrentTab;
			}
		}

		internal bool SelectedTabIsLocked
		{
			get
			{
				return this.CurrentTab != null && this.CurrentTab.Locked;
			}
		}

		static bool NoCloseDefaultTab()
		{
			return Config.Bool(Scts.NoCloseDefaultTab) && Control.ModifierKeys != Keys.Shift;
		}

		internal override void ReparentTab(QTabItem tab)
		{
			QTabItemWithView qtabItemWithView = tab as QTabItemWithView;
			QTabItem qtabItem;
			if (qtabItemWithView != null)
			{
				qtabItem = QTabItem.FromWithView(qtabItemWithView);
				if (qtabItemWithView.PendingShellItem != null)
				{
					qtabItem.NavigatedTo(qtabItemWithView.PendingShellItem.Path, qtabItemWithView.PendingShellItem.IDL);
				}
			}
			else
			{
				qtabItem = tab.Duplicate(false);
			}
			qtabItem.Status = TabStatus.Loaded;
			qtabItem.ResetOwner(this.tabControl, false);
			qtabItem.RefreshRectangle();
			this.tabManager.Add(qtabItem);
			this.tabControl.SelectedIndex = this.tabControl.Tabs.IndexOf(qtabItem);
		}

		internal bool pi_CreateTab(Address address, int index, bool fLocked, bool fSelect)
		{
			using (ShellItem shellItem = PluginUtils.AddressToIDLW(address))
			{
				if (shellItem.Available)
				{
					QTabItem qtabItem = this.tabManager.Open(shellItem, index);
					qtabItem.Locked = fLocked;
					if (fSelect)
					{
						this.tabControl.SelectTab(qtabItem);
					}
					return true;
				}
			}
			return false;
		}

		internal ITab[] pi_GetTabs()
		{
			List<TabBarBase.TabWrapper> list = new List<TabBarBase.TabWrapper>();
			foreach (QTabItem tab in this.tabControl.Tabs)
			{
				list.Add(TabBarBase.TabWrapper.CreateTabWrapper(tab, this));
			}
			return list.ToArray();
		}

		internal ITab pi_SelectedTab
		{
			get
			{
				if (this.CurrentTab != null)
				{
					return TabBarBase.TabWrapper.CreateTabWrapper(this.CurrentTab, this);
				}
				return null;
			}
			set
			{
				TabBarBase.TabWrapper tabWrapper = value as TabBarBase.TabWrapper;
				if (tabWrapper != null && tabWrapper.Tab != null && this.tabControl.Tabs.Contains(tabWrapper.Tab))
				{
					this.tabControl.SelectTab(tabWrapper.Tab);
				}
			}
		}

		internal override bool OnTabTraveling(QTabItem tab, bool fBack, int n = 1, bool fNoFocusView = false)
		{
			if (tab.NavigationLog.CanTravel(fBack) && !this.explorerManager.ExplorerIsBusy && !this.ActiveView.Navigating)
			{
				if (tab == this.tabManager.ActiveTab)
				{
					if (tab.Locked && Config.Bool(Scts.LockedTabCanNotNavigate))
					{
						if (base.CanNotActivateAnotherTab)
						{
							QTabItem qtabItem = tab.Duplicate(false);
							qtabItem.Go(fBack, n);
							this.BanishTab(qtabItem, null);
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
						this.BanishTab(qtabItem2, null);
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
				this.SaveSelectedItems(this.tabManager.ActiveTab);
				LogData logData = tab.Go(fBack, n);
				using (ShellItem shellItem = new ShellItem(logData.IDL, false))
				{
					if (shellItem.Available)
					{
						if (tab == this.tabManager.ActiveTab)
						{
							if (tab.NavigateTo(shellItem, fNoFocusView ? BarCommandOptions.NoFocusView : ((BarCommandOptions)0)))
							{
								return true;
							}
						}
						else if (tab.Activate())
						{
							return true;
						}
					}
				}
				this.RollbackFailedLogTravelling(tab, logData.Path ?? "(unknown path)", fBack, n, true);
				return false;
			}
			return false;
		}

		int NavigateTab(ShellItem shellItem)
		{
			int result = -2147467259;
			if (shellItem.Available && !shellItem.IsDeadLink(this.hwndExplorer, ResolveOption.Silent))
			{
				try
				{
					SBSP sbsp = (ExplorerManager.fNowActivateNofocusExpected ? SBSP.MinimumOptionsWithoutFocus : SBSP.NOAUTOSELECT) | SBSP.DEFBROWSER | SBSP.SAMEBROWSER;
					if (Config.Get(Scts.PlaySoundOnNavigation) != 0)
					{
						sbsp |= SBSP.PLAYNOSOUND;
					}
					result = this.shellBrowser.BrowseObject(shellItem, sbsp);
				}
				catch (Exception)
				{
				}
			}
			return result;
		}

		internal override bool OnNavigateToWithPreprocess(QTabItem tab, ShellItem shellItem, IList<ItemIDList> lst = null)
		{
			if (!shellItem.Available)
			{
				ErrorDialog.ShowOnNavigationCanceled(shellItem.HasPath ? shellItem.Path : "unknown path", false, this.hwndExplorer);
				return false;
			}
			if (tab == this.tabManager.ActiveTab)
			{
				if (tab.Locked && Config.Bool(Scts.LockedTabCanNotNavigate))
				{
					if (base.CanNotActivateAnotherTab)
					{
						QTabItem qtabItem = tab.Duplicate(false);
						qtabItem.NavigatedTo(shellItem.Path, shellItem.IDL);
						this.BanishTab(qtabItem, lst);
						return true;
					}
					this.tabManager.Clone(tab, shellItem.IDL, true, -1);
					if (lst != null)
					{
						for (int i = 1; i < lst.Count; i++)
						{
							using (ShellItem shellItem2 = new ShellItem(lst[i], false))
							{
								this.tabManager.OpenNewTab(shellItem2, true, false, -1, null);
							}
						}
					}
					return true;
				}
			}
			else
			{
				if (base.CanNotActivateAnotherTab)
				{
					tab.Duplicate(false).NavigatedTo(shellItem.Path, shellItem.IDL);
					this.BanishTab(tab, lst);
					return true;
				}
				if (tab.Locked && Config.Bool(Scts.LockedTabCanNotNavigate))
				{
					this.tabManager.Clone(tab, shellItem.IDL, true, -1);
					return true;
				}
			}
			if (tab == this.tabManager.ActiveTab)
			{
				this.SaveSelectedItems(tab);
				if (!tab.NavigateTo(shellItem, (BarCommandOptions)0))
				{
					ErrorDialog.ShowOnNavigationCanceled(shellItem.Path, false, this.hwndExplorer);
					return false;
				}
			}
			else
			{
				if (!tab.NavigatedTo(shellItem.Path, shellItem.IDL))
				{
					ErrorDialog.ShowOnNavigationCanceled(shellItem.Path, false, this.hwndExplorer);
					return false;
				}
				this.tabControl.SelectTab(tab);
			}
			if (lst != null)
			{
				for (int j = 1; j < lst.Count; j++)
				{
					using (ShellItem shellItem3 = new ShellItem(lst[j], false))
					{
						this.tabManager.OpenNewTab(shellItem3, true, false, -1, null);
					}
				}
			}
			return true;
		}

		void BanishTab(QTabItem tabCloned, IList<ItemIDList> idls = null)
		{
			foreach (QTTabBarClass qttabBarClass in InstanceManager.TabBars)
			{
				if (qttabBarClass != this)
				{
					this.ReparentTab(tabCloned, qttabBarClass, idls);
					return;
				}
			}
			List<ItemIDList> list = new List<ItemIDList>();
			list.Add((ItemIDList)tabCloned.CurrentIDL);
			if (idls != null)
			{
				list.AddRange(idls);
			}
			QTTabBarClass.tabToReparentingNewWindow = tabCloned;
			ExplorerOpener.Perform(list, this.TargetView, null, 0, false, false);
		}

		void NavigateToFirstOrLast(bool fBack)
		{
			LogData[] array = fBack ? this.CurrentTab.NavigationLog.GetLogBack() : this.CurrentTab.NavigationLog.GetLogForward();
			if (array.Length > (fBack ? 1 : 0))
			{
				this.CurrentTab.Travel(fBack, array.Length - (fBack ? 1 : 0), false);
			}
		}

		public override void GoUpOneLevel()
		{
			if (this.CurrentTab.CurrentIDL.Length > 2)
			{
				if (this.CurrentTab.Locked)
				{
					using (ShellItem shellItem = new ShellItem(this.CurrentTab.CurrentIDL, false))
					{
						using (ShellItem parent = shellItem.Parent)
						{
							this.OnNavigateToWithPreprocess(this.CurrentTab, parent, null);
							return;
						}
					}
				}
				this.explorerManager.OnGoingUp();
				SBSP sbsp = SBSP.SAMEBROWSER | SBSP.PARENT | SBSP.NOAUTOSELECT;
				MCR.SUCCEEDED(this.shellBrowser.BrowseObject(IntPtr.Zero, (Config.Get(Scts.PlaySoundOnNavigation) == 2) ? (sbsp | SBSP.PLAYNOSOUND) : sbsp));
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
						if (parent.Available && tab.NavigatedTo(parent.Path, parent.IDL))
						{
							tab.Activate();
						}
					}
				}
			}
		}

		void CancelFailedNavigation(QTabItem tab, string path, bool fRestoreSelection, bool fShowMsg)
		{
			if (tab.Status.HasFlag(TabStatus.Created) || tab.Status.HasFlag(TabStatus.Cloned) || tab.Status == TabStatus.Loaded)
			{
				if (fShowMsg)
				{
					ErrorDialog.ShowOnNavigationCanceled(path, this.tabControl.TabCount == 1, this.hwndExplorer);
				}
				int num = 1;
				if (Config.Bool(Scts.CloseFailedTab))
				{
					this.tabManager.Close(tab, true, true, false, false);
					num = 0;
				}
				if (this.tabControl.TabCount != num)
				{
					this.explorerManager.SyncTabBarAndCommandBars(BuiltinButtonRefreshes.TravelBack | BuiltinButtonRefreshes.TravelForward | BuiltinButtonRefreshes.CloseLeft | BuiltinButtonRefreshes.CloseRight | BuiltinButtonRefreshes.CloseAllButActive | BuiltinButtonRefreshes.CloseActive | BuiltinButtonRefreshes.CloseWindow, BuiltinButtonRefreshSource.Default, null);
					return;
				}
				if (this.lstReplacedTabsTmp == null || this.lstReplacedTabsTmp.Count <= 0)
				{
					WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.CloseWindow);
					return;
				}
				this.tabControl.Tabs.AddRange(this.lstReplacedTabsTmp.ToArray());
				this.lstReplacedTabsTmp.Clear();
				QTabItem nextTab = this.tabManager.GetNextTab(-1);
				if (nextTab != null && nextTab != tab)
				{
					this.tabControl.SelectTab(nextTab);
					return;
				}
			}
			else
			{
				if (fShowMsg)
				{
					ErrorDialog.ShowOnNavigationCanceled(path, false, this.hwndExplorer);
				}
				if (tab.Status.HasFlag(TabStatus.GoneBack))
				{
					this.RollbackFailedLogTravelling(tab, path, true, tab.RollBacks, false);
				}
				else if (tab.Status.HasFlag(TabStatus.GoneForward))
				{
					this.RollbackFailedLogTravelling(tab, path, false, tab.RollBacks, false);
				}
				else if (tab.Status.HasFlag(TabStatus.Loaded))
				{
					this.RollbackFailedLogTravelling(tab, path, false, 1, false);
				}
				if (fRestoreSelection)
				{
					if (tab.Status.HasFlag(TabStatus.SelectionPending))
					{
						QTabItem nextTab2 = this.tabManager.GetNextTab(-1);
						if (nextTab2 != null)
						{
							this.tabControl.SelectTab(nextTab2);
						}
					}
					else
					{
						this.tabControl.SelectTabDirectly(tab, true);
					}
				}
				if (tab == this.CurrentTab)
				{
					tab.Status = TabStatus.None;
					return;
				}
				tab.Status = TabStatus.Loaded;
			}
		}

		void RollbackFailedLogTravelling(QTabItem tab, string failedPath, bool fRollBackForward, int countRollback, bool fShowMsg)
		{
			if (fShowMsg)
			{
				ErrorDialog.ShowOnNavigationCanceled(failedPath, false, this.hwndExplorer);
			}
			if (fRollBackForward)
			{
				tab.GoForward(countRollback);
			}
			else
			{
				tab.GoBackward(countRollback);
			}
			if (tab == this.tabManager.ActiveTab)
			{
				tab.Status = TabStatus.None;
				return;
			}
			tab.Status = TabStatus.Loaded;
		}

		internal override bool InvokeCommand(CommandInfo info)
		{
			if (this.CurrentTab == null)
			{
				return false;
			}
			bool fScripting = false;
			if (this.ActiveView.Navigating)
			{
				if (!info.Scripting)
				{
					return false;
				}
				fScripting = true;
			}
			bool result;
			if (base.InvokeCommandBase(info, out result))
			{
				return result;
			}
			Keys modifierKeys = Control.ModifierKeys;
			BarCommand command = info.Command;
			if (command <= BarCommand.ReplaceByGroup)
			{
				switch (command)
				{
				case BarCommand.GoBack:
				case BarCommand.GoForward:
				{
					base.ThrowIfBusy(fScripting);
					bool fBack = info.Command == BarCommand.GoBack;
					bool fNoViewActivate = info.Options.HasFlag(BarCommandOptions.NoFocusView);
					if (info.Mia == null)
					{
						this.CurrentTab.Travel(fBack, info.Int + 1, fNoViewActivate);
						return true;
					}
					if (modifierKeys != Keys.Shift)
					{
						if (modifierKeys == Keys.Control)
						{
							LogData logAt = this.CurrentTab.NavigationLog.GetLogAt(info.Mia.IsBack, info.Mia.Index);
							if (logAt == null || logAt.IsEmpty)
							{
								return true;
							}
							using (ShellItem shellItem = new ShellItem(logAt.IDL, false))
							{
								base.OpenNewWindow(shellItem);
								return true;
							}
						}
						this.CurrentTab.Travel(fBack, info.Mia.Index, fNoViewActivate);
						return true;
					}
					QTabItem qtabItem = this.tabManager.Clone(this.CurrentTab, null, false, -1);
					if (qtabItem != null)
					{
						qtabItem.Travel(fBack, info.Mia.Index, fNoViewActivate);
						return true;
					}
					return true;
				}
				case BarCommand.GoBackToFirst:
					base.ThrowIfBusy(fScripting);
					this.NavigateToFirstOrLast(true);
					return true;
				case BarCommand.GoForwardToLast:
					base.ThrowIfBusy(fScripting);
					this.NavigateToFirstOrLast(false);
					return true;
				case BarCommand.Branch:
				{
					base.ThrowIfBusy(fScripting);
					int index = (info.Mia == null) ? info.Int : info.Mia.Index;
					base.NavigateBranches(this.CurrentTab, index);
					return true;
				}
				case BarCommand.NewTab:
				{
					base.ThrowIfBusy(fScripting);
					CommandInfo commandInfo = new CommandInfo(BarCommand.NewTabAt, info.IDL, info.Options, -1, CommandReturnType.None);
					this.InvokeCommand(commandInfo);
					info.ReturnInt32 = commandInfo.ReturnInt32;
					return true;
				}
				case BarCommand.NewTabAt:
					using (ShellItem shellItem2 = ShellItem.Strict(info.ItemIDList, this.hwndExplorer))
					{
						if (shellItem2.Available)
						{
							if (!shellItem2.IsReadyIfDrive)
							{
								ErrorDialog.ShowOnDriveError(shellItem2.Path, this.hwndExplorer);
								return true;
							}
							bool flag = info.Options.HasFlag(BarCommandOptions.IgnoreModKeys);
							if (flag || (modifierKeys & Keys.Control) == Keys.None)
							{
								base.ThrowIfBusy(fScripting);
								bool flag2 = info.Options.HasFlag(BarCommandOptions.Activate);
								bool fForceNew = info.Options.HasFlag(BarCommandOptions.New);
								bool flag3 = info.Options.HasFlag(BarCommandOptions.NoActivate);
								if (info.Options.HasFlag(BarCommandOptions.NoFocusView))
								{
									ExplorerManager.fNowActivateNofocusExpected = true;
								}
								info.ReturnInt32 = this.tabManager.OpenNewTab(shellItem2, flag3 || (!flag && !flag2 && (modifierKeys & Keys.Shift) == Keys.Shift), fForceNew, info.Int, null);
								ExplorerManager.fNowActivateNofocusExpected = false;
								return true;
							}
							base.OpenNewWindow(shellItem2);
							info.ReturnInt32 = -1;
							return true;
						}
						else
						{
							using (ShellItem shellItem3 = new ShellItem(info.IDL, false))
							{
								ErrorDialog.ShowOnNavigationCanceled(shellItem3.DisplayName, false, this.hwndExplorer);
								return true;
							}
						}
					}
					break;
				case BarCommand.NewWindow:
					break;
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
					return true;
				case BarCommand.OpenInPlace:
					goto IL_581;
				case BarCommand.NavigateTabTo:
					goto IL_63C;
				case BarCommand.CloseTabByID:
					goto IL_6EB;
				case BarCommand.CloseTab:
					base.ThrowIfBusy(fScripting);
					if (info.Int == 65540)
					{
						this.CloseTabAuto(this.CurrentTab);
						return true;
					}
					if (info.Int == 65542)
					{
						base.CloseAllButCurrentTab();
						return true;
					}
					if (info.Int == 65543)
					{
						base.CloseLeftRight(true, -1);
						return true;
					}
					if (info.Int == 65544)
					{
						base.CloseLeftRight(false, -1);
						return true;
					}
					if (this.tabControl.IsValidIndex(info.Int))
					{
						this.CloseTabAuto(this.tabControl.Tabs[info.Int]);
						return true;
					}
					return true;
				case BarCommand.CloseAllButOne:
				case BarCommand.CloseAllButOneByID:
					base.ThrowIfBusy(fScripting);
					if (info.Command == BarCommand.CloseAllButOneByID)
					{
						info.Tab = ((info.Int == -1) ? this.CurrentTab : this.tabControl.GetTabFromID(info.Int));
						if (info.Tab == null)
						{
							return true;
						}
					}
					if (info.Tab != null && this.tabControl.Tabs.Contains(info.Tab))
					{
						QTabItem qtabItem2 = null;
						foreach (QTabItem qtabItem3 in this.tabControl.Tabs)
						{
							if (qtabItem3 != info.Tab)
							{
								if (qtabItem3 == this.CurrentTab)
								{
									qtabItem2 = this.CurrentTab;
								}
								else
								{
									this.tabManager.Close(qtabItem3, false, false, false, false);
								}
							}
						}
						if (qtabItem2 != null && !this.ActiveView.Navigating)
						{
							this.tabManager.Close(qtabItem2, false, false, false, false);
						}
						info.ReturnBoolean = true;
						return true;
					}
					return true;
				default:
					if (command != BarCommand.Group)
					{
						if (command != BarCommand.ReplaceByGroup)
						{
							return true;
						}
						if (!string.IsNullOrEmpty(info.Str))
						{
							base.ThrowIfBusy(fScripting);
							this.ReplaceByGroup(info.Str.AsArray<string>());
							return true;
						}
						if (info.Strs != null)
						{
							base.ThrowIfBusy(fScripting);
							this.ReplaceByGroup(info.Strs);
							return true;
						}
						return true;
					}
					else
					{
						base.ThrowIfBusy(fScripting);
						bool flag4 = info.Options.HasFlag(BarCommandOptions.IgnoreModKeys);
						bool fNewWindow = info.Options.HasFlag(BarCommandOptions.Window) || (!flag4 && (modifierKeys & Keys.Control) == Keys.Control);
						bool blockSelecting = info.Options.HasFlag(BarCommandOptions.NoActivate) || (!flag4 && (modifierKeys & Keys.Shift) == Keys.Shift);
						if (!string.IsNullOrEmpty(info.Str))
						{
							this.OpenGroups(info.Str.AsArray<string>(), fNewWindow, blockSelecting, false, -1, false);
							return true;
						}
						if (info.Strs != null && info.Strs.Length != 0)
						{
							this.OpenGroups(info.Strs, fNewWindow, blockSelecting, false, -1, false);
							return true;
						}
						return true;
					}
					break;
				}
				using (ShellItem shellItem4 = new ShellItem(ShellMethods.IsIDLNullOrEmpty(info.IDL) ? this.CurrentTab.CurrentIDL : info.IDL, false))
				{
					base.OpenNewWindow(shellItem4);
					return true;
				}
				IL_581:
				base.ThrowIfBusy(fScripting);
				using (ShellItem shellItem5 = ShellItem.Strict(info.ItemIDList, this.hwndExplorer))
				{
					if (shellItem5.Available)
					{
						if (shellItem5.IsReadyIfDrive)
						{
							if (info.Options.HasFlag(BarCommandOptions.NoFocusView))
							{
								ExplorerManager.fNowActivateNofocusExpected = true;
							}
							this.OnNavigateToWithPreprocess(this.CurrentTab, shellItem5, null);
							ExplorerManager.fNowActivateNofocusExpected = false;
							return true;
						}
						ErrorDialog.ShowOnDriveError(shellItem5.Path, this.hwndExplorer);
						return true;
					}
					else
					{
						using (ShellItem shellItem6 = new ShellItem(info.IDL, false))
						{
							ErrorDialog.ShowOnNavigationCanceled(shellItem6.DisplayName, false, this.hwndExplorer);
							return true;
						}
					}
				}
				IL_63C:
				base.ThrowIfBusy(fScripting);
				QTabItem tabFromIDOrDefault = this.tabControl.GetTabFromIDOrDefault(info.Int);
				if (tabFromIDOrDefault == null)
				{
					return true;
				}
				try
				{
					using (ShellItem shellItem7 = new ShellItem(info.IDL, false))
					{
						if (shellItem7.Available)
						{
							if (tabFromIDOrDefault == this.CurrentTab)
							{
								this.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem7.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
							}
							else
							{
								tabFromIDOrDefault.NavigatedTo(shellItem7.Path, shellItem7.IDL);
								if (info.Bool)
								{
									this.InvokeCommand(new CommandInfo(BarCommand.ActivateTabByID, info.Int, (BarCommandOptions)0));
								}
							}
							info.ReturnBoolean = true;
						}
					}
					return true;
				}
				catch (Exception)
				{
					return true;
				}
				IL_6EB:
				base.ThrowIfBusy(fScripting);
				this.CloseTabAuto(this.tabControl.GetTabFromIDOrDefault(info.Int));
				info.ReturnInt32 = this.tabControl.TabCount;
			}
			else if (command != BarCommand.ToggleTabBarUpDown)
			{
				if (command != BarCommand.ShowMenuFor)
				{
					if (command == BarCommand.NotifyDoubleClick)
					{
						this.OnMouseDoubleClick(new MouseEventArgs(MouseButtons.Left, 0, 0, 0, 0));
					}
				}
				else if (Enum.IsDefined(typeof(MenuKind), info.Int))
				{
					switch (info.Int)
					{
					case 0:
						base.ShowActiveTabMenu();
						break;
					case 1:
					case 7:
					case 8:
					case 9:
						if (info.Options.HasFlag(BarCommandOptions.MousePosition))
						{
							this.contextMenuBar.Show(Control.MousePosition);
						}
						else
						{
							ReflectionUtil.SetShowUnderlines();
							this.contextMenuBar.Show(base.PointToScreen(new Point(QEnvironment.RightToLeft ? base.Width : 0, base.Height)));
						}
						break;
					case 6:
						this.ShowCurrentHistoryMenu();
						break;
					}
				}
			}
			else
			{
				bool isBottomBar = this.IsBottomBar;
				this.explorerManager.Toolbars.Show(isBottomBar ? Toolbar.TabBar : Toolbar.BottomTabBar, true, false);
				info.ReturnBoolean = isBottomBar;
			}
			return true;
		}

		internal override bool HandleTabClickEvent(QTabItem clickedTab, MouseButtons mb, bool fDoubleClick = false)
		{
			int num = UserEvents.GetInteractiveValueFrom(mb, UserEvents.TabClick, UserEvents.TabMiddleClick, UserEvents.TabRightClick, UserEvents.TabDoubleClick, fDoubleClick, false);
			if (UserEvents.IsIndexPersistentID(num))
			{
				UserEvents.Fire(num, this.explorerManager, clickedTab, UserEvents.MakeTabClickEventSource(mb, fDoubleClick), TargetView.Default);
				return true;
			}
			if (fDoubleClick && num > 8)
			{
				num += 3;
			}
			switch (num)
			{
			case 0:
				this.CloseTabAuto(clickedTab);
				return true;
			case 1:
				this.GoUpOneLevel(clickedTab);
				return true;
			case 2:
				clickedTab.Locked = !clickedTab.Locked;
				if (clickedTab.Locked && this.CurrentTab != null && !this.CurrentTab.Locked && Config.Bool(Scts.LockedTabPreventsSelectionChange))
				{
					this.tabControl.SelectTab(clickedTab);
					return true;
				}
				return true;
			case 3:
				this.tabContextMenued = clickedTab;
				this.contextMenuTab.Show(Control.MousePosition);
				return true;
			case 4:
				using (ShellItem shellItem = new ShellItem(clickedTab.CurrentIDL, true))
				{
					base.OpenNewWindow(shellItem);
				}
				if (Config.Bool(Scts.CloseTabOnSeparated) != (Control.ModifierKeys & Keys.Shift) > Keys.None)
				{
					this.tabManager.Close(clickedTab, false, false, false, true);
					return true;
				}
				return true;
			case 5:
				this.tabManager.Clone(clickedTab, null, Config.Bool(Scts.ActivateNewTab), -1);
				return true;
			case 6:
				ShellMethods.SetStringClipboard(clickedTab.CurrentPath, true);
				return true;
			case 7:
				ShellMethods.ShowProperties(clickedTab.CurrentIDL, this.hwndExplorer);
				return true;
			case 8:
				this.tabControl.PerformFocusedFolderIconClick(false, false);
				return true;
			case 9:
			case 10:
			case 11:
				using (ShellItem shellItem2 = new ShellItem(clickedTab.CurrentIDL, true))
				{
					IList<string> selectionString = this.explorerManager.View.GetSelectionString(true);
					string str = (selectionString.Count == 1) ? selectionString[0] : StringResources.PluralizeWithFormat(StringResources.Global._Global[0], selectionString.Count);
					ValueSelector valueSelector = new ValueSelector(num, new int[]
					{
						9,
						10,
						11
					});
					if (ShellFileOperation.CopySelection(this.shellBrowser, shellItem2, valueSelector.Select<FileOperationVerb>(new FileOperationVerb[]
					{
						FileOperationVerb.Copy,
						FileOperationVerb.Move,
						FileOperationVerb.Link
					})))
					{
						base.ShowTabInformation(clickedTab, str, valueSelector.Select<string>(new string[]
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
				if (this.explorerManager.Toolbars.IsThirdViewBarAvailable)
				{
					this.explorerManager.Toolbars.ThirdViewBar.ReparentTab(clickedTab);
				}
				else
				{
					this.explorerManager.PendingTabExtraView = clickedTab;
				}
				this.explorerManager.Toolbars.ShowThirdView(true);
				if (this.tabManager.Count != 1)
				{
					this.CloseTabAuto(clickedTab);
					return true;
				}
				return true;
			case 14:
			{
				QSecondViewBar qsecondViewBar;
				if (this.explorerManager.Toolbars.TryGetAvailableExtraViewBar(this.explorerManager.Toolbars.GetTheOtherView(TargetView.Default), out qsecondViewBar))
				{
					qsecondViewBar.ReparentTab(clickedTab);
					this.explorerManager.Toolbars.ShowExtraView(qsecondViewBar.TargetView, true);
				}
				else
				{
					this.explorerManager.PendingTabExtraView = clickedTab;
					if (Config.Bool(Scts.ExtraViewPriority))
					{
						this.explorerManager.Toolbars.ShowThirdView(true);
					}
					else
					{
						this.explorerManager.Toolbars.ShowSecondView(true);
					}
				}
				if (this.tabManager.Count != 1)
				{
					this.CloseTabAuto(clickedTab);
					return true;
				}
				return true;
			}
			case 15:
			case 16:
				base.ClipboardTab(clickedTab, num == 16);
				return true;
			case 17:
				base.PasteToTab(clickedTab);
				return true;
			case 18:
			case 19:
				base.DeleteTab(clickedTab, num == 19);
				return true;
			default:
				return true;
			}
			if (this.explorerManager.Toolbars.IsSecondViewBarAvailable)
			{
				this.explorerManager.Toolbars.SecondViewBar.ReparentTab(clickedTab);
			}
			else
			{
				this.explorerManager.PendingTabExtraView = clickedTab;
			}
			this.explorerManager.Toolbars.ShowSecondView(true);
			if (this.tabManager.Count != 1)
			{
				this.CloseTabAuto(clickedTab);
			}
			return true;
		}

		internal override bool HandleBarClickEvent(MouseButtons mb, bool fDoubleClick = false)
		{
			int interactiveValueFrom = UserEvents.GetInteractiveValueFrom(mb, null, UserEvents.TabBarMiddleClick, UserEvents.TabBarRightClick, UserEvents.TabBarDoubleClick, fDoubleClick, false);
			if (UserEvents.IsIndexPersistentID(interactiveValueFrom))
			{
				UserEvents.Fire(interactiveValueFrom, this.explorerManager, this.TargetView, UserEvents.MakeTabBarClickEventSource(mb), TargetView.Default);
				return true;
			}
			switch (interactiveValueFrom)
			{
			case 0:
				this.GoUpOneLevel();
				break;
			case 1:
				this.explorerManager.BrowseFolder(null, TargetView.Default, false);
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
				this.tabManager.Clone(this.CurrentTab, null, Config.Bool(Scts.ActivateNewTab), -1);
				break;
			case 9:
				base.ActivateLast();
				break;
			default:
				return true;
			}
			return true;
		}

		internal void ShowCurrentHistoryMenu()
		{
			bool canNavigateBackward = this.CurrentTab.NavigationLog.CanNavigateBackward;
			bool canNavigateForward = this.CurrentTab.NavigationLog.CanNavigateForward;
			if (canNavigateBackward || canNavigateForward)
			{
				RECT rect;
				PInvoke.GetWindowRect(this.travelToolbarWindowSubclass.Handle, out rect);
				base.travelLogDropDownItem_DropDownOpening(this.buttonNavHistoryMenu, new EventArgs());
				this.buttonNavHistoryMenu.DropDown.Show(new Point(rect.left - 2, rect.bottom + 1));
				return;
			}
			SystemSounds.Asterisk.Play2();
		}

		void SaveSelectedItems(QTabItem tab)
		{
			if (tab == null || tab.CurrentLogData == null || tab.IsClosed)
			{
				return;
			}
			byte[] focused;
			ItemIDList selectionMark;
			List<byte[]> selectionIDL = this.ActiveView.GetSelectionIDL(out focused, out selectionMark, false);
			if (!this.ActiveView.VistaLayout)
			{
				selectionMark = null;
				if (selectionIDL.Count > 0 && this.explorerManager.PreviousMarkedItem != null)
				{
					using (ShellItem shellItem = this.ActiveView.ShellItem)
					{
						IShellFolder shellFolder = shellItem.ShellFolder;
						for (int i = 0; i < selectionIDL.Count; i++)
						{
							if (ShellMethods.CompareIDs(selectionIDL[i], this.explorerManager.PreviousMarkedItem, shellFolder) == 0)
							{
								byte[] item = selectionIDL[i];
								selectionIDL.RemoveAt(i);
								selectionIDL.Add(item);
								selectionMark = this.explorerManager.PreviousMarkedItem;
								break;
							}
						}
						if (shellFolder != null)
						{
							Marshal.ReleaseComObject(shellFolder);
						}
					}
				}
			}
			tab.SetSelectedItems(selectionIDL, focused, selectionMark);
		}

		void RestoreSelectedItems(byte[] idl)
		{
			byte[] idlToFocus;
			ItemIDList selectionMark;
			List<byte[]> selection = this.CurrentTab.GetSelectedItems(out idlToFocus, out selectionMark);
			if (selection != null)
			{
				this.explorerManager.PreviousMarkedItem = selectionMark;
				if (this.explorerManager.View.VistaLayout && ShellItem.IsUnderLibrary(idl))
				{
					Task.Factory.StartNew(delegate()
					{
						Thread.Sleep(200);
					}).ContinueWith<bool>((Task t) => this.shellBrowser.TrySetSelection(selection, idlToFocus, selectionMark), TaskScheduler.FromCurrentSynchronizationContext());
					return;
				}
				this.shellBrowser.TrySetSelection(selection, idlToFocus, selectionMark);
			}
		}

		internal void RefreshTabBar()
		{
			base.SuspendLayout();
			this.tabControl.SuspendTabLayout(false);
			try
			{
				this.tabControl.RefreshOptions(false);
				if (Config.Positive(Scts.ShowNavigationButtons))
				{
					if (this.toolStrip == null)
					{
						base.InitializeNavButtons(true, Config.Get(Scts.ShowNavigationButtons), false);
						this.buttonNavHistoryMenu.Enabled = (this.navBtnsFlag != 0);
						base.Controls.Add(this.toolStrip);
					}
					else
					{
						this.toolStrip.SuspendLayout();
					}
					this.toolStrip.Dock = ((Config.Get(Scts.ShowNavigationButtons) == 0) ? DockStyle.Right : DockStyle.Left);
					this.toolStrip.ShowItemToolTipsEx = Config.Bool(Scts.ShowTooltip);
					this.toolStrip.ResumeLayout(false);
					this.toolStrip.PerformLayout();
				}
				else if (this.toolStrip != null)
				{
					this.toolStrip.Dock = DockStyle.None;
				}
				if (this.IsBottomBar)
				{
					PInvoke.InvalidateRect(this.hwndRebar, IntPtr.Zero, true);
					if (this.baseBarWindowSubclass != null)
					{
						PInvoke.InvalidateRect(this.baseBarWindowSubclass.Handle, IntPtr.Zero, true);
					}
				}
				foreach (QTabItem qtabItem in this.tabControl.Tabs)
				{
					if (qtabItem.Group != null)
					{
						GroupItemInfo group = null;
						GroupManager.TryGet(qtabItem.Group.Name, out group);
						qtabItem.Group = group;
					}
				}
				this.StayAboveDefaultView();
			}
			finally
			{
				this.tabControl.ResumeTabLayout();
				base.ResumeLayout(true);
				this.tabControl.EnsureVisible(this.CurrentTab);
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
			if (this.CurrentTab == null || !this.CurrentTab.Locked)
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
			if (mask.HasFlag(BuiltinButtonRefreshes.DisableGoUpOneLevel) && this.CurrentTab != null && this.CurrentTab.CurrentIDL != null && this.CurrentTab.CurrentIDL.Length == 2)
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.DisableGoUpOneLevel;
			}
			return builtinButtonRefreshes;
		}

		void SyncToolbarTravelButton()
		{
			IntPtr intPtr = (IntPtr)65537;
			IntPtr intPtr2 = (IntPtr)65536;
			bool flag = (this.navBtnsFlag & 1) != 0;
			bool flag2 = (this.navBtnsFlag & 2) != 0;
			PInvoke.SendMessage(this.hwndTravelToolbar, 1025, (IntPtr)256, flag ? intPtr : intPtr2);
			PInvoke.SendMessage(this.hwndTravelToolbar, 1025, (IntPtr)257, flag2 ? intPtr : intPtr2);
			PInvoke.SendMessage(this.hwndTravelToolbar, 1025, (IntPtr)258, (flag || flag2) ? intPtr : intPtr2);
		}

		void SyncTravelState()
		{
			if (this.CurrentTab == null)
			{
				return;
			}
			this.navBtnsFlag = ((this.CurrentTab.NavigationLog.CanNavigateBackward ? 1 : 0) | (this.CurrentTab.NavigationLog.CanNavigateForward ? 2 : 0));
			if (Config.Positive(Scts.ShowNavigationButtons) && this.toolStrip != null)
			{
				this.buttonBack.Enabled = ((this.navBtnsFlag & 1) != 0);
				this.buttonForward.Enabled = ((this.navBtnsFlag & 2) != 0);
				this.buttonNavHistoryMenu.Enabled = (this.navBtnsFlag != 0);
				this.buttonBack.ToolTipText = this.MakeTravelBtnTooltipText(true);
				this.buttonForward.ToolTipText = this.MakeTravelBtnTooltipText(false);
			}
			this.SyncToolbarTravelButton();
			this.explorerManager.SyncTabBarAndCommandBars(BuiltinButtonRefreshes.DisableGoUpOneLevel, BuiltinButtonRefreshSource.Default, null);
			this.tabControl.OnTabLayoutChanged(TabLayoutChanges.ActivePosition | TabLayoutChanges.ActiveHistory | TabLayoutChanges.TabText);
		}

		public Rectangle BasebarRect
		{
			get
			{
				if (this.IsBottomBar && this.baseBarWindowSubclass != null)
				{
					return PInvoke.GetWindowRect(this.baseBarWindowSubclass.Handle);
				}
				return Rectangle.Empty;
			}
		}

		[ComRegisterFunction]
		static void Register(Type t)
		{
			string text = t.GUID.ToString("B");
			string value = QEnvironment.IsJapanese ? "QT タブ バー" : "QTTabBar";
			using (RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey("CLSID\\" + text))
			{
				registryKey.SetValue(null, value);
				registryKey.SetValue("MenuText", value);
				registryKey.SetValue("HelpText", value);
			}
			using (RegistryKey registryKey2 = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Internet Explorer\\Toolbar"))
			{
				registryKey2.SetValue(text, "QTTabBar");
			}
			try
			{
				using (RegistryKey registryKey3 = Registry.ClassesRoot.CreateSubKey("CLSID"))
				{
					registryKey3.DeleteSubKeyTree("{D2BF470E-ED1C-487F-A555-2BD8835EB6CE}", false);
				}
				Registry.ClassesRoot.DeleteSubKeyTree("QTTabBarLib.QTDesktopTool", false);
			}
			catch
			{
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
				using (RegistryKey registryKey2 = Registry.ClassesRoot.OpenSubKey("CLSID", true))
				{
					registryKey2.DeleteSubKeyTree(text, false);
				}
			}
			catch
			{
			}
		}

		internal override void Filter(string str)
		{
		}

		QTabItem CurrentTab;

		List<QTabItem> lstReplacedTabsTmp;

		bool fNavigatedByTabSelection;

		bool fSelectionChangedEventPending;

		bool fTabSelectingGuard;

		volatile bool fFirstNavigationCompleted;

		static volatile bool fEndSessionHandled;

		bool fStartUpsSkipped;

		volatile bool fClosingDW;

		bool fSuppressTabCountChanged;

		static List<LogData> lstEndSession;

		static List<bool> lstEndSessionLocked;

		static List<GroupItemInfo> lstEndSessionGroups;

		IShellBrowser shellBrowser;

		WindowSubclass travelToolbarWindowSubclass;

		WindowSubclass rebarWindowSubclass;

		WindowSubclass baseBarWindowSubclass;

		WindowSubclass upButtonWindowSubclass;

		IntPtr hwndTravelToolbar;

		IntPtr hwndUpButtonToolbar;

		SubDirTip subDirTip;

		List<ToolStripItem> lstPluginMenuItems_Tab;

		List<ToolStripItem> lstPluginMenuItems_Bar;

		string[] openingGrps;

		static QTabItem tabToReparentingNewWindow;

		sealed class TabManagerFirst : TabManagerBase
		{
			public TabManagerFirst(QTTabBarClass tabBar) : base(tabBar.tabControl)
			{
				this.tabBar = tabBar;
			}

			public override QTabItem Open(ShellItem shellItem, int insertPos = -1)
			{
				QTabItem qtabItem = new QTabItem(PathString.MakeDisplayText(shellItem.Path, shellItem.IDL, 64, true), this.tabControl);
				qtabItem.NavigatedTo(shellItem.Path, shellItem.IDL);
				qtabItem.ToolTipText = PathString.MakeTooltipText(shellItem.Path, shellItem.IDL);
				if (insertPos < 0)
				{
					this.Add(qtabItem);
				}
				else
				{
					if (insertPos > this.tabControl.TabCount)
					{
						insertPos = this.tabControl.TabCount;
					}
					this.tabControl.Tabs.Insert(insertPos, qtabItem);
				}
				RecentTabManager.AddOnOpen(new LogData[]
				{
					new LogData(shellItem.IDL, shellItem.Path)
				}, TargetView.Default);
				return qtabItem;
			}

			public override void OpenWindow(ShellItem shellItem)
			{
				this.tabBar.OpenNewWindow(shellItem);
			}

			public override void Add(QTabItem tab)
			{
				if (this.tabBar.fUnderStartUpProcess)
				{
					base.AddCoreStartUp(tab);
					return;
				}
				base.AddCore(tab);
			}

			public override void Insert(int index, QTabItem tab)
			{
				if (index < 0 || this.tabControl.TabCount < index)
				{
					base.AddCore(tab);
					return;
				}
				this.tabControl.Tabs.Insert(index, tab);
			}

			public override bool Close(QTabItem tabClosing, bool fIgnoreLock = false, bool fNoSaveSync = false, bool fNoAddToStack = false, bool fNoCloseLast = false)
			{
				if (tabClosing == null || (!fIgnoreLock && tabClosing.Locked) || (fNoCloseLast && this.tabControl.TabCount == 1) || (tabClosing.IsDefault && this.tabControl.TabCount == 1 && QTTabBarClass.NoCloseDefaultTab()) || tabClosing.Fixed)
				{
					return false;
				}
				int num = this.tabControl.Tabs.IndexOf(tabClosing);
				if (num == -1)
				{
					return false;
				}
				bool flag = tabClosing == this.tabBar.CurrentTab;
				if (!fNoSaveSync)
				{
					RecentTabManager.AddOnClose(new LogData[]
					{
						tabClosing.CurrentLogData
					}, true, IntPtr.Zero, TargetView.Default);
				}
				this.tabControl.Tabs.Remove(tabClosing);
				tabClosing.OnClose();
				if (!fNoAddToStack)
				{
					this.stckClosedTabs.Push(Tuple.Create<QTabItem[], int>(tabClosing.AsArray<QTabItem>(), flag ? 0 : -1));
				}
				if (flag)
				{
					this.tabBar.CurrentTab = null;
					if (this.tabControl.TabCount > 0)
					{
						this.tabControl.SelectTab(base.GetNextTab(num));
					}
					else if (Config.Bool(Scts.UseDefaultTab))
					{
						using (ShellItem shellItem = new ShellItem(Config.DefaultTabLocation, false))
						{
							if (shellItem.Available)
							{
								bool value = Config.Bool(Scts.ActivateNewTab);
								Config.Set(Scts.ActivateNewTab, true);
								base.OpenNewTab(shellItem, false, true, -1, null);
								Config.Set(Scts.ActivateNewTab, value);
								if (this.tabBar.CurrentTab != null)
								{
									this.tabBar.CurrentTab.IsDefault = true;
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
						QTabItem qtabItem = tab.Duplicate(false);
						if (fSelect && this.tabBar.CanNotActivateAnotherTab)
						{
							foreach (QTTabBarClass qttabBarClass in InstanceManager.TabBars)
							{
								if (qttabBarClass != this.tabBar)
								{
									if (shellItem.Available)
									{
										qtabItem.NavigatedTo(shellItem.Path, idl);
									}
									this.tabBar.ReparentTab(qtabItem, qttabBarClass, null);
									return null;
								}
							}
							QTTabBarClass.tabToReparentingNewWindow = qtabItem;
							if (shellItem.Available)
							{
								this.OpenWindow(shellItem);
							}
							else
							{
								using (ShellItem shellItem2 = new ShellItem(qtabItem.CurrentIDL, false))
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
								this.tabControl.Tabs.Insert(insertPos, qtabItem);
							}
							else if (insertPos == -2)
							{
								if (this.tabControl.SelectedIndex != -1)
								{
									this.tabControl.Tabs.Insert(this.tabControl.SelectedIndex, qtabItem);
								}
								else
								{
									this.Add(qtabItem);
								}
							}
							else
							{
								this.Add(qtabItem);
							}
							if (shellItem.Available && shellItem.IsFolder)
							{
								qtabItem.NavigatedTo(shellItem.Path, shellItem.IDL);
								RecentTabManager.AddOnOpen(new LogData[]
								{
									new LogData(shellItem.IDL)
								}, TargetView.Default);
							}
							else
							{
								qtabItem.Status |= TabStatus.Loaded;
							}
							if (fSelect)
							{
								this.tabControl.SelectTab(qtabItem);
							}
							else
							{
								this.tabControl.Refresh();
							}
							result = qtabItem;
						}
					}
				}
				return result;
			}

			public override QTabItem ActiveTab
			{
				get
				{
					return this.tabBar.CurrentTab;
				}
				set
				{
				}
			}

			protected override TargetView TargetView
			{
				get
				{
					return TargetView.Default;
				}
			}

			protected override IntPtr DialogParentWindow
			{
				get
				{
					return this.tabBar.hwndExplorer;
				}
			}

			public override ShellItem CreateDefaultLocation()
			{
				return new ShellItem(Config.DefaultTabLocation, false);
			}

			QTTabBarClass tabBar;
		}
	}
}
