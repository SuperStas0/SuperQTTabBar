using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class FileRenameDialog : Form
	{
		public FileRenameDialog(FileOperationProxy fileOperationProxy, IntPtr hwndParent)
		{
			this.DoubleBuffered = true;
			this.fileRenamer = new FileRenamer(fileOperationProxy, this);
			this.InitializeComponent();
			this.comboBoxReminder.Add(this.cmbFind);
			this.comboBoxReminder.Add(this.cmbReplaceWith);
			this.comboBoxReminder.Add(this.cmbListFind);
			this.tabPage1.Command += this.tabPages_Command;
			this.tabPage2.Command += this.tabPages_Command;
			if (QEnvironment.IsWindows10AndLater)
			{
				this.BackColor = SystemColors.Window;
				this.menuStrip.BackColor = SystemColors.Window;
				this.splitContainer.BackColor = SystemColors.Window;
			}
			this.Localize();
			this.BuildAutoCompleteSources();
			base.ActiveControl = this.cmbFind;
			this.LoadSettings();
			WindowUtil.GetFormStartBounds(this, "FileRenamerBounds", false);
			WindowUtil.GetColumnWidths(this.lvResult.Columns, "FileRenamerColumns");
			WindowUtil.GetColumnOrder(this.lvResult.Columns, "FileRenamerColumnDisplayIndex");
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
			{
				if (registryKey != null)
				{
					this.splitContainer.SplitterDistance = RegistryUtil.GetValueSafe<int>(registryKey, "FileRenamerSplitDistance", this.splitContainer.SplitterDistance);
				}
			}
			this.InitializeListView();
			base.ActiveControl = this.cmbFind;
		}

		void OnDispose()
		{
			if (this.bmpDummy != null)
			{
				this.bmpDummy.Dispose();
				this.bmpDummy = null;
			}
			if (this.contextMenuForItem != null)
			{
				this.contextMenuForItem.Dispose();
				this.contextMenuForItem = null;
			}
		}

		public void Show(IWin32Window window, string path, bool fSelection, TargetView ownerView = TargetView.None)
		{
			if (base.WindowState == FormWindowState.Minimized)
			{
				base.WindowState = FormWindowState.Normal;
			}
			this.OwnerExplorer = window;
			this.OwnerView = ownerView;
			base.ActiveControl = this.cmbFind;
			this.Cursor = null;
			if ((!string.IsNullOrEmpty(path) && path != this.fileRenamer.Path) || fSelection || this.rbScopeSelection.Checked)
			{
				this.lvResult.VirtualListSize = 0;
				this.cmbFind.Text = string.Empty;
				this.cmbReplaceWith.Text = string.Empty;
			}
			this.splitContainer.Enabled = true;
			this.fileRenamer.Path = path;
			this.pathLabel.Text = path;
			this.UpdateWindowText();
			this.rbScopeSelection.Enabled = true;
			this.rbListScopeSelection.Enabled = true;
			if (fSelection)
			{
				this.rbScopeSelection.Checked = true;
			}
			else
			{
				this.rbScopeAll.Checked = true;
			}
			base.Show();
			base.Activate();
			this.InitializeResult(path);
		}

		void UpdateWindowText()
		{
			this.Text = StringResources.Dialogs.FileRenamer[0] + " - " + this.fileRenamer.Path;
		}

		void InitializeListView()
		{
			int num = 0;
			bool flag = true;
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile", false, false))
				{
					if (registryKey != null)
					{
						num = RegistryUtil.GetValueSafe<int>(registryKey, "FileRenamerSelectedColumn", 0);
						if (num < 0 || this.lvResult.Columns.Count - 1 < num)
						{
							num = 0;
						}
						flag = (RegistryUtil.GetValueSafe<int>(registryKey, "FileRenamerSelectedColumnAscending", 1) == 1);
					}
				}
			}
			catch (Exception)
			{
			}
			if (num != 0 || !flag)
			{
				ComparableObject<FileRenameTargetInfo>.SetSort(num);
				if (num != 0 && !flag)
				{
					ComparableObject<FileRenameTargetInfo>.SetSort(num);
				}
			}
			CompatibleView compatibleView = new CompatibleView(this.lvResult.Handle);
			compatibleView.SelectedColumn = num;
			compatibleView.SetSortIcon(num, flag ? SortOrder.Ascending : SortOrder.Descending);
			compatibleView.SetBackColor(ColorTranslator.ToWin32(SystemColors.Window), ColorTranslator.ToWin32(Color.FromArgb(244, 248, 253)));
			this.lvResult.SmallImageList = Graphic.ImageList;
		}

		public IWin32Window OwnerExplorer { get; set; }

		public TargetView OwnerView
		{
			get
			{
				return this.fileRenamer.TargetView;
			}
			set
			{
				this.fileRenamer.TargetView = value;
			}
		}

		void UpdateResult()
		{
			this.UpdateWindowText();
			string value = (this.CurrentMode == FileRenameMode.Replace) ? this.cmbFind.Text : this.cmbListFind.Text;
			if (this.CurrentMode != FileRenameMode.List && string.IsNullOrEmpty(value))
			{
				this.statusLabel.Text = string.Empty;
				this.btnReplace.Enabled = false;
				this.btnListRename.Enabled = false;
				this.currentFound = 0;
				this.InitializeResult(this.fileRenamer.Path);
				return;
			}
			this.Cursor = Cursors.WaitCursor;
			this.statusLabel.Text = StringResources.Dialogs.FileRenamer[21];
			this.fileRenamer.FetchTargets(this.CreateCommand());
		}

		void fetchCallback(FileRenameCommand command)
		{
			if (base.IsHandleCreated && !base.IsDisposed && !base.Disposing && !command.Canceled)
			{
				base.Invoke(new Action(delegate()
				{
					if (command.FetchedItems == null)
					{
						if (command.Regex == null)
						{
							if (this.CurrentMode == FileRenameMode.Replace)
							{
								this.cmbFind.ForeColor = Color.Red;
							}
							else
							{
								this.cmbListFind.ForeColor = Color.Red;
							}
							this.statusLabel.Text = StringResources.Dialogs.FileRenamer[59];
						}
						else
						{
							this.statusLabel.Text = "Error.";
							this.currentFound = 0;
							this.InitializeResult(this.fileRenamer.Path);
						}
						this.btnListRename.Enabled = (this.btnReplace.Enabled = false);
					}
					else
					{
						this.ClearResult();
						this.DataSource = new List<FileRenameTargetInfo>(command.FetchedItems.Concat(command.UnfetchedItems));
						if ((!command.Subfolder || !command.Consecutive || !command.ConsecutivePerFolder) && command.Mode != FileRenameMode.List)
						{
							this.DataSource.StableSort<FileRenameTargetInfo>();
							int start = command.Start;
							foreach (FileRenameTargetInfo fileRenameTargetInfo in this.DataSource)
							{
								if (!fileRenameTargetInfo.Excluded)
								{
									fileRenameTargetInfo.NewName = FileRenamer.CreateSubstitutedName(fileRenameTargetInfo.Name, command, ref start);
									fileRenameTargetInfo.Invalid = !PathString.IsValidFileName(fileRenameTargetInfo.NewName);
								}
							}
						}
						this.currentFound = command.FetchedItems.Count((FileRenameTargetInfo fti) => !fti.Skipped);
						this.cmbFind.ForeColor = (this.cmbListFind.ForeColor = SystemColors.WindowText);
						if (command.FetchedItems.Any((FileRenameTargetInfo fti) => fti.Invalid))
						{
							this.statusLabel.Text = StringResources.Dialogs.FileRenamer[82];
							this.btnListRename.Enabled = false;
							this.btnReplace.Enabled = false;
						}
						else
						{
							this.statusLabel.Text = StringResources.PluralizeWithFormat(StringResources.Global._Global[0], this.currentFound);
							Control control = this.btnListRename;
							bool enabled;
							if (this.CurrentMode == FileRenameMode.List && this.currentFound > 0)
							{
								enabled = (command.FetchedItems.Find((FileRenameTargetInfo fti) => PathString.IsValidFileName(fti.NewName)) != null);
							}
							else
							{
								enabled = false;
							}
							control.Enabled = enabled;
							Control control2 = this.btnReplace;
							bool enabled2;
							if (this.CurrentMode == FileRenameMode.Replace && this.currentFound > 0)
							{
								enabled2 = (command.FetchedItems.Find((FileRenameTargetInfo fti) => PathString.IsValidFileName(fti.NewName)) != null);
							}
							else
							{
								enabled2 = false;
							}
							control2.Enabled = enabled2;
						}
						this.UpdateListView();
					}
					this.Cursor = null;
				}));
			}
		}

		void ClearResult()
		{
			this.lvResult.VirtualListSize = 0;
			this.DataSource.Clear();
			this.VirtualItemCache.Clear();
		}

		void UpdateListView()
		{
			this.lvResult.BeginUpdate();
			this.lvResult.VirtualListSize = this.DataSource.Count;
			if (this.DataSource.Count > 0)
			{
				this.clmnWriteTime.AutoResize(ColumnHeaderAutoResizeStyle.ColumnContent);
				this.clmnCreateTime.AutoResize(ColumnHeaderAutoResizeStyle.ColumnContent);
			}
			this.lvResult.EndUpdate();
		}

		void OnComboBoxChanged()
		{
			if (this.timerTextUpdate == null)
			{
				this.timerTextUpdate = new System.Windows.Forms.Timer(this.components);
				this.timerTextUpdate.Interval = 150;
				this.timerTextUpdate.Tick += this.timerTextUpdate_Tick;
			}
			this.timerTextUpdate.Restart();
		}

		void InitializeResult(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				FileRenameMode mode = this.CurrentMode;
				bool scope = this.ScopeSelection;
				FileRenameCommand command = this.CreateCommand();
				command.CreateRegex();
				Task.Factory.StartNew<List<FileRenameTargetInfo>>(delegate()
				{
					List<FileRenameTargetInfo> list = new List<FileRenameTargetInfo>();
					foreach (FileSystemInfo fileSystemInfo in this.fileRenamer.CreateCurrentSources(scope))
					{
						if (mode == FileRenameMode.List || FileRenamer.IsTarget(fileSystemInfo, command.Targets))
						{
							list.Add(new FileRenameTargetInfo(fileSystemInfo)
							{
								Filtered = (command.UseRegex && command.Regex != null && !command.Regex.IsMatch(fileSystemInfo.Name)),
								Excluded = true
							});
						}
					}
					list.StableSort<FileRenameTargetInfo>();
					return list;
				}).ContinueWith(delegate(Task<List<FileRenameTargetInfo>> t)
				{
					if (t.Exception == null)
					{
						base.Invoke(new Action(delegate()
						{
							this.lvResult.VirtualListSize = 0;
							this.VirtualItemCache.Clear();
							this.DataSource = t.Result;
							this.UpdateListView();
						}));
					}
				});
				return;
			}
			this.ClearResult();
		}

		void NotifyViews()
		{
		}

		void Perform()
		{
			this.resultStatusLabel.Text = string.Empty;
			this.statusLabel.Text = StringResources.Dialogs.FileRenamer[22];
			this.statusStrip.Refresh();
			FileRenameCommand fileRenameCommand = this.CreateCommand();
			bool flag;
			if (fileRenameCommand.Mode == FileRenameMode.Replace)
			{
				if (fileRenameCommand.Consecutive && !fileRenameCommand.ConsecutivePerFolder && fileRenameCommand.Subfolder)
				{
					Dictionary<string, FileRenameTargetInfo> dictionary = new Dictionary<string, FileRenameTargetInfo>();
					foreach (FileRenameTargetInfo fileRenameTargetInfo in this.DataSource)
					{
						dictionary[fileRenameTargetInfo.Path] = fileRenameTargetInfo;
					}
					flag = this.fileRenamer.RenameSequential(dictionary, fileRenameCommand);
				}
				else
				{
					flag = this.fileRenamer.Rename(fileRenameCommand);
				}
			}
			else
			{
				flag = this.fileRenamer.RenameByList(fileRenameCommand);
			}
			if (flag)
			{
				if (this.fileRenamer.Failure > 0L)
				{
					this.resultStatusLabel.Text = string.Format(StringResources.Dialogs.FileRenamer[24], this.fileRenamer.Success, this.fileRenamer.Failure);
				}
				else
				{
					this.resultStatusLabel.Text = string.Format(StringResources.Dialogs.FileRenamer[23], this.fileRenamer.Success);
				}
				ToolStripStatusLabel toolStripStatusLabel = this.resultStatusLabel;
				toolStripStatusLabel.Text += ((this.fileRenamer.Skipped > 0L) ? (", Skipped: " + this.fileRenamer.Skipped.ToString()) : string.Empty);
				this.ClearResult();
				this.UpdateResult();
				this.NotifyViews();
			}
			else
			{
				SystemSounds.Hand.Play2();
				this.resultStatusLabel.Text = string.Empty;
			}
			this.UpdateAutoCompleteSources();
		}

		void LoadSettings()
		{
			if (Config.Bool(Scts.FileRenamerSelection))
			{
				this.rbScopeSelection.Checked = true;
			}
			else
			{
				this.rbScopeAll.Checked = true;
			}
			this.chbCase.Checked = Config.Bool(Scts.FileRenamerCaseSensitive);
			this.chbRegEx.Checked = Config.Bool(Scts.FileRenamerRegex);
			this.chbSubDir.Checked = Config.Bool(Scts.FileRenamerSubdirectory);
			this.nudSubDir.Value = Config.FileRenameDepth;
			int num = Config.Get(Scts.FileRenamerCollision);
			if (num != 1)
			{
				if (num != 2)
				{
					this.rbCollisionConfirm.Checked = true;
				}
				else
				{
					this.rbCollisionKeepNewer.Checked = true;
				}
			}
			else
			{
				this.rbCollisionRename.Checked = true;
			}
			this.cmbTarget.SetSelectedIndexSafe(Config.Get(Scts.FileRenamerTargets));
			this.cgbNumber.Checked = Config.Bool(Scts.FileRenamerConsecutive);
			this.chbResetNumInFolder.Checked = !Config.Bool(Scts.FileRenamerConsecutiveNoPerFolder);
			this.nudStart.Value = Config.FileRenameStartNum;
			this.nudIncrement.Value = Config.FileRenameIncrmnt;
			this.tsmiFollowNav.Checked = Config.Bool(Scts.FileRenamerFollowNavigation);
			this.tsmiTopMost.Checked = Config.Bool(Scts.FileRenamerTopMost);
			base.TopMost = this.tsmiTopMost.Checked;
			this.chbListCase.Checked = Config.Bool(Scts.FileRenamerListCaseSensitive);
			this.chbListPreserveExt.Checked = Config.Bool(Scts.FileRenamerListPreserveExt);
			this.chbListRegex.Checked = Config.Bool(Scts.FileRenamerListRegex);
			this.rbListScopeSelection.Checked = Config.Bool(Scts.FileRenamerListSelection);
			if (this.cgbNumber.Checked)
			{
				this.btnReplaceRegexSample.Enabled = true;
			}
		}

		void SaveSettings()
		{
			WindowUtil.SetFormStartBounds(this, "FileRenamerBounds");
			WindowUtil.SetColumnWidths(this.lvResult.Columns, "FileRenamerColumns");
			WindowUtil.SetColumnOrder(this.lvResult.Columns, "FileRenamerColumnDisplayIndex");
			Config.Set(Scts.FileRenamerCaseSensitive, this.chbCase.Checked);
			Config.Set(Scts.FileRenamerRegex, this.chbRegEx.Checked);
			Config.Set(Scts.FileRenamerSubdirectory, this.chbSubDir.Checked);
			Config.Set(Scts.FileRenamerSelection, this.rbScopeSelection.Checked);
			Config.FileRenameDepth = (int)this.nudSubDir.Value;
			if (this.rbCollisionRename.Checked)
			{
				Config.Set(Scts.FileRenamerCollision, 1);
			}
			else if (this.rbCollisionKeepNewer.Checked)
			{
				Config.Set(Scts.FileRenamerCollision, 2);
			}
			else
			{
				Config.Set(Scts.FileRenamerCollision, 0);
			}
			Config.Set(Scts.FileRenamerTargets, this.cmbTarget.SelectedIndex);
			Config.Set(Scts.FileRenamerConsecutive, this.cgbNumber.Checked);
			Config.Set(Scts.FileRenamerConsecutiveNoPerFolder, !this.chbResetNumInFolder.Checked);
			Config.FileRenameStartNum = (int)this.nudStart.Value;
			Config.FileRenameIncrmnt = (int)this.nudIncrement.Value;
			Config.Set(Scts.FileRenamerListCaseSensitive, this.chbListCase.Checked);
			Config.Set(Scts.FileRenamerListPreserveExt, this.chbListPreserveExt.Checked);
			Config.Set(Scts.FileRenamerListRegex, this.chbListRegex.Checked);
			Config.Set(Scts.FileRenamerListSelection, this.rbListScopeSelection.Checked);
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
				{
					registryKey.SetValue("FileRenamerDepth", Config.FileRenameDepth);
					registryKey.SetValue("FileRenamerNumStart", Config.FileRenameStartNum);
					registryKey.SetValue("FileRenamerNumIncrement", Config.FileRenameIncrmnt);
					Config.Save(registryKey);
				}
				using (RegistryKey registryKey2 = RegistryUtil.OpenUserRoot("Volatile", true, true))
				{
					registryKey2.SetValue("FileRenamerSplitDistance", this.splitContainer.SplitterDistance);
					Tuple<int, bool> sort = ComparableObject<FileRenameTargetInfo>.GetSort();
					registryKey2.SetValue("FileRenamerSelectedColumn", sort.Item1);
					registryKey2.SetValue("FileRenamerSelectedColumnAscending", sort.Item2 ? 1 : 0);
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		FileRenameCommand CreateCommand()
		{
			if (this.CurrentMode == FileRenameMode.Replace)
			{
				FileRenameTargets targets = this.Targets;
				return new FileRenameCommand(FileRenameMode.Replace)
				{
					FindString = this.cmbFind.Text,
					ReplaceString = this.cmbReplaceWith.Text,
					CaseSensitive = this.chbCase.Checked,
					UseRegex = this.chbRegEx.Checked,
					SelectionScope = this.rbScopeSelection.Checked,
					Subfolder = this.chbSubDir.Checked,
					Depth = (int)this.nudSubDir.Value,
					Targets = targets,
					Collision = (this.rbCollisionRename.Checked ? FileOperationCollision.Rename : (this.rbCollisionKeepNewer.Checked ? FileOperationCollision.KeepNewer : FileOperationCollision.Confirm)),
					Consecutive = this.cgbNumber.Checked,
					ConsecutivePerFolder = this.chbResetNumInFolder.Checked,
					Start = (int)this.nudStart.Value,
					Increment = (int)this.nudIncrement.Value,
					FetchCallback = new Action<FileRenameCommand>(this.fetchCallback)
				};
			}
			return new FileRenameCommand(FileRenameMode.List)
			{
				FindString = this.cmbListFind.Text,
				CaseSensitive = this.chbListCase.Checked,
				UseRegex = this.chbListRegex.Checked,
				SelectionScope = this.rbListScopeSelection.Checked,
				Collision = FileOperationCollision.Confirm,
				Names = this.MakeNameList(),
				FetchCallback = new Action<FileRenameCommand>(this.fetchCallback),
				PreserveExt = this.chbListPreserveExt.Checked
			};
		}

		FileRenameTargets Targets
		{
			get
			{
				if (this.cmbTarget.SelectedIndex == 0)
				{
					return FileRenameTargets.Folder | FileRenameTargets.File;
				}
				if (this.cmbTarget.SelectedIndex != 1)
				{
					return FileRenameTargets.File;
				}
				return FileRenameTargets.Folder;
			}
		}

		bool ScopeSelection
		{
			get
			{
				if (this.CurrentMode != FileRenameMode.Replace)
				{
					return this.rbListScopeSelection.Checked;
				}
				return this.rbScopeSelection.Checked;
			}
		}

		FileRenameMode CurrentMode
		{
			get
			{
				if (this.tabControl.SelectedIndex != 0)
				{
					return FileRenameMode.List;
				}
				return FileRenameMode.Replace;
			}
		}

		List<string> MakeNameList()
		{
			if (this.tbNameList.TextLength == 0)
			{
				return new List<string>();
			}
			return new List<string>(this.tbNameList.Text.Split("\r\n".AsArray<string>(), StringSplitOptions.None));
		}

		void BuildAutoCompleteSources()
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\AutoCompleteSource", false, false))
			{
				if (registryKey != null)
				{
					using (RegistryKey registryKey2 = registryKey.OpenSubKey("FileRenamerFind"))
					{
						if (registryKey2 != null)
						{
							foreach (string name in registryKey2.GetValueNames())
							{
								string text = registryKey2.GetValue(name) as string;
								if (!string.IsNullOrEmpty(text))
								{
									this.cmbFind.Items.Add(text);
									this.cmbListFind.Items.Add(text);
								}
							}
						}
					}
					using (RegistryKey registryKey3 = registryKey.OpenSubKey("FileRenamerReplace"))
					{
						if (registryKey3 != null)
						{
							foreach (string name2 in registryKey3.GetValueNames())
							{
								string text2 = registryKey3.GetValue(name2) as string;
								if (!string.IsNullOrEmpty(text2))
								{
									this.cmbReplaceWith.Items.Add(text2);
								}
							}
						}
					}
				}
			}
		}

		void UpdateAutoCompleteSources()
		{
			string text = (this.CurrentMode == FileRenameMode.Replace) ? this.cmbFind.Text : this.cmbListFind.Text;
			string text2 = this.cmbReplaceWith.Text;
			this.fSuppressTextChange = true;
			try
			{
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\AutoCompleteSource", true, true))
				{
					if (!string.IsNullOrEmpty(text))
					{
						if (-1 == this.cmbFind.Items.IndexOf(text))
						{
							this.cmbFind.Items.Insert(0, text);
							if (this.cmbFind.Items.Count > 64)
							{
								this.cmbFind.Items.RemoveAt(this.cmbFind.Items.Count - 1);
							}
						}
						else
						{
							this.cmbFind.Items.Remove(text);
							this.cmbFind.Items.Insert(0, text);
							this.cmbFind.Text = text;
						}
						if (-1 == this.cmbListFind.Items.IndexOf(text))
						{
							this.cmbListFind.Items.Insert(0, text);
							if (this.cmbListFind.Items.Count > 64)
							{
								this.cmbListFind.Items.RemoveAt(this.cmbListFind.Items.Count - 1);
							}
						}
						else
						{
							this.cmbListFind.Items.Remove(text);
							this.cmbListFind.Items.Insert(0, text);
							this.cmbListFind.Text = text;
						}
						if (registryKey != null)
						{
							using (RegistryKey registryKey2 = registryKey.CreateSubKey("FileRenamerFind"))
							{
								if (registryKey2 != null)
								{
									registryKey2.DeleteAllValues();
									int num = 0;
									foreach (object obj in this.cmbFind.Items)
									{
										registryKey2.SetValue(num++.ToString(), obj.ToString());
									}
								}
							}
						}
					}
					if (!string.IsNullOrEmpty(text2))
					{
						if (-1 == this.cmbReplaceWith.Items.IndexOf(text2))
						{
							this.cmbReplaceWith.Items.Insert(0, text2);
							if (this.cmbReplaceWith.Items.Count > 64)
							{
								this.cmbReplaceWith.Items.RemoveAt(this.cmbReplaceWith.Items.Count - 1);
							}
						}
						else
						{
							this.cmbReplaceWith.Items.Remove(text2);
							this.cmbReplaceWith.Items.Insert(0, text2);
							this.cmbReplaceWith.Text = text2;
						}
						if (registryKey != null)
						{
							using (RegistryKey registryKey3 = registryKey.CreateSubKey("FileRenamerReplace"))
							{
								if (registryKey3 != null)
								{
									registryKey3.DeleteAllValues();
									int num2 = 0;
									foreach (object obj2 in this.cmbReplaceWith.Items)
									{
										registryKey3.SetValue(num2++.ToString(), obj2.ToString());
									}
								}
							}
						}
					}
				}
			}
			finally
			{
				this.fSuppressTextChange = false;
			}
		}

		void tabPages_Command(ref Message m)
		{
			if (MCR.HIWORD(m.WParam) == 10 && this.comboBoxReminder.Exist(m.LParam))
			{
				int i = (int)PInvoke.SendMessage(m.LParam, 320, IntPtr.Zero, IntPtr.Zero);
				int start = MCR.LOWORD(i);
				int end = MCR.HIWORD(i);
				this.comboBoxReminder.Set(m.LParam, start, end);
			}
		}

		public void NotifyNavigation(byte[] idl, TargetView view, bool fForce = false)
		{
			if (view == TargetView.None)
			{
				this.OwnerView = view;
				this.rbScopeAll.Checked = true;
				this.rbListScopeAll.Checked = true;
				this.rbScopeSelection.Enabled = false;
				this.rbListScopeSelection.Enabled = false;
			}
			if (view == this.OwnerView && (fForce || Config.Bool(Scts.FileRenamerFollowNavigation)))
			{
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					if (shellItem.HasPath && shellItem.IsFileSystem)
					{
						this.fileRenamer.Path = (this.pathLabel.Text = shellItem.Path);
						this.splitContainer.Enabled = true;
						this.UpdateResult();
					}
					else
					{
						this.fileRenamer.Path = (this.pathLabel.Text = string.Empty);
						this.ClearResult();
						this.pathLabel.Text = string.Empty;
						this.splitContainer.Enabled = false;
						this.Text = StringResources.Dialogs.FileRenamer[0];
					}
				}
			}
		}

		public void NotifySelectionChange(TargetView view)
		{
			if (view == this.OwnerView && ((this.CurrentMode == FileRenameMode.Replace && this.rbScopeSelection.Checked) || (this.CurrentMode == FileRenameMode.List && this.rbListScopeSelection.Checked)))
			{
				this.UpdateResult();
			}
		}

		void Localize()
		{
			this.Font = Graphic.CreateDefaultFont();
			this.Text = StringResources.Dialogs.FileRenamer[0];
			this.lblCurrentFolder.Text = StringResources.Dialogs.FileRenamer[1];
			this.lblFind.Text = StringResources.Dialogs.FileRenamer[2];
			this.lblReplaceWith.Text = StringResources.Dialogs.FileRenamer[3];
			this.gbOptions.Text = StringResources.Dialogs.FileRenamer[4];
			this.gbListOptions.Text = StringResources.Dialogs.FileRenamer[4];
			this.gbScope.Text = StringResources.Dialogs.FileRenamer[5];
			this.gbListScope.Text = StringResources.Dialogs.FileRenamer[5];
			this.chbCase.Text = StringResources.Dialogs.FileRenamer[6];
			this.chbListCase.Text = StringResources.Dialogs.FileRenamer[6];
			this.chbRegEx.Text = StringResources.Dialogs.FileRenamer[7];
			this.chbListRegex.Text = StringResources.Dialogs.FileRenamer[7];
			this.chbSubDir.Text = StringResources.Dialogs.FileRenamer[8];
			this.lblSubDir.Text = StringResources.Dialogs.FileRenamer[9];
			this.rbScopeAll.Text = StringResources.Dialogs.FileRenamer[10];
			this.rbListScopeAll.Text = StringResources.Dialogs.FileRenamer[10];
			this.rbScopeSelection.Text = StringResources.Dialogs.FileRenamer[11];
			this.rbListScopeSelection.Text = StringResources.Dialogs.FileRenamer[11];
			this.gbTarget.Text = StringResources.Dialogs.FileRenamer[12];
			ComboBox.ObjectCollection items = this.cmbTarget.Items;
			object[] items2 = new string[]
			{
				StringResources.Dialogs.FileRenamer[13],
				StringResources.Dialogs.FileRenamer[14],
				StringResources.Dialogs.FileRenamer[15]
			};
			items.AddRange(items2);
			this.gbCollision.Text = StringResources.Dialogs.FileRenamer[16];
			this.rbCollisionConfirm.Text = StringResources.Dialogs.FileRenamer[17];
			this.rbCollisionRename.Text = StringResources.Dialogs.FileRenamer[18];
			this.rbCollisionKeepNewer.Text = StringResources.Dialogs.FileRenamer[19];
			this.toolTip.SetToolTip(this.nudSubDir, StringResources.Dialogs.FileRenamer[20]);
			this.cgbNumber.Text = StringResources.Dialogs.FileRenamer[52];
			this.lblConsecutiveStart.Text = StringResources.Dialogs.FileRenamer[53];
			this.lblConsecutiveDiff.Text = StringResources.Dialogs.FileRenamer[54];
			this.chbResetNumInFolder.Text = StringResources.Dialogs.FileRenamer[55];
			this.clmnOldName.Text = StringResources.Dialogs.FileRenamer[60];
			this.clmnNewName.Text = StringResources.Dialogs.FileRenamer[61];
			this.clmnFolder.Text = StringResources.Dialogs.FileRenamer[62];
			this.clmnWriteTime.Text = StringResources.Dialogs.FileRenamer[63];
			this.clmnCreateTime.Text = StringResources.Dialogs.FileRenamer[64];
			this.clmnSize.Text = StringResources.Dialogs.FileRenamer[65];
			this.clmnType.Text = StringResources.Dialogs.FileRenamer[66];
			this.btnReplace.Text = StringResources.Dialogs.FileRenamer[67];
			this.btnListRename.Text = StringResources.Dialogs.FileRenamer[67];
			this.btnCancel.Text = StringResources.Dialogs.Buttons[1];
			this.btnListCancel.Text = StringResources.Dialogs.Buttons[1];
			this.tsmiFile.Text = StringResources.Dialogs.FileRenamer[68];
			this.tsmiOptions.Text = StringResources.Dialogs.FileRenamer[69];
			this.tsmiUndo.Text = StringResources.Dialogs.Buttons[15];
			this.tsmiFollowNav.Text = StringResources.Dialogs.FileRenamer[70];
			this.tsmiTopMost.Text = StringResources.Dialogs.FileRenamer[71];
			this.tsmiOpen.Text = StringResources.Dialogs.FileRenamer[72];
			this.tsmiClose.Text = StringResources.Dialogs.FileRenamer[73];
			this.tsmiPresets.Text = StringResources.Dialogs.FileRenamer[74];
			this.tsmiChangeExtByBatch.Text = StringResources.Dialogs.FileRenamer[75];
			this.tsmiChangeExtByBatchAll.Text = StringResources.Dialogs.FileRenamer[76];
			this.tsmiToLower.Text = StringResources.Dialogs.FileRenamer[93];
			this.tsmiToUpper.Text = StringResources.Dialogs.FileRenamer[94];
			this.tsmiPascal.Text = StringResources.Dialogs.FileRenamer[95];
			this.tabPage1.Text = StringResources.Dialogs.FileRenamer[77];
			this.tabPage2.Text = StringResources.Dialogs.FileRenamer[78];
			this.lblListFind.Text = StringResources.Dialogs.FileRenamer[79];
			this.lblNameList.Text = StringResources.Dialogs.FileRenamer[80];
			this.chbListPreserveExt.Text = StringResources.Dialogs.FileRenamer[81];
		}

		void FileRenameDialog_FormClosing(object sender, FormClosingEventArgs e)
		{
			this.fileRenamer.Cancel();
			this.SaveSettings();
			e.Cancel = true;
			base.Hide();
		}

		void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.UpdateResult();
			int selectedIndex = this.tabControl.SelectedIndex;
			if (selectedIndex == 0)
			{
				base.AcceptButton = this.btnReplace;
				return;
			}
			if (selectedIndex != 1)
			{
				return;
			}
			base.AcceptButton = this.btnListRename;
		}

		void btnReplace_Click(object sender, EventArgs e)
		{
			this.Perform();
		}

		void btnCancel_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		void btnFindRegexSample_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			this.InitializeContextMenu(true);
			this.contextMenuRegex.Show(button, new Point(0, button.Height));
		}

		void btnReplaceRegexSample_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			this.InitializeContextMenu(false);
			this.contextMenuRegex.Show(button, new Point(0, button.Height));
		}

		void cmbFind_TextChanged(object sender, EventArgs e)
		{
			if (!this.fSuppressTextChange && !this.fProcessingPreset)
			{
				this.OnComboBoxChanged();
			}
		}

		void cmbReplaceWith_TextChanged(object sender, EventArgs e)
		{
			if (!this.fSuppressTextChange && !this.fProcessingPreset)
			{
				this.OnComboBoxChanged();
			}
		}

		void timerTextUpdate_Tick(object sender, EventArgs e)
		{
			this.timerTextUpdate.Stop();
			this.resultStatusLabel.Text = string.Empty;
			this.UpdateResult();
		}

		void comboBoxes_KeyDown(object sender, KeyEventArgs e)
		{
		}

		void tbNameList_TextChanged(object sender, EventArgs e)
		{
			foreach (string text in this.tbNameList.Lines)
			{
				if (text.Length > 0 && !PathString.IsValidFileName(text))
				{
					this.btnListRename.Enabled = false;
					this.statusLabel.Text = StringResources.Dialogs.FileRenamer[82];
					break;
				}
			}
			this.UpdateResult();
		}

		void tbNameList_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyData == (Keys)131137)
			{
				this.tbNameList.SelectAll();
				e.Handled = true;
			}
		}

		void rbScopeAll_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateResult();
		}

		void chbCase_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.fProcessingPreset)
			{
				this.UpdateResult();
			}
		}

		void chbRegEx_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.fProcessingPreset)
			{
				bool @checked = ((CheckBox)sender).Checked;
				this.UpdateResult();
				if ((CheckBox)sender == this.chbRegEx)
				{
					this.btnFindRegexSample.Enabled = @checked;
					this.btnReplaceRegexSample.Enabled = (@checked || this.cgbNumber.Checked);
					return;
				}
				this.btnListFindRegexSample.Enabled = @checked;
				this.btnListReplaceRegexSample.Enabled = @checked;
			}
		}

		void cgbNumber_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateResult();
			this.btnReplaceRegexSample.Enabled = (this.chbRegEx.Checked || this.cgbNumber.Checked);
		}

		void chbResetNumInFolder_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateResult();
		}

		void nuds_ValueChanged(object sender, EventArgs e)
		{
			if (sender != this.nudSubDir || this.chbSubDir.Checked)
			{
				this.UpdateResult();
			}
		}

		void cmbTarget_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!this.fProcessingPreset)
			{
				this.UpdateResult();
			}
		}

		void chbSubDir_CheckedChanged(object sender, EventArgs e)
		{
			this.lblSubDir.Enabled = (this.nudSubDir.Enabled = this.chbSubDir.Checked);
			this.UpdateResult();
		}

		void chbPreserveExt_CheckedChanged(object sender, EventArgs e)
		{
			this.UpdateResult();
		}

		void InitializeContextMenu(bool fFind)
		{
			if (this.contextMenuRegex == null)
			{
				this.contextMenuRegex = new ContextMenuStripEx(this.components);
				this.contextMenuRegex.ExpandTabs = true;
				this.contextMenuRegex.UsePrefix = false;
				this.contextMenuRegex.Opening += this.contextMenuRegex_Opening;
				this.contextMenuRegex.ItemClicked += this.contextMenuRegex_ItemClicked;
				this.contextMenuRegex.Items.Add("dummy");
			}
			this.fContextMenuedOnFind = fFind;
		}

		void contextMenuRegex_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			int num = e.ClickedItem.Text.IndexOf("\t");
			if (num == -1)
			{
				return;
			}
			string text = e.ClickedItem.Text.Substring(0, num);
			if (!this.fContextMenuedOnFind && this.CurrentMode == FileRenameMode.List)
			{
				this.tbNameList.Insert(text);
				return;
			}
			try
			{
				ComboBox comboBox = (this.CurrentMode == FileRenameMode.Replace) ? (this.fContextMenuedOnFind ? this.cmbFind : this.cmbReplaceWith) : this.cmbListFind;
				int[] array = this.comboBoxReminder.Get(comboBox);
				int num2 = array[0];
				int num3 = array[1];
				bool flag = num3 - num2 > 0 && num3 < comboBox.Text.Length + 1 && num2 > -1;
				if (text.IndexOf("...") != -1)
				{
					string text2 = flag ? comboBox.Text.Substring(num2, num3 - num2) : string.Empty;
					comboBox.Text = comboBox.Text.Substring(0, num2) + text.Replace("...", text2) + comboBox.Text.Substring(num3);
					comboBox.Focus();
					if (num3 - num2 > 0)
					{
						comboBox.SelectionStart = num2;
						comboBox.SelectionLength = text.Length - 3 + text2.Length;
					}
					else
					{
						comboBox.SelectionStart = num2 + text.Length - 3;
					}
				}
				else
				{
					comboBox.Text = comboBox.Text.Substring(0, array[0]) + text + comboBox.Text.Substring(array[1]);
					comboBox.Focus();
					if (array[1] - array[0] > 0)
					{
						comboBox.SelectionStart = array[0];
						comboBox.SelectionLength = text.Length;
					}
					else
					{
						comboBox.SelectionStart = array[0] + text.Length;
					}
				}
			}
			catch (Exception)
			{
			}
		}

		void contextMenuRegex_Opening(object sender, CancelEventArgs e)
		{
			this.contextMenuRegex.SuspendLayout();
			while (this.contextMenuRegex.Items.Count > 0)
			{
				this.contextMenuRegex.Items[0].Dispose();
			}
			if (this.fContextMenuedOnFind)
			{
				for (int i = 25; i < 42; i++)
				{
					this.contextMenuRegex.Items.Add(new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[i].Replace("\\t", "\t"), null));
					if (i == 40)
					{
						this.contextMenuRegex.Items.Add(new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[88].Replace("\\t", "\t"), null));
					}
				}
			}
			else if (this.CurrentMode == FileRenameMode.Replace)
			{
				bool @checked = this.chbRegEx.Checked;
				for (int j = 42; j < 52; j++)
				{
					if (j != 45)
					{
						ExpandTabToolStripMenuItem expandTabToolStripMenuItem = new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[j].Replace("\\t", "\t"), null);
						expandTabToolStripMenuItem.Enabled = @checked;
						this.contextMenuRegex.Items.Add(expandTabToolStripMenuItem);
					}
				}
				this.contextMenuRegex.Items.Insert(3, new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[86].Replace("\\t", "\t"), null));
				for (int k = 0; k < 3; k++)
				{
					this.contextMenuRegex.Items.Add(new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[89 + k].Replace("\\t", "\t"), null));
				}
				this.contextMenuRegex.Items.Add(new ToolStripSeparatorEx());
				for (int l = 56; l < 59; l++)
				{
					ExpandTabToolStripMenuItem expandTabToolStripMenuItem2 = new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[l].Replace("\\t", "\t"), null);
					expandTabToolStripMenuItem2.Enabled = this.cgbNumber.Checked;
					this.contextMenuRegex.Items.Add(expandTabToolStripMenuItem2);
				}
			}
			else if (this.CurrentMode == FileRenameMode.List)
			{
				bool checked2 = this.chbListRegex.Checked;
				for (int m = 42; m < 46; m++)
				{
					if (m != 45)
					{
						ExpandTabToolStripMenuItem value = new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[m].Replace("\\t", "\t"), null);
						this.contextMenuRegex.Items.Add(value);
					}
				}
				this.contextMenuRegex.Items.Add(new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[86].Replace("\\t", "\t"), null));
				this.contextMenuRegex.Items.Add(new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[87].Replace("\\t", "\t"), null));
				this.contextMenuRegex.Items.Add(new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[47].Replace("\\t", "\t"), null));
				this.contextMenuRegex.Items.Add(new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[83].Replace("\\t", "\t"), null));
				this.contextMenuRegex.Items.Add(new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[84].Replace("\\t", "\t"), null));
				for (int n = 0; n < 3; n++)
				{
					this.contextMenuRegex.Items.Add(new ExpandTabToolStripMenuItem(StringResources.Dialogs.FileRenamer[89 + n].Replace("\\t", "\t"), null));
				}
			}
			this.contextMenuRegex.Items[0].Image = this.bmpDummy;
			this.contextMenuRegex.ResumeLayout();
		}

		void lvResult_ColumnClick(object sender, ColumnClickEventArgs e)
		{
			if (e.Column != 1 || (this.CurrentMode == FileRenameMode.Replace && !this.cgbNumber.Checked))
			{
				bool flag = ComparableObject<FileRenameTargetInfo>.SetSort(e.Column);
				new CompatibleView(this.lvResult.Handle)
				{
					SelectedColumn = e.Column
				}.SetSortIcon(e.Column, flag ? SortOrder.Ascending : SortOrder.Descending);
				if (this.cgbNumber.Checked || this.CurrentMode == FileRenameMode.List)
				{
					this.UpdateResult();
					return;
				}
				this.lvResult.VirtualListSize = 0;
				this.VirtualItemCache.Clear();
				this.DataSource.StableSort<FileRenameTargetInfo>();
				this.UpdateListView();
			}
		}

		void lvResult_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
		{
			try
			{
				if (e.ItemIndex < this.DataSource.Count)
				{
					while (this.VirtualItemCache.Count - 1 < e.ItemIndex)
					{
						this.VirtualItemCache.Add(null);
					}
					QListViewItem qlistViewItem = this.VirtualItemCache[e.ItemIndex];
					if (qlistViewItem == null)
					{
						FileRenameTargetInfo fileRenameTargetInfo = this.DataSource[e.ItemIndex];
						qlistViewItem = new QListViewItem(new string[]
						{
							fileRenameTargetInfo.Name,
							fileRenameTargetInfo.NewName,
							Path.GetDirectoryName(fileRenameTargetInfo.Path),
							fileRenameTargetInfo.Modified.ToString(),
							fileRenameTargetInfo.Created.ToString(),
							(fileRenameTargetInfo.Size == -1L) ? string.Empty : ShellMethods.StrFormatByteSize(fileRenameTargetInfo.Size),
							fileRenameTargetInfo.FileType
						}, fileRenameTargetInfo.Path, this.lvResult)
						{
							Tag = fileRenameTargetInfo
						};
						qlistViewItem.SetImageReservationKey(fileRenameTargetInfo.Path, (fileRenameTargetInfo.Size == -1L) ? null : PathString.GetExtension(fileRenameTargetInfo.Path));
						if (fileRenameTargetInfo.Filtered)
						{
							qlistViewItem.ForeColor = Color.Gray;
							qlistViewItem.BackColor = Graphic.Diff(SystemColors.Window, Color.FromArgb(-16316665));
						}
						else if (fileRenameTargetInfo.Excluded || fileRenameTargetInfo.Skipped)
						{
							qlistViewItem.ForeColor = Color.Gray;
						}
						else if (fileRenameTargetInfo.Invalid)
						{
							qlistViewItem.ForeColor = Color.Red;
						}
						this.VirtualItemCache[e.ItemIndex] = qlistViewItem;
					}
					if (!qlistViewItem.IDLResolved)
					{
						qlistViewItem.IDLResolved = true;
						using (ShellItem shellItem = new ShellItem(qlistViewItem.Path, base.Handle, ResolveOption.Silent, 200))
						{
							if (shellItem.Available)
							{
								qlistViewItem.IDL = shellItem.IDL;
							}
						}
					}
					if (!qlistViewItem.ImageIndexResolved)
					{
						qlistViewItem.ResolveImageKey();
						int num = Graphic.ImageList.Images.IndexOfKey(qlistViewItem.ImageKey);
						if (num != -1)
						{
							qlistViewItem.ImageIndex = num;
						}
					}
					e.Item = qlistViewItem;
				}
			}
			catch (Exception)
			{
			}
		}

		void ShowContextMenuForItem(FileRenameTargetInfo fti, Point point)
		{
			if (this.contextMenuForItem == null)
			{
				this.contextMenuForItem = new ContextMenu();
				MenuItem menuItem = new MenuItem(StringResources.Dialogs.FileRenamer[85]);
				menuItem.Click += delegate(object s, EventArgs e)
				{
					if (this.fileRenamer.RenameItem((FileRenameTargetInfo)this.contextMenuForItem.Tag, this.CreateCommand()))
					{
						this.UpdateResult();
					}
				};
				MenuItem menuItem2 = new MenuItem(StringResources.LoadIndirectString("@shell32.dll,-32960", "Open", true));
				menuItem2.Click += delegate(object s, EventArgs e)
				{
					using (ShellItem shellItem = new ShellItem(((FileRenameTargetInfo)this.contextMenuForItem.Tag).Path))
					{
						this.NotifyNavigation(shellItem.IDL, TargetView.None, true);
					}
				};
				this.contextMenuForItem.MenuItems.Add(menuItem);
				this.contextMenuForItem.MenuItems.Add(menuItem2);
			}
			this.contextMenuForItem.MenuItems[0].Enabled = (!fti.Excluded && !fti.Skipped && !fti.Invalid);
			this.contextMenuForItem.MenuItems[1].Enabled = Directory.Exists(fti.Path);
			this.contextMenuForItem.Tag = fti;
			this.contextMenuForItem.Show(this.lvResult, this.lvResult.PointToClient(point));
		}

		void lvResult_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				QListViewItem qlistViewItem = this.lvResult.HitTest(e.Location).Item as QListViewItem;
				if (qlistViewItem != null)
				{
					FileRenameTargetInfo fileRenameTargetInfo = qlistViewItem.Tag as FileRenameTargetInfo;
					if (fileRenameTargetInfo != null)
					{
						this.ShowContextMenuForItem(fileRenameTargetInfo, Control.MousePosition);
					}
				}
			}
		}

		void lvResult_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Apps)
			{
				ListView.SelectedIndexCollection selectedIndices = this.lvResult.SelectedIndices;
				if (selectedIndices.Count > 0 && -1 < selectedIndices[0] && selectedIndices[0] < this.VirtualItemCache.Count)
				{
					QListViewItem qlistViewItem = this.VirtualItemCache[selectedIndices[0]];
					if (qlistViewItem != null)
					{
						Rectangle rectangle = this.lvResult.RectangleToScreen(qlistViewItem.GetBounds(ItemBoundsPortion.Icon));
						Point point = new Point(rectangle.X + rectangle.Width / 2, rectangle.Y + rectangle.Height / 2);
						FileRenameTargetInfo fileRenameTargetInfo = qlistViewItem.Tag as FileRenameTargetInfo;
						if (fileRenameTargetInfo != null)
						{
							this.ShowContextMenuForItem(fileRenameTargetInfo, point);
						}
					}
				}
			}
		}

		void lvResult_ItemActivate(object sender, EventArgs e)
		{
		}

		void tsmiFile_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			if (e.ClickedItem == this.tsmiOpen)
			{
				using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
				{
					folderBrowserDialog.SelectedPath = this.fileRenamer.Path;
					if (DialogResult.OK == folderBrowserDialog.ShowDialog(this))
					{
						using (ShellItem shellItem = new ShellItem(folderBrowserDialog.SelectedPath))
						{
							this.NotifyNavigation(shellItem.IDL, TargetView.None, true);
						}
					}
					return;
				}
			}
			if (e.ClickedItem == this.tsmiClose)
			{
				base.Close();
				return;
			}
			if (e.ClickedItem == this.tsmiUndo)
			{
				this.fileRenamer.Undo();
				this.statusLabel.Text = string.Empty;
				Task.Factory.StartNew(delegate()
				{
					Thread.Sleep(1000);
				}).ContinueWith<object>((Task t) => base.Invoke(new Action(delegate()
				{
					this.UpdateResult();
				})));
				return;
			}
			if (e.ClickedItem == this.refreshToolStripMenuItem)
			{
				this.UpdateResult();
			}
		}

		void tsmiOptions_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			if (e.ClickedItem == this.tsmiFollowNav)
			{
				this.tsmiFollowNav.Checked = !this.tsmiFollowNav.Checked;
				Config.Set(Scts.FileRenamerFollowNavigation, this.tsmiFollowNav.Checked);
				Config.Save();
				return;
			}
			if (e.ClickedItem == this.tsmiTopMost)
			{
				this.tsmiTopMost.Checked = !this.tsmiTopMost.Checked;
				Config.Set(Scts.FileRenamerTopMost, this.tsmiTopMost.Checked);
				Config.Save();
				base.TopMost = this.tsmiTopMost.Checked;
			}
		}

		void tsmiPresets_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			bool flag = false;
			this.fProcessingPreset = true;
			try
			{
				if (e.ClickedItem == this.tsmiChangeExtByBatch || e.ClickedItem == this.tsmiChangeExtByBatchAll)
				{
					this.tabControl.SelectedIndex = 0;
					this.cmbFind.Text = ((e.ClickedItem == this.tsmiChangeExtByBatch) ? "(?<=\\.)abc+$" : "(?<=\\.)[^.]+$");
					this.cmbReplaceWith.Text = "xyz";
					this.chbRegEx.Checked = true;
					this.cmbTarget.SelectedIndex = 2;
					flag = true;
				}
				else if (e.ClickedItem == this.tsmiToLower || e.ClickedItem == this.tsmiToUpper || e.ClickedItem == this.tsmiPascal)
				{
					this.tabControl.SelectedIndex = 0;
					this.cmbFind.Text = "(.+)";
					this.cmbReplaceWith.Text = ((e.ClickedItem == this.tsmiToLower) ? "$L[$1]" : ((e.ClickedItem == this.tsmiToUpper) ? "$U[$1]" : "$I[$1]"));
					this.chbRegEx.Checked = true;
					flag = true;
				}
			}
			finally
			{
				this.fProcessingPreset = false;
				this.resultStatusLabel.Text = string.Empty;
				this.UpdateResult();
				if (flag)
				{
					this.btnListFindRegexSample.Enabled = (this.btnFindRegexSample.Enabled = this.chbRegEx.Checked);
					this.btnReplaceRegexSample.Enabled = (this.chbRegEx.Checked || this.cgbNumber.Checked);
				}
			}
		}

		FileRenamer fileRenamer;

		const int MAX_ACSOURCE = 64;

		ContextMenuStripEx contextMenuRegex;

		int currentFound;

		bool fContextMenuedOnFind;

		bool fSuppressTextChange;

		bool fProcessingPreset;

		System.Windows.Forms.Timer timerTextUpdate;

		List<FileRenameTargetInfo> DataSource = new List<FileRenameTargetInfo>();

		List<QListViewItem> VirtualItemCache = new List<QListViewItem>();

		DateTime dtDebug;

		Bitmap bmpDummy = Resources_Image.dummy16;

		FileRenameDialog.ComboBoxSelectionReminder comboBoxReminder = new FileRenameDialog.ComboBoxSelectionReminder();

		const int INTERVAL_TEXTUPDATE = 150;

		ContextMenu contextMenuForItem;

		sealed class ComboBoxSelectionReminder
		{
			public void Add(ComboBox cb)
			{
				this.lst.Add(cb);
				this.starts.Add(0);
				this.ends.Add(0);
			}

			public void Set(IntPtr hwnd, int start, int end)
			{
				ComboBox comboBox = this.lst.FirstOrDefault((ComboBox c) => c.IsHandleCreated && c.Handle == hwnd);
				if (comboBox != null)
				{
					int index = this.lst.IndexOf(comboBox);
					this.starts[index] = start;
					this.ends[index] = end;
				}
			}

			public int[] Get(ComboBox cb)
			{
				int num = this.lst.IndexOf(cb);
				if (num != -1)
				{
					return new int[]
					{
						this.starts[num],
						this.ends[num]
					};
				}
				throw new Exception("Specified combobox is not found in the list.");
			}

			public bool Exist(IntPtr hwnd)
			{
				return this.lst.Exists((ComboBox cb) => cb.IsHandleCreated && cb.Handle == hwnd);
			}

			List<ComboBox> lst = new List<ComboBox>();

			List<int> starts = new List<int>();

			List<int> ends = new List<int>();
		}
	}
}
