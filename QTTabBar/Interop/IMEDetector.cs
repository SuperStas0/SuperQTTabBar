using System;

namespace QTTabBarLib.Interop
{
	sealed class IMEDetector : IDisposable
	{
		public IMEDetector(IntPtr hwnd)
		{
			this.hwnd = hwnd;
			this.himc = PInvoke.ImmGetContext(hwnd);
		}

		public bool IsOpen
		{
			get
			{
				return this.himc != IntPtr.Zero && PInvoke.ImmGetOpenStatus(this.himc) && PInvoke.ImmGetCompositionString(this.himc, 16, IntPtr.Zero, 0) > 0;
			}
		}

		public void Dispose()
		{
			if (this.himc != IntPtr.Zero)
			{
				PInvoke.ImmReleaseContext(this.hwnd, this.himc);
				this.himc = IntPtr.Zero;
			}
		}

		IntPtr hwnd;

		IntPtr himc;

		const int GCS_COMPATTR = 16;

		const int IMM_ERROR_NODATA = -1;

		const int IMM_ERROR_GENERAL = -2;
	}
}
