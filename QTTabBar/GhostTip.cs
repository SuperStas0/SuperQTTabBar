using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class GhostTip : DpiAwareForm
	{
		public GhostTip()
		{
			int num = Graphic.ScaleBy(DpiManager.SystemScaling, 15);
			base.SuspendLayout();
			base.AutoScaleMode = AutoScaleMode.None;
			base.Size = new Size(num, num);
			base.FormBorderStyle = FormBorderStyle.None;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.Manual;
			this.Text = "SubFolderTipGhostWindow";
			base.ResumeLayout(false);
			this.UpdateImages(DpiManager.DefaultDpi);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.DrawImage(this.bmp, new Rectangle(Point.Empty, this.rctBmpSource.Size), this.rctBmpSource, GraphicsUnit.Pixel);
		}

		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg == 33)
			{
				if (((int)((long)m.LParam) >> 16 & 65535) == 513)
				{
					this.OnClick(EventArgs.Empty);
				}
				m.Result = (IntPtr)4;
				return;
			}
			if (msg == 274 && m.WParam == (IntPtr)61472)
			{
				m.Result = IntPtr.Zero;
				return;
			}
			base.WndProc(ref m);
		}

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}

		public void Show(byte[] idl, Point pnt, bool fQTG, int index)
		{
			int tipSize = SubDirTip.GetTipSize(pnt);
			PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, 0, 0, tipSize, tipSize, SWP.NOMOVE | SWP.NOACTIVATE);
			base.Location = pnt;
			this.Index = index;
			this.IDL = idl;
			this.QTG = fQTG;
			base.Show();
		}

		protected override void OnDpiChanged(DpiChangedEventArgs e)
		{
			this.UpdateImages(e.NewDpi);
		}

		void UpdateImages(int dpi)
		{
			Bitmap bitmap = this.bmp;
			if (dpi >= 168)
			{
				this.bmp = Resources_Image.subDirTipGhost30;
				this.rctBmpSource = new Rectangle(0, 0, 30, 30);
				base.Size = new Size(30, 30);
			}
			else if (dpi >= 132)
			{
				this.bmp = Resources_Image.subDirTipGhost22;
				this.rctBmpSource = new Rectangle(0, 0, 22, 22);
				base.Size = new Size(22, 22);
			}
			else if (dpi >= 108)
			{
				this.bmp = Resources_Image.subDirTipGhost19;
				this.rctBmpSource = new Rectangle(0, 0, 19, 19);
				base.Size = new Size(19, 19);
			}
			else
			{
				this.bmp = Resources_Image.subDirTipGhost;
				this.rctBmpSource = new Rectangle(0, 0, 15, 15);
				base.Size = new Size(15, 15);
			}
			if (bitmap == null)
			{
				return;
			}
			bitmap.Dispose();
		}

		public int Index { get; set; }

		public byte[] IDL { get; set; }

		public bool QTG { get; set; }

		Bitmap bmp;

		Rectangle rctBmpSource;
	}
}
