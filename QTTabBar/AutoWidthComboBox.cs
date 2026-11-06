using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class AutoWidthComboBox : ComboBox
	{
		public AutoWidthComboBox()
		{
			this.initialDropDownWidth = base.DropDownWidth;
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			this.UpdateDropDownWidth();
		}

		public void UpdateDropDownWidth()
		{
			using (base.CreateGraphics())
			{
				float num = 0f;
				foreach (object obj in base.Items)
				{
					if (!string.IsNullOrEmpty(base.DisplayMember))
					{
						PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(obj).Find(base.DisplayMember, true);
						if (propertyDescriptor != null)
						{
							object value = propertyDescriptor.GetValue(obj);
							if (value != null)
							{
								num = Math.Max(num, (float)TextRenderer.MeasureText(value.ToString(), this.Font).Width);
								continue;
							}
						}
					}
					num = Math.Max(num, (float)TextRenderer.MeasureText(obj.ToString(), this.Font).Width);
				}
				num += 30f;
				int num2 = (int)decimal.Round((decimal)num, 0);
				if (num2 > Screen.GetWorkingArea(this).Width)
				{
					num2 = Screen.GetWorkingArea(this).Width;
				}
				if (num2 > this.initialDropDownWidth)
				{
					base.DropDownWidth = num2;
				}
			}
		}

		protected override void OnDrawItem(DrawItemEventArgs e)
		{
			Color foreColor = e.ForeColor;
			Font font = null;
			if (this.IsDisabled(e.Index))
			{
				foreColor = SystemColors.GrayText;
				font = new Font(this.Font, FontStyle.Italic);
			}
			e.DrawBackground();
			if (-1 < e.Index && e.Index < base.Items.Count)
			{
				TextRenderer.DrawText(e.Graphics, base.Items[e.Index].ToString(), font ?? this.Font, e.Bounds, foreColor, e.BackColor, TextFormatFlags.Default);
			}
			if (font != null)
			{
				font.Dispose();
			}
		}

		public object[] Disableds { get; set; }

		bool IsDisabled(int index)
		{
			return this.Disableds != null && -1 < index && index < base.Items.Count && Array.IndexOf<object>(this.Disableds, base.Items[index].ToString()) != -1;
		}

		int initialDropDownWidth;
	}
}
