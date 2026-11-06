using System;
using QTPlugin;

namespace QTTabBarLib
{
	interface ICommandControlOwner
	{
		CommandControl CommandControl { get; }

		bool FocusFilterBox();

		bool ClearFilterBox(bool fFocusListView);

		bool TrySetFilterBoxText(string str, bool fFiringEvent = true);

		bool ClearFilterBoxAutoCompleteSource();

		bool PerformClickBuiltInItem(BuiltinCommandID id);

		bool PerformClickFromID(int id);

		bool UpdatePluginButton(IBarButton barButton, bool fEnabled, bool fRefreshImage);

		void RefreshBarState(BuiltinButtonRefreshes flag, BuiltinButtonRefreshes mask, BuiltinButtonRefreshSource source = BuiltinButtonRefreshSource.All);

		void RefreshBarStaticState(CommandBarSyncStaticCommand command, int value);

		void RefreshInstance(CommandBarSyncGenres flags);

		void RefreshVerticalBar();

		bool CanScrollTabBarWhenWheeledOnThis(IntPtr hwnd);

		bool DropdownHasKeyFocus { get; }

		CommandBarType BarType { get; }

		void NotifyShellChange(ShellNotifyInfo sni, bool fPrimaryInProcess);
	}
}
