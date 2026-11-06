using System;

namespace QTTabBarLib.Interop
{
	static class W32
	{
		public const int S_OK = 0;

		public const int S_FALSE = 1;

		public const int E_NOTIMPL = -2147467263;

		public const int E_ABORT = -2147467260;

		public const int E_FAIL = -2147467259;

		public const int E_UNEXPECTED = -2147418113;

		public const int E_OUTOFMEMORY = -2147024882;

		public const int E_NOINTERFACE = -2147467262;

		public const int E_CANCELED = -2147023673;

		public const int E_EXPLORER_IS_BUSY = -2147024726;

		public const int SEVERITY_SUCCESS = 0;

		public const int FACILITY_NULL = 0;

		public const int MA_ACTIVATE = 1;

		public const int MA_ACTIVATEANDEAT = 2;

		public const int MA_NOACTIVATEANDEAT = 4;

		public const int HTNOWHERE = 0;

		public const int HTCLIENT = 1;

		public const int HTCAPTION = 2;

		public const int HTLEFT = 10;

		public const int HTRIGHT = 11;

		public const int HTTOP = 12;

		public const int HTTOPLEFT = 13;

		public const int HTTOPRIGHT = 14;

		public const int HTBOTTOM = 15;

		public const int HTBOTTOMLEFT = 16;

		public const int HTBOTTOMRIGHT = 17;

		public const int HTBORDER = 18;

		public const int SC_MOVE = 61456;

		public const int SC_MINIMIZE = 61472;

		public const int SC_MAXIMIZE = 61488;

		public const int SC_CLOSE = 61536;

		public const int SC_RESTORE = 61728;

		public const int DBT_DEVICEARRIVAL = 32768;

		public const int DBT_DEVICEREMOVECOMPLETE = 32772;

		public const int DBT_DEVTYP_VOLUME = 2;

		public const int APPCOMMAND_BROWSER_BACKWARD = 1;

		public const int APPCOMMAND_BROWSER_FORWARD = 2;

		public const int APPCOMMAND_CLOSE = 31;

		public const int FAPPCOMMAND_MOUSE = 32768;

		public const int FAPPCOMMAND_MASK = 61440;

		public const int TME_LEAVE = 2;

		public const int MK_LBUTTON = 1;

		public const int MK_RBUTTON = 2;

		public const int MK_SHIFT = 4;

		public const int MK_CONTROL = 8;

		public const int MK_MBUTTON = 16;

		public const int MK_ALT = 32;

		public const int MK_KEYMASK = 44;

		public const int MK_MOUSEMASK = 19;

		public const int WS_EX_TOPMOST = 8;

		public const int WS_EX_TRANSPARENT = 32;

		public const int WS_EX_RTLREADING = 8192;

		public const int WS_EX_APPWINDOW = 262144;

		public const int WS_EX_LAYERED = 524288;

		public const int WS_EX_LAYOUTRTL = 4194304;

		public const int WS_EX_NOINHERITLAYOUT = 1048576;

		public const int WS_EX_COMPOSITED = 33554432;

		public const uint WS_THICKFRAME = 262144U;

		public const int LWA_ALPHA = 2;

		public const int WS_VISIBLE = 268435456;

		public const int WS_CHILD = 1073741824;

		public const int WS_BORDER = 8388608;

		public const int CS_DROPSHADOW = 131072;

		public const int GCL_STYLE = -26;

		public const uint CS_DBLCLKS = 8U;

		public const int FOF_ALLOWUNDO = 64;

		public const int FOF_NOCONFIRMMKDIR = 512;

		public const int FOF_WANTNUKEWARNING = 16384;

		public const int FOF_RENAMEONCOLLISION = 8;

		public const int FOFX_KEEPNEWERFILE = 4194304;

		public const int FOF_NOERRORUI = 1024;

		public const int FOF_NOCONFIRMATION = 16;

		public const int FOF_SILENT = 4;

		public const int SEM_FAILCRITICALERRORS = 1;

		public const int STGM_READ = 0;

		public const uint TBS_TRANSPARENTBKGND = 4096U;

		public const uint TTS_NOPREFIX = 2U;

		public const int SRCCOPY = 13369376;

		public const int WH_KEYBOARD = 2;

		public const int WH_GETMESSAGE = 3;

		public const int WH_CALLWNDPROC = 4;

		public const int WH_MOUSE = 7;

		public static readonly IntPtr HWND_BOTTOM = (IntPtr)1;

		public static readonly IntPtr HWND_TOP = IntPtr.Zero;

		public static readonly IntPtr HWND_TOPMOST = (IntPtr)(-1);

		public static readonly IntPtr HWND_NOTOPMOST = (IntPtr)(-2);

		public static readonly IntPtr HWND_MESSAGE = (IntPtr)(-3);

		public static readonly IntPtr HWND_BROADCAST = (IntPtr)65535;

		public const int LVBKIF_TYPE_WATERMARK = 268435456;

