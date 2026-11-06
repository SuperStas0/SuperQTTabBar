using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	partial class DynamicColorForm : DpiAwareForm
	{
		public DynamicColorForm(FolderViewDynamicColor current, int lum)
		{
			this.InitializeComponent();
			this.DynamicColor = ((current == FolderViewDynamicColor.None) ? FolderViewDynamicColor.Accent : current);
			this.lum = lum;
			if (OptionDialog.WindowScaling > 1f)
			{
				base.ScaleBeforeHandleIsCreatedCore();
			}
		}

		void DynamicColorForm_Load(object sender, EventArgs e)
		{
			this.Text = StringResources.Option.FolderView[101];
			ComboBox.ObjectCollection items = this.comboBox1.Items;
			object[] items2 = new string[]
			{
				StringResources.Option.FolderView[102],
				StringResources.Option.FolderView[103]
			};
			items.AddRange(items2);
			this.btnOK.Text = StringResources.Dialogs.Buttons[0];
			this.btnCancel.Text = StringResources.Dialogs.Buttons[1];
			this.comboBox1.SelectedIndex = ((this.DynamicColor == FolderViewDynamicColor.Background) ? 1 : 0);
			this.comboBox1.SelectedIndexChanged += this.comboBox1_SelectedIndexChanged;
			this.trackBar1.Value = Math.Min(100, Math.Max(0, this.lum));
			this.trackBar1.ValueChanged += this.trackBar1_ValueChanged;
			this.UpdateColor();
		}

		void UpdateColor()
		{
			this.panel1.BackColor = ViewColorManager.GetCurrentDynamicColor((this.comboBox1.SelectedIndex == 1) ? FolderViewDynamicColor.Background : FolderViewDynamicColor.Accent, (double)this.Luminosity / 100.0);
			this.label2.Text = StringResources.Option.FolderView[104] + " : " + this.trackBar1.Value.ToString();
		}

		public FolderViewDynamicColor DynamicColor { get; set; }

		public int Luminosity
		{
			get
			{
				return this.trackBar1.Value;
			}
		}

		void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.DynamicColor = ((this.comboBox1.SelectedIndex == 1) ? FolderViewDynamicColor.Background : FolderViewDynamicColor.Accent);
			this.trackBar1.Value = 50;
			this.UpdateColor();
		}

		void trackBar1_ValueChanged(object sender, EventArgs e)
		{
			this.UpdateColor();
		}

		int lum;
	}
}
