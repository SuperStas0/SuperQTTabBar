using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class FileOpenDialogEx : IDisposable
	{
		public FileOpenDialogEx(bool fAllowMultiSelect = true)
		{
			this.fileDialogEvents = new FileOpenDialogEx.FileDialogEvents(this);
			object obj;
			if (MCR.SUCCEEDED(PInvoke.CoCreateInstance(COMGUIDS.CLSID_FileOpenDialog, IntPtr.Zero, CLSCTX.INPROC_SERVER, COMGUIDS.IID_IFileOpenDialog, out obj)))
			{
				this.fileOpenDialog = (obj as IFileOpenDialog);
				if (this.fileOpenDialog != null)
				{
					this.fileOpenDialog.SetOptions(fAllowMultiSelect ? (FILEOPENDIALOGOPTIONS.FOS_ALLOWMULTISELECT | FILEOPENDIALOGOPTIONS.FOS_FILEMUSTEXIST) : FILEOPENDIALOGOPTIONS.FOS_FILEMUSTEXIST);
					this.fileOpenDialog.Advise(this.fileDialogEvents, out this.iCookie);
				}
			}
		}

		public DialogResult ShowDialog(IntPtr hwnd)
		{
			this.ThrowIfDisposed();
			this.fileDialogEvents.OK = false;
			if (MCR.SUCCEEDED(this.fileOpenDialog.Show(hwnd)))
			{
				this.shellItemArray = null;
				if (this.fileDialogEvents.OK)
				{
					this.shellItemArray = this.fileDialogEvents.CreateResults();
				}
				else
				{
					this.fileOpenDialog.GetResults(out this.shellItemArray);
				}
				if (this.shellItemArray != null)
				{
					return DialogResult.OK;
				}
			}
			return DialogResult.Cancel;
		}

		public IShellItemArray ShellItemArray
		{
			get
			{
				this.ThrowIfDisposed();
				return this.shellItemArray;
			}
		}

		public string Title
		{
			get
			{
				return this.title;
			}
			set
			{
				if (this.fileOpenDialog != null)
				{
					this.fileOpenDialog.SetTitle(value);
				}
			}
		}

		public bool SetFolder(ShellItem shellItem)
		{
			this.ThrowIfDisposed();
			IShellItem comObject = shellItem.ComObject;
			return comObject != null && MCR.SUCCEEDED(this.fileOpenDialog.SetFolder(comObject));
		}

		public bool SetDefaultFolder(ShellItem shellItem)
		{
			this.ThrowIfDisposed();
			IShellItem comObject = shellItem.ComObject;
			return comObject != null && MCR.SUCCEEDED(this.fileOpenDialog.SetDefaultFolder(comObject));
		}

		public bool SetFileName(string name)
		{
			this.ThrowIfDisposed();
			return MCR.SUCCEEDED(this.fileOpenDialog.SetFileName(name));
		}

		public bool OnlyFolder { get; set; }

		public void Dispose()
		{
			if (!this.disposed)
			{
				if (this.fileOpenDialog != null)
				{
					this.fileOpenDialog.Unadvise(this.iCookie);
					QMarshal.ReleaseComObject(this.fileOpenDialog);
					this.fileOpenDialog = null;
				}
				if (this.fileDialogEvents != null)
				{
					this.fileDialogEvents.Dispose();
					this.fileDialogEvents = null;
				}
				this.disposed = true;
			}
		}

		void ThrowIfDisposed()
		{
			if (this.disposed || this.fileOpenDialog == null)
			{
				throw new ObjectDisposedException(base.GetType().ToString());
			}
		}

		IFileOpenDialog fileOpenDialog;

		FileOpenDialogEx.FileDialogEvents fileDialogEvents;

		int iCookie;

		string title = string.Empty;

		bool disposed;

		IShellItemArray shellItemArray;

		sealed class FileDialogEvents : IFileDialogEvents, IDisposable
		{
			public FileDialogEvents(FileOpenDialogEx fileOpenDialogEx)
			{
				this.fileOpenDialogEx = fileOpenDialogEx;
			}

			public bool OK
			{
				get
				{
					return this.fOK;
				}
				set
				{
					this.fOK = value;
				}
			}

			public IShellItemArray CreateResults()
			{
				if (this.lstResultIDLs != null && this.lstResultIDLs.Count > 0)
				{
					IShellItemArray result;
					PInvoke.SHCreateShellItemArrayFromIDLists(this.lstResultIDLs.Count, this.lstResultIDLs.ToArray(), out result);
					return result;
				}
				return null;
			}

			static bool MouseCursorIsOnOKButton(IFileOpenDialog fd)
			{
				IOleWindow oleWindow = fd as IOleWindow;
				if (oleWindow != null)
				{
					IntPtr hDlg;
					oleWindow.GetWindow(out hDlg);
					RECT rect;
					PInvoke.GetWindowRect(PInvoke.GetDlgItem(hDlg, 1), out rect);
					return rect.ToRectangle().Contains(Control.MousePosition);
				}
				return false;
			}

			bool GetIDLists(IFileOpenDialog fd, bool fSelection, out bool fileContained)
			{
				fileContained = false;
				if (this.pidlCurrent != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(this.pidlCurrent);
					this.pidlCurrent = IntPtr.Zero;
				}
				if (fSelection && this.lstResultIDLs != null)
				{
					foreach (IntPtr intPtr in this.lstResultIDLs)
					{
						if (intPtr != IntPtr.Zero)
						{
							PInvoke.CoTaskMemFree(intPtr);
						}
					}
					this.lstResultIDLs.Clear();
				}
				_IServiceProvider iserviceProvider = fd as _IServiceProvider;
				if (iserviceProvider != null)
				{
					object obj;
					iserviceProvider.QueryService(COMGUIDS.SID_SShellBrowser, COMGUIDS.IID_IShellBrowser, out obj);
					IShellBrowser shellBrowser = obj as IShellBrowser;
					IShellView shellView = null;
					IEnumIDList enumIDList = null;
					IShellFolder shellFolder = null;
					try
					{
						if (shellBrowser != null)
						{
							shellBrowser.QueryActiveShellView(out shellView);
							IFolderView folderView = shellView as IFolderView;
							if (folderView != null)
							{
								if (folderView.GetShellFolder(out shellFolder) == 0)
								{
									shellFolder.GetCurFolder(out this.pidlCurrent);
								}
								if (fSelection)
								{
									if (this.pidlCurrent != IntPtr.Zero && folderView.GetEnumIDList(SVGIO.SELECTION, out enumIDList) == 0)
									{
										IntPtr intPtr2;
										int num;
										while (enumIDList.Next(1, out intPtr2, out num) == 0)
										{
											if (intPtr2 != IntPtr.Zero)
											{
												if (this.fileOpenDialogEx.OnlyFolder && shellFolder != null)
												{
													SFGAO sfgao = SFGAO.FOLDER;
													if (shellFolder.GetAttributesOf(1, new IntPtr[]
													{
														intPtr2
													}, ref sfgao) == 0 && (sfgao & SFGAO.FOLDER) == (SFGAO)0U)
													{
														fileContained = true;
													}
												}
												IntPtr intPtr3 = PInvoke.ILCombine(this.pidlCurrent, intPtr2);
												if (intPtr3 != IntPtr.Zero)
												{
													this.lstResultIDLs.Add(intPtr3);
												}
												PInvoke.CoTaskMemFree(intPtr2);
											}
										}
									}
									return this.lstResultIDLs.Count > 0;
								}
								return this.pidlCurrent != IntPtr.Zero;
							}
						}
					}
					finally
					{
						if (shellBrowser != null)
						{
							Marshal.ReleaseComObject(shellBrowser);
						}
						if (shellView != null)
						{
							Marshal.ReleaseComObject(shellView);
						}
						if (enumIDList != null)
						{
							Marshal.ReleaseComObject(enumIDList);
						}
						if (shellFolder != null)
						{
							Marshal.ReleaseComObject(shellFolder);
						}
					}
					return false;
				}
				return false;
			}

			public void Dispose()
			{
				if (!this.disposed)
				{
					this.fileOpenDialogEx = null;
					if (this.pidlCurrent != IntPtr.Zero)
					{
						PInvoke.CoTaskMemFree(this.pidlCurrent);
						this.pidlCurrent = IntPtr.Zero;
					}
					if (this.lstResultIDLs != null)
					{
						foreach (IntPtr intPtr in this.lstResultIDLs)
						{
							if (intPtr != IntPtr.Zero)
							{
								PInvoke.CoTaskMemFree(intPtr);
							}
						}
						this.lstResultIDLs.Clear();
						this.lstResultIDLs = null;
					}
					this.disposed = true;
				}
			}

			public int OnFileOk(IFileOpenDialog pfd)
			{
				if (this.fileOpenDialogEx.OnlyFolder)
				{
					return 1;
				}
				bool flag;
				this.fOK = this.GetIDLists(pfd, true, out flag);
				return 0;
			}

			public int OnFolderChanging(IFileOpenDialog pfd, IShellItem psiFolder)
			{
				bool flag;
				if (FileOpenDialogEx.FileDialogEvents.MouseCursorIsOnOKButton(pfd) && this.GetIDLists(pfd, true, out flag))
				{
					if (flag)
					{
						return 1;
					}
					this.fOK = true;
					pfd.Close(0);
				}
				return 0;
			}

			public int OnFolderChange(IFileOpenDialog pfd)
			{
				bool flag;
				this.GetIDLists(pfd, false, out flag);
				return 0;
			}

			public int OnSelectionChange(IFileOpenDialog pfd)
			{
				return 0;
			}

			public int OnShareViolation(IFileOpenDialog pfd, IShellItem psi, out FDE_SHAREVIOLATION_RESPONSE pResponse)
			{
				pResponse = FDE_SHAREVIOLATION_RESPONSE.FDESVR_DEFAULT;
				return -2147467263;
			}

			public int OnTypeChange(IFileOpenDialog pfd)
			{
				return 0;
			}

			public int OnOverwrite(IFileOpenDialog pfd, IShellItem psi, out FDE_OVERWRITE_RESPONSE pResponse)
			{
				pResponse = FDE_OVERWRITE_RESPONSE.FDEOR_DEFAULT;
				return -2147467263;
			}

			const int S_OK = 0;

			const int E_NOTIMPL = -2147467263;

			const int IDOK = 1;

			bool fOK;

			bool disposed;

			IntPtr pidlCurrent;

			List<IntPtr> lstResultIDLs = new List<IntPtr>();

			FileOpenDialogEx fileOpenDialogEx;
		}
	}
}
