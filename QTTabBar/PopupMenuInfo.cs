using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class PopupMenuInfo
	{
		public PopupMenuInfo()
		{
		}

		public PopupMenuInfo(Point pnt, IntPtr hwndExplorer, bool fByKey, bool fFrozen, ContextMenuMessageHandler contextMenuMessageHandler, ToolStripItem tsiTarget)
		{
			this.Location = pnt;
			this.Explorer = hwndExplorer;
			this.ByKeyboard = fByKey;
			this.TargetIsEnabled = tsiTarget.Enabled;
			this.BarFrozen = fFrozen;
			this.MessageHandlerObject = contextMenuMessageHandler;
			this.TargetIsSeparator = (tsiTarget is ToolStripSeparator);
		}

		public PopupMenuInfo(Point pnt, bool fToolbarLocked, bool fAnyToolbarAutoHide, ContextMenuStrip contextMenuStrip, DelegateProvider delegateProvider)
		{
			this.Location = pnt;
			this.BarLocked = fToolbarLocked;
			this.AnyToolbarAutoHide = fAnyToolbarAutoHide;
			this.ContextMenuStrip = contextMenuStrip;
			this.DelegateProvider = delegateProvider;
		}

		public Point Location { get; set; }

		public IntPtr Explorer { get; set; }

		public bool ByKeyboard { get; set; }

		public bool TargetIsEnabled { get; set; }

		public bool BarFrozen { get; set; }

		public bool BarLocked { get; set; }

		public bool AnyToolbarAutoHide { get; set; }

		public bool TargetIsSeparator { get; set; }

		public ContextMenuStrip ContextMenuStrip { get; set; }

		public DelegateProvider DelegateProvider { get; set; }

		public ContextMenuMessageHandler MessageHandlerObject { get; set; }
	}
}
