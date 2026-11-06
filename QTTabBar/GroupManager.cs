using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class GroupManager
	{
		public static void Initialize(bool fRefreshKeys = true, bool fCreateDefaultIfNone = true)
		{
			try
			{
				GroupManager.dicGroups.Clear();
				if (fRefreshKeys)
				{
					KeyboardShortcutManager.Clear(KeyboardShortcutType.Group);
				}
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						List<string> list = new List<string>();
						string[] array = registryKey.GetValue("StartUpGroupNames") as string[];
						if (array != null && array.Length != 0)
						{
							list.AddRange(array);
						}
						using (RegistryKey registryKey2 = registryKey.OpenSubKey("Groups"))
						{
							if (registryKey2 != null)
							{
								foreach (string text in registryKey2.GetValueNames())
								{
									if (text.Length > 0)
									{
										using (RegistryKey registryKey3 = registryKey2.OpenSubKey(text, false))
										{
											if (registryKey3 != null)
											{
												GroupItemInfo groupItemInfo = GroupItemInfo.FromRegistryKey(registryKey3, text);
												if (groupItemInfo.Items.Count > 0)
												{
													GroupManager.dicGroups[text] = groupItemInfo;
													groupItemInfo.KeyboardShortcut = RegistryUtil.GetValueSafe<int>(registryKey2, text, 0);
													if (fRefreshKeys && groupItemInfo.KeyboardShortcut != 0)
													{
														KeyboardShortcutManager.Register(new KeyboardShortcutItem(groupItemInfo), false);
													}
													groupItemInfo.IsStartUp = list.Contains(groupItemInfo.Name);
												}
											}
											else
											{
												GroupManager.dicGroups[text] = new GroupItemInfo(text);
											}
										}
									}
								}
							}
						}
					}
				}
				if (fCreateDefaultIfNone)
				{
					GroupManager.CreateDefaultGroups();
				}
				GroupManager.flagManager.SetFlags();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "GroupManager.Initialize");
			}
		}

		public static void Initialize(IEnumerable<GroupItemInfo> groupItems, bool fSync)
		{
			GroupManager.dicGroups.Clear();
			KeyboardShortcutManager.Clear(KeyboardShortcutType.Group);
			int num = 1;
			foreach (GroupItemInfo groupItemInfo in groupItems)
			{
				if (groupItemInfo.Items.Count == 0)
				{
					groupItemInfo.Name = "Separator" + num++.ToString();
				}
				else if (groupItemInfo.KeyboardShortcut != 0)
				{
					KeyboardShortcutManager.Register(new KeyboardShortcutItem(groupItemInfo), false);
				}
				GroupManager.dicGroups[groupItemInfo.Name] = groupItemInfo;
			}
			GroupManager.Save(fSync);
		}

		public static void InitializeForScripting()
		{
			if (GroupManager.dicGroups.Count == 0 && !ScriptingHelper.IsExplorerProcess)
			{
				GroupManager.Initialize(false, false);
			}
		}

		public static bool TryGet(string groupName, out GroupItemInfo gi)
		{
			gi = null;
			return groupName != null && GroupManager.dicGroups.TryGetValue(groupName, out gi);
		}

		public static IEnumerable<GroupItemInfo> Items
		{
			get
			{
				return GroupManager.dicGroups.Values;
			}
		}

		public static int ItemCount
		{
			get
			{
				return GroupManager.dicGroups.Count;
			}
		}

		public static IEnumerable<GroupItemInfo> StartUpGroups
		{
			get
			{
				return from gi in GroupManager.dicGroups.Values
				where gi.Items.Count > 0 && gi.IsStartUp
				select gi;
			}
		}

		public static bool StartUpExists
		{
			get
			{
				return GroupManager.dicGroups.Values.Any((GroupItemInfo gi) => gi.Items.Count > 0 && gi.IsStartUp);
			}
		}

		public static string[] GetStartUps()
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						string[] array = registryKey.GetValue("StartUpGroupNames") as string[];
						if (array != null)
						{
							return array;
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return new string[0];
		}

		public static void Add(GroupItemInfo gi)
		{
			if (gi.Items.Count > 0)
			{
				gi.Name = GroupManager.MakeOriginalName(gi.Name);
				GroupManager.dicGroups[gi.Name] = gi;
				GroupManager.Save(true);
			}
		}

		public static bool Add(string groupName, string[] paths)
		{
			if (!string.IsNullOrEmpty(groupName) && paths != null && paths.Length != 0)
			{
				if (groupName.Length > 128)
				{
					groupName = groupName.Substring(0, 128);
				}
				GroupItemInfo groupItemInfo;
				if (!GroupManager.dicGroups.TryGetValue(groupName, out groupItemInfo))
				{
					groupItemInfo = new GroupItemInfo(groupName);
				}
				for (int i = 0; i < paths.Length; i++)
				{
					using (ShellItem shellItem = new ShellItem(paths[i]))
					{
						if (shellItem.Available)
						{
							groupItemInfo.Add(shellItem.IDL, false);
						}
					}
				}
				if (groupItemInfo.Items.Count > 0)
				{
					GroupManager.dicGroups[groupName] = groupItemInfo;
					GroupManager.Save(true);
					return true;
				}
			}
			return false;
		}

		public static bool Remove(string groupName)
		{
			if (!string.IsNullOrEmpty(groupName) && GroupManager.dicGroups.Remove(groupName))
			{
				GroupManager.Save(true);
				return true;
			}
			return false;
		}

		public static string Rename(GroupItemInfo groupItemInfo, string newName)
		{
			int num = 2;
			string text = newName;
			while (GroupManager.dicGroups.ContainsKey(text))
			{
				text = newName + " (" + num++.ToString() + ")";
			}
			newName = text;
			if (!string.IsNullOrEmpty(newName) && newName.Length <= 128)
			{
				Dictionary<string, GroupItemInfo> dictionary = new Dictionary<string, GroupItemInfo>(GroupManager.dicGroups);
				GroupManager.dicGroups.Clear();
				foreach (string text2 in dictionary.Keys)
				{
					if (text2 == groupItemInfo.Name)
					{
						GroupManager.dicGroups[newName] = groupItemInfo;
						groupItemInfo.Name = newName;
					}
					else
					{
						GroupManager.dicGroups[text2] = dictionary[text2];
					}
				}
				GroupManager.Save(true);
				return newName;
			}
			return null;
		}

		public static bool IsDirtyFor(object o)
		{
			return GroupManager.flagManager.GetFlag(o);
		}

		public static void SetDirty()
		{
			GroupManager.flagManager.SetFlags();
		}

		static string MakeOriginalName(string suggestedName)
		{
			if (suggestedName.Length > 128)
			{
				suggestedName = suggestedName.Substring(0, 128);
			}
			string text = suggestedName;
			int num = 2;
			while (GroupManager.dicGroups.ContainsKey(text))
			{
				text = suggestedName + "_" + num++.ToString();
			}
			return text;
		}

		public static void OnReorderFinished(ToolStripItemCollection itemsList)
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Groups", true, true))
			{
				if (registryKey != null)
				{
					registryKey.DeleteAllValues();
					int num = 1;
					foreach (object obj in itemsList)
					{
						ToolStripItem toolStripItem = (ToolStripItem)obj;
						if (toolStripItem.Text.Length == 0)
						{
							if (toolStripItem.Tag == null)
							{
								registryKey.SetValue("Separator" + num++.ToString(), 0);
							}
						}
						else
						{
							QMenuItem qmenuItem = toolStripItem as QMenuItem;
							if (qmenuItem != null && qmenuItem.GroupItemInfo != null)
							{
								registryKey.SetValue(qmenuItem.GroupItemInfo.Name, qmenuItem.GroupItemInfo.KeyboardShortcut);
							}
						}
					}
				}
			}
			GroupManager.Initialize(false, true);
			InstanceManager.SyncProcesses(32772, IntPtr.Zero, IntPtr.Zero, true);
		}

		public static void Save(bool fSync)
		{
			List<string> list = new List<string>();
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Groups", true, true))
				{
					if (registryKey != null)
					{
						registryKey.DeleteAllValues();
						registryKey.DeleteAllSubKeyTrees();
						int num = 1;
						foreach (GroupItemInfo groupItemInfo in GroupManager.Items)
						{
							if (groupItemInfo.Items.Count > 0)
							{
								registryKey.SetValue(groupItemInfo.Name, groupItemInfo.KeyboardShortcut);
								using (RegistryKey registryKey2 = registryKey.CreateSubKey(groupItemInfo.Name))
								{
									if (registryKey2 != null)
									{
										for (int i = 0; i < groupItemInfo.Items.Count; i++)
										{
											if (!ShellMethods.IsIDLNullOrEmpty(groupItemInfo.Items[i]))
											{
												string text = i.ToString();
												if (groupItemInfo.ItemIsLocked(i))
												{
													text += "L";
												}
												registryKey2.SetValue(text, groupItemInfo.Items[i]);
											}
										}
										if (!string.IsNullOrWhiteSpace(groupItemInfo.IconResource))
										{
											registryKey2.SetValue("IconResource", groupItemInfo.IconResource);
										}
										if (groupItemInfo.Color != -1)
										{
											registryKey2.SetValue("Color", groupItemInfo.Color);
										}
									}
								}
								if (groupItemInfo.IsStartUp)
								{
									list.Add(groupItemInfo.Name);
								}
							}
							else
							{
								registryKey.SetValue("Separator" + num++.ToString(), string.Empty);
							}
						}
					}
				}
				using (RegistryKey registryKey3 = RegistryUtil.OpenUserRoot(true))
				{
					if (registryKey3 != null)
					{
						registryKey3.SetValue("StartUpGroupNames", list.ToArray(), RegistryValueKind.MultiString);
					}
				}
				GroupManager.flagManager.SetFlags();
				if (fSync)
				{
					InstanceManager.SyncProcesses(32772, IntPtr.Zero, IntPtr.Zero, true);
				}
			}
			catch (Exception)
			{
			}
		}

		public static void OnKeyboardShortcutOverwritten(KeyboardShortcutItem ksi)
		{
			GroupItemInfo groupItemInfo = ksi.GroupItemInfo;
			if (groupItemInfo != null)
			{
				groupItemInfo.KeyboardShortcut = 0;
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Groups", true, true))
				{
					registryKey.SetValue(groupItemInfo.Name, 0);
				}
			}
		}

		public static CommandInfo OnMenuItemClicked(string groupName, MouseButtons mb, TargetView targetViewCommand = TargetView.Default, TargetView targetViewEnv = TargetView.Default)
		{
			int interactiveValueFrom = UserEvents.GetInteractiveValueFrom(mb, UserEvents.GroupMenuClick, UserEvents.GroupMenuMiddleClick, null, null, false, false);
			BarCommand command = BarCommand.Group;
			BarCommandOptions barCommandOptions = BarCommandOptions.IgnoreModKeys;
			TargetView targetView = CommandInvoker.MakeTargetViewFromCommandAndEnvironment(targetViewCommand, targetViewEnv);
			switch (interactiveValueFrom)
			{
			case 0:
				break;
			case 1:
				barCommandOptions |= BarCommandOptions.NoActivate;
				break;
			case 2:
				command = BarCommand.ReplaceByGroup;
				break;
			case 3:
				targetView = TargetView.Second;
				break;
			case 4:
				targetView = TargetView.Second;
				barCommandOptions |= BarCommandOptions.NoActivate;
				break;
			case 5:
				targetView = TargetView.Second;
				command = BarCommand.ReplaceByGroup;
				break;
			case 6:
				targetView = TargetView.Third;
				break;
			case 7:
				targetView = TargetView.Third;
				barCommandOptions |= BarCommandOptions.NoActivate;
				break;
			case 8:
				targetView = TargetView.Third;
				command = BarCommand.ReplaceByGroup;
				break;
			case 9:
				targetView = TargetView.Other;
				break;
			case 10:
				targetView = TargetView.Other;
				barCommandOptions |= BarCommandOptions.NoActivate;
				break;
			case 11:
				targetView = TargetView.Other;
				command = BarCommand.ReplaceByGroup;
				break;
			case 12:
				barCommandOptions |= BarCommandOptions.Window;
				break;
			default:
				barCommandOptions = BarCommandOptions.DoNothing;
				break;
			}
			return new CommandInfo(command, groupName, (BarCommandOptions)0)
			{
				Options = barCommandOptions,
				TargetView = targetView
			};
		}

		public static void SendToClipboardPaths(IEnumerable<string> groupNames)
		{
			ShellMethods.SetStringClipboard(GroupManager.StringFromGroups(groupNames), false);
		}

		public static string StringFromGroups(IEnumerable<string> groupNames)
		{
			string text = string.Empty;
			foreach (string text2 in groupNames)
			{
				GroupItemInfo groupItemInfo;
				if (text2 != null && GroupManager.dicGroups.TryGetValue(text2, out groupItemInfo))
				{
					foreach (byte[] idl in groupItemInfo.Items)
					{
						using (ShellItem shellItem = new ShellItem(idl, IntPtr.Zero, ResolveOption.Silent, 200, false))
						{
							if (shellItem.Available && shellItem.HasPath)
							{
								text = text + shellItem.Path + "\r\n";
							}
						}
					}
				}
			}
			return text;
		}

		public static List<ItemIDList> GetIdlsFromGroup(string groupName)
		{
			try
			{
				List<ItemIDList> list = new List<ItemIDList>();
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Groups\\" + groupName, false, false))
				{
					if (registryKey != null)
					{
						foreach (string name in registryKey.GetValueNames())
						{
							ItemIDList itemIDList = (ItemIDList)(registryKey.GetValue(name, null) as byte[]);
							if (itemIDList != null && itemIDList.IsValid)
							{
								list.Add(itemIDList);
							}
						}
					}
				}
				return list;
			}
			catch (Exception)
			{
			}
			return null;
		}

		static void CreateDefaultGroups()
		{
			if (GroupManager.dicGroups.Count == 0)
			{
				GroupItemInfo groupItemInfo = new GroupItemInfo(StringResources.Global.UserInitialization[0]);
				using (ShellItem shellItem = new ShellItem("::{26EE0668-A00A-44D7-9371-BEB064C98683}"))
				{
					groupItemInfo.Add(shellItem.IDL, false);
				}
				using (ShellItem shellItem2 = new ShellItem("::{26EE0668-A00A-44D7-9371-BEB064C98683}\\5\\::{36EEF7DB-88AD-4E81-AD49-0E313F0C35F8}"))
				{
					groupItemInfo.Add(shellItem2.IDL, false);
				}
				using (ShellItem shellItem3 = new ShellItem("::{645FF040-5081-101B-9F08-00AA002F954E}"))
				{
					groupItemInfo.Add(shellItem3.IDL, false);
				}
				using (ShellItem shellItem4 = new ShellItem(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\QTTabBar\\Tools\\God mode.{ED7BA470-8E54-465E-825C-99712043E01C}"))
				{
					if (shellItem4.Available)
					{
						groupItemInfo.Add(shellItem4.IDL, false);
					}
				}
				GroupItemInfo groupItemInfo2 = new GroupItemInfo(StringResources.Global.UserInitialization[1]);
				using (ShellItem shellItem5 = new ShellItem("::{031E4825-7B94-4DC3-B131-E946B44C8DD5}"))
				{
					groupItemInfo2.Add(shellItem5.IDL, false);
				}
				using (ShellItem shellItem6 = new ShellItem(Environment.GetFolderPath(Environment.SpecialFolder.Personal)))
				{
					groupItemInfo2.Add(shellItem6.IDL, false);
				}
				using (ShellItem shellItem7 = new ShellItem(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)))
				{
					groupItemInfo2.Add(shellItem7.IDL, false);
				}
				using (ShellItem shellItem8 = new ShellItem(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic)))
				{
					groupItemInfo2.Add(shellItem8.IDL, false);
				}
				using (ShellItem shellItem9 = new ShellItem(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos)))
				{
					groupItemInfo2.Add(shellItem9.IDL, false);
				}
				using (ShellItem shellItem10 = new ShellItem(Environment.GetFolderPath(Environment.SpecialFolder.Desktop)))
				{
					groupItemInfo2.Add(shellItem10.IDL, false);
				}
				using (ShellItem shellItem11 = new ShellItem(COMGUIDS.FOLDERID_Downloads))
				{
					groupItemInfo2.Add(shellItem11.IDL, false);
				}
				GroupItemInfo groupItemInfo3 = new GroupItemInfo(StringResources.Global.UserInitialization[2]);
				try
				{
					DriveInfo[] drives = DriveInfo.GetDrives();
					for (int i = 0; i < drives.Length; i++)
					{
						using (ShellItem shellItem12 = new ShellItem(drives[i].Name))
						{
							groupItemInfo3.Add(shellItem12.IDL, false);
						}
					}
				}
				catch
				{
				}
				GroupManager.dicGroups.Add(groupItemInfo2.Name, groupItemInfo2);
				GroupManager.dicGroups.Add(groupItemInfo.Name, groupItemInfo);
				if (groupItemInfo3.Items.Count > 0)
				{
					GroupManager.dicGroups.Add(groupItemInfo3.Name, groupItemInfo3);
				}
			}
		}

		static Dictionary<string, GroupItemInfo> dicGroups = new Dictionary<string, GroupItemInfo>(StringComparer.CurrentCultureIgnoreCase);

		static FlagManager flagManager = new FlagManager();

		const string SEPARATORNAME = "Separator";
	}
}
