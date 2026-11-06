namespace QTTabBarLib
{
	sealed partial class MessageListenerWindow : global::System.Windows.Forms.Form
	{
		protected override void Dispose(bool disposing)
		{
			if (disposing && global::QTTabBarLib.MessageListenerWindow.keyFinder != null)
			{
				global::QTTabBarLib.MessageListenerWindow.keyFinder.Dispose();
			}
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			base.SuspendLayout();
			this.Text = "QTTabBarMessageListenerWindow";
			base.ResumeLayout(false);
		}

		static global::QTTabBarLib.KeyboardShortcutFinder keyFinder;

		global::System.ComponentModel.IContainer components;
	}
}
