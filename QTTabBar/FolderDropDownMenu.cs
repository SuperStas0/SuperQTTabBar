using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class FolderDropDownMenu : DropDownMenuEx
	{
		public event EventHandler MenuDragEnter;

		public event EventHandler<QDragEventArgs> DropToMenu;

		public event EventHandler<QDragEventArgs> QueryDropDescription;

		public FolderDropDownMenu(IContainer container, bool respondModKeys, bool enableShiftKey, bool isRoot, IntPtr hwndDialogParent, bool folderIsNotDropTarget = false, bool renamable = true, bool editable = true) : base(container, respondModKeys, enableShiftKey, false)
		{
			this.fFolderIsNotDropTarget = folderIsNotDropTarget;
			this.fIsRootMenu = isRoot;
			this.hwndDialogParent = hwndDialogParent;
			base.HandleCreated += this.folderDropDownMenu_HandleCreated;
			base.Renamable = renamable;
			this.Editable = editable;
			if (renamable && editable)
			{
				base.Renaming += this.folderDropDownMenu_Renaming;
				base.Renamed += this.folderDropDownMenu_Renamed;
			}
		}

		void folderDropDownMenu_HandleCreated(object sender, EventArgs e)
		{
			this.dropTargetWrapper = new QDropTarget(this, true);
			this.dropTargetWrapper.DragEnter += this.dropTargetWrapper_DragEnter;
			this.dropTargetWrapper.DragOver += this.dropTargetWrapper_DragOver;
			this.dropTargetWrapper.DragLeave += this.dropTargetWrapper_DragLeave;
			this.dropTargetWrapper.Drop += this.dropTargetWrapper_Drop;
			this.dropTargetWrapper.AfterDrop += this.dropTargetWrapper_AfterDrop;
		}

		void dropTargetWrapper_DragEnter(object sender, QDragEventArgs e)
		{
			this.fRespondModKeysTemp = this.fRespondModKeys;
			this.fEnableShiftKeyTemp = this.fRespondShftKey;
			this.fRespondModKeys = false;
			this.fRespondShftKey = false;
			if (this.MenuDragEnter != null)
			{
				this.MenuDragEnter(this, EventArgs.Empty);
			}
			ushort num;
			e.Continue = e.Data.QueryDataFormats(new ushort[]
			{
				ClipboardFormats.ShellIDList,
				15,
				ClipboardFormats.Tab,
				ClipboardFormats.TabInternal
			}, out num);
			if (e.Continue)
			{
				this.hwndDragWindow = e.Data.GetDragWindow();
			}
		}

		void dropTargetWrapper_DragOver(object sender, QDragEventArgs e)
		{
			PInvoke.SetWindowPos(this.hwndDragWindow, W32.HWND_TOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE);
			bool flag = false;
			Point point = base.PointToClient(new Point(e.X, e.Y));
			ToolStripItem itemAt = base.GetItemAt(point);
			DragOverPart dragOverPart = DragOverPart.None;
			ItemIDList idlTarget = null;
			if (itemAt != null)
			{
				Rectangle bounds = itemAt.Bounds;
				bool flag2 = bounds.Bottom - point.Y >= point.Y - bounds.Top;
				dragOverPart = QDragDropHelper.MakeVerticalDragOverPart(bounds, point.Y);
				flag = (this.fUpperRegion != flag2);
				this.fUpperRegion = (flag2 && !(itemAt is ToolStripControlHost));
				bool flag3 = ((this.fUpperRegion && this.iItemDragOverRegion != 0) || (!this.fUpperRegion && this.iItemDragOverRegion != 1)) && itemAt == this.Items[this.Items.Count - 1];
				if (itemAt != this.tsiHover || this.iPreviousOverKeyState != e.KeyState || flag3 || this.previousPart != dragOverPart)
				{
					flag = true;
					this.iItemDragOverRegion = (this.fUpperRegion ? 0 : 1);
					this.qmiDropTarget = null;
					QMenuItem qmenuItem = itemAt as QMenuItem;
					if (qmenuItem != null)
					{
						bool flag4 = qmenuItem.Target == MenuTarget.File;
						bool flag5 = qmenuItem.Genre == MenuGenre.Application;
						if (flag3 && !this.fUpperRegion && !this.fFolderIsNotDropTarget)
						{
							if (this.DropToMenu != null)
							{
								this.fDrawDropHilite = false;
								e.Effect = DragDropEffects.Copy;
								this.dropToMenuIndex = -1;
							}
							else if (flag5)
							{
								this.fDrawDropHilite = true;
								e.Effect = DragDropEffects.None;
							}
							else
							{
								this.fDrawDropHilite = false;
								this.TrySetEffect(null, this, e, out idlTarget, DragOverPart.Center);
							}
							if (!flag4 && qmenuItem.HasDropDownItems && !qmenuItem.DropDown.Visible)
							{
								this.FireMouseMove(point);
							}
						}
						else if (flag4)
						{
							if (flag5 && this.DropToMenu == null)
							{
								this.fDrawDropHilite = true;
								this.CloseAllDropDown();
								e.Effect = DragDropEffects.None;
							}
							else if (this.TrySetEffect(qmenuItem, null, e, out idlTarget, dragOverPart))
							{
								this.fDrawDropHilite = true;
								this.qmiDropTarget = qmenuItem;
								qmenuItem.Select();
							}
							else
							{
								if (this.DropToMenu != null)
								{
									e.Effect = DragDropEffects.Copy;
									this.dropToMenuIndex = this.Items.IndexOf(itemAt) + (this.fUpperRegion ? 0 : 1);
								}
								else
								{
									this.TrySetEffect(null, this, e, out idlTarget, DragOverPart.Center);
								}
								this.fDrawDropHilite = false;
								this.CloseAllDropDown();
							}
						}
						else if (this.DropToMenu != null)
						{
							this.fDrawDropHilite = false;
							e.Effect = DragDropEffects.Copy;
							this.dropToMenuIndex = this.Items.IndexOf(itemAt) + (this.fUpperRegion ? 0 : 1);
							this.FireMouseMove(point);
						}
						else
						{
							this.fDrawDropHilite = true;
							this.qmiDropTarget = qmenuItem;
							if (this.TrySetEffect(qmenuItem, null, e, out idlTarget, DragOverPart.Center))
							{
								this.FireMouseMove(point);
							}
						}
					}
					else if (itemAt is ToolStripMenuItem && !itemAt.Enabled)
					{
						if (this.DropToMenu != null)
						{
							e.Effect = DragDropEffects.Copy;
							this.dropToMenuIndex = -1;
						}
						else
						{
							this.TrySetEffect(null, this, e, out idlTarget, DragOverPart.Center);
						}
						this.fDrawDropHilite = false;
					}
					else
					{
						e.Effect = DragDropEffects.None;
					}
				}
				else
				{
					e.Effect = this.previousOverEffects;
					this.dropToMenuIndex = this.Items.IndexOf(itemAt) + (this.fUpperRegion ? 0 : 1);
				}
				this.BeginScrollTimer(itemAt, point);
			}
			else
			{
				if (this.tsiHover != null)
				{
					flag = true;
				}
				e.Effect = DragDropEffects.None;
				this.dropToMenuIndex = -1;
			}
			this.tsiHover = itemAt;
			this.previousOverEffects = e.Effect;
			this.iPreviousOverKeyState = e.KeyState;
			this.previousPart = dragOverPart;
			if (flag)
			{
				base.Invalidate();
			}
			this.SetDropDescription(e, idlTarget, this.qmiDropTarget != null);
		}

		void dropTargetWrapper_DragLeave(object sender, EventArgs e)
		{
			this.fRespondModKeys = this.fRespondModKeysTemp;
			this.fRespondShftKey = this.fEnableShiftKeyTemp;
			this.tsiHover = null;
			this.qmiDropTarget = null;
			this.fSuppressMouseUp = true;
			this.iItemDragOverRegion = -1;
			this.previousOverEffects = DragDropEffects.None;
			this.iPreviousOverKeyState = -1;
			this.hwndDragWindow = IntPtr.Zero;
			this.dropToMenuIndex = -1;
			this.previousPart = DragOverPart.None;
			base.Invalidate();
		}

		void dropTargetWrapper_Drop(object sender, QDragEventArgs e)
		{
			this.fRespondModKeys = this.fRespondModKeysTemp;
			this.fRespondShftKey = this.fEnableShiftKeyTemp;
			try
			{
				byte[] array = (this.qmiDropTarget != null) ? this.qmiDropTarget.IDL : this.IDL;
				if (!ShellMethods.IsIDLNullOrEmpty(array))
				{
					e.TargetIDL = array;
					e.Continue = true;
					base.CancelClosingAncestors(true, false);
					base.ShowItemToolTipsEx = false;
					if (this.qmiDropTarget != null)
					{
						if (this.qmiDropTarget.HasDropDownItems)
						{
							this.qmiDropTarget.DropDown.Close(ToolStripDropDownCloseReason.AppFocusChange);
						}
						else
						{
							this.qmiDropTarget.OnFileDrop();
						}
					}
					else
					{
						this.fClosingPending = true;
					}
				}
				else if (this.DropToMenu != null)
				{
					e.Index = this.dropToMenuIndex;
					this.DropToMenu(this, e);
				}
			}
			finally
			{
				this.tsiHover = null;
				this.qmiDropTarget = null;
				this.iItemDragOverRegion = -1;
				this.previousOverEffects = DragDropEffects.None;
				this.iPreviousOverKeyState = -1;
				this.hwndDragWindow = IntPtr.Zero;
				this.dropToMenuIndex = -1;
				this.previousPart = DragOverPart.None;
			}
		}

		void dropTargetWrapper_AfterDrop(object sender, QDragEventArgs e)
		{
			base.CancelClosingAncestors(false, false);
			base.ShowItemToolTipsEx = true;
			if (this.fClosingPending)
			{
				base.Close(ToolStripDropDownCloseReason.AppFocusChange);
			}
		}

		bool TrySetEffect(QMenuItem qmi, FolderDropDownMenu ddmdt, QDragEventArgs e, out ItemIDList idlTarget, DragOverPart part = DragOverPart.Center)
		{
			ShellItem shellItem = null;
			idlTarget = null;
			if (qmi != null && part == DragOverPart.Center)
			{
				if (!ShellMethods.IsIDLNullOrEmpty(qmi.IDL))
				{
					shellItem = new ShellItem(qmi.IDL, IntPtr.Zero, ResolveOption.Silent, 200, false);
				}
				else if (qmi.Genre == MenuGenre.SubDirTip_QTGRootItem && qmi.Target != MenuTarget.File)
				{
					e.Effect = DragDropEffects.None;
					return true;
				}
			}
			else if (ddmdt != null && !this.fFolderIsNotDropTarget && !ShellMethods.IsIDLNullOrEmpty(ddmdt.IDL))
			{
				shellItem = new ShellItem(ddmdt.IDL, IntPtr.Zero, ResolveOption.Silent, 200, false);
			}
			if (shellItem != null)
			{
				IShellFolder shellFolder = null;
				object obj = null;
				try
				{
					using (shellItem)
					{
						IntPtr obj2;
						if (shellItem.IsDropTarget && ShellMethods.TryBindToParent(shellItem, out shellFolder, out obj2))
						{
							uint num = 0U;
							if (shellFolder.GetUIObjectOf(this.hwndDialogParent, 1, obj2.AsArray<IntPtr>(), COMGUIDS.IID_IDropTarget, ref num, out obj) == 0)
							{
								_IDropTarget idropTarget = obj as _IDropTarget;
								if (idropTarget != null && e.Data != null)
								{
									DragDropEffects allowedEffect = e.AllowedEffect;
									if (idropTarget.OleDragEnter(e.Data, e.KeyState, new POINT(e.X, e.Y), ref allowedEffect) == 0)
									{
										e.Effect = allowedEffect;
										idropTarget.OleDragLeave();
										idlTarget = shellItem.ItemIDList;
										return true;
									}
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
					QMarshal.ReleaseComObject(obj);
				}
			}
			e.Effect = DragDropEffects.None;
			return false;
		}

		void FireMouseMove(Point pntClient)
		{
			this.OnMouseLeave(EventArgs.Empty);
			this.OnMouseMove(new MouseEventArgs(Control.MouseButtons, 0, pntClient.X, pntClient.Y, 0));
		}

		void SetDropDescription(QDragEventArgs e, ItemIDList idlTarget, bool dropToItem)
		{
			if (e.Effect == DragDropEffects.None)
			{
				e.SetDescription(new DROPDESCRIPTION
				{
					type = DROPIMAGETYPE.INVALID
				});
				return;
			}
			if (!dropToItem && this.QueryDropDescription != null)
			{
				QDragEventArgs qdragEventArgs = new QDragEventArgs(e.Data, e.KeyState, e.X, e.Y, e.AllowedEffect, e.Effect);
				this.QueryDropDescription(this, qdragEventArgs);
				if (qdragEventArgs.DropDescription != null)
				{
					e.SetDescription(new DROPDESCRIPTION
					{
						szMessage = qdragEventArgs.DropDescription,
						type = DROPIMAGETYPE.COPY
					});
					return;
				}
			}
			if (idlTarget != null)
			{
				e.SetDescription(QDragDropHelper.CreateFileDropDescription(idlTarget, e.Effect));
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			if (!this.fFolderIsNotDropTarget)
			{
				if (this.tsiHover != null)
				{
					Rectangle bounds = this.tsiHover.Bounds;
					if (this.fDrawDropHilite)
					{
						return;
					}
					Color color = (QEnvironment.InNightMode && RendererProvider.Mode == MenuRenderingMode.Windows10) ? ShellColors.Text : Color.Black;
					using (Pen pen = new Pen(color, 2f))
					{
						using (Pen pen2 = new Pen(color, 1f))
						{
							if (this.fUpperRegion)
							{
								e.Graphics.DrawLine(pen, 3, bounds.Top, bounds.Right - 2, bounds.Top);
								e.Graphics.DrawLine(pen2, 3, bounds.Top - 3, 3, bounds.Top + 2);
								e.Graphics.DrawLine(pen2, 4, bounds.Top - 2, 4, bounds.Top + 1);
								e.Graphics.DrawLine(pen2, bounds.Right - 2, bounds.Top - 3, bounds.Right - 2, bounds.Top + 2);
								e.Graphics.DrawLine(pen2, bounds.Right - 3, bounds.Top - 2, bounds.Right - 3, bounds.Top + 1);
								return;
							}
							e.Graphics.DrawLine(pen, 3, bounds.Bottom, bounds.Right - 2, bounds.Bottom);
							e.Graphics.DrawLine(pen2, 3, bounds.Bottom - 3, 3, bounds.Bottom + 2);
							e.Graphics.DrawLine(pen2, 4, bounds.Bottom - 2, 4, bounds.Bottom + 1);
							e.Graphics.DrawLine(pen2, bounds.Right - 2, bounds.Bottom - 3, bounds.Right - 2, bounds.Bottom + 2);
							e.Graphics.DrawLine(pen2, bounds.Right - 3, bounds.Bottom - 2, bounds.Right - 3, bounds.Bottom + 1);
							return;
						}
					}
				}
				if (this.Editable && this.previousInsertionMarkedItemByKey != null)
				{
					Rectangle bounds2 = this.previousInsertionMarkedItemByKey.Bounds;
					Bitmap bitmap = this.imageStripCache[Graphic.SelectValueByScaling<ImageStripKey>(base.Scaling, ImageStripKey.Arrow96, ImageStripKey.Arrow120, ImageStripKey.Arrow144)][QEnvironment.RightToLeft ? 2 : 0];
					Size size = bitmap.Size;
					e.Graphics.DrawImage(bitmap, new Rectangle(new Point(Graphic.ScaleBy(base.Scaling, 2), bounds2.Bottom - size.Height / 2), size), new Rectangle(Point.Empty, size), GraphicsUnit.Pixel);
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (this.dropTargetWrapper != null)
			{
				this.dropTargetWrapper.Dispose();
				this.dropTargetWrapper = null;
			}
			if (this.imageStripCache != null)
			{
				this.imageStripCache.Dispose();
				this.imageStripCache = null;
			}
			if (this.timerScroll != null)
			{
				this.timerScroll.Dispose();
				this.timerScroll = null;
			}
			if (this.shellChangeNotifier != null)
			{
				this.shellChangeNotifier.Dispose();
				this.shellChangeNotifier = null;
			}
			if (this.lstShellChangePending != null)
			{
				this.lstShellChangePending.Clear();
			}
			base.Dispose(disposing);
		}

		protected override void OnItemClicked(ToolStripItemClickedEventArgs e)
		{
			if (this.fSuppressMouseUp)
			{
				this.fSuppressMouseUp = false;
				return;
			}
			base.OnItemClicked(e);
		}

		protected override void OnOpening(CancelEventArgs e)
		{
			if (!this.fIsRootMenu)
			{
				byte[] array = new byte[256];
				if (PInvoke.GetKeyboardState(array) && (array[161] & 128) != 0)
				{
					e.Cancel = true;
					return;
				}
			}
			base.OnOpening(e);
		}

		protected override void OnOpened(EventArgs e)
		{
			if (!this.fFolderIsNotDropTarget)
			{
				try
				{
					this.fContainsFileDropList = ShellMethods.ClipboardContainsFileDropList(true, true);
				}
				catch
				{
				}
				if ((base.OwnerItem == null || base.OwnerItem.Owner == null || !base.OwnerItem.Owner.RectangleToScreen(base.OwnerItem.Bounds).Contains(Control.MousePosition)) && (!this.fIsRootMenu || this.fShownByKey) && this.DisplayedItems.Count > 0 && this.fContainsFileDropList && !this.CanPasteTo(this.DisplayedItems[0]))
				{
					this.fKeyTargetIsThis = true;
					this.previousInsertionMarkedItemByKey = this.DisplayedItems[0];
				}
			}
			base.OnOpened(e);
		}

		protected override void OnClosed(ToolStripDropDownClosedEventArgs e)
		{
			this.fSuppressMouseUp = false;
			this.fDrawDropHilite = false;
			this.fClosingPending = false;
			this.iItemDragOverRegion = -1;
			this.fKeyTargetIsThis = false;
			this.previousInsertionMarkedItemByKey = null;
			this.StopWatchingShellChange();
			base.OnClosed(e);
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.fSuppressMouseUp = false;
			base.OnMouseDown(e);
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			bool flag = this.fKeyTargetIsThis;
			this.fKeyTargetIsThis = false;
			this.previousInsertionMarkedItemByKey = null;
			if (flag && !this.fFolderIsNotDropTarget)
			{
				base.Invalidate();
			}
			base.OnMouseMove(e);
		}

		public override bool PreProcessMessage(ref Message msg)
		{
			if (msg.Msg == 256 && this.ThumbnailOwnerHandle != IntPtr.Zero && PreviewTip.IsFullScreen && (!MenuUtility.InMenuLoop || !QEnvironment.MultiMonitor))
			{
				bool fRepeat = ((int)((long)msg.LParam) & 1073741824) != 0;
				int key;
				if ((key = (int)((long)msg.WParam)) == 229)
				{
					key = PInvoke.ImmGetVirtualKey(msg.HWnd);
				}
				if (PreviewTip.HandleKeyDown(key, fRepeat))
				{
					return true;
				}
			}
			return base.PreProcessMessage(ref msg);
		}

		protected override void OnPreviewKeyDown(PreviewKeyDownEventArgs e)
		{
			if ((e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Tab) && this.fContainsFileDropList && !this.fFolderIsNotDropTarget && !this.Editable)
			{
				bool flag = e.KeyCode == Keys.Up || e.KeyData == (Keys.LButton | Keys.Back | Keys.Shift);
				int i = 0;
				while (i < this.Items.Count)
				{
					ToolStripItem toolStripItem = this.Items[i];
					if (toolStripItem.Selected)
					{
						bool flag2;
						ToolStripItem nextItemVirtual = base.GetNextItemVirtual(i, !flag, out flag2);
						if (flag2 && !flag && !this.fEnterVirtualBottom && this.CanPasteTo(toolStripItem))
						{
							this.previousInsertionMarkedItemByKey = toolStripItem;
							this.fEnterVirtualBottom = true;
							this.fKeyTargetIsThis = true;
							base.Invalidate();
							return;
						}
						this.fEnterVirtualBottom = false;
						if (this.CanPasteTo(nextItemVirtual))
						{
							this.previousInsertionMarkedItemByKey = null;
							if (this.fKeyTargetIsThis)
							{
								base.Invalidate();
							}
							this.fKeyTargetIsThis = false;
							break;
						}
						this.previousInsertionMarkedItemByKey = nextItemVirtual;
						this.fKeyTargetIsThis = true;
						base.Invalidate();
						return;
					}
					else
					{
						i++;
					}
				}
			}
			base.OnPreviewKeyDown(e);
		}

		protected override bool ProcessCmdKey(ref Message m, Keys keyData)
		{
			bool flag = ((int)((long)m.LParam) & 1073741824) != 0;
			Keys keys = keyData & Keys.KeyCode;
			if ((keyData & Keys.Modifiers) == Keys.Control && this.Editable && !base.CurrentlyRenaming)
			{
				if (keys == Keys.V)
				{
					if (!flag)
					{
						this.PasteFiles();
					}
					return true;
				}
				if (keys == Keys.C)
				{
					if (!flag)
					{
						this.CopyCutFiles(false);
					}
					return true;
				}
				if (keys == Keys.X)
				{
					if (!flag)
					{
						this.CopyCutFiles(true);
					}
					return true;
				}
			}
			if (keys == Keys.Down || keyData == Keys.Tab)
			{
				if (this.fEnterVirtualBottom)
				{
					return true;
				}
			}
			else if (keys == Keys.Up || keyData == (Keys.LButton | Keys.Back | Keys.Shift))
			{
				this.fEnterVirtualBottom = false;
			}
			else if (keys == Keys.Delete)
			{
				if (this.fFolderIsNotDropTarget || !this.Editable)
				{
					return true;
				}
				if (base.CurrentlyRenaming)
				{
					return false;
				}
				if (flag)
				{
					return true;
				}
				if (keyData == Keys.Delete || keyData == (Keys.RButton | Keys.MButton | Keys.Back | Keys.Space | Keys.Shift))
				{
					this.DeleteFiles(keyData != Keys.Delete);
				}
				return true;
			}
			int num = (int)(keyData | (Keys)1048576);
			if (num == Config.ShortcutKeys[27])
			{
				if (!flag)
				{
					this.CopyFileNames(27);
				}
				return true;
			}
			if (num == Config.ShortcutKeys[181])
			{
				if (!flag)
				{
					this.CopyFileNames(181);
				}
				return true;
			}
			if (num == Config.ShortcutKeys[28])
			{
				if (!flag)
				{
					this.CopyFileNames(28);
				}
				return true;
			}
			if (num == Config.ShortcutKeys[31])
			{
				if (!flag)
				{
					this.CopyFileNames(31);
				}
				return true;
			}
			if (num == Config.ShortcutKeys[32])
			{
				if (!flag)
				{
					this.CopyFileNames(32);
				}
				return true;
			}
			if (num == Config.ShortcutKeys[29])
			{
				this.CopyCurrentPath(29);
				return true;
			}
			if (num == Config.ShortcutKeys[182])
			{
				this.CopyCurrentPath(182);
				return true;
			}
			if (num == Config.ShortcutKeys[30])
			{
				this.CopyCurrentPath(30);
				return true;
			}
			if (this.ThumbnailOwnerHandle != IntPtr.Zero && !base.CurrentlyRenaming && !MenuUtility.InMenuLoop)
			{
				int key = (int)keyData;
				if (keyData == Keys.ProcessKey)
				{
					key = PInvoke.ImmGetVirtualKey(m.HWnd);
				}
				if (PreviewTip.HandleKeyDown(key, flag))
				{
					return true;
				}
			}
			return base.ProcessCmdKey(ref m, keyData);
		}

		protected override void OnCommandKeyPressed(ToolStripItem itemToSelect)
		{
			if (this.Editable)
			{
				if (this.fContainsFileDropList)
				{
					if (this.CanPasteTo(itemToSelect))
					{
						this.previousInsertionMarkedItemByKey = null;
						if (this.fKeyTargetIsThis)
						{
							base.Invalidate();
						}
						this.fKeyTargetIsThis = false;
						return;
					}
					this.previousInsertionMarkedItemByKey = itemToSelect;
					this.fKeyTargetIsThis = true;
					base.Invalidate();
					return;
				}
				else
				{
					this.previousInsertionMarkedItemByKey = null;
					base.Invalidate();
				}
			}
		}

		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 48642 && base.Visible)
			{
				this.OnShellChangeNotified(m.WParam, m.LParam);
				m.Result = (IntPtr)1;
				return;
			}
			base.WndProc(ref m);
		}

		protected override bool CanCloseNowByEsc
		{
			get
			{
				return this.ThumbnailOwnerHandle == IntPtr.Zero || !PreviewTip.IsVisible;
			}
		}

		public void SetSuppressMouseUp()
		{
			this.fSuppressMouseUp = true;
		}

		public void SetShowingByKey(bool value)
		{
			this.fShownByKey = value;
		}

		public byte[] IDL
		{
			get
			{
				return this.idlThis;
			}
			set
			{
				this.idlThis = value;
			}
		}

		public void StartWatchingShellChange(IEnumerable<QMenuItem> qmisAffected)
		{
			if (!ShellMethods.IsIDLNullOrEmpty(this.idlThis))
			{
				if (this.lstShellChangePending == null)
				{
					this.lstShellChangePending = new List<QMenuItem>();
				}
				this.lstShellChangePending.AddRange(qmisAffected);
				if (this.shellChangeNotifier == null)
				{
					this.shellChangeNotifier = new ShellChangeNotifier(this.idlThis, base.Handle);
				}
			}
		}

		void StopWatchingShellChange()
		{
			if (this.lstShellChangePending != null)
			{
				this.lstShellChangePending.Clear();
			}
			if (this.shellChangeNotifier != null)
			{
				this.shellChangeNotifier.Dispose();
				this.shellChangeNotifier = null;
			}
		}

		public IntPtr ThumbnailOwnerHandle { get; set; }

		public bool OnceOpened { get; set; }

		public DateTime ModifiiedDate { get; set; }

		public GroupFileResolver GroupFileResolver { get; set; }

		public bool Editable { get; set; }

		void CloseAllDropDown()
		{
			foreach (object obj in this.DisplayedItems)
			{
				QMenuItem qmenuItem = ((ToolStripItem)obj) as QMenuItem;
				if (qmenuItem != null && qmenuItem.Selected)
				{
					if (qmenuItem.HasDropDownItems && qmenuItem.DropDown.Visible)
					{
						qmenuItem.HideDropDown();
					}
					ReflectionUtil.Unselect(qmenuItem);
					break;
				}
			}
		}

		void BeginScrollTimer(ToolStripItem item, Point pntClient)
		{
			int y = pntClient.Y;
			int height = item.Bounds.Height;
			if (base.CanScroll && ((double)y < (double)height * 0.5 + 11.0 || base.Height - (height + 11) < y))
			{
				if (this.timerScroll == null)
				{
					this.timerScroll = new Timer();
					this.timerScroll.Tick += this.timerScroll_Tick;
				}
				else if (this.timerScroll.Enabled)
				{
					return;
				}
				this.timerScroll.Tag = ((double)y < (double)height * 0.5 + 11.0);
				this.iScrollLine = 1;
				if (y < 16 || base.Height - 16 < y)
				{
					this.timerScroll.Interval = 100;
					if (y < 9 || base.Height - 9 < y)
					{
						this.iScrollLine = 2;
					}
				}
				else
				{
					this.timerScroll.Interval = 250;
				}
				this.fSuppressMouseMove_Scroll = true;
				this.timerScroll.Enabled = false;
				this.timerScroll.Enabled = true;
				return;
			}
			this.fSuppressMouseMove_Scroll = false;
			if (this.timerScroll != null)
			{
				this.timerScroll.Enabled = false;
			}
		}

		void timerScroll_Tick(object sender, EventArgs e)
		{
			this.timerScroll.Enabled = false;
			this.fSuppressMouseMove_Scroll = false;
			if (!base.IsDisposed && base.Visible)
			{
				base.ScrollMenu((bool)this.timerScroll.Tag, this.iScrollLine);
			}
		}

		bool CanPasteTo(ToolStripItem tsi)
		{
			if (this.Editable)
			{
				QMenuItem qmenuItem = tsi as QMenuItem;
				if (qmenuItem != null)
				{
					using (ShellItem shellItem = new ShellItem(qmenuItem.IDL, false))
					{
						return ShellMethods.CanPasteTo(shellItem);
					}
					return false;
				}
			}
			return false;
		}

		void PasteFiles()
		{
			if (ShellMethods.ClipboardContainsFileDropList(true, true))
			{
				byte[] array = null;
				QMenuItem qmenuItem = null;
				if (this.fKeyTargetIsThis)
				{
					array = this.idlThis;
				}
				else
				{
					foreach (object obj in this.DisplayedItems)
					{
						ToolStripItem toolStripItem = (ToolStripItem)obj;
						if (toolStripItem.Selected)
						{
							qmenuItem = (toolStripItem as QMenuItem);
							if (qmenuItem != null)
							{
								array = qmenuItem.IDL;
								break;
							}
							break;
						}
					}
				}
				if (array != null)
				{
					using (ShellItem shellItem = new ShellItem(array, false))
					{
						FileOperationSound.Play(OperationSound.Paste, false, false);
						if (shellItem.PasteInto(OperationLogger.LogSite.SubFolderMenu))
						{
							if (this.fKeyTargetIsThis)
							{
								base.Close(ToolStripDropDownCloseReason.CloseCalled);
							}
							else if (qmenuItem != null && qmenuItem.HasDropDownItems && qmenuItem.DropDown.Visible)
							{
								qmenuItem.DropDown.Close(ToolStripDropDownCloseReason.CloseCalled);
							}
						}
					}
				}
			}
		}

		void CopyCutFiles(bool fCut)
		{
			List<string> list = new List<string>();
			List<byte[]> list2 = new List<byte[]>();
			FolderDropDownMenu root = FolderDropDownMenu.GetRoot(this);
			if (root != null)
			{
				int num = 0;
				FolderDropDownMenu folderDropDownMenu = null;
				if (!FolderDropDownMenu.SearchCheckedItems(root, list, list2, fCut ? FileOperationVerb.Move : FileOperationVerb.Copy, true, ref num, ref folderDropDownMenu, null))
				{
					foreach (object obj in this.DisplayedItems)
					{
						ToolStripItem toolStripItem = (ToolStripItem)obj;
						if (toolStripItem.Selected)
						{
							QMenuItem qmenuItem = toolStripItem as QMenuItem;
							if (qmenuItem == null)
							{
								break;
							}
							using (ShellItem shellItem = new ShellItem(qmenuItem.IDL, false))
							{
								if (shellItem.Available && ((fCut && shellItem.CanMove) || (!fCut && shellItem.CanCopy)))
								{
									qmenuItem.IsCut = fCut;
									list2.Add(qmenuItem.IDL);
									if (shellItem.HasPath)
									{
										list.Add(qmenuItem.Path);
									}
									num = 1;
									folderDropDownMenu = this;
								}
								break;
							}
						}
					}
				}
				if (!this.fFolderIsNotDropTarget && num == 1 && list2.Count > 0 && folderDropDownMenu != null && folderDropDownMenu.idlThis != null)
				{
					using (ShellItem shellItem2 = new ShellItem(folderDropDownMenu.idlThis, false))
					{
						List<IntPtr> list3 = new List<IntPtr>();
						List<IntPtr> list4 = new List<IntPtr>();
						foreach (byte[] idl in list2)
						{
							IntPtr intPtr = ShellMethods.CreateIDL(idl);
							if (intPtr != IntPtr.Zero)
							{
								list4.Add(intPtr);
								list3.Add(PInvoke.ILFindLastID(intPtr));
							}
						}
						if (ShellMethods.SetClipboardFileDropPaths(shellItem2.PIDL, list3.ToArray(), fCut, this.hwndDialogParent, false))
						{
							this.fContainsFileDropList = true;
							FileOperationSound.Play(fCut ? OperationSound.Cut : OperationSound.Copy, false, false);
						}
						list4.FreePidls();
						return;
					}
				}
				if (list.Count > 0 && ShellMethods.SetClipboardFileDropPaths(list, fCut, this.hwndDialogParent))
				{
					this.fContainsFileDropList = true;
					FileOperationSound.Play(fCut ? OperationSound.Cut : OperationSound.Copy, false, false);
				}
			}
		}

		void CopyFileNames(int keyShortcut)
		{
			List<string> list = new List<string>();
			FolderDropDownMenu root = FolderDropDownMenu.GetRoot(this);
			if (root != null)
			{
				FolderDropDownMenu.SearchCheckedItems(root, list, false, true);
			}
			if (list.Count > 0)
			{
				if (keyShortcut == 31)
				{
					FileHashComputer.ShowForm(list);
					return;
				}
				if (keyShortcut == 32)
				{
					QHash.GetForPath(list, this.hwndDialogParent);
					this.ClearInsertionMark();
					return;
				}
				string text = string.Empty;
				foreach (string text2 in list)
				{
					if (text.Length > 0)
					{
						text += Environment.NewLine;
					}
					if (keyShortcut == 27)
					{
						text += text2;
					}
					else if (keyShortcut == 181)
					{
						text += PathString.GetUniversalName(text2);
					}
					else if (keyShortcut == 28)
					{
						text += PathString.GetFileName(text2);
					}
				}
				if (text.Length > 0)
				{
					ShellMethods.SetStringClipboard(text, true);
					this.ClearInsertionMark();
					return;
				}
			}
			else
			{
				foreach (object obj in this.DisplayedItems)
				{
					ToolStripItem toolStripItem = (ToolStripItem)obj;
					if (toolStripItem.Selected)
					{
						QMenuItem qmenuItem = toolStripItem as QMenuItem;
						if (qmenuItem != null && !string.IsNullOrEmpty(qmenuItem.Path))
						{
							if (keyShortcut == 27)
							{
								ShellMethods.SetStringClipboard(qmenuItem.Path, true);
							}
							else if (keyShortcut == 181)
							{
								ShellMethods.SetStringClipboard(PathString.GetUniversalName(qmenuItem.Path), true);
							}
							else if (keyShortcut == 28)
							{
								ShellMethods.SetStringClipboard(PathString.GetFileName(qmenuItem.Path), true);
							}
							else if (keyShortcut == 31)
							{
								FileHashComputer.ShowForm(new string[]
								{
									qmenuItem.Path
								});
							}
							else if (keyShortcut == 32)
							{
								QHash.GetForPath(new List<string>
								{
									qmenuItem.Path
								}, this.hwndDialogParent);
							}
							this.ClearInsertionMark();
							break;
						}
						break;
					}
				}
			}
		}

		void CopyCurrentPath(int keyShortcut)
		{
			using (ShellItem shellItem = new ShellItem(this.idlThis, false))
			{
				if (keyShortcut == 29)
				{
					if (shellItem.HasPath)
					{
						ShellMethods.SetStringClipboard(shellItem.Path, true);
					}
				}
				else if (keyShortcut == 182)
				{
					if (shellItem.HasPath)
					{
						ShellMethods.SetStringClipboard(PathString.GetUniversalName(shellItem.Path), true);
					}
				}
				else
				{
					ShellMethods.SetStringClipboard(shellItem.DisplayName, true);
				}
			}
		}

		void DeleteFiles(bool fNuke)
		{
			List<string> paths = new List<string>();
			List<byte[]> list = new List<byte[]>();
			List<QMenuItem> list2 = new List<QMenuItem>();
			FolderDropDownMenu root = FolderDropDownMenu.GetRoot(this);
			if (root != null)
			{
				int num = -1;
				int num2 = 0;
				FolderDropDownMenu folderDropDownMenu = null;
				if (!FolderDropDownMenu.SearchCheckedItems(root, paths, list, FileOperationVerb.Delete, false, ref num2, ref folderDropDownMenu, list2))
				{
					QMenuItem qmenuItem = base.GetSelectedItem() as QMenuItem;
					if (qmenuItem != null && !ShellMethods.IsIDLNullOrEmpty(qmenuItem.IDL))
					{
						list.Add(qmenuItem.IDL);
						list2.Add(qmenuItem);
						num = this.DisplayedItems.IndexOf(qmenuItem);
					}
				}
				if (list.Count > 0)
				{
					IntPtr[] pidls = list.AllocatePidls();
					IShellItemArray shellItemArray = ShellMethods.CreateShellItemArray(pidls);
					try
					{
						if (ShellFileOperation.Delete(shellItemArray, this.hwndDialogParent, fNuke ? FileOperationOptions.Nuke : FileOperationOptions.Normal, OperationLogger.LogSite.SubFolderMenu))
						{
							FileOperationSound.Play(OperationSound.Delete, false, false);
							foreach (QMenuItem qmenuItem2 in list2)
							{
								qmenuItem2.Dispose();
							}
							if (-1 < num && num < this.DisplayedItems.Count)
							{
								this.DisplayedItems[num].Select();
							}
							this.Refresh();
						}
					}
					finally
					{
						if (shellItemArray != null)
						{
							Marshal.ReleaseComObject(shellItemArray);
						}
						pidls.FreePidls();
					}
				}
			}
		}

		static FolderDropDownMenu GetRoot(FolderDropDownMenu ddmdt)
		{
			if (ddmdt.fIsRootMenu)
			{
				return ddmdt;
			}
			ToolStripItem ownerItem = ddmdt.OwnerItem;
			if (ownerItem != null)
			{
				ToolStrip owner = ownerItem.Owner;
				if (owner != null)
				{
					FolderDropDownMenu folderDropDownMenu = owner as FolderDropDownMenu;
					if (folderDropDownMenu != null)
					{
						return FolderDropDownMenu.GetRoot(folderDropDownMenu);
					}
				}
			}
			return null;
		}

		static void SearchCheckedItems(FolderDropDownMenu dropDown, List<string> paths, bool fCut, bool fSetCut)
		{
			foreach (ToolStripItem toolStripItem in dropDown.ItemsVirtual)
			{
				QMenuItem qmenuItem = toolStripItem as QMenuItem;
				if (qmenuItem != null)
				{
					if (qmenuItem.Checked)
					{
						if (!string.IsNullOrEmpty(qmenuItem.Path))
						{
							paths.Add(qmenuItem.Path);
							if (fSetCut)
							{
								qmenuItem.IsCut = fCut;
							}
						}
						else if (fSetCut)
						{
							qmenuItem.IsCut = false;
						}
					}
					else
					{
						if (fSetCut)
						{
							qmenuItem.IsCut = false;
						}
						if (qmenuItem.HasDropDownItems)
						{
							FolderDropDownMenu.SearchCheckedItems((FolderDropDownMenu)qmenuItem.DropDown, paths, fCut, fSetCut);
						}
					}
				}
			}
		}

		static bool SearchCheckedItems(FolderDropDownMenu dropDown, List<string> paths, List<byte[]> idls, FileOperationVerb operationVerb, bool fSetCut, ref int nLevel, ref FolderDropDownMenu dropDownDirectParent, List<QMenuItem> qmis = null)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (ToolStripItem toolStripItem in dropDown.ItemsVirtual)
			{
				QMenuItem qmenuItem = toolStripItem as QMenuItem;
				if (qmenuItem != null)
				{
					if (qmenuItem.Checked)
					{
						bool flag3 = false;
						if (!ShellMethods.IsIDLNullOrEmpty(qmenuItem.IDL))
						{
							using (ShellItem shellItem = new ShellItem(qmenuItem.IDL, false))
							{
								if ((operationVerb == FileOperationVerb.Move && shellItem.CanMove) || (operationVerb == FileOperationVerb.Copy && shellItem.CanCopy) || (operationVerb == FileOperationVerb.Delete && shellItem.CanDelete))
								{
									idls.Add(qmenuItem.IDL);
									if (fSetCut)
									{
										qmenuItem.IsCut = (operationVerb == FileOperationVerb.Move);
									}
									if (qmis != null)
									{
										qmis.Add(qmenuItem);
									}
									flag3 = true;
									if (!string.IsNullOrEmpty(qmenuItem.Path))
									{
										paths.Add(qmenuItem.Path);
									}
								}
							}
						}
						if (flag3)
						{
							flag2 = true;
							flag = true;
						}
						else if (fSetCut)
						{
							qmenuItem.IsCut = false;
						}
					}
					else
					{
						if (fSetCut)
						{
							qmenuItem.IsCut = false;
						}
						if (qmenuItem.HasDropDownItems)
						{
							flag |= FolderDropDownMenu.SearchCheckedItems((FolderDropDownMenu)qmenuItem.DropDown, paths, idls, operationVerb, fSetCut, ref nLevel, ref dropDownDirectParent, qmis);
						}
					}
				}
			}
			if (flag2)
			{
				nLevel++;
				dropDownDirectParent = dropDown;
			}
			return flag;
		}

		void ClearInsertionMark()
		{
			this.fContainsFileDropList = false;
			this.previousInsertionMarkedItemByKey = null;
			base.Invalidate();
		}

		void OnShellChangeNotified(IntPtr wParam, IntPtr lParam)
		{
			IntPtr ptr;
			int num;
			IntPtr intPtr = PInvoke.SHChangeNotification_Lock(wParam, (int)lParam, out ptr, out num);
			if (intPtr != IntPtr.Zero)
			{
				IShellFolder shellFolder = null;
				try
				{
					IntPtr intPtr2 = Marshal.ReadIntPtr(ptr);
					if (intPtr2 != IntPtr.Zero)
					{
						SHCNE shcne = (SHCNE)num;
						IntPtr pidl;
						if (shcne != SHCNE.DELETE && shcne != SHCNE.RMDIR)
						{
							if (shcne == SHCNE.UPDATEDIR)
							{
								List<QMenuItem> list = new List<QMenuItem>();
								foreach (QMenuItem qmenuItem in this.lstShellChangePending)
								{
									using (ShellItem shellItem = new ShellItem(qmenuItem.IDL, false))
									{
										if ((shellItem.HasPath && PathString.IsNetwork(shellItem.Path)) || !shellItem.Validate())
										{
											list.Add(qmenuItem);
										}
									}
								}
								foreach (QMenuItem qmenuItem2 in list)
								{
									if (qmenuItem2.HasDropDownItems && qmenuItem2.DropDown.Visible)
									{
										qmenuItem2.HideDropDown();
									}
									this.Items.Remove(qmenuItem2);
									this.lstShellChangePending.Remove(qmenuItem2);
									qmenuItem2.Dispose();
								}
							}
						}
						else if (ShellMethods.TryBindToParent(intPtr2, out shellFolder, out pidl))
						{
							QMenuItem qmenuItem3 = null;
							foreach (QMenuItem qmenuItem4 in this.lstShellChangePending)
							{
								using (ShellItem shellItem2 = new ShellItem(qmenuItem4.IDL, false))
								{
									if (ShellMethods.CompareIDs(pidl, shellItem2.LastPIDL, shellFolder))
									{
										qmenuItem3 = qmenuItem4;
										break;
									}
								}
							}
							if (qmenuItem3 == null)
							{
								foreach (object obj in this.Items)
								{
									QMenuItem qmenuItem5 = ((ToolStripItem)obj) as QMenuItem;
									if (qmenuItem5 != null)
									{
										using (ShellItem shellItem3 = new ShellItem(qmenuItem5.IDL, false))
										{
											if (ShellMethods.CompareIDs(pidl, shellItem3.LastPIDL, shellFolder))
											{
												qmenuItem3 = qmenuItem5;
												break;
											}
										}
									}
								}
							}
							if (qmenuItem3 != null)
							{
								if (qmenuItem3.HasDropDownItems && qmenuItem3.DropDown.Visible)
								{
									qmenuItem3.HideDropDown();
								}
								this.Items.Remove(qmenuItem3);
								this.lstShellChangePending.Remove(qmenuItem3);
								qmenuItem3.Dispose();
							}
						}
					}
				}
				catch (Exception)
				{
				}
				finally
				{
					if (shellFolder != null)
					{
						Marshal.ReleaseComObject(shellFolder);
					}
					PInvoke.SHChangeNotification_Unlock(intPtr);
				}
			}
		}

		void folderDropDownMenu_Renaming(object sender, QCancelEventArgs e)
		{
			using (ShellItem shellItem = new ShellItem(e.QMenuItem.IDL, false))
			{
				if (shellItem.Available && shellItem.IsFileSystem && shellItem.CanRename)
				{
					e.DisplayName = shellItem.DisplayName;
				}
				else
				{
					e.Cancel = true;
				}
			}
		}

		public void folderDropDownMenu_Renamed(object sender, QCancelEventArgs e)
		{
			QMenuItem qmenuItem = e.QMenuItem;
			string displayName = e.DisplayName;
			string b = PathString.SanitizeNameString(displayName);
			if (displayName.Length > 0 && displayName == b)
			{
				using (FileOperationProgressSink fileOperationProgressSink = new FileOperationProgressSink(true))
				{
					if (ShellMethods.Rename(qmenuItem.IDL, displayName, base.Handle, fileOperationProgressSink, false))
					{
						using (ShellItem shellItem = new ShellItem(fileOperationProgressSink.PIDL, false))
						{
							if (shellItem.Available)
							{
								byte[] array = shellItem.IDL;
								qmenuItem.Path = shellItem.Path;
								qmenuItem.IDL = shellItem.IDL;
								qmenuItem.OriginalTitle = shellItem.DisplayName;
								qmenuItem.Text = PathString.MakeMenuEllipsis(qmenuItem.OriginalTitle);
								qmenuItem.Name = qmenuItem.OriginalTitle;
								if (qmenuItem.IsLink)
								{
									array = qmenuItem.IDLTarget;
								}
								else
								{
									qmenuItem.TargetPath = qmenuItem.Path;
									qmenuItem.IDLTarget = shellItem.IDL;
								}
								if (qmenuItem.HasDropDownItems && qmenuItem.Target == MenuTarget.Folder)
								{
									FolderDropDownMenu folderDropDownMenu = qmenuItem.DropDown as FolderDropDownMenu;
									if (folderDropDownMenu != null)
									{
										qmenuItem.OnceOpened = false;
										folderDropDownMenu.DisposeAllItems();
										folderDropDownMenu.Items.Add(MenuUtility.CreateDummyItem(false));
										folderDropDownMenu.idlThis = array;
									}
								}
								return;
							}
						}
					}
				}
			}
			e.Cancel = true;
		}

		QDropTarget dropTargetWrapper;

		ShellChangeNotifier shellChangeNotifier;

		List<QMenuItem> lstShellChangePending;

		bool fIsRootMenu;

		bool fFolderIsNotDropTarget;

		bool fShownByKey;

		byte[] idlThis;

		IntPtr hwndDialogParent;

		bool fUpperRegion;

		DragOverPart previousPart = DragOverPart.None;

		int iPreviousOverKeyState = -1;

		DragDropEffects previousOverEffects;

		ToolStripItem tsiHover;

		QMenuItem qmiDropTarget;

		int dropToMenuIndex = -1;

		bool fDrawDropHilite;

		int iItemDragOverRegion = -1;

		bool fRespondModKeysTemp;

		bool fEnableShiftKeyTemp;

		bool fSuppressMouseUp;

		bool fClosingPending;

		bool fKeyTargetIsThis;

		bool fEnterVirtualBottom;

		bool fContainsFileDropList;

		ToolStripItem previousInsertionMarkedItemByKey;

		Timer timerScroll;

		int iScrollLine;

		ResourceCache<ImageStripKey, ImageStrip> imageStripCache = new ResourceCache<ImageStripKey, ImageStrip>(new Func<ImageStripKey, ImageStrip>(KeyResourceConverters.ToImageStrip), true);

		IntPtr hwndDragWindow;
	}
}
