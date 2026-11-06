using System;

namespace QTTabBarLib.Interop
{
	static class NativeCommonControl
	{
		public unsafe static int GetLastColumnFarPos(IntPtr hwndHeader)
		{
			if (hwndHeader != IntPtr.Zero)
			{
				HDITEM* ptr = stackalloc HDITEM[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(HDITEM))];
				ptr->mask = 1;
				int num = 0;
				int num2 = (int)PInvoke.SendMessage(hwndHeader, 4608, 0, 0);
				for (int i = 0; i < num2; i++)
				{
					PInvoke.SendMessage(hwndHeader, 4619, (IntPtr)i, (IntPtr)((void*)ptr));
					num += ptr->cxy;
				}
				return num;
			}
			return -1;
		}
	}
}
