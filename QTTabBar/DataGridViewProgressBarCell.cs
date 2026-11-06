using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace QTTabBarLib
{
	sealed class DataGridViewProgressBarCell : DataGridViewTextBoxCell, IFileReadReporter
	{
		public void Progress(int value, int option)
		{
			if (this.fNowCalculating)
			{
				if (this.fStopped)
				{
					base.Value = DataGridViewProgressBarCell.VALUE_EMPTY;
					this.fStopped = false;
				}
				long num = (long)value * this.lCallbackInterval;
				if (this.progressValue + num <= this.lFileSize)
				{
					this.progressValue += num;
					this.Invalidate();
				}
			}
		}

		public void EndProgress()
		{
			this.fStopped = true;
			this.progressValue = 0L;
			if (this.calcStatus == HashCalcStatus.Aborted)
			{
				base.Value = DataGridViewProgressBarCell.VALUE_ABORTED;
				base.Style.ForeColor = Color.Red;
				base.Style.SelectionForeColor = this.oldStyle.SelectionForeColor;
			}
			else if (this.calcStatus == HashCalcStatus.FailedToOpen)
			{
				base.Value = DataGridViewProgressBarCell.VALUE_FAILEDTOOPEN;
				base.Style.ForeColor = Color.Red;
				base.Style.SelectionForeColor = this.oldStyle.SelectionForeColor;
			}
			else
			{
				base.Style = this.oldStyle;
			}
			this.Invalidate();
		}

		void Invalidate()
		{
			if (base.DataGridView != null)
			{
				base.DataGridView.InvalidateCell(this);
			}
		}

		protected override bool SetValue(int rowIndex, object value)
		{
			this.fStopped = true;
			this.progressValue = 0L;
			return base.SetValue(rowIndex, value);
		}

		protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
		{
			if (this.fNowCalculating)
			{
				this.PaintBackGround(graphics, advancedBorderStyle, cellStyle, cellBounds);
				paintParts &= ~(DataGridViewPaintParts.Background | DataGridViewPaintParts.ContentBackground);
			}
			base.Paint(graphics, clipBounds, cellBounds, rowIndex, cellState, value, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts);
		}

		void PaintBackGround(Graphics graphics, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewCellStyle cellStyle, Rectangle cellBounds)
		{
			Rectangle rectangle = base.BorderWidths(advancedBorderStyle);
			Rectangle rectangle2 = cellBounds;
			rectangle2.Offset(rectangle.X, rectangle.Y);
			rectangle2.Width -= rectangle.Right;
			rectangle2.Height -= rectangle.Bottom;
			using (SolidBrush solidBrush = new SolidBrush(cellStyle.BackColor))
			{
				graphics.FillRectangle(solidBrush, rectangle2);
			}
			if (this.lFileSize > 0L)
			{
				Rectangle rectangle3 = rectangle2;
				double num = (double)this.progressValue / (double)this.lFileSize;
				rectangle3.Width = (int)((double)rectangle3.Width * num);
				string text = ((int)(num * 100.0)).ToString() + "%";
				Rectangle bounds = new Rectangle(rectangle2.X + rectangle2.Width / 2, rectangle2.Y, rectangle2.Width / 2, rectangle2.Height);
				TextRenderer.DrawText(graphics, text, cellStyle.Font, bounds, cellStyle.ForeColor, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
				if (Graphic.IsVisualStyleEnabled)
				{
					try
					{
						new VisualStyleRenderer(VisualStyleElement.ProgressBar.Chunk.Normal).DrawBackground(graphics, rectangle3);
						goto IL_149;
					}
					catch
					{
						goto IL_149;
					}
				}
				using (SolidBrush solidBrush2 = new SolidBrush(SystemColors.Highlight))
				{
					graphics.FillRectangle(solidBrush2, rectangle3);
				}
				IL_149:
				if (rectangle3.Right > bounds.Left)
				{
					bounds.Width = rectangle3.Right - bounds.Left;
					TextRenderer.DrawText(graphics, text, cellStyle.Font, bounds, SystemColors.HighlightText, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
				}
			}
		}

		public long FileSize
		{
			get
			{
				return this.lFileSize;
			}
			set
			{
				this.lFileSize = value;
			}
		}

		public DataGridViewCellStyle OldStyle
		{
			get
			{
				return this.oldStyle;
			}
			set
			{
				this.oldStyle = value;
			}
		}

		public HashCalcStatus CalculatingStatus
		{
			get
			{
				return this.calcStatus;
			}
			set
			{
				this.fNowCalculating = (value == HashCalcStatus.Calculating);
				this.calcStatus = value;
			}
		}

		long lFileSize;

		long lCallbackInterval = 409600L;

		long progressValue;

		bool fNowCalculating;

		bool fStopped = true;

		DataGridViewCellStyle oldStyle;

		HashCalcStatus calcStatus;

		static string VALUE_EMPTY = "                                ";

		static string VALUE_ABORTED = StringResources.Dialogs.FileHashComputer[12];

		static string VALUE_FAILEDTOOPEN = StringResources.Dialogs.FileHashComputer[11];
	}
}
