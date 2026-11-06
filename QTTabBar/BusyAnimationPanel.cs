using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace QTTabBarLib
{
	sealed class BusyAnimationPanel : PictureBox
	{
		public BusyAnimationPanel()
		{
			this.imageListBusyAnimation = new ImageList();
			this.timerBusyAnimation = new Timer();
			this.imageListBusyAnimation.ColorDepth = ColorDepth.Depth32Bit;
			this.imageListBusyAnimation.ImageSize = new Size(25, 25);
			this.imageListBusyAnimation.TransparentColor = Color.Transparent;
			using (Bitmap busyAnimationStrip = Resources_Image.BusyAnimationStrip)
			{
				this.imageListBusyAnimation.Images.AddStrip(busyAnimationStrip);
				IntPtr handle = this.imageListBusyAnimation.Handle;
			}
			this.timerBusyAnimation.Interval = 33;
			this.timerBusyAnimation.Tick += this.timerBusyAnimation_Tick;
		}

		protected override void Dispose(bool disposing)
		{
			this.disposed = true;
			if (this.timerBusyAnimation != null)
			{
				this.timerBusyAnimation.Dispose();
				this.timerBusyAnimation = null;
			}
			if (this.imageListBusyAnimation != null)
			{
				this.imageListBusyAnimation.Dispose();
				this.imageListBusyAnimation = null;
			}
			base.Dispose(disposing);
		}

		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (!base.DesignMode)
			{
				this.timerBusyAnimation.Enabled = base.Visible;
			}
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			if (Graphic.IsVisualStyleEnabled)
			{
				new VisualStyleRenderer(VisualStyleElement.Button.PushButton.Normal).DrawParentBackground(e.Graphics, e.ClipRectangle, this);
				return;
			}
			base.OnPaintBackground(e);
		}

		void timerBusyAnimation_Tick(object sender, EventArgs e)
		{
			if (base.DesignMode)
			{
				this.timerBusyAnimation.Enabled = false;
				return;
			}
			if (!this.disposed)
			{
				base.Image = this.imageListBusyAnimation.Images[this.index];
				int num = this.index + 1;
				this.index = num;
				if (num == 18)
				{
					this.index = 0;
				}
			}
		}

		ImageList imageListBusyAnimation;

		Timer timerBusyAnimation;

		int index;

		bool disposed;

		const int BUSYIMAGE_COUNT = 18;

		const int INTERVAL_MSEC = 33;
	}
}
