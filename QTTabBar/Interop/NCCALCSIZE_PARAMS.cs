using System;

namespace QTTabBarLib.Interop
{
	struct NCCALCSIZE_PARAMS
	{
		public RECT rctWindowNew;

		public RECT rctWindowOld;

		public RECT rctClient;

		public unsafe WINDOWPOS* lppos;
	}
}
