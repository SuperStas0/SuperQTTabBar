using System;
using System.IO;
using Microsoft.Win32;

namespace QTTabBarLib
{
	static class SettingSaver
	{
		public static void Save()
		{
			if (SettingSaver.AnotherHourHasPassed() && SettingSaver.DayHasCome())
			{
				SettingSaver.SaveLastSave();
				Config.Serialize(SettingSaver.MakeFilePath(), ConfigExportParts.All);
			}
		}

		static bool AnotherHourHasPassed()
		{
			return !SettingSaver.fChecked || (DateTime.Now - SettingSaver.dtLastChecked).TotalHours > 0.0;
		}

		static bool DayHasCome()
		{
			SettingSaver.fChecked = true;
			SettingSaver.dtLastChecked = DateTime.Now;
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar"))
			{
				if (registryKey != null)
				{
					long valueSafe = RegistryUtil.GetValueSafe<long>(registryKey, "ExportLastDate", -1L);
					if (DateTime.MinValue.Ticks < valueSafe && valueSafe < DateTime.MaxValue.Ticks)
					{
						return (DateTime.Now - new DateTime(valueSafe)).TotalHours > (double)(SettingSaver.IntervalDay * 24 - 1);
					}
				}
			}
			SettingSaver.SaveLastSave();
			return false;
		}

		static void SaveLastSave()
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar", true))
			{
				if (registryKey != null)
				{
					registryKey.SetValue("ExportLastDate", DateTime.Now.Ticks, RegistryValueKind.QWord);
				}
			}
			SettingSaver.fChecked = false;
		}

		static string MakeFilePath()
		{
			if (string.IsNullOrEmpty(SettingSaver.DirectoryPath))
			{
				SettingSaver.DirectoryPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + Path.DirectorySeparatorChar.ToString();
			}
			if (!SettingSaver.DirectoryPath.EndsWith(Path.DirectorySeparatorChar.ToString()))
			{
				SettingSaver.DirectoryPath += Path.DirectorySeparatorChar.ToString();
			}
			try
			{
				if (!Directory.Exists(SettingSaver.DirectoryPath))
				{
					Directory.CreateDirectory(SettingSaver.DirectoryPath);
				}
			}
			catch
			{
			}
			DateTime now = DateTime.Now;
			string text = string.Concat(new string[]
			{
				SettingSaver.DirectoryPath,
				"QTTabBarConfig-",
				now.Year.ToString(),
				"-",
				now.Month.ToString(),
				"-",
				now.Day.ToString()
			});
			string str = text;
			int num = 2;
			while (File.Exists(str + ".xml"))
			{
				str = text + "_" + num++.ToString();
			}
			return str + ".xml";
		}

		static bool fChecked;

		static DateTime dtLastChecked;

		public static int IntervalDay;

		public static string DirectoryPath;
	}
}
