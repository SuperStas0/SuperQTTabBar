namespace QTTabBarLib
{
	partial class FullscreenPlayer : global::QTTabBarLib.DpiAwareForm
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
			this.mediaPreviewControlHost = new global::QTTabBarLib.MediaPreviewControlHost(null, true);
			this.pictureInfoPanel = new global::QTTabBarLib.PictureInfoPanel();
			base.SuspendLayout();
			this.mediaPreviewControlHost.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.mediaPreviewControlHost.Location = new global::System.Drawing.Point(0, 0);
			this.mediaPreviewControlHost.Name = "mediaPreviewControlHost";
			this.mediaPreviewControlHost.Size = new global::System.Drawing.Size(512, 512);
			this.mediaPreviewControlHost.TabIndex = 0;
			this.mediaPreviewControlHost.Text = "mediaPreviewControlHost1";
			this.mediaPreviewControlHost.MediaOpening += new global::System.EventHandler<global::QTTabBarLib.QMediaEventArgs>(this.mediaPreviewControlHost_MediaOpening);
			this.mediaPreviewControlHost.MediaOpened += new global::System.ComponentModel.CancelEventHandler(this.mediaPreviewControlHost_MediaOpened);
			this.mediaPreviewControlHost.MediaEnded += new global::System.EventHandler(this.mediaPreviewControlHost_MediaEnded);
			this.mediaPreviewControlHost.PlayerMouseDown += new global::System.Windows.Input.MouseButtonEventHandler(this.mediaPreviewControlHost_PlayerMouseDown);
			this.mediaPreviewControlHost.PlayerMouseUp += new global::System.Windows.Input.MouseButtonEventHandler(this.mediaPreviewControlHost_PlayerMouseUp);
			this.mediaPreviewControlHost.PlayerDoubleClick += new global::System.EventHandler(this.mediaPreviewControlHost_DoubleClick);
			this.mediaPreviewControlHost.PlayerMouseMove += new global::System.Windows.Input.MouseEventHandler(this.mediaPreviewControlHost_PlayerMouseMove);
			this.mediaPreviewControlHost.ButtonClicked += new global::System.EventHandler(this.mediaPreviewControlHost_LockButtonClicked);
			this.pictureInfoPanel.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureInfoPanel.Location = new global::System.Drawing.Point(0, 0);
			this.pictureInfoPanel.DoubleClick += new global::System.EventHandler(this.pictureInfoPanel_DoubleClick);
			this.pictureInfoPanel.MouseClick += new global::System.Windows.Forms.MouseEventHandler(this.pictureInfoPanel_MouseClick);
			this.pictureInfoPanel.MouseMove += new global::System.Windows.Forms.MouseEventHandler(this.pictureInfoPanel_MouseMove);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
			this.BackColor = global::System.Drawing.Color.Black;
			base.ClientSize = new global::System.Drawing.Size(512, 512);
			base.Controls.Add(this.mediaPreviewControlHost);
			base.Controls.Add(this.pictureInfoPanel);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.KeyPreview = true;
			base.Name = "FullscreenPlayer";
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "QTTabBar Fullscreen Player";
			base.ResumeLayout(false);
		}

		global::System.ComponentModel.IContainer components;

		internal global::QTTabBarLib.MediaPreviewControlHost mediaPreviewControlHost;

		internal global::QTTabBarLib.PictureInfoPanel pictureInfoPanel;
	}
}
