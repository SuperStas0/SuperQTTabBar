namespace QTTabBarLib
{
	partial class CreateLinkForm : global::QTTabBarLib.DpiAwareForm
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
			this.lblSourcePath = new global::System.Windows.Forms.Label();
			this.lblTargetPath = new global::System.Windows.Forms.Label();
			this.tbTarget = new global::System.Windows.Forms.TextBox();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.rbHard = new global::System.Windows.Forms.RadioButton();
			this.rbJunction = new global::System.Windows.Forms.RadioButton();
			this.rbSymbolic = new global::System.Windows.Forms.RadioButton();
			this.btnBrowseTarget = new global::System.Windows.Forms.Button();
			this.btnOK = new global::System.Windows.Forms.Button();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.tbLink = new global::System.Windows.Forms.TextBox();
			this.btnBrowseLink = new global::System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			this.lblSourcePath.AutoSize = true;
			this.lblSourcePath.Location = new global::System.Drawing.Point(12, 20);
			this.lblSourcePath.Name = "lblSourcePath";
			this.lblSourcePath.Size = new global::System.Drawing.Size(94, 20);
			this.lblSourcePath.TabIndex = 0;
			this.lblSourcePath.Text = "Link path";
			this.lblTargetPath.AutoSize = true;
			this.lblTargetPath.Location = new global::System.Drawing.Point(12, 99);
			this.lblTargetPath.Name = "lblTargetPath";
			this.lblTargetPath.Size = new global::System.Drawing.Size(84, 20);
			this.lblTargetPath.TabIndex = 2;
			this.lblTargetPath.Text = "Target path";
			this.tbTarget.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbTarget.Location = new global::System.Drawing.Point(12, 123);
			this.tbTarget.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.tbTarget.Name = "tbTarget";
			this.tbTarget.Size = new global::System.Drawing.Size(359, 27);
			this.tbTarget.TabIndex = 3;
			this.groupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.groupBox1.Controls.Add(this.rbHard);
			this.groupBox1.Controls.Add(this.rbJunction);
			this.groupBox1.Controls.Add(this.rbSymbolic);
			this.groupBox1.Location = new global::System.Drawing.Point(409, 13);
			this.groupBox1.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Padding = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.groupBox1.Size = new global::System.Drawing.Size(203, 143);
			this.groupBox1.TabIndex = 4;
			this.groupBox1.TabStop = false;
			this.rbHard.AutoSize = true;
			this.rbHard.Location = new global::System.Drawing.Point(11, 96);
			this.rbHard.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.rbHard.Name = "rbHard";
			this.rbHard.Size = new global::System.Drawing.Size(133, 24);
			this.rbHard.TabIndex = 2;
			this.rbHard.Text = "Hard link to file";
			this.rbHard.UseVisualStyleBackColor = true;
			this.rbJunction.AutoSize = true;
			this.rbJunction.Location = new global::System.Drawing.Point(11, 60);
			this.rbJunction.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.rbJunction.Name = "rbJunction";
			this.rbJunction.Size = new global::System.Drawing.Size(165, 24);
			this.rbJunction.TabIndex = 1;
			this.rbJunction.Text = "Junction to directory";
			this.rbJunction.UseVisualStyleBackColor = true;
			this.rbSymbolic.AutoSize = true;
			this.rbSymbolic.Checked = true;
			this.rbSymbolic.Location = new global::System.Drawing.Point(11, 24);
			this.rbSymbolic.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.rbSymbolic.Name = "rbSymbolic";
			this.rbSymbolic.Size = new global::System.Drawing.Size(121, 24);
			this.rbSymbolic.TabIndex = 0;
			this.rbSymbolic.TabStop = true;
			this.rbSymbolic.Text = "Symbolic Link";
			this.rbSymbolic.UseVisualStyleBackColor = true;
			this.btnBrowseTarget.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnBrowseTarget.Location = new global::System.Drawing.Point(377, 122);
			this.btnBrowseTarget.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btnBrowseTarget.Name = "btnBrowseTarget";
			this.btnBrowseTarget.Size = new global::System.Drawing.Size(26, 25);
			this.btnBrowseTarget.TabIndex = 4;
			this.btnBrowseTarget.Text = "...";
			this.btnBrowseTarget.UseVisualStyleBackColor = true;
			this.btnBrowseTarget.Click += new global::System.EventHandler(this.btnBrowseTarget_Click);
			this.btnOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnOK.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.btnOK.Location = new global::System.Drawing.Point(405, 164);
			this.btnOK.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new global::System.Drawing.Size(100, 29);
			this.btnOK.TabIndex = 5;
			this.btnOK.Text = "OK";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new global::System.EventHandler(this.btnOK_Click);
			this.btnCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new global::System.Drawing.Point(512, 164);
			this.btnCancel.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new global::System.Drawing.Size(100, 29);
			this.btnCancel.TabIndex = 6;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.tbLink.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.tbLink.Location = new global::System.Drawing.Point(15, 44);
			this.tbLink.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.tbLink.Name = "tbLink";
			this.tbLink.Size = new global::System.Drawing.Size(356, 27);
			this.tbLink.TabIndex = 1;
			this.btnBrowseLink.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.btnBrowseLink.Location = new global::System.Drawing.Point(377, 43);
			this.btnBrowseLink.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			this.btnBrowseLink.Name = "btnBrowseLink";
			this.btnBrowseLink.Size = new global::System.Drawing.Size(26, 25);
			this.btnBrowseLink.TabIndex = 4;
			this.btnBrowseLink.Text = "...";
			this.btnBrowseLink.UseVisualStyleBackColor = true;
			this.btnBrowseLink.Click += new global::System.EventHandler(this.btnBrowseLink_Click);
			base.AcceptButton = this.btnOK;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.btnCancel;
			base.ClientSize = new global::System.Drawing.Size(624, 206);
			base.Controls.Add(this.tbLink);
			base.Controls.Add(this.btnCancel);
			base.Controls.Add(this.btnOK);
			base.Controls.Add(this.btnBrowseLink);
			base.Controls.Add(this.btnBrowseTarget);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.tbTarget);
			base.Controls.Add(this.lblTargetPath);
			base.Controls.Add(this.lblSourcePath);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.KeyPreview = true;
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "CreateLinkForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "Create link";
			base.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.CreateLinkForm_KeyPress);
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		global::System.ComponentModel.IContainer components;

		global::System.Windows.Forms.Label lblSourcePath;

		global::System.Windows.Forms.Label lblTargetPath;

		global::System.Windows.Forms.TextBox tbTarget;

		global::System.Windows.Forms.GroupBox groupBox1;

		global::System.Windows.Forms.RadioButton rbHard;

		global::System.Windows.Forms.RadioButton rbJunction;

		global::System.Windows.Forms.RadioButton rbSymbolic;

		global::System.Windows.Forms.Button btnBrowseTarget;

		global::System.Windows.Forms.Button btnOK;

		global::System.Windows.Forms.Button btnCancel;

		global::System.Windows.Forms.TextBox tbLink;

		global::System.Windows.Forms.Button btnBrowseLink;
	}
}
