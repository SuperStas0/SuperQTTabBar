using System;
using System.Threading;

namespace QTTabBarLib
{
	sealed class Locker : IDisposable
	{
		public Locker(ReaderWriterLockSlim rwls, bool fWrite = false)
		{
			if (rwls == null)
			{
				throw new ArgumentNullException("rwls", "Locking failed because ReaderWriterLockSlim object is null.");
			}
			this.rwls = rwls;
			this.fWrite = fWrite;
			if (fWrite)
			{
				this.rwls.EnterWriteLock();
				return;
			}
			this.rwls.EnterReadLock();
		}

		public void Dispose()
		{
			if (this.fWrite)
			{
				ReaderWriterLockSlim readerWriterLockSlim = this.rwls;
				if (readerWriterLockSlim != null)
				{
					readerWriterLockSlim.ExitWriteLock();
				}
			}
			else
			{
				ReaderWriterLockSlim readerWriterLockSlim2 = this.rwls;
				if (readerWriterLockSlim2 != null)
				{
					readerWriterLockSlim2.ExitReadLock();
				}
			}
			this.rwls = null;
		}

		ReaderWriterLockSlim rwls;

		bool fWrite;
	}
}
