using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class ExplorerOpener
	{
		public static void Perform(IList<ItemIDList> idls, TargetView targetView = TargetView.None, IList<string> groups = null, int activeIndex = 0, bool fSkipResolution = false, bool fUseVerb2 = false)
		{
			try
			{
				if (idls == null)
				{
					throw new ArgumentException("idls is null ");
				}
				if (idls.Count == 0 || activeIndex > idls.Count - 1)
				{
					throw new ArgumentException("idls count is 0 or smaller than activeIndex");
				}
				int num = Resolver.InitializeResolverLongTimeout();
				bool flag = fSkipResolution || ExplorerOpener.tryResolve(idls[activeIndex], ref num);
				if (!flag)
				{
					int num2 = 0;
					while (idls.Count > num2)
					{
						if (num2 != activeIndex && ExplorerOpener.tryResolve(idls[num2], ref num))
						{
							activeIndex = num2;
							flag = true;
							break;
						}
						num2++;
					}
				}
				if (flag)
				{
					using (CriticalSection criticalSection = new CriticalSection("QTTabBarOpeningFolder", 3000))
					{
						if (!criticalSection.Timeouted)
						{
							if (!fUseVerb2)
							{
								ExplorerOpener.Write(idls, activeIndex, groups, 0, 0, targetView);
							}
							ExplorerOpener.OpenAsync(idls[activeIndex], targetView, fUseVerb2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public static void Perform(IList<string> groups, TargetView targetView = TargetView.None, int activeGroupIndex = 0, int activeIndex = 0)
		{
			try
			{
				if (groups == null)
				{
					throw new ArgumentException("groups is null ");
				}
				if (groups.Count == 0 || activeGroupIndex > groups.Count - 1)
				{
					throw new ArgumentException("groups count is 0 or smaller than activeGroupIndex");
				}
				List<ItemIDList> idlsFromGroup = GroupManager.GetIdlsFromGroup(groups[activeGroupIndex]);
				if (idlsFromGroup != null)
				{
					if (idlsFromGroup.Count > 0 && idlsFromGroup.Count > activeIndex)
					{
						int num = Resolver.InitializeResolverLongTimeout();
						bool flag = ExplorerOpener.tryResolve(idlsFromGroup[activeIndex], ref num);
						if (!flag)
						{
							int num2 = 0;
							while (idlsFromGroup.Count > num2)
							{
								if (num2 != activeIndex && ExplorerOpener.tryResolve(idlsFromGroup[num2], ref num))
								{
									activeIndex = num2;
									flag = true;
									break;
								}
								num2++;
							}
						}
						if (flag)
						{
							using (CriticalSection criticalSection = new CriticalSection("QTTabBarOpeningFolder", 3000))
							{
								if (!criticalSection.Timeouted)
								{
									ExplorerOpener.Write(null, 0, groups, activeGroupIndex, activeIndex, targetView);
									ExplorerOpener.OpenAsync(idlsFromGroup[activeIndex], targetView, false);
								}
								goto IL_112;
							}
							goto IL_DF;
						}
						IL_112:
						return;
					}
					IL_DF:
					throw new ArgumentException("activeIndex is larger than group " + groups[activeGroupIndex] + " item count.");
				}
				throw new ArgumentException("No such group: " + groups[activeGroupIndex]);
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public static bool PerformNew(IList<ItemIDList> idls, TargetView targetView = TargetView.None, BarCommandOptions opt = (BarCommandOptions)0)
		{
			foreach (IntPtr hwnd in MessageListenerWindow.Handles)
			{
				if (IntPtr.Zero != InterProcessCommunication.SendSerializedData<byte[]>(hwnd, IntPtr.Zero, 32801, (from idl in idls
				select idl).ToArray<byte[]>(), (int)opt, (int)targetView, 0))
				{
					return true;
				}
			}
			return false;
		}

		public static bool PerformAndGet(IList<ItemIDList> idls, out IntPtr hwndExplorerManager, TargetView targetView = TargetView.None)
		{
			IntPtr value = hwndExplorerManager = IntPtr.Zero;
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						value = RegistryUtil.ReadPtr("ExplorerManager", registryKey);
					}
					ExplorerOpener.Perform(idls, targetView, null, 0, false, false);
					try
					{
						int num = 0;
						while (!PInvoke.IsWindow(hwndExplorerManager) || value == hwndExplorerManager)
						{
							Thread.Sleep(100);
							if (registryKey == null)
							{
								using (RegistryKey registryKey2 = RegistryUtil.OpenUserRoot(false))
								{
									if (registryKey2 != null)
									{
										hwndExplorerManager = RegistryUtil.ReadPtr("ExplorerManager", registryKey2);
									}
									goto IL_6F;
								}
								goto IL_62;
							}
							goto IL_62;
							IL_6F:
							if (++num <= 50)
							{
								continue;
							}
							break;
							IL_62:
							hwndExplorerManager = RegistryUtil.ReadPtr("ExplorerManager", registryKey);
							goto IL_6F;
						}
						return hwndExplorerManager != IntPtr.Zero && PInvoke.IsWindow(hwndExplorerManager);
					}
					finally
					{
						if (hwndExplorerManager != IntPtr.Zero)
						{
							PInvoke.AllowSetForegroundWindow(hwndExplorerManager);
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		public static bool PerformAndGet(IList<string> groups, out IntPtr hwndExplorerManager, TargetView targetView = TargetView.None)
		{
			IntPtr value = hwndExplorerManager = IntPtr.Zero;
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						value = RegistryUtil.ReadPtr("ExplorerManager", registryKey);
					}
					ExplorerOpener.Perform(groups, targetView, 0, 0);
					try
					{
						int num = 0;
						while (!PInvoke.IsWindow(hwndExplorerManager) || value == hwndExplorerManager)
						{
							Thread.Sleep(100);
							if (registryKey == null)
							{
								using (RegistryKey registryKey2 = RegistryUtil.OpenUserRoot(false))
								{
									if (registryKey2 != null)
									{
										hwndExplorerManager = RegistryUtil.ReadPtr("ExplorerManager", registryKey2);
									}
									goto IL_6D;
								}
								goto IL_60;
							}
							goto IL_60;
							IL_6D:
							if (++num <= 50)
							{
								continue;
							}
							break;
							IL_60:
							hwndExplorerManager = RegistryUtil.ReadPtr("ExplorerManager", registryKey);
							goto IL_6D;
						}
						return hwndExplorerManager != IntPtr.Zero && PInvoke.IsWindow(hwndExplorerManager);
					}
					finally
					{
						if (hwndExplorerManager != IntPtr.Zero)
						{
							PInvoke.AllowSetForegroundWindow(hwndExplorerManager);
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		static void OpenAsync(ItemIDList idl, TargetView targetView, bool fUseVerb2 = false)
		{
			if (targetView == TargetView.None)
			{
				Config.Initialize(false);
				if (Config.Bool(Scts.CaptureWindow))
				{
					targetView = (TargetView)Config.Get(Scts.CapturingView);
				}
				else
				{
					targetView = TargetView.Default;
				}
			}
			if (targetView == TargetView.Default)
			{
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					WindowUtil.OpenExplorerWithVerb(shellItem, fUseVerb2 ? FolderVerb.OpenNewWindow2 : FolderVerb.OpenNewWindow, true);
					return;
				}
			}
			if (!string.IsNullOrEmpty(ExplorerProcessCaptor.ReadSelection(true)))
			{
				ExplorerProcessCaptor.WriteSelectionView(targetView);
			}
			if (!ExplorerOpener.openStartupsInDefaultView())
			{
				using (ShellItem defaultFolder = ExplorerOpener.DefaultFolder)
				{
					WindowUtil.OpenExplorerWithVerb(defaultFolder, fUseVerb2 ? FolderVerb.OpenNewWindow2 : FolderVerb.OpenNewWindow, true);
				}
			}
		}

		static void Write(IList<ItemIDList> idls, int activeIndex, IList<string> groups, int activeGroupIndex, int activeGroupItemIndex, TargetView targetView)
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\Pending", true, true))
			{
				registryKey.DeleteAllSubKeyTrees();
				registryKey.DeleteAllValues();
				if (idls != null)
				{
					using (RegistryKey registryKey2 = registryKey.CreateSubKey("IDLs"))
					{
						int num = 0;
						foreach (ItemIDList itemIDList in idls)
						{
							if (itemIDList.IsValid)
							{
								registryKey2.SetValue(num.ToString(), itemIDList, RegistryValueKind.Binary);
								num++;
							}
						}
						registryKey2.SetValue(string.Empty, activeIndex);
					}
				}
				if (groups != null && groups.Count > 0)
				{
					using (RegistryKey registryKey3 = registryKey.CreateSubKey("Groups"))
					{
						registryKey3.SetValue("Groups", groups.ToArray<string>());
						registryKey3.SetValue("GroupIndex", activeGroupIndex);
						registryKey3.SetValue("Index", activeGroupItemIndex);
					}
				}
				registryKey.SetValue("TargetView", (int)targetView);
			}
		}

		static ShellItem DefaultFolder
		{
			get
			{
				return ShellItem.Desktop;
			}
		}

		static bool openStartupsInDefaultView()
		{
			Config.Initialize(false);
			if (Config.Bool(Scts.RestoreTabs) && (Config.Bool(Scts.RestoreAlways) || InstanceManager.ExplorerCount == 0))
			{
				int num;
				List<RestorationData> list = RestorationData.Get(true, out num, TargetView.Default);
				if (list.Count > 0 && list.Count > num)
				{
					using (ShellItem shellItem = new ShellItem(list[num].IDL, false))
					{
						WindowUtil.OpenExplorerWithVerb(shellItem, FolderVerb.OpenNewWindow, true);
						return true;
					}
				}
			}
			string[] startUps = GroupManager.GetStartUps();
			if (startUps != null && startUps.Length != 0)
			{
				List<ItemIDList> idlsFromGroup = GroupManager.GetIdlsFromGroup(startUps[0]);
				if (idlsFromGroup != null && idlsFromGroup.Count > 0)
				{
					using (ShellItem shellItem2 = new ShellItem(idlsFromGroup[0], false))
					{
						WindowUtil.OpenExplorerWithVerb(shellItem2, FolderVerb.OpenNewWindow, true);
						return true;
					}
				}
			}
			return false;
		}

		static bool tryResolve(ItemIDList idl, ref int timeOutLeft)
		{
			DateTime now = DateTime.Now;
			bool available;
			try
			{
				using (ShellItem shellItem = new ShellItem(idl, IntPtr.Zero, ResolveOption.Silent, Math.Max(timeOutLeft, 3000), false))
				{
					available = shellItem.Available;
				}
			}
			finally
			{
				timeOutLeft -= QMath.Round((DateTime.Now - now).TotalSeconds);
			}
			return available;
		}

		public static bool Delegate(IList<ItemIDList> idls, Point pntScreen, TargetView targetView = TargetView.None, BarCommandOptions opt = (BarCommandOptions)0)
		{
			IntPtr intPtr;
			return ExplorerOpener.Delegate(idls, pntScreen, out intPtr, targetView, opt);
		}

		public unsafe static bool Delegate(IList<ItemIDList> idls, Point pntScreen, out IntPtr hwndExplorerManager, TargetView targetView = TargetView.None, BarCommandOptions opt = (BarCommandOptions)0)
		{
			hwndExplorerManager = IntPtr.Zero;
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						IntPtr intPtr = RegistryUtil.ReadPtr("ExplorerManager", registryKey);
						if (WindowUtil.IsExplorerManagerAvailable(intPtr) && ExplorerOpener.ProcessVirtualDesktop(intPtr))
						{
							PInvoke.AllowSetForegroundWindow(intPtr);
							if (IntPtr.Zero != InterProcessCommunication.SendSerializedData<byte[]>(intPtr, IntPtr.Zero, 16, idls.ToByteArray(), (int)opt, (int)targetView, 0))
							{
								if (pntScreen != Point.Empty)
								{
									Config.Initialize(false);
									if (Config.Bool(Scts.MoveCaptorWindow))
									{
										WindowUtil.MoveWindow(intPtr, pntScreen);
									}
								}
								hwndExplorerManager = intPtr;
								return true;
							}
						}
					}
				}
				EnumWindowsInfo* ptr = stackalloc EnumWindowsInfo[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(EnumWindowsInfo))];
				EnumWndProc enumWndProc = new EnumWndProc(ExplorerOpener.enumWndProc_FirstMessageListenerWindow);
				bool flag = !PInvoke.EnumWindows(enumWndProc, (void*)ptr) && Marshal.GetLastWin32Error() == 536870913;
				GC.KeepAlive(enumWndProc);
				if (flag)
				{
					PInvoke.AllowSetForegroundWindow(ptr->ptr);
					if (IntPtr.Zero != InterProcessCommunication.SendSerializedData<byte[]>(ptr->ptr, IntPtr.Zero, 16, idls.ToByteArray(), (int)opt, (int)targetView, 0))
					{
						if (pntScreen != Point.Empty)
						{
							Config.Initialize(false);
							if (Config.Bool(Scts.MoveCaptorWindow))
							{
								WindowUtil.MoveWindow(ptr->ptr, pntScreen);
							}
						}
						hwndExplorerManager = ptr->ptr;
						return true;
					}
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		public static bool Delegate(IList<string> groups, Point pntScreen, TargetView targetView = TargetView.None, BarCommandOptions opt = (BarCommandOptions)0)
		{
			IntPtr intPtr;
			return ExplorerOpener.Delegate(groups, pntScreen, out intPtr, targetView, opt);
		}

		public unsafe static bool Delegate(IList<string> groups, Point pntScreen, out IntPtr hwndExplorerManager, TargetView targetView = TargetView.None, BarCommandOptions opt = (BarCommandOptions)0)
		{
			hwndExplorerManager = IntPtr.Zero;
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						IntPtr intPtr = RegistryUtil.ReadPtr("ExplorerManager", registryKey);
						if (WindowUtil.IsExplorerManagerAvailable(intPtr) && ExplorerOpener.ProcessVirtualDesktop(intPtr))
						{
							PInvoke.AllowSetForegroundWindow(intPtr);
							if (IntPtr.Zero != InterProcessCommunication.SendSerializedData<string>(intPtr, IntPtr.Zero, 17, groups.ToArray<string>(), (int)opt, (int)targetView, 0))
							{
								if (pntScreen != Point.Empty)
								{
									Config.Initialize(false);
									if (Config.Bool(Scts.MoveCaptorWindow))
									{
										WindowUtil.MoveWindow(intPtr, pntScreen);
									}
								}
								hwndExplorerManager = intPtr;
								return true;
							}
						}
					}
				}
				EnumWindowsInfo* ptr = stackalloc EnumWindowsInfo[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(EnumWindowsInfo))];
				EnumWndProc enumWndProc = new EnumWndProc(ExplorerOpener.enumWndProc_FirstMessageListenerWindow);
				bool flag = !PInvoke.EnumWindows(enumWndProc, (void*)ptr) && Marshal.GetLastWin32Error() == 536870913;
				GC.KeepAlive(enumWndProc);
				if (flag)
				{
					PInvoke.AllowSetForegroundWindow(ptr->ptr);
					if (IntPtr.Zero != InterProcessCommunication.SendSerializedData<string>(ptr->ptr, IntPtr.Zero, 17, groups.ToArray<string>(), (int)opt, (int)targetView, 0))
					{
						if (pntScreen != Point.Empty)
						{
							Config.Initialize(false);
							if (Config.Bool(Scts.MoveCaptorWindow))
							{
								WindowUtil.MoveWindow(ptr->ptr, pntScreen);
							}
						}
						hwndExplorerManager = ptr->ptr;
						return true;
					}
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		unsafe static bool enumWndProc_FirstMessageListenerWindow(IntPtr hwnd, IntPtr lParam)
		{
			if (PInvoke.GetWindowText(hwnd) == "QTTabBarMessageListenerWindow")
			{
				IntPtr intPtr = PInvoke.SendMessage(hwnd, 32781, IntPtr.Zero, IntPtr.Zero);
				if (WindowUtil.IsExplorerManagerAvailable(intPtr) && ExplorerOpener.ProcessVirtualDesktop(intPtr))
				{
					EnumWindowsInfo* ptr = (EnumWindowsInfo*)((void*)lParam);
					ptr->ptr = intPtr;
					PInvoke.SetLastError(536870913);
					return false;
				}
			}
			return true;
		}

		static bool ProcessVirtualDesktop(IntPtr hwndExplorerManager)
		{
			if (QEnvironment.IsWindows10AndLater)
			{
				int num = Config.Get(Scts.HowToCaptureVirtualDesktop);
				if (num == 1)
				{
					return true;
				}
				using (ComObject<IVirtualDesktopManager> comObject = ComObjectProviders.CreateVirtualDesktopManager())
				{
					if (comObject != null)
					{
						IntPtr topLevelWindow = PInvoke.SendMessage(hwndExplorerManager, 47616, 7, 0);
						bool flag;
						comObject.Instance.IsWindowOnCurrentVirtualDesktop(topLevelWindow, out flag);
						if (!flag)
						{
							if (num == 0)
							{
								return false;
							}
							if (num == 2)
							{
								using (CurrentDesktopRetriever currentDesktopRetriever = new CurrentDesktopRetriever())
								{
									currentDesktopRetriever.Show();
									Guid desktopId;
									if (MCR.SUCCEEDED(comObject.Instance.GetWindowDesktopId(currentDesktopRetriever.Handle, out desktopId)))
									{
										comObject.Instance.MoveWindowToDesktop(topLevelWindow, desktopId);
									}
									return true;
								}
							}
						}
					}
				}
				return true;
			}
			return true;
		}

		public static ExplorerOpenerData Read()
		{
			try
			{
				using (CriticalSection criticalSection = new CriticalSection("QTTabBarOpeningFolder", 3000))
				{
					if (!criticalSection.Timeouted)
					{
						using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\Pending", true, false))
						{
							if (registryKey != null)
							{
								ExplorerOpenerData explorerOpenerData = new ExplorerOpenerData();
								try
								{
									using (RegistryKey registryKey2 = registryKey.OpenSubKey("Groups"))
									{
										if (registryKey2 != null)
										{
											string[] array = registryKey2.GetValue("Groups") as string[];
											if (array != null)
											{
												List<GroupItemInfo> list = new List<GroupItemInfo>();
												string[] array2 = array;
												for (int i = 0; i < array2.Length; i++)
												{
													GroupItemInfo item;
													if (GroupManager.TryGet(array2[i], out item))
													{
														list.Add(item);
													}
												}
												if (list.Count > 0)
												{
													int valueSafe = RegistryUtil.GetValueSafe<int>(registryKey2, "GroupIndex", 0);
													int valueSafe2 = RegistryUtil.GetValueSafe<int>(registryKey2, "Index", 0);
													explorerOpenerData.Groups = list;
													explorerOpenerData.ActiveGroupIndex = valueSafe;
													explorerOpenerData.ActiveGroupItemIndex = valueSafe2;
												}
											}
										}
									}
									using (RegistryKey registryKey3 = registryKey.OpenSubKey("IDLs"))
									{
										if (registryKey3 != null)
										{
											int activeIndex = 0;
											List<ItemIDList> list2 = new List<ItemIDList>();
											foreach (string text in registryKey3.GetValueNames())
											{
												if (string.IsNullOrEmpty(text))
												{
													activeIndex = RegistryUtil.GetValueSafe<int>(registryKey3, string.Empty, 0);
												}
												else
												{
													ItemIDList itemIDList = (ItemIDList)(registryKey3.GetValue(text, null) as byte[]);
													if (itemIDList != null && itemIDList.IsValid)
													{
														list2.Add(itemIDList);
													}
												}
											}
											if (list2.Count > 0)
											{
												explorerOpenerData.IDLs = list2;
												explorerOpenerData.ActiveIndex = activeIndex;
											}
										}
									}
									if (explorerOpenerData.Groups != null || explorerOpenerData.IDLs != null)
									{
										return explorerOpenerData;
									}
								}
								finally
								{
									registryKey.DeleteAllSubKeyTrees();
									registryKey.DeleteAllValues();
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return null;
		}

		public static TargetView ReadTargetView()
		{
			try
			{
				using (CriticalSection criticalSection = new CriticalSection("QTTabBarOpeningFolder", 3000))
				{
					if (!criticalSection.Timeouted)
					{
						using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\Pending", false, false))
						{
							if (registryKey != null)
							{
								return (TargetView)RegistryUtil.GetValueSafe<int>(registryKey, "TargetView", -1);
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return TargetView.None;
		}

		public static bool IsDirty
		{
			get
			{
				try
				{
					using (CriticalSection criticalSection = new CriticalSection("QTTabBarOpeningFolder", 3000))
					{
						if (!criticalSection.Timeouted)
						{
							using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\Pending", false, false))
							{
								if (registryKey != null)
								{
									string[] subKeyNames = registryKey.GetSubKeyNames();
									return subKeyNames != null && subKeyNames.Length != 0;
								}
							}
						}
					}
				}
				catch (Exception)
				{
				}
				return false;
			}
		}

		public static bool MultipleItems
		{
			get
			{
				try
				{
					using (CriticalSection criticalSection = new CriticalSection("QTTabBarOpeningFolder", 3000))
					{
						if (!criticalSection.Timeouted)
						{
							using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\Pending\\IDLs", false, false))
							{
								if (registryKey != null)
								{
									string[] valueNames = registryKey.GetValueNames();
									return valueNames != null && valueNames.Length > 2;
								}
							}
							using (RegistryKey registryKey2 = RegistryUtil.OpenUserRoot("Volatile\\Pending\\Groups", false, false))
							{
								if (registryKey2 != null)
								{
									string[] valueNames2 = registryKey2.GetValueNames();
									return valueNames2 != null && valueNames2.Length != 0;
								}
							}
						}
					}
				}
				catch (Exception)
				{
				}
				return false;
			}
		}

		public static void Restore()
		{
			int num;
			List<RestorationData> list = RestorationData.Get(false, out num, TargetView.Default);
			if (list.Count > 0)
			{
				using (ShellItem shellItem = new ShellItem(((-1 < num && num < list.Count) ? list[num] : list[0]).IDL, false))
				{
					InstanceManager.NowRestoringWindow = true;
					InstanceManager.NowRestoringWindow2nd = true;
					InstanceManager.NowRestoringWindow3rd = true;
					WindowUtil.OpenExplorerWithVerb(shellItem, FolderVerb.OpenNewWindow, false);
				}
			}
		}

		const string MUTEXID = "QTTabBarOpeningFolder";

		const int TIMEOUT = 3000;

		const int DELEGATEOPEN_SUCCESS = 536870913;
	}
}
