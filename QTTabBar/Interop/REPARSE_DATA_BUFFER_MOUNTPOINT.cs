using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	struct REPARSE_DATA_BUFFER_MOUNTPOINT
	{
		public REPARSE_DATA_BUFFER_HEADER header;

		public ushort SubstituteNameOffset;

		public ushort SubstituteNameLength;

		public ushort PrintNameOffset;

		public ushort PrintNameLength;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16368)]
		public byte[] PathBuffer;
	}
}
