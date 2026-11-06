using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class InstanceManager
	{
		public static ExplorerManager Register(BandObject bandObject, object site)
		{
			InstanceManager.rwLock.EnterWriteLock();
			ExplorerManager result;
			try
			{
				int currentThreadId = PInvoke.GetCurrentThreadId();
				ExplorerManager explorerManager;
				if (!InstanceManager.dicExplorerManagers.TryGetValue(currentThreadId, out explorerManager))
				{
					explorerManager = new ExplorerManager(site, currentThreadId);
					InstanceManager.dicExplorerManagers.Push(currentThreadId, explorerManager);
				}
				else if (explorerManager.IsDisposed)
				{
					throw new ObjectDisposedException("explorerManager", "ExplorerManager has been disposed. Is there any illegal PushExplorer method call?");
				}
				IntPtr explorerHandle = explorerManager.ExplorerHandle;
				bandObject.SetExplorer(explorerHandle);
				QTTabBarClass qttabBarClass = bandObject as QTTabBarClass;
				if (qttabBarClass != null)
				{
					if (!qttabBarClass.IsBottomBar)
					{
						explorerManager.InitializeBandSite(site);
					}
					InstanceManager.sdInstancePair.Push(explorerHandle, new InstanceManager.InstanceInfo(qttabBarClass, qttabBarClass.Handle));
					explorerManager.Toolbars.TabBar = qttabBarClass;
				}
				else
				{
					QCommandBarVertical qcommandBarVertical = bandObject as QCommandBarVertical;
					if (qcommandBarVertical != null)
					{
						InstanceManager.dicVersatileBarHandleV[explorerHandle] = bandObject.Handle;
						explorerManager.Toolbars.CommandBarVrt = qcommandBarVertical;
					}
					else
					{
						QCommandBar2nd qcommandBar2nd = bandObject as QCommandBar2nd;
						if (qcommandBar2nd != null)
						{
							explorerManager.InitializeBandSite(site);
							InstanceManager.dicVersatileBarHandleH[explorerHandle] = bandObject.Handle;
							explorerManager.Toolbars.CommandBar2nd = qcommandBar2nd;
						}
						else
						{
							QCommandBar qcommandBar = bandObject as QCommandBar;
							if (qcommandBar != null)
							{
								explorerManager.InitializeBandSite(site);
								InstanceManager.dicBtnBarHandle[explorerHandle] = bandObject.Handle;
								explorerManager.Toolbars.CommandBar1st = qcommandBar;
							}
							else
							{
								QManagementBar qmanagementBar = bandObject as QManagementBar;
								if (qmanagementBar != null)
								{
									explorerManager.InitializeBandSite(site);
									explorerManager.Toolbars.ManagementBar = qmanagementBar;
								}
								else
								{
									QThirdViewBar qthirdViewBar = bandObject as QThirdViewBar;
									if (qthirdViewBar != null)
									{
										InstanceManager.dicThirdViewBarHandle[explorerHandle] = bandObject.Handle;
										explorerManager.Toolbars.ThirdViewBar = qthirdViewBar;
									}
									else
									{
										QSecondViewBar qsecondViewBar = bandObject as QSecondViewBar;
										if (qsecondViewBar != null)
										{
											InstanceManager.dicSecondViewBarHandle[explorerHandle] = bandObject.Handle;
											explorerManager.Toolbars.SecondViewBar = qsecondViewBar;
										}
									}
								}
							}
						}
					}
				}
				result = explorerManager;
			}
			finally
			{
				InstanceManager.rwLock.ExitWriteLock();
			}
			return result;
		}

		public static void Unregister(BandObject bandObject, IntPtr hwndExplr)
		{
			InstanceManager.rwLock.EnterWriteLock();
			try
			{
				if (bandObject is QTTabBarClass)
				{
					InstanceManager.sdInstancePair.Remove(hwndExplr);
				}
				else if (bandObject is QCommandBarVertical)
				{
					InstanceManager.dicVersatileBarHandleV.Remove(hwndExplr);
				}
				else if (bandObject is QCommandBar2nd)
				{
					InstanceManager.dicVersatileBarHandleH.Remove(hwndExplr);
				}
				else if (bandObject is QCommandBar)
				{
					InstanceManager.dicBtnBarHandle.Remove(hwndExplr);
				}
				else if (bandObject is QThirdViewBar)
				{
					InstanceManager.dicThirdViewBarHandle.Remove(hwndExplr);
				}
				else if (bandObject is QSecondViewBar)
				{
					InstanceManager.dicSecondViewBarHandle.Remove(hwndExplr);
				}
			}
			finally
			{
				InstanceManager.rwLock.ExitWriteLock();
			}
		}

		public static void UnregisterExplorerManager(ExplorerManager explorerManager)
		{
			InstanceManager.rwLock.EnterWriteLock();
			try
			{
				bool flag = InstanceManager.dicExplorerManagers.Count > 0 && InstanceManager.dicExplorerManagers.Peek() == explorerManager;
				InstanceManager.dicExplorerManagers.Remove(explorerManager.ThreadID);
				if (flag)
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
					{
						if (registryKey != null)
						{
							RegistryUtil.WritePtr("ExplorerManager", registryKey, InstanceManager.GetNextExplorerManager());
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				InstanceManager.rwLock.ExitWriteLock();
			}
		}

		public static IEnumerable<IntPtr> GetHandles(Toolbar toolBar)
		{
			InstanceManager.rwLock.EnterReadLock();
			IEnumerable<IntPtr> result;
			try
			{
				List<IntPtr> list = new List<IntPtr>();
				switch (toolBar)
				{
				case Toolbar.TabBar:
					using (IEnumerator<InstanceManager.InstanceInfo> enumerator = InstanceManager.sdInstancePair.Values.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							InstanceManager.InstanceInfo instanceInfo = enumerator.Current;
							list.Add(instanceInfo.hwnd);
						}
						goto IL_1B4;
					}
					break;
				case Toolbar.CommandBar1:
					break;
				case Toolbar.CommandBar2:
					goto IL_BE;
				case Toolbar.CommandBarVertical:
					goto IL_FD;
				case Toolbar.MenuBar:
				case Toolbar.StatusBar:
				case Toolbar.BottomTabBar:
				case Toolbar.ManagementBar:
					goto IL_1B4;
				case Toolbar.SecondViewBar:
					goto IL_13C;
				case Toolbar.ThirdViewBar:
					goto IL_178;
				default:
					goto IL_1B4;
				}
				using (Dictionary<IntPtr, IntPtr>.ValueCollection.Enumerator enumerator2 = InstanceManager.dicBtnBarHandle.Values.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						IntPtr item = enumerator2.Current;
						list.Add(item);
					}
					goto IL_1B4;
				}
				IL_BE:
				using (Dictionary<IntPtr, IntPtr>.ValueCollection.Enumerator enumerator2 = InstanceManager.dicVersatileBarHandleH.Values.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						IntPtr item2 = enumerator2.Current;
						list.Add(item2);
					}
					goto IL_1B4;
				}
				IL_FD:
				using (Dictionary<IntPtr, IntPtr>.ValueCollection.Enumerator enumerator2 = InstanceManager.dicVersatileBarHandleV.Values.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						IntPtr item3 = enumerator2.Current;
						list.Add(item3);
					}
					goto IL_1B4;
				}
				IL_13C:
				using (Dictionary<IntPtr, IntPtr>.ValueCollection.Enumerator enumerator2 = InstanceManager.dicSecondViewBarHandle.Values.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						IntPtr item4 = enumerator2.Current;
						list.Add(item4);
					}
					goto IL_1B4;
				}
				IL_178:
				foreach (IntPtr item5 in InstanceManager.dicThirdViewBarHandle.Values)
				{
					list.Add(item5);
				}
				IL_1B4:
				result = list;
			}
			finally
			{
				InstanceManager.rwLock.ExitReadLock();
			}
			return result;
		}

		public static int ExplorerCount
		{
			get
			{
				return InstanceManager.dicExplorerManagers.Count;
			}
		}

		public static int Count(Toolbar toolBar)
		{
			InstanceManager.rwLock.EnterReadLock();
			try
			{
				switch (toolBar)
				{
				case Toolbar.TabBar:
					return InstanceManager.sdInstancePair.Count;
				case Toolbar.CommandBar1:
					return InstanceManager.dicBtnBarHandle.Count;
				case Toolbar.CommandBar2:
					return InstanceManager.dicVersatileBarHandleH.Count;
				case Toolbar.CommandBarVertical:
					return InstanceManager.dicVersatileBarHandleV.Count;
				}
			}
			finally
			{
				InstanceManager.rwLock.ExitReadLock();
			}
			return 0;
		}

		public static DesktopTool DesktopTool { get; set; }

		public static void PushExplorer(int tid, ExplorerManager explorerManager)
		{
			try
			{
				InstanceManager.rwLock.EnterWriteLock();
				try
				{
					InstanceManager.dicExplorerManagers.Push(tid, explorerManager);
				}
				finally
				{
					InstanceManager.rwLock.ExitWriteLock();
				}
			}
			catch
			{
			}
		}

		public static IntPtr GetNextExplorerManager()
		{
			while (InstanceManager.dicExplorerManagers.Count > 0)
			{
				ExplorerManager explorerManager = InstanceManager.dicExplorerManagers.Peek();
				if (PInvoke.IsWindow(explorerManager.Handle))
				{
					return explorerManager.Handle;
				}
				InstanceManager.dicExplorerManagers.Pop();
			}
			return IntPtr.Zero;
		}

		public static IList<IntPtr> ExplorerManagers()
		{
			InstanceManager.rwLock.EnterReadLock();
			IList<IntPtr> result;
			try
			{
				List<IntPtr> list = new List<IntPtr>();
				foreach (ExplorerManager explorerManager in InstanceManager.dicExplorerManagers.Values)
				{
					list.Add(explorerManager.Handle);
				}
				result = list;
			}
			finally
			{
				InstanceManager.rwLock.ExitReadLock();
			}
			return result;
		}

		public static IList<ExplorerManager> ExplorerManagerInstances
		{
			get
			{
				return new List<ExplorerManager>(InstanceManager.dicExplorerManagers.Values);
			}
		}

		public static IntPtr CurrentHandle
		{
			get
			{
				InstanceManager.rwLock.EnterReadLock();
				IntPtr zero;
				try
				{
					if (InstanceManager.dicExplorerManagers.Count > 0)
					{
						ExplorerManager explorerManager = InstanceManager.dicExplorerManagers.Peek();
						if (PInvoke.IsWindow(explorerManager.Handle))
						{
							return explorerManager.Handle;
						}
					}
					zero = IntPtr.Zero;
				}
				finally
				{
					InstanceManager.rwLock.ExitReadLock();
				}
				return zero;
			}
		}

		public static ExplorerManager CurrentExplorerManager
		{
			get
			{
				InstanceManager.rwLock.EnterReadLock();
				ExplorerManager result;
				try
				{
					if (InstanceManager.dicExplorerManagers.Count > 0)
					{
						result = InstanceManager.dicExplorerManagers.Peek();
					}
					else
					{
						result = null;
					}
				}
				finally
				{
					InstanceManager.rwLock.ExitReadLock();
				}
				return result;
			}
		}

		public static ExplorerManager ExplorerManagerFromThreadID(int threadID)
		{
			InstanceManager.rwLock.EnterReadLock();
			ExplorerManager result;
			try
			{
				ExplorerManager explorerManager;
				if (InstanceManager.dicExplorerManagers.TryGetValue(threadID, out explorerManager))
				{
					result = explorerManager;
				}
				else
				{
					result = null;
				}
			}
			finally
			{
				InstanceManager.rwLock.ExitReadLock();
			}
			return result;
		}

		public static ExplorerManager ExplorerManagerFromHandle(IntPtr hwnd)
		{
			InstanceManager.rwLock.EnterReadLock();
			ExplorerManager result;
			try
			{
				foreach (ExplorerManager explorerManager in InstanceManager.dicExplorerManagers.Values)
				{
					if (explorerManager.Handle == hwnd)
					{
						return explorerManager;
					}
				}
				result = null;
			}
			finally
			{
				InstanceManager.rwLock.ExitReadLock();
			}
			return result;
		}

		public static IntPtr ExplorerManagerFromExplorer(IntPtr hwndExplorer)
		{
			InstanceManager.rwLock.EnterReadLock();
			IntPtr result;
			try
			{
				int windowThreadID = PInvoke.GetWindowThreadID(hwndExplorer);
				ExplorerManager explorerManager;
				if (InstanceManager.dicExplorerManagers.TryGetValue(windowThreadID, out explorerManager))
				{
					result = explorerManager.Handle;
				}
				else
				{
					result = IntPtr.Zero;
				}
			}
			finally
			{
				InstanceManager.rwLock.ExitReadLock();
			}
			return result;
		}

		public static IList<QTTabBarClass> TabBars
		{
			get
			{
				InstanceManager.rwLock.EnterReadLock();
				IList<QTTabBarClass> result;
				try
				{
					List<QTTabBarClass> list = new List<QTTabBarClass>();
					foreach (InstanceManager.InstanceInfo instanceInfo in InstanceManager.sdInstancePair.Values)
					{
						if (instanceInfo.IsAlive)
						{
							list.Add(instanceInfo.tabBar);
						}
					}
					result = list;
				}
				finally
				{
					InstanceManager.rwLock.ExitReadLock();
				}
				return result;
			}
		}

		public static IList<QTabItem> AllTabs
		{
			get
			{
				InstanceManager.rwLock.EnterReadLock();
				IList<QTabItem> result;
				try
				{
					List<QTabItem> list = new List<QTabItem>();
					foreach (ExplorerManager explorerManager in InstanceManager.ExplorerManagerInstances)
					{
						foreach (QTabItem item in explorerManager.Toolbars.AllTabs)
						{
							list.Add(item);
						}
					}
					result = list;
				}
				finally
				{
					InstanceManager.rwLock.ExitReadLock();
				}
				return result;
			}
		}

		public unsafe static void SyncProcesses(int message, IntPtr wParam, IntPtr lParam, bool fExcludeCallingProcess = true)
		{
			object obj = InstanceManager.syncObject;
			lock (obj)
			{
				SyncProcessInfo* ptr = stackalloc SyncProcessInfo[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(SyncProcessInfo))];
				ptr->pid = (fExcludeCallingProcess ? PInvoke.GetCurrentProcessId() : 0);
				ptr->message = Message.Create(IntPtr.Zero, message, wParam, lParam);
				EnumWndProc enumWndProc = delegate(IntPtr hwnd, IntPtr lp)
				{
					SyncProcessInfo* ptr2 = (SyncProcessInfo*)((void*)lp);
					int windowProcessId = PInvoke.GetWindowProcessId(hwnd);
					if (windowProcessId != 0 && windowProcessId != ptr2->pid && PInvoke.GetWindowText(hwnd) == "QTTabBarMessageListenerWindow")
					{
						PInvoke.SendMessageTimeout(hwnd, ptr2->message.Msg, ptr2->message.WParam, ptr2->message.LParam);
					}
					return true;
				};
				PInvoke.EnumWindows(enumWndProc, (void*)ptr);
				GC.KeepAlive(enumWndProc);
			}
		}

		public static void SyncProcesses(int message, int wParam = 0, int lParam = 0, bool fExcludeCallingProcess = true)
		{
			InstanceManager.SyncProcesses(message, (IntPtr)wParam, (IntPtr)lParam, fExcludeCallingProcess);
		}

		public static void SyncCommandBarThreads(CommandBarSyncStaticCommand command, IntPtr hwndExcluded, int value = 0)
		{
			switch (command)
			{
			case CommandBarSyncStaticCommand.EnableGroupButton:
				value = ((GroupManager.ItemCount > 0 || Config.Bool(Scts.GroupMenuManagementItems)) ? 1 : 0);
				break;
			case CommandBarSyncStaticCommand.EnableRecentTabButton:
				value = ((RecentTabManager.ItemCount > 0) ? 1 : 0);
				break;
			case CommandBarSyncStaticCommand.EnableLauncherButton:
				value = (LauncherManager.ItemExists ? 1 : 0);
				break;
			case CommandBarSyncStaticCommand.EnableRecentFileButton:
				value = ((RecentFileManager.ItemCount(false) > 0 || RecentFileManager.ItemCount(true) > 0) ? 1 : 0);
				break;
			case CommandBarSyncStaticCommand.RefreshMediaButton:
				value = (Config.Bool(Scts.PreviewStop) ? 1 : 0);
				break;
			}
			foreach (IntPtr intPtr in InstanceManager.ExplorerManagers())
			{
				if (intPtr != hwndExcluded && PInvoke.IsWindow(intPtr))
				{
					PInvoke.PostMessage(intPtr, 47616, (IntPtr)4, MCR.MAKELPARAM((int)command, value));
				}
			}
		}

		public static void SyncCommandBarThreads(CommandBarSyncGenres flags, CommandBarType types, IntPtr hwndExcludeExplorerManager)
		{
			foreach (IntPtr intPtr in InstanceManager.ExplorerManagers())
			{
				if (intPtr != hwndExcludeExplorerManager && PInvoke.IsWindow(intPtr))
				{
					PInvoke.PostMessage(intPtr, 47616, (IntPtr)5, MCR.MAKELPARAM((int)flags, (int)types));
				}
			}
		}

		public static void SyncToolbarColorThreads()
		{
			IntPtr lParam = MCR.MAKELPARAM(1, 0);
			foreach (IntPtr hWnd in InstanceManager.ExplorerManagers())
			{
				if (PInvoke.IsWindow(hWnd))
				{
					PInvoke.PostMessage(hWnd, 47616, (IntPtr)9, lParam);
					lParam = IntPtr.Zero;
				}
			}
		}

		static StackDictionary<int, ExplorerManager> dicExplorerManagers = new StackDictionary<int, ExplorerManager>();

		static StackDictionary<IntPtr, InstanceManager.InstanceInfo> sdInstancePair = new StackDictionary<IntPtr, InstanceManager.InstanceInfo>();

		static Dictionary<IntPtr, IntPtr> dicBtnBarHandle = new Dictionary<IntPtr, IntPtr>();

		static Dictionary<IntPtr, IntPtr> dicVersatileBarHandleH = new Dictionary<IntPtr, IntPtr>();

		static Dictionary<IntPtr, IntPtr> dicVersatileBarHandleV = new Dictionary<IntPtr, IntPtr>();

		static Dictionary<IntPtr, IntPtr> dicSecondViewBarHandle = new Dictionary<IntPtr, IntPtr>();

		static Dictionary<IntPtr, IntPtr> dicThirdViewBarHandle = new Dictionary<IntPtr, IntPtr>();

		static ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();

		public static bool NowRestoringWindow;

		public static bool NowRestoringWindow2nd;

		public static bool NowRestoringWindow3rd;

		static object syncObject = new object();

		sealed class InstanceInfo
		{
			public InstanceInfo(QTTabBarClass tabBar, IntPtr hwnd)
			{
				this.tabBar = tabBar;
				this.hwnd = hwnd;
			}

			public bool IsAlive
			{
				get
				{
					return this.tabBar.IsHandleCreated && !this.tabBar.Disposing && !this.tabBar.IsDisposed;
				}
			}

			public QTTabBarClass tabBar;

			public IntPtr hwnd;
		}
	}
}
