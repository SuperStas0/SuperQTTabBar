using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;

namespace QTTabBarLib
{
	static class ScriptingHelper
	{
		public static T EnsureArg<T>(object arg)
		{
			if (ScriptingHelper.IsArgNull(arg))
			{
				return default(T);
			}
			if (arg is T)
			{
				return (T)((object)arg);
			}
			if (!(typeof(T) == typeof(bool)))
			{
				if (typeof(T) == typeof(int))
				{
					if (arg is double)
					{
						double num = (double)arg;
						if (!double.IsNaN(num) && num < 2147483647.0 && num > -2147483648.0)
						{
							return (T)((object)((int)((long)num)));
						}
					}
					else if (arg is string)
					{
						int num2;
						if (int.TryParse((string)arg, out num2))
						{
							return (T)((object)num2);
						}
						if (string.IsNullOrWhiteSpace((string)arg))
						{
							return (T)((object)0);
						}
					}
					else if (arg is bool)
					{
						return (T)((object)(((bool)arg) ? 1 : 0));
					}
				}
				else if (typeof(T) == typeof(string))
				{
					return (T)((object)arg.ToString());
				}
				throw new ArgumentException(string.Format("The argument '{0}' is not valid for the command. '{1}' value is expected.", arg.ToString(), ScriptingHelper.TypeToScriptingTypeStr(typeof(T))));
			}
			if (arg is int)
			{
				return (T)((object)((int)arg != 0));
			}
			if (arg is double)
			{
				double num3 = (double)arg;
				return (T)((object)(num3 != 0.0 && num3 != double.NaN));
			}
			if (!(arg is string))
			{
				return (T)((object)true);
			}
			string text = ((string)arg) ?? string.Empty;
			bool flag;
			if (bool.TryParse(text, out flag))
			{
				return (T)((object)flag);
			}
			if (text.StartsWith("!") && text.Length > 1 && bool.TryParse(text.Substring(1), out flag))
			{
				return (T)((object)(!flag));
			}
			int num4;
			if (int.TryParse(text, out num4))
			{
				return (T)((object)(num4 != 0));
			}
			return (T)((object)(!string.IsNullOrWhiteSpace(text)));
		}

		public static bool TryCastArgument<T>(object arg, out T value)
		{
			if (ScriptingHelper.IsArgNull(arg) || !(arg is T))
			{
				value = default(T);
				return false;
			}
			value = (T)((object)arg);
			return true;
		}

		public static bool IsArgNull(object arg)
		{
			return arg == null || arg == DBNull.Value;
		}

		public static bool IsArgNullOrEmpty(object arg)
		{
			if (ScriptingHelper.IsArgNull(arg))
			{
				return true;
			}
			string a = arg.ToString();
			return a == string.Empty || a == "null";
		}

		public static bool ArgsEquals(object arg1, object arg2)
		{
			bool flag;
			if (ScriptingHelper.TryCastArgument<bool>(arg1, out flag))
			{
				bool flag2;
				return ScriptingHelper.TryCastArgument<bool>(arg2, out flag2) && flag == flag2;
			}
			Scripting.Window window;
			if (ScriptingHelper.TryCastArgument<Scripting.Window>(arg1, out window))
			{
				Scripting.Window window2;
				return ScriptingHelper.TryCastArgument<Scripting.Window>(arg2, out window2) && window.Handle == window2.Handle;
			}
			Scripting.Tab tab;
			if (ScriptingHelper.TryCastArgument<Scripting.Tab>(arg1, out tab))
			{
				Scripting.Tab tab2;
				return ScriptingHelper.TryCastArgument<Scripting.Tab>(arg2, out tab2) && tab.ID == tab2.ID;
			}
			double num;
			double num5;
			if (ScriptingHelper.TryCastArgument<double>(arg1, out num))
			{
				double num2;
				if (ScriptingHelper.TryCastArgument<double>(arg2, out num2))
				{
					return num == num2;
				}
				int num3;
				if (ScriptingHelper.TryCastArgument<int>(arg2, out num3))
				{
					return num == (double)num3;
				}
				long num4;
				return ScriptingHelper.TryCastArgument<long>(arg2, out num4) && num == (double)num4;
			}
			else if (ScriptingHelper.TryCastArgument<double>(arg2, out num5))
			{
				int num6;
				if (ScriptingHelper.TryCastArgument<int>(arg1, out num6))
				{
					return num5 == (double)num6;
				}
				long num7;
				return ScriptingHelper.TryCastArgument<long>(arg1, out num7) && num5 == (double)num7;
			}
			else
			{
				long num8;
				if (ScriptingHelper.TryCastArgument<long>(arg1, out num8))
				{
					long num9;
					return ScriptingHelper.TryCastArgument<long>(arg2, out num9) && num8 == num9;
				}
				string a;
				string b;
				return ScriptingHelper.TryCastArgument<string>(arg1, out a) && ScriptingHelper.TryCastArgument<string>(arg2, out b) && string.Equals(a, b, StringComparison.CurrentCulture);
			}
		}

