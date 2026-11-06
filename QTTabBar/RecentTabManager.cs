using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class RecentTabManager
	{
		public static void Initialize(bool fClear, bool fLock = false, bool fUpdateMaxCapacity = false)
		{
			if (fLock)
			{
				RecentTabManager.rwLock.EnterWriteLock();
			}
			try
			{
				RecentTabManager.lstRecentTabs.Clear();
				RecentTabManager.lstRecentTabs.NoUnique = Config.Bool(Scts.RecentTabAllowDuplication);
				if (fUpdateMaxCapacity)
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
					{
						if (registryKey != null)
						{
							RecentTabManager.lstRecentTabs.MaxCapacity = Config.EnsureRange(RegistryUtil.GetValueSafe<int>(registryKey, "RecentTabMax", 32), 128, 1);
						}
					}
				}
				if (fClear)
				{
					using (RegistryKey registryKey2 = RegistryUtil.OpenUserRoot("RecentlyClosed", true, false))
					{
						if (registryKey2 != null)
						{
							registryKey2.DeleteAllValues();
						}
						goto IL_176;
					}
				}
				if (Config.Bool(Scts.SaveRecentTab))
				{
					try
					{
						using (RegistryKey registryKey3 = RegistryUtil.OpenUserRoot("RecentlyClosed", false, false))
						{
							if (registryKey3 != null)
							{
								using (RegistryKey registryKey4 = registryKey3.OpenSubKey("Optional"))
								{
									foreach (string text in registryKey3.GetValueNames())
									{
										byte[] idl = registryKey3.GetValue(text) as byte[];
										if (!ShellMethods.IsIDLNullOrEmpty(idl))
										{
											LogData logData = new LogData(idl);
											if (registryKey4 != null)
											{
												long valueSafe = RegistryUtil.GetValueSafe<long>(registryKey4, text, 0L);
												if (valueSafe >= DateTime.MinValue.Ticks && valueSafe <= DateTime.MaxValue.Ticks)
												{
													logData.DateTime = new DateTime(valueSafe);
												}
											}
											RecentTabManager.lstRecentTabs.Add(logData);
										}
									}
								}
							}
						}
					}
					finally
					{
						RecentTabManager.lstRecentTabs.IsDirty = false;
					}
				}
				IL_176:;
			}
			catch (Exception)
			{
			}
			finally
			{
				if (fLock)
				{
					RecentTabManager.rwLock.ExitWriteLock();
				}
			}
		}

		public static Locker ReadLocker
		{
			get
			{
				return new Locker(RecentTabManager.rwLock, false);
			}
		}

		public static IEnumerable<LogData> Items
		{
			get
			{
				return RecentTabManager.lstRecentTabs;
			}
		}

		public static int ItemCount
		{
			get
			{
				return RecentTabManager.lstRecentTabs.Count;
			}
		}

		public static int MaxCapacity
		{
			get
			{
				return RecentTabManager.lstRecentTabs.MaxCapacity;
			}
			set
			{
				RecentTabManager.lstRecentTabs.MaxCapacity = value;
			}
		}

		public static void AddOnClose(IEnumerable<LogData> logs, bool fSync, IntPtr hwndExcluded, TargetView viewSource = TargetView.Default)
		{
			if (Config.Get(Scts.SaveRecentTabWhen) == 0)
			{
				RecentTabManager.Add(logs, fSync, hwndExcluded, viewSource);
			}
		}

		public static void AddOnOpen(IEnumerable<LogData> logs, TargetView viewSource = TargetView.Default)
		{
			if ((Config.Get(Scts.SaveRecentTabWhen) & 1) != 0)
			{
				RecentTabManager.Add(logs, true, IntPtr.Zero, viewSource);
			}
		}

		public static void AddOnNavigation(LogData log, TargetView viewSource = TargetView.Default)
		{
			if ((Config.Get(Scts.SaveRecentTabWhen) & 2) != 0 && PInvoke.GetAsyncKeyState(Keys.F20) >= 0)
			{
				RecentTabManager.Add(new LogData[]
				{
					log
				}, true, IntPtr.Zero, viewSource);
			}
		}

		static void Add(IEnumerable<LogData> logs, bool fSync, IntPtr hwndExcluded, TargetView viewSource)
		{
			if (viewSource == TargetView.Default && ExplorerManager.CurrentExplorerIsRooted)
			{
				return;
			}
			if (Config.Bool(Scts.SaveRecentTab))
			{
				RecentTabManager.rwLock.EnterWriteLock();
				try
				{
					DateTime now = DateTime.Now;
					foreach (LogData logData in logs)
					{
						if (logData != null && !logData.IsEmpty)
						{
							logData.DateTime = now;
							RecentTabManager.lstRecentTabs.Add(logData);
						}
					}
					RecentTabManager.Save(fSync, hwndExcluded);
				}
				finally
				{
					RecentTabManager.rwLock.ExitWriteLock();
				}
			}
		}

		public static void Remove(IEnumerable<LogData> logs)
		{
			RecentTabManager.rwLock.EnterWriteLock();
			try
			{
				foreach (LogData item in logs)
				{
					RecentTabManager.lstRecentTabs.Remove(item);
				}
				RecentTabManager.Save(true, IntPtr.Zero);
			}
			finally
			{
				RecentTabManager.rwLock.ExitWriteLock();
			}
		}

		public static void Clear()
		{
			RecentTabManager.rwLock.EnterWriteLock();
			try
			{
				RecentTabManager.lstRecentTabs.Clear();
				RecentTabManager.Save(true, IntPtr.Zero);
			}
			finally
			{
				RecentTabManager.rwLock.ExitWriteLock();
			}
		}

		static void Save(bool fSync, IntPtr hwndExcluded)
		{
			if (RecentTabManager.lstRecentTabs.IsDirty && Config.Bool(Scts.SaveRecentTab))
			{
				RecentTabManager.lstRecentTabs.IsDirty = false;
				try
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("RecentlyClosed", true, true))
					{
						if (registryKey != null)
						{
							registryKey.DeleteAllValues();
							using (RegistryKey registryKey2 = registryKey.CreateSubKey("Optional"))
							{
								if (registryKey2 != null)
								{
									registryKey2.DeleteAllValues();
								}
								for (int i = 0; i < RecentTabManager.lstRecentTabs.Count; i++)
								{
									LogData logData = RecentTabManager.lstRecentTabs[i];
									if (!ShellMethods.IsIDLNullOrEmpty(logData.IDL))
									{
										registryKey.SetValue(i.ToString(), logData.IDL);
										if (registryKey2 != null)
										{
											registryKey2.SetValue(i.ToString(), logData.DateTime.Ticks, RegistryValueKind.QWord);
										}
									}
								}
							}
						}
					}
					if (fSync)
					{
						InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.EnableRecentTabButton, hwndExcluded, 0);
						InstanceManager.SyncProcesses(32773, IntPtr.Zero, IntPtr.Zero, true);
					}
				}
				catch (Exception)
				{
				}
			}
		}

		public static void RefreshAllowDuplication()
		{
			RecentTabManager.lstRecentTabs.NoUnique = Config.Bool(Scts.RecentTabAllowDuplication);
		}

		static UniqueList<LogData> lstRecentTabs = new UniqueList<LogData>();

		static ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();
	}
}
