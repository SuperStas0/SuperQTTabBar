using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using QTPlugin;
using QTPlugin.Interop;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class PluginServer : IPluginServer
	{
		public PluginServer(ExplorerManager explorerManager, PluginManager manager)
		{
			this.explorerManager = explorerManager;
			this.pluginManager = manager;
		}

		public bool OpenPlugin(IPluginClient pluginClient, out string[] shortcutActions)
		{
			pluginClient.Open(this, (QTPlugin.Interop.IShellBrowser)this.explorerManager.ShellBrowser);
			return pluginClient.QueryShortcutKeys(out shortcutActions);
		}

		public void Close()
		{
			this.explorerManager = null;
			this.pluginManager = null;
		}

		public event PluginEventHandler TabChanged;

		public event PluginEventHandler TabAdded;

		public event PluginEventHandler TabRemoved;

		public event PluginEventHandler NavigationComplete;

		public event PluginEventHandler SettingsChanged;

		public event PluginEventHandler SelectionChanged;

		public event PluginEventHandler ExplorerStateChanged;

		public event EventHandler MouseEnter;

		public event PluginEventHandler PointedTabChanged;

		public event EventHandler MouseLeave;

		public event EventHandler MenuRendererChanged;

		public event PluginKeyEventHandler ShortcutKeyPressed;

		public event EventHandler ButtonItemAddedToBar;

		public void RegisterMenu(IPluginClient pluginClient, MenuType menuType, string menuText, bool fRegister)
		{
			if (!string.IsNullOrEmpty(menuText))
			{
				this.pluginManager.RegisterMenu(pluginClient, menuType, menuText, fRegister);
			}
		}

		public void UpdateItem(IBarButton barItem, bool fEnabled, bool fRefreshImage)
		{
			this.explorerManager.Toolbars.AllAvailableCommandControlOwner(delegate(ICommandControlOwner cco)
			{
				cco.UpdatePluginButton(barItem, fEnabled, fRefreshImage);
			});
		}

		public object InvokeCommand(QCommand command, params object[] args)
		{
			try
			{
				if (!ScriptingHelper.IsValidCommad((ScriptingCommand)command))
				{
					return null;
				}
				return DefaultCommandTranslator.TranslateScriptingReturn(new WindowCommandTranslator(new CommandBarScriptingObject(this.explorerManager, false), CommandSite.Plugin).InvokeCommand(Scripting.Window.Instance(this.explorerManager.Handle), (ScriptingCommand)command, TargetView.Plugin, DefaultCommandTranslator.TranslatePluginArgs(args)), this.explorerManager);
			}
			catch (Exception ex)
			{
				PluginManager.HandlePluginException(ex, this.ExplorerHandle, "?", "InvokeCommand with " + command.ToString());
			}
			return null;
		}

		public bool IsCommandDefined(int command)
		{
			return ScriptingHelper.IsValidCommad((ScriptingCommand)command);
		}

		public bool ExecuteCommand(Commands command, object arg)
		{
			switch (command)
			{
			case Commands.GoBack:
			case Commands.GoForward:
				if (arg is int)
				{
					return this.explorerManager.InvokeCommand(new CommandInfo((command == Commands.GoBack) ? BarCommand.GoBack : BarCommand.GoForward, (int)arg, (BarCommandOptions)0));
				}
				break;
			case Commands.GoUpOneLevel:
				return this.explorerManager.InvokeCommand(BarCommand.GoUpOneLevel, TargetView.Default);
			case Commands.RefreshBrowser:
				return this.explorerManager.InvokeCommand(BarCommand.ViewRefresh, TargetView.Default);
			case Commands.CloseCurrentTab:
				return this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.CloseTab, BarCommandArg.Current, (BarCommandOptions)0));
			case Commands.CloseLeft:
				return this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.CloseTab, BarCommandArg.Left, (BarCommandOptions)0));
			case Commands.CloseRight:
				return this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.CloseTab, BarCommandArg.Right, (BarCommandOptions)0));
			case Commands.CloseAllButCurrent:
				return this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.CloseTab, BarCommandArg.AllButCurrent, (BarCommandOptions)0));
			case Commands.CloseAllButOne:
			{
				TabBarBase.TabWrapper tabWrapper = arg as TabBarBase.TabWrapper;
				if (tabWrapper != null)
				{
					return this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.CloseAllButOne, tabWrapper.Tab)
					{
						TargetView = (TargetView)tabWrapper.View
					});
				}
				break;
			}
			case Commands.CloseWindow:
				return this.explorerManager.InvokeCommand(BarCommand.CloseWindow, TargetView.Default);
			case Commands.UndoClose:
				return this.explorerManager.InvokeCommand(BarCommand.UndoClose, TargetView.Default);
			case Commands.BrowseFolder:
				return this.explorerManager.InvokeCommand(BarCommand.BrowseFolder, TargetView.Default);
			case Commands.ToggleTopMost:
				return this.explorerManager.InvokeCommand(BarCommand.ToggleTopmost, TargetView.Default);
			case Commands.FocusFileList:
				return this.explorerManager.InvokeCommand(BarCommand.FocusListView, TargetView.Default);
			case Commands.OpenTabBarOptionDialog:
				return this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.GlobalOption, -1, (BarCommandOptions)0));
			case Commands.OpenButtonBarOptionDialog:
				this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.GlobalOption, 13, (BarCommandOptions)0));
				break;
			case Commands.IsFolderTreeVisible:
				return this.explorerManager.IsFolderTreeVisible;
			case Commands.IsButtonBarVisible:
				return this.explorerManager.Toolbars.IsCommandBar1stVisible;
			case Commands.ShowFolderTree:
				return false;
			case Commands.ShowButtonBar:
				if (arg is bool)
				{
					this.explorerManager.Toolbars.Show(Toolbar.CommandBar1, (bool)arg, true);
					return true;
				}
				break;
			case Commands.MD5:
				if (arg is string[])
				{
					FileHashComputer.ShowForm((string[])arg);
					return true;
				}
				break;
			case Commands.ShowProperties:
				if (arg is Address)
				{
					byte[] idl = PluginUtils.AddressToIDL((Address)arg);
					if (!ShellMethods.IsIDLNullOrEmpty(idl))
					{
						ShellMethods.ShowProperties(idl, this.explorerManager.ExplorerHandle);
						return true;
					}
				}
				break;
			case Commands.SetModalState:
				if (arg is bool)
				{
					this.explorerManager.InModal = (bool)arg;
					return true;
				}
				break;
			case Commands.SetSearchBoxStr:
				if (arg is string && this.explorerManager.Toolbars.FirstVisibleCommandControlOwner((ICommandControlOwner cco) => cco.TrySetFilterBoxText((string)arg, true)))
				{
					return true;
				}
				break;
			case Commands.ReorderTabsByName:
			case Commands.ReorderTabsByPath:
			case Commands.ReorderTabsByActv:
			case Commands.ReorderTabsRevers:
			case (Commands)28:
			{
				int num = command - Commands.ReorderTabsByName + 1;
				if (num == 4)
				{
					num = 0;
				}
				else if (num == 5)
				{
					num = 4;
				}
				if (arg is bool && (bool)arg)
				{
					num *= -1;
				}
				return this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.ReorderTabs, num, (BarCommandOptions)0));
			}
			case (Commands)32:
				this.explorerManager.InvokeCommand(BarCommand.CreateNewFolder, TargetView.Default);
				break;
			case (Commands)33:
				this.explorerManager.InvokeCommand(BarCommand.CreateNewTxtFile, TargetView.Default);
				break;
			}
			return false;
		}

		public bool TryGetLocalizedStrings(IPluginClient pluginClient, int count, out string[] arrStrings)
		{
			arrStrings = null;
			return false;
		}

		public bool TryGetSelection(out Address[] addresses)
		{
			List<Address> list = new List<Address>();
			foreach (ShellItem shellItem in this.explorerManager.View.GetSelection())
			{
				using (shellItem)
				{
					list.Add(new Address(shellItem, shellItem.Path));
				}
			}
			addresses = list.ToArray();
			return true;
		}

		public bool TrySetSelection(Address[] itemsToSelect, bool fDeselectOthers)
		{
			return this.explorerManager.TrySetSelection(itemsToSelect, null, fDeselectOthers);
		}

		public bool CreateTab(Address address, int index, bool fLocked, bool fSelect)
		{
			return this.explorerManager.Toolbars.IsTabBarVisible && this.explorerManager.Toolbars.TabBar.pi_CreateTab(address, index, fLocked, fSelect);
		}

		public ITab[] GetTabs()
		{
			if (this.explorerManager.Toolbars.IsTabBarVisible)
			{
				return this.explorerManager.Toolbars.TabBar.pi_GetTabs();
			}
			return new ITab[0];
		}

		public ITab SelectedTab
		{
			get
			{
				if (this.explorerManager.Toolbars.IsTabBarVisible)
				{
					return this.explorerManager.Toolbars.TabBar.pi_SelectedTab;
				}
				return this.createVirtualTab();
			}
			set
			{
				if (this.explorerManager.Toolbars.IsTabBarVisible)
				{
					this.explorerManager.Toolbars.TabBar.pi_SelectedTab = value;
				}
			}
		}

		ITab createVirtualTab()
		{
			using (ShellItem shellItem = this.explorerManager.View.ShellItem)
			{
				if (shellItem.Available)
				{
					QTabItem qtabItem = new QTabItem(shellItem.DisplayName, null);
					qtabItem.NavigatedTo(shellItem.Path, shellItem.IDL);
					return TabBarBase.TabWrapper.CreateVirtaulTabWrapper(qtabItem, this.explorerManager);
				}
			}
			return null;
		}

		public ITab HitTest(Point pnt)
		{
			try
			{
				foreach (TabBarBase tabBarBase in this.explorerManager.Toolbars.TabBars)
				{
					int num;
					QTabItem qtabItem = tabBarBase.tabControl.HitTest(tabBarBase.tabControl.PointToClient(pnt), out num);
					if (qtabItem != null)
					{
						return TabBarBase.TabWrapper.CreateTabWrapper(qtabItem, tabBarBase);
					}
				}
			}
			catch (Exception)
			{
			}
			return null;
		}

		public bool CreateWindow(Address address)
		{
			using (ShellItem shellItem = PluginUtils.AddressToIDLW(address))
			{
				if (shellItem.Available)
				{
					return this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewWindow, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
				}
			}
			return false;
		}

		public void OpenGroup(string[] groupNames)
		{
			this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.Group, groupNames, (BarCommandOptions)0));
		}

		public string[] Groups
		{
			get
			{
				return (from gi in GroupManager.Items
				where gi.Items.Count > 0
				select gi.Name).ToArray<string>();
			}
		}

		public string[] GetGroupPaths(string groupName)
		{
			GroupItemInfo groupItemInfo;
			if (!string.IsNullOrEmpty(groupName) && GroupManager.TryGet(groupName, out groupItemInfo))
			{
				List<string> list = new List<string>();
				for (int i = 0; i < groupItemInfo.Items.Count; i++)
				{
					string text = groupItemInfo.EnsurePath(i);
					if (text.Length > 0)
					{
						list.Add(text);
					}
				}
				return list.ToArray();
			}
			return new string[0];
		}

		public bool AddGroup(string groupName, string[] paths)
		{
			return GroupManager.Add(groupName, paths);
		}

		public bool RemoveGroup(string groupName)
		{
			return GroupManager.Remove(groupName);
		}

		public bool AddApplication(string name, ProcessStartInfo psi)
		{
			try
			{
				if (psi != null && !string.IsNullOrEmpty(psi.FileName) && File.Exists(psi.FileName))
				{
					LauncherManager.AddFile(new string[]
					{
						name,
						psi.FileName,
						psi.Arguments,
						psi.WorkingDirectory
					}, false);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		public bool RemoveApplication(string name)
		{
			try
			{
				return this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.DeleteApplicationLauncher, name, (BarCommandOptions)0));
			}
			catch
			{
			}
			return false;
		}

		public ProcessStartInfo[] GetApplications(string name)
		{
			return null;
		}

		public ToolStripRenderer GetMenuRenderer()
		{
			return RendererProvider.Renderer;
		}

		public IntPtr Handle
		{
			get
			{
				return this.explorerManager.Toolbars.TabBarHandle;
			}
		}

		public IntPtr ExplorerHandle
		{
			get
			{
				return this.explorerManager.ExplorerHandle;
			}
		}

		public TabBarOption TabBarOption
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool OwnerIsDesktopTool
		{
			get
			{
				return false;
			}
		}

		public byte[] IDL
		{
			get
			{
				return this.explorerManager.View.ItemIDList;
			}
		}

		public string Path
		{
			get
			{
				return this.explorerManager.View.Path;
			}
		}

		public QTPlugin.View FocusedView
		{
			get
			{
				TargetView result;
				this.explorerManager.GetFocusedView(out result);
				return (QTPlugin.View)result;
			}
			set
			{
				this.explorerManager.FocusListView((TargetView)value);
			}
		}

		public byte[] GetIDL(QTPlugin.View view)
		{
			CustomViewBase view2 = this.explorerManager.GetView((TargetView)view);
			if (view2 != null)
			{
				return view2.ItemIDList;
			}
			return null;
		}

		public string GetPath(QTPlugin.View view)
		{
			CustomViewBase view2 = this.explorerManager.GetView((TargetView)view);
			if (view2 != null)
			{
				return view2.Path;
			}
			return null;
		}

		public ITab GetSelectedTab(QTPlugin.View view = QTPlugin.View.Default)
		{
			TabBarBase tabBar = this.explorerManager.Toolbars.GetTabBar((TargetView)view, false);
			if (tabBar != null)
			{
				QTabItem activeTab = tabBar.TabManager.ActiveTab;
				if (activeTab != null)
				{
					return TabBarBase.TabWrapper.CreateTabWrapper(activeTab, tabBar);
				}
			}
			else if (view == QTPlugin.View.Default)
			{
				return this.createVirtualTab();
			}
			return null;
		}

		public ITab SelectedTabInFocusedView
		{
			get
			{
				TargetView targetView;
				this.explorerManager.GetFocusedView(out targetView);
				TabBarBase tabBar = this.explorerManager.Toolbars.GetTabBar(targetView, false);
				if (tabBar != null)
				{
					return TabBarBase.TabWrapper.CreateTabWrapper(tabBar.TabManager.ActiveTab, tabBar);
				}
				if (targetView == TargetView.Default)
				{
					return this.createVirtualTab();
				}
				return null;
			}
		}

		public ITab[] GetTabs(QTPlugin.View view)
		{
			TabBarBase tabBar = this.explorerManager.Toolbars.GetTabBar((TargetView)view, false);
			if (tabBar != null)
			{
				List<ITab> list = new List<ITab>();
				foreach (QTabItem tab in tabBar.TabManager.Items)
				{
					list.Add(TabBarBase.TabWrapper.CreateTabWrapper(tab, tabBar));
				}
				return list.ToArray();
			}
			return null;
		}

		public IEventSource ViewEventSource
		{
			get
			{
				if (this.viewEventSource == null)
				{
					this.viewEventSource = new PluginViewEventSource(this.explorerManager);
				}
				return this.viewEventSource;
			}
		}

		public Version LibraryVersion
		{
			get
			{
				if (PluginServer.libVer == null)
				{
					PluginServer.libVer = new Version(((AssemblyFileVersionAttribute)Attribute.GetCustomAttribute(Assembly.GetAssembly(typeof(IPluginServer)), typeof(AssemblyFileVersionAttribute))).Version);
				}
				return PluginServer.libVer;
			}
		}

		public Rectangle GetViewBounds(QTPlugin.View view)
		{
			CustomViewBase view2 = this.explorerManager.GetView((TargetView)view);
			if (view2 != null)
			{
				return QTTabBarLib.Interop.PInvoke.GetWindowRect(view2.ListViewHandle);
			}
			return Rectangle.Empty;
		}

		public string GetCodebase(IPluginClient instance)
		{
			return this.pluginManager.GetCodebaseFromInstance(instance);
		}

		internal void RemoveEvents(IPluginClient pluginClient)
		{
			if (this.TabChanged != null)
			{
				foreach (PluginEventHandler pluginEventHandler in this.TabChanged.GetInvocationList())
				{
					if (pluginEventHandler.Target == pluginClient)
					{
						this.TabChanged -= pluginEventHandler;
					}
				}
			}
			if (this.TabAdded != null)
			{
				foreach (PluginEventHandler pluginEventHandler2 in this.TabAdded.GetInvocationList())
				{
					if (pluginEventHandler2.Target == pluginClient)
					{
						this.TabAdded -= pluginEventHandler2;
					}
				}
			}
			if (this.TabRemoved != null)
			{
				foreach (PluginEventHandler pluginEventHandler3 in this.TabRemoved.GetInvocationList())
				{
					if (pluginEventHandler3.Target == pluginClient)
					{
						this.TabRemoved -= pluginEventHandler3;
					}
				}
			}
			if (this.NavigationComplete != null)
			{
				foreach (PluginEventHandler pluginEventHandler4 in this.NavigationComplete.GetInvocationList())
				{
					if (pluginEventHandler4.Target == pluginClient)
					{
						this.NavigationComplete -= pluginEventHandler4;
					}
				}
			}
			if (this.SelectionChanged != null)
			{
				foreach (PluginEventHandler pluginEventHandler5 in this.SelectionChanged.GetInvocationList())
				{
					if (pluginEventHandler5.Target == pluginClient)
					{
						this.SelectionChanged -= pluginEventHandler5;
					}
				}
			}
			if (this.ExplorerStateChanged != null)
			{
				foreach (PluginEventHandler pluginEventHandler6 in this.ExplorerStateChanged.GetInvocationList())
				{
					if (pluginEventHandler6.Target == pluginClient)
					{
						this.ExplorerStateChanged -= pluginEventHandler6;
					}
				}
			}
			if (this.SettingsChanged != null)
			{
				foreach (PluginEventHandler pluginEventHandler7 in this.SettingsChanged.GetInvocationList())
				{
					if (pluginEventHandler7.Target == pluginClient)
					{
						this.SettingsChanged -= pluginEventHandler7;
					}
				}
			}
			if (this.MouseEnter != null)
			{
				foreach (EventHandler eventHandler in this.MouseEnter.GetInvocationList())
				{
					if (eventHandler.Target == pluginClient)
					{
						this.MouseEnter -= eventHandler;
					}
				}
			}
			if (this.PointedTabChanged != null)
			{
				foreach (PluginEventHandler pluginEventHandler8 in this.PointedTabChanged.GetInvocationList())
				{
					if (pluginEventHandler8.Target == pluginClient)
					{
						this.PointedTabChanged -= pluginEventHandler8;
					}
				}
			}
			if (this.MouseLeave != null)
			{
				foreach (EventHandler eventHandler2 in this.MouseLeave.GetInvocationList())
				{
					if (eventHandler2.Target == pluginClient)
					{
						this.MouseLeave -= eventHandler2;
					}
				}
			}
			if (this.MenuRendererChanged != null)
			{
				foreach (EventHandler eventHandler3 in this.MenuRendererChanged.GetInvocationList())
				{
					if (eventHandler3.Target == pluginClient)
					{
						this.MenuRendererChanged -= eventHandler3;
					}
				}
			}
			if (this.ShortcutKeyPressed != null)
			{
				foreach (PluginKeyEventHandler pluginKeyEventHandler in this.ShortcutKeyPressed.GetInvocationList())
				{
					if (pluginKeyEventHandler.Target == pluginClient)
					{
						this.ShortcutKeyPressed -= pluginKeyEventHandler;
					}
				}
			}
			if (this.ButtonItemAddedToBar != null)
			{
				foreach (EventHandler eventHandler4 in this.ButtonItemAddedToBar.GetInvocationList())
				{
					if (eventHandler4.Target == pluginClient)
					{
						this.ButtonItemAddedToBar -= eventHandler4;
					}
				}
			}
			if (this.viewEventSource != null)
			{
				this.viewEventSource.RemoveEvents(pluginClient);
			}
		}

		internal void ClearEvents()
		{
			this.TabChanged = null;
			this.TabAdded = null;
			this.TabRemoved = null;
			this.NavigationComplete = null;
			this.SelectionChanged = null;
			this.ExplorerStateChanged = null;
			this.SettingsChanged = null;
			this.MouseEnter = null;
			this.PointedTabChanged = null;
			this.MouseLeave = null;
			this.MenuRendererChanged = null;
			this.ShortcutKeyPressed = null;
			this.ButtonItemAddedToBar = null;
			if (this.viewEventSource != null)
			{
				this.viewEventSource.ClearEvents();
			}
		}

		public void OnTabChanged(PluginEventInfo info)
		{
			if (info.TargetView == TargetView.Default && this.TabChanged != null)
			{
				this.TabChanged(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path)));
			}
			if (this.viewEventSource != null)
			{
				this.viewEventSource.OnTabChanged(info);
			}
		}

		public void OnTabAdded(PluginEventInfo info)
		{
			if (info.TargetView == TargetView.Default && this.TabAdded != null)
			{
				this.TabAdded(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path)));
			}
			if (this.viewEventSource != null)
			{
				this.viewEventSource.OnTabAdded(info);
			}
		}

		public void OnTabRemoved(PluginEventInfo info)
		{
			if (info.TargetView == TargetView.Default && this.TabRemoved != null)
			{
				this.TabRemoved(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path)));
			}
			if (this.viewEventSource != null)
			{
				this.viewEventSource.OnTabRemoved(info);
			}
		}

		public void OnNavigationComplete(PluginEventInfo info)
		{
			if (info.TargetView == TargetView.Default && this.NavigationComplete != null)
			{
				this.NavigationComplete(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path)));
			}
			if (this.viewEventSource != null)
			{
				this.viewEventSource.OnNavigationComplete(info);
			}
		}

		public void OnSelectionChanged(PluginEventInfo info)
		{
			if (info.TargetView == TargetView.Default && this.SelectionChanged != null)
			{
				this.SelectionChanged(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path)));
			}
			if (this.viewEventSource != null)
			{
				this.viewEventSource.OnSelectionChanged(info);
			}
		}

		public void OnMouseEnter(PluginEventInfo info)
		{
			if (info.TargetView == TargetView.Default && this.MouseEnter != null)
			{
				this.MouseEnter(this, EventArgs.Empty);
			}
			if (this.viewEventSource != null)
			{
				this.viewEventSource.OnMouseEnter(info);
			}
		}

		public void OnPointedTabChanged(PluginEventInfo info)
		{
			if (info.TargetView == TargetView.Default && this.PointedTabChanged != null)
			{
				this.PointedTabChanged(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path)));
			}
			if (this.viewEventSource != null)
			{
				this.viewEventSource.OnPointedTabChanged(info);
			}
		}

		public void OnMouseLeave(PluginEventInfo info)
		{
			if (info.TargetView == TargetView.Default && this.MouseLeave != null)
			{
				this.MouseLeave(this, EventArgs.Empty);
			}
			if (this.viewEventSource != null)
			{
				this.viewEventSource.OnMouseLeave(info);
			}
		}

		public void OnActiveViewChanged(PluginEventInfo info)
		{
			if (this.viewEventSource != null)
			{
				this.viewEventSource.OnActiveViewChanged(info);
			}
		}

		public void OnExplorerStateChanged(ExplorerWindowActions windowAction)
		{
			if (this.ExplorerStateChanged != null)
			{
				this.ExplorerStateChanged(this, new PluginEventArgs(windowAction));
			}
		}

		public void OnSettingsChanged(int iType)
		{
			if (this.SettingsChanged != null)
			{
				this.SettingsChanged(this, new PluginEventArgs(iType, default(Address)));
			}
		}

		public void OnMenuRendererChanged()
		{
			if (this.MenuRendererChanged != null)
			{
				this.MenuRendererChanged(this, EventArgs.Empty);
			}
		}

		public void OnShortcutKeyPressed(PluginEventInfo info)
		{
			if (this.ShortcutKeyPressed != null)
			{
				foreach (PluginKeyEventHandler pluginKeyEventHandler in this.ShortcutKeyPressed.GetInvocationList())
				{
					if (pluginKeyEventHandler.Target == info.Instance)
					{
						pluginKeyEventHandler(this, new PluginKeyEventArgs(info.Keys, info.Index, info.Repeat));
						return;
					}
				}
			}
		}

		public void OnButtonItemAddedToBar(PluginEventInfo info)
		{
			if (this.ButtonItemAddedToBar != null)
			{
				foreach (EventHandler eventHandler in this.ButtonItemAddedToBar.GetInvocationList())
				{
					if (eventHandler.Target == info.Instance)
					{
						eventHandler(this, EventArgs.Empty);
						return;
					}
				}
			}
		}

		ExplorerManager explorerManager;

		PluginManager pluginManager;

		PluginViewEventSource viewEventSource;

		static Version libVer;
	}
}
