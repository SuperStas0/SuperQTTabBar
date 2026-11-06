using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;

namespace QTTabBarLib
{
	static class LauncherManager
	{
		public static void Initialize(bool fRefreshKeys)
		{
			try
			{
				LauncherManager.dicUserApps.Clear();
				if (fRefreshKeys)
				{
					KeyboardShortcutManager.Clear(KeyboardShortcutType.AppLauncher);
				}
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("AppLauncher", false, false))
				{
					if (registryKey != null)
					{
						foreach (string text in registryKey.GetValueNames())
						{
							if (text.Length > 0)
							{
								string[] array = registryKey.GetValue(text) as string[];
								if (array != null)
								{
									if (array.Length > 3)
									{
										LauncherManager.dicUserApps[text] = array;
										if (fRefreshKeys)
										{
											int num = 0;
											if (int.TryParse(array[3], out num) && num != 0)
											{
												KeyboardShortcutManager.Register(new KeyboardShortcutItem(new MenuItemArguments(array[0], array[1], array[2], num, MenuGenre.Application)
												{
													DisplayName = text,
													RegistryKeyPath = registryKey.Name
												}), false);
											}
										}
									}
								}
								else
								{
									using (RegistryKey registryKey2 = registryKey.OpenSubKey(text))
									{
										if (registryKey2 != null)
										{
											LauncherManager.dicUserApps[text] = null;
											if (fRefreshKeys)
											{
												LauncherManager.refreshKeyShortcuts(registryKey2);
											}
										}
									}
								}
							}
						}
					}
				}
				LauncherManager.flagManager.SetFlags();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "LauncherManager.Initialize");
			}
		}

		public static void Initialize(TreeNodeCollection nodes)
		{
			LauncherManager.dicUserApps.Clear();
			KeyboardShortcutManager.Clear(KeyboardShortcutType.AppLauncher);
			int num = 1;
			foreach (object obj in nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				MenuItemArguments menuItemArguments = treeNode.Tag as MenuItemArguments;
				if (menuItemArguments != null)
				{
					if (menuItemArguments.IsEmpty)
					{
						LauncherManager.dicUserApps["Separator" + num++.ToString()] = new string[]
						{
							string.Empty,
							string.Empty,
							string.Empty,
							string.Empty,
							string.Empty
						};
					}
					else if (treeNode.Text.Length > 0 && !string.IsNullOrEmpty(menuItemArguments.Path))
					{
						LauncherManager.dicUserApps[treeNode.Text] = new string[]
						{
							menuItemArguments.Path,
							menuItemArguments.Argument,
							menuItemArguments.WorkingDirectory,
							menuItemArguments.KeyShortcut.ToString(),
							menuItemArguments.IconResource
						};
					}
				}
				else if (treeNode.Nodes.Count > 0)
				{
					LauncherManager.dicUserApps[treeNode.Text] = null;
				}
			}
			LauncherManager.flagManager.SetFlags();
		}

		public static IEnumerable<KeyValuePair<string, string[]>> Items
		{
			get
			{
				return LauncherManager.dicUserApps;
			}
		}

		public static bool ItemExists
		{
			get
			{
				return LauncherManager.dicUserApps.Count > 0;
			}
		}

		public static bool TryGet(string name, out string[] value)
		{
			value = null;
			return name != null && LauncherManager.dicUserApps.TryGetValue(name, out value);
		}

		public static bool IsDirtyFor(object o)
		{
			return LauncherManager.flagManager.GetFlag(o);
		}

		public static void SetDirty()
		{
			LauncherManager.flagManager.SetFlags();
		}

		static void refreshKeyShortcuts(RegistryKey rk)
		{
			if (rk != null)
			{
				foreach (string text in rk.GetValueNames())
				{
					if (text.Length > 0)
					{
						string[] array = rk.GetValue(text) as string[];
						if (array != null)
						{
							int num;
							if (array.Length > 3 && int.TryParse(array[3], out num) && num != 0)
							{
								KeyboardShortcutManager.Register(new KeyboardShortcutItem(new MenuItemArguments(array[0], array[1], array[2], num, MenuGenre.Application)
								{
									DisplayName = text,
									RegistryKeyPath = rk.Name
								}), false);
							}
						}
						else
						{
							using (RegistryKey registryKey = rk.OpenSubKey(text))
							{
								if (registryKey != null)
								{
									LauncherManager.refreshKeyShortcuts(registryKey);
								}
							}
						}
					}
				}
			}
		}

		public static void OnReorderFinished(ToolStripItemCollection itemsList)
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("AppLauncher", true, true))
			{
				if (registryKey != null)
				{
					registryKey.DeleteAllValues();
					int num = 1;
					string[] value = new string[]
					{
						string.Empty,
						string.Empty,
						string.Empty,
						string.Empty
					};
					foreach (object obj in itemsList)
					{
						ToolStripItem toolStripItem = (ToolStripItem)obj;
						string[] array;
						if (toolStripItem.Text.Length == 0)
						{
							registryKey.SetValue("Separator" + num++.ToString(), value);
						}
						else if (LauncherManager.dicUserApps.TryGetValue(toolStripItem.Name, out array))
						{
							if (array == null)
							{
								registryKey.SetValue(toolStripItem.Name, new byte[0]);
							}
							else if (array.Length > 3)
							{
								registryKey.SetValue(toolStripItem.Name, array);
							}
						}
					}
				}
			}
			LauncherManager.Initialize(false);
			InstanceManager.SyncProcesses(32774, IntPtr.Zero, IntPtr.Zero, true);
		}

		static void NotifyChange()
		{
			if (ScriptingHelper.IsExplorerProcess)
			{
				LauncherManager.flagManager.SetFlags();
				InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.EnableLauncherButton, IntPtr.Zero, 0);
			}
			InstanceManager.SyncProcesses(32774, IntPtr.Zero, IntPtr.Zero, true);
		}

		public static string AddFile(string[] data, bool fOverwrite)
		{
			if (data != null && data.Length == 4 && !string.IsNullOrWhiteSpace(data[1]))
			{
				using (RegistryUtil.OpenUserRoot("AppLauncher", false, true))
				{
				}
				string text = data[0];
				string text2 = data[1];
				string str = data[2] ?? string.Empty;
				string str2 = data[3] ?? string.Empty;
				if (string.IsNullOrWhiteSpace(text))
				{
					text = PathString.GetFileNameWithoutExtension(text2);
				}
				if (text.Length > 128)
				{
					throw new NameTooLongException();
				}
				if (text.Count((char ch) => ch == '\\') > 8)
				{
					throw new DirectoryTooDeepException();
				}
				string text3 = string.Empty;
				string[] array = text.Split(new char[]
				{
					'\\'
				}, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length > 1)
				{
					for (int i = 0; i < array.Length - 1; i++)
					{
						using (RegistryKey registryKey2 = RegistryUtil.OpenUserRoot("AppLauncher\\" + text3, true, true))
						{
							if (registryKey2 != null)
							{
								string text4 = array[i];
								string[] valueNames = registryKey2.GetValueNames();
								int num = 1;
								bool flag = false;
								while (valueNames.Contains(text4, StringComparer.CurrentCultureIgnoreCase))
								{
									if (registryKey2.GetValueKind(text4) == RegistryValueKind.Binary)
									{
										byte[] array2 = registryKey2.GetValue(text4) as byte[];
										if (array2 != null && array2.Length == 0)
										{
											flag = true;
											break;
										}
									}
									text4 = array[i] + "_" + num++.ToString();
								}
								if (!flag)
								{
									registryKey2.SetValue(text4, new byte[0]);
								}
								text3 = text3 + text4 + "\\";
							}
						}
					}
				}
				using (RegistryKey registryKey3 = RegistryUtil.OpenUserRoot("AppLauncher\\" + text3, true, true))
				{
					if (registryKey3 != null)
					{
						string text5 = array[array.Length - 1];
						if (!fOverwrite)
						{
							string[] valueNames2 = registryKey3.GetValueNames();
							int num2 = 1;
							while (valueNames2.Contains(text5, StringComparer.CurrentCultureIgnoreCase))
							{
								text5 = array[array.Length - 1] + "_" + num2++.ToString();
							}
						}
						registryKey3.SetValue(text5, new string[]
						{
							PathString.LimitLength(text2, 2560),
							PathString.LimitLength(str, 2560),
							PathString.LimitLength(str2, 2560),
							"0"
						});
						if (ScriptingHelper.IsExplorerProcess)
						{
							LauncherManager.Initialize(false);
						}
						LauncherManager.NotifyChange();
						return (text3.Length == 0) ? text5 : (text3 + "\\" + text5);
					}
				}
			}
			return null;
		}

		public static void Delete(string name)
		{
			string[] array = name.Split(new char[]
			{
				'\\'
			}, StringSplitOptions.RemoveEmptyEntries);
			string text = string.Empty;
			if (array.Length > 1)
			{
				for (int i = 0; i < array.Length - 1; i++)
				{
					text = text + array[i] + "\\";
				}
			}
			bool flag = false;
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("AppLauncher\\" + text, true, true))
			{
				if (registryKey != null)
				{
					string name2 = array[array.Length - 1];
					object value = registryKey.GetValue(name2);
					if (value != null && value is string[])
					{
						registryKey.DeleteValue(name2, false);
						flag = true;
					}
				}
			}
			if (flag)
			{
				LauncherManager.deleteEmptyFolderFrom(array);
				LauncherManager.Initialize(false);
				LauncherManager.NotifyChange();
			}
		}

		static void deleteEmptyFolderFrom(string[] dirs)
		{
			if (dirs.Length > 1)
			{
				string text = string.Empty;
				Stack<Tuple<string, string>> stack = new Stack<Tuple<string, string>>();
				for (int i = 0; i < dirs.Length - 1; i++)
				{
					stack.Push(new Tuple<string, string>(text, dirs[i]));
					text = text + dirs[i] + "\\";
				}
				while (stack.Count > 0)
				{
					Tuple<string, string> tuple = stack.Pop();
					string item = tuple.Item1;
					string item2 = tuple.Item2;
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("AppLauncher\\" + item, true, false))
					{
						if (registryKey != null)
						{
							if (registryKey.HasValue(item2))
							{
								break;
							}
							if (registryKey.GetValueNames().Contains(item2, StringComparer.CurrentCultureIgnoreCase) && registryKey.GetValueKind(item2) == RegistryValueKind.Binary)
							{
								registryKey.DeleteValue(item2, false);
							}
							registryKey.DeleteSubKeyTree(item2, false);
						}
					}
				}
			}
		}

		public static string[] Get(string name)
		{
			string[] array = name.Split(new char[]
			{
				'\\'
			}, StringSplitOptions.RemoveEmptyEntries);
			string text = string.Empty;
			for (int i = 0; i < array.Length - 1; i++)
			{
				text = text + array[i] + "\\";
			}
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("AppLauncher\\" + text, false, false))
			{
				if (registryKey != null)
				{
					string[] array2 = registryKey.GetValue(array[array.Length - 1]) as string[];
					if (array2 != null && array2.Length >= 3)
					{
						return new string[]
						{
							array2[0],
							array2[1],
							array2[2]
						};
					}
				}
			}
			return null;
		}

		public static void OnKeyboardShortcutOverwritten(KeyboardShortcutItem ksi)
		{
			MenuItemArguments menuItemArguments = ksi.MenuItemArguments;
			if (menuItemArguments != null && !string.IsNullOrEmpty(menuItemArguments.RegistryKeyPath) && !string.IsNullOrEmpty(menuItemArguments.DisplayName))
			{
				string[] array = Registry.GetValue(menuItemArguments.RegistryKeyPath, menuItemArguments.DisplayName, null) as string[];
				if (array != null && array.Length > 3)
				{
					array[3] = "0";
					Registry.SetValue(menuItemArguments.RegistryKeyPath, menuItemArguments.DisplayName, array);
				}
			}
		}

		static Dictionary<string, string[]> dicUserApps = new Dictionary<string, string[]>();

		static FlagManager flagManager = new FlagManager();

		const string SEPARATORNAME = "Separator";
	}
}
