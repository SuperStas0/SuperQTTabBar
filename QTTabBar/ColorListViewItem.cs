using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class ColorListViewItem : ListViewItem
	{
		public ColorListViewItem(string text, int color, int colorBack, FolderViewColorConditions conditions, FolderViewColorEnabledConditions enableds, FolderViewDynamicColor dynamicColorFore, FolderViewDynamicColor dynamicColorBack) : base(string.IsNullOrEmpty(text) ? ColorListViewItem.NotSpecifiedText : text)
		{
			this.UpdateColors(text, color, colorBack, conditions, enableds, dynamicColorFore, dynamicColorBack);
		}

		public void UpdateColors(string text, int color, int colorBack, FolderViewColorConditions conditions, FolderViewColorEnabledConditions enableds, FolderViewDynamicColor dynamicColorFore, FolderViewDynamicColor dynamicColorBack)
		{
			this.Value = text;
			this.ForeValue = color;
			this.BackValue = colorBack;
			this.conditions = conditions;
			this.enableds = enableds;
			this.DynamicForeColor = dynamicColorFore;
			this.DynamicBackColor = dynamicColorBack;
			if (this.DynamicForeColor != FolderViewDynamicColor.None)
			{
				base.ForeColor = ViewColorManager.GetCurrentDynamicColor(this.DynamicForeColor, (double)color / 100.0);
			}
			else if (ViewColorManager.IsValidColor(color))
			{
				base.ForeColor = ColorTranslator.FromWin32(color);
			}
			else
			{
				base.ForeColor = (QEnvironment.InNightMode ? ShellColors.Text : SystemColors.WindowText);
			}
			if (this.DynamicBackColor != FolderViewDynamicColor.None)
			{
				base.BackColor = ViewColorManager.GetCurrentDynamicColor(this.DynamicBackColor, (double)colorBack / 100.0);
			}
			else if (ViewColorManager.IsValidColor(colorBack))
			{
				base.BackColor = ColorTranslator.FromWin32(colorBack);
			}
			else
			{
				base.BackColor = (QEnvironment.InNightMode ? ShellColors.Light : SystemColors.Window);
			}
			string text2 = ViewColorManager.ConditionsToString(this.conditions, this.enableds, this.DynamicForeColor, this.DynamicBackColor);
			if (base.SubItems.Count == 1)
			{
				base.SubItems.Add(text2);
				return;
			}
			base.SubItems[1].Text = text2;
		}

		public int ForeValue { get; set; }

		public int BackValue { get; set; }

		public FolderViewColorConditions Conditions
		{
			get
			{
				return this.conditions;
			}
			set
			{
				if (this.conditions != value)
				{
					this.conditions = value;
					base.SubItems[1].Text = ViewColorManager.ConditionsToString(this.conditions, this.enableds, this.DynamicForeColor, this.DynamicBackColor);
				}
			}
		}

		public FolderViewColorEnabledConditions Enableds
		{
			get
			{
				return this.enableds;
			}
			set
			{
				if (this.enableds != value)
				{
					this.enableds = value;
					base.SubItems[1].Text = ViewColorManager.ConditionsToString(this.conditions, this.enableds, this.DynamicForeColor, this.DynamicBackColor);
				}
			}
		}

		public string Value { get; set; }

		public static string NotSpecifiedText { get; set; }

		public FolderViewDynamicColor DynamicForeColor { get; set; }

		public FolderViewDynamicColor DynamicBackColor { get; set; }

		FolderViewColorConditions conditions;

		FolderViewColorEnabledConditions enableds;
	}
}
