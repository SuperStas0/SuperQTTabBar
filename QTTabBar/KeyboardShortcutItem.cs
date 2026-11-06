using System;

namespace QTTabBarLib
{
	sealed class KeyboardShortcutItem
	{
		public KeyboardShortcutItem(GroupItemInfo gi)
		{
			this.GroupItemInfo = gi;
			this.Value = gi.KeyboardShortcut;
			this.Type = KeyboardShortcutType.Group;
			this.Name = gi.Name;
		}

		public KeyboardShortcutItem(MenuItemArguments mia)
		{
			this.MenuItemArguments = mia;
			this.Value = mia.KeyShortcut;
			this.Type = KeyboardShortcutType.AppLauncher;
			this.Name = mia.DisplayName;
		}

		public KeyboardShortcutItem(int value, string pluginID, int index)
		{
			this.PluginID = pluginID;
			this.Index = index;
			this.Value = value;
			this.Type = KeyboardShortcutType.Plugin;
		}

		public KeyboardShortcutItem(int value, CommandButtonInfo cbi)
		{
			this.CommandButtonInfo = cbi;
			this.Value = value;
			this.Type = KeyboardShortcutType.CommandButton;
			this.Name = cbi.DisplayText;
		}

		public KeyboardShortcutItem(int value, int index)
		{
			this.Index = index;
			this.Value = value;
			this.Type = KeyboardShortcutType.Default;
		}

		public int Value { get; set; }

		public int RawKey
		{
			get
			{
				return this.Value & -3145729;
			}
		}

		public KeyboardShortcutType Type { get; set; }

		public CommandButtonInfo CommandButtonInfo { get; set; }

		public MenuItemArguments MenuItemArguments { get; set; }

		public GroupItemInfo GroupItemInfo { get; set; }

		public string PluginID { get; set; }

		public int Index { get; set; }

		public string Name { get; set; }

		public bool IsPreviewKey
		{
			get
			{
				return this.Type == KeyboardShortcutType.Default && ((84 <= this.Index && this.Index <= 98) || (119 <= this.Index && this.Index <= 123));
			}
		}
	}
}
