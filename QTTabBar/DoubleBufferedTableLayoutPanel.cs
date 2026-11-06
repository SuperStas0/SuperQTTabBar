using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class DoubleBufferedTableLayoutPanel : TableLayoutPanel
	{
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 33554432;
				return createParams;
			}
		}
	}
}
