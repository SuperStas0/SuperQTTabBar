using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;
using System.Text;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	[SuppressUnmanagedCodeSecurity]
	static class PInvoke
	{
		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public unsafe static extern IntPtr SendMessage(IntPtr hWnd, int Msg, void* wParam, void* lParam);

		public unsafe static IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, void* lParam)
		{
			return PInvoke.SendMessage(hWnd, Msg, (IntPtr)wParam, (IntPtr)lParam);
		}

		public unsafe static IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, void* lParam)
		{
			return PInvoke.SendMessage(hWnd, Msg, wParam, (IntPtr)lParam);
		}

		public static IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam)
		{
			return PInvoke.SendMessage(hWnd, Msg, (IntPtr)wParam, (IntPtr)lParam);
		}

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern bool PostMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

		public static bool PostMessage(IntPtr hWnd, int Msg, int wParam, int lParam)
		{
			return PInvoke.PostMessage(hWnd, Msg, (IntPtr)wParam, (IntPtr)lParam);
		}

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr SendMessageTimeout(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam, SMTO fuFlags, int uTimeout, out IntPtr lpdwResult);

		public static IntPtr SendMessageTimeout(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam)
		{
			IntPtr intPtr;
			return PInvoke.SendMessageTimeout(hWnd, Msg, wParam, lParam, out intPtr);
		}

		public static IntPtr SendMessageTimeout(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam, out IntPtr lpdwResult)
		{
			return PInvoke.SendMessageTimeout(hWnd, Msg, wParam, lParam, SMTO.BLOCK | SMTO.ABORTIFHUNG | SMTO.ERRORONEXIT, 3000, out lpdwResult);
		}

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern bool SendNotifyMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

		[DllImport("user32.dll")]
		public static extern bool TranslateMessage([In] ref MSG lpMsg);

		[DllImport("user32.dll")]
		public static extern bool TrackMouseEvent(ref TRACKMOUSEEVENT lpEventTrack);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr DefWindowProc(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern int RegisterWindowMessage([MarshalAs(UnmanagedType.LPWStr)] [In] string lpString);

		[DllImport("user32.dll")]
		public static extern int BroadcastSystemMessage(int dwFlags, ref int lpdwRecipients, int uiMessage, IntPtr wParam, IntPtr lParam);

		[DllImport("comctl32.dll")]
		public static extern bool SetWindowSubclass(IntPtr hWnd, IntPtr pfnSubclass, IntPtr uIdSubclass, IntPtr dwRefData);

		[DllImport("comctl32.dll")]
		public static extern bool RemoveWindowSubclass(IntPtr hWnd, IntPtr pfnSubclass, IntPtr uIdSubclass);

		[DllImport("comctl32.dll")]
		public static extern IntPtr DefSubclassProc(IntPtr hWnd, int uMsg, IntPtr WPARAM, IntPtr LPARAM);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hInstance, int dwThreadId);

		[DllImport("user32.dll")]
		public static extern bool UnhookWindowsHookEx(IntPtr hhk);

		[DllImport("user32.dll")]
		public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

		[DllImport("kernel32.dll")]
		public static extern int GetCurrentProcessId();

		[DllImport("kernel32.dll")]
		public static extern int GetCurrentThreadId();

		[DllImport("user32.dll")]
		public static extern int GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

		public static int GetWindowThreadID(IntPtr hwnd)
		{
			int num;
			return PInvoke.GetWindowThreadProcessId(hwnd, out num);
		}

		public static int GetWindowProcessId(IntPtr hwnd)
		{
			int result;
			PInvoke.GetWindowThreadProcessId(hwnd, out result);
			return result;
		}

		[DllImport("kernel32.dll")]
		public static extern int WaitForSingleObject(IntPtr hHandle, int dwMilliseconds);

		[DllImport("kernel32.dll")]
		public static extern int GetProcessId(IntPtr Process);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr LoadLibraryEx(string lpFileName, IntPtr hFile, int dwFlags);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern bool FreeLibrary(IntPtr hModule);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr FindResource(IntPtr hModule, IntPtr lpName, IntPtr lpType);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr LoadResource(IntPtr hModule, IntPtr hResInfo);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern int SizeofResource(IntPtr hModule, IntPtr hResInfo);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr LockResource(IntPtr hResData);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public unsafe static extern bool EnumResourceNames(IntPtr hModule, IntPtr lpszType, EnumResNameProc lpEnumFunc, void* lParam);

		[DllImport("ole32.dll")]
		public static extern void CoTaskMemFree(IntPtr pv);

		[DllImport("kernel32.dll")]
		public static extern IntPtr GlobalAlloc(uint uFlags, IntPtr dwBytes);

		public static IntPtr GlobalAlloc(int dwBytes)
		{
			return PInvoke.GlobalAlloc(66U, (IntPtr)dwBytes);
		}

		[DllImport("kernel32.dll")]
		public static extern IntPtr GlobalLock(IntPtr hMem);

		[DllImport("kernel32.dll")]
		public static extern int GlobalUnlock(IntPtr hMem);

		[DllImport("kernel32.dll")]
		public static extern IntPtr GlobalSize(IntPtr hMem);

		[DllImport("kernel32.dll")]
		public static extern IntPtr GlobalFree(IntPtr hMem);

		public unsafe static IntPtr ZeroAlloc(int size)
		{
			IntPtr intPtr = Marshal.AllocCoTaskMem(size);
			if (intPtr != IntPtr.Zero)
			{
				byte* ptr = (byte*)((void*)intPtr);
				while (size > 0)
				{
					*ptr = 0;
					ptr++;
					size--;
				}
			}
			return intPtr;
		}

		public unsafe static void CopyMemory(IntPtr pDest, IntPtr pSource, int len)
		{
			byte* ptr = (byte*)((void*)pDest);
			byte* ptr2 = (byte*)((void*)pSource);
			while (len > 0)
			{
				*ptr = *ptr2;
				ptr++;
				ptr2++;
				len--;
			}
		}

		[DllImport("user32.dll")]
		public static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		public static extern bool AllowSetForegroundWindow(int dwProcessId);

		public static bool AllowSetForegroundWindow(IntPtr hwnd)
		{
			int windowProcessId = PInvoke.GetWindowProcessId(hwnd);
			return windowProcessId != 0 && PInvoke.AllowSetForegroundWindow(windowProcessId);
		}

		[DllImport("user32.dll")]
		public static extern IntPtr GetForegroundWindow();

		[DllImport("user32.dll")]
		public static extern IntPtr GetActiveWindow();

		[DllImport("user32.dll")]
		public static extern bool IsWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		public static extern bool IsWindowVisible(IntPtr hWnd);

		[DllImport("user32.dll")]
		public static extern bool IsIconic(IntPtr hWnd);

		[DllImport("user32.dll")]
		public static extern bool IsZoomed(IntPtr hWnd);

		[DllImport("user32.dll")]
		public static extern bool ShowWindow(IntPtr hWnd, SHOWWINDOW nCmdShow);

		[DllImport("user32.dll", SetLastError = true)]
		public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, SWP uFlags);

		[DllImport("user32.dll")]
		public static extern bool InvalidateRect(IntPtr hWnd, IntPtr lpRect, bool bErase);

		[DllImport("user32.dll")]
		public static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, RDW flags);

		[DllImport("user32.dll")]
		public static extern bool SetLayeredWindowAttributes(IntPtr hwnd, int crKey, byte bAlpha, int dwFlags);

		[DllImport("user32.dll")]
		public static extern bool GetLayeredWindowAttributes(IntPtr hwnd, out int pcrKey, out byte pbAlpha, out int pdwFlags);

		[DllImport("user32.dll")]
		public static extern int UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, [In] ref Point pptDst, [In] ref Size psize, IntPtr hdcSrc, [In] ref Point pptSrc, int crKey, [In] ref BLENDFUNCTION pblend, int dwFlags);

		[DllImport("user32.dll")]
		public static extern bool GetWindowRect(IntPtr hWnd, out RECT pRect);

		public static Rectangle GetWindowRect(IntPtr hWnd)
		{
			RECT rect;
			if (PInvoke.GetWindowRect(hWnd, out rect))
			{
				return rect.ToRectangle();
			}
			return System.Drawing.Rectangle.Empty;
		}

		[DllImport("user32.dll")]
		public static extern bool GetClientRect(IntPtr hWnd, out RECT pRect);

		public static Rectangle GetClientRect(IntPtr hWnd)
		{
			RECT rect;
			if (PInvoke.GetClientRect(hWnd, out rect))
			{
				return rect.ToRectangle();
			}
			return System.Drawing.Rectangle.Empty;
		}

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		static extern int GetClassName(IntPtr hWnd, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder lpClassName, int nMaxCount);

		public static string GetClassName(IntPtr hwnd)
		{
			StringBuilder stringBuilder = new StringBuilder(260);
			PInvoke.GetClassName(hwnd, stringBuilder, stringBuilder.Capacity);
			return stringBuilder.ToString();
		}

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		static extern int GetWindowText(IntPtr hWnd, [MarshalAs(UnmanagedType.LPWStr)] [Out] StringBuilder lpString, int nMaxCount);

		public static string GetWindowText(IntPtr hWnd)
		{
			if (PInvoke.GetWindowProcessId(hWnd) == PInvoke.GetCurrentProcessId())
			{
				IntPtr intPtr = Marshal.AllocCoTaskMem(512);
				try
				{
					IntPtr intPtr2;
					if (IntPtr.Zero != PInvoke.SendMessageTimeout(hWnd, 13, (IntPtr)256, intPtr, SMTO.BLOCK | SMTO.ABORTIFHUNG | SMTO.ERRORONEXIT, 3000, out intPtr2))
					{
						return Marshal.PtrToStringUni(intPtr);
					}
					goto IL_73;
				}
				finally
				{
					Marshal.FreeCoTaskMem(intPtr);
				}
			}
			StringBuilder stringBuilder = new StringBuilder(256);
			if (PInvoke.GetWindowText(hWnd, stringBuilder, stringBuilder.Capacity) != 0)
			{
				return stringBuilder.ToString();
			}
			IL_73:
			return null;
		}

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

		[DllImport("user32.dll", SetLastError = true)]
		public static extern bool EnumWindows(EnumWndProc lpEnumFunc, IntPtr lParam);

		[DllImport("user32.dll", SetLastError = true)]
		public unsafe static extern bool EnumWindows(EnumWndProc lpEnumFunc, void* lParam);

		[DllImport("user32.dll")]
		public unsafe static extern bool EnumChildWindows(IntPtr hWndParent, EnumWndProcUnsafe lpEnumFunc, void* lParam);

		[DllImport("user32.dll")]
		public static extern IntPtr GetFocus();

		public static bool HasFocus(IntPtr hwnd)
		{
			return hwnd == PInvoke.GetFocus();
		}

		[DllImport("user32.dll")]
		public static extern IntPtr SetFocus(IntPtr hWnd);

		[DllImport("user32.dll")]
		public static extern int MapWindowPoints(IntPtr hWndFrom, IntPtr hWndTo, ref Point lpPoints, int cPoints);

		[DllImport("user32.dll")]
		public unsafe static extern int MapWindowPoints(IntPtr hWndFrom, IntPtr hWndTo, RECT* lpPoints, int cPoints);

		[DllImport("user32.dll")]
		public static extern IntPtr WindowFromPoint(Point Point);

		[DllImport("user32.dll")]
		public static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool fRedraw);

		[DllImport("user32.dll")]
		static extern int GetWindowLong(IntPtr hWnd, GWL nIndex);

		[DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
		static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, GWL nIndex);

		public static IntPtr GetWindowLongPtr(IntPtr hWnd, GWL nIndex)
		{
			if (IntPtr.Size == 8)
			{
				return PInvoke.GetWindowLongPtr64(hWnd, nIndex);
			}
			return new IntPtr(PInvoke.GetWindowLong(hWnd, nIndex));
		}

		[DllImport("user32.dll")]
		static extern int SetWindowLong(IntPtr hWnd, GWL nIndex, uint dwNewLong);

		[DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
		static extern IntPtr SetWindowLongPtr64(IntPtr hWnd, GWL nIndex, IntPtr dwNewLong);

		public static IntPtr SetWindowLongPtr(IntPtr hWnd, GWL nIndex, IntPtr dwNewLong)
		{
			if (IntPtr.Size == 8)
			{
				return PInvoke.SetWindowLongPtr64(hWnd, nIndex, dwNewLong);
			}
			return new IntPtr(PInvoke.SetWindowLong(hWnd, nIndex, (uint)((int)dwNewLong)));
		}

		public static IntPtr AddWindowStyle(IntPtr hwnd, GWL nIndex, uint dwStyle)
		{
			return PInvoke.SetWindowLongPtr(hwnd, nIndex, PInvoke.Ptr_OP_OR(PInvoke.GetWindowLongPtr(hwnd, nIndex), dwStyle));
		}

		[DllImport("user32.dll")]
		static extern int GetClassLong(IntPtr hWnd, int nIndex);

		[DllImport("user32.dll", EntryPoint = "GetClassLongPtr")]
		static extern IntPtr GetClassLongPtr64(IntPtr hWnd, int nIndex);

		public static IntPtr GetClassLongPtr(IntPtr hWnd, int nIndex)
		{
			if (IntPtr.Size == 8)
			{
				return PInvoke.GetClassLongPtr64(hWnd, nIndex);
			}
			return (IntPtr)PInvoke.GetClassLong(hWnd, nIndex);
		}

		[DllImport("user32.dll")]
		static extern int SetClassLong(IntPtr hWnd, int nIndex, int dwNewLong);

		[DllImport("user32.dll", EntryPoint = "SetClassLongPtr")]
		static extern IntPtr SetClassLongPtr64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

		public static IntPtr SetClassLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
		{
			if (IntPtr.Size == 8)
			{
				return PInvoke.SetClassLongPtr64(hWnd, nIndex, dwNewLong);
			}
			return new IntPtr(PInvoke.SetClassLong(hWnd, nIndex, (int)dwNewLong));
		}

		[DllImport("user32.dll")]
		public static extern IntPtr GetDlgItem(IntPtr hDlg, int nIDDlgItem);

		[DllImport("user32.dll")]
		public static extern bool ReleaseCapture();

		[DllImport("user32.dll")]
		public static extern IntPtr SetCapture(IntPtr hWnd);

		[DllImport("user32.dll")]
		public static extern IntPtr GetCapture();

		[DllImport("user32.dll")]
		public static extern bool GetGUIThreadInfo(int idThread, ref GUITHREADINFO lpgui);

		[DllImport("user32.dll")]
		public static extern int GetScrollPos(IntPtr hWnd, int nBar);

		[DllImport("user32.dll")]
		public static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);

		[DllImport("user32.dll")]
		public static extern int GetSystemMetrics(int nIndex);

		[DllImport("user32.dll")]
		public static extern IntPtr MonitorFromWindow(IntPtr hwnd, int dwFlags);

		[DllImport("user32.dll")]
		public static extern IntPtr MonitorFromPoint(Point pt, int dwFlags);

		[DllImport("Shcore.dll")]
		public static extern int GetDpiForMonitor(IntPtr hmonitor, int dpiType, out int dpiX, out int dpiY);

		[DllImport("user32.dll")]
		public static extern int GetDpiForWindow(IntPtr hwnd);

		[DllImport("gdi32.dll")]
		public static extern int GetDeviceCaps(IntPtr hDC, int nIndex);

		[DllImport("user32.dll")]
		public unsafe static extern bool GetScrollInfo(IntPtr hwnd, int fnBar, SCROLLINFO* lpsi);

		[DllImport("user32.dll")]
		public unsafe static extern int SetScrollInfo(IntPtr hwnd, int fnBar, SCROLLINFO* lpsi, bool fRedraw);

		[DllImport("user32.dll")]
		public static extern bool GetKeyboardState(byte[] lpKeyState);

		[DllImport("user32.dll")]
		public static extern bool SetKeyboardState(byte[] lpKeyState);

		[DllImport("user32.dll")]
		public static extern short GetAsyncKeyState(Keys vKey);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern int MapVirtualKey(int uCode, int uMapType);

		[DllImport("user32.dll")]
		public unsafe static extern int SendInput(int nInputs, INPUT* pInputs, int cbSize);

		[DllImport("Imm32.dll")]
		public static extern IntPtr ImmGetContext(IntPtr hWnd);

		[DllImport("Imm32.dll")]
		public static extern bool ImmReleaseContext(IntPtr hWnd, IntPtr hIMC);

		[DllImport("Imm32.dll")]
		public static extern bool ImmGetOpenStatus(IntPtr hIMC);

		[DllImport("Imm32.dll")]
		public static extern int ImmGetCompositionString(IntPtr hIMC, int dwIndex, IntPtr lpBuf, int dwBufLen);

		[DllImport("Imm32.dll")]
		public static extern int ImmGetVirtualKey(IntPtr hwnd);

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		public static extern uint DragQueryFile(IntPtr hDrop, uint iFile, StringBuilder lpszFile, int cch);

		[DllImport("ole32.dll", CharSet = CharSet.Unicode)]
		public static extern int RegisterDragDrop(IntPtr hwnd, _IDropTarget pDropTarget);

		[DllImport("ole32.dll")]
		public static extern int RevokeDragDrop(IntPtr hwnd);

		[DllImport("ole32.dll")]
		public static extern void ReleaseStgMedium(ref STGMEDIUM pmedium);

		[DllImport("urlmon.dll")]
		public static extern int CopyStgMedium(ref STGMEDIUM pcstgmedSrc, ref STGMEDIUM pstgmedDest);

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		public static extern bool ShellExecuteEx(ref SHELLEXECUTEINFO lpExecInfo);

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, ref SHFILEINFO psfi, int cbSizeFileInfo, SHGFI uFlags);

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr SHGetFileInfo(IntPtr pszPath, uint dwFileAttributes, ref SHFILEINFO psfi, int cbSizeFileInfo, SHGFI uFlags);

		[DllImport("shell32.dll")]
		public static extern int SHGetDesktopFolder(out IShellFolder ppshf);

		[DllImport("shell32.dll")]
		public static extern int SHBindToParent(IntPtr pidl, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv, out IntPtr ppidlLast);

		[DllImport("shell32.dll")]
		public static extern int SHBindToObject(IShellFolder psf, IntPtr pidl, IntPtr pbc, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		public static extern bool SHGetPathFromIDList(IntPtr pidl, StringBuilder pszPath);

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		public static extern int SHParseDisplayName(string pszName, IBindCtx pbc, out IntPtr ppidl, SFGAO sfgaoIn, out SFGAO psfgaoOut);

		public static int SHParseDisplayName(string pszName, out IntPtr pidl)
		{
			SFGAO sfgao;
			return PInvoke.SHParseDisplayName(pszName, null, out pidl, (SFGAO)0U, out sfgao);
		}

		public static IntPtr SHParseDisplayName(string path)
		{
			IntPtr result;
			SFGAO sfgao;
			PInvoke.SHParseDisplayName(path, null, out result, (SFGAO)0U, out sfgao);
			return result;
		}

		[DllImport("shell32.dll")]
		public static extern IntPtr ILClone(IntPtr pidl);

		[DllImport("shell32.dll")]
		public static extern IntPtr ILCombine(IntPtr pidl1_ABSOLUTE, IntPtr pidl2_RELATIVE);

		[DllImport("shell32.dll")]
		public static extern int ILGetSize(IntPtr pidl);

		[DllImport("shell32.dll")]
		public static extern IntPtr ILFindLastID(IntPtr pidl);

		[DllImport("shell32.dll")]
		public static extern bool ILIsParent(IntPtr pidl1, IntPtr pidl2, bool fImmediate);

		[DllImport("shell32.dll")]
		public static extern IntPtr ILFindChild(IntPtr pidlParent, IntPtr pidlChild);

		[DllImport("shell32.dll")]
		public static extern IntPtr ILGetNext(IntPtr pidl);

		[DllImport("shell32.dll")]
		public static extern int SHGetKnownFolderIDList([MarshalAs(UnmanagedType.LPStruct)] [In] Guid rfid, int dwFlags, IntPtr hToken, out IntPtr ppidl);

		[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
		public static extern int StrRetToBuf(ref STRRET pstr, IntPtr pidl, StringBuilder pszBuf, int cchBuf);

		[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr StrFormatByteSizeW(long qdw, StringBuilder pszBuf, int cchBuf);

		[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
		public static extern int StrCmpLogicalW(string psz1, string psz2);

		[DllImport("shell32.dll")]
		public static extern int SHGetImageList(SHIL iImageList, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, out IntPtr ppv);

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr SHBrowseForFolder(ref BROWSEINFO lpbi);

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		public static extern int SHChangeNotifyRegister(IntPtr hwnd, SHCNRF fSources, SHCNE fEvents, int wMsg, int cEntries, ref SHChangeNotifyEntry pshcne);

		[DllImport("shell32.dll")]
		public static extern IntPtr SHChangeNotification_Lock(IntPtr hChange, int dwProcId, out IntPtr pppidl, out int plEvent);

		[DllImport("shell32.dll")]
		public static extern bool SHChangeNotification_Unlock(IntPtr hLock);

		[DllImport("shell32.dll")]
		public static extern bool SHChangeNotifyDeregister(int ulID);

		[DllImport("shell32.dll")]
		public static extern int SHDoDragDrop(IntPtr hwnd, System.Runtime.InteropServices.ComTypes.IDataObject pdtobj, [MarshalAs(UnmanagedType.IUnknown)] object pdsrc, DragDropEffects dwEffect, out DragDropEffects pdwEffect);

		[DllImport("shell32.dll")]
		public static extern int SHCreateDataObject(IntPtr pidlFolder, int cidl, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] IntPtr[] apidl, System.Runtime.InteropServices.ComTypes.IDataObject pdtInner, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, out System.Runtime.InteropServices.ComTypes.IDataObject ppv);

		public static int SHCreateDataObject(IntPtr pidlFolder, IntPtr[] apidl, System.Runtime.InteropServices.ComTypes.IDataObject pdtInner, out System.Runtime.InteropServices.ComTypes.IDataObject ppv)
		{
			return PInvoke.SHCreateDataObject(pidlFolder, apidl.Length, apidl, pdtInner, COMGUIDS.IID_IDataObject, out ppv);
		}

		[DllImport("shell32.dll")]
		public static extern int SHCreateItemFromIDList(IntPtr pidl, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		public static int SHCreateItemFromIDList(IntPtr pidl, out IShellItem shellItem)
		{
			shellItem = null;
			object obj;
			if (PInvoke.SHCreateItemFromIDList(pidl, COMGUIDS.IID_IShellItem, out obj) == 0)
			{
				shellItem = (obj as IShellItem);
			}
			if (shellItem == null)
			{
				return -2147467259;
			}
			return 0;
		}

		[DllImport("shell32.dll")]
		public static extern int SHCreateShellItemArrayFromIDLists(int cidl, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] IntPtr[] rgpidl, out IShellItemArray ppsiItemArray);

		[DllImport("shell32.dll")]
		public static extern int SHCreateShellItemArrayFromShellItem(IShellItem psi, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, out IShellItemArray ppv);

		public static int SHCreateLibrary(out IShellLibrary shellLibrary)
		{
			object obj = null;
			int result = PInvoke.CoCreateInstance(COMGUIDS.CLSID_ShellLibrary, IntPtr.Zero, CLSCTX.INPROC_SERVER, COMGUIDS.IID_IShellLibrary, out obj);
			shellLibrary = (obj as IShellLibrary);
			return result;
		}

		[DllImport("shell32.dll")]
		public static extern int SHCreateShellItemArrayFromDataObject(System.Runtime.InteropServices.ComTypes.IDataObject pdo, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[DllImport("shell32.dll")]
		public static extern int SHGetPropertyStoreForWindow(IntPtr hwnd, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[DllImport("shell32.dll")]
		public static extern int SHGetPropertyStoreFromIDList(IntPtr pidl, int flags, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
		public static extern int SHLoadIndirectString(string pszSource, StringBuilder pszOutBuf, int cchOutBuf, IntPtr ppvReserved);

		[DllImport("shell32.dll")]
		public static extern int SHGetStockIconInfo(SHSTOCKICONID siid, int uFlags, ref SHSTOCKICONINFO psii);

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		public static extern int ExtractIconEx(string lpszFile, int nIconIndex, IntPtr[] phIconLarge, IntPtr[] phIconSmall, int nIcons);

		[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
		public static extern int AssocQueryString(ASSOCF flags, ASSOCSTR str, string pszAssoc, string pszExtra, StringBuilder pszOut, ref int pcchOut);

		[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
		public static extern int AssocQueryKey(ASSOCF flags, ASSOCKEY key, string pszAssoc, string pszExtra, out IntPtr phkeyOut);

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		public static extern int SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, int dwFlags);

		[DllImport("Propsys.dll")]
		public static extern int PSGetPropertyDescription(ref PROPERTYKEY propkey, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[DllImport("Propsys.dll")]
		public static extern int PSGetPropertyDescriptionByName([MarshalAs(UnmanagedType.LPWStr)] string pszCanonicalName, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public unsafe static extern int SystemParametersInfo(SPI uiAction, int uiParam, void* pvParam, int fWinIni);

		[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
		public static extern void SHChangeNotify(SHCNE wEventId, int uFlags, IntPtr dwItem1, IntPtr dwItem2);

		[DllImport("ole32.dll")]
		public static extern int CoCreateInstance([MarshalAs(UnmanagedType.LPStruct)] [In] Guid rclsid, IntPtr pUnkOuter, CLSCTX dwClsContext, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riid, [MarshalAs(UnmanagedType.IUnknown)] out object ppv);

		public static bool InitPropVariantFromString(string psz, out PROPVARIANT ppropvar)
		{
			if (psz != null)
			{
				ppropvar = default(PROPVARIANT);
				ppropvar.vt = 31;
				ppropvar.pwszVal = Marshal.StringToCoTaskMemUni(psz);
				return ppropvar.pwszVal != IntPtr.Zero;
			}
			ppropvar = default(PROPVARIANT);
			return true;
		}

		[DllImport("ole32.dll")]
		public static extern int PropVariantClear(ref PROPVARIANT pvar);

		[DllImport("oleaut32.dll")]
		public unsafe static extern int VariantClear(VARIANT* variant);

		[DllImport("ole32.dll")]
		public static extern int CreateBindCtx(int reserved, out IBindCtx ppbc);

		[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
		public static extern int IUnknown_SetSite([MarshalAs(UnmanagedType.IUnknown)] [In] object punk, [MarshalAs(UnmanagedType.IUnknown)] [In] object punkSite);

		[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
		public unsafe static extern int ConnectToConnectionPoint([MarshalAs(UnmanagedType.IUnknown)] [In] object punk, [MarshalAs(UnmanagedType.LPStruct)] [In] Guid riidEvent, [MarshalAs(UnmanagedType.Bool)] bool fConnect, [MarshalAs(UnmanagedType.IUnknown)] [In] object punkTarget, out uint pdwCookie, void* ppcpOut);

		[DllImport("user32.dll")]
		public static extern uint TrackPopupMenu(IntPtr hMenu, uint uFlags, int x, int y, int nReserved, IntPtr hWnd, IntPtr prcRect);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern bool AppendMenu(IntPtr hMenu, uint uFlags, IntPtr uIDNewItem, string lpNewItem);

		public static bool AppendMenu(IntPtr hMenu, uint uFlags, PopupMenuCommand uIDNewItem, string lpNewItem)
		{
			return PInvoke.AppendMenu(hMenu, uFlags, (IntPtr)((int)uIDNewItem), lpNewItem);
		}

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern bool InsertMenu(IntPtr hMenu, int uPosition, MenuFlags uFlags, IntPtr uIDNewItem, string lpNewItem);

		public static bool InsertMenu(IntPtr hMenu, int uPosition, MenuFlags uFlags, PopupMenuCommand uIDNewItem, string lpNewItem)
		{
			return PInvoke.InsertMenu(hMenu, uPosition, uFlags, (IntPtr)((int)uIDNewItem), lpNewItem);
		}

		public static bool InsertMenu(IntPtr hMenu, int uPosition, MenuFlags uFlags, uint uIDNewItem, string lpNewItem)
		{
			return PInvoke.InsertMenu(hMenu, uPosition, uFlags, (IntPtr)((int)uIDNewItem), lpNewItem);
		}

		[DllImport("user32.dll")]
		public static extern bool SetMenuItemBitmaps(IntPtr hMenu, int uPosition, uint uFlags, IntPtr hBitmapUnchecked, IntPtr hBitmapChecked);

		[DllImport("user32.dll")]
		public static extern IntPtr CreatePopupMenu();

		[DllImport("user32.dll")]
		public static extern bool DestroyMenu(IntPtr hMenu);

		[DllImport("user32.dll")]
		public static extern int GetMenuItemCount(IntPtr hMenu);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern int GetMenuString(IntPtr hMenu, int uIDItem, IntPtr lpString, int nMaxCount, int uFlag);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr LoadMenu(IntPtr hInstance, IntPtr lpMenuName);

		[DllImport("user32.dll")]
		public static extern IntPtr GetSubMenu(IntPtr hMenu, int nPos);

		[DllImport("user32.dll")]
		public static extern int RemoveMenu(IntPtr hMenu, int uPosition, int uFlags);

		[DllImport("user32.dll")]
		public static extern int SetMenuDefaultItem(IntPtr hMenu, int uItem, int fByPos);

		[DllImport("user32.dll")]
		public static extern IntPtr GetDC(IntPtr hWnd);

		[DllImport("user32.dll")]
		public static extern IntPtr GetWindowDC(IntPtr hWnd);

		[DllImport("user32.dll")]
		public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

		[DllImport("gdi32.dll")]
		public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

		[DllImport("gdi32.dll")]
		public static extern bool DeleteDC(IntPtr hDC);

		[DllImport("gdi32.dll")]
		public static extern IntPtr SelectObject(IntPtr hdc, IntPtr hgdiobj);

		[DllImport("gdi32.dll")]
		public static extern bool DeleteObject(IntPtr hObject);

		[DllImport("gdi32.dll")]
		public static extern int SetTextColor(IntPtr hdc, int crColor);

		[DllImport("gdi32.dll")]
		public static extern int SetBkColor(IntPtr hdc, int crColor);

		[DllImport("gdi32.dll")]
		public static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int nWidth, int nHeight);

		[DllImport("user32.dll")]
		public static extern IntPtr CreateIconIndirect(ref ICONINFO piconinfo);

		[DllImport("user32.dll")]
		public static extern bool GetIconInfo(IntPtr hIcon, out ICONINFO piconinfo);

		[DllImport("user32.dll")]
		public static extern int DestroyIcon(IntPtr hIcon);

		[DllImport("shell32.dll")]
		public static extern IntPtr DuplicateIcon(IntPtr hInst, IntPtr hIcon);

		[DllImport("user32.dll")]
		public static extern IntPtr GetCursor();

		[DllImport("gdi32.dll", EntryPoint = "GetObject")]
		public static extern int GetObjectDIBSection(IntPtr hgdiobj, int cbBuffer, ref DIBSECTION lpvObject);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern int DrawTextExW(IntPtr hdc, IntPtr lpchText, int cchText, ref RECT lprc, int dwDTFormat, IntPtr lpDTParams);

		[DllImport("gdi32.dll")]
		public static extern int BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, uint dwRop);

		[DllImport("gdi32.dll")]
		public static extern IntPtr CreateDIBSection(IntPtr hDC, ref BITMAPINFO pbmi, uint iUsage, out IntPtr ppvBits, IntPtr hSection, uint dwOffset);

		[DllImport("gdi32.dll")]
		public static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

		[DllImport("gdi32.dll")]
		public static extern int Rectangle(IntPtr hdc, int nLeftRect, int nTopRect, int nRightRect, int nBottomRect);

		[DllImport("gdi32.dll")]
		public static extern int Polygon(IntPtr hdc, Point[] apt, int cpt);

		[DllImport("gdi32.dll")]
		public static extern IntPtr CreateSolidBrush(int crColor);

		[DllImport("gdi32.dll")]
		public static extern IntPtr CreatePen(int fnPenStyle, int nWidth, int crColor);

		[DllImport("gdi32.dll")]
		public static extern bool MoveToEx(IntPtr hdc, int X, int Y, IntPtr lpPoint);

		[DllImport("gdi32.dll")]
		public static extern bool LineTo(IntPtr hdc, int nXEnd, int nYEnd);

		[DllImport("UxTheme.dll", CharSet = CharSet.Unicode)]
		public static extern int DrawThemeTextEx(IntPtr hTheme, IntPtr hdc, int iPartId, int iStateId, string text, int iCharCount, TextFormatFlags dwFlags, ref RECT pRect, ref DTTOPTS pOptions);

		[DllImport("UxTheme.dll", CharSet = CharSet.Unicode)]
		public static extern int SetWindowTheme(IntPtr hwnd, [MarshalAs(UnmanagedType.LPWStr)] string pszSubAppName, [MarshalAs(UnmanagedType.LPWStr)] string pszSubIdList);

		[DllImport("UxTheme.dll", EntryPoint = "#133")]
		public static extern bool AllowDarkModeForWindow(IntPtr hwnd, bool fEnable);

		[DllImport("comctl32.dll")]
		public static extern IntPtr ImageList_GetIcon(IntPtr himl, int i, int flags);

		[DllImport("comctl32.dll")]
		public static extern bool ImageList_GetIconSize(IntPtr himl, out int cx, out int cy);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr LoadImage(IntPtr hinst, IntPtr lpszName, int uType, int cxDesired, int cyDesired, int fuLoad);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr LoadCursor(IntPtr hInstance, IntPtr lpCursorName);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr SetCursor(IntPtr hCursor);

		[DllImport("dwmapi.dll")]
		public static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMarInset);

		[DllImport("dwmapi.dll")]
		public static extern int DwmIsCompositionEnabled(out bool pfEnabled);

		[DllImport("dwmapi.dll")]
		public static extern int DwmGetColorizationColor(out int pcrColorization, [MarshalAs(UnmanagedType.Bool)] out bool pfOpaqueBlend);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern uint RegisterClipboardFormat(string lpszFormat);

		[DllImport("user32.dll")]
		public static extern bool OpenClipboard(IntPtr hWndNewOwner);

		[DllImport("user32.dll")]
		public static extern bool EmptyClipboard();

		[DllImport("user32.dll")]
		public static extern bool CloseClipboard();

		[DllImport("user32.dll")]
		public static extern IntPtr SetClipboardData(uint uFormat, IntPtr hMem);

		[DllImport("user32.dll")]
		public static extern IntPtr GetClipboardData(uint uFormat);

		[DllImport("user32.dll")]
		public unsafe static extern int GetPriorityClipboardFormat(uint* paFormatPriorityList, int cFormats);

		[DllImport("ole32.dll")]
		public static extern int OleGetClipboard(out System.Runtime.InteropServices.ComTypes.IDataObject ppDataObj);

		[DllImport("Ndfapi.dll", CharSet = CharSet.Unicode)]
		public static extern int NdfCreateSharingIncident(string sharename, out IntPtr handle);

		[DllImport("Ndfapi.dll")]
		public static extern int NdfExecuteDiagnosis(IntPtr handle, IntPtr hwnd);

		[DllImport("Ndfapi.dll")]
		public static extern int NdfCloseIncident(IntPtr handle);

		[DllImport("Mpr.dll", CharSet = CharSet.Unicode)]
		public static extern int WNetGetUniversalName(string lpLocalPath, int dwInfoLevel, IntPtr lpBuffer, ref int lpBufferSize);

		[DllImport("kernel32.dll")]
		public static extern void SetLastError(int dwErrCode);

		[DllImport("kernel32.dll")]
		public static extern int SetErrorMode(int uMode);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern DRIVETYPE GetDriveType(string lpRootPathName);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern bool GetVolumeInformation(string drive, StringBuilder volumeName, int volumeNameBufLen, out int volSerialNumber, out int maxFileNameLen, out int fileSystemFlags, StringBuilder fileSystemName, int fileSystemNameBufLen);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		static extern bool GetVolumePathNamesForVolumeName(string lpszVolumeName, IntPtr lpszVolumePathNames, int cchBufferLength, out int lpcchReturnLength);

		public static string[] GetVolumePathNamesForVolumeName(string volumeName)
		{
			if (string.IsNullOrWhiteSpace(volumeName))
			{
				return null;
			}
			if (volumeName.StartsWith("\\??\\Volume"))
			{
				volumeName = "\\\\?\\" + volumeName.Substring(4);
			}
			else if (!volumeName.StartsWith("\\\\?\\"))
			{
				return null;
			}
			if (!volumeName.EndsWith("\\"))
			{
				volumeName += "\\";
			}
			int num = 260;
			IntPtr intPtr = IntPtr.Zero;
			bool volumePathNamesForVolumeName;
			for (;;)
			{
				intPtr = Marshal.AllocCoTaskMem(num * Marshal.SystemDefaultCharSize);
				volumePathNamesForVolumeName = PInvoke.GetVolumePathNamesForVolumeName(volumeName, intPtr, num, out num);
				if (volumePathNamesForVolumeName || Marshal.GetLastWin32Error() != 234)
				{
					break;
				}
				Marshal.FreeCoTaskMem(intPtr);
				intPtr = IntPtr.Zero;
			}
			string[] result;
			try
			{
				if (volumePathNamesForVolumeName)
				{
					byte[] array = new byte[num * Marshal.SystemDefaultCharSize];
					Marshal.Copy(intPtr, array, 0, num * Marshal.SystemDefaultCharSize);
					result = Encoding.Unicode.GetString(array).Split(new char[1], StringSplitOptions.RemoveEmptyEntries);
				}
				else
				{
					result = null;
				}
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(intPtr);
					intPtr = IntPtr.Zero;
				}
			}
			return result;
		}

		[DllImport("winmm.dll", CharSet = CharSet.Unicode)]
		public static extern bool PlaySound([MarshalAs(UnmanagedType.LPWStr)] string soundName, IntPtr hmod, SND soundFlags);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr FindFirstFile(string fileName, ref WIN32_FIND_DATA lpFindFileData);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern int FindNextFile(IntPtr hFindFile, ref WIN32_FIND_DATA lpFindFileData);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern bool FindClose(IntPtr hFindFile);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr CreateFile(string lpFileName, int dwDesiredAccess, int dwShareMode, IntPtr lpSecurityAttributes, int dwCreationDisposition, int dwFlagsAndAttributes, IntPtr hTemplateFile);

		[DllImport("kernel32.dll")]
		public static extern bool CloseHandle(IntPtr hObject);

		[DllImport("kernel32.dll")]
		public static extern bool DeviceIoControl(IntPtr hDevice, int dwIoControlCode, IntPtr lpInBuffer, int nInBufferSize, IntPtr lpOutBuffer, int nOutBufferSize, out int lpBytesReturned, IntPtr lpOverlapped);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern bool EnumDisplayDevices(string lpDevice, int iDevNum, ref DISPLAY_DEVICE lpDisplayDevice, int dwFlags);

		[DllImport("user32.dll", CharSet = CharSet.Unicode)]
		public static extern bool EnumDisplaySettings(string lpszDeviceName, int iModeNum, ref DEVMODE lpDevMode);

		[DllImport("user32.dll")]
		public static extern int ChangeDisplaySettings(IntPtr lpDevMode, int dwflags);

		[DllImport("winmm.dll", CharSet = CharSet.Unicode)]
		public unsafe static extern int mciSendString(string command, void* buffer, int bufferSize, IntPtr hwndCallback);

		[DllImport("user32.dll")]
		public static extern int MsgWaitForMultipleObjects(int nCount, IntPtr[] pHandles, [MarshalAs(UnmanagedType.Bool)] bool bWaitAll, int dwMilliseconds, int dwWakeMask);

		[DllImport("user32.dll")]
		public unsafe static extern int PeekMessage(MSG* lpMsg, IntPtr hWnd, int wMsgFilterMin, int wMsgFilterMax, int wRemoveMsg);

		[DllImport("user32.dll")]
		public unsafe static extern IntPtr DispatchMessage(MSG* lpmsg);

		public static T PtrToStructure<T>(IntPtr p)
		{
			return (T)((object)Marshal.PtrToStructure(p, typeof(T)));
		}

		public unsafe static void EatHookedMessage(MSG* pMessage)
		{
			*pMessage = default(MSG);
		}

		public static IntPtr Ptr_OP_OR(IntPtr ptr, uint u)
		{
			if (IntPtr.Size == 8)
			{
				return (IntPtr)((long)ptr | (long)((ulong)u));
			}
			return (IntPtr)((int)ptr | (int)u);
		}

		public static IntPtr Ptr_OP_OR(IntPtr ptr, int i)
		{
			if (IntPtr.Size == 8)
			{
				return (IntPtr)((long)ptr | (long)((ulong)i));
			}
			return (IntPtr)((int)ptr | i);
		}

		public static IntPtr Ptr_OP_AND(IntPtr ptr, uint u)
		{
			if (IntPtr.Size == 8)
			{
				return (IntPtr)((long)ptr & (long)((ulong)u));
			}
			return (IntPtr)((int)ptr & (int)u);
		}

		public static IntPtr Ptr_OP_AND(IntPtr ptr, int i)
		{
			if (IntPtr.Size == 8)
			{
				return (IntPtr)((long)ptr & (long)i);
			}
			return (IntPtr)((int)ptr & i);
		}

		public static IntPtr Ptr_Op_PLUS(IntPtr ptr, int i)
		{
			if (IntPtr.Size == 8)
			{
				return new IntPtr((long)ptr + (long)i);
			}
			return new IntPtr((int)ptr + i);
		}
	}
}
