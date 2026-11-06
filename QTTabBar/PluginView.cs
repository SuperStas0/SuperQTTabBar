using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class PluginView : TableLayoutPanel
	{
		public event EventHandler<PluginOptionEventArgs> PluginRemoved;

		public event EventHandler<PluginOptionEventArgs> PluginOptionRequired;

		public event EventHandler<PluginOptionEventArgs> PluginAboutRequired;

		public event EventHandler<PluginOptionEventArgs> QueryPluginInfoHasOption;

		public event EventHandler DragDropEx;

		public PluginView()
		{
			this.AutoScroll = true;
			this.BackColor = SystemColors.Window;
			base.Padding = new Padding(0, 0, 6, 0);
			base.BorderStyle = BorderStyle.FixedSingle;
			this.toolTip = new ToolTip();
			base.VisibleChanged += this.PluginView_VisibleChanged;
		}

		void PluginView_VisibleChanged(object sender, EventArgs e)
		{
			if (base.Visible)
			{
				base.VisibleChanged -= this.PluginView_VisibleChanged;
				this.dropTarget = new QDropTarget(this, true);
				this.dropTarget.DragEnter += this.dropTarget_DragEnter;
				this.dropTarget.Drop += this.dropTarget_Drop;
			}
		}

		void dropTarget_DragEnter(object sender, QDragEventArgs e)
		{
			e.Effect = (e.Data.QueryDataFormats(15) ? DragDropEffects.Move : DragDropEffects.None);
		}

		void dropTarget_Drop(object sender, QDragEventArgs e)
		{
			if (this.DragDropEx != null)
			{
				IList<string> list = e.Data.ExtractToPaths();
				if (list != null)
				{
					this.lstFilePaths.AddRange(list);
					if (this.lstFilePaths.Count > 0)
					{
						this.DragDropEx(this, EventArgs.Empty);
						this.lstFilePaths.Clear();
					}
				}
			}
		}

		public void AddPluginViewItem(PluginInformation pi, PluginAssembly pa)
		{
			base.SuspendLayout();
			PluginViewItem pluginViewItem = new PluginViewItem(pi, pa);
			pluginViewItem.MouseDown += this.pvi_MouseDown;
			pluginViewItem.MouseUp += this.pvi_MouseUp;
			pluginViewItem.DoubleClick += this.pvi_DoubleClick;
			pluginViewItem.OptionButtonClick += this.pvi_OptionButtonClick;
			pluginViewItem.DisableButtonClick += this.pvi_DisableButtonClick;
			pluginViewItem.RemoveButtonClick += this.pvi_RemoveButtonClick;
			if (!string.IsNullOrEmpty(pluginViewItem.TooltipText))
			{
				this.toolTip.SetToolTip(pluginViewItem, pluginViewItem.TooltipText);
			}
			int count = base.Controls.Count;
			base.RowStyles.Insert(count, new RowStyle(SizeType.Absolute, PluginViewItem.DEFAULT_HEIGHT));
			base.Controls.Add(pluginViewItem, 0, count);
			base.RowCount = base.Controls.Count + 1;
			base.ResumeLayout();
			for (int i = 0; i < base.Controls.Count; i++)
			{
				base.SetRow(base.Controls[i], i);
			}
		}

		public void RemovePluginsRange(PluginInformation[] pis)
		{
			base.SuspendLayout();
			try
			{
				List<PluginViewItem> list = new List<PluginViewItem>();
				foreach (object obj in base.Controls)
				{
					PluginViewItem pluginViewItem = ((Control)obj) as PluginViewItem;
					if (pluginViewItem != null && Array.IndexOf<PluginInformation>(pis, pluginViewItem.PluginInfo) != -1)
					{
						list.Add(pluginViewItem);
					}
				}
				foreach (PluginViewItem pvi in list)
				{
					this.RemovePluginViewItem(pvi, true);
				}
			}
			finally
			{
				base.ResumeLayout();
			}
		}

		bool RemovePluginViewItem(PluginViewItem pvi, bool noRaiseEvent)
		{
			base.SuspendLayout();
			bool result;
			try
			{
				if (!noRaiseEvent)
				{
					PluginOptionEventArgs pluginOptionEventArgs = new PluginOptionEventArgs(pvi);
					if (this.PluginRemoved != null)
					{
						this.PluginRemoved(this, pluginOptionEventArgs);
						if (pluginOptionEventArgs.Cancel)
						{
							return false;
						}
					}
				}
				int num = base.Controls.IndexOf(pvi);
				if (this.iSelectedIndex == num)
				{
					this.iSelectedIndex = -1;
				}
				if (num > -1)
				{
					base.Controls.RemoveAt(num);
					base.RowStyles.RemoveAt(num);
					int rowCount = base.RowCount;
					base.RowCount = rowCount - 1;
					for (int i = 0; i < base.Controls.Count; i++)
					{
						base.SetRow(base.Controls[i], i);
					}
					pvi.Dispose();
					result = true;
				}
				else
				{
					result = false;
				}
			}
			finally
			{
				base.ResumeLayout();
			}
			return result;
		}

		public IEnumerable<PluginViewItem> PluginViewItems
		{
			get
			{
				int num;
				for (int i = 0; i < base.Controls.Count; i = num + 1)
				{
					yield return (PluginViewItem)base.Controls[i];
					num = i;
				}
				yield break;
			}
		}

		public void SelectPlugin(int index)
		{
			this.iSelectedIndex = index;
			PluginViewItem pluginViewItem = null;
			base.SuspendLayout();
			for (int i = 0; i < base.Controls.Count; i++)
			{
				PluginViewItem pluginViewItem2 = (PluginViewItem)base.Controls[i];
				if (i == index)
				{
					pluginViewItem = pluginViewItem2;
					bool fHasOption = pluginViewItem2.HasOption;
					if (!pluginViewItem2.HasOptionQueried)
					{
						fHasOption = this.PluginInfoHasOption(pluginViewItem2);
					}
					base.RowStyles[i].Height = (float)Math.Min(pluginViewItem2.SelectPlugin(fHasOption), PluginViewItem.MAX_HEIGHT);
					pluginViewItem2.Invalidate();
				}
				else
				{
					pluginViewItem2.UnselectPlugin();
					base.RowStyles[i].Height = PluginViewItem.DEFAULT_HEIGHT;
				}
			}
			base.ResumeLayout();
			if (pluginViewItem != null)
			{
				base.ScrollControlIntoView(pluginViewItem);
			}
		}

		public void NotifyApplied()
		{
			for (int i = 0; i < base.Controls.Count; i++)
			{
				((PluginViewItem)base.Controls[i]).Applied();
			}
			this.fNowApplying = true;
			if (this.iSelectedIndex > -1 && this.iSelectedIndex < this.ItemsCount)
			{
				this.SelectPlugin(this.iSelectedIndex);
			}
			this.fNowApplying = false;
		}

		public IEnumerable<string> DroppedFiles
		{
			get
			{
				return this.lstFilePaths;
			}
		}

		public int ItemsCount
		{
			get
			{
				return base.Controls.Count;
			}
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == Keys.Up || keyData == Keys.Left)
			{
				if (this.iSelectedIndex > 0)
				{
					this.SelectPlugin(this.iSelectedIndex - 1);
				}
				return true;
			}
			if (keyData == Keys.Down || keyData == Keys.Right)
			{
				if (this.iSelectedIndex < base.Controls.Count - 1)
				{
					this.SelectPlugin(this.iSelectedIndex + 1);
				}
				return true;
			}
			if (keyData == Keys.Home)
			{
				if (base.Controls.Count > 0)
				{
					this.SelectPlugin(0);
				}
				return true;
			}
			if (keyData == Keys.End)
			{
				if (base.Controls.Count > 0)
				{
					this.SelectPlugin(base.Controls.Count - 1);
				}
				return true;
			}
			if (keyData == Keys.Apps && base.Controls.Count > 0 && -1 < this.iSelectedIndex && this.iSelectedIndex < base.Controls.Count)
			{
				PluginViewItem pluginViewItem = (PluginViewItem)base.Controls[this.iSelectedIndex];
				if (this.contextMenuStripPlugin == null)
				{
					this.CreateContextMenu();
				}
				this.tsmiPluginAbout.Text = string.Format(PluginView.MNU_PLUGINABOUT, pluginViewItem.Name);
				this.tsmiOption.Enabled = (pluginViewItem.HasOption && pluginViewItem.PluginEnabled);
				this.tsmiDisable.Text = (pluginViewItem.PluginEnabled ? PluginView.BTN_DISABLE : PluginView.BTN_ENABLE);
				this.contextMenuStripPlugin.Show(pluginViewItem, 2, pluginViewItem.Height + 2);
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		protected override void Dispose(bool disposing)
		{
			if (this.contextMenuStripPlugin != null)
			{
				this.contextMenuStripPlugin.Dispose();
				this.contextMenuStripPlugin = null;
			}
			if (this.dropTarget != null)
			{
				this.dropTarget.Dispose();
				this.dropTarget = null;
			}
			base.Dispose(disposing);
		}

		void pvi_MouseDown(object sender, MouseEventArgs e)
		{
			int num = base.Controls.IndexOf((PluginViewItem)sender);
			if (num != -1)
			{
				this.SelectPlugin(num);
			}
		}

		void pvi_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				PluginViewItem pluginViewItem = (PluginViewItem)sender;
				if (this.contextMenuStripPlugin == null)
				{
					this.CreateContextMenu();
				}
				this.tsmiPluginAbout.Text = string.Format(PluginView.MNU_PLUGINABOUT, pluginViewItem.Name);
				this.tsmiOption.Enabled = (pluginViewItem.HasOption && pluginViewItem.PluginEnabled);
				this.tsmiDisable.Text = (pluginViewItem.PluginEnabled ? PluginView.BTN_DISABLE : PluginView.BTN_ENABLE);
				this.contextMenuStripPlugin.Show(pluginViewItem, e.Location);
			}
		}

		void pvi_DoubleClick(object sender, EventArgs e)
		{
			PluginViewItem pluginViewItem = (PluginViewItem)sender;
			if (pluginViewItem.HasOption)
			{
				this.ShowPluginOption(pluginViewItem);
			}
		}

		void pvi_RemoveButtonClick(object sender, EventArgs e)
		{
			this.RemovePluginViewItem((PluginViewItem)sender, false);
		}

		void pvi_DisableButtonClick(object sender, EventArgs e)
		{
			PluginViewItem pluginViewItem = (PluginViewItem)sender;
			pluginViewItem.PluginEnabled = !pluginViewItem.PluginEnabled;
		}

		void pvi_OptionButtonClick(object sender, EventArgs e)
		{
			this.ShowPluginOption((PluginViewItem)sender);
		}

		void ShowPluginOption(PluginViewItem pvi)
		{
			if (this.PluginOptionRequired != null)
			{
				this.PluginOptionRequired(this, new PluginOptionEventArgs(pvi));
			}
		}

		bool PluginInfoHasOption(PluginViewItem pvi)
		{
			if (this.QueryPluginInfoHasOption != null)
			{
				PluginOptionEventArgs pluginOptionEventArgs = new PluginOptionEventArgs(pvi);
				this.QueryPluginInfoHasOption(this, pluginOptionEventArgs);
				return pluginOptionEventArgs.HasOption;
			}
			return false;
		}

		void CreateContextMenu()
		{
			this.contextMenuStripPlugin = new ContextMenuStripEx(null);
			this.tsmiOption = new ToolStripMenuItem();
			this.tsmiPluginAbout = new ToolStripMenuItem();
			this.tsmiUninstall = new ToolStripMenuItem();
			this.tsmiDisable = new ToolStripMenuItem();
			this.contextMenuStripPlugin.SuspendLayout();
			this.tsmiOption.Text = PluginView.BTN_OPTION;
			this.tsmiUninstall.Text = PluginView.BTN_REMOVE;
			this.tsmiDisable.Text = PluginView.BTN_DISABLE;
			this.contextMenuStripPlugin.AddRange(new ToolStripItem[]
			{
				this.tsmiOption,
				this.tsmiPluginAbout,
				new ToolStripSeparatorEx(),
				this.tsmiUninstall,
				this.tsmiDisable
			});
			this.contextMenuStripPlugin.ItemClicked += this.contextMenuStripPlugin_ItemClicked;
			this.contextMenuStripPlugin.ResumeLayout(false);
		}

		void contextMenuStripPlugin_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			PluginViewItem pluginViewItem = this.contextMenuStripPlugin.SourceControl as PluginViewItem;
			if (pluginViewItem == null)
			{
				return;
			}
			if (e.ClickedItem == this.tsmiOption)
			{
				this.contextMenuStripPlugin.Close(ToolStripDropDownCloseReason.ItemClicked);
				this.ShowPluginOption(pluginViewItem);
				return;
			}
			if (e.ClickedItem == this.tsmiPluginAbout)
			{
				if (this.PluginAboutRequired != null)
				{
					this.PluginAboutRequired(this, new PluginOptionEventArgs(pluginViewItem));
					return;
				}
			}
			else
			{
				if (e.ClickedItem == this.tsmiDisable)
				{
					pluginViewItem.PluginEnabled = !pluginViewItem.PluginEnabled;
					return;
				}
				if (e.ClickedItem == this.tsmiUninstall)
				{
					this.contextMenuStripPlugin.Close(ToolStripDropDownCloseReason.ItemClicked);
					this.RemovePluginViewItem(pluginViewItem, false);
				}
			}
		}

		public static string BTN_OPTION = "Option";

		public static string BTN_DISABLE = "Disable";

		public static string BTN_ENABLE = "Enable";

		public static string BTN_REMOVE = "Uninstall";

		public static string MNU_PLUGINABOUT = "About {0}";

		int iSelectedIndex = -1;

		ContextMenuStripEx contextMenuStripPlugin;

		ToolStripMenuItem tsmiOption;

		ToolStripMenuItem tsmiPluginAbout;

		ToolStripMenuItem tsmiUninstall;

		ToolStripMenuItem tsmiDisable;

		List<string> lstFilePaths = new List<string>();

		ToolTip toolTip;

		QDropTarget dropTarget;

		internal bool fNowApplying;
	}
}
