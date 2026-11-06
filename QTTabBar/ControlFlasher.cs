using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class ControlFlasher
	{
		public ControlFlasher(Control ctrl)
		{
			this.Control = ctrl;
		}

		public Control Control { get; set; }

		public Color Color { get; set; } = Color.Orange;

		public void Flash(int interval, int times, Action finished)
		{
			Action __9__1 = null;
			Action __9__2 = null;
			Task.Factory.StartNew(delegate()
			{
				for (int i = 0; i < times; i++)
				{
					if (i == 0)
					{
						Thread.Sleep(interval);
					}
					Control control = this.Control;
					Action method;
					if ((method = __9__1) == null)
					{
						method = (__9__1 = delegate()
						{
							this.Flash();
						});
					}
					control.Invoke(method);
					Thread.Sleep(interval);
					Control control2 = this.Control;
					Action method2;
					if ((method2 = __9__2) == null)
					{
						method2 = (__9__2 = delegate()
						{
							this.Erase();
						});
					}
					control2.Invoke(method2);
					if (i < times - 1)
					{
						Thread.Sleep(interval);
					}
				}
				this.Control.Invoke(finished);
			});
		}

		void Flash()
		{
			Control parent = this.Control.Parent;
			if (parent != null)
			{
				using (Graphics graphics = parent.CreateGraphics())
				{
					Rectangle bounds = this.Control.Bounds;
					bounds.X -= 3;
					bounds.Y -= 3;
					bounds.Width += 5;
					bounds.Height += 5;
					float scalingForWindow = DpiManager.GetScalingForWindow(parent.Handle);
					using (Pen pen = new Pen(this.Color, 3f * scalingForWindow))
					{
						pen.LineJoin = LineJoin.Bevel;
						graphics.DrawRectangle(pen, bounds);
					}
				}
			}
		}

		void Erase()
		{
			Control parent = this.Control.Parent;
			if (parent == null)
			{
				return;
			}
			parent.Invalidate();
		}
	}
}
