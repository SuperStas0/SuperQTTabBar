namespace QTTabBarLib
{
	sealed partial class NewGroupOrLibraryForm : global::QTTabBarLib.DpiAwareForm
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
			this.buttonOK = new global::System.Windows.Forms.Button();
			this.buttonCancel = new global::System.Windows.Forms.Button();
			this.label1 = new global::System.Windows.Forms.Label();
			this.textBox1 = new global::System.Windows.Forms.TextBox();
			this.cbAddAll = new global::System.Windows.Forms.CheckBox();
			base.SuspendLayout();
			this.buttonOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.buttonOK.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.buttonOK.Enabled = false;
			this.buttonOK.Location = new global::System.Drawing.Point(270, 59);
			this.buttonOK.Margin = new global::System.Windows.Forms.Padding(4);
			this.buttonOK.Name = "buttonOK";
			this.buttonOK.Size = new global::System.Drawing.Size(100, 29);
			this.buttonOK.TabIndex = 0;
			this.buttonOK.Text = "OK";
			this.buttonOK.Click += new global::System.EventHandler(this.buttonOK_Click);
			this.buttonCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.buttonCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.buttonCancel.Location = new global::System.Drawing.Point(378, 59);
			this.buttonCancel.Margin = new global::System.Windows.Forms.Padding(4);
			this.buttonCancel.Name = "buttonCancel";
			this.buttonCancel.Size = new global::System.Drawing.Size(100, 29);
			this.buttonCancel.TabIndex = 1;
			this.buttonCancel.Text = "Cancel";
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(16, 21);
			this.label1.Margin = new global::System.Windows.Forms.Padding(4, 0, 4, 0);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(0, 20);
			this.label1.TabIndex = 4;
			this.textBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.textBox1.Location = new global::System.Drawing.Point(166, 13);
			this.textBox1.Margin = new global::System.Windows.Forms.Padding(4);
			this.textBox1.MaxLength = 64;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new global::System.Drawing.Size(312, 27);
			this.textBox1.TabIndex = 2;
			this.textBox1.TextChanged += new global::System.EventHandler(this.textBox1_TextChanged);
			this.cbAddAll.AutoSize = true;
			this.cbAddAll.Location = new global::System.Drawing.Point(13, 55);
			this.cbAddAll.Margin = new global::System.Windows.Forms.Padding(4);
			this.cbAddAll.Name = "cbAddAll";
			this.cbAddAll.Size = new global::System.Drawing.Size(18, 17);
			this.cbAddAll.TabIndex = 3;
			base.AcceptButton = this.buttonOK;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.CancelButton = this.buttonCancel;
			base.ClientSize = new global::System.Drawing.Size(491, 103);
			base.Controls.Add(this.cbAddAll);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.buttonCancel);
			base.Controls.Add(this.buttonOK);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.Margin = new global::System.Windows.Forms.Padding(4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "NewGroupOrLibraryForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		global::System.ComponentModel.IContainer components;

		global::System.Windows.Forms.Button buttonOK;

		global::System.Windows.Forms.Button buttonCancel;

		global::System.Windows.Forms.Label label1;

		global::System.Windows.Forms.TextBox textBox1;

		global::System.Windows.Forms.CheckBox cbAddAll;
	}
}
