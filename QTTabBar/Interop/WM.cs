using System;

namespace QTTabBarLib.Interop
{
	static class WM
	{
		public static bool KeyMessageIsRepeat(IntPtr lParam)
		{
			return ((long)lParam & 1073741824L) == 1073741824L;
		}

		public static bool KeyMessageKeyPressed(IntPtr lParam)
		{
			return ((long)lParam & (long)((ulong)int.MinValue)) == 0L;
		}

		public const int NULL = 0;

		public const int DESTROY = 2;

		public const int MOVE = 3;

		public const int SIZE = 5;

		public const int ACTIVATE = 6;

		public const int SETFOCUS = 7;

		public const int KILLFOCUS = 8;

		public const int SETREDRAW = 11;

		public const int SETTEXT = 12;

		public const int GETTEXT = 13;

		public const int GETTEXTLENGTH = 14;

		public const int PAINT = 15;

		public const int CLOSE = 16;

		public const int ERASEBKGND = 20;

		public const int SYSCOLORCHANGE = 21;

		public const int ENDSESSION = 22;

		public const int SETTINGCHANGE = 26;

		public const int ACTIVATEAPP = 28;

		public const int SETCURSOR = 32;

		public const int MOUSEACTIVATE = 33;

		public const int SETFONT = 48;

		public const int WINDOWPOSCHANGING = 70;

		public const int WINDOWPOSCHANGED = 71;

		public const int COPYDATA = 74;

		public const int NOTIFY = 78;

		public const int CONTEXTMENU = 123;

		public const int NCDESTROY = 130;

		public const int NCCALCSIZE = 131;

		public const int NCHITTEST = 132;

		public const int NCPAINT = 133;

		public const int NCLBUTTONDOWN = 161;

		public const int NCLBUTTONDBLCLK = 163;

		public const int NCRBUTTONDOWN = 164;

		public const int NCMBUTTONDOWN = 167;

		public const int NCXBUTTONDOWN = 171;

		public const int KEYFIRST = 256;

		public const int KEYDOWN = 256;

		public const int KEYUP = 257;

		public const int CHAR = 258;

		public const int SYSKEYDOWN = 260;

		public const int SYSCHAR = 262;

		public const int KEYLAST = 265;

		public const int COMMAND = 273;

		public const int SYSCOMMAND = 274;

		public const int HSCROLL = 276;

		public const int VSCROLL = 277;

		public const int INITMENUPOPUP = 279;

		public const int DRAWITEM = 43;

		public const int MEASUREITEM = 44;

		public const int CHANGEUISTATE = 295;

		public const int UPDATEUISTATE = 296;

		public const int QUERYUISTATE = 297;

		public const int CTLCOLORLISTBOX = 308;

		public const int CTLCOLORSCROLLBAR = 311;

		public const int MOUSEMOVE = 512;

		public const int LBUTTONDOWN = 513;

		public const int LBUTTONUP = 514;

		public const int LBUTTONDBLCLK = 515;

		public const int RBUTTONDOWN = 516;

		public const int RBUTTONUP = 517;

		public const int MBUTTONDOWN = 519;

		public const int MBUTTONUP = 520;

		public const int MOUSEWHEEL = 522;

		public const int XBUTTONDOWN = 523;

		public const int XBUTTONUP = 524;

		public const int MOUSEHWHEEL = 526;

		public const int PARENTNOTIFY = 528;

		public const int ENTERMENULOOP = 529;

		public const int EXITMENULOOP = 530;

		public const int SIZING = 532;

		public const int CAPTURECHANGED = 533;

		public const int MOVING = 534;

		public const int DEVICECHANGE = 537;

		public const int ENTERSIZEMOVE = 561;

		public const int EXITSIZEMOVE = 562;

		public const int DROPFILES = 563;

		public const int MOUSEHOVER = 673;

		public const int MOUSELEAVE = 675;

		public const int DPICHANGED = 736;

		public const int PRINT = 791;

		public const int PRINTCLIENT = 792;

		public const int APPCOMMAND = 793;

		public const int THEMECHANGED = 794;

		public const int DWMCOLORIZATIONCOLORCHANGED = 800;

		public const int DWMCOMPOSITIONCHANGED = 798;

		public const int USER = 1024;

		public const int APP = 32768;

		public const int INVALIDATEDRAGIMAGE = 1027;

		public static class RB
		{
			public const int GETRECT = 1033;

			public const int INSERTBAND = 1034;

			public const int SETBANDINFO = 1035;

			public const int GETBANDCOUNT = 1036;

			public const int IDTOINDEX = 1040;

			public const int SETBKCOLOR = 1043;

			public const int GETBKCOLOR = 1044;

			public const int GETBANDINFO = 1052;

			public const int GETBANDBORDERS = 1058;

			public const int SHOWBAND = 1059;

			public const int GETBANDMARGINS = 1064;

			public const int SETBANDWIDTH = 1068;

			public const int RBBIM_STYLE = 1;

			public const int RBBIM_CHILD = 16;

			public const int RBBIM_CHILDSIZE = 32;

			public const int RBBIM_SIZE = 64;

			public const int RBBIM_ID = 256;

			public const int RBBS_BREAK = 1;

			public const int RBBS_HIDDEN = 8;

			public const int RBBS_NOGRIPPER = 256;
		}

		public static class LVM
		{
			const int FIRST = 4096;

			public const int GETBKCOLOR = 4096;

			public const int SETBKCOLOR = 4097;

			public const int GETIMAGELIST = 4098;

			public const int SETIMAGELIST = 4099;

			public const int GETITEMCOUNT = 4100;

			public const int GETNEXTITEM = 4108;

