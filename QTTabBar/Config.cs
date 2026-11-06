using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class Config
	{
		public static int ListViewSortColumnColor
		{
			get
			{
				if (Config.Bool(Scts.SelectedColumnUseAccentColor) && Config.fListViewSortColumnColorUpdateRequired)
				{
					Config.fListViewSortColumnColorUpdateRequired = false;
					int colorRef = ViewColorManager.AccentColorCache.ColorRef;
					if (colorRef != -1)
					{
						Config.userListViewSortColumnColor = ViewColorManager.SetColorLuminosity(colorRef, (double)Config.SelectedColumnAccentColorLuminosity / 100.0);
					}
				}
				return Config.userListViewSortColumnColor;
			}
			set
			{
				Config.fListViewSortColumnColorUpdateRequired = true;
				Config.userListViewSortColumnColor = value;
			}
		}

		public static void UpdateListViewSortColumnColor()
		{
			Config.fListViewSortColumnColorUpdateRequired = true;
		}

		static Config()
		{
			Config.InitializeSection();
		}

		Config(int[] data)
		{
			this.bitVectorArray = new BitVectorArray(data);
		}

		static void InitializeSection()
		{
			Scts.ShowTooltip = BitVectorArray.CreateSection(1);
			Scts.ShowMenuBar = BitVectorArray.CreateSection(1, Scts.ShowTooltip);
			Scts.ShowTabSwitcher = BitVectorArray.CreateSection(1, Scts.ShowMenuBar);
			Scts.ShowNavigationButtons = BitVectorArray.CreateSection(2, Scts.ShowTabSwitcher);
			Scts.MultiRow = BitVectorArray.CreateSection(2, Scts.ShowNavigationButtons);
			Scts.MenuRenderer = BitVectorArray.CreateSection(3, Scts.MultiRow);
			Scts.CheckUpdate = BitVectorArray.CreateSection(1, Scts.MenuRenderer);
			Scts.SaveSettingsAuto = BitVectorArray.CreateSection(1, Scts.CheckUpdate);
			Scts.PlaySoundForError = BitVectorArray.CreateSection(1, Scts.SaveSettingsAuto);
			Scts.AllowShortcutsWithoutModKeys = BitVectorArray.CreateSection(1, Scts.PlaySoundForError);
			Scts.ActivateNewTab = BitVectorArray.CreateSection(1, Scts.AllowShortcutsWithoutModKeys);
			Scts.NoSameTab = BitVectorArray.CreateSection(1, Scts.ActivateNewTab);
			Scts.NewTabLocation = BitVectorArray.CreateSection(3, Scts.NoSameTab);
			Scts.NextActiveTab = BitVectorArray.CreateSection(4, Scts.NewTabLocation);
			Scts.RestoreTabs = BitVectorArray.CreateSection(1, Scts.NextActiveTab);
			Scts.RestoreLockedTabs = BitVectorArray.CreateSection(1, Scts.RestoreTabs);
			Scts.LockedTabLocksWindow = BitVectorArray.CreateSection(1, Scts.RestoreLockedTabs);
			Scts.CloseTabOnSeparated = BitVectorArray.CreateSection(1, Scts.LockedTabLocksWindow);
			Scts.TabIsDropTarget = BitVectorArray.CreateSection(1, Scts.CloseTabOnSeparated);
			Scts.Deprecated_03 = BitVectorArray.CreateSection(1, Scts.TabIsDropTarget);
			Scts.TabAutoSuffix = BitVectorArray.CreateSection(1, Scts.Deprecated_03);
			Scts.TabDoubleClicked = BitVectorArray.CreateSection(12, Scts.TabAutoSuffix);
			Scts.TabSwitcherAero = BitVectorArray.CreateSection(1, Scts.TabDoubleClicked);
			Scts.TabMiddleClicked = BitVectorArray.CreateSection(12, Scts.TabSwitcherAero);
			Scts.TabClickedWithCtrlKey = BitVectorArray.CreateSection(12, Scts.TabMiddleClicked);
			Scts.TabBarDoubleClicked = BitVectorArray.CreateSection(12, Scts.TabClickedWithCtrlKey);
			Scts.Deprecated_06 = BitVectorArray.CreateSection(3, Scts.TabBarDoubleClicked);
			Scts.Deprecated_07 = BitVectorArray.CreateSection(3, Scts.Deprecated_06);
			Scts.WindowCloseButtonClicked_Deprecated = BitVectorArray.CreateSection(2, Scts.Deprecated_07);
			Scts.JumpListCloseExecuted_Deprecated = BitVectorArray.CreateSection(2, Scts.WindowCloseButtonClicked_Deprecated);
			Scts.CaptureWindow = BitVectorArray.CreateSection(1, Scts.JumpListCloseExecuted_Deprecated);
			Scts.LockWindowSize = BitVectorArray.CreateSection(1, Scts.CaptureWindow);
			Scts.SaveWindowTransparency = BitVectorArray.CreateSection(1, Scts.LockWindowSize);
			Scts.SendWindowToTrayOnMinimize = BitVectorArray.CreateSection(1, Scts.SaveWindowTransparency);
			Scts.ResizeWindowOnRowCountChange = BitVectorArray.CreateSection(1, Scts.SendWindowToTrayOnMinimize);
			Scts.Deprecated_01 = BitVectorArray.CreateSection(2, Scts.ResizeWindowOnRowCountChange);
			Scts.ViewHorizontalScroll = BitVectorArray.CreateSection(1, Scts.Deprecated_01);
			Scts.ViewF2ChangeTextSelection = BitVectorArray.CreateSection(1, Scts.ViewHorizontalScroll);
			Scts.ViewCursorLoop = BitVectorArray.CreateSection(1, Scts.ViewF2ChangeTextSelection);
			Scts.Deprecated_02 = BitVectorArray.CreateSection(1, Scts.ViewCursorLoop);
			Scts.ViewBSKeyGoUp = BitVectorArray.CreateSection(1, Scts.Deprecated_02);
			Scts.MouseXButtonsNavigation = BitVectorArray.CreateSection(1, Scts.ViewBSKeyGoUp);
			Scts.GroupCloseAllOnOpening = BitVectorArray.CreateSection(1, Scts.MouseXButtonsNavigation);
			Scts.GroupMenuManagementItems = BitVectorArray.CreateSection(1, Scts.GroupCloseAllOnOpening);
			Scts.GroupContextMenuManagementItems = BitVectorArray.CreateSection(1, Scts.GroupMenuManagementItems);
			Scts.GroupStartUpIndicator = BitVectorArray.CreateSection(4, Scts.GroupContextMenuManagementItems);
			Scts.GroupStartUpTabLocation = BitVectorArray.CreateSection(3, Scts.GroupStartUpIndicator);
			Scts.SaveRecentTab = BitVectorArray.CreateSection(1, Scts.GroupStartUpTabLocation);
			Scts.SaveRecentFile = BitVectorArray.CreateSection(2, Scts.SaveRecentTab);
			Scts.SaveRecentFileFromAppLauncher = BitVectorArray.CreateSection(2, Scts.SaveRecentFile);
			Scts.Preview = BitVectorArray.CreateSection(2, Scts.SaveRecentFileFromAppLauncher);
			Scts.PreviewShowImageDetails = BitVectorArray.CreateSection(1, Scts.Preview);
			Scts.PreviewForFileInNetwork = BitVectorArray.CreateSection(1, Scts.PreviewShowImageDetails);
			Scts.PreviewTryExifThumbnail = BitVectorArray.CreateSection(1, Scts.PreviewForFileInNetwork);
			Scts.PreviewForCompressed = BitVectorArray.CreateSection(1, Scts.PreviewTryExifThumbnail);
			Scts.SubDirTip = BitVectorArray.CreateSection(2, Scts.PreviewForCompressed);
			Scts.SubDirTipMenuIncludeHiddens = BitVectorArray.CreateSection(1, Scts.SubDirTip);
			Scts.SubDirTipMenuIncludeSystems = BitVectorArray.CreateSection(1, Scts.SubDirTipMenuIncludeHiddens);
			Scts.SubDirTipMenuIncludeFiles = BitVectorArray.CreateSection(1, Scts.SubDirTipMenuIncludeSystems);
			Scts.SubDirTipMenuShowPreview = BitVectorArray.CreateSection(1, Scts.SubDirTipMenuIncludeFiles);
			Scts.SubDirTipAndMenuForCompressed = BitVectorArray.CreateSection(1, Scts.SubDirTipMenuShowPreview);
			Scts.SubDirMenuForDropHilited = BitVectorArray.CreateSection(1, Scts.SubDirTipAndMenuForCompressed);
			Scts.SubDirMenuForDropHilitedTab = BitVectorArray.CreateSection(1, Scts.SubDirMenuForDropHilited);
			Scts.HashWindowHashType = BitVectorArray.CreateSection(4, Scts.SubDirMenuForDropHilitedTab);
			Scts.HashWindowShowResult = BitVectorArray.CreateSection(1, Scts.HashWindowHashType);
			Scts.HashWindowTopmost = BitVectorArray.CreateSection(1, Scts.HashWindowShowResult);
			Scts.HashWindowFullPath = BitVectorArray.CreateSection(1, Scts.HashWindowTopmost);
			Scts.HashWindowClearOnClose = BitVectorArray.CreateSection(1, Scts.HashWindowFullPath);
			Scts.GroupFileEnabled = BitVectorArray.CreateSection(3, Scts.HashWindowClearOnClose);
			Scts.GroupFileIconOverlay = BitVectorArray.CreateSection(1, Scts.GroupFileEnabled);
			Scts.TabSizeAuto = BitVectorArray.CreateSection(2, Scts.GroupFileIconOverlay);
			Scts.TabTextBoldActive = BitVectorArray.CreateSection(1, Scts.TabSizeAuto);
			Scts.TabTextShadow = BitVectorArray.CreateSection(1, Scts.TabTextBoldActive);
			Scts.TabTextAlign = BitVectorArray.CreateSection(1, Scts.TabTextShadow);
			Scts.TabRenderingMode = BitVectorArray.CreateSection(3, Scts.TabTextAlign);
			Scts.TabFolderIcon = BitVectorArray.CreateSection(1, Scts.TabRenderingMode);
			Scts.TabFolderIconDriveLetter = BitVectorArray.CreateSection(1, Scts.TabFolderIcon);
			Scts.TabFolderIconShowMenu = BitVectorArray.CreateSection(1, Scts.TabFolderIconDriveLetter);
			Scts.TabCloseButton = BitVectorArray.CreateSection(1, Scts.TabFolderIconShowMenu);
			Scts.TabCloseButtonWithAlt = BitVectorArray.CreateSection(1, Scts.TabCloseButton);
			Scts.TabCloseButtonOnHover = BitVectorArray.CreateSection(1, Scts.TabCloseButtonWithAlt);
			Scts.RebarBackgroundColor = BitVectorArray.CreateSection(1, Scts.TabCloseButtonOnHover);
			Scts.RebarBackgroundImage = BitVectorArray.CreateSection(1, Scts.RebarBackgroundColor);
			Scts.RebarBackgroundImageMode = BitVectorArray.CreateSection(3, Scts.RebarBackgroundImage);
			Scts.Desktop_FirstItem = BitVectorArray.CreateSection(4, Scts.RebarBackgroundImageMode);
			Scts.Desktop_SecondItem = BitVectorArray.CreateSection(4, Scts.Desktop_FirstItem);
			Scts.Desktop_ThirdItem = BitVectorArray.CreateSection(4, Scts.Desktop_SecondItem);
			Scts.Desktop_FourthItem = BitVectorArray.CreateSection(4, Scts.Desktop_ThirdItem);
			Scts.Desktop_GroupExpanded = BitVectorArray.CreateSection(1, Scts.Desktop_FourthItem);
			Scts.Desktop_RecentTabExpanded = BitVectorArray.CreateSection(1, Scts.Desktop_GroupExpanded);
			Scts.Desktop_ApplicationExpanded = BitVectorArray.CreateSection(1, Scts.Desktop_RecentTabExpanded);
			Scts.Desktop_RecentFileExpanded = BitVectorArray.CreateSection(1, Scts.Desktop_ApplicationExpanded);
			Scts.Desktop_TaskBarDoubleClickEnabled = BitVectorArray.CreateSection(1, Scts.Desktop_RecentFileExpanded);
			Scts.Desktop_DesktopDoubleClickEnabled = BitVectorArray.CreateSection(1, Scts.Desktop_TaskBarDoubleClickEnabled);
			Scts.Desktop_LockMenu = BitVectorArray.CreateSection(1, Scts.Desktop_DesktopDoubleClickEnabled);
			Scts.Desktop_TitleBackground = BitVectorArray.CreateSection(1, Scts.Desktop_LockMenu);
			Scts.Desktop_IncludeGroup = BitVectorArray.CreateSection(1, Scts.Desktop_TitleBackground);
			Scts.Desktop_IncludeRecentTab = BitVectorArray.CreateSection(1, Scts.Desktop_IncludeGroup);
			Scts.Desktop_IncludeApplication = BitVectorArray.CreateSection(1, Scts.Desktop_IncludeRecentTab);
			Scts.Desktop_IncludeRecentFile = BitVectorArray.CreateSection(1, Scts.Desktop_IncludeApplication);
			Scts.Desktop_1ClickMenu = BitVectorArray.CreateSection(1, Scts.Desktop_IncludeRecentFile);
			Scts.Desktop_EnbleApplicationShortcuts = BitVectorArray.CreateSection(1, Scts.Desktop_1ClickMenu);
			Scts.Deprecated_04 = BitVectorArray.CreateSection(1, Scts.Desktop_EnbleApplicationShortcuts);
			Scts.ButtonBar_LargeButton = BitVectorArray.CreateSection(1, Scts.Deprecated_04);
			Scts.CommandBar_LockMenu = BitVectorArray.CreateSection(1, Scts.ButtonBar_LargeButton);
			Scts.CommandBar_ShowTextLabel = BitVectorArray.CreateSection(2, Scts.CommandBar_LockMenu);
			Scts.VersatileBar_IconSizeH = BitVectorArray.CreateSection(3, Scts.CommandBar_ShowTextLabel);
			Scts.VersatileBar_IconSizeV = BitVectorArray.CreateSection(3, Scts.VersatileBar_IconSizeH);
			Scts.CommandBar_TextImageRelation2nd = BitVectorArray.CreateSection(4, Scts.VersatileBar_IconSizeV);
			Scts.CommandBar_TextImageRelationVert = BitVectorArray.CreateSection(4, Scts.CommandBar_TextImageRelation2nd);
			Scts.CommandBar_VerticalEnabled = BitVectorArray.CreateSection(1, Scts.CommandBar_TextImageRelationVert);
			Scts.DrawVerticalExplorerBarBgColor = BitVectorArray.CreateSection(1, Scts.CommandBar_VerticalEnabled);
			Scts.VersatileBar_HideCloseButton = BitVectorArray.CreateSection(1, Scts.DrawVerticalExplorerBarBgColor);
			Scts.CommandBar_Frozen2nd = BitVectorArray.CreateSection(1, Scts.VersatileBar_HideCloseButton);
			Scts.CommandBar_FrozenVrt = BitVectorArray.CreateSection(1, Scts.CommandBar_Frozen2nd);
			Scts.UseDefaultTab = BitVectorArray.CreateSection(1, Scts.CommandBar_FrozenVrt);
			Scts.NoCloseDefaultTab = BitVectorArray.CreateSection(1, Scts.UseDefaultTab);
			Scts.AllowSameTabIfDropped = BitVectorArray.CreateSection(1, Scts.NoCloseDefaultTab);
			Scts.PreviewForInactiveWindow = BitVectorArray.CreateSection(1, Scts.AllowSameTabIfDropped);
			Scts.SubDirTipForInactiveWindow = BitVectorArray.CreateSection(1, Scts.PreviewForInactiveWindow);
			Scts.TabSubDirMenuAreaExtended = BitVectorArray.CreateSection(1, Scts.SubDirTipForInactiveWindow);
			Scts.SaveRecentFileExeFileSeparate = BitVectorArray.CreateSection(2, Scts.TabSubDirMenuAreaExtended);
			Scts.DisableManageBandLayout = BitVectorArray.CreateSection(1, Scts.SaveRecentFileExeFileSeparate);
			Scts.SaveExplorerTopMost = BitVectorArray.CreateSection(1, Scts.DisableManageBandLayout);
			Scts.ExplorerTopMost = BitVectorArray.CreateSection(1, Scts.SaveExplorerTopMost);
			Scts.NoDialogForUnknownGroup = BitVectorArray.CreateSection(1, Scts.ExplorerTopMost);
			Scts.NoDialogForInvalidGroupMember = BitVectorArray.CreateSection(1, Scts.NoDialogForUnknownGroup);
			Scts.NoDialogForEmptyGroup = BitVectorArray.CreateSection(1, Scts.NoDialogForInvalidGroupMember);
			Scts.NoDialogForEmptyGroupFile = BitVectorArray.CreateSection(1, Scts.NoDialogForEmptyGroup);
			Scts.NoDialogForPluginException = BitVectorArray.CreateSection(1, Scts.NoDialogForEmptyGroupFile);
			Scts.CommandBar_EnableSubDirTip2nd = BitVectorArray.CreateSection(1, Scts.NoDialogForPluginException);
			Scts.CommandBar_EnableSubDirTipVrt = BitVectorArray.CreateSection(1, Scts.CommandBar_EnableSubDirTip2nd);
			Scts.ViewBackgroundDoubleClicked = BitVectorArray.CreateSection(17, Scts.CommandBar_EnableSubDirTipVrt);
			Scts.NoDialogForRemoveGroupItem = BitVectorArray.CreateSection(1, Scts.ViewBackgroundDoubleClicked);
			Scts.ViewBackgroundMiddleClicked = BitVectorArray.CreateSection(17, Scts.NoDialogForRemoveGroupItem);
			Scts.NoDialogForRemoveItemFromVBar = BitVectorArray.CreateSection(1, Scts.ViewBackgroundMiddleClicked);
			Scts.PlaySoundOnCopy = BitVectorArray.CreateSection(1, Scts.NoDialogForRemoveItemFromVBar);
			Scts.PlaySoundOnCut = BitVectorArray.CreateSection(1, Scts.PlaySoundOnCopy);
			Scts.PlaySoundOnPaste = BitVectorArray.CreateSection(1, Scts.PlaySoundOnCut);
			Scts.PlaySoundOnDelete = BitVectorArray.CreateSection(1, Scts.PlaySoundOnPaste);
			Scts.NODialogForRemoveAppItem = BitVectorArray.CreateSection(1, Scts.PlaySoundOnDelete);
			Scts.Desktop_EnableTitleSkin = BitVectorArray.CreateSection(1, Scts.NODialogForRemoveAppItem);
			Scts.PlaySoundOnNavigation = BitVectorArray.CreateSection(2, Scts.Desktop_EnableTitleSkin);
			Scts.DisableMenuShortcutKeyString = BitVectorArray.CreateSection(1, Scts.PlaySoundOnNavigation);
			Scts.CommandBar_VerticalOnceEnabled = BitVectorArray.CreateSection(1, Scts.DisableMenuShortcutKeyString);
			Scts.TabClickedWithShftKey = BitVectorArray.CreateSection(12, Scts.CommandBar_VerticalOnceEnabled);
			Scts.TabClickedWithAltKey = BitVectorArray.CreateSection(12, Scts.TabClickedWithShftKey);
			Scts.TabMiddleClickedWithCtrlKey = BitVectorArray.CreateSection(12, Scts.TabClickedWithAltKey);
			Scts.TabMiddleClickedWithShftKey = BitVectorArray.CreateSection(12, Scts.TabMiddleClickedWithCtrlKey);
			Scts.TabMiddleClickedWithAltKey = BitVectorArray.CreateSection(12, Scts.TabMiddleClickedWithShftKey);
			Scts.TabBarDoubleClickedWithCtrlKey = BitVectorArray.CreateSection(12, Scts.TabMiddleClickedWithAltKey);
			Scts.TabBarDoubleClickedWithShftKey = BitVectorArray.CreateSection(12, Scts.TabBarDoubleClickedWithCtrlKey);
			Scts.TabBarDoubleClickedWithAltKey = BitVectorArray.CreateSection(12, Scts.TabBarDoubleClickedWithShftKey);
			Scts.TabBarMiddleClicked = BitVectorArray.CreateSection(12, Scts.TabBarDoubleClickedWithAltKey);
			Scts.TabBarMiddleClickedWithCtrlKey = BitVectorArray.CreateSection(12, Scts.TabBarMiddleClicked);
			Scts.TabBarMiddleClickedWithShftKey = BitVectorArray.CreateSection(12, Scts.TabBarMiddleClickedWithCtrlKey);
			Scts.TabBarMiddleClickedWithAltKey = BitVectorArray.CreateSection(12, Scts.TabBarMiddleClickedWithShftKey);
			Scts.RestoreAlways = BitVectorArray.CreateSection(1, Scts.TabBarMiddleClickedWithAltKey);
			Scts.TabNumber = BitVectorArray.CreateSection(1, Scts.RestoreAlways);
			Scts.ViewIconMiddleClicked = BitVectorArray.CreateSection(9, Scts.TabNumber);
			Scts.SubDirTipNoGhost = BitVectorArray.CreateSection(1, Scts.ViewIconMiddleClicked);
			Scts.ViewScrollWithoutFocus = BitVectorArray.CreateSection(1, Scts.SubDirTipNoGhost);
			Scts.TreeScrollWithoutFocus = BitVectorArray.CreateSection(1, Scts.ViewScrollWithoutFocus);
			Scts.PreviewNoSaveMediaPosition = BitVectorArray.CreateSection(1, Scts.TreeScrollWithoutFocus);
			Scts.PreviewOnScreenCorner = BitVectorArray.CreateSection(1, Scts.PreviewNoSaveMediaPosition);
			Scts.PreviewStop = BitVectorArray.CreateSection(1, Scts.PreviewOnScreenCorner);
			Scts.PreviewFullSizeMode = BitVectorArray.CreateSection(1, Scts.PreviewStop);
			Scts.TabDragHoverAction = BitVectorArray.CreateSection(7, Scts.PreviewFullSizeMode);
			Scts.TabDefaultDropEffect = BitVectorArray.CreateSection(3, Scts.TabDragHoverAction);
			Scts.GroupExpandSubItems = BitVectorArray.CreateSection(1, Scts.TabDefaultDropEffect);
			Scts.NoDialogForRemoveGroupSubItem = BitVectorArray.CreateSection(1, Scts.GroupExpandSubItems);
			Scts.SaveRecentTabWhen = BitVectorArray.CreateSection(4, Scts.NoDialogForRemoveGroupSubItem);
			Scts.LockedTabPreventsSelectionChange = BitVectorArray.CreateSection(1, Scts.SaveRecentTabWhen);
			Scts.LockedTabCanNotNavigate = BitVectorArray.CreateSection(1, Scts.LockedTabPreventsSelectionChange);
			Scts.NoNameDisplayTipForDetailView = BitVectorArray.CreateSection(1, Scts.LockedTabCanNotNavigate);
			Scts.OptionWndSeparatedTaskButton = BitVectorArray.CreateSection(1, Scts.NoNameDisplayTipForDetailView);
			Scts.DisableWindowHorizontalMaximize = BitVectorArray.CreateSection(1, Scts.OptionWndSeparatedTaskButton);
			Scts.HashWindowSeparatedTaskButton = BitVectorArray.CreateSection(1, Scts.DisableWindowHorizontalMaximize);
			Scts.RecentTabPerSession = BitVectorArray.CreateSection(1, Scts.HashWindowSeparatedTaskButton);
			Scts.RecentFilePerSession = BitVectorArray.CreateSection(1, Scts.RecentTabPerSession);
			Scts.SubDirMenuNoSortLibraray = BitVectorArray.CreateSection(1, Scts.RecentFilePerSession);
			Scts.DetailTooltip = BitVectorArray.CreateSection(1, Scts.SubDirMenuNoSortLibraray);
			Scts.DetailsInStatusText = BitVectorArray.CreateSection(1, Scts.DetailTooltip);
			Scts.GroupFolderMenuForSubItems = BitVectorArray.CreateSection(1, Scts.DetailsInStatusText);
			Scts.PreviewWithShiftKeyDown = BitVectorArray.CreateSection(1, Scts.GroupFolderMenuForSubItems);
			Scts.AutoHideTabBar = BitVectorArray.CreateSection(1, Scts.PreviewWithShiftKeyDown);
			Scts.AutoHideCommandBar1st = BitVectorArray.CreateSection(1, Scts.AutoHideTabBar);
			Scts.AutoHideCommandBar2nd = BitVectorArray.CreateSection(1, Scts.AutoHideCommandBar1st);
			Scts.AutoHideCommandBarV = BitVectorArray.CreateSection(1, Scts.AutoHideCommandBar2nd);
			Scts.ExpandToolbarsMaximizedWnd = BitVectorArray.CreateSection(1, Scts.AutoHideCommandBarV);
			Scts.NoExpandToolbarsOnTabChange = BitVectorArray.CreateSection(1, Scts.ExpandToolbarsMaximizedWnd);
			Scts.NoAutoShowToolbars = BitVectorArray.CreateSection(1, Scts.NoExpandToolbarsOnTabChange);
			Scts.BottomTabBarEnabled = BitVectorArray.CreateSection(1, Scts.NoAutoShowToolbars);
			Scts.AutoHideBottomTabBar = BitVectorArray.CreateSection(1, Scts.BottomTabBarEnabled);
			Scts.NoWheelTabChange = BitVectorArray.CreateSection(1, Scts.AutoHideBottomTabBar);
			Scts.ExplorerBarPriority = BitVectorArray.CreateSection(1, Scts.NoWheelTabChange);
			Scts.TabAnimation = BitVectorArray.CreateSection(1, Scts.ExplorerBarPriority);
			Scts.Deprecated_05 = BitVectorArray.CreateSection(1, Scts.TabAnimation);
			Scts.AlwaysColumnHeader = BitVectorArray.CreateSection(1, Scts.Deprecated_05);
			Scts.ViewVistaLayout = BitVectorArray.CreateSection(1, Scts.AlwaysColumnHeader);
			Scts.ViewNoFullRowSelect = BitVectorArray.CreateSection(1, Scts.ViewVistaLayout);
			Scts.ViewWatermarking = BitVectorArray.CreateSection(1, Scts.ViewNoFullRowSelect);
			Scts.Deprecated_08 = BitVectorArray.CreateSection(1, Scts.ViewWatermarking);
			Scts.Deprecated_09 = BitVectorArray.CreateSection(1, Scts.Deprecated_08);
			Scts.SwapMouseXButtons = BitVectorArray.CreateSection(1, Scts.Deprecated_09);
			Scts.DrawHorizontalExplorerBarBgColor = BitVectorArray.CreateSection(1, Scts.SwapMouseXButtons);
			Scts.TabIsNotDragSourceToTab = BitVectorArray.CreateSection(1, Scts.DrawHorizontalExplorerBarBgColor);
			Scts.TabIsNotDragSourceToBar = BitVectorArray.CreateSection(1, Scts.TabIsNotDragSourceToTab);
			Scts.ViewFixWidthListColumn = BitVectorArray.CreateSection(1, Scts.TabIsNotDragSourceToBar);
			Scts.Desktop_IncludeDesktop = BitVectorArray.CreateSection(1, Scts.ViewFixWidthListColumn);
			Scts.Desktop_FifthItem = BitVectorArray.CreateSection(4, Scts.Desktop_IncludeDesktop);
			Scts.Desktop_DesktopExpanded = BitVectorArray.CreateSection(1, Scts.Desktop_FifthItem);
			Scts.Desktop_1ClickMenuOnDesktop = BitVectorArray.CreateSection(1, Scts.Desktop_DesktopExpanded);
			Scts.Desktop_1MiddelClickMenuOnDesktop = BitVectorArray.CreateSection(1, Scts.Desktop_1ClickMenuOnDesktop);
			Scts.ReverseRTLTabBar = BitVectorArray.CreateSection(1, Scts.Desktop_1MiddelClickMenuOnDesktop);
			Scts.FocusViewOnControlPanel = BitVectorArray.CreateSection(1, Scts.ReverseRTLTabBar);
			Scts.BreadcrumbsLeftClick = BitVectorArray.CreateSection(4, Scts.FocusViewOnControlPanel);
			Scts.BreadcrumbsLeftClickCtrl = BitVectorArray.CreateSection(4, Scts.BreadcrumbsLeftClick);
			Scts.BreadcrumbsLeftClickShft = BitVectorArray.CreateSection(4, Scts.BreadcrumbsLeftClickCtrl);
			Scts.BreadcrumbsLeftClickAlt = BitVectorArray.CreateSection(4, Scts.BreadcrumbsLeftClickShft);
			Scts.BreadcrumbsMiddleClick = BitVectorArray.CreateSection(4, Scts.BreadcrumbsLeftClickAlt);
			Scts.BreadcrumbsMiddleClickCtrl = BitVectorArray.CreateSection(4, Scts.BreadcrumbsMiddleClick);
			Scts.BreadcrumbsMiddleClickShft = BitVectorArray.CreateSection(4, Scts.BreadcrumbsMiddleClickCtrl);
			Scts.BreadcrumbsMiddleClickAlt = BitVectorArray.CreateSection(4, Scts.BreadcrumbsMiddleClickShft);
			Scts.TreeItemClicked = BitVectorArray.CreateSection(5, Scts.BreadcrumbsMiddleClickAlt);
			Scts.TreeItemClickedCtrl = BitVectorArray.CreateSection(5, Scts.TreeItemClicked);
			Scts.TreeItemClickedShft = BitVectorArray.CreateSection(5, Scts.TreeItemClickedCtrl);
			Scts.TreeItemClickedAlt = BitVectorArray.CreateSection(5, Scts.TreeItemClickedShft);
			Scts.TreeItemMiddleClicked = BitVectorArray.CreateSection(5, Scts.TreeItemClickedAlt);
			Scts.TreeItemMiddleClickedCtrl = BitVectorArray.CreateSection(5, Scts.TreeItemMiddleClicked);
			Scts.TreeItemMiddleClickedShft = BitVectorArray.CreateSection(5, Scts.TreeItemMiddleClickedCtrl);
			Scts.TreeItemMiddleClickedAlt = BitVectorArray.CreateSection(5, Scts.TreeItemMiddleClickedShft);
			Scts.TreeItemEnterKeyDown = BitVectorArray.CreateSection(5, Scts.TreeItemMiddleClickedAlt);
			Scts.TreeItemEnterKeyDownCtrl = BitVectorArray.CreateSection(5, Scts.TreeItemEnterKeyDown);
			Scts.TreeItemEnterKeyDownShft = BitVectorArray.CreateSection(5, Scts.TreeItemEnterKeyDownCtrl);
			Scts.TreeItemEnterKeyDownAlt = BitVectorArray.CreateSection(5, Scts.TreeItemEnterKeyDownShft);
			Scts.VersatileBarItemClick = BitVectorArray.CreateSection(7, Scts.TreeItemEnterKeyDownAlt);
			Scts.VersatileBarItemClickCtrl = BitVectorArray.CreateSection(7, Scts.VersatileBarItemClick);
			Scts.VersatileBarItemClickShft = BitVectorArray.CreateSection(7, Scts.VersatileBarItemClickCtrl);
			Scts.VersatileBarItemClickAlt = BitVectorArray.CreateSection(7, Scts.VersatileBarItemClickShft);
			Scts.VersatileBarItemMiddleClick = BitVectorArray.CreateSection(7, Scts.VersatileBarItemClickAlt);
			Scts.VersatileBarItemMiddleClickCtrl = BitVectorArray.CreateSection(7, Scts.VersatileBarItemMiddleClick);
			Scts.VersatileBarItemMiddleClickShft = BitVectorArray.CreateSection(7, Scts.VersatileBarItemMiddleClickCtrl);
			Scts.VersatileBarItemMiddleClickAlt = BitVectorArray.CreateSection(7, Scts.VersatileBarItemMiddleClickShft);
			Scts.WindowCloseButtonClicked = BitVectorArray.CreateSection(4, Scts.VersatileBarItemMiddleClickAlt);
			Scts.WindowCloseButtonClickedCtrl = BitVectorArray.CreateSection(4, Scts.WindowCloseButtonClicked);
			Scts.WindowCloseButtonClickedShft = BitVectorArray.CreateSection(4, Scts.WindowCloseButtonClickedCtrl);
			Scts.WindowCloseButtonClickedAlt = BitVectorArray.CreateSection(4, Scts.WindowCloseButtonClickedShft);
			Scts.JumpListCloseExecuted = BitVectorArray.CreateSection(4, Scts.WindowCloseButtonClickedAlt);
			Scts.JumpListCloseExecutedCtrl = BitVectorArray.CreateSection(4, Scts.JumpListCloseExecuted);
			Scts.JumpListCloseExecutedShft = BitVectorArray.CreateSection(4, Scts.JumpListCloseExecutedCtrl);
			Scts.JumpListCloseExecutedAlt = BitVectorArray.CreateSection(4, Scts.JumpListCloseExecutedShft);
			Scts.Desktop_NoDesktopMenuAtAll = BitVectorArray.CreateSection(1, Scts.JumpListCloseExecutedAlt);
			Scts.CommandBar_NoStartDrag = BitVectorArray.CreateSection(1, Scts.Desktop_NoDesktopMenuAtAll);
			Scts.TabDragDropCreateWindow = BitVectorArray.CreateSection(1, Scts.CommandBar_NoStartDrag);
			Scts.TabIsNotDragSource = BitVectorArray.CreateSection(1, Scts.TabDragDropCreateWindow);
			Scts.TabBarIsNotDropTatget = BitVectorArray.CreateSection(1, Scts.TabIsNotDragSource);
			Scts.RecentTabAllowDuplication = BitVectorArray.CreateSection(1, Scts.TabBarIsNotDropTatget);
			Scts.Desktop_OpenFolderInCurrentMonitor = BitVectorArray.CreateSection(1, Scts.RecentTabAllowDuplication);
			Scts.Desktop_MoveCaptorWindow = BitVectorArray.CreateSection(1, Scts.Desktop_OpenFolderInCurrentMonitor);
			Scts.PreviewFullscreenMonitor = BitVectorArray.CreateSection(4, Scts.Desktop_MoveCaptorWindow);
			Scts.PreviewStopText = BitVectorArray.CreateSection(1, Scts.PreviewFullscreenMonitor);
			Scts.PreviewStopMedia = BitVectorArray.CreateSection(1, Scts.PreviewStopText);
			Scts.PreviewStopPicture = BitVectorArray.CreateSection(1, Scts.PreviewStopMedia);
			Scts.OpenFolderInCurrentMonitor = BitVectorArray.CreateSection(1, Scts.PreviewStopPicture);
			Scts.MoveCaptorWindow = BitVectorArray.CreateSection(1, Scts.OpenFolderInCurrentMonitor);
			Scts.PreviewAlwaysMaxSized = BitVectorArray.CreateSection(1, Scts.MoveCaptorWindow);
			Scts.ViewDisableExtendedColor = BitVectorArray.CreateSection(1, Scts.PreviewAlwaysMaxSized);
			Scts.ViewEnableColorShellExt = BitVectorArray.CreateSection(1, Scts.ViewDisableExtendedColor);
			Scts.ViewExtClrOverwritesNTFSClr = BitVectorArray.CreateSection(1, Scts.ViewEnableColorShellExt);
			Scts.CaptureWindowByShellExeHook = BitVectorArray.CreateSection(1, Scts.ViewExtClrOverwritesNTFSClr);
			Scts.NoCaptureWinKeyAndE = BitVectorArray.CreateSection(1, Scts.CaptureWindowByShellExeHook);
			Scts.PreviewFullscreenInfo = BitVectorArray.CreateSection(2, Scts.NoCaptureWinKeyAndE);
			Scts.PreviewPlayNextOnEnd = BitVectorArray.CreateSection(1, Scts.PreviewFullscreenInfo);
			Scts.PreviewSoftwareRendering = BitVectorArray.CreateSection(1, Scts.PreviewPlayNextOnEnd);
			Scts.CloseFailedTab = BitVectorArray.CreateSection(1, Scts.PreviewSoftwareRendering);
			Scts.Desktop_NoCaptureDesktop = BitVectorArray.CreateSection(1, Scts.CloseFailedTab);
			Scts.SubDirMenuSort = BitVectorArray.CreateSection(7, Scts.Desktop_NoCaptureDesktop);
			Scts.TabPaddingEnabled = BitVectorArray.CreateSection(1, Scts.SubDirMenuSort);
			Scts.CheckUpdateNoBeta = BitVectorArray.CreateSection(1, Scts.TabPaddingEnabled);
			Scts.WaitForNetworkTimeout = BitVectorArray.CreateSection(1, Scts.CheckUpdateNoBeta);
			Scts.RecentTabOrder = BitVectorArray.CreateSection(3, Scts.WaitForNetworkTimeout);
			Scts.RecentFileOrder = BitVectorArray.CreateSection(3, Scts.RecentTabOrder);
			Scts.DropHelperOnDesktop = BitVectorArray.CreateSection(1, Scts.RecentFileOrder);
			Scts.DropHelperOnFolderView = BitVectorArray.CreateSection(1, Scts.DropHelperOnDesktop);
			Scts.DropHelperFolders = BitVectorArray.CreateSection(1, Scts.DropHelperOnFolderView);
			Scts.DropHelperLinks = BitVectorArray.CreateSection(1, Scts.DropHelperFolders);
			Scts.ShrinkTabBarOnlyWhenSoleTab = BitVectorArray.CreateSection(1, Scts.DropHelperLinks);
			Scts.ShrinkBtmBarOnlyWhenSoleTab = BitVectorArray.CreateSection(1, Scts.ShrinkTabBarOnlyWhenSoleTab);
			Scts.FileRenamerCaseSensitive = BitVectorArray.CreateSection(1, Scts.ShrinkBtmBarOnlyWhenSoleTab);
			Scts.FileRenamerRegex = BitVectorArray.CreateSection(1, Scts.FileRenamerCaseSensitive);
			Scts.FileRenamerSubdirectory = BitVectorArray.CreateSection(1, Scts.FileRenamerRegex);
			Scts.FileRenamerCollision = BitVectorArray.CreateSection(2, Scts.FileRenamerSubdirectory);
			Scts.FileRenamerTargets = BitVectorArray.CreateSection(2, Scts.FileRenamerCollision);
			Scts.CommandBar_NoDropSiblings = BitVectorArray.CreateSection(1, Scts.FileRenamerTargets);
			Scts.FocusOnStartUp = BitVectorArray.CreateSection(4, Scts.CommandBar_NoDropSiblings);
			Scts.ViewSelClmnClrOverExtClrs = BitVectorArray.CreateSection(1, Scts.FocusOnStartUp);
			Scts.TabGroupColor = BitVectorArray.CreateSection(7, Scts.ViewSelClmnClrOverExtClrs);
			Scts.SubDirMenuIgnoreCustomColors = BitVectorArray.CreateSection(1, Scts.TabGroupColor);
			Scts.FileRenamerConsecutive = BitVectorArray.CreateSection(1, Scts.SubDirMenuIgnoreCustomColors);
			Scts.FileRenamerConsecutiveNoPerFolder = BitVectorArray.CreateSection(1, Scts.FileRenamerConsecutive);
			Scts.FileRenamerListViewExpanded = BitVectorArray.CreateSection(1, Scts.FileRenamerConsecutiveNoPerFolder);
			Scts.FileRenamerSelection = BitVectorArray.CreateSection(1, Scts.FileRenamerListViewExpanded);
			Scts.TabGroupColorNoApplyToMenu = BitVectorArray.CreateSection(1, Scts.FileRenamerSelection);
			Scts.CommandBar_ShowTextLabel2nd = BitVectorArray.CreateSection(2, Scts.TabGroupColorNoApplyToMenu);
			Scts.CommandBar_ShowTextLabelVrt = BitVectorArray.CreateSection(2, Scts.CommandBar_ShowTextLabel2nd);
			Scts.CommandBar_TextImageRelation1st = BitVectorArray.CreateSection(4, Scts.CommandBar_ShowTextLabelVrt);
			Scts.CommandBar_Frozen1st = BitVectorArray.CreateSection(1, Scts.CommandBar_TextImageRelation1st);
			Scts.CommandBar_EnableSubDirTip1st = BitVectorArray.CreateSection(1, Scts.CommandBar_Frozen1st);
			Scts.CommandBar_DefautLabelInvisibile = BitVectorArray.CreateSection(1, Scts.CommandBar_EnableSubDirTip1st);
			Scts.NoDialogForCommandButtonCreationTime = BitVectorArray.CreateSection(1, Scts.CommandBar_DefautLabelInvisibile);
			Scts.CommandBar_Option_NoPoolDropped = BitVectorArray.CreateSection(1, Scts.NoDialogForCommandButtonCreationTime);
			Scts.NoDialogForCommandButtonDelete = BitVectorArray.CreateSection(1, Scts.CommandBar_Option_NoPoolDropped);
			Scts.FolderTreeBackColorEnabled = BitVectorArray.CreateSection(1, Scts.NoDialogForCommandButtonDelete);
			Scts.FolderTreeForeColorEnabled = BitVectorArray.CreateSection(1, Scts.FolderTreeBackColorEnabled);
			Scts.ChooseTabDialogView = BitVectorArray.CreateSection(2, Scts.FolderTreeForeColorEnabled);
			Scts.FileRenamerFollowNavigation = BitVectorArray.CreateSection(1, Scts.ChooseTabDialogView);
			Scts.FileRenamerFollowSelectionChange = BitVectorArray.CreateSection(1, Scts.FileRenamerFollowNavigation);
			Scts.NoFolderVerbs = BitVectorArray.CreateSection(1, Scts.FileRenamerFollowSelectionChange);
			Scts.ViewExtClrIgnoreRename = BitVectorArray.CreateSection(1, Scts.NoFolderVerbs);
			Scts.TabCloseButtonDisableSkin = BitVectorArray.CreateSection(1, Scts.ViewExtClrIgnoreRename);
			Scts.TabLockIconDisableSkin = BitVectorArray.CreateSection(1, Scts.TabCloseButtonDisableSkin);
			Scts.ExtraViewBarEnabled2nd = BitVectorArray.CreateSection(1, Scts.TabLockIconDisableSkin);
			Scts.ExtraViewNavButtons2nd = BitVectorArray.CreateSection(2, Scts.ExtraViewBarEnabled2nd);
			Scts.ExtraViewBarEnabled3rd = BitVectorArray.CreateSection(1, Scts.ExtraViewNavButtons2nd);
			Scts.ExtraViewNavButtons3rd = BitVectorArray.CreateSection(2, Scts.ExtraViewBarEnabled3rd);
			Scts.ExtraViewVisibleMode2nd = BitVectorArray.CreateSection(2, Scts.ExtraViewNavButtons3rd);
			Scts.ExtraViewVisibleMode3rd = BitVectorArray.CreateSection(2, Scts.ExtraViewVisibleMode2nd);
			Scts.ExtraViewPriority = BitVectorArray.CreateSection(1, Scts.ExtraViewVisibleMode3rd);
			Scts.ExtraViewNoTab2nd = BitVectorArray.CreateSection(1, Scts.ExtraViewPriority);
			Scts.ExtraViewNoTab3rd = BitVectorArray.CreateSection(1, Scts.ExtraViewNoTab2nd);
			Scts.ExtraViewAlwaysAddStartups2nd = BitVectorArray.CreateSection(1, Scts.ExtraViewNoTab3rd);
			Scts.ExtraViewAlwaysAddStartups3rd = BitVectorArray.CreateSection(1, Scts.ExtraViewAlwaysAddStartups2nd);
			Scts.ExtraViewNoDetailsPane2nd = BitVectorArray.CreateSection(1, Scts.ExtraViewAlwaysAddStartups3rd);
			Scts.ExtraViewCommandBar2nd = BitVectorArray.CreateSection(1, Scts.ExtraViewNoDetailsPane2nd);
			Scts.ExtraViewNoDetailsPane3rd = BitVectorArray.CreateSection(1, Scts.ExtraViewCommandBar2nd);
			Scts.ExtraViewCommandBar3rd = BitVectorArray.CreateSection(1, Scts.ExtraViewNoDetailsPane3rd);
			Scts.GroupMenuItemOnClicked = BitVectorArray.CreateSection(12, Scts.ExtraViewCommandBar3rd);
			Scts.GroupMenuItemOnClickedSft = BitVectorArray.CreateSection(12, Scts.GroupMenuItemOnClicked);
			Scts.GroupMenuItemOnClickedCtl = BitVectorArray.CreateSection(12, Scts.GroupMenuItemOnClickedSft);
			Scts.GroupMenuItemOnClickedAlt = BitVectorArray.CreateSection(12, Scts.GroupMenuItemOnClickedCtl);
			Scts.GroupMenuItemOnMiddledClicked = BitVectorArray.CreateSection(12, Scts.GroupMenuItemOnClickedAlt);
			Scts.GroupMenuItemOnMiddledClickedSft = BitVectorArray.CreateSection(12, Scts.GroupMenuItemOnMiddledClicked);
			Scts.GroupMenuItemOnMiddledClickedCtl = BitVectorArray.CreateSection(12, Scts.GroupMenuItemOnMiddledClickedSft);
			Scts.GroupMenuItemOnMiddledClickedAlt = BitVectorArray.CreateSection(12, Scts.GroupMenuItemOnMiddledClickedCtl);
			Scts.ExtraViewAddressBar2nd = BitVectorArray.CreateSection(2, Scts.GroupMenuItemOnMiddledClickedAlt);
			Scts.ExtraViewAddressBar3rd = BitVectorArray.CreateSection(2, Scts.ExtraViewAddressBar2nd);
			Scts.ExtraViewUseStartupFolder2nd = BitVectorArray.CreateSection(1, Scts.ExtraViewAddressBar3rd);
			Scts.ExtraViewUseStartupFolder3rd = BitVectorArray.CreateSection(1, Scts.ExtraViewUseStartupFolder2nd);
			Scts.FileRenamerTopMost = BitVectorArray.CreateSection(1, Scts.ExtraViewUseStartupFolder3rd);
			Scts.FocusNextViewByTabIfFocused = BitVectorArray.CreateSection(1, Scts.FileRenamerTopMost);
			Scts.CapturingView = BitVectorArray.CreateSection(4, Scts.FocusNextViewByTabIfFocused);
			Scts.PlaySoundsInAppVolume = BitVectorArray.CreateSection(1, Scts.CapturingView);
			Scts.TabBarPriority = BitVectorArray.CreateSection(1, Scts.PlaySoundsInAppVolume);
			Scts.ActivateTabBarOnRequired = BitVectorArray.CreateSection(1, Scts.TabBarPriority);
			Scts.ExtraViewHideBarOnLastTabClosed2nd = BitVectorArray.CreateSection(1, Scts.ActivateTabBarOnRequired);
			Scts.ExtraViewHideBarOnLastTabClosed3rd = BitVectorArray.CreateSection(1, Scts.ExtraViewHideBarOnLastTabClosed2nd);
			Scts.ExtraViewNoDefaultLocation2nd = BitVectorArray.CreateSection(1, Scts.ExtraViewHideBarOnLastTabClosed3rd);
			Scts.ExtraViewNoDefaultLocation3rd = BitVectorArray.CreateSection(1, Scts.ExtraViewNoDefaultLocation2nd);
			Scts.NoCaptureDesktop = BitVectorArray.CreateSection(1, Scts.ExtraViewNoDefaultLocation3rd);
			Scts.TabWheelWithRightBtn = BitVectorArray.CreateSection(1, Scts.NoCaptureDesktop);
			Scts.ViewNoFocusedBorder = BitVectorArray.CreateSection(1, Scts.TabWheelWithRightBtn);
			Scts.NoDialogForCommandButtonAddMany = BitVectorArray.CreateSection(1, Scts.ViewNoFocusedBorder);
			Scts.ExtraViewNoKeepViewRatio = BitVectorArray.CreateSection(1, Scts.NoDialogForCommandButtonAddMany);
			Scts.CopyCreationTime = BitVectorArray.CreateSection(1, Scts.ExtraViewNoKeepViewRatio);
			Scts.TopTabBarStayAboveDefaultView = BitVectorArray.CreateSection(1, Scts.CopyCreationTime);
			Scts.ExtraViewTabBarPos2nd = BitVectorArray.CreateSection(2, Scts.TopTabBarStayAboveDefaultView);
			Scts.ExtraViewTabBarPos3rd = BitVectorArray.CreateSection(2, Scts.ExtraViewTabBarPos2nd);
			Scts.MenuRendererEx = BitVectorArray.CreateSection(7, Scts.ExtraViewTabBarPos3rd);
			Scts.IncrementalSearch = BitVectorArray.CreateSection(1, Scts.MenuRendererEx);
			Scts.IncrementalSearchPartialMatch = BitVectorArray.CreateSection(1, Scts.IncrementalSearch);
			Scts.IncrementalSearchLoop = BitVectorArray.CreateSection(1, Scts.IncrementalSearchPartialMatch);
			Scts.IncrementalNoUseIFilterPlgin = BitVectorArray.CreateSection(1, Scts.IncrementalSearchLoop);
			Scts.FileRenamerListCaseSensitive = BitVectorArray.CreateSection(1, Scts.IncrementalNoUseIFilterPlgin);
			Scts.FileRenamerListPreserveExt = BitVectorArray.CreateSection(1, Scts.FileRenamerListCaseSensitive);
			Scts.FileRenamerListRegex = BitVectorArray.CreateSection(1, Scts.FileRenamerListPreserveExt);
			Scts.FileRenamerListSelection = BitVectorArray.CreateSection(1, Scts.FileRenamerListRegex);
			Scts.ViewSelClmnClrBlendExtClrs = BitVectorArray.CreateSection(1, Scts.FileRenamerListSelection);
			Scts.LogFileOperations = BitVectorArray.CreateSection(1, Scts.ViewSelClmnClrBlendExtClrs);
			Scts.ExtraViewDefaultTabOnClose2nd = BitVectorArray.CreateSection(1, Scts.LogFileOperations);
			Scts.ExtraViewDefaultTabOnClose3rd = BitVectorArray.CreateSection(1, Scts.ExtraViewDefaultTabOnClose2nd);
			Scts.ExtraViewNoCloseDefaultTab2nd = BitVectorArray.CreateSection(1, Scts.ExtraViewDefaultTabOnClose3rd);
			Scts.ExtraViewNoCloseDefaultTab3rd = BitVectorArray.CreateSection(1, Scts.ExtraViewNoCloseDefaultTab2nd);
			Scts.PlusButtonOnTabBar = BitVectorArray.CreateSection(1, Scts.ExtraViewNoCloseDefaultTab3rd);
			Scts.IncrementalSearchOnMenuDisabled = BitVectorArray.CreateSection(1, Scts.PlusButtonOnTabBar);
			Scts.NoOriginalFocusRectangle = BitVectorArray.CreateSection(1, Scts.IncrementalSearchOnMenuDisabled);
			Scts.SelectedColumnUseAccentColor = BitVectorArray.CreateSection(1, Scts.NoOriginalFocusRectangle);
			Scts.HowToCaptureVirtualDesktop = BitVectorArray.CreateSection(4, Scts.SelectedColumnUseAccentColor);
			Scts.ExtraViewNotFilterButSearch = BitVectorArray.CreateSection(1, Scts.HowToCaptureVirtualDesktop);
			Scts.PreviewSoftwareRenderingH264OnSubMonitor = BitVectorArray.CreateSection(1, Scts.ExtraViewNotFilterButSearch);
			Scts.RemoveOtherProcessLayer = BitVectorArray.CreateSection(1, Scts.PreviewSoftwareRenderingH264OnSubMonitor);
			Scts.PlaySoundOnShellOpComplete = BitVectorArray.CreateSection(1, Scts.RemoveOtherProcessLayer);
			Scts.ViewXBtnNoNavInAllViewShft = BitVectorArray.CreateSection(1, Scts.PlaySoundOnShellOpComplete);
			Scts.IconEnlargeDotByDot = BitVectorArray.CreateSection(1, Scts.ViewXBtnNoNavInAllViewShft);
			Scts.ExtraViewTreeVisible2nd = BitVectorArray.CreateSection(1, Scts.IconEnlargeDotByDot);
			Scts.ExtraViewTreeVisible3rd = BitVectorArray.CreateSection(1, Scts.ExtraViewTreeVisible2nd);
			Scts.MonotoneBuiltinButtonBmp = BitVectorArray.CreateSection(1, Scts.ExtraViewTreeVisible3rd);
			Scts.CheckHashOnFileOperation = BitVectorArray.CreateSection(1, Scts.MonotoneBuiltinButtonBmp);
			Scts.AllowThirdPartyPlugin = BitVectorArray.CreateSection(1, Scts.CheckHashOnFileOperation);
		}

		public static void Initialize(bool fRecreateInstance = false)
		{
			try
			{
				if (fRecreateInstance || Config.instance == null)
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
					{
						byte[] inputValues = null;
						if (registryKey != null)
						{
							inputValues = (registryKey.GetValue("Config") as byte[]);
						}
						Config.instance = new Config(RegistryUtil.ByteToInt32(Config.EnsureArrayLength<byte>(inputValues, Config.Default.Value, false)));
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "Config.Initialize( bool )");
			}
		}

		public static void InitializeUserInstallation()
		{
			if (Config.UserFirstLoad)
			{
				try
				{
					Config.Set(Scts.PlusButtonOnTabBar, true);
					Config.Set(Scts.ExtraViewNotFilterButSearch, true);
					if (QEnvironment.LaterThan7)
					{
						Config.Set(Scts.ExtraViewNoDetailsPane2nd, true);
						Config.Set(Scts.ExtraViewNoDetailsPane3rd, true);
					}
					switch (QEnvironment.OS)
					{
					case OperatingSystem.Windows7:
						Config.Set(Scts.MenuRenderer, 0);
						break;
					case OperatingSystem.Windows8:
						Config.Set(Scts.MenuRenderer, 3);
						break;
					case OperatingSystem.Windows10:
						Config.Set(Scts.MenuRendererEx, 1);
						break;
					case OperatingSystem.Windows11:
						Config.Set(Scts.MenuRendererEx, 2);
						break;
					}
					Config.Save();
				}
				catch (Exception ex)
				{
					DebugUtil.AppendToCriticalExceptionLog(ex, null);
				}
			}
		}

		public static void Save(RegistryKey rkUser)
		{
			if (rkUser != null)
			{
				rkUser.SetValue("Config", RegistryUtil.Int32ToByte(Config.instance.bitVectorArray.Data));
			}
		}

		public static void Save()
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
				{
					Config.Save(registryKey);
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public static void Sync()
		{
			Config.Save();
			InstanceManager.SyncProcesses(32768, IntPtr.Zero, IntPtr.Zero, true);
		}

		public static void ClearNoDialogFlags()
		{
			Config.Set(Scts.NoDialogForUnknownGroup, false);
			Config.Set(Scts.NoDialogForInvalidGroupMember, false);
			Config.Set(Scts.NoDialogForEmptyGroup, false);
			Config.Set(Scts.NoDialogForEmptyGroupFile, false);
			Config.Set(Scts.NoDialogForPluginException, false);
			Config.Set(Scts.NoDialogForRemoveGroupItem, false);
			Config.Set(Scts.NoDialogForRemoveItemFromVBar, false);
			Config.Set(Scts.NODialogForRemoveAppItem, false);
			Config.Set(Scts.NoDialogForRemoveGroupSubItem, false);
			Config.Set(Scts.NoDialogForCommandButtonDelete, false);
			Config.Set(Scts.NoDialogForCommandButtonCreationTime, false);
			Config.Set(Scts.NoDialogForCommandButtonAddMany, false);
			Config.Save();
		}

		public static bool AnyDialogSuppressed
		{
			get
			{
				return Config.Bool(Scts.NoDialogForUnknownGroup) || Config.Bool(Scts.NoDialogForInvalidGroupMember) || Config.Bool(Scts.NoDialogForEmptyGroup) || Config.Bool(Scts.NoDialogForEmptyGroupFile) || Config.Bool(Scts.NoDialogForPluginException) || Config.Bool(Scts.NoDialogForRemoveGroupItem) || Config.Bool(Scts.NoDialogForRemoveItemFromVBar) || Config.Bool(Scts.NODialogForRemoveAppItem) || Config.Bool(Scts.NoDialogForRemoveGroupSubItem) || Config.Bool(Scts.NoDialogForCommandButtonDelete) || Config.Bool(Scts.NoDialogForCommandButtonCreationTime) || Config.Bool(Scts.NoDialogForCommandButtonAddMany);
			}
		}

		public static int[] LoadValue(int[] value)
		{
			if (Config.instance != null)
			{
				int[] data = Config.instance.bitVectorArray.Data;
				if (data != null)
				{
					if (value == null)
					{
						return data;
					}
					if (data.Length == value.Length)
					{
						Config.instance = new Config(value);
						return data;
					}
				}
			}
			return null;
		}

		public static int Get(BitVectorArray.Section section)
		{
			return Config.instance.bitVectorArray[section];
		}

		public static bool Bool(BitVectorArray.Section section)
		{
			return Config.instance.bitVectorArray.GetBoolean(section);
		}

		public static int GetComboBoxIndex(BitVectorArray.Section section)
		{
			int num = Config.instance.bitVectorArray[section];
			if (num == (int)section.Mask)
			{
				return section.MaxValue;
			}
			return num;
		}

		public static bool Positive(BitVectorArray.Section section)
		{
			return Config.Get(section) != (int)section.Mask;
		}

		public static void Set(BitVectorArray.Section section, int value)
		{
			Config.instance.bitVectorArray[section] = value;
		}

		public static void Set(BitVectorArray.Section section, bool value)
		{
			Config.instance.bitVectorArray[section] = (value ? 1 : 0);
		}

		public static void SetComboBoxIndex(BitVectorArray.Section section, int value)
		{
			if (value == section.MaxValue)
			{
				Config.instance.bitVectorArray[section] = (int)section.Mask;
				return;
			}
			Config.instance.bitVectorArray[section] = value;
		}

		public static void OnKeyboardShortcutOverwritten(KeyboardShortcutItem ksi)
		{
			Config.ShortcutKeys[ksi.Index] = 0;
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
			{
				registryKey.SetValue("KeyboardShortcuts", RegistryUtil.Int32ToByte(Config.ShortcutKeys));
			}
		}

		public static int EnsureRange(int value, int max, int min)
		{
			int num = Math.Max(max, min);
			int num2 = Math.Min(max, min);
			if (value < num2)
			{
				value = num2;
			}
			else if (value > num)
			{
				value = num;
			}
			return value;
		}

		public static float EnsureRange(float value, float max, float min)
		{
			float num = Math.Max(max, min);
			float num2 = Math.Min(max, min);
			if (value < num2)
			{
				value = num2;
			}
			else if (value > num)
			{
				value = num;
			}
			return value;
		}

		public static double EnsureRange(double value, double max, double min)
		{
			double num = Math.Max(max, min);
			double num2 = Math.Min(max, min);
			if (value < num2)
			{
				value = num2;
			}
			else if (value > num)
			{
				value = num;
			}
			return value;
		}

		public static T[] EnsureArrayLength<T>(T[] inputValues, T[] defaultValues, bool fClone)
		{
			if (inputValues != null && inputValues.Length != 0)
			{
				int num = defaultValues.Length;
				int num2 = inputValues.Length;
				T[] array = new T[num];
				for (int i = 0; i < num; i++)
				{
					if (i < num2)
					{
						array[i] = inputValues[i];
					}
					else
					{
						array[i] = defaultValues[i];
					}
				}
				return array;
			}
			if (!fClone)
			{
				return defaultValues;
			}
			return (T[])defaultValues.Clone();
		}

		public static void EnsureLargeSmall(ref int larger, ref int smaller)
		{
			if (larger < smaller)
			{
				int num = larger;
				larger = smaller;
				smaller = num;
			}
		}

		public static bool TryParse(string s, int defVal, out int i)
		{
			bool flag = int.TryParse(s, out i);
			if (!flag)
			{
				i = defVal;
			}
			return flag;
		}

		[Conditional("DEBUG")]
		public static void ShowCurrentValues()
		{
			string text = "";
			foreach (byte b in RegistryUtil.Int32ToByte(Config.instance.bitVectorArray.Data))
			{
				text = text + "0x" + b.ToString("X2") + ", ";
			}
			MessageBox.Show(text);
		}

		[Conditional("DEBUG")]
		public static void ShowCurrentDefaultValues()
		{
			int[] value = Config.LoadValue(RegistryUtil.ByteToInt32(Config.Default._Value));
			Config.ClearNoDialogFlags();
			Config.Set(Scts.RestoreTabs, false);
			Config.Set(Scts.CommandBar_VerticalOnceEnabled, false);
			Config.Set(Scts.CommandBar_VerticalEnabled, false);
			Config.Set(Scts.CommandBar_TextImageRelationVert, 0);
			Config.Set(Scts.TabTextShadow, false);
			Config.Set(Scts.BottomTabBarEnabled, false);
			Config.Set(Scts.ExtraViewBarEnabled2nd, false);
			Config.Set(Scts.ExtraViewBarEnabled3rd, false);
			Config.Set(Scts.ExtraViewVisibleMode2nd, 0);
			Config.Set(Scts.ExtraViewVisibleMode3rd, 0);
			Config.Set(Scts.FocusViewOnControlPanel, false);
			Config.Set(Scts.ViewNoFullRowSelect, true);
			Config.Set(Scts.AlwaysColumnHeader, true);
			Config.Set(Scts.ViewWatermarking, true);
			Config.Set(Scts.ViewExtClrIgnoreRename, true);
			Config.Set(Scts.ViewDisableExtendedColor, false);
			Config.Set(Scts.TabClickedWithCtrlKey, 2);
			Config.Set(Scts.TabClickedWithShftKey, 15);
			Config.Set(Scts.TabClickedWithAltKey, 15);
			Config.Set(Scts.TabDoubleClicked, 1);
			Config.Set(Scts.TabMiddleClicked, 0);
			Config.Set(Scts.TabBarMiddleClickedWithCtrlKey, 15);
			Config.Set(Scts.TabBarMiddleClickedWithShftKey, 15);
			Config.Set(Scts.TabBarMiddleClickedWithAltKey, 15);
			Config.Set(Scts.TreeItemClicked, 0);
			Config.Set(Scts.TreeItemClickedCtrl, 1);
			Config.Set(Scts.TreeItemClickedShft, 2);
			Config.Set(Scts.TreeItemClickedAlt, 7);
			Config.Set(Scts.VersatileBarItemMiddleClick, 6);
			Config.Set(Scts.CloseTabOnSeparated, true);
			Config.Set(Scts.ViewSelClmnClrOverExtClrs, false);
			Config.Set(Scts.ViewSelClmnClrBlendExtClrs, true);
			Config.Set(Scts.CommandBar_EnableSubDirTip1st, false);
			Config.Set(Scts.CommandBar_EnableSubDirTip2nd, false);
			Config.Set(Scts.CommandBar_EnableSubDirTipVrt, false);
			Config.Set(Scts.TabFolderIconDriveLetter, false);
			MessageBox.Show(RegistryUtil.Int32ToByte(Config.instance.bitVectorArray.Data).ToHexString(true, false));
			Config.LoadValue(value);
		}

		[Conditional("DEBUG")]
		public static void ShowCurrentKeyboardShortcuts()
		{
			string text = "";
			int num = 0;
			foreach (int num2 in Config.ShortcutKeys)
			{
				text = text + "0x" + num2.ToString("X6") + ",";
				if (++num == 10)
				{
					text += "\n";
					num = 0;
				}
				else
				{
					text += " ";
				}
			}
			MessageBox.Show(text);
		}

		public static float StringToSingle(string str, float defaultValue)
		{
			float result;
			if (float.TryParse(str, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out result))
			{
				return result;
			}
			return defaultValue;
		}

		public static string SingleToStrng(float f)
		{
			return f.ToString(NumberFormatInfo.InvariantInfo);
		}

		public static void Serialize(string path, ConfigExportParts options)
		{
			try
			{
				if (options != ConfigExportParts.None)
				{
					using (FileStream fileStream = new FileStream(path, FileMode.Create))
					{
						XElement xelement = new XElement("QTTabBar");
						xelement.Add(new XElement("SerializedOptions", options));
						if (options.HasFlag(ConfigExportParts.Config))
						{
							try
							{
								XElement xelement2 = new XElement("Config");
								xelement2.Add(new XElement("Config", PersistenceWriter.ByteArrayToString(RegistryUtil.Int32ToByte(Config.instance.bitVectorArray.Data))));
								Config.SavePersistentValues(new PersistenceWriter(xelement2));
								xelement.Add(xelement2);
							}
							catch (Exception ex)
							{
								ErrorDialog.Show(ErrorKind.ConfigSerialization, ex);
							}
							try
							{
								Config.serializeFolderViewColors(xelement);
							}
							catch (Exception ex2)
							{
								ErrorDialog.Show(ErrorKind.ConfigSerialization, ex2);
							}
						}
						if (options.HasFlag(ConfigExportParts.Group))
						{
							try
							{
								Config.serializeGroups(xelement);
							}
							catch (Exception ex3)
							{
								ErrorDialog.Show(ErrorKind.ConfigSerialization, ex3);
							}
						}
						if (options.HasFlag(ConfigExportParts.AppLauncher))
						{
							try
							{
								Config.serializeAppLaunchers(xelement);
							}
							catch (Exception ex4)
							{
								ErrorDialog.Show(ErrorKind.ConfigSerialization, ex4);
							}
						}
						if (options.HasFlag(ConfigExportParts.Plugins))
						{
							try
							{
								Config.serializePlugins(xelement);
							}
							catch (Exception ex5)
							{
								ErrorDialog.Show(ErrorKind.ConfigSerialization, ex5);
							}
						}
						if (options.HasFlag(ConfigExportParts.CommandBar))
						{
							try
							{
								Config.serializeCommandBar(xelement);
							}
							catch (Exception ex6)
							{
								ErrorDialog.Show(ErrorKind.ConfigSerialization, ex6);
							}
						}
						if (options.HasFlag(ConfigExportParts.Events))
						{
							try
							{
								Config.serializeEvents(xelement);
							}
							catch (Exception ex7)
							{
								ErrorDialog.Show(ErrorKind.ConfigSerialization, ex7);
							}
						}
						xelement.Save(fileStream);
					}
				}
			}
			catch (Exception ex8)
			{
				ErrorDialog.Show(ErrorKind.ConfigSerialization, ex8);
			}
		}

		public static bool Deserialize(string path, ConfigExportParts options)
		{
			Config.lstKeyShortcuts = new List<int>();
			try
			{
				using (FileStream fileStream = new FileStream(path, FileMode.Open))
				{
					XElement xelement = XElement.Load(fileStream);
					XElement xelement2 = xelement.Element("SerializedOptions");
					ConfigExportParts configExportParts;
					if (xelement2 != null && Enum.TryParse<ConfigExportParts>(xelement2.Value, out configExportParts))
					{
						options &= configExportParts;
					}
					if (options.HasFlag(ConfigExportParts.Config))
					{
						try
						{
							Config.deserializeConfig(xelement);
						}
						catch (Exception ex)
						{
							ErrorDialog.Show(ErrorKind.ConfigDeserializationConfig, ex);
						}
						try
						{
							Config.deserializeFolderViewColors(xelement);
						}
						catch (Exception ex2)
						{
							ErrorDialog.Show(ErrorKind.ConfigDeserializationViewColor, ex2);
						}
					}
					if (options.HasFlag(ConfigExportParts.Group))
					{
						try
						{
							Config.deserializeGroups(xelement);
						}
						catch (Exception ex3)
						{
							ErrorDialog.Show(ErrorKind.ConfigDeserializationGroup, ex3);
						}
					}
					if (options.HasFlag(ConfigExportParts.AppLauncher))
					{
						try
						{
							Config.deserializeAppLaunchers(xelement);
						}
						catch (Exception ex4)
						{
							ErrorDialog.Show(ErrorKind.ConfigDeserializationAppLauncher, ex4);
						}
					}
					if (options.HasFlag(ConfigExportParts.Plugins))
					{
						try
						{
							Config.deserializePlugins(xelement);
						}
						catch (Exception ex5)
						{
							ErrorDialog.Show(ErrorKind.ConfigDeserializationPlugin, ex5);
						}
					}
					bool flag = false;
					if (options.HasFlag(ConfigExportParts.CommandBar))
					{
						try
						{
							flag |= Config.deserializeCommandBar(xelement, ConfigExportParts.CommandBar);
						}
						catch (Exception ex6)
						{
							ErrorDialog.Show(ErrorKind.ConfigDeserializationCommandBar, ex6);
						}
					}
					ConfigExportParts configExportParts2 = options & (ConfigExportParts.ButtonBar | ConfigExportParts.VersatileBar);
					if (configExportParts2 != ConfigExportParts.None)
					{
						try
						{
							flag |= Config.deserializeCommandBar(xelement, configExportParts2);
						}
						catch (Exception ex7)
						{
							ErrorDialog.Show(ErrorKind.ConfigDeserializationCommandBar, ex7);
						}
					}
					if (flag)
					{
						QCommandBar.RefreshAll();
					}
					if (options.HasFlag(ConfigExportParts.Events))
					{
						try
						{
							Config.deserializeUserEvents(xelement);
						}
						catch (Exception ex8)
						{
							ErrorDialog.Show(ErrorKind.ConfigDeserializationEvent, ex8);
						}
					}
				}
				return options > ConfigExportParts.None;
			}
			catch (Exception ex9)
			{
				ErrorDialog.Show(ErrorKind.ConfigDeserialization, ex9);
			}
			return false;
		}

		static void serializeFolderViewColors(XElement root)
		{
			XElement xelement = new XElement("FolderViewColors");
			foreach (FolderViewItemColor folderViewItemColor in ViewColorManager.Items)
			{
				XElement xelement2 = new XElement("Item");
				xelement2.Add(new XAttribute("Target", folderViewItemColor.Value ?? string.Empty));
				xelement2.Add(new XAttribute("ColorFore", folderViewItemColor.RawForeColor.ToString()));
				xelement2.Add(new XAttribute("ColorBack", folderViewItemColor.RawBackColor.ToString()));
				xelement2.Add(new XAttribute("Conditions", ((int)folderViewItemColor.Conditions).ToString()));
				xelement2.Add(new XAttribute("EnabledConditions", ((int)folderViewItemColor.Enableds).ToString()));
				xelement.Add(xelement2);
			}
			root.Add(xelement);
		}

		static void serializeGroups(XElement root)
		{
			XElement xelement = new XElement("Groups");
			foreach (GroupItemInfo groupItemInfo in GroupManager.Items)
			{
				if (groupItemInfo.Items.Count > 0)
				{
					XElement xelement2 = new XElement("Group", new XAttribute("Name", groupItemInfo.Name));
					if (groupItemInfo.KeyboardShortcut != 0)
					{
						xelement2.SetAttributeValue("KeyboardShortcut", groupItemInfo.KeyboardShortcut);
					}
					if (groupItemInfo.IsStartUp)
					{
						xelement2.SetAttributeValue("StartUp", true);
					}
					if (!string.IsNullOrEmpty(groupItemInfo.IconResource))
					{
						xelement2.SetAttributeValue("IconResource", groupItemInfo.IconResource);
					}
					if (groupItemInfo.Color != -1)
					{
						xelement2.SetAttributeValue("Color", groupItemInfo.Color);
					}
					for (int i = 0; i < groupItemInfo.Items.Count; i++)
					{
						XElement xelement3 = new XElement("Item", new object[]
						{
							new XAttribute("Type", "IDL"),
							PersistenceWriter.ByteArrayToString(groupItemInfo.Items[i])
						});
						if (groupItemInfo.ItemIsLocked(i))
						{
							xelement3.SetAttributeValue("Locked", "True");
						}
						xelement2.Add(xelement3);
					}
					if (xelement2.HasElements)
					{
						xelement.Add(xelement2);
					}
				}
				else
				{
					xelement.Add(new XElement("Separator"));
				}
			}
			root.Add(xelement);
		}

		static void serializeAppLaunchers(XElement root)
		{
			XElement xelement = new XElement("ApplicationLaunchers");
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar\\AppLauncher"))
			{
				Config.createAppLauncherElementTree(registryKey, xelement);
			}
			root.Add(xelement);
		}

		static void createAppLauncherElementTree(RegistryKey rk, XElement element)
		{
			foreach (string text in rk.GetValueNames())
			{
				if (RegistryValueKind.MultiString == rk.GetValueKind(text))
				{
					string[] array = rk.GetValue(text) as string[];
					if (array != null && array.Length != 0 && !string.IsNullOrEmpty(array[0]))
					{
						XElement xelement = new XElement("Item", new XAttribute("Name", text));
						xelement.Add(new XElement("Path", array[0]));
						if (array.Length > 1 && !string.IsNullOrEmpty(array[1]))
						{
							xelement.Add(new XElement("Args", array[1]));
						}
						if (array.Length > 2 && !string.IsNullOrEmpty(array[2]))
						{
							xelement.Add(new XElement("WorkDir", array[2]));
						}
						int num;
						if (array.Length > 3 && !string.IsNullOrEmpty(array[3]) && int.TryParse(array[3], out num) && num != 0)
						{
							xelement.Add(new XElement("KeyboardShortcut", num));
						}
						if (array.Length > 4 && !string.IsNullOrEmpty(array[4]))
						{
							xelement.Add(new XElement("IconResource", array[4]));
						}
						element.Add(xelement);
					}
					else
					{
						element.Add(new XElement("Separator"));
					}
				}
				else
				{
					using (RegistryKey registryKey = rk.OpenSubKey(text))
					{
						if (registryKey != null && registryKey.GetValueNames().Length != 0)
						{
							XElement xelement2 = new XElement("Folder", new XAttribute("Name", text));
							if (rk.GetValueKind(text) == RegistryValueKind.String)
							{
								string text2 = rk.GetValue(text) as string;
								if (!string.IsNullOrEmpty(text2))
								{
									xelement2.Add(new XElement("IconResource", text2));
								}
							}
							element.Add(xelement2);
							Config.createAppLauncherElementTree(registryKey, xelement2);
						}
					}
				}
			}
		}

		static void serializePlugins(XElement root)
		{
			XElement xelement = new XElement("Plugins");
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar\\Plugins"))
			{
				if (registryKey != null)
				{
					byte[] array = registryKey.GetValue("Enabled") as byte[];
					if (array != null)
					{
						xelement.Add(new XElement("Enabled", PersistenceWriter.ByteArrayToString(array)));
					}
					byte[] array2 = registryKey.GetValue("KeyboardShortcuts") as byte[];
					if (array2 != null)
					{
						xelement.Add(new XElement("KeyboardShortcuts", PersistenceWriter.ByteArrayToString(array2)));
					}
					using (RegistryKey registryKey2 = registryKey.OpenSubKey("Paths"))
					{
						if (registryKey2 != null)
						{
							foreach (string text in registryKey2.GetValueNames())
							{
								string text2 = registryKey2.GetValue(text) as string;
								if (!string.IsNullOrEmpty(text2))
								{
									xelement.Add(new XElement("Assembly", new object[]
									{
										new XAttribute("Name", text),
										text2
									}));
								}
							}
						}
					}
				}
			}
			root.Add(xelement);
		}

		static void serializeCommandBar(XElement root)
		{
			XElement xelement = new XElement("CommandBar");
			XElement xelement2 = new XElement("CommandBar1st", new XAttribute("IconSize", Config.CommandBarIconSize1st));
			foreach (CommandButtonInfo commandButtonInfo in CommandButtonManager.Items1st)
			{
				xelement2.Add(commandButtonInfo.SerializeToXElement());
			}
			xelement.Add(xelement2);
			XElement xelement3 = new XElement("CommandBar2nd", new XAttribute("IconSize", Config.CommandBarIconSize2nd));
			foreach (CommandButtonInfo commandButtonInfo2 in CommandButtonManager.Items2nd)
			{
				xelement3.Add(commandButtonInfo2.SerializeToXElement());
			}
			xelement.Add(xelement3);
			XElement xelement4 = new XElement("CommandBarVertical", new XAttribute("IconSize", Config.CommandBarIconSizeVrt));
			foreach (CommandButtonInfo commandButtonInfo3 in CommandButtonManager.VerticalItems)
			{
				xelement4.Add(commandButtonInfo3.SerializeToXElement());
			}
			xelement.Add(xelement4);
			XElement xelement5 = new XElement("Pool");
			foreach (CommandButtonInfo commandButtonInfo4 in CommandButtonManager.PooledItems)
			{
				xelement5.Add(commandButtonInfo4.SerializeToXElement());
			}
			xelement.Add(xelement5);
			root.Add(xelement);
		}

		static void serializeEvents(XElement root)
		{
			XElement xelement = new XElement("Events");
			XElement xelement2 = new XElement("Interactive");
			for (int i = 0; i < UserEvents.EventNames.Length; i++)
			{
				xelement.Add(new XElement(UserEvents.EventNames[i], UserEvents.EventValues[i]));
			}
			for (int j = 0; j < UserEvents.InteractiveEventNames.Length; j++)
			{
				xelement2.Add(new XElement(UserEvents.InteractiveEventNames[j], PersistenceWriter.ByteArrayToString(RegistryUtil.Int32ToByte(UserEvents.InteractiveEventValues[j]))));
			}
			xelement2.Add(new XElement("IncludeSelectionMiddleClick", PersistenceWriter.ByteArrayToString(RegistryUtil.BooleanToByte(UserEvents.IncludeSelectionMiddleClick))));
			xelement.Add(xelement2);
			root.Add(xelement);
		}

		static void deserializeConfig(XElement root)
		{
			XElement xelement = root.Element("Config");
			if (xelement != null)
			{
				using (RegistryKey registryKey = RegistryUtil.CreateUserRoot(null))
				{
					string text = (string)xelement.Element("Config");
					if (text != null)
					{
						registryKey.SetValue("Config", Config.EnsureArrayLength<byte>(PersistenceReader.ParseByteArray(text), Config.Default.Value, false));
						Config.Initialize(true);
					}
					Config.LoadPersistentValues(new PersistenceReader(xelement));
					Config.CheckPersistentValues();
					Config.SavePersistentValues(new PersistenceWriter(registryKey));
				}
			}
		}

		static void deserializeFolderViewColors(XElement root)
		{
			XElement xelement = root.Element("FolderViewColors");
			if (xelement != null)
			{
				using (RegistryKey registryKey = RegistryUtil.CreateUserRoot(null))
				{
					registryKey.DeleteSubKeyTree("FolderView\\Colors", false);
					using (RegistryKey registryKey2 = registryKey.CreateSubKey("FolderView\\Colors"))
					{
						int num = 1;
						foreach (XElement xelement2 in xelement.Elements("Item"))
						{
							string str = ((string)xelement2.Attribute("Target")) ?? string.Empty;
							string str2 = ((string)xelement2.Attribute("ColorFore")) ?? "-1";
							string str3 = ((string)xelement2.Attribute("ColorBack")) ?? "-1";
							string str4 = ((string)xelement2.Attribute("Conditions")) ?? "0";
							registryKey2.SetValueSafe(num++.ToString(), new string[]
							{
								PathString.LimitLength(str, 2560),
								PathString.LimitLength(str2, 30),
								PathString.LimitLength(str3, 30),
								PathString.LimitLength(str4, 30)
							});
						}
					}
				}
			}
		}

		static void deserializeGroups(XElement root)
		{
			XElement xelement = root.Element("Groups");
			if (xelement != null)
			{
				List<GroupItemInfo> list = new List<GroupItemInfo>();
				foreach (XElement xelement2 in xelement.Elements())
				{
					string localName = xelement2.Name.LocalName;
					if (!(localName == "Separator"))
					{
						if (localName == "Group")
						{
							string text = (string)xelement2.Attribute("Name");
							if (xelement2.HasElements && !string.IsNullOrEmpty(text))
							{
								GroupItemInfo groupItemInfo = new GroupItemInfo(PathString.LimitLength(text, 128));
								foreach (XElement xelement3 in xelement2.Elements("Item"))
								{
									string a = (string)xelement3.Attribute("Locked");
									byte[] array = PersistenceReader.ParseByteArray(xelement3.Value, 51200);
									if (!ShellMethods.IsIDLNullOrEmpty(array))
									{
										groupItemInfo.Add(array, a == "True");
									}
								}
								if (groupItemInfo.Items.Count > 0)
								{
									string text2 = (string)xelement2.Attribute("KeyboardShortcut");
									int num;
									if (text2 != null && int.TryParse(text2, out num) && Config.AssertKeyNotDuplicate(num))
									{
										groupItemInfo.KeyboardShortcut = num;
									}
									string text3 = (string)xelement2.Attribute("StartUp");
									bool flag;
									if (text3 != null && (bool.TryParse(text3, out flag) && flag))
									{
										groupItemInfo.IsStartUp = true;
									}
									string text4 = (string)xelement2.Attribute("IconResource");
									if (text4 != null)
									{
										groupItemInfo.IconResource = PathString.LimitLength(text4, 2560);
									}
									string text5 = (string)xelement2.Attribute("Color");
									int color;
									if (text5 != null && int.TryParse(text5, out color))
									{
										groupItemInfo.Color = color;
									}
								}
								list.Add(groupItemInfo);
							}
						}
					}
					else
					{
						list.Add(new GroupItemInfo("Separator"));
					}
				}
				GroupManager.Initialize(list, false);
			}
		}

		static void deserializeAppLaunchers(XElement root)
		{
			XElement xelement = root.Element("ApplicationLaunchers");
			if (xelement != null)
			{
				using (RegistryKey registryKey = RegistryUtil.CreateUserRoot(null))
				{
					registryKey.DeleteSubKeyTree("AppLauncher", false);
					using (RegistryKey registryKey2 = registryKey.CreateSubKey("AppLauncher"))
					{
						Config.createAppLauncherRegistryTree(registryKey2, xelement);
					}
				}
				LauncherManager.Initialize(true);
			}
		}

		static void createAppLauncherRegistryTree(RegistryKey rk, XElement elementRoot)
		{
			int num = 1;
			foreach (XElement xelement in elementRoot.Elements())
			{
				string text = (string)xelement.Attribute("Name");
				string localName = xelement.Name.LocalName;
				if (!(localName == "Item"))
				{
					if (!(localName == "Separator"))
					{
						if (localName == "Folder")
						{
							if (!string.IsNullOrEmpty(text))
							{
								string text2 = PathString.LimitLength(text, 128);
								string text3 = (string)xelement.Element("IconResource");
								if (!string.IsNullOrEmpty(text3))
								{
									rk.SetValue(text2, PathString.LimitLength(text3, 5120));
								}
								else
								{
									rk.SetValue(text2, new byte[0]);
								}
								using (RegistryKey registryKey = rk.CreateSubKey(text2))
								{
									Config.createAppLauncherRegistryTree(registryKey, xelement);
								}
							}
						}
					}
					else
					{
						rk.SetValue("Separator" + num++.ToString(), new string[]
						{
							string.Empty,
							string.Empty,
							string.Empty,
							string.Empty
						});
					}
				}
				else
				{
					string text4 = (string)xelement.Element("Path");
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text4))
					{
						string[] array = new string[]
						{
							PathString.LimitLength(text4, 2560),
							string.Empty,
							string.Empty,
							"0",
							string.Empty
						};
						string text5 = (string)xelement.Element("Args");
						string text6 = (string)xelement.Element("WorkDir");
						string text7 = (string)xelement.Element("KeyboardShortcut");
						string text8 = (string)xelement.Element("IconResource");
						if (text5 != null)
						{
							array[1] = PathString.LimitLength(text5, 2560);
						}
						if (text6 != null)
						{
							array[2] = PathString.LimitLength(text6, 2560);
						}
						int key;
						if (text7 != null && int.TryParse(text7, out key) && Config.AssertKeyNotDuplicate(key))
						{
							array[3] = key.ToString();
						}
						if (text8 != null)
						{
							array[4] = PathString.LimitLength(text8, 2560);
						}
						rk.SetValue(PathString.LimitLength(text, 128), array);
					}
				}
			}
		}

		static void deserializePlugins(XElement root)
		{
			XElement xelement = root.Element("Plugins");
			if (xelement != null)
			{
				string text = (string)xelement.Element("ButtonOrder");
				string text2 = (string)xelement.Element("Enabled");
				string text3 = (string)xelement.Element("KeyboardShortcuts");
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				List<string> list = new List<string>();
				foreach (XElement xelement2 in xelement.Elements("Assembly"))
				{
					if (!string.IsNullOrEmpty(xelement2.Value))
					{
						string text4 = (string)xelement2.Attribute("Name");
						if (!string.IsNullOrEmpty(text4) && text4.Length < 2560 && !list.Contains(xelement2.Value, StringComparer.CurrentCultureIgnoreCase))
						{
							dictionary[text4] = xelement2.Value;
							list.Add(xelement2.Value);
						}
					}
				}
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Plugins", true, true))
				{
					registryKey.DeleteAllValues();
					registryKey.DeleteSubKeyTree("Paths", false);
					if (text != null)
					{
						byte[] array = PersistenceReader.ParseByteArray(text, 51200);
						if (array != null)
						{
							registryKey.SetValue("ButtonOrder", array);
						}
					}
					registryKey.SetValue("Enabled", PersistenceReader.ParseByteArray(text2 ?? string.Empty, 51200) ?? new byte[0]);
					registryKey.SetValue("KeyboardShortcuts", Config.SanitizePluginKeys(PersistenceReader.ParseByteArray(text3 ?? string.Empty, 51200) ?? new byte[0]));
					using (RegistryKey registryKey2 = registryKey.CreateSubKey("Paths"))
					{
						foreach (string text5 in dictionary.Keys)
						{
							registryKey2.SetValue(text5, dictionary[text5]);
						}
					}
				}
				PluginManager.RefreshProcess(true);
			}
		}

		static byte[] SanitizePluginKeys(byte[] bytes)
		{
			if (bytes.Length != 0)
			{
				try
				{
					using (MemoryStream memoryStream = new MemoryStream(bytes))
					{
						PluginKey[] array = new BinaryFormatter().Deserialize(memoryStream) as PluginKey[];
						if (array != null)
						{
							foreach (PluginKey pluginKey in array)
							{
								for (int j = 0; j < pluginKey.Keys.Length; j++)
								{
									if (!Config.AssertKeyNotDuplicate(pluginKey.Keys[j]))
									{
										pluginKey.Keys[j] = 0;
									}
								}
							}
							using (MemoryStream memoryStream2 = new MemoryStream())
							{
								new BinaryFormatter().Serialize(memoryStream2, array);
								return memoryStream2.ToArray();
							}
						}
					}
				}
				catch
				{
				}
				return bytes;
			}
			return bytes;
		}

		static bool deserializeCommandBar(XElement root, ConfigExportParts optionCommandBar)
		{
			if (optionCommandBar == ConfigExportParts.CommandBar)
			{
				XElement xelement = root.Element("CommandBar");
				if (xelement == null)
				{
					return false;
				}
				using (RegistryKey registryKey = RegistryUtil.CreateUserRoot(null))
				{
					XElement xelement2 = xelement.Element("CommandBar1st");
					if (xelement2 != null)
					{
						Config.deserializeCommandBarCore(xelement2, registryKey, "Horizontal1st", "CommandBarIconSize1st");
					}
					XElement xelement3 = xelement.Element("CommandBar2nd");
					if (xelement3 != null)
					{
						Config.deserializeCommandBarCore(xelement3, registryKey, "Horizontal2nd", "CommandBarIconSize2nd");
					}
					XElement xelement4 = xelement.Element("CommandBarVertical");
					if (xelement4 != null)
					{
						Config.deserializeCommandBarCore(xelement4, registryKey, "Vertical", "CommandBarIconSizeVrt");
					}
					XElement xelement5 = xelement.Element("Pool");
					if (xelement5 != null)
					{
						Config.deserializeCommandBarCore(xelement5, registryKey, "Pool", null);
					}
					return true;
				}
			}
			bool result = false;
			if (optionCommandBar.HasFlag(ConfigExportParts.ButtonBar))
			{
				result = Config.deserializeOldButtonBar(root);
			}
			if (optionCommandBar.HasFlag(ConfigExportParts.VersatileBar))
			{
				XElement xelement6 = root.Element("VersatileBars");
				if (xelement6 != null)
				{
					XElement xelement7 = xelement6.Element("Horizontal");
					if (xelement7 != null)
					{
						string state = (string)xelement6.Element("StateHorizontal");
						using (RegistryKey registryKey2 = RegistryUtil.CreateUserRoot("Commands\\Horizontal2nd"))
						{
							Config.deserializeOldVersatileBar(xelement7, state, registryKey2);
						}
					}
					XElement xelement8 = xelement6.Element("Vertical");
					if (xelement8 != null)
					{
						string state2 = (string)xelement6.Element("StateVertical");
						using (RegistryKey registryKey3 = RegistryUtil.CreateUserRoot("Commands\\Vertical"))
						{
							Config.deserializeOldVersatileBar(xelement8, state2, registryKey3);
						}
					}
					result = true;
				}
			}
			return result;
		}

		static void deserializeCommandBarCore(XElement commandBar, RegistryKey rkUser, string subKeyName, string iconSizeValueName)
		{
			using (RegistryKey registryKey = rkUser.CreateSubKey("Commands\\" + subKeyName))
			{
				registryKey.DeleteAllSubKeyTrees();
				if (iconSizeValueName != null)
				{
					int value;
					if (!int.TryParse((string)commandBar.Attribute("IconSize"), out value))
					{
						value = 24;
					}
					rkUser.SetValue(iconSizeValueName, Config.EnsureRange(value, 256, 16));
				}
				int num = 1;
				foreach (XElement item in commandBar.Elements("CommandButton"))
				{
					new CommandButtonInfo(item, null, false).SerializeToRegistry(registryKey, num++);
				}
			}
		}

		static void deserializeOldVersatileBar(XElement versatileBar, string state, RegistryKey rkCommand2nd)
		{
			rkCommand2nd.DeleteAllSubKeyTrees();
			List<bool> list = new List<bool>();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (state != null)
			{
				byte[] array = PersistenceReader.ParseByteArray(state, 51200) ?? new byte[0];
				for (int i = 0; i < array.Length; i++)
				{
					for (int j = 0; j < 8; j++)
					{
						list.Add(CommandButtonManager.GetBool(array[i], j));
					}
				}
			}
			XElement xelement = versatileBar.Element("IconResource");
			if (xelement != null)
			{
				foreach (XElement xelement2 in xelement.Elements("Item"))
				{
					string text = (string)xelement2.Attribute("Name");
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(xelement2.Value))
					{
						dictionary[PathString.LimitLength(text, 2560)] = PathString.LimitLength(xelement2.Value, 5120);
					}
				}
			}
			int num = 0;
			int num2 = 1;
			foreach (XElement item in versatileBar.Elements("Item"))
			{
				CommandButtonInfo commandButtonInfo = Config.createCommandButtonInfoFromOldVersatileBarElement(item, list.Count > num && list[num], dictionary);
				if (commandButtonInfo != null)
				{
					commandButtonInfo.SerializeToRegistry(rkCommand2nd, num2++);
				}
				num++;
			}
		}

		static bool deserializeOldButtonBar(XElement root)
		{
			XElement xelement = root.Element("ButtonBar");
			if (xelement != null)
			{
				string text = (string)xelement.Element("ButtonOrder");
				string str = (string)xelement.Element("ItemStates");
				string value = (string)xelement.Element("ImagePath");
				string text2 = (string)xelement.Element("FilterBoxWidth");
				if (text != null)
				{
					int[] array = RegistryUtil.ByteToInt32(PersistenceReader.ParseByteArray(text));
					if (array != null && array.Length != 0)
					{
						using (RegistryKey registryKey = RegistryUtil.CreateUserRoot("Commands\\Horizontal1st"))
						{
							registryKey.DeleteAllSubKeyTrees();
							int[] source = RegistryUtil.ByteToInt32(PersistenceReader.ParseByteArray(str)) ?? new int[0];
							int num = 0;
							for (int i = 0; i < array.Length; i++)
							{
								int num2 = array[i];
								if (num2 == 65536)
								{
									if (PluginManager.ActivatedButtonsOrder.Count > num)
									{
										string pluginID = PluginManager.ActivatedButtonsOrder[num];
										PluginInformation pluginInformation;
										if (PluginManager.TryGetPluginInformation(pluginID, out pluginInformation))
										{
											new CommandButtonInfo
											{
												Type = CommandType.PlugIn,
												TextLabelEnabled = source.Contains(i),
												PluginID = pluginID
											}.SerializeToRegistry(registryKey, i + 1);
										}
									}
									num++;
								}
								else if (-1 < num2 && num2 <= 23)
								{
									CommandButtonInfo commandButtonInfo = new CommandButtonInfo();
									commandButtonInfo.Type = CommandType.BuiltIn;
									if (num2 > 0)
									{
										commandButtonInfo.DisplayText = StringResources.ButtonBar.Buttons[num2];
									}
									commandButtonInfo.CommandID = num2;
									commandButtonInfo.TextLabelEnabled = source.Contains(i);
									commandButtonInfo.SerializeToRegistry(registryKey, i + 1);
								}
							}
						}
					}
					using (RegistryKey registryKey2 = RegistryUtil.CreateUserRoot(null))
					{
						if (!string.IsNullOrEmpty(value))
						{
							registryKey2.SetValue("CommandBarImagePath", value);
						}
						int value2;
						if (text2 != null && int.TryParse(text2, out value2))
						{
							registryKey2.SetValue("SearchBoxWidth", Config.EnsureRange(value2, 1024, 32));
						}
					}
					Config.Set(Scts.CommandBar_TextImageRelation1st, 1);
					Config.Save();
					return true;
				}
			}
			return false;
		}

		static void deserializeUserEvents(XElement root)
		{
			XElement xelement = root.Element("Events");
			if (xelement != null)
			{
				List<int> list = new List<int>();
				int[][] newValues = null;
				bool[] includeSelMiddleClick = null;
				for (int i = 0; i < UserEvents.EventNames.Length; i++)
				{
					XElement xelement2 = xelement.Element(UserEvents.EventNames[i]);
					int item;
					if (xelement2 != null && int.TryParse(xelement2.Value, out item))
					{
						list.Add(item);
					}
					else
					{
						list.Add(0);
					}
				}
				XElement xelement3 = xelement.Element("Interactive");
				if (xelement3 != null)
				{
					List<int[]> list2 = new List<int[]>();
					int j = 0;
					while (j < UserEvents.InteractiveEventNames.Length)
					{
						XElement xelement4 = xelement3.Element(UserEvents.InteractiveEventNames[j]);
						if (xelement4 == null)
						{
							goto IL_D9;
						}
						int[] array = RegistryUtil.ByteToInt32(PersistenceReader.ParseByteArray(xelement4.Value));
						if (array == null || array.Length != 8)
						{
							goto IL_D9;
						}
						list2.Add(array);
						IL_E7:
						j++;
						continue;
						IL_D9:
						list2.Add(UserEvents.LoadDefaultInteractiveValueForSource((InteractiveEventSource)j));
						goto IL_E7;
					}
					newValues = list2.ToArray();
					XElement xelement5 = xelement3.Element("IncludeSelectionMiddleClick");
					if (xelement5 != null)
					{
						includeSelMiddleClick = RegistryUtil.ByteToBoolean(PersistenceReader.ParseByteArray(xelement5.Value), 8);
					}
				}
				UserEvents.RefreshValues(newValues, list.ToArray(), includeSelMiddleClick);
			}
		}

		static CommandButtonInfo createCommandButtonInfoFromOldVersatileBarElement(XElement item, bool fShowText, Dictionary<string, string> dicIconResource)
		{
			string text = (string)item.Attribute("Name");
			string text2 = (string)item.Attribute("Type");
			if (text2 != null && text != null)
			{
				if (!(text2 == "IDL"))
				{
					if (!(text2 == "AppLauncher"))
					{
						if (!(text2 == "Group"))
						{
							if (text2 == "Separator")
							{
								CommandButtonInfo commandButtonInfo = new CommandButtonInfo();
								commandButtonInfo.Type = CommandType.BuiltIn;
								commandButtonInfo.CommandID = 0;
								commandButtonInfo.DisplayText = StringResources.ButtonBar.Buttons[commandButtonInfo.CommandID];
								return commandButtonInfo;
							}
						}
						else if (!string.IsNullOrEmpty(item.Value))
						{
							CommandButtonInfo commandButtonInfo2 = new CommandButtonInfo();
							commandButtonInfo2.Type = CommandType.Group;
							commandButtonInfo2.GroupNames = item.Value.AsArray<string>();
							string iconResource;
							if (dicIconResource.TryGetValue(text, out iconResource))
							{
								commandButtonInfo2.IconResource = iconResource;
							}
							commandButtonInfo2.TextLabelEnabled = fShowText;
							return commandButtonInfo2;
						}
					}
					else
					{
						string text3 = (string)item.Element("Parent");
						string text4 = (string)item.Element("ValueName");
						if (text3 != null && !string.IsNullOrEmpty(text4))
						{
							string[] array = CommandButtonManager.parseOldVersatileBarAppLauncherItemValue(new string[]
							{
								text3,
								text4,
								string.Empty
							});
							if (array != null)
							{
								CommandButtonInfo commandButtonInfo3 = new CommandButtonInfo();
								commandButtonInfo3.Type = CommandType.File;
								commandButtonInfo3.DisplayText = text;
								commandButtonInfo3.Path = array[0];
								commandButtonInfo3.Arguments = new string[]
								{
									array[1],
									array[2]
								};
								string iconResource;
								if (dicIconResource.TryGetValue(text, out iconResource))
								{
									commandButtonInfo3.IconResource = iconResource;
								}
								commandButtonInfo3.TextLabelEnabled = fShowText;
								return commandButtonInfo3;
							}
						}
					}
				}
				else if (!string.IsNullOrEmpty(item.Value) && !string.IsNullOrEmpty(text))
				{
					byte[] array2 = PersistenceReader.ParseByteArray(item.Value);
					if (!ShellMethods.IsIDLNullOrEmpty(array2) && array2.Length < 51200)
					{
						CommandButtonInfo commandButtonInfo4 = new CommandButtonInfo();
						commandButtonInfo4.Type = CommandType.File;
						commandButtonInfo4.DisplayText = text;
						string iconResource;
						if (dicIconResource.TryGetValue(text, out iconResource))
						{
							commandButtonInfo4.IconResource = iconResource;
						}
						commandButtonInfo4.IDL = array2;
						commandButtonInfo4.TextLabelEnabled = fShowText;
						return commandButtonInfo4;
					}
				}
			}
			return null;
		}

		public static void SavePersistentValues(PersistenceWriter pw)
		{
			pw.Write("KeyboardShortcuts", RegistryUtil.Int32ToByte(Config.ShortcutKeys));
			pw.Write("LanguageFile", Config.Path_LanguageFile);
			pw.Write("RecentTabMax", RecentTabManager.MaxCapacity);
			pw.Write("RecentFileMax", RecentFileManager.MaxCapacity);
			pw.Write("RecentFileMax_Exe", RecentFileManager.ExeMaxCapacity);
			pw.Write("ToolbarBGImage", Config.Path_RebarImage);
			pw.Write("ResolverLongTimeout", Config.ResolverLongTimeout);
			if (string.IsNullOrEmpty(Config.TabFontName) || Config.TabFontSize == 0f)
			{
				pw.Write("TabFont", string.Empty);
				pw.Write("TabFontSize", string.Empty);
				pw.Write("TabFontStyle", 0);
			}
			else
			{
				pw.Write("TabFont", Config.TabFontName);
				pw.Write("TabFontSize", Config.TabFontSize.ToString());
				pw.Write("TabFontStyle", Config.TabFontStyle);
			}
			pw.Write("TabFontStyleActive", Config.TabFontStyleActive);
			pw.Write("TabImage", Config.Path_TabImage);
			pw.Write("TabCloseButtonImage", Config.Path_TabCloseButtonImage);
			pw.Write("TabLockImage", Config.Path_TabLockImage);
			pw.Write("TabImageSizingMargin", new byte[]
			{
				(byte)Config.TabImageSizingMargin.Left,
				(byte)Config.TabImageSizingMargin.Top,
				(byte)Config.TabImageSizingMargin.Right,
				(byte)Config.TabImageSizingMargin.Bottom
			});
			pw.Write("TabTextOffsets", (Config.TabTextOffset.X & 65535) | (Config.TabTextOffset.Y & 65535) << 16);
			pw.Write("TabCloseButtonOffsets", (Config.TabCloseButtonOffset.X & 65535) | (Config.TabCloseButtonOffset.Y & 65535) << 16);
			pw.Write("TabLockImageOffsets", (Config.TabLockButtonOffset.X & 65535) | (Config.TabLockButtonOffset.Y & 65535) << 16);
			pw.Write("TabIconOffsets", (Config.TabIconOffset.X & 65535) | (Config.TabIconOffset.Y & 65535) << 16);
			pw.Write("TabPadding", RegistryUtil.Int32ToByte(new int[]
			{
				Config.TabPadding.Left,
				Config.TabPadding.Top,
				Config.TabPadding.Right,
				Config.TabPadding.Bottom
			}));
			pw.Write("TabWidth", Config.TabWidth);
			pw.Write("TabHeight", Config.TabHeight);
			pw.Write("TabWidthMax", Config.MaxTabWidth);
			pw.Write("TabWidthMin", Config.MinTabWidth);
			pw.Write("DefaultTabLocation", Config.DefaultTabLocation);
			pw.Write("TabAnimationFactor", Config.TabAnimationFactor);
			pw.Write("ColorActive", Config.TabTextActiveColor.ToArgb());
			pw.Write("ColorInactive", Config.TabTextInactiveColor.ToArgb());
			pw.Write("ColorHighlightClassic", Config.TabHiliteColor.ToArgb());
			pw.Write("ColorShadowActive", Config.TabTextShadowActiveColor.ToArgb());
			pw.Write("ColorShadowInacitve", Config.TabTextShadowInactiveColor.ToArgb());
			pw.Write("ColorToolbarBackground", Config.RebarBackgroundColor.ToArgb());
			pw.Write("ColorVerticalBarBackground", Config.ExplorerBarVertBGColor.ToArgb());
			pw.Write("ColorHorizontalBarBackground", Config.ExplorerBarHrztBGColor.ToArgb());
			pw.Write("ColorNavigationPaneBackground", Config.FolderTreeBackColor.ToArgb());
			pw.Write("ColorNavigationPaneText", Config.FolderTreeForeColor.ToArgb());
			pw.Write("PreviewMaxWidth", Config.PreviewMaxWidth);
			pw.Write("PreviewMaxHeight", Config.PreviewMaxHeight);
			pw.Write("PreviewMovieMaxWidth", Config.PreviewMovieMaxWidth);
			pw.Write("PreviewMovieMaxHeight", Config.PreviewMovieMaxHeight);
			pw.Write("PreviewTextMaxWidth", Config.TextPreviewMaxWidth);
			pw.Write("PreviewTextMaxHeight", Config.TextPreviewMaxHeight);
			pw.Write("PreviewTextReadSizeKB", Config.TextPreviewReadFactor);
			pw.Write("PreviewMaxCacheSize", Config.PreviewCacheSize);
			if (string.IsNullOrEmpty(Config.PreviewFontName) || Config.PreviewFontSize == 0f)
			{
				pw.Write("PreviewFont", string.Empty);
				pw.Write("PreviewFontSize", string.Empty);
				pw.Write("PreviewFontStyle", 0);
			}
			else
			{
				pw.Write("PreviewFont", Config.PreviewFontName);
				pw.Write("PreviewFontSize", Config.PreviewFontSize.ToString());
				pw.Write("PreviewFontStyle", Config.PreviewFontStyle);
			}
			pw.Write("PreviewSoundVolume", Config.PreviewSoundVolume.ToString());
			pw.Write("PreviewDelayOnFolderView", Config.PreviewDelayOnView);
			pw.Write("PreviewDelayOnMenu", Config.PreviewDelayOnMenu);
			pw.Write("PreviewFullScreenMonitor", Config.PreviewFullScreenMonitorID ?? string.Empty);
			pw.Write("PreviewTextForeColor", Config.PreviewTextForeColor.ToArgb());
			pw.Write("PreviewTextBackColor", Config.PreviewTextBackColor.ToArgb());
			pw.Write("PreviewSlideShowInterval", Config.PreviewSlideShowInterval);
			pw.Write("PreviewOpacity", (int)Config.PreviewOpacity);
			Config.savePreviewExts(pw);
			pw.Write("MenuOpacity", (int)Config.MenuOpacity);
			pw.Write("SubFolderMenuOpacity", (int)Config.SubFolderMenuOpacity);
			pw.Write("MaxMenuChar", Config.MaxMenuChar);
			if (string.IsNullOrEmpty(Config.MenuFontName) || Config.MenuFontSize == 0f)
			{
				pw.Write("MenuFont", string.Empty);
				pw.Write("MenuFontSize", string.Empty);
				pw.Write("MenuFontStyle", 0);
			}
			else
			{
				pw.Write("MenuFont", Config.MenuFontName);
				pw.Write("MenuFontSize", Config.MenuFontSize.ToString());
				pw.Write("MenuFontStyle", Config.MenuFontStyle);
			}
			pw.Write("WavePath_Copy", FileOperationSound.CopySoundPath);
			pw.Write("WavePath_Cut", FileOperationSound.CutSoundPath);
			pw.Write("WavePath_Paste", FileOperationSound.PasteSoundPath);
			pw.Write("WavePath_Delete", FileOperationSound.DeleteSoundPath);
			pw.Write("WavePath_Finish", FileOperationSound.FinishSoundPath);
			pw.Write("DesktopToolImage", Config.Path_DesktopToolMenuImage);
			pw.Write("DesktopToolImageSizingMargin", new byte[]
			{
				(byte)Config.DesktopToolSizingMargin.Left,
				(byte)Config.DesktopToolSizingMargin.Top,
				(byte)Config.DesktopToolSizingMargin.Right,
				(byte)Config.DesktopToolSizingMargin.Bottom
			});
			pw.Write("DesktopToolMenuOpacity", (int)Config.DesktopMenuOpacity);
			pw.Write("HoverTabChangeDelay", Config.HoverTabChangeDelay);
			pw.Write("HoverMenuDelay", Config.HoverMenuDelay);
			pw.Write("AutoHideToolbarDelay", Config.AutoHideToolbarDelay);
			pw.Write("AutoShowToolbarDelay", Config.AutoShowToolbarDelay);
			pw.Write("ColumnWidthForList", Config.ViewColumnWidthList);
			pw.Write("ViewBorderColor", Config.ListViewBorderColor);
			pw.Write("ViewFocusedBorderColor", Config.ListViewFocusedBorderColor);
			pw.Write("TabSwitchItem", Config.TabSwitchItemCount);
			pw.Write("ExportDirectory", SettingSaver.DirectoryPath);
			pw.Write("ExportInterval", SettingSaver.IntervalDay);
			pw.Write("FileRenamerDepth", Config.FileRenameDepth);
			pw.Write("FileRenamerNumStart", Config.FileRenameStartNum);
			pw.Write("FileRenamerNumIncrement", Config.FileRenameIncrmnt);
			pw.Write("CompatibleViewBackgroundColor", Config.ListViewBackColor);
			pw.Write("CompatibleViewFocusedBackgroundColor", Config.ListViewFocusedBackColor);
			pw.Write("CompatibleViewSelctedColumnColor", Config.ListViewSortColumnUserColor);
			pw.Write("CompatibleViewSelctedColumnLuminosity", Config.SelectedColumnAccentColorLuminosity);
			pw.Write("CompatibleViewForeColor", Config.ListViewForeColor);
			pw.Write("CompatibleViewFocusedForeColor", Config.ListViewFocusedForeColor);
			pw.Write("CompatibleViewWatermarkGeneral", Config.Path_Watermark_General);
			pw.Write("CompatibleViewWatermarkDocument", Config.Path_Watermark_Document);
			pw.Write("CompatibleViewWatermarkPicture", Config.Path_Watermark_Picture);
			pw.Write("CompatibleViewWatermarkMusic", Config.Path_Watermark_Music);
			pw.Write("CompatibleViewWatermarkMovie", Config.Path_Watermark_Movie);
			pw.Write("CommandBarIconSize1st", Config.CommandBarIconSize1st);
			pw.Write("CommandBarIconSize2nd", Config.CommandBarIconSize2nd);
			pw.Write("CommandBarIconSizeVrt", Config.CommandBarIconSizeVrt);
			pw.Write("CommandBarImagePath", Config.Path_ButtonBarIamge ?? string.Empty);
			pw.Write("FilterBoxWidth2nd", Config.FilterBoxWidth2nd.ToString(null, CultureInfo.InvariantCulture));
			pw.Write("FilterBoxWidth3rd", Config.FilterBoxWidth3rd.ToString(null, CultureInfo.InvariantCulture));
			pw.Write("ScriptingOptions", Config.ScriptingOptions ?? new byte[16]);
			pw.Write("IncrementalSearchTimeout", Config.IncrementalSearchTimeout);
		}

		public static void LoadPersistentValues(PersistenceReader pr)
		{
			RecentTabManager.MaxCapacity = pr.Read("RecentTabMax", 32);
			RecentFileManager.MaxCapacity = pr.Read("RecentFileMax", 32);
			RecentFileManager.ExeMaxCapacity = pr.Read("RecentFileMax_Exe", 24);
			Config.Path_LanguageFile = pr.Read("LanguageFile", string.Empty);
			try
			{
				if (!File.Exists(Config.Path_LanguageFile))
				{
					Config.Path_LanguageFile = string.Empty;
				}
			}
			catch
			{
				Config.Path_LanguageFile = string.Empty;
			}
			Config.TabWidth = Config.EnsureRange(pr.Read("TabWidth", 80), 512, 16);
			Config.TabHeight = Config.EnsureRange(pr.Read("TabHeight", 29), 64, 10);
			Config.MaxTabWidth = Config.EnsureRange(pr.Read("TabWidthMax", 150), 512, 16);
			Config.MinTabWidth = Config.EnsureRange(pr.Read("TabWidthMin", 70), 512, 16);
			Config.EnsureLargeSmall(ref Config.MaxTabWidth, ref Config.MinTabWidth);
			int[] array = RegistryUtil.ByteToInt32(pr.Read("TabPadding", (byte[])null));
			if (array != null && array.Length == 4)
			{
				Config.TabPadding = new Padding(Config.EnsureRange(array[0], 512, 0), 0, Config.EnsureRange(array[2], 512, 0), 0);
			}
			Config.TabAnimationFactor = Config.EnsureRange(pr.Read("TabAnimationFactor", 0), 10, -10);
			Config.Path_TabImage = pr.Read("TabImage", string.Empty);
			Config.Path_TabCloseButtonImage = pr.Read("TabCloseButtonImage", string.Empty);
			Config.Path_TabLockImage = pr.Read("TabLockImage", string.Empty);
			Config.TabImageSizingMargin = RegistryUtil.ByteToPadding(pr.Read("TabImageSizingMargin", new byte[4]));
			try
			{
				if (!string.IsNullOrEmpty(Config.Path_TabImage) && !File.Exists(Config.Path_TabImage))
				{
					Config.Path_TabImage = string.Empty;
				}
			}
			catch
			{
				Config.Path_TabImage = string.Empty;
			}
			try
			{
				if (!string.IsNullOrEmpty(Config.Path_TabCloseButtonImage) && !File.Exists(Config.Path_TabCloseButtonImage))
				{
					Config.Path_TabCloseButtonImage = string.Empty;
				}
			}
			catch
			{
				Config.Path_TabCloseButtonImage = string.Empty;
			}
			try
			{
				if (!string.IsNullOrEmpty(Config.Path_TabLockImage) && !File.Exists(Config.Path_TabLockImage))
				{
					Config.Path_TabLockImage = string.Empty;
				}
			}
			catch
			{
				Config.Path_TabLockImage = string.Empty;
			}
			Config.TabTextOffset = MCR.GET_POINT_LPARAM(new IntPtr(pr.Read("TabTextOffsets", 0)));
			Config.TabTextOffset.X = Config.EnsureRange(Config.TabTextOffset.X, 64, -64);
			Config.TabTextOffset.Y = Config.EnsureRange(Config.TabTextOffset.Y, 64, -64);
			Config.TabCloseButtonOffset = MCR.GET_POINT_LPARAM(new IntPtr(pr.Read("TabCloseButtonOffsets", 0)));
			Config.TabCloseButtonOffset.X = Config.EnsureRange(Config.TabCloseButtonOffset.X, 64, -64);
			Config.TabCloseButtonOffset.Y = Config.EnsureRange(Config.TabCloseButtonOffset.Y, 64, -64);
			Config.TabLockButtonOffset = MCR.GET_POINT_LPARAM(new IntPtr(pr.Read("TabLockImageOffsets", 0)));
			Config.TabLockButtonOffset.X = Config.EnsureRange(Config.TabLockButtonOffset.X, 64, -64);
			Config.TabLockButtonOffset.Y = Config.EnsureRange(Config.TabLockButtonOffset.Y, 64, -64);
			Config.TabIconOffset = MCR.GET_POINT_LPARAM(new IntPtr(pr.Read("TabIconOffsets", 0)));
			Config.TabIconOffset.X = Config.EnsureRange(Config.TabIconOffset.X, 64, -64);
			Config.TabIconOffset.Y = Config.EnsureRange(Config.TabIconOffset.Y, 64, -64);
			Config.TabTextActiveColor = Color.FromArgb(pr.Read("ColorActive", -16777216));
			Config.TabTextInactiveColor = Color.FromArgb(pr.Read("ColorInactive", -16777216));
			Config.TabTextShadowActiveColor = Color.FromArgb(pr.Read("ColorShadowActive", -2829100));
			Config.TabTextShadowInactiveColor = Color.FromArgb(pr.Read("ColorShadowInacitve", -1));
			Config.TabHiliteColor = Color.FromArgb(pr.Read("ColorHighlightClassic", SystemColors.Highlight.ToArgb()));
			Config.RebarBackgroundColor = Color.FromArgb(pr.Read("ColorToolbarBackground", Config.Default.RebarBackgroundColor.ToArgb()));
			Config.ExplorerBarVertBGColor = Color.FromArgb(pr.Read("ColorVerticalBarBackground", Config.Default.ExplorerBarVertBGColor.ToArgb()));
			Config.ExplorerBarHrztBGColor = Color.FromArgb(pr.Read("ColorHorizontalBarBackground", Config.Default.ExplorerBarHrztBGColor.ToArgb()));
			Config.PreviewTextForeColor = Color.FromArgb(pr.Read("PreviewTextForeColor", Config.Default.PreviewTextForeColor.ToArgb()));
			Config.PreviewTextBackColor = Color.FromArgb(pr.Read("PreviewTextBackColor", Config.Default.PreviewTextBackColor.ToArgb()));
			Config.FolderTreeBackColor = Color.FromArgb(pr.Read("ColorNavigationPaneBackground", SystemColors.Window.ToArgb()));
			Config.FolderTreeForeColor = Color.FromArgb(pr.Read("ColorNavigationPaneText", SystemColors.WindowText.ToArgb()));
			Config.TabFontName = pr.Read("TabFont", (string)null);
			string text = pr.Read("TabFontSize", (string)null);
			Config.TabFontStyle = pr.Read("TabFontStyle", 0);
			Config.TabFontStyleActive = pr.Read("TabFontStyleActive", 0);
			if (string.IsNullOrWhiteSpace(text) || !float.TryParse(text, out Config.TabFontSize))
			{
				Config.TabFontSize = 9f;
			}
			Config.MenuFontName = pr.Read("MenuFont", (string)null);
			string text2 = pr.Read("MenuFontSize", (string)null);
			Config.MenuFontStyle = pr.Read("MenuFontStyle", 0);
			if (string.IsNullOrWhiteSpace(text2) || !float.TryParse(text2, out Config.MenuFontSize))
			{
				Config.MenuFontSize = 9f;
			}
			Config.HoverMenuDelay = Config.EnsureRange(pr.Read("HoverMenuDelay", 1200), 5000, 300);
			Config.HoverTabChangeDelay = Config.EnsureRange(pr.Read("HoverTabChangeDelay", 700), 5000, 300);
			Config.PreviewDelayOnView = Config.EnsureRange(pr.Read("PreviewDelayOnFolderView", Config.Default.PreviewDelayOnView), 5000, 0);
			Config.PreviewDelayOnMenu = Config.EnsureRange(pr.Read("PreviewDelayOnMenu", 0), 5000, 0);
			Config.ShortcutKeys = Config.EnsureArrayLength<int>(RegistryUtil.ByteToInt32(pr.Read("KeyboardShortcuts", (byte[])null)), Config.Default.ShortcutKeys, true);
			KeyboardShortcutManager.Clear(KeyboardShortcutType.Default);
			for (int i = 0; i < Config.ShortcutKeys.Length; i++)
			{
				if (Config.ShortcutKeys[i] != 0)
				{
					KeyboardShortcutManager.Register(new KeyboardShortcutItem(Config.ShortcutKeys[i], i), false);
				}
			}
			Config.Path_DesktopToolMenuImage = pr.Read("DesktopToolImage", string.Empty);
			Config.DesktopToolSizingMargin = RegistryUtil.ByteToPadding(pr.Read("DesktopToolImageSizingMargin", new byte[4]));
			Config.Path_RebarImage = pr.Read("ToolbarBGImage", string.Empty);
			if (!byte.TryParse(pr.Read("WindowAlpha", "255"), out Config.WindowAlpha))
			{
				Config.WindowAlpha = byte.MaxValue;
			}
			Config.MenuOpacity = (byte)Config.EnsureRange(pr.Read("MenuOpacity", 255), 255, 25);
			Config.SubFolderMenuOpacity = (byte)Config.EnsureRange(pr.Read("SubFolderMenuOpacity", 255), 255, 25);
			Config.PreviewOpacity = (byte)Config.EnsureRange(pr.Read("PreviewOpacity", 255), 255, 25);
			Config.HashWndOpacity = (byte)Config.EnsureRange(pr.Read("HashWindowOpacity", 255), 255, 25);
			Config.DesktopMenuOpacity = (byte)Config.EnsureRange(pr.Read("DesktopToolMenuOpacity", 255), 255, 25);
			Config.MaxMenuChar = Config.EnsureRange(pr.Read("MaxMenuChar", 40), 256, 16);
			Config.loadPreviewExts(pr);
			Config.PreviewMaxWidth = Config.EnsureRange(pr.Read("PreviewMaxWidth", 512), 1920, 128);
			Config.PreviewMaxHeight = Config.EnsureRange(pr.Read("PreviewMaxHeight", 256), 1200, 96);
			Config.PreviewMovieMaxWidth = Config.EnsureRange(pr.Read("PreviewMovieMaxWidth", 512), 1920, 128);
			Config.PreviewMovieMaxHeight = Config.EnsureRange(pr.Read("PreviewMovieMaxHeight", 256), 1200, 96);
			Config.TextPreviewMaxWidth = Config.EnsureRange(pr.Read("PreviewTextMaxWidth", 256), 1920, 0);
			Config.TextPreviewMaxHeight = Config.EnsureRange(pr.Read("PreviewTextMaxHeight", 256), 1200, 0);
			Config.TextPreviewReadFactor = Config.EnsureRange(pr.Read("PreviewTextReadSizeKB", 1), 16, 1);
			Config.PreviewCacheSize = Config.EnsureRange(pr.Read("PreviewMaxCacheSize", 256), 1024, 16);
			Config.PreviewSlideShowInterval = Config.EnsureRange(pr.Read("PreviewSlideShowInterval", 10000), 3600000, 1000);
			Config.PreviewFontName = pr.Read("PreviewFont", (string)null);
			string s = pr.Read("PreviewFontSize", (string)null);
			Config.PreviewFontStyle = pr.Read("PreviewFontStyle", 0);
			if (!float.TryParse(s, out Config.PreviewFontSize))
			{
				Config.PreviewFontSize = 9f;
			}
			if (double.TryParse(pr.Read("PreviewSoundVolume", (string)null), out Config.PreviewSoundVolume))
			{
				Config.PreviewSoundVolume = Config.EnsureRange(Config.PreviewSoundVolume, 1.0, 0.0);
			}
			else
			{
				Config.PreviewSoundVolume = 0.25;
			}
			Config.PreviewFullScreenMonitorID = pr.Read("PreviewFullScreenMonitor", (string)null);
			SettingSaver.IntervalDay = Config.EnsureRange(pr.Read("ExportInterval", 7), 365, 1);
			SettingSaver.DirectoryPath = pr.Read("ExportDirectory", string.Empty);
			byte[] array2 = pr.Read("DefaultTabLocation", (byte[])null);
			if (!ShellMethods.IsIDLNullOrEmpty(array2))
			{
				Config.DefaultTabLocation = array2;
			}
			FileOperationSound.Initialize(pr);
			Config.AutoHideToolbarDelay = Config.EnsureRange(pr.Read("AutoHideToolbarDelay", 2000), 30000, 100);
			Config.AutoShowToolbarDelay = Config.EnsureRange(pr.Read("AutoShowToolbarDelay", 500), 30000, 100);
			Config.ViewColumnWidthList = Config.EnsureRange(pr.Read("ColumnWidthForList", 300), 1024, 100);
			Config.TabSwitchItemCount = Config.EnsureRange(pr.Read("TabSwitchItem", 10), 32, 5);
			Config.ResolverLongTimeout = Config.EnsureRange(pr.Read("ResolverLongTimeout", 10000), 60000, 3000);
			Config.FileRenameDepth = Config.EnsureRange(pr.Read("FileRenamerDepth", 0), 64, 0);
			Config.FileRenameStartNum = Config.EnsureRange(pr.Read("FileRenamerNumStart", 1), 32767, -32768);
			Config.FileRenameIncrmnt = Config.EnsureRange(pr.Read("FileRenamerNumIncrement", 1), 127, -128);
			Config.SoundVolume = pr.Read("SoundVolume", -1);
			Config.ListViewBackColor = pr.Read("CompatibleViewBackgroundColor", -330255);
			Config.ListViewFocusedBackColor = pr.Read("CompatibleViewFocusedBackgroundColor", -16777216 | (QEnvironment.IsWindows7 ? 16579836 : 16777215));
			Config.ListViewForeColor = pr.Read("CompatibleViewForeColor", -9605779);
			Config.ListViewFocusedForeColor = pr.Read("CompatibleViewFocusedForeColor", -16777216 | ColorTranslator.ToWin32(SystemColors.WindowText));
			Config.ListViewSortColumnColor = (Config.ListViewSortColumnUserColor = pr.Read("CompatibleViewSelctedColumnColor", 16774117));
			Config.SelectedColumnAccentColorLuminosity = Config.EnsureRange(pr.Read("CompatibleViewSelctedColumnLuminosity", 95), 100, 0);
			Config.ListViewBorderColor = pr.Read("ViewBorderColor", 16777215);
			Config.ListViewFocusedBorderColor = pr.Read("ViewFocusedBorderColor", 13882323);
			Config.Path_Watermark_General = pr.Read("CompatibleViewWatermarkGeneral", (string)null);
			Config.Path_Watermark_Document = pr.Read("CompatibleViewWatermarkDocument", (string)null);
			Config.Path_Watermark_Picture = pr.Read("CompatibleViewWatermarkPicture", (string)null);
			Config.Path_Watermark_Music = pr.Read("CompatibleViewWatermarkMusic", (string)null);
			Config.Path_Watermark_Movie = pr.Read("CompatibleViewWatermarkMovie", (string)null);
			Config.CommandBarIconSize1st = Config.EnsureRange(pr.Read("CommandBarIconSize1st", Config.Default.CommandBarIconSizeHrz), 256, 16);
			Config.CommandBarIconSize2nd = Config.EnsureRange(pr.Read("CommandBarIconSize2nd", Config.Default.CommandBarIconSizeHrz), 256, 16);
			Config.CommandBarIconSizeVrt = Config.EnsureRange(pr.Read("CommandBarIconSizeVrt", 48), 256, 16);
			Config.Path_ButtonBarIamge = pr.Read("CommandBarImagePath", (string)null);
			string str = pr.Read("FilterBoxWidth2nd", string.Empty);
			string str2 = pr.Read("FilterBoxWidth3rd", string.Empty);
			Config.FilterBoxWidth2nd = Config.EnsureRange(Config.StringToSingle(str, Config.Default.FilterBoxWidth), 0.85f, 0.15f);
			Config.FilterBoxWidth3rd = Config.EnsureRange(Config.StringToSingle(str2, Config.Default.FilterBoxWidth), 0.85f, 0.15f);
			Config.ScriptingOptions = Config.EnsureArrayLength<byte>(pr.Read("ScriptingOptions", new byte[16]), new byte[16], false);
			Config.IncrementalSearchTimeout = Config.EnsureRange(pr.Read("IncrementalSearchTimeout", 2000), 40000, 1000);
		}

		static void savePreviewExts(PersistenceWriter pw)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			foreach (string str in Config.PreviewImageExtensions)
			{
				text = text + str + ";";
			}
			foreach (string str2 in Config.PreviewMovieExtensions)
			{
				text2 = text2 + str2 + ";";
			}
			foreach (string str3 in Config.PreviewTextExtensions)
			{
				text3 = text3 + str3 + ";";
			}
			pw.Write("PreviewImageExtensions", text);
			pw.Write("PreviewMovieExtensions", text2);
			pw.Write("PreviewTextExtensions", text3);
		}

		static void loadPreviewExts(PersistenceReader pr)
		{
			Config.PreviewTextExtensions.Clear();
			Config.PreviewImageExtensions.Clear();
			Config.PreviewMovieExtensions.Clear();
			char[] separator = new char[]
			{
				';'
			};
			string text = pr.Read("PreviewTextExtensions", (string)null);
			if (text == null)
			{
				Config.PreviewTextExtensions.AddRange(PreviewTip.MakeDefaultTxtExts());
			}
			else if (text.Length > 0)
			{
				foreach (string text2 in text.Split(separator))
				{
					if (text2.Length > 0)
					{
						string item = text2;
						if (!text2.StartsWith("."))
						{
							item = "." + text2;
						}
						Config.PreviewTextExtensions.Add(item);
					}
				}
			}
			string text3 = pr.Read("PreviewImageExtensions", (string)null);
			if (text3 == null)
			{
				Config.PreviewImageExtensions.AddRange(PreviewTip.MakeDefaultImgExts());
			}
			else if (text3.Length > 0)
			{
				foreach (string text4 in text3.Split(separator))
				{
					if (text4.Length > 0)
					{
						string item2 = text4;
						if (!text4.StartsWith("."))
						{
							item2 = "." + text4;
						}
						Config.PreviewImageExtensions.Add(item2);
					}
				}
			}
			string text5 = pr.Read("PreviewMovieExtensions", (string)null);
			if (text5 == null)
			{
				Config.PreviewMovieExtensions.AddRange(PreviewTip.MakeDefaultMovExts());
				return;
			}
			if (text5.Length > 0)
			{
				foreach (string text6 in text5.Split(separator))
				{
					if (text6.Length > 0)
					{
						string item3 = text6;
						if (!text6.StartsWith("."))
						{
							item3 = "." + text6;
						}
						Config.PreviewMovieExtensions.Add(item3);
					}
				}
			}
		}

		static void CheckPersistentValues()
		{
			for (int i = 0; i < Config.ShortcutKeys.Length; i++)
			{
				if (!Config.AssertKeyNotDuplicate(Config.ShortcutKeys[i]))
				{
					Config.ShortcutKeys[i] = 0;
				}
			}
		}

		static bool AssertKeyNotDuplicate(int key)
		{
			if (Config.lstKeyShortcuts == null)
			{
				Config.lstKeyShortcuts = new List<int>();
			}
			int item = key & -3145729;
			if (Config.lstKeyShortcuts.Contains(item))
			{
				return false;
			}
			Config.lstKeyShortcuts.Add(item);
			return true;
		}

		BitVectorArray bitVectorArray;

		static Config instance;

		public static int TabWidth;

		public static int TabHeight;

		public static int MaxTabWidth;

		public static int MinTabWidth;

		public static int PreviewMovieMaxWidth;

		public static int PreviewMovieMaxHeight;

		public static int PreviewMaxWidth;

		public static int PreviewMaxHeight;

		public static int TextPreviewMaxWidth;

		public static int TextPreviewMaxHeight;

		public static int TextPreviewReadFactor;

		public static int PreviewCacheSize;

		public static int SearchBoxWidth;

		public static int MaxMenuChar;

		public static int HoverMenuDelay;

		public static int HoverTabChangeDelay;

		public static int AutoHideToolbarDelay;

		public static int AutoShowToolbarDelay;

		public static int TabAnimationFactor;

		public static int ViewColumnWidthList;

		public static int PreviewDelayOnView;

		public static int PreviewDelayOnMenu;

		public static int PreviewSlideShowInterval;

		public static int TabSwitchItemCount;

		public static int CommandBarIconSize1st;

		public static int CommandBarIconSize2nd;

		public static int CommandBarIconSizeVrt;

		public static int TabFontStyle;

		public static int TabFontStyleActive;

		public static int PreviewFontStyle;

		public static int MenuFontStyle;

		public static int ResolverLongTimeout;

		public static int FileRenameDepth;

		public static int FileRenameStartNum;

		public static int FileRenameIncrmnt;

		public static int SoundVolume;

		public static int IncrementalSearchTimeout;

		public static int SelectedColumnAccentColorLuminosity;

		public static int ListViewBackColor;

		public static int ListViewFocusedBackColor;

		public static int ListViewForeColor;

		public static int ListViewFocusedForeColor;

		public static int ListViewSortColumnUserColor;

		public static int ListViewFocusedBorderColor;

		public static int ListViewBorderColor;

		public static Color TabTextActiveColor;

		public static Color TabTextInactiveColor;

		public static Color TabTextShadowActiveColor;

		public static Color TabTextShadowInactiveColor;

		public static Color TabHiliteColor;

		public static Color RebarBackgroundColor;

		public static Color ExplorerBarVertBGColor;

		public static Color ExplorerBarHrztBGColor;

		public static Color PreviewTextForeColor;

		public static Color PreviewTextBackColor;

		public static Color FolderTreeBackColor;

		public static Color FolderTreeForeColor;

		public static byte WindowAlpha = byte.MaxValue;

		public static byte MenuOpacity = byte.MaxValue;

		public static byte SubFolderMenuOpacity = byte.MaxValue;

		public static byte PreviewOpacity = byte.MaxValue;

		public static byte HashWndOpacity = byte.MaxValue;

		public static byte DesktopMenuOpacity = byte.MaxValue;

		public static string Path_ButtonBarIamge;

		public static string Path_TabImage;

		public static string Path_TabCloseButtonImage;

		public static string Path_TabLockImage;

		public static string Path_RebarImage;

		public static string Path_DesktopToolMenuImage;

		public static string Path_LanguageFile;

		public static string PreviewFontName;

		public static string TabFontName;

		public static string PreviewFullScreenMonitorID;

		public static string MenuFontName;

		public static string Path_Watermark_General;

		public static string Path_Watermark_Document;

		public static string Path_Watermark_Picture;

		public static string Path_Watermark_Music;

		public static string Path_Watermark_Movie;

		public static Padding TabImageSizingMargin;

		public static Padding DesktopToolSizingMargin;

		public static Padding TabBarPadding = new Padding(0, 2, 0, 0);

		public static Padding TabPadding;

		public static byte[] DefaultTabLocation = new byte[2];

		public static float TabFontSize;

		public static float PreviewFontSize;

		public static float MenuFontSize;

		public static double PreviewSoundVolume = 0.25;

		public static Point TabTextOffset;

		public static Point TabCloseButtonOffset;

		public static Point TabLockButtonOffset;

		public static Point TabIconOffset;

		public static UniqueList<string> PreviewTextExtensions = new UniqueList<string>(StringComparer.OrdinalIgnoreCase, 0);

		public static UniqueList<string> PreviewImageExtensions = new UniqueList<string>(StringComparer.OrdinalIgnoreCase, 0);

		public static UniqueList<string> PreviewMovieExtensions = new UniqueList<string>(StringComparer.OrdinalIgnoreCase, 0);

		public static int[] ShortcutKeys;

		public static float FilterBoxWidth2nd;

		public static float FilterBoxWidth3rd;

		public static byte[] ScriptingOptions;

		public static bool Installed;

		public static bool UserFirstLoad;

		static int userListViewSortColumnColor;

		static bool fListViewSortColumnColorUpdateRequired = true;

		static List<int> lstKeyShortcuts;

		public static class Default
		{
			public static byte[] Value
			{
				get
				{
					Config config = new Config(RegistryUtil.ByteToInt32(Config.Default._Value));
					switch (QEnvironment.OS)
					{
					case OperatingSystem.Windows7:
						config.bitVectorArray[Scts.MenuRenderer] = 0;
						config.bitVectorArray[Scts.MenuRendererEx] = 0;
						break;
					case OperatingSystem.Windows8:
						config.bitVectorArray[Scts.MenuRenderer] = 3;
						config.bitVectorArray[Scts.MenuRendererEx] = 0;
						break;
					case OperatingSystem.Windows10:
						config.bitVectorArray[Scts.MenuRenderer] = 0;
						config.bitVectorArray[Scts.MenuRendererEx] = 1;
						break;
					}
					return RegistryUtil.Int32ToByte(config.bitVectorArray.Data);
				}
			}

			public static int PreviewDelayOnView
			{
				get
				{
					return Math.Max(SystemInformation.MouseHoverTime - 100, 0);
				}
			}

			public static readonly byte[] _Value = new byte[]
			{
				25,
				104,
				136,
				15,
				32,
				37,
				17,
				120,
				29,
				86,
				219,
				31,
				122,
				112,
				195,
				200,
				19,
				236,
				59,
				34,
				32,
				62,
				0,
				0,
				31,
				16,
				byte.MaxValue,
				byte.MaxValue,
				byte.MaxValue,
				byte.MaxValue,
				241,
				byte.MaxValue,
				1,
				0,
				52,
				0,
				7,
				1,
				26,
				144,
				0,
				202,
				179,
				28,
				209,
				179,
				28,
				10,
				139,
				64,
				43,
				4,
				203,
				178,
				140,
				8,
				8,
				0,
				0,
				0,
				0,
				0,
				0,
				4,
				0,
				4,
				128,
				80,
				0,
				0,
				0,
				0,
				0,
				0,
				16,
				0,
				0,
				1,
				0,
				0
			};

			public const int TabWidth = 80;

			public const int TabHeight = 29;

			public const int TabWidthMax = 150;

			public const int TabWidthMin = 70;

			public const float TabFontSize = 9f;

			public const int RecentTab = 32;

			public const int RecentFile = 32;

			public const int RecentExe = 24;

			public const int HoverMenuDelay = 1200;

			public const int HoverTabChangeDelay = 700;

			public const int PreviewWidth = 512;

			public const int PreviewHeight = 256;

			public const int PreviewTextWidth = 256;

			public const int PreviewTextHeight = 256;

			public const int PreviewCacheSize = 256;

			public const float PreviewFontSize = 9f;

			public const double PreviewSoundVolume = 0.25;

			public const int PreviewSlideShowInterval = 10000;

			public const int TabTextActiveColor = -16777216;

			public const int TabTextInactiveColor = -16777216;

			public const int TabTextShadowActiveColor = -2829100;

			public const int TabTextShadowInactiveColor = -1;

			public const int MaxMenuChar = 40;

			public const int AutoHideToolbarDelay = 2000;

			public const int AutoShowToolbarDelay = 500;

			public const int ViewColumnWidthList = 300;

			public const int TabSwitchItemCount = 10;

			public const int ResolverLongTimeout = 10000;

			public const int ScriptTimeout = 10000;

			public const int IncrementalSearchTimeout = 2000;

			public static readonly Color RebarBackgroundColor = QEnvironment.LaterThan7 ? SystemColors.Window : SystemColors.Control;

			public static readonly Color ExplorerBarVertBGColor = QEnvironment.LaterThan7 ? SystemColors.Window : Color.FromArgb(241, 245, 251);

			public static readonly Color ExplorerBarHrztBGColor = QEnvironment.LaterThan7 ? SystemColors.Window : Color.FromArgb(241, 245, 251);

			public static readonly Color PreviewTextForeColor = Color.FromArgb(0, SystemColors.WindowText);

			public static readonly Color PreviewTextBackColor = Color.FromArgb(0, SystemColors.Window);

			public const int ListViewBackColor = 16446961;

			public const int ListViewFocusedBackColor7 = 16579836;

			public const int ListViewFocusedBackColor8 = 16777215;

			public const int ListViewForeColor = 7171437;

			public const int ListViewSortColumnBackColor = 16774117;

			public const int ListViewSortColumnBackColor7 = 16579836;

			public const int ListViewSortColumnBackColor8 = 16777215;

			public const int ListViewFocusedBorderColor = 13882323;

			public const int ListViewBorderColor = 16777215;

			public static int CommandBarIconSizeHrz = ((double)DpiManager.SystemScaling >= 1.25) ? 48 : 32;

			public const int CommandBarIconSizeVrt = 48;

			public static float FilterBoxWidth = 0.85f;

			public static readonly int[] ShortcutKeys = new int[]
			{
				0,
				0,
				1441829,
				1441831,
				1179657,
				1245193,
				0,
				0,
				1179735,
				1245271,
				0,
				0,
				0,
				1245274,
				1179726,
				0,
				1179724,
				0,
				1179727,
				1245255,
				1310799,
				1310908,
				1310910,
				1310791,
				1310792,
				1310785,
				1310797,
				1245251,
				1245272,
				1310787,
				1310808,
				1245256,
				0,
				0,
				1245291,
				1245293,
				1310801,
				1179718,
				1310789,
				1310802,
				1310806,
				1245223,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				1245254,
				1245268,
				0,
				0,
				0,
				1245253,
				1245252,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				1245269,
				1245258,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				1310803,
				0,
				1245260,
				1245264,
				1310790,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				1114225,
				1310807,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				1245233,
				1245234,
				1245235,
				1245236,
				1245237,
				1245238,
				1245239,
				1245240,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0,
				0
			};
		}

		public static class Max
		{
			public const int TabWidth = 512;

			public const int TabHeight = 64;

			public const int RecentTab = 128;

			public const int RecentFile = 128;

			public const int RecentExe = 128;

			public const int MaxMenuChar = 256;

			public const int SkinSizingMargin = 32;

			public const int HoverDelay = 5000;

			public const int PreviewWidth = 1920;

			public const int PreviewHeight = 1200;

			public const int PreviewTextReadSizeKB = 16;

			public const int PreviewCacheSize = 1024;

			public const int PreviewSlideIntrvl = 3600000;

			public const int AutoHideToolbarDelay = 30000;

			public const int AutoShowToolbarDelay = 30000;

			public const int TabOffset = 64;

			public const int TabAnimationFactor = 10;

			public const int ViewColumnWidthList = 1024;

			public const int PreviewDelayOnView = 5000;

			public const int PreviewDelayOnMenu = 5000;

			public const int TabSwitchItemCount = 32;

			public const int TabPadding = 512;

			public const int ResolverLongTimeout = 60000;

			public const int CommandBarIconSize = 256;

			public const float FilterBoxWidth = 0.85f;

			public const int ScriptTimeout = 60000;

			public const int IncrementalSearchTimeout = 40000;
		}

		public static class Min
		{
			public const int TabWidth = 16;

			public const int TabHeight = 10;

			public const int MaxMenuChar = 16;

			public const int HoverDelay = 300;

			public const int PreviewWidth = 128;

			public const int PreviewHeight = 96;

			public const int PreviewCacheSize = 16;

			public const int PreviewSlideIntrvl = 1000;

			public const int AutoHideToolbarDelay = 100;

			public const int AutoShowToolbarDelay = 100;

			public const int TabOffset = -64;

			public const int TabAnimationFactor = -10;

			public const int ViewColumnWidthForList = 100;

			public const int TabSwitchItemCount = 5;

			public const int ResolverLongTimeout = 3000;

			public const int CommandBarIconSize = 16;

			public const float FilterBoxWidth = 0.15f;

			public const int IncrementalSearchTimeout = 1000;
		}

		public static class ElementNames
		{
			public const string Item = "Item";

			public const string Separator = "Separator";

			public const string Name = "Name";

			public const string Type = "Type";

			public const string SubType = "SubType";

			public const string IDL = "IDL";

			public const string AppLauncher = "AppLauncher";

			public const string TypeGroup = "Group";

			public const string True = "True";

			public const string IconResource = "IconResource";

			public const string KeyboardShortcut = "KeyboardShortcut";

			public const string DisplayText = "DisplayText";

			public const string TooltipText = "TooltipText";

			public const string CommandButtonItem = "CommandButton";

			public const string PersistentID = "PersistentID";

			public const string Interactive = "Interactive";

			public const string Root = "QTTabBar";

			public const string SerializedOptions = "SerializedOptions";

			public const string Config = "Config";

			public const string ConfigData = "Config";

			public const string FolderViewColors = "FolderViewColors";

			public const string ColorTarget = "Target";

			public const string ColorFore = "ColorFore";

			public const string ColorBack = "ColorBack";

			public const string Conditions = "Conditions";

			public const string EnabledConditions = "EnabledConditions";

			public const string Groups = "Groups";

			public const string GroupItem = "Group";

			public const string GroupColor = "Color";

			public const string Locked = "Locked";

			public const string StartUp = "StartUp";

			public const string ApplicationLaunchers = "ApplicationLaunchers";

			public const string Path = "Path";

			public const string Args = "Args";

			public const string WorkDir = "WorkDir";

			public const string Folder = "Folder";

			public const string Plugins = "Plugins";

			public const string PluginButtonOrder = "ButtonOrder";

			public const string Enabled = "Enabled";

			public const string PluginKeyboardShortcuts = "KeyboardShortcuts";

			public const string PluginPaths = "Paths";

			public const string Assembly = "Assembly";

			public const string ButtonBar = "ButtonBar";

			public const string ButtonBarOrder = "ButtonOrder";

			public const string ButtonBarStates = "ItemStates";

			public const string CommandBar = "CommandBar";

			public const string CommandBar1st = "CommandBar1st";

			public const string CommandBar2nd = "CommandBar2nd";

			public const string CommandBarVrt = "CommandBarVertical";

			public const string CommandBarPool = "Pool";

			public const string CommandID = "CommandID";

			public const string IconSize = "IconSize";

			public const string LabelEnabled = "LabelVisibility";

			public const string ImageDisabled = "NoImage";

			public const string PluginID = "PluginID";

			public const string SubItems = "SubItems";

			public const string UserEvents = "Events";

			public const string IncludeSelectionMiddleClick = "IncludeSelectionMiddleClick";

			public const string ButtonBarImagePath = "ImagePath";

			public const string ButtonBarSearchBoxWidth = "FilterBoxWidth";

			public const string VersatileBars = "VersatileBars";

			public const string StateHorizontal = "StateHorizontal";

			public const string StateVertical = "StateVertical";

			public const string Horizontal = "Horizontal";

			public const string Vertical = "Vertical";

			public const string VolumeCaches = "VolumeCaches";

			public const string Parent = "Parent";

			public const string ValueName = "ValueName";

			public const string FileAction = "FileAction";

			public const string GroupAction = "GroupAction";

			public const string Verb = "Verb";

			public const string ResolutionTimeout = "ResolutionTimeout";

			public const string SkipResolution = "SkipResolution";

			public const string Fixation = "Fixation";

			public const string CommandInfoOptions = "Options";

			public const string MaxRetValWait = "MaxReturnValueWait";
		}

		public static class Serialization
		{
			public const string FilterString = "XML file (*.xml)|*.xml";

			public const string DefaultFileName = "QTTabBarConfig";
		}
	}
}
