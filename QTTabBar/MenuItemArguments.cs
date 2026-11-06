using System;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class MenuItemArguments
	{
		public MenuItemArguments(string path, bool fback, int index, MenuGenre genre)
		{
			this.Path = path;
			this.args = (this.work = string.Empty);
			this.IsBack = fback;
			this.Index = index;
			this.Genre = genre;
		}

		public MenuItemArguments(string path, MenuTarget target, MenuGenre genre)
		{
			this.Path = path;
			this.args = (this.work = string.Empty);
			this.Genre = genre;
			this.Target = target;
		}

		public MenuItemArguments(string path, string args, string work, int keyShortcut, MenuGenre genre)
		{
			this.Path = path;
			this.OriginalArgument = args;
			this.Argument = args;
			this.OriginalWorkingDirectory = work;
			this.WorkingDirectory = work;
			this.KeyShortcut = keyShortcut;
			this.Genre = genre;
		}

		public MenuItemArguments(string path, string args, string work, string[] rfData, MenuGenre genre)
		{
			this.Path = path;
			this.OriginalArgument = args;
			this.Argument = args;
			this.OriginalWorkingDirectory = work;
			this.WorkingDirectory = work;
			this.arrRecentFileData = rfData;
			this.Genre = genre;
		}

		public string Path
		{
			get
			{
				return this.path;
			}
			set
			{
				if (value != null)
				{
					this.path = value;
					return;
				}
				this.path = string.Empty;
			}
		}

		public string Argument
		{
			get
			{
				return this.args;
			}
			set
			{
				if (value != null)
				{
					this.args = value;
					return;
				}
				this.args = string.Empty;
			}
		}

		public string WorkingDirectory
		{
			get
			{
				return this.work;
			}
			set
			{
				if (value != null)
				{
					this.work = value;
					return;
				}
				this.work = string.Empty;
			}
		}

		public void RestoreOriginalArgs()
		{
			this.Argument = this.OriginalArgument;
			this.WorkingDirectory = this.OriginalWorkingDirectory;
		}

		public bool IsEmpty { get; set; }

		public string OriginalPath
		{
			get
			{
				if (string.IsNullOrEmpty(this.originalPath))
				{
					return this.Path;
				}
				return this.originalPath;
			}
			set
			{
				this.originalPath = value;
			}
		}

		public string IconResource { get; set; }

		public SHOWWINDOW WindowStyle
		{
			get
			{
				return this.windowStyle;
			}
			set
			{
				this.windowStyle = value;
			}
		}

		public bool WaitOnReturn { get; set; }

		public bool Scripting { get; set; }

		public string RegistryKeyPath { get; set; }

		string path;

		string args;

		string work;

		string originalPath;

		public int KeyShortcut;

		public MenuGenre Genre;

		public MenuTarget Target;

		public int Index;

		public bool IsBack;

		public string OriginalArgument;

		public string OriginalWorkingDirectory;

		public bool TokenReplaced;

		public string[] arrRecentFileData;

		public string MenuTitle;

		public string DisplayName;

		SHOWWINDOW windowStyle = SHOWWINDOW.SHOWNORMAL;
	}
}
