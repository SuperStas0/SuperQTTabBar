using System;

namespace QTTabBarLib
{
	enum EventSource
	{
		NotAvailable = -1,
		TabClick,
		TabDoubleClick,
		TabMiddleClick,
		TabRightClick,
		TabBarDoubleClick,
		TabBarMiddleClick,
		TabBarRightClick,
		NavPaneClick,
		NavPaneMiddleClick,
		NavPaneEnter,
		BreadcrumbsClick,
		BreadcrumbsMiddleClick,
		CommandButtonClick,
		CommandButtonMiddleClick,
		WindowCloseButton,
		JumpListCommand,
		GroupMenuClick,
		GroupMenuMiddleClick,
		ViewIconDoubleClick,
		ViewIconMiddleClick,
		ViewFileIconMiddleClick,
		ViewBackgroundDoubleClick,
		ViewBackgroundMiddleClick,
		ViewEnterKey,
		PlusButtonClick,
		NavigationComplete,
		NavigationFailed,
		WindowOpened,
		WindowClosing,
		TabChanged
	}
}
