using System;
using System.Collections.Generic;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class TokenReplacer
	{
		public TokenReplacer(Func<IList<ShellItem>> getSelection, Func<IntPtr> getCurFolder)
		{
			this.dlgs = Tuple.Create<Func<IList<ShellItem>>, Func<IntPtr>>(getSelection, getCurFolder);
		}

		public TokenReplacer(CustomViewBase view)
		{
			if (view != null)
			{
				this.dlgs = Tuple.Create<Func<IList<ShellItem>>, Func<IntPtr>>(new Func<IList<ShellItem>>(view.GetSelection), new Func<IntPtr>(view.GetCurrentFolder));
				return;
			}
			this.PrepareSelectionReplacements(null, null);
		}

		public TokenReplacer(QTabItem tab)
		{
			if (tab != null)
			{
				this.dlgs = Tuple.Create<Func<IList<ShellItem>>, Func<IntPtr>>(new Func<IList<ShellItem>>(tab.GetSelection), new Func<IntPtr>(tab.GetCurrentFolder));
				return;
			}
			this.PrepareSelectionReplacements(null, null);
		}

		public TokenReplacer(IList<ShellItem> selectedItems, ShellItem currentFolder)
		{
			this.PrepareSelectionReplacements(selectedItems, currentFolder);
		}

		public static TokenReplacer Null
		{
			get
			{
				return new TokenReplacer((CustomViewBase)null)
				{
					fNullReplacer = true
				};
			}
		}

		void PrepareSelectionReplacements(IList<ShellItem> selectedItems, ShellItem currentFolder)
		{
			if (this.fPrepared || this.fNullReplacer)
			{
				return;
			}
			this.fPrepared = true;
			if (currentFolder == null)
			{
				this.CurrentDirectoryNQ = string.Empty;
			}
			else
			{
				using (currentFolder)
				{
					if (currentFolder.HasPath)
					{
						this.CurrentDirectoryNQ = currentFolder.Path;
					}
					else
					{
						this.CurrentDirectoryNQ = string.Empty;
					}
				}
			}
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			if (selectedItems != null)
			{
				foreach (ShellItem shellItem2 in selectedItems)
				{
					try
					{
						using (shellItem2)
						{
							if (shellItem2.HasPath)
							{
								list.Add(shellItem2.Path);
								if (shellItem2.IsFileSystemFile)
								{
									list2.Add(shellItem2.Path);
								}
								else
								{
									list3.Add(shellItem2.Path);
								}
							}
						}
					}
					catch
					{
					}
				}
			}
			ArgumentConcatenationOptions options = ArgumentConcatenationOptions.DoubleQuoted | ArgumentConcatenationOptions.SpaceSeparated;
			this.SelectedFolders = PathString.Concatenate(list3, options);
			this.SelectedFoldersNQ = ((list3.Count == 1) ? list3[0] : this.SelectedFolders);
			this.SelectedFiles = PathString.Concatenate(list2, options);
			this.SelectedFilesNQ = ((list2.Count == 1) ? list2[0] : this.SelectedFiles);
			this.Selection = PathString.Concatenate(list, options);
			this.SelectionNQ = ((list.Count == 1) ? list[0] : this.Selection);
			this.CurrentDirectory = (this.CurrentDirectoryNQ.Contains(" ") ? ("\"" + this.CurrentDirectoryNQ + "\"") : this.CurrentDirectoryNQ);
			this.CurrentDirectoryOrSingleSelectedFolderNQ = ((list.Count == 1 && list3.Count == 1) ? list3[0] : this.CurrentDirectoryNQ);
			this.CurrentDirectoryOrSingleSelectedFolder = (this.CurrentDirectoryOrSingleSelectedFolderNQ.Contains(" ") ? ("\"" + this.CurrentDirectoryOrSingleSelectedFolderNQ + "\"") : this.CurrentDirectoryOrSingleSelectedFolderNQ);
			this.DisplayName = ((list.Count == 1) ? PathString.GetFileName(list[0]) : string.Empty);
			this.preparationResult = TokenReplacementResults.None;
			if (list.Count > 0)
			{
				this.preparationResult |= ((list.Count == 1) ? TokenReplacementResults.Single : TokenReplacementResults.Multiple);
			}
			if (list3.Count > 0)
			{
				this.preparationResult |= TokenReplacementResults.Folder;
			}
			if (list2.Count > 0)
			{
				this.preparationResult |= TokenReplacementResults.File;
			}
		}

		public void Process(ref string input)
		{
			if (!string.IsNullOrEmpty(input))
			{
				if (!this.fPrepared && this.dlgs != null)
				{
					this.PrepareSelectionReplacements(this.dlgs.Item1(), new ShellItem(this.dlgs.Item2(), true));
				}
				input = RegexLib.CurrentDirectory.Replace(input, this.CurrentDirectory);
				input = RegexLib.CurrentDirectoryNonQuoted.Replace(input, this.CurrentDirectoryNQ);
				input = RegexLib.CurrentOrSelectedDir.Replace(input, this.CurrentDirectoryOrSingleSelectedFolder);
				input = RegexLib.CurrentOrSelectedDirNonQuoted.Replace(input, this.CurrentDirectoryOrSingleSelectedFolderNQ);
				input = RegexLib.Selection.Replace(input, this.Selection);
				input = RegexLib.SelectionNonQuoted.Replace(input, this.SelectionNQ);
				input = RegexLib.Directory.Replace(input, this.SelectedFolders);
				input = RegexLib.DirectoryNonQuoted.Replace(input, this.SelectedFoldersNQ);
				input = RegexLib.File.Replace(input, this.SelectedFiles);
				input = RegexLib.FileNonQuoted.Replace(input, this.SelectedFilesNQ);
				input = RegexLib.DisplayName.Replace(input, this.DisplayName);
				input = RegexLib.EventDataString.Replace(input, this.UserEventDataStr ?? string.Empty);
				input = RegexLib.EventDataKey.Replace(input, this.UserEventDataKey.ToString());
				input = RegexLib.TabID.Replace(input, this.SourceTabID.ToString());
				input = RegexLib.TabPath.Replace(input, this.SourceTabPath ?? string.Empty);
			}
		}

		public TokenReplacementResults Process(MenuItemArguments mia)
		{
			mia.TokenReplaced = true;
			if (this.fNullReplacer)
			{
				this.ClearTokens(mia);
				return TokenReplacementResults.None;
			}
			if ((!string.IsNullOrEmpty(mia.WorkingDirectory) || !string.IsNullOrEmpty(mia.Argument)) && !this.fPrepared && this.dlgs != null)
			{
				this.PrepareSelectionReplacements(this.dlgs.Item1(), new ShellItem(this.dlgs.Item2(), true));
			}
			TokenReplacementResults tokenReplacementResults = this.preparationResult;
			if (!string.IsNullOrEmpty(mia.WorkingDirectory))
			{
				if (this.preparationResult.HasFlag(TokenReplacementResults.Single) && this.preparationResult.HasFlag(TokenReplacementResults.Folder))
				{
					if (RegexLib.DisplayName.IsMatch(mia.WorkingDirectory))
					{
						mia.WorkingDirectory = RegexLib.DisplayName.Replace(mia.WorkingDirectory, this.DisplayName);
						tokenReplacementResults |= TokenReplacementResults.WorkingDirectory;
					}
					if (RegexLib.WorkingDirectoryTokenSet.IsMatch(mia.WorkingDirectory))
					{
						mia.WorkingDirectory = RegexLib.Selection.Replace(mia.WorkingDirectory, this.Selection);
						mia.WorkingDirectory = RegexLib.SelectionNonQuoted.Replace(mia.WorkingDirectory, this.SelectionNQ);
						mia.WorkingDirectory = RegexLib.Directory.Replace(mia.WorkingDirectory, this.SelectedFolders);
						mia.WorkingDirectory = RegexLib.DirectoryNonQuoted.Replace(mia.WorkingDirectory, this.SelectedFoldersNQ);
						mia.WorkingDirectory = RegexLib.CurrentOrSelectedDir.Replace(mia.WorkingDirectory, this.SelectedFolders);
						mia.WorkingDirectory = RegexLib.CurrentOrSelectedDirNonQuoted.Replace(mia.WorkingDirectory, this.SelectedFoldersNQ);
						tokenReplacementResults |= TokenReplacementResults.WorkingDirectory;
					}
				}
				else if (this.preparationResult.HasFlag(TokenReplacementResults.Multiple) || !this.preparationResult.HasFlag(TokenReplacementResults.Folder))
				{
					if (RegexLib.CurrentOrSelectedDir.IsMatch(mia.WorkingDirectory))
					{
						mia.WorkingDirectory = RegexLib.CurrentOrSelectedDir.Replace(mia.WorkingDirectory, this.CurrentDirectory);
						tokenReplacementResults |= TokenReplacementResults.WorkingDirectory;
					}
					if (RegexLib.CurrentOrSelectedDirNonQuoted.IsMatch(mia.WorkingDirectory))
					{
						mia.WorkingDirectory = RegexLib.CurrentOrSelectedDirNonQuoted.Replace(mia.WorkingDirectory, this.CurrentDirectoryNQ);
						tokenReplacementResults |= TokenReplacementResults.WorkingDirectory;
					}
				}
				bool flag;
				mia.WorkingDirectory = RegexLib.CurrentDirectory.ReplaceEx(mia.WorkingDirectory, this.CurrentDirectory, out flag);
				bool flag2;
				mia.WorkingDirectory = RegexLib.CurrentDirectoryNonQuoted.ReplaceEx(mia.WorkingDirectory, this.CurrentDirectoryNQ, out flag2);
				if (flag || flag2)
				{
					tokenReplacementResults |= TokenReplacementResults.WorkingDirectory;
				}
				mia.WorkingDirectory = RegexLib.ApplicationLauncherTokens.Replace(mia.WorkingDirectory, string.Empty);
			}
			if (!string.IsNullOrEmpty(mia.Argument) && RegexLib.ApplicationLauncherTokens.IsMatch(mia.Argument))
			{
				tokenReplacementResults |= TokenReplacementResults.Arguments;
				if (RegexLib.ApplicationLauncherTokens.Replace(mia.Argument, string.Empty).Length == 0)
				{
					tokenReplacementResults |= TokenReplacementResults.Exact;
				}
				if ((this.preparationResult & (TokenReplacementResults.Single | TokenReplacementResults.Multiple)) != TokenReplacementResults.None)
				{
					if (this.preparationResult.HasFlag(TokenReplacementResults.Single))
					{
						mia.Argument = RegexLib.DisplayName.Replace(mia.Argument, this.DisplayName);
						if (this.preparationResult.HasFlag(TokenReplacementResults.Folder))
						{
							mia.Argument = RegexLib.CurrentOrSelectedDir.Replace(mia.Argument, this.SelectedFolders);
							mia.Argument = RegexLib.CurrentOrSelectedDirNonQuoted.Replace(mia.Argument, this.SelectedFoldersNQ);
						}
					}
					mia.Argument = RegexLib.Selection.Replace(mia.Argument, this.Selection);
					mia.Argument = RegexLib.SelectionNonQuoted.Replace(mia.Argument, this.SelectionNQ);
					mia.Argument = RegexLib.File.Replace(mia.Argument, this.SelectedFiles);
					mia.Argument = RegexLib.FileNonQuoted.Replace(mia.Argument, this.SelectedFilesNQ);
					mia.Argument = RegexLib.Directory.Replace(mia.Argument, this.SelectedFolders);
					mia.Argument = RegexLib.DirectoryNonQuoted.Replace(mia.Argument, this.SelectedFoldersNQ);
				}
				bool flag3;
				mia.Argument = RegexLib.CurrentOrSelectedDir.ReplaceEx(mia.Argument, this.CurrentDirectory, out flag3);
				bool flag4;
				mia.Argument = RegexLib.CurrentOrSelectedDirNonQuoted.ReplaceEx(mia.Argument, this.CurrentDirectoryNQ, out flag4);
				bool flag5;
				mia.Argument = RegexLib.CurrentDirectory.ReplaceEx(mia.Argument, this.CurrentDirectory, out flag5);
				bool flag6;
				mia.Argument = RegexLib.CurrentDirectoryNonQuoted.ReplaceEx(mia.Argument, this.CurrentDirectoryNQ, out flag6);
				if (flag3 || flag4 || flag5 || flag6)
				{
					tokenReplacementResults |= TokenReplacementResults.CurrentFolder;
				}
				mia.Argument = RegexLib.ApplicationLauncherTokens.Replace(mia.Argument, string.Empty);
			}
			return tokenReplacementResults;
		}

		void ClearTokens(MenuItemArguments mia)
		{
			if (!string.IsNullOrEmpty(mia.WorkingDirectory) && RegexLib.ApplicationLauncherTokens.IsMatch(mia.WorkingDirectory))
			{
				mia.WorkingDirectory = string.Empty;
			}
			if (!string.IsNullOrEmpty(mia.Argument) && RegexLib.ApplicationLauncherTokens.IsMatch(mia.Argument))
			{
				mia.Argument = string.Empty;
			}
		}

		public int UserEventDataKey { get; set; }

		public string UserEventDataStr { get; set; }

		public int SourceTabID { get; set; }

		public string SourceTabPath { get; set; }

		bool fPrepared;

		string CurrentDirectory;

		string CurrentDirectoryNQ;

		string CurrentDirectoryOrSingleSelectedFolder;

		string CurrentDirectoryOrSingleSelectedFolderNQ;

		string Selection;

		string SelectionNQ;

		string SelectedFiles;

		string SelectedFilesNQ;

		string SelectedFolders;

		string SelectedFoldersNQ;

		string DisplayName;

		TokenReplacementResults preparationResult;

		Tuple<Func<IList<ShellItem>>, Func<IntPtr>> dlgs;

		bool fNullReplacer;
	}
}
