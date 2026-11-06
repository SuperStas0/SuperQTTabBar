using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDual)]
	public sealed class ShellFolderViewEventsSink : IDisposable
	{
		public ShellFolderViewEventsSink() : this(null)
		{
		}

		internal ShellFolderViewEventsSink(ExplorerBrowser explorerBrowser)
		{
			this.explorerBrowser = explorerBrowser;
		}

		internal unsafe void ConnectToView(IShellView psv)
		{
			this.DisconnectFromView();
			if (psv.GetItemObject(SVGIO.BACKGROUND, COMGUIDS.IID_IDispatch, out this.viewDispatch) == 0 && PInvoke.ConnectToConnectionPoint(this, COMGUIDS.DIID_DShellFolderViewEvents, true, this.viewDispatch, out this.viewConnectionPointCookie, null) != 0)
			{
				Marshal.ReleaseComObject(this.viewDispatch);
			}
		}

		internal unsafe void DisconnectFromView()
		{
			if (this.viewDispatch != null)
			{
				try
				{
					PInvoke.ConnectToConnectionPoint(null, COMGUIDS.DIID_DShellFolderViewEvents, false, this.viewDispatch, out this.viewConnectionPointCookie, null);
					Marshal.ReleaseComObject(this.viewDispatch);
					this.viewDispatch = null;
					this.viewConnectionPointCookie = 0U;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString());
				}
			}
		}

		[DispId(200)]
		public void ViewSelectionChanged()
		{
			this.explorerBrowser.FireSelectionChanged();
		}

		[DispId(207)]
		public void ViewContentsChanged()
		{
			this.explorerBrowser.FireContentChanged();
		}

		[DispId(201)]
		public void ViewFileListEnumDone()
		{
			this.explorerBrowser.FireContentEnumerationComplete();
		}

		[DispId(220)]
		public void ViewSelectedItemChanged()
		{
			this.explorerBrowser.FireSelectedItemChanged();
		}

		[DispId(204)]
		public void ViewBeginDrag()
		{
			this.explorerBrowser.FireBeginDrag();
		}

		~ShellFolderViewEventsSink()
		{
			this.Dispose(false);
		}

		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		void Dispose(bool disposed)
		{
			if (disposed)
			{
				this.DisconnectFromView();
			}
		}

		uint viewConnectionPointCookie;

		object viewDispatch;

		ExplorerBrowser explorerBrowser;

		const int SELECTIONCHANGED = 200;

		const int CONTENTSCHANGED = 207;

		const int FILELISTENUMDONE = 201;

		const int SELECTEDITEMCHANGED = 220;

		const int DISPID_BEGINDRAG = 204;
	}
}
