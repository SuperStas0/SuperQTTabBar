using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Microsoft.Win32;
using QTPlugin;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class OptionDialog : DpiAwareForm
	{
		public OptionDialog(PluginManager pluginManager, Action<OptionDialogCallbackInfo> callBack)
		{
			this.pluginManager = pluginManager;
			this.callBack = callBack;
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			OptionDialog.InitializeStaticFields();
			this.InitializeComponent();
			this.AbsoluteMaxSize = this.MaximumSize;
			this.AbsoluteMinimumSize = this.MinimumSize;
			this.InitializeComponentAfterDesigner();
			base.ScaleBeforeHandleIsCreated(base.Location);
			this.UpdateNightModeColor();
		}

		void UpdateNightModeColor()
		{
			if (QEnvironment.InNightMode)
			{
				Action<Control> act = null;
				act = delegate(Control c)
				{
					c.BackColor = ShellColors.Option;
					c.ForeColor = ShellColors.Text;
					foreach (Control obj in c.Controls.OfType<Control>())
					{
						act(obj);
					}
				};
				base.SuspendLayout();
				act(this);
				this.lblVer.ActiveLinkColor = Color.LightGreen;
				this.lblVer.LinkColor = Color.Green;
				base.ResumeLayout();
			}
		}

		void InitializeComponentAfterDesigner()
		{
			base.SuspendLayout();
			base.Icon = Resources_Image.IcoOption32;
			this.Font = Graphic.CreateDefaultFont();
			this.optionControl.Font = this.Font;
			this.optionControl.SetImages(OptionDialog.imageStrip);
			this.SetButtonImages();
			this.treeViewGroup.BackColor = ColorTranslator.FromWin32(ColorTranslator.ToWin32(SystemColors.Window));
			this.treeViewAppLauncher.BackColor = ColorTranslator.FromWin32(ColorTranslator.ToWin32(SystemColors.Window));
			this.treeViewGroup.ImageKey = "noimage";
			this.treeViewGroup.SelectedImageKey = "noimage";
			this.treeViewGroup.ImageList = OptionDialog.imageList;
			this.treeViewAppLauncher.ImageKey = "noimage";
			this.treeViewAppLauncher.SelectedImageKey = "noimage";
			this.treeViewAppLauncher.ImageList = OptionDialog.imageList;
			this.cbcLockedTabBehaviors.ItemCheckedChanged += this.cbcLockedTabBehaviors_ItemCheckedChanged;
			this.cbcTabCloseButtons.ItemCheckedChanged += this.cbcTabCloseButtons_ItemCheckedChanged;
			this.cbcRestoreTabs.ItemCheckedChanged += this.cbcRestoreTabs_ItemCheckedChanged;
			if (!this.lnRecentFile_Exe.CheckBox)
			{
				this.lnRecentFile_Exe.CheckBox = true;
			}
			this.lnRecentTab.Maximum = 128m;
			this.lnRecentTab.Minimum = 1m;
			this.lnRecentFile.Maximum = 128m;
			this.lnRecentFile.Minimum = 1m;
			this.lnRecentFile_Exe.Maximum = 128m;
			this.lnRecentFile_Exe.Minimum = 0m;
			this.lnTabWidth.Maximum = 512m;
			this.lnTabWidth.Minimum = 16m;
			this.lnTabWidthMax.Maximum = 512m;
			this.lnTabWidthMax.Minimum = 16m;
			this.lnTabWidthMin.Maximum = 512m;
			this.lnTabWidthMin.Minimum = 16m;
			this.lnTabHeight.Maximum = 64m;
			this.lnTabHeight.Minimum = 10m;
			NumericUpDown numericUpDown = this.nudSizingMarginL;
			NumericUpDown numericUpDown2 = this.nudSizingMarginT;
			NumericUpDown numericUpDown3 = this.nudSizingMarginR;
			NumericUpDown numericUpDown4 = this.nudSizingMarginB;
			NumericUpDown numericUpDown5 = this.nudDektopSizingMarginL;
			NumericUpDown numericUpDown6 = this.nudDektopSizingMarginT;
			NumericUpDown numericUpDown7 = this.nudDektopSizingMarginR;
			NumericUpDown numericUpDown8 = this.nudDektopSizingMarginB;
			decimal maximum = 32m;
			numericUpDown8.Maximum = maximum;
			numericUpDown.Maximum = (numericUpDown2.Maximum = (numericUpDown3.Maximum = (numericUpDown4.Maximum = (numericUpDown5.Maximum = (numericUpDown6.Maximum = (numericUpDown7.Maximum = maximum))))));
			this.lnMenuMaxChar.Maximum = 256m;
			this.lnMenuMaxChar.Minimum = 16m;
			this.lnPreviewMaxWidth.Maximum = 1920m;
			this.lnPreviewMaxWidth.Minimum = 128m;
			this.nudPreviewMaxHeight.Maximum = 1200m;
			this.nudPreviewMaxHeight.Minimum = 96m;
			this.lnPreviewMovieMaxWidth.Maximum = 1920m;
			this.lnPreviewMovieMaxWidth.Minimum = 128m;
			this.nudPreviewMovieMaxHeight.Maximum = 1200m;
			this.nudPreviewMovieMaxHeight.Minimum = 96m;
			this.lnTextPreviewMaxWidth.Maximum = 1920m;
			this.lnTextPreviewMaxWidth.Minimum = 0m;
			this.nudTextPreviewMaxHeight.Maximum = 1200m;
			this.nudTextPreviewMaxHeight.Minimum = 0m;
			this.lnTextPreviewSizeKB.Maximum = 16m;
			this.lnTextPreviewSizeKB.Minimum = 1m;
			this.lnPreviewMaxCacheSize.Maximum = 1024m;
			this.lnPreviewMaxCacheSize.Minimum = 16m;
			this.lnPreviewSlideShow.Maximum = 3600000m;
			this.lnPreviewSlideShow.Minimum = 1000m;
			this.lnSaveSettingInterval.Maximum = 365m;
			this.lnSaveSettingInterval.Minimum = 1m;
			this.lnTabDragHoverChangeDelay.Maximum = 5000m;
			this.lnTabDragHoverChangeDelay.Minimum = 300m;
			this.lnDragHoverMenuDelay.Maximum = 5000m;
			this.lnDragHoverMenuDelay.Minimum = 300m;
			this.lnToolbarAutoHideDelay.Maximum = 30000m;
			this.lnToolbarAutoHideDelay.Minimum = 100m;
			this.lnToolbarAutoExpandDelay.Maximum = 30000m;
			this.lnToolbarAutoExpandDelay.Minimum = 100m;
			this.lnTabTextOffsetX.Maximum = 64m;
			this.lnTabTextOffsetX.Minimum = -64m;
			this.nudTabTextOffsetY.Maximum = 64m;
			this.nudTabTextOffsetY.Minimum = -64m;
			this.lnTabCloseButtonOffsetX.Maximum = 64m;
			this.lnTabCloseButtonOffsetX.Minimum = -64m;
			this.nudTabCloseButtonOffsetY.Maximum = 64m;
			this.nudTabCloseButtonOffsetY.Minimum = -64m;
			this.lnTabLockImageOffsetX.Maximum = 64m;
			this.lnTabLockImageOffsetX.Minimum = -64m;
			this.nudTabLockImageOffsetY.Maximum = 64m;
			this.nudTabLockImageOffsetY.Minimum = -64m;
			this.lnTabIconOffsetX.Maximum = 64m;
			this.lnTabIconOffsetX.Minimum = -64m;
			this.nudTabIconOffsetY.Maximum = 64m;
			this.nudTabIconOffsetY.Minimum = -64m;
			this.lnTabAnimationFactor.Maximum = 10m;
			this.lnTabAnimationFactor.Minimum = -10m;
			this.lnViewColWidthForList.Maximum = 1024m;
			this.lnViewColWidthForList.Minimum = 100m;
			this.lnPreviewDelay.Maximum = 5000m;
			this.lnPreviewDelay.Minimum = 0m;
			this.lnPreviewDelayOnMenu.Maximum = 5000m;
			this.lnPreviewDelayOnMenu.Minimum = 0m;
			this.lnTabSwitchItem.Maximum = 32m;
			this.lnTabSwitchItem.Minimum = 5m;
			this.lnTabPadding.Maximum = 512m;
			this.nudTabPaddingR.Maximum = 512m;
			this.lnResolverLongTimeout.Maximum = 60m;
			this.lnResolverLongTimeout.Minimum = 3m;
			this.lnIncrementaSearch.Maximum = 40000m;
			this.lnIncrementaSearch.Minimum = 1000m;
			this.tbWatermark_Def.MaxLength = (this.tbWatermark_Doc.MaxLength = (this.tbWatermark_Mov.MaxLength = (this.tbWatermark_Msc.MaxLength = (this.tbWatermark_Pct.MaxLength = (this.tbLanguageFile.MaxLength = (this.tbDefaultTabLoc.MaxLength = (this.tbTabImagePath.MaxLength = (this.tbToolbarImage.MaxLength = (this.tbDesktopToolTitleImage.MaxLength = (this.tbCopySound.MaxLength = (this.tbCutSound.MaxLength = (this.tbPasteSound.MaxLength = (this.tbDeleteSound.MaxLength = (this.tbSaveSetting.MaxLength = 5120))))))))))))));
			this.tbPreviewExt.MaxLength = 40;
			this.tbPath.MaxLength = (this.tbArgs.MaxLength = (this.tbWorking.MaxLength = (this.tbViewColorPath.MaxLength = 2560)));
			this.fntStartUpGroup = new Font(this.Font, FontStyle.Underline);
			PInvoke.SetWindowLongPtr(this.trackBarPreviewVol.Handle, GWL.STYLE, PInvoke.Ptr_OP_OR(PInvoke.GetWindowLongPtr(this.trackBarPreviewVol.Handle, GWL.STYLE), 4096U));
			if (!QEnvironment.IsWindows10AndLater)
			{
				this.lcCapturingInVirtualDesktop.Enabled = false;
			}
			if (!this.TwoDaysPassedAfterInstall && !this.UserFirstInstalledVersion)
			{
				this.optionControl.SetNewOptionSwitches(this.SwitchesContainsNewOptions);
			}
			this.optionControl.SetRestoreButtonFlag(new int[]
			{
				12,
				14
			});
			this.stripeTableLayoutPanel1.StripeColor = ControlColors.StripeBackground;
			this.UpdateLicenseText();
			this.Localize();
			this.InitializeValues(OptionDialogTab.NotSpecified, true);
			this.InitializeValues2();
			if (-1 < OptionDialog.indexOptionsDialogTab && OptionDialog.indexOptionsDialogTab < this.optionControl.Switches.Count)
			{
				this.optionControl.SelectedIndex = OptionDialog.indexOptionsDialogTab;
			}
			if (OptionDialog.indexOptionsDialogTab == this.InitialActiveTabs[0] && !OptionDialog.NoInnerTabIndex)
			{
				WheelableTabControl wheelableTabControl = null;
				OptionDialogTab optionDialogTab = (OptionDialogTab)OptionDialog.indexOptionsDialogTab;
				switch (optionDialogTab)
				{
				case OptionDialogTab.Tab:
					wheelableTabControl = this.wtcTab;
					break;
				case OptionDialogTab.Window:
					wheelableTabControl = this.wtcWindow;
					break;
				case OptionDialogTab.Toolbar:
				case OptionDialogTab.DragDrop:
				case OptionDialogTab.ExtraView:
				case OptionDialogTab.Application:
				case OptionDialogTab.CommandBar:
				case OptionDialogTab.Plugin:
				case OptionDialogTab.KeyShortcuts:
					break;
				case OptionDialogTab.UserEvents:
					wheelableTabControl = this.wtcEvents;
					break;
				case OptionDialogTab.FolderView:
					wheelableTabControl = this.wtcFolderView;
					break;
				case OptionDialogTab.CompatibleView:
					wheelableTabControl = this.wtcCompatibleView;
					break;
				case OptionDialogTab.Appearance:
					wheelableTabControl = this.wtcAppearance;
					break;
				case OptionDialogTab.Group:
					wheelableTabControl = this.wtcGroup;
					break;
				case OptionDialogTab.Preview:
					wheelableTabControl = this.wtcPreview;
					break;
				default:
					if (optionDialogTab == OptionDialogTab.Miscs)
					{
						wheelableTabControl = this.wtcMiscs;
					}
					break;
				}
				if (wheelableTabControl != null && -1 < this.InitialActiveTabs[1] && this.InitialActiveTabs[1] < wheelableTabControl.TabCount)
				{
					wheelableTabControl.SelectedIndex = this.InitialActiveTabs[1];
				}
			}
			OptionDialog.NoInnerTabIndex = false;
			base.ResumeLayout();
			this.InitializeAfterLocalize();
		}

		void InitializeAfterLocalize()
		{
			this.optionControl.UpdateControlLocations();
		}

		static void InitializeStaticFields()
		{
			if (!OptionDialog.fInitialized)
			{
				OptionDialog.fInitialized = true;
				OptionDialog.MIA_GROUPSEP = new MenuItemArguments("sep", null, null, 0, MenuGenre.Group);
				OptionDialog.imageList = new ImageList();
				OptionDialog.imageList.ImageSize = Graphic.MaxSmallImageSize;
				OptionDialog.imageList.ColorDepth = ColorDepth.Depth32Bit;
				OptionDialog.imageList.Images.Add("folder", Graphic.GetIcon(string.Empty, false));
				OptionDialog.imageList.Images.Add("noimage", Resources_Image.icoEmpty);
				OptionDialog.imageList.Images.Add("tab_group", OptionDialog.imageStrip[6]);
				OptionDialog.imageList.Images.Add("tab_appLauncher", OptionDialog.imageStrip[7]);
				OptionDialog.imageList.Images.Add("qtg16", Graphic.SelectValueByMaxScaling<Bitmap>(Resources_Image.overlayQTG_16, Resources_Image.overlayQTG_64));
				OptionDialog.imageList.Images.Add("play", OptionDialog.imageStrip[14]);
			}
		}

		void SetButtonImages()
		{
			Bitmap image = OptionDialog.imageStripFileOps[4];
			this.btnNoCpatureRemove.Image = image;
			this.btnRemoveEvent01.Image = image;
			this.btnRemoveEvent02.Image = image;
			this.btnRemoveEvent03.Image = image;
			this.btnRemoveEvent04.Image = image;
			this.btnRemoveEvent05.Image = image;
			this.btnViewColorRemoveItem.Image = image;
			this.btnRemoveCommand.Image = image;
			this.btnPreviewRemoveExt.Image = image;
			Bitmap image2 = OptionDialog.imageStripFileOps[7];
			this.btnNoCaptureBrowse.Image = image2;
			this.btnAddUserEvent00.Image = image2;
			this.btnAddUserEvent01.Image = image2;
			this.btnAddUserEvent03.Image = image2;
			this.btnAddUserEvent04.Image = image2;
			this.btnAddUserEvent05.Image = image2;
			this.btnAddUserEvent06.Image = image2;
			this.btnAddUserEvent02.Image = image2;
			this.btnAddUserEventFolderView00.Image = image2;
			this.btnAddUserEventFolderView01.Image = image2;
			this.btnAddUserEventFolderView02.Image = image2;
			this.btnAddUserEventFolderView03.Image = image2;
			this.btnAddUserEventFolderViewEnter.Image = image2;
			this.btnAddUserEvent07.Image = image2;
			this.btnAddUserEvent08.Image = image2;
			this.btnAddUserEvent09.Image = image2;
			this.btnAddUserEvent10.Image = image2;
			this.btnAddUserEvent11.Image = image2;
			this.btnAddUserEvent12.Image = image2;
			this.btnAddUserEvent13.Image = image2;
			this.btnAddUserEvent14.Image = image2;
			this.btnAddUserEvent15.Image = image2;
			this.btnAddUserEvent16.Image = image2;
			this.btnAddUserEvent17.Image = image2;
			this.btnAddUserEventSubFolder00.Image = image2;
			this.btnAddUserEventSubFolder01.Image = image2;
			this.btnAddEvent01.Image = image2;
			this.btnAddEvent02.Image = image2;
			this.btnAddEvent03.Image = image2;
			this.btnAddEvent04.Image = image2;
			this.btnAddEvent05.Image = image2;
			this.btnViewColorAddItem.Image = image2;
			this.btnCreateCommand.Image = image2;
			this.btnPreviewAddExt.Image = image2;
			ImageStrip imageStrip = this.imageStripCache[Graphic.SelectValueByScaling<ImageStripKey>(base.Scaling, ImageStripKey.Arrow96, ImageStripKey.Arrow120, ImageStripKey.Arrow144)];
			this.btnViewColorDown.Image = imageStrip[1];
			this.btnDownGroup.Image = imageStrip[1];
			this.btnDownApplication.Image = imageStrip[1];
			this.btnViewColorUp.Image = imageStrip[3];
			this.btnUpGroup.Image = imageStrip[3];
			this.btnUpApplication.Image = imageStrip[3];
			Bitmap image3 = OptionDialog.imageStrip[18];
			this.btnDownloadCommandBarImage.Image = image3;
			this.btnDownloadTabSkin.Image = image3;
			this.btnDownloadDesktopSkin.Image = image3;
			this.btnOpenLngFileDwnldr.Image = image3;
			this.btnCreateQTGFile.Image = OptionDialog.imageList.Images["qtg16"];
			this.btnAddApplicationFolder.Image = OptionDialog.imageList.Images["folder"];
			this.btnTestPlayNavigationSound.Image = (this.btnPlayCopy.Image = (this.btnPlayCut.Image = (this.btnPlayPaste.Image = (this.btnPlayDelete.Image = (this.btnPlayFinished.Image = OptionDialog.imageList.Images["play"])))));
			this.chb3rdPartyPlugin.Image = Graphic.LoadIconFromResource("\"%SystemRoot%\\system32\\SHELL32.dll\", 233").ToBitmap();
		}

		void Localize()
		{
			this.lblVer.Text = "QTTabBar ver " + QEnvironment.CurrentVersion.Major.ToString() + ((QEnvironment.Revision > 0) ? (" rev " + QEnvironment.Revision.ToString()) : string.Empty);
			if (QEnvironment.BetaRevision > 0)
			{
				QLinkLabel qlinkLabel = this.lblVer;
				qlinkLabel.Text = qlinkLabel.Text + " Beta " + QEnvironment.BetaRevision.ToString();
			}
			this.optionControl.Localize(StringResources.Option.OptionGenre, StringResources.Option._Option[5]);
			this.btnOK.Text = StringResources.Dialogs.Buttons[0];
			this.btnCancel.Text = StringResources.Dialogs.Buttons[1];
			this.btnApply.Text = StringResources.Dialogs.Buttons[2];
			this.Text = StringResources.Option._Option[0];
			this.cgShowTooltip.Text = StringResources.Option.General[0];
			this.chbDetailTooltip.Text = StringResources.Option.General[1];
			this.gpLanguageFile.Text = StringResources.Option.General[6];
			this.btnOpenLngFileDwnldr.Text = StringResources.Option.General[9];
			this.btnEditLangFile.Text = StringResources.Option.General[10];
			this.gpUpdate.Text = StringResources.Option.General[11];
			this.chbUpdateCheck.Text = StringResources.Option.General[12];
			this.chbUpdateCheckNoBeta.Text = StringResources.Option.General[13];
			this.btnUpdateCheck.Text = StringResources.Option.General[14];
			this.gpManageSettings.Text = StringResources.Option.General[15];
			this.gbNetworkTimeout.Text = StringResources.Option.General[16];
			this.lnResolverLongTimeout.LabelText = StringResources.Option.General[17];
			this.chbWaitNetworkTimeout.Text = StringResources.Option.General[18];
			this.btnExportSettings.Text = StringResources.Option.Miscs[3];
			this.btnImportSettings.Text = StringResources.Option.Miscs[13];
			this.cgRecentTab.Text = StringResources.Option.History[0];
			this.lnRecentTab.LabelText = StringResources.Option.History[1];
			this.lcRecentTabWhen.LabelText = StringResources.Option.History[2];
			ComboBox.ObjectCollection items = this.lcRecentTabWhen.Items;
			object[] items2 = new string[]
			{
				StringResources.Option.History[8],
				StringResources.Option.History[9],
				StringResources.Option.History[10],
				StringResources.Option.History[11]
			};
			items.AddRange(items2);
			this.chbRecentTabAllowDuplication.Text = StringResources.Option.History[12];
			this.chbRecentTabClearOnLogoff.Text = StringResources.Option.History[3];
			this.cgRecentFile.Text = StringResources.Option.History[4];
			this.lnRecentFile.LabelText = StringResources.Option.History[1];
			this.chbRecentFile_AppMenu.Text = StringResources.Option.History[5];
			this.chbRecentFile_AppArgs.Text = StringResources.Option.History[6];
			this.lnRecentFile_Exe.LabelText = StringResources.Option.History[7];
			this.chbRecentFileClearOnLogoff.Text = StringResources.Option.History[3];
			this.btnClearRecentTab.Text = StringResources.Dialogs.Buttons[8];
			this.btnClearRecentFile.Text = StringResources.Dialogs.Buttons[8];
			this.chbRecentTabOrder.Text = (this.chbRecentFileOrder.Text = StringResources.Option.History[13]);
			this.lcNewtabLoc.LabelText = StringResources.Option.Tab[0];
			ComboBox.ObjectCollection items3 = this.lcNewtabLoc.Items;
			items2 = new string[]
			{
				StringResources.Option.Tab[18],
				StringResources.Option.Tab[19],
				StringResources.Option.Tab[20],
				StringResources.Option.Tab[21]
			};
			items3.AddRange(items2);
			this.lcNextActiveTabOnClose.LabelText = StringResources.Option.Tab[1];
			ComboBox.ObjectCollection items4 = this.lcNextActiveTabOnClose.Items;
			items2 = new string[]
			{
				StringResources.Option.Tab[18],
				StringResources.Option.Tab[19],
				StringResources.Option.Tab[20],
				StringResources.Option.Tab[21],
				StringResources.Option.Tab[22]
			};
			items4.AddRange(items2);
			this.lcMultiRows.LabelText = StringResources.Option.Tab[2];
			ComboBox.ObjectCollection items5 = this.lcMultiRows.Items;
			items2 = new string[]
			{
				StringResources.Option.Tab[23],
				StringResources.Option.Tab[24],
				StringResources.Option.Tab[25]
			};
			items5.AddRange(items2);
			this.cbcTabs.DataSource = new string[]
			{
				StringResources.Option.Tab[8],
				StringResources.Option.Tab[9],
				StringResources.Option.Tab[11],
				StringResources.Option.Tab[12],
				StringResources.Option.Tab[13],
				StringResources.Option.Tab[14],
				StringResources.Option.Tab[57],
				StringResources.Option.Tab[15],
				StringResources.Option.Tab[45],
				StringResources.Option.Tab[54],
				StringResources.Option.Tab[58]
			};
			this.lnTabAnimationFactor.LabelText = StringResources.Option.Tab[17];
			this.tabPageTab1.Text = StringResources.Option.Tab[55];
			this.tabPageTab2.Text = StringResources.Option.Tab[56];
			this.cgTabCloseButton.Text = StringResources.Option.Tab[32];
			this.cbcTabCloseButtons.DataSource = new string[]
			{
				StringResources.Option.Tab[33],
				StringResources.Option.Tab[34]
			};
			this.cgTabFolderIcon.Text = StringResources.Option.Tab[35];
			this.cbcTabIcons.DataSource = new string[]
			{
				StringResources.Option.Tab[36],
				StringResources.Option.Tab[37],
				StringResources.Option.Tab[38]
			};
			this.gpLockedTabBehaviour.Text = StringResources.Option.Tab[39];
			this.cbcLockedTabBehaviors.DataSource = new string[]
			{
				StringResources.Option.Tab[40],
				StringResources.Option.Tab[41],
				StringResources.Option.Tab[42]
			};
			this.cgTabSwitcher.Text = StringResources.Option.Tab[43];
			this.chbTabSwitcherAero.Text = StringResources.Option.Tab[44];
			this.lnTabSwitchItem.LabelText = StringResources.Option.Tab[52];
			this.cgTabAsDragSource.Text = StringResources.Option.Tab[46];
			this.lblTabDDSourceExplanation.Text = StringResources.Option.Tab[53];
			this.rbTabDragSourceAsFolder.Text = StringResources.Option.Tab[47];
			this.rbTabDragSourceAsTab.Text = StringResources.Option.Tab[48];
			this.cgTabAsDropTarget.Text = StringResources.Option.Tab[5];
			this.lcDefaultDragEffect.LabelText = StringResources.Option.Tab[4];
			ComboBox.ObjectCollection items6 = this.lcDefaultDragEffect.Items;
			items2 = new string[]
			{
				StringResources.Option.Tab[28],
				StringResources.Option.Tab[29],
				StringResources.Option.Tab[30],
				StringResources.Option.Tab[31]
			};
			items6.AddRange(items2);
			this.lcDragHoverAction.LabelText = StringResources.Option.Tab[3];
			ComboBox.ObjectCollection items7 = this.lcDragHoverAction.Items;
			items2 = new string[]
			{
				StringResources.Option.Tab[26],
				StringResources.Option.Tab[27],
				StringResources.Option._Option[1]
			};
			items7.AddRange(items2);
			this.lnTabDragHoverChangeDelay.LabelText = StringResources.Option.Tab[16];
			this.chbTabAcceptsFromTabInTheBar.Text = StringResources.Option.Tab[49];
			this.cgBarAsDropTarget.Text = StringResources.Option.Tab[50];
			this.chbBarAcceptsFromTabInTheBar.Text = StringResources.Option.Tab[51];
			this.chbAllowDuplicationOnBar.Text = StringResources.Option.Tab[10];
			this.tabPageWindow1.Text = StringResources.Option.Tab[55];
			this.tabPageWindow2.Text = StringResources.Option.Window[27];
			this.cbcWindow.DataSource = new string[]
			{
				StringResources.Option.Window[13],
				StringResources.Option.Window[1],
				StringResources.Option.Window[2],
				StringResources.Option.Window[3],
				StringResources.Option.Window[4],
				StringResources.Option.Window[7]
			};
			this.cgRestoreTabInNewWnd.Text = StringResources.Option.Window[8];
			this.cbcRestoreTabs.DataSource = new string[]
			{
				StringResources.Option.Window[9],
				StringResources.Option.Window[10]
			};
			this.cgDefaultTab.Text = StringResources.Option.Window[11];
			this.chbDoNotCloseDefaultTab.Text = StringResources.Option.Window[12];
			this.lcFocusOnStartup.LabelText = StringResources.Option.Window[17];
			ComboBox.ObjectCollection items8 = this.lcFocusOnStartup.Items;
			items2 = new string[]
			{
				StringResources.Option._Option[1],
				StringResources.Option.Window[18],
				StringResources.Option.Window[19],
				StringResources.Option.Window[20],
				StringResources.Option.ExtraView[0],
				StringResources.Option.ExtraView[1]
			};
			items8.AddRange(items2);
			this.cgbCapturing.Text = StringResources.Option.Window[0];
			this.cbcCapturing.DataSource = new string[]
			{
				StringResources.Option.Window[15],
				StringResources.Option.Window[16],
				StringResources.Option.Window[14],
				StringResources.Option.Window[28]
			};
			this.lcCaptorView.LabelText = StringResources.Option.Window[26];
			ComboBox.ObjectCollection items9 = this.lcCaptorView.Items;
			items2 = new string[]
			{
				StringResources.Option._Option[2],
				StringResources.Option.ExtraView[0],
				StringResources.Option.ExtraView[1]
			};
			items9.AddRange(items2);
			this.lblNoCapture.Text = StringResources.Option.Window[24];
			this.clmNoCapturePath.Text = StringResources.Option.Window[25];
			this.lcCapturingInVirtualDesktop.LabelText = StringResources.Option.Window[29];
			ComboBox.ObjectCollection items10 = this.lcCapturingInVirtualDesktop.Items;
			items2 = new string[]
			{
				StringResources.Option.Window[30],
				StringResources.Option.Window[31],
				StringResources.Option.Window[32]
			};
			items10.AddRange(items2);
			this.interactiveEventComboBoxes = new LabeledComboBox[]
			{
				this.lcTabClick,
				this.lcTabDoubleClick,
				this.lcTabMiddleClick,
				this.lcTabRightClick,
				this.lcTabBarDoubleClick,
				this.lcTabBarMiddleClick,
				this.lcTabBarRightClick,
				this.lcTreeClicked,
				this.lcTreeMiddleClicked,
				this.lcTreeEnterKeyDown,
				this.lcBreadcrumbClicked,
				this.lcBreadcrumbMiddleClicked,
				this.lcVersatileBarClick,
				this.lcVersatileBarMiddleClicked,
				this.lcWndCloseButton,
				this.lcJumpListClose,
				this.lcGroupMenuItem,
				this.lcGroupMenuItemMiddle,
				this.lcViewIconDoubleClick,
				this.lcViewIconMiddleClicked,
				this.lcViewDoubleClicked,
				this.lcViewMiddleClicked,
				this.lcEventSubFolderMenu,
				this.lcEventSubFolderMenuMiddle,
				this.lcViewEnterKey,
				this.lcTabPlusButtonClick,
				this.lcViewFileIconMiddleClicked
			};
			this.interactiveEventButtons = new Button[]
			{
				this.btnAddUserEvent00,
				this.btnAddUserEvent01,
				this.btnAddUserEvent02,
				this.btnAddUserEvent03,
				this.btnAddUserEvent04,
				this.btnAddUserEvent05,
				this.btnAddUserEvent06,
				this.btnAddUserEvent07,
				this.btnAddUserEvent08,
				this.btnAddUserEvent09,
				this.btnAddUserEvent10,
				this.btnAddUserEvent11,
				this.btnAddUserEvent12,
				this.btnAddUserEvent13,
				this.btnAddUserEvent14,
				this.btnAddUserEvent15,
				this.btnAddUserEvent16,
				this.btnAddUserEvent17,
				this.btnAddUserEventFolderView00,
				this.btnAddUserEventFolderView01,
				this.btnAddUserEventFolderView02,
				this.btnAddUserEventFolderView03,
				this.btnAddUserEventSubFolder00,
				this.btnAddUserEventSubFolder01,
				this.btnAddUserEventFolderViewEnter,
				this.btnAddUserEventPlusBtn,
				this.btnAddEventToFileIconMiddleClicked
			};
			this.defaultEventButtons = new Button[]
			{
				this.btnAddEvent01,
				this.btnAddEvent02,
				this.btnAddEvent03,
				this.btnAddEvent04,
				this.btnAddEvent05
			};
			this.defaultEventRemoveButtons = new Button[]
			{
				this.btnRemoveEvent01,
				this.btnRemoveEvent02,
				this.btnRemoveEvent03,
				this.btnRemoveEvent04,
				this.btnRemoveEvent05
			};
			this.defaultEventLabels = new Label[]
			{
				this.lblUserEventNavCom,
				this.lblUserEventNavFail,
				this.lblUserEventWndOpened,
				this.lblUserEventClosing,
				this.lblUserEventTabChanged
			};
			this.lblInteractiveEventExpl.Text = StringResources.Option.Event[0];
			this.lblEventExpl.Text = StringResources.Option.Event[1];
			this.tpInteractiveEvents.Text = StringResources.Option.Event[2];
			this.tpEvents.Text = StringResources.Option.Event[3];
			string[] array = new string[]
			{
				StringResources.Option.EventActions[0],
				StringResources.Option.EventActions[1],
				StringResources.Option.EventActions[2],
				StringResources.Option.EventActions[3],
				StringResources.Option.EventActions[4],
				StringResources.Option.EventActions[5],
				StringResources.Option.EventActions[6],
				StringResources.Option.EventActions[7],
				StringResources.Option.EventActions[8],
				StringResources.Option.EventActions[9],
				StringResources.Option.EventActions[10],
				StringResources.Option.EventActions[11],
				StringResources.Option.EventActions[12],
				StringResources.Option.EventActions[13],
				StringResources.Option.EventActions[14],
				StringResources.Option.EventActions[51],
				StringResources.Option.EventActions[52],
				StringResources.Option.EventActions[53],
				StringResources.Option.EventActions[54],
				StringResources.Option.EventActions[55],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			string[] array2 = new string[]
			{
				StringResources.Option.EventActions[0],
				StringResources.Option.EventActions[1],
				StringResources.Option.EventActions[2],
				StringResources.Option.EventActions[3],
				StringResources.Option.EventActions[4],
				StringResources.Option.EventActions[5],
				StringResources.Option.EventActions[6],
				StringResources.Option.EventActions[7],
				StringResources.Option.EventActions[8],
				StringResources.Option.EventActions[12],
				StringResources.Option.EventActions[13],
				StringResources.Option.EventActions[14],
				StringResources.Option.EventActions[51],
				StringResources.Option.EventActions[52],
				StringResources.Option.EventActions[53],
				StringResources.Option.EventActions[54],
				StringResources.Option.EventActions[55],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			string[] array3 = new string[]
			{
				StringResources.Option.EventActions[1],
				StringResources.Option.EventActions[15],
				StringResources.Option.EventActions[16],
				StringResources.Option.EventActions[17],
				StringResources.Option.EventActions[3],
				StringResources.Option.EventActions[18],
				StringResources.Option.EventActions[19],
				StringResources.Option.EventActions[20],
				StringResources.Option.EventActions[21],
				StringResources.Option.EventActions[22],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			string[] array4 = new string[]
			{
				StringResources.Option.EventActions[23],
				StringResources.Option.EventActions[24],
				StringResources.Option.EventActions[25],
				StringResources.Option.EventActions[26],
				StringResources.Option.EventActions[27],
				StringResources.Option.EventActions[28],
				StringResources.Option.EventActions[29],
				StringResources.Option.EventActions[30],
				StringResources.Option.EventActions[31],
				StringResources.Option.EventActions[32],
				StringResources.Option.EventActions[33],
				StringResources.Option.EventActions[34],
				StringResources.Option.EventActions[4],
				StringResources.Option.EventActions[38],
				StringResources.Option.EventActions[39],
				StringResources.Option.EventActions[49],
				StringResources.Option.EventActions[7],
				StringResources.Option.EventActions[6],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			string[] array5 = new string[]
			{
				StringResources.Option.EventActions[23],
				StringResources.Option.EventActions[24],
				StringResources.Option.EventActions[25],
				StringResources.Option.EventActions[26],
				StringResources.Option.EventActions[27],
				StringResources.Option.EventActions[28],
				StringResources.Option.EventActions[29],
				StringResources.Option.EventActions[30],
				StringResources.Option.EventActions[31],
				StringResources.Option.EventActions[32],
				StringResources.Option.EventActions[33],
				StringResources.Option.EventActions[34],
				StringResources.Option.EventActions[4],
				StringResources.Option.EventActions[38],
				StringResources.Option.EventActions[39],
				StringResources.Option.EventActions[49],
				StringResources.Option.EventActions[7],
				StringResources.Option.EventActions[6],
				StringResources.Option.EventActions[57],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			string[] array6 = new string[]
			{
				StringResources.Option.EventActions[38],
				StringResources.Option.EventActions[39],
				StringResources.Option.EventActions[7],
				StringResources.Option.EventActions[6],
				StringResources.Option.EventActions[57],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			string[] array7 = new string[]
			{
				StringResources.Option.FolderView[24],
				StringResources.Option.FolderView[25],
				StringResources.Option.FolderView[20],
				StringResources.Option.FolderView[26],
				StringResources.Option.FolderView[27],
				StringResources.Option.FolderView[28],
				StringResources.Option.FolderView[23],
				StringResources.Option.FolderView[29],
				StringResources.Option.FolderView[30],
				StringResources.Option.FolderView[31],
				StringResources.Option.FolderView[32],
				StringResources.Option.FolderView[33],
				StringResources.Option.FolderView[34],
				StringResources.Option.FolderView[35],
				StringResources.Option.FolderView[36],
				StringResources.Option.FolderView[37],
				StringResources.Option.FolderView[38],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			string[] array8 = new string[]
			{
				StringResources.Option.EventActions[23],
				StringResources.Option.EventActions[24],
				StringResources.Option.EventActions[25],
				StringResources.Option.EventActions[26],
				StringResources.Option.EventActions[27],
				StringResources.Option.EventActions[28],
				StringResources.Option.EventActions[29],
				StringResources.Option.EventActions[30],
				StringResources.Option.EventActions[31],
				StringResources.Option.EventActions[35],
				StringResources.Option.EventActions[36],
				StringResources.Option.EventActions[37],
				StringResources.Option.EventActions[4],
				StringResources.Option.EventActions[49],
				StringResources.Option.EventActions[7],
				StringResources.Option.EventActions[6],
				StringResources.Option.EventActions[56],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			string[] array9 = new string[]
			{
				StringResources.Option.EventActions[23],
				StringResources.Option.EventActions[24],
				StringResources.Option.EventActions[25],
				StringResources.Option.EventActions[26],
				StringResources.Option.EventActions[27],
				StringResources.Option.EventActions[28],
				StringResources.Option.EventActions[29],
				StringResources.Option.EventActions[30],
				StringResources.Option.EventActions[31],
				StringResources.Option.EventActions[32],
				StringResources.Option.EventActions[33],
				StringResources.Option.EventActions[34],
				StringResources.Option.EventActions[4],
				StringResources.Option.EventActions[7],
				StringResources.Option.EventActions[6],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			string[] array10 = new string[]
			{
				StringResources.Option.EventActions[23],
				StringResources.Option.EventActions[24],
				StringResources.Option.EventActions[25],
				StringResources.Option.EventActions[26],
				StringResources.Option.EventActions[27],
				StringResources.Option.EventActions[28],
				StringResources.Option.EventActions[29],
				StringResources.Option.EventActions[30],
				StringResources.Option.EventActions[31],
				StringResources.Option.EventActions[35],
				StringResources.Option.EventActions[36],
				StringResources.Option.EventActions[37],
				StringResources.Option.EventActions[4],
				StringResources.Option.EventActions[7],
				StringResources.Option.EventActions[6],
				StringResources.Option.EventActions[40],
				StringResources.Option._Option[1]
			};
			string[] array11 = new string[]
			{
				StringResources.Option.EventActions[41],
				StringResources.Option.EventActions[20],
				StringResources.Option.EventActions[42],
				StringResources.Option.EventActions[16],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			string[] array12 = new string[]
			{
				StringResources.Option.EventActions[43],
				StringResources.Option.EventActions[44],
				StringResources.Option.EventActions[45],
				StringResources.Option.EventActions[26],
				StringResources.Option.EventActions[27],
				StringResources.Option.EventActions[46],
				StringResources.Option.EventActions[29],
				StringResources.Option.EventActions[30],
				StringResources.Option.EventActions[47],
				StringResources.Option.EventActions[32],
				StringResources.Option.EventActions[33],
				StringResources.Option.EventActions[48],
				StringResources.Option.EventActions[4],
				StringResources.Option._Option[1]
			};
			string[] array13 = new string[]
			{
				StringResources.Option.EventActions[23],
				StringResources.Option.EventActions[24],
				StringResources.Option.EventActions[25],
				StringResources.Option.EventActions[26],
				StringResources.Option.EventActions[27],
				StringResources.Option.EventActions[28],
				StringResources.Option.EventActions[29],
				StringResources.Option.EventActions[30],
				StringResources.Option.EventActions[31],
				StringResources.Option.EventActions[32],
				StringResources.Option.EventActions[33],
				StringResources.Option.EventActions[34],
				StringResources.Option.EventActions[4],
				StringResources.Option.EventActions[38],
				StringResources.Option.EventActions[39],
				StringResources.Option.EventActions[49],
				StringResources.Option.EventActions[7],
				StringResources.Option.EventActions[6],
				StringResources.Option._Option[1]
			};
			string[] array14 = new string[]
			{
				StringResources.Option.EventActions[15],
				StringResources.Option.EventActions[58],
				StringResources.Option.EventActions[59],
				StringResources.Option.EventActions[60],
				StringResources.Option.EventActions[21],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			string[][] array15 = new string[][]
			{
				array,
				array2,
				array,
				array,
				array3,
				array3,
				array3,
				array8,
				array8,
				array8,
				array9,
				array9,
				array10,
				array10,
				array11,
				array11,
				array12,
				array12,
				array4,
				array5,
				array7,
				array7,
				array13,
				array13,
				array4,
				array14,
				array6
			};
			for (int i = 0; i < this.interactiveEventComboBoxes.Length; i++)
			{
				this.interactiveEventComboBoxes[i].LabelText = StringResources.Option.EventSource[i];
				ComboBox.ObjectCollection items11 = this.interactiveEventComboBoxes[i].Items;
				items2 = array15[i];
				items11.AddRange(items2);
			}
			this.gbEventTab.Text = StringResources.Option.Event[4];
			this.gbEventView.Text = StringResources.Option.Event[5];
			this.gbEventTree.Text = StringResources.Option.Event[6];
			this.gbEventAddressbar.Text = StringResources.Option.Event[7];
			this.gbEventCommand.Text = StringResources.Option.Event[8];
			this.gbEventWindow.Text = StringResources.Option.Event[9];
			this.gbEventGroupMenu.Text = StringResources.Option.Event[10];
			this.lblEventNavComp.Text = StringResources.Option.Event[11];
			this.lblEventNavFail.Text = StringResources.Option.Event[12];
			this.lblEventWndOpened.Text = StringResources.Option.Event[13];
			this.lblEventWndClosing.Text = StringResources.Option.Event[14];
			this.gbEventSubFolderMenu.Text = StringResources.Option.Event[15];
			this.chbEventIncludeSelViewMdlClick.Text = StringResources.Option.Event[16];
			this.lblEventTabChanged.Text = StringResources.Option.Event[18];
			this.lcNavigationButton.LabelText = StringResources.Option.General[5];
			ComboBox.ObjectCollection items12 = this.lcNavigationButton.Items;
			items2 = new string[]
			{
				StringResources.Option.General[7],
				StringResources.Option.General[8],
				StringResources.Option._Option[1]
			};
			items12.AddRange(items2);
			this.cbcToolbarOptions.DataSource = new string[]
			{
				StringResources.Option.Toolbar[6],
				StringResources.Option.Toolbar[9]
			};
			this.gbShrinkToolbar.Text = StringResources.Option.Toolbar[0];
			this.cbcAutoShrinkToolbars.DataSource = new string[]
			{
				StringResources.Global.Toolbar[2],
				StringResources.Global.Toolbar[3],
				StringResources.Global.Toolbar[4],
				StringResources.Global.Toolbar[5],
				StringResources.Global.Toolbar[6]
			};
			this.cbcAutoShrinkOnSoleTab.DataSource = new string[]
			{
				StringResources.Option.Toolbar[7],
				StringResources.Option.Toolbar[7]
			};
			this.cbcShrinkToolbarOpts.DataSource = new string[]
			{
				StringResources.Option.Toolbar[1],
				StringResources.Option.Toolbar[2],
				StringResources.Option.Toolbar[3]
			};
			this.lnToolbarAutoHideDelay.LabelText = StringResources.Option.Toolbar[4];
			this.lnToolbarAutoExpandDelay.LabelText = StringResources.Option.Toolbar[5];
			this.gbTabbarPriority.Text = StringResources.Option.Toolbar[8];
			this.rbTopTabbarPriority.Text = StringResources.Global.Toolbar[2];
			this.rbBottomTabbarPriority.Text = StringResources.Global.Toolbar[3];
			this.cbcFolderView.DataSource = new string[]
			{
				StringResources.Option.FolderView[0],
				StringResources.Option.FolderView[1],
				StringResources.Option.FolderView[2],
				StringResources.Option.FolderView[3],
				StringResources.Option.FolderView[6],
				StringResources.Option.General[3],
				StringResources.Option.General[4],
				StringResources.Option.FolderView[107]
			};
			this.tabPageFolderView1.Text = StringResources.Option.FolderView[74];
			this.tabPageShellExt.Text = StringResources.Option.FolderView[76];
			this.gbQTTabBarCommands.Text = StringResources.Option.FolderView[77];
			this.cbcQTTabBarCommands.DataSource = new string[]
			{
				StringResources.Option.FolderView[78],
				StringResources.Option.FolderView[79]
			};
			this.gbFolderVerbs.Text = StringResources.Option.FolderView[80];
			this.lblFolderVerbs.Text = StringResources.Option.FolderView[81];
			this.cbFolderVerbs.Text = StringResources.Option.FolderView[82];
			this.cgViewBaseBackColor.Text = StringResources.Option.FolderView[67];
			this.lblViewBGActive.Text = StringResources.Option.FolderView[84];
			this.lblViewBGInactive.Text = StringResources.Option.FolderView[85];
			this.cgViewBaseForeColor.Text = StringResources.Option.FolderView[86];
			this.lblViewTextActive.Text = StringResources.Option.FolderView[84];
			this.lblViewTextInactive.Text = StringResources.Option.FolderView[85];
			this.cgViewBorderColors.Text = StringResources.Option.FolderView[89];
			this.lblViewBorderActive.Text = StringResources.Option.FolderView[84];
			this.lblViewBorderInactive.Text = StringResources.Option.FolderView[85];
			this.cgViewIncrementalSearch.Text = StringResources.Option.FolderView[90];
			this.cbcIncrementalSearch.DataSource = new string[]
			{
				StringResources.Option.FolderView[91],
				StringResources.Option.FolderView[94]
			};
			this.lnIncrementaSearch.LabelText = StringResources.Option.FolderView[92];
			this.lblIncrementalSearch.Text = StringResources.Option.FolderView[93];
			this.lblComptiView.Text = StringResources.Option.OptionTooltip[14];
			this.cgCompatListView.Text = StringResources.Option.FolderView[10];
			this.cbcCompatListView.DataSource = new string[]
			{
				StringResources.Option.FolderView[11],
				StringResources.Option.FolderView[12],
				StringResources.Option.FolderView[13],
				StringResources.Option.FolderView[98]
			};
			this.lnViewColWidthForList.LabelText = StringResources.Option.FolderView[14];
			this.cgCmptblVwSelClmnBg.Text = StringResources.Option.FolderView[68];
			this.cbcSelectedColumnColor.DataSource = new string[]
			{
				StringResources.Option.FolderView[69],
				StringResources.Option.FolderView[95],
				StringResources.Option.FolderView[99]
			};
			this.lblSelClmnLuminosity.Text = StringResources.Option.FolderView[104] + " : " + Config.SelectedColumnAccentColorLuminosity.ToString();
			this.btnColorViewBGActive.Text = StringResources.Option._Option[6];
			this.btnColorViewBGInactive.Text = StringResources.Option._Option[6];
			this.btnColorViewTextActive.Text = StringResources.Option._Option[6];
			this.btnColorViewTextInactive.Text = StringResources.Option._Option[6];
			this.btnColorChooseCmptblVwSelClmnBg.Text = StringResources.Option._Option[6];
			this.cgCmptblVwExtColors.Text = StringResources.Option.FolderView[39];
			this.cbcCustomColorOpt.DataSource = new string[]
			{
				StringResources.Option.FolderView[40],
				StringResources.Option.FolderView[41],
				StringResources.Option.FolderView[83]
			};
			this.clmnViewColorLV.Text = StringResources.Option.FolderView[42];
			this.clmnViewColorCnd.Text = StringResources.Option.FolderView[43];
			this.lblViewExAddPathOrExt.Text = StringResources.Option.FolderView[44];
			this.cgViewForeColor.Text = StringResources.Option.FolderView[47];
			this.cgViewBackColor.Text = StringResources.Option.FolderView[48];
			this.btnChooseViewExtColorFore.Text = StringResources.Option._Option[6];
			this.btnChooseViewExtColorBack.Text = StringResources.Option._Option[6];
			this.lblViewExtColorConditions.Text = StringResources.Option.FolderView[43];
			this.gpViewColorTypes.Text = StringResources.Option.FolderView[49];
			this.gpViewColorLines.Text = StringResources.Option.FolderView[50];
			this.gpViewColorViews.Text = StringResources.Option.FolderView[51];
			this.gpViewColorPath.Text = StringResources.Option.FolderView[52];
			this.gpViewColorLocation.Text = StringResources.Option.FolderView[57];
			this.btnViewColorsDefaultStripes.Text = StringResources.Option.FolderView[71];
			this.cbcViewColorTypes.DataSource = new string[]
			{
				ViewColorManager.LocalizedStrings[0],
				ViewColorManager.LocalizedStrings[1],
				ViewColorManager.LocalizedStrings[2]
			};
			this.cbcViewColorViews.DataSource = new string[]
			{
				ViewColorManager.LocalizedStrings[3],
				ViewColorManager.LocalizedStrings[4],
				ViewColorManager.LocalizedStrings[5],
				ViewColorManager.LocalizedStrings[6],
				ViewColorManager.LocalizedStrings[7],
				ViewColorManager.LocalizedStrings[8]
			};
			this.rbColorLineCondOdd.Text = ViewColorManager.LocalizedStrings[9];
			this.rbColorLineCondEven.Text = ViewColorManager.LocalizedStrings[10];
			this.cbcViewColorSubject.DataSource = new string[]
			{
				ViewColorManager.LocalizedStrings[11],
				ViewColorManager.LocalizedStrings[12]
			};
			this.cbcViewColorLocation.DataSource = new string[]
			{
				ViewColorManager.LocalizedStrings[13],
				ViewColorManager.LocalizedStrings[14],
				ViewColorManager.LocalizedStrings[15]
			};
			this.tabPageCmptblVw1.Text = StringResources.Option.FolderView[74];
			this.tabPageCmptblVw2.Text = StringResources.Option.FolderView[75];
			this.tabPageCmptblVw3.Text = StringResources.Option.FolderView[87];
			this.lblWatermarkFolderType.Text = StringResources.Option.FolderView[88];
			this.lblWatermark_Def.Text = StringResources.LoadIndirectString("@shell32.dll,-29990", "General items", true);
			this.lblWatermark_Doc.Text = StringResources.LoadIndirectString("@shell32.dll,-29984", "Documents", true);
			this.lblWatermark_Pct.Text = StringResources.LoadIndirectString("@shell32.dll,-29998", "Pictures", true);
			this.lblWatermark_Msc.Text = StringResources.LoadIndirectString("@shell32.dll,-30000", "Music", true);
			this.lblWatermark_Mov.Text = StringResources.LoadIndirectString("@shell32.dll,-29999", "Videos", true);
			this.btnDynamicColorFore.Text = (this.btnDynamicColorBack.Text = StringResources.Option.FolderView[100]);
			this.rbPriority2ndView.Text = StringResources.Option.ExtraView[0];
			this.rbPriority3rdView.Text = StringResources.Option.ExtraView[1];
			this.gbExtraViewPriority.Text = StringResources.Option.ExtraView[2];
			this.gbExtraViewLeft.Text = StringResources.Option.ExtraView[1];
			this.gbExtraViewBottom.Text = StringResources.Option.ExtraView[0];
			this.cbcExtraViewLeft.DataSource = new string[]
			{
				StringResources.Option.ExtraView[19],
				StringResources.Option.ExtraView[3],
				StringResources.Option.ExtraView[4],
				StringResources.Option.ExtraView[6],
				StringResources.Option.ExtraView[14],
				StringResources.Option.ExtraView[15]
			};
			this.cbcExtraViewBottom.DataSource = new string[]
			{
				StringResources.Option.ExtraView[19],
				StringResources.Option.ExtraView[3],
				StringResources.Option.ExtraView[4],
				StringResources.Option.ExtraView[6],
				StringResources.Option.ExtraView[14],
				StringResources.Option.ExtraView[15]
			};
			this.lcExtraViewAddressBarLeft.LabelText = StringResources.Option.ExtraView[7];
			ComboBox.ObjectCollection items13 = this.lcExtraViewAddressBarLeft.Items;
			items2 = new string[]
			{
				StringResources.Option.ExtraView[9],
				StringResources.Option.ExtraView[10],
				StringResources.Option._Option[1]
			};
			items13.AddRange(items2);
			this.lcExtraViewAddressBarBottom.LabelText = StringResources.Option.ExtraView[7];
			ComboBox.ObjectCollection items14 = this.lcExtraViewAddressBarBottom.Items;
			items2 = new string[]
			{
				StringResources.Option.ExtraView[9],
				StringResources.Option.ExtraView[10],
				StringResources.Option._Option[1]
			};
			items14.AddRange(items2);
			this.lcExtraViewNavButtonLeft.LabelText = StringResources.Option.ExtraView[8];
			ComboBox.ObjectCollection items15 = this.lcExtraViewNavButtonLeft.Items;
			items2 = new string[]
			{
				StringResources.Option.ExtraView[12],
				StringResources.Option.ExtraView[11],
				StringResources.Option._Option[1]
			};
			items15.AddRange(items2);
			this.lcExtraViewNavButtonBottom.LabelText = StringResources.Option.ExtraView[8];
			ComboBox.ObjectCollection items16 = this.lcExtraViewNavButtonBottom.Items;
			items2 = new string[]
			{
				StringResources.Option.ExtraView[12],
				StringResources.Option.ExtraView[11],
				StringResources.Option._Option[1]
			};
			items16.AddRange(items2);
			this.cbcExtraViewGeneral.DataSource = new string[]
			{
				StringResources.Option.ExtraView[13],
				StringResources.Option.ExtraView[16],
				StringResources.Option.ExtraView[18]
			};
			this.lcExtraViewTabLocBottom.LabelText = StringResources.Option.ExtraView[5];
			ComboBox.ObjectCollection items17 = this.lcExtraViewTabLocBottom.Items;
			items2 = new string[]
			{
				StringResources.Option.ExtraView[9],
				StringResources.Option.ExtraView[10],
				StringResources.Option._Option[1]
			};
			items17.AddRange(items2);
			this.lcExtraViewTabLocLeft.LabelText = StringResources.Option.ExtraView[5];
			ComboBox.ObjectCollection items18 = this.lcExtraViewTabLocLeft.Items;
			items2 = new string[]
			{
				StringResources.Option.ExtraView[9],
				StringResources.Option.ExtraView[10],
				StringResources.Option._Option[1]
			};
			items18.AddRange(items2);
			this.cbcExtraViewLeftDefault.DataSource = new string[]
			{
				StringResources.Option.ExtraView[17],
				StringResources.Option.Window[12]
			};
			this.cbcExtraViewBottomDefault.DataSource = new string[]
			{
				StringResources.Option.ExtraView[17],
				StringResources.Option.Window[12]
			};
			this.gpTabSize.Text = StringResources.Option.Appearance[0];
			this.lcTabSizeMode.LabelText = StringResources.Option.Appearance[1];
			ComboBox.ObjectCollection items19 = this.lcTabSizeMode.Items;
			items2 = new string[]
			{
				StringResources.Option.Appearance[17],
				StringResources.Option.Appearance[5],
				StringResources.Option.Appearance[18]
			};
			items19.AddRange(items2);
			this.lnTabHeight.LabelText = StringResources.Option.Appearance[2];
			this.lnTabWidth.LabelText = StringResources.Option.Appearance[5];
			this.lnTabWidthMax.LabelText = StringResources.Option.Appearance[3];
			this.lnTabWidthMin.LabelText = StringResources.Option.Appearance[4];
			this.lnTabPadding.LabelText = StringResources.Option.Appearance[47];
			this.gpTabText.Text = StringResources.Option.Appearance[6];
			this.btnChooseTabFont.Text = StringResources.Option.Appearance[7];
			this.btnChooseMenuFont.Text = StringResources.Option.Appearance[7];
			this.lcTabTextAlignment.LabelText = StringResources.Option.Appearance[8];
			ComboBox.ObjectCollection items20 = this.lcTabTextAlignment.Items;
			items2 = new string[]
			{
				StringResources.Option.Appearance[19],
				StringResources.Option.Appearance[20]
			};
			items20.AddRange(items2);
			this.gpTabTextClr.Text = StringResources.Option.Appearance[9];
			this.btnActTxtClr.Text = StringResources.Option.Appearance[10];
			this.btnInactTxtClr.Text = StringResources.Option.Appearance[11];
			this.cgTabShadowClr.Text = StringResources.Option.Appearance[12];
			this.btnShadowAct.Text = StringResources.Option.Appearance[10];
			this.btnShadowIna.Text = StringResources.Option.Appearance[11];
			this.btnTabTextDefault.Text = StringResources.Option._Option[2];
			this.btnMenuFontDefault.Text = StringResources.Option._Option[2];
			this.lnTabTextOffsetX.LabelText = StringResources.Option.Appearance[14];
			this.gbActiveTabFontStyle.Text = StringResources.Option.Appearance[60];
			this.cbcActiveTabFontStyle.DataSource = new string[]
			{
				StringResources.Option.Appearance[61],
				StringResources.Option.Appearance[62],
				StringResources.Option.Appearance[63],
				StringResources.Option.Appearance[64]
			};
			this.gbTabIcon.Text = StringResources.Option.Appearance[65];
			this.lnTabIconOffsetX.LabelText = StringResources.Option.Appearance[66];
			this.gpTabBackGround.Text = StringResources.Option.Appearance[15];
			this.lcTabDrawMode.LabelText = StringResources.Option.Appearance[16];
			ComboBox.ObjectCollection items21 = this.lcTabDrawMode.Items;
			items2 = new string[]
			{
				"Visual Style / GDI",
				"Visual Style / GDI+",
				StringResources.Option.Appearance[22],
				StringResources.Option.Appearance[23]
			};
			items21.AddRange(items2);
			this.lblTabSkinPath.Text = StringResources.Option.Appearance[24];
			this.lblClassicHilight.Text = StringResources.Option.Appearance[25];
			this.btnChooseClassicHiliteColor.Text = StringResources.Option.Appearance[26];
			this.btnDownloadTabSkin.Text = StringResources.Option.Appearance[46];
			this.gbTabCloseButton.Text = StringResources.Option.Appearance[51];
			this.chbTabCloseButtonSkin.Text = StringResources.Option.Appearance[52];
			this.lnTabCloseButtonOffsetX.LabelText = StringResources.Option.Appearance[53];
			this.gbTabLockImage.Text = StringResources.Option.Appearance[57];
			this.chbTabLockSkin.Text = StringResources.Option.Appearance[58];
			this.lnTabLockImageOffsetX.LabelText = StringResources.Option.Appearance[59];
			this.lblSizingMarginExpl.Text = (this.lblDeskTopToolSizingMargin.Text = StringResources.Option._Option[9]);
			this.cgToolBarColor.Text = StringResources.Option.Appearance[28];
			this.cgVerticalBarColor.Text = StringResources.Option.Appearance[29];
			this.cgBottomBarColor.Text = StringResources.Option.Appearance[30];
			this.btnChooseToolbarColor.Text = (this.btnVertVBarBGColor.Text = (this.btnBottomBarBGColor.Text = StringResources.Option.Appearance[26]));
			this.cgToolbarImage.Text = StringResources.Option.Appearance[31];
			this.lcToolbarImageMode.LabelText = StringResources.Option.Appearance[32];
			ComboBox.ObjectCollection items22 = this.lcToolbarImageMode.Items;
			items2 = new string[]
			{
				StringResources.Option.Appearance[38],
				StringResources.Option.Appearance[39],
				StringResources.Option.Appearance[40],
				StringResources.Option.Appearance[41]
			};
			items22.AddRange(items2);
			this.lcMenuRenderer.LabelText = StringResources.Option.Appearance[34];
			ComboBox.ObjectCollection items23 = this.lcMenuRenderer.Items;
			items2 = new string[]
			{
				StringResources.Option.Appearance[44],
				StringResources.Option.Appearance[43],
				StringResources.Option.Appearance[42],
				StringResources.Option.Appearance[45],
				StringResources.Option.Appearance[67],
				StringResources.Option.Appearance[68]
			};
			items23.AddRange(items2);
			this.lcMenuOpacity.LabelText = StringResources.Option.Appearance[35];
			this.lnMenuMaxChar.LabelText = StringResources.Option.Appearance[36];
			this.chbMenuKeyDisplayString.Text = StringResources.Option.Appearance[37];
			this.tabPageAppearanceTab.Text = StringResources.Option.Appearance[48];
			this.tabPageAppearanceTabButtons.Text = StringResources.Option.Appearance[49];
			this.tabPageAppearanceToolbar.Text = StringResources.Option.Appearance[27];
			this.tabPageAppearanceMenu.Text = StringResources.Option.Appearance[33];
			this.tabPageAppearanceFolderView.Text = StringResources.Option.OptionGenre[7];
			this.tabPageAppearanceTree.Text = StringResources.Option.Appearance[54];
			this.cgNavPaneBkClr.Text = StringResources.Option.Appearance[55];
			this.cgNavPaneTxtClr.Text = StringResources.Option.Appearance[56];
			this.btnChooseNavPaneBkColor.Text = StringResources.Option.Appearance[26];
			this.btnChooseNavPaneTxtColor.Text = StringResources.Option.Appearance[26];
			this.btnAddPlaceToGroup.Text = StringResources.Option.Group[0];
			this.btnNewGroupItem.Text = StringResources.Option.Group[1];
			this.btnRemoveGroup.Text = StringResources.Option.Group[2];
			this.btnAddGroupSeparator.Text = StringResources.Option.Group[3];
			this.btnStartUpGroup.Text = StringResources.Option.Group[4];
			this.chbGroupKey.Text = StringResources.Option.Group[5];
			this.cbcGroup.DataSource = new string[]
			{
				StringResources.Option.Group[6],
				StringResources.Option.Group[7],
				StringResources.Option.Group[8]
			};
			this.cgGroupSubItems.Text = StringResources.Option.Group[9];
			this.chbGroupItemSubFolderMenu.Text = StringResources.Option.Group[10];
			this.lcGroupStartUpIndication.LabelText = StringResources.Option.Group[11];
			ComboBox.ObjectCollection items24 = this.lcGroupStartUpIndication.Items;
			items2 = new string[]
			{
				StringResources.Option.Group[13],
				StringResources.Option.Group[14],
				StringResources.Option._Option[1]
			};
			items24.AddRange(items2);
			this.lcGroupStartUpTabInsertPos.LabelText = StringResources.Option.Group[12];
			ComboBox.ObjectCollection items25 = this.lcGroupStartUpTabInsertPos.Items;
			items2 = new string[]
			{
				StringResources.Option.Group[15],
				StringResources.Option.Group[16]
			};
			items25.AddRange(items2);
			this.btnLockGroupSubItem.Text = StringResources.Option.Group[17];
			this.chbGroupColor.Text = StringResources.Option.Group[18];
			this.lcGroupColor.LabelText = StringResources.Option.Group[19];
			ComboBox.ObjectCollection items26 = this.lcGroupColor.Items;
			items2 = new string[]
			{
				StringResources.Option.Group[20],
				StringResources.Option.Group[21],
				StringResources.Option.Group[22],
				StringResources.Option.Group[23]
			};
			items26.AddRange(items2);
			this.chbGroupColorToMenu.Text = StringResources.Option.Group[24];
			this.btnGroupSetIcon.Text = StringResources.Option._Option[7];
			this.btnGroupClearIcon.Text = StringResources.Option._Option[8];
			this.btnChooseColorGroup.Text = StringResources.Option._Option[6];
			this.tabPageGroup1.Text = StringResources.Option.Group[25];
			this.tabPageGroup2.Text = StringResources.Option.Group[26];
			this.btnAddApplicationFolder.Text = StringResources.Option.AppLauncher[0];
			this.btnNewApplicationItem.Text = StringResources.Option.AppLauncher[1];
			this.btnRemoveApplication.Text = StringResources.Option.AppLauncher[2];
			this.btnAddApplicationSeparator.Text = StringResources.Option.AppLauncher[3];
			this.lblApps_Path.Text = StringResources.Option.AppLauncher[4];
			this.lblApps_Args.Text = StringResources.Option.AppLauncher[5];
			this.lblApps_Working.Text = StringResources.Option.AppLauncher[6];
			this.chbApplicationKey.Text = StringResources.Option.AppLauncher[7];
			this.btnAppSetIcon.Text = StringResources.Option._Option[7];
			this.btnAppClearIcon.Text = StringResources.Option._Option[8];
			this.lblCommandBar.Text = StringResources.Option.Commandbar[0];
			this.lblCommandBarImage.Text = StringResources.Option.Commandbar[4];
			this.btnEditCommand.Text = StringResources.Dialogs.Buttons[16];
			this.btnBrowsePlugin.Text = StringResources.Option.Plugin[0];
			PluginView.BTN_OPTION = StringResources.Option.Plugin[1];
			PluginView.BTN_DISABLE = StringResources.Option.Plugin[2];
			PluginView.BTN_ENABLE = StringResources.Option.Plugin[3];
			PluginView.BTN_REMOVE = StringResources.Option.Plugin[4];
			PluginView.MNU_PLUGINABOUT = StringResources.Option.Plugin[5];
			this.chb3rdPartyPlugin.Text = StringResources.Option.Plugin[7];
			this.btnCopyKeys.Text = StringResources.Option.KeyShortcut[0];
			this.btnCollapseAll.Text = StringResources.Option.KeyShortcut[1];
			this.clmKeys_Action.Text = StringResources.Option.KeyShortcut[2];
			this.clmKeys_Key.Text = StringResources.Option.KeyShortcut[3];
			this.keyShortcutGroupNames = new string[]
			{
				StringResources.Option.KeyShortcut[4],
				StringResources.Option.KeyShortcut[5],
				StringResources.Option.KeyShortcut[6],
				StringResources.Option.KeyShortcut[7],
				StringResources.Option.KeyShortcut[8],
				StringResources.Option.KeyShortcut[9],
				StringResources.Option.KeyShortcut[10],
				StringResources.Option.KeyShortcut[16],
				StringResources.Option.KeyShortcut[17],
				StringResources.Option.KeyShortcut[18]
			};
			this.chbAllowOnekey.Text = StringResources.Option.KeyShortcut[11];
			this.lblKeyshortcutsPassThru.Text = StringResources.Option.KeyShortcut[15];
			this.cgPreview.Text = StringResources.Option.Preview[0];
			this.cbcPreview.DataSource = new string[]
			{
				StringResources.Option.Preview[1],
				StringResources.Option.Preview[2],
				StringResources.Option.Preview[3],
				StringResources.Option.Preview[4],
				StringResources.Option.Preview[5],
				StringResources.Option.Preview[6],
				StringResources.Option.Preview[7],
				StringResources.Option.Preview[8],
				StringResources.Option.Preview[9],
				StringResources.Option.Preview[35],
				StringResources.Option.Preview[41],
				StringResources.Option.Preview[47]
			};
			this.lnPreviewSlideShow.LabelText = StringResources.Option.Preview[42];
			this.gpPreviewWnd.Text = StringResources.Option.Preview[10];
			this.lnPreviewMaxWidth.LabelText = StringResources.Option.Preview[11];
			this.lnPreviewMovieMaxWidth.LabelText = StringResources.Option.Preview[12];
			this.lnTextPreviewMaxWidth.LabelText = StringResources.Option.Preview[13];
			this.lnTextPreviewSizeKB.LabelText = StringResources.Option.Preview[14];
			this.gpPreviewFullScreenMonitor.Text = StringResources.Option.Preview[28];
			this.lcPreviewFullScreenMonitor.LabelText = StringResources.Option.Preview[29];
			ComboBox.ObjectCollection items27 = this.lcPreviewFullScreenMonitor.Items;
			items2 = new string[]
			{
				StringResources.Option.Preview[31],
				StringResources.Option.Preview[32],
				StringResources.Option.Preview[33],
				StringResources.Option.Preview[34]
			};
			items27.AddRange(items2);
			this.lcPreviewFullScreenFixedMonitor.LabelText = StringResources.Option.Preview[30];
			this.lcPreviewFullScreenInfo.LabelText = StringResources.Option.Preview[38];
			ComboBox.ObjectCollection items28 = this.lcPreviewFullScreenInfo.Items;
			items2 = new string[]
			{
				StringResources.Option.Preview[39],
				StringResources.Option.Preview[40],
				StringResources.Option._Option[1]
			};
			items28.AddRange(items2);
			this.gpPreviewExt.Text = StringResources.Option.Preview[17];
			this.rbPreviewPicture.Text = StringResources.Option.Preview[18];
			this.rbPreviewMedia.Text = StringResources.Option.Preview[19];
			this.rbPreviewText.Text = StringResources.Option.Preview[20];
			this.lnPreviewDelay.LabelText = StringResources.Option.Preview[27];
			this.lcPreviewOpacity.LabelText = StringResources.Option.Preview[23];
			this.lnPreviewMaxCacheSize.LabelText = StringResources.Option.Preview[24];
			this.btnClearPreviewCache.Text = StringResources.Option.Preview[25];
			this.lblPreviewVol.Text = StringResources.Option.Preview[26];
			this.gpPreviewFont.Text = StringResources.Option.Preview[15];
			this.btnChoosePreviewFont.Text = StringResources.Option.Preview[16];
			this.btnPreviewFontDefault.Text = StringResources.Option._Option[2];
			this.lblPreviewVolTitle.Text = StringResources.Option.Preview[26] + " : ";
			this.cgPreviewForeColor.Text = StringResources.Option.Preview[36];
			this.cgPreviewBackColor.Text = StringResources.Option.Preview[37];
			this.btnPreviewForeColor.Text = StringResources.Option._Option[6];
			this.btnPreviewBackColor.Text = StringResources.Option._Option[6];
			this.lblPreviewFullscreen.Text = StringResources.Option.Preview[43];
			this.tabPagePreview1.Text = StringResources.Option.Preview[44];
			this.tabPagePreview2.Text = StringResources.Option.Preview[45];
			this.tabPagePreview3.Text = StringResources.Option.Preview[46];
			this.cgSubFolderMenu.Text = StringResources.Option.SubFolderMenu[0];
			this.cbcSubFolderMenu.DataSource = new string[]
			{
				StringResources.Option.SubFolderMenu[1],
				StringResources.Option.SubFolderMenu[2],
				StringResources.Option.SubFolderMenu[3],
				StringResources.Option.SubFolderMenu[4],
				StringResources.Option.SubFolderMenu[5],
				StringResources.Option.SubFolderMenu[6],
				StringResources.Option.SubFolderMenu[7],
				StringResources.Option.SubFolderMenu[8],
				StringResources.Option.SubFolderMenu[9],
				StringResources.Option.SubFolderMenu[10],
				StringResources.Option.SubFolderMenu[11],
				StringResources.Option.SubFolderMenu[22]
			};
			this.chbSubDirTipForVersatileBarH.Text = StringResources.Option.SubFolderMenu[12];
			this.chbSubDirTipForVersatileBarV.Text = StringResources.Option.SubFolderMenu[13];
			this.lcSubDirTipMenuOpacity.LabelText = StringResources.Option.SubFolderMenu[14];
			this.lnDragHoverMenuDelay.LabelText = StringResources.Option.SubFolderMenu[15];
			this.lnPreviewDelayOnMenu.LabelText = StringResources.Option.SubFolderMenu[16];
			this.lcSubDirTipSorting.LabelText = StringResources.Option.SubFolderMenu[17];
			ComboBox.ObjectCollection items29 = this.lcSubDirTipSorting.Items;
			items2 = new string[]
			{
				StringResources.Option.SubFolderMenu[18],
				StringResources.Option.SubFolderMenu[19],
				StringResources.Option.SubFolderMenu[20],
				StringResources.Option.SubFolderMenu[21],
				StringResources.Option._Option[1]
			};
			items29.AddRange(items2);
			this.cgbDesktopTool.Text = StringResources.DesktopTool._DesktopTool[1];
			ComboBox.ObjectCollection items30 = this.lcbDesktopMenu.Items;
			items2 = new string[]
			{
				StringResources.DesktopTool._DesktopTool[16],
				StringResources.DesktopTool._DesktopTool[12],
				StringResources.DesktopTool._DesktopTool[13],
				StringResources.Option._Option[1]
			};
			items30.AddRange(items2);
			this.cbcDesktopMenu.DataSource = new string[]
			{
				StringResources.DesktopTool._DesktopTool[7],
				StringResources.DesktopTool._DesktopTool[8],
				StringResources.DesktopTool._DesktopTool[10],
				StringResources.DesktopTool._DesktopTool[9],
				StringResources.DesktopTool._DesktopTool[11]
			};
			this.cgDesktopToolTitleImage.Text = StringResources.Option.DesktopTool[1];
			this.lblDesktopToolTitleImage.Text = StringResources.Option.DesktopTool[2];
			this.btnDownloadDesktopSkin.Text = StringResources.Option.DesktopTool[3];
			this.cbcDesktopTool.DataSource = new string[]
			{
				StringResources.Option.DesktopTool[4],
				StringResources.Option.DesktopTool[6],
				StringResources.DesktopTool._DesktopTool[5]
			};
			this.lcbDesktopMenuOpacity.LabelText = StringResources.Option.Appearance[35];
			this.chbPlaySound.Text = StringResources.Option.Sounds[0];
			this.chbNavSound.Text = StringResources.Option.Sounds[1];
			this.lblOperationSounds.Text = StringResources.Option.Sounds[2];
			this.cgOperationSoundCopy.Text = StringResources.Option.Sounds[3];
			this.cgOperationSoundCut.Text = StringResources.Option.Sounds[4];
			this.cgOperationSoundPaste.Text = StringResources.Option.Sounds[5];
			this.cgOperationSoundDelete.Text = StringResources.Option.Sounds[6];
			this.chbSoundSystemSession.Text = StringResources.Option.Sounds[10];
			this.cgSaveSettings.Text = StringResources.Option.Miscs[0];
			this.lnSaveSettingInterval.LabelText = StringResources.Option.Miscs[1];
			this.lblSaveSettingDir.Text = StringResources.Option.Miscs[2];
			this.btnLoadDefaultSetting.Text = StringResources.Option.Miscs[4];
			this.gpDon.Text = StringResources.Option.Miscs[8];
			this.btnClearNoDialogFlags.Text = StringResources.Option.Miscs[9];
			this.gpBugReport.Text = StringResources.Option.Miscs[12];
			this.btnDelACSource.Text = StringResources.Option.Miscs[14];
			this.btnRebuildShellIconCache.Text = StringResources.Option.Miscs[15];
			this.btnClearFolderSettings.Text = StringResources.Option.Miscs[16];
			this.btnSaveDesktopIconPos.Text = StringResources.Option.Miscs[17];
			this.btnLoadDesktopIconPos.Text = StringResources.Option.Miscs[18];
			this.gbDeleteMRUs.Text = StringResources.Option.Miscs[19];
			this.btnDeleteMRU_RunMRU.Text = StringResources.Option.Miscs[20];
			this.btnDeleteMRU_TypedPaths.Text = StringResources.Option.Miscs[21];
			this.btnDeleteMRU_WordWheelQuery.Text = StringResources.Option.Miscs[22];
			this.btnDeleteMRU_RecentDocs.Text = StringResources.Option.Miscs[23];
			this.btnDeleteMRU_StartMenu.Text = StringResources.Option.Miscs[24];
			this.tabPage1Miscs.Text = StringResources.Option.OptionGenre[20];
			this.tabPage2Miscs.Text = StringResources.Option.Miscs[25];
			this.tabPage3Miscs.Text = StringResources.Option.Miscs[26];
			this.lcScriptingDefaultView.LabelText = StringResources.Option.Miscs[27];
			ComboBox.ObjectCollection items31 = this.lcScriptingDefaultView.Items;
			items2 = new string[]
			{
				StringResources.Option.Miscs[28],
				StringResources.Option.Miscs[29]
			};
			items31.AddRange(items2);
			this.chbAllCopyCreationTime.Text = (QEnvironment.IsJapanese ? "(実験的) ファイルの「作成日時」を変更せずにコピーします。これはQTTabBarの機能を介してコピーしたときのみ有効です。タブやコマンドボタン、メニューにドロップしたとき。Ctrl+Vキーを押下したとき、コマンドボタンのアドバンストコマンドでコピーしたときなど。ビュー間でドラッグ＆ドロップしたときは有効になりません。" : "(experimental) Copies without changing \"Date created\" of files and folders. This is effective only when copy is done using QTTabBar functions — drop & drop to tabs / command buttons / menus, Ctrl+V, advanced commands, etc. This will be not effective when copied by drag & drop between views or by other applications.");
			this.chbLogFileOperation.Text = (QEnvironment.IsJapanese ? "(実験的) ファイル操作のログを記録します。現在はキーボードからの操作と、いくつかのコンテキストメニューのコマンドのみを対象としています。" : "(experimental) Traces file operations and records log. Currently it records file operations done by keyboard.");
			this.chbHashOnFileOperation.Text = (QEnvironment.IsJapanese ? "(実験的) ファイルのコピー / 移動時に、ファイルのハッシュを計算して比較します。" : "(experimental) Check file hashes on copying or moving files.");
			if (QEnvironment.IsJapanese)
			{
				this.btnOpenLogWindow.Text = "ログウィンドウを表示";
			}
			this.toolTip.SetToolTip(this.lblVer, StringResources.Option.OptionTooltip[0]);
			this.toolTip.SetToolTip(this.btnUpGroup, StringResources.Option.OptionTooltip[1]);
			this.toolTip.SetToolTip(this.btnUpApplication, StringResources.Option.OptionTooltip[1]);
			this.toolTip.SetToolTip(this.btnDownGroup, StringResources.Option.OptionTooltip[2]);
			this.toolTip.SetToolTip(this.btnDownApplication, StringResources.Option.OptionTooltip[2]);
			this.toolTip.SetToolTip(this.btnStartUpGroup, StringResources.Option.OptionTooltip[3]);
			this.toolTip.SetToolTip(this.btnCreateQTGFile, StringResources.Option.OptionTooltip[4]);
			this.toolTip.SetToolTip(this.btnLoadDefaultSetting, StringResources.Option.OptionTooltip[5]);
			this.toolTip.SetToolTip(this.chbDoNotCloseDefaultTab, StringResources.Option.OptionTooltip[7]);
			this.toolTip.SetToolTip(this.lnTextPreviewMaxWidth, StringResources.Option.OptionTooltip[8]);
			this.toolTip.SetToolTip(this.nudTextPreviewMaxHeight, StringResources.Option.OptionTooltip[8]);
			this.toolTip.SetToolTip(this.btnSelectLanguageFile, StringResources.Option.OptionTooltip[9]);
			this.toolTip.SetToolTip(this.btnSelectApplicationFile, StringResources.Option.OptionTooltip[9]);
			this.toolTip.SetToolTip(this.btnSelectTabImage, StringResources.Option.OptionTooltip[9]);
			this.toolTip.SetToolTip(this.btnSelectToolbarImage, StringResources.Option.OptionTooltip[9]);
			this.toolTip.SetToolTip(this.btnSelectDesktopToolTitleImage, StringResources.Option.OptionTooltip[9]);
			this.toolTip.SetToolTip(this.btnChooseCopySound, StringResources.Option.OptionTooltip[9]);
			this.toolTip.SetToolTip(this.btnChooseCutSound, StringResources.Option.OptionTooltip[9]);
			this.toolTip.SetToolTip(this.btnChoosePasteSound, StringResources.Option.OptionTooltip[9]);
			this.toolTip.SetToolTip(this.btnChooseDeleteSound, StringResources.Option.OptionTooltip[9]);
			this.toolTip.SetToolTip(this.btnBrowseApplicationFolder, StringResources.Option.OptionTooltip[10]);
			this.toolTip.SetToolTip(this.btnBrowseDefaultTab, StringResources.Option.OptionTooltip[10]);
			this.toolTip.SetToolTip(this.btnBrowseSaveSetting, StringResources.Option.OptionTooltip[10]);
			this.toolTip.SetToolTip(this.btnAddToken_Arg, StringResources.Option.OptionTooltip[11]);
			this.toolTip.SetToolTip(this.btnAddToken_Wrk, StringResources.Option.OptionTooltip[11]);
			this.toolTip.SetToolTip(this.lblPreviewVol, StringResources.Option.OptionTooltip[12]);
			this.toolTip.SetToolTip(this.btnClearPreviewCache, StringResources.Option.OptionTooltip[13]);
			this.toolTip.SetToolTip(this.btnLockGroupSubItem, StringResources.Option.OptionTooltip[18]);
			this.toolTip.SetToolTip(this.btnViewColorRemoveItem, StringResources.Option.OptionTooltip[19]);
			this.toolTip.SetToolTip(this.btnPreviewRemoveExt, StringResources.Option.OptionTooltip[19]);
			this.toolTip.SetToolTip(this.btnBrowseViewExtColorTarget, StringResources.Option.OptionTooltip[20]);
			this.toolTip.SetToolTip(this.gbTabCloseButton, StringResources.Option.OptionTooltip[21]);
			this.toolTip.SetToolTip(this.btnUpGroup, OptionDialog.RemoveMnemonicChar(StringResources.Dialogs.Buttons[12]));
			this.toolTip.SetToolTip(this.btnDownGroup, OptionDialog.RemoveMnemonicChar(StringResources.Dialogs.Buttons[13]));
			this.toolTip.SetToolTip(this.btnUpApplication, OptionDialog.RemoveMnemonicChar(StringResources.Dialogs.Buttons[12]));
			this.toolTip.SetToolTip(this.btnDownApplication, OptionDialog.RemoveMnemonicChar(StringResources.Dialogs.Buttons[13]));
			this.toolTip.SetToolTip(this.btnViewColorUp, OptionDialog.RemoveMnemonicChar(StringResources.Dialogs.Buttons[12]));
			this.toolTip.SetToolTip(this.btnViewColorDown, OptionDialog.RemoveMnemonicChar(StringResources.Dialogs.Buttons[13]));
			this.toolTip.SetToolTip(this.optionControl.HelpButton, StringResources.Option.OptionTooltip[23]);
			this.toolTip.SetToolTip(this.btnDownloadCommandBarImage, StringResources.Option.Appearance[46]);
			string[] array16 = new string[this.cbcPreview.Items.Count];
			array16[5] = StringResources.Option.OptionTooltip[6];
			this.cbcPreview.SetToolTipStrings(array16);
			Bitmap[] array17 = new Bitmap[this.cbcSubFolderMenu.Items.Count];
			array17[9] = Resources_Image.subDirTipGhost;
			this.cbcSubFolderMenu.Images = array17;
			Bitmap[] array18 = new Bitmap[this.cbcCapturing.Items.Count];
			array18[0] = this.imageCache[BmpCacheKey.Shield16];
			this.cbcCapturing.Images = array18;
		}

		void InitializeValues(OptionDialogTab pageInitialize, bool fStartUP = false)
		{
			try
			{
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.General)
				{
					this.cgShowTooltip.Checked = Config.Bool(Scts.ShowTooltip);
					this.chbDetailTooltip.Checked = Config.Bool(Scts.DetailTooltip);
					this.tbLanguageFile.Text = (this.pathLanguageFile_Old = Config.Path_LanguageFile);
					this.chbUpdateCheck.Checked = Config.Bool(Scts.CheckUpdate);
					this.chbUpdateCheckNoBeta.Checked = Config.Bool(Scts.CheckUpdateNoBeta);
					this.lnResolverLongTimeout.Value = Config.ResolverLongTimeout / 1000;
					this.chbWaitNetworkTimeout.Checked = Config.Bool(Scts.WaitForNetworkTimeout);
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.History)
				{
					this.cgRecentTab.Checked = Config.Bool(Scts.SaveRecentTab);
					this.lnRecentTab.Value = RecentTabManager.MaxCapacity;
					this.lcRecentTabWhen.SetSelectedIndexSafe(Config.Get(Scts.SaveRecentTabWhen));
					this.chbRecentTabAllowDuplication.Checked = Config.Bool(Scts.RecentTabAllowDuplication);
					this.chbRecentTabClearOnLogoff.Checked = Config.Bool(Scts.RecentTabPerSession);
					this.cgRecentFile.Checked = (Config.Get(Scts.SaveRecentFile) > 0);
					this.lnRecentFile.Value = RecentFileManager.MaxCapacity;
					this.chbRecentFile_AppMenu.Checked = (Config.Get(Scts.SaveRecentFileFromAppLauncher) > 0);
					this.chbRecentFile_AppArgs.Checked = (Config.Get(Scts.SaveRecentFileFromAppLauncher) == 2);
					this.lnRecentFile_Exe.Checked = (Config.Get(Scts.SaveRecentFileExeFileSeparate) > 0);
					this.lnRecentFile_Exe.Value = RecentFileManager.ExeMaxCapacity;
					this.chbRecentFileClearOnLogoff.Checked = Config.Bool(Scts.RecentFilePerSession);
					this.chbRecentTabOrder.Checked = (Config.Get(Scts.RecentTabOrder) != 0);
					this.chbRecentFileOrder.Checked = (Config.Get(Scts.RecentFileOrder) != 0);
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.Tab)
				{
					this.lcNewtabLoc.SetSelectedIndexSafe(Config.Get(Scts.NewTabLocation));
					this.lcNextActiveTabOnClose.SetSelectedIndexSafe(Config.Get(Scts.NextActiveTab));
					this.lcMultiRows.SetSelectedIndexSafe(Config.GetComboBoxIndex(Scts.MultiRow));
					this.cbcTabs.InitializeValues(new bool[]
					{
						Config.Bool(Scts.ActivateNewTab),
						Config.Bool(Scts.NoSameTab),
						Config.Bool(Scts.TabNumber),
						Config.Bool(Scts.TabAutoSuffix),
						Config.Bool(Scts.CloseTabOnSeparated),
						!Config.Bool(Scts.NoWheelTabChange),
						Config.Bool(Scts.TabWheelWithRightBtn),
						Config.Bool(Scts.TabAnimation),
						Config.Bool(Scts.ReverseRTLTabBar),
						Config.Bool(Scts.CloseFailedTab),
						Config.Bool(Scts.PlusButtonOnTabBar)
					}, false);
					this.lnTabAnimationFactor.Value = Config.TabAnimationFactor;
					this.cgTabCloseButton.Checked = Config.Bool(Scts.TabCloseButton);
					this.cbcTabCloseButtons.InitializeValues(new bool[]
					{
						Config.Bool(Scts.TabCloseButtonWithAlt),
						Config.Bool(Scts.TabCloseButtonOnHover)
					}, false);
					this.cgTabFolderIcon.Checked = Config.Bool(Scts.TabFolderIcon);
					this.cbcTabIcons.InitializeValues(new bool[]
					{
						Config.Bool(Scts.TabFolderIconShowMenu),
						Config.Bool(Scts.TabSubDirMenuAreaExtended),
						Config.Bool(Scts.TabFolderIconDriveLetter)
					}, false);
					this.cbcLockedTabBehaviors.InitializeValues(new bool[]
					{
						Config.Bool(Scts.LockedTabPreventsSelectionChange),
						Config.Bool(Scts.LockedTabCanNotNavigate),
						Config.Bool(Scts.LockedTabLocksWindow)
					}, false);
					this.cgTabSwitcher.Checked = Config.Bool(Scts.ShowTabSwitcher);
					this.lnTabSwitchItem.Value = Config.TabSwitchItemCount;
					this.chbTabSwitcherAero.Checked = Config.Bool(Scts.TabSwitcherAero);
					this.chbTabSwitcherAero.Visible = false;
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.Window)
				{
					this.cbcWindow.InitializeValues(new bool[]
					{
						Config.Bool(Scts.OpenFolderInCurrentMonitor),
						Config.Bool(Scts.SendWindowToTrayOnMinimize),
						Config.Bool(Scts.LockWindowSize),
						Config.Bool(Scts.SaveWindowTransparency),
						Config.Bool(Scts.SaveExplorerTopMost),
						!Config.Bool(Scts.DisableWindowHorizontalMaximize)
					}, false);
					this.cgRestoreTabInNewWnd.Checked = Config.Bool(Scts.RestoreTabs);
					this.cbcRestoreTabs.InitializeValues(new bool[]
					{
						Config.Bool(Scts.RestoreLockedTabs),
						!Config.Bool(Scts.RestoreAlways)
					}, false);
					this.cgDefaultTab.Checked = Config.Bool(Scts.UseDefaultTab);
					this.tbDefaultTabLoc.InitializeLocation((ItemIDList)Config.DefaultTabLocation);
					this.chbDoNotCloseDefaultTab.Checked = Config.Bool(Scts.NoCloseDefaultTab);
					this.lcFocusOnStartup.SetSelectedIndexSafe(Config.Get(Scts.FocusOnStartUp));
					this.lcCaptorView.SetSelectedIndexSafe(Config.Get(Scts.CapturingView));
					this.cgbCapturing.Checked = Config.Bool(Scts.CaptureWindow);
					bool[] array = new bool[this.cbcCapturing.Items.Count];
					array[0] = !ExplorerProcessCaptor.EnabledInLocalMachine;
					array[1] = (!Config.Bool(Scts.CaptureWindowByShellExeHook) || array[0]);
					this.cbcCapturing.Disabled = array;
					this.cbcCapturing.InitializeValues(new bool[]
					{
						Config.Bool(Scts.CaptureWindowByShellExeHook) && !array[0],
						!Config.Bool(Scts.NoCaptureWinKeyAndE) && !array[0],
						Config.Bool(Scts.MoveCaptorWindow),
						Config.Bool(Scts.NoCaptureDesktop)
					}, false);
					this.lcCapturingInVirtualDesktop.SetSelectedIndexSafe(Config.Get(Scts.HowToCaptureVirtualDesktop));
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.Toolbar)
				{
					this.lcNavigationButton.SetSelectedIndexSafe(Config.GetComboBoxIndex(Scts.ShowNavigationButtons));
					this.cbcToolbarOptions.InitializeValues(new bool[]
					{
						Config.Bool(Scts.ExplorerBarPriority),
						Config.Bool(Scts.TopTabBarStayAboveDefaultView)
					}, false);
					Bitmap[] array2 = new Bitmap[this.cbcToolbarOptions.Items.Count];
					array2[0] = OptionDialog.imageStrip[this.cbcToolbarOptions[0] ? 16 : 15];
					this.cbcToolbarOptions.Images = array2;
					this.cbcAutoShrinkToolbars.InitializeValues(new bool[]
					{
						Config.Bool(Scts.AutoHideTabBar),
						Config.Bool(Scts.AutoHideBottomTabBar),
						Config.Bool(Scts.AutoHideCommandBar1st),
						Config.Bool(Scts.AutoHideCommandBar2nd),
						Config.Bool(Scts.AutoHideCommandBarV)
					}, false);
					this.cbcAutoShrinkOnSoleTab.InitializeValues(new bool[]
					{
						Config.Bool(Scts.ShrinkTabBarOnlyWhenSoleTab),
						Config.Bool(Scts.ShrinkBtmBarOnlyWhenSoleTab)
					}, false);
					this.cbcShrinkToolbarOpts.InitializeValues(new bool[]
					{
						!Config.Bool(Scts.NoExpandToolbarsOnTabChange),
						Config.Bool(Scts.ExpandToolbarsMaximizedWnd),
						Config.Bool(Scts.NoAutoShowToolbars)
					}, false);
					this.lnToolbarAutoHideDelay.Value = Config.AutoHideToolbarDelay;
					this.lnToolbarAutoExpandDelay.Value = Config.AutoShowToolbarDelay;
					bool[] array3 = new bool[this.cbcAutoShrinkOnSoleTab.Items.Count];
					array3[0] = !Config.Bool(Scts.AutoHideTabBar);
					array3[1] = !Config.Bool(Scts.AutoHideBottomTabBar);
					this.cbcAutoShrinkOnSoleTab.Disabled = array3;
					this.rbTopTabbarPriority.Checked = !Config.Bool(Scts.TabBarPriority);
					this.rbBottomTabbarPriority.Checked = Config.Bool(Scts.TabBarPriority);
				}
				if ((pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.UserEvents) && !this.fNowLoadingDefaultValue_Event)
				{
					this.interactiveEventValues = UserEvents.LoadClonedInteractiveValues();
					this.interactiveEventValues[0][0] = -1;
					this.interactiveEventValues[18][0] = -1;
					this.interactiveEventValues[24][0] = -1;
					for (int i = 0; i < UserEvents.InteractiveEventValues.Length; i++)
					{
						this.interactiveEventComboBoxes[i].Index = i;
						this.interactiveEventComboBoxes[i].SelectedIndexChanged += this.comboBoxesInteractiveEvents_SelectedIndexChanged;
						this.interactiveEventComboBoxes[i].SetSelectedIndexSafeWithEvents(this.interactiveEventValues[i][0]);
						this.interactiveEventButtons[i].Click += this.btnAddUserEvents_Click;
					}
					this.lcTabClick.Enabled = false;
					this.lcViewIconDoubleClick.Enabled = false;
					this.lcViewEnterKey.Enabled = false;
					this.viewMiddleClickIncludeSels = (bool[])UserEvents.IncludeSelectionMiddleClick.Clone();
					this.chbEventIncludeSelViewMdlClick.Checked = this.viewMiddleClickIncludeSels[0];
					this.chbEventIncludeSelViewMdlClick.CheckedChanged += this.chbEventIncludeSelViewMdlClick_CheckedChanged;
					this.defaultEventsValues = (int[])UserEvents.EventValues.Clone();
					for (int j = 0; j < UserEvents.EventValues.Length; j++)
					{
						Button button = this.defaultEventButtons[j];
						Button button2 = this.defaultEventRemoveButtons[j];
						Label label = this.defaultEventLabels[j];
						button.Click += this.btnSelectDefEvent_Click;
						button2.Enabled = (UserEvents.EventValues[j] != 0);
						button2.Click += this.removeDefaultEventButton_Click;
						this.toolTip.SetToolTip(button, StringResources.Option.OptionTooltip[22]);
						CommandButtonInfo commandButtonInfo = CommandButtonManager.FindByPersistentID(UserEvents.EventValues[j]);
						if (commandButtonInfo != null)
						{
							button.Image = this.makeEventButtonImage(commandButtonInfo);
							label.Text = commandButtonInfo.DisplayText;
						}
						else
						{
							button.Image = OptionDialog.imageStripFileOps[7];
							label.Text = string.Empty;
						}
					}
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.DragDrop)
				{
					this.cgTabAsDragSource.Checked = !Config.Bool(Scts.TabIsNotDragSource);
					this.rbTabDragSourceAsTab.Checked = Config.Bool(Scts.TabDragDropCreateWindow);
					this.rbTabDragSourceAsFolder.Checked = !this.rbTabDragSourceAsTab.Checked;
					this.cgTabAsDropTarget.Checked = Config.Bool(Scts.TabIsDropTarget);
					this.lcDefaultDragEffect.SetSelectedIndexSafe(Config.Get(Scts.TabDefaultDropEffect));
					this.lcDragHoverAction.SetSelectedIndexSafe(Config.Get(Scts.TabDragHoverAction));
					this.lnTabDragHoverChangeDelay.Value = Config.HoverTabChangeDelay;
					this.chbTabAcceptsFromTabInTheBar.Checked = !Config.Bool(Scts.TabIsNotDragSourceToTab);
					this.cgBarAsDropTarget.Checked = !Config.Bool(Scts.TabBarIsNotDropTatget);
					this.chbBarAcceptsFromTabInTheBar.Checked = !Config.Bool(Scts.TabIsNotDragSourceToBar);
					this.chbAllowDuplicationOnBar.Checked = Config.Bool(Scts.AllowSameTabIfDropped);
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.FolderView)
				{
					this.cbcFolderView.InitializeValues(new bool[]
					{
						Config.Bool(Scts.ViewBSKeyGoUp),
						Config.Bool(Scts.ViewCursorLoop),
						Config.Bool(Scts.ViewF2ChangeTextSelection),
						Config.Bool(Scts.ViewHorizontalScroll),
						!Config.Bool(Scts.NoNameDisplayTipForDetailView),
						Config.Bool(Scts.MouseXButtonsNavigation),
						Config.Bool(Scts.SwapMouseXButtons),
						!Config.Bool(Scts.ViewXBtnNoNavInAllViewShft)
					}, false);
					if (fStartUP)
					{
						this.cbcQTTabBarCommands.InitializeValues(new bool[]
						{
							ShellExtHelper.IsItemContextMenuHandlerEnabled,
							ShellExtHelper.IsBackgroundContextMenuHandlerEnabled
						}, false);
					}
					else
					{
						this.cbcQTTabBarCommands.InitializeValues(new bool[2], false);
					}
					this.cbFolderVerbs.Checked = !Config.Bool(Scts.NoFolderVerbs);
					this.cbFolderVerbs.Enabled = !Config.Bool(Scts.CaptureWindow);
					this.cgViewIncrementalSearch.Checked = Config.Bool(Scts.IncrementalSearch);
					this.cbcIncrementalSearch.InitializeValues(new bool[]
					{
						Config.Bool(Scts.IncrementalSearchPartialMatch),
						!Config.Bool(Scts.IncrementalNoUseIFilterPlgin)
					}, false);
					this.lnIncrementaSearch.Value = Config.IncrementalSearchTimeout;
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.CompatibleView)
				{
					this.cgCompatListView.Checked = Config.Bool(Scts.ViewVistaLayout);
					this.cbcCompatListView.InitializeValues(new bool[]
					{
						Config.Bool(Scts.ViewNoFullRowSelect),
						Config.Bool(Scts.AlwaysColumnHeader),
						Config.Bool(Scts.ViewWatermarking),
						!Config.Bool(Scts.NoOriginalFocusRectangle)
					}, false);
					this.lnViewColWidthForList.Checked = Config.Bool(Scts.ViewFixWidthListColumn);
					this.lnViewColWidthForList.Value = Config.ViewColumnWidthList;
					this.cgCmptblVwSelClmnBg.Checked = ViewColorManager.IsSortColumnColorSet;
					this.cbcSelectedColumnColor.InitializeValues(new bool[]
					{
						Config.Bool(Scts.ViewSelClmnClrOverExtClrs),
						Config.Bool(Scts.ViewSelClmnClrBlendExtClrs) && !Config.Bool(Scts.ViewSelClmnClrOverExtClrs),
						Config.Bool(Scts.SelectedColumnUseAccentColor)
					}, false);
					this.trackBarSelClmnLum.Value = Config.SelectedColumnAccentColorLuminosity;
					this.trackBarSelClmnLum.ValueChanged += this.TrackBarSelClmnLum_ValueChanged;
					this.lblSelClmnLuminosity.Enabled = (this.trackBarSelClmnLum.Enabled = Config.Bool(Scts.SelectedColumnUseAccentColor));
					this.btnColorChooseCmptblVwSelClmnBg.Color = ColorTranslator.FromWin32(Config.ListViewSortColumnUserColor & 16777215);
					this.cgCmptblVwExtColors.Checked = !Config.Bool(Scts.ViewDisableExtendedColor);
					this.cbcCustomColorOpt.InitializeValues(new bool[]
					{
						Config.Bool(Scts.ViewEnableColorShellExt),
						Config.Bool(Scts.ViewExtClrOverwritesNTFSClr),
						!Config.Bool(Scts.ViewExtClrIgnoreRename)
					}, false);
					this.tbWatermark_Def.Text = Config.Path_Watermark_General;
					this.tbWatermark_Doc.Text = Config.Path_Watermark_Document;
					this.tbWatermark_Pct.Text = Config.Path_Watermark_Picture;
					this.tbWatermark_Msc.Text = Config.Path_Watermark_Music;
					this.tbWatermark_Mov.Text = Config.Path_Watermark_Movie;
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.ExtraView)
				{
					this.rbPriority2ndView.Checked = !Config.Bool(Scts.ExtraViewPriority);
					this.rbPriority3rdView.Checked = Config.Bool(Scts.ExtraViewPriority);
					this.cbcExtraViewLeft.InitializeValues(new bool[]
					{
						Config.Bool(Scts.ExtraViewTreeVisible3rd),
						!Config.Bool(Scts.ExtraViewNoDetailsPane3rd),
						Config.Bool(Scts.ExtraViewCommandBar3rd),
						Config.Bool(Scts.ExtraViewAlwaysAddStartups3rd),
						Config.Bool(Scts.ExtraViewHideBarOnLastTabClosed3rd),
						!Config.Bool(Scts.ExtraViewNoDefaultLocation3rd)
					}, false);
					this.cbcExtraViewBottom.InitializeValues(new bool[]
					{
						Config.Bool(Scts.ExtraViewTreeVisible2nd),
						!Config.Bool(Scts.ExtraViewNoDetailsPane2nd),
						Config.Bool(Scts.ExtraViewCommandBar2nd),
						Config.Bool(Scts.ExtraViewAlwaysAddStartups2nd),
						Config.Bool(Scts.ExtraViewHideBarOnLastTabClosed2nd),
						!Config.Bool(Scts.ExtraViewNoDefaultLocation2nd)
					}, false);
					this.lcExtraViewAddressBarBottom.SetSelectedIndexSafe(Config.GetComboBoxIndex(Scts.ExtraViewAddressBar2nd));
					this.lcExtraViewAddressBarLeft.SetSelectedIndexSafe(Config.GetComboBoxIndex(Scts.ExtraViewAddressBar3rd));
					this.lcExtraViewNavButtonBottom.SetSelectedIndexSafe(Config.GetComboBoxIndex(Scts.ExtraViewNavButtons2nd));
					this.lcExtraViewNavButtonLeft.SetSelectedIndexSafe(Config.GetComboBoxIndex(Scts.ExtraViewNavButtons3rd));
					this.cbcExtraViewGeneral.InitializeValues(new bool[]
					{
						Config.Bool(Scts.FocusNextViewByTabIfFocused),
						!Config.Bool(Scts.ExtraViewNoKeepViewRatio),
						Config.Bool(Scts.ExtraViewNotFilterButSearch)
					}, false);
					this.lcExtraViewTabLocBottom.SetSelectedIndexSafe(Config.Bool(Scts.ExtraViewNoTab2nd) ? 2 : ((Config.GetComboBoxIndex(Scts.ExtraViewTabBarPos2nd) == 0) ? 1 : 0));
					this.lcExtraViewTabLocLeft.SetSelectedIndexSafe(Config.Bool(Scts.ExtraViewNoTab3rd) ? 2 : ((Config.GetComboBoxIndex(Scts.ExtraViewTabBarPos3rd) == 0) ? 1 : 0));
					this.InitializeDefaultLocExtra();
					this.tbDefaultLocExtraViewLeft.Enabled = (this.btnDefaultLocExtraViewLeft.Enabled = this.cbcExtraViewLeft[5]);
					this.tbDefaultLocExtraViewBottom.Enabled = (this.btnDefaultLocExtraViewBottom.Enabled = this.cbcExtraViewBottom[5]);
					this.cbcExtraViewLeftDefault.InitializeValues(new bool[]
					{
						Config.Bool(Scts.ExtraViewDefaultTabOnClose3rd),
						Config.Bool(Scts.ExtraViewNoCloseDefaultTab3rd)
					}, false);
					this.cbcExtraViewBottomDefault.InitializeValues(new bool[]
					{
						Config.Bool(Scts.ExtraViewDefaultTabOnClose2nd),
						Config.Bool(Scts.ExtraViewNoCloseDefaultTab2nd)
					}, false);
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.Appearance)
				{
					this.lcTabSizeMode.SetSelectedIndexSafe(Config.Get(Scts.TabSizeAuto));
					this.lnTabWidth.Value = Config.TabWidth;
					this.lnTabWidthMax.Value = Config.MaxTabWidth;
					this.lnTabWidthMin.Value = Config.MinTabWidth;
					this.lnTabHeight.Value = Config.TabHeight;
					this.nudTabPaddingR.Enabled = (this.lnTabPadding.Checked = Config.Bool(Scts.TabPaddingEnabled));
					this.lnTabPadding.Value = Config.TabPadding.Left;
					this.nudTabPaddingR.Value = Config.TabPadding.Right;
					if (!string.IsNullOrEmpty(Config.TabFontName) && Config.TabFontSize > 0f)
					{
						try
						{
							FontStyle style = FontStyle.Regular;
							Enum.TryParse<FontStyle>(Config.TabFontStyle.ToString(), out style);
							this.btnChooseTabFont.Font = new Font(Config.TabFontName, Config.TabFontSize, style);
						}
						catch
						{
						}
					}
					FontStyle tabFontStyleActive = (FontStyle)Config.TabFontStyleActive;
					this.cbcActiveTabFontStyle.InitializeValues(new bool[]
					{
						tabFontStyleActive.HasFlag(FontStyle.Bold),
						tabFontStyleActive.HasFlag(FontStyle.Italic),
						tabFontStyleActive.HasFlag(FontStyle.Strikeout),
						tabFontStyleActive.HasFlag(FontStyle.Underline)
					}, false);
					this.lcTabTextAlignment.SetSelectedIndexSafe(Config.Get(Scts.TabTextAlign));
					this.btnActTxtClr.Color = Config.TabTextActiveColor;
					this.btnInactTxtClr.Color = Config.TabTextInactiveColor;
					this.cgTabShadowClr.Checked = Config.Bool(Scts.TabTextShadow);
					this.btnShadowAct.Color = Config.TabTextShadowActiveColor;
					this.btnShadowIna.Color = Config.TabTextShadowInactiveColor;
					this.lnTabTextOffsetX.Value = Config.TabTextOffset.X;
					this.nudTabTextOffsetY.Value = Config.TabTextOffset.Y;
					this.lnTabIconOffsetX.Value = Config.TabIconOffset.X;
					this.nudTabIconOffsetY.Value = Config.TabIconOffset.Y;
					this.tbTabCloseButtonImage.Text = Config.Path_TabCloseButtonImage;
					this.lnTabCloseButtonOffsetX.Value = Config.TabCloseButtonOffset.X;
					this.nudTabCloseButtonOffsetY.Value = Config.TabCloseButtonOffset.Y;
					this.chbTabCloseButtonSkin.Checked = !Config.Bool(Scts.TabCloseButtonDisableSkin);
					this.tbTabLockImage.Text = Config.Path_TabLockImage;
					this.lnTabLockImageOffsetX.Value = Config.TabLockButtonOffset.X;
					this.nudTabLockImageOffsetY.Value = Config.TabLockButtonOffset.Y;
					this.chbTabLockSkin.Checked = !Config.Bool(Scts.TabLockIconDisableSkin);
					this.lcTabDrawMode.SetSelectedIndexSafe(OptionDialog.TabRenderingModeFromConfig(Config.Get(Scts.TabRenderingMode)));
					this.tbTabImagePath.Text = Config.Path_TabImage;
					this.nudSizingMarginL.Value = Config.TabImageSizingMargin.Left;
					this.nudSizingMarginT.Value = Config.TabImageSizingMargin.Top;
					this.nudSizingMarginR.Value = Config.TabImageSizingMargin.Right;
					this.nudSizingMarginB.Value = Config.TabImageSizingMargin.Bottom;
					this.btnChooseClassicHiliteColor.Color = Config.TabHiliteColor;
					this.cgToolBarColor.Checked = Config.Bool(Scts.RebarBackgroundColor);
					this.btnChooseToolbarColor.Color = Config.RebarBackgroundColor;
					this.cgVerticalBarColor.Checked = Config.Bool(Scts.DrawVerticalExplorerBarBgColor);
					this.btnVertVBarBGColor.Color = Config.ExplorerBarVertBGColor;
					this.cgBottomBarColor.Checked = Config.Bool(Scts.DrawHorizontalExplorerBarBgColor);
					this.btnBottomBarBGColor.Color = Config.ExplorerBarHrztBGColor;
					this.cgToolbarImage.Checked = Config.Bool(Scts.RebarBackgroundImage);
					this.cgToolbarImage.Enabled = Graphic.IsVisualStyleEnabled;
					this.tbToolbarImage.Text = Config.Path_RebarImage;
					this.lcToolbarImageMode.SetSelectedIndexSafe(Config.Get(Scts.RebarBackgroundImageMode));
					this.fReBarBackgroundColor_Old = this.cgToolBarColor.Checked;
					if (!string.IsNullOrEmpty(Config.MenuFontName) && Config.MenuFontSize > 0f)
					{
						try
						{
							FontStyle style2 = FontStyle.Regular;
							Enum.TryParse<FontStyle>(Config.MenuFontStyle.ToHexString(), out style2);
							this.btnChooseMenuFont.Font = new Font(Config.MenuFontName, Config.MenuFontSize, style2);
						}
						catch
						{
						}
					}
					this.lcMenuRenderer.SetSelectedIndexSafe(OptionDialog.MenuRenderingModeFromConfig());
					this.lcMenuOpacity.SelectedIndex = (int)(Config.MenuOpacity / 25 - 1);
					this.lnMenuMaxChar.Value = Config.MaxMenuChar;
					this.chbMenuKeyDisplayString.Checked = !Config.Bool(Scts.DisableMenuShortcutKeyString);
					this.cgNavPaneBkClr.Checked = Config.Bool(Scts.FolderTreeBackColorEnabled);
					this.cgNavPaneTxtClr.Checked = Config.Bool(Scts.FolderTreeForeColorEnabled);
					this.btnChooseNavPaneBkColor.Color = Config.FolderTreeBackColor;
					this.btnChooseNavPaneTxtColor.Color = Config.FolderTreeForeColor;
					this.cgViewBaseBackColor.Checked = ViewColorManager.IsBackColorSet;
					this.btnColorViewBGActive.Color = ColorTranslator.FromWin32(Config.ListViewFocusedBackColor & 16777215);
					this.btnColorViewBGInactive.Color = ColorTranslator.FromWin32(Config.ListViewBackColor & 16777215);
					this.cgViewBaseForeColor.Checked = ViewColorManager.IsForeColorSet;
					this.btnColorViewTextActive.Color = ColorTranslator.FromWin32(Config.ListViewFocusedForeColor & 16777215);
					this.btnColorViewTextInactive.Color = ColorTranslator.FromWin32(Config.ListViewForeColor & 16777215);
					this.cgViewBorderColors.Enabled = QEnvironment.LaterThan7;
					this.cgViewBorderColors.Checked = !Config.Bool(Scts.ViewNoFocusedBorder);
					this.btnColorViewBorderActive.Color = ColorTranslator.FromWin32(Config.ListViewFocusedBorderColor);
					this.btnColorViewBorderInactive.Color = ColorTranslator.FromWin32(Config.ListViewBorderColor);
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.Group)
				{
					this.cbcGroup.InitializeValues(new bool[]
					{
						Config.Bool(Scts.GroupCloseAllOnOpening),
						Config.Bool(Scts.GroupMenuManagementItems),
						Config.Bool(Scts.GroupContextMenuManagementItems)
					}, false);
					this.cgGroupSubItems.Checked = Config.Bool(Scts.GroupExpandSubItems);
					this.chbGroupItemSubFolderMenu.Checked = Config.Bool(Scts.GroupFolderMenuForSubItems);
					this.lcGroupStartUpIndication.SetSelectedIndexSafe(Config.GetComboBoxIndex(Scts.GroupStartUpIndicator));
					this.lcGroupStartUpTabInsertPos.SetSelectedIndexSafe(Config.Get(Scts.GroupStartUpTabLocation));
					this.lcGroupColor.SetSelectedIndexSafe(Config.Get(Scts.TabGroupColor));
					this.chbGroupColorToMenu.Checked = !Config.Bool(Scts.TabGroupColorNoApplyToMenu);
				}
				if (pageInitialize != OptionDialogTab.NotSpecified)
				{
				}
				this.chb3rdPartyPlugin.Checked = Config.Bool(Scts.AllowThirdPartyPlugin);
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.KeyShortcuts)
				{
					this.chbAllowOnekey.Checked = Config.Bool(Scts.AllowShortcutsWithoutModKeys);
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.Preview)
				{
					this.cgPreview.Checked = PreviewTip.IsEnabled;
					this.cbcPreview.InitializeValues(new bool[]
					{
						Config.Bool(Scts.PreviewShowImageDetails),
						Config.Bool(Scts.PreviewForFileInNetwork),
						Config.Bool(Scts.PreviewForCompressed),
						Config.Bool(Scts.PreviewWithShiftKeyDown),
						Config.Bool(Scts.PreviewForInactiveWindow),
						Config.Bool(Scts.PreviewTryExifThumbnail),
						!Config.Bool(Scts.PreviewNoSaveMediaPosition),
						Config.Bool(Scts.PreviewOnScreenCorner),
						Config.Bool(Scts.PreviewFullSizeMode),
						Config.Bool(Scts.PreviewAlwaysMaxSized),
						!Config.Bool(Scts.PreviewSoftwareRendering),
						Config.Bool(Scts.PreviewSoftwareRenderingH264OnSubMonitor)
					}, false);
					this.lnPreviewSlideShow.Checked = Config.Bool(Scts.PreviewPlayNextOnEnd);
					this.lnPreviewSlideShow.Value = Config.PreviewSlideShowInterval;
					this.lnPreviewDelay.Value = Math.Min(Math.Max(Config.PreviewDelayOnView, this.lnPreviewDelay.Minimum), this.lnPreviewDelay.Maximum);
					this.lcPreviewOpacity.SelectedIndex = (int)(Config.PreviewOpacity / 25 - 1);
					this.lnPreviewMaxCacheSize.Value = Config.PreviewCacheSize;
					if (!string.IsNullOrEmpty(Config.PreviewFontName))
					{
						try
						{
							FontStyle style3 = FontStyle.Regular;
							Enum.TryParse<FontStyle>(Config.PreviewFontStyle.ToString(), out style3);
							this.btnChoosePreviewFont.Font = new Font(Config.PreviewFontName, Config.PreviewFontSize, style3);
						}
						catch
						{
						}
					}
					this.cgPreviewForeColor.Checked = !Graphic.IsTransParentColor(Config.PreviewTextForeColor);
					this.cgPreviewBackColor.Checked = !Graphic.IsTransParentColor(Config.PreviewTextBackColor);
					this.btnPreviewForeColor.Color = Color.FromArgb(255, Config.PreviewTextForeColor);
					this.btnPreviewBackColor.Color = Color.FromArgb(255, Config.PreviewTextBackColor);
					this.lnPreviewMaxWidth.Value = Config.PreviewMaxWidth;
					this.nudPreviewMaxHeight.Value = Config.PreviewMaxHeight;
					this.lnPreviewMovieMaxWidth.Value = Config.PreviewMovieMaxWidth;
					this.nudPreviewMovieMaxHeight.Value = Config.PreviewMovieMaxHeight;
					this.lnTextPreviewMaxWidth.Value = Config.TextPreviewMaxWidth;
					this.nudTextPreviewMaxHeight.Value = Config.TextPreviewMaxHeight;
					this.lnTextPreviewSizeKB.Value = Config.TextPreviewReadFactor;
					this.lcPreviewFullScreenInfo.SetSelectedIndexSafe(Config.GetComboBoxIndex(Scts.PreviewFullscreenInfo));
					this.lcPreviewFullScreenMonitor.SetSelectedIndexSafe(Config.Get(Scts.PreviewFullscreenMonitor));
					this.lcPreviewFullScreenFixedMonitor.Enabled = (this.lcPreviewFullScreenMonitor.SelectedIndex == 3);
					this.InitializePreviewMonitors();
					this.trackBarPreviewVol.Value = (int)(Config.PreviewSoundVolume * 1000.0);
					this.trackBarPreviewVol_Scroll(this.trackBarPreviewVol, EventArgs.Empty);
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.SubFolderMenu)
				{
					this.cgSubFolderMenu.Checked = (Config.Get(Scts.SubDirTip) > 0);
					this.cbcSubFolderMenu.InitializeValues(new bool[]
					{
						Config.Bool(Scts.SubDirTipMenuIncludeFiles),
						Config.Bool(Scts.SubDirTipMenuIncludeHiddens),
						Config.Bool(Scts.SubDirTipMenuIncludeSystems),
						Config.Bool(Scts.SubDirTipMenuShowPreview),
						Config.Get(Scts.SubDirTip) == 2,
						Config.Bool(Scts.SubDirTipForInactiveWindow),
						Config.Get(Scts.GroupFileEnabled) == 3,
						Config.Bool(Scts.SubDirMenuForDropHilited),
						Config.Bool(Scts.SubDirTipAndMenuForCompressed),
						!Config.Bool(Scts.SubDirTipNoGhost),
						!Config.Bool(Scts.SubDirMenuNoSortLibraray),
						!Config.Bool(Scts.SubDirMenuIgnoreCustomColors)
					}, false);
					this.chbSubDirTipForVersatileBarH.Checked = Config.Bool(Scts.CommandBar_EnableSubDirTip2nd);
					this.chbSubDirTipForVersatileBarV.Checked = Config.Bool(Scts.CommandBar_EnableSubDirTipVrt);
					this.lcSubDirTipSorting.SetSelectedIndexSafe(Config.Get(Scts.SubDirMenuSort));
					this.lcSubDirTipMenuOpacity.SelectedIndex = (int)(Config.SubFolderMenuOpacity / 25 - 1);
					this.lnDragHoverMenuDelay.Value = Config.HoverMenuDelay;
					this.lnPreviewDelayOnMenu.Value = Math.Min(Math.Max(Config.PreviewDelayOnMenu, this.lnPreviewDelayOnMenu.Minimum), this.lnPreviewDelayOnMenu.Maximum);
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.Desktop)
				{
					this.cgbDesktopTool.Checked = !Config.Bool(Scts.Desktop_NoDesktopMenuAtAll);
					this.cbcDesktopMenu.InitializeValues(new bool[]
					{
						Config.Bool(Scts.Desktop_IncludeGroup),
						Config.Bool(Scts.Desktop_IncludeRecentTab),
						Config.Bool(Scts.Desktop_IncludeRecentFile),
						Config.Bool(Scts.Desktop_IncludeApplication),
						Config.Bool(Scts.Desktop_IncludeDesktop)
					}, false);
					this.lcbDesktopMenu.SetSelectedIndexSafe(Config.Bool(Scts.Desktop_DesktopDoubleClickEnabled) ? 0 : (Config.Bool(Scts.Desktop_1ClickMenuOnDesktop) ? 1 : (Config.Bool(Scts.Desktop_1MiddelClickMenuOnDesktop) ? 2 : 3)));
					this.cgDesktopToolTitleImage.Checked = Config.Bool(Scts.Desktop_EnableTitleSkin);
					this.tbDesktopToolTitleImage.Text = Config.Path_DesktopToolMenuImage;
					this.nudDektopSizingMarginL.Value = Config.DesktopToolSizingMargin.Left;
					this.nudDektopSizingMarginT.Value = Config.DesktopToolSizingMargin.Top;
					this.nudDektopSizingMarginR.Value = Config.DesktopToolSizingMargin.Right;
					this.nudDektopSizingMarginB.Value = Config.DesktopToolSizingMargin.Bottom;
					this.cbcDesktopTool.InitializeValues(new bool[]
					{
						Config.Bool(Scts.Desktop_OpenFolderInCurrentMonitor),
						Config.Bool(Scts.Desktop_NoCaptureDesktop),
						Config.Bool(Scts.Desktop_EnbleApplicationShortcuts)
					}, false);
					this.lcbDesktopMenuOpacity.SelectedIndex = (int)(Config.DesktopMenuOpacity / 25 - 1);
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.Sounds)
				{
					this.chbPlaySound.Checked = Config.Bool(Scts.PlaySoundForError);
					this.chbNavSound.Checked = (Config.Get(Scts.PlaySoundOnNavigation) < 2);
					this.cgOperationSoundCopy.Checked = Config.Bool(Scts.PlaySoundOnCopy);
					this.tbCopySound.Text = FileOperationSound.CopySoundPath;
					this.cgOperationSoundCut.Checked = Config.Bool(Scts.PlaySoundOnCut);
					this.tbCutSound.Text = FileOperationSound.CutSoundPath;
					this.cgOperationSoundPaste.Checked = Config.Bool(Scts.PlaySoundOnPaste);
					this.tbPasteSound.Text = FileOperationSound.PasteSoundPath;
					this.cgOperationSoundDelete.Checked = Config.Bool(Scts.PlaySoundOnDelete);
					this.tbDeleteSound.Text = FileOperationSound.DeleteSoundPath;
					this.cgOperationSoundFinish.Checked = Config.Bool(Scts.PlaySoundOnShellOpComplete);
					this.tbFinishSound.Text = FileOperationSound.FinishSoundPath;
					this.chbSoundSystemSession.Checked = !Config.Bool(Scts.PlaySoundsInAppVolume);
				}
				if (pageInitialize == OptionDialogTab.NotSpecified || pageInitialize == OptionDialogTab.Miscs)
				{
					this.cgSaveSettings.Checked = Config.Bool(Scts.SaveSettingsAuto);
					this.lnSaveSettingInterval.Value = SettingSaver.IntervalDay;
					this.tbSaveSetting.Text = SettingSaver.DirectoryPath;
					this.btnClearNoDialogFlags.Enabled = Config.AnyDialogSuppressed;
					this.lcScriptingDefaultView.SetSelectedIndexSafe((int)Config.ScriptingOptions[0]);
					this.chbAllCopyCreationTime.Checked = Config.Bool(Scts.CopyCreationTime);
					this.chbLogFileOperation.Checked = Config.Bool(Scts.LogFileOperations);
					this.lnMenuShowDelay.Value = ShellSettings.MenuShowDelay;
					this.chbHashOnFileOperation.Checked = Config.Bool(Scts.CheckHashOnFileOperation);
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		void InitializeValues2()
		{
			this.InitializeTreeView_Group();
			this.InitializeTreeView_AppLauncher();
			this.InitializeCommadButtonListView();
			this.InitializePluginView();
			this.CreateShortcutItems();
			this.InitializeNoCapture();
			this.InitializePreviewExts();
			this.InitializeViewExtColors();
		}

		void LoadDefault()
		{
			this.fNowLoadingDefaultValue_Event = true;
			int[] value = Config.LoadValue(RegistryUtil.ByteToInt32(Config.Default.Value));
			try
			{
				this.InitializeValues(OptionDialogTab.NotSpecified, false);
			}
			finally
			{
				Config.LoadValue(value);
			}
			this.LoadDefaultPerPage(OptionDialogTab.NotSpecified);
			this.fNowLoadingDefaultValue_Event = false;
		}

		void LoadDefaultPerPage(OptionDialogTab pageInitialize)
		{
			bool flag = pageInitialize == OptionDialogTab.NotSpecified;
			if (flag || pageInitialize == OptionDialogTab.General)
			{
				this.tbLanguageFile.Clear();
				this.lnResolverLongTimeout.Value = 10m;
			}
			if (flag || pageInitialize == OptionDialogTab.History)
			{
				this.lnRecentTab.Value = 32m;
				this.lnRecentFile.Value = 32m;
				this.lnRecentFile_Exe.Value = 24m;
			}
			if (flag || pageInitialize == OptionDialogTab.Tab)
			{
				this.lnTabAnimationFactor.Value = 0m;
				this.lnTabSwitchItem.Value = 10m;
			}
			if (flag || pageInitialize == OptionDialogTab.Window)
			{
				this.tbDefaultTabLoc.Clear();
				this.lvNoCapture.Items.Clear();
			}
			if (flag || pageInitialize == OptionDialogTab.Toolbar)
			{
				this.lnToolbarAutoHideDelay.Value = 2000m;
				this.lnToolbarAutoExpandDelay.Value = 500m;
			}
			if (flag || pageInitialize == OptionDialogTab.UserEvents)
			{
				this.chbEventModkeyCtrl.Checked = (this.chbEventModkeyShft.Checked = (this.chbEventModkeyAlt.Checked = false));
				this.interactiveEventValues = UserEvents.LoadDefaultInteractiveValues();
				this.viewMiddleClickIncludeSels = new bool[8];
				this.previousEventModKeyState = 0;
				for (int i = 0; i < this.interactiveEventComboBoxes.Length; i++)
				{
					this.interactiveEventComboBoxes[i].SetSelectedIndexSafeWithEvents(this.interactiveEventValues[i][0]);
				}
				for (int j = 0; j < this.defaultEventsValues.Length; j++)
				{
					this.defaultEventsValues[j] = 0;
					this.defaultEventButtons[j].Image = OptionDialog.imageStripFileOps[7];
					this.defaultEventRemoveButtons[j].Enabled = false;
					this.defaultEventLabels[j].Text = string.Empty;
				}
				this.chbEventIncludeSelViewMdlClick.Checked = false;
			}
			if (flag || pageInitialize == OptionDialogTab.DragDrop)
			{
				this.lnTabDragHoverChangeDelay.Value = 700m;
			}
			if (flag || pageInitialize == OptionDialogTab.FolderView)
			{
				this.lnIncrementaSearch.Value = 2000m;
			}
			if (flag || pageInitialize == OptionDialogTab.CompatibleView)
			{
				this.lnViewColWidthForList.Value = 300m;
				this.cgCmptblVwSelClmnBg.Checked = true;
				this.btnColorChooseCmptblVwSelClmnBg.Color = ColorTranslator.FromWin32(16774117);
				this.trackBarSelClmnLum.Value = 95;
				if (this.lvViewExtColors.SelectedIndices.Count > 0)
				{
					foreach (object obj in this.lvViewExtColors.SelectedIndices)
					{
						int index = (int)obj;
						this.lvViewExtColors.Items[index].Selected = false;
					}
				}
				this.tbViewColorPath.Clear();
				this.btnChooseViewExtColorFore.Color = SystemColors.WindowText;
				this.btnChooseViewExtColorBack.Color = SystemColors.Window;
				this.cgViewBackColor.Checked = (this.cgViewForeColor.Checked = true);
				this.rbColorLineCondOdd.Checked = (this.rbColorLineCondEven.Checked = false);
				this.cbcViewColorLocation.ClearSelected();
				this.cbcViewColorSubject.ClearSelected();
				this.cbcViewColorTypes.ClearSelected();
				this.cbcViewColorViews.ClearSelected();
				this.gpViewColorTypes.Checked = false;
				this.gpViewColorViews.Checked = false;
				this.gpViewColorLines.Checked = false;
				this.gpViewColorLocation.Checked = false;
				this.tbWatermark_Def.Clear();
				this.tbWatermark_Doc.Clear();
				this.tbWatermark_Pct.Clear();
				this.tbWatermark_Msc.Clear();
				this.tbWatermark_Mov.Clear();
			}
			if (flag || pageInitialize == OptionDialogTab.Appearance)
			{
				this.lnTabWidth.Value = 80m;
				this.lnTabWidthMax.Value = 150m;
				this.lnTabWidthMin.Value = 70m;
				this.lnTabHeight.Value = 29m;
				this.lnTabPadding.Value = 0m;
				this.nudTabPaddingR.Value = 0m;
				this.btnChooseTabFont.Font = null;
				this.btnChooseMenuFont.Font = null;
				this.cbcActiveTabFontStyle.InitializeValues(new bool[4], false);
				this.btnActTxtClr.Color = Color.FromArgb(-16777216);
				this.btnInactTxtClr.Color = Color.FromArgb(-16777216);
				this.btnShadowAct.Color = Color.FromArgb(-2829100);
				this.btnShadowIna.Color = Color.FromArgb(-1);
				this.lnTabTextOffsetX.Value = 0m;
				this.nudTabTextOffsetY.Value = 0m;
				this.tbTabImagePath.Clear();
				this.nudSizingMarginL.Value = 0m;
				this.nudSizingMarginT.Value = 0m;
				this.nudSizingMarginR.Value = 0m;
				this.nudSizingMarginB.Value = 0m;
				this.btnChooseClassicHiliteColor.Color = SystemColors.Highlight;
				this.tbTabCloseButtonImage.Clear();
				this.lnTabCloseButtonOffsetX.Value = 0m;
				this.nudTabCloseButtonOffsetY.Value = 0m;
				this.tbTabLockImage.Clear();
				this.lnTabLockImageOffsetX.Value = 0m;
				this.nudTabLockImageOffsetY.Value = 0m;
				this.lnTabIconOffsetX.Value = 0m;
				this.nudTabIconOffsetY.Value = 0m;
				this.btnChooseToolbarColor.Color = Config.Default.RebarBackgroundColor;
				this.btnVertVBarBGColor.Color = Config.Default.ExplorerBarVertBGColor;
				this.btnBottomBarBGColor.Color = Config.Default.ExplorerBarHrztBGColor;
				this.tbToolbarImage.Clear();
				this.lcMenuOpacity.SelectedIndex = 9;
				this.lnMenuMaxChar.Value = 40m;
				this.btnChooseNavPaneBkColor.Color = SystemColors.Window;
				this.btnChooseNavPaneTxtColor.Color = SystemColors.WindowText;
				this.cgViewBaseBackColor.Checked = (this.cgViewBaseForeColor.Checked = false);
				this.btnColorViewBGActive.Color = ColorTranslator.FromWin32((QEnvironment.IsWindows7 ? 16579836 : 16777215) & 16777215);
				this.btnColorViewBGInactive.Color = ColorTranslator.FromWin32(16446961);
				this.btnColorViewTextActive.Color = SystemColors.WindowText;
				this.btnColorViewTextInactive.Color = ColorTranslator.FromWin32(7171437);
				this.btnColorViewBorderActive.Color = ColorTranslator.FromWin32(13882323);
				this.btnColorViewBorderInactive.Color = ColorTranslator.FromWin32(16777215);
			}
			if (flag || pageInitialize == OptionDialogTab.KeyShortcuts)
			{
				foreach (object obj2 in this.listViewKeyboard.Items)
				{
					ListViewItem listViewItem = (ListViewItem)obj2;
					OptionDialog.ListViewItemEx listViewItemEx = listViewItem as OptionDialog.ListViewItemEx;
					if (listViewItemEx != null)
					{
						int num = Config.Default.ShortcutKeys[listViewItemEx.KeyShortcut];
						bool @checked = (num & 1048576) != 0;
						Keys keys = (Keys)(num & -1048577);
						if (keys == Keys.None || (this.CheckKeyExistence_AppLauncher(keys, this.tnRoot_UserApps, null) && this.CheckKeyExistence_Group(keys, null) && this.CheckKeyExistence_CommandButton(keys, null, null, null)))
						{
							listViewItem.Checked = @checked;
							listViewItem.SubItems[1].Text = KeyShortcuts.ToString(keys);
							listViewItem.Tag = keys;
						}
						else
						{
							listViewItem.Checked = false;
							listViewItem.SubItems[1].Text = "";
							listViewItem.Tag = Keys.None;
						}
					}
					else
					{
						listViewItem.SubItems[1].Text = KeyShortcuts.ToString(Keys.None);
						listViewItem.Tag = 0;
						listViewItem.Checked = false;
					}
				}
			}
			if (flag || pageInitialize == OptionDialogTab.Preview)
			{
				this.lnPreviewSlideShow.Value = 10000m;
				this.lnPreviewDelay.Value = Config.Default.PreviewDelayOnView;
				this.lcPreviewOpacity.SelectedIndex = 9;
				this.lnPreviewMaxCacheSize.Value = 256m;
				this.RestoreDefaultPreviewExtensions();
				this.btnChoosePreviewFont.Font = null;
				this.btnPreviewForeColor.Color = Color.FromArgb(255, Config.Default.PreviewTextForeColor);
				this.btnPreviewBackColor.Color = Color.FromArgb(255, Config.Default.PreviewTextBackColor);
				this.cgPreviewForeColor.Checked = (this.cgPreviewBackColor.Checked = false);
				this.lnPreviewMaxWidth.Value = 512m;
				this.nudPreviewMaxHeight.Value = 256m;
				this.lnPreviewMovieMaxWidth.Value = 512m;
				this.nudPreviewMovieMaxHeight.Value = 256m;
				this.lnTextPreviewMaxWidth.Value = 256m;
				this.nudTextPreviewMaxHeight.Value = 256m;
				this.lnTextPreviewSizeKB.Value = 1m;
				this.lcPreviewFullScreenInfo.SelectedIndex = 0;
				this.lcPreviewFullScreenMonitor.SelectedIndex = 0;
				this.lcPreviewFullScreenFixedMonitor.Enabled = false;
				this.lcPreviewFullScreenFixedMonitor.SetSelectedIndexSafe(0);
				this.trackBarPreviewVol.Value = 250;
				this.trackBarPreviewVol_Scroll(this.trackBarPreviewVol, EventArgs.Empty);
			}
			if (flag || pageInitialize == OptionDialogTab.SubFolderMenu)
			{
				this.lcSubDirTipMenuOpacity.SelectedIndex = 9;
				this.lnDragHoverMenuDelay.Value = 1200m;
				this.lnPreviewDelayOnMenu.Value = 0m;
			}
			if (flag || pageInitialize == OptionDialogTab.Desktop)
			{
				this.tbDesktopToolTitleImage.Clear();
				NumericUpDown numericUpDown = this.nudDektopSizingMarginL;
				NumericUpDown numericUpDown2 = this.nudDektopSizingMarginT;
				NumericUpDown numericUpDown3 = this.nudDektopSizingMarginR;
				NumericUpDown numericUpDown4 = this.nudDektopSizingMarginB;
				decimal value = 0m;
				numericUpDown4.Value = value;
				numericUpDown.Value = (numericUpDown2.Value = (numericUpDown3.Value = value));
			}
			if (flag || pageInitialize == OptionDialogTab.Sounds)
			{
				this.tbCopySound.Clear();
				this.tbCutSound.Clear();
				this.tbPasteSound.Clear();
				this.tbDeleteSound.Clear();
			}
			if (flag || pageInitialize == OptionDialogTab.Miscs)
			{
				this.lnSaveSettingInterval.Value = 7m;
				this.tbSaveSetting.Clear();
				if (this.btnClearNoDialogFlags.Enabled)
				{
					this.btnClearNoDialogFlags.PerformClick();
				}
				this.lcScriptingDefaultView.SetSelectedIndexSafe(0);
			}
		}

		void UpdateLicenseText()
		{
			this.tbLicense.Text = "XXHash : Copyright (c) 2018 differentrain, \r\n https://github.com/differentrain/YYProject.XXHash/blob/master/LICENSE";
		}

		[Conditional("DEBUG")]
		void Assert()
		{
			int num = typeof(KeyShortcuts).GetFields().Length;
			int num2 = Config.Default.ShortcutKeys.Length;
		}

		void Save(bool fApply)
		{
			this.SaveSettings(fApply);
			if (this.callBack != null)
			{
				OptionDialogCallbackInfo optionDialogCallbackInfo = new OptionDialogCallbackInfo(fApply ? OptionCallbackKind.Apply : OptionCallbackKind.OK, null);
				optionDialogCallbackInfo.LanguageFileChanged = this.fChanged_LaguageFile;
				optionDialogCallbackInfo.ReBarBackgroundColorChanged = this.fChanged_ReBarBackgroundColorTurnedOff;
				this.callBack(optionDialogCallbackInfo);
				this.DeleteUnusedSettings();
			}
			if (!fApply)
			{
				this.callBack = null;
				base.Close();
			}
		}

		void SaveSettings(bool fApply)
		{
			Config.Set(Scts.ShowTooltip, this.cgShowTooltip.Checked);
			Config.Set(Scts.DetailTooltip, this.chbDetailTooltip.Checked);
			Config.Set(Scts.DetailsInStatusText, true);
			Config.Set(Scts.CheckUpdate, this.chbUpdateCheck.Checked);
			Config.Set(Scts.CheckUpdateNoBeta, this.chbUpdateCheckNoBeta.Checked);
			Config.Set(Scts.WaitForNetworkTimeout, this.chbWaitNetworkTimeout.Checked);
			Config.ResolverLongTimeout = (int)this.lnResolverLongTimeout.Value * 1000;
			Config.Set(Scts.SaveRecentTab, this.cgRecentTab.Checked);
			RecentTabManager.MaxCapacity = (int)this.lnRecentTab.Value;
			Config.Set(Scts.SaveRecentTabWhen, this.lcRecentTabWhen.SelectedIndex);
			Config.Set(Scts.RecentTabAllowDuplication, this.chbRecentTabAllowDuplication.Checked);
			Config.Set(Scts.RecentTabPerSession, this.chbRecentTabClearOnLogoff.Checked);
			Config.Set(Scts.SaveRecentFile, this.cgRecentFile.Checked ? 1 : 0);
			RecentFileManager.MaxCapacity = (int)this.lnRecentFile.Value;
			Config.Set(Scts.SaveRecentFileFromAppLauncher, (!this.chbRecentFile_AppMenu.Checked) ? 0 : ((!this.chbRecentFile_AppArgs.Checked) ? 1 : 2));
			Config.Set(Scts.SaveRecentFileExeFileSeparate, this.lnRecentFile_Exe.Checked ? 1 : 0);
			RecentFileManager.ExeMaxCapacity = (int)this.lnRecentFile_Exe.Value;
			Config.Set(Scts.RecentFilePerSession, this.chbRecentFileClearOnLogoff.Checked);
			if (File.Exists(this.tbLanguageFile.Text))
			{
				Config.Path_LanguageFile = this.tbLanguageFile.Text;
			}
			else
			{
				Config.Path_LanguageFile = string.Empty;
			}
			Config.Set(Scts.RecentTabOrder, this.chbRecentTabOrder.Checked ? 1 : 0);
			Config.Set(Scts.RecentFileOrder, this.chbRecentFileOrder.Checked ? 1 : 0);
			Config.Set(Scts.NewTabLocation, this.lcNewtabLoc.SelectedIndex);
			Config.Set(Scts.NextActiveTab, this.lcNextActiveTabOnClose.SelectedIndex);
			Config.SetComboBoxIndex(Scts.MultiRow, this.lcMultiRows.SelectedIndex);
			Config.Set(Scts.ActivateNewTab, this.cbcTabs[0]);
			Config.Set(Scts.NoSameTab, this.cbcTabs[1]);
			Config.Set(Scts.TabNumber, this.cbcTabs[2]);
			Config.Set(Scts.TabAutoSuffix, this.cbcTabs[3]);
			Config.Set(Scts.CloseTabOnSeparated, this.cbcTabs[4]);
			Config.Set(Scts.NoWheelTabChange, !this.cbcTabs[5]);
			Config.Set(Scts.TabWheelWithRightBtn, this.cbcTabs[6]);
			Config.Set(Scts.TabAnimation, this.cbcTabs[7]);
			Config.Set(Scts.ReverseRTLTabBar, this.cbcTabs[8]);
			Config.Set(Scts.CloseFailedTab, this.cbcTabs[9]);
			Config.Set(Scts.PlusButtonOnTabBar, this.cbcTabs[10]);
			Config.Set(Scts.TabCloseButton, this.cgTabCloseButton.Checked);
			Config.Set(Scts.TabCloseButtonWithAlt, this.cbcTabCloseButtons[0]);
			Config.Set(Scts.TabCloseButtonOnHover, this.cbcTabCloseButtons[1]);
			Config.Set(Scts.TabFolderIcon, this.cgTabFolderIcon.Checked);
			Config.Set(Scts.TabFolderIconShowMenu, this.cbcTabIcons[0]);
			Config.Set(Scts.TabSubDirMenuAreaExtended, this.cbcTabIcons[1]);
			Config.Set(Scts.TabFolderIconDriveLetter, this.cbcTabIcons[2]);
			Config.Set(Scts.LockedTabPreventsSelectionChange, this.cbcLockedTabBehaviors[0]);
			Config.Set(Scts.LockedTabCanNotNavigate, this.cbcLockedTabBehaviors[1]);
			Config.Set(Scts.LockedTabLocksWindow, this.cbcLockedTabBehaviors[2]);
			Config.TabAnimationFactor = (int)this.lnTabAnimationFactor.Value;
			Config.Set(Scts.ShowTabSwitcher, this.cgTabSwitcher.Checked);
			Config.Set(Scts.TabSwitcherAero, false);
			Config.TabSwitchItemCount = (int)this.lnTabSwitchItem.Value;
			Config.Set(Scts.TabIsNotDragSource, !this.cgTabAsDragSource.Checked);
			Config.Set(Scts.TabDragDropCreateWindow, this.rbTabDragSourceAsTab.Checked);
			Config.Set(Scts.TabIsDropTarget, this.cgTabAsDropTarget.Checked);
			Config.Set(Scts.TabDefaultDropEffect, this.lcDefaultDragEffect.SelectedIndex);
			Config.Set(Scts.TabDragHoverAction, this.lcDragHoverAction.SelectedIndex);
			Config.HoverTabChangeDelay = (int)this.lnTabDragHoverChangeDelay.Value;
			Config.Set(Scts.TabIsNotDragSourceToTab, !this.chbTabAcceptsFromTabInTheBar.Checked);
			Config.Set(Scts.TabBarIsNotDropTatget, !this.cgBarAsDropTarget.Checked);
			Config.Set(Scts.TabIsNotDragSourceToBar, !this.chbBarAcceptsFromTabInTheBar.Checked);
			Config.Set(Scts.AllowSameTabIfDropped, this.chbAllowDuplicationOnBar.Checked);
			Config.Set(Scts.OpenFolderInCurrentMonitor, this.cbcWindow[0]);
			Config.Set(Scts.SendWindowToTrayOnMinimize, this.cbcWindow[1]);
			Config.Set(Scts.LockWindowSize, this.cbcWindow[2]);
			Config.Set(Scts.SaveWindowTransparency, this.cbcWindow[3]);
			Config.Set(Scts.SaveExplorerTopMost, this.cbcWindow[4]);
			Config.Set(Scts.DisableWindowHorizontalMaximize, !this.cbcWindow[5]);
			Config.Set(Scts.RestoreTabs, this.cgRestoreTabInNewWnd.Checked);
			Config.Set(Scts.RestoreLockedTabs, this.cbcRestoreTabs[0]);
			Config.Set(Scts.RestoreAlways, !this.cbcRestoreTabs[1]);
			Config.Set(Scts.UseDefaultTab, this.cgDefaultTab.Checked);
			Config.DefaultTabLocation = this.tbDefaultTabLoc.ItemIDList;
			Config.Set(Scts.NoCloseDefaultTab, this.chbDoNotCloseDefaultTab.Checked);
			Config.Set(Scts.FocusOnStartUp, this.lcFocusOnStartup.SelectedIndex);
			Config.Set(Scts.CaptureWindow, this.cgbCapturing.Checked);
			Config.Set(Scts.CaptureWindowByShellExeHook, this.cbcCapturing[0]);
			Config.Set(Scts.NoCaptureWinKeyAndE, !this.cbcCapturing[1]);
			Config.Set(Scts.MoveCaptorWindow, this.cbcCapturing[2]);
			Config.Set(Scts.NoCaptureDesktop, this.cbcCapturing[3]);
			Config.Set(Scts.CapturingView, this.lcCaptorView.SelectedIndex);
			Config.Set(Scts.HowToCaptureVirtualDesktop, this.lcCapturingInVirtualDesktop.SelectedIndex);
			UserEvents.RefreshValues(this.interactiveEventValues, this.defaultEventsValues, this.viewMiddleClickIncludeSels);
			Config.SetComboBoxIndex(Scts.ShowNavigationButtons, this.lcNavigationButton.SelectedIndex);
			Config.Set(Scts.ExplorerBarPriority, this.cbcToolbarOptions[0]);
			Config.Set(Scts.TopTabBarStayAboveDefaultView, this.cbcToolbarOptions[1]);
			Config.Set(Scts.AutoHideTabBar, this.cbcAutoShrinkToolbars[0]);
			Config.Set(Scts.AutoHideBottomTabBar, this.cbcAutoShrinkToolbars[1]);
			Config.Set(Scts.AutoHideCommandBar1st, this.cbcAutoShrinkToolbars[2]);
			Config.Set(Scts.AutoHideCommandBar2nd, this.cbcAutoShrinkToolbars[3]);
			Config.Set(Scts.AutoHideCommandBarV, this.cbcAutoShrinkToolbars[4]);
			Config.Set(Scts.ShrinkTabBarOnlyWhenSoleTab, this.cbcAutoShrinkOnSoleTab[0]);
			Config.Set(Scts.ShrinkBtmBarOnlyWhenSoleTab, this.cbcAutoShrinkOnSoleTab[1]);
			Config.Set(Scts.NoExpandToolbarsOnTabChange, !this.cbcShrinkToolbarOpts[0]);
			Config.Set(Scts.ExpandToolbarsMaximizedWnd, this.cbcShrinkToolbarOpts[1]);
			Config.Set(Scts.NoAutoShowToolbars, this.cbcShrinkToolbarOpts[2]);
			Config.AutoHideToolbarDelay = (int)this.lnToolbarAutoHideDelay.Value;
			Config.AutoShowToolbarDelay = (int)this.lnToolbarAutoExpandDelay.Value;
			Config.Set(Scts.TabBarPriority, this.rbBottomTabbarPriority.Checked);
			Config.Set(Scts.ViewBSKeyGoUp, this.cbcFolderView[0]);
			Config.Set(Scts.ViewCursorLoop, this.cbcFolderView[1]);
			Config.Set(Scts.ViewF2ChangeTextSelection, this.cbcFolderView[2]);
			Config.Set(Scts.ViewHorizontalScroll, this.cbcFolderView[3]);
			Config.Set(Scts.NoNameDisplayTipForDetailView, !this.cbcFolderView[4]);
			Config.Set(Scts.MouseXButtonsNavigation, this.cbcFolderView[5]);
			Config.Set(Scts.SwapMouseXButtons, this.cbcFolderView[6]);
			Config.Set(Scts.ViewXBtnNoNavInAllViewShft, !this.cbcFolderView[7]);
			ShellExtHelper.InstallItemContextMenuHandler(this.cbcQTTabBarCommands[0]);
			ShellExtHelper.InstallBackgroundContextMenuHandler(this.cbcQTTabBarCommands[1], false);
			Config.Set(Scts.NoFolderVerbs, !this.cbFolderVerbs.Checked);
			Config.ListViewFocusedBackColor = (ColorTranslator.ToWin32(this.btnColorViewBGActive.Color) | (this.cgViewBaseBackColor.Checked ? 0 : -16777216));
			Config.ListViewBackColor = (ColorTranslator.ToWin32(this.btnColorViewBGInactive.Color) | (this.cgViewBaseBackColor.Checked ? 0 : -16777216));
			Config.ListViewFocusedForeColor = (ColorTranslator.ToWin32(this.btnColorViewTextActive.Color) | (this.cgViewBaseForeColor.Checked ? 0 : -16777216));
			Config.ListViewForeColor = (ColorTranslator.ToWin32(this.btnColorViewTextInactive.Color) | (this.cgViewBaseForeColor.Checked ? 0 : -16777216));
			Config.Set(Scts.ViewNoFocusedBorder, !this.cgViewBorderColors.Checked);
			Config.ListViewFocusedBorderColor = ColorTranslator.ToWin32(this.btnColorViewBorderActive.Color);
			Config.ListViewBorderColor = ColorTranslator.ToWin32(this.btnColorViewBorderInactive.Color);
			Config.Set(Scts.IncrementalSearch, this.cgViewIncrementalSearch.Checked);
			Config.Set(Scts.IncrementalSearchPartialMatch, this.cbcIncrementalSearch[0]);
			Config.Set(Scts.IncrementalNoUseIFilterPlgin, !this.cbcIncrementalSearch[1]);
			Config.IncrementalSearchTimeout = (int)this.lnIncrementaSearch.Value;
			Config.Set(Scts.ViewVistaLayout, this.cgCompatListView.Checked);
			Config.Set(Scts.ViewNoFullRowSelect, this.cbcCompatListView[0]);
			Config.Set(Scts.AlwaysColumnHeader, this.cbcCompatListView[1]);
			Config.Set(Scts.ViewWatermarking, this.cbcCompatListView[2]);
			Config.Set(Scts.NoOriginalFocusRectangle, !this.cbcCompatListView[3]);
			Config.Set(Scts.ViewFixWidthListColumn, this.lnViewColWidthForList.Checked);
			Config.ViewColumnWidthList = (int)this.lnViewColWidthForList.Value;
			Config.ListViewSortColumnColor = (Config.ListViewSortColumnUserColor = (ColorTranslator.ToWin32(this.btnColorChooseCmptblVwSelClmnBg.Color) | (this.cgCmptblVwSelClmnBg.Checked ? 0 : -16777216)));
			Config.Set(Scts.ViewSelClmnClrOverExtClrs, this.cbcSelectedColumnColor[0]);
			Config.Set(Scts.ViewSelClmnClrBlendExtClrs, this.cbcSelectedColumnColor[1]);
			Config.Set(Scts.SelectedColumnUseAccentColor, this.cbcSelectedColumnColor[2]);
			Config.SelectedColumnAccentColorLuminosity = this.trackBarSelClmnLum.Value;
			Config.Set(Scts.ViewDisableExtendedColor, !this.cgCmptblVwExtColors.Checked);
			Config.Set(Scts.ViewEnableColorShellExt, this.cbcCustomColorOpt[0]);
			Config.Set(Scts.ViewExtClrOverwritesNTFSClr, this.cbcCustomColorOpt[1]);
			Config.Set(Scts.ViewExtClrIgnoreRename, !this.cbcCustomColorOpt[2]);
			Config.Path_Watermark_General = this.tbWatermark_Def.Text;
			Config.Path_Watermark_Document = this.tbWatermark_Doc.Text;
			Config.Path_Watermark_Picture = this.tbWatermark_Pct.Text;
			Config.Path_Watermark_Music = this.tbWatermark_Msc.Text;
			Config.Path_Watermark_Movie = this.tbWatermark_Mov.Text;
			Config.Set(Scts.ExtraViewPriority, this.rbPriority3rdView.Checked);
			Config.Set(Scts.ExtraViewTreeVisible2nd, this.cbcExtraViewBottom[0]);
			Config.Set(Scts.ExtraViewNoDetailsPane2nd, !this.cbcExtraViewBottom[1]);
			Config.Set(Scts.ExtraViewCommandBar2nd, this.cbcExtraViewBottom[2]);
			Config.Set(Scts.ExtraViewAlwaysAddStartups2nd, this.cbcExtraViewBottom[3]);
			Config.Set(Scts.ExtraViewHideBarOnLastTabClosed2nd, this.cbcExtraViewBottom[4]);
			Config.Set(Scts.ExtraViewNoDefaultLocation2nd, !this.cbcExtraViewBottom[5]);
			Config.Set(Scts.ExtraViewTreeVisible3rd, this.cbcExtraViewLeft[0]);
			Config.Set(Scts.ExtraViewNoDetailsPane3rd, !this.cbcExtraViewLeft[1]);
			Config.Set(Scts.ExtraViewCommandBar3rd, this.cbcExtraViewLeft[2]);
			Config.Set(Scts.ExtraViewAlwaysAddStartups3rd, this.cbcExtraViewLeft[3]);
			Config.Set(Scts.ExtraViewHideBarOnLastTabClosed3rd, this.cbcExtraViewLeft[4]);
			Config.Set(Scts.ExtraViewNoDefaultLocation3rd, !this.cbcExtraViewLeft[5]);
			Config.SetComboBoxIndex(Scts.ExtraViewAddressBar2nd, this.lcExtraViewAddressBarBottom.SelectedIndex);
			Config.SetComboBoxIndex(Scts.ExtraViewAddressBar3rd, this.lcExtraViewAddressBarLeft.SelectedIndex);
			Config.SetComboBoxIndex(Scts.ExtraViewNavButtons2nd, this.lcExtraViewNavButtonBottom.SelectedIndex);
			Config.SetComboBoxIndex(Scts.ExtraViewNavButtons3rd, this.lcExtraViewNavButtonLeft.SelectedIndex);
			Config.Set(Scts.FocusNextViewByTabIfFocused, this.cbcExtraViewGeneral[0]);
			Config.Set(Scts.ExtraViewNoKeepViewRatio, !this.cbcExtraViewGeneral[1]);
			Config.Set(Scts.ExtraViewNotFilterButSearch, this.cbcExtraViewGeneral[2]);
			Config.Set(Scts.ExtraViewNoTab2nd, this.lcExtraViewTabLocBottom.SelectedIndex == 2);
			Config.Set(Scts.ExtraViewNoTab3rd, this.lcExtraViewTabLocLeft.SelectedIndex == 2);
			Config.Set(Scts.ExtraViewTabBarPos2nd, (this.lcExtraViewTabLocBottom.SelectedIndex == 0) ? 1 : 0);
			Config.Set(Scts.ExtraViewTabBarPos3rd, (this.lcExtraViewTabLocLeft.SelectedIndex == 0) ? 1 : 0);
			Config.Set(Scts.ExtraViewDefaultTabOnClose2nd, this.cbcExtraViewBottomDefault[0]);
			Config.Set(Scts.ExtraViewNoCloseDefaultTab2nd, this.cbcExtraViewBottomDefault[1]);
			Config.Set(Scts.ExtraViewDefaultTabOnClose3rd, this.cbcExtraViewLeftDefault[0]);
			Config.Set(Scts.ExtraViewNoCloseDefaultTab3rd, this.cbcExtraViewLeftDefault[1]);
			Config.Set(Scts.TabSizeAuto, this.lcTabSizeMode.SelectedIndex);
			Config.TabWidth = (int)this.lnTabWidth.Value;
			Config.TabHeight = (int)this.lnTabHeight.Value;
			Config.MaxTabWidth = (int)this.lnTabWidthMax.Value;
			Config.MinTabWidth = (int)this.lnTabWidthMin.Value;
			Config.Set(Scts.TabTextAlign, this.lcTabTextAlignment.SelectedIndex);
			Config.TabTextActiveColor = this.btnActTxtClr.Color;
			Config.TabTextInactiveColor = this.btnInactTxtClr.Color;
			Config.Set(Scts.TabTextShadow, this.cgTabShadowClr.Checked);
			Config.TabTextShadowActiveColor = this.btnShadowAct.Color;
			Config.TabTextShadowInactiveColor = this.btnShadowIna.Color;
			Config.Set(Scts.TabRenderingMode, OptionDialog.ConfigFromTabRenderingMode(this.lcTabDrawMode.SelectedIndex));
			Config.Path_TabImage = this.tbTabImagePath.Text;
			Config.TabImageSizingMargin = new Padding((int)this.nudSizingMarginL.Value, (int)this.nudSizingMarginT.Value, (int)this.nudSizingMarginR.Value, (int)this.nudSizingMarginB.Value);
			Config.TabHiliteColor = this.btnChooseClassicHiliteColor.Color;
			Config.TabTextOffset = new Point((int)this.lnTabTextOffsetX.Value, (int)this.nudTabTextOffsetY.Value);
			if (!this.btnChooseTabFont.Font.Equals(this.Font))
			{
				Config.TabFontName = this.btnChooseTabFont.Font.Name;
				Config.TabFontSize = this.btnChooseTabFont.Font.SizeInPoints;
				Config.TabFontStyle = (int)this.btnChooseTabFont.Font.Style;
			}
			else
			{
				Config.TabFontName = null;
				Config.TabFontSize = 0f;
				Config.TabFontStyle = 0;
			}
			Config.TabFontStyleActive = ((this.cbcActiveTabFontStyle[0] ? 1 : 0) | (this.cbcActiveTabFontStyle[1] ? 2 : 0) | (this.cbcActiveTabFontStyle[2] ? 8 : 0) | (this.cbcActiveTabFontStyle[3] ? 4 : 0));
			if (!this.btnChooseMenuFont.Font.Equals(this.Font))
			{
				Config.MenuFontName = this.btnChooseMenuFont.Font.Name;
				Config.MenuFontSize = this.btnChooseMenuFont.Font.SizeInPoints;
				Config.MenuFontStyle = (int)this.btnChooseMenuFont.Font.Style;
			}
			else
			{
				Config.MenuFontName = null;
				Config.MenuFontSize = 0f;
				Config.MenuFontStyle = 0;
			}
			Config.Set(Scts.TabPaddingEnabled, this.lnTabPadding.Checked);
			Config.TabPadding = new Padding((int)this.lnTabPadding.Value, 0, (int)this.nudTabPaddingR.Value, 0);
			Config.Path_TabCloseButtonImage = this.tbTabCloseButtonImage.Text;
			Config.TabCloseButtonOffset = new Point((int)this.lnTabCloseButtonOffsetX.Value, (int)this.nudTabCloseButtonOffsetY.Value);
			Config.Set(Scts.TabCloseButtonDisableSkin, !this.chbTabCloseButtonSkin.Checked);
			Config.Path_TabLockImage = this.tbTabLockImage.Text;
			Config.TabLockButtonOffset = new Point((int)this.lnTabLockImageOffsetX.Value, (int)this.nudTabLockImageOffsetY.Value);
			Config.Set(Scts.TabLockIconDisableSkin, !this.chbTabLockSkin.Checked);
			Config.TabIconOffset = new Point((int)this.lnTabIconOffsetX.Value, (int)this.nudTabIconOffsetY.Value);
			Config.Set(Scts.RebarBackgroundColor, this.cgToolBarColor.Checked);
			Config.RebarBackgroundColor = this.btnChooseToolbarColor.Color;
			Config.Set(Scts.DrawVerticalExplorerBarBgColor, this.cgVerticalBarColor.Checked);
			Config.ExplorerBarVertBGColor = this.btnVertVBarBGColor.Color;
			Config.Set(Scts.DrawHorizontalExplorerBarBgColor, this.cgBottomBarColor.Checked);
			Config.ExplorerBarHrztBGColor = this.btnBottomBarBGColor.Color;
			Config.Set(Scts.RebarBackgroundImage, this.cgToolbarImage.Checked);
			Config.Path_RebarImage = this.tbToolbarImage.Text;
			Config.Set(Scts.RebarBackgroundImageMode, this.lcToolbarImageMode.SelectedIndex);
			Config.Set(Scts.MenuRenderer, OptionDialog.ConfigFromMenuRenderingMode(this.lcMenuRenderer.SelectedIndex));
			Config.MenuOpacity = (byte)((int)(25.5 * (double)(this.lcMenuOpacity.SelectedIndex + 1)));
			Config.MaxMenuChar = (int)this.lnMenuMaxChar.Value;
			Config.Set(Scts.DisableMenuShortcutKeyString, !this.chbMenuKeyDisplayString.Checked);
			Config.Set(Scts.FolderTreeBackColorEnabled, this.cgNavPaneBkClr.Checked);
			Config.Set(Scts.FolderTreeForeColorEnabled, this.cgNavPaneTxtClr.Checked);
			Config.FolderTreeBackColor = this.btnChooseNavPaneBkColor.Color;
			Config.FolderTreeForeColor = this.btnChooseNavPaneTxtColor.Color;
			Config.Set(Scts.GroupCloseAllOnOpening, this.cbcGroup[0]);
			Config.Set(Scts.GroupMenuManagementItems, this.cbcGroup[1]);
			Config.Set(Scts.GroupContextMenuManagementItems, this.cbcGroup[2]);
			Config.Set(Scts.GroupExpandSubItems, this.cgGroupSubItems.Checked);
			Config.Set(Scts.GroupFolderMenuForSubItems, this.chbGroupItemSubFolderMenu.Checked);
			Config.SetComboBoxIndex(Scts.GroupStartUpIndicator, this.lcGroupStartUpIndication.SelectedIndex);
			Config.Set(Scts.GroupStartUpTabLocation, this.lcGroupStartUpTabInsertPos.SelectedIndex);
			Config.Set(Scts.TabGroupColor, this.lcGroupColor.SelectedIndex);
			Config.Set(Scts.TabGroupColorNoApplyToMenu, !this.chbGroupColorToMenu.Checked);
			Config.Path_ButtonBarIamge = ((!string.IsNullOrWhiteSpace(this.tbCommandBarImage.Text)) ? this.tbCommandBarImage.Text : null);
			Config.Set(Scts.AllowThirdPartyPlugin, this.chb3rdPartyPlugin.Checked);
			Config.Set(Scts.AllowShortcutsWithoutModKeys, this.chbAllowOnekey.Checked);
			Config.Set(Scts.Preview, (!this.cgPreview.Checked) ? 0 : 1);
			Config.Set(Scts.PreviewShowImageDetails, this.cbcPreview[0]);
			Config.Set(Scts.PreviewForFileInNetwork, this.cbcPreview[1]);
			Config.Set(Scts.PreviewForCompressed, this.cbcPreview[2]);
			Config.Set(Scts.PreviewWithShiftKeyDown, this.cbcPreview[3]);
			Config.Set(Scts.PreviewForInactiveWindow, this.cbcPreview[4]);
			Config.Set(Scts.PreviewTryExifThumbnail, this.cbcPreview[5]);
			Config.Set(Scts.PreviewNoSaveMediaPosition, !this.cbcPreview[6]);
			Config.Set(Scts.PreviewOnScreenCorner, this.cbcPreview[7]);
			Config.Set(Scts.PreviewFullSizeMode, this.cbcPreview[8]);
			Config.Set(Scts.PreviewAlwaysMaxSized, this.cbcPreview[9]);
			Config.Set(Scts.PreviewSoftwareRendering, !this.cbcPreview[10]);
			Config.Set(Scts.PreviewSoftwareRenderingH264OnSubMonitor, this.cbcPreview[11]);
			Config.PreviewMaxWidth = (int)this.lnPreviewMaxWidth.Value;
			Config.PreviewMaxHeight = (int)this.nudPreviewMaxHeight.Value;
			Config.PreviewMovieMaxWidth = (int)this.lnPreviewMovieMaxWidth.Value;
			Config.PreviewMovieMaxHeight = (int)this.nudPreviewMovieMaxHeight.Value;
			Config.TextPreviewMaxWidth = (int)this.lnTextPreviewMaxWidth.Value;
			Config.TextPreviewMaxHeight = (int)this.nudTextPreviewMaxHeight.Value;
			Config.TextPreviewReadFactor = (int)this.lnTextPreviewSizeKB.Value;
			Config.SetComboBoxIndex(Scts.PreviewFullscreenInfo, this.lcPreviewFullScreenInfo.SelectedIndex);
			Config.Set(Scts.PreviewFullscreenMonitor, this.lcPreviewFullScreenMonitor.SelectedIndex);
			if (this.lcPreviewFullScreenFixedMonitor.Items.Count == 0 || !this.lcPreviewFullScreenFixedMonitor.Enabled)
			{
				Config.PreviewFullScreenMonitorID = null;
			}
			else
			{
				Config.PreviewFullScreenMonitorID = ((DisplayMonitor)this.lcPreviewFullScreenFixedMonitor.Items[this.lcPreviewFullScreenFixedMonitor.SelectedIndex]).DeviceID;
			}
			if (this.btnChoosePreviewFont.Font != this.Font)
			{
				Config.PreviewFontName = this.btnChoosePreviewFont.Font.Name;
				Config.PreviewFontSize = this.btnChoosePreviewFont.Font.SizeInPoints;
				Config.PreviewFontStyle = (int)this.btnChoosePreviewFont.Font.Style;
			}
			else
			{
				Config.PreviewFontName = null;
				Config.PreviewFontSize = 0f;
				Config.PreviewFontStyle = 0;
			}
			Config.PreviewTextForeColor = Color.FromArgb(this.cgPreviewForeColor.Checked ? 255 : 0, this.btnPreviewForeColor.Color);
			Config.PreviewTextBackColor = Color.FromArgb(this.cgPreviewBackColor.Checked ? 255 : 0, this.btnPreviewBackColor.Color);
			Config.PreviewSoundVolume = (double)this.trackBarPreviewVol.Value / 1000.0;
			Config.PreviewDelayOnView = (int)this.lnPreviewDelay.Value;
			Config.PreviewOpacity = (byte)((int)(25.5 * (double)(this.lcPreviewOpacity.SelectedIndex + 1)));
			Config.PreviewCacheSize = (int)this.lnPreviewMaxCacheSize.Value;
			Config.Set(Scts.PreviewPlayNextOnEnd, this.lnPreviewSlideShow.Checked);
			Config.PreviewSlideShowInterval = (int)this.lnPreviewSlideShow.Value;
			Config.Set(Scts.SubDirTip, (!this.cgSubFolderMenu.Checked) ? 0 : ((!this.cbcSubFolderMenu[4]) ? 1 : 2));
			Config.Set(Scts.SubDirTipMenuIncludeFiles, this.cbcSubFolderMenu[0]);
			Config.Set(Scts.SubDirTipMenuIncludeHiddens, this.cbcSubFolderMenu[1]);
			Config.Set(Scts.SubDirTipMenuIncludeSystems, this.cbcSubFolderMenu[2]);
			Config.Set(Scts.SubDirTipMenuShowPreview, this.cbcSubFolderMenu[3]);
			Config.Set(Scts.SubDirTipForInactiveWindow, this.cbcSubFolderMenu[5]);
			Config.Set(Scts.GroupFileEnabled, this.cbcSubFolderMenu[6] ? 3 : 2);
			Config.Set(Scts.SubDirMenuForDropHilited, this.cbcSubFolderMenu[7]);
			Config.Set(Scts.SubDirTipAndMenuForCompressed, this.cbcSubFolderMenu[8]);
			Config.Set(Scts.SubDirTipNoGhost, !this.cbcSubFolderMenu[9]);
			Config.Set(Scts.SubDirMenuNoSortLibraray, !this.cbcSubFolderMenu[10]);
			Config.Set(Scts.SubDirMenuIgnoreCustomColors, !this.cbcSubFolderMenu[11]);
			Config.Set(Scts.CommandBar_EnableSubDirTip2nd, this.chbSubDirTipForVersatileBarH.Checked);
			Config.Set(Scts.CommandBar_EnableSubDirTipVrt, this.chbSubDirTipForVersatileBarV.Checked);
			Config.SubFolderMenuOpacity = (byte)((int)(25.5 * (double)(this.lcSubDirTipMenuOpacity.SelectedIndex + 1)));
			Config.HoverMenuDelay = (int)this.lnDragHoverMenuDelay.Value;
			Config.PreviewDelayOnMenu = (int)this.lnPreviewDelayOnMenu.Value;
			Config.Set(Scts.SubDirMenuSort, this.lcSubDirTipSorting.SelectedIndex);
			Config.Set(Scts.Desktop_NoDesktopMenuAtAll, !this.cgbDesktopTool.Checked);
			Config.Set(Scts.Desktop_IncludeGroup, this.cbcDesktopMenu[0]);
			Config.Set(Scts.Desktop_IncludeRecentTab, this.cbcDesktopMenu[1]);
			Config.Set(Scts.Desktop_IncludeRecentFile, this.cbcDesktopMenu[2]);
			Config.Set(Scts.Desktop_IncludeApplication, this.cbcDesktopMenu[3]);
			Config.Set(Scts.Desktop_IncludeDesktop, this.cbcDesktopMenu[4]);
			Config.Set(Scts.Desktop_EnableTitleSkin, this.cgDesktopToolTitleImage.Checked);
			Config.Path_DesktopToolMenuImage = this.tbDesktopToolTitleImage.Text;
			Config.DesktopToolSizingMargin = new Padding((int)this.nudDektopSizingMarginL.Value, (int)this.nudDektopSizingMarginT.Value, (int)this.nudDektopSizingMarginR.Value, (int)this.nudDektopSizingMarginB.Value);
			Config.Set(Scts.Desktop_OpenFolderInCurrentMonitor, this.cbcDesktopTool[0]);
			Config.Set(Scts.Desktop_NoCaptureDesktop, this.cbcDesktopTool[1]);
			Config.Set(Scts.Desktop_EnbleApplicationShortcuts, this.cbcDesktopTool[2]);
			bool[] array = new bool[4];
			array[this.lcbDesktopMenu.SelectedIndex] = true;
			Config.Set(Scts.Desktop_DesktopDoubleClickEnabled, array[0]);
			Config.Set(Scts.Desktop_1ClickMenuOnDesktop, array[1]);
			Config.Set(Scts.Desktop_1MiddelClickMenuOnDesktop, array[2]);
			Config.DesktopMenuOpacity = (byte)((int)(25.5 * (double)(this.lcbDesktopMenuOpacity.SelectedIndex + 1)));
			Config.Set(Scts.PlaySoundForError, this.chbPlaySound.Checked);
			Config.Set(Scts.PlaySoundOnNavigation, this.chbNavSound.Checked ? 1 : 2);
			Config.Set(Scts.PlaySoundOnCopy, this.cgOperationSoundCopy.Checked);
			Config.Set(Scts.PlaySoundOnCut, this.cgOperationSoundCut.Checked);
			Config.Set(Scts.PlaySoundOnPaste, this.cgOperationSoundPaste.Checked);
			Config.Set(Scts.PlaySoundOnDelete, this.cgOperationSoundDelete.Checked);
			Config.Set(Scts.PlaySoundOnShellOpComplete, this.cgOperationSoundFinish.Checked);
			Config.Set(Scts.PlaySoundsInAppVolume, !this.chbSoundSystemSession.Checked);
			FileOperationSound.CopySoundPath = this.tbCopySound.Text;
			FileOperationSound.CutSoundPath = this.tbCutSound.Text;
			FileOperationSound.PasteSoundPath = this.tbPasteSound.Text;
			FileOperationSound.DeleteSoundPath = this.tbDeleteSound.Text;
			FileOperationSound.FinishSoundPath = this.tbFinishSound.Text;
			Config.Set(Scts.SaveSettingsAuto, this.cgSaveSettings.Checked);
			Config.ScriptingOptions = new byte[16];
			Config.ScriptingOptions[0] = (byte)this.lcScriptingDefaultView.SelectedIndex;
			Config.Set(Scts.CopyCreationTime, this.chbAllCopyCreationTime.Checked);
			Config.Set(Scts.LogFileOperations, this.chbLogFileOperation.Checked);
			ShellSettings.MenuShowDelay = (int)this.lnMenuShowDelay.Value;
			Config.Set(Scts.CheckHashOnFileOperation, false);
			this.fChanged_LaguageFile = !string.Equals(Config.Path_LanguageFile, this.pathLanguageFile_Old, StringComparison.OrdinalIgnoreCase);
			this.fChanged_ReBarBackgroundColorTurnedOff = (this.fReBarBackgroundColor_Old && !Config.Bool(Scts.RebarBackgroundColor));
			KeyboardShortcutManager.ClearAll();
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar"))
			{
				this.SaveGroupTreeView();
				this.SaveAppLauncherTreeView(registryKey);
				this.SavePlugins(fApply);
				this.SaveShortcuts();
				this.SaveAutoSaver();
				this.SavePreviewExts();
				this.SaveViewExtColors(registryKey);
				this.SaveCommandBar(fApply);
				this.SaveNoCapture();
				this.SaveExtraViewDefaultLocs(registryKey);
			}
			OptionDialog.WriteRegistry();
			QGroupOpener.RepairAssoc();
		}

		public void OwnerWindowClosing()
		{
			this.callBack = null;
			base.Close();
		}

		static void WriteRegistry()
		{
			OptionDialog.InitializeStaticFields();
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar"))
			{
				Config.Save(registryKey);
				Config.SavePersistentValues(new PersistenceWriter(registryKey));
			}
		}

		void DeleteUnusedSettings()
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
				{
					registryKey.DeleteValue("Version", false);
				}
			}
			catch
			{
			}
		}

		static string CreateUniqueName(string strInitialName, TreeNode tnSelf, TreeNode tnParent)
		{
			int num = 1;
			string text = strInitialName;
			bool flag = false;
			do
			{
				flag = false;
				foreach (object obj in tnParent.Nodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					if ((tnSelf == null || tnSelf != treeNode) && string.Equals(treeNode.Text, text, StringComparison.OrdinalIgnoreCase))
					{
						string str = "_";
						int num2;
						num = (num2 = num + 1);
						text = strInitialName + str + num2.ToString();
						flag = true;
						break;
					}
				}
			}
			while (flag);
			return text;
		}

		static string RemoveMnemonicChar(string str)
		{
			return str.Replace("&", string.Empty);
		}

		static int makeKeyShortcutVal(int key)
		{
			if ((key & -3145729) == 0)
			{
				return key & -1048577;
			}
			return key;
		}

		static void BrowseImagePath(TextBox tbBuddy, string strTitle = null)
		{
			using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
			{
				openFileDialog.Filter = "Image Files(*.PNG;*.BMP;*.JPG;*.GIF)|*.PNG;*.BMP;*.JPG;*.GIF";
				openFileDialog.FileName = tbBuddy.Text;
				openFileDialog.RestoreDirectory = true;
				openFileDialog.Title = (strTitle ?? string.Empty);
				if (DialogResult.OK == openFileDialog.ShowDialog())
				{
					tbBuddy.Text = openFileDialog.FileName;
				}
			}
		}

		void ShowImportDialog(ConfigExportParts opt)
		{
			using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
			{
				openFileDialog.Filter = "XML file (*.xml)|*.xml";
				openFileDialog.RestoreDirectory = true;
				if (DialogResult.OK == openFileDialog.ShowDialog(this) && Config.Deserialize(openFileDialog.FileName, opt))
				{
					if (this.callBack != null)
					{
						this.callBack(new OptionDialogCallbackInfo(OptionCallbackKind.ConfigFileLoaded, null));
						this.callBack = null;
					}
					base.Close();
				}
			}
		}

		void ShowExportDialog(ConfigExportParts opt)
		{
			using (System.Windows.Forms.SaveFileDialog saveFileDialog = new System.Windows.Forms.SaveFileDialog())
			{
				saveFileDialog.Filter = "XML file (*.xml)|*.xml";
				saveFileDialog.RestoreDirectory = true;
				DateTime now = DateTime.Now;
				if (opt == ConfigExportParts.All)
				{
					saveFileDialog.InitialDirectory = this.tbSaveSetting.Text;
					saveFileDialog.FileName = string.Concat(new string[]
					{
						"QTTabBarConfig-",
						now.Year.ToString(),
						"-",
						now.Month.ToString(),
						"-",
						now.Day.ToString(),
						".xml"
					});
				}
				if (DialogResult.OK == saveFileDialog.ShowDialog(this))
				{
					Config.Serialize(saveFileDialog.FileName, opt);
				}
			}
		}

		static void ShowHelp(OptionDialogTab tab)
		{
			string str = QEnvironment.IsJapanese ? "http://qttabbar.wdfiles.com/local--files/documents/" : "http://qttabbar.wdfiles.com/local--files/documents/";
			string[] array = new string[]
			{
				"options.html",
				"options_hst.html",
				"options_tab.html",
				"options_wnd.html",
				"options_tlb.html",
				"options_evt.html",
				"options_drg.html",
				"options_fdv.html",
				"options_cpv.html",
				"options_exv.html",
				"options_apr.html",
				"options_grp.html",
				"options_apl.html",
				"options_cmd.html",
				"options_plg.html",
				"options_key.html",
				"options_prv.html",
				"options_sfm.html",
				"options_dsk.html",
				"options_snd.html",
				"options_msc.html"
			};
			try
			{
				Process.Start(str + array[(int)tab]);
			}
			catch
			{
			}
		}

		int[] SwitchesContainsNewOptions
		{
			get
			{
				return new int[0];
			}
		}

		bool TwoDaysPassedAfterInstall
		{
			get
			{
				try
				{
					using (RegistryKey registryKey = RegistryUtil.OpenLocalMachine())
					{
						if (registryKey != null)
						{
							long valueSafe = RegistryUtil.GetValueSafe<long>(registryKey, "DateInstalled", DateTime.MinValue.Ticks);
							if ((DateTime.Now - new DateTime(valueSafe)).TotalDays < 2.0)
							{
								return false;
							}
						}
					}
				}
				catch (Exception)
				{
				}
				return true;
			}
		}

		bool UserFirstInstalledVersion
		{
			get
			{
				try
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Quizo\\QTTabBar"))
					{
						if (registryKey != null)
						{
							return RegistryUtil.GetValueSafe<int>(registryKey, "Update", 0) == 0;
						}
					}
				}
				catch
				{
				}
				return true;
			}
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			OptionDialog.WindowDpi = DpiManager.GetDpiForWindow(base.Handle);
			base.OnHandleCreated(e);
			this.fTaskButtonSeparated = WindowUtil.SetAppUserModelID(base.Handle, "QTTabBar_OptionDialog");
			this.InstallHook();
			if (!DpiManager.PerMonitorDpiIsSupported)
			{
				this.OnDpiChanged(new DpiChangedEventArgs
				{
					OldDpi = 96,
					NewDpi = base.Dpi,
					NewBounds = new Rectangle(base.Location, Graphic.ScaleBy((float)base.Dpi / 96f, base.Size))
				});
			}
		}

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);
			if (OptionDialog.indexOptionsDialogTab != -1)
			{
				this.optionControl.GiveFocus(OptionDialog.indexOptionsDialogTab);
			}
			WindowUtil.GetFormStartBounds(this, "OptionWindowBounds", false);
			using (RegistryKey registryKey = RegistryUtil.CreateUserRoot("Volatile"))
			{
				RegistryUtil.WritePtr("OptionWindow", registryKey, base.Handle);
			}
			this.btnCancel.Bounds = new Rectangle(new Point(this.btnApply.Left - 6 - this.btnCancel.Width, this.btnCancel.Top), this.btnCancel.Size);
			this.btnOK.Bounds = new Rectangle(new Point(this.btnCancel.Left - 6 - this.btnOK.Width, this.btnOK.Top), this.btnOK.Size);
		}

		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			if (this.fThisWindowIsLocked)
			{
				e.Cancel = true;
				return;
			}
			base.OnFormClosing(e);
			WindowUtil.SetFormStartBounds(this, "OptionWindowBounds");
			OptionDialog.indexOptionsDialogTab = this.optionControl.SelectedIndex;
			this.saveKeyGroupStates();
			this.saveOptionTabIndex();
			if (this.callBack != null)
			{
				this.callBack(new OptionDialogCallbackInfo(OptionCallbackKind.Cancel, null));
				this.callBack = null;
			}
			using (RegistryKey registryKey = RegistryUtil.CreateUserRoot("Volatile"))
			{
				RegistryUtil.WritePtr("OptionWindow", registryKey, IntPtr.Zero);
			}
		}

		protected override bool ProcessDialogChar(char charCode)
		{
			return this.optionControl.SelectedIndex == 15 || base.ProcessDialogChar(charCode);
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (this.optionControl.SelectedIndex == 15 && this.listViewKeyboard.Focused)
			{
				Keys keys = keyData & Keys.KeyCode;
				Keys keys2 = keyData & Keys.Modifiers;
				if (keys2.HasFlag(Keys.Alt))
				{
					return true;
				}
				if (keyData == (Keys.LButton | Keys.Back | Keys.Control) || keyData == (Keys.LButton | Keys.Back | Keys.Shift | Keys.Control))
				{
					return true;
				}
				if (keys2 != Keys.None && keys - Keys.Prior <= 7)
				{
					return true;
				}
			}
			if (this.tbApplicationKey.Focused || this.tbGroupKey.Focused)
			{
				return keyData != Keys.Tab && keyData != (Keys.LButton | Keys.Back | Keys.Shift);
			}
			if (keyData == Keys.Return && base.ActiveControl == this.optionControl && this.optionControl.ActiveControl is Button)
			{
				((Button)this.optionControl.ActiveControl).PerformClick();
				return true;
			}
			if (keyData == Keys.Return && base.ActiveControl == this.optionControl && this.optionControl.ActiveControl == this.tbPreviewExt)
			{
				this.btnPreviewAddExt.PerformClick();
				return true;
			}
			if (keyData == Keys.Return && base.ActiveControl == this.optionControl && this.optionControl.ActiveControl is Switch)
			{
				((Switch)this.optionControl.ActiveControl).PerformClick();
				return true;
			}
			if (this.optionControl.SearchTextBoxHasFocus)
			{
				if (keyData == Keys.Return)
				{
					this.dgvSearchResult.Focus();
					return true;
				}
				if (keyData == Keys.Escape)
				{
					this.optionControl.ClearSearchText();
					return true;
				}
			}
			if (this.dgvSearchResult.Focused)
			{
				if (keyData == Keys.Return)
				{
					this.InvokeSelectedSearchResult();
					return true;
				}
				if (keyData == Keys.Escape)
				{
					this.optionControl.ClearSearchText();
					return true;
				}
			}
			if (keyData != Keys.Escape && keyData != Keys.Return)
			{
				if (keyData == Keys.F1)
				{
					if ((this.optionControl.SelectedIndex == 11 && this.tbGroupKey.Focused) || (this.optionControl.SelectedIndex == 12 && this.tbApplicationKey.Focused) || (this.optionControl.SelectedIndex == 15 && this.listViewKeyboard.Focused))
					{
						return true;
					}
					this.optionControl.HelpButton.PerformClick();
				}
				return base.ProcessCmdKey(ref msg, keyData);
			}
			if (this.fNowLabelEditing)
			{
				return base.ProcessCmdKey(ref msg, keyData);
			}
			if (this.optionControl.SelectedIndex == 12)
			{
				if (keyData == Keys.Return)
				{
					if (this.optionControl.ActiveControl == this.tbPath)
					{
						this.tbArgs.Focus();
						return true;
					}
					if (this.optionControl.ActiveControl == this.tbArgs)
					{
						this.tbWorking.Focus();
						return true;
					}
					if (this.optionControl.ActiveControl == this.tbWorking)
					{
						this.tbPath.Focus();
						return true;
					}
					if (this.optionControl.ActiveControl == this.treeViewAppLauncher)
					{
						if (this.tbPath.Enabled)
						{
							this.tbPath.Focus();
						}
						return true;
					}
				}
			}
			else if (this.optionControl.SelectedIndex == 15)
			{
				if (this.listViewKeyboard.Focused)
				{
					return true;
				}
			}
			else if (this.optionControl.SelectedIndex == 16 && base.ActiveControl == this.tbPreviewExt)
			{
				return false;
			}
			if (keyData == Keys.Escape)
			{
				base.Close();
			}
			else
			{
				this.Save(false);
			}
			return true;
		}

		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			if (!MenuUtility.InMenuMode && this.optionControl.Bounds.Contains(e.Location) && e.X < Graphic.ScaleBy(base.Scaling, 180))
			{
				if (e.Delta > 0)
				{
					if (this.optionControl.SelectedIndex == 0)
					{
						this.optionControl.SelectedIndex = this.optionControl.Switches.Count - 1;
						return;
					}
					this.optionControl.SelectedIndex = this.optionControl.SelectedIndex - 1;
					return;
				}
				else
				{
					if (this.optionControl.SelectedIndex == this.optionControl.Switches.Count - 1)
					{
						this.optionControl.SelectedIndex = 0;
						return;
					}
					this.optionControl.SelectedIndex = this.optionControl.SelectedIndex + 1;
				}
			}
		}

		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 800)
			{
				if (msg != 32768)
				{
					if (msg == 32770)
					{
						this.btnClearNoDialogFlags.Enabled = Config.AnyDialogSuppressed;
						return;
					}
				}
				else
				{
					this.RemoveCommandPluginItem((int)m.WParam);
				}
			}
			else if (!base.DesignMode && !QEnvironment.InNightMode)
			{
				ActionDelayer.Add(delegate()
				{
					this.optionControl.UpdatePanelColor();
					this.stripeTableLayoutPanel1.StripeColor = ControlColors.StripeBackground;
					this.Refresh();
					WindowUtil.RedrawNonClientArea(base.Handle);
				}, 1500);
			}
			base.WndProc(ref m);
		}

		public static float WindowScaling
		{
			get
			{
				return (float)OptionDialog.WindowDpi / 96f;
			}
		}

		protected override void OnDpiChanged(DpiChangedEventArgs e)
		{
			OptionDialog.WindowDpi = e.NewDpi;
			float ratio = (float)e.NewDpi / (float)e.OldDpi;
			base.SuspendLayout();
			Dictionary<Control, AnchorStyles> dic = new Dictionary<Control, AnchorStyles>();
			List<Control> labledControls = new List<Control>();
			Action<Control> unAnchor = null;
			Action<Control> <>9__3;
			unAnchor = delegate(Control c)
			{
				IDpiAwareObject dpiAwareObject = c as IDpiAwareObject;
				if (dpiAwareObject != null)
				{
					dpiAwareObject.NotifyDpiChanged(e.OldDpi, e.NewDpi);
				}
				CheckBoxCollection checkBoxCollection = c as CheckBoxCollection;
				if (checkBoxCollection != null)
				{
					checkBoxCollection.RefreshItemHeightAndSize();
				}
				IControlWithCheckbox controlWithCheckbox = c as IControlWithCheckbox;
				if (controlWithCheckbox != null)
				{
					controlWithCheckbox.RefreshCheckboxSize(e.NewDpi);
				}
				if (c is LabeledComboBox || c is LabeledNumericUpDown)
				{
					labledControls.Add(c);
				}
				if (c.Parent is TabPage && c.Dock == DockStyle.None && (c.Anchor & (AnchorStyles.Bottom | AnchorStyles.Right)) != AnchorStyles.None)
				{
					dic[c] = c.Anchor;
					c.Anchor &= ~(AnchorStyles.Bottom | AnchorStyles.Right);
				}
				IEnumerable<Control> enumerable = c.Controls.Cast<Control>();
				Action<Control> action;
				if ((action = <>9__3) == null)
				{
					action = (<>9__3 = delegate(Control cc)
					{
						unAnchor(cc);
					});
				}
				enumerable.ForEach(action);
			};
			unAnchor(this);
			this.Font = new Font(base.Font.FontFamily, Graphic.GetFontPixelSize(this.AbsoluteFontSize, base.Scaling), FontStyle.Regular, GraphicsUnit.Pixel);
			this.MinimumSize = Size.Empty;
			this.MaximumSize = Size.Empty;
			base.Bounds = e.NewBounds;
			base.Controls.Cast<Control>().ForEach(delegate(Control c)
			{
				c.Scale(new SizeF(ratio, ratio));
			});
			foreach (KeyValuePair<Control, AnchorStyles> keyValuePair in dic)
			{
				keyValuePair.Key.Anchor = keyValuePair.Value;
			}
			int lcHeight = Graphic.ScaleBy(base.Scaling, 24);
			labledControls.ForEach(delegate(Control lc)
			{
				lc.Height = lcHeight;
			});
			this.MaximumSize = Graphic.ScaleBy(base.Scaling, this.AbsoluteMaxSize);
			this.MinimumSize = Graphic.ScaleBy(base.Scaling, this.AbsoluteMinimumSize);
			base.ResumeLayout();
			if (this.optionControl != null)
			{
				this.optionControl.UpdateFont(this.Font);
				this.optionControl.UpdateControlLocations();
			}
		}

		Size AbsoluteMinimumSize { get; set; }

		Size AbsoluteMaxSize { get; set; }

		void DisposeCore()
		{
			if (this.fntStartUpGroup != null)
			{
				this.fntStartUpGroup.Dispose();
				this.fntStartUpGroup = null;
			}
			foreach (PluginAssembly pluginAssembly in this.lstPluginAssembliesUserAdded)
			{
				pluginAssembly.Dispose();
			}
			this.pluginManager = null;
			if (this.fTaskButtonSeparated && base.IsHandleCreated)
			{
				WindowUtil.SetAppUserModelID(base.Handle, null);
				this.fTaskButtonSeparated = false;
			}
			if (this.imageCache != null)
			{
				this.imageCache.Dispose();
				this.imageCache = null;
			}
			if (!this.btnPayPal.IsDisposed && this.btnPayPal.Image != null)
			{
				this.btnPayPal.Image.Dispose();
				this.btnPayPal.Image = null;
			}
			if (this.dropTargetCommandBar != null)
			{
				this.dropTargetCommandBar.Dispose();
				this.dropTargetCommandBar = null;
			}
			if (this.dropTargetNoCapture != null)
			{
				this.dropTargetNoCapture.Dispose();
				this.dropTargetNoCapture = null;
			}
			if (this.hHook_Mouse != IntPtr.Zero)
			{
				PInvoke.UnhookWindowsHookEx(this.hHook_Mouse);
				this.hHook_Mouse = IntPtr.Zero;
			}
		}

		void lblVer_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			try
			{
				Process.Start(Resources_String.SiteURL);
			}
			catch
			{
			}
		}

		void btnOK_Click(object sender, EventArgs e)
		{
			this.Save(false);
		}

		void btnApply_Click(object sender, EventArgs e)
		{
			this.Save(true);
		}

		void btnCancel_Click(object sender, EventArgs e)
		{
			if (this.callBack != null)
			{
				this.callBack(new OptionDialogCallbackInfo(OptionCallbackKind.Cancel, null));
				this.callBack = null;
			}
			base.Close();
		}

		void textBoxesPath_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsControl(e.KeyChar) && !PathString.IsValidPathChar(e.KeyChar))
			{
				e.Handled = true;
				SystemSounds.Hand.Play();
			}
		}

		void treeViews_DrawNode(object sender, DrawTreeNodeEventArgs e)
		{
			e.DrawDefault = true;
			OptionDialog.TreeNodeEx treeNodeEx = e.Node as OptionDialog.TreeNodeEx;
			if (treeNodeEx != null)
			{
				treeNodeEx.NotifyPaint();
			}
		}

		public void SelectTab(int index)
		{
			if (-1 < index && index < this.optionControl.Switches.Count)
			{
				this.optionControl.SelectedIndex = index;
				if (OptionDialog.fPluginButtonsInViewRequired)
				{
					if (index == 13)
					{
						this.EnsureVisiblePluginCommand();
					}
					OptionDialog.fPluginButtonsInViewRequired = false;
				}
			}
		}

		void optionControl_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.optionControl.SelectedIndex == 11 && !this.fGroupPageDisplayed)
			{
				this.fGroupPageDisplayed = true;
				this.treeViewGroup.SuspendLayout();
				foreach (ItemIDList itemIDList in this.existencePendingGroupNodes.Keys)
				{
					OptionDialog.TreeNodeEx treeNodeEx = this.existencePendingGroupNodes[itemIDList];
					using (ShellItem shellItem = new ShellItem(itemIDList, base.Handle, ResolveOption.Silent, 200, false))
					{
						if (!shellItem.Available)
						{
							treeNodeEx.ForeColor = Color.Red;
							treeNodeEx.Parent.Expand();
						}
					}
				}
				this.treeViewGroup.ResumeLayout();
			}
			this.optionControl.ClearSearchText();
		}

		void optionControl_RestorePageButtonClick(object sender, EventArgs e)
		{
			int[] value = Config.LoadValue(RegistryUtil.ByteToInt32(Config.Default.Value));
			try
			{
				OptionDialogTab selectedIndex = (OptionDialogTab)this.optionControl.SelectedIndex;
				if (selectedIndex == OptionDialogTab.UserEvents)
				{
					this.fNowLoadingDefaultValue_Event = true;
				}
				this.InitializeValues(selectedIndex, false);
				this.LoadDefaultPerPage(selectedIndex);
				this.optionControl.Refresh();
			}
			finally
			{
				Config.LoadValue(value);
				this.fNowLoadingDefaultValue_Event = false;
			}
		}

		void optionControl_HelpButtonClick(object sender, EventArgs e)
		{
			OptionDialog.ShowHelp((OptionDialogTab)this.optionControl.SelectedIndex);
		}

		static int loadOptionTabIndex()
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
				{
					if (registryKey != null)
					{
						return RegistryUtil.GetValueSafe<int>(registryKey, "OptionActiveTab", 0);
					}
				}
			}
			catch
			{
			}
			return 0;
		}

		static int[] loadOptonTabIndexInTab()
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
				{
					if (registryKey != null)
					{
						int[] array = RegistryUtil.ByteToInt32(registryKey.GetValue("OptionActiveTabInner", null) as byte[]);
						if (array != null && array.Length == 2)
						{
							return array;
						}
					}
				}
			}
			catch
			{
			}
			return new int[2];
		}

		void saveOptionTabIndex()
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, true))
			{
				registryKey.SetValue("OptionActiveTab", this.optionControl.SelectedIndex);
				int[] array = new int[2];
				array[0] = this.optionControl.SelectedIndex;
				int[] array2 = array;
				OptionDialogTab selectedIndex = (OptionDialogTab)this.optionControl.SelectedIndex;
				switch (selectedIndex)
				{
				case OptionDialogTab.Tab:
					array2[1] = this.wtcTab.SelectedIndex;
					break;
				case OptionDialogTab.Window:
					array2[1] = this.wtcWindow.SelectedIndex;
					break;
				case OptionDialogTab.Toolbar:
				case OptionDialogTab.DragDrop:
				case OptionDialogTab.ExtraView:
				case OptionDialogTab.Application:
				case OptionDialogTab.CommandBar:
				case OptionDialogTab.Plugin:
				case OptionDialogTab.KeyShortcuts:
					break;
				case OptionDialogTab.UserEvents:
					array2[1] = this.wtcEvents.SelectedIndex;
					break;
				case OptionDialogTab.FolderView:
					array2[1] = this.wtcFolderView.SelectedIndex;
					break;
				case OptionDialogTab.CompatibleView:
					array2[1] = this.wtcCompatibleView.SelectedIndex;
					break;
				case OptionDialogTab.Appearance:
					array2[1] = this.wtcAppearance.SelectedIndex;
					break;
				case OptionDialogTab.Group:
					array2[1] = this.wtcGroup.SelectedIndex;
					break;
				case OptionDialogTab.Preview:
					array2[1] = this.wtcPreview.SelectedIndex;
					break;
				default:
					if (selectedIndex == OptionDialogTab.Miscs)
					{
						array2[1] = this.wtcMiscs.SelectedIndex;
					}
					break;
				}
				registryKey.SetValue("OptionActiveTabInner", RegistryUtil.Int32ToByte(array2));
			}
		}

		public static IntPtr CurrentWindowHandle
		{
			get
			{
				IntPtr result;
				using (RegistryKey registryKey = RegistryUtil.CreateUserRoot("Volatile"))
				{
					result = RegistryUtil.ReadPtr("OptionWindow", registryKey);
				}
				return result;
			}
		}

		void LockWindow(bool fLock)
		{
			this.fThisWindowIsLocked = fLock;
			if (fLock)
			{
				this.btnOK.Enabled = (this.btnCancel.Enabled = (this.btnApply.Enabled = false));
				return;
			}
			this.btnOK.Enabled = (this.btnCancel.Enabled = (this.btnApply.Enabled = true));
		}

		void InstallHook()
		{
			this.hookProc_Mouse = new HookProc(this.MouseProc);
			this.hHook_Mouse = PInvoke.SetWindowsHookEx(7, this.hookProc_Mouse, IntPtr.Zero, PInvoke.GetCurrentThreadId());
		}

		IntPtr MouseProc(int nCode, IntPtr wParam, IntPtr lParam)
		{
			if (nCode >= 0 && (int)wParam == 522 && this.HandleMOUSEWHEEL(lParam))
			{
				return new IntPtr(1);
			}
			return PInvoke.CallNextHookEx(this.hHook_Mouse, nCode, wParam, lParam);
		}

		unsafe bool HandleMOUSEWHEEL(IntPtr lParam)
		{
			MOUSEHOOKSTRUCTEX* ptr = (MOUSEHOOKSTRUCTEX*)((void*)lParam);
			int h = MCR.HIWORD(ptr->mouseData);
			IntPtr intPtr = PInvoke.WindowFromPoint(new Point(ptr->mhs.pt.x, ptr->mhs.pt.y));
			Control control = Control.FromHandle(intPtr);
			if (control != null)
			{
				DropDownMenuEx dropDownMenuEx = control as DropDownMenuEx;
				if (dropDownMenuEx != null)
				{
					if (dropDownMenuEx.CanScroll)
					{
						PInvoke.SendMessage(intPtr, 522, MCR.MAKELPARAM(0, h), MCR.MAKELPARAM(ptr->mhs.pt.x, ptr->mhs.pt.y));
					}
					return true;
				}
			}
			return false;
		}

		void btnClearRecentTab_Click(object sender, EventArgs e)
		{
			RecentTabManager.Clear();
		}

		void btnClearRecentFile_Click(object sender, EventArgs e)
		{
			RecentFileManager.Clear();
		}

		void btnBrowseLanguageFile_Click(object sender, EventArgs e)
		{
			using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
			{
				openFileDialog.Filter = "Language XML files (*.xml)|*.xml";
				openFileDialog.RestoreDirectory = true;
				if (this.tbLanguageFile.Text.Length > 0)
				{
					openFileDialog.FileName = this.tbLanguageFile.Text;
				}
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					this.tbLanguageFile.Text = openFileDialog.FileName;
				}
			}
		}

		void btnOpenLngFileDwnldr_Click(object sender, EventArgs e)
		{
			AppLauncher.ExecuteDistributionTools(1);
		}

		void btnEditLangFile_Click(object sender, EventArgs e)
		{
			AppLauncher.ExecuteDistributionTools(0);
		}

		void btnUpdateCheck_Click(object sender, EventArgs e)
		{
			UpdateChecker.Check(true, this.chbUpdateCheckNoBeta.Checked);
		}

		void btnExportSettings_Click(object sender, EventArgs e)
		{
			this.ShowExportDialog(ConfigExportParts.All);
		}

		void btnImportSettings_Click(object sender, EventArgs e)
		{
			this.ShowImportDialog(ConfigExportParts.All);
		}

		void btnLoadDefaultSetting_Click(object sender, EventArgs e)
		{
			DialogResult dialogResult = MessageBox.Show(this, StringResources.Option.Miscs[10], StringResources.Option.Miscs[11], MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation);
			if (dialogResult == DialogResult.Cancel)
			{
				return;
			}
			if (dialogResult == DialogResult.No)
			{
				base.SuspendLayout();
				this.LoadDefault();
				base.ResumeLayout();
				this.Refresh();
				return;
			}
			if (dialogResult == DialogResult.Yes)
			{
				base.SuspendLayout();
				this.LoadDefault();
				this.tnGroupsRoot.Nodes.Clear();
				this.tnRoot_UserApps.Nodes.Clear();
				List<PluginViewItem> list = new List<PluginViewItem>();
				foreach (PluginViewItem item in this.pluginView.PluginViewItems)
				{
					list.Add(item);
				}
				foreach (PluginViewItem pluginViewItem in list)
				{
					PluginAssembly pluingAssembly = pluginViewItem.PluingAssembly;
					this.pluginView.RemovePluginsRange(pluingAssembly.PluginInformations.ToArray());
					this.DeletePluginAssembly(pluingAssembly);
				}
				this.lvViewExtColors.Items.Clear();
				int[] shortcutKeys = Config.ShortcutKeys;
				Config.ShortcutKeys = Config.Default.ShortcutKeys;
				try
				{
					this.listViewKeyboard.BeginUpdate();
					this.listViewKeyboard.Items.Clear();
					this.lvisDeprecatedKeyShortcuts.Clear();
					OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup = this.listViewKeyboard.InsertGroup("general_TABNAV", this.keyShortcutGroupNames[0], true, string.Empty, false);
					this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_TabAndNavigation, collapsibleListViewGroup.ListViewGroup);
					OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup2 = this.listViewKeyboard.InsertGroup("general_WINBAR", this.keyShortcutGroupNames[1], true, string.Empty, false);
					this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_WindowAndToolbar, collapsibleListViewGroup2.ListViewGroup);
					OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup3 = this.listViewKeyboard.InsertGroup("general_FOCUS", this.keyShortcutGroupNames[9], true, string.Empty, false);
					this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_Focusing, collapsibleListViewGroup3.ListViewGroup);
					OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup4 = this.listViewKeyboard.InsertGroup("general_MENU", this.keyShortcutGroupNames[2], true, string.Empty, false);
					this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_Menu, collapsibleListViewGroup4.ListViewGroup);
					OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup5 = this.listViewKeyboard.InsertGroup("general_VIEW", this.keyShortcutGroupNames[7], true, string.Empty, false);
					this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_FolderView, collapsibleListViewGroup5.ListViewGroup);
					OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup6 = this.listViewKeyboard.InsertGroup("general_EXTRVW", this.keyShortcutGroupNames[8], true, string.Empty, false);
					this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_ExtraViews, collapsibleListViewGroup6.ListViewGroup);
					OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup7 = this.listViewKeyboard.InsertGroup("general_EDIT", this.keyShortcutGroupNames[3], true, string.Empty, false);
					this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_FileOps, collapsibleListViewGroup7.ListViewGroup);
					OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup8 = this.listViewKeyboard.InsertGroup("general_PREV", this.keyShortcutGroupNames[4], true, string.Empty, false);
					this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_Preview, collapsibleListViewGroup8.ListViewGroup);
					OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup9 = this.listViewKeyboard.InsertGroup("general_MISCS", this.keyShortcutGroupNames[5], true, string.Empty, false);
					this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_Miscs, collapsibleListViewGroup9.ListViewGroup);
				}
				finally
				{
					Config.ShortcutKeys = shortcutKeys;
				}
				this.listViewKeyboard.EndUpdate();
				base.ResumeLayout();
				this.Refresh();
			}
		}

		void btnBrowseSaveSetting_Click(object sender, EventArgs e)
		{
			using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
			{
				folderBrowserDialog.SelectedPath = this.tbSaveSetting.Text;
				if (DialogResult.OK == folderBrowserDialog.ShowDialog())
				{
					this.tbSaveSetting.Text = folderBrowserDialog.SelectedPath;
				}
			}
		}

		void cbcTabCloseButtons_ItemCheckedChanged(object sender, QCheckedChangeEventArgs e)
		{
			if (e.Checked)
			{
				if (e.Index == 0)
				{
					this.cbcTabCloseButtons[1] = false;
					return;
				}
				this.cbcTabCloseButtons[0] = false;
			}
		}

		void cbcLockedTabBehaviors_ItemCheckedChanged(object sender, QCheckedChangeEventArgs e)
		{
			if (e.Checked && e.Index == 2)
			{
				this.cbcRestoreTabs[0] = false;
			}
		}

		void lcDragHoverAction_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.lnTabDragHoverChangeDelay.Enabled = (this.lcDragHoverAction.SelectedIndex == 1);
		}

		void InitializeNoCapture()
		{
			this.dropTargetNoCapture = new QDropTarget(this.lvNoCapture, true);
			this.dropTargetNoCapture.DragEnter += this.dropTargetNoCapture_DragEnter;
			this.dropTargetNoCapture.Drop += this.dropTargetNoCapture_Drop;
			this.lvNoCapture.SmallImageList = OptionDialog.imageList;
			WindowCaptureManager.Initialize(false);
			this.CreateNoCaptureItems(WindowCaptureManager.Items, false, true);
		}

		void SaveNoCapture()
		{
			List<byte[]> list = new List<byte[]>();
			foreach (object obj in this.lvNoCapture.Items)
			{
				byte[] array = ((ListViewItem)obj).Tag as byte[];
				if (!ShellMethods.IsIDLNullOrEmpty(array))
				{
					list.Add(array);
				}
			}
			WindowCaptureManager.Save(list);
		}

		void CreateNoCaptureItems(IEnumerable<IntPtr> pidls, bool fOwnPidls = true, bool fInit = false)
		{
			if (pidls != null)
			{
				this.lvNoCapture.BeginUpdate();
				this.lvNoCapture.SelectedItems.Clear();
				foreach (IntPtr pidl in pidls)
				{
					using (ShellItem shellItem = new ShellItem(pidl, fOwnPidls))
					{
						if (shellItem.Available && shellItem.IsFolder)
						{
							if (fInit || !this.IsNoCaptureItemDuplicated(pidl, null))
							{
								ListViewItem listViewItem = new ListViewItem(shellItem.HasPath ? (shellItem.Path.StartsWith("::") ? shellItem.DisplayName : shellItem.Path) : "Unknown folder");
								listViewItem.Name = shellItem.Path;
								listViewItem.ImageKey = Graphic.GetImageKey(shellItem.Path, shellItem.IDL, null, null, OptionDialog.imageList, false);
								listViewItem.ToolTipText = shellItem.Path;
								listViewItem.Tag = shellItem.IDL;
								this.lvNoCapture.Items.Add(listViewItem);
								if (!fInit)
								{
									listViewItem.Selected = true;
								}
							}
						}
					}
				}
				this.lvNoCapture.EndUpdate();
			}
		}

		bool IsNoCaptureItemDuplicated(IntPtr pidl, ListViewItem lvi)
		{
			IShellFolder shellFolder = null;
			bool result;
			try
			{
				foreach (object obj in this.lvNoCapture.Items)
				{
					ListViewItem listViewItem = (ListViewItem)obj;
					if (lvi == null || lvi != listViewItem)
					{
						if (shellFolder == null)
						{
							PInvoke.SHGetDesktopFolder(out shellFolder);
						}
						if (shellFolder != null)
						{
							using (ShellItem shellItem = new ShellItem(listViewItem.Tag as byte[], false))
							{
								if (ShellMethods.CompareIDs(pidl, shellItem, shellFolder))
								{
									if (lvi == null)
									{
										listViewItem.Selected = true;
									}
									return true;
								}
							}
						}
					}
				}
				result = false;
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
			}
			return result;
		}

		void RemoveSelectedNoCaptureItems()
		{
			int val = -1;
			this.lvNoCapture.BeginUpdate();
			foreach (object obj in this.lvNoCapture.SelectedItems)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				val = listViewItem.Index + 1;
				this.lvNoCapture.Items.Remove(listViewItem);
			}
			if (this.lvNoCapture.Items.Count > 0)
			{
				this.lvNoCapture.Items[Math.Max(0, Math.Min(val, this.lvNoCapture.Items.Count - 1))].Selected = true;
			}
			this.lvNoCapture.EndUpdate();
		}

		void cbcRestoreTabs_ItemCheckedChanged(object sender, QCheckedChangeEventArgs e)
		{
			if (e.Checked && e.Index == 0)
			{
				this.cbcLockedTabBehaviors[2] = false;
			}
		}

		void cbcCapturing_ItemCheckedChanged(object sender, QCheckedChangeEventArgs e)
		{
			if (e.Index == 0)
			{
				this.cbcCapturing.Disabled[1] = (!e.Checked || this.cbcCapturing.Disabled[0]);
			}
		}

		void cgbCapturing_CheckedChanged(object sender, EventArgs e)
		{
			if (this.cgbCapturing.Checked)
			{
				this.cbFolderVerbs.Checked = true;
			}
			this.cbFolderVerbs.Enabled = !this.cgbCapturing.Checked;
			this.cbcCapturing[0] = false;
		}

		void lvNoCapture_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.btnNoCpatureRemove.Enabled = (this.lvNoCapture.SelectedItems.Count > 0);
		}

		void lvNoCapture_BeforeLabelEdit(object sender, LabelEditEventArgs e)
		{
			this.fNowLabelEditing = true;
			if (-1 < e.Item && e.Item < this.lvNoCapture.Items.Count)
			{
				ListViewItem listViewItem = this.lvNoCapture.Items[e.Item];
				if (listViewItem.Text != listViewItem.Name)
				{
					IntPtr intPtr = PInvoke.SendMessage(this.lvNoCapture.Handle, 4120, 0, 0);
					if (intPtr != IntPtr.Zero)
					{
						IntPtr intPtr2 = Marshal.StringToCoTaskMemUni(listViewItem.Name);
						PInvoke.SendMessage(intPtr, 12, IntPtr.Zero, intPtr2);
						Marshal.FreeCoTaskMem(intPtr2);
					}
				}
			}
		}

		void lvNoCapture_AfterLabelEdit(object sender, LabelEditEventArgs e)
		{
			this.fNowLabelEditing = false;
			if (e.Label != null && -1 < e.Item && e.Item < this.lvNoCapture.Items.Count)
			{
				ListViewItem listViewItem = this.lvNoCapture.Items[e.Item];
				using (ShellItem shellItem = new ShellItem(e.Label, base.Handle, ResolveOption.ModalUI, Config.ResolverLongTimeout))
				{
					if (shellItem.Available && !this.IsNoCaptureItemDuplicated(shellItem, listViewItem))
					{
						e.CancelEdit = true;
						listViewItem.Text = (shellItem.HasPath ? (shellItem.Path.StartsWith("::") ? shellItem.DisplayName : shellItem.Path) : "Unknown folder");
						listViewItem.Name = e.Label;
						listViewItem.Tag = shellItem.IDL;
						listViewItem.ImageKey = Graphic.GetImageKey(shellItem.Path, shellItem.IDL, null, null, OptionDialog.imageList, false);
					}
					else
					{
						SystemSounds.Beep.Play();
						e.CancelEdit = true;
					}
				}
			}
		}

		void lvNoCapture_KeyDown(object sender, KeyEventArgs e)
		{
			ListViewItem focusedItem = this.lvNoCapture.FocusedItem;
			if (focusedItem != null && e.KeyCode == Keys.F2)
			{
				focusedItem.BeginEdit();
				return;
			}
			if (this.lvNoCapture.SelectedItems.Count > 0 && e.KeyCode == Keys.Delete)
			{
				this.RemoveSelectedNoCaptureItems();
			}
		}

		void lvNoCapture_ItemActivate(object sender, EventArgs e)
		{
			ListViewItem focusedItem = this.lvNoCapture.FocusedItem;
			if (focusedItem != null)
			{
				focusedItem.BeginEdit();
			}
		}

		void btnNoCaptureBrowse_Click(object sender, EventArgs e)
		{
			using (FolderBrowserDialogEx folderBrowserDialogEx = new FolderBrowserDialogEx())
			{
				if (folderBrowserDialogEx.ShowDialog(base.Handle) == DialogResult.OK)
				{
					this.CreateNoCaptureItems(folderBrowserDialogEx.PIDL.AsArray<IntPtr>(), true, false);
				}
			}
		}

		void btnNoCpatureRemove_Click(object sender, EventArgs e)
		{
			this.RemoveSelectedNoCaptureItems();
		}

		void dropTargetNoCapture_DragEnter(object sender, QDragEventArgs e)
		{
			if (e.Data.QueryDataFormats(new ushort[]
			{
				ClipboardFormats.ShellIDList,
				15,
				ClipboardFormats.Tab
			}, out this.cfNocapture))
			{
				e.Effect = DragDropEffects.Link;
				return;
			}
			e.Effect = DragDropEffects.None;
		}

		void dropTargetNoCapture_Drop(object sender, QDragEventArgs e)
		{
			if (this.cfNocapture == ClipboardFormats.ShellIDList || this.cfNocapture == 15)
			{
				this.CreateNoCaptureItems(e.Data.ExtractToPidl(), true, false);
				return;
			}
			if (this.cfNocapture == ClipboardFormats.Tab)
			{
				using (GlobalMemoryObject globalMemoryObject = e.Data.Extract(ClipboardFormats.Tab))
				{
					if (globalMemoryObject != null)
					{
						QTabItem qtabItem = QTabItem.Deserialize(globalMemoryObject.Pointer, false, TargetView.Second);
						if (qtabItem != null)
						{
							using (ShellItem shellItem = new ShellItem(qtabItem.CurrentIDL, false))
							{
								this.CreateNoCaptureItems(shellItem.PIDL.AsArray<IntPtr>(), false, false);
							}
						}
					}
				}
				IntPtr intPtr = PInvoke.GlobalAlloc(66U, (IntPtr)4);
				if (intPtr != IntPtr.Zero)
				{
					FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.TabCancel, TYMED.TYMED_HGLOBAL);
					STGMEDIUM stgmedium = new STGMEDIUM
					{
						tymed = TYMED.TYMED_HGLOBAL,
						unionmember = intPtr
					};
					e.Data.SetDataEx(ref formatetc, ref stgmedium, true);
				}
			}
		}

		void chbEventModkeys_CheckedChanged(object sender, EventArgs e)
		{
			this.fNowUpdatingEventModKeys = true;
			try
			{
				int num = this.makeEventModifierIndex();
				if (!this.fNowLoadingDefaultValue_Event)
				{
					for (int i = 0; i < this.interactiveEventComboBoxes.Length; i++)
					{
						this.interactiveEventValues[i][this.previousEventModKeyState] = this.interactiveEventComboBoxes[i].GetSelectedIndexSafeWithEvents(!this.comboBoxIndexNoUserEvent((InteractiveEventSource)i));
					}
					this.viewMiddleClickIncludeSels[this.previousEventModKeyState] = this.chbEventIncludeSelViewMdlClick.Checked;
					this.previousEventModKeyState = num;
				}
				this.chbEventModkeyCtrl.ForeColor = (this.chbEventModkeyCtrl.Checked ? SystemColors.ControlText : SystemColors.GrayText);
				this.chbEventModkeyShft.ForeColor = (this.chbEventModkeyShft.Checked ? SystemColors.ControlText : SystemColors.GrayText);
				this.chbEventModkeyAlt.ForeColor = (this.chbEventModkeyAlt.Checked ? SystemColors.ControlText : SystemColors.GrayText);
				this.lcTabClick.Enabled = (num != 0);
				this.lcViewIconDoubleClick.Enabled = (num != 0);
				this.lcViewEnterKey.Enabled = (num != 0);
				for (int j = 0; j < this.interactiveEventComboBoxes.Length; j++)
				{
					int selectedIndex = this.interactiveEventComboBoxes[j].SelectedIndex;
					this.interactiveEventComboBoxes[j].SetSelectedIndexSafeWithEvents(this.interactiveEventValues[j][num]);
					bool flag = selectedIndex != this.interactiveEventComboBoxes[j].SelectedIndex;
					if (this.interactiveEventComboBoxes[j].SelectedIndex == this.interactiveEventComboBoxes[j].Items.Count - 2 && !flag && !this.comboBoxIndexNoUserEvent((InteractiveEventSource)j))
					{
						Button button = this.interactiveEventButtons[j];
						button.Visible = true;
						CommandButtonInfo commandButtonInfo = CommandButtonManager.FindByPersistentID(this.interactiveEventComboBoxes[j].UserEventValue);
						if (commandButtonInfo != null)
						{
							this.toolTip.SetToolTip(button, commandButtonInfo.DisplayText);
							button.Image = QCommandBar.ImageCache.CreateImageForInfo(commandButtonInfo, 16, null, false);
						}
						else
						{
							this.toolTip.SetToolTip(button, StringResources.Option.OptionTooltip[22]);
							button.Image = OptionDialog.imageStripFileOps[7];
						}
					}
				}
				this.chbEventIncludeSelViewMdlClick.Checked = this.viewMiddleClickIncludeSels[num];
			}
			finally
			{
				this.fNowUpdatingEventModKeys = false;
			}
		}

		void comboBoxesInteractiveEvents_SelectedIndexChanged(object sender, EventArgs e)
		{
			LabeledComboBox labeledComboBox = (LabeledComboBox)sender;
			Button button = this.interactiveEventButtons[labeledComboBox.Index];
			if (labeledComboBox.SelectedIndex == labeledComboBox.Items.Count - 2 && !this.comboBoxIndexNoUserEvent((InteractiveEventSource)labeledComboBox.Index))
			{
				button.Visible = true;
				CommandButtonInfo commandButtonInfo = CommandButtonManager.FindByPersistentID(labeledComboBox.UserEventValue);
				if (commandButtonInfo != null)
				{
					this.toolTip.SetToolTip(button, commandButtonInfo.DisplayText);
					button.Image = this.makeEventButtonImage(commandButtonInfo);
				}
				else
				{
					this.toolTip.SetToolTip(button, StringResources.Option.OptionTooltip[22]);
					button.Image = OptionDialog.imageStripFileOps[7];
				}
				this.interactiveEventValues[labeledComboBox.Index][this.makeEventModifierIndex()] = labeledComboBox.UserEventValue;
				return;
			}
			this.toolTip.SetToolTip(button, StringResources.Option.OptionTooltip[22]);
			button.Visible = false;
			button.Image = OptionDialog.imageStripFileOps[7];
			this.interactiveEventValues[labeledComboBox.Index][this.makeEventModifierIndex()] = labeledComboBox.SelectedIndex;
		}

		int makeEventModifierIndex()
		{
			return (this.chbEventModkeyCtrl.Checked ? 1 : 0) | (this.chbEventModkeyShft.Checked ? 2 : 0) | (this.chbEventModkeyAlt.Checked ? 4 : 0);
		}

		Image makeEventButtonImage(CommandButtonInfo cbi)
		{
			if (cbi.Type != CommandType.PlugIn)
			{
				return QCommandBar.ImageCache.CreateImageForInfo(cbi, 16, null, false);
			}
			PluginInformation pluginInformation;
			if (PluginManager.TryGetPluginInformation(cbi.PluginID, out pluginInformation))
			{
				return pluginInformation.ImageSmall;
			}
			return this.imageCache[BmpCacheKey.Unknown16];
		}

		bool comboBoxIndexNoUserEvent(InteractiveEventSource source)
		{
			return source == InteractiveEventSource.CommandButtonClick || source == InteractiveEventSource.CommandButtonMiddleClick || source == InteractiveEventSource.GroupMenuClick || source == InteractiveEventSource.GroupMenuMiddleClick || source == InteractiveEventSource.SubFolderMenuClick || source == InteractiveEventSource.SubFolderMenuMiddleClick;
		}

		void btnAddUserEvents_Click(object sender, EventArgs e)
		{
			Button btn = (Button)sender;
			object[] array = this.interactiveEventButtons;
			int index = Array.IndexOf<object>(array, sender);
			this.ShowChooseCommandMenuForEvent(btn, index, true);
		}

		void ShowChooseCommandMenuForEvent(Button btn, int index, bool fInteractive)
		{
			this.fChoosingEventMenuInteractive = fInteractive;
			if (this.contextMenuEventButton == null)
			{
				this.contextMenuEventButton = new ContextMenuStrip(this.components);
				this.contextMenuEventButton.ItemClicked += this.contextMenuEventButton_ItemClicked;
			}
			this.contextMenuEventButton.SuspendLayout();
			this.contextMenuEventButton.Items.Clear();
			this.contextMenuEventButton.Items.Add(new QMenuItem(StringResources.Option.Event[17])
			{
				Index = index,
				Name = "createnewiteminpool"
			});
			int pid = fInteractive ? this.interactiveEventValues[index][this.makeEventModifierIndex()] : this.defaultEventsValues[index];
			CommandButtonInfo commandButtonInfo = CommandButtonManager.PooledItems.FirstOrDefault((CommandButtonInfo cbi) => cbi.PersistentID == pid);
			this.contextMenuEventButton.Items.Add(new QMenuItem(StringResources.Option.Event[19])
			{
				Enabled = (commandButtonInfo != null),
				ButtonInfo = commandButtonInfo,
				Index = index,
				Name = "editcurrentcmd"
			});
			this.contextMenuEventButton.Items.Add(new ToolStripSeparatorEx());
			if (CommandButtonManager.Items1st.Count > 0)
			{
				QMenuItem qmenuItem = new QMenuItem(StringResources.Global.Toolbar[4]);
				this.contextMenuEventButton.Items.Add(qmenuItem);
				foreach (CommandButtonInfo cbi5 in CommandButtonManager.Items1st)
				{
					QMenuItem qmenuItem2 = this.makeEventButtonMenuItem(cbi5, index);
					if (qmenuItem2 != null)
					{
						qmenuItem.DropDown.Items.Add(qmenuItem2);
					}
				}
				qmenuItem.DropDown.ItemClicked += this.contextMenuEventButton_ItemClicked;
			}
			if (CommandButtonManager.Items2nd.Count > 0)
			{
				QMenuItem qmenuItem3 = new QMenuItem(StringResources.Global.Toolbar[5]);
				this.contextMenuEventButton.Items.Add(qmenuItem3);
				foreach (CommandButtonInfo cbi2 in CommandButtonManager.Items2nd)
				{
					QMenuItem qmenuItem4 = this.makeEventButtonMenuItem(cbi2, index);
					if (qmenuItem4 != null)
					{
						qmenuItem3.DropDown.Items.Add(qmenuItem4);
					}
				}
				qmenuItem3.DropDown.ItemClicked += this.contextMenuEventButton_ItemClicked;
			}
			if (CommandButtonManager.VerticalItems.Count > 0)
			{
				QMenuItem qmenuItem5 = new QMenuItem(StringResources.Global.Toolbar[6]);
				this.contextMenuEventButton.Items.Add(qmenuItem5);
				foreach (CommandButtonInfo cbi3 in CommandButtonManager.VerticalItems)
				{
					QMenuItem qmenuItem6 = this.makeEventButtonMenuItem(cbi3, index);
					if (qmenuItem6 != null)
					{
						qmenuItem5.DropDown.Items.Add(qmenuItem6);
					}
				}
				qmenuItem5.DropDown.ItemClicked += this.contextMenuEventButton_ItemClicked;
			}
			if (CommandButtonManager.PooledItems.Count > 0)
			{
				QMenuItem qmenuItem7 = new QMenuItem(StringResources.Option.Commandbar[2]);
				this.contextMenuEventButton.Items.Add(qmenuItem7);
				foreach (CommandButtonInfo cbi4 in CommandButtonManager.PooledItems)
				{
					QMenuItem qmenuItem8 = this.makeEventButtonMenuItem(cbi4, index);
					if (qmenuItem8 != null)
					{
						qmenuItem7.DropDown.Items.Add(qmenuItem8);
					}
				}
				qmenuItem7.DropDown.ItemClicked += this.contextMenuEventButton_ItemClicked;
			}
			this.contextMenuEventButton.ResumeLayout();
			this.contextMenuEventButton.Show(btn, btn.Width, btn.Height);
		}

		void contextMenuEventButton_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				if (e.ClickedItem.Name == "createnewiteminpool")
				{
					CommandButtonInfo commandButtonInfo = this.CreateNewCommandInPool();
					if (commandButtonInfo == null)
					{
						return;
					}
					qmenuItem.ButtonInfo = commandButtonInfo;
					qmenuItem.Image = this.makeEventButtonImage(commandButtonInfo);
				}
				else if (e.ClickedItem.Name == "editcurrentcmd")
				{
					this.EditPoolCommandItemCore(qmenuItem.ButtonInfo, false);
					qmenuItem.Image = this.makeEventButtonImage(qmenuItem.ButtonInfo);
				}
				else if (qmenuItem.ButtonInfo == null)
				{
					return;
				}
				int index = qmenuItem.Index;
				int persistentID = qmenuItem.ButtonInfo.PersistentID;
				if (this.fChoosingEventMenuInteractive)
				{
					this.interactiveEventValues[index][this.makeEventModifierIndex()] = persistentID;
					this.interactiveEventComboBoxes[index].UserEventValue = persistentID;
					this.toolTip.SetToolTip(this.interactiveEventButtons[index], qmenuItem.ButtonInfo.DisplayText);
					this.interactiveEventButtons[index].Image = qmenuItem.Image;
				}
				else
				{
					this.defaultEventsValues[index] = persistentID;
					this.defaultEventButtons[index].Image = qmenuItem.Image;
					this.defaultEventLabels[index].Text = qmenuItem.ButtonInfo.DisplayText;
					this.defaultEventRemoveButtons[index].Enabled = true;
				}
				if (qmenuItem.HasDropDownItems)
				{
					this.contextMenuEventButton.Close(ToolStripDropDownCloseReason.ItemClicked);
				}
			}
		}

		QMenuItem makeEventButtonMenuItem(CommandButtonInfo cbi, int eventIndex)
		{
			if (cbi.Type == CommandType.BuiltIn)
			{
				BuiltinCommandID builtinCommand = cbi.BuiltinCommand;
				if (builtinCommand <= BuiltinCommandID.AppLauncher)
				{
					if (builtinCommand != BuiltinCommandID.Separator && builtinCommand - BuiltinCommandID.Group > 2)
					{
						goto IL_31;
					}
				}
				else if (builtinCommand != BuiltinCommandID.MiscTool && builtinCommand - BuiltinCommandID.RecentFile > 1 && builtinCommand != BuiltinCommandID.FilterBox)
				{
					goto IL_31;
				}
				return null;
			}
			IL_31:
			QMenuItem qmenuItem = new QMenuItem(cbi);
			qmenuItem.Index = eventIndex;
			qmenuItem.Image = this.makeEventButtonImage(cbi);
			if (cbi.SubItems != null && cbi.SubItems.Count > 0)
			{
				qmenuItem.DropDown = new ToolStripDropDownMenu();
				qmenuItem.DropDown.ItemClicked += this.contextMenuEventButton_ItemClicked;
				foreach (CommandButtonInfo cbi2 in cbi.SubItems)
				{
					QMenuItem qmenuItem2 = this.makeEventButtonMenuItem(cbi2, eventIndex);
					if (qmenuItem2 != null)
					{
						qmenuItem.DropDown.Items.Add(qmenuItem2);
					}
				}
			}
			return qmenuItem;
		}

		void btnSelectDefEvent_Click(object sender, EventArgs e)
		{
			Button btn = (Button)sender;
			object[] array = this.defaultEventButtons;
			int index = Array.IndexOf<object>(array, sender);
			this.ShowChooseCommandMenuForEvent(btn, index, false);
		}

		void removeDefaultEventButton_Click(object sender, EventArgs e)
		{
			Control control = (Button)sender;
			object[] array = this.defaultEventRemoveButtons;
			int num = Array.IndexOf<object>(array, sender);
			this.defaultEventsValues[num] = 0;
			this.defaultEventButtons[num].Image = OptionDialog.imageStripFileOps[7];
			this.defaultEventButtons[num].Focus();
			this.defaultEventLabels[num].Text = string.Empty;
			control.Enabled = false;
		}

		void chbEventIncludeSelViewMdlClick_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.fNowLoadingDefaultValue_Event && !this.fNowUpdatingEventModKeys)
			{
				this.viewMiddleClickIncludeSels[this.makeEventModifierIndex()] = this.chbEventIncludeSelViewMdlClick.Checked;
			}
		}

		void cbcAutoShrinkToolbars_ItemCheckedChanged(object sender, QCheckedChangeEventArgs e)
		{
			if (e.Index == 0 || e.Index == 1)
			{
				bool[] disabled = this.cbcAutoShrinkOnSoleTab.Disabled;
				disabled[e.Index] = !this.cbcAutoShrinkToolbars[e.Index];
				this.cbcAutoShrinkOnSoleTab.Disabled = disabled;
			}
		}

		void cbcToolbarOptions_ItemCheckedChanged(object sender, QCheckedChangeEventArgs e)
		{
			if (e.Index == 0)
			{
				this.cbcToolbarOptions.Images[0] = OptionDialog.imageStrip[this.cbcToolbarOptions[0] ? 16 : 15];
			}
		}

		public void InitializeViewExtColors()
		{
			ColorListViewItem.NotSpecifiedText = StringResources.Option.FolderView[61];
			this.lvViewExtColors.BeginUpdate();
			this.lvViewExtColors.Items.Clear();
			if (QEnvironment.InNightMode)
			{
				this.lvViewExtColors.BackColor = ShellColors.Light;
				this.lvViewExtColors.ForeColor = ShellColors.Text;
			}
			foreach (FolderViewItemColor folderViewItemColor in ViewColorManager.Items)
			{
				this.lvViewExtColors.Items.Add(new ColorListViewItem(folderViewItemColor.Value, folderViewItemColor.RawForeColor, folderViewItemColor.RawBackColor, folderViewItemColor.Conditions, folderViewItemColor.Enableds, folderViewItemColor.DynamicForeColor, folderViewItemColor.DynamicBackColor));
			}
			this.lvViewExtColors.EndUpdate();
			this.lvViewExtColors.AutoResizeColumn(1, ColumnHeaderAutoResizeStyle.ColumnContent);
			this.btnChooseViewExtColorFore.Color = SystemColors.WindowText;
			this.btnChooseViewExtColorBack.Color = SystemColors.Window;
		}

		void SaveViewExtColors(RegistryKey rkUser)
		{
			ViewColorManager.Save(rkUser, this.lvViewExtColors.Items.OfType<ColorListViewItem>().SelectMany(delegate(ColorListViewItem lvi)
			{
				IEnumerable<FolderViewItemColor> result;
				try
				{
					result = new FolderViewItemColor[]
					{
						new FolderViewItemColor(lvi.Value, lvi.ForeValue, lvi.BackValue, lvi.Conditions, lvi.Enableds, lvi.DynamicForeColor, lvi.DynamicBackColor)
					};
				}
				catch
				{
					result = Enumerable.Empty<FolderViewItemColor>();
				}
				return result;
			}));
		}

		FolderViewColorConditions BuildViewColorConditions()
		{
			FolderViewColorConditions folderViewColorConditions = (FolderViewColorConditions)0;
			if (this.cbcViewColorTypes[0])
			{
				folderViewColorConditions |= FolderViewColorConditions.Folder;
			}
			if (this.cbcViewColorTypes[1])
			{
				folderViewColorConditions |= FolderViewColorConditions.File;
			}
			if (this.cbcViewColorTypes[2])
			{
				folderViewColorConditions |= FolderViewColorConditions.Drive;
			}
			if (this.cbcViewColorViews[0])
			{
				folderViewColorConditions |= FolderViewColorConditions.Icon;
			}
			if (this.cbcViewColorViews[1])
			{
				folderViewColorConditions |= FolderViewColorConditions.SmallIcon;
			}
			if (this.cbcViewColorViews[2])
			{
				folderViewColorConditions |= FolderViewColorConditions.List;
			}
			if (this.cbcViewColorViews[3])
			{
				folderViewColorConditions |= FolderViewColorConditions.Details;
			}
			if (this.cbcViewColorViews[4])
			{
				folderViewColorConditions |= FolderViewColorConditions.Tile;
			}
			if (this.cbcViewColorViews[5])
			{
				folderViewColorConditions |= FolderViewColorConditions.Content;
			}
			if (this.rbColorLineCondOdd.Checked)
			{
				folderViewColorConditions |= FolderViewColorConditions.Odd;
			}
			else if (this.rbColorLineCondEven.Checked)
			{
				folderViewColorConditions |= FolderViewColorConditions.Even;
			}
			if (this.cbcViewColorSubject[0])
			{
				folderViewColorConditions |= FolderViewColorConditions.FullPath;
			}
			if (this.cbcViewColorSubject[1])
			{
				folderViewColorConditions |= FolderViewColorConditions.PartialMatch;
			}
			if (this.cbcViewColorLocation[0])
			{
				folderViewColorConditions |= FolderViewColorConditions.FolderWindow;
			}
			if (this.cbcViewColorLocation[1])
			{
				folderViewColorConditions |= FolderViewColorConditions.Desktop;
			}
			if (this.cbcViewColorLocation[2])
			{
				folderViewColorConditions |= FolderViewColorConditions.SubfolderMenu;
			}
			return folderViewColorConditions;
		}

		FolderViewColorEnabledConditions BuildEnabledColorConditions()
		{
			FolderViewColorEnabledConditions folderViewColorEnabledConditions = FolderViewColorEnabledConditions.Disabled;
			if (this.gpViewColorTypes.Checked)
			{
				folderViewColorEnabledConditions |= FolderViewColorEnabledConditions.Type;
			}
			if (this.gpViewColorViews.Checked)
			{
				folderViewColorEnabledConditions |= FolderViewColorEnabledConditions.View;
			}
			if (this.gpViewColorLines.Checked)
			{
				folderViewColorEnabledConditions |= FolderViewColorEnabledConditions.Index;
			}
			if (this.gpViewColorLocation.Checked)
			{
				folderViewColorEnabledConditions |= FolderViewColorEnabledConditions.Location;
			}
			return folderViewColorEnabledConditions;
		}

		void UpdateSelectedViewColorItem()
		{
			if (!this.fNowViewColorItemUpdating && this.lvViewExtColors.SelectedItems.Count == 1)
			{
				ColorListViewItem colorListViewItem = (ColorListViewItem)this.lvViewExtColors.SelectedItems[0];
				int color;
				if (colorListViewItem.DynamicForeColor != FolderViewDynamicColor.None)
				{
					color = colorListViewItem.ForeValue;
				}
				else
				{
					color = ViewColorManager.MakeColor(this.btnChooseViewExtColorFore.Color, this.cgViewForeColor.Checked);
				}
				int colorBack;
				if (colorListViewItem.DynamicBackColor != FolderViewDynamicColor.None)
				{
					colorBack = colorListViewItem.BackValue;
				}
				else
				{
					colorBack = ViewColorManager.MakeColor(this.btnChooseViewExtColorBack.Color, this.cgViewBackColor.Checked);
				}
				colorListViewItem.UpdateColors(this.tbViewColorPath.Text, color, colorBack, this.BuildViewColorConditions(), this.BuildEnabledColorConditions(), colorListViewItem.DynamicForeColor, colorListViewItem.DynamicBackColor);
			}
		}

		void UpdateTabPageCustomColor()
		{
			this.tabPageCmptblVw2.Enabled = (this.cgCompatListView.Checked && this.cgCmptblVwExtColors.Checked);
		}

		void UpdateTabPageWatermark()
		{
			this.tabPageCmptblVw3.Enabled = (this.cgCompatListView.Checked && this.cbcCompatListView[2]);
		}

		void cgCompatListView_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateTabPageCustomColor();
			this.UpdateTabPageWatermark();
		}

		void cgCmptblVwExtColors_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateTabPageCustomColor();
		}

		void lvViewExtColors_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.tempDynamicColors = null;
			this.tempLuminosities = null;
			this.fNowViewColorItemUpdating = true;
			try
			{
				if (this.lvViewExtColors.SelectedItems.Count == 1)
				{
					ColorListViewItem colorListViewItem = (ColorListViewItem)this.lvViewExtColors.SelectedItems[0];
					this.tbViewColorPath.Text = colorListViewItem.Value;
					this.cgViewForeColor.Checked = ViewColorManager.IsValidColor(colorListViewItem.ForeValue);
					this.cgViewBackColor.Checked = ViewColorManager.IsValidColor(colorListViewItem.BackValue);
					this.btnChooseViewExtColorFore.Color = colorListViewItem.ForeColor;
					this.btnChooseViewExtColorBack.Color = colorListViewItem.BackColor;
					this.cbcViewColorTypes.InitializeValues(new bool[]
					{
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.Folder),
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.File),
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.Drive)
					}, true);
					this.cbcViewColorViews.InitializeValues(new bool[]
					{
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.Icon),
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.SmallIcon),
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.List),
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.Details),
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.Tile),
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.Content)
					}, true);
					this.rbColorLineCondOdd.Checked = colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.Odd);
					this.rbColorLineCondEven.Checked = colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.Even);
					this.cbcViewColorSubject.InitializeValues(new bool[]
					{
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.FullPath),
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.PartialMatch)
					}, true);
					this.cbcViewColorLocation.InitializeValues(new bool[]
					{
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.FolderWindow),
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.Desktop),
						colorListViewItem.Conditions.HasFlag(FolderViewColorConditions.SubfolderMenu)
					}, true);
					this.gpViewColorTypes.Checked = colorListViewItem.Enableds.HasFlag(FolderViewColorEnabledConditions.Type);
					this.gpViewColorViews.Checked = colorListViewItem.Enableds.HasFlag(FolderViewColorEnabledConditions.View);
					this.gpViewColorLines.Checked = colorListViewItem.Enableds.HasFlag(FolderViewColorEnabledConditions.Index);
					this.gpViewColorLocation.Checked = colorListViewItem.Enableds.HasFlag(FolderViewColorEnabledConditions.Location);
					this.btnViewColorUp.Enabled = (this.btnViewColorDown.Enabled = true);
				}
				else
				{
					this.cgViewForeColor.Checked = (this.cgViewBackColor.Checked = true);
					this.btnChooseViewExtColorFore.Color = SystemColors.WindowText;
					this.btnChooseViewExtColorBack.Color = SystemColors.Window;
					this.tbViewColorPath.Clear();
					this.cbcViewColorTypes.InitializeValues(new bool[3], true);
					this.cbcViewColorViews.InitializeValues(new bool[6], true);
					this.rbColorLineCondOdd.Checked = false;
					this.rbColorLineCondEven.Checked = false;
					this.cbcViewColorSubject.InitializeValues(new bool[2], true);
					this.cbcViewColorLocation.InitializeValues(new bool[3], true);
					this.gpViewColorTypes.Checked = false;
					this.gpViewColorViews.Checked = false;
					this.gpViewColorLines.Checked = false;
					this.gpViewColorLocation.Checked = false;
					this.btnViewColorUp.Enabled = (this.btnViewColorDown.Enabled = false);
				}
				this.btnViewColorRemoveItem.Enabled = (this.lvViewExtColors.SelectedItems.Count > 0);
			}
			finally
			{
				this.fNowViewColorItemUpdating = false;
			}
		}

		void tbViewColorPath_TextChanged(object sender, EventArgs e)
		{
			if (!this.fNowViewColorItemUpdating && this.lvViewExtColors.SelectedItems.Count == 1)
			{
				ColorListViewItem colorListViewItem = (ColorListViewItem)this.lvViewExtColors.SelectedItems[0];
				colorListViewItem.Text = (colorListViewItem.Value = this.tbViewColorPath.Text);
			}
		}

		void cgViewColors_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateSelectedViewColorItem();
		}

		void cbcViewColors_ItemCheckedChanged(object sender, QCheckedChangeEventArgs e)
		{
			this.UpdateSelectedViewColorItem();
		}

		void cgb_ColorConditions_CheckedChange(object sender, EventArgs e)
		{
			this.UpdateSelectedViewColorItem();
		}

		void rbViewLines_CheckedChange(object sender, EventArgs e)
		{
			if (((RadioButton)sender).Checked)
			{
				this.UpdateSelectedViewColorItem();
			}
		}

		void btnChooseViewExtColorForeBack_ColorChanged(object sender, EventArgs e)
		{
			if (this.lvViewExtColors.SelectedItems.Count == 1)
			{
				ColorListViewItem colorListViewItem = (ColorListViewItem)this.lvViewExtColors.SelectedItems[0];
				if (sender == this.btnChooseViewExtColorFore)
				{
					colorListViewItem.DynamicForeColor = FolderViewDynamicColor.None;
				}
				else
				{
					colorListViewItem.DynamicBackColor = FolderViewDynamicColor.None;
				}
			}
			else if (this.tempDynamicColors != null)
			{
				if (sender == this.btnChooseViewExtColorFore)
				{
					this.tempDynamicColors[0] = FolderViewDynamicColor.None;
				}
				else
				{
					this.tempDynamicColors[1] = FolderViewDynamicColor.None;
				}
			}
			this.UpdateSelectedViewColorItem();
		}

		void btnBrowseViewExtColorTarget_Click(object sender, EventArgs e)
		{
			using (FileOpenDialogEx fileOpenDialogEx = new FileOpenDialogEx(false))
			{
				try
				{
					if (Directory.Exists(this.tbViewColorPath.Text))
					{
						using (ShellItem shellItem = new ShellItem(this.tbViewColorPath.Text))
						{
							fileOpenDialogEx.SetFolder(shellItem);
							goto IL_7A;
						}
					}
					if (File.Exists(this.tbViewColorPath.Text))
					{
						using (ShellItem shellItem2 = new ShellItem(Path.GetDirectoryName(this.tbViewColorPath.Text)))
						{
							fileOpenDialogEx.SetFolder(shellItem2);
						}
					}
					IL_7A:;
				}
				catch
				{
				}
				if (DialogResult.OK == fileOpenDialogEx.ShowDialog(base.Handle))
				{
					IShellItemArray shellItemArray = fileOpenDialogEx.ShellItemArray;
					try
					{
						List<IntPtr> list = shellItemArray.ExtractToPidl();
						if (list.Count == 1)
						{
							using (ShellItem shellItem3 = new ShellItem(list[0], true))
							{
								this.tbViewColorPath.Text = shellItem3.Path;
								return;
							}
						}
						list.FreePidls();
					}
					finally
					{
						if (shellItemArray != null)
						{
							Marshal.ReleaseComObject(shellItemArray);
						}
					}
				}
			}
		}

		void btnViewColorAddItem_Click(object sender, EventArgs e)
		{
			string str = this.tbViewColorPath.Text;
			int num = ViewColorManager.MakeColor(this.btnChooseViewExtColorFore.Color, this.cgViewForeColor.Checked);
			int colorBack = ViewColorManager.MakeColor(this.btnChooseViewExtColorBack.Color, this.cgViewBackColor.Checked);
			FolderViewColorConditions conditions = this.BuildViewColorConditions();
			FolderViewColorEnabledConditions enableds = this.BuildEnabledColorConditions();
			try
			{
				new FolderViewItemColor(str, num, colorBack, conditions, enableds, FolderViewDynamicColor.None, FolderViewDynamicColor.None);
			}
			catch (RegularExpressionException)
			{
				MessageBox.Show("Invalid regular expression. -> " + str, "QTTabBar", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			FolderViewDynamicColor[] dynamicColors = new FolderViewDynamicColor[2];
			int[] luminosities = new int[2];
			if (this.lvViewExtColors.SelectedItems.Count == 1)
			{
				ColorListViewItem colorListViewItem = (ColorListViewItem)this.lvViewExtColors.SelectedItems[0];
				dynamicColors[0] = colorListViewItem.DynamicForeColor;
				dynamicColors[1] = colorListViewItem.DynamicBackColor;
				luminosities[0] = colorListViewItem.ForeValue;
				luminosities[1] = colorListViewItem.BackValue;
			}
			else if (this.tempDynamicColors != null)
			{
				dynamicColors[0] = this.tempDynamicColors[0];
				dynamicColors[1] = this.tempDynamicColors[1];
				luminosities[0] = this.tempLuminosities[0];
				luminosities[1] = this.tempLuminosities[1];
			}
			ColorListViewItem colorListViewItem2 = this.lvViewExtColors.Items.OfType<ColorListViewItem>().FirstOrDefault((ColorListViewItem l) => string.Equals(str, l.Value) && conditions == l.Conditions && enableds == l.Enableds && dynamicColors[0] == l.DynamicForeColor && dynamicColors[1] == l.DynamicBackColor && luminosities[0] == l.ForeValue && luminosities[1] == l.BackValue);
			if (colorListViewItem2 == null)
			{
				colorListViewItem2 = new ColorListViewItem(str, num, colorBack, conditions, enableds, dynamicColors[0], dynamicColors[1]);
				if (this.lvViewExtColors.SelectedItems.Count == 1)
				{
					this.lvViewExtColors.Items.Insert(this.lvViewExtColors.SelectedIndices[0] + 1, colorListViewItem2);
				}
				else
				{
					this.lvViewExtColors.Items.Add(colorListViewItem2);
				}
			}
			this.lvViewExtColors.SelectedItems.Clear();
			colorListViewItem2.Selected = true;
			colorListViewItem2.EnsureVisible();
		}

		void btnViewColorRemovePath_Click(object sender, EventArgs e)
		{
			if (this.lvViewExtColors.SelectedItems.Count > 0)
			{
				int num = this.lvViewExtColors.SelectedIndices[0];
				foreach (object obj in this.lvViewExtColors.SelectedItems)
				{
					ListViewItem item = (ListViewItem)obj;
					this.lvViewExtColors.Items.Remove(item);
				}
				if (this.lvViewExtColors.Items.Count > num)
				{
					this.lvViewExtColors.Items[num].Selected = true;
					return;
				}
				if (this.lvViewExtColors.Items.Count > num - 1 && num - 1 > -1)
				{
					this.lvViewExtColors.Items[num - 1].Selected = true;
				}
			}
		}

		void btnViewColorUpDown_Click(object sender, EventArgs e)
		{
			this.lvViewExtColors.MoveSelectedItemUpAndDown(sender == this.btnViewColorUp);
		}

		void lvViewExtColors_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				this.btnViewColorRemoveItem.PerformClick();
			}
			if (e.KeyData == (Keys.RButton | Keys.MButton | Keys.Space | Keys.Control))
			{
				this.btnViewColorUp.PerformClick();
				return;
			}
			if (e.KeyData == (Keys.Back | Keys.Space | Keys.Control))
			{
				this.btnViewColorDown.PerformClick();
			}
		}

		void btnViewColorsDefaultStripes_Click(object sender, EventArgs e)
		{
			if (this.cmsCstmClrPreset.Items.Count == 0)
			{
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(StringResources.Option.FolderView[60]);
				ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem(StringResources.Option.FolderView[72]);
				ToolStripMenuItem toolStripMenuItem3 = new ToolStripMenuItem(StringResources.Option.FolderView[97]);
				ToolStripMenuItem toolStripMenuItem4 = new ToolStripMenuItem(StringResources.Option.FolderView[73]);
				toolStripMenuItem.Name = "stripe";
				toolStripMenuItem2.Name = "exe";
				toolStripMenuItem3.Name = "lnk";
				toolStripMenuItem4.Name = "unicodectrl";
				this.cmsCstmClrPreset.Items.AddRange(new ToolStripItem[]
				{
					toolStripMenuItem,
					toolStripMenuItem2,
					toolStripMenuItem3,
					toolStripMenuItem4
				});
			}
			Rectangle rectangle = this.btnViewColorsDefaultStripes.Parent.RectangleToScreen(this.btnViewColorsDefaultStripes.Bounds);
			this.cmsCstmClrPreset.Show(rectangle.Right, rectangle.Top);
		}

		void cmsCstmClrPreset_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			string name = e.ClickedItem.Name;
			if (!(name == "stripe"))
			{
				if (!(name == "exe"))
				{
					if (!(name == "lnk"))
					{
						if (!(name == "unicodectrl"))
						{
							return;
						}
						string ctrl = "/[\\u0000-\\u001F\\u007F-\\u009F\\u200C-\\u200F\\u2028-\\u202E\\u206A-\\u206F]/";
						ColorListViewItem colorListViewItem = this.lvViewExtColors.Items.Cast<ColorListViewItem>().FirstOrDefault((ColorListViewItem lvi) => lvi.Value == ctrl);
						if (colorListViewItem == null)
						{
							this.lvViewExtColors.Items.Add(new ColorListViewItem(ctrl, 0, ColorTranslator.ToWin32(Color.Red), (FolderViewColorConditions)0, FolderViewColorEnabledConditions.Disabled, FolderViewDynamicColor.None, FolderViewDynamicColor.None));
							return;
						}
						colorListViewItem.ForeValue = 0;
						colorListViewItem.BackValue = ColorTranslator.ToWin32(Color.Red);
						colorListViewItem.ForeColor = Color.Black;
						colorListViewItem.BackColor = Color.Red;
						colorListViewItem.DynamicForeColor = (colorListViewItem.DynamicBackColor = FolderViewDynamicColor.None);
						return;
					}
					else
					{
						string lnk = ".lnk";
						FolderViewColorEnabledConditions folderViewColorEnabledConditions = FolderViewColorEnabledConditions.Type;
						ColorListViewItem colorListViewItem2 = this.lvViewExtColors.Items.Cast<ColorListViewItem>().FirstOrDefault((ColorListViewItem lvi) => lvi.Value == lnk);
						if (colorListViewItem2 == null)
						{
							this.lvViewExtColors.Items.Add(new ColorListViewItem(lnk, ColorTranslator.ToWin32(Color.FromArgb(255, 128, 128)), -1, FolderViewColorConditions.File, folderViewColorEnabledConditions, FolderViewDynamicColor.None, FolderViewDynamicColor.None));
							return;
						}
						colorListViewItem2.ForeValue = ColorTranslator.ToWin32(Color.FromArgb(255, 128, 128));
						colorListViewItem2.BackValue = -1;
						colorListViewItem2.ForeColor = Color.FromArgb(255, 128, 128);
						colorListViewItem2.BackColor = SystemColors.Window;
						colorListViewItem2.Enableds |= folderViewColorEnabledConditions;
						colorListViewItem2.DynamicForeColor = (colorListViewItem2.DynamicBackColor = FolderViewDynamicColor.None);
						return;
					}
				}
				else
				{
					string exe = Environment.GetEnvironmentVariable("PATHEXT") ?? ".COM;.EXE;.BAT;.CMD;.VBS;.VBE;.JS;.JSE;.WSF;.WSH;.MSC";
					exe = "/\\.(" + exe.ToLower().Replace(".", "").Replace(";", "|") + ")$/i";
					FolderViewColorEnabledConditions folderViewColorEnabledConditions2 = FolderViewColorEnabledConditions.Type;
					ColorListViewItem colorListViewItem3 = this.lvViewExtColors.Items.Cast<ColorListViewItem>().FirstOrDefault((ColorListViewItem lvi) => lvi.Value == exe && (lvi.Conditions & FolderViewColorConditions.File) > (FolderViewColorConditions)0);
					if (colorListViewItem3 == null)
					{
						this.lvViewExtColors.Items.Add(new ColorListViewItem(exe, ColorTranslator.ToWin32(Color.Red), -1, FolderViewColorConditions.File, folderViewColorEnabledConditions2, FolderViewDynamicColor.None, FolderViewDynamicColor.None));
						return;
					}
					colorListViewItem3.ForeValue = ColorTranslator.ToWin32(Color.Red);
					colorListViewItem3.BackValue = -1;
					colorListViewItem3.ForeColor = Color.Red;
					colorListViewItem3.BackColor = SystemColors.Window;
					colorListViewItem3.Enableds |= folderViewColorEnabledConditions2;
					colorListViewItem3.DynamicForeColor = (colorListViewItem3.DynamicBackColor = FolderViewDynamicColor.None);
					return;
				}
			}
			else
			{
				int num = ColorTranslator.ToWin32(ControlColors.StripeBackground2);
				int num2 = ViewColorManager.MakeColor(SystemColors.WindowText, false);
				FolderViewColorConditions cond = FolderViewColorConditions.Details | FolderViewColorConditions.Odd;
				FolderViewColorEnabledConditions enableds = FolderViewColorEnabledConditions.View | FolderViewColorEnabledConditions.Index;
				ColorListViewItem colorListViewItem4 = this.lvViewExtColors.Items.Cast<ColorListViewItem>().FirstOrDefault((ColorListViewItem lvi) => lvi.Value.Length == 0 && lvi.Conditions == cond && lvi.Enableds == enableds);
				if (colorListViewItem4 == null)
				{
					this.lvViewExtColors.Items.Add(new ColorListViewItem(string.Empty, num2, num, cond, enableds, FolderViewDynamicColor.None, FolderViewDynamicColor.None));
					return;
				}
				colorListViewItem4.ForeValue = num2;
				colorListViewItem4.BackValue = num;
				colorListViewItem4.ForeColor = SystemColors.WindowText;
				colorListViewItem4.BackColor = ColorTranslator.FromWin32(num);
				colorListViewItem4.DynamicForeColor = (colorListViewItem4.DynamicBackColor = FolderViewDynamicColor.None);
				return;
			}
		}

		void btnWatermarks_Click(object sender, EventArgs e)
		{
			string fileName = string.Empty;
			TextBox textBox = this.tbWatermark_Doc;
			if (sender == this.btnWatermark_Def)
			{
				fileName = this.tbWatermark_Def.Text;
				textBox = this.tbWatermark_Def;
			}
			else if (sender == this.btnWatermark_Doc)
			{
				fileName = this.tbWatermark_Doc.Text;
			}
			else if (sender == this.btnWatermark_Pct)
			{
				fileName = this.tbWatermark_Pct.Text;
				textBox = this.tbWatermark_Pct;
			}
			else if (sender == this.btnWatermark_Msc)
			{
				fileName = this.tbWatermark_Msc.Text;
				textBox = this.tbWatermark_Msc;
			}
			else if (sender == this.btnWatermark_Mov)
			{
				fileName = this.tbWatermark_Mov.Text;
				textBox = this.tbWatermark_Mov;
			}
			using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
			{
				openFileDialog.Filter = "Image Files(*.PNG;*.BMP;*.JPG;*.GIF)|*.PNG;*.BMP;*.JPG;*.GIF";
				openFileDialog.FileName = fileName;
				if (DialogResult.OK == openFileDialog.ShowDialog(this))
				{
					textBox.Text = openFileDialog.FileName;
				}
			}
		}

		void cbcCompatListView_ItemCheckedChanged(object sender, QCheckedChangeEventArgs e)
		{
			this.UpdateTabPageWatermark();
		}

		void cbcSelectedColumnColor_ItemCheckedChanged(object sender, QCheckedChangeEventArgs e)
		{
			if (e.Checked)
			{
				if (e.Index == 0)
				{
					this.cbcSelectedColumnColor[1] = false;
				}
				else if (e.Index == 1)
				{
					this.cbcSelectedColumnColor[0] = false;
				}
			}
			if (e.Index == 2)
			{
				this.lblSelClmnLuminosity.Enabled = (this.trackBarSelClmnLum.Enabled = e.Checked);
			}
		}

		void btnDynamicColors_Click(object sender, EventArgs e)
		{
			bool flag = sender == this.btnDynamicColorFore;
			ColorListViewItem colorListViewItem = null;
			FolderViewDynamicColor folderViewDynamicColor = FolderViewDynamicColor.Accent;
			int lum = (int)(100.0 * new HSLColor(ViewColorManager.AccentColorCache.ColorRef).Luminosity / 240.0);
			if (this.lvViewExtColors.SelectedItems.Count == 1)
			{
				colorListViewItem = (ColorListViewItem)this.lvViewExtColors.SelectedItems[0];
				folderViewDynamicColor = (flag ? colorListViewItem.DynamicForeColor : colorListViewItem.DynamicBackColor);
				lum = ((folderViewDynamicColor == FolderViewDynamicColor.None) ? 50 : (flag ? colorListViewItem.ForeValue : colorListViewItem.BackValue));
			}
			using (DynamicColorForm dynamicColorForm = new DynamicColorForm(folderViewDynamicColor, lum))
			{
				if (DialogResult.OK == dynamicColorForm.ShowDialog(this))
				{
					if (colorListViewItem != null)
					{
						if (flag)
						{
							colorListViewItem.DynamicForeColor = dynamicColorForm.DynamicColor;
							colorListViewItem.ForeValue = dynamicColorForm.Luminosity;
							colorListViewItem.ForeColor = (this.btnChooseViewExtColorFore.Color = ViewColorManager.GetCurrentDynamicColor(dynamicColorForm.DynamicColor, (double)dynamicColorForm.Luminosity / 100.0));
						}
						else
						{
							colorListViewItem.DynamicBackColor = dynamicColorForm.DynamicColor;
							colorListViewItem.BackValue = dynamicColorForm.Luminosity;
							colorListViewItem.BackColor = (this.btnChooseViewExtColorBack.Color = ViewColorManager.GetCurrentDynamicColor(dynamicColorForm.DynamicColor, (double)dynamicColorForm.Luminosity / 100.0));
						}
					}
					else
					{
						if (this.tempDynamicColors == null)
						{
							this.tempDynamicColors = new FolderViewDynamicColor[2];
						}
						if (flag)
						{
							this.tempDynamicColors[0] = dynamicColorForm.DynamicColor;
						}
						else
						{
							this.tempDynamicColors[1] = dynamicColorForm.DynamicColor;
						}
						if (this.tempLuminosities == null)
						{
							this.tempLuminosities = new int[2];
						}
						if (flag)
						{
							this.tempLuminosities[0] = dynamicColorForm.Luminosity;
						}
						else
						{
							this.tempLuminosities[1] = dynamicColorForm.Luminosity;
						}
					}
				}
			}
		}

		void TrackBarSelClmnLum_ValueChanged(object sender, EventArgs e)
		{
			this.lblSelClmnLuminosity.Text = StringResources.Option.FolderView[104] + " : " + this.trackBarSelClmnLum.Value.ToString();
		}

		void InitializeDefaultLocExtra()
		{
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(false))
				{
					if (registryKey != null)
					{
						byte[] idl = registryKey.GetValue("DefaultTabLocationExtra2nd") as byte[];
						byte[] idl2 = registryKey.GetValue("DefaultTabLocationExtra3rd") as byte[];
						if (!ShellMethods.IsIDLNullOrEmpty(idl))
						{
							using (ShellItem shellItem = new ShellItem(idl, false))
							{
								if (shellItem.Available)
								{
									this.tbDefaultLocExtraViewBottom.InitializeLocation(shellItem);
								}
							}
						}
						if (!ShellMethods.IsIDLNullOrEmpty(idl2))
						{
							using (ShellItem shellItem2 = new ShellItem(idl2, false))
							{
								if (shellItem2.Available)
								{
									this.tbDefaultLocExtraViewLeft.InitializeLocation(shellItem2);
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			if (this.tbDefaultLocExtraViewBottom.ItemIDList == null)
			{
				this.tbDefaultLocExtraViewBottom.InitializeLocation(ShellItem.RootItemIDList);
			}
			if (this.tbDefaultLocExtraViewLeft.ItemIDList == null)
			{
				this.tbDefaultLocExtraViewLeft.InitializeLocation(ShellItem.RootItemIDList);
			}
		}

		void SaveExtraViewDefaultLocs(RegistryKey rkUser)
		{
			rkUser.SetValue("DefaultTabLocationExtra2nd", this.tbDefaultLocExtraViewBottom.ItemIDList ?? new byte[0]);
			rkUser.SetValue("DefaultTabLocationExtra3rd", this.tbDefaultLocExtraViewLeft.ItemIDList ?? new byte[0]);
		}

		void cbcExtraViews_ItemCheckedChanged(object sender, QCheckedChangeEventArgs e)
		{
			if (e.Index == 5)
			{
				if (sender == this.cbcExtraViewBottom)
				{
					this.tbDefaultLocExtraViewBottom.Enabled = (this.btnDefaultLocExtraViewBottom.Enabled = e.Checked);
					return;
				}
				this.tbDefaultLocExtraViewLeft.Enabled = (this.btnDefaultLocExtraViewLeft.Enabled = e.Checked);
			}
		}

		static int TabRenderingModeFromConfig(int config)
		{
			switch (config)
			{
			case 0:
				return 1;
			case 1:
				return 2;
			case 2:
				return 3;
			case 3:
				return 0;
			default:
				return 0;
			}
		}

		static int ConfigFromTabRenderingMode(int selectedIndex)
		{
			switch (selectedIndex)
			{
			case 0:
				return 3;
			case 1:
				return 0;
			case 2:
				return 1;
			case 3:
				return 2;
			default:
				return 3;
			}
		}

		static int MenuRenderingModeFromConfig()
		{
			int num = Config.Get(Scts.MenuRenderer);
			switch (Config.Get(Scts.MenuRendererEx))
			{
			case 0:
				switch (num)
				{
				case 0:
					return 2;
				case 1:
					return 1;
				case 2:
					return 0;
				case 3:
					return 3;
				default:
					if (QEnvironment.IsWindows7)
					{
						return 2;
					}
					if (!QEnvironment.IsWindows8)
					{
						return 4;
					}
					return 3;
				}
				break;
			case 1:
				return 4;
			case 2:
				return 5;
			default:
				if (QEnvironment.IsWindows7)
				{
					return 2;
				}
				if (!QEnvironment.IsWindows8)
				{
					return 4;
				}
				return 3;
			}
		}

		static int ConfigFromMenuRenderingMode(int selectedIndex)
		{
			if (selectedIndex >= 4)
			{
				Config.Set(Scts.MenuRendererEx, selectedIndex - 3);
				return 0;
			}
			Config.Set(Scts.MenuRendererEx, 0);
			switch (selectedIndex)
			{
			case 0:
				return 2;
			case 1:
				return 1;
			case 3:
				return 3;
			}
			return 0;
		}

		void btnBrowseTabImage_Click(object sender, EventArgs e)
		{
			OptionDialog.BrowseImagePath(this.tbTabImagePath, StringResources.Option.Appearance[15]);
		}

		void btnChooseTabFont_Click(object sender, EventArgs e)
		{
			try
			{
				using (FontDialog fontDialog = new FontDialog())
				{
					fontDialog.Font = this.btnChooseTabFont.Font;
					fontDialog.AllowVerticalFonts = false;
					if (DialogResult.OK == fontDialog.ShowDialog())
					{
						this.btnChooseTabFont.Font = fontDialog.Font;
					}
				}
			}
			catch
			{
				SystemSounds.Hand.Play();
			}
		}

		void btnTabTextDefault_Click(object sender, EventArgs e)
		{
			this.btnActTxtClr.Color = Color.Black;
			this.btnInactTxtClr.Color = Color.Black;
			this.btnShadowAct.Color = Color.Silver;
			this.btnShadowIna.Color = Color.White;
			this.btnChooseClassicHiliteColor.Color = SystemColors.Highlight;
			this.btnChooseTabFont.Font = null;
		}

		void btnBrowseToolbarImage_Click(object sender, EventArgs e)
		{
			using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
			{
				openFileDialog.Filter = "Image Files(*.PNG;*.BMP;*.JPG;*.GIF)|*.PNG;*.BMP;*.JPG;*.GIF";
				openFileDialog.FileName = this.tbToolbarImage.Text;
				openFileDialog.RestoreDirectory = true;
				openFileDialog.Title = "Toolbar background image";
				if (DialogResult.OK == openFileDialog.ShowDialog())
				{
					this.tbToolbarImage.Text = openFileDialog.FileName;
				}
			}
		}

		void btnDownloadSkinImages_Click(object sender, EventArgs e)
		{
			AppLauncher.ExecuteDistributionTools(2);
		}

		void lnTabWidthMaxMin_ValueChanged(object sender, EventArgs e)
		{
			if (sender == this.lnTabWidthMax)
			{
				if (this.lnTabWidthMax.Value < this.lnTabWidthMin.Value)
				{
					this.lnTabWidthMax.Value = this.lnTabWidthMin.Value;
					return;
				}
			}
			else if (this.lnTabWidthMin.Value > this.lnTabWidthMax.Value)
			{
				this.lnTabWidthMin.Value = this.lnTabWidthMax.Value;
			}
		}

		void lcTabSizeMode_SelectedIndexChanged(object sender, EventArgs e)
		{
			switch (this.lcTabSizeMode.SelectedIndex)
			{
			case 0:
				this.lnTabWidth.Enabled = (this.lnTabWidthMax.Enabled = (this.lnTabWidthMin.Enabled = (this.lnTabWidth.Visible = (this.lnTabWidthMax.Visible = (this.lnTabWidthMin.Visible = false)))));
				return;
			case 1:
				this.lnTabWidth.Enabled = (this.lnTabWidth.Visible = true);
				this.lnTabWidthMax.Enabled = (this.lnTabWidthMin.Enabled = (this.lnTabWidthMax.Visible = (this.lnTabWidthMin.Visible = false)));
				return;
			case 2:
				this.lnTabWidthMax.Enabled = (this.lnTabWidthMin.Enabled = (this.lnTabWidthMax.Visible = (this.lnTabWidthMin.Visible = true)));
				this.lnTabWidth.Enabled = (this.lnTabWidth.Visible = false);
				return;
			default:
				return;
			}
		}

		void lcTabDrawMode_SelectedIndexChanged(object sender, EventArgs e)
		{
			int num = this.tlpTabBackground.Top + this.pnlTabBackgroundMode.Bottom + this.pnlTabImageDistributor.Height + 10;
			switch (this.lcTabDrawMode.SelectedIndex)
			{
			case 0:
			case 1:
				this.pnlTabSkin.Visible = (this.pnlTabClassic.Visible = false);
				this.tlpTabBackground.Height = this.pnlTabBackgroundMode.Height + this.pnlTabImageDistributor.Height;
				this.gpTabBackGround.Height = num;
				return;
			case 2:
				this.pnlTabSkin.Visible = true;
				this.pnlTabClassic.Visible = false;
				this.tlpTabBackground.Height = this.pnlTabBackgroundMode.Height + this.pnlTabSkin.Height + this.pnlTabSkin.Margin.Vertical + this.pnlTabImageDistributor.Height;
				this.gpTabBackGround.Height = num + this.pnlTabSkin.Height + this.pnlTabSkin.Margin.Vertical;
				return;
			case 3:
				this.pnlTabSkin.Visible = false;
				this.pnlTabClassic.Visible = true;
				this.tlpTabBackground.Height = this.pnlTabBackgroundMode.Height + this.pnlTabClassic.Height + this.pnlTabClassic.Margin.Vertical + this.pnlTabImageDistributor.Height;
				this.gpTabBackGround.Height = num + this.pnlTabClassic.Height + this.pnlTabClassic.Margin.Vertical;
				return;
			default:
				return;
			}
		}

		void lnTabPadding_CheckedChanged(object sender, EventArgs e)
		{
			this.nudTabPaddingR.Enabled = this.lnTabPadding.Checked;
		}

		void btnBrowseTabCloseButtonImage_Click(object sender, EventArgs e)
		{
			OptionDialog.BrowseImagePath(this.tbTabCloseButtonImage, StringResources.Option.Appearance[51]);
		}

		void btnBrowseTabLockImage_Click(object sender, EventArgs e)
		{
			OptionDialog.BrowseImagePath(this.tbTabLockImage, StringResources.Option.Appearance[57]);
		}

		void chbTabCloseButton_CheckedChanged(object sender, EventArgs e)
		{
			this.tbTabCloseButtonImage.Enabled = (this.btnBrowseTabCloseButtonImage.Enabled = this.chbTabCloseButtonSkin.Checked);
		}

		void chbTabLockImage_CheckedChanged(object sender, EventArgs e)
		{
			this.tbTabLockImage.Enabled = (this.btnBrowseTabLockImage.Enabled = this.chbTabLockSkin.Checked);
		}

		void btnChooseMenuFont_Click(object sender, EventArgs e)
		{
			try
			{
				using (FontDialog fontDialog = new FontDialog())
				{
					fontDialog.Font = this.btnChooseMenuFont.Font;
					fontDialog.ShowEffects = false;
					fontDialog.AllowVerticalFonts = false;
					if (DialogResult.OK == fontDialog.ShowDialog())
					{
						this.btnChooseMenuFont.Font = fontDialog.Font;
					}
				}
			}
			catch
			{
				SystemSounds.Hand.Play();
			}
		}

		void btnMenuFontDefault_Click(object sender, EventArgs e)
		{
			this.btnChooseMenuFont.Font = null;
		}

		void InitializeTreeView_Group()
		{
			this.tnGroupsRoot = new TreeNode(StringResources.Option.OptionGenre[11]);
			this.tnGroupsRoot.ImageKey = (this.tnGroupsRoot.SelectedImageKey = "tab_group");
			this.treeViewGroup.BeginUpdate();
			foreach (GroupItemInfo groupItemInfo in GroupManager.Items)
			{
				if (groupItemInfo.Items.Count > 0)
				{
					OptionDialog.TreeNodeEx treeNodeEx = new OptionDialog.TreeNodeEx(groupItemInfo.Name);
					treeNodeEx.GroupColor = groupItemInfo.Color;
					if (groupItemInfo.HasValidColor)
					{
						treeNodeEx.ForeColor = ColorTranslator.FromWin32(groupItemInfo.Color);
					}
					if (groupItemInfo.IsStartUp)
					{
						treeNodeEx.NodeFont = this.fntStartUpGroup;
					}
					bool flag = true;
					for (int i = 0; i < groupItemInfo.Items.Count; i++)
					{
						string text = groupItemInfo.EnsurePath(i);
						string text2 = PathString.MakeTooltipText(text, groupItemInfo.Items[i]);
						OptionDialog.TreeNodeEx treeNodeEx2 = new OptionDialog.TreeNodeEx(text2);
						treeNodeEx2.Name = text;
						treeNodeEx2.IDL = groupItemInfo.Items[i];
						treeNodeEx2.Tag = groupItemInfo.Items[i];
						treeNodeEx2.SetChecked(groupItemInfo.ItemIsLocked(i));
						treeNodeEx2.ToolTipText = text2;
						treeNodeEx2.SetImageReservationKey(text, null);
						if (text == null || PathString.IsNetwork(text))
						{
							this.existencePendingGroupNodes[(ItemIDList)groupItemInfo.Items[i]] = treeNodeEx2;
						}
						else
						{
							using (ShellItem shellItem = new ShellItem(groupItemInfo.Items[i], base.Handle, ResolveOption.Silent, 50, false))
							{
								if (!shellItem.Available)
								{
									this.existencePendingGroupNodes[(ItemIDList)groupItemInfo.Items[i]] = treeNodeEx2;
								}
							}
						}
						treeNodeEx.Nodes.Add(treeNodeEx2);
						if (flag)
						{
							treeNodeEx.IDL = groupItemInfo.Items[i];
							if (string.IsNullOrEmpty(groupItemInfo.IconResource))
							{
								treeNodeEx.SetImageReservationKey(text, null);
							}
							else
							{
								treeNodeEx.ImageKey = (treeNodeEx.SelectedImageKey = Graphic.EnsureImageKeyFromIconResource(groupItemInfo.IconResource, OptionDialog.imageList));
							}
							flag = false;
						}
					}
					if (treeNodeEx.Nodes.Count > 0)
					{
						this.tnGroupsRoot.Nodes.Add(treeNodeEx);
						treeNodeEx.Tag = new MenuItemArguments(groupItemInfo.Name, null, null, groupItemInfo.KeyboardShortcut, MenuGenre.Group)
						{
							IconResource = groupItemInfo.IconResource
						};
					}
				}
				else
				{
					TreeNode treeNode = new TreeNode("----------- Separator -----------");
					treeNode.Tag = OptionDialog.MIA_GROUPSEP;
					treeNode.ForeColor = SystemColors.GrayText;
					treeNode.ImageKey = (treeNode.SelectedImageKey = "noimage");
					this.tnGroupsRoot.Nodes.Add(treeNode);
				}
			}
			this.treeViewGroup.Nodes.Add(this.tnGroupsRoot);
			this.treeViewGroup.SelectedNode = this.tnGroupsRoot;
			this.tnGroupsRoot.Expand();
			this.treeViewGroup.EndUpdate();
		}

		void SaveGroupTreeView()
		{
			List<GroupItemInfo> list = new List<GroupItemInfo>();
			foreach (object obj in this.tnGroupsRoot.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				MenuItemArguments menuItemArguments = (MenuItemArguments)treeNode.Tag;
				if (menuItemArguments == OptionDialog.MIA_GROUPSEP)
				{
					list.Add(new GroupItemInfo(string.Empty));
				}
				else if (treeNode.Nodes.Count > 0)
				{
					string text = treeNode.Text;
					if (text.Length > 0)
					{
						GroupItemInfo groupItemInfo = new GroupItemInfo(text);
						foreach (object obj2 in treeNode.Nodes)
						{
							TreeNode treeNode2 = (TreeNode)obj2;
							byte[] array = treeNode2.Tag as byte[];
							if (!ShellMethods.IsIDLNullOrEmpty(array))
							{
								groupItemInfo.Add(array, treeNode2.Checked);
							}
						}
						if (groupItemInfo.Items.Count > 0)
						{
							groupItemInfo.IsStartUp = (treeNode.NodeFont == this.fntStartUpGroup);
							groupItemInfo.KeyboardShortcut = OptionDialog.makeKeyShortcutVal(menuItemArguments.KeyShortcut);
							groupItemInfo.IconResource = menuItemArguments.IconResource;
							groupItemInfo.Color = ((OptionDialog.TreeNodeEx)treeNode).GroupColor;
							list.Add(groupItemInfo);
						}
					}
				}
			}
			GroupManager.Initialize(list, false);
		}

		bool CheckKeyExistence_Group(Keys keys, TreeNode tnCurrent)
		{
			foreach (object obj in this.tnGroupsRoot.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				if (treeNode != tnCurrent && treeNode.Tag != null && treeNode.Tag is MenuItemArguments)
				{
					MenuItemArguments menuItemArguments = (MenuItemArguments)treeNode.Tag;
					if ((menuItemArguments.KeyShortcut & -1048577) == (int)keys)
					{
						string strMessage = string.Format(StringResources.Option.KeyShortcut[12], KeyShortcuts.ToString(keys), treeNode.Text);
						if (DialogResult.OK == MessageForm.Show(base.Handle, strMessage, StringResources.Option.KeyShortcut[13], MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
						{
							menuItemArguments.KeyShortcut = 0;
							if (treeNode == this.treeViewGroup.SelectedNode)
							{
								this.chbGroupKey.Checked = false;
								this.tbGroupKey.Text = "";
							}
							return true;
						}
						return false;
					}
				}
			}
			return true;
		}

		void treeViewGroup_AfterSelect(object sender, TreeViewEventArgs e)
		{
			this.fSuppressTextChangeEvent_Group = true;
			int level = e.Node.Level;
			if (level == 0)
			{
				this.btnAddPlaceToGroup.Enabled = (this.btnRemoveGroup.Enabled = (this.btnStartUpGroup.Enabled = (this.btnUpGroup.Enabled = (this.btnDownGroup.Enabled = (this.btnCreateQTGFile.Enabled = (this.btnLockGroupSubItem.Enabled = (this.btnGroupSetIcon.Enabled = (this.btnGroupClearIcon.Enabled = false))))))));
				this.chbGroupKey.Checked = false;
				this.tbGroupKey.Clear();
				this.chbGroupKey.Enabled = (this.tbGroupKey.Enabled = false);
				this.chbGroupColor.Checked = (this.chbGroupColor.Enabled = (this.btnChooseColorGroup.Enabled = false));
				this.btnChooseColorGroup.Color = Color.Transparent;
				this.fSuppressTextChangeEvent_Group = false;
				return;
			}
			MenuItemArguments menuItemArguments = e.Node.Tag as MenuItemArguments;
			if (menuItemArguments != null && menuItemArguments == OptionDialog.MIA_GROUPSEP)
			{
				this.btnStartUpGroup.Enabled = (this.btnCreateQTGFile.Enabled = (this.btnLockGroupSubItem.Enabled = (this.btnGroupSetIcon.Enabled = (this.btnGroupClearIcon.Enabled = false))));
				this.tbGroupKey.Clear();
				this.btnAddPlaceToGroup.Enabled = (this.chbGroupKey.Checked = (this.chbGroupKey.Enabled = (this.tbGroupKey.Enabled = false)));
				this.btnUpGroup.Enabled = (this.btnDownGroup.Enabled = true);
				this.chbGroupColor.Checked = (this.chbGroupColor.Enabled = (this.btnChooseColorGroup.Enabled = false));
				this.btnChooseColorGroup.Color = Color.Transparent;
			}
			else
			{
				this.chbGroupKey.Enabled = (this.btnCreateQTGFile.Enabled = true);
				int groupColor;
				if (level == 2)
				{
					menuItemArguments = (e.Node.Parent.Tag as MenuItemArguments);
					groupColor = ((OptionDialog.TreeNodeEx)e.Node.Parent).GroupColor;
				}
				else
				{
					groupColor = ((OptionDialog.TreeNodeEx)e.Node).GroupColor;
				}
				if (menuItemArguments != null)
				{
					this.chbGroupKey.Checked = ((menuItemArguments.KeyShortcut & 1048576) != 0);
					this.tbGroupKey.Text = KeyShortcuts.ToString((Keys)(menuItemArguments.KeyShortcut & -1048577));
				}
				else
				{
					this.chbGroupKey.Checked = false;
					this.tbGroupKey.Text = string.Empty;
				}
				this.tbGroupKey.Enabled = this.chbGroupKey.Checked;
				this.chbGroupColor.Enabled = true;
				this.btnChooseColorGroup.Color = ColorTranslator.FromWin32(groupColor & 16777215);
				this.chbGroupColor.Checked = (this.btnChooseColorGroup.Enabled = ViewColorManager.IsValidColor(groupColor));
				this.btnAddPlaceToGroup.Enabled = (this.btnStartUpGroup.Enabled = (this.btnLockGroupSubItem.Enabled = true));
			}
			this.btnRemoveGroup.Enabled = true;
			this.btnGroupSetIcon.Enabled = (this.btnAddGroupSeparator.Enabled = (level != 2));
			this.btnGroupClearIcon.Enabled = (menuItemArguments != null && !string.IsNullOrEmpty(menuItemArguments.IconResource));
			int count = e.Node.Parent.Nodes.Count;
			if (count > 1)
			{
				if (e.Node.Index == 0)
				{
					this.btnUpGroup.Enabled = false;
					this.btnDownGroup.Enabled = true;
				}
				else if (e.Node.Index == count - 1)
				{
					this.btnUpGroup.Enabled = true;
					this.btnDownGroup.Enabled = false;
				}
				else
				{
					this.btnUpGroup.Enabled = (this.btnDownGroup.Enabled = true);
				}
			}
			else
			{
				this.btnUpGroup.Enabled = (this.btnDownGroup.Enabled = false);
			}
			this.fSuppressTextChangeEvent_Group = false;
		}

		void treeViewGroup_KeyDown(object sender, KeyEventArgs e)
		{
			TreeNode selectedNode = this.treeViewGroup.SelectedNode;
			if (selectedNode != null && selectedNode.Level > 0)
			{
				Keys keyCode = e.KeyCode;
				if (keyCode <= Keys.Down)
				{
					if (keyCode != Keys.Up)
					{
						if (keyCode != Keys.Down)
						{
							return;
						}
						if ((e.Modifiers == Keys.Alt || e.Modifiers == Keys.Control) && this.btnDownGroup.Enabled)
						{
							this.btnDownGroup.PerformClick();
							e.Handled = true;
						}
					}
					else if ((e.Modifiers == Keys.Alt || e.Modifiers == Keys.Control) && this.btnUpGroup.Enabled)
					{
						this.btnUpGroup.PerformClick();
						e.Handled = true;
						return;
					}
				}
				else
				{
					if (keyCode == Keys.Delete)
					{
						this.btnRemoveGroup.PerformClick();
						return;
					}
					if (keyCode != Keys.F2)
					{
						return;
					}
					selectedNode.BeginEdit();
					return;
				}
			}
		}

		void treeViewGroup_BeforeLabelEdit(object sender, NodeLabelEditEventArgs e)
		{
			if (e.Node.Level == 0 || e.Node.Tag == OptionDialog.MIA_GROUPSEP)
			{
				e.CancelEdit = true;
				return;
			}
			this.fNowLabelEditing = true;
			if (e.Node.Level == 2 && e.Node.Text != e.Node.Name)
			{
				IntPtr intPtr = PInvoke.SendMessage(this.treeViewGroup.Handle, 4367, IntPtr.Zero, IntPtr.Zero);
				if (intPtr != IntPtr.Zero)
				{
					IntPtr intPtr2 = Marshal.StringToCoTaskMemUni(e.Node.Name);
					PInvoke.SendMessage(intPtr, 12, IntPtr.Zero, intPtr2);
					Marshal.FreeCoTaskMem(intPtr2);
				}
			}
		}

		void treeViewGroup_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
		{
			this.fNowLabelEditing = false;
			if (e.Label != null)
			{
				if (e.Label.Length == 0 || (e.Node.Level == 1 && e.Label.Length > 128))
				{
					SystemSounds.Beep.Play();
					e.CancelEdit = true;
					e.Node.BeginEdit();
					return;
				}
				if (e.Node.Level == 1)
				{
					TreeNode node = e.Node;
					string text = OptionDialog.CreateUniqueName(e.Label, node, node.Parent);
					e.CancelEdit = !string.Equals(e.Label, text, StringComparison.OrdinalIgnoreCase);
					node.Text = text;
					return;
				}
				if (e.Node.Level == 2 && !string.Equals(e.Node.Text, e.Label))
				{
					string text2 = PathString.ExpandEnvironmentVariables(PathString.SanitizePathString(e.Label));
					if (text2.Length == 0)
					{
						e.CancelEdit = true;
						e.Node.BeginEdit();
						return;
					}
					if (text2.Length > 3)
					{
						text2 = text2.Trim().TrimEnd(new char[]
						{
							'\\'
						});
					}
					if (text2.Length == 2 && text2[1] == ':' && 'a' <= text2.ToLower()[0] && text2.ToLower()[0] <= 'z')
					{
						text2 += "\\";
					}
					using (ShellItem shellItem = new ShellItem(text2, base.Handle, ResolveOption.UI, Config.ResolverLongTimeout))
					{
						if (shellItem.Available)
						{
							if (shellItem.IsFolder)
							{
								string text3 = PathString.MakeTooltipText(text2, shellItem.IDL);
								e.Node.EndEdit(true);
								e.CancelEdit = true;
								e.Node.Text = text3;
								e.Node.Name = text2;
								e.Node.ToolTipText = text2;
								e.Node.ImageKey = (e.Node.SelectedImageKey = Graphic.GetImageKey(text2, shellItem.IDL, null, e.Node.ImageKey, OptionDialog.imageList, false));
								e.Node.Tag = shellItem.IDL;
								if (e.Node.Index == 0)
								{
									MenuItemArguments menuItemArguments = e.Node.Parent.Tag as MenuItemArguments;
									if (menuItemArguments == null || string.IsNullOrEmpty(menuItemArguments.IconResource))
									{
										e.Node.Parent.ImageKey = (e.Node.Parent.SelectedImageKey = e.Node.ImageKey);
									}
								}
							}
							else
							{
								e.CancelEdit = true;
								e.Node.BeginEdit();
							}
						}
						else
						{
							if (DialogResult.OK == MessageForm.Show(base.Handle, string.Format(StringResources.Option._Option[3], text2), StringResources.Option._Option[4], MessageBoxButtons.OKCancel, MessageBoxIcon.None))
							{
								using (ShellItem shellItem2 = new ShellItem(ShellMethods.GetSimpleIDListFromPath(text2, FileAttributes.Directory), true))
								{
									if (shellItem2.Available)
									{
										string text4 = PathString.MakeTooltipText(text2, shellItem2.IDL);
										e.Node.EndEdit(true);
										e.CancelEdit = true;
										e.Node.Text = text4;
										e.Node.Name = text2;
										e.Node.ToolTipText = text2;
										e.Node.ImageKey = (e.Node.SelectedImageKey = Graphic.GetImageKey(text2, shellItem2.IDL, null, e.Node.ImageKey, OptionDialog.imageList, false));
										e.Node.Tag = shellItem2.IDL;
										if (e.Node.Index == 0)
										{
											MenuItemArguments menuItemArguments2 = e.Node.Parent.Tag as MenuItemArguments;
											if (menuItemArguments2 == null || string.IsNullOrEmpty(menuItemArguments2.IconResource))
											{
												e.Node.Parent.ImageKey = (e.Node.Parent.SelectedImageKey = e.Node.ImageKey);
											}
										}
										return;
									}
									MessageBox.Show("Failed to create pidl.");
								}
							}
							e.CancelEdit = true;
							e.Node.BeginEdit();
						}
					}
				}
			}
		}

		void btnNewGroupItem_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewGroup.SelectedNode;
			int index = (selectedNode == null || selectedNode.Level == 0) ? this.tnGroupsRoot.Nodes.Count : (selectedNode.Index + 1);
			string text = OptionDialog.CreateUniqueName("NewGroup", null, this.tnGroupsRoot);
			OptionDialog.TreeNodeEx treeNodeEx = new OptionDialog.TreeNodeEx(text);
			treeNodeEx.Tag = new MenuItemArguments(text, null, null, 0, MenuGenre.Group);
			this.tnGroupsRoot.Nodes.Insert(index, treeNodeEx);
			this.treeViewGroup.SelectedNode = treeNodeEx;
			treeNodeEx.BeginEdit();
		}

		void btnAddPlaceToGroup_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewGroup.SelectedNode;
			if (selectedNode != null && selectedNode.Level != 0)
			{
				using (FolderBrowserDialogEx folderBrowserDialogEx = new FolderBrowserDialogEx())
				{
					if (folderBrowserDialogEx.ShowDialog(base.Handle) == DialogResult.OK)
					{
						using (ShellItem shellItem = new ShellItem(folderBrowserDialogEx.PIDL, true))
						{
							if (shellItem.Available)
							{
								string path = shellItem.Path;
								string text = PathString.MakeTooltipText(path, shellItem.IDL);
								OptionDialog.TreeNodeEx treeNodeEx = new OptionDialog.TreeNodeEx(text);
								treeNodeEx.Name = path;
								treeNodeEx.IDL = shellItem.IDL;
								treeNodeEx.Tag = shellItem.IDL;
								treeNodeEx.ToolTipText = text;
								treeNodeEx.SetImageReservationKey(path, null);
								OptionDialog.TreeNodeEx treeNodeEx2;
								if (selectedNode.Level == 1)
								{
									treeNodeEx2 = (selectedNode as OptionDialog.TreeNodeEx);
								}
								else
								{
									treeNodeEx2 = (selectedNode.Parent as OptionDialog.TreeNodeEx);
								}
								if (treeNodeEx2 != null)
								{
									treeNodeEx2.Nodes.Add(treeNodeEx);
									treeNodeEx2.Expand();
									if (treeNodeEx.Index == 0)
									{
										treeNodeEx2.IDL = shellItem.IDL;
										treeNodeEx2.SetImageReservationKey(path, null);
									}
								}
							}
						}
					}
				}
			}
		}

		void RefreshLevel1NodeImage(OptionDialog.TreeNodeEx tn1)
		{
			if (tn1 != null)
			{
				if (tn1.Nodes.Count == 0)
				{
					tn1.IDL = null;
					tn1.SetImageReservationKey("folder", null);
					return;
				}
				OptionDialog.TreeNodeEx treeNodeEx = tn1.Nodes[0] as OptionDialog.TreeNodeEx;
				if (treeNodeEx != null)
				{
					tn1.IDL = treeNodeEx.IDL;
					tn1.SetImageReservationKey(treeNodeEx.Name, null);
				}
			}
		}

		void btnRemoveGroup_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewGroup.SelectedNode;
			if (selectedNode != null && selectedNode.Level != 0)
			{
				OptionDialog.TreeNodeEx tn = selectedNode.Parent as OptionDialog.TreeNodeEx;
				selectedNode.Remove();
				this.RefreshLevel1NodeImage(tn);
			}
		}

		void btnAddGroupSeparator_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewGroup.SelectedNode;
			if (selectedNode != null && selectedNode.Level != 2)
			{
				TreeNode treeNode = new TreeNode("----------- Separator -----------");
				treeNode.Tag = OptionDialog.MIA_GROUPSEP;
				treeNode.ForeColor = SystemColors.GrayText;
				treeNode.ImageKey = (treeNode.SelectedImageKey = "noimage");
				this.treeViewGroup.BeginUpdate();
				if (selectedNode.Level == 1)
				{
					this.tnGroupsRoot.Nodes.Insert(selectedNode.Index + 1, treeNode);
				}
				else if (selectedNode.Level == 0)
				{
					this.tnGroupsRoot.Nodes.Add(treeNode);
				}
				this.treeViewGroup.EndUpdate();
				treeNode.EnsureVisible();
			}
		}

		void btnUpDownGroup_Click(object sender, EventArgs e)
		{
			bool flag = sender == this.btnUpGroup;
			TreeNode selectedNode = this.treeViewGroup.SelectedNode;
			if (selectedNode != null && selectedNode.Level != 0)
			{
				int index = selectedNode.Index;
				int level = selectedNode.Level;
				TreeNode parent = selectedNode.Parent;
				if (flag && index != 0)
				{
					selectedNode.Remove();
					parent.Nodes.Insert(index - 1, selectedNode);
					this.treeViewGroup.SelectedNode = selectedNode;
					if (level == 2 && index - 1 == 0)
					{
						OptionDialog.TreeNodeEx treeNodeEx = selectedNode as OptionDialog.TreeNodeEx;
						if (treeNodeEx != null)
						{
							parent.ImageIndex = (parent.SelectedImageIndex = treeNodeEx.InitialiImageIndex);
						}
					}
				}
				else if (!flag && index != parent.Nodes.Count - 1)
				{
					selectedNode.Remove();
					parent.Nodes.Insert(index + 1, selectedNode);
					this.treeViewGroup.SelectedNode = selectedNode;
					if (level == 2 && index == 0)
					{
						OptionDialog.TreeNodeEx treeNodeEx2 = parent.Nodes[0] as OptionDialog.TreeNodeEx;
						if (treeNodeEx2 != null)
						{
							parent.ImageIndex = (parent.SelectedImageIndex = treeNodeEx2.InitialiImageIndex);
						}
					}
				}
				selectedNode.EnsureVisible();
			}
		}

		void btnStartUpGroup_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewGroup.SelectedNode;
			if (selectedNode != null && selectedNode.Level > 0)
			{
				TreeNode treeNode;
				if (selectedNode.Level == 1)
				{
					treeNode = selectedNode;
				}
				else
				{
					treeNode = selectedNode.Parent;
				}
				if (treeNode.NodeFont == this.fntStartUpGroup)
				{
					treeNode.NodeFont = this.treeViewGroup.Font;
					return;
				}
				treeNode.NodeFont = this.fntStartUpGroup;
			}
		}

		void btnLockGroupSubItem_Click(object sender, EventArgs e)
		{
			OptionDialog.TreeNodeEx treeNodeEx = this.treeViewGroup.SelectedNode as OptionDialog.TreeNodeEx;
			if (treeNodeEx != null)
			{
				if (treeNodeEx.Level == 1)
				{
					bool flag = false;
					using (IEnumerator enumerator = treeNodeEx.Nodes.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (((TreeNode)enumerator.Current).Checked)
							{
								flag = true;
								break;
							}
						}
					}
					foreach (object obj in treeNodeEx.Nodes)
					{
						OptionDialog.TreeNodeEx treeNodeEx2 = (OptionDialog.TreeNodeEx)obj;
						treeNodeEx2.Checked = !flag;
						treeNodeEx2.Locked = treeNodeEx2.Checked;
					}
					this.treeViewGroup.Focus();
					return;
				}
				if (treeNodeEx.Level == 2)
				{
					treeNodeEx.Checked = !treeNodeEx.Checked;
					treeNodeEx.Locked = treeNodeEx.Checked;
					this.treeViewGroup.Focus();
				}
			}
		}

		void chbGroupKey_CheckedChanged(object sender, EventArgs e)
		{
			if (this.fSuppressTextChangeEvent_Group)
			{
				return;
			}
			TreeNode treeNode = this.treeViewGroup.SelectedNode;
			if (treeNode != null)
			{
				if (treeNode.Level == 2)
				{
					treeNode = treeNode.Parent;
				}
				MenuItemArguments menuItemArguments = treeNode.Tag as MenuItemArguments;
				if (menuItemArguments != null)
				{
					if (this.chbGroupKey.Checked)
					{
						menuItemArguments.KeyShortcut |= 1048576;
					}
					else
					{
						menuItemArguments.KeyShortcut &= -1048577;
					}
					this.tbGroupKey.Enabled = this.chbGroupKey.Checked;
				}
			}
		}

		void tbGroupKey_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
			TreeNode treeNode = this.treeViewGroup.SelectedNode;
			if (treeNode != null)
			{
				if (treeNode.Level == 2)
				{
					treeNode = treeNode.Parent;
				}
				MenuItemArguments menuItemArguments = treeNode.Tag as MenuItemArguments;
				if (menuItemArguments != null && !KeyShortcuts.IsInvalid(e.KeyCode, e.Modifiers))
				{
					int num = this.chbGroupKey.Checked ? 1048576 : 0;
					if (e.KeyCode == Keys.Escape)
					{
						this.tbGroupKey.Text = "";
						menuItemArguments.KeyShortcut = num;
						return;
					}
					if ((e.Modifiers != Keys.None || this.chbAllowOnekey.Checked) && this.CheckKeyExistence_Shortcuts(e.KeyData, null) && this.CheckKeyExistence_AppLauncher(e.KeyData, this.tnRoot_UserApps, null) && this.CheckKeyExistence_Group(e.KeyData, treeNode) && this.CheckKeyExistence_CommandButton(e.KeyData, null, null, null))
					{
						this.tbGroupKey.Text = KeyShortcuts.ToString(e.KeyData);
						menuItemArguments.KeyShortcut = (num | (int)e.KeyData);
					}
				}
			}
		}

		void tbGroupKey_KeyPress(object sender, KeyPressEventArgs e)
		{
			e.Handled = true;
		}

		void btnCreateQTGFile_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewGroup.SelectedNode;
			if (selectedNode != null && selectedNode.Level > 0)
			{
				QGroupOpener.CreateGroupFile(((selectedNode.Level == 1) ? selectedNode : selectedNode.Parent).Text, this);
			}
		}

		void btnGroupSetIcon_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewGroup.SelectedNode;
			if (selectedNode != null && selectedNode.Level == 1)
			{
				string iconResource = string.Empty;
				MenuItemArguments menuItemArguments = selectedNode.Tag as MenuItemArguments;
				if (menuItemArguments != null)
				{
					iconResource = menuItemArguments.IconResource;
				}
				IconPickDialog iconPickDialog = new IconPickDialog();
				iconPickDialog.IconResource = iconResource;
				if (DialogResult.OK == iconPickDialog.ShowDialog(this))
				{
					if (menuItemArguments != null)
					{
						menuItemArguments.IconResource = iconPickDialog.IconResource;
					}
					selectedNode.ImageKey = (selectedNode.SelectedImageKey = Graphic.EnsureImageKeyFromIconResource(iconPickDialog.IconResource, OptionDialog.imageList));
				}
			}
		}

		void btnGroupClearIcon_Click(object sender, EventArgs e)
		{
			OptionDialog.TreeNodeEx treeNodeEx = this.treeViewGroup.SelectedNode as OptionDialog.TreeNodeEx;
			if (treeNodeEx != null && treeNodeEx.Level == 1)
			{
				MenuItemArguments menuItemArguments = treeNodeEx.Tag as MenuItemArguments;
				if (menuItemArguments != null)
				{
					menuItemArguments.IconResource = null;
					if (treeNodeEx.Nodes.Count > 0)
					{
						treeNodeEx.SetImageReservationKey(treeNodeEx.FirstNode.Name, null);
						return;
					}
					treeNodeEx.ImageKey = (treeNodeEx.SelectedImageKey = "folder");
				}
			}
		}

		void btnChooseColorGroup_ColorChanged(object sender, EventArgs e)
		{
			OptionDialog.TreeNodeEx treeNodeEx = this.treeViewGroup.SelectedNode as OptionDialog.TreeNodeEx;
			if (treeNodeEx != null && (treeNodeEx.Level == 1 || treeNodeEx.Level == 2))
			{
				if (treeNodeEx.Level == 2)
				{
					treeNodeEx = (OptionDialog.TreeNodeEx)treeNodeEx.Parent;
				}
				treeNodeEx.ForeColor = this.btnChooseColorGroup.Color;
				treeNodeEx.GroupColor = ColorTranslator.ToWin32(this.btnChooseColorGroup.Color);
			}
		}

		void chbGroupColor_CheckedChanged(object sender, EventArgs e)
		{
			this.btnChooseColorGroup.Enabled = this.chbGroupColor.Checked;
			OptionDialog.TreeNodeEx treeNodeEx = this.treeViewGroup.SelectedNode as OptionDialog.TreeNodeEx;
			if (treeNodeEx != null && (treeNodeEx.Level == 1 || treeNodeEx.Level == 2))
			{
				if (treeNodeEx.Level == 2)
				{
					treeNodeEx = (OptionDialog.TreeNodeEx)treeNodeEx.Parent;
				}
				if (this.chbGroupColor.Checked)
				{
					treeNodeEx.ForeColor = this.btnChooseColorGroup.Color;
					treeNodeEx.GroupColor &= 16777215;
					return;
				}
				treeNodeEx.ForeColor = SystemColors.WindowText;
				treeNodeEx.GroupColor |= -16777216;
			}
		}

		void InitializeTreeView_AppLauncher()
		{
			this.tnRoot_UserApps = new TreeNode(StringResources.Option.OptionGenre[12]);
			this.tnRoot_UserApps.ImageKey = (this.tnRoot_UserApps.SelectedImageKey = "tab_appLauncher");
			this.treeViewAppLauncher.BeginUpdate();
			foreach (KeyValuePair<string, string[]> keyValuePair in LauncherManager.Items)
			{
				string key = keyValuePair.Key;
				string[] value = keyValuePair.Value;
				if (value != null)
				{
					if (value.Length > 3)
					{
						this.tnRoot_UserApps.Nodes.Add(OptionDialog.CreateAppLauncherNode(key, value));
					}
				}
				else
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("AppLauncher\\" + key, false, false))
					{
						if (registryKey != null)
						{
							TreeNode treeNode = OptionDialog.CreateAppLauncherNode_Sub(key, registryKey);
							if (treeNode != null)
							{
								this.tnRoot_UserApps.Nodes.Add(treeNode);
							}
						}
					}
				}
			}
			this.treeViewAppLauncher.Nodes.Add(this.tnRoot_UserApps);
			this.treeViewAppLauncher.SelectedNode = this.tnRoot_UserApps;
			this.tnRoot_UserApps.Expand();
			this.treeViewAppLauncher.EndUpdate();
		}

		static TreeNode CreateAppLauncherNode(string displayName, string[] appVal)
		{
			int keyShortcut = 0;
			int.TryParse(appVal[3], out keyShortcut);
			MenuItemArguments menuItemArguments = new MenuItemArguments(appVal[0], appVal[1], appVal[2], keyShortcut, MenuGenre.Application);
			if (appVal[0].Length == 0)
			{
				menuItemArguments.IsEmpty = true;
				TreeNode treeNode = new TreeNode("----------- Separator -----------");
				treeNode.Tag = menuItemArguments;
				treeNode.ForeColor = SystemColors.GrayText;
				treeNode.ImageKey = (treeNode.SelectedImageKey = "noimage");
				return treeNode;
			}
			if (appVal.Length > 4)
			{
				menuItemArguments.IconResource = appVal[4];
			}
			string path = PathString.ExpandEnvironmentVariables(appVal[0]);
			string ext = null;
			if (!PathString.IsNamespace(path))
			{
				try
				{
					ext = ((!PathString.IsNetwork(path) && Directory.Exists(path)) ? null : PathString.GetExtension(path));
				}
				catch
				{
				}
			}
			OptionDialog.TreeNodeEx treeNodeEx = new OptionDialog.TreeNodeEx(displayName);
			treeNodeEx.Tag = menuItemArguments;
			if (string.IsNullOrEmpty(menuItemArguments.IconResource))
			{
				treeNodeEx.SetImageReservationKey(path, ext);
			}
			else
			{
				treeNodeEx.ImageKey = (treeNodeEx.SelectedImageKey = Graphic.EnsureImageKeyFromIconResource(menuItemArguments.IconResource, OptionDialog.imageList));
			}
			return treeNodeEx;
		}

		static TreeNode CreateAppLauncherNode_Sub(string displayName, RegistryKey rk)
		{
			List<TreeNode> list = new List<TreeNode>();
			if (rk != null)
			{
				foreach (string text in rk.GetValueNames())
				{
					string[] array = rk.GetValue(text) as string[];
					if (array != null)
					{
						if (array.Length > 3)
						{
							list.Add(OptionDialog.CreateAppLauncherNode(text, array));
						}
					}
					else
					{
						using (RegistryKey registryKey = rk.OpenSubKey(text))
						{
							if (registryKey != null)
							{
								TreeNode treeNode = OptionDialog.CreateAppLauncherNode_Sub(text, registryKey);
								if (treeNode != null)
								{
									list.Add(treeNode);
								}
							}
						}
					}
				}
			}
			if (list.Count > 0)
			{
				OptionDialog.TreeNodeFolder treeNodeFolder = new OptionDialog.TreeNodeFolder(displayName);
				treeNodeFolder.ImageKey = (treeNodeFolder.SelectedImageKey = "folder");
				using (RegistryKey registryKey2 = rk.OpenParent(false))
				{
					if (registryKey2 != null)
					{
						string text2 = registryKey2.GetValue(displayName) as string;
						if (!string.IsNullOrEmpty(text2))
						{
							treeNodeFolder.ImageKey = (treeNodeFolder.SelectedImageKey = Graphic.EnsureImageKeyFromIconResource(text2, OptionDialog.imageList));
							treeNodeFolder.Tag = text2;
						}
					}
				}
				treeNodeFolder.Nodes.AddRange(list.ToArray());
				return treeNodeFolder;
			}
			return null;
		}

		void SaveAppLauncherTreeView(RegistryKey rkUser)
		{
			LauncherManager.Initialize(this.tnRoot_UserApps.Nodes);
			rkUser.DeleteSubKeyTree("AppLauncher", false);
			int num = 1;
			using (RegistryKey registryKey = rkUser.CreateSubKey("AppLauncher"))
			{
				foreach (object obj in this.tnRoot_UserApps.Nodes)
				{
					TreeNode treeNode = (TreeNode)obj;
					if (treeNode is OptionDialog.TreeNodeFolder)
					{
						OptionDialog.SaveAppLauncherFolder(treeNode, registryKey);
					}
					else
					{
						OptionDialog.SaveAppLauncherItem(treeNode, registryKey, ref num);
					}
				}
			}
		}

		static void SaveAppLauncherItem(TreeNode tn, RegistryKey rk, ref int separatorIndex)
		{
			MenuItemArguments menuItemArguments = tn.Tag as MenuItemArguments;
			if (menuItemArguments != null)
			{
				if (menuItemArguments.IsEmpty)
				{
					string str = "Separator";
					int num = separatorIndex;
					separatorIndex = num + 1;
					rk.SetValue(str + num.ToString(), new string[]
					{
						string.Empty,
						string.Empty,
						string.Empty,
						string.Empty
					});
					return;
				}
				if (tn.Text.Length > 0 && !string.IsNullOrEmpty(menuItemArguments.Path))
				{
					menuItemArguments.KeyShortcut = OptionDialog.makeKeyShortcutVal(menuItemArguments.KeyShortcut);
					menuItemArguments.DisplayName = tn.Text;
					menuItemArguments.RegistryKeyPath = rk.Name;
					if (menuItemArguments.KeyShortcut != 0)
					{
						KeyboardShortcutManager.Register(new KeyboardShortcutItem(menuItemArguments), false);
					}
					rk.SetValue(tn.Text, new string[]
					{
						PathString.LimitLength(menuItemArguments.Path, 2560),
						PathString.LimitLength(menuItemArguments.Argument ?? string.Empty, 2560),
						PathString.LimitLength(menuItemArguments.WorkingDirectory ?? string.Empty, 2560),
						menuItemArguments.KeyShortcut.ToString(),
						PathString.LimitLength(menuItemArguments.IconResource ?? string.Empty, 2560)
					});
				}
			}
		}

		static void SaveAppLauncherFolder(TreeNode tn, RegistryKey rk)
		{
			if (tn.Nodes.Count > 0)
			{
				int num = 1;
				using (RegistryKey registryKey = rk.CreateSubKey(tn.Text))
				{
					foreach (object obj in tn.Nodes)
					{
						TreeNode treeNode = (TreeNode)obj;
						if (treeNode is OptionDialog.TreeNodeFolder)
						{
							OptionDialog.SaveAppLauncherFolder(treeNode, registryKey);
						}
						else
						{
							OptionDialog.SaveAppLauncherItem(treeNode, registryKey, ref num);
						}
					}
				}
				string value = tn.Tag as string;
				if (!string.IsNullOrEmpty(value))
				{
					rk.SetValue(tn.Text, value);
					return;
				}
				rk.SetValue(tn.Text, new byte[0]);
			}
		}

		void CreateTokenMenu()
		{
			if (this.contextMenuTokens == null)
			{
				this.contextMenuTokens = new ContextMenuStripEx(this.components);
				this.contextMenuTokens.ExpandTabs = true;
				this.contextMenuTokens.UsePrefix = false;
				this.contextMenuTokens.ItemClicked += this.contextMenuTokens_ItemClicked;
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(StringResources.Option.AppLauncher[8]);
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem = new ExpandTabToolStripMenuItem("%f%\t" + StringResources.Global.Tokens[0], null);
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem2 = new ExpandTabToolStripMenuItem("%d%\t" + StringResources.Global.Tokens[2], null);
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem3 = new ExpandTabToolStripMenuItem("%s%\t" + StringResources.Global.Tokens[4], null);
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem4 = new ExpandTabToolStripMenuItem("%c%\t" + StringResources.Global.Tokens[6], null);
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem5 = new ExpandTabToolStripMenuItem("%cd%\t" + StringResources.Global.Tokens[8], null);
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem6 = new ExpandTabToolStripMenuItem("%F%\t" + StringResources.Global.Tokens[1], null);
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem7 = new ExpandTabToolStripMenuItem("%D%\t" + StringResources.Global.Tokens[3], null);
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem8 = new ExpandTabToolStripMenuItem("%S%\t" + StringResources.Global.Tokens[5], null);
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem9 = new ExpandTabToolStripMenuItem("%C%\t" + StringResources.Global.Tokens[7], null);
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem10 = new ExpandTabToolStripMenuItem("%CD%\t" + StringResources.Global.Tokens[9], null);
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem11 = new ExpandTabToolStripMenuItem("%n%\t" + StringResources.Global.Tokens[10], null);
				toolStripMenuItem.Enabled = false;
				expandTabToolStripMenuItem.Name = "%f%";
				expandTabToolStripMenuItem2.Name = "%d%";
				expandTabToolStripMenuItem3.Name = "%s%";
				expandTabToolStripMenuItem4.Name = "%c%";
				expandTabToolStripMenuItem5.Name = "%cd%";
				expandTabToolStripMenuItem6.Name = "%F%";
				expandTabToolStripMenuItem7.Name = "%D%";
				expandTabToolStripMenuItem8.Name = "%S%";
				expandTabToolStripMenuItem9.Name = "%C%";
				expandTabToolStripMenuItem10.Name = "%CD%";
				expandTabToolStripMenuItem11.Name = "%n%";
				this.contextMenuTokens.AddRange(new ToolStripItem[]
				{
					toolStripMenuItem,
					new ToolStripSeparatorEx(),
					expandTabToolStripMenuItem,
					expandTabToolStripMenuItem2,
					expandTabToolStripMenuItem3,
					expandTabToolStripMenuItem4,
					expandTabToolStripMenuItem5,
					new ToolStripSeparatorEx(),
					expandTabToolStripMenuItem6,
					expandTabToolStripMenuItem7,
					expandTabToolStripMenuItem8,
					expandTabToolStripMenuItem9,
					expandTabToolStripMenuItem10,
					new ToolStripSeparatorEx(),
					expandTabToolStripMenuItem11
				});
			}
		}

		bool CheckKeyExistence_AppLauncher(Keys keys, TreeNode tnRoot, TreeNode tnCurrent)
		{
			foreach (object obj in tnRoot.Nodes)
			{
				TreeNode treeNode = (TreeNode)obj;
				if (treeNode != tnCurrent && treeNode.Tag != null && treeNode.Tag is MenuItemArguments)
				{
					MenuItemArguments menuItemArguments = (MenuItemArguments)treeNode.Tag;
					if ((menuItemArguments.KeyShortcut & -1048577) == (int)keys)
					{
						string strMessage = string.Format(StringResources.Option.KeyShortcut[12], KeyShortcuts.ToString(keys), treeNode.Text);
						if (DialogResult.OK == MessageForm.Show(base.Handle, strMessage, StringResources.Option.KeyShortcut[13], MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
						{
							menuItemArguments.KeyShortcut = 0;
							if (treeNode == this.treeViewAppLauncher.SelectedNode)
							{
								this.chbApplicationKey.Checked = false;
								this.tbApplicationKey.Text = "";
							}
							return true;
						}
						return false;
					}
				}
				if (!this.CheckKeyExistence_AppLauncher(keys, treeNode, tnCurrent))
				{
					return false;
				}
			}
			return true;
		}

		void treeViewAppLauncher_AfterSelect(object sender, TreeViewEventArgs e)
		{
			this.fSuppressTextChangeEvent_UserApps = true;
			this.btnAddApplicationFolder.Enabled = (e.Node.Level < 10);
			if (e.Node.Level == 0)
			{
				this.btnRemoveApplication.Enabled = (this.btnUpApplication.Enabled = (this.btnDownApplication.Enabled = (this.btnAppSetIcon.Enabled = (this.btnAppClearIcon.Enabled = false))));
			}
			else
			{
				if (e.Node.Level == 1)
				{
					if (e.Node.Index == 0)
					{
						this.btnUpApplication.Enabled = false;
						this.btnDownApplication.Enabled = (this.tnRoot_UserApps.Nodes.Count > 1);
					}
					else if (e.Node.Index == this.tnRoot_UserApps.Nodes.Count - 1)
					{
						this.btnUpApplication.Enabled = true;
						this.btnDownApplication.Enabled = false;
					}
					else
					{
						this.btnUpApplication.Enabled = (this.btnDownApplication.Enabled = true);
					}
				}
				else
				{
					this.btnUpApplication.Enabled = (this.btnDownApplication.Enabled = true);
				}
				this.btnRemoveApplication.Enabled = true;
			}
			MenuItemArguments menuItemArguments = e.Node.Tag as MenuItemArguments;
			if (menuItemArguments == null || menuItemArguments.IsEmpty)
			{
				this.tbPath.Text = (this.tbArgs.Text = (this.tbWorking.Text = (this.tbApplicationKey.Text = string.Empty)));
				this.btnSelectApplicationFile.Enabled = (this.btnBrowseApplicationFolder.Enabled = (this.btnAddToken_Arg.Enabled = (this.btnAddToken_Wrk.Enabled = (this.tbPath.Enabled = (this.tbArgs.Enabled = (this.tbWorking.Enabled = (this.chbApplicationKey.Enabled = (this.chbApplicationKey.Checked = (this.tbApplicationKey.Enabled = false)))))))));
				if (e.Node is OptionDialog.TreeNodeFolder)
				{
					this.btnAppSetIcon.Enabled = true;
					this.btnAppClearIcon.Enabled = (e.Node.ImageKey != "folder");
				}
				else
				{
					this.btnAppSetIcon.Enabled = (this.btnAppClearIcon.Enabled = false);
				}
			}
			else
			{
				this.tbPath.Text = menuItemArguments.Path;
				this.tbArgs.Text = menuItemArguments.Argument;
				this.tbWorking.Text = menuItemArguments.WorkingDirectory;
				this.tbApplicationKey.Text = KeyShortcuts.ToString((Keys)(menuItemArguments.KeyShortcut & -1048577));
				this.chbApplicationKey.Checked = ((menuItemArguments.KeyShortcut & 1048576) != 0);
				this.btnSelectApplicationFile.Enabled = (this.btnBrowseApplicationFolder.Enabled = (this.btnAddToken_Arg.Enabled = (this.btnAddToken_Wrk.Enabled = (this.tbPath.Enabled = (this.tbArgs.Enabled = (this.tbWorking.Enabled = (this.chbApplicationKey.Enabled = (this.btnAppSetIcon.Enabled = true))))))));
				this.btnAppClearIcon.Enabled = !string.IsNullOrEmpty(menuItemArguments.IconResource);
				this.tbApplicationKey.Enabled = this.chbApplicationKey.Checked;
			}
			this.fSuppressTextChangeEvent_UserApps = false;
		}

		void treeViewAppLauncher_KeyDown(object sender, KeyEventArgs e)
		{
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			if (selectedNode != null && selectedNode.Level > 0)
			{
				Keys keyCode = e.KeyCode;
				if (keyCode <= Keys.Down)
				{
					if (keyCode != Keys.Up)
					{
						if (keyCode != Keys.Down)
						{
							return;
						}
						if ((e.Modifiers == Keys.Alt || e.Modifiers == Keys.Control) && this.btnDownApplication.Enabled)
						{
							this.btnDownApplication.PerformClick();
							e.Handled = true;
							Application.DoEvents();
						}
					}
					else if ((e.Modifiers == Keys.Alt || e.Modifiers == Keys.Control) && this.btnUpApplication.Enabled)
					{
						this.btnUpApplication.PerformClick();
						e.Handled = true;
						Application.DoEvents();
						return;
					}
				}
				else
				{
					if (keyCode == Keys.Delete)
					{
						selectedNode.Remove();
						return;
					}
					if (keyCode != Keys.F2)
					{
						return;
					}
					selectedNode.BeginEdit();
					return;
				}
			}
		}

		void treeViewAppLauncher_BeforeLabelEdit(object sender, NodeLabelEditEventArgs e)
		{
			MenuItemArguments menuItemArguments = e.Node.Tag as MenuItemArguments;
			if (e.Node.Level == 0 || (menuItemArguments != null && menuItemArguments.IsEmpty))
			{
				e.CancelEdit = true;
				return;
			}
			this.fNowLabelEditing = true;
		}

		void treeViewAppLauncher_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
		{
			this.fNowLabelEditing = false;
			if (e.Label != null)
			{
				if (e.Label.Length == 0 || e.Label.Length > 128)
				{
					SystemSounds.Beep.Play();
					e.CancelEdit = true;
					e.Node.BeginEdit();
					return;
				}
				TreeNode node = e.Node;
				string text = OptionDialog.CreateUniqueName(e.Label, node, node.Parent);
				e.CancelEdit = !string.Equals(e.Label, text, StringComparison.OrdinalIgnoreCase);
				node.Text = text;
			}
		}

		void btnAddApplicationSeparator_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			TreeNode treeNode = this.tnRoot_UserApps;
			int index = this.tnRoot_UserApps.Nodes.Count;
			if (selectedNode != null && selectedNode.Level > 0)
			{
				if (selectedNode.Tag != null)
				{
					index = selectedNode.Index + 1;
					treeNode = selectedNode.Parent;
				}
				else
				{
					index = selectedNode.Nodes.Count;
					treeNode = selectedNode;
				}
			}
			TreeNode treeNode2 = new TreeNode("----------- Separator -----------");
			treeNode2.ImageKey = (treeNode2.SelectedImageKey = "noimage");
			treeNode2.Tag = new MenuItemArguments(string.Empty, string.Empty, string.Empty, 0, MenuGenre.Application)
			{
				IsEmpty = true
			};
			treeNode2.ForeColor = SystemColors.GrayText;
			treeNode.Nodes.Insert(index, treeNode2);
			this.treeViewAppLauncher.SelectedNode = treeNode2;
		}

		void btnAddApplicationFolder_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			TreeNode treeNode = this.tnRoot_UserApps;
			int index = this.tnRoot_UserApps.Nodes.Count;
			if (selectedNode != null && selectedNode.Level > 0)
			{
				if (selectedNode.Tag != null)
				{
					index = selectedNode.Index + 1;
					treeNode = selectedNode.Parent;
				}
				else
				{
					index = selectedNode.Nodes.Count;
					treeNode = selectedNode;
				}
			}
			TreeNode treeNode2 = new TreeNode(OptionDialog.CreateUniqueName("New Folder", null, treeNode));
			treeNode2.ImageKey = (treeNode2.SelectedImageKey = "folder");
			treeNode2.Tag = null;
			treeNode.Nodes.Insert(index, treeNode2);
			this.treeViewAppLauncher.SelectedNode = treeNode2;
			treeNode2.BeginEdit();
		}

		void btnUpDownApplication_Click(object sender, EventArgs e)
		{
			bool flag = sender == this.btnUpApplication;
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			if (selectedNode != null && selectedNode != this.tnRoot_UserApps)
			{
				TreeNode parent = selectedNode.Parent;
				TreeNode treeNode = flag ? selectedNode.PrevNode : selectedNode.NextNode;
				if (treeNode != null)
				{
					selectedNode.Remove();
					if (treeNode.Tag != null)
					{
						parent.Nodes.Insert(flag ? treeNode.Index : (treeNode.Index + 1), selectedNode);
					}
					else
					{
						treeNode.Nodes.Insert(flag ? treeNode.Nodes.Count : 0, selectedNode);
					}
				}
				else if (selectedNode.Level > 1)
				{
					TreeNode parent2 = parent.Parent;
					TreeNode treeNode2 = flag ? parent.PrevNode : parent.NextNode;
					selectedNode.Remove();
					if (treeNode2 != null)
					{
						parent2.Nodes.Insert(flag ? (treeNode2.Index + 1) : treeNode2.Index, selectedNode);
					}
					else
					{
						parent2.Nodes.Insert(flag ? parent.Index : (parent.Index + 1), selectedNode);
					}
				}
				this.treeViewAppLauncher.SelectedNode = selectedNode;
				selectedNode.EnsureVisible();
			}
		}

		void btnNewApplicationItem_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			TreeNode treeNode = this.tnRoot_UserApps;
			int index = 0;
			if (selectedNode != null && selectedNode.Level > 0)
			{
				if (selectedNode.Tag != null)
				{
					index = selectedNode.Index + 1;
					treeNode = selectedNode.Parent;
				}
				else
				{
					treeNode = selectedNode;
				}
			}
			else
			{
				selectedNode = this.tnRoot_UserApps;
			}
			TreeNode treeNode2 = new TreeNode(OptionDialog.CreateUniqueName("New Item", null, treeNode));
			treeNode2.ImageKey = (treeNode2.SelectedImageKey = "noimage");
			treeNode2.Tag = new MenuItemArguments(string.Empty, string.Empty, string.Empty, 0, MenuGenre.Application);
			if (selectedNode.Tag == null)
			{
				selectedNode.Nodes.Add(treeNode2);
			}
			else
			{
				treeNode.Nodes.Insert(index, treeNode2);
			}
			this.treeViewAppLauncher.SelectedNode = treeNode2;
			treeNode2.BeginEdit();
		}

		void btnRemoveApplication_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			if (selectedNode != null && selectedNode.Level > 0)
			{
				selectedNode.Remove();
			}
		}

		void btnBrowseApplicationFile_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			if (selectedNode != null && selectedNode.Tag != null)
			{
				using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
				{
					openFileDialog.RestoreDirectory = true;
					openFileDialog.DereferenceLinks = false;
					string path = ((MenuItemArguments)selectedNode.Tag).Path;
					if (path.Length > 3 && !PathString.IsNetwork(path) && (File.Exists(path) || Directory.Exists(path)))
					{
						openFileDialog.FileName = path;
					}
					if (openFileDialog.ShowDialog() == DialogResult.OK)
					{
						this.tbPath.Text = openFileDialog.FileName;
						if (this.tbWorking.Text.Length == 0)
						{
							this.tbWorking.Text = PathString.MakeDefaultWorkingDirectoryStr(openFileDialog.FileName);
						}
						if (selectedNode.Text.StartsWith("New Item"))
						{
							selectedNode.Text = OptionDialog.CreateUniqueName(PathString.GetFileName(openFileDialog.FileName), selectedNode, selectedNode.Parent);
						}
					}
				}
			}
		}

		void btnBrowseApplicationFolder_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			if (selectedNode != null && selectedNode.Tag != null)
			{
				using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
				{
					string text = ((MenuItemArguments)selectedNode.Tag).Path;
					if (text.Length > 2 && !PathString.IsNetwork(text))
					{
						if (Directory.Exists(text))
						{
							if (text.Length > 3)
							{
								text = text.TrimEnd(new char[]
								{
									'\\'
								});
							}
						}
						else if (File.Exists(text))
						{
							text = Path.GetDirectoryName(text);
						}
						folderBrowserDialog.SelectedPath = text;
					}
					if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
					{
						this.tbPath.Text = folderBrowserDialog.SelectedPath;
						this.tbArgs.Text = (this.tbWorking.Text = string.Empty);
						if (selectedNode.Text.StartsWith("New Item"))
						{
							selectedNode.Text = OptionDialog.CreateUniqueName((folderBrowserDialog.SelectedPath.Length == 3) ? folderBrowserDialog.SelectedPath : PathString.GetFileName(folderBrowserDialog.SelectedPath), selectedNode, selectedNode.Parent);
						}
					}
				}
			}
		}

		void tbApplications_TextChanged(object sender, EventArgs e)
		{
			if (this.fSuppressTextChangeEvent_UserApps)
			{
				return;
			}
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			if (selectedNode != null && selectedNode.Tag != null && selectedNode.Tag is MenuItemArguments)
			{
				MenuItemArguments menuItemArguments = (MenuItemArguments)selectedNode.Tag;
				if (sender == this.tbPath)
				{
					string text = PathString.SanitizePathString(this.tbPath.Text);
					menuItemArguments.Path = text;
					if (text.Length > 2)
					{
						string path = PathString.ExpandEnvironmentVariables(text);
						if (PathString.IsNetwork(path) || PathString.IsNamespace(path) || File.Exists(path) || Directory.Exists(path))
						{
							selectedNode.ImageKey = (selectedNode.SelectedImageKey = Graphic.GetImageKey(path, null, (!PathString.IsNetwork(path) && Directory.Exists(path)) ? null : PathString.GetExtension(path), selectedNode.ImageKey, OptionDialog.imageList, false));
							return;
						}
					}
					selectedNode.ImageKey = (selectedNode.SelectedImageKey = "noimage");
					return;
				}
				if (sender == this.tbArgs)
				{
					menuItemArguments.Argument = (menuItemArguments.OriginalArgument = this.tbArgs.Text);
					return;
				}
				if (sender == this.tbWorking)
				{
					menuItemArguments.WorkingDirectory = (menuItemArguments.OriginalWorkingDirectory = PathString.SanitizePathString(this.tbWorking.Text));
				}
			}
		}

		void btnAddToken_Arg_Click(object sender, EventArgs e)
		{
			this.CreateTokenMenu();
			this.contextMenuTokens.Items[2].Enabled = true;
			this.contextMenuTokens.Items[4].Enabled = true;
			this.contextMenuTokens.Items[8].Enabled = true;
			this.contextMenuTokens.Items[10].Enabled = true;
			Rectangle rectangle = this.optionPanelItemApps.RectangleToScreen(this.btnAddToken_Arg.Bounds);
			this.contextMenuTokens.Show(rectangle.Right, rectangle.Top);
		}

		void btnAddToken_Wrk_Click(object sender, EventArgs e)
		{
			this.CreateTokenMenu();
			this.contextMenuTokens.Items[2].Enabled = false;
			this.contextMenuTokens.Items[4].Enabled = false;
			this.contextMenuTokens.Items[8].Enabled = false;
			this.contextMenuTokens.Items[10].Enabled = false;
			Rectangle rectangle = this.optionPanelItemApps.RectangleToScreen(this.btnAddToken_Wrk.Bounds);
			this.contextMenuTokens.Show(rectangle.Right, rectangle.Top);
		}

		void contextMenuTokens_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.ClickedItem.Name))
			{
				if (this.contextMenuTokens.Items[2].Enabled)
				{
					this.tbArgs.Paste(e.ClickedItem.Name);
					return;
				}
				this.tbWorking.Paste(e.ClickedItem.Name);
			}
		}

		void tbApplicationKey_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			if (selectedNode != null && selectedNode.Tag != null && selectedNode.Tag is MenuItemArguments && !KeyShortcuts.IsInvalid(e.KeyCode, e.Modifiers))
			{
				MenuItemArguments menuItemArguments = (MenuItemArguments)selectedNode.Tag;
				int num = this.chbApplicationKey.Checked ? 1048576 : 0;
				if (e.KeyCode == Keys.Escape)
				{
					this.tbApplicationKey.Text = "";
					menuItemArguments.KeyShortcut = num;
					return;
				}
				if ((e.Modifiers != Keys.None || this.chbAllowOnekey.Checked) && this.CheckKeyExistence_Shortcuts(e.KeyData, null) && this.CheckKeyExistence_AppLauncher(e.KeyData, this.tnRoot_UserApps, selectedNode) && this.CheckKeyExistence_Group(e.KeyData, null) && this.CheckKeyExistence_CommandButton(e.KeyData, null, null, null))
				{
					this.tbApplicationKey.Text = KeyShortcuts.ToString(e.KeyData);
					menuItemArguments.KeyShortcut = (num | (int)e.KeyData);
				}
			}
		}

		void tbApplicationKey_KeyPress(object sender, KeyPressEventArgs e)
		{
			e.Handled = true;
		}

		void chbApplicationKey_CheckedChanged(object sender, EventArgs e)
		{
			if (this.fSuppressTextChangeEvent_UserApps)
			{
				return;
			}
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			if (selectedNode != null && selectedNode.Tag != null && selectedNode.Tag is MenuItemArguments)
			{
				MenuItemArguments menuItemArguments = (MenuItemArguments)selectedNode.Tag;
				if (this.chbApplicationKey.Checked)
				{
					menuItemArguments.KeyShortcut |= 1048576;
				}
				else
				{
					menuItemArguments.KeyShortcut &= -1048577;
				}
				this.tbApplicationKey.Enabled = this.chbApplicationKey.Checked;
			}
		}

		void btnAppSetIcon_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			if (selectedNode != null && (selectedNode is OptionDialog.TreeNodeEx || selectedNode is OptionDialog.TreeNodeFolder))
			{
				string iconResource = string.Empty;
				MenuItemArguments menuItemArguments = selectedNode.Tag as MenuItemArguments;
				if (menuItemArguments != null)
				{
					if (string.IsNullOrEmpty(menuItemArguments.IconResource))
					{
						iconResource = menuItemArguments.Path;
					}
					else
					{
						iconResource = menuItemArguments.IconResource;
					}
				}
				else
				{
					iconResource = (selectedNode.Tag as string);
				}
				IconPickDialog iconPickDialog = new IconPickDialog();
				iconPickDialog.IconResource = iconResource;
				if (DialogResult.OK == iconPickDialog.ShowDialog(this))
				{
					if (menuItemArguments != null)
					{
						menuItemArguments.IconResource = iconPickDialog.IconResource;
					}
					else
					{
						selectedNode.Tag = iconPickDialog.IconResource;
					}
					selectedNode.ImageKey = (selectedNode.SelectedImageKey = Graphic.EnsureImageKeyFromIconResource(iconPickDialog.IconResource, OptionDialog.imageList));
				}
			}
		}

		void btnAppClearIcon_Click(object sender, EventArgs e)
		{
			TreeNode selectedNode = this.treeViewAppLauncher.SelectedNode;
			if (selectedNode != null)
			{
				if (selectedNode is OptionDialog.TreeNodeEx)
				{
					MenuItemArguments menuItemArguments = selectedNode.Tag as MenuItemArguments;
					if (menuItemArguments != null)
					{
						menuItemArguments.IconResource = null;
						string path = PathString.ExpandEnvironmentVariables(menuItemArguments.Path);
						string ext = null;
						if (!PathString.IsNamespace(path))
						{
							ext = ((!PathString.IsNetwork(path) && Directory.Exists(path)) ? null : PathString.GetExtension(path));
						}
						((OptionDialog.TreeNodeEx)selectedNode).SetImageReservationKey(path, ext);
					}
				}
				else if (selectedNode is OptionDialog.TreeNodeFolder)
				{
					selectedNode.ImageKey = (selectedNode.SelectedImageKey = "folder");
					selectedNode.Tag = null;
				}
				this.btnAppClearIcon.Enabled = false;
			}
		}

		int CommandImageSize
		{
			get
			{
				float num = (float)base.Dpi / 96f;
				if (num <= 1f)
				{
					return 24;
				}
				if (num <= 1.25f)
				{
					return 32;
				}
				return 48;
			}
		}

		void InitializeCommadButtonListView()
		{
			if (QEnvironment.InNightMode)
			{
				this.lvCommands.BackColor = ShellColors.Default;
				this.lvCommands.ForeColor = ShellColors.Text;
			}
			this.dropTargetCommandBar = new QDropTarget(this.lvCommands, true);
			this.dropTargetCommandBar.DragEnter += this.dropTargetCommandBar_DragEnter;
			this.dropTargetCommandBar.Drop += this.dropTargetCommandBar_Drop;
			this.imageListCommand = new ImageList(this.components);
			this.imageListCommand.ImageSize = new Size(this.CommandImageSize, this.CommandImageSize);
			this.imageListCommand.ColorDepth = ColorDepth.Depth32Bit;
			this.lvCommands.LargeImageList = this.imageListCommand;
			this.lvgBuiltin = new ListViewGroup(StringResources.CommandBar.Type[0]);
			this.lvgPlugin = new ListViewGroup(StringResources.Option.Commandbar[1]);
			this.lvgPool = new ListViewGroup(StringResources.Option.Commandbar[2]);
			this.lvCommands.Groups.Add(this.lvgBuiltin);
			this.lvCommands.Groups.Add(this.lvgPlugin);
			this.lvCommands.Groups.Add(this.lvgPool);
			this.tbCommandBarImage.Text = Config.Path_ButtonBarIamge;
			this.InitializeCommandListViewItems();
			this.buildcommandButtonKeysShadow();
			if (OptionDialog.fPluginButtonsInViewRequired)
			{
				OptionDialog.fPluginButtonsInViewRequired = false;
				this.EnsureVisiblePluginCommand();
			}
		}

		void InitializeCommandListViewItems()
		{
			this.lvCommands.BeginUpdate();
			this.lvCommands.Items.Clear();
			this.dicActivePluginMulti.Clear();
			foreach (int id in Enumerable.Range(0, 24))
			{
				CommandButtonInfo cbi = CommandButtonInfo.FromBuiltinID((BuiltinCommandID)id);
				this.lvCommands.Items.Add(this.CreateCommandListViewItemFromInfo(cbi, this.lvgBuiltin, null));
			}
			List<string> list = new List<string>();
			using (IEnumerator<CommandButtonInfo> enumerator2 = CommandButtonManager.PluginItems.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					CommandButtonInfo cbiPlugin = enumerator2.Current;
					PluginInformation pluginInformation = PluginManager.PluginInformations.FirstOrDefault((PluginInformation info) => info.PluginID == cbiPlugin.PluginID);
					if (pluginInformation != null)
					{
						if (pluginInformation.PluginType == PluginType.BackgroundMultiple)
						{
							int num;
							if (this.dicActivePluginMulti.TryGetValue(pluginInformation.PluginID, out num))
							{
								this.dicActivePluginMulti[pluginInformation.PluginID] = num + 1;
							}
							else
							{
								this.dicActivePluginMulti[pluginInformation.PluginID] = 1;
							}
						}
						else if (pluginInformation.Options.HasFlag(PluginOptions.NoDuplication))
						{
							list.Add(pluginInformation.PluginID);
						}
					}
				}
			}
			foreach (PluginInformation pluginInformation2 in PluginManager.PluginInformations)
			{
				if (pluginInformation2.Enabled && pluginInformation2.PluginType == PluginType.Interactive && !list.Contains(pluginInformation2.PluginID))
				{
					this.lvCommands.Items.Add(this.CreateCommandListViewItemFromPluginInfo(pluginInformation2));
				}
			}
			foreach (Plugin plugin in this.pluginManager.Plugins)
			{
				if (plugin.PluginInformation.PluginType == PluginType.BackgroundMultiple)
				{
					IBarMultipleCustomItems barMultipleCustomItems = plugin.Instance as IBarMultipleCustomItems;
					if (barMultipleCustomItems == null)
					{
						continue;
					}
					try
					{
						int count = barMultipleCustomItems.Count;
						if (count > 0)
						{
							int num2;
							this.dicActivePluginMulti.TryGetValue(plugin.PluginInformation.PluginID, out num2);
							for (int i = 0; i < count - num2; i++)
							{
								this.lvCommands.Items.Add(this.CreateCommandListViewItemFromPluginInfo(plugin.PluginInformation.Clone(num2 + i)));
							}
						}
						else if (count == -1)
						{
							this.lvCommands.Items.Add(this.CreateCommandListViewItemFromPluginInfo(plugin.PluginInformation.Clone(-1)));
						}
						continue;
					}
					catch (Exception ex)
					{
						PluginManager.HandlePluginException(ex, IntPtr.Zero, plugin.PluginInformation.Name, "Adding multi items to pool.");
						continue;
					}
				}
				if (plugin.PluginInformation.PluginType == PluginType.Background && plugin.BackgroundButtonSupported && !list.Contains(plugin.PluginInformation.PluginID))
				{
					this.lvCommands.Items.Add(this.CreateCommandListViewItemFromPluginInfo(plugin.PluginInformation));
				}
			}
			foreach (CommandButtonInfo cbi2 in CommandButtonManager.PooledItems)
			{
				this.lvCommands.Items.Add(this.CreateCommandListViewItemFromInfo(cbi2, this.lvgPool, null));
			}
			this.lvCommands.EndUpdate();
		}

		ListViewItem CreateCommandListViewItemFromInfo(CommandButtonInfo cbi, ListViewGroup lvg, ListViewItem lvi = null)
		{
			Bitmap bitmap = QCommandBar.ImageCache.CreateImageForInfo(cbi, this.CommandImageSize, null, false);
			if (bitmap == null)
			{
				if (cbi.Type == CommandType.BuiltIn)
				{
					if (cbi.BuiltinCommand == BuiltinCommandID.Separator)
					{
						bitmap = Resources_Image.separator32;
					}
					else if (cbi.BuiltinCommand == BuiltinCommandID.WindowOpacity)
					{
						bitmap = Resources_Image.transParency32;
					}
					else if (cbi.BuiltinCommand == BuiltinCommandID.FilterBox)
					{
						bitmap = Resources_Image.filterBox32;
					}
				}
				if (bitmap == null)
				{
					bitmap = QCommandBar.ImageCache.GetUnknownIcon(this.CommandImageSize, null, false);
				}
			}
			this.imageListCommand.Images.Add(cbi.ID.ToString(), bitmap);
			if (lvi == null)
			{
				lvi = new ListViewItem(lvg);
			}
			lvi.Text = cbi.DisplayText;
			lvi.Tag = cbi;
			lvi.ImageKey = cbi.ID.ToString();
			return lvi;
		}

		ListViewItem CreateCommandListViewItemFromPluginInfo(PluginInformation pi)
		{
			CommandButtonInfo commandButtonInfo = CommandButtonInfo.FromPluginID(pi.PluginID, pi);
			Image image = pi.GetImage(this.CommandImageSize);
			if (image == null)
			{
				image = QCommandBar.ImageCache.GetUnknownIcon(this.CommandImageSize, null, false);
			}
			this.imageListCommand.Images.Add(commandButtonInfo.ID.ToString(), image);
			return new ListViewItem(this.lvgPlugin)
			{
				Text = pi.Name,
				Tag = commandButtonInfo,
				ImageKey = commandButtonInfo.ID.ToString()
			};
		}

		void RemoveCommandPluginItem(int id)
		{
			bool flag = false;
			CommandButtonInfo cbi = CommandButtonManager.PluginItems.FirstOrDefault((CommandButtonInfo info) => info.ID == id);
			if (cbi != null)
			{
				PluginInformation pi = PluginManager.PluginInformations.FirstOrDefault((PluginInformation info) => info.PluginID == cbi.PluginID);
				if (pi != null)
				{
					if (pi.PluginType == PluginType.BackgroundMultiple)
					{
						int num;
						if (this.dicActivePluginMulti.TryGetValue(pi.PluginID, out num))
						{
							Plugin plugin2 = this.pluginManager.Plugins.Find((Plugin plugin) => plugin.PluginInformation.PluginID == pi.PluginID);
							if (plugin2 != null)
							{
								IBarMultipleCustomItems barMultipleCustomItems = plugin2.Instance as IBarMultipleCustomItems;
								if (barMultipleCustomItems != null && barMultipleCustomItems.Count - num <= 0)
								{
									flag = true;
								}
							}
						}
					}
					else if (pi.Options.HasFlag(PluginOptions.NoDuplication))
					{
						flag = true;
					}
				}
				if (flag)
				{
					ListViewItem listViewItem = this.lvCommands.Items.OfType<ListViewItem>().FirstOrDefault(delegate(ListViewItem item)
					{
						CommandButtonInfo commandButtonInfo = item.Tag as CommandButtonInfo;
						return commandButtonInfo != null && commandButtonInfo.PluginID == pi.PluginID;
					});
					if (listViewItem != null)
					{
						this.lvCommands.Items.Remove(listViewItem);
					}
				}
			}
		}

		void SaveCommandBar(bool fApply)
		{
			this.saveCommandButtonKeys();
			if (fApply)
			{
				this.InitializeCommandListViewItems();
			}
		}

		void EnsureVisiblePluginCommand()
		{
			if (this.lvgPlugin.Items.Count > 0)
			{
				this.lvgPlugin.Items[this.lvgPlugin.Items.Count - 1].EnsureVisible();
			}
		}

		void buildcommandButtonKeysShadow()
		{
			this.assignedKeyItemsSubset.Clear();
			foreach (KeyboardShortcutItem keyboardShortcutItem in KeyboardShortcutManager.GetAll(KeyboardShortcutType.CommandButton))
			{
				if (keyboardShortcutItem.CommandButtonInfo != null)
				{
					this.assignedKeyItemsSubset[keyboardShortcutItem.RawKey] = keyboardShortcutItem;
				}
			}
		}

		bool CheckKeyExistence_CommandButton(Keys keys, CommandButtonInfo cbi = null, Dictionary<int, KeyboardShortcutItem> keyItemsSubset = null, List<KeyboardShortcutItem> sessionCanceller = null)
		{
			keyItemsSubset = (keyItemsSubset ?? this.assignedKeyItemsSubset);
			KeyboardShortcutItem keyboardShortcutItem;
			if (!keyItemsSubset.TryGetValue((int)keys, out keyboardShortcutItem) || (cbi != null && keyboardShortcutItem.CommandButtonInfo.IsIdentical(cbi)))
			{
				return true;
			}
			string arg = keyboardShortcutItem.CommandButtonInfo.DisplayText;
			PluginInformation pluginInformation;
			if (string.IsNullOrEmpty(keyboardShortcutItem.CommandButtonInfo.DisplayText) && keyboardShortcutItem.CommandButtonInfo.Type == CommandType.PlugIn && PluginManager.TryGetPluginInformation(keyboardShortcutItem.CommandButtonInfo.PluginID, out pluginInformation))
			{
				arg = pluginInformation.Name;
			}
			string strMessage = string.Format(StringResources.Option.KeyShortcut[12], KeyShortcuts.ToString(keys), arg);
			if (DialogResult.OK == MessageForm.Show(base.Handle, strMessage, StringResources.Option.KeyShortcut[13], MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
			{
				keyItemsSubset.Remove((int)keys);
				keyboardShortcutItem.CommandButtonInfo.TemporaryKeyboardShortcut = 0;
				keyboardShortcutItem.CommandButtonInfo.KeyChanged = true;
				if (sessionCanceller != null)
				{
					sessionCanceller.Add(keyboardShortcutItem);
				}
				return true;
			}
			return false;
		}

		bool CommandButtonOverwriteKeyHandler(Keys key, CommandButtonInfo cbi, Dictionary<int, KeyboardShortcutItem> keyItemsSubset, List<KeyboardShortcutItem> sessionCanceller)
		{
			return this.CheckKeyExistence_Shortcuts(key, null) && this.CheckKeyExistence_Group(key, null) && this.CheckKeyExistence_AppLauncher(key, this.tnRoot_UserApps, null) && this.CheckKeyExistence_CommandButton(key, cbi, keyItemsSubset, sessionCanceller);
		}

		void saveCommandButtonKeys()
		{
			KeyboardShortcutManager.Clear(KeyboardShortcutType.CommandButton);
			int num = 0;
			foreach (CommandButtonInfo cbi in CommandButtonManager.AllItems)
			{
				CommandButtonManager.RefreshCommandButtonInfoKey(cbi, ref num);
			}
			CommandButtonManager.Save(CommandBarType.All);
		}

		void EditPoolCommandItem()
		{
			if (this.lvCommands.SelectedItems.Count == 1 && this.lvCommands.SelectedItems[0].Group == this.lvgPool)
			{
				CommandButtonInfo commandButtonInfo = this.lvCommands.SelectedItems[0].Tag as CommandButtonInfo;
				if (commandButtonInfo != null)
				{
					this.EditPoolCommandItemCore(commandButtonInfo, true);
				}
			}
		}

		void EditPoolCommandItemCore(CommandButtonInfo cbi, bool fListView = true)
		{
			using (CommandEditorForm commandEditorForm = new CommandEditorForm(cbi, null, false, null, new Func<Keys, CommandButtonInfo, Dictionary<int, KeyboardShortcutItem>, List<KeyboardShortcutItem>, bool>(this.CommandButtonOverwriteKeyHandler), this.assignedKeyItemsSubset, false))
			{
				if (DialogResult.OK == commandEditorForm.ShowDialog(this))
				{
					if (cbi.KeyChanged)
					{
						KeyboardShortcutItem keyboardShortcutItem;
						if (cbi.KeyboardShortcut != 0 && this.assignedKeyItemsSubset.TryGetValue(cbi.KeyboardShortcutWithoutFlags, out keyboardShortcutItem) && cbi == keyboardShortcutItem.CommandButtonInfo)
						{
							this.assignedKeyItemsSubset.Remove(cbi.KeyboardShortcutWithoutFlags);
						}
						if (cbi.TemporaryKeyboardShortcutWithoutFlags != 0)
						{
							this.assignedKeyItemsSubset[cbi.TemporaryKeyboardShortcutWithoutFlags] = new KeyboardShortcutItem(cbi.TemporaryKeyboardShortcut, cbi);
						}
					}
					if (fListView)
					{
						this.CreateCommandListViewItemFromInfo(cbi, this.lvgPool, this.lvCommands.SelectedItems[0]);
					}
					CommandButtonManager.Save((CommandBarType)0);
					InstanceManager.SyncProcesses(32796, MCR.MAKELPARAM(2, 0), IntPtr.Zero, true);
				}
			}
		}

		void CreateNewPoolCommandItem(CommandButtonInfo cbi)
		{
			ListViewItem listViewItem = this.CreateCommandListViewItemFromInfo(cbi, this.lvgPool, null);
			this.lvCommands.Items.Add(listViewItem);
			this.lvCommands.EnsureVisible(this.lvCommands.Items.IndexOf(listViewItem));
			CommandButtonManager.PooledItems.Add(cbi);
			CommandButtonManager.Save((CommandBarType)0);
			InstanceManager.SyncProcesses(32796, MCR.MAKELPARAM(2, 0), IntPtr.Zero, true);
		}

		void DeleteSelectedCommadItem()
		{
			if (this.lvCommands.SelectedItems.Count == 1)
			{
				ListViewItem listViewItem = this.lvCommands.SelectedItems[0];
				if (listViewItem.Group == this.lvgPool)
				{
					CommandButtonInfo commandButtonInfo = listViewItem.Tag as CommandButtonInfo;
					if (Config.Bool(Scts.NoDialogForCommandButtonDelete) || 6 == (int)MessageForm.Show(base.Handle, string.Format(StringResources.Dialogs.VersatileBar[0], commandButtonInfo.DisplayText), StringResources.Dialogs.VersatileBar[1], MessageBoxIcon.Question, -1, Scts.NoDialogForCommandButtonDelete))
					{
						foreach (KeyValuePair<int, KeyboardShortcutItem> keyValuePair in this.assignedKeyItemsSubset.ToArray<KeyValuePair<int, KeyboardShortcutItem>>())
						{
							if (keyValuePair.Value.CommandButtonInfo.IsIdentical(commandButtonInfo))
							{
								this.assignedKeyItemsSubset.Remove(keyValuePair.Key);
								break;
							}
						}
						this.lvCommands.RemoveItemAndSelectNext(listViewItem);
						CommandButtonManager.PooledItems.Remove(commandButtonInfo);
						CommandButtonManager.Save((CommandBarType)0);
					}
				}
			}
		}

		void btnCreateCommand_Click(object sender, EventArgs e)
		{
			this.CreateNewCommandInPool();
		}

		CommandButtonInfo CreateNewCommandInPool()
		{
			CommandButtonInfo commandButtonInfo = new CommandButtonInfo
			{
				TextLabelEnabled = true
			};
			using (CommandEditorForm commandEditorForm = new CommandEditorForm(commandButtonInfo, null, true, null, new Func<Keys, CommandButtonInfo, Dictionary<int, KeyboardShortcutItem>, List<KeyboardShortcutItem>, bool>(this.CommandButtonOverwriteKeyHandler), this.assignedKeyItemsSubset, false))
			{
				if (DialogResult.OK == commandEditorForm.ShowDialog(this))
				{
					if (commandButtonInfo.KeyChanged)
					{
						this.assignedKeyItemsSubset[commandButtonInfo.TemporaryKeyboardShortcutWithoutFlags] = new KeyboardShortcutItem(commandButtonInfo.TemporaryKeyboardShortcut, commandButtonInfo);
					}
					this.CreateNewPoolCommandItem(commandButtonInfo);
					return commandButtonInfo;
				}
			}
			return null;
		}

		void btnRemoveCommand_Click(object sender, EventArgs e)
		{
			this.DeleteSelectedCommadItem();
			this.btnRemoveCommand.Focus();
		}

		void btnEditCommand_Click(object sender, EventArgs e)
		{
			this.EditPoolCommandItem();
		}

		void btnBrowseCommandBarImage_Click(object sender, EventArgs e)
		{
			using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
			{
				openFileDialog.Filter = "Image Files(*.PNG;*.BMP;*.JPG;*.GIF)|*.PNG;*.BMP;*.JPG;*.GIF";
				openFileDialog.FileName = this.tbCommandBarImage.Text;
				openFileDialog.RestoreDirectory = true;
				openFileDialog.Title = "CommandBar Image";
				if (DialogResult.OK == openFileDialog.ShowDialog())
				{
					this.tbCommandBarImage.Text = openFileDialog.FileName;
				}
			}
		}

		void lvCommands_MouseDown(object sender, MouseEventArgs e)
		{
			ListViewItem itemAt = this.lvCommands.GetItemAt(e.X, e.Y);
			if (itemAt != null)
			{
				this.lviCommandDragStart = itemAt;
				this.pntCommandDragStart = e.Location;
			}
		}

		void lvCommands_MouseUp(object sender, MouseEventArgs e)
		{
			this.lviCommandDragStart = null;
			this.pntCommandDragStart = Point.Empty;
		}

		void lvCommands_MouseMove(object sender, MouseEventArgs e)
		{
			if (this.lviCommandDragStart != null && DragDropUtils.OutOfSystemDragSize(this.pntCommandDragStart, e.Location, base.Scaling))
			{
				CommandButtonInfo commandButtonInfo = this.lviCommandDragStart.Tag as CommandButtonInfo;
				if (commandButtonInfo != null)
				{
					using (QDataObject qdataObject = new QDataObject())
					{
						IntPtr intPtr = OptionDialog.AllocateGlobalMemForDragDrop(commandButtonInfo, this.lviCommandDragStart.Group == this.lvgPool);
						if (intPtr != IntPtr.Zero)
						{
							FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.CommandOptionItemInfo, TYMED.TYMED_HGLOBAL);
							STGMEDIUM stgmedium = new STGMEDIUM
							{
								tymed = TYMED.TYMED_HGLOBAL,
								unionmember = intPtr
							};
							try
							{
								qdataObject.SetData(ref formatetc, ref stgmedium, true);
								using (QDragDropHelper qdragDropHelper = new QDragDropHelper(this.CreateCommandItemDragImage(this.lviCommandDragStart)))
								{
									qdragDropHelper.EnableDescription();
									Rectangle itemRect = this.lvCommands.GetItemRect(this.lvCommands.Items.IndexOf(this.lviCommandDragStart), ItemBoundsPortion.Entire);
									qdragDropHelper.InitializeFromBitmap(qdataObject, new Point(e.X - itemRect.X, e.Y - itemRect.Y), ColorTranslator.ToWin32(Color.White), this.lvCommands.Handle);
								}
								DragDropEffects dragDropEffects;
								PInvoke.SHDoDragDrop(IntPtr.Zero, qdataObject, null, DragDropEffects.Move, out dragDropEffects);
							}
							catch (Exception)
							{
							}
						}
					}
				}
			}
		}

		void lvCommands_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.lvCommands.SelectedItems.Count == 1)
			{
				ListViewItem listViewItem = this.lvCommands.SelectedItems[0];
				this.btnEditCommand.Enabled = (this.btnRemoveCommand.Enabled = (listViewItem.Group == this.lvgPool));
				return;
			}
			this.btnEditCommand.Enabled = (this.btnRemoveCommand.Enabled = false);
		}

		void lvCommands_ItemActivate(object sender, EventArgs e)
		{
			this.EditPoolCommandItem();
		}

		void lvCommands_KeyPress(object sender, KeyPressEventArgs e)
		{
			e.Handled = true;
		}

		void lvCommands_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyData == Keys.Delete)
			{
				this.DeleteSelectedCommadItem();
			}
		}

		static IntPtr AllocateGlobalMemForDragDrop(CommandButtonInfo cbi, bool fFromPool)
		{
			CommandOptionItemInfo structure = default(CommandOptionItemInfo);
			structure.type = (int)cbi.Type;
			if (fFromPool)
			{
				structure.id = cbi.ID;
			}
			else if (cbi.Type == CommandType.BuiltIn)
			{
				structure.commandID = cbi.CommandID;
			}
			else if (cbi.Type == CommandType.PlugIn)
			{
				structure.pluginID = cbi.PluginID;
			}
			int value = Marshal.SizeOf<CommandOptionItemInfo>(structure);
			IntPtr intPtr = PInvoke.GlobalAlloc(66U, (IntPtr)value);
			if (intPtr != IntPtr.Zero)
			{
				IntPtr ptr = PInvoke.GlobalLock(intPtr);
				Marshal.StructureToPtr<CommandOptionItemInfo>(structure, ptr, false);
				PInvoke.GlobalUnlock(intPtr);
			}
			return intPtr;
		}

		Bitmap CreateCommandItemDragImage(ListViewItem lvi)
		{
			if (this.imageListCommand.Images.ContainsKey(this.lviCommandDragStart.ImageKey))
			{
				int index = this.lvCommands.Items.IndexOf(lvi);
				Rectangle itemRect = this.lvCommands.GetItemRect(index, ItemBoundsPortion.Entire);
				Bitmap bitmap = new Bitmap(itemRect.Width, itemRect.Height);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					Bitmap bitmap2 = this.imageListCommand.Images[this.lviCommandDragStart.ImageKey] as Bitmap;
					if (bitmap2 != null)
					{
						graphics.DrawImage(bitmap2, new Point((this.lvCommands.GetItemRect(index, ItemBoundsPortion.Icon).Width - 32) / 2, 0));
					}
					Rectangle itemRect2 = this.lvCommands.GetItemRect(index, ItemBoundsPortion.Label);
					itemRect2.X -= itemRect.X;
					itemRect2.Y -= itemRect.Y;
					graphics.FillRectangle(SystemBrushes.Highlight, itemRect2);
					TextRenderer.DrawText(graphics, lvi.Text, this.lvCommands.Font, itemRect2, SystemColors.HighlightText, SystemColors.Highlight, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
				}
				return bitmap;
			}
			return null;
		}

		void dropTargetCommandBar_DragEnter(object sender, QDragEventArgs e)
		{
			ushort num;
			if (e.Data.QueryDataFormats(new ushort[]
			{
				ClipboardFormats.CommandButtonInfo,
				ClipboardFormats.CommandOptionItemInfo
			}, out num))
			{
				e.Effect = DragDropEffects.Move;
				return;
			}
			e.Effect = DragDropEffects.None;
		}

		void dropTargetCommandBar_Drop(object sender, QDragEventArgs e)
		{
			int num = CommandButtonInfo.ExtractIDFromDataObject(e.Data);
			if (num != -1)
			{
				CommandButtonInfo commandButtonInfo = CommandButtonManager.FindByID(num, true);
				if (commandButtonInfo != null)
				{
					if (commandButtonInfo.Type == CommandType.PlugIn)
					{
						this.OnPluginButtonRemovedFromCommandBar(commandButtonInfo, true);
						return;
					}
					QCommandBar.SaveSettings(CommandBarSyncGenres.Items, CommandBarType.All);
					QCommandBar.Sync(CommandBarSyncGenres.Items, CommandBarType.All, IntPtr.Zero);
					if (commandButtonInfo.Type != CommandType.PlugIn && (commandButtonInfo.Type == CommandType.File || commandButtonInfo.Type == CommandType.Group || commandButtonInfo.Type == CommandType.ScriptingCommand))
					{
						this.CreateNewPoolCommandItem(commandButtonInfo);
					}
					this.InitializeCommandListViewItems();
				}
			}
		}

		void OnPluginButtonRemovedFromCommandBar(CommandButtonInfo cbi, bool fRefresCommandBar)
		{
			PluginInformation pluginInformation;
			if (PluginManager.TryGetPluginInformation(cbi.PluginID, out pluginInformation))
			{
				bool flag = false;
				bool flag2 = false;
				if (pluginInformation.PluginType == PluginType.BackgroundMultiple)
				{
					int num;
					if (this.dicActivePluginMulti.TryGetValue(pluginInformation.PluginID, out num))
					{
						this.dicActivePluginMulti[pluginInformation.PluginID] = num - 1;
						Plugin plugin;
						if (this.pluginManager.TryGetPlugin(pluginInformation.PluginID, out plugin))
						{
							IBarMultipleCustomItems barMultipleCustomItems = plugin.Instance as IBarMultipleCustomItems;
							if (barMultipleCustomItems != null && barMultipleCustomItems.Count > -1)
							{
								flag = true;
								pluginInformation = pluginInformation.Clone(num - 1);
							}
							flag2 = (num == 1);
						}
					}
				}
				else if (pluginInformation.Options.HasFlag(PluginOptions.NoDuplication))
				{
					flag = true;
					flag2 = true;
				}
				else
				{
					flag2 = (CommandButtonManager.PluginItems.FirstOrDefault((CommandButtonInfo info) => info.PluginID == cbi.PluginID) == null);
				}
				if (flag)
				{
					this.lvCommands.Items.Add(this.CreateCommandListViewItemFromPluginInfo(pluginInformation));
				}
				if (flag2)
				{
					Plugin plugin2;
					if (pluginInformation.PluginType == PluginType.Interactive)
					{
						this.pluginManager.UnloadPluginInstance(pluginInformation.PluginID, EndCode.Unloaded);
					}
					else if ((pluginInformation.PluginType == PluginType.Background || pluginInformation.PluginType == PluginType.BackgroundMultiple) && this.pluginManager.TryGetPlugin(pluginInformation.PluginID, out plugin2))
					{
						plugin2.Instance.Close(EndCode.Hidden);
					}
				}
			}
			if (fRefresCommandBar)
			{
				QCommandBar.SaveSettings(CommandBarSyncGenres.Items, CommandBarType.All);
				QCommandBar.Sync(CommandBarSyncGenres.Items, CommandBarType.All, IntPtr.Zero);
			}
		}

		void InitializePluginView()
		{
			this.pluginView.SuspendLayout();
			this.pluginView.ColumnCount = 1;
			this.pluginView.RowCount = 1;
			this.pluginView.ColumnStyles.Clear();
			this.pluginView.ColumnStyles.Add(new ColumnStyle());
			this.pluginView.RowStyles.Add(new RowStyle());
			this.CreatePluginViewItem(PluginManager.PluginAssemblies.ToArray(), false);
			this.pluginView.ResumeLayout();
			this.pluginView.PluginRemoved += this.pluginView_PluginRemoved;
			this.pluginView.PluginOptionRequired += this.pluginView_PluginOptionRequired;
			this.pluginView.PluginAboutRequired += this.pluginView_PluginAboutRequired;
			this.pluginView.QueryPluginInfoHasOption += this.pluginView_QueryPluginInfoHasOption;
			this.pluginView.DragDropEx += this.pluginView_DragDropEx;
		}

		void CreatePluginViewItem(PluginAssembly[] pluginAssemblies, bool fAddedByUser)
		{
			foreach (PluginAssembly pluginAssembly in pluginAssemblies)
			{
				if (pluginAssembly.PluginInfosExist)
				{
					bool flag = false;
					foreach (PluginViewItem pluginViewItem in this.pluginView.PluginViewItems)
					{
						if (pluginAssembly.Path == pluginViewItem.PluginInfo.Path)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						int num = 0;
						foreach (PluginInformation pluginInformation in pluginAssembly.PluginInformations)
						{
							if (fAddedByUser || pluginInformation.Enabled)
							{
								pluginInformation.Enabled = (pluginAssembly.Enabled = true);
							}
							this.pluginView.AddPluginViewItem(pluginInformation, pluginAssembly);
							num++;
						}
						if (num > 0 && fAddedByUser)
						{
							this.lstPluginAssembliesUserAdded.Add(pluginAssembly);
						}
					}
				}
			}
		}

		void SavePlugins(bool fApply)
		{
			this.lstPluginAssembliesUserAdded.Clear();
			List<PluginAssembly> list = new List<PluginAssembly>();
			foreach (PluginViewItem pluginViewItem in this.pluginView.PluginViewItems)
			{
				PluginAssembly pluingAssembly = pluginViewItem.PluingAssembly;
				if (pluingAssembly.Certificated || this.chb3rdPartyPlugin.Checked)
				{
					if (!list.Contains(pluingAssembly))
					{
						pluingAssembly.Enabled = false;
						list.Add(pluingAssembly);
					}
					PluginInformation pluginInfo = pluginViewItem.PluginInfo;
					pluginInfo.Enabled = pluginViewItem.PluginEnabled;
					if (pluginInfo.Enabled)
					{
						pluingAssembly.Enabled = true;
					}
					else
					{
						this.RemovePluginShortcutKeys(pluginInfo.PluginID);
					}
				}
				else
				{
					this.RemovePluginShortcutKeys(pluginViewItem.PluginInfo.PluginID);
				}
			}
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Plugins", true, true))
			{
				using (RegistryKey registryKey2 = registryKey.CreateSubKey("Paths"))
				{
					registryKey2.DeleteAllValues();
					List<string> list2 = new List<string>();
					foreach (PluginAssembly pluginAssembly in list)
					{
						if (pluginAssembly.PluginInfosExist)
						{
							foreach (PluginInformation pluginInformation in pluginAssembly.PluginInformations)
							{
								if (pluginInformation.Enabled)
								{
									list2.Add(pluginInformation.PluginID);
								}
							}
							registryKey2.SetValue(pluginAssembly.Title + pluginAssembly.Version, pluginAssembly.Path);
						}
					}
					RegistryUtil.Serialize<string>(list2.ToArray(), "Enabled", registryKey);
				}
			}
			this.SavePluginShortcuts();
			PluginManager.RefreshProcess(true);
			if (fApply)
			{
				this.pluginView.NotifyApplied();
				foreach (Plugin plugin in this.pluginManager.Plugins)
				{
					PluginInformation pluginInformation2 = plugin.PluginInformation;
					if (pluginInformation2 != null && pluginInformation2.Enabled && (pluginInformation2.PluginType == PluginType.Background || pluginInformation2.PluginType == PluginType.BackgroundMultiple) && this.listViewKeyboard.Groups[pluginInformation2.PluginID] == null)
					{
						string[] shortcutKeyActions = pluginInformation2.ShortcutKeyActions;
						if (shortcutKeyActions != null && shortcutKeyActions.Length != 0)
						{
							this.imageListLVGroup.Images.Add(pluginInformation2.PluginID, pluginInformation2.ImageSmall ?? this.imageCache[BmpCacheKey.Unknown16]);
							OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup = this.listViewKeyboard.InsertGroup(pluginInformation2.PluginID, pluginInformation2.Name + " (" + this.keyShortcutGroupNames[6] + ")", true, pluginInformation2.PluginID, false);
							for (int i = 0; i < shortcutKeyActions.Length; i++)
							{
								ListViewItem listViewItem = new ListViewItem(new string[]
								{
									shortcutKeyActions[i],
									""
								});
								listViewItem.Checked = false;
								listViewItem.Group = collapsibleListViewGroup.ListViewGroup;
								listViewItem.Tag = 0;
								listViewItem.Name = pluginInformation2.PluginID;
								this.listViewKeyboard.Items.Add(listViewItem);
							}
						}
					}
				}
			}
		}

		void SavePluginShortcuts()
		{
			Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
			for (int i = 0; i < this.listViewKeyboard.Items.Count; i++)
			{
				ListViewItem listViewItem = this.listViewKeyboard.Items[i];
				if (this.IsPluginKeyboardShortcutItem(listViewItem))
				{
					string name = listViewItem.Name;
					if (this.pluginManager.PluginInstantialized(name))
					{
						if (!dictionary.ContainsKey(name))
						{
							dictionary[name] = new List<int>();
						}
						int item = OptionDialog.makeKeyShortcutVal((int)listViewItem.Tag | (listViewItem.Checked ? 1048576 : 0));
						dictionary[name].Add(item);
					}
				}
			}
			List<PluginKey> list = new List<PluginKey>();
			foreach (string text in dictionary.Keys)
			{
				list.Add(new PluginKey(text, dictionary[text].ToArray()));
			}
			using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey("Software\\Quizo\\QTTabBar\\Plugins"))
			{
				RegistryUtil.Serialize<PluginKey>(list.ToArray(), "KeyboardShortcuts", registryKey);
			}
		}

		bool IsPluginKeyboardShortcutItem(ListViewItem lvi)
		{
			return !(lvi is OptionDialog.ListViewItemEx);
		}

		void SelectPluginBottom()
		{
			int num = this.pluginView.ItemsCount - 1;
			if (num > 0)
			{
				this.pluginView.SelectPlugin(num);
			}
		}

		void DeletePluginAssembly(PluginAssembly pa)
		{
			foreach (PluginInformation pluginInformation in pa.PluginInformations)
			{
				this.RemovePluginShortcutKeys(pluginInformation.PluginID);
			}
			if (this.lstPluginAssembliesUserAdded.Contains(pa))
			{
				pa.Dispose();
				this.lstPluginAssembliesUserAdded.Remove(pa);
			}
		}

		void RemovePluginShortcutKeys(string pluginID)
		{
			this.listViewKeyboard.BeginUpdate();
			ListViewGroup listViewGroup = this.listViewKeyboard.Groups[pluginID];
			if (listViewGroup != null)
			{
				List<ListViewItem> list = new List<ListViewItem>();
				foreach (object obj in listViewGroup.Items)
				{
					ListViewItem item = (ListViewItem)obj;
					list.Add(item);
				}
				foreach (ListViewItem item2 in list)
				{
					this.listViewKeyboard.Items.Remove(item2);
				}
				this.listViewKeyboard.Groups.Remove(listViewGroup);
			}
			this.listViewKeyboard.EndUpdate();
		}

		void pluginView_PluginRemoved(object sender, PluginOptionEventArgs e)
		{
			PluginAssembly pluingAssembly = e.PluginViewItem.PluingAssembly;
			if (pluingAssembly.PluginInformations.Count > 1)
			{
				string text = string.Empty;
				foreach (PluginInformation pluginInformation in pluingAssembly.PluginInformations)
				{
					text = text + " " + pluginInformation.Name + ",";
				}
				text = text.TrimEnd(new char[]
				{
					','
				});
				if (DialogResult.OK != MessageForm.Show(base.Handle, string.Format(StringResources.Option.Plugin[6], text), string.Empty, MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
				{
					e.Cancel = true;
					return;
				}
				this.pluginView.RemovePluginsRange(pluingAssembly.PluginInformations.ToArray());
			}
			this.DeletePluginAssembly(pluingAssembly);
		}

		void pluginView_DragDropEx(object sender, EventArgs e)
		{
			bool flag = true;
			foreach (string text in this.pluginView.DroppedFiles)
			{
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						PluginAssembly pluginAssembly = PluginAssembly.CreateFromPath(text, false);
						if (pluginAssembly != null && pluginAssembly.PluginInfosExist)
						{
							this.CreatePluginViewItem(new PluginAssembly[]
							{
								pluginAssembly
							}, true);
							if (flag)
							{
								flag = false;
								this.SelectPluginBottom();
							}
						}
					}
					catch (ThirdPartyPluginNotAllowedException)
					{
						this.Show3rdPartyPluginMessage();
					}
				}
			}
		}

		void Show3rdPartyPluginMessage()
		{
			base.Activate();
			MessageBox.Show(StringResources.Dialogs.Error[21], "QTTabBar", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		void pluginView_QueryPluginInfoHasOption(object sender, PluginOptionEventArgs e)
		{
			Plugin plugin;
			if (this.pluginManager.TryGetPlugin(e.PluginViewItem.PluginInfo.PluginID, out plugin) || PluginManager.TryGetStaticPlugin(e.PluginViewItem.PluginInfo.PluginID, out plugin))
			{
				try
				{
					e.HasOption = plugin.Instance.HasOption;
				}
				catch (Exception ex)
				{
					PluginManager.HandlePluginException(ex, base.Handle, e.PluginViewItem.PluginInfo.Name, "Checking if the plugin has option.");
					DebugUtil.AppendToCriticalExceptionLog(ex, "Error at Plugin: " + e.PluginViewItem.PluginInfo.Name);
				}
			}
		}

		void pluginView_PluginAboutRequired(object sender, PluginOptionEventArgs e)
		{
			new PluginAboutForm(e.PluginViewItem.PluginInfo, base.Bounds).Show(this);
		}

		void pluginView_PluginOptionRequired(object sender, PluginOptionEventArgs e)
		{
			if (this.callBack != null)
			{
				OptionDialogCallbackInfo obj = new OptionDialogCallbackInfo(OptionCallbackKind.PluginOption, e.PluginViewItem.PluginInfo.PluginID);
				this.callBack(obj);
			}
		}

		void btnBrowsePlugin_Click(object sender, EventArgs e)
		{
			using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
			{
				openFileDialog.Filter = "Plugin files (*.dll)|*.dll";
				openFileDialog.RestoreDirectory = true;
				openFileDialog.Multiselect = true;
				List<PluginAssembly> pluginAssemblies = PluginManager.PluginAssemblies;
				if (pluginAssemblies.Count > 0)
				{
					try
					{
						openFileDialog.InitialDirectory = Path.GetDirectoryName(pluginAssemblies[pluginAssemblies.Count - 1].Path);
					}
					catch
					{
					}
				}
				if (DialogResult.OK == openFileDialog.ShowDialog())
				{
					bool flag = true;
					foreach (string path in openFileDialog.FileNames)
					{
						try
						{
							PluginAssembly pluginAssembly = PluginAssembly.CreateFromPath(path, false);
							if (pluginAssembly != null && pluginAssembly.PluginInfosExist)
							{
								this.CreatePluginViewItem(new PluginAssembly[]
								{
									pluginAssembly
								}, true);
								if (flag)
								{
									flag = false;
									this.SelectPluginBottom();
								}
							}
						}
						catch (ThirdPartyPluginNotAllowedException)
						{
							this.Show3rdPartyPluginMessage();
						}
					}
				}
			}
		}

		void CreateShortcutItems()
		{
			this.imageListLVGroup = new ImageList(this.components);
			this.imageListLVGroup.ColorDepth = ColorDepth.Depth32Bit;
			this.listViewKeyboard.SetGroupImageList(this.imageListLVGroup, true);
			bool[] clpsds = OptionDialog.loadGroupStates();
			int num = 0;
			this.listViewKeyboard.BeginUpdate();
			this.lvisDeprecatedKeyShortcuts.Clear();
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup = this.listViewKeyboard.InsertGroup("general_TABNAV", this.keyShortcutGroupNames[0], true, string.Empty, OptionDialog.collapsedFor(clpsds, num++));
			this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_TabAndNavigation, collapsibleListViewGroup.ListViewGroup);
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup2 = this.listViewKeyboard.InsertGroup("general_WINBAR", this.keyShortcutGroupNames[1], true, string.Empty, OptionDialog.collapsedFor(clpsds, num++));
			this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_WindowAndToolbar, collapsibleListViewGroup2.ListViewGroup);
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup3 = this.listViewKeyboard.InsertGroup("general_FOCUS", this.keyShortcutGroupNames[9], true, string.Empty, OptionDialog.collapsedFor(clpsds, num++));
			this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_Focusing, collapsibleListViewGroup3.ListViewGroup);
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup4 = this.listViewKeyboard.InsertGroup("general_MENU", this.keyShortcutGroupNames[2], true, string.Empty, OptionDialog.collapsedFor(clpsds, num++));
			this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_Menu, collapsibleListViewGroup4.ListViewGroup);
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup5 = this.listViewKeyboard.InsertGroup("general_VIEW", this.keyShortcutGroupNames[7], true, string.Empty, OptionDialog.collapsedFor(clpsds, num++));
			this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_FolderView, collapsibleListViewGroup5.ListViewGroup);
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup6 = this.listViewKeyboard.InsertGroup("general_EXTRVW", this.keyShortcutGroupNames[8], true, string.Empty, OptionDialog.collapsedFor(clpsds, num++));
			this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_ExtraViews, collapsibleListViewGroup6.ListViewGroup);
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup7 = this.listViewKeyboard.InsertGroup("general_EDIT", this.keyShortcutGroupNames[3], true, string.Empty, OptionDialog.collapsedFor(clpsds, num++));
			this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_FileOps, collapsibleListViewGroup7.ListViewGroup);
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup8 = this.listViewKeyboard.InsertGroup("general_PREV", this.keyShortcutGroupNames[4], true, string.Empty, OptionDialog.collapsedFor(clpsds, num++));
			this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_Preview, collapsibleListViewGroup8.ListViewGroup);
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup9 = this.listViewKeyboard.InsertGroup("general_MISCS", this.keyShortcutGroupNames[5], true, string.Empty, OptionDialog.collapsedFor(clpsds, num++));
			this.AddShortcutKeyGroup(OptionDialog.KeyShortcutGroup_Miscs, collapsibleListViewGroup9.ListViewGroup);
			IEnumerable<KeyboardShortcutItem> all = KeyboardShortcutManager.GetAll(KeyboardShortcutType.Plugin);
			using (List<Plugin>.Enumerator enumerator = this.pluginManager.Plugins.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Plugin p = enumerator.Current;
					if (p.PluginInformation.ShortcutKeyActions != null && p.PluginInformation.ShortcutKeyActions.Length != 0)
					{
						this.imageListLVGroup.Images.Add(p.PluginInformation.PluginID, p.PluginInformation.ImageSmall ?? this.imageCache[BmpCacheKey.Unknown16]);
						OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup10 = this.listViewKeyboard.InsertGroup(p.PluginInformation.PluginID, p.PluginInformation.Name + " (" + this.keyShortcutGroupNames[6] + ")", true, p.PluginInformation.PluginID, OptionDialog.collapsedFor(clpsds, num++));
						KeyboardShortcutItem[] source = (from ksi in all
						where ksi.PluginID == p.PluginInformation.PluginID
						orderby ksi.Index
						select ksi).ToArray<KeyboardShortcutItem>();
						int j;
						int i;
						for (i = 0; i < p.PluginInformation.ShortcutKeyActions.Length; i = j + 1)
						{
							KeyboardShortcutItem keyboardShortcutItem = source.FirstOrDefault((KeyboardShortcutItem ksi) => ksi.Index == i);
							bool @checked = keyboardShortcutItem != null && KeyShortcuts.Enabled(keyboardShortcutItem.Value);
							Keys keys = (Keys)((keyboardShortcutItem != null) ? (keyboardShortcutItem.Value & -1048577) : 0);
							ListViewItem listViewItem = new ListViewItem(new string[]
							{
								p.PluginInformation.ShortcutKeyActions[i],
								KeyShortcuts.ToString(keys)
							});
							listViewItem.Checked = @checked;
							listViewItem.Group = collapsibleListViewGroup10.ListViewGroup;
							listViewItem.Tag = keys;
							listViewItem.Name = p.PluginInformation.PluginID;
							listViewItem.ToolTipText = p.PluginInformation.Name + " ver:" + p.PluginInformation.Version;
							this.listViewKeyboard.Items.Add(listViewItem);
							j = i;
						}
					}
				}
			}
			this.listViewKeyboard.EndUpdate();
		}

		void AddShortcutKeyGroup(int[] arrKeyShortcuts, ListViewGroup lvg)
		{
			for (int i = 0; i < arrKeyShortcuts.Length; i++)
			{
				int num = Config.ShortcutKeys[arrKeyShortcuts[i]];
				bool @checked = (num & 1048576) != 0;
				Keys keys = (Keys)(num & -1048577);
				bool flag = OptionDialog.Index_CanPassThru.Contains(arrKeyShortcuts[i]);
				OptionDialog.ListViewItemEx listViewItemEx = new OptionDialog.ListViewItemEx(new string[]
				{
					StringResources.Global.ShortcutKeyName[arrKeyShortcuts[i]] + (flag ? " *" : string.Empty),
					KeyShortcuts.ToString(keys)
				});
				listViewItemEx.Checked = @checked;
				listViewItemEx.Group = lvg;
				listViewItemEx.Tag = keys;
				listViewItemEx.KeyShortcut = arrKeyShortcuts[i];
				if (OptionDialog.DeprecatedKeyShortcuts.Contains(arrKeyShortcuts[i]))
				{
					listViewItemEx.Checked = false;
					listViewItemEx.Tag = 0;
					listViewItemEx.Group = null;
					this.lvisDeprecatedKeyShortcuts.Add(listViewItemEx);
				}
				else
				{
					this.listViewKeyboard.Items.Add(listViewItemEx);
				}
			}
		}

		bool CheckKeyExistence_Shortcuts(Keys keys, ListViewItem lviCurrent)
		{
			foreach (object obj in this.listViewKeyboard.Items)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				bool flag = ((int)listViewItem.Tag & 2097152) != 0;
				Keys keys2 = (Keys)((int)listViewItem.Tag & -2097153);
				if (keys == keys2 && listViewItem != lviCurrent)
				{
					string strMessage = string.Format(StringResources.Option.KeyShortcut[12], KeyShortcuts.ToString(keys), listViewItem.SubItems[0].Text);
					if (DialogResult.OK == MessageForm.Show(base.Handle, strMessage, StringResources.Option.KeyShortcut[13], MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
					{
						Keys keys3 = flag ? ((Keys)2097152) : Keys.None;
						listViewItem.Checked = false;
						listViewItem.SubItems[1].Text = KeyShortcuts.ToString(keys3);
						listViewItem.Tag = keys3;
						return true;
					}
					return false;
				}
			}
			return true;
		}

		void SaveShortcuts()
		{
			List<OptionDialog.ListViewItemEx> list = this.listViewKeyboard.Items.OfType<OptionDialog.ListViewItemEx>().ToList<OptionDialog.ListViewItemEx>();
			list.AddRange(this.lvisDeprecatedKeyShortcuts);
			Config.ShortcutKeys = (from x in list
			orderby x.KeyShortcut
			select (int)x.Tag | (x.Checked ? 1048576 : 0)).ToArray<int>();
			for (int i = 0; i < Config.ShortcutKeys.Length; i++)
			{
				if (Config.ShortcutKeys[i] != 0)
				{
					KeyboardShortcutManager.Register(new KeyboardShortcutItem(Config.ShortcutKeys[i], i), false);
				}
			}
		}

		void listViewKeyboard_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
			if (!KeyShortcuts.IsInvalid(e.KeyCode, e.Modifiers) && this.listViewKeyboard.SelectedItems.Count == 1)
			{
				ListViewItem listViewItem = this.listViewKeyboard.SelectedItems[0];
				if (listViewItem.Tag != null)
				{
					bool flag = ((int)listViewItem.Tag & 2097152) != 0;
					int num = (int)listViewItem.Tag & -2097153;
					if (num != (int)e.KeyData)
					{
						if (e.KeyCode == Keys.Escape)
						{
							if (e.Modifiers == Keys.Shift)
							{
								OptionDialog.ListViewItemEx listViewItemEx = listViewItem as OptionDialog.ListViewItemEx;
								if (listViewItemEx != null && OptionDialog.Index_CanPassThru.Contains(listViewItemEx.KeyShortcut))
								{
									if (!flag)
									{
										num |= 2097152;
									}
									listViewItem.SubItems[1].Text = KeyShortcuts.ToString((Keys)num);
									listViewItem.Tag = num;
								}
							}
							else
							{
								listViewItem.SubItems[1].Text = KeyShortcuts.ToString(flag ? ((Keys)2097152) : Keys.None);
								listViewItem.Tag = (flag ? 2097152 : 0);
								listViewItem.Checked = false;
							}
						}
						else if ((e.Modifiers != Keys.None || this.chbAllowOnekey.Checked) && this.CheckKeyExistence_Shortcuts(e.KeyData, listViewItem) && this.CheckKeyExistence_AppLauncher(e.KeyData, this.tnRoot_UserApps, null) && this.CheckKeyExistence_Group(e.KeyData, null) && this.CheckKeyExistence_CommandButton(e.KeyData, null, null, null))
						{
							Keys keys = e.KeyData | (flag ? ((Keys)2097152) : Keys.None);
							listViewItem.SubItems[1].Text = KeyShortcuts.ToString(keys);
							listViewItem.Tag = keys;
							listViewItem.Checked = true;
						}
						e.IsInputKey = false;
					}
				}
			}
		}

		void listViewKeyboard_KeyPress(object sender, KeyPressEventArgs e)
		{
			e.Handled = true;
		}

		void btnCopyKeys_Click(object sender, EventArgs e)
		{
			string text = string.Empty;
			string text2 = "\t";
			foreach (KeyboardShortcutFinder.KeyFinderData keyFinderData in KeyboardShortcutFinder.CreateDataSource())
			{
				text = string.Concat(new string[]
				{
					text,
					KeyShortcuts.ToString(keyFinderData.Keys),
					text2,
					keyFinderData.Action,
					string.IsNullOrEmpty(keyFinderData.Path) ? string.Empty : (text2 + keyFinderData.Path),
					string.IsNullOrEmpty(keyFinderData.Genre) ? string.Empty : (text2 + keyFinderData.Genre),
					"\n"
				});
			}
			ShellMethods.SetStringClipboard(text, true);
		}

		void btnCollapseAll_Click(object sender, EventArgs e)
		{
			this.listViewKeyboard.CollapseAll();
		}

		static bool[] loadGroupStates()
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
			{
				if (registryKey != null)
				{
					byte[] array = registryKey.GetValue("OptionKeyCollapsedGroups") as byte[];
					if (array != null)
					{
						return (from b in array
						select b > 0).ToArray<bool>();
					}
				}
			}
			return null;
		}

		void saveKeyGroupStates()
		{
			List<bool> list = new List<bool>();
			foreach (OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup in this.listViewKeyboard.CollapsibleGroups)
			{
				list.Add(collapsibleListViewGroup.Collapsed);
			}
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", true, true))
			{
				registryKey.SetValue("OptionKeyCollapsedGroups", (from f in list
				select f ? 1 : 0).ToArray<byte>());
			}
		}

		static bool collapsedFor(bool[] clpsds, int index)
		{
			return clpsds != null && clpsds.Length > index && clpsds[index];
		}

		void InitializePreviewExts()
		{
			this.lvPreviewExt.BeginUpdate();
			this.lvPreviewExt.Items.Clear();
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup = this.lvPreviewExt.InsertGroup("prvpct", StringResources.Option.Preview[18], true, string.Empty, false);
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup2 = this.lvPreviewExt.InsertGroup("prvmda", StringResources.Option.Preview[19], true, string.Empty, false);
			OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup3 = this.lvPreviewExt.InsertGroup("prvtxt", StringResources.Option.Preview[20], true, string.Empty, false);
			foreach (string text in Config.PreviewImageExtensions)
			{
				ListViewItem listViewItem = new ListViewItem(text);
				listViewItem.Name = text;
				listViewItem.Group = collapsibleListViewGroup.ListViewGroup;
				this.lvPreviewExt.Items.Add(listViewItem);
			}
			foreach (string text2 in Config.PreviewMovieExtensions)
			{
				ListViewItem listViewItem2 = new ListViewItem(text2);
				listViewItem2.Name = text2;
				listViewItem2.Group = collapsibleListViewGroup2.ListViewGroup;
				this.lvPreviewExt.Items.Add(listViewItem2);
			}
			foreach (string text3 in Config.PreviewTextExtensions)
			{
				ListViewItem listViewItem3 = new ListViewItem(text3);
				listViewItem3.Name = text3;
				listViewItem3.Group = collapsibleListViewGroup3.ListViewGroup;
				this.lvPreviewExt.Items.Add(listViewItem3);
			}
			this.lvPreviewExt.EndUpdate();
		}

		void InitializePreviewMonitors()
		{
			this.lcPreviewFullScreenFixedMonitor.Items.Clear();
			this.lcPreviewFullScreenFixedMonitor.ComboBox.DisplayMember = "Name";
			int num = 0;
			int num2 = 0;
			DISPLAY_DEVICE display_DEVICE = default(DISPLAY_DEVICE);
			display_DEVICE.cb = Marshal.SizeOf<DISPLAY_DEVICE>(display_DEVICE);
			int num3 = 0;
			while (PInvoke.EnumDisplayDevices(null, num3++, ref display_DEVICE, 0))
			{
				if (display_DEVICE.StateFlags.HasFlag(DisplayDeviceStates.DISPLAY_DEVICE_ATTACHED_TO_DESKTOP))
				{
					DISPLAY_DEVICE display_DEVICE2 = default(DISPLAY_DEVICE);
					display_DEVICE2.cb = Marshal.SizeOf<DISPLAY_DEVICE>(display_DEVICE2);
					int num4 = 0;
					bool flag = display_DEVICE.StateFlags.HasFlag(DisplayDeviceStates.DISPLAY_DEVICE_PRIMARY_DEVICE);
					while (PInvoke.EnumDisplayDevices(display_DEVICE.DeviceName, num4++, ref display_DEVICE2, 0))
					{
						if (display_DEVICE2.StateFlags.HasFlag(DisplayDeviceStates.DISPLAY_DEVICE_ATTACHED_TO_DESKTOP))
						{
							string str = string.Empty;
							DEVMODE structure = default(DEVMODE);
							structure.dmSize = (short)Marshal.SizeOf<DEVMODE>(structure);
							if (PInvoke.EnumDisplaySettings(display_DEVICE.DeviceName, -1, ref structure))
							{
								str = string.Concat(new string[]
								{
									"(",
									structure.dmPosition.x.ToString(),
									", ",
									structure.dmPosition.y.ToString(),
									") - ",
									structure.dmPelsWidth.ToString(),
									"×",
									structure.dmPelsHeight.ToString()
								});
							}
							string name = display_DEVICE2.DeviceString + (flag ? " (Primary)" : "") + " " + str;
							if (display_DEVICE2.DeviceID == Config.PreviewFullScreenMonitorID)
							{
								num = num2;
							}
							this.lcPreviewFullScreenFixedMonitor.Items.Add(new DisplayMonitor(name, display_DEVICE2.DeviceID));
							num2++;
						}
					}
				}
			}
			if (this.lcPreviewFullScreenFixedMonitor.Items.Count > num)
			{
				this.lcPreviewFullScreenFixedMonitor.SelectedIndex = num;
			}
		}

		void SavePreviewExts()
		{
			Config.PreviewImageExtensions.Clear();
			Config.PreviewMovieExtensions.Clear();
			Config.PreviewTextExtensions.Clear();
			foreach (object obj in this.lvPreviewExt.Groups["prvpct"].Items)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				Config.PreviewImageExtensions.Add(listViewItem.Name);
			}
			foreach (object obj2 in this.lvPreviewExt.Groups["prvmda"].Items)
			{
				ListViewItem listViewItem2 = (ListViewItem)obj2;
				Config.PreviewMovieExtensions.Add(listViewItem2.Name);
			}
			foreach (object obj3 in this.lvPreviewExt.Groups["prvtxt"].Items)
			{
				ListViewItem listViewItem3 = (ListViewItem)obj3;
				Config.PreviewTextExtensions.Add(listViewItem3.Name);
			}
		}

		void btnPreviewFonts_Click(object sender, EventArgs e)
		{
			if (sender == this.btnChoosePreviewFont)
			{
				try
				{
					using (FontDialog fontDialog = new FontDialog())
					{
						fontDialog.Font = this.btnChoosePreviewFont.Font;
						fontDialog.ShowEffects = false;
						fontDialog.AllowVerticalFonts = false;
						if (DialogResult.OK == fontDialog.ShowDialog())
						{
							this.btnChoosePreviewFont.Font = fontDialog.Font;
						}
					}
					return;
				}
				catch
				{
					SystemSounds.Hand.Play();
					return;
				}
			}
			if (sender == this.btnPreviewFontDefault)
			{
				this.btnChoosePreviewFont.Font = null;
				this.btnPreviewForeColor.Color = Color.FromArgb(255, Config.Default.PreviewTextForeColor);
				this.btnPreviewBackColor.Color = Color.FromArgb(255, Config.Default.PreviewTextBackColor);
			}
		}

		void btnPreviewAddExt_Click(object sender, EventArgs e)
		{
			string text = PathString.SanitizeNameString(this.tbPreviewExt.Text).Replace(" ", string.Empty).Replace(";", string.Empty).TrimStart(new char[]
			{
				'.'
			}).ToLower();
			if (text.Length > 0)
			{
				text = "." + text;
				int num = this.rbPreviewPicture.Checked ? 0 : (this.rbPreviewMedia.Checked ? 1 : 2);
				int num2 = this.lvPreviewExt.Items.IndexOfKey(text);
				if (num2 != -1)
				{
					int num3 = this.lvPreviewExt.Groups.IndexOf(this.lvPreviewExt.Items[num2].Group);
					if (num != num3)
					{
						this.lvPreviewExt.Items[num2].Group = this.lvPreviewExt.Groups[num];
					}
					this.lvPreviewExt.Items[num2].Selected = true;
					this.lvPreviewExt.EnsureVisible(num2);
				}
				else
				{
					ListViewItem listViewItem = new ListViewItem(text);
					listViewItem.Group = this.lvPreviewExt.Groups[num];
					listViewItem.Name = text;
					this.lvPreviewExt.Items.Add(listViewItem).Selected = true;
					this.lvPreviewExt.EnsureVisible(this.lvPreviewExt.Items.IndexOf(listViewItem));
				}
			}
			else
			{
				SystemSounds.Beep.Play();
			}
			this.tbPreviewExt.SelectAll();
			this.tbPreviewExt.Focus();
		}

		void btnPreviewRemoveExt_Click(object sender, EventArgs e)
		{
			if (this.lvPreviewExt.SelectedItems.Count > 0)
			{
				ListViewItem listViewItem = this.lvPreviewExt.SelectedItems[0];
				ListViewGroup group = listViewItem.Group;
				int num = group.Items.IndexOf(listViewItem);
				this.lvPreviewExt.Items.Remove(listViewItem);
				if (group.Items.Count > num)
				{
					group.Items[num].Selected = true;
					return;
				}
				if (group.Items.Count > num - 1 && num > 0)
				{
					group.Items[num - 1].Selected = true;
				}
			}
		}

		void RestoreDefaultPreviewExtensions()
		{
			this.lvPreviewExt.BeginUpdate();
			this.lvPreviewExt.Items.Clear();
			foreach (string text in PreviewTip.MakeDefaultImgExts())
			{
				ListViewItem listViewItem = new ListViewItem(text);
				listViewItem.Name = text;
				listViewItem.Group = this.lvPreviewExt.Groups[0];
				this.lvPreviewExt.Items.Add(listViewItem);
			}
			foreach (string text2 in PreviewTip.MakeDefaultMovExts())
			{
				ListViewItem listViewItem2 = new ListViewItem(text2);
				listViewItem2.Name = text2;
				listViewItem2.Group = this.lvPreviewExt.Groups[1];
				this.lvPreviewExt.Items.Add(listViewItem2);
			}
			foreach (string text3 in PreviewTip.MakeDefaultTxtExts())
			{
				ListViewItem listViewItem3 = new ListViewItem(text3);
				listViewItem3.Name = text3;
				listViewItem3.Group = this.lvPreviewExt.Groups[2];
				this.lvPreviewExt.Items.Add(listViewItem3);
			}
			this.lvPreviewExt.EndUpdate();
		}

		void tbPreviewExt_TextChanged(object sender, EventArgs e)
		{
			this.btnPreviewAddExt.Enabled = !string.IsNullOrWhiteSpace(this.tbPreviewExt.Text);
		}

		void lvPreviewExt_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.btnPreviewRemoveExt.Enabled = (this.lvPreviewExt.SelectedItems.Count > 0);
		}

		void lvPreviewExt_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete)
			{
				if (this.btnPreviewRemoveExt.Enabled)
				{
					this.btnPreviewRemoveExt.PerformClick();
				}
				e.Handled = true;
			}
		}

		void trackBarPreviewVol_Scroll(object sender, EventArgs e)
		{
			int value = this.trackBarPreviewVol.Value;
			this.lblPreviewVol.Text = Math.Ceiling((double)value / 10.0).ToString() + "%";
		}

		void btnClearPreviewCache_Click(object sender, EventArgs e)
		{
			PreviewTip.ClearChache();
		}

		void lcPreviewFullScreenMonitor_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.lcPreviewFullScreenFixedMonitor.Enabled = (this.lcPreviewFullScreenMonitor.SelectedIndex == 3);
		}

		void btnBrowseDesktopToolTitleImage_Click(object sender, EventArgs e)
		{
			using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
			{
				openFileDialog.Filter = "Image Files(*.PNG;*.BMP;*.JPG;*.GIF)|*.PNG;*.BMP;*.JPG;*.GIF";
				openFileDialog.FileName = this.tbDesktopToolTitleImage.Text;
				openFileDialog.RestoreDirectory = true;
				openFileDialog.Title = "Desktop Tool Menu Title Image";
				if (DialogResult.OK == openFileDialog.ShowDialog())
				{
					this.tbDesktopToolTitleImage.Text = openFileDialog.FileName;
				}
			}
		}

		void btnChooseSounds_Click(object sender, EventArgs e)
		{
			TextBox[] array = new TextBox[]
			{
				this.tbCopySound,
				this.tbCutSound,
				this.tbPasteSound,
				this.tbDeleteSound,
				this.tbFinishSound
			};
			TextBox textBox = null;
			if (sender == this.btnChooseCopySound)
			{
				textBox = this.tbCopySound;
			}
			else if (sender == this.btnChooseCutSound)
			{
				textBox = this.tbCutSound;
			}
			else if (sender == this.btnChoosePasteSound)
			{
				textBox = this.tbPasteSound;
			}
			else if (sender == this.btnChooseDeleteSound)
			{
				textBox = this.tbDeleteSound;
			}
			else if (sender == this.btnChooseFinishSound)
			{
				textBox = this.tbFinishSound;
			}
			if (textBox != null)
			{
				using (System.Windows.Forms.OpenFileDialog openFileDialog = new System.Windows.Forms.OpenFileDialog())
				{
					openFileDialog.Filter = "Wave Sound File|*.wav";
					openFileDialog.RestoreDirectory = true;
					bool flag = false;
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i].Text.Length != 0)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Windows) + "\\Media";
					}
					openFileDialog.FileName = textBox.Text;
					if (DialogResult.OK == openFileDialog.ShowDialog(this))
					{
						textBox.Text = openFileDialog.FileName;
					}
				}
			}
		}

		void btnsPlaySounds_Click(object sender, EventArgs e)
		{
			string text = string.Empty;
			if (sender == this.btnPlayCopy)
			{
				text = this.tbCopySound.Text;
			}
			else if (sender == this.btnPlayCut)
			{
				text = this.tbCutSound.Text;
			}
			else if (sender == this.btnPlayPaste)
			{
				text = this.tbPasteSound.Text;
			}
			else if (sender == this.btnPlayDelete)
			{
				text = this.tbDeleteSound.Text;
			}
			else if (sender == this.btnPlayFinished)
			{
				text = this.tbFinishSound.Text;
			}
			else if (sender == this.btnTestPlayNavigationSound)
			{
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("AppEvents\\Schemes\\Apps\\Explorer\\Navigating\\.Current"))
				{
					if (registryKey != null)
					{
						text = (registryKey.GetValue(string.Empty) as string);
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				PInvoke.PlaySound(text, IntPtr.Zero, SND.ASYNC | SND.NODEFAULT | SND.FILENAME | (this.chbSoundSystemSession.Checked ? SND.SYSTEM : SND.SYNC));
			}
		}

		void btnOpenControlPanel_Sound_Click(object sender, EventArgs e)
		{
			Process.Start("rundll32.exe", "shell32.dll,Control_RunDLL mmsys.cpl,,2");
		}

		void btnPayPal_Click(object sender, EventArgs e)
		{
			try
			{
				Process.Start(Resources_String.PayPalURL);
			}
			catch
			{
			}
		}

		void btnClearNoDialogFlags_Click(object sender, EventArgs e)
		{
			Config.ClearNoDialogFlags();
			this.btnClearNoDialogFlags.Enabled = false;
		}

		void linkBugReport_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Process.Start("https://qttabbar.backlog.jp/projects/Q");
		}

		void gpDon_Layout(object sender, LayoutEventArgs e)
		{
			this.btnPayPal.Location = new Point((this.gpDon.Width - this.btnPayPal.Width) / 2, this.btnPayPal.Top);
		}

		void SaveAutoSaver()
		{
			SettingSaver.DirectoryPath = this.tbSaveSetting.Text;
			SettingSaver.IntervalDay = (int)this.lnSaveSettingInterval.Value;
		}

		void btnDelACSource_Click(object sender, EventArgs e)
		{
			if (this.callBack != null)
			{
				this.callBack(new OptionDialogCallbackInfo(OptionCallbackKind.AutoCompleteSourceCleared, null));
			}
		}

		void btnRebuildShellIconCache_Click(object sender, EventArgs e)
		{
			ShellCleaner.ClearIconCache();
		}

		void btnClearFolderSettings_Click(object sender, EventArgs e)
		{
			ShellCleaner.ClearFolderStates();
		}

		void btnSaveDesktopIconPos_Click(object sender, EventArgs e)
		{
			ShellUtils.SaveDesktopIconPositions(this, null);
		}

		void btnLoadDesktopIconPos_Click(object sender, EventArgs e)
		{
			ShellUtils.LoadDesktopIconPositions(this, null);
		}

		void btnDeleteMRUs_Click(object sender, EventArgs e)
		{
			ShellMRU shellMRU = ShellMRU.None;
			if (sender == this.btnDeleteMRU_RunMRU)
			{
				shellMRU = ShellMRU.Run;
			}
			else if (sender == this.btnDeleteMRU_TypedPaths)
			{
				shellMRU = ShellMRU.TypedPath;
			}
			else if (sender == this.btnDeleteMRU_WordWheelQuery)
			{
				shellMRU = ShellMRU.SearchBar;
			}
			else if (sender == this.btnDeleteMRU_RecentDocs)
			{
				shellMRU = ShellMRU.StartMenuRecentItems;
			}
			else if (sender == this.btnDeleteMRU_StartMenu)
			{
				shellMRU = ShellMRU.StartMenuRecentPrograms;
			}
			if (shellMRU != ShellMRU.None)
			{
				ShellCleaner.DeleteMRU(shellMRU);
			}
		}

		void btnOpenLogWindow_Click(object sender, EventArgs e)
		{
			PInvoke.PostMessage(MessageListenerWindow.WindowHandle, 32802, 0, 0);
		}

		void optionControl_SearchBoxTextChanged(object sender, EventArgs e)
		{
			if (!this.fSearchGridViewInitialized)
			{
				this.InitializeSearchGridView();
				this.fSearchGridViewInitialized = true;
			}
			if (!string.IsNullOrWhiteSpace(this.optionControl.SearchText))
			{
				this.lstSearchResultCurrentSource = (from result in this.lstSearchResultSource
				where this.optionControl.SearchText.Split(null, StringSplitOptions.RemoveEmptyEntries).All((string search) => result.HitText.IndexOf(search, StringComparison.OrdinalIgnoreCase) != -1)
				select result).ToList<OptionDialog.OptionSearchResultItem>();
				this.dgvSearchResult.DataSource = this.lstSearchResultCurrentSource;
				this.optionControl.ShowSearchResultPanel();
				return;
			}
			this.dgvSearchResult.DataSource = null;
			if (this.optionControl.SearchTextBoxHasFocus)
			{
				this.optionControl.HideSearchResultPanel();
			}
		}

		void dgvSearchResult_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex > -1)
			{
				OptionDialog.OptionSearchResultItem result = (OptionDialog.OptionSearchResultItem)this.dgvSearchResult.Rows[e.RowIndex].DataBoundItem;
				this.OnSearchResultClick(result);
			}
		}

		void dgvSearchResult_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			int index = (e.ColumnIndex == 0) ? 1 : 0;
			bool flag = ComparableObject<OptionDialog.OptionSearchResultItem>.SetSort(e.ColumnIndex);
			this.lstSearchResultCurrentSource.Sort();
			this.dgvSearchResult.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = (flag ? SortOrder.Ascending : SortOrder.Descending);
			this.dgvSearchResult.Columns[index].HeaderCell.SortGlyphDirection = SortOrder.None;
			this.dgvSearchResult.Refresh();
		}

		void dgvSearchResult_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
		{
			e.PaintParts &= ~DataGridViewPaintParts.Focus;
		}

		void InitializeSearchGridView()
		{
			this.lstSearchResultSource = new List<OptionDialog.OptionSearchResultItem>();
			for (int i = 0; i < this.optionControl.Switches.Count; i++)
			{
				OptionDialogTab odt = (OptionDialogTab)i;
				this.traverseControls(this.optionControl.Items[i], odt, this.lstSearchResultSource);
			}
			this.dgvSearchResult.AutoGenerateColumns = false;
			if (!this.fSearchGridViewInitialized)
			{
				DataGridViewColumn dataGridViewColumn = this.dgvSearchResult.Columns[0];
				DataGridViewColumn dataGridViewColumn2 = this.dgvSearchResult.Columns[1];
				dataGridViewColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCellsExceptHeader;
				dataGridViewColumn.Width = Graphic.ScaleBy(base.Scaling, 128);
				dataGridViewColumn.MinimumWidth = Graphic.ScaleBy(base.Scaling, 80);
				dataGridViewColumn.HeaderText = StringResources.Option.SearchOpt[1];
				dataGridViewColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
				dataGridViewColumn2.FillWeight = 100f;
				dataGridViewColumn2.HeaderText = StringResources.Option.SearchOpt[2];
				dataGridViewColumn2.MinimumWidth = Graphic.ScaleBy(base.Scaling, 128);
				this.optionPanelItemSearchResult.Text = StringResources.Option.SearchOpt[0];
			}
		}

		void OnSearchResultClick(OptionDialog.OptionSearchResultItem result)
		{
			this.optionControl.SelectedIndex = (int)result.Tab;
			result.Control.Focus();
			if (result.InnerTabPageIndex != -1)
			{
				int num;
				TabControl anscestorTabControl = OptionDialog.GetAnscestorTabControl(result.Control, out num);
				if (anscestorTabControl != null && -1 < num && num < anscestorTabControl.TabCount)
				{
					anscestorTabControl.SelectedIndex = num;
				}
			}
			if (result.ListViewItem != null)
			{
				if (result.ListViewItem.Group != null)
				{
					OptionDialog.CollapsibleListView collapsibleListView = result.Control as OptionDialog.CollapsibleListView;
					if (collapsibleListView != null)
					{
						collapsibleListView.Expand(result.ListViewItem.Group);
					}
				}
				result.ListViewItem.Selected = true;
				((ListView)result.Control).EnsureVisible(result.ListViewItem.Index);
			}
			if (result.TreeNode != null)
			{
				result.TreeNode.TreeView.SelectedNode = result.TreeNode;
			}
			CheckBoxCollection checkBoxCollection = result.Control as CheckBoxCollection;
			if (checkBoxCollection != null)
			{
				checkBoxCollection.SetSelected(result.Index, true);
			}
			this.LockWindow(true);
			new ControlFlasher(result.Control).Flash(400, 3, delegate()
			{
				this.LockWindow(false);
			});
			this.optionControl.ClearSearchText();
		}

		void InvokeSelectedSearchResult()
		{
			if (this.dgvSearchResult.SelectedRows.Count == 1)
			{
				OptionDialog.OptionSearchResultItem result = (OptionDialog.OptionSearchResultItem)this.dgvSearchResult.SelectedRows[0].DataBoundItem;
				this.OnSearchResultClick(result);
			}
		}

		void traverseControls(Control ctrlRoot, OptionDialogTab odt, IList<OptionDialog.OptionSearchResultItem> lst)
		{
			string textFromOptionControl = OptionDialog.GetTextFromOptionControl(ctrlRoot);
			if (!string.IsNullOrEmpty(textFromOptionControl) && textFromOptionControl != "...")
			{
				lst.Add(new OptionDialog.OptionSearchResultItem(textFromOptionControl + ", " + this.toolTip.GetToolTip(ctrlRoot), odt, ctrlRoot));
			}
			LabeledComboBox labeledComboBox = ctrlRoot as LabeledComboBox;
			if (labeledComboBox != null)
			{
				using (IEnumerator enumerator = labeledComboBox.Items.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						lst.Add(new OptionDialog.OptionSearchResultItem(obj.ToString() + " (" + textFromOptionControl + ")", odt, ctrlRoot));
					}
					return;
				}
			}
			if (!(ctrlRoot is LabeledNumericUpDown))
			{
				TreeView treeView = ctrlRoot as TreeView;
				if (treeView != null)
				{
					using (IEnumerator enumerator = treeView.Nodes.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj2 = enumerator.Current;
							TreeNode tn = (TreeNode)obj2;
							this.traverseControls_TreeViewNode(tn, odt, lst);
						}
						return;
					}
				}
				ListView listView = ctrlRoot as ListView;
				if (listView != null)
				{
					foreach (object obj3 in listView.Columns)
					{
						ColumnHeader columnHeader = (ColumnHeader)obj3;
						if (!string.IsNullOrEmpty(columnHeader.Text))
						{
							lst.Add(new OptionDialog.OptionSearchResultItem(columnHeader.Text, odt, ctrlRoot));
						}
					}
					using (IEnumerator enumerator = listView.Items.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj4 = enumerator.Current;
							ListViewItem lvi = (ListViewItem)obj4;
							this.traverseControls_ListViewItem(lvi, odt, lst);
						}
						return;
					}
				}
				ComboBox comboBox = ctrlRoot as ComboBox;
				if (comboBox != null)
				{
					using (IEnumerator enumerator = comboBox.Items.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj5 = enumerator.Current;
							lst.Add(new OptionDialog.OptionSearchResultItem(obj5.ToString() + " (" + textFromOptionControl + ")", odt, ctrlRoot));
						}
						return;
					}
				}
				PluginView pluginView = ctrlRoot as PluginView;
				if (pluginView != null)
				{
					using (IEnumerator enumerator = pluginView.Controls.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj6 = enumerator.Current;
							PluginViewItem pluginViewItem = obj6 as PluginViewItem;
							if (pluginViewItem != null)
							{
								PluginInformation pluginInfo = pluginViewItem.PluginInfo;
								if (pluginInfo != null)
								{
									string text = string.Concat(new string[]
									{
										pluginInfo.Name,
										", ",
										pluginInfo.Author,
										", ",
										pluginInfo.Version,
										", ",
										pluginInfo.Description
									});
									lst.Add(new OptionDialog.OptionSearchResultItem(text, odt, ctrlRoot));
								}
							}
						}
						return;
					}
				}
				CheckBoxCollection checkBoxCollection = ctrlRoot as CheckBoxCollection;
				if (checkBoxCollection != null)
				{
					string[] array = checkBoxCollection.DataSource as string[];
					if (array != null)
					{
						for (int i = 0; i < array.Length; i++)
						{
							lst.Add(new OptionDialog.OptionSearchResultItem(array[i] + checkBoxCollection.GetToolTipString(i), odt, ctrlRoot)
							{
								Index = i
							});
						}
						return;
					}
				}
				else
				{
					foreach (object obj7 in ctrlRoot.Controls)
					{
						Control ctrlRoot2 = (Control)obj7;
						this.traverseControls(ctrlRoot2, odt, lst);
					}
				}
			}
		}

		void traverseControls_TreeViewNode(TreeNode tn, OptionDialogTab odt, IList<OptionDialog.OptionSearchResultItem> lst)
		{
			lst.Add(new OptionDialog.OptionSearchResultItem(tn.Text, odt, tn.TreeView)
			{
				TreeNode = tn
			});
			foreach (object obj in tn.Nodes)
			{
				TreeNode tn2 = (TreeNode)obj;
				this.traverseControls_TreeViewNode(tn2, odt, lst);
			}
		}

		void traverseControls_ListViewItem(ListViewItem lvi, OptionDialogTab odt, IList<OptionDialog.OptionSearchResultItem> lst)
		{
			string text = string.Empty;
			foreach (object obj in lvi.SubItems)
			{
				ListViewItem.ListViewSubItem listViewSubItem = (ListViewItem.ListViewSubItem)obj;
				text = text + listViewSubItem.Text + ", ";
			}
			lst.Add(new OptionDialog.OptionSearchResultItem(text, odt, lvi.ListView)
			{
				ListViewItem = lvi
			});
		}

		static string GetTextFromOptionControl(Control ctrl)
		{
			LabeledComboBox labeledComboBox = ctrl as LabeledComboBox;
			if (labeledComboBox != null)
			{
				return labeledComboBox.LabelText;
			}
			LabeledNumericUpDown labeledNumericUpDown = ctrl as LabeledNumericUpDown;
			if (labeledNumericUpDown != null)
			{
				return labeledNumericUpDown.LabelText;
			}
			if (ctrl is NumericUpDown)
			{
				return string.Empty;
			}
			if (ctrl is CheckBoxCollection)
			{
				return string.Empty;
			}
			return ctrl.Text;
		}

		static TabControl GetAnscestorTabControl(Control ctrl, out int tabIndex)
		{
			tabIndex = -1;
			TabPage tabPage = (ctrl as TabPage) ?? (ctrl.Parent as TabPage);
			if (tabPage != null)
			{
				TabControl tabControl = tabPage.Parent as TabControl;
				if (tabControl != null)
				{
					tabIndex = tabControl.TabPages.IndexOf(tabPage);
					return tabControl;
				}
				return null;
			}
			else
			{
				if (ctrl.Parent != null)
				{
					return OptionDialog.GetAnscestorTabControl(ctrl.Parent, out tabIndex);
				}
				return null;
			}
		}

		void btnDebug_Click(object sender, EventArgs e)
		{
			MessageBox.Show(this.gbExtraViewLeft.BackColor.ToString());
			if (Control.ModifierKeys != Keys.Control)
			{
				Keys modifierKeys = Control.ModifierKeys;
			}
		}

		Font fntStartUpGroup;

		TreeNode tnGroupsRoot;

		TreeNode tnRoot_UserApps;

		bool fNowLabelEditing;

		bool fSuppressTextChangeEvent_UserApps;

		bool fSuppressTextChangeEvent_Group;

		bool fGroupPageDisplayed;

		bool fChanged_LaguageFile;

		bool fChanged_ReBarBackgroundColorTurnedOff;

		string pathLanguageFile_Old;

		bool fReBarBackgroundColor_Old;

		static MenuItemArguments MIA_GROUPSEP;

		const string TEXT_SEPDISPLAY = "----------- Separator -----------";

		const string TEXT_NEWITEM = "New Item";

		const string IMGKEY_GROUP = "tab_group";

		const string IMGKEY_APPLCTN = "tab_appLauncher";

		const string IMGKEY_QTG = "qtg16";

		const string IMGKEY_PLAY = "play";

		const string IMGKEY_LOCKED = "locked";

		const string LISTVIEWGROUPKEY_SHORTCUTKEYS_TABNAV = "general_TABNAV";

		const string LISTVIEWGROUPKEY_SHORTCUTKEYS_WINBAR = "general_WINBAR";

		const string LISTVIEWGROUPKEY_SHORTCUTKEYS_FOCUS = "general_FOCUS";

		const string LISTVIEWGROUPKEY_SHORTCUTKEYS_MENU = "general_MENU";

		const string LISTVIEWGROUPKEY_SHORTCUTKEYS_VIEW = "general_VIEW";

		const string LISTVIEWGROUPKEY_SHORTCUTKEYS_EXTRVW = "general_EXTRVW";

		const string LISTVIEWGROUPKEY_SHORTCUTKEYS_EDIT = "general_EDIT";

		const string LISTVIEWGROUPKEY_SHORTCUTKEYS_PREV = "general_PREV";

		const string LISTVIEWGROUPKEY_SHORTCUTKEYS_MISCS = "general_MISCS";

		const string LISTVIEWGROUPKEY_PREVIEW_PCT = "prvpct";

		const string LISTVIEWGROUPKEY_PREVIEW_MDA = "prvmda";

		const string LISTVIEWGROUPKEY_PREVIEW_TXT = "prvtxt";

		const string KEYDISPLAYSTR_NA = "";

		string[] keyShortcutGroupNames;

		static bool fInitialized;

		PluginManager pluginManager;

		Action<OptionDialogCallbackInfo> callBack;

		static ImageList imageList;

		ResourceCache<BmpCacheKey, Bitmap> imageCache = new ResourceCache<BmpCacheKey, Bitmap>(new Func<BmpCacheKey, Bitmap>(KeyResourceConverters.ToBitmap), true);

		static ImageStrip imageStrip = new ImageStrip(Graphic.SelectValueByMaxScaling<Bitmap>(Resources_Image.optionImageStrip16, Resources_Image.optionImageStrip24), Graphic.SelectValueByMaxScaling<Size>(new Size(16, 16), new Size(24, 24)), false);

		static ImageStrip imageStripFileOps = new ImageStrip(Graphic.SelectValueByMaxScaling<Bitmap>(Resources_Image.fileOperations16, Resources_Image.fileOperations24), Graphic.SelectValueByMaxScaling<Size>(new Size(16, 16), new Size(24, 24)), false);

		ResourceCache<ImageStripKey, ImageStrip> imageStripCache = new ResourceCache<ImageStripKey, ImageStrip>(new Func<ImageStripKey, ImageStrip>(KeyResourceConverters.ToImageStrip), true);

		bool fTaskButtonSeparated;

		const string OPTIONDIALOG_APPID = "QTTabBar_OptionDialog";

		public static int indexOptionsDialogTab = OptionDialog.loadOptionTabIndex();

		public static bool NoInnerTabIndex;

		public static bool fPluginButtonsInViewRequired;

		int[] InitialActiveTabs = OptionDialog.loadOptonTabIndexInTab();

		QDropTarget dropTargetCommandBar;

		QDropTarget dropTargetNoCapture;

		public static int WindowDpi = DpiManager.DefaultDpi;

		bool fThisWindowIsLocked;

		HookProc hookProc_Mouse;

		IntPtr hHook_Mouse;

		ushort cfNocapture;

		LabeledComboBox[] interactiveEventComboBoxes;

		Button[] interactiveEventButtons;

		int[][] interactiveEventValues;

		int[] defaultEventsValues;

		int previousEventModKeyState;

		bool fNowLoadingDefaultValue_Event;

		ContextMenuStrip contextMenuEventButton;

		Button[] defaultEventButtons;

		Button[] defaultEventRemoveButtons;

		Label[] defaultEventLabels;

		bool fChoosingEventMenuInteractive;

		bool[] viewMiddleClickIncludeSels;

		bool fNowUpdatingEventModKeys;

		const string strCreateNewCommandForEvent = "createnewiteminpool";

		const string strEditCurrentCommand = "editcurrentcmd";

		bool fNowViewColorItemUpdating;

		FolderViewDynamicColor[] tempDynamicColors;

		int[] tempLuminosities;

		IDictionary<ItemIDList, OptionDialog.TreeNodeEx> existencePendingGroupNodes = new Dictionary<ItemIDList, OptionDialog.TreeNodeEx>();

		ContextMenuStripEx contextMenuTokens;

		Dictionary<string, int> dicActivePluginMulti = new Dictionary<string, int>();

		ImageList imageListCommand;

		ListViewGroup lvgBuiltin;

		ListViewGroup lvgPlugin;

		ListViewGroup lvgPool;

		ListViewItem lviCommandDragStart;

		Point pntCommandDragStart;

		Dictionary<int, KeyboardShortcutItem> assignedKeyItemsSubset = new Dictionary<int, KeyboardShortcutItem>();

		List<PluginAssembly> lstPluginAssembliesUserAdded = new List<PluginAssembly>();

		ImageList imageListLVGroup;

		List<OptionDialog.ListViewItemEx> lvisDeprecatedKeyShortcuts = new List<OptionDialog.ListViewItemEx>();

		static int[] DeprecatedKeyShortcuts = new int[]
		{
			26,
			77
		};

		static int[] KeyShortcutGroup_TabAndNavigation = new int[]
		{
			0,
			1,
			2,
			3,
			4,
			5,
			6,
			7,
			82,
			8,
			9,
			10,
			11,
			12,
			13,
			116,
			14,
			15,
			16,
			17,
			18,
			112,
			113,
			160,
			161,
			162,
			163,
			165,
			166,
			167,
			168,
			169,
			170,
			171,
			172,
			173,
			174
		};

		static int[] KeyShortcutGroup_WindowAndToolbar = new int[]
		{
			33,
			34,
			35,
			43,
			78,
			26,
			110,
			111,
			114,
			74,
			75,
			76,
			77,
			101,
			107,
			108,
			109,
			138,
			139
		};

		static int[] KeyShortcutGroup_Focusing = new int[]
		{
			36,
			140,
			141,
			158,
			37,
			100,
			159,
			38,
			39,
			40
		};

		static int[] KeyShortcutGroup_Menu = new int[]
		{
			21,
			22,
			23,
			24,
			25,
			81,
			41,
			115,
			117,
			118
		};

		static int[] KeyShortcutGroup_FolderView = new int[]
		{
			125,
			126,
			127,
			128,
			129,
			130,
			131,
			132,
			103,
			104,
			105,
			106,
			27,
			181,
			28,
			29,
			182,
			30,
			31,
			32,
			46,
			133,
			134,
			135,
			136,
			175,
			176,
			177,
			178,
			179,
			180
		};

		static int[] KeyShortcutGroup_ExtraViews = new int[]
		{
			151,
			152,
			153,
			164,
			154
		};

		static int[] KeyShortcutGroup_FileOps = new int[]
		{
			124,
			99,
			44,
			45,
			47,
			48,
			49,
			50,
			51,
			83,
			52,
			53,
			59,
			60,
			61,
			62,
			63,
			64,
			54,
			55,
			56,
			57,
			58,
			65,
			66,
			67,
			68,
			69,
			70,
			71,
			72,
			73,
			137,
			142,
			143,
			144,
			155,
			145,
			146,
			147,
			156,
			148,
			149,
			150,
			157
		};

		static int[] KeyShortcutGroup_Preview = new int[]
		{
			42,
			84,
			85,
			86,
			87,
			88,
			89,
			90,
			91,
			92,
			93,
			94,
			95,
			96,
			97,
			98,
			119,
			120,
			121,
			122,
			123
		};

		static int[] KeyShortcutGroup_Miscs = new int[]
		{
			19,
			79,
			20,
			102,
			80
		};

		static int[] Index_CanPassThru = new int[]
		{
			37,
			8
		};

		bool fSearchGridViewInitialized;

		List<OptionDialog.OptionSearchResultItem> lstSearchResultSource;

		List<OptionDialog.OptionSearchResultItem> lstSearchResultCurrentSource;

		[DefaultEvent("ColorChanged")]
		sealed class ColorChooseButton : Button, IDpiAwareObject
		{
			public event EventHandler ColorChanged;

			public ColorChooseButton()
			{
				base.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
				base.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
				base.TextImageRelation = TextImageRelation.ImageBeforeText;
			}

			protected override void Dispose(bool disposing)
			{
				if (this.bmp != null)
				{
					base.Image = null;
					this.bmp.Dispose();
					this.bmp = null;
				}
				base.Dispose(disposing);
			}

			protected override void OnClick(EventArgs e)
			{
				using (ColorDialogEx colorDialogEx = new ColorDialogEx(this.Color))
				{
					Color color = this.Color;
					if (DialogResult.OK == colorDialogEx.ShowDialog())
					{
						this.Color = colorDialogEx.Color;
						if (this.ColorChanged != null && color.ToArgb() != this.Color.ToArgb())
						{
							this.ColorChanged(this, EventArgs.Empty);
						}
					}
				}
				base.OnClick(e);
			}

			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public Color Color
			{
				get
				{
					return this.color;
				}
				set
				{
					if (this.color != value)
					{
						this.color = value;
						this.UpdateImage();
					}
				}
			}

			void UpdateImage()
			{
				Bitmap bitmap = this.bmp;
				base.Image = (this.bmp = this.CreateBitmap());
				if (bitmap == null)
				{
					return;
				}
				bitmap.Dispose();
			}

			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public new System.Drawing.ContentAlignment ImageAlign
			{
				get
				{
					return base.ImageAlign;
				}
				set
				{
					base.ImageAlign = value;
				}
			}

			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public new TextImageRelation TextImageRelation
			{
				get
				{
					return base.TextImageRelation;
				}
				set
				{
					base.TextImageRelation = value;
				}
			}

			public int Dpi { get; set; }

			Bitmap CreateBitmap()
			{
				int width = Graphic.GetSmallIconSize(OptionDialog.WindowScaling).Width;
				int num = width;
				Bitmap bitmap = new Bitmap(width, num);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					using (Pen pen = new Pen(this.ForeColor))
					{
						using (SolidBrush solidBrush = new SolidBrush(this.Color))
						{
							graphics.FillRectangle(solidBrush, new Rectangle(0, 0, width, num));
							graphics.DrawRectangle(pen, new Rectangle(0, 0, width - 1, num - 1));
						}
					}
				}
				return bitmap;
			}

			public void NotifyDpiChanged(int oldDpi, int newDpi)
			{
				this.UpdateImage();
			}

			Color color;

			Bitmap bmp;
		}

		sealed class CollapsibleListView : ListView
		{
			public CollapsibleListView()
			{
				this.DoubleBuffered = true;
			}

			protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
			{
				if (QEnvironment.InNightMode)
				{
					using (SolidBrush solidBrush = new SolidBrush(ShellColors.Light))
					{
						e.Graphics.FillRectangle(solidBrush, e.Bounds);
						TextRenderer.DrawText(e.Graphics, e.Header.Text, this.Font, e.Bounds, ShellColors.Text, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
						return;
					}
				}
				e.DrawDefault = true;
			}

			protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e)
			{
				using (SolidBrush solidBrush = new SolidBrush(e.Item.BackColor))
				{
					if (this.BoxSelection)
					{
						e.Graphics.FillRectangle(solidBrush, e.Bounds);
						if (!e.Item.Selected)
						{
							goto IL_F4;
						}
						using (Pen pen = new Pen(Graphic.InvertColor(e.Item.BackColor)))
						{
							pen.DashStyle = DashStyle.Dash;
							e.Graphics.DrawRectangle(pen, new Rectangle(e.Item.Bounds.X + 21, e.Item.Bounds.Y, e.Item.Bounds.Width - 1 - 21, e.Item.Bounds.Height - 1));
							goto IL_100;
						}
					}
					e.Graphics.FillRectangle(e.Item.Selected ? SystemBrushes.Highlight : solidBrush, e.Bounds);
					IL_F4:;
				}
				IL_100:
				Color color = this.BoxSelection ? e.Item.ForeColor : (e.Item.Selected ? SystemColors.HighlightText : (base.CheckBoxes ? (e.Item.Checked ? (QEnvironment.InNightMode ? ShellColors.Text : SystemColors.WindowText) : (QEnvironment.InNightMode ? ShellColors.Disabled : SystemColors.GrayText)) : e.Item.ForeColor));
				if (e.ColumnIndex != 0)
				{
					if (e.ColumnIndex == 1)
					{
						int textAlign = (int)base.Columns[e.ColumnIndex].TextAlign;
						TextFormatFlags textFormatFlags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
						if (textAlign == 2)
						{
							textFormatFlags |= TextFormatFlags.HorizontalCenter;
						}
						TextRenderer.DrawText(e.Graphics, e.SubItem.Text, this.Font, e.Bounds, color, textFormatFlags);
					}
					return;
				}
				Rectangle bounds = e.Bounds;
				if (base.CheckBoxes)
				{
					int checkBoxSize = Graphic.GetCheckBoxSize(OptionDialog.WindowScaling);
					int num = Math.Max((e.Bounds.Height - checkBoxSize) / 2, 0);
					int num2 = checkBoxSize + Graphic.ScaleBy(OptionDialog.WindowScaling, 9);
					TextFormatFlags flags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
					Point glyphLocation = new Point(e.Bounds.X + Graphic.ScaleBy(OptionDialog.WindowScaling, 4), e.Bounds.Y + num);
					Rectangle textBounds = new Rectangle(e.Bounds.X + num2, e.Bounds.Y, e.Bounds.Width - num2, e.Bounds.Height);
					CheckBoxState state;
					if (e.Item.Checked)
					{
						if (!base.Enabled)
						{
							state = CheckBoxState.CheckedDisabled;
						}
						else if (e.ItemState.HasFlag(ListViewItemStates.Hot))
						{
							state = CheckBoxState.CheckedHot;
						}
						else
						{
							state = CheckBoxState.CheckedNormal;
						}
					}
					else if (!base.Enabled)
					{
						state = CheckBoxState.UncheckedDisabled;
					}
					else if (e.ItemState.HasFlag(ListViewItemStates.Hot))
					{
						state = CheckBoxState.UncheckedHot;
					}
					else
					{
						state = CheckBoxState.UncheckedNormal;
					}
					CheckBoxDrawingHelper.Draw(e.Graphics, glyphLocation, textBounds, e.Item.Text, this.Font, flags, color, false, state);
					return;
				}
				if (this.BoxSelection)
				{
					if (e.Item.Selected)
					{
						using (SolidBrush solidBrush2 = new SolidBrush(Graphic.InvertColor(e.Item.BackColor)))
						{
							int num3 = 5;
							int num4 = 4;
							e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
							e.Graphics.FillPolygon(solidBrush2, new Point[]
							{
								new Point(bounds.X + num3 + 1, bounds.Y + num4),
								new Point(bounds.X + num3 + 1, bounds.Bottom - num4),
								new Point(bounds.X + 21 - num3, bounds.Y + bounds.Height / 2)
							});
						}
					}
					bounds.X += 21;
					bounds.Width -= 21;
				}
				TextRenderer.DrawText(e.Graphics, e.Item.Text, this.Font, bounds, color, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
			}

			protected override bool CanEnableIme
			{
				get
				{
					return false;
				}
			}

			protected override void Dispose(bool disposing)
			{
				if (this.headerWindowSubclass != null)
				{
					this.headerWindowSubclass.ReleaseHandle();
					this.headerWindowSubclass = null;
				}
				base.Dispose(disposing);
			}

			protected override void OnHandleCreated(EventArgs e)
			{
				base.OnHandleCreated(e);
				if (this.headerWindowSubclass == null)
				{
					IntPtr intPtr = PInvoke.SendMessage(base.Handle, 4127, 0, 0);
					if (intPtr != IntPtr.Zero)
					{
						this.headerWindowSubclass = new WindowSubclass(intPtr, new WindowSubclass.SubclassingProcedure(this.headerSubclassProc));
					}
				}
			}

			protected override void WndProc(ref Message m)
			{
				int msg = m.Msg;
				if (msg != 262)
				{
					if (msg == 514)
					{
						base.DefWndProc(ref m);
					}
					base.WndProc(ref m);
					return;
				}
				m.Result = IntPtr.Zero;
			}

			bool headerSubclassProc(ref Message msg)
			{
				if (msg.Msg == 15 && QEnvironment.InNightMode)
				{
					int lastColumnFarPos = NativeCommonControl.GetLastColumnFarPos(msg.HWnd);
					if (lastColumnFarPos != -1)
					{
						Rectangle windowRect = PInvoke.GetWindowRect(msg.HWnd);
						Rectangle rect = new Rectangle(lastColumnFarPos, 0, windowRect.Width - lastColumnFarPos, windowRect.Height);
						if (rect.Width > 0)
						{
							this.headerWindowSubclass.DefaultWindowProcedure(ref msg);
							IntPtr dc = PInvoke.GetDC(msg.HWnd);
							try
							{
								using (Graphics graphics = Graphics.FromHdc(dc))
								{
									using (SolidBrush solidBrush = new SolidBrush(ShellColors.Light))
									{
										graphics.FillRectangle(solidBrush, rect);
									}
								}
							}
							finally
							{
								PInvoke.ReleaseDC(msg.HWnd, dc);
							}
							return true;
						}
					}
				}
				return false;
			}

			public OptionDialog.CollapsibleListView.CollapsibleListViewGroup InsertGroup(string key, string headerText, bool fCollapsible, string imageKey, bool fCollapsed = false)
			{
				OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup = new OptionDialog.CollapsibleListView.CollapsibleListViewGroup(key, headerText, fCollapsible, imageKey);
				base.Groups.Add(collapsibleListViewGroup.ListViewGroup);
				this.UpdateGroupEx(collapsibleListViewGroup, OptionDialog.CollapsibleListView.UpdateGroupFlags.All, fCollapsible, fCollapsed);
				this.lstGroups.Add(collapsibleListViewGroup);
				return collapsibleListViewGroup;
			}

			public void CollapseAll()
			{
				foreach (OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup in this.lstGroups)
				{
					collapsibleListViewGroup.Collapsed = true;
				}
			}

			public void Expand(ListViewGroup g)
			{
				foreach (OptionDialog.CollapsibleListView.CollapsibleListViewGroup collapsibleListViewGroup in this.lstGroups)
				{
					if (collapsibleListViewGroup.ListViewGroup == g)
					{
						collapsibleListViewGroup.Collapsed = false;
						break;
					}
				}
			}

			unsafe void UpdateGroupEx(OptionDialog.CollapsibleListView.CollapsibleListViewGroup clg, OptionDialog.CollapsibleListView.UpdateGroupFlags flags, bool fCollapsible, bool fCollapsed)
			{
				if (flags != (OptionDialog.CollapsibleListView.UpdateGroupFlags)0)
				{
					LVGROUP* ptr = stackalloc LVGROUP[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(LVGROUP))];
					ptr->cbSize = sizeof(LVGROUP);
					ptr->mask = 0;
					ptr->stateMask = 0;
					ptr->state = 0;
					if (flags.HasFlag(OptionDialog.CollapsibleListView.UpdateGroupFlags.Collapsible))
					{
						ptr->mask |= 4;
						ptr->stateMask |= 8;
						ptr->state |= (fCollapsible ? 8 : 0);
					}
					if (flags.HasFlag(OptionDialog.CollapsibleListView.UpdateGroupFlags.Collapsed) && clg.Collapsible)
					{
						ptr->mask |= 4;
						ptr->stateMask |= 1;
						ptr->state |= (fCollapsed ? 1 : 0);
					}
					if (flags.HasFlag(OptionDialog.CollapsibleListView.UpdateGroupFlags.ImageIndex) && !string.IsNullOrEmpty(clg.ImageKey) && this.imageListGroup != null)
					{
						ptr->mask |= 4096;
						ptr->iTitleImage = this.imageListGroup.Images.IndexOfKey(clg.ImageKey);
					}
					PInvoke.SendMessage(base.Handle, 4243, clg.ID, (void*)ptr);
				}
			}

			unsafe bool isGroupCollapsed(OptionDialog.CollapsibleListView.CollapsibleListViewGroup clg)
			{
				LVGROUP* ptr = stackalloc LVGROUP[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(LVGROUP))];
				ptr->cbSize = sizeof(LVGROUP);
				ptr->mask = 4;
				ptr->stateMask = 1;
				PInvoke.SendMessage(base.Handle, 4245, clg.ID, (void*)ptr);
				return (ptr->state & 1) != 0;
			}

			public void SetGroupImageList(ImageList imageList, bool fCreateHandle)
			{
				if (this.imageListGroup != imageList)
				{
					if (this.imageListGroup != null)
					{
						this.imageListGroup.RecreateHandle -= this.imageListGroup_RecreateHandle;
						this.imageListGroup.Disposed -= this.imageListGroup_Disposed;
					}
					this.imageListGroup = imageList;
					if (this.imageListGroup != null)
					{
						this.imageListGroup.RecreateHandle += this.imageListGroup_RecreateHandle;
						this.imageListGroup.Disposed += this.imageListGroup_Disposed;
					}
					if (fCreateHandle && !base.IsHandleCreated)
					{
						base.CreateHandle();
					}
					if (base.IsHandleCreated)
					{
						PInvoke.SendMessage(base.Handle, 4099, (IntPtr)3, (this.imageListGroup == null) ? IntPtr.Zero : this.imageListGroup.Handle);
					}
				}
			}

			public IList<OptionDialog.CollapsibleListView.CollapsibleListViewGroup> CollapsibleGroups
			{
				get
				{
					return this.lstGroups;
				}
			}

			void imageListGroup_Disposed(object sender, EventArgs e)
			{
				this.SetGroupImageList(null, false);
			}

			void imageListGroup_RecreateHandle(object sender, EventArgs e)
			{
				if (base.IsHandleCreated)
				{
					PInvoke.SendMessage(base.Handle, 4099, (IntPtr)3, (this.imageListGroup == null) ? IntPtr.Zero : this.imageListGroup.Handle);
				}
			}

			[DefaultValue(false)]
			public bool BoxSelection { get; set; }

			ImageList imageListGroup;

			List<OptionDialog.CollapsibleListView.CollapsibleListViewGroup> lstGroups = new List<OptionDialog.CollapsibleListView.CollapsibleListViewGroup>();

			WindowSubclass headerWindowSubclass;

			public sealed class CollapsibleListViewGroup
			{
				public CollapsibleListViewGroup(string key, string headerText, bool fCollapsible, string imageKey)
				{
					this.lvg = new ListViewGroup(key, headerText);
					this.Collapsible = fCollapsible;
					this.strImageKey = imageKey;
				}

				public ListViewGroup ListViewGroup
				{
					get
					{
						return this.lvg;
					}
				}

				public int ID
				{
					get
					{
						if (this.id == -1)
						{
							this.id = ReflectionUtil.ListViewGroupID(this.lvg);
						}
						return this.id;
					}
				}

				public string ImageKey
				{
					get
					{
						return this.strImageKey;
					}
					set
					{
						if (value == null)
						{
							this.strImageKey = string.Empty;
							return;
						}
						this.strImageKey = value;
					}
				}

				public bool Collapsible { get; set; }

				public bool Collapsed
				{
					get
					{
						OptionDialog.CollapsibleListView collapsibleListView = this.lvg.ListView as OptionDialog.CollapsibleListView;
						return collapsibleListView != null && collapsibleListView.isGroupCollapsed(this);
					}
					set
					{
						OptionDialog.CollapsibleListView collapsibleListView = this.lvg.ListView as OptionDialog.CollapsibleListView;
						if (collapsibleListView != null)
						{
							collapsibleListView.UpdateGroupEx(this, OptionDialog.CollapsibleListView.UpdateGroupFlags.Collapsed, false, value);
						}
					}
				}

				ListViewGroup lvg;

				string strImageKey;

				int id = -1;
			}

			[Flags]
			enum UpdateGroupFlags
			{
				Collapsible = 1,
				Collapsed = 2,
				ImageIndex = 4,
				All = 7
			}
		}

		sealed class StripeTableLayoutPanel : TableLayoutPanel
		{
			public StripeTableLayoutPanel()
			{
				this.StripeColor = Color.FromArgb(246, 250, 255);
			}

			[DefaultValue(typeof(Color), "246, 250, 255")]
			public Color StripeColor { get; set; }

			protected override void OnCellPaint(TableLayoutCellPaintEventArgs e)
			{
				base.OnCellPaint(e);
				if (e.Row % 2 == 0 && base.GetControlFromPosition(e.Column, e.Row) != null)
				{
					using (SolidBrush solidBrush = new SolidBrush(this.StripeColor))
					{
						e.Graphics.FillRectangle(solidBrush, e.CellBounds);
					}
				}
			}
		}

		sealed class ListViewItemEx : ListViewItem
		{
			public ListViewItemEx(string[] items) : base(items)
			{
			}

			public int KeyShortcut { get; set; }
		}

		sealed class TreeNodeEx : TreeNode, IItemWithImage
		{
			public TreeNodeEx()
			{
				this.InitialiImageIndex = (this.LockedImageIndex = -1);
			}

			public TreeNodeEx(string text) : base(text)
			{
				this.InitialiImageIndex = (this.LockedImageIndex = -1);
			}

			public void SetImageReservationKey(string path, string ext)
			{
				this.irk = ImageReservationKey.Reserve(this, path, ext);
				this.irk.TreeNode = this;
				base.ImageKey = (base.SelectedImageKey = this.irk.ImageKey);
			}

			public void SetChecked(bool fCheckedInitially)
			{
				this.fLocked = fCheckedInitially;
				base.Checked = fCheckedInitially;
			}

			public void NotifyPaint()
			{
				if (!this.fImageLoaded)
				{
					this.fImageLoaded = true;
					if (this.irk == null || this.irk.ImageKey == "folder")
					{
						if (string.IsNullOrEmpty(base.ImageKey))
						{
							int num = base.TreeView.ImageList.Images.IndexOfKey("folder");
							if (num != -1)
							{
								base.ImageIndex = (base.SelectedImageIndex = (this.InitialiImageIndex = num));
							}
						}
					}
					else
					{
						this.irk.Control = base.TreeView;
						this.irk.ImageList = base.TreeView.ImageList;
						if (!ImageReservationKey.LoadReservedImage(this.irk))
						{
							int num2 = base.TreeView.ImageList.Images.IndexOfKey(this.irk.ImageKey);
							if (num2 != -1)
							{
								base.ImageIndex = (base.SelectedImageIndex = (this.InitialiImageIndex = num2));
							}
						}
					}
				}
				if (base.Checked && !this.fLockedImageCreated)
				{
					this.fLockedImageCreated = true;
					if (base.TreeView.ImageList != null && this.irk != null && base.TreeView.ImageList.Images.ContainsKey(this.irk.ImageKey))
					{
						Image image = base.TreeView.ImageList.Images[this.irk.ImageKey];
						if (image != null)
						{
							Bitmap image2 = new Bitmap(16, 16);
							using (Graphics graphics = Graphics.FromImage(image2))
							{
								graphics.DrawImage(image, new Rectangle(0, 0, 16, 16));
								graphics.DrawImage(Resources_Image.tabLocked, new Rectangle(7, 5, 9, 11));
							}
							string key = this.irk.ImageKey + DateTime.Now.Ticks.ToString("X");
							base.TreeView.ImageList.Images.Add(key, image2);
							int lockedImageIndex = base.TreeView.ImageList.Images.IndexOfKey(key);
							base.ImageIndex = (base.SelectedImageIndex = (this.LockedImageIndex = lockedImageIndex));
						}
					}
				}
			}

			public int InitialiImageIndex { get; set; }

			public int LockedImageIndex { get; set; }

			public bool Locked
			{
				get
				{
					return this.fLocked;
				}
				set
				{
					if (this.fLocked ^ value)
					{
						if (value)
						{
							base.ImageIndex = (base.SelectedImageIndex = this.LockedImageIndex);
						}
						else if (this.InitialiImageIndex == -1 && this.irk != null && this.irk.ImageKey == "folder")
						{
							base.ImageIndex = (base.SelectedImageIndex = (this.InitialiImageIndex = base.TreeView.ImageList.Images.IndexOfKey("folder")));
						}
						else
						{
							base.ImageIndex = (base.SelectedImageIndex = this.InitialiImageIndex);
						}
					}
					this.fLocked = value;
				}
			}

			public int GroupColor
			{
				get
				{
					return this.groupColor;
				}
				set
				{
					this.groupColor = value;
				}
			}

			public byte[] IDL
			{
				get
				{
					return this.idl;
				}
				set
				{
					this.idl = value;
				}
			}

			ImageReservationKey irk;

			bool fImageLoaded;

			bool fLockedImageCreated;

			bool fLocked;

			byte[] idl;

			int groupColor = -1;
		}

		sealed class TreeNodeFolder : TreeNode
		{
			public TreeNodeFolder(string s) : base(s)
			{
			}
		}

		sealed class OptionSearchResultItem : ComparableObject<OptionDialog.OptionSearchResultItem>
		{
			public OptionSearchResultItem(string text, OptionDialogTab odt, Control ctrl)
			{
				this.Tab = odt;
				this.Text = text.Trim(new char[]
				{
					' ',
					','
				});
				this.Control = ctrl;
				int innerTabPageIndex;
				OptionDialog.GetAnscestorTabControl(ctrl, out innerTabPageIndex);
				this.InnerTabPageIndex = innerTabPageIndex;
			}

			public OptionDialogTab Tab { get; set; }

			public string Text { get; set; }

			public Control Control { get; set; }

			public string Genre
			{
				get
				{
					return OptionDialog.OptionSearchResultItem.genreDisplayText[(int)this.Tab];
				}
			}

			public string HitText
			{
				get
				{
					return this.Text + ", " + this.Genre;
				}
			}

			public int InnerTabPageIndex { get; set; }

			public ListViewItem ListViewItem { get; set; }

			public TreeNode TreeNode { get; set; }

			public int Index { get; set; }

			protected override int CompareCore(OptionDialog.OptionSearchResultItem other, int currentSort, int ascending)
			{
				if (currentSort != 1)
				{
					return this.Genre.CompareTo(other.Genre) * ascending;
				}
				return this.Text.CompareTo(other.Text) * ascending;
			}

			static string[] genreDisplayText = StringResources.Option.OptionGenre;
		}
	}
}
