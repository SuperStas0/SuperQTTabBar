namespace QTTabBarLib
{
	partial class CommandEditorForm : global::System.Windows.Forms.Form
	{
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			this.pictureBox1.Image = null;
			this.ImageTrash.ForEach(delegate(global::System.Drawing.Image img)
			{
				img.Dispose();
			});
			this.ImageTrash.Clear();
			if (this.bmpDummy != null)
			{
				this.bmpDummy.Dispose();
				this.bmpDummy = null;
			}
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.pictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.lblIconPath = new global::System.Windows.Forms.Label();
			this.tbDisplayText = new global::System.Windows.Forms.TextBox();
			this.tbIconPath = new global::System.Windows.Forms.TextBox();
			this.chbLabelEnabled = new global::System.Windows.Forms.CheckBox();
			this.btnCreateSubItem = new global::System.Windows.Forms.Button();
			this.btnDeleteSubItem = new global::System.Windows.Forms.Button();
			this.btnEditSubItem = new global::System.Windows.Forms.Button();
			this.btnOK = new global::System.Windows.Forms.Button();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.btnChooseIcon = new global::System.Windows.Forms.Button();
			this.btnDownSubItem = new global::System.Windows.Forms.Button();
			this.btnUpSubItem = new global::System.Windows.Forms.Button();
			this.lblSCArgs = new global::System.Windows.Forms.Label();
			this.tbArg1 = new global::System.Windows.Forms.TextBox();
			this.tbArg2 = new global::System.Windows.Forms.TextBox();
			this.tbArg3 = new global::System.Windows.Forms.TextBox();
			this.pnlScriptingCommand = new global::System.Windows.Forms.Panel();
			this.btnCommandFinder = new global::System.Windows.Forms.Button();
			this.llScriptingComnmnads = new global::QTTabBarLib.QLinkLabel();
			this.pnlArgumentsBase = new global::System.Windows.Forms.Panel();
			this.pnlArguments = new global::System.Windows.Forms.Panel();
			this.btnTokenForArg8 = new global::System.Windows.Forms.Button();
			this.tbArg8 = new global::System.Windows.Forms.TextBox();
			this.lblArg8 = new global::System.Windows.Forms.Label();
			this.btnTokenForArg7 = new global::System.Windows.Forms.Button();
			this.tbArg7 = new global::System.Windows.Forms.TextBox();
			this.lblArg7 = new global::System.Windows.Forms.Label();
			this.btnTokenForArg6 = new global::System.Windows.Forms.Button();
			this.tbArg6 = new global::System.Windows.Forms.TextBox();
			this.lblArg6 = new global::System.Windows.Forms.Label();
			this.btnTokenForArg5 = new global::System.Windows.Forms.Button();
			this.tbArg5 = new global::System.Windows.Forms.TextBox();
			this.lblArg5 = new global::System.Windows.Forms.Label();
			this.btnTokenForArg4 = new global::System.Windows.Forms.Button();
			this.tbArg4 = new global::System.Windows.Forms.TextBox();
			this.lblArg4 = new global::System.Windows.Forms.Label();
			this.btnTokenForArg3 = new global::System.Windows.Forms.Button();
			this.lblArg3 = new global::System.Windows.Forms.Label();
			this.btnTokenForArg2 = new global::System.Windows.Forms.Button();
			this.lblArg2 = new global::System.Windows.Forms.Label();
			this.btnTokenForArg1 = new global::System.Windows.Forms.Button();
			this.lblArg1 = new global::System.Windows.Forms.Label();
			this.cmbScriptingCommand = new global::System.Windows.Forms.ComboBox();
			this.lblScriptingCommand = new global::System.Windows.Forms.Label();
			this.pnlGroup = new global::System.Windows.Forms.Panel();
			this.btnRemoveGroup = new global::System.Windows.Forms.Button();
			this.lbGroups = new global::System.Windows.Forms.ListBox();
			this.btnAddGroup = new global::System.Windows.Forms.Button();
			this.chbGroupExpand = new global::System.Windows.Forms.CheckBox();
			this.cmbGroupAction = new global::System.Windows.Forms.ComboBox();
			this.lblGroupAction = new global::System.Windows.Forms.Label();
			this.cmbGroupName = new global::QTTabBarLib.AutoWidthComboBox();
			this.lblGropName = new global::System.Windows.Forms.Label();
			this.pnlBuiltIn = new global::System.Windows.Forms.Panel();
			this.cmbBuiltInCommandID = new global::System.Windows.Forms.ComboBox();
			this.lblBuilinCommand = new global::System.Windows.Forms.Label();
			this.btnChooseImage = new global::System.Windows.Forms.Button();
			this.tbKeyshortcut = new global::System.Windows.Forms.TextBox();
			this.chbKeyShortcut = new global::System.Windows.Forms.CheckBox();
			this.toolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.gbOptions = new global::System.Windows.Forms.GroupBox();
			this.pnlPlugin = new global::System.Windows.Forms.Panel();
			this.cmbType = new global::System.Windows.Forms.ComboBox();
			this.lblType = new global::System.Windows.Forms.Label();
			this.lblSubType = new global::System.Windows.Forms.Label();
			this.cmbSubType = new global::System.Windows.Forms.ComboBox();
			this.chbImageEnabled = new global::System.Windows.Forms.CheckBox();
			this.tabControl = new global::System.Windows.Forms.TabControl();
			this.tabPageMain = new global::System.Windows.Forms.TabPage();
			this.cmbTargetView = new global::System.Windows.Forms.ComboBox();
			this.lblTargetView = new global::System.Windows.Forms.Label();
			this.chbFixation = new global::System.Windows.Forms.CheckBox();
			this.lineControl2 = new global::QTTabBarLib.LineControl();
			this.lineControl1 = new global::QTTabBarLib.LineControl();
			this.tabControlFile = new global::QTTabBarLib.WheelableTabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.pnlFile = new global::System.Windows.Forms.Panel();
			this.cmbFileAction = new global::QTTabBarLib.AutoWidthComboBox();
			this.lblFileAction = new global::System.Windows.Forms.Label();
			this.tbFileVerb = new global::System.Windows.Forms.TextBox();
			this.lblFileVerb = new global::System.Windows.Forms.Label();
			this.btnFileTokenForWorkDir = new global::System.Windows.Forms.Button();
			this.tbFileWorkDir = new global::System.Windows.Forms.TextBox();
			this.lblWorkDir = new global::System.Windows.Forms.Label();
			this.btnFileTokenForArg = new global::System.Windows.Forms.Button();
			this.tbFileArgs = new global::System.Windows.Forms.TextBox();
			this.lblFileArgs = new global::System.Windows.Forms.Label();
			this.btnBrowsePath = new global::System.Windows.Forms.Button();
			this.tbFilePath = new global::System.Windows.Forms.TextBox();
			this.lblPath = new global::System.Windows.Forms.Label();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.lcFileWindowSize = new global::QTTabBarLib.LabeledComboBox();
			this.chbFileExpand = new global::System.Windows.Forms.CheckBox();
			this.chbFileAllowDrop = new global::System.Windows.Forms.CheckBox();
			this.chbFileSkipResolution = new global::System.Windows.Forms.CheckBox();
			this.lnFileTimeout = new global::QTTabBarLib.LabeledNumericUpDown();
			this.tabPage3 = new global::System.Windows.Forms.TabPage();
			this.lblScript = new global::System.Windows.Forms.Label();
			this.lnScriptTimeout = new global::QTTabBarLib.LabeledNumericUpDown();
			this.chbScriptWaitReturn = new global::System.Windows.Forms.CheckBox();
			this.tabPageSubItems = new global::System.Windows.Forms.TabPage();
			this.btnCopySubItem = new global::System.Windows.Forms.Button();
			this.lbSubItems = new global::QTTabBarLib.DoubleBufferedListBox();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			this.pnlScriptingCommand.SuspendLayout();
			this.pnlArgumentsBase.SuspendLayout();
			this.pnlArguments.SuspendLayout();
			this.pnlGroup.SuspendLayout();
			this.pnlBuiltIn.SuspendLayout();
			this.gbOptions.SuspendLayout();
			this.tabControl.SuspendLayout();
			this.tabPageMain.SuspendLayout();
			this.tabControlFile.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.pnlFile.SuspendLayout();
			this.tabPage2.SuspendLayout();
			this.tabPage3.SuspendLayout();
			this.tabPageSubItems.SuspendLayout();
			base.SuspendLayout();
			this.pictureBox1.Location = new global::System.Drawing.Point(14, 6);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new global::System.Drawing.Size(50, 50);
			this.pictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			this.lblIconPath.AutoSize = true;
			this.lblIconPath.Location = new global::System.Drawing.Point(12, 146);
			this.lblIconPath.Name = "lblIconPath";
			this.lblIconPath.Size = new global::System.Drawing.Size(57, 15);
			this.lblIconPath.TabIndex = 5;
			this.lblIconPath.Text = "Icon path";
			this.tbDisplayText.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbDisplayText.Location = new global::System.Drawing.Point(100, 19);
			this.tbDisplayText.Name = "tbDisplayText";
			this.tbDisplayText.Size = new global::System.Drawing.Size(296, 23);
			this.tbDisplayText.TabIndex = 0;
			this.tbDisplayText.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.tbDisplayText_KeyPress);
			this.tbIconPath.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbIconPath.Location = new global::System.Drawing.Point(100, 142);
			this.tbIconPath.Name = "tbIconPath";
			this.tbIconPath.Size = new global::System.Drawing.Size(241, 23);
			this.tbIconPath.TabIndex = 6;
			this.tbIconPath.TextChanged += new global::System.EventHandler(this.tbIconPath_TextChanged);
			this.chbLabelEnabled.AutoSize = true;
			this.chbLabelEnabled.Location = new global::System.Drawing.Point(15, 198);
			this.chbLabelEnabled.Name = "chbLabelEnabled";
			this.chbLabelEnabled.Size = new global::System.Drawing.Size(92, 19);
			this.chbLabelEnabled.TabIndex = 11;
			this.chbLabelEnabled.Text = "Display label";
			this.chbLabelEnabled.UseVisualStyleBackColor = true;
			this.btnCreateSubItem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCreateSubItem.Location = new global::System.Drawing.Point(356, 11);
			this.btnCreateSubItem.Name = "btnCreateSubItem";
			this.btnCreateSubItem.Size = new global::System.Drawing.Size(50, 25);
			this.btnCreateSubItem.TabIndex = 3;
			this.btnCreateSubItem.UseVisualStyleBackColor = true;
			this.btnCreateSubItem.Click += new global::System.EventHandler(this.btnCreateSubItem_Click);
			this.btnDeleteSubItem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnDeleteSubItem.Enabled = false;
			this.btnDeleteSubItem.Location = new global::System.Drawing.Point(356, 42);
			this.btnDeleteSubItem.Name = "btnDeleteSubItem";
			this.btnDeleteSubItem.Size = new global::System.Drawing.Size(50, 25);
			this.btnDeleteSubItem.TabIndex = 4;
			this.btnDeleteSubItem.UseVisualStyleBackColor = true;
			this.btnDeleteSubItem.Click += new global::System.EventHandler(this.btnDeleteSubItem_Click);
			this.btnEditSubItem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnEditSubItem.Enabled = false;
			this.btnEditSubItem.Location = new global::System.Drawing.Point(300, 73);
			this.btnEditSubItem.Name = "btnEditSubItem";
			this.btnEditSubItem.Size = new global::System.Drawing.Size(106, 25);
			this.btnEditSubItem.TabIndex = 5;
			this.btnEditSubItem.Text = "Edit";
			this.btnEditSubItem.UseVisualStyleBackColor = true;
			this.btnEditSubItem.Click += new global::System.EventHandler(this.btnEditSubItem_Click);
			this.btnOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnOK.Location = new global::System.Drawing.Point(216, 505);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new global::System.Drawing.Size(100, 25);
			this.btnOK.TabIndex = 1;
			this.btnOK.Text = "OK";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new global::System.EventHandler(this.btnOK_Click);
			this.btnCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new global::System.Drawing.Point(322, 505);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new global::System.Drawing.Size(100, 25);
			this.btnCancel.TabIndex = 2;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnChooseIcon.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnChooseIcon.Location = new global::System.Drawing.Point(372, 142);
			this.btnChooseIcon.Margin = new global::System.Windows.Forms.Padding(2);
			this.btnChooseIcon.Name = "btnChooseIcon";
			this.btnChooseIcon.Size = new global::System.Drawing.Size(24, 23);
			this.btnChooseIcon.TabIndex = 8;
			this.btnChooseIcon.Text = "...";
			this.btnChooseIcon.UseVisualStyleBackColor = true;
			this.btnChooseIcon.Click += new global::System.EventHandler(this.btnChooseIcon_Click);
			this.btnDownSubItem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnDownSubItem.Enabled = false;
			this.btnDownSubItem.Location = new global::System.Drawing.Point(300, 42);
			this.btnDownSubItem.Name = "btnDownSubItem";
			this.btnDownSubItem.Size = new global::System.Drawing.Size(50, 25);
			this.btnDownSubItem.TabIndex = 2;
			this.btnDownSubItem.UseVisualStyleBackColor = true;
			this.btnDownSubItem.Click += new global::System.EventHandler(this.btnSubItemUpAndDown);
			this.btnUpSubItem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnUpSubItem.Enabled = false;
			this.btnUpSubItem.Location = new global::System.Drawing.Point(300, 11);
			this.btnUpSubItem.Name = "btnUpSubItem";
			this.btnUpSubItem.Size = new global::System.Drawing.Size(50, 25);
			this.btnUpSubItem.TabIndex = 1;
			this.btnUpSubItem.UseVisualStyleBackColor = true;
			this.btnUpSubItem.Click += new global::System.EventHandler(this.btnSubItemUpAndDown);
			this.lblSCArgs.AutoSize = true;
			this.lblSCArgs.Location = new global::System.Drawing.Point(9, 38);
			this.lblSCArgs.Margin = new global::System.Windows.Forms.Padding(3, 5, 3, 5);
			this.lblSCArgs.Name = "lblSCArgs";
			this.lblSCArgs.Size = new global::System.Drawing.Size(66, 15);
			this.lblSCArgs.TabIndex = 2;
			this.lblSCArgs.Text = "Arguments";
			this.tbArg1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbArg1.Location = new global::System.Drawing.Point(33, 3);
			this.tbArg1.Name = "tbArg1";
			this.tbArg1.Size = new global::System.Drawing.Size(177, 23);
			this.tbArg1.TabIndex = 1;
			this.tbArg2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbArg2.Location = new global::System.Drawing.Point(33, 32);
			this.tbArg2.Name = "tbArg2";
			this.tbArg2.Size = new global::System.Drawing.Size(177, 23);
			this.tbArg2.TabIndex = 4;
			this.tbArg3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbArg3.Location = new global::System.Drawing.Point(33, 61);
			this.tbArg3.Name = "tbArg3";
			this.tbArg3.Size = new global::System.Drawing.Size(177, 23);
			this.tbArg3.TabIndex = 7;
			this.pnlScriptingCommand.Controls.Add(this.btnCommandFinder);
			this.pnlScriptingCommand.Controls.Add(this.llScriptingComnmnads);
			this.pnlScriptingCommand.Controls.Add(this.pnlArgumentsBase);
			this.pnlScriptingCommand.Controls.Add(this.lblSCArgs);
			this.pnlScriptingCommand.Controls.Add(this.cmbScriptingCommand);
			this.pnlScriptingCommand.Controls.Add(this.lblScriptingCommand);
			this.pnlScriptingCommand.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlScriptingCommand.Location = new global::System.Drawing.Point(3, 19);
			this.pnlScriptingCommand.Name = "pnlScriptingCommand";
			this.pnlScriptingCommand.Size = new global::System.Drawing.Size(375, 141);
			this.pnlScriptingCommand.TabIndex = 0;
			this.btnCommandFinder.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCommandFinder.Location = new global::System.Drawing.Point(311, 6);
			this.btnCommandFinder.Name = "btnCommandFinder";
			this.btnCommandFinder.Size = new global::System.Drawing.Size(33, 23);
			this.btnCommandFinder.TabIndex = 6;
			this.btnCommandFinder.Text = "...";
			this.btnCommandFinder.UseVisualStyleBackColor = true;
			this.btnCommandFinder.Click += new global::System.EventHandler(this.btnCommandFinder_Click);
			this.llScriptingComnmnads.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.llScriptingComnmnads.AutoSize = true;
			this.llScriptingComnmnads.Location = new global::System.Drawing.Point(351, 9);
			this.llScriptingComnmnads.Name = "llScriptingComnmnads";
			this.llScriptingComnmnads.Size = new global::System.Drawing.Size(12, 15);
			this.llScriptingComnmnads.TabIndex = 4;
			this.llScriptingComnmnads.TabStop = true;
			this.llScriptingComnmnads.Text = "?";
			this.llScriptingComnmnads.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llScriptingComnmnads_LinkClicked);
			this.pnlArgumentsBase.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.pnlArgumentsBase.AutoScroll = true;
			this.pnlArgumentsBase.Controls.Add(this.pnlArguments);
			this.pnlArgumentsBase.Location = new global::System.Drawing.Point(95, 34);
			this.pnlArgumentsBase.Name = "pnlArgumentsBase";
			this.pnlArgumentsBase.Size = new global::System.Drawing.Size(273, 90);
			this.pnlArgumentsBase.TabIndex = 5;
			this.pnlArguments.AutoScroll = true;
			this.pnlArguments.Controls.Add(this.btnTokenForArg8);
			this.pnlArguments.Controls.Add(this.tbArg8);
			this.pnlArguments.Controls.Add(this.lblArg8);
			this.pnlArguments.Controls.Add(this.btnTokenForArg7);
			this.pnlArguments.Controls.Add(this.tbArg7);
			this.pnlArguments.Controls.Add(this.lblArg7);
			this.pnlArguments.Controls.Add(this.btnTokenForArg6);
			this.pnlArguments.Controls.Add(this.tbArg6);
			this.pnlArguments.Controls.Add(this.lblArg6);
			this.pnlArguments.Controls.Add(this.btnTokenForArg5);
			this.pnlArguments.Controls.Add(this.tbArg5);
			this.pnlArguments.Controls.Add(this.lblArg5);
			this.pnlArguments.Controls.Add(this.btnTokenForArg4);
			this.pnlArguments.Controls.Add(this.tbArg4);
			this.pnlArguments.Controls.Add(this.lblArg4);
			this.pnlArguments.Controls.Add(this.btnTokenForArg3);
			this.pnlArguments.Controls.Add(this.tbArg3);
			this.pnlArguments.Controls.Add(this.lblArg3);
			this.pnlArguments.Controls.Add(this.btnTokenForArg2);
			this.pnlArguments.Controls.Add(this.tbArg2);
			this.pnlArguments.Controls.Add(this.lblArg2);
			this.pnlArguments.Controls.Add(this.btnTokenForArg1);
			this.pnlArguments.Controls.Add(this.tbArg1);
			this.pnlArguments.Controls.Add(this.lblArg1);
			this.pnlArguments.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.pnlArguments.Location = new global::System.Drawing.Point(0, 0);
			this.pnlArguments.Name = "pnlArguments";
			this.pnlArguments.Size = new global::System.Drawing.Size(256, 238);
			this.pnlArguments.TabIndex = 3;
			this.btnTokenForArg8.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnTokenForArg8.Location = new global::System.Drawing.Point(216, 206);
			this.btnTokenForArg8.Name = "btnTokenForArg8";
			this.btnTokenForArg8.Size = new global::System.Drawing.Size(33, 23);
			this.btnTokenForArg8.TabIndex = 23;
			this.btnTokenForArg8.Text = "%";
			this.btnTokenForArg8.UseVisualStyleBackColor = true;
			this.btnTokenForArg8.Click += new global::System.EventHandler(this.btnTokenForArgs_Click);
			this.tbArg8.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbArg8.Location = new global::System.Drawing.Point(33, 206);
			this.tbArg8.Name = "tbArg8";
			this.tbArg8.Size = new global::System.Drawing.Size(177, 23);
			this.tbArg8.TabIndex = 22;
			this.lblArg8.AutoSize = true;
			this.lblArg8.Location = new global::System.Drawing.Point(0, 209);
			this.lblArg8.Name = "lblArg8";
			this.lblArg8.Size = new global::System.Drawing.Size(13, 15);
			this.lblArg8.TabIndex = 21;
			this.lblArg8.Text = "8";
			this.btnTokenForArg7.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnTokenForArg7.Location = new global::System.Drawing.Point(216, 177);
			this.btnTokenForArg7.Name = "btnTokenForArg7";
			this.btnTokenForArg7.Size = new global::System.Drawing.Size(33, 23);
			this.btnTokenForArg7.TabIndex = 20;
			this.btnTokenForArg7.Text = "%";
			this.btnTokenForArg7.UseVisualStyleBackColor = true;
			this.btnTokenForArg7.Click += new global::System.EventHandler(this.btnTokenForArgs_Click);
			this.tbArg7.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbArg7.Location = new global::System.Drawing.Point(33, 177);
			this.tbArg7.Name = "tbArg7";
			this.tbArg7.Size = new global::System.Drawing.Size(177, 23);
			this.tbArg7.TabIndex = 19;
			this.lblArg7.AutoSize = true;
			this.lblArg7.Location = new global::System.Drawing.Point(0, 180);
			this.lblArg7.Name = "lblArg7";
			this.lblArg7.Size = new global::System.Drawing.Size(13, 15);
			this.lblArg7.TabIndex = 18;
			this.lblArg7.Text = "7";
			this.btnTokenForArg6.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnTokenForArg6.Location = new global::System.Drawing.Point(216, 148);
			this.btnTokenForArg6.Name = "btnTokenForArg6";
			this.btnTokenForArg6.Size = new global::System.Drawing.Size(33, 23);
			this.btnTokenForArg6.TabIndex = 17;
			this.btnTokenForArg6.Text = "%";
			this.btnTokenForArg6.UseVisualStyleBackColor = true;
			this.btnTokenForArg6.Click += new global::System.EventHandler(this.btnTokenForArgs_Click);
			this.tbArg6.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbArg6.Location = new global::System.Drawing.Point(33, 148);
			this.tbArg6.Name = "tbArg6";
			this.tbArg6.Size = new global::System.Drawing.Size(177, 23);
			this.tbArg6.TabIndex = 16;
			this.lblArg6.AutoSize = true;
			this.lblArg6.Location = new global::System.Drawing.Point(0, 151);
			this.lblArg6.Name = "lblArg6";
			this.lblArg6.Size = new global::System.Drawing.Size(13, 15);
			this.lblArg6.TabIndex = 15;
			this.lblArg6.Text = "6";
			this.btnTokenForArg5.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnTokenForArg5.Location = new global::System.Drawing.Point(216, 119);
			this.btnTokenForArg5.Name = "btnTokenForArg5";
			this.btnTokenForArg5.Size = new global::System.Drawing.Size(33, 23);
			this.btnTokenForArg5.TabIndex = 14;
			this.btnTokenForArg5.Text = "%";
			this.btnTokenForArg5.UseVisualStyleBackColor = true;
			this.btnTokenForArg5.Click += new global::System.EventHandler(this.btnTokenForArgs_Click);
			this.tbArg5.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbArg5.Location = new global::System.Drawing.Point(33, 119);
			this.tbArg5.Name = "tbArg5";
			this.tbArg5.Size = new global::System.Drawing.Size(177, 23);
			this.tbArg5.TabIndex = 13;
			this.lblArg5.AutoSize = true;
			this.lblArg5.Location = new global::System.Drawing.Point(0, 122);
			this.lblArg5.Name = "lblArg5";
			this.lblArg5.Size = new global::System.Drawing.Size(13, 15);
			this.lblArg5.TabIndex = 12;
			this.lblArg5.Text = "5";
			this.btnTokenForArg4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnTokenForArg4.Location = new global::System.Drawing.Point(216, 90);
			this.btnTokenForArg4.Name = "btnTokenForArg4";
			this.btnTokenForArg4.Size = new global::System.Drawing.Size(33, 23);
			this.btnTokenForArg4.TabIndex = 11;
			this.btnTokenForArg4.Text = "%";
			this.btnTokenForArg4.UseVisualStyleBackColor = true;
			this.btnTokenForArg4.Click += new global::System.EventHandler(this.btnTokenForArgs_Click);
			this.tbArg4.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbArg4.Location = new global::System.Drawing.Point(33, 90);
			this.tbArg4.Name = "tbArg4";
			this.tbArg4.Size = new global::System.Drawing.Size(177, 23);
			this.tbArg4.TabIndex = 10;
			this.lblArg4.AutoSize = true;
			this.lblArg4.Location = new global::System.Drawing.Point(0, 93);
			this.lblArg4.Name = "lblArg4";
			this.lblArg4.Size = new global::System.Drawing.Size(13, 15);
			this.lblArg4.TabIndex = 9;
			this.lblArg4.Text = "4";
			this.btnTokenForArg3.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnTokenForArg3.Location = new global::System.Drawing.Point(216, 61);
			this.btnTokenForArg3.Name = "btnTokenForArg3";
			this.btnTokenForArg3.Size = new global::System.Drawing.Size(33, 23);
			this.btnTokenForArg3.TabIndex = 8;
			this.btnTokenForArg3.Text = "%";
			this.btnTokenForArg3.UseVisualStyleBackColor = true;
			this.btnTokenForArg3.Click += new global::System.EventHandler(this.btnTokenForArgs_Click);
			this.lblArg3.AutoSize = true;
			this.lblArg3.Location = new global::System.Drawing.Point(0, 64);
			this.lblArg3.Name = "lblArg3";
			this.lblArg3.Size = new global::System.Drawing.Size(13, 15);
			this.lblArg3.TabIndex = 6;
			this.lblArg3.Text = "3";
			this.btnTokenForArg2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnTokenForArg2.Location = new global::System.Drawing.Point(216, 32);
			this.btnTokenForArg2.Name = "btnTokenForArg2";
			this.btnTokenForArg2.Size = new global::System.Drawing.Size(33, 23);
			this.btnTokenForArg2.TabIndex = 5;
			this.btnTokenForArg2.Text = "%";
			this.btnTokenForArg2.UseVisualStyleBackColor = true;
			this.btnTokenForArg2.Click += new global::System.EventHandler(this.btnTokenForArgs_Click);
			this.lblArg2.AutoSize = true;
			this.lblArg2.Location = new global::System.Drawing.Point(0, 35);
			this.lblArg2.Name = "lblArg2";
			this.lblArg2.Size = new global::System.Drawing.Size(13, 15);
			this.lblArg2.TabIndex = 3;
			this.lblArg2.Text = "2";
			this.btnTokenForArg1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnTokenForArg1.Location = new global::System.Drawing.Point(216, 3);
			this.btnTokenForArg1.Name = "btnTokenForArg1";
			this.btnTokenForArg1.Size = new global::System.Drawing.Size(33, 23);
			this.btnTokenForArg1.TabIndex = 2;
			this.btnTokenForArg1.Text = "%";
			this.btnTokenForArg1.UseVisualStyleBackColor = true;
			this.btnTokenForArg1.Click += new global::System.EventHandler(this.btnTokenForArgs_Click);
			this.lblArg1.AutoSize = true;
			this.lblArg1.Location = new global::System.Drawing.Point(0, 6);
			this.lblArg1.Name = "lblArg1";
			this.lblArg1.Size = new global::System.Drawing.Size(13, 15);
			this.lblArg1.TabIndex = 0;
			this.lblArg1.Text = "1";
			this.cmbScriptingCommand.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbScriptingCommand.AutoCompleteMode = global::System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cmbScriptingCommand.AutoCompleteSource = global::System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cmbScriptingCommand.FormattingEnabled = true;
			this.cmbScriptingCommand.Location = new global::System.Drawing.Point(128, 6);
			this.cmbScriptingCommand.Name = "cmbScriptingCommand";
			this.cmbScriptingCommand.Size = new global::System.Drawing.Size(177, 23);
			this.cmbScriptingCommand.TabIndex = 1;
			this.cmbScriptingCommand.TextChanged += new global::System.EventHandler(this.cmbScriptingCommand_TextChanged);
			this.lblScriptingCommand.AutoSize = true;
			this.lblScriptingCommand.Location = new global::System.Drawing.Point(9, 9);
			this.lblScriptingCommand.Name = "lblScriptingCommand";
			this.lblScriptingCommand.Size = new global::System.Drawing.Size(64, 15);
			this.lblScriptingCommand.TabIndex = 0;
			this.lblScriptingCommand.Text = "Command";
			this.pnlGroup.Controls.Add(this.btnRemoveGroup);
			this.pnlGroup.Controls.Add(this.lbGroups);
			this.pnlGroup.Controls.Add(this.btnAddGroup);
			this.pnlGroup.Controls.Add(this.chbGroupExpand);
			this.pnlGroup.Controls.Add(this.cmbGroupAction);
			this.pnlGroup.Controls.Add(this.lblGroupAction);
			this.pnlGroup.Controls.Add(this.cmbGroupName);
			this.pnlGroup.Controls.Add(this.lblGropName);
			this.pnlGroup.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlGroup.Location = new global::System.Drawing.Point(3, 19);
			this.pnlGroup.Name = "pnlGroup";
			this.pnlGroup.Padding = new global::System.Windows.Forms.Padding(3);
			this.pnlGroup.Size = new global::System.Drawing.Size(375, 141);
			this.pnlGroup.TabIndex = 0;
			this.btnRemoveGroup.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnRemoveGroup.Enabled = false;
			this.btnRemoveGroup.Location = new global::System.Drawing.Point(330, 38);
			this.btnRemoveGroup.Name = "btnRemoveGroup";
			this.btnRemoveGroup.Size = new global::System.Drawing.Size(33, 23);
			this.btnRemoveGroup.TabIndex = 7;
			this.btnRemoveGroup.UseVisualStyleBackColor = true;
			this.btnRemoveGroup.Click += new global::System.EventHandler(this.btnRemoveGroup_Click);
			this.lbGroups.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lbGroups.FormattingEnabled = true;
			this.lbGroups.IntegralHeight = false;
			this.lbGroups.ItemHeight = 15;
			this.lbGroups.Location = new global::System.Drawing.Point(141, 38);
			this.lbGroups.Name = "lbGroups";
			this.lbGroups.Size = new global::System.Drawing.Size(183, 48);
			this.lbGroups.TabIndex = 6;
			this.lbGroups.SelectedIndexChanged += new global::System.EventHandler(this.lbGroups_SelectedIndexChanged);
			this.btnAddGroup.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnAddGroup.Enabled = false;
			this.btnAddGroup.Location = new global::System.Drawing.Point(330, 9);
			this.btnAddGroup.Name = "btnAddGroup";
			this.btnAddGroup.Size = new global::System.Drawing.Size(33, 24);
			this.btnAddGroup.TabIndex = 5;
			this.btnAddGroup.UseVisualStyleBackColor = true;
			this.btnAddGroup.Click += new global::System.EventHandler(this.btnAddGroup_Click);
			this.chbGroupExpand.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.chbGroupExpand.AutoSize = true;
			this.chbGroupExpand.Location = new global::System.Drawing.Point(12, 120);
			this.chbGroupExpand.Name = "chbGroupExpand";
			this.chbGroupExpand.Size = new global::System.Drawing.Size(165, 19);
			this.chbGroupExpand.TabIndex = 4;
			this.chbGroupExpand.Text = "Expand members to menu";
			this.chbGroupExpand.UseVisualStyleBackColor = true;
			this.cmbGroupAction.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbGroupAction.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbGroupAction.FormattingEnabled = true;
			this.cmbGroupAction.Location = new global::System.Drawing.Point(141, 92);
			this.cmbGroupAction.Name = "cmbGroupAction";
			this.cmbGroupAction.Size = new global::System.Drawing.Size(183, 23);
			this.cmbGroupAction.TabIndex = 3;
			this.lblGroupAction.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.lblGroupAction.AutoSize = true;
			this.lblGroupAction.Location = new global::System.Drawing.Point(9, 95);
			this.lblGroupAction.Name = "lblGroupAction";
			this.lblGroupAction.Size = new global::System.Drawing.Size(42, 15);
			this.lblGroupAction.TabIndex = 2;
			this.lblGroupAction.Text = "Action";
			this.cmbGroupName.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbGroupName.Disableds = null;
			this.cmbGroupName.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.cmbGroupName.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbGroupName.FormattingEnabled = true;
			this.cmbGroupName.Location = new global::System.Drawing.Point(141, 9);
			this.cmbGroupName.Name = "cmbGroupName";
			this.cmbGroupName.Size = new global::System.Drawing.Size(183, 24);
			this.cmbGroupName.TabIndex = 1;
			this.cmbGroupName.SelectedIndexChanged += new global::System.EventHandler(this.cmbGroupName_SelectedIndexChanged);
			this.lblGropName.AutoSize = true;
			this.lblGropName.Location = new global::System.Drawing.Point(9, 9);
			this.lblGropName.Name = "lblGropName";
			this.lblGropName.Size = new global::System.Drawing.Size(40, 15);
			this.lblGropName.TabIndex = 0;
			this.lblGropName.Text = "Group";
			this.pnlBuiltIn.Controls.Add(this.cmbBuiltInCommandID);
			this.pnlBuiltIn.Controls.Add(this.lblBuilinCommand);
			this.pnlBuiltIn.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlBuiltIn.Location = new global::System.Drawing.Point(3, 19);
			this.pnlBuiltIn.Name = "pnlBuiltIn";
			this.pnlBuiltIn.Size = new global::System.Drawing.Size(375, 141);
			this.pnlBuiltIn.TabIndex = 0;
			this.cmbBuiltInCommandID.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbBuiltInCommandID.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbBuiltInCommandID.FormattingEnabled = true;
			this.cmbBuiltInCommandID.Location = new global::System.Drawing.Point(174, 6);
			this.cmbBuiltInCommandID.Name = "cmbBuiltInCommandID";
			this.cmbBuiltInCommandID.Size = new global::System.Drawing.Size(189, 23);
			this.cmbBuiltInCommandID.TabIndex = 1;
			this.lblBuilinCommand.AutoSize = true;
			this.lblBuilinCommand.Location = new global::System.Drawing.Point(9, 9);
			this.lblBuilinCommand.Name = "lblBuilinCommand";
			this.lblBuilinCommand.Size = new global::System.Drawing.Size(64, 15);
			this.lblBuilinCommand.TabIndex = 0;
			this.lblBuilinCommand.Text = "Command";
			this.btnChooseImage.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnChooseImage.Location = new global::System.Drawing.Point(344, 142);
			this.btnChooseImage.Margin = new global::System.Windows.Forms.Padding(2);
			this.btnChooseImage.Name = "btnChooseImage";
			this.btnChooseImage.Size = new global::System.Drawing.Size(24, 23);
			this.btnChooseImage.TabIndex = 7;
			this.btnChooseImage.UseVisualStyleBackColor = true;
			this.btnChooseImage.Click += new global::System.EventHandler(this.btnChooseImage_Click);
			this.tbKeyshortcut.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbKeyshortcut.Location = new global::System.Drawing.Point(205, 171);
			this.tbKeyshortcut.Name = "tbKeyshortcut";
			this.tbKeyshortcut.Size = new global::System.Drawing.Size(191, 23);
			this.tbKeyshortcut.TabIndex = 10;
			this.tbKeyshortcut.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.tbKeyshortcut.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.tbKeyshortcut_KeyDown);
			this.tbKeyshortcut.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.tbKeyshortcut_KeyPress);
			this.tbKeyshortcut.PreviewKeyDown += new global::System.Windows.Forms.PreviewKeyDownEventHandler(this.tbKeyshortcut_PreviewKeyDown);
			this.chbKeyShortcut.AutoSize = true;
			this.chbKeyShortcut.Checked = true;
			this.chbKeyShortcut.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chbKeyShortcut.Location = new global::System.Drawing.Point(15, 173);
			this.chbKeyShortcut.Name = "chbKeyShortcut";
			this.chbKeyShortcut.Size = new global::System.Drawing.Size(123, 19);
			this.chbKeyShortcut.TabIndex = 9;
			this.chbKeyShortcut.Text = "Keyboard shortcut";
			this.chbKeyShortcut.UseVisualStyleBackColor = true;
			this.chbKeyShortcut.CheckedChanged += new global::System.EventHandler(this.chbKeyShortcut_CheckedChanged);
			this.gbOptions.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.gbOptions.Controls.Add(this.pnlGroup);
			this.gbOptions.Controls.Add(this.pnlScriptingCommand);
			this.gbOptions.Controls.Add(this.pnlBuiltIn);
			this.gbOptions.Controls.Add(this.pnlPlugin);
			this.gbOptions.Location = new global::System.Drawing.Point(15, 289);
			this.gbOptions.Name = "gbOptions";
			this.gbOptions.Size = new global::System.Drawing.Size(381, 163);
			this.gbOptions.TabIndex = 16;
			this.gbOptions.TabStop = false;
			this.gbOptions.Text = "Options";
			this.pnlPlugin.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlPlugin.Location = new global::System.Drawing.Point(3, 19);
			this.pnlPlugin.Name = "pnlPlugin";
			this.pnlPlugin.Size = new global::System.Drawing.Size(375, 141);
			this.pnlPlugin.TabIndex = 0;
			this.cmbType.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbType.Location = new global::System.Drawing.Point(205, 71);
			this.cmbType.Name = "cmbType";
			this.cmbType.Size = new global::System.Drawing.Size(191, 23);
			this.cmbType.TabIndex = 2;
			this.lblType.AutoSize = true;
			this.lblType.Location = new global::System.Drawing.Point(12, 74);
			this.lblType.Name = "lblType";
			this.lblType.Size = new global::System.Drawing.Size(33, 15);
			this.lblType.TabIndex = 1;
			this.lblType.Text = "Type";
			this.lblSubType.AutoSize = true;
			this.lblSubType.Location = new global::System.Drawing.Point(12, 103);
			this.lblSubType.Name = "lblSubType";
			this.lblSubType.Size = new global::System.Drawing.Size(69, 15);
			this.lblSubType.TabIndex = 3;
			this.lblSubType.Text = "ButtonType";
			this.cmbSubType.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbSubType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbSubType.FormattingEnabled = true;
			this.cmbSubType.Location = new global::System.Drawing.Point(205, 100);
			this.cmbSubType.Name = "cmbSubType";
			this.cmbSubType.Size = new global::System.Drawing.Size(191, 23);
			this.cmbSubType.TabIndex = 4;
			this.chbImageEnabled.AutoSize = true;
			this.chbImageEnabled.Location = new global::System.Drawing.Point(227, 198);
			this.chbImageEnabled.Name = "chbImageEnabled";
			this.chbImageEnabled.Size = new global::System.Drawing.Size(78, 19);
			this.chbImageEnabled.TabIndex = 12;
			this.chbImageEnabled.Text = "No image";
			this.chbImageEnabled.UseVisualStyleBackColor = true;
			this.tabControl.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tabControl.Controls.Add(this.tabPageMain);
			this.tabControl.Controls.Add(this.tabPageSubItems);
			this.tabControl.Location = new global::System.Drawing.Point(7, 6);
			this.tabControl.Name = "tabControl";
			this.tabControl.SelectedIndex = 0;
			this.tabControl.Size = new global::System.Drawing.Size(420, 493);
			this.tabControl.TabIndex = 0;
			this.tabPageMain.Controls.Add(this.cmbTargetView);
			this.tabPageMain.Controls.Add(this.lblTargetView);
			this.tabPageMain.Controls.Add(this.chbFixation);
			this.tabPageMain.Controls.Add(this.lineControl2);
			this.tabPageMain.Controls.Add(this.lineControl1);
			this.tabPageMain.Controls.Add(this.pictureBox1);
			this.tabPageMain.Controls.Add(this.chbImageEnabled);
			this.tabPageMain.Controls.Add(this.tbDisplayText);
			this.tabPageMain.Controls.Add(this.tbKeyshortcut);
			this.tabPageMain.Controls.Add(this.chbKeyShortcut);
			this.tabPageMain.Controls.Add(this.gbOptions);
			this.tabPageMain.Controls.Add(this.tabControlFile);
			this.tabPageMain.Controls.Add(this.cmbSubType);
			this.tabPageMain.Controls.Add(this.chbLabelEnabled);
			this.tabPageMain.Controls.Add(this.lblSubType);
			this.tabPageMain.Controls.Add(this.lblType);
			this.tabPageMain.Controls.Add(this.btnChooseIcon);
			this.tabPageMain.Controls.Add(this.cmbType);
			this.tabPageMain.Controls.Add(this.btnChooseImage);
			this.tabPageMain.Controls.Add(this.lblIconPath);
			this.tabPageMain.Controls.Add(this.tbIconPath);
			this.tabPageMain.Location = new global::System.Drawing.Point(4, 24);
			this.tabPageMain.Name = "tabPageMain";
			this.tabPageMain.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPageMain.Size = new global::System.Drawing.Size(412, 465);
			this.tabPageMain.TabIndex = 0;
			this.tabPageMain.Text = "General";
			this.tabPageMain.UseVisualStyleBackColor = true;
			this.cmbTargetView.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbTargetView.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbTargetView.FormattingEnabled = true;
			this.cmbTargetView.Location = new global::System.Drawing.Point(205, 252);
			this.cmbTargetView.Name = "cmbTargetView";
			this.cmbTargetView.Size = new global::System.Drawing.Size(191, 23);
			this.cmbTargetView.TabIndex = 15;
			this.lblTargetView.AutoSize = true;
			this.lblTargetView.Location = new global::System.Drawing.Point(12, 255);
			this.lblTargetView.Name = "lblTargetView";
			this.lblTargetView.Size = new global::System.Drawing.Size(74, 15);
			this.lblTargetView.TabIndex = 14;
			this.lblTargetView.Text = "Target view: ";
			this.chbFixation.AutoSize = true;
			this.chbFixation.Location = new global::System.Drawing.Point(15, 223);
			this.chbFixation.Name = "chbFixation";
			this.chbFixation.Size = new global::System.Drawing.Size(131, 19);
			this.chbFixation.TabIndex = 13;
			this.chbFixation.Text = "Fix to the left corner";
			this.chbFixation.UseVisualStyleBackColor = true;
			this.lineControl2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lineControl2.Location = new global::System.Drawing.Point(6, 130);
			this.lineControl2.Margin = new global::System.Windows.Forms.Padding(6, 3, 6, 3);
			this.lineControl2.Name = "lineControl2";
			this.lineControl2.Size = new global::System.Drawing.Size(394, 3);
			this.lineControl2.TabIndex = 18;
			this.lineControl2.Text = "lineControl2";
			this.lineControl1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lineControl1.Location = new global::System.Drawing.Point(6, 62);
			this.lineControl1.Margin = new global::System.Windows.Forms.Padding(6, 3, 6, 3);
			this.lineControl1.Name = "lineControl1";
			this.lineControl1.Size = new global::System.Drawing.Size(394, 3);
			this.lineControl1.TabIndex = 1;
			this.lineControl1.Text = "lineControl1";
			this.tabControlFile.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tabControlFile.Controls.Add(this.tabPage1);
			this.tabControlFile.Controls.Add(this.tabPage2);
			this.tabControlFile.Controls.Add(this.tabPage3);
			this.tabControlFile.Location = new global::System.Drawing.Point(15, 289);
			this.tabControlFile.Name = "tabControlFile";
			this.tabControlFile.SelectedIndex = 0;
			this.tabControlFile.Size = new global::System.Drawing.Size(381, 163);
			this.tabControlFile.TabIndex = 15;
			this.tabPage1.Controls.Add(this.pnlFile);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(373, 135);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "File options";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.pnlFile.Controls.Add(this.cmbFileAction);
			this.pnlFile.Controls.Add(this.lblFileAction);
			this.pnlFile.Controls.Add(this.tbFileVerb);
			this.pnlFile.Controls.Add(this.lblFileVerb);
			this.pnlFile.Controls.Add(this.btnFileTokenForWorkDir);
			this.pnlFile.Controls.Add(this.tbFileWorkDir);
			this.pnlFile.Controls.Add(this.lblWorkDir);
			this.pnlFile.Controls.Add(this.btnFileTokenForArg);
			this.pnlFile.Controls.Add(this.tbFileArgs);
			this.pnlFile.Controls.Add(this.lblFileArgs);
			this.pnlFile.Controls.Add(this.btnBrowsePath);
			this.pnlFile.Controls.Add(this.tbFilePath);
			this.pnlFile.Controls.Add(this.lblPath);
			this.pnlFile.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.pnlFile.Location = new global::System.Drawing.Point(3, 3);
			this.pnlFile.Name = "pnlFile";
			this.pnlFile.Size = new global::System.Drawing.Size(367, 129);
			this.pnlFile.TabIndex = 1;
			this.cmbFileAction.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmbFileAction.Disableds = null;
			this.cmbFileAction.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbFileAction.FormattingEnabled = true;
			this.cmbFileAction.Location = new global::System.Drawing.Point(115, 105);
			this.cmbFileAction.Name = "cmbFileAction";
			this.cmbFileAction.Size = new global::System.Drawing.Size(201, 23);
			this.cmbFileAction.TabIndex = 12;
			this.lblFileAction.AutoSize = true;
			this.lblFileAction.Location = new global::System.Drawing.Point(6, 108);
			this.lblFileAction.Name = "lblFileAction";
			this.lblFileAction.Size = new global::System.Drawing.Size(42, 15);
			this.lblFileAction.TabIndex = 11;
			this.lblFileAction.Text = "Action";
			this.tbFileVerb.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbFileVerb.Location = new global::System.Drawing.Point(115, 76);
			this.tbFileVerb.Name = "tbFileVerb";
			this.tbFileVerb.Size = new global::System.Drawing.Size(201, 23);
			this.tbFileVerb.TabIndex = 10;
			this.lblFileVerb.AutoSize = true;
			this.lblFileVerb.Location = new global::System.Drawing.Point(6, 79);
			this.lblFileVerb.Name = "lblFileVerb";
			this.lblFileVerb.Size = new global::System.Drawing.Size(31, 15);
			this.lblFileVerb.TabIndex = 9;
			this.lblFileVerb.Text = "Verb";
			this.btnFileTokenForWorkDir.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnFileTokenForWorkDir.Location = new global::System.Drawing.Point(322, 51);
			this.btnFileTokenForWorkDir.Name = "btnFileTokenForWorkDir";
			this.btnFileTokenForWorkDir.Size = new global::System.Drawing.Size(33, 23);
			this.btnFileTokenForWorkDir.TabIndex = 8;
			this.btnFileTokenForWorkDir.Text = "%";
			this.btnFileTokenForWorkDir.UseVisualStyleBackColor = true;
			this.btnFileTokenForWorkDir.Click += new global::System.EventHandler(this.btnFileTokenForWorkDir_Click);
			this.tbFileWorkDir.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbFileWorkDir.Location = new global::System.Drawing.Point(115, 51);
			this.tbFileWorkDir.Name = "tbFileWorkDir";
			this.tbFileWorkDir.Size = new global::System.Drawing.Size(201, 23);
			this.tbFileWorkDir.TabIndex = 7;
			this.lblWorkDir.AutoSize = true;
			this.lblWorkDir.Location = new global::System.Drawing.Point(6, 54);
			this.lblWorkDir.Margin = new global::System.Windows.Forms.Padding(3, 5, 3, 5);
			this.lblWorkDir.Name = "lblWorkDir";
			this.lblWorkDir.Size = new global::System.Drawing.Size(102, 15);
			this.lblWorkDir.TabIndex = 6;
			this.lblWorkDir.Text = "Working directory";
			this.btnFileTokenForArg.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnFileTokenForArg.Location = new global::System.Drawing.Point(322, 26);
			this.btnFileTokenForArg.Name = "btnFileTokenForArg";
			this.btnFileTokenForArg.Size = new global::System.Drawing.Size(33, 23);
			this.btnFileTokenForArg.TabIndex = 5;
			this.btnFileTokenForArg.Text = "%";
			this.btnFileTokenForArg.UseVisualStyleBackColor = true;
			this.btnFileTokenForArg.Click += new global::System.EventHandler(this.btnFileTokenForArg_Click);
			this.tbFileArgs.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbFileArgs.Location = new global::System.Drawing.Point(115, 26);
			this.tbFileArgs.Name = "tbFileArgs";
			this.tbFileArgs.Size = new global::System.Drawing.Size(201, 23);
			this.tbFileArgs.TabIndex = 4;
			this.lblFileArgs.AutoSize = true;
			this.lblFileArgs.Location = new global::System.Drawing.Point(6, 29);
			this.lblFileArgs.Margin = new global::System.Windows.Forms.Padding(3, 5, 3, 5);
			this.lblFileArgs.Name = "lblFileArgs";
			this.lblFileArgs.Size = new global::System.Drawing.Size(66, 15);
			this.lblFileArgs.TabIndex = 3;
			this.lblFileArgs.Text = "Arguments";
			this.btnBrowsePath.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnBrowsePath.Location = new global::System.Drawing.Point(322, 1);
			this.btnBrowsePath.Name = "btnBrowsePath";
			this.btnBrowsePath.Size = new global::System.Drawing.Size(33, 23);
			this.btnBrowsePath.TabIndex = 2;
			this.btnBrowsePath.Text = "...";
			this.btnBrowsePath.UseVisualStyleBackColor = true;
			this.btnBrowsePath.Click += new global::System.EventHandler(this.btnBrowsePath_Click);
			this.tbFilePath.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbFilePath.Location = new global::System.Drawing.Point(115, 1);
			this.tbFilePath.Name = "tbFilePath";
			this.tbFilePath.Size = new global::System.Drawing.Size(201, 23);
			this.tbFilePath.TabIndex = 1;
			this.tbFilePath.TextChanged += new global::System.EventHandler(this.tbFilePath_TextChanged);
			this.lblPath.AutoSize = true;
			this.lblPath.Location = new global::System.Drawing.Point(6, 4);
			this.lblPath.Margin = new global::System.Windows.Forms.Padding(3, 5, 3, 5);
			this.lblPath.Name = "lblPath";
			this.lblPath.Size = new global::System.Drawing.Size(31, 15);
			this.lblPath.TabIndex = 0;
			this.lblPath.Text = "Path";
			this.tabPage2.Controls.Add(this.lcFileWindowSize);
			this.tabPage2.Controls.Add(this.chbFileExpand);
			this.tabPage2.Controls.Add(this.chbFileAllowDrop);
			this.tabPage2.Controls.Add(this.chbFileSkipResolution);
			this.tabPage2.Controls.Add(this.lnFileTimeout);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(373, 135);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "Details";
			this.tabPage2.UseVisualStyleBackColor = true;
			this.lcFileWindowSize.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lcFileWindowSize.LabelText = "Window size";
			this.lcFileWindowSize.Location = new global::System.Drawing.Point(9, 101);
			this.lcFileWindowSize.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.lcFileWindowSize.Name = "lcFileWindowSize";
			this.lcFileWindowSize.Size = new global::System.Drawing.Size(347, 23);
			this.lcFileWindowSize.TabIndex = 4;
			this.chbFileExpand.AutoSize = true;
			this.chbFileExpand.Checked = true;
			this.chbFileExpand.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chbFileExpand.Location = new global::System.Drawing.Point(9, 75);
			this.chbFileExpand.Name = "chbFileExpand";
			this.chbFileExpand.Size = new global::System.Drawing.Size(110, 19);
			this.chbFileExpand.TabIndex = 3;
			this.chbFileExpand.Text = "Expand sub files";
			this.chbFileExpand.UseVisualStyleBackColor = true;
			this.chbFileAllowDrop.AutoSize = true;
			this.chbFileAllowDrop.Checked = true;
			this.chbFileAllowDrop.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chbFileAllowDrop.Location = new global::System.Drawing.Point(9, 54);
			this.chbFileAllowDrop.Name = "chbFileAllowDrop";
			this.chbFileAllowDrop.Size = new global::System.Drawing.Size(147, 19);
			this.chbFileAllowDrop.TabIndex = 2;
			this.chbFileAllowDrop.Text = "Allow drop to this item";
			this.chbFileAllowDrop.UseVisualStyleBackColor = true;
			this.chbFileSkipResolution.AutoSize = true;
			this.chbFileSkipResolution.Location = new global::System.Drawing.Point(9, 33);
			this.chbFileSkipResolution.Name = "chbFileSkipResolution";
			this.chbFileSkipResolution.Size = new global::System.Drawing.Size(104, 19);
			this.chbFileSkipResolution.TabIndex = 1;
			this.chbFileSkipResolution.Text = "Skip resolution";
			this.chbFileSkipResolution.UseVisualStyleBackColor = true;
			this.lnFileTimeout.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lnFileTimeout.LabelText = "Network Timeout";
			this.lnFileTimeout.Location = new global::System.Drawing.Point(5, 5);
			this.lnFileTimeout.Margin = new global::System.Windows.Forms.Padding(3, 2, 3, 2);
			global::QTTabBarLib.LabeledNumericUpDown labeledNumericUpDown = this.lnFileTimeout;
			int[] array = new int[4];
			array[0] = 60000;
			labeledNumericUpDown.Maximum = new decimal(array);
			this.lnFileTimeout.Minimum = new decimal(new int[4]);
			this.lnFileTimeout.Name = "lnFileTimeout";
			this.lnFileTimeout.NumericUpDownWidth = 72;
			this.lnFileTimeout.Size = new global::System.Drawing.Size(351, 23);
			this.lnFileTimeout.TabIndex = 0;
			global::QTTabBarLib.LabeledNumericUpDown labeledNumericUpDown2 = this.lnFileTimeout;
			int[] array2 = new int[4];
			array2[0] = 200;
			labeledNumericUpDown2.Value = new decimal(array2);
			this.tabPage3.Controls.Add(this.lblScript);
			this.tabPage3.Controls.Add(this.lnScriptTimeout);
			this.tabPage3.Controls.Add(this.chbScriptWaitReturn);
			this.tabPage3.Location = new global::System.Drawing.Point(4, 24);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage3.Size = new global::System.Drawing.Size(373, 135);
			this.tabPage3.TabIndex = 2;
			this.tabPage3.Text = "Script file";
			this.tabPage3.UseVisualStyleBackColor = true;
			this.lblScript.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblScript.Location = new global::System.Drawing.Point(5, 5);
			this.lblScript.Name = "lblScript";
			this.lblScript.Size = new global::System.Drawing.Size(357, 50);
			this.lblScript.TabIndex = 2;
			this.lblScript.Text = "If this command executes a script file, QTTabBar can wait until the script process terminates and get its return value.";
			this.lnScriptTimeout.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lnScriptTimeout.LabelText = "Timeout in msec";
			this.lnScriptTimeout.Location = new global::System.Drawing.Point(5, 87);
			this.lnScriptTimeout.Margin = new global::System.Windows.Forms.Padding(3, 2, 3, 2);
			global::QTTabBarLib.LabeledNumericUpDown labeledNumericUpDown3 = this.lnScriptTimeout;
			int[] array3 = new int[4];
			array3[0] = 60000;
			labeledNumericUpDown3.Maximum = new decimal(array3);
			this.lnScriptTimeout.Minimum = new decimal(new int[4]);
			this.lnScriptTimeout.Name = "lnScriptTimeout";
			this.lnScriptTimeout.NumericUpDownWidth = 72;
			this.lnScriptTimeout.Size = new global::System.Drawing.Size(351, 23);
			this.lnScriptTimeout.TabIndex = 1;
			global::QTTabBarLib.LabeledNumericUpDown labeledNumericUpDown4 = this.lnScriptTimeout;
			int[] array4 = new int[4];
			array4[0] = 10000;
			labeledNumericUpDown4.Value = new decimal(array4);
			this.chbScriptWaitReturn.AutoSize = true;
			this.chbScriptWaitReturn.Location = new global::System.Drawing.Point(9, 63);
			this.chbScriptWaitReturn.Name = "chbScriptWaitReturn";
			this.chbScriptWaitReturn.Size = new global::System.Drawing.Size(188, 19);
			this.chbScriptWaitReturn.TabIndex = 0;
			this.chbScriptWaitReturn.Text = "Wait until the script terminates";
			this.chbScriptWaitReturn.UseVisualStyleBackColor = true;
			this.tabPageSubItems.Controls.Add(this.btnCopySubItem);
			this.tabPageSubItems.Controls.Add(this.btnEditSubItem);
			this.tabPageSubItems.Controls.Add(this.btnDeleteSubItem);
			this.tabPageSubItems.Controls.Add(this.btnCreateSubItem);
			this.tabPageSubItems.Controls.Add(this.btnDownSubItem);
			this.tabPageSubItems.Controls.Add(this.btnUpSubItem);
			this.tabPageSubItems.Controls.Add(this.lbSubItems);
			this.tabPageSubItems.Location = new global::System.Drawing.Point(4, 24);
			this.tabPageSubItems.Name = "tabPageSubItems";
			this.tabPageSubItems.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPageSubItems.Size = new global::System.Drawing.Size(412, 465);
			this.tabPageSubItems.TabIndex = 1;
			this.tabPageSubItems.Text = "Sub items";
			this.tabPageSubItems.UseVisualStyleBackColor = true;
			this.btnCopySubItem.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCopySubItem.Enabled = false;
			this.btnCopySubItem.Location = new global::System.Drawing.Point(300, 104);
			this.btnCopySubItem.Name = "btnCopySubItem";
			this.btnCopySubItem.Size = new global::System.Drawing.Size(106, 25);
			this.btnCopySubItem.TabIndex = 6;
			this.btnCopySubItem.Text = "Copy";
			this.btnCopySubItem.UseVisualStyleBackColor = true;
			this.btnCopySubItem.Click += new global::System.EventHandler(this.btnCopySubItem_Click);
			this.lbSubItems.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lbSubItems.DrawMode = global::System.Windows.Forms.DrawMode.OwnerDrawFixed;
			this.lbSubItems.IntegralHeight = false;
			this.lbSubItems.ItemHeight = 16;
			this.lbSubItems.Location = new global::System.Drawing.Point(12, 11);
			this.lbSubItems.Name = "lbSubItems";
			this.lbSubItems.Size = new global::System.Drawing.Size(282, 423);
			this.lbSubItems.TabIndex = 0;
			this.lbSubItems.DrawItem += new global::System.Windows.Forms.DrawItemEventHandler(this.lbSubItems_DrawItem);
			this.lbSubItems.SelectedIndexChanged += new global::System.EventHandler(this.lbSubItems_SelectedIndexChanged);
			this.lbSubItems.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.lbSubItems_KeyDown);
			this.lbSubItems.MouseDoubleClick += new global::System.Windows.Forms.MouseEventHandler(this.lbSubItems_MouseDoubleClick);
			base.AcceptButton = this.btnOK;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
			base.CancelButton = this.btnCancel;
			base.ClientSize = new global::System.Drawing.Size(434, 537);
			base.Controls.Add(this.tabControl);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOK);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			this.MinimumSize = new global::System.Drawing.Size(450, 575);
			base.Name = "CommandEditorForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Edit command";
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.CommandEditorForm_FormClosing);
			base.Load += new global::System.EventHandler(this.CommandEditorForm_Load);
			((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			this.pnlScriptingCommand.ResumeLayout(false);
			this.pnlScriptingCommand.PerformLayout();
			this.pnlArgumentsBase.ResumeLayout(false);
			this.pnlArguments.ResumeLayout(false);
			this.pnlArguments.PerformLayout();
			this.pnlGroup.ResumeLayout(false);
			this.pnlGroup.PerformLayout();
			this.pnlBuiltIn.ResumeLayout(false);
			this.pnlBuiltIn.PerformLayout();
			this.gbOptions.ResumeLayout(false);
			this.tabControl.ResumeLayout(false);
			this.tabPageMain.ResumeLayout(false);
			this.tabPageMain.PerformLayout();
			this.tabControlFile.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.pnlFile.ResumeLayout(false);
			this.pnlFile.PerformLayout();
			this.tabPage2.ResumeLayout(false);
			this.tabPage2.PerformLayout();
			this.tabPage3.ResumeLayout(false);
			this.tabPage3.PerformLayout();
			this.tabPageSubItems.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		global::System.Collections.Generic.List<global::System.Drawing.Image> ImageTrash = new global::System.Collections.Generic.List<global::System.Drawing.Image>();

		global::System.Drawing.Bitmap bmpDummy = global::QTTabBarLib.Resources_Image.dummy16;

		global::System.ComponentModel.IContainer components;

		global::System.Windows.Forms.PictureBox pictureBox1;

		global::System.Windows.Forms.Label lblIconPath;

		global::System.Windows.Forms.TextBox tbDisplayText;

		global::System.Windows.Forms.TextBox tbIconPath;

		global::System.Windows.Forms.ComboBox cmbType;

		global::System.Windows.Forms.CheckBox chbLabelEnabled;

		global::QTTabBarLib.DoubleBufferedListBox lbSubItems;

		global::System.Windows.Forms.Button btnCreateSubItem;

		global::System.Windows.Forms.Button btnDeleteSubItem;

		global::System.Windows.Forms.Button btnEditSubItem;

		global::System.Windows.Forms.Button btnOK;

		global::System.Windows.Forms.Button btnCancel;

		global::System.Windows.Forms.Button btnChooseIcon;

		global::System.Windows.Forms.Label lblSCArgs;

		global::System.Windows.Forms.TextBox tbArg1;

		global::System.Windows.Forms.TextBox tbArg2;

		global::System.Windows.Forms.TextBox tbArg3;

		global::System.Windows.Forms.TextBox tbFilePath;

		global::System.Windows.Forms.Label lblPath;

		global::System.Windows.Forms.Button btnBrowsePath;

		global::System.Windows.Forms.Panel pnlScriptingCommand;

		global::System.Windows.Forms.Panel pnlFile;

		global::System.Windows.Forms.Panel pnlGroup;

		global::System.Windows.Forms.Panel pnlBuiltIn;

		global::System.Windows.Forms.Label lblWorkDir;

		global::System.Windows.Forms.Button btnFileTokenForWorkDir;

		global::System.Windows.Forms.TextBox tbFileWorkDir;

		global::System.Windows.Forms.Label lblFileArgs;

		global::System.Windows.Forms.Button btnFileTokenForArg;

		global::System.Windows.Forms.TextBox tbFileArgs;

		global::System.Windows.Forms.CheckBox chbGroupExpand;

		global::System.Windows.Forms.Button btnChooseImage;

		global::System.Windows.Forms.TextBox tbFileVerb;

		global::System.Windows.Forms.Label lblFileVerb;

		global::System.Windows.Forms.TextBox tbKeyshortcut;

		global::System.Windows.Forms.Button btnDownSubItem;

		global::System.Windows.Forms.Button btnUpSubItem;

		global::System.Windows.Forms.CheckBox chbKeyShortcut;

		global::System.Windows.Forms.ToolTip toolTip1;

		global::System.Windows.Forms.CheckBox chbFileAllowDrop;

		global::System.Windows.Forms.CheckBox chbFileSkipResolution;

		global::QTTabBarLib.LabeledNumericUpDown lnFileTimeout;

		global::System.Windows.Forms.GroupBox gbOptions;

		global::QTTabBarLib.WheelableTabControl tabControlFile;

		global::System.Windows.Forms.TabPage tabPage1;

		global::System.Windows.Forms.TabPage tabPage2;

		global::System.Windows.Forms.Label lblScriptingCommand;

		global::System.Windows.Forms.Label lblGroupAction;

		global::System.Windows.Forms.Label lblGropName;

		global::System.Windows.Forms.Label lblBuilinCommand;

		global::System.Windows.Forms.Label lblType;

		global::System.Windows.Forms.Label lblSubType;

		global::System.Windows.Forms.ComboBox cmbBuiltInCommandID;

		global::System.Windows.Forms.ComboBox cmbSubType;

		global::System.Windows.Forms.ComboBox cmbScriptingCommand;

		global::System.Windows.Forms.ComboBox cmbGroupAction;

		global::QTTabBarLib.AutoWidthComboBox cmbGroupName;

		global::System.Windows.Forms.Label lblFileAction;

		global::QTTabBarLib.AutoWidthComboBox cmbFileAction;

		global::System.Windows.Forms.Label lblArg3;

		global::System.Windows.Forms.Label lblArg2;

		global::System.Windows.Forms.Label lblArg1;

		global::System.Windows.Forms.CheckBox chbFileExpand;

		global::System.Windows.Forms.Button btnTokenForArg3;

		global::System.Windows.Forms.Button btnTokenForArg2;

		global::System.Windows.Forms.Button btnTokenForArg1;

		global::System.Windows.Forms.Panel pnlArguments;

		global::System.Windows.Forms.Button btnTokenForArg8;

		global::System.Windows.Forms.TextBox tbArg8;

		global::System.Windows.Forms.Label lblArg8;

		global::System.Windows.Forms.Button btnTokenForArg7;

		global::System.Windows.Forms.TextBox tbArg7;

		global::System.Windows.Forms.Label lblArg7;

		global::System.Windows.Forms.Button btnTokenForArg6;

		global::System.Windows.Forms.TextBox tbArg6;

		global::System.Windows.Forms.Label lblArg6;

		global::System.Windows.Forms.Button btnTokenForArg5;

		global::System.Windows.Forms.TextBox tbArg5;

		global::System.Windows.Forms.Label lblArg5;

		global::System.Windows.Forms.Button btnTokenForArg4;

		global::System.Windows.Forms.TextBox tbArg4;

		global::System.Windows.Forms.Label lblArg4;

		global::System.Windows.Forms.CheckBox chbImageEnabled;

		global::System.Windows.Forms.TabControl tabControl;

		global::System.Windows.Forms.TabPage tabPageMain;

		global::QTTabBarLib.LineControl lineControl2;

		global::QTTabBarLib.LineControl lineControl1;

		global::System.Windows.Forms.TabPage tabPageSubItems;

		global::System.Windows.Forms.CheckBox chbFixation;

		global::System.Windows.Forms.Panel pnlPlugin;

		global::System.Windows.Forms.ListBox lbGroups;

		global::System.Windows.Forms.Button btnAddGroup;

		global::System.Windows.Forms.Button btnRemoveGroup;

		global::System.Windows.Forms.Button btnCopySubItem;

		global::QTTabBarLib.QLinkLabel llScriptingComnmnads;

		global::System.Windows.Forms.ComboBox cmbTargetView;

		global::System.Windows.Forms.Label lblTargetView;

		global::QTTabBarLib.LabeledComboBox lcFileWindowSize;

		global::System.Windows.Forms.Panel pnlArgumentsBase;

		global::System.Windows.Forms.Button btnCommandFinder;

		global::System.Windows.Forms.TabPage tabPage3;

		global::System.Windows.Forms.Label lblScript;

		global::QTTabBarLib.LabeledNumericUpDown lnScriptTimeout;

		global::System.Windows.Forms.CheckBox chbScriptWaitReturn;
	}
}
