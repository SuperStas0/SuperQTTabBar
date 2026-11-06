using System;
using System.Drawing;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class QHitTestInfo
	{
		public QHitTestInfo()
		{
		}

		public QHitTestInfo(IntPtr hwnd, FOLDERVIEWMODE fvm, Point pnt, bool fRetrieveDisplayText, bool fRetrieveIndex, bool fSysListView32)
		{
			this.hwnd = hwnd;
			this.pnt = pnt;
			this.fvm = fvm;
			this.fRetrieveDisplayText = fRetrieveDisplayText;
			this.fRetrieveIndex = fRetrieveIndex;
			this.fSysListView32 = fSysListView32;
		}

		public FOLDERVIEWMODE fvm;

		public IntPtr hwnd;

		public int index = -1;

		public Point pnt;

		public Point pntForThumbnail;

		public Rectangle UIItemBounds;

		public Rectangle LabelBounds;

		public int iconSize;

		public string ClassName;

		public string AutomationId;

		public bool fRetrieveIndex;

		public bool fRetrieveDisplayText;

		public bool fSysListView32;

		public bool fSuccess;

		public string DisplayText;

		public string Path;
	}
}
