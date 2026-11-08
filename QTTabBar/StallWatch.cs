using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class StallWatch
	{
		[StructLayout(LayoutKind.Sequential)]
		struct CWPRETSTRUCT
		{
			public IntPtr lResult;
			public IntPtr lParam;
			public IntPtr wParam;
			public int message;
			public IntPtr hwnd;
		}

		static readonly object logLock = new object();
		static readonly ConcurrentQueue<string> queue = new ConcurrentQueue<string>();
		static HookProc retProc;
		static int fgLoggerTaken;

		public static void Start(IntPtr hwnd)
		{
			try
			{
				string marker = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "QTTabBar", "stallwatch.txt");
				if (!File.Exists(marker))
				{
					return;
				}
				Thread target = Thread.CurrentThread;
				IntPtr hook = IntPtr.Zero;
				if (retProc == null)
				{
					retProc = new HookProc(RetHook);
				}
				hook = PInvoke.SetWindowsHookEx(12, retProc, IntPtr.Zero, PInvoke.GetCurrentThreadId());
				Thread watcher = new Thread(delegate()
				{
					Run(hwnd, target, hook);
				});
				watcher.IsBackground = true;
				watcher.Name = "QTTabBar stall watch";
				watcher.Start();
			}
			catch
			{
			}
		}

		static string MessageName(int m)
		{
			switch (m)
			{
			case 6: return "WM_ACTIVATE";
			case 7: return "WM_SETFOCUS";
			case 8: return "WM_KILLFOCUS";
			case 10: return "WM_ENABLE";
			case 24: return "WM_SHOWWINDOW";
			case 28: return "WM_ACTIVATEAPP";
			case 31: return "WM_CANCELMODE";
			case 33: return "WM_MOUSEACTIVATE";
			case 134: return "WM_NCACTIVATE";
			case 533: return "WM_CAPTURECHANGED";
			}
			return null;
		}

		static IntPtr RetHook(int nCode, IntPtr wParam, IntPtr lParam)
		{
			if (nCode >= 0)
			{
				try
				{
					CWPRETSTRUCT cwp = (CWPRETSTRUCT)Marshal.PtrToStructure(lParam, typeof(CWPRETSTRUCT));
					string name = MessageName(cwp.message);
					if (name != null && queue.Count < 5000)
					{
						queue.Enqueue(Stamp() + "  " + name + "  hwnd=0x" + cwp.hwnd.ToInt64().ToString("X") + " [" + PInvoke.GetClassName(cwp.hwnd) + "]  wParam=0x" + cwp.wParam.ToInt64().ToString("X") + "  lParam=0x" + cwp.lParam.ToInt64().ToString("X") + "  result=" + cwp.lResult.ToInt64());
					}
				}
				catch
				{
				}
			}
			return PInvoke.CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
		}

		static string Stamp()
		{
			return DateTime.Now.ToString("HH':'mm':'ss'.'fff");
		}

		static string Describe(IntPtr h)
		{
			if (h == IntPtr.Zero)
			{
				return "none";
			}
			return "0x" + h.ToInt64().ToString("X") + " [" + PInvoke.GetClassName(h) + "]";
		}

		static void Run(IntPtr hwnd, Thread target, IntPtr hook)
		{
			int nullSince = 0;
			int samples = 0;
			int tick = 0;
			bool logFg = Interlocked.Exchange(ref fgLoggerTaken, 1) == 0;
			IntPtr lastFg = new IntPtr(-1);
			bool lastDown = false;
			try
			{
				while (PInvoke.IsWindow(hwnd))
				{
					Thread.Sleep(20);
					tick++;
					IntPtr fg = PInvoke.GetForegroundWindow();
					if (logFg)
					{
						if (fg != lastFg)
						{
							lastFg = fg;
							queue.Enqueue(Stamp() + "  FOREGROUND -> " + Describe(fg));
						}
						bool down = PInvoke.GetAsyncKeyState(Keys.LButton) < 0;
						if (down != lastDown)
						{
							lastDown = down;
							queue.Enqueue(Stamp() + "  LBUTTON " + (down ? "down" : "up") + "  mouse over " + Describe(PInvoke.WindowFromPoint(Control.MousePosition)));
						}
					}
					Flush();
					if (fg == IntPtr.Zero)
					{
						if (nullSince == 0)
						{
							nullSince = Environment.TickCount | 1;
						}
					}
					else
					{
						nullSince = 0;
					}
					if (tick % 5 != 0)
					{
						continue;
					}
					string why = null;
					IntPtr result;
					if (PInvoke.SendMessageTimeout(hwnd, 0, IntPtr.Zero, IntPtr.Zero, SMTO.ABORTIFHUNG, 250, out result) == IntPtr.Zero)
					{
						why = "no reply to WM_NULL within 250 ms";
					}
					else if (nullSince != 0 && Environment.TickCount - nullSince > 300)
					{
						why = "no foreground window for " + (Environment.TickCount - nullSince) + " ms";
					}
					if (why == null)
					{
						samples = 0;
						continue;
					}
					if (samples >= 12)
					{
						continue;
					}
					samples++;
					string stack;
					try
					{
						target.Suspend();
						try
						{
							stack = new StackTrace(target, false).ToString();
						}
						finally
						{
							target.Resume();
						}
					}
					catch (Exception ex)
					{
						stack = "capture failed: " + ex.GetType().Name + ": " + ex.Message;
					}
					queue.Enqueue(Stamp() + "  STALL window 0x" + hwnd.ToInt64().ToString("X") + "  thread " + target.ManagedThreadId + " (" + target.ThreadState + ")  " + why + Environment.NewLine + stack + "--------------");
				}
			}
			catch
			{
			}
			Flush();
			try
			{
				if (hook != IntPtr.Zero)
				{
					PInvoke.UnhookWindowsHookEx(hook);
				}
			}
			catch
			{
			}
		}

		static void Flush()
		{
			if (queue.IsEmpty)
			{
				return;
			}
			try
			{
				lock (logLock)
				{
					StringBuilder sb = new StringBuilder();
					string line;
					while (queue.TryDequeue(out line))
					{
						sb.AppendLine(line);
					}
					string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "QTTabBarStalls.log");
					File.AppendAllText(path, sb.ToString());
				}
			}
			catch
			{
			}
		}
	}
}
