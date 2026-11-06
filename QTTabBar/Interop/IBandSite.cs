using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("4CF504B0-DE96-11D0-8B3F-00A0C911E8E5")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IBandSite
	{
		[PreserveSig]
		int AddBand(IntPtr punk);

		[PreserveSig]
		int EnumBands(int uBand, out int pdwBandID);

		[PreserveSig]
		int QueryBand(int dwBandID, out IDeskBand ppstb, out int pdwState, IntPtr pszName, int cchName);

		[PreserveSig]
		int SetBandState(int dwBandID, int dwMask, int dwState);

		[PreserveSig]
		int RemoveBand(int dwBandID);

		[PreserveSig]
		int GetBandObject(int dwBandID, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int SetBandSiteInfo([In] ref BANDSITEINFO pbsinfo);

		[PreserveSig]
		int GetBandSiteInfo(ref BANDSITEINFO pbsinfo);
	}
}
