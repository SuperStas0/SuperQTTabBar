using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class BreadcrumbsEventArgs : EventArgs
	{
		public BreadcrumbsEventArgs(BreadcrumbsEvent eventType, IntPtr pidl, string path = null)
		{
			this.EventType = eventType;
			this.Pidl = pidl;
			this.Path = path;
		}

		public BreadcrumbsEventArgs(BreadcrumbsEvent eventType, IntPtr pidl, IntPtr pidlChild, Point pnt)
		{
			this.EventType = eventType;
			this.Pidl = pidl;
			this.ChildPidl = pidlChild;
			this.Location = pnt;
		}

		public BreadcrumbsEvent EventType { get; set; }

		public IntPtr Pidl { get; set; }

		public string Path { get; set; }

		public IntPtr ChildPidl { get; set; }

		public Point Location { get; set; }

		public bool IsLastNode { get; set; }

		public MouseButtons Button { get; set; }
	}
}
