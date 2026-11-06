using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class ViewColorManager
	{
		public static void Initialize()
		{
			try
			{
				ViewColorManager.lst.Clear();
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("FolderView\\Colors", false, false))
				{
					if (registryKey != null)
					{
						foreach (string text in registryKey.GetValueNames())
						{
							try
							{
								FolderViewItemColor item;
								if (text.Length > 0 && ViewColorManager.TryParseToColors(registryKey.GetValue(text) as string[], out item))
								{
									ViewColorManager.lst.Add(item);
								}
							}
							catch
							{
							}
						}
					}
				}
				ViewColorManager.Enabled = (!Config.Bool(Scts.ViewDisableExtendedColor) && ViewColorManager.lst.Count > 0);
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "ViewColorManager.Initialize");
			}
		}

		public static void InstallShellExtension(bool fInstall)
		{
			try
			{
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Classes", true))
				{
					if (registryKey != null)
					{
						if (fInstall)
						{
							using (RegistryKey registryKey2 = registryKey.CreateSubKey("AllFilesystemObjects\\shell\\QTTabBar.editColor"))
							{
								registryKey2.SetValue(string.Empty, StringResources.EnsureSafeLength(StringResources.Global.ViewColor[0], Resources_String.ViewColor, 64, true));
								registryKey2.SetValue("Position", "Bottom");
								using (RegistryKey registryKey3 = registryKey2.CreateSubKey("DropTarget"))
								{
									registryKey3.SetValue("CLSID", typeof(StaticVerbInvocation).GUID.ToString("B"));
								}
								goto IL_14F;
							}
						}
						bool flag = true;
						using (RegistryKey registryKey4 = registryKey.OpenSubKey("AllFilesystemObjects", true))
						{
							if (registryKey4 != null)
							{
								bool flag2 = true;
								using (RegistryKey registryKey5 = registryKey4.OpenSubKey("shell", true))
								{
									if (registryKey5 != null)
									{
										registryKey5.DeleteSubKeyTree("QTTabBar.editColor", false);
										flag2 = (registryKey5.GetSubKeyNames().Length != 0 || registryKey5.GetValueNames().Length != 0);
									}
								}
								if (!flag2)
								{
									registryKey4.DeleteSubKeyTree("shell", false);
								}
								flag = (registryKey4.GetSubKeyNames().Length != 0 || registryKey4.GetValueNames().Length != 0);
							}
						}
						if (!flag)
						{
							registryKey.DeleteSubKeyTree("AllFilesystemObjects", false);
						}
					}
					IL_14F:;
				}
			}
			catch (Exception)
			{
			}
		}

		public static int OnVerbInvoked(System.Runtime.InteropServices.ComTypes.IDataObject pDataObj)
		{
			object obj = null;
			try
			{
				if (PInvoke.SHCreateShellItemArrayFromDataObject(pDataObj, COMGUIDS.IID_IShellItemArray, out obj) == 0)
				{
					IShellItemArray shellItemArray = obj as IShellItemArray;
					if (shellItemArray != null)
					{
						List<IntPtr> list = shellItemArray.ExtractToPidl();
						if (list.Count > 0)
						{
							string text = string.Empty;
							int num = 0;
							foreach (IntPtr pidl in list)
							{
								using (ShellItem shellItem = new ShellItem(pidl, true))
								{
									if (shellItem.HasPath)
									{
										text = text + "\"" + shellItem.Path + "\" ";
										if (++num > 32)
										{
											MessageBox.Show("You are creating too many color items.\r\n\r\nPlease consider using Conditions to avoid affecting performance.", "QTTabBar", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
											return 0;
										}
									}
								}
							}
							text = text.Trim();
							if (text.Length > 0)
							{
								Process.Start(new ProcessStartInfo(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\QTTabBar\\ShellExt\\ViewColor\\ViewColorSetter.exe")
								{
									Arguments = text
								});
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
				QMarshal.ReleaseComObject(pDataObj);
			}
			return 0;
		}

		public static bool TryGetColors(IFolderView folderView, bool fDesktop, int index, FOLDERVIEWMODE currentView, out int colorFore, out int colorBack)
		{
			bool fFolder;
			string text;
			string displayName;
			ViewColorManager.GetPathForListViewItem(folderView, index, out fFolder, out text, out displayName);
			colorFore = (colorBack = -1);
			if (text != null)
			{
				foreach (FolderViewItemColor folderViewItemColor in ViewColorManager.lst)
				{
					if (folderViewItemColor.IsMatch(text, displayName, fFolder, fDesktop, false, index, currentView))
					{
						if (colorFore == -1 && ViewColorManager.IsValidColor(folderViewItemColor.ForeColor))
						{
							colorFore = folderViewItemColor.ForeColor;
						}
						if (colorBack == -1 && ViewColorManager.IsValidColor(folderViewItemColor.BackColor))
						{
							colorBack = folderViewItemColor.BackColor;
						}
						if (colorFore != -1 && colorBack != -1)
						{
							return true;
						}
					}
				}
				return colorFore != -1 || colorBack != -1;
			}
			return false;
		}

		public static bool TryGetColors(string path, string displayName, bool fFolder, out int colorFore, out int colorBack)
		{
			colorFore = (colorBack = -1);
			foreach (FolderViewItemColor folderViewItemColor in ViewColorManager.lst)
			{
				if (folderViewItemColor.IsMatch(path, displayName, fFolder, false, true, -1, FOLDERVIEWMODE.FVM_AUTO))
				{
					if (colorFore == -1 && ViewColorManager.IsValidColor(folderViewItemColor.ForeColor))
					{
						colorFore = folderViewItemColor.ForeColor;
					}
					if (colorBack == -1 && ViewColorManager.IsValidColor(folderViewItemColor.BackColor))
					{
						colorBack = folderViewItemColor.BackColor;
					}
					if (colorFore != -1 && colorBack != -1)
					{
						return true;
					}
				}
			}
			return colorFore != -1 || colorBack != -1;
		}

		static void GetPathForListViewItem(IFolderView folderView, int index, out bool fFolder, out string path, out string displayName)
		{
			fFolder = true;
			string text;
			displayName = (text = null);
			path = text;
			IShellFolder shellFolder = null;
			IntPtr zero = IntPtr.Zero;
			try
			{
				if (folderView != null)
				{
					folderView.GetShellFolder(out shellFolder);
					if (shellFolder != null && folderView.Item(index, out zero) == 0 && shellFolder.GetDisplayNameOf(zero, SHGDNF.FORPARSING, out path) == 0 && shellFolder.GetDisplayNameOf(zero, SHGDNF.NORMAL, out displayName) == 0)
					{
						SFGAO sfgao = SFGAO.STREAM | SFGAO.FOLDER;
						if (shellFolder.GetAttributesOf(1, new IntPtr[]
						{
							zero
						}, ref sfgao) == 0)
						{
							fFolder = (sfgao.HasFlag(SFGAO.FOLDER) && !sfgao.HasFlag(SFGAO.STREAM));
						}
					}
				}
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(zero);
				}
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
			}
		}

		static bool TryParseToColors(string[] strs, out FolderViewItemColor fvic)
		{
			string key = string.Empty;
			int colorFore = -1;
			int colorBack = -1;
			FolderViewColorEnabledConditions folderViewColorEnabledConditions = FolderViewColorEnabledConditions.ZeroMeansAll;
			FolderViewDynamicColor dynamicColorFore = FolderViewDynamicColor.None;
			FolderViewDynamicColor dynamicColorBack = FolderViewDynamicColor.None;
			fvic = null;
			if (strs != null && strs.Length >= 4)
			{
				key = (strs[0] ?? string.Empty);
				int.TryParse(strs[1], out colorFore);
				int.TryParse(strs[2], out colorBack);
				int num;
				int.TryParse(strs[3], out num);
				FolderViewColorConditions folderViewColorConditions = (FolderViewColorConditions)num;
				int num2;
				if (strs.Length > 4 && int.TryParse(strs[4], out num2))
				{
					folderViewColorEnabledConditions = (FolderViewColorEnabledConditions)num2;
				}
				int num3;
				if (strs.Length > 5 && int.TryParse(strs[5], out num3))
				{
					dynamicColorFore = (FolderViewDynamicColor)num3;
				}
				int num4;
				if (strs.Length > 6 && int.TryParse(strs[6], out num4))
				{
					dynamicColorBack = (FolderViewDynamicColor)num4;
				}
				if (folderViewColorEnabledConditions == FolderViewColorEnabledConditions.ZeroMeansAll)
				{
					folderViewColorEnabledConditions = FolderViewColorEnabledConditions.Disabled;
					if ((folderViewColorConditions & FolderViewColorConditions.LocMask) != (FolderViewColorConditions)0)
					{
						folderViewColorEnabledConditions |= FolderViewColorEnabledConditions.Location;
					}
					if ((folderViewColorConditions & FolderViewColorConditions.TypeMask) != (FolderViewColorConditions)0)
					{
						folderViewColorEnabledConditions |= FolderViewColorEnabledConditions.Type;
					}
					if ((folderViewColorConditions & FolderViewColorConditions.ViewMask) != (FolderViewColorConditions)0)
					{
						folderViewColorEnabledConditions |= FolderViewColorEnabledConditions.View;
					}
					if ((folderViewColorConditions & FolderViewColorConditions.IndexMask) != (FolderViewColorConditions)0)
					{
						folderViewColorEnabledConditions |= FolderViewColorEnabledConditions.Index;
					}
					if ((folderViewColorConditions & FolderViewColorConditions.ParsingMask) == (FolderViewColorConditions)0)
					{
						folderViewColorConditions |= FolderViewColorConditions.FullPath;
					}
				}
				fvic = new FolderViewItemColor(key, colorFore, colorBack, folderViewColorConditions, folderViewColorEnabledConditions, dynamicColorFore, dynamicColorBack);
				return true;
			}
			return false;
		}

		public static bool IsValidColor(int color)
		{
			return ((long)color & (long)((ulong)-16777216)) == 0L;
		}

		public static int MakeColor(Color color, bool fEnabled)
		{
			return ColorTranslator.ToWin32(color) | (fEnabled ? 0 : -16777216);
		}

		public static bool Enabled { get; set; }

		public static IEnumerable<FolderViewItemColor> Items
		{
			get
			{
				return ViewColorManager.lst;
			}
		}

		public static string ConditionsToString(FolderViewColorConditions cnd, FolderViewColorEnabledConditions enableds, FolderViewDynamicColor dynamicColorFore, FolderViewDynamicColor dynamicColorBack)
		{
			string[] localizedStrings = ViewColorManager.LocalizedStrings;
			string text = "";
			if (enableds.HasFlag(FolderViewColorEnabledConditions.Type))
			{
				if (cnd.HasFlag(FolderViewColorConditions.Folder))
				{
					text = text + localizedStrings[0] + ", ";
				}
				if (cnd.HasFlag(FolderViewColorConditions.File))
				{
					text = text + localizedStrings[1] + ", ";
				}
				if (cnd.HasFlag(FolderViewColorConditions.Drive))
				{
					text = text + localizedStrings[2] + ", ";
				}
			}
			if (enableds.HasFlag(FolderViewColorEnabledConditions.View))
			{
				if (cnd.HasFlag(FolderViewColorConditions.Icon))
				{
					text = text + localizedStrings[3] + ", ";
				}
				if (cnd.HasFlag(FolderViewColorConditions.SmallIcon))
				{
					text = text + localizedStrings[4] + ", ";
				}
				if (cnd.HasFlag(FolderViewColorConditions.List))
				{
					text = text + localizedStrings[5] + ", ";
				}
				if (cnd.HasFlag(FolderViewColorConditions.Details))
				{
					text = text + localizedStrings[6] + ", ";
				}
				if (cnd.HasFlag(FolderViewColorConditions.Tile))
				{
					text = text + localizedStrings[7] + ", ";
				}
				if (cnd.HasFlag(FolderViewColorConditions.Content))
				{
					text = text + localizedStrings[8] + ", ";
				}
			}
			if (enableds.HasFlag(FolderViewColorEnabledConditions.Index))
			{
				if (cnd.HasFlag(FolderViewColorConditions.Odd))
				{
					text = text + localizedStrings[9] + ", ";
				}
				else if (cnd.HasFlag(FolderViewColorConditions.Even))
				{
					text = text + localizedStrings[10] + ", ";
				}
			}
			if (cnd.HasFlag(FolderViewColorConditions.FullPath))
			{
				text = text + localizedStrings[11] + ", ";
			}
			if (enableds.HasFlag(FolderViewColorEnabledConditions.Location))
			{
				if (cnd.HasFlag(FolderViewColorConditions.FolderWindow))
				{
					text = text + localizedStrings[13] + ", ";
				}
				if (cnd.HasFlag(FolderViewColorConditions.Desktop))
				{
					text = text + localizedStrings[14] + ", ";
				}
				if (cnd.HasFlag(FolderViewColorConditions.SubfolderMenu))
				{
					text = text + localizedStrings[15] + ", ";
				}
			}
			if (dynamicColorFore != FolderViewDynamicColor.None)
			{
				text = text + StringResources.Option.FolderView[105] + ", ";
			}
			if (dynamicColorBack != FolderViewDynamicColor.None)
			{
				text = text + StringResources.Option.FolderView[106] + ", ";
			}
			return text.TrimEnd(new char[]
			{
				' ',
				','
			});
		}

		public static string[] LocalizedStrings
		{
			get
			{
				if (ViewColorManager.stringResources == null)
				{
					ViewColorManager.stringResources = new List<string>
					{
						StringResources.LoadIndirectString("@shell32.dll,-4131", "Folder", false),
						StringResources.LoadIndirectString("@shell32.dll,-4130", "File", false),
						StringResources.LoadIndirectString("@shell32.dll,-4122", "Drive", false).Replace("%c:", "").Trim(),
						StringResources.LoadIndirectString("@shell32.dll,-31090", "Icon", false),
						StringResources.LoadIndirectString("@shell32.dll,-31139", "Small icon", false).Replace("|", ""),
						StringResources.LoadIndirectString("@shell32.dll,-31140", "List", false).Replace("|", ""),
						StringResources.LoadIndirectString("@shell32.dll,-31141", "Details", false).Replace("|", ""),
						StringResources.LoadIndirectString("@shell32.dll,-31142", "Tiles", false).Replace("|", ""),
						StringResources.LoadIndirectString("@shell32.dll,-31143", "Content", false).Replace("|", ""),
						StringResources.Option.FolderView[53],
						StringResources.Option.FolderView[54],
						StringResources.Option.FolderView[55],
						StringResources.Option.FolderView[96],
						StringResources.Option.FolderView[58],
						StringResources.Option.FolderView[59],
						StringResources.Option.FolderView[70]
					}.ToArray();
				}
				return ViewColorManager.stringResources;
			}
		}

		public static void Save(RegistryKey rkUser, IEnumerable<FolderViewItemColor> colors)
		{
			try
			{
				rkUser.DeleteSubKeyTree("FolderView\\Colors", false);
				using (RegistryKey registryKey = rkUser.CreateSubKey("FolderView\\Colors"))
				{
					if (registryKey != null)
					{
						int num = 1;
						foreach (FolderViewItemColor folderViewItemColor in colors)
						{
							registryKey.SetValue(num++.ToString(), new string[]
							{
								folderViewItemColor.Value ?? string.Empty,
								folderViewItemColor.RawForeColor.ToString(),
								folderViewItemColor.RawBackColor.ToString(),
								((int)folderViewItemColor.Conditions).ToString(),
								((int)folderViewItemColor.Enableds).ToString(),
								((int)folderViewItemColor.DynamicForeColor).ToString(),
								((int)folderViewItemColor.DynamicBackColor).ToString()
							});
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		public static void Update(string pathOld, string pathNew, bool fSave)
		{
			if (!string.IsNullOrEmpty(pathOld))
			{
				ViewColorManager.lst = ViewColorManager.lst.Where(delegate(FolderViewItemColor fvic)
				{
					if (fvic.KeywordKind == FolderViewColorKeywordKind.Path && string.Equals(fvic.Path, pathOld, StringComparison.CurrentCultureIgnoreCase))
					{
						if (string.IsNullOrEmpty(pathNew))
						{
							return false;
						}
						fvic.InitializeWithNewPath(pathNew);
					}
					return true;
				}).ToList<FolderViewItemColor>();
				if (fSave)
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
					{
						if (registryKey != null)
						{
							ViewColorManager.Save(registryKey, ViewColorManager.lst);
						}
					}
				}
			}
		}

		public static bool IsBackColorSet
		{
			get
			{
				return ViewColorManager.IsValidColor(Config.ListViewBackColor) && ViewColorManager.IsValidColor(Config.ListViewFocusedBackColor);
			}
		}

		public static bool IsForeColorSet
		{
			get
			{
				return ViewColorManager.IsValidColor(Config.ListViewForeColor) && ViewColorManager.IsValidColor(Config.ListViewFocusedForeColor);
			}
		}

		public static bool IsSortColumnColorSet
		{
			get
			{
				return ViewColorManager.IsValidColor(Config.ListViewSortColumnUserColor);
			}
		}

		public static int SetColorLuminosity(int color, double luminosity)
		{
			return new HSLColor(color)
			{
				Luminosity = 240.0 * luminosity
			}.ToColoref();
		}

		public static ColorCache AccentColorCache
		{
			get
			{
				if (ViewColorManager.accentColorCache == null)
				{
					ViewColorManager.accentColorCache = new ColorCache(-1, delegate()
					{
						using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\DWM"))
						{
							if (registryKey != null)
							{
								if (QEnvironment.IsWindows10AndLater)
								{
									return RegistryUtil.GetValueSafe<int>(registryKey, "AccentColor", 16777215);
								}
								int valueSafe = RegistryUtil.GetValueSafe<int>(registryKey, "ColorizationColor", 16777215);
								return (valueSafe & 16711680) >> 16 | (valueSafe & 65280) | (valueSafe & 255) << 16;
							}
						}
						return 16777215;
					});
				}
				return ViewColorManager.accentColorCache;
			}
		}

		public static ColorCache BackgroundColorCache
		{
			get
			{
				if (ViewColorManager.backgroundColorCache == null)
				{
					ViewColorManager.backgroundColorCache = new ColorCache(-1, delegate()
					{
						try
						{
							using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Control Panel\\Colors"))
							{
								if (registryKey != null)
								{
									string text = registryKey.GetValue("Background") as string;
									if (!string.IsNullOrEmpty(text))
									{
										string[] array = text.Split(new char[]
										{
											' '
										});
										if (array != null && array.Length == 3)
										{
											int[] array2 = new int[3];
											for (int i = 0; i < 3; i++)
											{
												int.TryParse(array[i], out array2[i]);
											}
											return (int)((byte)array2[0]) | (int)((byte)array2[1]) << 8 | (int)((byte)array2[2]) << 16;
										}
									}
								}
							}
						}
						catch
						{
						}
						return Color.White.ToColoref();
					});
				}
				return ViewColorManager.backgroundColorCache;
			}
		}

		public static Color GetCurrentDynamicColor(FolderViewDynamicColor dynamicColor, double luminosity)
		{
			if (dynamicColor == FolderViewDynamicColor.Accent)
			{
				return ColorTranslator.FromWin32(ViewColorManager.SetColorLuminosity(ViewColorManager.AccentColorCache.ColorRef, luminosity));
			}
			if (dynamicColor != FolderViewDynamicColor.Background)
			{
				throw new Exception();
			}
			return ColorTranslator.FromWin32(ViewColorManager.SetColorLuminosity(ViewColorManager.BackgroundColorCache.ColorRef, luminosity));
		}

		static List<FolderViewItemColor> lst = new List<FolderViewItemColor>();

		static string[] stringResources;

		const uint FLAG_COLORDISABLED = 4278190080U;

		const int MAXPARAMCOUNT = 32;

		static ColorCache accentColorCache;

		static ColorCache backgroundColorCache;
	}
}
