using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace QTTabBarLib
{
	[DefaultEvent("SelectedIndexChanged")]
	sealed class LabeledComboBox : UserControl, IControlWithCheckbox
	{
		public event EventHandler SelectedIndexChanged;

		public LabeledComboBox()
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

		[Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design", typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ComboBox.ObjectCollection Items
		{
			get
			{
				return this.comboBox.Items;
			}
		}

		[DefaultValue(-1)]
		public int SelectedIndex
		{
			get
			{
				return this.comboBox.SelectedIndex;
			}
			set
			{
				this.comboBox.SelectedIndex = value;
			}
		}

		[DefaultValue(130)]
		public int ComboBoxWidth
		{
			get
			{
				return this.comboBoxWidth;
			}
			set
			{
				int width = this.comboBox.Width;
				this.comboBox.Width = value;
				this.comboBoxWidth = value;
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
				this.comboBox.Enabled = (!value || this.checkBox.Checked);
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

		[Browsable(false)]
		public ComboBox ComboBox
		{
			get
			{
				return this.comboBox;
			}
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int UserEventValue { get; set; }

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int Index { get; set; }

		void checkBox_CheckedChanged(object sender, EventArgs e)
		{
			if (this.CheckBox)
			{
				this.comboBox.Enabled = this.checkBox.Checked;
			}
		}

		void comboBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.SelectedIndexChanged != null)
			{
				this.SelectedIndexChanged(this, e);
			}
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
			this.label = new EmphasizableLabel();
			this.comboBox = new AutoWidthComboBox();
			base.SuspendLayout();
			this.checkBox.Dock = DockStyle.Fill;
			this.checkBox.ForeColor = SystemColors.GrayText;
			this.checkBox.Location = new Point(0, 0);
			this.checkBox.Margin = new Padding(3, 2, 3, 2);
			this.checkBox.Name = "checkBox";
			this.checkBox.Size = new Size(145, 23);
			this.checkBox.TabIndex = 0;
			this.checkBox.Text = "checkBox";
			this.checkBox.UseVisualStyleBackColor = true;
			this.checkBox.Visible = false;
			this.checkBox.CheckedChanged += this.checkBox_CheckedChanged;
			this.label.Dock = DockStyle.Fill;
			this.label.Location = new Point(0, 0);
			this.label.Name = "label";
			this.label.Padding = new Padding(3, 0, 0, 0);
			this.label.Size = new Size(145, 23);
			this.label.TabIndex = 0;
			this.label.Text = "label";
			this.label.TextAlign = ContentAlignment.MiddleLeft;
			this.comboBox.Disableds = null;
			this.comboBox.Dock = DockStyle.Right;
			this.comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			this.comboBox.Location = new Point(145, 0);
			this.comboBox.Margin = new Padding(0, 2, 3, 0);
			this.comboBox.Name = "comboBox";
			this.comboBox.Size = new Size(112, 20);
			this.comboBox.TabIndex = 1;
			this.comboBox.SelectedIndexChanged += this.comboBox_SelectedIndexChanged;
			base.AutoScaleDimensions = new SizeF(96f, 96f);
			base.AutoScaleMode = AutoScaleMode.Dpi;
			base.AutoSizeMode = AutoSizeMode.GrowOnly;
			base.Controls.Add(this.label);
			base.Controls.Add(this.checkBox);
			base.Controls.Add(this.comboBox);
			this.DoubleBuffered = true;
			base.Margin = new Padding(3, 2, 3, 2);
			base.Name = "LabeledComboBox";
			base.Size = new Size(257, 24);
			base.ResumeLayout(false);
		}

		int comboBoxWidth = 130;

		bool fCheckBox;

		IContainer components;

		EmphasizableLabel label;

		AutoWidthComboBox comboBox;

		CheckBox checkBox;
	}
}
