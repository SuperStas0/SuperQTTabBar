using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class ExpandTabToolStripMenuItem : ToolStripMenuItem
	{
		public ExpandTabToolStripMenuItem(string text, string name = null) : base(text)
		{
			if (!string.IsNullOrEmpty(name))
			{
				base.Name = name;
			}
		}

		protected override void OnOwnerChanged(EventArgs e)
		{
			base.OnOwnerChanged(e);
			try
			{
				ReflectionUtil.RefreshCachedTextSizeWithTabsExpanded(this);
			}
			catch
			{
			}
		}

		public override Size GetPreferredSize(Size constrainingSize)
		{
			int num = this.Text.Count((char c) => c == '\t');
			constrainingSize.Width += 30 * num;
			return base.GetPreferredSize(constrainingSize);
		}
	}
}
