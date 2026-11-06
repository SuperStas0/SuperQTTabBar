using System;

namespace QTTabBarLib
{
	sealed class ViewScrollEventArgs : EventArgs
	{
		public ViewScrollEventArgs(int newVal, double ratio = 0.0)
		{
			this.NewValue = newVal;
			this.Ratio = ratio;
		}

		public int NewValue { get; set; }

		public double Ratio { get; set; }
	}
}
