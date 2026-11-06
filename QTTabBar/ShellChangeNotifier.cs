using System;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ShellChangeNotifier : IDisposable
	{
		public ShellChangeNotifier(byte[] idl, IntPtr hwnd)
		{
			using (ShellItem shellItem = new ShellItem(idl, true))
			{
				if (shellItem.Available)
				{
					SHChangeNotifyEntry shchangeNotifyEntry = default(SHChangeNotifyEntry);
					shchangeNotifyEntry.pidl = shellItem.PIDL;
					shchangeNotifyEntry.fRecursive = false;
					this.registrationID = PInvoke.SHChangeNotifyRegister(hwnd, SHCNRF.ShellLevel | SHCNRF.NewDelivery, SHCNE.DELETE | SHCNE.RMDIR, 48642, 1, ref shchangeNotifyEntry);
				}
			}
		}

		~ShellChangeNotifier()
		{
			this.Dispose(false);
		}

		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (this.registrationID != 0)
				{
					PInvoke.SHChangeNotifyDeregister(this.registrationID);
					this.registrationID = 0;
				}
				this.disposed = true;
			}
		}

		int registrationID;

		bool disposed;
	}
}
