using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("DCCFC164-2B38-11d2-B7EC-00C04F8F5D9A")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IMultiLanguage2
	{
		[PreserveSig]
		int GetNumberOfCodePageInfo(out int pcCodePage);

		[PreserveSig]
		int GetCodePageInfo(int uiCodePage, short LangId, IntPtr pCodePageInfo);

		[PreserveSig]
		int GetFamilyCodePage(int uiCodePage, out int puiFamilyCodePage);

		[PreserveSig]
		int EnumCodePages(int grfFlags, short LangId, [MarshalAs(UnmanagedType.IUnknown)] out object ppEnumCodePage);

		[PreserveSig]
		int GetCharsetInfo([MarshalAs(UnmanagedType.BStr)] string Charset, IntPtr pCharsetInfo);

		[PreserveSig]
		int IsConvertible(int dwSrcEncoding, int dwDstEncoding);

		[PreserveSig]
		int ConvertString(ref int pdwMode, int dwSrcEncoding, int dwDstEncoding, IntPtr pSrcStr, ref int pcSrcSize, IntPtr pDstStr, ref int pcDstSize);

		[PreserveSig]
		int ConvertStringToUnicode(ref int pdwMode, int dwEncoding, IntPtr pSrcStr, ref int pcSrcSize, IntPtr pDstStr, ref int pcDstSize);

		[PreserveSig]
		int ConvertStringFromUnicode(ref int pdwMode, int dwEncoding, IntPtr pSrcStr, ref int pcSrcSize, IntPtr pDstStr, ref int pcDstSize);

		[PreserveSig]
		int ConvertStringReset();

		[PreserveSig]
		int GetRfc1766FromLcid(int Locale, [MarshalAs(UnmanagedType.BStr)] ref string pbstrRfc1766);

		[PreserveSig]
		int GetLcidFromRfc1766(out int pLocale, [MarshalAs(UnmanagedType.BStr)] string bstrRfc1766);

		[PreserveSig]
		int EnumRfc1766(short LangId, [MarshalAs(UnmanagedType.IUnknown)] out object ppEnumRfc1766);

		[PreserveSig]
		int GetRfc1766Info(int Locale, short LangId, IntPtr pRfc1766Info);

		[PreserveSig]
		int CreateConvertCharset(int uiSrcCodePage, int uiDstCodePage, int dwProperty, [MarshalAs(UnmanagedType.IUnknown)] out object ppMLangConvertCharset);

		[PreserveSig]
		int ConvertStringInIStream(ref int pdwMode, int dwFlag, IntPtr lpFallBack, int dwSrcEncoding, int dwDstEncoding, IntPtr pstmIn, IntPtr pstmOut);

		[PreserveSig]
		int ConvertStringToUnicodeEx(ref int pdwMode, int dwEncoding, IntPtr pSrcStr, ref int pcSrcSize, IntPtr pDstStr, ref int pcDstSize, int dwFlag, IntPtr lpFallBack);

		[PreserveSig]
		int ConvertStringFromUnicodeEx(ref int pdwMode, int dwEncoding, IntPtr pSrcStr, ref int pcSrcSize, IntPtr pDstStr, ref int pcDstSize, int dwFlag, IntPtr lpFallBack);

		[PreserveSig]
		int DetectCodepageInIStream(int dwFlag, int dwPrefWinCodePage, IntPtr pstmIn, IntPtr lpEncoding, ref int pnScores);

		[PreserveSig]
		unsafe int DetectInputCodepage(int dwFlag, int dwPrefWinCodePage, byte* pSrcStr, ref int pcSrcSize, DetectEncodingInfo* lpEncoding, ref int pnScores);

		[PreserveSig]
		int ValidateCodePage(int uiCodePage, IntPtr hwnd);

		[PreserveSig]
		int GetCodePageDescription(int uiCodePage, int lcid, IntPtr lpWideCharStr, int cchWideChar);

		[PreserveSig]
		int IsCodePageInstallable(int uiCodePage);

		[PreserveSig]
		int SetMimeDBSource(int dwSource);

		[PreserveSig]
		int GetNumberOfScripts(out int pnScripts);

		[PreserveSig]
		int EnumScripts(int dwFlags, short LangId, [MarshalAs(UnmanagedType.IUnknown)] out object ppEnumScript);

		[PreserveSig]
		int ValidateCodePageEx(int uiCodePage, IntPtr hwnd, int dwfIODControl);
	}
}
