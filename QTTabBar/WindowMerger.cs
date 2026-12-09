using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
    static class WindowMerger
    {
        const int firstPoll = 10;
        const int pollInterval = 10;
        const int selectionTimeout = 700;
        const int keepInterval = 30;
        const string selectionValue = "StartUpSelection";

        static readonly ConditionalWeakTable<ExplorerManager, object> ownWindows = new ConditionalWeakTable<ExplorerManager, object>();
        static readonly ConditionalWeakTable<ExplorerManager, object> merging = new ConditionalWeakTable<ExplorerManager, object>();

        public static void begin(QTTabBarClass tabBar)
        {
            try
            {
                var manager = tabBar.explorerManager;
                if (ExplorerOpener.IsDirty)
                {
                    ownWindows.GetOrCreateValue(manager);
                }
                new Keeper(manager).start();
                SuperGroups.attach(tabBar);
                DialogSizer.start();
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
                if (manager == null || tabBar.tabControl.TabCount != 1)
                {
                    return false;
                }
                if (!Config.Bool(Scts.CaptureWindow) || InstanceManager.NowRestoringWindow || ExplorerManager.CurrentExplorerIsRooted || Control.ModifierKeys == Keys.Control)
                {
                    return false;
                }
                if (ownWindows.TryGetValue(manager, out var own) || merging.TryGetValue(manager, out var active))
                {
                    return false;
                }
                if (hasNativeTabs(manager))
                {
                    return false;
                }
                var idl = tabBar.tabControl.Tabs[0].CurrentIDL;
                if (ShellMethods.IsIDLNullOrEmpty(idl) || !isCapturable(idl))
                {
                    return false;
                }
                var target = findTarget(manager, out var candidates);
                var remote = IntPtr.Zero;
                if (target == null)
                {
                    remote = findRemote();
                    if (remote == IntPtr.Zero)
                    {
                        return false;
                    }
                }
                merging.GetOrCreateValue(manager);
                new Job(manager, target, remote, idl).start();
                return true;
            }
            catch (Exception ex)
            {
                DebugUtil.AppendToCriticalExceptionLog(ex, null);
            }
            return false;
        }

        static bool isCapturable(byte[] idl)
        {
            using (var item = new ShellItem(idl, false))
            {
                if (!item.Available || WindowCaptureManager.IsExcluded(item))
                {
                    return false;
                }
                return !(item.HasPath && PathString.IsDefaultPath(item.Path) && Config.Bool(Scts.NoCaptureWinKeyAndE));
            }
        }

        static bool hasNativeTabs(ExplorerManager manager)
        {
            var first = PInvoke.FindWindowEx(manager.ExplorerHandle, IntPtr.Zero, "ShellTabWindowClass", null);
            return first != IntPtr.Zero && PInvoke.FindWindowEx(manager.ExplorerHandle, first, "ShellTabWindowClass", null) != IntPtr.Zero;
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

        sealed class Keeper
        {
            readonly ExplorerManager manager;
            readonly Timer timer = new Timer();
            bool wasZoomed;
            bool wasActive;

            public Keeper(ExplorerManager manager)
            {
                this.manager = manager;
            }

            public void start()
            {
                var hwnd = manager.ExplorerHandle;
                wasZoomed = PInvoke.IsZoomed(hwnd);
                wasActive = PInvoke.GetForegroundWindow() == hwnd;
                timer.Interval = keepInterval;
                timer.Tick += onTick;
                timer.Start();
            }

            void onTick(object sender, EventArgs e)
            {
                try
                {
                    var hwnd = manager.ExplorerHandle;
                    if (!PInvoke.IsWindow(hwnd))
                    {
                        timer.Dispose();
                        return;
                    }
                    var zoomed = PInvoke.IsZoomed(hwnd);
                    var active = PInvoke.GetForegroundWindow() == hwnd;
                    if (wasZoomed && !zoomed && !(active && wasActive) && !PInvoke.IsIconic(hwnd))
                    {
                        PInvoke.ShowWindow(hwnd, SHOWWINDOW.SHOWMAXIMIZED);
                    }
                    else
                    {
                        wasZoomed = zoomed;
                    }
                    wasActive = active;
                }
                catch (Exception ex)
                {
                    timer.Dispose();
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                }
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
                    if (first != null)
                    {
                        targetWindow = first.ExplorerHandle;
                        wasZoomed = PInvoke.IsZoomed(targetWindow);
                        WindowUtil.BringExplorerToFront(targetWindow);
                    }
                    else
                    {
                        targetWindow = PInvoke.SendMessage(remote, 47616, 7, 0);
                        wasZoomed = PInvoke.IsZoomed(targetWindow);
                        PInvoke.AllowSetForegroundWindow(remote);
                        WindowUtil.BringExplorerToFront(targetWindow);
                    }
                    PInvoke.ShowWindow(manager.ExplorerHandle, SHOWWINDOW.HIDE);
                    timer.Interval = firstPoll;
                    timer.Tick += onTick;
                    timer.Start();
                }
                catch (Exception ex)
                {
                    timer.Dispose();
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                    restore();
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
                        return;
                    }
                    if (PInvoke.IsWindowVisible(manager.ExplorerHandle))
                    {
                        PInvoke.ShowWindow(manager.ExplorerHandle, SHOWWINDOW.HIDE);
                    }
                    var selection = readSelection();
                    var waited = Environment.TickCount - started;
                    if (selection != null || waited >= selectionTimeout)
                    {
                        timer.Dispose();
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
                        close();
                    }
                    else
                    {
                        restore();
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
                        restore();
                        return;
                    }
                    handle = target.Handle;
                }
                else if (!WindowUtil.IsExplorerManagerAvailable(handle))
                {
                    restore();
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
                var result = InterProcessCommunication.SendSerializedData<byte[]>(handle, IntPtr.Zero, 16, idls.ToByteArray(), (int)options, (int)TargetView.None, 0);
                if (result == IntPtr.Zero)
                {
                    clearSelection();
                    restore();
                    return;
                }
                sent = true;
                if (target != null)
                {
                    WindowUtil.BringExplorerToFront(target.ExplorerHandle);
                    keepMaximized();
                    if (Config.Bool(Scts.RestoreAlways) || count == 1)
                    {
                        var bar = target.Toolbars.TabBar;
                        if (bar != null)
                        {
                            bar.BeginInvoke(new MethodInvoker(new Saver(bar).run));
                        }
                    }
                }
                else
                {
                    WindowUtil.BringExplorerToFront(targetWindow);
                    keepMaximized();
                }
                close();
            }

            void keepMaximized()
            {
                if (wasZoomed && PInvoke.IsWindow(targetWindow) && !PInvoke.IsZoomed(targetWindow))
                {
                    PInvoke.ShowWindow(targetWindow, SHOWWINDOW.SHOWMAXIMIZED);
                }
            }

            void close()
            {
                try
                {
                    WindowUtil.CloseExplorer(manager.ExplorerHandle, WMCLOSEARG.CloseWindowWithoutSaving);
                }
                catch (Exception ex)
                {
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                }
            }

            void restore()
            {
                try
                {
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
            readonly QTTabBarClass tabBar;

            public Saver(QTTabBarClass tabBar)
            {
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
                }
                catch (Exception ex)
                {
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                }
            }
        }
    }
}
