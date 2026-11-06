using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class PathString
	{
		public static string MakeDisplayText(string path, byte[] idl, int maxLength, bool fParseIDL)
		{
			if (!PathString.IsDrive(path))
			{
				bool flag;
				if (PathString.IsNamespace(path))
				{
					using (ShellItem shellItem = new ShellItem(idl, false))
					{
						if (shellItem.Available)
						{
							string displayName = shellItem.DisplayName;
							if (!string.IsNullOrEmpty(displayName))
							{
								return PathString.MakeEndEllipsis(displayName, maxLength, out flag);
							}
						}
						goto IL_DB;
					}
				}
				if (PathString.IsInternetPath(path))
				{
					return PathString.MakeEndEllipsis(path, maxLength, out flag);
				}
				if (PathString.IsGodModesRoot(path))
				{
					return PathString.MakeEndEllipsis(Path.GetFileNameWithoutExtension(path), maxLength, out flag);
				}
				if (fParseIDL && !ShellMethods.IsIDLNullOrEmpty(idl))
				{
					using (ShellItem shellItem2 = new ShellItem(idl, false))
					{
						if (shellItem2.Available)
						{
							string displayName2 = shellItem2.DisplayName;
							if (!string.IsNullOrEmpty(displayName2))
							{
								return PathString.MakeEndEllipsis(displayName2, maxLength, out flag);
							}
						}
					}
				}
				IL_DB:
				return PathString.MakeEndEllipsis(PathString.GetFileName(path), maxLength, out flag);
			}
			string driveDisplayText = PathString.GetDriveDisplayText(path, idl);
			if (!string.IsNullOrEmpty(driveDisplayText))
			{
				bool flag;
				return PathString.MakeEndEllipsis(driveDisplayText, maxLength, out flag);
			}
			return path;
		}

		public static string MakeTooltipText(string path, byte[] idl)
		{
			if (PathString.IsNamespace(path))
			{
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					if (shellItem.Available)
					{
						return shellItem.DisplayName;
					}
				}
				return path;
			}
			return path;
		}

		public static string MakeMenuEllipsis(string name)
		{
			bool flag;
			return PathString.MakeEndEllipsis(name, Config.MaxMenuChar, out flag);
		}

		public static string MakeMenuEllipsis(string name, out bool fTruncated, bool fPathEllipsis = false)
		{
			fTruncated = (name.Length > Config.MaxMenuChar);
			if (!fPathEllipsis)
			{
				return PathString.MakeEndEllipsis(name, Config.MaxMenuChar, out fTruncated);
			}
			return PathString.MakePathEllipsis(name, Config.MaxMenuChar);
		}

		public static string MakeEndEllipsis(string name, int maxLength, out bool fTruncated)
		{
			fTruncated = false;
			if (name.Length > maxLength)
			{
				name = name.Substring(0, maxLength - 3) + "...";
				fTruncated = true;
			}
			return name;
		}

		public static string MakePathEllipsis(string path, int maxLength)
		{
			if (path.Length > Math.Max(3, maxLength))
			{
				bool flag = path.StartsWith("\\\\");
				if (flag)
				{
					path = path.Substring(2);
				}
				string[] array = path.Split(new char[]
				{
					Path.DirectorySeparatorChar
				});
				if (array.Length > 2)
				{
					string str = "\\...\\";
					List<string> list = new List<string>(array);
					list.RemoveAt(0);
					list.RemoveAt(list.Count - 1);
					string str2 = array[0];
					string str3 = array[array.Length - 1];
					string text = str2 + str + str3;
					while (text.Length < maxLength)
					{
						if (list.Count > 0)
						{
							string text2 = str2 + Path.DirectorySeparatorChar.ToString() + list[0];
							list.RemoveAt(0);
							string text3 = text2 + str + str3;
							if (text3.Length >= maxLength)
							{
								break;
							}
							str2 = text2;
							text = text3;
						}
						if (list.Count <= 0)
						{
							break;
						}
						string text4 = list[list.Count - 1] + Path.DirectorySeparatorChar.ToString() + str3;
						list.RemoveAt(list.Count - 1);
						string text5 = str2 + str + text4;
						if (text5.Length >= maxLength)
						{
							break;
						}
						str3 = text4;
						text = text5;
					}
					if (flag)
					{
						text = "\\\\" + text;
					}
					return text;
				}
			}
			return path;
		}

		public static string GetDriveDisplayText(string path, byte[] idl)
		{
			DRIVETYPE driveType = PInvoke.GetDriveType(path);
			if (driveType <= DRIVETYPE.NO_ROOT_DIR || driveType == DRIVETYPE.REMOTE)
			{
				return path;
			}
			if (!ShellMethods.IsIDLNullOrEmpty(idl))
			{
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					if (shellItem.Available)
					{
						return shellItem.DisplayName;
					}
				}
				return path;
			}
			return path;
		}

		public static string SanitizePathString(string path)
		{
			if (path == null)
			{
				return null;
			}
			path = path.Trim();
			StringBuilder stringBuilder = new StringBuilder(path.Length);
			for (int i = 0; i < path.Length; i++)
			{
				if (PathString.IsValidPathChar(path[i]) && path[i] > '\u001f')
				{
					stringBuilder.Append(path[i]);
				}
			}
			return stringBuilder.ToString();
		}

		public static string SanitizeNameString(string name)
		{
			if (name == null)
			{
				return null;
			}
			name = name.Trim();
			StringBuilder stringBuilder = new StringBuilder(name.Length);
			bool flag = true;
			for (int i = 0; i < name.Length; i++)
			{
				if (PathString.IsValidFileNameChar(name[i]))
				{
					stringBuilder.Append(name[i]);
					if (name[i] != '.')
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				return string.Empty;
			}
			return stringBuilder.ToString();
		}

		public static bool IsValidFileName(string name)
		{
			if (string.IsNullOrWhiteSpace(name) || name == ".")
			{
				return false;
			}
			for (int i = 0; i < name.Length; i++)
			{
				if (!PathString.IsValidFileNameChar(name[i]))
				{
					return false;
				}
			}
			return true;
		}

		public static bool IsValidFilePath(string path)
		{
			if (string.IsNullOrEmpty(path) || path.Length < 2)
			{
				return false;
			}
			if ((('a' <= path[0] && path[0] <= 'z') || ('A' <= path[0] && path[0] <= 'Z')) && path[1] == ':')
			{
				return true;
			}
			if (path.Length < 3)
			{
				return false;
			}
			for (int i = 0; i < path.Length; i++)
			{
				if (!PathString.IsValidPathChar(path[i]))
				{
					return false;
				}
			}
			return true;
		}

		public static bool IsValidFileNameChar(char ch)
		{
			return ch != '"' && ch != '<' && ch != '>' && ch != '|' && ch != '\\' && ch != '/' && ch != ':' && ch != '*' && ch != '?' && ch > '\u001f';
		}

		public static bool IsValidPathChar(char ch)
		{
			return ch != '"' && ch != '<' && ch != '>' && ch != '|' && ch != '*' && ch != '?' && ch > '\u001f';
		}

		public static string LimitLength(string str, int nMax)
		{
			if (str == null)
			{
				return null;
			}
			if (str.Length > nMax)
			{
				return str.Substring(0, nMax);
			}
			return str;
		}

		public static string QuoteArgument(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return string.Empty;
			}
			if (str.EndsWith("\\"))
			{
				str += "\\";
			}
			return "\"" + str + "\"";
		}

		public static string Unquote(string str)
		{
			if (!string.IsNullOrEmpty(str))
			{
				return str.Trim(new char[]
				{
					'"',
					'\''
				});
			}
			return str;
		}

		public static string GetExtension(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return string.Empty;
			}
			int length = path.Length;
			int num = length;
			while (--num >= 0)
			{
				char c = path[num];
				if (c == '.')
				{
					if (num != length - 1)
					{
						return path.Substring(num, length - num);
					}
					return string.Empty;
				}
				else if (c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar || c == Path.VolumeSeparatorChar)
				{
					break;
				}
			}
			return string.Empty;
		}

		public static string GetFileName(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return string.Empty;
			}
			int length = path.Length;
			int num = length;
			while (--num >= 0)
			{
				char c = path[num];
				if (c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar || c == Path.VolumeSeparatorChar)
				{
					return path.Substring(num + 1, length - num - 1);
				}
			}
			return path;
		}

		public static string GetDirectoryName(string path)
		{
			try
			{
				return Path.GetDirectoryName(path);
			}
			catch
			{
			}
			return null;
		}

		public static string GetFileNameWithoutExtension(string path)
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				return string.Empty;
			}
			path = PathString.GetFileName(path);
			int num = path.LastIndexOf('.');
			if (num == -1)
			{
				return path;
			}
			return path.Substring(0, num);
		}

		public static string GetFullPath(string folder, string path)
		{
			try
			{
				if (!string.IsNullOrWhiteSpace(folder))
				{
					if (!folder.EndsWith("\\"))
					{
						folder += "\\";
					}
					return new Uri(new Uri(folder), path).LocalPath;
				}
			}
			catch
			{
			}
			return path;
		}

		public static string ExpandEnvironmentVariables(string str)
		{
			try
			{
				if (str != null)
				{
					return Environment.ExpandEnvironmentVariables(str);
				}
			}
			catch
			{
			}
			return str;
		}

		public static string GetAssocString(string ext)
		{
			int num = 0;
			if (1 == PInvoke.AssocQueryString(ASSOCF.INIT_IGNOREUNKNOWN, ASSOCSTR.EXECUTABLE, ext, null, null, ref num) && num != 0)
			{
				StringBuilder stringBuilder = new StringBuilder(num);
				PInvoke.AssocQueryString(ASSOCF.INIT_IGNOREUNKNOWN, ASSOCSTR.EXECUTABLE, ext, null, stringBuilder, ref num);
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		public static string GetDefaultRemovableDriveDisplayName(string path, string displayName)
		{
			if (!string.IsNullOrEmpty(displayName))
			{
				try
				{
					DriveInfo driveInfo = new DriveInfo(path);
					if (driveInfo.IsReady && (driveInfo.DriveType == DriveType.Removable || driveInfo.DriveType == DriveType.CDRom))
					{
						int num = displayName.IndexOf(driveInfo.VolumeLabel);
						if (num != -1)
						{
							return displayName.Substring(0, num).Trim();
						}
					}
				}
				catch
				{
				}
				return displayName;
			}
			return displayName;
		}

		public static bool IsDrive(string path)
		{
			if (path != null)
			{
				path = PathString.ExpandEnvironmentVariables(path);
				if (path != null)
				{
					path = path.ToLower();
					if (path.Length == 2)
					{
						return 'a' <= path[0] && path[0] <= 'z' && path[1] == ':';
					}
					if (path.Length == 3)
					{
						return 'a' <= path[0] && path[0] <= 'z' && path[1] == ':' && path[2] == '\\';
					}
				}
			}
			return false;
		}

		public static bool IsFloppyDrive(string path)
		{
			return path.Equals("A:\\", StringComparison.OrdinalIgnoreCase) || path.Equals("B:\\", StringComparison.OrdinalIgnoreCase);
		}

		public static bool IsNetwork(string path)
		{
			return path != null && path.StartsWith("\\\\");
		}

		public static bool IsNetworkServer(string path)
		{
			return path != null && path.StartsWith("\\\\") && path.IndexOf(Path.DirectorySeparatorChar, 2) == -1;
		}

		public static bool IsNetworkRootFolder(string path)
		{
			if (path != null && path.StartsWith("\\\\"))
			{
				string text = path.Substring(2);
				int num = text.IndexOf(Path.DirectorySeparatorChar);
				if (num != -1)
				{
					string text2 = text.Substring(num + 1);
					if (text2.Length > 0)
					{
						return text2.IndexOf(Path.DirectorySeparatorChar) == -1;
					}
				}
			}
			return false;
		}

		public static bool IsNamespace(string path)
		{
			return path != null && path.StartsWith("::");
		}

		public static bool IsRecycleBin(string path)
		{
			return string.Equals(path, "::{645FF040-5081-101B-9F08-00AA002F954E}", StringComparison.OrdinalIgnoreCase);
		}

		public static bool IsInternetPath(string path)
		{
			return path != null && (path.StartsWith("ftp://") || path.StartsWith("http://"));
		}

		public static bool IsExecutable(string ext)
		{
			return ext != null && ext.Length > 2 && -1 != ".COM|.EXE|.BAT|.CMD|.VBS|.VBE|.JS|.JSE|.WSF|.WSH|.MSC|.LNK".IndexOf(ext.ToUpper());
		}

		public static bool IsPureExecutable(string ext)
		{
			return ext != null && ext.Length > 2 && -1 != ".COM|.EXE|.BAT|.CMD".IndexOf(ext.ToUpper());
		}

		public static bool IsHtmlFile(string path)
		{
			string extension = PathString.GetExtension(path);
			return string.Equals(extension, ".html", StringComparison.OrdinalIgnoreCase) || string.Equals(extension, ".htm", StringComparison.OrdinalIgnoreCase);
		}

		public static bool IsGodModesRoot(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				string extension = PathString.GetExtension(path);
				if (extension.Length == 39)
				{
					Guid guid;
					return Guid.TryParse(extension.Substring(1), out guid);
				}
			}
			return false;
		}

		public static bool IsCompressedFileOrInCompressedFolder(string path, bool fValidateExistence)
		{
			if (PathString.IsCompressedFile(path))
			{
				return !fValidateExistence || File.Exists(path);
			}
			foreach (string text in PathString.CompressedFolderExts)
			{
				int num = path.IndexOf(text + "\\", StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					string path2 = path.Substring(0, num + text.Length);
					return !fValidateExistence || File.Exists(path2);
				}
			}
			return false;
		}

		public static bool IsInCompressedFolder2(string path)
		{
			return PathString.CompressedFolderExts.Any((string ext) => path.IndexOf(ext + "\\", StringComparison.OrdinalIgnoreCase) != -1);
		}

		public static bool IsCompressedFile(string path)
		{
			return PathString.CompressedFolderExts.Any((string ext) => path.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
		}

		public static bool IsLibraryItemRoot(string path)
		{
			return path.EndsWith(".library-ms", StringComparison.OrdinalIgnoreCase);
		}

		public static bool HasIcon(string ext)
		{
			return ext == ".exe" || ext == ".lnk" || ext == ".ico" || ext == ".url" || ext == ".sln" || ext == ".QTTabGroup".ToLower();
		}

		public static bool IsResolvablePath(string path)
		{
			string extension = PathString.GetExtension(path);
			return string.IsNullOrEmpty(extension) || string.Equals(extension, ".lnk", StringComparison.OrdinalIgnoreCase);
		}

		public static bool IsUnderControlPanel(string path)
		{
			return path != null && path.StartsWith("::{26EE0668-A00A-44D7-9371-BEB064C98683}");
		}

		public static bool IsUnderLibrary(string path)
		{
			return path != null && path.StartsWith("::{031E4825-7B94-4DC3-B131-E946B44C8DD5}");
		}

		public static bool CompareExtension(string path, string ext)
		{
			return path != null && path.EndsWith(ext, StringComparison.OrdinalIgnoreCase);
		}

		public static bool IsDefaultPath(string path)
		{
			return string.Equals(path, "::{52205FD8-5DFB-447D-801A-D0B52F2E83E1}", StringComparison.OrdinalIgnoreCase) || string.Equals(path, "shell:::{52205fd8-5dfb-447d-801a-d0b52f2e83e1}", StringComparison.OrdinalIgnoreCase);
		}

		public static string MakeDefaultWorkingDirectoryStr(string path)
		{
			if (PathString.IsExecutable(PathString.GetExtension(path)) && !PathString.IsNamespace(path))
			{
				string directoryName = Path.GetDirectoryName(path);
				if (directoryName != null)
				{
					return directoryName;
				}
			}
			return string.Empty;
		}

		public static List<string> MakeDriveLettersFromMask(int unitmask)
		{
			List<string> list = new List<string>();
			for (ushort num = 0; num < 26; num += 1)
			{
				if ((unitmask & 1) != 0)
				{
					list.Add(((char)(num + 65)).ToString() + ":\\");
				}
				unitmask >>= 1;
			}
			return list;
		}

		public static int GetVolumeSerialNumber(string drive)
		{
			if (!string.IsNullOrEmpty(drive))
			{
				int errorMode = PInvoke.SetErrorMode(1);
				try
				{
					StringBuilder volumeName = new StringBuilder(50);
					StringBuilder fileSystemName = new StringBuilder(50);
					int result;
					int num;
					int num2;
					if (PInvoke.GetVolumeInformation(drive, volumeName, 50, out result, out num, out num2, fileSystemName, 50))
					{
						return result;
					}
				}
				finally
				{
					PInvoke.SetErrorMode(errorMode);
				}
				return -1;
			}
			return -1;
		}

		public static string SearchResultPath
		{
			get
			{
				if (PathString.searchResult == null)
				{
					PathString.searchResult = (StringResources.LoadIndirectString("@searchfolder.dll,-30581", null, false) ?? string.Empty);
				}
				return PathString.searchResult;
			}
		}

		public static string Concatenate(IEnumerable<string> args, ArgumentConcatenationOptions options)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = "";
			if (options.HasFlag(ArgumentConcatenationOptions.CommaSeparated))
			{
				text += ",";
			}
			if (options.HasFlag(ArgumentConcatenationOptions.SpaceSeparated))
			{
				text += " ";
			}
			if (options.HasFlag(ArgumentConcatenationOptions.CRLF))
			{
				text += "\r\n";
			}
			foreach (string text2Item in args)
			{
				string text2 = text2Item;
				if (options.HasFlag(ArgumentConcatenationOptions.DoubleQuoted))
				{
					text2 = "\"" + text2 + "\"";
				}
				else if (options.HasFlag(ArgumentConcatenationOptions.SingleQuoted))
				{
					text2 = "'" + text2 + "'";
				}
				stringBuilder.Append(text2 + text);
			}
			if (stringBuilder.Length > text.Length)
			{
				return stringBuilder.ToString().Substring(0, stringBuilder.Length - text.Length);
			}
			return string.Empty;
		}

		public static IList<string> CompressedFolderExts
		{
			get
			{
				if (PathString.compressedExts == null)
				{
					PathString.compressedExts = QEnvironment.GetCompressedFolderExts();
				}
				return PathString.compressedExts;
			}
		}

		public static string GetUniversalName(string path)
		{
			int cb = 260;
			IntPtr intPtr = Marshal.AllocCoTaskMem(cb);
			int num = PInvoke.WNetGetUniversalName(path, 1, intPtr, ref cb);
			if (num == 234)
			{
				Marshal.FreeCoTaskMem(intPtr);
				intPtr = Marshal.AllocCoTaskMem(cb);
				num = PInvoke.WNetGetUniversalName(path, 1, intPtr, ref cb);
			}
			if (num == 0)
			{
				path = Marshal.PtrToStringUni(Marshal.ReadIntPtr(intPtr));
			}
			Marshal.FreeCoTaskMem(intPtr);
			return path;
		}

		public const string PATH_DEFAULTFOLDER = "::{52205FD8-5DFB-447D-801A-D0B52F2E83E1}";

		public const string PATH_MYCOMPUTER = "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}";

		public const string PATH_TRASHBIN = "::{645FF040-5081-101B-9F08-00AA002F954E}";

		public const string PATH_MYNETWORK = "::{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}";

		public const string PATH_SEARCHFOLDER = "::{9343812E-1C37-4A49-A12E-4B2D810D956B}";

		public const string PATH_LIBRARY = "::{031E4825-7B94-4DC3-B131-E946B44C8DD5}";

		public const string PATH_CONTROLPANEL = "::{26EE0668-A00A-44D7-9371-BEB064C98683}";

		public const string SHELLCOMMAND_DEFAULTFOLDER = "shell:::{52205fd8-5dfb-447d-801a-d0b52f2e83e1}";

		public const string SHELLCOMMAND_QUICKACCESS = "shell:::{679f85cb-0220-4080-b29b-5540cc05aab6}";

		public const string INDICATOR_NETWORK = "\\\\";

		public const string INDICATOR_NAMESPACE = "::";

		public const string INDICATOR_HTTP = "http://";

		public const string INDICATOR_FTP = "ftp://";

		static string searchResult;

		static string[] compressedExts;
	}
}
