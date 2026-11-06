using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class TableTabItem : Control
	{
		int IMAGE_SIZE_BAR
		{
			get
			{
				return Graphic.ScaleBy(this.Scaling, 48);
			}
		}

		int IMAGE_SIZE_LIST
		{
			get
			{
				return Graphic.ScaleBy(this.Scaling, 16);
			}
		}

		public int MAX_BAR_HEIGHT
		{
			get
			{
				return Graphic.ScaleBy(this.Scaling, 130);
			}
		}

		public float DEFAULT_BAR_HEIGHT
		{
			get
			{
				return (float)Graphic.ScaleBy(this.Scaling, 74);
			}
		}

		public float DEFAULT_LIST_HEIGHT
		{
			get
			{
				return (float)Graphic.ScaleBy(this.Scaling, 22);
			}
		}

		int XPOS_TEXTS
		{
			get
			{
				return Graphic.ScaleBy(this.Scaling, 60);
			}
		}

		int YPOS_PATH
		{
			get
			{
				return Graphic.ScaleBy(this.Scaling, 28);
			}
		}

		int YPOS_DESCRIPTION
		{
			get
			{
				return Graphic.ScaleBy(this.Scaling, 50);
			}
		}

		int MARGIN_BAR
		{
			get
			{
				return Graphic.ScaleBy(this.Scaling, 2);
			}
		}

		int PADDING_BAR
		{
			get
			{
				return Graphic.ScaleBy(this.Scaling, 8);
			}
		}

		int PADDING_LIST
		{
			get
			{
				return Graphic.ScaleBy(this.Scaling, 3);
			}
		}

		public TableTabItem(QTabItem tab)
		{
			this.IDL = tab.CurrentIDL;
			this.tab = tab;
			this.path = tab.CurrentPath;
			if (PathString.IsNamespace(this.path))
			{
				using (ShellItem shellItem = new ShellItem(tab.CurrentIDL, true))
				{
					this.path = shellItem.DisplayName;
				}
			}
			base.Name = tab.Text;
			if (!string.IsNullOrEmpty(tab.Comment))
			{
				base.Name = base.Name + " " + (Config.Bool(Scts.TabAutoSuffix) ? "@ " : ": ") + tab.Comment;
			}
			this.pathData = new PathData(null, null, tab.CurrentIDL, null);
			if (this.path != null && PathString.IsNetwork(this.path))
			{
				this.pathData.Resolved = true;
			}
			this.Intialize();
		}

		public TableTabItem(byte[] idl)
		{
			this.IDL = idl;
			using (ShellItem shellItem = new ShellItem(this.IDL, false))
			{
				base.Name = shellItem.DisplayName;
				if (shellItem.HasPath)
				{
					this.path = shellItem.Path;
					if (PathString.IsNamespace(this.path))
					{
						this.path = base.Name;
					}
				}
				else
				{
					this.path = string.Empty;
				}
			}
			this.pathData = new PathData(null, null, this.IDL, null);
			if (PathString.IsNetwork(this.path))
			{
				this.pathData.Resolved = true;
			}
			this.Intialize();
		}

		float Scaling
		{
			get
			{
				TableLayoutPanelEx ownerPanel = this.OwnerPanel;
				float? num;
				if (ownerPanel == null)
				{
					num = null;
				}
				else
				{
					DpiAwareForm parentForm = ownerPanel.ParentForm;
					num = ((parentForm != null) ? new int?(parentForm.Dpi) : null);
				}
				return (num ?? ((float)DpiManager.DefaultDpi)) / 96f;
			}
		}

		float RelativeScaling
		{
			get
			{
				TableLayoutPanelEx ownerPanel = this.OwnerPanel;
				float? num;
				if (ownerPanel == null)
				{
					num = null;
				}
				else
				{
					DpiAwareForm parentForm = ownerPanel.ParentForm;
					num = ((parentForm != null) ? new int?(parentForm.Dpi) : null);
				}
				return (num ?? ((float)DpiManager.DefaultDpi)) / (float)DpiManager.DefaultDpi;
			}
		}

		int Dpi
		{
			get
			{
				TableLayoutPanelEx ownerPanel = this.OwnerPanel;
				int? num;
				if (ownerPanel == null)
				{
					num = null;
				}
				else
				{
					DpiAwareForm parentForm = ownerPanel.ParentForm;
					num = ((parentForm != null) ? new int?(parentForm.Dpi) : null);
				}
				int? num2 = num;
				if (num2 == null)
				{
					return DpiManager.DefaultDpi;
				}
				return num2.GetValueOrDefault();
			}
		}

		void Intialize()
		{
			base.Margin = new Padding(this.MARGIN_BAR);
			base.Dock = DockStyle.Fill;
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		}

		public float Measure()
		{
			TableLayoutPanelEx ownerPanel = this.OwnerPanel;
			if (ownerPanel == null || ownerPanel.ViewMode == TableLayoutPanelEx.TableViewMode.Bar)
			{
				Size size = Size.Empty;
				if (!string.IsNullOrEmpty(this.pathData.strInfo))
				{
					using (Graphics graphics = base.CreateGraphics())
					{
						size = TextRenderer.MeasureText(graphics, this.pathData.strInfo, this.Font, new Size(Math.Max(base.Width - (this.XPOS_TEXTS + this.PADDING_BAR), Graphic.ScaleBy(this.Scaling, 64)), 0), TextFormatFlags.EndEllipsis | TextFormatFlags.ExpandTabs | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak);
					}
				}
				return (float)(this.YPOS_DESCRIPTION + this.PADDING_BAR + size.Height + base.Margin.Vertical);
			}
			return (float)(base.Height + base.Margin.Vertical);
		}

		public QTabItem Tab
		{
			get
			{
				return this.tab;
			}
		}

		public byte[] IDL { get; set; }

		internal bool SelectedInternal
		{
			get
			{
				return this.fSelected;
			}
			set
			{
				if (this.fSelected ^ value)
				{
					this.fSelected = value;
					base.Invalidate();
				}
			}
		}

		public bool Selected
		{
			get
			{
				return this.fSelected;
			}
			set
			{
				if (value)
				{
					if (this.OwnerPanel != null)
					{
						this.OwnerPanel.OnItemSelected(this);
						return;
					}
				}
				else if (this.OwnerPanel != null)
				{
					this.OwnerPanel.OnItemDeselected(this);
				}
			}
		}

		public string Path
		{
			get
			{
				return this.path;
			}
		}

		public bool Disabled { get; set; }

		public int Index
		{
			get
			{
				TableLayoutPanelEx ownerPanel = this.OwnerPanel;
				if (ownerPanel != null)
				{
					return ownerPanel.Controls.IndexOf(this);
				}
				return -1;
			}
		}

		Bitmap CreateFolderImage()
		{
			TableLayoutPanelEx ownerPanel = this.OwnerPanel;
			if (ownerPanel == null || ownerPanel.ViewMode == TableLayoutPanelEx.TableViewMode.Bar)
			{
				if (this.bmpExtraLarge == null && !this.fExtraLargeImageTrial)
				{
					this.bmpExtraLarge = Graphic.GetImage(null, this.IDL, SHIL.EXTRALARGE);
					this.fExtraLargeImageTrial = true;
				}
				return this.bmpExtraLarge;
			}
			if (this.bmpSmall == null && !this.fSmallImageTrial)
			{
				this.bmpSmall = Graphic.GetImage(null, this.IDL, SHIL.SMALL);
				this.fSmallImageTrial = true;
			}
			return this.bmpSmall;
		}

		TableLayoutPanelEx OwnerPanel
		{
			get
			{
				return base.Parent as TableLayoutPanelEx;
			}
		}

		TableLayoutPanelEx.TableViewMode OwnerViewMode
		{
			get
			{
				TableLayoutPanelEx ownerPanel = this.OwnerPanel;
				if (ownerPanel == null)
				{
					return TableLayoutPanelEx.TableViewMode.Bar;
				}
				return ownerPanel.ViewMode;
			}
		}

		Rectangle ImageBounds
		{
			get
			{
				if (this.OwnerViewMode == TableLayoutPanelEx.TableViewMode.Bar)
				{
					return new Rectangle(this.PADDING_BAR, this.PADDING_BAR, this.IMAGE_SIZE_BAR, this.IMAGE_SIZE_BAR);
				}
				return new Rectangle(this.PADDING_LIST + this.PADDING_LIST, this.PADDING_LIST, this.IMAGE_SIZE_LIST, this.IMAGE_SIZE_LIST);
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Rectangle rectangle = new Rectangle(0, 0, base.Width, base.Height);
			if (this.Selected)
			{
				Graphic.DrawImageWithSizingMargin(this.imageCache[this.Disabled ? BmpCacheKey.MenuSelectionWin7Disabled : BmpCacheKey.MenuSelectionWin7Hot], e.Graphics, Graphic.ScaleBy(this.Scaling, new Padding(3)), rectangle);
			}
			else if (this.fMouseEntered)
			{
				Graphic.DrawImageWithSizingMargin(this.imageCache[BmpCacheKey.MenuSelectionWin7Disabled], e.Graphics, Graphic.ScaleBy(this.Scaling, new Padding(3)), rectangle);
			}
			else
			{
				e.Graphics.FillRectangle(SystemBrushes.Window, rectangle);
			}
			if (this.Focused && this.OwnerPanel.KeyOperation)
			{
				using (Bitmap focusRectangle = Resources_Image.focusRectangle7)
				{
					Graphic.DrawImageWithSizingMargin(focusRectangle, e.Graphics, new Padding(3), rectangle);
				}
			}
			Bitmap bitmap = this.CreateFolderImage();
			if (bitmap != null)
			{
				if (this.Disabled)
				{
					using (Image image = ToolStripRenderer.CreateDisabledImage(bitmap))
					{
						e.Graphics.DrawImage(image, this.ImageBounds, new Rectangle(Point.Empty, bitmap.Size), GraphicsUnit.Pixel);
						goto IL_13C;
					}
				}
				e.Graphics.DrawImage(bitmap, this.ImageBounds, new Rectangle(Point.Empty, bitmap.Size), GraphicsUnit.Pixel);
			}
			IL_13C:
			if (this.OwnerViewMode == TableLayoutPanelEx.TableViewMode.Bar)
			{
				this.DrawTextOnBar(e);
				return;
			}
			this.DrawTextOnList(e);
		}

		void DrawTextOnList(PaintEventArgs e)
		{
			TextFormatFlags flags = TextFormatFlags.EndEllipsis | TextFormatFlags.ExpandTabs | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.TextBoxControl | TextFormatFlags.VerticalCenter;
			int num = this.PADDING_LIST + this.PADDING_LIST + this.IMAGE_SIZE_LIST + this.PADDING_LIST;
			Size size;
			using (Font font = new Font(this.Font, FontStyle.Bold))
			{
				size = TextRenderer.MeasureText(e.Graphics, base.Name, font, new Size(base.Width - num, 0), flags);
				TextRenderer.DrawText(e.Graphics, base.Name, font, new Rectangle(num, 0, size.Width, (int)this.DEFAULT_LIST_HEIGHT), this.Disabled ? SystemColors.GrayText : SystemColors.WindowText, flags);
			}
			if (!string.IsNullOrEmpty(this.path))
			{
				TextRenderer.DrawText(e.Graphics, this.path, this.Font, new Rectangle(num + size.Width + this.PADDING_LIST, 0, base.Width - (num + size.Width + this.PADDING_LIST), (int)this.DEFAULT_LIST_HEIGHT), this.Disabled ? SystemColors.GrayText : SystemColors.HotTrack, flags);
			}
		}

		void DrawTextOnBar(PaintEventArgs e)
		{
			TextFormatFlags flags = TextFormatFlags.EndEllipsis | TextFormatFlags.ExpandTabs | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak;
			Size size;
			using (Font font = new Font(this.Font, FontStyle.Bold))
			{
				size = TextRenderer.MeasureText(e.Graphics, base.Name, font, new Size(base.Width - this.XPOS_TEXTS, 0), flags);
				TextRenderer.DrawText(e.Graphics, base.Name, font, new Rectangle(new Point(this.XPOS_TEXTS, 8), size), this.Disabled ? SystemColors.GrayText : SystemColors.WindowText, flags);
			}
			if (!string.IsNullOrEmpty(this.path))
			{
				flags = (TextFormatFlags.ExpandTabs | TextFormatFlags.NoPrefix | TextFormatFlags.PathEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak);
				TextRenderer.DrawText(e.Graphics, this.path, this.Font, new Rectangle(this.XPOS_TEXTS + this.PADDING_BAR, this.YPOS_PATH, base.Width - this.XPOS_TEXTS - this.PADDING_BAR, size.Height), this.Disabled ? SystemColors.GrayText : SystemColors.HotTrack, flags);
			}
			if (this.pathData.Resolved)
			{
				flags = (TextFormatFlags.EndEllipsis | TextFormatFlags.ExpandTabs | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak);
				Size size2 = TextRenderer.MeasureText(e.Graphics, this.pathData.strInfo, this.Font, new Size(Math.Max(base.Width - (this.XPOS_TEXTS + this.PADDING_BAR), Graphic.ScaleBy(this.Scaling, 64)), Graphic.ScaleBy(this.Scaling, this.Selected ? 69 : 19)), flags);
				using (Font font2 = new Font(this.Font.FontFamily, Graphic.GetSmallerFontSize(9f * this.RelativeScaling, this.Dpi, 1)))
				{
					TextRenderer.DrawText(e.Graphics, this.pathData.strInfo, font2, new Rectangle(new Point(this.XPOS_TEXTS + this.PADDING_BAR, this.YPOS_DESCRIPTION), size2), SystemColors.GrayText, flags);
					return;
				}
			}
			if (!this.pathData.Resolving)
			{
				QConcurrent.GetSlowTip(this.pathData, this);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (this.bmpExtraLarge != null)
			{
				this.bmpExtraLarge.Dispose();
				this.bmpExtraLarge = null;
			}
			if (this.bmpSmall != null)
			{
				this.bmpSmall.Dispose();
				this.bmpSmall = null;
			}
			if (this.imageCache != null)
			{
				this.imageCache.Dispose();
				this.imageCache = null;
			}
			base.Dispose(disposing);
		}

		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.fMouseEntered = true;
			base.Invalidate();
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.fMouseEntered = false;
			base.Invalidate();
		}

		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			this.Refresh();
		}

		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			this.Refresh();
		}

		public override void Refresh()
		{
			if (this.pathData.Resolved)
			{
				((TableLayoutPanelEx)base.Parent).RefreshRow(this);
			}
			base.Refresh();
		}

		Bitmap bmpExtraLarge;

		Bitmap bmpSmall;

		bool fExtraLargeImageTrial;

		bool fSmallImageTrial;

		string path;

		QTabItem tab;

		PathData pathData;

		bool fSelected;

		bool fMouseEntered;

		ResourceCache<BmpCacheKey, Bitmap> imageCache = new ResourceCache<BmpCacheKey, Bitmap>(new Func<BmpCacheKey, Bitmap>(KeyResourceConverters.ToBitmap), true);
	}
}
