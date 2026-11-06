using System;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class RegisteredMessage
	{
		public static int ShellFileOpened
		{
			get
			{
				if (RegisteredMessage.msgShellFileOpened == 0)
				{
					RegisteredMessage.msgShellFileOpened = PInvoke.RegisterWindowMessage("ShellFileOpened");
				}
				return RegisteredMessage.msgShellFileOpened;
			}
		}

		public static int GetExplorerManagerWindow
		{
			get
			{
				if (RegisteredMessage.msgGetManager == 0)
				{
					RegisteredMessage.msgGetManager = PInvoke.RegisterWindowMessage("EM_GETMANAGER_QTTABBAR");
				}
				return RegisteredMessage.msgGetManager;
			}
		}

		public static int SetModal
		{
			get
			{
				if (RegisteredMessage.msgSetModal == 0)
				{
					RegisteredMessage.msgSetModal = PInvoke.RegisterWindowMessage("EM_SETMODAL_QTTABBAR");
				}
				return RegisteredMessage.msgSetModal;
			}
		}

		public static int ShowDesktopToolMenu
		{
			get
			{
				if (RegisteredMessage.msgShowMenu == 0)
				{
					RegisteredMessage.msgShowMenu = PInvoke.RegisterWindowMessage("QTDT_SHOWMENU");
				}
				return RegisteredMessage.msgShowMenu;
			}
		}

		public static int ShowDesktopContentsMenu
		{
			get
			{
				if (RegisteredMessage.msgShowDesktopContents == 0)
				{
					RegisteredMessage.msgShowDesktopContents = PInvoke.RegisterWindowMessage("QTDT_SHOWDESKTOPCONTENTS");
				}
				return RegisteredMessage.msgShowDesktopContents;
			}
		}

		public static int InvokeInDesktopThread
		{
			get
			{
				if (RegisteredMessage.msgDesktopThread == 0)
				{
					RegisteredMessage.msgDesktopThread = PInvoke.RegisterWindowMessage("QTDT_DESKTOPTHREAD");
				}
				return RegisteredMessage.msgDesktopThread;
			}
		}

		public static int NotifyPreviewTipEvent
		{
			get
			{
				if (RegisteredMessage.msgThumbnailNotify == 0)
				{
					RegisteredMessage.msgThumbnailNotify = PInvoke.RegisterWindowMessage("TMN_NOTIFY_QTTABBAR");
				}
				return RegisteredMessage.msgThumbnailNotify;
			}
		}

		public static int ShellContextmenuHandler
		{
			get
			{
				if (RegisteredMessage.msgCopyHandler == 0)
				{
					RegisteredMessage.msgCopyHandler = PInvoke.RegisterWindowMessage("SHELLEXT_MENUHANDLEER");
				}
				return RegisteredMessage.msgCopyHandler;
			}
		}

		public static int Unsubclass
		{
			get
			{
				if (RegisteredMessage.msgUnsubclass == 0)
				{
					RegisteredMessage.msgUnsubclass = PInvoke.RegisterWindowMessage("QTTabBar_UNSUBCLASS");
				}
				return RegisteredMessage.msgUnsubclass;
			}
		}

		public static int AreYouExtraView
		{
			get
			{
				if (RegisteredMessage.msgDetectExtraView == 0)
				{
					RegisteredMessage.msgDetectExtraView = PInvoke.RegisterWindowMessage("QTTabBar_DETECTEXTRAVIEW");
				}
				return RegisteredMessage.msgDetectExtraView;
			}
		}

		public static int SelectItem
		{
			get
			{
				if (RegisteredMessage.msgViewSelectItem == 0)
				{
					RegisteredMessage.msgViewSelectItem = PInvoke.RegisterWindowMessage("QTTabBar_SelectItem");
				}
				return RegisteredMessage.msgViewSelectItem;
			}
		}

		public static int DebugButtonMessage
		{
			get
			{
				if (RegisteredMessage.debugButtonMsg == 0)
				{
					RegisteredMessage.debugButtonMsg = PInvoke.RegisterWindowMessage("QuizoDebugButtonPlugin");
				}
				return RegisteredMessage.debugButtonMsg;
			}
		}

		const string STR_SHELLFILEOPENED = "ShellFileOpened";

		const string STR_EM_GETMANAGER = "EM_GETMANAGER_QTTABBAR";

		const string STR_EM_SETMODAL = "EM_SETMODAL_QTTABBAR";

		const string STR_QTDT_DESKTOPTHREAD = "QTDT_DESKTOPTHREAD";

		const string STR_QTDT_SHOWMENU = "QTDT_SHOWMENU";

		const string STR_QTDT_SHOWDESKTOPCONTENTS = "QTDT_SHOWDESKTOPCONTENTS";

		const string STR_TMN_NOTIFY = "TMN_NOTIFY_QTTABBAR";

		const string STR_SHELLEXT_MENUHANDLER = "SHELLEXT_MENUHANDLEER";

		const string STR_UNSUBCLASS = "QTTabBar_UNSUBCLASS";

		const string STR_AREYOUEXTRAVIEW = "QTTabBar_DETECTEXTRAVIEW";

		const string STR_VIEW_SELECTPIDL = "QTTabBar_SelectItem";

		static volatile int msgShellFileOpened;

		static volatile int msgGetManager;

		static volatile int msgSetModal;

		static volatile int msgDesktopThread;

		static volatile int msgShowMenu;

		static volatile int msgShowDesktopContents;

		static volatile int msgThumbnailNotify;

		static volatile int msgCopyHandler;

		static volatile int msgUnsubclass;

		static volatile int msgDetectExtraView;

		static volatile int msgViewSelectItem;

		static volatile int debugButtonMsg;
	}
}
