using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	class DropDownMenuBase : ToolStripDropDownMenu, IToolStripWithRenderingOptions, IObjectWithDpi
	{
		public DropDownMenuBase(IContainer container)
		{
			if (container != null)
			{
				container.Add(this);
			}
			base.Renderer = RendererProvider.Renderer;
			RendererProvider.RendererChanged += this.RendererProvider_RendererChanged;
			if (QEnvironment.RightToLeft)
			{
				this.RightToLeft = RightToLeft.Yes;
				this.rtlToolTipHelper = new ToolStripToolTipHelper(this);
				this.ShowItemToolTipsEx = true;
			}
			base.ImageScalingSize = Graphic.GetSmallIconSize(this.Scaling);
			this.Font = Graphic.CreateMenuFont();
			if (DpiManager.PerMonitorDpiIsSupported)
			{
				this.Dpi = 0;
			}
		}

		public DropDownMenuBase(IContainer container, bool fRespondModKeys, bool fEnableShiftKey) : this(container)
		{
			this.fRespondModKeys = fRespondModKeys;
			this.fRespondShftKey = fEnableShiftKey;
			this.keyModifierMask = (this.fRespondModKeys ? (this.fRespondShftKey ? (Keys.Shift | Keys.Control) : Keys.Control) : Keys.None);
		}

		public DropDownMenuBase(IContainer container, bool fRespondModKeys, bool fEnableShiftKey, bool fChangeImageSelected) : this(container, fRespondModKeys, fEnableShiftKey)
		{
			this.fChangeImageSelected = fChangeImageSelected;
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
			RendererProvider.RendererChanged -= this.RendererProvider_RendererChanged;
			Region region = base.Region;
			if (region != null)
			{
				region.Dispose();
				base.Region = null;
			}
			base.Dispose(disposing);
			base.ImageList = null;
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
			if (!this.fRespondModKeys)
			{
				base.WndProc(ref m);
				return;
			}
			int msg = m.Msg;
			if (msg <= 257)
			{
				Keys keys;
				if (msg != 256)
				{
					if (msg != 257)
					{
						goto IL_2B9;
					}
				}
				else
				{
					if (((int)((long)m.LParam) & 1073741824) != 0)
					{
						goto IL_2B9;
					}
					keys = (Keys)((long)m.WParam);
					if (keys == Keys.ShiftKey || keys == Keys.ControlKey)
					{
						DropDownMenuBase ancestorMouseOn = this.GetAncestorMouseOn(Control.MousePosition);
						if (ancestorMouseOn != null)
						{
							ancestorMouseOn.NotifyRenderer(true);
							this.NotifyRenderer(false);
							goto IL_2B9;
						}
						this.NotifyRenderer(true);
						goto IL_2B9;
					}
					else
					{
						if (keys != Keys.Return || ((!this.fRespondShftKey || Control.ModifierKeys != Keys.Shift) && Control.ModifierKeys != Keys.Control))
						{
							goto IL_2B9;
						}
						using (IEnumerator enumerator = this.Items.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								ToolStripItem toolStripItem = (ToolStripItem)obj;
								if (toolStripItem.Selected)
								{
									if (toolStripItem.Enabled)
									{
										this.OnItemClicked(new ToolStripItemClickedEventArgs(toolStripItem));
										break;
									}
									break;
								}
							}
							goto IL_2B9;
						}
					}
				}
				keys = (Keys)((long)m.WParam);
				if (keys == Keys.ShiftKey || keys == Keys.ControlKey)
				{
					DropDownMenuBase ancestorMouseOn2 = this.GetAncestorMouseOn(Control.MousePosition);
					if (ancestorMouseOn2 != null)
					{
						ancestorMouseOn2.NotifyRenderer(true);
						this.NotifyRenderer(false);
					}
					else
					{
						this.NotifyRenderer(true);
					}
				}
			}
			else if (msg != 512)
			{
				if (msg == 675)
				{
					this.tsiPreviousHoverItem = null;
					this.NotifyRenderer(false);
					DropDownMenuBase dropDownMenuBase = Control.FromHandle(PInvoke.WindowFromPoint(Control.MousePosition)) as DropDownMenuBase;
					if (dropDownMenuBase != null)
					{
						dropDownMenuBase.NotifyRenderer(true);
					}
				}
			}
			else
			{
				if (m.WParam == this.wParamPreviousMouseMove && m.LParam == this.lParamPreviousMouseMove)
				{
					return;
				}
				this.wParamPreviousMouseMove = m.WParam;
				this.lParamPreviousMouseMove = m.LParam;
				Keys keys = (Keys)((long)m.WParam);
				if ((this.fRespondShftKey && (keys & Keys.ShiftKey) == Keys.ShiftKey) || (keys & Keys.ControlKey) == Keys.ControlKey || this.fChangeImageSelected)
				{
					ToolStripItem itemAt = base.GetItemAt(new Point(MCR.GET_X_LPARAM(m.LParam), MCR.GET_Y_LPARAM(m.LParam)));
					if (itemAt != null && itemAt != this.tsiPreviousHoverItem)
					{
						this.tsiPreviousHoverItem = itemAt;
						this.NotifyRenderer(true);
					}
				}
			}
			IL_2B9:
			base.WndProc(ref m);
		}

		protected override void OnOpening(CancelEventArgs e)
		{
			DropDownMenuBase parentDropDown = this.ParentDropDown;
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

		protected override void OnClosed(ToolStripDropDownClosedEventArgs e)
		{
			this.tsiPreviousHoverItem = null;
			this.pntReference = new Point(int.MinValue, int.MinValue);
			base.OnClosed(e);
		}

		protected override void OnItemClicked(ToolStripItemClickedEventArgs e)
		{
			if (e.ClickedItem.ImageKey == "current")
			{
				Keys modifierKeys = Control.ModifierKeys;
				if (modifierKeys != Keys.Control && modifierKeys != Keys.Shift)
				{
					return;
				}
			}
			base.OnItemClicked(e);
		}

		public override bool PreProcessMessage(ref Message msg)
		{
			if (msg.Msg == 256)
			{
				Keys keys = (Keys)((long)msg.WParam);
				if (keys <= Keys.Down)
				{
					if (keys <= Keys.Escape)
					{
						if (keys != Keys.Tab)
						{
							if (keys != Keys.Escape)
							{
								goto IL_124;
							}
							if (base.OwnerItem == null || !(base.OwnerItem is ToolStripMenuItem))
							{
								if (this.CanCloseNowByEsc)
								{
									base.Close(ToolStripDropDownCloseReason.Keyboard);
								}
								base.PreProcessMessage(ref msg);
								return true;
							}
							goto IL_124;
						}
					}
					else if (keys != Keys.Up && keys != Keys.Down)
					{
						goto IL_124;
					}
					Keys modifierKeys = Control.ModifierKeys;
					bool flag = (modifierKeys & Keys.Shift) == Keys.Shift;
					bool flag2 = (modifierKeys & Keys.Control) == Keys.Control;
					if ((keys != Keys.Tab || !flag2) && ((this.fRespondShftKey && flag) || flag2 || this.fChangeImageSelected))
					{
						bool result = base.PreProcessMessage(ref msg);
						base.Invalidate();
						return result;
					}
				}
				else
				{
					if (keys <= Keys.C)
					{
						if (keys != Keys.Delete)
						{
							if (keys != Keys.C)
							{
								goto IL_124;
							}
							goto IL_B3;
						}
					}
					else
					{
						if (keys == Keys.V || keys == Keys.X)
						{
							goto IL_B3;
						}
						if (keys - Keys.F1 > 1)
						{
							goto IL_124;
						}
					}
					base.PreProcessMessage(ref msg);
					return true;
					IL_B3:
					if (Control.ModifierKeys.HasFlag(Keys.Control))
					{
						base.PreProcessMessage(ref msg);
						return true;
					}
				}
			}
			IL_124:
			return base.PreProcessMessage(ref msg);
		}

		protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
		{
			if (RendererProvider.VerticalPaddingRequired)
			{
				y -= this.DefaultPadding.Top;
			}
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
				if (QEnvironment.RightToLeft)
				{
					base.SetBoundsCore(x - width, y, width, height, specified);
					return;
				}
			}
			base.SetBoundsCore(x, y, width, height, specified);
		}

		protected override void SetVisibleCore(bool visible)
		{
			try
			{
				if (!base.IsDisposed && !base.Disposing)
				{
					base.SetVisibleCore(visible);
				}
			}
			catch (Exception)
			{
			}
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

		protected override void OnSizeChanged(EventArgs e)
		{
			base.OnSizeChanged(e);
			if (RendererProvider.Mode == MenuRenderingMode.Windows11)
			{
				this.RoundCorner();
			}
		}

		protected override Padding DefaultPadding
		{
			get
			{
				Padding defaultPadding = base.DefaultPadding;
				if (RendererProvider.VerticalPaddingRequired)
				{
					defaultPadding.Top += 6;
					defaultPadding.Bottom += 6;
				}
				return defaultPadding;
			}
		}

		public Padding DefaultPaddingPublic
		{
			get
			{
				return this.DefaultPadding;
			}
		}

		public DropDownMenuBase ParentDropDown
		{
			get
			{
				ToolStripItem ownerItem = base.OwnerItem;
				return ((ownerItem != null) ? ownerItem.Owner : null) as DropDownMenuBase;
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

		protected virtual bool CanCloseNowByEsc
		{
			get
			{
				return true;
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

		void RendererProvider_RendererChanged(object sender, EventArgs e)
		{
			if (base.IsHandleCreated)
			{
				if (!base.IsDisposed && !base.Disposing)
				{
					base.BeginInvoke(new Action(delegate()
					{
						this.UpdateRenderer();
					}));
					return;
				}
			}
			else
			{
				this.fRendererChangePending = true;
			}
		}

		void UpdateRenderer()
		{
			base.Renderer = RendererProvider.Renderer;
			if (RendererProvider.Mode != MenuRenderingMode.Windows11)
			{
				base.Region = null;
			}
		}

		void NotifyRenderer(bool fTarget)
		{
			if (this.fRespondModKeys)
			{
				IOverlayImageRenderer overlayImageRenderer = base.Renderer as IOverlayImageRenderer;
				if (overlayImageRenderer != null)
				{
					overlayImageRenderer.NotifyOnPaint(Control.ModifierKeys & this.keyModifierMask, fTarget ? this : null);
				}
				this.Refresh();
			}
		}

		DropDownMenuBase GetAncestorMouseOn(Point pnt)
		{
			ToolStripItem ownerItem = base.OwnerItem;
			if (ownerItem != null)
			{
				DropDownMenuBase dropDownMenuBase = ownerItem.Owner as DropDownMenuBase;
				if (dropDownMenuBase != null)
				{
					if (dropDownMenuBase.Visible && dropDownMenuBase.Bounds.Contains(pnt))
					{
						return dropDownMenuBase;
					}
					return dropDownMenuBase.GetAncestorMouseOn(pnt);
				}
			}
			return null;
		}

		void RoundCorner()
		{
			using (SafeGDIHandle safeGDIHandle = new SafeGDIHandle(PInvoke.CreateRoundRectRgn(0, 0, base.Width, base.Height, 14, 14)))
			{
				base.Region = Region.FromHrgn(safeGDIHandle);
			}
		}

		public static bool UpdateToolTip_OnTheEdge(ToolStrip toolStrip, ToolStripItem item)
		{
			AnchorStyles anchorStyles;
			int num;
			if (toolStrip.ShowItemToolTips && DropDownMenuBase.IsCursorOnTheEdgeOfScreen(out anchorStyles, out num))
			{
				try
				{
					ToolStripItem currentlyActiveTooltipItem = ReflectionUtil.GetCurrentlyActiveTooltipItem(toolStrip);
					ToolTip toolTip = ReflectionUtil.ToolStrip_ToolTip(toolStrip);
					if (toolTip != null)
					{
						if (item != currentlyActiveTooltipItem)
						{
							toolTip.Hide(toolStrip);
							toolTip.Active = false;
							ReflectionUtil.SetCurrentlyActiveTooltipItem(toolStrip, item);
							IntPtr cursor = PInvoke.GetCursor();
							if (cursor != IntPtr.Zero)
							{
								Cursor cursor2 = new Cursor(cursor);
								toolTip.Active = true;
								Point position = Cursor.Position;
								position.Y += toolStrip.Cursor.Size.Height - cursor2.HotSpot.Y;
								using (Font statusFont = SystemFonts.StatusFont)
								{
									using (Graphics graphics = toolStrip.CreateGraphics())
									{
										SizeF sizeF = graphics.MeasureString(item.ToolTipText, statusFont);
										if ((float)num < sizeF.Width || anchorStyles == (AnchorStyles.Bottom | AnchorStyles.Right))
										{
											position.X = toolStrip.Bounds.X - (int)sizeF.Width;
										}
										else
										{
											position.X += 32;
										}
									}
								}
								toolTip.Show(item.ToolTipText, toolStrip, toolStrip.PointToClient(position), toolTip.AutoPopDelay);
							}
						}
						return true;
					}
				}
				catch
				{
				}
				return false;
			}
			return false;
		}

		static bool IsCursorOnTheEdgeOfScreen(out AnchorStyles dir, out int marginFar)
		{
			Point mousePosition = Control.MousePosition;
			Rectangle workingArea = Screen.FromPoint(mousePosition).WorkingArea;
			dir = AnchorStyles.None;
			marginFar = workingArea.Right - mousePosition.X;
			if (marginFar < 128)
			{
				dir |= AnchorStyles.Right;
			}
			if (workingArea.Bottom - mousePosition.Y < 128)
			{
				dir |= AnchorStyles.Bottom;
			}
			return dir > AnchorStyles.None;
		}

		public Point ReferencePoint
		{
			get
			{
				return this.pntReference;
			}
			set
			{
				this.pntReference = value;
			}
		}

		bool IsRefPointNull()
		{
			return this.pntReference == new Point(int.MinValue, int.MinValue);
		}

		public void SetAwareDpiBeforeShowing(Point pnt)
		{
			if (DpiManager.PerMonitorDpiIsSupported)
			{
				this.SetAwareDpi(DpiManager.GetDpiFromPoint(pnt));
			}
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

		public ToolStripMenuItem GetSelectedItem()
		{
			for (int i = 0; i < this.DisplayedItems.Count; i++)
			{
				if (this.DisplayedItems[i].Selected)
				{
					return this.DisplayedItems[i] as ToolStripMenuItem;
				}
			}
			return null;
		}

		protected void SelectItem(ToolStripItem item)
		{
			ReflectionUtil.ChangeSelection(this, item);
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

		public DropDownMenuBase GetRoot(DropDownMenuBase dropDown = null)
		{
			dropDown = (dropDown ?? this);
			ToolStripItem ownerItem = dropDown.OwnerItem;
			if (ownerItem == null)
			{
				return dropDown;
			}
			DropDownMenuBase dropDownMenuBase = ownerItem.Owner as DropDownMenuBase;
			if (dropDownMenuBase == null)
			{
				return dropDown;
			}
			return this.GetRoot(dropDownMenuBase);
		}

		public void SetActiveFromRoot()
		{
			Stack<ToolStripDropDown> stack = new Stack<ToolStripDropDown>();
			DropDownMenuBase.PushParentDropDown(this, stack);
			while (stack.Count > 0)
			{
				ReflectionUtil.SetActiveToolStrip(stack.Pop());
			}
		}

		static void PushParentDropDown(ToolStripDropDown dropDown, Stack<ToolStripDropDown> stack)
		{
			stack.Push(dropDown);
			if (dropDown.OwnerItem != null && dropDown.OwnerItem.Placement != ToolStripItemPlacement.Overflow)
			{
				ToolStripDropDown toolStripDropDown = dropDown.OwnerItem.Owner as ToolStripDropDown;
				if (toolStripDropDown != null)
				{
					DropDownMenuBase.PushParentDropDown(toolStripDropDown, stack);
				}
			}
		}

		public static bool IsQmiToRespond(QMenuItem qmi)
		{
			return qmi != null && qmi.Genre != MenuGenre.Application && qmi.Genre != MenuGenre.RecentFile && qmi.Target != MenuTarget.File;
		}

		public static bool IsQmiNavigation(QMenuItem qmi)
		{
			return qmi != null && qmi.Genre == MenuGenre.Navigation && qmi.MenuItemArguments != null && (!qmi.MenuItemArguments.IsBack || qmi.MenuItemArguments.Index != 0);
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

		protected bool fRespondModKeys;

		protected bool fRespondShftKey;

		Keys keyModifierMask;

		bool fChangeImageSelected;

		ToolStripItem tsiPreviousHoverItem;

		byte alpha = byte.MaxValue;

		protected Point pntReference = new Point(int.MinValue, int.MinValue);

		IntPtr wParamPreviousMouseMove;

		IntPtr lParamPreviousMouseMove;

		ToolStripToolTipHelper rtlToolTipHelper;

		bool fShowItemToolTIps;

		bool fRendererChangePending;

		bool fDpiChanged;
	}
}
