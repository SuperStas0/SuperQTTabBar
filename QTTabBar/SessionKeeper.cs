using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
    sealed class SessionKeeper
    {
        const int saveDelay = 500;
        const int formatVersion = 1;
        const int maxTabs = 4096;
        const string liveKey = "Volatile\\Live";

        static readonly object sync = new object();
        static readonly List<SessionKeeper> keepers = new List<SessionKeeper>();
        static string processId;

        readonly QTTabBarClass tabBar;
        readonly ExplorerManager manager;
        readonly MaximizeGuard guard;
        readonly Timer timer = new Timer();
        WindowSubclass subclass;
        string valueName;
        List<Tab> last = new List<Tab>();
        byte[] written;
        bool rooted;
        bool late;
        bool handled;
        bool secondary;
        bool saved;
        bool hidden;
        bool discarded;
        bool ended;

        public SessionKeeper(QTTabBarClass tabBar)
        {
            this.tabBar = tabBar;
            manager = tabBar.explorerManager;
            guard = new MaximizeGuard(tabBar, manager.ExplorerHandle);
        }

        public void start()
        {
            rooted = ExplorerManager.CurrentExplorerIsRooted;
            late = manager.FirstNavigationComplete;
            valueName = currentProcess() + "-" + manager.ExplorerHandle.ToInt64().ToString("X");
            subclass = new WindowSubclass(manager.ExplorerHandle, new WindowSubclass.SubclassingProcedure(onMessage));
            lock (sync)
            {
                keepers.Add(this);
            }
            if (rooted)
            {
                return;
            }
            try
            {
                promote();
            }
            catch (Exception ex)
            {
                DebugUtil.AppendToCriticalExceptionLog(ex, null);
            }
            timer.Interval = saveDelay;
            timer.Tick += onTick;
            var control = tabBar.tabControl;
            control.TabCountChanged += onCountChanged;
            control.MultipleTabCountChanged += onCountChanged;
            control.Invalidated += onInvalidated;
            manager.NavigateComplete += onNavigated;
        }

        public static int count(Toolbar toolbar)
        {
            var self = ExplorerManager.ThreadExplorerHandle;
            var found = 1;
            lock (sync)
            {
                foreach (var keeper in keepers)
                {
                    if (keeper.manager.ExplorerHandle != self && keeper.isOpen())
                    {
                        found++;
                    }
                }
            }
            return found;
        }

        bool isOpen()
        {
            return !rooted && !discarded && !manager.IsClosing && PInvoke.IsWindow(manager.ExplorerHandle);
        }

        bool isReady()
        {
            if (!tabBar.fProcessingStartups)
            {
                return true;
            }
            return (late || tabBar.fFirstNavigationCompleted) && !WindowMerger.isMerging(manager);
        }

        static string currentProcess()
        {
            lock (sync)
            {
                if (processId == null)
                {
                    using (var process = Process.GetCurrentProcess())
                    {
                        processId = describe(process);
                    }
                }
                return processId;
            }
        }

        static string describe(Process process)
        {
            return process.Id + "-" + process.StartTime.ToUniversalTime().Ticks.ToString("X");
        }

        void onCountChanged(object sender, QEventArgs e)
        {
            if (isReady() && tabBar.tabControl.TabCount > 0)
            {
                last = capture();
            }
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

        void schedule()
        {
            if (!timer.Enabled && !ended)
            {
                timer.Start();
            }
        }

        void onTick(object sender, EventArgs e)
        {
            timer.Stop();
            try
            {
                if (manager.IsClosing || tabBar.tabControl.IsDisposed)
                {
                    return;
                }
                discarded = false;
                if (!isReady())
                {
                    timer.Start();
                    return;
                }
                if (tabBar.tabControl.TabCount > 0)
                {
                    last = capture();
                }
                flush();
            }
            catch (Exception ex)
            {
                DebugUtil.AppendToCriticalExceptionLog(ex, null);
            }
        }

        List<Tab> capture()
        {
            var tabs = new List<Tab>();
            var active = tabBar.tabManager.ActiveTab;
            foreach (var item in tabBar.tabControl.Tabs)
            {
                var data = item.CurrentLogData;
                if (data == null || ShellMethods.IsIDLNullOrEmpty(data.IDL))
                {
                    continue;
                }
                var tab = new Tab();
                tab.idl = data.IDL;
                tab.locked = item.Locked;
                tab.active = item == active;
                tab.group = item.Group != null ? item.Group.Name : null;
                tabs.Add(tab);
            }
            return tabs.Count > 0 ? tabs : last;
        }

        void flush()
        {
            if (last.Count == 0)
            {
                return;
            }
            var body = serialize(last);
            if (written != null && isSame(written, body))
            {
                return;
            }
            using (var key = RegistryUtil.OpenUserRoot(liveKey, true, true))
            {
                key.SetValue(valueName, body, RegistryValueKind.Binary);
            }
            written = body;
            saved = false;
        }

        static byte[] serialize(List<Tab> tabs)
        {
            using (var stream = new MemoryStream())
            {
                using (var writer = new BinaryWriter(stream))
                {
                    writer.Write(formatVersion);
                    writer.Write(tabs.Count);
                    foreach (var tab in tabs)
                    {
                        writer.Write(tab.locked);
                        writer.Write(tab.active);
                        writer.Write(tab.group ?? string.Empty);
                        writer.Write(tab.idl.Length);
                        writer.Write(tab.idl);
                    }
                    writer.Flush();
                    return stream.ToArray();
                }
            }
        }

        static List<Tab> deserialize(byte[] body)
        {
            var tabs = new List<Tab>();
            if (body == null)
            {
                return tabs;
            }
            try
            {
                using (var reader = new BinaryReader(new MemoryStream(body, false)))
                {
                    if (reader.ReadInt32() != formatVersion)
                    {
                        return tabs;
                    }
                    var count = reader.ReadInt32();
                    for (var i = 0; i < count && i < maxTabs; i++)
                    {
                        var tab = new Tab();
                        tab.locked = reader.ReadBoolean();
                        tab.active = reader.ReadBoolean();
                        tab.group = reader.ReadString();
                        var length = reader.ReadInt32();
                        if (length <= 0 || length > body.Length)
                        {
                            break;
                        }
                        tab.idl = reader.ReadBytes(length);
                        if (tab.idl.Length != length || ShellMethods.IsIDLNullOrEmpty(tab.idl))
                        {
                            break;
                        }
                        tabs.Add(tab);
                    }
                }
            }
            catch (IOException)
            {
            }
            catch (FormatException)
            {
            }
            return tabs;
        }

        static bool isSame(byte[] first, byte[] second)
        {
            if (first.Length != second.Length)
            {
                return false;
            }
            for (var i = 0; i < first.Length; i++)
            {
                if (first[i] != second[i])
                {
                    return false;
                }
            }
            return true;
        }

        static void store(List<Tab> tabs)
        {
            var logs = new List<LogData>();
            var locks = new List<bool>();
            var groups = new List<GroupItemInfo>();
            foreach (var tab in tabs)
            {
                var log = new LogData(tab.idl);
                log.Active = tab.active;
                logs.Add(log);
                locks.Add(tab.locked);
                GroupManager.TryGet(tab.group, out var group);
                groups.Add(group);
            }
            RestorationData.Save(logs, locks, groups, TargetView.Default);
        }

        static bool isStored(List<Tab> tabs)
        {
            return RestorationData.Get(false, out var active, TargetView.Default).Count == tabs.Count;
        }

        static List<string> findOrphans()
        {
            var names = new List<string>();
            using (var key = RegistryUtil.OpenUserRoot(liveKey, false, false))
            {
                if (key != null)
                {
                    foreach (var name in key.GetValueNames())
                    {
                        if (!isAlive(name))
                        {
                            names.Add(name);
                        }
                    }
                }
            }
            return names;
        }

        static bool isAlive(string name)
        {
            var parts = name.Split('-');
            if (parts.Length != 3 || !int.TryParse(parts[0], out var id) || !long.TryParse(parts[2], NumberStyles.HexNumber, null, out var handle))
            {
                return false;
            }
            if (parts[0] + "-" + parts[1] == currentProcess())
            {
                return PInvoke.IsWindow((IntPtr)handle);
            }
            try
            {
                using (var process = Process.GetProcessById(id))
                {
                    if (describe(process) != parts[0] + "-" + parts[1])
                    {
                        return false;
                    }
                }
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
            catch (Win32Exception)
            {
            }
            int owner;
            PInvoke.GetWindowThreadProcessId((IntPtr)handle, out owner);
            return owner == id;
        }

        static void remove(List<string> names)
        {
            if (names.Count == 0)
            {
                return;
            }
            using (var key = RegistryUtil.OpenUserRoot(liveKey, true, false))
            {
                if (key != null)
                {
                    foreach (var name in names)
                    {
                        key.DeleteValue(name, false);
                    }
                }
            }
        }

        static void promote()
        {
            lock (sync)
            {
                var names = findOrphans();
                if (names.Count == 0)
                {
                    return;
                }
                var tabs = new List<Tab>();
                using (var key = RegistryUtil.OpenUserRoot(liveKey, false, false))
                {
                    foreach (var name in names)
                    {
                        tabs.AddRange(deserialize(key.GetValue(name) as byte[]));
                    }
                }
                if (tabs.Count > 0)
                {
                    store(tabs);
                    if (!isStored(tabs))
                    {
                        return;
                    }
                }
                remove(names);
            }
        }

        bool onMessage(ref Message msg)
        {
            switch (msg.Msg)
            {
                case 2:
                    onDestroy();
                    break;
                case 6:
                    guard.onActivate(((int)(long)msg.WParam & 65535) != 0);
                    break;
                case 16:
                    onClose((WMCLOSEARG)(int)(long)msg.LParam);
                    break;
                case 22:
                    if (msg.WParam != IntPtr.Zero)
                    {
                        onSessionEnd();
                    }
                    break;
                case 71:
                    guard.onPositionChanged();
                    break;
            }
            return false;
        }

        bool staysOpen(WMCLOSEARG reason)
        {
            var tabs = tabBar.tabControl.Tabs;
            if (tabs.Count == 0 || !tabBar.Visible)
            {
                return false;
            }
            if (reason == WMCLOSEARG.CloseTab)
            {
                return tabs.Count > 1 || tabs[0].Locked;
            }
            if (reason == WMCLOSEARG.Normal && Config.Bool(Scts.LockedTabLocksWindow))
            {
                foreach (var tab in tabs)
                {
                    if (tab.Locked)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        void onClose(WMCLOSEARG reason)
        {
            if (rooted || ended)
            {
                return;
            }
            discarded = false;
            if (reason == WMCLOSEARG.CloseWindowWithoutSaving)
            {
                discarded = true;
                return;
            }
            if (staysOpen(reason))
            {
                return;
            }
            if (!handled)
            {
                secondary = tabBar.fStartUpsSkipped;
            }
            var ready = isReady();
            if (ready && tabBar.tabControl.TabCount > 0)
            {
                last = capture();
            }
            handled = true;
            if (!ready || last.Count == 0)
            {
                tabBar.fStartUpsSkipped = true;
                return;
            }
            if (secondary && count(Toolbar.TabBar) > 1)
            {
                discarded = true;
                return;
            }
            flush();
            store(last);
            if (!isStored(last))
            {
                return;
            }
            tabBar.fStartUpsSkipped = true;
            saved = true;
            hidden = !manager.Toolbars.IsTabBarAvailable;
            lock (sync)
            {
                remove(findOrphans());
            }
        }

        void onDestroy()
        {
            timer.Dispose();
            lock (sync)
            {
                keepers.Remove(this);
            }
            if (rooted || ended)
            {
                return;
            }
            if (saved && hidden)
            {
                store(last);
            }
            if (saved || discarded)
            {
                var names = new List<string>();
                names.Add(valueName);
                remove(names);
            }
        }

        void onSessionEnd()
        {
            if (rooted || ended)
            {
                return;
            }
            if (isReady() && !discarded)
            {
                if (tabBar.tabControl.TabCount > 0)
                {
                    last = capture();
                }
                flush();
            }
            ended = true;
        }

        sealed class Tab
        {
            public byte[] idl;
            public bool locked;
            public bool active;
            public string group;
        }
    }
}
