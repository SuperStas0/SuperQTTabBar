using System;

namespace QTTabBarLib
{
	sealed class UpDownEventArgs : EventArgs
	{
		public UpDownEventArgs(bool fNear)
		{
			this.fNear = fNear;
		}

		public bool Near
		{
			get
			{
				return this.fNear;
			}
		}

		bool fNear;
	}
}
