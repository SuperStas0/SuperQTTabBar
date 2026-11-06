using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.Win32;

namespace QTTabBarLib
{
	static class RecentFileManager
	{
		public static void Initialize(bool fClear, bool fLock = false, bool fUpdateMaxCapacity = false)
		{
			if (fLock)
			{
				RecentFileManager.rwLock.EnterWriteLock();
			}
			try
			{
				RecentFileManager.lstRecentFiles.Clear();
				RecentFileManager.lstRecentFiles_EXE.Clear();
				if (fUpdateMaxCapacity)
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
					{
						if (registryKey != null)
						{
							RecentFileManager.lstRecentFiles.MaxCapacity = Config.EnsureRange(RegistryUtil.GetValueSafe<int>(registryKey, "RecentFileMax", 32), 128, 1);
							RecentFileManager.lstRecentFiles_EXE.MaxCapacity = Config.EnsureRange(RegistryUtil.GetValueSafe<int>(registryKey, "RecentFileMax_Exe", 24), 128, 1);
						}
					}
				}
				if (fClear)
				{
					using (RegistryKey registryKey2 = RegistryUtil.OpenUserRoot("RecentFiles", true, false))
					{
						if (registryKey2 != null)
						{
							registryKey2.DeleteAllValues();
						}
						goto IL_16D;
					}
				}
				if (Config.Get(Scts.SaveRecentFile) == 1)
				{
					try
					{
						bool flag = Config.Get(Scts.SaveRecentFileExeFileSeparate) > 0;
						using (RegistryKey registryKey3 = RegistryUtil.OpenUserRoot("RecentFiles", false, false))
						{
							if (registryKey3 != null)
							{
								foreach (string name in registryKey3.GetValueNames())
								{
									string[] array = registryKey3.GetValue(name) as string[];
									if (array != null && array.Length != 0 && !string.IsNullOrEmpty(array[0]))
									{
										if (flag && array[0].EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
										{
											RecentFileManager.lstRecentFiles_EXE.Add(array);
										}
										else
										{
											RecentFileManager.lstRecentFiles.Add(array);
										}
									}
								}
							}
						}
					}
					finally
					{
						RecentFileManager.lstRecentFiles.IsDirty = false;
						RecentFileManager.lstRecentFiles_EXE.IsDirty = false;
					}
				}
				IL_16D:
				RecentFileManager.flagManager.SetFlags();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "RecentFileManager.Initialize");
			}
			finally
			{
				if (fLock)
				{
					RecentFileManager.rwLock.ExitWriteLock();
				}
			}
		}

		public static Locker ReadLocker
		{
			get
			{
				return new Locker(RecentFileManager.rwLock, false);
			}
		}

		public static IEnumerable<string[]> Items
		{
			get
			{
				int num;
				for (int i = RecentFileManager.lstRecentFiles.Count - 1; i >= 0; i = num - 1)
				{
					yield return RecentFileManager.lstRecentFiles[i];
					num = i;
				}
				yield break;
			}
		}

		public static IEnumerable<string[]> ExeItems
		{
			get
			{
				int num;
				for (int i = RecentFileManager.lstRecentFiles_EXE.Count - 1; i >= 0; i = num - 1)
				{
					yield return RecentFileManager.lstRecentFiles_EXE[i];
					num = i;
				}
				yield break;
			}
		}

		public static int ItemCount(bool fExe)
		{
			if (!fExe)
			{
				return RecentFileManager.lstRecentFiles.Count;
			}
			return RecentFileManager.lstRecentFiles_EXE.Count;
		}

		public static int MaxCapacity
		{
			get
			{
				return RecentFileManager.lstRecentFiles.MaxCapacity;
			}
			set
			{
				RecentFileManager.lstRecentFiles.MaxCapacity = value;
			}
		}

		public static int ExeMaxCapacity
		{
			get
			{
				return RecentFileManager.lstRecentFiles_EXE.MaxCapacity;
			}
			set
			{
				RecentFileManager.lstRecentFiles_EXE.MaxCapacity = value;
			}
		}

		public static bool IsDirtyFor(object o)
		{
			return RecentFileManager.flagManager.GetFlag(o);
		}

