using System;
using System.Collections.Generic;

namespace QTTabBarLib
{
	sealed class TipControlEventArgs : EventArgs
	{
		public TipControlEventKind Kind { get; set; }

		public SubFolderTipSource Source { get; set; }

		public QTabItemWithView SourceTab { get; set; }

		public EventArgs InnerEventArgs { get; set; }

		public IList<string> ExecutedGroups { get; set; }

		public List<byte[]> ExecutedIDLs { get; set; }

		public TargetView TargetView { get; set; }
	}
}
