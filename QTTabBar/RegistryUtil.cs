using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using Microsoft.Win32;

namespace QTTabBarLib
{
	static class RegistryUtil
	{
		public static T GetValueSafe<T>(RegistryKey rk, string valName, T defaultVal)
		{
			object obj = (rk != null) ? rk.GetValue(valName, defaultVal) : null;
			if (obj != null && obj is T)
			{
				return (T)((object)obj);
			}
			return defaultVal;
		}

		public static int GetInt32(RegistryKey rk, string valName, int defaultVal)
		{
			object value = rk.GetValue(valName);
			if (value != null)
			{
				switch (rk.GetValueKind(valName))
				{
				case RegistryValueKind.String:
				case RegistryValueKind.ExpandString:
				{
					int result;
					if (int.TryParse((string)value, out result))
					{
						return result;
					}
					break;
				}
				case RegistryValueKind.Binary:
				{
					byte[] array = value as byte[];
					if (array != null && array.Length > 3)
					{
						return BitConverter.ToInt32(array, 0);
					}
					break;
				}
				case RegistryValueKind.DWord:
					return (int)value;
				}
			}
			return defaultVal;
		}

		public static void Serialize<T>(T[] array, string valueName, RegistryKey rk)
		{
			if (array != null && rk != null)
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					new BinaryFormatter().Serialize(memoryStream, array);
					rk.SetValue(valueName, memoryStream.ToArray());
				}
			}
		}

		public static T[] Deserialize<T>(string valueName, RegistryKey rk)
		{
			byte[] array = null;
			try
			{
				array = (rk.GetValue(valueName, null) as byte[]);
			}
			catch
			{
				return null;
			}
			if (array != null && array.Length != 0)
			{
				using (MemoryStream memoryStream = new MemoryStream(array))
				{
					return (T[])new BinaryFormatter().Deserialize(memoryStream);
				}
			}
			return null;
		}

		public static IntPtr ReadPtr(string valName, RegistryKey rk)
		{
			object value = rk.GetValue(valName);
			if (value != null)
			{
				RegistryValueKind valueKind = rk.GetValueKind(valName);
				if (valueKind == RegistryValueKind.DWord)
				{
					if (!(value is int))
					{
						return (IntPtr)((int)((uint)value));
					}
					return (IntPtr)((int)value);
				}
				else if (valueKind == RegistryValueKind.QWord)
				{
					if (!(value is long))
					{
						return (IntPtr)((long)((ulong)value));
					}
					return (IntPtr)((long)value);
				}
			}
			return IntPtr.Zero;
		}

		public static void WritePtr(string valName, RegistryKey rk, IntPtr hwnd)
		{
			if (IntPtr.Size == 4)
			{
				rk.SetValue(valName, (int)hwnd);
				return;
			}
			rk.SetValue(valName, (long)hwnd, RegistryValueKind.QWord);
		}

		public static byte[] Int32ToByte(int[] input)
		{
			if (input == null)
			{
				return null;
			}
			if (input.Length != 0)
			{
				List<byte> list = new List<byte>();
				for (int i = 0; i < input.Length; i++)
				{
					list.AddRange(BitConverter.GetBytes(input[i]));
				}
				return list.ToArray();
			}
			return new byte[0];
		}

		public static int[] ByteToInt32(byte[] input)
		{
			if (input != null && input.Length > 3 && input.Length % 4 == 0)
			{
				List<int> list = new List<int>();
				for (int i = 0; i < input.Length; i += 4)
				{
					list.Add(BitConverter.ToInt32(input, i));
				}
				return list.ToArray();
			}
			return null;
		}

		public static Padding ByteToPadding(byte[] input)
		{
			if (input == null || input.Length != 4)
			{
				return Padding.Empty;
			}
			return new Padding(Config.EnsureRange((int)input[0], 64, 0), Config.EnsureRange((int)input[1], 64, 0), Config.EnsureRange((int)input[2], 64, 0), Config.EnsureRange((int)input[3], 64, 0));
		}

		public static bool[] ByteToBoolean(byte[] input, int len)
		{
			if (input != null)
			{
				List<bool> list = (from b in input
				select b > 0).ToList<bool>();
				while (list.Count < len)
				{
					list.Add(false);
				}
				return list.ToArray();
			}
			return null;
		}

		public static byte[] BooleanToByte(bool[] input)
		{
			if (input != null)
			{
				return (from b in input
				select (byte)(b ? 1 : 0)).ToArray<byte>();
			}
			return null;
		}

		public static RegistryKey OpenUserRoot(bool writable = false)
		{
			return Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar", writable);
		}

		public static RegistryKey OpenUserRoot(string subKeyName, bool writable = false, bool fCreate = false)
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar\\" + subKeyName, writable);
			if (registryKey == null && fCreate)
			{
				registryKey = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar\\" + subKeyName);
			}
			return registryKey;
		}

		public static RegistryKey CreateUserRoot(string subKeyName = null)
		{
			return Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar" + ((!string.IsNullOrEmpty(subKeyName)) ? ("\\" + subKeyName) : string.Empty));
		}

		public static RegistryKey OpenLocalMachine()
		{
			RegistryKey result;
			try
			{
				result = Registry.LocalMachine.OpenSubKey("Software\\Quizo\\QTTabBar", false);
			}
			catch
			{
				result = null;
			}
			return result;
		}

		public static bool RenameKey(RegistryKey rkParent, string keyNameOld, string keyNameNew)
		{
			try
			{
				if (rkParent == null || rkParent.GetSubKeyNames().Contains(keyNameNew))
				{
					return false;
				}
				using (RegistryKey registryKey = rkParent.CreateSubKey(keyNameNew))
				{
					using (RegistryKey registryKey2 = rkParent.OpenSubKey(keyNameOld))
					{
						if (registryKey2 == null)
						{
							return false;
						}
						RegistryUtil.CopyKey(registryKey2, registryKey);
					}
				}
				rkParent.DeleteSubKeyTree(keyNameOld, false);
				return true;
			}
			catch (Exception)
			{
			}
			return false;
		}

		static void CopyKey(RegistryKey rkOld, RegistryKey rkNew)
		{
			foreach (string name in rkOld.GetValueNames())
			{
				rkNew.SetValue(name, rkOld.GetValue(name), rkOld.GetValueKind(name));
			}
			foreach (string text in rkOld.GetSubKeyNames())
			{
				using (RegistryKey registryKey = rkNew.CreateSubKey(text))
				{
					using (RegistryKey registryKey2 = rkOld.OpenSubKey(text))
					{
						RegistryUtil.CopyKey(registryKey2, registryKey);
					}
				}
			}
		}

		public static void SetStringArraySafe(RegistryKey rk, string valName, string[] value)
		{
			if (value != null)
			{
				rk.SetValue(valName, (from s in value
				select s ?? string.Empty).ToArray<string>());
			}
		}

		public static bool DeleteSubkeyIfNoSiblings(RegistryKey rk, string pathRelative)
		{
			Func<RegistryKey, string, bool> f = null;
			f = delegate(RegistryKey rkRoot, string path)
			{
				rkRoot.DeleteSubKeyTree(path, false);
				string parentPath = RegistryUtil.GetParentPath(path);
				if (parentPath.Length > 0)
				{
					using (RegistryKey registryKey = rkRoot.OpenSubKey(parentPath, true))
					{
						if (registryKey != null)
						{
							if (registryKey.GetSubKeyNames().Length == 0)
							{
								return f(rkRoot, parentPath);
							}
							return false;
						}
					}
					return true;
				}
				return true;
			};
			return f(rk, pathRelative);
		}

		static string GetParentPath(string path)
		{
			if (path.EndsWith("\\"))
			{
				path = path.Substring(0, path.Length - 1);
			}
			if (path.Length > 0)
			{
				string[] array = path.Split(new char[]
				{
					'\\'
				});
				if (array.Length > 1)
				{
					string[] array2 = new string[array.Length - 1];
					Array.Copy(array, array2, array.Length - 1);
					return string.Join("\\", array2);
				}
			}
			return string.Empty;
		}

		public static void ForEachUsers(Action<RegistryKey> actionForUser, bool fWritable = true)
		{
			foreach (string text in Registry.Users.GetSubKeyNames())
			{
				if (RegistryUtil.IsValidUserSID(text))
				{
					try
					{
						using (RegistryKey registryKey = Registry.Users.OpenSubKey(text, fWritable))
						{
							if (registryKey != null)
							{
								try
								{
									actionForUser(registryKey);
								}
								catch
								{
								}
							}
						}
					}
					catch
					{
					}
				}
			}
		}

		static bool IsValidUserSID(string sid)
		{
			return !RegistryUtil.ExcludedUserNames.Contains(sid) && !sid.StartsWith("S-1-5-32-", StringComparison.OrdinalIgnoreCase) && !sid.StartsWith("S-1-5-3-", StringComparison.OrdinalIgnoreCase);
		}

		static IList<string> ExcludedUserNames
		{
			get
			{
				return new List<string>
				{
					".DEFAULT",
					"S-1-5-18",
					"S-1-5-19",
					"S-1-5-20"
				};
			}
		}

		public class RegistryValuePair
		{
			public RegistryValuePair(RegistryKey rk, string valueName)
			{
				this.name = valueName;
				this.valueKind = rk.GetValueKind(valueName);
				this.value = rk.GetValue(valueName);
			}

			public string Name
			{
				get
				{
					return this.name;
				}
			}

			public object Value
			{
				get
				{
					return this.value;
				}
			}

			public RegistryValueKind ValueKind
			{
				get
				{
					return this.valueKind;
				}
			}

			string name;

			object value;

			RegistryValueKind valueKind;
		}
	}
}
