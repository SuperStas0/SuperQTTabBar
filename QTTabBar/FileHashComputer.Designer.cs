namespace QTTabBarLib
{
	sealed partial class FileHashComputer : global::QTTabBarLib.DpiAwareForm
	{
		protected override void Dispose(bool disposing)
		{
			this.OnDispose();
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.btnOption = new global::System.Windows.Forms.Button();
			this.cmbHashType = new global::System.Windows.Forms.ComboBox();
			this.btnRefresh = new global::System.Windows.Forms.Button();
			this.btnClear = new global::System.Windows.Forms.Button();
			this.btnClose = new global::System.Windows.Forms.Button();
			this.fullPathToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.clearOnCloseToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.alwaysOnTopToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.opacityToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.dgvHash = new global::QTTabBarLib.DataGridViewEx();
			this.clmn1_Icon = new global::System.Windows.Forms.DataGridViewImageColumn();
			this.clmn2_Path = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
			this.clmn3_Hash = new global::QTTabBarLib.DataGridViewProgressBarColumn();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.dgvHash).BeginInit();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.btnOption);
			this.panel1.Controls.Add(this.cmbHashType);
			this.panel1.Controls.Add(this.btnRefresh);
			this.panel1.Controls.Add(this.btnClear);
			this.panel1.Controls.Add(this.btnClose);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 240);
			this.panel1.Margin = new global::System.Windows.Forms.Padding(4);
			this.panel1.Name = "panel1";
			this.panel1.Padding = new global::System.Windows.Forms.Padding(0, 2, 0, 0);
			this.panel1.Size = new global::System.Drawing.Size(380, 75);
			this.panel1.TabIndex = 1;
			this.panel1.Paint += new global::System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
			this.btnOption.Location = new global::System.Drawing.Point(9, 8);
			this.btnOption.Name = "btnOption";
			this.btnOption.Size = new global::System.Drawing.Size(100, 29);
			this.btnOption.TabIndex = 6;
			this.btnOption.Text = "Option";
			this.btnOption.UseVisualStyleBackColor = true;
			this.btnOption.Click += new global::System.EventHandler(this.btnOption_Click);
			this.cmbHashType.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbHashType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbHashType.Items.AddRange(new object[]
			{
				"MD5",
				"SHA-1",
				"SHA-256",
				"SHA-384",
				"SHA-512",
				"XXHash32",
				"XXHash64"
			});
			this.cmbHashType.Location = new global::System.Drawing.Point(124, 9);
			this.cmbHashType.Margin = new global::System.Windows.Forms.Padding(4);
			this.cmbHashType.Name = "cmbHashType";
			this.cmbHashType.Size = new global::System.Drawing.Size(150, 28);
			this.cmbHashType.TabIndex = 2;
			this.btnRefresh.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnRefresh.Location = new global::System.Drawing.Point(282, 8);
			this.btnRefresh.Margin = new global::System.Windows.Forms.Padding(4);
			this.btnRefresh.Name = "btnRefresh";
			this.btnRefresh.Size = new global::System.Drawing.Size(94, 29);
			this.btnRefresh.TabIndex = 3;
			this.btnRefresh.UseVisualStyleBackColor = true;
			this.btnRefresh.Click += new global::System.EventHandler(this.btnRefresh_Click);
			this.btnClear.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnClear.Location = new global::System.Drawing.Point(181, 42);
			this.btnClear.Margin = new global::System.Windows.Forms.Padding(4);
			this.btnClear.Name = "btnClear";
			this.btnClear.Size = new global::System.Drawing.Size(94, 29);
			this.btnClear.TabIndex = 4;
			this.btnClear.Text = "Clear";
			this.btnClear.UseVisualStyleBackColor = true;
			this.btnClear.Click += new global::System.EventHandler(this.buttonClear_Click);
			this.btnClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnClose.Location = new global::System.Drawing.Point(282, 42);
			this.btnClose.Margin = new global::System.Windows.Forms.Padding(4);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new global::System.Drawing.Size(94, 29);
			this.btnClose.TabIndex = 5;
			this.btnClose.Text = "Close";
			this.btnClose.UseVisualStyleBackColor = true;
			this.btnClose.Click += new global::System.EventHandler(this.buttonClose_Click);
			this.fullPathToolStripMenuItem.Name = "fullPathToolStripMenuItem";
			this.fullPathToolStripMenuItem.Size = new global::System.Drawing.Size(153, 22);
			this.fullPathToolStripMenuItem.Text = "fullPath";
			this.clearOnCloseToolStripMenuItem.Name = "clearOnCloseToolStripMenuItem";
			this.clearOnCloseToolStripMenuItem.Size = new global::System.Drawing.Size(153, 22);
			this.clearOnCloseToolStripMenuItem.Text = "clearOnClose";
			this.alwaysOnTopToolStripMenuItem.Name = "alwaysOnTopToolStripMenuItem";
			this.alwaysOnTopToolStripMenuItem.Size = new global::System.Drawing.Size(153, 22);
			this.alwaysOnTopToolStripMenuItem.Text = "alwaysOnTop";
			this.opacityToolStripMenuItem.Name = "opacityToolStripMenuItem";
			this.opacityToolStripMenuItem.Size = new global::System.Drawing.Size(153, 22);
			this.opacityToolStripMenuItem.Text = "opacity";
			this.dgvHash.AllowUserToAddRows = false;
			this.dgvHash.AllowUserToResizeRows = false;
			this.dgvHash.BackgroundColor = global::System.Drawing.SystemColors.Window;
			this.dgvHash.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.dgvHash.ColumnHeadersBorderStyle = global::System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
			this.dgvHash.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvHash.Columns.AddRange(new global::System.Windows.Forms.DataGridViewColumn[]
			{
				this.clmn1_Icon,
				this.clmn2_Path,
				this.clmn3_Hash
			});
			this.dgvHash.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.dgvHash.GridColor = global::System.Drawing.SystemColors.ControlLight;
			this.dgvHash.HomeEndEx = false;
			this.dgvHash.Location = new global::System.Drawing.Point(0, 0);
			this.dgvHash.Margin = new global::System.Windows.Forms.Padding(4);
			this.dgvHash.Name = "dgvHash";
			this.dgvHash.ReadOnly = true;
			this.dgvHash.RowHeadersVisible = false;
			this.dgvHash.RowTemplate.Height = 21;
			this.dgvHash.Size = new global::System.Drawing.Size(380, 240);
			this.dgvHash.TabIndex = 0;
			this.dgvHash.CellMouseDoubleClick += new global::System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dataGridView1_CellMouseDoubleClick);
			this.dgvHash.CellStateChanged += new global::System.Windows.Forms.DataGridViewCellStateChangedEventHandler(this.dataGridView1_CellStateChanged);
			this.dgvHash.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
			this.dgvHash.MouseDown += new global::System.Windows.Forms.MouseEventHandler(this.dataGridView1_MouseDown);
			this.clmn1_Icon.HeaderText = "";
			this.clmn1_Icon.Name = "clmn1_Icon";
			this.clmn1_Icon.ReadOnly = true;
			this.clmn1_Icon.Resizable = global::System.Windows.Forms.DataGridViewTriState.False;
			this.clmn1_Icon.Width = 18;
			this.clmn2_Path.AutoSizeMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
			this.clmn2_Path.HeaderText = "Path";
			this.clmn2_Path.MinimumWidth = 80;
			this.clmn2_Path.Name = "clmn2_Path";
			this.clmn2_Path.ReadOnly = true;
			this.clmn3_Hash.AutoSizeMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
			this.clmn3_Hash.HeaderText = "Hash";
			this.clmn3_Hash.MinimumWidth = 200;
			this.clmn3_Hash.Name = "clmn3_Hash";
			this.clmn3_Hash.ReadOnly = true;
			this.clmn3_Hash.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
			this.clmn3_Hash.Width = 200;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(380, 315);
			base.Controls.Add(this.dgvHash);
			base.Controls.Add(this.panel1);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(4);
			this.MinimumSize = new global::System.Drawing.Size(398, 239);
			base.Name = "FileHashComputer";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.fileHashComputer_FormClosing);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.dgvHash).EndInit();
			base.ResumeLayout(false);
		}

		global::System.ComponentModel.IContainer components;

		global::System.Windows.Forms.Panel panel1;

		global::System.Windows.Forms.Button btnClose;

		global::System.Windows.Forms.Button btnClear;

		global::QTTabBarLib.DataGridViewEx dgvHash;

		global::System.Windows.Forms.Button btnRefresh;

		global::System.Windows.Forms.ComboBox cmbHashType;

		global::System.Windows.Forms.ToolStripMenuItem fullPathToolStripMenuItem;

		global::System.Windows.Forms.ToolStripMenuItem clearOnCloseToolStripMenuItem;

		global::System.Windows.Forms.ToolStripMenuItem alwaysOnTopToolStripMenuItem;

		global::System.Windows.Forms.ToolStripMenuItem opacityToolStripMenuItem;

		global::System.Windows.Forms.DataGridViewImageColumn clmn1_Icon;

		global::System.Windows.Forms.DataGridViewTextBoxColumn clmn2_Path;

		global::QTTabBarLib.DataGridViewProgressBarColumn clmn3_Hash;

		global::System.Windows.Forms.Button btnOption;
	}
}
