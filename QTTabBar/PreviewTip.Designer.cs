namespace QTTabBarLib
{
	sealed partial class PreviewTip : global::QTTabBarLib.DpiAwareForm, global::QTTabBarLib.IPreviewHost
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
			this.picturePanel = new global::QTTabBarLib.PreviewTip.PicturePanel(this);
			this.textPanel = new global::QTTabBarLib.PreviewTip.TextPanel(this);
			this.mediaPreviewControlHost = new global::QTTabBarLib.MediaPreviewControlHost(this, false);
			base.SuspendLayout();
			this.picturePanel.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.previewContent_MouseMove);
			this.textPanel.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.previewContent_MouseMove);
			this.mediaPreviewControlHost.Location = new global::System.Drawing.Point(0, 0);
			this.mediaPreviewControlHost.Size = new global::System.Drawing.Size(360, 64);
			this.mediaPreviewControlHost.MediaOpened += new global::System.ComponentModel.CancelEventHandler(this.mediaPreviewControlHost_MediaOpened);
			this.mediaPreviewControlHost.MediaEnded += new global::System.EventHandler(this.mediaPreviewControlHost_MediaEnded);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(256, 128);
			base.Controls.Add(this.picturePanel);
			base.Controls.Add(this.mediaPreviewControlHost);
			base.Controls.Add(this.textPanel);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "QTTabBar Preview Window";
			base.ResumeLayout(false);
		}

		global::System.ComponentModel.IContainer components;

		global::QTTabBarLib.PreviewTip.PicturePanel picturePanel;

		global::QTTabBarLib.PreviewTip.TextPanel textPanel;

		global::QTTabBarLib.MediaPreviewControlHost mediaPreviewControlHost;
	}
}
