using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class QTabControl : DpiAwareControl
	{
		int UPDOWN_WIDTH
		{
			get
			{
				return Graphic.ScaleBy(base.Scaling, 36);
			}
		}

		int PLUSBUTTON_WIDTH
		{
			get
			{
				return Graphic.ScaleBy(base.Scaling, 36);
			}
		}

		public event EventHandler<QEventArgs> Deselecting;

		public event EventHandler<QEventArgs> Selecting;

		public event EventHandler SelectedIndexChanged;

		public event ItemDragEventHandler ItemDrag;

		public event EventHandler<QEventArgs> PointedTabChanged;

		public event EventHandler<QEventArgs> RowCountChanged;

		public event EventHandler<QEventArgs> TabCountChanged;

		public event EventHandler<QEventArgs> MultipleTabCountChanged;

		public event EventHandler<QEventArgs> CloseButtonClicked;

		public event EventHandler<QEventArgs> TabIconMouseDown;

		public event EventHandler<QEventArgs> TabRightClick;

		public event EventHandler<QEventArgs> TabBarRightClick;

		public event EventHandler<TabLayoutChnagedEventArgs> TabLayoutChanged;

		public event EventHandler<QEventArgs> TabAdded;

		public event MouseEventHandler PlusButtonClicked;

		public event EventHandler<QEventArgs> PlusButtonTooltipRequired;

		public QTabControl(TabBarBase owner, bool fFireFirstTabEvent = false)
		{
			base.Dpi = ExplorerManager.WindowDpi;
			this.OwnerToolbar = owner;
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			this.fIsRightToLeft = (QEnvironment.RightToLeft ^ Config.Bool(Scts.ReverseRTLTabBar));
			this.components = new Container();
			this.tabCollection = new QTabControl.QTabCollection(this);
			this.BackColor = Color.Transparent;
			this.imageCache = new ResourceCache<QTabControl.TabBmpCacheKey, Bitmap>(new Func<QTabControl.TabBmpCacheKey, Bitmap>(QTabControl.KeyToTabBitmap), true);
			this.fontCache = new ResourceCache<QTabControl.TabFontCacheKey, Font>(new Func<QTabControl.TabFontCacheKey, Font>(this.KeyToFont), true);
			this.imageStripCache = new ResourceCache<ImageStripKey, ImageStrip>(new Func<ImageStripKey, ImageStrip>(KeyResourceConverters.ToImageStrip), true);
			this.stringFormat = StringFormat.GenericTypographic;
			this.stringFormat.FormatFlags |= (StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap);
			this.stringFormat.LineAlignment = StringAlignment.Far;
			this.stringFormat.Trimming = StringTrimming.EllipsisCharacter;
			if (this.fIsRightToLeft)
			{
				this.stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
			}
			this.InitializeColors();
			this.timerSuppressDoubleClick = new System.Windows.Forms.Timer(this.components);
			this.timerSuppressDoubleClick.Interval = SystemInformation.DoubleClickTime + 100;
			this.timerSuppressDoubleClick.Tick += this.timerSuppressDoubleClick_Tick;
			this.trackMouseEvent = default(TRACKMOUSEEVENT);
			this.trackMouseEvent.cbSize = Marshal.SizeOf<TRACKMOUSEEVENT>(this.trackMouseEvent);
			this.fInitialized = fFireFirstTabEvent;
		}

		protected unsafe override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 33)
			{
				if (msg != 32)
				{
					if (msg == 33)
					{
						if (this.fDrawIcon && this.fShowSubFolderMenu)
						{
							int num = (int)((long)m.LParam) >> 16 & 65535;
							if (num != 519)
							{
								int num2;
								QTabItem tabMouseOn = this.GetTabMouseOn(out num2);
								if (tabMouseOn != null)
								{
									if (this.HitTestOnButtons(tabMouseOn, base.PointToClient(Control.MousePosition), false, num2 == this.indexSelected))
									{
										if (this.fSubFolderMenuVisible)
										{
											m.Result = (IntPtr)4;
											if (num2 != this.indexSubFolderMenuShown)
											{
												int tabIndex = 0;
												if (this.Overflow)
												{
													tabIndex = this.scrollWidth;
												}
												this.TabIconMouseDown(this, new QEventArgs(tabMouseOn, tabIndex, num == 516, TabControlAction.Selecting, false));
												if (this.fSubFolderMenuVisible)
												{
													this.indexSubFolderMenuShown = num2;
												}
												else
												{
													this.indexSubFolderMenuShown = -1;
												}
												this.fNowMouseIsOnIcon = true;
												this.indexMouseOnButtons = num2;
												PInvoke.InvalidateRect(base.Handle, IntPtr.Zero, true);
												return;
											}
											this.TabIconMouseDown(this, new QEventArgs(null, -1, false, TabControlAction.Deselected, false));
											return;
										}
										else
										{
											this.fNowMouseIsOnIcon = true;
										}
									}
									else if (this.fSubFolderMenuVisible)
									{
										m.Result = (IntPtr)4;
										this.TabIconMouseDown(this, new QEventArgs(null, -1, false, TabControlAction.Deselected, false));
										return;
									}
								}
							}
						}
					}
				}
				else if (this.fSubFolderMenuVisible || MenuUtility.InMenuLoop || this.fNowTabContextMenuStripShowing)
				{
					int num3 = (int)((long)m.LParam) & 65535;
					int num4 = (int)((long)m.LParam) >> 16 & 65535;
					if (num3 == 1 && num4 == 512)
					{
						int num2;
						QTabItem tabMouseOn = this.GetTabMouseOn(out num2);
						this.InvalidateTabsOnMouseMove(tabMouseOn, num2, base.PointToClient(Control.MousePosition));
						if (!MenuUtility.InMenuLoop)
						{
							this.trackMouseEvent.hwndTrack = base.Handle;
							this.trackMouseEvent.dwFlags = 2;
							PInvoke.TrackMouseEvent(ref this.trackMouseEvent);
						}
						m.Result = (IntPtr)1;
						return;
					}
				}
			}
			else if (msg != 78)
			{
				if (msg == 123)
				{
					Point p = MCR.GET_POINT_LPARAM(m.LParam);
					if (p.X == -1 && p.Y == -1)
					{
						return;
					}
					int num2;
					QTabItem tabMouseOn = this.GetTabMouseOn(out num2);
					if (tabMouseOn == null)
					{
						if (this.TabBarRightClick != null)
						{
							QEventArgs qeventArgs = new QEventArgs(null);
							this.TabBarRightClick(this, qeventArgs);
							if (qeventArgs.Cancel)
							{
								return;
							}
						}
						PInvoke.SendMessage(base.Parent.Handle, 123, m.WParam, m.LParam);
						return;
					}
					if (this.fDrawIcon && this.fShowSubFolderMenu && this.HitTestOnButtons(tabMouseOn, base.PointToClient(p), false, num2 == this.indexSelected))
					{
						return;
					}
					if (this.TabRightClick != null)
					{
						QEventArgs qeventArgs2 = new QEventArgs(tabMouseOn, num2, false, TabControlAction.Selecting, false);
						this.TabRightClick(this, qeventArgs2);
						if (qeventArgs2.Cancel)
						{
							return;
						}
					}
				}
			}
			else if (this.IsRightToLeft)
			{
				NMHDR* ptr = (NMHDR*)((void*)m.LParam);
				if (ptr->code == -521)
				{
					base.WndProc(ref m);
					Rectangle windowRect = PInvoke.GetWindowRect(ptr->hwndFrom);
					Cursor cursor = Cursor.Current;
					if (cursor != null)
					{
						Point location = Cursor.Position;
						location.Y += this.Cursor.Size.Height - cursor.HotSpot.Y;
						location.X -= windowRect.Width;
						location = WindowsFormsUtils.ConstrainToScreenBounds(new Rectangle(location, new Size(1, 1))).Location;
						windowRect.Location = location;
					}
					PInvoke.SetWindowPos(ptr->hwndFrom, W32.HWND_TOPMOST, windowRect.X, windowRect.Y, 0, 0, SWP.NOSIZE | SWP.NOACTIVATE | SWP.NOOWNERZORDER);
					m.Result = (IntPtr)1;
					return;
				}
			}
			base.WndProc(ref m);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			if (this.imageCache != null)
			{
				this.imageCache.Dispose();
				this.imageCache = null;
			}
			if (this.brshActive != null)
			{
				this.brshActive.Dispose();
				this.brshActive = null;
			}
			if (this.brshInactv != null)
			{
				this.brshInactv.Dispose();
				this.brshInactv = null;
			}
			if (this.stringFormat != null)
			{
				this.stringFormat.Dispose();
				this.stringFormat = null;
			}
			if (this.fontCache != null)
			{
				this.fontCache.Dispose();
				this.fontCache = null;
			}
			if (this.imageStripCache != null)
			{
				this.imageStripCache.Dispose();
				this.imageStripCache = null;
			}
			foreach (QTabItem qtabItem in this.tabCollection)
			{
				if (qtabItem != null)
				{
					qtabItem.OnClose();
				}
			}
			base.Dispose(disposing);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			try
			{
				bool fVisualStyle = !this.fForceClassic && Graphic.IsVisualStyleEnabled;
				int num;
				if (this.iInsertionPoint != -1)
				{
					num = -1;
				}
				else if (this.fNowTabContextMenuStripShowing)
				{
					num = this.indexContextMenued;
				}
				else
				{
					this.GetTabMouseOn(out num);
				}
				if (this.SingleRow)
				{
					if (!this.fFirstOnPaint)
					{
						this.fFirstOnPaint = true;
						if (this.IsIndexValid(this.indexSelected))
						{
							this.EnsureVisible(this.tabCollection[this.indexSelected]);
						}
					}
					if (this.PlusButton)
					{
						Rectangle plusButtonBounds = this.PlusButtonBounds;
						if (this.fNeedToDrawUpDown)
						{
							plusButtonBounds.X += this.scrollWidth;
						}
						this.DrawPlusButton(e.Graphics, plusButtonBounds);
					}
					for (int i = 0; i < this.tabCollection.Count; i++)
					{
						if (i != this.indexSelected)
						{
							Rectangle itemRectangle = this.GetItemRectangle(i);
							if (e.ClipRectangle.IntersectsWith(itemRectangle))
							{
								this.DrawTab(e.Graphics, itemRectangle, i, i == num, fVisualStyle);
							}
						}
					}
					if (this.tabCollection.Count > 0 && this.indexSelected > -1 && !this.fNowAnimatingActiveClosing)
					{
						Rectangle itemRectangle2 = this.GetItemRectangle(this.indexSelected);
						if (e.ClipRectangle.IntersectsWith(itemRectangle2))
						{
							this.DrawTab(e.Graphics, itemRectangle2, this.indexSelected, this.indexSelected == num, fVisualStyle);
						}
					}
				}
				else
				{
					for (int j = 0; j < this.lstRows.Count; j++)
					{
						bool flag = false;
						for (int k = 0; k < this.lstRows[j].Count; k++)
						{
							QTabItem qtabItem = this.lstRows[j][k];
							if (this.PlusButton && qtabItem.Index == this.tabCollection.Count - 1)
							{
								this.DrawPlusButton(e.Graphics, this.PlusButtonBounds);
							}
							if (qtabItem.Index != this.indexSelected)
							{
								if (e.ClipRectangle.IntersectsWith(qtabItem.Bounds))
								{
									this.DrawTab(e.Graphics, qtabItem.Bounds, qtabItem.Index, qtabItem.Index == num, fVisualStyle);
								}
							}
							else
							{
								flag = true;
							}
						}
						if (flag && !this.fNowAnimatingActiveClosing && e.ClipRectangle.IntersectsWith(this.tabCollection[this.indexSelected].Bounds))
						{
							this.DrawTab(e.Graphics, this.tabCollection[this.indexSelected].Bounds, this.indexSelected, this.indexSelected == num, fVisualStyle);
						}
					}
				}
				this.DrawInsertion(e.Graphics);
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left && Control.ModifierKeys == (Keys.Shift | Keys.Control) && this.GetTabMouseOn() == null && (!this.PlusButton || !this.HitTestOnPlustButton(e.Location)))
			{
				TabColorRulesForm.showEditor(this);
				return;
			}
			int num;
			QTabItem tabMouseOn = this.GetTabMouseOn(out num);
			bool fSelected = num == this.indexSelected;
			if (tabMouseOn != null)
			{
				bool flag = e.Button == MouseButtons.Right;
				bool flag2 = e.Button == MouseButtons.Left;
				Keys modifierKeys = Control.ModifierKeys;
				if (!flag && this.fDrawCloseButton && (modifierKeys == Keys.None || (modifierKeys == Keys.Alt && Config.Bool(Scts.TabCloseButtonWithAlt))) && this.HitTestOnButtons(tabMouseOn, e.Location, true, fSelected))
				{
					PInvoke.InvalidateRect(base.Handle, IntPtr.Zero, true);
					return;
				}
				if (this.fNowMouseIsOnIcon && QTabControl.ActionWithModKeyIsNotAssigned(modifierKeys) && this.HitTestOnButtons(tabMouseOn, e.Location, false, fSelected) && this.TabIconMouseDown != null)
				{
					if (flag2 || flag)
					{
						this.indexSubFolderMenuShown = num;
						int tabIndex = 0;
						if (this.Overflow)
						{
							tabIndex = this.scrollWidth;
						}
						this.TabIconMouseDown(this, new QEventArgs(tabMouseOn, tabIndex, flag, TabControlAction.Selecting, false));
						PInvoke.InvalidateRect(base.Handle, IntPtr.Zero, true);
					}
					return;
				}
				bool flag3 = false;
				if (flag2 && modifierKeys == Keys.None && this.SelectTab(tabMouseOn))
				{
					flag3 = true;
					this.timerSuppressDoubleClick.Enabled = true;
				}
				if (!flag3 && (flag2 || flag))
				{
					this.tabDragSource = tabMouseOn;
				}
				else
				{
					this.tabDragSource = null;
				}
			}
			else
			{
				this.tabDragSource = null;
			}
			this.pntDragStart = e.Location;
			base.OnMouseDown(e);
		}

		static bool ActionWithModKeyIsNotAssigned(Keys modKeys)
		{
			return modKeys == Keys.None;
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (base.IsDisposed || !base.IsHandleCreated)
			{
				return;
			}
			this.tabDragSource = null;
			this.pntDragStart = Point.Empty;
			if (this.fSuppressMouseUp)
			{
				this.fSuppressMouseUp = false;
				base.OnMouseUp(e);
				return;
			}
			int num;
			QTabItem tabMouseOn = this.GetTabMouseOn(out num);
			bool fSelected = num == this.indexSelected;
			Keys modifierKeys = Control.ModifierKeys;
			if (this.fDrawCloseButton && e.Button != MouseButtons.Right && tabMouseOn != null && !tabMouseOn.Locked && (modifierKeys == Keys.None || (modifierKeys == Keys.Alt && Config.Bool(Scts.TabCloseButtonWithAlt))) && this.CloseButtonClicked != null && this.HitTestOnButtons(tabMouseOn, e.Location, true, fSelected))
			{
				if (e.Button == MouseButtons.Left)
				{
					this.indexMouseOnButtons = -1;
					this.CloseButtonClicked(this, new QEventArgs(tabMouseOn, num, false, TabControlAction.Deselected, false));
				}
				return;
			}
			if (this.PlusButton && this.HitTestOnPlustButton(e.Location))
			{
				if (this.PlusButtonClicked != null)
				{
					this.PlusButtonClicked(this, e);
				}
				return;
			}
			base.OnMouseUp(e);
		}

		protected override void OnMouseDoubleClick(MouseEventArgs e)
		{
			if (base.IsDisposed || !base.IsHandleCreated)
			{
				return;
			}
			if (this.timerSuppressDoubleClick.Enabled)
			{
				return;
			}
			int num;
			QTabItem tabMouseOn = this.GetTabMouseOn(out num);
			bool fSelected = num == this.indexSelected;
			if (this.fDrawCloseButton && tabMouseOn != null && this.HitTestOnButtons(tabMouseOn, e.Location, true, fSelected))
			{
				return;
			}
			if (this.fDrawIcon && this.fShowSubFolderMenu && tabMouseOn != null && this.HitTestOnButtons(tabMouseOn, e.Location, false, fSelected))
			{
				return;
			}
			if (this.PlusButton && this.HitTestOnPlustButton(e.Location))
			{
				return;
			}
			base.OnMouseDoubleClick(e);
			this.fSuppressMouseUp = true;
		}

		protected override void OnMouseClick(MouseEventArgs e)
		{
			if (this.PlusButton && this.HitTestOnPlustButton(e.Location))
			{
				return;
			}
			base.OnMouseClick(e);
		}

		protected override void OnClick(EventArgs e)
		{
			if (this.PlusButton && this.HitTestOnPlustButton(base.PointToClient(Control.MousePosition)))
			{
				return;
			}
			base.OnClick(e);
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.ItemDrag != null && this.tabDragSource != null && e.Button != MouseButtons.None && DragDropUtils.OutOfSystemDragSize(this.pntDragStart, e.Location, base.Scaling) && this.tabDragSource != this.GetTabMouseOn())
			{
				this.ItemDrag(this, new ItemDragEventArgs(e.Button, this.tabDragSource));
				this.tabDragSource = null;
				this.pntDragStart = Point.Empty;
				if (base.IsDisposed)
				{
					return;
				}
			}
			int num;
			QTabItem tabMouseOn = this.GetTabMouseOn(out num);
			this.InvalidateTabsOnMouseMove(tabMouseOn, num, e.Location);
			if (this.PointedTabChanged != null && num != this.indexPointedChangedLastRaised)
			{
				if (tabMouseOn != null)
				{
					this.indexPointedChangedLastRaised = num;
					this.PointedTabChanged(this, new QEventArgs(tabMouseOn, num, false, TabControlAction.Selecting, false));
				}
				else if (this.indexPointedChangedLastRaised != -2)
				{
					this.indexPointedChangedLastRaised = -1;
					this.PointedTabChanged(this, new QEventArgs(null, -1, false, TabControlAction.Deselecting, false));
				}
			}
			if (this.fShowToolTips)
			{
				if (tabMouseOn != null)
				{
					if (this.indexTooltip != num && base.IsHandleCreated && !string.IsNullOrEmpty(tabMouseOn.ToolTipText))
					{
						if (this.toolTip == null)
						{
							this.toolTip = new IconToolTip(this.components, this.IsRightToLeft);
							this.toolTip.ShowAlways = true;
						}
						else
						{
							this.toolTip.Active = false;
						}
						this.indexTooltip = num;
						this.toolTip.SetToolTip(this, tabMouseOn.ToolTipText);
						this.toolTip.Active = true;
					}
				}
				else if (this.PlusButton && this.HitTestOnPlustButton(e.Location))
				{
					if (this.indexTooltip != -2 && this.PlusButtonTooltipRequired != null)
					{
						if (this.toolTip == null)
						{
							this.toolTip = new IconToolTip(this.components, this.IsRightToLeft);
							this.toolTip.ShowAlways = true;
						}
						else
						{
							this.toolTip.Active = false;
						}
						QEventArgs qeventArgs = new QEventArgs();
						this.PlusButtonTooltipRequired(this, qeventArgs);
						if (!string.IsNullOrEmpty(qeventArgs.Path))
						{
							this.indexTooltip = -2;
							this.toolTip.SetToolTip(this, qeventArgs.Path);
							this.toolTip.Active = true;
						}
					}
				}
				else
				{
					this.indexTooltip = -1;
					if (this.toolTip != null)
					{
						this.toolTip.Active = false;
					}
				}
			}
			base.OnMouseMove(e);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			this.indexTooltip = -1;
			if (this.fShowToolTips && this.toolTip != null)
			{
				this.toolTip.Active = false;
			}
			this.indexPointedChangedLastRaised = -2;
			if (this.PointedTabChanged != null && this.tabHot != null)
			{
				this.PointedTabChanged(this, new QEventArgs(null, -1, false, TabControlAction.Deselecting, false));
			}
			this.indexPseudoHot = (this.indexMouseOnButtons = -1);
			this.tabHot = null;
			this.fNowMouseIsOnCloseBtn = (this.fNowMouseIsOnIcon = (this.fNowMouseIsOnPlusBtn = false));
			PInvoke.InvalidateRect(base.Handle, IntPtr.Zero, true);
			base.OnMouseLeave(e);
		}

		public override void Refresh()
		{
			if (this.suspendCount == 0)
			{
				this.LayoutTabItems();
				base.Refresh();
			}
		}

		protected override void OnLostFocus(EventArgs e)
		{
			this.indexFocused = -1;
			if (this.indexPseudoHot != -1)
			{
				this.SetPseudoHotIndex(-1);
			}
			base.OnLostFocus(e);
		}

		protected override bool CanEnableIme
		{
			get
			{
				return false;
			}
		}

		protected override void OnLayout(LayoutEventArgs levent)
		{
			if (this.suspendCount == 0)
			{
				this.LayoutTabItems();
			}
			base.OnLayout(levent);
		}

		public bool SelectTab(QTabItem tab)
		{
			int num = this.tabCollection.IndexOf(tab);
			if (num == -1)
			{
				throw new ArgumentException("arg was not found.");
			}
			return num != -1 && this.tabSelected != tab && this.ChangeSelection(tab, num);
		}

		public void SelectTab(int index)
		{
			if (index == -1)
			{
				this.tabSelected = null;
				this.indexSelected = -1;
				return;
			}
			if (index <= -1 || index >= this.tabCollection.Count)
			{
				throw new ArgumentOutOfRangeException("index," + index.ToString(), "index is out of range.");
			}
			QTabItem qtabItem = this.tabCollection[index];
			if (this.tabSelected != qtabItem)
			{
				this.ChangeSelection(qtabItem, index);
				return;
			}
			if (this.indexSelected != index)
			{
				this.indexSelected = index;
				return;
			}
		}

		public void SelectTabDirectly(QTabItem tab, bool fCallChangeSelection)
		{
			int num = this.tabCollection.IndexOf(tab);
			if (fCallChangeSelection)
			{
				this.ChangeSelection(tab, num);
				return;
			}
			if (num > -1 && num < this.tabCollection.Count)
			{
				this.tabSelected = tab;
				this.indexSelected = num;
				return;
			}
			throw new ArgumentOutOfRangeException("index," + num.ToString(), "index is out of range.");
		}

		bool ChangeSelection(QTabItem tabToSelect, int index)
		{
			if (this.Deselecting != null && this.indexSelected > -1 && this.indexSelected < this.tabCollection.Count)
			{
				this.Deselecting(this, new QEventArgs(this.tabCollection[this.indexSelected], this.indexSelected, false, TabControlAction.Deselecting, false));
			}
			if (this.Selecting != null)
			{
				QEventArgs qeventArgs = new QEventArgs(tabToSelect, index, false, TabControlAction.Selecting, false);
				this.Selecting(this, qeventArgs);
				if (qeventArgs.Cancel)
				{
					return false;
				}
			}
			this.indexSelected = index;
			this.tabSelected = tabToSelect;
			if (this.fNeedToDrawUpDown)
			{
				int num = this.IsRightToLeft ? -1 : 1;
				int num2 = this.TabCount;
				if (tabToSelect.Bounds.TranslateClient(base.Width, this.IsRightToLeft).X + this.scrollWidth * num < 0)
				{
					int distance = Math.Abs(this.scrollWidth) - tabToSelect.Bounds.TranslateClient(base.Width, this.IsRightToLeft).X;
					while (tabToSelect.Bounds.TranslateClient(base.Width, this.IsRightToLeft).X + this.scrollWidth * num < 0)
					{
						this.OnUpDownClicked(false, distance);
						if (num2 < 0)
						{
							break;
						}
						num2--;
					}
				}
				else
				{
					int distance2 = tabToSelect.Bounds.Right - Math.Abs(this.scrollWidth) - base.Width + this.UPDOWN_WIDTH;
					while (tabToSelect.Bounds.TranslateClient(base.Width, this.IsRightToLeft).Right + this.scrollWidth * num > base.Width - this.UPDOWN_WIDTH)
					{
						this.OnUpDownClicked(true, distance2);
						if (num2 < 0)
						{
							break;
						}
						num2--;
					}
				}
			}
			this.Refresh();
			if (this.SelectedIndexChanged != null)
			{
				this.SelectedIndexChanged(this, new EventArgs());
			}
			tabToSelect.IncrementActivationSequence();
			this.indexFocused = -1;
			return true;
		}

		public void EnsureVisible(QTabItem tab)
		{
			if (this.SingleRow && this.fNeedToDrawUpDown && tab != null)
			{
				if (this.suspendCount > 0 && tab == this.tabSelected)
				{
					this.fEnsureActiveVisiblePending = true;
					return;
				}
				int num = this.IsRightToLeft ? -1 : 1;
				int num2 = this.TabCount;
				if (tab.Bounds.TranslateClient(base.Width, this.IsRightToLeft).X + this.scrollWidth * num < 0)
				{
					int distance = Math.Abs(this.scrollWidth) - tab.Bounds.TranslateClient(base.Width, this.IsRightToLeft).X;
					while (tab.Bounds.TranslateClient(base.Width, this.IsRightToLeft).X + this.scrollWidth * num < 0)
					{
						this.OnUpDownClicked(false, distance);
						if (num2 < 0)
						{
							return;
						}
						num2--;
					}
					return;
				}
				int distance2 = tab.Bounds.TranslateClient(base.Width, this.IsRightToLeft).Right - Math.Abs(this.scrollWidth) - base.Width + this.UPDOWN_WIDTH;
				while (tab.Bounds.TranslateClient(base.Width, this.IsRightToLeft).Right + this.scrollWidth * num > base.Width - this.UPDOWN_WIDTH)
				{
					this.OnUpDownClicked(true, distance2);
					if (num2 < 0)
					{
						break;
					}
					num2--;
				}
			}
		}

		bool IsIndexValid(int index)
		{
			return -1 < index && index < this.tabCollection.Count;
		}

		public bool SelectFocusedTab()
		{
			if (this.Focused && -1 < this.indexFocused && this.indexFocused < this.tabCollection.Count)
			{
				this.SelectedIndex = this.indexFocused;
				return true;
			}
			return false;
		}

		public bool FocusNextTab(bool fBack, bool fEnd = false)
		{
			if (this.tabCollection.Count <= 0)
			{
				return false;
			}
			if ((fBack && this.indexFocused == 0) || (!fBack && this.indexFocused == this.tabCollection.Count - 1))
			{
				this.indexFocused = -1;
				return false;
			}
			if (fEnd)
			{
				this.indexFocused = (fBack ? 0 : (this.tabCollection.Count - 1));
			}
			else
			{
				this.indexFocused += (fBack ? -1 : 1);
				if (this.indexFocused < 0)
				{
					this.indexFocused = this.tabCollection.Count - 1;
				}
			}
			this.SetPseudoHotIndex(this.indexFocused);
			if (-1 < this.indexFocused && this.indexFocused < this.tabCollection.Count)
			{
				this.EnsureVisible(this.tabCollection[this.indexFocused]);
			}
			return true;
		}

		public bool OnUIActivate(bool fBack)
		{
			if (this.tabCollection.Count > 0)
			{
				base.Focus();
				this.indexFocused = (fBack ? (this.tabCollection.Count - 1) : 0);
				this.SetPseudoHotIndex(this.indexFocused);
				this.EnsureVisible(this.tabCollection[this.indexFocused]);
				return true;
			}
			return false;
		}

		public int GetFocusedTabIndex()
		{
			return this.indexFocused;
		}

		public bool PerformFocusedFolderIconClick(bool fByKey, bool fParent)
		{
			if (this.TabIconMouseDown != null && (!fByKey || (this.Focused && -1 < this.indexFocused && this.indexFocused < this.tabCollection.Count)))
			{
				QTabItem qtabItem;
				if (fByKey)
				{
					this.indexSubFolderMenuShown = this.indexFocused;
					qtabItem = this.tabCollection[this.indexFocused];
				}
				else
				{
					qtabItem = this.GetTabMouseOn(out this.indexSubFolderMenuShown);
				}
				if (qtabItem != null)
				{
					int tabIndex = 0;
					if (this.Overflow)
					{
						tabIndex = this.scrollWidth;
					}
					this.TabIconMouseDown(this, new QEventArgs(qtabItem, tabIndex, fParent, TabControlAction.Selecting, true));
					PInvoke.InvalidateRect(base.Handle, IntPtr.Zero, true);
					return true;
				}
				this.indexSubFolderMenuShown = -1;
			}
			return false;
		}

		public QTabItem GetTabMouseOn()
		{
			int num;
			return this.GetTabMouseOn(out num);
		}

		public QTabItem GetTabMouseOn(out int index)
		{
			return this.HitTest(base.PointToClient(Control.MousePosition), out index);
		}

		public QTabItem HitTest(Point pnt, out int index)
		{
			index = -1;
			if (this.upDown != null && this.upDown.Visible && this.upDown.Bounds.Contains(pnt))
			{
				return null;
			}
			if (pnt.Y == base.Height - 1)
			{
				pnt.Y--;
			}
			QTabItem qtabItem = null;
			QTabItem qtabItem2 = null;
			int num = -1;
			int num2 = -1;
			for (int i = 0; i < this.tabCollection.Count; i++)
			{
				if (this.GetItemRectWithInflation(i).Contains(pnt))
				{
					if (this.SingleRow)
					{
						index = i;
						return this.tabCollection[i];
					}
					if (qtabItem != null)
					{
						qtabItem2 = this.tabCollection[i];
						num2 = i;
						break;
					}
					qtabItem = this.tabCollection[i];
					num = i;
				}
			}
			if (qtabItem2 == null)
			{
				index = num;
				return qtabItem;
			}
			if (qtabItem.Row > qtabItem2.Row)
			{
				index = num;
				return qtabItem;
			}
			index = num2;
			return qtabItem2;
		}

		public bool IsValidIndex(int index)
		{
			return -1 < index && index < this.TabCount;
		}

		public QTabItem GetTabFromID(int id)
		{
			return this.Tabs.Find((QTabItem t) => t.ID == id);
		}

		public QTabItem GetTabFromIDOrDefault(int id)
		{
			if (id != -1)
			{
				return this.Tabs.Find((QTabItem t) => t.ID == id);
			}
			return this.SelectedTab;
		}

		void LayoutTabItems()
		{
			if (this.fNowAnimating || !this.ParentLayoutInit || base.Width < 80 || base.Height < 10)
			{
				return;
			}
			int num = 0;
			int num2 = this.IsRightToLeft ? (base.Width - Graphic.ScaleBy(base.Scaling, 3)) : base.Width;
			this.lstRows.Clear();
			this.fNeedToDrawUpDown = false;
			TabHorizontalPosition horizontalPosition = this.IsRightToLeft ? TabHorizontalPosition.Right : TabHorizontalPosition.Left;
			TabHorizontalPosition horizontalPosition2 = this.IsRightToLeft ? TabHorizontalPosition.Left : TabHorizontalPosition.Right;
			if (this.SingleRow)
			{
				for (int i = 0; i < this.tabCollection.Count; i++)
				{
					int num3 = this.CalculateWidth(this.tabCollection[i]);
					this.tabCollection[i].Bounds = new Rectangle(num, 0, num3, this.ScaledTabHeight).TranslateClient(num2, this.IsRightToLeft);
					this.tabCollection[i].HorizontalPosition = TabHorizontalPosition.Middle;
					this.tabCollection[i].Row = 0;
					this.tabCollection[i].Column = i;
					this.tabCollection[i].Index = i;
					num += num3;
				}
				if (this.PlusButton)
				{
					this.PlusButtonBounds = new Rectangle(num, 0, this.PLUSBUTTON_WIDTH, this.ScaledTabHeight).TranslateClient(num2, this.IsRightToLeft);
				}
				if (this.tabCollection.Count > 1)
				{
					this.tabCollection[0].HorizontalPosition = horizontalPosition;
					this.tabCollection[this.tabCollection.Count - 1].HorizontalPosition = horizontalPosition2;
				}
				if (-1 < this.indexSelected && this.indexSelected < this.tabCollection.Count)
				{
					Rectangle bounds = this.tabCollection[this.indexSelected].Bounds;
					bounds.Height++;
					this.tabCollection[this.indexSelected].Bounds = bounds;
				}
				if (this.lastIndexOfRow != 0 || this.fRowCountChangedEventRequired)
				{
					this.OnRowCountChanged(0);
				}
				this.lstRows.Add(new List<QTabItem>(this.tabCollection));
				this.fNeedToDrawUpDown = (num > base.Width - this.UPDOWN_WIDTH);
				this.ShowUpDown(this.fNeedToDrawUpDown);
				if (!this.fNeedToDrawUpDown)
				{
					this.scrollWidth = 0;
					this.scrolledIndex = 0;
				}
			}
			else
			{
				int num4 = this.ScaledTabHeight - 3;
				int num5 = 0;
				int num6 = 0;
				int num7 = 0;
				this.lstRows.Add(new List<QTabItem>());
				for (int j = 0; j < this.tabCollection.Count; j++)
				{
					int num8 = this.CalculateWidth(this.tabCollection[j]);
					if (num + num8 > num2)
					{
						num5++;
						num = 0;
						num6 = 0;
						this.lstRows.Add(new List<QTabItem>());
					}
					this.tabCollection[j].Bounds = new Rectangle(num, num4 * num5, num8, this.ScaledTabHeight).TranslateClient(num2, this.IsRightToLeft);
					this.tabCollection[j].Row = num5;
					this.tabCollection[j].Column = num6++;
					this.tabCollection[j].Index = j;
					if (num == 0)
					{
						this.tabCollection[j].HorizontalPosition = horizontalPosition;
					}
					else if (j == this.tabCollection.Count - 1)
					{
						this.tabCollection[j].HorizontalPosition = horizontalPosition2;
					}
					else
					{
						int num9 = this.CalculateWidth(this.tabCollection[j + 1]);
						if (num + num8 + num9 > num2)
						{
							this.tabCollection[j].HorizontalPosition = horizontalPosition2;
						}
						else
						{
							this.tabCollection[j].HorizontalPosition = TabHorizontalPosition.Middle;
						}
					}
					num += num8;
					if (j == this.indexSelected)
					{
						num7 = num5;
						Rectangle bounds2 = this.tabCollection[j].Bounds;
						bounds2.Height++;
						this.tabCollection[j].Bounds = bounds2;
					}
					this.lstRows[this.lstRows.Count - 1].Add(this.tabCollection[j]);
				}
				if (num5 != 0 && this.RowType == QTabControl.TabBarRowType.MultipleActiveAtBottom)
				{
					int num10 = num5 - num7;
					if (num10 > 0)
					{
						for (int k = 0; k < this.tabCollection.Count; k++)
						{
							QTabItem qtabItem = this.tabCollection[k];
							Rectangle bounds3 = qtabItem.Bounds;
							if (qtabItem.Row > num7)
							{
								qtabItem.Row -= num7 + 1;
								bounds3.Y = qtabItem.Row * num4;
								qtabItem.Bounds = bounds3;
							}
							else
							{
								bounds3.Y += num10 * num4;
								qtabItem.Bounds = bounds3;
								qtabItem.Row += num10;
							}
						}
						while (this.lstRows[this.lstRows.Count - 1].Count > 0 && this.lstRows[this.lstRows.Count - 1][0].Row != num5)
						{
							List<QTabItem> item = this.lstRows[this.lstRows.Count - 1];
							this.lstRows.RemoveAt(this.lstRows.Count - 1);
							this.lstRows.Insert(0, item);
						}
					}
				}
				if (this.PlusButton)
				{
					if (this.tabCollection.Count > 0)
					{
						Rectangle bounds4 = this.tabCollection[this.tabCollection.Count - 1].Bounds;
						if (this.IsRightToLeft)
						{
							this.PlusButtonBounds = new Rectangle(bounds4.Left - this.PLUSBUTTON_WIDTH, bounds4.Top, this.PLUSBUTTON_WIDTH, this.ScaledTabHeight);
						}
						else
						{
							this.PlusButtonBounds = new Rectangle(bounds4.Right, bounds4.Top, this.PLUSBUTTON_WIDTH, this.ScaledTabHeight);
						}
					}
					else
					{
						this.PlusButtonBounds = new Rectangle(0, 0, this.PLUSBUTTON_WIDTH, this.ScaledTabHeight).TranslateClient(num2, this.IsRightToLeft);
					}
				}
				if (num5 != this.lastIndexOfRow || this.fRowCountChangedEventRequired || this.fRowCountChangePending)
				{
					if (this.Frozen)
					{
						this.fRowCountChangePending = true;
					}
					else
					{
						this.OnRowCountChanged(num5);
					}
				}
				this.ShowUpDown(false);
			}
			this.fLayoutComplete = true;
		}

		public void OnTabLayoutChanged(TabLayoutChanges tabLayoutChanges)
		{
			if (this.TabLayoutChanged != null)
			{
				if (this.suspendCount > 0)
				{
					this.tabLayoutChangesPending |= tabLayoutChanges;
					return;
				}
				this.FireTabLayoutChangedCore(tabLayoutChanges);
			}
		}

		void FireTabLayoutChangedCore(TabLayoutChanges tabLayoutChanges)
		{
			this.tabLayoutChangesPending = TabLayoutChanges.None;
			this.TabLayoutChanged(this, new TabLayoutChnagedEventArgs(tabLayoutChanges));
		}

		void OnRowCountChanged(int row)
		{
			this.fRowCountChangedEventRequired = false;
			int oldValue = this.lastIndexOfRow + 1;
			this.lastIndexOfRow = row;
			base.Height = this.CalculateHeight();
			if (this.RowCountChanged != null)
			{
				this.RowCountChanged(this, new QEventArgs(oldValue, this.lastIndexOfRow + 1));
			}
		}

		int CalculateWidth(QTabItem tab)
		{
			if (tab.IsDirty)
			{
				tab.RefreshRectangle();
			}
			if (this.sizeMode == QTabControl.TabSizeMode.Fixed)
			{
				return Graphic.ScaleBy(base.Scaling, Config.TabWidth);
			}
			if (this.sizeMode == QTabControl.TabSizeMode.Auto)
			{
				return tab.Bounds.Width;
			}
			return Math.Max(Math.Min(tab.Bounds.Width, Graphic.ScaleBy(base.Scaling, Config.MaxTabWidth)), Graphic.ScaleBy(base.Scaling, Config.MinTabWidth));
		}

		int CalculateHeight()
		{
			return (this.lastIndexOfRow + 1) * (this.ScaledTabHeight - 3) + 4;
		}

		public Rectangle GetTabRect(int index, bool fInflation)
		{
			if (index <= -1 || index >= this.tabCollection.Count)
			{
				throw new ArgumentOutOfRangeException("index," + index.ToString(), "index is out of range.");
			}
			if (fInflation)
			{
				return this.GetItemRectWithInflation(index);
			}
			return this.GetItemRectangle(index);
		}

		public Rectangle GetTabRect(QTabItem tab)
		{
			Rectangle bounds = tab.Bounds;
			if (this.fNeedToDrawUpDown)
			{
				bounds.X += this.scrollWidth;
			}
			return bounds;
		}

		Rectangle GetItemRectangle(int index)
		{
			Rectangle bounds = this.tabCollection[index].Bounds;
			if (this.fNeedToDrawUpDown)
			{
				bounds.X += this.scrollWidth;
			}
			return bounds;
		}

		public Rectangle GetItemRectWithInflation(int index)
		{
			QTabItem qtabItem = this.tabCollection[index];
			Rectangle bounds = qtabItem.Bounds;
			if (index == this.indexSelected && this.CanInflate(qtabItem))
			{
				bounds.Inflate(4, 0);
			}
			if (this.fNeedToDrawUpDown)
			{
				bounds.X += this.scrollWidth;
			}
			return bounds;
		}

		public Rectangle GetItemBackgroundRect(QTabItem tab)
		{
			Rectangle bounds = tab.Bounds;
			bounds.Width += 2;
			TabDrawingHelper.PushScaling(base.Scaling);
			if (tab.Index == this.indexSelected)
			{
				DrawingUtil.ShrinkFar(ref bounds, (int)TabDrawingHelper.SELECTEDTAB_SHRINK_FAR, this.IsRightToLeft);
			}
			else
			{
				DrawingUtil.OffsetFar(ref bounds, (int)TabDrawingHelper.UNSELECTEDTAB_OFFSET_FAR, this.IsRightToLeft);
				DrawingUtil.ShrinkTop(ref bounds, TabDrawingHelper.UNSELECTEDTAB_OFFSET_Y);
			}
			if (this.fNeedToDrawUpDown)
			{
				bounds.X += this.scrollWidth;
			}
			TabDrawingHelper.PopScaling();
			return bounds;
		}

		void OnUpDownClicked(bool fFar, int distance)
		{
			int num = this.PlusButton ? this.PLUSBUTTON_WIDTH : 0;
			if (this.IsRightToLeft)
			{
				if ((fFar && this.tabCollection[this.tabCollection.Count - 1].Bounds.X - num + this.scrollWidth >= this.UPDOWN_WIDTH) || (!fFar && this.tabCollection[0].Bounds.Right + this.scrollWidth <= base.Width))
				{
					return;
				}
			}
			else if ((fFar && this.tabCollection[this.tabCollection.Count - 1].Bounds.Right + num + this.scrollWidth <= base.Width - this.UPDOWN_WIDTH) || (!fFar && this.tabCollection[0].Bounds.Left + this.scrollWidth == 0))
			{
				return;
			}
			this.scrolledIndex += (fFar ? 1 : -1);
			if (this.scrolledIndex > this.tabCollection.Count - 1)
			{
				this.scrolledIndex = this.tabCollection.Count - 1;
			}
			else if (this.scrolledIndex < 0)
			{
				this.scrolledIndex = 0;
			}
			int widthParent = this.IsRightToLeft ? (base.Width - 4) : base.Width;
			int num2 = -this.tabCollection[this.scrolledIndex].Bounds.TranslateClient(widthParent, this.IsRightToLeft).X;
			if (this.PlusButton && (fFar ^ this.IsRightToLeft) && this.scrolledIndex == this.tabCollection.Count - 1)
			{
				num2 -= this.PLUSBUTTON_WIDTH;
			}
			if (this.IsRightToLeft)
			{
				num2 *= -1;
			}
			if (this.scrollWidth != num2)
			{
				if (this.Animation)
				{
					this.AnimateOnScroll(num2, distance);
					return;
				}
				this.scrollWidth = num2;
				base.Invalidate();
			}
		}

		bool CanInflate(QTabItem tab)
		{
			TabHorizontalPosition horizontalPosition = tab.HorizontalPosition;
			return !this.IsRightToLeft || horizontalPosition == TabHorizontalPosition.Left || (horizontalPosition == TabHorizontalPosition.Middle && this.tabCollection.Count != 1);
		}

		public void RefreshOptions(bool fInit)
		{
			if (fInit)
			{
				this.fDrawIcon = Config.Bool(Scts.TabFolderIcon);
			}
			else
			{
				this.InitializeColors();
				this.IsRightToLeft = (QEnvironment.RightToLeft ^ Config.Bool(Scts.ReverseRTLTabBar));
			}
			this.RowType = (QTabControl.TabBarRowType)Config.Get(Scts.MultiRow);
			this.fShowToolTips = Config.Bool(Scts.ShowTooltip);
			this.sizeMode = (QTabControl.TabSizeMode)Config.Get(Scts.TabSizeAuto);
			this.TabPaddingEnabled = Config.Bool(Scts.TabPaddingEnabled);
			this.fTryUseSkin = (Config.Get(Scts.TabRenderingMode) == 1);
			this.fForceClassic = (Config.Get(Scts.TabRenderingMode) == 2);
			this.fVisualStyleStrict = (Config.Get(Scts.TabRenderingMode) == 3);
			string familyName = (!string.IsNullOrEmpty(Config.TabFontName)) ? Config.TabFontName : QEnvironment.DefaultFontName;
			float sizeInPoint = (Config.TabFontSize > 0f) ? Config.TabFontSize : 9f;
			FontStyle style = FontStyle.Regular;
			Enum.TryParse<FontStyle>(Config.TabFontStyle.ToString(), out style);
			try
			{
				this.Font = new Font(familyName, Graphic.GetFontPixelSize(sizeInPoint, base.Scaling), style, GraphicsUnit.Pixel);
			}
			catch
			{
				this.Font = null;
			}
			this.fontCache.Clear();
			this.fDrawCloseButton = (Config.Bool(Scts.TabCloseButton) && !Config.Bool(Scts.TabCloseButtonWithAlt));
			this.fCloseBtnOnHover = Config.Bool(Scts.TabCloseButtonOnHover);
			if (this.fTryUseSkin && Config.Path_TabImage.Length > 0)
			{
				this.SetTabImages(QTabControl.CreateTabImage());
			}
			else
			{
				this.SetTabImages(null);
			}
			if (QTabControl.AnyCloseButton && !string.IsNullOrEmpty(Config.Path_TabCloseButtonImage) && !Config.Bool(Scts.TabCloseButtonDisableSkin))
			{
				this.SetCloseButtonImages(QTabControl.CreateTabCloseButtonImage());
			}
			else
			{
				this.SetCloseButtonImages(null);
			}
			if (!string.IsNullOrEmpty(Config.Path_TabLockImage) && !Config.Bool(Scts.TabLockIconDisableSkin))
			{
				this.SetLockButtonImage(QTabControl.CreateLockButtonImage());
			}
			else
			{
				this.SetLockButtonImage(null);
			}
			this.tabTextAlignment = ((Config.Get(Scts.TabTextAlign) != 0) ? StringAlignment.Center : StringAlignment.Near);
			bool autoSubText = this.AutoSubText;
			this.AutoSubText = Config.Bool(Scts.TabAutoSuffix);
			if (!fInit && (autoSubText ^ this.AutoSubText))
			{
				if (this.AutoSubText)
				{
					this.MakeTabTitlesUnique();
				}
				else
				{
					foreach (QTabItem qtabItem in this.tabCollection)
					{
						qtabItem.Comment = string.Empty;
					}
				}
			}
			this.DrawNumber = Config.Bool(Scts.TabNumber);
			this.fDrawShadow = Config.Bool(Scts.TabTextShadow);
			this.fShowSubFolderMenu = Config.Bool(Scts.TabFolderIconShowMenu);
			this.Animation = Config.Bool(Scts.TabAnimation);
			this.PlusButton = Config.Bool(Scts.PlusButtonOnTabBar);
			if (!fInit)
			{
				bool flag = Config.Bool(Scts.TabFolderIcon);
				if (this.fDrawIcon != flag)
				{
					this.fDrawIcon = flag;
					if (this.fDrawIcon)
					{
						using (IEnumerator<QTabItem> enumerator = this.tabCollection.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								QTabItem qtabItem2 = enumerator.Current;
								qtabItem2.ImageKey = Graphic.GetImageKey(qtabItem2.CurrentLogData.EnsurePath(), qtabItem2.CurrentLogData.IDL, null, null, Graphic.ImageList, false);
							}
							goto IL_33A;
						}
					}
					this.fNowMouseIsOnIcon = false;
				}
				IL_33A:
				this.fRowCountChangedEventRequired = true;
				if (!this.SingleRow)
				{
					this.fNeedToDrawUpDown = false;
					this.scrollWidth = 0;
					this.scrolledIndex = 0;
				}
				foreach (QTabItem qtabItem3 in this.tabCollection)
				{
					qtabItem3.IsDirty = true;
				}
			}
		}

		public void InitializeColors()
		{
			if (QEnvironment.InNightMode)
			{
				this.colorSet = new Color[]
				{
					ShellColors.Text,
					ShellColors.Disabled,
					Config.TabHiliteColor,
					ShellColors.TextShadow,
					ShellColors.Default
				};
			}
			else
			{
				this.colorSet = new Color[]
				{
					Config.TabTextActiveColor,
					Config.TabTextInactiveColor,
					Config.TabHiliteColor,
					Config.TabTextShadowActiveColor,
					Config.TabTextShadowInactiveColor
				};
			}
			if (this.brshActive == null)
			{
				this.brshActive = new SolidBrush(this.colorSet[0]);
				this.brshInactv = new SolidBrush(this.colorSet[1]);
				return;
			}
			this.brshActive.Color = this.colorSet[0];
			this.brshInactv.Color = this.colorSet[1];
		}

		void SetTabImages(Bitmap[] bmps)
		{
			Graphic.SwapWithNewResource<Bitmap>(ref this.tabImages, (bmps != null && bmps.Length == 3) ? bmps : null);
		}

		void SetCloseButtonImages(Bitmap[] bmps)
		{
			Graphic.SwapWithNewResource<Bitmap>(ref this.closeButtonImages, (bmps != null && bmps.Length == 4) ? bmps : null);
			if (this.closeButtonImages != null)
			{
				this.CloseButtonSize = this.closeButtonImages[0].Size;
				return;
			}
			this.CloseButtonSize = new Size(Graphic.SelectValueByScaling<int>(base.Scaling, 17, 21, 26), Graphic.SelectValueByScaling<int>(base.Scaling, 16, 20, 24));
		}

		void SetLockButtonImage(Bitmap bmp)
		{
			Bitmap bitmap = this.lockButtonImage;
			this.lockButtonImage = bmp;
			if (bitmap != null)
			{
				bitmap.Dispose();
			}
		}

		Font KeyToFont(QTabControl.TabFontCacheKey key)
		{
			if (key == QTabControl.TabFontCacheKey.SubText || key == QTabControl.TabFontCacheKey.DriveLetter)
			{
				return new Font(this.Font.Name, Graphic.GetSmallerFontSize(Graphic.GetFontPixelSize(this.Font.SizeInPoints, base.Scaling)), this.Font.Style, GraphicsUnit.Pixel);
			}
			return new Font(this.Font, (FontStyle)key);
		}

		static Bitmap KeyToTabBitmap(QTabControl.TabBmpCacheKey key)
		{
			switch (key)
			{
			case QTabControl.TabBmpCacheKey.IconBackground:
				return Resources_Image.tabIconBG;
			case QTabControl.TabBmpCacheKey.IconBackgroundEx:
				return Resources_Image.tabIconBGEx;
			case QTabControl.TabBmpCacheKey.IconBackgroundExLeft:
				return Resources_Image.tabIconBGNear;
			case QTabControl.TabBmpCacheKey.IconBackgroundEx_rtl:
				return Resources_Image.tabIconBGEx_RTL;
			case QTabControl.TabBmpCacheKey.IconBackgroundExLeft_rtl:
				return Resources_Image.tabIconBGNear_RTL;
			case QTabControl.TabBmpCacheKey.IconBackground_Night:
				return Resources_Image.tabIconBG_Night;
			case QTabControl.TabBmpCacheKey.IconBackgroundEx_Night:
				return Resources_Image.tabIconBGEx_Night;
			case QTabControl.TabBmpCacheKey.IconBackgroundEx_rtl_Night:
				return Resources_Image.tabIconBGEx_RTL_Night;
			case QTabControl.TabBmpCacheKey.IconBackgroundExLeft_Night:
				return Resources_Image.tabIconBGNear_Night;
			case QTabControl.TabBmpCacheKey.IconBackgroundExLeft_rtl_Night:
				return Resources_Image.tabIconBGNear_RTL_Night;
			case QTabControl.TabBmpCacheKey.Lock:
				return Resources_Image.tabLocked;
			default:
				throw new ArgumentException();
			}
		}

		Font GetFont(bool fActive, QTabItem tab)
		{
			FontStyle fontStyle = (FontStyle)(fActive ? Config.TabFontStyleActive : 0);
			if (tab.UnderLine)
			{
				fontStyle |= FontStyle.Underline;
			}
			if (tab.Italic)
			{
				fontStyle |= FontStyle.Italic;
			}
			return this.fontCache[(QTabControl.TabFontCacheKey)fontStyle];
		}

		public void OnSkinChanged()
		{
			this.fTryUseSkin = true;
			this.fForceClassic = false;
			this.SetTabImages(QTabControl.CreateTabImage());
			this.Refresh();
		}

		public void OnButtonImageChanged()
		{
			this.fDrawCloseButton = (Config.Bool(Scts.TabCloseButton) && !Config.Bool(Scts.TabCloseButtonWithAlt));
			this.fCloseBtnOnHover = Config.Bool(Scts.TabCloseButtonOnHover);
			this.SetCloseButtonImages(QTabControl.CreateTabCloseButtonImage());
			this.SetLockButtonImage(QTabControl.CreateLockButtonImage());
			this.Refresh();
		}

		bool SingleRow
		{
			get
			{
				return this.RowType == QTabControl.TabBarRowType.Single;
			}
		}

		QTabControl.TabBarRowType RowType { get; set; }

		public bool TabPaddingEnabled { get; set; }

		static bool AnyCloseButton
		{
			get
			{
				return Config.Bool(Scts.TabCloseButton) || Config.Bool(Scts.TabCloseButtonOnHover) || Config.Bool(Scts.TabCloseButtonWithAlt);
			}
		}

		public void RefreshFolderImage()
		{
			this.indexMouseOnButtons = -1;
			QTabItem tabMouseOn = this.GetTabMouseOn();
			if (tabMouseOn != null)
			{
				this.fNowMouseIsOnIcon = this.HitTestOnButtons(tabMouseOn, base.PointToClient(Control.MousePosition), false, tabMouseOn.IsActive);
				if (this.fNowMouseIsOnIcon)
				{
					this.indexMouseOnButtons = tabMouseOn.Index;
				}
			}
			else
			{
				this.fNowMouseIsOnIcon = false;
			}
			PInvoke.InvalidateRect(base.Handle, IntPtr.Zero, true);
		}

		public void ShowCloseButton(bool fShow)
		{
			this.fNowShowCloseBtnAlt = fShow;
			this.fDrawCloseButton = fShow;
			base.Invalidate();
		}

		bool InitializeRendererLeft(int state)
		{
			bool result;
			try
			{
				if (this.rendererLeft == null)
				{
					this.rendererLeft = new VisualStyleRenderer(this.elementLeft.ClassName, this.elementLeft.Part, state);
				}
				else
				{
					this.rendererLeft.SetParameters(this.elementLeft.ClassName, this.elementLeft.Part, state);
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		bool InitializeRendererMiddle(int state)
		{
			bool result;
			try
			{
				if (this.rendererMiddle == null)
				{
					this.rendererMiddle = new VisualStyleRenderer(this.elementMiddle.ClassName, this.elementMiddle.Part, state);
				}
				else
				{
					this.rendererMiddle.SetParameters(this.elementMiddle.ClassName, this.elementMiddle.Part, state);
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		bool InitializeRendererRight(int state)
		{
			bool result;
			try
			{
				if (this.rendererRight == null)
				{
					this.rendererRight = new VisualStyleRenderer(this.elementRight.ClassName, this.elementRight.Part, state);
				}
				else
				{
					this.rendererRight.SetParameters(this.elementRight.ClassName, this.elementRight.Part, state);
				}
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		void ShowUpDown(bool fShow)
		{
			if (fShow)
			{
				if (this.upDown == null)
				{
					this.upDown = new UpDownButtons();
					this.upDown.UpDown += this.upDown_UpDown;
					base.Controls.Add(this.upDown);
				}
				this.upDown.Dock = (this.IsRightToLeft ? DockStyle.Left : DockStyle.Right);
				this.upDown.Visible = true;
				this.upDown.BringToFront();
				return;
			}
			if (this.upDown != null && this.upDown.Visible)
			{
				this.upDown.Visible = false;
			}
		}

		Rectangle GetCloseButtonBounds(QTabItem tab, bool fSelected)
		{
			TabDrawingHelper.PushScaling(base.Scaling);
			Rectangle bounds = tab.Bounds;
			Rectangle rctWorld = bounds;
			int num = (this.ScaledTabHeight - this.CloseButtonSize.Height) / 2 + 1;
			if (!fSelected)
			{
				num += TabDrawingHelper.UNSELECTEDTAB_OFFSET_Y;
			}
			if (this.TabPaddingEnabled)
			{
				bounds.Width -= (this.IsRightToLeft ? this.ScaledPadding.Left : this.ScaledPadding.Right);
			}
			if (this.Overflow)
			{
				bounds.X += this.scrollWidth;
			}
			if (!this.IsRightToLeft && tab.HorizontalPosition == TabHorizontalPosition.Right)
			{
				bounds.Width -= 2;
			}
			TabDrawingHelper.PopScaling();
			return new Rectangle(bounds.Right - 1 - this.CloseButtonSize.Width + Config.TabCloseButtonOffset.X, bounds.Top + num + Config.TabCloseButtonOffset.Y, this.CloseButtonSize.Width, this.CloseButtonSize.Height).TranslateWorld(rctWorld, this.IsRightToLeft);
		}

		Rectangle GetFolderIconBounds(Rectangle rctTab, bool fSelected)
		{
			TabDrawingHelper.PushScaling(base.Scaling);
			Size smallIconSize = Graphic.GetSmallIconSize(base.Scaling);
			int num = (rctTab.Height - smallIconSize.Height) / 2;
			if (!fSelected)
			{
				num += TabDrawingHelper.UNSELECTEDTAB_OFFSET_Y;
			}
			if (this.TabPaddingEnabled)
			{
				rctTab.X += (this.IsRightToLeft ? this.ScaledPadding.Right : this.ScaledPadding.Left);
			}
			if (this.Overflow)
			{
				rctTab.X += this.scrollWidth;
			}
			int num2 = 4 + smallIconSize.Width;
			if (Config.Bool(Scts.TabSubDirMenuAreaExtended))
			{
				num2 = Math.Max(num2, rctTab.Width / 3);
			}
			int num3 = 4 + smallIconSize.Height;
			if (rctTab.Height > 34)
			{
				num3 += rctTab.Height - 34;
				rctTab.Y -= (rctTab.Height - 34) / 2;
			}
			else
			{
				num3 = Math.Min(num3, rctTab.Height);
			}
			TabDrawingHelper.PopScaling();
			return new Rectangle(rctTab.X + (fSelected ? 5 : 3), rctTab.Y + num - 2, num2, num3).TranslateWorld(rctTab, this.IsRightToLeft);
		}

		public void MakeTabTitlesUnique()
		{
			if (!this.AutoSubText)
			{
				return;
			}
			bool flag = false;
			char[] separator = new char[]
			{
				'\\'
			};
			Dictionary<string, List<QTabItem>> dictionary = new Dictionary<string, List<QTabItem>>();
			foreach (QTabItem qtabItem in this.tabCollection)
			{
				if (qtabItem.CurrentPath.StartsWith("::"))
				{
					qtabItem.Comment = string.Empty;
				}
				else if (dictionary.ContainsKey(qtabItem.Text))
				{
					dictionary[qtabItem.Text].Add(qtabItem);
				}
				else
				{
					List<QTabItem> list = new List<QTabItem>();
					list.Add(qtabItem);
					dictionary[qtabItem.Text] = list;
				}
			}
			foreach (string key in dictionary.Keys)
			{
				List<QTabItem> list2 = dictionary[key];
				if (list2.Count > 1)
				{
					bool flag2 = true;
					for (int i = 1; i < list2.Count; i++)
					{
						if (list2[i].CurrentPath != list2[0].CurrentPath)
						{
							flag2 = false;
							break;
						}
					}
					if (flag2)
					{
						using (List<QTabItem>.Enumerator enumerator3 = list2.GetEnumerator())
						{
							while (enumerator3.MoveNext())
							{
								QTabItem qtabItem2 = enumerator3.Current;
								if (qtabItem2.Comment.Length > 0)
								{
									qtabItem2.Comment = string.Empty;
									flag = true;
								}
							}
							continue;
						}
					}
					using (List<QTabItem>.Enumerator enumerator3 = list2.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							QTabItem qtabItem3 = enumerator3.Current;
							string text = string.Empty;
							string[] array = qtabItem3.CurrentPath.Split(separator);
							if (array.Length > 1)
							{
								for (int j = array.Length - 2; j > -1; j--)
								{
									text = array[j];
									bool flag3 = false;
									foreach (QTabItem qtabItem4 in list2)
									{
										if (qtabItem4 != qtabItem3 && qtabItem4.CurrentPath != qtabItem3.CurrentPath)
										{
											string[] array2 = qtabItem4.CurrentPath.Split(separator);
											if (array2.Length > 1)
											{
												for (int k = array2.Length - 2; k > -1; k--)
												{
													if (text == array2[k] && array.Length - j == array2.Length - k)
													{
														flag3 = true;
														text = string.Empty;
														break;
													}
												}
											}
											if (flag3)
											{
												break;
											}
										}
									}
									if (!flag3)
									{
										break;
									}
								}
							}
							if (text.Length > 0)
							{
								if (text.Length == 2 && text[1] == ':')
								{
									text += "\\";
								}
								qtabItem3.Comment = text;
							}
							else
							{
								qtabItem3.Comment = qtabItem3.CurrentPath;
							}
							flag = true;
						}
						continue;
					}
				}
				if (list2[0].Comment.Length > 0)
				{
					flag = true;
					list2[0].Comment = string.Empty;
				}
			}
			if (flag)
			{
				this.Refresh();
			}
		}

		public void NotifyDragHover(Point pntMouse, bool fMove)
		{
			if (this.SingleRow && this.fNeedToDrawUpDown && this.upDown != null)
			{
				if (!fMove)
				{
					this.upDown.NotifyDragEnd();
					return;
				}
				Point point = base.PointToClient(pntMouse);
				if (base.Width - this.UPDOWN_WIDTH <= point.X && point.X < base.Width)
				{
					this.upDown.NotifyDragOver(pntMouse);
					return;
				}
				this.upDown.NotifyDragEnd();
			}
		}

		static Bitmap[] CreateTabImage()
		{
			try
			{
				if (File.Exists(Config.Path_TabImage))
				{
					using (FreeBitmap freeBitmap = new FreeBitmap(Config.Path_TabImage))
					{
						Size size = freeBitmap.Size;
						if (!size.IsEmpty)
						{
							int width = size.Width;
							int num = size.Height / 3;
							Bitmap[] array = new Bitmap[]
							{
								freeBitmap.Clone(new Rectangle(0, 0, width, num), PixelFormat.Format32bppArgb),
								freeBitmap.Clone(new Rectangle(0, num, width, num), PixelFormat.Format32bppArgb),
								freeBitmap.Clone(new Rectangle(0, num * 2, width, num), PixelFormat.Format32bppArgb)
							};
							if (string.Equals(PathString.GetExtension(Config.Path_TabImage), ".bmp", StringComparison.OrdinalIgnoreCase))
							{
								array[0].MakeTransparent(Color.Magenta);
								array[1].MakeTransparent(Color.Magenta);
								array[2].MakeTransparent(Color.Magenta);
							}
							return array;
						}
					}
				}
			}
			catch
			{
			}
			return null;
		}

		static Bitmap[] CreateTabCloseButtonImage()
		{
			try
			{
				if (File.Exists(Config.Path_TabCloseButtonImage))
				{
					using (FreeBitmap freeBitmap = new FreeBitmap(Config.Path_TabCloseButtonImage))
					{
						Size size = freeBitmap.Size;
						if (!size.IsEmpty && size.Height % 4 == 0)
						{
							int width = size.Width;
							int num = size.Height / 4;
							Bitmap[] array = new Bitmap[]
							{
								freeBitmap.Clone(new Rectangle(0, 0, width, num), PixelFormat.Format32bppArgb),
								freeBitmap.Clone(new Rectangle(0, num, width, num), PixelFormat.Format32bppArgb),
								freeBitmap.Clone(new Rectangle(0, num * 2, width, num), PixelFormat.Format32bppArgb),
								freeBitmap.Clone(new Rectangle(0, num * 3, width, num), PixelFormat.Format32bppArgb)
							};
							if (string.Equals(PathString.GetExtension(Config.Path_TabCloseButtonImage), ".bmp", StringComparison.OrdinalIgnoreCase))
							{
								array[0].MakeTransparent(Color.Magenta);
								array[1].MakeTransparent(Color.Magenta);
								array[2].MakeTransparent(Color.Magenta);
								array[3].MakeTransparent(Color.Magenta);
							}
							return array;
						}
					}
				}
			}
			catch
			{
			}
			return null;
		}

		static Bitmap CreateLockButtonImage()
		{
			try
			{
				if (File.Exists(Config.Path_TabLockImage))
				{
					using (FreeBitmap freeBitmap = new FreeBitmap(Config.Path_TabLockImage))
					{
						return freeBitmap.Clone();
					}
				}
			}
			catch
			{
			}
			return null;
		}

		public void SuspendTabLayout(bool fAnimation)
		{
			this.suspendCount++;
			this.lstMultiTabChanged.Clear();
			if (fAnimation && this.suspendCount == 1)
			{
				this.fAnimationsPending = this.Animation;
				this.sequentialAnimationCount = 0;
				this.sequentialAnimationEstimate = -1;
			}
		}

		public void ResumeTabLayout()
		{
			if (this.suspendCount > 0)
			{
				this.suspendCount--;
				if (this.suspendCount == 0)
				{
					this.fFrozen = false;
					this.fAnimationsPending = false;
					if (this.MultipleTabCountChanged != null && this.lstMultiTabChanged.Count > 0)
					{
						this.MultipleTabCountChanged(this, new QEventArgs(this.lstMultiTabChanged.ToArray()));
						this.lstMultiTabChanged.Clear();
					}
					this.LayoutTabItems();
					if (this.fEnsureActiveVisiblePending)
					{
						this.EnsureVisible(this.tabSelected);
						this.fEnsureActiveVisiblePending = false;
					}
					base.Invalidate();
					if (this.tabLayoutChangesPending != TabLayoutChanges.None)
					{
						this.FireTabLayoutChangedCore(this.tabLayoutChangesPending);
					}
				}
			}
		}

		public bool Frozen
		{
			get
			{
				return this.fFrozen;
			}
			set
			{
				if (this.fFrozen != value)
				{
					this.fFrozen = value;
					if (!this.fFrozen)
					{
						this.LayoutTabItems();
						this.fRowCountChangePending = false;
						base.Invalidate();
					}
				}
			}
		}

		public void SetContextMenuState(bool fShow, QTabItem tab)
		{
			this.fNowTabContextMenuStripShowing = fShow;
			if (tab != null)
			{
				this.indexContextMenued = this.tabCollection.IndexOf(tab);
				return;
			}
			this.indexContextMenued = -1;
		}

		public void SetPseudoHotIndex(int index)
		{
			int num = this.indexPseudoHot;
			this.indexPseudoHot = index;
			this.Refresh();
		}

		public void NotifySubFolderMenu(bool fShown)
		{
			if (!fShown)
			{
				this.indexSubFolderMenuShown = -1;
			}
			this.fSubFolderMenuVisible = fShown;
		}

		void DrawTab(Graphics g, Rectangle itemRct, int index, bool fHot, bool fVisualStyle)
		{
			if (this.fNowAnimating && index == this.noDrawIndexWhileAnimation)
			{
				return;
			}
			TabDrawingHelper.PushScaling(base.Scaling);
			RectangleF rectangleF = itemRct;
			RectangleF rectangleF2 = itemRct;
			QTabItem qtabItem = this.tabCollection[index];
			bool flag = this.indexSelected == index;
			bool flag2 = false;
			bool flag3 = false;
			bool inNightMode = QEnvironment.InNightMode;
			if (flag)
			{
				DrawingUtil.ShrinkFar(ref rectangleF, TabDrawingHelper.SELECTEDTAB_SHRINK_FAR, this.IsRightToLeft);
				rectangleF2.Height -= (float)TabDrawingHelper.SELECTEDTAB_TEXT_SHRINK_HEIGHT;
				DrawingUtil.ShrinkLeft(ref rectangleF2, TabDrawingHelper.TAB_TEXT_SHRINK_LEFT);
			}
			else
			{
				DrawingUtil.OffsetFar(ref rectangleF, TabDrawingHelper.UNSELECTEDTAB_OFFSET_FAR, this.IsRightToLeft);
				rectangleF.Y += (float)TabDrawingHelper.UNSELECTEDTAB_OFFSET_Y;
				DrawingUtil.ShrinkLeft(ref rectangleF2, TabDrawingHelper.TAB_TEXT_SHRINK_LEFT);
				rectangleF2.Y += (float)TabDrawingHelper.UNSELECTEDTAB_OFFSET_Y;
			}
			Size smallIconSize = Graphic.GetSmallIconSize(base.Scaling);
			int num = (this.ScaledTabHeight - smallIconSize.Height) / 2;
			int num2 = this.TabPaddingEnabled ? (this.IsRightToLeft ? this.ScaledPadding.Right : this.ScaledPadding.Left) : 0;
			int num3 = this.TabPaddingEnabled ? (this.IsRightToLeft ? this.ScaledPadding.Left : this.ScaledPadding.Right) : 0;
			this.DrawBackground(g, flag, fHot, rectangleF.Round(), qtabItem.HorizontalPosition, fVisualStyle, index, qtabItem);
			if (qtabItem.Group != null && qtabItem.Group.HasValidColor)
			{
				Graphic.DrawGroupColor(g, rectangleF.Round(), flag, qtabItem.Group.Color, false, this.fForceClassic, base.Scaling);
				flag3 = (Config.Get(Scts.TabGroupColor) < 2);
			}
			else
			{
				int color = TabColorRules.getColor(qtabItem.CurrentPath);
				if (color != -1)
				{
					Graphic.DrawGroupColor(g, rectangleF.Round(), flag, color, false, this.fForceClassic, base.Scaling);
				}
			}
			if (this.fNowAnimating && index == this.noDrawButBackgroundIndexWhileAnimation)
			{
				return;
			}
			if (this.fDrawIcon && Graphic.ImageList.Images.ContainsKey(qtabItem.ImageKey))
			{
				Rectangle rectangle = new RectangleF(rectangleF.X + (flag ? TabDrawingHelper.SELECTEDTAB_ICON_OFFSET_X : TabDrawingHelper.UNSELECTEDTAB_ICON_OFFSET_X) + (float)num2, rectangleF.Y + (float)num, (float)smallIconSize.Width, (float)smallIconSize.Height).Round();
				DrawingUtil.ShrinkLeft(ref rectangleF2, (float)smallIconSize.Width + TabDrawingHelper.TAB_TEXT_ICON_SHRINK_LEFT);
				flag2 = true;
				rectangle.Offset(Config.TabIconOffset);
				if ((this.fNowMouseIsOnIcon && this.indexMouseOnButtons == index) || this.indexSubFolderMenuShown == index)
				{
					if (this.fSubFolderMenuVisible && this.indexSubFolderMenuShown == index)
					{
						rectangle.X++;
						rectangle.Y++;
					}
					if (Config.Bool(Scts.TabSubDirMenuAreaExtended))
					{
						Rectangle rectangle2 = rectangle;
						rectangle2.Width = Math.Max(rectangle.Width + 4, itemRct.Width / 3);
						if (qtabItem.Row == this.lastIndexOfRow)
						{
							rectangle2.Height++;
						}
						Bitmap bitmap = this.imageCache[this.IsRightToLeft ? (inNightMode ? QTabControl.TabBmpCacheKey.IconBackgroundExLeft_rtl_Night : QTabControl.TabBmpCacheKey.IconBackgroundExLeft_rtl) : (inNightMode ? QTabControl.TabBmpCacheKey.IconBackgroundExLeft_Night : QTabControl.TabBmpCacheKey.IconBackgroundExLeft)];
						Bitmap bitmap2 = this.imageCache[this.IsRightToLeft ? (inNightMode ? QTabControl.TabBmpCacheKey.IconBackgroundEx_rtl_Night : QTabControl.TabBmpCacheKey.IconBackgroundEx_rtl) : (inNightMode ? QTabControl.TabBmpCacheKey.IconBackgroundEx_Night : QTabControl.TabBmpCacheKey.IconBackgroundEx)];
						if (itemRct.Height > 34)
						{
							int num4 = itemRct.Height - 34;
							int num5 = rectangle2.Height + 4 + num4;
							int num6 = rectangle2.Y - 2 - num4 / 2;
							if ((float)base.Dpi > 96f)
							{
								num5 -= 2;
								num6++;
							}
							Graphic.DrawImageWithSizingMargin(bitmap, g, new Padding(0, 2, 0, 2), new Rectangle(rectangle2.X - 2, num6, 2, num5).TranslateWorld(rectangleF.Round(), this.IsRightToLeft));
							Graphic.DrawImageWithSizingMargin(bitmap2, g, new Padding(0, 2, 0, 2), new Rectangle(rectangle2.X, num6, rectangle2.Width - 2, num5).TranslateWorld(rectangleF.Round(), this.IsRightToLeft));
						}
						else
						{
							g.DrawImage(bitmap, new Rectangle(rectangle2.X - 2, rectangle2.Y - 2, 2, rectangle2.Height + 4).TranslateWorld(rectangleF.Round(), this.IsRightToLeft));
							g.DrawImage(bitmap2, new Rectangle(rectangle2.X, rectangle2.Y - 2, rectangle2.Width - 2, rectangle2.Height + 4).TranslateWorld(rectangleF.Round(), this.IsRightToLeft));
						}
					}
					else
					{
						Rectangle rectangle3 = new Rectangle(rectangle.X - 2, rectangle.Y - 2, rectangle.Width + 4, rectangle.Height + 4).TranslateWorld(rectangleF.Round(), this.IsRightToLeft);
						if ((float)base.Dpi > 96f)
						{
							Graphic.DrawImageWithSizingMargin(this.imageCache[inNightMode ? QTabControl.TabBmpCacheKey.IconBackground_Night : QTabControl.TabBmpCacheKey.IconBackground], g, new Padding(2), rectangle3);
						}
						else
						{
							g.DrawImage(this.imageCache[inNightMode ? QTabControl.TabBmpCacheKey.IconBackground_Night : QTabControl.TabBmpCacheKey.IconBackground], rectangle3);
						}
					}
				}
				g.DrawImage(Graphic.ImageList.Images[qtabItem.ImageKey], rectangle.TranslateWorld(rectangleF.Round(), this.IsRightToLeft));
				if (Config.Bool(Scts.TabFolderIconDriveLetter) && !this.fNowAnimating)
				{
					string driveLetter = qtabItem.DriveLetter;
					if (driveLetter.Length > 0)
					{
						RectangleF rct = new RectangleF((float)(rectangle.X + 7), (float)(rectangle.Y + 6), (float)Graphic.ScaleBy(base.Scaling, 16), (float)Graphic.ScaleBy(base.Scaling, 16));
						Graphic.DrawDriveLetter(g, driveLetter, this.fontCache[QTabControl.TabFontCacheKey.DriveLetter], rct.TranslateWorld(rectangleF, this.IsRightToLeft).Round(), flag, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
					}
				}
			}
			else
			{
				DrawingUtil.ShrinkLeft(ref rectangleF2, TabDrawingHelper.TAB_TEXT_NOICON_SHRINK_LEFT);
			}
			if (qtabItem.Locked)
			{
				Bitmap bitmap3 = this.lockButtonImage ?? this.imageCache[QTabControl.TabBmpCacheKey.Lock];
				Size size = (this.lockButtonImage == null) ? Graphic.ScaleBy(base.Scaling, bitmap3.Size) : this.lockButtonImage.Size;
				RectangleF rct2 = new RectangleF(rectangleF.X + TabDrawingHelper.LOCKICON_OFFSET_X + (flag ? TabDrawingHelper.UNSELECTEDTAB_OFFSET_FAR : 0f) + (float)num2, rectangleF.Y + (float)num - 1f, (float)size.Width, (float)size.Height);
				if (!flag2)
				{
					rct2.Y += (float)(flag ? 0 : TabDrawingHelper.UNSELECTEDTAB_OFFSET_Y) + TabDrawingHelper.LOCKICON_OFFSET_Y;
					DrawingUtil.ShrinkLeft(ref rectangleF2, TabDrawingHelper.TAB_TEXT_LOCKICON_SHRINK_LEFT);
				}
				rct2.Offset(Config.TabLockButtonOffset);
				g.DrawImage(bitmap3, rct2.TranslateWorld(rectangleF, this.IsRightToLeft));
			}
			float tab_TEXT_MARGIN_HORIZONTAL = TabDrawingHelper.TAB_TEXT_MARGIN_HORIZONTAL;
			bool flag4 = qtabItem.Comment.Length > 0;
			if (this.fDrawCloseButton && !this.fCloseBtnOnHover && !this.fNowShowCloseBtnAlt)
			{
				rectangleF2.Width -= (float)this.CloseButtonSize.Width + tab_TEXT_MARGIN_HORIZONTAL;
			}
			rectangleF2.Offset(this.ScaledTabTextOffset);
			if (this.TabPaddingEnabled)
			{
				rectangleF2.Offset((float)this.ScaledPadding.Left, 0f);
				rectangleF2.Width -= (float)this.ScaledPadding.Horizontal;
			}
			float num7 = qtabItem.TitleTextSize.Width + tab_TEXT_MARGIN_HORIZONTAL;
			if (flag4)
			{
				num7 += qtabItem.SubTitleTextSize.Width + tab_TEXT_MARGIN_HORIZONTAL;
			}
			if (this.DrawNumber)
			{
				num7 += qtabItem.NumberTextSize.Width + tab_TEXT_MARGIN_HORIZONTAL;
			}
			float num8 = (this.tabTextAlignment == StringAlignment.Center) ? Math.Max((rectangleF2.Width - num7) / 2f, 0f) : 0f;
			rectangleF2.Height -= (float)((int)(((float)this.ScaledTabHeight - qtabItem.TitleTextSize.Height) / 2f));
			TextFormatFlags textFormatFlags = TabDrawingHelper.GDITextFormatFlags;
			if (this.IsRightToLeft)
			{
				textFormatFlags |= (TextFormatFlags.Right | TextFormatFlags.RightToLeft);
			}
			if (this.DrawNumber)
			{
				RectangleF rectangleF3 = new RectangleF(rectangleF2.X + tab_TEXT_MARGIN_HORIZONTAL, rectangleF2.Y - 1f, qtabItem.NumberTextSize.Width, rectangleF2.Height).TranslateWorld(rectangleF, this.IsRightToLeft);
				if (rectangleF3.Right < rectangleF.Right - (float)num3)
				{
					string text = string.Format("{0,2}:", index + 1);
					if (this.fVisualStyleStrict)
					{
						TextRenderer.DrawText(g, text, this.fontCache[QTabControl.TabFontCacheKey.SubText], rectangleF3.Round(), this.colorSet[1], textFormatFlags);
					}
					else if (this.fDrawShadow && !this.fNowAnimating)
					{
						QTabControl.DrawTextWithShadow(g, text, this.colorSet[1], this.colorSet[4], this.fontCache[QTabControl.TabFontCacheKey.SubText], rectangleF3, this.stringFormat);
					}
					else
					{
						g.DrawString(text, this.fontCache[QTabControl.TabFontCacheKey.SubText], this.brshInactv, rectangleF3, this.stringFormat);
					}
					DrawingUtil.ShrinkLeft(ref rectangleF2, (float)((int)rectangleF3.Width));
				}
			}
			RectangleF rectangleF4 = new RectangleF(rectangleF2.X + num8, rectangleF2.Y, Math.Min(qtabItem.TitleTextSize.Width + tab_TEXT_MARGIN_HORIZONTAL, rectangleF2.Width - num8), rectangleF2.Height).TranslateWorld(rectangleF, this.IsRightToLeft);
			if (rectangleF4.Width > 0f)
			{
				if (this.fVisualStyleStrict)
				{
					if (this.fDrawShadow && !this.fNowAnimating)
					{
						QTabControl.DrawTextWithShadowGDI(g, qtabItem.Text, flag ? this.colorSet[0] : this.colorSet[1], flag ? this.colorSet[3] : this.colorSet[4], this.GetFont(flag, qtabItem), rectangleF4.Round(), textFormatFlags);
					}
					else
					{
						Color foreColor;
						if (flag3)
						{
							foreColor = this.makeGroupedTextColor(ColorTranslator.FromWin32(qtabItem.Group.Color), flag, false);
						}
						else
						{
							foreColor = (flag ? this.colorSet[0] : this.colorSet[1]);
						}
						TextRenderer.DrawText(g, qtabItem.Text, this.GetFont(flag, qtabItem), rectangleF4.Round(), foreColor, textFormatFlags);
					}
				}
				else if (this.fDrawShadow && !this.fNowAnimating)
				{
					QTabControl.DrawTextWithShadow(g, qtabItem.Text, flag ? this.colorSet[0] : this.colorSet[1], flag ? this.colorSet[3] : this.colorSet[4], this.GetFont(flag, qtabItem), rectangleF4, this.stringFormat);
				}
				else
				{
					g.DrawString(qtabItem.Text, this.GetFont(flag, qtabItem), flag ? this.brshActive : this.brshInactv, rectangleF4, this.stringFormat);
				}
			}
			if (this.indexFocused == index)
			{
				Rectangle rectangle4 = rectangleF.Round();
				rectangle4.Inflate(-2, -1);
				rectangle4.Y++;
				rectangle4.Width--;
				ControlPaint.DrawFocusRectangle(g, rectangle4);
			}
			if (flag4 && rectangleF2.Width > qtabItem.TitleTextSize.Width)
			{
				RectangleF rectangleF5 = new RectangleF(rectangleF2.X + num8 + rectangleF4.Width, rectangleF2.Y - 1f, Math.Min(qtabItem.SubTitleTextSize.Width + tab_TEXT_MARGIN_HORIZONTAL, rectangleF2.Width - (qtabItem.TitleTextSize.Width + num8 + tab_TEXT_MARGIN_HORIZONTAL * 2f)), rectangleF2.Height).TranslateWorld(rectangleF, this.IsRightToLeft);
				if (rectangleF5.Width > 0f)
				{
					string text2 = (this.AutoSubText ? "@ " : ": ") + qtabItem.Comment;
					if (this.fVisualStyleStrict)
					{
						Color foreColor2;
						if (flag3 && !QEnvironment.InNightMode)
						{
							foreColor2 = this.makeGroupedTextColor(ColorTranslator.FromWin32(qtabItem.Group.Color), flag, true);
						}
						else
						{
							foreColor2 = this.colorSet[1];
						}
						TextRenderer.DrawText(g, text2, this.fontCache[QTabControl.TabFontCacheKey.SubText], rectangleF5.Round(), foreColor2, textFormatFlags);
					}
					else if (this.fDrawShadow && !this.fNowAnimating)
					{
						QTabControl.DrawTextWithShadow(g, text2, this.colorSet[1], this.colorSet[4], this.fontCache[QTabControl.TabFontCacheKey.SubText], rectangleF5, this.stringFormat);
					}
					else
					{
						g.DrawString(text2, this.fontCache[QTabControl.TabFontCacheKey.SubText], this.brshInactv, rectangleF5, this.stringFormat);
					}
				}
			}
			this.DrawCloseButton(g, index, fHot, qtabItem, flag);
			TabDrawingHelper.PopScaling();
		}

		Color makeGroupedTextColor(Color colorGroup, bool fSelected, bool fSubText = false)
		{
			if (Config.Get(Scts.TabGroupColor) == 1)
			{
				Color color = (fSelected && !fSubText) ? this.colorSet[0] : this.colorSet[1];
				if (Graphic.IsColorBrightEnough(colorGroup))
				{
					if (!Graphic.IsColorBrightEnough(color))
					{
						return color;
					}
					return Color.Black;
				}
				else
				{
					if (!Graphic.IsColorBrightEnough(color))
					{
						return Color.White;
					}
					return color;
				}
			}
			else
			{
				if (!fSelected)
				{
					return this.colorSet[1];
				}
				return this.colorSet[0];
			}
		}

		void DrawBackground(Graphics g, bool fSelected, bool fHot, Rectangle rctItem, TabHorizontalPosition horizontalPosition, bool fVisualStyle, int index, QTabItem tab)
		{
			if (this.fTryUseSkin && this.tabImages != null)
			{
				Bitmap bitmap;
				if (fSelected)
				{
					bitmap = this.tabImages[0];
				}
				else if (fHot || this.indexPseudoHot == index)
				{
					bitmap = this.tabImages[2];
				}
				else
				{
					bitmap = this.tabImages[1];
				}
				if (bitmap != null)
				{
					Graphic.DrawImageWithSizingMargin(bitmap, g, Config.TabImageSizingMargin, rctItem);
					return;
				}
			}
			int num = fSelected ? 0 : 1;
			if (fVisualStyle && !QEnvironment.InNightMode)
			{
				VisualStyleElementState state = fSelected ? VisualStyleElementState.Pressed : ((fHot || this.indexPseudoHot == index) ? VisualStyleElementState.Hot : VisualStyleElementState.Normal);
				bool flag = false;
				if (horizontalPosition != TabHorizontalPosition.Left)
				{
					if (horizontalPosition != TabHorizontalPosition.Right)
					{
						if (this.InitializeRendererMiddle((int)state))
						{
							this.rendererMiddle.DrawBackground(g, rctItem);
							flag = true;
						}
					}
					else if (this.InitializeRendererRight((int)state))
					{
						this.rendererRight.DrawBackground(g, rctItem);
						flag = true;
					}
				}
				else if (this.InitializeRendererLeft((int)state))
				{
					this.rendererLeft.DrawBackground(g, rctItem);
					flag = true;
				}
				if (flag)
				{
					if (fSelected && this.indexPseudoHot == index)
					{
						Graphic.DrawImageByColor(g, rctItem, Color.FromArgb(96, Color.LightSkyBlue), ToolStripRendererHelper.ImageCache[BmpCacheKey.GroupBackground]);
					}
					return;
				}
			}
			if (tab != null && tab.Group != null && tab.Group.HasValidColor && Config.Get(Scts.TabGroupColor) == 1)
			{
				using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(fSelected ? 255 : 192, ColorTranslator.FromWin32(tab.Group.Color))))
				{
					g.FillRectangle(solidBrush, rctItem);
					goto IL_1CD;
				}
			}
			Graphic.FillRectangleRTL(g, QEnvironment.InNightMode ? (fSelected ? ShellColors.Light : ShellColors.Default) : (QEnvironment.LaterThan10Beta17666 ? (fSelected ? Color.White : Color.FromArgb(240, 240, 240)) : SystemColors.Control), rctItem, QEnvironment.RightToLeft);
			IL_1CD:
			if (QEnvironment.LaterThan10Beta17666)
			{
				bool flag2 = tab != null && !this.IsRightToLeft && !fSelected && tab.HorizontalPosition != TabHorizontalPosition.Right && tab.Index != this.tabCollection.Count - 1;
				bool flag3 = tab != null && this.IsRightToLeft && !fSelected && tab.HorizontalPosition != TabHorizontalPosition.Left && tab.Index != this.tabCollection.Count - 1;
				using (Pen pen = new Pen(ShellColors.Tab))
				{
					g.DrawLine(pen, new Point(rctItem.X, rctItem.Y), new Point(rctItem.X + rctItem.Width - num, rctItem.Y));
					if (!flag3)
					{
						g.DrawLine(pen, new Point(rctItem.X, rctItem.Y), new Point(rctItem.X, rctItem.Y + rctItem.Height - 1));
					}
					if (!flag2)
					{
						g.DrawLine(pen, new Point(rctItem.X + rctItem.Width - num, rctItem.Y), new Point(rctItem.X + rctItem.Width - num, rctItem.Y + rctItem.Height - 1));
					}
				}
				return;
			}
			if (this.IsRightToLeft)
			{
				g.DrawLine(SystemPens.ControlLightLight, new Point(rctItem.X + 2, rctItem.Y), new Point(rctItem.X + rctItem.Width - 2 - num, rctItem.Y));
				g.DrawLine(SystemPens.ControlLightLight, new Point(rctItem.X + rctItem.Width - num - 1, rctItem.Y + 1), new Point(rctItem.X + rctItem.Width - num, rctItem.Y + 2));
				g.DrawLine(SystemPens.ControlDarkDark, new Point(rctItem.X, rctItem.Y + 2), new Point(rctItem.X, rctItem.Y + rctItem.Height - 1));
				g.DrawLine(SystemPens.ControlDark, new Point(rctItem.X + 1, rctItem.Y + 2), new Point(rctItem.X + 1, rctItem.Y + rctItem.Height - 1));
				g.DrawLine(SystemPens.ControlDarkDark, new Point(rctItem.X + 1, rctItem.Y + 1), new Point(rctItem.X, rctItem.Y + 2));
				g.DrawLine(SystemPens.ControlLightLight, new Point(rctItem.X + rctItem.Width - num, rctItem.Y + 2), new Point(rctItem.X + rctItem.Width - num, rctItem.Y + rctItem.Height - 1));
				g.DrawLine(SystemPens.ControlLightLight, new Point(rctItem.X + rctItem.Width - num - 1, rctItem.Y + 1), new Point(rctItem.X + rctItem.Width - num, rctItem.Y + 2));
			}
			else
			{
				g.DrawLine(SystemPens.ControlLightLight, new Point(rctItem.X + 2, rctItem.Y), new Point(rctItem.X + rctItem.Width - 2 - num, rctItem.Y));
				g.DrawLine(SystemPens.ControlLightLight, new Point(rctItem.X + 2, rctItem.Y), new Point(rctItem.X, rctItem.Y + 2));
				g.DrawLine(SystemPens.ControlLightLight, new Point(rctItem.X, rctItem.Y + 2), new Point(rctItem.X, rctItem.Y + rctItem.Height - 1));
				g.DrawLine(SystemPens.ControlDarkDark, new Point(rctItem.X + rctItem.Width - num, rctItem.Y + 2), new Point(rctItem.X + rctItem.Width - num, rctItem.Y + rctItem.Height - 1));
				g.DrawLine(SystemPens.ControlDark, new Point(rctItem.X + rctItem.Width - num - 1, rctItem.Y + 1), new Point(rctItem.X + rctItem.Width - num - 1, rctItem.Y + rctItem.Height - 1));
				g.DrawLine(SystemPens.ControlDarkDark, new Point(rctItem.X + rctItem.Width - num - 2, rctItem.Y), new Point(rctItem.X + rctItem.Width - num, rctItem.Y + 2));
			}
			if (fSelected)
			{
				using (Pen pen2 = new Pen(this.colorSet[2], 2f))
				{
					g.DrawLine(pen2, new Point(rctItem.X, rctItem.Y + rctItem.Height - 1), new Point(rctItem.X + rctItem.Width + 1, rctItem.Y + rctItem.Height - 1));
				}
			}
		}

		void DrawCloseButton(Graphics g, int index, bool fHot, QTabItem tab, bool fSelected)
		{
			if (this.fDrawCloseButton && (!this.fCloseBtnOnHover || fHot) && !this.fNowAnimating)
			{
				Rectangle closeButtonBounds = this.GetCloseButtonBounds(tab, fSelected);
				int type;
				if (this.fNowMouseIsOnCloseBtn && this.indexMouseOnButtons == index)
				{
					if (Control.MouseButtons == MouseButtons.Left)
					{
						type = 2;
					}
					else
					{
						type = 1;
					}
				}
				else if (this.fNowShowCloseBtnAlt || this.fCloseBtnOnHover)
				{
					type = 3;
				}
				else
				{
					type = 0;
				}
				g.DrawImage(this.MakeCloseButtonImage(type), closeButtonBounds);
			}
		}

		Bitmap MakeCloseButtonImage(int type)
		{
			if (this.closeButtonImages != null)
			{
				Bitmap bitmap = this.closeButtonImages[type];
				if (bitmap != null)
				{
					return bitmap;
				}
			}
			return this.imageStripCache[Graphic.SelectValueByScaling<ImageStripKey>(base.Scaling, ImageStripKey.TabCloseButton96, ImageStripKey.TabCloseButton120, ImageStripKey.TabCloseButton144)][type];
		}

		void DrawInsertion(Graphics g)
		{
			if (-1 < this.iInsertionPoint && this.iInsertionPoint < this.tabCollection.Count + 1)
			{
				bool flag = this.iInsertionPoint == this.tabCollection.Count;
				TabHorizontalPosition tabHorizontalPosition = this.IsRightToLeft ? TabHorizontalPosition.Right : TabHorizontalPosition.Left;
				QTabItem qtabItem = flag ? this.tabCollection[this.iInsertionPoint - 1] : this.tabCollection[this.iInsertionPoint];
				Rectangle bounds;
				Point point;
				if (!flag && !this.Overflow && qtabItem.HorizontalPosition == tabHorizontalPosition)
				{
					QTabItem tabMouseOn = this.GetTabMouseOn();
					if (qtabItem != tabMouseOn && tabMouseOn != null)
					{
						qtabItem = tabMouseOn;
						bounds = tabMouseOn.Bounds;
						point = new Point(this.IsRightToLeft ? bounds.Left : bounds.Right, bounds.Bottom);
					}
					else
					{
						bounds = qtabItem.Bounds;
						point = new Point(this.IsRightToLeft ? bounds.Right : bounds.Left, bounds.Bottom);
					}
				}
				else
				{
					bounds = qtabItem.Bounds;
					point = (flag ? new Point((this.IsRightToLeft ? bounds.Left : bounds.Right) + this.scrollWidth, bounds.Bottom) : new Point((this.IsRightToLeft ? bounds.Right : bounds.Left) + this.scrollWidth, bounds.Bottom));
				}
				ImageStrip imageStrip = this.imageStripCache[Graphic.SelectValueByScaling<ImageStripKey>(base.Scaling, ImageStripKey.Arrow96, ImageStripKey.Arrow120, ImageStripKey.Arrow144)];
				if (qtabItem.Row == this.lastIndexOfRow)
				{
					Bitmap bitmap = imageStrip[1];
					Size size = bitmap.Size;
					g.DrawImage(bitmap, new Rectangle(new Point(point.X - size.Width / 3, bounds.Top), bitmap.Size));
					return;
				}
				Bitmap bitmap2 = imageStrip[3];
				Size size2 = bitmap2.Size;
				g.DrawImage(bitmap2, new Rectangle(new Point(point.X - size2.Width / 3, point.Y - size2.Height / 2), bitmap2.Size));
			}
		}

		void DrawPlusButton(Graphics g, Rectangle rct)
		{
			TabDrawingHelper.PushScaling(base.Scaling);
			rct.Y += TabDrawingHelper.UNSELECTEDTAB_OFFSET_Y;
			if (this.fNowMouseIsOnPlusBtn && !this.fNowAnimating)
			{
				this.DrawBackground(g, false, this.fNowMouseIsOnPlusBtn, rct, TabHorizontalPosition.Left, !this.fForceClassic && Graphic.IsVisualStyleEnabled, -2, null);
			}
			Size size = Graphic.ScaleBy(base.Scaling, new Size(12, 12));
			g.DrawImage(Resources_Image.plugBtn96, new Rectangle(rct.X + (rct.Width - size.Width) / 2, rct.Y + (rct.Height - size.Height - TabDrawingHelper.UNSELECTEDTAB_OFFSET_Y) / 2, size.Width, size.Height));
			TabDrawingHelper.PopScaling();
		}

		static void DrawTextWithShadow(Graphics g, string txt, Color clrTxt, Color clrShdw, Font fnt, RectangleF rct, StringFormat sf)
		{
			RectangleF layoutRectangle = rct;
			RectangleF layoutRectangle2 = rct;
			RectangleF layoutRectangle3 = rct;
			layoutRectangle.Offset(1f, 1f);
			layoutRectangle2.Offset(2f, 0f);
			layoutRectangle3.Offset(1f, 2f);
			Color color = Color.FromArgb(192, clrShdw);
			Color color2 = Color.FromArgb(128, clrShdw);
			using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(64, clrShdw)))
			{
				g.DrawString(txt, fnt, solidBrush, layoutRectangle3, sf);
				solidBrush.Color = color2;
				g.DrawString(txt, fnt, solidBrush, layoutRectangle2, sf);
				solidBrush.Color = color;
				g.DrawString(txt, fnt, solidBrush, layoutRectangle, sf);
				solidBrush.Color = clrTxt;
				g.DrawString(txt, fnt, solidBrush, rct, sf);
			}
		}

		static void DrawTextWithShadowGDI(Graphics g, string txt, Color clrTxt, Color clrShdw, Font fnt, Rectangle rct, TextFormatFlags textFormatFlags)
		{
			Rectangle bounds = rct;
			bounds.Offset(1, 1);
			Color foreColor = Color.FromArgb(192, clrShdw);
			TextRenderer.DrawText(g, txt, fnt, bounds, foreColor, textFormatFlags);
			TextRenderer.DrawText(g, txt, fnt, rct, clrTxt, textFormatFlags);
		}

		void InvalidateTabsOnMouseMove(QTabItem tab, int index, Point pnt)
		{
			this.indexMouseOnButtons = index;
			if (tab != this.tabHot)
			{
				this.tabHot = tab;
				if (tab != null && !tab.Locked)
				{
					bool fSelected = index == this.indexSelected;
					if (this.fDrawCloseButton)
					{
						this.fNowMouseIsOnCloseBtn = this.HitTestOnButtons(tab, pnt, true, fSelected);
					}
					if (this.fDrawIcon && this.fShowSubFolderMenu)
					{
						this.fNowMouseIsOnIcon = this.HitTestOnButtons(tab, pnt, false, fSelected);
					}
				}
				else
				{
					this.fNowMouseIsOnCloseBtn = false;
					this.fNowMouseIsOnIcon = false;
				}
				if (this.PlusButton)
				{
					this.fNowMouseIsOnPlusBtn = (tab == null && this.HitTestOnPlustButton(pnt));
				}
				PInvoke.InvalidateRect(base.Handle, IntPtr.Zero, true);
				return;
			}
			if (tab != null)
			{
				bool fSelected2 = index == this.indexSelected;
				bool flag = false;
				if (this.fDrawCloseButton)
				{
					bool flag2 = this.HitTestOnButtons(tab, pnt, true, fSelected2);
					if (this.fNowMouseIsOnCloseBtn ^ flag2)
					{
						this.fNowMouseIsOnCloseBtn = (flag2 && !tab.Locked);
						flag = true;
					}
				}
				if (this.fDrawIcon && this.fShowSubFolderMenu)
				{
					bool flag3 = this.HitTestOnButtons(tab, pnt, false, fSelected2);
					if (this.fNowMouseIsOnIcon ^ flag3)
					{
						this.fNowMouseIsOnIcon = flag3;
						flag = true;
					}
				}
				if (flag)
				{
					PInvoke.InvalidateRect(base.Handle, IntPtr.Zero, true);
					return;
				}
			}
			else if (this.PlusButton)
			{
				bool flag4 = this.HitTestOnPlustButton(pnt);
				if (this.fNowMouseIsOnPlusBtn ^ flag4)
				{
					this.fNowMouseIsOnPlusBtn = flag4;
					PInvoke.InvalidateRect(base.Handle, IntPtr.Zero, true);
				}
			}
		}

		bool HitTestOnButtons(QTabItem tab, Point pntClient, bool fCloseButton, bool fSelected)
		{
			Rectangle bounds = tab.Bounds;
			if (fCloseButton)
			{
				return this.GetCloseButtonBounds(tab, fSelected).Contains(pntClient);
			}
			return this.GetFolderIconBounds(bounds, fSelected).Contains(pntClient);
		}

		bool HitTestOnPlustButton(Point pntClient)
		{
			Rectangle plusButtonBounds = this.PlusButtonBounds;
			if (this.fNeedToDrawUpDown)
			{
				plusButtonBounds.X += this.scrollWidth;
			}
			return plusButtonBounds.Contains(pntClient);
		}

		public void DrawTabDragImage(Graphics g, QTabItem tab, Size size)
		{
			this.DrawTab(g, new Rectangle(Point.Empty, size), tab.Index, false, !this.fForceClassic && Graphic.IsVisualStyleEnabled);
		}

		public Font GetTitleFontFor(QTabItem tab)
		{
			return this.GetFont(tab == this.SelectedTab, tab);
		}

		public int GetInsertionPoint()
		{
			return this.iInsertionPoint;
		}

		public bool ClearInsertion()
		{
			if (this.iInsertionPoint != -1)
			{
				this.iInsertionPoint = -1;
				base.Invalidate();
				return true;
			}
			return false;
		}

		public int InsertionPoint
		{
			get
			{
				return this.iInsertionPoint;
			}
			set
			{
				if (this.iInsertionPoint != value)
				{
					this.iInsertionPoint = value;
					base.Invalidate();
				}
			}
		}

		void upDown_UpDown(object sender, UpDownEventArgs e)
		{
			this.OnUpDownClicked(!e.Near ^ this.IsRightToLeft, 0);
		}

		void timerSuppressDoubleClick_Tick(object sender, EventArgs e)
		{
			this.timerSuppressDoubleClick.Enabled = false;
		}

		void OnTabInserted(QTabItem tab, int index)
		{
			if (index == 0 && !this.fInitialized)
			{
				this.fInitialized = true;
				this.tabSelected = tab;
			}
			else
			{
				if (index <= this.indexSelected)
				{
					this.indexSelected++;
				}
				if (this.Animation && this.ParentLayoutInit && (this.suspendCount == 0 || this.fAnimationsPending))
				{
					this.AnimateOnInsertion(tab, index);
					if (this.suspendCount > 0)
					{
						this.LayoutTabItems();
					}
				}
				this.OnTabCountChanged(tab, index, true);
				this.OnTabLayoutChanged(TabLayoutChanges.Count);
			}
			if (this.TabAdded != null)
			{
				this.TabAdded(this, new QEventArgs(tab, -1, false, TabControlAction.Selecting, false));
			}
		}

		void OnTabRemoving(QTabItem tab, int index)
		{
			if (base.Disposing || index == -1)
			{
				return;
			}
			if (this.Animation && (this.suspendCount == 0 || this.fAnimationsPending))
			{
				this.AnimateOnRemoval(tab, index);
			}
		}

		void OnTabRemoved(QTabItem tab, int index)
		{
			if (base.Disposing || index == -1)
			{
				return;
			}
			if (index == this.indexSelected)
			{
				this.indexSelected = -1;
			}
			else if (index < this.indexSelected)
			{
				this.indexSelected--;
			}
			if (this.Animation && this.suspendCount > 0 && this.fAnimationsPending)
			{
				this.LayoutTabItems();
			}
			this.OnTabCountChanged(tab, index, false);
			this.OnTabLayoutChanged(TabLayoutChanges.Count);
		}

		void OnTabCountChanged(QTabItem tab, int index, bool fAdded)
		{
			this.iInsertionPoint = -1;
			if (this.suspendCount == 0)
			{
				if (this.TabCountChanged != null)
				{
					this.TabCountChanged(this, new QEventArgs(tab, index, false, fAdded ? TabControlAction.Selected : TabControlAction.Deselected, false));
					return;
				}
			}
			else
			{
				this.lstMultiTabChanged.Add(tab);
			}
		}

		void AnimateRow(QTabItem tab, int offsetX)
		{
			List<QTabItem> list = this.lstRows[tab.Row];
			int num = tab.Column;
			if (num == list.Count - 1)
			{
				Rectangle bounds = list[num].Bounds;
				bounds.Width = offsetX;
				list[num].Bounds = bounds;
				return;
			}
			int num2 = list[num].Bounds.X + offsetX;
			num++;
			for (int i = num; i < list.Count; i++)
			{
				Rectangle bounds2 = list[i].Bounds;
				bounds2.X = num2;
				list[i].Bounds = bounds2;
				num2 += bounds2.Width;
			}
		}

		void AnimateOnInsertion(QTabItem tab, int index)
		{
			if (!this.fLayoutComplete)
			{
				return;
			}
			int num = 0;
			this.fNowAnimating = true;
			this.noDrawButBackgroundIndexWhileAnimation = index;
			try
			{
				int relevantTabs = 1;
				Rectangle bounds = tab.Bounds;
				if (0 < index)
				{
					QTabItem qtabItem = this.tabCollection[index - 1];
					bounds.X = qtabItem.Bounds.Right;
					bounds.Y = qtabItem.Bounds.Y;
					tab.Row = qtabItem.Row;
					tab.Column = qtabItem.Column + 1;
					this.lstRows[tab.Row].Insert(tab.Column, tab);
					relevantTabs = this.lstRows[tab.Row].Count - tab.Column;
				}
				else if (index == 0 && this.tabCollection.Count > 1)
				{
					bounds.Y = this.tabCollection[1].Bounds.Top;
					tab.Row = this.tabCollection[1].Row;
					this.lstRows[tab.Row].Insert(0, tab);
					relevantTabs = this.lstRows[tab.Row].Count;
				}
				else
				{
					if (this.lstRows.Count == 0)
					{
						this.lstRows.Add(new List<QTabItem>());
					}
					this.lstRows[0].Insert(0, tab);
				}
				bounds.Height = this.ScaledTabHeight;
				tab.Bounds = bounds;
				tab.Index = index;
				int num2 = this.CalculateWidth(tab);
				int num3 = this.fAnimationsPending ? QTabControl.MakeSeqConstAcceleration(this.sequentialAnimationEstimate, this.sequentialAnimationCount) : QTabControl.MakeAcceleration(num2, relevantTabs);
				for (int i = 0; i < num2; i++)
				{
					this.AnimateRow(tab, i);
					if (i % num3 == 0)
					{
						Rectangle scrolledBounds = tab.ScrolledBounds;
						this.Refresh2(new Rectangle(scrolledBounds.X - 1, scrolledBounds.Y, base.Width - scrolledBounds.X + 1, scrolledBounds.Height));
						num++;
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.fNowAnimating = false;
				this.noDrawButBackgroundIndexWhileAnimation = -1;
				if (this.fAnimationsPending)
				{
					this.sequentialAnimationCount++;
				}
				this.Refresh2(tab.ScrolledBounds);
			}
		}

		void AnimateOnRemoval(QTabItem tab, int index)
		{
			if (!this.fLayoutComplete)
			{
				return;
			}
			int num = 0;
			this.fNowAnimating = true;
			this.fNowAnimatingActiveClosing = (index == this.indexSelected && index != this.tabCollection.Count - 1);
			this.noDrawButBackgroundIndexWhileAnimation = index;
			try
			{
				if (!this.fAnimationsPending && index != this.tabCollection.Count - 1 && Config.TabAnimationFactor < 5)
				{
					this.noDrawIndexWhileAnimation = index;
					this.Refresh2(tab.ScrolledBounds);
					Thread.Sleep(QTabControl.MakeSleepTime());
				}
				int width = tab.Bounds.Width;
				int num2 = this.fAnimationsPending ? QTabControl.MakeSeqConstAcceleration(this.sequentialAnimationEstimate, this.sequentialAnimationCount) : QTabControl.MakeAcceleration(width, this.lstRows[tab.Row].Count - tab.Column);
				for (int i = width; i >= 0; i--)
				{
					this.AnimateRow(tab, i);
					if (i % num2 == 0)
					{
						Rectangle scrolledBounds = tab.ScrolledBounds;
						this.Refresh2(new Rectangle(scrolledBounds.X - 1, scrolledBounds.Y, base.Width - scrolledBounds.X + 1, scrolledBounds.Height));
						num++;
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				this.fNowAnimatingActiveClosing = (this.fNowAnimating = false);
				this.noDrawButBackgroundIndexWhileAnimation = -1;
				this.noDrawIndexWhileAnimation = -1;
				if (this.fAnimationsPending)
				{
					this.sequentialAnimationCount++;
				}
			}
		}

		void AnimateOnScroll(int newValue, int distance)
		{
			if (!this.fLayoutComplete)
			{
				return;
			}
			int num = 0;
			int num2 = newValue - this.scrollWidth;
			int num3 = QTabControl.MakeAcceleration((distance == 0) ? Math.Abs(num2) : distance, this.tabCollection.Count);
			if (num2 > 0)
			{
				for (int i = 0; i < num2; i++)
				{
					this.scrollWidth++;
					if (i % num3 == 0)
					{
						this.Refresh2();
						num++;
					}
				}
			}
			else
			{
				for (int j = 0; j < -num2; j++)
				{
					this.scrollWidth--;
					if (j % num3 == 0)
					{
						this.Refresh2();
						num++;
					}
				}
			}
			this.Refresh2();
		}

		void Refresh2()
		{
			this.Refresh2(Rectangle.Empty);
		}

		void Refresh2(Rectangle rct)
		{
			base.Invalidate(rct);
			base.Update();
		}

		public void SetSequentialEstimate(int estimate)
		{
			this.sequentialAnimationEstimate = estimate;
		}

		static int MakeAcceleration(int width, int relevantTabs)
		{
			int val = 1;
			if (width > 30)
			{
				val = (int)((double)width / (50.0 + (double)(-(double)Config.TabAnimationFactor) * 4.0));
			}
			return Math.Max(1, val) + Math.Max(0, relevantTabs - 1);
		}

		static int MakeSeqConstAcceleration(int initialEstimate, int c)
		{
			double num = 150.0;
			if (initialEstimate != -1)
			{
				double num2 = 1.0 + (double)(Config.TabAnimationFactor + 15) * 0.005;
				for (int i = 0; i < initialEstimate; i++)
				{
					num *= num2;
				}
			}
			int num3 = QTabControl.MakeAcceleration((int)num, 0);
			return Math.Min(50 + Config.TabAnimationFactor, num3 + c * c / 6);
		}

		static int MakeSleepTime()
		{
			return 50;
		}

		[Conditional("DEBUG")]
		void StartStopwatch()
		{
			if (this.swAnimation == null)
			{
				this.swAnimation = new Stopwatch();
			}
			this.swAnimation.Restart();
		}

		[Conditional("DEBUG")]
		void StopStopwatch()
		{
			if (this.swAnimation != null)
			{
				this.swAnimation.Stop();
			}
		}

		public QTabItem SelectedTab
		{
			get
			{
				if (-1 < this.indexSelected && this.indexSelected < this.tabCollection.Count)
				{
					return this.tabCollection[this.indexSelected];
				}
				return null;
			}
		}

		public int SelectedIndex
		{
			get
			{
				return this.indexSelected;
			}
			set
			{
				this.SelectTab(value);
			}
		}

		public int TabCount
		{
			get
			{
				return this.tabCollection.Count;
			}
		}

		public int RowCount
		{
			get
			{
				return this.lastIndexOfRow + 1;
			}
		}

		public QTabControl.QTabCollection Tabs
		{
			get
			{
				return this.tabCollection;
			}
		}

		public bool DrawFolderImage
		{
			get
			{
				return this.fDrawIcon;
			}
		}

		public bool AutoSubText { get; set; }

		public bool EnableCloseButton
		{
			get
			{
				return this.fDrawCloseButton;
			}
			set
			{
				this.fDrawCloseButton = value;
			}
		}

		public bool TabCloseButtonOnAlt
		{
			get
			{
				return this.fNowShowCloseBtnAlt;
			}
		}

		public bool TabCloseButtonOnHover
		{
			get
			{
				return this.fCloseBtnOnHover;
			}
		}

		public int TabOffset
		{
			get
			{
				if (this.Overflow)
				{
					return this.scrollWidth;
				}
				return 0;
			}
		}

		public Font SubTextFont
		{
			get
			{
				return this.fontCache[QTabControl.TabFontCacheKey.SubText];
			}
		}

		public bool DrawNumber { get; set; }

		public bool Animation { get; set; }

		public bool ParentLayoutInit { get; set; }

		bool Overflow
		{
			get
			{
				return this.SingleRow && this.fNeedToDrawUpDown;
			}
		}

		public bool IsRightToLeft
		{
			get
			{
				return this.fIsRightToLeft;
			}
			set
			{
				this.fIsRightToLeft = value;
				if (value)
				{
					this.stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
					return;
				}
				this.stringFormat.FormatFlags &= ~StringFormatFlags.DirectionRightToLeft;
			}
		}

		public Point DragStartPoint
		{
			get
			{
				return this.pntDragStart;
			}
		}

		public TabBarBase OwnerToolbar { get; set; }

		public bool PlusButton { get; set; }

		public Size CloseButtonSize { get; set; }

		public bool UseGDIRendering
		{
			get
			{
				return this.fVisualStyleStrict;
			}
		}

		protected override void OnDpiChanged(int oldDpi, int newDpi)
		{
			this.Font = new Font(this.Font.Name, Graphic.GetFontPixelSize((Config.TabFontSize == 0f) ? 9f : Config.TabFontSize, (float)newDpi / 96f), this.Font.Style, GraphicsUnit.Pixel);
			this.fontCache.Clear();
			this.SetTabsDirty();
			this.LayoutTabItems();
		}

		void SetTabsDirty()
		{
			this.tabCollection.ForEach(delegate(QTabItem t)
			{
				t.IsDirty = true;
			});
		}

		public int ScaledTabHeight
		{
			get
			{
				return Graphic.ScaleBy(base.Scaling, Config.TabHeight);
			}
		}

		public Padding ScaledPadding
		{
			get
			{
				return Graphic.ScaleBy(base.Scaling, Config.TabPadding);
			}
		}

		public Point ScaledTabTextOffset
		{
			get
			{
				return Graphic.ScaleBy(base.Scaling, Config.TabTextOffset);
			}
		}

		[Conditional("DEBUG")]
		public void Debug()
		{
		}

		QTabControl.QTabCollection tabCollection;

		QTabItem tabSelected;

		QTabItem tabDragSource;

		QTabItem tabHot;

		int indexSelected;

		int lastIndexOfRow;

		bool fRowCountChangedEventRequired;

		int indexPointedChangedLastRaised = -2;

		bool fInitialized;

		int indexMouseOnButtons = -1;

		bool fNowMouseIsOnCloseBtn;

		bool fNowMouseIsOnIcon;

		int indexSubFolderMenuShown = -1;

		bool fSubFolderMenuVisible;

		bool fNowShowCloseBtnAlt;

		int iInsertionPoint = -1;

		bool fNowMouseIsOnPlusBtn;

		bool fSuppressMouseUp;

		System.Windows.Forms.Timer timerSuppressDoubleClick;

		bool fNowTabContextMenuStripShowing;

		int indexPseudoHot = -1;

		int indexFocused = -1;

		int indexContextMenued = -1;

		Point pntDragStart;

		bool fTryUseSkin;

		bool fForceClassic;

		bool fVisualStyleStrict;

		bool fShowToolTips;

		bool fDrawIcon;

		bool fShowSubFolderMenu;

		bool fDrawCloseButton;

		bool fCloseBtnOnHover;

		bool fDrawShadow;

		bool fIsRightToLeft;

		QTabControl.TabSizeMode sizeMode;

		Color[] colorSet;

		StringAlignment tabTextAlignment;

		ResourceCache<QTabControl.TabBmpCacheKey, Bitmap> imageCache;

		ResourceCache<QTabControl.TabFontCacheKey, Font> fontCache;

		ResourceCache<ImageStripKey, ImageStrip> imageStripCache;

		Bitmap[] tabImages;

		Bitmap[] closeButtonImages;

		Bitmap lockButtonImage;

		VisualStyleRenderer rendererLeft;

		VisualStyleRenderer rendererMiddle;

		VisualStyleRenderer rendererRight;

		VisualStyleElement elementLeft = VisualStyleElement.Tab.TopTabItemLeftEdge.Normal;

		VisualStyleElement elementMiddle = VisualStyleElement.Tab.TopTabItem.Normal;

		VisualStyleElement elementRight = VisualStyleElement.Tab.TopTabItemRightEdge.Normal;

		SolidBrush brshActive;

		SolidBrush brshInactv;

		StringFormat stringFormat;

		Rectangle PlusButtonBounds;

		IContainer components;

		UpDownButtons upDown;

		bool fNeedToDrawUpDown;

		int scrollWidth;

		int scrolledIndex;

		bool fFirstOnPaint;

		IconToolTip toolTip;

		int indexTooltip = -1;

		int suspendCount;

		bool fEnsureActiveVisiblePending;

		const int THRESHOLD_EXPANDICONBGHEIGHT = 34;

		TRACKMOUSEEVENT trackMouseEvent;

		List<List<QTabItem>> lstRows = new List<List<QTabItem>>();

		bool fLayoutComplete;

		TabLayoutChanges tabLayoutChangesPending;

		bool fRowCountChangePending;

		bool fFrozen;

		List<QTabItem> lstMultiTabChanged = new List<QTabItem>();

		bool fNowAnimating;

		bool fAnimationsPending;

		bool fNowAnimatingActiveClosing;

		int noDrawButBackgroundIndexWhileAnimation = -1;

		int noDrawIndexWhileAnimation = -1;

		int sequentialAnimationCount;

		int sequentialAnimationEstimate = -1;

		Stopwatch swAnimation;

		public sealed class QTabCollection : List<QTabItem>
		{
			public QTabCollection(QTabControl owner)
			{
				this.owner = owner;
			}

			public new void Insert(int index, QTabItem tab)
			{
				if (index < 0)
				{
					index = 0;
				}
				if (index > base.Count)
				{
					index = base.Count;
				}
				base.Insert(index, tab);
				this.owner.OnTabInserted(tab, index);
				this.owner.Refresh();
			}

			public new void Add(QTabItem tab)
			{
				base.Add(tab);
				this.owner.OnTabInserted(tab, base.Count - 1);
				this.owner.Refresh();
			}

			public new bool Remove(QTabItem tab)
			{
				int index = base.IndexOf(tab);
				this.owner.OnTabRemoving(tab, index);
				bool flag = base.Remove(tab);
				if (flag)
				{
					this.owner.OnTabRemoved(tab, index);
				}
				this.owner.Refresh();
				return flag;
			}

			public new IEnumerator<QTabItem> GetEnumerator()
			{
				QTabItem[] tmpArr = base.ToArray();
				int num;
				for (int i = 0; i < tmpArr.Length; i = num + 1)
				{
					if (base.Contains(tmpArr[i]))
					{
						yield return tmpArr[i];
					}
					num = i;
				}
				yield break;
			}

			public void Swap(int indexSource, int indexDestination)
			{
				int selectedIndex = this.owner.SelectedIndex;
				int num = (indexSource > indexDestination) ? indexSource : indexDestination;
				int num2 = (indexSource > indexDestination) ? indexDestination : indexSource;
				QTabItem item = base[indexSource];
				base.Remove(item);
				base.Insert(indexDestination, item);
				if (num >= selectedIndex && selectedIndex >= num2)
				{
					if (num == selectedIndex)
					{
						if (num == indexSource)
						{
							this.owner.SelectedIndex = indexDestination;
						}
						else
						{
							QTabControl qtabControl = this.owner;
							int selectedIndex2 = qtabControl.SelectedIndex;
							qtabControl.SelectedIndex = selectedIndex2 - 1;
						}
					}
					else if (num2 < selectedIndex && selectedIndex < num)
					{
						if (num == indexSource)
						{
							QTabControl qtabControl2 = this.owner;
							int selectedIndex2 = qtabControl2.SelectedIndex;
							qtabControl2.SelectedIndex = selectedIndex2 + 1;
						}
						else
						{
							QTabControl qtabControl3 = this.owner;
							int selectedIndex2 = qtabControl3.SelectedIndex;
							qtabControl3.SelectedIndex = selectedIndex2 - 1;
						}
					}
					else if (num2 == selectedIndex)
					{
						if (num == indexSource)
						{
							QTabControl qtabControl4 = this.owner;
							int selectedIndex2 = qtabControl4.SelectedIndex;
							qtabControl4.SelectedIndex = selectedIndex2 + 1;
						}
						else
						{
							this.owner.SelectedIndex = indexDestination;
						}
					}
				}
				this.owner.Refresh();
				this.owner.OnTabLayoutChanged(TabLayoutChanges.ActivePosition);
			}

			QTabControl owner;
		}

		enum TabBmpCacheKey
		{
			IconBackground,
			IconBackgroundEx,
			IconBackgroundExLeft,
			IconBackgroundEx_rtl,
			IconBackgroundExLeft_rtl,
			IconBackground_Night,
			IconBackgroundEx_Night,
			IconBackgroundEx_rtl_Night,
			IconBackgroundExLeft_Night,
			IconBackgroundExLeft_rtl_Night,
			Lock
		}

		enum TabFontCacheKey
		{
			Regular,
			Bold,
			Italic,
			Underline = 4,
			Strikeout = 8,
			SubText = 256,
			DriveLetter = 512
		}

		enum TabBarRowType
		{
			MultipleActiveAtBottom,
			MultipleNormal,
			Single = 3
		}

		enum TabSizeMode
		{
			Auto,
			Fixed,
			Limited
		}
	}
}
