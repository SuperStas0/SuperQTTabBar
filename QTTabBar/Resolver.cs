using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Schedulers;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class Resolver : IDisposable
	{
		public bool Do(string path, ResolveOption opt, int msecTimeout, IntPtr hwnd)
		{
			if (string.IsNullOrEmpty(path))
			{
				return false;
			}
			this.path = path;
			if (msecTimeout == 0)
			{
				msecTimeout = Config.ResolverLongTimeout;
			}
			Task<bool> task = Task<bool>.Factory.StartNew(delegate()
			{
				if (PathString.IsNamespace(path))
				{
					if (path.StartsWith("::{22877A6D-37A1-461A-91B0-DBDA5AAEBC99}", StringComparison.OrdinalIgnoreCase) || path.StartsWith("::{323CA680-C24D-4099-B94D-446DD2D7249E}", StringComparison.OrdinalIgnoreCase))
					{
						path = "shell:" + path;
					}
				}
				else if (path.StartsWith(PathString.SearchResultPath + "&"))
				{
					return true;
				}
				if (this.IsPathAvailable(path))
				{
					return true;
				}
				if (Config.Bool(Scts.WaitForNetworkTimeout) && opt != ResolveOption.Silent)
				{
					int num = 0;
					while (!this.cancelled && ++num < 120)
					{
						if (this.IsPathAvailable(path))
						{
							return true;
						}
						Thread.Sleep(500);
					}
				}
				return false;
			}, CancellationToken.None, TaskCreationOptions.None, Resolver.StaTaskScheduler);
			if (opt != ResolveOption.Silent)
			{
				task.ContinueWith(delegate(Task<bool> t)
				{
					this.Stop(t.Result);
				});
			}
			int millisecondsTimeout = (opt == ResolveOption.Silent) ? msecTimeout : Math.Min(msecTimeout, 2000);
			if (task.Wait(millisecondsTimeout))
			{
				return task.Result;
			}
			if (opt == ResolveOption.Silent)
			{
				return false;
			}
			if (msecTimeout <= 2000)
			{
				return false;
			}
			this.IsModalDialogShown = true;
			this.busyForm = new BusyForm(path, hwnd, msecTimeout - 2000);
			if (DialogResult.OK == this.busyForm.ShowDialog())
			{
				return true;
			}
			this.cancelled = true;
			return false;
		}

		public bool Do(IntPtr pidl, ResolveOption opt, int msecTimeout, IntPtr hwnd, out string path)
		{
			path = null;
			if (pidl == IntPtr.Zero)
			{
				return false;
			}
			if (msecTimeout == 0)
			{
				msecTimeout = Config.ResolverLongTimeout;
			}
			Task<bool> task = Task<bool>.Factory.StartNew(delegate()
			{
				if (this.IsPIDLAvailable(pidl))
				{
					return true;
				}
				if (Config.Bool(Scts.WaitForNetworkTimeout) && opt != ResolveOption.Silent)
				{
					int num = 0;
					while (!this.cancelled && ++num < 120)
					{
						if (this.IsPIDLAvailable(pidl))
						{
							return true;
						}
						Thread.Sleep(500);
					}
				}
				return false;
			}, CancellationToken.None, TaskCreationOptions.None, Resolver.StaTaskScheduler);
			if (opt != ResolveOption.Silent)
			{
				task.ContinueWith(delegate(Task<bool> t)
				{
					this.Stop(t.Result);
				});
			}
			int millisecondsTimeout = (opt == ResolveOption.Silent) ? msecTimeout : Math.Min(msecTimeout, 2000);
			if (task.Wait(millisecondsTimeout))
			{
				path = this.path;
				return task.Result;
			}
			if (opt == ResolveOption.Silent)
			{
				return false;
			}
			if (msecTimeout <= 2000)
			{
				return false;
			}
			this.IsModalDialogShown = true;
			this.busyForm = new BusyForm(this.path, hwnd, msecTimeout - 2000);
			if (DialogResult.OK == this.busyForm.ShowDialog())
			{
				path = this.path;
				return true;
			}
			this.cancelled = true;
			return false;
		}

		public byte[] IDL { get; set; }

		public bool IsModalDialogShown { get; set; }

		void Stop(bool fExists)
		{
			if (!this.disposed)
			{
				BusyForm busyForm = this.busyForm;
				if (busyForm != null)
				{
					busyForm.DialogResult = (fExists ? DialogResult.OK : DialogResult.Cancel);
				}
			}
		}

		bool IsPathAvailable(string path)
		{
			IntPtr pidl;
			if (PInvoke.SHParseDisplayName(path, out pidl) == 0)
			{
				using (ShellItem shellItem = new ShellItem(pidl, true))
				{
					this.IDL = shellItem.IDL;
					return shellItem.Available;
				}
				return false;
			}
			return false;
		}

		bool IsPIDLAvailable(IntPtr pidl)
		{
			IShellFolder shellFolder = null;
			IEnumIDList enumIDList = null;
			try
			{
				this.path = ShellMethods.GetDisplayName(pidl, false);
				if ((shellFolder = ShellMethods.GetFolder(pidl)) != null)
				{
					int num = shellFolder.EnumObjects(IntPtr.Zero, SHCONTF.FOLDERS | SHCONTF.NONFOLDERS, out enumIDList);
					if (MCR.SUCCEEDED(num))
					{
						return true;
					}
					if (num != -2147418113)
					{
						goto IL_9A;
					}
					IntPtr zero = IntPtr.Zero;
					try
					{
						if (PInvoke.SHParseDisplayName(this.path, out zero) == 0)
						{
							return true;
						}
						return false;
					}
					finally
					{
						if (zero != IntPtr.Zero)
						{
							PInvoke.CoTaskMemFree(zero);
						}
					}
				}
				IntPtr obj;
				if (ShellMethods.TryBindToParent(pidl, out shellFolder, out obj))
				{
					SFGAO sfgao = SFGAO.HASPROPSHEET | SFGAO.VALIDATE | SFGAO.FILESYSTEM;
					if (shellFolder.GetAttributesOf(1, obj.AsArray<IntPtr>(), ref sfgao) == 0)
					{
						return true;
					}
				}
				IL_9A:;
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
				if (enumIDList != null)
				{
					Marshal.ReleaseComObject(enumIDList);
				}
			}
			return false;
		}

		public void Dispose()
		{
			this.disposed = true;
			if (this.busyForm != null)
			{
				this.busyForm.Dispose();
				this.busyForm = null;
			}
		}

		static StaTaskScheduler StaTaskScheduler
		{
			get
			{
				if (Resolver.staTaskScheduler == null)
				{
					Resolver.staTaskScheduler = new StaTaskScheduler(4);
				}
				return Resolver.staTaskScheduler;
			}
		}

		public static int InitializeResolverLongTimeout()
		{
			if (!Resolver.fUserResolutionTimeoutInitialized)
			{
				Resolver.fUserResolutionTimeoutInitialized = true;
				try
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
					{
						Config.ResolverLongTimeout = Config.EnsureRange(RegistryUtil.GetValueSafe<int>(registryKey, "ResolverLongTimeout", 10000), 60000, 3000);
					}
				}
				catch
				{
					Config.ResolverLongTimeout = 10000;
				}
			}
			return Config.ResolverLongTimeout;
		}

		string path;

		bool disposed;

		BusyForm busyForm;

		volatile bool cancelled;

		const int WAIT_BEFOREFORM = 2000;

		static StaTaskScheduler staTaskScheduler;

		public const int MiddleTimeout = 3000;

		public const int ShortTimeout = 200;

		public const int VeryShortTimeout = 50;

		static bool fUserResolutionTimeoutInitialized;
	}
}
