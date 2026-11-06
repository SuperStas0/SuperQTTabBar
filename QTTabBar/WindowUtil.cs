using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class WindowUtil
	{
		public unsafe static bool GetListView(IShellBrowser shellBrowser, out IntPtr hwndListView, out IntPtr hwndShellView)
		{
			hwndListView = (hwndShellView = IntPtr.Zero);
			IShellView shellView = null;
			try
			{
				if (shellBrowser != null && shellBrowser.QueryActiveShellView(out shellView) == 0)
				{
					shellView.GetWindow(out hwndShellView);
					if (hwndShellView != IntPtr.Zero)
					{
						IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
						EnumWndProcUnsafe enumWndProcUnsafe = new EnumWndProcUnsafe(WindowUtil.callbackEnumChildProc_ListView);
						PInvoke.EnumChildWindows(hwndShellView, enumWndProcUnsafe, (void*)ptr);
						GC.KeepAlive(enumWndProcUnsafe);
						hwndListView = *ptr;
						if (hwndListView != IntPtr.Zero)
						{
							return PInvoke.GetClassName(hwndListView) == "SysListView32";
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				QMarshal.ReleaseComObject(shellView);
			}
			return false;
		}

		public unsafe static bool GetListView(IShellView shellView, out IntPtr hwndListView, out IntPtr hwndShellView)
		{
			hwndListView = (hwndShellView = IntPtr.Zero);
			try
			{
				shellView.GetWindow(out hwndShellView);
				if (hwndShellView != IntPtr.Zero)
				{
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					EnumWndProcUnsafe enumWndProcUnsafe = new EnumWndProcUnsafe(WindowUtil.callbackEnumChildProc_ListView);
					PInvoke.EnumChildWindows(hwndShellView, enumWndProcUnsafe, (void*)ptr);
					GC.KeepAlive(enumWndProcUnsafe);
					hwndListView = *ptr;
					if (hwndListView != IntPtr.Zero)
					{
						return PInvoke.GetClassName(hwndListView) == "SysListView32";
					}
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		public static IntPtr GetListView(IShellBrowser shellBrowser)
		{
			IntPtr result;
			IntPtr intPtr;
			WindowUtil.GetListView(shellBrowser, out result, out intPtr);
			return result;
		}

		public static IntPtr GetShellTabWindowClass(IntPtr hwndExplorer)
		{
			return PInvoke.FindWindowEx(hwndExplorer, IntPtr.Zero, "ShellTabWindowClass", null);
		}

		public static IntPtr GetShellTabWindowClass(IShellBrowser shellBrowser)
		{
			IntPtr zero = IntPtr.Zero;
			if (shellBrowser != null)
			{
				shellBrowser.GetWindow(out zero);
			}
			return zero;
		}

		public static IntPtr GetDUIViewWndClassName(IShellBrowser shellBrowser)
		{
			return PInvoke.FindWindowEx(WindowUtil.GetShellTabWindowClass(shellBrowser), IntPtr.Zero, "DUIViewWndClassName", null);
		}

		public static IntPtr GetControlPanelView(IShellBrowser shellBrowser)
		{
			IOleWindow oleWindow = shellBrowser as IOleWindow;
			if (oleWindow != null)
			{
				IntPtr intPtr;
				oleWindow.GetWindow(out intPtr);
				if (intPtr != IntPtr.Zero)
				{
					IntPtr intPtr2 = PInvoke.FindWindowEx(intPtr, IntPtr.Zero, "DUIViewWndClassName", null);
					if (intPtr2 != IntPtr.Zero)
					{
						IntPtr intPtr3 = PInvoke.FindWindowEx(intPtr2, IntPtr.Zero, "DirectUIHWND", null);
						if (intPtr3 != IntPtr.Zero)
						{
							IntPtr intPtr4 = PInvoke.FindWindowEx(intPtr3, IntPtr.Zero, "CtrlNotifySink", null);
							if (intPtr4 != IntPtr.Zero)
							{
								IntPtr intPtr5 = PInvoke.FindWindowEx(intPtr4, IntPtr.Zero, "XBabyHost", null);
								if (intPtr5 != IntPtr.Zero)
								{
									return PInvoke.FindWindowEx(intPtr5, IntPtr.Zero, "DirectUIHWND", null);
								}
							}
							return intPtr3;
						}
					}
				}
			}
			return IntPtr.Zero;
		}

		public unsafe static IntPtr GetTravelToolbar(IntPtr hwndExplorer)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			EnumWndProcUnsafe enumWndProcUnsafe = new EnumWndProcUnsafe(WindowUtil.callbackEnumChildProc_TravelBand);
			PInvoke.EnumChildWindows(hwndExplorer, enumWndProcUnsafe, (void*)ptr);
			GC.KeepAlive(enumWndProcUnsafe);
			IntPtr intPtr = *ptr;
			if (intPtr != IntPtr.Zero)
			{
				return PInvoke.FindWindowEx(intPtr, IntPtr.Zero, "ToolbarWindow32", null);
			}
			return IntPtr.Zero;
		}

		public unsafe static IntPtr GetUpButtonToolbar(IntPtr hwndExplorer)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			EnumWndProcUnsafe enumWndProcUnsafe = new EnumWndProcUnsafe(WindowUtil.callbackEnumChildProc_UpBand);
			PInvoke.EnumChildWindows(hwndExplorer, enumWndProcUnsafe, (void*)ptr);
			GC.KeepAlive(enumWndProcUnsafe);
			IntPtr intPtr = *ptr;
			if (intPtr != IntPtr.Zero)
			{
				return PInvoke.FindWindowEx(intPtr, IntPtr.Zero, "ToolbarWindow32", null);
			}
			return IntPtr.Zero;
		}

		public unsafe static IntPtr GetAddressBandRoot(IntPtr hwndExplorer)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			EnumWndProcUnsafe enumWndProcUnsafe = new EnumWndProcUnsafe(WindowUtil.callbackEnumChildProc_AddressBandRoot);
			PInvoke.EnumChildWindows(hwndExplorer, enumWndProcUnsafe, (void*)ptr);
			GC.KeepAlive(enumWndProcUnsafe);
			return *ptr;
		}

		public unsafe static IntPtr GetSearchBox(IntPtr hwndExplorer)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			EnumWndProcUnsafe enumWndProcUnsafe = new EnumWndProcUnsafe(WindowUtil.callbackEnumChildProc_SearchBand);
			PInvoke.EnumChildWindows(hwndExplorer, enumWndProcUnsafe, (void*)ptr);
			GC.KeepAlive(enumWndProcUnsafe);
			IntPtr intPtr = *ptr;
			if (intPtr != IntPtr.Zero)
			{
				return PInvoke.FindWindowEx(intPtr, IntPtr.Zero, "Search Box", null);
			}
			return IntPtr.Zero;
		}

		public unsafe static IntPtr GetBreadcrumbParent(IntPtr hwndExplorer)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			EnumWndProcUnsafe enumWndProcUnsafe = new EnumWndProcUnsafe(WindowUtil.callbackEnumChildProc_BreadcrumbParent);
			PInvoke.EnumChildWindows(hwndExplorer, enumWndProcUnsafe, (void*)ptr);
			GC.KeepAlive(enumWndProcUnsafe);
			return *ptr;
		}

		public static IntPtr GetTreeView(IShellBrowser shellBrowser)
		{
			IntPtr hwndParent;
			if (shellBrowser != null && shellBrowser.GetControlWindow(3U, out hwndParent) == 0)
			{
				return PInvoke.FindWindowEx(hwndParent, IntPtr.Zero, "SysTreeView32", null);
			}
			return IntPtr.Zero;
		}

		public static IntPtr GetDesktopHwnd()
		{
			IntPtr desktopShellView = WindowUtil.GetDesktopShellView();
			if (!(desktopShellView != IntPtr.Zero))
			{
				return IntPtr.Zero;
			}
			return PInvoke.FindWindowEx(desktopShellView, IntPtr.Zero, "SysListView32", null);
		}

		public static IntPtr GetDesktopShellView()
		{
			IntPtr intPtr = PInvoke.FindWindowEx(PInvoke.FindWindowEx(IntPtr.Zero, IntPtr.Zero, "Progman", null), IntPtr.Zero, "SHELLDLL_DefView", null);
			if (intPtr == IntPtr.Zero)
			{
				IntPtr intPtr2 = IntPtr.Zero;
				while ((intPtr2 = PInvoke.FindWindowEx(IntPtr.Zero, intPtr2, "WorkerW", null)) != IntPtr.Zero && !((intPtr = PInvoke.FindWindowEx(intPtr2, IntPtr.Zero, "SHELLDLL_DefView", null)) != IntPtr.Zero))
				{
				}
			}
			return intPtr;
		}

		public static IntPtr GetShellTrayWnd()
		{
			return PInvoke.FindWindowEx(IntPtr.Zero, IntPtr.Zero, "Shell_TrayWnd", null);
		}

		public static IEnumerable<IntPtr> EnumExplorerWindows()
		{
			IntPtr hwnd = IntPtr.Zero;
			while ((hwnd = PInvoke.FindWindowEx(IntPtr.Zero, hwnd, "CabinetWClass", null)) != IntPtr.Zero)
			{
				yield return hwnd;
			}
			yield break;
		}

		unsafe static bool callbackEnumChildProc_ListView(IntPtr hwnd, void* lParam)
		{
			string className = PInvoke.GetClassName(hwnd);
			if (className == "DirectUIHWND" || className == "SysListView32")
			{
				if (lParam != null)
				{
					*(IntPtr*)lParam = hwnd;
				}
				return false;
			}
			return true;
		}

		unsafe static bool callbackEnumChildProc_TravelBand(IntPtr hwnd, void* lParam)
		{
			if (PInvoke.GetClassName(hwnd) == "TravelBand")
			{
				if (lParam != null)
				{
					*(IntPtr*)lParam = hwnd;
				}
				return false;
			}
			return true;
		}

		unsafe static bool callbackEnumChildProc_UpBand(IntPtr hwnd, void* lParam)
		{
			if (PInvoke.GetClassName(hwnd) == "UpBand")
			{
				if (lParam != null)
				{
					*(IntPtr*)lParam = hwnd;
				}
				return false;
			}
			return true;
		}

		unsafe static bool callbackEnumChildProc_AddressBandRoot(IntPtr hwnd, void* lParam)
		{
			if (PInvoke.GetClassName(hwnd) == "Address Band Root")
			{
				if (lParam != null)
				{
					*(IntPtr*)lParam = hwnd;
				}
				return false;
			}
			return true;
		}

		unsafe static bool callbackEnumChildProc_SearchBand(IntPtr hwnd, void* lParam)
		{
			if (PInvoke.GetClassName(hwnd) == "UniversalSearchBand")
			{
				if (lParam != null)
				{
					*(IntPtr*)lParam = hwnd;
				}
				return false;
			}
			return true;
		}

		unsafe static bool callbackEnumChildProc_BreadcrumbParent(IntPtr hwnd, void* lParam)
		{
			if (PInvoke.GetClassName(hwnd) == "Breadcrumb Parent")
			{
				if (lParam != null)
				{
					*(IntPtr*)lParam = hwnd;
				}
				return false;
			}
			return true;
		}

		public static IntPtr GetDesktopToolWindow()
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar", true))
			{
				if (registryKey != null)
				{
					return RegistryUtil.ReadPtr("DesktopToolWindow", registryKey);
				}
			}
			return IntPtr.Zero;
		}

		public static int GetShellProcessID()
		{
			IntPtr intPtr = PInvoke.FindWindowEx(IntPtr.Zero, IntPtr.Zero, "Progman", "Program Manager");
			if (intPtr != IntPtr.Zero)
			{
				return PInvoke.GetWindowProcessId(intPtr);
			}
			return 0;
		}

		public static bool DesktopHasFocus
		{
			get
			{
				IntPtr intPtr = IntPtr.Zero;
				while (IntPtr.Zero != (intPtr = PInvoke.FindWindowEx(IntPtr.Zero, intPtr, "WorkerW", null)))
				{
					if (PInvoke.FindWindowEx(intPtr, IntPtr.Zero, "SHELLDLL_DefView", null) != IntPtr.Zero)
					{
						return intPtr == PInvoke.GetForegroundWindow();
					}
				}
				return false;
			}
		}

		public static bool ControlPanelHasFocus(IShellBrowser shellBrowser)
		{
			IntPtr controlPanelView = WindowUtil.GetControlPanelView(shellBrowser);
			if (controlPanelView != IntPtr.Zero)
			{
				IntPtr focus = PInvoke.GetFocus();
				if (focus != IntPtr.Zero)
				{
					return focus == controlPanelView || PInvoke.IsChild(controlPanelView, focus);
				}
			}
			return false;
		}

		public unsafe static bool IsToolbarLocked(IntPtr hwndReBar)
		{
			REBARBANDINFO* ptr = stackalloc REBARBANDINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(REBARBANDINFO))];
			ptr->cbSize = sizeof(REBARBANDINFO);
			ptr->fMask = 1;
			return IntPtr.Zero != PInvoke.SendMessage(hwndReBar, 1052, null, (void*)ptr) && (ptr->fStyle & 256) != 0;
		}

		public static void LockToolbar(bool fLock, IntPtr hwndExplr, IntPtr hwndReBar)
		{
			if (WindowUtil.IsToolbarLocked(hwndReBar) ^ fLock)
			{
				PInvoke.SendMessage(WindowUtil.GetShellTabWindowClass(hwndExplr), 273, (IntPtr)41484, IntPtr.Zero);
			}
		}

		public static bool BringExplorerToFront(IntPtr hwndExplr)
		{
			bool flag = PInvoke.IsIconic(hwndExplr);
			PInvoke.ShowWindow(hwndExplr, flag ? SHOWWINDOW.RESTORE : SHOWWINDOW.SHOW);
			PInvoke.SetForegroundWindow(hwndExplr);
			return flag;
		}

		public static void CloseExplorer(IntPtr hwndExplr, WMCLOSEARG nCode)
		{
			PInvoke.SendMessage(hwndExplr, 16, IntPtr.Zero, (IntPtr)((int)nCode));
		}

		public static bool AddressBarHasFocus()
		{
			IntPtr intPtr = PInvoke.GetFocus();
			if (intPtr != IntPtr.Zero && PInvoke.GetClassName(intPtr) == "Edit")
			{
				while ((intPtr = PInvoke.GetWindowLongPtr(intPtr, GWL.HWNDPARENT)) != IntPtr.Zero)
				{
					if (PInvoke.GetClassName(intPtr) == "Address Band Root")
					{
						return true;
					}
				}
			}
			return false;
		}

		public static bool SearchBarHasFocus()
		{
			IntPtr intPtr = PInvoke.GetFocus();
			if (intPtr != IntPtr.Zero && PInvoke.GetClassName(intPtr) == "DirectUIHWND")
			{
				while ((intPtr = PInvoke.GetWindowLongPtr(intPtr, GWL.HWNDPARENT)) != IntPtr.Zero)
				{
					if (PInvoke.GetClassName(intPtr) == "UniversalSearchBand")
					{
						return true;
					}
				}
			}
			return false;
		}

		public static int GetFolderBandHeight(IntPtr hwndShellTab)
		{
			if (QEnvironment.IsWindows7 && WindowUtil.folderBandHeight == 0)
			{
				WindowUtil.folderBandHeight = QUIAutomation.GetFolderBandModuleInnerHeight(hwndShellTab);
			}
			return WindowUtil.folderBandHeight;
		}

		public static bool MouseCursorIsOnTheBorder(IntPtr hwnd, int nchittest, Point pntMouse)
		{
			if (!Config.Bool(Scts.LockWindowSize))
			{
				return (IntPtr)nchittest == PInvoke.SendMessage(hwnd, 132, IntPtr.Zero, MCR.MAKELPARAM(pntMouse));
			}
			Rectangle windowRect = PInvoke.GetWindowRect(hwnd);
			if (nchittest != 10)
			{
				return nchittest == 15 && (windowRect.Left < pntMouse.X && pntMouse.X <= windowRect.Right && windowRect.Bottom - 8 <= pntMouse.Y) && pntMouse.Y < windowRect.Bottom;
			}
			return windowRect.Left < pntMouse.X && pntMouse.X <= windowRect.Left + 8 && windowRect.Top <= pntMouse.Y && pntMouse.Y < windowRect.Bottom;
		}

		public static bool MouseCursorIsInFolderBand(IntPtr hwndShellTab, IntPtr hwndListView, ExplorerManager.ToolbarManager toolBarManager)
		{
			return (hwndListView != IntPtr.Zero && WindowUtil.mouseCursorIsInFolderBandCore(hwndShellTab, hwndListView)) || (toolBarManager.IsSecondViewBarVisible && toolBarManager.SecondViewBar.MouseCursorIsOnFolderBand()) || (toolBarManager.IsThirdViewBarVisible && toolBarManager.ThirdViewBar.MouseCursorIsOnFolderBand());
		}

		public static bool mouseCursorIsInFolderBandCore(IntPtr hwndShellTab, IntPtr hwndListView)
		{
			IntPtr intPtr = PInvoke.FindWindowEx(hwndShellTab, IntPtr.Zero, "DUIViewWndClassName", null);
			if (intPtr != IntPtr.Zero)
			{
				Point mousePosition = Control.MousePosition;
				if (PInvoke.WindowFromPoint(mousePosition) == PInvoke.FindWindowEx(intPtr, IntPtr.Zero, "DirectUIHWND", null))
				{
					Rectangle windowRect = PInvoke.GetWindowRect(intPtr);
					Rectangle windowRect2 = PInvoke.GetWindowRect(hwndListView);
					if (windowRect.Contains(mousePosition) && mousePosition.Y < windowRect2.Top)
					{
						return true;
					}
				}
			}
			return false;
		}

		public static void HideBasebarCloseButton(IntPtr hwndRebar)
		{
			IntPtr intPtr = PInvoke.FindWindowEx(hwndRebar, IntPtr.Zero, "ToolbarWindow32", null);
			if (intPtr != IntPtr.Zero)
			{
				PInvoke.SetWindowPos(intPtr, W32.HWND_TOP, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOZORDER | SWP.NOACTIVATE | SWP.HIDEWINDOW);
			}
		}

		public static byte SetTransparency(IntPtr hwndExplorer, byte alpha)
		{
			alpha = (byte)Math.Min(255, Math.Max(20, (int)alpha));
			PInvoke.SetWindowLongPtr(hwndExplorer, GWL.EXSTYLE, PInvoke.Ptr_OP_OR(PInvoke.GetWindowLongPtr(hwndExplorer, GWL.EXSTYLE), 524288));
			PInvoke.SetLayeredWindowAttributes(hwndExplorer, 0, alpha, 2);
			if (alpha == 255)
			{
				PInvoke.SetWindowLongPtr(hwndExplorer, GWL.EXSTYLE, PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(hwndExplorer, GWL.EXSTYLE), -524289));
			}
			return alpha;
		}

		public static bool InDragDropProcess
		{
			get
			{
				IntPtr intPtr = IntPtr.Zero;
				while (IntPtr.Zero != (intPtr = PInvoke.FindWindowEx(W32.HWND_MESSAGE, intPtr, "CLIPBRDWNDCLASS", null)))
				{
					GUITHREADINFO guithreadinfo = default(GUITHREADINFO);
					guithreadinfo.cbSize = Marshal.SizeOf<GUITHREADINFO>(guithreadinfo);
					if (PInvoke.GetGUIThreadInfo(PInvoke.GetWindowThreadID(intPtr), ref guithreadinfo) && guithreadinfo.hwndCapture == intPtr)
					{
						return true;
					}
				}
				return false;
			}
		}

		public static void SetRedraw(IntPtr hwnd, bool fRedraw)
		{
			PInvoke.SendMessage(hwnd, 11, fRedraw ? 1 : 0, 0);
		}

		public static bool IsTopmost(IntPtr hwnd)
		{
			return PInvoke.Ptr_OP_AND(PInvoke.GetWindowLongPtr(hwnd, GWL.EXSTYLE), 8) != IntPtr.Zero;
		}

		public static void RedrawNonClientArea(IntPtr hwnd)
		{
			if (PInvoke.GetForegroundWindow() == hwnd)
			{
				Rectangle windowRect = PInvoke.GetWindowRect(hwnd);
				IntPtr hWndInsertAfter = WindowUtil.IsTopmost(hwnd) ? W32.HWND_TOPMOST : W32.HWND_TOP;
				PInvoke.SetWindowPos(hwnd, hWndInsertAfter, 0, 0, windowRect.Width + 1, windowRect.Height, SWP.NOMOVE | SWP.FRAMECHANGED);
				PInvoke.SetWindowPos(hwnd, hWndInsertAfter, 0, 0, windowRect.Width, windowRect.Height, SWP.NOMOVE | SWP.FRAMECHANGED);
			}
		}

		public static bool IsAtBottomOfScreen(IntPtr hwnd)
		{
			Rectangle workingArea = Screen.FromHandle(hwnd).WorkingArea;
			Rectangle bounds = new Win32Window(hwnd).Bounds;
			return Math.Abs(workingArea.Bottom - bounds.Bottom) < 64 && !PInvoke.IsZoomed(hwnd);
		}

		public static bool ValidateBounds(int[] bounds)
		{
			if (bounds != null && bounds.Length == 4)
			{
				Point pt = new Point(bounds[0], bounds[1]);
				Screen[] allScreens = Screen.AllScreens;
				for (int i = 0; i < allScreens.Length; i++)
				{
					if (allScreens[i].Bounds.Contains(pt))
					{
						return true;
					}
				}
			}
			return false;
		}

		public static bool GetFormStartBounds(Form form, string valName, bool fNoWindowPos = false)
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
			{
				if (registryKey != null)
				{
					byte[] array = registryKey.GetValue(valName) as byte[];
					if (array != null && array.Length == 16)
					{
						int[] array2 = RegistryUtil.ByteToInt32(array);
						if (WindowUtil.ValidateBounds(array2))
						{
							if (fNoWindowPos)
							{
								form.Size = new Size(array2[2], array2[3]);
							}
							else
							{
								form.StartPosition = FormStartPosition.Manual;
								form.Bounds = new Rectangle(array2[0], array2[1], array2[2], array2[3]);
							}
							return true;
						}
					}
				}
			}
			return false;
		}

		public static void SetFormStartBounds(Form form, string valName)
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, true))
				{
					Rectangle rectangle = (form.WindowState != FormWindowState.Normal) ? form.RestoreBounds : form.Bounds;
					if (form is DpiAwareForm)
					{
						float num = (float)DpiManager.GetDpiFromPoint(rectangle.Location) / 96f;
						rectangle.Width = QMath.Round((float)rectangle.Width / num);
						rectangle.Height = QMath.Round((float)rectangle.Height / num);
					}
					registryKey.SetValue(valName, RegistryUtil.Int32ToByte(new int[]
					{
						rectangle.Left,
						rectangle.Top,
						rectangle.Width,
						rectangle.Height
					}));
				}
			}
			catch (Exception)
			{
			}
		}

		public static void GetColumnWidths(ListView.ColumnHeaderCollection columns, string valName)
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
			{
				if (registryKey != null)
				{
					byte[] array = registryKey.GetValue(valName) as byte[];
					if (array != null && array.Length % 4 == 0)
					{
						int[] array2 = RegistryUtil.ByteToInt32(array);
						for (int i = 0; i < columns.Count; i++)
						{
							if (i < array2.Length)
							{
								columns[i].Width = array2[i];
							}
						}
					}
				}
			}
		}

		public static void SetColumnWidths(ListView.ColumnHeaderCollection columns, string valName)
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, true))
				{
					registryKey.SetValue(valName, RegistryUtil.Int32ToByte((from ColumnHeader c in columns
					select c.Width).ToArray<int>()));
				}
			}
			catch (Exception)
			{
			}
		}

		public static void GetColumnOrder(ListView.ColumnHeaderCollection columns, string valName)
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
			{
				if (registryKey != null)
				{
					byte[] array = registryKey.GetValue(valName) as byte[];
					if (array != null && array.Length == columns.Count * 4)
					{
						int[] array2 = RegistryUtil.ByteToInt32(array);
						for (int i = 0; i < columns.Count; i++)
						{
							if (i < array2.Length)
							{
								columns[i].DisplayIndex = array2[i];
							}
						}
					}
				}
			}
		}

		public static void SetColumnOrder(ListView.ColumnHeaderCollection columns, string valName)
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, true))
				{
					registryKey.SetValue(valName, RegistryUtil.Int32ToByte((from ColumnHeader c in columns
					select c.DisplayIndex).ToArray<int>()));
				}
			}
			catch (Exception)
			{
			}
		}

		public static void MoveWindow(IntPtr hwndExplorerManager, Point pntScreen)
		{
			if (!pntScreen.IsEmpty)
			{
				Rectangle workingArea = Screen.FromPoint(pntScreen).WorkingArea;
				InterProcessCommunication.SendSerializedData<int>(hwndExplorerManager, IntPtr.Zero, 9, new int[]
				{
					workingArea.X,
					workingArea.Y,
					workingArea.Width,
					workingArea.Height
				}, 0, 0, 0);
			}
		}

		public static bool OpenExplorerWithVerb(ShellItem shellItem, string verb, bool fAsync = false)
		{
			SHELLEXECUTEINFO shellexecuteinfo = default(SHELLEXECUTEINFO);
			shellexecuteinfo.cbSize = Marshal.SizeOf<SHELLEXECUTEINFO>(shellexecuteinfo);
			shellexecuteinfo.nShow = SHOWWINDOW.SHOWNORMAL;
			shellexecuteinfo.fMask = (SEEMASK.IDLIST | SEEMASK.FLAG_NO_UI | (fAsync ? SEEMASK.ASYNCOK : SEEMASK.NOASYNC));
			shellexecuteinfo.lpIDList = shellItem;
			if (!string.IsNullOrEmpty(verb))
			{
				shellexecuteinfo.lpVerb = Marshal.StringToCoTaskMemUni(verb);
			}
			else if (shellItem.IsStream && shellItem.IsBrowsable && !shellItem.IsFileSystemAncestor && shellItem.HasPath)
			{
				shellexecuteinfo.lpVerb = Marshal.StringToCoTaskMemUni("opennewwindow");
			}
			bool result;
			try
			{
				result = PInvoke.ShellExecuteEx(ref shellexecuteinfo);
			}
			finally
			{
				if (shellexecuteinfo.lpVerb != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(shellexecuteinfo.lpVerb);
				}
			}
			return result;
		}

		public static bool OpenExplorerWithVerb(ShellItem shellItem, FolderVerb verb, bool fAsync = false)
		{
			return WindowUtil.OpenExplorerWithVerb(shellItem, WindowUtil.verbToString(verb), fAsync);
		}

		static string verbToString(FolderVerb verb)
		{
			switch (verb)
			{
			case FolderVerb.Open:
				return "open";
			case FolderVerb.OpenNewWindow:
				return "opennewwindow";
			case FolderVerb.OpenInTab:
				return "QTTabBar.openInTab";
			case FolderVerb.OpenNewProcess:
				return "opennewprocess";
			case FolderVerb.Explore:
				return "explore";
			case FolderVerb.OpenNewWindow2:
				return "QTTabBar.openNewWindow";
			default:
				return null;
			}
		}

		public static bool SetAppUserModelID(IntPtr hwnd, string strAppUserModelID)
		{
			PROPVARIANT propvariant;
			if (PInvoke.InitPropVariantFromString(strAppUserModelID, out propvariant))
			{
				object obj = null;
				try
				{
					if (PInvoke.SHGetPropertyStoreForWindow(hwnd, COMGUIDS.IID_IPropertyStore, out obj) == 0)
					{
						IPropertyStore propertyStore = obj as IPropertyStore;
						if (propertyStore != null)
						{
							PROPERTYKEY propertykey = default(PROPERTYKEY);
							propertykey.fmtid = COMGUIDS.FMTID_AppUserModel_ID;
							propertykey.pid = 5;
							return propertyStore.SetValue(ref propertykey, ref propvariant) == 0;
						}
					}
				}
				finally
				{
					if (obj != null)
					{
						Marshal.ReleaseComObject(obj);
					}
					PInvoke.PropVariantClear(ref propvariant);
				}
				return false;
			}
			return false;
		}

		public unsafe static void SendKey(Keys key)
		{
			INPUT* ptr = stackalloc INPUT[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(INPUT))];
			INPUT* ptr2 = ptr;
			ptr2->type = 1U;
			ptr2->Union.ki = default(KEYBDINPUT);
			ptr2->Union.ki.wVk = (short)key;
			INPUT* ptr3 = ptr2 + 1;
			ptr3->type = 1U;
			ptr3->Union.ki = default(KEYBDINPUT);
			ptr3->Union.ki.wVk = (short)key;
			ptr3->Union.ki.dwFlags = 2;
			PInvoke.SendInput(2, ptr, sizeof(INPUT));
		}

		public static void SetNextWindowPosition(Point pnt)
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
			{
				if (registryKey != null)
				{
					registryKey.SetValue("TabDroppedLocation", RegistryUtil.Int32ToByte(new int[]
					{
						pnt.X,
						pnt.Y
					}));
				}
			}
		}

		public static void SetNextWindowScreen(Point pnt)
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
			{
				if (registryKey != null)
				{
					Rectangle workingArea = Screen.FromPoint(pnt).WorkingArea;
					registryKey.SetValue("PreferredScreenBounds", RegistryUtil.Int32ToByte(new int[]
					{
						workingArea.X,
						workingArea.Y,
						workingArea.Width,
						workingArea.Height
					}));
				}
			}
		}

		public static bool IsExplorerManagerAvailable(IntPtr hwndExplorerManager)
		{
			return hwndExplorerManager != IntPtr.Zero && PInvoke.IsWindow(hwndExplorerManager) && IntPtr.Zero == PInvoke.SendMessage(hwndExplorerManager, 47617, 0, 0);
		}

		public static bool EditInViewHasFocus(IntPtr hwndListView, bool fVistaLayout)
		{
			IntPtr focus = PInvoke.GetFocus();
			if (focus != IntPtr.Zero)
			{
				if (fVistaLayout)
				{
					return PInvoke.SendMessage(hwndListView, 4120, IntPtr.Zero, IntPtr.Zero) == focus;
				}
				if ("Edit" == PInvoke.GetClassName(focus) && "SHELLDLL_DefView" == PInvoke.GetClassName(PInvoke.GetWindowLongPtr(PInvoke.GetWindowLongPtr(PInvoke.GetWindowLongPtr(focus, GWL.HWNDPARENT), GWL.HWNDPARENT), GWL.HWNDPARENT)))
				{
					return true;
				}
			}
			return false;
		}

		public static bool EditHasFocus()
		{
			IntPtr focus = PInvoke.GetFocus();
			if (focus == IntPtr.Zero)
			{
				return false;
			}
			if (PInvoke.GetClassName(focus).IndexOf("edit", StringComparison.OrdinalIgnoreCase) != -1)
			{
				return true;
			}
			GUITHREADINFO guithreadinfo = default(GUITHREADINFO);
			guithreadinfo.cbSize = Marshal.SizeOf(typeof(GUITHREADINFO));
			return PInvoke.GetGUIThreadInfo(PInvoke.GetCurrentThreadId(), ref guithreadinfo) && guithreadinfo.hwndFocus != IntPtr.Zero && guithreadinfo.hwndFocus == guithreadinfo.hwndCaret;
		}

		static int folderBandHeight;
	}
}
