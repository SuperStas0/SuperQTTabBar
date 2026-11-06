using System;
using System.Runtime.CompilerServices;

namespace QTTabBarLib.Interop
{
	static class UnsafeMethods
	{
		public unsafe static void CopyStringToBuffer(char* pBuffer, int bufferLength, string str)
		{
			int num = Math.Min(bufferLength - 1, str.Length);
			fixed (string text = str)
			{
				char* ptr = text;
				if (ptr != null)
				{
					ptr += RuntimeHelpers.OffsetToStringData / 2;
				}
				char* ptr2 = pBuffer;
				char* ptr3 = ptr;
				for (int i = 0; i < num; i++)
				{
					*(ptr2++) = *(ptr3++);
				}
			}
		}
	}
}
