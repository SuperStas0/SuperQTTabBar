using System;
using QTPlugin;

namespace QTTabBarLib
{
	sealed class PluginViewEventSource : IEventSource
	{
		public PluginViewEventSource(ExplorerManager explorerManager)
		{
			this.explorerManager = explorerManager;
		}

		public void RemoveEvents(IPluginClient pluginClient)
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
			if (this.MouseEnter != null)
			{
				foreach (PluginEventHandler pluginEventHandler6 in this.MouseEnter.GetInvocationList())
				{
					if (pluginEventHandler6.Target == pluginClient)
					{
						this.MouseEnter -= pluginEventHandler6;
					}
				}
			}
			if (this.PointedTabChanged != null)
			{
				foreach (PluginEventHandler pluginEventHandler7 in this.PointedTabChanged.GetInvocationList())
				{
					if (pluginEventHandler7.Target == pluginClient)
					{
						this.PointedTabChanged -= pluginEventHandler7;
					}
				}
			}
			if (this.MouseLeave != null)
			{
				foreach (PluginEventHandler pluginEventHandler8 in this.MouseLeave.GetInvocationList())
				{
					if (pluginEventHandler8.Target == pluginClient)
					{
						this.MouseLeave -= pluginEventHandler8;
					}
				}
			}
			if (this.ActiveViewChanged != null)
			{
				foreach (PluginEventHandler pluginEventHandler9 in this.ActiveViewChanged.GetInvocationList())
				{
					if (pluginEventHandler9.Target == pluginClient)
					{
						this.ActiveViewChanged -= pluginEventHandler9;
					}
				}
			}
		}

		public void ClearEvents()
		{
			this.TabChanged = null;
			this.TabAdded = null;
			this.TabRemoved = null;
			this.NavigationComplete = null;
			this.SelectionChanged = null;
			this.MouseEnter = null;
			this.PointedTabChanged = null;
			this.MouseLeave = null;
			this.ActiveViewChanged = null;
		}

		public void OnTabChanged(PluginEventInfo info)
		{
			if (this.TabChanged != null)
			{
				this.TabChanged(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path))
				{
					View = (View)info.TargetView
				});
			}
		}

		public void OnTabAdded(PluginEventInfo info)
		{
			if (this.TabAdded != null)
			{
				this.TabAdded(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path))
				{
					View = (View)info.TargetView
				});
			}
		}

		public void OnTabRemoved(PluginEventInfo info)
		{
			if (this.TabRemoved != null)
			{
				this.TabRemoved(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path))
				{
					View = (View)info.TargetView
				});
			}
		}

		public void OnNavigationComplete(PluginEventInfo info)
		{
			if (this.NavigationComplete != null)
			{
				this.NavigationComplete(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path))
				{
					View = (View)info.TargetView
				});
			}
		}

		public void OnSelectionChanged(PluginEventInfo info)
		{
			if (this.SelectionChanged != null)
			{
				this.SelectionChanged(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path))
				{
					View = (View)info.TargetView
				});
			}
		}

		public void OnMouseEnter(PluginEventInfo info)
		{
			if (this.MouseEnter != null)
			{
				this.MouseEnter(this, new PluginEventArgs(0, default(Address))
				{
					View = (View)info.TargetView
				});
			}
		}

		public void OnPointedTabChanged(PluginEventInfo info)
		{
			if (this.PointedTabChanged != null)
			{
				this.PointedTabChanged(this, new PluginEventArgs(info.Index, new Address(info.IDL, info.Path))
				{
					View = (View)info.TargetView
				});
			}
		}

		public void OnMouseLeave(PluginEventInfo info)
		{
			if (this.MouseLeave != null)
			{
				this.MouseLeave(this, new PluginEventArgs(0, default(Address))
				{
					View = (View)info.TargetView
				});
			}
		}

		public void OnActiveViewChanged(PluginEventInfo info)
		{
			if (this.ActiveViewChanged != null)
			{
				this.ActiveViewChanged(this, new PluginEventArgs(0, default(Address))
				{
					View = (View)info.TargetView
				});
			}
		}

		public event PluginEventHandler ActiveViewChanged;

		public event PluginEventHandler MouseEnter;

		public event PluginEventHandler MouseLeave;

		public event PluginEventHandler NavigationComplete;

		public event PluginEventHandler PointedTabChanged;

		public event PluginEventHandler SelectionChanged;

		public event PluginEventHandler TabAdded;

		public event PluginEventHandler TabChanged;

		public event PluginEventHandler TabRemoved;

		ExplorerManager explorerManager;
	}
}
