using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class TableLayoutPanelEx : TableLayoutPanel
	{
		public event EventHandler<QEventArgs> ItemActivated;

		public event EventHandler<QEventArgs> SelectedItemChanged;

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

		public int MAX_BAR_HEIGHT
		{
			get
			{
				return Graphic.ScaleBy(this.Scaling, 130);
			}
		}

		float Scaling
		{
			get
			{
				DpiAwareForm parentForm = this.ParentForm;
				return (float)((parentForm != null) ? parentForm.Dpi : DpiManager.DefaultDpi) / 96f;
			}
		}

		public TableLayoutPanelEx()
		{
			this.DoubleBuffered = true;
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			Keys keys = keyData & Keys.KeyCode;
			if (keys != Keys.Return)
			{
				switch (keys)
				{
				case Keys.Space:
					this.KeyOperation = true;
					if (keyData.HasFlag(Keys.Control))
					{
						TableTabItem focuedItem = this.FocuedItem;
						if (focuedItem != null)
						{
							focuedItem.Selected = !focuedItem.Selected;
							focuedItem.Refresh();
							base.ScrollControlIntoView(focuedItem);
							this.previousItem = focuedItem;
						}
					}
					else if (keyData.HasFlag(Keys.Shift))
					{
						TableTabItem focuedItem2 = this.FocuedItem;
						if (focuedItem2 != null)
						{
							this.SelectFromPreviousItemTo(focuedItem2);
						}
					}
					return true;
				case Keys.Prior:
				case Keys.Next:
					break;
				case Keys.End:
					this.KeyOperation = true;
					if (base.Controls.Count > 0)
					{
						this.SelectedIndices = new List<int>
						{
							this.ItemCount - 1
						};
					}
					return true;
				case Keys.Home:
					this.KeyOperation = true;
					if (base.Controls.Count > 0)
					{
						this.SelectedIndices = new List<int>
						{
							0
						};
					}
					return true;
				case Keys.Left:
				case Keys.Up:
				case Keys.Right:
				case Keys.Down:
					this.KeyOperation = true;
					if (keyData.HasFlag(Keys.Control))
					{
						TableTabItem focuedItem3 = this.FocuedItem;
						if (focuedItem3 != null)
						{
							int num = focuedItem3.Index;
							num += ((keys == Keys.Up || (keys == Keys.Left ^ QEnvironment.RightToLeft)) ? -1 : 1);
							if (-1 < num && num < this.ItemCount)
							{
								base.Controls[num].Focus();
								base.ScrollControlIntoView(base.Controls[num]);
							}
						}
					}
					else if (keyData.HasFlag(Keys.Shift))
					{
						TableTabItem focuedItem4 = this.FocuedItem;
						if (focuedItem4 != null)
						{
							int num2 = focuedItem4.Index;
							num2 += ((keys == Keys.Up || (keys == Keys.Left ^ QEnvironment.RightToLeft)) ? -1 : 1);
							if (-1 < num2 && num2 < this.ItemCount)
							{
								base.Controls[num2].Focus();
								if (base.Controls[num2] == this.previousItem)
								{
									this.SelectedIndices = new List<int>
									{
										num2
									};
									base.ScrollControlIntoView(base.Controls[num2]);
								}
								else
								{
									this.SelectFromPreviousItemTo((TableTabItem)base.Controls[num2]);
								}
							}
						}
					}
					else
					{
						TableTabItem focuedItem5 = this.FocuedItem;
						if (focuedItem5 != null)
						{
							int num3 = focuedItem5.Index;
							num3 += ((keyData == Keys.Up || (keyData == Keys.Left ^ QEnvironment.RightToLeft)) ? -1 : 1);
							if (-1 < num3 && num3 < this.ItemCount)
							{
								this.SelectedIndices = new List<int>
								{
									num3
								};
								base.ScrollControlIntoView(base.Controls[num3]);
								this.previousItem = (TableTabItem)base.Controls[num3];
							}
						}
						else if (this.SelectedItems.Count > 0)
						{
							int num4 = this.SelectedItems[0].Index;
							num4 += ((keys == Keys.Up || (keys == Keys.Left ^ QEnvironment.RightToLeft)) ? -1 : 1);
							if (-1 < num4 && num4 < this.ItemCount)
							{
								this.SelectedIndices = new List<int>
								{
									num4
								};
								base.ScrollControlIntoView(base.Controls[num4]);
								this.previousItem = (TableTabItem)base.Controls[num4];
							}
						}
					}
					return true;
				default:
					if (keys == Keys.A)
					{
						this.KeyOperation = true;
						if ((keyData & Keys.Modifiers) == Keys.Control)
						{
							if (this.ItemCount > 0)
							{
								this.SelectedIndices = Enumerable.Range(0, this.ItemCount).ToList<int>();
							}
							return true;
						}
					}
					break;
				}
				return base.ProcessCmdKey(ref msg, keyData);
			}
			if (this.ItemActivated != null && this.SelectedIndices.Count > 0)
			{
				this.ItemActivated(this, new QEventArgs(null));
			}
			return true;
		}

		protected override void OnMouseWheel(MouseEventArgs e)
		{
			this.KeyOperation = false;
			base.OnMouseWheel(e);
		}

		public DpiAwareForm ParentForm { get; set; }

		public void AddItem(TableTabItem item)
		{
			base.SuspendLayout();
			item.MouseDown += this.item_MouseDown;
			item.MouseDoubleClick += this.item_MouseDoubleClick;
			item.Margin = Graphic.ScaleBy(this.ParentForm.Scaling, (this.ViewMode == TableLayoutPanelEx.TableViewMode.Bar) ? new Padding(2) : new Padding(2, 0, 0, 1));
			int count = base.Controls.Count;
			base.RowStyles.Insert(count, new RowStyle(SizeType.Absolute, Math.Min(item.Measure(), this.MaxItemHeight)));
			base.Controls.Add(item, 0, count);
			base.RowCount = base.Controls.Count + 1;
			base.ResumeLayout();
			for (int i = 0; i < base.Controls.Count; i++)
			{
				base.SetRow(base.Controls[i], i);
			}
			if (this.previousItem == null)
			{
				this.previousItem = item;
			}
		}

		public List<int> SelectedIndices
		{
			get
			{
				return (from item in base.Controls.OfType<TableTabItem>()
				where item.Selected
				select item.Index).ToList<int>();
			}
			set
			{
				this.SelectItems(value);
			}
		}

		void SelectItems(IList<int> indices)
		{
			bool flag = false;
			bool flag2 = false;
			base.SuspendLayout();
			for (int i = 0; i < base.Controls.Count; i++)
			{
				TableTabItem tableTabItem = (TableTabItem)base.Controls[i];
				if (indices.Contains(i))
				{
					flag |= !tableTabItem.Selected;
					flag2 = true;
					tableTabItem.SelectedInternal = true;
					if (indices.Count == 1)
					{
						tableTabItem.Focus();
					}
				}
				else
				{
					flag |= tableTabItem.Selected;
					flag2 = false;
					tableTabItem.SelectedInternal = false;
				}
			}
			base.ResumeLayout();
			this.Refresh();
			if (flag && this.SelectedItemChanged != null)
			{
				this.SelectedItemChanged(this, new QEventArgs(null, -1, false, flag2 ? TabControlAction.Selected : TabControlAction.Deselecting, false));
			}
		}

		public void RefreshRow(TableTabItem item)
		{
			int num = base.Controls.IndexOf(item);
			if (num > -1)
			{
				base.RowStyles[num].Height = Math.Min(item.Measure(), this.MaxItemHeight);
			}
		}

		public void RefreshRows()
		{
			base.SuspendLayout();
			for (int i = 0; i < base.Controls.Count; i++)
			{
				TableTabItem tableTabItem = (TableTabItem)base.Controls[i];
				tableTabItem.Margin = ((this.ViewMode == TableLayoutPanelEx.TableViewMode.Bar) ? new Padding(2) : new Padding(2, 0, 0, 1));
				base.RowStyles[i].Height = Math.Min(tableTabItem.Measure(), this.MaxItemHeight);
			}
			base.ResumeLayout();
		}

		public IList<TableTabItem> SelectedItems
		{
			get
			{
				return (from tti in base.Controls.OfType<TableTabItem>()
				where tti.Selected
				select tti).ToList<TableTabItem>();
			}
		}

		public IEnumerable<TableTabItem> Items
		{
			get
			{
				foreach (object obj in base.Controls)
				{
					yield return (TableTabItem)obj;
				}
				IEnumerator enumerator = null;
				yield break;
				yield break;
			}
		}

		public int ItemCount
		{
			get
			{
				return base.Controls.Count;
			}
		}

		public TableLayoutPanelEx.TableViewMode ViewMode { get; set; }

		float DefaultItemHeight
		{
			get
			{
				if (this.ViewMode != TableLayoutPanelEx.TableViewMode.Bar)
				{
					return this.DEFAULT_LIST_HEIGHT;
				}
				return this.DEFAULT_BAR_HEIGHT;
			}
		}

		float MaxItemHeight
		{
			get
			{
				if (this.ViewMode != TableLayoutPanelEx.TableViewMode.Bar)
				{
					return this.DEFAULT_LIST_HEIGHT;
				}
				return (float)this.MAX_BAR_HEIGHT;
			}
		}

		TableTabItem FocuedItem
		{
			get
			{
				return this.Items.FirstOrDefault((TableTabItem tti) => tti.Focused);
			}
		}

		void SelectFromPreviousItemTo(TableTabItem tti)
		{
			if (this.previousItem != null && tti != this.previousItem)
			{
				int num = Math.Min(this.previousItem.Index, tti.Index);
				int num2 = Math.Max(this.previousItem.Index, tti.Index);
				if (-1 < num && num != num2 && num2 < this.ItemCount)
				{
					this.SelectedIndices = Enumerable.Range(num, num2 - num + 1).ToList<int>();
					base.ScrollControlIntoView(tti);
				}
			}
		}

		void item_MouseDown(object sender, MouseEventArgs e)
		{
			TableTabItem tableTabItem = (TableTabItem)sender;
			if (Control.ModifierKeys.HasFlag(Keys.Control))
			{
				tableTabItem.Selected = !tableTabItem.Selected;
				this.previousItem = tableTabItem;
			}
			else if (Control.ModifierKeys.HasFlag(Keys.Shift))
			{
				this.SelectFromPreviousItemTo(tableTabItem);
			}
			else
			{
				int num = base.Controls.IndexOf(tableTabItem);
				if (num != -1)
				{
					this.SelectedIndices = new List<int>
					{
						num
					};
					base.ScrollControlIntoView(tableTabItem);
					this.previousItem = tableTabItem;
				}
			}
			this.KeyOperation = false;
		}

		void item_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			TableTabItem tableTabItem = (TableTabItem)sender;
			if (!tableTabItem.Disabled && e.Button == MouseButtons.Left && this.ItemActivated != null)
			{
				if (Control.ModifierKeys.HasFlag(Keys.Control))
				{
					tableTabItem.SelectedInternal = true;
				}
				this.ItemActivated(this, new QEventArgs(Control.ModifierKeys.HasFlag(Keys.Control) ? null : tableTabItem.Tab, -1, false, TabControlAction.Selecting, false));
			}
		}

		internal void OnItemSelected(TableTabItem tableTabItem)
		{
			int index = tableTabItem.Index;
			if (index != -1)
			{
				List<int> selectedIndices = this.SelectedIndices;
				if (!selectedIndices.Contains(index))
				{
					selectedIndices.Add(index);
					this.SelectItems(selectedIndices);
					base.ScrollControlIntoView(tableTabItem);
					tableTabItem.Focus();
				}
			}
		}

		internal void OnItemDeselected(TableTabItem tableTabItem)
		{
			int index = tableTabItem.Index;
			if (index != -1)
			{
				List<int> selectedIndices = this.SelectedIndices;
				if (selectedIndices.Remove(index))
				{
					this.SelectItems(selectedIndices);
					this.Refresh();
				}
			}
		}

		internal void OnWindowResized()
		{
			this.RefreshRows();
		}

		internal bool KeyOperation { get; set; }

		TableTabItem previousItem;

		internal enum TableViewMode
		{
			Bar,
			List
		}
	}
}
