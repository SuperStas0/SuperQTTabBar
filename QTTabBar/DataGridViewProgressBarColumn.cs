using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class DataGridViewProgressBarColumn : DataGridViewColumn
	{
		public DataGridViewProgressBarColumn() : base(new DataGridViewProgressBarCell())
		{
			base.SortMode = DataGridViewColumnSortMode.Automatic;
		}

		public void InitializeProgress(DataGridViewProgressBarCell cell)
		{
			if (cell.ColumnIndex != base.Index)
			{
				throw new ArgumentException("The cell is not contained in this column.", "cell");
			}
			if (!this.lstCells.Contains(cell))
			{
				cell.OldStyle = cell.Style.Clone();
				cell.Value = DataGridViewProgressBarColumn.VALUE_WAITING;
				cell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
				cell.Style.ForeColor = (cell.Style.SelectionForeColor = SystemColors.GrayText);
				cell.CalculatingStatus = HashCalcStatus.Calculating;
				this.lstCells.Add(cell);
			}
		}

		public void StopAll()
		{
			foreach (DataGridViewProgressBarCell dataGridViewProgressBarCell in this.lstCells)
			{
				if (dataGridViewProgressBarCell.CalculatingStatus != HashCalcStatus.Finished)
				{
					dataGridViewProgressBarCell.CalculatingStatus = HashCalcStatus.Aborted;
				}
				dataGridViewProgressBarCell.EndProgress();
			}
			this.lstCells.Clear();
		}

		public void FinishProgress(DataGridViewProgressBarCell cell)
		{
			if (cell.CalculatingStatus == HashCalcStatus.Calculating)
			{
				cell.CalculatingStatus = HashCalcStatus.Finished;
			}
			cell.EndProgress();
			this.lstCells.Remove(cell);
		}

		List<DataGridViewProgressBarCell> lstCells = new List<DataGridViewProgressBarCell>();

		static string VALUE_WAITING = StringResources.Dialogs.FileHashComputer[13];
	}
}
