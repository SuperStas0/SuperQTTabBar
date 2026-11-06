using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	public partial class DpiAwareForm : Form, IObjectWithDpi
	{
		protected void ScaleBeforeHandleIsCreated(Point pntStartUp)
		{
			if (DpiManager.DefaultDpi != 96)
			{
				this.ScaleBeforeHandleIsCreatedCore();
			}
		}

		protected void ScaleBeforeHandleIsCreatedCore()
		{
			if (!this.ScaledByFont && !DpiManager.PerMonitorDpiIsSupported && !base.DesignMode)
			{
				float num = (float)DpiManager.DefaultDpi / 96f;
				this.MaximumSize = Graphic.ScaleBy(num, this.MaximumSize);
				base.Scale(new SizeF(num, num));
				this.MinimumSize = Graphic.ScaleBy(num, this.MinimumSize);
			}
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			if (!base.DesignMode && DpiManager.PerMonitorDpiIsSupported)
			{
				this.Dpi = DpiManager.GetDpiForWindow(base.Handle);
				if (this.Dpi != 96)
				{
					if (this.ScaledByFont)
					{
						this.UpdateFont();
						return;
					}
					float scaling = this.Scaling;
					this.MaximumSize = Graphic.ScaleBy(scaling, this.MaximumSize);
					base.Scale(new SizeF(scaling, scaling));
					this.MinimumSize = Graphic.ScaleBy(scaling, this.MinimumSize);
				}
			}
		}

		protected virtual void OnDpiChanged(DpiChangedEventArgs e)
		{
			if (!base.DesignMode)
			{
				base.SuspendLayout();
				if (this.ScaledByFont)
				{
					this.UpdateFont();
					return;
				}
				float num = (float)e.NewDpi / (float)e.OldDpi;
				SizeF s = new SizeF(num, num);
				Dictionary<Control, AnchorStyles> dic = new Dictionary<Control, AnchorStyles>();
				this.PreprocessOnDpiChange(dic, e, this);
				this.UpdateFont();
				Size minimumSize = this.MinimumSize;
				Size maximumSize = this.MaximumSize;
				this.MinimumSize = Size.Empty;
				this.MaximumSize = Size.Empty;
				base.Bounds = e.NewBounds;
				base.Controls.Cast<Control>().ForEach(delegate(Control c)
				{
					c.Scale(s);
				});
				this.ReanchorControlsInTabPage(dic);
				ReflectionUtil.ScaleDockPadding(this, num);
				this.MaximumSize = Graphic.ScaleBy(num, maximumSize);
				this.MinimumSize = Graphic.ScaleBy(num, minimumSize);
				base.ResumeLayout();
			}
		}

		void UpdateFont()
		{
			this.Font = new Font(this.Font.Name, Graphic.GetFontPixelSize(this.AbsoluteFontSize, this.Scaling), this.Font.Style, GraphicsUnit.Pixel);
		}

		protected unsafe override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 131)
			{
				if (msg == 736)
				{
					int dpi = this.Dpi;
					this.Dpi = ((int)((long)m.WParam) & 65535);
					Rectangle newBounds = ((RECT*)((void*)m.LParam))->ToRectangle();
					if (this.fFirstDpiChangeMessage && !DpiManager.PerMonitorDpiIsSupported && dpi != DpiManager.DefaultDpi && (base.FormBorderStyle == FormBorderStyle.Sizable || base.FormBorderStyle == FormBorderStyle.SizableToolWindow))
					{
						this.Dpi = DpiManager.GetDpiFromPoint(base.Location);
						newBounds = new Rectangle(base.Location, Graphic.ScaleBy((float)dpi / (float)this.Dpi, base.Size));
					}
					this.fFirstDpiChangeMessage = false;
					bool visible = base.Visible;
					if (visible)
					{
						WindowUtil.SetRedraw(base.Handle, false);
					}
					try
					{
						this.OnDpiChanged(new DpiChangedEventArgs
						{
							OldDpi = dpi,
							NewDpi = this.Dpi,
							NewBounds = newBounds
						});
					}
					finally
					{
						if (visible)
						{
							WindowUtil.SetRedraw(base.Handle, true);
							base.Invalidate();
						}
					}
					return;
				}
			}
			else if (m.WParam != IntPtr.Zero && !DpiManager.PerMonitorDpiIsSupported)
			{
				NCCALCSIZE_PARAMS* ptr = (NCCALCSIZE_PARAMS*)((void*)m.LParam);
				base.WndProc(ref m);
				if (DpiManager.DefaultDpi > 96 && DpiManager.DefaultDpi > this.Dpi && base.FormBorderStyle != FormBorderStyle.None)
				{
					int systemMetrics = PInvoke.GetSystemMetrics(4);
					int num = systemMetrics - QMath.Round((float)systemMetrics / ((float)DpiManager.DefaultDpi / (float)this.Dpi));
					RECT rctWindowNew = ptr->rctWindowNew;
					rctWindowNew.top -= num;
					ptr->rctWindowNew = rctWindowNew;
				}
				return;
			}
			base.WndProc(ref m);
		}

		void PreprocessOnDpiChange(Dictionary<Control, AnchorStyles> dic, DpiChangedEventArgs e, Control c)
		{
			IDpiAwareObject dpiAwareObject = c as IDpiAwareObject;
			if (dpiAwareObject != null)
			{
				dpiAwareObject.NotifyDpiChanged(e.OldDpi, e.NewDpi);
			}
			this.OnPreprocessControlOnDpiChange(e, c);
			if (c.Parent is TabPage && c.Dock == DockStyle.None && (c.Anchor & (AnchorStyles.Bottom | AnchorStyles.Right)) != AnchorStyles.None)
			{
				dic[c] = c.Anchor;
				c.Anchor &= ~(AnchorStyles.Bottom | AnchorStyles.Right);
			}
			c.Controls.Cast<Control>().ForEach(delegate(Control cc)
			{
				this.PreprocessOnDpiChange(dic, e, cc);
			});
		}

		protected virtual void OnPreprocessControlOnDpiChange(DpiChangedEventArgs e, Control c)
		{
		}

		void ReanchorControlsInTabPage(Dictionary<Control, AnchorStyles> dic)
		{
			foreach (KeyValuePair<Control, AnchorStyles> keyValuePair in dic)
			{
				keyValuePair.Key.Anchor = keyValuePair.Value;
			}
		}

		public int Dpi { get; set; } = DpiManager.DefaultDpi;

		public float Scaling
		{
			get
			{
				return (float)this.Dpi / 96f;
			}
		}

		public bool ScaledByFont
		{
			get
			{
				return base.AutoScaleMode == AutoScaleMode.Font;
			}
		}

		protected virtual float AbsoluteFontSize { get; } = 9f;

		bool fFirstDpiChangeMessage = true;
	}
}
