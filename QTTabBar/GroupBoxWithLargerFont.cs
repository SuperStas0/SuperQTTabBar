using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class GroupBoxWithLargerFont : GroupBox
	{
		protected override void OnPaint(PaintEventArgs e)
		{
			this.fDrawing = true;
			base.OnPaint(e);
			this.fDrawing = false;
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			Font font = this.fontTitle;
			if (font != null)
			{
				font.Dispose();
			}
			this.fontTitle = null;
		}

		public override Font Font
		{
			get
			{
				if (this.fDrawing)
				{
					if (this.fontTitle == null)
					{
						this.fontTitle = new Font(base.Font.Name, base.Font.SizeInPoints + 1.5f, base.Font.Style);
					}
					return this.fontTitle;
				}
				return base.Font;
			}
			set
			{
				base.Font = value;
				Font font = this.fontTitle;
				if (font != null)
				{
					font.Dispose();
				}
				this.fontTitle = null;
			}
		}

		bool fDrawing;

		Font fontTitle;
	}
}
