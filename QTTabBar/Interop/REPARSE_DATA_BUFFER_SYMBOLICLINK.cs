using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	struct REPARSE_DATA_BUFFER_SYMBOLICLINK
	{
		public REPARSE_DATA_BUFFER_HEADER header;

		public ushort SubstituteNameOffset;

		public ushort SubstituteNameLength;

		public ushort PrintNameOffset;

		public ushort PrintNameLength;

		public int Flags;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 16364)]
		public byte[] PathBuffer;
	}
}
