namespace QTTabBarLib
{
	partial class OperationLoggerForm : global::QTTabBarLib.DpiAwareForm
	{
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			this.DisposeCore();
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			this.dgvLog = new global::QTTabBarLib.DataGridViewEx();
			this.menuStrip1 = new global::QTTabBarLib.MenuStripEx();
			this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.alwaysOnTopToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.selectNewItemToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.toolStripSeparator1 = new global::System.Windows.Forms.ToolStripSeparator();
			this.clearLogToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.exitToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			((global::System.ComponentModel.ISupportInitialize)this.dgvLog).BeginInit();
			this.menuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.dgvLog.AllowUserToAddRows = false;
			this.dgvLog.AllowUserToDeleteRows = false;
			this.dgvLog.AllowUserToOrderColumns = true;
			this.dgvLog.AllowUserToResizeRows = false;
			this.dgvLog.AutoSizeColumnsMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnsMode.DisplayedCells;
			this.dgvLog.BackgroundColor = global::System.Drawing.Color.FromArgb(0, 31, 0);
			this.dgvLog.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.dgvLog.CellBorderStyle = global::System.Windows.Forms.DataGridViewCellBorderStyle.None;
			this.dgvLog.ColumnHeadersBorderStyle = global::System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
			this.dgvLog.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle.BackColor = global::System.Drawing.Color.FromArgb(0, 31, 0);
			dataGridViewCellStyle.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle.ForeColor = global::System.Drawing.Color.FromArgb(0, 223, 31);
			dataGridViewCellStyle.SelectionBackColor = global::System.Drawing.Color.Green;
			dataGridViewCellStyle.SelectionForeColor = global::System.Drawing.Color.FromArgb(0, 223, 31);
			dataGridViewCellStyle.WrapMode = global::System.Windows.Forms.DataGridViewTriState.False;
			this.dgvLog.DefaultCellStyle = dataGridViewCellStyle;
			this.dgvLog.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.dgvLog.HomeEndEx = true;
			this.dgvLog.Location = new global::System.Drawing.Point(0, 26);
			this.dgvLog.Name = "dgvLog";
			this.dgvLog.ReadOnly = true;
			this.dgvLog.RowHeadersVisible = false;
			this.dgvLog.RowTemplate.Height = 21;
			this.dgvLog.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvLog.Size = new global::System.Drawing.Size(549, 388);
			this.dgvLog.TabIndex = 0;
			this.dgvLog.CellFormatting += new global::System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvLog_CellFormatting);
			this.dgvLog.ColumnAdded += new global::System.Windows.Forms.DataGridViewColumnEventHandler(this.dgvLog_ColumnAdded);
			this.dgvLog.RowsAdded += new global::System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvLog_RowsAdded);
			this.dgvLog.MouseDown += new global::System.Windows.Forms.MouseEventHandler(this.dgvLog_MouseDown);
			this.menuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.toolStripMenuItem1
			});
			this.menuStrip1.Location = new global::System.Drawing.Point(0, 0);
			this.menuStrip1.Name = "menuStrip1";
			this.menuStrip1.Size = new global::System.Drawing.Size(549, 26);
			this.menuStrip1.TabIndex = 1;
			this.menuStrip1.Text = "menuStrip1";
			this.toolStripMenuItem1.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.alwaysOnTopToolStripMenuItem,
				this.selectNewItemToolStripMenuItem,
				this.toolStripSeparator1,
				this.clearLogToolStripMenuItem,
				this.exitToolStripMenuItem
			});
			this.toolStripMenuItem1.Name = "toolStripMenuItem1";
			this.toolStripMenuItem1.Size = new global::System.Drawing.Size(50, 22);
			this.toolStripMenuItem1.Text = "Tools";
			this.alwaysOnTopToolStripMenuItem.Name = "alwaysOnTopToolStripMenuItem";
			this.alwaysOnTopToolStripMenuItem.Size = new global::System.Drawing.Size(200, 22);
			this.alwaysOnTopToolStripMenuItem.Text = "Always on Top";
			this.alwaysOnTopToolStripMenuItem.Click += new global::System.EventHandler(this.alwaysOnTopToolStripMenuItem_Click);
			this.selectNewItemToolStripMenuItem.Name = "selectNewItemToolStripMenuItem";
			this.selectNewItemToolStripMenuItem.Size = new global::System.Drawing.Size(200, 22);
			this.selectNewItemToolStripMenuItem.Text = "Set new item in view";
			this.selectNewItemToolStripMenuItem.Click += new global::System.EventHandler(this.selectNewItemToolStripMenuItem_Click);
			this.toolStripSeparator1.Name = "toolStripSeparator1";
			this.toolStripSeparator1.Size = new global::System.Drawing.Size(197, 6);
			this.clearLogToolStripMenuItem.Name = "clearLogToolStripMenuItem";
			this.clearLogToolStripMenuItem.Size = new global::System.Drawing.Size(200, 22);
			this.clearLogToolStripMenuItem.Text = "Clear log";
			this.clearLogToolStripMenuItem.Click += new global::System.EventHandler(this.clearLogToolStripMenuItem_Click);
			this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
			this.exitToolStripMenuItem.Size = new global::System.Drawing.Size(200, 22);
			this.exitToolStripMenuItem.Text = "Exit";
			this.exitToolStripMenuItem.Click += new global::System.EventHandler(this.exitToolStripMenuItem_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
			base.ClientSize = new global::System.Drawing.Size(549, 414);
			base.Controls.Add(this.dgvLog);
			base.Controls.Add(this.menuStrip1);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.MainMenuStrip = this.menuStrip1;
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.Name = "OperationLoggerForm";
			base.ShowIcon = false;
			this.Text = "Operation Log";
			base.Load += new global::System.EventHandler(this.OperationLoggerForm_Load);
			((global::System.ComponentModel.ISupportInitialize)this.dgvLog).EndInit();
			this.menuStrip1.ResumeLayout(false);
			this.menuStrip1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		global::System.ComponentModel.IContainer components;

		global::QTTabBarLib.DataGridViewEx dgvLog;

		global::QTTabBarLib.MenuStripEx menuStrip1;

		global::System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;

		global::System.Windows.Forms.ToolStripMenuItem alwaysOnTopToolStripMenuItem;

		global::System.Windows.Forms.ToolStripMenuItem clearLogToolStripMenuItem;

		global::System.Windows.Forms.ToolStripMenuItem selectNewItemToolStripMenuItem;

		global::System.Windows.Forms.ToolStripSeparator toolStripSeparator1;

		global::System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
	}
}
