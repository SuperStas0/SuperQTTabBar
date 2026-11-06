using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class NumericUpDownEx : NumericUpDown
	{
		protected override void OnEnter(EventArgs e)
		{
			base.OnEnter(e);
			base.Select(0, this.Text.Length);
		}
	}
}
