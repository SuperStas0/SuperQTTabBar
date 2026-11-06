using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class InputBox : DpiAwareForm
	{
		InputBox()
		{
			this.InitializeComponent();
		}

		public static string Show(IWin32Window window, string text, string defaultText, bool fPassword)
		{
			using (InputBox inputBox = new InputBox())
			{
				inputBox.label.Text = text;
				inputBox.tbText.Text = defaultText;
				inputBox.tbText.UseSystemPasswordChar = fPassword;
				if (window == null || window.Handle == IntPtr.Zero)
				{
					inputBox.StartPosition = FormStartPosition.CenterScreen;
					inputBox.Location = Control.MousePosition;
				}
				else
				{
					Rectangle windowRect = PInvoke.GetWindowRect(window.Handle);
					inputBox.Location = new Point(windowRect.X + (windowRect.Width - inputBox.Width) / 2, windowRect.Y + (windowRect.Height - inputBox.Height) / 2);
				}
				inputBox.ScaleBeforeHandleIsCreated(inputBox.Location);
				if (DialogResult.OK == inputBox.ShowDialog(window))
				{
					return inputBox.tbText.Text;
				}
			}
			return null;
		}
	}
}
