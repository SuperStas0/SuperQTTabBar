using System;
using System.Collections.Generic;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class RestorationData
	{
		public RestorationData(byte[] idl, bool fLocked, string groupName)
		{
			this.IDL = idl;
			this.Locked = fLocked;
			this.GroupName = groupName;
		}

		public static List<RestorationData> Get(bool fStartUp, out int indexActivate, TargetView targetView = TargetView.Default)
		{
			List<RestorationData> list = new List<RestorationData>();
			List<string> list2 = new List<string>();
			indexActivate = 0;
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\" + RestorationData.GetRestorationRoot(targetView) + "\\Info", false, false))
				{
					if (registryKey != null)
					{
						string[] array = registryKey.GetValue("Groups") as string[];
						if (array != null)
						{
							list2.AddRange(array);
						}
					}
				}
				using (RegistryKey registryKey2 = RegistryUtil.OpenUserRoot("Volatile\\" + RestorationData.GetRestorationRoot(targetView), false, false))
				{
					if (registryKey2 != null)
					{
						bool flag = fStartUp && Config.Bool(Scts.RestoreLockedTabs);
						int num = 0;
						foreach (string text in registryKey2.GetValueNames())
						{
							if (text.Length == 0)
							{
								string text2 = registryKey2.GetValue(string.Empty) as string;
								if (!string.IsNullOrEmpty(text2))
								{
									int.TryParse(text2, out indexActivate);
								}
							}
							else
							{
								bool flag2 = text.EndsWith("L");
								if (flag2 || !flag)
								{
									byte[] idl = registryKey2.GetValue(text) as byte[];
									if (!ShellMethods.IsIDLNullOrEmpty(idl))
									{
										string groupName = null;
										if (list2.Count > num)
										{
											groupName = list2[num];
										}
										list.Add(new RestorationData(idl, flag2, groupName));
									}
								}
								num++;
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return list;
		}

		public static void Save(IList<LogData> closings, IList<bool> lockedTabs, IEnumerable<GroupItemInfo> groups, TargetView targetView = TargetView.Default)
		{
			if (targetView == TargetView.Default && ExplorerManager.CurrentExplorerIsRooted)
			{
				return;
			}
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, true))
				{
					if (registryKey != null)
					{
						registryKey.DeleteSubKeyTree(RestorationData.GetRestorationRoot(targetView), false);
						using (RegistryKey registryKey2 = registryKey.CreateSubKey(RestorationData.GetRestorationRoot(targetView)))
						{
							for (int i = 0; i < closings.Count; i++)
							{
								string text = i.ToString();
								if (lockedTabs.Count > i && lockedTabs[i])
								{
									text += "L";
								}
								registryKey2.SetValue(text, closings[i].IDL);
								if (closings[i].Active)
								{
									registryKey2.SetValue(string.Empty, i.ToString());
								}
							}
							using (RegistryKey registryKey3 = registryKey2.CreateSubKey("Info"))
							{
								List<string> list = new List<string>();
								if (groups != null)
								{
									foreach (GroupItemInfo groupItemInfo in groups)
									{
										list.Add((groupItemInfo != null) ? groupItemInfo.Name : string.Empty);
									}
								}
								registryKey3.SetValue("Groups", list.ToArray());
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		static string GetRestorationRoot(TargetView targetView)
		{
			if (targetView == TargetView.Second)
			{
				return "Restoration2nd";
			}
			if (targetView != TargetView.Third)
			{
				return "Restoration";
			}
			return "Restoration3rd";
		}

		public byte[] IDL;

		public bool Locked;

		public string GroupName;
	}
}
