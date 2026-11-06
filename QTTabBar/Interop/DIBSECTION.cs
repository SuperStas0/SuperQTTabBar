using System;

namespace QTTabBarLib.Interop
{
	struct DIBSECTION
	{
		public BITMAP dsBm;

		public BITMAPINFOHEADER dsBmih;

		public int dsBitfields1;

		public int dsBitfields2;

		public int dsBitfields3;

		public IntPtr dshSection;

		public int dsOffset;
	}
}
