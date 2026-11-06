using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class AppLauncher
	{
		public static int Execute(MenuItemArguments mia, IntPtr hwnd)
		{
			ResolveOption resolveOption = ResolveOption.UI;
			if (mia == null || string.IsNullOrEmpty(mia.Path) || string.Equals(mia.Path, "separator", StringComparison.OrdinalIgnoreCase))
			{
				return -1;
			}
			string path = mia.Path;
			string argument = mia.Argument;
			string text = mia.WorkingDirectory;
			string text2 = text;
			if (PathString.IsNamespace(path))
			{
				using (ShellItem shellItem = new ShellItem(path))
				{
					if (shellItem.Available)
					{
						SHELLEXECUTEINFO structure = default(SHELLEXECUTEINFO);
						structure.cbSize = Marshal.SizeOf<SHELLEXECUTEINFO>(structure);
						structure.nShow = mia.WindowStyle;
						structure.fMask = SEEMASK.IDLIST;
						structure.lpIDList = shellItem;
						structure.hwnd = hwnd;
						PInvoke.ShellExecuteEx(ref structure);
					}
					return -1;
				}
			}
			if (!string.Equals(PathString.GetExtension(path), ".QTTabGroup", StringComparison.OrdinalIgnoreCase))
			{
				string path2 = PathString.ExpandEnvironmentVariables(path);
				if (Path.IsPathRooted(path2))
				{
					using (ShellItem shellItem2 = new ShellItem(path2, hwnd, resolveOption, Config.ResolverLongTimeout))
					{
						if (!shellItem2.Available)
						{
							if (resolveOption != ResolveOption.Silent)
							{
								ErrorDialog.Show(ErrorKind.FileNotFound, hwnd, "'" + path + "'", "QTTabBar", path);
							}
							return -1;
						}
						if (shellItem2.IsDeadLink(hwnd, resolveOption))
						{
							if (resolveOption != ResolveOption.Silent)
							{
								ErrorDialog.Show(ErrorKind.DeadLink, hwnd, "'" + path + "'", "QTTabBar", shellItem2.TargetPath);
							}
							return -1;
						}
					}
				}
				SHELLEXECUTEINFO shellexecuteinfo = default(SHELLEXECUTEINFO);
				shellexecuteinfo.cbSize = Marshal.SizeOf<SHELLEXECUTEINFO>(shellexecuteinfo);
				shellexecuteinfo.nShow = mia.WindowStyle;
				shellexecuteinfo.fMask = AppLauncher.makeSEEMASKFromMia(mia);
				shellexecuteinfo.hwnd = hwnd;
				try
				{
					shellexecuteinfo.lpFile = Marshal.StringToCoTaskMemUni(path);
					if (!string.IsNullOrEmpty(argument))
					{
						shellexecuteinfo.lpParameters = Marshal.StringToCoTaskMemUni(argument);
					}
					if (!string.IsNullOrEmpty(text))
					{
						text = text.Trim(new char[]
						{
							'"',
							'\''
						});
						shellexecuteinfo.lpDirectory = Marshal.StringToCoTaskMemUni(text);
					}
					else
					{
						text = PathString.MakeDefaultWorkingDirectoryStr(path);
						if (text.Length > 0)
						{
							shellexecuteinfo.lpDirectory = Marshal.StringToCoTaskMemUni(text);
						}
					}
					if (PInvoke.ShellExecuteEx(ref shellexecuteinfo))
					{
						if (!mia.Scripting && Config.Get(Scts.SaveRecentFile) > 0 && !AppLauncher.IsExcludedExtension(PathString.GetExtension(path)))
						{
							if (mia.Genre == MenuGenre.RecentFile || mia.Genre == MenuGenre.VersatileBar)
							{
								RecentFileManager.Add(new string[][]
								{
									AppLauncher.TrimPathAndArgsArray(new string[]
									{
										path,
										argument,
										text2,
										mia.MenuTitle,
										DateTime.Now.Ticks.ToString()
									})
								});
							}
							else if (mia.Genre == MenuGenre.Application && Config.Get(Scts.SaveRecentFileFromAppLauncher) > 0)
							{
								string[] array;
								if (Config.Get(Scts.SaveRecentFileFromAppLauncher) == 2)
								{
									array = AppLauncher.TrimPathAndArgsArray(new string[]
									{
										path,
										argument,
										text2,
										mia.MenuTitle,
										DateTime.Now.Ticks.ToString()
									});
								}
								else if (AppLauncher.IsTokened(mia))
								{
									array = new string[]
									{
										path,
										string.Empty,
										string.Empty,
										mia.MenuTitle.Ensure(),
										DateTime.Now.Ticks.ToString()
									};
								}
								else
								{
									array = AppLauncher.TrimPathAndArgsArray(new string[]
									{
										path,
										argument,
										text2,
										mia.MenuTitle,
										DateTime.Now.Ticks.ToString()
									});
								}
								RecentFileManager.Add(new string[][]
								{
									array
								});
							}
						}
						if (!mia.WaitOnReturn)
						{
							return 0;
						}
						if ((int)shellexecuteinfo.hInstApp > 32)
						{
							if (shellexecuteinfo.hProcess != IntPtr.Zero)
							{
								PInvoke.WaitForSingleObject(shellexecuteinfo.hProcess, -1);
								PInvoke.CloseHandle(shellexecuteinfo.hProcess);
							}
							return 0;
						}
						return (int)shellexecuteinfo.hInstApp;
					}
				}
				finally
				{
					if (shellexecuteinfo.lpFile != IntPtr.Zero)
					{
						Marshal.FreeCoTaskMem(shellexecuteinfo.lpFile);
					}
					if (shellexecuteinfo.lpParameters != IntPtr.Zero)
					{
						Marshal.FreeCoTaskMem(shellexecuteinfo.lpParameters);
					}
					if (shellexecuteinfo.lpDirectory != IntPtr.Zero)
					{
						Marshal.FreeCoTaskMem(shellexecuteinfo.lpDirectory);
					}
				}
				return -1;
			}
			QGroupOpener.OpenGroupFiles(new List<string>
			{
				path
			}, hwnd, TargetView.None, (BarCommandOptions)0);
			return -1;
		}

		public static int Execute(MenuItemArguments mia, IntPtr hwnd, TokenReplacer tokenReplacer)
		{
			int result;
			try
			{
				tokenReplacer.Process(mia);
				result = AppLauncher.Execute(mia, hwnd);
			}
			finally
			{
				mia.RestoreOriginalArgs();
			}
			return result;
		}

		public static void Execute(string launcherName, IntPtr hwnd, TokenReplacer tokenReplacer)
		{
			string[] array = LauncherManager.Get(launcherName);
			if (array != null)
			{
				AppLauncher.Execute(new MenuItemArguments(array[0], array[1], array[2], 0, MenuGenre.Application), hwnd, tokenReplacer);
			}
		}

		public static bool Execute(ShellItem shellItem, IntPtr hwnd, string arg, string work, string verb, SHOWWINDOW nShow = SHOWWINDOW.SHOWNORMAL)
		{
			MenuItemArguments menuItemArguments = new MenuItemArguments(null, arg, work, 0, MenuGenre.None);
			SHELLEXECUTEINFO shellexecuteinfo = default(SHELLEXECUTEINFO);
			shellexecuteinfo.cbSize = Marshal.SizeOf<SHELLEXECUTEINFO>(shellexecuteinfo);
			shellexecuteinfo.nShow = nShow;
			shellexecuteinfo.fMask = (SEEMASK.IDLIST | SEEMASK.NOASYNC | SEEMASK.FLAG_NO_UI);
			shellexecuteinfo.lpIDList = shellItem;
			shellexecuteinfo.hwnd = hwnd;
			if (!string.IsNullOrEmpty(verb))
			{
				shellexecuteinfo.lpVerb = Marshal.StringToCoTaskMemUni(verb);
			}
			if (!string.IsNullOrEmpty(menuItemArguments.Argument))
			{
				shellexecuteinfo.lpParameters = Marshal.StringToCoTaskMemUni(menuItemArguments.Argument);
			}
			if (!string.IsNullOrEmpty(menuItemArguments.WorkingDirectory))
			{
				shellexecuteinfo.lpDirectory = Marshal.StringToCoTaskMemUni(menuItemArguments.WorkingDirectory);
			}
			bool result;
			try
			{
				result = PInvoke.ShellExecuteEx(ref shellexecuteinfo);
			}
			finally
			{
				if (shellexecuteinfo.lpVerb != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(shellexecuteinfo.lpVerb);
				}
				if (shellexecuteinfo.lpParameters != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(shellexecuteinfo.lpParameters);
				}
				if (shellexecuteinfo.lpDirectory != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(shellexecuteinfo.lpDirectory);
				}
			}
			return result;
		}

		public static bool IsTokened(MenuItemArguments mia)
		{
			return (!string.IsNullOrEmpty(mia.OriginalWorkingDirectory) && RegexLib.ApplicationLauncherTokens.IsMatch(mia.OriginalWorkingDirectory)) || (!string.IsNullOrEmpty(mia.OriginalArgument) && RegexLib.ApplicationLauncherTokens.IsMatch(mia.OriginalArgument));
		}

		static string[] TrimPathAndArgsArray(string[] pathAndArgs)
		{
			List<string> list = new List<string>();
			bool flag = false;
			for (int i = pathAndArgs.Length - 1; i >= 0; i--)
			{
				if (string.IsNullOrEmpty(pathAndArgs[i]))
				{
					if (flag)
					{
						list.Add(string.Empty);
					}
				}
				else
				{
					flag = true;
					list.Add(pathAndArgs[i].Ensure());
				}
			}
			list.Reverse();
			return list.ToArray();
		}

		static bool IsExcludedExtension(string ext)
		{
			return string.Equals(".QTTabGroup", ext, StringComparison.OrdinalIgnoreCase);
		}

		static SEEMASK makeSEEMASKFromMia(MenuItemArguments mia)
		{
			SEEMASK seemask = SEEMASK.DOENVSUBST | SEEMASK.FLAG_LOG_USAGE;
			if (mia.WaitOnReturn)
			{
				seemask |= SEEMASK.NOCLOSEPROCESS;
			}
			else if (mia.Scripting)
			{
				seemask |= SEEMASK.NOASYNC;
			}
			else
			{
				seemask |= SEEMASK.ASYNCOK;
			}
			return seemask;
		}

		public static void ExecuteDistributionTools(int mode)
		{
			string text = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\\QTTabBar\\Distributor\\distributor.exe";
			if (File.Exists(text))
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(text);
				if (mode != 0)
				{
					processStartInfo.Arguments = ((mode == 1) ? "/l" : "/i");
				}
				Process.Start(processStartInfo);
			}
		}

		public static void ExecuteDirectoryAnalyzer(string pathDirectory)
		{
			string directoryAnalyzerPath = QEnvironment.DirectoryAnalyzerPath;
			if (File.Exists(directoryAnalyzerPath))
			{
				Process.Start(new ProcessStartInfo(directoryAnalyzerPath)
				{
					Arguments = PathString.QuoteArgument(pathDirectory)
				});
			}
		}

		public static void ExecuteAttributeEditor(string pathArg)
		{
			string attributeEditorPath = QEnvironment.AttributeEditorPath;
			if (File.Exists(attributeEditorPath))
			{
				Process.Start(new ProcessStartInfo(attributeEditorPath)
				{
					Arguments = PathString.QuoteArgument(pathArg)
				});
			}
		}
	}
}
