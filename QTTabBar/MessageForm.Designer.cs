namespace QTTabBarLib
{
	sealed partial class MessageForm : global::QTTabBarLib.DpiAwareForm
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
			this.components = new global::System.ComponentModel.Container();
			this.btnOk = new global::System.Windows.Forms.Button();
			this.btnCancel = new global::System.Windows.Forms.Button();
			this.panel = new global::System.Windows.Forms.Panel();
			this.checkBoxNoShowAnymore = new global::System.Windows.Forms.CheckBox();
			this.progressBar = new global::System.Windows.Forms.ProgressBar();
			this.labelMessage = new global::System.Windows.Forms.Label();
			this.pictureBoxIcon = new global::System.Windows.Forms.PictureBox();
			this.timerClose = new global::System.Windows.Forms.Timer(this.components);
			this.labelCounter = new global::System.Windows.Forms.Label();
			this.btnDiagnostics = new global::System.Windows.Forms.Button();
			this.flowLayoutPanel1 = new global::System.Windows.Forms.FlowLayoutPanel();
			this.panel.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBoxIcon).BeginInit();
			this.flowLayoutPanel1.SuspendLayout();
			base.SuspendLayout();
			this.btnOk.AutoSize = true;
			this.btnOk.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.btnOk.Location = new global::System.Drawing.Point(118, 3);
			this.btnOk.Name = "btnOk";
			this.btnOk.Size = new global::System.Drawing.Size(109, 35);
			this.btnOk.TabIndex = 0;
			this.btnOk.Text = "OK";
			this.btnOk.UseVisualStyleBackColor = true;
			this.btnOk.Visible = false;
			this.btnOk.Click += new global::System.EventHandler(this.btnOk_Click);
			this.btnCancel.AutoSize = true;
			this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new global::System.Drawing.Point(233, 3);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new global::System.Drawing.Size(109, 35);
			this.btnCancel.TabIndex = 1;
			this.btnCancel.Text = "Cancel";
			this.btnCancel.UseVisualStyleBackColor = true;
			this.btnCancel.Visible = false;
			this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
			this.panel.BackColor = global::System.Drawing.SystemColors.Window;
			this.panel.Controls.Add(this.checkBoxNoShowAnymore);
			this.panel.Controls.Add(this.progressBar);
			this.panel.Controls.Add(this.labelMessage);
			this.panel.Controls.Add(this.pictureBoxIcon);
			this.panel.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.panel.Location = new global::System.Drawing.Point(0, 0);
			this.panel.Margin = new global::System.Windows.Forms.Padding(4);
			this.panel.Name = "panel";
			this.panel.Size = new global::System.Drawing.Size(506, 111);
			this.panel.TabIndex = 1;
			this.checkBoxNoShowAnymore.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.checkBoxNoShowAnymore.AutoSize = true;
			this.checkBoxNoShowAnymore.ForeColor = global::System.Drawing.SystemColors.GrayText;
			this.checkBoxNoShowAnymore.Location = new global::System.Drawing.Point(86, 91);
			this.checkBoxNoShowAnymore.Margin = new global::System.Windows.Forms.Padding(4);
			this.checkBoxNoShowAnymore.Name = "checkBoxNoShowAnymore";
			this.checkBoxNoShowAnymore.Size = new global::System.Drawing.Size(15, 14);
			this.checkBoxNoShowAnymore.TabIndex = 3;
			this.checkBoxNoShowAnymore.UseVisualStyleBackColor = true;
			this.checkBoxNoShowAnymore.Visible = false;
			this.progressBar.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.progressBar.Location = new global::System.Drawing.Point(22, 82);
			this.progressBar.Margin = new global::System.Windows.Forms.Padding(4);
			this.progressBar.Name = "progressBar";
			this.progressBar.Size = new global::System.Drawing.Size(464, 18);
			this.progressBar.TabIndex = 2;
			this.progressBar.Visible = false;
			this.labelMessage.AutoSize = true;
			this.labelMessage.Location = new global::System.Drawing.Point(86, 24);
			this.labelMessage.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelMessage.MaximumSize = new global::System.Drawing.Size(400, 0);
			this.labelMessage.MinimumSize = new global::System.Drawing.Size(0, 59);
			this.labelMessage.Name = "labelMessage";
			this.labelMessage.Size = new global::System.Drawing.Size(0, 59);
			this.labelMessage.TabIndex = 0;
			this.pictureBoxIcon.Location = new global::System.Drawing.Point(22, 22);
			this.pictureBoxIcon.Margin = new global::System.Windows.Forms.Padding(4);
			this.pictureBoxIcon.Name = "pictureBoxIcon";
			this.pictureBoxIcon.Size = new global::System.Drawing.Size(40, 40);
			this.pictureBoxIcon.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBoxIcon.TabIndex = 1;
			this.pictureBoxIcon.TabStop = false;
			this.timerClose.Interval = 1000;
			this.timerClose.Tick += new global::System.EventHandler(this.timerClose_Tick);
			this.labelCounter.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.labelCounter.AutoSize = true;
			this.labelCounter.ForeColor = global::System.Drawing.SystemColors.GrayText;
			this.labelCounter.Location = new global::System.Drawing.Point(26, 132);
			this.labelCounter.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.labelCounter.Name = "labelCounter";
			this.labelCounter.Size = new global::System.Drawing.Size(0, 15);
			this.labelCounter.TabIndex = 0;
			this.btnDiagnostics.AutoSize = true;
			this.btnDiagnostics.Location = new global::System.Drawing.Point(3, 3);
			this.btnDiagnostics.Name = "btnDiagnostics";
			this.btnDiagnostics.Size = new global::System.Drawing.Size(109, 35);
			this.btnDiagnostics.TabIndex = 2;
			this.btnDiagnostics.Text = "&Diagnostics";
			this.btnDiagnostics.UseVisualStyleBackColor = true;
			this.btnDiagnostics.Visible = false;
			this.btnDiagnostics.Click += new global::System.EventHandler(this.btnDiagnostics_Click);
			this.flowLayoutPanel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.flowLayoutPanel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.flowLayoutPanel1.Controls.Add(this.btnCancel);
			this.flowLayoutPanel1.Controls.Add(this.btnOk);
			this.flowLayoutPanel1.Controls.Add(this.btnDiagnostics);
			this.flowLayoutPanel1.FlowDirection = global::System.Windows.Forms.FlowDirection.RightToLeft;
			this.flowLayoutPanel1.Location = new global::System.Drawing.Point(149, 118);
			this.flowLayoutPanel1.Name = "flowLayoutPanel1";
			this.flowLayoutPanel1.Size = new global::System.Drawing.Size(345, 41);
			this.flowLayoutPanel1.TabIndex = 4;
			this.flowLayoutPanel1.WrapContents = false;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.btnOk;
			base.ClientSize = new global::System.Drawing.Size(506, 168);
			base.Controls.Add(this.flowLayoutPanel1);
			base.Controls.Add(this.labelCounter);
			base.Controls.Add(this.panel);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.Margin = new global::System.Windows.Forms.Padding(4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "MessageForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.MessageForm_FormClosing);
			base.Shown += new global::System.EventHandler(this.MessageForm_Shown);
			this.panel.ResumeLayout(false);
			this.panel.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.pictureBoxIcon).EndInit();
			this.flowLayoutPanel1.ResumeLayout(false);
			this.flowLayoutPanel1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		global::System.ComponentModel.IContainer components;

		global::System.Windows.Forms.Button btnOk;

		global::System.Windows.Forms.Button btnCancel;

		global::System.Windows.Forms.Panel panel;

		global::System.Windows.Forms.Label labelMessage;

		global::System.Windows.Forms.PictureBox pictureBoxIcon;

		global::System.Windows.Forms.Timer timerClose;

		global::System.Windows.Forms.Label labelCounter;

		global::System.Windows.Forms.ProgressBar progressBar;

		global::System.Windows.Forms.CheckBox checkBoxNoShowAnymore;

		global::System.Windows.Forms.Button btnDiagnostics;

		global::System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
	}
}
