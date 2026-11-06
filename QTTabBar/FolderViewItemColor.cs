using System;
using System.IO;
using System.Text.RegularExpressions;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class FolderViewItemColor
	{
		public FolderViewItemColor(string key, int colorFore, int colorBack, FolderViewColorConditions conditions, FolderViewColorEnabledConditions enableds, FolderViewDynamicColor dynamicColorFore, FolderViewDynamicColor dynamicColorBack)
		{
			this.Value = key;
			this.ForeColor = colorFore;
			this.BackColor = colorBack;
			this.Conditions = conditions;
			this.Enableds = enableds;
			this.DynamicForeColor = dynamicColorFore;
			this.DynamicBackColor = dynamicColorBack;
			if (string.IsNullOrEmpty(key))
			{
				this.KeywordKind = FolderViewColorKeywordKind.NotSpecified;
				return;
			}
			if (key.StartsWith("."))
			{
				this.KeywordKind = FolderViewColorKeywordKind.Extension;
				this.Extension = key;
				return;
			}
			if (key.StartsWith("/"))
			{
				try
				{
					if (key.EndsWith("/i", StringComparison.OrdinalIgnoreCase))
					{
						if (key.Length <= 3)
						{
							throw new Exception();
						}
						this.KeywordKind = FolderViewColorKeywordKind.RegularExpression;
						this.Regex = new Regex(key.Substring(1, key.Length - 3), RegexOptions.IgnoreCase);
					}
					else
					{
						int num = key.EndsWith("/") ? (key.Length - 2) : (key.Length - 1);
						if (num <= 0)
						{
							throw new Exception();
						}
						this.KeywordKind = FolderViewColorKeywordKind.RegularExpression;
						this.Regex = new Regex(key.Substring(1, num));
					}
					return;
				}
				catch
				{
					throw new RegularExpressionException(key);
				}
			}
			try
			{
				if (PathString.IsValidFilePath(key) && System.IO.Path.IsPathRooted(key))
				{
					this.KeywordKind = FolderViewColorKeywordKind.Path;
				}
				else if (PathString.IsValidFileName(key))
				{
					this.KeywordKind = FolderViewColorKeywordKind.Name;
				}
				else
				{
					this.Error = true;
				}
			}
			catch
			{
				this.Error = true;
			}
			this.Path = key;
		}

		public bool IsMatch(string path, string displayName, bool fFolder, bool fDesktop, bool fSubFolderMenu, int index, FOLDERVIEWMODE currentView)
		{
			if (!this.Error && this.IsMatchForLoc(fDesktop, fSubFolderMenu, this.Conditions & FolderViewColorConditions.LocMask) && this.IsMatchForIndex(index, this.Conditions & FolderViewColorConditions.IndexMask) && this.IsMatchForView(currentView, this.Conditions & FolderViewColorConditions.ViewMask) && this.IsMatchForType(path, fFolder, this.Conditions & FolderViewColorConditions.TypeMask))
			{
				switch (this.KeywordKind)
				{
				case FolderViewColorKeywordKind.NotSpecified:
					return true;
				case FolderViewColorKeywordKind.Path:
					if (this.Conditions.HasFlag(FolderViewColorConditions.PartialMatch))
					{
						return path.StartsWith(this.Path, StringComparison.OrdinalIgnoreCase);
					}
					return string.Equals(path, this.Path, StringComparison.OrdinalIgnoreCase);
				case FolderViewColorKeywordKind.Name:
					if (this.Conditions.HasFlag(FolderViewColorConditions.FullPath))
					{
						string[] array = path.Split(new char[]
						{
							System.IO.Path.DirectorySeparatorChar,
							System.IO.Path.AltDirectorySeparatorChar
						});
						if (this.Conditions.HasFlag(FolderViewColorConditions.PartialMatch))
						{
							foreach (string text in array)
							{
								if (-1 != text.IndexOf(this.Path, StringComparison.OrdinalIgnoreCase))
								{
									return true;
								}
							}
							return false;
						}
						string[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							if (string.Equals(array2[i], this.Path, StringComparison.OrdinalIgnoreCase))
							{
								return true;
							}
						}
						return false;
					}
					else
					{
						if (this.Conditions.HasFlag(FolderViewColorConditions.PartialMatch))
						{
							return -1 != displayName.IndexOf(this.Path, StringComparison.OrdinalIgnoreCase);
						}
						return string.Equals(displayName, this.Path, StringComparison.OrdinalIgnoreCase);
					}
					break;
				case FolderViewColorKeywordKind.Extension:
					return string.Equals(PathString.GetExtension(path), this.Extension, StringComparison.OrdinalIgnoreCase);
				case FolderViewColorKeywordKind.RegularExpression:
					if (this.Conditions.HasFlag(FolderViewColorConditions.FullPath))
					{
						return this.Regex.IsMatch(path);
					}
					return this.Regex.IsMatch(displayName);
				}
			}
			return false;
		}

		bool IsMatchForLoc(bool fDesktop, bool fSubFolderMenu, FolderViewColorConditions locFlags)
		{
			return !this.Enableds.HasFlag(FolderViewColorEnabledConditions.Location) || ((fDesktop ? FolderViewColorConditions.Desktop : (fSubFolderMenu ? FolderViewColorConditions.SubfolderMenu : FolderViewColorConditions.FolderWindow)) & locFlags) > (FolderViewColorConditions)0;
		}

		bool IsMatchForType(string path, bool fFolder, FolderViewColorConditions typeFlags)
		{
			return !this.Enableds.HasFlag(FolderViewColorEnabledConditions.Type) || (FolderViewItemColor.PathToTypeFlags(path, fFolder) & typeFlags) > (FolderViewColorConditions)0;
		}

		bool IsMatchForIndex(int index, FolderViewColorConditions indexFlags)
		{
			if (!this.Enableds.HasFlag(FolderViewColorEnabledConditions.Index))
			{
				return true;
			}
			if (index < 0)
			{
				return indexFlags == (FolderViewColorConditions)0;
			}
			if (indexFlags != FolderViewColorConditions.Odd)
			{
				return indexFlags != FolderViewColorConditions.Even || index % 2 != 0;
			}
			return index % 2 == 0;
		}

		bool IsMatchForView(FOLDERVIEWMODE view, FolderViewColorConditions viewFlags)
		{
			return !this.Enableds.HasFlag(FolderViewColorEnabledConditions.View) || view == FOLDERVIEWMODE.FVM_AUTO || (FolderViewItemColor.ViewModeToViewFlags(view) & viewFlags) > (FolderViewColorConditions)0;
		}

		static FolderViewColorConditions ViewModeToViewFlags(FOLDERVIEWMODE view)
		{
			switch (view)
			{
			case FOLDERVIEWMODE.FVM_ICON:
				return FolderViewColorConditions.Icon;
			case FOLDERVIEWMODE.FVM_SMALLICON:
				return FolderViewColorConditions.SmallIcon;
			case FOLDERVIEWMODE.FVM_LIST:
				return FolderViewColorConditions.List;
			case FOLDERVIEWMODE.FVM_DETAILS:
				return FolderViewColorConditions.Details;
			case FOLDERVIEWMODE.FVM_TILE:
				return FolderViewColorConditions.Tile;
			case FOLDERVIEWMODE.FVM_CONTENT:
				return FolderViewColorConditions.Content;
			}
			return FolderViewColorConditions.Details;
		}

		static FolderViewColorConditions PathToTypeFlags(string path, bool fFolder)
		{
			if (PathString.IsDrive(path))
			{
				return FolderViewColorConditions.Drive;
			}
			if (fFolder)
			{
				return FolderViewColorConditions.Folder;
			}
			return FolderViewColorConditions.File;
		}

		public FolderViewColorKeywordKind KeywordKind { get; set; }

		public FolderViewColorConditions Conditions { get; set; }

		public FolderViewColorEnabledConditions Enableds { get; set; }

		public string Path { get; set; }

		public string Extension { get; set; }

		public Regex Regex { get; set; }

		public int ForeColor
		{
			get
			{
				FolderViewDynamicColor dynamicForeColor = this.DynamicForeColor;
				if (dynamicForeColor == FolderViewDynamicColor.Accent)
				{
					return ViewColorManager.SetColorLuminosity(ViewColorManager.AccentColorCache.ColorRef, (double)this.foreColor / 100.0);
				}
				if (dynamicForeColor != FolderViewDynamicColor.Background)
				{
					return this.foreColor;
				}
				return ViewColorManager.SetColorLuminosity(ViewColorManager.BackgroundColorCache.ColorRef, (double)this.foreColor / 100.0);
			}
			set
			{
				this.foreColor = value;
			}
		}

		public int RawForeColor
		{
			get
			{
				return this.foreColor;
			}
		}

		public int BackColor
		{
			get
			{
				FolderViewDynamicColor dynamicBackColor = this.DynamicBackColor;
				if (dynamicBackColor == FolderViewDynamicColor.Accent)
				{
					return ViewColorManager.SetColorLuminosity(ViewColorManager.AccentColorCache.ColorRef, (double)this.backColor / 100.0);
				}
				if (dynamicBackColor != FolderViewDynamicColor.Background)
				{
					return this.backColor;
				}
				return ViewColorManager.SetColorLuminosity(ViewColorManager.BackgroundColorCache.ColorRef, (double)this.backColor / 100.0);
			}
			set
			{
				this.backColor = value;
			}
		}

		public int RawBackColor
		{
			get
			{
				return this.backColor;
			}
		}

		public string Value { get; set; }

		public bool Error { get; set; }

		public FolderViewDynamicColor DynamicForeColor { get; set; }

		public FolderViewDynamicColor DynamicBackColor { get; set; }

		public void InitializeWithNewPath(string path)
		{
			this.Value = path;
			this.Path = path;
		}

		int foreColor;

		int backColor;
	}
}
