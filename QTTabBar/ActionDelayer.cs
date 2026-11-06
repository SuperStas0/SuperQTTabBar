using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	static class ActionDelayer
	{
		public static void Add(Action action, int msec)
		{
			Timer timer = new Timer();
			timer.Interval = msec;
			timer.Tick += delegate(object s, EventArgs e)
			{
				timer.Stop();
				try
				{
					action();
				}
				catch
				{
				}
				timer.Dispose();
			};
			timer.Start();
		}

		public static void Add(Func<bool> func, int wait, int interval, int retry)
		{
			Timer timer = new Timer();
			timer.Interval = wait;
			int c = 0;
			timer.Tick += delegate(object s, EventArgs e)
			{
				bool flag = false;
				try
				{
					int num = c + 1;
					c = num;
					if (num > retry)
					{
						timer.Dispose();
						return;
					}
					flag = func();
				}
				catch
				{
				}
				if (flag)
				{
					timer.Dispose();
					return;
				}
				timer.Interval = interval;
			};
			timer.Start();
		}
	}
}
