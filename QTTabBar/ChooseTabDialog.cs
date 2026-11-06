using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed partial class ChooseTabDialog : DpiAwareForm
	{
		public event EventHandler<QEventArgs> SelectedItemChanged;

		public ChooseTabDialog()
		{
			this.InitializeComponent();
			this.panelTargetFolders.ParentForm = this;
			this.labelSourceInfo.UseCompatibleTextRendering = (this.labelSourceName.UseCompatibleTextRendering = (this.btnCancel.UseCompatibleTextRendering = (this.chbAll.UseCompatibleTextRendering = false)));
			this.Font = Graphic.CreateDefaultFont();
			this.pictureBoxSourceIcon.Size = new Size(48, 48);
			this.labelSourceName.Font = new Font(this.Font, FontStyle.Bold);
			this.labelSourceInfo.Font = new Font(this.Font.FontFamily, Graphic.GetSmallerFontSize(9f, base.Dpi, 1));
			if (QEnvironment.LaterThan7)
			{
				this.BackColor = SystemColors.Window;
			}
			this.btnCancel.Text = StringResources.Dialogs.Buttons[1];
			this.chbAll.Text = StringResources.Dialogs.CopyMove[7];
			this.btnPerform.Text = StringResources.Dialogs.CopyMove[9];
			ComboBox.ObjectCollection items = this.cmbView.Items;
			object[] items2 = new string[]
			{
				StringResources.Dialogs.CopyMove[10],
				StringResources.Dialogs.CopyMove[11]
			};
			items.AddRange(items2);
			this.cmbView.SetSelectedIndexSafe(Config.Get(Scts.ChooseTabDialogView));
			this.cmbView.SelectedIndexChanged += this.cmbView_SelectedIndexChanged;
			this.btnBrowseFolder.Image = Graphic.ImageStripCache[Graphic.SelectValueByScaling<ImageStripKey>(base.Scaling, ImageStripKey.FileOperations16, ImageStripKey.FileOperations24)][7];
			this.toolTip.SetToolTip(this.btnBrowseFolder, StringResources.Global.Tooltip[15]);
			this.panelTargetFolders.ViewMode = ((Config.Get(Scts.ChooseTabDialogView) == 0) ? TableLayoutPanelEx.TableViewMode.List : TableLayoutPanelEx.TableViewMode.Bar);
		}

		protected override void OnDpiChanged(DpiChangedEventArgs e)
		{
			base.OnDpiChanged(e);
			this.pictureBoxSourceIcon.Size = Graphic.ScaleBy(base.Scaling, new Size(48, 48));
			this.labelSourceName.Font = new Font(this.Font, FontStyle.Bold);
			this.labelSourceInfo.Font = new Font(this.Font.FontFamily, Graphic.GetSmallerFontSize(9f, base.Dpi, 1));
			this.btnBrowseFolder.Image = Graphic.ImageStripCache[Graphic.SelectValueByScaling<ImageStripKey>(base.Scaling, ImageStripKey.FileOperations16, ImageStripKey.FileOperations24)][7];
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == Keys.Escape)
			{
				base.DialogResult = DialogResult.Cancel;
				return true;
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			if (Graphic.IsVisualStyleEnabled)
			{
				try
				{
					new VisualStyleRenderer(VisualStyleElement.Header.Item.Normal).DrawBackground(e.Graphics, new Rectangle(this.panelTargetFolders.Left, 0, this.panelTargetFolders.Width, this.panelTargetFolders.Top));
				}
				catch
				{
				}
			}
			TextRenderer.DrawText(e.Graphics, StringResources.Dialogs.CopyMove[8], this.Font, new Rectangle(this.panelTargetFolders.Left + Graphic.ScaleBy(base.Scaling, 8), 0, this.panelTargetFolders.Width, this.panelTargetFolders.Top), SystemColors.WindowText, TextFormatFlags.VerticalCenter | TextFormatFlags.LeftAndRightPadding);
		}

		protected override void OnResizeEnd(EventArgs e)
		{
			base.OnResizeEnd(e);
			this.panelTargetFolders.OnWindowResized();
		}

		public DialogResult ShowDialog(IWin32Window owner, IntPtr pidlFolder, List<IntPtr> lstSourceRelativePidls, List<QTabItem> tabs, List<byte[]> idls, DragDropEffects effect)
		{
			this.effect = effect;
			return this.ShowDialog(owner, pidlFolder, lstSourceRelativePidls, tabs, idls, ChooseTabDialog.MakeTitleTextFromEffect(effect));
		}

		public DialogResult ShowDialog(IWin32Window owner, IntPtr pidlFolder, List<IntPtr> lstSourceRelativePidls, IEnumerable<QTabItem> tabs, IEnumerable<byte[]> idls, string strTitle)
		{
			this.strTitle = strTitle;
			base.SuspendLayout();
			if (!WindowUtil.GetFormStartBounds(this, "CopyToTabDialogBounds", false))
			{
				Rectangle rectangle;
				if (owner != null)
				{
					rectangle = PInvoke.GetWindowRect(owner.Handle);
				}
				else
				{
					rectangle = Screen.PrimaryScreen.WorkingArea;
				}
				int x = rectangle.X + (rectangle.Width - base.Width) / 2;
				int y = rectangle.Y + (rectangle.Height - base.Height) / 2;
				base.Location = new Point(x, y);
			}
			base.ScaleBeforeHandleIsCreated(base.Location);
			this.SetSourceInfo(pidlFolder, lstSourceRelativePidls);
			List<QTabItem> tabs2 = new List<QTabItem>();
			List<byte[]> idls2 = new List<byte[]>();
			ChooseTabDialog.EliminateDuplicateIDLs(tabs, idls, out tabs2, out idls2);
			this.CreateItems(tabs2, idls2, false);
			this.btnPerform.Enabled = (this.chbAll.Enabled = (this.panelTargetFolders.ItemCount > 0));
			base.ResumeLayout();
			return base.ShowDialog(owner);
		}

		public IEnumerable<ItemIDList> SelectedIDLs
		{
			get
			{
				return from tti in this.panelTargetFolders.SelectedItems
				select (ItemIDList)tti.IDL;
			}
		}

		public System.Runtime.InteropServices.ComTypes.IDataObject SourceDataObject { get; set; }

		static void EliminateDuplicateIDLs(IEnumerable<QTabItem> tabs, IEnumerable<byte[]> idls, out List<QTabItem> tabsResult, out List<byte[]> idlsResult)
		{
			tabsResult = null;
			idlsResult = null;
			List<IntPtr> list = new List<IntPtr>();
			IShellFolder shellFolder = null;
			try
			{
				if (PInvoke.SHGetDesktopFolder(out shellFolder) == 0)
				{
					if (idls != null)
					{
						idlsResult = new List<byte[]>();
						foreach (byte[] array in idls)
						{
							bool flag = false;
							IntPtr intPtr = ShellMethods.CreateIDL(array);
							foreach (IntPtr pidl in list)
							{
								if (shellFolder.CompareIDs((IntPtr)268435456, pidl, intPtr) == 0)
								{
									flag = true;
									break;
								}
							}
							if (flag)
							{
								Marshal.FreeCoTaskMem(intPtr);
							}
							else
							{
								idlsResult.Add(array);
								list.Add(intPtr);
							}
						}
					}
					if (tabs != null)
					{
						tabsResult = new List<QTabItem>();
						foreach (QTabItem qtabItem in tabs)
						{
							bool flag2 = false;
							IntPtr intPtr2 = ShellMethods.CreateIDL(qtabItem.CurrentIDL);
							foreach (IntPtr pidl2 in list)
							{
								if (shellFolder.CompareIDs((IntPtr)268435456, pidl2, intPtr2) == 0)
								{
									flag2 = true;
									break;
								}
							}
							if (flag2)
							{
								Marshal.FreeCoTaskMem(intPtr2);
							}
							else
							{
								tabsResult.Add(qtabItem);
								list.Add(intPtr2);
							}
						}
					}
				}
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
				list.FreePidls();
			}
		}

		static string MakeTitleTextFromEffect(DragDropEffects effect)
		{
			if (effect == DragDropEffects.Copy)
			{
				return StringResources.Dialogs.CopyMove[0];
			}
			if (effect != DragDropEffects.Move)
			{
				return StringResources.Dialogs.CopyMove[2];
			}
			return StringResources.Dialogs.CopyMove[1];
		}

		void SetSourceInfo(IntPtr pidlCurrent, List<IntPtr> lstSourcePIDLs)
		{
			if (lstSourcePIDLs.Count == 1)
			{
				using (ShellItem shellItem = new ShellItem(pidlCurrent, lstSourcePIDLs[0]))
				{
					this.pictureBoxSourceIcon.Image = Graphic.GetImage(null, shellItem.IDL, SHIL.EXTRALARGE);
					this.Text = this.strTitle + shellItem.DisplayName;
					Size size;
					using (Graphics graphics = this.labelSourceName.CreateGraphics())
					{
						size = TextRenderer.MeasureText(graphics, shellItem.DisplayName, this.labelSourceName.Font, new Size(this.labelSourceName.Width, 0), TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl | TextFormatFlags.WordBreak | TextFormatFlags.LeftAndRightPadding);
					}
					int height = this.labelSourceName.Height;
					this.labelSourceName.Width = this.panelTargetFolders.Left - Graphic.ScaleBy(base.Scaling, 4);
					this.labelSourceName.Height = size.Height + Graphic.ScaleBy(base.Scaling, 8);
					this.labelSourceInfo.Top = this.labelSourceName.Bottom;
					this.labelSourceInfo.Height = this.panelBottom.Top - this.labelSourceInfo.Top;
					this.labelSourceName.Text = shellItem.DisplayName;
					PathData pathData = new PathData(null, null, shellItem.IDL, null);
					pathData.SetTextOnResolved = true;
					IntPtr handle = this.labelSourceInfo.Handle;
					QConcurrent.GetSlowTip(pathData, this.labelSourceInfo);
					this.toolTip.SetToolTip(this.pictureBoxSourceIcon, shellItem.Path);
					this.toolTip.SetToolTip(this.labelSourceInfo, shellItem.Path);
					return;
				}
			}
			this.pictureBoxSourceIcon.Image = Graphic.CreateStackIconImage(pidlCurrent, lstSourcePIDLs);
			string text = StringResources.PluralizeWithFormat(StringResources.Global._Global[0], lstSourcePIDLs.Count);
			this.Text = this.strTitle + text;
			this.labelSourceName.Text = text;
			string text2 = string.Empty;
			string text3 = string.Empty;
			foreach (IntPtr pidlRelative in lstSourcePIDLs)
			{
				using (ShellItem shellItem2 = new ShellItem(pidlCurrent, pidlRelative))
				{
					text2 = text2 + shellItem2.DisplayName + "\r\n";
					text3 = text3 + shellItem2.Path + "\r\n";
				}
			}
			this.labelSourceInfo.Text = text2;
			this.toolTip.SetToolTip(this.pictureBoxSourceIcon, text3);
			this.toolTip.SetToolTip(this.labelSourceInfo, text3);
		}

		void CreateItems(IEnumerable<QTabItem> tabs, IEnumerable<byte[]> idls, bool fSelectAdded = false)
		{
			this.panelTargetFolders.SuspendLayout();
			try
			{
				if (tabs != null)
				{
					foreach (QTabItem tab in tabs)
					{
						TableTabItem tableTabItem = new TableTabItem(tab);
						this.toolTip.SetToolTip(tableTabItem, tableTabItem.Path);
						this.panelTargetFolders.AddItem(tableTabItem);
					}
				}
				if (idls != null)
				{
					foreach (byte[] idl in idls)
					{
						TableTabItem tableTabItem2 = new TableTabItem(idl);
						this.toolTip.SetToolTip(tableTabItem2, tableTabItem2.Path);
						this.panelTargetFolders.AddItem(tableTabItem2);
					}
				}
			}
			finally
			{
				this.panelTargetFolders.ResumeLayout();
			}
			if (this.panelTargetFolders.Controls.Count > 0)
			{
				if (fSelectAdded)
				{
					TableTabItem tableTabItem3 = (TableTabItem)this.panelTargetFolders.Controls[this.panelTargetFolders.ItemCount - 1];
					tableTabItem3.Selected = true;
					this.panelTargetFolders.ScrollControlIntoView(tableTabItem3);
				}
				else
				{
					this.panelTargetFolders.SelectedIndices = new List<int>
					{
						0
					};
				}
			}
			this.chbAll.Enabled = (this.panelTargetFolders.ItemCount > 0);
		}

		void panelTargetFolders_SelectedItemChanged(object sender, QEventArgs e)
		{
			IList<TableTabItem> selectedItems = this.panelTargetFolders.SelectedItems;
			this.btnPerform.Enabled = (selectedItems.Count > 0);
			this.fNowCheckedChanging = true;
			this.chbAll.Checked = (selectedItems.Count == this.panelTargetFolders.ItemCount);
			this.fNowCheckedChanging = false;
			if (this.SelectedItemChanged != null && selectedItems.Count == 1 && e.Action == TabControlAction.Selecting)
			{
				this.SelectedItemChanged(this, new QEventArgs(selectedItems[0].Tab, -1, false, TabControlAction.Selected, false));
			}
		}

		void tableLayoutPanelEx1_ItemActivated(object sender, QEventArgs e)
		{
			base.DialogResult = DialogResult.OK;
		}

		void CopyToTabDialog_FormClosing(object sender, FormClosingEventArgs e)
		{
			WindowUtil.SetFormStartBounds(this, "CopyToTabDialogBounds");
		}

		void panelBottom_Paint(object sender, PaintEventArgs e)
		{
			if (QEnvironment.IsWindows7)
			{
				e.Graphics.DrawLine(SystemPens.ControlLight, 0, 0, this.panelBottom.Width - 1, 0);
			}
		}

		void chbAll_CheckedChanged(object sender, EventArgs e)
		{
			if (!this.fNowCheckedChanging && this.panelTargetFolders.ItemCount > 0)
			{
				if (this.chbAll.Checked)
				{
					this.panelTargetFolders.SelectedIndices = Enumerable.Range(0, this.panelTargetFolders.ItemCount).ToList<int>();
					return;
				}
				this.panelTargetFolders.SelectedIndices = Enumerable.Empty<int>().ToList<int>();
			}
		}

		void CopyToTabDialog_DoubleClick(object sender, EventArgs e)
		{
		}

		void cmbView_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.cmbView.SelectedIndex == 0)
			{
				this.panelTargetFolders.ViewMode = TableLayoutPanelEx.TableViewMode.List;
			}
			else
			{
				this.panelTargetFolders.ViewMode = TableLayoutPanelEx.TableViewMode.Bar;
			}
			this.panelTargetFolders.RefreshRows();
			if (this.panelTargetFolders.ItemCount > 0)
			{
				this.panelTargetFolders.ScrollControlIntoView(this.panelTargetFolders.Controls[0]);
			}
			Config.Set(Scts.ChooseTabDialogView, this.cmbView.SelectedIndex);
			Config.Save();
		}

		void btnBrowseFolder_Click(object sender, EventArgs e)
		{
			using (FolderBrowserDialogEx folderBrowserDialogEx = new FolderBrowserDialogEx())
			{
				folderBrowserDialogEx.ShowNewFolderButton = true;
				if (this.SourceDataObject != null)
				{
					folderBrowserDialogEx.SelectionChangeCallback = delegate(IntPtr hwnd, IntPtr pidl)
					{
						using (ShellItem shellItem3 = new ShellItem(pidl, false))
						{
							bool flag = ShellMethods.CanDropTo(this.SourceDataObject, shellItem3, this.effect);
							PInvoke.SendMessage(hwnd, 1125, 0, flag ? 1 : 0);
						}
					};
				}
				if (DialogResult.OK == folderBrowserDialogEx.ShowDialog(base.Handle))
				{
					using (ShellItem shellItem = new ShellItem(folderBrowserDialogEx.PIDL, true))
					{
						if (shellItem.Available)
						{
							IShellFolder shellFolder = ShellMethods.CreateDekstopShellFolder();
							if (shellFolder != null)
							{
								try
								{
									for (int i = 0; i < this.panelTargetFolders.Controls.Count; i++)
									{
										TableTabItem tableTabItem = (TableTabItem)this.panelTargetFolders.Controls[i];
										using (ShellItem shellItem2 = new ShellItem(tableTabItem.IDL, false))
										{
											if (ShellMethods.CompareIDs(shellItem, shellItem2, shellFolder))
											{
												tableTabItem.Selected = true;
												this.panelTargetFolders.ScrollControlIntoView(tableTabItem);
												return;
											}
										}
									}
								}
								finally
								{
									if (shellFolder != null)
									{
										Marshal.ReleaseComObject(shellFolder);
									}
								}
							}
							this.CreateItems(null, shellItem.IDL.AsArray<byte[]>(), true);
						}
					}
				}
			}
		}

		bool fNowCheckedChanging;

		string strTitle;

		DragDropEffects effect;
	}
}
