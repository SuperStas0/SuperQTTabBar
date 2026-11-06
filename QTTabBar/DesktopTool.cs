using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Schedulers;
using System.Windows.Forms;
using Microsoft.Win32;
using QTPlugin;
using QTPlugin.Interop;
using QTTabBarLib.Interop;
using SHDocVw;
using Shell32;

namespace QTTabBarLib
{
	sealed class DesktopTool : Control, IPreviewSourceWindow, ICommandInvokerWindow
	{
		public DesktopTool()
		{
			this.ReadSetting();
			this.InitializeComponent();
			this.InstallDesktopHook();
			DesktopTool.TitleMenuItem.DrawBackground = Config.Bool(Scts.Desktop_TitleBackground);
		}

		void InitializeComponent()
		{
			this.hwndThis = base.Handle;
			bool reorderEnabled = true;
			this.components_Taskbar = new Container();
			this.contextMenu = new FolderDropDownMenu(this.components_Taskbar, false, false, true, base.Handle, false, false, true);
			this.tmiLabel_Group = new DesktopTool.TitleMenuItem(MenuGenre.Group, true);
			this.tmiLabel_History = new DesktopTool.TitleMenuItem(MenuGenre.RecentlyClosedTab, true);
			this.tmiLabel_UserApp = new DesktopTool.TitleMenuItem(MenuGenre.Application, true);
			this.tmiLabel_RecentFile = new DesktopTool.TitleMenuItem(MenuGenre.RecentFile, true);
			this.tmiLabel_Desktop = new DesktopTool.TitleMenuItem(MenuGenre.DesktopContents, true);
			this.contextMenu.SuspendLayout();
			base.SuspendLayout();
			this.contextMenu.ProhibitedKey.Add("historyItem");
			this.contextMenu.ProhibitedKey.Add("recentItem");
			this.contextMenu.ProhibitedKey.Add("desktopItem");
			this.contextMenu.ReorderEnabled = reorderEnabled;
			this.contextMenu.Name = "Software\\Quizo\\QTTabBar\\AppLauncher";
			this.contextMenu.IDL = ShellItem.RootIDL;
			this.contextMenu.ImageList = Graphic.ImageList;
			this.contextMenu.IncrementalSelector = this.IncrementalSelector;
			this.contextMenu.Renamable = true;
			this.contextMenu.ItemClicked += this.dropDowns_ItemClicked;
			this.contextMenu.Opened += this.contextMenu_Opened;
			this.contextMenu.Closing += this.contextMenu_Closing;
			this.contextMenu.Closed += this.contextMenu_Closed;
			this.contextMenu.ReorderFinished += this.contextMenu_ReorderFinished;
			this.contextMenu.ItemRightClicked += this.dropDowns_ItemRightClicked;
			this.contextMenu.Renaming += this.contextMenu_Renaming;
			this.contextMenu.Renamed += this.contextMenu_Renamed;
			this.contextMenu.MouseLeave += this.contextMenu_MouseLeave;
			this.contextMenu.MenuScroll += this.contextMenu_MenuScroll;
			this.contextMenu.MenuMouseMove += this.contextMenu_MenuMouseMove;
			this.contextMenu.MenuDragMove += this.contextMenu_MenuDragMove;
			this.contextMenu.MenuMouseUpBeforeDragStart += this.contextMenu_MenuMouseUpBeforeDragStart;
			this.contextMenu.MenuMouseDown += this.contextMenu_MenuMouseDown;
			this.contextMenu.MenuMouseUp += this.contextMenu_MenuMouseUp;
			this.contextMenu.KeyUp += this.contextMenu_KeyUp;
			this.contextMenu.PreviewKeyDown += this.contextMenu_PreviewKeyDown;
			IntPtr handle = this.contextMenu.Handle;
			this.ddmrGroups = new DropDownMenuEx(this.components_Taskbar, true, false);
			this.ddmrGroups.ReorderEnabled = reorderEnabled;
			this.ddmrGroups.Renamable = true;
			this.ddmrGroups.ImageList = Graphic.ImageList;
			this.ddmrGroups.IncrementalSelector = this.IncrementalSelector;
			this.ddmrGroups.ReorderFinished += this.dropDowns_ReorderFinished;
			this.ddmrGroups.ItemClicked += this.dropDowns_ItemClicked;
			this.ddmrGroups.ItemRightClicked += this.dropDowns_ItemRightClicked;
			this.ddmrGroups.Renaming += MenuUtility.GroupMenu_Renaming;
			this.ddmrGroups.Renamed += MenuUtility.GroupMenu_Renamed;
			this.tmiGroup = new DesktopTool.TitleMenuItem(MenuGenre.Group, false);
			this.tmiGroup.DropDown = this.ddmrGroups;
			this.ddmrHistory = new DropDownMenuEx(this.components_Taskbar, true, false);
			this.ddmrHistory.ReorderEnabled = false;
			this.ddmrHistory.ImageList = Graphic.ImageList;
			this.ddmrHistory.IncrementalSelector = this.IncrementalSelector;
			this.ddmrHistory.ItemClicked += this.dropDowns_ItemClicked;
			this.ddmrHistory.ItemRightClicked += this.dropDowns_ItemRightClicked;
			this.tmiHistory = new DesktopTool.TitleMenuItem(MenuGenre.RecentlyClosedTab, false);
			this.tmiHistory.DropDown = this.ddmrHistory;
			this.ddmrUserapps = new DropDownMenuEx(this.components_Taskbar);
			this.ddmrUserapps.ReorderEnabled = reorderEnabled;
			this.ddmrUserapps.ImageList = Graphic.ImageList;
			this.ddmrUserapps.IncrementalSelector = this.IncrementalSelector;
			this.ddmrUserapps.Name = "Software\\Quizo\\QTTabBar\\AppLauncher";
			this.ddmrUserapps.Renamable = true;
			this.ddmrUserapps.Renaming += MenuUtility.ApplicationLauncherMenu_Renaming;
			this.ddmrUserapps.Renamed += MenuUtility.ApplicationLauncherMenu_Renamed;
			this.ddmrUserapps.ReorderFinished += this.dropDowns_ReorderFinished;
			this.ddmrUserapps.ItemClicked += this.dropDowns_ItemClicked;
			this.ddmrUserapps.ItemRightClicked += this.dropDowns_ItemRightClicked;
			this.tmiUserApp = new DesktopTool.TitleMenuItem(MenuGenre.Application, false);
			this.tmiUserApp.DropDown = this.ddmrUserapps;
			this.ddmrRecentFile = new DropDownMenuEx(this.components_Taskbar, false, false, false);
			this.ddmrRecentFile.ImageList = Graphic.ImageList;
			this.ddmrRecentFile.IncrementalSelector = this.IncrementalSelector;
			this.ddmrRecentFile.ItemClicked += this.dropDowns_ItemClicked;
			this.ddmrRecentFile.ItemRightClicked += this.dropDowns_ItemRightClicked;
			this.tmiRecentFile = new DesktopTool.TitleMenuItem(MenuGenre.RecentFile, false);
			this.tmiRecentFile.DropDown = this.ddmrRecentFile;
			this.ddmrDesktop = this.CreateSubDirTip().CreateDirectoryDropDown(ShellItem.RootIDL, SubFolderTipSource.DesktopContents, null, TargetView.Default);
			this.tmiDesktop = new DesktopTool.TitleMenuItem(MenuGenre.DesktopContents, false);
			this.tmiDesktop.DropDown = this.ddmrDesktop;
			this.RefreshStringResources();
			this.contextMenu.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			switch (msg)
			{
			case 32768:
				if (m.LParam != IntPtr.Zero)
				{
					this.RefreshStringResources();
				}
				this.OnSettingChanged();
				break;
			case 32769:
				if (this.contextMenu != null && this.contextMenu.IsHandleCreated)
				{
					m.Result = (IntPtr)(this.contextMenu.Visible ? 1 : 0);
				}
				return;
			case 32770:
				QTTabBarLib.Interop.PInvoke.InvalidateRect(this.hwndListView, IntPtr.Zero, true);
				return;
			default:
				if (msg == 48649)
				{
					this.OnSkinChanged();
				}
				break;
			}
			if (m.Msg == RegisteredMessage.ShowDesktopToolMenu)
			{
				if (!Enum.IsDefined(typeof(DesktopTool.PopUpMenuType), (int)m.WParam))
				{
					m.WParam = IntPtr.Zero;
				}
				Point popUpPoint = MCR.GET_POINT_LPARAM(m.LParam);
				popUpPoint.X += (QEnvironment.RightToLeft ? -1 : 1);
				if (m.WParam == IntPtr.Zero)
				{
					this.ShowMenu(popUpPoint);
				}
				else
				{
					this.ShowMenu(popUpPoint, (DesktopTool.PopUpMenuType)((int)m.WParam));
				}
			}
			else if (m.Msg == RegisteredMessage.ShowDesktopContentsMenu)
			{
				Point popUpPoint2 = MCR.GET_POINT_LPARAM(m.LParam);
				popUpPoint2.X += (QEnvironment.RightToLeft ? -1 : 1);
				this.ShowMenu(popUpPoint2, DesktopTool.PopUpMenuType.DesktopContents);
			}
			base.WndProc(ref m);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components_Taskbar != null)
			{
				this.components_Taskbar.Dispose();
			}
			base.Dispose(disposing);
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			if (base.IsHandleCreated)
			{
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar", true))
				{
					if (registryKey != null)
					{
						RegistryUtil.WritePtr("DesktopToolWindow", registryKey, base.Handle);
					}
				}
			}
			InstanceManager.DesktopTool = this;
		}

		protected override void OnHandleDestroyed(EventArgs e)
		{
			base.OnHandleDestroyed(e);
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar", true))
			{
				if (registryKey != null)
				{
					RegistryUtil.WritePtr("DesktopToolWindow", registryKey, IntPtr.Zero);
				}
			}
			InstanceManager.DesktopTool = null;
		}

		void InstallDesktopHook()
		{
			IntPtr desktopHwnd = WindowUtil.GetDesktopHwnd();
			if (this.timerHooks == null)
			{
				if (desktopHwnd == IntPtr.Zero)
				{
					this.timerHooks = new System.Windows.Forms.Timer();
					this.timerHooks.Tick += delegate(object s, EventArgs e)
					{
						int num = this.iHookTimeout + 1;
						this.iHookTimeout = num;
						if (num > 5)
						{
							this.timerHooks.Stop();
							MessageForm.Show(base.Handle, "Failed to hook Desktop. Please re-enable QT Tab Desktop tool.", "QTTabBar", MessageBoxIcon.Asterisk, 20000);
							return;
						}
						this.InstallDesktopHook();
					};
					this.timerHooks.Interval = 3000;
					this.timerHooks.Start();
					return;
				}
			}
			else
			{
				if (desktopHwnd == IntPtr.Zero)
				{
					return;
				}
				this.timerHooks.Stop();
				this.timerHooks.Dispose();
				this.timerHooks = null;
			}
			if (!this.fHooksInstalled)
			{
				this.fHooksInstalled = true;
				this.hwndListView = desktopHwnd;
				this.hookProc_Msg_Desktop = new HookProc(this.GetMsgProc_Desktop);
				this.hookProc_Keys_Desktop = new HookProc(this.KeyboardProc_Desktop);
				int windowThreadID = QTTabBarLib.Interop.PInvoke.GetWindowThreadID(this.hwndListView);
				this.hHook_MsgDesktop = QTTabBarLib.Interop.PInvoke.SetWindowsHookEx(3, this.hookProc_Msg_Desktop, IntPtr.Zero, windowThreadID);
				this.hHook_KeyDesktop = QTTabBarLib.Interop.PInvoke.SetWindowsHookEx(2, this.hookProc_Keys_Desktop, IntPtr.Zero, windowThreadID);
				QTTabBarLib.Interop.PInvoke.PostMessage(this.hwndListView, RegisteredMessage.InvokeInDesktopThread, 4, 0);
			}
		}

		List<IntPtr> GetSelectedItemPIDL(out int index)
		{
			index = -1;
			List<IntPtr> list = new List<IntPtr>();
			QTTabBarLib.Interop.IShellView shellView = null;
			QTTabBarLib.Interop.IEnumIDList enumIDList = null;
			try
			{
				if (this.shellBrowser != null && this.shellBrowser.QueryActiveShellView(out shellView) == 0)
				{
					QTTabBarLib.Interop.IFolderView folderView = shellView as QTTabBarLib.Interop.IFolderView;
					if (folderView != null && folderView.GetEnumIDList(SVGIO.SELECTION, out enumIDList) == 0)
					{
						IntPtr intPtr;
						int num;
						while (enumIDList.Next(1, out intPtr, out num) == 0)
						{
							if (intPtr != IntPtr.Zero)
							{
								list.Add(intPtr);
							}
						}
					}
					if (list.Count == 1)
					{
						index = (int)QTTabBarLib.Interop.PInvoke.SendMessage(this.hwndListView, 4108, (IntPtr)(-1), (IntPtr)2);
					}
				}
			}
			finally
			{
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
				if (enumIDList != null)
				{
					Marshal.ReleaseComObject(enumIDList);
				}
			}
			return list;
		}

		int GetSelectionCount()
		{
			QTTabBarLib.Interop.IShellView shellView = null;
			int result2;
			try
			{
				if (this.shellBrowser.QueryActiveShellView(out shellView) == 0)
				{
					QTTabBarLib.Interop.IFolderView folderView = shellView as QTTabBarLib.Interop.IFolderView;
					int result;
					if (folderView != null && folderView.ItemCount(SVGIO.SELECTION, out result) == 0)
					{
						return result;
					}
				}
				result2 = 0;
			}
			finally
			{
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return result2;
		}

		bool MenusVisible()
		{
			return (this.subDirTip != null && this.subDirTip.MenuIsVisible) || MenuUtility.InMenuMode;
		}

		void ReadSetting()
		{
			this.lstItemOrder.Clear();
			this.lstItemOrder.Add(Config.EnsureRange(Config.Get(Scts.Desktop_FirstItem), 0, 4));
			this.lstItemOrder.Add(Config.EnsureRange(Config.Get(Scts.Desktop_SecondItem), 0, 4));
			this.lstItemOrder.Add(Config.EnsureRange(Config.Get(Scts.Desktop_ThirdItem), 0, 4));
			this.lstItemOrder.Add(Config.EnsureRange(Config.Get(Scts.Desktop_FourthItem), 0, 4));
			this.lstItemOrder.Add(Config.EnsureRange(Config.Get(Scts.Desktop_FifthItem), 0, 4));
			for (int i = 0; i < 5; i++)
			{
				if (!this.lstItemOrder.Contains(i))
				{
					this.lstItemOrder.Add(i);
				}
			}
			this.ExpandState[0] = Config.Bool(Scts.Desktop_GroupExpanded);
			this.ExpandState[1] = Config.Bool(Scts.Desktop_RecentTabExpanded);
			this.ExpandState[2] = Config.Bool(Scts.Desktop_ApplicationExpanded);
			this.ExpandState[3] = Config.Bool(Scts.Desktop_RecentFileExpanded);
			this.ExpandState[4] = Config.Bool(Scts.Desktop_DesktopExpanded);
		}

		void SaveSetting()
		{
			Config.Set(Scts.Desktop_FirstItem, this.lstItemOrder[0]);
			Config.Set(Scts.Desktop_SecondItem, this.lstItemOrder[1]);
			Config.Set(Scts.Desktop_ThirdItem, this.lstItemOrder[2]);
			Config.Set(Scts.Desktop_FourthItem, this.lstItemOrder[3]);
			Config.Set(Scts.Desktop_FifthItem, this.lstItemOrder[4]);
			Config.Set(Scts.Desktop_GroupExpanded, this.ExpandState[0]);
			Config.Set(Scts.Desktop_RecentTabExpanded, this.ExpandState[1]);
			Config.Set(Scts.Desktop_ApplicationExpanded, this.ExpandState[2]);
			Config.Set(Scts.Desktop_RecentFileExpanded, this.ExpandState[3]);
			Config.Set(Scts.Desktop_DesktopExpanded, this.ExpandState[4]);
		}

		void RefreshStringResources()
		{
			this.tmiLabel_Group.Text = (this.tmiGroup.Text = StringResources.DesktopTool._DesktopTool[7]);
			this.tmiHistory.Text = (this.tmiLabel_History.Text = StringResources.DesktopTool._DesktopTool[8]);
			this.tmiUserApp.Text = (this.tmiLabel_UserApp.Text = StringResources.DesktopTool._DesktopTool[9]);
			this.tmiRecentFile.Text = (this.tmiLabel_RecentFile.Text = StringResources.DesktopTool._DesktopTool[10]);
			this.tmiDesktop.Text = (this.tmiLabel_Desktop.Text = StringResources.DesktopTool._DesktopTool[11]);
		}

		void GetFolderView()
		{
			this.syncControlDesktop = new SyncControl();
			ShellWindows shellWindows = null;
			object obj = null;
			object obj2 = null;
			try
			{
				shellWindows = (ShellWindows)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("9BA05972-F6A8-11CF-A442-00A0C90A8F39")));
				object obj3 = null;
				object obj4 = null;
				int num;
				obj = shellWindows.FindWindowSW(ref obj3, ref obj4, 8, out num, 1);
				_IServiceProvider iserviceProvider = obj as _IServiceProvider;
				if (iserviceProvider != null)
				{
					object obj5;
					iserviceProvider.QueryService(COMGUIDS.SID_SShellBrowser, COMGUIDS.IID_IShellBrowser, out obj5);
					this.shellBrowser = (obj5 as QTTabBarLib.Interop.IShellBrowser);
					this.View = new DesktopView(this.shellBrowser, this.hwndListView, this.hwndShellView);
					this.View.CompatibleView.HideFocus(true);
					iserviceProvider.QueryService(COMGUIDS.SID_SWebBrowserApp, COMGUIDS.IID_IWebBrowserApp, out obj2);
					SHDocVw.WebBrowser webBrowser = obj2 as SHDocVw.WebBrowser;
					if (webBrowser != null)
					{
						this.shellFolderView = (webBrowser.Document as ShellFolderView);
						if (this.shellFolderView != null)
						{
							new ComAwareEventInfo(typeof(DShellFolderViewEvents_Event), "SelectionChanged").AddEventHandler(this.shellFolderView, new DShellFolderViewEvents_SelectionChangedEventHandler(this, (UIntPtr)ldftn(shellFolderView_SelectionChanged)));
						}
					}
					this.SubclassDesktop();
					this.InitializePlugins();
				}
				else
				{
					if (this.timerHooks2 == null)
					{
						this.timerHooks2 = new System.Windows.Forms.Timer();
						this.timerHooks2.Interval = 3000;
						this.timerHooks2.Tick += delegate(object s, EventArgs e)
						{
							this.timerHooks2.Stop();
							int num2 = this.retriesGetFolder + 1;
							this.retriesGetFolder = num2;
							if (num2 < 200 && this.shellBrowser == null)
							{
								this.GetFolderView();
								return;
							}
							QTTabBarLib.Interop.IShellBrowser shellBrowser = this.shellBrowser;
							this.timerHooks2.Dispose();
							this.timerHooks2 = null;
						};
					}
					this.timerHooks2.Restart();
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (shellWindows != null)
				{
					Marshal.ReleaseComObject(shellWindows);
				}
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
				if (obj2 != null)
				{
					Marshal.ReleaseComObject(obj2);
				}
			}
		}

		void SubclassDesktop()
		{
			this.previewDelayer = new PreviewDelayer(new Action<bool>(this.ShowPreviewCallback));
			if (this.listViewWindowSubclass == null)
			{
				this.listViewWindowSubclass = new WindowSubclass(this.hwndListView, new WindowSubclass.SubclassingProcedure(this.listViewSubclassProc));
			}
			this.View.CompatibleView.Style |= 8;
			this.hwndShellView = QTTabBarLib.Interop.PInvoke.GetWindowLongPtr(this.hwndListView, GWL.HWNDPARENT);
			if (this.hwndShellView != IntPtr.Zero)
			{
				if (this.shellViewWindowSubclass == null)
				{
					this.shellViewWindowSubclass = new WindowSubclass(this.hwndShellView, new WindowSubclass.SubclassingProcedure(this.shellViewSubclassProc));
				}
				QTTabBarLib.Interop.PInvoke.SetClassLongPtr(this.hwndShellView, -26, QTTabBarLib.Interop.PInvoke.Ptr_OP_OR(QTTabBarLib.Interop.PInvoke.GetClassLongPtr(this.hwndShellView, -26), 8U));
				if (ViewColorManager.Enabled)
				{
					QTTabBarLib.Interop.PInvoke.InvalidateRect(this.hwndListView, IntPtr.Zero, true);
				}
			}
		}

