using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class PluginViewItem : Control
	{
		public event EventHandler OptionButtonClick;

		public event EventHandler DisableButtonClick;

		public event EventHandler RemoveButtonClick;

		public static int MAX_HEIGHT
		{
			get
			{
				return Graphic.ScaleBy(OptionDialog.WindowScaling, 200);
			}
		}

		public static float DEFAULT_HEIGHT
		{
			get
			{
				return (float)Graphic.ScaleBy(OptionDialog.WindowScaling, 55);
			}
		}

		static int XPOS_TEXTS
		{
			get
			{
				return Graphic.ScaleBy(OptionDialog.WindowScaling, 48);
			}
		}

		static int YPOS_DESCRIPTION
		{
			get
			{
				return Graphic.ScaleBy(OptionDialog.WindowScaling, 30);
			}
		}

		static int PADDING
		{
			get
			{
				return Graphic.ScaleBy(OptionDialog.WindowScaling, 12);
			}
		}

		static int IMAGESIZE
		{
			get
			{
				return Graphic.ScaleBy(OptionDialog.WindowScaling, 24);
			}
		}

		public PluginViewItem(PluginInformation pi, PluginAssembly pa)
		{
			this.PluginInfo = pi;
			this.PluingAssembly = pa;
			base.Name = pi.Name;
			this.version = pi.Version;
			this.author = pi.Author;
			this.description = pi.Description;
			this.fEnabled = pi.Enabled;
			base.Size = Graphic.ScaleBy(OptionDialog.WindowScaling, new Size(256, 55));
			base.Margin = Padding.Empty;
			base.Dock = DockStyle.Fill;
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			if (!pa.Certificated)
			{
				this.TooltipText = StringResources.Option.Plugin[8];
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (this.imageCache != null)
			{
				this.imageCache.Dispose();
				this.imageCache = null;
			}
			base.Dispose(disposing);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Rectangle rectangle = new Rectangle(2, 0, base.Width - 2, base.Height);
			if (this.fSelected)
			{
				Graphic.DrawImageWithSizingMargin(this.fEnabled ? this.imageCache[BmpCacheKey.MenuSelectionWin7Hot] : this.imageCache[BmpCacheKey.MenuSelectionWin7Disabled], e.Graphics, new Padding(3), rectangle);
			}
			else if (this.fMouseEntered)
			{
				if (this.fEnabled)
				{
					Graphic.DrawImageWithSizingMargin(this.imageCache[BmpCacheKey.MenuSelectionWin7], e.Graphics, new Padding(3), rectangle);
				}
				else
				{
					Graphic.DrawImageWithSizingMargin(this.imageCache[BmpCacheKey.MenuSelectionWin7Disabled], e.Graphics, new Padding(3), rectangle);
				}
			}
			else
			{
				using (SolidBrush solidBrush = new SolidBrush(QEnvironment.InNightMode ? ShellColors.Light : SystemColors.Window))
				{
					e.Graphics.FillRectangle(solidBrush, rectangle);
				}
			}
			Rectangle destRect = new Rectangle(PluginViewItem.PADDING, PluginViewItem.PADDING, PluginViewItem.IMAGESIZE, PluginViewItem.IMAGESIZE);
			Image image = this.PluginInfo.ImageLarge ?? this.imageCache[BmpCacheKey.Unknown24];
			try
			{
				if (this.fEnabled)
				{
					e.Graphics.DrawImage(image, destRect, new Rectangle(0, 0, PluginViewItem.IMAGESIZE, PluginViewItem.IMAGESIZE), GraphicsUnit.Pixel);
				}
				else
				{
					using (Image image2 = ToolStripRenderer.CreateDisabledImage(image))
					{
						e.Graphics.DrawImage(image2, destRect, 0, 0, PluginViewItem.IMAGESIZE, PluginViewItem.IMAGESIZE, GraphicsUnit.Pixel);
					}
				}
				e.Graphics.DrawImage(this.PluingAssembly.Certificated ? Resources_Image.certificated : PluginViewItem.ThirdPartyImage, new Rectangle(base.Width - PluginViewItem.PADDING - 32, PluginViewItem.PADDING, 32, 32), new Rectangle(0, 0, 32, 32), GraphicsUnit.Pixel);
			}
			catch (Exception)
			{
			}
			TextFormatFlags textFormatFlags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak;
			Color foreColor = QEnvironment.InNightMode ? (this.fEnabled ? ShellColors.Text : ShellColors.Disabled) : (this.fSelected ? SystemColors.WindowText : (this.fEnabled ? SystemColors.WindowText : SystemColors.GrayText));
			Size size;
			using (Font font = new Font(this.Font, FontStyle.Bold))
			{
				size = TextRenderer.MeasureText(e.Graphics, base.Name, font, new Size((int)((double)base.Width * 0.66), 0), textFormatFlags);
				TextRenderer.DrawText(e.Graphics, base.Name, font, new Rectangle(new Point(PluginViewItem.XPOS_TEXTS, Graphic.ScaleBy(OptionDialog.WindowScaling, 8)), size), foreColor, textFormatFlags);
			}
			TextRenderer.DrawText(e.Graphics, this.version + "    by " + this.author, this.Font, new Point(PluginViewItem.XPOS_TEXTS + PluginViewItem.PADDING + size.Width, Graphic.ScaleBy(OptionDialog.WindowScaling, 8)), this.fEnabled ? SystemColors.HotTrack : SystemColors.GrayText, textFormatFlags);
			textFormatFlags &= ~TextFormatFlags.SingleLine;
			Size size2 = TextRenderer.MeasureText(e.Graphics, this.description, this.Font, new Size(Math.Max(base.Width - Graphic.ScaleBy(OptionDialog.WindowScaling, 60), Graphic.ScaleBy(OptionDialog.WindowScaling, 64)), 0), textFormatFlags);
			TextRenderer.DrawText(e.Graphics, this.description, this.Font, new Rectangle(PluginViewItem.XPOS_TEXTS, PluginViewItem.YPOS_DESCRIPTION, size2.Width, this.fSelected ? size2.Height : Graphic.ScaleBy(OptionDialog.WindowScaling, 19)), SystemColors.GrayText, textFormatFlags);
			using (Pen pen = new Pen(PluginViewItem.ConvertColor(SystemColors.GrayText)))
			{
				pen.DashStyle = DashStyle.Dot;
				e.Graphics.DrawLine(pen, 0, base.Height - 1, base.Width - 1, base.Height - 1);
			}
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyData == Keys.Delete && this.RemoveButtonClick != null)
			{
				this.RemoveButtonClick(this, EventArgs.Empty);
				return;
			}
			base.OnKeyDown(e);
		}

		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.fMouseEntered = true;
			this.Refresh();
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.fMouseEntered = false;
			this.Refresh();
		}

		public bool PluginEnabled
		{
			get
			{
				return this.fEnabled;
			}
			set
			{
				this.fEnabled = value;
				if (this.fEnabled)
				{
					if (this.fHasOption && this.btnOption != null)
					{
						this.btnOption.Enabled = true;
					}
					if (this.btnDisable != null)
					{
						this.btnDisable.Text = PluginView.BTN_DISABLE;
					}
				}
				else
				{
					if (this.fHasOption && this.btnOption != null)
					{
						this.btnOption.Enabled = false;
					}
					if (this.btnDisable != null)
					{
						this.btnDisable.Text = PluginView.BTN_ENABLE;
					}
				}
				base.Invalidate();
			}
		}

		public bool HasOption
		{
			get
			{
				return this.fHasOption;
			}
		}

		public bool HasOptionQueried
		{
			get
			{
				return this.fHasOptionQueried;
			}
		}

		public int SelectPlugin(bool fHasOption)
		{
			base.Select();
			bool flag = false;
			if (base.Parent != null)
			{
				flag = ((PluginView)base.Parent).fNowApplying;
			}
			if (this.fSelected && !flag)
			{
				return base.Height;
			}
			this.fSelected = true;
			this.fHasOption = fHasOption;
			this.fHasOptionQueried = true;
			Size size;
			using (Graphics graphics = base.CreateGraphics())
			{
				size = TextRenderer.MeasureText(graphics, this.description, this.Font, new Size(Math.Max(base.Width - Graphic.ScaleBy(OptionDialog.WindowScaling, 60), 64), 0), TextFormatFlags.EndEllipsis | TextFormatFlags.ExpandTabs | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak);
			}
			int result = PluginViewItem.YPOS_DESCRIPTION + PluginViewItem.PADDING + Graphic.ScaleBy(OptionDialog.WindowScaling, 23) + size.Height;
			if (this.btnOption == null)
			{
				this.CreateButtons();
				return result;
			}
			this.SetButtonsVisble(true);
			this.btnOption.Enabled = this.fHasOption;
			return result;
		}

		public void UnselectPlugin()
		{
			if (this.fSelected)
			{
				this.fSelected = false;
				if (this.btnOption != null)
				{
					this.SetButtonsVisble(false);
				}
				base.Invalidate();
			}
		}

		public void Applied()
		{
			this.fHasOptionQueried = false;
		}

		public string TooltipText { get; set; }

		void CreateButtons()
		{
			base.SuspendLayout();
			this.btnOption = new Button();
			this.btnOption.Text = PluginView.BTN_OPTION;
			this.btnOption.Size = Graphic.ScaleBy(OptionDialog.WindowScaling, new Size(75, 23));
			this.btnOption.Location = new Point(Graphic.ScaleBy(OptionDialog.WindowScaling, 48), base.Height - Graphic.ScaleBy(OptionDialog.WindowScaling, 23) - 6);
			this.btnOption.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.btnOption.UseVisualStyleBackColor = true;
			this.btnOption.Enabled = this.fHasOption;
			this.btnOption.Click += this.btns_Click;
			this.btnDisable = new Button();
			this.btnDisable.Text = (this.fEnabled ? PluginView.BTN_DISABLE : PluginView.BTN_ENABLE);
			this.btnDisable.Size = Graphic.ScaleBy(OptionDialog.WindowScaling, new Size(75, 23));
			this.btnDisable.Location = new Point(base.Width - Graphic.ScaleBy(OptionDialog.WindowScaling, 168), base.Height - Graphic.ScaleBy(OptionDialog.WindowScaling, 23) - 6);
			this.btnDisable.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.btnDisable.UseVisualStyleBackColor = true;
			this.btnDisable.Click += this.btns_Click;
			this.btnRemove = new Button();
			this.btnRemove.Text = PluginView.BTN_REMOVE;
			this.btnRemove.Size = Graphic.ScaleBy(OptionDialog.WindowScaling, new Size(75, 23));
			this.btnRemove.Location = new Point(base.Width - Graphic.ScaleBy(OptionDialog.WindowScaling, 87), base.Height - Graphic.ScaleBy(OptionDialog.WindowScaling, 23) - 6);
			this.btnRemove.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.btnRemove.UseVisualStyleBackColor = true;
			this.btnRemove.Click += this.btns_Click;
			base.Controls.Add(this.btnOption);
			base.Controls.Add(this.btnDisable);
			base.Controls.Add(this.btnRemove);
			base.ResumeLayout();
		}

		void btns_Click(object sender, EventArgs e)
		{
			if (sender == this.btnOption)
			{
				if (this.OptionButtonClick != null)
				{
					this.OptionButtonClick(this, EventArgs.Empty);
					return;
				}
			}
			else if (sender == this.btnDisable)
			{
				if (this.DisableButtonClick != null)
				{
					this.DisableButtonClick(this, EventArgs.Empty);
					return;
				}
			}
			else if (sender == this.btnRemove && this.RemoveButtonClick != null)
			{
				this.RemoveButtonClick(this, EventArgs.Empty);
			}
		}

		void SetButtonsVisble(bool fVisible)
		{
			Control control = this.btnOption;
			Control control2 = this.btnDisable;
			this.btnRemove.Visible = fVisible;
			control2.Visible = fVisible;
			control.Visible = fVisible;
		}

		static Color ConvertColor(Color clr)
		{
			return Color.FromArgb((int)((double)clr.A * 0.2), clr);
		}

		string author;

		string version;

		string description;

		bool fHasOption;

		bool fHasOptionQueried;

		bool fEnabled;

		bool fSelected;

		bool fMouseEntered;

		ResourceCache<BmpCacheKey, Bitmap> imageCache = new ResourceCache<BmpCacheKey, Bitmap>(new Func<BmpCacheKey, Bitmap>(KeyResourceConverters.ToBitmap), true);

		Button btnOption;

		Button btnDisable;

		Button btnRemove;

		public PluginInformation PluginInfo;

		public PluginAssembly PluingAssembly;

		static Image ThirdPartyImage = Icon.FromHandle(Graphic.LoadIconFromResource("\"%SystemRoot%\\system32\\SHELL32.dll\", 233", 32)).ToBitmap();
	}
}
