using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class QEventArgs : EventArgs
	{
		public QEventArgs()
		{
		}

		public QEventArgs(QTabItem tab, int tabIndex = -1, bool fCancel = false, TabControlAction action = TabControlAction.Selecting, bool fByKey = false)
		{
			this.tab = tab;
			this.index = tabIndex;
			this.fCancel = fCancel;
			this.action = action;
			this.fByKey = fByKey;
		}

		public QEventArgs(int oldValue, int newValue)
		{
			this.oldValue = oldValue;
			this.newValue = newValue;
		}

		public QEventArgs(QTabItem[] tabItems)
		{
			this.TabItems = tabItems;
		}

		public QTabItem Tab
		{
			get
			{
				return this.tab;
			}
		}

		public int Index
		{
			get
			{
				return this.index;
			}
		}

		public TabControlAction Action
		{
			get
			{
				return this.action;
			}
		}

		public bool ByKey
		{
			get
			{
				return this.fByKey;
			}
		}

		public bool Cancel
		{
			get
			{
				return this.fCancel;
			}
			set
			{
				this.fCancel = value;
			}
		}

		public int OldValue
		{
			get
			{
				return this.oldValue;
			}
		}

		public int NewValue
		{
			get
			{
				return this.newValue;
			}
		}

		public QTabItem[] TabItems { get; set; }

		public string Path { get; set; }

		public ShellItem ShellItem { get; set; }

		public IntPtr Handle { get; set; }

		public bool Boolean { get; set; }

		QTabItem tab;

		int index;

		bool fByKey;

		TabControlAction action;

		bool fCancel;

		int oldValue;

		int newValue;
	}
}