		public static bool CompareArgs(object arg1, object arg2, bool fEqual)
		{
			IComparable comparable = arg1 as IComparable;
			IComparable comparable2 = arg2 as IComparable;
			if (comparable == null || comparable2 == null)
			{
				throw new ArgumentException("Arguments are not comparable.");
			}
			if (!fEqual)
			{
				return comparable.CompareTo(comparable2) > 0;
			}
			return comparable.CompareTo(comparable2) >= 0;
		}

		public static string TypeToScriptingTypeStr(Type t)
		{
			if (t == typeof(int))
			{
				return "Integer";
			}
			if (t == typeof(string))
			{
				return "String";
			}
			return t.ToString();
		}

		public static string[] ExtractQCollectionToStrings(object arg)
		{
			Scripting.QCollection qcollection;
			if (ScriptingHelper.TryCastArgument<Scripting.QCollection>(arg, out qcollection))
			{
				return qcollection.ToStringList().ToArray<string>();
			}
			return null;
		}

		public static List<byte[]> ExtractQCollectionToIDLists(object arg)
		{
			Scripting.QCollection qcollection;
			if (ScriptingHelper.TryCastArgument<Scripting.QCollection>(arg, out qcollection))
			{
				List<byte[]> list = new List<byte[]>();
				foreach (string path in qcollection.ToStringList())
				{
					using (ShellItem shellItem = new ShellItem(path))
					{
						if (shellItem.Available)
						{
							list.Add(shellItem.IDL);
						}
					}
				}
				return list;
			}
			string[] array = ScriptingHelper.SplitQuotedStrings(arg);
			if (array != null && array.Length != 0)
			{
				List<byte[]> list2 = new List<byte[]>();
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					using (ShellItem shellItem2 = new ShellItem(array2[i]))
					{
						if (shellItem2.Available)
						{
							list2.Add(shellItem2.IDL);
						}
					}
				}
				return list2;
			}
			return null;
		}

		public static string[] SplitQuotedStrings(object arg)
		{
			try
			{
				List<string> list = new List<string>();
				foreach (object obj in RegexLib.QuoteConcat.Matches(arg.ToString()))
				{
					Match match = (Match)obj;
					if (match.Groups[0].Success)
					{
						string value = match.Groups[1].Value;
						if (!string.IsNullOrEmpty(value))
						{
							list.Add(value);
						}
					}
				}
				if (list.Count > 0)
				{
					return list.ToArray();
				}
			}
			catch
			{
			}
			return null;
		}

		public static string[] MakeStringArrayFromArg(object arg)
		{
			if (arg != null)
			{
				string[] array = ScriptingHelper.ExtractQCollectionToStrings(arg);
				if (array == null)
				{
					array = ScriptingHelper.SplitQuotedStrings(arg);
					if (array == null && arg is string)
					{
						array = new string[]
						{
							(string)arg
						};
					}
				}
				return array;
			}
			return null;
		}

