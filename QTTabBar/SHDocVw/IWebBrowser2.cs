using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SHDocVw
{
	[CompilerGenerated]
	[Guid("D30C1661-CDAF-11D0-8A3E-00C04FC9E26E")]
	[DefaultMember("Name")]
	[TypeIdentifier]
	[ComImport]
	public interface IWebBrowser2 : IWebBrowserApp
	{
		void _VtblGap1_1();

		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GoForward();

		void _VtblGap2_3();

		[DispId(-550)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		void _VtblGap3_5();

		[DispId(203)]
		object Document { [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		void _VtblGap4_10();

		[DispId(210)]
		string LocationName { [DispId(210)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		[DispId(211)]
		string LocationURL { [DispId(211)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		[DispId(212)]
		bool Busy { [DispId(212)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		void _VtblGap5_4();

		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		[DispId(-515)]
		int HWND { [DispId(-515)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		void _VtblGap6_6();

		[DispId(404)]
		string StatusText { [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		void _VtblGap7_9();

		[DispId(503)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowBrowserBar([MarshalAs(UnmanagedType.Struct)] [In] ref object pvaClsid, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object pvarShow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object pvarSize);

		[DispId(-525)]
		tagREADYSTATE ReadyState { [DispId(-525)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
