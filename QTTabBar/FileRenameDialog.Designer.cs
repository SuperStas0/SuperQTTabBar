namespace QTTabBarLib
{
	sealed partial class FileRenameDialog : global::System.Windows.Forms.Form
	{
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			this.OnDispose();
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.btnReplace = new global::System.Windows.Forms.Button();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.lblFind = new global::System.Windows.Forms.Label();
			this.lblReplaceWith = new global::System.Windows.Forms.Label();
			this.cmbFind = new global::System.Windows.Forms.ComboBox();
			this.cmbReplaceWith = new global::System.Windows.Forms.ComboBox();
			this.gbOptions = new global::System.Windows.Forms.GroupBox();
			this.chbRegEx = new global::System.Windows.Forms.CheckBox();
			this.chbCase = new global::System.Windows.Forms.CheckBox();
			this.lblSubDir = new global::System.Windows.Forms.Label();
			this.nudSubDir = new global::System.Windows.Forms.NumericUpDown();
			this.chbSubDir = new global::System.Windows.Forms.CheckBox();
			this.statusStrip = new global::System.Windows.Forms.StatusStrip();
			this.statusLabel = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.resultStatusLabel = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.slTime = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.lblCurrentFolder = new global::System.Windows.Forms.Label();
			this.gbScope = new global::System.Windows.Forms.GroupBox();
			this.rbScopeSelection = new global::System.Windows.Forms.RadioButton();
			this.rbScopeAll = new global::System.Windows.Forms.RadioButton();
			this.gbTarget = new global::System.Windows.Forms.GroupBox();
			this.cmbTarget = new global::QTTabBarLib.AutoWidthComboBox();
			this.toolTip = new global::System.Windows.Forms.ToolTip(this.components);
			this.gbCollision = new global::System.Windows.Forms.GroupBox();
			this.rbCollisionConfirm = new global::System.Windows.Forms.RadioButton();
			this.rbCollisionKeepNewer = new global::System.Windows.Forms.RadioButton();
			this.rbCollisionRename = new global::System.Windows.Forms.RadioButton();
			this.tableLayoutPanel1 = new global::System.Windows.Forms.TableLayoutPanel();
			this.cgbNumber = new global::QTTabBarLib.CheckableGroupBox();
			this.chbResetNumInFolder = new global::System.Windows.Forms.CheckBox();
			this.nudIncrement = new global::System.Windows.Forms.NumericUpDown();
			this.nudStart = new global::System.Windows.Forms.NumericUpDown();
			this.lblConsecutiveDiff = new global::System.Windows.Forms.Label();
			this.lblConsecutiveStart = new global::System.Windows.Forms.Label();
			this.panel3 = new global::System.Windows.Forms.Panel();
			this.btnFindRegexSample = new global::System.Windows.Forms.Button();
			this.btnReplaceRegexSample = new global::System.Windows.Forms.Button();
			this.tabControl = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::QTTabBarLib.TabPageEx();
			this.tabPage2 = new global::QTTabBarLib.TabPageEx();
			this.tbNameList = new global::System.Windows.Forms.TextBox();
			this.tableLayoutPanel2 = new global::System.Windows.Forms.TableLayoutPanel();
			this.gbListOptions = new global::System.Windows.Forms.GroupBox();
			this.chbListPreserveExt = new global::System.Windows.Forms.CheckBox();
			this.chbListRegex = new global::System.Windows.Forms.CheckBox();
			this.chbListCase = new global::System.Windows.Forms.CheckBox();
			this.gbListScope = new global::System.Windows.Forms.GroupBox();
			this.rbListScopeSelection = new global::System.Windows.Forms.RadioButton();
			this.rbListScopeAll = new global::System.Windows.Forms.RadioButton();
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.btnListCancel = new global::System.Windows.Forms.Button();
			this.btnListRename = new global::System.Windows.Forms.Button();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.lblNameList = new global::System.Windows.Forms.Label();
			this.lblListFind = new global::System.Windows.Forms.Label();
			this.cmbListFind = new global::System.Windows.Forms.ComboBox();
			this.btnListReplaceRegexSample = new global::System.Windows.Forms.Button();
			this.btnListFindRegexSample = new global::System.Windows.Forms.Button();
			this.pathLabel = new global::QTTabBarLib.PathLabel();
			this.lvResult = new global::QTTabBarLib.DoubleBufferedListView();
			this.clmnOldName = new global::System.Windows.Forms.ColumnHeader();
			this.clmnNewName = new global::System.Windows.Forms.ColumnHeader();
			this.clmnFolder = new global::System.Windows.Forms.ColumnHeader();
			this.clmnWriteTime = new global::System.Windows.Forms.ColumnHeader();
			this.clmnCreateTime = new global::System.Windows.Forms.ColumnHeader();
			this.clmnSize = new global::System.Windows.Forms.ColumnHeader();
			this.clmnType = new global::System.Windows.Forms.ColumnHeader();
			this.menuStrip = new global::System.Windows.Forms.MenuStrip();
			this.tsmiFile = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiOpen = new global::System.Windows.Forms.ToolStripMenuItem();
			this.refreshToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiUndo = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiClose = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiOptions = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiFollowNav = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiTopMost = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiPresets = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiChangeExtByBatch = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiChangeExtByBatchAll = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiToLower = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiToUpper = new global::System.Windows.Forms.ToolStripMenuItem();
			this.tsmiPascal = new global::System.Windows.Forms.ToolStripMenuItem();
			this.splitContainer = new global::System.Windows.Forms.SplitContainer();
			this.gbOptions.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nudSubDir).BeginInit();
			this.statusStrip.SuspendLayout();
			this.gbScope.SuspendLayout();
			this.gbTarget.SuspendLayout();
			this.gbCollision.SuspendLayout();
			this.tableLayoutPanel1.SuspendLayout();
			this.cgbNumber.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nudIncrement).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.nudStart).BeginInit();
			this.panel3.SuspendLayout();
			this.tabControl.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.tabPage2.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			this.gbListOptions.SuspendLayout();
			this.gbListScope.SuspendLayout();
			this.panel1.SuspendLayout();
			this.menuStrip.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer).BeginInit();
			this.splitContainer.Panel1.SuspendLayout();
			this.splitContainer.Panel2.SuspendLayout();
			this.splitContainer.SuspendLayout();
			base.SuspendLayout();
			this.btnReplace.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnReplace.Enabled = false;
			this.btnReplace.Location = new global::System.Drawing.Point(77, 16);
			this.btnReplace.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btnReplace.Name = "btnReplace";
			this.btnReplace.Size = new global::System.Drawing.Size(120, 29);
			this.btnReplace.TabIndex = 0;
			this.btnReplace.Text = "Replace";
			this.btnReplace.UseVisualStyleBackColor = true;
			this.btnReplace.Click += new global::System.EventHandler(this.btnReplace_Click);
			this.btnCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new global::System.Drawing.Point(77, 53);
			this.btnCancel.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new global::System.Drawing.Size(120, 29);
			this.btnCancel.TabIndex = 2;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.lblFind.AutoSize = true;
			this.lblFind.Location = new global::System.Drawing.Point(11, 18);
			this.lblFind.Name = "lblFind";
			this.lblFind.Size = new global::System.Drawing.Size(40, 20);
			this.lblFind.TabIndex = 0;
			this.lblFind.Text = "Find:";
			this.lblReplaceWith.AutoSize = true;
			this.lblReplaceWith.Location = new global::System.Drawing.Point(11, 51);
			this.lblReplaceWith.Name = "lblReplaceWith";
			this.lblReplaceWith.Size = new global::System.Drawing.Size(97, 20);
			this.lblReplaceWith.TabIndex = 3;
			this.lblReplaceWith.Text = "Replace with:";
			this.cmbFind.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbFind.AutoCompleteSource = global::System.Windows.Forms.AutoCompleteSource.CustomSource;
			this.cmbFind.FormattingEnabled = true;
			this.cmbFind.Location = new global::System.Drawing.Point(114, 15);
			this.cmbFind.Name = "cmbFind";
			this.cmbFind.Size = new global::System.Drawing.Size(269, 28);
			this.cmbFind.TabIndex = 1;
			this.cmbFind.TextChanged += new global::System.EventHandler(this.cmbFind_TextChanged);
			this.cmbFind.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.comboBoxes_KeyDown);
			this.cmbReplaceWith.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbReplaceWith.AutoCompleteSource = global::System.Windows.Forms.AutoCompleteSource.CustomSource;
			this.cmbReplaceWith.FormattingEnabled = true;
			this.cmbReplaceWith.Location = new global::System.Drawing.Point(114, 48);
			this.cmbReplaceWith.Name = "cmbReplaceWith";
			this.cmbReplaceWith.Size = new global::System.Drawing.Size(269, 28);
			this.cmbReplaceWith.TabIndex = 4;
			this.cmbReplaceWith.TextChanged += new global::System.EventHandler(this.cmbReplaceWith_TextChanged);
			this.cmbReplaceWith.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.comboBoxes_KeyDown);
			this.gbOptions.Controls.Add(this.chbRegEx);
			this.gbOptions.Controls.Add(this.chbCase);
			this.gbOptions.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.gbOptions.Location = new global::System.Drawing.Point(3, 3);
			this.gbOptions.Name = "gbOptions";
			this.gbOptions.Size = new global::System.Drawing.Size(200, 85);
			this.gbOptions.TabIndex = 0;
			this.gbOptions.TabStop = false;
			this.gbOptions.Text = "Options";
			this.chbRegEx.AutoSize = true;
			this.chbRegEx.Location = new global::System.Drawing.Point(15, 47);
			this.chbRegEx.Name = "chbRegEx";
			this.chbRegEx.Size = new global::System.Drawing.Size(156, 24);
			this.chbRegEx.TabIndex = 1;
			this.chbRegEx.Text = "Regular Expression";
			this.chbRegEx.UseVisualStyleBackColor = true;
			this.chbRegEx.CheckedChanged += new global::System.EventHandler(this.chbRegEx_CheckedChanged);
			this.chbCase.AutoSize = true;
			this.chbCase.Location = new global::System.Drawing.Point(15, 22);
			this.chbCase.Name = "chbCase";
			this.chbCase.Size = new global::System.Drawing.Size(122, 24);
			this.chbCase.TabIndex = 0;
			this.chbCase.Text = "Case sensitive";
			this.chbCase.UseVisualStyleBackColor = true;
			this.chbCase.CheckedChanged += new global::System.EventHandler(this.chbCase_CheckedChanged);
			this.lblSubDir.AutoSize = true;
			this.lblSubDir.Enabled = false;
			this.lblSubDir.Location = new global::System.Drawing.Point(12, 79);
			this.lblSubDir.Name = "lblSubDir";
			this.lblSubDir.Size = new global::System.Drawing.Size(50, 20);
			this.lblSubDir.TabIndex = 2;
			this.lblSubDir.Text = "Depth";
			this.lblSubDir.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			this.nudSubDir.Enabled = false;
			this.nudSubDir.Location = new global::System.Drawing.Point(108, 77);
			global::System.Windows.Forms.NumericUpDown numericUpDown = this.nudSubDir;
			int[] array = new int[4];
			array[0] = 64;
			numericUpDown.Maximum = new decimal(array);
			this.nudSubDir.Name = "nudSubDir";
			this.nudSubDir.Size = new global::System.Drawing.Size(56, 27);
			this.nudSubDir.TabIndex = 3;
			this.nudSubDir.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.nudSubDir.ValueChanged += new global::System.EventHandler(this.nuds_ValueChanged);
			this.chbSubDir.AutoSize = true;
			this.chbSubDir.Location = new global::System.Drawing.Point(15, 49);
			this.chbSubDir.Name = "chbSubDir";
			this.chbSubDir.Size = new global::System.Drawing.Size(119, 24);
			this.chbSubDir.TabIndex = 1;
			this.chbSubDir.Text = "Sub directory";
			this.chbSubDir.UseVisualStyleBackColor = true;
			this.chbSubDir.CheckedChanged += new global::System.EventHandler(this.chbSubDir_CheckedChanged);
			this.statusStrip.ImageScalingSize = new global::System.Drawing.Size(20, 20);
			this.statusStrip.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.statusLabel,
				this.resultStatusLabel,
				this.slTime
			});
			this.statusStrip.Location = new global::System.Drawing.Point(0, 540);
			this.statusStrip.Name = "statusStrip";
			this.statusStrip.Size = new global::System.Drawing.Size(1173, 22);
			this.statusStrip.TabIndex = 12;
			this.statusStrip.Text = "statusStrip1";
			this.statusLabel.Name = "statusLabel";
			this.statusLabel.Size = new global::System.Drawing.Size(1158, 16);
			this.statusLabel.Spring = true;
			this.statusLabel.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.resultStatusLabel.Name = "resultStatusLabel";
			this.resultStatusLabel.Size = new global::System.Drawing.Size(0, 16);
			this.slTime.Name = "slTime";
			this.slTime.Size = new global::System.Drawing.Size(0, 16);
			this.lblCurrentFolder.AutoEllipsis = true;
			this.lblCurrentFolder.AutoSize = true;
			this.lblCurrentFolder.Location = new global::System.Drawing.Point(10, 15);
			this.lblCurrentFolder.Name = "lblCurrentFolder";
			this.lblCurrentFolder.Size = new global::System.Drawing.Size(110, 20);
			this.lblCurrentFolder.TabIndex = 0;
			this.lblCurrentFolder.Text = "Current Folder: ";
			this.lblCurrentFolder.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lblCurrentFolder.UseMnemonic = false;
			this.gbScope.Controls.Add(this.rbScopeSelection);
			this.gbScope.Controls.Add(this.rbScopeAll);
			this.gbScope.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.gbScope.Location = new global::System.Drawing.Point(209, 3);
			this.gbScope.Name = "gbScope";
			this.gbScope.Size = new global::System.Drawing.Size(200, 85);
			this.gbScope.TabIndex = 1;
			this.gbScope.TabStop = false;
			this.gbScope.Text = "Scope";
			this.rbScopeSelection.AutoSize = true;
			this.rbScopeSelection.Checked = true;
			this.rbScopeSelection.Location = new global::System.Drawing.Point(15, 47);
			this.rbScopeSelection.Name = "rbScopeSelection";
			this.rbScopeSelection.Size = new global::System.Drawing.Size(127, 24);
			this.rbScopeSelection.TabIndex = 1;
			this.rbScopeSelection.TabStop = true;
			this.rbScopeSelection.Text = "Selected items";
			this.rbScopeSelection.UseVisualStyleBackColor = true;
			this.rbScopeAll.AutoSize = true;
			this.rbScopeAll.Location = new global::System.Drawing.Point(15, 22);
			this.rbScopeAll.Name = "rbScopeAll";
			this.rbScopeAll.Size = new global::System.Drawing.Size(133, 24);
			this.rbScopeAll.TabIndex = 0;
			this.rbScopeAll.Text = "All in the folder";
			this.rbScopeAll.UseVisualStyleBackColor = true;
			this.rbScopeAll.CheckedChanged += new global::System.EventHandler(this.rbScopeAll_CheckedChanged);
			this.gbTarget.Controls.Add(this.cmbTarget);
			this.gbTarget.Controls.Add(this.chbSubDir);
			this.gbTarget.Controls.Add(this.nudSubDir);
			this.gbTarget.Controls.Add(this.lblSubDir);
			this.gbTarget.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.gbTarget.Location = new global::System.Drawing.Point(209, 94);
			this.gbTarget.Name = "gbTarget";
			this.gbTarget.Size = new global::System.Drawing.Size(200, 114);
			this.gbTarget.TabIndex = 3;
			this.gbTarget.TabStop = false;
			this.gbTarget.Text = "Target";
			this.cmbTarget.Disableds = null;
			this.cmbTarget.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbTarget.FormattingEnabled = true;
			this.cmbTarget.Location = new global::System.Drawing.Point(15, 19);
			this.cmbTarget.Name = "cmbTarget";
			this.cmbTarget.Size = new global::System.Drawing.Size(149, 28);
			this.cmbTarget.TabIndex = 0;
			this.cmbTarget.SelectedIndexChanged += new global::System.EventHandler(this.cmbTarget_SelectedIndexChanged);
			this.gbCollision.Controls.Add(this.rbCollisionConfirm);
			this.gbCollision.Controls.Add(this.rbCollisionKeepNewer);
			this.gbCollision.Controls.Add(this.rbCollisionRename);
			this.gbCollision.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.gbCollision.Location = new global::System.Drawing.Point(3, 94);
			this.gbCollision.Name = "gbCollision";
			this.gbCollision.Size = new global::System.Drawing.Size(200, 114);
			this.gbCollision.TabIndex = 2;
			this.gbCollision.TabStop = false;
			this.gbCollision.Text = "Collision";
			this.rbCollisionConfirm.AutoSize = true;
			this.rbCollisionConfirm.Checked = true;
			this.rbCollisionConfirm.Location = new global::System.Drawing.Point(14, 22);
			this.rbCollisionConfirm.Name = "rbCollisionConfirm";
			this.rbCollisionConfirm.Size = new global::System.Drawing.Size(83, 24);
			this.rbCollisionConfirm.TabIndex = 0;
			this.rbCollisionConfirm.TabStop = true;
			this.rbCollisionConfirm.Text = "Confirm";
			this.rbCollisionConfirm.UseVisualStyleBackColor = true;
			this.rbCollisionKeepNewer.AutoSize = true;
			this.rbCollisionKeepNewer.Location = new global::System.Drawing.Point(14, 72);
			this.rbCollisionKeepNewer.Name = "rbCollisionKeepNewer";
			this.rbCollisionKeepNewer.Size = new global::System.Drawing.Size(108, 24);
			this.rbCollisionKeepNewer.TabIndex = 2;
			this.rbCollisionKeepNewer.Text = "Keep newer";
			this.rbCollisionKeepNewer.UseVisualStyleBackColor = true;
			this.rbCollisionRename.AutoSize = true;
			this.rbCollisionRename.Location = new global::System.Drawing.Point(14, 47);
			this.rbCollisionRename.Name = "rbCollisionRename";
			this.rbCollisionRename.Size = new global::System.Drawing.Size(171, 24);
			this.rbCollisionRename.TabIndex = 1;
			this.rbCollisionRename.Text = "Rename with number";
			this.rbCollisionRename.UseVisualStyleBackColor = true;
			this.tableLayoutPanel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tableLayoutPanel1.ColumnCount = 2;
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel1.Controls.Add(this.gbOptions, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.gbTarget, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.gbCollision, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.gbScope, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.cgbNumber, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.panel3, 1, 2);
			this.tableLayoutPanel1.Location = new global::System.Drawing.Point(6, 89);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 3;
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Percent, 26.85715f));
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Percent, 35.42857f));
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Percent, 37.71428f));
			this.tableLayoutPanel1.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Absolute, 20f));
			this.tableLayoutPanel1.Size = new global::System.Drawing.Size(412, 340);
			this.tableLayoutPanel1.TabIndex = 8;
			this.cgbNumber.Checked = true;
			this.cgbNumber.Controls.Add(this.chbResetNumInFolder);
			this.cgbNumber.Controls.Add(this.nudIncrement);
			this.cgbNumber.Controls.Add(this.nudStart);
			this.cgbNumber.Controls.Add(this.lblConsecutiveDiff);
			this.cgbNumber.Controls.Add(this.lblConsecutiveStart);
			this.cgbNumber.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.cgbNumber.Location = new global::System.Drawing.Point(3, 214);
			this.cgbNumber.Name = "cgbNumber";
			this.cgbNumber.Size = new global::System.Drawing.Size(200, 123);
			this.cgbNumber.TabIndex = 4;
			this.cgbNumber.Text = "Se&quential number";
			this.cgbNumber.UseMnemonic = true;
			this.cgbNumber.CheckedChanged += new global::System.EventHandler(this.cgbNumber_CheckedChanged);
			this.chbResetNumInFolder.AutoSize = true;
			this.chbResetNumInFolder.Location = new global::System.Drawing.Point(18, 90);
			this.chbResetNumInFolder.Name = "chbResetNumInFolder";
			this.chbResetNumInFolder.Size = new global::System.Drawing.Size(166, 24);
			this.chbResetNumInFolder.TabIndex = 4;
			this.chbResetNumInFolder.Text = "Reset in every folder";
			this.chbResetNumInFolder.UseVisualStyleBackColor = true;
			this.chbResetNumInFolder.CheckedChanged += new global::System.EventHandler(this.chbResetNumInFolder_CheckedChanged);
			this.nudIncrement.Location = new global::System.Drawing.Point(110, 61);
			global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.nudIncrement;
			int[] array2 = new int[4];
			array2[0] = 127;
			numericUpDown2.Maximum = new decimal(array2);
			this.nudIncrement.Minimum = new decimal(new int[]
			{
				128,
				0,
				0,
				int.MinValue
			});
			this.nudIncrement.Name = "nudIncrement";
			this.nudIncrement.Size = new global::System.Drawing.Size(61, 27);
			this.nudIncrement.TabIndex = 3;
			this.nudIncrement.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.nudIncrement;
			int[] array3 = new int[4];
			array3[0] = 1;
			numericUpDown3.Value = new decimal(array3);
			this.nudIncrement.ValueChanged += new global::System.EventHandler(this.nuds_ValueChanged);
			this.nudStart.Location = new global::System.Drawing.Point(110, 32);
			global::System.Windows.Forms.NumericUpDown numericUpDown4 = this.nudStart;
			int[] array4 = new int[4];
			array4[0] = 32767;
			numericUpDown4.Maximum = new decimal(array4);
			this.nudStart.Minimum = new decimal(new int[]
			{
				32768,
				0,
				0,
				int.MinValue
			});
			this.nudStart.Name = "nudStart";
			this.nudStart.Size = new global::System.Drawing.Size(61, 27);
			this.nudStart.TabIndex = 1;
			this.nudStart.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.nudStart.ValueChanged += new global::System.EventHandler(this.nuds_ValueChanged);
			this.lblConsecutiveDiff.AutoSize = true;
			this.lblConsecutiveDiff.Location = new global::System.Drawing.Point(15, 63);
			this.lblConsecutiveDiff.Name = "lblConsecutiveDiff";
			this.lblConsecutiveDiff.Size = new global::System.Drawing.Size(75, 20);
			this.lblConsecutiveDiff.TabIndex = 2;
			this.lblConsecutiveDiff.Text = "Increment";
			this.lblConsecutiveStart.AutoSize = true;
			this.lblConsecutiveStart.Location = new global::System.Drawing.Point(15, 34);
			this.lblConsecutiveStart.Name = "lblConsecutiveStart";
			this.lblConsecutiveStart.Size = new global::System.Drawing.Size(40, 20);
			this.lblConsecutiveStart.TabIndex = 0;
			this.lblConsecutiveStart.Text = "Start";
			this.panel3.Controls.Add(this.btnCancel);
			this.panel3.Controls.Add(this.btnReplace);
			this.panel3.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel3.Location = new global::System.Drawing.Point(209, 214);
			this.panel3.Name = "panel3";
			this.panel3.Size = new global::System.Drawing.Size(200, 123);
			this.panel3.TabIndex = 5;
			this.btnFindRegexSample.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnFindRegexSample.AutoSize = true;
			this.btnFindRegexSample.Enabled = false;
			this.btnFindRegexSample.Location = new global::System.Drawing.Point(385, 14);
			this.btnFindRegexSample.Name = "btnFindRegexSample";
			this.btnFindRegexSample.Size = new global::System.Drawing.Size(29, 30);
			this.btnFindRegexSample.TabIndex = 2;
			this.btnFindRegexSample.Text = ">";
			this.btnFindRegexSample.UseVisualStyleBackColor = true;
			this.btnFindRegexSample.Click += new global::System.EventHandler(this.btnFindRegexSample_Click);
			this.btnReplaceRegexSample.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnReplaceRegexSample.AutoSize = true;
			this.btnReplaceRegexSample.Enabled = false;
			this.btnReplaceRegexSample.Location = new global::System.Drawing.Point(385, 47);
			this.btnReplaceRegexSample.Name = "btnReplaceRegexSample";
			this.btnReplaceRegexSample.Size = new global::System.Drawing.Size(29, 30);
			this.btnReplaceRegexSample.TabIndex = 5;
			this.btnReplaceRegexSample.Text = ">";
			this.btnReplaceRegexSample.UseVisualStyleBackColor = true;
			this.btnReplaceRegexSample.Click += new global::System.EventHandler(this.btnReplaceRegexSample_Click);
			this.tabControl.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tabControl.Controls.Add(this.tabPage1);
			this.tabControl.Controls.Add(this.tabPage2);
			this.tabControl.Location = new global::System.Drawing.Point(4, 46);
			this.tabControl.Margin = new global::System.Windows.Forms.Padding(0, 3, 3, 3);
			this.tabControl.Name = "tabControl";
			this.tabControl.SelectedIndex = 0;
			this.tabControl.Size = new global::System.Drawing.Size(432, 462);
			this.tabControl.TabIndex = 2;
			this.tabControl.SelectedIndexChanged += new global::System.EventHandler(this.tabControl1_SelectedIndexChanged);
			this.tabPage1.Controls.Add(this.lblFind);
			this.tabPage1.Controls.Add(this.lblReplaceWith);
			this.tabPage1.Controls.Add(this.cmbFind);
			this.tabPage1.Controls.Add(this.tableLayoutPanel1);
			this.tabPage1.Controls.Add(this.cmbReplaceWith);
			this.tabPage1.Controls.Add(this.btnReplaceRegexSample);
			this.tabPage1.Controls.Add(this.btnFindRegexSample);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 29);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(424, 429);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Replace";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.tabPage2.Controls.Add(this.tbNameList);
			this.tabPage2.Controls.Add(this.tableLayoutPanel2);
			this.tabPage2.Controls.Add(this.lblNameList);
			this.tabPage2.Controls.Add(this.lblListFind);
			this.tabPage2.Controls.Add(this.cmbListFind);
			this.tabPage2.Controls.Add(this.btnListReplaceRegexSample);
			this.tabPage2.Controls.Add(this.btnListFindRegexSample);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 25);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(424, 437);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "List";
			this.tabPage2.UseVisualStyleBackColor = true;
			this.tbNameList.AcceptsReturn = true;
			this.tbNameList.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbNameList.Location = new global::System.Drawing.Point(9, 82);
			this.tbNameList.Multiline = true;
			this.tbNameList.Name = "tbNameList";
			this.tbNameList.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			this.tbNameList.Size = new global::System.Drawing.Size(408, 115);
			this.tbNameList.TabIndex = 3;
			this.tbNameList.WordWrap = false;
			this.tbNameList.TextChanged += new global::System.EventHandler(this.tbNameList_TextChanged);
			this.tbNameList.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tbNameList_KeyDown);
			this.tableLayoutPanel2.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tableLayoutPanel2.ColumnCount = 2;
			this.tableLayoutPanel2.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel2.ColumnStyles.Add(new global::System.Windows.Forms.ColumnStyle(global::System.Windows.Forms.SizeType.Percent, 50f));
			this.tableLayoutPanel2.Controls.Add(this.gbListOptions, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.gbListScope, 1, 0);
			this.tableLayoutPanel2.Controls.Add(this.panel1, 1, 1);
			this.tableLayoutPanel2.Controls.Add(this.panel2, 0, 1);
			this.tableLayoutPanel2.Location = new global::System.Drawing.Point(6, 210);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 2;
			this.tableLayoutPanel2.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Percent, 50.67265f));
			this.tableLayoutPanel2.RowStyles.Add(new global::System.Windows.Forms.RowStyle(global::System.Windows.Forms.SizeType.Percent, 49.32735f));
			this.tableLayoutPanel2.Size = new global::System.Drawing.Size(412, 225);
			this.tableLayoutPanel2.TabIndex = 10;
			this.gbListOptions.Controls.Add(this.chbListPreserveExt);
			this.gbListOptions.Controls.Add(this.chbListRegex);
			this.gbListOptions.Controls.Add(this.chbListCase);
			this.gbListOptions.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.gbListOptions.Location = new global::System.Drawing.Point(3, 3);
			this.gbListOptions.Name = "gbListOptions";
			this.gbListOptions.Size = new global::System.Drawing.Size(200, 108);
			this.gbListOptions.TabIndex = 0;
			this.gbListOptions.TabStop = false;
			this.gbListOptions.Text = "Options";
			this.chbListPreserveExt.AutoSize = true;
			this.chbListPreserveExt.Location = new global::System.Drawing.Point(15, 72);
			this.chbListPreserveExt.Name = "chbListPreserveExt";
			this.chbListPreserveExt.Size = new global::System.Drawing.Size(159, 24);
			this.chbListPreserveExt.TabIndex = 2;
			this.chbListPreserveExt.Text = "Preserve extensions";
			this.chbListPreserveExt.UseVisualStyleBackColor = true;
			this.chbListPreserveExt.CheckedChanged += new global::System.EventHandler(this.chbPreserveExt_CheckedChanged);
			this.chbListRegex.AutoSize = true;
			this.chbListRegex.Location = new global::System.Drawing.Point(15, 47);
			this.chbListRegex.Name = "chbListRegex";
			this.chbListRegex.Size = new global::System.Drawing.Size(156, 24);
			this.chbListRegex.TabIndex = 1;
			this.chbListRegex.Text = "Regular Expression";
			this.chbListRegex.UseVisualStyleBackColor = true;
			this.chbListRegex.CheckedChanged += new global::System.EventHandler(this.chbRegEx_CheckedChanged);
			this.chbListCase.AutoSize = true;
			this.chbListCase.Location = new global::System.Drawing.Point(15, 22);
			this.chbListCase.Name = "chbListCase";
			this.chbListCase.Size = new global::System.Drawing.Size(122, 24);
			this.chbListCase.TabIndex = 0;
			this.chbListCase.Text = "Case sensitive";
			this.chbListCase.UseVisualStyleBackColor = true;
			this.chbListCase.CheckedChanged += new global::System.EventHandler(this.chbCase_CheckedChanged);
			this.gbListScope.Controls.Add(this.rbListScopeSelection);
			this.gbListScope.Controls.Add(this.rbListScopeAll);
			this.gbListScope.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.gbListScope.Location = new global::System.Drawing.Point(209, 3);
			this.gbListScope.Name = "gbListScope";
			this.gbListScope.Size = new global::System.Drawing.Size(200, 108);
			this.gbListScope.TabIndex = 1;
			this.gbListScope.TabStop = false;
			this.gbListScope.Text = "Scope";
			this.rbListScopeSelection.AutoSize = true;
			this.rbListScopeSelection.Location = new global::System.Drawing.Point(15, 47);
			this.rbListScopeSelection.Name = "rbListScopeSelection";
			this.rbListScopeSelection.Size = new global::System.Drawing.Size(127, 24);
			this.rbListScopeSelection.TabIndex = 1;
			this.rbListScopeSelection.Text = "Selected items";
			this.rbListScopeSelection.UseVisualStyleBackColor = true;
			this.rbListScopeAll.AutoSize = true;
			this.rbListScopeAll.Checked = true;
			this.rbListScopeAll.Location = new global::System.Drawing.Point(15, 22);
			this.rbListScopeAll.Name = "rbListScopeAll";
			this.rbListScopeAll.Size = new global::System.Drawing.Size(133, 24);
			this.rbListScopeAll.TabIndex = 0;
			this.rbListScopeAll.TabStop = true;
			this.rbListScopeAll.Text = "All in the folder";
			this.rbListScopeAll.UseVisualStyleBackColor = true;
			this.rbListScopeAll.CheckedChanged += new global::System.EventHandler(this.rbScopeAll_CheckedChanged);
			this.panel1.Controls.Add(this.btnListCancel);
			this.panel1.Controls.Add(this.btnListRename);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(209, 117);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(200, 105);
			this.panel1.TabIndex = 2;
			this.btnListCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnListCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnListCancel.Location = new global::System.Drawing.Point(77, 45);
			this.btnListCancel.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btnListCancel.Name = "btnListCancel";
			this.btnListCancel.Size = new global::System.Drawing.Size(120, 29);
			this.btnListCancel.TabIndex = 1;
			this.btnListCancel.Text = "Cancel";
			this.btnListCancel.UseVisualStyleBackColor = true;
			this.btnListCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.btnListRename.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnListRename.Enabled = false;
			this.btnListRename.Location = new global::System.Drawing.Point(77, 8);
			this.btnListRename.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btnListRename.Name = "btnListRename";
			this.btnListRename.Size = new global::System.Drawing.Size(120, 29);
			this.btnListRename.TabIndex = 0;
			this.btnListRename.Text = "Replace";
			this.btnListRename.UseVisualStyleBackColor = true;
			this.btnListRename.Click += new global::System.EventHandler(this.btnReplace_Click);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(3, 117);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(200, 105);
			this.panel2.TabIndex = 3;
			this.lblNameList.AutoSize = true;
			this.lblNameList.Location = new global::System.Drawing.Point(11, 51);
			this.lblNameList.Name = "lblNameList";
			this.lblNameList.Size = new global::System.Drawing.Size(72, 20);
			this.lblNameList.TabIndex = 3;
			this.lblNameList.Text = "Name list";
			this.lblListFind.AutoSize = true;
			this.lblListFind.Location = new global::System.Drawing.Point(11, 18);
			this.lblListFind.Name = "lblListFind";
			this.lblListFind.Size = new global::System.Drawing.Size(40, 20);
			this.lblListFind.TabIndex = 0;
			this.lblListFind.Text = "Find:";
			this.cmbListFind.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbListFind.AutoCompleteSource = global::System.Windows.Forms.AutoCompleteSource.CustomSource;
			this.cmbListFind.FormattingEnabled = true;
			this.cmbListFind.Location = new global::System.Drawing.Point(114, 15);
			this.cmbListFind.Name = "cmbListFind";
			this.cmbListFind.Size = new global::System.Drawing.Size(269, 28);
			this.cmbListFind.TabIndex = 0;
			this.cmbListFind.TextChanged += new global::System.EventHandler(this.cmbFind_TextChanged);
			this.btnListReplaceRegexSample.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnListReplaceRegexSample.Enabled = false;
			this.btnListReplaceRegexSample.Location = new global::System.Drawing.Point(389, 48);
			this.btnListReplaceRegexSample.Name = "btnListReplaceRegexSample";
			this.btnListReplaceRegexSample.Size = new global::System.Drawing.Size(28, 28);
			this.btnListReplaceRegexSample.TabIndex = 2;
			this.btnListReplaceRegexSample.Text = ">";
			this.btnListReplaceRegexSample.UseVisualStyleBackColor = true;
			this.btnListReplaceRegexSample.Click += new global::System.EventHandler(this.btnReplaceRegexSample_Click);
			this.btnListFindRegexSample.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnListFindRegexSample.Enabled = false;
			this.btnListFindRegexSample.Location = new global::System.Drawing.Point(389, 15);
			this.btnListFindRegexSample.Name = "btnListFindRegexSample";
			this.btnListFindRegexSample.Size = new global::System.Drawing.Size(28, 28);
			this.btnListFindRegexSample.TabIndex = 1;
			this.btnListFindRegexSample.Text = ">";
			this.btnListFindRegexSample.UseVisualStyleBackColor = true;
			this.btnListFindRegexSample.Click += new global::System.EventHandler(this.btnFindRegexSample_Click);
			this.pathLabel.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.pathLabel.AutoEllipsis = true;
			this.pathLabel.Location = new global::System.Drawing.Point(105, 13);
			this.pathLabel.Name = "pathLabel";
			this.pathLabel.Size = new global::System.Drawing.Size(327, 25);
			this.pathLabel.TabIndex = 1;
			this.pathLabel.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.lvResult.AllowColumnReorder = true;
			this.lvResult.BackColor = global::System.Drawing.Color.White;
			this.lvResult.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[]
			{
				this.clmnOldName,
				this.clmnNewName,
				this.clmnFolder,
				this.clmnWriteTime,
				this.clmnCreateTime,
				this.clmnSize,
				this.clmnType
			});
			this.lvResult.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lvResult.ForeColor = global::System.Drawing.Color.Black;
			this.lvResult.FullRowSelect = true;
			this.lvResult.GridLines = true;
			this.lvResult.HideSelection = false;
			this.lvResult.Location = new global::System.Drawing.Point(4, 4);
			this.lvResult.MultiSelect = false;
			this.lvResult.Name = "lvResult";
			this.lvResult.Size = new global::System.Drawing.Size(721, 504);
			this.lvResult.TabIndex = 0;
			this.lvResult.UseCompatibleStateImageBehavior = false;
			this.lvResult.View = global::System.Windows.Forms.View.Details;
			this.lvResult.VirtualMode = true;
			this.lvResult.ColumnClick += new global::System.Windows.Forms.ColumnClickEventHandler(this.lvResult_ColumnClick);
			this.lvResult.ItemActivate += new global::System.EventHandler(this.lvResult_ItemActivate);
			this.lvResult.RetrieveVirtualItem += new global::System.Windows.Forms.RetrieveVirtualItemEventHandler(this.lvResult_RetrieveVirtualItem);
			this.lvResult.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.lvResult_KeyDown);
			this.lvResult.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.lvResult_MouseClick);
			this.clmnOldName.Text = "Original name";
			this.clmnOldName.Width = 131;
			this.clmnNewName.Text = "New name";
			this.clmnNewName.Width = 125;
			this.clmnFolder.Text = "Folder";
			this.clmnFolder.Width = 117;
			this.clmnWriteTime.Text = "Modified date";
			this.clmnWriteTime.Width = 113;
			this.clmnCreateTime.Text = "Create time";
			this.clmnCreateTime.Width = 97;
			this.clmnSize.Text = "Size";
			this.clmnSize.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
			this.clmnSize.Width = 69;
			this.clmnType.Text = "Type";
			this.menuStrip.ImageScalingSize = new global::System.Drawing.Size(20, 20);
			this.menuStrip.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.tsmiFile,
				this.tsmiOptions,
				this.tsmiPresets
			});
			this.menuStrip.Location = new global::System.Drawing.Point(0, 0);
			this.menuStrip.Name = "menuStrip";
			this.menuStrip.Size = new global::System.Drawing.Size(1173, 28);
			this.menuStrip.TabIndex = 0;
			this.menuStrip.Text = "menuStrip1";
			this.tsmiFile.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.tsmiOpen,
				this.refreshToolStripMenuItem,
				this.tsmiUndo,
				this.tsmiClose
			});
			this.tsmiFile.Name = "tsmiFile";
			this.tsmiFile.Size = new global::System.Drawing.Size(46, 24);
			this.tsmiFile.Text = "File";
			this.tsmiFile.DropDownItemClicked += new global::System.Windows.Forms.ToolStripItemClickedEventHandler(this.tsmiFile_DropDownItemClicked);
			this.tsmiOpen.Name = "tsmiOpen";
			this.tsmiOpen.Size = new global::System.Drawing.Size(141, 26);
			this.tsmiOpen.Text = "Open";
			this.refreshToolStripMenuItem.Name = "refreshToolStripMenuItem";
			this.refreshToolStripMenuItem.Size = new global::System.Drawing.Size(141, 26);
			this.refreshToolStripMenuItem.Text = "Refresh";
			this.tsmiUndo.Name = "tsmiUndo";
			this.tsmiUndo.Size = new global::System.Drawing.Size(141, 26);
			this.tsmiUndo.Text = "Undo";
			this.tsmiClose.Name = "tsmiClose";
			this.tsmiClose.Size = new global::System.Drawing.Size(141, 26);
			this.tsmiClose.Text = "Close";
			this.tsmiOptions.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.tsmiFollowNav,
				this.tsmiTopMost
			});
			this.tsmiOptions.Name = "tsmiOptions";
			this.tsmiOptions.Size = new global::System.Drawing.Size(69, 24);
			this.tsmiOptions.Text = "Option";
			this.tsmiOptions.DropDownItemClicked += new global::System.Windows.Forms.ToolStripItemClickedEventHandler(this.tsmiOptions_DropDownItemClicked);
			this.tsmiFollowNav.Name = "tsmiFollowNav";
			this.tsmiFollowNav.Size = new global::System.Drawing.Size(218, 26);
			this.tsmiFollowNav.Text = "Follow navigation...";
			this.tsmiTopMost.Name = "tsmiTopMost";
			this.tsmiTopMost.Size = new global::System.Drawing.Size(218, 26);
			this.tsmiTopMost.Text = "Always on top";
			this.tsmiPresets.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[]
			{
				this.tsmiChangeExtByBatch,
				this.tsmiChangeExtByBatchAll,
				this.tsmiToLower,
				this.tsmiToUpper,
				this.tsmiPascal
			});
			this.tsmiPresets.Name = "tsmiPresets";
			this.tsmiPresets.Size = new global::System.Drawing.Size(69, 24);
			this.tsmiPresets.Text = "Presets";
			this.tsmiPresets.DropDownItemClicked += new global::System.Windows.Forms.ToolStripItemClickedEventHandler(this.tsmiPresets_DropDownItemClicked);
			this.tsmiChangeExtByBatch.Name = "tsmiChangeExtByBatch";
			this.tsmiChangeExtByBatch.Size = new global::System.Drawing.Size(310, 26);
			this.tsmiChangeExtByBatch.Text = "Change ext by batch - abc -> xyz";
			this.tsmiChangeExtByBatchAll.Name = "tsmiChangeExtByBatchAll";
			this.tsmiChangeExtByBatchAll.Size = new global::System.Drawing.Size(310, 26);
			this.tsmiChangeExtByBatchAll.Text = "Change ext by batch - all -> xyz";
			this.tsmiToLower.Name = "tsmiToLower";
			this.tsmiToLower.Size = new global::System.Drawing.Size(310, 26);
			this.tsmiToLower.Text = "l";
			this.tsmiToUpper.Name = "tsmiToUpper";
			this.tsmiToUpper.Size = new global::System.Drawing.Size(310, 26);
			this.tsmiToUpper.Text = "u";
			this.tsmiPascal.Name = "tsmiPascal";
			this.tsmiPascal.Size = new global::System.Drawing.Size(310, 26);
			this.tsmiPascal.Text = "Pascal";
			this.splitContainer.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.splitContainer.Location = new global::System.Drawing.Point(0, 28);
			this.splitContainer.Name = "splitContainer";
			this.splitContainer.Panel1.Controls.Add(this.tabControl);
			this.splitContainer.Panel1.Controls.Add(this.pathLabel);
			this.splitContainer.Panel1.Controls.Add(this.lblCurrentFolder);
			this.splitContainer.Panel1MinSize = 440;
			this.splitContainer.Panel2.Controls.Add(this.lvResult);
			this.splitContainer.Panel2.Padding = new global::System.Windows.Forms.Padding(4);
			this.splitContainer.Size = new global::System.Drawing.Size(1173, 512);
			this.splitContainer.SplitterDistance = 440;
			this.splitContainer.TabIndex = 0;
			base.AcceptButton = this.btnReplace;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.btnCancel;
			base.ClientSize = new global::System.Drawing.Size(1173, 562);
			base.Controls.Add(this.splitContainer);
			base.Controls.Add(this.statusStrip);
			base.Controls.Add(this.menuStrip);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.KeyPreview = true;
			base.MainMenuStrip = this.menuStrip;
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.MaximumSize = new global::System.Drawing.Size(2048, 2048);
			this.MinimumSize = new global::System.Drawing.Size(456, 600);
			base.Name = "FileRenameDialog";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Rename";
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.FileRenameDialog_FormClosing);
			this.gbOptions.ResumeLayout(false);
			this.gbOptions.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nudSubDir).EndInit();
			this.statusStrip.ResumeLayout(false);
			this.statusStrip.PerformLayout();
			this.gbScope.ResumeLayout(false);
			this.gbScope.PerformLayout();
			this.gbTarget.ResumeLayout(false);
			this.gbTarget.PerformLayout();
			this.gbCollision.ResumeLayout(false);
			this.gbCollision.PerformLayout();
			this.tableLayoutPanel1.ResumeLayout(false);
			this.cgbNumber.ResumeLayout(false);
			this.cgbNumber.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.nudIncrement).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.nudStart).EndInit();
			this.panel3.ResumeLayout(false);
			this.tabControl.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.tabPage1.PerformLayout();
			this.tabPage2.ResumeLayout(false);
			this.tabPage2.PerformLayout();
			this.tableLayoutPanel2.ResumeLayout(false);
			this.gbListOptions.ResumeLayout(false);
			this.gbListOptions.PerformLayout();
			this.gbListScope.ResumeLayout(false);
			this.gbListScope.PerformLayout();
			this.panel1.ResumeLayout(false);
			this.menuStrip.ResumeLayout(false);
			this.menuStrip.PerformLayout();
			this.splitContainer.Panel1.ResumeLayout(false);
			this.splitContainer.Panel1.PerformLayout();
			this.splitContainer.Panel2.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.splitContainer).EndInit();
			this.splitContainer.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		global::System.ComponentModel.IContainer components;

		global::System.Windows.Forms.Button btnReplace;

		global::System.Windows.Forms.Button btnCancel;

		global::System.Windows.Forms.Label lblFind;

		global::System.Windows.Forms.Label lblReplaceWith;

		global::System.Windows.Forms.ComboBox cmbFind;

		global::System.Windows.Forms.ComboBox cmbReplaceWith;

		global::System.Windows.Forms.GroupBox gbOptions;

		global::System.Windows.Forms.CheckBox chbRegEx;

		global::System.Windows.Forms.CheckBox chbCase;

		global::System.Windows.Forms.StatusStrip statusStrip;

		global::System.Windows.Forms.ToolStripStatusLabel statusLabel;

		global::System.Windows.Forms.Label lblCurrentFolder;

		global::System.Windows.Forms.GroupBox gbScope;

		global::System.Windows.Forms.RadioButton rbScopeSelection;

		global::System.Windows.Forms.RadioButton rbScopeAll;

		global::QTTabBarLib.PathLabel pathLabel;

		global::System.Windows.Forms.Label lblSubDir;

		global::System.Windows.Forms.NumericUpDown nudSubDir;

		global::System.Windows.Forms.CheckBox chbSubDir;

		global::System.Windows.Forms.GroupBox gbTarget;

		global::System.Windows.Forms.ToolTip toolTip;

		global::QTTabBarLib.AutoWidthComboBox cmbTarget;

		global::System.Windows.Forms.GroupBox gbCollision;

		global::System.Windows.Forms.RadioButton rbCollisionConfirm;

		global::System.Windows.Forms.RadioButton rbCollisionKeepNewer;

		global::System.Windows.Forms.RadioButton rbCollisionRename;

		global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		global::System.Windows.Forms.Button btnFindRegexSample;

		global::System.Windows.Forms.Button btnReplaceRegexSample;

		global::QTTabBarLib.CheckableGroupBox cgbNumber;

		global::System.Windows.Forms.NumericUpDown nudIncrement;

		global::System.Windows.Forms.NumericUpDown nudStart;

		global::System.Windows.Forms.Label lblConsecutiveDiff;

		global::System.Windows.Forms.Label lblConsecutiveStart;

		global::System.Windows.Forms.CheckBox chbResetNumInFolder;

		global::QTTabBarLib.DoubleBufferedListView lvResult;

		global::System.Windows.Forms.ColumnHeader clmnOldName;

		global::System.Windows.Forms.ColumnHeader clmnNewName;

		global::System.Windows.Forms.ColumnHeader clmnFolder;

		global::System.Windows.Forms.ColumnHeader clmnWriteTime;

		global::System.Windows.Forms.ColumnHeader clmnSize;

		global::System.Windows.Forms.Panel panel3;

		global::System.Windows.Forms.ColumnHeader clmnCreateTime;

		global::System.Windows.Forms.ToolStripStatusLabel resultStatusLabel;

		global::System.Windows.Forms.ToolStripStatusLabel slTime;

		global::System.Windows.Forms.ColumnHeader clmnType;

		global::System.Windows.Forms.MenuStrip menuStrip;

		global::System.Windows.Forms.ToolStripMenuItem tsmiFile;

		global::System.Windows.Forms.ToolStripMenuItem tsmiOpen;

		global::System.Windows.Forms.ToolStripMenuItem tsmiClose;

		global::System.Windows.Forms.ToolStripMenuItem tsmiOptions;

		global::System.Windows.Forms.ToolStripMenuItem tsmiFollowNav;

		global::System.Windows.Forms.ToolStripMenuItem tsmiTopMost;

		global::System.Windows.Forms.ToolStripMenuItem tsmiPresets;

		global::System.Windows.Forms.ToolStripMenuItem tsmiChangeExtByBatch;

		global::System.Windows.Forms.ToolStripMenuItem tsmiChangeExtByBatchAll;

		global::System.Windows.Forms.TabControl tabControl;

		global::QTTabBarLib.TabPageEx tabPage1;

		global::QTTabBarLib.TabPageEx tabPage2;

		global::System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;

		global::System.Windows.Forms.GroupBox gbListOptions;

		global::System.Windows.Forms.CheckBox chbListRegex;

		global::System.Windows.Forms.CheckBox chbListCase;

		global::System.Windows.Forms.GroupBox gbListScope;

		global::System.Windows.Forms.RadioButton rbListScopeSelection;

		global::System.Windows.Forms.RadioButton rbListScopeAll;

		global::System.Windows.Forms.Panel panel1;

		global::System.Windows.Forms.Button btnListCancel;

		global::System.Windows.Forms.Button btnListRename;

		global::System.Windows.Forms.Label lblNameList;

		global::System.Windows.Forms.Label lblListFind;

		global::System.Windows.Forms.ComboBox cmbListFind;

		global::System.Windows.Forms.Button btnListFindRegexSample;

		global::System.Windows.Forms.Panel panel2;

		global::System.Windows.Forms.CheckBox chbListPreserveExt;

		global::System.Windows.Forms.ToolStripMenuItem tsmiUndo;

		global::System.Windows.Forms.TextBox tbNameList;

		global::System.Windows.Forms.Button btnListReplaceRegexSample;

		global::System.Windows.Forms.ToolStripMenuItem refreshToolStripMenuItem;

		global::System.Windows.Forms.SplitContainer splitContainer;

		global::System.Windows.Forms.ToolStripMenuItem tsmiToLower;

		global::System.Windows.Forms.ToolStripMenuItem tsmiToUpper;

		global::System.Windows.Forms.ToolStripMenuItem tsmiPascal;
	}
}