		public static T ParseEnum<T>(object arg, bool fAllowNull = true) where T : struct, IConvertible
		{
			if (ScriptingHelper.IsArgNull(arg) && fAllowNull)
			{
				return (T)((object)0);
			}
			T result;
			if (arg is int || arg is T)
			{
				if (Enum.TryParse<T>(arg.ToString(), out result))
				{
					char c = result.ToString()[0];
					if (!char.IsDigit(c) && c != '-')
					{
						return result;
					}
				}
				throw new ArgumentException(string.Format("A parameter is not valid number that represents {0}. A value {1} was passed.", typeof(T).Name, arg));
			}
			if (arg is Enum)
			{
				if (Enum.TryParse<T>(((int)arg).ToString(), out result))
				{
					char c2 = result.ToString()[0];
					if (!char.IsDigit(c2) && c2 != '-')
					{
						return result;
					}
				}
				throw new ArgumentException(string.Format("A parameter is not valid number that represents {0}. A value {1} was passed.", typeof(T).Name, arg));
			}
			string text = arg as string;
			if (text != null && Enum.TryParse<T>(text, true, out result))
			{
				return result;
			}
			throw new ArgumentException(string.Format("A parameter is not valid string that represents {0}. A value {1} was passed.", typeof(T).Name, arg));
		}

		public static T ParseEnum<T>(object arg, T defaultValue, bool fAllowNull = true) where T : struct, IConvertible
		{
			if (ScriptingHelper.IsArgNull(arg) && fAllowNull)
			{
				return defaultValue;
			}
			if (arg is int || arg is T)
			{
				T result;
				if (Enum.TryParse<T>(arg.ToString(), out result))
				{
					char c = result.ToString()[0];
					if (!char.IsDigit(c) && c != '-')
					{
						return result;
					}
				}
			}
			else if (arg is Enum)
			{
				T result;
				if (Enum.TryParse<T>(((int)arg).ToString(), out result))
				{
					char c2 = result.ToString()[0];
					if (!char.IsDigit(c2) && c2 != '-')
					{
						return result;
					}
				}
			}
			else
			{
				string text = arg as string;
				T result;
				if (text != null && Enum.TryParse<T>(text, true, out result))
				{
					return result;
				}
			}
			return defaultValue;
		}

		public static string MakePortName(int processID)
		{
			return Scripting.RemotingPortName + "_" + processID.ToString("X");
		}

		public static bool TrySerializeData(object dataIn, out SlotDataType type, out object dataOut)
		{
			type = SlotDataType.Null;
			dataOut = null;
			if (ScriptingHelper.IsArgNull(dataIn))
			{
				return true;
			}
			Scripting.Tab tab = dataIn as Scripting.Tab;
			if (tab != null)
			{
				type = SlotDataType.Tab;
				dataOut = new object[]
				{
					tab.ID,
					tab.Window.Handle
				};
				return true;
			}
			Scripting.Window window = dataIn as Scripting.Window;
			if (window != null)
			{
				type = SlotDataType.Window;
				dataOut = new object[]
				{
					window.Handle
				};
				return true;
			}
			Scripting.TabCollection tabCollection = dataIn as Scripting.TabCollection;
			if (tabCollection != null)
			{
				type = SlotDataType.TabCollection;
				object[] array = new object[2];
				array[0] = (from t in tabCollection.InnerCollection.OfType<Scripting.Tab>()
				select t.ID).ToArray<int>();
				array[1] = (from t in tabCollection.InnerCollection.OfType<Scripting.Tab>()
				select t.Window.Handle).ToArray<IntPtr>();
				dataOut = array;
				return true;
			}
			Scripting.WindowCollection windowCollection = dataIn as Scripting.WindowCollection;
			if (windowCollection != null)
			{
				type = SlotDataType.WindowCollection;
				dataOut = (from w in windowCollection.InnerCollection.OfType<Scripting.Window>()
				select w.Handle).ToArray<IntPtr>();
				return true;
			}
			if (dataIn is Scripting.Desktop)
			{
				type = SlotDataType.Desktop;
				return true;
			}
			Scripting.QCollection qcollection = dataIn as Scripting.QCollection;
			if (qcollection != null)
			{
				type = SlotDataType.Collection;
				dataOut = qcollection.InnerCollection.Select(delegate(object o)
				{
					if (o != null)
					{
						return o.ToString();
					}
					return "null";
				}).ToArray<string>();
				return true;
			}
			string text = dataIn as string;
			if (text != null)
			{
				type = SlotDataType.String;
				dataOut = text;
				return true;
			}
			if (dataIn is bool)
			{
				type = SlotDataType.Boolean;
				dataOut = dataIn;
				return true;
			}
			if (dataIn is int)
			{
				type = SlotDataType.Int32;
				dataOut = dataIn;
				return true;
			}
			if (dataIn is long)
			{
				type = SlotDataType.Int64;
				dataOut = dataIn;
				return true;
			}
			if (dataIn is double)
			{
				type = SlotDataType.Double;
				dataOut = dataIn;
				return true;
			}
			if (dataIn is decimal)
			{
				type = SlotDataType.Decimal;
				dataOut = dataIn;
				return true;
			}
			return false;
		}

