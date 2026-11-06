using System;

namespace QTTabBarLib.Interop
{
	struct REPARSE_DATA_BUFFER_HEADER
	{
		public int ReparseTag;

		public short ReparseDataLength;

		public short Reserved;
	}
}
