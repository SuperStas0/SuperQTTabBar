using System;
using System.Runtime.InteropServices;

namespace QTTabBarLib.Interop
{
	static class QMarshal
	{
		public static int ReleaseComObject(object o)
		{
			if (o != null && Marshal.IsComObject(o))
			{
				return Marshal.ReleaseComObject(o);
			}
			return -1;
		}

		public static int FinalReleaseComObject(object o)
		{
			if (o != null && Marshal.IsComObject(o))
			{
				return Marshal.FinalReleaseComObject(o);
			}
			return -1;
		}
	}
}
