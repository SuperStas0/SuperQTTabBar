using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class KeyboardShortcutManager
	{
		public static void Register(KeyboardShortcutItem ksi, bool fOverWrite = false)
		{
			object obj = KeyboardShortcutManager.syncObj;
			lock (obj)
			{
				int num = ksi.Value & -3145729;
				if (KeyShortcuts.Enabled(ksi.Value))
				{
					if (fOverWrite)
					{
						KeyboardShortcutManager.dic[num] = ksi;
					}
					else if (!KeyboardShortcutManager.dic.ContainsKey(num))
					{
						KeyboardShortcutManager.dic[num] = ksi;
					}
				}
				else if (num != 0)
				{
					if (fOverWrite)
					{
						KeyboardShortcutManager.dicDisabled[num] = ksi;
					}
					else if (!KeyboardShortcutManager.dicDisabled.ContainsKey(num))
					{
						KeyboardShortcutManager.dicDisabled[num] = ksi;
					}
				}
			}
		}

		public static bool TryGetItem(int key, out KeyboardShortcutItem ksi)
		{
			object obj = KeyboardShortcutManager.syncObj;
			bool result;
			lock (obj)
			{
				result = KeyboardShortcutManager.dic.TryGetValue(key, out ksi);
			}
			return result;
		}

		public static bool IsAssigned(int key)
		{
			object obj = KeyboardShortcutManager.syncObj;
			bool result;
			lock (obj)
			{
				result = KeyboardShortcutManager.dic.ContainsKey(key);
			}
			return result;
		}

		public static bool TryGetItemIncludingDisabled(int rawKey, out KeyboardShortcutItem ksi)
		{
			object obj = KeyboardShortcutManager.syncObj;
			bool result;
			lock (obj)
			{
				if (KeyboardShortcutManager.dic.TryGetValue(rawKey, out ksi))
				{
					result = true;
				}
				else
				{
					result = KeyboardShortcutManager.dicDisabled.TryGetValue(rawKey, out ksi);
				}
			}
			return result;
		}

		public static void Clear(KeyboardShortcutType type)
		{
			KeyboardShortcutManager.dic.RemoveByValue((KeyboardShortcutItem ksi) => ksi.Type == type);
			KeyboardShortcutManager.dicDisabled.RemoveByValue((KeyboardShortcutItem ksi) => ksi.Type == type);
		}

		public static void ClearAll()
		{
			KeyboardShortcutManager.dic.Clear();
			KeyboardShortcutManager.dicDisabled.Clear();
		}

		public static IEnumerable<KeyboardShortcutItem> Get(KeyboardShortcutType type)
		{
			object obj = KeyboardShortcutManager.syncObj;
			IEnumerable<KeyboardShortcutItem> result;
			lock (obj)
			{
				result = from ksi in KeyboardShortcutManager.dic.Values
				where ksi.Type == type
				select ksi;
			}
			return result;
		}

		public static IEnumerable<KeyboardShortcutItem> GetAll(KeyboardShortcutType type)
		{
			object obj = KeyboardShortcutManager.syncObj;
			IEnumerable<KeyboardShortcutItem> result;
			lock (obj)
			{
				result = (from ksi in KeyboardShortcutManager.dic.Values
				where ksi.Type == type
				select ksi).Concat(from ksi in KeyboardShortcutManager.dicDisabled.Values
				where ksi.Type == type
				select ksi);
			}
			return result;
		}

		public static IEnumerable<KeyboardShortcutItem> GetAll()
		{
			object obj = KeyboardShortcutManager.syncObj;
			IEnumerable<KeyboardShortcutItem> result;
			lock (obj)
			{
				result = KeyboardShortcutManager.dic.Values.Concat(KeyboardShortcutManager.dicDisabled.Values);
			}
			return result;
		}

		public static bool EditControlShouldProcessKey(KeyboardShortcutItem ksi, bool fSeeSearchBox)
		{
			Keys keys = (Keys)(ksi.RawKey & -65536);
			if (keys == Keys.None || keys == Keys.Shift)
			{
				IntPtr focus = PInvoke.GetFocus();
				if (focus != IntPtr.Zero)
				{
					string className = PInvoke.GetClassName(focus);
					return -1 != className.IndexOf("EDIT", StringComparison.OrdinalIgnoreCase) || (fSeeSearchBox && WindowUtil.SearchBarHasFocus());
				}
			}
			return false;
		}

		public static void OnKeyboardShortcutOverwritten(KeyboardShortcutItem ksi)
		{
			switch (ksi.Type)
			{
			case KeyboardShortcutType.Plugin:
				PluginManager.OnKeyboardShortcutOverwritten(ksi);
				return;
			case KeyboardShortcutType.Group:
				GroupManager.OnKeyboardShortcutOverwritten(ksi);
				return;
			case KeyboardShortcutType.AppLauncher:
				LauncherManager.OnKeyboardShortcutOverwritten(ksi);
				return;
			case KeyboardShortcutType.CommandButton:
				CommandButtonManager.OnKeyboardShortcutOverwritten(ksi);
				return;
			default:
				Config.OnKeyboardShortcutOverwritten(ksi);
				return;
			}
		}

		[Conditional("DEBUG")]
		public static void ShowValues()
		{
			string text = "";
			for (int i = 0; i < Config.ShortcutKeys.Length; i++)
			{
				text = text + "0x" + Config.ShortcutKeys[i].ToString("X") + ", ";
			}
			MessageBox.Show(text);
		}

		static Dictionary<int, KeyboardShortcutItem> dic = new Dictionary<int, KeyboardShortcutItem>();

		static Dictionary<int, KeyboardShortcutItem> dicDisabled = new Dictionary<int, KeyboardShortcutItem>();

		static object syncObj = new object();
	}
}
