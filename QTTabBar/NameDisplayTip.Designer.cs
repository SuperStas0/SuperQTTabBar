namespace QTTabBarLib
{
	sealed partial class NameDisplayTip : global::QTTabBarLib.DpiAwareForm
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
			base.SuspendLayout();
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			this.ForeColor = global::System.Drawing.SystemColors.WindowText;
			base.ClientSize = new global::System.Drawing.Size(162, 22);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "NameDisplayTipWindow";
			base.ResumeLayout(false);
		}

		global::System.ComponentModel.IContainer components;
	}
}
