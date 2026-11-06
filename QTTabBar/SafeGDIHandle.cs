using System;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class SafeGDIHandle : SafeHandle
	{
		public SafeGDIHandle(IntPtr handle) : base(IntPtr.Zero, true)
		{
			base.SetHandle(handle);
		}

		public override bool IsInvalid
		{
			get
			{
				return this.handle == IntPtr.Zero;
			}
		}

		protected override bool ReleaseHandle()
		{
			if (this.IsInvalid)
			{
				return true;
			}
			bool result = PInvoke.DeleteObject(this.handle);
			this.handle = IntPtr.Zero;
			return result;
		}

		public static implicit operator IntPtr(SafeGDIHandle sdh)
		{
			return sdh.handle;
		}
	}
}
