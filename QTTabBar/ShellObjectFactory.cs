using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	abstract class ShellObjectFactory : IDisposable
	{
		public ShellObjectFactory(ShellItem shellItem)
		{
			this.shellItem = shellItem;
		}

		protected void BindToParent()
		{
			if (!this.Bound && this.shellItem.Available && ShellMethods.TryBindToParent(this.shellItem, out this.shellFolder, out this.pidl))
			{
				this.Bound = (this.shellFolder != null && this.pidl != IntPtr.Zero);
			}
		}

		protected bool Bound { get; set; }

		public DragDropEffects GetAllowedEffects(DragDropEffects allowedEffects)
		{
			this.BindToParent();
			if (this.Bound)
			{
				SFGAO sfgao = (SFGAO)allowedEffects;
				if (this.shellFolder.GetAttributesOf(1, this.pidl.AsArray<IntPtr>(), ref sfgao) == 0)
				{
					if (PInvoke.ILGetSize(this.shellItem.PIDL) == 2)
					{
						sfgao = SFGAO.CANLINK;
					}
					return (DragDropEffects)(sfgao & (SFGAO.CANCOPY | SFGAO.CANMOVE | SFGAO.CANLINK));
				}
			}
			return DragDropEffects.None;
		}

		~ShellObjectFactory()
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
				this.ReleaseObjectsInternal();
				this.ReleaseObjects();
				this.disposed = true;
			}
		}

		void ReleaseObjectsInternal()
		{
			if (this.shellFolder != null)
			{
				Marshal.ReleaseComObject(this.shellFolder);
				this.shellFolder = null;
			}
			if (this.shellItem != null)
			{
				this.shellItem.Dispose();
				this.shellItem = null;
			}
		}

		protected abstract void ReleaseObjects();

		bool disposed;

		protected IShellFolder shellFolder;

		protected ShellItem shellItem;

		protected IntPtr pidl;
	}
}