		public const int LVBKIF_FLAG_ALPHABLEND = 536870912;

		public const int CDRF_DODEFAULT = 0;

		public const int CDRF_NEWFONT = 2;

		public const int CDRF_SKIPDEFAULT = 4;

		public const int CDRF_DOERASE = 8;

		public const int CDRF_NOTIFYPOSTPAINT = 16;

		public const int CDRF_NOTIFYITEMDRAW = 32;

		public const int CDRF_NOTIFYSUBITEMDRAW = 32;

		public const int CDRF_NOTIFYPOSTERASE = 64;

		public const int CDDS_PREPAINT = 1;

		public const int CDDS_POSTPAINT = 2;

		public const int CDDS_POSTERASE = 4;

		public const int CDDS_ITEM = 65536;

		public const int CDDS_SUBITEM = 131072;

		public const int CDDS_ITEMPREPAINT = 65537;

		public const int CDDS_ITEMPOSTPAINT = 65538;

		public const int FILE_READ_EA = 8;

		public const int FILE_SHARE_READ = 1;

		public const int FILE_SHARE_WRITE = 2;

		public const int FILE_SHARE_DELETE = 4;

		public const int OPEN_EXISTING = 3;

		public const int FILE_FLAG_BACKUP_SEMANTICS = 33554432;

		public const int FILE_FLAG_OPEN_REPARSE_POINT = 2097152;

		public const int FILE_DEVICE_FILE_SYSTEM = 9;

		public const int METHOD_BUFFERED = 0;

		public const int FILE_ANY_ACCESS = 0;

		const int IOCTL_STORAGE_BASE = 45;

		public const int MAXIMUM_REPARSE_DATA_BUFFER_SIZE = 16384;

		public const int IO_REPARSE_TAG_MOUNT_POINT = -1610612733;

		public const int IO_REPARSE_TAG_SYMLINK = -1610612724;

		public const int SYMLINK_FLAG_RELATIVE = 1;

		public static readonly IntPtr INVALID_HANDLE_VALUE = (IntPtr)(-1);

		public static readonly int FSCTL_GET_REPARSE_POINT = MCR.CTL_CODE(9, 42, 0, 0);

		public static readonly int IOCTL_STORAGE_GET_DEVICE_NUMBER = MCR.CTL_CODE(45, 1056, 0, 0);

		public const uint TPM_RIGHTALIGN = 8U;

		public const uint TPM_NONOTIFY = 128U;

		public const uint TPM_RETURNCMD = 256U;

		public const uint TPM_LAYOUTRTL = 32768U;

		public const int INPUT_KEYBOARD = 1;

		public const int KEYEVENTF_KEYUP = 2;

		public const int FCW_STATUS = 1;

		public const int FCW_TREE = 3;

		public const int ERROR_MORE_DATA = 234;

		public const uint GMEM_MOVEABLE = 2U;

		public const uint GMEM_ZEROINIT = 64U;

		public const uint GHND = 66U;

		public const int INFINITE = -1;

		public const int LOAD_LIBRARY_AS_DATAFILE = 2;

		public const int LOAD_LIBRARY_AS_IMAGE_RESOURCE = 32;

		public const int RT_GROUP_ICON = 14;

		public const int RT_DIALOG = 5;

		public const byte AC_SRC_OVER = 0;

		public const byte AC_SRC_ALPHA = 1;

		public const int ULW_ALPHA = 2;

		public const int LAYOUT_RTL = 1;

		public const int PM_REMOVE = 1;

		public const int KEYFLAG_REPEAT = 1073741824;

		public const int SIZE_RESTORED = 0;

		public const int SIZE_MAXIMIZED = 2;

		public const int SIF_RANGE = 1;

		public const int SIF_PAGE = 2;

		public const int SIF_POS = 4;

		public const int SB_HORZ = 0;

		public const int SB_VERT = 1;

		public const int SB_CTL = 2;

		public const int SB_THUMBPOSITION = 4;

		public const int SB_THUMBTRACK = 5;

		public const int SB_ENDSCROLL = 8;

		public const int WAIT_OBJECT_0 = 0;

		public const int WAIT_ABANDONED_0 = 128;

		public const int WAIT_TIMEOUT = 258;

		public const int WAIT_FAILED = -1;

		public const int QS_SENDMESSAGE = 64;

		public const int QS_POSTMESSAGE = 8;

		public const int UIS_INITIALIZE = 3;

		public const int UIS_CLEAR = 2;

		public const int UIS_SET = 1;

		public const int UISF_ACTIVE = 4;

		public const int UISF_HIDEACCEL = 2;

		public const int UISF_HIDEFOCUS = 1;

		public const int SM_CYCAPTION = 4;

		public const int SM_CYFIXEDFRAME = 8;

		public const int SM_CYSIZEFRAME = 33;

		public const int EC_LEFTMARGIN = 1;

		public const int EC_RIGHTMARGIN = 2;
	}
}