		void InitializePlugins()
		{
			try
			{
				if (this.pluginServer == null)
				{
					this.pluginServer = new DesktopTool.PluginServer(this);
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		bool listViewSubclassProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 <= 258)
			{
				if (msg2 != 7)
				{
					if (msg2 != 8)
					{
						switch (msg2)
						{
						case 256:
						{
							bool flag = WM.KeyMessageIsRepeat(msg.LParam);
							Keys keys = (Keys)((long)msg.WParam);
							this.View.CompatibleView.HideFocus(!flag);
							if (!flag && PreviewTip.IsEnabled && (!Config.Bool(Scts.PreviewWithShiftKeyDown) || keys != Keys.ShiftKey))
							{
								this.HidePreviewTip(true);
							}
							if (keys != Keys.Return)
							{
								if (keys == Keys.ShiftKey)
								{
									if (!flag)
									{
										this.ShowPreviewTipByShiftKey();
									}
								}
							}
							else if (Control.ModifierKeys != Keys.None)
							{
								if (!flag)
								{
									IList<ItemIDList> selectionItemIDList = this.GetSelectionItemIDList(true);
									if (selectionItemIDList != null && selectionItemIDList.Count > 0)
									{
										using (ShellItem shellItem = new ShellItem(selectionItemIDList[0], false))
										{
											return this.OnViewItemClick(shellItem, EventClick.Enter);
										}
										return true;
									}
								}
								return true;
							}
							break;
						}
						case 257:
						{
							Keys keys2 = (Keys)((long)msg.WParam);
							if (keys2 - Keys.Prior <= 7)
							{
								if (this.timerSelectionChanged == null)
								{
									this.timerSelectionChanged = new System.Windows.Forms.Timer(this.components_Taskbar);
									this.timerSelectionChanged.Tick += this.timerSelectionChanged_Tick;
								}
								else
								{
									this.timerSelectionChanged.Enabled = false;
								}
								if (Control.ModifierKeys == Keys.None)
								{
									this.timerSelectionChanged.Interval = (PreviewTip.IsFullScreen ? 100 : 100);
									this.timerSelectionChanged.Enabled = true;
								}
							}
							this.View.CompatibleView.HideFocus(true);
							break;
						}
						case 258:
							if (this.View.SelectIncrementallyDesktop((char)((int)msg.WParam), WM.KeyMessageIsRepeat(msg.LParam)))
							{
								return true;
							}
							break;
						}
					}
					else
					{
						if (PreviewTip.IsEnabled)
						{
							this.HidePreviewTip(false);
						}
						this.HideSubDirTip_DesktopInactivated();
						this.View.CompatibleView.HideFocus(true);
					}
				}
				else
				{
					this.View.CompatibleView.HideFocus(true);
				}
			}
			else if (msg2 - 295 > 1)
			{
				if (msg2 != 297)
				{
					if (msg2 == 512)
					{
						if (msg.WParam == this.wParamPreviousMouseMove && msg.LParam == this.lParamPreviousMouseMove)
						{
							return false;
						}
						this.wParamPreviousMouseMove = msg.WParam;
						this.lParamPreviousMouseMove = msg.LParam;
						if (QTTabBarLib.Interop.PInvoke.GetCapture() == IntPtr.Zero)
						{
							Point point = MCR.GET_POINT_LPARAM(msg.LParam);
							QTTabBarLib.Interop.PInvoke.MapWindowPoints(msg.HWnd, IntPtr.Zero, ref point, 1);
							if (!this.rctUIItemHover.Contains(point))
							{
								bool flag2 = this.hwndListView == QTTabBarLib.Interop.PInvoke.GetFocus();
								bool flag3 = PreviewTip.IsEnabled && (Config.Bool(Scts.PreviewForInactiveWindow) || flag2);
								bool flag4 = Config.Get(Scts.SubDirTip) > 0 && (Config.Bool(Scts.SubDirTipForInactiveWindow) || flag2);
								if (flag3 || flag4)
								{
									QHitTestInfo qhitTestInfo = new QHitTestInfo(msg.HWnd, this.View.ViewMode, point, false, false, true);
									if (QUIAutomation.HitTestOnView(qhitTestInfo))
									{
										if (!qhitTestInfo.UIItemBounds.Contains(Control.MousePosition) && qhitTestInfo.index > -1)
										{
											if (qhitTestInfo.index != this.previewDelayer.Index)
											{
												this.HidePreviewTip(false);
											}
											if (qhitTestInfo.index != this.subDirIndex)
											{
												this.HideSubDirTip();
											}
										}
										else
										{
											this.rctUIItemHover = qhitTestInfo.UIItemBounds;
											if (flag3)
											{
												if (!Config.Bool(Scts.PreviewWithShiftKeyDown) ^ (int)((long)msg.WParam) == 4)
												{
													if (qhitTestInfo.index > -1 && this.ShowPreviewTip(qhitTestInfo, false, false))
													{
														if (string.IsNullOrEmpty(qhitTestInfo.Path) || !qhitTestInfo.Path.EndsWith(".QTTabGroup", StringComparison.OrdinalIgnoreCase))
														{
															goto IL_496;
														}
													}
													else
													{
														this.HidePreviewTip(false);
													}
												}
												else
												{
													this.HidePreviewTip(false);
												}
											}
											if (flag4)
											{
												if (Config.Get(Scts.SubDirTip) == 1 ^ (int)((long)msg.WParam) == 4)
												{
													if (this.subDirIndex == qhitTestInfo.index)
													{
														goto IL_496;
													}
													this.subDirIndex = qhitTestInfo.index;
													if (qhitTestInfo.index > -1)
													{
														if (this.ShowSubDirTip(this.GetItemPIDL(qhitTestInfo.index), qhitTestInfo.index, true, false))
														{
															goto IL_496;
														}
														this.subDirIndex = -1;
													}
												}
												this.HideSubDirTip();
											}
										}
									}
								}
							}
						}
					}
				}
				else if (!Config.Bool(Scts.NoOriginalFocusRectangle))
				{
					msg.Result = (IntPtr)3;
					return true;
				}
			}
			else
			{
				CustomViewBase.HandleUIStateMessages(ref msg);
			}
			IL_496:
			if (msg.Msg == RegisteredMessage.SelectItem)
			{
				this.View.SelectItem(msg.WParam, (SVSIF)((long)msg.LParam));
				return true;
			}
			return false;
		}

		unsafe bool shellViewSubclassProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 <= 78)
			{
				if (msg2 != 32)
				{
					if (msg2 == 78)
					{
						NMHDR* ptr = (NMHDR*)((void*)msg.LParam);
						if (ptr->hwndFrom != this.hwndListView)
						{
							return false;
						}
						int code = ptr->code;
						if (code <= -111)
						{
							if (code != -158)
							{
								if (code == -114)
								{
									this.UpdateRecentFileFromSelection();
									return false;
								}
								if (code != -111)
								{
									return false;
								}
							}
							else
							{
								if (PreviewTip.IsEnabled && !Config.Bool(Scts.PreviewStop) && (!Config.Bool(Scts.PreviewWithShiftKeyDown) ^ Control.ModifierKeys == Keys.Shift) && (PreviewTip.IsVisibleFor(this.PreviewIDWindow) || PreviewTip.IsBusyFor(this.PreviewIDWindow) || this.previewDelayer.Pending || (this.timerSelectionChanged != null && this.timerSelectionChanged.Enabled)))
								{
									return true;
								}
								return false;
							}
						}
						else if (code <= -103)
						{
							if (code != -109)
							{
								if (code != -103)
								{
									return false;
								}
								if (Config.Get(Scts.SubDirTip) > 0)
								{
									this.HideSubDirTip();
									return false;
								}
								return false;
							}
						}
						else if (code != -101)
						{
							if (code != -12)
							{
								return false;
							}
							if (ptr->hwndFrom == this.hwndListView && this.shellBrowser != null)
							{
								try
								{
									return this.View.CompatibleView.OnCustomDraw(ref msg, new DefWndProc(this.shellViewWindowSubclass.DefaultWindowProcedure));
								}
								catch (Exception)
								{
								}
								return false;
							}
							return false;
						}
						else
						{
							if (!SubDirTip.DropHiliteMenuEnabled)
							{
								return false;
							}
							NMLISTVIEW* ptr2 = (NMLISTVIEW*)((void*)msg.LParam);
							if ((ptr2->uChanged & 8) != 0 && (ptr2->uNewState & LVIS.DROPHILITED) != (ptr2->uOldState & LVIS.DROPHILITED))
							{
								this.HandleDROPHILITED(ptr2->iItem, (ptr2->uNewState & LVIS.DROPHILITED) > (LVIS)0);
								return false;
							}
							return false;
						}
						this.HidePreviewTip(false);
					}
				}
				else if (this.subDirTip != null && this.subDirTip.MenuIsVisible && !Config.Bool(Scts.SubDirTipNoGhost))
				{
					int num = this.View.CompatibleView.HitTest(Control.MousePosition);
					if (num <= -1 || this.subDirIndex == num || !this.ShowGhostTip(num))
					{
						this.HideGhostTip();
					}
				}
			}
			else if (msg2 != 273)
			{
				if (msg2 != 529)
				{
					if (msg2 == 530)
					{
						MenuUtility.InMenuLoop = false;
					}
				}
				else
				{
					MenuUtility.InMenuLoop = true;
				}
			}
			else
			{
				ExplorerMenuCommand explorerMenuCommand = (ExplorerMenuCommand)((long)msg.WParam) & (ExplorerMenuCommand)65535;
				if (explorerMenuCommand != ExplorerMenuCommand.Paste)
				{
					if (explorerMenuCommand != ExplorerMenuCommand.Undo)
					{
						if (explorerMenuCommand != ExplorerMenuCommand.Redo)
						{
							return false;
						}
						OperationLogger.Add(OperationLogger.LogOperation.Redo, OperationLogger.LogSite.Desktop, 0, null, null, false, null);
						return false;
					}
				}
				else
				{
					using (ShellItem.Desktop)
					{
						return FileOperationSnatcher.OnKeyDown((Keys)131158, this.View, OperationLogger.LogSite.Desktop);
					}
				}
				OperationLogger.Add(OperationLogger.LogOperation.Undo, OperationLogger.LogSite.Desktop, 0, null, null, false, null);
			}
			return false;
		}

		unsafe IntPtr GetMsgProc_Desktop(int nCode, IntPtr wParam, IntPtr lParam)
		{
			if (nCode >= 0 && !this.fNowModalDialog && (int)wParam == 1)
			{
				QTTabBarLib.Interop.MSG* ptr = (QTTabBarLib.Interop.MSG*)((void*)lParam);
				QTTabBarLib.Interop.MSG msg = *ptr;
				if (256 <= ptr->message && ptr->message <= 265 && !MenuUtility.InMenuLoop && this.fileRenameDialog != null && this.fileRenameDialog.IsHandleCreated && this.fileRenameDialog.Handle == QTTabBarLib.Interop.PInvoke.GetForegroundWindow())
				{
					Message message = msg.ToMessage();
					if (this.fileRenameDialog.PreProcessControlMessage(ref message) == PreProcessControlState.MessageProcessed)
					{
						QTTabBarLib.Interop.PInvoke.EatHookedMessage(ptr);
						return QTTabBarLib.Interop.PInvoke.CallNextHookEx(this.hHook_MsgDesktop, nCode, wParam, lParam);
					}
				}
				int message2 = msg.message;
				switch (message2)
				{
				case 513:
				case 519:
					if (msg.hwnd == this.hwndListView || (msg.hwnd == this.hwndShellView && !QTTabBarLib.Interop.PInvoke.IsWindowVisible(this.hwndListView)))
					{
						this.fMenuWasVisibleBeforeMouseUp = (IntPtr.Zero != QTTabBarLib.Interop.PInvoke.SendMessage(this.hwndThis, 32769, 0, 0));
					}
					break;
				case 514:
				case 515:
				case 520:
					if ((msg.hwnd == this.hwndListView || (msg.hwnd == this.hwndShellView && !QTTabBarLib.Interop.PInvoke.IsWindowVisible(this.hwndListView))) && this.View != null)
					{
						if (!Config.Bool(Scts.Desktop_NoDesktopMenuAtAll) && ((msg.message == 515 && Config.Bool(Scts.Desktop_DesktopDoubleClickEnabled)) || (msg.message == 514 && Config.Bool(Scts.Desktop_1ClickMenuOnDesktop)) || (msg.message == 520 && Config.Bool(Scts.Desktop_1MiddelClickMenuOnDesktop))) && this.View.CompatibleView.HitTest(msg.lParam) == -1)
						{
							if (msg.message != 515 && this.fMenuWasVisibleBeforeMouseUp)
							{
								this.fMenuWasVisibleBeforeMouseUp = false;
							}
							else
							{
								this.fMenuWasVisibleBeforeMouseUp = false;
								Point point = MCR.GET_POINT_LPARAM(msg.lParam);
								QTTabBarLib.Interop.PInvoke.MapWindowPoints(msg.hwnd, IntPtr.Zero, ref point, 1);
								QTTabBarLib.Interop.PInvoke.PostMessage(this.hwndThis, RegisteredMessage.ShowDesktopToolMenu, IntPtr.Zero, MCR.MAKELPARAM(point.X, point.Y));
							}
						}
						else if (msg.message == 515)
						{
							if (Control.ModifierKeys != Keys.None)
							{
								int num = this.View.CompatibleView.HitTest(msg.lParam);
								if (num != -1)
								{
									using (ShellItem shellItem = new ShellItem(this.GetItemPIDL(num), true))
									{
										if (shellItem.Available && shellItem.IsFolder && this.OnViewItemClick(shellItem, EventClick.LeftDouble))
										{
											QTTabBarLib.Interop.PInvoke.EatHookedMessage(ptr);
										}
										break;
									}
								}
								this.OnViewBackgroundClick(EventClick.LeftDouble);
							}
						}
						else if (msg.message == 520 && this.OnViewMiddleClick(msg))
						{
							QTTabBarLib.Interop.PInvoke.EatHookedMessage(ptr);
						}
					}
					break;
				case 516:
				case 517:
				case 518:
				case 521:
					break;
				case 522:
				{
					IntPtr intPtr = QTTabBarLib.Interop.PInvoke.WindowFromPoint(MCR.GET_POINT_LPARAM(msg.lParam));
					if (intPtr != IntPtr.Zero && intPtr != msg.hwnd)
					{
						Control control = Control.FromHandle(intPtr);
						if (control != null)
						{
							DropDownMenuEx dropDownMenuEx = control as DropDownMenuEx;
							if (dropDownMenuEx != null)
							{
								if (dropDownMenuEx.CanScroll)
								{
									QTTabBarLib.Interop.PInvoke.SendMessage(intPtr, 522, msg.wParam, msg.lParam);
								}
								QTTabBarLib.Interop.PInvoke.EatHookedMessage(ptr);
							}
						}
					}
					break;
				}
				default:
					if (message2 == 675)
					{
						if (msg.hwnd == this.hwndListView)
						{
							this.HidePreviewTip(true);
							if (this.subDirTip != null && this.subDirTip.Visible && !this.subDirTip.MouseIsOnThis())
							{
								this.HideSubDirTip();
							}
						}
					}
					break;
				}
				if (msg.message == RegisteredMessage.InvokeInDesktopThread)
				{
					switch ((int)((long)msg.wParam))
					{
					case 1:
						if (this.pluginServer == null)
						{
							goto IL_462;
						}
						try
						{
							this.pluginServer.Refresh();
						}
						catch
						{
						}
						try
						{
							this.pluginServer.OnSettingsChanged();
							goto IL_462;
						}
						catch
						{
							goto IL_462;
						}
						break;
					case 2:
						break;
					case 3:
						goto IL_462;
					case 4:
						this.GetFolderView();
						goto IL_462;
					default:
						goto IL_462;
					}
					if (this.pluginServer != null)
					{
						try
						{
							this.pluginServer.OnMenuRendererChanged();
						}
						catch
						{
						}
					}
					IL_462:
					QTTabBarLib.Interop.PInvoke.EatHookedMessage(ptr);
				}
				else if (msg.message == RegisteredMessage.ShellContextmenuHandler)
				{
					switch ((int)msg.wParam)
					{
					case 0:
						this.CopyMoveToTab(DragDropEffects.Copy);
						break;
					case 1:
						this.CopyMoveToTab(DragDropEffects.Move);
						break;
					case 2:
						this.CopyMoveToTab(DragDropEffects.Link);
						break;
					case 3:
						this.InvokeDesktopCommand(ExplorerMenuCommand.CopyToFolder);
						break;
					case 4:
						this.InvokeDesktopCommand(ExplorerMenuCommand.MoveToFolder);
						break;
					case 10:
						this.ShowFileRenamer(MCR.HIWORD(msg.lParam) != 0);
						break;
					case 13:
						this.InvokeDesktopCommand(new CommandInfo(BarCommand.ShowHashWindowForSelection));
						break;
					case 14:
						this.InvokeDesktopCommand(new CommandInfo(BarCommand.ClipboardSelectionHashes));
						break;
					case 15:
						this.InvokeDesktopCommand(new CommandInfo(BarCommand.AnalyzeFolder));
						break;
					case 16:
						this.InvokeDesktopCommand(new CommandInfo(BarCommand.EditAttributes));
						break;
					case 17:
						this.InvokeDesktopCommand(new CommandInfo(BarCommand.CreateSymbolicLink));
						break;
					}
				}
			}
			return QTTabBarLib.Interop.PInvoke.CallNextHookEx(this.hHook_MsgDesktop, nCode, wParam, lParam);
		}

		bool OnViewMiddleClick(QTTabBarLib.Interop.MSG msg)
		{
			int num = this.View.CompatibleView.HitTest(msg.lParam);
			if (num != -1)
			{
				using (ShellItem shellItem = new ShellItem(this.GetItemPIDL(num), true))
				{
					if (!shellItem.Available)
					{
						this.OnViewBackgroundClick(EventClick.Middle);
					}
					else
					{
						bool canCreateTab = shellItem.CanCreateTab;
						if ((canCreateTab || UserEvents.GetInteractiveValue(UserEvents.ViewFileIconMiddleClick) != 4) && (!canCreateTab || UserEvents.GetInteractiveValue(UserEvents.ViewIconMiddleClick) != 18))
						{
							return (!canCreateTab) ? this.OnViewFileItemClick(shellItem, EventClick.Middle) : this.OnViewItemClick(shellItem, EventClick.Middle);
						}
						this.OnViewBackgroundClick(EventClick.Middle);
					}
				}
				return false;
			}
			this.OnViewBackgroundClick(EventClick.Middle);
			return false;
		}

		IntPtr KeyboardProc_Desktop(int nCode, IntPtr wParam, IntPtr lParam)
		{
			if (nCode >= 0 && !this.fNowModalDialog)
			{
				if (WM.KeyMessageKeyPressed(lParam))
				{
					if (this.HandleKEYDOWN_Desktop((int)((long)wParam), WM.KeyMessageIsRepeat(lParam)))
					{
						return new IntPtr(1);
					}
				}
				else
				{
					if (Config.Get(Scts.SubDirTip) == 2 && this.subDirTip != null && !this.subDirTip.MenuIsVisible)
					{
						this.HideSubDirTip();
					}
					if (MessageListenerWindow.IsKeyFinderVisible)
					{
						QTTabBarLib.Interop.PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32785, wParam, (IntPtr)1);
					}
				}
			}
			return QTTabBarLib.Interop.PInvoke.CallNextHookEx(this.hHook_KeyDesktop, nCode, wParam, lParam);
		}

		bool HandleKEYDOWN_Desktop(int rawKey, bool fRepeat)
		{
			Keys modifierKeys = Control.ModifierKeys;
			int num = rawKey | (int)modifierKeys;
			if (!MenuUtility.InMenuLoop && PreviewTip.IsFullScreen && PreviewTip.IsVisible)
			{
				switch (PreviewTip.HandleFullScreenPreviewKeys(num, fRepeat, true))
				{
				case KeyProcResult.Handled:
					return true;
				case KeyProcResult.Unhandle:
					return false;
				}
			}
			try
			{
				if (this.fileRenameDialog != null && this.fileRenameDialog.IsHandleCreated && this.fileRenameDialog.Handle == QTTabBarLib.Interop.PInvoke.GetForegroundWindow())
				{
					return false;
				}
			}
			catch
			{
			}
			if (rawKey <= 18)
			{
				if (rawKey == 16)
				{
					if (!fRepeat)
					{
						if (PreviewTip.IsEnabled && !Config.Bool(Scts.PreviewWithShiftKeyDown))
						{
							this.HidePreviewTip(false);
						}
						if (Config.Get(Scts.SubDirTip) == 1 && this.subDirTip != null && this.subDirTip.Visible && !this.subDirTip.MenuIsVisible)
						{
							this.HideSubDirTip();
						}
						if (MessageListenerWindow.IsKeyFinderVisible)
						{
							QTTabBarLib.Interop.PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32785, (IntPtr)((int)modifierKeys), IntPtr.Zero);
						}
					}
					return false;
				}
				if (rawKey - 17 <= 1)
				{
					if (!fRepeat && MessageListenerWindow.IsKeyFinderVisible)
					{
						QTTabBarLib.Interop.PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32785, (IntPtr)((int)modifierKeys), IntPtr.Zero);
					}
					return false;
				}
			}
			else if (rawKey != 27)
			{
				if (rawKey == 46)
				{
					if (fRepeat)
					{
						return false;
					}
					if (MenuUtility.InMenuMode)
					{
						return false;
					}
					if (PreviewTip.IsEnabled)
					{
						this.HidePreviewTip(false);
					}
					if (Config.Get(Scts.SubDirTip) > 0 && this.subDirTip != null && this.subDirTip.Visible && !this.subDirTip.MenuIsVisible)
					{
						this.HideSubDirTip();
					}
					return FileOperationSnatcher.OnKeyDown((Keys)num, this.View, OperationLogger.LogSite.Desktop);
				}
			}
			else
			{
				if (fRepeat)
				{
					goto IL_247;
				}
				if (DesktopTool.hwndMessageForm != IntPtr.Zero)
				{
					if (QTTabBarLib.Interop.PInvoke.IsWindow(DesktopTool.hwndMessageForm))
					{
						QTTabBarLib.Interop.PInvoke.SendMessage(DesktopTool.hwndMessageForm, 32771, IntPtr.Zero, IntPtr.Zero);
						DesktopTool.hwndMessageForm = IntPtr.Zero;
						return true;
					}
					DesktopTool.hwndMessageForm = IntPtr.Zero;
				}
				if (MessageListenerWindow.IsKeyFinderVisible)
				{
					QTTabBarLib.Interop.PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32786, IntPtr.Zero, IntPtr.Zero);
				}
				goto IL_247;
			}
			if (!fRepeat && MessageListenerWindow.IsKeyFinderVisible)
			{
				QTTabBarLib.Interop.PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32785, (IntPtr)num, IntPtr.Zero);
			}
			IL_247:
			Keys keys = (Keys)num;
			if (keys <= (Keys)131139)
			{
				if (keys == Keys.F2)
				{
					if (Config.Bool(Scts.ViewF2ChangeTextSelection))
					{
						ExplorerManager.HandleF2(this.hwndListView, true);
					}
					return false;
				}
				if (keys != (Keys)131139)
				{
					goto IL_2B9;
				}
			}
			else
			{
				if (keys == (Keys)131158)
				{
					return !fRepeat && FileOperationSnatcher.OnKeyDown((Keys)num, this.View, OperationLogger.LogSite.Desktop);
				}
				if (keys != (Keys)131160)
				{
					goto IL_2B9;
				}
			}
			if (!fRepeat)
			{
				FileOperationSnatcher.OnKeyDown((Keys)num, this.View, OperationLogger.LogSite.Unknown);
			}
			return false;
			IL_2B9:
			if (rawKey == num)
			{
				if (this.hwndListView != QTTabBarLib.Interop.PInvoke.GetFocus() || this.MenusVisible())
				{
					return false;
				}
				if (!Config.Bool(Scts.AllowShortcutsWithoutModKeys))
				{
					return PreviewTip.HandleKeyDown(num, fRepeat);
				}
			}
			KeyboardShortcutItem keyboardShortcutItem;
			if (!KeyboardShortcutManager.TryGetItem(num, out keyboardShortcutItem))
			{
				return PreviewTip.HandleKeyDown(num, fRepeat);
			}
			if (KeyboardShortcutManager.EditControlShouldProcessKey(keyboardShortcutItem, false))
			{
				return false;
			}
			switch (keyboardShortcutItem.Type)
			{
			case KeyboardShortcutType.Default:
				if (!this.PerformDefaultKey(num, keyboardShortcutItem, fRepeat))
				{
					return false;
				}
				break;
			case KeyboardShortcutType.Plugin:
				if (this.pluginServer != null)
				{
					this.pluginServer.PerformShortcutKey(keyboardShortcutItem.PluginID, keyboardShortcutItem.Index, num, fRepeat);
				}
				break;
			case KeyboardShortcutType.Group:
				if (!fRepeat)
				{
					DesktopTool.OpenGroups(keyboardShortcutItem.GroupItemInfo.Name.AsArray<string>(), TargetView.None, BarCommandOptions.IgnoreModKeys | BarCommandOptions.Async);
				}
				break;
			case KeyboardShortcutType.AppLauncher:
				if (!fRepeat && Config.Bool(Scts.Desktop_EnbleApplicationShortcuts))
				{
					this.PerformAppLauncherKey(keyboardShortcutItem.MenuItemArguments);
				}
				break;
			}
			return true;
		}

		bool PerformDefaultKey(int key, KeyboardShortcutItem ksi, bool fRepeat)
		{
			int index = ksi.Index;
			if (index <= 106)
			{
				if (index <= 67)
				{
					switch (index)
					{
					case 20:
						if (!fRepeat)
						{
							using (IEnumerator<IntPtr> enumerator = InstanceManager.ExplorerManagers().GetEnumerator())
							{
								if (!enumerator.MoveNext())
								{
									return true;
								}
								QTTabBarLib.Interop.PInvoke.SendMessageTimeout(enumerator.Current, 47616, (IntPtr)1, IntPtr.Zero);
								return true;
							}
							goto IL_51D;
						}
						return true;
					case 21:
					case 22:
					case 23:
					case 24:
					case 25:
					case 26:
					case 33:
					case 34:
					case 35:
					case 36:
					case 37:
					case 38:
					case 39:
					case 40:
					case 43:
					case 47:
					case 48:
					case 49:
						return true;
					case 27:
					case 28:
					case 29:
					case 30:
					case 31:
					case 32:
						goto IL_177;
					case 41:
						if (!fRepeat && Config.Get(Scts.SubDirTip) != 0)
						{
							this.DoFileTools(41);
							return true;
						}
						return true;
					case 42:
						if (!fRepeat)
						{
							this.ShowPreviewTipForSelectedItem(true);
							return true;
						}
						return true;
					case 44:
						if (!fRepeat)
						{
							this.DeleteSelection(false);
							return true;
						}
						return true;
					case 45:
						if (!fRepeat)
						{
							this.DeleteSelection(true);
							return true;
						}
						return true;
					case 46:
						if (!fRepeat)
						{
							this.InvokeDesktopCommand(ExplorerMenuCommand.InvertSelection);
							return true;
						}
						return true;
					case 50:
						if (fRepeat)
						{
							return true;
						}
						using (ShellItem desktop = ShellItem.Desktop)
						{
							if (desktop.Available && !desktop.IsReadOnly && ShellMethods.ClipboardContainsFileDropList(false, true))
							{
								this.InvokeDesktopCommand(ExplorerMenuCommand.PasteShortcut);
								return true;
							}
							SystemSounds.Beep.Play2();
							return true;
						}
						break;
					case 51:
					case 52:
						break;
					case 53:
						goto IL_2C0;
					case 54:
						if (fRepeat)
						{
							return true;
						}
						if (this.GetSelectionCount() > 0)
						{
							this.InvokeDesktopCommand(ExplorerMenuCommand.CopyToFolder);
							return true;
						}
						SystemSounds.Beep.Play2();
						return true;
					case 55:
						if (fRepeat)
						{
							return true;
						}
						if (this.GetSelectionCount() > 0)
						{
							this.InvokeDesktopCommand(ExplorerMenuCommand.MoveToFolder);
							return true;
						}
						SystemSounds.Beep.Play2();
						return true;
					case 56:
						if (!fRepeat)
						{
							this.CopyMoveToTab(DragDropEffects.Copy);
							return true;
						}
						return true;
					case 57:
						if (!fRepeat)
						{
							this.CopyMoveToTab(DragDropEffects.Move);
							return true;
						}
						return true;
					case 58:
						if (!fRepeat)
						{
							this.CopyMoveToTab(DragDropEffects.Link);
							return true;
						}
						return true;
					default:
						switch (index)
						{
						case 65:
							if (!fRepeat)
							{
								this.CopyFromFolder(DragDropEffects.Copy);
								return true;
							}
							return true;
						case 66:
							if (!fRepeat)
							{
								this.CopyFromFolder(DragDropEffects.Move);
								return true;
							}
							return true;
						case 67:
							if (!fRepeat)
							{
								this.CopyFromFolder(DragDropEffects.Link);
								return true;
							}
							return true;
						default:
							return true;
						}
						break;
					}
					if (fRepeat || MenuUtility.InMenuLoop || MenuUtility.InMenuMode)
					{
						return true;
					}
					using (ShellItem desktop2 = ShellItem.Desktop)
					{
						IntPtr intPtr = ShellMethods.CreateNewItem(this.shellBrowser, desktop2, ksi.Index == 51, this.hwndListView, null);
						if (intPtr != IntPtr.Zero)
						{
							QTTabBarLib.Interop.PInvoke.CoTaskMemFree(intPtr);
						}
						return true;
					}
					IL_2C0:
					if (fRepeat)
					{
						return true;
					}
					if (this.GetSelectionCount() > 0)
					{
						this.InvokeDesktopCommand(ExplorerMenuCommand.CreateShortcut);
						return true;
					}
					SystemSounds.Beep.Play2();
					return true;
				}
				else if (index != 80)
				{
					if (index != 83)
					{
						switch (index)
						{
						case 103:
							break;
						case 104:
							if (this.hwndListView == QTTabBarLib.Interop.PInvoke.GetFocus())
							{
								WindowUtil.SendKey(Keys.Up);
								return true;
							}
							return true;
						case 105:
							if (this.hwndListView == QTTabBarLib.Interop.PInvoke.GetFocus())
							{
								WindowUtil.SendKey(Keys.Right);
								return true;
							}
							return true;
						case 106:
							if (this.hwndListView == QTTabBarLib.Interop.PInvoke.GetFocus())
							{
								WindowUtil.SendKey(Keys.Down);
								return true;
							}
							return true;
						default:
							return true;
						}
					}
					else
					{
						if (fRepeat)
						{
							return true;
						}
						using (ShellItem desktop3 = ShellItem.Desktop)
						{
							using (ShellItem shellItem = new ShellItem(ShellMethods.CreateNewItem(this.shellBrowser, desktop3, true, this.hwndListView, null), true))
							{
								if (shellItem.Available)
								{
									DesktopTool.OpenFolders(shellItem.ItemIDList.AsArray<ItemIDList>(), TargetView.None, (BarCommandOptions)0);
								}
								return true;
							}
						}
					}
					if (this.hwndListView == QTTabBarLib.Interop.PInvoke.GetFocus())
					{
						WindowUtil.SendKey(Keys.Left);
						return true;
					}
					return true;
				}
				else
				{
					if (!fRepeat)
					{
						KeyboardShortcutFinder.ShowFinder();
						return true;
					}
					return true;
				}
			}
			else if (index <= 118)
			{
				if (index != 117)
				{
					if (index != 118)
					{
						return true;
					}
					if (!fRepeat)
					{
						RecentFileManager.Clear();
						return true;
					}
					return true;
				}
				else
				{
					if (!fRepeat)
					{
						RecentTabManager.Clear();
						return true;
					}
					return true;
				}
			}
			else
			{
				if (index == 124)
				{
					goto IL_51D;
				}
				switch (index)
				{
				case 133:
					if (!fRepeat)
					{
						this.Sort("System.ItemNameDisplay", 0);
						return true;
					}
					return true;
				case 134:
					if (!fRepeat)
					{
						this.Sort("System.Size", 0);
						return true;
					}
					return true;
				case 135:
					if (!fRepeat)
					{
						this.Sort("System.ItemTypeText", 0);
						return true;
					}
					return true;
				case 136:
					if (!fRepeat)
					{
						this.Sort("System.DateModified", 0);
						return true;
					}
					return true;
				case 137:
					if (!fRepeat)
					{
						this.PasteIntoSelection(this.hwndListView);
						return true;
					}
					return true;
				default:
					switch (index)
					{
					case 175:
					case 176:
						this.View.SelectIncrementallyPrevNext(ksi.Index == 175);
						return true;
					case 177:
						this.View.SelectIncrementallyAll();
						return true;
					case 178:
						this.InvokeDesktopCommand(new CommandInfo(BarCommand.AnalyzeFolder));
						return true;
					case 179:
						this.InvokeDesktopCommand(new CommandInfo(BarCommand.EditAttributes));
						return true;
					case 180:
						this.InvokeDesktopCommand(new CommandInfo(BarCommand.CreateSymbolicLink));
						return true;
					case 181:
					case 182:
						break;
					default:
						return true;
					}
					break;
				}
			}
			IL_177:
			if (fRepeat)
			{
				return true;
			}
			SubDirTip subDirTip = this.subDirTip;
			if (subDirTip != null && subDirTip.MenuIsVisible)
			{
				return false;
			}
			this.DoFileTools(ksi.Index);
			return true;
			IL_51D:
			if (!fRepeat)
			{
				this.ShowFileRenamer(false);
			}
			return true;
		}

		void PerformAppLauncherKey(MenuItemArguments mia)
		{
			try
			{
				AppLauncher.Execute(mia, this.hwndListView, new TokenReplacer(this.GetSelection(), ShellItem.Desktop));
			}
			catch (Exception)
			{
			}
		}

		void HandleDROPHILITED(int iItem, bool fNewState)
		{
			if (QDragSourceHelper.NotFileDragDrop)
			{
				return;
			}
			if (this.subDirTip != null && this.subDirTip.IsMouseOnMenus)
			{
				return;
			}
			this.itemIndexDROPHILITED = iItem;
			if (SubDirTip.DropHiliteMenuEnabled)
			{
				if (iItem == -1)
				{
					if (this.timerDropHighlight != null)
					{
						this.timerDropHighlight.Enabled = false;
					}
					if (this.subDirTip != null)
					{
						this.subDirTip.HideMenu();
						this.HideSubDirTip();
					}
					return;
				}
				if (this.timerDropHighlight == null)
				{
					this.timerDropHighlight = new System.Windows.Forms.Timer(this.components_Taskbar);
					this.timerDropHighlight.Tick += this.timerDropHighlight_Tick;
				}
				this.timerDropHighlight.Interval = Config.HoverMenuDelay;
				this.timerDropHighlight.Restart();
			}
		}

		void UpdateRecentFileFromSelection()
		{
			if (!Control.ModifierKeys.HasFlag(Keys.Alt))
			{
				List<byte[]> list = new List<byte[]>();
				int num;
				foreach (IntPtr pidl in this.GetSelectedItemPIDL(out num))
				{
					using (ShellItem shellItem = new ShellItem(pidl, true))
					{
						if (shellItem.IsFolder)
						{
							return;
						}
						list.Add(shellItem.IDL);
					}
				}
				RecentFileManager.UpdateRecentFileLog(list);
			}
		}

		IntPtr GetItemPIDL(int index)
		{
			QTTabBarLib.Interop.IShellView shellView = null;
			IntPtr zero;
			try
			{
				int num = 0;
				QTTabBarLib.Interop.IShellBrowser shellBrowser = this.shellBrowser;
				int? num2 = (shellBrowser != null) ? new int?(shellBrowser.QueryActiveShellView(out shellView)) : null;
				if (num == num2.GetValueOrDefault() & num2 != null)
				{
					QTTabBarLib.Interop.IFolderView folderView = shellView as QTTabBarLib.Interop.IFolderView;
					IntPtr result;
					if (folderView != null && folderView.Item(index, out result) == 0)
					{
						return result;
					}
				}
				zero = IntPtr.Zero;
			}
			finally
			{
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return zero;
		}

		public object InvokeInDesktop(Delegate d, object[] args = null)
		{
			return this.syncControlDesktop.Invoke(d, args);
		}

		bool OnViewItemClick(ShellItem shellItem, EventClick click)
		{
			if (shellItem.Available && shellItem.IsReadyIfDrive)
			{
				int interactiveValueFromClick = UserEvents.GetInteractiveValueFromClick(click, null, UserEvents.ViewIconMiddleClick, null, UserEvents.ViewIconDoubleClick, UserEvents.ViewEnterKey);
				bool flag = UserEvents.IncludeSelectionForViewItemClick(click);
				if (UserEvents.IsIndexPersistentID(interactiveValueFromClick))
				{
					return true;
				}
				TargetView targetView = TargetView.Default;
				IList<ItemIDList> selection = flag ? this.GetSelectionItemIDList(true) : null;
				BarCommandOptions barCommandOptions = BarCommandOptions.IgnoreModKeys;
				switch (interactiveValueFromClick)
				{
				case 0:
					targetView = (TargetView)Config.Get(Scts.CapturingView);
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
					targetView = DesktopTool.GetTheOtherView();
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
				case 12:
					if (interactiveValueFromClick == 12)
					{
						barCommandOptions |= BarCommandOptions.Window;
					}
					else if (interactiveValueFromClick == 1 || interactiveValueFromClick == 4 || interactiveValueFromClick == 7 || interactiveValueFromClick == 10)
					{
						barCommandOptions |= BarCommandOptions.NoActivate;
					}
					if (shellItem.IsLink)
					{
						using (ShellItem shellItem2 = shellItem.ResolveLink(IntPtr.Zero, ResolveOption.ModalUI, Config.ResolverLongTimeout))
						{
							if (!shellItem2.Available)
							{
								ErrorDialog.Show(ErrorKind.DeadLink, IntPtr.Zero, "'" + shellItem.DisplayName + "'", "QTTabBar", shellItem.TargetPath);
								return false;
							}
							if (shellItem2.IsFolder && shellItem2.IsReadyIfDrive)
							{
								DesktopTool.OpenFolders(ShellUtils.AggregateIDLs(shellItem.IsFolder ? shellItem : shellItem2, selection), targetView, barCommandOptions);
								return true;
							}
							break;
						}
					}
					if (shellItem.IsFolder)
					{
						DesktopTool.OpenFolders(ShellUtils.AggregateIDLs(shellItem, selection), targetView, barCommandOptions);
						return true;
					}
					if (shellItem.HasPath && string.Equals(PathString.GetExtension(shellItem.Path), ".QTTabGroup", StringComparison.OrdinalIgnoreCase))
					{
						List<string> list = QGroupOpener.ReadGroupFiles(new string[]
						{
							shellItem.Path
						}, false, IntPtr.Zero);
						if (list.Count > 0)
						{
							DesktopTool.OpenGroups(list, targetView, barCommandOptions | BarCommandOptions.Async);
						}
						return true;
					}
					break;
				case 13:
				case 14:
				{
					bool fCut = interactiveValueFromClick == 14;
					shellItem.SetToClipboard(fCut, this.hwndListView);
					return true;
				}
				case 15:
					if (shellItem.IsFolder && ShellMethods.ClipboardContainsFileDropList(true, true))
					{
						FileOperationSound.Play(OperationSound.Paste, false, false);
						shellItem.PasteInto(OperationLogger.LogSite.Unknown);
					}
					return true;
				case 16:
					ShellMethods.ShowProperties(shellItem.IDL, this.hwndListView);
					return true;
				case 17:
					if (shellItem.HasPath)
					{
						ShellMethods.SetStringClipboard(shellItem.Path, true);
					}
					return true;
				}
			}
			return false;
		}

		bool OnViewFileItemClick(ShellItem shellItem, EventClick click)
		{
			int interactiveValueFromClick = UserEvents.GetInteractiveValueFromClick(click, null, UserEvents.ViewFileIconMiddleClick, null, null, null);
			bool flag = UserEvents.IncludeSelectionForViewItemClick(click);
			if (UserEvents.IsIndexPersistentID(interactiveValueFromClick))
			{
				UserEvents.Fire(interactiveValueFromClick, this, ShellUtils.AggregateIDLs(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null), UserEvents.MakeViewFileIconEventSource(click), TargetView.Default);
				return true;
			}
			switch (interactiveValueFromClick)
			{
			case 0:
			case 1:
			{
				bool fCut = interactiveValueFromClick == 1;
				shellItem.SetToClipboard(fCut, this.hwndListView);
				return true;
			}
			case 2:
				ShellMethods.ShowProperties(shellItem.IDL, this.hwndListView);
				return true;
			case 3:
				if (shellItem.HasPath)
				{
					ShellMethods.SetStringClipboard(shellItem.Path, true);
				}
				return true;
			default:
				return false;
			}
		}

		bool OnViewBackgroundClick(EventClick click)
		{
			int interactiveValueFromClick = UserEvents.GetInteractiveValueFromClick(click, null, UserEvents.ViewBackgroundMiddleClick, null, UserEvents.ViewBackgroundDoubleClick, null);
			switch (interactiveValueFromClick)
			{
			case 1:
				this.BrowseFolder();
				return true;
			case 2:
				DesktopTool.OpenFolders(((ItemIDList)ShellItem.RootIDL).AsArray<ItemIDList>(), TargetView.None, BarCommandOptions.IgnoreModKeys);
				return true;
			case 3:
			case 7:
			case 8:
				return true;
			case 4:
				ShellMethods.SetStringClipboard(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), true);
				return true;
			case 5:
				using (ShellItem desktop = ShellItem.Desktop)
				{
					ShellMethods.SetStringClipboard(desktop.DisplayName, true);
					return true;
				}
				break;
			case 6:
				break;
			case 9:
				this.InvokeDesktopCommand(ExplorerMenuCommand.SelectAll);
				return true;
			case 10:
				this.InvokeDesktopCommand(ExplorerMenuCommand.InvertSelection);
				return true;
			case 11:
			case 12:
				using (ShellItem desktop2 = ShellItem.Desktop)
				{
					IntPtr intPtr = ShellMethods.CreateNewItem(this.shellBrowser, desktop2, interactiveValueFromClick == 11, this.hwndListView, null);
					if (intPtr != IntPtr.Zero)
					{
						QTTabBarLib.Interop.PInvoke.CoTaskMemFree(intPtr);
					}
					return true;
				}
				goto IL_124;
			case 13:
				goto IL_124;
			case 14:
				this.CopyFromFolder(DragDropEffects.Move);
				return true;
			case 15:
				this.CopyFromFolder(DragDropEffects.Link);
				return true;
			case 16:
				this.InvokeDesktopCommand(ExplorerMenuCommand.Paste);
				return true;
			default:
				return true;
			}
			ShellMethods.ShowProperties(ShellItem.RootIDL, this.hwndListView);
			return true;
			IL_124:
			this.CopyFromFolder(DragDropEffects.Copy);
			return true;
		}

		static TargetView GetTheOtherView()
		{
			if (Config.Get(Scts.CapturingView) != 0)
			{
				return TargetView.Default;
			}
			if (!Config.Bool(Scts.ExtraViewPriority))
			{
				return TargetView.Second;
			}
			return TargetView.Third;
		}

		bool ShowSubDirTip(IntPtr pIDL, int iItem, bool fSkipFocusCheck, bool fExplicit)
		{
			if (fSkipFocusCheck || Config.Bool(Scts.SubDirTipForInactiveWindow) || this.hwndListView == QTTabBarLib.Interop.PInvoke.GetFocus())
			{
				try
				{
					string displayName = ShellMethods.GetDisplayName(pIDL, false);
					byte[] idldata = ShellMethods.GetIDLData(pIDL);
					bool fQTG;
					if (ExplorerManager.TryMakeSubFolderTipPath(ref displayName, ref idldata, false, fExplicit, out fQTG, IntPtr.Zero))
					{
						Rectangle subDirTipPos = this.GetSubDirTipPos(iItem);
						int tipSize = SubDirTip.GetTipSize(subDirTipPos.Location);
						Point point = new Point(QEnvironment.RightToLeft ? (subDirTipPos.Left + 1) : (subDirTipPos.Right - (tipSize + 1)), subDirTipPos.Bottom - (tipSize + 1));
						if (!fExplicit && (QTTabBarLib.Interop.PInvoke.WindowFromPoint(point) != this.hwndListView || QTTabBarLib.Interop.PInvoke.WindowFromPoint(point + new Size(tipSize, tipSize)) != this.hwndListView))
						{
							return false;
						}
						if (this.subDirTip == null)
						{
							this.subDirTip = new SubDirTip(this.hwndListView, new DesktopTool.RegexProvider());
							this.subDirTip.MenuItemClicked += this.subDirTip_MenuItemClicked;
							this.subDirTip.MenuItemRightClicked += this.subDirTip_MenuItemRightClicked;
							this.subDirTip.MouseLeaving += this.subDirTip_MouseLeaving;
							this.subDirTip.MenuClosed += this.subDirTip_MenuClosed;
						}
						this.subDirTip.ShowSubDirTip(idldata, point, fQTG, SubFolderTipSource.Desktop, TargetView.Default);
						return true;
					}
				}
				catch (Exception)
				{
				}
				return false;
			}
			return false;
		}

		void ShowSubDirTipForDesktopItems(object obj)
		{
			Point pnt;
			if (obj == null)
			{
				pnt = Control.MousePosition;
			}
			else
			{
				pnt = (Point)obj;
			}
			this.subDirTipTaskBar = this.CreateSubDirTip();
			this.subDirTipTaskBar.ShowMenu(new byte[2], pnt, false, false, false, false, SubFolderTipSource.Desktop, TargetView.Default, null);
			this.subDirTipTaskBar.FocusMenu();
		}

		void HideSubDirTip()
		{
			if (this.subDirTip != null && this.subDirTip.Visible)
			{
				this.subDirTip.HideSubDirTip(false);
				this.subDirIndex = -1;
			}
			this.itemIndexDROPHILITED = -1;
			this.HideGhostTip();
		}

		void HideSubDirTip_DesktopInactivated()
		{
			if (this.subDirTip != null && this.subDirTip.Visible)
			{
				this.subDirTip.OnExplorerInactivated();
				this.HideGhostTip();
			}
		}

		bool ShowGhostTip(int index)
		{
			bool result;
			using (ShellItem shellItem = new ShellItem(this.GetItemPIDL(index), true))
			{
				if (shellItem.Available)
				{
					string displayName = ShellMethods.GetDisplayName(shellItem.PIDL, false);
					byte[] idl = shellItem.IDL;
					bool fQTG;
					if (ExplorerManager.TryMakeSubFolderTipPath(ref displayName, ref idl, false, false, out fQTG, IntPtr.Zero))
					{
						Rectangle subDirTipPos = this.GetSubDirTipPos(index);
						int tipSize = SubDirTip.GetTipSize(subDirTipPos.Location);
						Point pnt = new Point(QEnvironment.RightToLeft ? (subDirTipPos.Left + 1) : (subDirTipPos.Right - (tipSize + 1)), subDirTipPos.Bottom - (tipSize + 1));
						if (this.ghostTip == null)
						{
							this.ghostTip = new GhostTip();
							this.ghostTip.Click += this.ghostTip_Click;
						}
						this.ghostTip.Show(idl, pnt, fQTG, index);
						return true;
					}
				}
				result = false;
			}
			return result;
		}

		void ghostTip_Click(object sender, EventArgs e)
		{
			this.HideSubDirTip();
			this.subDirTip.ShowSubDirTip(this.ghostTip.IDL, this.ghostTip.Location, this.ghostTip.QTG, SubFolderTipSource.FolderView, TargetView.Default);
			this.subDirTip.PerformClickByKey();
			this.subDirIndex = this.ghostTip.Index;
		}

		void HideGhostTip()
		{
			if (this.ghostTip != null)
			{
				this.ghostTip.Hide();
			}
		}

		void subDirTip_MenuItemClicked(object sender, ItemClickedEventArgs e)
		{
			TargetView targetView = TargetView.None;
			int interactiveValueFrom = UserEvents.GetInteractiveValueFrom(e.Button, UserEvents.SubFolderMenuClick, UserEvents.SubFolderMenuMiddleClick, null, null, false, false);
			switch (interactiveValueFrom)
			{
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
				targetView = (Config.Bool(Scts.ExtraViewPriority) ? TargetView.Third : TargetView.Second);
				break;
			}
			if (!e.MultipleItemClicked)
			{
				this.OnSubFolderSingleItemClick(sender, e, targetView, interactiveValueFrom);
				return;
			}
			this.OnSubFolderMultipleItemsClick(sender, targetView, interactiveValueFrom);
		}

		void OnSubFolderSingleItemClick(object sender, ItemClickedEventArgs e, TargetView targetView, int config)
		{
			IntPtr intPtr = (sender == this.subDirTip) ? this.hwndListView : this.hwndThis;
			QMenuItem qmenuItem = (QMenuItem)e.ClickedItem;
			if (qmenuItem.Genre == MenuGenre.SubDirTip_QTGRootItem)
			{
				if (config == 17)
				{
					GroupManager.SendToClipboardPaths(qmenuItem.Name.AsArray<string>());
					return;
				}
				if (config != 13 && config != 14 && config != 15 && config != 16)
				{
					BarCommandOptions barCommandOptions = BarCommandOptions.IgnoreModKeys | BarCommandOptions.Async;
					if (config == 1 || config == 4 || config == 7 || config == 10)
					{
						barCommandOptions |= BarCommandOptions.NoActivate;
					}
					else if (config == 12)
					{
						barCommandOptions |= BarCommandOptions.Window;
					}
					DesktopTool.OpenGroups(qmenuItem.Name.AsArray<string>(), targetView, barCommandOptions);
					return;
				}
			}
			else
			{
				if (qmenuItem.Genre == MenuGenre.SubDirTip_QTG)
				{
					BarCommandOptions barCommandOptions2 = BarCommandOptions.IgnoreModKeys;
					switch (config)
					{
					case 1:
					case 4:
					case 7:
					case 10:
						barCommandOptions2 |= BarCommandOptions.NoActivate;
						break;
					case 12:
						targetView = TargetView.None;
						barCommandOptions2 |= BarCommandOptions.Window;
						break;
					case 13:
					case 14:
					{
						bool fCut = config == 14;
						using (ShellItem shellItem = new ShellItem(qmenuItem.IDL, true))
						{
							shellItem.SetToClipboard(fCut, intPtr);
						}
						return;
					}
					case 15:
						return;
					case 16:
						ShellMethods.ShowProperties(qmenuItem.IDL, intPtr);
						return;
					case 17:
						using (ShellItem shellItem2 = new ShellItem(qmenuItem.IDL, true))
						{
							ShellMethods.SetStringClipboard(shellItem2.Path, true);
						}
						return;
					}
					QGroupOpener.OpenGroupFiles(qmenuItem.Path.AsArray<string>(), intPtr, targetView, barCommandOptions2);
					return;
				}
				if (qmenuItem.Target == MenuTarget.Folder)
				{
					ItemIDList obj = (ItemIDList)qmenuItem.IDL;
					switch (config)
					{
					case 0:
					case 3:
					case 6:
					case 9:
						DesktopTool.OpenFolders(obj.AsArray<ItemIDList>(), targetView, BarCommandOptions.IgnoreModKeys);
						return;
					case 1:
					case 4:
					case 7:
					case 10:
						DesktopTool.OpenFolders(obj.AsArray<ItemIDList>(), targetView, BarCommandOptions.NoActivate | BarCommandOptions.IgnoreModKeys);
						return;
					case 2:
					case 5:
					case 8:
					case 11:
						DesktopTool.OpenFolders(obj.AsArray<ItemIDList>(), targetView, BarCommandOptions.IgnoreModKeys);
						return;
					case 12:
						DesktopTool.OpenFolders(obj.AsArray<ItemIDList>(), targetView, BarCommandOptions.Window | BarCommandOptions.IgnoreModKeys);
						return;
					case 13:
					case 14:
					{
						bool fCut2 = config == 14;
						using (ShellItem shellItem3 = new ShellItem(qmenuItem.IDL, true))
						{
							shellItem3.SetToClipboard(fCut2, intPtr);
							return;
						}
						break;
					}
					case 15:
						break;
					case 16:
						goto IL_2A8;
					case 17:
						using (ShellItem shellItem4 = new ShellItem(qmenuItem.IDL, true))
						{
							ShellMethods.SetStringClipboard(shellItem4.Path, true);
							return;
						}
						goto IL_2E1;
					default:
						return;
					}
					if (!ShellMethods.ClipboardContainsFileDropList(true, true))
					{
						return;
					}
					using (ShellItem shellItem5 = new ShellItem(qmenuItem.IDL, true))
					{
						FileOperationSound.Play(OperationSound.Paste, false, false);
						shellItem5.PasteInto(OperationLogger.LogSite.Unknown);
						return;
					}
					IL_2A8:
					ShellMethods.ShowProperties(qmenuItem.IDL, intPtr);
					return;
				}
				IL_2E1:
				using (ShellItem shellItem6 = new ShellItem(qmenuItem.IDL, true))
				{
					if (!shellItem6.IsDeadLink(IntPtr.Zero, ResolveOption.UI))
					{
						string text = string.Empty;
						SHELLEXECUTEINFO shellexecuteinfo = default(SHELLEXECUTEINFO);
						shellexecuteinfo.cbSize = Marshal.SizeOf<SHELLEXECUTEINFO>(shellexecuteinfo);
						shellexecuteinfo.nShow = SHOWWINDOW.SHOWNORMAL;
						shellexecuteinfo.fMask = SEEMASK.IDLIST;
						shellexecuteinfo.lpIDList = shellItem6.PIDL;
						shellexecuteinfo.hwnd = intPtr;
						if (!string.IsNullOrEmpty(qmenuItem.Path))
						{
							text = PathString.MakeDefaultWorkingDirectoryStr(qmenuItem.Path);
							if (text.Length > 0)
							{
								shellexecuteinfo.lpDirectory = Marshal.StringToCoTaskMemUni(text);
							}
						}
						try
						{
							if (QTTabBarLib.Interop.PInvoke.ShellExecuteEx(ref shellexecuteinfo))
							{
								RecentFileManager.Add(new string[][]
								{
									new string[]
									{
										qmenuItem.Path,
										string.Empty,
										text,
										string.Empty,
										DateTime.Now.Ticks.ToString()
									}
								});
							}
							return;
						}
						finally
						{
							if (shellexecuteinfo.lpDirectory != IntPtr.Zero)
							{
								Marshal.FreeCoTaskMem(shellexecuteinfo.lpDirectory);
							}
						}
					}
					ErrorDialog.Show(ErrorKind.DeadLink, IntPtr.Zero, "'" + qmenuItem.Text + "'", "QTTabBar", shellItem6.TargetPath);
				}
			}
		}

		void OnSubFolderMultipleItemsClick(object sender, TargetView targetView, int config)
		{
			SubDirTip subDirTip = (SubDirTip)sender;
			IntPtr hwnd = (subDirTip == this.subDirTip) ? this.hwndListView : this.hwndThis;
			BarCommandOptions barCommandOptions = BarCommandOptions.IgnoreModKeys;
			switch (config)
			{
			case 1:
			case 4:
			case 7:
			case 10:
				barCommandOptions |= BarCommandOptions.NoActivate;
				break;
			case 12:
				if (subDirTip.ExecutedIDLs.Count > 0)
				{
					ExplorerOpener.Perform(subDirTip.ExecutedIDLs.ToItemIDList(), targetView, subDirTip.ExecutedGroups, 0, false, false);
					return;
				}
				if (subDirTip.ExecutedGroups.Count > 0)
				{
					ExplorerOpener.Perform(subDirTip.ExecutedGroups, targetView, 0, 0);
				}
				return;
			case 13:
			case 14:
			{
				List<string> list = new List<string>();
				foreach (byte[] idl in subDirTip.ExecutedIDLs)
				{
					using (ShellItem shellItem = new ShellItem(idl, false))
					{
						if (shellItem.HasPath)
						{
							list.Add(shellItem.Path);
						}
					}
				}
				if (list.Count > 0)
				{
					ShellMethods.SetClipboardFileDropPaths(list, config == 14, hwnd);
				}
				return;
			}
			case 15:
				ShellUtils.PasteInto(subDirTip.ExecutedIDLs.ToItemIDList(), hwnd);
				return;
			case 16:
				return;
			case 17:
			{
				string text = string.Empty;
				foreach (byte[] idl2 in subDirTip.ExecutedIDLs)
				{
					using (ShellItem shellItem2 = new ShellItem(idl2, false))
					{
						if (shellItem2.HasPath)
						{
							text = text + shellItem2.Path + "\r\n";
						}
					}
				}
				text += GroupManager.StringFromGroups(subDirTip.ExecutedGroups);
				ShellMethods.SetStringClipboard(text, true);
				return;
			}
			}
			if (subDirTip.ExecutedGroups.Count > 0)
			{
				DesktopTool.OpenGroups(subDirTip.ExecutedGroups, targetView, barCommandOptions | BarCommandOptions.Async);
			}
			if (subDirTip.ExecutedIDLs.Count > 0)
			{
				List<ItemIDList> list2 = new List<ItemIDList>();
				foreach (byte[] idl3 in subDirTip.ExecutedIDLs)
				{
					using (ShellItem shellItem3 = new ShellItem(idl3, false))
					{
						if (shellItem3.IsLink)
						{
							using (ShellItem shellItem4 = shellItem3.ResolveLink(IntPtr.Zero, ResolveOption.ModalUI, Config.ResolverLongTimeout))
							{
								if (shellItem4.Available && shellItem4.IsFolder)
								{
									if (shellItem3.IsFolder)
									{
										list2.Add(shellItem3);
									}
									else
									{
										list2.Add(shellItem4);
									}
								}
								continue;
							}
						}
						list2.Add(shellItem3);
					}
				}
				if (list2.Count > 0)
				{
					DesktopTool.OpenFolders(list2, targetView, barCommandOptions | BarCommandOptions.Async);
				}
			}
		}

		void subDirTip_MenuItemRightClicked(object sender, ItemRightClickedEventArgs e)
		{
			if (!e.MultipleItemClicked)
			{
				QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
				if (qmenuItem == null)
				{
					return;
				}
				using (ShellItem shellItem = new ShellItem(qmenuItem.IDL, false))
				{
					PopupMenuCommand popupMenuCommand = ShellMethods.PopUpContextMenu(shellItem, e.MakeRightClickedLocation(), ref e.MessageHandlerObject.ContextMenu2, e.MessageHandlerObject.Hwnd, SubDirTip.GetContextMenuCommands(TargetView.None), null);
					if (popupMenuCommand == PopupMenuCommand.OpenParent)
					{
						using (ShellItem parent = shellItem.Parent)
						{
							if (parent.Available)
							{
								DesktopTool.OpenFolders(parent.ItemIDList.AsArray<ItemIDList>(), TargetView.None, BarCommandOptions.Async);
							}
						}
						e.PostProcess = RightClickedPostProcess.CloseAll;
						return;
					}
					if (popupMenuCommand != PopupMenuCommand.RenameItem)
					{
						return;
					}
					DropDownMenuEx dropDownMenuEx = qmenuItem.Owner as DropDownMenuEx;
					if (dropDownMenuEx != null)
					{
						dropDownMenuEx.RenameItem(qmenuItem);
					}
					return;
				}
			}
			if (sender == this.subDirTip)
			{
				if (PopupMenuCommand.ShellContextMenuInvoked == ShellMethods.PopUpContextMenu(this.subDirTip.ExecutedIDLs, e.MakeRightClickedLocation(), ref e.MessageHandlerObject.ContextMenu2, e.MessageHandlerObject.Hwnd))
				{
					e.PostProcess = RightClickedPostProcess.CloseAll;
					return;
				}
			}
			else if (sender == this.subDirTipTaskBar && PopupMenuCommand.ShellContextMenuInvoked == ShellMethods.PopUpContextMenu(this.subDirTipTaskBar.ExecutedIDLs, e.MakeRightClickedLocation(), ref e.MessageHandlerObject.ContextMenu2, e.MessageHandlerObject.Hwnd))
			{
				e.PostProcess = RightClickedPostProcess.CloseAll;
			}
		}

		void subDirTip_MouseLeaving(object sender, EventArgs e)
		{
			if (this.hwndListView != QTTabBarLib.Interop.PInvoke.WindowFromPoint(Control.MousePosition))
			{
				this.HideSubDirTip();
			}
		}

		void subDirTip_MenuClosed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			this.HideGhostTip();
		}

		void timerDropHighlight_Tick(object sender, EventArgs e)
		{
			this.timerDropHighlight.Enabled = false;
			int num = this.itemIndexDROPHILITED;
			if (WindowUtil.InDragDropProcess)
			{
				if (num == this.View.CompatibleView.HitTest(Control.MousePosition))
				{
					using (ShellItem shellItem = new ShellItem(this.GetItemPIDL(num), true))
					{
						if (shellItem.Available)
						{
							if (this.subDirTip != null)
							{
								this.subDirTip.HideMenu();
							}
							if (!string.Equals(shellItem.Path, "::{645FF040-5081-101B-9F08-00AA002F954E}", StringComparison.OrdinalIgnoreCase) && this.ShowSubDirTip(shellItem.PIDL, num, true, false))
							{
								QTTabBarLib.Interop.PInvoke.SetForegroundWindow(this.hwndListView);
								this.HidePreviewTip(false);
								this.subDirTip.ShowMenuForDropHilited(DesktopTool.GetDesktopIconSize(), TargetView.Default);
								return;
							}
						}
					}
				}
				if (this.subDirTip != null && this.subDirTip.IsMouseOnMenus)
				{
					this.itemIndexDROPHILITED = -1;
					return;
				}
			}
			this.HideSubDirTip();
		}

		Rectangle GetSubDirTipPos(int iItem)
		{
			ListViewItemPortion portion;
			switch (this.View.CompatibleView.View)
			{
			case ListViewMode.Icon:
			case ListViewMode.Tile:
				portion = ListViewItemPortion.Icon;
				goto IL_37;
			case ListViewMode.Details:
			case ListViewMode.List:
				portion = ListViewItemPortion.Label;
				goto IL_37;
			}
			portion = ListViewItemPortion.Bounds;
			IL_37:
			return this.View.CompatibleView.GetItemBounds(iItem, 0, portion, false);
		}

		static int GetDesktopIconSize()
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\Shell\\Bags\\1\\Desktop"))
			{
				if (registryKey != null)
				{
					return (int)registryKey.GetValue("IconSize", 48);
				}
			}
			return 48;
		}

		bool ShowPreviewTip(QHitTestInfo hitTestInfo, bool fKey, bool fManual)
		{
			using (ShellItem shellItem = new ShellItem(this.GetItemPIDL(hitTestInfo.index), true))
			{
				if (shellItem.HasPath)
				{
					if (PathString.IsNamespace(shellItem.Path) || (PathString.IsNetwork(shellItem.Path) && !Config.Bool(Scts.PreviewForFileInNetwork)))
					{
						return false;
					}
					if (hitTestInfo.fvm == QTTabBarLib.Interop.FOLDERVIEWMODE.FVM_DETAILS && hitTestInfo.AutomationId != "System.ItemNameDisplay")
					{
						return false;
					}
					string ext = PathString.GetExtension(shellItem.Path).ToLower();
					string path = shellItem.Path;
					if (shellItem.IsLink)
					{
						using (ShellItem shellItem2 = shellItem.ResolveLink(IntPtr.Zero, ResolveOption.Silent, fManual ? 3000 : 150))
						{
							if (!shellItem2.Available || !shellItem2.HasPath)
							{
								return false;
							}
							path = shellItem2.Path;
							ext = PathString.GetExtension(shellItem2.Path).ToLower();
						}
					}
					if (PreviewTip.ExtIsSupportedAndEnabled(ext))
					{
						if (PreviewTip.IsByKey(this.PreviewIDWindow) && !fKey)
						{
							PreviewTip.fCurrentSourceByKey = false;
							return true;
						}
						hitTestInfo.Path = path;
						return this.previewDelayer.ShowPreview(hitTestInfo, fKey, fKey || PreviewTip.CurrentPreviewMode == PreviewWaitingMode.Waiting || PreviewTip.IsVisibleFor(this.PreviewIDWindow));
					}
					else
					{
						this.HidePreviewTip(false);
					}
				}
			}
			return false;
		}

		void ShowPreviewCallback(bool fNoDelay)
		{
			QHitTestInfo qhitTestInfo = new QHitTestInfo(this.previewDelayer.HitTestInfo.hwnd, this.View.ViewMode, Control.MousePosition, false, false, true);
			if (fNoDelay || (QUIAutomation.HitTestOnView(qhitTestInfo) && qhitTestInfo.index == this.previewDelayer.HitTestInfo.index))
			{
				this.StillWantPreview = true;
				this.fMouseHoverOnPreviewShowing = !this.previewDelayer.ByKey;
				PreviewOptions previewOptions = this.previewDelayer.ByKey ? PreviewOptions.ByKey : PreviewOptions.None;
				PreviewTip.Show(this.previewDelayer.HitTestInfo.Path, this.previewDelayer.HitTestInfo.pntForThumbnail, this.previewDelayer.HitTestInfo.UIItemBounds.Location, this.previewDelayer.HitTestInfo.UIItemBounds, previewOptions, this.CreatePreviewWindowBucket());
			}
		}

		void ShowPreviewTipForSelectedItem(bool fManual)
		{
			QHitTestInfo qhitTestInfo = new QHitTestInfo(this.hwndListView, this.View.ViewMode, Point.Empty, false, true, true);
			if (QUIAutomation.GetSelectedItemBounds(qhitTestInfo))
			{
				if (qhitTestInfo.index == this.previewDelayer.Index && PreviewTip.IsVisibleFor(this.PreviewIDWindow))
				{
					return;
				}
				qhitTestInfo.AutomationId = "System.ItemNameDisplay";
				this.ShowPreviewTip(qhitTestInfo, true, fManual);
			}
		}

		public void HidePreviewTip(bool fForce = false)
		{
			try
			{
				if (fForce && PreviewTip.IsByKey(this.PreviewIDWindow))
				{
					PreviewTip.fCurrentSourceByKey = false;
				}
				this.StillWantPreview = false;
				if (PreviewTip.Hide(this.PreviewIDWindow, false))
				{
					this.previewDelayer.Clear();
				}
			}
			catch (Exception)
			{
			}
		}

		void timerSelectionChanged_Tick(object sender, EventArgs e)
		{
			this.timerSelectionChanged.Enabled = false;
			if (QTTabBarLib.Interop.PInvoke.GetCapture() == IntPtr.Zero && QTTabBarLib.Interop.PInvoke.GetFocus() == this.hwndListView && PreviewTip.IsEnabled && !ShellFileOperation.NowDeleting && !Config.Bool(Scts.PreviewWithShiftKeyDown))
			{
				this.ShowPreviewTipForSelectedItem(false);
			}
			if (this.View.VistaLayout)
			{
				this.View.CompatibleView.HideFocus(true);
			}
		}

		void ShowPreviewTipByShiftKey()
		{
			if (QTTabBarLib.Interop.PInvoke.GetCapture() == IntPtr.Zero && QTTabBarLib.Interop.PInvoke.GetFocus() == this.hwndListView && PreviewTip.IsEnabled && !ShellFileOperation.NowDeleting && Config.Bool(Scts.PreviewWithShiftKeyDown))
			{
				this.ShowPreviewTipForSelectedItem(false);
			}
		}

		PreviewWindowBucket CreatePreviewWindowBucket()
		{
			return new PreviewWindowBucket(this.PreviewIDWindow, this.hwndListView, this.hwndListView, IntPtr.Zero)
			{
				SourceWindow = this
			};
		}

		IntPtr PreviewIDWindow
		{
			get
			{
				return this.hwndListView;
			}
		}

		public bool StillWantPreview
		{
			get
			{
				if (this.fMouseHoverOnPreviewShowing)
				{
					return this.fStillWantPreview && this.View.ListViewHandle == QTTabBarLib.Interop.PInvoke.WindowFromPoint(Control.MousePosition);
				}
				return this.fStillWantPreview;
			}
			set
			{
				this.fStillWantPreview = value;
				this.fMouseHoverOnPreviewShowing = false;
			}
		}

		internal bool InvokeDesktopCommand(CommandInfoBase info)
		{
			if (this.syncControlDesktop.InvokeRequired)
			{
				return (bool)this.syncControlDesktop.Invoke(new Func<bool>(() => this.InvokeDesktopCommandCore(info)));
			}
			return this.InvokeDesktopCommandCore(info);
		}

		bool InvokeDesktopCommandCore(CommandInfoBase info)
		{
			BarCommand command = info.Command;
			if (command <= BarCommand.RenameItem)
			{
				if (command <= BarCommand.GetCurrentPath)
				{
					switch (command)
					{
					case BarCommand.CreateNewApplicationLauncher:
					case BarCommand.GetApplicationLauncher:
					case BarCommand.DeleteApplicationLauncher:
						goto IL_78D;
					case BarCommand.LaunchApplication:
						try
						{
							if (!string.IsNullOrEmpty(info.Str))
							{
								AppLauncher.Execute(info.Str, this.hwndListView, new TokenReplacer(this.GetSelection(), ShellItem.Desktop));
							}
						}
						catch
						{
						}
						return true;
					case BarCommand.LaunchApplicationByMia:
					case BarCommand.LaunchApplicationByIDL:
						return false;
					case BarCommand.DeleteSelectedFiles:
						this.DeleteSelection(info.Bool || info.Options.HasFlag(BarCommandOptions.Nuke));
						return true;
					default:
						if (command - BarCommand.GetWindowText > 1)
						{
							return false;
						}
						using (ShellItem desktop = ShellItem.Desktop)
						{
							info.ReturnString = ShellMethods.GetDisplayName(desktop.PIDL, info.Command == BarCommand.GetWindowText);
						}
						return true;
					}
				}
				else
				{
					switch (command)
					{
					case BarCommand.ClipboardSelectionPaths:
					case BarCommand.ClipboardSelectionPathsUNC:
					case BarCommand.ClipboardSelectionNames:
					case BarCommand.ClipboardSelectionHashes:
						break;
					case BarCommand.ClipboardCurrentPath:
					case BarCommand.ClipboardCurrentPathUNC:
					case BarCommand.ClipboardCurrentName:
						using (ShellItem desktop2 = ShellItem.Desktop)
						{
							ShellMethods.SetStringClipboard((info.Command == BarCommand.ClipboardCurrentPath) ? desktop2.Path : ((info.Command == BarCommand.ClipboardCurrentPathUNC) ? PathString.GetUniversalName(desktop2.Path) : desktop2.DisplayName), true);
						}
						return true;
					case BarCommand.ClipboardAllTabPaths:
					case BarCommand.ClipboardAllTabPathsUNC:
					case BarCommand.ClipboardPathUNC:
					case BarCommand.ViewLeft:
					case BarCommand.ViewUp:
					case BarCommand.ViewRight:
					case BarCommand.ViewDown:
					case BarCommand.GetCurrentView:
					case BarCommand.ViewSelectFromCursor:
					case BarCommand.SetFolderOptions:
					case BarCommand.GetFolderOptions:
						return false;
					case BarCommand.ClipboardPath:
					case BarCommand.ClipboardName:
						goto IL_78D;
					case BarCommand.ViewSort:
						this.Sort(info.Str, info.Int);
						return true;
					case BarCommand.ViewPasteInto:
						this.PasteIntoSelection(this.hwndListView);
						return true;
					case BarCommand.GetViewSort:
						info.ReturnString = this.GetSortString(info.Int);
						return true;
					case BarCommand.GetViewSortDirection:
						info.ReturnInt32 = this.GetSortDirection();
						return true;
					default:
						switch (command)
						{
						case BarCommand.ShowHashWindowForSelection:
							break;
						case BarCommand.ShowKeyFinder:
						case BarCommand.Alert:
						case BarCommand.MessageBox:
						case BarCommand.InputBox:
						case BarCommand.PlaySound:
						case BarCommand.DeleteMRU:
						case BarCommand.RenameItem:
							goto IL_78D;
						case BarCommand.RefreshIconCache:
						case BarCommand.RefreshFolderSettings:
						case BarCommand.GetModifierKeys:
						case BarCommand.CopyToTab:
						case BarCommand.MoveToTab:
						case BarCommand.CreateLinkInTab:
						case BarCommand.CopyFromFolder:
						case BarCommand.MoveFromFolder:
						case BarCommand.LinkFromFolder:
						case BarCommand.RenameTab:
							return false;
						case BarCommand.SaveDesktopIconPos:
							ShellUtils.SaveDesktopIconPositions(new Win32Window(this.hwndListView), info.Str);
							return true;
						case BarCommand.LoadDesktopIconPos:
							ShellUtils.LoadDesktopIconPositions(new Win32Window(this.hwndListView), info.Str);
							return true;
						case BarCommand.CreateNewFolder:
							if (info.Str != null && Path.IsPathRooted(info.Str))
							{
								DirectoryInfo directoryInfo = Directory.CreateDirectory(info.Str);
								if (directoryInfo.Exists)
								{
									info.ReturnString = directoryInfo.FullName;
									if (info.Int == 1)
									{
										using (ShellItem shellItem = new ShellItem(directoryInfo.FullName))
										{
											DesktopTool.OpenFolders(shellItem.ItemIDList.AsArray<ItemIDList>(), info.TargetView, BarCommandOptions.IgnoreModKeys);
										}
									}
								}
								return true;
							}
							using (ShellItem desktop3 = ShellItem.Desktop)
							{
								using (ShellItem shellItem2 = new ShellItem(ShellMethods.CreateNewItem(this.shellBrowser, desktop3, true, this.hwndListView, info.Str), true))
								{
									if (shellItem2.Available)
									{
										if (shellItem2.HasPath)
										{
											info.ReturnString = shellItem2.Path;
										}
										if (info.Int == 1)
										{
											DesktopTool.OpenFolders(shellItem2.ItemIDList.AsArray<ItemIDList>(), info.TargetView, BarCommandOptions.IgnoreModKeys);
										}
									}
								}
							}
							return true;
						case BarCommand.CreateNewTxtFile:
							if (info.Str != null)
							{
								if (Path.IsPathRooted(info.Str))
								{
									info.ReturnString = FileOperationHelper.CreateNewFileFromPath(null, info.Str, info.Bool, info.Scripting);
									return true;
								}
								if (info.Str.Contains(Path.DirectorySeparatorChar.ToString()))
								{
									info.ReturnString = FileOperationHelper.CreateNewFileFromPath(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), info.Str, info.Bool, info.Scripting);
									return true;
								}
							}
							using (ShellItem shellItem3 = new ShellItem(Environment.GetFolderPath(Environment.SpecialFolder.Desktop)))
							{
								using (ShellItem shellItem4 = new ShellItem(ShellMethods.CreateNewItem(null, shellItem3, false, this.hwndListView, info.Str), true))
								{
									if (shellItem4.HasPath)
									{
										info.ReturnString = shellItem4.Path;
									}
								}
							}
							return true;
						case BarCommand.ShowProperties:
							if (!ShellMethods.IsIDLNullOrEmpty(info.IDL))
							{
								ShellMethods.ShowProperties(info.IDL, IntPtr.Zero);
							}
							else if (!string.IsNullOrEmpty(info.Str))
							{
								using (ShellItem shellItem5 = new ShellItem(info.Str))
								{
									if (shellItem5.Available)
									{
										ShellMethods.ShowProperties(shellItem5.IDL, IntPtr.Zero);
									}
								}
							}
							return true;
						default:
							return false;
						}
						break;
					}
				}
			}
			else if (command <= BarCommand.Import)
			{
				if (command - BarCommand.AnalyzeFolder > 2)
				{
					if (command - BarCommand.Export > 1)
					{
						return false;
					}
					goto IL_78D;
				}
			}
			else
			{
				switch (command)
				{
				case BarCommand.ShowMessageForm:
					goto IL_78D;
				case BarCommand.GetSelectionInDekstop:
					break;
				case BarCommand.SetSelectionInDesktop:
					goto IL_358;
				case BarCommand.GetDataInternal:
				{
					Tuple<SlotDataType, object> slotdata = CommandDataSlot.GetSlotdata(info.Int);
					if (slotdata != null)
					{
						info.ReturnInt32 = (int)slotdata.Item1;
						info.ReturnObject = slotdata.Item2;
						info.ReturnBoolean = true;
					}
					return true;
				}
				case BarCommand.SetDataInternal:
					if (info.Ints != null && info.Ints.Length == 2)
					{
						int slot = info.Ints[0];
						int type = info.Ints[1];
						CommandDataSlot.SetSlotData(slot, (SlotDataType)type, info.Object);
						info.ReturnBoolean = true;
					}
					return true;
				default:
					if (command - BarCommand.GetClipboardString <= 1)
					{
						goto IL_78D;
					}
					if (command != BarCommand.MakeMia)
					{
						return false;
					}
					if (info.Strs != null && info.Strs.Length != 0 && !string.IsNullOrWhiteSpace(info.Strs[0]))
					{
						MenuItemArguments menuItemArguments = new MenuItemArguments(info.Strs[0], info.Strs[1] ?? string.Empty, info.Strs[2] ?? string.Empty, 0, MenuGenre.None);
						new TokenReplacer(this.GetSelection(), ShellItem.Desktop).Process(menuItemArguments);
						info.ReturnStringArray = new string[]
						{
							menuItemArguments.Path,
							menuItemArguments.Argument,
							menuItemArguments.WorkingDirectory
						};
					}
					return true;
				}
			}
			try
			{
				List<string> list = new List<string>();
				int num;
				foreach (IntPtr pidl in this.GetSelectedItemPIDL(out num))
				{
					using (ShellItem shellItem6 = new ShellItem(pidl, true))
					{
						if (info.Command == BarCommand.ClipboardSelectionNames)
						{
							list.Add(shellItem6.DisplayName);
						}
						else if (shellItem6.HasPath)
						{
							string text = shellItem6.Path;
							if (info.Command == BarCommand.ClipboardSelectionPathsUNC)
							{
								text = PathString.GetUniversalName(text);
							}
							list.Add(text);
						}
					}
				}
				BarCommand command2 = info.Command;
				if (command2 <= BarCommand.ShowHashWindowForSelection)
				{
					if (command2 - BarCommand.ClipboardSelectionPaths > 2)
					{
						if (command2 != BarCommand.ClipboardSelectionHashes)
						{
							if (command2 == BarCommand.ShowHashWindowForSelection)
							{
								FileHashComputer.ShowForm(list);
							}
						}
						else
						{
							QHash.GetForPath(list, this.hwndListView);
						}
					}
					else
					{
						ShellMethods.SetStringClipboard(list, true);
					}
				}
				else if (command2 - BarCommand.AnalyzeFolder > 1)
				{
					if (command2 != BarCommand.CreateSymbolicLink)
					{
						if (command2 == BarCommand.GetSelectionInDekstop)
						{
							info.ReturnStringArray = list.ToArray();
						}
					}
					else
					{
						Link.CreateFromPath((list.Count > 0) ? list[0] : null, new Win32Window(this.hwndListView), Control.MousePosition);
					}
				}
				else
				{
					string text2 = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
					foreach (string text3 in list)
					{
						if (Directory.Exists(text3))
						{
							text2 = text3;
							break;
						}
					}
					if (info.Command == BarCommand.AnalyzeFolder)
					{
						AppLauncher.ExecuteDirectoryAnalyzer(info.Str ?? text2);
					}
					else
					{
						AppLauncher.ExecuteAttributeEditor(info.Str ?? text2);
					}
				}
				return true;
			}
			catch
			{
				return false;
			}
			IL_358:
			List<string> lstItems = (info.Strs == null) ? new List<string>() : new List<string>(info.Strs);
			info.ReturnBoolean = this.shellBrowser.TrySetSelection(ShellUtils.ParseSelectionData(lstItems, null, this.shellBrowser), null, null);
			return true;
			IL_78D:
			CommandInvoker.InvokeNeutral(info, this.hwndListView);
			return true;
		}

		bool ICommandInvokerWindow.InvokeCommand(CommandInfo info)
		{
			return this.InvokeDesktopCommand(info);
		}

		CustomViewBase ICommandInvokerWindow.GetView(TargetView targetView)
		{
			return this.View;
		}

		IntPtr ICommandInvokerWindow.CommandWindowHandle
		{
			get
			{
				return this.hwndListView;
			}
		}

		internal static bool EnableDesktopTool(bool fForceEnable)
		{
			return false;
		}

		static Bitmap[] CreateBitmaps()
		{
			if (Config.Bool(Scts.Desktop_EnableTitleSkin) && File.Exists(Config.Path_DesktopToolMenuImage))
			{
				try
				{
					Bitmap[] array = new Bitmap[4];
					using (Bitmap bitmap = new Bitmap(Config.Path_DesktopToolMenuImage))
					{
						if (bitmap.Width < 16 || bitmap.Height < 32)
						{
							return null;
						}
						int num = bitmap.Height / 2;
						array[0] = bitmap.CloneEx(new Rectangle(0, 0, 16, 16), PixelFormat.Format32bppArgb);
						array[1] = bitmap.CloneEx(new Rectangle(0, 16, 16, 16), PixelFormat.Format32bppArgb);
						if (bitmap.Width > 31 && bitmap.Height > 31)
						{
							array[2] = bitmap.CloneEx(new Rectangle(16, 0, bitmap.Width - 16, num), PixelFormat.Format32bppArgb);
							array[3] = bitmap.CloneEx(new Rectangle(16, num, bitmap.Width - 16, num), PixelFormat.Format32bppArgb);
						}
					}
					if (string.Equals(PathString.GetExtension(Config.Path_DesktopToolMenuImage), ".bmp", StringComparison.OrdinalIgnoreCase))
					{
						array[0].MakeTransparent(Color.Magenta);
						array[1].MakeTransparent(Color.Magenta);
						if (array[2] != null)
						{
							array[2].MakeTransparent(Color.Magenta);
						}
						if (array[3] != null)
						{
							array[3].MakeTransparent(Color.Magenta);
						}
					}
					return array;
				}
				catch
				{
				}
			}
			return null;
		}

		void contextMenu_Opened(object sender, EventArgs e)
		{
			if ((this.fNowOpeningSingle_DesktopContens || (Config.Bool(Scts.Desktop_IncludeDesktop) && this.ExpandState[4])) && this.subDirTipTaskBar != null)
			{
				this.subDirTipTaskBar.NotifyDekstopContentsVisibleChange(true);
			}
		}

		void contextMenu_Closing(object sender, ToolStripDropDownClosingEventArgs e)
		{
			if (this.fCancelClosing)
			{
				e.Cancel = true;
				this.fCancelClosing = false;
				return;
			}
			if (this.fRootReordered)
			{
				this.fRootReordered = false;
				List<int> list = new List<int>();
				int num = 0;
				while (num < this.contextMenu.Items.Count && list.Count != 5)
				{
					ToolStripItem toolStripItem = this.contextMenu.Items[num];
					if (toolStripItem is DesktopTool.TitleMenuItem)
					{
						if (toolStripItem == this.tmiGroup || toolStripItem == this.tmiLabel_Group)
						{
							list.Add(0);
						}
						else if (toolStripItem == this.tmiHistory || toolStripItem == this.tmiLabel_History)
						{
							list.Add(1);
						}
						else if (toolStripItem == this.tmiUserApp || toolStripItem == this.tmiLabel_UserApp)
						{
							list.Add(2);
						}
						else if (toolStripItem == this.tmiRecentFile || toolStripItem == this.tmiLabel_RecentFile)
						{
							list.Add(3);
						}
						else if (toolStripItem == this.tmiDesktop || toolStripItem == this.tmiLabel_Desktop)
						{
							list.Add(4);
						}
					}
					num++;
				}
				if (list.Count < 5)
				{
					for (int i = 0; i < 5; i++)
					{
						if (!list.Contains(i))
						{
							list.Add(i);
						}
					}
				}
				this.lstItemOrder.Clear();
				for (int j = 0; j < list.Count; j++)
				{
					this.lstItemOrder.Add(list[j]);
				}
				this.SaveSetting();
			}
		}

		void contextMenu_Closed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			if ((this.fNowOpeningSingle_DesktopContens || (Config.Bool(Scts.Desktop_IncludeDesktop) && this.ExpandState[4])) && this.subDirTipTaskBar != null)
			{
				this.subDirTipTaskBar.NotifyDekstopContentsVisibleChange(false);
			}
			this.fNowOpeningSingle_DesktopContens = false;
			if (this.subDirTipTaskBar != null)
			{
				this.HideThumbnailForMenu(true);
			}
		}

		void contextMenu_ReorderFinished(object sender, ToolStripItemClickedEventArgs e)
		{
			this.fRootReordered = (e.ClickedItem is DesktopTool.TitleMenuItem);
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem == null)
			{
				return;
			}
			if (qmenuItem.Genre == MenuGenre.Group)
			{
				this.lstGroupItems.Clear();
				using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar\\Groups"))
				{
					int num = 1;
					registryKey.DeleteAllValues();
					foreach (object obj in this.contextMenu.Items)
					{
						ToolStripItem toolStripItem = (ToolStripItem)obj;
						QMenuItem qmenuItem2 = toolStripItem as QMenuItem;
						if (qmenuItem2 != null)
						{
							if (qmenuItem2.Genre == MenuGenre.Group)
							{
								registryKey.SetValue(qmenuItem2.GroupItemInfo.Name, qmenuItem2.GroupItemInfo.KeyboardShortcut);
								this.lstGroupItems.Add(qmenuItem2);
							}
						}
						else if (toolStripItem is ToolStripSeparator && toolStripItem.Name == "groupSep")
						{
							registryKey.SetValue("Separator" + num++.ToString(), 0);
							this.lstGroupItems.Add(toolStripItem);
						}
					}
				}
				GroupManager.Initialize(false, true);
				InstanceManager.SyncProcesses(32772, IntPtr.Zero, IntPtr.Zero, true);
				return;
			}
			if (qmenuItem.Genre == MenuGenre.Application)
			{
				this.lstUserAppItems.Clear();
				using (RegistryKey registryKey2 = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar\\AppLauncher"))
				{
					registryKey2.DeleteAllValues();
					int num2 = 1;
					string[] value = new string[]
					{
						string.Empty,
						string.Empty,
						string.Empty,
						string.Empty
					};
					foreach (object obj2 in this.contextMenu.Items)
					{
						ToolStripItem toolStripItem2 = (ToolStripItem)obj2;
						QMenuItem qmenuItem3 = toolStripItem2 as QMenuItem;
						if (qmenuItem3 != null)
						{
							if (qmenuItem3.Genre == MenuGenre.Application)
							{
								string[] value2;
								if (qmenuItem3.Target == MenuTarget.VirtualFolder)
								{
									registryKey2.SetValue(qmenuItem3.Name, new byte[0]);
								}
								else if (LauncherManager.TryGet(qmenuItem3.Name, out value2))
								{
									registryKey2.SetValue(qmenuItem3.Name, value2);
								}
								this.lstUserAppItems.Add(toolStripItem2);
							}
						}
						else if (toolStripItem2 is ToolStripSeparator && toolStripItem2.Name == "appSep")
						{
							registryKey2.SetValue("Separator" + num2++.ToString(), value);
							this.lstUserAppItems.Add(toolStripItem2);
						}
					}
				}
				LauncherManager.Initialize(false);
				InstanceManager.SyncProcesses(32774, IntPtr.Zero, IntPtr.Zero, true);
			}
		}

		void contextMenu_Renaming(object sender, QCancelEventArgs e)
		{
			if (e.QMenuItem.Genre == MenuGenre.Group)
			{
				GroupItemInfo groupItemInfo = e.QMenuItem.GroupItemInfo;
				if (groupItemInfo != null)
				{
					e.DisplayName = groupItemInfo.Name;
					return;
				}
				e.Cancel = true;
				return;
			}
			else
			{
				if (e.QMenuItem.Genre == MenuGenre.Application)
				{
					e.DisplayName = e.QMenuItem.Name;
					return;
				}
				if (DesktopTool.MenuGenreIsDesktopContentsExTitles(e.QMenuItem.Genre))
				{
					using (ShellItem shellItem = new ShellItem(e.QMenuItem.IDL, false))
					{
						if (shellItem.Available && shellItem.IsFileSystem && shellItem.CanRename)
						{
							e.DisplayName = shellItem.DisplayName;
							return;
						}
						e.Cancel = true;
						return;
					}
				}
				e.Cancel = true;
				return;
			}
		}

		void contextMenu_Renamed(object sender, QCancelEventArgs e)
		{
			if (e.QMenuItem.Genre == MenuGenre.Group)
			{
				string text = GroupManager.Rename(e.QMenuItem.GroupItemInfo, e.DisplayName);
				if (!string.IsNullOrEmpty(text))
				{
					e.QMenuItem.Text = PathString.MakeMenuEllipsis(text);
					return;
				}
				e.Cancel = true;
				return;
			}
			else
			{
				if (e.QMenuItem.Genre != MenuGenre.Application)
				{
					if (DesktopTool.MenuGenreIsDesktopContentsExTitles(e.QMenuItem.Genre))
					{
						this.contextMenu.folderDropDownMenu_Renamed(sender, e);
					}
					return;
				}
				string text2 = MenuUtility.RenameAppLauncherItem(e.QMenuItem, e.DisplayName);
				if (!string.IsNullOrEmpty(text2))
				{
					e.QMenuItem.Name = text2;
					e.QMenuItem.Text = PathString.MakeMenuEllipsis(text2);
					return;
				}
				e.Cancel = true;
				return;
			}
		}

		void dropDowns_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			DesktopTool.TitleMenuItem titleMenuItem = e.ClickedItem as DesktopTool.TitleMenuItem;
			if (titleMenuItem != null)
			{
				if (titleMenuItem.IsOpened)
				{
					this.OnLabelTitleClickedToClose(titleMenuItem.Genre);
				}
				else
				{
					this.OnSubMenuTitleClickedToOpen(titleMenuItem.Genre);
				}
				this.ExpandStateChanged();
				return;
			}
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem == null)
			{
				return;
			}
			if (qmenuItem.Genre == MenuGenre.Group)
			{
				DesktopTool.OpenGroups(qmenuItem.GroupItemInfo.Name.AsArray<string>(), TargetView.None, BarCommandOptions.Async);
				return;
			}
			if (qmenuItem.Genre == MenuGenre.RecentlyClosedTab)
			{
				DesktopTool.OpenFolders(((ItemIDList)qmenuItem.IDL).AsArray<ItemIDList>(), TargetView.None, BarCommandOptions.Async);
				return;
			}
			if (qmenuItem.Genre == MenuGenre.Application && qmenuItem.Target == MenuTarget.File)
			{
				if (!qmenuItem.MenuItemArguments.TokenReplaced)
				{
					new TokenReplacer(null, ShellItem.Desktop).Process(qmenuItem.MenuItemArguments);
				}
				AppLauncher.Execute(qmenuItem.MenuItemArguments, IntPtr.Zero);
				return;
			}
			if (qmenuItem.Genre == MenuGenre.RecentFile)
			{
				AppLauncher.Execute(qmenuItem.MenuItemArguments, IntPtr.Zero);
				return;
			}
			if (DesktopTool.MenuGenreIsDesktopContentsExTitles(qmenuItem.Genre))
			{
				this.subDirTip_MenuItemClicked(this.subDirTipTaskBar, new ItemClickedEventArgs(qmenuItem, false, MouseButtons.Left, TargetView.Default));
			}
		}

		void dropDowns_ItemRightClicked(object sender, ItemRightClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem == null)
			{
				return;
			}
			DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
			Point pnt = e.MakeRightClickedLocation();
			if (qmenuItem.Genre == MenuGenre.Group)
			{
				PopupMenuCommand popupMenuCommand;
				byte[] idl = MenuUtility.TrackGroupContextMenu(qmenuItem.GroupItemInfo.Name, pnt, dropDownMenuEx.Handle, false, out popupMenuCommand);
				if (!ShellMethods.IsIDLNullOrEmpty(idl))
				{
					DesktopTool.OpenFolders(((ItemIDList)idl).AsArray<ItemIDList>(), TargetView.None, (BarCommandOptions)0);
					return;
				}
				switch (popupMenuCommand)
				{
				case PopupMenuCommand.RenameItem:
					dropDownMenuEx.RenameItem(qmenuItem);
					return;
				case PopupMenuCommand.ToggleTextLabel:
					break;
				case PopupMenuCommand.SetIcon:
				{
					IconPickDialog iconPickDialog = new IconPickDialog();
					iconPickDialog.IconResource = qmenuItem.GroupItemInfo.IconResource;
					if (DialogResult.OK == iconPickDialog.ShowDialog(new Win32Window(dropDownMenuEx.Handle)))
					{
						qmenuItem.GroupItemInfo.IconResource = iconPickDialog.IconResource;
						GroupManager.Save(true);
						return;
					}
					break;
				}
				case PopupMenuCommand.RemoveIcon:
					qmenuItem.GroupItemInfo.IconResource = null;
					GroupManager.Save(true);
					return;
				default:
					if (popupMenuCommand == PopupMenuCommand.CreateGroupFile)
					{
						dropDownMenuEx.ForceClose();
						QGroupOpener.CreateGroupFile(qmenuItem.GroupItemInfo.Name, this);
						e.PostProcess = RightClickedPostProcess.CloseAll;
						return;
					}
					if (popupMenuCommand != PopupMenuCommand.RemoveGroupItem)
					{
						return;
					}
					this.fNowModalDialog = true;
					dropDownMenuEx.TryRemoveItem(qmenuItem, string.Format(StringResources.Dialogs.Group[3], qmenuItem.GroupItemInfo.Name), StringResources.Dialogs.Group[4], Scts.NoDialogForRemoveGroupItem, new Action<QMenuItem>(MenuUtility.RemoveGroupItem), false);
					this.fNowModalDialog = false;
					QTTabBarLib.Interop.PInvoke.SetWindowPos(this.contextMenu.Handle, W32.HWND_BOTTOM, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
					if (dropDownMenuEx.Items.Count == 0)
					{
						e.PostProcess = RightClickedPostProcess.Close;
						return;
					}
					break;
				}
			}
			else
			{
				if (sender == this.contextMenu && this.subDirTipTaskBar != null)
				{
					this.HideThumbnailForMenu(true);
				}
				using (ShellItem shellItem = (qmenuItem.Genre == MenuGenre.RecentlyClosedTab || qmenuItem.Genre == MenuGenre.GroupSubItem || DesktopTool.MenuGenreIsDesktopContentsExTitles(qmenuItem.Genre)) ? new ShellItem(qmenuItem.IDL, IntPtr.Zero, ResolveOption.UI, Config.ResolverLongTimeout, false) : new ShellItem(qmenuItem.Path, IntPtr.Zero, ResolveOption.UI, Config.ResolverLongTimeout))
				{
					PopupMenuCommand[] commands;
					if (shellItem.Available)
					{
						commands = MenuUtility.MakePopupMenuCommandForMenuItem(qmenuItem, true);
					}
					else if (qmenuItem.Target == MenuTarget.VirtualFolder)
					{
						PopupMenuCommand[] array = new PopupMenuCommand[]
						{
							PopupMenuCommand.SetIcon,
							PopupMenuCommand.UserCancelOrError,
							PopupMenuCommand.Separator,
							PopupMenuCommand.ForceRename,
							PopupMenuCommand.RemoveThis
						};
						array[1] = ((qmenuItem.ImageKey != "folder") ? 13 : 117);
						commands = array;
					}
					else if (DesktopTool.MenuGenreIsDesktopContentsExTitles(qmenuItem.Genre))
					{
						commands = new PopupMenuCommand[0];
					}
					else
					{
						commands = new PopupMenuCommand[]
						{
							PopupMenuCommand.RemoveThis
						};
					}
					if (shellItem.ModalDialogShownWhileResolve)
					{
						dropDownMenuEx.SetActiveFromRoot();
					}
					PopupMenuCommand popupMenuCommand2 = ShellMethods.PopUpContextMenu(shellItem, pnt, ref e.MessageHandlerObject.ContextMenu2, e.MessageHandlerObject.Hwnd, commands, null);
					if (popupMenuCommand2 <= PopupMenuCommand.UserCancel)
					{
						switch (popupMenuCommand2)
						{
						case PopupMenuCommand.OpenParent:
							using (ShellItem parent = shellItem.Parent)
							{
								if (parent.Available)
								{
									DesktopTool.OpenFolders(parent.ItemIDList.AsArray<ItemIDList>(), TargetView.None, BarCommandOptions.Async);
								}
							}
							e.PostProcess = RightClickedPostProcess.CloseAll;
							break;
						case PopupMenuCommand.ReplaceWithGroup:
						case PopupMenuCommand.ToggleTextLabel:
							break;
						case PopupMenuCommand.RemoveThis:
							if (qmenuItem.Genre == MenuGenre.RecentlyClosedTab)
							{
								RecentTabManager.Remove(new LogData[]
								{
									new LogData(qmenuItem.IDL, qmenuItem.Path)
								});
								this.lstUndoClosedItems.Remove(qmenuItem);
								qmenuItem.Dispose();
							}
							else if (qmenuItem.Genre == MenuGenre.RecentFile)
							{
								RecentFileManager.Remove(new string[][]
								{
									qmenuItem.MenuItemArguments.arrRecentFileData
								});
								this.lstRecentFileItems.Remove(qmenuItem);
								qmenuItem.Dispose();
							}
							else if (qmenuItem.Genre == MenuGenre.Application)
							{
								this.fNowModalDialog = true;
								dropDownMenuEx.TryRemoveItem(qmenuItem, string.Format(StringResources.Dialogs.AppLauncher[0], qmenuItem.Name), StringResources.Dialogs.AppLauncher[1], Scts.NODialogForRemoveAppItem, new Action<QMenuItem>(MenuUtility.RemoveAppLauncherItem), false);
								this.fNowModalDialog = false;
								QTTabBarLib.Interop.PInvoke.SetWindowPos(this.contextMenu.Handle, W32.HWND_BOTTOM, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
							}
							else if (qmenuItem.Genre == MenuGenre.GroupSubItem)
							{
								this.fNowModalDialog = true;
								dropDownMenuEx.TryRemoveItem(qmenuItem, string.Format(StringResources.Dialogs.Group[5], qmenuItem.Name), StringResources.Dialogs.Group[6], Scts.NoDialogForRemoveGroupSubItem, new Action<QMenuItem>(MenuUtility.RemoveGroupSubItem), false);
								this.fNowModalDialog = false;
							}
							if (dropDownMenuEx.Items.Count == 0)
							{
								e.PostProcess = RightClickedPostProcess.Close;
							}
							break;
						case PopupMenuCommand.RenameItem:
							dropDownMenuEx.RenameItem(qmenuItem);
							break;
						case PopupMenuCommand.SetIcon:
							if (qmenuItem.MenuItemArguments != null)
							{
								IconPickDialog iconPickDialog2 = new IconPickDialog();
								if (string.IsNullOrEmpty(qmenuItem.MenuItemArguments.IconResource))
								{
									if (qmenuItem.Target != MenuTarget.VirtualFolder)
									{
										iconPickDialog2.Path = qmenuItem.MenuItemArguments.Path;
									}
								}
								else
								{
									iconPickDialog2.IconResource = qmenuItem.MenuItemArguments.IconResource;
								}
								if (DialogResult.OK == iconPickDialog2.ShowDialog(new Win32Window(dropDownMenuEx.Handle)))
								{
									MenuUtility.SetIconForAppLauncherItem(qmenuItem, iconPickDialog2.IconResource);
								}
							}
							break;
						case PopupMenuCommand.RemoveIcon:
							MenuUtility.SetIconForAppLauncherItem(qmenuItem, null);
							break;
						default:
							if (popupMenuCommand2 != PopupMenuCommand.UserCancel)
							{
							}
							break;
						}
					}
					else if (popupMenuCommand2 != PopupMenuCommand.ShellContextMenuInvoked)
					{
						if (popupMenuCommand2 != PopupMenuCommand.Error)
						{
						}
					}
					else
					{
						e.PostProcess = RightClickedPostProcess.CloseAll;
					}
				}
			}
		}

		void dropDowns_ReorderFinished(object sender, ToolStripItemClickedEventArgs e)
		{
			if (sender == this.ddmrGroups)
			{
				GroupManager.OnReorderFinished(this.ddmrGroups.Items);
				this.lstGroupItems.Clear();
				using (IEnumerator enumerator = this.ddmrGroups.Items.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						ToolStripItem item = (ToolStripItem)obj;
						this.lstGroupItems.Add(item);
					}
					return;
				}
			}
			if (sender == this.ddmrUserapps)
			{
				LauncherManager.OnReorderFinished(this.ddmrUserapps.Items);
				this.lstUserAppItems.Clear();
				foreach (object obj2 in this.ddmrUserapps.Items)
				{
					ToolStripItem item2 = (ToolStripItem)obj2;
					this.lstUserAppItems.Add(item2);
				}
			}
		}

		void directoryMenuItems_DoubleClick(object sender, EventArgs e)
		{
			DesktopTool.OpenFolders(((ItemIDList)((DirectoryMenuItem)sender).IDL).AsArray<ItemIDList>(), TargetView.None, (BarCommandOptions)0);
		}

		void shellFolderView_SelectionChanged()
		{
			this.OnSelectionChanged();
		}

		void dropDownSub_Opening(object sender, CancelEventArgs e)
		{
			DropDownMenuEx dropDownMenuEx = (DropDownMenuEx)sender;
			dropDownMenuEx.Items.Clear();
			dropDownMenuEx.Opening -= this.dropDownSub_Opening;
			GroupItemInfo gi;
			if (GroupManager.TryGet(dropDownMenuEx.Name, out gi))
			{
				dropDownMenuEx.AddItemsRange(MenuUtility.MakeGroupSubItems(gi, true, dropDownMenuEx.EventPack).ToArray(), dropDownMenuEx.Name);
			}
		}

		void groupSubItems_Click(object sender, ToolStripItemClickedEventArgs e)
		{
			DesktopTool.OpenFolders(((ItemIDList)((QMenuItem)e.ClickedItem).IDL).AsArray<ItemIDList>(), TargetView.None, BarCommandOptions.Async);
		}

		void groupSubItems_ReorderFinished(object sender, ToolStripItemClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				GroupItemInfo groupItemInfo = qmenuItem.GroupItemInfo;
				groupItemInfo.Clear();
				groupItemInfo.AddRange(((ToolStripDropDown)sender).Items.OfType<QMenuItem>());
				groupItemInfo.Save();
				GroupManager.SetDirty();
				InstanceManager.SyncProcesses(32772, IntPtr.Zero, IntPtr.Zero, true);
			}
		}

		void contextMenu_MouseLeave(object sender, EventArgs e)
		{
			this.contextMenu.DragStarted = false;
			if (!this.contextMenu.Bounds.Contains(Control.MousePosition))
			{
				this.HideThumbnailForMenu(false);
			}
		}

		void contextMenu_MenuScroll(object sender, EventArgs e)
		{
			this.HideThumbnailForMenu(true);
		}

		void contextMenu_MenuMouseMove(object sender, QMenuMouseEventArgs e)
		{
			SubDirTip.ToolStripMenuItemEx toolStripMenuItemEx = e.Item as SubDirTip.ToolStripMenuItemEx;
			if (toolStripMenuItemEx == null)
			{
				if (this.subDirTipTaskBar != null)
				{
					this.HideThumbnailForMenu(false);
				}
				return;
			}
			if (DesktopTool.MenuGenreIsDesktopContentsExTitles(toolStripMenuItemEx.Genre) && toolStripMenuItemEx.Target == MenuTarget.File)
			{
				this.ShowThumbnialForMenu(toolStripMenuItemEx, false, true);
				return;
			}
			this.HideThumbnailForMenu(false);
		}

		void contextMenu_MenuMouseDown(object sender, QMenuMouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
			{
				QMenuItem item = e.Item;
				if (item != null && DesktopTool.MenuGenreIsDesktopContentsExTitles(item.Genre))
				{
					this.contextMenu.SuppressStartIndex = this.contextMenu.Items.IndexOf(item);
					this.contextMenu.DragStarted = true;
					this.qmiDragged = item;
					this.pntDragStart = e.Location;
				}
			}
		}

		void contextMenu_MenuDragMove(object sender, MouseEventArgs e)
		{
			if ((e.Button != MouseButtons.Left && e.Button != MouseButtons.Right) || this.qmiDragged == null || !DragDropUtils.OutOfSystemDragSize(this.pntDragStart, e.Location, 0f))
			{
				return;
			}
			this.contextMenu.DragStarted = false;
			this.HideThumbnailForMenu(false);
			if (this.qmiDragged.Checked)
			{
				this.DoDragDropCheckedItems();
				return;
			}
			this.contextMenu.StartWatchingShellChange(new QMenuItem[]
			{
				this.qmiDragged
			});
			ShellMethods.DoDragDrop(this.qmiDragged.IDL, DragDropEffects.Copy | DragDropEffects.Move | DragDropEffects.Link, true);
			this.qmiDragged = null;
		}

		void contextMenu_MenuMouseUpBeforeDragStart(object sender, EventArgs e)
		{
			this.qmiDragged = null;
			this.HideThumbnailForMenu(false);
		}

		void contextMenu_MenuMouseUp(object sender, QMenuMouseEventArgs e)
		{
			this.qmiDragged = null;
		}

		void contextMenu_KeyUp(object sender, KeyEventArgs e)
		{
			if ((Keys.Left <= e.KeyCode && e.KeyCode <= Keys.Down) || e.KeyCode == Keys.End || e.KeyCode == Keys.Home || e.KeyCode == Keys.Prior || e.KeyCode == Keys.Next)
			{
				this.contextMenu.UpdateToolTipEx(null);
				foreach (ToolStripItem toolStripItem in this.lstDesktopItems)
				{
					if (toolStripItem.Selected)
					{
						if (e.KeyCode == (QEnvironment.RightToLeft ? Keys.Left : Keys.Right) && e.Modifiers == Keys.None)
						{
							QMenuItem qmenuItem = toolStripItem as QMenuItem;
							if (qmenuItem != null && qmenuItem.Target == MenuTarget.Folder && qmenuItem.IsDeadLink && !qmenuItem.HasDropDownItems)
							{
								this.CreateSubDirTip().CreateDropDownFor(qmenuItem);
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
							this.contextMenu.SuppressMouseMoveOnce = true;
							if (!this.ShowThumbnialForMenu(toolStripMenuItemEx, true, false))
							{
								if (toolStripMenuItemEx.ThumbnailIndex != this.iToolTipIndex)
								{
									if (this.timerToolTipByKey == null)
									{
										this.timerToolTipByKey = new System.Windows.Forms.Timer(this.components_Taskbar);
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
				this.HideThumbnailForMenu(true);
			}
		}

		void contextMenu_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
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
				this.HideThumbnailForMenu(true);
			}
		}

		void timerToolTipByKey_Tick(object sender, EventArgs e)
		{
			try
			{
				this.timerToolTipByKey.Enabled = false;
				SubDirTip.ToolStripMenuItemEx toolStripMenuItemEx = this.timerToolTipByKey.Tag as SubDirTip.ToolStripMenuItemEx;
				if (toolStripMenuItemEx != null && !toolStripMenuItemEx.IsDisposed)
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

		bool ShowThumbnialForMenu(SubDirTip.ToolStripMenuItemEx tsmix, bool fKey, bool fUseDelay)
		{
			this.CreateSubDirTip();
			if (this.fPrepairThumbnail)
			{
				this.fPrepairThumbnail = false;
				this.subDirTipTaskBar.NotifyDekstopContentsVisibleChange(true);
			}
			return this.subDirTipTaskBar.ShowThumbnailTooltip(tsmix, fKey, fUseDelay);
		}

		void HideThumbnailForMenu(bool fKey)
		{
			this.CreateSubDirTip().HideThumbnailTooltip(fKey);
		}

		void DoDragDropCheckedItems()
		{
			List<byte[]> list = new List<byte[]>();
			List<QMenuItem> list2 = new List<QMenuItem>();
			if (DesktopTool.GetCheckedItems(this.contextMenu, list, list2))
			{
				if (list.Count > 0 && SubDirTip.IDLsShareParent(list))
				{
					this.contextMenu.StartWatchingShellChange(list2);
					ShellMethods.DoDragDrop(list);
					this.qmiDragged = null;
					return;
				}
				SystemSounds.Beep.Play2();
				this.contextMenu.SetSuppressMouseUp();
			}
		}

		static bool GetCheckedItems(ToolStripDropDown tsdd, List<byte[]> lstCheckedIDLs, List<QMenuItem> lstCheckedItems)
		{
			bool result = false;
			foreach (object obj in tsdd.Items)
			{
				QMenuItem qmenuItem = ((ToolStripItem)obj) as QMenuItem;
				if (qmenuItem != null && DesktopTool.MenuGenreIsDesktopContentsExTitles(qmenuItem.Genre))
				{
					if (qmenuItem.Checked)
					{
						result = true;
						lstCheckedItems.Add(qmenuItem);
						if (!ShellMethods.IsIDLNullOrEmpty(qmenuItem.IDL))
						{
							lstCheckedIDLs.Add(qmenuItem.IDL);
						}
					}
					else if (qmenuItem.HasDropDownItems && DesktopTool.GetCheckedItems(qmenuItem.DropDown, lstCheckedIDLs, lstCheckedItems))
					{
						result = true;
					}
				}
			}
			return result;
		}

		void OnSkinChanged()
		{
			DesktopTool.TitleMenuItem.RefreshOptions();
		}

		void OnSettingChanged()
		{
			this.lstRefreshRequired = new List<bool>
			{
				true,
				true,
				true,
				true,
				true
			};
			DesktopTool.TitleMenuItem.RefreshOptions();
			QTTabBarLib.Interop.PInvoke.PostMessage(this.hwndListView, RegisteredMessage.InvokeInDesktopThread, 1, 0);
		}

		bool BuildGroupItems(bool fSingle)
		{
			if (GroupManager.IsDirtyFor(this.lstGroupItems) || this.lstRefreshRequired[0])
			{
				this.lstRefreshRequired[0] = false;
				foreach (ToolStripItem toolStripItem in this.lstGroupItems)
				{
					toolStripItem.Dispose();
				}
				this.lstGroupItems.Clear();
				if (Config.Bool(Scts.Desktop_IncludeGroup) || fSingle)
				{
					bool flag = Config.Bool(Scts.GroupExpandSubItems);
					bool flag2 = flag && Config.Bool(Scts.GroupFolderMenuForSubItems);
					if (this.epForGroupSubFolderMenu == null)
					{
						this.epForGroupSubFolderMenu = new EventPack(new Func<SubDirTip>(this.CreateSubDirTip), SubFolderTipSource.Desktop);
					}
					foreach (GroupItemInfo groupItemInfo in GroupManager.Items)
					{
						if (groupItemInfo.Items.Count == 0)
						{
							ToolStripSeparator toolStripSeparator = new ToolStripSeparatorEx(true);
							toolStripSeparator.Name = "groupSep";
							this.lstGroupItems.Add(toolStripSeparator);
						}
						else
						{
							QMenuItem qmenuItem = new QMenuItem(PathString.MakeMenuEllipsis(groupItemInfo.Name), MenuGenre.Group);
							qmenuItem.IDL = groupItemInfo.Items[0];
							if (string.IsNullOrEmpty(groupItemInfo.IconResource))
							{
								qmenuItem.SetImageReservationKey(groupItemInfo.EnsurePath(0), null);
							}
							else
							{
								qmenuItem.ImageKey = Graphic.EnsureImageKeyFromIconResource(groupItemInfo.IconResource, Graphic.ImageList);
							}
							qmenuItem.GroupItemInfo = groupItemInfo;
							qmenuItem.HasValidColor = (!Config.Bool(Scts.TabGroupColorNoApplyToMenu) && groupItemInfo.HasValidColor);
							if (groupItemInfo.IsStartUp)
							{
								MenuUtility.SetStartUpMenuFont(qmenuItem);
							}
							this.lstGroupItems.Add(qmenuItem);
							if (flag && (groupItemInfo.Items.Count > 1 || flag2))
							{
								DropDownMenuEx dropDownMenuEx = new DropDownMenuEx(null);
								dropDownMenuEx.Name = groupItemInfo.Name;
								dropDownMenuEx.ImageList = Graphic.ImageList;
								dropDownMenuEx.IncrementalSelector = this.IncrementalSelector;
								dropDownMenuEx.EventPack = this.epForGroupSubFolderMenu;
								dropDownMenuEx.ReorderEnabled = this.contextMenu.ReorderEnabled;
								dropDownMenuEx.Opening += this.dropDownSub_Opening;
								dropDownMenuEx.ItemClicked += this.groupSubItems_Click;
								dropDownMenuEx.ItemRightClicked += this.dropDowns_ItemRightClicked;
								dropDownMenuEx.ReorderFinished += this.groupSubItems_ReorderFinished;
								dropDownMenuEx.Items.Add(MenuUtility.CreateDummyItem(false));
								qmenuItem.DropDown = dropDownMenuEx;
							}
						}
					}
					return true;
				}
				this.contextMenu.Items.Remove(this.tmiLabel_Group);
				this.contextMenu.Items.Remove(this.tmiGroup);
			}
			return false;
		}

		bool BuildRecentTabItems(bool fSingle)
		{
			this.lstRefreshRequired[1] = false;
			foreach (ToolStripItem toolStripItem in this.lstUndoClosedItems)
			{
				toolStripItem.Dispose();
			}
			this.lstUndoClosedItems.Clear();
			if (Config.Bool(Scts.Desktop_IncludeRecentTab) || fSingle)
			{
				this.lstUndoClosedItems = MenuUtility.CreateRecentTabItems(null);
				return true;
			}
			this.contextMenu.Items.Remove(this.tmiLabel_History);
			this.contextMenu.Items.Remove(this.tmiHistory);
			return false;
		}

		bool BuildAppLauncherItems(bool fSingle)
		{
			if (LauncherManager.IsDirtyFor(this.lstUserAppItems) || this.lstRefreshRequired[2])
			{
				this.lstRefreshRequired[2] = false;
				foreach (ToolStripItem toolStripItem in this.lstUserAppItems)
				{
					toolStripItem.Dispose();
				}
				this.lstUserAppItems.Clear();
				if (Config.Bool(Scts.Desktop_IncludeApplication) || fSingle)
				{
					this.lstUserAppItems.AddRange(MenuUtility.CreateAppLauncherItems(new EventPack(base.Handle, IntPtr.Zero, new EventHandler<ItemRightClickedEventArgs>(this.dropDowns_ItemRightClicked), new EventHandler(this.directoryMenuItems_DoubleClick), null, new Func<SubDirTip>(this.CreateSubDirTip), SubFolderTipSource.Desktop, null), true));
					return true;
				}
				this.contextMenu.Items.Remove(this.tmiLabel_UserApp);
				this.contextMenu.Items.Remove(this.tmiUserApp);
			}
			return false;
		}

		bool BuildRecentFileItems(bool fSingle)
		{
			if (RecentFileManager.IsDirtyFor(this.lstRecentFileItems) || this.lstRefreshRequired[3])
			{
				this.lstRefreshRequired[3] = false;
				foreach (ToolStripItem toolStripItem in this.lstRecentFileItems)
				{
					toolStripItem.Dispose();
				}
				this.lstRecentFileItems.Clear();
				if (Config.Bool(Scts.Desktop_IncludeRecentFile) || fSingle)
				{
					this.lstRecentFileItems.AddRange(MenuUtility.CreateRecentFilesItems());
					return true;
				}
				this.contextMenu.Items.Remove(this.tmiLabel_RecentFile);
				this.contextMenu.Items.Remove(this.tmiRecentFile);
			}
			return false;
		}

		bool BuildDesktopItems(bool fSingle)
		{
			DateTime currentModTime = DesktopTool.GetCurrentModTime();
			if (currentModTime != DesktopTool.dtDesktopModified || this.lstDesktopItems.Count == 0 || this.lstRefreshRequired[4])
			{
				DesktopTool.dtDesktopModified = currentModTime;
				this.lstRefreshRequired[4] = false;
				foreach (ToolStripItem toolStripItem in this.lstDesktopItems)
				{
					toolStripItem.Dispose();
				}
				this.lstDesktopItems.Clear();
				if (Config.Bool(Scts.Desktop_IncludeDesktop) || fSingle)
				{
					if (this.ExpandState[4] || fSingle)
					{
						SubDirTip subDirTip = this.CreateSubDirTip();
						this.contextMenu.ThumbnailOwnerHandle = subDirTip.Handle;
						this.lstDesktopItems.AddRange(subDirTip.CreateDesktopItems());
					}
					return true;
				}
				this.contextMenu.Items.Remove(this.tmiLabel_Desktop);
				this.contextMenu.Items.Remove(this.tmiDesktop);
			}
			return false;
		}

		void ShowMenu(Point popUpPoint)
		{
			this.contextMenu.SuspendLayout();
			this.ddmrGroups.SuspendLayout();
			this.ddmrHistory.SuspendLayout();
			this.ddmrUserapps.SuspendLayout();
			this.ddmrRecentFile.SuspendLayout();
			this.ddmrDesktop.SuspendLayout();
			this.contextMenu.Alpha = Config.DesktopMenuOpacity;
			if (this.fPrevMenuWasSingle)
			{
				this.contextMenu.ItemsClear();
				this.fPrevMenuWasSingle = false;
			}
			bool[] array = new bool[]
			{
				this.BuildGroupItems(false),
				this.BuildRecentTabItems(false),
				this.BuildAppLauncherItems(false),
				this.BuildRecentFileItems(false),
				this.BuildDesktopItems(false)
			};
			foreach (int num in this.lstItemOrder)
			{
				if (array[num])
				{
					switch (num)
					{
					case 0:
						this.AddMenuItems_Group();
						break;
					case 1:
						this.AddMenuItems_RecentTab();
						break;
					case 2:
						this.AddMenuItems_AppLauncher();
						break;
					case 3:
						this.AddMenuItems_RecentFile();
						break;
					case 4:
						this.AddMenuITems_DesktopContents();
						break;
					}
				}
			}
			this.ddmrUserapps.ResumeLayout();
			this.ddmrHistory.ResumeLayout();
			this.ddmrGroups.ResumeLayout();
			this.ddmrRecentFile.ResumeLayout();
			this.ddmrDesktop.ResumeLayout();
			this.contextMenu.ResumeLayout();
			if (this.contextMenu.Items.Count > 0)
			{
				this.contextMenu.SendToBack();
				this.contextMenu.Show(popUpPoint);
				QTTabBarLib.Interop.PInvoke.SetForegroundWindow(this.contextMenu.Handle);
			}
		}

		void ShowMenu(Point popUpPoint, DesktopTool.PopUpMenuType popUpMenuType)
		{
			this.contextMenu.SuspendLayout();
			this.contextMenu.Items.Clear();
			if (popUpMenuType.HasFlag(DesktopTool.PopUpMenuType.Group))
			{
				this.BuildGroupItems(true);
				this.contextMenu.Items.AddRange(this.lstGroupItems.ToArray());
			}
			else if (popUpMenuType.HasFlag(DesktopTool.PopUpMenuType.RecentTabs))
			{
				this.BuildRecentTabItems(true);
				this.contextMenu.Items.AddRange(this.lstUndoClosedItems.ToArray());
			}
			else if (popUpMenuType.HasFlag(DesktopTool.PopUpMenuType.AppLauncher))
			{
				this.BuildAppLauncherItems(true);
				this.contextMenu.Items.AddRange(this.lstUserAppItems.ToArray());
			}
			else if (popUpMenuType.HasFlag(DesktopTool.PopUpMenuType.RecentFiles))
			{
				this.BuildRecentFileItems(true);
				this.contextMenu.Items.AddRange(this.lstRecentFileItems.ToArray());
			}
			else if (popUpMenuType.HasFlag(DesktopTool.PopUpMenuType.DesktopContents))
			{
				this.fNowOpeningSingle_DesktopContens = true;
				this.BuildDesktopItems(true);
				this.contextMenu.Items.AddRange(this.lstDesktopItems.ToArray());
			}
			this.lstRefreshRequired = new List<bool>
			{
				true,
				true,
				true,
				true,
				true
			};
			this.contextMenu.ResumeLayout();
			if (this.contextMenu.Items.Count > 0)
			{
				this.contextMenu.SendToBack();
				this.contextMenu.Show(popUpPoint);
				QTTabBarLib.Interop.PInvoke.SetForegroundWindow(this.contextMenu.Handle);
				this.fPrevMenuWasSingle = true;
			}
		}

		void AddMenuItems_Group()
		{
			if (this.ExpandState[0])
			{
				int num = this.GetInsertionIndex(0);
				this.contextMenu.InsertItem(num, this.tmiLabel_Group, "labelG");
				using (List<ToolStripItem>.Enumerator enumerator = this.lstGroupItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ToolStripItem item = enumerator.Current;
						this.contextMenu.InsertItem(++num, item, "groupItem");
					}
					return;
				}
			}
			this.ddmrGroups.AddItemsRange(this.lstGroupItems.ToArray(), "groupItem");
			this.contextMenu.InsertItem(this.GetInsertionIndex(0), this.tmiGroup, "submenu");
		}

		void AddMenuItems_RecentTab()
		{
			if (this.ExpandState[1])
			{
				int num = this.GetInsertionIndex(1);
				this.contextMenu.InsertItem(num, this.tmiLabel_History, "labelH");
				using (List<ToolStripItem>.Enumerator enumerator = this.lstUndoClosedItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ToolStripItem item = enumerator.Current;
						this.contextMenu.InsertItem(++num, item, "historyItem");
					}
					return;
				}
			}
			this.ddmrHistory.AddItemsRange(this.lstUndoClosedItems.ToArray(), "historyItem");
			this.contextMenu.InsertItem(this.GetInsertionIndex(1), this.tmiHistory, "submenu");
		}

		void AddMenuItems_AppLauncher()
		{
			if (this.ExpandState[2])
			{
				int num = this.GetInsertionIndex(2);
				this.contextMenu.InsertItem(num, this.tmiLabel_UserApp, "labelU");
				using (List<ToolStripItem>.Enumerator enumerator = this.lstUserAppItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ToolStripItem item = enumerator.Current;
						this.contextMenu.InsertItem(++num, item, "userappItem");
					}
					return;
				}
			}
			this.ddmrUserapps.AddItemsRange(this.lstUserAppItems.ToArray(), "userappItem");
			this.contextMenu.InsertItem(this.GetInsertionIndex(2), this.tmiUserApp, "submenu");
		}

		void AddMenuItems_RecentFile()
		{
			if (this.ExpandState[3])
			{
				int num = this.GetInsertionIndex(3);
				this.contextMenu.InsertItem(num, this.tmiLabel_RecentFile, "labelR");
				using (List<ToolStripItem>.Enumerator enumerator = this.lstRecentFileItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ToolStripItem item = enumerator.Current;
						this.contextMenu.InsertItem(++num, item, "recentItem");
					}
					return;
				}
			}
			this.ddmrRecentFile.AddItemsRange(this.lstRecentFileItems.ToArray(), "recentItem");
			this.contextMenu.InsertItem(this.GetInsertionIndex(3), this.tmiRecentFile, "submenu");
		}

		void AddMenuITems_DesktopContents()
		{
			if (this.ExpandState[4])
			{
				int num = this.GetInsertionIndex(4);
				this.contextMenu.InsertItem(num, this.tmiLabel_Desktop, "labelD");
				using (List<ToolStripItem>.Enumerator enumerator = this.lstDesktopItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ToolStripItem item = enumerator.Current;
						this.contextMenu.InsertItem(++num, item, "desktopItem");
					}
					return;
				}
			}
			this.contextMenu.InsertItem(this.GetInsertionIndex(4), this.tmiDesktop, "submenu");
		}

		int GetInsertionIndex(int ITEMINDEX)
		{
			int num = -1;
			int i = 0;
			while (i < this.lstItemOrder.Count)
			{
				if (this.lstItemOrder[i] == ITEMINDEX)
				{
					if (i != 0)
					{
						num = this.lstItemOrder[i - 1];
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			if (num == -1)
			{
				return 0;
			}
			for (int j = 0; j < this.contextMenu.Items.Count; j++)
			{
				DesktopTool.TitleMenuItem titleMenuItem = this.contextMenu.Items[j] as DesktopTool.TitleMenuItem;
				if (titleMenuItem != null && DesktopTool.GenreToInt32(titleMenuItem.Genre) == num)
				{
					for (int k = j + 1; k < this.contextMenu.Items.Count; k++)
					{
						if (this.contextMenu.Items[k] is DesktopTool.TitleMenuItem)
						{
							return k;
						}
					}
					return this.contextMenu.Items.Count;
				}
			}
			return this.GetInsertionIndex(num);
		}

		static int GenreToInt32(MenuGenre genre)
		{
			switch (genre)
			{
			case MenuGenre.RecentlyClosedTab:
				return 1;
			case MenuGenre.Group:
			case MenuGenre.GroupSubItem:
			case MenuGenre.GroupManagement:
				break;
			case MenuGenre.Application:
				return 2;
			default:
				if (genre == MenuGenre.RecentFile)
				{
					return 3;
				}
				if (genre == MenuGenre.DesktopContents)
				{
					return 4;
				}
				break;
			}
			return 0;
		}

		void OnLabelTitleClickedToClose(MenuGenre genre)
		{
			int num = DesktopTool.GenreToInt32(genre);
			this.ExpandState[num] = !this.ExpandState[num];
			this.fCancelClosing = true;
			ToolStripMenuItem value;
			List<ToolStripItem> list;
			ToolStripMenuItem toolStripMenuItem;
			string key;
			if (num == 0)
			{
				value = this.tmiLabel_Group;
				list = this.lstGroupItems;
				toolStripMenuItem = this.tmiGroup;
				key = "groupItem";
			}
			else if (num == 1)
			{
				value = this.tmiLabel_History;
				list = this.lstUndoClosedItems;
				toolStripMenuItem = this.tmiHistory;
				key = "historyItem";
			}
			else if (num == 2)
			{
				value = this.tmiLabel_UserApp;
				list = this.lstUserAppItems;
				toolStripMenuItem = this.tmiUserApp;
				key = "userappItem";
			}
			else if (num == 3)
			{
				value = this.tmiLabel_RecentFile;
				list = this.lstRecentFileItems;
				toolStripMenuItem = this.tmiRecentFile;
				key = "recentItem";
			}
			else
			{
				value = this.tmiLabel_Desktop;
				list = this.lstDesktopItems;
				toolStripMenuItem = this.tmiDesktop;
				key = "desktopItem";
			}
			int index = this.contextMenu.Items.IndexOf(value);
			this.contextMenu.SuspendLayout();
			int width = this.contextMenu.Width;
			this.contextMenu.Items.Remove(value);
			foreach (ToolStripItem value2 in list)
			{
				this.contextMenu.Items.Remove(value2);
			}
			this.contextMenu.InsertItem(index, toolStripMenuItem, "submenu");
			if (num != 4)
			{
				((DropDownMenuEx)toolStripMenuItem.DropDown).AddItemsRange(list.ToArray(), key);
			}
			this.contextMenu.ResumeLayout();
		}

		void OnSubMenuTitleClickedToOpen(MenuGenre genre)
		{
			int num = DesktopTool.GenreToInt32(genre);
			this.ExpandState[num] = !this.ExpandState[num];
			this.fCancelClosing = true;
			ToolStripMenuItem toolStripMenuItem;
			ToolStripMenuItem item;
			List<ToolStripItem> list;
			string key;
			if (num == 0)
			{
				toolStripMenuItem = this.tmiGroup;
				item = this.tmiLabel_Group;
				list = this.lstGroupItems;
				key = "groupItem";
			}
			else if (num == 1)
			{
				toolStripMenuItem = this.tmiHistory;
				item = this.tmiLabel_History;
				list = this.lstUndoClosedItems;
				key = "historyItem";
			}
			else if (num == 2)
			{
				toolStripMenuItem = this.tmiUserApp;
				item = this.tmiLabel_UserApp;
				list = this.lstUserAppItems;
				key = "userappItem";
			}
			else if (num == 3)
			{
				toolStripMenuItem = this.tmiRecentFile;
				item = this.tmiLabel_RecentFile;
				list = this.lstRecentFileItems;
				key = "recentItem";
			}
			else
			{
				toolStripMenuItem = this.tmiDesktop;
				item = this.tmiLabel_Desktop;
				if (this.lstDesktopItems.Count == 0)
				{
					this.lstDesktopItems.AddRange(this.CreateSubDirTip().CreateDesktopItems());
				}
				list = this.lstDesktopItems;
				key = "desktopItem";
			}
			toolStripMenuItem.DropDown.Hide();
			this.contextMenu.SuspendLayout();
			int width = this.contextMenu.Width;
			int num2 = this.contextMenu.Items.IndexOf(toolStripMenuItem);
			this.contextMenu.Items.Remove(toolStripMenuItem);
			this.contextMenu.InsertItem(num2, item, "label" + num.ToString());
			foreach (ToolStripItem item2 in list)
			{
				this.contextMenu.InsertItem(++num2, item2, key);
			}
			this.contextMenu.ResumeLayout();
			if (num == 4)
			{
				this.fCancelClosing = false;
				this.fPrepairThumbnail = true;
			}
		}

		void ExpandStateChanged()
		{
			Config.Set(Scts.Desktop_GroupExpanded, this.ExpandState[0]);
			Config.Set(Scts.Desktop_RecentTabExpanded, this.ExpandState[1]);
			Config.Set(Scts.Desktop_ApplicationExpanded, this.ExpandState[2]);
			Config.Set(Scts.Desktop_RecentFileExpanded, this.ExpandState[3]);
			Config.Set(Scts.Desktop_DesktopExpanded, this.ExpandState[4]);
			Config.Save();
		}

		SubDirTip CreateSubDirTip()
		{
			if (this.subDirTipTaskBar == null)
			{
				this.subDirTipTaskBar = new SubDirTip(this.hwndThis, new DesktopTool.RegexProvider());
				this.subDirTipTaskBar.MenuItemClicked += this.subDirTip_MenuItemClicked;
				this.subDirTipTaskBar.MenuItemRightClicked += this.subDirTip_MenuItemRightClicked;
			}
			return this.subDirTipTaskBar;
		}

		static bool MenuGenreIsDesktopContentsExTitles(MenuGenre genre)
		{
			return genre == MenuGenre.SubDirTip || genre == MenuGenre.SubDirTip_QTG;
		}

		static DateTime GetCurrentModTime()
		{
			return Directory.GetLastWriteTime(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
		}

		IncrementalSelector IncrementalSelector
		{
			get
			{
				if (this.incrementalSelector == null)
				{
					this.incrementalSelector = new IncrementalSelector(this.components_Taskbar, new DesktopTool.RegexProvider());
				}
				return this.incrementalSelector;
			}
		}

		static void OpenGroups(IList<string> groupNames, TargetView targetView = TargetView.None, BarCommandOptions opt = (BarCommandOptions)0)
		{
			if (opt.HasFlag(BarCommandOptions.Async))
			{
				Task.Factory.StartNew(delegate()
				{
					DesktopTool.OpenGroups(groupNames, targetView, opt & ~BarCommandOptions.Async);
				}, CancellationToken.None, TaskCreationOptions.None, StaTaskScheduler.One);
				return;
			}
			Point pntScreen = Config.Bool(Scts.Desktop_OpenFolderInCurrentMonitor) ? Control.MousePosition : Point.Empty;
			if ((!opt.HasFlag(BarCommandOptions.IgnoreModKeys) && Control.ModifierKeys == Keys.Control) || Config.Bool(Scts.Desktop_NoCaptureDesktop) || !ExplorerOpener.Delegate(groupNames, pntScreen, targetView, (BarCommandOptions)0))
			{
				ExplorerOpener.Perform(groupNames, targetView, 0, 0);
			}
		}

		static void OpenFolders(IList<ItemIDList> idls, TargetView targetView = TargetView.None, BarCommandOptions opt = (BarCommandOptions)0)
		{
			if (opt.HasFlag(BarCommandOptions.Async))
			{
				Task.Factory.StartNew(delegate()
				{
					DesktopTool.OpenFolders(idls, targetView, opt & ~BarCommandOptions.Async);
				}, CancellationToken.None, TaskCreationOptions.None, StaTaskScheduler.One);
				return;
			}
			if (idls.Count == 1)
			{
				using (ShellItem shellItem = new ShellItem(idls[0], true))
				{
					if (shellItem.IsLink)
					{
						using (ShellItem shellItem2 = shellItem.ResolveLink(IntPtr.Zero, ResolveOption.ModalUI, Config.ResolverLongTimeout))
						{
							if (!shellItem2.Available)
							{
								ErrorDialog.Show(ErrorKind.DeadLink, IntPtr.Zero, "'" + shellItem.DisplayName + "'", "QTTabBar", shellItem.TargetPath);
								return;
							}
						}
					}
				}
			}
			if ((!opt.HasFlag(BarCommandOptions.IgnoreModKeys) && Control.ModifierKeys == Keys.Control) || opt.HasFlag(BarCommandOptions.Window) || !ExplorerOpener.Delegate(idls, Config.Bool(Scts.Desktop_OpenFolderInCurrentMonitor) ? Control.MousePosition : Point.Empty, targetView, opt))
			{
				ExplorerOpener.Perform(idls, targetView, null, 0, false, false);
			}
		}

		void DoFileTools(int shortCut)
		{
			try
			{
				if (shortCut - 29 <= 1 || shortCut == 182)
				{
					string text = string.Empty;
					if (shortCut == 29 || shortCut == 182)
					{
						text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
					}
					else
					{
						using (ShellItem desktop = ShellItem.Desktop)
						{
							if (desktop.Available)
							{
								text = desktop.DisplayName;
							}
						}
					}
					if (text.Length > 0)
					{
						ShellMethods.SetStringClipboard(text, true);
					}
				}
				else
				{
					int iItem;
					List<IntPtr> selectedItemPIDL = this.GetSelectedItemPIDL(out iItem);
					if (shortCut <= 32)
					{
						if (shortCut - 27 > 1)
						{
							if (shortCut - 31 > 1)
							{
								goto IL_27E;
							}
							List<string> list = new List<string>();
							foreach (IntPtr pidl in selectedItemPIDL)
							{
								using (ShellItem shellItem = new ShellItem(pidl, true))
								{
									if (shellItem.IsLink)
									{
										using (ShellItem shellItem2 = shellItem.ResolveLink(IntPtr.Zero, ResolveOption.ModalUI, Config.ResolverLongTimeout))
										{
											if (shellItem2.Available && shellItem2.HasPath && File.Exists(shellItem2.Path))
											{
												list.Add(shellItem2.Path);
											}
											continue;
										}
									}
									if (shellItem.IsFileSystemFile)
									{
										list.Add(shellItem.Path);
									}
								}
							}
							if (shortCut == 31)
							{
								FileHashComputer.ShowForm(list);
							}
							else
							{
								QHash.GetForPath(list, this.hwndListView);
							}
							return;
						}
					}
					else
					{
						if (shortCut == 41)
						{
							if (selectedItemPIDL.Count == 1)
							{
								if (this.ShowSubDirTip(selectedItemPIDL[0], iItem, false, true))
								{
									this.subDirTip.PerformClickByKey();
								}
								else
								{
									this.HideSubDirTip();
								}
							}
							foreach (IntPtr pv in selectedItemPIDL)
							{
								QTTabBarLib.Interop.PInvoke.CoTaskMemFree(pv);
							}
							return;
						}
						if (shortCut != 181)
						{
							goto IL_27E;
						}
					}
					bool flag = shortCut == 27 || shortCut == 181;
					string text2 = string.Empty;
					foreach (IntPtr intPtr in selectedItemPIDL)
					{
						string text3 = ShellMethods.GetDisplayName(intPtr, !flag);
						if (text3.Length > 0)
						{
							if (shortCut == 181)
							{
								text3 = PathString.GetUniversalName(text3);
							}
							text2 = text2 + ((text2.Length == 0) ? string.Empty : "\r\n") + text3;
						}
						QTTabBarLib.Interop.PInvoke.CoTaskMemFree(intPtr);
					}
					if (text2.Length > 0)
					{
						ShellMethods.SetStringClipboard(text2, true);
					}
					IL_27E:;
				}
			}
			catch (Exception)
			{
			}
		}

		IList<ShellItem> GetSelection()
		{
			QTTabBarLib.Interop.IShellView shellView = null;
			try
			{
				if (this.shellBrowser != null && MCR.SUCCEEDED(this.shellBrowser.QueryActiveShellView(out shellView)))
				{
					return shellView.GetSelection();
				}
			}
			finally
			{
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return new List<ShellItem>();
		}

		IList<ItemIDList> GetSelectionItemIDList(bool fAbsolute = true)
		{
			QTTabBarLib.Interop.IShellView shellView = null;
			try
			{
				if (this.shellBrowser != null && MCR.SUCCEEDED(this.shellBrowser.QueryActiveShellView(out shellView)))
				{
					ItemIDList itemIDList;
					return shellView.GetSelectionIDL(out itemIDList, fAbsolute, null);
				}
			}
			finally
			{
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return new List<ItemIDList>();
		}

		IShellItemArray GetSelectionArray()
		{
			QTTabBarLib.Interop.IShellView shellView = null;
			try
			{
				if (this.shellBrowser != null && MCR.SUCCEEDED(this.shellBrowser.QueryActiveShellView(out shellView)))
				{
					return shellView.GetSelectionArray();
				}
			}
			finally
			{
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return null;
		}

		void OnSelectionChanged()
		{
			if (this.pluginServer != null)
			{
				try
				{
					this.pluginServer.OnSelectionChanged();
				}
				catch
				{
				}
			}
			if (this.fileRenameDialog != null)
			{
				try
				{
					if (this.fileRenameDialog.Visible)
					{
						this.fileRenameDialog.NotifySelectionChange(TargetView.Invalid);
					}
				}
				catch
				{
				}
			}
		}

		void DeleteSelection(bool fNuke)
		{
			IShellItemArray selectionArray = this.GetSelectionArray();
			try
			{
				if (selectionArray != null && ShellFileOperation.Delete(selectionArray, this.hwndListView, fNuke ? FileOperationOptions.Nuke : FileOperationOptions.Normal, OperationLogger.LogSite.Unknown))
				{
					FileOperationSound.Play(OperationSound.Delete, false, false);
					return;
				}
			}
			finally
			{
				if (selectionArray != null)
				{
					Marshal.ReleaseComObject(selectionArray);
				}
			}
			SystemSounds.Beep.Play2();
		}

		void CopyMoveToTab(DragDropEffects effect)
		{
			int num;
			List<IntPtr> selectedItemPIDL = this.GetSelectedItemPIDL(out num);
			IntPtr intPtr = ShellMethods.CreateIDL(new byte[2]);
			List<IntPtr> list = new List<IntPtr>();
			QTTabBarLib.Interop.IShellFolder shellFolder = null;
			try
			{
				if (QTTabBarLib.Interop.PInvoke.SHGetDesktopFolder(out shellFolder) == 0)
				{
					foreach (IntPtr intPtr2 in selectedItemPIDL)
					{
						SFGAO sfgao = (SFGAO)effect;
						if (shellFolder.GetAttributesOf(1, new IntPtr[]
						{
							intPtr2
						}, ref sfgao) == 0 && (sfgao & (SFGAO)effect) != (SFGAO)0U)
						{
							list.Add(intPtr2);
						}
					}
				}
				if (list.Count > 0)
				{
					List<byte[]> list2 = new List<byte[]>();
					System.Runtime.InteropServices.ComTypes.IDataObject dataObject = null;
					try
					{
						dataObject = ShellMethods.CreateDataObjectFrom(intPtr, list.ToArray());
						if (dataObject != null)
						{
							foreach (QTabItem qtabItem in InstanceManager.AllTabs)
							{
								using (ShellItem shellItem = new ShellItem(qtabItem.CurrentIDL, false))
								{
									string path = shellItem.Path;
									if (path != "::{645FF040-5081-101B-9F08-00AA002F954E}" && path != "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}" && path != "::{031E4825-7B94-4DC3-B131-E946B44C8DD5}" && shellItem.Available && ShellMethods.CanDropTo(dataObject, shellItem, effect))
									{
										list2.Add(qtabItem.CurrentIDL);
									}
								}
							}
							using (ChooseTabDialog chooseTabDialog = new ChooseTabDialog())
							{
								chooseTabDialog.SourceDataObject = dataObject;
								this.fNowModalDialog = true;
								try
								{
									if (DialogResult.OK == chooseTabDialog.ShowDialog(null, intPtr, list, null, list2, effect))
									{
										List<IntPtr> list3 = ShellMethods.EliminateDuplicateIDLs(chooseTabDialog.SelectedIDLs);
										if (list3 != null && list3.Count > 0)
										{
											IShellItemArray shellItemArray = dataObject.ToShellItemArray();
											try
											{
												if (effect == DragDropEffects.Move)
												{
													for (int i = 0; i < list3.Count - 1; i++)
													{
														using (ShellItem shellItem2 = new ShellItem(list3[i], true))
														{
															ShellFileOperation.Copy(shellItemArray, shellItem2, new ShellFileOperationArgs(true, (FileOperationEventHandler)Delegate.Combine(ShellFileOperation.ExplicitCopyCreationTimeCallback, ShellFileOperation.CheckHashOnPostOperationCallback), null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default));
														}
													}
													using (ShellItem shellItem3 = new ShellItem(list3[list3.Count - 1], true))
													{
														ShellFileOperation.Copy(shellItemArray, shellItem3, new ShellFileOperationArgs(false, ShellFileOperation.CheckHashOnPostOperationCallback, null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default));
														return;
													}
												}
												if (effect == DragDropEffects.Copy)
												{
													using (List<IntPtr>.Enumerator enumerator = list3.GetEnumerator())
													{
														while (enumerator.MoveNext())
														{
															IntPtr pidl = enumerator.Current;
															using (ShellItem shellItem4 = new ShellItem(pidl, true))
															{
																ShellFileOperation.Copy(shellItemArray, shellItem4, new ShellFileOperationArgs(true, ShellFileOperation.DefaultPostOperationsCallback, null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default));
															}
														}
														return;
													}
												}
												if (effect == DragDropEffects.Link)
												{
													foreach (IntPtr pidl2 in list3)
													{
														using (ShellItem shellItem5 = new ShellItem(pidl2, true))
														{
															ShellFileOperation.Link(dataObject, shellItem5);
														}
													}
												}
											}
											finally
											{
												if (shellItemArray != null)
												{
													Marshal.ReleaseComObject(shellItemArray);
												}
											}
										}
									}
								}
								finally
								{
									this.fNowModalDialog = false;
								}
							}
						}
						return;
					}
					finally
					{
						if (dataObject != null)
						{
							Marshal.ReleaseComObject(dataObject);
						}
					}
				}
				SystemSounds.Beep.Play2();
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(intPtr);
				}
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
				foreach (IntPtr intPtr3 in selectedItemPIDL)
				{
					if (intPtr3 != IntPtr.Zero)
					{
						QTTabBarLib.Interop.PInvoke.CoTaskMemFree(intPtr3);
					}
				}
			}
		}

		void CopyFromFolder(DragDropEffects effect)
		{
			using (FileOpenDialogEx fileOpenDialogEx = new FileOpenDialogEx(true))
			{
				using (ShellItem desktop = ShellItem.Desktop)
				{
					string[] copyMove = StringResources.Dialogs.CopyMove;
					switch (effect)
					{
					case DragDropEffects.Copy:
						fileOpenDialogEx.Title = copyMove[0] + string.Format(copyMove[4], desktop.DisplayName);
						break;
					case DragDropEffects.Move:
						fileOpenDialogEx.Title = copyMove[1] + string.Format(copyMove[5], desktop.DisplayName);
						break;
					case DragDropEffects.Link:
						fileOpenDialogEx.Title = copyMove[2] + string.Format(copyMove[6], desktop.DisplayName);
						break;
					}
					this.fNowModalDialog = true;
					try
					{
						if (fileOpenDialogEx.ShowDialog(this.hwndListView) == DialogResult.OK)
						{
							IShellItemArray shellItemArray = fileOpenDialogEx.ShellItemArray;
							if (shellItemArray != null)
							{
								try
								{
									if (effect == DragDropEffects.Link)
									{
										System.Runtime.InteropServices.ComTypes.IDataObject dataObject = shellItemArray.ToDataObject();
										if (dataObject == null)
										{
											goto IL_E5;
										}
										try
										{
											ShellFileOperation.Link(dataObject, desktop);
											goto IL_E5;
										}
										finally
										{
											if (dataObject != null)
											{
												Marshal.ReleaseComObject(dataObject);
											}
										}
									}
									ShellFileOperation.Copy(shellItemArray, desktop, new ShellFileOperationArgs(effect == DragDropEffects.Copy, ShellFileOperation.DefaultPostOperationsCallback, null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default));
									IL_E5:;
								}
								finally
								{
									if (shellItemArray != null)
									{
										Marshal.ReleaseComObject(shellItemArray);
									}
								}
							}
						}
					}
					catch (Exception)
					{
					}
					finally
					{
						this.fNowModalDialog = false;
					}
				}
			}
		}

		void BrowseFolder()
		{
			this.fNowModalDialog = true;
			try
			{
				using (FolderBrowserDialogEx folderBrowserDialogEx = new FolderBrowserDialogEx())
				{
					if (DialogResult.OK == folderBrowserDialogEx.ShowDialog(this.hwndListView))
					{
						using (ShellItem shellItem = new ShellItem(folderBrowserDialogEx.PIDL, true))
						{
							if (shellItem.Available)
							{
								DesktopTool.OpenFolders(shellItem.ItemIDList.AsArray<ItemIDList>(), TargetView.None, (BarCommandOptions)0);
							}
						}
					}
				}
			}
			finally
			{
				this.fNowModalDialog = false;
			}
		}

		void InvokeDesktopCommand(ExplorerMenuCommand command)
		{
			QTTabBarLib.Interop.PInvoke.SendMessage(this.hwndShellView, 273, (IntPtr)((int)command), IntPtr.Zero);
		}

		void ShowFileRenamer(bool fSelection = false)
		{
			if (this.fileRenameDialog == null)
			{
				this.fileRenameDialog = new FileRenameDialog(new FileOperationProxy(new Func<TargetView, IEnumerable<string>>(this.fileOp_GetSelection), new Action(this.fileOp_Undo), TargetView.Default), IntPtr.Zero);
			}
			this.fileRenameDialog.Show(null, Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), fSelection, TargetView.Invalid);
		}

		IEnumerable<string> fileOp_GetSelection(TargetView targetView)
		{
			return (IEnumerable<string>)this.InvokeInDesktop(new Func<IEnumerable<string>>(delegate
			{
				List<string> list = new List<string>();
				int num;
				foreach (IntPtr pidl in this.GetSelectedItemPIDL(out num))
				{
					using (ShellItem shellItem = new ShellItem(pidl, true))
					{
						if (shellItem.IsFileSystem && shellItem.HasPath)
						{
							list.Add(shellItem.Path);
						}
					}
				}
				return list;
			}), null);
		}

		void fileOp_Undo()
		{
			this.InvokeDesktopCommand(ExplorerMenuCommand.Undo);
		}

		void Sort(string strColumn, int direction = 0)
		{
			QTTabBarLib.Interop.IShellView shellView = null;
			try
			{
				if (MCR.SUCCEEDED(this.shellBrowser.QueryActiveShellView(out shellView)))
				{
					shellView.Sort(strColumn, direction);
				}
			}
			finally
			{
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
		}

		string GetSortString(int nameType)
		{
			if (nameType < 0 || 2 < nameType)
			{
				return null;
			}
			QTTabBarLib.Interop.IShellView shellView = null;
			try
			{
				if (MCR.SUCCEEDED(this.shellBrowser.QueryActiveShellView(out shellView)))
				{
					return shellView.GetSortString(nameType);
				}
			}
			finally
			{
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return null;
		}

		int GetSortDirection()
		{
			QTTabBarLib.Interop.IShellView shellView = null;
			try
			{
				if (MCR.SUCCEEDED(this.shellBrowser.QueryActiveShellView(out shellView)))
				{
					IFolderView2 folderView = shellView as IFolderView2;
					SORTCOLUMN[] array;
					if (folderView != null && MCR.SUCCEEDED(folderView.GetSortColumns(out array)) && array.Length != 0)
					{
						return (int)array[0].direction;
					}
				}
			}
			finally
			{
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return 0;
		}

		public void PasteIntoSelection(IntPtr hwnd)
		{
			if (ShellMethods.ClipboardContainsFileDropList(true, true))
			{
				QTTabBarLib.Interop.IShellView shellView = null;
				try
				{
					if (MCR.SUCCEEDED(this.shellBrowser.QueryActiveShellView(out shellView)))
					{
						List<ShellItem> selection = shellView.GetSelection();
						if (selection.Count > 0)
						{
							FileOperationSound.Play(OperationSound.Paste, false, false);
							ShellUtils.PasteInto(from si in selection
							where si.Available
							select si.PIDL, hwnd);
							selection.ForEach(delegate(ShellItem si)
							{
								si.Dispose();
							});
						}
					}
				}
				finally
				{
					if (shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
			}
		}

		[Conditional("DEBUG")]
		void OnDebug()
		{
		}

		IntPtr hHook_MsgDesktop;

		IntPtr hHook_KeyDesktop;

		HookProc hookProc_Msg_Desktop;

		HookProc hookProc_Keys_Desktop;

		bool fHooksInstalled;

		IntPtr hwndListView;

		IntPtr hwndShellView;

		IntPtr hwndThis;

		QTTabBarLib.Interop.IShellBrowser shellBrowser;

		ShellFolderView shellFolderView;

		DesktopView View;

		WindowSubclass listViewWindowSubclass;

		WindowSubclass shellViewWindowSubclass;

		IContainer components_Taskbar;

		FolderDropDownMenu contextMenu;

		FolderDropDownMenu ddmrDesktop;

		DropDownMenuEx ddmrGroups;

		DropDownMenuEx ddmrHistory;

		DropDownMenuEx ddmrUserapps;

		DropDownMenuEx ddmrRecentFile;

		DesktopTool.TitleMenuItem tmiLabel_Group;

		DesktopTool.TitleMenuItem tmiLabel_History;

		DesktopTool.TitleMenuItem tmiLabel_UserApp;

		DesktopTool.TitleMenuItem tmiLabel_RecentFile;

		DesktopTool.TitleMenuItem tmiLabel_Desktop;

		DesktopTool.TitleMenuItem tmiGroup;

		DesktopTool.TitleMenuItem tmiHistory;

		DesktopTool.TitleMenuItem tmiUserApp;

		DesktopTool.TitleMenuItem tmiRecentFile;

		DesktopTool.TitleMenuItem tmiDesktop;

		System.Windows.Forms.Timer timerHooks;

		System.Windows.Forms.Timer timerHooks2;

		int iHookTimeout;

		int retriesGetFolder;

		static IntPtr hwndMessageForm;

		List<ToolStripItem> lstGroupItems = new List<ToolStripItem>();

		List<ToolStripItem> lstUndoClosedItems = new List<ToolStripItem>();

		List<ToolStripItem> lstUserAppItems = new List<ToolStripItem>();

		List<ToolStripItem> lstRecentFileItems = new List<ToolStripItem>();

		List<ToolStripItem> lstDesktopItems = new List<ToolStripItem>();

		System.Windows.Forms.Timer timerSelectionChanged;

		SubDirTip subDirTip;

		SubDirTip subDirTipTaskBar;

		GhostTip ghostTip;

		int subDirIndex = -1;

		int itemIndexDROPHILITED = -1;

		System.Windows.Forms.Timer timerDropHighlight;

		FileRenameDialog fileRenameDialog;

		PreviewDelayer previewDelayer;

		bool[] ExpandState = new bool[5];

		UniqueList<int> lstItemOrder = new UniqueList<int>
		{
			0,
			1,
			2,
			3,
			4
		};

		List<bool> lstRefreshRequired = new List<bool>
		{
			false,
			false,
			false,
			false,
			true
		};

		bool fCancelClosing;

		bool fNowModalDialog;

		bool fPrevMenuWasSingle;

		bool fNowOpeningSingle_DesktopContens;

		bool fMenuWasVisibleBeforeMouseUp;

		bool fPrepairThumbnail;

		EventPack epForGroupSubFolderMenu;

		const int ITEMTYPE_COUNT = 5;

		const int ITEMINDEX_GROUP = 0;

		const int ITEMINDEX_RECENTTAB = 1;

		const int ITEMINDEX_APPLAUNCHER = 2;

		const int ITEMINDEX_RECENTFILE = 3;

		const int ITEMINDEX_DESKTOP = 4;

		const string TEXT_TOOLBAR = "QTTab Desktop Tool";

		const string MENUKEY_LABEL_GROUP = "labelG";

		const string MENUKEY_LABEL_HISTORY = "labelH";

		const string MENUKEY_LABEL_USERAPP = "labelU";

		const string MENUKEY_LABEL_RECENT = "labelR";

		const string MENUKEY_LABEL_DESKTOP = "labelD";

		const string MENUKEY_ITEM_GROUP = "groupItem";

		const string MENUKEY_ITEM_HISTORY = "historyItem";

		const string MENUKEY_ITEM_USERAPP = "userappItem";

		const string MENUKEY_ITEM_RECENT = "recentItem";

		const string MENUKEY_ITEM_DESKTOP = "desktopItem";

		const string MENUKEY_SUBMENUS = "submenu";

		const string MENUKEY_LABELS = "label";

		const string TSS_NAME_GRP = "groupSep";

		const string TSS_NAME_APP = "appSep";

		DesktopTool.PluginServer pluginServer;

		SyncControl syncControlDesktop;

		IntPtr wParamPreviousMouseMove;

		IntPtr lParamPreviousMouseMove;

		Rectangle rctUIItemHover;

		bool fStillWantPreview;

		bool fMouseHoverOnPreviewShowing;

		bool fRootReordered;

		QMenuItem qmiDragged;

		Point pntDragStart;

		System.Windows.Forms.Timer timerToolTipByKey;

		int iToolTipIndex = -1;

		static DateTime dtDesktopModified;

		IncrementalSelector incrementalSelector;

		internal sealed class TitleMenuItem : ToolStripMenuItem
		{
			static TitleMenuItem()
			{
				DesktopTool.TitleMenuItem.bmpArrow_Cls = Resources_Image.DesktopArrowUp;
				DesktopTool.TitleMenuItem.Initialize();
			}

			public TitleMenuItem(MenuGenre genre, bool fOpened)
			{
				this.genre = genre;
				this.fOpened = fOpened;
			}

			static void Initialize()
			{
				DesktopTool.TitleMenuItem.RefreshOptions();
			}

			protected override void OnPaint(PaintEventArgs e)
			{
				if (DesktopTool.TitleMenuItem.DrawBackground)
				{
					Rectangle rectangle = new Rectangle(1, 0, base.Width - 1, base.Height);
					bool flag = false;
					if (DesktopTool.TitleMenuItem.bmpsSkin != null && DesktopTool.TitleMenuItem.bmpsSkin.Length == 4)
					{
						try
						{
							Bitmap bitmap = this.Selected ? DesktopTool.TitleMenuItem.bmpsSkin[3] : DesktopTool.TitleMenuItem.bmpsSkin[2];
							if (bitmap != null)
							{
								Graphic.DrawImageWithSizingMargin(bitmap, e.Graphics, Config.DesktopToolSizingMargin, rectangle);
								flag = true;
							}
						}
						catch
						{
						}
					}
					if (!flag)
					{
						using (SolidBrush solidBrush = new SolidBrush(ShellColors.MenuSelection))
						{
							e.Graphics.FillRectangle(solidBrush, rectangle);
						}
						if (this.Selected)
						{
							using (SolidBrush solidBrush2 = new SolidBrush(Color.FromArgb(96, SystemColors.Highlight)))
							{
								e.Graphics.FillRectangle(solidBrush2, rectangle);
							}
						}
					}
					if (this.HasDropDownItems)
					{
						int num = (rectangle.Height - 16) / 2;
						if (num < 0)
						{
							num = 5;
						}
						else
						{
							num += 5;
						}
						using (SolidBrush solidBrush3 = new SolidBrush(Color.FromArgb(this.Selected ? 255 : 128, ShellColors.Text)))
						{
							if (QEnvironment.RightToLeft)
							{
								Point point = new Point(rectangle.X + 14, num);
								Point[] points = new Point[]
								{
									point,
									new Point(point.X, point.Y + 8),
									new Point(point.X - 4, point.Y + 4)
								};
								e.Graphics.FillPolygon(solidBrush3, points);
							}
							else
							{
								Point point2 = new Point(rectangle.Width - 15, num);
								Point[] points2 = new Point[]
								{
									point2,
									new Point(point2.X, point2.Y + 8),
									new Point(point2.X + 4, point2.Y + 4)
								};
								e.Graphics.FillPolygon(solidBrush3, points2);
							}
						}
					}
					Rectangle bounds = new Rectangle(34, 2, rectangle.Width - 34, rectangle.Height - 2);
					TextFormatFlags textFormatFlags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
					if (QEnvironment.RightToLeft)
					{
						bounds = new Rectangle(0, 2, rectangle.Width - 34, rectangle.Height - 2);
						textFormatFlags |= (TextFormatFlags.Right | TextFormatFlags.RightToLeft);
					}
					TextRenderer.DrawText(e.Graphics, this.Text, this.Font, bounds, ShellColors.Text, textFormatFlags);
				}
				else
				{
					base.OnPaint(e);
				}
				DropDownMenuBase dropDownMenuBase = base.Owner as DropDownMenuBase;
				Size smallIconSize = Graphic.GetSmallIconSize((dropDownMenuBase != null) ? dropDownMenuBase.Scaling : DpiManager.SystemScaling);
				Rectangle rect = QEnvironment.RightToLeft ? new Rectangle(base.Width - 5 - smallIconSize.Width, (base.Height - smallIconSize.Height) / 2, smallIconSize.Width, smallIconSize.Height) : new Rectangle(5, 4, smallIconSize.Width, smallIconSize.Height);
				if (DesktopTool.TitleMenuItem.bmpsSkin != null)
				{
					e.Graphics.DrawImage(this.fOpened ? DesktopTool.TitleMenuItem.bmpsSkin[1] : DesktopTool.TitleMenuItem.bmpsSkin[0], rect);
					return;
				}
				e.Graphics.DrawImage(this.fOpened ? DesktopTool.TitleMenuItem.bmpArrow_Cls : DesktopTool.TitleMenuItem.bmpArrow_Opn, rect);
			}

			protected override Point DropDownLocation
			{
				get
				{
					Point dropDownLocation = base.DropDownLocation;
					if (dropDownLocation != Point.Empty && this.HasDropDownItems)
					{
						ToolStrip owner = base.Owner;
						if (owner != null && !Screen.FromPoint(owner.Bounds.Location).Bounds.Contains(dropDownLocation))
						{
							dropDownLocation.X = owner.Bounds.X - base.DropDown.Width;
						}
					}
					return dropDownLocation;
				}
			}

			public MenuGenre Genre
			{
				get
				{
					return this.genre;
				}
			}

			public static bool DrawBackground { get; set; }

			public bool IsOpened
			{
				get
				{
					return this.fOpened;
				}
			}

			public static void RefreshOptions()
			{
				if (DesktopTool.TitleMenuItem.bmpsSkin != null)
				{
					for (int i = 0; i < DesktopTool.TitleMenuItem.bmpsSkin.Length; i++)
					{
						if (DesktopTool.TitleMenuItem.bmpsSkin[i] != null)
						{
							DesktopTool.TitleMenuItem.bmpsSkin[i].Dispose();
						}
					}
					DesktopTool.TitleMenuItem.bmpsSkin = null;
				}
				DesktopTool.TitleMenuItem.bmpsSkin = DesktopTool.CreateBitmaps();
			}

			public bool DropDownOnceOpened { get; set; }

			public DateTime ModifiiedDate { get; set; }

			MenuGenre genre;

			bool fOpened;

			static Bitmap bmpArrow_Cls;

			static Bitmap bmpArrow_Opn = Resources_Image.DekstopArrowDown;

			static Bitmap[] bmpsSkin;
		}

		sealed class PluginServer : IPluginServer, IEventSource
		{
			public PluginServer(DesktopTool deskTopTool)
			{
				this.deskTopTool = deskTopTool;
				this.dummyTab = new DesktopTool.PluginServer.DummyTab(this, deskTopTool);
				this.LoadPlugins();
			}

			public event EventHandler MenuRendererChanged;

			public event PluginEventHandler SelectionChanged;

			public event PluginKeyEventHandler ShortcutKeyPressed;

			public event PluginEventHandler SettingsChanged;

			public event PluginEventHandler ExplorerStateChanged;

			public event EventHandler MouseEnter;

			public event EventHandler MouseLeave;

			public event PluginEventHandler NavigationComplete;

			public event PluginEventHandler PointedTabChanged;

			public event PluginEventHandler TabAdded;

			public event PluginEventHandler TabChanged;

			public event PluginEventHandler TabRemoved;

			public event EventHandler ButtonItemAddedToBar;

			public object InvokeCommand(QCommand command, params object[] args)
			{
				try
				{
					if (!ScriptingHelper.IsValidCommad((ScriptingCommand)command))
					{
						return null;
					}
					return DefaultCommandTranslator.TranslateScriptingReturn(new DesktopCommandTranslator(new DesktopPluginScriptingObject(this.deskTopTool), CommandSite.Explorer).InvokeCommand((ScriptingCommand)command, IntPtr.Zero, DefaultCommandTranslator.TranslatePluginArgs(args)), null);
				}
				catch (Exception ex)
				{
					PluginManager.HandlePluginException(ex, this.ExplorerHandle, "?", "InvokeCommand with " + command.ToString());
				}
				return null;
			}

			public bool ExecuteCommand(Commands command, object arg)
			{
				if (command != Commands.RefreshBrowser)
				{
					switch (command)
					{
					case Commands.UndoClose:
					case Commands.ToggleTopMost:
						return false;
					case Commands.BrowseFolder:
						this.deskTopTool.fNowModalDialog = true;
						try
						{
							using (FolderBrowserDialogEx folderBrowserDialogEx = new FolderBrowserDialogEx())
							{
								using (ShellItem desktop = ShellItem.Desktop)
								{
									folderBrowserDialogEx.InitialFolder = desktop.PIDL;
									if (DialogResult.OK == folderBrowserDialogEx.ShowDialog(this.deskTopTool.hwndListView))
									{
										using (ShellItem shellItem = new ShellItem(folderBrowserDialogEx.PIDL, true))
										{
											if (shellItem.Available)
											{
												DesktopTool.OpenFolders(shellItem.ItemIDList.AsArray<ItemIDList>(), TargetView.None, (BarCommandOptions)0);
											}
										}
										return true;
									}
									return false;
								}
							}
						}
						finally
						{
							this.deskTopTool.fNowModalDialog = false;
						}
						break;
					case Commands.FocusFileList:
						break;
					default:
						switch (command)
						{
						case Commands.MD5:
						{
							string[] array = arg as string[];
							if (array != null && array.Length != 0)
							{
								FileHashComputer.ShowForm(array);
							}
							else
							{
								this.deskTopTool.DoFileTools(31);
							}
							return true;
						}
						case Commands.ShowProperties:
							if (arg is Address)
							{
								using (ShellItem shellItem2 = new ShellItem(PluginUtils.AddressToPIDL((Address)arg), true))
								{
									if (shellItem2.Available)
									{
										ShellMethods.ShowProperties(shellItem2.IDL, this.deskTopTool.hwndListView);
									}
								}
								return false;
							}
							return false;
						case Commands.SetModalState:
							if (arg is bool)
							{
								this.deskTopTool.fNowModalDialog = (bool)arg;
								return true;
							}
							return false;
						default:
							return false;
						}
						break;
					}
					QTTabBarLib.Interop.PInvoke.SetFocus(this.deskTopTool.hwndListView);
					QTTabBarLib.Interop.PInvoke.SetForegroundWindow(this.deskTopTool.hwndListView);
					return true;
				}
				QTTabBarLib.Interop.IShellView shellView = null;
				if (this.deskTopTool.shellBrowser.QueryActiveShellView(out shellView) == 0 && shellView != null)
				{
					shellView.Refresh();
					return true;
				}
				return false;
			}

			public bool TryGetSelection(out Address[] selectedItems)
			{
				selectedItems = null;
				int num;
				List<IntPtr> selectedItemPIDL = this.deskTopTool.GetSelectedItemPIDL(out num);
				bool result;
				try
				{
					List<Address> list = new List<Address>();
					foreach (IntPtr pidl in selectedItemPIDL)
					{
						list.Add(new Address(pidl));
					}
					selectedItems = list.ToArray();
					result = true;
				}
				finally
				{
					foreach (IntPtr intPtr in selectedItemPIDL)
					{
						if (intPtr != IntPtr.Zero)
						{
							QTTabBarLib.Interop.PInvoke.CoTaskMemFree(intPtr);
						}
					}
				}
				return result;
			}

			public bool TrySetSelection(Address[] itemsToSelect, bool fDeselectOthers)
			{
				QTTabBarLib.Interop.IShellView shellView = null;
				try
				{
					if (this.deskTopTool.shellBrowser.QueryActiveShellView(out shellView) == 0 && shellView != null)
					{
						bool flag = true;
						for (int i = 0; i < itemsToSelect.Length; i++)
						{
							IntPtr intPtr = PluginUtils.AddressToPIDL(itemsToSelect[i]);
							if (intPtr != IntPtr.Zero)
							{
								shellView.SelectItem(intPtr, (flag && fDeselectOthers) ? (SVSIF.SELECT | SVSIF.DESELECTOTHERS | SVSIF.FOCUSED) : (flag ? (SVSIF.SELECT | SVSIF.FOCUSED) : SVSIF.SELECT));
								flag = false;
								Marshal.FreeCoTaskMem(intPtr);
							}
						}
						return true;
					}
				}
				finally
				{
					if (shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
				return false;
			}

			public bool CreateTab(Address address, int index, bool fLocked, bool fSelect)
			{
				byte[] idl = PluginUtils.AddressToIDL(address);
				if (!ShellMethods.IsIDLNullOrEmpty(idl))
				{
					DesktopTool.OpenFolders(((ItemIDList)idl).AsArray<ItemIDList>(), TargetView.None, BarCommandOptions.IgnoreModKeys);
					return true;
				}
				return false;
			}

			public bool CreateWindow(Address address)
			{
				byte[] idl = PluginUtils.AddressToIDL(address);
				if (!ShellMethods.IsIDLNullOrEmpty(idl))
				{
					DesktopTool.OpenFolders(((ItemIDList)idl).AsArray<ItemIDList>(), TargetView.None, BarCommandOptions.Window | BarCommandOptions.IgnoreModKeys);
					return true;
				}
				return false;
			}

			public void OpenGroup(string[] groupNames)
			{
				DesktopTool.OpenGroups(groupNames, TargetView.None, (BarCommandOptions)0);
			}

			public string[] Groups
			{
				get
				{
					return (from gi in GroupManager.Items
					where gi.Items.Count > 0
					select gi.Name).ToArray<string>();
				}
			}

			public string[] GetGroupPaths(string groupName)
			{
				GroupItemInfo groupItemInfo;
				if (GroupManager.TryGet(groupName, out groupItemInfo))
				{
					List<string> list = new List<string>();
					for (int i = 0; i < groupItemInfo.Items.Count; i++)
					{
						string text = groupItemInfo.EnsurePath(i);
						if (text.Length > 0)
						{
							list.Add(text);
						}
					}
					return list.ToArray();
				}
				return null;
			}

			public bool AddGroup(string groupName, string[] paths)
			{
				return GroupManager.Add(groupName, paths);
			}

			public bool RemoveGroup(string groupName)
			{
				return GroupManager.Remove(groupName);
			}

			public bool AddApplication(string name, ProcessStartInfo startInfo)
			{
				return false;
			}

			public bool RemoveApplication(string name)
			{
				return false;
			}

			public ProcessStartInfo[] GetApplications(string name)
			{
				return null;
			}

			public IntPtr Handle
			{
				get
				{
					return this.deskTopTool.hwndListView;
				}
			}

			public bool OwnerIsDesktopTool
			{
				get
				{
					return true;
				}
			}

			public ToolStripRenderer GetMenuRenderer()
			{
				return RendererProvider.Renderer;
			}

			public byte[] IDL
			{
				get
				{
					return ShellItem.RootIDL;
				}
			}

			public string Path
			{
				get
				{
					return Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
				}
			}

			public QTPlugin.View FocusedView
			{
				get
				{
					return QTPlugin.View.None;
				}
				set
				{
				}
			}

			public byte[] GetIDL(QTPlugin.View view)
			{
				return this.IDL;
			}

			public string GetPath(QTPlugin.View view)
			{
				return this.Path;
			}

			public ITab GetSelectedTab(QTPlugin.View view = QTPlugin.View.Default)
			{
				return this.SelectedTab;
			}

			public ITab[] GetTabs(QTPlugin.View view)
			{
				return this.GetTabs();
			}

			public ITab SelectedTabInFocusedView
			{
				get
				{
					return this.SelectedTab;
				}
			}

			public IEventSource ViewEventSource
			{
				get
				{
					return this;
				}
			}

			public Version LibraryVersion
			{
				get
				{
					if (DesktopTool.PluginServer.libVer == null)
					{
						DesktopTool.PluginServer.libVer = new Version(((AssemblyFileVersionAttribute)Attribute.GetCustomAttribute(Assembly.GetAssembly(typeof(IPluginServer)), typeof(AssemblyFileVersionAttribute))).Version);
					}
					return DesktopTool.PluginServer.libVer;
				}
			}

			public Rectangle GetViewBounds(QTPlugin.View view)
			{
				return QTTabBarLib.Interop.PInvoke.GetWindowRect(this.deskTopTool.hwndListView);
			}

			public void RegisterMenu(IPluginClient pluginClient, MenuType menuType, string menuText, bool fRegister)
			{
			}

			public void UpdateItem(IBarButton barItem, bool fEnabled, bool fRefreshImage)
			{
			}

			public bool TryGetLocalizedStrings(IPluginClient pluginClient, int count, out string[] arrStrings)
			{
				arrStrings = null;
				return false;
			}

			public IntPtr ExplorerHandle
			{
				get
				{
					return IntPtr.Zero;
				}
			}

			public ITab[] GetTabs()
			{
				return new ITab[]
				{
					this.dummyTab
				};
			}

			public ITab HitTest(Point pnt)
			{
				return null;
			}

			public ITab SelectedTab
			{
				get
				{
					return this.dummyTab;
				}
				set
				{
				}
			}

			public TabBarOption TabBarOption
			{
				get
				{
					return null;
				}
				set
				{
				}
			}

			void LoadPlugins()
			{
				foreach (PluginInformation pluginInformation in PluginManager.PluginInformations)
				{
					if (pluginInformation.Enabled && (pluginInformation.PluginType == PluginType.Background || pluginInformation.PluginType == PluginType.BackgroundMultiple))
					{
						this.Load(pluginInformation, null);
					}
				}
			}

			Plugin Load(PluginInformation pi, PluginAssembly pa)
			{
				try
				{
					if (pa == null)
					{
						foreach (PluginAssembly pluginAssembly in PluginManager.PluginAssemblies)
						{
							if (string.Equals(pluginAssembly.Path, pi.Path, StringComparison.OrdinalIgnoreCase))
							{
								pa = pluginAssembly;
								break;
							}
						}
						if (pa == null)
						{
							return null;
						}
					}
					bool flag = false;
					Plugin plugin;
					if (this.dicPluginInstances.ContainsKey(pi.PluginID))
					{
						plugin = this.dicPluginInstances[pi.PluginID];
						flag = true;
					}
					else
					{
						plugin = pa.Load(pi.PluginID);
					}
					if (plugin != null)
					{
						this.dicPluginInstances[pi.PluginID] = plugin;
						if (!flag)
						{
							plugin.Instance.Open(this, (QTPlugin.Interop.IShellBrowser)this.deskTopTool.shellBrowser);
						}
						string[] array;
						if (plugin.Instance.QueryShortcutKeys(out array) && array != null && array.Length != 0)
						{
							plugin.PluginInformation.ShortcutKeyActions = array;
						}
					}
					return plugin;
				}
				catch (Exception ex)
				{
					PluginManager.HandlePluginException(ex, IntPtr.Zero, pi.Name, "Loading plugin by dekstop tool.");
				}
				return null;
			}

			public void Refresh()
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				List<string> list3 = new List<string>();
				List<string> list4 = new List<string>();
				foreach (PluginInformation pluginInformation in PluginManager.PluginInformations)
				{
					if (pluginInformation.Enabled)
					{
						list.Add(pluginInformation.PluginID);
					}
					else
					{
						list2.Add(pluginInformation.PluginID);
					}
				}
				foreach (string item in this.dicPluginInstances.Keys)
				{
					if (list2.Contains(item))
					{
						list4.Add(item);
					}
					else if (!list.Contains(item))
					{
						list3.Add(item);
					}
				}
				foreach (string key in list3)
				{
					Plugin plugin = this.dicPluginInstances[key];
					plugin.Close(EndCode.Removed);
					this.RemoveEvents(plugin.Instance);
					this.dicPluginInstances.Remove(key);
				}
				foreach (string key2 in list4)
				{
					Plugin plugin2 = this.dicPluginInstances[key2];
					plugin2.Close(EndCode.Unloaded);
					this.RemoveEvents(plugin2.Instance);
					this.dicPluginInstances.Remove(key2);
				}
				this.LoadPlugins();
			}

			void RemoveEvents(IPluginClient pluginClient)
			{
				if (this.SelectionChanged != null)
				{
					foreach (PluginEventHandler pluginEventHandler in this.SelectionChanged.GetInvocationList())
					{
						if (pluginEventHandler.Target == pluginClient)
						{
							this.SelectionChanged -= pluginEventHandler;
						}
					}
				}
				if (this.SettingsChanged != null)
				{
					foreach (PluginEventHandler pluginEventHandler2 in this.SettingsChanged.GetInvocationList())
					{
						if (pluginEventHandler2.Target == pluginClient)
						{
							this.SettingsChanged -= pluginEventHandler2;
						}
					}
				}
				if (this.MenuRendererChanged != null)
				{
					foreach (EventHandler eventHandler in this.MenuRendererChanged.GetInvocationList())
					{
						if (eventHandler.Target == pluginClient)
						{
							this.MenuRendererChanged -= eventHandler;
						}
					}
				}
				if (this.ShortcutKeyPressed != null)
				{
					foreach (PluginKeyEventHandler pluginKeyEventHandler in this.ShortcutKeyPressed.GetInvocationList())
					{
						if (pluginKeyEventHandler.Target == pluginClient)
						{
							this.ShortcutKeyPressed -= pluginKeyEventHandler;
						}
					}
				}
			}

			public void OnMenuRendererChanged()
			{
				if (this.MenuRendererChanged != null)
				{
					this.MenuRendererChanged(this, EventArgs.Empty);
				}
			}

			public void OnSelectionChanged()
			{
				if (this.SelectionChanged != null)
				{
					this.SelectionChanged(this, new PluginEventArgs(-1, new Address(new byte[2], Environment.GetFolderPath(Environment.SpecialFolder.Desktop))));
				}
			}

			public void OnShortcutKeyPressed(Keys keyData, int index, bool fRepeat, IPluginClient instance)
			{
				if (this.ShortcutKeyPressed != null)
				{
					foreach (PluginKeyEventHandler pluginKeyEventHandler in this.ShortcutKeyPressed.GetInvocationList())
					{
						if (pluginKeyEventHandler.Target == instance)
						{
							pluginKeyEventHandler(this, new PluginKeyEventArgs(keyData, index, fRepeat));
							return;
						}
					}
				}
			}

			public void OnSettingsChanged()
			{
				if (this.SettingsChanged != null)
				{
					this.SettingsChanged(this, new PluginEventArgs(0, default(Address)));
				}
			}

			public void PerformShortcutKey(string pluginID, int index, int key, bool fRepeat)
			{
				Plugin plugin;
				if (this.dicPluginInstances.TryGetValue(pluginID, out plugin))
				{
					try
					{
						if (plugin.PluginInformation.ShortcutKeyActions != null && plugin.PluginInformation.ShortcutKeyActions.Length > index)
						{
							plugin.Instance.OnShortcutKeyPressed(index);
							this.OnShortcutKeyPressed((Keys)key, index, fRepeat, plugin.Instance);
						}
					}
					catch (Exception ex)
					{
						PluginManager.HandlePluginException(ex, this.deskTopTool.hwndListView, plugin.PluginInformation.Name, "On shortcut key pressed. Index is " + index.ToString());
					}
				}
			}

			public bool IsCommandDefined(int command)
			{
				return ScriptingHelper.IsValidCommad((ScriptingCommand)command);
			}

			public string GetCodebase(IPluginClient plugin)
			{
				Plugin plugin2 = this.dicPluginInstances.Values.FirstOrDefault((Plugin p) => p.Instance == plugin);
				if (plugin2 == null)
				{
					return null;
				}
				return plugin2.PluginInformation.Path;
			}

			public event PluginEventHandler ActiveViewChanged;

			event PluginEventHandler IEventSource.MouseEnter
			{
				add
				{
				}
				remove
				{
				}
			}

			event PluginEventHandler IEventSource.MouseLeave
			{
				add
				{
				}
				remove
				{
				}
			}

			DesktopTool deskTopTool;

			Dictionary<string, Plugin> dicPluginInstances = new Dictionary<string, Plugin>();

			DesktopTool.PluginServer.DummyTab dummyTab;

			static Version libVer;

			sealed class DummyTab : ITab
			{
				public DummyTab(DesktopTool.PluginServer pluginServer, DesktopTool deskTopTool)
				{
					this.pluginServer = pluginServer;
					this.deskTopTool = deskTopTool;
				}

				public Address Address
				{
					get
					{
						return new Address(new byte[2], Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
					}
				}

				public byte[] IDL
				{
					get
					{
						return new byte[2];
					}
				}

				public string Path
				{
					get
					{
						return Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
					}
				}

				public bool Browse(Address address)
				{
					return false;
				}

				public bool Browse(bool fBack)
				{
					return false;
				}

				public void Clone(int index, bool fSelect)
				{
				}

				public bool Close()
				{
					return false;
				}

				public Address[] GetBraches()
				{
					return new Address[0];
				}

				public Address[] GetHistory(bool fBack)
				{
					return new Address[0];
				}

				public int Index
				{
					get
					{
						return -1;
					}
				}

				public int ID
				{
					get
					{
						return -1;
					}
				}

				public bool Insert(int index)
				{
					return false;
				}

				public bool Locked
				{
					get
					{
						return false;
					}
					set
					{
					}
				}

				public bool Selected
				{
					get
					{
						return false;
					}
					set
					{
					}
				}

				public string SubText
				{
					get
					{
						return string.Empty;
					}
					set
					{
					}
				}

				public string Text
				{
					get
					{
						return string.Empty;
					}
					set
					{
					}
				}

				public IList<byte[]> SelectedIDLs
				{
					get
					{
						Address[] array;
						if (this.pluginServer.TryGetSelection(out array))
						{
							List<byte[]> list = new List<byte[]>();
							Address[] array2 = array;
							for (int i = 0; i < array2.Length; i++)
							{
								byte[] array3 = PluginUtils.AddressToIDL(array2[i]);
								if (!ShellMethods.IsIDLNullOrEmpty(array3))
								{
									list.Add(array3);
								}
							}
							return list;
						}
						return null;
					}
					set
					{
						if (value != null)
						{
							List<Address> list = new List<Address>();
							foreach (byte[] idl in value)
							{
								if (!ShellMethods.IsIDLNullOrEmpty(idl))
								{
									using (ShellItem shellItem = new ShellItem(idl, false))
									{
										if (shellItem.HasPath)
										{
											list.Add(new Address(idl, shellItem.Path));
										}
									}
								}
							}
							this.pluginServer.TrySetSelection(list.ToArray(), true);
						}
					}
				}

				public IList<string> SelectedPaths
				{
					get
					{
						Address[] array;
						if (this.pluginServer.TryGetSelection(out array))
						{
							List<string> list = new List<string>();
							Address[] array2 = array;
							for (int i = 0; i < array2.Length; i++)
							{
								string text = PluginUtils.AddressToPath(array2[i]);
								if (text.Length > 0)
								{
									list.Add(text);
								}
							}
							return list;
						}
						return null;
					}
					set
					{
						if (value != null)
						{
							List<Address> list = new List<Address>();
							foreach (string text in value)
							{
								if (!string.IsNullOrEmpty(text))
								{
									using (ShellItem shellItem = new ShellItem(text))
									{
										if (shellItem.Available)
										{
											list.Add(new Address(shellItem.IDL, text));
										}
									}
								}
							}
							this.pluginServer.TrySetSelection(list.ToArray(), true);
						}
					}
				}

				public QTPlugin.View View
				{
					get
					{
						return QTPlugin.View.None;
					}
				}

				public int ItemCount
				{
					get
					{
						if (this.deskTopTool != null && this.deskTopTool.shellBrowser != null)
						{
							QTTabBarLib.Interop.IShellView shellView = null;
							try
							{
								this.deskTopTool.shellBrowser.QueryActiveShellView(out shellView);
								if (shellView != null)
								{
									QTTabBarLib.Interop.IFolderView folderView = shellView as QTTabBarLib.Interop.IFolderView;
									if (folderView != null)
									{
										int result;
										folderView.ItemCount(SVGIO.ALLVIEW, out result);
										return result;
									}
								}
							}
							finally
							{
								if (shellView != null)
								{
									Marshal.ReleaseComObject(shellView);
								}
							}
							return 0;
						}
						return 0;
					}
				}

				public IEnumerable<byte[]> ItemIDLs
				{
					get
					{
						IEnumerable<byte[]> result;
						using (ShellItem desktop = ShellItem.Desktop)
						{
							result = from idl in ShellUtils.EnumerateIDLs(desktop, SHCONTF.FOLDERS | SHCONTF.NONFOLDERS)
							select idl;
						}
						return result;
					}
				}

				public IEnumerable<string> ItemPaths
				{
					get
					{
						IEnumerable<string> result;
						using (ShellItem desktop = ShellItem.Desktop)
						{
							result = ShellUtils.EnumeratePaths(desktop, SHCONTF.FOLDERS | SHCONTF.NONFOLDERS);
						}
						return result;
					}
				}

				DesktopTool.PluginServer pluginServer;

				DesktopTool deskTopTool;
			}
		}

		[Flags]
		enum PopUpMenuType
		{
			Normal = 0,
			Group = 1,
			RecentTabs = 2,
			AppLauncher = 4,
			RecentFiles = 8,
			DesktopContents = 16
		}

		internal sealed class RegexProvider : IObjectWithRegex
		{
			public Regex Regex(string input)
			{
				Regex result = null;
				try
				{
					IFilter filterInstance = PluginManager.FilterInstance;
					if (filterInstance != null && filterInstance.QueryRegex(input, out result))
					{
						return result;
					}
				}
				catch
				{
				}
				return null;
			}
		}
	}
}
