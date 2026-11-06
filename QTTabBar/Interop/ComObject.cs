using System;

namespace QTTabBarLib.Interop
{
	sealed class ComObject<T> : IDisposable
	{
		public ComObject(T comObject)
		{
			this.comObject = comObject;
		}

		public T Instance
		{
			get
			{
				if (this.fDisposed)
				{
					throw new ObjectDisposedException("comObject");
				}
				return this.comObject;
			}
		}

		public void Dispose()
		{
			if (!this.fDisposed)
			{
				this.fDisposed = true;
				QMarshal.ReleaseComObject(this.comObject);
				this.comObject = default(T);
			}
		}

		T comObject;

		bool fDisposed;
	}
}
