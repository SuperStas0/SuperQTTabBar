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
            public string folder;
            public int color;
        }

        static List<Rule> rules = new List<Rule>();
        static Dictionary<string, int> cache = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        static readonly object cacheLock = new object();
        static DateTime lastWrite = DateTime.MinValue;
        static int lastCheck;

        public static string filePath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QTTabBar", "TabColorRules.txt");
            }
        }

        static string normalize(string path)
        {
            return Environment.ExpandEnvironmentVariables(path.Trim()).TrimEnd('\\') + "\\";
        }

        public static bool tryParseHex(string text, out Color color)
        {
            color = Color.Empty;
            if (text == null)
            {
                return false;
            }
            text = text.Trim();
            if (text.Length == 7 && text[0] == '#')
            {
                if (int.TryParse(text.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var rgb))
                {
                    color = Color.FromArgb((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
                    return true;
                }
            }
            return false;
        }

        public static string toHex(Color color)
        {
            return string.Format("#{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B);
        }

        public static string[] readLines()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    return File.ReadAllLines(filePath, Encoding.UTF8);
                }
            }
            catch
            {
            }
            return new string[0];
        }

        public static void writeLines(string[] lines)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));
                File.WriteAllLines(filePath, lines, new UTF8Encoding(false));
            }
            catch
            {
            }
            reload();
        }

        static void reload()
        {
            var list = new List<Rule>();
            try
            {
                lastWrite = File.Exists(filePath) ? File.GetLastWriteTimeUtc(filePath) : DateTime.MinValue;
                foreach (var line in readLines())
                {
                    if (line.Length > 8 && line[7] == '|' && line.Substring(8).Trim().Length > 0 && tryParseHex(line.Substring(0, 7), out var color))
                    {
                        var rule = new Rule();
                        rule.folder = normalize(line.Substring(8));
                        rule.color = ColorTranslator.ToWin32(color);
                        list.Add(rule);
                    }
                }
            }
            catch
            {
            }
            list.Sort((a, b) => b.folder.Length.CompareTo(a.folder.Length));
            lock (cacheLock)
            {
                rules = list;
                cache = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            }
        }

        static List<Rule> snapshot()
        {
            lock (cacheLock)
            {
                return rules;
            }
        }

        public static int getColor(string tabPath)
        {
            if (string.IsNullOrEmpty(tabPath))
            {
                return -1;
            }
            var now = Environment.TickCount;
            if (lastCheck == 0 || now - lastCheck > 1000)
            {
                lastCheck = now;
                var write = File.Exists(filePath) ? File.GetLastWriteTimeUtc(filePath) : DateTime.MinValue;
                if (write != lastWrite)
                {
                    reload();
                }
            }
            lock (cacheLock)
            {
                if (cache.TryGetValue(tabPath, out var cached))
                {
                    return cached;
                }
            }
            var current = snapshot();
            var path = tabPath.TrimEnd('\\') + "\\";
            var found = -1;
            for (var i = 0; i < current.Count; i++)
            {
                if (path.StartsWith(current[i].folder, StringComparison.OrdinalIgnoreCase))
                {
                    found = current[i].color;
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
                    cache[tabPath] = found;
                }
            }
            return found;
        }
    }

    sealed class TabColorRulesForm : Form
    {
        static TabColorRulesForm instance;
        Control owner;
        DataGridView grid;
        bool loading;

        public static void showEditor(Control tabControl)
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
            grid.CellValueChanged += onGridChanged;
            grid.RowsRemoved += onRowsRemoved;
            grid.DefaultValuesNeeded += onDefaultValues;
            grid.CellDoubleClick += onCellDoubleClick;
            base.Controls.Add(grid);
            var panel = new FlowLayoutPanel();
            panel.Dock = DockStyle.Bottom;
            panel.Height = 36;
            var browse = new Button();
            browse.Text = "Browse folder...";
            browse.AutoSize = true;
            browse.Click += onBrowseClick;
            var pick = new Button();
            pick.Text = "Pick color...";
            pick.AutoSize = true;
            pick.Click += onPickClick;
            var delete = new Button();
            delete.Text = "Delete rule";
            delete.AutoSize = true;
            delete.Click += onDeleteClick;
            panel.Controls.Add(browse);
            panel.Controls.Add(pick);
            panel.Controls.Add(delete);
            base.Controls.Add(panel);
            loadRows();
            base.FormClosed += onFormClosed;
        }

        void loadRows()
        {
            loading = true;
            grid.Rows.Clear();
            foreach (var line in TabColorRules.readLines())
            {
                if (line.Length > 8 && line[7] == '|' && TabColorRules.tryParseHex(line.Substring(0, 7), out var color))
                {
                    var index = grid.Rows.Add(line.Substring(8), line.Substring(0, 7).ToUpperInvariant());
                    paintColorCell(grid.Rows[index]);
                }
            }
            loading = false;
        }

        void paintColorCell(DataGridViewRow row)
        {
            var style = row.Cells[1].Style;
            if (TabColorRules.tryParseHex(Convert.ToString(row.Cells[1].Value), out var color))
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

        void apply()
        {
            if (loading)
            {
                return;
            }
            var lines = new List<string>();
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }
                var path = Convert.ToString(row.Cells[0].Value).Trim();
                if (path.Length > 0 && TabColorRules.tryParseHex(Convert.ToString(row.Cells[1].Value), out var color))
                {
                    lines.Add(TabColorRules.toHex(color) + "|" + path);
                }
            }
            TabColorRules.writeLines(lines.ToArray());
            if (owner != null && !owner.IsDisposed)
            {
                owner.Invalidate();
            }
        }

        void onGridChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.ColumnIndex == 1)
                {
                    paintColorCell(grid.Rows[e.RowIndex]);
                }
                apply();
            }
        }

        void onRowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            apply();
        }

        void onDefaultValues(object sender, DataGridViewRowEventArgs e)
        {
            e.Row.Cells[1].Value = "#E04040";
        }

        void onCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 1 && e.RowIndex >= 0)
            {
                pickColor();
            }
        }

        void onBrowseClick(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    setCurrent(0, dialog.SelectedPath);
                }
            }
        }

        void onPickClick(object sender, EventArgs e)
        {
            pickColor();
        }

        void onDeleteClick(object sender, EventArgs e)
        {
            if (grid.CurrentRow != null && !grid.CurrentRow.IsNewRow)
            {
                grid.Rows.Remove(grid.CurrentRow);
            }
        }

        void onFormClosed(object sender, FormClosedEventArgs e)
        {
            instance = null;
        }

        void pickColor()
        {
            using (var dialog = new ColorDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    setCurrent(1, TabColorRules.toHex(dialog.Color));
                }
            }
        }

        void setCurrent(int column, string value)
        {
            var row = grid.CurrentRow;
            if (row == null)
            {
                return;
            }
            if (row.IsNewRow)
            {
                var index = grid.Rows.Add();
                row = grid.Rows[index];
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
