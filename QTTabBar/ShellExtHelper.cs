using System;
using System.IO;
using System.Text;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class ShellExtHelper
	{
		public static void InstallItemContextMenuHandler(bool fInstall)
		{
			try
			{
				if (fInstall)
				{
					using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Classes\\AllFilesystemObjects\\shellex\\ContextMenuHandlers\\QTTabBar"))
					{
						registryKey.SetValue(string.Empty, typeof(DynamicVerbInvocation).GUID.ToString("B"));
						goto IL_157;
					}
				}
				using (RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Software\\Classes", true))
				{
					if (registryKey2 != null)
					{
						bool flag = true;
						using (RegistryKey registryKey3 = registryKey2.OpenSubKey("AllFilesystemObjects", true))
						{
							if (registryKey3 != null)
							{
								bool flag2 = true;
								using (RegistryKey registryKey4 = registryKey3.OpenSubKey("shellex", true))
								{
									if (registryKey4 != null)
									{
										bool flag3 = true;
										using (RegistryKey registryKey5 = registryKey4.OpenSubKey("ContextMenuHandlers", true))
										{
											if (registryKey5 != null)
											{
												registryKey5.DeleteSubKeyTree("QTTabBar", false);
												flag3 = (registryKey5.GetSubKeyNames().Length != 0);
											}
										}
										if (!flag3)
										{
											registryKey4.DeleteSubKeyTree("ContextMenuHandlers", false);
										}
										flag2 = (registryKey4.GetSubKeyNames().Length != 0 || registryKey4.GetValueNames().Length != 0);
									}
								}
								if (!flag2)
								{
									registryKey3.DeleteSubKeyTree("shellex", false);
								}
								flag = (registryKey3.GetSubKeyNames().Length != 0 || registryKey3.GetValueNames().Length != 0);
							}
						}
						if (!flag)
						{
							registryKey2.DeleteSubKeyTree("AllFilesystemObjects", false);
						}
					}
				}
				IL_157:;
			}
			catch (Exception)
			{
			}
		}

		public static void InstallBackgroundContextMenuHandler(bool fInstall, bool fUnregistering = false)
		{
			try
			{
				if (fInstall)
				{
					using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Classes\\Directory\\Background\\shellex\\ContextMenuHandlers\\QTTabBar"))
					{
						registryKey.SetValue(string.Empty, typeof(DynamicVerbInvocation).GUID.ToString("B"));
						goto IL_8E;
					}
				}
				Action<RegistryKey> action = delegate(RegistryKey rkUser)
				{
					using (RegistryKey registryKey2 = rkUser.OpenSubKey("Software\\Classes", true))
					{
						if (registryKey2 != null)
						{
							RegistryUtil.DeleteSubkeyIfNoSiblings(registryKey2, "Directory\\Background\\shellex\\ContextMenuHandlers\\QTTabBar");
						}
					}
				};
				if (fUnregistering)
				{
					RegistryUtil.ForEachUsers(action, true);
				}
				else
				{
					using (RegistryKey currentUser = Registry.CurrentUser)
					{
						if (currentUser != null)
						{
							action(currentUser);
						}
					}
				}
				IL_8E:;
			}
			catch (Exception)
			{
			}
		}

		public static bool IsItemContextMenuHandlerEnabled
		{
			get
			{
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Classes\\AllFilesystemObjects\\shellex\\ContextMenuHandlers\\QTTabBar"))
				{
					if (registryKey != null)
					{
						return string.Equals(typeof(DynamicVerbInvocation).GUID.ToString("B"), registryKey.GetValue(string.Empty) as string, StringComparison.OrdinalIgnoreCase);
					}
				}
				return false;
			}
		}

		public static bool IsBackgroundContextMenuHandlerEnabled
		{
			get
			{
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Classes\\Directory\\Background\\shellex\\ContextMenuHandlers\\QTTabBar"))
				{
					if (registryKey != null)
					{
						return string.Equals(typeof(DynamicVerbInvocation).GUID.ToString("B"), registryKey.GetValue(string.Empty) as string, StringComparison.OrdinalIgnoreCase);
					}
				}
				return false;
			}
		}

		public static void InstallFolderStaticVerbs(bool fInstall)
		{
			if (fInstall && ShellExtHelper.IsInstallationSustained)
			{
				using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Classes\\Folder\\shell"))
				{
					ShellExtHelper.CreateVerbKey(registryKey, "QTTabBar.openInTab", StringResources.EnsureSafeLength(StringResources.Global._Global[1]), true, null);
					ShellExtHelper.CreateVerbKey(registryKey, "QTTabBar.openNewTab", StringResources.EnsureSafeLength(StringResources.Global._Global[3]), Config.Bool(Scts.NoCaptureDesktop), null);
					ShellExtHelper.CreateVerbKey(registryKey, "QTTabBar.openInView", StringResources.EnsureSafeLength(StringResources.Global._Global[4]), Config.Bool(Scts.NoCaptureDesktop), null);
					if (QEnvironment.IsWindows10AndLater)
					{
						ShellExtHelper.CreateVerbKey(registryKey, "opennewwindow", null, false, string.Empty);
						ShellExtHelper.CreateVerbKey(registryKey, "QTTabBar.openNewWindow", null, true, "{11dbb47c-a525-400b-9e80-a54615a090c0}");
						using (RegistryKey registryKey2 = registryKey.CreateSubKey("QTTabBar.openNewWindow"))
						{
							registryKey2.SetValue("LaunchExplorerFlags", 1);
							registryKey2.SetValue("MUIVerb", "@windows.storage.dll,-8517");
							registryKey2.SetValue("ProgrammaticAccessOnly", string.Empty);
						}
					}
					using (RegistryKey registryKey3 = registryKey.CreateSubKey("QTTabBar.separator"))
					{
						registryKey3.SetValue("CommandFlags", 8);
						return;
					}
				}
			}
			using (RegistryKey registryKey4 = Registry.CurrentUser.OpenSubKey("Software\\Classes", true))
			{
				if (registryKey4 != null)
				{
					registryKey4.DeleteSubKeyTree("Folder\\shell\\QTTabBar.openInTab", false);
					registryKey4.DeleteSubKeyTree("Folder\\shell\\QTTabBar.openNewTab", false);
					registryKey4.DeleteSubKeyTree("Folder\\shell\\QTTabBar.openInView", false);
					registryKey4.DeleteSubKeyTree("Folder\\shell\\QTTabBar.separator", false);
					registryKey4.DeleteSubKeyTree("Folder\\shell\\opennewwindow", false);
					registryKey4.DeleteSubKeyTree("Folder\\shell\\QTTabBar.openNewWindow", false);
					RegistryUtil.DeleteSubkeyIfNoSiblings(registryKey4, "Folder\\shell\\QTTabBar.openInTab");
				}
			}
		}

		public static void ActivateFolderStaticVerbs(bool fActive)
		{
			try
			{
				if (fActive && ShellExtHelper.IsInstallationSustained)
				{
					using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Classes\\Folder\\shell"))
					{
						if (registryKey == null)
						{
							throw new Exception("Failed to create subkey in the registry - CurrentUser\\Software\\Classes\\Folder\\shell");
						}
						registryKey.SetValue(string.Empty, "QTTabBar.openInTab, QTTabBar.openNewTab, QTTabBar.openInView, opennewwindow, QTTabBar.separator");
						if (QEnvironment.IsWindows10AndLater)
						{
							using (RegistryKey registryKey2 = registryKey.CreateSubKey("opennewwindow\\command"))
							{
								if (registryKey2 != null)
								{
									registryKey2.SetValue("DelegateExecute", string.Empty);
								}
							}
						}
					}
					using (RegistryKey registryKey3 = Registry.CurrentUser.CreateSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\AutoplayHandlers\\Handlers\\MSOpenFolder"))
					{
						registryKey3.SetValue("Action", "@%SystemRoot%\\system32\\shell32.dll,-17410", RegistryValueKind.ExpandString);
						registryKey3.SetValue("DefaultIcon", "%SystemRoot%\\system32\\shell32.dll,-5", RegistryValueKind.ExpandString);
						registryKey3.SetValue("InvokeProgID", "Folder");
						registryKey3.SetValue("InvokeVerb", "QTTabBar.openInTab");
						registryKey3.SetValue("Provider", "@%SystemRoot%\\system32\\shell32.dll,-17411", RegistryValueKind.ExpandString);
						goto IL_199;
					}
				}
				using (RegistryKey registryKey4 = Registry.CurrentUser.OpenSubKey("Software\\Classes\\Folder\\shell", true))
				{
					if (registryKey4 != null)
					{
						string text = registryKey4.GetValue(string.Empty) as string;
						if (text != null && (text == "QTTabBar.openInTab, QTTabBar.openNewTab, opennewwindow, QTTabBar.separator" || text == "QTTabBar.openInTab, QTTabBar.openNewTab, QTTabBar.openInView, opennewwindow, QTTabBar.separator" || text.Contains("QTTabBar")))
						{
							registryKey4.SetValue(string.Empty, string.Empty);
						}
						if (QEnvironment.IsWindows10AndLater)
						{
							using (RegistryKey registryKey5 = registryKey4.CreateSubKey("opennewwindow\\command"))
							{
								if (registryKey5 != null)
								{
									registryKey5.DeleteValue("DelegateExecute", false);
								}
							}
						}
					}
				}
				ShellExtHelper.DeleteAutoPlayHandler();
				IL_199:;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public static void DeleteAutoPlayHandler()
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\AutoplayHandlers", true))
			{
				if (registryKey != null)
				{
					bool flag = false;
					using (RegistryKey registryKey2 = registryKey.OpenSubKey("Handlers\\MSOpenFolder"))
					{
						if (registryKey2 != null && registryKey2.GetValue("InvokeVerb") as string == "QTTabBar.openInTab")
						{
							flag = true;
						}
					}
					if (flag)
					{
						registryKey.DeleteSubKeyTree("Handlers\\MSOpenFolder", false);
						bool flag2 = false;
						using (RegistryKey registryKey3 = registryKey.OpenSubKey("Handlers"))
						{
							if (registryKey3 != null)
							{
								flag2 = (registryKey3.GetSubKeyNames().Length != 0);
							}
						}
						if (!flag2)
						{
							registryKey.DeleteSubKeyTree("Handlers", false);
						}
					}
				}
			}
		}

		static bool IsInstallationSustained
		{
			get
			{
				return true;
			}
		}

		static void CreateVerbKey(RegistryKey rkShell, string verb, string userFriendlyName, bool fDisableInDesktop, string strOverwriteDelegateExecute = null)
		{
			try
			{
				using (RegistryKey registryKey = rkShell.CreateSubKey(verb))
				{
					if (userFriendlyName != null)
					{
						registryKey.SetValue(string.Empty, userFriendlyName);
					}
					registryKey.SetValue("MultiSelectModel", "Document");
					if (fDisableInDesktop)
					{
						registryKey.SetValue("OnlyInBrowserWindow", string.Empty);
					}
					else
					{
						registryKey.DeleteValue("OnlyInBrowserWindow", false);
					}
					using (RegistryKey registryKey2 = registryKey.CreateSubKey("DropTarget"))
					{
						registryKey2.SetValue("CLSID", typeof(StaticVerbInvocation).GUID.ToString("B"));
					}
					using (RegistryKey registryKey3 = registryKey.CreateSubKey("command"))
					{
						registryKey3.SetValue(string.Empty, "%SystemRoot%\\explorer.exe \"%1\"", RegistryValueKind.ExpandString);
						if (strOverwriteDelegateExecute != null)
						{
							registryKey3.SetValue("DelegateExecute", strOverwriteDelegateExecute);
						}
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public static void SaveStringResources()
		{
			using (RegistryKey registryKey = RegistryUtil.CreateUserRoot("Volatile\\ShellExt"))
			{
				registryKey.SetValue("DynamicVerbs", string.Join(";", StringResources.Global.ShellContextMenu));
				registryKey.SetValue("Dialogs", string.Join(";", StringResources.Dialogs.CopyMove));
			}
		}

		public static string[] LoadStringResources(bool fMenuText = true)
		{
			string[] array = fMenuText ? Resources_String.ShellContextMenu.Split(new char[]
			{
				';'
			}) : Resources_String.DialogCopyMove.Split(new char[]
			{
				';'
			});
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\ShellExt", false, false))
			{
				if (registryKey != null)
				{
					string text = registryKey.GetValue(fMenuText ? "DynamicVerbs" : "Dialogs") as string;
					if (!string.IsNullOrEmpty(text))
					{
						return Config.EnsureArrayLength<string>(text.Split(new char[]
						{
							';'
						}), array, true);
					}
				}
			}
			return array;
		}

		public static VerbSource MakeSourceFromClassName(IntPtr hwndSite)
		{
			string className = PInvoke.GetClassName(hwndSite);
			if (!(className == "ShellTabWindowClass"))
			{
				if (!(className == "ExplorerBrowserControl"))
				{
					if (className == "Progman")
					{
						return VerbSource.Desktop;
					}
					if (className == "SysTreeView32")
					{
						return VerbSource.Tree;
					}
					if (className == "#32769")
					{
						return VerbSource.StartMenu;
					}
				}
				else if (PInvoke.GetWindowText(PInvoke.GetWindowLongPtr(hwndSite, GWL.HWNDPARENT)) == "QTTabExplorerBrowserContainer")
				{
					return VerbSource.ExtraView;
				}
				return VerbSource.NA;
			}
			return VerbSource.DefaultView;
		}

		public static void BroadCastShellFileOpened()
		{
		}

		public static void InitializeStringResource()
		{
			if (!StringResources.Initialized)
			{
				StringResources.Initialize();
			}
		}

		public static void InstallDesktopToolEnabler()
		{
			try
			{
				string text = Environment.GetFolderPath(Environment.SpecialFolder.Startup) + "\\QTTabBar Desktop Extension StartUp.QTTabGroup";
				if (!File.Exists(text))
				{
					using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.Read))
					{
						using (StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8))
						{
							streamWriter.WriteLine("**QTTabBar Desktop Extension StartUp**");
							streamWriter.WriteLine();
							streamWriter.Write("This file is for loading dlls at Shell start up, required to extend Desktop.");
						}
					}
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
					{
						registryKey.SetValue("DesktopToolEnabler", text);
					}
				}
			}
			catch
			{
			}
		}

		const string KEY_CMHANDLER_ITEM = "Software\\Classes\\AllFilesystemObjects\\shellex\\ContextMenuHandlers\\QTTabBar";

		const string KEY_CMHANDLER_BACKGROUND = "Software\\Classes\\Directory\\Background\\shellex\\ContextMenuHandlers\\QTTabBar";
	}
}
