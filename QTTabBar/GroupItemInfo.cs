using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class GroupItemInfo
	{
		public GroupItemInfo(string groupName)
		{
			this.Name = groupName;
			this.Color = -1;
			this.wrapper = new ReadOnlyCollection<byte[]>(this.idls);
		}

		public static GroupItemInfo FromRegistryKey(RegistryKey rkItem, string name)
		{
			GroupItemInfo groupItemInfo = new GroupItemInfo(name);
			foreach (string text in rkItem.GetValueNames())
			{
				if (text == "IconResource")
				{
					string text2 = rkItem.GetValue(text) as string;
					if (!string.IsNullOrEmpty(text2))
					{
						groupItemInfo.IconResource = text2;
					}
				}
				else if (text == "Color")
				{
					groupItemInfo.Color = RegistryUtil.GetValueSafe<int>(rkItem, text, -1);
				}
				else
				{
					byte[] array = rkItem.GetValue(text) as byte[];
					if (!ShellMethods.IsIDLNullOrEmpty(array))
					{
						groupItemInfo.Add(array, text.EndsWith("L"));
					}
				}
			}
			return groupItemInfo;
		}

		public static GroupItemInfo[] FromNames(string[] groupNames)
		{
			return (from gi in groupNames.Select(delegate(string groupName)
			{
				GroupItemInfo groupItemInfo;
				if (GroupManager.TryGet(groupName, out groupItemInfo) && groupItemInfo.Items.Count > 0)
				{
					return groupItemInfo;
				}
				return null;
			})
			where gi != null
			select gi).ToArray<GroupItemInfo>();
		}

		public string Name { get; set; }

		public ReadOnlyCollection<byte[]> Items
		{
			get
			{
				return this.wrapper;
			}
		}

		public string EnsurePath(int index)
		{
			if (index < 0 || index > this.idls.Count - 1)
			{
				throw new ArgumentOutOfRangeException("index", index, "this.idl.Count is " + this.idls.Count.ToString());
			}
			while (index > this.paths.Count - 1)
			{
				this.paths.Add(null);
			}
			if (this.paths[index] == null)
			{
				using (ShellItem shellItem = new ShellItem(this.idls[index], false))
				{
					if (shellItem.HasPath)
					{
						this.paths[index] = shellItem.Path;
						return shellItem.Path;
					}
				}
				this.paths[index] = string.Empty;
			}
			return this.paths[index];
		}

		public void Add(byte[] item, bool fInitiallyLocked = false)
		{
			if (!ShellMethods.IsIDLNullOrEmpty(item))
			{
				this.idls.Add(item);
				this.locks.Add(fInitiallyLocked);
			}
		}

		public void AddRange(IEnumerable<QMenuItem> menuItems)
		{
			foreach (QMenuItem qmenuItem in menuItems)
			{
				this.idls.Add(qmenuItem.IDL);
				this.locks.Add(qmenuItem.GroupItemIsLocked);
			}
		}

		public void RemoveAt(int index)
		{
			this.idls.RemoveAt(index);
			if (this.paths.Count > index)
			{
				this.paths.RemoveAt(index);
			}
			if (this.locks.Count > index)
			{
				this.locks.RemoveAt(index);
			}
		}

		public void Clear()
		{
			this.idls.Clear();
			this.paths.Clear();
			this.locks.Clear();
		}

		public void Save()
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Groups", true, true))
			{
				if (registryKey != null)
				{
					registryKey.DeleteSubKey(this.Name, false);
					using (RegistryKey registryKey2 = registryKey.CreateSubKey(this.Name))
					{
						if (registryKey2 != null)
						{
							for (int i = 0; i < this.idls.Count; i++)
							{
								if (!ShellMethods.IsIDLNullOrEmpty(this.idls[i]))
								{
									string text = i.ToString();
									if (this.locks[i])
									{
										text += "L";
									}
									registryKey2.SetValue(text, this.idls[i]);
								}
							}
							registryKey2.SetValue("IconResource", this.IconResource ?? string.Empty);
						}
					}
				}
			}
		}

		public int KeyboardShortcut { get; set; }

		public bool IsStartUp { get; set; }

		public bool ItemIsLocked(int index)
		{
			return this.locks[index];
		}

		public string IconResource { get; set; }

		public int Color { get; set; }

		public bool HasValidColor
		{
			get
			{
				return ViewColorManager.IsValidColor(this.Color);
			}
		}

		List<byte[]> idls = new List<byte[]>();

		ReadOnlyCollection<byte[]> wrapper;

		List<string> paths = new List<string>();

		List<bool> locks = new List<bool>();
	}
}
