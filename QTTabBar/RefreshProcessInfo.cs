using System;

namespace QTTabBarLib
{
	sealed class RefreshProcessInfo
	{
		public RefreshProcessInfo(bool fReBarBackgroundColorTurnedOff)
		{
			this.ReBarBackgroundColorTurnedOff = fReBarBackgroundColorTurnedOff;
		}

		public bool ReBarBackgroundColorTurnedOff;

		public bool MenuRendererChanged;
	}
}
