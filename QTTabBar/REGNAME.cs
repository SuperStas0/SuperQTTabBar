using System;

namespace QTTabBarLib
{
	static class REGNAME
	{
		public const string KEY_USERROOT = "Software\\Quizo\\QTTabBar";

		public const string KEY_APPLAUNCHERROOT = "Software\\Quizo\\QTTabBar\\AppLauncher";

		public const string KEY_GROUPS = "Groups";

		public const string KEY_RECENT_TABS = "RecentlyClosed";

		public const string KEY_RECENT_FILE = "RecentFiles";

		public const string KEY_APPLICATIONS = "AppLauncher";

		public const string KEY_PLUGINS = "Plugins";

		public const string KEY_PLUGINS_PATHS = "Paths";

		public const string KEY_VOLATILE = "Volatile";

		public const string KEY_ACSOURCE = "Volatile\\AutoCompleteSource";

		public const string KEY_SHELLEXT_RES = "Volatile\\ShellExt";

		public const string KEY_RESTORATION = "Restoration";

		public const string KEY_RESTORATION2ND = "Restoration2nd";

		public const string KEY_RESTORATION3RD = "Restoration3rd";

		public const string KEY_RESTORATION_INFO = "Info";

		public const string KEY_NOCAPTURINGS = "NoCapturing";

		public const string KEY_EVENTS = "Events";

		public const string KEY_EVENTS_INTERACTIVE = "Interactive";

		public const string KEY_PENDINGS = "Volatile\\Pending";

		public const string KEY_PENDINGS_IDLS = "IDLs";

		public const string KEY_PENDINGS_GRPS = "Groups";

		public const string KEY_RECENT_TABS_TIMES = "Optional";

		[Obsolete]
		public const string KEY_VERSATILEBAR = "VersatileBar";

		public const string KEY_VERSATILEBAR_ITEMS_VERTICAL = "Vertical";

		public const string KEY_VERSATILEBAR_ITEMS_HORIZONTAL = "Horizontal";

		public const string KEY_VERSATILEBAR_CACHE = "VolumeCache";

		public const string KEY_VERSATILEBAR_ICON = "IconResource";

		public const string KEY_BANDLAYOUT = "BandLayout";

		public const string KEY_GROUPOPENER = "GroupOpener";

		public const string KEY_ACSOURCE_SEARCHBOX = "SearchBox";

		public const string KEY_ACSOURCE_FILERENAME_FIND = "FileRenamerFind";

		public const string KEY_ACSOURCE_FILERENAME_RPLC = "FileRenamerReplace";

		public const string KEY_COLORS = "Colors";

		public const string KEY_FOLDERVIEW_COLOR = "FolderView\\Colors";

		public const string KEY_COMMANDS = "Commands";

		public const string KEY_COMMANDS_HORZ1 = "Horizontal1st";

		public const string KEY_COMMANDS_HORZ2 = "Horizontal2nd";

		public const string KEY_COMMANDS_VERT = "Vertical";

		public const string KEY_COMMANDS_POOL = "Pool";

		public const string KEY_VOLUMECACHE = "VolumeCache";

		public const string KEY_EXPLORER = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer";

		public const string VAL_NTFS_COMPCOLOR = "AltColor";

		public const string VAL_NTFS_ECPTCOLOR = "AltEncryptionColor";

		public const string VAL_CONFIG = "Config";

		public const string VAL_LANGUAGEFILE = "LanguageFile";

		public const string VAL_HANDLE_EXPLORERMANAGER = "ExplorerManager";

		public const string VAL_TABBAR_ENABLED = "TabBarEnabled";

		public const string VAL_STARTUP_GROUP = "StartUpGroupNames";

		public const string VAL_WINDOWALPHA = "WindowAlpha";

		public const string VAL_MAX_RECENTTAB = "RecentTabMax";

		public const string VAL_MAX_RECENTFILE = "RecentFileMax";

		public const string VAL_MAX_RECENTEXE = "RecentFileMax_Exe";

		public const string VAL_IEWARNED = "IEWarned";

		public const string VAL_COMPRESSEDEXTS = "CompressedFolderExts";

