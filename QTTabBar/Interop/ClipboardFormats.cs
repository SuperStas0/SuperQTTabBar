using System;
using System.Runtime.InteropServices.ComTypes;

namespace QTTabBarLib.Interop
{
	static class ClipboardFormats
	{
		public static ushort PreferredDropEffect
		{
			get
			{
				if (ClipboardFormats.cf_preferreddropeffect == 0)
				{
					ClipboardFormats.cf_preferreddropeffect = (ushort)PInvoke.RegisterClipboardFormat("Preferred DropEffect");
				}
				return ClipboardFormats.cf_preferreddropeffect;
			}
		}

		public static ushort ShellIDList
		{
			get
			{
				if (ClipboardFormats.cf_shellidlist == 0)
				{
					ClipboardFormats.cf_shellidlist = (ushort)PInvoke.RegisterClipboardFormat("Shell IDList Array");
				}
				return ClipboardFormats.cf_shellidlist;
			}
		}

		public static ushort DropDescription
		{
			get
			{
				if (ClipboardFormats.cf_dropdescription == 0)
				{
					ClipboardFormats.cf_dropdescription = (ushort)PInvoke.RegisterClipboardFormat("DropDescription");
				}
				return ClipboardFormats.cf_dropdescription;
			}
		}

		public static ushort DragWindow
		{
			get
			{
				if (ClipboardFormats.cf_dragwindow == 0)
				{
					ClipboardFormats.cf_dragwindow = (ushort)PInvoke.RegisterClipboardFormat("DragWindow");
				}
				return ClipboardFormats.cf_dragwindow;
			}
		}

		public static ushort SystemString
		{
			get
			{
				if (ClipboardFormats.cf_systemstring == 0)
				{
					ClipboardFormats.cf_systemstring = (ushort)PInvoke.RegisterClipboardFormat("System.String");
				}
				return ClipboardFormats.cf_systemstring;
			}
		}

		public static ushort Tab
		{
			get
			{
				if (ClipboardFormats.cf_tab == 0)
				{
					ClipboardFormats.cf_tab = (ushort)PInvoke.RegisterClipboardFormat("QTTabBar_Tab");
				}
				return ClipboardFormats.cf_tab;
			}
		}

		public static ushort TabCancel
		{
			get
			{
				if (ClipboardFormats.cf_tab_cancel == 0)
				{
					ClipboardFormats.cf_tab_cancel = (ushort)PInvoke.RegisterClipboardFormat("QTTabBar_Tab_Cancel");
				}
				return ClipboardFormats.cf_tab_cancel;
			}
		}

		public static ushort TabInternal
		{
			get
			{
				if (ClipboardFormats.cf_tab_internal == 0)
				{
					ClipboardFormats.cf_tab_internal = (ushort)PInvoke.RegisterClipboardFormat("QTTabBar_Tab_Internal");
				}
				return ClipboardFormats.cf_tab_internal;
			}
		}

		public static ushort IsShowingLayered
		{
			get
			{
				if (ClipboardFormats.cf_IsShowingLayered == 0)
				{
					ClipboardFormats.cf_IsShowingLayered = (ushort)PInvoke.RegisterClipboardFormat("IsShowingLayered");
				}
				return ClipboardFormats.cf_IsShowingLayered;
			}
		}

		public static ushort CommandButtonInfo
		{
			get
			{
				if (ClipboardFormats.cf_commandbuttoninfo == 0)
				{
					ClipboardFormats.cf_commandbuttoninfo = (ushort)PInvoke.RegisterClipboardFormat("QTTabBar_CommandButtonInfo");
				}
				return ClipboardFormats.cf_commandbuttoninfo;
			}
		}

		public static ushort CommandOptionItemInfo
		{
			get
			{
				if (ClipboardFormats.cf_commandbutton_optioniteminfo == 0)
				{
					ClipboardFormats.cf_commandbutton_optioniteminfo = (ushort)PInvoke.RegisterClipboardFormat("QTTabBar_CommandOptionItemInfo");
				}
				return ClipboardFormats.cf_commandbutton_optioniteminfo;
			}
		}

		public static ushort Groups
		{
			get
			{
				if (ClipboardFormats.cf_groups == 0)
				{
					ClipboardFormats.cf_groups = (ushort)PInvoke.RegisterClipboardFormat("QTTabBar_GroupNames");
				}
				return ClipboardFormats.cf_groups;
			}
		}

		public static FORMATETC CreateDefaultFormat(ushort cfFormat, TYMED tymed = TYMED.TYMED_HGLOBAL)
		{
			return new FORMATETC
			{
				cfFormat = (short)cfFormat,
				ptd = IntPtr.Zero,
				dwAspect = DVASPECT.DVASPECT_CONTENT,
				lindex = -1,
				tymed = tymed
			};
		}

		const string CFSTR_PREFERREDDROPEFFECT = "Preferred DropEffect";

		const string CFSTR_SHELLIDLIST = "Shell IDList Array";

		const string CFSTR_SYSTEMSTRING = "System.String";

		const string CFSTR_TAB = "QTTabBar_Tab";

		const string CFSTR_TAB_INTERNAL = "QTTabBar_Tab_Internal";

		const string CFSTR_TAB_CANCEL = "QTTabBar_Tab_Cancel";

		const string CFSTR_IsShowingLayered = "IsShowingLayered";

		const string CFSTR_COMMANDBUTTONINFO = "QTTabBar_CommandButtonInfo";

		const string CFSTR_COMMANDBUTTON_OPTIONITEMINFO = "QTTabBar_CommandOptionItemInfo";

		const string CFSTR_GROUPS = "QTTabBar_GroupNames";

		const string CFSTR_DROPDESCRIPTION = "DropDescription";

		const string CFSTR_DRAGWINDOW = "DragWindow";

		public const ushort CF_HDROP = 15;

		public const ushort CF_UNICODETEXT = 13;

		public const ushort CF_TEXT = 1;

		static ushort cf_systemstring;

		static ushort cf_tab;

		static ushort cf_tab_cancel;

		static ushort cf_tab_internal;

		static ushort cf_preferreddropeffect;

		static ushort cf_shellidlist;

		static ushort cf_IsShowingLayered;

		static ushort cf_commandbuttoninfo;

		static ushort cf_commandbutton_optioniteminfo;

		static ushort cf_groups;

		static ushort cf_dropdescription;

		static ushort cf_dragwindow;
	}
}
