using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class BusyForm : DpiAwareForm
	{
		public BusyForm(string path, IntPtr hwnd, int msecTimeout)
		{
			this.InitializeComponent();
			WindowsFormsUtils.DisableCompatibleTextRenderings(this);
			this.Font = Graphic.CreateDefaultFont();
			this.msecTimeout = msecTimeout;
			base.StartPosition = ((hwnd != IntPtr.Zero) ? FormStartPosition.Manual : FormStartPosition.CenterScreen);
			this.Text = "QTTabBar";
			this.lblMsg.Text = string.Format(StringResources.Dialogs._Dialog[1], path);
			if (hwnd != IntPtr.Zero)
			{
				Rectangle windowRect = PInvoke.GetWindowRect(hwnd);
				base.Location = new Point(windowRect.X + (windowRect.Width - base.Width) / 2, windowRect.Y + (windowRect.Height - base.Height) / 2);
			}
			else
			{
				base.Location = Control.MousePosition;
			}
			base.ScaleBeforeHandleIsCreated(base.Location);
		}

		void BusyForm_Load(object sender, EventArgs e)
		{
			if (!base.DesignMode)
			{
				this.timer.Interval = this.msecTimeout;
				this.timer.Enabled = true;
			}
		}

		void buttonOK_Click(object sender, EventArgs e)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		void timer_Tick(object sender, EventArgs e)
		{
			this.timer.Enabled = false;
			base.DialogResult = DialogResult.Cancel;
		}

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}

		int msecTimeout;
	}
}
