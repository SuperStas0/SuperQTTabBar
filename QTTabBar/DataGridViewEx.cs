using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class DataGridViewEx : DataGridView
	{
		public DataGridViewEx()
		{
			base.DoubleBuffered = true;
		}

		public bool HomeEndEx { get; set; }

		protected override bool ProcessDataGridViewKey(KeyEventArgs e)
		{
			if (this.HomeEndEx)
			{
				Keys keyCode = e.KeyCode;
				if (keyCode - Keys.End <= 1)
				{
					e = new KeyEventArgs(e.KeyData | Keys.Control);
				}
			}
			return base.ProcessDataGridViewKey(e);
		}
	}
}
