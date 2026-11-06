using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class IndexedTimer : Timer
	{
		public IndexedTimer(IContainer container) : base(container)
		{
		}

		public int Index { get; set; }
	}
}