			public const int GETITEMRECT = 4110;

			public const int GETITEMPOSITION = 4112;

			public const int HITTEST = 4114;

			public const int ENSUREVISIBLE = 4115;

			public const int SCROLL = 4116;

			public const int REDRAWITEMS = 4117;

			public const int GETEDITCONTROL = 4120;

			public const int GETHEADER = 4127;

			public const int CREATEDRAGIMAGE = 4129;

			public const int GETVIEWRECT = 4130;

			public const int GETTOPINDEX = 4135;

			public const int GETORIGIN = 4137;

			public const int UPDATE = 4138;

			public const int SETITEMSTATE = 4139;

			public const int GETITEMSTATE = 4140;

			public const int GETITEMSPACING = 4147;

			public const int SETICONSPACING = 4149;

			public const int SETEXTENDEDLISTVIEWSTYLE = 4150;

			public const int GETEXTENDEDLISTVIEWSTYLE = 4151;

			public const int GETSUBITEMRECT = 4152;

			public const int SUBITEMHITTEST = 4153;

			public const int GETCOLUMNORDERARRAY = 4155;

			public const int GETHOTITEM = 4157;

			public const int GETITEM = 4171;

			public const int GETSTRINGWIDTHW = 4183;

			public const int EDITLABEL = 4214;

			public const int SETBKIMAGEW = 4234;

			public const int SETSELECTEDCOLUMN = 4236;

			public const int GETVIEW = 4239;

			public const int SETGROUPINFO = 4243;

			public const int GETGROUPINFO = 4245;

			public const int GETSELECTEDCOLUMN = 4270;

			public const int SETCOLUMNWIDTH = 4126;

			public const int GETCOLUMNWIDTH = 4125;

			public const int QUERYINTERFACE = 4285;

			public const int LVIF_TEXT = 1;

			public const int LVIF_STATE = 8;

			public const int LVNI_FOCUSED = 1;

			public const int LVNI_SELECTED = 2;

			public const int LVNI_PREVIOUS = 32;

			public const int LVNI_VISIBLEONLY = 64;

			public const int LVNI_ABOVE = 256;

			public const int LVNI_BELOW = 512;

			public const int LVNI_TOLEFT = 1024;

			public const int LVNI_TORIGHT = 2048;

			public const int LVSIL_GROUPHEADER = 3;

			public const int LVGF_STATE = 4;

			public const int LVGF_TITLEIMAGE = 4096;

			public const int LVGS_COLLAPSED = 1;

			public const int LVGS_COLLAPSIBLE = 8;

			public const int LVS_SHOWSELALWAYS = 8;

			public const int LVS_EX_FULLROWSELECT = 32;
		}

		public static class EM
		{
			const int ECM_FIRST = 5376;

			public const int GETSEL = 176;

			public const int SETSEL = 177;

			public const int SETCUEBANNER = 5377;

			public const int SETMARGINS = 211;
		}

		public static class PBM
		{
			public const int SETSTATE = 1040;

			public const int PBST_ERROR = 2;
		}

		public static class TVM
		{
			const int FIRST = 4352;

			public const int GETNEXTITEM = 4362;

			public const int SELECTITEM = 4363;

			public const int GETEDITCONTROL = 4367;

			public const int HITTEST = 4369;

			public const int SETBKCOLOR = 4381;

			public const int SETTEXTCOLOR = 4382;

			public const int SETEXTENDEDSTYLE = 4396;

			public const int GETITEM = 4414;

			public const int EDITLABEL = 4417;

			public const int TVGN_PARENT = 3;

			public const int TVGN_CARET = 9;

			public const int TVIF_TEXT = 1;

			public const int TVIF_PARAM = 4;

			public const int TVHT_ONITEMBUTTON = 16;

			public const int TVS_EX_DOUBLEBUFFER = 4;

			public const int TVS_EX_AUTOHSCROLL = 32;

			public const int TVS_EX_FADEINOUTEXPANDOS = 64;
		}

		public static class TB
		{
			public const int ENABLEBUTTON = 1025;

			public const int SETSTATE = 1041;

			public const int GETSTATE = 1042;

			public const int GETTOOLTIPS = 1059;

			public const int HITTEST = 1093;

			public const int TBSTATE_PRESSED = 2;
		}

		public static class TTM
		{
			public const int POP = 1052;

			public const int UPDATE = 1053;

			public const int SETTITLE = 1057;
		}

		public static class HDM
		{
			const int FIRST = 4608;

			public const int GETITEMCOUNT = 4608;

			public const int GETITEMRECT = 4615;

			public const int GETITEM = 4619;

			public const int SETITEM = 4620;

			public const int HDI_WIDTH = 1;

			public const int HDI_TEXT = 2;

			public const int HDI_FORMAT = 4;

			public const int HDF_RIGHT = 1;

			public const int HDF_CENTER = 2;

			public const int HDF_SORTUP = 1024;

			public const int HDF_SORTDOWN = 512;

			public const int HDF_SPLITBUTTON = 16777216;
		}

		public static class SB
		{
			public const int SETTEXT = 1035;

			public const int GETTEXT = 1037;

			public const int GETTEXTLENGTH = 1036;
		}

		public static class TCM
		{
			const int TCM_FIRST = 4864;

			public const int HITTEST = 4877;
		}

		public static class CB
		{
			const int CBM_FIRST = 5888;

			public const int CB_GETEDITSEL = 320;

			public const int CBN_SELENDCANCEL = 10;

			public const int CB_SETCUEBANNER = 5891;
		}

		public static class LB
		{
			public const int GETCARETINDEX = 415;
		}
	}
}
