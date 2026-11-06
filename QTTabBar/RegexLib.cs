using System;
using System.Text.RegularExpressions;

namespace QTTabBarLib
{
	static class RegexLib
	{
		public static Regex File
		{
			get
			{
				if (RegexLib.reFile == null)
				{
					RegexLib.reFile = new Regex("%f%", RegexOptions.Compiled);
				}
				return RegexLib.reFile;
			}
		}

		public static Regex FileNonQuoted
		{
			get
			{
				if (RegexLib.reFileNQ == null)
				{
					RegexLib.reFileNQ = new Regex("%F%", RegexOptions.Compiled);
				}
				return RegexLib.reFileNQ;
			}
		}

		public static Regex Directory
		{
			get
			{
				if (RegexLib.reDirs == null)
				{
					RegexLib.reDirs = new Regex("%d%", RegexOptions.Compiled);
				}
				return RegexLib.reDirs;
			}
		}

		public static Regex DirectoryNonQuoted
		{
			get
			{
				if (RegexLib.reDirsNQ == null)
				{
					RegexLib.reDirsNQ = new Regex("%D%", RegexOptions.Compiled);
				}
				return RegexLib.reDirsNQ;
			}
		}

		public static Regex Selection
		{
			get
			{
				if (RegexLib.reSlct == null)
				{
					RegexLib.reSlct = new Regex("%s%", RegexOptions.Compiled);
				}
				return RegexLib.reSlct;
			}
		}

		public static Regex SelectionNonQuoted
		{
			get
			{
				if (RegexLib.reSlctNQ == null)
				{
					RegexLib.reSlctNQ = new Regex("%S%", RegexOptions.Compiled);
				}
				return RegexLib.reSlctNQ;
			}
		}

		public static Regex CurrentDirectory
		{
			get
			{
				if (RegexLib.reCrnt == null)
				{
					RegexLib.reCrnt = new Regex("%c%", RegexOptions.Compiled);
				}
				return RegexLib.reCrnt;
			}
		}

		public static Regex CurrentDirectoryNonQuoted
		{
			get
			{
				if (RegexLib.reCrntNQ == null)
				{
					RegexLib.reCrntNQ = new Regex("%C%", RegexOptions.Compiled);
				}
				return RegexLib.reCrntNQ;
			}
		}

		public static Regex CurrentOrSelectedDir
		{
			get
			{
				if (RegexLib.reDrCr == null)
				{
					RegexLib.reDrCr = new Regex("%cd%", RegexOptions.Compiled);
				}
				return RegexLib.reDrCr;
			}
		}

		public static Regex CurrentOrSelectedDirNonQuoted
		{
			get
			{
				if (RegexLib.reDrCrNQ == null)
				{
					RegexLib.reDrCrNQ = new Regex("%CD%", RegexOptions.Compiled);
				}
				return RegexLib.reDrCrNQ;
			}
		}

		public static Regex DisplayName
		{
			get
			{
				if (RegexLib.reName == null)
				{
					RegexLib.reName = new Regex("%n%", RegexOptions.IgnoreCase | RegexOptions.Compiled);
				}
				return RegexLib.reName;
			}
		}

		public static Regex WorkingDirectoryTokenSet
		{
			get
			{
				if (RegexLib.reWoringDirectorySet == null)
				{
					RegexLib.reWoringDirectorySet = new Regex("%(d|s|cd)%", RegexOptions.IgnoreCase | RegexOptions.Compiled);
				}
				return RegexLib.reWoringDirectorySet;
			}
		}

		public static Regex ApplicationLauncherTokens
		{
			get
			{
				if (RegexLib.reAll == null)
				{
					RegexLib.reAll = new Regex("%(f|d|s|c|cd|n|tab|tabpath)%", RegexOptions.IgnoreCase | RegexOptions.Compiled);
				}
				return RegexLib.reAll;
			}
		}

		public static Regex SubCommand
		{
			get
			{
				if (RegexLib.reSubCommand == null)
				{
					RegexLib.reSubCommand = new Regex("%#(\\d+)%", RegexOptions.Compiled);
				}
				return RegexLib.reSubCommand;
			}
		}

