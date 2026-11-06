using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class FileHashComputer : DpiAwareForm
	{
		public FileHashComputer()
		{
			if (QEnvironment.RightToLeft)
			{
				this.RightToLeft = RightToLeft.Yes;
			}
			this.InitializeComponent();
			this.Localize();
			this.clmn1_Icon.Width = 18;
			this.Font = Graphic.CreateDefaultFont();
			base.Opacity = (double)Config.HashWndOpacity / 255.0;
			WindowUtil.GetFormStartBounds(this, "HashWindowBounds", false);
			this.cmbHashType.SelectedIndex = Config.Get(Scts.HashWindowHashType);
			this.fullPathToolStripMenuItem.Checked = Config.Bool(Scts.HashWindowFullPath);
			this.clearOnCloseToolStripMenuItem.Checked = Config.Bool(Scts.HashWindowClearOnClose);
			this.alwaysOnTopToolStripMenuItem.Checked = Config.Bool(Scts.HashWindowTopmost);
			this.opacityToolStripMenuItem.DropDown = new ContextMenuStripEx(this.components);
			this.opacityToolStripMenuItem.DropDownItems.Add("dummy");
			this.opacityToolStripMenuItem.DropDownOpening += this.opacityToolStripMenuItem_DropDownOpening;
			this.opacityToolStripMenuItem.DropDownItemClicked += this.opacityToolStripMenuItem_DropDownItemClicked;
			base.ScaleBeforeHandleIsCreated(base.Location);
		}

		void Localize()
		{
			this.clmn2_Path.HeaderText = StringResources.Dialogs.FileHashComputer[4];
			this.clmn3_Hash.HeaderText = StringResources.Dialogs.FileHashComputer[5];
			this.btnRefresh.Text = StringResources.Dialogs.Buttons[9];
			this.btnClear.Text = StringResources.Dialogs.Buttons[8];
			this.btnClose.Text = StringResources.Dialogs.Buttons[7];
			this.btnOption.Text = StringResources.Dialogs.FileHashComputer[6];
			this.fullPathToolStripMenuItem.Text = StringResources.Dialogs.FileHashComputer[7];
			this.clearOnCloseToolStripMenuItem.Text = StringResources.Dialogs.FileHashComputer[8];
			this.alwaysOnTopToolStripMenuItem.Text = StringResources.Dialogs.FileHashComputer[9];
			this.opacityToolStripMenuItem.Text = StringResources.Dialogs.FileHashComputer[14];
		}

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				if (QEnvironment.RightToLeft)
				{
					createParams.ExStyle |= 5242880;
				}
				return createParams;
			}
		}

		protected override bool ShowWithoutActivation
		{
			get
			{
				return true;
			}
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			this.dropTarget = new QDropTarget(this, true);
			this.dropTarget.DragEnter += this.dropTarget_DragEnter;
			this.dropTarget.Drop += this.dropTarget_DragFileDrop;
		}

		protected override void OnDpiChanged(DpiChangedEventArgs e)
		{
			base.OnDpiChanged(e);
			this.clmn1_Icon.Width = Graphic.ScaleBy((float)e.NewDpi / 96f, 18);
		}

		public unsafe static void ShowForm(IEnumerable<string> paths)
		{
			List<string> list = QHash.BuildPathsRecursively(paths);
			if (list != null)
			{
				string text = ShellMethods.MakeZeroDelimitedStrings(list);
				EnumWindowsInfo* ptr = stackalloc EnumWindowsInfo[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(EnumWindowsInfo))];
				ptr->cbData = text.Length * 2;
				ptr->pid = PInvoke.GetCurrentProcessId();
				ptr->ptr = Marshal.StringToCoTaskMemUni(text);
				EnumWndProc enumWndProc = new EnumWndProc(FileHashComputer.enumWndProc_AllMessageListenerWindows);
				if (PInvoke.EnumWindows(enumWndProc, (void*)ptr) || Marshal.GetLastWin32Error() != 536870913)
				{
					EnumWndProc enumWndProc2 = new EnumWndProc(FileHashComputer.enumWndProc_ProcessMessageListenerWindow);
					PInvoke.EnumWindows(enumWndProc2, (void*)ptr);
					GC.KeepAlive(enumWndProc2);
				}
				GC.KeepAlive(enumWndProc);
				Marshal.FreeCoTaskMem(ptr->ptr);
			}
		}

		unsafe static bool enumWndProc_AllMessageListenerWindows(IntPtr hwnd, IntPtr lParam)
		{
			if (PInvoke.GetWindowText(hwnd) == "QTTabBarMessageListenerWindow")
			{
				EnumWindowsInfo* ptr = (EnumWindowsInfo*)((void*)lParam);
				if (IntPtr.Zero != InterProcessCommunication.SendStringData(hwnd, IntPtr.Zero, ShellMethods.MakeZeroDelimitedStrings(ShellMethods.ExtractZeroDelimitedStrings(ptr->ptr, ptr->cbData, true)), 32782))
				{
					PInvoke.SetLastError(536870913);
					return false;
				}
			}
			return true;
		}

		unsafe static bool enumWndProc_ProcessMessageListenerWindow(IntPtr hwnd, IntPtr lParam)
		{
			EnumWindowsInfo* ptr = (EnumWindowsInfo*)((void*)lParam);
			if (PInvoke.GetWindowProcessId(hwnd) == ptr->pid && PInvoke.GetWindowText(hwnd) == "QTTabBarMessageListenerWindow")
			{
				PInvoke.SendMessage(hwnd, 32783, ptr->ptr, (IntPtr)ptr->cbData);
				return false;
			}
			return true;
		}

		public void ShowFormCore(string[] paths)
		{
			if (this.fCancellationPending)
			{
				return;
			}
			this.InitializeWindow();
			List<string> list = new List<string>();
			List<DataGridViewRow> list2 = new List<DataGridViewRow>();
			bool @checked = this.fullPathToolStripMenuItem.Checked;
			if (paths != null && paths.Length != 0)
			{
				this.dgvHash.SuspendLayout();
				foreach (string text in paths)
				{
					try
					{
						FileInfo fileInfo = new FileInfo(text);
						if (fileInfo.Exists)
						{
							DateTime lastWriteTime = fileInfo.LastWriteTime;
							List<DataGridViewRow> list3 = new List<DataGridViewRow>();
							List<DataGridViewRow> list4 = new List<DataGridViewRow>();
							int num = -1;
							bool flag = false;
							foreach (object obj in ((IEnumerable)this.dgvHash.Rows))
							{
								DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
								if (!flag && string.Equals(dataGridViewRow.Cells[1].ToolTipText, text, StringComparison.CurrentCultureIgnoreCase))
								{
									if (dataGridViewRow.Tag != null && lastWriteTime != ((FileHashComputer.RowProperties)dataGridViewRow.Tag).modTime)
									{
										list3.Add(dataGridViewRow);
										dataGridViewRow.Selected = false;
									}
									else if (((DataGridViewProgressBarCell)dataGridViewRow.Cells[2]).CalculatingStatus == HashCalcStatus.Aborted)
									{
										list4.Add(dataGridViewRow);
									}
									else
									{
										dataGridViewRow.Selected = true;
										flag = true;
									}
								}
								else
								{
									dataGridViewRow.Selected = false;
								}
							}
							foreach (DataGridViewRow dataGridViewRow2 in list4)
							{
								num = dataGridViewRow2.Index;
								this.dgvHash.Rows.Remove(dataGridViewRow2);
							}
							if (!flag)
							{
								DataGridViewRow dataGridViewRow3 = new DataGridViewRow();
								dataGridViewRow3.CreateCells(this.dgvHash, new object[]
								{
									Graphic.ImageList.Images[Graphic.GetImageKey(text, null, PathString.GetExtension(text), null, Graphic.ImageList, true)],
									@checked ? text : PathString.GetFileName(text),
									FileHashComputer.VALUE_EMPTY
								});
								dataGridViewRow3.Cells[0].Style.BackColor = FileHashComputer.COLOR_NEWITEM;
								dataGridViewRow3.Cells[1].ToolTipText = text;
								dataGridViewRow3.Tag = new FileHashComputer.RowProperties(lastWriteTime, text);
								if (list3.Count > 0)
								{
									FileHashComputer.RowProperties rowProperties = (FileHashComputer.RowProperties)list3[0].Tag;
									if (rowProperties.colorIndexModTimeDiffers < 0)
									{
										list3.Add(dataGridViewRow3);
										foreach (DataGridViewRow dataGridViewRow4 in list3)
										{
											((FileHashComputer.RowProperties)dataGridViewRow4.Tag).colorIndexModTimeDiffers = FileHashComputer.colorIndexModTimeDiffers;
											dataGridViewRow4.Cells[1].Style.BackColor = FileHashComputer.colors[FileHashComputer.colorIndexModTimeDiffers];
										}
										FileHashComputer.colorIndexModTimeDiffers++;
										if (FileHashComputer.colorIndexModTimeDiffers > FileHashComputer.colors.Length - 1)
										{
											FileHashComputer.colorIndexModTimeDiffers = 0;
										}
									}
									else
									{
										((FileHashComputer.RowProperties)dataGridViewRow3.Tag).colorIndexModTimeDiffers = rowProperties.colorIndexModTimeDiffers;
										dataGridViewRow3.Cells[1].Style.BackColor = FileHashComputer.colors[rowProperties.colorIndexModTimeDiffers];
									}
								}
								if (num != -1)
								{
									this.dgvHash.Rows.Insert(num, dataGridViewRow3);
									this.dgvHash.FirstDisplayedScrollingRowIndex = num;
								}
								else
								{
									this.dgvHash.FirstDisplayedScrollingRowIndex = this.dgvHash.Rows.Add(dataGridViewRow3);
								}
								list.Add(text);
								list2.Add(dataGridViewRow3);
								this.clmn3_Hash.InitializeProgress((DataGridViewProgressBarCell)dataGridViewRow3.Cells[2]);
							}
						}
					}
					catch (Exception)
					{
					}
				}
				if (list.Count > 0)
				{
					if (this.iThreadsCounter > 0)
					{
						this.qPendings.Enqueue(new FileHashComputer.PathRowPairs(list, list2, (HashAlgorithms)this.cmbHashType.SelectedIndex));
					}
					else
					{
						this.iThreadsCounter++;
						new Action<string[], DataGridViewRow[], HashAlgorithms>(this.computeHash).BeginInvoke(list.ToArray(), list2.ToArray(), (HashAlgorithms)this.cmbHashType.SelectedIndex, new AsyncCallback(this.AsyncComplete), null);
					}
				}
				this.dgvHash.ResumeLayout();
			}
			base.TopMost = this.alwaysOnTopToolStripMenuItem.Checked;
			base.Show();
			if (base.WindowState == FormWindowState.Minimized)
			{
				base.WindowState = FormWindowState.Normal;
			}
			if (list.Count == 0)
			{
				this.ComputeFinished();
			}
			this.UpdateTaskbarButton();
		}

		void computeHash(string[] paths, DataGridViewRow[] rows, HashAlgorithms hashAlgorithm)
		{
			for (int i = 0; i < paths.Length; i++)
			{
				DataGridViewProgressBarCell dataGridViewProgressBarCell = null;
				try
				{
					dataGridViewProgressBarCell = (DataGridViewProgressBarCell)rows[i].Cells[2];
					byte[] hash;
					using (InterruptableFileStream interruptableFileStream = new InterruptableFileStream(paths[i], new Func<IFileReadReporter, bool>(this.reportCallbackAsync), dataGridViewProgressBarCell))
					{
						hash = QHash.ComputeHashForStream(interruptableFileStream, hashAlgorithm);
						if (interruptableFileStream.IsAborted)
						{
							dataGridViewProgressBarCell.CalculatingStatus = HashCalcStatus.Aborted;
							break;
						}
					}
					base.Invoke(new Action<string, DataGridViewRow>(this.SetRowSync), new object[]
					{
						QHash.MakeHashStringFrom(hash),
						rows[i]
					});
				}
				catch
				{
					if (dataGridViewProgressBarCell != null)
					{
						dataGridViewProgressBarCell.CalculatingStatus = HashCalcStatus.FailedToOpen;
						base.Invoke(new Action<string, DataGridViewRow>(this.SetRowSync), new object[]
						{
							null,
							rows[i]
						});
					}
				}
				if (this.fCancellationPending)
				{
					return;
				}
			}
		}

		bool reportCallbackAsync(IFileReadReporter reporter)
		{
			base.Invoke(new Func<IFileReadReporter, bool>(this.ReportCellProgress), new object[]
			{
				reporter
			});
			return this.fCancellationPending;
		}

		bool ReportCellProgress(IFileReadReporter reporter)
		{
			reporter.Progress(1, 0);
			return false;
		}

		void InitializeWindow()
		{
			foreach (object obj in ((IEnumerable)this.dgvHash.Rows))
			{
				((DataGridViewRow)obj).Cells[0].Style.BackColor = Color.Empty;
			}
			this.Text = this.HashAlgorithmDisplayText + StringResources.Dialogs.FileHashComputer[10];
			this.SetButtonsEnabled(false);
		}

		void SaveFormState()
		{
			try
			{
				using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Quizo\\QTTabBar", true))
				{
					if (registryKey != null)
					{
						Config.Set(Scts.HashWindowHashType, this.cmbHashType.SelectedIndex);
						Config.Set(Scts.HashWindowFullPath, this.fullPathToolStripMenuItem.Checked);
						Config.Set(Scts.HashWindowClearOnClose, this.clearOnCloseToolStripMenuItem.Checked);
						Config.Set(Scts.HashWindowTopmost, this.alwaysOnTopToolStripMenuItem.Checked);
						Config.Save(registryKey);
					}
				}
				WindowUtil.SetFormStartBounds(this, "HashWindowBounds");
			}
			catch (Exception)
			{
			}
		}

		void HideForm()
		{
			this.qPendings.Clear();
			if (this.iThreadsCounter > 0)
			{
				if (!this.clearOnCloseToolStripMenuItem.Checked)
				{
					this.clmn3_Hash.StopAll();
				}
				this.fCancellationPending = true;
			}
			if (this.clearOnCloseToolStripMenuItem.Checked)
			{
				this.ClearRows();
			}
			this.SaveFormState();
			base.Hide();
		}

		void UpdateTaskbarButton()
		{
		}

		void SetRowSync(string strHash, DataGridViewRow row)
		{
			if (this.dgvHash.IsHandleCreated)
			{
				DataGridViewProgressBarCell dataGridViewProgressBarCell = (DataGridViewProgressBarCell)row.Cells[2];
				this.clmn3_Hash.FinishProgress(dataGridViewProgressBarCell);
				if (dataGridViewProgressBarCell.CalculatingStatus == HashCalcStatus.Finished)
				{
					row.Cells[2].Value = strHash;
					row.Cells[2].ToolTipText = strHash;
					row.Cells[0].Style.BackColor = FileHashComputer.COLOR_NEWITEM;
					this.SetCellColorByHash(row, strHash);
				}
			}
		}

		void SetCellColorByHash(DataGridViewRow addedRow, string strHash)
		{
			List<DataGridViewRow> list;
			if (!this.dicResult.ContainsKey(strHash))
			{
				list = new List<DataGridViewRow>();
				list.Add(addedRow);
				this.dicResult[strHash] = list;
			}
			else
			{
				list = this.dicResult[strHash];
				list.Add(addedRow);
			}
			if (list.Count > 1)
			{
				FileHashComputer.RowProperties rowProperties = (FileHashComputer.RowProperties)list[0].Tag;
				if (rowProperties.colorIndex < 0)
				{
					foreach (DataGridViewRow dataGridViewRow in list)
					{
						((FileHashComputer.RowProperties)dataGridViewRow.Tag).colorIndex = FileHashComputer.colorIndex;
						dataGridViewRow.Cells[2].Style.BackColor = FileHashComputer.colors[FileHashComputer.colorIndex];
					}
					FileHashComputer.colorIndex++;
					if (FileHashComputer.colorIndex > FileHashComputer.colors.Length - 1)
					{
						FileHashComputer.colorIndex = 0;
						return;
					}
				}
				else
				{
					((FileHashComputer.RowProperties)addedRow.Tag).colorIndex = rowProperties.colorIndex;
					addedRow.Cells[2].Style.BackColor = FileHashComputer.colors[rowProperties.colorIndex];
				}
			}
		}

		void AsyncComplete(IAsyncResult ar)
		{
			((Action<string[], DataGridViewRow[], HashAlgorithms>)((AsyncResult)ar).AsyncDelegate).EndInvoke(ar);
			if (base.IsHandleCreated && !base.Disposing)
			{
				base.BeginInvoke(new MethodInvoker(this.ComputeFinished));
			}
			this.iThreadsCounter--;
		}

		void ComputeFinished()
		{
			if (this.fCancellationPending)
			{
				this.SetButtonsEnabled(true);
				this.Text = this.HashAlgorithmDisplayText;
				this.fCancellationPending = false;
				this.qPendings.Clear();
				return;
			}
			if (this.qPendings.Count > 0)
			{
				FileHashComputer.PathRowPairs pathRowPairs = this.qPendings.Dequeue();
				this.iThreadsCounter++;
				new Action<string[], DataGridViewRow[], HashAlgorithms>(this.computeHash).BeginInvoke(pathRowPairs.Paths.ToArray(), pathRowPairs.Rows.ToArray(), pathRowPairs.hashType, new AsyncCallback(this.AsyncComplete), null);
				return;
			}
			this.SetButtonsEnabled(true);
			this.Text = this.HashAlgorithmDisplayText;
			string b = null;
			try
			{
				b = Clipboard.GetText().Trim();
			}
			catch
			{
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (string text in this.dicResult.Keys)
			{
				List<DataGridViewRow> list = this.dicResult[text];
				if (list.Count > 0)
				{
					if (list[0].Cells[2].ToolTipText == StringResources.Dialogs.FileHashComputer[11])
					{
						num3 = list.Count;
					}
					if (list.Count > 1)
					{
						num2++;
						num += list.Count;
					}
					if (string.Equals(text, b, StringComparison.CurrentCultureIgnoreCase))
					{
						num4++;
						foreach (DataGridViewRow dataGridViewRow in list)
						{
							dataGridViewRow.Cells[1].Style.ForeColor = Color.Red;
							dataGridViewRow.Cells[1].ToolTipText = ((FileHashComputer.RowProperties)dataGridViewRow.Tag).Path + "\r\nMatched hash in the Clipboard.";
						}
					}
				}
			}
			if (this.cMatched_Prv != num2 || num4 > 0)
			{
				SystemSounds.Asterisk.Play2();
			}
			else if (this.cErr_Prv != num3)
			{
				SystemSounds.Hand.Play2();
			}
			this.cMatched_Prv = num2;
			this.cErr_Prv = num3;
		}

		void ClearRows()
		{
			this.dgvHash.SuspendLayout();
			this.dgvHash.Rows.Clear();
			this.dgvHash.ResumeLayout();
			FileHashComputer.colorIndex = 0;
			this.dicResult.Clear();
			this.cMatched_Prv = (this.cErr_Prv = 0);
		}

		void SetButtonsEnabled(bool fEnabled)
		{
			this.btnClose.Text = (fEnabled ? StringResources.Dialogs.Buttons[7] : StringResources.Dialogs.Buttons[10]);
			Control control = this.btnClear;
			Control control2 = this.btnRefresh;
			this.cmbHashType.Enabled = fEnabled;
			control2.Enabled = fEnabled;
			control.Enabled = fEnabled;
		}

		string HashAlgorithmDisplayText
		{
			get
			{
				switch (this.cmbHashType.SelectedIndex)
				{
				case 1:
					return "SHA-1";
				case 2:
					return "SHA-256";
				case 3:
					return "SHA-384";
				case 4:
					return "SHA-512";
				case 5:
					return "XXHash32";
				case 6:
					return "XXHash64";
				default:
					return "MD5";
				}
			}
		}

		void OnDispose()
		{
		}

		void dropTarget_DragEnter(object sender, QDragEventArgs e)
		{
			ushort num;
			if (e.Data.QueryDataFormats(new ushort[]
			{
				ClipboardFormats.ShellIDList,
				15
			}, out num))
			{
				e.Effect = DragDropEffects.Move;
			}
		}

		void dropTarget_DragFileDrop(object sender, QDragEventArgs e)
		{
			List<IntPtr> list = e.Data.ExtractToPidl();
			if (list != null)
			{
				List<string> list2 = new List<string>();
				foreach (IntPtr pidl in list)
				{
					using (ShellItem shellItem = new ShellItem(pidl, true))
					{
						if (shellItem.HasPath && File.Exists(shellItem.Path))
						{
							list2.Add(shellItem.Path);
						}
					}
				}
				if (list2.Count > 0)
				{
					this.ShowFormCore(list2.ToArray());
				}
			}
		}

		void fileHashComputer_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.WindowsShutDown)
			{
				this.SaveFormState();
				return;
			}
			e.Cancel = true;
			this.HideForm();
		}

		void buttonClose_Click(object sender, EventArgs e)
		{
			this.qPendings.Clear();
			if (this.iThreadsCounter > 0)
			{
				this.clmn3_Hash.StopAll();
				this.fCancellationPending = true;
				return;
			}
			if (this.clearOnCloseToolStripMenuItem.Checked)
			{
				this.ClearRows();
			}
			this.SaveFormState();
			base.Hide();
		}

		void buttonClear_Click(object sender, EventArgs e)
		{
			this.ClearRows();
		}

		void btnRefresh_Click(object sender, EventArgs e)
		{
			List<string> list = new List<string>();
			foreach (object obj in ((IEnumerable)this.dgvHash.Rows))
			{
				DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
				if (!list.Contains(dataGridViewRow.Cells[1].ToolTipText))
				{
					list.Add(dataGridViewRow.Cells[1].ToolTipText);
				}
			}
			this.ClearRows();
			this.ShowFormCore(list.ToArray());
		}

		void dataGridView1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete && this.dgvHash.SelectedCells.Count > 0)
			{
				if (this.iThreadsCounter > 0)
				{
					e.Handled = true;
					return;
				}
				List<DataGridViewRow> list = new List<DataGridViewRow>();
				foreach (object obj in this.dgvHash.SelectedCells)
				{
					DataGridViewRow owningRow = ((DataGridViewCell)obj).OwningRow;
					if (!list.Contains(owningRow))
					{
						list.Add(owningRow);
					}
				}
				this.dgvHash.SuspendLayout();
				foreach (DataGridViewRow dataGridViewRow in list)
				{
					this.dgvHash.Rows.Remove(dataGridViewRow);
				}
				this.dgvHash.ResumeLayout();
				this.dicResult.Clear();
				this.cMatched_Prv = (this.cErr_Prv = 0);
				foreach (object obj2 in ((IEnumerable)this.dgvHash.Rows))
				{
					DataGridViewRow dataGridViewRow2 = (DataGridViewRow)obj2;
					string toolTipText = dataGridViewRow2.Cells[2].ToolTipText;
					if (toolTipText == StringResources.Dialogs.FileHashComputer[11])
					{
						this.cErr_Prv++;
					}
					if (!this.dicResult.ContainsKey(toolTipText))
					{
						List<DataGridViewRow> list2 = new List<DataGridViewRow>();
						list2.Add(dataGridViewRow2);
						this.dicResult[toolTipText] = list2;
					}
					else
					{
						this.dicResult[toolTipText].Add(dataGridViewRow2);
					}
				}
				using (Dictionary<string, List<DataGridViewRow>>.ValueCollection.Enumerator enumerator3 = this.dicResult.Values.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						if (enumerator3.Current.Count > 1)
						{
							this.cMatched_Prv++;
						}
					}
					return;
				}
			}
			if (e.KeyCode == Keys.Escape)
			{
				base.Hide();
			}
		}

		void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.RowIndex >= 0 && e.ColumnIndex > 0)
			{
				string toolTipText = this.dgvHash.Rows[e.RowIndex].Cells[1].ToolTipText;
				try
				{
					using (ShellItem shellItem = new ShellItem(Path.GetDirectoryName(toolTipText)))
					{
						if (shellItem.Available)
						{
							WindowUtil.OpenExplorerWithVerb(shellItem, FolderVerb.OpenInTab, false);
						}
					}
				}
				catch
				{
				}
			}
		}

		void dataGridView1_MouseDown(object sender, MouseEventArgs e)
		{
			if (this.dgvHash.HitTest(e.X, e.Y).RowIndex == -1 && this.dgvHash.Columns[0].HeaderCell.Size.Height < e.Y)
			{
				foreach (object obj in ((IEnumerable)this.dgvHash.Rows))
				{
					DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
					dataGridViewRow.Selected = false;
					dataGridViewRow.Cells[0].Style.BackColor = Color.Empty;
				}
			}
		}

		void dataGridView1_CellStateChanged(object sender, DataGridViewCellStateChangedEventArgs e)
		{
			if (e.Cell.ColumnIndex == 0 && e.StateChanged == DataGridViewElementStates.Selected)
			{
				this.dgvHash.Rows[e.Cell.RowIndex].Cells[1].Selected = (this.dgvHash.Rows[e.Cell.RowIndex].Cells[2].Selected = e.Cell.Selected);
			}
		}

		void opacityToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
		{
			this.opacityToolStripMenuItem.DropDown.Items[0].Dispose();
			this.opacityToolStripMenuItem.DropDownOpening -= this.opacityToolStripMenuItem_DropDownOpening;
			this.opacityToolStripMenuItem.DropDown.SuspendLayout();
			for (int i = 1; i < 11; i++)
			{
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem((i * 10).ToString() + "%");
				toolStripMenuItem.Tag = i;
				if ((int)((double)i * 25.5) == (int)Config.HashWndOpacity)
				{
					toolStripMenuItem.Checked = true;
				}
				this.opacityToolStripMenuItem.DropDown.Items.Add(toolStripMenuItem);
			}
			this.opacityToolStripMenuItem.DropDown.ResumeLayout();
		}

		void opacityToolStripMenuItem_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			int num = (int)e.ClickedItem.Tag;
			base.Opacity = (double)num / 10.0;
			Config.HashWndOpacity = (byte)((double)num * 25.5);
			foreach (object obj in this.opacityToolStripMenuItem.DropDownItems)
			{
				((ToolStripMenuItem)obj).Checked = false;
			}
			((ToolStripMenuItem)e.ClickedItem).Checked = true;
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot(true))
			{
				if (registryKey != null)
				{
					registryKey.SetValue("HashWindowOpacity", (int)Config.HashWndOpacity);
				}
			}
		}

		void panel1_Paint(object sender, PaintEventArgs e)
		{
			e.Graphics.DrawLine(SystemPens.ControlDark, 0, 0, this.panel1.Width - 1, 0);
		}

		void btnOption_Click(object sender, EventArgs e)
		{
			if (this.optionMenu == null)
			{
				this.optionMenu = ContextMenuStripEx.Create(this.components, new ToolStripItem[]
				{
					this.fullPathToolStripMenuItem,
					this.clearOnCloseToolStripMenuItem,
					this.alwaysOnTopToolStripMenuItem,
					this.opacityToolStripMenuItem
				});
				this.optionMenu.ItemClicked += this.OptionMenu_ItemClicked;
			}
			Point screenLocation = this.panel1.PointToScreen(new Point(this.btnOption.Left, this.btnOption.Bottom));
			this.optionMenu.Show(screenLocation);
		}

		void OptionMenu_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			ToolStripMenuItem toolStripMenuItem = (ToolStripMenuItem)e.ClickedItem;
			if (toolStripMenuItem != this.opacityToolStripMenuItem)
			{
				toolStripMenuItem.Checked = !toolStripMenuItem.Checked;
				if (e.ClickedItem == this.fullPathToolStripMenuItem)
				{
					bool @checked = this.fullPathToolStripMenuItem.Checked;
					this.dgvHash.SuspendLayout();
					foreach (object obj in ((IEnumerable)this.dgvHash.Rows))
					{
						DataGridViewRow dataGridViewRow = (DataGridViewRow)obj;
						dataGridViewRow.Cells[1].Value = (@checked ? dataGridViewRow.Cells[1].ToolTipText : PathString.GetFileName(dataGridViewRow.Cells[1].ToolTipText));
					}
					this.dgvHash.ResumeLayout();
					return;
				}
				if (e.ClickedItem == this.alwaysOnTopToolStripMenuItem)
				{
					PInvoke.SetWindowPos(base.Handle, this.alwaysOnTopToolStripMenuItem.Checked ? W32.HWND_TOPMOST : W32.HWND_NOTOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE | SWP.SHOWWINDOW);
				}
			}
		}

		static Color[] colors = new Color[]
		{
			Color.FromArgb(224, 255, 255),
			Color.FromArgb(224, 255, 224),
			Color.FromArgb(255, 255, 224),
			Color.FromArgb(255, 224, 224),
			Color.FromArgb(255, 224, 255),
			Color.FromArgb(224, 224, 255),
			Color.FromArgb(209, 255, 232),
			Color.FromArgb(232, 255, 209)
		};

		static int colorIndex;

		static int colorIndexModTimeDiffers = 1;

		static Color COLOR_NEWITEM = Color.FromArgb(255, 234, 255);

		static string VALUE_EMPTY = "                                ";

		volatile int iThreadsCounter;

		volatile bool fCancellationPending;

		Dictionary<string, List<DataGridViewRow>> dicResult = new Dictionary<string, List<DataGridViewRow>>();

		Queue<FileHashComputer.PathRowPairs> qPendings = new Queue<FileHashComputer.PathRowPairs>();

		int cMatched_Prv;

		int cErr_Prv;

		const string FILEHASHCOMPUTER_APPID = "QTTabBar_FileHashComputer";

		QDropTarget dropTarget;

		const int DELEGATION_SUCCESS = 536870913;

		ContextMenuStripEx optionMenu;

		sealed class PathRowPairs
		{
			public PathRowPairs(List<string> paths, List<DataGridViewRow> rows, HashAlgorithms hashType)
			{
				this.Paths = paths;
				this.Rows = rows;
				this.hashType = hashType;
			}

			public List<string> Paths;

			public List<DataGridViewRow> Rows;

			public HashAlgorithms hashType;
		}

		sealed class RowProperties
		{
			public RowProperties(DateTime modTime, string path)
			{
				this.colorIndex = (this.colorIndexModTimeDiffers = -1);
				this.modTime = modTime;
				this.Path = path;
			}

			public string Path { get; set; }

			public int colorIndex;

			public int colorIndexModTimeDiffers;

			public DateTime modTime;
		}
	}
}
