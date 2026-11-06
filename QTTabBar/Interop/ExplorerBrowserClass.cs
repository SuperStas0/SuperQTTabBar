using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	[Guid("71F96385-DDD6-48D3-A0C1-AE06E8B055FB")]
	[ComImport]
	class ExplorerBrowserClass
	{
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ExplorerBrowserClass();
	}
}
