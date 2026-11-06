using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	[SuppressUnmanagedCodeSecurity]
	static class MediaTypeDetector
	{
		[DllImport("mfplat.dll")]
		static extern int MFStartup(int Version, int dwFlags);

		[DllImport("mfplat.dll")]
		static extern int MFShutdown();

		[DllImport("Mfreadwrite.dll", CharSet = CharSet.Unicode)]
		static extern int MFCreateSourceReaderFromURL(string pwszURL, MediaTypeDetector.IMFAttributes pAttributes, out MediaTypeDetector.IMFSourceReader ppSourceReader);

		public static bool IsH264(string path)
		{
			try
			{
				if (MediaTypeDetector.MFStartup(131184, 1) == 0)
				{
					try
					{
						MediaTypeDetector.IMFSourceReader imfsourceReader = null;
						object obj = null;
						try
						{
							if (MediaTypeDetector.MFCreateSourceReaderFromURL(path, null, out imfsourceReader) == 0 && imfsourceReader.GetCurrentMediaType(-4, out obj) == 0)
							{
								MediaTypeDetector.IMFAttributes imfattributes = obj as MediaTypeDetector.IMFAttributes;
								Guid a;
								if (imfattributes != null && imfattributes.GetGUID(MediaTypeDetector.MF_MT_SUBTYPE, out a) == 0)
								{
									return a == MediaTypeDetector.MFVideoFormat_H264;
								}
							}
						}
						finally
						{
							if (imfsourceReader != null)
							{
								Marshal.ReleaseComObject(imfsourceReader);
							}
							if (obj != null)
							{
								Marshal.ReleaseComObject(obj);
							}
						}
					}
					finally
					{
						MediaTypeDetector.MFShutdown();
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return false;
		}

		const int MF_SDK_VERSION = 2;

		const int MF_API_VERSION = 112;

		const int MF_VERSION = 131184;

		const int MFSTARTUP_NoSocket = 1;

		const int MF_SOURCE_READER_FIRST_VIDEO_STREAM = -4;

		static readonly Guid MFVideoFormat_H264 = new Guid("34363248-0000-0010-8000-00AA00389B71");

		static readonly Guid MF_MT_SUBTYPE = new Guid("F7E34C9A-42E8-4714-B74B-CB29D72C35E5");

		[SuppressUnmanagedCodeSecurity]
		[Guid("2cd2d921-c447-44a7-a13c-4adabfc247e3")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		interface IMFAttributes
		{
			[PreserveSig]
			int GetItem([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, ref PROPVARIANT pValue);

			[PreserveSig]
			int GetItemType([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, out int pType);

			[PreserveSig]
			int CompareItem([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, ref PROPVARIANT Value, [MarshalAs(UnmanagedType.Bool)] out bool pbResult);

			[PreserveSig]
			int Compare([MarshalAs(UnmanagedType.Interface)] MediaTypeDetector.IMFAttributes pTheirs, int MatchType, [MarshalAs(UnmanagedType.Bool)] out bool pbResult);

			[PreserveSig]
			int GetUINT32([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, out int punValue);

			[PreserveSig]
			int GetUINT64([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, out long punValue);

			[PreserveSig]
			int GetDouble([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, out double pfValue);

			[PreserveSig]
			int GetGUID([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, out Guid pguidValue);

			[PreserveSig]
			int GetStringLength([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, out int pcchLength);

			[PreserveSig]
			int GetString([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder pwszValue, int cchBufSize, out int pcchLength);

			[PreserveSig]
			int GetAllocatedString([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, [MarshalAs(UnmanagedType.LPWStr)] out string ppwszValue, out int pcchLength);

			[PreserveSig]
			int GetBlobSize([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, out int pcbBlobSize);

			[PreserveSig]
			int GetBlob([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, [MarshalAs(UnmanagedType.LPArray)] [Out] byte[] pBuf, int cbBufSize, out int pcbBlobSize);

			[PreserveSig]
			int GetAllocatedBlob([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, out IntPtr ip, out int pcbSize);

			[PreserveSig]
			int GetUnknown([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

			[PreserveSig]
			int SetItem([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, ref PROPVARIANT Value);

			[PreserveSig]
			int DeleteItem([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey);

			[PreserveSig]
			int DeleteAllItems();

			[PreserveSig]
			int SetUINT32([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, int unValue);

			[PreserveSig]
			int SetUINT64([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, long unValue);

			[PreserveSig]
			int SetDouble([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, double fValue);

			[PreserveSig]
			int SetGUID([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidValue);

			[PreserveSig]
			int SetString([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, [MarshalAs(UnmanagedType.LPWStr)] [In] string wszValue);

			[PreserveSig]
			int SetBlob([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidKey, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 2)] [In] byte[] pBuf, int cbBufSize);

			[PreserveSig]
			int SetUnknown([MarshalAs(UnmanagedType.LPStruct)] Guid guidKey, [MarshalAs(UnmanagedType.IUnknown)] [In] object pUnknown);

			[PreserveSig]
			int LockStore();

			[PreserveSig]
			int UnlockStore();

			[PreserveSig]
			int GetCount(out int pcItems);

			[PreserveSig]
			int GetItemByIndex(int unIndex, out Guid pguidKey, ref PROPVARIANT pValue);

			[PreserveSig]
			int CopyAllItems([MarshalAs(UnmanagedType.Interface)] [In] MediaTypeDetector.IMFAttributes pDest);
		}

		[SuppressUnmanagedCodeSecurity]
		[Guid("70ae66f2-c809-4e4f-8915-bdcb406b7993")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		interface IMFSourceReader
		{
			[PreserveSig]
			int GetStreamSelection(int dwStreamIndex, [MarshalAs(UnmanagedType.Bool)] out int pfSelected);

			[PreserveSig]
			int SetStreamSelection(int dwStreamIndex, [MarshalAs(UnmanagedType.Bool)] bool fSelected);

			[PreserveSig]
			int GetNativeMediaType(int dwStreamIndex, int dwMediaTypeIndex, [MarshalAs(UnmanagedType.IUnknown)] out object ppMediaType);

			[PreserveSig]
			int GetCurrentMediaType(int dwStreamIndex, [MarshalAs(UnmanagedType.IUnknown)] out object ppMediaType);

			[PreserveSig]
			int SetCurrentMediaType(int dwStreamIndex, ref int pdwReserved, [MarshalAs(UnmanagedType.IUnknown)] object pMediaType);

			[PreserveSig]
			int SetCurrentPosition([MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidTimeFormat, ref PROPVARIANT varPosition);

			[PreserveSig]
			int ReadSample(int dwStreamIndex, int dwControlFlags, out int pdwActualStreamIndex, out int pdwStreamFlags, out long pllTimestamp, [MarshalAs(UnmanagedType.IUnknown)] out object ppSample);

			[PreserveSig]
			int Flush(int dwStreamIndex);

			[PreserveSig]
			int GetServiceForStream(int dwStreamIndex, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidService, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppvObject);

			[PreserveSig]
			int GetPresentationAttribute(int dwStreamIndex, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid guidAttribute, out PROPVARIANT pvarAttribute);
		}
	}
}
