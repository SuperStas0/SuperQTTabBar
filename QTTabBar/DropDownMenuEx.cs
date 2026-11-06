using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	class DropDownMenuEx : DropDownMenuBase
	{
		public event EventHandler<QCancelEventArgs> Renaming;

		public event EventHandler<QCancelEventArgs> Renamed;

		public event EventHandler BeforeAddItemsRangeVirtual;

		public event EventHandler<ItemRightClickedEventArgs> ItemRightClicked;

		public event EventHandler<ItemRightClickedEventArgs> ItemMiddleClicked;

		public event EventHandler<ToolStripItemClickedEventArgs> ReorderFinished;

		public event EventHandler MenuScroll;

		public event EventHandler<QMenuMouseEventArgs> MenuMouseMove;

		public event EventHandler<QMenuMouseEventArgs> MenuMouseDown;

		public event EventHandler<QMenuMouseEventArgs> MenuMouseUp;

		public event MouseEventHandler MenuDragMove;

		public event EventHandler MenuMouseUpBeforeDragStart;

		public event ToolStripItemClickedEventHandler DirectoryItemClicked;

		public DropDownMenuEx(IContainer container) : base(container)
		{
		}

		public DropDownMenuEx(IContainer container, bool respondModKeys, bool enableShiftKey) : base(container, respondModKeys, enableShiftKey)
		{
		}

		public DropDownMenuEx(IContainer container, bool respondModKeys, bool enableShiftKey, bool enableReorder) : base(container, respondModKeys, enableShiftKey)
		{
			this.fReorderEnabled = enableReorder;
		}

		public bool ReorderEnabled
		{
			get
			{
				return this.fReorderEnabled;
			}
			set
			{
				this.fReorderEnabled = value;
			}
		}

		public IList<string> ProhibitedKey
		{
			get
			{
				return this.lstProhibitedKeys;
			}
		}

		public bool DragStarted
		{
			get
			{
				return this.fDragStarted;
			}
			set
			{
				this.fDragStarted = value;
			}
		}

		public int SuppressStartIndex
		{
			set
			{
				this.indexSuppressStart = value;
			}
		}

		public bool SpaceKeyExecute
		{
			set
			{
				this.fSpaceKeyExecute = value;
			}
		}

		public bool SuppressMouseMoveOnce
		{
			set
			{
				this.fSuppressMouseMoveOnce = value;
			}
		}

		public bool CheckOnEdgeClick
		{
			set
			{
				this.fCheckOnEdgeClick = value;
			}
		}

		public bool CanScroll
		{
			get
			{
				return this.fEnableScroll && (this.fNowScrollButtonsRequired || this.fVirtualMode);
			}
		}

		public IntPtr ExplorerHandle { get; set; }

		public bool ContextMenuVisible { get; set; }

		public EventPack EventPack { get; set; }

		public TargetView TargetView { get; set; }

		public IncrementalSelector IncrementalSelector { get; set; }

		bool CanSwapWith(ToolStripItem itemDest)
		{
			foreach (string text in this.dicMenuItemGroup.Keys)
			{
				if (this.dicMenuItemGroup[text].Contains(this.tsiReordering))
				{
					return this.dicMenuItemGroup[text].Contains(itemDest) && !this.lstProhibitedKeys.Contains(text);
				}
			}
			return false;
		}

		protected void CancelClosingAncestors(bool fCancel, bool fClose)
		{
			this.fCancelClosingAncestors = fCancel;
			DropDownMenuEx dropDownMenuEx = null;
			if (base.OwnerItem != null && base.OwnerItem is ToolStripDropDownItem)
			{
				dropDownMenuEx = (base.OwnerItem.Owner as DropDownMenuEx);
			}
			if (!fCancel && fClose)
			{
				base.Close(ToolStripDropDownCloseReason.ItemClicked);
			}
			if (dropDownMenuEx != null)
			{
				dropDownMenuEx.CancelClosingAncestors(fCancel, fClose);
			}
		}

		void GetScrollButtons()
		{
			try
			{
				this.upButton = ReflectionUtil.UpDownScrollButton(this, true);
				this.downButton = ReflectionUtil.UpDownScrollButton(this, false);
			}
			catch
			{
			}
		}

		protected void ScrollMenu(bool fUp, int count)
		{
			this.fSuppressMouseMove_Scroll = true;
			this.fSuppressMouseMoveOnce = true;
			this.HideToolTip();
			base.SuspendLayout();
			int num = this.ScrollMenuCore(fUp, count);
			if (num < count && this.fVirtualMode)
			{
				this.ScrollMenuVirtual(fUp, count - num);
			}
			base.ResumeLayout();
			this.Refresh();
			this.fSuppressMouseMove_Scroll = false;
			if (this.MenuScroll != null)
			{
				this.MenuScroll(this, EventArgs.Empty);
			}
		}

		int ScrollMenuCore(bool fUp, int count)
		{
			if (count < 1)
			{
				return 0;
			}
			ToolStripControlHost toolStripControlHost = fUp ? this.upButton : this.downButton;
			if (toolStripControlHost != null && toolStripControlHost.Visible)
			{
				Control control = toolStripControlHost.Control;
				if (control != null && control.Enabled)
				{
					this.CloseChildDropDown();
					ReflectionUtil.ScrollInternal(this, fUp);
					for (int i = 1; i < count; i++)
					{
						if (!control.Enabled)
						{
							return i;
						}
						ReflectionUtil.ScrollInternal(this, fUp);
					}
					return count;
				}
			}
			return 0;
		}

		void CloseChildDropDown()
		{
			foreach (object obj in this.Items)
			{
				ToolStripMenuItem toolStripMenuItem = ((ToolStripItem)obj) as ToolStripMenuItem;
				if (toolStripMenuItem != null && toolStripMenuItem.HasDropDownItems && toolStripMenuItem.DropDown.Visible)
				{
					toolStripMenuItem.DropDown.Close(ToolStripDropDownCloseReason.AppFocusChange);
					break;
				}
			}
		}

		void HideToolTip()
		{
			if (base.ShowItemToolTips)
			{
				try
				{
					ReflectionUtil.UpdateToolTip(this, null);
					ReflectionUtil.MouseHoverTimer_Cancel(this);
				}
				catch (Exception)
				{
				}
			}
		}

		public void AddItem(ToolStripItem item, string key)
		{
			this.Items.Add(item);
			if (!this.dicMenuItemGroup.ContainsKey(key))
			{
				this.dicMenuItemGroup[key] = new List<ToolStripItem>();
			}
			this.dicMenuItemGroup[key].Add(item);
		}

		public void AddItemsRange(ToolStripItem[] items, string key)
		{
			this.Items.AddRange(items);
			if (!this.dicMenuItemGroup.ContainsKey(key))
			{
				this.dicMenuItemGroup[key] = new List<ToolStripItem>();
			}
			this.dicMenuItemGroup[key].AddRange(items);
		}

		public void InsertItem(int index, ToolStripItem item, string key)
		{
			this.Items.Insert(index, item);
			if (!this.dicMenuItemGroup.ContainsKey(key))
			{
				this.dicMenuItemGroup[key] = new List<ToolStripItem>();
			}
			this.dicMenuItemGroup[key].Add(item);
		}

		public void ItemsClear()
		{
			this.dicMenuItemGroup.Clear();
			this.Items.Clear();
		}

		public void UpdateToolTipEx(ToolStripMenuItem item)
		{
			try
			{
				if (base.ShowItemToolTips)
				{
					ToolTip toolTip = ReflectionUtil.ToolStrip_ToolTip(this);
					if (toolTip != null)
					{
						toolTip.Hide(this);
						toolTip.Active = false;
						ReflectionUtil.SetCurrentlyActiveTooltipItem(this, item);
						if (item != null && !string.IsNullOrEmpty(item.ToolTipText))
						{
							toolTip.Active = true;
							Point point = new Point(item.Bounds.Width / 2, item.Bounds.Top + 32);
							toolTip.Show(item.ToolTipText, this, point, toolTip.AutoPopDelay);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		public void ForceClose()
		{
			this.CancelClosingAncestors(false, true);
		}

		public void SetChildrenReorderEnabled(bool fEnabled)
		{
			this.fReorderEnabled = fEnabled;
			foreach (object obj in this.Items)
			{
				DropDownMenuEx.setChildrenReorderEnabledCore((ToolStripItem)obj, fEnabled);
			}
			if (this.fVirtualMode)
			{
				foreach (ToolStripItem tsi in this.stcVirtualItems_Top)
				{
					DropDownMenuEx.setChildrenReorderEnabledCore(tsi, fEnabled);
				}
				foreach (ToolStripItem tsi2 in this.stcVirtualItems_Bottom)
				{
					DropDownMenuEx.setChildrenReorderEnabledCore(tsi2, fEnabled);
				}
			}
		}

		static void setChildrenReorderEnabledCore(ToolStripItem tsi, bool fEnabled)
		{
			ToolStripMenuItem toolStripMenuItem = tsi as ToolStripMenuItem;
			if (toolStripMenuItem != null && !(toolStripMenuItem is DirectoryMenuItem) && toolStripMenuItem.HasDropDownItems)
			{
				DropDownMenuEx dropDownMenuEx = toolStripMenuItem.DropDown as DropDownMenuEx;
				if (dropDownMenuEx != null)
				{
					dropDownMenuEx.SetChildrenReorderEnabled(fEnabled);
				}
			}
		}

		public void UncheckChildren()
		{
			DropDownMenuEx.uncheckChildrenCore(this.Items);
			if (this.fVirtualMode)
			{
				DropDownMenuEx.uncheckChildrenCore(this.stcVirtualItems_Top);
				DropDownMenuEx.uncheckChildrenCore(this.stcVirtualItems_Bottom);
			}
		}

		static void uncheckChildrenCore(IEnumerable items)
		{
			foreach (object obj in items)
			{
				ToolStripMenuItem toolStripMenuItem = ((ToolStripItem)obj) as ToolStripMenuItem;
				if (toolStripMenuItem != null)
				{
					toolStripMenuItem.Checked = false;
					if (toolStripMenuItem.HasDropDownItems)
					{
						DropDownMenuEx dropDownMenuEx = toolStripMenuItem.DropDown as DropDownMenuEx;
						if (dropDownMenuEx != null)
						{
							dropDownMenuEx.UncheckChildren();
						}
					}
				}
			}
		}

		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg - 43 > 1 && msg != 279)
			{
				if (msg == 675)
				{
					if (this.fCancelClosingAncestors)
					{
						return;
					}
				}
			}
			else if (this.contextMenuMessageHandler != null && this.contextMenuMessageHandler.Handle(ref m))
			{
				return;
			}
			base.WndProc(ref m);
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			this.contextMenuMessageHandler = new ContextMenuMessageHandler(this);
			base.OnHandleCreated(e);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (this.tsRenamingItem != null && this.tsRenamingItem.Visible && this.tsRenamingItem.ToolStripMenuItem != null)
			{
				try
				{
					Rectangle imageRectangle = this.tsRenamingItem.ImageRectangle;
					imageRectangle.Y += this.tsRenamingItem.Bounds.Y + this.tsRenamingItem.Margin.Bottom;
					base.Renderer.DrawItemImage(new ToolStripItemImageRenderEventArgs(e.Graphics, this.tsRenamingItem, imageRectangle));
				}
				catch
				{
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			this.DisposeVirtual(true);
			base.Dispose(disposing);
		}

		protected override void OnOpening(CancelEventArgs e)
		{
			if (base.OwnerItem != null && (base.OwnerItem.IsDisposed || base.OwnerItem.Owner == null || base.OwnerItem.Owner.IsDisposed))
			{
				e.Cancel = true;
				return;
			}
			base.OnOpening(e);
		}

		protected override void OnClosing(ToolStripDropDownClosingEventArgs e)
		{
			this.HideToolTip();
			this.fSuppressMouseMove_Scroll = false;
			this.fReordered = false;
			this.fBlockItemAddRemove = false;
			this.tsiReordering = null;
			this.tsmiPreviousEdgeClicked = null;
			if (this.fCancelClosingAncestors)
			{
				e.Cancel = true;
			}
			base.OnClosing(e);
		}

		protected override void OnClosed(ToolStripDropDownClosedEventArgs e)
		{
			this.DragSourceItem = null;
			base.OnClosed(e);
		}

		protected override void OnLayout(LayoutEventArgs e)
		{
			base.OnLayout(e);
			if (this.fEnableScroll)
			{
				try
				{
					this.fNowScrollButtonsRequired = ReflectionUtil.RequiresScrollButtons(this);
					if (this.fNowScrollButtonsRequired && this.upButton == null)
					{
						this.GetScrollButtons();
					}
				}
				catch
				{
				}
			}
		}

		protected override void OnItemAdded(ToolStripItemEventArgs e)
		{
			if (!this.fBlockItemAddRemove)
			{
				base.OnItemAdded(e);
			}
		}

		protected override void OnItemRemoved(ToolStripItemEventArgs e)
		{
			if (!this.fBlockItemAddRemove)
			{
				base.OnItemRemoved(e);
			}
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.fSuppressMouseMove_Scroll)
			{
				return;
			}
			if (this.fDragStarted)
			{
				if (this.MenuDragMove != null)
				{
					this.MenuDragMove(this, e);
				}
				return;
			}
			if (this.fSuppressMouseMoveOnce)
			{
				this.fSuppressMouseMoveOnce = false;
				return;
			}
			if (this.fReorderEnabled && e.Button == MouseButtons.Left && this.tsiReordering != null)
			{
				ToolStripItem itemAt = base.GetItemAt(e.Location);
				if (itemAt != null && itemAt != this.tsiReordering)
				{
					if (this.CanSwapWith(itemAt))
					{
						int num = this.Items.IndexOf(itemAt);
						if (num != -1)
						{
							ToolStripDropDownItem toolStripDropDownItem = this.tsiReordering as ToolStripDropDownItem;
							if (toolStripDropDownItem != null && toolStripDropDownItem.DropDownItems.Count > 0)
							{
								toolStripDropDownItem.DropDown.Hide();
							}
							this.fBlockItemAddRemove = true;
							base.SuspendLayout();
							this.Items.Remove(this.tsiReordering);
							this.Items.Insert(num, this.tsiReordering);
							base.ResumeLayout();
							this.fBlockItemAddRemove = false;
							this.fReordered = true;
						}
					}
					else
					{
						this.fReordered = true;
					}
				}
			}
			base.OnMouseMove(e);
			if (this.MenuMouseMove != null)
			{
				this.MenuMouseMove(this, new QMenuMouseEventArgs(e, this));
			}
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (this.fReorderEnabled)
			{
				this.tsiReordering = base.GetItemAt(e.Location);
				if (this.tsiReordering != null && string.Equals(this.tsiReordering.GetType().ToString(), "System.Windows.Forms.ToolStripScrollButton"))
				{
					this.tsiReordering = null;
				}
				if (this.tsiReordering is ToolStripSeparator)
				{
					this.tsiReordering = null;
				}
			}
			base.OnMouseDown(e);
			if (this.MenuMouseDown != null)
			{
				this.MenuMouseDown(this, new QMenuMouseEventArgs(e, this));
			}
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (this.fReorderEnabled && this.fReordered && this.tsiReordering != null)
			{
				if (this.ReorderFinished != null)
				{
					this.ReorderFinished(this, new ToolStripItemClickedEventArgs(this.tsiReordering));
				}
				this.tsiReordering = null;
			}
			ToolStripItem itemAt = base.GetItemAt(e.Location);
			if (!this.fReordered && itemAt != null && !(itemAt is ToolStripSeparator))
			{
				if (e.Button == MouseButtons.Right)
				{
					PInvoke.ReleaseCapture();
					if (this.ItemRightClicked != null)
					{
						itemAt.Select();
						this.UpdateToolTipEx(null);
						ReflectionUtil.MouseHoverTimer_Cancel(this);
						this.fSuppressMouseMoveOnce = true;
						ToolStripMenuItem toolStripMenuItem = itemAt as ToolStripMenuItem;
						if (toolStripMenuItem != null && toolStripMenuItem.HasDropDownItems)
						{
							toolStripMenuItem.DropDown.Close(ToolStripDropDownCloseReason.AppFocusChange);
						}
						ItemRightClickedEventArgs itemRightClickedEventArgs = new ItemRightClickedEventArgs(itemAt, false, e.Location, null)
						{
							MessageHandlerObject = this.contextMenuMessageHandler
						};
						this.CancelClosingAncestors(true, false);
						this.fDragStarted = false;
						this.ContextMenuVisible = true;
						using (DropDownMenuEx.ShieldWindow shieldWindow = new DropDownMenuEx.ShieldWindow(base.Bounds.Location))
						{
							shieldWindow.Show();
							itemRightClickedEventArgs.ShieldWindow = shieldWindow.Handle;
							this.OnItemRightClicked(itemRightClickedEventArgs);
							this.ContextMenuVisible = false;
						}
						RightClickedPostProcess postProcess = itemRightClickedEventArgs.PostProcess;
						if (postProcess == RightClickedPostProcess.Close)
						{
							this.CancelClosingAncestors(false, false);
							base.Close(ToolStripDropDownCloseReason.ItemClicked);
							return;
						}
						if (postProcess != RightClickedPostProcess.CloseAll)
						{
							this.CancelClosingAncestors(false, false);
							base.SetActiveFromRoot();
							return;
						}
						this.CancelClosingAncestors(false, true);
						return;
					}
				}
				else
				{
					MouseEventArgs mea = e;
					if (itemAt is DesktopTool.TitleMenuItem)
					{
						mea = new MouseEventArgs(e.Button, e.Clicks, 0, e.Y, e.Delta);
					}
					base.OnMouseUp(mea);
					this.DragSourceItem = null;
					if (this.MenuMouseUp != null)
					{
						this.MenuMouseUp(this, new QMenuMouseEventArgs(e, this));
					}
					if (e.Button == MouseButtons.Middle)
					{
						this.OnItemMiddleClicked(new ItemRightClickedEventArgs(itemAt, false, e.Location, null));
						return;
					}
				}
			}
			else
			{
				this.fReordered = false;
			}
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.fDragStarted = false;
		}

		protected override void OnMouseWheel(MouseEventArgs e)
		{
			if (this.fEnableScroll && (this.fNowScrollButtonsRequired || this.fVirtualMode))
			{
				Point point = base.PointToScreen(e.Location);
				if (base.Bounds.Contains(point))
				{
					this.ScrollMenu(e.Delta > 0, 3);
				}
				else
				{
					Control control = Control.FromHandle(PInvoke.WindowFromPoint(point));
					if (control != null)
					{
						DropDownMenuEx dropDownMenuEx = control as DropDownMenuEx;
						if (dropDownMenuEx != null)
						{
							dropDownMenuEx.OnMouseWheel(e);
							return;
						}
					}
				}
			}
			base.OnMouseWheel(e);
		}

		protected override void OnItemClicked(ToolStripItemClickedEventArgs e)
		{
			if (this.fDragStarted)
			{
				this.fDragStarted = false;
				if (this.Items.IndexOf(e.ClickedItem) != this.indexSuppressStart)
				{
					if (this.MenuMouseUpBeforeDragStart != null)
					{
						this.MenuMouseUpBeforeDragStart(this, EventArgs.Empty);
					}
					return;
				}
				this.indexSuppressStart = -1;
			}
			if (this.fCheckOnEdgeClick)
			{
				ToolStripMenuItem toolStripMenuItem = e.ClickedItem as ToolStripMenuItem;
				if (toolStripMenuItem != null)
				{
					Rectangle rectangle = base.RectangleToScreen(e.ClickedItem.Bounds);
					int num = Graphic.ScaleBy(base.Scaling, RendererProvider.RequiresCheckMargin ? 31 : 25);
					if (QEnvironment.RightToLeft)
					{
						rectangle = new Rectangle(rectangle.Right - num, rectangle.Y, num, rectangle.Height);
					}
					else
					{
						rectangle.Width = num;
					}
					if (rectangle.Contains(Control.MousePosition))
					{
						toolStripMenuItem.Checked = !toolStripMenuItem.Checked;
						if (Control.ModifierKeys == Keys.Shift && this.tsmiPreviousEdgeClicked != null)
						{
							int num2 = this.Items.IndexOf(toolStripMenuItem);
							int num3 = this.Items.IndexOf(this.tsmiPreviousEdgeClicked);
							if (num2 != num3 && num2 != -1 && num3 != -1)
							{
								int num4 = Math.Min(num2, num3);
								int num5 = Math.Max(num2, num3);
								if (num5 < this.Items.Count)
								{
									bool @checked = toolStripMenuItem.Checked;
									for (int i = num4; i <= num5; i++)
									{
										ToolStripMenuItem toolStripMenuItem2 = this.Items[i] as ToolStripMenuItem;
										if (toolStripMenuItem2 != null)
										{
											toolStripMenuItem2.Checked = @checked;
										}
									}
								}
							}
						}
						this.tsmiPreviousEdgeClicked = toolStripMenuItem;
						return;
					}
				}
			}
			DirectoryMenuItem directoryMenuItem = e.ClickedItem as DirectoryMenuItem;
			if (directoryMenuItem != null)
			{
				if (this.DirectoryItemClicked != null)
				{
					this.DirectoryItemClicked(this, new ToolStripItemClickedEventArgs(directoryMenuItem));
					return;
				}
				if (directoryMenuItem.DropDownItems.Count == 0)
				{
					return;
				}
			}
			base.OnItemClicked(e);
		}

		protected virtual void OnItemRightClicked(ItemRightClickedEventArgs irea)
		{
			if (this.ItemRightClicked != null)
			{
				this.ItemRightClicked(this, irea);
			}
		}

		protected virtual void OnItemMiddleClicked(ItemRightClickedEventArgs e)
		{
			if (this.ItemMiddleClicked != null)
			{
				this.ItemMiddleClicked(this, e);
				base.Close(ToolStripDropDownCloseReason.ItemClicked);
			}
		}

		protected override void OnKeyUp(KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Apps)
			{
				if (this.ItemRightClicked == null)
				{
					goto IL_195;
				}
				using (IEnumerator enumerator = this.Items.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						ToolStripItem toolStripItem = (ToolStripItem)obj;
						if (toolStripItem.Selected)
						{
							ToolStripMenuItem toolStripMenuItem = toolStripItem as ToolStripMenuItem;
							if (toolStripMenuItem != null && toolStripMenuItem.HasDropDownItems)
							{
								toolStripMenuItem.DropDown.Close(ToolStripDropDownCloseReason.AppFocusChange);
							}
							this.CancelClosingAncestors(true, false);
							this.ContextMenuVisible = true;
							ItemRightClickedEventArgs itemRightClickedEventArgs = new ItemRightClickedEventArgs(toolStripItem, true, new Point(QEnvironment.RightToLeft ? (toolStripItem.Bounds.X - 4) : (toolStripItem.Bounds.Right - 4), toolStripItem.Bounds.Bottom), this)
							{
								MessageHandlerObject = this.contextMenuMessageHandler
							};
							this.OnItemRightClicked(itemRightClickedEventArgs);
							this.ContextMenuVisible = false;
							RightClickedPostProcess postProcess = itemRightClickedEventArgs.PostProcess;
							if (postProcess == RightClickedPostProcess.Close)
							{
								this.CancelClosingAncestors(false, false);
								base.Close(ToolStripDropDownCloseReason.ItemClicked);
								break;
							}
							if (postProcess != RightClickedPostProcess.CloseAll)
							{
								this.CancelClosingAncestors(false, false);
								break;
							}
							this.CancelClosingAncestors(false, true);
							break;
						}
					}
					goto IL_195;
				}
			}
			if (e.KeyCode == Keys.Space && this.fSpaceKeyExecute)
			{
				foreach (object obj2 in base.Items)
				{
					ToolStripItem toolStripItem2 = (ToolStripItem)obj2;
					if (toolStripItem2.Selected)
					{
						this.OnItemClicked(new ToolStripItemClickedEventArgs(toolStripItem2));
						return;
					}
				}
			}
			IL_195:
			base.OnKeyUp(e);
		}

		public override bool PreProcessMessage(ref Message msg)
		{
			if (this.fCancelClosingAncestors)
			{
				return false;
			}
			if (msg.Msg == 256)
			{
				Keys keys = (Keys)((long)msg.WParam);
				bool flag = WM.KeyMessageIsRepeat(msg.LParam);
				this.fKeyDownRepeat = flag;
				if (keys == Keys.Up || keys == Keys.Down || keys == Keys.Tab)
				{
					if (this.MenuScroll != null)
					{
						this.MenuScroll(this, EventArgs.Empty);
					}
					if (this.fVirtualMode)
					{
						bool fUp = keys == Keys.Up || (keys == Keys.Tab && (Control.ModifierKeys & Keys.Shift) == Keys.Shift);
						if (this.HandleArrowKeyVirtual(fUp))
						{
							return true;
						}
					}
				}
				else if (keys == Keys.F2 && this.Renamable && (this.tsRenamingItem == null || !this.tsRenamingItem.Focused))
				{
					if (!flag)
					{
						this.RenameItem(null);
					}
					return true;
				}
				int num = (int)(keys | Control.ModifierKeys | (Keys)1048576);
				if (num == Config.ShortcutKeys[176])
				{
					if (this.IncrementalSelector != null && !Config.Bool(Scts.IncrementalSearchOnMenuDisabled))
					{
						this.IncrementalSelector.Next(new DropDownIncrementalSelectionCollection(this));
					}
					return true;
				}
				if (num == Config.ShortcutKeys[175])
				{
					if (this.IncrementalSelector != null && !Config.Bool(Scts.IncrementalSearchOnMenuDisabled))
					{
						this.IncrementalSelector.Previous(new DropDownIncrementalSelectionCollection(this));
					}
					return true;
				}
				if (num == Config.ShortcutKeys[177])
				{
					if (this.IncrementalSelector != null && !Config.Bool(Scts.IncrementalSearchOnMenuDisabled))
					{
						this.IncrementalSelector.SelectAll(new DropDownIncrementalSelectionCollection(this));
					}
					return true;
				}
			}
			return base.PreProcessMessage(ref msg);
		}

		protected override bool ProcessCmdKey(ref Message m, Keys keyData)
		{
			return (keyData != Keys.Delete || !this.CurrentlyRenaming) && base.ProcessCmdKey(ref m, keyData);
		}

		protected override void OnPreviewKeyDown(PreviewKeyDownEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			if (keyCode != Keys.Return)
			{
				switch (keyCode)
				{
				case Keys.Prior:
				case Keys.Next:
					goto IL_134;
				case Keys.End:
				case Keys.Home:
					if (this.fVirtualMode)
					{
						this.ScrollEndVirtual(e.KeyCode == Keys.Home);
					}
					this.OnCommandKeyPressed((e.KeyCode == Keys.Home) ? this.Items[0] : this.Items[this.Items.Count - 1]);
					goto IL_196;
				case Keys.Left:
				case Keys.Right:
					if (!(QEnvironment.RightToLeft ^ e.KeyCode == Keys.Right) || base.OwnerItem is ToolStripDropDownButton)
					{
						goto IL_196;
					}
					using (IEnumerator enumerator = this.Items.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							ToolStripItem toolStripItem = (ToolStripItem)obj;
							if (toolStripItem.Selected)
							{
								if (toolStripItem is ToolStripMenuItem && !((ToolStripMenuItem)toolStripItem).HasDropDownItems)
								{
									e.IsInputKey = true;
								}
								return;
							}
						}
						goto IL_196;
					}
					break;
				case Keys.Up:
					goto IL_196;
				default:
					goto IL_196;
				}
			}
			if (this.fCancelClosingAncestors)
			{
				e.IsInputKey = true;
				return;
			}
			using (IEnumerator enumerator = this.Items.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj2 = enumerator.Current;
					ToolStripItem toolStripItem2 = (ToolStripItem)obj2;
					if (toolStripItem2.Selected)
					{
						QMenuItem qmenuItem = toolStripItem2 as QMenuItem;
						if (qmenuItem != null && qmenuItem.HasDropDownItems)
						{
							e.IsInputKey = true;
							toolStripItem2.PerformClick();
							break;
						}
						break;
					}
				}
				goto IL_196;
			}
			IL_134:
			this.HandlePageKeys(e.KeyCode);
			e.IsInputKey = true;
			return;
			IL_196:
			base.OnPreviewKeyDown(e);
		}

		protected override bool ProcessMnemonic(char charCode)
		{
			if (base.Visible && base.Enabled && !this.fCancelClosingAncestors)
			{
				if (this.IncrementalSelector != null && !Config.Bool(Scts.IncrementalSearchOnMenuDisabled) && Control.ModifierKeys == Keys.None && this.IncrementalSelector.Select(new DropDownIncrementalSelectionCollection(this), charCode, this.fKeyDownRepeat))
				{
					return true;
				}
				int num = 0;
				for (int i = 0; i < this.DisplayedItems.Count; i++)
				{
					if (this.DisplayedItems[i].Selected)
					{
						num = (this.fVirtualMode ? (this.stcVirtualItems_Top.Count + i) : i);
						break;
					}
				}
				int num2 = -1;
				int num3 = num;
				for (int j = 0; j < this.ItemsVirtual.Count; j++)
				{
					ToolStripItem toolStripItem = this.ItemsVirtual[num3];
					if (toolStripItem is ToolStripMenuItem && !string.IsNullOrEmpty(toolStripItem.Text) && toolStripItem.Enabled && (toolStripItem.DisplayStyle & ToolStripItemDisplayStyle.Text) == ToolStripItemDisplayStyle.Text && DropDownMenuEx.IsPseudoMnemonic(charCode, toolStripItem.Text))
					{
						if (num2 != -1)
						{
							if (num2 == num)
							{
								this.EnsureItemVisibleAndSelect(num3);
							}
							else
							{
								this.EnsureItemVisibleAndSelect(num2);
							}
							return true;
						}
						num2 = num3;
					}
					num3 = (num3 + 1) % this.ItemsVirtual.Count;
				}
				if (num2 != -1)
				{
					this.EnsureItemVisibleAndSelect(num2);
					return true;
				}
			}
			return false;
		}

		static bool IsPseudoMnemonic(char charCode, string text)
		{
			if (!string.IsNullOrEmpty(text))
			{
				char c = char.ToUpper(charCode, CultureInfo.CurrentCulture);
				if (char.ToUpper(text[0], CultureInfo.CurrentCulture) == c || char.ToLower(charCode, CultureInfo.CurrentCulture) == char.ToLower(text[0], CultureInfo.CurrentCulture))
				{
					return true;
				}
			}
			return false;
		}

		public void AddItemsRangeVirtual(ToolStripItem[] lstItems)
		{
			if (this.BeforeAddItemsRangeVirtual != null)
			{
				this.BeforeAddItemsRangeVirtual(this, EventArgs.Empty);
			}
			int count = this.Items.Count;
			if (count + lstItems.Length < 64)
			{
				this.Items.AddRange(lstItems);
				return;
			}
			this.fVirtualMode = true;
			if (this.stcVirtualItems_Top == null)
			{
				this.stcVirtualItems_Top = new Stack<ToolStripItem>();
				this.stcVirtualItems_Bottom = new Stack<ToolStripItem>();
			}
			if (count == 0)
			{
				ToolStripItem[] array = new ToolStripItem[64];
				for (int i = lstItems.Length - 1; i > -1; i--)
				{
					if (i < 64)
					{
						array[i] = lstItems[i];
					}
					else
					{
						this.stcVirtualItems_Bottom.Push(lstItems[i]);
					}
				}
				this.Items.AddRange(array);
				return;
			}
			List<ToolStripItem> list = new List<ToolStripItem>();
			ToolStripItem[] array2 = new ToolStripItem[Math.Max(0, 64 - count)];
			for (int j = lstItems.Length - 1; j > -1; j--)
			{
				if (j < 64 - count)
				{
					array2[j] = lstItems[j];
				}
				else
				{
					list.Add(lstItems[j]);
				}
			}
			list.AddRange(new Stack<ToolStripItem>(this.stcVirtualItems_Bottom));
			this.stcVirtualItems_Bottom = new Stack<ToolStripItem>(list);
			if (array2.Length != 0)
			{
				this.Items.AddRange(array2);
			}
		}

		public void ItemsClearVirtual()
		{
			this.Items.Clear();
			this.DisposeVirtual(false);
			this.fVirtualMode = false;
		}

		public void DisposeAllItems()
		{
			while (this.Items.Count > 0)
			{
				this.Items[0].Dispose();
			}
			this.DisposeVirtual(false);
			this.fVirtualMode = false;
		}

		public void EnsureItemVisibleAndSelect(int index)
		{
			if (this.fVirtualMode)
			{
				if (this.stcVirtualItems_Top.Count > index)
				{
					this.fBlockItemAddRemove = true;
					base.SuspendLayout();
					ToolStripItem toolStripItem = null;
					while (this.stcVirtualItems_Top.Count > index)
					{
						toolStripItem = this.stcVirtualItems_Top.Pop();
						this.Items.Insert(0, toolStripItem);
						if (this.Items.Count > 64)
						{
							ToolStripItem item = this.Items[this.Items.Count - 1];
							this.Items.RemoveAt(this.Items.Count - 1);
							this.stcVirtualItems_Bottom.Push(item);
						}
					}
					base.ResumeLayout();
					this.fBlockItemAddRemove = false;
					if (toolStripItem != null)
					{
						this.ChangeSelection(toolStripItem);
						return;
					}
				}
				else
				{
					if (this.stcVirtualItems_Top.Count + this.Items.Count > index)
					{
						this.ChangeSelection(this.Items[index - this.stcVirtualItems_Top.Count]);
						return;
					}
					if (this.stcVirtualItems_Top.Count + this.Items.Count + this.stcVirtualItems_Bottom.Count <= index)
					{
						throw new IndexOutOfRangeException();
					}
					this.fBlockItemAddRemove = true;
					base.SuspendLayout();
					ToolStripItem toolStripItem2 = null;
					int num = this.stcVirtualItems_Top.Count + this.Items.Count + this.stcVirtualItems_Bottom.Count;
					while (num - this.stcVirtualItems_Bottom.Count - 1 < index)
					{
						toolStripItem2 = this.stcVirtualItems_Bottom.Pop();
						this.Items.Add(toolStripItem2);
						if (this.Items.Count > 64)
						{
							ToolStripItem item2 = this.Items[0];
							this.Items.RemoveAt(0);
							this.stcVirtualItems_Top.Push(item2);
						}
					}
					base.ResumeLayout();
					this.fBlockItemAddRemove = false;
					if (toolStripItem2 != null)
					{
						this.ChangeSelection(toolStripItem2);
						return;
					}
				}
				return;
			}
			if (-1 < index && index < this.Items.Count)
			{
				this.ChangeSelection(this.Items[index]);
				return;
			}
			throw new IndexOutOfRangeException();
		}

		public IList<ToolStripItem> ItemsVirtual
		{
			get
			{
				if (this.fVirtualMode)
				{
					return new List<ToolStripItem>(this.stcVirtualItems_Top.Reverse<ToolStripItem>()).Concat(this.Items.OfType<ToolStripItem>().Concat(new List<ToolStripItem>(this.stcVirtualItems_Bottom))).ToList<ToolStripItem>();
				}
				return this.Items.OfType<ToolStripItem>().ToList<ToolStripItem>();
			}
		}

		public int ItemCount
		{
			get
			{
				if (this.fVirtualMode)
				{
					return this.stcVirtualItems_Top.Count + this.Items.Count + this.stcVirtualItems_Bottom.Count;
				}
				return this.Items.Count;
			}
		}

		public int GetSelectedItemIndexVirtual()
		{
			for (int i = 0; i < this.Items.Count; i++)
			{
				if (this.Items[i].Selected)
				{
					return i + (this.fVirtualMode ? this.stcVirtualItems_Top.Count : 0);
				}
			}
			return 0;
		}

		void DisposeVirtual(bool disposing)
		{
			if (this.stcVirtualItems_Top != null)
			{
				while (this.stcVirtualItems_Top.Count > 0)
				{
					this.stcVirtualItems_Top.Pop().Dispose();
				}
			}
			if (this.stcVirtualItems_Bottom != null)
			{
				while (this.stcVirtualItems_Bottom.Count > 0)
				{
					this.stcVirtualItems_Bottom.Pop().Dispose();
				}
			}
		}

		bool ScrollMenuVirtual(bool fUp, int count)
		{
			if ((fUp && this.stcVirtualItems_Top.Count == 0) || (!fUp && this.stcVirtualItems_Bottom.Count == 0))
			{
				return false;
			}
			this.fBlockItemAddRemove = true;
			this.CloseChildDropDown();
			for (int i = 0; i < count; i++)
			{
				if (fUp)
				{
					ToolStripItem item = this.Items[this.Items.Count - 1];
					this.Items.RemoveAt(this.Items.Count - 1);
					this.stcVirtualItems_Bottom.Push(item);
					ToolStripItem value = this.stcVirtualItems_Top.Pop();
					this.Items.Insert(0, value);
					if (this.stcVirtualItems_Top.Count == 0)
					{
						break;
					}
				}
				else
				{
					ToolStripItem item2 = this.Items[0];
					this.Items.RemoveAt(0);
					this.stcVirtualItems_Top.Push(item2);
					ToolStripItem value2 = this.stcVirtualItems_Bottom.Pop();
					this.Items.Add(value2);
					if (this.stcVirtualItems_Bottom.Count == 0)
					{
						break;
					}
				}
			}
			this.fBlockItemAddRemove = false;
			return true;
		}

		bool HandleArrowKeyVirtual(bool fUp)
		{
			int num = -1;
			for (int i = 0; i < this.Items.Count; i++)
			{
				if (this.Items[i].Selected)
				{
					num = i;
				}
			}
			if (num != -1)
			{
				bool flag = (fUp && this.stcVirtualItems_Top.Count == 0) || (!fUp && this.stcVirtualItems_Bottom.Count == 0);
				bool flag2 = (fUp && num == 0) || (!fUp && num == this.Items.Count - 1);
				bool flag3 = (fUp && -1 < num && num < 2) || (!fUp && -1 < num && num > this.Items.Count - 3);
				if (!fUp)
				{
					ToolStripItem toolStripItem = null;
					if (flag2)
					{
						if (flag)
						{
							this.ScrollEndVirtual(!fUp);
							this.Select(true, !fUp);
							return true;
						}
						this.fBlockItemAddRemove = true;
						base.SuspendLayout();
						ToolStripItem item = this.Items[0];
						this.Items.RemoveAt(0);
						this.stcVirtualItems_Top.Push(item);
						toolStripItem = this.stcVirtualItems_Bottom.Pop();
						this.Items.Add(toolStripItem);
						base.ResumeLayout();
						this.fBlockItemAddRemove = false;
					}
					if (toolStripItem == null)
					{
						toolStripItem = this.GetNextItem(this.Items[num], ArrowDirection.Down);
					}
					this.ChangeSelection(toolStripItem);
					return true;
				}
				if (flag3)
				{
					if (flag)
					{
						if (flag2)
						{
							this.ScrollEndVirtual(!fUp);
							this.Select(true, !fUp);
							return true;
						}
					}
					else
					{
						this.fBlockItemAddRemove = true;
						base.SuspendLayout();
						ToolStripItem item2 = this.Items[this.Items.Count - 1];
						this.Items.RemoveAt(this.Items.Count - 1);
						this.stcVirtualItems_Bottom.Push(item2);
						ToolStripItem value = this.stcVirtualItems_Top.Pop();
						this.Items.Insert(0, value);
						base.ResumeLayout();
						this.fBlockItemAddRemove = false;
					}
				}
			}
			return false;
		}

		void HandlePageKeys(Keys keys)
		{
			bool flag = keys == Keys.Prior;
			int num = -1;
			int num2 = -1;
			int height = base.Height;
			Rectangle displayRectangle = this.DisplayRectangle;
			for (int i = 0; i < this.Items.Count; i++)
			{
				if (num == -1)
				{
					if (this.Items[i].Bounds.Y >= displayRectangle.Y)
					{
						num = i;
					}
				}
				else if (displayRectangle.Bottom < this.Items[i].Bounds.Bottom)
				{
					num2 = i - 1;
					break;
				}
			}
			if (num2 == -1)
			{
				num2 = this.Items.Count - 1;
			}
			if (flag && num > -1 && !this.Items[num].Selected)
			{
				this.Items[num].Select();
				this.OnCommandKeyPressed(this.Items[num]);
				return;
			}
			if (!flag && num2 > -1 && !this.Items[num2].Selected)
			{
				this.Items[num2].Select();
				this.OnCommandKeyPressed(this.Items[num2]);
				return;
			}
			if (num != -1)
			{
				int num3 = num2 - num + 1;
				if (num3 > 0)
				{
					int num4 = flag ? (num - num3) : (num2 + num3);
					if (-1 < num4 && num4 < this.Items.Count)
					{
						this.ChangeSelection(this.Items[num4]);
						this.OnCommandKeyPressed(this.Items[num4]);
						return;
					}
					this.ScrollMenu(flag, num3);
				}
			}
			for (int j = 0; j < this.Items.Count; j++)
			{
				if (flag && this.Items[j].Bounds.Y >= displayRectangle.Y)
				{
					this.Items[j].Select();
					this.OnCommandKeyPressed(this.Items[j]);
					return;
				}
				if (!flag && displayRectangle.Bottom < this.Items[j].Bounds.Bottom)
				{
					if (j > 0)
					{
						this.Items[j - 1].Select();
						this.OnCommandKeyPressed(this.Items[j - 1]);
					}
					return;
				}
			}
			if (!flag)
			{
				this.Items[this.Items.Count - 1].Select();
				this.OnCommandKeyPressed(this.Items[this.Items.Count - 1]);
			}
		}

		void ScrollEndVirtual(bool fUp)
		{
			this.fBlockItemAddRemove = true;
			base.SuspendLayout();
			if (fUp)
			{
				while (this.stcVirtualItems_Top.Count > 0)
				{
					this.Items.Insert(0, this.stcVirtualItems_Top.Pop());
				}
				while (this.Items.Count > 64)
				{
					ToolStripItem item = this.Items[this.Items.Count - 1];
					this.Items.RemoveAt(this.Items.Count - 1);
					this.stcVirtualItems_Bottom.Push(item);
				}
			}
			else
			{
				List<ToolStripItem> list = new List<ToolStripItem>();
				while (this.stcVirtualItems_Bottom.Count > 0)
				{
					list.Add(this.stcVirtualItems_Bottom.Pop());
				}
				this.Items.AddRange(list.ToArray());
				while (this.Items.Count > 64)
				{
					ToolStripItem item2 = this.Items[0];
					this.Items.RemoveAt(0);
					this.stcVirtualItems_Top.Push(item2);
				}
			}
			base.ResumeLayout();
			this.Refresh();
			this.fBlockItemAddRemove = false;
		}

		void ChangeSelection(ToolStripItem tsi)
		{
			ReflectionUtil.ChangeSelection(this, tsi);
			ReflectionUtil.ClearAllSelectionsExcept(this, tsi);
		}

		protected ToolStripItem GetNextItemVirtual(int index, bool fForward, out bool fCurrentIsBottom)
		{
			fCurrentIsBottom = false;
			if (this.fVirtualMode)
			{
				if (fForward)
				{
					if (index != this.Items.Count - 1)
					{
						return this.Items[index + 1];
					}
					if (this.stcVirtualItems_Bottom != null && this.stcVirtualItems_Bottom.Count != 0)
					{
						return this.stcVirtualItems_Bottom.Peek();
					}
					fCurrentIsBottom = true;
					if (this.stcVirtualItems_Top == null || this.stcVirtualItems_Top.Count == 0)
					{
						return this.Items[0];
					}
					return new Stack<ToolStripItem>(this.stcVirtualItems_Top).Peek();
				}
				else
				{
					if (index != 0)
					{
						return this.Items[index - 1];
					}
					if (this.stcVirtualItems_Top != null && this.stcVirtualItems_Top.Count != 0)
					{
						return this.stcVirtualItems_Top.Peek();
					}
					if (this.stcVirtualItems_Bottom == null || this.stcVirtualItems_Bottom.Count == 0)
					{
						return this.Items[this.Items.Count - 1];
					}
					return new Stack<ToolStripItem>(this.stcVirtualItems_Bottom).Peek();
				}
			}
			else if (fForward)
			{
				if (index == this.Items.Count - 1)
				{
					fCurrentIsBottom = true;
					return this.Items[0];
				}
				return this.Items[index + 1];
			}
			else
			{
				if (index == 0)
				{
					return this.Items[this.Items.Count - 1];
				}
				return this.Items[index - 1];
			}
		}

		protected virtual void OnCommandKeyPressed(ToolStripItem itemToSelect)
		{
		}

		public bool RenameItem(QMenuItem qmi)
		{
			if (this.Renamable && this.Renaming != null)
			{
				if (qmi != null)
				{
					if (this.CurrentlyRenaming)
					{
						this.tsRenamingItem.Commit();
					}
					base.SelectItem(qmi);
				}
				else
				{
					qmi = (base.GetSelectedItem() as QMenuItem);
				}
				if (qmi != null)
				{
					QCancelEventArgs qcancelEventArgs = new QCancelEventArgs(qmi);
					this.Renaming(this, qcancelEventArgs);
					if (!qcancelEventArgs.Cancel)
					{
						int num = this.Items.IndexOf(qmi);
						this.CancelClosingAncestors(true, false);
						if (this.tsRenamingItem == null)
						{
							this.tsRenamingItem = new ToolStripTextBoxLabel();
							this.tsRenamingItem.AutoSize = false;
							this.tsRenamingItem.NameChanged += this.tstblRenamingItem_NameChanged;
						}
						this.tsRenamingItem.Size = new Size(base.Width - Graphic.ScaleBy(base.Scaling, RendererProvider.RequiresCheckMargin ? 67 : 61), qmi.Height);
						this.tsRenamingItem.Font = this.Font;
						this.tsRenamingItem.SetMenuItem(qcancelEventArgs.DisplayName, qmi);
						this.tsRenamingItem.Margin = new Padding(ToolStripTextBoxLabel.GetLeftMargin(base.Scaling), (num != 0) ? -1 : 0, 0, (num != 0) ? 1 : 0);
						base.SuspendLayout();
						this.Items.RemoveAt(num);
						this.Items.Insert(num, this.tsRenamingItem);
						base.ResumeLayout();
						base.SelectItem(this.tsRenamingItem);
						return true;
					}
				}
			}
			return false;
		}

		void tstblRenamingItem_NameChanged(object sender, CancelEventArgs e)
		{
			if (e.Cancel)
			{
				this.CancelClosingAncestors(false, false);
				return;
			}
			QMenuItem qmenuItem = this.tsRenamingItem.ToolStripMenuItem as QMenuItem;
			if (qmenuItem != null && this.Renamed != null)
			{
				QCancelEventArgs qcancelEventArgs = new QCancelEventArgs(qmenuItem);
				qcancelEventArgs.DisplayName = this.tsRenamingItem.Text;
				this.Renamed(this, qcancelEventArgs);
				e.Cancel = qcancelEventArgs.Cancel;
				if (!qcancelEventArgs.Cancel)
				{
					this.CancelClosingAncestors(false, false);
				}
				return;
			}
			e.Cancel = true;
		}

		public bool Renamable { get; set; }

		public bool CurrentlyRenaming
		{
			get
			{
				return this.tsRenamingItem != null && this.tsRenamingItem.Visible && this.tsRenamingItem.Focused && this.tsRenamingItem.Selected;
			}
		}

		public bool TryRemoveItem(QMenuItem qmi, string message, string title, BitVectorArray.Section sectionNoDialog, Action<QMenuItem> itemRemoveInvoker, bool fNoFocus)
		{
			PInvoke.SetWindowPos(base.Handle, W32.HWND_NOTOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
			try
			{
				IntPtr hwndOwner = (this.ExplorerHandle != IntPtr.Zero) ? this.ExplorerHandle : base.Handle;
				if (Config.Bool(sectionNoDialog) || 6 == (int)MessageForm.Show(hwndOwner, message, title, MessageBoxIcon.Question, -1, sectionNoDialog))
				{
					itemRemoveInvoker(qmi);
					qmi.Dispose();
					return true;
				}
			}
			finally
			{
				PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
				if (!fNoFocus)
				{
					this.RestoreKeyFocus();
				}
			}
			return false;
		}

		void RestoreKeyFocus()
		{
			Stack<DropDownMenuEx> stack = new Stack<DropDownMenuEx>();
			stack.Push(this);
			DropDownMenuEx dropDownMenuEx = this;
			do
			{
				ToolStripMenuItem toolStripMenuItem = dropDownMenuEx.OwnerItem as ToolStripMenuItem;
				if (toolStripMenuItem != null)
				{
					dropDownMenuEx = (toolStripMenuItem.Owner as DropDownMenuEx);
					if (dropDownMenuEx != null)
					{
						stack.Push(dropDownMenuEx);
					}
				}
				else
				{
					dropDownMenuEx = null;
				}
			}
			while (dropDownMenuEx != null);
			while (stack.Count > 0)
			{
				stack.Pop().Show();
			}
		}

		public QMenuItem DragSourceItem { get; set; }

		public Point DragStartPoint { get; set; }

		public IntPtr DragParentWindow { get; set; }

		ToolStripItem tsiReordering;

		ToolStripMenuItem tsmiPreviousEdgeClicked;

		bool fReordered;

		protected bool fBlockItemAddRemove;

		bool fDragStarted;

		bool fSuppressMouseMoveOnce;

		protected bool fSuppressMouseMove_Scroll;

		bool fCancelClosingAncestors;

		int indexSuppressStart = -1;

		bool fKeyDownRepeat;

		Dictionary<string, List<ToolStripItem>> dicMenuItemGroup = new Dictionary<string, List<ToolStripItem>>();

		List<string> lstProhibitedKeys = new List<string>();

		ContextMenuMessageHandler contextMenuMessageHandler;

		bool fCheckOnEdgeClick;

		bool fReorderEnabled = true;

		bool fSpaceKeyExecute;

		bool fEnableScroll = true;

		bool fNowScrollButtonsRequired;

		ToolStripControlHost upButton;

		ToolStripControlHost downButton;

		const int COUNT_SCROLL = 3;

		ToolStripTextBoxLabel tsRenamingItem;

		bool fVirtualMode;

		Stack<ToolStripItem> stcVirtualItems_Top;

		Stack<ToolStripItem> stcVirtualItems_Bottom;

		const int VIRTUAL_MIN_THRESHOLDITEMSCOUNT = 64;

		const int VIRTUAL_MAX_CONTAINEDITEMSCOUNT = 64;

		sealed class ShieldWindow : Form
		{
			public ShieldWindow(Point pntDropDown)
			{
				this.BackColor = Color.White;
				base.FormBorderStyle = FormBorderStyle.None;
				base.ShowInTaskbar = false;
				this.Text = "DropDownShieldWindow";
				base.TransparencyKey = this.BackColor;
				PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, pntDropDown.X, pntDropDown.Y, 0, 0, SWP.NOACTIVATE);
			}

			protected override bool ShowWithoutActivation
			{
				get
				{
					return true;
				}
			}
		}
	}
}