		public static bool TryDeserializeData(object dataIn, SlotDataType type, out object dataOut)
		{
			object obj = null;
			object obj2 = null;
			object[] array = dataIn as object[];
			if (array != null)
			{
				if (array.Length != 0)
				{
					obj = array[0];
				}
				if (array.Length > 1)
				{
					obj2 = array[1];
				}
				if (array.Length > 2)
				{
					object obj3 = array[2];
				}
			}
			dataOut = null;
			switch (type)
			{
			case SlotDataType.Tab:
				if (obj != null)
				{
					IntPtr intPtr = IntPtr.Zero;
					if (obj2 is IntPtr)
					{
						intPtr = (IntPtr)obj2;
					}
					if (intPtr == IntPtr.Zero)
					{
						throw new Exception("failed TryDeserializeData");
					}
					dataOut = new Scripting.Tab((int)obj, Scripting.Window.Instance(intPtr));
					return true;
				}
				break;
			case SlotDataType.Window:
				if (obj != null && obj is IntPtr)
				{
					dataOut = Scripting.Window.Instance((IntPtr)obj);
					return true;
				}
				break;
			case SlotDataType.Desktop:
				dataOut = Scripting.Desktop.Instance;
				return true;
			case SlotDataType.TabCollection:
			{
				int[] array2 = obj as int[];
				if (array2 != null)
				{
					IntPtr[] array3 = obj2 as IntPtr[];
					if (array3 != null && array3.Length == array2.Length)
					{
						List<Scripting.Tab> list = new List<Scripting.Tab>();
						for (int i = 0; i < array2.Length; i++)
						{
							list.Add(new Scripting.Tab(array2[i], Scripting.Window.Instance(array3[i])));
						}
						dataOut = new Scripting.TabCollection(list);
						return true;
					}
				}
				break;
			}
			case SlotDataType.WindowCollection:
			{
				IntPtr[] array4 = dataIn as IntPtr[];
				if (array4 != null)
				{
					dataOut = new Scripting.WindowCollection(from p in array4
					select Scripting.Window.Instance(p));
					return true;
				}
				break;
			}
			case SlotDataType.Collection:
			{
				string[] array5 = dataIn as string[];
				if (array5 != null)
				{
					dataOut = new Scripting.QCollection(array5);
					return true;
				}
				break;
			}
			case SlotDataType.Boolean:
				if (dataIn is bool)
				{
					dataOut = (bool)dataIn;
					return true;
				}
				break;
			case SlotDataType.Int32:
				if (dataIn is int)
				{
					dataOut = (int)dataIn;
					return true;
				}
				break;
			case SlotDataType.Int64:
				if (dataIn is long)
				{
					dataOut = (long)dataIn;
					return true;
				}
				break;
			case SlotDataType.String:
			{
				string text = dataIn as string;
				if (text != null)
				{
					dataOut = text;
					return true;
				}
				return false;
			}
			case SlotDataType.Double:
				if (dataIn is double)
				{
					dataOut = (double)dataIn;
					return true;
				}
				break;
			case SlotDataType.Decimal:
				if (dataIn is decimal)
				{
					dataOut = (decimal)dataIn;
					return true;
				}
				break;
			}
			return false;
		}

