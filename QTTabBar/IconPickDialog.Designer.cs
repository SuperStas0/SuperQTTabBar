namespace QTTabBarLib
{
	partial class IconPickDialog : global::QTTabBarLib.DpiAwareForm
	{
		protected override void Dispose(bool disposing)
		{
			this.DisposeCore();
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			this.btnOK = new global::System.Windows.Forms.Button();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.textBox = new global::System.Windows.Forms.TextBox();
			this.btnBrowse = new global::System.Windows.Forms.Button();
			this.labelPath = new global::System.Windows.Forms.Label();
			this.labelList = new global::System.Windows.Forms.Label();
			this.comboBox = new global::System.Windows.Forms.ComboBox();
			this.listBox = new global::QTTabBarLib.DoubleBufferedListBox();
			base.SuspendLayout();
			this.btnOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnOK.Location = new global::System.Drawing.Point(171, 281);
			this.btnOK.Margin = new global::System.Windows.Forms.Padding(4);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new global::System.Drawing.Size(100, 29);
			this.btnOK.TabIndex = 6;
			this.btnOK.Text = "OK";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new global::System.EventHandler(this.btnOK_Click);
			this.btnCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new global::System.Drawing.Point(279, 281);
			this.btnCancel.Margin = new global::System.Windows.Forms.Padding(4);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new global::System.Drawing.Size(100, 29);
			this.btnCancel.TabIndex = 7;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.textBox.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.textBox.Location = new global::System.Drawing.Point(15, 35);
			this.textBox.Margin = new global::System.Windows.Forms.Padding(4);
			this.textBox.Name = "textBox";
			this.textBox.Size = new global::System.Drawing.Size(261, 27);
			this.textBox.TabIndex = 1;
			this.textBox.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.textBox_KeyPress);
			this.btnBrowse.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnBrowse.Location = new global::System.Drawing.Point(285, 35);
			this.btnBrowse.Margin = new global::System.Windows.Forms.Padding(4);
			this.btnBrowse.Name = "btnBrowse";
			this.btnBrowse.Size = new global::System.Drawing.Size(94, 29);
			this.btnBrowse.TabIndex = 2;
			this.btnBrowse.Text = "&Browse...";
			this.btnBrowse.UseVisualStyleBackColor = true;
			this.btnBrowse.Click += new global::System.EventHandler(this.btnBrowse_Click);
			this.labelPath.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.labelPath.Location = new global::System.Drawing.Point(15, 8);
			this.labelPath.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelPath.Name = "labelPath";
			this.labelPath.Size = new global::System.Drawing.Size(364, 24);
			this.labelPath.TabIndex = 0;
			this.labelPath.Text = "&Look for icons in this file:";
			this.labelList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.labelList.Location = new global::System.Drawing.Point(15, 75);
			this.labelList.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelList.Name = "labelList";
			this.labelList.Size = new global::System.Drawing.Size(364, 24);
			this.labelList.TabIndex = 3;
			this.labelList.Text = "&Select an icon from the list below:";
			this.comboBox.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.comboBox.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox.FormattingEnabled = true;
			this.comboBox.Items.AddRange(new object[]
			{
				"16 x 16",
				"32 x 32",
				"48 x 48",
				"128 x 128"
			});
			this.comboBox.Location = new global::System.Drawing.Point(15, 281);
			this.comboBox.Margin = new global::System.Windows.Forms.Padding(4);
			this.comboBox.Name = "comboBox";
			this.comboBox.Size = new global::System.Drawing.Size(150, 28);
			this.comboBox.TabIndex = 5;
			this.comboBox.SelectedIndexChanged += new global::System.EventHandler(this.comboBox_SelectedIndexChanged);
			this.listBox.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.listBox.ColumnWidth = 32;
			this.listBox.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.listBox.FormattingEnabled = true;
			this.listBox.HorizontalScrollbar = true;
			this.listBox.IntegralHeight = false;
			this.listBox.ItemHeight = 44;
			this.listBox.Location = new global::System.Drawing.Point(15, 102);
			this.listBox.Margin = new global::System.Windows.Forms.Padding(4);
			this.listBox.MultiColumn = true;
			this.listBox.Name = "listBox";
			this.listBox.ScrollAlwaysVisible = true;
			this.listBox.Size = new global::System.Drawing.Size(363, 170);
			this.listBox.TabIndex = 4;
			this.listBox.DrawItem += new global::System.Windows.Forms.DrawItemEventHandler(this.listBox_DrawItem);
			this.listBox.Enter += new global::System.EventHandler(this.listBox_Enter);
			this.listBox.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.listBox_KeyPress);
			this.listBox.MouseDoubleClick += new global::System.Windows.Forms.MouseEventHandler(this.listBox_MouseDoubleClick);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.btnCancel;
			base.ClientSize = new global::System.Drawing.Size(394, 325);
			base.Controls.Add(this.comboBox);
			base.Controls.Add(this.labelList);
			base.Controls.Add(this.labelPath);
			base.Controls.Add(this.btnBrowse);
			base.Controls.Add(this.textBox);
			base.Controls.Add(this.listBox);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOK);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(4, 5, 4, 5);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(412, 372);
			base.Name = "IconPickDialog";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Change Icon";
			base.TopMost = true;
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.IconPickDialogEx_FormClosing);
			base.Load += new global::System.EventHandler(this.IconPickDialog_Load);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		global::System.ComponentModel.IContainer components;

		global::System.Windows.Forms.Button btnOK;

		global::System.Windows.Forms.Button btnCancel;

		global::QTTabBarLib.DoubleBufferedListBox listBox;

		global::System.Windows.Forms.TextBox textBox;

		global::System.Windows.Forms.Button btnBrowse;

		global::System.Windows.Forms.Label labelPath;

		global::System.Windows.Forms.Label labelList;

		global::System.Windows.Forms.ComboBox comboBox;
	}
}
