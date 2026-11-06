using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("e07010ec-bc17-44c0-97b0-46c7c95b9edc")]
	[ComImport]
	interface IExplorerPaneVisibility
	{
		[PreserveSig]
		int GetPaneState(ref Guid explorerPane, out ExplorerPaneState peps);
	}
}
