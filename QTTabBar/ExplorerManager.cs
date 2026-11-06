using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using QTPlugin;
using QTTabBarLib.Interop;
using SHDocVw;
using Shell32;

namespace QTTabBarLib
{
	sealed class ExplorerManager : NativeWindow, IDisposable, ICommandInvokerWindow
	{
		public static int WindowDpi
		{
			get
			{
				if (ExplorerManager.windowDpi != 0)
				{
					return ExplorerManager.windowDpi;
				}
				return 96;
			}
		}

		public static float WindowScaling
		{
			get
			{
				if (ExplorerManager.windowDpi != 0)
				{
					return (float)ExplorerManager.windowDpi / 96f;
				}
				return 1f;
			}
		}

		public event WindowSubclass.SubclassingProcedure ExplorerMessageCaptured;

		public event WindowSubclass.SubclassingProcedure ShellTabMessageCaptured;

		public event EventHandler<ExplorerManagerEventArgs> SubFolderMenuEvents;

		public event EventHandler<ExplorerManagerEventArgs> NavigateComplete;

		public event EventHandler<ExplorerManagerEventArgs> NavigateError;

		public event EventHandler<KeyHookEventArgs> KeyDown;

		public event EventHandler<KeyHookEventArgs> KeyUp;

		public event HookProc MouseHookProc;

		public event EventHandler<ExplorerManagerEventArgs> ExplorerManagerEvent;

		public event ThreadMessageEventHandler CloseMessagePosted;

		public ExplorerManager(object site, int threadid)
		{
			try
			{
				ExplorerManager.ThreadInstance = this;
				ExplorerManager.ThreadExplorerHandle = IntPtr.Zero;
				ExplorerManager.StartUpProcessComplete = false;
				ExplorerManager.CurrentExplorerIsRooted = false;
				this.ThreadID = threadid;
				this.ProcessID = PInvoke.GetCurrentProcessId();
				_IServiceProvider iserviceProvider = (_IServiceProvider)site;
				object obj;
				int num = iserviceProvider.QueryService(COMGUIDS.SID_SWebBrowserApp, COMGUIDS.IID_IWebBrowserApp, out obj);
				if (!MCR.SUCCEEDED(num))
				{
					throw new Exception("QueryService failed - SID_SWebBrowserApp", Marshal.GetExceptionForHR(num));
				}
				this.explorer = (obj as SHDocVw.WebBrowser);
				ExplorerManager.ThreadExplorerHandle = (this.hwndExplorer = (IntPtr)this.explorer.HWND);
				this.Dpi = (ExplorerManager.windowDpi = DpiManager.GetDpiForWindow(ExplorerManager.ThreadExplorerHandle));
				object obj2;
				num = iserviceProvider.QueryService(COMGUIDS.SID_SShellBrowser, COMGUIDS.IID_IShellBrowser, out obj2);
				if (!MCR.SUCCEEDED(num))
				{
					throw new Exception("QueryService failed - SID_SShellBrowser", Marshal.GetExceptionForHR(num));
				}
				this.shellBrowser = (obj2 as IShellBrowser);
				this.pluginManager = new PluginManager(this);
				this.components = new Container();
				this.syncControl = new SyncControl();
				this.toolbarManager = new ExplorerManager.ToolbarManager(this);
				this.extraViewResizer = new ExtraViewResizer(this);
				this.CreateHandle(new CreateParams());
				this.RegisterPrimaryExplorerManager(true);
				this.InitializeCustomizer();
				this.InstallHooks();
				this.InitializeWindow();
				Application.EnableVisualStyles();
				Application.EnterThreadModal += this.Application_EnterThreadModal;
				Application.LeaveThreadModal += this.Application_LeaveThreadModal;
				this.pluginManager.LoadStartupPlugins();
				this.ViewSyncManager = new ViewSyncManager(this);
				this.ViewSyncManager.SyncCanceled += this.ViewSyncManager_SyncCanceled;
				ActionDelayer.Add(new Func<bool>(this.ProcessDelayedStartUps), 500, 150, 4);
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public void InitializeBandSite(object site)
		{
			if (this.bandSite == null)
			{
				this.bandSite = (site as IBandSite);
				if (this.rebar != null)
				{
					this.rebar = new Rebar(this.bandSite, this.hwndRebar);
				}
			}
		}

		void InitializeCustomizer()
		{
			this.View = new DefaultView(this);
			this.View.NavigationComplete += this.View_NavigationComplete;
			this.View.NavigationFailed += this.View_NavigationFailed;
			this.View.CustomViewEvent += this.View_CustomViewEvent;
			this.View.TipControlEvent += this.View_TipControlEvent;
			this.View.Scrolled += this.View_Scrolled;
		}

		public void Initialize(IntPtr hwndRebar)
		{
			this.hwndRebar = hwndRebar;
			if (this.hwndRebar != IntPtr.Zero)
			{
				if (this.rebarWindowSubclass == null)
				{
					this.rebarWindowSubclass = new WindowSubclass(this.hwndRebar, new WindowSubclass.SubclassingProcedure(this.rebarSubclassProc));
					if (Config.Bool(Scts.RebarBackgroundColor))
					{
						if (ExplorerManager.DefaultRebarCOLORREF == -1)
						{
							ExplorerManager.DefaultRebarCOLORREF = (int)((long)PInvoke.SendMessage(this.hwndRebar, 1044, IntPtr.Zero, IntPtr.Zero));
						}
						PInvoke.SendMessage(this.hwndRebar, 1043, IntPtr.Zero, (IntPtr)MCR.MakeCOLORREF(Config.RebarBackgroundColor));
					}
				}
				if (this.rebarParentWindowSubclass == null)
				{
					this.rebarParentWindowSubclass = new WindowSubclass(PInvoke.GetWindowLongPtr(this.hwndRebar, GWL.HWNDPARENT), new WindowSubclass.SubclassingProcedure(this.rebarParentSubclassProc));
				}
			}
			if (!this.fInitializedOnSetSite && Config.Bool(Scts.ViewVistaLayout))
			{
				IFolderViewOptions folderViewOptions = this.shellBrowser as IFolderViewOptions;
				if (folderViewOptions != null)
				{
					folderViewOptions.SetFolderViewOptions(FOLDERVIEWOPTIONS.FVO_VISTALAYOUT, FOLDERVIEWOPTIONS.FVO_VISTALAYOUT);
				}
			}
			bool flag = Config.Bool(Scts.ExplorerBarPriority);
			this.InitializeExplorerBars(flag);
			this.InitializeExplorerBars(!flag);
			this.fInitializedOnSetSite = true;
		}

		void InitializeExplorerBars(bool fHorizontal)
		{
			if (fHorizontal)
			{
				if (!this.fHorizontalExplorerBarDisplayed)
				{
					this.fHorizontalExplorerBarDisplayed = true;
					if (Config.Bool(Scts.BottomTabBarEnabled))
					{
						this.Toolbars.Show(Toolbar.BottomTabBar, true, false);
						return;
					}
					if (Config.Bool(Scts.ExtraViewBarEnabled2nd))
					{
						this.Toolbars.Show(Toolbar.SecondViewBar, true, false);
						return;
					}
				}
			}
			else if (!this.fVerticalBarDisplayed)
			{
				this.fVerticalBarDisplayed = true;
				if (Config.Bool(Scts.CommandBar_VerticalEnabled))
				{
					if (Config.Bool(Scts.AutoHideCommandBarV))
					{
						this.VerticalBarShrunken = true;
						return;
					}
					this.Toolbars.Show(Toolbar.CommandBarVertical, true, false);
					return;
				}
				else if (Config.Bool(Scts.ExtraViewBarEnabled3rd))
				{
					this.Toolbars.Show(Toolbar.ThirdViewBar, true, false);
				}
			}
		}

		void RegisterPrimaryExplorerManager(bool fInit)
		{
			if (this.IsAlive)
			{
				if (!fInit)
				{
					InstanceManager.PushExplorer(this.ThreadID, this);
				}
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
				{
					if (registryKey != null)
					{
						RegistryUtil.WritePtr("ExplorerManager", registryKey, base.Handle);
					}
				}
			}
		}

		public object Invoke(Delegate d, object[] args = null)
		{
			if (!this.IsClosing && !this.IsDisposed && this.syncControl != null)
			{
				return this.syncControl.Invoke(d, args);
			}
			return null;
		}

		public IAsyncResult BeginInvoke(Delegate d, object[] args = null)
		{
			if (!this.IsClosing && !this.IsDisposed && this.syncControl != null)
			{
				return this.syncControl.BeginInvoke(d, args);
			}
			return null;
		}

		public bool InvokeRequired
		{
			get
			{
				return this.syncControl != null && this.syncControl.InvokeRequired;
			}
		}

		protected unsafe override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 47616)
			{
				if (msg != 74)
				{
					if (msg == 32773)
					{
						if (!this.InModal)
						{
							bool flag = false;
							foreach (TabBarBase tabBarBase in this.Toolbars.TabBars)
							{
								if (-1 != tabBarBase.TabManager.RestoreTabs())
								{
									flag = true;
								}
							}
							if (flag)
							{
								if (Config.Bool(Scts.MoveCaptorWindow))
								{
									WindowUtil.MoveWindow(base.Handle, Control.MousePosition);
								}
								this.BringToFront();
							}
							m.Result = (IntPtr)1;
						}
						return;
					}
					if (msg == 47616)
					{
						this.HandleExplorerManagerMessage(ref m);
						return;
					}
				}
				else
				{
					if (this.InModal)
					{
						return;
					}
					COPYDATASTRUCT* ptr = (COPYDATASTRUCT*)((void*)m.LParam);
					int num = MCR.LOWORD(ptr->dwData);
					if (num != 7)
					{
						if (num - 8 > 1)
						{
							switch (num)
							{
							case 16:
							{
								m.Result = (IntPtr)1;
								InterProcComHeader interProcComHeader;
								byte[][] idls = InterProcessCommunication.DeserializePtr<byte[]>(ptr->lpData, ptr->cbData, out interProcComHeader);
								BarCommandOptions option = (BarCommandOptions)interProcComHeader.Option1;
								TargetView targetView = (TargetView)interProcComHeader.Option2;
								if (targetView == TargetView.None)
								{
									TargetView targetView2 = (TargetView)Config.Get(Scts.CapturingView);
									bool flag2 = option.HasFlag(BarCommandOptions.OtherView);
									if (targetView2 > TargetView.Default ^ flag2)
									{
										if (flag2)
										{
											targetView2 = this.Toolbars.GetTheOtherView(targetView2);
										}
										if (this.CaptureByExtraView(idls, targetView2, option))
										{
											return;
										}
									}
									targetView = TargetView.Default;
								}
								else if (targetView == TargetView.Other)
								{
									targetView = this.Toolbars.GetTheOtherView(this.GetFocusedTargetView(false));
								}
								this.OpenInTabBar(idls, targetView, option);
								return;
							}
							case 17:
							{
								m.Result = (IntPtr)1;
								InterProcComHeader interProcComHeader;
								string[] groups = InterProcessCommunication.DeserializePtr<string>(ptr->lpData, ptr->cbData, out interProcComHeader);
								BarCommandOptions option2 = (BarCommandOptions)interProcComHeader.Option1;
								TargetView targetView3 = (TargetView)interProcComHeader.Option2;
								if (targetView3 == TargetView.None)
								{
									int num2 = Config.Get(Scts.CapturingView);
									if (num2 != 0 && this.CaptureByExtraView(groups, option2, (num2 == 1) ? TargetView.Second : TargetView.Third))
									{
										return;
									}
									targetView3 = TargetView.Default;
								}
								this.OpenGroupsInTabBar(groups, option2, targetView3);
								return;
							}
							case 18:
							{
								InterProcComHeader interProcComHeader;
								byte[] idl = InterProcessCommunication.DeserializePtr<byte>(ptr->lpData, ptr->cbData, out interProcComHeader);
								BarCommandOptions option3 = (BarCommandOptions)interProcComHeader.Option1;
								TargetView option4 = (TargetView)interProcComHeader.Option2;
								if (this.NavigateInPlaceExtraView(idl, option3, option4))
								{
									m.Result = (IntPtr)1;
									return;
								}
								break;
							}
							default:
								return;
							}
						}
						else
						{
							if (PInvoke.IsIconic(this.hwndExplorer))
							{
								PInvoke.ShowWindow(this.hwndExplorer, SHOWWINDOW.RESTORE);
							}
							InterProcComHeader interProcComHeader;
							int[] array = InterProcessCommunication.DeserializePtr<int>(ptr->lpData, ptr->cbData, out interProcComHeader);
							if (num == 8)
							{
								if (array != null && array.Length == 2)
								{
									this.MoveWindow(new Point(array[0], array[1]), 0, 0);
									return;
								}
							}
							else if (array != null && array.Length == 4)
							{
								this.MoveWindowToScreen(new Rectangle(array[0], array[1], array[2], array[3]));
								return;
							}
						}
					}
					else
					{
						TargetView targetView4 = (TargetView)MCR.HIWORD(ptr->dwData);
						QTabItem qtabItem = QTabItem.Deserialize(ptr->lpData, targetView4 > TargetView.Default, TargetView.Second);
						if (qtabItem != null)
						{
							if (targetView4 == TargetView.Default)
							{
								if (this.Toolbars.IsTabBarAvailable)
								{
									this.Toolbars.TabBar.ModifyActiveTab(qtabItem, false);
									return;
								}
								this.PendingTabDefaultView = qtabItem;
								return;
							}
							else
							{
								if (this.Toolbars.IsExtraViewAvailable(targetView4))
								{
									this.Toolbars.GetExtraViewBar(targetView4).ModifyActiveTab(qtabItem, false);
									return;
								}
								if (targetView4 == TargetView.Second)
								{
									this.PendingModifyTabExtraView2nd = qtabItem;
									return;
								}
								if (targetView4 != TargetView.Third)
								{
									return;
								}
								this.PendingModifyTabExtraView3rd = qtabItem;
							}
						}
					}
					return;
				}
			}
			else if (msg <= 48643)
			{
				if (msg == 47617)
				{
					m.Result = (IntPtr)(this.InModal ? 1 : 0);
					return;
				}
				if (msg == 48643)
				{
					Config.Initialize(true);
					Initializer.LoadSettings();
					ExplorerManager.RefreshProcess(false, m.WParam != IntPtr.Zero, m.LParam != IntPtr.Zero);
					return;
				}
			}
			else
			{
				if (msg == 48647)
				{
					this.RefreshThread();
					return;
				}
				if (msg == 48648)
				{
					ShellNotifyInfo* sni = (ShellNotifyInfo*)((void*)m.LParam);
					bool fPrimary = m.WParam != IntPtr.Zero;
					SHCNE lEvent = (SHCNE)sni->lEvent;
					if (lEvent <= SHCNE.MKDIR)
					{
						switch (lEvent)
						{
						case SHCNE.RENAMEITEM:
							goto IL_4F3;
						case SHCNE.CREATE:
						case SHCNE.DELETE:
							break;
						case SHCNE.RENAMEITEM | SHCNE.CREATE:
							goto IL_587;
						default:
							if (lEvent != SHCNE.MKDIR)
							{
								goto IL_587;
							}
							break;
						}
					}
					else if (lEvent != SHCNE.RMDIR)
					{
						if (lEvent == SHCNE.UPDATEITEM)
						{
							goto IL_542;
						}
						if (lEvent != SHCNE.RENAMEFOLDER)
						{
							goto IL_587;
						}
						goto IL_4F3;
					}
					if (!this.Toolbars.FirstVisibleCommandControlOwner(null))
					{
						goto IL_587;
					}
					using (ShellItem shellItem = new ShellItem(this.currentIDL, false))
					{
						if (PInvoke.ILIsParent(shellItem.PIDL, sni->pidl1, true))
						{
							this.NotifyBrowserRefresh(false);
						}
						goto IL_587;
					}
					IL_4F3:
					if (!this.Toolbars.FirstVisibleCommandControlOwner(null))
					{
						goto IL_587;
					}
					using (ShellItem shellItem2 = new ShellItem(this.currentIDL, false))
					{
						if (PInvoke.ILIsParent(shellItem2.PIDL, sni->pidl2, true))
						{
							this.NotifyBrowserRefresh(false);
						}
						goto IL_587;
					}
					IL_542:
					if (fPrimary)
					{
						Graphic.UpdateImageList(sni->pidl1);
					}
					if (this.View.VistaLayout && Config.Bool(Scts.ViewWatermarking))
					{
						this.RefreshAllWatermarsk(sni->pidl1);
					}
					IL_587:
					bool flag3 = true;
					if (this.Toolbars.IsTabBarAvailable)
					{
						flag3 = this.Toolbars.TabBar.NotifyShellChange(*sni);
					}
					if (flag3)
					{
						this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
						{
							cco.NotifyShellChange(*sni, fPrimary);
						});
						this.Toolbars.AllTabAvailableExtraViewBar(delegate(QSecondViewBar qsv)
						{
							qsv.HandleShellChange(*sni);
						});
					}
					return;
				}
			}
			if (m.Msg == RegisteredMessage.NotifyPreviewTipEvent && (int)((long)m.WParam) == 1)
			{
				this.View.OnThumbnailMouseMove();
				return;
			}
			base.WndProc(ref m);
		}

		void HandleExplorerManagerMessage(ref Message msg)
		{
			int num = MCR.LOWORD(msg.WParam);
			switch (num)
			{
			case 0:
				this.InvokeCommand(BarCommand.ViewRedraw, TargetView.Default);
				if (ExplorerManager.optionsDialog == null || !ExplorerManager.optionsDialog.IsHandleCreated || !this.fOptionDialogCreated)
				{
					return;
				}
				try
				{
					ExplorerManager.optionsDialog.Invoke(new MethodInvoker(this.odCallback_NotifyViewColor));
					return;
				}
				catch (Exception)
				{
					return;
				}
				break;
			case 1:
				break;
			case 2:
				msg.Result = (IntPtr)(this.Toolbars.IsTabBarAvailable ? 1 : 0);
				return;
			case 3:
				if (Config.Bool(Scts.BottomTabBarEnabled))
				{
					this.Toolbars.Show(Toolbar.BottomTabBar, true, false);
					return;
				}
				if (this.Toolbars.IsBottomTabBarAvailable)
				{
					this.Toolbars.Show(Toolbar.TabBar, true, true);
					return;
				}
				return;
			case 4:
			{
				CommandBarSyncStaticCommand command = (CommandBarSyncStaticCommand)MCR.LOWORD(msg.LParam);
				int value = MCR.HIWORD(msg.LParam);
				this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
				{
					cco.RefreshBarStaticState(command, value);
				});
				return;
			}
			case 5:
			{
				CommandBarSyncGenres flags = (CommandBarSyncGenres)MCR.LOWORD(msg.LParam);
				CommandBarType types = (CommandBarType)MCR.HIWORD(msg.LParam);
				this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
				{
					if (types.HasFlag(cco.BarType))
					{
						cco.RefreshInstance(flags);
					}
				});
				return;
			}
			case 6:
				this.Toolbars.AllExtraCustomViews(delegate(ExtraView view)
				{
					view.Refresh();
				});
				return;
			case 7:
				msg.Result = this.hwndExplorer;
				return;
			case 8:
				msg.Result = (IntPtr)QEnvironment.CurrentVersion.Major;
				return;
			case 9:
				ReflectionUtil.RendererRefreshCache();
				this.Toolbars.AllBandObjects.ForEach(delegate(BandObject bo)
				{
					bo.RefreshThemeColors();
				});
				PInvoke.RedrawWindow(this.hwndExplorer, IntPtr.Zero, IntPtr.Zero, RDW.INVALIDATE | RDW.ERASE | RDW.ALLCHILDREN | RDW.UPDATENOW);
				return;
			default:
				return;
			}
			this.InvokeCommand(BarCommand.GlobalOption, TargetView.Default);
		}

		bool ProcessDelayedStartUps()
		{
			bool flag = Config.Bool(Scts.FolderTreeForeColorEnabled);
			bool flag2 = Config.Bool(Scts.FolderTreeBackColorEnabled);
			if (flag2 || flag)
			{
				this.fTreeViewColorPending = true;
				return this.TrySetTreeColors(flag, flag2);
			}
			return true;
		}

		void ProcessStartupsFallback()
		{
			TargetView targetView = (TargetView)Config.Get(Scts.CapturingView);
			if (targetView != TargetView.Default)
			{
				this.fProcessingPendings = true;
				this.Toolbars.ShowExtraView(targetView, true);
				this.fProcessingPendings = false;
				return;
			}
			if (ExplorerOpener.MultipleItems)
			{
				this.fProcessingPendings = true;
				this.Toolbars.Show(Config.Bool(Scts.TabBarPriority) ? Toolbar.BottomTabBar : Toolbar.TabBar, true, false);
				this.fProcessingPendings = false;
				return;
			}
			ExplorerOpener.Read();
		}

		public DefaultView View { get; set; }

		public NavigationPane NavigationPane
		{
			get
			{
				if (this.navPane == null)
				{
					this.navPane = new NavigationPane(this.ShellBrowser);
				}
				return this.navPane;
			}
		}

		bool ExplorerIsRooted
		{
			get
			{
				if (!QEnvironment.IsShellProcess)
				{
					using (ShellItem shellItem = this.View.ShellItem)
					{
						using (ShellItem parent = shellItem.Parent)
						{
							using (ShellItem shellItem2 = new ShellItem(shellItem.Path))
							{
								using (ShellItem parent2 = shellItem2.Parent)
								{
									if (parent.IDL != null && parent.IDL.Length == 2 && (parent2.IDL == null || parent2.IDL.Length != 2 || !shellItem.IsIdentical(shellItem2, false)))
									{
										return true;
									}
								}
							}
						}
					}
					return false;
				}
				return false;
			}
		}

		void OnExplorerClosing()
		{
			this.fNowClosing = true;
			InstanceManager.UnregisterExplorerManager(this);
			this.fUnregistered = true;
			try
			{
				if (ExplorerManager.dicNotifyIcon != null)
				{
					SHOWWINDOW showwindow;
					ExplorerManager.dicNotifyIcon.TryRemove(this, out showwindow);
					if (ExplorerManager.explorerManager_NotifyIconOwner == this)
					{
						if (ExplorerManager.notifyIcon != null)
						{
							ExplorerManager.notifyIcon.Dispose();
							ExplorerManager.notifyIcon = null;
						}
						if (ExplorerManager.contextMenuNotifyIcon != null)
						{
							ExplorerManager.contextMenuNotifyIcon.Dispose();
							ExplorerManager.contextMenuNotifyIcon = null;
						}
						ExplorerManager.explorerManager_NotifyIconOwner = null;
						if (!ExplorerManager.fMergingAllWindow && ExplorerManager.dicNotifyIcon.Count > 0)
						{
							using (IEnumerator<ExplorerManager> enumerator = ExplorerManager.dicNotifyIcon.Keys.GetEnumerator())
							{
								if (enumerator.MoveNext())
								{
									ExplorerManager explorerManager = enumerator.Current;
									explorerManager.Invoke(new ParameterizedThreadStart(ExplorerManager.CreateNotifyIcon), new object[]
									{
										explorerManager
									});
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "emclosing1");
			}
			this.SaveCurrentBandLayout();
			this.SaveExtraBarRatios();
			try
			{
				this.Toolbars.Show(Toolbar.ManagementBar, this.Toolbars.ManagementBarIsRequired, false);
			}
			catch (Exception ex2)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex2, "emclosing2");
			}
			try
			{
				if (Config.Bool(Scts.SaveWindowTransparency))
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
					{
						if (registryKey != null)
						{
							int num;
							byte windowAlpha;
							int num2;
							if (524288 != (int)PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(this.hwndExplorer, GWL.EXSTYLE), 524288))
							{
								Config.WindowAlpha = byte.MaxValue;
							}
							else if (PInvoke.GetLayeredWindowAttributes(this.hwndExplorer, out num, out windowAlpha, out num2))
							{
								Config.WindowAlpha = windowAlpha;
							}
							else
							{
								Config.WindowAlpha = byte.MaxValue;
							}
							registryKey.SetValue("WindowAlpha", Config.WindowAlpha);
						}
					}
				}
			}
			catch (Exception ex3)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex3, "3");
			}
			try
			{
				if (!this.Toolbars.IsTabBarAvailable)
				{
					RecentTabManager.AddOnClose(new LogData(this.currentIDL).AsArray<LogData>(), true, base.Handle, TargetView.Default);
					RestorationData.Save(new LogData(this.currentIDL).AsArray<LogData>(), false.AsArray<bool>(), null, TargetView.Default);
				}
			}
			catch (Exception ex4)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex4, "4");
			}
			try
			{
				if (UserEvents.WindowClosing != 0)
				{
					UserEvents.Fire(UserEvents.WindowClosing, this, null, EventSource.WindowClosing, TargetView.Default);
				}
			}
			catch (Exception)
			{
			}
		}

		void OnInstanceUnregistered(bool fInteractive)
		{
			try
			{
				this.fNowClosing = true;
				if (fInteractive)
				{
					this.fInteractivePluginsUnloadingPending = true;
				}
				if (this.Toolbars.AllToolbarReleased)
				{
					if (this.pluginManager != null)
					{
						if (this.fInteractivePluginsUnloadingPending)
						{
							this.pluginManager.Close(true);
						}
						this.pluginManager.Close(false);
						this.pluginManager = null;
					}
					if (ExplorerManager.optionsDialog != null && this.fOptionDialogCreated)
					{
						this.fOptionDialogCreated = false;
						try
						{
							ExplorerManager.optionsDialog.Invoke(new MethodInvoker(this.odCallback_Close));
						}
						catch (Exception)
						{
						}
					}
					this.Dispose();
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public void Dispose()
		{
			this.fNowClosing = true;
			if (!this.disposed)
			{
				this.disposed = true;
				if (!this.fUnregistered)
				{
					InstanceManager.UnregisterExplorerManager(this);
					this.fUnregistered = true;
				}
				try
				{
					Application.EnterThreadModal -= this.Application_EnterThreadModal;
					Application.LeaveThreadModal -= this.Application_LeaveThreadModal;
					if (this.components != null)
					{
						this.components.Dispose();
						this.components = null;
					}
					if (this.syncControl != null)
					{
						this.syncControl.Dispose();
						this.syncControl = null;
					}
					if (this.View != null)
					{
						this.View.Dispose();
						this.View = null;
					}
					if (this.rebar != null)
					{
						this.rebar.Uninitialize();
						this.rebar = null;
					}
					if (this.fileRenameDialog != null)
					{
						if (this.fileRenameDialog.IsHandleCreated && this.fileRenameDialog.Visible)
						{
							this.fileRenameDialog.Close();
						}
						this.fileRenameDialog.Dispose();
						this.fileRenameDialog = null;
					}
					if (this.navPane != null)
					{
						this.navPane.Cleanup();
						this.navPane = null;
					}
					if (this.tabSwitcher != null)
					{
						this.tabSwitcher.Dispose();
						this.tabSwitcher = null;
					}
				}
				catch (Exception)
				{
				}
				try
				{
					if (this.explorerWindowSubclass != null)
					{
						this.explorerWindowSubclass.ReleaseHandle();
						this.explorerWindowSubclass = null;
					}
					if (this.shellTabWindowSubclass != null)
					{
						this.shellTabWindowSubclass.ReleaseHandle();
						this.shellTabWindowSubclass = null;
					}
					if (this.rebarWindowSubclass != null)
					{
						this.rebarWindowSubclass.ReleaseHandle();
						this.rebarWindowSubclass = null;
						if (this.toolbarImageHelper != null)
						{
							this.toolbarImageHelper.Dispose();
							this.toolbarImageHelper = null;
						}
					}
					if (this.addressBandRootWindowSubclass != null)
					{
						this.addressBandRootWindowSubclass.ReleaseHandle();
						this.addressBandRootWindowSubclass = null;
					}
					if (this.rebarParentWindowSubclass != null)
					{
						this.rebarParentWindowSubclass.ReleaseHandle();
						this.rebarParentWindowSubclass = null;
					}
					if (this.hHook_Key != IntPtr.Zero)
					{
						PInvoke.UnhookWindowsHookEx(this.hHook_Key);
						this.hHook_Key = IntPtr.Zero;
					}
					if (this.hHook_Mouse != IntPtr.Zero)
					{
						PInvoke.UnhookWindowsHookEx(this.hHook_Mouse);
						this.hHook_Mouse = IntPtr.Zero;
					}
					if (this.hHook_GetMsg != IntPtr.Zero)
					{
						PInvoke.UnhookWindowsHookEx(this.hHook_GetMsg);
						this.hHook_GetMsg = IntPtr.Zero;
					}
					if (this.hHook_CallWndProc != IntPtr.Zero)
					{
						PInvoke.UnhookWindowsHookEx(this.hHook_CallWndProc);
						this.hHook_CallWndProc = IntPtr.Zero;
					}
					if (this.explorer != null)
					{
						Marshal.FinalReleaseComObject(this.explorer);
						this.explorer = null;
					}
					if (this.shellBrowser != null)
					{
						Marshal.ReleaseComObject(this.shellBrowser);
						this.shellBrowser = null;
					}
					if (this.shellFolderView != null)
					{
						Marshal.FinalReleaseComObject(this.shellFolderView);
						this.shellFolderView = null;
					}
				}
				catch (Exception)
				{
				}
				this.bandSite = null;
				ExplorerManager.ThreadInstance = null;
				this.DestroyHandle();
			}
		}

		public bool IsClosing
		{
			get
			{
				return this.fNowClosing;
			}
		}

		public bool IsDisposed
		{
			get
			{
				return this.disposed;
			}
		}

		public bool IsAlive
		{
			get
			{
				return !this.IsClosing && !this.IsDisposed && base.Handle != IntPtr.Zero;
			}
		}

		void InstallHooks()
		{
			this.explorerWindowSubclass = new WindowSubclass(this.hwndExplorer, new WindowSubclass.SubclassingProcedure(this.explorerSubclassProc));
			this.hwndShellTab = WindowUtil.GetShellTabWindowClass(this.shellBrowser);
			if (this.hwndShellTab != IntPtr.Zero)
			{
				this.shellTabWindowSubclass = new WindowSubclass(this.hwndShellTab, new WindowSubclass.SubclassingProcedure(this.shellTabWindowSubclassProc));
			}
			this.hwndAddressBandRoot = WindowUtil.GetAddressBandRoot(this.hwndExplorer);
			if (this.hwndAddressBandRoot != IntPtr.Zero)
			{
				this.addressBandRootWindowSubclass = new WindowSubclass(this.hwndAddressBandRoot, new WindowSubclass.SubclassingProcedure(this.addressBandRootSubclassProc));
			}
			this.hwndBreadcrumbParent = WindowUtil.GetBreadcrumbParent(this.hwndExplorer);
			this.hwndBreadcrumbToolbarWindow = PInvoke.FindWindowEx(this.hwndBreadcrumbParent, IntPtr.Zero, null, null);
			this.hookProc_Key = new HookProc(this.KeyboardProc);
			this.hHook_Key = PInvoke.SetWindowsHookEx(2, this.hookProc_Key, IntPtr.Zero, this.ThreadID);
			this.hookProc_Mouse = new HookProc(this.MouseProc);
			this.hHook_Mouse = PInvoke.SetWindowsHookEx(7, this.hookProc_Mouse, IntPtr.Zero, this.ThreadID);
			this.hookProc_GetMsg = new HookProc(this.GetMsgProc);
			this.hHook_GetMsg = PInvoke.SetWindowsHookEx(3, this.hookProc_GetMsg, IntPtr.Zero, this.ThreadID);
			this.hookProc_CallWndProc = new HookProc(this.CallWndProc);
			this.hHook_CallWndProc = PInvoke.SetWindowsHookEx(4, this.hookProc_CallWndProc, IntPtr.Zero, this.ThreadID);
		}

		IntPtr KeyboardProc(int nCode, IntPtr wParam, IntPtr lParam)
		{
			if (!this.InModal && nCode >= 0)
			{
				try
				{
					bool flag = WM.KeyMessageKeyPressed(lParam);
					bool fRepeat = WM.KeyMessageIsRepeat(lParam);
					if (flag)
					{
						if (this.HandleKEYDOWN((int)((long)wParam), fRepeat))
						{
							return new IntPtr(1);
						}
					}
					else
					{
						if (MessageListenerWindow.IsKeyFinderVisible)
						{
							PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32785, wParam, (IntPtr)1);
						}
						if (Config.Get(Scts.SubDirTip) == 2 && this.View.IsSubFolderTipAvailable && !this.View.IsSubFolderMenuVisible)
						{
							this.View.HideSubDirTip(false, false, false);
						}
						Keys keys = (Keys)((long)wParam);
						if (keys != Keys.Tab)
						{
							if (keys == Keys.ControlKey && Config.Bool(Scts.ShowTabSwitcher))
							{
								this.HideTabSwitcher(true);
							}
						}
						else if (Config.Bool(Scts.ShowTabSwitcher) && this.tabSwitcher != null && this.tabSwitcher.Visible && this.tabSwitcher.TabBar != null)
						{
							this.tabSwitcher.TabBar.TabManager.SetPseudoHotIndex(this.tabSwitcher.SelectedIndex);
						}
						if (this.KeyUp != null)
						{
							this.KeyUp(this, new KeyHookEventArgs((Keys)((long)wParam), fRepeat, null));
						}
					}
				}
				catch (Exception ex)
				{
					DebugUtil.AppendToCriticalExceptionLog(ex, null);
				}
			}
			return PInvoke.CallNextHookEx(this.hHook_Key, nCode, wParam, lParam);
		}

		IntPtr MouseProc(int nCode, IntPtr wParam, IntPtr lParam)
		{
			if (nCode >= 0 && !this.InModal)
			{
				if (this.MouseProcGlobal(wParam, lParam))
				{
					return (IntPtr)1;
				}
				if (this.MouseHookProc != null)
				{
					foreach (HookProc hookProc in this.MouseHookProc.GetInvocationList())
					{
						if (IntPtr.Zero != hookProc(nCode, wParam, lParam))
						{
							return (IntPtr)1;
						}
					}
				}
				int i = (int)wParam;
				if (i != 517)
				{
					switch (i)
					{
					case 522:
						if (this.HandleMOUSEWHEEL(lParam))
						{
							return new IntPtr(1);
						}
						break;
					case 523:
						if (Config.Bool(Scts.MouseXButtonsNavigation))
						{
							return new IntPtr(1);
						}
						break;
					case 524:
						if (Config.Bool(Scts.MouseXButtonsNavigation))
						{
							this.HandleXBUTTON();
							return new IntPtr(1);
						}
						break;
					}
				}
				else
				{
					if (this.fSuppressRightButtonUp)
					{
						this.fSuppressRightButtonUp = false;
						return new IntPtr(1);
					}
					if (QEnvironment.IsWindows7 && !MenuUtility.InMenuLoop && !MenuUtility.InMenuMode && WindowUtil.MouseCursorIsInFolderBand(this.hwndShellTab, this.hwndListView, this.Toolbars))
					{
						this.OnFolderBandRightClick();
					}
				}
			}
			return PInvoke.CallNextHookEx(this.hHook_Mouse, nCode, wParam, lParam);
		}

		bool MouseProcGlobal(IntPtr wParam, IntPtr lParam)
		{
			return (int)wParam == 522 && this.HandleWheelWithRight(lParam);
		}

		unsafe IntPtr GetMsgProc(int nCode, IntPtr wParam, IntPtr lParam)
		{
			if (nCode >= 0 && (int)wParam == 1)
			{
				MSG* ptr = (MSG*)((void*)lParam);
				if (this.DispatchKeyToExtraViews(ptr))
				{
					PInvoke.EatHookedMessage(ptr);
				}
				else
				{
					if (256 <= ptr->message && ptr->message <= 265 && !MenuUtility.InMenuLoop && this.fileRenameDialog != null && this.fileRenameDialog.IsHandleCreated && this.fileRenameDialog.Handle == PInvoke.GetForegroundWindow())
					{
						Message message = ptr->ToMessage();
						if (this.fileRenameDialog.PreProcessControlMessage(ref message) == PreProcessControlState.MessageProcessed)
						{
							PInvoke.EatHookedMessage(ptr);
							return PInvoke.CallNextHookEx(this.hHook_GetMsg, nCode, wParam, lParam);
						}
					}
					int message2 = ptr->message;
					if (message2 <= 274)
					{
						if (message2 != 16)
						{
							if (message2 != 273)
							{
								if (message2 == 274)
								{
									if (((int)((long)ptr->wParam) & 65520) == 61536)
									{
										int interactiveValue = UserEvents.GetInteractiveValue(UserEvents.JumpListCommand);
										if (UserEvents.IsIndexPersistentID(interactiveValue))
										{
											UserEvents.Fire(interactiveValue, this, this.hwndExplorer, EventSource.JumpListCommand, TargetView.Default);
											PInvoke.EatHookedMessage(ptr);
										}
										else
										{
											switch (interactiveValue)
											{
											case 0:
												this.InvokeCommand(new CommandInfo(BarCommand.CloseTab, BarCommandArg.Current, (BarCommandOptions)0));
												break;
											case 1:
												this.InvokeCommand(BarCommand.CloseWindow, TargetView.Default);
												break;
											case 2:
												this.InvokeCommand(BarCommand.MinimizeToTasktray, TargetView.Default);
												break;
											case 3:
												this.InvokeCommand(new CommandInfo(BarCommand.CloseTab, BarCommandArg.AllButCurrent, (BarCommandOptions)0));
												break;
											}
											PInvoke.EatHookedMessage(ptr);
										}
									}
								}
							}
							else if (((int)((long)ptr->wParam) & 65535) == 41484)
							{
								this.SaveCurrentBandLayout();
							}
						}
						else if (this.CloseMessagePosted != null)
						{
							bool flag = false;
							try
							{
								this.CloseMessagePosted(ref *ptr, ref flag);
							}
							catch (Exception)
							{
							}
							if (flag)
							{
								PInvoke.EatHookedMessage(ptr);
							}
						}
					}
					else
					{
						switch (message2)
						{
						case 512:
						case 513:
						case 514:
						case 515:
						case 516:
						case 517:
						case 519:
						case 520:
						case 522:
						case 523:
						case 524:
							break;
						case 518:
						case 521:
							goto IL_23F;
						default:
							if (message2 != 673 && message2 != 675)
							{
								goto IL_23F;
							}
							break;
						}
						this.DispatchMouseMessage(ptr);
					}
				}
			}
			IL_23F:
			return PInvoke.CallNextHookEx(this.hHook_GetMsg, nCode, wParam, lParam);
		}

		unsafe IntPtr CallWndProc(int nCode, IntPtr wParam, IntPtr lParam)
		{
			if (nCode >= 0)
			{
				int message = ((CWPSTRUCT*)((void*)lParam))->message;
				if (message != 529)
				{
					if (message != 530)
					{
						if (message == 4363)
						{
							if (this.fTreeViewColorPendingOnStartUp)
							{
								this.TrySetTreeColors(Config.Bool(Scts.FolderTreeForeColorEnabled), Config.Bool(Scts.FolderTreeBackColorEnabled));
							}
						}
					}
					else
					{
						MenuUtility.InMenuLoop = false;
					}
				}
				else
				{
					MenuUtility.InMenuLoop = true;
				}
			}
			return PInvoke.CallNextHookEx(this.hHook_CallWndProc, nCode, wParam, lParam);
		}

		bool HandleKEYDOWN(int rawKey, bool fRepeat)
		{
			Keys modifierKeys = Control.ModifierKeys;
			int num = rawKey | (int)modifierKeys;
			if (!MenuUtility.InMenuLoop && PreviewTip.IsFullScreen && PreviewTip.IsVisible)
			{
				switch (PreviewTip.HandleFullScreenPreviewKeys(num, fRepeat, false))
				{
				case KeyProcResult.Handled:
					return true;
				case KeyProcResult.Unhandle:
					return false;
				}
			}
			if (this.ModelessWindowProcessKey())
			{
				return false;
			}
			if (this.IMEWindowProcessKey())
			{
				return false;
			}
			if (fRepeat)
			{
				this.StopSelectionChangeTimer();
			}
			if (rawKey <= 18)
			{
				if (rawKey != 9)
				{
					switch (rawKey)
					{
					case 13:
						if (!fRepeat)
						{
							NavigationPane navigationPane;
							if (WindowUtil.AddressBarHasFocus())
							{
								this.NotifyBrowserRefresh(false);
							}
							else if (!MenuUtility.InMenuLoop && this.IsNavigationWindowHasFocus(out navigationPane))
							{
								if (this.OnFolderTreeEnterKeyDown(navigationPane))
								{
									return true;
								}
							}
							else if (modifierKeys.HasFlag(Keys.Alt))
							{
								TargetView focusedTargetView = this.GetFocusedTargetView(true);
								if (focusedTargetView != TargetView.None)
								{
									if (focusedTargetView == TargetView.Default)
									{
										if (this.OnViewEnterKeyDown())
										{
											return true;
										}
									}
									else if (this.Toolbars.IsExtraViewVisible(focusedTargetView) && this.Toolbars.GetExtraViewBar(focusedTargetView).OnViewEnterKeyDown())
									{
										return true;
									}
								}
							}
						}
						return false;
					case 16:
						if (!fRepeat)
						{
							if (MessageListenerWindow.IsKeyFinderVisible)
							{
								PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32785, (IntPtr)((int)modifierKeys), IntPtr.Zero);
							}
							if (PreviewTip.IsEnabled && !Config.Bool(Scts.PreviewWithShiftKeyDown))
							{
								this.HideAllPreviewTips(false);
							}
							if (Config.Get(Scts.SubDirTip) == 1)
							{
								this.HideAllSubFolderTips(true);
							}
						}
						return false;
					case 17:
					case 18:
						if (!fRepeat && MessageListenerWindow.IsKeyFinderVisible)
						{
							PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32785, (IntPtr)((int)modifierKeys), IntPtr.Zero);
							goto IL_2EE;
						}
						goto IL_2EE;
					}
				}
				else
				{
					if (Config.Bool(Scts.ShowTabSwitcher) && modifierKeys.HasFlag(Keys.Control))
					{
						this.fSuppressFocusing41008 = true;
						this.HideAllSubFolderTips(true);
						return this.ShowTabSwitcher(modifierKeys.HasFlag(Keys.Shift), fRepeat);
					}
					goto IL_2EE;
				}
			}
			else
			{
				if (rawKey == 27)
				{
					if (!fRepeat)
					{
						if (MessageListenerWindow.IsKeyFinderVisible)
						{
							PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32786, IntPtr.Zero, IntPtr.Zero);
						}
						MessageForm.CloseOne();
					}
					return false;
				}
				if (rawKey == 46)
				{
					if (!fRepeat)
					{
						if (MenuUtility.InMenuMode)
						{
							return false;
						}
						CustomViewBase focusedView = this.GetFocusedView();
						if (focusedView != null)
						{
							if (PreviewTip.IsEnabled)
							{
								focusedView.HidePreviewTip(true);
							}
							if (Config.Get(Scts.SubDirTip) > 0 && focusedView.IsSubFolderTipVisible && !focusedView.IsViewSubFolderMenuVisible)
							{
								focusedView.HideSubDirTip(true, false, false);
							}
							if (focusedView.VistaLayout)
							{
								focusedView.MoveFocusToNextItem();
							}
							if (!ShellMethods.IsTrashBin(focusedView.ItemIDList))
							{
								return FileOperationSnatcher.OnKeyDown((Keys)num, focusedView, OperationLogger.LogSite.Folder);
							}
						}
					}
					return false;
				}
				if (rawKey == 93)
				{
					if (MenuUtility.InMenuMode)
					{
						return false;
					}
					goto IL_2EE;
				}
			}
			if (!fRepeat && MessageListenerWindow.IsKeyFinderVisible)
			{
				PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32785, (IntPtr)num, IntPtr.Zero);
			}
			IL_2EE:
			Keys keys = (Keys)num;
			if (keys <= (Keys.LButton | Keys.Back | Keys.Shift))
			{
				if (keys <= Keys.Down)
				{
					if (keys != Keys.Back)
					{
						if (keys != Keys.Tab)
						{
							if (keys - Keys.Left <= 3)
							{
								if (!fRepeat)
								{
									this.StopSelectionChangeTimer();
									if (!PreviewTip.IsFullScreen)
									{
										this.HideAllPreviewTips(true);
									}
								}
							}
						}
						else
						{
							if (this.OnTabKeyWhileRenaming(false))
							{
								return true;
							}
							if (this.OnTabKeyOnEdit())
							{
								return true;
							}
							if (Config.Bool(Scts.FocusNextViewByTabIfFocused) && this.FocusNextView())
							{
								return true;
							}
						}
					}
					else
					{
						if (this.hwndListView == PInvoke.GetFocus())
						{
							if (!fRepeat)
							{
								if (Config.Bool(Scts.ViewBSKeyGoUp))
								{
									this.InvokeCommand(BarCommand.GoUpOneLevel, TargetView.Default);
								}
								else
								{
									this.InvokeCommand(BarCommand.GoBack, TargetView.Default);
								}
							}
							return true;
						}
						return false;
					}
				}
				else
				{
					if (keys == Keys.F2)
					{
						if (Config.Bool(Scts.ViewF2ChangeTextSelection) && !ExplorerManager.HandleF2(this.View.ListViewHandle, this.View.VistaLayout) && (!this.Toolbars.IsSecondViewBarTabAvailable || !ExplorerManager.HandleF2(this.Toolbars.SecondViewBar.ActiveTab.View.ListViewHandle, this.Toolbars.SecondViewBar.ActiveTab.View.VistaLayout)) && this.Toolbars.IsThirdViewBarTabAvailable)
						{
							ExplorerManager.HandleF2(this.Toolbars.ThirdViewBar.ActiveTab.View.ListViewHandle, this.Toolbars.ThirdViewBar.ActiveTab.View.VistaLayout);
						}
						return false;
					}
					if (keys != Keys.F5)
					{
						if (keys == (Keys.LButton | Keys.Back | Keys.Shift))
						{
							if (this.OnTabKeyWhileRenaming(true))
							{
								return true;
							}
						}
					}
					else if (!KeyboardShortcutManager.IsAssigned(num) && this.DispatchCommandKeyToExtraView(Keys.F5))
					{
						return true;
					}
				}
			}
			else
			{
				if (keys <= (Keys)131160)
				{
					if (keys != (Keys)131139)
					{
						if (keys == (Keys)131158)
						{
							if (!fRepeat)
							{
								CustomViewBase focusedView2 = this.GetFocusedView();
								if (focusedView2 != null)
								{
									return FileOperationSnatcher.OnKeyDown((Keys)num, focusedView2, OperationLogger.LogSite.Folder);
								}
							}
							return false;
						}
						if (keys != (Keys)131160)
						{
							goto IL_551;
						}
					}
					if (!fRepeat)
					{
						CustomViewBase focusedView3 = this.GetFocusedView();
						if (focusedView3 != null)
						{
							FileOperationSnatcher.OnKeyDown((Keys)num, focusedView3, OperationLogger.LogSite.Unknown);
						}
					}
					return false;
				}
				if (keys != (Keys)131188)
				{
					if (keys == (Keys.LButton | Keys.MButton | Keys.Space | Keys.Alt) || keys == (Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt))
					{
						return this.HandleGlobalKeys(num, fRepeat);
					}
				}
				else if (!KeyboardShortcutManager.IsAssigned(num))
				{
					this.DispatchCommandKeyToExtraView(Keys.F5);
				}
			}
			IL_551:
			if (this.KeyDown != null)
			{
				KeyHookEventArgs keyHookEventArgs = new KeyHookEventArgs((Keys)num, fRepeat, null);
				this.KeyDown(this, keyHookEventArgs);
				if (keyHookEventArgs.Handled)
				{
					return true;
				}
			}
			if (rawKey == num)
			{
				if (!this.AnyViewHasFocus || MenuUtility.Visible || this.AnyViewRenaming)
				{
					return false;
				}
				if (!Config.Bool(Scts.AllowShortcutsWithoutModKeys))
				{
					return PreviewTip.IsVisible && PreviewTip.HandleBuiltinKeyDown(num, fRepeat);
				}
			}
			KeyboardShortcutItem keyboardShortcutItem;
			if (KeyboardShortcutManager.TryGetItem(num, out keyboardShortcutItem))
			{
				if (KeyboardShortcutManager.EditControlShouldProcessKey(keyboardShortcutItem, true))
				{
					return false;
				}
				switch (keyboardShortcutItem.Type)
				{
				case KeyboardShortcutType.Default:
					return this.PerformDefaultKey(num, keyboardShortcutItem, fRepeat);
				case KeyboardShortcutType.Plugin:
					this.PerformPluginKey(keyboardShortcutItem, fRepeat);
					break;
				case KeyboardShortcutType.Group:
					if (!fRepeat)
					{
						this.InvokeCommand(new CommandInfo(BarCommand.Group, keyboardShortcutItem.GroupItemInfo.Name, BarCommandOptions.IgnoreModKeys)
						{
							TargetView = this.GetFocusedTargetView(false)
						});
					}
					break;
				case KeyboardShortcutType.AppLauncher:
					if (!fRepeat)
					{
						this.InvokeCommand(new CommandInfo(BarCommand.LaunchApplicationByMia, keyboardShortcutItem.MenuItemArguments)
						{
							TargetView = this.GetFocusedTargetView(false)
						});
					}
					break;
				case KeyboardShortcutType.CommandButton:
					if (!this.PerformNoOpDropDown(keyboardShortcutItem))
					{
						this.PerformCommandButtonKey(keyboardShortcutItem, fRepeat);
					}
					break;
				}
				return true;
			}
			else
			{
				if (PreviewTip.IsVisible && PreviewTip.HandleBuiltinKeyDown(num, fRepeat))
				{
					return true;
				}
				if (num == 131159)
				{
					return (Config.ShortcutKeys[8] & 2097152) == 0;
				}
				if (num == 131142)
				{
					return (Config.ShortcutKeys[37] & 2097152) == 0;
				}
				if (num == 262182)
				{
					TargetView targetView;
					this.GetFocusedView(out targetView);
					switch (targetView)
					{
					case TargetView.None:
					case TargetView.Default:
						if (this.Toolbars.IsTabBarAvailable)
						{
							this.Toolbars.TabBar.GoUpOneLevel();
							return true;
						}
						break;
					case TargetView.Second:
						this.Toolbars.SecondViewBar.GoUpOneLevel();
						return true;
					case TargetView.Third:
						this.Toolbars.ThirdViewBar.GoUpOneLevel();
						return true;
					}
				}
				else if (num == 262212)
				{
					if (WindowUtil.AddressBarHasFocus())
					{
						if (this.Toolbars.IsPriorityExtraViewBarVisible && this.Toolbars.PriorityExtraViewBar.SetFocusToBreadcrums())
						{
							return true;
						}
						if (this.Toolbars.IsNonPriorityExtraViewBarVisible && this.Toolbars.NonPriorityExtraViewBar.SetFocusToBreadcrums())
						{
							return true;
						}
					}
					else if (this.Toolbars.IsPriorityExtraViewBarVisible && this.Toolbars.PriorityExtraViewBar.BreadcrumsHasFocus && this.Toolbars.IsNonPriorityExtraViewBarVisible && this.Toolbars.NonPriorityExtraViewBar.SetFocusToBreadcrums())
					{
						return true;
					}
				}
				else if (num == 196686)
				{
					TargetView focusedTargetView2 = this.GetFocusedTargetView(false);
					if (focusedTargetView2 == TargetView.Second || focusedTargetView2 == TargetView.Third || (focusedTargetView2 == TargetView.Default && this.View.VistaLayout && this.View.ViewMode == FOLDERVIEWMODE.FVM_DETAILS))
					{
						if (!fRepeat && !MenuUtility.InMenuLoop && !MenuUtility.InMenuMode)
						{
							this.InvokeCommand(BarCommand.CreateNewFolder, focusedTargetView2);
						}
						return true;
					}
				}
				return false;
			}
		}

		bool PerformNoOpDropDown(KeyboardShortcutItem ksi)
		{
			CommandButtonInfo commandButtonInfo = ksi.CommandButtonInfo;
			if (commandButtonInfo != null && commandButtonInfo.ScriptingCommand == ScriptingCommand.NoOp)
			{
				foreach (ICommandControlOwner commandControlOwner in this.Toolbars.AvailableCommandControlOwners)
				{
					ToolStripDropDownButtonSB toolStripDropDownButtonSB = commandControlOwner.CommandControl.GetItemFromID(ksi.CommandButtonInfo.ID) as ToolStripDropDownButtonSB;
					if (toolStripDropDownButtonSB != null)
					{
						toolStripDropDownButtonSB.ShowDropDown();
						return true;
					}
				}
				return false;
			}
			return false;
		}

		bool HandleGlobalKeys(int key, bool fRepeat)
		{
			if (key == 262181 || key == 262183)
			{
				TargetView targetView;
				this.GetFocusedView(out targetView);
				if (targetView != TargetView.None && targetView != TargetView.Default)
				{
					bool fBack = key == 262181;
					if (targetView == TargetView.Second)
					{
						if (this.Toolbars.SecondViewBar.ActiveTab.NavigationLog.CanTravel(fBack))
						{
							this.Toolbars.SecondViewBar.ActiveTab.Go(fBack, 1);
						}
					}
					else if (targetView == TargetView.Third && this.Toolbars.ThirdViewBar.ActiveTab.NavigationLog.CanTravel(fBack))
					{
						this.Toolbars.ThirdViewBar.ActiveTab.Go(fBack, 1);
					}
					return true;
				}
				if (this.KeyDown != null)
				{
					KeyHookEventArgs keyHookEventArgs = new KeyHookEventArgs((Keys)key, fRepeat, null);
					this.KeyDown(this, keyHookEventArgs);
					return keyHookEventArgs.Handled;
				}
				if (this.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation))
				{
					this.ViewSyncManager.OnBrowsingBack(this.View, key == 262181);
				}
			}
			return false;
		}

		void HideAllPreviewTips(bool fForce = false)
		{
			this.View.HidePreviewTip(fForce);
			if (this.Toolbars.IsSecondViewBarAvailable && this.Toolbars.SecondViewBar.IsActiveTabAvailable)
			{
				this.Toolbars.SecondViewBar.ActiveTab.View.HidePreviewTip(fForce);
			}
			if (this.Toolbars.IsThirdViewBarAvailable && this.Toolbars.ThirdViewBar.IsActiveTabAvailable)
			{
				this.Toolbars.ThirdViewBar.ActiveTab.View.HidePreviewTip(fForce);
			}
		}

		void HideAllSubFolderTips(bool fForce = true)
		{
			if (this.View.IsSubFolderTipVisible && !this.View.IsSubFolderMenuVisible)
			{
				this.View.HideSubDirTip(fForce, false, false);
			}
			if (this.Toolbars.IsSecondViewBarAvailable && this.Toolbars.SecondViewBar.IsActiveTabAvailable && !this.Toolbars.SecondViewBar.ActiveTab.View.IsSubFolderMenuVisible)
			{
				this.Toolbars.SecondViewBar.ActiveTab.View.HideSubDirTip(fForce, false, false);
			}
			if (this.Toolbars.IsThirdViewBarAvailable && this.Toolbars.ThirdViewBar.IsActiveTabAvailable && !this.Toolbars.ThirdViewBar.ActiveTab.View.IsSubFolderMenuVisible)
			{
				this.Toolbars.ThirdViewBar.ActiveTab.View.HideSubDirTip(fForce, false, false);
			}
		}

		void StopSelectionChangeTimer()
		{
			this.View.StopSelectionChangeTimer();
			if (this.Toolbars.IsSecondViewBarTabAvailable)
			{
				this.Toolbars.SecondViewBar.ActiveTab.View.StopSelectionChangeTimer();
			}
			if (this.Toolbars.IsThirdViewBarTabAvailable)
			{
				this.Toolbars.ThirdViewBar.ActiveTab.View.StopSelectionChangeTimer();
			}
		}

		bool PerformDefaultKey(int key, KeyboardShortcutItem ksi, bool fRepeat)
		{
			if (PreviewTip.IsVisible)
			{
				if (!this.AnyViewRenaming && PreviewTip.HandleUserKeyDown(key, fRepeat))
				{
					return true;
				}
			}
			else
			{
				if (ksi.IsPreviewKey)
				{
					return false;
				}
				if (MenuUtility.InMenuMode && this.PerformMenuKey(key, ksi, fRepeat))
				{
					return false;
				}
			}
			if (this.PerformPaneDefaultKey(key, ksi, fRepeat))
			{
				return true;
			}
			bool flag;
			if (this.PerformFocusDependentDefaultKey(key, ksi, fRepeat, out flag))
			{
				return !flag;
			}
			int index = ksi.Index;
			if (index <= 40)
			{
				switch (index)
				{
				case 0:
					this.InvokeCommand(BarCommand.GoBack, TargetView.Default);
					break;
				case 1:
					this.InvokeCommand(BarCommand.GoForward, TargetView.Default);
					break;
				case 2:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.GoBackToFirst, TargetView.Default);
					}
					break;
				case 3:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.GoForwardToLast, TargetView.Default);
					}
					break;
				default:
					switch (index)
					{
					case 12:
						if (!fRepeat)
						{
							WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.Normal);
						}
						break;
					case 15:
						if (!fRepeat)
						{
							this.InvokeCommand(BarCommand.NewWindow, TargetView.Default);
						}
						break;
					case 18:
						if (!fRepeat)
						{
							this.BrowseFolder(null, TargetView.Default, false);
						}
						break;
					case 20:
						if (!fRepeat)
						{
							this.OpenOptionDialog(OptionDialogTab.NotSpecified);
						}
						break;
					case 23:
						if (!fRepeat)
						{
							this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.PerformClickBuiltInItem(BuiltinCommandID.Group));
						}
						break;
					case 24:
						if (!fRepeat)
						{
							this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.PerformClickBuiltInItem(BuiltinCommandID.RecentTab));
						}
						break;
					case 25:
						if (!fRepeat)
						{
							this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.PerformClickBuiltInItem(BuiltinCommandID.AppLauncher));
						}
						break;
					case 33:
						if (!fRepeat)
						{
							this.InvokeCommand(BarCommand.ToggleTopmost, TargetView.Default);
						}
						break;
					case 34:
						this.SetWindowTransparency(true);
						break;
					case 35:
						this.SetWindowTransparency(false);
						break;
					case 36:
						if (!fRepeat)
						{
							this.FocusListView(TargetView.Default);
						}
						break;
					case 37:
						if (!fRepeat)
						{
							PInvoke.SetFocus(WindowUtil.GetSearchBox(this.hwndExplorer));
						}
						break;
					case 38:
						if (!fRepeat)
						{
							this.FocusFolderTree();
						}
						break;
					case 39:
						if (!fRepeat && this.Toolbars.IsTabBarAvailable)
						{
							this.Toolbars.TabBar.FocusBar();
						}
						break;
					case 40:
						if (!fRepeat)
						{
							if (this.Toolbars.IsCommandBarVrtVisible)
							{
								this.ExpandToolbar(Toolbar.CommandBarVertical);
								PInvoke.SendMessage(this.Toolbars.CommandBarVrtHandle, 32771, IntPtr.Zero, IntPtr.Zero);
							}
							else if (this.Toolbars.IsThirdViewBarVisible && Config.Get(Scts.ExtraViewVisibleMode3rd) == 2)
							{
								this.Toolbars.ThirdViewBar.FocusCommandBar();
							}
						}
						break;
					}
					break;
				}
			}
			else if (index != 43)
			{
				switch (index)
				{
				case 74:
					if (!fRepeat)
					{
						this.Toolbars.Toggle(Toolbar.CommandBar1);
					}
					break;
				case 75:
					if (!fRepeat)
					{
						this.Toolbars.Toggle(Toolbar.CommandBar2);
					}
					break;
				case 76:
					if (!fRepeat)
					{
						if (Config.Bool(Scts.AutoHideCommandBarV) && this.Toolbars.IsCommandBarVrtVisible)
						{
							this.VerticalBarShrunken = true;
						}
						this.Toolbars.Toggle(Toolbar.CommandBarVertical);
					}
					break;
				case 77:
				case 78:
				case 79:
					break;
				case 80:
					if (!fRepeat)
					{
						KeyboardShortcutFinder.ShowFinder();
					}
					break;
				case 81:
					if (!fRepeat)
					{
						this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.PerformClickBuiltInItem(BuiltinCommandID.RecentFile));
					}
					break;
				default:
					switch (index)
					{
					case 100:
						if (!fRepeat)
						{
							this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.FocusFilterBox());
							return true;
						}
						return true;
					case 101:
						if (!fRepeat)
						{
							this.MaximizeHorizontally(null);
							return true;
						}
						return true;
					case 102:
						if (!fRepeat)
						{
							this.InvokeCommand(new CommandInfo(BarCommand.GlobalOption, 13, (BarCommandOptions)0));
							return true;
						}
						return true;
					case 103:
					case 104:
					case 105:
					case 106:
					case 112:
					case 113:
					case 119:
					case 120:
					case 121:
					case 122:
					case 123:
					case 124:
					case 125:
					case 126:
					case 127:
					case 128:
					case 129:
					case 130:
					case 131:
					case 132:
					case 133:
					case 134:
					case 135:
					case 136:
					case 137:
					case 160:
					case 161:
					case 162:
					case 163:
						return true;
					case 107:
						if (!fRepeat)
						{
							this.ShrinkHorizontalToolbars(true);
							return true;
						}
						return true;
					case 108:
						if (!fRepeat)
						{
							this.ExpandHorizontalToolbars();
							return true;
						}
						return true;
					case 109:
						if (fRepeat)
						{
							return true;
						}
						if (this.ToolbarsAreShrunken)
						{
							this.ExpandHorizontalToolbars();
							return true;
						}
						this.ShrinkHorizontalToolbars(true);
						return true;
					case 110:
						if (fRepeat)
						{
							return true;
						}
						if (Config.Bool(Scts.BottomTabBarEnabled))
						{
							this.Toolbars.Show(Toolbar.TabBar, true, true);
							return true;
						}
						this.Toolbars.Toggle(Toolbar.TabBar);
						return true;
					case 111:
						if (fRepeat)
						{
							return true;
						}
						if (Config.Bool(Scts.BottomTabBarEnabled))
						{
							this.Toolbars.Toggle(Toolbar.BottomTabBar);
							return true;
						}
						this.Toolbars.Show(Toolbar.BottomTabBar, true, false);
						return true;
					case 114:
						if (!fRepeat && this.Toolbars.IsTabBarVisible)
						{
							this.Toolbars.Show(this.Toolbars.TabBar.IsBottomBar ? Toolbar.TabBar : Toolbar.BottomTabBar, true, false);
							return true;
						}
						return true;
					case 115:
						if (!fRepeat)
						{
							this.ShowCurrentHistoryMenu();
							return true;
						}
						return true;
					case 116:
					{
						if (fRepeat)
						{
							return true;
						}
						CommandInfo commandInfo = new CommandInfo(BarCommand.RestoreTabs);
						using (IEnumerator<TabBarBase> enumerator = this.Toolbars.TabBars.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								TabBarBase tabBarBase = enumerator.Current;
								tabBarBase.InvokeCommand(commandInfo);
								if (-1 != commandInfo.ReturnInt32)
								{
									commandInfo.Int = 1;
								}
							}
							return true;
						}
						break;
					}
					case 117:
						break;
					case 118:
						if (!fRepeat)
						{
							RecentFileManager.Clear();
							return true;
						}
						return true;
					case 138:
						if (!fRepeat)
						{
							this.Toolbars.Toggle(Toolbar.SecondViewBar);
							return true;
						}
						return true;
					case 139:
						if (!fRepeat)
						{
							this.Toolbars.Toggle(Toolbar.ThirdViewBar);
							return true;
						}
						return true;
					case 140:
						if (!fRepeat)
						{
							this.SetFocusTo(FocusableWindow.SecondView);
							return true;
						}
						return true;
					case 141:
						if (!fRepeat)
						{
							this.SetFocusTo(FocusableWindow.ThirdView);
							return true;
						}
						return true;
					case 142:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Second, FileOperationVerb.Copy);
							return true;
						}
						return true;
					case 143:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Third, FileOperationVerb.Copy);
							return true;
						}
						return true;
					case 144:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Default, FileOperationVerb.Copy);
							return true;
						}
						return true;
					case 145:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Second, FileOperationVerb.Move);
							return true;
						}
						return true;
					case 146:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Third, FileOperationVerb.Move);
							return true;
						}
						return true;
					case 147:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Default, FileOperationVerb.Move);
							return true;
						}
						return true;
					case 148:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Second, FileOperationVerb.Link);
							return true;
						}
						return true;
					case 149:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Third, FileOperationVerb.Link);
							return true;
						}
						return true;
					case 150:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Default, FileOperationVerb.Link);
							return true;
						}
						return true;
					case 151:
						if (fRepeat)
						{
							return true;
						}
						if (this.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Scroll))
						{
							this.ViewSyncManager.SynchronizationLevel &= ~ViewSynchronizationLevel.Scroll;
							return true;
						}
						this.ViewSyncManager.SynchronizationLevel |= ViewSynchronizationLevel.Scroll;
						return true;
					case 152:
						if (fRepeat)
						{
							return true;
						}
						if (this.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation))
						{
							this.ViewSyncManager.SynchronizationLevel &= ~ViewSynchronizationLevel.Navigation;
							return true;
						}
						this.ViewSyncManager.SynchronizationLevel |= ViewSynchronizationLevel.Navigation;
						return true;
					case 153:
						if (!fRepeat)
						{
							this.ViewSyncManager.SyncLocation(0);
							return true;
						}
						return true;
					case 154:
						if (!fRepeat)
						{
							this.ViewSyncManager.SyncLocation(2);
							return true;
						}
						return true;
					case 155:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Other, FileOperationVerb.Copy);
							return true;
						}
						return true;
					case 156:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Other, FileOperationVerb.Move);
							return true;
						}
						return true;
					case 157:
						if (!fRepeat)
						{
							this.CopySelectionFromFocusedViewTo(TargetView.Other, FileOperationVerb.Move);
							return true;
						}
						return true;
					case 158:
						this.FocusNextView();
						return true;
					case 159:
						if (fRepeat)
						{
							return true;
						}
						switch (this.GetFocusedTargetView(true))
						{
						case TargetView.Default:
							this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.FocusFilterBox());
							return true;
						case TargetView.Second:
							if (this.Toolbars.IsSecondViewBarTabAvailable)
							{
								this.Toolbars.SecondViewBar.FocusFilterBox();
								return true;
							}
							return true;
						case TargetView.Third:
							if (this.Toolbars.IsThirdViewBarTabAvailable)
							{
								this.Toolbars.ThirdViewBar.FocusFilterBox();
								return true;
							}
							return true;
						default:
							return true;
						}
						break;
					case 164:
						if (!fRepeat)
						{
							this.ViewSyncManager.SyncLocation(1);
							return true;
						}
						return true;
					default:
						return true;
					}
					if (!fRepeat)
					{
						RecentTabManager.Clear();
					}
					break;
				}
			}
			else if (!fRepeat)
			{
				this.SendToTasktray();
			}
			return true;
		}

		bool PerformMenuKey(int key, KeyboardShortcutItem ksi, bool fRepeat)
		{
			int index = ksi.Index;
			return index - 27 <= 3 || index - 175 <= 2 || index - 181 <= 1;
		}

		bool PerformPaneDefaultKey(int key, KeyboardShortcutItem ksi, bool fRepeat)
		{
			NavigationPane navigationPane;
			return this.IsNavigationWindowHasFocus(out navigationPane) && this.OnFolderTreeKeyShortcut(ksi.Index, fRepeat, navigationPane);
		}

		bool PerformFocusDependentDefaultKey(int key, KeyboardShortcutItem ksi, bool fRepeat, out bool fShouldReturnFalse)
		{
			fShouldReturnFalse = false;
			TargetView targetView;
			CustomViewBase focusedView = this.GetFocusedView(out targetView);
			if (targetView == TargetView.None)
			{
				return false;
			}
			if (this.PerformDefaultKeyOnFocusedView(key, ksi, fRepeat, focusedView))
			{
				return true;
			}
			if (targetView != TargetView.Default || this.Toolbars.IsTabBarAvailable)
			{
				return this.PerformDefaultKeyOnFocusedTabBar(key, ksi, fRepeat, targetView, out fShouldReturnFalse);
			}
			int index = ksi.Index;
			if (index <= 106)
			{
				switch (index)
				{
				case 27:
					break;
				case 28:
					if (!fRepeat)
					{
						if (!this.View.IsSubFolderMenuVisible && !this.CommandBarKeyTargetExist)
						{
							this.InvokeCommand(new CommandInfo(BarCommand.ClipboardSelectionNames, TargetView.Default));
						}
						else
						{
							fShouldReturnFalse = true;
						}
					}
					return true;
				case 29:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.ClipboardCurrentPath, TargetView.Default);
					}
					return true;
				case 30:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.ClipboardCurrentName, TargetView.Default);
					}
					return true;
				case 31:
					if (!fRepeat)
					{
						if (!this.View.IsSubFolderMenuVisible && !this.CommandBarKeyTargetExist)
						{
							this.InvokeCommand(BarCommand.ShowHashWindowForSelection, TargetView.Default);
						}
						else
						{
							fShouldReturnFalse = true;
						}
					}
					return true;
				case 32:
					if (!fRepeat)
					{
						if (!this.View.IsSubFolderMenuVisible && !this.CommandBarKeyTargetExist)
						{
							this.InvokeCommand(BarCommand.ClipboardSelectionHashes, TargetView.Default);
						}
						else
						{
							fShouldReturnFalse = true;
						}
					}
					return true;
				case 33:
				case 34:
				case 35:
				case 36:
				case 37:
				case 38:
				case 39:
				case 40:
				case 43:
				case 56:
				case 57:
				case 58:
				case 59:
				case 60:
				case 61:
				case 62:
				case 63:
				case 64:
					return false;
				case 41:
					if (!fRepeat && this.hwndListView == PInvoke.GetFocus() && Config.Get(Scts.SubDirTip) > 0)
					{
						this.View.ShowAndClickSubDirTip();
					}
					return true;
				case 42:
					if (!fRepeat && this.hwndListView == PInvoke.GetFocus())
					{
						this.View.ShowPreviewTipForSelectedItem(true);
					}
					return true;
				case 44:
					if (!fRepeat)
					{
						this.DeleteSelection(false, false, TargetView.Default);
					}
					return true;
				case 45:
					if (!fRepeat)
					{
						this.DeleteSelection(false, true, TargetView.Default);
					}
					return true;
				case 46:
					if (!fRepeat)
					{
						this.InvokeMenuCommand(ExplorerMenuCommand.InvertSelection);
					}
					return true;
				case 47:
					if (!fRepeat)
					{
						this.DeleteSelection(true, false, TargetView.Default);
					}
					return true;
				case 48:
					if (!fRepeat)
					{
						using (ShellItem shellItem = this.View.ShellItem)
						{
							shellItem.SetToClipboard(false, this.hwndExplorer);
						}
					}
					return true;
				case 49:
					if (!fRepeat)
					{
						using (ShellItem shellItem2 = this.View.ShellItem)
						{
							shellItem2.SetToClipboard(true, this.hwndExplorer);
						}
					}
					return true;
				case 50:
					if (!fRepeat)
					{
						using (ShellItem shellItem3 = new ShellItem(this.currentIDL, false))
						{
							if (shellItem3.Available && !shellItem3.IsReadOnly && ShellMethods.ClipboardContainsFileDropList(false, true))
							{
								this.InvokeMenuCommand(ExplorerMenuCommand.PasteShortcut);
							}
							else
							{
								SystemSounds.Beep.Play2();
							}
						}
					}
					return true;
				case 51:
					if (!fRepeat && !MenuUtility.InMenuLoop && !MenuUtility.InMenuMode)
					{
						this.InvokeCommand(BarCommand.CreateNewFolder, TargetView.Default);
					}
					return true;
				case 52:
					if (!fRepeat && !MenuUtility.InMenuLoop && !MenuUtility.InMenuMode)
					{
						this.InvokeCommand(BarCommand.CreateNewTxtFile, TargetView.Default);
					}
					return true;
				case 53:
					if (!fRepeat)
					{
						if (this.View.SelectedItemCount > 0)
						{
							this.InvokeMenuCommand(ExplorerMenuCommand.CreateShortcut);
						}
						else
						{
							SystemSounds.Beep.Play2();
						}
					}
					return true;
				case 54:
					if (!fRepeat)
					{
						if (this.View.SelectedItemCount > 0)
						{
							this.InvokeMenuCommand(ExplorerMenuCommand.CopyToFolder);
						}
						else
						{
							SystemSounds.Beep.Play2();
						}
					}
					return true;
				case 55:
					if (!fRepeat)
					{
						if (this.View.SelectedItemCount > 0)
						{
							this.InvokeMenuCommand(ExplorerMenuCommand.MoveToFolder);
						}
						else
						{
							SystemSounds.Beep.Play2();
						}
					}
					return true;
				case 65:
					if (!fRepeat)
					{
						this.CopyFrom(FileOperationVerb.Copy, null, TargetView.Default);
					}
					return true;
				case 66:
					if (!fRepeat)
					{
						this.CopyFrom(FileOperationVerb.Move, null, TargetView.Default);
					}
					return true;
				case 67:
					if (!fRepeat)
					{
						this.CopyFrom(FileOperationVerb.Link, null, TargetView.Default);
					}
					return true;
				default:
					if (index == 83)
					{
						if (!fRepeat)
						{
							this.InvokeCommand(new CommandInfo(BarCommand.CreateNewFolder, 1, (BarCommandOptions)0));
						}
						return true;
					}
					switch (index)
					{
					case 99:
						if (!fRepeat)
						{
							ShellMethods.PromptRename(this.currentIDL, this.hwndExplorer, StringResources.Dialogs._Dialog[2]);
						}
						return true;
					case 100:
					case 101:
					case 102:
						return false;
					case 103:
						if (this.hwndListView == PInvoke.GetFocus())
						{
							WindowUtil.SendKey(Keys.Left);
						}
						return true;
					case 104:
						if (this.hwndListView == PInvoke.GetFocus())
						{
							WindowUtil.SendKey(Keys.Up);
						}
						return true;
					case 105:
						if (this.hwndListView == PInvoke.GetFocus())
						{
							WindowUtil.SendKey(Keys.Right);
						}
						return true;
					case 106:
						if (this.hwndListView == PInvoke.GetFocus())
						{
							WindowUtil.SendKey(Keys.Down);
						}
						return true;
					default:
						return false;
					}
					break;
				}
			}
			else if (index <= 163)
			{
				switch (index)
				{
				case 124:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.RenameDialogAll, TargetView.Default);
					}
					return true;
				case 125:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.ExtraLargeIcon, TargetView.Default);
					}
					return true;
				case 126:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.LargeIcon, TargetView.Default);
					}
					return true;
				case 127:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.Icon, TargetView.Default);
					}
					return true;
				case 128:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.SmallIcon, TargetView.Default);
					}
					return true;
				case 129:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.List, TargetView.Default);
					}
					return true;
				case 130:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.Details, TargetView.Default);
					}
					return true;
				case 131:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.Tiles, TargetView.Default);
					}
					return true;
				case 132:
					if (!fRepeat)
					{
						this.InvokeCommand(BarCommand.Contents, TargetView.Default);
					}
					return true;
				case 133:
					if (!fRepeat)
					{
						this.View.Sort("System.ItemNameDisplay", 0);
					}
					return true;
				case 134:
					if (!fRepeat)
					{
						this.View.Sort("System.Size", 0);
					}
					return true;
				case 135:
					if (!fRepeat)
					{
						this.View.Sort("System.ItemTypeText", 0);
					}
					return true;
				case 136:
					if (!fRepeat)
					{
						this.View.Sort("System.DateModified", 0);
					}
					return true;
				case 137:
					if (!fRepeat)
					{
						this.View.PasteIntoSelection();
					}
					return true;
				default:
					if (index - 161 > 2)
					{
						return false;
					}
					if (!fRepeat)
					{
						TargetView targetView2 = TargetView.Second;
						if (ksi.Index == 162)
						{
							targetView2 = TargetView.Third;
						}
						else if (ksi.Index == 163)
						{
							targetView2 = this.Toolbars.GetTheOtherView(TargetView.Default);
						}
						if (this.Toolbars.IsExtraViewVisible(targetView2))
						{
							this.InvokeCommand(new CommandInfo(BarCommand.NewTab)
							{
								IDL = this.currentIDL,
								TargetView = targetView2,
								Options = BarCommandOptions.IgnoreModKeys
							});
						}
						else
						{
							this.PendingFoldersExtraView = this.View.ItemIDList.AsArray<ItemIDList>();
							this.Toolbars.ShowExtraView(targetView2, true);
						}
					}
					return true;
				}
			}
			else if (index != 181)
			{
				if (index != 182)
				{
					return false;
				}
				if (!fRepeat)
				{
					this.InvokeCommand(BarCommand.ClipboardCurrentPathUNC, TargetView.Default);
				}
				return true;
			}
			if (!fRepeat)
			{
				if (!this.View.IsSubFolderMenuVisible && !this.CommandBarKeyTargetExist)
				{
					this.InvokeCommand(new CommandInfo((ksi.Index == 27) ? BarCommand.ClipboardSelectionPaths : BarCommand.ClipboardSelectionPathsUNC, TargetView.Default));
				}
				else
				{
					fShouldReturnFalse = true;
				}
			}
			return true;
		}

		bool PerformDefaultKeyOnFocusedView(int key, KeyboardShortcutItem ksi, bool fRepeat, CustomViewBase view)
		{
			if (WindowUtil.EditHasFocus())
			{
				return false;
			}
			switch (ksi.Index)
			{
			case 175:
			case 176:
				if (view != null)
				{
					view.SelectIncrementallyPrevNext(ksi.Index == 175);
				}
				return true;
			case 177:
				if (view != null)
				{
					view.SelectIncrementallyAll();
				}
				return true;
			case 178:
				if (view != null)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.AnalyzeFolder)
					{
						TargetView = view.TargetView
					});
				}
				return true;
			case 179:
				if (view != null)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.EditAttributes)
					{
						TargetView = view.TargetView
					});
				}
				return true;
			case 180:
				if (view != null)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.CreateSymbolicLink)
					{
						TargetView = view.TargetView
					});
				}
				return true;
			default:
				return false;
			}
		}

		bool PerformDefaultKeyOnFocusedTabBar(int key, KeyboardShortcutItem ksi, bool fRepeat, TargetView targetView, out bool fShouldReturnFalse)
		{
			fShouldReturnFalse = false;
			TabBarBase targetTabBar = this.GetTargetTabBar(targetView);
			QTabItem activeTab = targetTabBar.TabManager.ActiveTab;
			if (activeTab == null)
			{
				return true;
			}
			switch (ksi.Index)
			{
			case 0:
				targetTabBar.InvokeCommand(BarCommand.GoBack);
				return true;
			case 1:
				targetTabBar.InvokeCommand(BarCommand.GoForward);
				return true;
			case 2:
				if (!fRepeat)
				{
					targetTabBar.InvokeCommand(BarCommand.GoBackToFirst);
				}
				return true;
			case 3:
				if (!fRepeat)
				{
					targetTabBar.InvokeCommand(BarCommand.GoForwardToLast);
				}
				return true;
			case 4:
				if (!fRepeat)
				{
					targetTabBar.ActivateTab(65536);
				}
				return true;
			case 5:
				if (!fRepeat)
				{
					targetTabBar.ActivateTab(65537);
				}
				return true;
			case 6:
				if (!fRepeat)
				{
					targetTabBar.ActivateTab(65538);
				}
				return true;
			case 7:
				if (!fRepeat)
				{
					targetTabBar.ActivateTab(65539);
				}
				return true;
			case 8:
				if (!fRepeat)
				{
					targetTabBar.InvokeCommand(new CommandInfo(BarCommand.CloseTab, BarCommandArg.Current, (BarCommandOptions)0));
				}
				return true;
			case 9:
				if (!fRepeat)
				{
					targetTabBar.CloseAllButCurrentTab();
				}
				return true;
			case 10:
				if (!fRepeat)
				{
					targetTabBar.CloseLeftRight(true, -1);
				}
				return true;
			case 11:
				if (!fRepeat)
				{
					targetTabBar.CloseLeftRight(false, -1);
				}
				return true;
			case 12:
			case 15:
			case 20:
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
			case 74:
			case 75:
			case 76:
			case 77:
			case 80:
			case 81:
			case 84:
			case 85:
			case 86:
			case 87:
			case 88:
			case 89:
			case 90:
			case 91:
			case 92:
			case 93:
			case 94:
			case 95:
			case 96:
			case 97:
			case 98:
			case 100:
			case 101:
			case 102:
			case 107:
			case 108:
			case 109:
			case 110:
			case 111:
			case 114:
			case 115:
			case 116:
			case 117:
			case 118:
			case 119:
			case 120:
			case 121:
			case 122:
			case 123:
			case 138:
			case 139:
			case 140:
			case 141:
			case 142:
			case 143:
			case 144:
			case 145:
			case 146:
			case 147:
			case 148:
			case 149:
			case 150:
			case 151:
			case 152:
			case 153:
			case 154:
			case 155:
			case 156:
			case 157:
			case 158:
			case 159:
			case 164:
			case 175:
			case 176:
			case 177:
			case 178:
			case 179:
			case 180:
				return false;
			case 13:
				if (!fRepeat)
				{
					targetTabBar.ReopenLastClosedTabSet();
				}
				return true;
			case 14:
				if (!fRepeat)
				{
					targetTabBar.TabManager.Clone(activeTab, null, Config.Bool(Scts.ActivateNewTab), -1);
				}
				return true;
			case 16:
				if (!fRepeat)
				{
					activeTab.Locked = !activeTab.Locked;
				}
				return true;
			case 17:
				if (!fRepeat)
				{
					targetTabBar.ToggleTabLock();
				}
				return true;
			case 18:
				if (!fRepeat)
				{
					targetTabBar.BrowseFolder(null);
				}
				return true;
			case 19:
				if (!fRepeat)
				{
					targetTabBar.CreateGroup(activeTab);
				}
				return true;
			case 21:
				if (!fRepeat)
				{
					targetTabBar.ShowBarMenu();
				}
				return true;
			case 22:
				if (!fRepeat)
				{
					targetTabBar.ShowActiveTabMenu();
				}
				return true;
			case 27:
			case 181:
				if (!fRepeat)
				{
					if (!activeTab.AssociatedView.IsSubFolderMenuVisible && !this.CommandBarKeyTargetExist)
					{
						this.InvokeCommand(new CommandInfo((ksi.Index == 27) ? BarCommand.ClipboardSelectionPaths : BarCommand.ClipboardSelectionPathsUNC, targetView));
					}
					else
					{
						fShouldReturnFalse = true;
					}
				}
				return true;
			case 28:
				if (!fRepeat)
				{
					if (!activeTab.AssociatedView.IsSubFolderMenuVisible && !this.CommandBarKeyTargetExist)
					{
						this.InvokeCommand(new CommandInfo(BarCommand.ClipboardSelectionNames, targetView));
					}
					else
					{
						fShouldReturnFalse = true;
					}
				}
				return true;
			case 29:
				if (!fRepeat)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.ClipboardCurrentPath, targetView));
				}
				return true;
			case 30:
				if (!fRepeat)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.ClipboardCurrentName, targetView));
				}
				return true;
			case 31:
				if (!fRepeat)
				{
					if (!activeTab.AssociatedView.IsSubFolderMenuVisible && !this.CommandBarKeyTargetExist)
					{
						this.InvokeCommand(new CommandInfo(BarCommand.ShowHashWindowForSelection, targetView));
					}
					else
					{
						fShouldReturnFalse = true;
					}
				}
				return true;
			case 32:
				if (!fRepeat)
				{
					if (!activeTab.AssociatedView.IsSubFolderMenuVisible && !this.CommandBarKeyTargetExist)
					{
						this.InvokeCommand(new CommandInfo(BarCommand.ClipboardSelectionHashes, targetView));
					}
					else
					{
						fShouldReturnFalse = true;
					}
				}
				return true;
			case 41:
				if (!fRepeat && activeTab.AssociatedView.ListViewHandle == PInvoke.GetFocus() && Config.Get(Scts.SubDirTip) > 0)
				{
					activeTab.AssociatedView.ShowAndClickSubDirTip();
				}
				return true;
			case 42:
				if (!fRepeat && activeTab.AssociatedView.ListViewHandle == PInvoke.GetFocus())
				{
					activeTab.AssociatedView.ShowPreviewTipForSelectedItem(true);
				}
				return true;
			case 44:
				if (!fRepeat)
				{
					this.DeleteSelection(false, false, targetView);
				}
				return true;
			case 45:
				if (!fRepeat)
				{
					this.DeleteSelection(false, true, targetView);
				}
				return true;
			case 46:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.InvertSelection);
				}
				return true;
			case 47:
				if (!fRepeat)
				{
					targetTabBar.DeleteTab(activeTab, false);
				}
				return true;
			case 48:
				if (!fRepeat)
				{
					targetTabBar.ClipboardTab(activeTab, false);
					return false;
				}
				return false;
			case 49:
				if (!fRepeat)
				{
					targetTabBar.ClipboardTab(activeTab, true);
					return false;
				}
				return false;
			case 50:
				if (!fRepeat)
				{
					using (ShellItem shellItem = new ShellItem(activeTab.AssociatedView.ItemIDList, false))
					{
						if (shellItem.Available && !shellItem.IsReadOnly && ShellMethods.ClipboardContainsFileDropList(false, true))
						{
							activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.PasteShortcut);
						}
						else
						{
							SystemSounds.Beep.Play2();
						}
					}
				}
				return true;
			case 51:
				if (!fRepeat && !MenuUtility.InMenuLoop && !MenuUtility.InMenuMode)
				{
					this.InvokeCommand(BarCommand.CreateNewFolder, targetView);
				}
				return true;
			case 52:
				if (!fRepeat && !MenuUtility.InMenuLoop && !MenuUtility.InMenuMode)
				{
					this.InvokeCommand(BarCommand.CreateNewTxtFile, targetView);
				}
				return true;
			case 53:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.CreateShortcut);
				}
				return true;
			case 54:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.CopyToFolder);
				}
				return true;
			case 55:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.MoveToFolder);
				}
				return true;
			case 56:
				if (!fRepeat)
				{
					targetTabBar.CopyToTab(DragDropEffects.Copy, null);
					return false;
				}
				return false;
			case 57:
				if (!fRepeat)
				{
					targetTabBar.CopyToTab(DragDropEffects.Move, null);
					return false;
				}
				return false;
			case 58:
				if (!fRepeat)
				{
					targetTabBar.CopyToTab(DragDropEffects.Link, null);
					return false;
				}
				return false;
			case 59:
				if (!fRepeat)
				{
					targetTabBar.CopyToNextTab(false, DragDropEffects.Copy);
					return false;
				}
				return false;
			case 60:
				if (!fRepeat)
				{
					targetTabBar.CopyToNextTab(false, DragDropEffects.Move);
					return false;
				}
				return false;
			case 61:
				if (!fRepeat)
				{
					targetTabBar.CopyToNextTab(false, DragDropEffects.Link);
					return false;
				}
				return false;
			case 62:
				if (!fRepeat)
				{
					targetTabBar.CopyToNextTab(true, DragDropEffects.Copy);
					return false;
				}
				return false;
			case 63:
				if (!fRepeat)
				{
					targetTabBar.CopyToNextTab(true, DragDropEffects.Move);
					return false;
				}
				return false;
			case 64:
				if (!fRepeat)
				{
					targetTabBar.CopyToNextTab(true, DragDropEffects.Link);
					return false;
				}
				return false;
			case 65:
				if (!fRepeat)
				{
					this.CopyFrom(FileOperationVerb.Copy, null, targetView);
				}
				return true;
			case 66:
				if (!fRepeat)
				{
					this.CopyFrom(FileOperationVerb.Move, null, targetView);
				}
				return true;
			case 67:
				if (!fRepeat)
				{
					this.CopyFrom(FileOperationVerb.Link, null, targetView);
				}
				return true;
			case 68:
				if (!fRepeat)
				{
					targetTabBar.CopyFrom(Direction.Left, FileOperationVerb.Copy);
					return false;
				}
				return false;
			case 69:
				if (!fRepeat)
				{
					targetTabBar.CopyFrom(Direction.Left, FileOperationVerb.Move);
					return false;
				}
				return false;
			case 70:
				if (!fRepeat)
				{
					targetTabBar.CopyFrom(Direction.Left, FileOperationVerb.Link);
					return false;
				}
				return false;
			case 71:
				if (!fRepeat)
				{
					targetTabBar.CopyFrom(Direction.Right, FileOperationVerb.Copy);
					return false;
				}
				return false;
			case 72:
				if (!fRepeat)
				{
					targetTabBar.CopyFrom(Direction.Right, FileOperationVerb.Move);
					return false;
				}
				return false;
			case 73:
				if (!fRepeat)
				{
					targetTabBar.CopyFrom(Direction.Right, FileOperationVerb.Link);
					return false;
				}
				return false;
			case 78:
				if (!fRepeat)
				{
					this.MergeAll();
					return false;
				}
				return false;
			case 79:
				if (fRepeat)
				{
					return false;
				}
				using (ShellItem shellItem2 = new ShellItem(activeTab.CurrentIDL, false))
				{
					if (shellItem2.IsFileSystem)
					{
						targetTabBar.CreateNewLibrary(activeTab);
						return false;
					}
					SystemSounds.Beep.Play2();
					return false;
				}
				break;
			case 82:
				break;
			case 83:
				if (!fRepeat)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.CreateNewFolder, 1, (BarCommandOptions)0)
					{
						TargetView = targetView
					});
				}
				return true;
			case 99:
				if (!fRepeat)
				{
					ShellMethods.PromptRename(activeTab.CurrentIDL, this.hwndExplorer, StringResources.Dialogs._Dialog[2]);
				}
				return true;
			case 103:
				if (activeTab.AssociatedView.ListViewHandle == PInvoke.GetFocus())
				{
					WindowUtil.SendKey(Keys.Left);
				}
				return true;
			case 104:
				if (activeTab.AssociatedView.ListViewHandle == PInvoke.GetFocus())
				{
					WindowUtil.SendKey(Keys.Up);
				}
				return true;
			case 105:
				if (activeTab.AssociatedView.ListViewHandle == PInvoke.GetFocus())
				{
					WindowUtil.SendKey(Keys.Right);
				}
				return true;
			case 106:
				if (activeTab.AssociatedView.ListViewHandle == PInvoke.GetFocus())
				{
					WindowUtil.SendKey(Keys.Down);
				}
				return true;
			case 112:
				targetTabBar.TabManager.SwapCurrentWithNext(true);
				return false;
			case 113:
				targetTabBar.TabManager.SwapCurrentWithNext(false);
				return false;
			case 124:
				if (!fRepeat)
				{
					this.InvokeCommand(BarCommand.RenameDialogSelection, targetView);
				}
				return true;
			case 125:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.ExtraLargeIcon);
				}
				return true;
			case 126:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.LargeIcon);
				}
				return true;
			case 127:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.Icon);
				}
				return true;
			case 128:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.SmallIcon);
				}
				return true;
			case 129:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.List);
				}
				return true;
			case 130:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.Details);
				}
				return true;
			case 131:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.Tiles);
				}
				return true;
			case 132:
				if (!fRepeat)
				{
					activeTab.AssociatedView.InvokeMenuCommand(ExplorerMenuCommand.Contents);
				}
				return true;
			case 133:
				if (!fRepeat)
				{
					activeTab.AssociatedView.Sort("System.ItemNameDisplay", 0);
				}
				return true;
			case 134:
				if (!fRepeat)
				{
					activeTab.AssociatedView.Sort("System.Size", 0);
				}
				return true;
			case 135:
				if (!fRepeat)
				{
					activeTab.AssociatedView.Sort("System.ItemTypeText", 0);
				}
				return true;
			case 136:
				if (!fRepeat)
				{
					activeTab.AssociatedView.Sort("System.DateModified", 0);
				}
				return true;
			case 137:
				if (!fRepeat)
				{
					activeTab.AssociatedView.PasteIntoSelection();
				}
				return true;
			case 160:
				if (!fRepeat && targetView != TargetView.Default)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.MoveTabToView)
					{
						Int = activeTab.ID,
						TargetView = TargetView.Default
					});
				}
				return true;
			case 161:
				if (!fRepeat && targetView != TargetView.Second)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.MoveTabToView)
					{
						Int = activeTab.ID,
						TargetView = TargetView.Second
					});
				}
				return true;
			case 162:
				if (!fRepeat && targetView != TargetView.Third)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.MoveTabToView)
					{
						Int = activeTab.ID,
						TargetView = TargetView.Third
					});
				}
				return true;
			case 163:
				if (!fRepeat)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.MoveTabToView)
					{
						Int = activeTab.ID,
						TargetView = this.Toolbars.GetTheOtherView(targetView)
					});
				}
				return true;
			case 165:
				if (targetTabBar.TabManager.Count > 0)
				{
					targetTabBar.tabControl.SelectTab(0);
				}
				return true;
			case 166:
				if (targetTabBar.TabManager.Count > 1)
				{
					targetTabBar.tabControl.SelectTab(1);
				}
				return true;
			case 167:
				if (targetTabBar.TabManager.Count > 2)
				{
					targetTabBar.tabControl.SelectTab(2);
				}
				return true;
			case 168:
				if (targetTabBar.TabManager.Count > 3)
				{
					targetTabBar.tabControl.SelectTab(3);
				}
				return true;
			case 169:
				if (targetTabBar.TabManager.Count > 4)
				{
					targetTabBar.tabControl.SelectTab(4);
				}
				return true;
			case 170:
				if (targetTabBar.TabManager.Count > 5)
				{
					targetTabBar.tabControl.SelectTab(5);
				}
				return true;
			case 171:
				if (targetTabBar.TabManager.Count > 6)
				{
					targetTabBar.tabControl.SelectTab(6);
				}
				return true;
			case 172:
				if (targetTabBar.TabManager.Count > 7)
				{
					targetTabBar.tabControl.SelectTab(7);
				}
				return true;
			case 173:
				if (targetTabBar.TabManager.Count > 8)
				{
					targetTabBar.tabControl.SelectTab(8);
				}
				return true;
			case 174:
				if (targetTabBar.TabManager.Count > 9)
				{
					targetTabBar.tabControl.SelectTab(9);
				}
				return true;
			case 182:
				if (!fRepeat)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.ClipboardCurrentPathUNC, targetView));
				}
				return true;
			default:
				return false;
			}
			if (!fRepeat)
			{
				targetTabBar.ActivateLast();
			}
			return false;
		}

		void PerformPluginKey(KeyboardShortcutItem ksi, bool fRepeat)
		{
			Plugin plugin;
			if (this.pluginManager.TryGetPlugin(ksi.PluginID, out plugin))
			{
				try
				{
					if (plugin.PluginInformation.ShortcutKeyActions != null && plugin.PluginInformation.ShortcutKeyActions.Length > ksi.Index)
					{
						plugin.Instance.OnShortcutKeyPressed(ksi.Index);
						this.pluginManager.FireEvent(new PluginEventInfo(PluginEvents.ShortcutKeyPressed, (Keys)(ksi.Value & -1048577), ksi.Index, fRepeat, plugin.Instance));
					}
				}
				catch (Exception ex)
				{
					PluginManager.HandlePluginException(ex, this.hwndExplorer, plugin.PluginInformation.Name, "On shortcut key pressed. Index is " + ksi.Index.ToString());
				}
			}
		}

		void PerformCommandButtonKey(KeyboardShortcutItem ksi, bool fRepeat)
		{
			if (!fRepeat)
			{
				if (ksi.CommandButtonInfo.Type == CommandType.PlugIn)
				{
					this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.PerformClickFromID(ksi.CommandButtonInfo.ID));
					return;
				}
				new CommandInvoker(this, ksi.CommandButtonInfo.TargetView, this.GetFocusedTargetView(false), null).Perform(ksi.CommandButtonInfo, true, PopupMenuCommand.Min, MouseButtons.Left);
			}
		}

		internal static bool HandleF2(IntPtr hwndListView, bool fVistaLayout)
		{
			if (hwndListView != IntPtr.Zero)
			{
				IntPtr intPtr = fVistaLayout ? PInvoke.SendMessage(hwndListView, 4120, IntPtr.Zero, IntPtr.Zero) : PInvoke.GetFocus();
				if (intPtr != IntPtr.Zero)
				{
					if (!fVistaLayout)
					{
						if ("Edit" != PInvoke.GetClassName(intPtr))
						{
							return false;
						}
						if ("SHELLDLL_DefView" != PInvoke.GetClassName(PInvoke.GetWindowLongPtr(PInvoke.GetWindowLongPtr(PInvoke.GetWindowLongPtr(intPtr, GWL.HWNDPARENT), GWL.HWNDPARENT), GWL.HWNDPARENT)))
						{
							return false;
						}
					}
					int num = (int)PInvoke.SendMessage(intPtr, 14, 0, 0);
					if (num > 0)
					{
						IntPtr intPtr2 = PInvoke.ZeroAlloc(num * 2 + 2);
						if (0 < (int)PInvoke.SendMessage(intPtr, 13, (IntPtr)(num + 1), intPtr2))
						{
							string text = Marshal.PtrToStringUni(intPtr2);
							if (text.Length > 2)
							{
								IntPtr lParam = PInvoke.SendMessage(intPtr, 176, IntPtr.Zero, IntPtr.Zero);
								int num2 = MCR.GET_X_LPARAM(lParam);
								int num3 = MCR.GET_Y_LPARAM(lParam);
								int num4 = text.LastIndexOf(".");
								if (num4 == -1)
								{
									if (num2 == 0 && num3 == text.Length)
									{
										num2 = text.Length;
										num3 = text.Length;
									}
									else if (num2 == text.Length && num3 == text.Length)
									{
										num2 = 0;
										num3 = 0;
									}
									else
									{
										num2 = 0;
										num3 = -1;
									}
									PInvoke.SendMessage(intPtr, 177, (IntPtr)num2, (IntPtr)num3);
								}
								else if (num3 - num2 >= 0)
								{
									if (num2 == 0 && num3 == num4)
									{
										num3 = (num2 = num4);
									}
									else if (num2 == num3 && num3 == num4)
									{
										num2 = num4 + 1;
										num3 = text.Length;
									}
									else if (num2 == num4 + 1 && num3 == text.Length)
									{
										num2 = 0;
										num3 = -1;
									}
									else if (num2 == 0 && num3 == text.Length)
									{
										num2 = 0;
										num3 = 0;
									}
									else
									{
										num2 = 0;
										num3 = num4;
									}
									PInvoke.SendMessage(intPtr, 177, (IntPtr)num2, (IntPtr)num3);
								}
							}
						}
						Marshal.FreeCoTaskMem(intPtr2);
						return true;
					}
				}
			}
			return false;
		}

		unsafe bool DispatchKeyToExtraViews(MSG* msg)
		{
			if (!MenuUtility.InMenuLoop && 256 <= msg->message && msg->message <= 265)
			{
				if (this.Toolbars.IsSecondViewBarTabAvailable && this.Toolbars.SecondViewBar.ActiveTab.View.ProcessViewKey(msg))
				{
					return true;
				}
				if (this.Toolbars.IsThirdViewBarTabAvailable && this.Toolbars.ThirdViewBar.ActiveTab.View.ProcessViewKey(msg))
				{
					return true;
				}
			}
			return false;
		}

		bool DispatchCommandKeyToExtraView(Keys keys)
		{
			bool flag = false;
			foreach (CustomViewBase customViewBase in this.Toolbars.ExtraViews)
			{
				if (customViewBase.Filtered)
				{
					customViewBase.InvokeMenuCommand(ExplorerMenuCommand.Refresh1);
					flag = true;
				}
			}
			if (flag)
			{
				return false;
			}
			TargetView targetView;
			CustomViewBase focusedView = this.GetFocusedView(out targetView);
			if (focusedView != null && targetView != TargetView.Default && keys == Keys.F5)
			{
				focusedView.InvokeMenuCommand(ExplorerMenuCommand.Refresh1);
				return true;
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
			using (ShellItem shellItem = new ShellItem(this.GetPIDLFromMouseEvent(e.Message, out flag), true))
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
				else if (!QEnvironment.SingleClickMode)
				{
					this.View.UpdateRecentFileFromSelection();
				}
			}
			return false;
		}

		unsafe void OnViewSingleClick(MSG* msg)
		{
			bool flag;
			using (new ShellItem(this.GetPIDLFromMouseEvent(msg->ToMessage(), out flag), true))
			{
				if (!flag)
				{
					this.View.UpdateRecentFileFromSelection();
				}
			}
		}

		bool OnViewMiddleClick(CustomViewEventArgs e)
		{
			if (e.IsControlPanel)
			{
				return this.OnViewBackgroundClick(EventClick.Middle);
			}
			bool flag;
			using (ShellItem shellItem = new ShellItem(this.GetPIDLFromMouseEvent(e.Message, out flag), true))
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

		bool OnViewEnterKeyDown()
		{
			if (Control.ModifierKeys != Keys.None)
			{
				IList<ItemIDList> selectionItemIDList = this.View.GetSelectionItemIDList(true, (ShellItem si) => si.IsFolder);
				if (selectionItemIDList != null && selectionItemIDList.Count > 0)
				{
					using (ShellItem shellItem = new ShellItem(selectionItemIDList[0], false))
					{
						return this.OnViewItemClick(shellItem, EventClick.Enter);
					}
				}
			}
			this.View.UpdateRecentFileFromSelection();
			return false;
		}

		bool OnViewItemClick(ShellItem shellItem, EventClick click)
		{
			int interactiveValueFromClick = UserEvents.GetInteractiveValueFromClick(click, null, UserEvents.ViewIconMiddleClick, null, UserEvents.ViewIconDoubleClick, UserEvents.ViewEnterKey);
			bool flag = UserEvents.IncludeSelectionForViewItemClick(click);
			if (UserEvents.IsIndexPersistentID(interactiveValueFromClick))
			{
				UserEvents.Fire(interactiveValueFromClick, this, ShellUtils.AggregateIDLs(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null), UserEvents.MakeViewIconEventSource(click), TargetView.Default);
				return true;
			}
			TargetView view = this.makeTargetViewFromConfig(interactiveValueFromClick, TargetView.Default);
			switch (interactiveValueFromClick)
			{
			case 0:
			case 1:
			case 2:
				if (this.Toolbars.IsTabBarVisible)
				{
					this.Toolbars.TabBar.OnViewItemUserEvent(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null, UserEvents.OptionFromConfig(interactiveValueFromClick));
				}
				else if (shellItem.IsFolder)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
				}
				return true;
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			{
				QSecondViewBar qsecondViewBar;
				if (this.Toolbars.TryGetAvailableExtraViewBar(view, out qsecondViewBar))
				{
					qsecondViewBar.OnViewItemUserEvent(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null, UserEvents.OptionFromConfig(interactiveValueFromClick));
				}
				else
				{
					this.PendingFoldersExtraView = ShellUtils.AggregateIDLs(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null);
				}
				this.Toolbars.ShowExtraView(view, true);
				return true;
			}
			case 12:
				if (this.Toolbars.IsTabBarVisible)
				{
					this.Toolbars.TabBar.OnViewItemUserEvent(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null, UserEvents.OptionFromConfig(interactiveValueFromClick));
				}
				else if (shellItem.IsFolder)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.NewWindow, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
				}
				return true;
			case 13:
			case 14:
			{
				bool flag2 = interactiveValueFromClick == 14;
				if (ShellMethods.SetClipboardFileDropPaths(ShellUtils.AggregateIDLs(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null), flag2, this.hwndExplorer))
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
				ShellMethods.ShowProperties(ShellUtils.AggregateIDLs(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null), this.hwndExplorer);
				break;
			case 17:
				ShellMethods.SetStringClipboard(from s in ShellUtils.AggregateIDLs(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null).Select(delegate(ItemIDList idl)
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
				UserEvents.Fire(interactiveValueFromClick, this, ShellUtils.AggregateIDLs(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null), UserEvents.MakeViewFileIconEventSource(click), TargetView.Default);
				return true;
			}
			switch (interactiveValueFromClick)
			{
			case 0:
			case 1:
			{
				bool flag2 = interactiveValueFromClick == 1;
				if (ShellMethods.SetClipboardFileDropPaths(ShellUtils.AggregateIDLs(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null), flag2, this.hwndExplorer))
				{
					FileOperationSound.Play(flag2 ? OperationSound.Cut : OperationSound.Copy, false, false);
				}
				break;
			}
			case 2:
				ShellMethods.ShowProperties(ShellUtils.AggregateIDLs(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null), this.hwndExplorer);
				break;
			case 3:
				ShellMethods.SetStringClipboard(from s in ShellUtils.AggregateIDLs(shellItem, flag ? this.View.GetSelectionItemIDList(true, null) : null).Select(delegate(ItemIDList idl)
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
				UserEvents.Fire(interactiveValueFromClick, this, this.currentIDL, (click == EventClick.Middle) ? EventSource.ViewBackgroundMiddleClick : EventSource.ViewBackgroundDoubleClick, TargetView.Default);
				return true;
			}
			switch (interactiveValueFromClick)
			{
			case 0:
				this.InvokeCommand(BarCommand.GoUpOneLevel, TargetView.Default);
				return true;
			case 1:
				this.BrowseFolder(null, TargetView.Default, false);
				return true;
			case 2:
				using (ShellItem shellItem = this.View.ShellItem)
				{
					this.OpenNewWindow(shellItem);
				}
				return true;
			case 3:
				this.InvokeCommand(new CommandInfo(BarCommand.CloneTab, BarCommandArg.Current, BarCommandOptions.IgnoreModKeys));
				break;
			case 4:
				using (ShellItem shellItem2 = this.View.ShellItem)
				{
					if (shellItem2.HasPath)
					{
						ShellMethods.SetStringClipboard(shellItem2.Path, true);
					}
				}
				return true;
			case 5:
				using (ShellItem shellItem3 = this.View.ShellItem)
				{
					ShellMethods.SetStringClipboard(shellItem3.DisplayName, true);
				}
				return true;
			case 6:
				using (ShellItem shellItem4 = this.View.ShellItem)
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
				this.InvokeCommand(BarCommand.CreateNewFolder, TargetView.Default);
				return true;
			case 12:
				this.InvokeCommand(BarCommand.CreateNewTxtFile, TargetView.Default);
				return true;
			case 13:
				this.InvokeCommand(BarCommand.CopyFromFolder, TargetView.Default);
				return true;
			case 14:
				this.InvokeCommand(BarCommand.MoveFromFolder, TargetView.Default);
				return true;
			case 15:
				this.InvokeCommand(BarCommand.LinkFromFolder, TargetView.Default);
				return true;
			case 16:
				this.InvokeMenuCommand(ExplorerMenuCommand.Paste);
				return true;
			}
			return false;
		}

		void HandleXBUTTON()
		{
			if (!MenuUtility.Visible)
			{
				MouseButtons mouseButtons = Control.MouseButtons;
				Keys modifierKeys = Control.ModifierKeys;
				if (mouseButtons == MouseButtons.XButton1 || mouseButtons == MouseButtons.XButton2)
				{
					bool flag = mouseButtons == MouseButtons.XButton1 ^ Config.Bool(Scts.SwapMouseXButtons);
					if (modifierKeys.HasFlag(Keys.Shift) && !Config.Bool(Scts.ViewXBtnNoNavInAllViewShft))
					{
						BarCommand barCommand = modifierKeys.HasFlag(Keys.Control) ? (flag ? BarCommand.GoBackToFirst : BarCommand.GoForwardToLast) : (flag ? BarCommand.GoBack : BarCommand.GoForward);
						this.InvokeCommand(barCommand, TargetView.Default);
						if (this.Toolbars.IsSecondViewBarTabAvailable)
						{
							this.Toolbars.SecondViewBar.InvokeCommand(barCommand);
						}
						if (this.Toolbars.IsThirdViewBarTabAvailable)
						{
							this.Toolbars.ThirdViewBar.InvokeCommand(barCommand);
							return;
						}
					}
					else
					{
						BarCommand barCommand = (modifierKeys == Keys.Control) ? (flag ? BarCommand.GoBackToFirst : BarCommand.GoForwardToLast) : (flag ? BarCommand.GoBack : BarCommand.GoForward);
						if (this.Toolbars.SecondViewHasFocus)
						{
							this.Toolbars.SecondViewBar.InvokeCommand(barCommand);
							return;
						}
						if (this.Toolbars.ThirdViewHasFocus)
						{
							this.Toolbars.ThirdViewBar.InvokeCommand(barCommand);
							return;
						}
						this.InvokeCommand(barCommand, TargetView.Default);
					}
				}
			}
		}

		TargetView makeTargetViewFromConfig(int config, TargetView defaultView = TargetView.Default)
		{
			TargetView result = defaultView;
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
				result = this.Toolbars.GetTheOtherView(TargetView.Default);
				break;
			}
			return result;
		}

		public unsafe bool HandleMOUSEWHEEL(IntPtr lParam)
		{
			MOUSEHOOKSTRUCTEX* ptr = (MOUSEHOOKSTRUCTEX*)((void*)lParam);
			int num = MCR.HIWORD(ptr->mouseData);
			IntPtr intPtr = PInvoke.WindowFromPoint(new Point(ptr->mhs.pt.x, ptr->mhs.pt.y));
			Control control = Control.FromHandle(intPtr);
			if (control != null)
			{
				DropDownMenuEx dropDownMenuEx = control as DropDownMenuEx;
				if (dropDownMenuEx != null)
				{
					if (dropDownMenuEx.CanScroll)
					{
						PInvoke.SendMessage(intPtr, 522, MCR.MAKELPARAM(0, num), MCR.MAKELPARAM(ptr->mhs.pt.x, ptr->mhs.pt.y));
					}
					return true;
				}
				ToolStripEx toolStripEx = (control as ToolStripEx) ?? (control.Parent as ToolStripEx);
				if (toolStripEx != null)
				{
					if (toolStripEx.NotifyMouseWheel)
					{
						PInvoke.SendMessage(intPtr, 522, MCR.MAKELPARAM(0, num), MCR.MAKELPARAM(ptr->mhs.pt.x, ptr->mhs.pt.y));
						return true;
					}
				}
				else
				{
					SubDirTip subDirTip = control as SubDirTip;
					if (subDirTip != null)
					{
						PInvoke.PostMessage(intPtr, 522, MCR.MAKELPARAM(0, num), MCR.MAKELPARAM(ptr->mhs.pt.x, ptr->mhs.pt.y));
						if (subDirTip.OwnerListViewWindow == IntPtr.Zero)
						{
							return subDirTip.NotifyMouseWheel;
						}
						intPtr = subDirTip.OwnerListViewWindow;
					}
				}
			}
			CustomViewBase customViewBase = null;
			if (intPtr == this.hwndListView)
			{
				customViewBase = this.View;
			}
			else if (this.Toolbars.IsSecondViewBarTabAvailable && this.Toolbars.SecondViewBar.ActiveTab.View.ListViewHandle == intPtr)
			{
				customViewBase = this.Toolbars.SecondViewBar.ActiveTab.View;
			}
			else if (this.Toolbars.IsThirdViewBarTabAvailable && this.Toolbars.ThirdViewBar.ActiveTab.View.ListViewHandle == intPtr)
			{
				customViewBase = this.Toolbars.ThirdViewBar.ActiveTab.View;
			}
			if (customViewBase != null)
			{
				this.ScrollNotified(customViewBase);
				if (PInvoke.HasFocus(intPtr) && Config.Bool(Scts.ViewHorizontalScroll) && Control.ModifierKeys == Keys.Shift)
				{
					customViewBase.Scroll(num < 0, false);
					return true;
				}
			}
			return false;
		}

		unsafe bool HandleWheelWithRight(IntPtr lParam)
		{
			if (Control.MouseButtons == MouseButtons.Right && Config.Bool(Scts.TabWheelWithRightBtn))
			{
				MOUSEHOOKSTRUCTEX* ptr = (MOUSEHOOKSTRUCTEX*)((void*)lParam);
				int num = MCR.HIWORD(ptr->mouseData);
				Point pt = ptr->mhs.pt.ToPoint();
				TabBarBase tabBarBase = null;
				bool flag = false;
				if (this.Toolbars.IsSecondViewBarTabAvailable && this.Toolbars.SecondViewBar.ViewBarBounds.Contains(pt))
				{
					tabBarBase = this.Toolbars.SecondViewBar;
					flag = true;
				}
				else if (this.Toolbars.IsThirdViewBarTabAvailable && this.Toolbars.ThirdViewBar.ViewBarBounds.Contains(pt))
				{
					tabBarBase = this.Toolbars.ThirdViewBar;
					flag = true;
				}
				else if (this.Toolbars.IsTabBarAvailable)
				{
					tabBarBase = this.Toolbars.TabBar;
				}
				if (tabBarBase != null)
				{
					if (flag)
					{
						if (((QSecondViewBar)tabBarBase).ActiveTab.View.MouseRightButtonPressed)
						{
							CustomViewBase.SuppressContextMenu = true;
						}
						PInvoke.ReleaseCapture();
					}
					tabBarBase.OnTabWheel(num < 0);
					this.fSuppressRightButtonUp = true;
					return true;
				}
			}
			return false;
		}

		void OnFolderBandRightClick()
		{
			if (this.contextMenFolderBand == null)
			{
				this.contextMenFolderBand = new ContextMenuStripEx(this.components);
				this.contextMenFolderBand.ImageList = Graphic.ImageList;
				this.contextMenFolderBand.Items.AddRange(MenuUtility.CreateToolbarMenuItems(true, false));
				this.contextMenFolderBand.Opening += this.contextMenFolderBand_Opening;
				this.contextMenFolderBand.ItemClicked += this.contextMenFolderBand_ItemClicked;
			}
			this.contextMenFolderBand.Show(Control.MousePosition);
		}

		bool OnBreadcrumbsClick(MSG msg)
		{
			bool flag = msg.message == 519;
			EventSource source = flag ? EventSource.BreadcrumbsMiddleClick : EventSource.BreadcrumbsClick;
			int num = UserEvents.GetInteractiveValueFrom(flag ? MouseButtons.Middle : MouseButtons.Left, UserEvents.BreadcrumbsClick, UserEvents.BreadcrumbsMiddleClick, null, null, false, false);
			TargetView targetView = this.makeTargetViewFromConfig(num, TargetView.Default);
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
			int num2 = QUIAutomation.HitTestOnBreadcrumbsBar(this.hwndBreadcrumbParent, Control.MousePosition);
			if (num2 == -1 || num2 == -3)
			{
				return false;
			}
			using (ShellItem shellItem = new ShellItem(this.currentIDL, false))
			{
				if (shellItem.Available)
				{
					if (num2 == -2)
					{
						if (shellItem.IsDesktop)
						{
							if (UserEvents.IsIndexPersistentID(num))
							{
								UserEvents.Fire(num, this, shellItem.Path, source, TargetView.Default);
								return true;
							}
							return this.OnBreadcrumbsClickCore(num, targetView, shellItem, num2, true);
						}
					}
					else
					{
						IntPtr intPtr = PInvoke.ILClone(shellItem.PIDL);
						for (int i = 0; i < num2; i++)
						{
							IntPtr parentIDL = ShellMethods.GetParentIDL(intPtr);
							if (intPtr != IntPtr.Zero)
							{
								PInvoke.CoTaskMemFree(intPtr);
							}
							intPtr = parentIDL;
							if (intPtr == IntPtr.Zero)
							{
								break;
							}
						}
						if (intPtr != IntPtr.Zero)
						{
							using (ShellItem shellItem2 = new ShellItem(intPtr, true))
							{
								if (UserEvents.IsIndexPersistentID(num))
								{
									UserEvents.Fire(num, this, shellItem2.Path, source, TargetView.Default);
									return true;
								}
								return this.OnBreadcrumbsClickCore(num, targetView, shellItem2, num2, false);
							}
						}
					}
				}
			}
			return true;
		}

		bool OnBreadcrumbsClickCore(int config, TargetView targetView, ShellItem si, int index, bool fDesktop)
		{
			if (config > 1)
			{
				if (config != 2)
				{
					switch (config)
					{
					case 12:
						this.InvokeCommand(new CommandInfo(BarCommand.NewWindow, si.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
						break;
					case 13:
						this.InvokeCommand(new CommandInfo(BarCommand.ShowProperties, si.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
						break;
					case 14:
						this.InvokeCommand(new CommandInfo(BarCommand.ClipboardPath, si.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
						break;
					}
				}
				else if (fDesktop)
				{
					if (targetView == TargetView.Default)
					{
						return false;
					}
					this.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, si.IDL, BarCommandOptions.IgnoreModKeys, 0, CommandReturnType.None)
					{
						TargetView = targetView
					});
				}
				else
				{
					if (index == 0 && targetView == TargetView.Default)
					{
						return false;
					}
					this.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, si.IDL, BarCommandOptions.IgnoreModKeys, 0, CommandReturnType.None)
					{
						TargetView = targetView
					});
				}
			}
			else
			{
				BarCommandOptions options = ((config == 1) ? BarCommandOptions.NoActivate : ((BarCommandOptions)0)) | BarCommandOptions.IgnoreModKeys;
				this.InvokeCommand(new CommandInfo(BarCommand.NewTab, si.IDL, options, 0, CommandReturnType.None)
				{
					TargetView = targetView
				});
			}
			return true;
		}

		bool OnFolderTreeMouseEvent(MSG msg, NavigationPane navigationPane)
		{
			this.navigationPaneMouseEvent = null;
			bool flag = msg.message == 513 || msg.message == 519;
			bool flag2 = msg.message == 520 || msg.message == 519;
			int num = UserEvents.GetInteractiveValueFrom(flag2 ? MouseButtons.Middle : MouseButtons.Left, UserEvents.NavPaneClick, UserEvents.NavPaneMiddleClick, null, null, false, false);
			TargetView targetView = this.makeTargetViewFromConfig(num, navigationPane.TargetView);
			if (!flag2 && num == 2)
			{
				return false;
			}
			int num2;
			IntPtr intPtr = navigationPane.HitTest(msg.lParam, out num2);
			bool flag3 = (num2 & 16) != 0;
			ShellItem shellItem = null;
			if (intPtr != IntPtr.Zero && !flag3)
			{
				shellItem = navigationPane.GetShellItemFromNode(intPtr);
			}
			using (shellItem)
			{
				if (shellItem != null && shellItem.Available && !shellItem.IsFolder)
				{
					return false;
				}
				if (flag)
				{
					this.navigationPaneMouseEvent = navigationPane;
					if (!flag2)
					{
						navigationPane.DragStartPoint = MCR.GET_POINT_LPARAM(msg.lParam);
						navigationPane.Focus();
					}
					navigationPane.PreviousMouseDownItemHandle = intPtr;
					return !flag3;
				}
				navigationPane.DragStartPoint = Point.Empty;
				if (navigationPane.PreviousMouseDownItemHandle != intPtr)
				{
					navigationPane.PreviousMouseDownItemHandle = IntPtr.Zero;
					return true;
				}
				navigationPane.PreviousMouseDownItemHandle = IntPtr.Zero;
				if (shellItem != null && shellItem.Available)
				{
					if (UserEvents.IsIndexPersistentID(num))
					{
						UserEvents.Fire(num, this, shellItem.Path, flag2 ? EventSource.NavPaneMiddleClick : EventSource.NavPaneClick, TargetView.Default);
						return true;
					}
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
					if (num > 2)
					{
						switch (num)
						{
						case 12:
							this.InvokeCommand(new CommandInfo(BarCommand.NewWindow, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
							{
								TargetView = targetView
							});
							break;
						case 13:
							if (ShellMethods.ClipboardContainsFileDropList(true, true))
							{
								FileOperationSound.Play(OperationSound.Paste, false, false);
								shellItem.PasteInto(OperationLogger.LogSite.Unknown);
							}
							break;
						case 14:
							this.InvokeCommand(new CommandInfo(BarCommand.ShowProperties, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
							break;
						case 15:
							this.InvokeCommand(new CommandInfo(BarCommand.ClipboardPath, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
							break;
						case 16:
							navigationPane.StartRename(intPtr);
							return true;
						}
					}
					else
					{
						BarCommand command = (num == 2) ? BarCommand.OpenInPlace : BarCommand.NewTab;
						BarCommandOptions options = ((num == 1) ? BarCommandOptions.NoActivate : ((BarCommandOptions)0)) | BarCommandOptions.IgnoreModKeys;
						this.InvokeCommand(new CommandInfo(command, shellItem.IDL, options, 0, CommandReturnType.None)
						{
							TargetView = targetView
						});
					}
					if (navigationPane == this.NavigationPane)
					{
						navigationPane.SelectedNode = intPtr;
						navigationPane.Focus();
					}
					return true;
				}
			}
			return false;
		}

		bool OnFolderTreeEnterKeyDown(NavigationPane navigationPane)
		{
			IntPtr selectedNode = navigationPane.SelectedNode;
			using (ShellItem shellItemFromNode = navigationPane.GetShellItemFromNode(selectedNode))
			{
				if (shellItemFromNode.Available)
				{
					int num = UserEvents.GetInteractiveValue(UserEvents.NavPaneEnter);
					if (UserEvents.IsIndexPersistentID(num))
					{
						UserEvents.Fire(num, this, shellItemFromNode.Path, EventSource.NavPaneEnter, TargetView.Default);
						return true;
					}
					TargetView targetView = this.makeTargetViewFromConfig(num, navigationPane.TargetView);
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
					if (num > 2)
					{
						switch (num)
						{
						case 12:
							this.InvokeCommand(new CommandInfo(BarCommand.NewWindow, shellItemFromNode.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
							{
								TargetView = targetView
							});
							break;
						case 13:
							if (ShellMethods.ClipboardContainsFileDropList(true, true))
							{
								FileOperationSound.Play(OperationSound.Paste, false, false);
								shellItemFromNode.PasteInto(OperationLogger.LogSite.Unknown);
							}
							break;
						case 14:
							this.InvokeCommand(new CommandInfo(BarCommand.ShowProperties, shellItemFromNode.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
							break;
						case 15:
							this.InvokeCommand(new CommandInfo(BarCommand.ClipboardPath, shellItemFromNode.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
							navigationPane.SelectedNode = selectedNode;
							break;
						case 16:
							navigationPane.StartRename(selectedNode);
							return true;
						default:
							navigationPane.SelectedNode = selectedNode;
							break;
						}
					}
					else
					{
						BarCommand command = (num == 2) ? BarCommand.OpenInPlace : BarCommand.NewTab;
						BarCommandOptions options = ((num == 1) ? BarCommandOptions.NoActivate : ((BarCommandOptions)0)) | BarCommandOptions.IgnoreModKeys;
						this.InvokeCommand(new CommandInfo(command, shellItemFromNode.IDL, options, 0, CommandReturnType.None)
						{
							TargetView = targetView
						});
					}
					return true;
				}
			}
			return false;
		}

		void OnFolderTreeMouseMove(MSG msg, NavigationPane navigationPane)
		{
			if (this.navigationPaneMouseEvent != null && this.navigationPaneMouseEvent == navigationPane && this.navigationPaneMouseEvent.DragStartPoint != Point.Empty && this.navigationPaneMouseEvent.PreviousMouseDownItemHandle != IntPtr.Zero && DragDropUtils.OutOfSystemDragSize(this.navigationPaneMouseEvent.DragStartPoint, MCR.GET_POINT_LPARAM(msg.lParam), ExplorerManager.WindowScaling))
			{
				ShellMethods.DoDragDrop(this.navigationPaneMouseEvent.GetShellItemFromNode(this.navigationPaneMouseEvent.PreviousMouseDownItemHandle), DragDropEffects.Copy | DragDropEffects.Move | DragDropEffects.Link);
				this.navigationPaneMouseEvent.DragStartPoint = Point.Empty;
				this.navigationPaneMouseEvent.PreviousMouseDownItemHandle = IntPtr.Zero;
				this.navigationPaneMouseEvent = null;
			}
		}

		bool OnFolderTreeKeyShortcut(int keyShortcut, bool fRepeat, NavigationPane navigationPane)
		{
			if (keyShortcut - 27 <= 1 || keyShortcut == 181)
			{
				if (!fRepeat)
				{
					IntPtr selectedNode = navigationPane.SelectedNode;
					if (selectedNode != IntPtr.Zero)
					{
						using (ShellItem shellItemFromNode = navigationPane.GetShellItemFromNode(selectedNode))
						{
							if (shellItemFromNode.Available)
							{
								ShellMethods.SetStringClipboard((keyShortcut == 27) ? shellItemFromNode.Path : ((keyShortcut == 181) ? PathString.GetUniversalName(shellItemFromNode.Path) : shellItemFromNode.DisplayName), true);
							}
						}
					}
				}
				return true;
			}
			return false;
		}

		unsafe bool explorerSubclassProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 <= 296)
			{
				if (msg2 <= 167)
				{
					switch (msg2)
					{
					case 0:
						return false;
					case 1:
					case 2:
					case 4:
						goto IL_910;
					case 3:
						this.View.HidePreviewTip(true);
						this.View.HideSubDirTip(false, false, false);
						goto IL_910;
					case 5:
						this.View.HidePreviewTip(true);
						this.View.HideSubDirTip(false, false, false);
						if (msg.WParam == (IntPtr)2)
						{
							this.ExpandToolbarsOnMaximized();
							goto IL_910;
						}
						goto IL_910;
					case 6:
					{
						if (this.fNowClosing)
						{
							goto IL_910;
						}
						int num = (int)((long)msg.WParam) & 65535;
						if (num > 0)
						{
							this.OnExplorerActivating();
							goto IL_910;
						}
						if (num == 0)
						{
							this.OnExplorerDeactivating(msg);
							goto IL_910;
						}
						goto IL_910;
					}
					default:
						if (msg2 == 70)
						{
							this.OnWindowPosChanging((WINDOWPOS*)((void*)msg.LParam));
							goto IL_910;
						}
						switch (msg2)
						{
						case 161:
						case 164:
						case 167:
							break;
						case 162:
						case 165:
						case 166:
							goto IL_910;
						case 163:
						{
							int num2 = (int)((long)msg.WParam);
							if (num2 != 2)
							{
								switch (num2)
								{
								case 10:
								case 11:
									if (!Config.Bool(Scts.DisableWindowHorizontalMaximize))
									{
										this.MaximizeHorizontally(Screen.FromPoint(MCR.GET_POINT_LPARAM(msg.LParam)));
										goto IL_910;
									}
									goto IL_910;
								case 12:
								case 15:
									if (this.fHorizontalyMaximized)
									{
										this.fHorizontalyMaximized = false;
										PInvoke.SetWindowPos(this.hwndExplorer, IntPtr.Zero, this.rctHorizontalyMaximizing.X, this.rctHorizontalyMaximizing.Y, this.rctHorizontalyMaximizing.Width, this.rctHorizontalyMaximizing.Height, SWP.NOZORDER);
										PInvoke.ShowWindow(this.hwndExplorer, SHOWWINDOW.SHOWMAXIMIZED);
										return true;
									}
									goto IL_910;
								case 13:
								case 14:
									goto IL_910;
								default:
									goto IL_910;
								}
							}
							else
							{
								if (this.fHorizontalyMaximized)
								{
									this.fHorizontalyMaximized = false;
									PInvoke.SetWindowPos(this.hwndExplorer, IntPtr.Zero, this.rctHorizontalyMaximizing.X, this.rctHorizontalyMaximizing.Y, this.rctHorizontalyMaximizing.Width, this.rctHorizontalyMaximizing.Height, SWP.NOZORDER);
									return true;
								}
								goto IL_910;
							}
							break;
						}
						default:
							goto IL_910;
						}
						break;
					}
				}
				else if (msg2 != 171)
				{
					if (msg2 != 274)
					{
						if (msg2 - 295 > 1)
						{
							goto IL_910;
						}
						if (this.View != null && this.View.VistaLayout)
						{
							CustomViewBase.HandleUIStateMessages(ref msg);
							goto IL_910;
						}
						goto IL_910;
					}
					else
					{
						int num3 = (int)((long)msg.WParam) & 65520;
						if (num3 <= 61472)
						{
							if (num3 != 61456)
							{
								if (num3 != 61472)
								{
									goto IL_910;
								}
								this.pluginManager.FireEvent(new PluginEventInfo(PluginEvents.ExplorerStateChanged, ExplorerWindowActions.Minimized));
								if (Config.Bool(Scts.SendWindowToTrayOnMinimize))
								{
									this.SendToTasktray();
									return true;
								}
								goto IL_910;
							}
							else
							{
								if (this.fHorizontalyMaximized)
								{
									this.pntWndDragStartHMaximized = MCR.GET_POINT_LPARAM(msg.LParam);
									goto IL_910;
								}
								goto IL_910;
							}
						}
						else
						{
							if (num3 == 61488)
							{
								if (this.fHorizontalyMaximized)
								{
									if (PInvoke.IsIconic(this.hwndExplorer))
									{
										PInvoke.ShowWindow(this.hwndExplorer, SHOWWINDOW.RESTORE);
									}
									this.fHorizontalyMaximized = false;
									PInvoke.SetWindowPos(this.hwndExplorer, IntPtr.Zero, this.rctHorizontalyMaximizing.X, this.rctHorizontalyMaximizing.Y, this.rctHorizontalyMaximizing.Width, this.rctHorizontalyMaximizing.Height, SWP.NOZORDER);
								}
								this.pluginManager.FireEvent(new PluginEventInfo(PluginEvents.ExplorerStateChanged, ExplorerWindowActions.Maximized));
								goto IL_910;
							}
							if (num3 != 61536)
							{
								if (num3 != 61728)
								{
									goto IL_910;
								}
								this.pluginManager.FireEvent(new PluginEventInfo(PluginEvents.ExplorerStateChanged, ExplorerWindowActions.Restored));
								goto IL_910;
							}
							else
							{
								int num4 = MCR.GET_Y_LPARAM(msg.LParam);
								bool flag = num4 != 0 && num4 != -1;
								int interactiveValue = UserEvents.GetInteractiveValue(flag ? UserEvents.WindowCloseButton : UserEvents.JumpListCommand);
								if (UserEvents.IsIndexPersistentID(interactiveValue))
								{
									UserEvents.Fire(interactiveValue, this, this.hwndExplorer, flag ? EventSource.WindowCloseButton : EventSource.JumpListCommand, TargetView.Default);
									return true;
								}
								switch (interactiveValue)
								{
								case 0:
									this.InvokeCommand(new CommandInfo(BarCommand.CloseTab, BarCommandArg.Current, (BarCommandOptions)0));
									break;
								case 1:
									this.InvokeCommand(BarCommand.CloseWindow, TargetView.Default);
									break;
								case 2:
									this.InvokeCommand(BarCommand.MinimizeToTasktray, TargetView.Default);
									break;
								case 3:
									this.InvokeCommand(new CommandInfo(BarCommand.CloseTab, BarCommandArg.AllButCurrent, (BarCommandOptions)0));
									break;
								}
								return true;
							}
						}
					}
				}
				this.HideTabSwitcher(false);
			}
			else if (msg2 <= 532)
			{
				if (msg2 != 297)
				{
					if (msg2 != 528)
					{
						if (msg2 == 532)
						{
							if (this.fHorizontalyMaximized)
							{
								RECT rect = new RECT(this.rctHorizontalyMaximizing);
								RECT* ptr = (RECT*)((void*)msg.LParam);
								switch ((int)((long)msg.WParam))
								{
								case 1:
								case 4:
								case 7:
									rect.left = ptr->left;
									*ptr = rect;
									msg.Result = (IntPtr)1;
									this.fHorizontalyMaximized = false;
									return true;
								case 2:
								case 5:
								case 8:
									rect.right = ptr->right;
									*ptr = rect;
									msg.Result = (IntPtr)1;
									this.fHorizontalyMaximized = false;
									return true;
								}
							}
						}
					}
					else
					{
						int num2 = (int)((long)msg.WParam) & 65535;
						if (num2 <= 516)
						{
							if (num2 != 513 && num2 != 516)
							{
								goto IL_910;
							}
						}
						else if (num2 != 519 && num2 != 523)
						{
							goto IL_910;
						}
						this.HideTabSwitcher(false);
					}
				}
				else if (this.View != null && this.View.VistaLayout && !Config.Bool(Scts.NoOriginalFocusRectangle))
				{
					msg.Result = (IntPtr)3;
					return true;
				}
			}
			else if (msg2 != 534)
			{
				if (msg2 == 736)
				{
					Rectangle bounds = this.Bounds;
					float num5 = 0f;
					float num6 = 0f;
					if (this.Toolbars.IsSecondViewBarVisible)
					{
						num5 = (float)this.Toolbars.SecondViewBar.BaseBarSize / (float)bounds.Height;
					}
					if (this.Toolbars.IsThirdViewBarVisible)
					{
						num6 = (float)this.Toolbars.ThirdViewBar.BaseBarSize / (float)bounds.Width;
					}
					WindowUtil.SetRedraw(this.ExplorerHandle, false);
					try
					{
						int oldDpi = ExplorerManager.WindowDpi;
						this.Dpi = (ExplorerManager.windowDpi = ((int)((long)msg.WParam) & 65535));
						this.NotifyDpiChange(oldDpi);
						this.explorerWindowSubclass.DefaultWindowProcedure(ref msg);
						this.fFirstDpiChangeNotified = true;
					}
					finally
					{
						WindowUtil.SetRedraw(this.ExplorerHandle, true);
						PInvoke.InvalidateRect(this.ExplorerHandle, IntPtr.Zero, true);
						if (num5 != 0f)
						{
							this.InvokeCommand(new CommandInfo(BarCommand.SetExtraviewSize)
							{
								Ints = new int[]
								{
									QMath.Round(num5 * 100f),
									1,
									1
								}
							});
						}
						if (num6 != 0f)
						{
							this.InvokeCommand(new CommandInfo(BarCommand.SetExtraviewSize)
							{
								Ints = new int[]
								{
									QMath.Round(num6 * 100f),
									0,
									1
								}
							});
						}
					}
					return true;
				}
				if (msg2 == 800)
				{
					if (!this.fNoMoreDWMCOLORIZATIONCOLORCHANGED)
					{
						this.fNoMoreDWMCOLORIZATIONCOLORCHANGED = true;
						ActionDelayer.Add(delegate()
						{
							this.Toolbars.Views.ForEach(delegate(CustomViewBase v)
							{
								if (v != null && v.VistaLayout)
								{
									PInvoke.InvalidateRect(v.ListViewHandle, IntPtr.Zero, true);
								}
							});
							WindowUtil.RedrawNonClientArea(this.ExplorerHandle);
							this.fNoMoreDWMCOLORIZATIONCOLORCHANGED = false;
						}, 1500);
					}
				}
			}
			else if (this.fHorizontalyMaximized)
			{
				RECT* ptr2 = (RECT*)((void*)msg.LParam);
				Point mousePosition = Control.MousePosition;
				int num7 = (int)(48f * ExplorerManager.WindowScaling);
				if (Math.Abs(this.pntWndDragStartHMaximized.X - mousePosition.X) < num7)
				{
					ptr2->left = this.rctHorizontalyMaximized.Left;
					ptr2->right = this.rctHorizontalyMaximized.Right;
					this.rctHorizontalyMaximized.Y = ptr2->top;
					msg.Result = (IntPtr)1;
					return true;
				}
				this.fHorizontalyMaximized = false;
				if (ptr2->left < mousePosition.X && mousePosition.X < ptr2->right && ptr2->Width > 0)
				{
					double num8 = (double)(mousePosition.X - ptr2->left) / (double)ptr2->Width;
					int num9 = (int)((double)mousePosition.X - (double)this.rctHorizontalyMaximizing.Width * num8);
					ptr2->left = num9;
					ptr2->right = num9 + this.rctHorizontalyMaximizing.Width;
				}
				else
				{
					ptr2->left = mousePosition.X - 4;
					ptr2->top = mousePosition.Y - 4;
					ptr2->right = mousePosition.X - 4 + this.rctHorizontalyMaximizing.Width;
					ptr2->bottom = mousePosition.Y - 4 + this.rctHorizontalyMaximizing.Height;
				}
				msg.Result = (IntPtr)1;
				return true;
			}
			IL_910:
			if (msg.Msg == RegisteredMessage.SetModal)
			{
				this.InModal = (msg.WParam != IntPtr.Zero);
				return true;
			}
			if (msg.Msg == RegisteredMessage.GetExplorerManagerWindow)
			{
				msg.Result = base.Handle;
				return true;
			}
			if (msg.Msg == RegisteredMessage.DebugButtonMessage)
			{
				return true;
			}
			bool flag2 = false;
			if (this.ExplorerMessageCaptured != null)
			{
				flag2 = this.ExplorerMessageCaptured(ref msg);
			}
			if (!flag2 && msg.Msg == 16)
			{
				this.OnExplorerClosing();
				msg.LParam = IntPtr.Zero;
			}
			return flag2;
		}

		unsafe bool rebarSubclassProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 != 20)
			{
				if (msg2 == 1035 && !this.fNowClosing)
				{
					REBARBANDINFO* ptr = (REBARBANDINFO*)((void*)msg.LParam);
					if ((ptr->fMask & 1) != 0)
					{
						int bandLayoutFromID = this.GetBandLayoutFromID(ptr->wID);
						if (bandLayoutFromID != -1)
						{
							if ((bandLayoutFromID & 65535) == 0)
							{
								ptr->fStyle |= 1;
							}
							else
							{
								ptr->fStyle &= -2;
							}
						}
						else
						{
							ptr->fStyle &= -2;
						}
					}
				}
			}
			else if (Config.Bool(Scts.RebarBackgroundColor) || Config.Bool(Scts.RebarBackgroundImage) || QEnvironment.LaterThan7)
			{
				bool flag = false;
				Rectangle rectangle = new Rectangle(Point.Empty, PInvoke.GetWindowRect(msg.HWnd).Size);
				using (Graphics graphics = Graphics.FromHdc(msg.WParam))
				{
					Color backColor = Config.Bool(Scts.RebarBackgroundColor) ? Config.RebarBackgroundColor : (QEnvironment.IsWindows8 ? SystemColors.Window : Color.Transparent);
					if (Config.Bool(Scts.RebarBackgroundImage) && Config.Path_RebarImage.Length > 0)
					{
						if (this.toolbarImageHelper == null)
						{
							this.toolbarImageHelper = new ToolbarImageHelper();
						}
						flag = this.toolbarImageHelper.Draw(graphics, rectangle, ref msg, new DefWndProc(this.rebarWindowSubclass.DefaultWindowProcedure), backColor);
					}
				}
				if (!flag && Config.Bool(Scts.RebarBackgroundColor))
				{
					Graphic.FillRectangleRTL(msg.WParam, Config.RebarBackgroundColor, rectangle, QEnvironment.RightToLeft, false);
					flag = true;
				}
				if (!flag && QEnvironment.LaterThan7)
				{
					Graphic.FillRectangleRTL(msg.WParam, ShellColors.Default, rectangle, QEnvironment.RightToLeft, false);
					flag = true;
				}
				if (flag)
				{
					msg.Result = (IntPtr)1;
					return true;
				}
			}
			return false;
		}

		bool shellTabWindowSubclassProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 != 16 && msg2 == 273)
			{
				ExplorerMenuCommand explorerMenuCommand = (ExplorerMenuCommand)((long)msg.WParam) & (ExplorerMenuCommand)65535;
				if (explorerMenuCommand <= ExplorerMenuCommand.Unknown01)
				{
					if (explorerMenuCommand <= ExplorerMenuCommand.ChooseDetails)
					{
						if (explorerMenuCommand - ExplorerMenuCommand.CopyToFolder > 1 && explorerMenuCommand != ExplorerMenuCommand.ChooseDetails)
						{
							goto IL_100;
						}
					}
					else if (explorerMenuCommand != ExplorerMenuCommand.GoUpOneLevel)
					{
						if (explorerMenuCommand != ExplorerMenuCommand.Unknown01)
						{
							goto IL_100;
						}
						if (this.fSuppressFocusing41008)
						{
							this.fSuppressFocusing41008 = false;
							return true;
						}
						goto IL_100;
					}
					else
					{
						if (this.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation))
						{
							this.ViewSyncManager.OnGoingUp();
							goto IL_100;
						}
						goto IL_100;
					}
				}
				else if (explorerMenuCommand <= ExplorerMenuCommand.FolderOptions)
				{
					if (explorerMenuCommand != ExplorerMenuCommand.OSVersion && explorerMenuCommand != ExplorerMenuCommand.FolderOptions)
					{
						goto IL_100;
					}
				}
				else
				{
					if (explorerMenuCommand == ExplorerMenuCommand.ToggleToolbarLock)
					{
						this.SaveCurrentBandLayout();
						goto IL_100;
					}
					if (explorerMenuCommand != ExplorerMenuCommand.Refresh2)
					{
						goto IL_100;
					}
					this.NotifyBrowserRefresh(true);
					goto IL_100;
				}
				this.InModal = true;
				this.shellTabWindowSubclass.DefaultWindowProcedure(ref msg);
				this.InModal = false;
				return true;
			}
			IL_100:
			if (this.View != null && this.View.VistaLayout)
			{
				msg2 = msg.Msg;
				if (msg2 - 295 > 1)
				{
					if (msg2 == 297)
					{
						if (!Config.Bool(Scts.NoOriginalFocusRectangle))
						{
							msg.Result = (IntPtr)3;
							return true;
						}
					}
				}
				else
				{
					CustomViewBase.HandleUIStateMessages(ref msg);
				}
			}
			if (msg.Msg == RegisteredMessage.ShellContextmenuHandler)
			{
				this.OnDynamicVerbInvoked(msg, TargetView.Default);
				return true;
			}
			bool result = false;
			if (this.ShellTabMessageCaptured != null)
			{
				result = this.ShellTabMessageCaptured(ref msg);
			}
			return result;
		}

		bool addressBandRootSubclassProc(ref Message msg)
		{
			if (msg.Msg == 273)
			{
				bool flag = MCR.HIWORD(msg.WParam) != 0;
				int num = MCR.LOWORD(msg.WParam);
				if (!flag && num == 102)
				{
					this.NotifyBrowserRefresh(false);
				}
			}
			return false;
		}

		unsafe bool rebarParentSubclassProc(ref Message msg)
		{
			if (msg.Msg == 78)
			{
				switch (((NMHDR*)((void*)msg.LParam))->code)
				{
				case -839:
					if (this.Toolbars.IsTabBarAvailable && !this.Toolbars.TabBar.IsBottomBar)
					{
						NMREBARCHILDSIZE* ptr = (NMREBARCHILDSIZE*)((void*)msg.LParam);
						if (this.Toolbars.TabBar.BandID == ptr->wID)
						{
							RECT rcBand = ptr->rcBand;
							RECT rcChild = ptr->rcChild;
							if (rcBand.Height > rcChild.Height)
							{
								ptr->rcChild = new RECT
								{
									left = rcChild.left,
									top = rcBand.top + (rcBand.Height - rcChild.Height),
									right = rcChild.right,
									bottom = rcBand.bottom
								};
							}
						}
					}
					break;
				case -836:
					this.SaveCurrentBandLayout();
					if (this.Toolbars.IsTopTabBarVisible)
					{
						this.Toolbars.TabBar.RebarBeginDrag(false);
					}
					break;
				case -835:
					if (this.Toolbars.IsTopTabBarVisible)
					{
						this.Toolbars.TabBar.RebarBeginDrag(true);
					}
					break;
				}
			}
			return false;
		}

		IntPtr GetPIDLFromIndex(int index)
		{
			IShellView shellView = null;
			try
			{
				if (this.shellBrowser.QueryActiveShellView(out shellView) == 0)
				{
					IFolderView folderView = shellView as IFolderView;
					if (folderView != null)
					{
						IntPtr zero = IntPtr.Zero;
						IntPtr zero2 = IntPtr.Zero;
						try
						{
							if (folderView.GetCurFolder(out zero) == 0 && folderView.Item(index, out zero2) == 0)
							{
								return PInvoke.ILCombine(zero, zero2);
							}
						}
						finally
						{
							if (zero != IntPtr.Zero)
							{
								PInvoke.CoTaskMemFree(zero);
							}
							if (zero2 != IntPtr.Zero)
							{
								PInvoke.CoTaskMemFree(zero2);
							}
						}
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
			return IntPtr.Zero;
		}

		IntPtr GetPIDLFromMouseEvent(Message msg, out bool fMargin)
		{
			fMargin = false;
			Point pnt = MCR.GET_POINT_LPARAM(msg.LParam);
			PInvoke.MapWindowPoints(msg.HWnd, IntPtr.Zero, ref pnt, 1);
			QHitTestInfo qhitTestInfo = new QHitTestInfo(msg.HWnd, this.shellBrowser.GetCurrentViewMode(), pnt, false, false, this.View.VistaLayout);
			if (QUIAutomation.HitTestOnView(qhitTestInfo))
			{
				if (qhitTestInfo.index != -1)
				{
					return this.GetPIDLFromIndex(qhitTestInfo.index);
				}
				fMargin = true;
			}
			return IntPtr.Zero;
		}

		void CustomizeListView()
		{
			this.View.OnViewCreated(null);
			this.hwndListView = this.View.ListViewHandle;
		}

		bool ModelessWindowProcessKey()
		{
			if (this.fileRenameDialog != null)
			{
				try
				{
					return this.fileRenameDialog.IsHandleCreated && this.fileRenameDialog.Handle == PInvoke.GetForegroundWindow();
				}
				catch
				{
				}
				return false;
			}
			return false;
		}

		bool IMEWindowProcessKey()
		{
			IntPtr focus = PInvoke.GetFocus();
			if (focus != IntPtr.Zero)
			{
				using (IMEDetector imedetector = new IMEDetector(focus))
				{
					if (imedetector.IsOpen)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		bool TrySetTreeColors(bool fFore, bool fBack)
		{
			if (this.fTreeViewColorPending && this.NavigationPane.Available)
			{
				this.NavigationPane.UpdateColors(fFore, fBack);
				this.fTreeViewColorPending = false;
				this.fTreeViewColorPendingOnStartUp = false;
				return true;
			}
			return false;
		}

		unsafe void DispatchMouseMessage(MSG* msg)
		{
			int message = msg->message;
			switch (message)
			{
			case 512:
			{
				NavigationPane navigationPane = null;
				if (((int)((long)msg->wParam) & 1) != 0 && this.IsNavigationWindow(msg->hwnd, out navigationPane))
				{
					this.OnFolderTreeMouseMove(*msg, navigationPane);
					return;
				}
				CustomViewBase viewFromHwnd = this.GetViewFromHwnd(msg->hwnd);
				if (viewFromHwnd != null && viewFromHwnd.DispatchMouseMessage(msg))
				{
					PInvoke.EatHookedMessage(msg);
					return;
				}
				return;
			}
			case 513:
			case 514:
			case 519:
			case 520:
			{
				if (MenuUtility.InMenuLoop)
				{
					return;
				}
				NavigationPane navigationPane2;
				if (this.IsNavigationWindow(msg->hwnd, out navigationPane2))
				{
					if (this.OnFolderTreeMouseEvent(*msg, navigationPane2))
					{
						PInvoke.EatHookedMessage(msg);
						return;
					}
					return;
				}
				else if ((msg->message == 513 || msg->message == 519) && msg->hwnd == this.hwndBreadcrumbToolbarWindow)
				{
					if (this.OnBreadcrumbsClick(*msg))
					{
						PInvoke.EatHookedMessage(msg);
						return;
					}
					return;
				}
				else if (msg->message == 514 && QEnvironment.SingleClickMode && msg->hwnd == this.hwndListView)
				{
					if (this.View.SuppressMouseUpAfterDoubleClickOnSingleClickMode)
					{
						this.View.SuppressMouseUpAfterDoubleClickOnSingleClickMode = false;
						PInvoke.EatHookedMessage(msg);
						return;
					}
					this.View.StopSelectionChangeTimer();
					if (this.ExplorerManagerEvent != null)
					{
						this.ExplorerManagerEvent(this, new ExplorerManagerEventArgs(ExplorerManagerEventKind.SingleClickOnListView, msg->ToMessage(), null));
					}
					this.OnViewSingleClick(msg);
					return;
				}
				else
				{
					CustomViewBase viewFromHwnd2 = this.GetViewFromHwnd(msg->hwnd);
					if (viewFromHwnd2 != null && viewFromHwnd2.DispatchMouseMessage(msg))
					{
						PInvoke.EatHookedMessage(msg);
						return;
					}
					return;
				}
				break;
			}
			case 515:
			case 516:
			case 517:
			case 522:
			case 523:
			case 524:
				break;
			case 518:
			case 521:
				return;
			default:
				if (message != 673 && message != 675)
				{
					return;
				}
				break;
			}
			CustomViewBase viewFromHwnd3 = this.GetViewFromHwnd(msg->hwnd);
			if (viewFromHwnd3 != null && viewFromHwnd3.DispatchMouseMessage(msg))
			{
				PInvoke.EatHookedMessage(msg);
			}
		}

		public void OnVerbInvoked(IList<ItemIDList> idls, string verb)
		{
			if (verb == "QTTabBar.openInView")
			{
				TargetView theOtherView = this.Toolbars.GetTheOtherView(TargetView.Default);
				if (this.Toolbars.IsExtraViewVisible(theOtherView))
				{
					this.Toolbars.GetExtraViewBar(theOtherView).OnViewItemUserEvent(null, idls, UserEventOption.NewTab);
					return;
				}
				this.PendingFoldersExtraView = idls;
				this.Toolbars.ShowExtraView(theOtherView, true);
				return;
			}
			else
			{
				if (this.Toolbars.IsTabBarAvailable)
				{
					this.Toolbars.TabBar.OnVerbInvoked(idls, verb);
					return;
				}
				if (idls.Count == 1)
				{
					this.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, idls[0], (BarCommandOptions)0, 0, CommandReturnType.None));
					return;
				}
				if (idls.Count > 1)
				{
					this.PendingFoldersDefault = idls;
					this.Toolbars.Show(Config.Bool(Scts.TabBarPriority) ? Toolbar.BottomTabBar : Toolbar.TabBar, true, false);
				}
				return;
			}
		}

		public static bool TryMakeSubFolderTipPath(ref string path, ref byte[] idl, bool fTab, bool fExplicit, out bool fQTG, IntPtr hwndExplorer)
		{
			fQTG = false;
			if (string.IsNullOrEmpty(path) || ShellMethods.IsIDLNullOrEmpty(idl))
			{
				return false;
			}
			if (PathString.IsFloppyDrive(path))
			{
				return true;
			}
			if (PathString.IsGodModesRoot(path))
			{
				return true;
			}
			ShellItem shellItem;
			if (fExplicit || !PathString.IsNetwork(path))
			{
				shellItem = new ShellItem(idl, hwndExplorer, ResolveOption.UI, Config.ResolverLongTimeout, false);
			}
			else
			{
				shellItem = new ShellItem(idl, IntPtr.Zero, ResolveOption.Silent, 200, false);
			}
			if (PathString.IsNetworkServer(path))
			{
				return shellItem.Available;
			}
			using (shellItem)
			{
				if (!shellItem.Available)
				{
					return false;
				}
				if (shellItem.IsLink)
				{
					using (ShellItem shellItem3 = shellItem.ResolveLink(IntPtr.Zero, ResolveOption.Silent, fExplicit ? 3000 : 150))
					{
						if (!shellItem3.Available)
						{
							return false;
						}
						if (shellItem3.IsFolder)
						{
							path = shellItem3.Path;
							idl = shellItem3.IDL;
							if (PathString.IsNetworkServer(path))
							{
								return true;
							}
							if (PathString.IsFloppyDrive(path))
							{
								return false;
							}
							if (PathString.IsNamespace(path) || string.Equals(PathString.GetExtension(path), ".library-ms", StringComparison.OrdinalIgnoreCase))
							{
								return true;
							}
							if (PathString.IsGodModesRoot(path))
							{
								return true;
							}
							goto IL_1C3;
						}
						else
						{
							if (shellItem3.HasPath && string.Equals(PathString.GetExtension(shellItem3.Path), ".QTTabGroup", StringComparison.OrdinalIgnoreCase))
							{
								fQTG = true;
								return true;
							}
							return false;
						}
					}
				}
				if (!shellItem.IsFolder)
				{
					if (!string.IsNullOrEmpty(path) && string.Equals(PathString.GetExtension(path), ".QTTabGroup", StringComparison.OrdinalIgnoreCase))
					{
						fQTG = true;
						return true;
					}
					return false;
				}
				else if (PathString.IsNamespace(path) || string.Equals(PathString.GetExtension(path), ".library-ms", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			IL_1C3:
			if (PathString.IsCompressedFileOrInCompressedFolder(path, true))
			{
				return Config.Bool(Scts.SubDirTipAndMenuForCompressed);
			}
			return fTab || SubDirTip.DirectoryHasSubItems(path, Config.Bool(Scts.SubDirTipMenuIncludeHiddens), Config.Bool(Scts.SubDirTipMenuIncludeSystems), Config.Bool(Scts.SubDirTipMenuIncludeFiles));
		}

		void ScrollNotified(CustomViewBase view)
		{
			view.HideSubDirTip(true, true, false);
			view.HidePreviewTip(true);
		}

		internal void OnSubFolderMenuItemClicked(TipControlEventArgs tce)
		{
			SubFolderTipSource source = tce.Source;
			ItemClickedEventArgs itemClickedEventArgs = (ItemClickedEventArgs)tce.InnerEventArgs;
			TargetView targetView = itemClickedEventArgs.TargetView;
			int num = UserEvents.GetInteractiveValueFrom(itemClickedEventArgs.Button, UserEvents.SubFolderMenuClick, UserEvents.SubFolderMenuMiddleClick, null, null, false, false);
			switch (num)
			{
			case 2:
				if (SubDirTip.SourceIsTabBar(source))
				{
					num = 0;
					if (targetView == TargetView.Default)
					{
						targetView = new ValueSelector(source, new Enum[]
						{
							SubFolderTipSource.TabBar,
							SubFolderTipSource.SecondViewBarMenu,
							SubFolderTipSource.ThirdViewBarMenu
						}).Select<TargetView>(new TargetView[]
						{
							TargetView.Default,
							TargetView.Second,
							TargetView.Third
						});
					}
				}
				else if (SubDirTip.SourceIsCommandBar(source))
				{
					num = 0;
				}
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
				targetView = this.Toolbars.GetTheOtherView(targetView);
				break;
			}
			if (!itemClickedEventArgs.MultipleItemClicked)
			{
				QMenuItem qmenuItem = (QMenuItem)itemClickedEventArgs.ClickedItem;
				if (qmenuItem.Genre == MenuGenre.SubDirTip_QTGRootItem)
				{
					if (num == 17)
					{
						GroupManager.SendToClipboardPaths(itemClickedEventArgs.ClickedItem.Name.AsArray<string>());
						return;
					}
					if (num != 13 && num != 14 && num != 15 && num != 16 && !qmenuItem.InTrashBin)
					{
						BarCommandOptions barCommandOptions = (BarCommandOptions)0;
						if (num == 1 || num == 4 || num == 7 || num == 10)
						{
							barCommandOptions = BarCommandOptions.NoActivate;
						}
						barCommandOptions |= BarCommandOptions.IgnoreModKeys;
						this.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
						{
							TargetView = targetView
						});
						this.InvokeCommand(new CommandInfo(BarCommand.Group, itemClickedEventArgs.ClickedItem.Name, barCommandOptions)
						{
							TargetView = targetView
						});
						return;
					}
					return;
				}
				else if (qmenuItem.Genre == MenuGenre.SubDirTip_QTG)
				{
					if (qmenuItem.InTrashBin && num != 16)
					{
						return;
					}
					BarCommandOptions barCommandOptions2 = BarCommandOptions.IgnoreModKeys;
					switch (num)
					{
					case 1:
					case 4:
					case 7:
					case 10:
						barCommandOptions2 |= BarCommandOptions.NoActivate;
						break;
					case 12:
						targetView = itemClickedEventArgs.TargetView;
						barCommandOptions2 |= BarCommandOptions.Window;
						break;
					case 13:
					case 14:
					{
						bool fCut = num == 14;
						using (ShellItem shellItem = new ShellItem(qmenuItem.IDL, true))
						{
							shellItem.SetToClipboard(fCut, this.hwndExplorer);
						}
						return;
					}
					case 15:
						return;
					case 16:
						ShellMethods.ShowProperties(qmenuItem.IDL, this.hwndExplorer);
						return;
					case 17:
						using (ShellItem shellItem2 = new ShellItem(qmenuItem.IDL, true))
						{
							ShellMethods.SetStringClipboard(shellItem2.Path, true);
						}
						return;
					}
					QGroupOpener.OpenGroupFiles(qmenuItem.Path.AsArray<string>(), this.hwndExplorer, targetView, barCommandOptions2);
					return;
				}
				else
				{
					if (qmenuItem.Target == MenuTarget.Folder)
					{
						if (qmenuItem.InTrashBin && num != 16 && num != 17)
						{
							return;
						}
						switch (num)
						{
						case 0:
						case 3:
						case 6:
						case 9:
							this.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
							{
								TargetView = targetView
							});
							this.InvokeCommand(new CommandInfo(BarCommand.NewTab, qmenuItem.IDL, BarCommandOptions.Activate | BarCommandOptions.IgnoreModKeys, 0, CommandReturnType.None)
							{
								TargetView = targetView
							});
							return;
						case 1:
						case 4:
						case 7:
						case 10:
							this.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
							{
								TargetView = targetView
							});
							this.InvokeCommand(new CommandInfo(BarCommand.NewTab, qmenuItem.IDL, BarCommandOptions.NoActivate | BarCommandOptions.IgnoreModKeys, 0, CommandReturnType.None)
							{
								TargetView = targetView
							});
							return;
						case 2:
						case 5:
						case 8:
						case 11:
							if (num != 2 || !SubDirTip.SourceIsTab(source))
							{
								this.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
								{
									TargetView = targetView
								});
								this.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, qmenuItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
								{
									TargetView = targetView
								});
								return;
							}
							if (this.SubFolderMenuEvents != null)
							{
								this.SubFolderMenuEvents(this, new ExplorerManagerEventArgs(SubFolderTipEventKind.MenuItemClickedOpenInPlace, source)
								{
									IDL = qmenuItem.IDL,
									TargetPath = qmenuItem.TargetPath,
									TipControlEventArgs = tce
								});
								return;
							}
							return;
						case 12:
							this.InvokeCommand(new CommandInfo(BarCommand.NewWindow, qmenuItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
							return;
						case 13:
						case 14:
						{
							bool fCut2 = num == 14;
							using (ShellItem shellItem3 = new ShellItem(qmenuItem.IDL, true))
							{
								shellItem3.SetToClipboard(fCut2, this.hwndExplorer);
								return;
							}
							break;
						}
						case 15:
							break;
						case 16:
							goto IL_49D;
						case 17:
							using (ShellItem shellItem4 = new ShellItem(qmenuItem.IDL, true))
							{
								ShellMethods.SetStringClipboard(shellItem4.Path, true);
								return;
							}
							goto IL_4DD;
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
						IL_49D:
						ShellMethods.ShowProperties(qmenuItem.IDL, this.hwndExplorer);
						return;
					}
					IL_4DD:
					using (ShellItem shellItem6 = new ShellItem(qmenuItem.IDL, true))
					{
						if (!shellItem6.IsDeadLink(this.hwndExplorer, ResolveOption.UI))
						{
							SHELLEXECUTEINFO shellexecuteinfo = default(SHELLEXECUTEINFO);
							shellexecuteinfo.cbSize = Marshal.SizeOf<SHELLEXECUTEINFO>(shellexecuteinfo);
							shellexecuteinfo.nShow = SHOWWINDOW.SHOWNORMAL;
							shellexecuteinfo.fMask = (SEEMASK.IDLIST | SEEMASK.ASYNCOK);
							shellexecuteinfo.lpIDList = shellItem6.PIDL;
							shellexecuteinfo.hwnd = this.hwndExplorer;
							if (!string.IsNullOrEmpty(qmenuItem.Path))
							{
								string text = PathString.MakeDefaultWorkingDirectoryStr(qmenuItem.Path);
								if (text.Length > 0)
								{
									shellexecuteinfo.lpDirectory = Marshal.StringToCoTaskMemUni(text);
								}
							}
							try
							{
								if (PInvoke.ShellExecuteEx(ref shellexecuteinfo))
								{
									RecentFileManager.Add(new string[][]
									{
										new string[]
										{
											qmenuItem.Path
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
						ErrorDialog.Show(ErrorKind.DeadLink, this.hwndExplorer, "'" + qmenuItem.Text + "'", "QTTabBar", shellItem6.TargetPath);
						return;
					}
				}
			}
			this.OnSubFolderMenuMultipleItemClicked(tce, num, targetView);
		}

		void OnSubFolderMenuMultipleItemClicked(TipControlEventArgs tce, int config, TargetView targetView)
		{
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
				if (tce.ExecutedIDLs.Count > 0)
				{
					ExplorerOpener.Perform(tce.ExecutedIDLs.ToItemIDList(), targetView, tce.ExecutedGroups, 0, false, false);
					return;
				}
				if (tce.ExecutedGroups.Count > 0)
				{
					ExplorerOpener.Perform(tce.ExecutedGroups, targetView, 0, 0);
				}
				return;
			case 13:
			case 14:
			{
				List<string> list = new List<string>();
				foreach (byte[] idl in tce.ExecutedIDLs)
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
					ShellMethods.SetClipboardFileDropPaths(list, config == 14, this.hwndExplorer);
				}
				return;
			}
			case 15:
				ShellUtils.PasteInto(tce.ExecutedIDLs.ToItemIDList(), this.hwndExplorer);
				return;
			case 16:
				return;
			case 17:
			{
				string text = string.Empty;
				foreach (byte[] idl2 in tce.ExecutedIDLs)
				{
					using (ShellItem shellItem2 = new ShellItem(idl2, false))
					{
						if (shellItem2.HasPath)
						{
							text = text + shellItem2.Path + "\r\n";
						}
					}
				}
				text += GroupManager.StringFromGroups(tce.ExecutedGroups);
				ShellMethods.SetStringClipboard(text, true);
				return;
			}
			}
			if (tce.ExecutedGroups.Count > 0)
			{
				this.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
				{
					TargetView = targetView
				});
				this.InvokeCommand(new CommandInfo(BarCommand.Group, tce.ExecutedGroups.ToArray<string>(), barCommandOptions)
				{
					TargetView = targetView
				});
			}
			if (tce.ExecutedIDLs.Count > 0)
			{
				this.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
				{
					TargetView = targetView
				});
				this.InvokeCommand(new CommandInfo(BarCommand.NewTabs, tce.ExecutedIDLs, barCommandOptions)
				{
					TargetView = targetView
				});
			}
		}

		void OnSubFolderMenuItemRightClicked(TipControlEventArgs tce)
		{
			ItemRightClickedEventArgs itemRightClickedEventArgs = (ItemRightClickedEventArgs)tce.InnerEventArgs;
			Point pnt = itemRightClickedEventArgs.MakeRightClickedLocation();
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
						PopupMenuCommand popupMenuCommand = ShellMethods.PopUpContextMenu(shellItem, pnt, ref itemRightClickedEventArgs.MessageHandlerObject.ContextMenu2, itemRightClickedEventArgs.MessageHandlerObject.Hwnd, qmenuItem.InTrashBin ? null : SubDirTip.GetContextMenuCommands(TargetView.Default), null);
						if (popupMenuCommand <= PopupMenuCommand.OpenInNewTab2nd)
						{
							if (popupMenuCommand <= PopupMenuCommand.OpenParent)
							{
								if (popupMenuCommand != PopupMenuCommand.OpenInPlace)
								{
									if (popupMenuCommand == PopupMenuCommand.OpenParent)
									{
										using (ShellItem parent = shellItem.Parent)
										{
											this.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
											{
												TargetView = tce.TargetView
											});
											this.InvokeCommand(new CommandInfo(BarCommand.NewTab, parent.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
											{
												TargetView = tce.TargetView
											});
										}
										itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
									}
								}
								else
								{
									this.InvokeCommand(new CommandInfo(BarCommand.FocusListView)
									{
										TargetView = tce.TargetView
									});
									this.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
									{
										TargetView = tce.TargetView
									});
									itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
								}
							}
							else if (popupMenuCommand != PopupMenuCommand.RenameItem)
							{
								if (popupMenuCommand == PopupMenuCommand.OpenInNewTab2nd)
								{
									this.InvokeCommand(new CommandInfo(BarCommand.NewTab, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
									{
										TargetView = TargetView.Second
									});
									itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
								}
							}
							else
							{
								DropDownMenuEx dropDownMenuEx = qmenuItem.Owner as DropDownMenuEx;
								if (dropDownMenuEx != null)
								{
									dropDownMenuEx.RenameItem(qmenuItem);
								}
							}
						}
						else if (popupMenuCommand <= PopupMenuCommand.UserCancel)
						{
							if (popupMenuCommand != PopupMenuCommand.OpenInNewTab3rd)
							{
								if (popupMenuCommand != PopupMenuCommand.UserCancel)
								{
								}
							}
							else
							{
								this.InvokeCommand(new CommandInfo(BarCommand.NewTab, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
								{
									TargetView = TargetView.Third
								});
								itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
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
			if (PopupMenuCommand.ShellContextMenuInvoked == ShellMethods.PopUpContextMenu(tce.ExecutedIDLs, pnt, ref itemRightClickedEventArgs.MessageHandlerObject.ContextMenu2, itemRightClickedEventArgs.MessageHandlerObject.Hwnd))
			{
				itemRightClickedEventArgs.PostProcess = RightClickedPostProcess.CloseAll;
			}
		}

		void OnSubFolderMenuClosed(SubFolderTipSource source)
		{
			if (this.SubFolderMenuEvents != null)
			{
				this.SubFolderMenuEvents(this, new ExplorerManagerEventArgs(SubFolderTipEventKind.MenuClosed, source));
			}
		}

		void OnSubFolderMenuMouseLeaving(SubFolderTipSource source)
		{
			if (this.SubFolderMenuEvents != null)
			{
				this.SubFolderMenuEvents(this, new ExplorerManagerEventArgs(SubFolderTipEventKind.MouseLeaving, source));
			}
		}

		void OnSubFolderMenuMouseWheelEx(SubFolderTipSource source, MouseEventArgs e)
		{
			if (this.SubFolderMenuEvents != null)
			{
				ExplorerManagerEventArgs explorerManagerEventArgs = new ExplorerManagerEventArgs(SubFolderTipEventKind.MouseWheelEx, source);
				explorerManagerEventArgs.MouseEventArgs = e;
				this.SubFolderMenuEvents(this, explorerManagerEventArgs);
			}
		}

		void View_NavigationComplete(object sender, ExplorerBrowserNavigationEventArgs ebne)
		{
			try
			{
				ShellItem shellItem = ebne.ShellItem;
				string url = ebne.URL;
				this.currentIDL = shellItem.IDL;
				if (!this.fFirstNavigationComplete)
				{
					if (ExplorerOpener.IsDirty)
					{
						this.ProcessStartupsFallback();
					}
					try
					{
						if (Config.Bool(Scts.SaveExplorerTopMost) && Config.Bool(Scts.ExplorerTopMost))
						{
							this.InvokeCommand(BarCommand.ToggleTopmost, TargetView.Default);
						}
					}
					catch (Exception ex)
					{
						DebugUtil.AppendToCriticalExceptionLog(ex, null);
					}
				}
				MenuUtility.ExitMenuMode();
				this.CustomizeListView();
				try
				{
					if (this.shellFolderView != null)
					{
						new ComAwareEventInfo(typeof(DShellFolderViewEvents_Event), "SelectionChanged").RemoveEventHandler(this.shellFolderView, new DShellFolderViewEvents_SelectionChangedEventHandler(this, (UIntPtr)ldftn(shellFolderView_SelectionChanged)));
						new ComAwareEventInfo(typeof(DShellFolderViewEvents_Event), "BeginDrag").RemoveEventHandler(this.shellFolderView, new DShellFolderViewEvents_BeginDragEventHandler(this, (UIntPtr)ldftn(shellFolderView_BeginDrag)));
						new ComAwareEventInfo(typeof(DShellFolderViewEvents_Event), "EnumDone").RemoveEventHandler(this.shellFolderView, new DShellFolderViewEvents_EnumDoneEventHandler(this, (UIntPtr)ldftn(shellFolderView_EnumDone)));
						Marshal.FinalReleaseComObject(this.shellFolderView);
						this.shellFolderView = null;
					}
					try
					{
						this.shellFolderView = (this.Explorer.Document as ShellFolderView);
					}
					catch (NotImplementedException)
					{
					}
					if (this.shellFolderView != null)
					{
						new ComAwareEventInfo(typeof(DShellFolderViewEvents_Event), "SelectionChanged").AddEventHandler(this.shellFolderView, new DShellFolderViewEvents_SelectionChangedEventHandler(this, (UIntPtr)ldftn(shellFolderView_SelectionChanged)));
						new ComAwareEventInfo(typeof(DShellFolderViewEvents_Event), "BeginDrag").AddEventHandler(this.shellFolderView, new DShellFolderViewEvents_BeginDragEventHandler(this, (UIntPtr)ldftn(shellFolderView_BeginDrag)));
						new ComAwareEventInfo(typeof(DShellFolderViewEvents_Event), "EnumDone").AddEventHandler(this.shellFolderView, new DShellFolderViewEvents_EnumDoneEventHandler(this, (UIntPtr)ldftn(shellFolderView_EnumDone)));
						if (this.View.VistaLayout && Config.Bool(Scts.AlwaysColumnHeader))
						{
							this.shellFolderView.FolderFlags &= 4269801471U;
						}
					}
				}
				catch (Exception ex2)
				{
					DebugUtil.AppendToCriticalExceptionLog(ex2, null);
				}
				bool flag = false;
				try
				{
					if (this.NavigateComplete != null)
					{
						ExplorerManagerEventArgs explorerManagerEventArgs = new ExplorerManagerEventArgs(url, this.currentIDL);
						this.NavigateComplete(this, explorerManagerEventArgs);
						flag = explorerManagerEventArgs.SuppressUserNavCompEvent;
					}
					if (!this.fNowInitializingInstallation)
					{
						this.pluginManager.FireEvent(new PluginEventInfo(PluginEvents.NavigationComplete, 0, this.currentIDL, url));
					}
				}
				catch (Exception)
				{
				}
				if (this.fFirstNavigationComplete)
				{
					try
					{
						this.NotifyBrowserRefresh(true);
					}
					catch (Exception)
					{
					}
					this.NotifyNavigationToFileRenamer(this.currentIDL, TargetView.Default);
					try
					{
						if (this.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation))
						{
							this.ViewSyncManager.OnNavigationComplete(this.View, shellItem);
						}
					}
					catch (Exception)
					{
					}
					try
					{
						if (Config.Bool(Scts.SaveSettingsAuto) && !this.Initializing)
						{
							SettingSaver.Save();
						}
					}
					catch (Exception)
					{
					}
				}
				try
				{
					if (!this.fFirstNavigationComplete)
					{
						this.SetFocusOnOpening();
					}
				}
				catch (Exception)
				{
				}
				try
				{
					TargetView targetView = ExplorerProcessCaptor.ReadSelectionView();
					if (targetView == TargetView.Invalid || targetView == TargetView.Default)
					{
						string text = ExplorerProcessCaptor.ReadSelection(false);
						if (!string.IsNullOrEmpty(text))
						{
							this.TrySetSelection(new Address(text).AsArray<Address>(), null, true);
						}
					}
				}
				catch (Exception)
				{
				}
				try
				{
					if (!this.Toolbars.IsTabBarAvailable)
					{
						if (!this.fFirstNavigationComplete && (Config.Get(Scts.SaveRecentTabWhen) & 1) != 0)
						{
							RecentTabManager.AddOnOpen(new LogData[]
							{
								new LogData(this.currentIDL)
							}, TargetView.Default);
						}
						else
						{
							RecentTabManager.AddOnNavigation(new LogData(this.currentIDL), TargetView.Default);
						}
					}
				}
				catch (Exception ex3)
				{
					DebugUtil.AppendToCriticalExceptionLog(ex3, null);
				}
				try
				{
					if (this.navPane != null)
					{
						this.fTreeViewColorPending = true;
						this.navPane.InitializeHandle();
					}
					bool flag2 = Config.Bool(Scts.FolderTreeForeColorEnabled);
					bool flag3 = Config.Bool(Scts.FolderTreeBackColorEnabled);
					if ((flag3 || flag2) && !this.TrySetTreeColors(flag2, flag3) && !this.fFirstNavigationComplete)
					{
						this.fTreeViewColorPendingOnStartUp = true;
					}
				}
				catch (Exception ex4)
				{
					DebugUtil.AppendToCriticalExceptionLog(ex4, null);
				}
				if (!this.fFirstNavigationComplete)
				{
					try
					{
						if (Config.Bool(Scts.CheckUpdate))
						{
							UpdateChecker.Check(false, Config.Bool(Scts.CheckUpdateNoBeta));
						}
					}
					catch
					{
					}
				}
				try
				{
					if (!flag && UserEvents.NavigationComplete != 0)
					{
						UserEvents.Fire(UserEvents.NavigationComplete, this, url, EventSource.NavigationComplete, TargetView.Default);
					}
				}
				catch
				{
				}
				if (!this.Toolbars.IsTabBarAvailable)
				{
					this.SyncTabBarAndCommandBars(BuiltinButtonRefreshes.DisableGoUpOneLevel, BuiltinButtonRefreshSource.Default, null);
				}
			}
			finally
			{
				this.fFirstNavigationComplete = true;
				this.PendingTabDefaultView = null;
				this.PendingTabExtraView = null;
				this.PendingModifyTabExtraView2nd = null;
				this.PendingModifyTabExtraView3rd = null;
			}
		}

		void View_NavigationFailed(object sender, ExplorerBrowserNavigationEventArgs e)
		{
			if (this.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation))
			{
				this.ViewSyncManager.OnNavigationFailed(this.View);
			}
			if (this.NavigateError != null)
			{
				this.NavigateError(this, new ExplorerManagerEventArgs(e.URL, null)
				{
					StatusCode = e.StatusCode
				});
			}
			try
			{
				if (UserEvents.NavigationFailed != 0)
				{
					UserEvents.Fire(UserEvents.NavigationFailed, this, e.URL, EventSource.NavigationFailed, TargetView.Default);
				}
			}
			catch
			{
			}
		}

		void shellFolderView_SelectionChanged()
		{
			this.OnSelectionChanged();
		}

		bool shellFolderView_BeginDrag()
		{
			this.View.OnBeginDrag();
			return true;
		}

		void shellFolderView_EnumDone()
		{
			ExplorerManager.StartUpProcessComplete = true;
			if (!this.fFirstDpiChangeNotified)
			{
				this.fFirstDpiChangeNotified = true;
				this.NotifyDpiChange(DpiManager.DefaultDpi);
			}
			if (!this.fFirstEnumDone)
			{
				this.fFirstEnumDone = true;
				try
				{
					if (UserEvents.WindowOpened != 0)
					{
						UserEvents.Fire(UserEvents.WindowOpened, this, this.explorer.LocationURL, EventSource.WindowOpened, TargetView.Default);
					}
				}
				catch
				{
				}
			}
		}

		void Application_EnterThreadModal(object sender, EventArgs e)
		{
			this.InModal = true;
		}

		void Application_LeaveThreadModal(object sender, EventArgs e)
		{
			this.InModal = false;
		}

		void contextMenFolderBand_Opening(object sender, CancelEventArgs e)
		{
			this.contextMenFolderBand.Alpha = Config.MenuOpacity;
			this.OnToolbarMenuOpening(this.contextMenFolderBand.Items);
		}

		void contextMenFolderBand_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			this.OnToolbarMenuItemClicked(e.ClickedItem);
		}

		public void OnToolbarMenuOpening(ToolStripItemCollection items)
		{
			foreach (object obj in items)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				ToolStripMenuItem toolStripMenuItem = toolStripItem as ToolStripMenuItem;
				Toolbar toolbar;
				if (toolStripMenuItem != null && Enum.TryParse<Toolbar>(toolStripMenuItem.Name, out toolbar))
				{
					switch (toolbar)
					{
					case Toolbar.TabBar:
						toolStripMenuItem.CheckState = (this.Toolbars.IsTopTabBarVisible ? CheckState.Indeterminate : CheckState.Unchecked);
						toolStripMenuItem.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[110]);
						break;
					case Toolbar.CommandBar1:
						toolStripMenuItem.Checked = this.Toolbars.IsCommandBar1stVisible;
						toolStripMenuItem.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[74]);
						break;
					case Toolbar.CommandBar2:
						toolStripMenuItem.Checked = this.Toolbars.IsCommandBar2ndVisible;
						toolStripMenuItem.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[75]);
						break;
					case Toolbar.CommandBarVertical:
						toolStripMenuItem.Checked = (this.VerticalBarShrunken || this.Toolbars.IsCommandBarVrtVisible || this.Toolbars.IsVerticalCommandBarEnabledInThirdView);
						toolStripMenuItem.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[76]);
						break;
					case Toolbar.BottomTabBar:
						toolStripMenuItem.CheckState = (this.Toolbars.IsBottomTabBarVisible ? CheckState.Indeterminate : CheckState.Unchecked);
						toolStripMenuItem.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[111]);
						break;
					case Toolbar.SecondViewBar:
						toolStripMenuItem.Checked = this.Toolbars.IsSecondViewBarVisible;
						toolStripMenuItem.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[138]);
						break;
					case Toolbar.ThirdViewBar:
						toolStripMenuItem.Checked = this.Toolbars.IsThirdViewBarVisible;
						toolStripMenuItem.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[139]);
						break;
					}
				}
				else if (toolStripItem.Name == "buttonBarOption")
				{
					toolStripMenuItem.Enabled = this.Toolbars.IsCommandBar1stVisible;
					toolStripMenuItem.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[102]);
				}
			}
		}

		public void OnToolbarMenuItemClicked(ToolStripItem clickedItem)
		{
			ToolStripMenuItem toolStripMenuItem = clickedItem as ToolStripMenuItem;
			Toolbar toolbar;
			if (toolStripMenuItem != null && Enum.TryParse<Toolbar>(toolStripMenuItem.Name, out toolbar))
			{
				if (toolbar == Toolbar.TabBar || toolbar == Toolbar.BottomTabBar)
				{
					Config.Set(Scts.ExtraViewVisibleMode2nd, this.Toolbars.IsSecondViewBarVisible ? 1 : 0);
				}
				switch (toolbar)
				{
				case Toolbar.TabBar:
				case Toolbar.CommandBar1:
				case Toolbar.CommandBar2:
					this.Toolbars.Show(toolbar, !toolStripMenuItem.Checked, true);
					return;
				case Toolbar.CommandBarVertical:
					if (this.VerticalBarShrunken)
					{
						Config.Set(Scts.CommandBar_VerticalEnabled, false);
						Config.Sync();
						this.VerticalBarShrunken = false;
						this.Toolbars.CommandBarVrtHandle = IntPtr.Zero;
						return;
					}
					this.Toolbars.Show(toolbar, !toolStripMenuItem.Checked, false);
					return;
				case Toolbar.MenuBar:
				case Toolbar.StatusBar:
				case Toolbar.ManagementBar:
					break;
				case Toolbar.BottomTabBar:
					this.Toolbars.Show(toolbar, !toolStripMenuItem.Checked, false);
					return;
				case Toolbar.SecondViewBar:
					this.Toolbars.ShowSecondView(!toolStripMenuItem.Checked);
					return;
				case Toolbar.ThirdViewBar:
					this.Toolbars.ShowThirdView(!toolStripMenuItem.Checked);
					return;
				default:
					return;
				}
			}
			else
			{
				if (clickedItem.Name == "optionItem")
				{
					this.OpenOptionDialog(OptionDialogTab.NotSpecified);
					return;
				}
				if (clickedItem.Name == "buttonBarOption")
				{
					this.InvokeCommand(new CommandInfo(BarCommand.GlobalOption, 13, (BarCommandOptions)0));
				}
			}
		}

		public bool InvokeCommand(CommandInfo info)
		{
			if (this.InvokeRequired)
			{
				throw new InvalidOperationException("do not call from other thread than UI");
			}
			CustomViewBase view = this.GetView(info.TargetView);
			bool flag = ExplorerManager.CommandWantView(info);
			if (info.Command > BarCommand.MENUCOMMAND_FIRST)
			{
				if (view != null)
				{
					view.InvokeMenuCommand((ExplorerMenuCommand)info.Command);
				}
				return true;
			}
			switch (info.Command)
			{
			case BarCommand.NavigateTabTo:
			case BarCommand.DuplicateTabByID:
			case BarCommand.LockTabByID:
			case BarCommand.IsTabLocked:
			case BarCommand.CloseTabByID:
			case BarCommand.CloseAllButOneByID:
			case BarCommand.CreateNewGroupFromTab:
			case BarCommand.CreateNewLibraryFromTab:
			case BarCommand.DeleteTab:
			case BarCommand.ClipboardTab:
			case BarCommand.CopyToTab:
			case BarCommand.MoveToTab:
			case BarCommand.CreateLinkInTab:
			case BarCommand.RenameTab:
			case BarCommand.GoBackTab:
			case BarCommand.GoForwardTab:
			case BarCommand.GetTabViewItemCount:
				if (info.Int == -2)
				{
					BarCommand command = info.Command;
					if (command <= BarCommand.CreateNewGroupFromTab)
					{
						if (command != BarCommand.NavigateTabTo)
						{
							if (command == BarCommand.CloseTabByID)
							{
								this.InvokeCommand(BarCommand.CloseWindow, TargetView.Default);
								return true;
							}
							if (command != BarCommand.CreateNewGroupFromTab)
							{
								return true;
							}
							using (ShellItem shellItem = this.View.ShellItem)
							{
								info.ReturnString = NewGroupOrLibraryForm.Create(info.Str ?? shellItem.DisplayName, new List<byte[]>
								{
									this.currentIDL
								});
								return true;
							}
							goto IL_1217;
						}
						else
						{
							using (ShellItem shellItem2 = new ShellItem(info.IDL, false))
							{
								if (shellItem2.Available)
								{
									this.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem2.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
									info.ReturnBoolean = true;
								}
								return true;
							}
						}
					}
					else if (command <= BarCommand.RenameTab)
					{
						if (command == BarCommand.CreateNewLibraryFromTab)
						{
							goto IL_1217;
						}
						if (command != BarCommand.RenameTab)
						{
							return true;
						}
						goto IL_12CF;
					}
					else if (command != BarCommand.GoBackTab)
					{
						if (command != BarCommand.GoForwardTab)
						{
							return true;
						}
						this.InvokeCommand(BarCommand.GoForward, TargetView.Default);
						info.ReturnBoolean = true;
						return true;
					}
					this.InvokeCommand(BarCommand.GoBack, TargetView.Default);
					info.ReturnBoolean = true;
					return true;
					IL_1217:
					string text = info.Str;
					using (ShellItem shellItem3 = this.View.ShellItem)
					{
						if (!shellItem3.IsFileSystem)
						{
							SystemSounds.Beep.Play2();
							return true;
						}
						if (string.IsNullOrEmpty(text))
						{
							text = shellItem3.DisplayName;
						}
					}
					text = PathString.SanitizeNameString(PathString.LimitLength(text, 255));
					if (text.Length <= 0)
					{
						return true;
					}
					List<byte[]> idls = new List<byte[]>
					{
						this.currentIDL
					};
					using (Library library = new Library(text, FileMode.CreateNew))
					{
						library.Add(idls);
						info.ReturnString = library.Name;
						return true;
					}
					IL_12CF:
					ShellMethods.PromptRename(this.currentIDL, this.hwndExplorer, StringResources.Dialogs._Dialog[2]);
					return true;
				}
				if (info.Int == -1)
				{
					if (view != null)
					{
						info.TargetView = view.TargetView;
						goto IL_2BF5;
					}
					return true;
				}
				else
				{
					bool flag2 = false;
					Func<QTabItem, bool> __9__10;
					foreach (TabBarBase tabBarBase in this.Toolbars.TabBars)
					{
						IEnumerable<QTabItem> items = tabBarBase.TabManager.Items;
						Func<QTabItem, bool> predicate;
						if ((predicate = __9__10) == null)
						{
							predicate = (__9__10 = ((QTabItem t) => t.ID == info.Int));
						}
						if (items.FirstOrDefault(predicate) != null)
						{
							flag2 = true;
							info.TargetView = tabBarBase.TargetView;
							break;
						}
					}
					if (flag2)
					{
						goto IL_2BF5;
					}
					if (info.Scripting)
					{
						throw new InvalidOperationException("The tab was not found in any tabbar.");
					}
					return true;
				}
				break;
			case BarCommand.BrowseFolder:
				info.ReturnInt32 = this.BrowseFolder(info.IDL, info.TargetView, info.Options.HasFlag(BarCommandOptions.NoActivate));
				return true;
			case BarCommand.ActivateTabByID:
			{
				Func<QTabItem, bool> __9__8;
				foreach (TabBarBase tabBarBase2 in this.Toolbars.TabBars)
				{
					IEnumerable<QTabItem> items2 = tabBarBase2.TabManager.Items;
					Func<QTabItem, bool> predicate2;
					if ((predicate2 = __9__8) == null)
					{
						predicate2 = (__9__8 = ((QTabItem t) => t.ID == info.Int));
					}
					QTabItem qtabItem = items2.FirstOrDefault(predicate2);
					if (qtabItem != null)
					{
						qtabItem.Activate();
						info.ReturnInt32 = qtabItem.ID;
						return true;
					}
				}
				return true;
			}
			case BarCommand.ActivateTab:
			case BarCommand.ActivateRecentTab:
			case BarCommand.SwapTab:
			case BarCommand.CloneTab:
			case BarCommand.ToggleLockTabByID:
			case BarCommand.ToggleLockTab:
			case BarCommand.CloseTab:
			case BarCommand.CloseAllButOne:
			case BarCommand.CloseWindow:
			case BarCommand.UndoClose:
			case BarCommand.RestoreTabs:
			case BarCommand.ReorderTabs:
			case BarCommand.GoUpOneLevel:
			case BarCommand.Group:
			case BarCommand.ReplaceByGroup:
			case BarCommand.DeleteCurrentTab:
			case BarCommand.WriteText:
			case BarCommand.MergeAllWindows:
			case BarCommand.ToggleTabBarUpDown:
			case BarCommand.ClipboardPathUNC:
			case BarCommand.ShowMenuForTab:
			case BarCommand.GetModifierKeys:
			case BarCommand.CopyFromFolder:
			case BarCommand.MoveFromFolder:
			case BarCommand.LinkFromFolder:
			case BarCommand.CopyFolderSkelton:
			case BarCommand.FileOperation:
			case BarCommand.EmptyRecycleBin:
			case BarCommand.GetActiveTab:
			case BarCommand.GetSelectionInDekstop:
			case BarCommand.SetSelectionInDesktop:
			case BarCommand.Evaluate:
			case BarCommand.EvaluateAll:
			case BarCommand.EvaluateByModifierKeys:
			case BarCommand.Condition:
			case BarCommand.Negative:
			case BarCommand.Equals:
			case BarCommand.LargerThan:
			case BarCommand.LargetOrEqual:
			case BarCommand.NotifyDoubleClick:
			case BarCommand.DoNothing:
				goto IL_2BF5;
			case BarCommand.OpenSearchFolder:
				using (ShellItem shellItem4 = new ShellItem(COMGUIDS.FOLDERID_SearchHome))
				{
					if (shellItem4.Available)
					{
						CommandInfo commandInfo = new CommandInfo(info.Options.HasFlag(BarCommandOptions.Window) ? BarCommand.NewWindow : BarCommand.NewTab, shellItem4.IDL, (BarCommandOptions)0, 0, CommandReturnType.None);
						commandInfo.TargetView = info.TargetView;
						bool result = this.InvokeCommand(commandInfo);
						info.ReturnInt32 = commandInfo.ReturnInt32;
						return result;
					}
					goto IL_2BF5;
				}
				break;
			case BarCommand.CreateNewGroup:
				if (info.Int == 65540)
				{
					TabBarBase focusedTabBar = this.GetFocusedTabBar();
					if (focusedTabBar == null)
					{
						NewGroupOrLibraryForm.Create(this.Explorer.LocationName, this.currentIDL.AsArray<byte[]>());
					}
					else
					{
						NewGroupOrLibraryForm.Create(focusedTabBar.TabManager.ActiveTab.Text, focusedTabBar.TabManager.ActiveTab, null);
					}
				}
				else if (info.Int == 65541)
				{
					NewGroupOrLibraryForm.Create("New group", null, this.Toolbars.TabBars.SelectMany((TabBarBase tb) => tb.TabManager.Items));
				}
				else
				{
					info.ReturnString = NewGroupOrLibraryForm.CreateNew(this.hwndExplorer);
				}
				return true;
			case BarCommand.CreateNewGroupFromPath:
				if (CommandInvoker.InvokeNeutral(info, this.hwndExplorer))
				{
					return true;
				}
				goto IL_2BF5;
			case BarCommand.CreateNewLibraryFromPath:
				if (info.IDLs != null && info.IDLs.Count > 0)
				{
					string text2 = info.Str;
					if (string.IsNullOrWhiteSpace(text2))
					{
						using (NewGroupOrLibraryForm newGroupOrLibraryForm = NewGroupOrLibraryForm.CreateNewLibraryForm(string.Empty, false))
						{
							if (DialogResult.OK == newGroupOrLibraryForm.ShowDialog())
							{
								text2 = newGroupOrLibraryForm.LibraryName;
								goto IL_1961;
							}
							return true;
						}
					}
					text2 = PathString.SanitizeNameString(PathString.LimitLength(text2, 255));
					IL_1961:
					if (!string.IsNullOrWhiteSpace(text2))
					{
						List<byte[]> list = new List<byte[]>();
						foreach (byte[] array in info.IDLs)
						{
							using (ShellItem shellItem5 = new ShellItem(array, true))
							{
								if (shellItem5.IsFileSystem)
								{
									list.Add(array);
								}
							}
						}
						if (list.Count > 0)
						{
							using (Library library2 = new Library(text2, info.Bool ? FileMode.Append : FileMode.CreateNew))
							{
								library2.Add(list);
								info.ReturnString = library2.Name;
							}
						}
					}
				}
				return true;
			case BarCommand.CreateNewApplicationLauncher:
			case BarCommand.GetApplicationLauncher:
			case BarCommand.DeleteApplicationLauncher:
			case BarCommand.ClipboardPath:
			case BarCommand.ClipboardName:
			case BarCommand.SetFolderOptions:
			case BarCommand.GetFolderOptions:
			case BarCommand.ShowKeyFinder:
			case BarCommand.Alert:
			case BarCommand.MessageBox:
			case BarCommand.InputBox:
			case BarCommand.PlaySound:
			case BarCommand.RefreshIconCache:
			case BarCommand.RefreshFolderSettings:
			case BarCommand.DeleteMRU:
			case BarCommand.RenameItem:
			case BarCommand.OpenFileDialog:
			case BarCommand.SaveFileDialog:
			case BarCommand.FolderBrowserDialog:
			case BarCommand.RenameMultiple:
			case BarCommand.Export:
			case BarCommand.ShowMessageForm:
			case BarCommand.GetClipboardString:
			case BarCommand.SetClipboardString:
				CommandInvoker.InvokeNeutral(info, this.hwndExplorer);
				return true;
			case BarCommand.LaunchApplication:
				try
				{
					if (!string.IsNullOrEmpty(info.Str) && view != null)
					{
						AppLauncher.Execute(info.Str, this.hwndExplorer, new TokenReplacer(new Func<IList<ShellItem>>(view.GetSelection), new Func<IntPtr>(view.GetCurrentFolder)));
					}
				}
				catch
				{
				}
				return true;
			case BarCommand.LaunchApplicationByMia:
				try
				{
					if (view != null)
					{
						TokenReplacer tokenReplacer = new TokenReplacer(new Func<IList<ShellItem>>(view.GetSelection), new Func<IntPtr>(view.GetCurrentFolder));
						if (info.Mia != null)
						{
							AppLauncher.Execute(info.Mia, this.hwndExplorer, tokenReplacer);
						}
						else if (info.Strs != null && info.Strs.Length == 3)
						{
							AppLauncher.Execute(new MenuItemArguments(info.Strs[0], info.Strs[1], info.Strs[2], 0, MenuGenre.None), this.hwndExplorer, tokenReplacer);
						}
					}
				}
				catch (Exception)
				{
				}
				return true;
			case BarCommand.LaunchApplicationByIDL:
				try
				{
					if (!ShellMethods.IsIDLNullOrEmpty(info.IDL))
					{
						string text3 = null;
						string text4 = null;
						if (info.Strs != null)
						{
							if (info.Strs.Length != 0)
							{
								text3 = info.Strs[0];
							}
							if (info.Strs.Length > 1)
							{
								text4 = PathString.Unquote(info.Strs[1]);
							}
						}
						using (ShellItem shellItem6 = new ShellItem(info.IDL, false))
						{
							if (AppLauncher.Execute(shellItem6, this.hwndExplorer, text3, text4, info.Str, (SHOWWINDOW)info.Int) && shellItem6.HasPath)
							{
								RecentFileManager.Add(new string[]
								{
									shellItem6.Path,
									text3.Ensure(),
									text4.Ensure(),
									string.Empty,
									DateTime.Now.Ticks.ToString()
								}.AsList<string[]>());
							}
						}
					}
				}
				catch (Exception)
				{
				}
				return true;
			case BarCommand.DeleteSelectedFiles:
				this.DeleteSelection(false, info.Bool || info.Options.HasFlag(BarCommandOptions.Nuke), info.TargetView);
				return true;
			case BarCommand.SetTopmost:
				this.SetTopMost(!info.Bool);
				this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
				{
					cco.RefreshBarState((!info.Bool) ? BuiltinButtonRefreshes.Topmost : ((BuiltinButtonRefreshes)0), BuiltinButtonRefreshes.Topmost, BuiltinButtonRefreshSource.All);
				});
				return true;
			case BarCommand.ToggleTopmost:
			{
				bool fTop = this.ToggleTopMost();
				this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
				{
					cco.RefreshBarState(fTop ? BuiltinButtonRefreshes.Topmost : ((BuiltinButtonRefreshes)0), BuiltinButtonRefreshes.Topmost, BuiltinButtonRefreshSource.All);
				});
				info.ReturnBoolean = fTop;
				return true;
			}
			case BarCommand.IsTopmost:
				info.ReturnBoolean = this.IsTopMost;
				return true;
			case BarCommand.MinimizeToTasktray:
				if (info.Bool)
				{
					this.RestoreFromTray();
				}
				else
				{
					this.SendToTasktray();
				}
				return true;
			case BarCommand.RestoreFromTasktray:
				this.RestoreFromTray();
				return true;
			case BarCommand.IsWindowInTasktray:
				info.ReturnBoolean = this.IsInTray();
				return true;
			case BarCommand.MaximizeHorizontaly:
				this.MaximizeHorizontally(null);
				return true;
			case BarCommand.Maximize:
				if (this.IsInTray())
				{
					this.RestoreFromTray();
				}
				this.ShowWindow(SHOWWINDOW.SHOWMAXIMIZED);
				return true;
			case BarCommand.Minimize:
				if (!this.IsInTray())
				{
					this.ShowWindow(SHOWWINDOW.MINIMIZE);
				}
				return true;
			case BarCommand.WindowState:
				info.ReturnInt32 = (int)this.WindowState;
				return true;
			case BarCommand.Restore:
				if (this.IsInTray())
				{
					this.RestoreFromTray();
				}
				this.ShowWindow(SHOWWINDOW.RESTORE);
				return true;
			case BarCommand.Transparency:
				this.SetWindowTransparency(info.Int >= 0);
				return true;
			case BarCommand.TransparencyTo:
			{
				byte alpha = WindowUtil.SetTransparency(this.hwndExplorer, (byte)info.Int);
				this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
				{
					BandObject bandObject = cco as BandObject;
					if (bandObject != null)
					{
						PInvoke.SendMessage(bandObject.Handle, 32770, (IntPtr)((int)alpha), IntPtr.Zero);
					}
				});
				return true;
			}
			case BarCommand.SetFocusTo:
				if (Enum.IsDefined(typeof(FocusableWindow), info.Int))
				{
					this.SetFocusTo((FocusableWindow)info.Int);
				}
				return true;
			case BarCommand.FocusListView:
				this.FocusListView(info.TargetView);
				return true;
			case BarCommand.SetExtraviewSize:
				if (info.Ints != null && info.Ints.Length > 2)
				{
					int num = info.Ints[0];
					bool flag3 = info.Ints[1] == 0;
					bool flag4 = info.Ints[2] == 0;
					QSecondViewBar qsecondViewBar = flag3 ? (this.Toolbars.IsThirdViewBarVisible ? this.Toolbars.ThirdViewBar : null) : (this.Toolbars.IsSecondViewBarVisible ? this.Toolbars.SecondViewBar : null);
					if (qsecondViewBar != null)
					{
						int val = num;
						if (!flag4)
						{
							val = QMath.Round(flag3 ? ((float)(this.Bounds.Width * num) / 100f) : ((float)(this.Bounds.Height * num) / 100f));
						}
						qsecondViewBar.BaseBarSize = (int)Math.Min((float)Math.Max(64, val), (float)(flag3 ? this.Bounds.Width : this.Bounds.Height) * 0.7f);
					}
				}
				return true;
			case BarCommand.GetSystemDpi:
				info.ReturnInt32 = DpiManager.DefaultDpi;
				return true;
			case BarCommand.GetWindowDpi:
				if (info.Object != null && info.Object is IntPtr)
				{
					ExplorerManager explorerManager = InstanceManager.ExplorerManagerFromHandle((IntPtr)info.Object);
					if (explorerManager != null)
					{
						info.ReturnInt32 = explorerManager.Dpi;
					}
				}
				else
				{
					info.ReturnInt32 = this.Dpi;
				}
				return true;
			case BarCommand.GetDpiFromPoint:
				if (info.Ints != null && info.Ints.Length > 1)
				{
					info.ReturnInt32 = DpiManager.GetDpiFromPoint(new Point(info.Ints[0], info.Ints[1]));
				}
				return true;
			case BarCommand.GetWindowText:
				info.ReturnString = this.explorer.LocationName;
				return true;
			case BarCommand.GetCurrentPath:
				if (view != null)
				{
					using (ShellItem shellItem7 = view.ShellItem)
					{
						info.ReturnString = shellItem7.Path;
					}
				}
				return true;
			case BarCommand.GetTabText:
			case BarCommand.GetTabPath:
			{
				if (info.Int == -2)
				{
					using (ShellItem shellItem8 = this.View.ShellItem)
					{
						info.ReturnString = ((info.Command == BarCommand.GetTabText) ? shellItem8.DisplayName : shellItem8.Path);
						return true;
					}
				}
				Func<QTabItem, bool> __9__5;
				foreach (TabBarBase tabBarBase3 in this.Toolbars.TabBars)
				{
					IEnumerable<QTabItem> items3 = tabBarBase3.TabManager.Items;
					Func<QTabItem, bool> predicate3;
					if ((predicate3 = __9__5) == null)
					{
						predicate3 = (__9__5 = ((QTabItem t) => t.ID == info.Int));
					}
					QTabItem qtabItem2 = items3.FirstOrDefault(predicate3);
					if (qtabItem2 != null)
					{
						info.ReturnString = ((info.Command == BarCommand.GetTabText) ? qtabItem2.Text : qtabItem2.CurrentPath);
						return true;
					}
				}
				info.ReturnString = null;
				return true;
			}
			case BarCommand.ShowToolbar:
				if (Enum.IsDefined(typeof(Toolbar), info.Int))
				{
					if (info.Int == 8)
					{
						this.Toolbars.ShowSecondView(info.Bool);
					}
					else if (info.Int == 9)
					{
						this.Toolbars.ShowThirdView(info.Bool);
					}
					else
					{
						this.Toolbars.Show((Toolbar)info.Int, info.Bool, true);
					}
					info.ReturnBoolean = this.IsToolbarVisible((Toolbar)info.Int);
				}
				return true;
			case BarCommand.ToggleToolbar:
				if (Enum.IsDefined(typeof(Toolbar), info.Int))
				{
					this.Toolbars.Toggle((Toolbar)info.Int);
					info.ReturnBoolean = this.IsToolbarVisible((Toolbar)info.Int);
				}
				return true;
			case BarCommand.ShrinkToolbar:
				if (Enum.IsDefined(typeof(Toolbar), info.Int))
				{
					this.ShrinkToolbar((Toolbar)info.Int);
				}
				return true;
			case BarCommand.ExpandToolbar:
				if (Enum.IsDefined(typeof(Toolbar), info.Int))
				{
					this.ExpandToolbar((Toolbar)info.Int);
				}
				return true;
			case BarCommand.IsToolbarVisible:
				if (Enum.IsDefined(typeof(Toolbar), info.Int))
				{
					info.ReturnBoolean = this.IsToolbarVisible((Toolbar)info.Int);
				}
				return true;
			case BarCommand.ViewSearch:
				this.SearchBoxText = info.Str;
				return true;
			case BarCommand.GetViewSearchStr:
				info.ReturnString = this.SearchBoxText;
				return true;
			case BarCommand.ViewFilter:
				if (info.TargetView == TargetView.Default || info.TargetView == TargetView.None)
				{
					this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.TrySetFilterBoxText(info.Str, true));
				}
				if ((info.TargetView == TargetView.Second || info.TargetView == TargetView.None) && this.Toolbars.IsSecondViewBarTabAvailable)
				{
					this.Toolbars.SecondViewBar.Filter(info.Str);
				}
				if ((info.TargetView == TargetView.Third || info.TargetView == TargetView.None) && this.Toolbars.IsThirdViewBarTabAvailable)
				{
					this.Toolbars.ThirdViewBar.Filter(info.Str);
				}
				return true;
			case BarCommand.ViewRefresh:
				if (info.TargetView == TargetView.Default)
				{
					this.explorer.Refresh();
					this.NotifyBrowserRefresh(false);
					return true;
				}
				if (view != null)
				{
					view.Refresh();
				}
				return true;
			case BarCommand.ViewRedraw:
				if (view != null)
				{
					PInvoke.InvalidateRect(view.ListViewHandle, IntPtr.Zero, true);
				}
				return true;
			case BarCommand.ClipboardSelectionPaths:
			case BarCommand.ClipboardSelectionPathsUNC:
			case BarCommand.ClipboardSelectionNames:
			case BarCommand.ClipboardCurrentPath:
			case BarCommand.ClipboardCurrentPathUNC:
			case BarCommand.ClipboardCurrentName:
			case BarCommand.ClipboardSelectionHashes:
			case BarCommand.ShowHashWindowForSelection:
				return this.DoFileTools(info);
			case BarCommand.ClipboardAllTabPaths:
			case BarCommand.ClipboardAllTabPathsUNC:
				if (info.TargetView == TargetView.None)
				{
					Func<QTabItem, string> __9__12;
					ShellMethods.SetStringClipboard(this.Toolbars.TabBars.SelectMany(delegate(TabBarBase tabBar)
					{
						IEnumerable<QTabItem> items8 = tabBar.TabManager.Items;
						Func<QTabItem, string> selector;
						if ((selector = __9__12) == null)
						{
							selector = (__9__12 = delegate(QTabItem tab)
							{
								if (info.Command != BarCommand.ClipboardAllTabPathsUNC)
								{
									return tab.CurrentPath;
								}
								return PathString.GetUniversalName(tab.CurrentPath);
							});
						}
						return items8.Select(selector);
					}), true);
					return true;
				}
				goto IL_2BF5;
			case BarCommand.ViewLeft:
				this.FocusListView(info.TargetView);
				WindowUtil.SendKey(Keys.Left);
				return true;
			case BarCommand.ViewUp:
				this.FocusListView(info.TargetView);
				WindowUtil.SendKey(Keys.Up);
				return true;
			case BarCommand.ViewRight:
				this.FocusListView(info.TargetView);
				WindowUtil.SendKey(Keys.Right);
				return true;
			case BarCommand.ViewDown:
				this.FocusListView(info.TargetView);
				WindowUtil.SendKey(Keys.Down);
				return true;
			case BarCommand.GetCurrentView:
				if (view != null)
				{
					info.ReturnInt32 = (int)view.ExactViewMode;
				}
				else
				{
					info.ReturnInt32 = -1;
				}
				return true;
			case BarCommand.ViewSelectFromCursor:
				if (view != null)
				{
					this.FocusListView(info.TargetView);
					view.SelectAboveCursor(info.Bool);
				}
				return true;
			case BarCommand.ViewSort:
				if (view != null)
				{
					view.Sort(info.Str, info.Int);
				}
				return true;
			case BarCommand.ViewPasteInto:
				if (view != null)
				{
					view.PasteIntoSelection();
				}
				return true;
			case BarCommand.GetViewSort:
				if (view != null)
				{
					info.ReturnString = view.GetSortString(info.Int);
				}
				return true;
			case BarCommand.GetViewSortDirection:
				if (view != null)
				{
					info.ReturnInt32 = view.GetSortDirection();
				}
				return true;
			case BarCommand.ViewSetItemSelection:
				if (view != null && info.Ints != null && info.Ints.Length > 1)
				{
					view.SelectItem(info.Ints[0], (SVSIF)info.Ints[1]);
				}
				return true;
			case BarCommand.GetColumnWidth:
				if (view != null)
				{
					info.ReturnInt32 = view.GetColumnWidth(info.Str);
				}
				return true;
			case BarCommand.SetColumnWidth:
				if (view != null)
				{
					view.SetColumnWidth(info.Str, info.Int);
				}
				return true;
			case BarCommand.GetFocusedView:
			{
				TargetView returnInt;
				this.GetFocusedView(out returnInt);
				info.ReturnInt32 = (int)returnInt;
				return true;
			}
			case BarCommand.GetOtherView:
			{
				TargetView viewFrom;
				if (this.GetFocusedView(out viewFrom) == null)
				{
					info.ReturnInt32 = -1;
				}
				else
				{
					info.ReturnInt32 = (int)this.Toolbars.GetTheOtherView(viewFrom);
				}
				return true;
			}
			case BarCommand.GetFocusedViewPath:
			{
				TargetView targetView;
				CustomViewBase focusedView = this.GetFocusedView(out targetView);
				if (focusedView != null)
				{
					using (ShellItem shellItem9 = focusedView.ShellItem)
					{
						info.ReturnString = shellItem9.Path;
					}
				}
				return true;
			}
			case BarCommand.GetOtherViewPath:
			{
				TargetView viewFrom2;
				if (this.GetFocusedView(out viewFrom2) != null)
				{
					TargetView theOtherView = this.Toolbars.GetTheOtherView(viewFrom2);
					if (theOtherView == TargetView.Default)
					{
						using (ShellItem shellItem10 = this.View.ShellItem)
						{
							info.ReturnString = shellItem10.Path;
							return true;
						}
					}
					if (this.Toolbars.IsExtraViewVisible(theOtherView))
					{
						QSecondViewBar extraViewBar = this.Toolbars.GetExtraViewBar(theOtherView);
						if (extraViewBar.IsActiveTabAvailable)
						{
							using (ShellItem shellItem11 = extraViewBar.ActiveTab.View.ShellItem)
							{
								info.ReturnString = shellItem11.Path;
							}
						}
					}
				}
				return true;
			}
			case BarCommand.GetPathFromView:
			{
				TargetView @int = (TargetView)info.Int;
				if (@int == TargetView.Default)
				{
					using (ShellItem shellItem12 = this.View.ShellItem)
					{
						info.ReturnString = shellItem12.Path;
						return true;
					}
				}
				if (this.Toolbars.IsExtraViewVisible(@int))
				{
					QSecondViewBar extraViewBar2 = this.Toolbars.GetExtraViewBar(@int);
					if (extraViewBar2.IsActiveTabAvailable)
					{
						using (ShellItem shellItem13 = extraViewBar2.ActiveTab.View.ShellItem)
						{
							info.ReturnString = shellItem13.Path;
						}
					}
				}
				return true;
			}
			case BarCommand.MoveTabToView:
			{
				if (info.Int == -1)
				{
					TabBarBase focusedTabBar2 = this.GetFocusedTabBar();
					if (focusedTabBar2 == null || !focusedTabBar2.TabManager.IsActiveTabAvailable)
					{
						return true;
					}
					info.Int = focusedTabBar2.TabManager.ActiveTab.ID;
				}
				Func<QTabItem, bool> __9__9;
				foreach (TabBarBase tabBarBase4 in this.Toolbars.TabBars)
				{
					IEnumerable<QTabItem> items4 = tabBarBase4.TabManager.Items;
					Func<QTabItem, bool> predicate4;
					if ((predicate4 = __9__9) == null)
					{
						predicate4 = (__9__9 = ((QTabItem t) => t.ID == info.Int));
					}
					QTabItem qtabItem3 = items4.FirstOrDefault(predicate4);
					if (qtabItem3 != null)
					{
						TargetView targetView2 = tabBarBase4.TargetView;
						if (targetView2 != info.TargetView)
						{
							if (info.TargetView == TargetView.Other)
							{
								info.TargetView = this.Toolbars.GetTheOtherView(targetView2);
							}
							else if (info.TargetView == TargetView.Priority)
							{
								info.TargetView = this.Toolbars.GetPriorityView();
							}
							else if (info.TargetView < TargetView.Default)
							{
								info.TargetView = TargetView.Default;
							}
							TabBarBase tabBar2 = this.Toolbars.GetTabBar(info.TargetView, true);
							if (tabBar2 != null)
							{
								tabBar2.ReparentTab(qtabItem3);
							}
							else if (info.TargetView == TargetView.Default)
							{
								this.PendingTabDefaultView = qtabItem3;
								this.Toolbars.Show(Config.Bool(Scts.TabBarPriority) ? Toolbar.BottomTabBar : Toolbar.TabBar, true, false);
							}
							else
							{
								this.PendingTabExtraView = qtabItem3;
								this.Toolbars.ShowExtraView(info.TargetView, true);
							}
							if (!info.Bool && (tabBarBase4.TargetView != TargetView.Default || tabBarBase4.TabManager.Count > 1))
							{
								qtabItem3.Close(false);
							}
							this.FocusListView(info.TargetView);
						}
						return true;
					}
				}
				if (info.Scripting)
				{
					throw new InvalidOperationException("The tab was not found in any tabbar.");
				}
				return true;
			}
			case BarCommand.GetIconSize:
				goto IL_1AE4;
			case BarCommand.SetIconSize:
				if (view != null)
				{
					view.IconSizeInPixel = info.Int;
					info.ReturnInt32 = info.Int;
				}
				return true;
			case BarCommand.ScrollView:
				if (view != null)
				{
					bool flag5 = info.Ints != null && info.Ints.Length != 0 && info.Ints[0] != 0;
					bool flag6 = info.Ints != null && info.Ints.Length > 1 && info.Ints[1] != 0;
					info.ReturnBoolean = view.Scroll(!flag5, !flag6);
				}
				return true;
			case BarCommand.ShowPreview:
				if (view != null)
				{
					this.FocusListView(info.TargetView);
					view.ShowPreviewTipForSelectedItem(true);
				}
				return true;
			case BarCommand.PreviewVolumeUp:
				PreviewTip.HandleKeyDown(107, false);
				return true;
			case BarCommand.PreviewVolumeDown:
				PreviewTip.HandleKeyDown(109, false);
				return true;
			case BarCommand.PreviewMute:
				PreviewTip.HandleKeyDown(96, false);
				return true;
			case BarCommand.PreviewSlower:
				PreviewTip.HandleKeyDown(97, false);
				return true;
			case BarCommand.PreviewResetSpeed:
				PreviewTip.HandleKeyDown(98, false);
				return true;
			case BarCommand.PreviewFaster:
				PreviewTip.HandleKeyDown(99, false);
				return true;
			case BarCommand.PreviewBack:
				PreviewTip.HandleKeyDown(100, false);
				return true;
			case BarCommand.PreviewPause:
				PreviewTip.HandleKeyDown(101, false);
				return true;
			case BarCommand.PreviewFwrd:
				PreviewTip.HandleKeyDown(102, false);
				return true;
			case BarCommand.PreviewShrink:
				PreviewTip.HandleKeyDown(103, false);
				return true;
			case BarCommand.PreviewFullSize:
				PreviewTip.HandleKeyDown(104, false);
				return true;
			case BarCommand.PreviewWiden:
				PreviewTip.HandleKeyDown(105, false);
				return true;
			case BarCommand.PreviewFullSzMode:
				PreviewTip.HandleKeyDown(111, false);
				return true;
			case BarCommand.PreviewCornerMode:
				PreviewTip.HandleKeyDown(106, false);
				return true;
			case BarCommand.PreviewFullScreen:
				PreviewTip.HandleKeyDown(110, false);
				return true;
			case BarCommand.PreviewStopFor:
			{
				PreviewSource int2 = (PreviewSource)info.Int;
				switch (int2)
				{
				case PreviewSource.None:
					Config.Set(Scts.PreviewStop, info.Bool);
					Config.Save();
					InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.RefreshMediaButton, info.Hwnd, 0);
					InstanceManager.SyncProcesses(32787, 0, 0, true);
					break;
				case PreviewSource.Picture:
					Config.Set(Scts.PreviewStopPicture, info.Bool);
					break;
				case PreviewSource.AudioVideo:
					Config.Set(Scts.PreviewStopMedia, info.Bool);
					break;
				case PreviewSource.Text:
					Config.Set(Scts.PreviewStopText, info.Bool);
					break;
				}
				if (info.Bool)
				{
					PreviewTip.HideAll(int2);
				}
				if (int2 != PreviewSource.None)
				{
					Config.Sync();
				}
				goto IL_2BF5;
			}
			case BarCommand.ClearPreviewCache:
				PreviewTip.ClearChache();
				return true;
			case BarCommand.ShowMenuFor:
				if (Enum.IsDefined(typeof(MenuKind), info.Int))
				{
					BuiltinCommandID id = BuiltinCommandID.Group;
					switch (info.Int)
					{
					case 2:
						id = BuiltinCommandID.Group;
						break;
					case 3:
						id = BuiltinCommandID.RecentTab;
						break;
					case 4:
						id = BuiltinCommandID.RecentFile;
						break;
					case 5:
						id = BuiltinCommandID.AppLauncher;
						break;
					default:
						return true;
					}
					this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.PerformClickBuiltInItem(id));
				}
				goto IL_2BF5;
			case BarCommand.ShowSubFolderMenu:
				if (Config.Get(Scts.SubDirTip) > 0 && view != null)
				{
					view.Focus();
					view.ShowAndClickSubDirTip();
				}
				return true;
			case BarCommand.ClearRecentTabHistory:
				RecentTabManager.Clear();
				return true;
			case BarCommand.ClearRecentFileHistory:
				RecentFileManager.Clear();
				return true;
			case BarCommand.GlobalOption:
				if (Enum.IsDefined(typeof(OptionDialogTab), info.Int))
				{
					this.OpenOptionDialog((OptionDialogTab)info.Int);
				}
				return true;
			case BarCommand.ButtonBarOption:
				this.InvokeCommand(new CommandInfo(BarCommand.GlobalOption, 13, (BarCommandOptions)0));
				return true;
			case BarCommand.SaveDesktopIconPos:
				ShellUtils.SaveDesktopIconPositions(new Win32Window(this.hwndExplorer), info.Str);
				return true;
			case BarCommand.LoadDesktopIconPos:
				ShellUtils.LoadDesktopIconPositions(new Win32Window(this.hwndExplorer), info.Str);
				return true;
			case BarCommand.CreateNewFolder:
				if (info.Str != null && Path.IsPathRooted(info.Str))
				{
					DirectoryInfo directoryInfo = Directory.CreateDirectory(info.Str);
					if (directoryInfo.Exists)
					{
						if (info.Int == 1)
						{
							using (ShellItem shellItem14 = new ShellItem(directoryInfo.FullName))
							{
								CommandInfo commandInfo2 = new CommandInfo(BarCommand.NewTab, shellItem14.IDL, BarCommandOptions.Activate | BarCommandOptions.IgnoreModKeys, 0, CommandReturnType.None);
								commandInfo2.TargetView = info.TargetView;
								this.InvokeCommand(commandInfo2);
								info.ReturnInt32 = commandInfo2.ReturnInt32;
								return true;
							}
						}
						info.ReturnString = directoryInfo.FullName;
					}
					return true;
				}
				if (view != null)
				{
					using (ShellItem shellItem15 = view.ShellItem)
					{
						using (ShellItem shellItem16 = new ShellItem(ShellMethods.CreateNewItem((info.Int == 0) ? view.ShellBrowser : null, shellItem15, true, this.hwndExplorer, info.Str), true))
						{
							if (shellItem16.Available)
							{
								if (info.Int == 1)
								{
									CommandInfo commandInfo3 = new CommandInfo(BarCommand.NewTab, shellItem16.IDL, BarCommandOptions.Activate | BarCommandOptions.IgnoreModKeys, 0, CommandReturnType.None);
									commandInfo3.TargetView = info.TargetView;
									this.InvokeCommand(commandInfo3);
									info.ReturnInt32 = commandInfo3.ReturnInt32;
								}
								else if (shellItem16.HasPath)
								{
									info.ReturnString = shellItem16.Path;
								}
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
					if (info.Str.Contains(Path.DirectorySeparatorChar.ToString()) && view != null)
					{
						info.ReturnString = FileOperationHelper.CreateNewFileFromPath(view.Path, info.Str, info.Bool, info.Scripting);
						return true;
					}
				}
				if (view != null)
				{
					using (ShellItem shellItem17 = view.ShellItem)
					{
						using (ShellItem shellItem18 = new ShellItem(ShellMethods.CreateNewItem(view.ShellBrowser, shellItem17, false, this.hwndExplorer, info.Str), true))
						{
							if (shellItem18.HasPath)
							{
								info.ReturnString = shellItem18.Path;
							}
						}
					}
				}
				return true;
			case BarCommand.ShowProperties:
				break;
			case BarCommand.RenameDialogSelection:
			case BarCommand.RenameDialogAll:
				if (view != null)
				{
					using (ShellItem shellItem19 = view.ShellItem)
					{
						if (shellItem19.HasPath && shellItem19.IsFileSystem)
						{
							if (this.fileRenameDialog == null)
							{
								this.fileRenameDialog = new FileRenameDialog(new FileOperationProxy(new Func<TargetView, IEnumerable<string>>(this.fileOp_GetSelection), new Action(this.fileOp_Undo), info.TargetView), this.hwndExplorer);
							}
							this.fileRenameDialog.Show(new Win32Window(this.hwndExplorer), shellItem19.Path, info.Command == BarCommand.RenameDialogSelection, info.TargetView);
							goto IL_2BF5;
						}
						SystemSounds.Asterisk.Play2();
						goto IL_2BF5;
					}
					goto IL_1AE4;
				}
				goto IL_2BF5;
			case BarCommand.AnalyzeFolder:
			case BarCommand.EditAttributes:
			{
				string text5 = string.Empty;
				if (!string.IsNullOrEmpty(info.Str))
				{
					text5 = info.Str;
				}
				else if (view != null)
				{
					text5 = view.Path;
					if (view.SelectedItemCount > 0)
					{
						IShellItemArray selectionArray = view.GetSelectionArray();
						try
						{
							if (selectionArray != null)
							{
								foreach (string text6 in selectionArray.GetPaths(false))
								{
									if (Directory.Exists(text6))
									{
										text5 = text6;
										break;
									}
								}
							}
							goto IL_1C5C;
						}
						finally
						{
							if (selectionArray != null)
							{
								Marshal.ReleaseComObject(selectionArray);
							}
						}
					}
					string path = view.Path;
					if (Directory.Exists(path))
					{
						text5 = path;
					}
				}
				IL_1C5C:
				BarCommand command = info.Command;
				if (command != BarCommand.AnalyzeFolder)
				{
					if (command == BarCommand.EditAttributes)
					{
						AppLauncher.ExecuteAttributeEditor(text5);
					}
				}
				else
				{
					AppLauncher.ExecuteDirectoryAnalyzer(text5);
				}
				return true;
			}
			case BarCommand.CreateSymbolicLink:
				if (info.Strs != null && info.Strs.Length == 2)
				{
					Link.Create(info.Strs[0], info.Strs[1], (LinkType)info.Int);
				}
				else if (view != null && view.SelectedItemCount > 0)
				{
					string pathTarget = string.Empty;
					IShellItemArray selectionArray2 = view.GetSelectionArray();
					try
					{
						if (selectionArray2 != null)
						{
							using (List<string>.Enumerator enumerator3 = selectionArray2.GetPaths(false).GetEnumerator())
							{
								if (enumerator3.MoveNext())
								{
									pathTarget = enumerator3.Current;
								}
							}
						}
					}
					finally
					{
						if (selectionArray2 != null)
						{
							Marshal.ReleaseComObject(selectionArray2);
						}
					}
					Link.CreateFromPath(pathTarget, new Win32Window(this.ExplorerHandle));
				}
				return true;
			case BarCommand.SetViewSync:
				this.ViewSyncManager.SynchronizationLevel = (ViewSynchronizationLevel)info.Int;
				return true;
			case BarCommand.GetViewSync:
				info.ReturnInt32 = (int)this.ViewSyncManager.SynchronizationLevel;
				return true;
			case BarCommand.Import:
				if (CommandInvoker.InvokeNeutral(info, this.hwndExplorer))
				{
					this.odCallback_ConfigLoaded(new OptionDialogCallbackInfo(OptionCallbackKind.ConfigFileLoaded, null));
				}
				return true;
			case BarCommand.GetTabs:
			{
				List<int> list2 = new List<int>();
				if ((info.TargetView == TargetView.None || info.TargetView == TargetView.Default) && this.Toolbars.IsTabBarAvailable)
				{
					this.Toolbars.TabBar.InvokeCommand(info);
					if (info.ReturnInt32Array != null)
					{
						list2.AddRange(info.ReturnInt32Array);
					}
				}
				info.ReturnInt32Array = null;
				if ((info.TargetView == TargetView.None || info.TargetView == TargetView.Second) && this.Toolbars.IsSecondViewBarVisible)
				{
					this.Toolbars.SecondViewBar.InvokeCommand(info);
					if (info.ReturnInt32Array != null)
					{
						list2.AddRange(info.ReturnInt32Array);
					}
				}
				info.ReturnInt32Array = null;
				if ((info.TargetView == TargetView.None || info.TargetView == TargetView.Third) && this.Toolbars.IsThirdViewBarVisible)
				{
					this.Toolbars.ThirdViewBar.InvokeCommand(info);
					if (info.ReturnInt32Array != null)
					{
						list2.AddRange(info.ReturnInt32Array);
					}
				}
				info.ReturnInt32Array = list2.ToArray();
				return true;
			}
			case BarCommand.GetActiveView:
				info.ReturnInt32 = (int)this.GetFocusedTargetView(false);
				return true;
			case BarCommand.GetSelectionForTab:
				try
				{
					IList<byte[]> selectionForTabID = this.GetSelectionForTabID(info.Int, info.Scripting);
					if (selectionForTabID != null)
					{
						List<string> list3 = new List<string>();
						foreach (byte[] idl in selectionForTabID)
						{
							using (ShellItem shellItem20 = new ShellItem(idl, false))
							{
								if (shellItem20.HasPath)
								{
									list3.Add(shellItem20.Path);
								}
							}
						}
						info.ReturnStringArray = list3.ToArray();
					}
				}
				catch (Exception)
				{
				}
				return true;
			case BarCommand.SetSelectionForTab:
				try
				{
					List<string> lstItems = (info.Strs == null) ? new List<string>() : new List<string>(info.Strs);
					if (info.Int == -2)
					{
						info.ReturnBoolean = this.shellBrowser.TrySetSelection(ShellUtils.ParseSelectionData(lstItems, null, this.shellBrowser), null, null);
					}
					else
					{
						QTabItem qtabItem4 = null;
						TabBarBase tabBarBase5 = null;
						Func<QTabItem, bool> __9__7;
						foreach (TabBarBase tabBarBase6 in this.Toolbars.TabBars)
						{
							IEnumerable<QTabItem> items5 = tabBarBase6.TabManager.Items;
							Func<QTabItem, bool> predicate5;
							if ((predicate5 = __9__7) == null)
							{
								predicate5 = (__9__7 = ((QTabItem t) => t.ID == info.Int));
							}
							qtabItem4 = items5.FirstOrDefault(predicate5);
							if (qtabItem4 != null)
							{
								tabBarBase5 = tabBarBase6;
								break;
							}
						}
						if (qtabItem4 == null)
						{
							return true;
						}
						if (tabBarBase5.TargetView == TargetView.Default)
						{
							if (qtabItem4.IsActive)
							{
								info.ReturnBoolean = this.shellBrowser.TrySetSelection(ShellUtils.ParseSelectionData(lstItems, null, this.shellBrowser), null, null);
							}
							else
							{
								qtabItem4.SetSelectedItems(ShellUtils.ParseSelectionData(lstItems, qtabItem4.CurrentIDL, null), null);
								info.ReturnBoolean = true;
							}
						}
						else
						{
							qtabItem4.SetSelectedItems(ShellUtils.ParseSelectionData(lstItems, qtabItem4.CurrentIDL, null), null);
							info.ReturnBoolean = true;
						}
					}
				}
				catch
				{
				}
				return true;
			case BarCommand.GetSelectionFoldersForTab:
				try
				{
					int id2 = info.Ints[0];
					bool flag7 = info.Ints[1] == 0;
					IList<byte[]> selectionForTabID2 = this.GetSelectionForTabID(id2, info.Scripting);
					if (selectionForTabID2 != null)
					{
						List<string> list4 = new List<string>();
						foreach (byte[] idl2 in selectionForTabID2)
						{
							using (ShellItem shellItem21 = new ShellItem(idl2, false))
							{
								if (shellItem21.HasPath && shellItem21.IsFolder == flag7)
								{
									list4.Add(shellItem21.Path);
								}
							}
						}
						info.ReturnStringArray = list4.ToArray();
					}
				}
				catch
				{
				}
				return true;
			case BarCommand.GetExplorer:
				info.ReturnObject = new object[]
				{
					this.hwndExplorer
				};
				return true;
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
			case BarCommand.GetViewFromID:
				if (info.Int == -2)
				{
					info.ReturnInt32 = 0;
				}
				else
				{
					Func<QTabItem, bool> __9__6;
					foreach (TabBarBase tabBarBase7 in this.Toolbars.TabBars)
					{
						IEnumerable<QTabItem> items6 = tabBarBase7.TabManager.Items;
						Func<QTabItem, bool> predicate6;
						if ((predicate6 = __9__6) == null)
						{
							predicate6 = (__9__6 = ((QTabItem tab) => tab.ID == info.Int));
						}
						if (items6.Any(predicate6))
						{
							info.ReturnInt32 = (int)tabBarBase7.TargetView;
							return true;
						}
					}
					info.ReturnInt32 = -1;
				}
				return true;
			case BarCommand.MakeMia:
				if (info.Strs != null && info.Strs.Length != 0 && !string.IsNullOrWhiteSpace(info.Strs[0]))
				{
					MenuItemArguments menuItemArguments = new MenuItemArguments(info.Strs[0], info.Strs[1] ?? string.Empty, info.Strs[2] ?? string.Empty, 0, MenuGenre.None);
					if (view != null)
					{
						new TokenReplacer(new Func<IList<ShellItem>>(view.GetSelection), new Func<IntPtr>(view.GetCurrentFolder)).Process(menuItemArguments);
					}
					else
					{
						TokenReplacer.Null.Process(menuItemArguments);
					}
					info.ReturnStringArray = new string[]
					{
						menuItemArguments.Path,
						menuItemArguments.Argument,
						menuItemArguments.WorkingDirectory
					};
				}
				return true;
			case BarCommand.GetEventData:
			{
				Tuple<SlotDataType, object> userEventData = this.GetUserEventData(info.Int);
				if (userEventData != null)
				{
					info.ReturnInt32 = (int)userEventData.Item1;
					info.ReturnObject = userEventData.Item2;
					info.ReturnBoolean = true;
				}
				return true;
			}
			case BarCommand.GetEventSource:
				info.ReturnInt32 = (int)this.GetUserEventSource(info.Int);
				return true;
			case BarCommand.GetEventSourceStr:
				info.ReturnString = this.GetUserEventSource(info.Int).ToString();
				return true;
			case BarCommand.GetEventKeyState:
				info.ReturnInt32 = this.GetUserEventKeyState(info.Int);
				return true;
			case BarCommand.GetEventTargetView:
				info.ReturnInt32 = (int)this.GetUserEventTargetView(info.Int);
				return true;
			case BarCommand.SetReturn:
				if (info.Ints != null && info.Ints.Length == 2)
				{
					int pid = info.Ints[0];
					int type2 = info.Ints[1];
					CommandDataSlot.SetReturn(pid, (SlotDataType)type2, info.Object);
				}
				return true;
			default:
				goto IL_2BF5;
			}
			if (!ShellMethods.IsIDLNullOrEmpty(info.IDL))
			{
				ShellMethods.ShowProperties(info.IDL, this.hwndExplorer);
				return true;
			}
			if (!string.IsNullOrEmpty(info.Str))
			{
				using (ShellItem shellItem22 = new ShellItem(info.Str))
				{
					if (shellItem22.Available)
					{
						ShellMethods.ShowProperties(shellItem22.IDL, this.hwndExplorer);
					}
				}
				return true;
			}
			if (info.Int == -1)
			{
				ShellMethods.ShowProperties(this.currentIDL, this.hwndExplorer);
				return true;
			}
			bool flag8 = false;
			Func<QTabItem, bool> __9__13;
			foreach (TabBarBase tabBarBase8 in this.Toolbars.TabBars)
			{
				IEnumerable<QTabItem> items7 = tabBarBase8.TabManager.Items;
				Func<QTabItem, bool> predicate7;
				if ((predicate7 = __9__13) == null)
				{
					predicate7 = (__9__13 = ((QTabItem t) => t.ID == info.Int));
				}
				if (items7.FirstOrDefault(predicate7) != null)
				{
					info.TargetView = tabBarBase8.TargetView;
					flag8 = true;
					break;
				}
			}
			if (!flag8)
			{
				return true;
			}
			goto IL_2BF5;
			IL_1AE4:
			if (view != null)
			{
				info.ReturnInt32 = view.IconSizeInPixel;
			}
			return true;
			IL_2BF5:
			if (this.Toolbars.IsTabBarAvailable && (info.TargetView == TargetView.Default || info.TargetView == TargetView.None))
			{
				this.Toolbars.TabBar.InvokeCommand(info);
				return true;
			}
			if (info.TargetView == TargetView.Second)
			{
				if (this.Toolbars.IsSecondViewBarVisible)
				{
					this.Toolbars.SecondViewBar.InvokeCommand(info);
				}
				else if (flag)
				{
					this.PendingCommandExtraView = info;
					this.Toolbars.ShowSecondView(true);
				}
				return true;
			}
			if (info.TargetView == TargetView.Third)
			{
				if (this.Toolbars.IsThirdViewBarVisible)
				{
					this.Toolbars.ThirdViewBar.InvokeCommand(info);
				}
				else if (flag)
				{
					this.PendingCommandExtraView = info;
					this.Toolbars.ShowThirdView(true);
				}
				return true;
			}
			if (info.TargetView == TargetView.Priority)
			{
				if (Config.Bool(Scts.ExtraViewPriority))
				{
					if (this.Toolbars.IsThirdViewBarVisible)
					{
						this.Toolbars.ThirdViewBar.InvokeCommand(info);
					}
					else if (this.Toolbars.IsSecondViewBarVisible)
					{
						this.Toolbars.SecondViewBar.InvokeCommand(info);
					}
					else if (flag)
					{
						this.PendingCommandExtraView = info;
						this.Toolbars.ShowThirdView(true);
					}
				}
				else if (this.Toolbars.IsSecondViewBarVisible)
				{
					this.Toolbars.SecondViewBar.InvokeCommand(info);
				}
				else if (this.Toolbars.IsThirdViewBarVisible)
				{
					this.Toolbars.ThirdViewBar.InvokeCommand(info);
				}
				else if (flag)
				{
					this.PendingCommandExtraView = info;
					this.Toolbars.ShowSecondView(true);
				}
				return true;
			}
			return this.PerformCommandFallback(info);
		}

		IList<byte[]> GetSelectionForTabID(int id, bool fScripting)
		{
			if (id == -2 || id == -1 || id == 0)
			{
				return this.View.GetSelectionIDL(true);
			}
			ExplorerManager.__c__DisplayClass221_1 CS___8__locals2 = new ExplorerManager.__c__DisplayClass221_1();
			CS___8__locals2.tab = null;
			TabBarBase tabBarBase = null;
			Func<QTabItem, bool> __9__0;
			foreach (TabBarBase tabBarBase2 in this.Toolbars.TabBars)
			{
				ExplorerManager.__c__DisplayClass221_1 CS___8__locals3 = CS___8__locals2;
				IEnumerable<QTabItem> items = tabBarBase2.TabManager.Items;
				Func<QTabItem, bool> predicate;
				if ((predicate = __9__0) == null)
				{
					predicate = (__9__0 = ((QTabItem t) => t.ID == id));
				}
				CS___8__locals3.tab = items.FirstOrDefault(predicate);
				if (CS___8__locals2.tab != null)
				{
					tabBarBase = tabBarBase2;
					break;
				}
			}
			if (CS___8__locals2.tab == null)
			{
				if (fScripting)
				{
					throw new InvalidOperationException("The tab was not found in any tabbar.");
				}
				return null;
			}
			else
			{
				if (tabBarBase.TargetView != TargetView.Default)
				{
					return CS___8__locals2.tab.AssociatedView.GetSelectionIDL(true);
				}
				if (CS___8__locals2.tab.IsActive)
				{
					return this.View.GetSelectionIDL(true);
				}
				byte[] array;
				List<byte[]> selectedItems = CS___8__locals2.tab.GetSelectedItems(out array);
				if (selectedItems != null)
				{
					return (from idl in selectedItems.Select(delegate(byte[] idl)
					{
						byte[] idl2;
						using (ShellItem shellItem = new ShellItem((ItemIDList)CS___8__locals2.tab.CurrentIDL, (ItemIDList)idl))
						{
							idl2 = shellItem.IDL;
						}
						return idl2;
					})
					where !ShellMethods.IsIDLNullOrEmpty(idl)
					select idl).ToList<byte[]>();
				}
				return null;
			}
		}

		public bool InvokeCommand(BarCommand command, TargetView targetView = TargetView.Default)
		{
			return this.InvokeCommand(new CommandInfo(command, targetView));
		}

		bool PerformCommandFallback(CommandInfo info)
		{
			BarCommand command = info.Command;
			if (command <= BarCommand.GoUpOneLevel)
			{
				if (command <= BarCommand.CloseTab)
				{
					switch (command)
					{
					case BarCommand.GoBack:
						return this.shellBrowser.BrowseObject(IntPtr.Zero, SBSP.SAMEBROWSER | SBSP.NAVIGATEBACK) == 0;
					case BarCommand.GoForward:
						try
						{
							this.explorer.GoForward();
						}
						catch
						{
						}
						return true;
					case BarCommand.GoBackToFirst:
						while (this.shellBrowser.BrowseObject(IntPtr.Zero, SBSP.SAMEBROWSER | SBSP.NAVIGATEBACK) == 0)
						{
						}
						return true;
					case BarCommand.GoForwardToLast:
						while (this.shellBrowser.BrowseObject(IntPtr.Zero, SBSP.SAMEBROWSER | SBSP.NAVIGATEFORWARD) == 0)
						{
						}
						return true;
					case BarCommand.Branch:
					case BarCommand.NewTabs:
						return false;
					case BarCommand.NewTab:
					case BarCommand.NewTabAt:
					case BarCommand.NewWindow:
					case BarCommand.OpenInPlace:
						using (ShellItem shellItem = new ShellItem(info.IDL, true))
						{
							if (!shellItem.Available)
							{
								if (info.Command == BarCommand.NewWindow && info.IDL == null)
								{
									using (ShellItem shellItem2 = this.View.ShellItem)
									{
										this.OpenNewWindow(shellItem2);
										return true;
									}
								}
								return false;
							}
							if (info.Command == BarCommand.NewWindow)
							{
								this.OpenNewWindow(shellItem.PIDL);
								return true;
							}
							SBSP sbsp = (Config.Get(Scts.PlaySoundOnNavigation) != 2) ? SBSP.SAMEBROWSER : (SBSP.SAMEBROWSER | SBSP.PLAYNOSOUND);
							if (info.Options.HasFlag(BarCommandOptions.NoFocusView))
							{
								sbsp |= SBSP.ACTIVATE_NOFOCUS;
							}
							this.shellBrowser.BrowseObject(shellItem.PIDL, sbsp);
							this.BringToFront();
							return true;
						}
						break;
					default:
						if (command != BarCommand.CloseTab)
						{
							return false;
						}
						break;
					}
				}
				else if (command != BarCommand.CloseWindow)
				{
					if (command != BarCommand.GoUpOneLevel)
					{
						return false;
					}
					this.OnGoingUp();
					this.shellBrowser.BrowseObject(IntPtr.Zero, ((Config.Get(Scts.PlaySoundOnNavigation) == 2) ? SBSP.PLAYNOSOUND : SBSP.DEFBROWSER) | SBSP.PARENT | SBSP.SAMEBROWSER);
					return true;
				}
				WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.Normal);
				return true;
			}
			if (command <= BarCommand.DeleteCurrentTab)
			{
				if (command != BarCommand.Group)
				{
					if (command == BarCommand.DeleteCurrentTab)
					{
						this.DeleteSelection(true, info.Options.HasFlag(BarCommandOptions.Nuke), TargetView.Default);
						return true;
					}
				}
				else if (info.TargetView == TargetView.Second)
				{
					this.PendingGroupsExtraView = ((!string.IsNullOrEmpty(info.Str)) ? info.Str.AsArray<string>() : info.Strs);
					this.Toolbars.ShowSecondView(true);
				}
				else if (info.TargetView == TargetView.Third)
				{
					this.PendingGroupsExtraView = ((!string.IsNullOrEmpty(info.Str)) ? info.Str.AsArray<string>() : info.Strs);
					this.Toolbars.ShowThirdView(true);
				}
				else
				{
					bool flag = Config.Bool(Scts.ExtraViewPriority);
					bool flag2 = flag ? this.Toolbars.IsThirdViewBarVisible : this.Toolbars.IsSecondViewBarVisible;
					bool flag3 = flag ? this.Toolbars.IsSecondViewBarVisible : this.Toolbars.IsThirdViewBarVisible;
					QSecondViewBar qsecondViewBar = flag ? this.Toolbars.ThirdViewBar : this.Toolbars.SecondViewBar;
					QSecondViewBar qsecondViewBar2 = flag ? this.Toolbars.SecondViewBar : this.Toolbars.ThirdViewBar;
					if (flag2)
					{
						qsecondViewBar.InvokeCommand(info);
					}
					else if (flag3)
					{
						qsecondViewBar2.InvokeCommand(info);
					}
					else
					{
						this.PendingGroupsDefault = ((!string.IsNullOrEmpty(info.Str)) ? info.Str.AsArray<string>() : info.Strs);
						this.Toolbars.Show(Config.Bool(Scts.TabBarPriority) ? Toolbar.BottomTabBar : Toolbar.TabBar, true, false);
					}
				}
			}
			else
			{
				switch (command)
				{
				case BarCommand.CopyFromFolder:
					this.CopyFrom(FileOperationVerb.Copy, null, TargetView.Default);
					return true;
				case BarCommand.MoveFromFolder:
					this.CopyFrom(FileOperationVerb.Move, null, TargetView.Default);
					return true;
				case BarCommand.LinkFromFolder:
					this.CopyFrom(FileOperationVerb.Link, null, TargetView.Default);
					return true;
				default:
					if (command == BarCommand.GetActiveTab)
					{
						info.ReturnInt32 = -2;
						return true;
					}
					break;
				}
			}
			return false;
		}

		public bool InvokeCommand(CommandInfoBase infoBase)
		{
			CommandInfo commandInfo = new CommandInfo(infoBase);
			bool result = this.InvokeCommand(commandInfo);
			commandInfo.CopyDataToBase(infoBase);
			return result;
		}

		public void InvokeMenuCommand(ExplorerMenuCommand command)
		{
			this.View.InvokeMenuCommand(command);
		}

		public void OnDynamicVerbInvoked(Message msg, TargetView targetView)
		{
			switch ((int)msg.WParam)
			{
			case 0:
				this.InvokeCommand(new CommandInfo(BarCommand.CopyToTab, -1, (BarCommandOptions)0)
				{
					TargetView = targetView
				});
				return;
			case 1:
				this.InvokeCommand(new CommandInfo(BarCommand.MoveToTab, -1, (BarCommandOptions)0)
				{
					TargetView = targetView
				});
				return;
			case 2:
				this.InvokeCommand(new CommandInfo(BarCommand.CreateLinkInTab, -1, (BarCommandOptions)0)
				{
					TargetView = targetView
				});
				return;
			case 3:
				this.InvokeCommand(new CommandInfo(BarCommand.CopyToFolder)
				{
					TargetView = targetView
				});
				return;
			case 4:
				this.InvokeCommand(new CommandInfo(BarCommand.MoveToFolder)
				{
					TargetView = targetView
				});
				return;
			case 5:
				this.InvokeCommand(new CommandInfo(BarCommand.CopyFromFolder)
				{
					TargetView = targetView
				});
				return;
			case 6:
				this.InvokeCommand(new CommandInfo(BarCommand.MoveFromFolder)
				{
					TargetView = targetView
				});
				return;
			case 7:
				this.InvokeCommand(new CommandInfo(BarCommand.LinkFromFolder)
				{
					TargetView = targetView
				});
				return;
			case 8:
			{
				CustomViewBase view = this.GetView(targetView);
				if (view != null)
				{
					IList<ShellItem> selection = view.GetSelection();
					if (selection.Count > 0)
					{
						this.InvokeCommand(new CommandInfo(BarCommand.CopyFolderSkelton)
						{
							ShellItems = new List<ShellItem>(selection),
							TargetView = targetView
						});
						selection.ForEach(delegate(ShellItem si)
						{
							si.Dispose();
						});
						return;
					}
				}
				break;
			}
			case 9:
			case 11:
			case 12:
				break;
			case 10:
				this.InvokeCommand(new CommandInfo((MCR.HIWORD(msg.LParam) == 0) ? BarCommand.RenameDialogAll : BarCommand.RenameDialogSelection)
				{
					TargetView = targetView
				});
				return;
			case 13:
				this.InvokeCommand(new CommandInfo(BarCommand.ShowHashWindowForSelection)
				{
					TargetView = targetView
				});
				return;
			case 14:
				this.InvokeCommand(new CommandInfo(BarCommand.ClipboardSelectionHashes)
				{
					TargetView = targetView
				});
				return;
			case 15:
				this.InvokeCommand(new CommandInfo(BarCommand.AnalyzeFolder)
				{
					TargetView = targetView
				});
				return;
			case 16:
				this.InvokeCommand(new CommandInfo(BarCommand.EditAttributes)
				{
					TargetView = targetView
				});
				return;
			case 17:
				this.InvokeCommand(new CommandInfo(BarCommand.CreateSymbolicLink)
				{
					TargetView = targetView
				});
				break;
			default:
				return;
			}
		}

		public void OpenNewWindow(IntPtr pidl)
		{
			SHELLEXECUTEINFO shellexecuteinfo = default(SHELLEXECUTEINFO);
			shellexecuteinfo.cbSize = Marshal.SizeOf(typeof(SHELLEXECUTEINFO));
			shellexecuteinfo.nShow = SHOWWINDOW.SHOWNORMAL;
			shellexecuteinfo.fMask = (SEEMASK.IDLIST | SEEMASK.ASYNCOK);
			shellexecuteinfo.lpIDList = pidl;
			shellexecuteinfo.lpVerb = Marshal.StringToCoTaskMemUni("opennewwindow");
			try
			{
				this.InModal = true;
				PInvoke.ShellExecuteEx(ref shellexecuteinfo);
			}
			finally
			{
				if (shellexecuteinfo.lpVerb != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(shellexecuteinfo.lpVerb);
				}
				this.InModal = false;
			}
		}

		bool DoFileTools(CommandInfo info)
		{
			CustomViewBase view = this.GetView(info.TargetView);
			if (view != null)
			{
				IShellItemArray shellItemArray = null;
				BarCommand command = info.Command;
				switch (command)
				{
				case BarCommand.ClipboardSelectionPaths:
				case BarCommand.ClipboardSelectionPathsUNC:
				case BarCommand.ClipboardSelectionNames:
					try
					{
						shellItemArray = view.GetSelectionArray();
						if (shellItemArray != null)
						{
							IEnumerable<string> enumerable = shellItemArray.GetPaths(info.Command == BarCommand.ClipboardSelectionNames);
							if (info.Command == BarCommand.ClipboardSelectionPathsUNC)
							{
								enumerable = from s in enumerable
								select PathString.GetUniversalName(s);
							}
							ShellMethods.SetStringClipboard(enumerable, true);
						}
					}
					finally
					{
						if (shellItemArray != null)
						{
							Marshal.ReleaseComObject(shellItemArray);
						}
					}
					return true;
				case BarCommand.ClipboardCurrentPath:
				case BarCommand.ClipboardCurrentPathUNC:
				case BarCommand.ClipboardCurrentName:
					using (ShellItem shellItem = view.ShellItem)
					{
						if (shellItem.Available)
						{
							ShellMethods.SetStringClipboard((info.Command == BarCommand.ClipboardCurrentPath) ? shellItem.Path : ((info.Command == BarCommand.ClipboardCurrentPathUNC) ? PathString.GetUniversalName(shellItem.Path) : shellItem.DisplayName), true);
						}
					}
					return true;
				case BarCommand.ClipboardSelectionHashes:
					break;
				default:
					if (command != BarCommand.ShowHashWindowForSelection)
					{
						return false;
					}
					break;
				}
				try
				{
					shellItemArray = view.GetSelectionArray();
					if (shellItemArray != null)
					{
						List<string> paths = shellItemArray.GetPaths(false);
						if (info.Command == BarCommand.ShowHashWindowForSelection)
						{
							FileHashComputer.ShowForm(paths);
						}
						else if (info.Command == BarCommand.ClipboardSelectionHashes)
						{
							QHash.GetForPath(paths, this.hwndExplorer);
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
				return true;
			}
			return false;
		}

		public int BrowseFolder(byte[] idlInitial, TargetView targetView = TargetView.Default, bool fBackground = false)
		{
			this.InModal = true;
			bool isTopMost = this.IsTopMost;
			if (isTopMost)
			{
				this.ToggleTopMost();
			}
			try
			{
				using (FolderBrowserDialogEx folderBrowserDialogEx = new FolderBrowserDialogEx())
				{
					using (ShellItem shellItem = new ShellItem(idlInitial ?? this.currentIDL, false))
					{
						folderBrowserDialogEx.InitialFolder = shellItem.PIDL;
						if (DialogResult.OK == folderBrowserDialogEx.ShowDialog(this.hwndExplorer))
						{
							using (ShellItem shellItem2 = new ShellItem(folderBrowserDialogEx.PIDL, true))
							{
								CommandInfo commandInfo = new CommandInfo(BarCommand.NewTab, shellItem2.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
								{
									TargetView = targetView,
									Options = (fBackground ? BarCommandOptions.NoActivate : ((BarCommandOptions)0))
								};
								this.InvokeCommand(commandInfo);
								return commandInfo.ReturnInt32;
							}
						}
					}
				}
			}
			finally
			{
				this.InModal = false;
				if (isTopMost)
				{
					this.ToggleTopMost();
				}
			}
			return -1;
		}

		public void DeleteSelection(bool fCurrentFolder, bool fNuke, TargetView targetView = TargetView.Default)
		{
			FileOperationOptions opt = fNuke ? FileOperationOptions.Nuke : FileOperationOptions.Normal;
			CustomViewBase view = this.GetView(targetView);
			if (view != null)
			{
				if (fCurrentFolder)
				{
					using (ShellItem shellItem = view.ShellItem)
					{
						if (shellItem.CanDelete)
						{
							if (ShellFileOperation.Delete(shellItem.ShellItemArray, this.hwndExplorer, opt, OperationLogger.LogSite.Unknown))
							{
								FileOperationSound.Play(OperationSound.Delete, false, false);
							}
						}
						else
						{
							SystemSounds.Beep.Play2();
						}
						return;
					}
				}
				IShellItemArray selectionArray = view.GetSelectionArray();
				try
				{
					if (selectionArray != null && ShellFileOperation.Delete(selectionArray, this.hwndExplorer, opt, OperationLogger.LogSite.Unknown))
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
		}

		public void CopyFrom(FileOperationVerb effect, ShellItem shellItemInitial = null, TargetView targetView = TargetView.Default)
		{
			this.InModal = true;
			try
			{
				CustomViewBase view = this.GetView(targetView);
				if (view != null)
				{
					using (ShellItem shellItem = view.ShellItem)
					{
						ShellFileOperation.CopyFrom(shellItem, this.hwndExplorer, effect, shellItemInitial, null);
					}
				}
			}
			finally
			{
				this.InModal = false;
			}
		}

		void NotifyBrowserRefresh(bool fFocus)
		{
			this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
			{
				cco.ClearFilterBox(fFocus);
			});
		}

		public void MoveWindow(Point pnt, int width = 0, int height = 0)
		{
			Rectangle workingArea = Screen.FromPoint(pnt).WorkingArea;
			Rectangle windowRect = PInvoke.GetWindowRect(this.hwndExplorer);
			if (pnt.X + windowRect.Width > workingArea.Right)
			{
				pnt.X -= pnt.X + windowRect.Width - workingArea.Right;
			}
			if (pnt.Y + windowRect.Height > workingArea.Bottom)
			{
				pnt.Y -= pnt.Y + windowRect.Height - workingArea.Bottom;
			}
			SWP swp = SWP.NOZORDER | SWP.NOACTIVATE;
			if (width == 0 && height == 0)
			{
				swp |= SWP.NOSIZE;
			}
			PInvoke.SetWindowPos(this.hwndExplorer, IntPtr.Zero, pnt.X, pnt.Y, width, height, swp);
		}

		void MoveWindowToScreen(Rectangle preferredScreen)
		{
			Rectangle windowRect = PInvoke.GetWindowRect(this.hwndExplorer);
			if (!preferredScreen.IntersectsWith(windowRect))
			{
				Rectangle workingArea = Screen.FromPoint(windowRect.Location).WorkingArea;
				double num = Math.Max(0.0, (double)(windowRect.X - workingArea.X) / (double)workingArea.Width);
				double num2 = Math.Max(0.0, (double)(windowRect.Y - workingArea.Y) / (double)workingArea.Height);
				int dpiFromPoint = DpiManager.GetDpiFromPoint(preferredScreen.Location);
				if (this.Dpi > dpiFromPoint)
				{
					Point point = new Point(preferredScreen.X + preferredScreen.Width / 2, preferredScreen.Y + preferredScreen.Height / 2);
					Rectangle rectangle = new Rectangle(point.X - windowRect.Width / 2, point.Y - windowRect.Height / 2, windowRect.Width, windowRect.Height);
					if (rectangle.Width > preferredScreen.Width)
					{
						rectangle.Inflate(preferredScreen.Width - rectangle.Width, 0);
					}
					if (rectangle.Height > preferredScreen.Height)
					{
						rectangle.Inflate(0, preferredScreen.Height - rectangle.Height);
					}
					this.MoveWindow(rectangle.Location, rectangle.Width, rectangle.Height);
					return;
				}
				this.MoveWindow(new Point(preferredScreen.X + (int)((double)preferredScreen.Width * num), preferredScreen.Y + (int)((double)preferredScreen.Height * num2)), 0, 0);
			}
		}

		void CopySelectionFromFocusedViewTo(TargetView targetView, FileOperationVerb verb)
		{
			TargetView targetView2;
			CustomViewBase focusedView = this.GetFocusedView(out targetView2);
			if (focusedView != null)
			{
				if (targetView == TargetView.Other)
				{
					targetView = this.Toolbars.GetTheOtherView(targetView2);
				}
				if (targetView != targetView2)
				{
					CustomViewBase view = this.GetView(targetView);
					if (view != null)
					{
						focusedView.CopySelectionTo(view, verb);
					}
				}
			}
		}

		bool CaptureByExtraView(IList<byte[]> idls, TargetView targetView, BarCommandOptions opt)
		{
			if (idls != null && idls.Count > 0 && ExplorerManager.SanitizeForExtraView(ref idls))
			{
				if (this.Toolbars.IsExtraViewVisible(targetView))
				{
					if (opt.HasFlag(BarCommandOptions.Async))
					{
						Task.Factory.StartNew(delegate()
						{
							Thread.Sleep(100);
						}).ContinueWith(delegate(Task t)
						{
							this.Toolbars.GetExtraViewBar(targetView).InvokeCommand(new CommandInfo(BarCommand.NewTabs, idls, opt | BarCommandOptions.IgnoreModKeys));
							if (WindowUtil.BringExplorerToFront(this.hwndExplorer))
							{
								Application.DoEvents();
							}
							this.SetFocusTo((targetView == TargetView.Second) ? FocusableWindow.SecondView : FocusableWindow.ThirdView);
						}, TaskScheduler.FromCurrentSynchronizationContext());
						return true;
					}
					this.Toolbars.GetExtraViewBar(targetView).InvokeCommand(new CommandInfo(BarCommand.NewTabs, idls, opt | BarCommandOptions.IgnoreModKeys));
				}
				else
				{
					if (opt.HasFlag(BarCommandOptions.StartUpSelection))
					{
						this.StartUpSelectionPendingExtraView = true;
					}
					this.PendingFoldersExtraView = (from idl in idls
					select (ItemIDList)idl).ToList<ItemIDList>();
					this.Toolbars.ShowExtraView(targetView, true);
				}
				if (WindowUtil.BringExplorerToFront(this.hwndExplorer))
				{
					Application.DoEvents();
				}
				this.SetFocusTo((targetView == TargetView.Second) ? FocusableWindow.SecondView : FocusableWindow.ThirdView);
				return true;
			}
			return false;
		}

		bool CaptureByExtraView(IList<string> groups, BarCommandOptions opt, TargetView targetView)
		{
			if (groups != null && groups.Count > 0)
			{
				if (this.Toolbars.IsExtraViewVisible(targetView))
				{
					if (opt.HasFlag(BarCommandOptions.Async))
					{
						Task.Factory.StartNew(delegate()
						{
							Thread.Sleep(100);
						}).ContinueWith(delegate(Task t)
						{
							this.Toolbars.GetExtraViewBar(targetView).OpenCapturedGroups(groups, opt);
							if (WindowUtil.BringExplorerToFront(this.hwndExplorer))
							{
								Application.DoEvents();
							}
							this.SetFocusTo((targetView == TargetView.Second) ? FocusableWindow.SecondView : FocusableWindow.ThirdView);
						}, TaskScheduler.FromCurrentSynchronizationContext());
						return true;
					}
					this.Toolbars.GetExtraViewBar(targetView).OpenCapturedGroups(groups, opt);
				}
				else
				{
					this.PendingGroupsExtraView = groups;
					this.Toolbars.ShowExtraView(targetView, true);
				}
				if (WindowUtil.BringExplorerToFront(this.hwndExplorer))
				{
					Application.DoEvents();
				}
				this.SetFocusTo((targetView == TargetView.Second) ? FocusableWindow.SecondView : FocusableWindow.ThirdView);
				return true;
			}
			return false;
		}

		static bool SanitizeForExtraView(ref IList<byte[]> idls)
		{
			List<byte[]> list = new List<byte[]>();
			for (int i = 0; i < idls.Count; i++)
			{
				if (!QSecondViewBar.IsUnnavigatablePath((ItemIDList)idls[i]))
				{
					list.Add(idls[i]);
				}
			}
			idls = list;
			return idls.Count > 0;
		}

		static bool CommandWantView(CommandInfo info)
		{
			return info.Scripting || info.Command == BarCommand.Group || info.Command == BarCommand.NewTab || info.Command == BarCommand.NewTabAt || info.Command == BarCommand.ReplaceByGroup;
		}

		bool NavigateInPlaceExtraView(byte[] idl, BarCommandOptions opt, TargetView targetView)
		{
			if (!this.Toolbars.IsExtraViewVisible(targetView))
			{
				return false;
			}
			QSecondViewBar extraViewBar = this.Toolbars.GetExtraViewBar(targetView);
			if (extraViewBar.IsActiveTabNavigatable)
			{
				return false;
			}
			if (opt.HasFlag(BarCommandOptions.Async))
			{
				Task.Factory.StartNew(delegate()
				{
					Thread.Sleep(100);
				}).ContinueWith(delegate(Task t)
				{
					extraViewBar.InvokeCommand(new CommandInfo(BarCommand.CloneTab, BarCommandArg.Current, BarCommandOptions.Activate | BarCommandOptions.IgnoreModKeys)
					{
						IDL = idl
					});
					this.SetFocusTo((targetView == TargetView.Second) ? FocusableWindow.SecondView : FocusableWindow.ThirdView);
				}, TaskScheduler.FromCurrentSynchronizationContext());
			}
			else
			{
				extraViewBar.InvokeCommand(new CommandInfo(BarCommand.CloneTab, BarCommandArg.Current, BarCommandOptions.Activate | BarCommandOptions.IgnoreModKeys)
				{
					IDL = idl
				});
			}
			return true;
		}

		IntPtr ICommandInvokerWindow.CommandWindowHandle
		{
			get
			{
				return this.ExplorerHandle;
			}
		}

		public bool ShowWindow(SHOWWINDOW showWindow)
		{
			return PInvoke.ShowWindow(this.hwndExplorer, showWindow);
		}

		public void BringToFront()
		{
			if (this.fFirstNavigationComplete)
			{
				WindowUtil.BringExplorerToFront(this.hwndExplorer);
			}
		}

		public ExplorerWindowState WindowState
		{
			get
			{
				if (PInvoke.IsZoomed(this.hwndExplorer))
				{
					return ExplorerWindowState.Maximized;
				}
				if (PInvoke.IsIconic(this.hwndExplorer))
				{
					return ExplorerWindowState.Minimized;
				}
				if (this.IsInTray())
				{
					return ExplorerWindowState.MinimizedToTaskTray;
				}
				if (this.fHorizontalyMaximized)
				{
					return ExplorerWindowState.HorizontallyMaximized;
				}
				return ExplorerWindowState.Normal;
			}
		}

		public Rectangle Bounds
		{
			get
			{
				return PInvoke.GetWindowRect(this.hwndExplorer);
			}
		}

		void SetTopMost(bool fTopMost)
		{
			PInvoke.SetWindowPos(this.hwndExplorer, fTopMost ? W32.HWND_TOPMOST : W32.HWND_NOTOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
		}

		internal bool ToggleTopMost()
		{
			bool isTopMost = this.IsTopMost;
			this.SetTopMost(!isTopMost);
			Config.Set(Scts.ExplorerTopMost, !isTopMost);
			if (Config.Bool(Scts.SaveExplorerTopMost))
			{
				Config.Save();
			}
			return !isTopMost;
		}

		void MaximizeHorizontally(Screen screen)
		{
			if (screen == null)
			{
				screen = Screen.FromHandle(this.hwndExplorer);
			}
			Rectangle windowRect = PInvoke.GetWindowRect(this.hwndExplorer);
			Rectangle workingArea = screen.WorkingArea;
			if (this.fHorizontalyMaximized)
			{
				this.fHorizontalyMaximized = false;
				PInvoke.SetWindowPos(this.hwndExplorer, IntPtr.Zero, this.rctHorizontalyMaximizing.X, this.rctHorizontalyMaximizing.Y, this.rctHorizontalyMaximizing.Width, this.rctHorizontalyMaximizing.Height, SWP.NOZORDER);
				return;
			}
			if (windowRect.Y == workingArea.Y && windowRect.Bottom == workingArea.Bottom && !PInvoke.IsZoomed(this.hwndExplorer))
			{
				PInvoke.ShowWindow(this.hwndExplorer, SHOWWINDOW.SHOWMAXIMIZED);
				return;
			}
			this.rctHorizontalyMaximizing = windowRect;
			this.rctHorizontalyMaximized = new Rectangle(workingArea.X, windowRect.Y, workingArea.Width, windowRect.Height);
			PInvoke.SetWindowPos(this.hwndExplorer, IntPtr.Zero, workingArea.X, windowRect.Y, workingArea.Width, windowRect.Height, SWP.NOZORDER);
			this.fHorizontalyMaximized = true;
		}

		public bool IsTopMost
		{
			get
			{
				return WindowUtil.IsTopmost(this.hwndExplorer);
			}
		}

		public bool FocusListView(TargetView targetView = TargetView.Default)
		{
			CustomViewBase view = this.GetView(targetView);
			return view != null && IntPtr.Zero != PInvoke.SetFocus(WindowUtil.GetListView(view.ShellBrowser));
		}

		public bool FocusFolderTree()
		{
			IntPtr treeView = WindowUtil.GetTreeView(this.shellBrowser);
			return treeView != IntPtr.Zero && IntPtr.Zero != PInvoke.SetFocus(treeView);
		}

		public bool SetFocusTo(FocusableWindow window)
		{
			switch (window)
			{
			case FocusableWindow.FolderView:
				return this.FocusListView(TargetView.Default);
			case FocusableWindow.Tree:
				return this.FocusFolderTree();
			case FocusableWindow.Tab:
				if (this.Toolbars.IsTabBarAvailable)
				{
					this.Toolbars.TabBar.FocusBar();
					return true;
				}
				break;
			case FocusableWindow.VerticalBar:
				if (this.Toolbars.CommandBarVrtHandle != IntPtr.Zero)
				{
					this.ExpandToolbar(Toolbar.CommandBarVertical);
					PInvoke.SendMessage(this.Toolbars.CommandBarVrtHandle, 32771, IntPtr.Zero, IntPtr.Zero);
					return true;
				}
				break;
			case FocusableWindow.SearchBar:
				return IntPtr.Zero != PInvoke.SetFocus(WindowUtil.GetSearchBox(this.hwndExplorer));
			case FocusableWindow.FilterBox:
				return this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.FocusFilterBox());
			case FocusableWindow.AddressBar:
				PInvoke.PostMessage(this.hwndListView, 260, 68, 538968065);
				return true;
			case FocusableWindow.SecondView:
				if (this.Toolbars.IsSecondViewBarAvailable && this.Toolbars.SecondViewBar.IsActiveTabAvailable)
				{
					this.Toolbars.SecondViewBar.ActiveTab.View.Focus();
				}
				return true;
			case FocusableWindow.ThirdView:
				if (this.Toolbars.IsThirdViewBarAvailable && this.Toolbars.ThirdViewBar.IsActiveTabAvailable)
				{
					this.Toolbars.ThirdViewBar.ActiveTab.View.Focus();
				}
				return true;
			}
			return false;
		}

		bool FocusNextView()
		{
			if (this.View.Focused)
			{
				if (WindowUtil.EditInViewHasFocus(this.hwndListView, this.View.VistaLayout))
				{
					return false;
				}
				if (this.Toolbars.IsSecondViewBarTabAvailable)
				{
					this.Toolbars.SecondViewBar.ActiveTab.View.Focus();
					return true;
				}
				if (this.Toolbars.IsThirdViewBarTabAvailable)
				{
					this.Toolbars.ThirdViewBar.ActiveTab.View.Focus();
					return true;
				}
			}
			else if (this.Toolbars.IsSecondViewBarTabAvailable && this.Toolbars.SecondViewBar.ActiveTab.View.Focused)
			{
				if (WindowUtil.EditInViewHasFocus(this.Toolbars.SecondViewBar.ActiveTab.View.ListViewHandle, this.Toolbars.SecondViewBar.ActiveTab.View.VistaLayout))
				{
					return false;
				}
				if (this.Toolbars.IsThirdViewBarTabAvailable)
				{
					this.Toolbars.ThirdViewBar.ActiveTab.View.Focus();
					return true;
				}
				this.View.Focus();
				return true;
			}
			else if (this.Toolbars.IsThirdViewBarTabAvailable && this.Toolbars.ThirdViewBar.ActiveTab.View.Focused)
			{
				if (WindowUtil.EditInViewHasFocus(this.Toolbars.ThirdViewBar.ActiveTab.View.ListViewHandle, this.Toolbars.ThirdViewBar.ActiveTab.View.VistaLayout))
				{
					return false;
				}
				this.View.Focus();
				return true;
			}
			return false;
		}

		public bool InModal
		{
			get
			{
				return this.modalCounter > 0;
			}
			set
			{
				if (value)
				{
					this.modalCounter++;
					return;
				}
				this.modalCounter--;
				if (this.modalCounter < 0)
				{
					this.modalCounter = 0;
				}
			}
		}

		void InitializeWindow()
		{
			if (Config.Bool(Scts.SaveWindowTransparency) && Config.WindowAlpha < 255)
			{
				PInvoke.SetWindowLongPtr(this.hwndExplorer, GWL.EXSTYLE, PInvoke.Ptr_OP_OR(PInvoke.GetWindowLongPtr(this.hwndExplorer, GWL.EXSTYLE), 524288));
				PInvoke.SetLayeredWindowAttributes(this.hwndExplorer, 0, Config.WindowAlpha, 2);
			}
			if (Config.Bool(Scts.LockWindowSize))
			{
				PInvoke.SetWindowLongPtr(this.hwndExplorer, GWL.STYLE, PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(this.hwndExplorer, GWL.STYLE), 4294705151U));
			}
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
				{
					if (registryKey != null)
					{
						byte[] array = registryKey.GetValue("TabDroppedLocation") as byte[];
						if (array != null && array.Length == 8)
						{
							int[] array2 = RegistryUtil.ByteToInt32(array);
							if (array2 != null && array2.Length == 2)
							{
								this.MoveWindow(new Point(array2[0], array2[1]), 0, 0);
							}
						}
						else
						{
							byte[] array3 = registryKey.GetValue("PreferredScreenBounds") as byte[];
							if (array3 != null && array3.Length == 16)
							{
								int[] array4 = RegistryUtil.ByteToInt32(array3);
								if (array4 != null && array4.Length == 4)
								{
									this.MoveWindowToScreen(new Rectangle(array4[0], array4[1], array4[2], array4[3]));
								}
							}
						}
						registryKey.SetValue("PreferredScreenBounds", new byte[0]);
						registryKey.SetValue("TabDroppedLocation", new byte[0]);
					}
				}
			}
			catch (Exception)
			{
			}
			this.ResetShrinkTimers(ShrinkTimerModes.None);
		}

		public bool FirstNavigationComplete
		{
			get
			{
				return this.fFirstNavigationComplete;
			}
		}

		public void SetWindowTransparency(bool fPlus)
		{
			if (IntPtr.Zero == PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(this.hwndExplorer, GWL.EXSTYLE), 524288))
			{
				if (fPlus)
				{
					return;
				}
				PInvoke.SetWindowLongPtr(this.hwndExplorer, GWL.EXSTYLE, PInvoke.Ptr_OP_OR(PInvoke.GetWindowLongPtr(this.hwndExplorer, GWL.EXSTYLE), 524288));
				PInvoke.SetLayeredWindowAttributes(this.hwndExplorer, 0, byte.MaxValue, 2);
			}
			byte bAlpha;
			int num;
			int num2;
			if (PInvoke.GetLayeredWindowAttributes(this.hwndExplorer, out num, out bAlpha, out num2))
			{
				if (fPlus)
				{
					bAlpha = (byte)Math.Min(255, (int)(bAlpha + 12));
				}
				else
				{
					bAlpha = (byte)Math.Max(20, (int)(bAlpha - 12));
				}
				PInvoke.SetLayeredWindowAttributes(this.hwndExplorer, 0, bAlpha, 2);
				this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
				{
					BandObject bandObject = cco as BandObject;
					if (bandObject != null)
					{
						PInvoke.SendMessage(bandObject.Handle, 32770, (IntPtr)((int)bAlpha), IntPtr.Zero);
					}
				});
				if (bAlpha == 255)
				{
					PInvoke.SetWindowLongPtr(this.hwndExplorer, GWL.EXSTYLE, PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(this.hwndExplorer, GWL.EXSTYLE), -524289));
				}
			}
		}

		bool SetFocusOnOpening()
		{
			int val = Config.Get(Scts.FocusOnStartUp);
			int num = Config.Get(Scts.CapturingView);
			if (num > 0 && val == 0)
			{
				val = ((num == 1) ? 4 : 5);
			}
			if (val == 0)
			{
				return false;
			}
			bool fResult = true;
			Task.Factory.StartNew(delegate()
			{
				Thread.Sleep(250);
			}).ContinueWith(delegate(Task t)
			{
				try
				{
					switch (val)
					{
					case 1:
						fResult = this.SetFocusTo(FocusableWindow.Tree);
						break;
					case 2:
						fResult = this.SetFocusTo(FocusableWindow.AddressBar);
						break;
					case 3:
						fResult = this.SetFocusTo(FocusableWindow.SearchBar);
						break;
					case 4:
						fResult = this.SetFocusTo(FocusableWindow.SecondView);
						break;
					case 5:
						fResult = this.SetFocusTo(FocusableWindow.ThirdView);
						break;
					}
				}
				catch (Exception)
				{
				}
			}, TaskScheduler.FromCurrentSynchronizationContext());
			return fResult;
		}

		public void MergeAll()
		{
			this.RestoreFromTray();
			ExplorerManager.fMergingAllWindow = true;
			foreach (ExplorerManager explorerManager in InstanceManager.ExplorerManagerInstances)
			{
				if (explorerManager != this)
				{
					if (this.Toolbars.IsTabBarAvailable && explorerManager.Toolbars.IsTabBarAvailable)
					{
						this.Toolbars.TabBar.MergeFrom(explorerManager.Toolbars.TabBar);
					}
					if (this.Toolbars.IsSecondViewBarTabAvailable && explorerManager.Toolbars.IsSecondViewBarTabAvailable)
					{
						this.Toolbars.SecondViewBar.MergeFrom(explorerManager.Toolbars.SecondViewBar);
					}
					if (this.Toolbars.IsThirdViewBarTabAvailable && explorerManager.Toolbars.IsThirdViewBarTabAvailable)
					{
						this.Toolbars.ThirdViewBar.MergeFrom(explorerManager.Toolbars.ThirdViewBar);
					}
					WindowUtil.CloseExplorer(explorerManager.ExplorerHandle, WMCLOSEARG.CloseWindowWithoutSaving);
				}
			}
		}

		void ShowCurrentHistoryMenu()
		{
			if (this.Toolbars.IsTabBarAvailable)
			{
				if (this.Toolbars.TabBar.TabManager.IsActiveTabAvailable)
				{
					this.Toolbars.TabBar.ShowCurrentHistoryMenu();
					return;
				}
			}
			else
			{
				QUIAutomation.PressToolbarButton(WindowUtil.GetTravelToolbar(this.hwndExplorer), "Item 258");
			}
		}

		bool OnTabKeyWhileRenaming(bool fShift)
		{
			IntPtr focus = PInvoke.GetFocus();
			if (focus != IntPtr.Zero)
			{
				using (IMEDetector imedetector = new IMEDetector(focus))
				{
					if (imedetector.IsOpen)
					{
						return false;
					}
				}
				if (this.View.OnTabKeyWhileRenaming(focus, fShift))
				{
					return true;
				}
				if (this.Toolbars.IsSecondViewBarTabAvailable && this.Toolbars.SecondViewBar.ActiveTab.View.OnTabKeyWhileRenaming(focus, fShift))
				{
					return true;
				}
				if (this.Toolbars.IsThirdViewBarTabAvailable && this.Toolbars.ThirdViewBar.ActiveTab.View.OnTabKeyWhileRenaming(focus, fShift))
				{
					return true;
				}
				return false;
			}
			return false;
		}

		bool OnTabKeyOnEdit()
		{
			IntPtr focus = PInvoke.GetFocus();
			if (focus != IntPtr.Zero)
			{
				TextBox textBox = Control.FromHandle(focus) as TextBox;
				if (textBox != null && textBox.AcceptsTab)
				{
					textBox.SelectedText = '\t'.ToString();
					return true;
				}
			}
			return false;
		}

		unsafe void OnWindowPosChanging(WINDOWPOS* wp)
		{
			if (!wp->flags.HasFlag(SWP.NOSIZE) && wp->x > -32000)
			{
				Rectangle bounds = this.Bounds;
				if (bounds.X > -32000 && (bounds.Width != wp->cx || bounds.Height != wp->cy))
				{
					this.extraViewResizer.OnExplorerResizing(new Size(wp->cx, wp->cy), bounds.Size, wp->flags.HasFlag(SWP.STATECHANGED), wp->flags.HasFlag(SWP.SHOWWINDOW));
				}
			}
		}

		void OnExplorerActivating()
		{
			this.RegisterPrimaryExplorerManager(false);
			this.RestoreFromTray();
		}

		void OnExplorerDeactivating(Message msg)
		{
			this.View.HidePreviewTip(true);
			PreviewTip.Suppress();
			this.View.HideSubDirTip(false, false, true);
			this.HideTabSwitcher(false);
			if (this.ExplorerManagerEvent != null)
			{
				this.ExplorerManagerEvent(this, new ExplorerManagerEventArgs(ExplorerManagerEventKind.WindowDeactivated, msg, null));
			}
		}

		TargetView PreviousActiveTargetView { get; set; }

		public int Dpi { get; set; }

		void NotifyDpiChange(int oldDpi)
		{
			this.Toolbars.AllBandObjects.ForEach(delegate(BandObject bo)
			{
				bo.NotifyDpiChanged(oldDpi, ExplorerManager.WindowDpi);
			});
		}

		public Rebar Rebar
		{
			get
			{
				if (this.rebar == null)
				{
					this.rebar = new Rebar(this.bandSite, this.hwndRebar);
				}
				return this.rebar;
			}
		}

		public bool IsFolderTreeVisible
		{
			get
			{
				IntPtr hWnd;
				return this.shellBrowser.GetControlWindow(3U, out hWnd) == 0 && PInvoke.IsWindowVisible(hWnd);
			}
		}

		public bool NowTogglingTabBar { get; set; }

		public bool IsToolbarVisible(Toolbar toolbar)
		{
			switch (toolbar)
			{
			case Toolbar.TabBar:
				return this.Toolbars.IsTabBarVisible;
			case Toolbar.CommandBar1:
				return this.Toolbars.IsCommandBar1stVisible;
			case Toolbar.CommandBar2:
				return this.Toolbars.IsCommandBar2ndVisible;
			case Toolbar.CommandBarVertical:
				return this.Toolbars.IsCommandBarVrtVisible;
			case Toolbar.BottomTabBar:
				return this.Toolbars.IsBottomTabBarVisible;
			case Toolbar.SecondViewBar:
				return this.Toolbars.IsSecondViewBarVisible;
			case Toolbar.ThirdViewBar:
				return this.Toolbars.IsThirdViewBarVisible;
			}
			return false;
		}

		bool CommandBarKeyTargetExist
		{
			get
			{
				return this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.DropdownHasKeyFocus);
			}
		}

		public static bool TabBarEnabled
		{
			get
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						return RegistryUtil.GetValueSafe<int>(registryKey, "TabBarEnabled", 0) != 0;
					}
				}
				return false;
			}
			set
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
				{
					if (registryKey != null)
					{
						registryKey.SetValue("TabBarEnabled", value ? 1 : 0);
					}
				}
			}
		}

		public IntPtr RebarWindow
		{
			get
			{
				return this.hwndRebar;
			}
		}

		public void OnTabBarEnabledChanged()
		{
			ExplorerManager.RefreshStaticVerbs();
			QGroupOpener.InitializeUser();
		}

		public void OnCommandBarItemsCreated(ICommandControlOwner commandControlOwner)
		{
			this.SyncTabBarAndCommandBars(BuiltinButtonRefreshes.TravelBack | BuiltinButtonRefreshes.TravelForward | BuiltinButtonRefreshes.CloseLeft | BuiltinButtonRefreshes.CloseRight | BuiltinButtonRefreshes.CloseAllButActive | BuiltinButtonRefreshes.CloseActive | BuiltinButtonRefreshes.Topmost | BuiltinButtonRefreshes.DisableGoUpOneLevel | BuiltinButtonRefreshes.CloseWindow, BuiltinButtonRefreshSource.All, commandControlOwner);
		}

		public void SyncTabBarAndCommandBars(BuiltinButtonRefreshes mask, BuiltinButtonRefreshSource source = BuiltinButtonRefreshSource.All, ICommandControlOwner commandBarSpec = null)
		{
			if (source.HasFlag(BuiltinButtonRefreshSource.Default))
			{
				BuiltinButtonRefreshes flags;
				if (this.Toolbars.IsTabBarAvailable)
				{
					flags = this.Toolbars.TabBar.MakeSyncFlagsFromMask(mask);
				}
				else
				{
					mask |= BuiltinButtonRefreshes.NoTabBar;
					flags = this.MakeSyncFlagsFromMaskWithoutTabBar(mask);
				}
				this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
				{
					if (commandBarSpec == null || commandBarSpec == cco)
					{
						cco.RefreshBarState(flags, mask, BuiltinButtonRefreshSource.Default);
					}
				});
			}
			if (source.HasFlag(BuiltinButtonRefreshSource.Second) && this.Toolbars.IsSecondViewBarAvailable)
			{
				BuiltinButtonRefreshes flags = this.Toolbars.SecondViewBar.MakeSyncFlagsFromMask(mask);
				this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
				{
					if (commandBarSpec == null || commandBarSpec == cco)
					{
						cco.RefreshBarState(flags, mask, BuiltinButtonRefreshSource.Second);
					}
				});
			}
			if (source.HasFlag(BuiltinButtonRefreshSource.Third) && this.Toolbars.IsThirdViewBarAvailable)
			{
				BuiltinButtonRefreshes flags = this.Toolbars.ThirdViewBar.MakeSyncFlagsFromMask(mask);
				this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
				{
					if (commandBarSpec == null || commandBarSpec == cco)
					{
						cco.RefreshBarState(flags, mask, BuiltinButtonRefreshSource.Third);
					}
				});
			}
		}

		BuiltinButtonRefreshes MakeSyncFlagsFromMaskWithoutTabBar(BuiltinButtonRefreshes mask)
		{
			BuiltinButtonRefreshes builtinButtonRefreshes = (BuiltinButtonRefreshes)0;
			builtinButtonRefreshes |= BuiltinButtonRefreshes.CloseActive;
			if (mask.HasFlag(BuiltinButtonRefreshes.CloseWindow))
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.CloseWindow;
			}
			if (this.IsTopMost)
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.Topmost;
			}
			if (mask.HasFlag(BuiltinButtonRefreshes.DisableGoUpOneLevel) && this.View.ItemIDList.IsRoot)
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.DisableGoUpOneLevel;
			}
			return builtinButtonRefreshes;
		}

		public void OpenInTabBar(IList<byte[]> idls, TargetView targetView, BarCommandOptions opt)
		{
			if (targetView == TargetView.Default)
			{
				if (this.Toolbars.IsTabBarVisible)
				{
					if (opt.HasFlag(BarCommandOptions.Async))
					{
						Task.Factory.StartNew(delegate()
						{
							Thread.Sleep(100);
						}).ContinueWith(delegate(Task t)
						{
							this.InvokeCommand(new CommandInfo(BarCommand.NewTabs, idls, opt | BarCommandOptions.IgnoreModKeys));
							this.BringToFront();
						}, TaskScheduler.FromCurrentSynchronizationContext());
						return;
					}
					this.InvokeCommand(new CommandInfo(BarCommand.NewTabs, idls, opt | BarCommandOptions.IgnoreModKeys));
				}
				else
				{
					this.PendingFoldersDefault = idls.ToItemIDList().ToList<ItemIDList>();
					this.Toolbars.Show(Config.Bool(Scts.TabBarPriority) ? Toolbar.BottomTabBar : Toolbar.TabBar, true, false);
				}
				this.BringToFront();
				return;
			}
			this.CaptureByExtraView(idls, targetView, opt);
		}

		void OpenGroupsInTabBar(string[] groups, BarCommandOptions options, TargetView targetView)
		{
			if (targetView == TargetView.Default)
			{
				if (this.Toolbars.IsTabBarVisible)
				{
					if (options.HasFlag(BarCommandOptions.Async))
					{
						Task.Factory.StartNew(delegate()
						{
							Thread.Sleep(100);
						}).ContinueWith(delegate(Task t)
						{
							this.InvokeCommand(new CommandInfo(BarCommand.Group, groups, BarCommandOptions.IgnoreModKeys));
							this.BringToFront();
						}, TaskScheduler.FromCurrentSynchronizationContext());
						return;
					}
					this.InvokeCommand(new CommandInfo(BarCommand.Group, groups, BarCommandOptions.IgnoreModKeys));
				}
				else
				{
					this.PendingGroupsDefault = groups;
					this.Toolbars.Show(Config.Bool(Scts.TabBarPriority) ? Toolbar.BottomTabBar : Toolbar.TabBar, true, false);
				}
				this.BringToFront();
				return;
			}
			this.CaptureByExtraView(groups, options, targetView);
		}

		public string SearchBoxText
		{
			get
			{
				return QUIAutomation.GetSearchBoxText(WindowUtil.GetSearchBox(this.hwndExplorer));
			}
			set
			{
				QUIAutomation.SetSearchBoxText(WindowUtil.GetSearchBox(this.hwndExplorer), value);
			}
		}

		public IEnumerable<QTabItem> AllTabs(TargetView tvFirst = TargetView.Default)
		{
			bool fDefaultComplete = false;
			if (tvFirst != TargetView.Second)
			{
				if (tvFirst != TargetView.Third)
				{
					foreach (QTabItem qtabItem in this.enumTabs(TargetView.Default))
					{
						yield return qtabItem;
					}
					IEnumerator<QTabItem> enumerator = null;
					fDefaultComplete = true;
				}
				else
				{
					foreach (QTabItem qtabItem2 in this.enumTabs(TargetView.Third))
					{
						yield return qtabItem2;
					}
					IEnumerator<QTabItem> enumerator = null;
				}
			}
			else
			{
				foreach (QTabItem qtabItem3 in this.enumTabs(TargetView.Second))
				{
					yield return qtabItem3;
				}
				IEnumerator<QTabItem> enumerator = null;
			}
			if (!fDefaultComplete)
			{
				foreach (QTabItem qtabItem4 in this.enumTabs(TargetView.Default))
				{
					yield return qtabItem4;
				}
				IEnumerator<QTabItem> enumerator = null;
			}
			if (tvFirst != TargetView.Second)
			{
				foreach (QTabItem qtabItem5 in this.enumTabs(TargetView.Second))
				{
					yield return qtabItem5;
				}
				IEnumerator<QTabItem> enumerator = null;
			}
			if (tvFirst != TargetView.Third)
			{
				foreach (QTabItem qtabItem6 in this.enumTabs(TargetView.Third))
				{
					yield return qtabItem6;
				}
				IEnumerator<QTabItem> enumerator = null;
			}
			yield break;
			yield break;
		}

		IEnumerable<QTabItem> enumTabs(TargetView targetView)
		{
			TabBarBase tabBar = this.Toolbars.GetTabBar(targetView, false);
			if (tabBar != null)
			{
				return tabBar.TabManager.Items;
			}
			return Enumerable.Empty<QTabItem>();
		}

		bool IsNavigationWindow(IntPtr hwnd, out NavigationPane navigationPane)
		{
			navigationPane = null;
			if (hwnd != IntPtr.Zero)
			{
				if (hwnd == this.NavigationPane.Handle)
				{
					navigationPane = this.NavigationPane;
					return true;
				}
				QSecondViewBar secondViewBar = this.toolbarManager.SecondViewBar;
				IntPtr? intPtr;
				if (secondViewBar == null)
				{
					intPtr = null;
				}
				else
				{
					CustomViewBase activeView = secondViewBar.ActiveView;
					if (activeView == null)
					{
						intPtr = null;
					}
					else
					{
						NavigationPane navigationPane2 = activeView.NavigationPane;
						intPtr = ((navigationPane2 != null) ? new IntPtr?(navigationPane2.Handle) : null);
					}
				}
				if (hwnd == intPtr)
				{
					navigationPane = this.toolbarManager.SecondViewBar.ActiveView.NavigationPane;
					return true;
				}
				QThirdViewBar thirdViewBar = this.toolbarManager.ThirdViewBar;
				IntPtr? intPtr2;
				if (thirdViewBar == null)
				{
					intPtr2 = null;
				}
				else
				{
					CustomViewBase activeView2 = thirdViewBar.ActiveView;
					if (activeView2 == null)
					{
						intPtr2 = null;
					}
					else
					{
						NavigationPane navigationPane3 = activeView2.NavigationPane;
						intPtr2 = ((navigationPane3 != null) ? new IntPtr?(navigationPane3.Handle) : null);
					}
				}
				if (hwnd == intPtr2)
				{
					navigationPane = this.toolbarManager.ThirdViewBar.ActiveView.NavigationPane;
					return true;
				}
			}
			return false;
		}

		bool IsNavigationWindowHasFocus(out NavigationPane navigationPane)
		{
			navigationPane = null;
			if (this.NavigationPane.Focused)
			{
				navigationPane = this.NavigationPane;
				return true;
			}
			bool flag = true;
			QSecondViewBar secondViewBar = this.toolbarManager.SecondViewBar;
			bool? flag2;
			if (secondViewBar == null)
			{
				flag2 = null;
			}
			else
			{
				CustomViewBase activeView = secondViewBar.ActiveView;
				if (activeView == null)
				{
					flag2 = null;
				}
				else
				{
					NavigationPane navigationPane2 = activeView.NavigationPane;
					flag2 = ((navigationPane2 != null) ? new bool?(navigationPane2.Focused) : null);
				}
			}
			bool? flag3 = flag2;
			if (flag == flag3.GetValueOrDefault() & flag3 != null)
			{
				navigationPane = this.toolbarManager.SecondViewBar.ActiveView.NavigationPane;
				return true;
			}
			bool flag4 = true;
			QThirdViewBar thirdViewBar = this.toolbarManager.ThirdViewBar;
			bool? flag5;
			if (thirdViewBar == null)
			{
				flag5 = null;
			}
			else
			{
				CustomViewBase activeView2 = thirdViewBar.ActiveView;
				if (activeView2 == null)
				{
					flag5 = null;
				}
				else
				{
					NavigationPane navigationPane3 = activeView2.NavigationPane;
					flag5 = ((navigationPane3 != null) ? new bool?(navigationPane3.Focused) : null);
				}
			}
			flag3 = flag5;
			if (flag4 == flag3.GetValueOrDefault() & flag3 != null)
			{
				navigationPane = this.toolbarManager.ThirdViewBar.ActiveView.NavigationPane;
				return true;
			}
			return false;
		}

		void SaveCurrentBandLayout()
		{
			try
			{
				if (this.bandSite != null && !this.AnyToolbarShrunken)
				{
					using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar\\BandLayout"))
					{
						Dictionary<int, Dictionary<int, REBARBANDINFO>> dictionary = ExplorerManager.createBandInfoDic(this.hwndRebar);
						int[] array = new int[dictionary.Keys.Count];
						dictionary.Keys.CopyTo(array, 0);
						Array.Sort<int>(array);
						for (int i = 0; i < array.Length; i++)
						{
							Dictionary<int, REBARBANDINFO> dictionary2 = dictionary[array[i]];
							int[] array2 = new int[dictionary2.Keys.Count];
							dictionary2.Keys.CopyTo(array2, 0);
							Array.Sort<int>(array2);
							for (int j = 0; j < array2.Length; j++)
							{
								REBARBANDINFO rebarbandinfo = dictionary2[array2[j]];
								object obj = null;
								try
								{
									if (this.bandSite.GetBandObject(rebarbandinfo.wID, COMGUIDS.IID_IDeskBand, out obj) == 0)
									{
										BandObject bandObject = obj as BandObject;
										if (bandObject == null || bandObject.Visible)
										{
											IPersistStream persistStream = obj as IPersistStream;
											Guid guid;
											if (persistStream != null && persistStream.GetClassID(out guid) == 0)
											{
												ExplorerManager.SaveBandLayout(registryKey, guid.ToString("B"), i, j);
											}
										}
									}
								}
								catch (Exception)
								{
								}
								finally
								{
									QMarshal.ReleaseComObject(obj);
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		int GetBandLayoutFromID(int id)
		{
			if (this.bandSite != null)
			{
				object obj = null;
				try
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("BandLayout", false, true))
					{
						if (registryKey != null)
						{
							if (this.bandSite.GetBandObject(id, COMGUIDS.IID_IMenuBand, out obj) == 0)
							{
								return RegistryUtil.GetValueSafe<int>(registryKey, "Menu Bar", 0);
							}
							if (this.bandSite.GetBandObject(id, COMGUIDS.IID_IDeskBand, out obj) == 0)
							{
								IPersistStream persistStream = obj as IPersistStream;
								Guid guid;
								if (persistStream != null && persistStream.GetClassID(out guid) == 0)
								{
									return RegistryUtil.GetValueSafe<int>(registryKey, guid.ToString("B"), 0);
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
					QMarshal.ReleaseComObject(obj);
				}
				return -1;
			}
			return -1;
		}

		[Conditional("DBUG")]
		public void ClearBandLayout(Guid guid)
		{
		}

		static void SaveBandLayout(RegistryKey rk, string keyName, int row, int index)
		{
			if (rk != null)
			{
				rk.SetValue(keyName, row << 16 | (index & 65535));
			}
		}

		unsafe static Dictionary<int, Dictionary<int, REBARBANDINFO>> createBandInfoDic(IntPtr hwndRebar)
		{
			Dictionary<int, Dictionary<int, REBARBANDINFO>> dictionary = new Dictionary<int, Dictionary<int, REBARBANDINFO>>();
			REBARBANDINFO* ptr;
			RECT* ptr2;
			int num;
			checked
			{
				ptr = stackalloc REBARBANDINFO[unchecked((UIntPtr)1) * (UIntPtr)sizeof(REBARBANDINFO)];
				ptr->cbSize = sizeof(REBARBANDINFO);
				ptr->fMask = 272;
				ptr2 = stackalloc RECT[unchecked((UIntPtr)1) * (UIntPtr)sizeof(RECT)];
				num = (int)PInvoke.SendMessage(hwndRebar, 1036, IntPtr.Zero, IntPtr.Zero);
			}
			for (int i = 0; i < num; i++)
			{
				PInvoke.SendMessage(hwndRebar, 1052, i, (void*)ptr);
				PInvoke.SendMessage(hwndRebar, 1033, i, (void*)ptr2);
				if (!dictionary.ContainsKey(ptr2->top))
				{
					dictionary.Add(ptr2->top, new Dictionary<int, REBARBANDINFO>());
				}
				dictionary[ptr2->top][ptr2->left] = *ptr;
			}
			return dictionary;
		}

		public int GetCurrentLayoutFromID(int id)
		{
			this.SaveCurrentBandLayout();
			return this.GetBandLayoutFromID(id);
		}

		void SaveExtraBarRatios()
		{
			bool isSecondViewBarVisible = this.Toolbars.IsSecondViewBarVisible;
			bool isThirdViewBarVisible = this.Toolbars.IsThirdViewBarVisible;
			if (isSecondViewBarVisible || isThirdViewBarVisible)
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, true))
				{
					if (isSecondViewBarVisible)
					{
						float f = Math.Max(0.1f, (float)this.Toolbars.SecondViewBar.BaseBarSize / (float)this.Bounds.Height);
						registryKey.SetValue("ExtraViewWidthRatio2nd", Config.SingleToStrng(f));
					}
					if (isThirdViewBarVisible)
					{
						float f2 = Math.Max(0.1f, (float)this.Toolbars.ThirdViewBar.BaseBarSize / (float)this.Bounds.Width);
						registryKey.SetValue("ExtraViewWidthRatio3rd", Config.SingleToStrng(f2));
					}
				}
			}
		}

		public void ResetShrinkTimers(ShrinkTimerModes mode)
		{
			if (mode.HasFlag(ShrinkTimerModes.Horizontal) && this.timerShrinkStart != null)
			{
				this.timerShrinkStart.Enabled = false;
			}
			if (mode.HasFlag(ShrinkTimerModes.Vertical) && this.timerVerticalBarShrinkStart != null)
			{
				this.timerVerticalBarShrinkStart.Enabled = false;
			}
			if (mode.HasFlag(ShrinkTimerModes.Bottom) && this.timerBottomBarShrinkStart != null)
			{
				this.timerBottomBarShrinkStart.Enabled = false;
			}
			if (ExplorerManager.AnyToolbarAutoHide || ExplorerManager.VerticalBarAutoHide || ExplorerManager.BottomBarAutoHide)
			{
				if (this.timerPollingShrinkToolbar == null)
				{
					this.timerPollingShrinkToolbar = new System.Windows.Forms.Timer(this.components);
					this.timerPollingShrinkToolbar.Interval = 333;
					this.timerPollingShrinkToolbar.Tick += this.timerPollingShrinkToolbar_Tick;
				}
				this.timerPollingShrinkToolbar.Enabled = true;
				return;
			}
			if (this.timerPollingShrinkToolbar != null)
			{
				this.timerPollingShrinkToolbar.Enabled = false;
			}
		}

		public void ShrinkHorizontalToolbars(bool fManual)
		{
			this.ResetShrinkTimers(ShrinkTimerModes.Horizontal);
			if (!this.ToolbarsAreShrunken)
			{
				this.ToolbarsAreShrunken = true;
				this.HideTipsForShrinking();
				bool flag;
				bool flag2;
				bool flag3;
				this.GetUnshrinkableToolbars(out flag, out flag2, out flag3);
				bool anyToolbarAutoHide = ExplorerManager.AnyToolbarAutoHide;
				if (this.Toolbars.IsTabBarAvailable && !this.Toolbars.TabBar.IsBottomBar && (anyToolbarAutoHide ? (!flag && Config.Bool(Scts.AutoHideTabBar) && (!Config.Bool(Scts.ShrinkTabBarOnlyWhenSoleTab) || this.Toolbars.TabBar.TabItems.Count == 1)) : fManual))
				{
					this.Toolbars.TabBar.Shrink();
				}
				if (this.Toolbars.IsCommandBar1stAvailable && (anyToolbarAutoHide ? (!flag2 && Config.Bool(Scts.AutoHideCommandBar1st)) : fManual))
				{
					this.Toolbars.CommandBar1st.Shrink();
				}
				if (this.Toolbars.IsCommandBar2ndAvailable && (anyToolbarAutoHide ? (!flag3 && Config.Bool(Scts.AutoHideCommandBar2nd)) : fManual))
				{
					this.Toolbars.CommandBar2nd.Shrink();
				}
			}
			this.fHorizontalToolbarShrinkPending = false;
		}

		public void ExpandHorizontalToolbars()
		{
			this.ResetShrinkTimers(ShrinkTimerModes.Horizontal);
			if (this.ToolbarsAreShrunken)
			{
				this.ToolbarsAreShrunken = false;
				this.HideTipsForShrinking();
				if (this.Toolbars.IsTabBarAvailable && !this.Toolbars.TabBar.IsBottomBar)
				{
					this.Toolbars.TabBar.Expand();
				}
				if (this.Toolbars.IsCommandBar1stAvailable)
				{
					this.Toolbars.CommandBar1st.Expand();
				}
				if (this.Toolbars.IsCommandBar2ndAvailable)
				{
					this.Toolbars.CommandBar2nd.Expand();
				}
			}
		}

		public void ShrinkToolbar(Toolbar toolbar)
		{
			if (toolbar == Toolbar.CommandBarVertical)
			{
				this.ResetShrinkTimers(ShrinkTimerModes.Vertical);
				if (!this.VerticalBarShrunken)
				{
					this.VerticalBarShrunken = true;
					this.Toolbars.Show(Toolbar.CommandBarVertical, false, false);
				}
				this.fVerticalBarShrinkPending = false;
				return;
			}
			if (toolbar == Toolbar.BottomTabBar)
			{
				this.ResetShrinkTimers(ShrinkTimerModes.Bottom);
				this.HideTipsForShrinking();
				if (!this.BottomBarShrunken)
				{
					this.BottomBarShrunken = true;
					if (this.Toolbars.IsTabBarAvailable && this.Toolbars.TabBar.IsBottomBar)
					{
						this.Toolbars.TabBar.Shrink();
					}
				}
				this.fBottomBarShrinkPending = false;
				return;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			this.GetUnshrinkableToolbars(out flag, out flag2, out flag3);
			switch (toolbar)
			{
			case Toolbar.TabBar:
				if (!flag && this.Toolbars.IsTabBarAvailable && !this.Toolbars.TabBar.IsBottomBar)
				{
					this.ResetShrinkTimers(ShrinkTimerModes.Horizontal);
					this.Toolbars.TabBar.Shrink();
				}
				break;
			case Toolbar.CommandBar1:
				if (!flag2 && this.Toolbars.IsCommandBar1stAvailable)
				{
					this.ResetShrinkTimers(ShrinkTimerModes.Horizontal);
					this.Toolbars.CommandBar1st.Shrink();
				}
				break;
			case Toolbar.CommandBar2:
				if (!flag3 && this.Toolbars.IsCommandBar2ndAvailable)
				{
					this.ResetShrinkTimers(ShrinkTimerModes.Horizontal);
					this.Toolbars.CommandBar2nd.Shrink();
				}
				break;
			}
			this.ToolbarsAreShrunken = this.AnyToolbarShrunken;
		}

		public void ShrinkBottomTabBarAuto()
		{
			if (!Config.Bool(Scts.ShrinkBtmBarOnlyWhenSoleTab) || (this.Toolbars.IsTabBarAvailable && this.Toolbars.TabBar.IsBottomBar && this.Toolbars.TabBar.TabItems.Count == 1))
			{
				this.ShrinkToolbar(Toolbar.BottomTabBar);
			}
		}

		public void ExpandToolbar(Toolbar toolbar)
		{
			if (toolbar == Toolbar.CommandBarVertical)
			{
				this.ResetShrinkTimers(ShrinkTimerModes.Vertical);
				if (this.VerticalBarShrunken)
				{
					this.VerticalBarShrunken = false;
					this.HideTipsForShrinking();
					this.Toolbars.Show(Toolbar.CommandBarVertical, true, false);
					return;
				}
			}
			else if (toolbar == Toolbar.BottomTabBar)
			{
				this.ResetShrinkTimers(ShrinkTimerModes.Bottom);
				if (this.BottomBarShrunken)
				{
					this.BottomBarShrunken = false;
					this.HideTipsForShrinking();
					if (this.Toolbars.IsTabBarAvailable && this.Toolbars.TabBar.IsBottomBar)
					{
						this.Toolbars.TabBar.Expand();
						return;
					}
				}
			}
			else
			{
				this.ResetShrinkTimers(ShrinkTimerModes.Horizontal);
				this.HideTipsForShrinking();
				switch (toolbar)
				{
				case Toolbar.TabBar:
					if (this.Toolbars.IsTabBarAvailable && !this.Toolbars.TabBar.IsBottomBar)
					{
						this.Toolbars.TabBar.Expand();
					}
					break;
				case Toolbar.CommandBar1:
					if (this.Toolbars.IsCommandBar1stAvailable)
					{
						this.Toolbars.CommandBar1st.Expand();
					}
					break;
				case Toolbar.CommandBar2:
					if (this.Toolbars.IsCommandBar2ndAvailable)
					{
						this.Toolbars.CommandBar2nd.Expand();
					}
					break;
				}
				this.ToolbarsAreShrunken = this.AnyToolbarShrunken;
			}
		}

		void ExpandToolbarsOnMaximized()
		{
			if (Config.Bool(Scts.ExpandToolbarsMaximizedWnd))
			{
				Action expandToolbarsOnMaximizedCore = delegate()
				{
					if (this.ToolbarsAreShrunken)
					{
						this.ExpandHorizontalToolbars();
					}
					if (this.VerticalBarShrunken)
					{
						this.ExpandToolbar(Toolbar.CommandBarVertical);
					}
					if (this.BottomBarShrunken)
					{
						this.ExpandToolbar(Toolbar.BottomTabBar);
					}
				};
				if (!Config.Bool(Scts.ExtraViewNoKeepViewRatio))
				{
					if (this.timerExpandTimerOnMaximized == null)
					{
						this.timerExpandTimerOnMaximized = new System.Windows.Forms.Timer(this.components);
						this.timerExpandTimerOnMaximized.Interval = 750;
						this.timerExpandTimerOnMaximized.Tick += delegate(object e, EventArgs sender)
						{
							this.timerExpandTimerOnMaximized.Stop();
							expandToolbarsOnMaximizedCore();
						};
					}
					this.timerExpandTimerOnMaximized.Start();
					return;
				}
				expandToolbarsOnMaximizedCore();
			}
		}

		public void UpdateToolbarShrink(Toolbar toolbar, bool fShrink)
		{
			if (fShrink)
			{
				this.ShrinkToolbar(toolbar);
				return;
			}
			this.ExpandToolbar(toolbar);
		}

		void GetUnshrinkableToolbars(out bool fTabBar, out bool fButtonBar, out bool fHVersatileBar)
		{
			fTabBar = false;
			fButtonBar = false;
			fHVersatileBar = false;
			Type[] array = new Type[]
			{
				typeof(QTTabBarClass),
				typeof(QCommandBar),
				typeof(QCommandBar2nd)
			};
			int[] array2 = new int[]
			{
				-1,
				-1,
				-1
			};
			bool[] array3 = new bool[]
			{
				Config.Bool(Scts.AutoHideTabBar),
				Config.Bool(Scts.AutoHideCommandBar1st),
				Config.Bool(Scts.AutoHideCommandBar2nd)
			};
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("BandLayout", false, false))
			{
				if (registryKey != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						array2[i] = RegistryUtil.GetValueSafe<int>(registryKey, array[i].GUID.ToString("B"), -1);
					}
				}
			}
			fTabBar = ((array2[1] != -1 && !array3[1] && array2[1] >> 16 == array2[0] >> 16) || (array2[2] != -1 && !array3[2] && array2[2] >> 16 == array2[0] >> 16));
			fButtonBar = ((array2[0] != -1 && !array3[0] && array2[0] >> 16 == array2[1] >> 16) || (array2[2] != -1 && !array3[2] && array2[2] >> 16 == array2[1] >> 16));
			fHVersatileBar = ((array2[0] != -1 && !array3[0] && array2[0] >> 16 == array2[2] >> 16) || (array2[1] != -1 && !array3[1] && array2[1] >> 16 == array2[2] >> 16));
		}

		void HideTipsForShrinking()
		{
			this.View.HideSubDirTip(true, false, false);
			this.View.HideGhostTip();
			this.View.HidePreviewTip(true);
		}

		public bool ToolbarsAreShrunken { get; set; }

		public bool VerticalBarShrunken { get; set; }

		public bool BottomBarShrunken { get; set; }

		public static bool AnyToolbarAutoHide
		{
			get
			{
				return Config.Bool(Scts.AutoHideTabBar) || Config.Bool(Scts.AutoHideCommandBar1st) || Config.Bool(Scts.AutoHideCommandBar2nd);
			}
		}

		static bool VerticalBarAutoHide
		{
			get
			{
				return Config.Bool(Scts.CommandBar_VerticalEnabled) && Config.Bool(Scts.AutoHideCommandBarV);
			}
		}

		static bool BottomBarAutoHide
		{
			get
			{
				return Config.Bool(Scts.BottomTabBarEnabled) && Config.Bool(Scts.AutoHideBottomTabBar);
			}
		}

		bool AnyToolbarShrunken
		{
			get
			{
				return (this.Toolbars.IsTabBarAvailable && !this.Toolbars.IsBottomTabBarAvailable && this.Toolbars.TabBar.Shrunken) || (this.Toolbars.IsCommandBar1stAvailable && this.Toolbars.CommandBar1st.Shrunken) || (this.Toolbars.IsCommandBar2ndAvailable && this.Toolbars.CommandBar2nd.Shrunken);
			}
		}

		bool AllToolbarShrunken
		{
			get
			{
				return (!this.Toolbars.IsTabBarAvailable || this.Toolbars.IsBottomTabBarAvailable || !Config.Bool(Scts.AutoHideTabBar) || this.Toolbars.TabBar.Shrunken) && (!this.Toolbars.IsCommandBar1stAvailable || !Config.Bool(Scts.AutoHideCommandBar1st) || this.Toolbars.CommandBar1st.Shrunken) && (!this.Toolbars.IsCommandBar2ndAvailable || !Config.Bool(Scts.AutoHideCommandBar2nd) || this.Toolbars.CommandBar2nd.Shrunken);
			}
		}

		public void ToggleAutoHideMode()
		{
			bool flag = !ExplorerManager.AnyToolbarAutoHide;
			Config.Set(Scts.AutoHideTabBar, flag);
			Config.Set(Scts.AutoHideCommandBar1st, flag);
			Config.Set(Scts.AutoHideCommandBar2nd, flag);
			Config.Sync();
			this.ResetShrinkTimers(ShrinkTimerModes.Horizontal);
			if (!flag)
			{
				this.ExpandHorizontalToolbars();
			}
		}

		public void ToggleVerticalAutoHideMode()
		{
			if (Config.Bool(Scts.CommandBar_VerticalEnabled))
			{
				Config.Set(Scts.AutoHideCommandBarV, !Config.Bool(Scts.AutoHideCommandBarV));
				Config.Sync();
				this.ResetShrinkTimers(ShrinkTimerModes.Vertical);
			}
		}

		public void ToggleBottomAutoHideMode()
		{
			if (Config.Bool(Scts.BottomTabBarEnabled))
			{
				Config.Set(Scts.AutoHideBottomTabBar, !Config.Bool(Scts.AutoHideBottomTabBar));
				Config.Sync();
				this.ResetShrinkTimers(ShrinkTimerModes.Bottom);
			}
		}

		void timerPollingShrinkToolbar_Tick(object sender, EventArgs e)
		{
			Point mousePosition = Control.MousePosition;
			if ((this.timerShrinkStart == null || !this.timerShrinkStart.Enabled) && ExplorerManager.AnyToolbarAutoHide)
			{
				if (!this.ToolbarsAreShrunken)
				{
					if (!this.NoShrink && !this.FocusKeepsToolbarVisible(ShrinkTimerModes.Horizontal) && !this.MouseCursorKeepsToolbarVisible(mousePosition))
					{
						this.StartWaitForShrinking(true);
					}
				}
				else if (!this.NoExpand && this.MouseCursorExpandsToolbar(mousePosition))
				{
					this.StartWaitForShrinking(false);
				}
			}
			if ((this.timerVerticalBarShrinkStart == null || !this.timerVerticalBarShrinkStart.Enabled) && ExplorerManager.VerticalBarAutoHide)
			{
				if (!this.VerticalBarShrunken)
				{
					if (!this.NoShrink && !this.FocusKeepsToolbarVisible(ShrinkTimerModes.Vertical) && !this.MouseCursorKeepsVerticalBarVisible(mousePosition))
					{
						this.StartWaitForVerticalbarShrinking(true);
					}
				}
				else if (!this.NoExpand && this.MouseCursorExpandsVerticalBar(mousePosition))
				{
					this.StartWaitForVerticalbarShrinking(false);
				}
			}
			if ((this.timerBottomBarShrinkStart == null || !this.timerBottomBarShrinkStart.Enabled) && ExplorerManager.BottomBarAutoHide)
			{
				if (!this.BottomBarShrunken)
				{
					if (!this.NoShrink && !this.FocusKeepsToolbarVisible(ShrinkTimerModes.Bottom) && !this.MouseCursorKeepsBottomBarVisible(mousePosition))
					{
						this.StartWaitForBottomBarShrinking(true);
						return;
					}
				}
				else if (!this.NoExpand && this.MouseCursorExpandsBottomBar(mousePosition))
				{
					this.StartWaitForBottomBarShrinking(false);
				}
			}
		}

		void StartWaitForShrinking(bool fShrink)
		{
			if (this.timerShrinkStart == null)
			{
				this.timerShrinkStart = new System.Windows.Forms.Timer(this.components);
				this.timerShrinkStart.Tick += this.timerShrinkStart_Tick;
			}
			this.timerShrinkStart.Interval = (fShrink ? Config.AutoHideToolbarDelay : Config.AutoShowToolbarDelay);
			this.timerShrinkStart.Restart();
		}

		void StartWaitForVerticalbarShrinking(bool fShrink)
		{
			if (this.timerVerticalBarShrinkStart == null)
			{
				this.timerVerticalBarShrinkStart = new System.Windows.Forms.Timer(this.components);
				this.timerVerticalBarShrinkStart.Tick += this.timerVerticalBarShrinkStart_Tick;
			}
			this.timerVerticalBarShrinkStart.Interval = (fShrink ? Config.AutoHideToolbarDelay : Config.AutoShowToolbarDelay);
			this.timerVerticalBarShrinkStart.Enabled = false;
			this.timerVerticalBarShrinkStart.Enabled = true;
		}

		void StartWaitForBottomBarShrinking(bool fShrink)
		{
			if (this.timerBottomBarShrinkStart == null)
			{
				this.timerBottomBarShrinkStart = new System.Windows.Forms.Timer(this.components);
				this.timerBottomBarShrinkStart.Tick += this.timerBottomBarShrinkStart_Tick;
			}
			this.timerBottomBarShrinkStart.Interval = (fShrink ? Config.AutoHideToolbarDelay : Config.AutoShowToolbarDelay);
			this.timerBottomBarShrinkStart.Enabled = false;
			this.timerBottomBarShrinkStart.Enabled = true;
		}

		void timerShrinkStart_Tick(object sender, EventArgs e)
		{
			this.timerShrinkStart.Enabled = false;
			ExplorerManager.FOLDERBAND_HEIGHT = WindowUtil.GetFolderBandHeight(this.hwndShellTab);
			Point mousePosition = Control.MousePosition;
			if (!this.ToolbarsAreShrunken)
			{
				if (!this.NoShrink && !this.FocusKeepsToolbarVisible(ShrinkTimerModes.Horizontal) && !this.MouseCursorKeepsToolbarVisible(mousePosition))
				{
					bool flag = ExplorerManager.VerticalBarAutoHide && !this.VerticalBarShrunken;
					bool flag2 = ExplorerManager.BottomBarAutoHide && !this.BottomBarShrunken;
					if ((flag && flag2 && (!this.fVerticalBarShrinkPending || !this.fBottomBarShrinkPending)) || (flag && !flag2 && !this.fVerticalBarShrinkPending) || (!flag && flag2 && !this.fBottomBarShrinkPending))
					{
						this.fHorizontalToolbarShrinkPending = true;
						return;
					}
					this.ShrinkHorizontalToolbars(false);
					if (this.fVerticalBarShrinkPending)
					{
						this.ShrinkToolbar(Toolbar.CommandBarVertical);
					}
					if (this.fBottomBarShrinkPending)
					{
						this.ShrinkBottomTabBarAuto();
						return;
					}
				}
			}
			else if (!this.NoExpand && this.MouseCursorExpandsToolbar(mousePosition))
			{
				this.ExpandHorizontalToolbars();
			}
		}

		void timerVerticalBarShrinkStart_Tick(object sender, EventArgs e)
		{
			this.timerVerticalBarShrinkStart.Enabled = false;
			Point mousePosition = Control.MousePosition;
			if (!this.VerticalBarShrunken)
			{
				if (!this.NoShrink && !this.FocusKeepsToolbarVisible(ShrinkTimerModes.Vertical) && !this.MouseCursorKeepsVerticalBarVisible(mousePosition))
				{
					bool flag = ExplorerManager.AnyToolbarAutoHide && !this.ToolbarsAreShrunken;
					bool flag2 = ExplorerManager.BottomBarAutoHide && !this.BottomBarShrunken;
					if ((flag && flag2 && (!this.fHorizontalToolbarShrinkPending || !this.fBottomBarShrinkPending)) || (flag && !flag2 && !this.fHorizontalToolbarShrinkPending) || (!flag && flag2 && !this.fBottomBarShrinkPending))
					{
						this.fVerticalBarShrinkPending = true;
						return;
					}
					this.ShrinkToolbar(Toolbar.CommandBarVertical);
					if (this.fHorizontalToolbarShrinkPending)
					{
						this.ShrinkHorizontalToolbars(false);
					}
					if (this.fBottomBarShrinkPending)
					{
						this.ShrinkBottomTabBarAuto();
						return;
					}
				}
			}
			else if (!this.NoExpand && this.MouseCursorExpandsVerticalBar(mousePosition))
			{
				this.ExpandToolbar(Toolbar.CommandBarVertical);
			}
		}

		void timerBottomBarShrinkStart_Tick(object sender, EventArgs e)
		{
			this.timerBottomBarShrinkStart.Enabled = false;
			Point mousePosition = Control.MousePosition;
			if (!this.BottomBarShrunken)
			{
				if (!this.NoShrink && !this.FocusKeepsToolbarVisible(ShrinkTimerModes.Bottom) && !this.MouseCursorKeepsBottomBarVisible(mousePosition))
				{
					bool flag = ExplorerManager.AnyToolbarAutoHide && !this.ToolbarsAreShrunken;
					bool flag2 = ExplorerManager.VerticalBarAutoHide && !this.VerticalBarShrunken;
					if ((flag && flag2 && (!this.fHorizontalToolbarShrinkPending || !this.fVerticalBarShrinkPending)) || (flag && !flag2 && !this.fHorizontalToolbarShrinkPending) || (!flag && flag2 && !this.fVerticalBarShrinkPending))
					{
						this.fBottomBarShrinkPending = true;
						return;
					}
					this.ShrinkBottomTabBarAuto();
					if (this.fHorizontalToolbarShrinkPending)
					{
						this.ShrinkHorizontalToolbars(false);
					}
					if (this.fVerticalBarShrinkPending)
					{
						this.ShrinkToolbar(Toolbar.CommandBarVertical);
						return;
					}
				}
			}
			else if (!this.NoExpand && this.MouseCursorExpandsBottomBar(mousePosition))
			{
				this.ExpandToolbar(Toolbar.BottomTabBar);
			}
		}

		bool NoShrink
		{
			get
			{
				return this.StopShrinkToolbars || (Config.Bool(Scts.ExpandToolbarsMaximizedWnd) && PInvoke.IsZoomed(this.hwndExplorer)) || PInvoke.GetCapture() != IntPtr.Zero || Control.MouseButtons != MouseButtons.None || MenuUtility.Visible;
			}
		}

		bool NoExpand
		{
			get
			{
				return Config.Bool(Scts.NoAutoShowToolbars) || (Control.MouseButtons == MouseButtons.None && MenuUtility.Visible);
			}
		}

		public bool StopShrinkToolbars { get; set; }

		bool FocusKeepsToolbarVisible(ShrinkTimerModes mode)
		{
			switch (mode)
			{
			case ShrinkTimerModes.Horizontal:
				return (Config.Bool(Scts.AutoHideTabBar) && this.Toolbars.IsTabBarAvailable && this.Toolbars.TabBar.ContainsFocus) || (Config.Bool(Scts.AutoHideCommandBar1st) && this.Toolbars.IsCommandBar1stAvailable && this.Toolbars.CommandBar1st.ContainsFocus) || (Config.Bool(Scts.AutoHideCommandBar2nd) && this.Toolbars.IsCommandBar2ndAvailable && this.Toolbars.CommandBar2nd.ContainsFocus);
			case ShrinkTimerModes.Vertical:
				return Config.Bool(Scts.AutoHideCommandBarV) && this.Toolbars.IsCommandBarVrtAvailable && this.Toolbars.CommandBarVrt.ContainsFocus;
			case ShrinkTimerModes.Bottom:
				return Config.Bool(Scts.AutoHideBottomTabBar) && this.Toolbars.IsBottomTabBarAvailable && this.Toolbars.TabBar.ContainsFocus;
			}
			return false;
		}

		bool MouseCursorKeepsToolbarVisible(Point pntMouse)
		{
			Rectangle windowRect = PInvoke.GetWindowRect(this.hwndShellTab);
			Rectangle windowRect2 = PInvoke.GetWindowRect(this.hwndExplorer);
			Rectangle windowRect3 = PInvoke.GetWindowRect(this.hwndRebar);
			if (QEnvironment.LaterThan7)
			{
				return windowRect.Left < pntMouse.X && pntMouse.X < windowRect.Right && windowRect2.Top < pntMouse.Y && pntMouse.Y < windowRect3.Bottom && this.MouseCursorIsOnThreadWindow(pntMouse);
			}
			return windowRect.Left < pntMouse.X && pntMouse.X < windowRect.Right && windowRect2.Top < pntMouse.Y && pntMouse.Y < windowRect.Top + windowRect3.Height + ExplorerManager.FOLDERBAND_HEIGHT && this.MouseCursorIsOnThreadWindow(pntMouse);
		}

		bool MouseCursorExpandsToolbar(Point pntMouse)
		{
			Rectangle windowRect = PInvoke.GetWindowRect(this.hwndShellTab);
			Rectangle windowRect2 = PInvoke.GetWindowRect(this.hwndRebar);
			if (this.Toolbars.IsCommandBarVrtAvailable && this.Toolbars.CommandBarVrt.RebarRect.Contains(pntMouse))
			{
				return false;
			}
			if (QEnvironment.LaterThan7)
			{
				Rectangle windowRect3 = PInvoke.GetWindowRect(this.hwndAddressBandRoot);
				return windowRect.Left < pntMouse.X && pntMouse.X < windowRect.Right && windowRect3.Top < pntMouse.Y && pntMouse.Y < windowRect2.Bottom && this.MouseCursorIsOnThreadWindow(pntMouse) && !this.MouseCursorIsOnHorizontalToolbarPrivateArea(pntMouse);
			}
			return windowRect.Left < pntMouse.X && pntMouse.X < windowRect.Right && windowRect.Top < pntMouse.Y && pntMouse.Y < windowRect.Top + windowRect2.Height + ExplorerManager.FOLDERBAND_HEIGHT && this.MouseCursorIsOnThreadWindow(pntMouse) && !this.MouseCursorIsOnHorizontalToolbarPrivateArea(pntMouse);
		}

		bool MouseCursorKeepsVerticalBarVisible(Point pntMouse)
		{
			return (WindowUtil.MouseCursorIsOnTheBorder(this.hwndExplorer, QEnvironment.RightToLeft ? 11 : 10, pntMouse) || WindowUtil.MouseCursorIsOnTheBorder(this.hwndExplorer, QEnvironment.RightToLeft ? 17 : 16, pntMouse) || (this.Toolbars.IsCommandBarVrtAvailable && this.Toolbars.CommandBarVrt.RebarRect.InflateBy(0, 0, Graphic.ScaleBy(ExplorerManager.WindowScaling, 8), 0).Contains(pntMouse))) && this.MouseCursorIsOnThreadWindow(pntMouse);
		}

		bool MouseCursorExpandsVerticalBar(Point pntMouse)
		{
			if (PInvoke.IsZoomed(this.hwndExplorer))
			{
				Point point = pntMouse;
				PInvoke.MapWindowPoints(IntPtr.Zero, this.hwndShellTab, ref point, 1);
				Rectangle windowRect = PInvoke.GetWindowRect(this.hwndShellTab);
				return (QEnvironment.RightToLeft ? (windowRect.Right - 4 < point.X && point.X < windowRect.Right) : (0 <= point.X && point.X < 4)) && 0 <= point.Y && point.Y < windowRect.Height && this.MouseCursorIsOnThreadWindow(pntMouse);
			}
			return (WindowUtil.MouseCursorIsOnTheBorder(this.hwndExplorer, QEnvironment.RightToLeft ? 11 : 10, pntMouse) || WindowUtil.MouseCursorIsOnTheBorder(this.hwndExplorer, QEnvironment.RightToLeft ? 17 : 16, pntMouse)) && this.MouseCursorIsOnThreadWindow(pntMouse);
		}

		bool MouseCursorKeepsBottomBarVisible(Point pntMouse)
		{
			return (WindowUtil.MouseCursorIsOnTheBorder(this.hwndExplorer, 15, pntMouse) || WindowUtil.MouseCursorIsOnTheBorder(this.hwndExplorer, 16, pntMouse) || WindowUtil.MouseCursorIsOnTheBorder(this.hwndExplorer, 17, pntMouse) || (this.Toolbars.IsBottomTabBarAvailable && (this.Toolbars.TabBar.RebarRect.Contains(pntMouse) || this.Toolbars.TabBar.BasebarRect.Contains(pntMouse) || this.MouseCursorIsOnBottomRegionButNotInListView(pntMouse))) || this.MouseCursorIsOnStatusBar(pntMouse)) && this.MouseCursorIsOnThreadWindow(pntMouse);
		}

		bool MouseCursorExpandsBottomBar(Point pntMouse)
		{
			if (PInvoke.IsZoomed(this.hwndExplorer))
			{
				Rectangle windowRect = PInvoke.GetWindowRect(this.hwndExplorer);
				Rectangle clientRect = PInvoke.GetClientRect(this.hwndExplorer);
				return ((windowRect.Left <= pntMouse.X && pntMouse.X < windowRect.Right && clientRect.Bottom + windowRect.Top - Graphic.ScaleBy(ExplorerManager.WindowScaling, 16) <= pntMouse.Y && pntMouse.Y < clientRect.Bottom + windowRect.Top) || this.MouseCursorIsOnStatusBar(pntMouse)) && this.MouseCursorIsOnThreadWindow(pntMouse);
			}
			return (WindowUtil.MouseCursorIsOnTheBorder(this.hwndExplorer, 15, pntMouse) || WindowUtil.MouseCursorIsOnTheBorder(this.hwndExplorer, 16, pntMouse) || WindowUtil.MouseCursorIsOnTheBorder(this.hwndExplorer, 17, pntMouse) || this.MouseCursorIsOnStatusBar(pntMouse) || (this.Toolbars.IsBottomTabBarAvailable && this.Toolbars.TabBar.BasebarRect.Contains(pntMouse))) && this.MouseCursorIsOnThreadWindow(pntMouse);
		}

		bool MouseCursorIsOnThreadWindow(Point pntMouse)
		{
			int num;
			return PInvoke.GetWindowThreadProcessId(PInvoke.WindowFromPoint(pntMouse), out num) == this.ThreadID && num == this.ProcessID;
		}

		bool MouseCursorIsOnStatusBar(Point pntMouse)
		{
			if (QEnvironment.IsWindows7)
			{
				IntPtr hWnd;
				return this.shellBrowser.GetControlWindow(1U, out hWnd) == 0 && PInvoke.GetWindowRect(hWnd).Contains(pntMouse);
			}
			Rectangle windowRect = PInvoke.GetWindowRect(WindowUtil.GetDUIViewWndClassName(this.shellBrowser));
			return windowRect.Left <= pntMouse.X && pntMouse.X <= windowRect.Right && windowRect.Bottom - Graphic.ScaleBy(ExplorerManager.WindowScaling, 24) <= pntMouse.Y && pntMouse.Y <= windowRect.Bottom;
		}

		bool MouseCursorIsOnBottomRegionButNotInListView(Point pntMouse)
		{
			Rectangle windowRect = PInvoke.GetWindowRect(this.Toolbars.TabBarHandle);
			return this.hwndListView != IntPtr.Zero && windowRect.Left < pntMouse.X && pntMouse.X < windowRect.Right && PInvoke.GetWindowRect(this.hwndListView).Bottom < pntMouse.Y && pntMouse.Y < windowRect.Top;
		}

		bool MouseCursorIsOnHorizontalToolbarPrivateArea(Point pntMouse)
		{
			IntPtr intPtr = PInvoke.WindowFromPoint(pntMouse);
			if (intPtr != IntPtr.Zero)
			{
				Control control = Control.FromHandle(intPtr);
				if (control != null)
				{
					BandObject bandObject = control as BandObject;
					if (bandObject == null)
					{
						bandObject = (control.Parent as BandObject);
					}
					if (bandObject != null)
					{
						return bandObject.KeepOtherToolbarShrunken;
					}
				}
			}
			return false;
		}

		public void InitializeNavigationStatus(bool fForce)
		{
			if (!this.fFirstNavigationComplete || fForce)
			{
				this.fNowInitializingInstallation = true;
				using (ShellItem shellItem = this.View.ShellItem)
				{
					string text = shellItem.Path;
					if (string.IsNullOrEmpty(text))
					{
						text = shellItem.DisplayName;
					}
					this.View_NavigationComplete(this.View, new ExplorerBrowserNavigationEventArgs(shellItem, 0, text));
				}
				this.fNowInitializingInstallation = false;
			}
		}

		public bool Initializing
		{
			get
			{
				return this.fNowInitializingInstallation;
			}
		}

		public bool ExplorerIsComplete
		{
			get
			{
				return this.explorer != null && this.explorer.ReadyState == tagREADYSTATE.READYSTATE_COMPLETE;
			}
		}

		public ToolStripItem CommandBarDragStartItem { get; set; }

		public ToolStripItem CommandBarDragStartMenuItem { get; set; }

		public CommandBarType CommandBarDragStartSource { get; set; }

		public CommandBarType CommandBarDragStartMenuSource { get; set; }

		public bool ProcessingPendings
		{
			get
			{
				return this.fProcessingPendings;
			}
		}

		public void OpenOptionDialog(OptionDialogTab index = OptionDialogTab.NotSpecified)
		{
			if (!ExplorerManager.fNowOptionDialogOpening)
			{
				if (index != OptionDialogTab.NotSpecified)
				{
					OptionDialog.indexOptionsDialogTab = (int)index;
					OptionDialog.NoInnerTabIndex = true;
				}
				if (ExplorerManager.optionsDialog == null)
				{
					ExplorerManager.fNowOptionDialogOpening = true;
					this.fOptionDialogCreated = true;
					Thread thread = new Thread(new ThreadStart(this.openOptionDialogCore));
					thread.SetApartmentState(ApartmentState.STA);
					thread.IsBackground = true;
					thread.Start();
					return;
				}
				if (!ExplorerManager.optionsDialog.Disposing && !ExplorerManager.optionsDialog.IsDisposed && ExplorerManager.optionsDialog.IsHandleCreated)
				{
					ExplorerManager.optionsDialog.Invoke(new Action<OptionDialogTab>(this.odCallback_Activate), new object[]
					{
						index
					});
					OptionDialog.NoInnerTabIndex = false;
				}
			}
		}

		void openOptionDialogCore()
		{
			try
			{
				using (ExplorerManager.optionsDialog = new OptionDialog(this.pluginManager, new Action<OptionDialogCallbackInfo>(this.optionDialogCallback)))
				{
					ExplorerManager.fNowOptionDialogOpening = false;
					ExplorerManager.optionsDialog.ShowDialog();
				}
				ExplorerManager.optionsDialog = null;
				this.fOptionDialogCreated = false;
			}
			catch (Exception ex)
			{
				MessageBox.Show(((ex != null) ? ex.ToString() : null) ?? "");
			}
		}

		void optionDialogCallback(OptionDialogCallbackInfo info)
		{
			switch (info.CallBackKind)
			{
			case OptionCallbackKind.Apply:
				this.Invoke(new Action<OptionDialogCallbackInfo>(this.odCallback_RefreshOptions), new object[]
				{
					info
				});
				return;
			case OptionCallbackKind.OK:
				ExplorerManager.optionsDialog = null;
				this.Invoke(new Action<OptionDialogCallbackInfo>(this.odCallback_RefreshOptions), new object[]
				{
					info
				});
				return;
			case OptionCallbackKind.Cancel:
				return;
			case OptionCallbackKind.PluginOption:
				this.BeginInvoke(new Action<OptionDialogCallbackInfo>(this.odCallback_PluginOption), new object[]
				{
					info
				});
				return;
			case OptionCallbackKind.AutoCompleteSourceCleared:
				this.BeginInvoke(new Action(this.odCallback_AutoCompleteSourcesCleared), null);
				return;
			case OptionCallbackKind.ConfigFileLoaded:
				ExplorerManager.optionsDialog = null;
				this.Invoke(new Action<OptionDialogCallbackInfo>(this.odCallback_ConfigLoaded), new object[]
				{
					info
				});
				return;
			default:
				return;
			}
		}

		void odCallback_PluginOption(OptionDialogCallbackInfo info)
		{
			if (!this.InModal)
			{
				WindowUtil.BringExplorerToFront(this.hwndExplorer);
				Plugin plugin;
				if ((!this.pluginManager.TryGetPlugin(info.PluginID, out plugin) && !PluginManager.TryGetStaticPlugin(info.PluginID, out plugin)) || plugin == null || plugin.Instance == null)
				{
					return;
				}
				try
				{
					plugin.Instance.OnOption();
					return;
				}
				catch (Exception ex)
				{
					PluginManager.HandlePluginException(ex, this.hwndExplorer, info.PluginID, "Open plugin option.");
					DebugUtil.AppendToCriticalExceptionLog(ex, "Error at Plugin: " + info.PluginID);
					return;
				}
			}
			SystemSounds.Beep.Play();
		}

		void odCallback_RefreshOptions(OptionDialogCallbackInfo info)
		{
			ExplorerManager.RefreshProcess(true, info.ReBarBackgroundColorChanged, info.LanguageFileChanged);
			InstanceManager.SyncProcesses(32772, IntPtr.Zero, IntPtr.Zero, true);
			InstanceManager.SyncProcesses(32774, IntPtr.Zero, IntPtr.Zero, true);
			InstanceManager.SyncProcesses(32775, IntPtr.Zero, IntPtr.Zero, false);
			InstanceManager.SyncProcesses(32769, info.ReBarBackgroundColorChanged ? ((IntPtr)1) : IntPtr.Zero, info.LanguageFileChanged ? ((IntPtr)1) : IntPtr.Zero, true);
			IntPtr desktopToolWindow = WindowUtil.GetDesktopToolWindow();
			if (desktopToolWindow != IntPtr.Zero)
			{
				PInvoke.PostMessage(desktopToolWindow, 32768, IntPtr.Zero, info.LanguageFileChanged ? ((IntPtr)1) : IntPtr.Zero);
			}
			if (MessageListenerWindow.IsKeyFinderVisible)
			{
				PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32786, IntPtr.Zero, IntPtr.Zero);
			}
			QGroupOpener.InitializeUser();
			ExplorerProcessCaptor.InitializeUser();
			CommandButtonFile.InitializeUser();
		}

		void odCallback_ConfigLoaded(OptionDialogCallbackInfo info)
		{
			info.ReBarBackgroundColorChanged = (info.LanguageFileChanged = true);
			this.odCallback_RefreshOptions(info);
			InstanceManager.SyncProcesses(32797, IntPtr.Zero, IntPtr.Zero, false);
		}

		void odCallback_AutoCompleteSourcesCleared()
		{
			this.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.ClearFilterBoxAutoCompleteSource());
			new QAutoCompleteSource("FileRenamerFind", 0).Clear();
			new QAutoCompleteSource("FileRenamerReplace", 0).Clear();
		}

		static void RefreshProcess(bool fPrimaryProcess, bool fReBarBackgroundColorTurnedOff, bool fLanguageFileChanged)
		{
			ExplorerManager.refreshProcessInfo = new RefreshProcessInfo(fReBarBackgroundColorTurnedOff);
			if (fLanguageFileChanged)
			{
				StringResources.Initialize();
			}
			RecentTabManager.RefreshAllowDuplication();
			if (fReBarBackgroundColorTurnedOff)
			{
				ExplorerManager.DefaultRebarCOLORREF = -1;
			}
			ViewColorManager.Initialize();
			if (fPrimaryProcess)
			{
				ShellExtHelper.SaveStringResources();
				ExplorerManager.RefreshStaticVerbs();
				ViewColorManager.InstallShellExtension(Config.Bool(Scts.ViewVistaLayout) && !Config.Bool(Scts.ViewDisableExtendedColor) && Config.Bool(Scts.ViewEnableColorShellExt));
				IntPtr desktopToolWindow = WindowUtil.GetDesktopToolWindow();
				if (desktopToolWindow != IntPtr.Zero)
				{
					PInvoke.SendMessage(desktopToolWindow, 32770, 0, 0);
				}
			}
			else
			{
				UserEvents.Initialize();
				WindowCaptureManager.Initialize(true);
			}
			if (RendererProvider.Initialize())
			{
				ExplorerManager.refreshProcessInfo.MenuRendererChanged = true;
				if (fPrimaryProcess)
				{
					IntPtr desktopHwnd = WindowUtil.GetDesktopHwnd();
					if (desktopHwnd != IntPtr.Zero)
					{
						PInvoke.PostMessage(desktopHwnd, RegisteredMessage.InvokeInDesktopThread, 2, 0);
					}
				}
			}
			foreach (IntPtr hWnd in InstanceManager.ExplorerManagers())
			{
				PInvoke.SendNotifyMessage(hWnd, 48647, IntPtr.Zero, IntPtr.Zero);
			}
		}

		void RefreshThread()
		{
			ExplorerManager.watermarkImageCache.Clear();
			if (ExplorerManager.refreshProcessInfo.ReBarBackgroundColorTurnedOff && ExplorerManager.DefaultRebarCOLORREF != -1)
			{
				PInvoke.SendMessage(this.hwndRebar, 1043, IntPtr.Zero, (IntPtr)ExplorerManager.DefaultRebarCOLORREF);
			}
			else if (Config.Bool(Scts.RebarBackgroundColor))
			{
				if (ExplorerManager.DefaultRebarCOLORREF == -1)
				{
					ExplorerManager.DefaultRebarCOLORREF = (int)((long)PInvoke.SendMessage(this.hwndRebar, 1044, IntPtr.Zero, IntPtr.Zero));
				}
				PInvoke.SendMessage(this.hwndRebar, 1043, IntPtr.Zero, (IntPtr)MCR.MakeCOLORREF(Config.RebarBackgroundColor));
			}
			if (Config.Bool(Scts.RebarBackgroundImage) && this.toolbarImageHelper != null)
			{
				this.toolbarImageHelper.CreateRebarImage();
			}
			if ((Config.Bool(Scts.RebarBackgroundColor) || Config.Bool(Scts.RebarBackgroundImage)) && this.rebarWindowSubclass == null)
			{
				this.rebarWindowSubclass = new WindowSubclass(this.hwndRebar, new WindowSubclass.SubclassingProcedure(this.rebarSubclassProc));
			}
			IntPtr windowLongPtr = PInvoke.GetWindowLongPtr(this.hwndRebar, GWL.HWNDPARENT);
			if (windowLongPtr != IntPtr.Zero)
			{
				PInvoke.RedrawWindow(windowLongPtr, IntPtr.Zero, IntPtr.Zero, RDW.INVALIDATE | RDW.VALIDATE | RDW.ALLCHILDREN | RDW.ERASENOW);
			}
			this.ResetShrinkTimers(ShrinkTimerModes.All);
			if (this.Toolbars.IsTabBarAvailable)
			{
				this.Toolbars.TabBar.RefreshTabBar();
				if (QEnvironment.LaterThan7)
				{
					this.Toolbars.TabBar.RefreshThemeColors();
				}
				if (this.Toolbars.IsBottomTabBarAvailable)
				{
					this.UpdateToolbarShrink(Toolbar.BottomTabBar, Config.Bool(Scts.AutoHideBottomTabBar) && (!Config.Bool(Scts.ShrinkBtmBarOnlyWhenSoleTab) || this.Toolbars.TabBar.TabItems.Count == 1));
				}
				else
				{
					this.UpdateToolbarShrink(Toolbar.TabBar, Config.Bool(Scts.AutoHideTabBar) && (!Config.Bool(Scts.ShrinkTabBarOnlyWhenSoleTab) || this.Toolbars.TabBar.TabItems.Count == 1));
				}
			}
			if (this.Toolbars.IsCommandBar1stAvailable)
			{
				this.UpdateToolbarShrink(Toolbar.CommandBar1, Config.Bool(Scts.AutoHideCommandBar1st));
				if (QEnvironment.LaterThan7)
				{
					this.Toolbars.CommandBar1st.RefreshThemeColors();
				}
			}
			if (this.Toolbars.IsCommandBar2ndAvailable)
			{
				this.UpdateToolbarShrink(Toolbar.CommandBar2, Config.Bool(Scts.AutoHideCommandBar2nd));
				if (QEnvironment.LaterThan7)
				{
					this.Toolbars.CommandBar2nd.RefreshThemeColors();
				}
			}
			if (this.Toolbars.IsSecondViewBarAvailable)
			{
				this.Toolbars.SecondViewBar.RefreshOptions();
				if (QEnvironment.LaterThan7)
				{
					this.Toolbars.SecondViewBar.RefreshThemeColors();
				}
			}
			if (this.Toolbars.IsThirdViewBarAvailable)
			{
				this.Toolbars.ThirdViewBar.RefreshOptions();
				if (QEnvironment.LaterThan7)
				{
					this.Toolbars.ThirdViewBar.RefreshThemeColors();
				}
			}
			if (Config.Bool(Scts.CommandBar_VerticalEnabled))
			{
				if (this.Toolbars.IsCommandBarVrtAvailable)
				{
					((ICommandControlOwner)this.Toolbars.CommandBarVrt).RefreshVerticalBar();
				}
				if (this.Toolbars.IsThirdViewBarAvailable && Config.Get(Scts.ExtraViewVisibleMode3rd) == 2)
				{
					((ICommandControlOwner)this.Toolbars.ThirdViewBar).RefreshVerticalBar();
				}
				if (this.Toolbars.IsCommandBarVrtVisible)
				{
					this.UpdateToolbarShrink(Toolbar.CommandBarVertical, Config.Bool(Scts.AutoHideCommandBarV));
				}
				else if (Config.Bool(Scts.AutoHideCommandBarV))
				{
					this.VerticalBarShrunken = true;
				}
				else
				{
					this.VerticalBarShrunken = false;
					this.Toolbars.Show(Toolbar.CommandBarVertical, true, false);
				}
			}
			if (Config.Bool(Scts.LockWindowSize))
			{
				PInvoke.SetWindowLongPtr(this.hwndExplorer, GWL.STYLE, PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(this.hwndExplorer, GWL.STYLE), 4294705151U));
			}
			else
			{
				PInvoke.SetWindowLongPtr(this.hwndExplorer, GWL.STYLE, PInvoke.Ptr_OP_OR(PInvoke.GetWindowLongPtr(this.hwndExplorer, GWL.STYLE), 262144U));
			}
			if (this.shellFolderView != null)
			{
				IFolderViewOptions folderViewOptions = this.shellBrowser as IFolderViewOptions;
				if (folderViewOptions != null)
				{
					folderViewOptions.SetFolderViewOptions(FOLDERVIEWOPTIONS.FVO_VISTALAYOUT, Config.Bool(Scts.ViewVistaLayout) ? FOLDERVIEWOPTIONS.FVO_VISTALAYOUT : FOLDERVIEWOPTIONS.FVO_DEFAULT);
				}
				bool flag = (this.shellFolderView.FolderFlags & 25165824U) == 0U;
				if (flag ^ (Config.Bool(Scts.ViewVistaLayout) && Config.Bool(Scts.AlwaysColumnHeader)))
				{
					if (!flag)
					{
						this.shellFolderView.FolderFlags &= 4269801471U;
					}
					else
					{
						this.shellFolderView.FolderFlags |= 16777216U;
					}
				}
				if (this.View.VistaLayout && Config.Bool(Scts.ViewVistaLayout))
				{
					this.AllViews(delegate(CustomViewBase v)
					{
						v.FullRowSelect = !Config.Bool(Scts.ViewNoFullRowSelect);
						v.RefreshColumnWidth(true);
					});
					this.RefreshAllWatermarsk(IntPtr.Zero);
					this.InvokeCommand(BarCommand.Refresh1, TargetView.Default);
				}
			}
			this.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
			{
				cco.RefreshInstance(CommandBarSyncGenres.Items | CommandBarSyncGenres.Plugins);
			});
			if (this.tabSwitcher != null)
			{
				this.tabSwitcher.Dispose();
				this.tabSwitcher = null;
			}
			if (ExplorerManager.refreshProcessInfo.MenuRendererChanged)
			{
				this.pluginManager.FireEvent(new PluginEventInfo(PluginEvents.MenuRendererChanged, null));
			}
			this.pluginManager.FireEvent(new PluginEventInfo(PluginEvents.SettingsChanged, 0, null, null));
			this.fTreeViewColorPending = true;
			this.TrySetTreeColors(Config.Bool(Scts.FolderTreeForeColorEnabled), Config.Bool(Scts.FolderTreeBackColorEnabled));
			this.AllViews(delegate(CustomViewBase v)
			{
				v.RefreshColors();
			});
		}

		void odCallback_Activate(OptionDialogTab index)
		{
			if (ExplorerManager.optionsDialog.WindowState == FormWindowState.Minimized)
			{
				ExplorerManager.optionsDialog.WindowState = FormWindowState.Normal;
			}
			else
			{
				ExplorerManager.optionsDialog.Activate();
			}
			if (index != OptionDialogTab.NotSpecified)
			{
				ExplorerManager.optionsDialog.SelectTab(OptionDialog.indexOptionsDialogTab);
			}
		}

		void odCallback_Close()
		{
			ExplorerManager.optionsDialog.OwnerWindowClosing();
		}

		void odCallback_NotifyViewColor()
		{
			ExplorerManager.optionsDialog.InitializeViewExtColors();
		}

		void RefreshAllWatermarsk(IntPtr pidl)
		{
			IShellFolder sf = null;
			try
			{
				PInvoke.SHGetDesktopFolder(out sf);
				this.AllViews(delegate(CustomViewBase v)
				{
					using (ShellItem shellItem = v.ShellItem)
					{
						if (pidl == IntPtr.Zero || ShellMethods.CompareIDs(shellItem.PIDL, pidl, sf))
						{
							v.RefreshViewWatermark(false);
						}
					}
				});
			}
			finally
			{
				if (sf != null)
				{
					Marshal.ReleaseComObject(sf);
				}
			}
		}

		static void RefreshStaticVerbs()
		{
			if (Config.Bool(Scts.NoFolderVerbs))
			{
				ShellExtHelper.InstallFolderStaticVerbs(false);
				ShellExtHelper.ActivateFolderStaticVerbs(false);
				return;
			}
			ShellExtHelper.InstallFolderStaticVerbs(true);
			ShellExtHelper.ActivateFolderStaticVerbs(!ExplorerManager.ToolbarManager.AllTabBarDisabled && Config.Bool(Scts.CaptureWindow));
		}

		public void SendToTasktray()
		{
			ExplorerManager.sendToTaskTrayCore(this, false);
		}

		public void RestoreFromTray()
		{
			if (ExplorerManager.dicNotifyIcon != null && ExplorerManager.dicNotifyIcon.ContainsKey(this))
			{
				ExplorerManager.sendToTaskTrayCore(this, true);
			}
		}

		public bool IsInTray()
		{
			return ExplorerManager.dicNotifyIcon != null && ExplorerManager.dicNotifyIcon.ContainsKey(this);
		}

		public static void RestoreAllWindowFromTray()
		{
			if (ExplorerManager.dicNotifyIcon != null)
			{
				foreach (ExplorerManager explorerManager in new Dictionary<ExplorerManager, SHOWWINDOW>(ExplorerManager.dicNotifyIcon).Keys)
				{
					ExplorerManager.sendToTaskTrayCore(explorerManager, true);
				}
			}
		}

		static void CreateNotifyIcon(object o)
		{
			ExplorerManager.contextMenuNotifyIcon = new ContextMenuStripEx(null);
			ExplorerManager.contextMenuNotifyIcon.Items.Add("dummy");
			ExplorerManager.contextMenuNotifyIcon.ImageList = Graphic.ImageList;
			ExplorerManager.contextMenuNotifyIcon.Opening += ExplorerManager.contextMenuNotifyIcon_Opening;
			ExplorerManager.contextMenuNotifyIcon.ItemClicked += ExplorerManager.contextMenuNotifyIcon_ItemClicked;
			ExplorerManager.contextMenuNotifyIcon.CreateControl();
			ExplorerManager.fNotifyIconContextMenued = false;
			if (ExplorerManager.icoNotify == null)
			{
				ExplorerManager.icoNotify = Graphic.GetIcon(string.Empty, false);
			}
			ExplorerManager.notifyIcon = new NotifyIcon();
			ExplorerManager.notifyIcon.Icon = ExplorerManager.icoNotify;
			ExplorerManager.notifyIcon.ContextMenuStrip = ExplorerManager.contextMenuNotifyIcon;
			ExplorerManager.notifyIcon.MouseClick += ExplorerManager.notifyIcon_MouseClick;
			ExplorerManager.notifyIcon.MouseDoubleClick += ExplorerManager.notifyIcon_MouseDoubleClick;
			ExplorerManager.explorerManager_NotifyIconOwner = (o as ExplorerManager);
			ExplorerManager.fMergingAllWindow = false;
			if (ExplorerManager.dicNotifyIcon != null && ExplorerManager.dicNotifyIcon.Count > 0)
			{
				ExplorerManager.notifyIcon.Visible = true;
				ExplorerManager.CreateContextMenuItemsForNotifyIcon();
				ExplorerManager.RefreshNotifyIconText();
			}
		}

		static void sendToTaskTrayCore(ExplorerManager explorerManager, bool fRestoreWindow)
		{
			ExplorerManager.fNotifyIconChanged = true;
			if (ExplorerManager.dicNotifyIcon == null)
			{
				ExplorerManager.dicNotifyIcon = new ConcurrentDictionary<ExplorerManager, SHOWWINDOW>();
			}
			if (ExplorerManager.notifyIcon == null)
			{
				ExplorerManager.CreateNotifyIcon(explorerManager);
			}
			ITaskbarList taskbarList = null;
			try
			{
				object obj;
				PInvoke.CoCreateInstance(COMGUIDS.CLSID_TaskbarList, IntPtr.Zero, CLSCTX.INPROC_SERVER, COMGUIDS.IID_ITaskbarList, out obj);
				taskbarList = (obj as ITaskbarList);
				if (taskbarList != null && MCR.SUCCEEDED(taskbarList.HrInit()))
				{
					if (fRestoreWindow)
					{
						SHOWWINDOW nCmdShow;
						if (!ExplorerManager.dicNotifyIcon.TryRemove(explorerManager, out nCmdShow))
						{
							nCmdShow = SHOWWINDOW.SHOWNORMAL;
						}
						taskbarList.AddTab(explorerManager.hwndExplorer);
						PInvoke.ShowWindow(explorerManager.hwndExplorer, nCmdShow);
						PInvoke.SetForegroundWindow(explorerManager.hwndExplorer);
						if (ExplorerManager.dicNotifyIcon.Count == 0)
						{
							ExplorerManager.notifyIcon.Visible = false;
						}
					}
					else
					{
						PInvoke.ShowWindow(explorerManager.hwndExplorer, SHOWWINDOW.HIDE);
						taskbarList.DeleteTab(explorerManager.hwndExplorer);
						ExplorerManager.notifyIcon.Visible = true;
						ExplorerManager.dicNotifyIcon[explorerManager] = (PInvoke.IsZoomed(explorerManager.hwndExplorer) ? SHOWWINDOW.SHOWMAXIMIZED : SHOWWINDOW.SHOWNORMAL);
					}
					if (ExplorerManager.notifyIcon.Visible)
					{
						if (ExplorerManager.explorerManager_NotifyIconOwner == explorerManager && !ExplorerManager.fNotifyIconContextMenued)
						{
							ExplorerManager.CreateContextMenuItemsForNotifyIcon();
						}
						ExplorerManager.RefreshNotifyIconText();
					}
				}
			}
			finally
			{
				if (taskbarList != null)
				{
					Marshal.ReleaseComObject(taskbarList);
				}
			}
		}

		static void RefreshNotifyIconText()
		{
			int count = ExplorerManager.dicNotifyIcon.Count;
			string text = count.ToString() + StringResources.Pluralize(StringResources.Global.NotifyIcon[2], count);
			if (text.Length > 63)
			{
				text = text.Substring(0, 60) + "...";
			}
			ExplorerManager.notifyIcon.Text = text;
		}

		static void CreateContextMenuItemsForNotifyIcon()
		{
			if (ExplorerManager.fNotifyIconChanged || ExplorerManager.contextMenuNotifyIcon.Items.Count == 1)
			{
				ExplorerManager.fNotifyIconChanged = false;
				ExplorerManager.contextMenuNotifyIcon.SuspendLayout();
				while (ExplorerManager.contextMenuNotifyIcon.Items.Count > 0)
				{
					ExplorerManager.contextMenuNotifyIcon.Items[0].Dispose();
				}
				foreach (ExplorerManager explorerManager in ExplorerManager.dicNotifyIcon.Keys)
				{
					string windowText = PInvoke.GetWindowText(explorerManager.hwndExplorer);
					if (!string.IsNullOrEmpty(windowText))
					{
						ToolStripMenuItem toolStripMenuItem = new QMenuItem(windowText, MenuGenre.None);
						toolStripMenuItem.Tag = explorerManager;
						QTTabBarClass tabBar = explorerManager.Toolbars.TabBar;
						if (tabBar != null)
						{
							toolStripMenuItem.ToolTipText = tabBar.SelectedTabItem.ToolTipText;
							toolStripMenuItem.ImageKey = Graphic.GetImageKey(tabBar.SelectedTabItem.CurrentPath, tabBar.SelectedTabItem.CurrentIDL, null, null, Graphic.ImageList, false);
							if (tabBar.TabItems.Count > 1)
							{
								for (int i = 0; i < tabBar.TabItems.Count; i++)
								{
									QTabItem qtabItem = tabBar.TabItems[i];
									ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem(qtabItem.Text);
									toolStripMenuItem2.Tag = explorerManager;
									toolStripMenuItem2.ToolTipText = PathString.MakeTooltipText(qtabItem.CurrentPath, qtabItem.CurrentIDL);
									toolStripMenuItem2.ImageKey = Graphic.GetImageKey(qtabItem.CurrentPath, qtabItem.CurrentIDL, null, null, Graphic.ImageList, false);
									toolStripMenuItem.DropDownItems.Add(toolStripMenuItem2);
								}
								if (toolStripMenuItem.DropDownItems.Count > 0)
								{
									toolStripMenuItem.DropDownItemClicked += ExplorerManager.contextMenuNotifyIcon_SubItems_DropDownItemClicked;
									toolStripMenuItem.DropDown.ImageList = Graphic.ImageList;
								}
							}
						}
						ExplorerManager.contextMenuNotifyIcon.Items.Add(toolStripMenuItem);
					}
				}
				ExplorerManager.contextMenuNotifyIcon.Items.Add(new ToolStripSeparatorEx());
				ExplorerManager.contextMenuNotifyIcon.Items.Add(StringResources.Global.NotifyIcon[0]);
				ExplorerManager.contextMenuNotifyIcon.Items.Add(StringResources.Global.NotifyIcon[1]);
				ExplorerManager.contextMenuNotifyIcon.ResumeLayout();
			}
		}

		static void notifyIcon_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				ExplorerManager.RestoreAllWindowFromTray();
			}
		}

		static void notifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				ExplorerManager.RestoreAllWindowFromTray();
			}
		}

		static void contextMenuNotifyIcon_Opening(object sender, CancelEventArgs e)
		{
			ExplorerManager.fNotifyIconContextMenued = true;
			ExplorerManager.CreateContextMenuItemsForNotifyIcon();
		}

		static void contextMenuNotifyIcon_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			if (e.ClickedItem is ToolStripSeparator)
			{
				return;
			}
			if (e.ClickedItem.Tag == null)
			{
				int num = ExplorerManager.contextMenuNotifyIcon.Items.Count - ExplorerManager.contextMenuNotifyIcon.Items.IndexOf(e.ClickedItem);
				if (num == 2)
				{
					ExplorerManager.RestoreAllWindowFromTray();
					return;
				}
				if (num == 1)
				{
					ExplorerManager.notifyIcon.Visible = false;
					ExplorerManager.contextMenuNotifyIcon.Hide();
					bool flag = false;
					foreach (ExplorerManager explorerManager in new Dictionary<ExplorerManager, SHOWWINDOW>(ExplorerManager.dicNotifyIcon).Keys)
					{
						if (explorerManager != ExplorerManager.explorerManager_NotifyIconOwner)
						{
							WindowUtil.CloseExplorer(explorerManager.hwndExplorer, WMCLOSEARG.CloseWindow);
							Thread.Sleep(100);
						}
						else
						{
							flag = true;
						}
					}
					if (flag)
					{
						WindowUtil.CloseExplorer(ExplorerManager.explorerManager_NotifyIconOwner.hwndExplorer, WMCLOSEARG.CloseWindow);
						return;
					}
				}
			}
			else
			{
				ExplorerManager explorerManager2 = e.ClickedItem.Tag as ExplorerManager;
				if (explorerManager2 != null)
				{
					ExplorerManager.sendToTaskTrayCore(explorerManager2, true);
				}
			}
		}

		static void contextMenuNotifyIcon_SubItems_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			ExplorerManager explorerManager = (ExplorerManager)e.ClickedItem.Tag;
			int num = ((ToolStripMenuItem)sender).DropDownItems.IndexOf(e.ClickedItem);
			if (num > -1)
			{
				ExplorerManager.sendToTaskTrayCore(explorerManager, true);
				if (explorerManager.Toolbars.TabBarHandle != IntPtr.Zero)
				{
					PInvoke.SendMessage(explorerManager.Toolbars.TabBarHandle, 32770, (IntPtr)num, IntPtr.Zero);
				}
			}
		}

		bool ShowTabSwitcher(bool fShift, bool fRepeat)
		{
			TabBarBase tabBarBase;
			if (this.tabSwitcher != null && this.tabSwitcher.Visible)
			{
				tabBarBase = this.tabSwitcher.TabBar;
			}
			else
			{
				TargetView targetView;
				this.GetFocusedView(out targetView);
				if (targetView == TargetView.None)
				{
					targetView = TargetView.Default;
				}
				tabBarBase = this.GetTargetTabBar(targetView);
			}
			if (tabBarBase != null && tabBarBase.TabManager.IsActiveTabAvailable && tabBarBase.TabManager.Count > 1)
			{
				if (this.tabSwitcher == null)
				{
					this.tabSwitcher = new TabSwitchForm();
					this.tabSwitcher.Switched += this.tabSwitcher_Switched;
					this.tabSwitcher.VisibleChanged += this.tabSwitcher_VisibleChanged;
				}
				if (!this.tabSwitcher.Visible)
				{
					List<PathData> list = new List<PathData>();
					string str = Config.Bool(Scts.TabAutoSuffix) ? " @ " : " : ";
					foreach (QTabItem qtabItem in tabBarBase.TabManager.Items)
					{
						string strDisplay = string.IsNullOrEmpty(qtabItem.Comment) ? qtabItem.Text : (qtabItem.Text + str + qtabItem.Comment);
						list.Add(new PathData(strDisplay, qtabItem.CurrentPath, qtabItem.CurrentIDL, qtabItem.ImageKey));
					}
					this.tabSwitcher.TabBar = tabBarBase;
					this.tabSwitcher.ShowSwitcher(this.hwndExplorer, tabBarBase.TabManager.SelectedIndex, list);
				}
				int pseudoHotIndex = this.tabSwitcher.Switch(fShift);
				if (!fRepeat || tabBarBase.TabManager.Count < 13)
				{
					tabBarBase.TabManager.SetPseudoHotIndex(pseudoHotIndex);
				}
			}
			return false;
		}

		void HideTabSwitcher(bool fSwitch)
		{
			if (this.tabSwitcher != null && this.tabSwitcher.Visible)
			{
				this.tabSwitcher.HideSwitcher(fSwitch);
			}
		}

		void tabSwitcher_Switched(object sender, ItemCheckEventArgs e)
		{
			if (this.tabSwitcher.TabBar != null)
			{
				this.tabSwitcher.TabBar.TabManager.SelectedIndex = e.Index;
			}
		}

		void tabSwitcher_VisibleChanged(object sender, EventArgs e)
		{
			if (!this.tabSwitcher.Visible)
			{
				foreach (TabBarBase tabBarBase in this.Toolbars.TabBars)
				{
					tabBarBase.TabManager.SetPseudoHotIndex(-1);
				}
			}
		}

		void OnSelectionChanged()
		{
			bool flag = false;
			if (this.ExplorerManagerEvent != null)
			{
				try
				{
					ExplorerManagerEventArgs explorerManagerEventArgs = new ExplorerManagerEventArgs(ExplorerManagerEventKind.SelectionChanged, default(Message), null);
					this.ExplorerManagerEvent(this, explorerManagerEventArgs);
					flag = explorerManagerEventArgs.Handled;
				}
				catch
				{
				}
			}
			if (!flag)
			{
				try
				{
					using (ShellItem shellItem = new ShellItem(this.currentIDL, false))
					{
						this.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.SelectionChanged, -1, this.currentIDL, shellItem.Path));
					}
				}
				catch
				{
				}
			}
			this.NotifySelectionChangeToFileRenamer(TargetView.Default);
		}

		public bool TrySetSelection(Address[] addresses, string pathToFocus, bool fDeselectOthers)
		{
			if (addresses == null)
			{
				addresses = new Address[0];
			}
			IShellView shellView = null;
			try
			{
				if (this.shellBrowser.QueryActiveShellView(out shellView) == 0)
				{
					bool flag = true;
					bool flag2 = false;
					bool flag3 = !string.IsNullOrEmpty(pathToFocus);
					if (fDeselectOthers && addresses.Length == 0)
					{
						IFolderView folderView = shellView as IFolderView;
						if (folderView != null)
						{
							folderView.SelectItem(0, SVSIF.DESELECTOTHERS);
						}
					}
					foreach (Address address in addresses)
					{
						using (ShellItem shellItem = PluginUtils.AddressToIDLW(address))
						{
							if (shellItem.Available)
							{
								SVSIF svsif = SVSIF.SELECT;
								if (flag)
								{
									svsif |= SVSIF.ENSUREVISIBLE;
									if (!flag3)
									{
										flag2 = true;
										svsif |= SVSIF.FOCUSED;
									}
									if (fDeselectOthers)
									{
										svsif |= SVSIF.DESELECTOTHERS;
									}
									flag = false;
								}
								if (!flag2 && flag3 && string.Equals(address.Path, pathToFocus, StringComparison.OrdinalIgnoreCase))
								{
									flag2 = true;
									svsif |= SVSIF.FOCUSED;
								}
								shellView.SelectItem(shellItem.LastPIDL, svsif);
							}
						}
					}
					if (!flag2 && flag3)
					{
						using (ShellItem shellItem2 = new ShellItem(pathToFocus))
						{
							if (shellItem2.Available)
							{
								shellView.SelectItem(shellItem2.LastPIDL, SVSIF.ENSUREVISIBLE | SVSIF.FOCUSED);
							}
						}
					}
					return true;
				}
			}
			catch (Exception)
			{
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

		public ItemIDList PreviousMarkedItem { get; set; }

		IEnumerable<string> fileOp_GetSelection(TargetView targetView)
		{
			return (IEnumerable<string>)this.Invoke(new Func<IEnumerable<string>>(delegate
			{
				List<string> list = new List<string>();
				CustomViewBase view = this.GetView(targetView);
				if (view != null)
				{
					foreach (ShellItem shellItem in view.GetSelection())
					{
						try
						{
							using (shellItem)
							{
								if (shellItem.IsFileSystem && shellItem.HasPath)
								{
									list.Add(shellItem.Path);
								}
							}
						}
						catch
						{
						}
					}
				}
				return list;
			}), null);
		}

		void fileOp_Undo()
		{
			this.InvokeMenuCommand(ExplorerMenuCommand.Undo);
		}

		public static Bitmap GetWatermarkImage(BmpCacheKey key)
		{
			return ExplorerManager.watermarkImageCache[key];
		}

		public void ViewFocusChanged(bool fGotFocus, IntPtr hwnd, TargetView sourceView)
		{
			if (fGotFocus)
			{
				BuiltinButtonRefreshes mask = BuiltinButtonRefreshes.TravelBack | BuiltinButtonRefreshes.TravelForward | BuiltinButtonRefreshes.CloseLeft | BuiltinButtonRefreshes.CloseRight | BuiltinButtonRefreshes.CloseAllButActive | BuiltinButtonRefreshes.CloseActive | BuiltinButtonRefreshes.DisableGoUpOneLevel | BuiltinButtonRefreshes.ActiveView;
				BuiltinButtonRefreshSource source = (sourceView == TargetView.Second) ? BuiltinButtonRefreshSource.Second : ((sourceView == TargetView.Third) ? BuiltinButtonRefreshSource.Third : BuiltinButtonRefreshSource.Default);
				this.SyncTabBarAndCommandBars(mask, source, null);
				this.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.ActiveViewChanged, null)
				{
					TargetView = sourceView
				});
				this.PreviousActiveTargetView = sourceView;
				return;
			}
			TargetView targetView = TargetView.None;
			foreach (CustomViewBase customViewBase in this.Toolbars.Views)
			{
				if (hwnd == customViewBase.ListViewHandle)
				{
					targetView = customViewBase.TargetView;
					break;
				}
			}
			if (targetView == TargetView.None)
			{
				this.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.ActiveViewChanged, null)
				{
					TargetView = targetView
				});
			}
		}

		void AllViews(Action<CustomViewBase> action)
		{
			action(this.View);
			if (this.Toolbars.IsSecondViewBarAvailable)
			{
				foreach (QTabItem qtabItem in this.Toolbars.SecondViewBar.TabManager.Items)
				{
					action(qtabItem.AssociatedView);
				}
			}
			if (this.Toolbars.IsThirdViewBarAvailable)
			{
				foreach (QTabItem qtabItem2 in this.Toolbars.ThirdViewBar.TabManager.Items)
				{
					action(qtabItem2.AssociatedView);
				}
			}
		}

		void View_CustomViewEvent(object sender, CustomViewEventArgs e)
		{
			switch (e.Kind)
			{
			case CustomViewEventKind.EnterKeyDown:
				if (this.ExplorerManagerEvent != null)
				{
					this.ExplorerManagerEvent(this, new ExplorerManagerEventArgs(ExplorerManagerEventKind.EnterKeyDownOnListView, e.Message, null));
				}
				e.Handled = this.OnViewEnterKeyDown();
				return;
			case CustomViewEventKind.SelectionChanged:
				break;
			case CustomViewEventKind.EnterModal:
				this.InModal = true;
				return;
			case CustomViewEventKind.ExitModal:
				this.InModal = false;
				return;
			case CustomViewEventKind.BrowserRefresh:
				this.NotifyBrowserRefresh(false);
				return;
			case CustomViewEventKind.XButtonDown:
				if (this.ExplorerManagerEvent != null)
				{
					ExplorerManagerEventArgs explorerManagerEventArgs = new ExplorerManagerEventArgs(ExplorerManagerEventKind.XButtonDown, e.Message, null);
					this.ExplorerManagerEvent(this, explorerManagerEventArgs);
					e.Handled = explorerManagerEventArgs.Handled;
					return;
				}
				break;
			case CustomViewEventKind.XButtonUp:
				if (this.ExplorerManagerEvent != null)
				{
					ExplorerManagerEventArgs explorerManagerEventArgs2 = new ExplorerManagerEventArgs(ExplorerManagerEventKind.XButtonUp, e.Message, null);
					this.ExplorerManagerEvent(this, explorerManagerEventArgs2);
					e.Handled = explorerManagerEventArgs2.Handled;
					return;
				}
				break;
			case CustomViewEventKind.ViewDoubleClicked:
				if (this.ExplorerManagerEvent != null)
				{
					this.ExplorerManagerEvent(this, new ExplorerManagerEventArgs(ExplorerManagerEventKind.DoubleClickOnListView, e.Message, null));
				}
				e.Handled = this.OnViewDoubleClick(e);
				return;
			case CustomViewEventKind.ViewMiddleClicked:
				e.Handled = this.OnViewMiddleClick(e);
				return;
			case CustomViewEventKind.BrowsingBack:
			case CustomViewEventKind.BrowsingForward:
				if (this.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation))
				{
					this.ViewSyncManager.OnBrowsingBack(this.View, e.Kind == CustomViewEventKind.BrowsingBack);
					return;
				}
				break;
			case CustomViewEventKind.BrowsingBackPending:
				e.Return = this.InvokeCommand(new CommandInfo(BarCommand.GoBack)
				{
					Options = BarCommandOptions.NoFocusView
				});
				return;
			case CustomViewEventKind.BrowsingForwardPending:
				e.Return = this.InvokeCommand(new CommandInfo(BarCommand.GoForward)
				{
					Options = BarCommandOptions.NoFocusView
				});
				break;
			default:
				return;
			}
		}

		void View_TipControlEvent(object sender, TipControlEventArgs e)
		{
			switch (e.Kind)
			{
			case TipControlEventKind.MenuItemClicked:
				this.OnSubFolderMenuItemClicked(e);
				return;
			case TipControlEventKind.MenuItemRightClicked:
				this.OnSubFolderMenuItemRightClicked(e);
				return;
			case TipControlEventKind.MenuClosed:
				this.OnSubFolderMenuClosed(e.Source);
				return;
			case TipControlEventKind.MouseLeaving:
				this.OnSubFolderMenuMouseLeaving(e.Source);
				return;
			case TipControlEventKind.MouseWheelOnTip:
				this.OnSubFolderMenuMouseWheelEx(e.Source, (MouseEventArgs)e.InnerEventArgs);
				return;
			default:
				return;
			}
		}

		void View_Scrolled(object sender, ViewScrollEventArgs e)
		{
			if (this.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Scroll))
			{
				this.ViewSyncManager.OnScroll(this.View, e);
			}
		}

		public CustomViewBase GetView(TargetView targetView)
		{
			switch (targetView)
			{
			case TargetView.Default:
				return this.View;
			case TargetView.Second:
				if (this.Toolbars.IsSecondViewBarTabAvailable)
				{
					return this.Toolbars.SecondViewBar.ActiveTab.View;
				}
				break;
			case TargetView.Third:
				if (this.Toolbars.IsThirdViewBarTabAvailable)
				{
					return this.Toolbars.ThirdViewBar.ActiveTab.View;
				}
				break;
			}
			return null;
		}

		public CustomViewBase GetFocusedView()
		{
			TargetView targetView;
			return this.GetFocusedView(out targetView);
		}

		public CustomViewBase GetFocusedView(out TargetView targetView)
		{
			if (PInvoke.GetForegroundWindow() != this.hwndExplorer)
			{
				CustomViewBase view = this.GetView(this.PreviousActiveTargetView);
				if (view != null)
				{
					targetView = this.PreviousActiveTargetView;
					return view;
				}
			}
			targetView = TargetView.None;
			if (PInvoke.GetFocus() != IntPtr.Zero)
			{
				if (this.View.Focused)
				{
					targetView = TargetView.Default;
					return this.View;
				}
				if (this.Toolbars.IsSecondViewBarTabAvailable && this.Toolbars.SecondViewBar.ActiveTab.View.Focused)
				{
					targetView = TargetView.Second;
					return this.Toolbars.SecondViewBar.ActiveTab.View;
				}
				if (this.Toolbars.IsThirdViewBarTabAvailable && this.Toolbars.ThirdViewBar.ActiveTab.View.Focused)
				{
					targetView = TargetView.Third;
					return this.Toolbars.ThirdViewBar.ActiveTab.View;
				}
			}
			return null;
		}

		public CustomViewBase GetViewFromHwnd(IntPtr hwnd)
		{
			if (this.View != null && hwnd == this.View.ListViewHandle)
			{
				return this.View;
			}
			if (this.Toolbars != null && this.Toolbars.IsSecondViewBarTabAvailable && this.Toolbars.SecondViewBar.ActiveTab.View.ListViewHandle == hwnd)
			{
				return this.Toolbars.SecondViewBar.ActiveTab.View;
			}
			if (this.Toolbars != null && this.Toolbars.IsThirdViewBarTabAvailable && this.Toolbars.ThirdViewBar.ActiveTab.View.ListViewHandle == hwnd)
			{
				return this.Toolbars.ThirdViewBar.ActiveTab.View;
			}
			return null;
		}

		public TabBarBase GetFocusedTabBar()
		{
			if (PInvoke.GetFocus() != IntPtr.Zero)
			{
				if (this.View.Focused)
				{
					if (!this.Toolbars.IsTabBarAvailable)
					{
						return null;
					}
					return this.Toolbars.TabBar;
				}
				else
				{
					if (this.Toolbars.IsSecondViewBarTabAvailable && this.Toolbars.SecondViewBar.ActiveTab.View.Focused)
					{
						return this.Toolbars.SecondViewBar;
					}
					if (this.Toolbars.IsThirdViewBarTabAvailable && this.Toolbars.ThirdViewBar.ActiveTab.View.Focused)
					{
						return this.Toolbars.ThirdViewBar;
					}
				}
			}
			return null;
		}

		public TargetView GetFocusedTargetView(bool fAllowNone = false)
		{
			TargetView targetView;
			this.GetFocusedView(out targetView);
			if (!fAllowNone && targetView == TargetView.None)
			{
				targetView = TargetView.Default;
			}
			return targetView;
		}

		TabBarBase GetTargetTabBar(TargetView targetView)
		{
			switch (targetView)
			{
			case TargetView.Default:
				if (this.Toolbars.IsTabBarAvailable)
				{
					return this.Toolbars.TabBar;
				}
				break;
			case TargetView.Second:
				if (this.Toolbars.IsSecondViewBarAvailable)
				{
					return this.Toolbars.SecondViewBar;
				}
				break;
			case TargetView.Third:
				if (this.Toolbars.IsThirdViewBarAvailable)
				{
					return this.Toolbars.ThirdViewBar;
				}
				break;
			}
			return null;
		}

		public IEnumerable<ExtraView> GetExtraViews(TargetView targetView)
		{
			if (targetView != TargetView.Second)
			{
				if (targetView == TargetView.Third)
				{
					if (this.Toolbars.IsThirdViewBarAvailable)
					{
						return from t in this.Toolbars.ThirdViewBar.TabManager.Items.OfType<QTabItemWithView>()
						select t.View;
					}
				}
			}
			else if (this.Toolbars.IsSecondViewBarAvailable)
			{
				return from t in this.Toolbars.SecondViewBar.TabManager.Items.OfType<QTabItemWithView>()
				select t.View;
			}
			return Enumerable.Empty<ExtraView>();
		}

		public ExtraView GetFirstExtraView()
		{
			bool flag = Config.Bool(Scts.ExtraViewPriority);
			bool flag2 = flag ? this.Toolbars.IsThirdViewBarTabAvailable : this.Toolbars.IsSecondViewBarTabAvailable;
			bool flag3 = flag ? this.Toolbars.IsSecondViewBarTabAvailable : this.Toolbars.IsThirdViewBarTabAvailable;
			if (flag2)
			{
				if (!flag)
				{
					return this.Toolbars.SecondViewBar.ActiveTab.View;
				}
				return this.Toolbars.ThirdViewBar.ActiveTab.View;
			}
			else
			{
				if (!flag3)
				{
					return null;
				}
				if (!flag)
				{
					return this.Toolbars.ThirdViewBar.ActiveTab.View;
				}
				return this.Toolbars.SecondViewBar.ActiveTab.View;
			}
		}

		bool AnyViewHasFocus
		{
			get
			{
				return this.GetFocusedView() != null;
			}
		}

		bool AnyViewRenaming
		{
			get
			{
				return this.View.Renaming || (this.Toolbars.IsSecondViewBarTabAvailable && this.Toolbars.SecondViewBar.ActiveTab.View.Renaming) || (this.Toolbars.IsThirdViewBarTabAvailable && this.Toolbars.ThirdViewBar.ActiveTab.View.Renaming);
			}
		}

		public ViewSyncManager ViewSyncManager { get; set; }

		void ViewSyncManager_SyncCanceled(object sender, EventArgs e)
		{
			if (this.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation))
			{
				MessageForm.Show(this.hwndExplorer, StringResources.Global.ViewSync[3], "QTTabBar", MessageBoxIcon.Asterisk, 3000);
			}
			this.ViewSyncManager.SynchronizationLevel &= ~ViewSynchronizationLevel.Navigation;
		}

		public void OnGoingUp()
		{
			if (this.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation))
			{
				this.ViewSyncManager.OnGoingUp();
			}
		}

		public ExplorerManager.ToolbarManager Toolbars
		{
			get
			{
				return this.toolbarManager;
			}
		}

		public IShellBrowser ShellBrowser
		{
			get
			{
				return this.shellBrowser;
			}
		}

		public SHDocVw.WebBrowser Explorer
		{
			get
			{
				return this.explorer;
			}
		}

		public bool ExplorerIsBusy
		{
			get
			{
				return !this.fNowClosing && this.explorer != null && this.explorer.Busy;
			}
		}

		public IntPtr ExplorerHandle
		{
			get
			{
				return this.hwndExplorer;
			}
		}

		public PluginManager PluginManager
		{
			get
			{
				return this.pluginManager;
			}
		}

		public int ThreadID { get; set; }

		public int ProcessID { get; set; }

		public IntPtr ListViewHandle
		{
			get
			{
				return this.hwndListView;
			}
		}

		public IntPtr ShellTabWindow
		{
			get
			{
				return this.hwndShellTab;
			}
		}

		public void SetUserEventData(int key, Tuple<SlotDataType, object> data, EventSource source, int keyState, TargetView targetView)
		{
			if (this.dicUserEventData == null)
			{
				this.dicUserEventData = new Dictionary<int, EventData>();
			}
			this.dicUserEventData[key] = new EventData(data, source, keyState, targetView);
		}

		Tuple<SlotDataType, object> GetUserEventData(int key)
		{
			EventData eventData;
			if (this.dicUserEventData != null && this.dicUserEventData.TryGetValue(key, out eventData))
			{
				return eventData.Data;
			}
			return null;
		}

		EventSource GetUserEventSource(int key)
		{
			EventData eventData;
			if (this.dicUserEventData != null && this.dicUserEventData.TryGetValue(key, out eventData))
			{
				return eventData.Source;
			}
			return EventSource.NotAvailable;
		}

		int GetUserEventKeyState(int key)
		{
			EventData eventData;
			if (this.dicUserEventData != null && this.dicUserEventData.TryGetValue(key, out eventData))
			{
				return eventData.KeyState;
			}
			return 0;
		}

		TargetView GetUserEventTargetView(int key)
		{
			EventData eventData;
			if (this.dicUserEventData != null && this.dicUserEventData.TryGetValue(key, out eventData))
			{
				return eventData.TargetView;
			}
			return TargetView.None;
		}

		public void NotifyNavigationToFileRenamer(byte[] idl, TargetView view)
		{
			try
			{
				if (this.fileRenameDialog != null && this.fileRenameDialog.Visible)
				{
					this.fileRenameDialog.NotifyNavigation(idl, view, false);
				}
			}
			catch (Exception)
			{
			}
		}

		public void NotifySelectionChangeToFileRenamer(TargetView view)
		{
			try
			{
				if (this.fileRenameDialog != null && this.fileRenameDialog.Visible)
				{
					this.fileRenameDialog.NotifySelectionChange(view);
				}
			}
			catch (Exception)
			{
			}
		}

		[Conditional("DEBUG")]
		public void DebugButtonPressed()
		{
			string[] array = new string[18];
			array[0] = "Desktop: \t";
			array[1] = PInvoke.GetDpiForWindow(WindowUtil.GetDesktopHwnd()).ToString();
			array[2] = "\r\nDefault: \t";
			array[3] = DpiManager.DefaultDpi.ToString();
			array[4] = "\r\nThis: \t";
			array[5] = PInvoke.GetDpiForWindow(this.ExplorerHandle).ToString();
			array[6] = "\r\nVer: \t";
			int num = 7;
			Version osversion = QEnvironment.OSVersion;
			array[num] = ((osversion != null) ? osversion.ToString() : null);
			array[8] = "\r\nIn Night mode: ";
			array[9] = QEnvironment.InNightMode.ToString();
			array[10] = "\r\nSmallCaptionFont size: \t";
			array[11] = SystemFonts.SmallCaptionFont.SizeInPoints.ToString();
			array[12] = "\r\nIcon title Font size: \t";
			array[13] = SystemFonts.IconTitleFont.SizeInPoints.ToString();
			array[14] = "\r\nMenu Font size: \t";
			array[15] = SystemFonts.MenuFont.SizeInPoints.ToString();
			array[16] = "\r\nDefaultFont size: ";
			array[17] = SystemFonts.DefaultFont.SizeInPoints.ToString();
			string text = string.Concat(array);
			using (Graphics graphics = Graphics.FromHwnd(this.Toolbars.CommandBar1stHandle))
			{
				text = text + "\r\nGraphics.DpiX value : \t" + graphics.DpiX.ToString();
			}
			text = text + "\r\nGetDpiForWindow value : \t" + DpiManager.GetDpiForWindow(this.Toolbars.CommandBar1stHandle).ToString() + "\r\n";
			text = text + "\r\n .net framework : " + Environment.Version.ToString();
			text = string.Concat(new string[]
			{
				text,
				"\r\n OS ver, Major:",
				QEnvironment.OSVersion.Major.ToString(),
				", Minor:",
				QEnvironment.OSVersion.Minor.ToString(),
				", Build:",
				QEnvironment.OSVersion.Build.ToString(),
				", Revision:",
				QEnvironment.OSVersion.Revision.ToString()
			});
			text = text + "\r\n Is Windows11 :" + QEnvironment.IsWindows11.ToString();
			IntPtr dc = PInvoke.GetDC(IntPtr.Zero);
			int num2 = 0;
			try
			{
				num2 = PInvoke.GetDeviceCaps(dc, 88);
			}
			finally
			{
				PInvoke.ReleaseDC(IntPtr.Zero, dc);
			}
			text = text + "\r\nDPI By DeviceCaps : " + num2.ToString();
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string version = ((AssemblyFileVersionAttribute)Attribute.GetCustomAttribute(executingAssembly, typeof(AssemblyFileVersionAttribute))).Version;
			text = text + "\r\nVersion  : " + version;
			text = text + "\r\nLoaded from GAC  : " + executingAssembly.GlobalAssemblyCache.ToString();
			text = string.Concat(new string[]
			{
				text,
				"\r\nBounds: ",
				this.Toolbars.TabBar.SelectedTabItem.Bounds.ToString(),
				" --- Config.TabHeight:",
				Config.TabHeight.ToString(),
				", DPI: ",
				this.Toolbars.TabBar.tabControl.Dpi.ToString()
			});
			text = text + "\r\nProcess name: " + ScriptingHelper.IsExplorerProcess.ToString();
			text = text + "\r\nProcessor Count: " + Environment.ProcessorCount.ToString();
			text = text + "\r\nVertically maximized ?: " + WindowUtil.IsAtBottomOfScreen(this.hwndExplorer).ToString();
			MessageBox.Show(text);
		}

		[ThreadStatic]
		public static ExplorerManager ThreadInstance;

		[ThreadStatic]
		public static IntPtr ThreadExplorerHandle;

		[ThreadStatic]
		static int windowDpi;

		[ThreadStatic]
		public static bool StartUpProcessComplete;

		SHDocVw.WebBrowser explorer;

		IShellBrowser shellBrowser;

		IBandSite bandSite;

		ShellFolderView shellFolderView;

		HookProc hookProc_Key;

		HookProc hookProc_Mouse;

		HookProc hookProc_GetMsg;

		HookProc hookProc_CallWndProc;

		IntPtr hHook_Key;

		IntPtr hHook_Mouse;

		IntPtr hHook_GetMsg;

		IntPtr hHook_CallWndProc;

		IntPtr hwndExplorer;

		IntPtr hwndRebar;

		IntPtr hwndListView;

		IntPtr hwndShellTab;

		IntPtr hwndAddressBandRoot;

		IntPtr hwndBreadcrumbParent;

		IntPtr hwndBreadcrumbToolbarWindow;

		WindowSubclass explorerWindowSubclass;

		WindowSubclass rebarWindowSubclass;

		WindowSubclass shellTabWindowSubclass;

		WindowSubclass addressBandRootWindowSubclass;

		WindowSubclass rebarParentWindowSubclass;

		bool fNowClosing;

		bool fUnregistered;

		NavigationPane navPane;

		NavigationPane navigationPaneMouseEvent;

		ToolbarImageHelper toolbarImageHelper;

		PluginManager pluginManager;

		static int DefaultRebarCOLORREF = -1;

		bool disposed;

		bool fVerticalBarDisplayed;

		bool fHorizontalExplorerBarDisplayed;

		bool fFirstNavigationComplete;

		bool fFirstEnumDone;

		bool fNowInitializingInstallation;

		bool fProcessingPendings;

		byte[] currentIDL = new byte[2];

		IContainer components;

		SyncControl syncControl;

		bool fHorizontalyMaximized;

		Rectangle rctHorizontalyMaximizing;

		Rectangle rctHorizontalyMaximized;

		Point pntWndDragStartHMaximized;

		bool fInitializedOnSetSite;

		public static bool fNowActivateNofocusExpected;

		bool fTreeViewColorPending = true;

		bool fTreeViewColorPendingOnStartUp;

		bool fSuppressRightButtonUp;

		[ThreadStatic]
		public static bool CurrentExplorerIsRooted;

		static ResourceCache<BmpCacheKey, Bitmap> watermarkImageCache = new ResourceCache<BmpCacheKey, Bitmap>(new Func<BmpCacheKey, Bitmap>(KeyResourceConverters.ToBitmap), true);

		System.Windows.Forms.Timer timerPollingShrinkToolbar;

		System.Windows.Forms.Timer timerShrinkStart;

		System.Windows.Forms.Timer timerVerticalBarShrinkStart;

		System.Windows.Forms.Timer timerBottomBarShrinkStart;

		System.Windows.Forms.Timer timerExpandTimerOnMaximized;

		bool fHorizontalToolbarShrinkPending;

		bool fVerticalBarShrinkPending;

		bool fBottomBarShrinkPending;

		const int POLLINGINTERVAL_SHRINK = 333;

		static int FOLDERBAND_HEIGHT = 34;

		ContextMenuStripEx contextMenFolderBand;

		TabSwitchForm tabSwitcher;

		bool fSuppressFocusing41008;

		static ConcurrentDictionary<ExplorerManager, SHOWWINDOW> dicNotifyIcon;

		static NotifyIcon notifyIcon;

		static ContextMenuStripEx contextMenuNotifyIcon;

		static Icon icoNotify;

		static ExplorerManager explorerManager_NotifyIconOwner;

		static bool fNotifyIconChanged;

		static bool fNotifyIconContextMenued;

		public static bool fMergingAllWindow;

		FileRenameDialog fileRenameDialog;

		ExplorerManager.ToolbarManager toolbarManager;

		bool fInteractivePluginsUnloadingPending;

		bool fNoMoreDWMCOLORIZATIONCOLORCHANGED;

		int modalCounter;

		ExtraViewResizer extraViewResizer;

		bool fFirstDpiChangeNotified;

		Rebar rebar;

		static volatile bool fNowOptionDialogOpening;

		bool fOptionDialogCreated;

		static OptionDialog optionsDialog;

		static RefreshProcessInfo refreshProcessInfo;

		Dictionary<int, EventData> dicUserEventData;

		internal QTabItem tabDragSourceInTheWindow;

		public IList<ItemIDList> PendingFoldersDefault;

		public bool PendingFoldersDefaultProcessed;

		public IList<string> PendingGroupsDefault;

		public IList<string> PendingGroupsExtraView;

		public IList<ItemIDList> PendingFoldersExtraView;

		public CommandInfo PendingCommandExtraView;

		public QTabItem PendingTabExtraView;

		public QTabItem PendingModifyTabExtraView2nd;

		public QTabItem PendingModifyTabExtraView3rd;

		public QTabItem PendingTabDefaultView;

		public bool StartUpSelectionPendingExtraView;

		public sealed class ToolbarManager
		{
			public ToolbarManager(ExplorerManager explorerManager)
			{
				this.explorerManager = explorerManager;
			}

			public void Show(Toolbar toolbar, bool fShow, bool fSaveBandLayout = false)
			{
				try
				{
					string text = null;
					switch (toolbar)
					{
					case Toolbar.TabBar:
						text = typeof(QTTabBarClass).GUID.ToString("B");
						break;
					case Toolbar.CommandBar1:
						text = typeof(QCommandBar).GUID.ToString("B");
						break;
					case Toolbar.CommandBar2:
						text = typeof(QCommandBar2nd).GUID.ToString("B");
						break;
					case Toolbar.CommandBarVertical:
						if (this.IsThirdViewBarVisible && !this.fNowHiding3rdViewBar)
						{
							if (fShow)
							{
								this.ThirdViewBar.ShowVerticalCommandBar();
								return;
							}
							this.ThirdViewBar.HideVerticalCommandBar();
							return;
						}
						else
						{
							this.save3rdViewBarWidth();
							fSaveBandLayout = false;
							text = typeof(QCommandBarVertical).GUID.ToString("B");
						}
						break;
					case Toolbar.BottomTabBar:
						fSaveBandLayout = false;
						text = typeof(QTHorizontalExplorerBar).GUID.ToString("B");
						break;
					case Toolbar.ManagementBar:
						fSaveBandLayout = false;
						if (!fShow)
						{
							this.NowHidingManagementBarByCode = true;
						}
						text = typeof(QManagementBar).GUID.ToString("B");
						break;
					case Toolbar.SecondViewBar:
						fSaveBandLayout = false;
						text = typeof(QSecondViewBar).GUID.ToString("B");
						break;
					case Toolbar.ThirdViewBar:
						fSaveBandLayout = false;
						text = typeof(QThirdViewBar).GUID.ToString("B");
						break;
					}
					if (text != null)
					{
						object obj = text;
						object obj2 = fShow;
						try
						{
							IWebBrowser2 explorer = this.explorerManager.explorer;
							object missing = Type.Missing;
							explorer.ShowBrowserBar(ref obj, ref obj2, ref missing);
						}
						catch (Exception)
						{
						}
					}
					if (fSaveBandLayout)
					{
						this.explorerManager.SaveCurrentBandLayout();
					}
				}
				finally
				{
					this.fNowHiding3rdViewBar = false;
				}
			}

			public void Toggle(Toolbar toolbar)
			{
				switch (toolbar)
				{
				case Toolbar.TabBar:
					this.Show(Toolbar.TabBar, !this.IsTabBarVisible, false);
					return;
				case Toolbar.CommandBar1:
					this.Show(toolbar, !this.IsCommandBar1stVisible, false);
					return;
				case Toolbar.CommandBar2:
					this.Show(toolbar, !this.IsCommandBar2ndVisible, false);
					return;
				case Toolbar.CommandBarVertical:
					this.Show(toolbar, !this.IsCommandBarVrtVisible && !this.IsVerticalCommandBarEnabledInThirdView, false);
					return;
				case Toolbar.MenuBar:
				case Toolbar.StatusBar:
				case Toolbar.ManagementBar:
					break;
				case Toolbar.BottomTabBar:
					this.Show(Toolbar.BottomTabBar, !this.IsBottomTabBarVisible, false);
					return;
				case Toolbar.SecondViewBar:
					this.ShowSecondView(!this.IsSecondViewBarVisible);
					return;
				case Toolbar.ThirdViewBar:
					this.ShowThirdView(!this.IsThirdViewBarVisible);
					break;
				default:
					return;
				}
			}

			public bool AllBarDisabled
			{
				get
				{
					return !ExplorerManager.TabBarEnabled && !this.IsCommandBar1stAvailable && !this.IsCommandBar2ndAvailable && !Config.Bool(Scts.CommandBar_VerticalEnabled) && !Config.Bool(Scts.ExtraViewBarEnabled2nd) && !Config.Bool(Scts.ExtraViewBarEnabled3rd);
				}
			}

			public static bool AllTabBarDisabled
			{
				get
				{
					return !ExplorerManager.TabBarEnabled && !Config.Bool(Scts.ExtraViewBarEnabled2nd) && !Config.Bool(Scts.ExtraViewBarEnabled3rd);
				}
			}

			public bool ManagementBarIsRequired
			{
				get
				{
					if (Config.Bool(Scts.BottomTabBarEnabled))
					{
						return !this.IsCommandBar1stVisible && !this.IsCommandBar2ndVisible;
					}
					if (Config.Bool(Scts.CommandBar_VerticalEnabled) || Config.Bool(Scts.ExtraViewBarEnabled2nd) || Config.Bool(Scts.ExtraViewBarEnabled3rd))
					{
						return !this.IsTabBarVisible && !this.IsCommandBar1stVisible && !this.IsCommandBar2ndVisible;
					}
					return (this.ManagementBar == null || !this.ManagementBar.NowUserHidManagementBar) && (!this.IsTabBarVisible && !this.IsCommandBar1stVisible) && !this.IsCommandBar2ndVisible;
				}
			}

			public bool NowHidingManagementBarByCode { get; set; }

			public bool AllToolbarReleased
			{
				get
				{
					return this.tabBar == null && this.commandBar1st == null && this.commandBar2nd == null && this.commandBarVrt == null && this.managementBar == null && this.secondViewBar == null && this.thirdViewBar == null;
				}
			}

			static bool IsToolBarAvailableCore(BandObject bo)
			{
				return bo != null && bo.IsHandleCreated && !bo.IsDisposed;
			}

			static bool IsToolBarVisibleCore(BandObject bo)
			{
				return ExplorerManager.ToolbarManager.IsToolBarAvailableCore(bo) && bo.Shown;
			}

			public IEnumerable<BandObject> AllBandObjects
			{
				get
				{
					if (this.IsTabBarAvailable)
					{
						yield return this.TabBar;
					}
					if (this.IsCommandBar1stAvailable)
					{
						yield return this.CommandBar1st;
					}
					if (this.IsCommandBar2ndAvailable)
					{
						yield return this.CommandBar2nd;
					}
					if (this.IsCommandBarVrtAvailable)
					{
						yield return this.CommandBarVrt;
					}
					if (this.IsSecondViewBarAvailable)
					{
						yield return this.SecondViewBar;
					}
					if (this.IsThirdViewBarAvailable)
					{
						yield return this.ThirdViewBar;
					}
					yield break;
				}
			}

			public QTTabBarClass TabBar
			{
				get
				{
					return this.tabBar;
				}
				set
				{
					if (this.tabBar != value)
					{
						if (this.tabBar != null)
						{
							if (value == null)
							{
								this.tabBarAnother = null;
							}
							else
							{
								this.tabBarAnother = this.tabBar;
							}
						}
						this.tabBar = value;
						if (value == null)
						{
							this.TabBarHandle = IntPtr.Zero;
							this.explorerManager.OnInstanceUnregistered(false);
							return;
						}
						this.TabBarHandle = value.Handle;
					}
				}
			}

			public QTTabBarClass AnotherTabBar
			{
				get
				{
					return this.tabBarAnother;
				}
			}

			public IntPtr TabBarHandle { get; set; }

			public bool IsTabBarVisible
			{
				get
				{
					return this.IsTabBarAvailable && this.TabBar.Shown;
				}
			}

			public bool IsTopTabBarAvailable
			{
				get
				{
					return this.IsTabBarAvailable && !this.TabBar.IsBottomBar;
				}
			}

			public bool IsTopTabBarVisible
			{
				get
				{
					return this.IsTabBarVisible && !(this.TabBar is QTHorizontalExplorerBar);
				}
			}

			public bool IsBottomTabBarVisible
			{
				get
				{
					return this.IsTabBarVisible && this.TabBar is QTHorizontalExplorerBar;
				}
			}

			public bool IsTabBarAvailable
			{
				get
				{
					return this.TabBar != null && this.TabBar.IsHandleCreated && !this.TabBar.IsDisposed && this.TabBarHandle != IntPtr.Zero;
				}
			}

			public bool IsBottomTabBarAvailable
			{
				get
				{
					return this.IsTabBarAvailable && this.TabBar is QTHorizontalExplorerBar;
				}
			}

			public IEnumerable<TabBarBase> TabBars
			{
				get
				{
					if (this.IsTabBarAvailable)
					{
						yield return this.TabBar;
					}
					if (this.IsSecondViewBarVisible)
					{
						yield return this.SecondViewBar;
					}
					if (this.IsThirdViewBarVisible)
					{
						yield return this.ThirdViewBar;
					}
					yield break;
				}
			}

			public TabBarBase GetTabBar(TargetView tv, bool fAllowNoTab = false)
			{
				switch (tv)
				{
				case TargetView.Default:
					if (this.IsTabBarAvailable)
					{
						return this.TabBar;
					}
					break;
				case TargetView.Second:
					if (this.IsSecondViewBarTabAvailable || (fAllowNoTab && this.IsSecondViewBarVisible))
					{
						return this.SecondViewBar;
					}
					break;
				case TargetView.Third:
					if (this.IsThirdViewBarTabAvailable || (fAllowNoTab && this.IsThirdViewBarVisible))
					{
						return this.ThirdViewBar;
					}
					break;
				}
				return null;
			}

			public IEnumerable<QTabItem> AllTabs
			{
				get
				{
					if (this.IsTabBarAvailable)
					{
						foreach (QTabItem qtabItem in this.TabBar.TabItems)
						{
							yield return qtabItem;
						}
						IEnumerator<QTabItem> enumerator = null;
					}
					if (this.IsSecondViewBarVisible)
					{
						foreach (QTabItem qtabItem2 in this.SecondViewBar.TabManager.Items)
						{
							yield return qtabItem2;
						}
						IEnumerator<QTabItem> enumerator = null;
					}
					if (this.IsThirdViewBarVisible)
					{
						foreach (QTabItem qtabItem3 in this.ThirdViewBar.TabManager.Items)
						{
							yield return qtabItem3;
						}
						IEnumerator<QTabItem> enumerator = null;
					}
					yield break;
					yield break;
				}
			}

			public QCommandBar CommandBar1st
			{
				get
				{
					return this.commandBar1st;
				}
				set
				{
					if (this.commandBar1st != value)
					{
						this.commandBar1st = value;
						if (value == null)
						{
							this.CommandBar1stHandle = IntPtr.Zero;
							this.explorerManager.OnInstanceUnregistered(true);
							return;
						}
						this.CommandBar1stHandle = value.Handle;
					}
				}
			}

			public QCommandBar2nd CommandBar2nd
			{
				get
				{
					return this.commandBar2nd;
				}
				set
				{
					if (this.commandBar2nd != value)
					{
						this.commandBar2nd = value;
						if (value == null)
						{
							this.CommandBar2ndHandle = IntPtr.Zero;
							this.explorerManager.OnInstanceUnregistered(true);
							return;
						}
						this.CommandBar2ndHandle = value.Handle;
					}
				}
			}

			public QCommandBarVertical CommandBarVrt
			{
				get
				{
					return this.commandBarVrt;
				}
				set
				{
					if (this.commandBarVrt != value)
					{
						this.commandBarVrt = value;
						if (value == null)
						{
							this.CommandBarVrtHandle = IntPtr.Zero;
							this.explorerManager.OnInstanceUnregistered(true);
							return;
						}
						this.CommandBarVrtHandle = value.Handle;
					}
				}
			}

			public IntPtr CommandBar1stHandle { get; set; }

			public IntPtr CommandBar2ndHandle { get; set; }

			public IntPtr CommandBarVrtHandle { get; set; }

			public bool IsCommandBar1stVisible
			{
				get
				{
					return ExplorerManager.ToolbarManager.IsToolBarVisibleCore(this.CommandBar1st);
				}
			}

			public bool IsCommandBar1stAvailable
			{
				get
				{
					return ExplorerManager.ToolbarManager.IsToolBarAvailableCore(this.CommandBar1st);
				}
			}

			public bool IsCommandBar2ndVisible
			{
				get
				{
					return ExplorerManager.ToolbarManager.IsToolBarVisibleCore(this.CommandBar2nd);
				}
			}

			public bool IsCommandBar2ndAvailable
			{
				get
				{
					return ExplorerManager.ToolbarManager.IsToolBarAvailableCore(this.CommandBar2nd);
				}
			}

			public bool IsCommandBarVrtVisible
			{
				get
				{
					return ExplorerManager.ToolbarManager.IsToolBarVisibleCore(this.CommandBarVrt);
				}
			}

			public bool IsCommandBarVrtAvailable
			{
				get
				{
					return ExplorerManager.ToolbarManager.IsToolBarAvailableCore(this.CommandBarVrt);
				}
			}

			public ICommandControlOwner[] CommandControlOwners
			{
				get
				{
					return new ICommandControlOwner[]
					{
						this.CommandBar1st,
						this.CommandBar2nd,
						this.CommandBarVrt,
						this.ThirdViewBar
					};
				}
			}

			public bool FirstVisibleCommandControlOwner(Func<ICommandControlOwner, bool> func = null)
			{
				foreach (ICommandControlOwner commandControlOwner in this.CommandControlOwners)
				{
					BandObject bandObject = commandControlOwner as BandObject;
					if (bandObject != null && ExplorerManager.ToolbarManager.IsToolBarVisibleCore(bandObject) && (func == null || func(commandControlOwner)))
					{
						return true;
					}
				}
				return false;
			}

			public void AllAvailableCommandControlOwner(Action<ICommandControlOwner> action)
			{
				foreach (ICommandControlOwner commandControlOwner in this.CommandControlOwners)
				{
					BandObject bandObject = commandControlOwner as BandObject;
					if (bandObject != null && ExplorerManager.ToolbarManager.IsToolBarAvailableCore(bandObject))
					{
						action(commandControlOwner);
					}
				}
			}

			public IEnumerable<ICommandControlOwner> AvailableCommandControlOwners
			{
				get
				{
					foreach (ICommandControlOwner commandControlOwner in this.CommandControlOwners)
					{
						BandObject bandObject = commandControlOwner as BandObject;
						if (bandObject != null && ExplorerManager.ToolbarManager.IsToolBarVisibleCore(bandObject))
						{
							yield return commandControlOwner;
						}
					}
					ICommandControlOwner[] array = null;
					yield break;
				}
			}

			public QManagementBar ManagementBar
			{
				get
				{
					return this.managementBar;
				}
				set
				{
					if (this.managementBar != value)
					{
						this.managementBar = value;
						if (value == null)
						{
							this.explorerManager.OnInstanceUnregistered(false);
						}
					}
				}
			}

			public QSecondViewBar SecondViewBar
			{
				get
				{
					return this.secondViewBar;
				}
				set
				{
					if (this.secondViewBar != value)
					{
						this.secondViewBar = value;
						if (value == null)
						{
							this.SecondViewBarHandle = IntPtr.Zero;
							this.explorerManager.OnInstanceUnregistered(false);
							return;
						}
						this.SecondViewBarHandle = value.Handle;
					}
				}
			}

			public IntPtr SecondViewBarHandle { get; set; }

			public bool IsSecondViewBarVisible
			{
				get
				{
					return this.IsSecondViewBarAvailable && (PInvoke.IsWindowVisible(this.SecondViewBarHandle) || this.explorerManager.IsInTray());
				}
			}

			public bool IsSecondViewBarAvailable
			{
				get
				{
					return ExplorerManager.ToolbarManager.IsToolBarAvailableCore(this.SecondViewBar);
				}
			}

			public bool IsSecondViewBarTabAvailable
			{
				get
				{
					return this.IsSecondViewBarVisible && this.SecondViewBar.IsActiveTabAvailable;
				}
			}

			public bool SecondViewHasFocus
			{
				get
				{
					return this.SecondViewBar != null && this.SecondViewBar.IsHandleCreated && this.SecondViewBar.Visible && this.SecondViewBar.HasFocus;
				}
			}

			public void ShowSecondView(bool fShow)
			{
				if (fShow ^ this.IsSecondViewBarVisible)
				{
					if (fShow)
					{
						bool isBottomTabBarVisible = this.IsBottomTabBarVisible;
						Config.Set(Scts.ExtraViewVisibleMode2nd, isBottomTabBarVisible ? 2 : 1);
						this.Show(Toolbar.SecondViewBar, true, false);
						if (isBottomTabBarVisible && this.IsSecondViewBarAvailable)
						{
							this.Show(Toolbar.TabBar, true, false);
							return;
						}
					}
					else
					{
						if (Config.Get(Scts.ExtraViewVisibleMode2nd) == 2)
						{
							this.Show(Toolbar.BottomTabBar, true, false);
						}
						else
						{
							this.Show(Toolbar.SecondViewBar, false, false);
						}
						Config.Set(Scts.ExtraViewVisibleMode2nd, 0);
					}
				}
			}

			public bool IsPriorityExtraViewBarVisible
			{
				get
				{
					if (!Config.Bool(Scts.ExtraViewPriority))
					{
						return this.IsSecondViewBarVisible;
					}
					return this.IsThirdViewBarVisible;
				}
			}

			public bool IsNonPriorityExtraViewBarVisible
			{
				get
				{
					if (!Config.Bool(Scts.ExtraViewPriority))
					{
						return this.IsThirdViewBarVisible;
					}
					return this.IsSecondViewBarVisible;
				}
			}

			public QSecondViewBar PriorityExtraViewBar
			{
				get
				{
					if (!Config.Bool(Scts.ExtraViewPriority))
					{
						return this.SecondViewBar;
					}
					return this.ThirdViewBar;
				}
			}

			public QSecondViewBar NonPriorityExtraViewBar
			{
				get
				{
					if (!Config.Bool(Scts.ExtraViewPriority))
					{
						return this.ThirdViewBar;
					}
					return this.SecondViewBar;
				}
			}

			public QThirdViewBar ThirdViewBar
			{
				get
				{
					return this.thirdViewBar;
				}
				set
				{
					if (this.thirdViewBar != value)
					{
						this.thirdViewBar = value;
						if (value == null)
						{
							this.ThirdViewBarHandle = IntPtr.Zero;
							this.explorerManager.OnInstanceUnregistered(false);
							return;
						}
						this.ThirdViewBarHandle = value.Handle;
					}
				}
			}

			public IntPtr ThirdViewBarHandle { get; set; }

			public bool IsThirdViewBarVisible
			{
				get
				{
					return this.IsThirdViewBarAvailable && (PInvoke.IsWindowVisible(this.ThirdViewBarHandle) || this.explorerManager.IsInTray());
				}
			}

			public bool IsThirdViewBarAvailable
			{
				get
				{
					return ExplorerManager.ToolbarManager.IsToolBarAvailableCore(this.ThirdViewBar);
				}
			}

			public bool IsThirdViewBarTabAvailable
			{
				get
				{
					return this.IsThirdViewBarVisible && this.ThirdViewBar.IsActiveTabAvailable;
				}
			}

			public bool ThirdViewHasFocus
			{
				get
				{
					return this.ThirdViewBar != null && this.ThirdViewBar.IsHandleCreated && this.ThirdViewBar.Visible && this.ThirdViewBar.HasFocus;
				}
			}

			public void ShowThirdView(bool fShow)
			{
				if (fShow ^ this.IsThirdViewBarVisible)
				{
					if (fShow)
					{
						bool isCommandBarVrtVisible = this.IsCommandBarVrtVisible;
						Config.Set(Scts.ExtraViewVisibleMode3rd, isCommandBarVrtVisible ? 2 : 1);
						this.Show(Toolbar.ThirdViewBar, true, false);
						if (isCommandBarVrtVisible && this.IsThirdViewBarAvailable)
						{
							this.ThirdViewBar.ResetSize(Config.EnsureRange(this.ThirdViewBar.RestoreWidth, 1024, 372));
							return;
						}
					}
					else
					{
						this.save3rdViewBarWidth();
						if (Config.Get(Scts.ExtraViewVisibleMode3rd) == 2)
						{
							this.fNowHiding3rdViewBar = true;
							this.Show(Toolbar.CommandBarVertical, true, false);
						}
						else
						{
							this.Show(Toolbar.ThirdViewBar, false, false);
						}
						Config.Set(Scts.ExtraViewVisibleMode3rd, 0);
					}
				}
			}

			public bool IsVerticalCommandBarEnabledInThirdView
			{
				get
				{
					return this.IsThirdViewBarVisible && Config.Get(Scts.ExtraViewVisibleMode3rd) == 2;
				}
			}

			void save3rdViewBarWidth()
			{
				if (this.IsThirdViewBarVisible)
				{
					this.ThirdViewBar.RestoreWidth = this.ThirdViewBar.Width;
				}
			}

			public bool IsExtraViewAvailable(TargetView targetView)
			{
				if (targetView != TargetView.Second)
				{
					return targetView == TargetView.Third && this.IsThirdViewBarAvailable;
				}
				return this.IsSecondViewBarAvailable;
			}

			public bool IsExtraViewVisible(TargetView targetView)
			{
				if (targetView != TargetView.Second)
				{
					return targetView == TargetView.Third && this.IsThirdViewBarVisible;
				}
				return this.IsSecondViewBarVisible;
			}

			public QSecondViewBar GetExtraViewBar(TargetView targetView)
			{
				if (targetView == TargetView.Second)
				{
					return this.SecondViewBar;
				}
				if (targetView != TargetView.Third)
				{
					return null;
				}
				return this.ThirdViewBar;
			}

			public TargetView GetTheOtherView(TargetView viewFrom)
			{
				if (viewFrom != TargetView.Default)
				{
					return TargetView.Default;
				}
				bool flag = Config.Bool(Scts.ExtraViewPriority);
				TargetView result = flag ? TargetView.Third : TargetView.Second;
				TargetView result2 = flag ? TargetView.Second : TargetView.Third;
				bool flag2 = flag ? this.IsThirdViewBarVisible : this.IsSecondViewBarVisible;
				bool flag3 = flag ? this.IsSecondViewBarVisible : this.IsThirdViewBarVisible;
				if (flag2)
				{
					return result;
				}
				if (flag3)
				{
					return result2;
				}
				return result;
			}

			public TargetView GetPriorityView()
			{
				if (!Config.Bool(Scts.ExtraViewPriority))
				{
					return TargetView.Second;
				}
				return TargetView.Third;
			}

			public bool TryGetAvailableExtraViewBar(TargetView view, out QSecondViewBar bar)
			{
				bar = null;
				if (view != TargetView.Second)
				{
					if (view != TargetView.Third)
					{
						throw new ArgumentException();
					}
					if (this.IsThirdViewBarAvailable)
					{
						bar = this.ThirdViewBar;
						return true;
					}
					return false;
				}
				else
				{
					if (this.IsSecondViewBarAvailable)
					{
						bar = this.SecondViewBar;
						return true;
					}
					return false;
				}
			}

			public void AllTabAvailableExtraViewBar(Action<QSecondViewBar> action)
			{
				if (this.IsSecondViewBarTabAvailable)
				{
					action(this.SecondViewBar);
				}
				if (this.IsThirdViewBarTabAvailable)
				{
					action(this.ThirdViewBar);
				}
			}

			public void AllExtraCustomViews(Action<ExtraView> action)
			{
				Action<QTabItemWithView> __9__1;
				this.AllTabAvailableExtraViewBar(delegate(QSecondViewBar bar)
				{
					IEnumerable<QTabItemWithView> enumerable = bar.TabManager.Items.OfType<QTabItemWithView>();
					Action<QTabItemWithView> action2;
					if ((action2 = __9__1) == null)
					{
						action2 = (__9__1 = delegate(QTabItemWithView tab)
						{
							action(tab.View);
						});
					}
					enumerable.ForEach(action2);
				});
			}

			public void ShowExtraView(TargetView view, bool fShow)
			{
				if (view == TargetView.Second)
				{
					this.ShowSecondView(fShow);
					return;
				}
				if (view == TargetView.Third)
				{
					this.ShowThirdView(fShow);
				}
			}

			public IEnumerable<CustomViewBase> Views
			{
				get
				{
					yield return this.explorerManager.View;
					if (this.IsSecondViewBarTabAvailable)
					{
						yield return this.SecondViewBar.ActiveTab.View;
					}
					if (this.IsThirdViewBarTabAvailable)
					{
						yield return this.ThirdViewBar.ActiveTab.View;
					}
					yield break;
				}
			}

			public IEnumerable<CustomViewBase> ExtraViews
			{
				get
				{
					if (this.IsSecondViewBarTabAvailable)
					{
						yield return this.SecondViewBar.ActiveTab.View;
					}
					if (this.IsThirdViewBarTabAvailable)
					{
						yield return this.ThirdViewBar.ActiveTab.View;
					}
					yield break;
				}
			}

			ExplorerManager explorerManager;

			QTTabBarClass tabBar;

			QTTabBarClass tabBarAnother;

			QCommandBar commandBar1st;

			QCommandBar2nd commandBar2nd;

			QCommandBarVertical commandBarVrt;

			QManagementBar managementBar;

			QSecondViewBar secondViewBar;

			QThirdViewBar thirdViewBar;

			bool fNowHiding3rdViewBar;
		}
	}
}
