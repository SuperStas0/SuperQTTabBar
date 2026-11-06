using System;

namespace QTTabBarLib
{
	sealed class QCheckedChangeEventArgs : EventArgs
	{
		public QCheckedChangeEventArgs(bool fChecked, int index)
		{
			this.Checked = fChecked;
			this.Index = index;
		}

		public bool Checked { get; set; }

		public int Index { get; set; }
	}
}
