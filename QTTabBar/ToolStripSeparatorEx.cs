using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class ToolStripSeparatorEx : ToolStripSeparator
	{
		public ToolStripSeparatorEx()
		{
			this.Enabled = false;
		}

		public ToolStripSeparatorEx(bool fEmphasized)
		{
			this.Enabled = false;
			this.Emphasized = fEmphasized;
		}

		public bool Emphasized { get; set; }

		public bool ContextMenued { get; set; }

		protected override void OnPaint(PaintEventArgs e)
		{
			if (!(base.Parent is ToolStripDropDownMenu) && QEnvironment.InNightMode && base.Parent != null)
			{
				bool flag = base.Parent.LayoutStyle == ToolStripLayoutStyle.VerticalStackWithOverflow;
				ToolStripRendererHelper.DrawSeparatorInNightMode(this, e, !flag);
			}
			else
			{
				base.OnPaint(e);
			}
			if (this.ContextMenued)
			{
				this.ContextMenued = false;
				ControlPaint.DrawFocusRectangle(e.Graphics, e.ClipRectangle);
			}
		}
	}
}
