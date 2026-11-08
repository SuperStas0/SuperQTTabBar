using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class StallWatch
	{
		static readonly object logLock = new object();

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
				Thread watcher = new Thread(delegate()
				{
					Run(hwnd, target);
				});
				watcher.IsBackground = true;
				watcher.Name = "QTTabBar stall watch";
				watcher.Start();
			}
			catch
			{
			}
		}

		static void Run(IntPtr hwnd, Thread target)
		{
			int nullSince = 0;
			int samples = 0;
			try
			{
				while (PInvoke.IsWindow(hwnd))
				{
					Thread.Sleep(100);
					string why = null;
					IntPtr result;
					if (PInvoke.SendMessageTimeout(hwnd, 0, IntPtr.Zero, IntPtr.Zero, SMTO.ABORTIFHUNG, 250, out result) == IntPtr.Zero)
					{
						why = "no reply to WM_NULL within 250 ms";
					}
					if (PInvoke.GetForegroundWindow() == IntPtr.Zero)
					{
						if (nullSince == 0)
						{
							nullSince = Environment.TickCount | 1;
						}
						else if (why == null && Environment.TickCount - nullSince > 300)
						{
							why = "no foreground window for " + (Environment.TickCount - nullSince) + " ms";
						}
					}
					else
					{
						nullSince = 0;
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
					Write(hwnd, target, why, stack);
				}
			}
			catch
			{
			}
		}

		static void Write(IntPtr hwnd, Thread target, string why, string stack)
		{
			try
			{
				lock (logLock)
				{
					string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "QTTabBarStalls.log");
					StringBuilder sb = new StringBuilder();
					sb.AppendLine(DateTime.Now.ToString("yyyy'/'MM'/'dd' 'HH':'mm':'ss'.'fff") + "  window 0x" + hwnd.ToInt64().ToString("X") + "  thread " + target.ManagedThreadId + " (" + target.ThreadState + ")  " + why);
					sb.AppendLine(stack);
					sb.AppendLine("--------------");
					File.AppendAllText(path, sb.ToString());
				}
			}
			catch
			{
			}
		}
	}
}
