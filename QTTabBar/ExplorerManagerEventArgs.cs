using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class ExplorerManagerEventArgs : EventArgs
	{
		public ExplorerManagerEventArgs(SubFolderTipEventKind subFolderTipEventKind, SubFolderTipSource source)
		{
			this.SubFolderTipEventKind = subFolderTipEventKind;
			this.Source = source;
		}

		public ExplorerManagerEventArgs(string url, byte[] idl)
		{
			this.TargetPath = url;
			this.IDL = idl;
		}

		public ExplorerManagerEventArgs(ExplorerManagerEventKind kind, Message msg, ShellItem itemIDList = null)
		{
			this.Kind = kind;
			this.Message = msg;
			this.ItemIDList = itemIDList;
		}

		public Message Message { get; set; }

		public bool Handled { get; set; }

		public bool Processed { get; set; }

		public bool SuppressUserNavCompEvent { get; set; }

		public ExplorerManagerEventKind Kind { get; set; }

		public object StatusCode { get; set; }

		public ShellItem ItemIDList { get; set; }

		public TipControlEventArgs TipControlEventArgs { get; set; }

		public SubFolderTipEventKind SubFolderTipEventKind;

		public SubFolderTipSource Source;

		public MouseEventArgs MouseEventArgs;

		public byte[] IDL;

		public string TargetPath;
	}
}
