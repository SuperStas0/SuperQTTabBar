using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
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
        const int maxTitles = 64;
        const TextFormatFlags labelFlags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter;

        static readonly ConditionalWeakTable<QTabItem, Chip> chips = new ConditionalWeakTable<QTabItem, Chip>();
        static readonly object sync = new object();
        static List<Entry> entries = new List<Entry>();
        static List<Entry> specific = new List<Entry>();
        static Dictionary<string, Entry> cache = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
        static DateTime lastWrite = DateTime.MinValue;
        static int lastCheck;
        static int version;
        static readonly List<Grouper> groupers = new List<Grouper>();
        static FileSystemWatcher watcher;
        static volatile bool stale;
        static int labelVersion = -1;
        static int labelHeight;
        static float labelScaling;
        static int labelCached;

        [ThreadStatic]
        static Dictionary<string, Bitmap> titles;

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
            watch();
            notify();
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

        static void watch()
        {
            lock (sync)
            {
                if (watcher != null)
                {
                    return;
                }
                FileSystemWatcher made = null;
                try
                {
                    var folder = Path.GetDirectoryName(filePath);
                    if (!Directory.Exists(folder))
                    {
                        return;
                    }
                    made = new FileSystemWatcher(folder, "*.txt");
                    made.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size;
                    made.Changed += onFileChanged;
                    made.Created += onFileChanged;
                    made.Deleted += onFileChanged;
                    made.Renamed += onFileRenamed;
                    made.Error += onWatchError;
                    made.EnableRaisingEvents = true;
                    watcher = made;
                    stale = true;
                }
                catch
                {
                    if (made != null)
                    {
                        made.Dispose();
                    }
                }
            }
        }

        static void onFileChanged(object sender, FileSystemEventArgs e)
        {
            stale = true;
            notify();
        }

        static void onFileRenamed(object sender, RenamedEventArgs e)
        {
            stale = true;
            notify();
        }

        static void onWatchError(object sender, ErrorEventArgs e)
        {
            lock (sync)
            {
                watcher = null;
            }
            ((FileSystemWatcher)sender).Dispose();
            watch();
            notify();
        }

        static void notify()
        {
            Grouper[] all;
            lock (sync)
            {
                all = groupers.ToArray();
            }
            foreach (var grouper in all)
            {
                grouper.post();
            }
        }

        static void refresh()
        {
            if (watcher != null)
            {
                if (stale)
                {
                    stale = false;
                    reload();
                }
                return;
            }
            var now = Environment.TickCount;
            if (lastCheck == 0 || now - lastCheck > 1000)
            {
                lastCheck = now;
                if (currentWrite() != lastWrite)
                {
                    reload();
                    notify();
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
            var scaling = control.Scaling;
            int current;
            lock (sync)
            {
                current = version;
                if (labelVersion == current && labelHeight == height && labelScaling == scaling)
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
                labelVersion = current;
                labelHeight = height;
                labelScaling = scaling;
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
            var area = new Rectangle(bounds.Left - width, bounds.Top, width - Graphic.ScaleBy(scaling, 2), bounds.Height);
            if (area.Width <= 0 || area.Height <= 0)
            {
                return;
            }
            var key = "l" + back.ToArgb() + "|" + area.Width + "|" + area.Height + "|" + scaling + "|" + Config.TabHeight + "|" + title;
            var image = findTitle(key);
            if (image == null)
            {
                var pad = Graphic.ScaleBy(scaling, 6);
                using (var font = labelFont(Graphic.ScaleBy(scaling, Config.TabHeight)))
                {
                    image = makeTitle(key, title, font, back, area.Size, pad);
                }
            }
            g.DrawImage(image, area);
        }

        static void drawChip(Graphics g, Rectangle rect, string title, Color back, float scaling)
        {
            if (rect.Width < (int)(80 * scaling))
            {
                return;
            }
            var limit = rect.Width * 2 / 5;
            var key = "c" + back.ToArgb() + "|" + limit + "|" + scaling + "|" + title;
            var image = findTitle(key);
            if (image == null)
            {
                using (var font = new Font("Segoe UI", 7f * scaling, FontStyle.Bold))
                {
                    var size = TextRenderer.MeasureText(g, title, font, new Size(int.MaxValue, int.MaxValue), labelFlags);
                    var pad = (int)(3 * scaling);
                    image = makeTitle(key, title, font, back, new Size(Math.Min(size.Width + pad * 2, limit), size.Height + 2), pad);
                }
            }
            g.DrawImage(image, new Rectangle(rect.Right - image.Width - (int)(22 * scaling), rect.Top + 1, image.Width, image.Height));
        }

        static Bitmap findTitle(string key)
        {
            if (titles == null)
            {
                titles = new Dictionary<string, Bitmap>();
            }
            return titles.TryGetValue(key, out var image) ? image : null;
        }

        static Bitmap makeTitle(string key, string title, Font font, Color back, Size size, int pad)
        {
            if (titles.Count >= maxTitles)
            {
                foreach (var old in titles.Values)
                {
                    old.Dispose();
                }
                titles.Clear();
            }
            var image = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppRgb);
            using (var g = Graphics.FromImage(image))
            {
                g.Clear(back);
                drawText(g, title, font, new Rectangle(pad, 0, size.Width - pad * 2, size.Height), labelFlags);
            }
            titles[key] = image;
            return image;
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
            watch();
            new Grouper(tabBar).start();
        }

        sealed class Grouper
        {
            readonly QTTabBarClass tabBar;
            readonly Timer timer = new Timer();
            int seenVersion;
            bool menuHooked;
            bool closed;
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
                var control = tabBar.tabControl;
                control.TabCountChanged += onTabsChanged;
                control.MultipleTabCountChanged += onTabsChanged;
                control.Invalidated += onInvalidated;
                control.Disposed += onDisposed;
                tabBar.explorerManager.NavigateComplete += onNavigated;
                lock (sync)
                {
                    groupers.Add(this);
                }
            }

            public void post()
            {
                try
                {
                    var control = tabBar.tabControl;
                    if (control.IsHandleCreated && !control.IsDisposed)
                    {
                        control.BeginInvoke(new MethodInvoker(schedule));
                    }
                }
                catch (InvalidOperationException)
                {
                }
            }

            void schedule()
            {
                if (!closed && !timer.Enabled)
                {
                    timer.Start();
                }
            }

            void onTabsChanged(object sender, QEventArgs e)
            {
                schedule();
            }

            void onInvalidated(object sender, InvalidateEventArgs e)
            {
                schedule();
            }

            void onNavigated(object sender, ExplorerManagerEventArgs e)
            {
                schedule();
            }

            void onDisposed(object sender, EventArgs e)
            {
                close();
            }

            void close()
            {
                closed = true;
                timer.Dispose();
                lock (sync)
                {
                    groupers.Remove(this);
                }
            }

            void hookMenu()
            {
                if (menuHooked || tabBar.contextMenuBar == null)
                {
                    return;
                }
                menuHooked = true;
                menuItem = new ToolStripMenuItem();
                menuItem.Text = "Super groups";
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
                        close();
                        return;
                    }
                    if (Control.MouseButtons != MouseButtons.None)
                    {
                        return;
                    }
                    if (menuHooked)
                    {
                        timer.Stop();
                    }
                    arrange(control);
                }
                catch (Exception ex)
                {
                    close();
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
        const int saveDelay = 300;
        const string swatchHex = "#E04040 #F0883E #E3B341 #3FB950 #2DB8A6 #4C8DFF #9B6BE8 #E85DA8";
        const string idleStatus = "Changes are saved automatically. Drop folders onto this window to add groups.";

        static SuperGroupsForm instance;

        Control owner;
        List<Row> rows = new List<Row>();
        Card listCard;
        Card detailCard;
        GroupListBox list;
        Panel detail;
        Label emptyLabel;
        Label status;
        Label hint;
        Preview preview;
        Field fieldTitle;
        Field fieldFolder;
        Field fieldHex;
        Swatches swatches;
        Toggle toggleColor;
        Toggle toggleGroup;
        Toggle toggleRow;
        FlatButton btnAdd;
        FlatButton btnUp;
        FlatButton btnDown;
        FlatButton btnBrowse;
        FlatButton btnDelete;
        FlatButton btnUndo;
        Timer saveTimer;
        ToolTip tip;
        Row undoRow;
        int undoIndex;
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
                if (instance.WindowState == FormWindowState.Minimized)
                {
                    instance.WindowState = FormWindowState.Normal;
                }
                instance.Activate();
            }
        }

        SuperGroupsForm(Control tabControl)
        {
            owner = tabControl;
            Ui.init(DeviceDpi / 96f);
            Text = "Super groups";
            ShowIcon = false;
            DoubleBuffered = true;
            AllowDrop = true;
            KeyPreview = true;
            Font = Ui.normal;
            BackColor = Ui.back;
            ClientSize = new Size(Ui.px(900), Ui.px(620));
            MinimumSize = new Size(Ui.px(820), Ui.px(580));
            StartPosition = FormStartPosition.CenterScreen;
            saveTimer = new Timer();
            saveTimer.Interval = saveDelay;
            saveTimer.Tick += onSaveTick;
            tip = new ToolTip();
            buildList();
            buildDetail();
            buildFooter();
            DragEnter += onDragEnter;
            DragDrop += onDragDrop;
            KeyDown += onKeyDown;
            FormClosed += onFormClosed;
            loadRows();
            showRow();
        }

        void buildList()
        {
            var margin = Ui.px(16);
            var bottom = Ui.px(48);
            var width = Ui.px(310);
            listCard = new Card();
            listCard.Bounds = new Rectangle(margin, margin, width, ClientSize.Height - margin - bottom);
            listCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            Controls.Add(listCard);
            var heading = makeLabel(listCard, "Groups", Ui.large, Ui.text, new Rectangle(Ui.px(18), Ui.px(14), Ui.px(90), Ui.px(30)));
            heading.TextAlign = ContentAlignment.MiddleLeft;
            btnAdd = new FlatButton("Add group", FlatButton.primary);
            btnAdd.Bounds = new Rectangle(width - Ui.px(16) - Ui.px(100), Ui.px(13), Ui.px(100), Ui.px(32));
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Click += onAdd;
            listCard.Controls.Add(btnAdd);
            btnDown = new FlatButton(string.Empty, FlatButton.secondary);
            btnDown.icon = FlatButton.iconDown;
            btnDown.Bounds = new Rectangle(btnAdd.Left - Ui.px(8) - Ui.px(32), Ui.px(13), Ui.px(32), Ui.px(32));
            btnDown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDown.Click += onDown;
            listCard.Controls.Add(btnDown);
            btnUp = new FlatButton(string.Empty, FlatButton.secondary);
            btnUp.icon = FlatButton.iconUp;
            btnUp.Bounds = new Rectangle(btnDown.Left - Ui.px(4) - Ui.px(32), Ui.px(13), Ui.px(32), Ui.px(32));
            btnUp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUp.Click += onUp;
            listCard.Controls.Add(btnUp);
            tip.SetToolTip(btnUp, "Move up (Alt+Up)");
            tip.SetToolTip(btnDown, "Move down (Alt+Down)");
            list = new GroupListBox(rows);
            list.AllowDrop = true;
            list.Bounds = new Rectangle(1, Ui.px(58), width - 2, listCard.Height - Ui.px(58) - Ui.px(8));
            list.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            list.selectionChanged = onSelection;
            list.reordered = onReordered;
            list.deleteRequested = onDeleteRequested;
            list.DragEnter += onDragEnter;
            list.DragDrop += onDragDrop;
            listCard.Controls.Add(list);
            listCard.AllowDrop = true;
            listCard.DragEnter += onDragEnter;
            listCard.DragDrop += onDragDrop;
        }

        void buildDetail()
        {
            var margin = Ui.px(16);
            var bottom = Ui.px(48);
            var left = Ui.px(16) + Ui.px(310) + Ui.px(16);
            detailCard = new Card();
            detailCard.Bounds = new Rectangle(left, margin, ClientSize.Width - left - margin, ClientSize.Height - margin - bottom);
            detailCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            detailCard.AllowDrop = true;
            detailCard.DragEnter += onDragEnter;
            detailCard.DragDrop += onDragDrop;
            Controls.Add(detailCard);
            var inner = new Rectangle(1, Ui.px(8), detailCard.Width - 2, detailCard.Height - Ui.px(16));
            emptyLabel = new Label();
            emptyLabel.Bounds = inner;
            emptyLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            emptyLabel.BackColor = Ui.card;
            emptyLabel.ForeColor = Ui.muted;
            emptyLabel.Font = Ui.normal;
            emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
            emptyLabel.Text = "Select a group, or click Add group.\r\nYou can also drop folders from Explorer onto this window.";
            emptyLabel.AllowDrop = true;
            emptyLabel.DragEnter += onDragEnter;
            emptyLabel.DragDrop += onDragDrop;
            detailCard.Controls.Add(emptyLabel);
            detail = new Panel();
            detail.Bounds = inner;
            detail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            detail.BackColor = Ui.card;
            detail.AutoScroll = true;
            detail.AllowDrop = true;
            detail.DragEnter += onDragEnter;
            detail.DragDrop += onDragDrop;
            detailCard.Controls.Add(detail);
            var pad = Ui.px(28);
            var full = detail.ClientSize.Width - pad * 2;
            var sideAnchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            preview = new Preview();
            preview.Bounds = new Rectangle(pad, Ui.px(20), full, Ui.px(88));
            preview.Anchor = sideAnchor;
            detail.Controls.Add(preview);
            makeLabel(detail, "Title", Ui.semibold, Ui.text, new Rectangle(pad, Ui.px(120), full, Ui.px(18)));
            fieldTitle = new Field();
            fieldTitle.Bounds = new Rectangle(pad, Ui.px(140), full, Ui.px(32));
            fieldTitle.Anchor = sideAnchor;
            fieldTitle.box.TextChanged += onTitleChanged;
            detail.Controls.Add(fieldTitle);
            makeLabel(detail, "Folder", Ui.semibold, Ui.text, new Rectangle(pad, Ui.px(184), full, Ui.px(18)));
            fieldFolder = new Field();
            fieldFolder.Bounds = new Rectangle(pad, Ui.px(204), full - Ui.px(108), Ui.px(32));
            fieldFolder.Anchor = sideAnchor;
            fieldFolder.box.TextChanged += onFolderChanged;
            fieldFolder.box.Leave += onFolderLeave;
            detail.Controls.Add(fieldFolder);
            btnBrowse = new FlatButton("Browse...", FlatButton.secondary);
            btnBrowse.Bounds = new Rectangle(pad + full - Ui.px(100), Ui.px(204), Ui.px(100), Ui.px(32));
            btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowse.Click += onBrowse;
            detail.Controls.Add(btnBrowse);
            hint = makeLabel(detail, string.Empty, Ui.small, Ui.muted, new Rectangle(pad, Ui.px(240), full, Ui.px(18)));
            hint.Anchor = sideAnchor;
            makeLabel(detail, "Color", Ui.semibold, Ui.text, new Rectangle(pad, Ui.px(268), full, Ui.px(18)));
            swatches = new Swatches();
            var parts = swatchHex.Split(' ');
            foreach (var part in parts)
            {
                SuperGroups.tryParseHex(part, out var swatch);
                swatches.colors.Add(swatch);
            }
            swatches.Bounds = new Rectangle(pad - Ui.px(4), Ui.px(288), Ui.px(34) * (swatches.colors.Count + 1) + Ui.px(8), Ui.px(34));
            swatches.colorPicked = onSwatch;
            swatches.morePicked = onMoreColors;
            detail.Controls.Add(swatches);
            fieldHex = new Field();
            fieldHex.Bounds = new Rectangle(pad + full - Ui.px(104), Ui.px(288), Ui.px(104), Ui.px(34));
            fieldHex.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            fieldHex.box.TextChanged += onHexChanged;
            fieldHex.box.MaxLength = 7;
            detail.Controls.Add(fieldHex);
            toggleColor = makeToggle("Color tabs", "Draw the tabs of this group in the group color", pad, 338, full, onColorTabs);
            toggleGroup = makeToggle("Group tabs", "Keep the tabs of this group together at the left of the tab bar", pad, 388, full, onGroupTabs);
            toggleRow = makeToggle("Own row", "Put the tabs of this group on a row of their own, with the title at the left", pad, 438, full, onOwnRow);
            btnDelete = new FlatButton("Delete group", FlatButton.danger);
            btnDelete.Bounds = new Rectangle(pad, Ui.px(496), Ui.px(120), Ui.px(32));
            btnDelete.Click += onDelete;
            detail.Controls.Add(btnDelete);
        }

        void buildFooter()
        {
            var margin = Ui.px(16);
            status = new Label();
            status.Bounds = new Rectangle(margin + Ui.px(4), ClientSize.Height - Ui.px(36), ClientSize.Width - margin * 2 - Ui.px(120), Ui.px(22));
            status.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            status.BackColor = Ui.back;
            status.ForeColor = Ui.muted;
            status.Font = Ui.small;
            status.TextAlign = ContentAlignment.MiddleLeft;
            status.Text = idleStatus;
            Controls.Add(status);
            btnUndo = new FlatButton("Undo", FlatButton.link);
            btnUndo.Bounds = new Rectangle(ClientSize.Width - margin - Ui.px(80), ClientSize.Height - Ui.px(40), Ui.px(80), Ui.px(28));
            btnUndo.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUndo.Visible = false;
            btnUndo.Click += onUndo;
            Controls.Add(btnUndo);
        }

        static Label makeLabel(Control parent, string text, Font font, Color color, Rectangle bounds)
        {
            var label = new Label();
            label.Text = text;
            label.Font = font;
            label.ForeColor = color;
            label.BackColor = parent.BackColor;
            label.AutoSize = false;
            label.Bounds = bounds;
            label.TextAlign = ContentAlignment.MiddleLeft;
            parent.Controls.Add(label);
            return label;
        }

        Toggle makeToggle(string title, string description, int x, int y, int width, EventHandler handler)
        {
            var toggle = new Toggle(title, description);
            toggle.Bounds = new Rectangle(x, Ui.px(y), width, Ui.px(50));
            toggle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            toggle.changed = handler;
            detail.Controls.Add(toggle);
            return toggle;
        }

        void loadRows()
        {
            foreach (var line in SuperGroups.readLines())
            {
                var entry = SuperGroups.parseLine(line);
                if (entry != null)
                {
                    var row = new Row();
                    row.title = entry.title;
                    row.folder = entry.folder;
                    row.color = ColorTranslator.FromWin32(entry.color);
                    row.colorTabs = entry.colorTabs;
                    row.groupTabs = entry.groupTabs;
                    row.ownRow = entry.ownRow;
                    rows.Add(row);
                }
            }
            list.selected = rows.Count > 0 ? 0 : -1;
            list.reload();
        }

        Row current()
        {
            return list.selected >= 0 && list.selected < rows.Count ? rows[list.selected] : null;
        }

        void showRow()
        {
            var row = current();
            var has = row != null;
            detail.Visible = has;
            emptyLabel.Visible = !has;
            updateButtons();
            preview.row = row;
            preview.Invalidate();
            if (!has)
            {
                return;
            }
            loading = true;
            fieldTitle.box.Text = row.title;
            fieldFolder.box.Text = row.folder;
            fieldHex.box.Text = SuperGroups.toHex(row.color);
            fieldHex.invalid = false;
            fieldHex.Invalidate();
            swatches.selected = row.color;
            swatches.Invalidate();
            toggleColor.setOn(row.colorTabs);
            toggleGroup.setOn(row.groupTabs);
            toggleRow.setOn(row.ownRow);
            toggleRow.Enabled = row.groupTabs;
            toggleRow.Invalidate();
            loading = false;
            checkFolder();
        }

        void updateButtons()
        {
            btnUp.Enabled = list.selected > 0;
            btnDown.Enabled = list.selected >= 0 && list.selected < rows.Count - 1;
        }

        void checkFolder()
        {
            var row = current();
            if (row == null)
            {
                return;
            }
            var text = row.folder.Trim();
            hint.ForeColor = Ui.muted;
            if (text.Length == 0)
            {
                hint.Text = "Choose the folder this group applies to.";
            }
            else if (!text.StartsWith("\\\\") && !Directory.Exists(Environment.ExpandEnvironmentVariables(text)))
            {
                hint.Text = "This folder does not exist right now.";
                hint.ForeColor = Ui.warn;
            }
            else
            {
                hint.Text = "Applies to this folder and everything inside it.";
            }
        }

        void touch()
        {
            list.Invalidate();
            preview.Invalidate();
            saveTimer.Stop();
            saveTimer.Start();
        }

        void flush()
        {
            saveTimer.Stop();
            var lines = new List<string>();
            foreach (var row in rows)
            {
                var path = row.folder.Trim();
                if (path.Length > 0)
                {
                    lines.Add(SuperGroups.makeLine(row.color, row.colorTabs, row.groupTabs, row.ownRow, row.title, path));
                }
            }
            SuperGroups.writeLines(lines.ToArray());
            if (owner != null && !owner.IsDisposed)
            {
                owner.Invalidate();
            }
        }

        void onSaveTick(object sender, EventArgs e)
        {
            flush();
        }

        void onSelection(object sender, EventArgs e)
        {
            showRow();
        }

        void onTitleChanged(object sender, EventArgs e)
        {
            var row = current();
            if (loading || row == null)
            {
                return;
            }
            row.title = fieldTitle.box.Text;
            touch();
        }

        void onFolderChanged(object sender, EventArgs e)
        {
            var row = current();
            if (loading || row == null)
            {
                return;
            }
            row.folder = fieldFolder.box.Text;
            touch();
        }

        void onFolderLeave(object sender, EventArgs e)
        {
            checkFolder();
        }

        void onHexChanged(object sender, EventArgs e)
        {
            var row = current();
            if (loading || row == null)
            {
                return;
            }
            var text = fieldHex.box.Text.Trim();
            if (text.Length > 0 && text[0] != '#')
            {
                text = "#" + text;
            }
            if (SuperGroups.tryParseHex(text, out var color))
            {
                row.color = color;
                fieldHex.invalid = false;
                swatches.selected = color;
                swatches.Invalidate();
                touch();
            }
            else
            {
                fieldHex.invalid = true;
            }
            fieldHex.Invalidate();
        }

        void setColor(Color color)
        {
            var row = current();
            if (row == null)
            {
                return;
            }
            row.color = color;
            loading = true;
            fieldHex.box.Text = SuperGroups.toHex(color);
            loading = false;
            fieldHex.invalid = false;
            fieldHex.Invalidate();
            swatches.selected = color;
            swatches.Invalidate();
            touch();
        }

        void onSwatch(object sender, EventArgs e)
        {
            setColor(swatches.picked);
        }

        void onMoreColors(object sender, EventArgs e)
        {
            var row = current();
            if (row == null)
            {
                return;
            }
            using (var dialog = new ColorDialog())
            {
                dialog.Color = row.color;
                dialog.FullOpen = true;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    setColor(dialog.Color);
                }
            }
        }

        void onColorTabs(object sender, EventArgs e)
        {
            var row = current();
            if (!loading && row != null)
            {
                row.colorTabs = toggleColor.on;
                touch();
            }
        }

        void onGroupTabs(object sender, EventArgs e)
        {
            var row = current();
            if (!loading && row != null)
            {
                row.groupTabs = toggleGroup.on;
                toggleRow.Enabled = row.groupTabs;
                toggleRow.Invalidate();
                touch();
            }
        }

        void onOwnRow(object sender, EventArgs e)
        {
            var row = current();
            if (!loading && row != null)
            {
                row.ownRow = toggleRow.on;
                touch();
            }
        }

        static string rowName(Row row)
        {
            if (row.title.Trim().Length > 0)
            {
                return row.title.Trim();
            }
            return row.folder.Trim().Length > 0 ? SuperGroups.folderName(row.folder) : "group";
        }

        Row addRow(string folder)
        {
            var row = new Row();
            row.color = swatches.colors[rows.Count % swatches.colors.Count];
            row.folder = folder;
            row.title = folder.Length > 0 ? SuperGroups.folderName(folder) : string.Empty;
            rows.Add(row);
            list.selected = rows.Count - 1;
            list.reload();
            list.ensureVisible(list.selected);
            showRow();
            touch();
            return row;
        }

        void onAdd(object sender, EventArgs e)
        {
            addRow(string.Empty);
            fieldTitle.box.Focus();
        }

        void deleteCurrent()
        {
            var index = list.selected;
            if (index < 0 || index >= rows.Count)
            {
                return;
            }
            undoRow = rows[index];
            undoIndex = index;
            rows.RemoveAt(index);
            list.selected = rows.Count == 0 ? -1 : Math.Min(index, rows.Count - 1);
            list.reload();
            showRow();
            status.Text = "Deleted " + rowName(undoRow) + ".";
            btnUndo.Visible = true;
            touch();
        }

        void onDelete(object sender, EventArgs e)
        {
            deleteCurrent();
        }

        void onDeleteRequested(object sender, EventArgs e)
        {
            deleteCurrent();
        }

        void onUndo(object sender, EventArgs e)
        {
            if (undoRow == null)
            {
                return;
            }
            var index = Math.Min(undoIndex, rows.Count);
            rows.Insert(index, undoRow);
            undoRow = null;
            list.selected = index;
            list.reload();
            list.ensureVisible(index);
            showRow();
            status.Text = idleStatus;
            btnUndo.Visible = false;
            touch();
        }

        void moveRow(int source, int target)
        {
            if (source < 0 || source >= rows.Count || target < 0 || target >= rows.Count || source == target)
            {
                return;
            }
            var row = rows[source];
            rows.RemoveAt(source);
            rows.Insert(target, row);
            list.selected = target;
            list.ensureVisible(target);
            updateButtons();
            touch();
        }

        void onUp(object sender, EventArgs e)
        {
            moveRow(list.selected, list.selected - 1);
        }

        void onDown(object sender, EventArgs e)
        {
            moveRow(list.selected, list.selected + 1);
        }

        void onReordered(object sender, EventArgs e)
        {
            moveRow(list.moveFrom, list.moveTo);
        }

        void onBrowse(object sender, EventArgs e)
        {
            var row = current();
            if (row == null)
            {
                return;
            }
            var chosen = chooseFolder(fieldFolder.box.Text);
            if (chosen == null)
            {
                return;
            }
            fieldFolder.box.Text = chosen;
            if (fieldTitle.box.Text.Trim().Length == 0)
            {
                fieldTitle.box.Text = SuperGroups.folderName(chosen);
            }
            checkFolder();
        }

        void onDragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        void onDragDrop(object sender, DragEventArgs e)
        {
            var paths = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (paths == null)
            {
                return;
            }
            foreach (var path in paths)
            {
                var folder = Directory.Exists(path) ? path : Path.GetDirectoryName(path);
                if (string.IsNullOrEmpty(folder))
                {
                    continue;
                }
                var found = findRow(folder);
                if (found >= 0)
                {
                    list.selected = found;
                    list.ensureVisible(found);
                    list.Invalidate();
                    showRow();
                }
                else
                {
                    addRow(folder);
                }
            }
        }

        int findRow(string folder)
        {
            var wanted = folder.Trim().TrimEnd('\\');
            for (var i = 0; i < rows.Count; i++)
            {
                if (string.Equals(rows[i].folder.Trim().TrimEnd('\\'), wanted, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        void onKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }

        void onFormClosed(object sender, FormClosedEventArgs e)
        {
            flush();
            instance = null;
            saveTimer.Dispose();
            tip.Dispose();
            Ui.release();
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
                            var pidls = array.ExtractToPidl();
                            if (pidls.Count == 1 && pidls[0] != IntPtr.Zero)
                            {
                                using (var item = new ShellItem(pidls[0], false))
                                {
                                    if (item.HasPath)
                                    {
                                        result = item.Path;
                                    }
                                }
                            }
                            pidls.FreePidls();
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

        sealed class Row
        {
            public string title = string.Empty;
            public string folder = string.Empty;
            public Color color;
            public bool colorTabs = true;
            public bool groupTabs = true;
            public bool ownRow;
        }

        static class Ui
        {
            public static float scale = 1f;
            public static Font normal;
            public static Font semibold;
            public static Font small;
            public static Font heading;
            public static Font large;
            public static Color back = Color.FromArgb(243, 243, 243);
            public static Color card = Color.White;
            public static Color border = Color.FromArgb(224, 224, 224);
            public static Color control = Color.FromArgb(205, 205, 205);
            public static Color line = Color.FromArgb(236, 236, 236);
            public static Color text = Color.FromArgb(28, 28, 28);
            public static Color muted = Color.FromArgb(104, 104, 104);
            public static Color warn = Color.FromArgb(176, 106, 0);
            public static Color danger = Color.FromArgb(196, 43, 28);
            public static Color accent = Color.FromArgb(0, 103, 192);

            public static void init(float dpiScale)
            {
                scale = dpiScale;
                accent = SystemColors.Highlight;
                normal = new Font("Segoe UI", 9f);
                semibold = new Font("Segoe UI Semibold", 9f);
                small = new Font("Segoe UI", 8.25f);
                heading = new Font("Segoe UI Semibold", 10f);
                large = new Font("Segoe UI Semibold", 12f);
            }

            public static void release()
            {
                normal.Dispose();
                semibold.Dispose();
                small.Dispose();
                heading.Dispose();
                large.Dispose();
            }

            public static int px(int value)
            {
                return (int)Math.Round(value * scale);
            }

            public static Color mix(Color start, Color end, float amount)
            {
                return Color.FromArgb((int)(start.R + (end.R - start.R) * amount), (int)(start.G + (end.G - start.G) * amount), (int)(start.B + (end.B - start.B) * amount));
            }

            public static bool isDark(Color color)
            {
                return color.R * 0.299 + color.G * 0.587 + color.B * 0.114 < 150;
            }

            public static GraphicsPath round(Rectangle rect, int radius)
            {
                var diameter = Math.Max(2, radius * 2);
                var path = new GraphicsPath();
                var arc = new Rectangle(rect.X, rect.Y, diameter, diameter);
                path.AddArc(arc, 180, 90);
                arc.X = rect.Right - diameter;
                path.AddArc(arc, 270, 90);
                arc.Y = rect.Bottom - diameter;
                path.AddArc(arc, 0, 90);
                arc.X = rect.X;
                path.AddArc(arc, 90, 90);
                path.CloseFigure();
                return path;
            }

            public static void fillRound(Graphics g, Color color, Rectangle rect, int radius)
            {
                using (var path = round(rect, radius))
                {
                    using (var brush = new SolidBrush(color))
                    {
                        g.FillPath(brush, path);
                    }
                }
            }

            public static void strokeRound(Graphics g, Color color, Rectangle rect, int radius, float width)
            {
                using (var path = round(rect, radius))
                {
                    using (var pen = new Pen(color, width))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }

            public static void drawText(Graphics g, string value, Font font, Rectangle rect, Color color, TextFormatFlags flags)
            {
                TextRenderer.DrawText(g, value, font, rect, color, flags | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            }
        }

        sealed class Card : Panel
        {
            public Card()
            {
                BackColor = Ui.card;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Parent != null ? Parent.BackColor : Ui.back);
                var rect = new Rectangle(0, 0, Width - 1, Height - 1);
                Ui.fillRound(g, Ui.card, rect, Ui.px(8));
                Ui.strokeRound(g, Ui.border, rect, Ui.px(8), 1f);
            }
        }

        sealed class FlatButton : Control
        {
            public const int primary = 0;
            public const int secondary = 1;
            public const int danger = 2;
            public const int link = 3;
            public const int iconUp = 1;
            public const int iconDown = 2;

            public int kind;
            public int icon;
            bool hover;
            bool pressed;

            public FlatButton(string caption, int buttonKind)
            {
                kind = buttonKind;
                Text = caption;
                Font = Ui.normal;
                Cursor = Cursors.Hand;
                Size = new Size(Ui.px(96), Ui.px(32));
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Parent != null ? Parent.BackColor : Ui.card);
                var rect = new Rectangle(0, 0, Width - 1, Height - 1);
                var radius = Ui.px(5);
                var textColor = Ui.text;
                if (kind == primary)
                {
                    var fill = Ui.accent;
                    if (pressed)
                    {
                        fill = Ui.mix(Ui.accent, Color.Black, 0.25f);
                    }
                    else if (hover)
                    {
                        fill = Ui.mix(Ui.accent, Color.Black, 0.12f);
                    }
                    Ui.fillRound(g, Enabled ? fill : Color.FromArgb(204, 204, 204), rect, radius);
                    textColor = Color.White;
                }
                else if (kind == secondary)
                {
                    var fill = pressed ? Color.FromArgb(234, 234, 234) : (hover ? Color.FromArgb(246, 246, 246) : Color.White);
                    Ui.fillRound(g, fill, rect, radius);
                    Ui.strokeRound(g, Ui.control, rect, radius, 1f);
                }
                else if (kind == danger)
                {
                    Ui.fillRound(g, Ui.mix(Color.White, Ui.danger, pressed ? 0.2f : (hover ? 0.1f : 0f)), rect, radius);
                    Ui.strokeRound(g, Ui.mix(Color.White, Ui.danger, 0.5f), rect, radius, 1f);
                    textColor = Ui.danger;
                }
                else
                {
                    textColor = hover ? Ui.mix(Ui.accent, Color.Black, 0.2f) : Ui.accent;
                }
                if (!Enabled)
                {
                    textColor = kind == primary ? Color.White : Color.FromArgb(165, 165, 165);
                }
                if (icon != 0)
                {
                    drawChevron(g, textColor);
                }
                else
                {
                    Ui.drawText(g, Text, Font, ClientRectangle, textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                }
                if (Focused && ShowFocusCues)
                {
                    Ui.strokeRound(g, Ui.accent, new Rectangle(1, 1, Width - 3, Height - 3), radius, 2f);
                }
            }

            void drawChevron(Graphics g, Color color)
            {
                var cx = Width / 2;
                var cy = Height / 2;
                var arm = Ui.px(5);
                var rise = Ui.px(3);
                using (var pen = new Pen(color, 1.8f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    if (icon == iconUp)
                    {
                        g.DrawLine(pen, cx - arm, cy + rise, cx, cy - rise);
                        g.DrawLine(pen, cx, cy - rise, cx + arm, cy + rise);
                    }
                    else
                    {
                        g.DrawLine(pen, cx - arm, cy - rise, cx, cy + rise);
                        g.DrawLine(pen, cx, cy + rise, cx + arm, cy - rise);
                    }
                }
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                base.OnMouseEnter(e);
                hover = true;
                Invalidate();
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                hover = false;
                pressed = false;
                Invalidate();
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                pressed = e.Button == MouseButtons.Left;
                Invalidate();
            }

            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);
                pressed = false;
                Invalidate();
            }

            protected override void OnEnabledChanged(EventArgs e)
            {
                base.OnEnabledChanged(e);
                Invalidate();
            }

            protected override void OnGotFocus(EventArgs e)
            {
                base.OnGotFocus(e);
                Invalidate();
            }

            protected override void OnLostFocus(EventArgs e)
            {
                base.OnLostFocus(e);
                Invalidate();
            }

            protected override void OnKeyDown(KeyEventArgs e)
            {
                base.OnKeyDown(e);
                if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
                {
                    OnClick(EventArgs.Empty);
                }
            }
        }

        sealed class Field : Panel
        {
            public TextBox box;
            public bool invalid;

            public Field()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                box = new TextBox();
                box.BorderStyle = BorderStyle.None;
                box.Font = Ui.normal;
                box.BackColor = Color.White;
                box.ForeColor = Ui.text;
                box.Enter += onBoxFocus;
                box.Leave += onBoxFocus;
                Controls.Add(box);
                Size = new Size(Ui.px(200), Ui.px(32));
                place();
            }

            void place()
            {
                box.Left = Ui.px(10);
                box.Width = Math.Max(10, Width - Ui.px(20));
                box.Top = Math.Max(0, (Height - box.Height) / 2);
            }

            void onBoxFocus(object sender, EventArgs e)
            {
                Invalidate();
            }

            protected override void OnResize(EventArgs eventargs)
            {
                base.OnResize(eventargs);
                place();
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                box.Focus();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Parent != null ? Parent.BackColor : Ui.card);
                var rect = new Rectangle(0, 0, Width - 1, Height - 1);
                var radius = Ui.px(5);
                Ui.fillRound(g, Color.White, rect, radius);
                Ui.strokeRound(g, invalid ? Ui.danger : Ui.control, rect, radius, 1f);
                if (box.Focused)
                {
                    using (var pen = new Pen(invalid ? Ui.danger : Ui.accent, 2f))
                    {
                        g.DrawLine(pen, radius, Height - 2, Width - 1 - radius, Height - 2);
                    }
                }
            }
        }

        sealed class Toggle : Control
        {
            public bool on;
            public EventHandler changed;
            string title;
            string description;

            public Toggle(string caption, string details)
            {
                title = caption;
                description = details;
                Cursor = Cursors.Hand;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }

            public void setOn(bool value)
            {
                on = value;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Parent != null ? Parent.BackColor : Ui.card);
                var switchWidth = Ui.px(40);
                var switchHeight = Ui.px(20);
                var textWidth = Width - switchWidth - Ui.px(20);
                var titleColor = Enabled ? Ui.text : Color.FromArgb(160, 160, 160);
                var detailColor = Enabled ? Ui.muted : Color.FromArgb(170, 170, 170);
                Ui.drawText(g, title, Ui.semibold, new Rectangle(0, Ui.px(6), textWidth, Ui.px(20)), titleColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                Ui.drawText(g, description, Ui.small, new Rectangle(0, Ui.px(26), textWidth, Ui.px(18)), detailColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                var track = new Rectangle(Width - switchWidth - 1, (Height - switchHeight) / 2 - 1, switchWidth - 1, switchHeight - 1);
                var knob = Ui.px(12);
                var knobX = on ? track.Right - Ui.px(4) - knob : track.X + Ui.px(4);
                var knobRect = new Rectangle(knobX, track.Y + (track.Height - knob) / 2, knob, knob);
                if (on)
                {
                    Ui.fillRound(g, Enabled ? Ui.accent : Color.FromArgb(190, 190, 190), track, track.Height / 2);
                    using (var brush = new SolidBrush(Color.White))
                    {
                        g.FillEllipse(brush, knobRect);
                    }
                }
                else
                {
                    Ui.fillRound(g, Color.White, track, track.Height / 2);
                    Ui.strokeRound(g, Enabled ? Color.FromArgb(120, 120, 120) : Color.FromArgb(200, 200, 200), track, track.Height / 2, 1.3f);
                    using (var brush = new SolidBrush(Enabled ? Color.FromArgb(96, 96, 96) : Color.FromArgb(200, 200, 200)))
                    {
                        g.FillEllipse(brush, knobRect);
                    }
                }
                if (Focused && ShowFocusCues)
                {
                    Ui.strokeRound(g, Ui.accent, Rectangle.Inflate(track, Ui.px(3), Ui.px(3)), track.Height / 2 + Ui.px(3), 1.5f);
                }
                using (var pen = new Pen(Ui.line))
                {
                    g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
                }
            }

            protected override void OnClick(EventArgs e)
            {
                base.OnClick(e);
                if (!Enabled)
                {
                    return;
                }
                on = !on;
                Invalidate();
                if (changed != null)
                {
                    changed(this, EventArgs.Empty);
                }
            }

            protected override void OnKeyDown(KeyEventArgs e)
            {
                base.OnKeyDown(e);
                if (e.KeyCode == Keys.Space)
                {
                    OnClick(EventArgs.Empty);
                }
            }

            protected override void OnEnabledChanged(EventArgs e)
            {
                base.OnEnabledChanged(e);
                Invalidate();
            }

            protected override void OnGotFocus(EventArgs e)
            {
                base.OnGotFocus(e);
                Invalidate();
            }

            protected override void OnLostFocus(EventArgs e)
            {
                base.OnLostFocus(e);
                Invalidate();
            }
        }

        sealed class Swatches : Control
        {
            public List<Color> colors = new List<Color>();
            public Color selected;
            public Color picked;
            public EventHandler colorPicked;
            public EventHandler morePicked;
            int hover = -1;

            public Swatches()
            {
                Cursor = Cursors.Hand;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }

            int diameter
            {
                get
                {
                    return Ui.px(26);
                }
            }

            int step
            {
                get
                {
                    return Ui.px(34);
                }
            }

            bool inPalette(Color color)
            {
                foreach (var item in colors)
                {
                    if (item.ToArgb() == color.ToArgb())
                    {
                        return true;
                    }
                }
                return false;
            }

            int hitTest(Point point)
            {
                var x = point.X - Ui.px(4);
                if (x < 0)
                {
                    return -1;
                }
                var index = x / step;
                if (index > colors.Count || x - index * step > diameter)
                {
                    return -1;
                }
                return index;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Parent != null ? Parent.BackColor : Ui.card);
                var custom = selected.A != 0 && !inPalette(selected);
                for (var i = 0; i <= colors.Count; i++)
                {
                    var circle = new Rectangle(Ui.px(4) + i * step, (Height - diameter) / 2, diameter, diameter);
                    var isCustom = i == colors.Count;
                    var isSelected = isCustom ? custom : selected.ToArgb() == colors[i].ToArgb();
                    var fill = isCustom ? (custom ? selected : Color.White) : colors[i];
                    using (var brush = new SolidBrush(fill))
                    {
                        g.FillEllipse(brush, circle);
                    }
                    if (isCustom)
                    {
                        using (var pen = new Pen(Ui.control, 1.2f))
                        {
                            g.DrawEllipse(pen, circle);
                        }
                        var plus = Ui.isDark(fill) ? Color.White : Ui.muted;
                        using (var pen = new Pen(plus, 1.6f))
                        {
                            var cx = circle.X + circle.Width / 2;
                            var cy = circle.Y + circle.Height / 2;
                            var arm = Ui.px(5);
                            g.DrawLine(pen, cx - arm, cy, cx + arm, cy);
                            g.DrawLine(pen, cx, cy - arm, cx, cy + arm);
                        }
                    }
                    if (isSelected)
                    {
                        using (var pen = new Pen(Ui.text, 2f))
                        {
                            g.DrawEllipse(pen, Rectangle.Inflate(circle, Ui.px(4), Ui.px(4)));
                        }
                    }
                    else if (i == hover)
                    {
                        using (var pen = new Pen(Color.FromArgb(190, 190, 190), 1.5f))
                        {
                            g.DrawEllipse(pen, Rectangle.Inflate(circle, Ui.px(3), Ui.px(3)));
                        }
                    }
                }
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                var index = hitTest(e.Location);
                if (index != hover)
                {
                    hover = index;
                    Invalidate();
                }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                hover = -1;
                Invalidate();
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                if (e.Button != MouseButtons.Left)
                {
                    return;
                }
                var index = hitTest(e.Location);
                if (index < 0)
                {
                    return;
                }
                if (index == colors.Count)
                {
                    if (morePicked != null)
                    {
                        morePicked(this, EventArgs.Empty);
                    }
                }
                else
                {
                    picked = colors[index];
                    if (colorPicked != null)
                    {
                        colorPicked(this, EventArgs.Empty);
                    }
                }
            }
        }

        sealed class Preview : Control
        {
            public Row row;

            public Preview()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
                Height = Ui.px(88);
            }

            static void drawTab(Graphics g, Rectangle rect, string caption, Color fill, bool tinted)
            {
                using (var brush = new SolidBrush(fill))
                {
                    g.FillRectangle(brush, rect);
                }
                using (var pen = new Pen(tinted ? Ui.mix(fill, Color.Black, 0.2f) : Color.FromArgb(200, 200, 200)))
                {
                    g.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
                }
                var textColor = tinted ? (Ui.isDark(fill) ? Color.White : Color.FromArgb(32, 32, 32)) : Ui.muted;
                Ui.drawText(g, caption, Ui.small, rect, textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }

            static void drawLabel(Graphics g, Rectangle rect, string caption, Color fill)
            {
                using (var brush = new SolidBrush(fill))
                {
                    g.FillRectangle(brush, rect);
                }
                var textColor = Ui.isDark(fill) ? Color.White : Color.FromArgb(32, 32, 32);
                Ui.drawText(g, caption, Ui.semibold, rect, textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Parent != null ? Parent.BackColor : Ui.card);
                var frame = new Rectangle(0, 0, Width - 1, Height - 1);
                Ui.fillRound(g, Color.FromArgb(247, 247, 247), frame, Ui.px(8));
                Ui.strokeRound(g, Ui.border, frame, Ui.px(8), 1f);
                Ui.drawText(g, "Preview", Ui.small, new Rectangle(Ui.px(14), Ui.px(8), Ui.px(120), Ui.px(16)), Ui.muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                if (row == null)
                {
                    return;
                }
                var name = row.title.Trim().Length > 0 ? row.title.Trim() : (row.folder.Trim().Length > 0 ? SuperGroups.folderName(row.folder) : "Group");
                var tabHeight = Ui.px(24);
                var tabWidth = Ui.px(66);
                var labelWidth = Ui.px(90);
                var gap = Ui.px(2);
                var left = Ui.px(14);
                var top = Ui.px(30);
                var neutral = Color.FromArgb(252, 252, 252);
                var member = row.colorTabs ? row.color : Color.FromArgb(240, 240, 240);
                var x = left;
                if (row.groupTabs && row.ownRow)
                {
                    drawLabel(g, new Rectangle(x, top, labelWidth, tabHeight), name, row.color);
                    x += labelWidth + gap;
                    for (var i = 0; i < 3; i++)
                    {
                        drawTab(g, new Rectangle(x, top, tabWidth, tabHeight), "Tab", member, row.colorTabs);
                        x += tabWidth + gap;
                    }
                    x = left;
                    var second = top + tabHeight + Ui.px(4);
                    for (var i = 0; i < 3; i++)
                    {
                        drawTab(g, new Rectangle(x, second, tabWidth, tabHeight), "Other", neutral, false);
                        x += tabWidth + gap;
                    }
                }
                else if (row.groupTabs)
                {
                    drawLabel(g, new Rectangle(x, top, labelWidth, tabHeight), name, row.color);
                    x += labelWidth;
                    for (var i = 0; i < 3; i++)
                    {
                        drawTab(g, new Rectangle(x, top, tabWidth, tabHeight), "Tab", member, row.colorTabs);
                        x += tabWidth + gap;
                    }
                    for (var i = 0; i < 2; i++)
                    {
                        drawTab(g, new Rectangle(x, top, tabWidth, tabHeight), "Other", neutral, false);
                        x += tabWidth + gap;
                    }
                }
                else
                {
                    for (var i = 0; i < 5; i++)
                    {
                        var isMember = i % 2 == 1;
                        drawTab(g, new Rectangle(x, top, tabWidth, tabHeight), isMember ? "Tab" : "Other", isMember ? member : neutral, isMember && row.colorTabs);
                        x += tabWidth + gap;
                    }
                }
            }
        }

        sealed class GroupListBox : ScrollableControl
        {
            public List<Row> rows;
            public int selected = -1;
            public int moveFrom;
            public int moveTo;
            public EventHandler selectionChanged;
            public EventHandler reordered;
            public EventHandler deleteRequested;
            int hover = -1;
            int downIndex = -1;
            int dropIndex;
            bool dragging;
            Point downPoint;

            public GroupListBox(List<Row> source)
            {
                rows = source;
                BackColor = Ui.card;
                AutoScroll = true;
                TabStop = true;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            }

            int rowHeight
            {
                get
                {
                    return Ui.px(60);
                }
            }

            public void reload()
            {
                AutoScrollMinSize = new Size(0, rows.Count * rowHeight + Ui.px(8));
                Invalidate();
            }

            public void ensureVisible(int index)
            {
                var top = index * rowHeight;
                var bottom = top + rowHeight + Ui.px(8);
                var shown = -AutoScrollPosition.Y;
                if (top < shown)
                {
                    AutoScrollPosition = new Point(0, top);
                }
                else if (bottom > shown + ClientSize.Height)
                {
                    AutoScrollPosition = new Point(0, bottom - ClientSize.Height);
                }
                Invalidate();
            }

            int hit(int y)
            {
                var value = y - AutoScrollPosition.Y - Ui.px(4);
                if (value < 0)
                {
                    return -1;
                }
                var index = value / rowHeight;
                return index < rows.Count ? index : -1;
            }

            void select(int index)
            {
                if (index < 0 || index >= rows.Count)
                {
                    return;
                }
                selected = index;
                ensureVisible(index);
                Invalidate();
                if (selectionChanged != null)
                {
                    selectionChanged(this, EventArgs.Empty);
                }
            }

            void requestMove(int step)
            {
                moveFrom = selected;
                moveTo = selected + step;
                if (reordered != null && moveFrom >= 0 && moveTo >= 0 && moveTo < rows.Count)
                {
                    reordered(this, EventArgs.Empty);
                }
            }

            static string initial(Row row)
            {
                var name = row.title.Trim().Length > 0 ? row.title.Trim() : (row.folder.Trim().Length > 0 ? SuperGroups.folderName(row.folder) : "?");
                return name.Length > 0 ? char.ToUpperInvariant(name[0]).ToString() : "?";
            }

            void paintRow(Graphics g, int index, Rectangle bounds)
            {
                var row = rows[index];
                var isSelected = index == selected;
                var radius = Ui.px(6);
                if (isSelected)
                {
                    Ui.fillRound(g, Ui.mix(Color.White, Ui.accent, 0.1f), bounds, radius);
                    Ui.fillRound(g, Ui.accent, new Rectangle(bounds.X, bounds.Y + Ui.px(14), Ui.px(3), bounds.Height - Ui.px(28)), Ui.px(1));
                }
                else if (index == hover)
                {
                    Ui.fillRound(g, Color.FromArgb(246, 246, 246), bounds, radius);
                }
                var swatch = new Rectangle(bounds.X + Ui.px(14), bounds.Y + (bounds.Height - Ui.px(34)) / 2, Ui.px(34), Ui.px(34));
                Ui.fillRound(g, row.color, swatch, Ui.px(8));
                Ui.drawText(g, initial(row), Ui.heading, swatch, Ui.isDark(row.color) ? Color.White : Color.FromArgb(32, 32, 32), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                var left = swatch.Right + Ui.px(12);
                var width = bounds.Right - left - Ui.px(10);
                var title = row.title.Trim().Length > 0 ? row.title.Trim() : (row.folder.Trim().Length > 0 ? SuperGroups.folderName(row.folder) : "Untitled group");
                Ui.drawText(g, title, Ui.heading, new Rectangle(left, bounds.Y + Ui.px(8), width, Ui.px(20)), Ui.text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                var hasFolder = row.folder.Trim().Length > 0;
                Ui.drawText(g, hasFolder ? row.folder.Trim() : "No folder set", Ui.small, new Rectangle(left, bounds.Y + Ui.px(28), width, Ui.px(18)), hasFolder ? Ui.muted : Ui.warn, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.PathEllipsis);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Ui.card);
                if (rows.Count == 0)
                {
                    Ui.drawText(g, "No groups yet", Ui.semibold, new Rectangle(0, Height / 2 - Ui.px(24), Width, Ui.px(22)), Ui.text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                    Ui.drawText(g, "Click Add group to create one.", Ui.small, new Rectangle(0, Height / 2, Width, Ui.px(20)), Ui.muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                    return;
                }
                var offset = AutoScrollPosition.Y;
                for (var i = 0; i < rows.Count; i++)
                {
                    var top = i * rowHeight + offset + Ui.px(4);
                    if (top + rowHeight < 0 || top > Height)
                    {
                        continue;
                    }
                    paintRow(g, i, new Rectangle(Ui.px(8), top, ClientSize.Width - Ui.px(16), rowHeight - Ui.px(4)));
                }
                if (dragging)
                {
                    var y = dropIndex * rowHeight + offset + Ui.px(2);
                    Ui.fillRound(g, Ui.accent, new Rectangle(Ui.px(14), y, ClientSize.Width - Ui.px(28), Ui.px(3)), Ui.px(1));
                }
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                Focus();
                if (e.Button != MouseButtons.Left)
                {
                    return;
                }
                downIndex = hit(e.Y);
                downPoint = e.Location;
                dragging = false;
                if (downIndex >= 0 && downIndex != selected)
                {
                    select(downIndex);
                }
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                if (e.Button == MouseButtons.Left && downIndex >= 0)
                {
                    if (!dragging && Math.Abs(e.Y - downPoint.Y) > SystemInformation.DragSize.Height)
                    {
                        dragging = true;
                    }
                    if (dragging)
                    {
                        var value = e.Y - AutoScrollPosition.Y - Ui.px(4) + rowHeight / 2;
                        dropIndex = value < 0 ? 0 : Math.Min(rows.Count, value / rowHeight);
                        Invalidate();
                        return;
                    }
                }
                var index = hit(e.Y);
                if (index != hover)
                {
                    hover = index;
                    Invalidate();
                }
            }

            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);
                var wasDragging = dragging;
                var source = downIndex;
                dragging = false;
                downIndex = -1;
                if (wasDragging)
                {
                    var target = dropIndex > source ? dropIndex - 1 : dropIndex;
                    Invalidate();
                    if (target != source && reordered != null)
                    {
                        moveFrom = source;
                        moveTo = target;
                        reordered(this, EventArgs.Empty);
                    }
                }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                hover = -1;
                Invalidate();
            }

            protected override void OnMouseWheel(MouseEventArgs e)
            {
                base.OnMouseWheel(e);
                Invalidate();
            }

            protected override void OnScroll(ScrollEventArgs se)
            {
                base.OnScroll(se);
                Invalidate();
            }

            protected override bool IsInputKey(Keys keyData)
            {
                var key = keyData & Keys.KeyCode;
                if (key == Keys.Up || key == Keys.Down)
                {
                    return true;
                }
                return base.IsInputKey(keyData);
            }

            protected override void OnKeyDown(KeyEventArgs e)
            {
                base.OnKeyDown(e);
                if (e.KeyCode == Keys.Up)
                {
                    if (e.Alt)
                    {
                        requestMove(-1);
                    }
                    else
                    {
                        select(Math.Max(0, selected - 1));
                    }
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Down)
                {
                    if (e.Alt)
                    {
                        requestMove(1);
                    }
                    else
                    {
                        select(selected < 0 ? 0 : Math.Min(rows.Count - 1, selected + 1));
                    }
                    e.Handled = true;
                }
                else if (e.KeyCode == Keys.Delete && selected >= 0 && deleteRequested != null)
                {
                    deleteRequested(this, EventArgs.Empty);
                    e.Handled = true;
                }
            }
        }
    }
}
