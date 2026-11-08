using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace QTTabBarLib
{
	static class TabColorRules
	{
		sealed class Rule
		{
			public string Folder;
			public int Color;
		}

		static List<Rule> rules = new List<Rule>();
		static Dictionary<string, int> cache = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		static readonly object cacheLock = new object();
		static DateTime lastWrite = DateTime.MinValue;
		static int lastCheck;

		public static string FilePath
		{
			get
			{
				return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QTTabBar", "TabColorRules.txt");
			}
		}

		static string Normalize(string path)
		{
			return Environment.ExpandEnvironmentVariables(path.Trim()).TrimEnd('\\') + "\\";
		}

		public static bool TryParseHex(string text, out Color color)
		{
			color = Color.Empty;
			if (text == null)
			{
				return false;
			}
			text = text.Trim();
			if (text.Length == 7 && text[0] == '#')
			{
				int rgb;
				if (int.TryParse(text.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out rgb))
				{
					color = Color.FromArgb((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
					return true;
				}
			}
			return false;
		}

		public static string ToHex(Color c)
		{
			return string.Format("#{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B);
		}

		public static string[] ReadLines()
		{
			try
			{
				if (File.Exists(FilePath))
				{
					return File.ReadAllLines(FilePath, Encoding.UTF8);
				}
			}
			catch
			{
			}
			return new string[0];
		}

		public static void WriteLines(string[] lines)
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
				File.WriteAllLines(FilePath, lines, new UTF8Encoding(false));
			}
			catch
			{
			}
			Reload();
		}

		static void Reload()
		{
			List<Rule> list = new List<Rule>();
			try
			{
				lastWrite = File.Exists(FilePath) ? File.GetLastWriteTimeUtc(FilePath) : DateTime.MinValue;
				foreach (string line in ReadLines())
				{
					Color color;
					if (line.Length > 8 && line[7] == '|' && line.Substring(8).Trim().Length > 0 && TryParseHex(line.Substring(0, 7), out color))
					{
						Rule rule = new Rule();
						rule.Folder = Normalize(line.Substring(8));
						rule.Color = ColorTranslator.ToWin32(color);
						list.Add(rule);
					}
				}
			}
			catch
			{
			}
			list.Sort((a, b) => b.Folder.Length.CompareTo(a.Folder.Length));
			lock (cacheLock)
			{
				rules = list;
				cache = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
			}
		}

		public static int GetColor(string tabPath)
		{
			if (string.IsNullOrEmpty(tabPath))
			{
				return -1;
			}
			int now = Environment.TickCount;
			if (lastCheck == 0 || now - lastCheck > 1000)
			{
				lastCheck = now;
				DateTime write = File.Exists(FilePath) ? File.GetLastWriteTimeUtc(FilePath) : DateTime.MinValue;
				if (write != lastWrite)
				{
					Reload();
				}
			}
			int cached;
			List<Rule> current;
			lock (cacheLock)
			{
				if (cache.TryGetValue(tabPath, out cached))
				{
					return cached;
				}
				current = rules;
			}
			string path = tabPath.TrimEnd('\\') + "\\";
			int result = -1;
			for (int i = 0; i < current.Count; i++)
			{
				if (path.StartsWith(current[i].Folder, StringComparison.OrdinalIgnoreCase))
				{
					result = current[i].Color;
					break;
				}
			}
			lock (cacheLock)
			{
				if (current == rules)
				{
					if (cache.Count > 1024)
					{
						cache.Clear();
					}
					cache[tabPath] = result;
				}
			}
			return result;
		}
	}

	sealed class TabColorRulesForm : Form
	{
		static TabColorRulesForm instance;
		Control owner;
		DataGridView grid;
		bool loading;

		public static void ShowEditor(Control tabControl)
		{
			if (instance == null || instance.IsDisposed)
			{
				instance = new TabColorRulesForm(tabControl);
				instance.Show();
			}
			else
			{
				instance.Activate();
			}
		}

		TabColorRulesForm(Control tabControl)
		{
			owner = tabControl;
			Text = "Tab color rules";
			ClientSize = new Size(620, 360);
			StartPosition = FormStartPosition.CenterScreen;
			grid = new DataGridView();
			grid.Dock = DockStyle.Fill;
			grid.RowHeadersVisible = false;
			grid.AllowUserToAddRows = true;
			grid.Columns.Add("path", "Folder (applies to everything inside)");
			grid.Columns.Add("color", "Color");
			grid.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			grid.Columns[1].Width = 90;
			grid.CellValueChanged += OnGridChanged;
			grid.RowsRemoved += OnRowsRemoved;
			grid.DefaultValuesNeeded += OnDefaultValues;
			grid.CellDoubleClick += OnCellDoubleClick;
			base.Controls.Add(grid);
			FlowLayoutPanel panel = new FlowLayoutPanel();
			panel.Dock = DockStyle.Bottom;
			panel.Height = 36;
			Button browse = new Button();
			browse.Text = "Browse folder...";
			browse.AutoSize = true;
			browse.Click += delegate(object s, EventArgs e)
			{
				using (FolderBrowserDialog dlg = new FolderBrowserDialog())
				{
					if (dlg.ShowDialog(this) == DialogResult.OK)
					{
						SetCurrent(0, dlg.SelectedPath);
					}
				}
			};
			Button pick = new Button();
			pick.Text = "Pick color...";
			pick.AutoSize = true;
			pick.Click += delegate(object s, EventArgs e)
			{
				PickColor();
			};
			Button delete = new Button();
			delete.Text = "Delete rule";
			delete.AutoSize = true;
			delete.Click += delegate(object s, EventArgs e)
			{
				if (grid.CurrentRow != null && !grid.CurrentRow.IsNewRow)
				{
					grid.Rows.Remove(grid.CurrentRow);
				}
			};
			panel.Controls.Add(browse);
			panel.Controls.Add(pick);
			panel.Controls.Add(delete);
			base.Controls.Add(panel);
			LoadRows();
			base.FormClosed += delegate(object s, FormClosedEventArgs e)
			{
				instance = null;
			};
		}

		void LoadRows()
		{
			loading = true;
			grid.Rows.Clear();
			foreach (string line in TabColorRules.ReadLines())
			{
				Color color;
				if (line.Length > 8 && line[7] == '|' && TabColorRules.TryParseHex(line.Substring(0, 7), out color))
				{
					int i = grid.Rows.Add(line.Substring(8), line.Substring(0, 7).ToUpperInvariant());
					PaintColorCell(grid.Rows[i]);
				}
			}
			loading = false;
		}

		void PaintColorCell(DataGridViewRow row)
		{
			Color color;
			DataGridViewCellStyle style = row.Cells[1].Style;
			if (TabColorRules.TryParseHex(Convert.ToString(row.Cells[1].Value), out color))
			{
				style.BackColor = color;
				style.ForeColor = (color.GetBrightness() > 0.5f) ? Color.Black : Color.White;
			}
			else
			{
				style.BackColor = Color.Empty;
				style.ForeColor = Color.Empty;
			}
		}

		void Apply()
		{
			if (loading)
			{
				return;
			}
			List<string> lines = new List<string>();
			foreach (DataGridViewRow row in grid.Rows)
			{
				if (row.IsNewRow)
				{
					continue;
				}
				string path = Convert.ToString(row.Cells[0].Value).Trim();
				Color color;
				if (path.Length > 0 && TabColorRules.TryParseHex(Convert.ToString(row.Cells[1].Value), out color))
				{
					lines.Add(TabColorRules.ToHex(color) + "|" + path);
				}
			}
			TabColorRules.WriteLines(lines.ToArray());
			if (owner != null && !owner.IsDisposed)
			{
				owner.Invalidate();
			}
		}

		void OnGridChanged(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				if (e.ColumnIndex == 1)
				{
					PaintColorCell(grid.Rows[e.RowIndex]);
				}
				Apply();
			}
		}

		void OnRowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
		{
			Apply();
		}

		void OnDefaultValues(object sender, DataGridViewRowEventArgs e)
		{
			e.Row.Cells[1].Value = "#E04040";
		}

		void OnCellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.ColumnIndex == 1 && e.RowIndex >= 0)
			{
				PickColor();
			}
		}

		void PickColor()
		{
			using (ColorDialog dlg = new ColorDialog())
			{
				if (dlg.ShowDialog(this) == DialogResult.OK)
				{
					SetCurrent(1, TabColorRules.ToHex(dlg.Color));
				}
			}
		}

		void SetCurrent(int column, string value)
		{
			DataGridViewRow row = grid.CurrentRow;
			if (row == null)
			{
				return;
			}
			if (row.IsNewRow)
			{
				int i = grid.Rows.Add();
				row = grid.Rows[i];
				grid.CurrentCell = row.Cells[0];
			}
			if (Convert.ToString(row.Cells[1].Value).Length == 0)
			{
				row.Cells[1].Value = "#E04040";
			}
			row.Cells[column].Value = value;
		}
	}
}
