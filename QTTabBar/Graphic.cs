using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class Graphic
	{
		public static void InitializeImageList()
		{
			try
			{
				Graphic.imageList = new ImageList();
				Graphic.imageList.ColorDepth = ColorDepth.Depth32Bit;
				Graphic.imageList.ImageSize = Graphic.MaxSmallImageSize;
				Graphic.imageList.Images.Add("folder", Graphic.GetIcon(string.Empty, false));
				Graphic.imageList.Images.Add("noimage", Resources_Image.icoEmpty);
				Graphic.imageList.Images.Add("current", Resources_Image.menuCurrent);
				IntPtr handle = Graphic.imageList.Handle;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "Graphic.InitializeImageList");
			}
		}

		public static ImageList ImageList
		{
			get
			{
				return Graphic.imageList;
			}
		}

		public static ResourceCache<ImageStripKey, ImageStrip> ImageStripCache
		{
			get
			{
				return Graphic.imageStripCache;
			}
		}

		public static void EnsureFileOperationImageKeys()
		{
			if (!Graphic.ImageList.Images.ContainsKey("cut"))
			{
				ImageStrip imageStrip = Graphic.imageStripCache[Graphic.SelectValueByMaxScaling<ImageStripKey>(ImageStripKey.FileOperations16, ImageStripKey.FileOperations24)];
				Graphic.ImageList.Images.Add("cut", imageStrip[0]);
				Graphic.ImageList.Images.Add("copy", imageStrip[1]);
				Graphic.ImageList.Images.Add("paste", imageStrip[2]);
				Graphic.ImageList.Images.Add("properties", imageStrip[3]);
				Graphic.ImageList.Images.Add("delete", imageStrip[4]);
				Graphic.ImageList.Images.Add("folderopt", imageStrip[5]);
			}
		}

		public static void EnsureMenuImageKeys()
		{
			if (!Graphic.ImageList.Images.ContainsKey("group"))
			{
				ImageStrip imageStrip = Graphic.imageStripCache[Graphic.SelectValueByMaxScaling<ImageStripKey>(ImageStripKey.Option16, ImageStripKey.Option24)];
				ImageStrip imageStrip2 = Graphic.imageStripCache[Graphic.SelectValueByMaxScaling<ImageStripKey>(ImageStripKey.FileOperations16, ImageStripKey.FileOperations24)];
				ImageStrip imageStrip3 = Graphic.imageStripCache[Graphic.SelectValueByMaxScaling<ImageStripKey>(ImageStripKey.Monotone16, ImageStripKey.Monotone24)];
				ImageStrip imageStrip4 = Graphic.imageStripCache[Graphic.SelectValueByMaxScaling<ImageStripKey>(ImageStripKey.MonotoneNightMode16, ImageStripKey.MonotoneNightMode24)];
				Graphic.ImageList.Images.Add("navBack", imageStrip3[0]);
				Graphic.ImageList.Images.Add("navFwrd", imageStrip3[1]);
				Graphic.ImageList.Images.Add("group", imageStrip3[2]);
				Graphic.ImageList.Images.Add("recenttab", imageStrip3[3]);
				Graphic.ImageList.Images.Add("option", imageStrip3[18]);
				Graphic.ImageList.Images.Add("recentfile", imageStrip3[19]);
				Graphic.ImageList.Images.Add("navBack_N", imageStrip4[0]);
				Graphic.ImageList.Images.Add("navFwrd_N", imageStrip4[1]);
				Graphic.ImageList.Images.Add("group_N", imageStrip4[2]);
				Graphic.ImageList.Images.Add("recenttab_N", imageStrip4[3]);
				Graphic.ImageList.Images.Add("option_N", imageStrip4[18]);
				Graphic.ImageList.Images.Add("recentfile_N", imageStrip4[19]);
				Graphic.ImageList.Images.Add("keyboard", imageStrip[12]);
				Graphic.ImageList.Images.Add("help", imageStrip[17]);
				Graphic.ImageList.Images.Add("folderopt", imageStrip2[5]);
			}
		}

		public static string GetImageKey(string path, byte[] idl, string ext, string oldKey, ImageList imageList, bool fAllowSlow)
		{
			if (ShellMethods.IsIDLNullOrEmpty(idl))
			{
				using (ShellItem shellItem = new ShellItem(path, IntPtr.Zero, ResolveOption.Silent, 200))
				{
					idl = shellItem.IDL;
				}
			}
			if (string.IsNullOrEmpty(path) || ShellMethods.IsIDLNullOrEmpty(idl))
			{
				return "noimage";
			}
			bool fOverwrite = oldKey == "noimage";
			if (PathString.IsNetwork(path))
			{
				if (ext != null)
				{
					ext = ext.ToLower();
					if (ext.Length == 0)
					{
						Graphic.SetImageKey("noext", null, ext, imageList, true, fOverwrite);
						return "noext";
					}
					Graphic.SetImageKey(ext, null, ext, imageList, true, fOverwrite);
					return ext;
				}
				else
				{
					if (fAllowSlow && PathString.IsNetworkRootFolder(path))
					{
						Graphic.SetImageKey(path, idl, null, imageList, false, fOverwrite);
						return path;
					}
					using (ShellItem shellItem2 = new ShellItem("::{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}"))
					{
						Graphic.SetImageKey("mynetwork", shellItem2.IDL, null, imageList, false, fOverwrite);
					}
					return "mynetwork";
				}
			}
			else
			{
				if (PathString.IsNamespace(path))
				{
					Graphic.SetImageKey(path, idl, null, imageList, false, fOverwrite);
					return path;
				}
				if (ext != null)
				{
					ext = ext.ToLower();
					if (ext.Length == 0)
					{
						Graphic.SetImageKey("noext", null, ext, imageList, true, fOverwrite);
						return "noext";
					}
					if (PathString.HasIcon(ext))
					{
						Graphic.SetImageKey(path, idl, null, imageList, false, fOverwrite);
						return path;
					}
					Graphic.SetImageKey(ext, null, ext, imageList, true, fOverwrite);
					return ext;
				}
				else
				{
					if (PathString.IsInternetPath(path))
					{
						return "folder";
					}
					if (PathString.IsGodModesRoot(path))
					{
						Graphic.SetImageKey(path, idl, null, imageList, false, fOverwrite);
						return path;
					}
					try
					{
						if (path.Contains("&") && !ShellMethods.IsIDLNullOrEmpty(idl))
						{
							using (ShellItem shellItem3 = new ShellItem(idl, false))
							{
								if (!shellItem3.IsFileSystem)
								{
									Graphic.SetImageKey("::{9343812E-1C37-4A49-A12E-4B2D810D956B}", idl, null, imageList, false, fOverwrite);
									return "::{9343812E-1C37-4A49-A12E-4B2D810D956B}";
								}
							}
						}
						DirectoryInfo directoryInfo = new DirectoryInfo(path);
						if (directoryInfo.Exists)
						{
							FileAttributes attributes = directoryInfo.Attributes;
							if ((attributes & FileAttributes.Offline) == (FileAttributes)0 && ((attributes & FileAttributes.System) != (FileAttributes)0 || (attributes & FileAttributes.ReadOnly) != (FileAttributes)0))
							{
								Graphic.SetImageKey(path, idl, null, imageList, false, fOverwrite);
								return path;
							}
							return "folder";
						}
						else
						{
							FileInfo fileInfo = new FileInfo(path);
							if (fileInfo.Exists)
							{
								ext = PathString.GetExtension(path).ToLower();
								if (ext.Length == 0)
								{
									Graphic.SetImageKey("noext", null, ext, imageList, true, fOverwrite);
									return "noext";
								}
								if ((fileInfo.Attributes & FileAttributes.Offline) == (FileAttributes)0 && PathString.HasIcon(ext))
								{
									Graphic.SetImageKey(path, idl, null, imageList, false, fOverwrite);
									return path;
								}
								Graphic.SetImageKey(ext, null, ext, imageList, true, fOverwrite);
								return ext;
							}
							else
							{
								if (PathString.IsInCompressedFolder2(path))
								{
									return "folder";
								}
								string text = path + Graphic.GetIDLHashStr(idl);
								Graphic.SetImageKey(text, idl, null, imageList, false, fOverwrite);
								return text;
							}
						}
					}
					catch
					{
					}
					return "noimage";
				}
			}
		}

		public static string EnsureImageKeyFromIconResource(string iconResource, ImageList imageList)
		{
			if (!imageList.Images.ContainsKey(iconResource))
			{
				Icon icon = Graphic.LoadIconFromResource(iconResource);
				if (icon != null)
				{
					imageList.Images.Add(iconResource, icon);
				}
			}
			return iconResource;
		}

		static void SetImageKey(string key, byte[] idl, string ext, ImageList imageList, bool fExt, bool fOverwrite)
		{
			if (fOverwrite)
			{
				int num = imageList.Images.IndexOfKey(key);
				if (num != -1)
				{
					imageList.Images.SetKeyName(num, "removedImageKey");
				}
			}
			if (fOverwrite || !imageList.Images.ContainsKey(key))
			{
				if (fExt)
				{
					imageList.Images.Add(key, Graphic.GetIcon(ext, true));
					return;
				}
				imageList.Images.Add(key, Graphic.GetIcon(null, idl, SHIL.SMALL));
			}
		}

		public static string GetIDLHashStr(byte[] idl)
		{
			string result;
			using (MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider())
			{
				byte[] array = md5CryptoServiceProvider.ComputeHash(idl);
				StringBuilder stringBuilder = new StringBuilder(array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					stringBuilder.Append(array[i].ToString("X2"));
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		public static void UpdateImageList(IntPtr pidl)
		{
			string path = ShellMethods.GetPath(pidl);
			if (!string.IsNullOrEmpty(path) && Graphic.ImageList.Images.ContainsKey(path))
			{
				using (ShellItem shellItem = new ShellItem(path))
				{
					if (shellItem.Available)
					{
						Graphic.GetImageKey(path, shellItem.IDL, null, "noimage", Graphic.ImageList, false);
					}
				}
			}
		}

		public static Bitmap GetImage(string path, byte[] idl, SHIL imageSize)
		{
			IntPtr hicon = Graphic.getHIcon(path, idl, imageSize, path != null && path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase));
			if (hicon != IntPtr.Zero)
			{
				Bitmap result = Icon.FromHandle(hicon).ToBitmap();
				PInvoke.DestroyIcon(hicon);
				return result;
			}
			return null;
		}

		public static Icon GetIcon(string path, byte[] idl, SHIL imageSize)
		{
			IntPtr hicon = Graphic.getHIcon(path, idl, imageSize, path != null && path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase));
			if (hicon != IntPtr.Zero)
			{
				return Icon.FromHandle(hicon);
			}
			return Resources_Image.icoEmpty;
		}

		public static Icon GetIcon(string path, bool fExtension)
		{
			SHFILEINFO shfileinfo = default(SHFILEINFO);
			if (fExtension)
			{
				if (path.Length == 0)
				{
					path = ".*";
				}
				if (IntPtr.Zero != PInvoke.SHGetFileInfo("*" + path, 128U, ref shfileinfo, Marshal.SizeOf<SHFILEINFO>(shfileinfo), SHGFI.ICON | SHGFI.SMALLICON | SHGFI.USEFILEATTRIBUTES) && shfileinfo.hIcon != IntPtr.Zero)
				{
					return Icon.FromHandle(shfileinfo.hIcon);
				}
			}
			else if (path.Length == 0)
			{
				if (IntPtr.Zero != PInvoke.SHGetFileInfo(string.Empty, 0U, ref shfileinfo, Marshal.SizeOf<SHFILEINFO>(shfileinfo), SHGFI.ICON | SHGFI.SMALLICON) && shfileinfo.hIcon != IntPtr.Zero)
				{
					return Icon.FromHandle(shfileinfo.hIcon);
				}
			}
			else
			{
				if (PathString.IsNamespace(path))
				{
					using (ShellItem shellItem = new ShellItem(path))
					{
						if (shellItem.Available && IntPtr.Zero != PInvoke.SHGetFileInfo(shellItem.PIDL, 0U, ref shfileinfo, Marshal.SizeOf<SHFILEINFO>(shfileinfo), SHGFI.ICON | SHGFI.SMALLICON | SHGFI.PIDL) && shfileinfo.hIcon != IntPtr.Zero)
						{
							return Icon.FromHandle(shfileinfo.hIcon);
						}
						goto IL_162;
					}
				}
				if (IntPtr.Zero != PInvoke.SHGetFileInfo(path, 0U, ref shfileinfo, Marshal.SizeOf<SHFILEINFO>(shfileinfo), SHGFI.ICON | SHGFI.SMALLICON) && shfileinfo.hIcon != IntPtr.Zero)
				{
					return Icon.FromHandle(shfileinfo.hIcon);
				}
			}
			IL_162:
			return Resources_Image.icoEmpty;
		}

		public static Bitmap CreateStackIconImage(IntPtr pidlFolder, List<IntPtr> lstPidlChildren)
		{
			Bitmap bitmap = new Bitmap(48, 48);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				int num = Math.Min(5, lstPidlChildren.Count - 1);
				for (int i = num; i > -1; i--)
				{
					using (ShellItem shellItem = new ShellItem(pidlFolder, lstPidlChildren[i]))
					{
						using (Bitmap image = Graphic.GetImage(null, shellItem.IDL, SHIL.EXTRALARGE))
						{
							if (image != null)
							{
								graphics.DrawImage(image, new Rectangle((num - i) * 2, (num - i) * 2, 48 - num * 2, 48 - num * 2), new Rectangle(0, 0, 48, 48), GraphicsUnit.Pixel);
							}
						}
					}
				}
			}
			return bitmap;
		}

		static IntPtr getHIcon(string path, byte[] idl, SHIL imageSize, bool fLink)
		{
			SHFILEINFO shfileinfo = default(SHFILEINFO);
			int cbSizeFileInfo = Marshal.SizeOf(typeof(SHFILEINFO));
			SHGFI shgfi = SHGFI.LARGEICON;
			if (imageSize == SHIL.SMALL)
			{
				shgfi = SHGFI.SMALLICON;
			}
			if (fLink && (imageSize == SHIL.LARGE || imageSize == SHIL.SMALL))
			{
				shgfi |= SHGFI.ICON;
			}
			IntPtr intPtr;
			if (idl == null)
			{
				intPtr = PInvoke.SHGetFileInfo(path, 0U, ref shfileinfo, cbSizeFileInfo, SHGFI.SYSICONINDEX | shgfi);
			}
			else
			{
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					intPtr = PInvoke.SHGetFileInfo(shellItem.PIDL, 0U, ref shfileinfo, cbSizeFileInfo, SHGFI.SYSICONINDEX | SHGFI.PIDL | shgfi);
				}
			}
			if (intPtr != IntPtr.Zero)
			{
				IntPtr intPtr2;
				if (imageSize == SHIL.LARGE || imageSize == SHIL.SMALL)
				{
					if (fLink)
					{
						return shfileinfo.hIcon;
					}
					return PInvoke.ImageList_GetIcon(intPtr, shfileinfo.iIcon, 0);
				}
				else if (MCR.SUCCEEDED(PInvoke.SHGetImageList(imageSize, COMGUIDS.IID_IImageList, out intPtr2)) && intPtr2 != IntPtr.Zero)
				{
					try
					{
						return PInvoke.ImageList_GetIcon(intPtr2, shfileinfo.iIcon, 0);
					}
					finally
					{
						Marshal.Release(intPtr2);
					}
				}
			}
			return IntPtr.Zero;
		}

		public static Icon LoadIconFromResource(string iconResource)
		{
			string lpszFile;
			int nIconIndex;
			if (Graphic.TryParseIconResourceToPathIndex(iconResource, out lpszFile, out nIconIndex))
			{
				IntPtr[] array = new IntPtr[1];
				PInvoke.ExtractIconEx(lpszFile, nIconIndex, null, array, 1);
				if (array[0] != IntPtr.Zero)
				{
					return Icon.FromHandle(array[0]);
				}
			}
			return null;
		}

		public static IntPtr LoadIconFromResource(string iconResource, int preferredSize)
		{
			string text;
			int index;
			if (Graphic.TryParseIconResourceToPathIndex(iconResource, out text, out index))
			{
				if (PathString.CompareExtension(text, ".ico"))
				{
					try
					{
						bool flag = false;
						if (preferredSize == 24)
						{
							preferredSize = 48;
							flag = true;
						}
						using (Icon icon = new Icon(PathString.ExpandEnvironmentVariables(text), new Size(preferredSize, preferredSize)))
						{
							if (flag)
							{
								using (Bitmap bitmap = new Bitmap(24, 24))
								{
									using (Graphics graphics = Graphics.FromImage(bitmap))
									{
										graphics.DrawIcon(icon, new Rectangle(0, 0, 24, 24));
										return bitmap.GetHicon();
									}
								}
							}
							return PInvoke.DuplicateIcon(IntPtr.Zero, icon.Handle);
						}
					}
					catch
					{
						return IntPtr.Zero;
					}
				}
				return Graphic.LoadIconFromResourceCore(text, index, preferredSize);
			}
			return IntPtr.Zero;
		}

		public static Bitmap LoadIconFromPath(byte[] idl, int preferredSize, bool fUseDefaultIconOnFail = true, bool fIsFile = false)
		{
			if (preferredSize <= 48)
			{
				SHFILEINFO shfileinfo = default(SHFILEINFO);
				IntPtr value;
				if (!ShellMethods.IsIDLNullOrEmpty(idl))
				{
					using (ShellItem shellItem = new ShellItem(idl, false))
					{
						value = PInvoke.SHGetFileInfo(shellItem.PIDL, 0U, ref shfileinfo, Marshal.SizeOf<SHFILEINFO>(shfileinfo), SHGFI.SYSICONINDEX | SHGFI.PIDL);
						goto IL_7A;
					}
				}
				if (!fUseDefaultIconOnFail)
				{
					return null;
				}
				value = PInvoke.SHGetFileInfo(fIsFile ? "*." : string.Empty, 0U, ref shfileinfo, Marshal.SizeOf<SHFILEINFO>(shfileinfo), fIsFile ? (SHGFI.SYSICONINDEX | SHGFI.USEFILEATTRIBUTES) : SHGFI.SYSICONINDEX);
				IL_7A:
				IntPtr intPtr;
				if (value != IntPtr.Zero && MCR.SUCCEEDED(PInvoke.SHGetImageList(Graphic.sizeToSHIL(preferredSize), COMGUIDS.IID_IImageList, out intPtr)) && intPtr != IntPtr.Zero)
				{
					IntPtr intPtr2 = IntPtr.Zero;
					try
					{
						intPtr2 = PInvoke.ImageList_GetIcon(intPtr, shfileinfo.iIcon, 0);
						if (intPtr2 != IntPtr.Zero)
						{
							return Icon.FromHandle(intPtr2).ToBitmap().EnsureSize(preferredSize);
						}
					}
					finally
					{
						Marshal.Release(intPtr);
						if (intPtr2 != IntPtr.Zero)
						{
							PInvoke.DestroyIcon(intPtr2);
						}
					}
				}
			}
			using (ShellItem shellItem2 = new ShellItem(idl, false))
			{
				IShellItemImageFactory shellItemImageFactory = shellItem2.ComObject as IShellItemImageFactory;
				IntPtr hbmp;
				if (shellItemImageFactory != null && MCR.SUCCEEDED(shellItemImageFactory.GetImage(new Size(preferredSize, preferredSize), SIIGBF.SIIGBF_BIGGERSIZEOK | SIIGBF.SIIGBF_ICONONLY, out hbmp)))
				{
					return Graphic.ConvertPixelByPixel(hbmp);
				}
			}
			return null;
		}

		static SHIL sizeToSHIL(int size)
		{
			if (size <= 16)
			{
				return SHIL.SMALL;
			}
			if (size <= 32)
			{
				return SHIL.LARGE;
			}
			if (size <= 48)
			{
				return SHIL.EXTRALARGE;
			}
			return SHIL.JUMBO;
		}

		unsafe static Bitmap ConvertPixelByPixel(IntPtr hbmp)
		{
			DIBSECTION dibsection = default(DIBSECTION);
			if (PInvoke.GetObjectDIBSection(hbmp, Marshal.SizeOf<DIBSECTION>(dibsection), ref dibsection) != 0)
			{
				int bmWidth = dibsection.dsBm.bmWidth;
				int bmHeight = dibsection.dsBm.bmHeight;
				Bitmap bitmap = new Bitmap(bmWidth, bmHeight, PixelFormat.Format32bppArgb);
				RGBQUAD* ptr = (RGBQUAD*)((void*)dibsection.dsBm.bmBits);
				for (int i = 0; i < dibsection.dsBmih.biWidth; i++)
				{
					for (int j = 0; j < dibsection.dsBmih.biHeight; j++)
					{
						int num = j * dibsection.dsBmih.biWidth + i;
						if (ptr[num].rgbReserved != 0)
						{
							bitmap.SetPixel(i, bmHeight - j - 1, Color.FromArgb((int)ptr[num].rgbReserved, (int)ptr[num].rgbRed, (int)ptr[num].rgbGreen, (int)ptr[num].rgbBlue));
						}
					}
				}
				return bitmap;
			}
			return null;
		}

		unsafe static IntPtr LoadIconFromResourceCore(string path, int index, int preferredSize)
		{
			int errorMode = PInvoke.SetErrorMode(1);
			try
			{
				IntPtr intPtr = PInvoke.LoadLibraryEx(PathString.ExpandEnvironmentVariables(path), IntPtr.Zero, 34);
				if (intPtr != IntPtr.Zero)
				{
					ExtractIconData* ptr = stackalloc ExtractIconData[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(ExtractIconData))];
					ptr->Index = index;
					ptr->counter = 0;
					try
					{
						EnumResNameProc enumResNameProc = new EnumResNameProc(Graphic.enumResourceNames_LoadResourceAt);
						PInvoke.EnumResourceNames(intPtr, (IntPtr)14, enumResNameProc, (void*)ptr);
						GC.KeepAlive(enumResNameProc);
						if (index == ptr->counter && ptr->fSuccess)
						{
							if (ptr->fID)
							{
								IntPtr intPtr2 = PInvoke.LoadImage(intPtr, MCR.MAKEINTRESOURCE(ptr->ID), 1, preferredSize, preferredSize, 0);
								if (intPtr2 != IntPtr.Zero)
								{
									return intPtr2;
								}
							}
							else
							{
								IntPtr intPtr3 = PInvoke.LoadImage(intPtr, ptr->pszName, 1, preferredSize, preferredSize, 0);
								if (intPtr3 != IntPtr.Zero)
								{
									return intPtr3;
								}
							}
						}
						IntPtr[] array = new IntPtr[1];
						if (preferredSize >= 32 && 1 == ((preferredSize >= 32) ? PInvoke.ExtractIconEx(path, index, array, null, 1) : PInvoke.ExtractIconEx(path, index, null, array, 1)))
						{
							return array[0];
						}
					}
					finally
					{
						PInvoke.FreeLibrary(intPtr);
						if (ptr->pszName != IntPtr.Zero)
						{
							Marshal.FreeCoTaskMem(ptr->pszName);
						}
					}
				}
			}
			finally
			{
				PInvoke.SetErrorMode(errorMode);
			}
			return IntPtr.Zero;
		}

		unsafe static bool enumResourceNames_LoadResourceAt(IntPtr hModule, IntPtr lpszType, IntPtr lpszName, void* lParam)
		{
			if (((ExtractIconData*)lParam)->Index == ((ExtractIconData*)lParam)->counter)
			{
				((ExtractIconData*)lParam)->fSuccess = true;
				((ExtractIconData*)lParam)->fID = MCR.IS_INTRESOURCE(lpszName);
				if (((ExtractIconData*)lParam)->fID)
				{
					((ExtractIconData*)lParam)->ID = (int)lpszName;
				}
				else
				{
					((ExtractIconData*)lParam)->pszName = Marshal.StringToCoTaskMemUni(Marshal.PtrToStringUni(lpszName));
				}
				return false;
			}
			((ExtractIconData*)lParam)->counter = ((ExtractIconData*)lParam)->counter + 1;
			return true;
		}

		public static bool TryParseIconResourceToPathIndex(string iconResource, out string path, out int index)
		{
			path = null;
			index = -1;
			if (iconResource != null)
			{
				string[] array = iconResource.Split(new string[]
				{
					"\", ",
					"\""
				}, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length != 0 && !string.IsNullOrWhiteSpace(array[0]))
				{
					path = array[0];
					index = 0;
					if (array.Length > 1)
					{
						int.TryParse(array[1], out index);
					}
					return true;
				}
			}
			return false;
		}

		public static string MakeIconResourceString(string path, int index)
		{
			return "\"" + path + "\", " + index.ToString();
		}

		public static IList<IntPtr> LoadAllIconsFromResource(string path, int preferredSize)
		{
			List<IntPtr> list = new List<IntPtr>();
			if (PathString.CompareExtension(path, ".ico"))
			{
				IntPtr intPtr = Graphic.LoadIconFromResource(path, preferredSize);
				if (intPtr != IntPtr.Zero)
				{
					list.Add(intPtr);
				}
				return list;
			}
			int errorMode = PInvoke.SetErrorMode(1);
			try
			{
				IntPtr intPtr2 = PInvoke.LoadLibraryEx(PathString.ExpandEnvironmentVariables(path), IntPtr.Zero, 34);
				if (intPtr2 != IntPtr.Zero)
				{
					try
					{
						Graphic.extractIconDataList = new List<ExtractIconData>();
						EnumResNameProc enumResNameProc = new EnumResNameProc(Graphic.enumResourceNames_LoadAllResources);
						PInvoke.EnumResourceNames(intPtr2, (IntPtr)14, enumResNameProc, null);
						GC.KeepAlive(enumResNameProc);
						foreach (ExtractIconData extractIconData in Graphic.extractIconDataList)
						{
							if (extractIconData.fID)
							{
								IntPtr intPtr3 = PInvoke.LoadImage(intPtr2, MCR.MAKEINTRESOURCE(extractIconData.ID), 1, preferredSize, preferredSize, 0);
								if (intPtr3 != IntPtr.Zero)
								{
									list.Add(intPtr3);
								}
							}
							else if (extractIconData.pszName != IntPtr.Zero)
							{
								IntPtr intPtr4 = PInvoke.LoadImage(intPtr2, extractIconData.pszName, 1, preferredSize, preferredSize, 0);
								if (intPtr4 != IntPtr.Zero)
								{
									list.Add(intPtr4);
								}
								Marshal.FreeCoTaskMem(extractIconData.pszName);
							}
						}
					}
					finally
					{
						PInvoke.FreeLibrary(intPtr2);
					}
				}
			}
			finally
			{
				PInvoke.SetErrorMode(errorMode);
			}
			return list;
		}

		unsafe static bool enumResourceNames_LoadAllResources(IntPtr hModule, IntPtr lpszType, IntPtr lpszName, void* lParam)
		{
			ExtractIconData extractIconData = new ExtractIconData
			{
				fID = MCR.IS_INTRESOURCE(lpszName)
			};
			if (extractIconData.fID)
			{
				extractIconData.ID = (int)lpszName;
			}
			else
			{
				extractIconData.pszName = Marshal.StringToCoTaskMemUni(Marshal.PtrToStringUni(lpszName));
			}
			Graphic.extractIconDataList.Add(extractIconData);
			return true;
		}

		public static Bitmap CreateInvertImage(Image img)
		{
			Bitmap bitmap = new Bitmap(img.Width, img.Height, PixelFormat.Format32bppArgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				ColorMatrix colorMatrix = new ColorMatrix();
				colorMatrix.Matrix00 = (colorMatrix.Matrix11 = (colorMatrix.Matrix22 = -1f));
				colorMatrix.Matrix33 = (colorMatrix.Matrix40 = (colorMatrix.Matrix41 = (colorMatrix.Matrix42 = (colorMatrix.Matrix44 = 1f))));
				using (ImageAttributes imageAttributes = new ImageAttributes())
				{
					imageAttributes.SetColorMatrix(colorMatrix);
					graphics.DrawImage(img, new Rectangle(0, 0, img.Width, img.Height), 0, 0, img.Width, img.Height, GraphicsUnit.Pixel, imageAttributes);
				}
			}
			return bitmap;
		}

		public static string GetImagesSupportedByGDIPlus()
		{
			if (Graphic.imagesSupportedByGDIPlus == null)
			{
				ImageCodecInfo[] imageDecoders = ImageCodecInfo.GetImageDecoders();
				StringBuilder stringBuilder = new StringBuilder();
				foreach (ImageCodecInfo imageCodecInfo in imageDecoders)
				{
					stringBuilder.Append(imageCodecInfo.FilenameExtension + ";");
				}
				Graphic.imagesSupportedByGDIPlus = stringBuilder.ToString().ToLower().Replace("*", string.Empty).Replace(".ico;", string.Empty);
			}
			return Graphic.imagesSupportedByGDIPlus;
		}

		public static IntPtr CreateCursor(Bitmap bmpColor, int xHotSpot = 0, int yHotSpot = 0)
		{
			IntPtr result;
			using (Bitmap bitmap = new Bitmap(32, 32))
			{
				ICONINFO iconinfo = new ICONINFO
				{
					fIcon = false,
					xHotspot = xHotSpot,
					yHotspot = yHotSpot,
					hbmColor = bmpColor.GetHbitmap(),
					hbmMask = bitmap.GetHbitmap()
				};
				try
				{
					result = PInvoke.CreateIconIndirect(ref iconinfo);
				}
				finally
				{
					if (iconinfo.hbmColor != IntPtr.Zero)
					{
						PInvoke.DeleteObject(iconinfo.hbmColor);
					}
					if (iconinfo.hbmMask != IntPtr.Zero)
					{
						PInvoke.DeleteObject(iconinfo.hbmMask);
					}
				}
			}
			return result;
		}

		public static Color InvertColor(Color clr)
		{
			return Color.FromArgb(clr.ToArgb() ^ 16777215);
		}

		public static bool IsTransParentColor(Color clr)
		{
			return clr.A == 0;
		}

		public static Color MakeModColor(Color clr)
		{
			float num = 0.875f;
			return Color.FromArgb((int)((float)(byte.MaxValue - clr.R) * num) + (int)clr.R, (int)((float)(byte.MaxValue - clr.G) * num) + (int)clr.G, (int)((float)(byte.MaxValue - clr.B) * num) + (int)clr.B);
		}

		public static Color Blend(Color colorDest, Color colorSource)
		{
			return Color.FromArgb((int)(colorDest.R * (byte.MaxValue - colorSource.A) / byte.MaxValue + colorSource.R * colorSource.A / byte.MaxValue), (int)(colorDest.G * (byte.MaxValue - colorSource.A) / byte.MaxValue + colorSource.G * colorSource.A / byte.MaxValue), (int)(colorDest.B * (byte.MaxValue - colorSource.A) / byte.MaxValue + colorSource.B * colorSource.A / byte.MaxValue));
		}

		public static Color BlendRGB(Color c1, Color c2)
		{
			return Color.FromArgb((int)(c1.R * c1.A + c2.R * c2.A) / 510, (int)(c1.G * c1.A + c2.G * c2.A) / 510, (int)(c1.B * c1.A + c2.B * c2.A) / 510);
		}

		public static int BlendRGB(int color1, int color2)
		{
			return ((color1 & 16711680) + (color2 & 16711680)) / 2 | ((color1 & 65280) + (color2 & 65280)) / 2 | ((color1 & 255) + (color2 & 255)) / 2;
		}

		public static Color BlendCMY(Color color1, Color color2)
		{
			int num = (int)(byte.MaxValue - color1.R);
			int num2 = (int)(byte.MaxValue - color1.G);
			int num3 = (int)(byte.MaxValue - color1.B);
			int num4 = (int)(byte.MaxValue - color2.R);
			int num5 = (int)(byte.MaxValue - color2.G);
			int num6 = (int)(byte.MaxValue - color2.B);
			int num7 = Math.Min(num + num4, 255);
			int num8 = Math.Min(num2 + num5, 255);
			int num9 = Math.Min(num3 + num6, 255);
			return Color.FromArgb(255 - num7, 255 - num8, 255 - num9);
		}

		public static int BlendCMY(int color1, int color2)
		{
			int num = 255 - (color1 & 255);
			int num2 = 255 - ((color1 & 65280) >> 8);
			int num3 = 255 - ((color1 & 16711680) >> 16);
			int num4 = 255 - (color2 & 255);
			int num5 = 255 - ((color2 & 65280) >> 8);
			int num6 = 255 - ((color2 & 16711680) >> 16);
			int num7 = Math.Min(num + num4, 255);
			int num8 = Math.Min(num2 + num5, 255);
			int num9 = Math.Min(num3 + num6, 255);
			return 255 - num7 | 255 - num8 << 8 | 255 - num9 << 16;
		}

		public static bool DistinctColors(int color, int backColor)
		{
			return Math.Abs(ColorTranslator.FromWin32(color).GetBrightness() - ColorTranslator.FromWin32(backColor).GetBrightness()) > 0.15f;
		}

		public static bool IsColorBrightEnough(Color color)
		{
			return color.GetBrightness() > 0.7f;
		}

		public static Color Diff(Color c1, Color c2)
		{
			return Color.FromArgb(Math.Max(0, (int)(c1.R - c2.R)), Math.Max(0, (int)(c1.G - c2.G)), Math.Max(0, (int)(c1.B - c2.B)));
		}

		public static void DrawImageWithSizingMargin(Bitmap bmp, Graphics g, Padding sizingMargin, Rectangle rctDestination)
		{
			int left = sizingMargin.Left;
			int top = sizingMargin.Top;
			int right = sizingMargin.Right;
			int bottom = sizingMargin.Bottom;
			int vertical = sizingMargin.Vertical;
			int horizontal = sizingMargin.Horizontal;
			Rectangle[] array = new Rectangle[]
			{
				new Rectangle(rctDestination.X, rctDestination.Y, left, top),
				new Rectangle(rctDestination.X + left, rctDestination.Y, rctDestination.Width - horizontal, top),
				new Rectangle(rctDestination.Right - right, rctDestination.Y, right, top),
				new Rectangle(rctDestination.X, rctDestination.Y + top, left, rctDestination.Height - vertical),
				new Rectangle(rctDestination.X + left, rctDestination.Y + top, rctDestination.Width - horizontal, rctDestination.Height - vertical),
				new Rectangle(rctDestination.Right - right, rctDestination.Y + top, right, rctDestination.Height - vertical),
				new Rectangle(rctDestination.X, rctDestination.Bottom - bottom, left, bottom),
				new Rectangle(rctDestination.X + left, rctDestination.Bottom - bottom, rctDestination.Width - horizontal, bottom),
				new Rectangle(rctDestination.Right - right, rctDestination.Bottom - bottom, right, bottom)
			};
			Rectangle[] array2 = new Rectangle[9];
			int width = bmp.Width;
			int height = bmp.Height;
			array2[0] = new Rectangle(0, 0, left, top);
			array2[1] = new Rectangle(left, 0, width - horizontal, top);
			array2[2] = new Rectangle(width - right, 0, right, top);
			array2[3] = new Rectangle(0, top, left, height - vertical);
			array2[4] = new Rectangle(left, top, width - horizontal, height - vertical);
			array2[5] = new Rectangle(width - right, top, right, height - vertical);
			array2[6] = new Rectangle(0, height - bottom, left, bottom);
			array2[7] = new Rectangle(left, height - bottom, width - horizontal, bottom);
			array2[8] = new Rectangle(width - right, height - bottom, right, bottom);
			InterpolationMode interpolationMode = g.InterpolationMode;
			PixelOffsetMode pixelOffsetMode = g.PixelOffsetMode;
			g.InterpolationMode = InterpolationMode.NearestNeighbor;
			g.PixelOffsetMode = PixelOffsetMode.HighQuality;
			for (int i = 0; i < 9; i++)
			{
				g.DrawImage(bmp, array[i], array2[i], GraphicsUnit.Pixel);
			}
			g.InterpolationMode = interpolationMode;
			g.PixelOffsetMode = pixelOffsetMode;
		}

		public static void DrawImage(Bitmap bmp, Graphics g, Rectangle rctTarget)
		{
			Size size = bmp.Size;
			Rectangle destRect = new Rectangle(rctTarget.X + (rctTarget.Width - size.Width) / 2, rctTarget.Y + (rctTarget.Height - size.Height) / 2, size.Width, size.Height);
			g.DrawImage(bmp, destRect, new Rectangle(Point.Empty, size), GraphicsUnit.Pixel);
		}

		public static void DrawDriveLetter(Graphics g, string str, Font fnt, Rectangle rctDriveInit, bool fSelected, TextFormatFlags formatFlags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter)
		{
			Rectangle bounds = rctDriveInit;
			Color foreColor = Graphic.MakeModColor(fSelected ? Config.TabTextShadowActiveColor : Config.TabTextShadowInactiveColor);
			int[][] array = new int[8][];
			int num = 0;
			int[] array2 = new int[2];
			array2[0] = 1;
			array[num] = array2;
			int num2 = 1;
			int[] array3 = new int[2];
			array3[0] = -2;
			array[num2] = array3;
			array[2] = new int[]
			{
				1,
				-1
			};
			array[3] = new int[]
			{
				0,
				2
			};
			int num3 = 4;
			int[] array4 = new int[2];
			array4[0] = 1;
			array[num3] = array4;
			array[5] = new int[]
			{
				0,
				-2
			};
			int num4 = 6;
			int[] array5 = new int[2];
			array5[0] = -2;
			array[num4] = array5;
			array[7] = new int[]
			{
				0,
				2
			};
			int[][] array6 = array;
			for (int i = 0; i < 8; i++)
			{
				bounds.Offset(array6[i][0], array6[i][1]);
				TextRenderer.DrawText(g, str, fnt, bounds, foreColor, formatFlags);
			}
			TextRenderer.DrawText(g, str, fnt, rctDriveInit, fSelected ? Config.TabTextActiveColor : Config.TabTextInactiveColor, formatFlags);
		}

		public static SizeF MeasureText(string str, Graphics g, Font font, bool fGDIRendering = false)
		{
			if (str == null)
			{
				str = string.Empty;
			}
			if (fGDIRendering)
			{
				return TextRenderer.MeasureText(g, str, font, new Size(int.MaxValue, int.MaxValue), TabDrawingHelper.GDITextFormatFlags);
			}
			SizeF result = SizeF.Empty;
			CharacterRange[] measurableCharacterRanges = new CharacterRange[]
			{
				new CharacterRange(0, str.Length)
			};
			using (StringFormat stringFormat = new StringFormat())
			{
				stringFormat.FormatFlags |= (StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap | StringFormatFlags.LineLimit | StringFormatFlags.NoClip);
				if (QEnvironment.RightToLeft ^ Config.Bool(Scts.ReverseRTLTabBar))
				{
					stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
				}
				stringFormat.SetMeasurableCharacterRanges(measurableCharacterRanges);
				RectangleF layoutRect = new RectangleF(0f, 0f, 512f, 50f);
				Region[] array = g.MeasureCharacterRanges(str, font, layoutRect, stringFormat);
				if (array.Length != 0 && array[0] != null)
				{
					result = array[0].GetBounds(g).Size;
					result.Width += 6f;
				}
				foreach (Region region in array)
				{
					if (region != null)
					{
						region.Dispose();
					}
				}
			}
			return result;
		}

		public static void DrawTextWithShadow(Graphics g, string str, Font font, Rectangle rct, Color colorFore, Color colorBack, Color colorBack2, TextFormatFlags formatFlags)
		{
			Rectangle bounds = rct;
			int[][] array = new int[8][];
			int num = 0;
			int[] array2 = new int[2];
			array2[0] = 1;
			array[num] = array2;
			int num2 = 1;
			int[] array3 = new int[2];
			array3[0] = -2;
			array[num2] = array3;
			array[2] = new int[]
			{
				1,
				-1
			};
			array[3] = new int[]
			{
				0,
				2
			};
			int num3 = 4;
			int[] array4 = new int[2];
			array4[0] = 1;
			array[num3] = array4;
			array[5] = new int[]
			{
				0,
				-2
			};
			int num4 = 6;
			int[] array5 = new int[2];
			array5[0] = -2;
			array[num4] = array5;
			array[7] = new int[]
			{
				0,
				2
			};
			int[][] array6 = array;
			for (int i = 0; i < 8; i++)
			{
				rct.Offset(array6[i][0], array6[i][1]);
				TextRenderer.DrawText(g, str, font, rct, colorBack, colorBack2, formatFlags);
			}
			TextRenderer.DrawText(g, str, font, bounds, colorFore, colorBack2, formatFlags);
		}

		public static Font CreateDefaultFont()
		{
			try
			{
				float emSize = Config.StringToSingle(StringResources.Global.DefaultFont[1], 9f);
				return new Font(QEnvironment.DefaultFontName, emSize, FontStyle.Regular, GraphicsUnit.Point, 0);
			}
			catch (Exception)
			{
			}
			return null;
		}

		public static Font CreateDefaultFont(float point, FontStyle style = FontStyle.Regular)
		{
			try
			{
				return new Font(QEnvironment.DefaultFontName, point, style, GraphicsUnit.Point, 0);
			}
			catch (Exception)
			{
			}
			return null;
		}

		public static Font CreateMenuFont()
		{
			try
			{
				if (!string.IsNullOrWhiteSpace(Config.MenuFontName) && Config.MenuFontSize > 0f)
				{
					return new Font(Config.MenuFontName, Config.MenuFontSize, (FontStyle)Config.MenuFontStyle);
				}
			}
			catch (Exception)
			{
			}
			return null;
		}

		public static void DrawGroupColor(Graphics g, Rectangle rctItem, bool fSelected, int color, bool fMenu = true, bool fClassic = false, float scaling = 1f)
		{
			int num = Graphic.ScaleBy(scaling, 12);
			Color color2 = ColorTranslator.FromWin32(color);
			int num2 = Config.Get(Scts.TabGroupColor);
			if (num2 == 0 || fMenu)
			{
				Rectangle rct = rctItem;
				if (!fMenu)
				{
					rct.Width = (rct.Height = (int)((float)Graphic.GetSmallIconSize(scaling).Width * 1.6f));
					rct.Y = rctItem.Y + (rctItem.Height - rct.Height) / 2;
				}
				rct.X += 2;
				rct.Width = rct.Height;
				if ((fMenu && QEnvironment.RightToLeft) || (!fMenu && (QEnvironment.RightToLeft ^ Config.Bool(Scts.ReverseRTLTabBar))))
				{
					rct = rct.TranslateWorld(rctItem, true);
				}
				Graphic.DrawImageByColor(g, rct, color2, ToolStripRendererHelper.ImageCache[BmpCacheKey.GroupBackground]);
				return;
			}
			if (num2 == 1 && !fClassic)
			{
				using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(fSelected ? 255 : 192, color2)))
				{
					g.DrawLine(SystemPens.ControlDarkDark, new Point(rctItem.X, rctItem.Y), new Point(rctItem.Right, rctItem.Y));
					g.DrawLine(SystemPens.ControlDarkDark, new Point(rctItem.X, rctItem.Y), new Point(rctItem.X, rctItem.Bottom - 1));
					g.DrawLine(SystemPens.ControlDarkDark, new Point(rctItem.Right, rctItem.Y), new Point(rctItem.Right, rctItem.Bottom - 1));
					Rectangle rect = new Rectangle(rctItem.X + 1, rctItem.Y + 1, rctItem.Width - 1, rctItem.Height - 1);
					if (!fSelected)
					{
						g.FillRectangle(Brushes.White, rect);
					}
					g.FillRectangle(solidBrush, rect);
					return;
				}
			}
			if (num2 == 2)
			{
				g.SmoothingMode = SmoothingMode.AntiAlias;
				using (SolidBrush solidBrush2 = new SolidBrush(color2))
				{
					using (Pen pen = new Pen(Color.FromArgb(196, SystemColors.ControlDarkDark)))
					{
						g.FillPolygon(solidBrush2, new Point[]
						{
							new Point(rctItem.Right - num, rctItem.Y + 1),
							new Point(rctItem.Right - 1, rctItem.Y + 1),
							new Point(rctItem.Right - 1, rctItem.Y + num)
						});
						g.DrawPolygon(pen, new Point[]
						{
							new Point(rctItem.Right - num - 2, rctItem.Y),
							new Point(rctItem.Right - 1, rctItem.Y),
							new Point(rctItem.Right - 1, rctItem.Y + num + 1)
						});
						return;
					}
				}
			}
			if (num2 == 3)
			{
				g.SmoothingMode = SmoothingMode.AntiAlias;
				using (SolidBrush solidBrush3 = new SolidBrush(color2))
				{
					using (Pen pen2 = new Pen(Color.FromArgb(196, SystemColors.ControlDarkDark)))
					{
						g.FillPolygon(solidBrush3, new Point[]
						{
							new Point(rctItem.Left + 1, rctItem.Y + 1),
							new Point(rctItem.Left + num, rctItem.Y + 1),
							new Point(rctItem.Left + 1, rctItem.Y + num)
						});
						g.DrawPolygon(pen2, new Point[]
						{
							new Point(rctItem.Left, rctItem.Y),
							new Point(rctItem.Left + num + 1, rctItem.Y),
							new Point(rctItem.Left, rctItem.Y + num + 1)
						});
					}
				}
			}
		}

		public static void DrawImageByColor(Graphics g, Rectangle rct, Color c, Bitmap bmp)
		{
			float num = (float)c.R / 255f;
			float num2 = (float)c.G / 255f;
			float num3 = (float)c.B / 255f;
			float num4 = (float)c.A / 255f;
			float[][] array = new float[5][];
			array[0] = new float[5];
			array[1] = new float[5];
			array[2] = new float[5];
			int num5 = 3;
			float[] array2 = new float[5];
			array2[3] = num4;
			array[num5] = array2;
			int num6 = 4;
			float[] array3 = new float[5];
			array3[0] = num;
			array3[1] = num2;
			array3[2] = num3;
			array[num6] = array3;
			ColorMatrix colorMatrix = new ColorMatrix(array);
			using (ImageAttributes imageAttributes = new ImageAttributes())
			{
				imageAttributes.SetColorMatrix(colorMatrix);
				g.SmoothingMode = SmoothingMode.AntiAlias;
				g.DrawImage(bmp, rct, 0, 0, bmp.Width, bmp.Height, GraphicsUnit.Pixel, imageAttributes);
			}
		}

		public static Bitmap CreateScaledBitmap(Image imgSource, int w, int h, InterpolationMode interpolationMode = InterpolationMode.NearestNeighbor)
		{
			Bitmap bitmap = new Bitmap(w, h);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.InterpolationMode = interpolationMode;
				graphics.Clear(Color.Transparent);
				graphics.DrawImage(imgSource, 0, 0, w, h);
			}
			return bitmap;
		}

		public static InterpolationMode GetInterpolationModeFromSize(int sourceSize, int prefferedSize)
		{
			if (sourceSize * 2 > prefferedSize)
			{
				return InterpolationMode.HighQualityBicubic;
			}
			return InterpolationMode.NearestNeighbor;
		}

		public static void SwapWithNewResource<T>(ref T[] oldResources, T[] newResources) where T : IDisposable
		{
			if (oldResources == null)
			{
				oldResources = newResources;
				return;
			}
			if (newResources == null)
			{
				T[] array = oldResources;
				oldResources = null;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != null)
					{
						array[i].Dispose();
					}
				}
				return;
			}
			if (oldResources.Length != newResources.Length)
			{
				throw new ArgumentException("newResource length is invalid.");
			}
			for (int j = 0; j < oldResources.Length; j++)
			{
				T t = oldResources[j];
				oldResources[j] = newResources[j];
				if (t != null)
				{
					t.Dispose();
				}
			}
		}

		public static void DrawWaveLine(Graphics g, Pen pen, Rectangle rctText, float width, float height)
		{
			List<PointF> list = new List<PointF>();
			float num = 0.8f;
			float num2 = (float)rctText.X;
			double num3 = 0.0;
			while (num2 <= (float)rctText.Right)
			{
				num2 = (float)(num3 * (double)width) + (float)rctText.X;
				list.Add(new PointF(num2, (float)Math.Cos(num3) * height + (float)rctText.Bottom + height));
				num3 += (double)num;
			}
			SmoothingMode smoothingMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.HighQuality;
			g.DrawLines(pen, list.ToArray());
			g.SmoothingMode = smoothingMode;
		}

		public static void FillRectangleWithoutCorners(Graphics g, SolidBrush sb, Rectangle rct)
		{
			Rectangle rect = new Rectangle(rct.X + 2, rct.Y, rct.Width - 4, rct.Height);
			g.FillRectangle(sb, rect);
			Rectangle rect2 = new Rectangle(rct.X + 1, rct.Y + 1, rct.Width - 2, rct.Height - 2);
			g.FillRectangle(sb, rect2);
			Rectangle rect3 = new Rectangle(rct.X, rct.Y + 2, rct.Width, rct.Height - 4);
			g.FillRectangle(sb, rect3);
		}

		public static bool IsVisualStyleEnabled
		{
			get
			{
				if (!Graphic.fVSChecked)
				{
					Graphic.fIsVSEnabled = VisualStyleRenderer.IsSupported;
				}
				if (!Graphic.fIsVSEnabled)
				{
					Application.EnableVisualStyles();
				}
				return Graphic.fIsVSEnabled;
			}
		}

		public static void ClearVisualStyleStateCache()
		{
			Graphic.fVSChecked = false;
		}

		public static void PaintInNightMode(Graphics g, Rectangle rct)
		{
			using (SolidBrush solidBrush = new SolidBrush(ShellColors.Default))
			{
				g.FillRectangle(solidBrush, rct);
			}
		}

		public static void DrawRectangleWithBorder(Graphics g, Brush bBack, Pen penBorder, Size size)
		{
			g.FillRectangle(bBack, new Rectangle(0, 0, size.Width, size.Height));
			g.DrawRectangle(penBorder, new Rectangle(0, 0, size.Width - 1, size.Height - 1));
		}

		public static void DrawRectangleWithBorder(Graphics g, Brush bBack, Pen penBorder, Rectangle rct)
		{
			g.FillRectangle(bBack, rct);
			g.DrawRectangle(penBorder, new Rectangle(rct.X, rct.Y, rct.Width - 1, rct.Height - 1));
		}

		public static void DrawArrow(Graphics g, Rectangle rct, ArrowDirection direction, Color arrowColor, int pixel, int offset = 0, float scaling = 1f)
		{
			using (Pen pen = new Pen(arrowColor))
			{
				Point point = new Point(rct.Left + rct.Width / 2, rct.Top + rct.Height / 2);
				if (direction != ArrowDirection.Left && direction != ArrowDirection.Right)
				{
					if (direction == ArrowDirection.Down)
					{
						if (QEnvironment.RightToLeft)
						{
							offset *= -1;
						}
						point.X -= offset;
						point.Y -= Graphic.SelectValueByScaling<int>(scaling, 1, 1, 2);
					}
				}
				else
				{
					point.Y -= offset;
				}
				Point pt = point;
				int num = pixel / 2 - 1;
				for (int i = 0; i < num + 3; i++)
				{
					if (direction != ArrowDirection.Left)
					{
						if (direction != ArrowDirection.Up)
						{
							if (direction == ArrowDirection.Right)
							{
								g.DrawLine(pen, new Point(point.X + (i - 1), point.Y + (i - num - 2)), new Point(point.X + (i - 1), point.Y - (i - num - 2)));
								pt = new Point(point.X + (num + 1), point.Y);
							}
							else
							{
								g.DrawLine(pen, new Point(point.X + (i - num - 2), point.Y + (i - 1)), new Point(point.X + (num + 2 - i), point.Y + (i - 1)));
								pt = new Point(point.X, point.Y + num + 1);
							}
						}
						else
						{
							g.DrawLine(pen, new Point(point.X + (i - num - 2), point.Y - (i - 1)), new Point(point.X + (num + 2 - i), point.Y - (i - 1)));
							pt = new Point(point.X, point.Y - (num + 1));
						}
					}
					else
					{
						g.DrawLine(pen, new Point(point.X - (i - 1), point.Y + (i - num - 2)), new Point(point.X - (i - 1), point.Y - (i - num - 2)));
						pt = new Point(point.X - (num + 1), point.Y);
					}
				}
				g.DrawLine(pen, point, pt);
			}
		}

		public static void DrawArrow10(Graphics g, Rectangle rct, float scaling, bool fVertical = false, int osFactor = 6)
		{
			Color color = QEnvironment.InNightMode ? Color.FromArgb(220, 183, 255, 255) : Color.FromArgb(148, 68, 0);
			Color color2 = QEnvironment.InNightMode ? Color.FromArgb(184, 255, 164, 43) : Color.FromArgb(139, 0, 130, 242);
			Color color3 = QEnvironment.InNightMode ? Color.FromArgb(58, 43, 43, 255) : Color.FromArgb(32, 242, 242, 0);
			Color color4 = QEnvironment.InNightMode ? Color.FromArgb(220, 99, 183, 255) : Color.FromArgb(181, 110, 0);
			using (Pen pen = new Pen(color))
			{
				using (Pen pen2 = new Pen(color2))
				{
					using (Pen pen3 = new Pen(color3))
					{
						using (Pen pen4 = new Pen(color4))
						{
							int num = Graphic.ScaleBy(scaling, osFactor);
							int num2 = rct.Y;
							int height = rct.Height;
							num2 += (height - num * 2 + 1) / 2;
							if (QEnvironment.RightToLeft)
							{
								int num3 = rct.Right - 1;
								g.DrawLines(pen2, new Point[]
								{
									new Point(num3 - 1, num2),
									new Point(num3 - num - 1, num2 + num)
								});
								g.DrawLines(pen2, new Point[]
								{
									new Point(num3 - num, num2 + num + 1),
									new Point(num3 - 1, num2 + num + num)
								});
								g.DrawLines(pen3, new Point[]
								{
									new Point(num3 + 1, num2),
									new Point(num3 - num + 1, num2 + num)
								});
								g.DrawLines(pen3, new Point[]
								{
									new Point(num3 - num + 1, num2 + num),
									new Point(num3 + 1, num2 + num + num)
								});
								g.DrawLines(pen, new Point[]
								{
									new Point(num3, num2),
									new Point(num3 - num, num2 + num)
								});
								g.DrawLines(pen, new Point[]
								{
									new Point(num3 - num, num2 + num),
									new Point(num3, num2 + num + num)
								});
								g.DrawLine(pen4, new PointF((float)num3, (float)num2), new PointF((float)num3, (float)num2 + 0.1f));
								g.DrawLine(pen4, new PointF((float)num3, (float)(num2 + num + num)), new PointF((float)num3, (float)(num2 + num + num) + 0.1f));
							}
							else
							{
								int x = rct.X;
								g.DrawLines(pen2, new Point[]
								{
									new Point(x + 1, num2),
									new Point(x + num + 1, num2 + num)
								});
								g.DrawLines(pen2, new Point[]
								{
									new Point(x + num, num2 + num + 1),
									new Point(x + 1, num2 + num + num)
								});
								g.DrawLines(pen3, new Point[]
								{
									new Point(x - 1, num2),
									new Point(x + num - 1, num2 + num)
								});
								g.DrawLines(pen3, new Point[]
								{
									new Point(x + num - 1, num2 + num),
									new Point(x - 1, num2 + num + num)
								});
								g.DrawLines(pen, new Point[]
								{
									new Point(x, num2),
									new Point(x + num, num2 + num)
								});
								g.DrawLines(pen, new Point[]
								{
									new Point(x + num, num2 + num),
									new Point(x, num2 + num + num)
								});
								g.DrawLine(pen4, new PointF((float)x, (float)num2), new PointF((float)x, (float)num2 + 0.1f));
								g.DrawLine(pen4, new PointF((float)x, (float)(num2 + num + num)), new PointF((float)x, (float)(num2 + num + num) + 0.1f));
							}
						}
					}
				}
			}
		}

		public static int GetArrowPixelSizeFromScaling(float scaling)
		{
			if (scaling < 1f)
			{
				return 3;
			}
			if (scaling == 1f)
			{
				return 5;
			}
			if (scaling > 1.25f)
			{
				return 8;
			}
			return 6;
		}

		public static void FillRectangleRTL(IntPtr hdc, Color color, Rectangle rct, bool fRtl, bool fWithoutCorner = false)
		{
			if (!fRtl)
			{
				using (Graphics graphics = Graphics.FromHdc(hdc))
				{
					using (SolidBrush solidBrush = new SolidBrush(color))
					{
						if (fWithoutCorner)
						{
							Graphic.FillRectangleWithoutCorners(graphics, solidBrush, rct);
						}
						else
						{
							graphics.FillRectangle(solidBrush, rct);
						}
					}
				}
				return;
			}
			if (fWithoutCorner)
			{
				Graphic.FillRectangleRTLWithoutCorner(hdc, color, rct);
				return;
			}
			Graphic.FillRectangleRTL(hdc, color, rct);
		}

		public static void FillRectangleRTL(Graphics g, Color color, Rectangle rct, bool fRtl)
		{
			if (fRtl)
			{
				IntPtr hdc = g.GetHdc();
				try
				{
					Graphic.FillRectangleRTL(hdc, color, rct);
					return;
				}
				finally
				{
					g.ReleaseHdc(hdc);
				}
			}
			using (SolidBrush solidBrush = new SolidBrush(color))
			{
				g.FillRectangle(solidBrush, rct);
			}
		}

		public static void FillRectangleRTL(IntPtr hdc, Color color, Rectangle rct)
		{
			IntPtr intPtr = PInvoke.CreatePen(0, 1, ColorTranslator.ToWin32(color));
			IntPtr intPtr2 = PInvoke.CreateSolidBrush(ColorTranslator.ToWin32(color));
			IntPtr hgdiobj = PInvoke.SelectObject(hdc, intPtr);
			IntPtr hgdiobj2 = PInvoke.SelectObject(hdc, intPtr2);
			PInvoke.Rectangle(hdc, rct.Left, rct.Top, rct.Right, rct.Bottom);
			PInvoke.SelectObject(hdc, hgdiobj2);
			PInvoke.SelectObject(hdc, hgdiobj);
			PInvoke.DeleteObject(intPtr2);
			PInvoke.DeleteObject(intPtr);
		}

		public static void FillRectangleRTLWithoutCorner(IntPtr hdc, Color color, Rectangle rct)
		{
			IntPtr intPtr = PInvoke.CreatePen(0, 1, ColorTranslator.ToWin32(color));
			IntPtr intPtr2 = PInvoke.CreateSolidBrush(ColorTranslator.ToWin32(color));
			IntPtr hgdiobj = PInvoke.SelectObject(hdc, intPtr);
			IntPtr hgdiobj2 = PInvoke.SelectObject(hdc, intPtr2);
			PInvoke.Rectangle(hdc, rct.Left + 2, rct.Top, rct.Right - 2, rct.Bottom);
			PInvoke.Rectangle(hdc, rct.Left + 1, rct.Top + 1, rct.Right - 1, rct.Bottom - 1);
			PInvoke.Rectangle(hdc, rct.Left, rct.Top + 2, rct.Right, rct.Bottom - 2);
			PInvoke.SelectObject(hdc, hgdiobj2);
			PInvoke.SelectObject(hdc, hgdiobj);
			PInvoke.DeleteObject(intPtr2);
			PInvoke.DeleteObject(intPtr);
		}

		public static void DrawRectangleRTL(IntPtr hdc, Rectangle rct, Color color, bool fRtl)
		{
			using (Graphics graphics = Graphics.FromHdc(hdc))
			{
				if (fRtl)
				{
					Point point = new Point(rct.X, rct.Y);
					Point point2 = new Point(rct.Right, rct.Y);
					Point point3 = new Point(rct.Right, rct.Bottom);
					Point point4 = new Point(rct.X, rct.Bottom);
					IntPtr intPtr = PInvoke.CreatePen(0, 1, ColorTranslator.ToWin32(color));
					IntPtr hgdiobj = PInvoke.SelectObject(hdc, intPtr);
					PInvoke.MoveToEx(hdc, point.X, point.Y, IntPtr.Zero);
					PInvoke.LineTo(hdc, point2.X, point2.Y);
					PInvoke.LineTo(hdc, point3.X, point3.Y);
					PInvoke.LineTo(hdc, point4.X, point4.Y);
					PInvoke.LineTo(hdc, point.X, point.Y);
					PInvoke.SelectObject(hdc, hgdiobj);
					PInvoke.DeleteObject(intPtr);
				}
				else
				{
					using (Pen pen = new Pen(color))
					{
						graphics.DrawRectangle(pen, rct);
					}
				}
			}
		}

		public static void DrawRectangleRTL(Graphics g, Rectangle rct, Color color, bool fRtl)
		{
			if (fRtl)
			{
				Point point = new Point(rct.X, rct.Y);
				Point point2 = new Point(rct.Right, rct.Y);
				Point point3 = new Point(rct.Right, rct.Bottom);
				Point point4 = new Point(rct.X, rct.Bottom);
				IntPtr hdc = g.GetHdc();
				try
				{
					IntPtr intPtr = PInvoke.CreatePen(0, 1, ColorTranslator.ToWin32(color));
					IntPtr hgdiobj = PInvoke.SelectObject(hdc, intPtr);
					PInvoke.MoveToEx(hdc, point.X, point.Y, IntPtr.Zero);
					PInvoke.LineTo(hdc, point2.X, point2.Y);
					PInvoke.LineTo(hdc, point3.X, point3.Y);
					PInvoke.LineTo(hdc, point4.X, point4.Y);
					PInvoke.LineTo(hdc, point.X, point.Y);
					PInvoke.SelectObject(hdc, hgdiobj);
					PInvoke.DeleteObject(intPtr);
					return;
				}
				finally
				{
					g.ReleaseHdc(hdc);
				}
			}
			using (Pen pen = new Pen(color))
			{
				g.DrawRectangle(pen, rct);
			}
		}

		public static void DrawLineRTL(IntPtr hdc, Color color, Point pntStart, Point pntEnd)
		{
			IntPtr intPtr = PInvoke.CreatePen(0, 1, ColorTranslator.ToWin32(color));
			IntPtr hgdiobj = PInvoke.SelectObject(hdc, intPtr);
			PInvoke.MoveToEx(hdc, pntStart.X, pntStart.Y, IntPtr.Zero);
			PInvoke.LineTo(hdc, pntEnd.X, pntEnd.Y);
			PInvoke.SelectObject(hdc, hgdiobj);
			PInvoke.DeleteObject(intPtr);
		}

		public static Rectangle TranslateClientRectangleRTL(Rectangle rct, int widthParent)
		{
			rct.X *= -1;
			rct.X -= rct.Width;
			rct.X += widthParent;
			return rct;
		}

		public static Rectangle TranslateRectangleRTL(Rectangle rct, Rectangle rctWorld)
		{
			Point location = rctWorld.Location;
			rct.Offset(-location.X, -location.Y);
			rct.X *= -1;
			rct.X -= rct.Width;
			rct.X += rctWorld.Width;
			rct.Offset(location);
			return rct;
		}

		public static RectangleF TranslateRectangleRTL(RectangleF rct, RectangleF rctWorld)
		{
			PointF location = rctWorld.Location;
			rct.Offset(-location.X, -location.Y);
			rct.X *= -1f;
			rct.X -= rct.Width;
			rct.X += rctWorld.Width;
			rct.Offset(location);
			return rct;
		}

		public static Padding Translate(Padding pad)
		{
			if (QEnvironment.RightToLeft)
			{
				return new Padding(pad.Right, pad.Top, pad.Left, pad.Bottom);
			}
			return pad;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ScaleByMax(int value)
		{
			return QMath.Round((float)value * DpiManager.MaxScaling);
		}

		public static Size MaxSmallImageSize
		{
			get
			{
				float maxScaling = DpiManager.MaxScaling;
				return new Size(Graphic.ScaleBy(maxScaling, 16), Graphic.ScaleBy(maxScaling, 16));
			}
		}

		public static T SelectValueByMaxScaling<T>(T value96, T value120144)
		{
			if (DpiManager.MaxScaling > 1f)
			{
				return value120144;
			}
			return value96;
		}

		public static T SelectValueByMaxScaling<T>(T value96, T value120, T value144)
		{
			float maxScaling = DpiManager.MaxScaling;
			if (maxScaling <= 1f)
			{
				return value96;
			}
			if (maxScaling > 1.25f)
			{
				return value144;
			}
			return value120;
		}

		public static T SelectValueByScaling<T>(float scaling, T value96, T value120144)
		{
			if (scaling > 1f)
			{
				return value120144;
			}
			return value96;
		}

		public static T SelectValueByScaling<T>(float scaling, T value96, T value120, T value144)
		{
			if (scaling <= 1f)
			{
				return value96;
			}
			if (scaling > 1.25f)
			{
				return value144;
			}
			return value120;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ScaleBy(float scaling, int value)
		{
			return QMath.Round(scaling * (float)value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static float ScaleBy(float scaling, float value)
		{
			return scaling * value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static double ScaleBy(float scaling, double value)
		{
			return (double)scaling * value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Size ScaleBy(float scaling, Size size)
		{
			return new Size(Graphic.ScaleBy(scaling, size.Width), Graphic.ScaleBy(scaling, size.Height));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Point ScaleBy(float scaling, Point pnt)
		{
			return new Point(Graphic.ScaleBy(scaling, pnt.X), Graphic.ScaleBy(scaling, pnt.Y));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Padding ScaleBy(float scaling, Padding padding)
		{
			return new Padding(Graphic.ScaleBy(scaling, padding.Left), Graphic.ScaleBy(scaling, padding.Top), Graphic.ScaleBy(scaling, padding.Right), Graphic.ScaleBy(scaling, padding.Bottom));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ScaleByWindow(IntPtr hwnd, int value)
		{
			return QMath.Round(DpiManager.GetScalingForWindow(hwnd) * (float)value);
		}

		public static Size GetSmallIconSize(float scaling = 1f)
		{
			return Graphic.ScaleBy(scaling, new Size(16, 16));
		}

		public static int GetCheckBoxSize(float scalingAbs)
		{
			return Graphic.ScaleBy(scalingAbs, 13);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static T GetValueDPI<T>(float scaling, T value96, T value120, T value144, T valueLarge)
		{
			if (scaling < 1.125f)
			{
				return value96;
			}
			if ((double)scaling < 1.375)
			{
				return value120;
			}
			if ((double)scaling < 1.75)
			{
				return value144;
			}
			return valueLarge;
		}

		public static float GetFontPixelSize(float sizeInPoint, float scaling)
		{
			float num = sizeInPoint * 96f / 72f * scaling;
			if (num <= 0f)
			{
				return 10f;
			}
			return num;
		}

		public static float GetSmallerFontSize(float point, int dpi, int mulplier = 1)
		{
			return Math.Max(point - 72f / (float)dpi * (float)mulplier, 7.5f);
		}

		public static float GetSmallerFontSize(float px)
		{
			return Math.Max(10f, (float)QMath.Round(px * 0.8f));
		}

		public static TimeSpan GetGifDurationTime(Bitmap bmp)
		{
			if (bmp != null)
			{
				try
				{
					if (bmp.RawFormat.Guid == ImageFormat.Gif.Guid)
					{
						byte[] value = bmp.GetPropertyItem(20736).Value;
						if (value.Length > 3 && value.Length % 4 == 0)
						{
							int num = 0;
							for (int i = 0; i < value.Length; i += 4)
							{
								num += BitConverter.ToInt32(value, i);
							}
							return TimeSpan.FromMilliseconds((double)(num * 10));
						}
					}
				}
				catch
				{
				}
			}
			return TimeSpan.Zero;
		}

		public static ExifOrientaion GetOrientation(Image img)
		{
			try
			{
				foreach (PropertyItem propertyItem in img.PropertyItems)
				{
					if (propertyItem.Id == 274)
					{
						return (ExifOrientaion)BitConverter.ToInt16(propertyItem.Value, 0);
					}
				}
			}
			catch
			{
			}
			return ExifOrientaion.Horizontal;
		}

		static ImageList imageList;

		const string IMGKEY_REMOVED = "removedImageKey";

		static ResourceCache<ImageStripKey, ImageStrip> imageStripCache = new ResourceCache<ImageStripKey, ImageStrip>(new Func<ImageStripKey, ImageStrip>(KeyResourceConverters.ToImageStrip), true);

		public const int ICONSIZE_SMALL = 16;

		public const int ICONSIZE_LARGE = 32;

		public const int ICONSIZE_EXTRALARGE = 48;

		public const int ICONSIZE_JUMBO = 256;

		static string imagesSupportedByGDIPlus;

		public const string ImageFilterStr = "Image Files(*.PNG;*.BMP;*.JPG;*.GIF)|*.PNG;*.BMP;*.JPG;*.GIF";

		public const string ImageAndIconFilterStr = "Image and Icon Files(*.PNG;*.BMP;*.JPG;*.GIF;*.ICO)|*.PNG;*.BMP;*.JPG;*.GIF;*.ICO";

		[ThreadStatic]
		static List<ExtractIconData> extractIconDataList;

		static volatile bool fVSChecked;

		static volatile bool fIsVSEnabled;

		const float MINFONTSIZEINPIX = 10f;

		const int EXIF_ID_ORIENTATION = 274;
	}
}
