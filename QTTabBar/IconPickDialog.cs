using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	partial class IconPickDialog : DpiAwareForm
	{
		public IconPickDialog()
		{
			this.InitializeComponent();
			this.listBox.MouseWheel += this.listBox_MouseWheel;
			this.Font = Graphic.CreateDefaultFont();
			this.Icons = new List<IntPtr>();
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
				{
					this.comboBox.SetSelectedIndexSafe(RegistryUtil.GetValueSafe<int>(registryKey, "IconPickerIconSize", 2));
				}
			}
			catch
			{
				this.comboBox.SetSelectedIndexSafe(2);
			}
			this.fInitialized = true;
			string text;
			string[] array = StringResources.LoadDialogResource("%SystemRoot%\\system32\\SHELL32.dll", 1060, out text);
			if (array != null && array.Length > 6)
			{
				this.labelPath.Text = (array[0] ?? "&Look for icons in this file:");
				this.btnBrowse.Text = (array[2] ?? "&Browse...");
				this.labelList.Text = (array[3] ?? "&Select an icon from the list below:");
				this.btnOK.Text = (array[6] ?? "OK");
				this.btnCancel.Text = (array[7] ?? "Cancel");
				this.Text = (text ?? "Change Icon");
			}
			WindowUtil.GetFormStartBounds(this, "IconPickerSize", true);
			base.ScaleBeforeHandleIsCreated(base.Location);
		}

		public string Path { get; set; }

		public int Index { get; set; }

		public string IconResource
		{
			get
			{
				if (!string.IsNullOrEmpty(this.Path))
				{
					return Graphic.MakeIconResourceString(this.Path, this.Index);
				}
				return string.Empty;
			}
			set
			{
				string path;
				int index;
				if (Graphic.TryParseIconResourceToPathIndex(value, out path, out index))
				{
					this.Path = path;
					this.Index = index;
				}
			}
		}

		IList<IntPtr> Icons { get; set; }

		void IconPickDialog_Load(object sender, EventArgs e)
		{
			this.textBox.Text = ((!string.IsNullOrEmpty(this.Path)) ? this.Path : "%SystemRoot%\\system32\\SHELL32.dll");
			this.textBox.SelectAll();
			this.ValidatePath();
			this.textBox.TextChanged += this.textBox_TextChanged;
			if (this.Path != null && -1 < this.Index && this.Index < this.listBox.Items.Count)
			{
				this.listBox.SelectedIndex = this.Index;
			}
		}

		void LoadIcons()
		{
			this.listBox.BeginUpdate();
			this.CleanUp();
			this.Icons = Graphic.LoadAllIconsFromResource(this.textBox.Text, this.IconSize);
			foreach (IntPtr intPtr in this.Icons)
			{
				this.listBox.Items.Add(intPtr);
			}
			this.listBox.EndUpdate();
		}

		void CleanUp()
		{
			if (this.listBox.IsHandleCreated)
			{
				this.listBox.Items.Clear();
			}
			foreach (IntPtr intPtr in this.Icons)
			{
				if (intPtr != IntPtr.Zero)
				{
					PInvoke.DestroyIcon(intPtr);
				}
			}
			this.Icons.Clear();
		}

		void Commit()
		{
			if (this.listBox.Items.Count > 0 && this.listBox.SelectedIndex != -1)
			{
				this.Path = this.textBox.Text;
				this.Index = this.listBox.SelectedIndex;
				base.DialogResult = DialogResult.OK;
				return;
			}
			this.Path = null;
			this.Index = 0;
			base.DialogResult = DialogResult.Abort;
		}

		bool ValidatePath()
		{
			this.fValidationPending = false;
			if (!string.IsNullOrEmpty(this.textBox.Text))
			{
				try
				{
					if (File.Exists(PathString.ExpandEnvironmentVariables(this.textBox.Text)))
					{
						this.LoadIcons();
						if (this.listBox.Items.Count != 0)
						{
							return true;
						}
						this.ShowError(1);
					}
					else
					{
						this.CleanUp();
						this.ShowError(0);
					}
					return false;
				}
				catch
				{
					return false;
				}
			}
			this.CleanUp();
			return false;
		}

		void ShowError(int code)
		{
			if (code == 0)
			{
				MessageBox.Show(StringResources.LoadIndirectString("@SHELL32.dll,-8720", "Windows can't find the file %1!ls!.", true).Replace("%1!ls!", this.textBox.Text), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (code != 1)
			{
				return;
			}
			MessageBox.Show(StringResources.LoadIndirectString("@SHELL32.dll,-8722", "The file %1!ls! contains no icons.", true).Replace("%1!ls!", this.textBox.Text), this.Text, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		void DisposeCore()
		{
			this.CleanUp();
		}

		void listBox_DrawItem(object sender, DrawItemEventArgs e)
		{
			e.DrawBackground();
			if (-1 < e.Index && e.Index < this.Icons.Count)
			{
				try
				{
					e.Graphics.DrawIcon(Icon.FromHandle(this.Icons[e.Index]), new Rectangle(e.Bounds.X + (e.Bounds.Width - this.IconSize) / 2, e.Bounds.Y + (e.Bounds.Height - this.IconSize) / 2, this.IconSize, this.IconSize));
				}
				catch (Exception)
				{
				}
			}
		}

		void listBox_Enter(object sender, EventArgs e)
		{
			if (this.fValidationPending)
			{
				this.ValidatePath();
			}
		}

		void listBox_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r' && this.listBox.SelectedIndex != -1)
			{
				this.Commit();
			}
		}

		void listBox_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (this.listBox.SelectedIndex != -1)
			{
				this.Commit();
			}
		}

		void listBox_MouseWheel(object sender, MouseEventArgs e)
		{
			if (Control.ModifierKeys == Keys.Control)
			{
				if (e.Delta > 0)
				{
					if (this.comboBox.SelectedIndex + 1 < this.comboBox.Items.Count)
					{
						this.comboBox.SelectedIndex++;
						return;
					}
				}
				else if (this.comboBox.SelectedIndex > 0)
				{
					this.comboBox.SelectedIndex--;
				}
			}
		}

		void btnBrowse_Click(object sender, EventArgs e)
		{
			using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
			{
				if (IntPtr.Size == 8)
				{
					openFileDialog.Filter = "Icon Files (*.ico;*.exe;*.dll)|*.ico;*.exe;*.dll|Programs (*.exe)|*.exe|Libraries (*.dll)|*.dll|Icons (*.ico)|*.ico|All files (*.*)|*.*";
				}
				else
				{
					openFileDialog.Filter = "Icon Files (*.ico;*.icl;*.exe;*.dll)|*.ico;*.icl;*.exe;*.dll|Programs (*.exe)|*.exe|Libraries (*.dll)|*.dll|Icons (*.ico)|*.ico|All files (*.*)|*.*";
				}
				if (!string.IsNullOrEmpty(this.textBox.Text))
				{
					try
					{
						if (System.IO.Path.IsPathRooted(this.textBox.Text))
						{
							openFileDialog.InitialDirectory = PathString.GetDirectoryName(this.textBox.Text);
						}
					}
					catch
					{
					}
					openFileDialog.FileName = this.textBox.Text;
				}
				if (DialogResult.OK == openFileDialog.ShowDialog())
				{
					this.textBox.Text = openFileDialog.FileName;
					if (this.ValidatePath())
					{
						base.ActiveControl = this.listBox;
					}
					else
					{
						base.ActiveControl = this.textBox;
					}
				}
			}
		}

		void btnOK_Click(object sender, EventArgs e)
		{
			this.Commit();
		}

		void textBox_TextChanged(object sender, EventArgs e)
		{
			this.fValidationPending = true;
		}

		void textBox_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				if (this.ValidatePath())
				{
					base.ActiveControl = this.listBox;
				}
				e.Handled = true;
			}
		}

		void IconPickDialogEx_FormClosing(object sender, FormClosingEventArgs e)
		{
			WindowUtil.SetFormStartBounds(this, "IconPickerSize");
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, false))
				{
					registryKey.SetValue("IconPickerIconSize", this.comboBox.SelectedIndex);
				}
			}
			catch
			{
			}
		}

		void comboBox_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.listBox.BeginUpdate();
			this.listBox.ColumnWidth = this.itemWidth[this.comboBox.SelectedIndex];
			this.listBox.ItemHeight = this.itemHeight[this.comboBox.SelectedIndex];
			if (this.fInitialized)
			{
				this.LoadIcons();
			}
			this.listBox.EndUpdate();
		}

		int IconSize
		{
			get
			{
				return this.iconSize[this.comboBox.SelectedIndex];
			}
		}

		const string defaultPath = "%SystemRoot%\\system32\\SHELL32.dll";

		readonly int[] iconSize = new int[]
		{
			16,
			32,
			48,
			128
		};

		readonly int[] itemWidth = new int[]
		{
			24,
			36,
			56,
			138
		};

		readonly int[] itemHeight = new int[]
		{
			30,
			44,
			64,
			144
		};

		bool fValidationPending;

		bool fInitialized;
	}
}
