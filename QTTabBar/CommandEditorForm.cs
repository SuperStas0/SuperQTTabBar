using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	partial class CommandEditorForm : Form
	{
		public CommandEditorForm(CommandButtonInfo cbi, CommandEditorForm parentForm = null, bool fCreateNew = false, Func<BuiltinCommandID, bool> isForbiddenBuiltinDuplication = null, Func<Keys, CommandButtonInfo, Dictionary<int, KeyboardShortcutItem>, List<KeyboardShortcutItem>, bool> overWriteKeyShortcutHandler = null, Dictionary<int, KeyboardShortcutItem> keyItemsSubset = null, bool fStandAlone = true)
		{
			this.originalInfo = cbi;
			this.parentForm = parentForm;
			this.fCreateNew = fCreateNew;
			this.fRoot = (parentForm == null);
			this.fStandAlone = fStandAlone;
			this.temporaryInfo = cbi.Clone(this.fRoot, true, true);
			if (fCreateNew)
			{
				this.temporaryInfo.TargetView = TargetView.None;
			}
			this.forbiddenBuiltinDuplicationCheckHandler = isForbiddenBuiltinDuplication;
			if (overWriteKeyShortcutHandler == null)
			{
				this.overwriteKeyShortcutHandler = new Func<Keys, CommandButtonInfo, Dictionary<int, KeyboardShortcutItem>, List<KeyboardShortcutItem>, bool>(this.OverwriteKeyShortcutHandlerForStandAlone);
			}
			else
			{
				this.overwriteKeyShortcutHandler = overWriteKeyShortcutHandler;
			}
			if (keyItemsSubset == null)
			{
				this.keyItemsSubsetClone = CommandEditorForm.CreateKeyShortcutsUniversalSet();
			}
			else if (this.fRoot)
			{
				this.keyItemsSubsetOriginal = keyItemsSubset;
				this.keyItemsSubsetClone = new Dictionary<int, KeyboardShortcutItem>(keyItemsSubset);
			}
			else
			{
				this.keyItemsSubsetClone = keyItemsSubset;
			}
			this.InitializeComponent();
			this.lbSubItems.ItemHeight = Graphic.ScaleByMax(this.lbSubItems.ItemHeight);
			this.lbSubItems.Height = this.tabPageSubItems.Height - 80;
			this.lbGroups.Height = this.cmbGroupAction.Top - this.lbGroups.Top - 6;
			this.lnFileTimeout.Value = Config.ResolverLongTimeout;
			this.Localize();
			this.SetImages();
			this.ScriptingArgumentTextBoxes = new TextBox[]
			{
				this.tbArg1,
				this.tbArg2,
				this.tbArg3,
				this.tbArg4,
				this.tbArg5,
				this.tbArg6,
				this.tbArg7,
				this.tbArg8
			};
			this.ScriptingArgumentButtons = new Button[]
			{
				this.btnTokenForArg1,
				this.btnTokenForArg2,
				this.btnTokenForArg3,
				this.btnTokenForArg4,
				this.btnTokenForArg5,
				this.btnTokenForArg6,
				this.btnTokenForArg7,
				this.btnTokenForArg8
			};
			if (this.fRoot)
			{
				WindowUtil.GetFormStartBounds(this, "CommandEditorBounds", false);
				return;
			}
			base.StartPosition = FormStartPosition.Manual;
			base.Bounds = new Rectangle(new Point(parentForm.Left + 32, parentForm.Top + 32), parentForm.Size);
		}

		protected override bool ProcessDialogChar(char charCode)
		{
			return this.tbKeyshortcut.Focused || base.ProcessDialogChar(charCode);
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (this.tbKeyshortcut.Focused)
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
			else if (this.lbSubItems.Focused && keyData == Keys.Return)
			{
				if (this.btnEditSubItem.Enabled)
				{
					this.btnEditSubItem.PerformClick();
				}
				return true;
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		protected override bool ProcessDialogKey(Keys keyData)
		{
			return (keyData != Keys.Escape || base.ActiveControl != this.tbKeyshortcut) && base.ProcessDialogKey(keyData);
		}

		void Localize()
		{
			this.Text = (this.fCreateNew ? StringResources.CommandBar.Editor[1] : StringResources.CommandBar.Editor[0]);
			this.tabPageMain.Text = StringResources.CommandBar.Editor[2];
			this.tabPageSubItems.Text = StringResources.CommandBar.Editor[3];
			this.lblType.Text = StringResources.CommandBar.Editor[4];
			this.lblSubType.Text = ((!this.HasParent) ? StringResources.CommandBar.Editor[5] : StringResources.CommandBar.Editor[41]);
			this.lblIconPath.Text = StringResources.CommandBar.Editor[6];
			this.chbKeyShortcut.Text = StringResources.CommandBar.Editor[7];
			this.chbLabelEnabled.Text = StringResources.CommandBar.Editor[8];
			this.chbImageEnabled.Text = StringResources.CommandBar.Editor[9];
			this.gbOptions.Text = StringResources.CommandBar.Editor[10];
			this.lblBuilinCommand.Text = StringResources.CommandBar.Editor[11];
			this.lblScriptingCommand.Text = StringResources.CommandBar.Editor[12];
			this.lblSCArgs.Text = StringResources.CommandBar.Editor[13];
			this.tabPage1.Text = StringResources.CommandBar.Editor[14];
			this.tabPage2.Text = StringResources.CommandBar.Editor[15];
			this.lblPath.Text = StringResources.CommandBar.Editor[16];
			this.lblFileArgs.Text = StringResources.CommandBar.Editor[17];
			this.lblWorkDir.Text = StringResources.CommandBar.Editor[18];
			this.lblFileVerb.Text = StringResources.CommandBar.Editor[19];
			this.lblFileAction.Text = StringResources.CommandBar.Editor[20];
			this.lnFileTimeout.LabelText = StringResources.CommandBar.Editor[21];
			this.chbFileSkipResolution.Text = StringResources.CommandBar.Editor[22];
			this.chbFileAllowDrop.Text = StringResources.CommandBar.Editor[23];
			this.chbFileExpand.Text = StringResources.CommandBar.Editor[24];
			this.lblGropName.Text = StringResources.CommandBar.Editor[25];
			this.lblGroupAction.Text = StringResources.CommandBar.Editor[26];
			this.chbGroupExpand.Text = StringResources.CommandBar.Editor[27];
			this.chbFixation.Text = StringResources.CommandBar.Editor[29];
			this.lblTargetView.Text = StringResources.CommandBar.Editor[30];
			ComboBox.ObjectCollection items = this.cmbTargetView.Items;
			object[] items2 = new string[]
			{
				StringResources.CommandBar.Editor[31],
				StringResources.CommandBar.Editor[32],
				StringResources.CommandBar.Editor[33],
				StringResources.CommandBar.Editor[34]
			};
			items.AddRange(items2);
			ComboBox.ObjectCollection items3 = this.lcFileWindowSize.Items;
			items2 = new string[]
			{
				StringResources.CommandBar.WindowSize[0],
				StringResources.CommandBar.WindowSize[1],
				StringResources.CommandBar.WindowSize[2],
				StringResources.CommandBar.WindowSize[3]
			};
			items3.AddRange(items2);
			this.lcFileWindowSize.LabelText = StringResources.CommandBar.Editor[36];
			this.tabPage3.Text = StringResources.CommandBar.Editor[37];
			this.lblScript.Text = StringResources.CommandBar.Editor[38];
			this.chbScriptWaitReturn.Text = StringResources.CommandBar.Editor[39];
			this.lnScriptTimeout.LabelText = StringResources.CommandBar.Editor[40];
			this.btnEditSubItem.Text = StringResources.Dialogs.Buttons[16];
			this.btnCopySubItem.Text = StringResources.Dialogs.Buttons[17];
			this.btnOK.Text = StringResources.Dialogs.Buttons[0];
			this.btnCancel.Text = StringResources.Dialogs.Buttons[1];
			this.toolTip1.SetToolTip(this.llScriptingComnmnads, Resources_String.SiteURL_commands);
			this.Font = Graphic.CreateDefaultFont();
			this.fntBold = Graphic.CreateDefaultFont(this.Font.SizeInPoints, FontStyle.Bold);
			this.lblScriptingCommand.Font = this.fntBold;
			this.lblPath.Font = this.fntBold;
			this.lblGropName.Font = this.fntBold;
			this.lblBuilinCommand.Font = this.fntBold;
		}

		void SetImages()
		{
			ImageStrip imageStrip = Graphic.ImageStripCache[Graphic.SelectValueByMaxScaling<ImageStripKey>(ImageStripKey.FileOperations16, ImageStripKey.FileOperations24)];
			this.btnDeleteSubItem.Image = imageStrip[4];
			this.btnRemoveGroup.Image = imageStrip[4];
			this.btnCreateSubItem.Image = imageStrip[7];
			this.btnAddGroup.Image = imageStrip[7];
			this.btnChooseImage.Image = imageStrip[6];
			ImageStrip imageStrip2 = Graphic.ImageStripCache[Graphic.SelectValueByMaxScaling<ImageStripKey>(ImageStripKey.Arrow96, ImageStripKey.Arrow120, ImageStripKey.Arrow144)];
			this.btnDownSubItem.Image = imageStrip2[1];
			this.btnUpSubItem.Image = imageStrip2[3];
		}

		void Initialize()
		{
			this.fSuppressFilePathTextChanged = true;
			this.fSuppressIconResourceTextChanged = true;
			base.SuspendLayout();
			this.chbLabelEnabled.Checked = this.temporaryInfo.TextLabelEnabled;
			this.tbDisplayText.Text = (this.InitialDisplayText ?? this.temporaryInfo.DisplayText);
			this.tbIconPath.Text = this.temporaryInfo.IconResource;
			this.chbImageEnabled.Checked = !this.temporaryInfo.ImageDisabled;
			this.chbFixation.Checked = (this.temporaryInfo.Fixation != 0);
			this.cmbTargetView.SetSelectedIndexSafe((int)(this.temporaryInfo.TargetView + 1));
			this.lcFileWindowSize.SetSelectedIndexSafe(this.temporaryInfo.WindowSize);
			this.chbGroupExpand.Checked = true;
			this.chbFileExpand.Checked = true;
			if (this.temporaryInfo.KeyChanged)
			{
				this.chbKeyShortcut.Checked = KeyShortcuts.Enabled(this.temporaryInfo.TemporaryKeyboardShortcut);
				this.tbKeyshortcut.Text = KeyShortcuts.ToString((Keys)(this.temporaryInfo.TemporaryKeyboardShortcut & -3145729));
			}
			else
			{
				this.chbKeyShortcut.Checked = (this.temporaryInfo.KeyboardShortcut == 0 || KeyShortcuts.Enabled(this.temporaryInfo.KeyboardShortcut));
				this.tbKeyshortcut.Text = KeyShortcuts.ToString((Keys)(this.temporaryInfo.KeyboardShortcut & -3145729));
			}
			if (this.temporaryInfo.Type == CommandType.PlugIn)
			{
				this.cmbType.Items.Add(StringResources.CommandBar.Type[4]);
				this.cmbType.SetSelectedIndexSafe(0);
				this.cmbType.Enabled = false;
				this.cmbSubType.Enabled = false;
				this.cmbTargetView.Enabled = false;
				this.tabControl.TabPages.Remove(this.tabPageSubItems);
				this.ActivateTypePanel(CommandType.PlugIn);
			}
			else
			{
				ComboBox.ObjectCollection items = this.cmbType.Items;
				object[] items2 = StringResources.CommandBar.Type.Take(4).ToArray<string>();
				items.AddRange(items2);
				this.cmbType.SetSelectedIndexSafe(CommandEditorForm.TypeToIndex(this.temporaryInfo.Type));
				if (!this.HasParent)
				{
					ComboBox.ObjectCollection items3 = this.cmbSubType.Items;
					items2 = StringResources.CommandBar.SubType;
					items3.AddRange(items2);
					this.cmbSubType.SetSelectedIndexSafe((int)this.temporaryInfo.SubType);
				}
				else
				{
					ComboBox.ObjectCollection items4 = this.cmbSubType.Items;
					items2 = new string[]
					{
						StringResources.CommandBar.Editor[42],
						StringResources.CommandBar.Editor[43]
					};
					items4.AddRange(items2);
					this.cmbSubType.SetSelectedIndexSafe((int)((this.fCreateNew && !this.fRoot) ? CommandSubType.DropDown : this.temporaryInfo.SubType));
				}
				this.cmbSubType.Enabled = (this.temporaryInfo.Type > CommandType.BuiltIn);
				ComboBox.ObjectCollection items5 = this.cmbFileAction.Items;
				items2 = StringResources.CommandBar.FileAction;
				items5.AddRange(items2);
				this.cmbFileAction.SetSelectedIndexSafe(0);
				this.cmbFileAction.UpdateDropDownWidth();
				ComboBox.ObjectCollection items6 = this.cmbGroupAction.Items;
				items2 = StringResources.CommandBar.GroupAction;
				items6.AddRange(items2);
				this.cmbGroupAction.SetSelectedIndexSafe(0);
				if (this.temporaryInfo.SubItems != null)
				{
					foreach (CommandButtonInfo cbi in this.temporaryInfo.SubItems)
					{
						this.lbSubItems.Items.Add(CommandEditorForm.TupleInfoBitmap.Create(cbi, null));
					}
				}
				ComboBox.ObjectCollection items7 = this.cmbBuiltInCommandID.Items;
				items2 = StringResources.ButtonBar.Buttons;
				items7.AddRange(items2);
				if (this.temporaryInfo.Type == CommandType.BuiltIn)
				{
					this.cmbBuiltInCommandID.SetSelectedIndexSafe(this.temporaryInfo.CommandID);
				}
				foreach (ScriptingCommand scriptingCommand in CommandEditorForm.ScriptingCommandSubSet)
				{
					this.cmbScriptingCommand.Items.Add(scriptingCommand);
				}
				if (this.temporaryInfo.Type == CommandType.ScriptingCommand)
				{
					ScriptingCommand value = (ScriptingCommand)(EnumValidator.IsValid<ScriptingCommand>(this.temporaryInfo.CommandID) ? this.temporaryInfo.CommandID : 0);
					this.cmbScriptingCommand.SetSelectedIndexSafe(Array.IndexOf<ScriptingCommand>(CommandEditorForm.ScriptingCommandSubSet, value));
					if (this.temporaryInfo.Arguments != null)
					{
						for (int j = 0; j < this.ScriptingArgumentTextBoxes.Length; j++)
						{
							if (this.temporaryInfo.Arguments.Length > j)
							{
								this.ScriptingArgumentTextBoxes[j].Text = this.temporaryInfo.Arguments[j];
							}
						}
					}
				}
				this.cmbGroupName.Items.Add(StringResources.CommandBar.Editor[35]);
				this.cmbGroupName.Disableds = new object[]
				{
					StringResources.CommandBar.Editor[35]
				};
				foreach (GroupItemInfo groupItemInfo in GroupManager.Items)
				{
					if (groupItemInfo.Items.Count > 0)
					{
						this.cmbGroupName.Items.Add(groupItemInfo.Name);
					}
				}
				this.cmbGroupName.SelectedIndex = 0;
				this.cmbGroupName.UpdateDropDownWidth();
				if (this.temporaryInfo.Type == CommandType.Group)
				{
					if (this.temporaryInfo.GroupNames != null)
					{
						foreach (string item in this.temporaryInfo.GroupNames)
						{
							this.lbGroups.Items.Add(item);
						}
						GroupItemInfo firstGroupItem = this.temporaryInfo.FirstGroupItem;
						if (firstGroupItem != null)
						{
							this.lbGroups.SelectedItem = firstGroupItem.Name;
						}
					}
					this.cmbGroupAction.SetSelectedIndexSafe((int)this.temporaryInfo.GroupAction);
					this.chbGroupExpand.Checked = this.temporaryInfo.ExpandTypeDependentMembers;
				}
				if (this.temporaryInfo.Type == CommandType.File)
				{
					this.tbFilePath.Text = this.temporaryInfo.Path;
					this.tbFilePath.Tag = this.temporaryInfo.IDL;
					this.tbFileVerb.Text = this.temporaryInfo.Verb;
					if (this.temporaryInfo.Arguments != null)
					{
						if (this.temporaryInfo.Arguments.Length != 0)
						{
							this.tbFileArgs.Text = this.temporaryInfo.Arguments[0];
						}
						if (this.temporaryInfo.Arguments.Length > 1)
						{
							this.tbFileWorkDir.Text = this.temporaryInfo.Arguments[1];
						}
					}
					if (PathString.IsDrive(this.temporaryInfo.Path))
					{
						using (ShellItem shellItem = new ShellItem(this.temporaryInfo.IDL, true))
						{
							if (shellItem.IsRemovable && DriveMonitor.IsReady(shellItem.Path))
							{
								int volumeSerialNumber = PathString.GetVolumeSerialNumber(shellItem.Path);
								if (volumeSerialNumber != -1)
								{
									string userVolumeLableFromSerialNumber = CommandButtonManager.GetUserVolumeLableFromSerialNumber(volumeSerialNumber);
									if (userVolumeLableFromSerialNumber != null)
									{
										this.tbDisplayText.Text = userVolumeLableFromSerialNumber;
									}
								}
							}
						}
					}
					this.cmbFileAction.SetSelectedIndexSafe((int)this.temporaryInfo.FileAction);
					this.lnFileTimeout.Value = Config.EnsureRange(this.temporaryInfo.ResolutionTimeout, 60000, 0);
					this.chbFileSkipResolution.Checked = this.temporaryInfo.SkipResolution;
					this.tbFileVerb.Enabled = (this.temporaryInfo.FileAction == CommandFileAction.ShellExecute);
					this.chbFileAllowDrop.Checked = !this.temporaryInfo.DropNotAllowed;
					this.chbFileExpand.Checked = this.temporaryInfo.ExpandTypeDependentMembers;
					this.chbScriptWaitReturn.Checked = (!this.fCreateNew && !this.temporaryInfo.NoWaitForReturnValue);
					this.lnScriptTimeout.Value = this.temporaryInfo.MaxWaitForReturnValue;
				}
				this.ActivateTypePanel(this.temporaryInfo.Type);
				this.cmbType.SelectedIndexChanged += this.cmbType_SelectedIndexChanged;
				this.cmbBuiltInCommandID.SelectedIndexChanged += this.cmbBuiltInCommandID_SelectedIndexChanged;
				this.cmbFileAction.SelectedIndexChanged += this.cmbFileAction_SelectedIndexChanged;
			}
			if (string.IsNullOrWhiteSpace(this.tbDisplayText.Text) && this.fCreateNew)
			{
				this.tbDisplayText.Text = StringResources.CommandBar.Editor[28];
			}
			this.pictureBox1.Image = QCommandBar.ImageCache.CreateImageForInfo(this.originalInfo, 48, this.ImageTrash, true);
			PluginInformation pluginInformation;
			if (this.pictureBox1.Image == null && this.temporaryInfo.Type == CommandType.PlugIn && PluginManager.TryGetPluginInformation(this.temporaryInfo.PluginID, out pluginInformation) && pluginInformation.ImageLarge != null)
			{
				this.pictureBox1.Image = pluginInformation.ImageLarge;
			}
			this.fSuppressFilePathTextChanged = false;
			this.fSuppressIconResourceTextChanged = false;
			base.ResumeLayout();
		}

		void RefreshCommandButtonInfo(bool fSave = false)
		{
			if (this.temporaryInfo.Type == CommandType.PlugIn)
			{
				if (this.tbDisplayText.Text != this.InitialDisplayText)
				{
					this.temporaryInfo.DisplayText = PathString.LimitLength(this.tbDisplayText.Text, 5120);
				}
			}
			else
			{
				this.temporaryInfo.Type = CommandEditorForm.IndexToType(this.cmbType.SelectedIndex);
				this.temporaryInfo.SubType = (CommandSubType)this.cmbSubType.SelectedIndex;
				if (!fSave || this.temporaryInfo.Type != CommandType.File)
				{
					this.temporaryInfo.DisplayText = PathString.LimitLength(this.tbDisplayText.Text, 5120);
				}
			}
			this.temporaryInfo.FileAction = CommandFileAction.Default;
			this.temporaryInfo.GroupAction = CommandGroupAction.Default;
			this.temporaryInfo.TextLabelEnabled = this.chbLabelEnabled.Checked;
			this.temporaryInfo.ImageDisabled = !this.chbImageEnabled.Checked;
			this.temporaryInfo.Fixation = (this.chbFixation.Checked ? 1 : 0);
			this.temporaryInfo.CommandID = 0;
			this.temporaryInfo.GroupNames = null;
			this.temporaryInfo.Arguments = null;
			this.temporaryInfo.ResolutionTimeout = Config.ResolverLongTimeout;
			this.temporaryInfo.Path = null;
			this.temporaryInfo.IDL = null;
			this.temporaryInfo.IsGroupFile = false;
			this.temporaryInfo.SkipResolution = false;
			this.temporaryInfo.TargetView = (TargetView)(this.cmbTargetView.SelectedIndex - 1);
			this.temporaryInfo.WindowSize = this.lcFileWindowSize.SelectedIndex;
			this.temporaryInfo.ExpandTypeDependentMembers = false;
			switch (this.temporaryInfo.Type)
			{
			case CommandType.BuiltIn:
				if (this.cmbBuiltInCommandID.SelectedIndex != -1)
				{
					this.temporaryInfo.CommandID = this.cmbBuiltInCommandID.SelectedIndex;
					goto IL_55D;
				}
				goto IL_55D;
			case CommandType.ScriptingCommand:
			{
				this.temporaryInfo.FileAction = (CommandFileAction)this.cmbFileAction.SelectedIndex;
				if (this.cmbScriptingCommand.SelectedIndex != -1)
				{
					this.temporaryInfo.CommandID = (int)((ScriptingCommand)this.cmbScriptingCommand.Items[this.cmbScriptingCommand.SelectedIndex]);
				}
				else
				{
					int num = CommandEditorForm.ParseScriptingCommand(this.cmbScriptingCommand.Text);
					if (num != -1)
					{
						this.temporaryInfo.CommandID = num;
					}
					else
					{
						this.temporaryInfo.CommandID = 0;
					}
				}
				List<string> list = this.BuildScriptingArguments();
				if (list.Count > 0)
				{
					this.temporaryInfo.Arguments = list.ToArray();
					goto IL_55D;
				}
				goto IL_55D;
			}
			case CommandType.PlugIn:
				goto IL_55D;
			case CommandType.File:
			{
				this.temporaryInfo.FileAction = (CommandFileAction)this.cmbFileAction.SelectedIndex;
				this.temporaryInfo.IDL = (this.tbFilePath.Tag as byte[]);
				this.temporaryInfo.Path = this.tbFilePath.Text;
				List<string> list2 = new List<string>();
				if (!string.IsNullOrEmpty(this.tbFileArgs.Text))
				{
					list2.Add(this.tbFileArgs.Text);
				}
				if (!string.IsNullOrEmpty(this.tbFileWorkDir.Text))
				{
					if (list2.Count == 0)
					{
						list2.Add(null);
					}
					list2.Add(this.tbFileWorkDir.Text);
				}
				if (list2.Count > 0)
				{
					this.temporaryInfo.Arguments = list2.ToArray();
				}
				if (!string.IsNullOrWhiteSpace(this.tbFileVerb.Text))
				{
					this.temporaryInfo.Verb = this.tbFileVerb.Text;
				}
				this.temporaryInfo.ExpandTypeDependentMembers = this.chbFileExpand.Checked;
				this.temporaryInfo.DropNotAllowed = !this.chbFileAllowDrop.Checked;
				if (!fSave)
				{
					goto IL_55D;
				}
				this.temporaryInfo.ResolutionTimeout = (int)this.lnFileTimeout.Value;
				this.temporaryInfo.IsGroupFile = (!this.temporaryInfo.IsFolder && QGroupOpener.IsGroupFile(this.temporaryInfo.Path));
				this.temporaryInfo.SkipResolution = (this.chbFileSkipResolution.Enabled && this.chbFileSkipResolution.Checked);
				this.temporaryInfo.NoWaitForReturnValue = !this.chbScriptWaitReturn.Checked;
				this.temporaryInfo.MaxWaitForReturnValue = (int)this.lnScriptTimeout.Value;
				using (ShellItem shellItem = new ShellItem(this.temporaryInfo.IDL, true))
				{
					if (PathString.IsDrive(this.temporaryInfo.Path) && shellItem.IsRemovable && DriveMonitor.IsReady(shellItem.Path))
					{
						int volumeSerialNumber = PathString.GetVolumeSerialNumber(shellItem.Path);
						if (volumeSerialNumber != -1)
						{
							CommandButtonManager.UpdateVolumeSerialNumber(volumeSerialNumber, this.tbDisplayText.Text);
							if (string.IsNullOrEmpty(this.tbDisplayText.Text))
							{
								this.temporaryInfo.DisplayText = shellItem.DisplayName;
							}
							goto IL_55D;
						}
					}
					if (!string.IsNullOrEmpty(this.tbDisplayText.Text))
					{
						this.temporaryInfo.DisplayText = PathString.LimitLength(this.tbDisplayText.Text, 5120);
						goto IL_55D;
					}
					this.temporaryInfo.DisplayText = (shellItem.DisplayName ?? PathString.GetFileName(this.temporaryInfo.Path));
					goto IL_55D;
				}
				break;
			}
			case CommandType.Group:
				break;
			default:
				goto IL_55D;
			}
			this.RefreshCommandButtonInfo_Group();
			IL_55D:
			if (fSave)
			{
				if (this.temporaryInfo.Type != CommandType.PlugIn)
				{
					List<CommandButtonInfo> list3 = new List<CommandButtonInfo>();
					foreach (object obj in this.lbSubItems.Items)
					{
						CommandEditorForm.TupleInfoBitmap tupleInfoBitmap = (CommandEditorForm.TupleInfoBitmap)obj;
						list3.Add(tupleInfoBitmap.Info);
					}
					if (list3.Count > 0)
					{
						this.temporaryInfo.SubItems = list3;
						return;
					}
					this.temporaryInfo.SubItems = null;
					return;
				}
			}
			else
			{
				this.RefreshIcon();
			}
		}

		void RefreshCommandButtonInfo_Group()
		{
			this.temporaryInfo.GroupAction = (CommandGroupAction)this.cmbGroupAction.SelectedIndex;
			string[] array = this.lbGroups.Items.OfType<string>().ToArray<string>();
			if (array.Length != 0)
			{
				this.temporaryInfo.GroupNames = array;
			}
			else
			{
				this.temporaryInfo.GroupNames = null;
			}
			this.temporaryInfo.ExpandTypeDependentMembers = this.chbGroupExpand.Checked;
		}

		List<string> BuildScriptingArguments()
		{
			List<string> list = new List<string>();
			for (int i = 0; i < this.ScriptingArgumentTextBoxes.Length; i++)
			{
				if (!string.IsNullOrEmpty(this.ScriptingArgumentTextBoxes[i].Text))
				{
					while (list.Count < i)
					{
						list.Add(null);
					}
					list.Add(this.ScriptingArgumentTextBoxes[i].Text);
				}
			}
			return list;
		}

		void RefreshIcon()
		{
			this.pictureBox1.Image = QCommandBar.ImageCache.CreateImageForInfo(this.temporaryInfo, 48, this.ImageTrash, true);
		}

		void ActivateTypePanel(CommandType type)
		{
			base.SuspendLayout();
			this.tabControlFile.Enabled = false;
			this.gbOptions.Enabled = false;
			this.pnlBuiltIn.Enabled = false;
			this.pnlGroup.Enabled = false;
			this.pnlScriptingCommand.Enabled = false;
			this.pnlPlugin.Enabled = false;
			this.cmbSubType.Enabled = true;
			bool fEnable = true;
			switch (type)
			{
			case CommandType.BuiltIn:
				this.gbOptions.Enabled = true;
				this.gbOptions.BringToFront();
				this.pnlBuiltIn.Enabled = true;
				this.pnlBuiltIn.BringToFront();
				if (this.cmbBuiltInCommandID.SelectedIndex != -1 && !CommandBarImageHelper.BuiltinCommandHasImage((BuiltinCommandID)this.cmbBuiltInCommandID.SelectedIndex))
				{
					fEnable = false;
				}
				this.cmbSubType.Enabled = false;
				break;
			case CommandType.ScriptingCommand:
				this.gbOptions.Enabled = true;
				this.gbOptions.BringToFront();
				this.pnlScriptingCommand.Enabled = true;
				this.pnlScriptingCommand.BringToFront();
				break;
			case CommandType.PlugIn:
				this.cmbSubType.Enabled = false;
				this.gbOptions.BringToFront();
				this.pnlPlugin.BringToFront();
				break;
			case CommandType.File:
				this.tabControlFile.Enabled = true;
				this.tabControlFile.SelectedIndex = 0;
				this.tabControlFile.BringToFront();
				this.tbFileVerb.Enabled = (this.cmbFileAction.SelectedIndex == 5);
				break;
			case CommandType.Group:
				this.gbOptions.Enabled = true;
				this.gbOptions.BringToFront();
				this.pnlGroup.Enabled = true;
				this.pnlGroup.BringToFront();
				break;
			}
			this.UpdateIconTextBoxes(fEnable);
			this.SetOKButtonEnabled();
			base.ResumeLayout();
		}

		void UpdateIconTextBoxes(bool fEnable)
		{
			this.tbIconPath.Enabled = fEnable;
			this.btnChooseIcon.Enabled = fEnable;
			this.btnChooseImage.Enabled = fEnable;
		}

		void SetOKButtonEnabled()
		{
			if (this.temporaryInfo.Type == CommandType.PlugIn)
			{
				this.btnOK.Enabled = true;
				return;
			}
			switch (CommandEditorForm.IndexToType(this.cmbType.SelectedIndex))
			{
			case CommandType.BuiltIn:
				this.btnOK.Enabled = this.BuiltInCommandAvailable();
				return;
			case CommandType.ScriptingCommand:
				if (this.cmbScriptingCommand.SelectedIndex != -1)
				{
					this.btnOK.Enabled = true;
					return;
				}
				this.btnOK.Enabled = (CommandEditorForm.ParseScriptingCommand(this.cmbScriptingCommand.Text) != -1);
				return;
			case CommandType.File:
				this.btnOK.Enabled = (this.tbFilePath.TextLength > 0);
				return;
			case CommandType.Group:
				this.btnOK.Enabled = (this.lbGroups.Items.Count > 0);
				return;
			}
			this.btnOK.Enabled = false;
		}

		bool BuiltInCommandAvailable()
		{
			if (this.fRoot)
			{
				return this.cmbBuiltInCommandID.SelectedIndex != -1;
			}
			int selectedIndex = this.cmbBuiltInCommandID.SelectedIndex;
			return selectedIndex != -1 && selectedIndex != 21 && selectedIndex != 23;
		}

		static int TypeToIndex(CommandType type)
		{
			switch (type)
			{
			case CommandType.BuiltIn:
				return 0;
			case CommandType.ScriptingCommand:
				return 1;
			case CommandType.File:
				return 2;
			case CommandType.Group:
				return 3;
			}
			throw new Exception("Getting index from ButtonCommandType.PlugIn ");
		}

		static CommandType IndexToType(int index)
		{
			switch (index)
			{
			case 1:
				return CommandType.ScriptingCommand;
			case 2:
				return CommandType.File;
			case 3:
				return CommandType.Group;
			default:
				return CommandType.BuiltIn;
			}
		}

		static int ParseScriptingCommand(string str)
		{
			int num;
			if (int.TryParse(str, out num))
			{
				if (CommandEditorForm.ScriptingCommandSubSet.Contains((ScriptingCommand)num))
				{
					return num;
				}
				return -1;
			}
			else
			{
				ScriptingCommand scriptingCommand;
				if (Enum.TryParse<ScriptingCommand>(str, true, out scriptingCommand) && CommandEditorForm.ScriptingCommandSubSet.Contains(scriptingCommand))
				{
					return (int)scriptingCommand;
				}
				return -1;
			}
		}

		bool HasParent
		{
			get
			{
				return this.originalInfo.Parent != null;
			}
		}

		bool IsAllowedIfDuplication()
		{
			return this.forbiddenBuiltinDuplicationCheckHandler == null || this.temporaryInfo.Type != CommandType.BuiltIn || (this.originalInfo.Type == CommandType.BuiltIn && this.originalInfo.BuiltinCommand == this.temporaryInfo.BuiltinCommand) || !this.forbiddenBuiltinDuplicationCheckHandler(this.temporaryInfo.BuiltinCommand);
		}

		void OnApplied()
		{
			if (this.IsAllowedIfDuplication())
			{
				this.RefreshCommandButtonInfo(true);
				if (this.temporaryInfo.TemporaryKeyboardShortcut != 0)
				{
					if (this.chbKeyShortcut.Checked)
					{
						this.temporaryInfo.TemporaryKeyboardShortcut |= 1048576;
					}
					else
					{
						this.temporaryInfo.TemporaryKeyboardShortcut &= -1048577;
					}
				}
				else if (!this.temporaryInfo.KeyChanged)
				{
					if (this.chbKeyShortcut.Checked)
					{
						this.temporaryInfo.KeyboardShortcut |= 1048576;
					}
					else
					{
						this.temporaryInfo.KeyboardShortcut &= -1048577;
					}
				}
				this.originalInfo.CopyFrom(this.temporaryInfo);
				if (this.fStandAlone)
				{
					this.overwrittenKeysInNode.AddRange(this.sessionCanceler);
					if (this.fRoot)
					{
						if (this.originalInfo.KeyChanged)
						{
							KeyboardShortcutItem keyboardShortcutItem;
							if (this.originalInfo.KeyboardShortcut != 0 && this.keyItemsSubsetClone.TryGetValue(this.originalInfo.KeyboardShortcutWithoutFlags, out keyboardShortcutItem) && (keyboardShortcutItem.CommandButtonInfo == null || keyboardShortcutItem.CommandButtonInfo.IsIdentical(this.originalInfo)))
							{
								this.keyItemsSubsetClone.Remove(this.originalInfo.KeyboardShortcutWithoutFlags);
							}
							if (this.originalInfo.TemporaryKeyboardShortcut != 0)
							{
								this.keyItemsSubsetClone[this.originalInfo.TemporaryKeyboardShortcutWithoutFlags] = new KeyboardShortcutItem(this.originalInfo.TemporaryKeyboardShortcut, this.originalInfo);
								this.removedKeysInNode.Remove(this.originalInfo);
							}
							else
							{
								this.removedKeysInNode.Add(this.originalInfo);
							}
						}
						foreach (KeyboardShortcutItem keyboardShortcutItem2 in this.overwrittenKeysInNode)
						{
							KeyboardShortcutItem keyboardShortcutItem3;
							if (KeyboardShortcutManager.TryGetItemIncludingDisabled(keyboardShortcutItem2.Value & -3145729, out keyboardShortcutItem3) && keyboardShortcutItem3 == keyboardShortcutItem2)
							{
								KeyboardShortcutManager.OnKeyboardShortcutOverwritten(keyboardShortcutItem2);
							}
						}
						KeyboardShortcutManager.Clear(KeyboardShortcutType.CommandButton);
						int num = 0;
						foreach (KeyValuePair<int, KeyboardShortcutItem> keyValuePair in this.keyItemsSubsetClone)
						{
							CommandButtonInfo commandButtonInfo = keyValuePair.Value.CommandButtonInfo;
							if (commandButtonInfo != null)
							{
								CommandButtonManager.RefreshCommandButtonInfoKey(commandButtonInfo, ref num);
							}
						}
						foreach (CommandButtonInfo commandButtonInfo2 in this.removedKeysInNode)
						{
							if (commandButtonInfo2.TemporaryKeyboardShortcut == 0)
							{
								commandButtonInfo2.KeyboardShortcut = 0;
								commandButtonInfo2.KeyChanged = false;
							}
						}
						CommandButtonManager.Save(CommandBarType.All);
						KeyboardShortcutFinder.RefreshSource();
					}
				}
				else if (this.fRoot)
				{
					this.keyItemsSubsetOriginal.Clear();
					foreach (KeyValuePair<int, KeyboardShortcutItem> keyValuePair2 in this.keyItemsSubsetClone)
					{
						this.keyItemsSubsetOriginal[keyValuePair2.Key] = keyValuePair2.Value;
					}
				}
				base.DialogResult = DialogResult.OK;
				return;
			}
			ErrorDialog.Show(ErrorKind.ForbiddenCommandDuplication, base.Handle, StringResources.Dialogs.Error[16], "QTTabBar", null);
		}

		void OnCanceled()
		{
			foreach (KeyboardShortcutItem keyboardShortcutItem in this.sessionCanceler)
			{
				CommandButtonInfo commandButtonInfo = keyboardShortcutItem.CommandButtonInfo;
				if (commandButtonInfo != null)
				{
					commandButtonInfo.TemporaryKeyboardShortcut = 0;
					commandButtonInfo.KeyChanged = false;
				}
				if (!this.fRoot)
				{
					this.keyItemsSubsetClone[keyboardShortcutItem.RawKey] = keyboardShortcutItem;
				}
			}
		}

		void EditSubItem(int index)
		{
			CommandEditorForm.TupleInfoBitmap tupleInfoBitmap = this.lbSubItems.Items[index] as CommandEditorForm.TupleInfoBitmap;
			if (tupleInfoBitmap != null)
			{
				CommandButtonInfo info = tupleInfoBitmap.Info;
				using (CommandEditorForm commandEditorForm = new CommandEditorForm(info, this, false, null, this.overwriteKeyShortcutHandler, this.keyItemsSubsetClone, this.fStandAlone))
				{
					if (DialogResult.OK == commandEditorForm.ShowDialog(this))
					{
						this.OnSubItemEditorApplied(commandEditorForm);
						tupleInfoBitmap.Bitmap = null;
						QCommandBar.ImageCache.Refresh(info);
						this.lbSubItems.Refresh();
					}
					else
					{
						this.OnSubItemEditorCanceled();
					}
				}
			}
		}

		void OnSubItemEditorApplied(CommandEditorForm editorFormSub)
		{
			if (editorFormSub.originalInfo.KeyChanged)
			{
				KeyboardShortcutItem keyboardShortcutItem;
				if (editorFormSub.originalInfo.KeyboardShortcut != 0 && this.keyItemsSubsetClone.TryGetValue(editorFormSub.originalInfo.KeyboardShortcutWithoutFlags, out keyboardShortcutItem) && (keyboardShortcutItem.CommandButtonInfo == null || keyboardShortcutItem.CommandButtonInfo.IsIdentical(editorFormSub.originalInfo)))
				{
					this.keyItemsSubsetClone.Remove(editorFormSub.originalInfo.KeyboardShortcutWithoutFlags);
				}
				if (editorFormSub.originalInfo.TemporaryKeyboardShortcut != 0)
				{
					this.keyItemsSubsetClone[editorFormSub.originalInfo.TemporaryKeyboardShortcutWithoutFlags] = new KeyboardShortcutItem(editorFormSub.originalInfo.TemporaryKeyboardShortcut, editorFormSub.originalInfo);
					this.removedKeysInNode.Remove(editorFormSub.originalInfo);
				}
				else
				{
					this.removedKeysInNode.Add(editorFormSub.originalInfo);
				}
			}
			this.overwrittenKeysInNode.AddRange(editorFormSub.overwrittenKeysInNode);
			this.removedKeysInNode.AddRange(editorFormSub.removedKeysInNode);
		}

		void OnSubItemEditorCanceled()
		{
		}

		void btnCreateSubItem_Click(object sender, EventArgs e)
		{
			using (CommandEditorForm commandEditorForm = new CommandEditorForm(new CommandButtonInfo(this.temporaryInfo, 0)
			{
				TextLabelEnabled = true
			}, this, true, null, this.overwriteKeyShortcutHandler, this.keyItemsSubsetClone, this.fStandAlone))
			{
				if (DialogResult.OK == commandEditorForm.ShowDialog(this))
				{
					this.OnSubItemEditorApplied(commandEditorForm);
					if (this.temporaryInfo.SubItems == null)
					{
						this.temporaryInfo.SubItems = new List<CommandButtonInfo>();
					}
					this.temporaryInfo.SubItems.Add(commandEditorForm.originalInfo);
					this.lbSubItems.Items.Add(CommandEditorForm.TupleInfoBitmap.Create(commandEditorForm.originalInfo, null));
				}
				else
				{
					this.OnSubItemEditorCanceled();
				}
			}
		}

		void btnDeleteSubItem_Click(object sender, EventArgs e)
		{
			if (this.lbSubItems.SelectedItems.Count == 1)
			{
				int selectedIndex = this.lbSubItems.SelectedIndex;
				CommandButtonInfo info = ((CommandEditorForm.TupleInfoBitmap)this.lbSubItems.SelectedItems[0]).Info;
				if (info.KeyboardShortcut != 0 && (!info.KeyChanged || info.TemporaryKeyboardShortcut != 0))
				{
					this.removedKeysInNode.Add(info);
				}
				this.lbSubItems.Items.RemoveAt(this.lbSubItems.SelectedIndices[0]);
				if (this.temporaryInfo.SubItems != null)
				{
					this.temporaryInfo.SubItems.Remove(info);
				}
				if (this.lbSubItems.Items.Count > selectedIndex)
				{
					this.lbSubItems.SelectedIndex = selectedIndex;
					return;
				}
				if (this.lbSubItems.Items.Count > 0)
				{
					this.lbSubItems.SelectedIndex = this.lbSubItems.Items.Count - 1;
				}
			}
		}

		void btnEditSubItem_Click(object sender, EventArgs e)
		{
			if (this.lbSubItems.SelectedItems.Count == 1)
			{
				this.EditSubItem(this.lbSubItems.SelectedIndex);
			}
		}

		void btnCopySubItem_Click(object sender, EventArgs e)
		{
			if (this.lbSubItems.SelectedItems.Count == 1)
			{
				CommandButtonInfo commandButtonInfo = ((CommandEditorForm.TupleInfoBitmap)this.lbSubItems.SelectedItems[0]).Info.Clone(true, false, false);
				this.temporaryInfo.SubItems.Add(commandButtonInfo);
				this.lbSubItems.Items.Add(CommandEditorForm.TupleInfoBitmap.Create(commandButtonInfo, null));
			}
		}

		void lbSubItems_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.lbSubItems.SelectedItems.Count > 0;
			this.btnDeleteSubItem.Enabled = flag;
			this.btnEditSubItem.Enabled = flag;
			this.btnCopySubItem.Enabled = flag;
			int selectedIndex = this.lbSubItems.SelectedIndex;
			this.btnUpSubItem.Enabled = (flag && selectedIndex > 0);
			this.btnDownSubItem.Enabled = (flag && -1 < selectedIndex && selectedIndex < this.lbSubItems.Items.Count - 1);
		}

		void lbSubItems_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			int num = this.lbSubItems.IndexFromPoint(e.Location);
			if (num != -1)
			{
				this.EditSubItem(num);
			}
		}

		void lbSubItems_DrawItem(object sender, DrawItemEventArgs e)
		{
			e.DrawBackground();
			if (this.temporaryInfo.SubItems != null && -1 < e.Index)
			{
				CommandEditorForm.TupleInfoBitmap tupleInfoBitmap = (CommandEditorForm.TupleInfoBitmap)this.lbSubItems.Items[e.Index];
				CommandButtonInfo info = tupleInfoBitmap.Info;
				if (info != null)
				{
					Bitmap bitmap = tupleInfoBitmap.Bitmap ?? QCommandBar.ImageCache.CreateImageForInfo(info, Graphic.ScaleBy(DpiManager.GetScalingForWindow(this), 16), this.ImageTrash, false);
					if (bitmap != null)
					{
						tupleInfoBitmap.Bitmap = bitmap;
						e.Graphics.DrawImage(bitmap, new Rectangle(new Point(e.Bounds.X + 2, e.Bounds.Y + (this.lbSubItems.ItemHeight - bitmap.Height) / 2), bitmap.Size));
					}
					TextRenderer.DrawText(e.Graphics, info.DisplayText + "\t(" + StringResources.CommandBar.Type[CommandEditorForm.TypeToIndex(info.Type)] + ")", e.Font, new Point(e.Bounds.X + Graphic.ScaleBy(DpiManager.GetScalingForWindow(this), 20), e.Bounds.Y), e.ForeColor, TextFormatFlags.ExpandTabs | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
				}
			}
		}

		void lbSubItems_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete && this.btnDeleteSubItem.Enabled)
			{
				this.btnDeleteSubItem.PerformClick();
			}
		}

		void btnSubItemUpAndDown(object sender, EventArgs e)
		{
			if (this.lbSubItems.SelectedItems.Count == 1)
			{
				bool flag = sender == this.btnUpSubItem;
				int num = this.lbSubItems.SelectedIndices[0];
				if ((flag && num > 0) || (!flag && num < this.lbSubItems.Items.Count - 1))
				{
					object item = this.lbSubItems.SelectedItems[0];
					this.lbSubItems.Items.RemoveAt(num);
					int num2 = flag ? (num - 1) : (num + 1);
					this.lbSubItems.Items.Insert(num2, item);
					this.lbSubItems.SelectedIndex = num2;
				}
			}
		}

		void tbKeyshortcut_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{
			if (!KeyShortcuts.IsInvalid(e.KeyCode, e.Modifiers))
			{
				if (e.KeyCode == Keys.Escape)
				{
					this.tbKeyshortcut.Text = "";
					this.temporaryInfo.TemporaryKeyboardShortcut = 0;
					this.temporaryInfo.KeyChanged = (this.temporaryInfo.KeyboardShortcut != 0);
				}
				else if ((e.Modifiers != Keys.None || Config.Bool(Scts.AllowShortcutsWithoutModKeys)) && this.overwriteKeyShortcutHandler(e.KeyData, this.originalInfo, this.keyItemsSubsetClone, this.sessionCanceler))
				{
					this.tbKeyshortcut.Text = KeyShortcuts.ToString(e.KeyData);
					this.temporaryInfo.TemporaryKeyboardShortcut = (int)(e.KeyData | (Keys)1048576);
					this.temporaryInfo.KeyChanged = (this.temporaryInfo.KeyboardShortcutWithoutFlags != this.temporaryInfo.TemporaryKeyboardShortcutWithoutFlags);
				}
				e.IsInputKey = false;
			}
		}

		void tbKeyshortcut_KeyDown(object sender, KeyEventArgs e)
		{
		}

		void chbKeyShortcut_CheckedChanged(object sender, EventArgs e)
		{
			this.tbKeyshortcut.Enabled = this.chbKeyShortcut.Checked;
		}

		void tbKeyshortcut_KeyPress(object sender, KeyPressEventArgs e)
		{
			e.Handled = true;
		}

		static Dictionary<int, KeyboardShortcutItem> CreateKeyShortcutsUniversalSet()
		{
			Dictionary<int, KeyboardShortcutItem> dictionary = new Dictionary<int, KeyboardShortcutItem>();
			foreach (KeyboardShortcutItem keyboardShortcutItem in KeyboardShortcutManager.GetAll())
			{
				dictionary[keyboardShortcutItem.RawKey] = keyboardShortcutItem;
			}
			return dictionary;
		}

		bool OverwriteKeyShortcutHandlerForStandAlone(Keys keys, CommandButtonInfo cbiOriginal, Dictionary<int, KeyboardShortcutItem> keyItemsSubset, List<KeyboardShortcutItem> sessionCanceler)
		{
			int rawKey = (int)keys;
			KeyValuePair<int, KeyboardShortcutItem> keyValuePair;
			if (!keyItemsSubset.TryGetValue((KeyValuePair<int, KeyboardShortcutItem> kv) => (kv.Key & -3145729) == rawKey, out keyValuePair) || (keyValuePair.Value.CommandButtonInfo != null && keyValuePair.Value.CommandButtonInfo.IsIdentical(cbiOriginal)))
			{
				return true;
			}
			KeyboardShortcutItem value = keyValuePair.Value;
			string text = "unknown function";
			switch (value.Type)
			{
			case KeyboardShortcutType.Default:
				text = StringResources.Global.ShortcutKeyName[value.Index];
				break;
			case KeyboardShortcutType.Plugin:
			{
				PluginInformation pluginInformation;
				if (PluginManager.TryGetPluginInformation(value.PluginID, out pluginInformation))
				{
					text = pluginInformation.Name;
				}
				break;
			}
			case KeyboardShortcutType.Group:
			case KeyboardShortcutType.AppLauncher:
				text = value.Name;
				break;
			case KeyboardShortcutType.CommandButton:
			{
				text = value.CommandButtonInfo.DisplayText;
				PluginInformation pluginInformation2;
				if (string.IsNullOrEmpty(text) && value.CommandButtonInfo.Type == CommandType.PlugIn && PluginManager.TryGetPluginInformation(value.CommandButtonInfo.PluginID, out pluginInformation2))
				{
					text = pluginInformation2.Name;
				}
				break;
			}
			}
			string strMessage = string.Format(StringResources.Option.KeyShortcut[12], KeyShortcuts.ToString(keys), text);
			if (DialogResult.OK == MessageForm.Show(base.Handle, strMessage, StringResources.Option.KeyShortcut[13], MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
			{
				keyItemsSubset.Remove(keyValuePair.Key);
				sessionCanceler.Add(value);
				return true;
			}
			return false;
		}

		void btnBrowsePath_Click(object sender, EventArgs e)
		{
			using (FileOpenDialogEx fileOpenDialogEx = new FileOpenDialogEx(false))
			{
				string directoryName = PathString.GetDirectoryName(this.tbFilePath.Text);
				if (directoryName != null)
				{
					using (ShellItem shellItem = new ShellItem(directoryName, base.Handle, ResolveOption.Silent, 200))
					{
						fileOpenDialogEx.SetDefaultFolder(shellItem);
					}
				}
				if (DialogResult.OK == fileOpenDialogEx.ShowDialog(base.Handle))
				{
					IShellItemArray shellItemArray = fileOpenDialogEx.ShellItemArray;
					try
					{
						List<IntPtr> list = shellItemArray.ExtractToPidl();
						if (list.Count == 1 && list[0] != IntPtr.Zero)
						{
							using (ShellItem shellItem2 = new ShellItem(list[0], false))
							{
								this.fSuppressFilePathTextChanged = true;
								this.tbFilePath.Text = shellItem2.Path;
								this.tbFilePath.Tag = shellItem2.IDL;
								this.fSuppressFilePathTextChanged = false;
								if (this.fCreateNew)
								{
									this.tbDisplayText.Text = shellItem2.DisplayName;
								}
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

		void btnFileTokenForArg_Click(object sender, EventArgs e)
		{
			this.ShowMenuForTokenButton(this.tbFileArgs, sender);
		}

		void btnFileTokenForWorkDir_Click(object sender, EventArgs e)
		{
			this.ShowMenuForTokenButton(this.tbFileWorkDir, sender);
		}

		void tbFilePath_TextChanged(object sender, EventArgs e)
		{
			if (!this.fSuppressFilePathTextChanged)
			{
				using (ShellItem shellItem = new ShellItem(this.tbFilePath.Text, IntPtr.Zero, ResolveOption.Silent, 200))
				{
					this.tbFilePath.Tag = shellItem.IDL;
				}
				this.temporaryInfo.Path = this.tbFilePath.Text;
			}
			this.SetOKButtonEnabled();
			this.chbFileSkipResolution.Enabled = PathString.IsNetwork(this.tbFilePath.Text);
			if (this.fCreateNew)
			{
				this.tbDisplayText.Text = PathString.LimitLength(PathString.GetFileName(this.tbFilePath.Text), 5120);
			}
		}

		void InitializeContextMenu()
		{
			if (this.contextMenuTokens == null)
			{
				this.contextMenuTokens = new ContextMenuStripEx(this.components);
				this.contextMenuTokens.ExpandTabs = true;
				this.contextMenuTokens.UsePrefix = false;
				this.contextMenuTokens.Opening += this.contextMenuTokens_Opening;
				this.contextMenuTokens.ItemClicked += this.contextMenuTokens_ItemClicked;
				this.contextMenuTokens.Items.Add("dummy");
			}
		}

		void ShowMenuForTokenButton(TextBox tbBuddy, object sender)
		{
			Button button = (Button)sender;
			this.InitializeContextMenu();
			this.contextMenuTokens.Tag = tbBuddy;
			this.contextMenuTokens.Show(button, new Point(0, button.Height));
		}

		void contextMenuTokens_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			string str = e.ClickedItem.Text.Substring(0, e.ClickedItem.Text.IndexOf("\t"));
			((TextBox)this.contextMenuTokens.Tag).Insert(str);
		}

		void contextMenuTokens_Opening(object sender, CancelEventArgs e)
		{
			if (this.contextMenuTokens.Items.Count == 1)
			{
				this.contextMenuTokens.SuspendLayout();
				while (this.contextMenuTokens.Items.Count > 0)
				{
					this.contextMenuTokens.Items[0].Dispose();
				}
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%f%\t" + StringResources.Global.Tokens[0], "%f%"));
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%d%\t" + StringResources.Global.Tokens[2], "%d%"));
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%s%\t" + StringResources.Global.Tokens[4], "%s%"));
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%c%\t" + StringResources.Global.Tokens[6], "%c%"));
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%cd%\t" + StringResources.Global.Tokens[8], "%cd%"));
				this.contextMenuTokens.Items.Add(new ToolStripSeparatorEx());
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%F%\t" + StringResources.Global.Tokens[1], "%F%"));
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%D%\t" + StringResources.Global.Tokens[3], "%D%"));
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%S%\t" + StringResources.Global.Tokens[5], "%S%"));
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%C%\t" + StringResources.Global.Tokens[7], "%C%"));
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%CD%\t" + StringResources.Global.Tokens[9], "%CD%"));
				this.contextMenuTokens.Items.Add(new ToolStripSeparatorEx());
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%n%\t" + StringResources.Global.Tokens[10], "%n%"));
				this.contextMenuTokens.Items.Add(new ToolStripSeparatorEx());
				string text = "%#x%";
				string text2 = "%&x%";
				string format = "%${0}%";
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem = new ExpandTabToolStripMenuItem(text + "\t" + StringResources.CommandBar.Tokens[0], text);
				ContextMenuStripEx contextMenuStripEx = new ContextMenuStripEx(this.components);
				contextMenuStripEx.ExpandTabs = true;
				contextMenuStripEx.UsePrefix = false;
				contextMenuStripEx.Opening += this.dropDownTokens_Opening;
				contextMenuStripEx.ItemClicked += this.contextMenuTokens_ItemClicked;
				contextMenuStripEx.Items.Add("dummy");
				contextMenuStripEx.Tag = new object();
				expandTabToolStripMenuItem.DropDown = contextMenuStripEx;
				ExpandTabToolStripMenuItem expandTabToolStripMenuItem2 = new ExpandTabToolStripMenuItem(text2 + "\t" + StringResources.CommandBar.Tokens[2], text2);
				ContextMenuStripEx contextMenuStripEx2 = new ContextMenuStripEx(this.components);
				contextMenuStripEx2.ExpandTabs = true;
				contextMenuStripEx2.UsePrefix = false;
				contextMenuStripEx2.Opening += this.dropDownTokens_Opening;
				contextMenuStripEx2.ItemClicked += this.contextMenuTokens_ItemClicked;
				contextMenuStripEx2.Items.Add("dummy");
				expandTabToolStripMenuItem2.DropDown = contextMenuStripEx2;
				this.contextMenuTokens.Items.Add(expandTabToolStripMenuItem);
				this.contextMenuTokens.Items.Add(expandTabToolStripMenuItem2);
				this.contextMenuTokens.Items.Add(new ToolStripSeparatorEx());
				for (int i = 0; i < 3; i++)
				{
					string text3 = string.Format(format, i);
					this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem(text3 + "\t" + string.Format(StringResources.CommandBar.Tokens[4], i), text3));
				}
				this.contextMenuTokens.Items.Add(new ToolStripSeparatorEx());
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%tab%\t" + StringResources.Global.Tokens[11], "%tab%"));
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%tabpath%\t" + StringResources.Global.Tokens[12], "%tabpath%"));
				this.contextMenuTokens.Items.Add(new ToolStripSeparatorEx());
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%eventdata_str%\t" + StringResources.CommandBar.Tokens[5], "%eventdata_str%"));
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("%eventdata_key%\t" + StringResources.CommandBar.Tokens[6], "%eventdata_key%"));
				this.contextMenuTokens.Items.Add(new ExpandTabToolStripMenuItem("!\t" + StringResources.CommandBar.Tokens[7], "!"));
				this.contextMenuTokens.Items[0].Image = this.bmpDummy;
				this.contextMenuTokens.ResumeLayout();
			}
		}

		void dropDownTokens_Opening(object sender, CancelEventArgs e)
		{
			ToolStripDropDown toolStripDropDown = (ToolStripDropDown)sender;
			bool flag = toolStripDropDown.Tag != null;
			while (toolStripDropDown.Items.Count > 0)
			{
				toolStripDropDown.Items[0].Dispose();
			}
			if (flag)
			{
				string format = "%#{0}%";
				if (this.temporaryInfo.SubItems != null && this.temporaryInfo.SubItems.Count > 0)
				{
					for (int i = 0; i < this.temporaryInfo.SubItems.Count; i++)
					{
						string text = string.Format(format, i + 1);
						toolStripDropDown.Items.Add(new ExpandTabToolStripMenuItem(string.Concat(new string[]
						{
							text,
							"\t",
							string.Format(StringResources.CommandBar.Tokens[1], i + 1),
							" (",
							this.temporaryInfo.SubItems[i].DisplayText,
							")"
						}), text));
					}
				}
				else
				{
					for (int j = 0; j < 3; j++)
					{
						string text2 = string.Format(format, j + 1);
						toolStripDropDown.Items.Add(new ExpandTabToolStripMenuItem(text2 + "\t" + string.Format(StringResources.CommandBar.Tokens[1], j + 1), text2));
					}
				}
			}
			else
			{
				string format2 = "%&{0}%";
				if (this.temporaryInfo.Parent != null && this.temporaryInfo.Parent.SubItems != null && this.temporaryInfo.Parent.SubItems.Count > 1)
				{
					for (int k = 0; k < this.temporaryInfo.Parent.SubItems.Count; k++)
					{
						if (!this.temporaryInfo.Parent.SubItems[k].IsIdentical(this.originalInfo))
						{
							string text3 = string.Format(format2, k + 1);
							toolStripDropDown.Items.Add(new ExpandTabToolStripMenuItem(string.Concat(new string[]
							{
								text3,
								"\t",
								string.Format(StringResources.CommandBar.Tokens[3], k + 1),
								" (",
								this.temporaryInfo.Parent.SubItems[k].DisplayText,
								")"
							}), text3));
						}
					}
				}
				else
				{
					for (int l = 0; l < 3; l++)
					{
						string text4 = string.Format(format2, l + 1);
						toolStripDropDown.Items.Add(new ExpandTabToolStripMenuItem(text4 + "\t" + string.Format(StringResources.CommandBar.Tokens[3], l + 1), text4));
					}
				}
			}
			toolStripDropDown.Items[0].Image = this.bmpDummy;
		}

		public string InitialDisplayText { get; set; }

		void CommandEditorForm_Load(object sender, EventArgs e)
		{
			this.Initialize();
		}

		void CommandEditorForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.parentForm == null)
			{
				WindowUtil.SetFormStartBounds(this, "CommandEditorBounds");
			}
			if (base.DialogResult != DialogResult.OK)
			{
				this.OnCanceled();
			}
		}

		void btnOK_Click(object sender, EventArgs e)
		{
			this.OnApplied();
		}

		void btnChooseIcon_Click(object sender, EventArgs e)
		{
			IconPickDialog iconPickDialog = new IconPickDialog();
			iconPickDialog.IconResource = this.tbIconPath.Text;
			if (DialogResult.OK == iconPickDialog.ShowDialog(this))
			{
				this.fSuppressIconResourceTextChanged = true;
				this.tbIconPath.Text = iconPickDialog.IconResource;
				this.temporaryInfo.IconResource = iconPickDialog.IconResource;
				this.fSuppressIconResourceTextChanged = false;
				Bitmap bitmap = CommandBarImageHelper.LoadImageFromIconResource(iconPickDialog.IconResource, 48);
				if (bitmap != null)
				{
					this.pictureBox1.Image = bitmap;
					this.ImageTrash.Add(bitmap);
				}
			}
		}

		void tbIconPath_TextChanged(object sender, EventArgs e)
		{
			if (!this.fSuppressIconResourceTextChanged)
			{
				this.temporaryInfo.IconResource = (string.IsNullOrWhiteSpace(this.tbIconPath.Text) ? null : this.tbIconPath.Text);
				Bitmap bitmap = CommandBarImageHelper.LoadImageFromIconResource(this.tbIconPath.Text, 48);
				if (bitmap != null)
				{
					this.pictureBox1.Image = bitmap;
					this.ImageTrash.Add(bitmap);
				}
			}
		}

		void btnChooseImage_Click(object sender, EventArgs e)
		{
			using (OpenFileDialog openFileDialog = new OpenFileDialog())
			{
				if (!string.IsNullOrWhiteSpace(this.tbIconPath.Text))
				{
					string fileName;
					int num;
					if (Graphic.TryParseIconResourceToPathIndex(this.tbIconPath.Text, out fileName, out num))
					{
						openFileDialog.FileName = fileName;
					}
					else
					{
						openFileDialog.FileName = this.tbIconPath.Text;
					}
				}
				openFileDialog.Filter = "Image and Icon Files(*.PNG;*.BMP;*.JPG;*.GIF;*.ICO)|*.PNG;*.BMP;*.JPG;*.GIF;*.ICO";
				openFileDialog.RestoreDirectory = true;
				if (DialogResult.OK == openFileDialog.ShowDialog(this))
				{
					this.fSuppressIconResourceTextChanged = true;
					this.tbIconPath.Text = openFileDialog.FileName;
					this.temporaryInfo.IconResource = openFileDialog.FileName;
					this.fSuppressIconResourceTextChanged = false;
				}
				Bitmap bitmap = CommandBarImageHelper.LoadImageFromIconResource(openFileDialog.FileName, 48);
				if (bitmap != null)
				{
					this.pictureBox1.Image = bitmap;
					this.ImageTrash.Add(bitmap);
				}
			}
		}

		void cmbType_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ActivateTypePanel(CommandEditorForm.IndexToType(this.cmbType.SelectedIndex));
			this.RefreshCommandButtonInfo(false);
		}

		void cmbBuiltInCommandID_SelectedIndexChanged(object sender, EventArgs e)
		{
			int selectedIndex = this.cmbBuiltInCommandID.SelectedIndex;
			this.SetOKButtonEnabled();
			if (this.fCreateNew && !this.fDisplayTextEdited && selectedIndex != -1)
			{
				this.tbDisplayText.Text = StringResources.ButtonBar.Buttons[selectedIndex];
			}
			bool fEnable = CommandBarImageHelper.BuiltinCommandHasImage((BuiltinCommandID)selectedIndex);
			this.UpdateIconTextBoxes(fEnable);
			this.temporaryInfo.CommandID = selectedIndex;
			this.RefreshIcon();
		}

		void cmbGroupName_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.cmbGroupName.SelectedIndex != -1)
			{
				this.btnAddGroup.Enabled = (this.cmbGroupName.SelectedIndex != 0 && !this.lbGroups.Items.Contains(this.cmbGroupName.SelectedItem));
				return;
			}
			this.btnAddGroup.Enabled = false;
		}

		void lbGroups_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.btnRemoveGroup.Enabled = (this.lbGroups.SelectedIndex != -1);
		}

		void btnAddGroup_Click(object sender, EventArgs e)
		{
			if (this.fCreateNew && !this.fDisplayTextEdited && this.lbGroups.Items.Count == 0)
			{
				this.tbDisplayText.Text = (string)this.cmbGroupName.SelectedItem;
			}
			this.lbGroups.Items.Add(this.cmbGroupName.SelectedItem);
			this.SetOKButtonEnabled();
			this.btnAddGroup.Enabled = false;
			if (this.lbGroups.Items.Count == 1)
			{
				this.RefreshCommandButtonInfo_Group();
				this.RefreshIcon();
			}
		}

		void btnRemoveGroup_Click(object sender, EventArgs e)
		{
			int selectedIndex = this.lbGroups.SelectedIndex;
			if (selectedIndex != -1)
			{
				this.lbGroups.Items.RemoveAt(selectedIndex);
				if (this.lbGroups.Items.Count > selectedIndex)
				{
					this.lbGroups.SelectedIndex = selectedIndex;
				}
				else if (this.lbGroups.Items.Count > 0)
				{
					this.lbGroups.SelectedIndex = this.lbGroups.Items.Count - 1;
				}
				this.SetOKButtonEnabled();
				if (selectedIndex == 0)
				{
					this.RefreshCommandButtonInfo_Group();
					this.RefreshIcon();
					if (this.fCreateNew && !this.fDisplayTextEdited)
					{
						if (this.lbGroups.Items.Count > 0)
						{
							this.tbDisplayText.Text = (string)this.lbGroups.Items[0];
						}
						else
						{
							this.tbDisplayText.Text = StringResources.CommandBar.Editor[28];
						}
					}
				}
				if (this.cmbGroupName.SelectedIndex != -1)
				{
					this.btnAddGroup.Enabled = (this.cmbGroupName.SelectedIndex != 0 && !this.lbGroups.Items.Contains(this.cmbGroupName.Items[this.cmbGroupName.SelectedIndex]));
				}
			}
		}

		void cmbScriptingCommand_TextChanged(object sender, EventArgs e)
		{
			this.SetOKButtonEnabled();
			if (this.fCreateNew && !this.fDisplayTextEdited && this.cmbScriptingCommand.SelectedIndex != -1)
			{
				this.tbDisplayText.Text = this.cmbScriptingCommand.Items[this.cmbScriptingCommand.SelectedIndex].ToString();
			}
			if (!string.IsNullOrEmpty(this.cmbScriptingCommand.Text))
			{
				this.toolTip1.SetToolTip(this.llScriptingComnmnads, Resources_String.SiteURL_commands + "#" + this.cmbScriptingCommand.Text);
			}
		}

		void cmbFileAction_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (CommandEditorForm.IndexToType(this.cmbType.SelectedIndex) == CommandType.File)
			{
				this.tbFileVerb.Enabled = (this.cmbFileAction.SelectedIndex == 5);
			}
		}

		void btnTokenForArgs_Click(object sender, EventArgs e)
		{
			this.ShowMenuForTokenButton(this.ScriptingArgumentTextBoxes[Array.IndexOf<Button>(this.ScriptingArgumentButtons, (Button)sender)], sender);
		}

		void llScriptingComnmnads_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			try
			{
				string str = string.Empty;
				if (!string.IsNullOrEmpty(this.cmbScriptingCommand.Text))
				{
					str = "#" + this.cmbScriptingCommand.Text;
				}
				Process.Start(Resources_String.SiteURL_commands + str);
			}
			catch
			{
			}
		}

		void tbDisplayText_KeyPress(object sender, KeyPressEventArgs e)
		{
			this.fDisplayTextEdited = true;
		}

		void btnCommandFinder_Click(object sender, EventArgs e)
		{
		}

		CommandEditorForm parentForm;

		CommandButtonInfo originalInfo;

		CommandButtonInfo temporaryInfo;

		Func<BuiltinCommandID, bool> forbiddenBuiltinDuplicationCheckHandler;

		Func<Keys, CommandButtonInfo, Dictionary<int, KeyboardShortcutItem>, List<KeyboardShortcutItem>, bool> overwriteKeyShortcutHandler;

		bool fSuppressFilePathTextChanged;

		bool fSuppressIconResourceTextChanged;

		bool fStandAlone;

		bool fCreateNew;

		bool fRoot;

		bool fDisplayTextEdited;

		Dictionary<int, KeyboardShortcutItem> keyItemsSubsetClone;

		Dictionary<int, KeyboardShortcutItem> keyItemsSubsetOriginal;

		const string KEYDISPLAYSTR_NA = "";

		List<KeyboardShortcutItem> sessionCanceler = new List<KeyboardShortcutItem>();

		List<KeyboardShortcutItem> overwrittenKeysInNode = new List<KeyboardShortcutItem>();

		List<CommandButtonInfo> removedKeysInNode = new List<CommandButtonInfo>();

		static ScriptingCommand[] ScriptingCommandSubSet = (from sc in Enum.GetValues(typeof(ScriptingCommand)).OfType<ScriptingCommand>()
		where sc < ScriptingCommand.HIDDENCOMMAND_FIRST || ScriptingCommand.HIDDENCOMMAND_LAST < sc
		select sc).ToArray<ScriptingCommand>();

		TextBox[] ScriptingArgumentTextBoxes;

		Button[] ScriptingArgumentButtons;

		ContextMenuStripEx contextMenuTokens;

		Font fntBold;

		sealed class TupleInfoBitmap
		{
			public static CommandEditorForm.TupleInfoBitmap Create(CommandButtonInfo cbi, Bitmap bmp = null)
			{
				return new CommandEditorForm.TupleInfoBitmap
				{
					Info = cbi,
					Bitmap = bmp
				};
			}

			public CommandButtonInfo Info { get; set; }

			public Bitmap Bitmap { get; set; }
		}
	}
}
