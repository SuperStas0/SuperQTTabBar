using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	partial class OperationLoggerForm : DpiAwareForm
	{
		public OperationLoggerForm()
		{
			this.InitializeComponent();
			if (this.components == null)
			{
				this.components = new Container();
			}
			this.filterBox = new ToolStripSearchBox(16, true, Graphic.ScaleBy(base.Scaling, 300), this.components, false);
			this.filterBox.Alignment = ToolStripItemAlignment.Right;
			this.filterBox.NoGrip = true;
			this.filterBox.TextChanged += this.filterBox_TextChanged;
			this.menuStrip1.Items.Add(this.filterBox);
			this.Font = Graphic.CreateDefaultFont();
			this.LoadSettings();
			WindowUtil.GetFormStartBounds(this, "LogWindowBounds", false);
			base.ScaleBeforeHandleIsCreated(base.Location);
		}

		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			WindowUtil.SetFormStartBounds(this, "LogWindowBounds");
			e.Cancel = true;
			base.Hide();
			OperationLogger.Serialize();
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			WindowUtil.SetAppUserModelID(base.Handle, "QTTabBar_OperationLoggerForm");
		}

		void DisposeCore()
		{
			OperationLogger.Unsubscribe();
		}

		void SaveSettings()
		{
			int num = 0;
			if (this.alwaysOnTopToolStripMenuItem.Checked)
			{
				num |= 1;
			}
			if (this.selectNewItemToolStripMenuItem.Checked)
			{
				num |= 2;
			}
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, true))
				{
					registryKey.SetValue("LoggerOptions", num);
				}
			}
			catch
			{
			}
		}

		void LoadSettings()
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
				{
					if (registryKey != null)
					{
						int valueSafe = RegistryUtil.GetValueSafe<int>(registryKey, "LoggerOptions", 0);
						if ((valueSafe & 1) != 0)
						{
							this.alwaysOnTopToolStripMenuItem.Checked = true;
							base.TopMost = true;
						}
						if ((valueSafe & 2) != 0)
						{
							this.selectNewItemToolStripMenuItem.Checked = true;
						}
					}
				}
			}
			catch
			{
			}
		}

		void OperationLoggerForm_Load(object sender, EventArgs e)
		{
			this.dgvLog.SuspendLayout();
			OperationLogger.Subscribe(this.dgvLog);
			this.dgvLog.ResumeLayout();
		}

		void dgvLog_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			if (this.dgvLog.Columns[e.ColumnIndex].DataPropertyName == "Result" && MCR.FAILED(((OperationLogItem)this.dgvLog.Rows[e.RowIndex].Cells["Instance"].Value).HRESULT))
			{
				e.CellStyle.ForeColor = Color.Red;
				e.CellStyle.SelectionForeColor = Color.Red;
			}
		}

		void dgvLog_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
		{
			if (e.Column.DataPropertyName == "Path1" || e.Column.DataPropertyName == "Path2")
			{
				e.Column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				e.Column.FillWeight = 100f;
				return;
			}
			if (e.Column.DataPropertyName == "Instance")
			{
				e.Column.Visible = false;
				return;
			}
			if (e.Column.DataPropertyName != "DateTimeFormated")
			{
				e.Column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
				e.Column.Resizable = DataGridViewTriState.True;
			}
		}

		void dgvLog_MouseDown(object sender, MouseEventArgs e)
		{
			if (this.dgvLog.HitTest(e.X, e.Y).RowIndex == -1)
			{
				this.dgvLog.ClearSelection();
			}
		}

		void dgvLog_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
		{
			if (this.selectNewItemToolStripMenuItem.Checked)
			{
				this.dgvLog.FirstDisplayedScrollingRowIndex = this.dgvLog.RowCount - 1;
				this.dgvLog.Rows[this.dgvLog.RowCount - 1].Selected = true;
				this.dgvLog.Rows[this.dgvLog.RowCount - 1].Cells[0].Selected = true;
			}
		}

		void filterBox_TextChanged(object sender, EventArgs e)
		{
			OperationLogger.Filter(this.dgvLog, this.filterBox.Text);
		}

		void clearLogToolStripMenuItem_Click(object sender, EventArgs e)
		{
			OperationLogger.Clear();
		}

		void alwaysOnTopToolStripMenuItem_Click(object sender, EventArgs e)
		{
			base.TopMost = !this.alwaysOnTopToolStripMenuItem.Checked;
			this.alwaysOnTopToolStripMenuItem.Checked = !this.alwaysOnTopToolStripMenuItem.Checked;
			this.SaveSettings();
		}

		void selectNewItemToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.selectNewItemToolStripMenuItem.Checked = !this.selectNewItemToolStripMenuItem.Checked;
			this.SaveSettings();
		}

		void exitToolStripMenuItem_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		ToolStripSearchBox filterBox;

		const string APPID_LOGWINDOW = "QTTabBar_OperationLoggerForm";
	}
}
