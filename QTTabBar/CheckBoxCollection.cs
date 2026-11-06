using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	[DefaultEvent("ItemCheckedChanged")]
	sealed class CheckBoxCollection : ListBox
	{
		public event EventHandler<QCheckedChangeEventArgs> ItemCheckedChanged;

		public CheckBoxCollection()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
			base.DrawMode = DrawMode.OwnerDrawFixed;
			base.FormattingEnabled = false;
			base.BorderStyle = BorderStyle.None;
			base.IntegralHeight = false;
			this.ItemHeight = 21;
		}

		public bool this[int index]
		{
			get
			{
				return this.lst[index];
			}
			set
			{
				bool flag = this.lst[index] ^ value;
				this.lst[index] = value;
				base.Invalidate(this.GetCheckBoxRectangle(index));
				if (flag && this.ItemCheckedChanged != null)
				{
					this.ItemCheckedChanged(this, new QCheckedChangeEventArgs(value, index));
				}
			}
		}

		[DefaultValue(false)]
		public bool UseAlternateColor { get; set; }

		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool MultiColumn
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void InitializeValues(bool[] values, bool fRefresh = false)
		{
			if (values.Length != this.lst.Count)
			{
				throw new ArgumentException("Values count doesn't match the count of items.", "values");
			}
			this.lst = new List<bool>(values);
			if (fRefresh)
			{
				base.Invalidate();
			}
		}

		public Bitmap[] Images
		{
			get
			{
				return this.bmps;
			}
			set
			{
				this.bmps = value;
			}
		}

		public void SetToolTipStrings(string[] strs)
		{
			this.toolTipStrings = strs;
		}

		public string GetToolTipString(int index)
		{
			if (this.toolTipStrings != null && this.toolTipStrings.Length > index)
			{
				return this.toolTipStrings[index];
			}
			return string.Empty;
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool[] Disabled
		{
			get
			{
				if (this.disableds == null)
				{
					this.disableds = new bool[this.lst.Count];
				}
				return this.disableds;
			}
			set
			{
				this.disableds = value;
				base.Invalidate();
			}
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool[] Emphasized { get; set; }

		public new void ClearSelected()
		{
			base.BeginUpdate();
			for (int i = 0; i < this.lst.Count; i++)
			{
				this[i] = false;
			}
			base.EndUpdate();
		}

		[DefaultValue(false)]
		public bool GrayUnchecked { get; set; }

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new DrawMode DrawMode
		{
			get
			{
				return base.DrawMode;
			}
			set
			{
				base.DrawMode = value;
			}
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool FormattingEnabled
		{
			get
			{
				return base.FormattingEnabled;
			}
			set
			{
				base.FormattingEnabled = value;
			}
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new BorderStyle BorderStyle
		{
			get
			{
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		protected override void Dispose(bool disposing)
		{
			this.bmps = null;
			if (this.toolTip != null)
			{
				this.toolTip.Dispose();
				this.toolTip = null;
			}
			base.Dispose(disposing);
		}

		protected override void OnDrawItem(DrawItemEventArgs e)
		{
			bool flag = this.IndexIsDisabled(e.Index);
			if (ControlColors.TabPageInAncestor(this))
			{
				using (SolidBrush solidBrush = new SolidBrush((this.UseAlternateColor && e.Index % 2 == 1) ? (base.Enabled ? ControlColors.StripeBackground : ControlColors.DisabledColor) : this.BackColor))
				{
					e.Graphics.FillRectangle(solidBrush, new Rectangle(e.Bounds.X, e.Bounds.Y, base.Width, e.Bounds.Height));
					goto IL_125;
				}
			}
			using (SolidBrush solidBrush2 = new SolidBrush((this.UseAlternateColor && e.Index % 2 == 1) ? ControlColors.CreateParentBackColor(this, base.Enabled ? ControlColors.StripeBackground : ControlColors.DisabledColor) : this.BackColor))
			{
				e.Graphics.FillRectangle(solidBrush2, new Rectangle(e.Bounds.X, e.Bounds.Y, base.Width, e.Bounds.Height));
			}
			IL_125:
			if (e.Index > -1 && e.Index < this.lst.Count)
			{
				Math.Max((e.Bounds.Height - this.CheckBoxSize) / 2, 0);
				bool fChecked = this.lst[e.Index];
				TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
				Rectangle textBounds = new Rectangle(this.CheckBoxSize + 5, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height);
				Size size = TextRenderer.MeasureText(e.Graphics, base.Items[e.Index].ToString(), this.Font, textBounds.Size, flags);
				bool flag2 = this.Emphasized != null && this.Emphasized.Length > e.Index && this.Emphasized[e.Index];
				if (flag2)
				{
					textBounds.Offset(0, -2);
				}
				Point location = new Point(e.Bounds.X, e.Bounds.Y);
				CheckBoxDrawingHelper.Draw(e.Graphics, new Rectangle(location, new Size(e.Bounds.Height, e.Bounds.Height)), textBounds, Rectangle.Empty, base.Items[e.Index].ToString(), this.Font, flags, this.ForeColor, fChecked, base.Enabled && !flag && !this.grayText(e.Index), e.Index == this.pressedIndex, false, false, e.State.HasFlag(DrawItemState.Focus), OptionDialog.WindowDpi);
				if (flag2)
				{
					SizeF sizeF = e.Graphics.MeasureString(base.Items[e.Index].ToString(), this.Font);
					Graphic.DrawWaveLine(e.Graphics, Pens.Tomato, new Rectangle(textBounds.X, textBounds.Y, (int)sizeF.Width, textBounds.Height - 4), 1f, 1.5f);
				}
				if (this.bmps != null && this.bmps.Length > e.Index && this.bmps[e.Index] != null)
				{
					Size size2 = this.bmps[e.Index].Size;
					int num = Math.Min(size2.Height, e.Bounds.Height);
					int y = Math.Max(0, (e.Bounds.Height - num) / 2) + textBounds.Y;
					if (base.Enabled)
					{
						e.Graphics.DrawImage(this.bmps[e.Index], new Rectangle(textBounds.X + size.Width + 4, y, size2.Width, num));
					}
					else
					{
						using (Image image = ToolStripRenderer.CreateDisabledImage(this.bmps[e.Index]))
						{
							e.Graphics.DrawImage(image, new Rectangle(textBounds.X + size.Width + 4, y, size2.Width, num));
						}
					}
					size.Width += size2.Width + 4;
				}
				if (e.State.HasFlag(DrawItemState.Focus))
				{
					ControlPaint.DrawFocusRectangle(e.Graphics, new Rectangle(textBounds.X - 2, textBounds.Y, size.Width + 4, e.Bounds.Height));
				}
				this.lstItemRcts[e.Index] = new Rectangle(e.Bounds.X, e.Bounds.Y, base.Width, e.Bounds.Height);
				this.lstTextRcts[e.Index] = new Rectangle(e.Bounds.X, e.Bounds.Y, size.Width + 24, e.Bounds.Height);
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Region region = new Region(e.ClipRectangle);
			e.Graphics.FillRegion(new SolidBrush(this.BackColor), region);
			if (base.Items.Count > 0)
			{
				int num = -1;
				if (this.Focused)
				{
					num = (int)PInvoke.SendMessage(base.Handle, 415, 0, 0);
				}
				for (int i = 0; i < base.Items.Count; i++)
				{
					Rectangle itemRectangle = base.GetItemRectangle(i);
					if (e.ClipRectangle.IntersectsWith(itemRectangle))
					{
						DrawItemState drawItemState;
						if ((this.SelectionMode == SelectionMode.One && this.SelectedIndex == i) || (this.SelectionMode == SelectionMode.MultiSimple && base.SelectedIndices.Contains(i)) || (this.SelectionMode == SelectionMode.MultiExtended && base.SelectedIndices.Contains(i)))
						{
							drawItemState = DrawItemState.Selected;
						}
						else
						{
							drawItemState = DrawItemState.Default;
						}
						if (num == i)
						{
							drawItemState |= DrawItemState.Focus;
						}
						this.OnDrawItem(new DrawItemEventArgs(e.Graphics, this.Font, itemRectangle, i, drawItemState, this.ForeColor, this.BackColor));
						region.Complement(itemRectangle);
					}
				}
			}
			base.OnPaint(e);
			if (base.DesignMode)
			{
				e.Graphics.FillRectangle(Brushes.SkyBlue, new Rectangle(0, 0, base.Width, base.Height));
				TextRenderer.DrawText(e.Graphics, base.Name + ", " + (base.Height / this.ItemHeight).ToString() + " items", this.Font, Point.Empty, Color.White);
			}
		}

		protected override void OnDataSourceChanged(EventArgs e)
		{
			base.OnDataSourceChanged(e);
			int count = base.Items.Count;
			this.lst = new List<bool>(new bool[count]);
			this.lstItemRcts = new List<Rectangle>(new Rectangle[count]);
			this.lstTextRcts = new List<Rectangle>(new Rectangle[count]);
			base.Height = this.ItemHeight * count + 4;
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Space && this.SelectedIndex != -1)
			{
				if (!this.IndexIsDisabled(this.SelectedIndex))
				{
					this[this.SelectedIndex] = !this[this.SelectedIndex];
				}
				e.Handled = true;
			}
			base.OnKeyDown(e);
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			int num = this.IndexFromPointEx(e.Location);
			if (num != -1 && !this.IndexIsDisabled(num))
			{
				this.pressedIndex = num;
				base.Invalidate(this.GetCheckBoxRectangle(num));
			}
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			int num = this.IndexFromPointEx(e.Location);
			if (num != -1 && !this.IndexIsDisabled(num))
			{
				if (num > -1 && num < this.lst.Count)
				{
					if (num == this.pressedIndex && (this.lstItemRcts[num] == Rectangle.Empty || this.lstItemRcts[num].Contains(e.Location)))
					{
						this[num] = !this[num];
					}
					this.pressedIndex = -1;
				}
				else if (this.pressedIndex != -1)
				{
					this.pressedIndex = -1;
				}
				base.Invalidate();
			}
			base.OnMouseUp(e);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			int checkBoxSize = Graphic.GetCheckBoxSize(OptionDialog.WindowScaling);
			if (this.hotIndex != -1)
			{
				Rectangle itemRectangle = base.GetItemRectangle(this.hotIndex);
				base.Invalidate(new Rectangle(0, itemRectangle.Y, checkBoxSize, itemRectangle.Height));
			}
			if (this.pressedIndex != -1)
			{
				Rectangle itemRectangle2 = base.GetItemRectangle(this.pressedIndex);
				base.Invalidate(new Rectangle(0, itemRectangle2.Y, checkBoxSize, itemRectangle2.Height));
			}
			if (this.toolTipIndex != -1)
			{
				if (this.toolTip != null)
				{
					this.toolTip.Hide(this);
				}
				if (!base.RectangleToScreen(base.ClientRectangle).Contains(Control.MousePosition))
				{
					this.toolTipIndex = -1;
				}
			}
			this.hotIndex = (this.pressedIndex = -1);
			base.OnMouseLeave(e);
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.toolTipStrings != null)
			{
				int num = this.IndexFromPointEx(e.Location);
				if (num != -1)
				{
					if (num != this.toolTipIndex)
					{
						if (this.toolTipStrings.Length > num && !string.IsNullOrEmpty(this.toolTipStrings[num]))
						{
							this.toolTipIndex = num;
							if (this.toolTip == null)
							{
								this.toolTip = new ToolTip();
							}
							Rectangle itemRectangle = base.GetItemRectangle(num);
							this.toolTip.Show(this.toolTipStrings[num], this, Math.Max(e.Location.X + 16, itemRectangle.X + this.lstTextRcts[num].Width), itemRectangle.Y);
							return;
						}
						this.toolTipIndex = -1;
						if (this.toolTip != null)
						{
							this.toolTip.Hide(this);
							return;
						}
					}
				}
				else
				{
					this.toolTipIndex = -1;
					if (this.toolTip != null)
					{
						this.toolTip.Hide(this);
					}
				}
			}
		}

		protected override void OnPreviewKeyDown(PreviewKeyDownEventArgs e)
		{
			if (e.KeyCode == Keys.Tab && base.Items.Count > 0)
			{
				int selectedIndex = this.SelectedIndex;
				if (e.Modifiers.HasFlag(Keys.Shift))
				{
					if (selectedIndex != 0)
					{
						this.SelectedIndex = selectedIndex - 1;
						e.IsInputKey = true;
					}
				}
				else if (selectedIndex != base.Items.Count - 1)
				{
					this.SelectedIndex = selectedIndex + 1;
					e.IsInputKey = true;
				}
			}
			base.OnPreviewKeyDown(e);
		}

		protected override void Select(bool directed, bool forward)
		{
			if (directed && base.Items.Count > 0)
			{
				if (forward)
				{
					this.SelectedIndex = 0;
				}
				else
				{
					this.SelectedIndex = base.Items.Count - 1;
				}
			}
			base.Select(directed, forward);
		}

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 512)
			{
				Point point = MCR.GET_POINT_LPARAM(m.LParam);
				if (point.X < 0 || point.X > base.Width || point.Y < 0 || point.Y > base.Height || base.Capture)
				{
					return;
				}
			}
			base.WndProc(ref m);
		}

		protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
		{
			base.ScaleControl(factor, specified);
			base.Height = this.ItemHeight * base.Items.Count;
		}

		public void RefreshItemHeightAndSize()
		{
			this.ItemHeight = 0;
			base.Height = this.ItemHeight * base.Items.Count;
		}

		public override int ItemHeight
		{
			get
			{
				return base.ItemHeight;
			}
			set
			{
				base.ItemHeight = Graphic.ScaleBy(OptionDialog.WindowScaling, 21);
			}
		}

		public override Color ForeColor
		{
			get
			{
				return this.foreColor;
			}
			set
			{
				this.foreColor = value;
			}
		}

		Rectangle GetCheckBoxRectangle(int index)
		{
			Rectangle itemRectangle = base.GetItemRectangle(index);
			int num = Math.Max((itemRectangle.Height - Graphic.GetCheckBoxSize(OptionDialog.WindowScaling)) / 2, 0);
			return new Rectangle(itemRectangle.X, itemRectangle.Y + num, Graphic.GetCheckBoxSize(OptionDialog.WindowScaling), itemRectangle.Height);
		}

		int IndexFromPointEx(Point pnt)
		{
			int num = base.IndexFromPoint(pnt);
			if (num != -1)
			{
				return num;
			}
			return base.IndexFromPoint(new Point(0, pnt.Y));
		}

		bool IndexIsDisabled(int index)
		{
			return this.disableds != null && this.disableds.Length > index && this.disableds[index];
		}

		bool grayText(int index)
		{
			if (!this.GrayUnchecked || -1 >= index || index >= this.lst.Count)
			{
				return false;
			}
			if (!this.lst[index])
			{
				return this.lst.Any((bool v) => v);
			}
			return false;
		}

		int CheckBoxSize
		{
			get
			{
				return QMath.Round(16f * OptionDialog.WindowScaling);
			}
		}

		List<bool> lst = new List<bool>();

		List<Rectangle> lstItemRcts = new List<Rectangle>();

		List<Rectangle> lstTextRcts = new List<Rectangle>();

		int hotIndex = -1;

		int pressedIndex = -1;

		int toolTipIndex = -1;

		Bitmap[] bmps;

		ToolTip toolTip;

		string[] toolTipStrings;

		bool[] disableds;

		Color foreColor = SystemColors.ControlText;

		const int UNSCALED_LINEHEIGHT = 21;

		const int defaultCheckBoxSize = 16;
	}
}
