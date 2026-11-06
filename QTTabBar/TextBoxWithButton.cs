using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	class TextBoxWithButton : DpiAwareTextBox
	{
		public event EventHandler ButtonClick;

		public TextBoxWithButton()
		{
			this.button = new TextBoxWithButton.ButtonWOFocusCue
			{
				Cursor = Cursors.Default,
				Visible = false
			};
			this.button.FlatStyle = FlatStyle.Flat;
			this.button.Click += delegate(object o, EventArgs e)
			{
				this.OnButtonClick(e);
			};
			base.Controls.Add(this.button);
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			this.UpdateButtonSize(DpiManager.GetScalingForWindow(base.Handle));
		}

		protected override void Dispose(bool disposing)
		{
			Image image = this.button.Image;
			this.button.Image = null;
			if (image != null)
			{
				image.Dispose();
			}
			base.Dispose(disposing);
		}

		protected override void OnDpiChanged(int oldDpi, int newDpi)
		{
			this.UpdateButtonSize(base.Scaling);
		}

		public Button Button
		{
			get
			{
				return this.button;
			}
		}

		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.button.Location = new Point(base.ClientSize.Width - this.button.Width, 0);
		}

		void OnButtonClick(EventArgs e)
		{
			base.Clear();
			if (this.ButtonClick != null)
			{
				this.ButtonClick(this, e);
			}
		}

		void UpdateButtonSize(float scaling)
		{
			int num = TextBoxWithButton.scaleButtonSize(scaling);
			this.button.Size = new Size(num, num);
			this.button.Location = new Point(base.ClientSize.Width - this.button.Width, 1);
			this.button.Image = Graphic.SelectValueByScaling<Bitmap>(scaling, Resources_Image.filterBoxClose96, Resources_Image.filterBoxClose120, Resources_Image.filterBoxClose144);
			PInvoke.SendMessage(base.Handle, 211, (IntPtr)2, (IntPtr)(this.button.Width << 16));
		}

		static int scaleButtonSize(float scaling)
		{
			return Graphic.SelectValueByScaling<int>(scaling, 18, 22, 27);
		}

		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			this.button.Visible = (this.Text.Length > 0);
		}

		readonly Button button;

		class ButtonWOFocusCue : Button
		{
			protected override bool ShowFocusCues
			{
				get
				{
					return false;
				}
			}
		}
	}
}
