using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ToolStripEx : ToolStrip, IObjectWithDpi
	{
		public event MouseEventHandler BeforeMouseDown;

		public event MouseEventHandler AfterMouseDown;

		public event MouseEventHandler MouseUpEx;

		public event MouseEventHandler MouseMoveForStatusbar;

		public event PaintEventHandler AfterPaint;

		public event ToolStripItemClickedEventHandler SplitButtonClick;

		public event ToolStripItemEventHandler ItemAdding;

		public event ToolStripItemEventHandler ControlHostAdded;

		public event ToolStripItemEventHandler ControlHostRemoved;

		public ToolStripEx()
		{
			if (QEnvironment.RightToLeft)
			{
				this.RightToLeft = RightToLeft.Yes;
				this.rtlToolTipHelper = new ToolStripToolTipHelper(this);
			}
		}

		protected override void OnMouseMove(MouseEventArgs mea)
		{
			foreach (object obj in this.DisplayedItems)
			{
				ToolStripItem toolStripItem = (ToolStripItem)obj;
				if (toolStripItem.Visible)
				{
					ToolStripDropDownItem toolStripDropDownItem = toolStripItem as ToolStripDropDownItem;
					if (toolStripDropDownItem != null && toolStripDropDownItem.HasDropDownItems && toolStripDropDownItem.DropDown.Visible)
					{
						return;
					}
				}
			}
			if (this.RightToLeft == RightToLeft.Yes && this.fShowItemToolTIps && this.rtlToolTipHelper != null)
			{
				this.rtlToolTipHelper.OnMouseMove(mea.Location);
			}
			bool flag = false;
			ToolStripItem toolStripItem2 = null;
			IToolStripControlHostMouseEvents toolStripControlHostMouseEvents = null;
			if (this.controlHostCount > 0)
			{
				toolStripItem2 = base.GetItemAt(mea.Location);
				toolStripControlHostMouseEvents = (toolStripItem2 as IToolStripControlHostMouseEvents);
				if (toolStripControlHostMouseEvents != null)
				{
					flag = (ReflectionUtil.GetLastMouseActiveItem(this) != toolStripItem2);
				}
			}
			base.OnMouseMove(mea);
			if (flag)
			{
				toolStripControlHostMouseEvents.RaiseMouseEnter();
				ReflectionUtil.SetLastMouseActiveItem(this, toolStripItem2);
			}
			if (this.MouseMoveForStatusbar != null)
			{
				this.MouseMoveForStatusbar(this, mea);
			}
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			if (this.RightToLeft == RightToLeft.Yes && this.fShowItemToolTIps && this.rtlToolTipHelper != null)
			{
				this.rtlToolTipHelper.OnMouseLeave();
			}
			base.OnMouseLeave(e);
		}

		protected override void OnMouseDown(MouseEventArgs mea)
		{
			if (this.BeforeMouseDown != null)
			{
				this.BeforeMouseDown(this, mea);
			}
			base.OnMouseDown(mea);
			if (this.AfterMouseDown != null)
			{
				this.AfterMouseDown(this, mea);
			}
		}

		protected override void OnMouseUp(MouseEventArgs mea)
		{
			base.OnMouseUp(mea);
			if (this.MouseUpEx != null)
			{
				this.MouseUpEx(this, mea);
			}
		}

		protected override bool DefaultShowItemToolTips
		{
			get
			{
				return false;
			}
		}

		protected unsafe override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 33)
			{
				if (msg == 78)
				{
					if (this.rtlToolTipHelper != null)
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
				}
			}
			else if (513 == MCR.GET_Y_LPARAM(m.LParam))
			{
				base.WndProc(ref m);
				if (2 == (int)m.Result)
				{
					m.Result = (IntPtr)1;
				}
				return;
			}
			base.WndProc(ref m);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (this.iInsertionPoint > -1 && this.Items.Count > 0 && this.iInsertionPoint < this.Items.Count + 1)
			{
				Color color = QEnvironment.InNightMode ? ShellColors.Text : Color.Black;
				if (base.Orientation == Orientation.Horizontal)
				{
					int num;
					if (this.iInsertionPoint == this.Items.Count)
					{
						num = this.Items[this.Items.Count - 1].Bounds.Right;
					}
					else
					{
						int num2 = this.iInsertionPoint;
						ToolStripItem toolStripItem = null;
						while (-1 < num2 && (toolStripItem = this.Items[num2]).Placement == ToolStripItemPlacement.Overflow)
						{
							num2--;
						}
						if (QEnvironment.RightToLeft)
						{
							num = ((num2 == this.iInsertionPoint) ? toolStripItem.Bounds.Right : toolStripItem.Bounds.X);
						}
						else
						{
							num = ((num2 == this.iInsertionPoint) ? toolStripItem.Bounds.X : toolStripItem.Bounds.Right);
						}
					}
					if (this.iInsertionPoint == 0)
					{
						num++;
					}
					using (Pen pen = new Pen(color, 2f))
					{
						using (Pen pen2 = new Pen(color, 1f))
						{
							e.Graphics.DrawLine(pen, num, 2, num, base.Height - 2);
							e.Graphics.DrawLine(pen2, num - 3, 2, num + 2, 2);
							e.Graphics.DrawLine(pen2, num - 2, 3, num + 1, 3);
							e.Graphics.DrawLine(pen2, num - 3, base.Height - 2, num + 2, base.Height - 2);
							e.Graphics.DrawLine(pen2, num - 2, base.Height - 3, num + 1, base.Height - 3);
							goto IL_358;
						}
					}
				}
				int num3;
				if (this.iInsertionPoint == this.Items.Count)
				{
					num3 = this.Items[this.Items.Count - 1].Bounds.Bottom;
				}
				else
				{
					int num4 = this.iInsertionPoint;
					ToolStripItem toolStripItem2 = null;
					while (-1 < num4 && (toolStripItem2 = this.Items[num4]).Placement == ToolStripItemPlacement.Overflow)
					{
						num4--;
					}
					num3 = ((num4 == this.iInsertionPoint) ? toolStripItem2.Bounds.Y : toolStripItem2.Bounds.Bottom);
				}
				if (this.iInsertionPoint == 0)
				{
					num3++;
				}
				using (Pen pen3 = new Pen(color, 2f))
				{
					using (Pen pen4 = new Pen(color, 1f))
					{
						e.Graphics.DrawLine(pen3, 3, num3, base.Width - 2, num3);
						e.Graphics.DrawLine(pen4, 3, num3 - 3, 3, num3 + 2);
						e.Graphics.DrawLine(pen4, 4, num3 - 2, 4, num3 + 1);
						e.Graphics.DrawLine(pen4, base.Width - 2, num3 - 3, base.Width - 2, num3 + 2);
						e.Graphics.DrawLine(pen4, base.Width - 3, num3 - 2, base.Width - 3, num3 + 1);
					}
				}
			}
			IL_358:
			if (this.AfterPaint != null)
			{
				this.AfterPaint(this, e);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (this.rtlToolTipHelper != null)
			{
				this.rtlToolTipHelper.Dispose();
				this.rtlToolTipHelper = null;
			}
			base.Dispose(disposing);
		}

		protected override void OnItemAdded(ToolStripItemEventArgs e)
		{
			if (this.ItemAdding != null)
			{
				this.ItemAdding(this, e);
			}
			if (e.Item is IToolStripControlHostMouseEvents)
			{
				this.controlHostCount++;
				if (this.ControlHostAdded != null)
				{
					this.ControlHostAdded(this, e);
				}
			}
			base.OnItemAdded(e);
		}

		protected override void OnItemRemoved(ToolStripItemEventArgs e)
		{
			if (e.Item is IToolStripControlHostMouseEvents)
			{
				this.controlHostCount--;
				if (this.ControlHostRemoved != null)
				{
					this.ControlHostRemoved(this, e);
				}
			}
			base.OnItemRemoved(e);
		}

		public void HideToolTip()
		{
			if (base.ShowItemToolTips)
			{
				try
				{
					ReflectionUtil.UpdateToolTip(this, null);
					ReflectionUtil.MouseHoverTimer_Cancel(this);
					return;
				}
				catch (Exception)
				{
					return;
				}
			}
			if (this.ShowItemToolTipsEx && this.rtlToolTipHelper != null)
			{
				this.rtlToolTipHelper.OnMouseLeave();
			}
		}

		public void RaiseOnResize()
		{
			this.OnResize(EventArgs.Empty);
		}

		public void RaiseOnMouseLeave()
		{
			base.OnMouseLeave(EventArgs.Empty);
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
					this.Refresh();
				}
			}
		}

		public bool NotifyMouseWheel
		{
			get
			{
				return this.fNotifyMouseWheel;
			}
			set
			{
				this.fNotifyMouseWheel = value;
			}
		}

		public void OnSplitButtonClick(ToolStripItemClickedEventArgs e)
		{
			if (this.SplitButtonClick != null)
			{
				this.SplitButtonClick(this, e);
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

		public ToolStripItem SelectedItem
		{
			get
			{
				for (int i = 0; i < this.Items.Count; i++)
				{
					ToolStripItem toolStripItem = this.Items[i];
					if (toolStripItem.Selected)
					{
						return toolStripItem;
					}
				}
				return null;
			}
		}

		public bool SelectNextItem(bool fBack)
		{
			ToolStripItem selectedItem = this.SelectedItem;
			if (selectedItem == null)
			{
				if (this.DisplayedItems.Count > 0)
				{
					ToolStripItem firstEnabledItem = this.GetFirstEnabledItem(fBack ? (this.DisplayedItems.Count - 1) : 0, fBack);
					if (firstEnabledItem != null)
					{
						firstEnabledItem.Select();
						return true;
					}
				}
			}
			else
			{
				int num = this.DisplayedItems.IndexOf(selectedItem);
				if (num != -1)
				{
					ToolStripItem firstEnabledItem2 = this.GetFirstEnabledItem(fBack ? (num - 1) : (num + 1), fBack);
					if (firstEnabledItem2 != null)
					{
						firstEnabledItem2.Select();
						return true;
					}
				}
			}
			return false;
		}

		public bool OnUIActivate(bool fBack)
		{
			if (this.DisplayedItems.Count > 0)
			{
				ToolStripItem firstEnabledItem = this.GetFirstEnabledItem(fBack ? (this.DisplayedItems.Count - 1) : 0, fBack);
				if (firstEnabledItem != null)
				{
					base.Focus();
					firstEnabledItem.Select();
					return true;
				}
			}
			return false;
		}

		ToolStripItem GetFirstEnabledItem(int indexStart, bool fBack)
		{
			int i = indexStart;
			if (fBack)
			{
				while (i > -1)
				{
					if (this.DisplayedItems[i].Enabled)
					{
						return this.Items[i];
					}
					i--;
				}
			}
			else
			{
				while (i < this.DisplayedItems.Count)
				{
					if (this.DisplayedItems[i].Enabled)
					{
						return this.Items[i];
					}
					i++;
				}
			}
			return null;
		}

		public ToolStripItemCollection VisibleItems
		{
			get
			{
				return this.DisplayedItems;
			}
		}

		public bool Frozen { get; set; }

		public int Dpi
		{
			get
			{
				return DpiManager.GetDpiForControl(this);
			}
			set
			{
			}
		}

		public float Scaling
		{
			get
			{
				return (float)this.Dpi / 96f;
			}
		}

		bool fNotifyMouseWheel;

		int iInsertionPoint = -1;

		ToolStripToolTipHelper rtlToolTipHelper;

		bool fShowItemToolTIps;

		int controlHostCount;
	}
}