		public const string VAL_NEXTWINDOWPOS = "TabDroppedLocation";

		public const string VAL_PREFERREDSCREEN = "PreferredScreenBounds";

		public const string VAL_TABSWITCHITEM = "TabSwitchItem";

		public const string VAL_RESOLVERLONGTIMEOUT = "ResolverLongTimeout";

		public const string VAL_SOUNDVOLUME = "SoundVolume";

		public const string VAL_ICONRESOURCE = "IconResource";

		public const string VAL_COLOR = "Color";

		public const string VAL_SHORTCUTKEYS = "KeyboardShortcuts";

		public const string VAL_TAB_DEFAULTLOC = "DefaultTabLocation";

		public const string VAL_SFTMENUOPACITY = "SubFolderMenuOpacity";

		public const string VAL_MENU_FONTNAME = "MenuFont";

		public const string VAL_MENU_FONTSIZE = "MenuFontSize";

		public const string VAL_MENU_FONTSTYLE = "MenuFontStyle";

		public const string VAL_MAX_MENUCHAR = "MaxMenuChar";

		public const string VAL_MENUOPACITY = "MenuOpacity";

		public const string VAL_TAB_WIDTH = "TabWidth";

		public const string VAL_TAB_HEIGHT = "TabHeight";

		public const string VAL_TAB_MAXWIDTH = "TabWidthMax";

		public const string VAL_TAB_MINWIDTH = "TabWidthMin";

		public const string VAL_TAB_FONTNAME = "TabFont";

		public const string VAL_TAB_FONTSIZE = "TabFontSize";

		public const string VAL_TAB_FONTSTYLE = "TabFontStyle";

		public const string VAL_TAB_FONTSTYLEACTIVE = "TabFontStyleActive";

		public const string VAL_TAB_IMAGEPATH = "TabImage";

		public const string VAL_TAB_CLOSEBUTTONIMAGE = "TabCloseButtonImage";

		public const string VAL_TAB_LOCKIMAGE = "TabLockImage";

		public const string VAL_TAB_IMGMARGIN = "TabImageSizingMargin";

		public const string VAL_TAB_TEXTOFFSET = "TabTextOffsets";

		public const string VAL_TAB_ICONOFFSET = "TabIconOffsets";

		public const string VAL_TAB_CLOSEBUTTONOFFSET = "TabCloseButtonOffsets";

		public const string VAL_TAB_LOCKBUTTONOFFSET = "TabLockImageOffsets";

		public const string VAL_TAB_ANIMATIONFACTOR = "TabAnimationFactor";

		public const string VAL_TAB_PADDING = "TabPadding";

		public const string VAL_TAB_RSTRGRPS = "Groups";

		public const string VAL_HOVERMENUDELAY = "HoverMenuDelay";

		public const string VAL_TAB_HOVERCHANGEDELAY = "HoverTabChangeDelay";

		public const string VAL_CLR_TAB_ACTIVE = "ColorActive";

		public const string VAL_CLR_TAB_INACTV = "ColorInactive";

		public const string VAL_CLR_TAB_SHADOW_ACTIVE = "ColorShadowActive";

		public const string VAL_CLR_TAB_SHADOW_INACTV = "ColorShadowInacitve";

		public const string VAL_CLR_TOOLBAR_BG = "ColorToolbarBackground";

		public const string VAL_CLR_EXPLRBAR_BG_VERT = "ColorVerticalBarBackground";

		public const string VAL_CLR_EXPLRBAR_BG_HRZT = "ColorHorizontalBarBackground";

		public const string VAL_CLR_HILITE_CLASSIC = "ColorHighlightClassic";

		public const string VAL_CLR_TREE_BACK = "ColorNavigationPaneBackground";

		public const string VAL_CLR_TREE_FORE = "ColorNavigationPaneText";

		public const string VAL_TOOLBAR_IMAGEFILE = "ToolbarBGImage";

		public const string VAL_TOOLBAR_AUTOHIDEDELAY = "AutoHideToolbarDelay";

		public const string VAL_TOOLBAR_AUTOSHOWDELAY = "AutoShowToolbarDelay";