		public static int ArgIndexFromModifierKeys(Keys modKeys)
		{
			int num = 0;
			if (modKeys.HasFlag(Keys.Control))
			{
				num |= 1;
			}
			if (modKeys.HasFlag(Keys.Shift))
			{
				num |= 2;
			}
			if (modKeys.HasFlag(Keys.Alt))
			{
				num |= 4;
			}
			return num;
		}

		public static byte[] Options
		{
			get
			{
				if (ScriptingHelper.options == null)
				{
					try
					{
						using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
						{
							if (registryKey != null)
							{
								ScriptingHelper.options = (registryKey.GetValue("ScriptingOptions") as byte[]);
							}
						}
					}
					catch
					{
					}
					if (ScriptingHelper.options == null)
					{
						ScriptingHelper.options = new byte[16];
					}
				}
				return ScriptingHelper.options;
			}
		}

		public static bool AssertCommand(int index, bool fThrowOnInvalid)
		{
			if (index >= 0 && ScriptingCommandTable.Items.Length > index)
			{
				return true;
			}
			if (fThrowOnInvalid)
			{
				throw new ArgumentException("");
			}
			return false;
		}

		public static string ObjectToString(object obj)
		{
			Scripting.Tab tab = obj as Scripting.Tab;
			if (tab != null)
			{
				return tab.Path;
			}
			Scripting.Window window = obj as Scripting.Window;
			if (window != null)
			{
				return window.Text.ToString();
			}
			Scripting.QCollection qcollection = obj as Scripting.QCollection;
			if (qcollection != null)
			{
				string text = "(Scripting.QCollection) ";
				foreach (string str in qcollection.ToStringList())
				{
					text = text + str + ", ";
				}
				text = text.TrimEnd(new char[]
				{
					',',
					' '
				});
				return text;
			}
			return (obj ?? "null").ToString();
		}

		public static bool IsValidCommad(ScriptingCommand command)
		{
			return ScriptingCommand.GoBack <= command && (command < ScriptingCommand.HIDDENCOMMAND_FIRST || (ScriptingCommand.HIDDENCOMMAND_LAST < command && command < ScriptingCommand.MAX_SCIPTINGCOMMAND));
		}

		public static bool IsExplorerProcess
		{
			get
			{
				if (ScriptingHelper.currentProcessName == null)
				{
					using (Process currentProcess = Process.GetCurrentProcess())
					{
						ScriptingHelper.currentProcessName = currentProcess.ProcessName;
					}
				}
				return ScriptingHelper.currentProcessName == "explorer";
			}
		}

		public const string MESSAGE_ARGUMENTEXCEPTION = "The parameter is not valid for the command.";

		public const string MESSAGE_ARGUMENTEXCEPTION_FIRSTARG = "The first parameter is not valid for the command.";

		public const string MESSAGE_INTERNALERROR = "Internal error.";

		public const string MESSAGE_ARGUMENT_INVALIDTYPE = "The argument '{0}' is not valid for the command. '{1}' value is expected.";

		public const string MESSAGE_ARGUMENT_ENUM_NUMBER = "A parameter is not valid number that represents {0}. A value {1} was passed.";

		public const string MESSAGE_ARGUMENT_ENUM_STRING = "A parameter is not valid string that represents {0}. A value {1} was passed.";

		public const string MESSAGE_EXPLORERDISPOSED = "The Explorer window seems to be closed already.";

		public const string MESSAGE_DESKTOPTOOLDISABLED = "The Dekstop Tool is required for this operation.";

		static byte[] options;

		static string currentProcessName;
	}
}
