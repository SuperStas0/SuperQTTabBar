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
                new SessionKeeper(tabBar).start();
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
                if (ownWindows.TryGetValue(manager, out var own) || isMerging(manager))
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
                var target = findTarget(manager);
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
                return new Job(tabBar, target, remote, idl).start();
            }
            catch (Exception ex)
            {
                DebugUtil.AppendToCriticalExceptionLog(ex, null);
            }
            return false;
        }

        public static bool isMerging(ExplorerManager manager)
        {
            return merging.TryGetValue(manager, out var active);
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

        static ExplorerManager findTarget(ExplorerManager self)
        {
            var finder = new TargetFinder();
            foreach (var manager in InstanceManager.ExplorerManagerInstances)
            {
                if (manager != self && manager.FirstNavigationComplete && manager.Toolbars.IsTabBarAvailable && PInvoke.IsWindow(manager.ExplorerHandle))
                {
                    finder.candidates.Add(manager);
                }
            }
            if (finder.candidates.Count == 0)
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

        sealed class Job
        {
            readonly QTTabBarClass tabBar;
            readonly ExplorerManager manager;
            readonly ExplorerManager first;
            readonly IntPtr remote;
            readonly byte[] idl;
            readonly Timer timer = new Timer();
            int started;
            IntPtr targetWindow;
            bool wasZoomed;
            bool sent;

            public Job(QTTabBarClass tabBar, ExplorerManager first, IntPtr remote, byte[] idl)
            {
                this.tabBar = tabBar;
                manager = tabBar.explorerManager;
                this.first = first;
                this.remote = remote;
                this.idl = idl;
            }

            public bool start()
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
                    return true;
                }
                catch (Exception ex)
                {
                    timer.Dispose();
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                    show();
                    merging.Remove(manager);
                    ownWindows.GetOrCreateValue(manager);
                }
                return false;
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
                var handle = remote;
                if (first != null)
                {
                    target = findTarget(manager);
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
                show();
                merging.Remove(manager);
                ownWindows.GetOrCreateValue(manager);
                tabBar.fStartUpsSkipped = false;
                tabBar.tabControl.SuspendTabLayout(false);
                try
                {
                    tabBar.AddStartUpTabs();
                }
                catch (Exception ex)
                {
                    DebugUtil.AppendToCriticalExceptionLog(ex, null);
                }
                finally
                {
                    tabBar.tabControl.ResumeTabLayout();
                }
            }

            void show()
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
    }
}
