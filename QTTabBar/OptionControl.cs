using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	[DefaultProperty("SelectedIndex")]
	[DefaultEvent("SelectedIndexChanged")]
	sealed class OptionControl : UserControl
	{
		public event EventHandler SelectedIndexChanged;

		public event EventHandler RestorePageButtonClick;

		public event EventHandler SearchBoxTextChanged;

		public event EventHandler HelpButtonClick;

		public OptionControl()
		{
			this.InitializeComponent();
			this.collection = new OptionControl.OptionPanelItemCollection(this);
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			this.switches = new Switch[]
			{
				this.swtGeneral,
				this.swtHistory,
				this.swtTab,
				this.swtWindow,
				this.swtToolbar,
				this.swtUserEvent,
				this.swtDragDrop,
				this.swtFolderView,
				this.swtFolderView2,
				this.swtExtraView,
				this.swtAppearance1,
				this.swtGroup,
				this.swtApplication,
				this.switchCommands,
				this.swtPlugin,
				this.swtKeyShortcuts,
				this.swtPreview,
				this.swtSubFolderMenu,
				this.swtDesktopTool,
				this.swtSounds,
				this.swtMiscs
			};
			if (QEnvironment.RightToLeft)
			{
				this.tbSearchBox.RightToLeft = RightToLeft.Yes;
			}
			this.UpdatePanelColor();
		}

		public void UpdatePanelColor()
		{
			this.pnlTabs.BackColor = ColorTranslator.FromWin32(ViewColorManager.SetColorLuminosity(ViewColorManager.AccentColorCache.ColorRef, 0.89));
		}

		public void UpdateFont(Font font)
		{
			this.Font = font;
			this.lblTitle.Font = new Font(this.Font.FontFamily, this.Font.SizeInPoints * 12f / 9f);
		}

		public void SetImages(ImageStrip imageStrip)
		{
			this.swtGeneral.Image = imageStrip[0];
			this.swtHistory.Image = imageStrip[1];
			this.swtTab.Image = imageStrip[2];
			this.swtWindow.Image = imageStrip[3];
			this.swtUserEvent.Image = imageStrip[4];
			this.swtAppearance1.Image = imageStrip[5];
			this.swtGroup.Image = imageStrip[6];
			this.swtApplication.Image = imageStrip[7];
			this.swtPlugin.Image = imageStrip[8];
			this.swtSubFolderMenu.Image = imageStrip[9];
			this.swtDesktopTool.Image = imageStrip[10];
			this.swtSounds.Image = imageStrip[11];
			this.swtKeyShortcuts.Image = imageStrip[12];
			this.swtPreview.Image = imageStrip[13];
			this.btnHelp.Image = imageStrip[17];
		}

		[Category("OptionControl")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public OptionControl.OptionPanelItemCollection Items
		{
			get
			{
				return this.collection;
			}
		}

		[Category("OptionControl")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int SelectedIndex
		{
			get
			{
				return this.selectedIndex;
			}
			set
			{
				if (-1 < value && value < this.collection.Count)
				{
					this.SelectPanel(value);
					return;
				}
				throw new ArgumentOutOfRangeException("value", value, "this.collection.Count is " + this.collection.Count.ToString());
			}
		}

		public void Localize(string[] strRes, string strBtn)
		{
			for (int i = 0; i < strRes.Length; i++)
			{
				if (i < this.switches.Length)
				{
					this.switches[i].Text = strRes[i];
				}
			}
			this.btnRestorePageDefault.Text = strBtn;
			this.btnRestorePageDefault.Left = base.Width - this.btnRestorePageDefault.Width - Graphic.ScaleBy(OptionDialog.WindowScaling, 8);
		}

		public void GiveFocus(int index)
		{
			if (-1 < index && index < this.switches.Length)
			{
				this.switches[index].Focus();
			}
		}

		public void SetNewOptionSwitches(int[] indices)
		{
			if (indices != null)
			{
				foreach (int num in indices)
				{
					if (-1 < num && num < this.switches.Length)
					{
						this.switches[num].NewOption = true;
					}
				}
			}
		}

		public void SetRestoreButtonFlag(int[] indices)
		{
			foreach (int num in indices)
			{
				if (-1 < num && num < this.switches.Length)
				{
					this.switches[num].NoRestoreButton = true;
				}
			}
		}

		public void UpdateControlLocations()
		{
			this.btnHelp.Size = new Size(this.btnRestorePageDefault.Height, this.btnRestorePageDefault.Height);
			this.btnHelp.Location = new Point(this.btnRestorePageDefault.Left - this.btnHelp.Width - 8, this.btnRestorePageDefault.Top);
		}

		public string SearchText
		{
			get
			{
				return this.tbSearchBox.Text;
			}
		}

		public void ClearSearchText()
		{
			this.tbSearchBox.Clear();
		}

		public bool SearchTextBoxHasFocus
		{
			get
			{
				return this.tbSearchBox.Focused || this.tbSearchBox.Button.Focused;
			}
		}

		public void ShowSearchResultPanel()
		{
			base.SuspendLayout();
			OptionControl.OptionPanelItem optionPanelItem = this.collection[this.collection.Count - 1];
			optionPanelItem.Visible = true;
			optionPanelItem.BringToFront();
			for (int i = 0; i < this.collection.Count - 1; i++)
			{
				this.collection[i].Visible = false;
			}
			for (int j = 0; j < this.switches.Length; j++)
			{
				this.switches[j].Active = false;
			}
			this.lblTitle.Text = this.collection[this.collection.Count - 1].Text;
			this.lblTitle.SetImageWithoutOwning(Resources_Image.search16);
			this.lblTitle.Refresh();
			this.btnRestorePageDefault.Enabled = false;
			base.ResumeLayout();
		}

		public void HideSearchResultPanel()
		{
			this.SelectPanel(this.selectedIndex);
		}

		public bool IsSearchPanelActive
		{
			get
			{
				return this.collection[this.collection.Count - 1].Visible;
			}
		}

		void tbSearchBox_TextChanged(object sender, EventArgs e)
		{
			if (this.SearchBoxTextChanged != null)
			{
				this.SearchBoxTextChanged(this, EventArgs.Empty);
			}
		}

		void tbSearchBox_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
			if (e.KeyData == Keys.Down)
			{
				this.swtGeneral.Focus();
				return;
			}
			if (e.KeyData == Keys.Up)
			{
				this.swtMiscs.Focus();
			}
		}

		public IList<Switch> Switches
		{
			get
			{
				return this.switches;
			}
		}

		public Button HelpButton
		{
			get
			{
				return this.btnHelp;
			}
		}

		void SelectPanel(int index)
		{
			bool flag = this.selectedIndex != index;
			this.selectedIndex = index;
			base.SuspendLayout();
			if (-1 < index && index < this.collection.Count)
			{
				OptionControl.OptionPanelItem optionPanelItem = this.collection[index];
				optionPanelItem.Visible = true;
				optionPanelItem.BringToFront();
				for (int i = 0; i < this.collection.Count; i++)
				{
					if (i != index)
					{
						this.collection[i].Visible = false;
					}
				}
			}
			for (int j = 0; j < this.switches.Length; j++)
			{
				this.switches[j].Active = (j == index);
			}
			this.lblTitle.Text = this.switches[index].Text;
			this.lblTitle.SetImageWithoutOwning(this.switches[index].Image);
			this.lblTitle.Refresh();
			this.btnRestorePageDefault.Enabled = !this.switches[index].NoRestoreButton;
			base.ResumeLayout();
			if (flag && this.SelectedIndexChanged != null)
			{
				this.SelectedIndexChanged(this, EventArgs.Empty);
			}
		}

		Rectangle ItemBounds
		{
			get
			{
				return new Rectangle(this.pnlTabs.Right, this.lblTitle.Bottom, base.ClientSize.Width - this.pnlTabs.Width - base.Padding.Horizontal, base.ClientSize.Height - this.lblTitle.Height - base.Padding.Vertical);
			}
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			e.Graphics.FillRectangle(SystemBrushes.Window, e.ClipRectangle);
			using (Pen pen = new Pen(Color.FromArgb(137, 140, 149)))
			{
				e.Graphics.DrawLine(pen, new Point(0, base.Height - 1), new Point(base.Width - 1, base.Height - 1));
			}
		}

		protected override void OnLoad(EventArgs e)
		{
			this.lblTitle.Font = new Font(this.Font.FontFamily, 12f);
			this.SelectPanel(this.selectedIndex);
			base.OnLoad(e);
		}

		protected override void OnLayout(LayoutEventArgs e)
		{
			base.OnLayout(e);
			foreach (object obj in base.Controls)
			{
				OptionControl.OptionPanelItem optionPanelItem = obj as OptionControl.OptionPanelItem;
				if (optionPanelItem != null)
				{
					optionPanelItem.Bounds = this.ItemBounds;
				}
			}
		}

		void pnlTabs_Paint(object sender, PaintEventArgs e)
		{
			using (Pen pen = new Pen(QEnvironment.InNightMode ? ShellColors.Border : Color.FromArgb(204, 217, 234)))
			{
				e.Graphics.DrawLine(pen, new Point(this.pnlTabs.Width - 1, 0), new Point(this.pnlTabs.Width - 1, this.pnlTabs.Height));
			}
		}

		void pnlTabs_Click(object sender, EventArgs e)
		{
			if (-1 < this.selectedIndex && this.selectedIndex < this.switches.Length)
			{
				this.switches[this.selectedIndex].Focus();
			}
		}

		void switches_Click(object sender, EventArgs e)
		{
			object[] array = this.switches;
			this.SelectPanel(Array.IndexOf<object>(array, sender));
		}

		void btnRestorePageDefault_Click(object sender, EventArgs e)
		{
			if (this.RestorePageButtonClick != null)
			{
				this.RestorePageButtonClick(this, EventArgs.Empty);
			}
		}

		void btnHelp_Click(object sender, EventArgs e)
		{
			if (this.HelpButtonClick != null)
			{
				this.HelpButtonClick(this, EventArgs.Empty);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (this.lblTitle != null)
			{
				this.lblTitle.Image = null;
			}
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		void InitializeComponent()
		{
			this.pnlTabs = new Panel();
			this.tbSearchBox = new BanneredTextBox();
			this.swtGeneral = new Switch();
			this.swtHistory = new Switch();
			this.swtTab = new Switch();
			this.swtWindow = new Switch();
			this.swtToolbar = new Switch();
			this.swtUserEvent = new Switch();
			this.swtDragDrop = new Switch();
			this.swtFolderView = new Switch();
			this.swtFolderView2 = new Switch();
			this.swtExtraView = new Switch();
			this.swtAppearance1 = new Switch();
			this.swtGroup = new Switch();
			this.swtApplication = new Switch();
			this.switchCommands = new Switch();
			this.swtPlugin = new Switch();
			this.swtKeyShortcuts = new Switch();
			this.swtPreview = new Switch();
			this.swtSubFolderMenu = new Switch();
			this.swtDesktopTool = new Switch();
			this.swtSounds = new Switch();
			this.swtMiscs = new Switch();
			this.btnRestorePageDefault = new Button();
			this.btnHelp = new Button();
			this.lblTitle = new Switch();
			this.pnlTabs.SuspendLayout();
			base.SuspendLayout();
			this.pnlTabs.AutoScroll = true;
			this.pnlTabs.BackColor = SystemColors.Window;
			this.pnlTabs.Controls.Add(this.tbSearchBox);
			this.pnlTabs.Controls.Add(this.swtGeneral);
			this.pnlTabs.Controls.Add(this.swtHistory);
			this.pnlTabs.Controls.Add(this.swtTab);
			this.pnlTabs.Controls.Add(this.swtWindow);
			this.pnlTabs.Controls.Add(this.swtToolbar);
			this.pnlTabs.Controls.Add(this.swtUserEvent);
			this.pnlTabs.Controls.Add(this.swtDragDrop);
			this.pnlTabs.Controls.Add(this.swtFolderView);
			this.pnlTabs.Controls.Add(this.swtFolderView2);
			this.pnlTabs.Controls.Add(this.swtExtraView);
			this.pnlTabs.Controls.Add(this.swtAppearance1);
			this.pnlTabs.Controls.Add(this.swtGroup);
			this.pnlTabs.Controls.Add(this.swtApplication);
			this.pnlTabs.Controls.Add(this.switchCommands);
			this.pnlTabs.Controls.Add(this.swtPlugin);
			this.pnlTabs.Controls.Add(this.swtKeyShortcuts);
			this.pnlTabs.Controls.Add(this.swtPreview);
			this.pnlTabs.Controls.Add(this.swtSubFolderMenu);
			this.pnlTabs.Controls.Add(this.swtDesktopTool);
			this.pnlTabs.Controls.Add(this.swtSounds);
			this.pnlTabs.Controls.Add(this.swtMiscs);
			this.pnlTabs.Dock = DockStyle.Left;
			this.pnlTabs.Location = new Point(0, 0);
			this.pnlTabs.Margin = new Padding(3, 2, 3, 2);
			this.pnlTabs.Name = "pnlTabs";
			this.pnlTabs.Size = new Size(180, 639);
			this.pnlTabs.TabIndex = 0;
			this.pnlTabs.Click += this.pnlTabs_Click;
			this.pnlTabs.Paint += this.pnlTabs_Paint;
			this.tbSearchBox.Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.tbSearchBox.Location = new Point(6, 12);
			this.tbSearchBox.Name = "tbSearchBox";
			this.tbSearchBox.Size = new Size(168, 27);
			this.tbSearchBox.TabIndex = 0;
			this.tbSearchBox.TextChanged += this.tbSearchBox_TextChanged;
			this.tbSearchBox.PreviewKeyDown += this.tbSearchBox_PreviewKeyDown;
			this.swtGeneral.Active = true;
			this.swtGeneral.BackColor = Color.Transparent;
			this.swtGeneral.Location = new Point(6, 48);
			this.swtGeneral.Name = "swtGeneral";
			this.swtGeneral.Size = new Size(168, 24);
			this.swtGeneral.TabIndex = 1;
			this.swtGeneral.Text = "General 0";
			this.swtGeneral.Click += this.switches_Click;
			this.swtHistory.BackColor = Color.Transparent;
			this.swtHistory.Location = new Point(6, 74);
			this.swtHistory.Name = "swtHistory";
			this.swtHistory.Size = new Size(168, 24);
			this.swtHistory.TabIndex = 2;
			this.swtHistory.Text = "History 1";
			this.swtHistory.Click += this.switches_Click;
			this.swtTab.BackColor = Color.Transparent;
			this.swtTab.Location = new Point(6, 100);
			this.swtTab.Name = "swtTab";
			this.swtTab.Size = new Size(168, 24);
			this.swtTab.TabIndex = 3;
			this.swtTab.Text = "Tab 2";
			this.swtTab.Click += this.switches_Click;
			this.swtWindow.BackColor = Color.Transparent;
			this.swtWindow.Location = new Point(6, 126);
			this.swtWindow.Name = "swtWindow";
			this.swtWindow.Size = new Size(168, 24);
			this.swtWindow.TabIndex = 4;
			this.swtWindow.Text = "Window 3";
			this.swtWindow.Click += this.switches_Click;
			this.swtToolbar.BackColor = Color.Transparent;
			this.swtToolbar.Location = new Point(6, 152);
			this.swtToolbar.Name = "swtToolbar";
			this.swtToolbar.Size = new Size(168, 24);
			this.swtToolbar.TabIndex = 5;
			this.swtToolbar.Text = "Toolbar 4";
			this.swtToolbar.Click += this.switches_Click;
			this.swtUserEvent.BackColor = Color.Transparent;
			this.swtUserEvent.Location = new Point(6, 178);
			this.swtUserEvent.Name = "swtUserEvent";
			this.swtUserEvent.Size = new Size(168, 24);
			this.swtUserEvent.TabIndex = 6;
			this.swtUserEvent.Text = "Event 5";
			this.swtUserEvent.Click += this.switches_Click;
			this.swtDragDrop.BackColor = Color.Transparent;
			this.swtDragDrop.Location = new Point(6, 204);
			this.swtDragDrop.Name = "swtDragDrop";
			this.swtDragDrop.Size = new Size(168, 24);
			this.swtDragDrop.TabIndex = 7;
			this.swtDragDrop.Text = "DragDrop 6";
			this.swtDragDrop.Click += this.switches_Click;
			this.swtFolderView.BackColor = Color.Transparent;
			this.swtFolderView.Location = new Point(6, 230);
			this.swtFolderView.Name = "swtFolderView";
			this.swtFolderView.Size = new Size(168, 24);
			this.swtFolderView.TabIndex = 8;
			this.swtFolderView.Text = "Folder view 7";
			this.swtFolderView.Click += this.switches_Click;
			this.swtFolderView2.BackColor = Color.Transparent;
			this.swtFolderView2.Location = new Point(6, 256);
			this.swtFolderView2.Name = "swtFolderView2";
			this.swtFolderView2.Size = new Size(168, 24);
			this.swtFolderView2.TabIndex = 9;
			this.swtFolderView2.Text = "Compatible View 8";
			this.swtFolderView2.Click += this.switches_Click;
			this.swtExtraView.BackColor = Color.Transparent;
			this.swtExtraView.Location = new Point(6, 282);
			this.swtExtraView.Name = "swtExtraView";
			this.swtExtraView.Size = new Size(168, 24);
			this.swtExtraView.TabIndex = 10;
			this.swtExtraView.Text = "Extra Views 9";
			this.swtExtraView.Click += this.switches_Click;
			this.swtAppearance1.BackColor = Color.Transparent;
			this.swtAppearance1.Location = new Point(6, 308);
			this.swtAppearance1.Name = "swtAppearance1";
			this.swtAppearance1.Size = new Size(168, 24);
			this.swtAppearance1.TabIndex = 11;
			this.swtAppearance1.Text = "Appearance 10";
			this.swtAppearance1.Click += this.switches_Click;
			this.swtGroup.BackColor = Color.Transparent;
			this.swtGroup.Location = new Point(6, 334);
			this.swtGroup.Name = "swtGroup";
			this.swtGroup.Size = new Size(168, 24);
			this.swtGroup.TabIndex = 12;
			this.swtGroup.Text = "Group 11";
			this.swtGroup.Click += this.switches_Click;
			this.swtApplication.BackColor = Color.Transparent;
			this.swtApplication.Location = new Point(6, 360);
			this.swtApplication.Name = "swtApplication";
			this.swtApplication.Size = new Size(168, 24);
			this.swtApplication.TabIndex = 13;
			this.swtApplication.Text = "App Launcher 12";
			this.swtApplication.Click += this.switches_Click;
			this.switchCommands.BackColor = Color.Transparent;
			this.switchCommands.Location = new Point(6, 386);
			this.switchCommands.Name = "switchCommands";
			this.switchCommands.Size = new Size(168, 24);
			this.switchCommands.TabIndex = 14;
			this.switchCommands.Text = "Commands 13";
			this.switchCommands.Click += this.switches_Click;
			this.swtPlugin.BackColor = Color.Transparent;
			this.swtPlugin.Location = new Point(6, 412);
			this.swtPlugin.Name = "swtPlugin";
			this.swtPlugin.Size = new Size(168, 24);
			this.swtPlugin.TabIndex = 15;
			this.swtPlugin.Text = "Plugin 14";
			this.swtPlugin.Click += this.switches_Click;
			this.swtKeyShortcuts.BackColor = Color.Transparent;
			this.swtKeyShortcuts.Location = new Point(6, 438);
			this.swtKeyShortcuts.Name = "swtKeyShortcuts";
			this.swtKeyShortcuts.Size = new Size(168, 24);
			this.swtKeyShortcuts.TabIndex = 16;
			this.swtKeyShortcuts.Text = "Key shortcuts 15";
			this.swtKeyShortcuts.Click += this.switches_Click;
			this.swtPreview.BackColor = Color.Transparent;
			this.swtPreview.Location = new Point(6, 464);
			this.swtPreview.Name = "swtPreview";
			this.swtPreview.Size = new Size(168, 24);
			this.swtPreview.TabIndex = 17;
			this.swtPreview.Text = "Preview 16";
			this.swtPreview.Click += this.switches_Click;
			this.swtSubFolderMenu.BackColor = Color.Transparent;
			this.swtSubFolderMenu.Location = new Point(6, 490);
			this.swtSubFolderMenu.Name = "swtSubFolderMenu";
			this.swtSubFolderMenu.Size = new Size(168, 24);
			this.swtSubFolderMenu.TabIndex = 18;
			this.swtSubFolderMenu.Text = "Sub folder menu 17";
			this.swtSubFolderMenu.Click += this.switches_Click;
			this.swtDesktopTool.BackColor = Color.Transparent;
			this.swtDesktopTool.Location = new Point(6, 516);
			this.swtDesktopTool.Name = "swtDesktopTool";
			this.swtDesktopTool.Size = new Size(168, 24);
			this.swtDesktopTool.TabIndex = 19;
			this.swtDesktopTool.Text = "Desktop tool 18";
			this.swtDesktopTool.Click += this.switches_Click;
			this.swtSounds.BackColor = Color.Transparent;
			this.swtSounds.Location = new Point(6, 542);
			this.swtSounds.Name = "swtSounds";
			this.swtSounds.Size = new Size(168, 24);
			this.swtSounds.TabIndex = 20;
			this.swtSounds.Text = "Sounds 19";
			this.swtSounds.Click += this.switches_Click;
			this.swtMiscs.BackColor = Color.Transparent;
			this.swtMiscs.Location = new Point(6, 568);
			this.swtMiscs.Name = "swtMiscs";
			this.swtMiscs.Size = new Size(168, 24);
			this.swtMiscs.TabIndex = 21;
			this.swtMiscs.Text = "Miscs 20";
			this.swtMiscs.Click += this.switches_Click;
			this.btnRestorePageDefault.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.btnRestorePageDefault.AutoSize = true;
			this.btnRestorePageDefault.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			this.btnRestorePageDefault.Location = new Point(501, 8);
			this.btnRestorePageDefault.Name = "btnRestorePageDefault";
			this.btnRestorePageDefault.Size = new Size(208, 30);
			this.btnRestorePageDefault.TabIndex = 2;
			this.btnRestorePageDefault.Text = "Restore Default on this page";
			this.btnRestorePageDefault.UseVisualStyleBackColor = true;
			this.btnRestorePageDefault.Click += this.btnRestorePageDefault_Click;
			this.btnHelp.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.btnHelp.Location = new Point(518, 8);
			this.btnHelp.Name = "btnHelp";
			this.btnHelp.Size = new Size(22, 22);
			this.btnHelp.TabIndex = 3;
			this.btnHelp.UseVisualStyleBackColor = true;
			this.btnHelp.Click += this.btnHelp_Click;
			this.lblTitle.Anchor = (AnchorStyles.Top | AnchorStyles.Left);
			this.lblTitle.BackColor = SystemColors.Window;
			this.lblTitle.Dock = DockStyle.Top;
			this.lblTitle.Enabled = false;
			this.lblTitle.Location = new Point(180, 0);
			this.lblTitle.Margin = new Padding(3, 2, 3, 2);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Padding = new Padding(16, 0, 0, 0);
			this.lblTitle.Size = new Size(534, 40);
			this.lblTitle.TabIndex = 1;
			this.lblTitle.Text = "General";
			this.lblTitle.TextImageAlign = ContentAlignment.MiddleLeft;
			base.AutoScaleMode = AutoScaleMode.None;
			this.BackColor = SystemColors.Window;
			base.Controls.Add(this.btnHelp);
			base.Controls.Add(this.btnRestorePageDefault);
			base.Controls.Add(this.lblTitle);
			base.Controls.Add(this.pnlTabs);
			this.Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
			base.Name = "OptionControl";
			base.Padding = new Padding(0, 0, 0, 1);
			base.Size = new Size(714, 640);
			this.pnlTabs.ResumeLayout(false);
			this.pnlTabs.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		OptionControl.OptionPanelItemCollection collection;

		int selectedIndex;

		Switch[] switches;

		IContainer components;

		Panel pnlTabs;

		Switch swtFolderView;

		Switch swtUserEvent;

		Switch swtWindow;

		Switch swtTab;

		Switch swtGeneral;

		Switch swtDesktopTool;

		Switch swtSubFolderMenu;

		Switch swtPreview;

		Switch swtKeyShortcuts;

		Switch swtPlugin;

		Switch swtApplication;

		Switch swtGroup;

		Switch swtAppearance1;

		Switch swtMiscs;

		Switch swtSounds;

		Switch lblTitle;

		Switch swtHistory;

		Switch swtToolbar;

		Switch swtDragDrop;

		Switch swtFolderView2;

		Switch switchCommands;

		Button btnRestorePageDefault;

		Switch swtExtraView;

		BanneredTextBox tbSearchBox;

		Button btnHelp;

		public sealed class OptionPanelItem : Panel
		{
			public OptionPanelItem()
			{
				base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
				this.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
				this.AutoScroll = true;
				base.Padding = new Padding(8);
			}

			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public new int TabIndex
			{
				get
				{
					return base.TabIndex;
				}
				set
				{
					base.TabIndex = value;
				}
			}

			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			[DefaultValue(typeof(AnchorStyles), "Top, Left, Right, Bottom")]
			public override AnchorStyles Anchor
			{
				get
				{
					return base.Anchor;
				}
				set
				{
					base.Anchor = value;
				}
			}

			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public override bool AutoScroll
			{
				get
				{
					return base.AutoScroll;
				}
				set
				{
					base.AutoScroll = value;
				}
			}
		}

		public sealed class OptionPanelItemCollection : List<OptionControl.OptionPanelItem>
		{
			public OptionPanelItemCollection(OptionControl optionControl)
			{
				this.owner = optionControl;
			}

			public new OptionControl.OptionPanelItem this[int index]
			{
				get
				{
					return base[index];
				}
				set
				{
					if (value != null)
					{
						base[index] = value;
						return;
					}
					throw new ArgumentException("The value is null or not OptionPanelItem.");
				}
			}

			public new void Add(OptionControl.OptionPanelItem item)
			{
				this.owner.Controls.Add(item);
				base.Add(item);
			}

			OptionControl owner;
		}
	}
}
