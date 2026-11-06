using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class WindowSubclass
	{
		public WindowSubclass(IntPtr hwnd, WindowSubclass.SubclassingProcedure proc)
		{
			if (hwnd == IntPtr.Zero)
			{
				throw new ArgumentNullException("hwnd is NULL.");
			}
			this.proc = proc;
			this.ID = (IntPtr)(WindowSubclass.idIncremental++);
			this.AssignHandle(hwnd);
		}

		public IntPtr Handle { get; set; }

		void AssignHandle(IntPtr hwnd)
		{
			SUBCLASSPROC subclassproc = new SUBCLASSPROC(this.subClassProcCore);
			this.gchSubClassProc = GCHandle.Alloc(subclassproc);
			this.fp = Marshal.GetFunctionPointerForDelegate<SUBCLASSPROC>(subclassproc);
			if (PInvoke.SetWindowSubclass(hwnd, this.fp, this.ID, IntPtr.Zero))
			{
				this.Handle = hwnd;
			}
		}

		public void ReleaseHandle()
		{
			this.Disabled = true;
			this.proc = null;
			if (this.Handle != IntPtr.Zero)
			{
				if (!PInvoke.RemoveWindowSubclass(this.Handle, this.fp, this.ID))
				{
					return;
				}
				this.Handle = IntPtr.Zero;
				if (this.gchSubClassProc.IsAllocated)
				{
					this.gchSubClassProc.Free();
					return;
				}
			}
		}

		public void ReleaseHandleAsync()
		{
			this.Disabled = true;
			if (this.Handle != IntPtr.Zero)
			{
				PInvoke.PostMessage(this.Handle, RegisteredMessage.Unsubclass, this.ID, IntPtr.Zero);
			}
		}

		public void DefaultWindowProcedure(ref Message m)
		{
			try
			{
				if (this.Handle != IntPtr.Zero && this.Handle == m.HWnd)
				{
					m.Result = PInvoke.DefSubclassProc(m.HWnd, m.Msg, m.WParam, m.LParam);
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		IntPtr subClassProcCore(IntPtr hWnd, int uMsg, IntPtr wParam, IntPtr lParam, IntPtr uIdSubclass, IntPtr dwRefData)
		{
			try
			{
				if (this.ID != uIdSubclass || this.Handle != hWnd)
				{
					return IntPtr.Zero;
				}
				if (uMsg == 130)
				{
					this.ReleaseHandle();
					return PInvoke.DefSubclassProc(hWnd, uMsg, wParam, lParam);
				}
				if (!this.Disabled && this.proc != null)
				{
					Message message = Message.Create(hWnd, uMsg, wParam, lParam);
					try
					{
						if (this.proc(ref message))
						{
							return message.Result;
						}
					}
					catch (Exception ex)
					{
						DebugUtil.AppendToCriticalExceptionLog(ex, "msg: " + message.Msg.ToHexString());
					}
				}
				if (uMsg == RegisteredMessage.Unsubclass && wParam == this.ID)
				{
					this.ReleaseHandle();
					return IntPtr.Zero;
				}
			}
			catch (Exception ex2)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex2, "1");
			}
			IntPtr result;
			try
			{
				result = PInvoke.DefSubclassProc(hWnd, uMsg, wParam, lParam);
			}
			catch (Exception ex3)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex3, "2");
				result = IntPtr.Zero;
			}
			return result;
		}

		static volatile int idIncremental;

		GCHandle gchSubClassProc;

		IntPtr fp;

		IntPtr ID;

		WindowSubclass.SubclassingProcedure proc;

		public volatile bool Disabled;

		public delegate bool SubclassingProcedure(ref Message msg);
	}
}
