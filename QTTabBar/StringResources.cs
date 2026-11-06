using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class StringResources
	{
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		static extern int lstrlen(IntPtr lpString);

		public static void Initialize()
		{
			try
			{
				StringResources.Initialized = true;
				StringResources.dic = new Dictionary<string, string[]>();
				if (!string.IsNullOrEmpty(Config.Path_LanguageFile) && File.Exists(Config.Path_LanguageFile))
				{
					try
					{
						string text = "\r\n";
						string oldValue = "\\r\\n";
						bool flag = false;
						using (XmlTextReader xmlTextReader = new XmlTextReader(Config.Path_LanguageFile))
						{
							while (xmlTextReader.Read())
							{
								if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.Name != "root")
								{
									if (xmlTextReader.Name == "FormatVersion")
									{
										flag = true;
									}
									string text2 = xmlTextReader.ReadString();
									if (text2.StartsWith(text))
									{
										text2 = text2.Substring(2);
									}
									string[] array = text2.Split(new string[]
									{
										text
									}, StringSplitOptions.None);
									for (int i = 0; i < array.Length; i++)
									{
										array[i] = array[i].Replace(oldValue, text);
									}
									StringResources.dic[xmlTextReader.Name] = array;
								}
							}
							if (!flag && string.Equals("explorer", Process.GetCurrentProcess().ProcessName, StringComparison.OrdinalIgnoreCase))
							{
								throw new FileFormatException("This language file format is old.\r\nPlease convert it with Language File Editor.");
							}
						}
						goto IL_280;
					}
					catch (XmlException ex)
					{
						try
						{
							if (string.Equals("explorer", Process.GetCurrentProcess().ProcessName, StringComparison.OrdinalIgnoreCase))
							{
								string str;
								string strTitle;
								if (QEnvironment.IsJapanese)
								{
									str = string.Concat(new string[]
									{
										"不正な言語ファイルです。\r\n\r\n\"",
										ex.SourceUri,
										"\"\r\n行: ",
										ex.LineNumber.ToString(),
										"\r\n位置: ",
										ex.LinePosition.ToString(),
										"\r\n\r\n既定の言語リソースが使用されます。"
									});
									strTitle = "QTTabBar - XML エラー";
								}
								else
								{
									str = string.Concat(new string[]
									{
										"Invalid language file.\r\n\r\n\"",
										ex.SourceUri,
										"\"\r\nLine: ",
										ex.LineNumber.ToString(),
										"\r\nPosition: ",
										ex.LinePosition.ToString(),
										"\r\n\r\nDefault language resource is used."
									});
									strTitle = "QTTabBar - XML Error";
								}
								ErrorDialog.Show(ErrorKind.InvalidLanguageXMLFile, IntPtr.Zero, str, strTitle, null);
							}
						}
						catch
						{
						}
						StringResources.dic.Clear();
						goto IL_280;
					}
					catch (FileFormatException ex2)
					{
						try
						{
							ErrorDialog.Show(ErrorKind.InvalidLanguageXMLFile, IntPtr.Zero, ex2.Message, "Old language file", null);
						}
						catch
						{
						}
						StringResources.dic.Clear();
						goto IL_280;
					}
					catch (Exception)
					{
						StringResources.dic.Clear();
						goto IL_280;
					}
				}
				Config.Path_LanguageFile = string.Empty;
				IL_280:
				foreach (string text3 in ResourceNames2.Items)
				{
					string[] array2 = Resources_String.ResourceManager.GetString(text3).Split(StringResources.SEPARATOR_CHAR);
					string[] array3 = null;
					StringResources.dic.TryGetValue(text3, out array3);
					if (array3 == null)
					{
						StringResources.dic[text3] = array2;
					}
					else
					{
						if (array3.Length < array2.Length)
						{
							List<string> list = new List<string>(array3);
							for (int k = array3.Length; k < array2.Length; k++)
							{
								list.Add(array2[k]);
							}
							array3 = list.ToArray();
							StringResources.dic[text3] = array3;
						}
						else if (array3.Length > array2.Length)
						{
							array3 = array3.Trim(array2.Length);
							StringResources.dic[text3] = array3;
						}
						for (int l = 0; l < array2.Length; l++)
						{
							if (string.IsNullOrWhiteSpace(array3[l]))
							{
								array3[l] = array2[l];
							}
						}
					}
				}
				StringResources.Locale = null;
				string[] array4;
				if (StringResources.dic.TryGetValue("Locale", out array4) && array4 != null && array4.Length != 0 && !string.IsNullOrEmpty(array4[0]))
				{
					try
					{
						StringResources.Locale = CultureInfo.GetCultureInfo(array4[0]);
					}
					catch
					{
					}
				}
				StringResources.InitializeFields();
			}
			catch (Exception ex3)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex3, "StringResources.Initialize");
			}
		}

		public static bool Initialized { get; set; }

		[Conditional("DEBUG")]
		static void Assert()
		{
		}

		public static CultureInfo Locale { get; set; }

		public static string Pluralize(string strRes, int c)
		{
			Regex regex = new Regex("\\[\\[(.*?)\\|(.*?)\\]\\]", RegexOptions.Compiled);
			Match match = regex.Match(strRes);
			while (match.Success)
			{
				if (match.Groups.Count == 3)
				{
					strRes = regex.Replace(strRes, match.Groups[(c > 1) ? 2 : 1].Value, 1);
				}
				match = match.NextMatch();
			}
			return strRes;
		}

		public static string PluralizeWithFormat(string strRes, int c)
		{
			return StringResources.Format(StringResources.Pluralize(strRes, c), new object[]
			{
				c
			});
		}

		public static string EnsureSafeLength(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return string.Empty;
			}
			if (str.Length > 256)
			{
				return str.Substring(0, 256);
			}
			return str;
		}

		public static string EnsureSafeLength(string str, string strAlternative, int maxLen, bool fAlternateIfExcess)
		{
			if (string.IsNullOrEmpty(str))
			{
				return strAlternative;
			}
			if (str.Length <= maxLen)
			{
				return str;
			}
			if (fAlternateIfExcess)
			{
				return strAlternative;
			}
			return str.Substring(0, maxLen);
		}

		public static string Format(string format, params object[] args)
		{
			string result;
			try
			{
				result = string.Format(format, args);
			}
			catch
			{
				result = format;
			}
			return result;
		}

		public static string LoadIndirectString(string strIndirect, string defaultString, bool fCache = false)
		{
			string text;
			if (fCache && StringResources.indirectStringCache.TryGetValue(strIndirect, out text))
			{
				return text;
			}
			StringBuilder stringBuilder = new StringBuilder(260);
			if (PInvoke.SHLoadIndirectString(strIndirect, stringBuilder, stringBuilder.Capacity, IntPtr.Zero) == 0 && stringBuilder.Length > 0)
			{
				text = stringBuilder.ToString();
				if (fCache)
				{
					StringResources.indirectStringCache[strIndirect] = text;
				}
				return text;
			}
			return defaultString;
		}

		public static string[] LoadMenuString(string path, int id, int index = -1)
		{
			int errorMode = PInvoke.SetErrorMode(1);
			try
			{
				IntPtr intPtr = PInvoke.LoadLibraryEx(path, IntPtr.Zero, 34);
				if (intPtr != IntPtr.Zero)
				{
					try
					{
						IntPtr intPtr2 = PInvoke.LoadMenu(intPtr, MCR.MAKEINTRESOURCE(id));
						if (intPtr2 != IntPtr.Zero)
						{
							try
							{
								if (index == -1)
								{
									return StringResources.LoadMenuStringFromHmenu(intPtr2);
								}
								IntPtr subMenu = PInvoke.GetSubMenu(intPtr2, index);
								if (subMenu != IntPtr.Zero)
								{
									return StringResources.LoadMenuStringFromHmenu(subMenu);
								}
							}
							finally
							{
								PInvoke.DestroyMenu(intPtr2);
							}
						}
					}
					finally
					{
						PInvoke.FreeLibrary(intPtr);
					}
				}
			}
			finally
			{
				PInvoke.SetErrorMode(errorMode);
			}
			return null;
		}

		static string[] LoadMenuStringFromHmenu(IntPtr hmenu)
		{
			int menuItemCount = PInvoke.GetMenuItemCount(hmenu);
			List<string> list = new List<string>();
			for (int i = 0; i < menuItemCount; i++)
			{
				int menuString = PInvoke.GetMenuString(hmenu, i, IntPtr.Zero, 0, 1024);
				if (menuString > 0)
				{
					IntPtr intPtr = Marshal.AllocCoTaskMem(menuString * 2 + 2);
					if (intPtr != IntPtr.Zero)
					{
						try
						{
							if (PInvoke.GetMenuString(hmenu, i, intPtr, menuString + 1, 1024) > 0)
							{
								list.Add(Marshal.PtrToStringUni(intPtr));
							}
						}
						finally
						{
							Marshal.FreeCoTaskMem(intPtr);
						}
					}
				}
			}
			return list.ToArray();
		}

		public unsafe static string[] LoadDialogResource(string path, int index, out string caption)
		{
			caption = null;
			int errorMode = PInvoke.SetErrorMode(1);
			try
			{
				IntPtr intPtr = PInvoke.LoadLibraryEx(PathString.ExpandEnvironmentVariables(path), IntPtr.Zero, 34);
				if (intPtr != IntPtr.Zero)
				{
					try
					{
						IntPtr intPtr2 = PInvoke.FindResource(intPtr, MCR.MAKEINTRESOURCE(index), (IntPtr)5);
						if (intPtr2 != IntPtr.Zero)
						{
							IntPtr intPtr3 = PInvoke.LockResource(PInvoke.LoadResource(intPtr, intPtr2));
							ushort* ptr = (ushort*)((void*)intPtr3);
							if (ptr[1] == 65535)
							{
								DLGTEMPLATEEX* ptr2 = (DLGTEMPLATEEX*)ptr;
								bool flag = (ptr2->style & 64U) != 0U || (ptr2->style & 72U) > 0U;
								ptr = (ushort*)((void*)(intPtr3 + sizeof(DLGTEMPLATEEX)));
								ptr = (ushort*)(((long)ptr + 1) & -2L);
								if (*ptr == 0)
								{
									ptr++;
								}
								else if (*ptr == 65535)
								{
									ptr += 2;
								}
								else
								{
									ptr += StringResources.lstrlen((IntPtr)((void*)ptr)) + 1;
								}
								ptr = (ushort*)(((long)ptr + 1) & -2L);
								if (*ptr == 0)
								{
									ptr++;
								}
								else if (*ptr == 65535)
								{
									ptr += 2;
								}
								else
								{
									ptr += StringResources.lstrlen((IntPtr)((void*)ptr)) + 1;
								}
								ptr = (ushort*)(((long)ptr + 1) & -2L);
								caption = Marshal.PtrToStringUni((IntPtr)((void*)ptr));
								ptr += StringResources.lstrlen((IntPtr)((void*)ptr)) + 1;
								if (flag)
								{
									ushort num = *(ptr++);
									ushort num2 = *(ptr++);
									ushort num3 = *(ptr++);
									ptr = (ushort*)(((long)ptr + 1) & -2L);
									ptr += StringResources.lstrlen((IntPtr)((void*)ptr)) + 1;
								}
								List<string> list = new List<string>();
								for (int i = 0; i < (int)ptr2->cDlgItems; i++)
								{
									ptr = (ushort*)(((long)ptr + 3) & -4L);
									ptr += sizeof(DLGITEMTEMPLATEEX) / 2;
									ptr = (ushort*)(((long)ptr + 1) & -2L);
									if (*ptr == 65535)
									{
										ptr += 2;
									}
									else
									{
										ptr += StringResources.lstrlen((IntPtr)((void*)ptr)) + 1;
									}
									ptr = (ushort*)(((long)ptr + 1) & -2L);
									if (*ptr == 65535)
									{
										ptr += 2;
										list.Add(null);
									}
									else
									{
										string item = Marshal.PtrToStringUni((IntPtr)((void*)ptr));
										list.Add(item);
										ptr += StringResources.lstrlen((IntPtr)((void*)ptr)) + 1;
									}
									ushort num4 = *(ptr++);
									if (num4 > 0)
									{
										ptr = (ushort*)(((long)ptr + 1) & -2L);
										byte* ptr3 = (byte*)ptr;
										ptr3 += num4;
										ptr = (ushort*)ptr3;
									}
								}
								return list.ToArray();
							}
						}
					}
					finally
					{
						PInvoke.FreeLibrary(intPtr);
					}
				}
			}
			finally
			{
				PInvoke.SetErrorMode(errorMode);
			}
			return null;
		}

		[Conditional("DEBUG")]
		public static void MakeLanguageFile()
		{
			string text = string.Empty;
			string text2 = "(n/a)";
			foreach (string text3 in ResourceNames2.Items)
			{
				string[] array = Resources_String.ResourceManager.GetString(text3).Split(StringResources.SEPARATOR_CHAR);
				text = text + "<" + text3 + ">\r\n";
				foreach (string text4Item in array)
				{
					string text4 = text4Item;
					if (text4.Length == 0)
					{
						text4 = text2;
					}
					text = text + SecurityElement.Escape(text4.Replace("\r\n", "\\r\\n")) + "\r\n";
				}
				text = text + "</" + text3 + ">\r\n\r\n\r\n";
			}
			using (StreamWriter streamWriter = new StreamWriter(Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\LanguageTemplatePart.xml", false, Encoding.UTF8))
			{
				streamWriter.Write(text);
			}
		}

		static void InitializeFields()
		{
			StringResources.Global._Global = StringResources.dic["Global"];
			StringResources.Global.Menu = StringResources.dic["GlobalMenu"];
			StringResources.Global.Tooltip = StringResources.dic["GlobalTooltip"];
			StringResources.Global.NotifyIcon = StringResources.dic["NotifyIcon"];
			StringResources.Global.ShortcutKeyName = StringResources.dic["ShortcutKeyName"];
			StringResources.Global.Toolbar = StringResources.dic["GlobalToolbar"];
			StringResources.Global.DefaultFont = StringResources.dic["DefaultFont"];
			StringResources.Global.GroupOpener = StringResources.dic["GroupOpener"];
			StringResources.Global.ViewColor = StringResources.dic["ViewColor"];
			StringResources.Global.DropHelper = StringResources.dic["DropHelper"];
			StringResources.Global.ShellContextMenu = StringResources.dic["ShellContextMenu"];
			StringResources.Global.Tokens = StringResources.dic["GlobalTokens"];
			StringResources.Global.ViewSync = StringResources.dic["ViewSync"];
			StringResources.Global.IEWarning = StringResources.dic["IEWarning"];
			StringResources.Global.UserInitialization = StringResources.dic["UserInitialization"];
			StringResources.Dialogs._Dialog = StringResources.dic["Dialog"];
			StringResources.Dialogs.Buttons = StringResources.dic["DialogButtons"];
			StringResources.Dialogs.Group = StringResources.dic["DialogGroup"];
			StringResources.Dialogs.AppLauncher = StringResources.dic["DialogAppLauncher"];
			StringResources.Dialogs.CopyMove = StringResources.dic["DialogCopyMove"];
			StringResources.Dialogs.Library = StringResources.dic["DialogLibrary"];
			StringResources.Dialogs.Error = StringResources.dic["DialogError"];
			StringResources.Dialogs.FileHashComputer = StringResources.dic["DialogFileHashComputer"];
			StringResources.Dialogs.KeyFinder = StringResources.dic["DialogKeyFinder"];
			StringResources.Dialogs.VersatileBar = StringResources.dic["DialogVersatileBar"];
			StringResources.Dialogs.FileRenamer = StringResources.dic["DialogFileRenamer"];
			StringResources.TabBar._TabBar = StringResources.dic["TabBar"];
			StringResources.TabBar.Menu = StringResources.dic["TabBarMenu"];
			StringResources.TabBar.MenuOrder = StringResources.dic["TabBarMenuOrder"];
			StringResources.TabBar.MenuViewActions = StringResources.dic["TabBarMenuViewActions"];
			StringResources.TabBar.Tooltip = StringResources.dic["TabBarTooltip"];
			StringResources.TabBar.TooltipViewActions = StringResources.dic["TabBarTooltipViewActions"];
			StringResources.TabBar.DragAndDrop = StringResources.dic["TabBarDragAndDrop"];
			StringResources.ButtonBar.Buttons = StringResources.dic["ButtonBarButtons"];
			StringResources.ButtonBar.Menu = StringResources.dic["ButtonBarMenu"];
			StringResources.ButtonBar.Tooltip = StringResources.dic["ButtonBarTooltip"];
			StringResources.VersatileBar.Menu = StringResources.dic["VersatileBarMenu"];
			StringResources.DesktopTool._DesktopTool = StringResources.dic["DesktopTool"];
			StringResources.Option._Option = StringResources.dic["Option"];
			StringResources.Option.OptionGenre = StringResources.dic["OptionGenre"];
			StringResources.Option.OptionTooltip = StringResources.dic["OptionTooltip"];
			StringResources.Option.General = StringResources.dic["OptionGeneral"];
			StringResources.Option.History = StringResources.dic["OptionHistory"];
			StringResources.Option.Tab = StringResources.dic["OptionTab"];
			StringResources.Option.Window = StringResources.dic["OptionWindow"];
			StringResources.Option.Toolbar = StringResources.dic["OptionToolbar"];
			StringResources.Option.FolderView = StringResources.dic["OptionFolderView"];
			StringResources.Option.Appearance = StringResources.dic["OptionAppearance"];
			StringResources.Option.Group = StringResources.dic["OptionGroup"];
			StringResources.Option.AppLauncher = StringResources.dic["OptionAppLauncher"];
			StringResources.Option.Plugin = StringResources.dic["OptionPlugin"];
			StringResources.Option.KeyShortcut = StringResources.dic["OptionKeyShortcuts"];
			StringResources.Option.Preview = StringResources.dic["OptionPreview"];
			StringResources.Option.SubFolderMenu = StringResources.dic["OptionSubFolderMenu"];
			StringResources.Option.DesktopTool = StringResources.dic["OptionDesktopTool"];
			StringResources.Option.Sounds = StringResources.dic["OptionSound"];
			StringResources.Option.Miscs = StringResources.dic["OptionMiscs"];
			StringResources.Option.Commandbar = StringResources.dic["OptionCommandBar"];
			StringResources.Option.ExtraView = StringResources.dic["OptionExtraView"];
			StringResources.Option.Event = StringResources.dic["OptionEvent"];
			StringResources.Option.EventSource = StringResources.dic["OptionEventSource"];
			StringResources.Option.EventActions = StringResources.dic["OptionEventActions"];
			StringResources.Option.SearchOpt = StringResources.dic["OptionSearchOpt"];
			StringResources.CommandBar.Type = StringResources.dic["CommandBarType"];
			StringResources.CommandBar.SubType = StringResources.dic["CommandBarSubType"];
			StringResources.CommandBar.FileAction = StringResources.dic["CommandBarFileAction"];
			StringResources.CommandBar.GroupAction = StringResources.dic["CommandBarGroupAction"];
			StringResources.CommandBar.Editor = StringResources.dic["CommandBarEditor"];
			StringResources.CommandBar.DragDrop = StringResources.dic["CommandBarDragDrop"];
			StringResources.CommandBar.Tokens = StringResources.dic["CommandTokens"];
			StringResources.CommandBar.WindowSize = StringResources.dic["CommandBarWindowSize"];
			StringResources.CommandBar.Dialog = StringResources.dic["CommandBarDialog"];
		}

		public static string CopyTo
		{
			get
			{
				return StringResources.LoadIndirectString("@shell32.dll,-49872", "Copy to %1", true);
			}
		}

		public static string MoveTo
		{
			get
			{
				return StringResources.LoadIndirectString("@shell32.dll,-49873", "Move to %1", true);
			}
		}

		public static string LinkIn
		{
			get
			{
				return StringResources.LoadIndirectString("@shell32.dll,-49874", "Create link in %1", true);
			}
		}

		public static string OpenWith
		{
			get
			{
				return StringResources.LoadIndirectString("@shell32.dll,-49875", "Open with %1", true);
			}
		}

		public static string Copy
		{
			get
			{
				return StringResources.LoadIndirectString("@shell32.dll,-4146", "Copy", true);
			}
		}

		public static string Move
		{
			get
			{
				return StringResources.LoadIndirectString("@shell32.dll,-4145", "Move", true);
			}
		}

		public static string Link
		{
			get
			{
				return StringResources.LoadIndirectString("@shell32.dll,-4149", "Link", true);
			}
		}

		public static string OpenHelp
		{
			get
			{
				return StringResources.LoadIndirectString("@shell32.dll,-4465", "Opens Help.", false);
			}
		}

		[Conditional("DEBUG")]
		public static void VerifyResourceCounts()
		{
			using (StreamWriter streamWriter = new StreamWriter(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\ResourceVerification_" + Resources_String._lang + ".txt"))
			{
				streamWriter.WriteLine(DateTime.Now);
				streamWriter.WriteLine(Resources_String._lang);
				foreach (object obj in Resources_String.ResourceManager.GetResourceSet(CultureInfo.CurrentCulture, true, true))
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					int num = dictionaryEntry.Value.ToString().Split(new char[]
					{
						';'
					}).Length;
					streamWriter.WriteLine(dictionaryEntry.Key.ToString() + "\t" + num.ToString() + " items");
				}
			}
		}

		static Dictionary<string, string[]> dic;

		static readonly char[] SEPARATOR_CHAR = new char[]
		{
			';'
		};

		const string FormatVersion = "FormatVersion";

		const string KEY_LOCALE = "Locale";

		static IDictionary<string, string> indirectStringCache = new Dictionary<string, string>();

		public static class Global
		{
			public static string[] _Global;

			public static string[] Menu;

			public static string[] Tooltip;

			public static string[] NotifyIcon;

			public static string[] ShortcutKeyName;

			public static string[] Toolbar;

			public static string[] GroupOpener;

			public static string[] DefaultFont;

			public static string[] ViewColor;

			public static string[] DropHelper;

			public static string[] ShellContextMenu;

			public static string[] Tokens;

			public static string[] ViewSync;

			public static string[] IEWarning;

			public static string[] UserInitialization;
		}

		public static class Dialogs
		{
			public static string[] _Dialog;

			public static string[] Buttons;

			public static string[] Group;

			public static string[] AppLauncher;

			public static string[] CopyMove;

			public static string[] Library;

			public static string[] Error;

			public static string[] FileHashComputer;

			public static string[] KeyFinder;

			public static string[] VersatileBar;

			public static string[] FileRenamer;
		}

		public static class TabBar
		{
			public static string[] _TabBar;

			public static string[] Menu;

			public static string[] MenuOrder;

			public static string[] MenuViewActions;

			public static string[] Tooltip;

			public static string[] TooltipViewActions;

			public static string[] DragAndDrop;
		}

		public static class ButtonBar
		{
			public static string[] Buttons;

			public static string[] Menu;

			public static string[] Tooltip;
		}

		public static class VersatileBar
		{
			public static string[] Menu;
		}

		public static class DesktopTool
		{
			public static string[] _DesktopTool;
		}

		public static class Option
		{
			public static string[] _Option;

			public static string[] OptionGenre;

			public static string[] OptionTooltip;

			public static string[] General;

			public static string[] History;

			public static string[] Tab;

			public static string[] Window;

			public static string[] Toolbar;

			public static string[] FolderView;

			public static string[] Appearance;

			public static string[] Group;

			public static string[] AppLauncher;

			public static string[] Plugin;

			public static string[] KeyShortcut;

			public static string[] Preview;

			public static string[] SubFolderMenu;

			public static string[] DesktopTool;

			public static string[] Sounds;

			public static string[] Miscs;

			public static string[] Commandbar;

			public static string[] ExtraView;

			public static string[] Event;

			public static string[] EventSource;

			public static string[] EventActions;

			public static string[] SearchOpt;
		}

		public static class CommandBar
		{
			public static string[] Type;

			public static string[] SubType;

			public static string[] FileAction;

			public static string[] GroupAction;

			public static string[] Editor;

			public static string[] DragDrop;

			public static string[] Tokens;

			public static string[] WindowSize;

			public static string[] Dialog;
		}
	}
}
