using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace QTTabBarLib
{
	sealed class FileRenameCommand
	{
		public FileRenameCommand(FileRenameMode mode)
		{
			this.Mode = mode;
		}

		public FileRenameMode Mode { get; set; }

		public string FindString { get; set; }

		public string ReplaceString { get; set; }

		public bool CaseSensitive { get; set; }

		public bool UseRegex { get; set; }

		public bool SelectionScope { get; set; }

		public bool Subfolder { get; set; }

		public int Depth { get; set; }

		public FileRenameTargets Targets { get; set; }

		public FileOperationCollision Collision { get; set; }

		public bool Consecutive { get; set; }

		public bool ConsecutivePerFolder { get; set; }

		public int Start { get; set; }

		public int Increment { get; set; }

		public Regex Regex { get; set; }

		public void CreateRegex()
		{
			try
			{
				if (this.Mode == FileRenameMode.List && string.IsNullOrEmpty(this.FindString))
				{
					this.Regex = new Regex(".+");
				}
				else
				{
					this.Regex = new Regex(this.UseRegex ? this.FindString : FileRenameCommand.parseWildCards(this.FindString), this.CaseSensitive ? RegexOptions.None : RegexOptions.IgnoreCase);
				}
			}
			catch
			{
				this.Regex = null;
			}
		}

		static string parseWildCards(string str)
		{
			string text = Regex.Escape(str);
			text = FileRenameCommand.reWildcard1.Replace(text, "^.*");
			text = FileRenameCommand.reWildcard2.Replace(text, ".*$");
			return text.Replace("\\*", ".*").Replace("\\?", ".");
		}

		public Action<FileRenameCommand> FetchCallback { get; set; }

		public List<FileRenameTargetInfo> FetchedItems { get; set; }

		public List<FileRenameTargetInfo> UnfetchedItems { get; set; }

		public List<string> Paths { get; set; }

		public List<string> Names { get; set; }

		public bool PreserveExt { get; set; }

		public bool Canceled { get; set; }

		static Regex reWildcard1 = new Regex("^\\\\\\*");

		static Regex reWildcard2 = new Regex("\\\\\\*$");
	}
}