		public static Regex SiblingCommand
		{
			get
			{
				if (RegexLib.reSibling == null)
				{
					RegexLib.reSibling = new Regex("%&(\\d+)%", RegexOptions.Compiled);
				}
				return RegexLib.reSibling;
			}
		}

		public static Regex DataSlot
		{
			get
			{
				if (RegexLib.reDataSlot == null)
				{
					RegexLib.reDataSlot = new Regex("%$(\\d+)%", RegexOptions.Compiled);
				}
				return RegexLib.reDataSlot;
			}
		}

		public static Regex EventDataString
		{
			get
			{
				if (RegexLib.reEventDataStr == null)
				{
					RegexLib.reEventDataStr = new Regex("%eventdata_str%", RegexOptions.IgnoreCase);
				}
				return RegexLib.reEventDataStr;
			}
		}

		public static Regex EventDataKey
		{
			get
			{
				if (RegexLib.reEventDataKey == null)
				{
					RegexLib.reEventDataKey = new Regex("%eventdata_key%", RegexOptions.IgnoreCase);
				}
				return RegexLib.reEventDataKey;
			}
		}

		public static Regex QuoteConcat
		{
			get
			{
				if (RegexLib.reQuoteConcat == null)
				{
					RegexLib.reQuoteConcat = new Regex("\"([^\"]+)\" *,? *");
				}
				return RegexLib.reQuoteConcat;
			}
		}

		public static Regex TabID
		{
			get
			{
				if (RegexLib.reTabID == null)
				{
					RegexLib.reTabID = new Regex("%tab%", RegexOptions.IgnoreCase);
				}
				return RegexLib.reTabID;
			}
		}

		public static Regex TabPath
		{
			get
			{
				if (RegexLib.reTabPath == null)
				{
					RegexLib.reTabPath = new Regex("%tabpath%", RegexOptions.IgnoreCase);
				}
				return RegexLib.reTabPath;
			}
		}

		public static Regex ListRenameTokens
		{
			get
			{
				if (RegexLib.reListRenameTokens == null)
				{
					RegexLib.reListRenameTokens = new Regex("\\$(\\d+|&|_|x|w|{([^}]+)}|\\[(\\d+)-(\\d)+\\])", RegexOptions.IgnoreCase);
				}
				return RegexLib.reListRenameTokens;
			}
		}

		public static Regex ListRenameTokens2Pass
		{
			get
			{
				if (RegexLib.reListRenameTokens2Pass == null)
				{
					RegexLib.reListRenameTokens2Pass = new Regex("\\$(L\\[([^\\]]+)\\]|U\\[([^\\]]+)\\]|I\\[([^\\]]+)\\])", RegexOptions.IgnoreCase);
				}
				return RegexLib.reListRenameTokens2Pass;
			}
		}

		public static Regex ConsecutiveToken
		{
			get
			{
				if (RegexLib.reConsecutiveRenameToken == null)
				{
					RegexLib.reConsecutiveRenameToken = new Regex("\\?+");
				}
				return RegexLib.reConsecutiveRenameToken;
			}
		}

		static Regex reFile;

		static Regex reFileNQ;

		static Regex reDirs;

		static Regex reDirsNQ;

		static Regex reSlct;

		static Regex reSlctNQ;

		static Regex reCrnt;

		static Regex reCrntNQ;

		static Regex reDrCr;

		static Regex reDrCrNQ;

		static Regex reAll;

		static Regex reName;

		static Regex reWoringDirectorySet;

		static Regex reTabID;

		static Regex reTabPath;

		static Regex reSubCommand;

		static Regex reSibling;

		static Regex reDataSlot;

		static Regex reEventDataStr;

		static Regex reEventDataKey;

		static Regex reQuoteConcat;

		static Regex reListRenameTokens;

		static Regex reListRenameTokens2Pass;

		static Regex reConsecutiveRenameToken;
	}
}
