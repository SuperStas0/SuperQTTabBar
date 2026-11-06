namespace QTTabBarLib
{
	sealed partial class KeyboardShortcutFinder : global::QTTabBarLib.DpiAwareForm
	{
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
			global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new global::System.Windows.Forms.DataGridViewCellStyle();
			this.buttonClose = new global::System.Windows.Forms.Button();
			this.dgvShortcuts = new global::System.Windows.Forms.DataGridView();
			this.textBoxSearch = new global::System.Windows.Forms.TextBox();
			((global::System.ComponentModel.ISupportInitialize)this.dgvShortcuts).BeginInit();
			base.SuspendLayout();
			this.buttonClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.buttonClose.AutoSize = true;
			this.buttonClose.Location = new global::System.Drawing.Point(494, 195);
			this.buttonClose.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.buttonClose.Name = "buttonClose";
			this.buttonClose.Size = new global::System.Drawing.Size(94, 30);
			this.buttonClose.TabIndex = 0;
			this.buttonClose.Text = "Close";
			this.buttonClose.UseVisualStyleBackColor = true;
			this.buttonClose.Click += new global::System.EventHandler(this.buttonClose_Click);
			this.dgvShortcuts.AllowUserToAddRows = false;
			this.dgvShortcuts.AllowUserToDeleteRows = false;
			this.dgvShortcuts.AllowUserToResizeRows = false;
			dataGridViewCellStyle.BackColor = global::System.Drawing.Color.FromArgb(237, 245, 255);
			dataGridViewCellStyle.SelectionBackColor = global::System.Drawing.Color.FromArgb(237, 245, 255);
			this.dgvShortcuts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			this.dgvShortcuts.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.dgvShortcuts.AutoSizeRowsMode = global::System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
			this.dgvShortcuts.BackgroundColor = global::System.Drawing.SystemColors.Window;
			this.dgvShortcuts.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.dgvShortcuts.CellBorderStyle = global::System.Windows.Forms.DataGridViewCellBorderStyle.None;
			this.dgvShortcuts.ColumnHeadersBorderStyle = global::System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
			dataGridViewCellStyle2.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle2.BackColor = global::System.Drawing.SystemColors.Control;
			dataGridViewCellStyle2.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle2.ForeColor = global::System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle2.Padding = new global::System.Windows.Forms.Padding(0, 2, 0, 2);
			dataGridViewCellStyle2.SelectionBackColor = global::System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle2.SelectionForeColor = global::System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle2.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
			this.dgvShortcuts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
			this.dgvShortcuts.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dataGridViewCellStyle3.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle3.BackColor = global::System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			dataGridViewCellStyle3.ForeColor = global::System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.SelectionBackColor = global::System.Drawing.SystemColors.Window;
			dataGridViewCellStyle3.SelectionForeColor = global::System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle3.WrapMode = global::System.Windows.Forms.DataGridViewTriState.False;
			this.dgvShortcuts.DefaultCellStyle = dataGridViewCellStyle3;
			this.dgvShortcuts.ImeMode = global::System.Windows.Forms.ImeMode.Disable;
			this.dgvShortcuts.Location = new global::System.Drawing.Point(0, 0);
			this.dgvShortcuts.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.dgvShortcuts.MultiSelect = false;
			this.dgvShortcuts.Name = "dgvShortcuts";
			this.dgvShortcuts.ReadOnly = true;
			this.dgvShortcuts.RowHeadersVisible = false;
			this.dgvShortcuts.RowTemplate.Height = 21;
			this.dgvShortcuts.Size = new global::System.Drawing.Size(600, 185);
			this.dgvShortcuts.TabIndex = 2;
			this.dgvShortcuts.ColumnHeaderMouseClick += new global::System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvShortcuts_ColumnHeaderMouseClick);
			this.dgvShortcuts.DataBindingComplete += new global::System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvShortcuts_DataBindingComplete);
			this.dgvShortcuts.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.dgvShortcuts_KeyDown);
			this.dgvShortcuts.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.dgvShortcuts_KeyUp);
			this.dgvShortcuts.MouseDown += new global::System.Windows.Forms.MouseEventHandler(this.dgvShortcuts_MouseDown);
			this.textBoxSearch.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.textBoxSearch.Location = new global::System.Drawing.Point(12, 199);
			this.textBoxSearch.Name = "textBoxSearch";
			this.textBoxSearch.Size = new global::System.Drawing.Size(187, 27);
			this.textBoxSearch.TabIndex = 3;
			this.textBoxSearch.TextChanged += new global::System.EventHandler(this.textBoxSearch_TextChanged);
			this.textBoxSearch.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBoxSearch_KeyPress);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(600, 238);
			base.Controls.Add(this.textBoxSearch);
			base.Controls.Add(this.dgvShortcuts);
			base.Controls.Add(this.buttonClose);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(415, 222);
			base.Name = "KeyboardShortcutFinder";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Keyboard Shortcut Finder";
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.KeyboardShortcutFinder_FormClosing);
			base.Load += new global::System.EventHandler(this.KeyboardShortcutFinder_Load);
			base.MouseDown += new global::System.Windows.Forms.MouseEventHandler(this.KeyboardShortcutFinder_MouseDown);
			((global::System.ComponentModel.ISupportInitialize)this.dgvShortcuts).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		global::System.ComponentModel.IContainer components;

		global::System.Windows.Forms.Button buttonClose;

		global::System.Windows.Forms.DataGridView dgvShortcuts;

		global::System.Windows.Forms.TextBox textBoxSearch;
	}
}
