using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	[DefaultEvent("ValueChanged")]
	sealed class LabeledNumericUpDown : UserControl, IControlWithCheckbox
	{
		public event EventHandler ValueChanged;

		public event EventHandler CheckedChanged;

		public LabeledNumericUpDown()
		{
			this.InitializeComponent();
		}

		public string LabelText
		{
			get
			{
				return this.label.Text;
			}
			set
			{
				Control control = this.label;
				this.checkBox.Text = value;
				control.Text = value;
			}
		}

		public decimal Value
		{
			get
			{
				return this.numericUpDown.Value;
			}
			set
			{
				this.numericUpDown.Value = value;
			}
		}

		public decimal Maximum
		{
			get
			{
				return this.numericUpDown.Maximum;
			}
			set
			{
				this.numericUpDown.Maximum = value;
			}
		}

		public decimal Minimum
		{
			get
			{
				return this.numericUpDown.Minimum;
			}
			set
			{
				this.numericUpDown.Minimum = value;
			}
		}

		[DefaultValue(130)]
		public int NumericUpDownWidth
		{
			get
			{
				return this.nudWidth;
			}
			set
			{
				int width = this.numericUpDown.Width;
				this.numericUpDown.Width = value;
				this.nudWidth = value;
				this.label.Width -= value - width;
				this.checkBox.Width -= value - width;
			}
		}

		[DefaultValue(false)]
		public bool CheckBox
		{
			get
			{
				return this.fCheckBox;
			}
			set
			{
				this.checkBox.Visible = value;
				this.fCheckBox = value;
				this.label.Visible = !value;
				this.numericUpDown.Enabled = (!value || this.checkBox.Checked);
			}
		}

		[DefaultValue(false)]
		public bool Checked
		{
			get
			{
				return this.checkBox.Checked;
			}
			set
			{
				if (this.CheckBox)
				{
					this.checkBox.Checked = value;
				}
			}
		}

		[DefaultValue(false)]
		public bool Emphasized
		{
			get
			{
				return this.label.Emphasized;
			}
			set
			{
				this.label.Emphasized = value;
			}
		}

		[DefaultValue(false)]
		public bool UseStripeColor { get; set; }

		public override Color BackColor
		{
			get
			{
				return ControlColors.CreateParentBackColor(this, base.Enabled ? (this.UseStripeColor ? ControlColors.StripeBackground : Color.Transparent) : ControlColors.DisabledColor);
			}
			set
			{
			}
		}

		void checkBox_CheckedChanged(object sender, EventArgs e)
		{
			if (this.CheckBox)
			{
				this.numericUpDown.Enabled = this.checkBox.Checked;
				if (this.CheckedChanged != null)
				{
					this.CheckedChanged(this, EventArgs.Empty);
				}
			}
		}

		void numericUpDown_ValueChanged(object sender, EventArgs e)
		{
			if (this.ValueChanged != null)
			{
				this.ValueChanged(this, e);
			}
		}

		void numericUpDown_Enter(object sender, EventArgs e)
		{
			((NumericUpDown)sender).Select(0, ((NumericUpDown)sender).Text.Length);
		}

		public void RefreshCheckboxSize(int newDpi)
		{
			this.checkBox.Height = QMath.Round(24f * ((float)newDpi / 96f));
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			this.checkBox = new CheckBox();
			this.numericUpDown = new NumericUpDown();
			this.label = new EmphasizableLabel();
			((ISupportInitialize)this.numericUpDown).BeginInit();
			base.SuspendLayout();
			this.checkBox.Dock = DockStyle.Fill;
			this.checkBox.ForeColor = SystemColors.GrayText;
			this.checkBox.Location = new Point(0, 0);
			this.checkBox.Margin = new Padding(3, 2, 3, 2);
			this.checkBox.Name = "checkBox";
			this.checkBox.Size = new Size(228, 23);
			this.checkBox.TabIndex = 0;
			this.checkBox.Text = "checkBox";
			this.checkBox.UseVisualStyleBackColor = true;
			this.checkBox.Visible = false;
			this.checkBox.CheckedChanged += this.checkBox_CheckedChanged;
			this.numericUpDown.Dock = DockStyle.Right;
			this.numericUpDown.Location = new Point(228, 0);
			this.numericUpDown.Margin = new Padding(0, 2, 3, 2);
			this.numericUpDown.Name = "numericUpDown";
			this.numericUpDown.Size = new Size(72, 22);
			this.numericUpDown.TabIndex = 0;
			this.numericUpDown.TextAlign = HorizontalAlignment.Center;
			this.numericUpDown.ValueChanged += this.numericUpDown_ValueChanged;
			this.numericUpDown.Enter += this.numericUpDown_Enter;
			this.label.Dock = DockStyle.Fill;
			this.label.Location = new Point(0, 0);
			this.label.Name = "label";
			this.label.Padding = new Padding(3, 0, 0, 0);
			this.label.Size = new Size(228, 23);
			this.label.TabIndex = 0;
			this.label.Text = "label";
			this.label.TextAlign = ContentAlignment.MiddleLeft;
			base.AutoScaleMode = AutoScaleMode.None;
			base.Controls.Add(this.label);
			base.Controls.Add(this.checkBox);
			base.Controls.Add(this.numericUpDown);
			this.DoubleBuffered = true;
			base.Margin = new Padding(3, 2, 3, 2);
			base.Name = "LabeledNumericUpDown";
			base.Size = new Size(300, 23);
			((ISupportInitialize)this.numericUpDown).EndInit();
			base.ResumeLayout(false);
		}

		int nudWidth = 72;

		bool fCheckBox;

		IContainer components;

		EmphasizableLabel label;

		CheckBox checkBox;

		NumericUpDown numericUpDown;
	}
}
