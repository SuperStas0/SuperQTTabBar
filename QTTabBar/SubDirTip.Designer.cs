namespace QTTabBarLib
{
	sealed partial class SubDirTip : global::QTTabBarLib.DpiAwareForm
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
			this.contextMenuSubDir = new global::QTTabBarLib.FolderDropDownMenu(this.components, false, false, true, this.hwndDialogParent, false, true, true);
			base.SuspendLayout();
			this.contextMenuSubDir.SpaceKeyExecute = true;
			this.contextMenuSubDir.CheckOnEdgeClick = true;
			this.contextMenuSubDir.BeforeAddItemsRangeVirtual += new global::System.EventHandler(this.contextMenuSubDir_BeforeAddItemsRangeVirtual);
			this.contextMenuSubDir.Opening += new global::System.ComponentModel.CancelEventHandler(this.contextMenuSubDir_Opening);
			this.contextMenuSubDir.Closed += new global::System.Windows.Forms.ToolStripDropDownClosedEventHandler(this.contextMenuSubDir_Closed);
			this.contextMenuSubDir.ItemClicked += new global::System.Windows.Forms.ToolStripItemClickedEventHandler(this.ddmr_ItemClicked);
			this.contextMenuSubDir.ItemRightClicked += new global::System.EventHandler<global::QTTabBarLib.ItemRightClickedEventArgs>(this.ddmr_ItemRightClicked);
			this.contextMenuSubDir.ItemMiddleClicked += new global::System.EventHandler<global::QTTabBarLib.ItemRightClickedEventArgs>(this.ddmr_ItemMiddleClicked);
			this.contextMenuSubDir.MenuDragMove += new global::System.Windows.Forms.MouseEventHandler(this.ddmr_MenuDragMove);
			this.contextMenuSubDir.MouseLeave += new global::System.EventHandler(this.ddmr_MouseLeave);
			this.contextMenuSubDir.MenuMouseUpBeforeDragStart += new global::System.EventHandler(this.ddmr_MenuMouseUpBeforeDragStart);
			this.contextMenuSubDir.MenuScroll += new global::System.EventHandler(this.ddmr_MenuScroll);
			this.contextMenuSubDir.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.ddmr_KeyUp);
			this.contextMenuSubDir.PreviewKeyDown += new global::System.Windows.Forms.PreviewKeyDownEventHandler(this.ddmr_PreviewKeyDown);
			this.contextMenuSubDir.MenuDragEnter += new global::System.EventHandler(this.ddmr_MenuDragEnter);
			this.contextMenuSubDir.MenuMouseMove += new global::System.EventHandler<global::QTTabBarLib.QMenuMouseEventArgs>(this.ddmr_MenuMouseMove);
			this.contextMenuSubDir.MenuMouseDown += new global::System.EventHandler<global::QTTabBarLib.QMenuMouseEventArgs>(this.ddmr_MenuMouseDown);
			this.contextMenuSubDir.MenuMouseUp += new global::System.EventHandler<global::QTTabBarLib.QMenuMouseEventArgs>(this.ddmr_MenuMouseUp);
			this.contextMenuSubDir.Renaming += new global::System.EventHandler<global::QTTabBarLib.QCancelEventArgs>(this.ddmr_Renaming);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(this.tipSize, this.tipSize);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.Opacity = 0.0;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "SubFolderTipWindow";
			base.ResumeLayout(false);
		}

		int tipSize = global::QTTabBarLib.Graphic.ScaleBy(global::QTTabBarLib.DpiManager.SystemScaling, 15);

		global::System.IntPtr hwndDialogParent;

		global::System.ComponentModel.IContainer components;

		global::QTTabBarLib.FolderDropDownMenu contextMenuSubDir;
	}
}
