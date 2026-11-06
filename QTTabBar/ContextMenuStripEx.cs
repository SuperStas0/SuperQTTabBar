using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ContextMenuStripEx : ContextMenuStrip, IToolStripWithRenderingOptions, IObjectWithDpi
	{
		public ContextMenuStripEx(IContainer container)
		{
			if (container != null)
			{
				container.Add(this);
			}
			base.ShowImageMargin = true;
			base.ShowCheckMargin = false;
			this.UsePrefix = true;
			if (!base.DesignMode)
			{
				base.Renderer = RendererProvider.Renderer;
				RendererProvider.RendererChanged += this.RendererProvider_RendererChanged;
			}
			if (QEnvironment.RightToLeft)
			{
				this.RightToLeft = RightToLeft.Yes;
				this.rtlToolTipHelper = new ToolStripToolTipHelper(this);
				this.ShowItemToolTipsEx = true;
			}
			base.ImageScalingSize = Graphic.GetSmallIconSize(this.Scaling);
			this.Font = Graphic.CreateMenuFont();
		}

		public static ContextMenuStripEx Create(IContainer container, IEnumerable<ToolStripItem> items = null)
		{
			ContextMenuStripEx contextMenuStripEx = new ContextMenuStripEx(container);
			if (items != null)
			{
				contextMenuStripEx.AddRange(items);
			}
			return contextMenuStripEx;
		}

		public bool ByKey
		{
			get
			{
				return this.fShownByKey;
			}
			set
			{
				this.fShownByKey = value;
			}
		}

		public byte Alpha
		{
			get
			{
				return this.alpha;
			}
			set
			{
				if (this.alpha != value)
				{
					this.SetTransparency(value);
				}
			}
		}

		public bool ShowItemToolTipsEx
		{
			get
			{
				if (this.RightToLeft == RightToLeft.Yes)
				{
					return this.fShowItemToolTIps;
				}
				return base.ShowItemToolTips;
			}
			set
			{
				if (this.RightToLeft == RightToLeft.Yes)
				{
					this.fShowItemToolTIps = value;
					base.ShowItemToolTips = false;
					return;
				}
				base.ShowItemToolTips = value;
			}
		}

		public bool OnlyDummyItem
		{
			get
			{
				return this.Items.Count == 1 && this.Items[0].Tag == MenuUtility.DummyObject;
			}
		}

		public void ClearIfOnlyDummy()
		{
			if (this.OnlyDummyItem)
			{
				this.Items[0].Dispose();
			}
		}

		public ContextMenuStripEx ParentDropDown
		{
			get
			{
				ToolStripItem ownerItem = base.OwnerItem;
				return ((ownerItem != null) ? ownerItem.Owner : null) as ContextMenuStripEx;
			}
		}

		void RendererProvider_RendererChanged(object sender, EventArgs e)
		{
			if (base.IsHandleCreated && !base.IsDisposed && !base.Disposing)
			{
				base.BeginInvoke(new Action(delegate()
				{
					this.UpdateRenderer();
				}));
				return;
			}
			this.fRendererChangePending = true;
		}

		void UpdateRenderer()
		{
			base.Renderer = RendererProvider.Renderer;
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			if (this.fRendererChangePending)
			{
				this.fRendererChangePending = false;
				this.UpdateRenderer();
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (this.rtlToolTipHelper != null)
			{
				this.rtlToolTipHelper.Dispose();
				this.rtlToolTipHelper = null;
			}
			if (!base.DesignMode)
			{
				RendererProvider.RendererChanged -= this.RendererProvider_RendererChanged;
			}
			base.Dispose(disposing);
			base.ImageList = null;
		}

		protected override void OnOpening(CancelEventArgs e)
		{
			if (base.OwnerItem != null && !base.OwnerItem.Enabled)
			{
				e.Cancel = true;
				return;
			}
			ContextMenuStripEx parentDropDown = this.ParentDropDown;
			if (parentDropDown != null)
			{
				if (parentDropDown.alpha != this.alpha)
				{
					this.SetTransparency(parentDropDown.alpha);
				}
				this.SetAwareDpi(parentDropDown.Dpi);
			}
			else
			{
				this.SetAwareDpi(DpiManager.GetDpiFromPoint(base.Bounds.Location));
			}
			base.OnOpening(e);
		}

		protected override void OnOpened(EventArgs e)
		{
			base.OnOpened(e);
			if (this.fDpiChanged)
			{
				this.fDpiChanged = false;
				this.Refresh();
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			IDpiAwareObject dpiAwareObject = base.Renderer as IDpiAwareObject;
			if (dpiAwareObject != null)
			{
				dpiAwareObject.NotifyDpiChanged(this.Dpi, this.Dpi);
			}
			base.OnPaint(e);
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			IDpiAwareObject dpiAwareObject = base.Renderer as IDpiAwareObject;
			if (dpiAwareObject != null)
			{
				dpiAwareObject.NotifyDpiChanged(this.Dpi, this.Dpi);
			}
			base.OnPaintBackground(e);
		}

		protected override void OnMouseUp(MouseEventArgs mea)
		{
			if (this.fNoRightClick && mea.Button == MouseButtons.Right)
			{
				return;
			}
			base.OnMouseUp(mea);
		}

		protected override void OnMouseMove(MouseEventArgs mea)
		{
			if (this.RightToLeft == RightToLeft.Yes && this.fShowItemToolTIps && this.rtlToolTipHelper != null)
			{
				this.rtlToolTipHelper.OnMouseMove(mea.Location);
			}
			base.OnMouseMove(mea);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			if (this.RightToLeft == RightToLeft.Yes && this.fShowItemToolTIps && this.rtlToolTipHelper != null)
			{
				this.rtlToolTipHelper.OnMouseLeave();
			}
			base.OnMouseLeave(e);
		}

		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			if ((specified & BoundsSpecified.X) != BoundsSpecified.None && base.OwnerItem == null)
			{
				Rectangle dropDownBounds = ReflectionUtil.GetDropDownBounds(this, x, y, width, height);
				Point point = this.IsRefPointNull() ? new Point(x, y) : this.pntReference;
				Screen screen = Screen.FromPoint(point);
				if (screen.Bounds != Screen.FromPoint(dropDownBounds.Location).Bounds)
				{
					base.SetBoundsCore(screen.WorkingArea.Right - base.Width - (screen.WorkingArea.Width - point.X), y, width, height, specified);
					return;
				}
				if (QEnvironment.RightToLeft && base.SourceControl == null)
				{
					base.SetBoundsCore(x - width, y, width, height, specified);
					return;
				}
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		protected unsafe override void WndProc(ref Message m)
		{
			if (m.Msg == 78 && this.rtlToolTipHelper != null)
			{
				NMHDR* ptr = (NMHDR*)((void*)m.LParam);
				if (ptr->code == -521)
				{
					base.WndProc(ref m);
					this.rtlToolTipHelper.OnShowNotified(*ptr);
					m.Result = (IntPtr)1;
					return;
				}
			}
			base.WndProc(ref m);
		}

		bool IsRefPointNull()
		{
			return this.pntReference == new Point(int.MinValue, int.MinValue);
		}

		void SetTransparency(byte alpha)
		{
			if (alpha < 255)
			{
				if (524288 != (int)PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(base.Handle, GWL.EXSTYLE), 524288U))
				{
					PInvoke.SetWindowLongPtr(base.Handle, GWL.EXSTYLE, PInvoke.Ptr_OP_OR(PInvoke.GetWindowLongPtr(base.Handle, GWL.EXSTYLE), 524288U));
				}
				PInvoke.SetLayeredWindowAttributes(base.Handle, 0, alpha, 2);
			}
			else
			{
				PInvoke.SetWindowLongPtr(base.Handle, GWL.EXSTYLE, PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(base.Handle, GWL.EXSTYLE), 4294443007U));
			}
			this.alpha = alpha;
		}

		protected override bool ProcessMnemonic(char charCode)
		{
			foreach (ToolStripTextBoxLabel toolStripTextBoxLabel in this.Items.OfType<ToolStripTextBoxLabel>())
			{
				if (toolStripTextBoxLabel.IsMnemonic(charCode))
				{
					toolStripTextBoxLabel.Focus();
					toolStripTextBoxLabel.Select();
					return true;
				}
			}
			return base.ProcessMnemonic(charCode);
		}

		public override ToolStripItem GetNextItem(ToolStripItem start, ArrowDirection direction)
		{
			int i = 0;
			while (i < this.DisplayedItems.Count)
			{
				if (this.DisplayedItems[i] == start)
				{
					ToolStripItem toolStripItem = null;
					if (direction == ArrowDirection.Down)
					{
						if (i + 1 < this.DisplayedItems.Count)
						{
							if (this.DisplayedItems[i + 1] is ToolStripSeparator && i + 2 < this.DisplayedItems.Count)
							{
								toolStripItem = (this.DisplayedItems[i + 2] as ToolStripTextBoxLabel);
							}
							else
							{
								toolStripItem = (this.DisplayedItems[i + 1] as ToolStripTextBoxLabel);
							}
						}
					}
					else if (direction == ArrowDirection.Up && -1 < i - 1)
					{
						if (this.DisplayedItems[i - 1] is ToolStripSeparator && -1 < i - 2)
						{
							toolStripItem = (this.DisplayedItems[i - 2] as ToolStripTextBoxLabel);
						}
						else
						{
							toolStripItem = (this.DisplayedItems[i - 1] as ToolStripTextBoxLabel);
						}
					}
					if (toolStripItem != null && toolStripItem.Enabled)
					{
						return toolStripItem;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			return base.GetNextItem(start, direction);
		}

		public void DisposeAllItems()
		{
			while (this.Items.Count > 0)
			{
				this.Items[0].Dispose();
			}
		}

		public void AddRange(IEnumerable<ToolStripItem> items)
		{
			float num = base.IsHandleCreated ? DpiManager.GetScalingForWindow(base.Handle) : DpiManager.SystemScaling;
			if (num > 1f)
			{
				foreach (ToolStripItem toolStripItem in items)
				{
					if (toolStripItem is QMenuItem || (toolStripItem.Image == null && string.IsNullOrEmpty(toolStripItem.ImageKey)))
					{
						toolStripItem.Image = Graphic.SelectValueByScaling<Bitmap>(num, Resources_Image.dummy16, Resources_Image.dummy24, Resources_Image.dummy24);
						break;
					}
				}
			}
			this.Items.AddRange(items.ToArray<ToolStripItem>());
		}

		void SetAwareDpi(int dpi)
		{
			this.fDpiChanged = (dpi != this.Dpi);
			this.Dpi = dpi;
			if (this.fDpiChanged)
			{
				using (Font font = Graphic.CreateMenuFont() ?? SystemFonts.MenuFont)
				{
					base.Font = new Font(font.FontFamily, Graphic.GetFontPixelSize(font.SizeInPoints, this.Scaling), GraphicsUnit.Pixel);
				}
				base.ImageScalingSize = Graphic.GetSmallIconSize(this.Scaling);
			}
		}

		public bool UsePrefix { get; set; }

		public bool ExpandTabs { get; set; }

		public int Dpi { get; set; } = 96;

		public float Scaling
		{
			get
			{
				return (float)this.Dpi / 96f;
			}
		}

		bool fShownByKey;

		bool fNoRightClick = true;

		Point pntReference = new Point(int.MinValue, int.MinValue);

		byte alpha = byte.MaxValue;

		ToolStripToolTipHelper rtlToolTipHelper;

		bool fShowItemToolTIps;

		bool fRendererChangePending;

		bool fDpiChanged;
	}
}