		[Obsolete]
		public const string VAL_BB_BUTTONORDER = "ButtonOrder";

		[Obsolete]
		public const string VAL_BB_BUTTONTEXTENABLED = "ButtonTextEnabled";

		public const string VAL_BB_SEARCHBOXWIDTH = "SearchBoxWidth";

		public const string VAL_DT_HANDLE = "DesktopToolWindow";

		public const string VAL_DT_MENUOPACITY = "DesktopToolMenuOpacity";

		public const string VAL_DT_IMGPATH = "DesktopToolImage";

		public const string VAL_DT_IMGMARGIN = "DesktopToolImageSizingMargin";

		public const string VAL_PREV_TXTEXT = "PreviewTextExtensions";

		public const string VAL_PREV_IMGEXT = "PreviewImageExtensions";

		public const string VAL_PREV_MOVEXT = "PreviewMovieExtensions";

		public const string VAL_PREV_FONTNAME = "PreviewFont";

		public const string VAL_PREV_FONTSIZE = "PreviewFontSize";

		public const string VAL_PREV_FONTSTYLE = "PreviewFontStyle";

		public const string VAL_PREV_MAXWIDTH = "PreviewMaxWidth";

		public const string VAL_PREV_MAXHIGHT = "PreviewMaxHeight";

		public const string VAL_PREV_TEXTMAXWIDTH = "PreviewTextMaxWidth";

		public const string VAL_PREV_TEXTMAXHIGHT = "PreviewTextMaxHeight";

		public const string VAL_PREV_TEXTREADSIZE = "PreviewTextReadSizeKB";

		public const string VAL_PREV_MOVIEMAXWIDTH = "PreviewMovieMaxWidth";

		public const string VAL_PREV_MOVIEMAXHIGHT = "PreviewMovieMaxHeight";

		public const string VAL_PREV_MAXCACHESIZE = "PreviewMaxCacheSize";

		public const string VAL_PREV_OPACITY = "PreviewOpacity";

		public const string VAL_PREV_SOUNDVOLUME = "PreviewSoundVolume";

		public const string VAL_PREV_DELAY_FOLDERVIEW = "PreviewDelayOnFolderView";

		public const string VAL_PREV_DELAY_MENU = "PreviewDelayOnMenu";

		public const string VAL_PREV_FIXEDMONITOR = "PreviewFullScreenMonitor";

		public const string VAL_PREV_TEXTFORECLR = "PreviewTextForeColor";

		public const string VAL_PREV_TEXTBACKCLR = "PreviewTextBackColor";

		public const string VAL_PREV_SLIDESHOWINTV = "PreviewSlideShowInterval";

		public const string VAL_PLGIN_BUTTONORDER = "ButtonOrder";

		public const string VAL_PLGIN_ENABLEDS = "Enabled";

		public const string VAL_PLGIN_SHORTCUTKEYS = "KeyboardShortcuts";

		public const string VAL_PLGIN_LANGUAGEFILE = "LanguageFile";

		public const string VAL_LASTCHECKED = "UpdateLastChecked";

		public const string VAL_LASTSAVED = "ExportLastDate";

		public const string VAL_EXPORTDIR = "ExportDirectory";

		public const string VAL_EXPORTINT = "ExportInterval";

		public const string VAL_HASHFORM_BOUNDS = "HashWindowBounds";

		public const string VAL_HASHFORM_OPACITY = "HashWindowOpacity";

		public const string VAL_MESSAGELISTENERWINDOW = "MessageListenerWindow";

		public const string VAL_KEYFINDER_BOUNDS = "KeyFinderBounds";

		public const string VAL_LOGWINDOW_BOUNDS = "LogWindowBounds";

		public const string VAL_ICONPCKR_SIZE = "IconPickerSize";

		public const string VAL_ICONPCKR_ICONSIZE = "IconPickerIconSize";

		public const string VAL_VBAR_WIDTH = "Width";

		public const string VAL_VBAR_HEIGHT = "Height";

		public const string VAL_VBAR_ITEMSTATEH = "ItemStateH";

		public const string VAL_VBAR_ITEMSTATEV = "ItemStateV";

