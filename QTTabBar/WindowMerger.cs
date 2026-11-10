using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
    static class WindowMerger
    {
        const int firstPoll = 10;
        const int pollInterval = 10;
        const int selectionTimeout = 700;
        const int maxLogSize = 262144;
        const string selectionValue = "StartUpSelection";

        static readonly ConditionalWeakTable<ExplorerManager, object> ownWindows = new ConditionalWeakTable<ExplorerManager, object>();
        static readonly ConditionalWeakTable<ExplorerManager, object> merging = new ConditionalWeakTable<ExplorerManager, object>();
        static readonly ConditionalWeakTable<ExplorerManager, Timeline> timelines = new ConditionalWeakTable<ExplorerManager, Timeline>();
        static readonly Timeline orphan = new Timeline();
        static readonly object logLock = new object();
        static int windowCount;

        public static void begin(QTTabBarClass tabBar)
        {
            try
            {
                var manager = tabBar.explorerManager;
                var dirty = ExplorerOpener.IsDirty;
                if (dirty)
                {
                    ownWindows.GetOrCreateValue(manager);
                }
                log(manager, "begin " + describe(manager) + " dirty=" + dirty + " tabs=" + tabBar.tabControl.TabCount + " capture=" + Config.Bool(Scts.CaptureWindow) + " restoring=" + InstanceManager.NowRestoringWindow + " shellProcess=" + QEnvironment.IsShellProcess + " pid=" + PInvoke.GetCurrentProcessId() + " pane=" + pane(manager) + " foreground=" + foreground());
            }
            catch (Exception ex)
            {
                DebugUtil.AppendToCriticalExceptionLog(ex, null);
            }
        }

        public static bool tryMerge(QTTabBarClass tabBar)
        {
            try
            {
                var manager = tabBar.explorerManager;
                if (manager == null)
                {
                    return reject(null, "no explorer manager");
                }
                var count = tabBar.tabControl.TabCount;
                log(manager, "tryMerge " + describe(manager) + " tabs=" + count + " path=" + firstPath(tabBar) + " pane=" + pane(manager) + " instances=" + instances(manager));
                if (count != 1)
                {
                    return reject(manager, "tab count " + count);
                }
                if (!Config.Bool(Scts.CaptureWindow))
                {
                    return reject(manager, "window capture is off");
                }
                if (InstanceManager.NowRestoringWindow)
                {
                    return reject(manager, "restoring window");
                }
                if (ExplorerManager.CurrentExplorerIsRooted)
                {
                    return reject(manager, "rooted explorer");
                }
                if (Control.ModifierKeys == Keys.Control)
                {
                    return reject(manager, "ctrl held");
                }
                if (ownWindows.TryGetValue(manager, out var own))
                {
                    return reject(manager, "window opened by QTTabBar (pending data at start)");
                }
                if (merging.TryGetValue(manager, out var active))
                {
                    return reject(manager, "merge already started");
                }
                var idl = tabBar.tabControl.Tabs[0].CurrentIDL;
                if (ShellMethods.IsIDLNullOrEmpty(idl))
                {
                    return reject(manager, "first tab has no item id list");
                }
                var blocked = capturableProblem(idl);
                if (blocked != null)
                {
                    return reject(manager, blocked);
                }
                var target = findTarget(manager, out var candidates);
                var remote = IntPtr.Zero;
                if (target == null)
                {
                    remote = findRemote();
                    if (remote == IntPtr.Zero)
                    {
                        return reject(manager, "no target window, candidates " + candidates + ", none in other processes");
                    }
                }
                merging.GetOrCreateValue(manager);
                new Job(manager, target, remote, idl).start();
                return true;
            }
            catch (Exception ex)
            {
                DebugUtil.AppendToCriticalExceptionLog(ex, null);
                log(tabBar.explorerManager, "no merge: error " + ex.GetType().Name + ": " + ex.Message);
            }
            return false;
        }

        static bool reject(ExplorerManager manager, string reason)
        {
            log(manager, "no merge: " + reason);
            return false;
        }

        static string capturableProblem(byte[] idl)
        {
            using (var item = new ShellItem(idl, false))
            {
                if (!item.Available)
                {
                    return "first tab folder not available";
                }
                if (WindowCaptureManager.IsExcluded(item))
                {
                    return "folder is excluded from capture: " + item.Path;
                }
                if (item.HasPath && PathString.IsDefaultPath(item.Path) && Config.Bool(Scts.NoCaptureWinKeyAndE))
                {
                    return "default path and no capture for Win+E";
                }
                return null;
            }
        }

        static ExplorerManager findTarget(ExplorerManager self, out int count)
        {
            var finder = new TargetFinder();
            foreach (var manager in InstanceManager.ExplorerManagerInstances)
            {
                if (manager != self && manager.FirstNavigationComplete && manager.Toolbars.IsTabBarAvailable && PInvoke.IsWindow(manager.ExplorerHandle))
                {
                    finder.candidates.Add(manager);
                }
            }
            count = finder.candidates.Count;
            if (count == 0)
            {
                return null;
            }
            var callback = new EnumWndProc(finder.visit);
            PInvoke.EnumWindows(callback, IntPtr.Zero);
            GC.KeepAlive(callback);
            return finder.found ?? finder.candidates[0];
        }

        static IntPtr findRemote()
        {
            var own = PInvoke.GetCurrentProcessId();
            foreach (var listener in MessageListenerWindow.Handles)
            {
                int pid;
                PInvoke.GetWindowThreadProcessId(listener, out pid);
                if (pid == own)
                {
                    continue;
                }
                var remote = PInvoke.SendMessage(listener, 32781, IntPtr.Zero, IntPtr.Zero);
                if (remote == IntPtr.Zero || !WindowUtil.IsExplorerManagerAvailable(remote))
                {
                    continue;
                }
                PInvoke.GetWindowThreadProcessId(remote, out pid);
                var explorer = PInvoke.SendMessage(remote, 47616, 7, 0);
                if (pid != own && explorer != IntPtr.Zero && PInvoke.IsWindowVisible(explorer))
                {
                    return remote;
                }
            }
            return IntPtr.Zero;
        }

        static void writeSelection(string path)
        {
            using (var key = RegistryUtil.OpenUserRoot("Volatile", true, true))
            {
                key.SetValue(selectionValue, PathString.LimitLength(path, 5120));
            }
        }

        static void clearSelection()
        {
            using (var key = RegistryUtil.OpenUserRoot("Volatile", true, true))
            {
                key.DeleteValue(selectionValue, false);
            }
        }

        static string logPath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QTTabBar", "WindowMerge.log");
            }
        }

        static void log(ExplorerManager origin, string text)
        {
            try
            {
                var timeline = orphan;
                if (origin != null)
                {
                    if (!timelines.TryGetValue(origin, out timeline))
                    {
                        timeline = timelines.GetOrCreateValue(origin);
                        timeline.start = Stopwatch.GetTimestamp();
                        timeline.id = System.Threading.Interlocked.Increment(ref windowCount);
                    }
                }
                var elapsed = (Stopwatch.GetTimestamp() - timeline.start) * 1000 / Stopwatch.Frequency;
                var line = DateTime.Now.ToString("HH:mm:ss.fff") + " w" + timeline.id + " t" + System.Threading.Thread.CurrentThread.ManagedThreadId + " +" + elapsed + "ms " + text + Environment.NewLine;
                lock (logLock)
                {
                    var path = logPath;
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    var info = new FileInfo(path);
                    if (info.Exists && info.Length > maxLogSize)
                    {
                        var old = path + ".old";
                        File.Delete(old);
                        File.Move(path, old);
                    }
                    File.AppendAllText(path, line, new UTF8Encoding(false));
                }
            }
            catch
            {
            }
        }

        static string hex(IntPtr value)
        {
            return "0x" + ((long)value).ToString("X");
        }

        static string describe(ExplorerManager manager)
        {
            try
            {
                var hwnd = manager.ExplorerHandle;
                return "hwnd=" + hex(hwnd) + " window=" + PInvoke.IsWindow(hwnd) + " visible=" + PInvoke.IsWindowVisible(hwnd) + " zoomed=" + PInvoke.IsZoomed(hwnd) + " firstNav=" + manager.FirstNavigationComplete + " bar=" + manager.Toolbars.IsTabBarAvailable;
            }
            catch
            {
                return "hwnd=?";
            }
        }

        static string pane(ExplorerManager manager)
        {
            try
            {
                var tree = WindowUtil.GetTreeView(manager.ShellBrowser);
                if (tree == IntPtr.Zero)
                {
                    return "none";
                }
                return hex(tree) + (PInvoke.IsWindowVisible(tree) ? " visible " : " hidden ") + PInvoke.GetWindowRect(tree).Width + "px";
            }
            catch
            {
                return "?";
            }
        }

        static string foreground()
        {
            try
            {
                var hwnd = PInvoke.GetForegroundWindow();
                int pid;
                PInvoke.GetWindowThreadProcessId(hwnd, out pid);
                var name = "?";
                try
                {
                    using (var process = Process.GetProcessById(pid))
                    {
                        name = process.ProcessName;
                    }
                }
                catch
                {
                }
                return hex(hwnd) + " class=" + PInvoke.GetClassName(hwnd) + " process=" + name + "(" + pid + ")";
            }
            catch
            {
                return "?";
            }
        }

        static string firstPath(QTTabBarClass tabBar)
        {
            try
            {
                return tabBar.tabControl.TabCount > 0 ? tabBar.tabControl.Tabs[0].CurrentPath : "-";
            }
            catch
            {
                return "?";
            }
        }

        static string instances(ExplorerManager self)
        {
            try
            {
                var text = new StringBuilder();
                foreach (var manager in InstanceManager.ExplorerManagerInstances)
                {
                    if (text.Length > 0)
                    {
                        text.Append("; ");
                    }
                    if (manager == self)
                    {
                        text.Append("self ");
                    }
                    text.Append(describe(manager));
                }
                return text.Length == 0 ? "none" : text.ToString();
            }
            catch
            {
                return "?";
            }
        }

        static void probe(ExplorerManager origin, ExplorerManager target, string label)
        {
            try
            {
                var bar = target.Toolbars.TabBar;
                if (bar != null)
                {
                    bar.BeginInvoke(new MethodInvoker(new Probe(origin, target, label).run));
                }
            }
            catch
            {
            }
        }

        sealed class Timeline
        {
            public long start;
            public int id;
        }

        sealed class TargetFinder
        {
            public List<ExplorerManager> candidates = new List<ExplorerManager>();
            public ExplorerManager found;

            public bool visit(IntPtr hwnd, IntPtr lParam)
            {
                foreach (var manager in candidates)
                {
                    if (manager.ExplorerHandle == hwnd)
                    {
                        found = manager;
                        return false;
                    }
                }
                return true;
            }
        }

        sealed class Probe
        {
            readonly ExplorerManager origin;
            readonly ExplorerManager target;
            readonly string label;

            public Probe(ExplorerManager origin, ExplorerManager target, string label)
            {
                this.origin = origin;
                this.target = target;
                this.label = label;
            }

            public void run()
            {
                log(origin, label + " " + describe(target) + " pane=" + pane(target));
            }
        }

        sealed class Job
        {
            readonly ExplorerManager manager;
            readonly ExplorerManager first;
            readonly IntPtr remote;
            readonly byte[] idl;
            readonly Timer timer = new Timer();
            int started;
            IntPtr targetWindow;
            bool wasZoomed;
            bool reshown;
            bool sent;

            public Job(ExplorerManager manager, ExplorerManager first, IntPtr remote, byte[] idl)
            {
                this.manager = manager;
                this.first = first;
                this.remote = remote;
                this.idl = idl;
            }

            public void start()
            {
                try
                {
                    started = Environment.TickCount;
                    var description = "";
                    if (first != null)
                    {
                        targetWindow = first.ExplorerHandle;
                        wasZoomed = PInvoke.IsZoomed(targetWindow);
                        probe(manager, first, "job: target before");
                        WindowUtil.BringExplorerToFront(targetWindow);
                        description = describe(first);
                    }
                    else
                    {
                        targetWindow = PInvoke.SendMessage(remote, 47616, 7, 0);
                        wasZoomed = PInvoke.IsZoomed(targetWindow);
                        PInvoke.AllowSetForegroundWindow(remote);
                        WindowUtil.BringExplorerToFront(targetWindow);
                        description = "other process, manager " + hex(remote) + " explorer " + hex(targetWindow) + " zoomed=" + wasZoomed;
                    }
                    PInvoke.ShowWindow(manager.ExplorerHandle, SHOWWINDOW.HIDE);
                    log(manager, "job: started, new window hidden, target " + description);
                    timer.Interval = firstPoll;
                    timer.Tick += onTick;
                    timer.Start();
                }
                catch (Exception ex)
                {
                    timer.Dispose();
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                    restore("start failed: " + ex.GetType().Name + ": " + ex.Message);
                }
            }

            void onTick(object sender, EventArgs e)
            {
                timer.Stop();
                try
                {
                    if (!PInvoke.IsWindow(manager.ExplorerHandle))
                    {
                        timer.Dispose();
                        log(manager, "job: new window is gone");
                        return;
                    }
                    if (PInvoke.IsWindowVisible(manager.ExplorerHandle))
                    {
                        if (!reshown)
                        {
                            reshown = true;
                            log(manager, "job: new window was shown again, hiding it");
                        }
                        PInvoke.ShowWindow(manager.ExplorerHandle, SHOWWINDOW.HIDE);
                    }
                    var selection = readSelection();
                    var waited = Environment.TickCount - started;
                    if (selection != null || waited >= selectionTimeout)
                    {
                        timer.Dispose();
                        log(manager, "job: selection " + (selection != null ? "found" : "not found") + " after " + waited + "ms");
                        finish(selection);
                        return;
                    }
                    timer.Interval = pollInterval;
                    timer.Start();
                }
                catch (Exception ex)
                {
                    timer.Dispose();
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                    if (sent)
                    {
                        log(manager, "job: error after send " + ex.GetType().Name + ": " + ex.Message);
                        close();
                    }
                    else
                    {
                        restore("error " + ex.GetType().Name + ": " + ex.Message);
                    }
                }
            }

            byte[] readSelection()
            {
                try
                {
                    var items = manager.View.GetSelectionItemIDList(true, null);
                    if (items != null && items.Count > 0)
                    {
                        return (byte[])items[0];
                    }
                }
                catch
                {
                }
                return null;
            }

            void finish(byte[] selection)
            {
                ExplorerManager target = null;
                var count = 0;
                var handle = remote;
                if (first != null)
                {
                    target = findTarget(manager, out count);
                    if (target == null)
                    {
                        restore("target window is gone");
                        return;
                    }
                    handle = target.Handle;
                }
                else if (!WindowUtil.IsExplorerManagerAvailable(handle))
                {
                    restore("target window in the other process is gone");
                    return;
                }
                string path = null;
                if (selection != null)
                {
                    using (var item = new ShellItem(selection, false))
                    {
                        if (item.HasPath)
                        {
                            path = item.Path;
                        }
                    }
                }
                var options = (BarCommandOptions)0;
                if (!string.IsNullOrEmpty(path))
                {
                    writeSelection(path);
                    options = BarCommandOptions.StartUpSelection;
                }
                var idls = new List<ItemIDList>();
                idls.Add((ItemIDList)idl);
                PInvoke.AllowSetForegroundWindow(handle);
                var sendStart = Environment.TickCount;
                var result = InterProcessCommunication.SendSerializedData<byte[]>(handle, IntPtr.Zero, 16, idls.ToByteArray(), (int)options, (int)TargetView.None, 0);
                log(manager, "job: ipc " + (result != IntPtr.Zero ? "accepted" : "refused") + " in " + (Environment.TickCount - sendStart) + "ms, selection " + (path ?? "none"));
                if (result == IntPtr.Zero)
                {
                    clearSelection();
                    restore("target refused the tab");
                    return;
                }
                sent = true;
                if (target != null)
                {
                    WindowUtil.BringExplorerToFront(target.ExplorerHandle);
                    keepMaximized();
                    probe(manager, target, "job: target after");
                    if (Config.Bool(Scts.RestoreAlways) || count == 1)
                    {
                        var bar = target.Toolbars.TabBar;
                        if (bar != null)
                        {
                            bar.BeginInvoke(new MethodInvoker(new Saver(manager, bar).run));
                        }
                    }
                }
                else
                {
                    WindowUtil.BringExplorerToFront(targetWindow);
                    keepMaximized();
                    log(manager, "job: target is in another process, its tabs are saved when it closes");
                }
                close();
            }

            void keepMaximized()
            {
                if (wasZoomed && PInvoke.IsWindow(targetWindow) && !PInvoke.IsZoomed(targetWindow))
                {
                    PInvoke.ShowWindow(targetWindow, SHOWWINDOW.SHOWMAXIMIZED);
                    log(manager, "job: target was maximized and is maximized again");
                }
            }

            void close()
            {
                try
                {
                    var closeStart = Environment.TickCount;
                    WindowUtil.CloseExplorer(manager.ExplorerHandle, WMCLOSEARG.CloseWindowWithoutSaving);
                    log(manager, "job: new window closed in " + (Environment.TickCount - closeStart) + "ms, total " + (Environment.TickCount - started) + "ms");
                }
                catch (Exception ex)
                {
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                }
            }

            void restore(string reason)
            {
                try
                {
                    log(manager, "job: new window restored, " + reason);
                    if (PInvoke.IsWindow(manager.ExplorerHandle))
                    {
                        WindowUtil.BringExplorerToFront(manager.ExplorerHandle);
                    }
                }
                catch (Exception ex)
                {
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                }
            }
        }

        sealed class Saver
        {
            readonly ExplorerManager origin;
            readonly QTTabBarClass tabBar;

            public Saver(ExplorerManager origin, QTTabBarClass tabBar)
            {
                this.origin = origin;
                this.tabBar = tabBar;
            }

            public void run()
            {
                try
                {
                    var logs = new List<LogData>();
                    var locks = new List<bool>();
                    var groups = new List<GroupItemInfo>();
                    var active = tabBar.tabManager.ActiveTab;
                    for (var i = 0; i < tabBar.tabControl.TabCount; i++)
                    {
                        var tab = tabBar.tabControl.Tabs[i];
                        var data = tab.CurrentLogData;
                        if (data != null && !ShellMethods.IsIDLNullOrEmpty(data.IDL))
                        {
                            var copy = data.Clone();
                            copy.Active = tab == active;
                            logs.Add(copy);
                            groups.Add(tab.Group);
                            locks.Add(tab.Locked);
                        }
                    }
                    RestorationData.Save(logs, locks, groups, TargetView.Default);
                    WindowMerger.log(origin, "saver: saved " + logs.Count + " tabs");
                }
                catch (Exception ex)
                {
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                }
            }
        }
    }
}
