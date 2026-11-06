using System;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class TreeViewEx : TreeView
	{
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			int num = 4;
			PInvoke.SendMessage(base.Handle, 4396, num, num);
		}
	}
}
