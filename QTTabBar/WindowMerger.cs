using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
    static class WindowMerger
    {
        const int pollInterval = 100;
        const int selectionTimeout = 700;
        const string selectionValue = "StartUpSelection";

        static readonly ConditionalWeakTable<ExplorerManager, object> ownWindows = new ConditionalWeakTable<ExplorerManager, object>();
        static readonly ConditionalWeakTable<ExplorerManager, object> merging = new ConditionalWeakTable<ExplorerManager, object>();

        public static void begin(QTTabBarClass tabBar)
        {
            try
            {
                if (ExplorerOpener.IsDirty)
                {
                    ownWindows.GetOrCreateValue(tabBar.explorerManager);
                }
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
                if (manager == null || tabBar.tabControl.TabCount != 1 || !Config.Bool(Scts.CaptureWindow) || InstanceManager.NowRestoringWindow || ExplorerManager.CurrentExplorerIsRooted || Control.ModifierKeys == Keys.Control)
                {
                    return false;
                }
                if (ownWindows.TryGetValue(manager, out var own) || merging.TryGetValue(manager, out var active))
                {
                    return false;
                }
                var idl = tabBar.tabControl.Tabs[0].CurrentIDL;
                if (ShellMethods.IsIDLNullOrEmpty(idl) || !isCapturable(idl) || findTarget(manager, out var count) == null)
                {
                    return false;
                }
                merging.GetOrCreateValue(manager);
                new Job(manager, idl).start();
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

        sealed class Job
        {
            readonly ExplorerManager manager;
            readonly byte[] idl;
            readonly Timer timer = new Timer();
            int elapsed;

            public Job(ExplorerManager manager, byte[] idl)
            {
                this.manager = manager;
                this.idl = idl;
            }

            public void start()
            {
                timer.Interval = pollInterval;
                timer.Tick += onTick;
                timer.Start();
            }

            void onTick(object sender, EventArgs e)
            {
                timer.Stop();
                elapsed += pollInterval;
                try
                {
                    if (!PInvoke.IsWindow(manager.ExplorerHandle))
                    {
                        timer.Dispose();
                        return;
                    }
                    var selection = readSelection();
                    if (selection != null || elapsed >= selectionTimeout)
                    {
                        timer.Dispose();
                        finish(selection);
                        return;
                    }
                    timer.Start();
                }
                catch (Exception ex)
                {
                    timer.Dispose();
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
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
                var target = findTarget(manager, out var count);
                if (target == null)
                {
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
                PInvoke.AllowSetForegroundWindow(target.Handle);
                var sent = InterProcessCommunication.SendSerializedData<byte[]>(target.Handle, IntPtr.Zero, 16, idls.ToByteArray(), (int)options, (int)TargetView.None, 0);
                if (sent == IntPtr.Zero)
                {
                    clearSelection();
                    return;
                }
                WindowUtil.BringExplorerToFront(target.ExplorerHandle);
                if (Config.Bool(Scts.RestoreAlways) || count == 1)
                {
                    var bar = target.Toolbars.TabBar;
                    if (bar != null)
                    {
                        bar.BeginInvoke(new MethodInvoker(new Saver(bar).run));
                    }
                }
                WindowUtil.CloseExplorer(manager.ExplorerHandle, WMCLOSEARG.CloseWindowWithoutSaving);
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
                        var log = tab.CurrentLogData;
                        if (log != null && !ShellMethods.IsIDLNullOrEmpty(log.IDL))
                        {
                            var copy = log.Clone();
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
