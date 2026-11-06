using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class PreviewProvider
	{
		public static PreviewDataItem LoadShellThumbnail(string path, bool fullSize)
		{
			bool flag = false;
			IThumbnailCache thumbnailCache = null;
			ISharedBitmap sharedBitmap = null;
			IShellFolder shellFolder = null;
			try
			{
				using (ShellItem shellItem = new ShellItem(path))
				{
					if (shellItem.Available)
					{
						IShellItem comObject = shellItem.ComObject;
						object obj;
						if (comObject != null && MCR.SUCCEEDED(PInvoke.CoCreateInstance(COMGUIDS.CLSID_LocalThumbnailCache, IntPtr.Zero, CLSCTX.INPROC_SERVER, COMGUIDS.IID_IThumbnailCache, out obj)))
						{
							thumbnailCache = (obj as IThumbnailCache);
							if (thumbnailCache != null)
							{
								uint num = Math.Min(1024U, (uint)Math.Min(Config.PreviewMaxWidth, Config.PreviewMaxHeight));
								num = (flag ? Math.Min(256U, num) : num);
								uint flags = flag ? 1U : 0U;
								uint num2 = 0U;
								WTS_THUMBNAILID wts_THUMBNAILID = default(WTS_THUMBNAILID);
								IntPtr hbmp;
								if (thumbnailCache.GetThumbnail(comObject, num, flags, out sharedBitmap, ref num2, ref wts_THUMBNAILID) == 0 && sharedBitmap != null && sharedBitmap.Detach(out hbmp) == 0)
								{
									PreviewDataItem previewDataItem = PreviewProvider.CreateDataFromBitmap(path, hbmp, null, fullSize);
									previewDataItem.Thumbnail = true;
									previewDataItem.TooltipText = ShellMethods.GetShellInfoTipText(shellItem, false);
									return previewDataItem;
								}
							}
						}
						IntPtr pidl;
						object obj2;
						if (ShellMethods.TryBindToParent(shellItem, out shellFolder, out pidl) && MCR.SUCCEEDED(shellFolder.BindToObject(pidl, IntPtr.Zero, COMGUIDS.IID_IThumbnailProvider, out obj2)))
						{
							try
							{
								IThumbnailProvider thumbnailProvider = obj2 as IThumbnailProvider;
								if (thumbnailProvider != null)
								{
									IntPtr intPtr;
									int num3;
									thumbnailProvider.GetThumbnail(Math.Min(1024, Math.Min(Config.PreviewMaxWidth, Config.PreviewMaxHeight)), out intPtr, out num3);
									if (intPtr != IntPtr.Zero)
									{
										PreviewDataItem previewDataItem2 = PreviewProvider.CreateDataFromBitmap(path, intPtr, null, fullSize);
										previewDataItem2.Thumbnail = true;
										previewDataItem2.TooltipText = ShellMethods.GetShellInfoTipText(shellItem, false);
										return previewDataItem2;
									}
								}
							}
							finally
							{
								if (obj2 != null)
								{
									Marshal.ReleaseComObject(obj2);
								}
							}
						}
					}
				}
			}
			finally
			{
				if (thumbnailCache != null)
				{
					Marshal.ReleaseComObject(thumbnailCache);
				}
				if (sharedBitmap != null)
				{
					Marshal.ReleaseComObject(sharedBitmap);
				}
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
			}
			return null;
		}

		public static PreviewDataItem LoadImageFromStream(Stream stream, string path, string ext, bool fullSize)
		{
			if (PreviewHelper.ExtIsFlac(ext))
			{
				using (stream)
				{
					Bitmap bitmap = PreviewProvider.ExtractFlac(stream);
					if (bitmap != null)
					{
						Size size = bitmap.Size;
						return new PreviewDataItem(bitmap, null, stream.Length, path, size, size, true, ExifOrientaion.Horizontal);
					}
					return null;
				}
			}
			if (stream.Length > 134217728L)
			{
				stream.Dispose();
				return null;
			}
			MemoryStream memoryStream = stream as MemoryStream;
			if (memoryStream == null)
			{
				using (stream)
				{
					memoryStream = new MemoryStream();
					stream.CopyTo(memoryStream);
				}
			}
			ExifOrientaion orientation;
			Bitmap bitmap2 = new Bitmap(memoryStream).RotateByExif(out orientation);
			Size size2 = bitmap2.Size;
			bool flag = size2.Width * size2.Height > 16384000;
			if (fullSize)
			{
				if (flag)
				{
					using (memoryStream)
					{
						using (bitmap2)
						{
							Size actualSize = PreviewHelper.Resize(size2, new Size(5120, 3200));
							return new PreviewDataItem(new Bitmap(bitmap2, actualSize.Width, actualSize.Height), null, memoryStream.Length, path, size2, actualSize, false, orientation)
							{
								Enormous = true
							};
						}
					}
				}
				return new PreviewDataItem(bitmap2, memoryStream, memoryStream.Length, path, size2, size2, true, orientation);
			}
			Size actualSize2;
			if (PreviewHelper.IsResizingRequired(size2, new Size(Config.PreviewMaxWidth, Config.PreviewMaxHeight), out actualSize2))
			{
				if (!flag && ImageAnimator.CanAnimate(bitmap2))
				{
					return new PreviewDataItem(bitmap2, memoryStream, memoryStream.Length, path, size2, size2, true, orientation);
				}
				using (memoryStream)
				{
					using (bitmap2)
					{
						if (Config.Bool(Scts.PreviewTryExifThumbnail) && PreviewHelper.ExtCanHaveExif(ext) && (actualSize2.Width < 256 || actualSize2.Height < 256))
						{
							return new PreviewDataItem((Bitmap)bitmap2.GetThumbnailImage(actualSize2.Width, actualSize2.Height, null, IntPtr.Zero), null, memoryStream.Length, path, size2, actualSize2, false, orientation);
						}
						return new PreviewDataItem(new Bitmap(bitmap2, actualSize2.Width, actualSize2.Height), null, memoryStream.Length, path, size2, actualSize2, false, orientation);
					}
				}
			}
			return new PreviewDataItem(bitmap2, memoryStream, memoryStream.Length, path, size2, size2, true, orientation);
		}

		public static PreviewDataItem LoadIcon(string path, bool fullSize)
		{
			try
			{
				Bitmap bitmap = null;
				int num = 0;
				foreach (int num2 in PreviewProvider.iconSizeTable)
				{
					try
					{
						using (Icon icon = new Icon(path, num2, num2))
						{
							if (icon.Size.Width == num2)
							{
								bitmap = icon.ToBitmap();
								break;
							}
							num = Math.Max(icon.Size.Width, num);
						}
					}
					catch
					{
					}
				}
				if (bitmap == null && num != 0)
				{
					try
					{
						using (Icon icon2 = new Icon(path, num, num))
						{
							bitmap = icon2.ToBitmap();
						}
					}
					catch
					{
					}
				}
				if (bitmap != null)
				{
					PreviewDataItem previewDataItem = PreviewProvider.CreateDataFromBitmap(path, IntPtr.Zero, bitmap, fullSize);
					using (ShellItem shellItem = new ShellItem(path))
					{
						previewDataItem.TooltipText = ShellMethods.GetShellInfoTipText(shellItem, false);
					}
					return previewDataItem;
				}
			}
			catch
			{
			}
			return null;
		}

		static PreviewDataItem CreateDataFromBitmap(string path, IntPtr hbmp, Bitmap bmp, bool fullSize)
		{
			if (bmp == null)
			{
				bmp = Image.FromHbitmap(hbmp);
			}
			if (hbmp != IntPtr.Zero)
			{
				PInvoke.DeleteObject(hbmp);
			}
			Size size = bmp.Size;
			if (fullSize)
			{
				return new PreviewDataItem(bmp, null, 0L, path, size, size, true, ExifOrientaion.Horizontal);
			}
			Size size2;
			if (PreviewHelper.IsResizingRequired(size, new Size(Config.PreviewMaxWidth, Config.PreviewMaxHeight), out size2))
			{
				using (bmp)
				{
					return new PreviewDataItem(new Bitmap(bmp, size2), null, 0L, path, size, size2, false, ExifOrientaion.Horizontal);
				}
			}
			return new PreviewDataItem(bmp, null, 0L, path, size, size, true, ExifOrientaion.Horizontal);
		}

		static Bitmap ExtractFlac(Stream stream)
		{
			try
			{
				bool flag = false;
				byte[] array = new byte[4];
				while (stream.Read(array, 0, 1) > 0 && stream.Position < 65536L)
				{
					if (array[0] == 102)
					{
						if (3 != stream.Read(array, 1, 3))
						{
							break;
						}
						if (array[1] == 76 && array[2] == 97 && array[3] == 67)
						{
							flag = true;
							break;
						}
						stream.Seek(-3L, SeekOrigin.Current);
					}
				}
				if (!flag)
				{
					return null;
				}
				long num = 0L;
				while (stream.Position + num <= stream.Length)
				{
					stream.Seek(num, SeekOrigin.Current);
					if (4 != stream.Read(array, 0, 4))
					{
						break;
					}
					int num2 = (int)(array[0] & 127);
					bool flag2 = (array[0] & 128) > 0;
					if (num2 == 6)
					{
						byte[] buffer = new byte[4];
						stream.Seek(4L, SeekOrigin.Current);
						stream.Read(buffer, 0, 4);
						stream.Seek((long)PreviewProvider.ConvertToLittleEndian(buffer), SeekOrigin.Current);
						stream.Read(buffer, 0, 4);
						stream.Seek((long)(PreviewProvider.ConvertToLittleEndian(buffer) + 16), SeekOrigin.Current);
						stream.Read(buffer, 0, 4);
						int num3 = PreviewProvider.ConvertToLittleEndian(buffer);
						byte[] array2 = new byte[num3];
						stream.Read(array2, 0, num3);
						using (MemoryStream memoryStream = new MemoryStream(array2.Length))
						{
							memoryStream.Write(array2, 0, array2.Length);
							return (Bitmap)Image.FromStream(memoryStream, false, false).Clone();
						}
					}
					if (flag2)
					{
						return null;
					}
					array[0] = 0;
					num = (long)PreviewProvider.ConvertToLittleEndian(array);
				}
			}
			catch
			{
			}
			return null;
		}

		static int ConvertToLittleEndian(byte[] buffer)
		{
			return BitConverter.ToInt32(new byte[]
			{
				buffer[3],
				buffer[2],
				buffer[1],
				buffer[0]
			}, 0);
		}

		public static string LoadTextFile(string path, out bool fIOError, out long readSize)
		{
			fIOError = false;
			readSize = 0L;
			string result;
			try
			{
				using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Write | FileShare.Delete))
				{
					long length = fileStream.Length;
					byte[] array = new byte[Math.Min(length, (long)PreviewProvider.TextReadSize)];
					fileStream.Read(array, 0, array.Length);
					string text = PreviewProvider.BufferToString(array, PathString.IsHtmlFile(path), out readSize);
					if (length > (long)PreviewProvider.MaxTextReadSize)
					{
						text += "...";
					}
					result = text;
				}
			}
			catch (IOException)
			{
				fIOError = true;
				result = "   " + StringResources.Dialogs.Error[9];
			}
			catch (UnauthorizedAccessException)
			{
				fIOError = true;
				result = "   " + StringResources.Dialogs.Error[10];
			}
			return result;
		}

		public static string LoadTextFileFromStream(PreviewInfoBucket infoBucket)
		{
			byte[] buffer;
			MemoryStream memoryStream;
			long length;
			if (PreviewProvider.CreateStreamOrBuffer(infoBucket.Path, false, out buffer, out memoryStream, out length))
			{
				infoBucket.Length = length;
				return PreviewProvider.BufferToString(buffer, PathString.IsHtmlFile(infoBucket.Path), out infoBucket.ReadSize);
			}
			return null;
		}

		public static bool CreateStreamOrBuffer(string path, bool fImage, out byte[] bufferText, out MemoryStream ms, out long streamLength)
		{
			bufferText = null;
			ms = null;
			streamLength = 0L;
			using (ShellItem shellItem = new ShellItem(path))
			{
				if (shellItem.Available && shellItem.IsStream)
				{
					IShellFolder shellFolder = null;
					object obj = null;
					try
					{
						IntPtr pidl;
						if (ShellMethods.TryBindToParent(shellItem, out shellFolder, out pidl) && shellFolder.BindToObject(pidl, IntPtr.Zero, COMGUIDS.IID_IStream, out obj) == 0)
						{
							IStream stream = obj as IStream;
							if (stream != null)
							{
								System.Runtime.InteropServices.ComTypes.STATSTG statstg;
								stream.Stat(out statstg, 1);
								streamLength = statstg.cbSize;
								IntPtr intPtr = Marshal.AllocCoTaskMem(4);
								try
								{
									if (!fImage)
									{
										if (statstg.cbSize > 0L)
										{
											byte[] array = new byte[Math.Min(statstg.cbSize, (long)PreviewProvider.TextReadSize)];
											stream.Read(array, array.Length, intPtr);
											int num = Marshal.ReadInt32(intPtr);
											if (num < array.Length)
											{
												bufferText = new byte[num];
												Array.Copy(array, bufferText, num);
											}
											else
											{
												bufferText = array;
											}
										}
										else
										{
											bufferText = new byte[0];
										}
										return true;
									}
									if (statstg.cbSize < 134217728L)
									{
										byte[] array2 = new byte[4096];
										ms = new MemoryStream((int)statstg.cbSize);
										if (statstg.cbSize > 0L)
										{
											int num2;
											do
											{
												stream.Read(array2, 4096, intPtr);
												num2 = Marshal.ReadInt32(intPtr);
												ms.Write(array2, 0, num2);
											}
											while (4096 <= num2);
											ms.Seek(0L, SeekOrigin.Begin);
										}
										return true;
									}
								}
								finally
								{
									Marshal.FreeCoTaskMem(intPtr);
								}
							}
						}
					}
					finally
					{
						if (shellFolder != null)
						{
							Marshal.ReleaseComObject(shellFolder);
						}
						if (obj != null)
						{
							Marshal.ReleaseComObject(obj);
						}
					}
				}
			}
			return false;
		}

		static string BufferToString(byte[] buffer, bool fHtml, out long readSize)
		{
			if (buffer == null || buffer.Length == 0)
			{
				readSize = 0L;
				return string.Empty;
			}
			Encoding encoding = null;
			if (PluginManager.IEncodingDetector != null)
			{
				try
				{
					encoding = PluginManager.IEncodingDetector.GetEncoding(ref buffer);
				}
				catch (Exception ex)
				{
					PluginManager.HandlePluginException(ex, IntPtr.Zero, "Unknown IEncodingDetector", "Getting Enconding object.");
					DebugUtil.AppendToCriticalExceptionLog(ex, null);
				}
			}
			if (encoding == null && !PreviewProvider.TryGetEncoding(buffer, fHtml, out encoding))
			{
				encoding = Encoding.Default;
			}
			if (encoding == null)
			{
				encoding = Encoding.ASCII;
			}
			if (buffer.Length > PreviewProvider.MaxTextReadSize)
			{
				byte[] array = new byte[PreviewProvider.MaxTextReadSize];
				Array.Copy(buffer, array, array.Length);
				readSize = (long)array.Length;
				return encoding.GetString(array);
			}
			readSize = (long)buffer.Length;
			return encoding.GetString(buffer);
		}

		unsafe static bool TryGetEncoding(byte[] buffer, bool fHtml, out Encoding encoding)
		{
			if (buffer != null)
			{
				if (buffer.Length > 3 && buffer[0] == 239 && buffer[1] == 187 && buffer[2] == 191)
				{
					encoding = Encoding.UTF8;
					return true;
				}
				if (buffer.Length > 4)
				{
					if (buffer[0] == 0 && buffer[1] == 0 && buffer[2] == 254 && buffer[3] == 255)
					{
						encoding = new UTF32Encoding(true, true);
						return true;
					}
					if (buffer[0] == 255 && buffer[1] == 254 && buffer[2] == 0 && buffer[3] == 0)
					{
						encoding = new UTF32Encoding(false, true);
						return true;
					}
				}
				object obj = null;
				try
				{
					if (MCR.SUCCEEDED(PInvoke.CoCreateInstance(COMGUIDS.CLSID_CMultiLanguage, IntPtr.Zero, CLSCTX.INPROC_SERVER, COMGUIDS.IID_IMultiLanguage2, out obj)))
					{
						IMultiLanguage2 multiLanguage = obj as IMultiLanguage2;
						if (multiLanguage != null)
						{
							int num = 1;
							int num2 = buffer.Length;
							DetectEncodingInfo* ptr = stackalloc DetectEncodingInfo[checked(unchecked((UIntPtr)num) * (UIntPtr)sizeof(DetectEncodingInfo))];
							try
							{
								fixed (byte[] array = buffer)
								{
									byte* pSrcStr;
									if (buffer == null || array.Length == 0)
									{
										pSrcStr = null;
									}
									else
									{
										pSrcStr = &array[0];
									}
									int dwFlag = fHtml ? 8 : 0;
									if (multiLanguage.DetectInputCodepage(dwFlag, PreviewProvider.PreferredCodePage, pSrcStr, ref num2, ptr, ref num) == 0)
									{
										try
										{
											encoding = Encoding.GetEncoding(ptr->nCodePage);
											return true;
										}
										catch
										{
										}
									}
								}
							}
							finally
							{
								byte[] array = null;
							}
						}
					}
				}
				finally
				{
					if (obj != null)
					{
						Marshal.ReleaseComObject(obj);
					}
				}
			}
			encoding = null;
			return false;
		}

		public static int MaxTextReadSize
		{
			get
			{
				return 1024 * Config.TextPreviewReadFactor;
			}
		}

		public static int TextReadSize
		{
			get
			{
				return Math.Max(4096, PreviewProvider.MaxTextReadSize);
			}
		}

		public static int PreferredCodePage
		{
			get
			{
				return 0;
			}
		}

		const int MAX_FILESIZE = 134217728;

		const int MIN_TEXTREADSIZE_DETECTENCODING = 4096;

		const int THRESHOLD_BUILTIN_THUMBNAIL = 256;

		const int DEFAULT_TEXTREADSIZE = 1024;

		const int ENORMOUS_IMAGE_WIDTH = 5120;

		const int ENORMOUS_IMAGE_HEIGHT = 3200;

		const int ENORMOUS_IMAGE_PIXELS = 16384000;

		static readonly int[] iconSizeTable = new int[]
		{
			256,
			128,
			96,
			48,
			32,
			24,
			16
		};
	}
}
