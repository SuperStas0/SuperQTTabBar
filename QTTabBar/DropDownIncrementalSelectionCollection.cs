using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class DropDownIncrementalSelectionCollection : IIncrementalSelectionCollection
	{
		public DropDownIncrementalSelectionCollection(DropDownMenuEx dropDown)
		{
			this.dropDown = dropDown;
			this.items = dropDown.ItemsVirtual;
		}

		public int Count
		{
			get
			{
				return this.dropDown.ItemCount;
			}
		}

		public int FocusedItem
		{
			get
			{
				return this.dropDown.GetSelectedItemIndexVirtual();
			}
		}

		public IIncrementalSelectionItem Item(int index)
		{
			return new DropDownIncrementalSelectionCollection.DropDownIncrementalSelectionItem(this, index);
		}

		public void ClearSelection()
		{
			ReflectionUtil.ClearAllSelectionsExcept(this.dropDown, null);
			this.items.OfType<ToolStripMenuItem>().ForEach(delegate(ToolStripMenuItem tsmi)
			{
				tsmi.Checked = false;
			});
		}

		DropDownMenuEx dropDown;

		IList<ToolStripItem> items;

		sealed class DropDownIncrementalSelectionItem : IIncrementalSelectionItem
		{
			public DropDownIncrementalSelectionItem(DropDownIncrementalSelectionCollection owner, int index)
			{
				this.owner = owner;
				this.dropDown = owner.dropDown;
				this.toolStripItem = owner.items[index];
				this.index = index;
			}

			public string Text
			{
				get
				{
					return this.toolStripItem.Text;
				}
			}

			public void Select(IncrementalSelectionModes modes = IncrementalSelectionModes.Normal)
			{
				if (modes.HasFlag(IncrementalSelectionModes.All))
				{
					if (modes.HasFlag(IncrementalSelectionModes.First))
					{
						if (this.dropDown.Items.IndexOf(this.toolStripItem) != -1)
						{
							ReflectionUtil.ChangeSelection(this.dropDown, this.toolStripItem);
							ReflectionUtil.ClearAllSelectionsExcept(this.dropDown, this.toolStripItem);
						}
						else
						{
							ReflectionUtil.ClearAllSelectionsExcept(this.dropDown, null);
						}
						this.owner.items.OfType<ToolStripMenuItem>().ForEach(delegate(ToolStripMenuItem item)
						{
							item.Checked = false;
						});
					}
					ToolStripMenuItem toolStripMenuItem = this.toolStripItem as ToolStripMenuItem;
					if (toolStripMenuItem != null)
					{
						toolStripMenuItem.Checked = true;
						return;
					}
				}
				else
				{
					this.dropDown.EnsureItemVisibleAndSelect(this.index);
				}
			}

			DropDownIncrementalSelectionCollection owner;

			DropDownMenuEx dropDown;

			ToolStripItem toolStripItem;

			int index;
		}
	}
}
