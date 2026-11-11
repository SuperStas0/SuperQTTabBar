using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
    static class SuperGroups
    {
        public sealed class Entry
        {
            public string title;
            public string folder;
            public string path;
            public int color;
            public bool colorTabs;
            public bool groupTabs;
            public bool ownRow;
            public string key;
        }

        sealed class Chip
        {
            public string title;
        }

        const int groupInterval = 250;
        const TextFormatFlags labelFlags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter;

        static readonly ConditionalWeakTable<QTabItem, Chip> chips = new ConditionalWeakTable<QTabItem, Chip>();
        static readonly object sync = new object();
        static List<Entry> entries = new List<Entry>();
        static List<Entry> specific = new List<Entry>();
        static Dictionary<string, Entry> cache = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
        static DateTime lastWrite = DateTime.MinValue;
        static int lastCheck;
        static int version;
        static string labelKey = string.Empty;
        static int labelCached;

        public static string filePath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QTTabBar", "SuperGroups.txt");
            }
        }

        static string legacyPath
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

        public static string cleanTitle(string title)
        {
            return (title ?? string.Empty).Replace('|', '/').Replace('\r', ' ').Replace('\n', ' ').Trim();
        }

        public static string makeLine(Color color, bool colorTabs, bool groupTabs, bool ownRow, string title, string folder)
        {
            return toHex(color) + "|" + (colorTabs ? "1" : "0") + "|" + (groupTabs ? "1" : "0") + "|" + (ownRow ? "1" : "0") + "|" + cleanTitle(title) + "|" + folder.Trim();
        }

        public static string folderName(string folder)
        {
            var name = Path.GetFileName(Environment.ExpandEnvironmentVariables(folder.Trim()).TrimEnd('\\'));
            return name.Length > 0 ? name : folder.Trim();
        }

        public static Entry parseLine(string line)
        {
            var parts = line.Split('|');
            if ((parts.Length != 5 && parts.Length != 6) || !tryParseHex(parts[0], out var color) || parts[parts.Length - 1].Trim().Length == 0)
            {
                return null;
            }
            var entry = new Entry();
            entry.title = cleanTitle(parts[parts.Length - 2]);
            entry.folder = parts[parts.Length - 1].Trim();
            entry.path = normalize(entry.folder);
            entry.color = ColorTranslator.ToWin32(color);
            entry.colorTabs = parts[1] == "1";
            entry.groupTabs = parts[2] == "1";
            entry.ownRow = parts.Length == 6 && parts[3] == "1";
            entry.key = entry.title.Length > 0 ? entry.title.ToLowerInvariant() : entry.path.ToLowerInvariant();
            return entry;
        }

        static string convertLegacy(string line)
        {
            if (line.Length > 8 && line[7] == '|' && tryParseHex(line.Substring(0, 7), out var color))
            {
                var folder = line.Substring(8).Trim();
                if (folder.Length > 0)
                {
                    return makeLine(color, true, false, false, folderName(folder), folder);
                }
            }
            return null;
        }

        public static string[] readLines()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    return File.ReadAllLines(filePath, Encoding.UTF8);
                }
                if (File.Exists(legacyPath))
                {
                    var lines = new List<string>();
                    foreach (var line in File.ReadAllLines(legacyPath, Encoding.UTF8))
                    {
                        var converted = convertLegacy(line);
                        if (converted != null)
                        {
                            lines.Add(converted);
                        }
                    }
                    return lines.ToArray();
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
                var temp = filePath + ".tmp";
                File.WriteAllLines(temp, lines, new UTF8Encoding(false));
                if (File.Exists(filePath))
                {
                    File.Replace(temp, filePath, null);
                }
                else
                {
                    File.Move(temp, filePath);
                }
            }
            catch
            {
            }
            reload();
        }

        static DateTime currentWrite()
        {
            if (File.Exists(filePath))
            {
                return File.GetLastWriteTimeUtc(filePath);
            }
            if (File.Exists(legacyPath))
            {
                return File.GetLastWriteTimeUtc(legacyPath);
            }
            return DateTime.MinValue;
        }

        static void reload()
        {
            var list = new List<Entry>();
            try
            {
                lastWrite = currentWrite();
                foreach (var line in readLines())
                {
                    var entry = parseLine(line);
                    if (entry != null)
                    {
                        list.Add(entry);
                    }
                }
            }
            catch
            {
            }
            var sorted = new List<Entry>();
            foreach (var entry in list)
            {
                var at = sorted.Count;
                for (var i = 0; i < sorted.Count; i++)
                {
                    if (entry.path.Length > sorted[i].path.Length)
                    {
                        at = i;
                        break;
                    }
                }
                sorted.Insert(at, entry);
            }
            lock (sync)
            {
                entries = list;
                version++;
                specific = sorted;
                cache = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
            }
        }

        static void refresh()
        {
            var now = Environment.TickCount;
            if (lastCheck == 0 || now - lastCheck > 1000)
            {
                lastCheck = now;
                if (currentWrite() != lastWrite)
                {
                    reload();
                }
            }
        }

        static List<Entry> snapshot()
        {
            refresh();
            lock (sync)
            {
                return entries;
            }
        }

        public static Entry match(string tabPath)
        {
            if (string.IsNullOrEmpty(tabPath))
            {
                return null;
            }
            refresh();
            List<Entry> current;
            lock (sync)
            {
                if (cache.TryGetValue(tabPath, out var cached))
                {
                    return cached;
                }
                current = specific;
            }
            var path = tabPath.TrimEnd('\\') + "\\";
            Entry found = null;
            for (var i = 0; i < current.Count; i++)
            {
                if (path.StartsWith(current[i].path, StringComparison.OrdinalIgnoreCase))
                {
                    found = current[i];
                    break;
                }
            }
            lock (sync)
            {
                if (current == specific)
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

        public static int getColor(string tabPath)
        {
            var entry = match(tabPath);
            return entry != null && entry.colorTabs ? entry.color : -1;
        }

        public static void paint(Graphics g, Rectangle rect, bool selected, int color, bool classic, float scaling, QTabItem item)
        {
            if (color != -1)
            {
                Graphic.DrawGroupColor(g, rect, selected, color, false, classic, scaling);
            }
            if (chips.TryGetValue(item, out var chip))
            {
                var entry = match(item.CurrentPath);
                if (entry != null)
                {
                    if (entry.groupTabs && entry.ownRow)
                    {
                        drawLabel(g, item.Bounds, chip.title, ColorTranslator.FromWin32(entry.color), scaling);
                    }
                    else
                    {
                        drawChip(g, rect, chip.title, ColorTranslator.FromWin32(entry.color), scaling);
                    }
                }
            }
        }

        static void drawText(Graphics g, string text, Font font, Rectangle area, TextFormatFlags flags)
        {
            for (var dx = -1; dx <= 1; dx++)
            {
                for (var dy = -1; dy <= 1; dy++)
                {
                    if (dx != 0 || dy != 0)
                    {
                        TextRenderer.DrawText(g, text, font, new Rectangle(area.X + dx, area.Y + dy, area.Width, area.Height), Color.Black, flags);
                    }
                }
            }
            TextRenderer.DrawText(g, text, font, area, Color.White, flags);
        }

        static Font labelFont(int tabHeight)
        {
            return new Font("Segoe UI", Math.Max(8f, tabHeight * 0.58f), FontStyle.Bold, GraphicsUnit.Pixel);
        }

        static int labelWidth(QTabControl control)
        {
            var all = snapshot();
            var height = control.ScaledTabHeight;
            var key = control.Scaling + "|" + height + "|" + version;
            lock (sync)
            {
                if (key == labelKey)
                {
                    return labelCached;
                }
            }
            var width = 0;
            using (var font = labelFont(height))
            {
                foreach (var entry in all)
                {
                    if (entry.groupTabs && entry.ownRow && entry.title.Length > 0)
                    {
                        width = Math.Max(width, TextRenderer.MeasureText(entry.title, font, new Size(int.MaxValue, int.MaxValue), labelFlags).Width);
                    }
                }
            }
            var pad = Graphic.ScaleBy(control.Scaling, 6);
            width = Math.Min(Math.Max(width + pad * 2, Graphic.ScaleBy(control.Scaling, 48)), Graphic.ScaleBy(control.Scaling, 200));
            lock (sync)
            {
                labelKey = key;
                labelCached = width;
            }
            return width;
        }

        static void drawLabel(Graphics g, Rectangle bounds, string title, Color back, float scaling)
        {
            int width;
            lock (sync)
            {
                width = labelCached;
            }
            if (width <= 0)
            {
                return;
            }
            var gap = Graphic.ScaleBy(scaling, 2);
            var area = new Rectangle(bounds.Left - width, bounds.Top, width - gap, bounds.Height);
            using (var font = labelFont(Graphic.ScaleBy(scaling, Config.TabHeight)))
            {
                using (var brush = new SolidBrush(back))
                {
                    g.FillRectangle(brush, area);
                }
                var pad = Graphic.ScaleBy(scaling, 6);
                drawText(g, title, font, new Rectangle(area.Left + pad, area.Top, area.Width - pad * 2, area.Height), labelFlags);
            }
        }

        static void drawChip(Graphics g, Rectangle rect, string title, Color back, float scaling)
        {
            if (rect.Width < (int)(80 * scaling))
            {
                return;
            }
            using (var font = new Font("Segoe UI", 7f * scaling, FontStyle.Bold))
            {
                var flags = labelFlags;
                var size = TextRenderer.MeasureText(g, title, font, new Size(int.MaxValue, int.MaxValue), flags);
                var pad = (int)(3 * scaling);
                var width = Math.Min(size.Width + pad * 2, rect.Width * 2 / 5);
                var height = size.Height + 2;
                var x = rect.Right - width - (int)(22 * scaling);
                var y = rect.Top + 1;
                using (var brush = new SolidBrush(back))
                {
                    g.FillRectangle(brush, x, y, width, height);
                }
                drawText(g, title, font, new Rectangle(x + pad, y, width - pad * 2, height), flags);
            }
        }

        static string rowKey(QTabItem tab)
        {
            var entry = match(tab.CurrentPath);
            return entry != null && entry.groupTabs && entry.ownRow ? entry.key : string.Empty;
        }

        public static int rowOffset(QTabControl control, int index)
        {
            if (index < 0 || index >= control.Tabs.Count)
            {
                return 0;
            }
            return rowKey(control.Tabs[index]).Length > 0 ? labelWidth(control) : 0;
        }

        public static bool breaksBefore(QTabControl control, int index, int used, int width, int limit)
        {
            var tabs = control.Tabs;
            if (index <= 0 || index >= tabs.Count)
            {
                return false;
            }
            if (rowKey(tabs[index - 1]) != rowKey(tabs[index]))
            {
                return true;
            }
            return index == tabs.Count - 1 && control.PlusButton && used > rowOffset(control, index) && used + width + Graphic.ScaleBy(control.Scaling, 36) > limit;
        }

        public static void attach(QTTabBarClass tabBar)
        {
            new Grouper(tabBar).start();
        }

        sealed class Grouper
        {
            readonly QTTabBarClass tabBar;
            readonly Timer timer = new Timer();
            int seenVersion;
            bool menuHooked;
            ToolStripMenuItem menuItem;
            ToolStripSeparatorEx menuSeparator;

            public Grouper(QTTabBarClass tabBar)
            {
                this.tabBar = tabBar;
            }

            public void start()
            {
                timer.Interval = groupInterval;
                timer.Tick += onTick;
                timer.Start();
            }

            void hookMenu()
            {
                if (menuHooked || tabBar.contextMenuBar == null)
                {
                    return;
                }
                menuHooked = true;
                menuItem = new ToolStripMenuItem();
                menuItem.Text = "Super groups...";
                menuItem.Click += onMenuClick;
                menuSeparator = new ToolStripSeparatorEx();
                tabBar.contextMenuBar.Opening += onMenuOpening;
            }

            void onMenuOpening(object sender, CancelEventArgs e)
            {
                var items = tabBar.contextMenuBar.Items;
                if (e.Cancel || items.Contains(menuItem))
                {
                    return;
                }
                items.Insert(0, menuItem);
                items.Insert(1, menuSeparator);
            }

            void onMenuClick(object sender, EventArgs e)
            {
                SuperGroupsForm.showEditor(tabBar.tabControl);
            }

            void onTick(object sender, EventArgs e)
            {
                try
                {
                    hookMenu();
                    var control = tabBar.tabControl;
                    if (control == null || control.IsDisposed)
                    {
                        timer.Dispose();
                        return;
                    }
                    if (Control.MouseButtons != MouseButtons.None)
                    {
                        return;
                    }
                    arrange(control);
                }
                catch (Exception ex)
                {
                    timer.Dispose();
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                }
            }

            void arrange(QTabControl control)
            {
                var all = snapshot();
                var keys = new List<string>();
                foreach (var entry in all)
                {
                    if (entry.groupTabs && !keys.Contains(entry.key))
                    {
                        keys.Add(entry.key);
                    }
                }
                var tabs = new List<QTabItem>(control.Tabs);
                var matches = new Entry[tabs.Count];
                var groupOf = new int[tabs.Count];
                for (var i = 0; i < tabs.Count; i++)
                {
                    var entry = match(tabs[i].CurrentPath);
                    groupOf[i] = -1;
                    if (entry != null && entry.groupTabs)
                    {
                        matches[i] = entry;
                        groupOf[i] = keys.IndexOf(entry.key);
                    }
                }
                var order = new List<int>();
                for (var group = 0; group < keys.Count; group++)
                {
                    for (var i = 0; i < tabs.Count; i++)
                    {
                        if (groupOf[i] == group)
                        {
                            order.Add(i);
                        }
                    }
                }
                for (var i = 0; i < tabs.Count; i++)
                {
                    if (groupOf[i] < 0)
                    {
                        order.Add(i);
                    }
                }
                var moved = false;
                for (var p = 0; p < order.Count; p++)
                {
                    if (order[p] != p)
                    {
                        moved = true;
                        break;
                    }
                }
                if (moved)
                {
                    control.SuspendTabLayout(false);
                    try
                    {
                        for (var p = 0; p < order.Count; p++)
                        {
                            var index = control.Tabs.IndexOf(tabs[order[p]]);
                            if (index >= 0 && index != p)
                            {
                                control.Tabs.Swap(index, p);
                            }
                        }
                        if (control.SelectedTab != null)
                        {
                            control.EnsureVisible(control.SelectedTab);
                        }
                    }
                    finally
                    {
                        control.ResumeTabLayout();
                    }
                }
                var changed = moved;
                if (!moved && seenVersion != version)
                {
                    control.SuspendTabLayout(false);
                    control.ResumeTabLayout();
                    changed = true;
                }
                seenVersion = version;
                var seen = new List<int>();
                for (var p = 0; p < order.Count; p++)
                {
                    var i = order[p];
                    string want = null;
                    if (groupOf[i] >= 0 && !seen.Contains(groupOf[i]))
                    {
                        seen.Add(groupOf[i]);
                        if (matches[i].title.Length > 0 || matches[i].ownRow)
                        {
                            want = matches[i].title;
                        }
                    }
                    var has = chips.TryGetValue(tabs[i], out var chip);
                    if ((has ? chip.title : null) != want)
                    {
                        if (has)
                        {
                            chips.Remove(tabs[i]);
                        }
                        if (want != null)
                        {
                            var made = new Chip();
                            made.title = want;
                            chips.Add(tabs[i], made);
                        }
                        changed = true;
                    }
                }
                if (changed)
                {
                    control.Invalidate();
                }
            }
        }
    }

    sealed class SuperGroupsForm : Form
    {
        const string defaultColor = "#E04040";
        const int colTitle = 0;
        const int colFolder = 1;
        const int colBrowse = 2;
        const int colColor = 3;
        const int colColorTabs = 4;
        const int colGroupTabs = 5;
        const int colOwnRow = 6;

        static SuperGroupsForm instance;
        Control owner;
        DataGridView grid;
        bool loading;

        public static void showEditor(Control tabControl)
        {
            if (instance == null || instance.IsDisposed)
            {
                instance = new SuperGroupsForm(tabControl);
                instance.Show();
            }
            else
            {
                instance.Activate();
            }
        }

        SuperGroupsForm(Control tabControl)
        {
            owner = tabControl;
            Text = "Super groups";
            ClientSize = new Size(850, 380);
            StartPosition = FormStartPosition.CenterScreen;
            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = true;
            grid.AllowUserToResizeRows = false;
            grid.Columns.Add("title", "Title");
            grid.Columns.Add("path", "Folder (applies to everything inside)");
            var browse = new DataGridViewButtonColumn();
            browse.HeaderText = "";
            browse.Text = "...";
            browse.UseColumnTextForButtonValue = true;
            grid.Columns.Add(browse);
            grid.Columns.Add("color", "Color");
            var colorTabs = new DataGridViewCheckBoxColumn();
            colorTabs.HeaderText = "Color tabs";
            var groupTabs = new DataGridViewCheckBoxColumn();
            groupTabs.HeaderText = "Group tabs";
            var ownRow = new DataGridViewCheckBoxColumn();
            ownRow.HeaderText = "Own row";
            grid.Columns.Add(colorTabs);
            grid.Columns.Add(groupTabs);
            grid.Columns.Add(ownRow);
            grid.Columns[colTitle].Width = 150;
            grid.Columns[colFolder].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns[colBrowse].Width = 30;
            grid.Columns[colColor].Width = 80;
            grid.Columns[colColorTabs].Width = 75;
            grid.Columns[colGroupTabs].Width = 75;
            grid.Columns[colOwnRow].Width = 65;
            grid.CellValueChanged += onGridChanged;
            grid.RowsRemoved += onRowsRemoved;
            grid.DefaultValuesNeeded += onDefaultValues;
            grid.CellDoubleClick += onCellDoubleClick;
            grid.CellContentClick += onCellContentClick;
            grid.CurrentCellDirtyStateChanged += onDirty;
            base.Controls.Add(grid);
            var panel = new FlowLayoutPanel();
            panel.Dock = DockStyle.Bottom;
            panel.Height = 36;
            panel.Controls.Add(makeButton("Browse...", onBrowseClick));
            panel.Controls.Add(makeButton("Pick color...", onPickClick));
            panel.Controls.Add(makeButton("Move up", onUpClick));
            panel.Controls.Add(makeButton("Move down", onDownClick));
            panel.Controls.Add(makeButton("Delete group", onDeleteClick));
            base.Controls.Add(panel);
            loadRows();
            base.FormClosed += onFormClosed;
        }

        static Button makeButton(string text, EventHandler handler)
        {
            var button = new Button();
            button.Text = text;
            button.AutoSize = true;
            button.Click += handler;
            return button;
        }

        void loadRows()
        {
            loading = true;
            grid.Rows.Clear();
            foreach (var line in SuperGroups.readLines())
            {
                var entry = SuperGroups.parseLine(line);
                if (entry != null)
                {
                    var hex = SuperGroups.toHex(ColorTranslator.FromWin32(entry.color));
                    var index = grid.Rows.Add(entry.title, entry.folder, null, hex, entry.colorTabs, entry.groupTabs, entry.ownRow);
                    paintColorCell(grid.Rows[index]);
                }
            }
            loading = false;
        }

        void paintColorCell(DataGridViewRow row)
        {
            var style = row.Cells[colColor].Style;
            if (SuperGroups.tryParseHex(Convert.ToString(row.Cells[colColor].Value), out var color))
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

        static bool isChecked(DataGridViewCell cell)
        {
            return cell.Value is bool && (bool)cell.Value;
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
                var path = Convert.ToString(row.Cells[colFolder].Value).Trim();
                if (path.Length > 0 && SuperGroups.tryParseHex(Convert.ToString(row.Cells[colColor].Value), out var color))
                {
                    lines.Add(SuperGroups.makeLine(color, isChecked(row.Cells[colColorTabs]), isChecked(row.Cells[colGroupTabs]), isChecked(row.Cells[colOwnRow]), Convert.ToString(row.Cells[colTitle].Value), path));
                }
            }
            SuperGroups.writeLines(lines.ToArray());
            if (owner != null && !owner.IsDisposed)
            {
                owner.Invalidate();
            }
        }

        void onDirty(object sender, EventArgs e)
        {
            if (grid.IsCurrentCellDirty)
            {
                grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        void onGridChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.ColumnIndex == colColor)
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
            e.Row.Cells[colColor].Value = defaultColor;
            e.Row.Cells[colColorTabs].Value = true;
            e.Row.Cells[colGroupTabs].Value = true;
            e.Row.Cells[colOwnRow].Value = false;
        }

        void onCellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colColor && e.RowIndex >= 0)
            {
                pickColor();
            }
        }

        void onCellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == colBrowse && e.RowIndex >= 0)
            {
                grid.CurrentCell = grid.Rows[e.RowIndex].Cells[colFolder];
                browse();
            }
        }

        void onBrowseClick(object sender, EventArgs e)
        {
            browse();
        }

        void onPickClick(object sender, EventArgs e)
        {
            pickColor();
        }

        void onUpClick(object sender, EventArgs e)
        {
            move(-1);
        }

        void onDownClick(object sender, EventArgs e)
        {
            move(1);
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

        void browse()
        {
            var row = grid.CurrentRow;
            var start = row == null || row.IsNewRow ? string.Empty : Convert.ToString(row.Cells[colFolder].Value);
            var chosen = chooseFolder(start);
            if (chosen == null)
            {
                return;
            }
            var done = setCurrent(colFolder, chosen);
            if (done != null && Convert.ToString(done.Cells[colTitle].Value).Trim().Length == 0)
            {
                done.Cells[colTitle].Value = SuperGroups.folderName(chosen);
            }
        }

        string chooseFolder(string start)
        {
            var folder = Environment.ExpandEnvironmentVariables(start.Trim());
            string result = null;
            try
            {
                using (var dialog = new FileOpenDialogEx(false))
                {
                    if (folder.Length > 0 && Directory.Exists(folder))
                    {
                        using (var item = new ShellItem(folder, base.Handle, ResolveOption.Silent, 200))
                        {
                            dialog.SetDefaultFolder(item);
                        }
                    }
                    if (dialog.ShowDialog(base.Handle) == DialogResult.OK)
                    {
                        var array = dialog.ShellItemArray;
                        try
                        {
                            var list = array.ExtractToPidl();
                            if (list.Count == 1 && list[0] != IntPtr.Zero)
                            {
                                using (var item = new ShellItem(list[0], false))
                                {
                                    if (item.HasPath)
                                    {
                                        result = item.Path;
                                    }
                                }
                            }
                            list.FreePidls();
                        }
                        finally
                        {
                            if (array != null)
                            {
                                Marshal.ReleaseComObject(array);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DebugUtil.AppendToCriticalExceptionLog(ex, null);
                using (var fallback = new FolderBrowserDialog())
                {
                    if (folder.Length > 0 && Directory.Exists(folder))
                    {
                        fallback.SelectedPath = folder;
                    }
                    result = fallback.ShowDialog(this) == DialogResult.OK ? fallback.SelectedPath : null;
                }
            }
            if (result != null && File.Exists(result))
            {
                result = Path.GetDirectoryName(result);
            }
            return result;
        }

        void move(int step)
        {
            var row = grid.CurrentRow;
            if (row == null || row.IsNewRow)
            {
                return;
            }
            var target = row.Index + step;
            if (target < 0 || target >= grid.Rows.Count - 1)
            {
                return;
            }
            loading = true;
            try
            {
                grid.Rows.Remove(row);
                grid.Rows.Insert(target, row);
                grid.CurrentCell = row.Cells[colTitle];
            }
            finally
            {
                loading = false;
            }
            apply();
        }

        void pickColor()
        {
            using (var dialog = new ColorDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    setCurrent(colColor, SuperGroups.toHex(dialog.Color));
                }
            }
        }

        DataGridViewRow setCurrent(int column, string value)
        {
            var row = grid.CurrentRow;
            if (row == null)
            {
                return null;
            }
            if (row.IsNewRow)
            {
                var index = grid.Rows.Add();
                row = grid.Rows[index];
                grid.CurrentCell = row.Cells[colTitle];
            }
            if (Convert.ToString(row.Cells[colColor].Value).Length == 0)
            {
                row.Cells[colColor].Value = defaultColor;
            }
            row.Cells[column].Value = value;
            return row;
        }
    }
}
