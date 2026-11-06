using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace QTTabBarLib
{
	sealed class UpDownButtons : DpiAwareControl
	{
		public int ButtonWidth
		{
			get
			{
				return Graphic.ScaleBy(base.Scaling, 18);
			}
		}

		public event EventHandler<UpDownEventArgs> UpDown;

		public UpDownButtons()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			base.Width = this.ButtonWidth * 2;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Rectangle rectangle = new Rectangle(0, 0, this.ButtonWidth, base.Height);
			Rectangle rectangle2 = new Rectangle(this.ButtonWidth, 0, this.ButtonWidth, base.Height);
			int num = (this.dragOver != 0) ? this.dragOver : this.pushed;
			if (QEnvironment.InNightMode)
			{
				using (SolidBrush solidBrush = new SolidBrush(ShellColors.Default))
				{
					using (Pen pen = new Pen(ShellColors.Border))
					{
						int arrowPixelSizeFromScaling = Graphic.GetArrowPixelSizeFromScaling(base.Scaling);
						switch (this.mouseOver)
						{
						case -1:
							solidBrush.Color = ((num == -1) ? ShellColors.Default : ShellColors.Light);
							Graphic.DrawRectangleWithBorder(e.Graphics, solidBrush, pen, rectangle);
							if (num == -1)
							{
								rectangle.Offset(1, 1);
							}
							Graphic.DrawArrow(e.Graphics, rectangle, ArrowDirection.Left, ShellColors.Text, arrowPixelSizeFromScaling, 0, base.Scaling);
							solidBrush.Color = ShellColors.Default;
							Graphic.DrawRectangleWithBorder(e.Graphics, solidBrush, pen, rectangle2);
							Graphic.DrawArrow(e.Graphics, rectangle2, ArrowDirection.Right, ShellColors.Text, arrowPixelSizeFromScaling, 0, base.Scaling);
							goto IL_43F;
						case 0:
							Graphic.DrawRectangleWithBorder(e.Graphics, solidBrush, pen, rectangle);
							Graphic.DrawArrow(e.Graphics, rectangle, ArrowDirection.Left, ShellColors.Text, arrowPixelSizeFromScaling, 0, base.Scaling);
							Graphic.DrawRectangleWithBorder(e.Graphics, solidBrush, pen, rectangle2);
							Graphic.DrawArrow(e.Graphics, rectangle2, ArrowDirection.Right, ShellColors.Text, arrowPixelSizeFromScaling, 0, base.Scaling);
							goto IL_43F;
						case 1:
							Graphic.DrawRectangleWithBorder(e.Graphics, solidBrush, pen, rectangle);
							Graphic.DrawArrow(e.Graphics, rectangle, ArrowDirection.Left, ShellColors.Text, arrowPixelSizeFromScaling, 0, base.Scaling);
							solidBrush.Color = ((num == 1) ? ShellColors.Default : ShellColors.Light);
							Graphic.DrawRectangleWithBorder(e.Graphics, solidBrush, pen, rectangle2);
							if (num == 1)
							{
								rectangle2.Offset(1, 1);
							}
							Graphic.DrawArrow(e.Graphics, rectangle2, ArrowDirection.Right, ShellColors.Text, arrowPixelSizeFromScaling, 0, base.Scaling);
							goto IL_43F;
						default:
							goto IL_43F;
						}
					}
				}
			}
			if (Graphic.IsVisualStyleEnabled)
			{
				switch (this.mouseOver)
				{
				case -1:
				{
					VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer((num == -1) ? VisualStyleElement.Spin.DownHorizontal.Pressed : VisualStyleElement.Spin.DownHorizontal.Hot);
					visualStyleRenderer.DrawBackground(e.Graphics, rectangle);
					visualStyleRenderer.SetParameters(VisualStyleElement.Spin.UpHorizontal.Normal);
					visualStyleRenderer.DrawBackground(e.Graphics, rectangle2);
					break;
				}
				case 0:
				{
					VisualStyleRenderer visualStyleRenderer2 = new VisualStyleRenderer(VisualStyleElement.Spin.DownHorizontal.Normal);
					visualStyleRenderer2.DrawBackground(e.Graphics, rectangle);
					visualStyleRenderer2.SetParameters(VisualStyleElement.Spin.UpHorizontal.Normal);
					visualStyleRenderer2.DrawBackground(e.Graphics, rectangle2);
					break;
				}
				case 1:
				{
					VisualStyleRenderer visualStyleRenderer3 = new VisualStyleRenderer(VisualStyleElement.Spin.DownHorizontal.Normal);
					visualStyleRenderer3.DrawBackground(e.Graphics, rectangle);
					visualStyleRenderer3.SetParameters((num == 1) ? VisualStyleElement.Spin.UpHorizontal.Pressed : VisualStyleElement.Spin.UpHorizontal.Hot);
					visualStyleRenderer3.DrawBackground(e.Graphics, rectangle2);
					break;
				}
				}
			}
			else
			{
				int arrowPixelSizeFromScaling2 = Graphic.GetArrowPixelSizeFromScaling(base.Scaling);
				switch (this.mouseOver)
				{
				case -1:
					ControlPaint.DrawButton(e.Graphics, rectangle, (num == -1) ? ButtonState.Pushed : ButtonState.Normal);
					if (num == -1)
					{
						rectangle.Offset(1, 1);
					}
					Graphic.DrawArrow(e.Graphics, rectangle, ArrowDirection.Left, SystemColors.GrayText, arrowPixelSizeFromScaling2, 0, base.Scaling);
					ControlPaint.DrawButton(e.Graphics, rectangle2, ButtonState.Normal);
					Graphic.DrawArrow(e.Graphics, rectangle2, ArrowDirection.Right, SystemColors.GrayText, arrowPixelSizeFromScaling2, 0, base.Scaling);
					break;
				case 0:
					ControlPaint.DrawButton(e.Graphics, rectangle, ButtonState.Normal);
					Graphic.DrawArrow(e.Graphics, rectangle, ArrowDirection.Left, SystemColors.GrayText, arrowPixelSizeFromScaling2, 0, base.Scaling);
					ControlPaint.DrawButton(e.Graphics, rectangle2, ButtonState.Normal);
					Graphic.DrawArrow(e.Graphics, rectangle2, ArrowDirection.Right, SystemColors.GrayText, arrowPixelSizeFromScaling2, 0, base.Scaling);
					break;
				case 1:
					ControlPaint.DrawButton(e.Graphics, rectangle, ButtonState.Normal);
					Graphic.DrawArrow(e.Graphics, rectangle, ArrowDirection.Left, SystemColors.GrayText, arrowPixelSizeFromScaling2, 0, base.Scaling);
					ControlPaint.DrawButton(e.Graphics, rectangle2, (num == 1) ? ButtonState.Pushed : ButtonState.Normal);
					if (num == 1)
					{
						rectangle2.Offset(1, 1);
					}
					Graphic.DrawArrow(e.Graphics, rectangle2, ArrowDirection.Right, SystemColors.GrayText, arrowPixelSizeFromScaling2, 0, base.Scaling);
					break;
				}
			}
			IL_43F:
			base.OnPaint(e);
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.BeginButtonPress(e);
			}
			base.OnMouseDown(e);
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.EndButtonPress();
			}
			base.OnMouseUp(e);
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			int num = this.mouseOver;
			this.mouseOver = ((e.Location.X < this.ButtonWidth) ? -1 : 1);
			if (num != this.mouseOver)
			{
				if (base.Capture)
				{
					if (this.captured == this.mouseOver)
					{
						if (this.pushed != this.captured)
						{
							this.StartTimer();
							this.pushed = this.captured;
						}
					}
					else if (this.pushed != 0)
					{
						this.StopTimer();
						this.pushed = 0;
					}
				}
				base.Invalidate();
			}
			base.OnMouseMove(e);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			this.mouseOver = 0;
			base.Invalidate();
			base.OnMouseLeave(e);
		}

		void OnUpDown(bool fNear)
		{
			if (this.UpDown != null)
			{
				this.UpDown(this, new UpDownEventArgs(fNear));
			}
		}

		void BeginButtonPress(MouseEventArgs e)
		{
			base.Invalidate();
			this.mouseOver = (this.pushed = (this.captured = ((e.Location.X < this.ButtonWidth) ? -1 : 1)));
			base.Capture = true;
			this.OnUpDown(this.mouseOver == -1);
			this.StartTimer();
		}

		void EndButtonPress()
		{
			base.Invalidate();
			this.pushed = (this.captured = 0);
			base.Capture = false;
			this.StopTimer();
		}

		void StartTimer()
		{
			if (this.timer == null)
			{
				this.timer = new Timer();
				this.timer.Tick += this.timer_Tick;
			}
			this.timerInterval = 400;
			this.timer.Interval = this.timerInterval;
			this.timer.Start();
		}

		void StopTimer()
		{
			if (this.timer != null)
			{
				this.timer.Stop();
				this.timer.Dispose();
				this.timer = null;
			}
		}

		void timer_Tick(object sender, EventArgs e)
		{
			if (!base.Capture)
			{
				this.EndButtonPress();
				return;
			}
			this.OnUpDown(this.mouseOver == -1);
			this.timerInterval *= 7;
			this.timerInterval /= 10;
			if (this.timerInterval < 100)
			{
				this.timerInterval = 100;
			}
			this.timer.Interval = this.timerInterval;
		}

		public void NotifyDragOver(Point pnt)
		{
			Point point = base.PointToClient(pnt);
			bool flag = point.X < this.ButtonWidth;
			if (this.dragOver == 0 || (flag ^ this.dragOver == -1))
			{
				this.dragOver = (flag ? -1 : 1);
				if (this.timerDragOver == null)
				{
					this.timerDragOver = new Timer();
					this.timerDragOver.Tick += this.timerDragOver_Tick;
				}
				this.timerInterval = 400;
				this.timerDragOver.Interval = this.timerInterval;
				this.timerDragOver.Start();
				this.OnMouseMove(new MouseEventArgs(MouseButtons.Left, 0, point.X, point.Y, 0));
			}
		}

		public void NotifyDragEnd()
		{
			this.dragOver = 0;
			this.OnMouseLeave(EventArgs.Empty);
			if (this.timerDragOver != null)
			{
				this.timerDragOver.Stop();
				this.timerDragOver.Dispose();
				this.timerDragOver = null;
			}
		}

		void timerDragOver_Tick(object sender, EventArgs e)
		{
			if (Control.MouseButtons != MouseButtons.None && base.ClientRectangle.Contains(base.PointToClient(Control.MousePosition)) && this.UpDown != null && this.dragOver != 0)
			{
				this.UpDown(this, new UpDownEventArgs(this.dragOver == -1));
				this.timerInterval *= 7;
				this.timerInterval /= 10;
				if (this.timerInterval < 100)
				{
					this.timerInterval = 100;
				}
				this.timerDragOver.Interval = this.timerInterval;
			}
		}

		protected override void OnDpiChanged(int previousDpi, int dpi)
		{
			base.Width = this.ButtonWidth * 2;
		}

		Timer timer;

		Timer timerDragOver;

		int timerInterval;

		const int TIMER_INTERVAL = 400;

		const int TIMER_INTERVAL_MIN = 100;

		const int DIFF_INTERVAL_ACCELERATE = 30;

		int mouseOver;

		int pushed;

		int captured;

		int dragOver;
	}
}
