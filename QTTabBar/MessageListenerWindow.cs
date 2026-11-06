using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class MessageListenerWindow : Form
	{
		MessageListenerWindow()
		{
			this.InitializeComponent();
			this.CreateHandle();
		}

		public static void CreateListenerWindow()
		{
			Thread thread = new Thread(delegate()
			{
				MessageListenerWindow messageListenerWindow = new MessageListenerWindow();
				MessageListenerWindow.hwnd = messageListenerWindow.Handle;
				MessageListenerWindow.Instance = messageListenerWindow;
				if (QEnvironment.IsShellProcess)
				{
					using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar"))
					{
						if (registryKey != null)
						{
							RegistryUtil.WritePtr("MessageListenerWindow", registryKey, MessageListenerWindow.hwnd);
						}
					}
					MessageListenerWindow.fShellProcess = true;
					MessageListenerWindow.EnableDesktopTool();
				}
				MessageListenerWindow.remoteServer = new ScriptingRemoteServer();
				MessageListenerWindow.StartWatchingShellChange(MessageListenerWindow.hwnd);
				if (MessageListenerWindow.registrationID == 0)
				{
					ActionDelayer.Add(delegate()
					{
						MessageListenerWindow.StartWatchingShellChange(MessageListenerWindow.hwnd);
					}, 5000);
				}
				Application.EnableVisualStyles();
				Application.Run();
			});
			thread.SetApartmentState(ApartmentState.STA);
			thread.IsBackground = true;
			thread.Start();
		}

		static void EnableDesktopTool()
		{
			MessageListenerWindow.desktopTool = new DesktopTool();
		}

		public static IEnumerable<IntPtr> Handles
		{
			get
			{
				IntPtr shellWindowHandle = MessageListenerWindow.ShellWindowHandle;
				if (shellWindowHandle != IntPtr.Zero)
				{
					yield return shellWindowHandle;
				}
				List<IntPtr> lst = new List<IntPtr>();
				EnumWndProc enumWndProc = delegate(IntPtr hwnd, IntPtr lParam)
				{
					if (PInvoke.GetWindowText(hwnd) == "QTTabBarMessageListenerWindow")
					{
						lst.Add(hwnd);
					}
					return true;
				};
				PInvoke.EnumWindows(enumWndProc, IntPtr.Zero);
				GC.KeepAlive(enumWndProc);
				foreach (IntPtr intPtr in lst)
				{
					yield return intPtr;
				}
				List<IntPtr>.Enumerator enumerator = default(List<IntPtr>.Enumerator);
				yield break;
				yield break;
			}
		}

		public static void Exit()
		{
			if (MessageListenerWindow.registrationID != 0)
			{
				PInvoke.SHChangeNotifyDeregister(MessageListenerWindow.registrationID);
				MessageListenerWindow.registrationID = 0;
			}
			QUIAutomation.Exit();
			QConcurrent.Exit();
			Application.ExitThread();
		}

		public static IntPtr WindowHandle
		{
			get
			{
				return MessageListenerWindow.hwnd;
			}
		}

		public static IntPtr ShellWindowHandle
		{
			get
			{
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar", true))
				{
					if (registryKey != null)
					{
						IntPtr intPtr = RegistryUtil.ReadPtr("MessageListenerWindow", registryKey);
						if (PInvoke.IsWindow(intPtr))
						{
							return intPtr;
						}
						RegistryUtil.WritePtr("MessageListenerWindow", registryKey, IntPtr.Zero);
					}
				}
				return IntPtr.Zero;
			}
		}

		public static MessageListenerWindow Instance { get; set; }

		public static bool IsKeyFinderVisible
		{
			get
			{
				return MessageListenerWindow.fKeyFinderVisible;
			}
		}

		static void StartWatchingShellChange(IntPtr hwnd)
		{
			using (ShellItem shellItem = new ShellItem(COMGUIDS.FOLDERID_Desktop))
			{
				if (shellItem.Available)
				{
					SHChangeNotifyEntry shchangeNotifyEntry = default(SHChangeNotifyEntry);
					shchangeNotifyEntry.pidl = shellItem;
					shchangeNotifyEntry.fRecursive = true;
					SHCNE fEvents = SHCNE.RENAMEITEM | SHCNE.CREATE | SHCNE.DELETE | SHCNE.MKDIR | SHCNE.RMDIR | SHCNE.MEDIAINSERTED | SHCNE.MEDIAREMOVED | SHCNE.DRIVEREMOVED | SHCNE.DRIVEADD | SHCNE.UPDATEITEM | SHCNE.RENAMEFOLDER;
					MessageListenerWindow.registrationID = PInvoke.SHChangeNotifyRegister(hwnd, SHCNRF.InterruptLevel | SHCNRF.ShellLevel | SHCNRF.NewDelivery, fEvents, 32780, 1, ref shchangeNotifyEntry);
				}
			}
		}

		unsafe static void OnShellChangeNotified(IntPtr wParam, IntPtr lParam)
		{
			IntPtr intPtr2;
			int num;
			IntPtr intPtr = PInvoke.SHChangeNotification_Lock(wParam, (int)lParam, out intPtr2, out num);
			if (intPtr != IntPtr.Zero)
			{
				try
				{
					if (intPtr2 != IntPtr.Zero)
					{
						IntPtr* ptr = (IntPtr*)((void*)intPtr2);
						IntPtr intPtr3 = *ptr;
						IntPtr intPtr4 = ptr[sizeof(IntPtr) / sizeof(IntPtr)];
						if (intPtr3 != IntPtr.Zero)
						{
							ShellNotifyInfo* ptr2 = stackalloc ShellNotifyInfo[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(ShellNotifyInfo))];
							ptr2->pidl1 = intPtr3;
							ptr2->pidl2 = intPtr4;
							ptr2->lEvent = num;
							int num2 = 1;
							foreach (IntPtr hWnd in InstanceManager.ExplorerManagers())
							{
								PInvoke.SendMessage(hWnd, 48648, num2, (void*)ptr2);
								num2 = 0;
							}
							if (num == 1 || num == 131072)
							{
								using (ShellItem shellItem = new ShellItem(intPtr3, false))
								{
									using (ShellItem shellItem2 = new ShellItem(intPtr4, false))
									{
										if (!Config.Bool(Scts.ViewExtClrIgnoreRename))
										{
											ViewColorManager.Update(shellItem.Path, shellItem2.Path, MessageListenerWindow.fShellProcess);
										}
										OperationLogger.Add(OperationLogger.LogOperation.Rename, OperationLogger.LogSite.Unknown, 0, shellItem.ComObject, shellItem2.ComObject, false, null);
									}
								}
							}
							DriveMonitor.Notify((SHCNE)num, ShellMethods.GetPath(intPtr3));
						}
					}
				}
				catch (Exception)
				{
				}
				finally
				{
					PInvoke.SHChangeNotification_Unlock(intPtr);
				}
			}
		}

		protected unsafe override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 74)
			{
				if (msg <= 22)
				{
					if (msg != 21)
					{
						if (msg == 22)
						{
							if (m.WParam != IntPtr.Zero && QEnvironment.IsShellProcess)
							{
								if (Config.Bool(Scts.RecentTabPerSession))
								{
									RecentTabManager.Clear();
								}
								if (Config.Bool(Scts.RecentFilePerSession))
								{
									RecentFileManager.Clear();
								}
								if (Config.Bool(Scts.LogFileOperations))
								{
									OperationLogger.Serialize();
								}
							}
						}
					}
					else
					{
						ActionDelayer.Add(delegate()
						{
							ViewColorManager.BackgroundColorCache.Invalidate();
							CompatibleView.UpdateDesktopFocusedColor();
						}, 1000);
					}
				}
				else
				{
					if (msg == 26)
					{
						string a = string.Empty;
						try
						{
							if (m.LParam != IntPtr.Zero)
							{
								a = Marshal.PtrToStringUni(m.LParam);
							}
						}
						catch
						{
						}
						if (!(a == "Environment"))
						{
							if (!(a == "ImmersiveColorSet"))
							{
								QEnvironment.RefreshShellStateValues();
							}
							else if (!this.fNoMoreImmersiveColorSet)
							{
								QEnvironment.RefreshShellStateValues();
								ShellColors.Refresh();
								InstanceManager.SyncToolbarColorThreads();
								this.fNoMoreImmersiveColorSet = true;
								ActionDelayer.Add(delegate()
								{
									this.fNoMoreImmersiveColorSet = false;
								}, 3000);
							}
						}
						else
						{
							LauncherManager.SetDirty();
						}
						if ((int)((long)m.WParam) == 20)
						{
							CompatibleView.UpdateDesktopFocusedColor();
						}
						m.Result = IntPtr.Zero;
						return;
					}
					if (msg == 74)
					{
						COPYDATASTRUCT* ptr = (COPYDATASTRUCT*)((void*)m.LParam);
						int num = (int)ptr->dwData;
						if (num == 32782)
						{
							if (MessageListenerWindow.fileHashComputer != null)
							{
								string[] array = ShellMethods.ExtractZeroDelimitedStrings(ptr->lpData, ptr->cbData, true);
								if (array != null)
								{
									MessageListenerWindow.fileHashComputer.ShowFormCore(array);
								}
								m.Result = (IntPtr)1;
							}
							return;
						}
						if (num == 32801)
						{
							InterProcComHeader interProcComHeader;
							byte[][] array2 = InterProcessCommunication.DeserializePtr<byte[]>(ptr->lpData, ptr->cbData, out interProcComHeader);
							int option = interProcComHeader.Option1;
							TargetView option2 = (TargetView)interProcComHeader.Option2;
							if (array2.Length != 0)
							{
								ExplorerOpener.Perform((from idl in array2
								select (ItemIDList)idl).ToArray<ItemIDList>(), option2, null, 0, true, false);
							}
							m.Result = (IntPtr)1;
							return;
						}
					}
				}
			}
			else if (msg <= 794)
			{
				if (msg != 537)
				{
					if (msg == 794)
					{
						Graphic.ClearVisualStyleStateCache();
					}
				}
				else
				{
					int num2 = (int)((long)m.WParam);
					if (num2 == 32772 || num2 == 32768)
					{
						QEnvironment.OnDeviceChanged();
					}
				}
			}
			else
			{
				if (msg == 800)
				{
					ActionDelayer.Add(delegate()
					{
						ViewColorManager.AccentColorCache.Invalidate();
						Config.UpdateListViewSortColumnColor();
						ControlColors.UpdateStripeColor();
					}, 1500);
					m.Result = IntPtr.Zero;
					return;
				}
				switch (msg)
				{
				case 32768:
					Config.Initialize(true);
					return;
				case 32769:
				{
					bool flag = false;
					using (IEnumerator<IntPtr> enumerator = InstanceManager.ExplorerManagers().GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							PInvoke.SendMessage(enumerator.Current, 48643, m.WParam, m.LParam);
							flag = true;
						}
					}
					if (!flag)
					{
						Config.Initialize(true);
						Initializer.LoadSettings();
						if (m.LParam != IntPtr.Zero)
						{
							StringResources.Initialize();
						}
						RendererProvider.Initialize();
					}
					if (MessageListenerWindow.keyFinder != null)
					{
						MessageListenerWindow.keyFinder.RefreshSourceCore();
					}
					return;
				}
				case 32770:
					InstanceManager.SyncCommandBarThreads((CommandBarSyncStaticCommand)((int)m.WParam), IntPtr.Zero, (int)((long)m.LParam));
					return;
				case 32771:
					PluginManager.RefreshProcess(false);
					return;
				case 32772:
					GroupManager.Initialize(true, true);
					InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.EnableGroupButton, IntPtr.Zero, 0);
					return;
				case 32773:
					RecentTabManager.Initialize(false, true, true);
					InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.EnableRecentTabButton, IntPtr.Zero, 0);
					return;
				case 32774:
					LauncherManager.Initialize(true);
					return;
				case 32775:
					RecentFileManager.Initialize(false, true, true);
					InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.EnableRecentFileButton, IntPtr.Zero, 0);
					return;
				case 32780:
					MessageListenerWindow.OnShellChangeNotified(m.WParam, m.LParam);
					m.Result = (IntPtr)1;
					return;
				case 32781:
				{
					IntPtr currentHandle = InstanceManager.CurrentHandle;
					if (currentHandle != IntPtr.Zero)
					{
						m.Result = currentHandle;
					}
					return;
				}
				case 32783:
					MessageListenerWindow.fileHashComputer = new FileHashComputer();
					MessageListenerWindow.fileHashComputer.ShowFormCore(ShellMethods.ExtractZeroDelimitedStrings(m.WParam, (int)m.LParam, true));
					return;
				case 32784:
					if (MessageListenerWindow.keyFinder == null)
					{
						MessageListenerWindow.keyFinder = new KeyboardShortcutFinder();
						MessageListenerWindow.keyFinder.FormClosed += this.keyFinder_FormClosed;
						MessageListenerWindow.keyFinder.ShowCore();
					}
					else if (!MessageListenerWindow.keyFinder.Visible)
					{
						MessageListenerWindow.keyFinder.Dispose();
						MessageListenerWindow.keyFinder = new KeyboardShortcutFinder();
						MessageListenerWindow.keyFinder.FormClosed += this.keyFinder_FormClosed;
						MessageListenerWindow.keyFinder.ShowCore();
					}
					else
					{
						MessageListenerWindow.keyFinder.ShowCore();
					}
					MessageListenerWindow.fKeyFinderVisible = true;
					return;
				case 32785:
					if (MessageListenerWindow.keyFinder != null)
					{
						if (m.LParam == IntPtr.Zero)
						{
							MessageListenerWindow.keyFinder.Notify_KeyDown((Keys)((int)m.WParam));
							return;
						}
						MessageListenerWindow.keyFinder.Notify_KeyUp();
					}
					return;
				case 32786:
					if (MessageListenerWindow.keyFinder != null)
					{
						MessageListenerWindow.keyFinder.Close();
					}
					return;
				case 32787:
					Config.Initialize(true);
					InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.RefreshMediaButton, IntPtr.Zero, 0);
					return;
				case 32789:
					m.Result = (IntPtr)1;
					if (!(m.WParam != IntPtr.Zero))
					{
						IntPtr currentHandle = InstanceManager.CurrentHandle;
						if (currentHandle != IntPtr.Zero && IntPtr.Zero != PInvoke.SendMessageTimeout(currentHandle, 32773, IntPtr.Zero, IntPtr.Zero))
						{
							return;
						}
					}
					ExplorerOpener.Restore();
					return;
				case 32790:
					LauncherManager.SetDirty();
					return;
				case 32791:
				case 32792:
				case 32793:
				case 32799:
				case 32800:
					this.RefreshSkin(m.Msg);
					if (m.WParam == IntPtr.Zero && m.Msg != 32793)
					{
						InstanceManager.SyncProcesses(m.Msg, (IntPtr)1, IntPtr.Zero, true);
					}
					m.Result = (IntPtr)1;
					return;
				case 32794:
					MessageListenerWindow.Exit();
					return;
				case 32795:
					ViewColorManager.Initialize();
					foreach (IntPtr hWnd in InstanceManager.ExplorerManagers())
					{
						PInvoke.SendMessage(hWnd, 47616, 0, 0);
					}
					if (QEnvironment.IsShellProcess)
					{
						IntPtr desktopToolWindow = WindowUtil.GetDesktopToolWindow();
						if (desktopToolWindow != IntPtr.Zero)
						{
							PInvoke.SendMessage(desktopToolWindow, 32770, 0, 0);
						}
					}
					return;
				case 32796:
				{
					CommandButtonManager.Initialize();
					CommandBarSyncGenres flags = (CommandBarSyncGenres)MCR.LOWORD(m.WParam);
					CommandBarType types = (CommandBarType)MCR.HIWORD(m.WParam);
					InstanceManager.SyncCommandBarThreads(flags, types, IntPtr.Zero);
					return;
				}
				case 32797:
					foreach (IntPtr hWnd2 in InstanceManager.ExplorerManagers())
					{
						PInvoke.PostMessage(hWnd2, 47616, 3, 0);
					}
					return;
				case 32798:
					if (MessageListenerWindow.keyFinder != null)
					{
						MessageListenerWindow.keyFinder.RefreshSourceCore();
					}
					return;
				case 32802:
					if (MessageListenerWindow.loggerWindow == null)
					{
						MessageListenerWindow.loggerWindow = new OperationLoggerForm();
					}
					if (MessageListenerWindow.loggerWindow.WindowState == FormWindowState.Minimized)
					{
						MessageListenerWindow.loggerWindow.WindowState = FormWindowState.Normal;
						return;
					}
					MessageListenerWindow.loggerWindow.Show();
					MessageListenerWindow.loggerWindow.Activate();
					return;
				case 32803:
					m.Result = (IntPtr)DpiManager.DefaultDpi;
					return;
				}
			}
			base.WndProc(ref m);
		}

		void RefreshSkin(int msg)
		{
			switch (msg)
			{
			case 32791:
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						Config.Path_ButtonBarIamge = (registryKey.GetValue("CommandBarImagePath") as string);
					}
				}
				foreach (IntPtr hWnd in InstanceManager.GetHandles(Toolbar.CommandBar1))
				{
					PInvoke.SendMessageTimeout(hWnd, 48649, IntPtr.Zero, IntPtr.Zero);
				}
				foreach (IntPtr hWnd2 in InstanceManager.GetHandles(Toolbar.CommandBar2))
				{
					PInvoke.SendMessageTimeout(hWnd2, 48649, IntPtr.Zero, IntPtr.Zero);
				}
				using (IEnumerator<IntPtr> enumerator = InstanceManager.GetHandles(Toolbar.CommandBarVertical).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						IntPtr hWnd3 = enumerator.Current;
						PInvoke.SendMessageTimeout(hWnd3, 48649, IntPtr.Zero, IntPtr.Zero);
					}
					return;
				}
				break;
			case 32792:
				break;
			case 32793:
				IL_2DF:
				using (RegistryKey registryKey2 = RegistryUtil.OpenUserRoot(true))
				{
					if (registryKey2 != null)
					{
						Config.Path_DesktopToolMenuImage = RegistryUtil.GetValueSafe<string>(registryKey2, "DesktopToolImage", string.Empty);
						Config.DesktopToolSizingMargin = RegistryUtil.ByteToPadding(registryKey2.GetValue("DesktopToolImageSizingMargin", new byte[4]) as byte[]);
						Config.Set(Scts.Desktop_EnableTitleSkin, true);
						Config.Save(registryKey2);
						DesktopTool desktopTool = MessageListenerWindow.desktopTool;
						if (desktopTool != null && desktopTool.IsHandleCreated)
						{
							PInvoke.SendMessageTimeout(MessageListenerWindow.desktopTool.Handle, 48649, IntPtr.Zero, IntPtr.Zero);
						}
					}
				}
				return;
			default:
				if (msg == 32799)
				{
					goto IL_1B0;
				}
				if (msg != 32800)
				{
					return;
				}
				goto IL_25C;
			}
			using (RegistryKey registryKey3 = RegistryUtil.OpenUserRoot(true))
			{
				if (registryKey3 != null)
				{
					Config.Path_TabImage = RegistryUtil.GetValueSafe<string>(registryKey3, "TabImage", string.Empty);
					Config.TabImageSizingMargin = RegistryUtil.ByteToPadding(registryKey3.GetValue("TabImageSizingMargin", new byte[4]) as byte[]);
					Config.Set(Scts.TabRenderingMode, 1);
					Config.Save(registryKey3);
				}
			}
			using (IEnumerator<IntPtr> enumerator = InstanceManager.GetHandles(Toolbar.TabBar).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IntPtr hWnd4 = enumerator.Current;
					PInvoke.SendMessageTimeout(hWnd4, 48649, IntPtr.Zero, IntPtr.Zero);
				}
				return;
			}
			IL_1B0:
			using (RegistryKey registryKey4 = RegistryUtil.OpenUserRoot(true))
			{
				if (registryKey4 != null)
				{
					Config.Path_TabCloseButtonImage = RegistryUtil.GetValueSafe<string>(registryKey4, "TabCloseButtonImage", string.Empty);
					if (!Config.Bool(Scts.TabCloseButton) && !Config.Bool(Scts.TabCloseButtonOnHover) && !Config.Bool(Scts.TabCloseButtonWithAlt))
					{
						Config.Set(Scts.TabCloseButton, true);
					}
					Config.Set(Scts.TabCloseButtonDisableSkin, false);
					Config.Save(registryKey4);
				}
			}
			using (IEnumerator<IntPtr> enumerator = InstanceManager.GetHandles(Toolbar.TabBar).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IntPtr hWnd5 = enumerator.Current;
					PInvoke.SendMessageTimeout(hWnd5, 48649, (IntPtr)1, IntPtr.Zero);
				}
				return;
			}
			IL_25C:
			using (RegistryKey registryKey5 = RegistryUtil.OpenUserRoot(true))
			{
				if (registryKey5 != null)
				{
					Config.Path_TabLockImage = RegistryUtil.GetValueSafe<string>(registryKey5, "TabLockImage", string.Empty);
					Config.Set(Scts.TabLockIconDisableSkin, false);
					Config.Save(registryKey5);
				}
			}
			using (IEnumerator<IntPtr> enumerator = InstanceManager.GetHandles(Toolbar.TabBar).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IntPtr hWnd6 = enumerator.Current;
					PInvoke.SendMessageTimeout(hWnd6, 48649, (IntPtr)1, IntPtr.Zero);
				}
				return;
			}
			goto IL_2DF;
		}

		void keyFinder_FormClosed(object sender, FormClosedEventArgs e)
		{
			MessageListenerWindow.fKeyFinderVisible = false;
		}

		public const string WINDOWCAPTION = "QTTabBarMessageListenerWindow";

		static int registrationID;

		static IntPtr hwnd;

		static FileHashComputer fileHashComputer;

		static OperationLoggerForm loggerWindow;

		static volatile bool fKeyFinderVisible;

		public static ScriptingRemoteServer remoteServer;

		static bool fShellProcess;

		static DesktopTool desktopTool;

		bool fNoMoreImmersiveColorSet;
	}
}