		public const string VAL_VBAR_TEXTPOSH = "TextImageRelationH";

		public const string VAL_VBAR_TEXTPOSV = "TextImageRelationV";

		public const string VAL_COPYMOVEDLG_BOUNDS = "CopyToTabDialogBounds";

		public const string VAL_BANDLAYOUT_MENUBAR = "Menu Bar";

		public const string VAL_PATH_SOUND_COPY = "WavePath_Copy";

		public const string VAL_PATH_SOUND_CUT = "WavePath_Cut";

		public const string VAL_PATH_SOUND_PASTE = "WavePath_Paste";

		public const string VAL_PATH_SOUND_DELETE = "WavePath_Delete";

		public const string VAL_PATH_SOUND_FINISHED = "WavePath_Finish";

		public const string VAL_GROUPFILECONTAINS = "localized1";

		public const string VAL_EMPTYGROUPFILE = "localized2";

		public const string VAL_VIEW_COLUMNWIDTH_LIST = "ColumnWidthForList";

		public const string VAL_VIEW_BACKGROUNDCOLOR = "CompatibleViewBackgroundColor";

		public const string VAL_VIEW_FOCUSEDBACKGROUNDCOLOR = "CompatibleViewFocusedBackgroundColor";

		public const string VAL_VIEW_FORECOLOR = "CompatibleViewForeColor";

		public const string VAL_VIEW_FOCUSEDFORECOLOR = "CompatibleViewFocusedForeColor";

		public const string VAL_VIEW_SELCOLUMNBGCOLOR = "CompatibleViewSelctedColumnColor";

		public const string VAL_VIEW_SELCOLUMNLUMINOSITY = "CompatibleViewSelctedColumnLuminosity";

		public const string VAL_VIEW_INCREMENTALSEARCHTIMEOUT = "IncrementalSearchTimeout";

		public const string VAL_WATERMARK_GENERAL = "CompatibleViewWatermarkGeneral";

		public const string VAL_WATERMARK_DOCUMENT = "CompatibleViewWatermarkDocument";

		public const string VAL_WATERMARK_PICTURE = "CompatibleViewWatermarkPicture";

		public const string VAL_WATERMARK_MUSIC = "CompatibleViewWatermarkMusic";

		public const string VAL_WATERMARK_MOVIE = "CompatibleViewWatermarkMovie";

		public const string VAL_VIEW_BORDERCOLOR_FOCUS = "ViewFocusedBorderColor";

		public const string VAL_VIEW_BORDERCOLOR = "ViewBorderColor";

		public const string VAL_EXTRAVIEW_DEFAULTLOC_2ND = "DefaultTabLocationExtra2nd";

		public const string VAL_EXTRAVIEW_DEFAULTLOC_3RD = "DefaultTabLocationExtra3rd";

		public const string VAL_EXTRAVIEW_RATIO_ON_CLOSED_2ND = "ExtraViewWidthRatio2nd";

		public const string VAL_EXTRAVIEW_RATIO_ON_CLOSED_3RD = "ExtraViewWidthRatio3rd";

		public const string VAL_SHELLEXECUTEHOOK_ENABLED = "ShellExecuteHookEnabledByQTTabBar";

		public const string VAL_FILERENAMER_BOUNDS = "FileRenamerBounds";

		public const string VAL_FILERENAMER_DEPTH = "FileRenamerDepth";

		public const string VAL_FILERENAMER_START = "FileRenamerNumStart";

		public const string VAL_FILERENAMER_INCRMT = "FileRenamerNumIncrement";

		public const string VAL_FILERENAMER_SPLITDISTANCE = "FileRenamerSplitDistance";

		public const string VAL_FILERENAMER_CLMNWIDTH = "FileRenamerColumns";

		public const string VAL_FILERENAMER_CLMNDISPINDEX = "FileRenamerColumnDisplayIndex";

		public const string VAL_FILERENAMER_CLMNINDEX = "FileRenamerSelectedColumn";

		public const string VAL_FILERENAMER_CLMNASCENDING = "FileRenamerSelectedColumnAscending";

		public const string VAL_VERSION = "Version";

		public const string VAL_DATEINSTALLED = "DateInstalled";

