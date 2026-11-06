using System;
using System.Collections.Generic;
using System.IO;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class DriveMonitor
	{
		public static void Initialize()
		{
			try
			{
				foreach (DriveInfo driveInfo in DriveInfo.GetDrives())
				{
					if (driveInfo.DriveType == DriveType.Removable)
					{
						DriveMonitor.dic[driveInfo.Name] = new DriveMonitor.DriveMonitorInfo(driveInfo.Name);
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "DriveMonitor.Initialize");
			}
		}

		public static bool IsReady(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				DriveMonitor.DriveMonitorInfo driveMonitorInfo;
				if (DriveMonitor.dic.TryGetValue(path, out driveMonitorInfo))
				{
					return driveMonitorInfo.IsReady;
				}
				try
				{
					return new DriveInfo(path).IsReady;
				}
				catch
				{
					return false;
				}
				return false;
			}
			return false;
		}

		public static void Notify(SHCNE shcne, string path)
		{
			if (shcne <= SHCNE.MEDIAREMOVED)
			{
				if (shcne == SHCNE.MEDIAINSERTED)
				{
					DriveMonitor.OnMediaInserted(path);
					return;
				}
				if (shcne != SHCNE.MEDIAREMOVED)
				{
					return;
				}
				DriveMonitor.OnMediaRemoved(path);
			}
			else
			{
				if (shcne == SHCNE.DRIVEREMOVED)
				{
					DriveMonitor.OnDriveRemoved(path);
					return;
				}
				if (shcne == SHCNE.DRIVEADD)
				{
					DriveMonitor.OnDriveAdded(path);
					return;
				}
			}
		}

		static void OnDriveAdded(string path)
		{
			if (DriveMonitor.IsRemovable(path))
			{
				DriveMonitor.dic[path] = new DriveMonitor.DriveMonitorInfo(path);
			}
		}

		static void OnDriveRemoved(string path)
		{
			DriveMonitor.dic.Remove(path);
		}

		static void OnMediaInserted(string path)
		{
			DriveMonitor.DriveMonitorInfo driveMonitorInfo;
			if (DriveMonitor.dic.TryGetValue(path, out driveMonitorInfo))
			{
				driveMonitorInfo.NotifyInsertionOrRemoval(true);
			}
		}

		static void OnMediaRemoved(string path)
		{
			DriveMonitor.DriveMonitorInfo driveMonitorInfo;
			if (DriveMonitor.dic.TryGetValue(path, out driveMonitorInfo))
			{
				driveMonitorInfo.NotifyInsertionOrRemoval(false);
			}
		}

		static bool IsRemovable(string path)
		{
			try
			{
				return PathString.IsDrive(path) && new DriveInfo(path).DriveType == DriveType.Removable;
			}
			catch
			{
			}
			return false;
		}

		static Dictionary<string, DriveMonitor.DriveMonitorInfo> dic = new Dictionary<string, DriveMonitor.DriveMonitorInfo>();

		sealed class DriveMonitorInfo
		{
			public DriveMonitorInfo(string path)
			{
				if (!PathString.IsDrive(path))
				{
					throw new ArgumentException();
				}
				this.Path = path;
			}

			public string Path { get; set; }

			public bool IsReady
			{
				get
				{
					if (!this.fChecked)
					{
						this.fChecked = true;
						this.fReady = new DriveInfo(this.Path).IsReady;
					}
					return this.fReady;
				}
			}

			public void NotifyInsertionOrRemoval(bool fInserted)
			{
				if (fInserted)
				{
					this.fChecked = false;
					return;
				}
				this.fChecked = true;
				this.fReady = false;
			}

			bool fReady;

			bool fChecked;
		}
	}
}
