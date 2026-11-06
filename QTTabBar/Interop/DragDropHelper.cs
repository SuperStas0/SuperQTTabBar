using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;

namespace QTTabBarLib.Interop
{
	[Guid("4657278A-411B-11d2-839A-00C04FD918D0")]
	[SuppressUnmanagedCodeSecurity]
	[ComImport]
	class DragDropHelper
	{
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DragDropHelper();
	}
}
