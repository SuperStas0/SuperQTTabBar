using System;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class KeyShortcuts
	{
		public static bool Enabled(int key)
		{
			return (key & 1048576) != 0 && (key & -3145729) != 0;
		}

		public static string ToString(Keys key)
		{
			if (key == Keys.None)
			{
				return string.Empty;
			}
			bool flag = key.HasFlag((Keys)2097152);
			if ((key & Keys.KeyCode) == Keys.None && flag)
			{
				return StringResources.Option.KeyShortcut[14];
			}
			string str = string.Empty;
			if ((key & Keys.Control) != Keys.None)
			{
				str = "Ctrl + ";
			}
			if ((key & Keys.Shift) != Keys.None)
			{
				str += "Shift + ";
			}
			if ((key & Keys.Alt) != Keys.None)
			{
				str += "Alt + ";
			}
			return str + KeyShortcuts.CodeToString(key & Keys.KeyCode) + (flag ? " *" : string.Empty);
		}

		public static string ToMenuString(int iKey)
		{
			if (!KeyShortcuts.Enabled(iKey))
			{
				return string.Empty;
			}
			Keys keys = (Keys)(iKey & -1048577);
			string str = string.Empty;
			if ((keys & Keys.Control) != Keys.None)
			{
				str = "Ctrl+";
			}
			if ((keys & Keys.Shift) != Keys.None)
			{
				str += "Shift+";
			}
			if ((keys & Keys.Alt) != Keys.None)
			{
				str += "Alt+";
			}
			return str + KeyShortcuts.CodeToString(keys & Keys.KeyCode);
		}

		static string CodeToString(Keys keyCode)
		{
			if (keyCode != Keys.Tab && keyCode != Keys.Space)
			{
				switch (keyCode)
				{
				case Keys.NumPad0:
				case Keys.NumPad1:
				case Keys.NumPad2:
				case Keys.NumPad3:
				case Keys.NumPad4:
				case Keys.NumPad5:
				case Keys.NumPad6:
				case Keys.NumPad7:
				case Keys.NumPad8:
				case Keys.NumPad9:
					goto IL_55;
				case Keys.Multiply:
					return "NumPad*";
				case Keys.Add:
					return "NumPad+";
				case Keys.Subtract:
					return "NumPad-";
				case Keys.Decimal:
					return "NumPad.";
				case Keys.Divide:
					return "NumPad/";
				}
				if (keyCode < Keys.D0)
				{
					return keyCode.ToString();
				}
				char c = (char)(PInvoke.MapVirtualKey((int)keyCode, 2) & 65535);
				if (c == '\0')
				{
					return keyCode.ToString();
				}
				return c.ToString();
			}
			IL_55:
			return keyCode.ToString();
		}

		public static bool IsInvalid(Keys key, Keys modKeys)
		{
			if (key == Keys.Escape)
			{
				return false;
			}
			if (key <= Keys.HanjaMode)
			{
				if (key != Keys.None)
				{
					switch (key)
					{
					case Keys.Return:
					case Keys.ShiftKey:
					case Keys.ControlKey:
					case Keys.Menu:
					case Keys.KanaMode:
						break;
					case Keys.RButton | Keys.MButton | Keys.Back:
					case Keys.LButton | Keys.RButton | Keys.MButton | Keys.Back:
					case Keys.Pause:
					case Keys.Capital:
						goto IL_5C;
					default:
						if (key != Keys.HanjaMode)
						{
							goto IL_5C;
						}
						break;
					}
				}
			}
			else if (key - Keys.IMEConvert > 1 && key != Keys.NumLock && key != Keys.ProcessKey)
			{
				goto IL_5C;
			}
			return true;
			IL_5C:
			Keys keys = key | modKeys;
			if (keys <= (Keys)131137)
			{
				if (keys <= Keys.Down)
				{
					if (keys - Keys.Back > 1 && keys - Keys.Left > 3)
					{
						return false;
					}
				}
				else if (keys != Keys.Delete && keys - Keys.LWin > 2 && keys != (Keys)131137)
				{
					return false;
				}
			}
			else if (keys <= (Keys)131162)
			{
				if (keys != (Keys)131139)
				{
					switch (keys)
					{
					case (Keys)131158:
					case (Keys)131160:
					case (Keys)131162:
						break;
					case (Keys)131159:
					case (Keys)131161:
						return false;
					default:
						return false;
					}
				}
			}
			else if (keys != (Keys.LButton | Keys.MButton | Keys.Space | Keys.Alt) && keys != (Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt) && keys != (Keys)262259)
			{
				return false;
			}
			return true;
		}

		public const int FLAG_KEYENABLED = 1048576;

		public const int FLAG_PASSTHROUGH = 2097152;

		public const int FLAG_MASK = 3145728;

		public const int GoBack = 0;

		public const int GoFwrd = 1;

		public const int BackToFirst = 2;

		public const int FwrdToLast = 3;

		public const int SelectNextTab = 4;

		public const int SelectPrevTab = 5;

		public const int SelectFirstTab = 6;

		public const int SelectLastTab = 7;

		public const int CloseCurrent = 8;

		public const int CloseAllButCurrent = 9;

		public const int CloseLeft = 10;

		public const int CloseRight = 11;

		public const int CloseWindow = 12;

		public const int UndoClosedTab = 13;

		public const int CloneCurrent = 14;

		public const int OpenNewWindow = 15;

		public const int ToggleLock = 16;

		public const int ToggleLockAll = 17;

		public const int BrowseFolder = 18;

		public const int CreateNewGroup = 19;

		public const int Option = 20;

		public const int ShowBarMenu = 21;

		public const int ShowTabMenu = 22;

		public const int ShowBtnGroupMenu = 23;

		public const int ShowBtnRcntTabMenu = 24;

		public const int ShowBtnAppMenu = 25;

		public const int ToggleMenuBar = 26;

		public const int CopyPath = 27;

		public const int CopyName = 28;

		public const int CopyCurrentPath = 29;

		public const int CopyCurrentName = 30;

		public const int ShowHashWindow = 31;

		public const int CopyFileHash = 32;

		public const int AlwaysOnTop = 33;

		public const int TransparencyPlus = 34;

		public const int TransparencyMins = 35;

		public const int FocusListView = 36;

		public const int FocusSearchBar = 37;

		public const int FocusTree = 38;

		public const int FocusTab = 39;

		public const int FocusVCommandBar = 40;

		public const int ShowSubFolderMenu = 41;

		public const int ShowPreview = 42;

		public const int SendTaskTray = 43;

		public const int DeleteFile = 44;

		public const int DeleteFileNuke = 45;

		public const int InvertSelection = 46;

		public const int DeleteCurrentTab = 47;

		public const int CopyCurrentTab = 48;

		public const int CutCurrentTab = 49;

		public const int PasteShortcut = 50;

		public const int CreateNewFolder = 51;

		public const int CreateNewTxtFile = 52;

		public const int CreateShortcut = 53;

		public const int CopyToFolder = 54;

		public const int MoveToFolder = 55;

		public const int CopyToTab = 56;

		public const int MoveToTab = 57;

		public const int CreateLinkInTab = 58;

		public const int CopySelToPrevTab = 59;

		public const int MoveSelToPrevTab = 60;

		public const int LinkSelInPrevTab = 61;

		public const int CopySelToNextTab = 62;

		public const int MoveSelToNextTab = 63;

		public const int LinkSelInNextTab = 64;

		public const int CopyFromFolder = 65;

		public const int MoveFromFolder = 66;

		public const int LinkFromFolder = 67;

		public const int CopyFromPrevTab = 68;

		public const int MoveFromPrevTab = 69;

		public const int CreatLnkFrmPrevTab = 70;

		public const int CopyFromNextTab = 71;

		public const int MoveFromNextTab = 72;

		public const int CreatLnkFrmNextTab = 73;

		public const int ToggleButtonBar = 74;

		public const int ToggleVBar = 75;

		public const int ToggleVVBar = 76;

		public const int ToggleStatusBar = 77;

		public const int MergeAllWindows = 78;

		public const int CreateNewLibrary = 79;

		public const int ShowKeyFinder = 80;

		public const int ShowRcntFileMenu = 81;

		public const int ActivateLastTab = 82;

		public const int CreateFldrAndOpen = 83;

		public const int PreviewVolumeUp = 84;

		public const int PreviewVolumeDown = 85;

		public const int PreviewMute = 86;

		public const int PreviewSlower = 87;

		public const int PreviewResetSpeed = 88;

		public const int PreviewFaster = 89;

		public const int PreviewBack = 90;

		public const int PreviewPause = 91;

		public const int PreviewFwrd = 92;

		public const int PreviewShrink = 93;

		public const int PreviewFullSize = 94;

		public const int PreviewWiden = 95;

		public const int PreviewFullSzMode = 96;

		public const int PreviewCornerMode = 97;

		public const int PreviewFullScreen = 98;

		public const int RenameCurrentFldr = 99;

		public const int FocusFilterBox = 100;

		public const int MaximizeHrzntly = 101;

		public const int ButtonBarOption = 102;

		public const int ViewLeft = 103;

		public const int ViewUp = 104;

		public const int ViewRight = 105;

		public const int ViewDown = 106;

		public const int ShrinkToolbars = 107;

		public const int ExpandToolbars = 108;

		public const int ToggleToolbars = 109;

		public const int ToggleTabBar = 110;

		public const int ToggleBottomTabBar = 111;

		public const int SwapCurrentToPrev = 112;

		public const int SwapCurrentToNext = 113;

		public const int ToggleTabBarUpDown = 114;

		public const int MenuCurrentHistory = 115;

		public const int RestoreTabs = 116;

		public const int ClearTabHistory = 117;

		public const int ClearFileHistory = 118;

		public const int PreviewLock = 119;

		public const int PreviewPrevTrack = 120;

		public const int PreviewNextTrack = 121;

		public const int PreviewPrevScreen = 122;

		public const int PreviewNextScreen = 123;

		public const int ShowRenameDialog = 124;

		public const int ViewModeExtraLarge = 125;

		public const int ViewModeLarge = 126;

		public const int ViewModeMedium = 127;

		public const int ViewModeSmall = 128;

		public const int ViewModeList = 129;

		public const int ViewModeDetails = 130;

		public const int ViewModeTile = 131;

		public const int ViewModeContents = 132;

		public const int ViewSortByName = 133;

		public const int ViewSortBySize = 134;

		public const int ViewSortByType = 135;

		public const int ViewSortByModified = 136;

		public const int ViewPasteInto = 137;

		public const int Toggle2ndExtraView = 138;

		public const int Toggle3rdExtraView = 139;

		public const int Focus2ndView = 140;

		public const int Focus3rdView = 141;

		public const int CopySelTo2nd = 142;

		public const int CopySelTo3rd = 143;

		public const int CopySelToDef = 144;

		public const int MoveSelTo2nd = 145;

		public const int MoveSelTo3rd = 146;

		public const int MoveSelToDef = 147;

		public const int LinkSelTo2nd = 148;

		public const int LinkSelTo3rd = 149;

		public const int LinkSelToDef = 150;

		public const int SyncScroll = 151;

		public const int SyncNavigation = 152;

		public const int SyncOtherView = 153;

		public const int SyncFocusedView = 154;

		public const int CopySelToOtherView = 155;

		public const int MoveSelToOtherView = 156;

		public const int LinkSelToOtherView = 157;

		public const int FocusNextView = 158;

		public const int FocusFilterBoxForFocusedView = 159;

		public const int MoveActiveTabToDefaultView = 160;

		public const int MoveActiveTabToSecondView = 161;

		public const int MoveActiveTabToThirdView = 162;

		public const int MoveActiveTabToOtherView = 163;

		public const int SyncOtherViewAll = 164;

		public const int ActivateTab01 = 165;

		public const int ActivateTab02 = 166;

		public const int ActivateTab03 = 167;

		public const int ActivateTab04 = 168;

		public const int ActivateTab05 = 169;

		public const int ActivateTab06 = 170;

		public const int ActivateTab07 = 171;

		public const int ActivateTab08 = 172;

		public const int ActivateTab09 = 173;

		public const int ActivateTab10 = 174;

		public const int IncrementalSelectionPrev = 175;

		public const int IncrementalSelectionNext = 176;

		public const int IncrementalSelectionAll = 177;

		public const int AnalyzeFolder = 178;

		public const int EditAttributes = 179;

		public const int ShowCreateLinkForm = 180;

		public const int CopyPathUNC = 181;

		public const int CopyCurrentPathUNC = 182;
	}
}
