using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class FileTypeCache
	{
		public static string Get(string path, bool fFolder)
		{
			if (fFolder)
			{
				if (FileTypeCache.dic.ContainsKey("folder"))
				{
					return FileTypeCache.dic["folder"];
				}
				FileTypeCache.c++;
				SHFILEINFO shfileinfo = default(SHFILEINFO);
				if (IntPtr.Zero != PInvoke.SHGetFileInfo("*", 144U, ref shfileinfo, Marshal.SizeOf<SHFILEINFO>(shfileinfo), SHGFI.TYPENAME | SHGFI.USEFILEATTRIBUTES))
				{
					FileTypeCache.dic["folder"] = shfileinfo.szTypeName;
					return shfileinfo.szTypeName;
				}
				return string.Empty;
			}
			else
			{
				string text = PathString.GetExtension(path).ToLower();
				if (FileTypeCache.dic.ContainsKey(text))
				{
					return FileTypeCache.dic[text];
				}
				FileTypeCache.c++;
				SHFILEINFO shfileinfo2 = default(SHFILEINFO);
				if (IntPtr.Zero != PInvoke.SHGetFileInfo("*" + text, 128U, ref shfileinfo2, Marshal.SizeOf<SHFILEINFO>(shfileinfo2), SHGFI.TYPENAME | SHGFI.USEFILEATTRIBUTES))
				{
					FileTypeCache.dic[text] = shfileinfo2.szTypeName;
					return shfileinfo2.szTypeName;
				}
				return string.Empty;
			}
		}

		static Dictionary<string, string> dic = new Dictionary<string, string>();

		const string folderkey = "folder";

		const uint FILE_ATTRIBUTE_NORMAL = 128U;

		const uint FILE_ATTRIBUTE_DIRECTORY = 16U;

		public static int c;
	}
}
