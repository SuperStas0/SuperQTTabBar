using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	sealed class ExplorerBrowser : UserControl, __IServiceProvider, IExplorerPaneVisibility, IExplorerBrowserEvents, ICommDlgBrowser3
	{
		public ExplorerBrowser(NavigationLog navigationLog, ExtraView owner, IntPtr hwndOwner)
		{
			this.NavigationLog = navigationLog;
			this.owner = owner;
			this.Text = "QTTabExplorerBrowserContainer";
			this.hwndOwner = hwndOwner;
			if (QEnvironment.RightToLeft)
			{
				this.RightToLeft = RightToLeft.Yes;
			}
		}

		void InitializeBrowser()
		{
			try
			{
				this.CreateBrowser();
				if (this.fVistaLayoutPending)
				{
					IFolderViewOptions folderViewOptions = this.explorerBrowserCore as IFolderViewOptions;
					if (folderViewOptions != null)
					{
						folderViewOptions.SetFolderViewOptions(FOLDERVIEWOPTIONS.FVO_VISTALAYOUT, FOLDERVIEWOPTIONS.FVO_VISTALAYOUT);
					}
				}
				PInvoke.IUnknown_SetSite(this.explorerBrowserCore, this);
				this.explorerBrowserCore.Advise(Marshal.GetComInterfaceForObject(this, typeof(IExplorerBrowserEvents)), out this.eventsCookie);
				this.viewEvents = new ShellFolderViewEventsSink(this);
				FOLDERSETTINGS foldersettings = default(FOLDERSETTINGS);
				foldersettings.fFlags = (FOLDERFLAGS.FWF_AUTOARRANGE | FOLDERFLAGS.FWF_SNAPTOGRID | FOLDERFLAGS.FWF_SHOWSELALWAYS);
				if (this.VistaLayout)
				{
					if (!Config.Bool(Scts.AlwaysColumnHeader))
					{
						foldersettings.fFlags |= FOLDERFLAGS.FWF_NOHEADERINALLVIEWS;
					}
				}
				else
				{
					foldersettings.fFlags |= FOLDERFLAGS.FWF_NOHEADERINALLVIEWS;
				}
				Rectangle windowRect = PInvoke.GetWindowRect(this.hwndOwner);
				RECT rect = new RECT
				{
					left = 0,
					top = 0,
					right = windowRect.Width,
					bottom = windowRect.Height
				};
				this.explorerBrowserCore.Initialize(base.Handle, ref rect, ref foldersettings);
				this.explorerBrowserCore.SetOptions(EXPLORER_BROWSER_OPTIONS.EBO_SHOWFRAMES);
				this.explorerBrowserCore.SetPropertyBag(typeof(ExplorerBrowser).FullName);
				if (this.antecreationNavigationTarget != null)
				{
					using (this.antecreationNavigationTarget)
					{
						if (!this.antecreationNavigationTarget.Resolved)
						{
							string path = this.antecreationNavigationTarget.Path;
							this.antecreationNavigationTarget.ResolveNetwork(base.Handle, ResolveOption.ModalUI, Config.ResolverLongTimeout);
							if (!this.antecreationNavigationTarget.Available)
							{
								this.owner.NotifyNavigationFailure(path);
							}
						}
						if (this.antecreationNavigationTarget.Available)
						{
							this.BrowseTo(this.antecreationNavigationTarget, false, this.pendingNavigationOptions.HasFlag(SBSP.PLAYNOSOUND), false);
						}
					}
					this.ClearPendings();
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		void ClearPendings()
		{
			this.antecreationNavigationTarget = null;
			this.pendingNavigationOptions = SBSP.DEFBROWSER;
			this.NavigationLog.PendingItemIDList = null;
		}

		void CreateBrowser()
		{
			if (this.explorerBrowserCore == null)
			{
				this.explorerBrowserCore = (new ExplorerBrowserClass() as IExplorerBrowser);
			}
		}

		void DestroyBrowser()
		{
			try
			{
				this.hwndBrowser = IntPtr.Zero;
				if (this.browserWindowSubclass != null)
				{
					this.browserWindowSubclass.ReleaseHandle();
					this.browserWindowSubclass = null;
				}
				if (this.explorerBrowserCore != null)
				{
					this.viewEvents.DisconnectFromView();
					this.explorerBrowserCore.Unadvise(this.eventsCookie);
					PInvoke.IUnknown_SetSite(this.explorerBrowserCore, null);
					this.explorerBrowserCore.Destroy();
					Marshal.ReleaseComObject(this.explorerBrowserCore);
					this.explorerBrowserCore = null;
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public void SetVistaLayout(bool fEnable)
		{
			if (this.VistaLayout != fEnable)
			{
				this.VistaLayout = fEnable;
				if (this.explorerBrowserCore != null)
				{
					IFolderViewOptions folderViewOptions = this.explorerBrowserCore as IFolderViewOptions;
					if (folderViewOptions != null)
					{
						folderViewOptions.SetFolderViewOptions(FOLDERVIEWOPTIONS.FVO_VISTALAYOUT, fEnable ? FOLDERVIEWOPTIONS.FVO_VISTALAYOUT : FOLDERVIEWOPTIONS.FVO_DEFAULT);
					}
					this.fVistaLayoutPending = false;
					return;
				}
				this.fVistaLayoutPending = fEnable;
			}
		}

		public void OnSettingChanged()
		{
			this.RefreshFolderSettings();
			this.CustomizeNavigationPane();
		}

		void RefreshFolderSettings()
		{
			if (this.explorerBrowserCore != null)
			{
				FOLDERSETTINGS foldersettings = default(FOLDERSETTINGS);
				foldersettings.fFlags = (FOLDERFLAGS.FWF_AUTOARRANGE | FOLDERFLAGS.FWF_SNAPTOGRID | FOLDERFLAGS.FWF_SHOWSELALWAYS);
				if (this.VistaLayout)
				{
					if (!Config.Bool(Scts.AlwaysColumnHeader))
					{
						foldersettings.fFlags |= FOLDERFLAGS.FWF_NOHEADERINALLVIEWS;
					}
				}
				else
				{
					foldersettings.fFlags |= FOLDERFLAGS.FWF_NOHEADERINALLVIEWS;
				}
				this.explorerBrowserCore.SetFolderSettings(ref foldersettings);
			}
		}

		unsafe NavigationPane GetNavigationWindow()
		{
			if (this.NavigationPaneEnabled && this.hwndBrowser != IntPtr.Zero)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				EnumWndProcUnsafe enumWndProcUnsafe = new EnumWndProcUnsafe(ExplorerBrowser.callbackEnumChildProc_NavigationPane);
				PInvoke.EnumChildWindows(this.hwndBrowser, enumWndProcUnsafe, (void*)ptr);
				GC.KeepAlive(enumWndProcUnsafe);
				if (*ptr != IntPtr.Zero)
				{
					return new NavigationPane(*ptr)
					{
						TargetView = this.owner.TargetView
					};
				}
			}
			return null;
		}

		unsafe static bool callbackEnumChildProc_NavigationPane(IntPtr hwnd, void* lParam)
		{
			if (PInvoke.GetClassName(hwnd) == "SysTreeView32")
			{
				if (lParam != null)
				{
					*(IntPtr*)lParam = hwnd;
				}
				return false;
			}
			return true;
		}

		void CustomizeNavigationPane()
		{
			bool flag = Config.Bool(Scts.FolderTreeForeColorEnabled);
			bool flag2 = Config.Bool(Scts.FolderTreeBackColorEnabled);
			if (flag2 || flag)
			{
				NavigationPane navigationPane = this.NavigationPane;
				if (navigationPane == null)
				{
					return;
				}
				navigationPane.UpdateColors(flag, flag2);
			}
		}

		public NavigationLog NavigationLog { get; set; }

		public IShellBrowser ShellBrowser
		{
			get
			{
				this.CreateBrowser();
				return this.explorerBrowserCore as IShellBrowser;
			}
		}

		public Color BorderColor
		{
			get
			{
				return this.borderColor;
			}
			set
			{
				if (this.borderColor != value)
				{
					this.borderColor = value;
					this.Refresh();
				}
			}
		}

		public ShellItem PendingShellItem
		{
			get
			{
				return this.antecreationNavigationTarget;
			}
		}

		bool VistaLayout { get; set; }

		public NavigationPane NavigationPane { get; set; }

		public int BrowseTo(ShellItem shellItem, bool fRelative = false, bool fNoSound = false, bool fNoFocus = false)
		{
			if (shellItem == null)
			{
				throw new ArgumentNullException("shellItem");
			}
			if (this.explorerBrowserCore == null)
			{
				if (this.antecreationNavigationTarget != null)
				{
					byte[] idl = this.antecreationNavigationTarget.IDL;
					this.ClearPendings();
					this.NavigationLog.OnNavigationComplete(idl, null);
				}
				this.antecreationNavigationTarget = shellItem.Clone();
				this.NavigationLog.PendingItemIDList = (ItemIDList)shellItem.IDL;
				this.pendingNavigationOptions = ((fNoSound ? SBSP.PLAYNOSOUND : SBSP.DEFBROWSER) | (fNoFocus ? SBSP.ACTIVATE_NOFOCUS : SBSP.DEFBROWSER));
				return 0;
			}
			int num = fRelative ? 4096 : 0;
			if (fNoSound)
			{
				num |= 2097152;
			}
			if (fNoFocus)
			{
				num |= 524288;
			}
			return this.explorerBrowserCore.BrowseToIDList(shellItem, num);
		}

		public int GoUp()
		{
			int num = -2147467259;
			if (this.explorerBrowserCore != null)
			{
				num = this.explorerBrowserCore.BrowseToIDList(IntPtr.Zero, 8192);
				if (num != 0)
				{
					this.owner.OnNavigationFailed(IntPtr.Zero, num, null, null);
				}
			}
			return num;
		}

		public void OnTraveling()
		{
			this.ClearPendings();
		}

		public void OnRenamed(IntPtr pidlNew)
		{
			if (this.explorerBrowserCore == null)
			{
				this.antecreationNavigationTarget = null;
			}
			this.fRenaming = true;
			using (ShellItem shellItem = new ShellItem(pidlNew, false))
			{
				this.BrowseTo(shellItem, false, true, false);
			}
			if (this.explorerBrowserCore == null)
			{
				this.fRenaming = false;
			}
		}

		void StartBusyTimer()
		{
			try
			{
				if (this.timerBusy == null)
				{
					this.timerBusy = new Timer();
					this.timerBusy.Interval = 300;
					this.timerBusy.Tick += this.timerBusy_Tick;
				}
				this.timerBusy.Restart();
			}
			catch (Exception)
			{
			}
		}

		void StopBusyTimer()
		{
			try
			{
				if (this.timerBusy != null)
				{
					this.timerBusy.Stop();
				}
			}
			catch (Exception)
			{
			}
		}

		void timerBusy_Tick(object sender, EventArgs e)
		{
			this.timerBusy.Stop();
			this.Busy = false;
		}

		public bool NavigationPaneEnabled { get; set; }

		public bool PreviewPaneVisible { get; set; }

		public bool DetailsPaneVisible { get; set; }

		public bool CommandBarVisible { get; set; }

		public void RefreshPaneVisibilities()
		{
			using (ShellItem shellItem = new ShellItem(this.NavigationLog.Current.IDL, false))
			{
				this.explorerBrowserCore.BrowseToIDList(shellItem, 0);
			}
		}

		protected override void OnCreateControl()
		{
			base.OnCreateControl();
			if (ExplorerManager.StartUpProcessComplete)
			{
				this.InitializeBrowser();
			}
		}

		protected override void OnVisibleChanged(EventArgs e)
		{
			if (!ExplorerManager.StartUpProcessComplete && base.Visible && this.explorerBrowserCore == null)
			{
				this.InitializeBrowser();
			}
			base.OnVisibleChanged(e);
		}

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				if (QEnvironment.RightToLeft)
				{
					createParams.ExStyle |= 4194304;
				}
				return createParams;
			}
		}

		protected override void OnSizeChanged(EventArgs e)
		{
			base.OnSizeChanged(e);
			if (this.explorerBrowserCore != null)
			{
				this.explorerBrowserCore.SetRect(IntPtr.Zero, new RECT(base.ClientRectangle));
			}
		}

		protected override void OnHandleDestroyed(EventArgs e)
		{
			this.DestroyBrowser();
			this.owner = null;
			if (this.timerBusy != null)
			{
				this.timerBusy.Dispose();
				this.timerBusy = null;
			}
			base.OnHandleDestroyed(e);
		}

		public override bool Focused
		{
			get
			{
				if (this.explorerBrowserCore != null)
				{
					return ((IInputObject)this.explorerBrowserCore).HasFocusIO() == 0;
				}
				return base.Focused;
			}
		}

		public void ForceFocus()
		{
			if (this.explorerBrowserCore != null)
			{
				((IInputObject)this.explorerBrowserCore).UIActivateIO(true, null);
			}
		}

		bool browserWindowSubclassProc(ref Message msg)
		{
			if (msg.Msg == 133)
			{
				IntPtr windowDC = PInvoke.GetWindowDC(msg.HWnd);
				try
				{
					Rectangle windowRect = PInvoke.GetWindowRect(msg.HWnd);
					using (Graphics graphics = Graphics.FromHdcInternal(windowDC))
					{
						using (Pen pen = new Pen(this.BorderColor))
						{
							graphics.DrawRectangle(pen, 0, 0, windowRect.Width - 1, windowRect.Height - 1);
						}
					}
				}
				finally
				{
					PInvoke.ReleaseDC(msg.HWnd, windowDC);
				}
				msg.Result = IntPtr.Zero;
				return true;
			}
			if (msg.Msg == RegisteredMessage.ShellContextmenuHandler)
			{
				this.owner.OnExplorerBrowserEvents(new ExplorerBrowserEventArgs(ExplorerBrowserEventAction.DynamicVerbInvoked)
				{
					Message = msg
				});
				return true;
			}
			if (msg.Msg == RegisteredMessage.AreYouExtraView)
			{
				msg.Result = (IntPtr)((int)this.owner.TargetView);
				return true;
			}
			if (msg.Msg == RegisteredMessage.GetExplorerManagerWindow)
			{
				msg.Result = ExplorerManager.ThreadInstance.Handle;
				return true;
			}
			return false;
		}

		public unsafe bool ProcessViewKey(MSG* msg)
		{
			int num = 1;
			if (PInvoke.IsChild(this.hwndBrowser, msg->hwnd))
			{
				IInputObject inputObject = this.explorerBrowserCore as IInputObject;
				if (inputObject != null && inputObject.HasFocusIO() == 0)
				{
					Keys keys = MCR.KEYSFROMWPARAM(msg->wParam);
					bool flag = MCR.KEYMESSAGEFLAGS_REPEAT(msg->lParam);
					MSG msg2 = *msg;
					if (keys != Keys.Back)
					{
						if (keys == Keys.Return)
						{
							return false;
						}
					}
					else if (msg->hwnd == this.owner.ListViewHandle)
					{
						if (!flag)
						{
							if (Config.Bool(Scts.ViewBSKeyGoUp))
							{
								goto IL_98;
							}
							this.owner.OnExplorerBrowserEvents(new ExplorerBrowserEventArgs(ExplorerBrowserEventAction.GoingBack));
						}
						return true;
					}
					IL_98:
					MSG msg3 = *msg;
					num = inputObject.TranslateAcceleratorIO(ref msg3);
					*msg = msg3;
				}
			}
			return num == 0;
		}

		int __IServiceProvider.QueryService(Guid guidService, Guid riid, out IntPtr ppvObject)
		{
			int result;
			if (guidService.Equals(COMGUIDS.IID_IExplorerPaneVisibility))
			{
				ppvObject = Marshal.GetComInterfaceForObject(this, typeof(IExplorerPaneVisibility));
				result = 0;
			}
			else if (guidService.Equals(COMGUIDS.IID_ICommDlgBrowser))
			{
				if (riid.Equals(COMGUIDS.IID_ICommDlgBrowser))
				{
					ppvObject = Marshal.GetComInterfaceForObject(this, typeof(ICommDlgBrowser3));
					result = 0;
				}
				else if (riid.Equals(COMGUIDS.IID_ICommDlgBrowser3))
				{
					ppvObject = Marshal.GetComInterfaceForObject(this, typeof(ICommDlgBrowser3));
					result = 0;
				}
				else
				{
					ppvObject = IntPtr.Zero;
					result = -2147467262;
				}
			}
			else
			{
				ppvObject = IntPtr.Zero;
				result = -2147467262;
			}
			return result;
		}

		int IExplorerPaneVisibility.GetPaneState(ref Guid explorerPane, out ExplorerPaneState peps)
		{
			peps = ExplorerPaneState.DoNotCare;
			string a = explorerPane.ToString();
			if (!(a == "cb316b22-25f7-42b8-8a09-540d23a43c2f"))
			{
				if (!(a == "d9745868-ca5f-4a76-91cd-f5a129fbb076"))
				{
					if (!(a == "43abf98b-89b8-472d-b9ce-e69b8229f019"))
					{
						if (!(a == "893c63d1-45c8-4d17-be19-223be71be365"))
						{
							peps = ExplorerPaneState.DoNotCare;
						}
						else
						{
							peps = ((this.PreviewPaneVisible ? ExplorerPaneState.DefaultOn : ExplorerPaneState.DefaultOff) | ExplorerPaneState.Force);
						}
					}
					else
					{
						peps = ((this.DetailsPaneVisible ? ExplorerPaneState.DefaultOn : ExplorerPaneState.DefaultOff) | ExplorerPaneState.Force);
					}
				}
				else
				{
					peps = ((this.CommandBarVisible ? ExplorerPaneState.DefaultOn : ExplorerPaneState.DefaultOff) | ExplorerPaneState.Force);
				}
			}
			else
			{
				peps = ((this.NavigationPaneEnabled ? ExplorerPaneState.DefaultOn : ExplorerPaneState.DefaultOff) | ExplorerPaneState.Force);
			}
			return 0;
		}

		int IExplorerBrowserEvents.OnNavigationPending(IntPtr pidlFolder)
		{
			this.StopBusyTimer();
			this.Busy = true;
			bool flag = this.owner.OnNavigationPending(pidlFolder);
			if (!flag)
			{
				this.fViewFocusingPending = (PInvoke.GetFocus() == this.owner.ListViewHandle);
			}
			if (!flag)
			{
				return 0;
			}
			return -2147023673;
		}

		int IExplorerBrowserEvents.OnViewCreated(IShellView psv)
		{
			if (this.browserWindowSubclass == null)
			{
				IOleWindow oleWindow = this.explorerBrowserCore as IOleWindow;
				if (oleWindow != null)
				{
					oleWindow.GetWindow(out this.hwndBrowser);
					if (this.hwndBrowser != IntPtr.Zero)
					{
						this.browserWindowSubclass = new WindowSubclass(this.hwndBrowser, new WindowSubclass.SubclassingProcedure(this.browserWindowSubclassProc));
					}
				}
			}
			this.viewEvents.ConnectToView(psv);
			if (this.owner != null)
			{
				this.owner.OnViewCreated(psv);
			}
			return 0;
		}

		int IExplorerBrowserEvents.OnNavigationComplete(IntPtr pidlFolder)
		{
			if (!this.fRenaming)
			{
				this.owner.OnNavigationComplete(pidlFolder, null);
				if (this.NavigationPaneEnabled)
				{
					ActionDelayer.Add(delegate()
					{
						if (this.NavigationPane == null || !PInvoke.IsWindow(this.NavigationPane.Handle))
						{
							this.NavigationPane = this.GetNavigationWindow();
							this.CustomizeNavigationPane();
							return this.NavigationPane != null;
						}
						return true;
					}, 100, 500, 6);
				}
				if (this.fViewFocusingPending)
				{
					PInvoke.SetFocus(this.owner.ListViewHandle);
				}
				if (this.fFirstNavigationComplete && Config.Get(Scts.PlaySoundOnNavigation) != 2)
				{
					FileOperationSound.PlayNavSound();
				}
				this.fFirstNavigationComplete = true;
			}
			this.fRenaming = false;
			this.StartBusyTimer();
			return 0;
		}

		int IExplorerBrowserEvents.OnNavigationFailed(IntPtr pidlFolder)
		{
			if (!this.fRenaming)
			{
				this.owner.OnNavigationFailed(pidlFolder, 0, null, null);
				this.fViewFocusingPending = false;
			}
			this.fRenaming = false;
			this.Busy = false;
			return 0;
		}

		int ICommDlgBrowser3.OnDefaultCommand(IntPtr ppshv)
		{
			return 1;
		}

		int ICommDlgBrowser3.OnStateChange(IntPtr ppshv, CommDlgBrowserStateChange uChange)
		{
			return 0;
		}

		int ICommDlgBrowser3.IncludeObject(IntPtr ppshv, IntPtr pidl)
		{
			return 0;
		}

		int ICommDlgBrowser3.GetDefaultMenuText(IShellView shellView, IntPtr text, int cchMax)
		{
			return 1;
		}

		int ICommDlgBrowser3.GetViewFlags(out CommDlgBrowser2ViewFlags pdwFlags)
		{
			pdwFlags = CommDlgBrowser2ViewFlags.NoIncludeItem;
			return 0;
		}

		int ICommDlgBrowser3.Notify(IntPtr pshv, int notifyType)
		{
			return 0;
		}

		int ICommDlgBrowser3.GetCurrentFilter(IntPtr pszFileSpec, int cchFileSpec)
		{
			return 0;
		}

		int ICommDlgBrowser3.OnColumnClicked(IShellView ppshv, int iColumn)
		{
			return 0;
		}

		int ICommDlgBrowser3.OnPreViewCreated(IShellView ppshv)
		{
			return 0;
		}

		internal void FireSelectionChanged()
		{
			this.owner.OnSelectionChanged();
		}

		internal void FireContentChanged()
		{
			this.owner.OnContentChanged();
		}

		internal void FireContentEnumerationComplete()
		{
			this.owner.OnContentEnumerationComplete();
			this.Busy = false;
		}

		internal void FireSelectedItemChanged()
		{
			this.owner.OnSelectedItemChanged();
		}

		internal void FireBeginDrag()
		{
			this.owner.OnBeginDrag();
		}

		[Conditional("DEBUG")]
		public void Debug()
		{
		}

		IExplorerBrowser explorerBrowserCore;

		int eventsCookie;

		ShellItem antecreationNavigationTarget;

		SBSP pendingNavigationOptions;

		ShellFolderViewEventsSink viewEvents;

		bool fVistaLayoutPending;

		bool fViewFocusingPending;

		bool fFirstNavigationComplete;

		bool fRenaming;

		WindowSubclass browserWindowSubclass;

		IntPtr hwndBrowser;

		IntPtr hwndOwner;

		ExtraView owner;

		Color borderColor = QEnvironment.LaterThan7 ? SystemColors.Window : Color.Silver;

		public const string WINDOWTEXT = "QTTabExplorerBrowserContainer";

		Timer timerBusy;

		const int INTERVAL_BUSYTIMER = 300;

		public volatile bool Busy;
	}
}
