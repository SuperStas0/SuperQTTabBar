using System;
using System.Threading;

namespace QTTabBarLib
{
	sealed class CriticalSection : IDisposable
	{
		public CriticalSection(string name, int timeOut = -1)
		{
			this.mutex = new Mutex(false, "Global\\" + name);
			try
			{
				this.fHasHandle = this.mutex.WaitOne(timeOut, false);
				if (!this.fHasHandle)
				{
					this.Timeouted = true;
				}
			}
			catch (AbandonedMutexException)
			{
				this.fHasHandle = true;
			}
		}

		public void Dispose()
		{
			if (this.mutex != null)
			{
				if (this.fHasHandle)
				{
					this.mutex.ReleaseMutex();
				}
				this.mutex.Close();
				this.mutex = null;
			}
		}

		public bool Timeouted { get; set; }

		Mutex mutex;

		bool fHasHandle;
	}
}
