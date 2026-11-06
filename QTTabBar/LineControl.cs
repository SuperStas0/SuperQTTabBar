using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class LineControl : Control
	{
		public LineControl()
		{
			base.Size = new Size(75, 2);
			base.SetStyle(ControlStyles.StandardClick | ControlStyles.Selectable | ControlStyles.StandardDoubleClick, false);
			base.SetStyle(ControlStyles.FixedHeight, true);
			this.DarkColor = SystemColors.ControlDark;
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			using (Pen pen = new Pen(this.DarkColor))
			{
				e.Graphics.DrawLine(pen, new Point(0, 0), new Point(base.Width - 1, 0));
			}
			e.Graphics.DrawLine(SystemPens.ControlLightLight, new Point(0, 1), new Point(base.Width - 1, 1));
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Color DarkColor { get; set; }
	}
}
