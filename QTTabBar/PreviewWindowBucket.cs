using System;

namespace QTTabBarLib
{
	sealed class PreviewWindowBucket
	{
		public PreviewWindowBucket(IntPtr hwndID, IntPtr hwndFocus, IntPtr hwndTopLevelOwner, IntPtr hwndEventListener)
		{
			this.Identifier = hwndID;
			this.Focus = hwndFocus;
			this.ToplevelOwner = hwndTopLevelOwner;
			this.EventListener = hwndEventListener;
		}

		public IntPtr Identifier { get; set; }

		public IntPtr Focus { get; set; }

		public IntPtr ToplevelOwner { get; set; }

		public IntPtr EventListener { get; set; }

		public IPreviewSourceWindow SourceWindow { get; set; }
	}
}
