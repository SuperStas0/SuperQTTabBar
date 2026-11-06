using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class EventPack
	{
		public EventPack(IntPtr hwndMessageParent, IntPtr hwndExplorer, EventHandler<ItemRightClickedEventArgs> rightClickEvent, EventHandler dirDoubleClickEvent, Action<IEnumerable<ToolStripItem>, bool, TargetView> replaceTokensCallback, Func<SubDirTip> subDirTipCreator, SubFolderTipSource source, Action<DropDownMenuEx> statusTextCallback)
		{
			this.MessageParentHandle = hwndMessageParent;
			this.ExplorerHandle = hwndExplorer;
			this.ItemRightClickEventHandler = rightClickEvent;
			this.DirDoubleClickEventHandler = dirDoubleClickEvent;
			this.ReplaceTokensCallback = replaceTokensCallback;
			this.SubDirTipCreator = subDirTipCreator;
			this.Source = source;
			this.SubscribeStatusTextCallback = statusTextCallback;
		}

		public EventPack(ToolStripItemClickedEventHandler alternateItemClickedEventHandler)
		{
			this.alternateItemClickedEventHandler = alternateItemClickedEventHandler;
		}

		public EventPack(Func<SubDirTip> subDirTipCreator, SubFolderTipSource source)
		{
			this.SubDirTipCreator = subDirTipCreator;
			this.Source = source;
		}

		public IntPtr MessageParentHandle;

		public IntPtr ExplorerHandle;

		public EventHandler<ItemRightClickedEventArgs> ItemRightClickEventHandler;

		public EventHandler DirDoubleClickEventHandler;

		public Action<IEnumerable<ToolStripItem>, bool, TargetView> ReplaceTokensCallback;

		public Func<SubDirTip> SubDirTipCreator;

		public ToolStripItemClickedEventHandler alternateItemClickedEventHandler;

		public SubFolderTipSource Source;

		public Action<DropDownMenuEx> SubscribeStatusTextCallback;

		public TargetView TargetView;

		public EventHandler<QDragEventArgs> DropToMenuEventHandler;

		public EventHandler<QDragEventArgs> QueryDropDescriptionHandler;
	}
}
