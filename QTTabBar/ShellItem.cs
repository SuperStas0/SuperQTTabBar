using System;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ShellItem : IDisposable
	{
		public ShellItem(byte[] idl, bool fValidate = true)
		{
			this.pidl = ShellMethods.CreateIDL(idl);
			if (this.pidl != IntPtr.Zero)
			{
				this.idl = idl;
				if (fValidate)
				{
					SFGAO sfgao = SFGAO.VALIDATE;
					if (!ShellMethods.TryGetAttributes(this.pidl, ref sfgao))
					{
						Marshal.FreeCoTaskMem(this.pidl);
						this.pidl = IntPtr.Zero;
						this.idl = null;
					}
				}
			}
		}

		public ShellItem(string path)
		{
			path = ShellItem.preProcessArg(path);
			if (!string.IsNullOrEmpty(path) && PInvoke.SHParseDisplayName(path, out this.pidl) == 0)
			{
				this.path = path;
			}
		}

		public ShellItem(IntPtr pidl, bool fOwn = true)
		{
			if (fOwn)
			{
				this.pidl = pidl;
				return;
			}
			if (pidl != IntPtr.Zero)
			{
				this.pidl = PInvoke.ILClone(pidl);
			}
		}

		public ShellItem(IntPtr pidlFolder, IntPtr pidlRelative)
		{
			this.pidl = PInvoke.ILCombine(pidlFolder, pidlRelative);
		}

		public ShellItem(ItemIDList idlParent, ItemIDList idlRelative)
		{
			IntPtr intPtr = ShellMethods.CreateIDL(idlParent);
			IntPtr intPtr2 = ShellMethods.CreateIDL(idlRelative);
			if (intPtr != IntPtr.Zero && intPtr2 != IntPtr.Zero)
			{
				this.pidl = PInvoke.ILCombine(intPtr, intPtr2);
			}
			if (intPtr != IntPtr.Zero)
			{
				PInvoke.CoTaskMemFree(intPtr);
			}
			if (intPtr2 != IntPtr.Zero)
			{
				PInvoke.CoTaskMemFree(intPtr2);
			}
		}

		public ShellItem(byte[] idl, IntPtr hwnd, ResolveOption opt, int msecTimeout, bool fValidate = false)
		{
			this.idl = idl;
			if (this.idl != null)
			{
				this.pidl = ShellMethods.CreateIDL(this.idl);
				this.path = ShellMethods.GetPath(this.pidl);
				bool flag = false;
				if (opt != ResolveOption.None)
				{
					this.Resolved = true;
					if (PathString.IsNetwork(this.path))
					{
						using (Resolver resolver = new Resolver())
						{
							if (!resolver.Do(this.path, opt, msecTimeout, hwnd))
							{
								this.Release();
							}
							this.ModalDialogShownWhileResolve = resolver.IsModalDialogShown;
							goto IL_97;
						}
					}
					if (fValidate)
					{
						flag = true;
					}
				}
				else if (fValidate)
				{
					flag = true;
				}
				IL_97:
				if (flag)
				{
					SFGAO sfgao = SFGAO.VALIDATE;
					if (!ShellMethods.TryGetAttributes(this.pidl, ref sfgao))
					{
						this.Release();
					}
				}
			}
		}

		public ShellItem(string path, IntPtr hwnd, ResolveOption opt, int msecTimeout)
		{
			path = ShellItem.preProcessArg(path);
			if (!string.IsNullOrEmpty(path))
			{
				this.path = path;
				this.Resolved = (opt > ResolveOption.None);
				if (opt != ResolveOption.None && PathString.IsNetwork(this.path))
				{
					using (Resolver resolver = new Resolver())
					{
						if (resolver.Do(this.path, opt, msecTimeout, hwnd) && !ShellMethods.IsIDLNullOrEmpty(resolver.IDL))
						{
							this.idl = resolver.IDL;
							this.pidl = ShellMethods.CreateIDL(this.idl);
						}
						this.ModalDialogShownWhileResolve = resolver.IsModalDialogShown;
						return;
					}
				}
				PInvoke.SHParseDisplayName(this.path, out this.pidl);
			}
		}

		public ShellItem(IShellItem comShellItem, bool fOwn = true)
		{
			if (comShellItem != null)
			{
				if (fOwn)
				{
					this.comShellItem = comShellItem;
				}
				this.pidl = comShellItem.GetIDList();
			}
		}

		public ShellItem(IFolderView folderView)
		{
			folderView.GetCurFolder(out this.pidl);
		}

		public static ShellItem Desktop
		{
			get
			{
				return new ShellItem(ShellItem.RootIDL, false);
			}
		}

		public ShellItem(Guid knownFolder)
		{
			PInvoke.SHGetKnownFolderIDList(knownFolder, 0, IntPtr.Zero, out this.pidl);
		}

		public static ShellItem Strict(ItemIDList idl, IntPtr hwnd)
		{
			return new ShellItem(idl, hwnd, ResolveOption.UI, Config.ResolverLongTimeout, true);
		}

		public static ShellItem SimpleIDLIst(string path)
		{
			return new ShellItem(ShellMethods.GetSimpleIDListFromPath(path, FileAttributes.Directory), true);
		}

		ShellItem(IntPtr pidl, string path)
		{
			this.pidl = pidl;
			this.path = path;
		}

		static string preProcessArg(string path)
		{
			return PathString.Unquote(path);
		}

		public ShellItem BindToChild(IntPtr pidlRelative, bool fOwn = true)
		{
			if (pidlRelative == IntPtr.Zero)
			{
				return new ShellItem(IntPtr.Zero, true);
			}
			ShellItem result = new ShellItem(this.pidl, pidlRelative);
			if (fOwn)
			{
				PInvoke.CoTaskMemFree(pidlRelative);
			}
			return result;
		}

		~ShellItem()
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
				this.Release();
				if (disposing)
				{
					this.path = null;
					this.displayName = null;
					this.idl = null;
				}
				this.disposed = true;
			}
		}

		void Release()
		{
			if (this.pidl != IntPtr.Zero)
			{
				PInvoke.CoTaskMemFree(this.pidl);
				this.pidl = IntPtr.Zero;
			}
			if (this.comShellItem != null)
			{
				QMarshal.ReleaseComObject(this.comShellItem);
				this.comShellItem = null;
			}
			if (this.dropTarget != null)
			{
				QMarshal.ReleaseComObject(this.dropTarget);
				this.dropTarget = null;
			}
			this.path = null;
		}

		public static implicit operator IntPtr(ShellItem shellItem)
		{
			if (shellItem != null)
			{
				return shellItem.pidl;
			}
			return IntPtr.Zero;
		}

		public static implicit operator ItemIDList(ShellItem shellItem)
		{
			if (shellItem != null)
			{
				return (ItemIDList)shellItem.IDL;
			}
			return null;
		}

		public IShellItem ComObject
		{
			get
			{
				return this.CreateComObject(true);
			}
		}

		IShellItem CreateComObject(bool fOwn)
		{
			if (fOwn && this.comShellItem != null)
			{
				return this.comShellItem;
			}
			IShellItem result;
			if (this.pidl != IntPtr.Zero && MCR.SUCCEEDED(PInvoke.SHCreateItemFromIDList(this.pidl, out result)))
			{
				if (fOwn)
				{
					this.comShellItem = result;
				}
				return result;
			}
			return null;
		}

		public bool IsIdentical(ShellItem si, bool fCanonical = false)
		{
			IShellFolder shellFolder = null;
			try
			{
				PInvoke.SHGetDesktopFolder(out shellFolder);
				if (shellFolder != null)
				{
					return MCR.HRESULT_CODE(shellFolder.CompareIDs((IntPtr)(fCanonical ? 268435456 : int.MinValue), this, si)) == 0;
				}
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
			}
			return false;
		}

		public _IDropTarget DropTarget
		{
			get
			{
				if (this.dropTarget != null)
				{
					return this.dropTarget;
				}
				IShellItem comObject = this.ComObject;
				if (comObject != null)
				{
					object obj = null;
					if (MCR.SUCCEEDED(comObject.BindToHandler(IntPtr.Zero, COMGUIDS.BHID_SFUIObject, COMGUIDS.IID_IDropTarget, out obj)))
					{
						this.dropTarget = (obj as _IDropTarget);
						if (this.dropTarget != null)
						{
							return this.dropTarget;
						}
					}
					if (obj != null)
					{
						Marshal.ReleaseComObject(obj);
					}
				}
				return null;
			}
		}

		public IShellFolder ShellFolder
		{
			get
			{
				return ShellMethods.GetFolder(this);
			}
		}

		public IShellItemArray ShellItemArray
		{
			get
			{
				if (this.shellItemArray != null)
				{
					return this.shellItemArray;
				}
				if (this.pidl != IntPtr.Zero)
				{
					this.shellItemArray = ShellMethods.CreateShellItemArray(this.pidl.AsArray<IntPtr>());
				}
				return this.shellItemArray;
			}
		}

		public IntPtr PIDL
		{
			get
			{
				return this.pidl;
			}
		}

		public IntPtr LastPIDL
		{
			get
			{
				if (this.pidl != IntPtr.Zero)
				{
					return PInvoke.ILFindLastID(this.pidl);
				}
				return IntPtr.Zero;
			}
		}

		public ShellItem Parent
		{
			get
			{
				return new ShellItem(ShellMethods.GetParentIDL(this.pidl), true);
			}
		}

		public byte[] IDL
		{
			get
			{
				if (this.idl == null && this.pidl != IntPtr.Zero)
				{
					this.idl = ShellMethods.GetIDLData(this.pidl);
				}
				return this.idl;
			}
		}

		public ItemIDList ItemIDList
		{
			get
			{
				return (ItemIDList)this.IDL;
			}
		}

		public string Path
		{
			get
			{
				if (this.path == null && this.pidl != IntPtr.Zero)
				{
					this.path = ShellMethods.GetPath(this.pidl);
				}
				return this.path;
			}
		}

		public string DisplayName
		{
			get
			{
				if (this.displayName == null && this.pidl != IntPtr.Zero)
				{
					this.displayName = ShellMethods.GetDisplayName(this.pidl, true);
				}
				return this.displayName;
			}
		}

		public bool Available
		{
			get
			{
				return this.pidl != IntPtr.Zero;
			}
		}

		public bool ItemIDListAvailable
		{
			get
			{
				return !ShellMethods.IsIDLNullOrEmpty(this.IDL);
			}
		}

		public bool HasPath
		{
			get
			{
				return this.Path != null && this.path.Length > 0;
			}
		}

		public bool ModalDialogShownWhileResolve { get; set; }

		public bool IsDesktop
		{
			get
			{
				byte[] array = this.IDL;
				return array != null && array.Length == 2 && array[0] == 0 && array[1] == 0;
			}
		}

		public static bool IsUnderLibrary(byte[] idl)
		{
			using (ShellItem shellItem = new ShellItem(idl, false))
			{
				IntPtr pidl;
				if (shellItem.Available && PInvoke.SHGetKnownFolderIDList(COMGUIDS.FOLDERID_UsersLibraries, 0, IntPtr.Zero, out pidl) == 0)
				{
					using (new ShellItem(pidl, true))
					{
						return PInvoke.ILIsParent(pidl, shellItem.PIDL, false) && !ShellMethods.CompareIDs(pidl, shellItem.PIDL, null);
					}
				}
			}
			return false;
		}

		public bool Compare(ShellItem other)
		{
			return this.pidl != IntPtr.Zero && other.pidl != IntPtr.Zero && ShellMethods.CompareIDs(this.pidl, other.pidl, null);
		}

		public ShellItem Clone()
		{
			if (this.pidl != IntPtr.Zero)
			{
				return new ShellItem(PInvoke.ILClone(this.pidl), this.path);
			}
			return new ShellItem(IntPtr.Zero, true);
		}

		public bool Resolved { get; set; }

		public bool SetToClipboard(bool fCut, IntPtr hwnd)
		{
			if (fCut ? this.CanMove : this.CanCopy)
			{
				using (ShellItem parent = this.Parent)
				{
					if (parent.Available && ShellMethods.SetClipboardFileDropPaths(parent, this.LastPIDL.AsArray<IntPtr>(), fCut, hwnd, false))
					{
						FileOperationSound.Play(fCut ? OperationSound.Cut : OperationSound.Copy, false, false);
						return true;
					}
					return false;
				}
			}
			SystemSounds.Asterisk.Play2();
			return false;
		}

		public bool PasteInto(OperationLogger.LogSite site = OperationLogger.LogSite.Unknown)
		{
			return ShellFileOperation.PasteTo(this, site, null);
		}

		bool GetAttributes()
		{
			this.fAttributes = true;
			this.attributes = (SFGAO.STORAGE | SFGAO.DROPTARGET | SFGAO.LINK | SFGAO.STREAM | SFGAO.BROWSABLE | SFGAO.FILESYSANCESTOR | SFGAO.FOLDER | SFGAO.FILESYSTEM);
			if (ShellMethods.TryGetAttributes(this.pidl, ref this.attributes))
			{
				return true;
			}
			this.attributes = (SFGAO)0U;
			return false;
		}

		bool GetAttributesCapabilities()
		{
			this.fAttributesCapabilities = true;
			this.attributesCapabilities = (SFGAO.CANCOPY | SFGAO.CANMOVE | SFGAO.CANLINK | SFGAO.CANRENAME | SFGAO.CANDELETE | SFGAO.HASPROPSHEET | SFGAO.READONLY);
			if (ShellMethods.TryGetAttributes(this.pidl, ref this.attributesCapabilities))
			{
				return true;
			}
			this.attributesCapabilities = (SFGAO)0U;
			return false;
		}

		bool GetAttributesOthers()
		{
			this.fAttrOthers = true;
			this.attrOthers = SFGAO.REMOVABLE;
			if (ShellMethods.TryGetAttributes(this.pidl, ref this.attrOthers))
			{
				return true;
			}
			this.attrOthers = (SFGAO)0U;
			return false;
		}

		public bool IsFolder
		{
			get
			{
				return (this.fAttributes || this.GetAttributes()) && (this.attributes & SFGAO.FOLDER) == SFGAO.FOLDER;
			}
		}

		public bool IsLink
		{
			get
			{
				return (this.fAttributes || this.GetAttributes()) && (this.attributes & SFGAO.LINK) == SFGAO.LINK;
			}
		}

		public bool IsFileSystem
		{
			get
			{
				return (this.fAttributes || this.GetAttributes()) && (this.attributes & SFGAO.FILESYSTEM) == SFGAO.FILESYSTEM;
			}
		}

		public bool IsFileSystemFile
		{
			get
			{
				try
				{
					return !string.IsNullOrEmpty(this.Path) && File.Exists(this.Path);
				}
				catch
				{
				}
				return false;
			}
		}

		public bool IsFileSystemDirectory
		{
			get
			{
				try
				{
					return !string.IsNullOrEmpty(this.Path) && Directory.Exists(this.Path);
				}
				catch
				{
				}
				return false;
			}
		}

		public bool IsFileSystemAncestor
		{
			get
			{
				return (this.fAttributes || this.GetAttributes()) && (this.attributes & SFGAO.FILESYSANCESTOR) == SFGAO.FILESYSANCESTOR;
			}
		}

		public bool IsDropTarget
		{
			get
			{
				if (this.fAttributes || this.GetAttributes())
				{
					if ((this.attributes & SFGAO.DROPTARGET) == SFGAO.DROPTARGET)
					{
						return true;
					}
					if (PInvoke.ILGetSize(this.pidl) == 2)
					{
						this.attributes |= SFGAO.DROPTARGET;
						return true;
					}
				}
				return false;
			}
		}

		public bool IsStream
		{
			get
			{
				return (this.fAttributes || this.GetAttributes()) && (this.attributes & SFGAO.STREAM) == SFGAO.STREAM;
			}
		}

		public bool IsStorage
		{
			get
			{
				return (this.fAttributes || this.GetAttributes()) && (this.attributes & SFGAO.STORAGE) == SFGAO.STORAGE;
			}
		}

		public bool IsBrowsable
		{
			get
			{
				return (this.fAttributes || this.GetAttributes()) && (this.attributes & SFGAO.BROWSABLE) == SFGAO.BROWSABLE;
			}
		}

		public bool CanCopy
		{
			get
			{
				return (this.fAttributesCapabilities || this.GetAttributesCapabilities()) && (this.attributesCapabilities & SFGAO.CANCOPY) == SFGAO.CANCOPY;
			}
		}

		public bool CanMove
		{
			get
			{
				return (this.fAttributesCapabilities || this.GetAttributesCapabilities()) && (this.attributesCapabilities & SFGAO.CANMOVE) == SFGAO.CANMOVE;
			}
		}

		public bool CanLink
		{
			get
			{
				return (this.fAttributesCapabilities || this.GetAttributesCapabilities()) && (this.attributesCapabilities & SFGAO.CANLINK) == SFGAO.CANLINK;
			}
		}

		public bool CanRename
		{
			get
			{
				return (this.fAttributesCapabilities || this.GetAttributesCapabilities()) && (this.attributesCapabilities & SFGAO.CANRENAME) == SFGAO.CANRENAME;
			}
		}

		public bool CanDelete
		{
			get
			{
				return (this.fAttributesCapabilities || this.GetAttributesCapabilities()) && (this.attributesCapabilities & SFGAO.CANDELETE) == SFGAO.CANDELETE;
			}
		}

		public bool IsReadOnly
		{
			get
			{
				return (!this.fAttributesCapabilities && !this.GetAttributesCapabilities()) || (this.attributesCapabilities & SFGAO.READONLY) == SFGAO.READONLY;
			}
		}

		public bool HasPropertySheet
		{
			get
			{
				return (this.fAttributesCapabilities || this.GetAttributesCapabilities()) && (this.attributesCapabilities & SFGAO.HASPROPSHEET) == SFGAO.HASPROPSHEET;
			}
		}

		public bool IsRemovable
		{
			get
			{
				return (this.fAttrOthers || this.GetAttributesOthers()) && (this.attrOthers & SFGAO.REMOVABLE) == SFGAO.REMOVABLE;
			}
		}

		public FileAttributes W32Attributes
		{
			get
			{
				if (!this.fW32Attributes)
				{
					this.fW32Attributes = true;
					if (this.HasPath)
					{
						WIN32_FIND_DATA win32_FIND_DATA = default(WIN32_FIND_DATA);
						IntPtr intPtr = PInvoke.FindFirstFile(this.Path, ref win32_FIND_DATA);
						if (intPtr != W32.INVALID_HANDLE_VALUE)
						{
							this.w32Attributes = win32_FIND_DATA.dwFileAttributes;
							if (ShellItem.w32AttributesIsReparsePoint(this.w32Attributes))
							{
								this.fSymbolicLink = (win32_FIND_DATA.dwReserved0 == -1610612724);
								this.fMountPoint = (win32_FIND_DATA.dwReserved0 == -1610612733);
							}
							PInvoke.FindClose(intPtr);
						}
					}
				}
				return this.w32Attributes;
			}
		}

		public bool IsReadyIfDrive
		{
			get
			{
				if (PathString.IsDrive(this.Path))
				{
					try
					{
						return DriveMonitor.IsReady(this.path);
					}
					catch
					{
					}
					return true;
				}
				return true;
			}
		}

		public bool IsCompressedFolderRoot
		{
			get
			{
				return this.IsFolder && this.IsBrowsable && this.IsStream && this.IsFileSystem;
			}
		}

		public bool CanCreateTab
		{
			get
			{
				if (this.IsFolder || this.IsBrowsable)
				{
					return true;
				}
				if (this.IsLink)
				{
					using (ShellItem shellItem = this.ResolveLink(IntPtr.Zero, ResolveOption.Silent, 200))
					{
						return shellItem.IsFolder || shellItem.IsBrowsable;
					}
					return false;
				}
				return false;
			}
		}

		public bool Validate()
		{
			this.fAttributes = (this.fAttributesCapabilities = false);
			this.attributes = (this.attributesCapabilities = (SFGAO)0U);
			SFGAO sfgao = SFGAO.VALIDATE;
			return ShellMethods.TryGetAttributes(this.pidl, ref sfgao);
		}

		public bool IsDeadLink(IntPtr hwndDialogParent, ResolveOption resolveOption)
		{
			if (this.IsLink)
			{
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					if (this.IsJunction || this.IsSymbolicLink)
					{
						ReparsePoint reparsePoint = new ReparsePoint(this.Path);
						this.pathLinkTarget = reparsePoint.TargetPath;
						using (ShellItem shellItem = new ShellItem(this.pathLinkTarget, hwndDialogParent, resolveOption, Config.ResolverLongTimeout))
						{
							return !shellItem.Available;
						}
					}
					if (this.HasPath && !PathString.IsResolvablePath(this.Path))
					{
						return false;
					}
					intPtr = ShellMethods.GetLinkTarget(this.pidl, hwndDialogParent, resolveOption, Config.ResolverLongTimeout, out this.pathLinkTarget);
					return intPtr == IntPtr.Zero;
				}
				finally
				{
					if (intPtr != IntPtr.Zero)
					{
						PInvoke.CoTaskMemFree(intPtr);
					}
				}
				return false;
			}
			return false;
		}

		public ShellItem ResolveLink(IntPtr hwnd, ResolveOption resolveOption, int msecTimeout)
		{
			if (!this.IsLink)
			{
				return new ShellItem(this.IDL, false);
			}
			if (this.IsJunction || this.IsSymbolicLink)
			{
				ReparsePoint reparsePoint = new ReparsePoint(this.Path);
				this.pathLinkTarget = reparsePoint.TargetPath;
				return new ShellItem(this.pathLinkTarget, hwnd, resolveOption, msecTimeout);
			}
			if (this.HasPath && !PathString.IsResolvablePath(this.Path))
			{
				return new ShellItem(PInvoke.ILClone(this.pidl), this.path);
			}
			return new ShellItem(ShellMethods.GetLinkTarget(this.pidl, hwnd, resolveOption, msecTimeout, out this.pathLinkTarget), true);
		}

		public bool IsSymbolicLink
		{
			get
			{
				return ShellItem.w32AttributesIsReparsePoint(this.W32Attributes) && this.fSymbolicLink;
			}
		}

		public bool IsJunction
		{
			get
			{
				return ShellItem.w32AttributesIsReparsePoint(this.W32Attributes) && this.fMountPoint;
			}
		}

		public string TargetPath
		{
			get
			{
				return this.pathLinkTarget;
			}
			set
			{
				this.pathLinkTarget = value;
			}
		}

		static bool w32AttributesIsReparsePoint(FileAttributes att)
		{
			return (att & (FileAttributes.Directory | FileAttributes.ReparsePoint)) == (FileAttributes.Directory | FileAttributes.ReparsePoint);
		}

		public void ResolveNetwork(IntPtr hwnd, ResolveOption opt, int msecTimeout)
		{
			this.Resolved = true;
			if (PathString.IsNetwork(this.path))
			{
				using (Resolver resolver = new Resolver())
				{
					if (!resolver.Do(this.path, opt, msecTimeout, hwnd))
					{
						this.Release();
					}
					this.ModalDialogShownWhileResolve = resolver.IsModalDialogShown;
				}
			}
		}

		IntPtr pidl;

		IShellItem comShellItem;

		_IDropTarget dropTarget;

		IShellItemArray shellItemArray;

		byte[] idl;

		string path;

		string displayName;

		string pathLinkTarget;

		bool disposed;

		SFGAO attributes;

		SFGAO attributesCapabilities;

		SFGAO attrOthers;

		bool fAttributes;

		bool fAttributesCapabilities;

		bool fAttrOthers;

		bool fW32Attributes;

		bool fSymbolicLink;

		bool fMountPoint;

		FileAttributes w32Attributes;

		public static readonly byte[] RootIDL = new byte[2];

		public static readonly ItemIDList RootItemIDList = (ItemIDList)new byte[2];
	}
}
