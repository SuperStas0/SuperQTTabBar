using System;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ModalSetter : IDisposable
	{
		ModalSetter(IntPtr hwndExplorer)
		{
			this.hwndExplorer = hwndExplorer;
			if (this.hwndExplorer != IntPtr.Zero)
			{
				PInvoke.SendMessage(this.hwndExplorer, RegisteredMessage.SetModal, (IntPtr)1, IntPtr.Zero);
			}
		}

		public static ModalSetter Activate(IntPtr hwndExplorer)
		{
			return new ModalSetter(hwndExplorer);
		}

		public void Dispose()
		{
			if (this.hwndExplorer != IntPtr.Zero)
			{
				PInvoke.SendMessage(this.hwndExplorer, RegisteredMessage.SetModal, IntPtr.Zero, IntPtr.Zero);
				this.hwndExplorer = IntPtr.Zero;
			}
		}

		IntPtr hwndExplorer;
	}
}
