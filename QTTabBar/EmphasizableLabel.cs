using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class EmphasizableLabel : Label
	{
		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (this.fEmphasized)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Offset(0, -base.Padding.Bottom);
				if (!this.AutoSize)
				{
					clientRectangle.Width = (int)e.Graphics.MeasureString(this.Text, this.Font).Width;
				}
				Graphic.DrawWaveLine(e.Graphics, Pens.Tomato, clientRectangle, 1f, 1.5f);
			}
		}

		[DefaultValue(false)]
		public bool Emphasized
		{
			get
			{
				return this.fEmphasized;
			}
			set
			{
				if (this.fEmphasized ^ value)
				{
					this.fEmphasized = value;
					base.Padding = (value ? new Padding(0, 0, 0, Graphic.ScaleByMax(6)) : Padding.Empty);
				}
			}
		}

		bool fEmphasized;
	}
}
