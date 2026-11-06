using System;
using System.ComponentModel;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class RenameDialog : DpiAwareForm
	{
		public RenameDialog()
		{
			this.InitializeComponent();
			this.buttonOK.Text = StringResources.Dialogs.Buttons[0];
			this.buttonCancel.Text = StringResources.Dialogs.Buttons[1];
			this.Font = Graphic.CreateDefaultFont();
		}

		public DialogResult ShowDialog(IntPtr hwnd, string name, string caption)
		{
			this.textBox1.Text = name;
			this.Text = caption;
			Rectangle windowRect = PInvoke.GetWindowRect(hwnd);
			base.Location = new Point(windowRect.X + (windowRect.Width - base.Width) / 2, windowRect.Y + (windowRect.Height - base.Height) / 2);
			base.ScaleBeforeHandleIsCreated(base.Location);
			return base.ShowDialog();
		}

		public string NewName
		{
			get
			{
				if (this.Sanitize)
				{
					return PathString.SanitizeNameString(this.textBox1.Text);
				}
				return this.textBox1.Text;
			}
		}

		public bool Sanitize { get; set; }

		public bool AllowEmpty { get; set; }

		void RenameDialog_Shown(object sender, EventArgs e)
		{
			this.textBox1.SelectAll();
			this.textBox1.Focus();
		}

		void textBox1_TextChanged(object sender, EventArgs e)
		{
			if (this.Sanitize)
			{
				string text = this.textBox1.Text;
				for (int i = 0; i < text.Length; i++)
				{
					if (!PathString.IsValidFileNameChar(text[i]))
					{
						this.Sanitize = false;
						this.textBox1.Text = PathString.SanitizeNameString(this.textBox1.Text);
						this.Sanitize = true;
						SystemSounds.Hand.Play2();
						break;
					}
				}
			}
			this.buttonOK.Enabled = (this.AllowEmpty || this.textBox1.TextLength > 0);
		}
	}
}
