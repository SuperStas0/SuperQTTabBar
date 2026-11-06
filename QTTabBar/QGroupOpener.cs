using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("D2BF470E-ED1C-487F-A444-2BD8835EB6CE")]
	public sealed class QGroupOpener : _IDropTarget, IPersistFile, IExtractIcon, IQueryInfo, IObjectWithSite
	{
		public QGroupOpener()
		{
			try
			{
				string a = string.Empty;
				using (Process currentProcess = Process.GetCurrentProcess())
				{
					a = currentProcess.ProcessName;
				}
				if (QGroupOpener.fExplorer = string.Equals(a, "explorer", StringComparison.OrdinalIgnoreCase))
				{
					Initializer.DoIt();
				}
			}
			catch
			{
			}
		}

		static bool IsExtensionStartUp(string line)
		{
			return QGroupOpener.fExplorer && string.Equals(line, "**QTTabBar Desktop Extension StartUp**");
		}

		internal static void OpenGroupFiles(IList<string> groupFilePaths, IntPtr hwndOwner, TargetView targetView = TargetView.None, BarCommandOptions opt = (BarCommandOptions)0)
		{
			List<string> list = QGroupOpener.ReadGroupFiles(groupFilePaths.ToArray<string>(), false, hwndOwner);
			IntPtr intPtr;
			if (list.Count > 0 && ((!opt.HasFlag(BarCommandOptions.IgnoreModKeys) && Control.ModifierKeys == Keys.Control) || opt.HasFlag(BarCommandOptions.Window) || !ExplorerOpener.Delegate(list, Point.Empty, out intPtr, targetView, opt)))
			{
				ExplorerOpener.Perform(list, TargetView.None, 0, 0);
			}
		}

		internal static List<string> ReadGroupFiles(string[] groupFilePaths, bool fSilent, IntPtr hwndOwner)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			foreach (string text in groupFilePaths)
			{
				try
				{
					if (string.Equals(PathString.GetExtension(text), ".QTTabGroup", StringComparison.OrdinalIgnoreCase))
					{
						using (FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.Read))
						{
							using (StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8))
							{
								int num = 0;
								string text2;
								while ((text2 = streamReader.ReadLine()) != null)
								{
									if (QGroupOpener.IsExtensionStartUp(text2))
									{
										return new List<string>();
									}
									if (text2.Length > 0 && text2.Length <= 128)
									{
										num++;
										list.Add(text2);
									}
								}
								if (!fSilent && num == 0)
								{
									list2.Add(text);
								}
							}
						}
					}
				}
				catch
				{
				}
			}
			if (QGroupOpener.fExplorer && list2.Count > 0)
			{
				string text3 = string.Empty;
				foreach (string path in list2)
				{
					text3 = text3 + "\t" + PathString.GetFileName(path) + "\n";
				}
				ShellExtHelper.InitializeStringResource();
				ErrorDialog.Show(ErrorKind.EmptyGroupFile, hwndOwner, StringResources.Dialogs.Error[7] + "\n\n" + text3, "QTTabBar", null);
			}
			return list;
		}

		internal static void DrawIconOverlay(ref IntPtr hicon, int nIconSize)
		{
			ICONINFO iconinfo;
			if (hicon != IntPtr.Zero && PInvoke.GetIconInfo(hicon, out iconinfo))
			{
				if (iconinfo.hbmColor != IntPtr.Zero)
				{
					IntPtr intPtr = PInvoke.CreateCompatibleDC(IntPtr.Zero);
					IntPtr hgdiobj = PInvoke.SelectObject(intPtr, iconinfo.hbmColor);
					using (ResourceCache<BmpCacheKey, Bitmap> resourceCache = new ResourceCache<BmpCacheKey, Bitmap>(new Func<BmpCacheKey, Bitmap>(KeyResourceConverters.ToBitmap), true))
					{
						using (Graphics graphics = Graphics.FromHdc(intPtr))
						{
							if (nIconSize >= 10)
							{
								if (nIconSize <= 32)
								{
									graphics.DrawImage(resourceCache[BmpCacheKey.Qtg10], 0, nIconSize - 10, 10, 10);
								}
								else if (nIconSize <= 72)
								{
									graphics.DrawImage(resourceCache[BmpCacheKey.Qtg16], 0, nIconSize - 16, 16, 16);
								}
								else
								{
									graphics.DrawImage(resourceCache[BmpCacheKey.Qtg64], 0, nIconSize * 3 / 4, nIconSize / 4, nIconSize / 4);
								}
							}
						}
						if (iconinfo.hbmMask != IntPtr.Zero)
						{
							PInvoke.SelectObject(intPtr, iconinfo.hbmMask);
							using (Graphics graphics2 = Graphics.FromHdc(intPtr))
							{
								if (nIconSize >= 10)
								{
									if (nIconSize <= 32)
									{
										graphics2.DrawImage(resourceCache[BmpCacheKey.Qtg10], 0, nIconSize - 10, 10, 10);
									}
									else if (nIconSize <= 72)
									{
										graphics2.DrawImage(resourceCache[BmpCacheKey.Qtg16], 0, nIconSize - 16, 16, 16);
									}
									else
									{
										graphics2.DrawImage(resourceCache[BmpCacheKey.Qtg64], 0, nIconSize * 3 / 4, nIconSize / 4, nIconSize / 4);
									}
								}
							}
						}
					}
					PInvoke.SelectObject(intPtr, hgdiobj);
					PInvoke.DeleteDC(intPtr);
					PInvoke.DestroyIcon(hicon);
					hicon = PInvoke.CreateIconIndirect(ref iconinfo);
				}
				PInvoke.DeleteObject(iconinfo.hbmColor);
				PInvoke.DeleteObject(iconinfo.hbmMask);
			}
		}

		static bool TryGetGroupFirstIDL(string key, out byte[] idl)
		{
			idl = null;
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar\\Groups\\" + key))
			{
				if (registryKey != null)
				{
					idl = (registryKey.GetValue("0") as byte[]);
					if (idl != null && idl.Length > 1)
					{
						return true;
					}
				}
			}
			return false;
		}

		static bool TryGetGroupItemInfo(string key, out GroupItemInfo gi)
		{
			gi = null;
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar\\Groups\\" + key))
			{
				if (registryKey != null)
				{
					gi = GroupItemInfo.FromRegistryKey(registryKey, key);
					if (gi.Items.Count > 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		internal static void CreateGroupFile(string groupName, IWin32Window window)
		{
			if (!string.IsNullOrEmpty(groupName))
			{
				using (System.Windows.Forms.SaveFileDialog saveFileDialog = new System.Windows.Forms.SaveFileDialog())
				{
					saveFileDialog.Filter = StringResources.Global.GroupOpener[0] + " (*.QTTabGroup)|*.QTTabGroup";
					saveFileDialog.Title = StringResources.Global.GroupOpener[3] + " - " + groupName;
					saveFileDialog.FileName = PathString.SanitizePathString(groupName) + ".QTTabGroup";
					saveFileDialog.OverwritePrompt = false;
					saveFileDialog.FileOk += QGroupOpener.sfd_FileOk;
					if (DialogResult.OK == saveFileDialog.ShowDialog(window))
					{
						try
						{
							bool flag = saveFileDialog.Tag != null && saveFileDialog.Tag is bool && (bool)saveFileDialog.Tag;
							if (!flag || !QGroupOpener.ReadGroupFiles(new string[]
							{
								saveFileDialog.FileName
							}, true, IntPtr.Zero).Contains(groupName))
							{
								using (FileStream fileStream = new FileStream(saveFileDialog.FileName, flag ? FileMode.Append : FileMode.Create, FileAccess.Write, FileShare.Read))
								{
									using (StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8))
									{
										streamWriter.WriteLine(groupName);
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
		}

		static void sfd_FileOk(object sender, CancelEventArgs e)
		{
			System.Windows.Forms.SaveFileDialog saveFileDialog = (System.Windows.Forms.SaveFileDialog)sender;
			string fileName = saveFileDialog.FileName;
			if (File.Exists(fileName))
			{
				DialogResult dialogResult = MessageBox.Show(string.Format(StringResources.Dialogs.Group[9], PathString.GetFileName(fileName)), saveFileDialog.Title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
				saveFileDialog.Tag = (dialogResult == DialogResult.Yes);
				e.Cancel = (dialogResult == DialogResult.Cancel);
			}
		}

		internal static void InitializeUser()
		{
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar\\Volatile\\GroupOpener"))
			{
				if (registryKey != null)
				{
					registryKey.SetValue(string.Empty, StringResources.EnsureSafeLength(StringResources.Global.GroupOpener[0]));
					registryKey.SetValue("localized1", StringResources.EnsureSafeLength(StringResources.Global.GroupOpener[1]));
					registryKey.SetValue("localized2", StringResources.EnsureSafeLength(StringResources.Global.GroupOpener[2]));
				}
			}
		}

		static string[] readLocalizedStrings()
		{
			string[] array = new string[]
			{
				QGroupOpener.resStrs[0],
				QGroupOpener.resStrs[1],
				QGroupOpener.resStrs[2]
			};
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar\\Volatile\\GroupOpener"))
			{
				if (registryKey != null)
				{
					array[0] = RegistryUtil.GetValueSafe<string>(registryKey, string.Empty, QGroupOpener.resStrs[0]);
					array[1] = RegistryUtil.GetValueSafe<string>(registryKey, "localized1", QGroupOpener.resStrs[1]);
					array[2] = RegistryUtil.GetValueSafe<string>(registryKey, "localized2", QGroupOpener.resStrs[2]);
				}
			}
			return array;
		}

		static string makeInfoTipStr(IEnumerable<string> groupNames, bool fAllowSlow)
		{
			string text = string.Empty;
			foreach (string text2 in groupNames)
			{
				text = text + "        " + text2 + "\r\n";
				GroupItemInfo groupItemInfo;
				if (fAllowSlow && QGroupOpener.TryGetGroupItemInfo(text2, out groupItemInfo) && groupItemInfo.Items != null)
				{
					foreach (byte[] idl in groupItemInfo.Items)
					{
						using (ShellItem shellItem = new ShellItem(idl, false))
						{
							text = text + "                " + shellItem.DisplayName + "\r\n";
						}
					}
				}
			}
			string[] array = QGroupOpener.readLocalizedStrings();
			return string.Concat(new string[]
			{
				array[0],
				"\r\n",
				array[1],
				"\r\n",
				text.TrimEnd(new char[]
				{
					'\r',
					'\n'
				})
			});
		}

		static string makeInfoTipStrSingleLine(IList<string> groupNames)
		{
			string text = string.Empty;
			if (groupNames.Count > 0)
			{
				foreach (string str in groupNames)
				{
					text = text + str + ", ";
				}
				text = text.TrimEnd(new char[]
				{
					',',
					' '
				});
			}
			else
			{
				text = QGroupOpener.readLocalizedStrings()[2];
			}
			return text;
		}

		internal static bool IsGroupFile(string path)
		{
			return !string.IsNullOrEmpty(path) && string.Equals(PathString.GetExtension(path), ".QTTabGroup", StringComparison.OrdinalIgnoreCase);
		}

		internal static bool ExpandsToRoot
		{
			get
			{
				return Config.Get(Scts.GroupFileEnabled) == 3;
			}
		}

		VerbSource Source { get; set; }

		internal static void RepairAssoc()
		{
			bool flag = false;
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\FileExts\\", true))
			{
				if (registryKey != null)
				{
					using (RegistryKey registryKey2 = registryKey.OpenSubKey(".QTTabGroup", true))
					{
						if (registryKey2 != null)
						{
							flag = true;
							foreach (string subkey in registryKey2.GetSubKeyNames())
							{
								registryKey2.DeleteSubKey(subkey);
							}
						}
					}
					registryKey.DeleteSubKeyTree(".QTTabGroup", false);
				}
			}
			if (flag)
			{
				PInvoke.SHChangeNotify(SHCNE.ASSOCCHANGED, 0, IntPtr.Zero, IntPtr.Zero);
			}
		}

		public int SetSite(object pUnkSite)
		{
			try
			{
				if (this.site != null && pUnkSite == null)
				{
					QMarshal.ReleaseComObject(this.site);
					this.site = null;
				}
				else
				{
					this.site = pUnkSite;
					IOleWindow oleWindow = this.site as IOleWindow;
					if (oleWindow != null)
					{
						oleWindow.GetWindow(out this.hwndSite);
						if (this.hwndSite != IntPtr.Zero)
						{
							this.Source = ShellExtHelper.MakeSourceFromClassName(this.hwndSite);
							if (this.Source != VerbSource.NA)
							{
								using (Process currentProcess = Process.GetCurrentProcess())
								{
									if (!string.Equals(currentProcess.MainModule.FileName, QEnvironment.ExplorerPath, StringComparison.OrdinalIgnoreCase))
									{
										this.Source = VerbSource.NA;
									}
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return 0;
		}

		public int GetSite(Guid riid, out IntPtr ppvSite)
		{
			if (this.site != null)
			{
				ppvSite = Marshal.GetIUnknownForObject(this.site);
				return 0;
			}
			ppvSite = IntPtr.Zero;
			return -2147467259;
		}

		public int OleDragEnter(System.Runtime.InteropServices.ComTypes.IDataObject pDataObj, int grfKeyState, POINT pt, ref DragDropEffects pdwEffect)
		{
			if (!string.IsNullOrEmpty(this.pathCurrent))
			{
				pdwEffect = DragDropEffects.None;
			}
			return 0;
		}

		public int OleDragOver(int grfKeyState, POINT pt, ref DragDropEffects pdwEffect)
		{
			return 0;
		}

		public int OleDragLeave()
		{
			return 0;
		}

		public int OleDrop(System.Runtime.InteropServices.ComTypes.IDataObject pDataObj, int grfKeyState, POINT pt, ref DragDropEffects pdwEffect)
		{
			try
			{
				List<IntPtr> list = pDataObj.ExtractToPidl();
				if (list != null && list.Count > 0)
				{
					try
					{
						IShellFolder shellFolder = null;
						try
						{
							if (PInvoke.SHGetDesktopFolder(out shellFolder) == 0)
							{
								List<string> list2 = new List<string>();
								foreach (IntPtr pidl in list)
								{
									string displayName = ShellMethods.GetDisplayName(shellFolder, pidl, false);
									if (displayName.Length > 0)
									{
										list2.Add(displayName);
									}
								}
								TargetView targetView = TargetView.Default;
								BarCommandOptions opt = (BarCommandOptions)0;
								if (this.Source == VerbSource.Desktop)
								{
									Config.Initialize(false);
									if (Config.Bool(Scts.CaptureWindow))
									{
										int num = Config.Get(Scts.CapturingView);
										if (num != 0)
										{
											targetView = ((num == 1) ? TargetView.Second : TargetView.Third);
										}
									}
								}
								else if (this.Source == VerbSource.ExtraView)
								{
									targetView = (TargetView)((int)PInvoke.SendMessage(this.hwndSite, RegisteredMessage.AreYouExtraView, 0, 0));
									opt = BarCommandOptions.Async;
								}
								QGroupOpener.OpenGroupFiles(list2, IntPtr.Zero, targetView, opt);
							}
						}
						finally
						{
							if (shellFolder != null)
							{
								Marshal.ReleaseComObject(shellFolder);
							}
						}
					}
					finally
					{
						list.FreePidls();
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				QMarshal.FinalReleaseComObject(pDataObj);
			}
			return 0;
		}

		public void GetClassID(out Guid pClassID)
		{
			pClassID = typeof(QGroupOpener).GUID;
		}

		public void GetCurFile(out string ppszFileName)
		{
			ppszFileName = this.pathCurrent;
		}

		public int IsDirty()
		{
			return 1;
		}

		public void Load(string pszFileName, int dwMode)
		{
			this.pathCurrent = pszFileName;
		}

		public void Save(string pszFileName, bool fRemember)
		{
		}

		public void SaveCompleted(string pszFileName)
		{
		}

		public int GetIconLocation(int uFlags, StringBuilder pszIconFile, int cchMax, out int piIndex, out int pwFlags)
		{
			piIndex = 0;
			pwFlags = 24;
			return 0;
		}

		public int Extract(string pszFile, int nIconIndex, out IntPtr phiconLarge, out IntPtr phiconSmall, uint nIconSize)
		{
			try
			{
				if (!string.IsNullOrEmpty(this.pathCurrent))
				{
					List<string> list = QGroupOpener.ReadGroupFiles(new string[]
					{
						this.pathCurrent
					}, true, IntPtr.Zero);
					byte[] idl;
					if (list.Count > 0 && QGroupOpener.TryGetGroupFirstIDL(list[0], out idl))
					{
						using (ShellItem shellItem = new ShellItem(idl, true))
						{
							if (shellItem.Available)
							{
								IShellFolder shellFolder = null;
								IExtractIcon extractIcon = null;
								try
								{
									IntPtr obj;
									if (ShellMethods.TryBindToParent(shellItem, out shellFolder, out obj))
									{
										uint num = 0U;
										object obj2;
										if (shellFolder.GetUIObjectOf(IntPtr.Zero, 1, obj.AsArray<IntPtr>(), COMGUIDS.IID_IExtractIcon, ref num, out obj2) == 0)
										{
											extractIcon = (obj2 as IExtractIcon);
											if (extractIcon != null)
											{
												StringBuilder stringBuilder = new StringBuilder(260);
												int nIconIndex2;
												int num2;
												extractIcon.GetIconLocation(2, stringBuilder, stringBuilder.Capacity, out nIconIndex2, out num2);
												int num3 = extractIcon.Extract(stringBuilder.ToString(), nIconIndex2, out phiconLarge, out phiconSmall, nIconSize);
												if (MCR.SUCCEEDED(num3))
												{
													QGroupOpener.DrawIconOverlay(ref phiconLarge, (int)(nIconSize & 65535U));
													QGroupOpener.DrawIconOverlay(ref phiconSmall, (int)(nIconSize >> 16 & 65535U));
												}
												return num3;
											}
										}
									}
								}
								finally
								{
									if (shellFolder != null)
									{
										Marshal.ReleaseComObject(shellFolder);
									}
									if (extractIcon != null && Marshal.IsComObject(extractIcon))
									{
										Marshal.ReleaseComObject(extractIcon);
									}
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			phiconLarge = (phiconSmall = IntPtr.Zero);
			return -2147467259;
		}

		public int GetInfoTip(int dwFlags, out string ppwszTip)
		{
			ppwszTip = null;
			try
			{
				if (string.IsNullOrEmpty(this.pathCurrent))
				{
					return -2147467259;
				}
				if ((dwFlags & 1) == 1)
				{
					ppwszTip = PathString.GetFileName(this.pathCurrent);
					return 0;
				}
				List<string> list = QGroupOpener.ReadGroupFiles(new string[]
				{
					this.pathCurrent
				}, true, IntPtr.Zero);
				if ((dwFlags & 16) == 16)
				{
					ppwszTip = QGroupOpener.makeInfoTipStrSingleLine(list);
					return 0;
				}
				if (list.Count > 0)
				{
					bool fAllowSlow = Control.ModifierKeys == Keys.Shift;
					ppwszTip = QGroupOpener.makeInfoTipStr(list, fAllowSlow);
				}
				else
				{
					string[] array = QGroupOpener.readLocalizedStrings();
					ppwszTip = array[0] + "\r\n" + array[2];
				}
			}
			catch (Exception)
			{
			}
			return 0;
		}

		public int GetInfoFlags(out int pdwFlags)
		{
			pdwFlags = 0;
			return -2147467263;
		}

		[ComRegisterFunction]
		static void Register(Type t)
		{
			string text = t.GUID.ToString("B");
			using (RegistryKey registryKey = Registry.ClassesRoot.CreateSubKey("CLSID\\" + text))
			{
				registryKey.SetValue(null, "QGroupOpener");
				registryKey.SetValue("HelpText", "QGroupOpener");
			}
			using (RegistryKey registryKey2 = Registry.ClassesRoot.CreateSubKey(".QTTabGroup"))
			{
				if (registryKey2 != null)
				{
					registryKey2.SetValue(string.Empty, "QTTabBarLib.QGroupOpener");
					registryKey2.SetValue("PerceivedType", "text");
				}
			}
			using (RegistryKey registryKey3 = Registry.ClassesRoot.CreateSubKey("QTTabBarLib.QGroupOpener"))
			{
				registryKey3.SetValue(string.Empty, QGroupOpener.resStrs[0]);
				registryKey3.SetValue("NeverShowExt", string.Empty);
				registryKey3.SetValue("NoOpen", string.Empty);
				registryKey3.SetValue("TileInfo", "prop:System.ItemType;System.DateModified");
				registryKey3.SetValue("EditFlags", "0x00100009");
				using (RegistryKey registryKey4 = registryKey3.CreateSubKey("shell\\open\\DropTarget"))
				{
					registryKey4.SetValue("CLSID", text);
				}
				using (RegistryKey registryKey5 = registryKey3.CreateSubKey("shellex"))
				{
					using (RegistryKey registryKey6 = registryKey5.CreateSubKey("IconHandler"))
					{
						registryKey6.SetValue(string.Empty, text);
					}
					using (RegistryKey registryKey7 = registryKey5.CreateSubKey("{00021500-0000-0000-C000-000000000046}"))
					{
						registryKey7.SetValue(string.Empty, text);
					}
					using (RegistryKey registryKey8 = registryKey5.CreateSubKey("DropHandler"))
					{
						registryKey8.SetValue(string.Empty, text);
					}
				}
			}
		}

		[ComUnregisterFunction]
		static void Unregister(Type t)
		{
			string subkey = t.GUID.ToString("B");
			try
			{
				using (RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey("CLSID", true))
				{
					registryKey.DeleteSubKeyTree(subkey, false);
				}
			}
			catch
			{
			}
			try
			{
				Registry.ClassesRoot.DeleteSubKeyTree(".QTTabGroup", false);
			}
			catch
			{
			}
			try
			{
				Registry.ClassesRoot.DeleteSubKeyTree("QTTabBarLib.QGroupOpener", false);
			}
			catch
			{
			}
			try
			{
				RegistryUtil.ForEachUsers(delegate(RegistryKey rk)
				{
					string valueSafe = RegistryUtil.GetValueSafe<string>(rk, "DesktopToolEnabler", null);
					if (!string.IsNullOrEmpty(valueSafe))
					{
						File.Delete(valueSafe);
					}
				}, true);
			}
			catch
			{
			}
		}

		public const string EXT_QTG = ".QTTabGroup";

		const string PRODUCTNAME = "QTTabBar";

		internal const string STARTUP_DESKTOPEXTENSION = "**QTTabBar Desktop Extension StartUp**";

		static bool fExplorer = true;

		string pathCurrent;

		static string[] resStrs = Resources_String.GroupOpener.Split(new char[]
		{
			';'
		});

		object site;

		IntPtr hwndSite;
	}
}
