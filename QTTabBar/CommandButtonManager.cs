using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class CommandButtonManager
	{
		public static void Initialize()
		{
			try
			{
				CommandButtonManager.lstHorz1.Clear();
				CommandButtonManager.lstHorz2.Clear();
				CommandButtonManager.lstVert.Clear();
				CommandButtonManager.lstPool.Clear();
				CommandButtonManager.dicVolumeDisplayNames.Clear();
				KeyboardShortcutManager.Clear(KeyboardShortcutType.CommandButton);
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						Config.SearchBoxWidth = Config.EnsureRange(RegistryUtil.GetValueSafe<int>(registryKey, "SearchBoxWidth", 100), 1024, 32);
					}
				}
				using (RegistryKey registryKey2 = RegistryUtil.OpenUserRoot("Commands", false, true))
				{
					if (registryKey2 != null)
					{
						using (RegistryKey registryKey3 = registryKey2.OpenSubKey("Horizontal1st", false))
						{
							if (registryKey3 != null)
							{
								foreach (string name in registryKey3.GetSubKeyNames())
								{
									using (RegistryKey registryKey4 = registryKey3.OpenSubKey(name))
									{
										CommandButtonInfo commandButtonInfo = new CommandButtonInfo(registryKey4, null);
										CommandButtonManager.lstHorz1.Add(commandButtonInfo);
										CommandButtonManager.RegisterShortcutKeyTree(commandButtonInfo);
									}
								}
							}
						}
						using (RegistryKey registryKey5 = registryKey2.OpenSubKey("Horizontal2nd", false))
						{
							if (registryKey5 != null)
							{
								foreach (string name2 in registryKey5.GetSubKeyNames())
								{
									using (RegistryKey registryKey6 = registryKey5.OpenSubKey(name2))
									{
										CommandButtonInfo commandButtonInfo2 = new CommandButtonInfo(registryKey6, null);
										CommandButtonManager.lstHorz2.Add(commandButtonInfo2);
										CommandButtonManager.RegisterShortcutKeyTree(commandButtonInfo2);
									}
								}
							}
						}
						using (RegistryKey registryKey7 = registryKey2.OpenSubKey("Vertical", false))
						{
							if (registryKey7 != null)
							{
								foreach (string name3 in registryKey7.GetSubKeyNames())
								{
									using (RegistryKey registryKey8 = registryKey7.OpenSubKey(name3))
									{
										CommandButtonInfo commandButtonInfo3 = new CommandButtonInfo(registryKey8, null);
										CommandButtonManager.lstVert.Add(commandButtonInfo3);
										CommandButtonManager.RegisterShortcutKeyTree(commandButtonInfo3);
									}
								}
							}
						}
						using (RegistryKey registryKey9 = registryKey2.OpenSubKey("Pool", false))
						{
							if (registryKey9 != null)
							{
								foreach (string name4 in registryKey9.GetSubKeyNames())
								{
									using (RegistryKey registryKey10 = registryKey9.OpenSubKey(name4))
									{
										CommandButtonInfo commandButtonInfo4 = new CommandButtonInfo(registryKey10, null);
										CommandButtonManager.lstPool.Add(commandButtonInfo4);
										CommandButtonManager.RegisterShortcutKeyTree(commandButtonInfo4);
									}
								}
							}
						}
					}
				}
				using (RegistryKey registryKey11 = RegistryUtil.CreateUserRoot("Volatile\\VolumeCache"))
				{
					foreach (string text in registryKey11.GetValueNames())
					{
						if (text.Length > 0)
						{
							int valueSafe = RegistryUtil.GetValueSafe<int>(registryKey11, text, -1);
							if (valueSafe != -1)
							{
								CommandButtonManager.dicVolumeDisplayNames[valueSafe] = text;
							}
						}
					}
				}
				CommandButtonManager.CreateDefaultButtons();
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "CommandButtonManager.Initialize");
			}
		}

		static void CreateDefaultButtons()
		{
			try
			{
				if (CommandButtonManager.lstHorz1.Count == 0)
				{
					CommandButtonManager.lstHorz1.AddRange(new CommandButtonInfo[]
					{
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.Group),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.RecentTab),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.RecentFile),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.AppLauncher),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.Separator),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.NewWindow),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.Clone),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.Separator),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.CloseCurrent),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.CloseWindow),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.CloseLeft),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.CloseRight),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.Separator),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.FilterBox),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.MiscTool),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.WindowTopMost),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.GoUpOne),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.Option),
						CommandButtonInfo.FromBuiltinID(BuiltinCommandID.Separator)
					});
					CommandButtonInfo commandButtonInfo = new CommandButtonInfo();
					commandButtonInfo.Type = CommandType.ScriptingCommand;
					commandButtonInfo.CommandID = 121;
					commandButtonInfo.DisplayText = StringResources.Global.UserInitialization[5];
					commandButtonInfo.IconResource = "\"%SystemRoot%\\system32\\SHELL32.dll\", 133";
					commandButtonInfo.TargetView = TargetView.None;
					CommandButtonInfo commandButtonInfo2 = new CommandButtonInfo();
					commandButtonInfo2.Type = CommandType.ScriptingCommand;
					commandButtonInfo2.CommandID = 38;
					commandButtonInfo2.TextLabelEnabled = false;
					commandButtonInfo2.DisplayText = StringResources.Global.UserInitialization[3];
					commandButtonInfo2.IconResource = "\"%SystemRoot%\\system32\\SHELL32.dll\", 256";
					commandButtonInfo2.Arguments = new string[]
					{
						"SecondViewBar",
						"!%#1%"
					};
					CommandButtonInfo commandButtonInfo3 = new CommandButtonInfo();
					commandButtonInfo3.Type = CommandType.ScriptingCommand;
					commandButtonInfo3.CommandID = 41;
					commandButtonInfo3.Arguments = new string[]
					{
						"SecondViewBar"
					};
					commandButtonInfo2.SubItems = new List<CommandButtonInfo>
					{
						commandButtonInfo3
					};
					CommandButtonInfo commandButtonInfo4 = new CommandButtonInfo();
					commandButtonInfo4.Type = CommandType.ScriptingCommand;
					commandButtonInfo4.CommandID = 38;
					commandButtonInfo4.TextLabelEnabled = false;
					commandButtonInfo4.DisplayText = StringResources.Global.UserInitialization[4];
					commandButtonInfo4.IconResource = "\"%SystemRoot%\\system32\\SHELL32.dll\", 252";
					commandButtonInfo4.Arguments = new string[]
					{
						"ThirdViewBar",
						"!%#1%"
					};
					CommandButtonInfo commandButtonInfo5 = new CommandButtonInfo();
					commandButtonInfo5.Type = CommandType.ScriptingCommand;
					commandButtonInfo5.CommandID = 41;
					commandButtonInfo5.Arguments = new string[]
					{
						"ThirdViewBar"
					};
					commandButtonInfo4.SubItems = new List<CommandButtonInfo>
					{
						commandButtonInfo5
					};
					CommandButtonManager.lstHorz1.Add(commandButtonInfo);
					CommandButtonManager.lstHorz1.Add(commandButtonInfo2);
					CommandButtonManager.lstHorz1.Add(commandButtonInfo4);
				}
				if (CommandButtonManager.lstHorz2.Count == 0 && CommandButtonManager.lstVert.Count == 0)
				{
					using (ShellItem shellItem = new ShellItem(COMGUIDS.FOLDERID_UsersLibraries))
					{
						if (shellItem.Available)
						{
							CommandButtonManager.lstHorz2.Add(CommandButtonInfo.FromIDL(shellItem, null, false, false));
							CommandButtonManager.lstVert.Add(CommandButtonInfo.FromIDL(shellItem, null, false, false));
						}
					}
					using (ShellItem shellItem2 = new ShellItem(COMGUIDS.FOLDERID_ComputerFolder))
					{
						if (shellItem2.Available)
						{
							CommandButtonManager.lstHorz2.Add(CommandButtonInfo.FromIDL(shellItem2, null, false, false));
							CommandButtonManager.lstVert.Add(CommandButtonInfo.FromIDL(shellItem2, null, false, false));
						}
					}
					using (ShellItem shellItem3 = new ShellItem("::{26EE0668-A00A-44D7-9371-BEB064C98683}"))
					{
						CommandButtonManager.lstHorz2.Add(CommandButtonInfo.FromIDL(shellItem3, null, false, false));
						CommandButtonManager.lstVert.Add(CommandButtonInfo.FromIDL(shellItem3, null, false, false));
					}
					CommandButtonManager.lstHorz2.Add(CommandButtonInfo.FromAppLauncherRaw(new string[]
					{
						"%windir%\\system32\\cmd.exe",
						"",
						"%cd%"
					}));
					CommandButtonManager.lstVert.Add(CommandButtonInfo.FromAppLauncherRaw(new string[]
					{
						"%windir%\\system32\\cmd.exe",
						"",
						"%cd%"
					}));
					if (GroupManager.ItemCount > 0)
					{
						GroupItemInfo groupItemInfo = GroupManager.Items.LastOrDefault<GroupItemInfo>();
						if (groupItemInfo != null)
						{
							CommandButtonInfo item = CommandButtonInfo.FromGroupName(groupItemInfo.Name);
							CommandButtonManager.lstHorz2.Add(item);
							CommandButtonManager.lstVert.Add(item);
						}
					}
					CommandButtonManager.Save(CommandBarType.All);
					Config.Save();
				}
			}
			catch (Exception)
			{
			}
		}

		static void RegisterShortcutKeyTree(CommandButtonInfo cbi)
		{
			if (cbi.KeyboardShortcut != 0)
			{
				KeyboardShortcutManager.Register(new KeyboardShortcutItem(cbi.KeyboardShortcut, cbi), false);
			}
			if (cbi.SubItems != null)
			{
				foreach (CommandButtonInfo cbi2 in cbi.SubItems)
				{
					CommandButtonManager.RegisterShortcutKeyTree(cbi2);
				}
			}
		}

		public static void Save(CommandBarType types)
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.CreateUserRoot("Commands"))
				{
					if (types.HasFlag(CommandBarType.Horizontal1st))
					{
						try
						{
							CommandButtonManager.EnterReadLock(CommandBarType.Horizontal1st);
							using (RegistryKey registryKey2 = registryKey.CreateSubKey("Horizontal1st"))
							{
								registryKey2.DeleteAllSubKeyTrees();
								int num = 1;
								foreach (CommandButtonInfo commandButtonInfo in CommandButtonManager.lstHorz1)
								{
									commandButtonInfo.SerializeToRegistry(registryKey2, num++);
								}
							}
						}
						catch (Exception)
						{
						}
						finally
						{
							CommandButtonManager.ReleaseReadLock(CommandBarType.Horizontal1st);
						}
					}
					if (types.HasFlag(CommandBarType.Horizontal2nd))
					{
						try
						{
							CommandButtonManager.EnterReadLock(CommandBarType.Horizontal2nd);
							using (RegistryKey registryKey3 = registryKey.CreateSubKey("Horizontal2nd"))
							{
								registryKey3.DeleteAllSubKeyTrees();
								int num2 = 1;
								foreach (CommandButtonInfo commandButtonInfo2 in CommandButtonManager.lstHorz2)
								{
									commandButtonInfo2.SerializeToRegistry(registryKey3, num2++);
								}
							}
						}
						catch (Exception)
						{
						}
						finally
						{
							CommandButtonManager.ReleaseReadLock(CommandBarType.Horizontal2nd);
						}
					}
					if (types.HasFlag(CommandBarType.Vertical))
					{
						try
						{
							CommandButtonManager.EnterReadLock(CommandBarType.Vertical);
							using (RegistryKey registryKey4 = registryKey.CreateSubKey("Vertical"))
							{
								registryKey4.DeleteAllSubKeyTrees();
								int num3 = 1;
								foreach (CommandButtonInfo commandButtonInfo3 in CommandButtonManager.lstVert)
								{
									commandButtonInfo3.SerializeToRegistry(registryKey4, num3++);
								}
							}
						}
						catch (Exception)
						{
						}
						finally
						{
							CommandButtonManager.ReleaseReadLock(CommandBarType.Vertical);
						}
					}
					try
					{
						using (RegistryKey registryKey5 = registryKey.CreateSubKey("Pool"))
						{
							registryKey5.DeleteAllSubKeyTrees();
							int num4 = 1;
							foreach (CommandButtonInfo commandButtonInfo4 in CommandButtonManager.lstPool)
							{
								commandButtonInfo4.SerializeToRegistry(registryKey5, num4++);
							}
						}
					}
					catch (Exception)
					{
					}
				}
				using (RegistryKey registryKey6 = RegistryUtil.CreateUserRoot("Volatile\\VolumeCache"))
				{
					registryKey6.DeleteAllValues();
					foreach (int num5 in CommandButtonManager.dicVolumeDisplayNames.Keys)
					{
						registryKey6.SetValue(CommandButtonManager.dicVolumeDisplayNames[num5], num5);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		public static IList<CommandButtonInfo> Items1st
		{
			get
			{
				return CommandButtonManager.lstHorz1;
			}
		}

		public static IList<CommandButtonInfo> Items2nd
		{
			get
			{
				return CommandButtonManager.lstHorz2;
			}
		}

		public static IList<CommandButtonInfo> VerticalItems
		{
			get
			{
				return CommandButtonManager.lstVert;
			}
		}

		public static IList<CommandButtonInfo> PooledItems
		{
			get
			{
				return CommandButtonManager.lstPool;
			}
		}

		public static IEnumerable<CommandButtonInfo> PluginItems
		{
			get
			{
				return (from cbi in CommandButtonManager.lstHorz1
				where cbi.Type == CommandType.PlugIn
				select cbi).Concat(from cbi in CommandButtonManager.lstHorz2
				where cbi.Type == CommandType.PlugIn
				select cbi).Concat(from cbi in CommandButtonManager.lstVert
				where cbi.Type == CommandType.PlugIn
				select cbi);
			}
		}

		public static IEnumerable<CommandButtonInfo> AllItems
		{
			get
			{
				return CommandButtonManager.lstHorz1.Concat(CommandButtonManager.lstHorz2.Concat(CommandButtonManager.lstVert.Concat(CommandButtonManager.lstPool)));
			}
		}

		static int IncrementPersistentIDSeed()
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Commands", true, true))
				{
					if (registryKey != null)
					{
						int num = RegistryUtil.GetValueSafe<int>(registryKey, "PersistentIDSeed", 1);
						if (num == 0)
						{
							num = 1;
						}
						registryKey.SetValue("PersistentIDSeed", num + 1);
						return num;
					}
				}
			}
			catch (Exception)
			{
			}
			return 1;
		}

		public static int CreatePersistentID()
		{
			int num = CommandButtonManager.IncrementPersistentIDSeed();
			int num2 = new Random(num).Next() & 65535;
			int num3 = num << 16 | num2;
			if (num3 == -1 || num3 == -2)
			{
				num3 = -10;
			}
			return num3;
		}

		public static bool GetBool(byte b, int n)
		{
			return ((int)b & 1 << n) != 0;
		}

		static IEnumerable<CommandButtonInfo> createItemsFromOldVersatileBar(RegistryKey rkItems, List<bool> lstShowText)
		{
			List<CommandButtonInfo> list = new List<CommandButtonInfo>();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			using (RegistryKey registryKey = rkItems.OpenSubKey("IconResource"))
			{
				if (registryKey != null)
				{
					foreach (string text in registryKey.GetValueNames())
					{
						string value = registryKey.GetValue(text) as string;
						if (!string.IsNullOrEmpty(value))
						{
							dictionary[text] = value;
						}
					}
				}
			}
			foreach (string text2 in rkItems.GetValueNames())
			{
				if (text2.Length > 0)
				{
					string iconResource;
					int num;
					Graphic.TryParseIconResourceToPathIndex(dictionary.GetValueOrDefault(text2), out iconResource, out num);
					CommandButtonInfo commandButtonInfo = new CommandButtonInfo();
					commandButtonInfo.DisplayText = text2;
					commandButtonInfo.TextLabelEnabled = (lstShowText.Count > list.Count && lstShowText[list.Count]);
					commandButtonInfo.IconResource = iconResource;
					switch (rkItems.GetValueKind(text2))
					{
					case RegistryValueKind.String:
					{
						string text3 = rkItems.GetValue(text2) as string;
						if (!string.IsNullOrEmpty(text3))
						{
							commandButtonInfo.Type = CommandType.Group;
							commandButtonInfo.GroupNames = text3.AsArray<string>();
							list.Add(commandButtonInfo);
						}
						break;
					}
					case RegistryValueKind.Binary:
					{
						byte[] idl = rkItems.GetValue(text2) as byte[];
						if (!ShellMethods.IsIDLNullOrEmpty(idl))
						{
							commandButtonInfo.Type = CommandType.File;
							commandButtonInfo.IDL = idl;
							list.Add(commandButtonInfo);
						}
						break;
					}
					case RegistryValueKind.DWord:
						list.Add(CommandButtonInfo.FromBuiltinID(BuiltinCommandID.Separator));
						break;
					case RegistryValueKind.MultiString:
					{
						string[] array = CommandButtonManager.parseOldVersatileBarAppLauncherItemValue(rkItems.GetValue(text2) as string[]);
						if (array != null)
						{
							commandButtonInfo.Type = CommandType.File;
							commandButtonInfo.Path = array[0];
							commandButtonInfo.Arguments = new string[]
							{
								array[1],
								array[2]
							};
							list.Add(commandButtonInfo);
						}
						break;
					}
					}
				}
			}
			return list;
		}

		public static string[] parseOldVersatileBarAppLauncherItemValue(string[] strsAppLaucherData)
		{
			if (strsAppLaucherData != null && strsAppLaucherData.Length == 3)
			{
				string str = strsAppLaucherData[0];
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar\\AppLauncher\\" + str))
				{
					if (registryKey != null)
					{
						string[] array = registryKey.GetValue(strsAppLaucherData[1], null) as string[];
						if (array != null && array.Length != 0 && !string.IsNullOrEmpty(array[0]))
						{
							return new List<string>
							{
								array[0],
								(array.Length > 1) ? (array[1] ?? string.Empty) : string.Empty,
								(array.Length > 2) ? (array[2] ?? string.Empty) : string.Empty
							}.ToArray();
						}
					}
				}
			}
			return null;
		}

		static bool DefaultTextLabelEnabled
		{
			get
			{
				return true;
			}
		}

		public static CommandButtonInfo FindByID(int id, bool fRemove)
		{
			CommandButtonInfo commandButtonInfo = CommandButtonManager.findCore(CommandButtonManager.lstHorz1, id, fRemove);
			if (commandButtonInfo == null)
			{
				commandButtonInfo = CommandButtonManager.findCore(CommandButtonManager.lstHorz2, id, fRemove);
				if (commandButtonInfo == null)
				{
					commandButtonInfo = CommandButtonManager.findCore(CommandButtonManager.lstVert, id, fRemove);
				}
			}
			return commandButtonInfo;
		}

		public static CommandButtonInfo FindByID(int id, bool fRemove, out CommandBarType barType)
		{
			barType = (CommandBarType)0;
			CommandButtonInfo commandButtonInfo = CommandButtonManager.findCore(CommandButtonManager.lstHorz1, id, fRemove);
			if (commandButtonInfo != null)
			{
				barType = CommandBarType.Horizontal1st;
			}
			else
			{
				commandButtonInfo = CommandButtonManager.findCore(CommandButtonManager.lstHorz2, id, fRemove);
				if (commandButtonInfo != null)
				{
					barType = CommandBarType.Horizontal2nd;
				}
				else
				{
					commandButtonInfo = CommandButtonManager.findCore(CommandButtonManager.lstVert, id, fRemove);
					if (commandButtonInfo != null)
					{
						barType = CommandBarType.Vertical;
					}
				}
			}
			return commandButtonInfo;
		}

		static CommandButtonInfo findCore(IList<CommandButtonInfo> lst, int id, bool fRemove)
		{
			int num = -1;
			for (int i = 0; i < lst.Count; i++)
			{
				CommandButtonInfo commandButtonInfo = lst[i];
				if (commandButtonInfo.ID == id)
				{
					num = i;
					break;
				}
				if (commandButtonInfo.SubItems != null && commandButtonInfo.SubItems.Count > 0)
				{
					CommandButtonInfo commandButtonInfo2 = CommandButtonManager.findCore(commandButtonInfo.SubItems, id, fRemove);
					if (commandButtonInfo2 != null)
					{
						return commandButtonInfo2;
					}
				}
			}
			if (num != -1)
			{
				CommandButtonInfo result = lst[num];
				if (fRemove)
				{
					lst.RemoveAt(num);
				}
				return result;
			}
			return null;
		}

		public static CommandButtonInfo FindInPool(int id)
		{
			return CommandButtonManager.findCore(CommandButtonManager.lstPool, id, false);
		}

		public static CommandButtonInfo FindByPersistentID(int persistentID)
		{
			CommandButtonInfo commandButtonInfo = CommandButtonManager.findByPIDCore(CommandButtonManager.lstHorz1, persistentID);
			if (commandButtonInfo == null)
			{
				commandButtonInfo = CommandButtonManager.findByPIDCore(CommandButtonManager.lstHorz2, persistentID);
				if (commandButtonInfo == null)
				{
					commandButtonInfo = CommandButtonManager.findByPIDCore(CommandButtonManager.lstVert, persistentID);
					if (commandButtonInfo == null)
					{
						commandButtonInfo = CommandButtonManager.findByPIDCore(CommandButtonManager.lstPool, persistentID);
					}
				}
			}
			return commandButtonInfo;
		}

		static CommandButtonInfo findByPIDCore(IList<CommandButtonInfo> lst, int pID)
		{
			foreach (CommandButtonInfo commandButtonInfo in lst)
			{
				if (commandButtonInfo.PersistentID == pID)
				{
					return commandButtonInfo;
				}
				if (commandButtonInfo.SubItems != null)
				{
					CommandButtonInfo commandButtonInfo2 = CommandButtonManager.findByPIDCore(commandButtonInfo.SubItems, pID);
					if (commandButtonInfo2 != null)
					{
						return commandButtonInfo2;
					}
				}
			}
			return null;
		}

		public static bool IsOwnerFrozen(CommandBarType barType)
		{
			if (barType == CommandBarType.Horizontal1st)
			{
				return Config.Bool(Scts.CommandBar_Frozen1st);
			}
			if (barType == CommandBarType.Horizontal2nd)
			{
				return Config.Bool(Scts.CommandBar_Frozen2nd);
			}
			return barType == CommandBarType.Vertical && Config.Bool(Scts.CommandBar_FrozenVrt);
		}

		public static void OnKeyboardShortcutOverwritten(KeyboardShortcutItem ksi)
		{
			ksi.CommandButtonInfo.KeyboardShortcut = 0;
			CommandButtonManager.Save(CommandBarType.All);
		}

		public static void RefreshCommandButtonInfoKey(CommandButtonInfo cbi, ref int count)
		{
			if (cbi.KeyChanged)
			{
				cbi.KeyboardShortcut = cbi.TemporaryKeyboardShortcut;
				cbi.KeyChanged = false;
			}
			cbi.TemporaryKeyboardShortcut = 0;
			if (cbi.KeyboardShortcut != 0)
			{
				count++;
				KeyboardShortcutManager.Register(new KeyboardShortcutItem(cbi.KeyboardShortcut, cbi), true);
			}
			if (cbi.SubItems != null)
			{
				foreach (CommandButtonInfo cbi2 in cbi.SubItems)
				{
					CommandButtonManager.RefreshCommandButtonInfoKey(cbi2, ref count);
				}
			}
		}

		public static void UpdateVolumeSerialNumber(int volumeSN, string strNewName)
		{
			if (!string.IsNullOrEmpty(strNewName))
			{
				CommandButtonManager.dicVolumeDisplayNames[volumeSN] = strNewName;
				return;
			}
			CommandButtonManager.dicVolumeDisplayNames.Remove(volumeSN);
		}

		public static string GetUserVolumeLableFromSerialNumber(int volumeSN)
		{
			string result;
			if (CommandButtonManager.dicVolumeDisplayNames.TryGetValue(volumeSN, out result))
			{
				return result;
			}
			return null;
		}

		public static void EnterReadLock(CommandBarType barType)
		{
			switch (barType)
			{
			case CommandBarType.Horizontal1st:
				CommandButtonManager.rwLock1st.EnterReadLock();
				return;
			case CommandBarType.Horizontal2nd:
				CommandButtonManager.rwLock2nd.EnterReadLock();
				return;
			case CommandBarType.Horizontal1st | CommandBarType.Horizontal2nd:
				break;
			case CommandBarType.Vertical:
				CommandButtonManager.rwLockVrt.EnterReadLock();
				break;
			default:
				return;
			}
		}

		public static void ReleaseReadLock(CommandBarType barType)
		{
			switch (barType)
			{
			case CommandBarType.Horizontal1st:
				CommandButtonManager.rwLock1st.ExitReadLock();
				return;
			case CommandBarType.Horizontal2nd:
				CommandButtonManager.rwLock2nd.ExitReadLock();
				return;
			case CommandBarType.Horizontal1st | CommandBarType.Horizontal2nd:
				break;
			case CommandBarType.Vertical:
				CommandButtonManager.rwLockVrt.ExitReadLock();
				break;
			default:
				return;
			}
		}

		public static void EnterWriteLock(CommandBarType barType)
		{
			switch (barType)
			{
			case CommandBarType.Horizontal1st:
				CommandButtonManager.rwLock1st.EnterWriteLock();
				return;
			case CommandBarType.Horizontal2nd:
				CommandButtonManager.rwLock2nd.EnterWriteLock();
				return;
			case CommandBarType.Horizontal1st | CommandBarType.Horizontal2nd:
				break;
			case CommandBarType.Vertical:
				CommandButtonManager.rwLockVrt.EnterWriteLock();
				break;
			default:
				return;
			}
		}

		public static void ReleaseWriteLock(CommandBarType barType)
		{
			switch (barType)
			{
			case CommandBarType.Horizontal1st:
				CommandButtonManager.rwLock1st.ExitWriteLock();
				return;
			case CommandBarType.Horizontal2nd:
				CommandButtonManager.rwLock2nd.ExitWriteLock();
				return;
			case CommandBarType.Horizontal1st | CommandBarType.Horizontal2nd:
				break;
			case CommandBarType.Vertical:
				CommandButtonManager.rwLockVrt.ExitWriteLock();
				break;
			default:
				return;
			}
		}

		static List<CommandButtonInfo> lstHorz1 = new List<CommandButtonInfo>();

		static List<CommandButtonInfo> lstHorz2 = new List<CommandButtonInfo>();

		static List<CommandButtonInfo> lstVert = new List<CommandButtonInfo>();

		static List<CommandButtonInfo> lstPool = new List<CommandButtonInfo>();

		const int BUTTONINDEX_PLUGIN = 65536;

		const int APPLAUNCHERDATA_LEN = 3;

		static ReaderWriterLockSlim rwLock1st = new ReaderWriterLockSlim();

		static ReaderWriterLockSlim rwLock2nd = new ReaderWriterLockSlim();

		static ReaderWriterLockSlim rwLockVrt = new ReaderWriterLockSlim();

		public static Dictionary<int, string> dicVolumeDisplayNames = new Dictionary<int, string>();
	}
}
