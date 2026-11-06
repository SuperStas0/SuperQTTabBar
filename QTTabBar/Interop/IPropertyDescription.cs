using System;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("6f79d558-3e96-4549-a1d1-7d75d2288814")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	interface IPropertyDescription
	{
		[PreserveSig]
		int GetPropertyKey(out PROPERTYKEY pkey);

		[PreserveSig]
		int GetCanonicalName(out IntPtr ppszName);

		[PreserveSig]
		int GetPropertyType(out VarEnum pvartype);

		[PreserveSig]
		int GetDisplayName(out IntPtr ppszName);

		[PreserveSig]
		int GetEditInvitation(out IntPtr ppszInvite);

		[PreserveSig]
		int GetTypeFlags([In] int mask, out int ppdtFlags);

		[PreserveSig]
		int GetViewFlags(out int ppdvFlags);

		[PreserveSig]
		int GetDefaultColumnWidth(out uint pcxChars);

		[PreserveSig]
		int GetDisplayType(out int pdisplaytype);

		[PreserveSig]
		int GetColumnState(out int pcsFlags);

		[PreserveSig]
		int GetGroupingRange(out int pgr);

		[PreserveSig]
		int GetRelativeDescriptionType(out int prdt);

		[PreserveSig]
		int GetRelativeDescription([In] ref PROPVARIANT propvar1, [In] ref PROPVARIANT propvar2, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDesc1, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDesc2);

		[PreserveSig]
		int GetSortDescription(out int psd);

		[PreserveSig]
		int GetSortDescriptionLabel([MarshalAs(UnmanagedType.Bool)] [In] bool fDescending, out IntPtr ppszDescription);

		[PreserveSig]
		int GetAggregationType(out int paggtype);

		[PreserveSig]
		int GetConditionType(out int pcontype, out int popDefault);

		[PreserveSig]
		int GetEnumTypeList([MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[PreserveSig]
		int CoerceToCanonicalValue(ref PROPVARIANT propvar);

		[PreserveSig]
		int FormatForDisplay([In] ref PROPVARIANT propvar, [In] ref int pdfFlags, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDisplay);

		[PreserveSig]
		int IsValueCanonical([In] ref PROPVARIANT propvar);
	}
}
