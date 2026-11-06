using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class FolderBrowserDialogEx : IDisposable
	{
		public FolderBrowserDialogEx()
		{
			this.bi.pszDisplayName = PInvoke.ZeroAlloc(520);
			this.bi.ulFlags = (BrowseInfoFlags.BIF_NEWDIALOGSTYLE | BrowseInfoFlags.BIF_NONEWFOLDERBUTTON);
		}

		~FolderBrowserDialogEx()
		{
			this.Dispose(false);
		}

		void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (this.bi.pszDisplayName != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(this.bi.pszDisplayName);
					this.bi.pszDisplayName = IntPtr.Zero;
				}
				this.bi.pidlRoot = (this.pidlInit = IntPtr.Zero);
				this.disposed = true;
			}
		}

		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		public DialogResult ShowDialog(IntPtr hwndOwner)
		{
			if (this.bi.pszDisplayName == IntPtr.Zero)
			{
				throw new ObjectDisposedException("BrowseFolderDialogEx");
			}
			this.bi.lParam = (this.bi.lpfn = IntPtr.Zero);
			this.bi.hwndOwner = hwndOwner;
			if (!string.IsNullOrEmpty(this.Title))
			{
				this.bi.lpszTitle = Marshal.StringToCoTaskMemUni(this.Title);
			}
			if (this.pidlInit != IntPtr.Zero)
			{
				this.bi.lParam = this.pidlInit;
			}
			DialogResult result;
			try
			{
				BrowseCallbackProc browseCallbackProc = new BrowseCallbackProc(this.browseCallbackProc);
				this.bi.lpfn = Marshal.GetFunctionPointerForDelegate<BrowseCallbackProc>(browseCallbackProc);
				this.pidl = PInvoke.SHBrowseForFolder(ref this.bi);
				DialogResult dialogResult = DialogResult.Cancel;
				if (this.pidl != IntPtr.Zero)
				{
					dialogResult = DialogResult.OK;
				}
				GC.KeepAlive(browseCallbackProc);
				result = dialogResult;
			}
			finally
			{
				if (this.bi.lpszTitle != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(this.bi.lpszTitle);
					this.bi.lpszTitle = IntPtr.Zero;
				}
			}
			return result;
		}

		int browseCallbackProc(IntPtr hwnd, int uMsg, IntPtr lParam, IntPtr lpData)
		{
			if (uMsg != 1)
			{
				if (uMsg == 2)
				{
					if (this.SelectionChangeCallback != null)
					{
						this.SelectionChangeCallback(hwnd, lParam);
					}
				}
			}
			else
			{
				if (lpData != IntPtr.Zero)
				{
					PInvoke.SendMessage(hwnd, 1127, IntPtr.Zero, lpData);
				}
				if (!string.IsNullOrEmpty(this.CaptionText))
				{
					IntPtr intPtr = Marshal.StringToCoTaskMemUni(this.CaptionText);
					PInvoke.SendMessage(hwnd, 12, IntPtr.Zero, intPtr);
					Marshal.FreeCoTaskMem(intPtr);
				}
			}
			return 0;
		}

		public IntPtr PIDL
		{
			get
			{
				return this.pidl;
			}
		}

		public IntPtr InitialFolder
		{
			get
			{
				return this.pidlInit;
			}
			set
			{
				this.pidlInit = value;
			}
		}

		public string DisplayName
		{
			get
			{
				if (this.bi.pszDisplayName == IntPtr.Zero)
				{
					throw new ObjectDisposedException("BrowseFolderDialogEx");
				}
				return Marshal.PtrToStringUni(this.bi.pszDisplayName);
			}
		}

		public string CaptionText { get; set; }

		public string Title { get; set; }

		public bool ShowNewFolderButton
		{
			get
			{
				return (this.bi.ulFlags & BrowseInfoFlags.BIF_NONEWFOLDERBUTTON) == (BrowseInfoFlags)0;
			}
			set
			{
				if (!value)
				{
					this.bi.ulFlags = (this.bi.ulFlags | BrowseInfoFlags.BIF_NONEWFOLDERBUTTON);
					return;
				}
				this.bi.ulFlags = (this.bi.ulFlags & ~BrowseInfoFlags.BIF_NONEWFOLDERBUTTON);
			}
		}

		public bool ShowEditBox
		{
			get
			{
				return (this.bi.ulFlags & BrowseInfoFlags.BIF_EDITBOX) > (BrowseInfoFlags)0;
			}
			set
			{
				if (value)
				{
					this.bi.ulFlags = (this.bi.ulFlags | BrowseInfoFlags.BIF_EDITBOX);
					return;
				}
				this.bi.ulFlags = (this.bi.ulFlags & ~BrowseInfoFlags.BIF_EDITBOX);
			}
		}

		public Action<IntPtr, IntPtr> SelectionChangeCallback { get; set; }

		IntPtr pidl;

		IntPtr pidlInit;

		BROWSEINFO bi;

		bool disposed;
	}
}
