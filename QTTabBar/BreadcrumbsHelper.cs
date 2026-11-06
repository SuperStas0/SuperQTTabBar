using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace QTTabBarLib
{
	static class BreadcrumbsHelper
	{
		public static string MakeBrowsablePath(string path)
		{
			Dictionary<string, string> environmentVariables = BreadcrumbsHelper.GetEnvironmentVariables();
			foreach (string text in environmentVariables.Keys)
			{
				path = Regex.Replace(path, text, environmentVariables[text], RegexOptions.IgnoreCase);
			}
			if (path.StartsWith("file:///", StringComparison.OrdinalIgnoreCase))
			{
				path = path.Substring(8);
			}
			if (path.Length == 2 && path[1] == ':')
			{
				path += "\\";
			}
			path = path.Replace("/", "\\");
			return path;
		}

		static Dictionary<string, string> GetEnvironmentVariables()
		{
			if (BreadcrumbsHelper.dicEnvironmentValues == null)
			{
				BreadcrumbsHelper.dicEnvironmentValues = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				foreach (object obj in Environment.GetEnvironmentVariables())
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					BreadcrumbsHelper.dicEnvironmentValues["%" + dictionaryEntry.Key.ToString() + "%"] = dictionaryEntry.Value.ToString();
				}
			}
			return BreadcrumbsHelper.dicEnvironmentValues;
		}

		static Dictionary<string, string> dicEnvironmentValues;
	}
}
