using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class KeyboardShortcutFinder : DpiAwareForm
	{
		public KeyboardShortcutFinder()
		{
			this.lstSource = KeyboardShortcutFinder.CreateDataSource();
			this.lstSource.Sort();
			this.InitializeComponent();
			this.Font = Graphic.CreateDefaultFont();
			this.buttonClose.Text = StringResources.Dialogs.Buttons[0];
			WindowUtil.GetFormStartBounds(this, "KeyFinderBounds", false);
			base.ScaleBeforeHandleIsCreated(base.Location);
		}

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 274 && m.WParam == (IntPtr)61472)
			{
				m.Result = IntPtr.Zero;
				return;
			}
			base.WndProc(ref m);
		}

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}

		protected override bool ProcessDialogChar(char charCode)
		{
			return true;
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if ((keyData & Keys.KeyCode) == Keys.Tab)
			{
				this.Notify_KeyDown(keyData);
				return true;
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		void KeyboardShortcutFinder_Load(object sender, EventArgs e)
		{
			this.dgvShortcuts.SuspendLayout();
			this.dgvShortcuts.DataSource = this.lstSource;
			if (this.dgvShortcuts.Columns.Count > 2)
			{
				DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
				DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
				DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
				dataGridViewCellStyle.Padding = new Padding(12, 0, 0, 0);
				dataGridViewCellStyle2.Padding = new Padding(12, 0, 0, 0);
				dataGridViewCellStyle3.Padding = new Padding(12, 0, 0, 0);
				DataGridViewColumn dataGridViewColumn = this.dgvShortcuts.Columns[0];
				DataGridViewColumn dataGridViewColumn2 = this.dgvShortcuts.Columns[1];
				DataGridViewColumn dataGridViewColumn3 = this.dgvShortcuts.Columns[2];
				dataGridViewColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
				dataGridViewColumn.DefaultCellStyle = dataGridViewCellStyle;
				dataGridViewColumn.Width = Graphic.ScaleBy(base.Scaling, 128);
				dataGridViewColumn.MinimumWidth = Graphic.ScaleBy(base.Scaling, 128);
				dataGridViewColumn.HeaderText = StringResources.Dialogs.KeyFinder[3];
				dataGridViewColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dataGridViewColumn2.DefaultCellStyle = dataGridViewCellStyle2;
				dataGridViewColumn2.FillWeight = 100f;
				dataGridViewColumn2.HeaderText = StringResources.Dialogs.KeyFinder[4];
				dataGridViewColumn2.MinimumWidth = Graphic.ScaleBy(base.Scaling, 128);
				dataGridViewColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
				dataGridViewColumn3.DefaultCellStyle = dataGridViewCellStyle3;
				dataGridViewColumn3.FillWeight = 100f;
				dataGridViewColumn3.HeaderText = StringResources.Dialogs.KeyFinder[5];
				dataGridViewColumn3.MinimumWidth = Graphic.ScaleBy(base.Scaling, 128);
				this.dgvShortcuts.Columns[0].HeaderCell.SortGlyphDirection = SortOrder.Ascending;
			}
			this.dgvShortcuts.ResumeLayout();
		}

		void KeyboardShortcutFinder_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				PInvoke.ReleaseCapture();
				PInvoke.SendMessage(base.Handle, 274, (IntPtr)61458, IntPtr.Zero);
			}
		}

		void KeyboardShortcutFinder_FormClosing(object sender, FormClosingEventArgs e)
		{
			WindowUtil.SetFormStartBounds(this, "KeyFinderBounds");
		}

		void buttonClose_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		void dgvShortcuts_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				DataGridView.HitTestInfo hitTestInfo = this.dgvShortcuts.HitTest(e.X, e.Y);
				if (hitTestInfo.ColumnIndex == -1 || hitTestInfo.RowIndex != -1)
				{
					PInvoke.ReleaseCapture();
					PInvoke.SendMessage(base.Handle, 274, (IntPtr)61458, IntPtr.Zero);
				}
			}
		}

		void dgvShortcuts_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			int columnIndex = e.ColumnIndex;
			int index;
			int index2;
			if (columnIndex != 1)
			{
				if (columnIndex != 2)
				{
					index = 1;
					index2 = 2;
				}
				else
				{
					index = 0;
					index2 = 1;
				}
			}
			else
			{
				index = 0;
				index2 = 2;
			}
			bool flag = ComparableObject<KeyboardShortcutFinder.KeyFinderData>.SetSort(e.ColumnIndex);
			this.lstSource.Sort();
			this.dgvShortcuts.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = (flag ? SortOrder.Ascending : SortOrder.Descending);
			this.dgvShortcuts.Columns[index].HeaderCell.SortGlyphDirection = SortOrder.None;
			this.dgvShortcuts.Columns[index2].HeaderCell.SortGlyphDirection = SortOrder.None;
			this.dgvShortcuts.Refresh();
		}

		void dgvShortcuts_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
		{
			this.Text = StringResources.Dialogs.KeyFinder[6] + " : " + StringResources.PluralizeWithFormat(StringResources.Dialogs.KeyFinder[7], this.dgvShortcuts.Rows.Count);
		}

		void dgvShortcuts_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyData == Keys.Escape)
			{
				base.Close();
				return;
			}
			if (this.keyPrevious != e.KeyData)
			{
				this.keyPrevious = e.KeyData;
				Keys modKey = Control.ModifierKeys;
				Keys key = e.KeyCode;
				if (key == Keys.ShiftKey || key == Keys.ControlKey || key == Keys.Menu)
				{
					key = Keys.None;
				}
				this.dgvShortcuts.DataSource = this.lstSource.FindAll(delegate(KeyboardShortcutFinder.KeyFinderData d)
				{
					if (key == Keys.None)
					{
						return d.Keys.HasFlag(modKey);
					}
					return (d.Keys & Keys.KeyCode) == key && d.Keys.HasFlag(modKey);
				});
				return;
			}
			if (this.keyPrevious == Keys.ShiftKey || this.keyPrevious == Keys.ControlKey || this.keyPrevious == Keys.Menu)
			{
				this.keyPrevious = Keys.None;
			}
		}

		void dgvShortcuts_KeyUp(object sender, KeyEventArgs e)
		{
			this.Notify_KeyUp();
		}

		void textBoxSearch_TextChanged(object sender, EventArgs e)
		{
			if (this.textBoxSearch.Text.Length > 0)
			{
				this.dgvShortcuts.DataSource = this.lstSource.FindAll((KeyboardShortcutFinder.KeyFinderData d) => d.Action.IndexOf(this.textBoxSearch.Text, StringComparison.OrdinalIgnoreCase) != -1 || d.Genre.IndexOf(this.textBoxSearch.Text, StringComparison.OrdinalIgnoreCase) != -1);
				return;
			}
			this.dgvShortcuts.DataSource = this.lstSource;
		}

		void textBoxSearch_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\u001b')
			{
				this.textBoxSearch.Clear();
				e.Handled = true;
			}
		}

		public static void ShowFinder()
		{
			PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32784, IntPtr.Zero, IntPtr.Zero);
		}

		public static void RefreshSource()
		{
			PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32798, IntPtr.Zero, IntPtr.Zero);
		}

		public void ShowCore()
		{
			PInvoke.SetWindowPos(base.Handle, W32.HWND_TOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
			base.Show();
		}

		public void Notify_KeyDown(Keys key)
		{
			if (this.lstSource != null)
			{
				if ((key & Keys.KeyCode) != Keys.None)
				{
					this.dgvShortcuts.DataSource = this.lstSource.FindAll((KeyboardShortcutFinder.KeyFinderData d) => ((d.Keys & Keys.KeyCode) == key && d.Keys.HasFlag(Control.ModifierKeys)) || d.Keys == (key | Control.ModifierKeys));
					return;
				}
				this.dgvShortcuts.DataSource = this.lstSource.FindAll((KeyboardShortcutFinder.KeyFinderData d) => d.Keys.HasFlag(key));
			}
		}

		public void Notify_KeyUp()
		{
			if (this.lstSource != null)
			{
				Keys modKey = Control.ModifierKeys;
				if (modKey == Keys.None)
				{
					this.dgvShortcuts.DataSource = this.lstSource;
				}
				else
				{
					this.dgvShortcuts.DataSource = this.lstSource.FindAll((KeyboardShortcutFinder.KeyFinderData d) => (d.Keys & modKey) == modKey);
				}
				this.keyPrevious = Keys.None;
			}
		}

		public void RefreshSourceCore()
		{
			this.lstSource = KeyboardShortcutFinder.CreateDataSource();
			this.lstSource.Sort();
			this.dgvShortcuts.DataSource = this.lstSource;
		}

		public static List<KeyboardShortcutFinder.KeyFinderData> CreateDataSource()
		{
			List<KeyboardShortcutFinder.KeyFinderData> list = new List<KeyboardShortcutFinder.KeyFinderData>();
			for (int i = 0; i < Config.ShortcutKeys.Length; i++)
			{
				if (KeyShortcuts.Enabled(Config.ShortcutKeys[i]))
				{
					list.Add(new KeyboardShortcutFinder.KeyFinderData((Keys)(Config.ShortcutKeys[i] & -1048577), StringResources.Global.ShortcutKeyName[i], string.Empty));
				}
			}
			foreach (KeyboardShortcutItem keyboardShortcutItem in KeyboardShortcutManager.Get(KeyboardShortcutType.Group))
			{
				list.Add(new KeyboardShortcutFinder.KeyFinderData((Keys)(keyboardShortcutItem.Value & -1048577), keyboardShortcutItem.GroupItemInfo.Name, StringResources.Dialogs.KeyFinder[0]));
			}
			foreach (KeyboardShortcutItem keyboardShortcutItem2 in KeyboardShortcutManager.Get(KeyboardShortcutType.AppLauncher))
			{
				MenuItemArguments menuItemArguments = keyboardShortcutItem2.MenuItemArguments;
				string action;
				if (string.IsNullOrEmpty(menuItemArguments.DisplayName))
				{
					action = PathString.GetFileName(menuItemArguments.Path);
				}
				else
				{
					action = menuItemArguments.DisplayName;
				}
				list.Add(new KeyboardShortcutFinder.KeyFinderData((Keys)(keyboardShortcutItem2.Value & -1048577), action, StringResources.Dialogs.KeyFinder[1])
				{
					Path = "\"" + menuItemArguments.Path + "\"" + (string.IsNullOrEmpty(menuItemArguments.Argument) ? string.Empty : (", " + menuItemArguments.Argument))
				});
			}
			Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>();
			Dictionary<string, PluginInformation> dictionary2 = new Dictionary<string, PluginInformation>();
			foreach (PluginInformation pluginInformation in PluginManager.PluginInformations)
			{
				string[] shortcutKeyActions = pluginInformation.ShortcutKeyActions;
				if (shortcutKeyActions != null)
				{
					dictionary[pluginInformation.PluginID] = shortcutKeyActions;
					dictionary2[pluginInformation.PluginID] = pluginInformation;
				}
			}
			foreach (KeyboardShortcutItem keyboardShortcutItem3 in KeyboardShortcutManager.Get(KeyboardShortcutType.Plugin))
			{
				string[] array;
				if (dictionary.TryGetValue(keyboardShortcutItem3.PluginID, out array) && array.Length > keyboardShortcutItem3.Index)
				{
					string str = string.Empty;
					PluginInformation pluginInformation2;
					if (dictionary2.TryGetValue(keyboardShortcutItem3.PluginID, out pluginInformation2))
					{
						str = pluginInformation2.Name;
					}
					list.Add(new KeyboardShortcutFinder.KeyFinderData((Keys)(keyboardShortcutItem3.Value & -1048577), array[keyboardShortcutItem3.Index], str + " - " + StringResources.Dialogs.KeyFinder[2]));
				}
			}
			foreach (KeyboardShortcutItem keyboardShortcutItem4 in KeyboardShortcutManager.Get(KeyboardShortcutType.CommandButton))
			{
				string text = keyboardShortcutItem4.CommandButtonInfo.DisplayText;
				PluginInformation pluginInformation3;
				if (keyboardShortcutItem4.CommandButtonInfo.Type == CommandType.PlugIn && string.IsNullOrEmpty(text) && PluginManager.TryGetPluginInformation(keyboardShortcutItem4.CommandButtonInfo.PluginID, out pluginInformation3))
				{
					text = pluginInformation3.Name;
				}
				list.Add(new KeyboardShortcutFinder.KeyFinderData((Keys)(keyboardShortcutItem4.Value & -1048577), text, StringResources.Dialogs.KeyFinder[8]));
			}
			return list;
		}

		List<KeyboardShortcutFinder.KeyFinderData> lstSource;

		Keys keyPrevious;

		internal sealed class KeyFinderData : ComparableObject<KeyboardShortcutFinder.KeyFinderData>
		{
			public KeyFinderData(Keys key, string action, string genre)
			{
				this.action = action;
				this.key = key;
				this.genre = genre;
			}

			public Keys Keys
			{
				get
				{
					return this.key;
				}
			}

			public string Action
			{
				get
				{
					return this.action;
				}
			}

			public string Genre
			{
				get
				{
					return this.genre;
				}
			}

			protected override int CompareCore(KeyboardShortcutFinder.KeyFinderData other, int currentSort, int ascending)
			{
				if (currentSort == 1)
				{
					return this.action.CompareTo(other.action) * ascending;
				}
				if (currentSort != 2)
				{
					return this.key.CompareTo(other.key) * ascending;
				}
				return this.genre.CompareTo(other.genre) * ascending;
			}

			string action;

			string genre;

			Keys key;

			public string Path;
		}
	}
}
