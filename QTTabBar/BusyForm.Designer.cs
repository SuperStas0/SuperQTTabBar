namespace QTTabBarLib
{
	sealed partial class BusyForm : global::QTTabBarLib.DpiAwareForm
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
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::QTTabBarLib.BusyForm));
			this.buttonOK = new global::System.Windows.Forms.Button();
			this.lblMsg = new global::System.Windows.Forms.Label();
			this.timer = new global::System.Windows.Forms.Timer(this.components);
			this.busyAnimationPanel1 = new global::QTTabBarLib.BusyAnimationPanel();
			((global::System.ComponentModel.ISupportInitialize)this.busyAnimationPanel1).BeginInit();
			base.SuspendLayout();
			this.buttonOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.buttonOK.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.buttonOK.Location = new global::System.Drawing.Point(319, 123);
			this.buttonOK.Name = "buttonOK";
			this.buttonOK.Size = new global::System.Drawing.Size(94, 29);
			this.buttonOK.TabIndex = 0;
			this.buttonOK.Text = "&OK";
			this.buttonOK.UseVisualStyleBackColor = true;
			this.buttonOK.Click += new global::System.EventHandler(this.buttonOK_Click);
			this.lblMsg.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.lblMsg.AutoEllipsis = true;
			this.lblMsg.Location = new global::System.Drawing.Point(69, 9);
			this.lblMsg.Name = "lblMsg";
			this.lblMsg.Size = new global::System.Drawing.Size(310, 94);
			this.lblMsg.TabIndex = 2;
			this.lblMsg.UseMnemonic = false;
			this.timer.Tick += new global::System.EventHandler(this.timer_Tick);
			this.busyAnimationPanel1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("busyAnimationPanel1.Image");
			this.busyAnimationPanel1.Location = new global::System.Drawing.Point(18, 18);
			this.busyAnimationPanel1.Name = "busyAnimationPanel1";
			this.busyAnimationPanel1.Size = new global::System.Drawing.Size(25, 25);
			this.busyAnimationPanel1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.busyAnimationPanel1.TabIndex = 1;
			this.busyAnimationPanel1.TabStop = false;
			base.AcceptButton = this.buttonOK;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.buttonOK;
			base.ClientSize = new global::System.Drawing.Size(425, 164);
			base.ControlBox = false;
			base.Controls.Add(this.buttonOK);
			base.Controls.Add(this.lblMsg);
			base.Controls.Add(this.busyAnimationPanel1);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.Margin = new global::System.Windows.Forms.Padding(3, 4, 3, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "BusyForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "Now Searching...";
			base.TopMost = true;
			base.Load += new global::System.EventHandler(this.BusyForm_Load);
			((global::System.ComponentModel.ISupportInitialize)this.busyAnimationPanel1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		global::System.ComponentModel.IContainer components;

		global::System.Windows.Forms.Button buttonOK;

		global::QTTabBarLib.BusyAnimationPanel busyAnimationPanel1;

		global::System.Windows.Forms.Label lblMsg;

		global::System.Windows.Forms.Timer timer;
	}
}
