using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class Initializer
	{
		static Initializer()
		{
			try
			{
				Application.ThreadException += Initializer.Application_ThreadException;
				AppDomain.CurrentDomain.UnhandledException += Initializer.CurrentDomain_UnhandledException;
				TaskScheduler.UnobservedTaskException += Initializer.TaskScheduler_UnobservedTaskException;
				if (!(Initializer.ProcessName != "explorer"))
				{
					Initializer.CheckInstall();
					Config.Initialize(false);
					Config.InitializeUserInstallation();
					Initializer.LoadSettings();
					Graphic.InitializeImageList();
					StringResources.Initialize();
					QUIAutomation.StartMessageLoop();
					QConcurrent.StartMessageLoop();
					MessageListenerWindow.CreateListenerWindow();
					GroupManager.Initialize(true, true);
					RecentTabManager.Initialize(Config.Bool(Scts.RecentTabPerSession) && QEnvironment.IsShellProcess, false, false);
					LauncherManager.Initialize(true);
					RecentFileManager.Initialize(Config.Bool(Scts.RecentFilePerSession) && QEnvironment.IsShellProcess, false, false);
					PluginManager.Initialize();
					ViewColorManager.Initialize();
					QEnvironment.RefreshShellStateValues();
					DriveMonitor.Initialize();
					CommandButtonManager.Initialize();
					UserEvents.Initialize();
					Config.Installed = true;
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public static void LoadSettings()
		{
			try
			{
				using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar"))
				{
					if (registryKey != null)
					{
						Config.LoadPersistentValues(new PersistenceReader(registryKey));
					}
				}
				using (RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer"))
				{
					if (registryKey2 != null)
					{
						QEnvironment.NTFSCompressionColor = RegistryUtil.GetInt32(registryKey2, "AltColor", 16711680);
						QEnvironment.NTFSEncryptionColor = RegistryUtil.GetInt32(registryKey2, "AltEncryptionColor", 889363);
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "Initializer.LoadSettings");
			}
		}

		public static void DoIt()
		{
		}

		public static string ProcessName { get; } = Process.GetCurrentProcess().ProcessName;

		static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
		{
			DebugUtil.AppendToCriticalExceptionLog(e.Exception, "ThreadException,  tid:" + PInvoke.GetCurrentThreadId().ToHexString());
		}

		static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
		{
			DebugUtil.AppendToCriticalExceptionLog((Exception)e.ExceptionObject, "UnhandledException, Terminating: " + e.IsTerminating.ToString());
		}

		static void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
		{
			DebugUtil.AppendToCriticalExceptionLog(e.Exception, "Initializer.TaskScheduler_UnobservedTaskException");
			e.SetObserved();
		}

		static void CheckInstall()
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						Config.Installed = (registryKey.GetValue("Config", null) != null);
					}
				}
				if (!Config.Installed)
				{
					using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Quizo\\QTTabBar"))
					{
						Config.UserFirstLoad = (RegistryUtil.GetValueSafe<int>(registryKey2, "Update", 0) == 0);
					}
				}
				ShellExtHelper.InstallDesktopToolEnabler();
			}
			catch
			{
			}
		}
	}
}
