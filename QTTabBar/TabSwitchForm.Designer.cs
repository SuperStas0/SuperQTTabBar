namespace QTTabBarLib
{
	sealed partial class TabSwitchForm : global::QTTabBarLib.DpiAwareForm
	{
		protected override void Dispose(bool disposing)
		{
			if (this.fntMenu != null)
			{
				this.fntMenu.Dispose();
				this.fntMenu = null;
			}
			if (this.fntMenuBold != null)
			{
				this.fntMenuBold.Dispose();
				this.fntMenuBold = null;
			}
			if (this.fntInfo != null)
			{
				this.fntInfo.Dispose();
				this.fntInfo = null;
			}
			if (this.imageCache != null)
			{
				this.imageCache.Dispose();
				this.imageCache = null;
			}
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			this.toolTipSwitcher = new global::System.Windows.Forms.ToolTip(this.components);
			this.panelBusyAnimation = new global::QTTabBarLib.BusyAnimationPanel();
			((global::System.ComponentModel.ISupportInitialize)this.panelBusyAnimation).BeginInit();
			base.SuspendLayout();
			this.toolTipSwitcher.ShowAlways = true;
			this.panelBusyAnimation.Location = new global::System.Drawing.Point(100, 100);
			this.panelBusyAnimation.Name = "panelBusyAnimation";
			this.panelBusyAnimation.Size = new global::System.Drawing.Size(25, 25);
			this.panelBusyAnimation.TabIndex = 0;
			this.panelBusyAnimation.TabStop = false;
			this.panelBusyAnimation.Visible = false;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(272, 304);
			base.ControlBox = false;
			base.Controls.Add(this.panelBusyAnimation);
			this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "TabSwitchForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			((global::System.ComponentModel.ISupportInitialize)this.panelBusyAnimation).EndInit();
			base.ResumeLayout(false);
		}

		global::System.Drawing.Font fntMenu;

		global::System.Drawing.Font fntMenuBold;

		global::System.Drawing.Font fntInfo;

		global::QTTabBarLib.ResourceCache<global::QTTabBarLib.BmpCacheKey, global::System.Drawing.Bitmap> imageCache = new global::QTTabBarLib.ResourceCache<global::QTTabBarLib.BmpCacheKey, global::System.Drawing.Bitmap>(new global::System.Func<global::QTTabBarLib.BmpCacheKey, global::System.Drawing.Bitmap>(global::QTTabBarLib.KeyResourceConverters.ToBitmap), true);

		global::System.ComponentModel.IContainer components;

		global::System.Windows.Forms.ToolTip toolTipSwitcher;

		global::QTTabBarLib.BusyAnimationPanel panelBusyAnimation;
	}
}
