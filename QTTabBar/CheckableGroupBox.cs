using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace QTTabBarLib
{
	[DefaultEvent("CheckedChanged")]
	sealed class CheckableGroupBox : ScrollableControl
	{
		public event EventHandler CheckedChanged;

		public CheckableGroupBox()
		{
			this.DoubleBuffered = true;
			base.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
		}

		public bool Checked
		{
			get
			{
				return this.fChecked;
			}
			set
			{
				if (value != this.fChecked)
				{
					this.fChecked = value;
					if (this.fChecked)
					{
						using (IEnumerator enumerator = base.Controls.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								Control control = (Control)obj;
								if (!this.lstDisabledByItself.Contains(control))
								{
									control.Enabled = true;
								}
							}
							goto IL_C2;
						}
					}
					this.lstDisabledByItself.Clear();
					foreach (object obj2 in base.Controls)
					{
						Control control2 = (Control)obj2;
						if (control2.Enabled)
						{
							control2.Enabled = false;
						}
						else
						{
							this.lstDisabledByItself.Add(control2);
						}
					}
					IL_C2:
					base.Invalidate();
					if (this.CheckedChanged != null)
					{
						this.CheckedChanged(this, EventArgs.Empty);
					}
				}
			}
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsRightToLeft
		{
			get
			{
				return this.fRightToLeft;
			}
			set
			{
				this.fRightToLeft = value;
				if (value)
				{
					this.textFlags |= (TextFormatFlags.Right | TextFormatFlags.RightToLeft);
					return;
				}
				this.textFlags &= ~(TextFormatFlags.Right | TextFormatFlags.RightToLeft);
			}
		}

		public bool UseMnemonic
		{
			get
			{
				return this.fUseMnemonic;
			}
			set
			{
				this.fUseMnemonic = value;
				if (value)
				{
					this.textFlags &= ~TextFormatFlags.NoPrefix;
					return;
				}
				this.textFlags |= TextFormatFlags.NoPrefix;
			}
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool Emphasized { get; set; }

		protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
		{
			this.dpi = QMath.Round(factor.Width * (float)this.dpi);
			this.ratioDpi = (float)this.dpi / 96f;
			base.ScaleControl(factor, specified);
		}

		int NearPadding
		{
			get
			{
				return QMath.Round(this.ratioDpi * 10f);
			}
		}

		int TopPadding
		{
			get
			{
				return QMath.Round(this.ratioDpi * 12f);
			}
		}

		int CheckBoxTopPadding
		{
			get
			{
				return QMath.Round(this.ratioDpi * 6f);
			}
		}

		int CheckBoxSize
		{
			get
			{
				return QMath.Round(this.ratioDpi * 13f);
			}
		}

		int LabelHeight
		{
			get
			{
				return this.CheckBoxTopPadding * 2 + this.CheckBoxSize;
			}
		}

		Rectangle ClickableBounds
		{
			get
			{
				return new Rectangle(this.NearPadding, 0, this.textAreaWidth + this.CheckBoxSize, this.LabelHeight).TranslateClient(base.Width, this.IsRightToLeft);
			}
		}

		Rectangle CheckBoxBounds
		{
			get
			{
				return new Rectangle(this.NearPadding, this.CheckBoxTopPadding, this.CheckBoxSize, this.CheckBoxSize).TranslateClient(base.Width, this.IsRightToLeft);
			}
		}

		void UpdateTextWidth()
		{
			this.textAreaWidth = TextRenderer.MeasureText(this.text, this.Font, new Size(base.Width - (this.NearPadding + this.CheckBoxSize), this.LabelHeight), this.textFlags).Width;
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			GroupBoxRenderer.DrawGroupBox(e.Graphics, new Rectangle(0, this.TopPadding, base.Width, base.Height - this.TopPadding), (this.Checked && base.Enabled) ? GroupBoxState.Normal : GroupBoxState.Disabled);
			Size size = TextRenderer.MeasureText(e.Graphics, this.Text, this.Font, new Size(base.Width - (this.NearPadding + this.CheckBoxSize), this.LabelHeight), this.textFlags);
			Rectangle rectangle = new Rectangle(this.NearPadding - 2, 0, size.Width + this.CheckBoxSize + 4, this.LabelHeight).TranslateClient(base.Width, this.IsRightToLeft);
			Rectangle textBounds = new Rectangle(this.NearPadding + this.CheckBoxSize, 0, size.Width, this.LabelHeight).TranslateClient(base.Width, this.IsRightToLeft);
			if (Graphic.IsVisualStyleEnabled)
			{
				new VisualStyleRenderer(VisualStyleElement.Button.CheckBox.CheckedNormal).DrawParentBackground(e.Graphics, rectangle, this);
			}
			else
			{
				using (SolidBrush solidBrush = new SolidBrush(this.BackColor))
				{
					e.Graphics.FillRectangle(solidBrush, rectangle);
				}
			}
			CheckBoxDrawingHelper.Draw(e.Graphics, this.CheckBoxBounds, textBounds, new Rectangle(this.NearPadding + this.CheckBoxSize + 3, this.CheckBoxTopPadding / 2, size.Width - 2, size.Height).TranslateClient(base.Width, this.IsRightToLeft), this.Text, this.Font, this.textFlags, this.ForeColor, this.Checked, base.Enabled, this.fPressed, this.fHot, this.Emphasized, this.Focused, this.dpi);
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left && this.ClickableBounds.Contains(e.Location))
			{
				base.Focus();
				this.fPressed = true;
				base.Invalidate();
			}
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			bool flag = this.fPressed;
			this.fPressed = false;
			if (e.Button == MouseButtons.Left && this.ClickableBounds.Contains(e.Location))
			{
				this.Checked = !this.Checked;
				return;
			}
			if (flag)
			{
				base.Invalidate();
			}
		}

		[Browsable(true)]
		public override string Text
		{
			get
			{
				return this.text;
			}
			set
			{
				if (value == null)
				{
					this.text = string.Empty;
				}
				else
				{
					this.text = value;
				}
				this.OnTextChanged(EventArgs.Empty);
			}
		}

		protected override void OnTextChanged(EventArgs e)
		{
			this.UpdateTextWidth();
			base.Invalidate();
			base.OnTextChanged(e);
		}

		protected override void OnFontChanged(EventArgs e)
		{
			this.UpdateTextWidth();
			base.OnFontChanged(e);
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			bool flag = this.ClickableBounds.Contains(e.Location);
			if (this.fHot ^ flag)
			{
				this.fHot = flag;
				base.Invalidate();
			}
			base.OnMouseMove(e);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			if (this.fHot)
			{
				this.fHot = false;
				base.Invalidate();
			}
			base.OnMouseLeave(e);
		}

		protected override void OnGotFocus(EventArgs e)
		{
			base.Invalidate();
			base.OnGotFocus(e);
		}

		protected override void OnLostFocus(EventArgs e)
		{
			base.Invalidate();
			base.OnLostFocus(e);
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyData == Keys.Space)
			{
				this.Checked = !this.Checked;
				e.Handled = true;
			}
			base.OnKeyDown(e);
		}

		protected override bool ProcessMnemonic(char charCode)
		{
			if (this.UseMnemonic && Control.IsMnemonic(charCode, this.Text) && base.Enabled && base.Visible)
			{
				base.Focus();
				this.Checked = !this.Checked;
				return true;
			}
			return false;
		}

		bool fChecked;

		bool fRightToLeft;

		bool fUseMnemonic;

		string text = string.Empty;

		int textAreaWidth;

		bool fHot;

		bool fPressed;

		List<Control> lstDisabledByItself = new List<Control>();

		const int PADDING_NEAR_X = 10;

		const int PADDING_TOP = 12;

		const int PADDING_TOP_CHECKBOX = 6;

		const int SIZE_CHECKBOX = 13;

		TextFormatFlags textFlags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;

		float ratioDpi = 1f;

		int dpi = 96;
	}
}