		public const string VAL_OPTION_BOUNDS = "OptionWindowBounds";

		public const string VAL_OPTION_ACTVTAB = "OptionActiveTab";

		public const string VAL_OPTION_ACTVTAB_INTAB = "OptionActiveTabInner";

		public const string VAL_OPTION_CLPSGRP_KEY = "OptionKeyCollapsedGroups";

		public const string VAL_OPTION_WINDOW = "OptionWindow";

		public const string VAL_SELECTBYARG = "StartUpSelection";

		public const string VAL_SELECTBYARG_VIEW = "StartUpSelectionView";

		public const string VAL_COMMANDEDITOR_BOUNDS = "CommandEditorBounds";

		public const string VAL_PENDINGS_TARGETVIEW = "TargetView";

		public const string VAL_PENDINGS_GROUPS = "Groups";

		public const string VAL_PENDINGS_GROUPSINDEX = "GroupIndex";

		public const string VAL_PENDINGS_GROUPSITEMINDEX = "Index";

		public const string VAL_COMMANDS_ID = "CommandID";

		public const string VAL_COMMANDS_TYPE = "Type";

		public const string VAL_COMMANDS_SUBTYPE = "SubType";

		public const string VAL_COMMANDS_ACTION = "Action";

		public const string VAL_COMMANDS_DISPLAYTXT = "DisplayText";

		public const string VAL_COMMANDS_TOOLTIP = "TooltipText";

		public const string VAL_COMMANDS_ICONRESOURCE = "IconResource";

		public const string VAL_COMMANDS_LABELENABLED = "LabelEnabled";

		public const string VAL_COMMANDS_IMAGEDISABLED = "NoImage";

		public const string VAL_COMMANDS_IDL = "IDL";

		public const string VAL_COMMANDS_PATH = "Path";

		public const string VAL_COMMANDS_PLUGINID = "PluginID";

		public const string VAL_COMMANDS_ARGUMENTS = "Arguments";

		public const string VAL_COMMANDS_VERB = "Verb";

		public const string VAL_COMMANDS_GROUPNAME = "GroupName";

		public const string VAL_COMMANDS_GROUPNAMES = "GroupNames";

		public const string VAL_COMMANDS_TIMEOUT = "Timeout";

		public const string VAL_COMMANDS_SKIPRESO = "SkipResolution";

		public const string VAL_COMMANDS_KEYSHORTCUT = "KeyboardShortcut";

		public const string VAL_COMMANDS_OPTIONS = "Options";

		public const string VAL_COMMANDS_FIXATION = "Fixation";

		public const string VAL_COMMANDS_PERSISTSEED = "PersistentIDSeed";

		public const string VAL_COMMANDS_PERSISTID = "PersistentID";

		public const string VAL_COMMANDS_MAXWAITRET = "MaxReturnValueWait";

		public const string VAL_COMMANDBAR_ICONSIZE1st = "CommandBarIconSize1st";

		public const string VAL_COMMANDBAR_ICONSIZE2nd = "CommandBarIconSize2nd";

		public const string VAL_COMMANDBAR_ICONSIZEVrt = "CommandBarIconSizeVrt";

		public const string VAL_COMMANDBAR_BUTTONIMAGE = "CommandBarImagePath";

		public const string VAL_COMMANDBAR_WIDTHIN3RDVIEW = "CommandBarWidthVertInExtraViewBar";

		public const string VAL_SHELLEXT_DYNAMICVERBS = "DynamicVerbs";

		public const string VAL_SHELLEXT_DIALOG = "Dialogs";

		public const string VAL_NOCAPTURING_DISABLED = "NoCaptureCheck";

		public const string VAL_FILTERBOXWIDTH2ND = "FilterBoxWidth2nd";

		public const string VAL_FILTERBOXWIDTH3RD = "FilterBoxWidth3rd";

		public const string VAL_SCRIPTINGOPTIONS = "ScriptingOptions";

		public const string VAL_LOGWINDOWOPTIONS = "LoggerOptions";

		public const string VAL_DESKTOPTOOLENABLER = "DesktopToolEnabler";
	}
}
