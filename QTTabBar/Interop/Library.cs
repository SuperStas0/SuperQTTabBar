using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	sealed class Library : IDisposable
	{
		public Library(string name, FileMode mode)
		{
			this.Name = name;
			this.mode = mode;
		}

		public Library(byte[] idlLibrary)
		{
			this.idlLibrary = idlLibrary;
			this.mode = FileMode.Append;
		}

		~Library()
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
				if (this.shellLibrary != null)
				{
					Marshal.ReleaseComObject(this.shellLibrary);
					this.shellLibrary = null;
				}
				if (this.shellItemTarget != null)
				{
					Marshal.ReleaseComObject(this.shellItemTarget);
					this.shellItemTarget = null;
				}
			}
		}

		public void Add(IEnumerable<byte[]> idls)
		{
			this.ThrowIfDisposed();
			this.createShellLibrary();
			if (this.idlLibrary != null)
			{
				this.loadFromIDL();
			}
			else if (!string.IsNullOrWhiteSpace(this.Name))
			{
				if (this.mode == FileMode.Append)
				{
					this.loadFromName();
				}
			}
			else
			{
				this.mode = FileMode.CreateNew;
				this.Name = "New library";
			}
			this.addItemsToLibrary(idls);
			FileMode fileMode = this.mode;
			if (fileMode != FileMode.CreateNew)
			{
				if (fileMode == FileMode.Append)
				{
					if (this.shellItemTarget == null)
					{
						this.shellLibrary.Save(null, this.Name, LIBRARYSAVEFLAGS.LSF_FAILIFTHERE, out this.shellItemTarget);
						return;
					}
					this.shellLibrary.Commit();
					return;
				}
			}
			else if (this.shellLibrary.Save(null, this.Name, LIBRARYSAVEFLAGS.LSF_MAKEUNIQUENAME, out this.shellItemTarget) == 0)
			{
				string name;
				this.shellItemTarget.GetDisplayName(0, out name);
				this.Name = name;
			}
		}

		void createShellLibrary()
		{
			if (this.shellLibrary == null)
			{
				int num = PInvoke.SHCreateLibrary(out this.shellLibrary);
				if (MCR.FAILED(num))
				{
					throw new COMException("Failed to create ShellLibrary object.", num);
				}
			}
		}

		void loadFromIDL()
		{
			if (this.shellItemTarget == null)
			{
				int num;
				using (ShellItem shellItem = new ShellItem(this.idlLibrary, true))
				{
					num = PInvoke.SHCreateItemFromIDList(shellItem.PIDL, out this.shellItemTarget);
					if (MCR.FAILED(num))
					{
						throw new COMException("Failed to create ShellItem object.", num);
					}
				}
				num = this.shellLibrary.LoadLibraryFromItem(this.shellItemTarget, 2);
				if (MCR.FAILED(num))
				{
					throw new COMException("Failed to load a library. The idl might not point to a library.", num);
				}
			}
		}

		void loadFromName()
		{
			if (this.shellItemTarget == null)
			{
				IShellFolder shellFolder = null;
				IntPtr zero = IntPtr.Zero;
				IntPtr zero2 = IntPtr.Zero;
				try
				{
					if (PInvoke.SHGetKnownFolderIDList(COMGUIDS.FOLDERID_UsersLibraries, 0, IntPtr.Zero, out zero) == 0 && (shellFolder = ShellMethods.GetFolder(zero)) != null && shellFolder.ParseDisplayName(IntPtr.Zero, null, this.Name + ".library-ms", IntPtr.Zero, out zero2, IntPtr.Zero) == 0)
					{
						using (ShellItem shellItem = new ShellItem(PInvoke.ILCombine(zero, zero2), true))
						{
							if (PInvoke.SHCreateItemFromIDList(shellItem.PIDL, out this.shellItemTarget) == 0)
							{
								this.shellLibrary.LoadLibraryFromItem(this.shellItemTarget, 2);
							}
						}
					}
				}
				finally
				{
					if (shellFolder != null)
					{
						Marshal.ReleaseComObject(shellFolder);
					}
					if (zero != IntPtr.Zero)
					{
						PInvoke.CoTaskMemFree(zero);
					}
					if (zero2 != IntPtr.Zero)
					{
						PInvoke.CoTaskMemFree(zero2);
					}
				}
			}
		}

		void addItemsToLibrary(IEnumerable<byte[]> idls)
		{
			foreach (byte[] idl in idls)
			{
				using (ShellItem shellItem = new ShellItem(idl, true))
				{
					IShellItem shellItem2;
					if (shellItem.Available && PInvoke.SHCreateItemFromIDList(shellItem.PIDL, out shellItem2) == 0)
					{
						this.shellLibrary.AddFolder(shellItem2);
						Marshal.ReleaseComObject(shellItem2);
					}
				}
			}
		}

		public string Name { get; set; }

		void ThrowIfDisposed()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException("Library");
			}
		}

		bool disposed;

		FileMode mode;

		byte[] idlLibrary;

		IShellLibrary shellLibrary;

		IShellItem shellItemTarget;

		const int STGM_READWRITE = 2;
	}
}
