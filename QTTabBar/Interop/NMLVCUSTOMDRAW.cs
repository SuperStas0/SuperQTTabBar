using System;

namespace QTTabBarLib.Interop
{
	struct NMLVCUSTOMDRAW
	{
		public NMCUSTOMDRAW nmcd;

		public int clrText;

		public int clrTextBk;

		public int iSubItem;

		public int dwItemType;

		public int clrFace;

		public int iIconEffect;

		public int iIconPhase;

		public int iPartId;

		public int iStateId;

		public RECT rcText;

		public int uAlign;
	}
}
