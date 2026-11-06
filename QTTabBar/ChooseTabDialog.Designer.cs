namespace QTTabBarLib
{
	sealed partial class ChooseTabDialog : global::QTTabBarLib.DpiAwareForm
	{
		protected override void Dispose(bool disposing)
		{
			this.SourceDataObject = null;
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::QTTabBarLib.ChooseTabDialog));
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.chbAll = new global::System.Windows.Forms.CheckBox();
			this.panelBottom = new global::System.Windows.Forms.Panel();
			this.cmbView = new global::System.Windows.Forms.ComboBox();
			this.btnPerform = new global::System.Windows.Forms.Button();
			this.pictureBoxSourceIcon = new global::System.Windows.Forms.PictureBox();
			this.labelSourceInfo = new global::System.Windows.Forms.Label();
			this.labelSourceName = new global::System.Windows.Forms.Label();
			this.toolTip = new global::System.Windows.Forms.ToolTip(this.components);
			this.btnBrowseFolder = new global::System.Windows.Forms.Button();
			this.panelTargetFolders = new global::QTTabBarLib.TableLayoutPanelEx();
			this.panelRight = new global::System.Windows.Forms.Panel();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.panelBottom.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBoxSourceIcon).BeginInit();
			this.panelRight.SuspendLayout();
			this.panel1.SuspendLayout();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.btnCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new global::System.Drawing.Point(423, 24);
			this.btnCancel.Margin = new global::System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new global::System.Drawing.Size(94, 30);
			this.btnCancel.TabIndex = 1;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.chbAll.AutoSize = true;
			this.chbAll.Location = new global::System.Drawing.Point(181, 28);
			this.chbAll.Margin = new global::System.Windows.Forms.Padding(4, 5, 4, 5);
			this.chbAll.Name = "chbAll";
			this.chbAll.Size = new global::System.Drawing.Size(91, 24);
			this.chbAll.TabIndex = 3;
			this.chbAll.Text = "Select all";
			this.chbAll.UseVisualStyleBackColor = true;
			this.chbAll.CheckedChanged += new global::System.EventHandler(this.chbAll_CheckedChanged);
			this.panelBottom.Controls.Add(this.cmbView);
			this.panelBottom.Controls.Add(this.btnPerform);
			this.panelBottom.Controls.Add(this.chbAll);
			this.panelBottom.Controls.Add(this.btnCancel);
			this.panelBottom.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panelBottom.Location = new global::System.Drawing.Point(0, 316);
			this.panelBottom.Margin = new global::System.Windows.Forms.Padding(0);
			this.panelBottom.Name = "panelBottom";
			this.panelBottom.Size = new global::System.Drawing.Size(530, 68);
			this.panelBottom.TabIndex = 1;
			this.panelBottom.Paint += new global::System.Windows.Forms.PaintEventHandler(this.panelBottom_Paint);
			this.cmbView.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbView.FormattingEnabled = true;
			this.cmbView.Location = new global::System.Drawing.Point(15, 21);
			this.cmbView.Margin = new global::System.Windows.Forms.Padding(4);
			this.cmbView.Name = "cmbView";
			this.cmbView.Size = new global::System.Drawing.Size(139, 28);
			this.cmbView.TabIndex = 2;
			this.btnPerform.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnPerform.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.btnPerform.Location = new global::System.Drawing.Point(321, 24);
			this.btnPerform.Margin = new global::System.Windows.Forms.Padding(4, 5, 4, 5);
			this.btnPerform.Name = "btnPerform";
			this.btnPerform.Size = new global::System.Drawing.Size(94, 30);
			this.btnPerform.TabIndex = 0;
			this.btnPerform.Text = "Perform";
			this.btnPerform.UseVisualStyleBackColor = true;
			this.pictureBoxSourceIcon.Location = new global::System.Drawing.Point(78, 14);
			this.pictureBoxSourceIcon.Margin = new global::System.Windows.Forms.Padding(4, 5, 4, 5);
			this.pictureBoxSourceIcon.Name = "pictureBoxSourceIcon";
			this.pictureBoxSourceIcon.Size = new global::System.Drawing.Size(48, 48);
			this.pictureBoxSourceIcon.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBoxSourceIcon.TabIndex = 5;
			this.pictureBoxSourceIcon.TabStop = false;
			this.labelSourceInfo.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.labelSourceInfo.Location = new global::System.Drawing.Point(27, 125);
			this.labelSourceInfo.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelSourceInfo.Name = "labelSourceInfo";
			this.labelSourceInfo.Size = new global::System.Drawing.Size(150, 173);
			this.labelSourceInfo.TabIndex = 7;
			this.labelSourceName.Location = new global::System.Drawing.Point(27, 89);
			this.labelSourceName.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelSourceName.Name = "labelSourceName";
			this.labelSourceName.Size = new global::System.Drawing.Size(150, 36);
			this.labelSourceName.TabIndex = 8;
			this.labelSourceName.TextAlign = global::System.Drawing.ContentAlignment.TopCenter;
			this.btnBrowseFolder.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnBrowseFolder.Location = new global::System.Drawing.Point(225, 4);
			this.btnBrowseFolder.Margin = new global::System.Windows.Forms.Padding(4);
			this.btnBrowseFolder.Name = "btnBrowseFolder";
			this.btnBrowseFolder.Size = new global::System.Drawing.Size(92, 30);
			this.btnBrowseFolder.TabIndex = 2;
			this.btnBrowseFolder.UseVisualStyleBackColor = true;
			this.btnBrowseFolder.Click += new global::System.EventHandler(this.btnBrowseFolder_Click);
			this.panelTargetFolders.AutoScroll = true;
			this.panelTargetFolders.BackColor = global::System.Drawing.SystemColors.Window;
			this.panelTargetFolders.ColumnCount = 1;
			this.panelTargetFolders.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle());
			this.panelTargetFolders.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panelTargetFolders.GrowStyle = global::System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
			this.panelTargetFolders.Location = new global::System.Drawing.Point(0, 38);
			this.panelTargetFolders.Margin = new global::System.Windows.Forms.Padding(0);
			this.panelTargetFolders.Name = "panelTargetFolders";
			this.panelTargetFolders.Padding = new global::System.Windows.Forms.Padding(0, 0, 9, 10);
			this.panelTargetFolders.ParentForm = null;
			this.panelTargetFolders.RowCount = 1;
			this.panelTargetFolders.RowStyles.Add(new global::System.Windows.Forms.RowStyle());
			this.panelTargetFolders.SelectedIndices = (global::System.Collections.Generic.List<int>)componentResourceManager.GetObject("panelTargetFolders.SelectedIndices");
			this.panelTargetFolders.Size = new global::System.Drawing.Size(330, 278);
			this.panelTargetFolders.TabIndex = 0;
			this.panelTargetFolders.ViewMode = global::QTTabBarLib.TableLayoutPanelEx.TableViewMode.Bar;
			this.panelTargetFolders.ItemActivated += new global::System.EventHandler<global::QTTabBarLib.QEventArgs>(this.tableLayoutPanelEx1_ItemActivated);
			this.panelTargetFolders.SelectedItemChanged += new global::System.EventHandler<global::QTTabBarLib.QEventArgs>(this.panelTargetFolders_SelectedItemChanged);
			this.panelRight.Controls.Add(this.panelTargetFolders);
			this.panelRight.Controls.Add(this.panel1);
			this.panelRight.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panelRight.Location = new global::System.Drawing.Point(200, 0);
			this.panelRight.Name = "panelRight";
			this.panelRight.Size = new global::System.Drawing.Size(330, 316);
			this.panelRight.TabIndex = 9;
			this.panel1.Controls.Add(this.btnBrowseFolder);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(330, 38);
			this.panel1.TabIndex = 3;
			this.panel2.Controls.Add(this.pictureBoxSourceIcon);
			this.panel2.Controls.Add(this.labelSourceName);
			this.panel2.Controls.Add(this.labelSourceInfo);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.panel2.Location = new global::System.Drawing.Point(0, 0);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(200, 316);
			this.panel2.TabIndex = 10;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = global::System.Drawing.SystemColors.Control;
			base.CancelButton = this.btnCancel;
			base.ClientSize = new global::System.Drawing.Size(530, 384);
			base.Controls.Add(this.panelRight);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.panelBottom);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.ImeMode = global::System.Windows.Forms.ImeMode.Disable;
			base.Margin = new global::System.Windows.Forms.Padding(4, 5, 4, 5);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(548, 431);
			base.Name = "ChooseTabDialog";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.CopyToTabDialog_FormClosing);
			base.DoubleClick += new global::System.EventHandler(this.CopyToTabDialog_DoubleClick);
			this.panelBottom.ResumeLayout(false);
			this.panelBottom.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBoxSourceIcon).EndInit();
			this.panelRight.ResumeLayout(false);
			this.panel1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		global::System.ComponentModel.IContainer components;

		global::QTTabBarLib.TableLayoutPanelEx panelTargetFolders;

		global::System.Windows.Forms.Button btnCancel;

		global::System.Windows.Forms.CheckBox chbAll;

		global::System.Windows.Forms.Panel panelBottom;

		global::System.Windows.Forms.PictureBox pictureBoxSourceIcon;

		global::System.Windows.Forms.Label labelSourceInfo;

		global::System.Windows.Forms.Label labelSourceName;

		global::System.Windows.Forms.ToolTip toolTip;

		global::System.Windows.Forms.Button btnPerform;

		global::System.Windows.Forms.ComboBox cmbView;

		global::System.Windows.Forms.Button btnBrowseFolder;

		global::System.Windows.Forms.Panel panelRight;

		global::System.Windows.Forms.Panel panel1;

		global::System.Windows.Forms.Panel panel2;
	}
}
