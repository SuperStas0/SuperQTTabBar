using System;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ReporterToMessageForm : IFileReadReporter
	{
		public ReporterToMessageForm(int count, IntPtr hwndParent)
		{
			this.count = count;
			this.hwndParent = hwndParent;
		}

		public void Progress(int n, int option = 0)
		{
			PInvoke.PostMessage(this.hwndMF, 32768, (IntPtr)n, (IntPtr)option);
		}

		public void SetHwnd(IntPtr hwnd, int n, string fileName)
		{
			this.hwndMF = hwnd;
			IntPtr intPtr = Marshal.StringToCoTaskMemUni(fileName);
			PInvoke.SendMessage(hwnd, 32774, intPtr, IntPtr.Zero);
			PInvoke.SendMessage(hwnd, 32772, (IntPtr)n, (IntPtr)this.count);
			Marshal.FreeCoTaskMem(intPtr);
		}

		public void SetHwnd(IntPtr hwnd)
		{
			this.hwndMF = hwnd;
		}

		public long FileSize { get; set; }

		public IntPtr hwndMF;

		public IntPtr hwndParent;

		int count;
	}
}
