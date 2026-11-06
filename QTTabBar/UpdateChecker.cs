using System;
using System.Diagnostics;
using Microsoft.Win32;

namespace QTTabBarLib
{
	static class UpdateChecker
	{
		public static void Check(bool fManual, bool fNoBeta)
		{
			if (fManual)
			{
				UpdateChecker.RunUpdater(true, fNoBeta);
				UpdateChecker.SaveCheckedDate();
				return;
			}
			if (!UpdateChecker.fCheckDone)
			{
				UpdateChecker.fCheckDone = true;
				if (UpdateChecker.DayHasCome())
				{
					UpdateChecker.RunUpdater(false, fNoBeta);
					UpdateChecker.SaveCheckedDate();
				}
			}
		}

		public static void RunUpdater(bool fManual, bool fNoBeta)
		{
			try
			{
				ProcessStartInfo processStartInfo = new ProcessStartInfo(QEnvironment.UpdaterPath);
				if (!fManual)
				{
					processStartInfo.Arguments = "/checkonly";
					processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
				}
				if (fNoBeta)
				{
					ProcessStartInfo processStartInfo2 = processStartInfo;
					processStartInfo2.Arguments = processStartInfo2.Arguments + (string.IsNullOrEmpty(processStartInfo.Arguments) ? "" : " ") + "/nobeta";
				}
				Process.Start(processStartInfo);
			}
			catch
			{
			}
		}

		static void SaveCheckedDate()
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar", true))
			{
				if (registryKey != null)
				{
					registryKey.SetValue("UpdateLastChecked", DateTime.Now.Ticks, RegistryValueKind.QWord);
				}
			}
		}

		static bool DayHasCome()
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar"))
			{
				if (registryKey != null)
				{
					long valueSafe = RegistryUtil.GetValueSafe<long>(registryKey, "UpdateLastChecked", -1L);
					if (DateTime.MinValue.Ticks < valueSafe && valueSafe < DateTime.MaxValue.Ticks)
					{
						return (DateTime.Now - new DateTime(valueSafe)).Days > 2;
					}
				}
			}
			UpdateChecker.SaveCheckedDate();
			return false;
		}

		static bool fCheckDone;

		const int INTERVAL_CHECK_DAY = 2;
	}
}