		public static void Add(IEnumerable<string[]> arrPathAndArgs)
		{
			if (Config.Get(Scts.SaveRecentFile) > 0)
			{
				RecentFileManager.rwLock.EnterWriteLock();
				try
				{
					bool flag = Config.Get(Scts.SaveRecentFileExeFileSeparate) > 0;
					foreach (string[] array in arrPathAndArgs)
					{
						if (!RecentFileManager.IsExcludedPath(array[0]))
						{
							if (flag && array[0].EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
							{
								RecentFileManager.lstRecentFiles_EXE.Add(array);
							}
							else
							{
								RecentFileManager.lstRecentFiles.Add(array);
							}
						}
					}
					RecentFileManager.Save();
				}
				finally
				{
					RecentFileManager.rwLock.ExitWriteLock();
				}
			}
		}

		public static void Remove(IEnumerable<string[]> arrPathAndArgs)
		{
			RecentFileManager.rwLock.EnterWriteLock();
			try
			{
				foreach (string[] item in arrPathAndArgs)
				{
					RecentFileManager.lstRecentFiles.Remove(item);
				}
				foreach (string[] item2 in arrPathAndArgs)
				{
					RecentFileManager.lstRecentFiles_EXE.Remove(item2);
				}
				RecentFileManager.Save();
			}
			finally
			{
				RecentFileManager.rwLock.ExitWriteLock();
			}
		}

		public static void Clear()
		{
			RecentFileManager.rwLock.EnterWriteLock();
			try
			{
				RecentFileManager.lstRecentFiles.Clear();
				RecentFileManager.lstRecentFiles_EXE.Clear();
				RecentFileManager.Save();
			}
			finally
			{
				RecentFileManager.rwLock.ExitWriteLock();
			}
		}

		static void Save()
		{
			if (RecentFileManager.lstRecentFiles.IsDirty || RecentFileManager.lstRecentFiles_EXE.IsDirty)
			{
				RecentFileManager.lstRecentFiles.IsDirty = false;
				RecentFileManager.lstRecentFiles_EXE.IsDirty = false;
				try
				{
					if (Config.Get(Scts.SaveRecentFile) == 1)
					{
						using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("RecentFiles", true, true))
						{
							if (registryKey != null)
							{
								registryKey.DeleteAllValues();
								int num = 0;
								for (int i = 0; i < RecentFileManager.lstRecentFiles.Count; i++)
								{
									registryKey.SetValue(num.ToString(), RecentFileManager.lstRecentFiles[i], RegistryValueKind.MultiString);
									num++;
								}
								for (int j = 0; j < RecentFileManager.lstRecentFiles_EXE.Count; j++)
								{
									registryKey.SetValue(num.ToString(), RecentFileManager.lstRecentFiles_EXE[j], RegistryValueKind.MultiString);
									num++;
								}
							}
						}
					}
					InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.EnableRecentFileButton, IntPtr.Zero, 0);
					InstanceManager.SyncProcesses(32775, IntPtr.Zero, IntPtr.Zero, true);
					RecentFileManager.flagManager.SetFlags();
				}
				catch (Exception)
				{
				}
			}
		}

		public static void UpdateRecentFileLog(IList<byte[]> idls)
		{
			List<string> list = new List<string>();
			foreach (byte[] idl in idls)
			{
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					if (shellItem.Available)
					{
						if (shellItem.IsLink)
						{
							using (ShellItem shellItem2 = shellItem.ResolveLink(IntPtr.Zero, ResolveOption.Silent, 200))
							{
								if (shellItem2.Available && (!shellItem2.IsFolder || (shellItem2.IsStream && !shellItem2.IsFileSystemAncestor)) && shellItem.HasPath)
								{
									list.Add(shellItem.Path);
									break;
								}
							}
						}
						if ((!shellItem.IsFolder || (shellItem.IsStream && !shellItem.IsFileSystemAncestor)) && shellItem.HasPath)
						{
							list.Add(shellItem.Path);
						}
					}
				}
			}
			if (list.Count > 0)
			{
				string text = DateTime.Now.Ticks.ToString();
				string[][] array = new string[list.Count][];
				for (int i = 0; i < list.Count; i++)
				{
					array[i] = new string[]
					{
						list[i],
						string.Empty,
						string.Empty,
						string.Empty,
						text
					};
				}
				RecentFileManager.Add(array);
			}
		}

		public static bool IsExcludedPath(string path)
		{
			return string.IsNullOrEmpty(path) || path.StartsWith("::{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}\\Provider\\", StringComparison.OrdinalIgnoreCase);
		}

		static UniqueList<string[]> lstRecentFiles = new UniqueList<string[]>(RecentFileListComparer.CaseInsensitiveComparer, 32);

		static UniqueList<string[]> lstRecentFiles_EXE = new UniqueList<string[]>(RecentFileListComparer.CaseInsensitiveComparer, 24);

		static FlagManager flagManager = new FlagManager();

		static ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();
	}
}
