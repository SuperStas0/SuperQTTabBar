using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SHDocVw
{
	[CompilerGenerated]
	[Guid("0002DF05-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[TypeIdentifier]
	[ComImport]
	public interface IWebBrowserApp : IWebBrowser
	{
		void _VtblGap1_29();

		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
