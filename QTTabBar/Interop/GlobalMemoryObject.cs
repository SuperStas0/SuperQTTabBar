using System;
using System.Runtime.InteropServices.ComTypes;

namespace QTTabBarLib.Interop
{
	sealed class GlobalMemoryObject : IDisposable
	{
		public GlobalMemoryObject(STGMEDIUM medium)
		{
			if (medium.tymed != TYMED.TYMED_HGLOBAL)
			{
				throw new InvalidOperationException("medium.tymed is not TYMED_HGLOBAL.");
			}
			this.medium = medium;
			this.hglobal = this.medium.unionmember;
		}

		~GlobalMemoryObject()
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
				this.disposed = true;
				try
				{
					if (this.p != IntPtr.Zero)
					{
						PInvoke.GlobalUnlock(this.hglobal);
					}
				}
				finally
				{
					PInvoke.ReleaseStgMedium(ref this.medium);
				}
			}
		}

		void ThrowIfDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException("GlobalMemoryObject");
			}
		}

		public IntPtr HGlobal
		{
			get
			{
				this.ThrowIfDisposed();
				return this.hglobal;
			}
		}

		public IntPtr Pointer
		{
			get
			{
				this.ThrowIfDisposed();
				if (this.hglobal != IntPtr.Zero && !this.locked)
				{
					this.p = PInvoke.GlobalLock(this.hglobal);
					this.locked = true;
				}
				return this.p;
			}
		}

		public int Size
		{
			get
			{
				this.ThrowIfDisposed();
				if (this.hglobal != IntPtr.Zero && this.size == -1)
				{
					this.size = (int)PInvoke.GlobalSize(this.hglobal);
				}
				return this.size;
			}
		}

		int size = -1;

		bool locked;

		STGMEDIUM medium;

		IntPtr hglobal;

		IntPtr p;

		bool disposed;
	}
}
