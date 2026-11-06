using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	abstract class DelegateProvider
	{
		public abstract ToolStripItemClickedEventHandler DefaultEvent { get; }
	}
}
