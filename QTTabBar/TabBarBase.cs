using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using QTPlugin;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	public abstract class TabBarBase : BandObject
	{
		internal virtual bool IsBottomBar
		{
			get
			{
				return false;
			}
		}

		internal virtual bool IsVertical
		{
			get
			{
				return false;
			}
		}

		internal abstract TargetView TargetView { get; }

		protected Color HorizontalExplorerBarBackgroundColor
		{
			get
			{
				if (Config.Bool(Scts.DrawHorizontalExplorerBarBgColor))
				{
					return Config.ExplorerBarHrztBGColor;
				}
				if (!QEnvironment.InNightMode)
				{
					return Config.Default.ExplorerBarHrztBGColor;
				}
				return ShellColors.Default;
			}
		}

		protected Color VerticalExplorerBarBackgroundColor
		{
			get
			{
				if (Config.Bool(Scts.DrawVerticalExplorerBarBgColor))
				{
					return Config.ExplorerBarVertBGColor;
				}
				if (!QEnvironment.InNightMode)
				{
					return Config.Default.ExplorerBarVertBGColor;
				}
				return ShellColors.Default;
			}
		}

		internal TabManagerBase TabManager
		{
			get
			{
				return this.tabManager;
			}
		}

		protected abstract bool IsTabSubFolderMenuVisible { get; }

		internal abstract SubFolderTipSource BarTipSource { get; }

		internal abstract SubFolderTipSource TabTipSource { get; }

		protected abstract int CalcBandHeight(int count);

		protected override void OnExplorerAttached()
		{
			this.tabControl.Dpi = ExplorerManager.WindowDpi;
			base.OnExplorerAttached();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			if (this.IsBottomBar)
			{
				Graphic.FillRectangleRTL(e.Graphics, this.HorizontalExplorerBarBackgroundColor, e.ClipRectangle, QEnvironment.RightToLeft);
				return;
			}
			base.OnPaintBackground(e);
		}

		protected override void OnSizeChanged(EventArgs e)
		{
			base.OnSizeChanged(e);
			base.PerformLayout();
		}

		public override int TranslateAcceleratorIO(ref MSG msg)
		{
			try
			{
				if (msg.message == 256)
				{
					Keys keys = (Keys)((long)msg.wParam);
					bool flag = ((int)((long)msg.lParam) & 1073741824) != 0;
					if (keys <= Keys.Return)
					{
						if (keys == Keys.Back)
						{
							return 0;
						}
						if (keys != Keys.Tab)
						{
							if (keys != Keys.Return)
							{
								goto IL_367;
							}
							goto IL_1A5;
						}
					}
					else if (keys <= Keys.Delete)
					{
						switch (keys)
						{
						case Keys.Escape:
							if (this.tabControl.Focused && !this.IsTabSubFolderMenuVisible)
							{
								this.explorerManager.FocusListView(this.TargetView);
								goto IL_367;
							}
							goto IL_367;
						case Keys.IMEConvert:
						case Keys.IMENonconvert:
						case Keys.IMEAccept:
						case Keys.IMEModeChange:
						case Keys.Prior:
						case Keys.Next:
							goto IL_367;
						case Keys.Space:
							goto IL_1A5;
						case Keys.End:
						case Keys.Home:
							if (this.tabControl.Focused && !this.IsTabSubFolderMenuVisible && this.tabControl.FocusNextTab(keys == Keys.Home, true))
							{
								return 0;
							}
							goto IL_367;
						case Keys.Left:
						case Keys.Right:
						{
							if (!this.tabControl.Focused || this.IsTabSubFolderMenuVisible)
							{
								goto IL_367;
							}
							bool fBack = keys == Keys.Left;
							if (this.tabControl.FocusNextTab(fBack, false))
							{
								return 0;
							}
							goto IL_367;
						}
						case Keys.Up:
						case Keys.Down:
							if (Config.Bool(Scts.TabFolderIconShowMenu) && this.tabControl.Focused && !this.IsTabSubFolderMenuVisible && (flag || this.tabControl.PerformFocusedFolderIconClick(true, keys == Keys.Up)))
							{
								return 0;
							}
							goto IL_367;
						default:
							if (keys != Keys.Delete)
							{
								goto IL_367;
							}
							if (this.tabControl.Focused && !this.IsTabSubFolderMenuVisible)
							{
								int focusedTabIndex = this.tabControl.GetFocusedTabIndex();
								if (-1 < focusedTabIndex && focusedTabIndex < this.tabControl.TabCount)
								{
									bool flag2 = focusedTabIndex == this.tabControl.TabCount - 1;
									bool flag3 = flag2 && focusedTabIndex == this.tabControl.SelectedIndex;
									if (this.tabManager.Close(this.tabControl.Tabs[focusedTabIndex], false, false, false, false) && flag2 && !flag3)
									{
										this.tabControl.FocusNextTab(true, false);
									}
								}
								return 0;
							}
							goto IL_367;
						}
					}
					else if (keys != Keys.Apps)
					{
						if (keys != Keys.F6)
						{
							goto IL_367;
						}
					}
					else
					{
						if (flag || MenuUtility.InMenuLoop)
						{
							return 0;
						}
						int focusedTabIndex2 = this.tabControl.GetFocusedTabIndex();
						if (-1 < focusedTabIndex2 && focusedTabIndex2 < this.tabControl.TabCount && !this.IsTabSubFolderMenuVisible)
						{
							this.ShowTabMenu(focusedTabIndex2);
							return 0;
						}
						goto IL_367;
					}
					if (this.IsTabSubFolderMenuVisible)
					{
						goto IL_367;
					}
					bool flag4 = Control.ModifierKeys == Keys.Shift;
					if (this.tabControl.Focused)
					{
						if (this.tabControl.FocusNextTab(flag4, false))
						{
							return 0;
						}
						if (flag4)
						{
							return 1;
						}
						if (this.toolStrip != null && this.toolStrip.Dock != DockStyle.None)
						{
							this.toolStrip.Focus();
							return 0;
						}
						return 1;
					}
					else
					{
						if (this.toolStrip == null || !this.toolStrip.Focused)
						{
							return 1;
						}
						if (flag4)
						{
							this.tabControl.OnUIActivate(true);
							return 0;
						}
						return 1;
					}
					IL_1A5:
					if (flag || this.tabControl.SelectFocusedTab())
					{
						this.explorerManager.FocusListView(this.TargetView);
						return 0;
					}
				}
				IL_367:;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return base.TranslateAcceleratorIO(ref msg);
		}

		public unsafe override int UIActivateIO(bool fActivate, MSG* msg)
		{
			try
			{
				if (fActivate && msg != null && msg->message == 256)
				{
					this.tabControl.OnUIActivate(false);
				}
				return 0;
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 1;
		}

		internal override bool KeepOtherToolbarShrunken
		{
			get
			{
				return this.tabControl.GetTabMouseOn() != null;
			}
		}

		internal override void RefreshThemeColors()
		{
			QTabControl qtabControl = this.tabControl;
			if (qtabControl != null)
			{
				qtabControl.InitializeColors();
			}
			this.UpdateNavButtonsImage();
			this.Refresh();
		}

		protected void OnItemDrag(ItemDragEventArgs e)
		{
			this.tabDragSource = (QTabItem)e.Item;
			this.explorerManager.tabDragSourceInTheWindow = this.tabDragSource;
			this.indexDragSourceTab = this.tabControl.Tabs.IndexOf(this.tabDragSource);
			if (!Config.Bool(Scts.TabIsNotDragSource))
			{
				if (Config.Bool(Scts.TabDragDropCreateWindow) ^ Control.ModifierKeys == Keys.Alt)
				{
					this.OnItemDragSavingSelection();
					using (QDataObject qdataObject = this.tabDragSource.CreateDataObject())
					{
						Rectangle itemBackgroundRect = this.tabControl.GetItemBackgroundRect(this.tabDragSource);
						Point dragStartPoint = this.tabControl.DragStartPoint;
						dragStartPoint.Offset(-itemBackgroundRect.X, -itemBackgroundRect.Y);
						using (QDragDropHelper qdragDropHelper = new QDragDropHelper(this.CreateTabScreenShot(this.tabDragSource)))
						{
							qdragDropHelper.InitializeFromBitmap(qdataObject, dragStartPoint, ColorTranslator.ToWin32(Color.Magenta), this.tabControl.Handle);
						}
						this.dataObjectFromTab = qdataObject;
						this.fTabDragDropCancelled = false;
						DragDropEffects dragDropEffects;
						try
						{
							QDragSourceHelper.NotFileDragDrop = true;
							this.qdropTarget.UseHelper = true;
							dragDropEffects = this.tabControl.DoDragDrop(qdataObject, DragDropEffects.Copy | DragDropEffects.Move | DragDropEffects.Link);
						}
						finally
						{
							QDragSourceHelper.NotFileDragDrop = false;
							this.qdropTarget.UseHelper = false;
							this.dataObjectFromTab = null;
						}
						if (qdataObject.QueryDataFormats(ClipboardFormats.TabCancel))
						{
							this.fTabDragDropCancelled = true;
						}
						if (!this.fTabDragDropCancelled)
						{
							IntPtr intPtr = PInvoke.WindowFromPoint(Control.MousePosition);
							int num;
							int windowThreadProcessId = PInvoke.GetWindowThreadProcessId(intPtr, out num);
							bool flag;
							if (dragDropEffects == DragDropEffects.None)
							{
								flag = (this.tabControl.GetTabMouseOn() != this.tabDragSource || windowThreadProcessId != this.explorerManager.ThreadID || num != this.explorerManager.ProcessID);
							}
							else
							{
								try
								{
									using (Process processById = Process.GetProcessById(num))
									{
										flag = (processById.ProcessName != "explorer");
									}
								}
								catch
								{
									flag = true;
								}
							}
							if (flag)
							{
								bool closeOnSeparatedByDrag = this.CloseOnSeparatedByDrag;
								if (closeOnSeparatedByDrag && this.tabControl.TabCount == 1 && !this.tabDragSource.Locked)
								{
									this.explorerManager.MoveWindow(Control.MousePosition, 0, 0);
								}
								else if (this.DelegateOpen(this.tabDragSource, true) && closeOnSeparatedByDrag)
								{
									this.OnItemDragSeparatingTab(false);
								}
							}
							else if (this.CloseOnSeparatedByDrag)
							{
								bool flag2 = this.IsWindowOtherViewBar(intPtr);
								if (windowThreadProcessId != this.explorerManager.ThreadID || num != this.explorerManager.ProcessID || flag2)
								{
									this.OnItemDragSeparatingTab(flag2);
								}
							}
						}
						goto IL_344;
					}
				}
				ShellMethods.DoDragDrop(this.tabDragSource.CurrentIDL, DragDropEffects.Copy | DragDropEffects.Move | DragDropEffects.Link, true);
			}
			else
			{
				using (QDataObject qdataObject2 = new QDataObject())
				{
					IntPtr intPtr2 = PInvoke.GlobalAlloc(66U, (IntPtr)4);
					if (intPtr2 != IntPtr.Zero)
					{
						Marshal.WriteInt32(PInvoke.GlobalLock(intPtr2), this.tabDragSource.ID);
						PInvoke.GlobalUnlock(intPtr2);
						FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.TabInternal, TYMED.TYMED_HGLOBAL);
						STGMEDIUM stgmedium = new STGMEDIUM
						{
							tymed = TYMED.TYMED_HGLOBAL,
							unionmember = intPtr2
						};
						qdataObject2.SetData(ref formatetc, ref stgmedium, true);
						this.tabControl.DoDragDrop(qdataObject2, DragDropEffects.Copy | DragDropEffects.Move | DragDropEffects.Link);
					}
				}
			}
			IL_344:
			this.tabDragSource = null;
			this.explorerManager.tabDragSourceInTheWindow = null;
			this.indexDragSourceTab = -1;
		}

		protected abstract void OnItemDragSeparatingTab(bool fDoNotCloseWindow = false);

		protected abstract void OnItemDragSavingSelection();

		protected void OnDragSourceGiveFeedback(GiveFeedbackEventArgs e)
		{
			if (this.dataObjectFromTab != null)
			{
				FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.IsShowingLayered, TYMED.TYMED_HGLOBAL);
				if (this.dataObjectFromTab.QueryGetData(ref formatetc) == 0)
				{
					using (GlobalMemoryObject globalMemoryObject = this.dataObjectFromTab.Extract(ClipboardFormats.IsShowingLayered))
					{
						if (globalMemoryObject != null && globalMemoryObject.Pointer != IntPtr.Zero)
						{
							int size = globalMemoryObject.Size;
							byte[] array = new byte[size];
							Marshal.Copy(globalMemoryObject.Pointer, array, 0, size);
							using (MemoryStream memoryStream = new MemoryStream(array))
							{
								using (BinaryReader binaryReader = new BinaryReader(memoryStream))
								{
									if (binaryReader.ReadBoolean())
									{
										e.UseDefaultCursors = false;
										Cursor.Current = Cursors.Arrow;
										return;
									}
								}
							}
						}
					}
				}
			}
			e.UseDefaultCursors = true;
		}

		protected void OnDragSourceQueryContinueDrag(QueryContinueDragEventArgs e)
		{
			if (e.EscapePressed)
			{
				e.Action = DragAction.Cancel;
				this.fTabDragDropCancelled = true;
			}
		}

		internal Bitmap CreateTabScreenShot(QTabItem tab)
		{
			Rectangle itemBackgroundRect = this.tabControl.GetItemBackgroundRect(tab);
			Bitmap bitmap = new Bitmap(itemBackgroundRect.Width, itemBackgroundRect.Height);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				this.tabControl.DrawTabDragImage(graphics, tab, itemBackgroundRect.Size);
			}
			return bitmap;
		}

		protected bool CloseOnSeparatedByDrag
		{
			get
			{
				Keys modifierKeys = Control.ModifierKeys;
				return modifierKeys != Keys.Control && (Config.Bool(Scts.CloseTabOnSeparated) || modifierKeys == Keys.Shift);
			}
		}

		bool IsWindowOtherViewBar(IntPtr hwnd)
		{
			foreach (TabBarBase tabBarBase in this.explorerManager.Toolbars.TabBars)
			{
				if (tabBarBase != this && PInvoke.IsChild(tabBarBase.Handle, hwnd))
				{
					return true;
				}
			}
			return false;
		}

		protected void InitializeDropTarget()
		{
			this.qdropTarget = new QDropTarget(this, false);
			this.qdropTarget.DragEnter += this.qdropTarget_DragEnter;
			this.qdropTarget.DragOver += this.qdropTarget_DragOver;
			this.qdropTarget.DragLeave += this.qdropTarget_DragLeave;
			this.qdropTarget.Drop += this.qdropTarget_Drop;
		}

		protected void RefreshAfterDragEnd()
		{
			this.tabDropTarget = null;
			this.pntDragOnTabBarPrevious = Point.Empty;
			this.keysDragOnTabBarPrevious = Keys.None;
			this.firstClipboardFormat = 0;
			this.HideDropTargetToolTip();
		}

		void qdropTarget_DragEnter(object sender, QDragEventArgs e)
		{
			e.Continue = e.Data.QueryDataFormats(new ushort[]
			{
				ClipboardFormats.ShellIDList,
				15,
				ClipboardFormats.Tab,
				ClipboardFormats.TabInternal,
				ClipboardFormats.Groups
			}, out this.firstClipboardFormat);
			this.fDataSourceContainsFile = (this.firstClipboardFormat == ClipboardFormats.ShellIDList || this.firstClipboardFormat == 15);
			this.draggingGroupNames = null;
			if (this.firstClipboardFormat == ClipboardFormats.Groups)
			{
				this.draggingGroupNames = e.Data.ExtractGroupNames();
			}
		}

		void qdropTarget_DragOver(object sender, QDragEventArgs e)
		{
			DragDropEffects dragDropEffects = DragDropEffects.None;
			int num = -1;
			Keys modifierKeys = Control.ModifierKeys;
			bool flag = true;
			bool flag2 = false;
			QTabItem tabMouseOn = this.tabControl.GetTabMouseOn();
			if (tabMouseOn != this.tabDropTarget)
			{
				this.HideTabSubFolderMenu();
				this.fToggleTabMenu = false;
				flag = false;
			}
			this.tabDropTarget = tabMouseOn;
			if (tabMouseOn != null)
			{
				if (tabMouseOn == this.tabDragSource)
				{
					flag2 = true;
				}
				else if (e.ItemCount > 0)
				{
					Point point = this.tabControl.PointToClient(new Point(e.X, e.Y));
					Rectangle scrolledBounds = tabMouseOn.ScrolledBounds;
					bool flag3 = this.firstClipboardFormat == ClipboardFormats.Tab || this.firstClipboardFormat == ClipboardFormats.TabInternal || !Config.Bool(Scts.TabIsDropTarget) || (this.tabDragSource != null && (Config.Bool(Scts.TabIsNotDragSource) || Config.Bool(Scts.TabIsNotDragSourceToTab)));
					int num2 = flag3 ? (scrolledBounds.Width / 2) : Math.Min(Math.Max(scrolledBounds.Width / 5, 16), 64);
					bool flag4 = scrolledBounds.X + num2 >= point.X ^ this.tabControl.IsRightToLeft;
					bool flag5 = scrolledBounds.Right - num2 <= point.X ^ this.tabControl.IsRightToLeft;
					if (e.FolderCount > 0 && (flag4 || flag5))
					{
						dragDropEffects = ((this.tabDragSource != null) ? ((Control.ModifierKeys.HasFlag(Keys.Control) ? DragDropEffects.Copy : DragDropEffects.Move) & e.AllowedEffect) : DragDropEffects.Link);
						if (dragDropEffects == DragDropEffects.None)
						{
							dragDropEffects = DragDropEffects.Link;
						}
						if (flag4)
						{
							num = this.tabControl.Tabs.IndexOf(tabMouseOn);
						}
						else
						{
							num = this.tabControl.Tabs.IndexOf(tabMouseOn) + 1;
						}
						this.ShowOpenTabTooltip(e.Location, modifierKeys, e.FolderCount, true, flag5);
					}
					else
					{
						if (!flag3)
						{
							using (ShellItem shellItem = new ShellItem(tabMouseOn.CurrentIDL, IntPtr.Zero, ResolveOption.Silent, 200, !flag))
							{
								if (shellItem.Available)
								{
									ShellMethods.CanDropTo(e.Data, shellItem, TabBarBase.TranslateKeyState(e.KeyState), e.AllowedEffect, out dragDropEffects, true);
									this.ShowDropTargetToolTip(tabMouseOn, dragDropEffects, e.ItemCount);
									goto IL_3EB;
								}
								flag2 = true;
								goto IL_3EB;
							}
						}
						this.ShowDropTargetToolTip(tabMouseOn, dragDropEffects, e.ItemCount);
					}
				}
			}
			else
			{
				this.tabDropTargetTooltip = null;
				if (this.tabDragSource == null && Config.Bool(Scts.TabBarIsNotDropTatget))
				{
					flag2 = true;
				}
				else if (this.firstClipboardFormat == ClipboardFormats.Groups)
				{
					dragDropEffects = (Config.Bool(Scts.TabBarIsNotDropTatget) ? DragDropEffects.None : DragDropEffects.Move);
					if (dragDropEffects != DragDropEffects.None && this.draggingGroupNames != null && this.draggingGroupNames.Length != 0)
					{
						this.ShowOpenGroupTooltip(e.Location, modifierKeys, this.draggingGroupNames);
					}
					else
					{
						flag2 = true;
					}
				}
				else if (e.FolderCount > 0)
				{
					bool flag6 = modifierKeys.HasFlag(Keys.Control) || !Config.Bool(Scts.NoSameTab) || Config.Bool(Scts.AllowSameTabIfDropped);
					if (Config.Bool(Scts.TabBarIsNotDropTatget) || (this.tabDragSource != null && (Config.Bool(Scts.TabIsNotDragSource) || Config.Bool(Scts.TabIsNotDragSourceToBar) || !flag6)))
					{
						if (this.tabDragSource != null)
						{
							if (this.indexDragSourceTab == this.tabControl.TabCount - 1)
							{
								flag2 = true;
							}
							else
							{
								dragDropEffects = (e.AllowedEffect.HasFlag(DragDropEffects.Move) ? DragDropEffects.Move : DragDropEffects.Link);
								num = this.tabControl.TabCount;
							}
						}
						else
						{
							flag2 = true;
						}
					}
					else
					{
						dragDropEffects = (((this.tabDragSource != null) ? DragDropEffects.Copy : DragDropEffects.Link) & e.AllowedEffect);
						if (dragDropEffects == DragDropEffects.None)
						{
							dragDropEffects = DragDropEffects.Link;
						}
						this.ShowOpenTabTooltip(e.Location, modifierKeys, e.FolderCount, false, false);
					}
				}
				else
				{
					flag2 = true;
				}
				this.tabControl.NotifyDragHover(e.Location, true);
			}
			IL_3EB:
			if (num != -1 && this.tabDragSource != null && !Control.ModifierKeys.HasFlag(Keys.Control) && (num == this.indexDragSourceTab || num == this.indexDragSourceTab + 1))
			{
				num = -1;
				dragDropEffects = DragDropEffects.None;
				flag2 = true;
			}
			this.tabControl.InsertionPoint = num;
			e.Effect = dragDropEffects;
			if (flag2)
			{
				this.HideDropTargetToolTip();
			}
		}

		void qdropTarget_DragLeave(object sender, EventArgs e)
		{
			this.RefreshAfterDragEnd();
			if (!this.tabControl.ClearInsertion())
			{
				this.tabControl.Refresh();
			}
			this.tabControl.NotifyDragHover(Point.Empty, false);
		}

		void qdropTarget_Drop(object sender, QDragEventArgs e)
		{
			this.RefreshAfterDragEnd();
			QTabItem tabMouseOn = this.tabControl.GetTabMouseOn();
			if (tabMouseOn == null)
			{
				if (this.tabDragSource != null)
				{
					bool flag = !Config.Bool(Scts.TabBarIsNotDropTatget) && !Config.Bool(Scts.TabIsNotDragSource) && !Config.Bool(Scts.TabIsNotDragSourceToBar) && (Control.ModifierKeys == Keys.Control || !Config.Bool(Scts.NoSameTab) || Config.Bool(Scts.AllowSameTabIfDropped));
					if (!Config.Bool(Scts.TabBarIsNotDropTatget) && Control.ModifierKeys == (Keys.Shift | Keys.Control))
					{
						this.DelegateOpen(this.tabDragSource, false);
					}
					else if (flag)
					{
						this.tabManager.Clone(this.tabDragSource, null, true, this.tabControl.TabCount);
					}
					else
					{
						this.tabControl.Tabs.Swap(this.indexDragSourceTab, this.tabControl.TabCount - 1);
					}
				}
				else if (this.HandleDragDropToTabBar(e.Data, -1))
				{
					if (this.explorerManager.tabDragSourceInTheWindow != null && this.CloseOnSeparatedByDrag)
					{
						this.explorerManager.tabDragSourceInTheWindow.Close(true);
					}
				}
				else if (!this.HandleDragDropToTabBar_GroupCommand(e.Data) && this.HandleTabDropFromOtherTabBar(e.Data, -1))
				{
					e.Effect = DragDropEffects.Move;
				}
			}
			else if (tabMouseOn != this.tabDragSource)
			{
				if (this.tabControl.GetInsertionPoint() != -1)
				{
					if (this.indexDragSourceTab != -1)
					{
						if (Control.ModifierKeys == Keys.Control)
						{
							this.tabManager.Clone(this.tabDragSource, null, true, this.tabControl.GetInsertionPoint());
						}
						else
						{
							int num = this.tabControl.GetInsertionPoint();
							if (num > this.indexDragSourceTab)
							{
								num--;
							}
							this.tabControl.Tabs.Swap(this.indexDragSourceTab, num);
						}
					}
					else if (!this.HandleDragDropToTabBar(e.Data, this.tabControl.GetInsertionPoint()))
					{
						this.HandleTabDropFromOtherTabBar(e.Data, this.tabControl.GetInsertionPoint());
					}
				}
				else if (Config.Bool(Scts.TabIsDropTarget) && !ShellMethods.IsIDLNullOrEmpty(tabMouseOn.CurrentIDL))
				{
					e.TargetIDL = tabMouseOn.CurrentIDL;
					e.KeyState = TabBarBase.TranslateKeyState(e.KeyState);
					e.Continue = true;
				}
			}
			this.tabControl.ClearInsertion();
			this.tabControl.NotifyDragHover(Point.Empty, false);
		}

		void ShowOpenTabTooltip(Point pntScreen, Keys modKeys, int folderCount, bool fInsertion, bool fInsertNext)
		{
			if (this.pntDragOnTabBarPrevious != pntScreen || this.keysDragOnTabBarPrevious != modKeys)
			{
				this.pntDragOnTabBarPrevious = pntScreen;
				this.keysDragOnTabBarPrevious = modKeys;
				bool isTabBarAtMaximizedWindowBottom = this.IsTabBarAtMaximizedWindowBottom;
				Point mousePosition;
				if (fInsertion)
				{
					int insertionPoint = this.tabControl.GetInsertionPoint();
					if (this.insertionTooltipPreviousIndex == insertionPoint && this.insertionTooltipPreviousIndex != -1 && this.lastKeyState == modKeys)
					{
						return;
					}
					this.lastKeyState = modKeys;
					this.insertionTooltipPreviousIndex = insertionPoint;
					if (-1 >= insertionPoint || insertionPoint > this.tabControl.TabCount)
					{
						this.HideDropTargetToolTip();
						return;
					}
					if (insertionPoint == this.tabControl.TabCount)
					{
						Rectangle tabRect = this.tabControl.GetTabRect(this.tabControl.Tabs[this.tabControl.TabCount - 1]);
						mousePosition = new Point(this.tabControl.IsRightToLeft ? tabRect.Left : tabRect.Right, isTabBarAtMaximizedWindowBottom ? (tabRect.Top - Graphic.ScaleBy(base.Scaling, 8)) : (tabRect.Bottom + 16));
					}
					else
					{
						QTabItem qtabItem = this.tabControl.Tabs[insertionPoint];
						TabHorizontalPosition tabHorizontalPosition = this.tabControl.IsRightToLeft ? TabHorizontalPosition.Right : TabHorizontalPosition.Left;
						if (qtabItem.HorizontalPosition == tabHorizontalPosition && fInsertNext && insertionPoint != 0)
						{
							Rectangle tabRect2 = this.tabControl.GetTabRect(this.tabControl.Tabs[insertionPoint - 1]);
							mousePosition = new Point(this.tabControl.IsRightToLeft ? tabRect2.Left : (tabRect2.Right + 16), isTabBarAtMaximizedWindowBottom ? (tabRect2.Top - Graphic.ScaleBy(base.Scaling, 8)) : (tabRect2.Bottom + 16));
						}
						else
						{
							Rectangle tabRect3 = this.tabControl.GetTabRect(this.tabControl.Tabs[insertionPoint]);
							mousePosition = new Point(this.tabControl.IsRightToLeft ? tabRect3.Right : tabRect3.Left, isTabBarAtMaximizedWindowBottom ? (tabRect3.Top - Graphic.ScaleBy(base.Scaling, 8)) : (tabRect3.Bottom + 16));
						}
					}
					PInvoke.MapWindowPoints(this.tabControl.Handle, IntPtr.Zero, ref mousePosition, 1);
					this.tabDropTargetTooltip = null;
					this.lastDropDownEffects = DragDropEffects.None;
					if (this.timerDragOver != null)
					{
						this.timerDragOver.Enabled = false;
					}
				}
				else
				{
					mousePosition = Control.MousePosition;
					mousePosition.X += Graphic.ScaleBy(ExplorerManager.WindowScaling, this.tabControl.IsRightToLeft ? -32 : 16);
					mousePosition.Y += Graphic.ScaleBy(ExplorerManager.WindowScaling, isTabBarAtMaximizedWindowBottom ? 0 : 24);
					this.insertionTooltipPreviousIndex = -1;
				}
				bool flag = !fInsertion && modKeys == (Keys.Shift | Keys.Control);
				bool flag2 = this.tabDragSource != null && modKeys != Keys.Control && ((Config.Bool(Scts.NoSameTab) && !Config.Bool(Scts.AllowSameTabIfDropped)) || fInsertion);
				string str = StringResources.PluralizeWithFormat(StringResources.Global._Global[0], folderCount);
				string strTitle = flag ? StringResources.TabBar.DragAndDrop[9] : (flag2 ? StringResources.TabBar.DragAndDrop[8] : StringResources.TabBar.DragAndDrop[7]);
				this.ShowDropTargetTooltipCore(mousePosition, str, strTitle, (flag || flag2) ? null : this.iconCache[IconCacheKey.Copy, base.Scaling], ToolTipIcon.None, isTabBarAtMaximizedWindowBottom);
			}
		}

		void ShowDropTargetToolTip(QTabItem tab, DragDropEffects effects, int nItems)
		{
			bool flag = tab.CurrentPath == "::{645FF040-5081-101B-9F08-00AA002F954E}";
			bool isTabBarAtMaximizedWindowBottom = this.IsTabBarAtMaximizedWindowBottom;
			if (this.tabDropTargetTooltip == null || this.tabDropTargetTooltip != tab || this.lastDropDownEffects != effects || (flag && this.lastKeyState != Control.ModifierKeys))
			{
				this.tabDropTargetTooltip = tab;
				this.lastDropDownEffects = effects;
				this.lastKeyState = Control.ModifierKeys;
				this.insertionTooltipPreviousIndex = -1;
				this.pntDragOnTabBarPrevious = Point.Empty;
				if (Config.Get(Scts.TabDragHoverAction) < 2)
				{
					if (this.timerDragOver == null)
					{
						this.timerDragOver = new Timer(this.components);
						this.timerDragOver.Tick += this.timerDragOver_Tick;
					}
					this.timerDragOver.Enabled = false;
					this.timerDragOver.Interval = ((Config.Get(Scts.TabDragHoverAction) == 0) ? Config.HoverMenuDelay : Config.HoverTabChangeDelay);
					if (!flag && this.fDataSourceContainsFile)
					{
						this.timerDragOver.Enabled = true;
					}
				}
				if (Config.Bool(Scts.TabIsDropTarget))
				{
					if (effects != DragDropEffects.None)
					{
						Rectangle tabRect = this.tabControl.GetTabRect(tab);
						Point p = new Point(tabRect.X + (this.tabControl.IsRightToLeft ? (tabRect.Width / 4) : (tabRect.Width * 3 / 4)), isTabBarAtMaximizedWindowBottom ? (tabRect.Top - Graphic.ScaleBy(base.Scaling, 8)) : (tabRect.Bottom + 16));
						string strTitle = string.Empty;
						string str = string.Empty;
						bool flag2 = false;
						Icon icon = null;
						if (flag)
						{
							if (Control.ModifierKeys.HasFlag(Keys.Shift))
							{
								flag2 = true;
								strTitle = StringResources.TabBar.DragAndDrop[6];
							}
							else
							{
								strTitle = StringResources.Format(StringResources.MoveTo.Replace("%1", "{0}"), new object[]
								{
									tab.Text
								});
							}
							str = StringResources.PluralizeWithFormat(StringResources.Global._Global[0], nItems);
						}
						else
						{
							switch (effects)
							{
							case DragDropEffects.Copy:
								strTitle = StringResources.TabBar.DragAndDrop[0];
								icon = this.iconCache[IconCacheKey.Copy, base.Scaling];
								break;
							case DragDropEffects.Move:
								strTitle = StringResources.TabBar.DragAndDrop[1];
								icon = this.iconCache[IconCacheKey.Move, base.Scaling];
								break;
							case DragDropEffects.Link:
								strTitle = StringResources.TabBar.DragAndDrop[2];
								icon = this.iconCache[IconCacheKey.Link, base.Scaling];
								break;
							}
							str = tab.CurrentPath + "\n" + StringResources.PluralizeWithFormat(StringResources.Global._Global[0], nItems);
						}
						this.ShowDropTargetTooltipCore(this.tabControl.PointToScreen(p), str, strTitle, icon, flag2 ? ToolTipIcon.Warning : ToolTipIcon.None, isTabBarAtMaximizedWindowBottom);
						return;
					}
					if (this.toolTipForDropTarget != null)
					{
						this.toolTipForDropTarget.Hide(this.tabControl);
					}
				}
			}
		}

		void ShowOpenGroupTooltip(Point pntScreen, Keys modKeys, string[] groupNames)
		{
			if (this.pntDragOnTabBarPrevious != pntScreen || this.keysDragOnTabBarPrevious != modKeys)
			{
				this.pntDragOnTabBarPrevious = pntScreen;
				this.keysDragOnTabBarPrevious = modKeys;
				this.insertionTooltipPreviousIndex = -1;
				if (groupNames != null)
				{
					pntScreen.X += (this.tabControl.IsRightToLeft ? -16 : 16);
					pntScreen.Y += 24;
					string strTitle = StringResources.TabBar.DragAndDrop[11];
					string str = (groupNames.Length > 1) ? StringResources.PluralizeWithFormat(StringResources.Global._Global[0], groupNames.Length) : groupNames[0];
					this.ShowDropTargetTooltipCore(pntScreen, str, strTitle, this.iconCache[IconCacheKey.Copy, base.Scaling], ToolTipIcon.None, this.IsTabBarAtMaximizedWindowBottom);
				}
			}
		}

		void ShowDropTargetTooltipCore(Point pntScreen, string str, string strTitle, Icon icon, ToolTipIcon toolTipIcon = ToolTipIcon.None, bool fMoveUpByHeight = false)
		{
			if (this.toolTipForDropTarget == null)
			{
				this.toolTipForDropTarget = new IconToolTip(this.components, this.tabControl.IsRightToLeft);
				this.toolTipForDropTarget.UseAnimation = (this.toolTipForDropTarget.UseFading = false);
			}
			this.toolTipForDropTarget.ToolTipTitle = strTitle;
			if (icon != null)
			{
				this.toolTipForDropTarget.SetIcon(icon);
			}
			else
			{
				this.toolTipForDropTarget.ToolTipIcon = toolTipIcon;
			}
			if (fMoveUpByHeight || this.tabControl.IsRightToLeft)
			{
				using (Graphics graphics = this.tabControl.CreateGraphics())
				{
					Size size = this.toolTipForDropTarget.Measure(graphics, str, base.Scaling);
					if (fMoveUpByHeight)
					{
						pntScreen.Y -= size.Height;
					}
					if (this.tabControl.IsRightToLeft)
					{
						pntScreen.X -= size.Width;
					}
				}
			}
			if (PInvoke.GetForegroundWindow() != this.hwndExplorer)
			{
				ReflectionUtil.SetTrackPosition(this.toolTipForDropTarget, pntScreen);
				ReflectionUtil.SetTool(this.toolTipForDropTarget, this.tabControl, str, 2, pntScreen);
				return;
			}
			this.toolTipForDropTarget.Active = true;
			this.toolTipForDropTarget.Show(str, this.tabControl, this.tabControl.PointToClient(pntScreen));
		}

		void HideDropTargetToolTip()
		{
			this.tabDropTargetTooltip = null;
			this.lastDropDownEffects = DragDropEffects.None;
			this.lastKeyState = Keys.None;
			this.insertionTooltipPreviousIndex = -1;
			this.pntDragOnTabBarPrevious = Point.Empty;
			if (this.toolTipForDropTarget != null)
			{
				this.toolTipForDropTarget.Hide(this.tabControl);
			}
			if (this.timerDragOver != null)
			{
				this.timerDragOver.Enabled = false;
			}
		}

		void timerDragOver_Tick(object sender, EventArgs e)
		{
			this.timerDragOver.Enabled = false;
			QTabItem tabMouseOn = this.tabControl.GetTabMouseOn();
			if (tabMouseOn != null && tabMouseOn == this.tabDropTargetTooltip && this.tabControl.Tabs.Contains(tabMouseOn))
			{
				if (Config.Get(Scts.TabDragHoverAction) == 0)
				{
					WindowUtil.BringExplorerToFront(this.hwndExplorer);
					this.ShowTabSubFolderMenu(tabMouseOn, true, this.tabControl.TabOffset, false, this.fToggleTabMenu, true);
					this.fToggleTabMenu = !this.fToggleTabMenu;
					this.timerDragOver.Interval = 1200;
					if (tabMouseOn.CurrentIDL == null || tabMouseOn.CurrentIDL.Length != 2)
					{
						this.timerDragOver.Enabled = true;
					}
					if (this.toolTipForDropTarget != null)
					{
						this.toolTipForDropTarget.Active = false;
						return;
					}
				}
				else
				{
					this.tabControl.SelectTab(tabMouseOn);
				}
			}
		}

		protected bool HandleDragDropToTabBar(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, int insertPos)
		{
			List<IntPtr> list = dataObject.ExtractToPidl();
			if (list != null && list.Count > 0)
			{
				Keys modifierKeys = Control.ModifierKeys;
				bool fBlockSelecting = modifierKeys == Keys.Shift;
				bool fForceNew = modifierKeys == Keys.Control | Config.Bool(Scts.AllowSameTabIfDropped);
				bool fNewWindow = modifierKeys == (Keys.Shift | Keys.Control);
				this.tabManager.OpenMultipleTabs(list, fBlockSelecting, fForceNew, fNewWindow, insertPos, null);
				return true;
			}
			return false;
		}

		protected bool HandleDragDropToTabBar_GroupCommand(System.Runtime.InteropServices.ComTypes.IDataObject dataObject)
		{
			string[] array = dataObject.ExtractGroupNames();
			if (array != null)
			{
				bool value = Config.Bool(Scts.NoSameTab);
				if (Config.Bool(Scts.AllowSameTabIfDropped))
				{
					Config.Set(Scts.NoSameTab, false);
				}
				this.OpenGroups(array, false, false, false, this.tabControl.GetInsertionPoint(), false);
				Config.Set(Scts.NoSameTab, value);
				return true;
			}
			return false;
		}

		protected abstract bool HandleTabDropFromOtherTabBar(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, int insertPos);

		internal unsafe bool DelegateOpen(QTabItem tab, bool fSetWindowPos)
		{
			using (ShellItem shellItem = new ShellItem(tab.CurrentIDL, false))
			{
				if (shellItem.Available)
				{
					int cbData;
					IntPtr intPtr = tab.Serialize(out cbData);
					if (intPtr != IntPtr.Zero)
					{
						try
						{
							if (fSetWindowPos)
							{
								WindowUtil.SetNextWindowPosition(Control.MousePosition);
							}
							IntPtr hWnd;
							if (ExplorerOpener.PerformAndGet(shellItem.AsArray<ItemIDList>(), out hWnd, this.TargetView))
							{
								COPYDATASTRUCT* ptr = stackalloc COPYDATASTRUCT[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(COPYDATASTRUCT))];
								ptr->lpData = intPtr;
								ptr->cbData = cbData;
								ptr->dwData = MCR.MAKELPARAM(7, (int)this.TargetView);
								PInvoke.SendMessage(hWnd, 74, (void*)base.Handle, (void*)ptr);
								return true;
							}
						}
						finally
						{
							Marshal.FreeCoTaskMem(intPtr);
						}
					}
				}
			}
			return false;
		}

		internal abstract void ModifyActiveTab(QTabItem tab, bool fNavComp = false);

		protected static int TranslateKeyState(int keyState)
		{
			if ((keyState & 44) == 0)
			{
				switch (Config.Get(Scts.TabDefaultDropEffect))
				{
				case 1:
					keyState = ((keyState & 19) | 8);
					break;
				case 2:
					keyState = ((keyState & 19) | 4);
					break;
				case 3:
					keyState = ((keyState & 19) | 32);
					break;
				}
			}
			return keyState;
		}

		bool IsTabBarAtMaximizedWindowBottom
		{
			get
			{
				bool flag = this.explorerManager.WindowState == ExplorerWindowState.Maximized || Screen.FromControl(this).WorkingArea.Bottom == this.explorerManager.Bounds.Bottom;
				bool flag2 = this.IsBottomBar || (this is QThirdViewBar && (!Config.Bool(Scts.ExplorerBarPriority) || (!this.explorerManager.Toolbars.IsSecondViewBarAvailable && !this.explorerManager.Toolbars.IsBottomTabBarAvailable)));
				return flag && flag2;
			}
		}

		internal abstract void ShowTabSubFolderMenu(QTabItem tab, bool fShow, int offsetX, bool fKey, bool fParent, bool fDropHilitedOpen);

		protected abstract void HideTabSubFolderMenu();

		internal abstract QTabItem ActiveTabBase { get; }

		protected abstract void OpenGroups(IList<string> groupNames, bool fNewWindow = false, bool blockSelecting = false, bool fNoCloseOthers = false, int insertPos = -1, bool fForceRemoveAll = false);

		internal void ToggleTabLock()
		{
			this.tabControl.SuspendTabLayout(false);
			try
			{
				bool flag = true;
				using (IEnumerator<QTabItem> enumerator = this.tabControl.Tabs.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!enumerator.Current.Locked)
						{
							flag = false;
							break;
						}
					}
				}
				foreach (QTabItem qtabItem in this.tabControl.Tabs)
				{
					qtabItem.Locked = !flag;
				}
			}
			finally
			{
				this.tabControl.ResumeTabLayout();
			}
		}

		internal bool ActivateTab(int index)
		{
			if (this.tabControl.TabCount > 1)
			{
				switch (index)
				{
				case 65536:
				{
					int selectedIndex = this.tabControl.SelectedIndex;
					if (selectedIndex == this.tabControl.TabCount - 1)
					{
						this.tabControl.SelectedIndex = 0;
					}
					else
					{
						this.tabControl.SelectedIndex = selectedIndex + 1;
					}
					break;
				}
				case 65537:
				{
					int selectedIndex2 = this.tabControl.SelectedIndex;
					if (selectedIndex2 == 0)
					{
						this.tabControl.SelectedIndex = this.tabControl.TabCount - 1;
					}
					else
					{
						this.tabControl.SelectedIndex = selectedIndex2 - 1;
					}
					break;
				}
				case 65538:
					this.tabControl.SelectedIndex = 0;
					break;
				case 65539:
					this.tabControl.SelectedIndex = this.tabControl.TabCount - 1;
					break;
				default:
					if (-1 >= index || index >= this.tabControl.TabCount)
					{
						return false;
					}
					this.tabControl.SelectedIndex = index;
					break;
				}
				return true;
			}
			return index == 0;
		}

		public void ActivateLast()
		{
			QTabItem lastActivatedTab = this.tabManager.LastActivatedTab;
			if (lastActivatedTab != null)
			{
				this.tabControl.SelectTab(lastActivatedTab);
			}
		}

		public abstract int BrowseFolder(byte[] idlInitial);

		public abstract void GoUpOneLevel();

		protected void OpenSelectedGroupsInNewWindow(string groupName)
		{
			List<QTabItem> list = (from tab in this.tabControl.Tabs
			where tab.Group != null && tab.Group.Name == groupName
			select tab).ToList<QTabItem>();
			if (list.Count != 0)
			{
				this.OpenGroups(groupName.AsArray<string>(), true, false, false, -1, false);
				if (Config.Bool(Scts.CloseTabOnSeparated) && list.Count != this.tabControl.TabCount)
				{
					this.closeMultipleTabs(list);
				}
			}
		}

		public void CloseLeftRight(bool fLeft, int index)
		{
			if (index == -1)
			{
				index = this.tabControl.SelectedIndex;
			}
			if (fLeft ? (index > 0) : (index < this.tabControl.TabCount - 1))
			{
				List<QTabItem> list = new List<QTabItem>();
				for (int i = 0; i < this.tabControl.Tabs.Count; i++)
				{
					if (fLeft ? (i < index) : (i > index))
					{
						list.Add(this.tabControl.Tabs[i]);
					}
				}
				this.closeMultipleTabs(list);
			}
		}

		public void CloseAllButCurrentTab()
		{
			if (this.tabControl.TabCount > 1)
			{
				this.closeMultipleTabs(from t in this.tabControl.Tabs
				where !t.Locked && t != this.tabManager.ActiveTab
				select t);
			}
		}

		protected void CloseGroup(string groupName)
		{
			this.closeMultipleTabs(from tab in this.tabControl.Tabs
			where !tab.Locked && tab.Group != null && tab.Group.Name == groupName
			select tab);
		}

		protected void CloseExceptGroup(string groupName)
		{
			this.closeMultipleTabs(from tab in this.tabControl.Tabs
			where (!tab.Locked && tab.Group == null) || tab.Group.Name != groupName
			select tab);
		}

		public void MergeFrom(TabBarBase tabBar)
		{
			if ((tabBar.TargetView == TargetView.Default && this.TargetView != TargetView.Default) || (tabBar.TargetView != TargetView.Default && this.TargetView == TargetView.Default))
			{
				throw new InvalidOperationException("Source is " + tabBar.TargetView.ToString() + ", but destination is " + this.TargetView.ToString());
			}
			this.tabControl.SuspendTabLayout(true);
			try
			{
				foreach (QTabItem qtabItem in tabBar.tabControl.Tabs)
				{
					QTabItem qtabItem2 = qtabItem.Duplicate(true);
					qtabItem2.ResetOwner(this.tabControl, true);
					qtabItem2.Status = TabStatus.Loaded;
				}
			}
			finally
			{
				this.tabControl.ResumeTabLayout();
			}
		}

		internal abstract void ReparentTab(QTabItem tab);

		protected bool CanNotActivateAnotherTab
		{
			get
			{
				return !this.fProcessingStartups && this.tabManager.ActiveTab != null && this.tabManager.ActiveTab.Locked && Config.Bool(Scts.LockedTabPreventsSelectionChange);
			}
		}

		internal void closeMultipleTabs(IEnumerable<QTabItem> tabs)
		{
			List<QTabItem> list = tabs.ToList<QTabItem>();
			if (this.TargetView == TargetView.Default && list.Count == this.tabControl.TabCount)
			{
				WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.Normal);
				return;
			}
			this.tabControl.SuspendTabLayout(true);
			this.tabControl.SetSequentialEstimate(list.Count);
			try
			{
				List<LogData> list2 = new List<LogData>();
				List<QTabItem> list3 = new List<QTabItem>();
				bool flag = false;
				bool flag2 = false;
				foreach (QTabItem qtabItem in list)
				{
					if (qtabItem == this.tabManager.ActiveTab)
					{
						flag = true;
					}
					else if (this.tabManager.Close(qtabItem, false, true, true, false))
					{
						list2.Add(qtabItem.CurrentLogData);
						list3.Add(qtabItem);
					}
				}
				if (flag)
				{
					LogData currentLogData = this.tabManager.ActiveTab.CurrentLogData;
					QTabItem activeTab = this.tabManager.ActiveTab;
					if (this.tabManager.Close(this.tabManager.ActiveTab, false, true, true, false))
					{
						list2.Add(currentLogData);
						list3.Insert(0, activeTab);
						flag2 = true;
					}
				}
				if (list2.Count > 0)
				{
					RecentTabManager.AddOnClose(list2, true, IntPtr.Zero, this.TargetView);
				}
				if (list3.Count > 0)
				{
					this.tabManager.PushOntoStack(Tuple.Create<QTabItem[], int>(list3.ToArray(), flag2 ? 0 : -1));
				}
			}
			finally
			{
				this.tabControl.ResumeTabLayout();
			}
		}

		internal void ClipboardTab(QTabItem tab, bool fCut)
		{
			using (ShellItem shellItem = new ShellItem(tab.CurrentIDL, false))
			{
				if (shellItem.SetToClipboard(fCut, this.hwndExplorer))
				{
					if (fCut)
					{
						this.ShowTabInformation(tab, tab.CurrentPath, StringResources.TabBar._TabBar[0], 3000, null);
					}
				}
				else
				{
					this.ShowTabInformation(tab, tab.CurrentPath, StringResources.TabBar._TabBar[fCut ? 2 : 1], 5000, null);
				}
			}
		}

		internal void PasteToTab(QTabItem tab)
		{
			using (ShellItem shellItem = new ShellItem(tab.CurrentIDL, false))
			{
				if (ShellMethods.ClipboardContainsFileDropList(true, true))
				{
					FileOperationSound.Play(OperationSound.Paste, false, false);
					if (shellItem.PasteInto(OperationLogger.LogSite.Unknown))
					{
						this.ShowTabInformation(tab, tab.CurrentPath, StringResources.TabBar._TabBar[5], 3000, null);
					}
					else
					{
						SystemSounds.Beep.Play2();
						this.ShowTabInformation(tab, tab.Text, StringResources.TabBar._TabBar[6], 5000, null);
					}
				}
			}
		}

		internal void ShowTabInformation(QTabItem tab, string str, string title, int duration, Icon effectIcon = null)
		{
			if (this.toolTipTabInfo == null)
			{
				this.toolTipTabInfo = new IconToolTip(this.components, this.tabControl.IsRightToLeft);
			}
			if (!string.IsNullOrEmpty(title))
			{
				this.toolTipTabInfo.ToolTipTitle = title;
			}
			Point point;
			if (tab != null)
			{
				Rectangle tabRect = this.tabControl.GetTabRect(tab);
				point = new Point(tabRect.X + tabRect.Width * 7 / 8, tabRect.Bottom - 4);
			}
			else
			{
				point = new Point(0, this.tabControl.Height);
			}
			this.toolTipTabInfo.SetIcon(effectIcon);
			if (PInvoke.GetForegroundWindow() != this.hwndExplorer)
			{
				PInvoke.MapWindowPoints(this.tabControl.Handle, IntPtr.Zero, ref point, 1);
				ReflectionUtil.SetTrackPosition(this.toolTipTabInfo, point);
				ReflectionUtil.SetTool(this.toolTipTabInfo, this.tabControl, str, 2, point);
				ReflectionUtil.StartTimer(this.toolTipTabInfo, this.tabControl, duration);
				return;
			}
			this.toolTipTabInfo.Active = true;
			this.toolTipTabInfo.Show(str, this.tabControl, point, duration);
		}

		internal int OnNavigateTo(QTabItem tab, ShellItem si, BarCommandOptions opt = (BarCommandOptions)0)
		{
			if (si.Available && !si.IsDeadLink(this.hwndExplorer, ResolveOption.Silent) && tab.AssociatedView != null)
			{
				try
				{
					SBSP sbsp = ((ExplorerManager.fNowActivateNofocusExpected || opt.HasFlag(BarCommandOptions.NoFocusView)) ? SBSP.MinimumOptionsWithoutFocus : SBSP.NOAUTOSELECT) | SBSP.SAMEBROWSER;
					if (Config.Get(Scts.PlaySoundOnNavigation) == 2)
					{
						sbsp |= SBSP.PLAYNOSOUND;
					}
					return tab.AssociatedView.BrowseTo(si, sbsp);
				}
				catch (Exception)
				{
				}
				return -2147467259;
			}
			return -2147467259;
		}

		internal abstract bool OnNavigateToWithPreprocess(QTabItem tab, ShellItem shellItem, IList<ItemIDList> lst = null);

		internal abstract bool OnTabTraveling(QTabItem tab, bool fBack, int n = 1, bool fNoFocusView = false);

		internal abstract void OnTabClosing(QTabItem tab, bool fDoNotCloseWindow);

		internal virtual bool OnTabWheel(bool fBackward)
		{
			if (this.hwndExplorer != PInvoke.GetForegroundWindow())
			{
				return false;
			}
			if (this.tabControl.TabCount > 1)
			{
				int num = this.tabControl.SelectedIndex;
				if (num < 0 || this.tabControl.TabCount - 1 < num)
				{
					num = 0;
				}
				if (fBackward)
				{
					if (num == this.tabControl.TabCount - 1)
					{
						this.tabControl.SelectedIndex = 0;
					}
					else
					{
						this.tabControl.SelectedIndex = num + 1;
					}
				}
				else if (num < 1)
				{
					this.tabControl.SelectedIndex = this.tabControl.TabCount - 1;
				}
				else
				{
					this.tabControl.SelectedIndex = num - 1;
				}
			}
			return true;
		}

		void NavigationButtons_Click(object sender, EventArgs e)
		{
			if (this.tabManager.IsActiveTabAvailable)
			{
				this.tabManager.ActiveTab.Travel(sender == this.buttonBack, 1, false);
			}
		}

		internal void NavigateBranches(QTabItem tab, int index)
		{
			if (index < 0 || tab.NavigationLog.Branches.Length - 1 < index)
			{
				return;
			}
			LogData logData = tab.NavigationLog.Branches[index];
			if (logData == null || logData.IsEmpty)
			{
				return;
			}
			Keys modifierKeys = Control.ModifierKeys;
			if (modifierKeys != Keys.Shift)
			{
				if (modifierKeys == Keys.Control)
				{
					using (ShellItem shellItem = new ShellItem(logData.IDL, false))
					{
						if (!shellItem.Available)
						{
							ErrorDialog.ShowOnNavigationCanceled(logData.Path, false, this.hwndExplorer);
							return;
						}
						this.tabManager.OpenWindow(shellItem);
						return;
					}
					goto IL_88;
				}
				using (ShellItem shellItem2 = new ShellItem(logData.IDL, false))
				{
					this.OnNavigateToWithPreprocess(tab, shellItem2, null);
				}
				return;
			}
			IL_88:
			this.tabManager.Clone(tab, logData.IDL, true, -1);
		}

		void OpenSubFolders(ShellItem si)
		{
			throw new NotImplementedException();
		}

		internal int ReopenLastClosedTabSet()
		{
			return this.tabManager.ReopenLastClosedTabSet(this.CanNotActivateAnotherTab);
		}

		internal void OpenNewWindow(ShellItem shellItem)
		{
			if (shellItem != null && shellItem.Available)
			{
				this.explorerManager.OpenNewWindow(shellItem);
				return;
			}
			ErrorDialog.ShowOnNavigationCanceled((shellItem != null && shellItem.HasPath) ? shellItem.Path : "unknown", false, this.hwndExplorer);
		}

		internal int MakeMultipleTabsInsertionPoint(int insertionPoint)
		{
			if (insertionPoint != -1)
			{
				return insertionPoint;
			}
			int num = Config.Get(Scts.NewTabLocation);
			if (num == 1)
			{
				return 0;
			}
			if (num == 2)
			{
				return this.tabControl.SelectedIndex + 1;
			}
			if (num == 3 && this.tabControl.SelectedIndex == -1)
			{
				return 0;
			}
			return insertionPoint;
		}

		internal void DeleteTab(QTabItem tab, bool fNuke)
		{
			using (ShellItem shellItem = new ShellItem(tab.CurrentIDL, false))
			{
				if (shellItem.CanDelete && ShellFileOperation.Delete(shellItem.ShellItemArray, this.hwndExplorer, fNuke ? FileOperationOptions.Nuke : FileOperationOptions.Normal, OperationLogger.LogSite.Unknown))
				{
					FileOperationSound.Play(OperationSound.Delete, false, false);
					return;
				}
			}
			SystemSounds.Beep.Play2();
			this.ShowTabInformation(tab, tab.CurrentPath, StringResources.TabBar._TabBar[3], 5000, null);
		}

		internal void CopyToTab(DragDropEffects effect, QTabItem tab = null)
		{
			if (!this.tabManager.IsActiveTabAvailable || this.tabManager.ActiveTab.Status != TabStatus.None)
			{
				SystemSounds.Beep.Play2();
				return;
			}
			CustomViewBase view = this.explorerManager.GetView(this.TargetView);
			if (view != null)
			{
				IList<byte[]> selectionIDL = view.GetSelectionIDL(false);
				if (selectionIDL.Count > 0)
				{
					IntPtr intPtr = IntPtr.Zero;
					List<IntPtr> list = new List<IntPtr>();
					IShellFolder shellFolder = null;
					try
					{
						intPtr = view.GetCurrentFolder();
						if ((shellFolder = ShellMethods.GetFolder(intPtr)) != null)
						{
							foreach (byte[] idl in selectionIDL)
							{
								IntPtr intPtr2 = ShellMethods.CreateIDL(idl);
								SFGAO sfgao = (SFGAO)effect;
								if (shellFolder.GetAttributesOf(1, intPtr2.AsArray<IntPtr>(), ref sfgao) == 0 && (sfgao & (SFGAO)effect) != (SFGAO)0U)
								{
									list.Add(intPtr2);
								}
								else
								{
									Marshal.FreeCoTaskMem(intPtr2);
								}
							}
						}
						if (list.Count > 0)
						{
							System.Runtime.InteropServices.ComTypes.IDataObject dataObject = null;
							try
							{
								dataObject = ShellMethods.CreateDataObjectFrom(intPtr, list.ToArray());
								if (dataObject != null)
								{
									IShellItemArray sia = dataObject.ToShellItemArray();
									if (tab == null)
									{
										IList<IntPtr> list2 = this.createTargetPIDLsFromCurrentTabs(dataObject, intPtr, list, effect);
										if (list2 != null && list2.Count > 0)
										{
											if (effect == DragDropEffects.Move)
											{
												for (int i = 0; i < list2.Count - 1; i++)
												{
													using (ShellItem shellItem = new ShellItem(list2[i], true))
													{
														ShellFileOperation.Copy(sia, shellItem, new ShellFileOperationArgs(true, (FileOperationEventHandler)Delegate.Combine(ShellFileOperation.ExplicitCopyCreationTimeCallback, ShellFileOperation.CheckHashOnPostOperationCallback), null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default));
													}
												}
												using (ShellItem shellItem2 = new ShellItem(list2[list2.Count - 1], true))
												{
													ShellFileOperation.Copy(sia, shellItem2, new ShellFileOperationArgs(false, ShellFileOperation.CheckHashOnPostOperationCallback, null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default));
													return;
												}
											}
											if (effect == DragDropEffects.Copy)
											{
												using (IEnumerator<IntPtr> enumerator2 = list2.GetEnumerator())
												{
													while (enumerator2.MoveNext())
													{
														IntPtr pidl = enumerator2.Current;
														using (ShellItem shellItem3 = new ShellItem(pidl, true))
														{
															ShellFileOperation.Copy(sia, shellItem3, new ShellFileOperationArgs(true, ShellFileOperation.DefaultPostOperationsCallback, null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default));
														}
													}
													return;
												}
											}
											if (effect == DragDropEffects.Link)
											{
												foreach (IntPtr pidl2 in list2)
												{
													using (ShellItem shellItem4 = new ShellItem(pidl2, true))
													{
														ShellFileOperation.Link(dataObject, shellItem4);
													}
												}
											}
										}
										return;
									}
									using (ShellItem shellItem5 = new ShellItem(tab.CurrentIDL, true))
									{
										string path = shellItem5.Path;
										if (path != "::{645FF040-5081-101B-9F08-00AA002F954E}" && path != "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}")
										{
											if (effect == DragDropEffects.Link)
											{
												ShellFileOperation.Link(dataObject, shellItem5);
												return;
											}
											ShellFileOperation.Copy(sia, shellItem5, new ShellFileOperationArgs(effect == DragDropEffects.Copy, ShellFileOperation.DefaultPostOperationsCallback, null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default));
											return;
										}
									}
								}
							}
							finally
							{
								if (dataObject != null)
								{
									Marshal.ReleaseComObject(dataObject);
								}
							}
						}
					}
					finally
					{
						if (intPtr != IntPtr.Zero)
						{
							PInvoke.CoTaskMemFree(intPtr);
						}
						if (shellFolder != null)
						{
							Marshal.ReleaseComObject(shellFolder);
						}
						list.FreePidls();
					}
				}
			}
			SystemSounds.Beep.Play2();
		}

		internal void CopyToNextTab(bool fNext, DragDropEffects effect)
		{
			if (this.tabManager.ActiveTab == null || this.tabManager.ActiveTab.Status != TabStatus.None || this.tabControl.TabCount == 1 || (fNext && this.tabControl.SelectedIndex == this.tabControl.TabCount - 1) || (!fNext && this.tabControl.SelectedIndex == 0))
			{
				SystemSounds.Beep.Play2();
				return;
			}
			this.CopyToTab(effect, fNext ? this.tabControl.Tabs[this.tabControl.SelectedIndex + 1] : this.tabControl.Tabs[this.tabControl.SelectedIndex - 1]);
		}

		IList<IntPtr> createTargetPIDLsFromCurrentTabs(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, IntPtr pidlSourceFolder, List<IntPtr> sources, DragDropEffects effect)
		{
			IList<IntPtr> result;
			try
			{
				List<QTabItem> list = new List<QTabItem>();
				foreach (QTabItem qtabItem in this.explorerManager.Toolbars.AllTabs)
				{
					if (qtabItem != this.tabManager.ActiveTab)
					{
						using (ShellItem shellItem = new ShellItem(qtabItem.CurrentIDL, false))
						{
							string path = shellItem.Path;
							if (path != "::{645FF040-5081-101B-9F08-00AA002F954E}" && path != "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}" && path != "::{031E4825-7B94-4DC3-B131-E946B44C8DD5}" && shellItem.Available && ShellMethods.CanDropTo(dataObject, shellItem, effect))
							{
								list.Add(qtabItem);
							}
						}
					}
				}
				using (ChooseTabDialog chooseTabDialog = new ChooseTabDialog())
				{
					chooseTabDialog.SelectedItemChanged += this.copyToTabDialog_SelectedItemChanged;
					chooseTabDialog.SourceDataObject = dataObject;
					try
					{
						if (DialogResult.OK == chooseTabDialog.ShowDialog(new Win32Window(this.hwndExplorer), pidlSourceFolder, sources, list, null, effect))
						{
							result = ShellMethods.EliminateDuplicateIDLs(chooseTabDialog.SelectedIDLs);
						}
						else
						{
							result = new List<IntPtr>();
						}
					}
					finally
					{
						this.explorerManager.Toolbars.TabBars.ForEach(delegate(TabBarBase tb)
						{
							tb.tabControl.SetPseudoHotIndex(-1);
						});
					}
				}
			}
			finally
			{
				this.tabControl.SetPseudoHotIndex(-1);
			}
			return result;
		}

		void copyToTabDialog_SelectedItemChanged(object sender, QEventArgs e)
		{
			QTabItemWithView qtabItemWithView = e.Tab as QTabItemWithView;
			if (qtabItemWithView != null)
			{
				if (qtabItemWithView.OwnerBar != null && qtabItemWithView.OwnerBar.tabControl != null)
				{
					qtabItemWithView.OwnerBar.tabControl.SetPseudoHotIndex(qtabItemWithView.OwnerBar.tabControl.Tabs.IndexOf(e.Tab));
					return;
				}
			}
			else if (this.explorerManager.Toolbars.IsTabBarAvailable)
			{
				QTabControl qtabControl = this.explorerManager.Toolbars.TabBar.tabControl;
				qtabControl.SetPseudoHotIndex(qtabControl.Tabs.IndexOf(e.Tab));
			}
		}

		internal string CreateNewLibrary(QTabItem tab)
		{
			using (NewGroupOrLibraryForm newGroupOrLibraryForm = NewGroupOrLibraryForm.CreateNewLibraryForm(tab.Text, true))
			{
				if (DialogResult.OK == newGroupOrLibraryForm.ShowDialog())
				{
					List<byte[]> list = new List<byte[]>();
					if (newGroupOrLibraryForm.AllTabs)
					{
						using (IEnumerator<QTabItem> enumerator = this.tabControl.Tabs.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								QTabItem qtabItem = enumerator.Current;
								using (ShellItem shellItem = new ShellItem(qtabItem.CurrentIDL, false))
								{
									if (shellItem.IsFileSystem)
									{
										list.Add(qtabItem.CurrentIDL);
									}
								}
							}
							goto IL_92;
						}
					}
					list.Add(tab.CurrentIDL);
					IL_92:
					using (Library library = new Library(newGroupOrLibraryForm.LibraryName, FileMode.CreateNew))
					{
						library.Add(list);
						return library.Name;
					}
				}
			}
			return null;
		}

		internal void CopyFrom(Direction direction, FileOperationVerb verb)
		{
			if (this.tabManager.IsActiveTabAvailable)
			{
				int num = this.tabControl.Tabs.IndexOf(this.tabManager.ActiveTab);
				if (num == -1 || (direction == Direction.Left && num == 0) || (direction == Direction.Right && num == this.tabControl.TabCount - 1))
				{
					SystemSounds.Beep.Play2();
					return;
				}
				using (ShellItem shellItem = new ShellItem(this.tabControl.Tabs[(direction == Direction.Right) ? (num + 1) : (num - 1)].CurrentIDL, false))
				{
					if (shellItem.Available)
					{
						this.tabControl.SetPseudoHotIndex((direction == Direction.Right) ? (num + 1) : (num - 1));
						try
						{
							this.explorerManager.CopyFrom(verb, shellItem, this.TargetView);
							return;
						}
						finally
						{
							this.tabControl.SetPseudoHotIndex(-1);
						}
					}
					SystemSounds.Beep.Play2();
				}
			}
		}

		protected void InitializeContextMenus()
		{
			this.contextMenuTab = new ContextMenuStripEx(this.components);
			this.contextMenuTab.ImageList = Graphic.ImageList;
			this.contextMenuTab.Items.Add(new ToolStripMenuItem());
			this.contextMenuTab.ItemClicked += this.contextMenuTab_ItemClicked;
			this.contextMenuTab.Opening += this.contextMenuTab_Opening;
			this.contextMenuTab.Closed += this.contextMenuTab_Closed;
			this.tabControl.TabRightClick += this.tabControl_TabRightClick;
			this.tabControl.TabBarRightClick += this.tabControl_TabBarRightClick;
			this.contextMenuBar = new DropDownMenuEx(this.components, false, false, false);
			this.contextMenuBar.ExplorerHandle = this.hwndExplorer;
			this.contextMenuBar.ImageList = Graphic.ImageList;
			this.contextMenuBar.Items.Add(new ToolStripMenuItem());
			this.contextMenuBar.UsePrefix = true;
			this.contextMenuBar.ItemClicked += this.contextMenuBar_ItemClicked;
			this.contextMenuBar.Opening += this.contextMenuBar_Opening;
			this.contextMenuBar.Closed += this.contextMenuBar_Closed;
		}

		void InitializeTabMenu()
		{
			if (this.tsmiClose == null)
			{
				Graphic.EnsureFileOperationImageKeys();
				this.tsmiClose = new QMenuItem(StringResources.TabBar.Menu[0], StringResources.TabBar.Tooltip[0], MenuGenre.None);
				this.tsmiCloseRight = new QMenuItem(StringResources.TabBar.Menu[1], StringResources.TabBar.Tooltip[1], MenuGenre.None);
				this.tsmiCloseLeft = new QMenuItem(StringResources.TabBar.Menu[2], StringResources.TabBar.Tooltip[2], MenuGenre.None);
				this.tsmiCloseAllButThis = new QMenuItem(StringResources.TabBar.Menu[3], StringResources.TabBar.Tooltip[3], MenuGenre.None);
				this.tsmiCloseAllTabs = new QMenuItem(StringResources.TabBar.Menu[30], StringResources.TabBar.Tooltip[37], MenuGenre.None);
				this.tsmiCloseThisGroup = new QMenuItem(StringResources.TabBar.Menu[27], StringResources.TabBar.Tooltip[34], MenuGenre.Group);
				this.tsmiCloseExceptGroup = new QMenuItem(StringResources.TabBar.Menu[28], StringResources.TabBar.Tooltip[35], MenuGenre.Group);
				this.tsmiOpenThisGroupWnd = new QMenuItem(StringResources.TabBar.Menu[29], StringResources.TabBar.Tooltip[36], MenuGenre.Group);
				this.tsmiAddToGroup = new QMenuItem(StringResources.TabBar.Menu[4], StringResources.TabBar.Tooltip[4], MenuGenre.None);
				this.tsmiCreateGroup = new QMenuItem(StringResources.TabBar.Menu[5], StringResources.TabBar.Tooltip[5], MenuGenre.None);
				this.tsmiAddToLibrary = new QMenuItem(StringResources.TabBar.Menu[6], StringResources.TabBar.Tooltip[6], MenuGenre.None);
				this.tsmiCreateNewLibrary = new QMenuItem(StringResources.TabBar.Menu[7], StringResources.TabBar.Tooltip[7], MenuGenre.None);
				this.tsmiLockThis = new QMenuItem(StringResources.TabBar.Menu[8], StringResources.TabBar.Tooltip[8], MenuGenre.None);
				this.tsmiCloneThis = new QMenuItem(StringResources.TabBar.Menu[11], StringResources.TabBar.Tooltip[10], MenuGenre.None);
				this.tsmiCreateWindow = new QMenuItem(StringResources.TabBar.Menu[12], StringResources.TabBar.Tooltip[11], MenuGenre.None);
				this.tsmiCopyPath = new QMenuItem(StringResources.TabBar.Menu[13], StringResources.TabBar.Tooltip[12], MenuGenre.None);
				this.tsmiCut = new QMenuItem(StringResources.Global.Menu[21], StringResources.TabBar.Tooltip[14], MenuGenre.None);
				this.tsmiCopy = new QMenuItem(StringResources.Global.Menu[22], StringResources.TabBar.Tooltip[15], MenuGenre.None);
				this.tsmiPaste = new QMenuItem(StringResources.Global.Menu[23], StringResources.TabBar.Tooltip[16], MenuGenre.None);
				this.tsmiPasteShortcut = new QMenuItem(StringResources.Global.Menu[24], StringResources.TabBar.Tooltip[17], MenuGenre.None);
				this.tsmiDelete = new QMenuItem(StringResources.Global.Menu[25], StringResources.TabBar.Tooltip[18], MenuGenre.None);
				this.tsmiProp = new QMenuItem(StringResources.Global.Menu[27], StringResources.TabBar.Tooltip[20], MenuGenre.None);
				this.tsmiHistory = new QMenuItem(StringResources.TabBar.Menu[15], StringResources.TabBar.Tooltip[21], MenuGenre.None);
				this.tstbTabAlias = new ToolStripTextBoxLabel(StringResources.TabBar.Menu[10]);
				this.tstbRename = new ToolStripTextBoxLabel(StringResources.Global.Menu[26]);
				this.tsmiRenameDisabled = new QMenuItem(StringResources.Global.Menu[26], StringResources.TabBar.Tooltip[19], MenuGenre.None);
				this.tsmiViewActions = new QMenuItem(StringResources.TabBar.Menu[14], StringResources.TabBar.Tooltip[13], MenuGenre.None);
				this.tsmiSelectAll = new QMenuItem(StringResources.TabBar.MenuViewActions[0], StringResources.TabBar.TooltipViewActions[0], MenuGenre.None);
				this.tsmiInvertSel = new QMenuItem(StringResources.TabBar.MenuViewActions[1], StringResources.TabBar.TooltipViewActions[1], MenuGenre.None);
				this.tsmiCreateShortcut = new QMenuItem(StringResources.TabBar.MenuViewActions[2], StringResources.TabBar.TooltipViewActions[2], MenuGenre.None);
				this.tsmiCopyToFolder = new QMenuItem(StringResources.TabBar.MenuViewActions[3], StringResources.TabBar.TooltipViewActions[3], MenuGenre.None);
				this.tsmiMoveToFolder = new QMenuItem(StringResources.TabBar.MenuViewActions[4], StringResources.TabBar.TooltipViewActions[4], MenuGenre.None);
				this.tsmiCopyToTab = new QMenuItem(StringResources.TabBar.MenuViewActions[5], StringResources.TabBar.TooltipViewActions[5], MenuGenre.None);
				this.tsmiMoveToTab = new QMenuItem(StringResources.TabBar.MenuViewActions[6], StringResources.TabBar.TooltipViewActions[6], MenuGenre.None);
				this.tsmiLinkToTab = new QMenuItem(StringResources.TabBar.MenuViewActions[7], StringResources.TabBar.TooltipViewActions[7], MenuGenre.None);
				this.tsmiCopyFrom = new QMenuItem(StringResources.TabBar.MenuViewActions[8], StringResources.TabBar.TooltipViewActions[8], MenuGenre.None);
				this.tsmiMoveFrom = new QMenuItem(StringResources.TabBar.MenuViewActions[9], StringResources.TabBar.TooltipViewActions[9], MenuGenre.None);
				this.tsmiLinkFrom = new QMenuItem(StringResources.TabBar.MenuViewActions[10], StringResources.TabBar.TooltipViewActions[10], MenuGenre.None);
				this.tsmiFileRenamerDialog = new QMenuItem(StringResources.TabBar.MenuViewActions[11], StringResources.TabBar.TooltipViewActions[11], MenuGenre.None);
				this.tsmiEmptyRecycle = MenuUtility.CreateEmptyRecycleItem();
				this.contextMenuTab.ClearIfOnlyDummy();
				this.tsmiClose.Image = QCommandBar.GetCloseButtons(BuiltinCommandID.CloseCurrent);
				this.tsmiCloseRight.Image = QCommandBar.GetCloseButtons(BuiltinCommandID.CloseRight);
				this.tsmiCloseLeft.Image = QCommandBar.GetCloseButtons(BuiltinCommandID.CloseLeft);
				this.tsmiCut.ImageKey = "cut";
				this.tsmiCopy.ImageKey = "copy";
				this.tsmiPaste.ImageKey = "paste";
				this.tsmiDelete.ImageKey = "delete";
				this.tsmiProp.ImageKey = "properties";
				this.tsmiAddToGroup.DropDown = new DropDownMenuEx(this.components, false, false, false);
				this.tsmiAddToGroup.DropDown.ImageList = Graphic.ImageList;
				this.tsmiAddToGroup.DropDownItemClicked += this.tsmiAddToGroup_DropDownItemClicked;
				this.tsmiAddToGroup.DropDownOpening += this.tsmiAddToGroup_DropDownOpening;
				this.tsmiAddToLibrary.DropDown = new DropDownMenuBase(this.components);
				this.tsmiAddToLibrary.DropDown.ImageList = Graphic.ImageList;
				this.tsmiAddToLibrary.DropDownItemClicked += this.tsmiAddToLibrary_DropDownItemClicked;
				this.tsmiAddToLibrary.DropDownOpening += this.tsmiAddToLibrary_DropDownOpening;
				this.tsmiHistory.DropDown = new DropDownMenuBase(this.components, true, true, true);
				this.tsmiHistory.DropDown.ImageList = Graphic.ImageList;
				this.tsmiHistory.DropDown.ItemClicked += this.travelLogDropDown_ItemClicked;
				this.tsmiHistory.DropDownOpening += this.travelLogDropDownItem_DropDownOpening;
				this.tstbTabAlias.Details = StringResources.TabBar.Tooltip[9];
				this.tstbTabAlias.GotFocus += this.toolStripTextBoxLabel_GotFocus;
				this.tstbTabAlias.NameChanged += this.tstbTabAlias_NameChanged;
				this.tsmiViewActions.DropDown = ContextMenuStripEx.Create(this.components, new ToolStripItem[]
				{
					this.tsmiSelectAll,
					this.tsmiInvertSel,
					new ToolStripSeparatorEx(),
					this.tsmiCreateShortcut,
					this.tsmiCopyToFolder,
					this.tsmiMoveToFolder,
					new ToolStripSeparatorEx(),
					this.tsmiCopyToTab,
					this.tsmiMoveToTab,
					this.tsmiLinkToTab,
					new ToolStripSeparatorEx(),
					this.tsmiCopyFrom,
					this.tsmiMoveFrom,
					this.tsmiLinkFrom,
					this.tsmiFileRenamerDialog
				});
				this.tsmiViewActions.DropDown.Opening += this.tsmiViewActions_DropDown_Opening;
				this.tsmiViewActions.DropDown.ItemClicked += this.tsmiViewActions_DropDown_ItemClicked;
				this.tsmiRenameDisabled.Enabled = false;
				this.tstbRename.AutoSize = false;
				this.tstbRename.Details = StringResources.TabBar.Tooltip[19];
				this.tstbRename.GotFocus += this.toolStripTextBoxLabel_GotFocus;
				this.tstbRename.NameChanged += this.tstbRename_NameChanged;
			}
			if (Config.Bool(Scts.ShowTooltip) && Config.Bool(Scts.DetailTooltip))
			{
				if (this.tsmiClose.ToolTipText == null)
				{
					this.tsmiClose.ToolTipText = this.tsmiClose.Details;
					this.tsmiCloseRight.ToolTipText = this.tsmiCloseRight.Details;
					this.tsmiCloseLeft.ToolTipText = this.tsmiCloseLeft.Details;
					this.tsmiCloseAllButThis.ToolTipText = this.tsmiCloseAllButThis.Details;
					this.tsmiCloseAllTabs.ToolTipText = this.tsmiCloseAllTabs.Details;
					this.tsmiCloseThisGroup.ToolTipText = this.tsmiCloseThisGroup.Details;
					this.tsmiCloseExceptGroup.ToolTipText = this.tsmiCloseExceptGroup.Details;
					this.tsmiOpenThisGroupWnd.ToolTipText = this.tsmiOpenThisGroupWnd.Details;
					this.tsmiAddToGroup.ToolTipText = this.tsmiAddToGroup.Details;
					this.tsmiCreateGroup.ToolTipText = this.tsmiCreateGroup.Details;
					this.tsmiAddToLibrary.ToolTipText = this.tsmiAddToLibrary.Details;
					this.tsmiCreateNewLibrary.ToolTipText = this.tsmiCreateNewLibrary.Details;
					this.tsmiLockThis.ToolTipText = this.tsmiLockThis.Details;
					this.tstbTabAlias.ToolTipText = this.tstbTabAlias.Details;
					this.tsmiCloneThis.ToolTipText = this.tsmiCloneThis.Details;
					this.tsmiCreateWindow.ToolTipText = this.tsmiCreateWindow.Details;
					this.tsmiCopyPath.ToolTipText = this.tsmiCopyPath.Details;
					this.tsmiCut.ToolTipText = this.tsmiCut.Details;
					this.tsmiCopy.ToolTipText = this.tsmiCopy.Details;
					this.tsmiPaste.ToolTipText = this.tsmiPaste.Details;
					this.tsmiPasteShortcut.ToolTipText = this.tsmiPasteShortcut.Details;
					this.tsmiDelete.ToolTipText = this.tsmiDelete.Details;
					this.tstbRename.ToolTipText = this.tstbRename.Details;
					this.tsmiRenameDisabled.ToolTipText = this.tsmiRenameDisabled.Details;
					this.tsmiProp.ToolTipText = this.tsmiProp.Details;
					this.tsmiHistory.ToolTipText = this.tsmiHistory.Details;
					this.tsmiViewActions.ToolTipText = this.tsmiViewActions.Details;
					this.tsmiSelectAll.ToolTipText = this.tsmiSelectAll.Details;
					this.tsmiInvertSel.ToolTipText = this.tsmiInvertSel.Details;
					this.tsmiCreateShortcut.ToolTipText = this.tsmiCreateShortcut.Details;
					this.tsmiCopyToFolder.ToolTipText = this.tsmiCopyToFolder.Details;
					this.tsmiMoveToFolder.ToolTipText = this.tsmiMoveToFolder.Details;
					this.tsmiCopyToTab.ToolTipText = this.tsmiCopyToTab.Details;
					this.tsmiMoveToTab.ToolTipText = this.tsmiMoveToTab.Details;
					this.tsmiLinkToTab.ToolTipText = this.tsmiLinkToTab.Details;
					this.tsmiCopyFrom.ToolTipText = this.tsmiCopyFrom.Details;
					this.tsmiMoveFrom.ToolTipText = this.tsmiMoveFrom.Details;
					this.tsmiLinkFrom.ToolTipText = this.tsmiLinkFrom.Details;
					this.tsmiFileRenamerDialog.ToolTipText = this.tsmiFileRenamerDialog.Details;
					this.tsmiEmptyRecycle.ToolTipText = this.tsmiEmptyRecycle.Details;
				}
			}
			else if (this.tsmiClose.ToolTipText != null)
			{
				this.tsmiClose.ToolTipText = (this.tsmiCloseRight.ToolTipText = (this.tsmiCloseLeft.ToolTipText = (this.tsmiCloseAllButThis.ToolTipText = (this.tsmiCloseAllTabs.ToolTipText = (this.tsmiCloseThisGroup.ToolTipText = (this.tsmiCloseExceptGroup.ToolTipText = (this.tsmiOpenThisGroupWnd.ToolTipText = (this.tsmiAddToGroup.ToolTipText = (this.tsmiCreateGroup.ToolTipText = (this.tsmiAddToLibrary.ToolTipText = (this.tsmiCreateNewLibrary.ToolTipText = (this.tsmiLockThis.ToolTipText = (this.tstbTabAlias.ToolTipText = (this.tsmiCloneThis.ToolTipText = (this.tsmiCreateWindow.ToolTipText = (this.tsmiCopyPath.ToolTipText = (this.tsmiCut.ToolTipText = (this.tsmiCopy.ToolTipText = (this.tsmiPaste.ToolTipText = (this.tsmiPasteShortcut.ToolTipText = (this.tsmiDelete.ToolTipText = (this.tstbRename.ToolTipText = (this.tsmiRenameDisabled.ToolTipText = (this.tsmiProp.ToolTipText = (this.tsmiHistory.ToolTipText = (this.tsmiViewActions.ToolTipText = (this.tsmiSelectAll.ToolTipText = (this.tsmiInvertSel.ToolTipText = (this.tsmiCreateShortcut.ToolTipText = (this.tsmiCopyToFolder.ToolTipText = (this.tsmiMoveToFolder.ToolTipText = (this.tsmiCopyToTab.ToolTipText = (this.tsmiMoveToTab.ToolTipText = (this.tsmiLinkToTab.ToolTipText = (this.tsmiCopyFrom.ToolTipText = (this.tsmiMoveFrom.ToolTipText = (this.tsmiLinkFrom.ToolTipText = (this.tsmiEmptyRecycle.ToolTipText = (this.tsmiFileRenamerDialog.ToolTipText = null)))))))))))))))))))))))))))))))))))))));
			}
			this.contextMenuTab.Items.Clear();
			foreach (PopupMenuCommand popupMenuCommand in TabPopupMenu.DefaultItems)
			{
				switch (popupMenuCommand)
				{
				case PopupMenuCommand.Close:
					this.contextMenuTab.Items.Add(this.tsmiClose);
					break;
				case PopupMenuCommand.CloseRight:
					this.contextMenuTab.Items.Add(this.tsmiCloseRight);
					break;
				case PopupMenuCommand.CloseLeft:
					this.contextMenuTab.Items.Add(this.tsmiCloseLeft);
					break;
				case PopupMenuCommand.CloseAllButThis:
					this.contextMenuTab.Items.Add(this.tsmiCloseAllButThis);
					break;
				case PopupMenuCommand.CloseGroup:
					this.contextMenuTab.Items.Add(this.tsmiCloseThisGroup);
					break;
				case PopupMenuCommand.CloseAllButThisGroup:
					this.contextMenuTab.Items.Add(this.tsmiCloseExceptGroup);
					break;
				case PopupMenuCommand.OpenThisGroupInWindow:
					this.contextMenuTab.Items.Add(this.tsmiOpenThisGroupWnd);
					break;
				case PopupMenuCommand.AddToGroup:
					this.contextMenuTab.Items.Add(this.tsmiAddToGroup);
					break;
				case PopupMenuCommand.CreateGroup:
					this.contextMenuTab.Items.Add(this.tsmiCreateGroup);
					break;
				case PopupMenuCommand.AddToLibrary:
					this.contextMenuTab.Items.Add(this.tsmiAddToLibrary);
					break;
				case PopupMenuCommand.CreateLibrary:
					this.contextMenuTab.Items.Add(this.tsmiCreateNewLibrary);
					break;
				case PopupMenuCommand.Lock:
					this.contextMenuTab.Items.Add(this.tsmiLockThis);
					break;
				case PopupMenuCommand.Clone:
					this.contextMenuTab.Items.Add(this.tsmiCloneThis);
					break;
				case PopupMenuCommand.OpenThisTabInWindow:
					this.contextMenuTab.Items.Add(this.tsmiCreateWindow);
					break;
				case PopupMenuCommand.CopyPath:
					this.contextMenuTab.Items.Add(this.tsmiCopyPath);
					break;
				case PopupMenuCommand.ActionsToView:
					this.contextMenuTab.Items.Add(this.tsmiViewActions);
					break;
				case PopupMenuCommand.SelectAll:
				case PopupMenuCommand.InvertSelection:
				case PopupMenuCommand.CreateLink:
				case PopupMenuCommand.CopyToFolder:
				case PopupMenuCommand.MoveToFolder:
				case PopupMenuCommand.LinkToFolder:
				case PopupMenuCommand.CopyToTab:
				case PopupMenuCommand.MoveToTab:
				case PopupMenuCommand.LinkToTab:
				case PopupMenuCommand.CopyFromFolder:
				case PopupMenuCommand.MoveFromFolder:
				case PopupMenuCommand.LinkFromFolder:
				case PopupMenuCommand.ExtendedRename:
				case PopupMenuCommand.RenameViewDisabled:
					break;
				case PopupMenuCommand.CopyView:
					this.contextMenuTab.Items.Add(this.tsmiCopy);
					break;
				case PopupMenuCommand.CutView:
					this.contextMenuTab.Items.Add(this.tsmiCut);
					break;
				case PopupMenuCommand.PasteToView:
					this.contextMenuTab.Items.Add(this.tsmiPaste);
					break;
				case PopupMenuCommand.PasteShortcut:
					this.contextMenuTab.Items.Add(this.tsmiPasteShortcut);
					break;
				case PopupMenuCommand.DeleteView:
					this.contextMenuTab.Items.Add(this.tsmiDelete);
					break;
				case PopupMenuCommand.RenameView:
					this.contextMenuTab.Items.Add(this.tstbRename);
					break;
				case PopupMenuCommand.PropertiesOfView:
					this.contextMenuTab.Items.Add(this.tsmiProp);
					break;
				case PopupMenuCommand.TabHistoryMenu:
					this.contextMenuTab.Items.Add(this.tsmiHistory);
					break;
				case PopupMenuCommand.TabAlias:
					if (!Config.Bool(Scts.TabAutoSuffix))
					{
						this.contextMenuTab.Items.Add(this.tstbTabAlias);
					}
					break;
				case PopupMenuCommand.EmptyRecycle:
					this.contextMenuTab.Items.Add(this.tsmiEmptyRecycle);
					break;
				default:
					if (popupMenuCommand != PopupMenuCommand.CloseAllTab)
					{
						if (popupMenuCommand == PopupMenuCommand.Separator)
						{
							this.contextMenuTab.Items.Add(new ToolStripSeparatorEx());
						}
					}
					else if (this.TargetView != TargetView.Default)
					{
						this.contextMenuTab.Items.Add(this.tsmiCloseAllTabs);
					}
					break;
				}
			}
			this.contextMenuTab.Alpha = Config.MenuOpacity;
		}

		protected void InitializeBarMenu()
		{
			if (this.tsmiGroups == null)
			{
				Graphic.EnsureMenuImageKeys();
				this.tsmiGroups = new QMenuItem(StringResources.TabBar.Menu[16], StringResources.ButtonBar.Tooltip[3], MenuGenre.None);
				this.tsmiRecentTab = new QMenuItem(StringResources.TabBar.Menu[17], StringResources.ButtonBar.Tooltip[4], MenuGenre.None);
				this.tsmiRecentFile = new QMenuItem(StringResources.TabBar.Menu[18], StringResources.ButtonBar.Tooltip[20], MenuGenre.None);
				this.tsmiLastActiv = new QMenuItem(StringResources.TabBar.Menu[19], StringResources.TabBar.Tooltip[22], MenuGenre.None);
				this.tsmiBrowseFolder = new QMenuItem(StringResources.TabBar.Menu[20], StringResources.TabBar.Tooltip[23], MenuGenre.None);
				this.tsmiCloseAllButCurrent = new QMenuItem(StringResources.TabBar.Menu[21], StringResources.TabBar.Tooltip[24], MenuGenre.None);
				this.tsmiCloseWindow = new QMenuItem(StringResources.TabBar.Menu[22], StringResources.TabBar.Tooltip[25], MenuGenre.None);
				this.tsmiMergeWindows = new QMenuItem(StringResources.TabBar.Menu[23], StringResources.TabBar.Tooltip[26], MenuGenre.None);
				this.tsmiRstrTabPrvWnd = new QMenuItem(StringResources.TabBar.Menu[25], StringResources.TabBar.Tooltip[32], MenuGenre.None);
				this.tsmiUndoClosed = new QMenuItem(StringResources.TabBar.Menu[26], StringResources.TabBar.Tooltip[33], MenuGenre.None);
				this.tsmiTabOrder = new QMenuItem(StringResources.TabBar.Menu[24], StringResources.TabBar.Tooltip[27], MenuGenre.None);
				this.tsmiKeyFinder = new QMenuItem(StringResources.Global.Menu[4], StringResources.Global.Tooltip[4], MenuGenre.None);
				this.tsmiExtendedRenamer = new QMenuItem(PopupMenuCommand.ExtendedRename, MenuGenre.TabBar, StringResources.TabBar.MenuViewActions[11], StringResources.TabBar.TooltipViewActions[11], null);
				this.tsmiFolderOptions = new QMenuItem(StringResources.Global.Menu[5], StringResources.Global.Tooltip[5], MenuGenre.None);
				this.tsmiOption = new QMenuItem(StringResources.Global.Menu[6], StringResources.Global.Tooltip[6], MenuGenre.None);
				this.tsmiHelp = new QMenuItem(StringResources.Global.Menu[31], StringResources.OpenHelp, MenuGenre.None);
				this.tsmi_Order_Name = new QMenuItem(StringResources.TabBar.MenuOrder[0], StringResources.TabBar.Tooltip[28], MenuGenre.None);
				this.tsmi_Order_Drve = new QMenuItem(StringResources.TabBar.MenuOrder[1], StringResources.TabBar.Tooltip[29], MenuGenre.None);
				this.tsmi_Order_Actv = new QMenuItem(StringResources.TabBar.MenuOrder[2], StringResources.TabBar.Tooltip[30], MenuGenre.None);
				this.tsmi_Order_Reverse = new QMenuItem(StringResources.TabBar.MenuOrder[3], StringResources.TabBar.Tooltip[31], MenuGenre.None);
				this.tsmi_Order_Device = new QMenuItem(StringResources.TabBar.MenuOrder[4], StringResources.TabBar.Tooltip[39], MenuGenre.None);
				this.tsmiToolbars = new QMenuItem(StringResources.Global.Menu[0], StringResources.Global.Tooltip[0], MenuGenre.None);
				this.tsmiLockToolbar = new QMenuItem(StringResources.Global.Menu[1], StringResources.Global.Tooltip[1], MenuGenre.None);
				this.tsmiAutoHideToolbars = new QMenuItem(StringResources.Global.Menu[2], StringResources.Global.Tooltip[2], MenuGenre.None);
				this.tsmiStayAboveDefView = new QMenuItem(StringResources.TabBar.Menu[31], StringResources.TabBar.Tooltip[38], MenuGenre.None);
				this.contextMenuBar.ClearIfOnlyDummy();
				DropDownMenuEx dropDownMenuEx = new DropDownMenuEx(this.components, true, false);
				dropDownMenuEx.TargetView = this.TargetView;
				dropDownMenuEx.ReorderFinished += this.ddmrGroup_ReorderFinished;
				dropDownMenuEx.ItemClicked += this.ddmrGroup_ItemClicked;
				dropDownMenuEx.ItemRightClicked += MenuUtility.GroupMenu_ItemRightClicked;
				dropDownMenuEx.ItemMiddleClicked += this.ddmrGroup_ItemMiddleClicked;
				dropDownMenuEx.Opening += this.ddmrGroup_Opening;
				dropDownMenuEx.ImageList = Graphic.ImageList;
				dropDownMenuEx.ExplorerHandle = this.hwndExplorer;
				dropDownMenuEx.ProhibitedKey.Add("groupsManagement");
				dropDownMenuEx.Renamable = true;
				dropDownMenuEx.Renaming += MenuUtility.GroupMenu_Renaming;
				dropDownMenuEx.Renamed += MenuUtility.GroupMenu_Renamed;
				this.tsmiGroups.DropDown = dropDownMenuEx;
				DropDownMenuEx dropDownMenuEx2 = new DropDownMenuEx(this.components);
				dropDownMenuEx2.ReorderEnabled = false;
				dropDownMenuEx2.ImageList = Graphic.ImageList;
				dropDownMenuEx2.ItemClicked += this.ddmrRecentTab_ItemClicked;
				dropDownMenuEx2.ItemRightClicked += this.dropDowns_ItemRightClicked;
				dropDownMenuEx2.Opening += this.ddmrRecentTab_Opening;
				this.tsmiRecentTab.DropDown = dropDownMenuEx2;
				DropDownMenuEx dropDownMenuEx3 = new DropDownMenuEx(this.components);
				dropDownMenuEx3.DragParentWindow = this.hwndExplorer;
				dropDownMenuEx3.MenuMouseDown += MenuUtility.RecentFileMenu_MenuMouseDown;
				dropDownMenuEx3.MenuDragMove += MenuUtility.RecentFileMenu_MenuDragMove;
				dropDownMenuEx3.ItemClicked += this.ddmrRecentFile_ItemClicked;
				dropDownMenuEx3.ItemRightClicked += this.dropDowns_ItemRightClicked;
				dropDownMenuEx3.Opening += this.ddmrRecentFile_Opening;
				dropDownMenuEx3.ImageList = Graphic.ImageList;
				this.tsmiRecentFile.DropDown = dropDownMenuEx3;
				this.tsmiToolbars.DropDown = ContextMenuStripEx.Create(this.components, MenuUtility.CreateToolbarMenuItems(false, true));
				this.tsmiToolbars.DropDownOpening += this.tsmiToolBars_DropDownOpening;
				this.tsmiToolbars.DropDownItemClicked += this.tsmiToolBars_DropDownItemClicked;
				this.tsmiTabOrder.DropDown = ContextMenuStripEx.Create(this.components, new ToolStripItem[]
				{
					this.tsmi_Order_Name,
					this.tsmi_Order_Drve,
					this.tsmi_Order_Actv,
					this.tsmi_Order_Device,
					new ToolStripSeparatorEx(),
					this.tsmi_Order_Reverse
				});
				this.tsmiTabOrder.DropDownItemClicked += this.menuitemTabOrder_DropDownItemClicked;
			}
			if (QEnvironment.InNightMode)
			{
				this.tsmiGroups.ImageKey = "group_N";
				this.tsmiRecentTab.ImageKey = "recenttab_N";
				this.tsmiRecentFile.ImageKey = "recentfile_N";
				this.tsmiOption.ImageKey = "option_N";
			}
			else
			{
				this.tsmiGroups.ImageKey = "group";
				this.tsmiRecentTab.ImageKey = "recenttab";
				this.tsmiRecentFile.ImageKey = "recentfile";
				this.tsmiOption.ImageKey = "option";
			}
			this.tsmiFolderOptions.ImageKey = "folderopt";
			this.tsmiKeyFinder.ImageKey = "keyboard";
			this.tsmiHelp.ImageKey = "help";
			if (Config.Bool(Scts.ShowTooltip) && Config.Bool(Scts.DetailTooltip))
			{
				if (this.tsmiGroups.ToolTipText == null)
				{
					this.tsmiGroups.ToolTipText = this.tsmiGroups.Details;
					this.tsmiRecentTab.ToolTipText = this.tsmiRecentTab.Details;
					this.tsmiRecentFile.ToolTipText = this.tsmiRecentFile.Details;
					this.tsmiBrowseFolder.ToolTipText = this.tsmiBrowseFolder.Details;
					this.tsmiCloseAllButCurrent.ToolTipText = this.tsmiCloseAllButCurrent.Details;
					this.tsmiCloseWindow.ToolTipText = this.tsmiCloseWindow.Details;
					this.tsmiMergeWindows.ToolTipText = this.tsmiMergeWindows.Details;
					this.tsmiRstrTabPrvWnd.ToolTipText = this.tsmiRstrTabPrvWnd.Details;
					this.tsmiUndoClosed.ToolTipText = this.tsmiUndoClosed.Details;
					this.tsmiTabOrder.ToolTipText = this.tsmiTabOrder.Details;
					this.tsmi_Order_Name.ToolTipText = this.tsmi_Order_Name.Details;
					this.tsmi_Order_Drve.ToolTipText = this.tsmi_Order_Drve.Details;
					this.tsmi_Order_Actv.ToolTipText = this.tsmi_Order_Actv.Details;
					this.tsmi_Order_Reverse.ToolTipText = this.tsmi_Order_Reverse.Details;
					this.tsmi_Order_Device.ToolTipText = this.tsmi_Order_Device.Details;
					this.tsmiKeyFinder.ToolTipText = this.tsmiKeyFinder.Details;
					this.tsmiExtendedRenamer.ToolTipText = this.tsmiExtendedRenamer.Details;
					this.tsmiFolderOptions.ToolTipText = this.tsmiFolderOptions.Details;
					this.tsmiOption.ToolTipText = this.tsmiOption.Details;
					this.tsmiHelp.ToolTipText = this.tsmiHelp.Details;
					this.tsmiStayAboveDefView.ToolTipText = this.tsmiStayAboveDefView.Details;
				}
			}
			else if (this.tsmiGroups.ToolTipText != null)
			{
				this.tsmiGroups.ToolTipText = (this.tsmiRecentTab.ToolTipText = (this.tsmiRecentFile.ToolTipText = (this.tsmiBrowseFolder.ToolTipText = (this.tsmiCloseAllButCurrent.ToolTipText = (this.tsmiCloseWindow.ToolTipText = (this.tsmiMergeWindows.ToolTipText = (this.tsmiRstrTabPrvWnd.ToolTipText = (this.tsmiUndoClosed.ToolTipText = (this.tsmiTabOrder.ToolTipText = (this.tsmi_Order_Name.ToolTipText = (this.tsmi_Order_Drve.ToolTipText = (this.tsmi_Order_Actv.ToolTipText = (this.tsmi_Order_Reverse.ToolTipText = (this.tsmi_Order_Device.ToolTipText = (this.tsmiKeyFinder.ToolTipText = (this.tsmiExtendedRenamer.ToolTipText = (this.tsmiFolderOptions.ToolTipText = (this.tsmiOption.ToolTipText = (this.tsmiHelp.ToolTipText = (this.tsmiStayAboveDefView.ToolTipText = null))))))))))))))))))));
			}
			this.contextMenuBar.Items.Clear();
			foreach (PopupMenuCommand popupMenuCommand in TabBarPopupMenu.DefaultItems)
			{
				switch (popupMenuCommand)
				{
				case PopupMenuCommand.Options:
					this.contextMenuBar.Items.Add(this.tsmiOption);
					break;
				case PopupMenuCommand.CommadBarOptions:
				case PopupMenuCommand.FreezeBar:
					break;
				case PopupMenuCommand.LockToolBars:
					this.contextMenuBar.Items.Add(this.tsmiLockToolbar);
					break;
				case PopupMenuCommand.Toolbars:
					this.contextMenuBar.Items.Add(this.tsmiToolbars);
					break;
				case PopupMenuCommand.Autohide:
					this.contextMenuBar.Items.Add(this.tsmiAutoHideToolbars);
					break;
				case PopupMenuCommand.KeyFinder:
					this.contextMenuBar.Items.Add(this.tsmiKeyFinder);
					break;
				case PopupMenuCommand.FolderOptions:
					this.contextMenuBar.Items.Add(this.tsmiFolderOptions);
					break;
				case PopupMenuCommand.Help:
					this.contextMenuBar.Items.Add(this.tsmiHelp);
					break;
				default:
					switch (popupMenuCommand)
					{
					case PopupMenuCommand.ExtendedRename:
						this.contextMenuBar.Items.Add(this.tsmiExtendedRenamer);
						break;
					case PopupMenuCommand.CopyView:
					case PopupMenuCommand.CutView:
					case PopupMenuCommand.PasteToView:
					case PopupMenuCommand.PasteShortcut:
					case PopupMenuCommand.DeleteView:
					case PopupMenuCommand.RenameView:
					case PopupMenuCommand.RenameViewDisabled:
					case PopupMenuCommand.PropertiesOfView:
					case PopupMenuCommand.TabHistoryMenu:
					case PopupMenuCommand.TabAlias:
					case PopupMenuCommand.EmptyRecycle:
					case PopupMenuCommand.AppLauncherMenu:
						break;
					case PopupMenuCommand.GroupMenu:
						this.contextMenuBar.Items.Add(this.tsmiGroups);
						break;
					case PopupMenuCommand.RecentTabMenu:
						this.contextMenuBar.Items.Add(this.tsmiRecentTab);
						break;
					case PopupMenuCommand.RecentFileMenu:
						this.contextMenuBar.Items.Add(this.tsmiRecentFile);
						break;
					case PopupMenuCommand.LastActiveTab:
						this.contextMenuBar.Items.Add(this.tsmiLastActiv);
						break;
					case PopupMenuCommand.BrowseFolder:
						this.contextMenuBar.Items.Add(this.tsmiBrowseFolder);
						break;
					case PopupMenuCommand.CloseAllButActive:
						this.contextMenuBar.Items.Add(this.tsmiCloseAllButCurrent);
						break;
					case PopupMenuCommand.CloseWindow:
						this.contextMenuBar.Items.Add(this.tsmiCloseWindow);
						break;
					case PopupMenuCommand.Merge:
						this.contextMenuBar.Items.Add(this.tsmiMergeWindows);
						break;
					case PopupMenuCommand.RestoreTabs:
						this.contextMenuBar.Items.Add(this.tsmiRstrTabPrvWnd);
						break;
					case PopupMenuCommand.LastClosedTab:
						this.contextMenuBar.Items.Add(this.tsmiUndoClosed);
						break;
					case PopupMenuCommand.TabArrangeMenu:
						this.contextMenuBar.Items.Add(this.tsmiTabOrder);
						break;
					case PopupMenuCommand.StayAboveDefView:
						if (this is QTTabBarClass && !this.IsBottomBar)
						{
							this.contextMenuBar.Items.Add(this.tsmiStayAboveDefView);
						}
						break;
					case PopupMenuCommand.Sync:
						this.contextMenuBar.Items.Add(this.tsmiSync);
						break;
					default:
						if (popupMenuCommand == PopupMenuCommand.Separator)
						{
							this.contextMenuBar.Items.Add(new ToolStripSeparatorEx());
						}
						break;
					}
					break;
				}
			}
			this.contextMenuBar.Alpha = Config.MenuOpacity;
		}

		void InitializeSyncMenu()
		{
			if (this.tsmiSync == null)
			{
				this.tsmiSync = new QMenuItem(StringResources.Global.ViewSync[0], StringResources.Global.Tooltip[12], MenuGenre.None);
				this.tsmiSyncScroll = new QMenuItem(StringResources.Global.ViewSync[1], StringResources.Global.Tooltip[13], MenuGenre.None);
				this.tsmiSyncNavigation = new QMenuItem(StringResources.Global.ViewSync[2], StringResources.Global.Tooltip[14], MenuGenre.None);
				this.tsmiSync.DropDown = ContextMenuStripEx.Create(this.components, new ToolStripMenuItem[]
				{
					this.tsmiSyncScroll,
					this.tsmiSyncNavigation
				});
				this.tsmiSync.DropDownItemClicked += this.tsmiSync_DropDownItemClicked;
			}
			this.tsmiSync.Enabled = (this.explorerManager.Toolbars.IsSecondViewBarAvailable || this.explorerManager.Toolbars.IsThirdViewBarAvailable);
			this.tsmiSyncScroll.Checked = this.explorerManager.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Scroll);
			this.tsmiSyncNavigation.Checked = this.explorerManager.ViewSyncManager.SynchronizationLevel.HasFlag(ViewSynchronizationLevel.Navigation);
			if (Config.Bool(Scts.ShowTooltip) && Config.Bool(Scts.DetailTooltip))
			{
				if (this.tsmiSync.ToolTipText == null)
				{
					this.tsmiSync.ToolTipText = this.tsmiSync.Details;
					this.tsmiSyncScroll.ToolTipText = this.tsmiSyncScroll.Details;
					this.tsmiSyncNavigation.ToolTipText = this.tsmiSyncNavigation.Details;
					return;
				}
			}
			else if (this.tsmiSync.ToolTipText != null)
			{
				this.tsmiSync.ToolTipText = (this.tsmiSyncScroll.ToolTipText = (this.tsmiSyncNavigation.ToolTipText = null));
			}
		}

		protected void InitializeNavButtons(bool fSync, int configValue, bool fResumeLayout = false)
		{
			this.toolStrip = new ToolStripEx();
			this.buttonBack = new ToolStripButton();
			this.buttonForward = new ToolStripButton();
			this.toolStrip.SuspendLayout();
			Graphic.EnsureMenuImageKeys();
			this.toolStrip.Dock = ((configValue == 0) ? DockStyle.Right : DockStyle.Left);
			this.toolStrip.AutoSize = false;
			this.toolStrip.CanOverflow = false;
			this.toolStrip.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.toolStrip.GotFocus += this.Controls_GotFocus;
			this.toolStrip.GripStyle = ToolStripGripStyle.Hidden;
			this.toolStrip.Items.AddRange(new ToolStripItem[]
			{
				this.buttonBack,
				this.buttonForward,
				this.buttonNavHistoryMenu
			});
			this.toolStrip.Renderer = new ToolbarRenderer();
			this.toolStrip.ShowItemToolTipsEx = Config.Bool(Scts.ShowTooltip);
			this.toolStrip.Width = 63;
			this.toolStrip.TabStop = false;
			this.toolStrip.BackColor = Color.Transparent;
			this.buttonBack.AutoSize = false;
			this.buttonBack.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.buttonBack.Enabled = (fSync && (this.navBtnsFlag & 1) != 0);
			this.buttonBack.Size = new Size(21, 21);
			this.buttonBack.Click += this.NavigationButtons_Click;
			this.buttonForward.AutoSize = false;
			this.buttonForward.DisplayStyle = ToolStripItemDisplayStyle.Image;
			this.buttonForward.Enabled = (fSync && (this.navBtnsFlag & 2) != 0);
			this.buttonForward.Size = new Size(21, 21);
			this.buttonForward.Click += this.NavigationButtons_Click;
			this.UpdateNavButtonsImage();
			if (fResumeLayout)
			{
				this.toolStrip.ResumeLayout();
			}
		}

		void UpdateNavButtonsImage()
		{
			if (this.buttonBack != null)
			{
				string text = QEnvironment.InNightMode ? "navFwrd_N" : "navFwrd";
				string text2 = QEnvironment.InNightMode ? "navBack_N" : "navBack";
				this.buttonBack.Image = Graphic.ImageList.Images[QEnvironment.RightToLeft ? text : text2];
				this.buttonForward.Image = Graphic.ImageList.Images[QEnvironment.RightToLeft ? text2 : text];
			}
		}

		internal static string MakeTravelBtnTooltipText(bool fBack, LogData log)
		{
			if (log == null)
			{
				return string.Empty;
			}
			string text = log.EnsurePath() ?? string.Empty;
			string text2 = PathString.MakeDisplayText(text, log.IDL, 260, false);
			bool flag;
			if (!string.IsNullOrEmpty(text2))
			{
				string format = StringResources.ButtonBar.Tooltip[fBack ? 0 : 1];
				while (string.Format(format, text2).Length > 79)
				{
					if (text2.Length < 4)
					{
						return "format invalid.";
					}
					text2 = PathString.MakeEndEllipsis(text2, text2.Length - 1, out flag);
				}
				return string.Format(format, text2);
			}
			return PathString.MakeEndEllipsis(text, 79, out flag);
		}

		protected void ShowTabMenu(int index)
		{
			this.tabContextMenued = this.tabControl.Tabs[index];
			Rectangle tabRect = this.tabControl.GetTabRect(index, true);
			this.contextMenuTab.Show(base.PointToScreen(new Point(QEnvironment.RightToLeft ? (tabRect.Left - 10) : (tabRect.Right + 10), tabRect.Bottom - 10)));
		}

		internal void ShowActiveTabMenu()
		{
			ReflectionUtil.SetShowUnderlines();
			this.tabContextMenued = this.tabManager.ActiveTab;
			Rectangle tabRect = this.tabControl.GetTabRect(this.tabControl.SelectedIndex, true);
			this.contextMenuTab.Show(base.PointToScreen(new Point(tabRect.Right + 10, tabRect.Bottom - 10)));
		}

		internal void ShowBarMenu()
		{
			ReflectionUtil.SetShowUnderlines();
			Rectangle tabRect = this.tabControl.GetTabRect(this.tabControl.TabCount - 1, true);
			this.contextMenuBar.Show(base.PointToScreen(new Point(tabRect.Right + 10, tabRect.Bottom - 10)));
		}

		internal List<QMenuItem> CreateNavBtnMenuItems(bool fCurrent)
		{
			List<QMenuItem> list = new List<QMenuItem>();
			QTabItem qtabItem = fCurrent ? this.tabManager.ActiveTab : this.tabContextMenued;
			if (qtabItem != null)
			{
				LogData[] logBack = qtabItem.NavigationLog.GetLogBack();
				LogData[] logForward = qtabItem.NavigationLog.GetLogForward();
				if (logBack.Length + logForward.Length > 1)
				{
					for (int i = logBack.Length - 1; i >= 0; i--)
					{
						QMenuItem qmenuItem = MenuUtility.CreateMenuItem(logBack[i], new MenuItemArguments(null, true, i, MenuGenre.Navigation));
						using (ShellItem shellItem = new ShellItem(logBack[i].IDL, true))
						{
							qmenuItem.Enabled = shellItem.Available;
						}
						if (qmenuItem.Enabled && i == 0)
						{
							qmenuItem.BackColor = ((QEnvironment.InNightMode && RendererProvider.Mode == MenuRenderingMode.Windows10) ? ShellColors.Default : Graphic.MakeModColor(SystemColors.Highlight));
						}
						list.Add(qmenuItem);
					}
					for (int j = 0; j < logForward.Length; j++)
					{
						QMenuItem qmenuItem2 = MenuUtility.CreateMenuItem(logForward[j], new MenuItemArguments(null, false, j + 1, MenuGenre.Navigation));
						using (ShellItem shellItem2 = new ShellItem(logForward[j].IDL, true))
						{
							qmenuItem2.Enabled = shellItem2.Available;
						}
						list.Add(qmenuItem2);
					}
				}
			}
			return list;
		}

		internal List<ToolStripItem> CreateBranchMenu(bool fCurrent, IContainer container)
		{
			List<ToolStripItem> list = new List<ToolStripItem>();
			QTabItem qtabItem = fCurrent ? this.tabManager.ActiveTab : this.tabContextMenued;
			if (qtabItem != null)
			{
				LogData[] branches = qtabItem.NavigationLog.Branches;
				if (branches.Length != 0)
				{
					QMenuItem qmenuItem = new QMenuItem(StringResources.Global.Menu[8], StringResources.Global.Tooltip[7], MenuGenre.Branch);
					qmenuItem.Tag = qtabItem;
					qmenuItem.UsePrefix = true;
					qmenuItem.ToolTipText = ((Config.Bool(Scts.ShowTooltip) && Config.Bool(Scts.DetailTooltip)) ? StringResources.Global.Tooltip[7] : null);
					qmenuItem.DropDown = new DropDownMenuBase(container, true, true);
					qmenuItem.DropDown.ImageList = Graphic.ImageList;
					qmenuItem.DropDownItemClicked += this.tsmiBranchRoot_DropDownItemClicked;
					int num = -1;
					LogData[] array = branches;
					int i = 0;
					while (i < array.Length)
					{
						LogData logData = array[i];
						num++;
						using (ShellItem shellItem = new ShellItem(logData.IDL, true))
						{
							if (!shellItem.Available)
							{
								goto IL_10E;
							}
						}
						goto IL_F1;
						IL_10E:
						i++;
						continue;
						IL_F1:
						qmenuItem.DropDownItems.Add(MenuUtility.CreateMenuItem(logData, new MenuItemArguments(null, false, num, MenuGenre.Branch)));
						goto IL_10E;
					}
					if (qmenuItem.DropDownItems.Count > 0)
					{
						list.Add(new ToolStripSeparatorEx());
						list.Add(qmenuItem);
					}
				}
			}
			return list;
		}

		void contextMenuTab_Opening(object sender, CancelEventArgs e)
		{
			if (this.tabContextMenued == null)
			{
				e.Cancel = true;
				return;
			}
			int num = this.tabControl.Tabs.IndexOf(this.tabContextMenued);
			if (num == -1)
			{
				e.Cancel = true;
				return;
			}
			this.contextMenuTab.SuspendLayout();
			this.InitializeTabMenu();
			this.tabControl.SetContextMenuState(true, this.tabContextMenued);
			bool flag = this.tabContextMenued == this.tabManager.ActiveTab;
			if (this.tabControl.TabCount == 1)
			{
				this.tsmiCloseAllButThis.Enabled = (this.tsmiCloseLeft.Enabled = (this.tsmiCloseRight.Enabled = false));
			}
			else
			{
				this.tsmiCloseAllButThis.Enabled = true;
				this.tsmiCloseLeft.Enabled = (num != 0);
				this.tsmiCloseRight.Enabled = (num != this.tabControl.TabCount - 1);
			}
			this.tsmiClose.Enabled = !this.tabContextMenued.Locked;
			if (this.tabContextMenued.Group != null)
			{
				bool hasValidColor = !Config.Bool(Scts.TabGroupColorNoApplyToMenu) && this.tabContextMenued.Group.HasValidColor;
				this.tsmiCloseThisGroup.GroupItemInfo = this.tabContextMenued.Group;
				this.tsmiCloseThisGroup.HasValidColor = hasValidColor;
				this.tsmiCloseThisGroup.Enabled = true;
				this.tsmiCloseThisGroup.Text = StringResources.TabBar.Menu[27] + " - " + this.tabContextMenued.Group.Name;
				this.tsmiCloseExceptGroup.GroupItemInfo = this.tabContextMenued.Group;
				this.tsmiCloseExceptGroup.HasValidColor = hasValidColor;
				this.tsmiCloseExceptGroup.Enabled = true;
				this.tsmiCloseExceptGroup.Text = StringResources.TabBar.Menu[28] + " - " + this.tabContextMenued.Group.Name;
				this.tsmiOpenThisGroupWnd.GroupItemInfo = this.tabContextMenued.Group;
				this.tsmiOpenThisGroupWnd.HasValidColor = hasValidColor;
				this.tsmiOpenThisGroupWnd.Enabled = true;
				this.tsmiOpenThisGroupWnd.Text = StringResources.TabBar.Menu[29] + " - " + this.tabContextMenued.Group.Name;
			}
			else
			{
				this.tsmiCloseThisGroup.GroupItemInfo = null;
				this.tsmiCloseThisGroup.HasValidColor = false;
				this.tsmiCloseThisGroup.Enabled = false;
				this.tsmiCloseThisGroup.Text = StringResources.TabBar.Menu[27];
				this.tsmiCloseExceptGroup.GroupItemInfo = null;
				this.tsmiCloseExceptGroup.HasValidColor = false;
				this.tsmiCloseExceptGroup.Enabled = false;
				this.tsmiCloseExceptGroup.Text = StringResources.TabBar.Menu[28];
				this.tsmiOpenThisGroupWnd.GroupItemInfo = null;
				this.tsmiOpenThisGroupWnd.HasValidColor = false;
				this.tsmiOpenThisGroupWnd.Enabled = false;
				this.tsmiOpenThisGroupWnd.Text = StringResources.TabBar.Menu[29];
			}
			this.tsmiLockThis.Text = (this.tabContextMenued.Locked ? StringResources.TabBar.Menu[9] : StringResources.TabBar.Menu[8]);
			if (GroupManager.ItemCount > 0 && this.tsmiAddToGroup.DropDown.Items.Count == 0)
			{
				this.tsmiAddToGroup.DropDown.Items.Add(MenuUtility.CreateDummyItem(false));
			}
			if (this.tabContextMenued.NavigationLog.GetLogBack().Length + this.tabContextMenued.NavigationLog.GetLogForward().Length > 1)
			{
				this.tsmiHistory.Enabled = true;
				if (this.tsmiHistory.DropDown.Items.Count == 0)
				{
					this.tsmiHistory.DropDown.Items.Add(MenuUtility.CreateDummyItem(false));
				}
			}
			else
			{
				while (this.tsmiHistory.DropDownItems.Count > 0)
				{
					this.tsmiHistory.DropDownItems[0].Dispose();
				}
				this.tsmiHistory.Enabled = false;
			}
			if (!Config.Bool(Scts.TabAutoSuffix))
			{
				this.tstbTabAlias.SetTextToEdit(this.tabContextMenued.Comment);
				this.tstbTabAlias.Font = this.contextMenuTab.Font;
				switch (RendererProvider.Mode)
				{
				case MenuRenderingMode.Windows7:
				case MenuRenderingMode.WindowsXP:
				case MenuRenderingMode.Windows8:
					this.tstbTabAlias.BackColor = this.contextMenuTab.BackColor;
					this.tstbTabAlias.ForeColor = SystemColors.WindowText;
					goto IL_4DB;
				case MenuRenderingMode.Windows10:
					if (QEnvironment.InNightMode)
					{
						this.tstbTabAlias.BackColor = ShellColors.Light;
						this.tstbTabAlias.ForeColor = ShellColors.Text;
						goto IL_4DB;
					}
					this.tstbTabAlias.BackColor = SystemColors.Window;
					this.tstbTabAlias.ForeColor = SystemColors.WindowText;
					goto IL_4DB;
				}
				this.tstbTabAlias.BackColor = SystemColors.Window;
				this.tstbTabAlias.ForeColor = SystemColors.WindowText;
				IL_4DB:
				this.tstbTabAlias.Margin = new Padding(ToolStripTextBoxLabel.GetLeftMargin(base.Scaling), 0, 0, 0);
			}
			this.tsmiAddToLibrary.Enabled = (this.tsmiCreateNewLibrary.Enabled = (this.tsmiCut.Enabled = (this.tsmiCopy.Enabled = (this.tsmiPaste.Enabled = (this.tsmiPasteShortcut.Enabled = (this.tsmiDelete.Enabled = (this.tsmiProp.Enabled = false)))))));
			bool flag2 = false;
			int num2 = this.contextMenuTab.Items.IndexOf(this.tstbRename);
			bool flag3 = false;
			try
			{
				this.tstbRename.IDL = null;
				using (ShellItem shellItem = new ShellItem(this.tabContextMenued.CurrentIDL, this.hwndExplorer, ResolveOption.UI, 3000, false))
				{
					if (shellItem.Available)
					{
						if (num2 != -1 && shellItem.CanRename && shellItem.IsFileSystem && shellItem.HasPath && !PathString.IsDrive(shellItem.Path))
						{
							this.tstbRename.IDL = this.tabContextMenued.CurrentIDL;
							this.tstbRename.SetTextToEdit(shellItem.DisplayName);
							this.tstbRename.Font = this.contextMenuTab.Font;
							switch (RendererProvider.Mode)
							{
							case MenuRenderingMode.Windows7:
							case MenuRenderingMode.WindowsXP:
							case MenuRenderingMode.Windows8:
								this.tstbRename.BackColor = this.contextMenuTab.BackColor;
								this.tstbRename.ForeColor = SystemColors.WindowText;
								goto IL_6F9;
							case MenuRenderingMode.Windows10:
								if (QEnvironment.InNightMode)
								{
									this.tstbRename.BackColor = ShellColors.Light;
									this.tstbRename.ForeColor = ShellColors.Text;
									goto IL_6F9;
								}
								this.tstbRename.BackColor = SystemColors.Window;
								this.tstbRename.ForeColor = SystemColors.WindowText;
								goto IL_6F9;
							}
							this.tstbRename.BackColor = SystemColors.Window;
							this.tstbRename.ForeColor = SystemColors.WindowText;
							IL_6F9:
							this.tstbRename.Margin = new Padding(ToolStripTextBoxLabel.GetLeftMargin(base.Scaling), 0, 0, 0);
							flag2 = true;
						}
						bool flag4 = !shellItem.IsReadOnly && ShellMethods.ClipboardContainsFileDropList(false, true);
						this.tsmiCut.Enabled = shellItem.CanMove;
						this.tsmiCopy.Enabled = shellItem.CanCopy;
						this.tsmiPaste.Enabled = flag4;
						this.tsmiPasteShortcut.Enabled = (flag4 && ShellMethods.GetPreferredDropEffectFromClipboard() == DragDropEffects.Copy);
						this.tsmiDelete.Enabled = shellItem.CanDelete;
						this.tsmiProp.Enabled = shellItem.HasPropertySheet;
						this.tsmiCreateNewLibrary.Enabled = (this.tsmiAddToLibrary.Enabled = (this.tsmiFileRenamerDialog.Enabled = shellItem.IsFileSystem));
						if (PathString.IsRecycleBin(shellItem.Path))
						{
							flag3 = true;
						}
					}
				}
			}
			catch
			{
			}
			if (!flag2 && num2 != -1)
			{
				this.contextMenuTab.Items.Remove(this.tstbRename);
				this.contextMenuTab.Items.Insert(num2, this.tsmiRenameDisabled);
			}
			if (!flag)
			{
				this.contextMenuTab.Items.Remove(this.tsmiViewActions);
			}
			if (this.tsmiAddToLibrary.DropDown.Items.Count == 0)
			{
				this.tsmiAddToLibrary.DropDown.Items.Add(MenuUtility.CreateDummyItem(false));
			}
			if (!flag3)
			{
				this.contextMenuTab.Items.Remove(this.tsmiEmptyRecycle);
			}
			this.InitializePluginMenuItemsInTabMenu();
			if (flag && !Config.Bool(Scts.DisableMenuShortcutKeyString))
			{
				this.tsmiClose.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[8] & -2097153);
				this.tsmiCloseRight.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[11]);
				this.tsmiCloseLeft.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[10]);
				this.tsmiCreateGroup.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[19]);
				this.tsmiLockThis.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[16]);
				this.tsmiCloneThis.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[14]);
				this.tsmiCreateWindow.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[15]);
				this.tsmiCopyPath.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[29]);
				this.tsmiCreateNewLibrary.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[79]);
				this.tsmiFileRenamerDialog.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[124]);
			}
			else
			{
				this.tsmiClose.ShortcutKeyDisplayString = (this.tsmiCloseRight.ShortcutKeyDisplayString = (this.tsmiCloseLeft.ShortcutKeyDisplayString = (this.tsmiCreateGroup.ShortcutKeyDisplayString = (this.tsmiLockThis.ShortcutKeyDisplayString = (this.tsmiCloneThis.ShortcutKeyDisplayString = (this.tsmiCreateWindow.ShortcutKeyDisplayString = (this.tsmiCopyPath.ShortcutKeyDisplayString = (this.tsmiCreateNewLibrary.ShortcutKeyDisplayString = (this.tsmiFileRenamerDialog.ShortcutKeyDisplayString = string.Empty)))))))));
			}
			this.contextMenuTab.ResumeLayout(false);
			this.contextMenuTab.PerformLayout();
			this.contextMenuTab.SuspendLayout();
			this.tstbTabAlias.Size = new Size(this.contextMenuTab.Width - Graphic.ScaleBy(base.Scaling, RendererProvider.RequiresCheckMargin ? 67 : 61), this.tstbTabAlias.Height);
			this.tstbRename.Size = new Size(this.contextMenuTab.Width - Graphic.ScaleBy(base.Scaling, RendererProvider.RequiresCheckMargin ? 67 : 61), this.tstbRename.Height);
			this.contextMenuTab.ResumeLayout(false);
			this.contextMenuTab.PerformLayout();
		}

		void contextMenuTab_Closed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			this.tabControl.SetContextMenuState(false, null);
			if (this.tabContextMenued != this.tabManager.ActiveTab)
			{
				this.tabControl.Refresh();
			}
			MenuUtility.ExitMenuMode();
		}

		protected virtual void contextMenuTab_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			if (this.tabContextMenued == null)
			{
				return;
			}
			if (e.ClickedItem == this.tsmiClose)
			{
				this.tabManager.Close(this.tabContextMenued, false, false, false, false);
				return;
			}
			if (e.ClickedItem == this.tsmiCloseAllButThis)
			{
				if (this.tabControl.TabCount > 1)
				{
					this.closeMultipleTabs(from t in this.tabControl.Tabs
					where t != this.tabContextMenued
					select t);
					return;
				}
			}
			else if (e.ClickedItem == this.tsmiCloseLeft)
			{
				int num = this.tabControl.Tabs.IndexOf(this.tabContextMenued);
				if (num > 0)
				{
					this.CloseLeftRight(true, num);
					return;
				}
			}
			else if (e.ClickedItem == this.tsmiCloseRight)
			{
				int num2 = this.tabControl.Tabs.IndexOf(this.tabContextMenued);
				if (num2 >= 0)
				{
					this.CloseLeftRight(false, num2);
					return;
				}
			}
			else if (e.ClickedItem == this.tsmiCloseThisGroup)
			{
				if (this.tabContextMenued.Group != null)
				{
					this.CloseGroup(this.tabContextMenued.Group.Name);
					return;
				}
			}
			else if (e.ClickedItem == this.tsmiCloseExceptGroup)
			{
				if (this.tabContextMenued.Group != null)
				{
					this.CloseExceptGroup(this.tabContextMenued.Group.Name);
					return;
				}
			}
			else if (e.ClickedItem == this.tsmiOpenThisGroupWnd)
			{
				if (this.tabContextMenued.Group != null)
				{
					this.OpenSelectedGroupsInNewWindow(this.tabContextMenued.Group.Name);
					return;
				}
			}
			else
			{
				if (e.ClickedItem == this.tsmiCreateGroup)
				{
					this.CreateGroup(this.tabContextMenued);
					return;
				}
				if (e.ClickedItem == this.tsmiLockThis)
				{
					this.tabContextMenued.Locked = !this.tabContextMenued.Locked;
					if (this.tabContextMenued.Locked && this.tabManager.ActiveTab != null && !this.tabManager.ActiveTab.Locked && Config.Bool(Scts.LockedTabPreventsSelectionChange))
					{
						this.tabControl.SelectTab(this.tabContextMenued);
						return;
					}
				}
				else
				{
					if (e.ClickedItem == this.tsmiCloneThis)
					{
						bool fSelect = (Config.Bool(Scts.ActivateNewTab) ^ Control.ModifierKeys == Keys.Shift) && !this.CanNotActivateAnotherTab;
						this.tabManager.Clone(this.tabContextMenued, null, fSelect, -1);
						return;
					}
					if (e.ClickedItem == this.tsmiCopyPath)
					{
						ShellMethods.SetStringClipboard(this.tabContextMenued.CurrentPath, true);
						return;
					}
					if (e.ClickedItem == this.tsmiProp)
					{
						ShellMethods.ShowProperties(this.tabContextMenued.CurrentIDL, this.hwndExplorer);
						return;
					}
					if (e.ClickedItem == this.tsmiCreateWindow)
					{
						using (ShellItem shellItem = new ShellItem(this.tabContextMenued.CurrentIDL, false))
						{
							this.tabManager.OpenWindow(shellItem);
						}
						if (Config.Bool(Scts.CloseTabOnSeparated) != (Control.ModifierKeys & Keys.Shift) > Keys.None)
						{
							this.tabManager.Close(this.tabContextMenued, false, false, false, true);
							return;
						}
					}
					else
					{
						if (e.ClickedItem == this.tsmiCut || e.ClickedItem == this.tsmiCopy)
						{
							this.ClipboardTab(this.tabContextMenued, e.ClickedItem == this.tsmiCut);
							return;
						}
						if (e.ClickedItem == this.tsmiPaste)
						{
							this.PasteToTab(this.tabContextMenued);
							return;
						}
						if (e.ClickedItem == this.tsmiPasteShortcut)
						{
							using (ShellItem shellItem2 = new ShellItem(this.tabContextMenued.CurrentIDL, false))
							{
								FileOperationSound.Play(OperationSound.Paste, false, false);
								ShellFileOperation.PasteShortcutsTo(shellItem2);
								return;
							}
						}
						if (e.ClickedItem == this.tsmiDelete)
						{
							using (ShellItem shellItem3 = new ShellItem(this.tabContextMenued.CurrentIDL, false))
							{
								if (ShellFileOperation.Delete(shellItem3.ShellItemArray, this.hwndExplorer, (Control.ModifierKeys == Keys.Shift) ? FileOperationOptions.Nuke : FileOperationOptions.Normal, OperationLogger.LogSite.Unknown))
								{
									FileOperationSound.Play(OperationSound.Delete, false, false);
								}
								return;
							}
						}
						if (e.ClickedItem == this.tsmiCreateNewLibrary)
						{
							this.CreateNewLibrary(this.tabContextMenued);
							return;
						}
						if (e.ClickedItem == this.tsmiCloseAllTabs)
						{
							this.closeMultipleTabs(this.tabManager.Items);
							return;
						}
						if (e.ClickedItem == this.tsmiEmptyRecycle)
						{
							PInvoke.SHEmptyRecycleBin(ExplorerManager.ThreadExplorerHandle, null, 0);
						}
					}
				}
			}
		}

		void tsmiBranchRoot_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			QTabItem qtabItem = ((ToolStripMenuItem)sender).Tag as QTabItem;
			if (qtabItem != null)
			{
				this.NavigateBranches(qtabItem, ((QMenuItem)e.ClickedItem).MenuItemArguments.Index);
			}
		}

		protected virtual void InitializePluginMenuItemsInTabMenu()
		{
		}

		void tsmiAddToGroup_DropDownOpening(object sender, EventArgs e)
		{
			if (GroupManager.IsDirtyFor(this.tsmiAddToGroup))
			{
				this.tsmiAddToGroup.DropDown.SuspendLayout();
				while (this.tsmiAddToGroup.DropDownItems.Count > 0)
				{
					this.tsmiAddToGroup.DropDownItems[0].Dispose();
				}
				if (GroupManager.ItemCount > 0)
				{
					((DropDownMenuBase)this.tsmiAddToGroup.DropDown).Alpha = Config.MenuOpacity;
					this.tsmiAddToGroup.Enabled = true;
					using (IEnumerator<GroupItemInfo> enumerator = GroupManager.Items.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							GroupItemInfo groupItemInfo = enumerator.Current;
							if (groupItemInfo.Items.Count != 0 && !ShellMethods.IsIDLNullOrEmpty(groupItemInfo.Items[0]))
							{
								QMenuItem qmenuItem = new QMenuItem(groupItemInfo.Name, MenuGenre.Group);
								if (string.IsNullOrEmpty(groupItemInfo.IconResource))
								{
									qmenuItem.SetImageReservationKey(groupItemInfo.EnsurePath(0), null);
								}
								else
								{
									qmenuItem.ImageKey = Graphic.EnsureImageKeyFromIconResource(groupItemInfo.IconResource, Graphic.ImageList);
								}
								qmenuItem.GroupItemInfo = groupItemInfo;
								this.tsmiAddToGroup.DropDownItems.Add(qmenuItem);
							}
						}
						goto IL_12F;
					}
				}
				this.tsmiAddToGroup.Enabled = false;
				IL_12F:
				this.tsmiAddToGroup.DropDown.ResumeLayout();
			}
		}

		void tsmiAddToGroup_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			string text = e.ClickedItem.Text;
			GroupItemInfo groupItemInfo;
			if (!ShellMethods.IsIDLNullOrEmpty(this.tabContextMenued.CurrentIDL) && GroupManager.TryGet(text, out groupItemInfo))
			{
				groupItemInfo.Add(this.tabContextMenued.CurrentIDL, this.tabContextMenued.Locked);
				GroupManager.Save(true);
			}
		}

		void tsmiAddToLibrary_DropDownOpening(object sender, EventArgs e)
		{
			((DropDownMenuBase)this.tsmiAddToLibrary.DropDown).Alpha = Config.MenuOpacity;
			while (this.tsmiAddToLibrary.DropDown.Items.Count > 0)
			{
				this.tsmiAddToLibrary.DropDown.Items[0].Dispose();
			}
			this.tsmiAddToLibrary.DropDown.Items.AddRange(MenuUtility.CreateLibraryMenuItems().ToArray());
		}

		void tsmiAddToLibrary_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				using (Library library = new Library(qmenuItem.IDL))
				{
					library.Add(new List<byte[]>
					{
						this.tabContextMenued.CurrentIDL
					});
				}
			}
		}

		void toolStripTextBoxLabel_GotFocus(object sender, EventArgs e)
		{
			this.OnGotFocus(e);
		}

		void tstbTabAlias_NameChanged(object sender, CancelEventArgs e)
		{
			this.tabContextMenued.Comment = this.tstbTabAlias.Text;
			this.tabControl.Refresh();
		}

		void tsmiViewActions_DropDown_Opening(object sender, CancelEventArgs e)
		{
			this.tsmiViewActions.DropDown.SuspendLayout();
			bool enabled = this.tabManager.IsActiveTabAvailable && this.tabManager.ActiveTab.AssociatedView.SelectedItemCount > 0;
			this.tsmiCreateShortcut.Enabled = enabled;
			this.tsmiCopyToFolder.Enabled = enabled;
			this.tsmiMoveToFolder.Enabled = enabled;
			this.tsmiCopyToTab.Enabled = enabled;
			this.tsmiMoveToTab.Enabled = enabled;
			this.tsmiLinkToTab.Enabled = enabled;
			using (ShellItem shellItem = new ShellItem(this.tabManager.IsActiveTabAvailable ? this.tabManager.ActiveTab.CurrentIDL : null, false))
			{
				this.tsmiCreateShortcut.Enabled &= (this.tsmiCopyFrom.Enabled = (this.tsmiMoveFrom.Enabled = (this.tsmiLinkFrom.Enabled = (shellItem.Available && !shellItem.IsReadOnly && shellItem.IsFileSystem))));
			}
			if (!Config.Bool(Scts.DisableMenuShortcutKeyString))
			{
				this.tsmiInvertSel.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[46]);
				this.tsmiCreateShortcut.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[53]);
				this.tsmiCopyToFolder.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[54]);
				this.tsmiMoveToFolder.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[55]);
				this.tsmiCopyToTab.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[56]);
				this.tsmiMoveToTab.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[57]);
				this.tsmiLinkToTab.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[58]);
				this.tsmiCopyFrom.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[65]);
				this.tsmiMoveFrom.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[66]);
				this.tsmiLinkFrom.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[67]);
			}
			else
			{
				this.tsmiInvertSel.ShortcutKeyDisplayString = (this.tsmiCreateShortcut.ShortcutKeyDisplayString = (this.tsmiCopyToFolder.ShortcutKeyDisplayString = (this.tsmiMoveToFolder.ShortcutKeyDisplayString = (this.tsmiCopyToTab.ShortcutKeyDisplayString = (this.tsmiMoveToTab.ShortcutKeyDisplayString = (this.tsmiLinkToTab.ShortcutKeyDisplayString = (this.tsmiCopyFrom.ShortcutKeyDisplayString = (this.tsmiMoveFrom.ShortcutKeyDisplayString = (this.tsmiLinkFrom.ShortcutKeyDisplayString = string.Empty)))))))));
			}
			this.tsmiViewActions.DropDown.ResumeLayout();
		}

		void tsmiViewActions_DropDown_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			if (e.ClickedItem == this.tsmiSelectAll)
			{
				this.InvokeMenuCommand(ExplorerMenuCommand.SelectAll, this.TargetView);
				return;
			}
			if (e.ClickedItem == this.tsmiInvertSel)
			{
				this.InvokeMenuCommand(ExplorerMenuCommand.InvertSelection, this.TargetView);
				return;
			}
			if (e.ClickedItem == this.tsmiCreateShortcut)
			{
				this.InvokeMenuCommand(ExplorerMenuCommand.CreateShortcut, this.TargetView);
				return;
			}
			if (e.ClickedItem == this.tsmiCopyToFolder)
			{
				this.InvokeMenuCommand(ExplorerMenuCommand.CopyToFolder, this.TargetView);
				return;
			}
			if (e.ClickedItem == this.tsmiMoveToFolder)
			{
				this.InvokeMenuCommand(ExplorerMenuCommand.MoveToFolder, this.TargetView);
				return;
			}
			if (e.ClickedItem == this.tsmiCopyToTab)
			{
				this.CopyToTab(DragDropEffects.Copy, null);
				return;
			}
			if (e.ClickedItem == this.tsmiMoveToTab)
			{
				this.CopyToTab(DragDropEffects.Move, null);
				return;
			}
			if (e.ClickedItem == this.tsmiLinkToTab)
			{
				this.CopyToTab(DragDropEffects.Link, null);
				return;
			}
			if (e.ClickedItem == this.tsmiCopyFrom)
			{
				this.explorerManager.InvokeCommand(BarCommand.CopyFromFolder, this.TargetView);
				return;
			}
			if (e.ClickedItem == this.tsmiMoveFrom)
			{
				this.explorerManager.InvokeCommand(BarCommand.MoveFromFolder, this.TargetView);
				return;
			}
			if (e.ClickedItem == this.tsmiLinkFrom)
			{
				this.explorerManager.InvokeCommand(BarCommand.LinkFromFolder, this.TargetView);
				return;
			}
			if (e.ClickedItem == this.tsmiFileRenamerDialog)
			{
				this.explorerManager.InvokeCommand(BarCommand.RenameDialogAll, this.TargetView);
			}
		}

		void tstbRename_NameChanged(object sender, CancelEventArgs e)
		{
			string text = this.tstbRename.Text;
			string b = PathString.SanitizeNameString(text);
			if (text.Length > 0 && text == b && ShellMethods.Rename(this.tstbRename.IDL, text, this.hwndExplorer, null, false))
			{
				this.contextMenuTab.Close();
				return;
			}
			e.Cancel = true;
		}

		void contextMenuBar_Opening(object sender, CancelEventArgs e)
		{
			this.contextMenuBar.SuspendLayout();
			this.InitializeSyncMenu();
			this.InitializeBarMenu();
			if (Config.Bool(Scts.GroupMenuManagementItems))
			{
				if (this.tsmiGroups.DropDown.Items.Count == 0)
				{
					this.tsmiGroups.DropDown.Items.Add(MenuUtility.CreateDummyItem(false));
				}
				this.tsmiGroups.Enabled = true;
			}
			else if (GroupManager.ItemCount > 0)
			{
				if (this.tsmiGroups.DropDown.Items.Count == 0)
				{
					this.tsmiGroups.DropDown.Items.Add(MenuUtility.CreateDummyItem(false));
				}
				this.tsmiGroups.Enabled = true;
			}
			else
			{
				this.tsmiGroups.DropDown.SuspendLayout();
				while (this.tsmiGroups.DropDown.Items.Count > 0)
				{
					this.tsmiGroups.DropDown.Items[0].Dispose();
				}
				this.tsmiGroups.DropDown.ResumeLayout();
				this.tsmiGroups.Enabled = false;
			}
			if (RecentTabManager.ItemCount > 0)
			{
				if (this.tsmiRecentTab.DropDown.Items.Count == 0)
				{
					this.tsmiRecentTab.DropDown.Items.Add(MenuUtility.CreateDummyItem(false));
				}
				this.tsmiRecentTab.Enabled = true;
			}
			else
			{
				this.tsmiRecentTab.DropDown.SuspendLayout();
				while (this.tsmiRecentTab.DropDown.Items.Count > 0)
				{
					this.tsmiRecentTab.DropDown.Items[0].Dispose();
				}
				this.tsmiRecentTab.DropDown.ResumeLayout();
				this.tsmiRecentTab.Enabled = false;
			}
			if (RecentFileManager.ItemCount(false) > 0)
			{
				if (this.tsmiRecentFile.DropDown.Items.Count == 0)
				{
					this.tsmiRecentFile.DropDown.Items.Add(MenuUtility.CreateDummyItem(false));
				}
				this.tsmiRecentFile.Enabled = true;
			}
			else
			{
				this.tsmiRecentFile.DropDown.SuspendLayout();
				while (this.tsmiRecentFile.DropDown.Items.Count > 0)
				{
					this.tsmiRecentFile.DropDown.Items[0].Dispose();
				}
				this.tsmiRecentFile.DropDown.ResumeLayout();
				this.tsmiRecentFile.Enabled = false;
			}
			QTabItem lastActivatedTab = this.tabManager.LastActivatedTab;
			if (lastActivatedTab != null)
			{
				this.tsmiLastActiv.ToolTipText = lastActivatedTab.CurrentPath;
				this.tsmiLastActiv.Enabled = true;
			}
			else
			{
				this.tsmiLastActiv.ToolTipText = string.Empty;
				this.tsmiLastActiv.Enabled = false;
			}
			ToolStripItem toolStripItem = this.tsmiCloseWindow;
			bool enabled;
			if (Config.Bool(Scts.LockedTabLocksWindow))
			{
				enabled = this.tabControl.Tabs.Exists((QTabItem t) => !t.Locked);
			}
			else
			{
				enabled = true;
			}
			toolStripItem.Enabled = enabled;
			this.tsmiMergeWindows.Enabled = (InstanceManager.Count(Toolbar.TabBar) > 1);
			this.tsmiUndoClosed.Enabled = (this.tabManager.StackCount > 0 || (Config.Get(Scts.SaveRecentTabWhen) == 0 && RecentTabManager.ItemCount > 0));
			this.tsmiTabOrder.Enabled = (this.tabControl.TabCount > 1);
			this.tsmiLockToolbar.Checked = WindowUtil.IsToolbarLocked(this.explorerManager.RebarWindow);
			this.tsmiAutoHideToolbars.Checked = (this.IsBottomBar ? Config.Bool(Scts.AutoHideBottomTabBar) : ExplorerManager.AnyToolbarAutoHide);
			this.tsmiStayAboveDefView.Checked = Config.Bool(Scts.TopTabBarStayAboveDefaultView);
			this.InitializePluginMenuItemsInBarMenu();
			if (!Config.Bool(Scts.DisableMenuShortcutKeyString))
			{
				this.tsmiLastActiv.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[82]);
				this.tsmiBrowseFolder.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[18]);
				this.tsmiCloseAllButCurrent.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[9]);
				this.tsmiCloseWindow.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[12]);
				this.tsmiMergeWindows.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[78]);
				this.tsmiRstrTabPrvWnd.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[116]);
				this.tsmiUndoClosed.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[13]);
				this.tsmiKeyFinder.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[80]);
				this.tsmiOption.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[20]);
				this.tsmiSyncScroll.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[151]);
				this.tsmiSyncNavigation.ShortcutKeyDisplayString = KeyShortcuts.ToMenuString(Config.ShortcutKeys[152]);
			}
			else
			{
				this.tsmiLastActiv.ShortcutKeyDisplayString = (this.tsmiBrowseFolder.ShortcutKeyDisplayString = (this.tsmiCloseAllButCurrent.ShortcutKeyDisplayString = (this.tsmiCloseWindow.ShortcutKeyDisplayString = (this.tsmiMergeWindows.ShortcutKeyDisplayString = (this.tsmiRstrTabPrvWnd.ShortcutKeyDisplayString = (this.tsmiUndoClosed.ShortcutKeyDisplayString = (this.tsmiKeyFinder.ShortcutKeyDisplayString = (this.tsmiOption.ShortcutKeyDisplayString = (this.tsmiSyncScroll.ShortcutKeyDisplayString = (this.tsmiSyncNavigation.ShortcutKeyDisplayString = string.Empty))))))))));
			}
			this.contextMenuBar.ResumeLayout(false);
			this.contextMenuBar.PerformLayout();
		}

		void contextMenuBar_Closed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			MenuUtility.ExitMenuMode();
		}

		void contextMenuBar_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			PopupMenuCommand popupMenuCommand = PopupMenuCommand.UserCancelOrError;
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				popupMenuCommand = qmenuItem.PopupMenuCommand;
			}
			if (e.ClickedItem == this.tsmiOption)
			{
				this.explorerManager.OpenOptionDialog(OptionDialogTab.NotSpecified);
			}
			else if (e.ClickedItem == this.tsmiFolderOptions)
			{
				this.explorerManager.InvokeMenuCommand(ExplorerMenuCommand.FolderOptions);
			}
			else if (e.ClickedItem == this.tsmiCloseAllButCurrent)
			{
				this.CloseAllButCurrentTab();
			}
			else if (e.ClickedItem == this.tsmiBrowseFolder)
			{
				this.BrowseFolder(null);
			}
			else if (e.ClickedItem == this.tsmiCloseWindow)
			{
				WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.Normal);
			}
			else if (e.ClickedItem == this.tsmiLastActiv)
			{
				this.ActivateLast();
			}
			else if (e.ClickedItem == this.tsmiLockToolbar)
			{
				WindowUtil.LockToolbar(!this.tsmiLockToolbar.Checked, this.hwndExplorer, this.explorerManager.RebarWindow);
			}
			else if (e.ClickedItem == this.tsmiAutoHideToolbars)
			{
				if (this.IsBottomBar)
				{
					this.explorerManager.ToggleBottomAutoHideMode();
				}
				else
				{
					this.explorerManager.ToggleAutoHideMode();
				}
			}
			else if (e.ClickedItem == this.tsmiMergeWindows)
			{
				this.explorerManager.MergeAll();
			}
			else if (e.ClickedItem == this.tsmiRstrTabPrvWnd)
			{
				this.tabManager.RestoreTabs();
			}
			else if (e.ClickedItem == this.tsmiUndoClosed)
			{
				this.ReopenLastClosedTabSet();
			}
			else if (e.ClickedItem == this.tsmiKeyFinder)
			{
				KeyboardShortcutFinder.ShowFinder();
			}
			else
			{
				if (e.ClickedItem == this.tsmiHelp)
				{
					try
					{
						Process.Start(Resources_String.SiteURL + "Help");
						goto IL_1F9;
					}
					catch
					{
						goto IL_1F9;
					}
				}
				if (e.ClickedItem == this.tsmiStayAboveDefView)
				{
					Config.Set(Scts.TopTabBarStayAboveDefaultView, !Config.Bool(Scts.TopTabBarStayAboveDefaultView));
					Config.Sync();
					((QTTabBarClass)this).StayAboveDefaultView();
				}
			}
			IL_1F9:
			if (popupMenuCommand == PopupMenuCommand.ExtendedRename)
			{
				this.explorerManager.InvokeCommand(BarCommand.RenameDialogAll, this.TargetView);
			}
		}

		protected virtual void InitializePluginMenuItemsInBarMenu()
		{
		}

		void ddmrGroup_ReorderFinished(object sender, ToolStripItemClickedEventArgs e)
		{
			GroupManager.OnReorderFinished(this.tsmiGroups.DropDownItems);
		}

		void ddmrGroup_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null && qmenuItem.Genre == MenuGenre.Group)
			{
				CommandInfo commandInfo = GroupManager.OnMenuItemClicked(qmenuItem.GroupItemInfo.Name, MouseButtons.Left, this.TargetView, TargetView.Default);
				if (commandInfo.Options != BarCommandOptions.DoNothing)
				{
					this.explorerManager.InvokeCommand(commandInfo);
				}
				if (Config.Bool(Scts.GroupExpandSubItems))
				{
					this.contextMenuBar.Close(ToolStripDropDownCloseReason.ItemClicked);
				}
			}
		}

		void ddmrGroup_ItemMiddleClicked(object sender, ItemRightClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				CommandInfo commandInfo = GroupManager.OnMenuItemClicked(qmenuItem.GroupItemInfo.Name, MouseButtons.Middle, this.TargetView, TargetView.Default);
				if (commandInfo.Options != BarCommandOptions.DoNothing)
				{
					this.explorerManager.InvokeCommand(commandInfo);
				}
			}
		}

		void ddmrGroup_Opening(object sender, CancelEventArgs e)
		{
			((DropDownMenuBase)sender).Alpha = Config.MenuOpacity;
			if (GroupManager.IsDirtyFor(this.tsmiGroups))
			{
				MenuUtility.CreateGroupItems(this.tsmiGroups, new EventHandler(this.groupManagementItems_Click), new ToolStripItemClickedEventHandler(this.groupSubItems_Click), new EventHandler<ItemRightClickedEventArgs>(this.dropDowns_ItemRightClicked), new EventPack(new Func<SubDirTip>(this.explorerManager.View.CreateSubFolderTip), this.BarTipSource)
				{
					TargetView = this.TargetView
				});
				return;
			}
			this.explorerManager.View.UpdateSubfolderTipEventInfo(this.BarTipSource, this.TargetView);
		}

		void groupManagementItems_Click(object sender, EventArgs e)
		{
			ToolStripItem toolStripItem = sender as ToolStripItem;
			if (toolStripItem != null && toolStripItem.Tag != null)
			{
				switch ((int)toolStripItem.Tag)
				{
				case 0:
					if (this.tabManager.IsActiveTabAvailable)
					{
						NewGroupOrLibraryForm.Create(this.tabManager.ActiveTab.Text, this.tabManager.ActiveTab, null);
						return;
					}
					break;
				case 1:
					if (this.tabManager.IsActiveTabAvailable)
					{
						NewGroupOrLibraryForm.Create(this.tabManager.ActiveTab.Text, this.tabManager.ActiveTab, this.tabControl.Tabs);
						return;
					}
					break;
				case 2:
					this.explorerManager.OpenOptionDialog(OptionDialogTab.Group);
					return;
				case 3:
					NewGroupOrLibraryForm.CreateNew(this.hwndExplorer);
					break;
				default:
					return;
				}
			}
		}

		void groupSubItems_Click(object sender, ToolStripItemClickedEventArgs e)
		{
			if (Config.Bool(Scts.GroupFolderMenuForSubItems))
			{
				this.contextMenuBar.Close(ToolStripDropDownCloseReason.ItemClicked);
			}
			this.InvokeCommand(new CommandInfo(BarCommand.NewTab, ((QMenuItem)e.ClickedItem).IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
		}

		void dropDowns_ItemRightClicked(object sender, ItemRightClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				DropDownMenuEx dropDown = (DropDownMenuEx)sender;
				using (ShellItem shellItem = (qmenuItem.Genre == MenuGenre.RecentlyClosedTab || qmenuItem.Genre == MenuGenre.GroupSubItem) ? new ShellItem(qmenuItem.IDL, this.hwndExplorer, ResolveOption.UI, Config.ResolverLongTimeout, false) : new ShellItem(qmenuItem.Path, this.hwndExplorer, ResolveOption.UI, Config.ResolverLongTimeout))
				{
					PopupMenuCommand[] commands;
					if (shellItem.Available)
					{
						commands = MenuUtility.MakePopupMenuCommandForMenuItem(qmenuItem, false);
					}
					else
					{
						commands = new PopupMenuCommand[]
						{
							PopupMenuCommand.RemoveThis
						};
					}
					if (shellItem.ModalDialogShownWhileResolve)
					{
						dropDown.SetActiveFromRoot();
					}
					PopupMenuCommand popupMenuCommand = ShellMethods.PopUpContextMenu(shellItem, e.MakeRightClickedLocation(), ref e.MessageHandlerObject.ContextMenu2, e.MessageHandlerObject.Hwnd, commands, delegate()
					{
						dropDown.ForceClose();
					});
					if (popupMenuCommand <= PopupMenuCommand.OpenInNewTab3rd)
					{
						switch (popupMenuCommand)
						{
						case PopupMenuCommand.OpenInPlace:
							dropDown.ForceClose();
							this.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None));
							e.PostProcess = RightClickedPostProcess.CloseAll;
							break;
						case PopupMenuCommand.OpenNewWindow:
						case PopupMenuCommand.ReplaceWithGroup:
							break;
						case PopupMenuCommand.OpenParent:
							using (ShellItem parent = shellItem.Parent)
							{
								if (parent.Available)
								{
									dropDown.ForceClose();
									this.tabManager.OpenNewTab(parent, false, false, -1, null);
								}
							}
							e.PostProcess = RightClickedPostProcess.CloseAll;
							break;
						case PopupMenuCommand.RemoveThis:
							if (qmenuItem.Genre == MenuGenre.RecentlyClosedTab)
							{
								RecentTabManager.Remove(new LogData[]
								{
									new LogData(qmenuItem.IDL, qmenuItem.Path)
								});
								qmenuItem.Dispose();
								InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.EnableRecentTabButton, IntPtr.Zero, 0);
							}
							else if (qmenuItem.Genre == MenuGenre.RecentFile)
							{
								RecentFileManager.Remove(new string[][]
								{
									qmenuItem.MenuItemArguments.arrRecentFileData
								});
								qmenuItem.Dispose();
							}
							else if (qmenuItem.Genre == MenuGenre.GroupSubItem)
							{
								if (qmenuItem.GroupItemInfo.Items.Count == 1)
								{
									DropDownMenuEx dropDownMenuEx = dropDown.OwnerItem.Owner as DropDownMenuEx;
									if (dropDownMenuEx != null)
									{
										QMenuItem qmenuItem2 = dropDown.OwnerItem as QMenuItem;
										if (qmenuItem2 != null)
										{
											dropDownMenuEx.TryRemoveItem(qmenuItem2, string.Format(StringResources.Dialogs.Group[3], qmenuItem.GroupItemInfo.Name), StringResources.Dialogs.Group[4], Scts.NoDialogForRemoveGroupItem, new Action<QMenuItem>(MenuUtility.RemoveGroupItem), true);
											dropDownMenuEx.ForceClose();
										}
									}
								}
								else
								{
									dropDown.TryRemoveItem(qmenuItem, string.Format(StringResources.Dialogs.Group[5], qmenuItem.Text), StringResources.Dialogs.Group[6], Scts.NoDialogForRemoveGroupSubItem, new Action<QMenuItem>(MenuUtility.RemoveGroupSubItem), true);
								}
							}
							if (dropDown.Items.Count == 0)
							{
								e.PostProcess = RightClickedPostProcess.Close;
							}
							break;
						default:
							if (popupMenuCommand != PopupMenuCommand.OpenInNewTab2nd)
							{
								if (popupMenuCommand == PopupMenuCommand.OpenInNewTab3rd)
								{
									dropDown.ForceClose();
									this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
									{
										TargetView = TargetView.Third
									});
									e.PostProcess = RightClickedPostProcess.CloseAll;
								}
							}
							else
							{
								dropDown.ForceClose();
								this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.NewTab, shellItem.IDL, (BarCommandOptions)0, 0, CommandReturnType.None)
								{
									TargetView = TargetView.Second
								});
								e.PostProcess = RightClickedPostProcess.CloseAll;
							}
							break;
						}
					}
					else if (popupMenuCommand != PopupMenuCommand.UserCancel)
					{
						if (popupMenuCommand != PopupMenuCommand.ShellContextMenuInvoked)
						{
							if (popupMenuCommand != PopupMenuCommand.Error)
							{
							}
						}
						else
						{
							e.PostProcess = RightClickedPostProcess.CloseAll;
						}
					}
				}
			}
		}

		void ddmrRecentTab_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			using (ShellItem shellItem = new ShellItem(((QMenuItem)e.ClickedItem).IDL, true))
			{
				if (Control.ModifierKeys != Keys.Control)
				{
					this.tabManager.OpenNewTab(shellItem, false, false, -1, null);
				}
				else
				{
					this.tabManager.OpenWindow(shellItem);
				}
			}
		}

		void ddmrRecentTab_Opening(object sender, CancelEventArgs e)
		{
			((DropDownMenuBase)sender).Alpha = Config.MenuOpacity;
			MenuUtility.CreateRecentTabItems(this.tsmiRecentTab);
		}

		void ddmrRecentFile_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qmenuItem != null)
			{
				AppLauncher.Execute(qmenuItem.MenuItemArguments, this.hwndExplorer);
			}
		}

		void ddmrRecentFile_Opening(object sender, CancelEventArgs e)
		{
			((DropDownMenuBase)sender).Alpha = Config.MenuOpacity;
			if (RecentFileManager.IsDirtyFor(this.tsmiRecentFile))
			{
				while (this.tsmiRecentFile.DropDownItems.Count > 0)
				{
					this.tsmiRecentFile.DropDownItems[0].Dispose();
				}
				List<ToolStripItem> list = MenuUtility.CreateRecentFilesItems();
				if (list.Count > 0)
				{
					this.tsmiRecentFile.DropDown.SuspendLayout();
					this.tsmiRecentFile.DropDownItems.AddRange(list.ToArray());
					this.tsmiRecentFile.DropDown.ResumeLayout();
				}
			}
		}

		void tsmiToolBars_DropDownOpening(object sender, EventArgs e)
		{
			this.explorerManager.OnToolbarMenuOpening(this.tsmiToolbars.DropDownItems);
		}

		void tsmiToolBars_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			this.explorerManager.OnToolbarMenuItemClicked(e.ClickedItem);
		}

		void menuitemTabOrder_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			if (e.ClickedItem == this.tsmi_Order_Name)
			{
				this.tabManager.Reorder(0, false);
				return;
			}
			if (e.ClickedItem == this.tsmi_Order_Drve)
			{
				this.tabManager.Reorder(1, false);
				return;
			}
			if (e.ClickedItem == this.tsmi_Order_Actv)
			{
				this.tabManager.Reorder(2, false);
				return;
			}
			if (e.ClickedItem == this.tsmi_Order_Reverse)
			{
				this.tabManager.Reorder(3, false);
				return;
			}
			if (e.ClickedItem == this.tsmi_Order_Device)
			{
				this.tabManager.Reorder(4, false);
			}
		}

		void tsmiSync_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			if (e.ClickedItem != this.tsmiSyncScroll)
			{
				if (e.ClickedItem == this.tsmiSyncNavigation)
				{
					if (this.tsmiSyncNavigation.Checked)
					{
						this.explorerManager.ViewSyncManager.SynchronizationLevel &= ~ViewSynchronizationLevel.Navigation;
						return;
					}
					this.explorerManager.ViewSyncManager.SynchronizationLevel |= ViewSynchronizationLevel.Navigation;
				}
				return;
			}
			if (this.tsmiSyncScroll.Checked)
			{
				this.explorerManager.ViewSyncManager.SynchronizationLevel &= ~ViewSynchronizationLevel.Scroll;
				return;
			}
			this.explorerManager.ViewSyncManager.SynchronizationLevel |= ViewSynchronizationLevel.Scroll;
		}

		protected void travelLogDropDownItem_DropDownOpening(object sender, EventArgs e)
		{
			ToolStripDropDownItem toolStripDropDownItem = (ToolStripDropDownItem)sender;
			bool flag = sender == this.buttonNavHistoryMenu;
			QTabItem qtabItem = flag ? this.tabManager.ActiveTab : this.tabContextMenued;
			toolStripDropDownItem.DropDown.SuspendLayout();
			((DropDownMenuBase)toolStripDropDownItem.DropDown).Alpha = Config.MenuOpacity;
			while (toolStripDropDownItem.DropDownItems.Count > 0)
			{
				toolStripDropDownItem.DropDownItems[0].Dispose();
			}
			if (qtabItem.NavigationLog.Count > 1)
			{
				ToolStripItemCollection dropDownItems = toolStripDropDownItem.DropDownItems;
				ToolStripItem[] toolStripItems = this.CreateNavBtnMenuItems(flag).ToArray();
				dropDownItems.AddRange(toolStripItems);
				toolStripDropDownItem.DropDownItems.AddRange(this.CreateBranchMenu(flag, this.components).ToArray());
			}
			else
			{
				toolStripDropDownItem.DropDownItems.Add(new ToolStripMenuItem("none")
				{
					Enabled = false
				});
			}
			toolStripDropDownItem.DropDown.ResumeLayout();
		}

		internal void travelLogDropDown_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{
			ToolStripDropDownItem toolStripDropDownItem = (ToolStripDropDownItem)((ToolStripDropDown)sender).OwnerItem;
			QTabItem qtabItem = (toolStripDropDownItem == null || toolStripDropDownItem == this.buttonNavHistoryMenu || toolStripDropDownItem is ToolStripSplitDropDownButtonSB) ? this.tabManager.ActiveTab : this.tabContextMenued;
			QMenuItem qmenuItem = e.ClickedItem as QMenuItem;
			if (qtabItem == null || qmenuItem == null || qmenuItem.Genre != MenuGenre.Navigation)
			{
				return;
			}
			Keys modifierKeys = Control.ModifierKeys;
			if (modifierKeys != Keys.Shift)
			{
				if (modifierKeys != Keys.Control)
				{
					qtabItem.Travel(qmenuItem.MenuItemArguments.IsBack, qmenuItem.MenuItemArguments.Index, false);
					return;
				}
				using (ShellItem shellItem = new ShellItem(qmenuItem.IDL, false))
				{
					this.tabManager.OpenWindow(shellItem);
					return;
				}
			}
			QTabItem qtabItem2 = this.tabManager.Clone(qtabItem, null, false, -1);
			if (qtabItem2 != null)
			{
				qtabItem2.Travel(qmenuItem.MenuItemArguments.IsBack, qmenuItem.MenuItemArguments.Index, false);
				return;
			}
		}

		internal void CreateGroup(QTabItem contextMenuedTab)
		{
			using (NewGroupOrLibraryForm newGroupOrLibraryForm = NewGroupOrLibraryForm.CreateNewGroupForm(contextMenuedTab, this.tabControl.Tabs))
			{
				if (this.explorerManager.IsTopMost)
				{
					newGroupOrLibraryForm.TopMost = true;
				}
				if (DialogResult.OK == newGroupOrLibraryForm.ShowDialog())
				{
					InstanceManager.SyncCommandBarThreads(CommandBarSyncStaticCommand.EnableGroupButton, IntPtr.Zero, 0);
				}
			}
		}

		internal abstract bool InvokeCommand(CommandInfo info);

		internal bool InvokeCommand(BarCommand barCommand)
		{
			return this.InvokeCommand(new CommandInfo(barCommand));
		}

		internal bool InvokeCommandBase(CommandInfo info, out bool retVal)
		{
			retVal = false;
			bool fScripting = false;
			if (this.tabManager.IsActiveTabAvailable && !(this.tabManager.ActiveTab is QTabItemWithView) && this.tabManager.ActiveTab.AssociatedView.Navigating)
			{
				if (!info.Scripting)
				{
					return true;
				}
				fScripting = true;
			}
			BarCommand command = info.Command;
			if (command <= BarCommand.ShowMenuForTab)
			{
				if (command <= BarCommand.MergeAllWindows)
				{
					switch (command)
					{
					case BarCommand.NewTabs:
						if (info.IDLs != null && info.IDLs.Count > 0)
						{
							bool flag = (!info.Options.HasFlag(BarCommandOptions.IgnoreModKeys) && Control.ModifierKeys.HasFlag(Keys.Control)) || info.Options.HasFlag(BarCommandOptions.Window) || (Config.Bool(Scts.ActivateNewTab) && this.CanNotActivateAnotherTab);
							bool fForceNew = info.Options.HasFlag(BarCommandOptions.New);
							this.fStartUpSelectionPending = info.Options.HasFlag(BarCommandOptions.StartUpSelection);
							if (flag)
							{
								ExplorerOpener.Perform(info.IDLs.ToItemIDList(), info.TargetView, null, 0, false, false);
								return true;
							}
							this.ThrowIfBusy(fScripting);
							bool flag2 = !info.Options.HasFlag(BarCommandOptions.NoActivate);
							info.ReturnInt32 = -1;
							foreach (byte[] idl in info.IDLs)
							{
								using (ShellItem shellItem = new ShellItem(idl, false))
								{
									if (shellItem.Available)
									{
										int returnInt = this.tabManager.OpenNewTab(shellItem, !flag2, fForceNew, -1, null);
										if (info.ReturnInt32 == -1)
										{
											info.ReturnInt32 = returnInt;
										}
										flag2 = false;
									}
								}
							}
							if (info.ReturnInt32 != -1)
							{
								retVal = true;
							}
							return true;
						}
						break;
					case BarCommand.OpenInPlace:
					case BarCommand.NavigateTabTo:
					case BarCommand.BrowseFolder:
					case BarCommand.CloseTabByID:
					case BarCommand.CloseTab:
					case BarCommand.CloseAllButOne:
					case BarCommand.CloseAllButOneByID:
					case BarCommand.OpenSearchFolder:
					case BarCommand.Group:
					case BarCommand.ReplaceByGroup:
					case BarCommand.CreateNewLibraryFromPath:
					case BarCommand.CreateNewApplicationLauncher:
					case BarCommand.GetApplicationLauncher:
					case BarCommand.DeleteApplicationLauncher:
					case BarCommand.LaunchApplication:
					case BarCommand.LaunchApplicationByMia:
					case BarCommand.LaunchApplicationByIDL:
					case BarCommand.DeleteSelectedFiles:
						break;
					case BarCommand.ActivateTabByID:
					{
						this.ThrowIfBusy(fScripting);
						QTabItem tabFromID = this.tabControl.GetTabFromID(info.Int);
						if (tabFromID != null)
						{
							int num = this.tabControl.Tabs.IndexOf(tabFromID);
							if (num != -1)
							{
								this.tabControl.SelectedIndex = num;
								info.ReturnInt32 = tabFromID.ID;
							}
						}
						retVal = true;
						return true;
					}
					case BarCommand.ActivateTab:
						this.ThrowIfBusy(fScripting);
						if (this.ActivateTab(info.Int))
						{
							info.ReturnInt32 = this.tabControl.SelectedTab.ID;
						}
						else
						{
							info.ReturnInt32 = -1;
						}
						retVal = true;
						return true;
					case BarCommand.ActivateRecentTab:
						this.ThrowIfBusy(fScripting);
						this.ActivateLast();
						info.ReturnInt32 = this.tabControl.SelectedTab.ID;
						retVal = true;
						return true;
					case BarCommand.SwapTab:
						this.tabManager.SwapCurrentWithNext(info.Int == 65537);
						retVal = true;
						return true;
					case BarCommand.DuplicateTabByID:
					{
						this.ThrowIfBusy(fScripting);
						QTabItem tabFromIDOrDefault = this.tabControl.GetTabFromIDOrDefault(info.Int);
						if (tabFromIDOrDefault != null)
						{
							QTabItem qtabItem = this.tabManager.Clone(tabFromIDOrDefault, info.IDL, !info.Bool && (info.Options.HasFlag(BarCommandOptions.Activate) || (Config.Bool(Scts.ActivateNewTab) ^ (!info.Options.HasFlag(BarCommandOptions.IgnoreModKeys) && Control.ModifierKeys.HasFlag(Keys.Shift)))), -1);
							if (qtabItem != null)
							{
								info.ReturnInt32 = qtabItem.ID;
							}
						}
						retVal = true;
						return true;
					}
					case BarCommand.CloneTab:
					{
						this.ThrowIfBusy(fScripting);
						QTabItem tab = this.tabManager.ActiveTab;
						if (this.tabControl.IsValidIndex(info.Int))
						{
							tab = this.tabControl.Tabs[info.Int];
						}
						bool fSelect = info.Options.HasFlag(BarCommandOptions.Activate) || (Config.Bool(Scts.ActivateNewTab) ^ (!info.Options.HasFlag(BarCommandOptions.IgnoreModKeys) && Control.ModifierKeys.HasFlag(Keys.Shift)));
						this.tabManager.Clone(tab, info.IDL, fSelect, -1);
						retVal = true;
						return true;
					}
					case BarCommand.ToggleLockTabByID:
					{
						QTabItem tabFromIDOrDefault2 = this.tabControl.GetTabFromIDOrDefault(info.Int);
						if (tabFromIDOrDefault2 != null)
						{
							tabFromIDOrDefault2.Locked = !tabFromIDOrDefault2.Locked;
							info.ReturnBoolean = tabFromIDOrDefault2.Locked;
							info.ReturnInt32 = 0;
						}
						else
						{
							info.ReturnInt32 = -1;
						}
						retVal = true;
						return true;
					}
					case BarCommand.ToggleLockTab:
					{
						QTabItem qtabItem2 = this.tabManager.ActiveTab;
						if (this.tabControl.IsValidIndex(info.Int))
						{
							qtabItem2 = this.tabControl.Tabs[info.Int];
						}
						if (qtabItem2 != null)
						{
							qtabItem2.Locked = !qtabItem2.Locked;
						}
						retVal = true;
						return true;
					}
					case BarCommand.LockTabByID:
					{
						QTabItem tabFromIDOrDefault3 = this.tabControl.GetTabFromIDOrDefault(info.Int);
						if (tabFromIDOrDefault3 != null)
						{
							tabFromIDOrDefault3.Locked = !info.Bool;
						}
						retVal = true;
						return true;
					}
					case BarCommand.IsTabLocked:
					{
						QTabItem tabFromIDOrDefault4 = this.tabControl.GetTabFromIDOrDefault(info.Int);
						if (tabFromIDOrDefault4 != null)
						{
							info.ReturnBoolean = tabFromIDOrDefault4.Locked;
							info.ReturnInt32 = 0;
						}
						else
						{
							info.ReturnInt32 = -1;
						}
						retVal = true;
						return true;
					}
					case BarCommand.CloseWindow:
						WindowUtil.CloseExplorer(this.hwndExplorer, WMCLOSEARG.Normal);
						retVal = true;
						return true;
					case BarCommand.UndoClose:
						this.ThrowIfBusy(fScripting);
						info.ReturnInt32 = this.ReopenLastClosedTabSet();
						retVal = true;
						return true;
					case BarCommand.RestoreTabs:
						this.ThrowIfBusy(fScripting);
						info.ReturnInt32 = this.tabManager.RestoreTabs();
						if (-1 != info.ReturnInt32 && info.Int == 0 && Config.Bool(Scts.MoveCaptorWindow))
						{
							WindowUtil.MoveWindow(this.explorerManager.Handle, Control.MousePosition);
						}
						retVal = true;
						return true;
					case BarCommand.ReorderTabs:
					{
						bool fDescending = info.Int < 0;
						int order = Math.Abs(info.Int);
						switch (order)
						{
						case 0:
							order = 3;
							break;
						case 1:
							order = 0;
							break;
						case 2:
							order = 1;
							break;
						case 3:
							order = 2;
							break;
						case 4:
							order = 4;
							break;
						}
						this.tabManager.Reorder(order, fDescending);
						retVal = true;
						return true;
					}
					case BarCommand.GoUpOneLevel:
						this.ThrowIfBusy(fScripting);
						this.GoUpOneLevel();
						retVal = true;
						return true;
					case BarCommand.CreateNewGroup:
						if (info.Int == 65540)
						{
							if (this.tabManager.IsActiveTabAvailable)
							{
								NewGroupOrLibraryForm.Create(this.tabManager.ActiveTab.Text, this.tabManager.ActiveTab, null);
							}
						}
						else if (info.Int == 65541)
						{
							if (this.tabManager.IsActiveTabAvailable)
							{
								NewGroupOrLibraryForm.Create(this.tabManager.ActiveTab.Text, this.tabManager.ActiveTab, this.tabControl.Tabs);
							}
						}
						else
						{
							info.ReturnString = NewGroupOrLibraryForm.CreateNew(this.hwndExplorer);
						}
						retVal = true;
						return true;
					case BarCommand.CreateNewGroupFromTab:
					{
						QTabItem tabFromIDOrDefault5 = this.tabControl.GetTabFromIDOrDefault(info.Int);
						if (tabFromIDOrDefault5 != null)
						{
							if (info.Bool)
							{
								info.ReturnString = NewGroupOrLibraryForm.Create(info.Str ?? tabFromIDOrDefault5.Text, tabFromIDOrDefault5, this.tabControl.Tabs);
							}
							else
							{
								info.ReturnString = NewGroupOrLibraryForm.Create(info.Str ?? tabFromIDOrDefault5.Text, tabFromIDOrDefault5, null);
							}
						}
						retVal = true;
						return true;
					}
					case BarCommand.CreateNewGroupFromPath:
						if (info.Strs == null || info.Strs.Length == 0)
						{
							CommandInfo commandInfo = new CommandInfo(BarCommand.CreateNewGroup);
							this.explorerManager.InvokeCommand(commandInfo);
							info.ReturnString = commandInfo.ReturnString;
						}
						else
						{
							string text = PathString.LimitLength(info.Str, 128);
							List<byte[]> list = new List<byte[]>();
							string[] strs = info.Strs;
							for (int i = 0; i < strs.Length; i++)
							{
								using (ShellItem shellItem2 = new ShellItem(strs[i]))
								{
									if (shellItem2.Available)
									{
										list.Add(shellItem2.IDL);
										if (string.IsNullOrEmpty(text))
										{
											text = shellItem2.DisplayName;
										}
									}
								}
							}
							info.ReturnString = NewGroupOrLibraryForm.Create(text, list);
						}
						retVal = true;
						return true;
					case BarCommand.CreateNewLibraryFromTab:
					{
						QTabItem tabFromIDOrDefault6 = this.tabControl.GetTabFromIDOrDefault(info.Int);
						if (tabFromIDOrDefault6 != null)
						{
							using (ShellItem shellItem3 = new ShellItem(tabFromIDOrDefault6.CurrentIDL, false))
							{
								if (!shellItem3.IsFileSystem)
								{
									SystemSounds.Beep.Play2();
									retVal = false;
									return true;
								}
							}
							if (string.IsNullOrWhiteSpace(info.Str))
							{
								this.CreateNewLibrary(tabFromIDOrDefault6);
								goto IL_DCE;
							}
							string text2 = PathString.SanitizeNameString(PathString.LimitLength(info.Str, 255));
							if (text2.Length > 0)
							{
								List<byte[]> list2 = new List<byte[]>();
								if (info.Bool)
								{
									using (IEnumerator<QTabItem> enumerator2 = this.tabControl.Tabs.GetEnumerator())
									{
										while (enumerator2.MoveNext())
										{
											QTabItem qtabItem3 = enumerator2.Current;
											using (ShellItem shellItem4 = new ShellItem(qtabItem3.CurrentIDL, false))
											{
												if (shellItem4.IsFileSystem)
												{
													list2.Add(qtabItem3.CurrentIDL);
												}
											}
										}
										goto IL_D9B;
									}
								}
								list2.Add(tabFromIDOrDefault6.CurrentIDL);
								IL_D9B:
								using (Library library = new Library(text2, FileMode.CreateNew))
								{
									library.Add(list2);
									info.ReturnString = library.Name;
								}
							}
						}
						IL_DCE:
						retVal = true;
						return true;
					}
					case BarCommand.DeleteCurrentTab:
						this.ThrowIfBusy(fScripting);
						if (this.tabManager.IsActiveTabAvailable)
						{
							this.DeleteTab(this.tabManager.ActiveTab, info.Options.HasFlag(BarCommandOptions.Nuke));
						}
						retVal = true;
						return true;
					case BarCommand.DeleteTab:
					{
						this.ThrowIfBusy(fScripting);
						QTabItem tabFromIDOrDefault7 = this.tabControl.GetTabFromIDOrDefault(info.Int);
						if (tabFromIDOrDefault7 != null)
						{
							this.DeleteTab(tabFromIDOrDefault7, info.Bool || info.Options.HasFlag(BarCommandOptions.Nuke));
						}
						retVal = true;
						return true;
					}
					case BarCommand.ClipboardTab:
					{
						QTabItem tabFromIDOrDefault8 = this.tabControl.GetTabFromIDOrDefault(info.Int);
						if (tabFromIDOrDefault8 != null)
						{
							this.ClipboardTab(tabFromIDOrDefault8, info.Bool || info.Options.HasFlag(BarCommandOptions.Cut));
						}
						retVal = true;
						return true;
					}
					default:
						if (command == BarCommand.MergeAllWindows)
						{
							this.explorerManager.MergeAll();
							retVal = true;
							return true;
						}
						break;
					}
				}
				else
				{
					if (command == BarCommand.ViewFilter)
					{
						this.Filter(info.Str);
						retVal = true;
						return true;
					}
					if (command - BarCommand.ClipboardAllTabPaths <= 1)
					{
						ShellMethods.SetStringClipboard(this.tabControl.Tabs.Select(delegate(QTabItem t)
						{
							if (info.Command != BarCommand.ClipboardAllTabPaths)
							{
								return PathString.GetUniversalName(t.CurrentPath);
							}
							return t.CurrentPath;
						}), true);
						retVal = true;
						return true;
					}
					if (command == BarCommand.ShowMenuForTab)
					{
						QTabItem tabFromID2 = this.tabControl.GetTabFromID(info.Int);
						if (tabFromID2 != null)
						{
							this.ShowTabMenu(this.tabControl.Tabs.IndexOf(tabFromID2));
						}
						retVal = true;
						return true;
					}
				}
			}
			else if (command <= BarCommand.GetTabs)
			{
				switch (command)
				{
				case BarCommand.CopyToTab:
				case BarCommand.MoveToTab:
				case BarCommand.CreateLinkInTab:
				{
					ValueSelector valueSelector = new ValueSelector(info.Command, new Enum[]
					{
						BarCommand.CopyToTab,
						BarCommand.MoveToTab,
						BarCommand.CreateLinkInTab
					});
					DragDropEffects[] array = new DragDropEffects[3];
					RuntimeHelpers.InitializeArray(array, fieldof(<PrivateImplementationDetails>.B6599D21CE74F24FA42D57991D6B0D0C5770322C90AF734EEB36A37F74090137).FieldHandle);
					DragDropEffects effect = valueSelector.Select<DragDropEffects>(array);
					if (info.Int == 65537)
					{
						this.CopyToNextTab(false, effect);
					}
					else if (info.Int == 65536)
					{
						this.CopyToNextTab(true, effect);
					}
					else if (info.Int == -1)
					{
						this.CopyToTab(effect, null);
					}
					else
					{
						QTabItem tabFromID3 = this.tabControl.GetTabFromID(info.Int);
						if (tabFromID3 != null)
						{
							this.CopyToTab(effect, tabFromID3);
						}
					}
					retVal = true;
					return true;
				}
				case BarCommand.CopyFromFolder:
				case BarCommand.MoveFromFolder:
				case BarCommand.LinkFromFolder:
				{
					FileOperationVerb fileOperationVerb = new ValueSelector(info.Command, new Enum[]
					{
						BarCommand.CopyFromFolder,
						BarCommand.MoveFromFolder,
						BarCommand.LinkFromFolder
					}).Select<FileOperationVerb>(new FileOperationVerb[]
					{
						FileOperationVerb.Copy,
						FileOperationVerb.Move,
						FileOperationVerb.Link
					});
					if (info.Int == 65537)
					{
						this.CopyFrom(Direction.Left, fileOperationVerb);
					}
					else if (info.Int == 65536)
					{
						this.CopyFrom(Direction.Right, fileOperationVerb);
					}
					else
					{
						QTabItem tabFromID4 = this.tabControl.GetTabFromID(info.Int);
						if (tabFromID4 != null)
						{
							using (ShellItem shellItem5 = new ShellItem(tabFromID4.CurrentIDL, false))
							{
								this.explorerManager.CopyFrom(fileOperationVerb, shellItem5, this.TargetView);
								goto IL_1130;
							}
						}
						this.explorerManager.CopyFrom(fileOperationVerb, null, this.TargetView);
					}
					IL_1130:
					retVal = true;
					return true;
				}
				case BarCommand.RenameTab:
				{
					this.ThrowIfBusy(fScripting);
					QTabItem tabFromIDOrDefault9 = this.tabControl.GetTabFromIDOrDefault(info.Int);
					if (tabFromIDOrDefault9 != null)
					{
						string text3 = PathString.SanitizeNameString(info.Str);
						if (string.IsNullOrEmpty(info.Str) || info.Str != text3)
						{
							ShellMethods.PromptRename(tabFromIDOrDefault9.CurrentIDL, this.hwndExplorer, StringResources.Dialogs._Dialog[2]);
						}
						else
						{
							ShellMethods.Rename(tabFromIDOrDefault9.CurrentIDL, text3, this.hwndExplorer, null, false);
						}
					}
					retVal = true;
					return true;
				}
				case BarCommand.CreateNewFolder:
				case BarCommand.CreateNewTxtFile:
				case BarCommand.RenameItem:
				case BarCommand.RenameDialogSelection:
				case BarCommand.RenameDialogAll:
					break;
				case BarCommand.ShowProperties:
				{
					QTabItem tabFromIDOrDefault10 = this.tabControl.GetTabFromIDOrDefault(info.Int);
					if (tabFromIDOrDefault10 != null)
					{
						if (!ShellMethods.IsIDLNullOrEmpty(tabFromIDOrDefault10.CurrentIDL))
						{
							ShellMethods.ShowProperties(tabFromIDOrDefault10.CurrentIDL, this.hwndExplorer);
						}
					}
					else if (!ShellMethods.IsIDLNullOrEmpty(info.IDL))
					{
						ShellMethods.ShowProperties(info.IDL, this.hwndExplorer);
					}
					else if (!string.IsNullOrEmpty(info.Str))
					{
						using (ShellItem shellItem6 = new ShellItem(info.Str))
						{
							if (shellItem6.Available)
							{
								ShellMethods.ShowProperties(shellItem6.IDL, this.hwndExplorer);
							}
						}
					}
					retVal = true;
					return true;
				}
				case BarCommand.CopyFolderSkelton:
					if (info.ShellItems != null && this.tabManager.IsActiveTabAvailable)
					{
						IEnumerable<ShellItem> enumerable = from si in info.ShellItems
						where si.Available && si.IsFolder && si.IsFileSystem
						select si;
						List<IntPtr> lstSourceRelativePidls = (from si in enumerable
						select si.LastPIDL).ToList<IntPtr>();
						using (ShellItem shellItem7 = this.tabManager.ActiveTab.AssociatedView.ShellItem)
						{
							using (ChooseTabDialog chooseTabDialog = new ChooseTabDialog())
							{
								chooseTabDialog.SelectedItemChanged += this.copyToTabDialog_SelectedItemChanged;
								if (DialogResult.OK == chooseTabDialog.ShowDialog(new Win32Window(this.hwndExplorer), shellItem7, lstSourceRelativePidls, this.explorerManager.AllTabs(this.TargetView), null, StringResources.Dialogs.CopyMove[12]))
								{
									foreach (IntPtr pidl in ShellMethods.EliminateDuplicateIDLs(chooseTabDialog.SelectedIDLs))
									{
										using (ShellItem shellItem8 = new ShellItem(pidl, true))
										{
											if (shellItem8.HasPath)
											{
												foreach (ShellItem shellItem9 in enumerable)
												{
													FileOperationHelper.CopyFolderSkelton(shellItem9.Path, shellItem8.Path, new Win32Window(this.hwndExplorer), true);
												}
											}
										}
									}
								}
								this.explorerManager.Toolbars.TabBars.ForEach(delegate(TabBarBase tb)
								{
									tb.tabControl.SetPseudoHotIndex(-1);
								});
							}
						}
					}
					retVal = true;
					return true;
				default:
					if (command == BarCommand.GetTabs)
					{
						info.ReturnInt32Array = (from t in this.tabControl.Tabs
						select t.ID).ToArray<int>();
						retVal = true;
						return true;
					}
					break;
				}
			}
			else
			{
				if (command == BarCommand.GetActiveTab)
				{
					if (this.tabManager.IsActiveTabAvailable)
					{
						info.ReturnInt32 = this.tabManager.ActiveTab.ID;
					}
					else
					{
						info.ReturnInt32 = -1;
					}
					retVal = true;
					return true;
				}
				if (command - BarCommand.GoBackTab <= 1)
				{
					this.ThrowIfBusy(fScripting);
					QTabItem tabFromIDOrDefault11 = this.tabControl.GetTabFromIDOrDefault(info.Int);
					if (tabFromIDOrDefault11 != null)
					{
						info.ReturnBoolean = tabFromIDOrDefault11.Travel(info.Command == BarCommand.GoBackTab, 1, false);
					}
					retVal = true;
					return true;
				}
				if (command == BarCommand.GetTabViewItemCount)
				{
					this.ThrowIfBusy(fScripting);
					QTabItem tabFromIDOrDefault12 = this.tabControl.GetTabFromIDOrDefault(info.Int);
					if (tabFromIDOrDefault12 != null)
					{
						CustomViewBase associatedView = tabFromIDOrDefault12.AssociatedView;
						info.ReturnInt32 = associatedView.ItemCount;
					}
					else
					{
						info.ReturnInt32 = -1;
					}
					return true;
				}
			}
			return false;
		}

		protected void ThrowIfBusy(bool fScripting)
		{
			if (fScripting)
			{
				throw new BrowserBusyException();
			}
		}

		void InvokeMenuCommand(ExplorerMenuCommand command, TargetView targetView = TargetView.Default)
		{
			CustomViewBase view = this.explorerManager.GetView(targetView);
			if (view != null)
			{
				view.InvokeMenuCommand(command);
			}
		}

		protected void tabControl_MouseEnter(object sender, EventArgs e)
		{
			if (!this.explorerManager.IsClosing)
			{
				this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.MouseEnter, null)
				{
					TargetView = this.TargetView
				});
			}
		}

		protected void tabControl_MouseLeave(object sender, EventArgs e)
		{
			if (!this.explorerManager.IsClosing)
			{
				this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.MouseLeave, null)
				{
					TargetView = this.TargetView
				});
			}
		}

		internal void tabControl_PointedTabChanged(object sender, QEventArgs e)
		{
			if (!this.explorerManager.IsClosing)
			{
				if (e.Action == TabControlAction.Selecting)
				{
					this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.PointedTabChanged, e.Index, e.Tab.CurrentIDL, e.Tab.CurrentPath)
					{
						TargetView = this.TargetView
					});
					return;
				}
				if (e.Action == TabControlAction.Deselecting)
				{
					this.explorerManager.PluginManager.FireEvent(new PluginEventInfo(PluginEvents.PointedTabChanged, -1, null, string.Empty)
					{
						TargetView = this.TargetView
					});
				}
			}
		}

		void tabControl_TabRightClick(object sender, QEventArgs e)
		{
			if (this.HandleTabClickEvent(e.Tab, MouseButtons.Right, false))
			{
				e.Cancel = true;
				return;
			}
			this.tabContextMenued = e.Tab;
		}

		void tabControl_TabBarRightClick(object sender, QEventArgs e)
		{
			e.Cancel = this.HandleBarClickEvent(MouseButtons.Right, false);
		}

		protected void tabControl_PlusButtonClicked(object sender, MouseEventArgs e)
		{
			this.HandleTabBarPlusButtonClickEvent(e.Button);
		}

		internal void tabControl_PlusButtonTooltipRequired(object sender, QEventArgs e)
		{
			int num = UserEvents.PlusButtonClick[UserEvents.IndexFromModifier(Control.ModifierKeys)];
			string[] array = new string[]
			{
				StringResources.Option.EventActions[15],
				StringResources.Option.EventActions[58],
				StringResources.Option.EventActions[59],
				StringResources.Option.EventActions[60],
				StringResources.Option.EventActions[21],
				StringResources.Option.EventActions[50],
				StringResources.Option._Option[1]
			};
			if (-1 < num && num < 5)
			{
				e.Path = array[num];
				return;
			}
			if (UserEvents.IsIndexPersistentID(num))
			{
				CommandButtonInfo commandButtonInfo = CommandButtonManager.FindByPersistentID(num);
				if (commandButtonInfo != null)
				{
					e.Path = commandButtonInfo.DisplayText;
				}
			}
		}

		protected void Controls_GotFocus(object sender, EventArgs e)
		{
			this.OnGotFocus(e);
		}

		internal void HandleShellChange(ShellNotifyInfo sni)
		{
			try
			{
				bool flag = false;
				SHCNE lEvent = (SHCNE)sni.lEvent;
				if (lEvent <= SHCNE.MEDIAREMOVED)
				{
					if (lEvent != SHCNE.RMDIR && lEvent != SHCNE.MEDIAREMOVED)
					{
						goto IL_39D;
					}
				}
				else
				{
					if (lEvent == SHCNE.UPDATEDIR)
					{
						goto IL_1EE;
					}
					if (lEvent == SHCNE.UPDATEITEM)
					{
						goto IL_2E9;
					}
					if (lEvent != SHCNE.RENAMEFOLDER)
					{
						goto IL_39D;
					}
					this.tabControl.SuspendTabLayout(false);
					try
					{
						foreach (QTabItem qtabItem in this.tabControl.Tabs)
						{
							bool flag2;
							qtabItem.Rename(sni.pidl1, sni.pidl2, out flag2);
							if (this.TargetView == TargetView.Default && flag2 && qtabItem == this.tabManager.ActiveTab)
							{
								flag = true;
								this.fCurrentTabRenamed = true;
							}
						}
						goto IL_39F;
					}
					finally
					{
						this.tabControl.ResumeTabLayout();
					}
				}
				string path = ShellMethods.GetPath(sni.pidl1);
				this.tabControl.SuspendTabLayout(false);
				try
				{
					foreach (QTabItem qtabItem2 in this.tabControl.Tabs)
					{
						using (ShellItem shellItem = new ShellItem(qtabItem2.CurrentIDL, false))
						{
							if (shellItem.Available && ((shellItem.HasPath && (string.Equals(path, shellItem.Path, StringComparison.OrdinalIgnoreCase) || shellItem.Path.StartsWith(path + "\\", StringComparison.OrdinalIgnoreCase))) || PInvoke.ILIsParent(sni.pidl1, shellItem.PIDL, false)))
							{
								if (this.TargetView == TargetView.Default && qtabItem2 == this.tabManager.ActiveTab)
								{
									this.tabManager.ActiveTab.Status |= TabStatus.RemovePending;
									flag = true;
								}
								else
								{
									this.tabManager.Close(qtabItem2, true, true, true, false);
								}
							}
						}
					}
					goto IL_39F;
				}
				finally
				{
					this.tabControl.ResumeTabLayout();
				}
				IL_1EE:
				this.tabControl.SuspendTabLayout(false);
				try
				{
					foreach (QTabItem qtabItem3 in this.tabControl.Tabs)
					{
						using (ShellItem shellItem2 = new ShellItem(qtabItem3.CurrentIDL, false))
						{
							if (shellItem2.Available && PInvoke.ILIsParent(sni.pidl1, shellItem2.PIDL, false) && (!shellItem2.HasPath || !PathString.IsNetwork(shellItem2.Path)) && !shellItem2.Validate())
							{
								if (this.TargetView == TargetView.Default && qtabItem3 == this.tabManager.ActiveTab)
								{
									this.tabManager.ActiveTab.Status |= TabStatus.RemovePending;
									flag = true;
								}
								else
								{
									this.tabManager.Close(qtabItem3, true, true, true, false);
								}
							}
						}
					}
					goto IL_39F;
				}
				finally
				{
					this.tabControl.ResumeTabLayout();
				}
				IL_2E9:
				IShellFolder shellFolder = null;
				try
				{
					if (sni.pidl1 != IntPtr.Zero && PInvoke.SHGetDesktopFolder(out shellFolder) == 0)
					{
						foreach (QTabItem qtabItem4 in this.tabControl.Tabs)
						{
							using (ShellItem shellItem3 = new ShellItem(qtabItem4.CurrentIDL, false))
							{
								if (shellItem3.Available && ShellMethods.CompareIDs(sni.pidl1, shellItem3.PIDL, shellFolder))
								{
									qtabItem4.UpdateIcon(true);
									this.tabControl.Refresh();
									break;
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
				}
				IL_39D:
				return;
				IL_39F:
				if (flag)
				{
					lEvent = (SHCNE)sni.lEvent;
					if (lEvent == SHCNE.RMDIR || lEvent == SHCNE.MEDIAREMOVED || lEvent == SHCNE.UPDATEDIR)
					{
						this.fCloseRemovedCurrentPending = true;
					}
				}
			}
			catch (Exception)
			{
			}
		}

		internal abstract bool HandleTabClickEvent(QTabItem clickedTab, MouseButtons mb, bool fDoubleClick = false);

		internal abstract bool HandleBarClickEvent(MouseButtons mb, bool fDoubleClick = false);

		void HandleTabBarPlusButtonClickEvent(MouseButtons mb)
		{
			if (mb == MouseButtons.Left)
			{
				int interactiveValue = UserEvents.GetInteractiveValue(UserEvents.PlusButtonClick);
				if (UserEvents.IsIndexPersistentID(interactiveValue))
				{
					UserEvents.Fire(interactiveValue, this.explorerManager, null, EventSource.PlusButtonClick, this.TargetView);
					return;
				}
				switch (interactiveValue)
				{
				case 0:
					this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.BrowseFolder)
					{
						IDL = ((this.ActiveView != null) ? this.ActiveView.ItemIDList : null),
						TargetView = this.TargetView
					});
					return;
				case 1:
					this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.BrowseFolder)
					{
						IDL = ((this.ActiveView != null) ? this.ActiveView.ItemIDList : null),
						TargetView = this.TargetView,
						Options = BarCommandOptions.NoActivate
					});
					return;
				case 2:
					using (ShellItem desktop = ShellItem.Desktop)
					{
						this.tabManager.OpenNewTab(desktop, false, false, -1, null);
						return;
					}
					break;
				case 3:
					break;
				case 4:
					goto IL_12D;
				default:
					return;
				}
				using (ShellItem shellItem = this.tabManager.CreateDefaultLocation())
				{
					if (shellItem.Available)
					{
						this.tabManager.OpenNewTab(shellItem, false, false, -1, null);
					}
					return;
				}
				IL_12D:
				if (this.ActiveTabBase != null)
				{
					this.tabManager.Clone(this.ActiveTabBase, null, Config.Bool(Scts.ActivateNewTab), -1);
				}
			}
		}

		internal abstract BuiltinButtonRefreshes MakeSyncFlagsFromMask(BuiltinButtonRefreshes mask);

		internal abstract CustomViewBase ActiveView { get; }

		internal abstract CustomViewBase GetViewFromTab(QTabItem qTabItem);

		internal void OnViewItemUserEvent(ItemIDList itemIDList, IList<ItemIDList> selection, UserEventOption opt)
		{
			IList<ItemIDList> list = ShellUtils.AggregateIDLs(itemIDList, selection);
			List<ItemIDList> list2 = new List<ItemIDList>();
			List<ItemIDList> list3 = new List<ItemIDList>(list);
			List<string> list4 = new List<string>();
			string text = null;
			bool flag = true;
			bool flag2 = opt == UserEventOption.Background;
			bool flag3 = opt == UserEventOption.NewWindow || this.CanNotActivateAnotherTab;
			bool flag4 = opt == UserEventOption.InPlace && list.Count == 1;
			foreach (ItemIDList itemIDList2 in list)
			{
				using (ShellItem shellItem = new ShellItem(itemIDList2, false))
				{
					if (shellItem.Available)
					{
						if (flag4 || shellItem.IsReadyIfDrive)
						{
							if (shellItem.IsLink)
							{
								using (ShellItem shellItem2 = shellItem.ResolveLink(this.hwndExplorer, ResolveOption.ModalUI, Config.ResolverLongTimeout))
								{
									if (shellItem2.Available)
									{
										if (shellItem2.IsFolder)
										{
											if (flag4 || shellItem2.IsReadyIfDrive)
											{
												ShellItem shellItem3 = shellItem.IsFolder ? shellItem : shellItem2;
												if (flag3)
												{
													list2.Add(shellItem3);
												}
												else if (opt == UserEventOption.ExpandSubDirectories)
												{
													this.OpenSubFolders(shellItem2);
												}
												else if (flag)
												{
													flag = false;
													if (!this.tabManager.IsActiveTabAvailable)
													{
														this.tabManager.OpenNewTab(shellItem3, false, false, -1, null);
													}
													else
													{
														if (flag4)
														{
															this.OnNavigateToWithPreprocess(this.tabManager.ActiveTab, shellItem3, list3);
															return;
														}
														this.tabManager.OpenNewTab(shellItem3, flag2, false, -1, null);
													}
												}
												else
												{
													this.tabManager.OpenNewTab(shellItem3, true, false, -1, null);
												}
											}
											else if (list3.Count == 1)
											{
												SystemSounds.Beep.Play2();
												return;
											}
										}
									}
									else
									{
										list4.Add(shellItem.DisplayName);
										text = shellItem.TargetPath;
									}
									goto IL_2E9;
								}
							}
							if (shellItem.IsFolder)
							{
								if (flag3)
								{
									list2.Add(shellItem);
								}
								else if (opt == UserEventOption.ExpandSubDirectories)
								{
									this.OpenSubFolders(shellItem);
								}
								else if (flag)
								{
									flag = false;
									if (!this.tabManager.IsActiveTabAvailable)
									{
										this.tabManager.OpenNewTab(shellItem, false, false, -1, null);
									}
									if (flag4)
									{
										this.OnNavigateToWithPreprocess(this.tabManager.ActiveTab, shellItem, list3);
										return;
									}
									this.tabManager.OpenNewTab(shellItem, flag2, false, -1, null);
								}
								else
								{
									this.tabManager.OpenNewTab(shellItem, true, false, -1, null);
								}
							}
							else if (shellItem.HasPath && string.Equals(PathString.GetExtension(shellItem.Path), ".QTTabGroup", StringComparison.OrdinalIgnoreCase))
							{
								List<string> list5 = QGroupOpener.ReadGroupFiles(shellItem.Path.AsArray<string>(), false, this.hwndExplorer);
								if (list5.Count > 0)
								{
									this.OpenGroups(list5.ToArray(), flag3, flag2, false, -1, false);
								}
							}
						}
						else if (list3.Count == 1)
						{
							SystemSounds.Beep.Play2();
							return;
						}
					}
				}
				IL_2E9:
				list3.Remove(itemIDList2);
			}
			if (flag3)
			{
				ExplorerOpener.Perform(list2, this.TargetView, null, 0, false, false);
				return;
			}
			if (list4.Count > 0)
			{
				string str = (list4.Count > 1) ? StringResources.PluralizeWithFormat(StringResources.Global._Global[0], list4.Count) : ("'" + list4[0] + "'");
				string strOptinal = (list4.Count == 1) ? text : null;
				ErrorDialog.Show(ErrorKind.DeadLink, this.hwndExplorer, str, "QTTabBar", strOptinal);
			}
		}

		internal IList<ItemIDList> GetSelectionFromActiveView()
		{
			if (this.tabManager.IsActiveTabAvailable)
			{
				return this.tabManager.ActiveTab.AssociatedView.GetSelectionItemIDList(true, null);
			}
			return new List<ItemIDList>();
		}

		internal abstract void Filter(string str);

		internal void OnTabLayoutChanged(TabLayoutChanges tabLayoutChanges)
		{
			BuiltinButtonRefreshes builtinButtonRefreshes = (BuiltinButtonRefreshes)0;
			if (tabLayoutChanges.HasFlag(TabLayoutChanges.ActiveHistory))
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.TravelButtons;
			}
			if (tabLayoutChanges.HasFlag(TabLayoutChanges.ActivePosition))
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.CloseButtons;
			}
			if (tabLayoutChanges.HasFlag(TabLayoutChanges.Count))
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.CloseButtons;
			}
			if (tabLayoutChanges.HasFlag(TabLayoutChanges.TabLock))
			{
				builtinButtonRefreshes |= BuiltinButtonRefreshes.CloseButtons;
			}
			if (builtinButtonRefreshes != (BuiltinButtonRefreshes)0)
			{
				BuiltinButtonRefreshSource source = BuiltinButtonRefreshSource.Default;
				TargetView targetView = this.TargetView;
				if (targetView != TargetView.Second)
				{
					if (targetView == TargetView.Third)
					{
						source = BuiltinButtonRefreshSource.Third;
					}
				}
				else
				{
					source = BuiltinButtonRefreshSource.Second;
				}
				this.explorerManager.SyncTabBarAndCommandBars(builtinButtonRefreshes, source, null);
			}
			if ((tabLayoutChanges & (TabLayoutChanges.Count | TabLayoutChanges.TabText)) != TabLayoutChanges.None)
			{
				this.tabControl.MakeTabTitlesUnique();
			}
		}

		internal ExplorerManager explorerManager;

		internal QTabControl tabControl;

		internal ToolStripEx toolStrip;

		internal ToolStripDropDownButtonSB buttonNavHistoryMenu;

		internal TabManagerBase tabManager;

		internal QTabItem tabContextMenued;

		protected IContainer components;

		protected ToolStripButton buttonBack;

		protected ToolStripButton buttonForward;

		protected int navBtnsFlag;

		protected bool fHookInstalled;

		protected bool fFirstIDLIsAlreadyOpened;

		protected bool fProcessingStartups = true;

		protected bool fUnderStartUpProcess;

		protected bool fEventsActivated;

		protected bool fStartUpSelectionPending;

		protected const int TABBAR_MIN_WIDTH = 16;

		protected const int XPOS_BOTTOMBAR = 2;

		internal ContextMenuStripEx contextMenuTab;

		internal DropDownMenuEx contextMenuBar;

		internal QMenuItem tsmiAddToGroup;

		internal QMenuItem tsmiHistory;

		internal QMenuItem tsmiViewActions;

		internal QMenuItem tsmiClose;

		internal QMenuItem tsmiCloseRight;

		internal QMenuItem tsmiCloseLeft;

		internal QMenuItem tsmiCloseAllButThis;

		internal QMenuItem tsmiCloseAllTabs;

		internal QMenuItem tsmiCloseThisGroup;

		internal QMenuItem tsmiCloseExceptGroup;

		internal QMenuItem tsmiOpenThisGroupWnd;

		internal QMenuItem tsmiCreateGroup;

		internal QMenuItem tsmiLockThis;

		internal QMenuItem tsmiCloneThis;

		internal QMenuItem tsmiCreateWindow;

		internal QMenuItem tsmiCopyPath;

		internal QMenuItem tsmiProp;

		internal QMenuItem tsmiCut;

		internal QMenuItem tsmiCopy;

		internal QMenuItem tsmiPaste;

		internal QMenuItem tsmiPasteShortcut;

		internal QMenuItem tsmiDelete;

		internal QMenuItem tsmiSelectAll;

		internal QMenuItem tsmiInvertSel;

		internal QMenuItem tsmiCreateShortcut;

		internal QMenuItem tsmiCopyToFolder;

		internal QMenuItem tsmiMoveToFolder;

		internal QMenuItem tsmiCopyToTab;

		internal QMenuItem tsmiMoveToTab;

		internal QMenuItem tsmiLinkToTab;

		internal QMenuItem tsmiCopyFrom;

		internal QMenuItem tsmiMoveFrom;

		internal QMenuItem tsmiLinkFrom;

		internal QMenuItem tsmiAddToLibrary;

		internal QMenuItem tsmiCreateNewLibrary;

		internal QMenuItem tsmiEmptyRecycle;

		internal QMenuItem tsmi_Order_Name;

		internal QMenuItem tsmi_Order_Drve;

		internal QMenuItem tsmi_Order_Actv;

		internal QMenuItem tsmi_Order_Reverse;

		internal QMenuItem tsmi_Order_Device;

		internal QMenuItem tsmiRenameDisabled;

		internal QMenuItem tsmiFileRenamerDialog;

		internal ToolStripTextBoxLabel tstbTabAlias;

		internal ToolStripTextBoxLabel tstbRename;

		internal QMenuItem tsmiGroups;

		internal QMenuItem tsmiRecentTab;

		internal QMenuItem tsmiRecentFile;

		internal QMenuItem tsmiLastActiv;

		internal QMenuItem tsmiBrowseFolder;

		internal QMenuItem tsmiCloseAllButCurrent;

		internal QMenuItem tsmiCloseWindow;

		internal QMenuItem tsmiMergeWindows;

		internal QMenuItem tsmiRstrTabPrvWnd;

		internal QMenuItem tsmiUndoClosed;

		internal QMenuItem tsmiTabOrder;

		internal QMenuItem tsmiToolbars;

		internal QMenuItem tsmiLockToolbar;

		internal QMenuItem tsmiAutoHideToolbars;

		internal QMenuItem tsmiKeyFinder;

		internal QMenuItem tsmiExtendedRenamer;

		internal QMenuItem tsmiFolderOptions;

		internal QMenuItem tsmiOption;

		internal QMenuItem tsmiHelp;

		internal QMenuItem tsmiStayAboveDefView;

		internal QMenuItem tsmiSync;

		internal QMenuItem tsmiSyncScroll;

		internal QMenuItem tsmiSyncNavigation;

		internal QDropTarget qdropTarget;

		protected DragDropEffects lastDropDownEffects;

		protected Keys lastKeyState;

		internal IconToolTip toolTipForDropTarget;

		internal QTabItem tabDropTargetTooltip;

		internal QTabItem tabDropTarget;

		internal QTabItem tabDragSource;

		internal ResourceCache<IconCacheKey, Icon> iconCache = new ResourceCache<IconCacheKey, Icon>(new Func<IconCacheKey, float, Icon>(KeyResourceConverters.ToIcon), false);

		protected int indexDragSourceTab = -1;

		protected Point pntDragOnTabBarPrevious = Point.Empty;

		protected Keys keysDragOnTabBarPrevious;

		protected int insertionTooltipPreviousIndex = -1;

		protected Timer timerDragOver;

		protected bool fToggleTabMenu;

		protected const int INTERVAL_TOGGLE_TABMENU = 1200;

		protected ushort firstClipboardFormat;

		protected bool fDataSourceContainsFile;

		protected string[] draggingGroupNames;

		internal QDataObject dataObjectFromTab;

		protected bool fTabDragDropCancelled;

		IconToolTip toolTipTabInfo;

		protected bool fCurrentTabRenamed;

		protected volatile bool fCloseRemovedCurrentPending;

		Dictionary<QTabItem, TabBarBase.TabWrapper> dicTabWrapper = new Dictionary<QTabItem, TabBarBase.TabWrapper>();

		internal sealed class TabWrapper : ITab
		{
			public static TabBarBase.TabWrapper CreateTabWrapper(QTabItem tab, TabBarBase tabBar)
			{
				if (tab == null || tabBar == null)
				{
					throw new ArgumentNullException();
				}
				TabBarBase.TabWrapper tabWrapper;
				if (!tabBar.dicTabWrapper.TryGetValue(tab, out tabWrapper))
				{
					tabWrapper = new TabBarBase.TabWrapper(tab, tabBar);
					tabWrapper.explorerManager = tabBar.explorerManager;
					tabBar.dicTabWrapper[tab] = tabWrapper;
				}
				return tabWrapper;
			}

			public static TabBarBase.TabWrapper CreateTabWrapper(int tabID, QTTabBarClass tabBar)
			{
				if (tabID == 0)
				{
					throw new InvalidOperationException();
				}
				if (tabBar != null)
				{
					QTabItem qtabItem = tabBar.TabItems.OfType<QTabItem>().FirstOrDefault((QTabItem t) => t.ID == tabID);
					if (qtabItem != null)
					{
						TabBarBase.TabWrapper tabWrapper;
						if (!tabBar.dicTabWrapper.TryGetValue(qtabItem, out tabWrapper))
						{
							tabWrapper = new TabBarBase.TabWrapper(qtabItem, tabBar);
							tabWrapper.explorerManager = tabBar.explorerManager;
							tabBar.dicTabWrapper[qtabItem] = tabWrapper;
						}
						return tabWrapper;
					}
				}
				return null;
			}

			public static TabBarBase.TabWrapper CreateVirtaulTabWrapper(QTabItem tab, ExplorerManager explorerManager)
			{
				return new TabBarBase.TabWrapper(tab, null)
				{
					fVirtual = true,
					explorerManager = explorerManager
				};
			}

			TabWrapper(QTabItem tab, TabBarBase tabBar)
			{
				this.tab = tab;
				this.tabBar = tabBar;
				this.tab.Closed += this.tab_Closed;
			}

			void tab_Closed(object sender, EventArgs e)
			{
				this.tab.Closed -= this.tab_Closed;
				if (this.tab != null && this.tabBar != null)
				{
					this.tabBar.dicTabWrapper.Remove(this.tab);
				}
				this.tab = null;
				this.tabBar = null;
			}

			public QTabItem Tab
			{
				get
				{
					return this.tab;
				}
			}

			bool IsAvailable
			{
				get
				{
					return this.tab != null && this.tabBar != null;
				}
			}

			public Address Address
			{
				get
				{
					if (this.tab != null)
					{
						if (ShellMethods.IsIDLNullOrEmpty(this.tab.CurrentIDL))
						{
							if (string.IsNullOrEmpty(this.tab.CurrentPath))
							{
								goto IL_86;
							}
							using (ShellItem shellItem = new ShellItem(this.tab.CurrentPath))
							{
								if (shellItem.Available)
								{
									return new Address(shellItem.IDL, this.tab.CurrentPath);
								}
								goto IL_86;
							}
						}
						return new Address(this.tab.CurrentIDL, this.tab.CurrentPath);
					}
					IL_86:
					return default(Address);
				}
			}

			public bool Browse(Address address)
			{
				if (this.IsAvailable)
				{
					ShellItem shellItem = new ShellItem(PluginUtils.AddressToPIDL(address), true);
					if (shellItem.IsLink)
					{
						ShellItem shellItem2 = shellItem.ResolveLink(this.tabBar.hwndExplorer, ResolveOption.ModalUI, Config.ResolverLongTimeout);
						if (!shellItem2.Available)
						{
							return false;
						}
						shellItem.Dispose();
						shellItem = shellItem2;
					}
					using (shellItem)
					{
						if (shellItem.IsFolder)
						{
							return this.tabBar.OnNavigateToWithPreprocess(this.tab, shellItem, null);
						}
						return false;
					}
				}
				if (this.explorerManager != null)
				{
					return this.explorerManager.InvokeCommand(new CommandInfo(BarCommand.OpenInPlace, PluginUtils.AddressToIDL(address), (BarCommandOptions)0, 0, CommandReturnType.None)
					{
						TargetView = (TargetView)this.View
					});
				}
				return false;
			}

			public bool Browse(bool fBack)
			{
				if (this.IsAvailable)
				{
					return this.tab.Travel(fBack, 1, false);
				}
				if (this.fVirtual)
				{
					this.explorerManager.InvokeCommand(new CommandInfo(fBack ? BarCommand.GoBack : BarCommand.GoForward));
				}
				return false;
			}

			public void Clone(int index, bool fSelect)
			{
				if (this.IsAvailable)
				{
					this.tabBar.TabManager.Clone(this.tab, null, fSelect, index);
				}
			}

			public bool Close()
			{
				return this.IsAvailable && this.tabBar.tabControl.TabCount > 1 && this.tabBar.TabManager.Close(this.tab, true, false, false, false);
			}

			public int Index
			{
				get
				{
					if (this.IsAvailable)
					{
						return this.tabBar.tabControl.Tabs.IndexOf(this.tab);
					}
					return -1;
				}
			}

			public int ID
			{
				get
				{
					if (!this.fVirtual)
					{
						return this.tab.ID;
					}
					return -1;
				}
			}

			public bool Insert(int index)
			{
				if (this.IsAvailable && -1 < index && index < this.tabBar.tabControl.TabCount + 1)
				{
					int num = this.tabBar.tabControl.Tabs.IndexOf(this.tab);
					if (num > -1)
					{
						this.tabBar.tabControl.Tabs.Swap(num, index);
						return true;
					}
				}
				return false;
			}

			public bool Locked
			{
				get
				{
					return this.tab != null && this.tab.Locked;
				}
				set
				{
					if (this.IsAvailable)
					{
						this.tab.Locked = value;
						this.tabBar.tabControl.Refresh();
					}
				}
			}

			public bool Selected
			{
				get
				{
					if (this.IsAvailable)
					{
						return this.tabBar.TabManager.ActiveTab == this.tab;
					}
					return this.fVirtual;
				}
				set
				{
					if (this.IsAvailable && value)
					{
						this.tabBar.tabControl.SelectTab(this.tab);
					}
				}
			}

			public string Text
			{
				get
				{
					if (this.tab != null)
					{
						return this.tab.Text;
					}
					return string.Empty;
				}
				set
				{
					if (this.IsAvailable && value != null && value.Length > 0)
					{
						this.tab.Text = value;
					}
				}
			}

			public string SubText
			{
				get
				{
					if (this.tab != null)
					{
						return this.tab.Comment;
					}
					return string.Empty;
				}
				set
				{
					if (this.IsAvailable && value != null)
					{
						this.tab.Comment = value;
						this.tabBar.tabControl.Refresh();
					}
				}
			}

			public Address[] GetHistory(bool fBack)
			{
				if (this.tab != null)
				{
					LogData[] array = fBack ? this.tab.NavigationLog.GetLogBack() : this.tab.NavigationLog.GetLogForward();
					List<Address> list = new List<Address>();
					foreach (LogData logData in array)
					{
						list.Add(new Address(logData.IDL, logData.Path));
					}
					if (fBack && list.Count > 0)
					{
						list.RemoveAt(0);
					}
					return list.ToArray();
				}
				return null;
			}

			public Address[] GetBraches()
			{
				if (this.tab != null)
				{
					LogData[] branches = this.tab.NavigationLog.Branches;
					List<Address> list = new List<Address>();
					foreach (LogData logData in branches)
					{
						if (logData.IDL != null || !string.IsNullOrEmpty(logData.Path))
						{
							list.Add(new Address(logData.IDL, logData.Path));
						}
					}
					return list.ToArray();
				}
				return null;
			}

			public IList<byte[]> SelectedIDLs
			{
				get
				{
					IList<byte[]> list = null;
					try
					{
						if (this.IsAvailable)
						{
							if (this.View == QTPlugin.View.Default)
							{
								if (this.Selected)
								{
									byte[] array;
									list = this.explorerManager.View.ShellView.GetSelectionIDL(out array, false);
								}
								else
								{
									byte[] array;
									list = this.tab.GetSelectedItems(out array);
								}
							}
							else
							{
								byte[] array;
								list = this.tab.AssociatedView.ShellView.GetSelectionIDL(out array, false);
							}
						}
						else if (this.fVirtual)
						{
							byte[] array;
							list = this.explorerManager.View.ShellView.GetSelectionIDL(out array, false);
						}
					}
					catch
					{
					}
					return list ?? new List<byte[]>();
				}
				set
				{
					try
					{
						if (value != null)
						{
							List<byte[]> list = new List<byte[]>(value);
							byte[] array = (list.Count > 0) ? list[0] : null;
							if (this.IsAvailable)
							{
								if (this.View == QTPlugin.View.Default)
								{
									if (this.Selected)
									{
										this.tab.AssociatedView.ShellBrowser.TrySetSelection(list, array, null);
									}
									else
									{
										this.tab.SetSelectedItems(list, array);
									}
								}
								else
								{
									this.tab.AssociatedView.ShellBrowser.TrySetSelection(list, array, null);
								}
							}
							else if (this.fVirtual)
							{
								this.tab.AssociatedView.ShellBrowser.TrySetSelection(list, array, null);
							}
						}
					}
					catch
					{
					}
				}
			}

			public IList<string> SelectedPaths
			{
				get
				{
					IList<string> list = null;
					try
					{
						if (this.IsAvailable || this.fVirtual)
						{
							List<byte[]> list2;
							if (this.View == QTPlugin.View.Default || this.fVirtual)
							{
								if (this.Selected || this.fVirtual)
								{
									byte[] array;
									list2 = this.explorerManager.View.ShellView.GetSelectionIDL(out array, false);
								}
								else
								{
									byte[] array;
									list2 = this.tab.GetSelectedItems(out array);
								}
							}
							else
							{
								byte[] array;
								list2 = this.tab.AssociatedView.ShellView.GetSelectionIDL(out array, false);
							}
							if (list2 != null)
							{
								if (list2.Count == 0)
								{
									return new List<string>();
								}
								IShellFolder shellFolder = null;
								try
								{
									using (ShellItem shellItem = new ShellItem(this.tab.CurrentIDL, false))
									{
										if (shellItem.Available)
										{
											shellFolder = shellItem.ShellFolder;
											if (shellFolder != null)
											{
												list = new List<string>();
												foreach (byte[] idl in list2)
												{
													using (ShellItem shellItem2 = new ShellItem(idl, false))
													{
														string item;
														if (shellItem2.Available && shellFolder.GetDisplayNameOf(shellItem2.PIDL, SHGDNF.FORPARSING, out item) == 0)
														{
															list.Add(item);
														}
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
								}
							}
						}
					}
					catch (Exception)
					{
					}
					return list ?? new List<string>();
				}
				set
				{
					if ((this.IsAvailable || this.fVirtual) && value != null)
					{
						IShellFolder shellFolder = null;
						try
						{
							using (ShellItem shellItem = new ShellItem(this.tab.CurrentIDL, false))
							{
								if (shellItem.Available)
								{
									shellFolder = shellItem.ShellFolder;
									if (shellFolder != null)
									{
										List<byte[]> list = new List<byte[]>();
										foreach (string path in value)
										{
											IntPtr intPtr;
											if (shellFolder.ParseDisplayName(IntPtr.Zero, null, PathString.GetFileName(path), IntPtr.Zero, out intPtr, IntPtr.Zero) == 0 && intPtr != IntPtr.Zero)
											{
												byte[] idldata = ShellMethods.GetIDLData(intPtr);
												if (!ShellMethods.IsIDLNullOrEmpty(idldata))
												{
													list.Add(idldata);
												}
												PInvoke.CoTaskMemFree(intPtr);
											}
										}
										byte[] array = (list.Count > 0) ? list[0] : null;
										if (this.View == QTPlugin.View.Default)
										{
											if (this.Selected || this.fVirtual)
											{
												this.tab.AssociatedView.ShellBrowser.TrySetSelection(list, array, null);
											}
											else
											{
												this.tab.SetSelectedItems(list, array);
											}
										}
										else
										{
											this.tab.AssociatedView.ShellBrowser.TrySetSelection(list, array, null);
										}
									}
								}
							}
						}
						catch
						{
						}
						finally
						{
							if (shellFolder != null)
							{
								Marshal.ReleaseComObject(shellFolder);
							}
						}
					}
				}
			}

			public QTPlugin.View View
			{
				get
				{
					if (this.tabBar != null)
					{
						return (QTPlugin.View)this.tabBar.TargetView;
					}
					if (!this.fVirtual)
					{
						return QTPlugin.View.None;
					}
					return QTPlugin.View.Default;
				}
			}

			public byte[] IDL
			{
				get
				{
					if (this.tab != null)
					{
						return this.tab.CurrentIDL;
					}
					return null;
				}
			}

			public string Path
			{
				get
				{
					if (this.tab != null)
					{
						return this.tab.CurrentPath;
					}
					return null;
				}
			}

			public int ItemCount
			{
				get
				{
					if (this.tab != null)
					{
						return this.tab.AssociatedView.ItemCount;
					}
					return 0;
				}
			}

			public IEnumerable<byte[]> ItemIDLs
			{
				get
				{
					if (this.tab != null)
					{
						using (ShellItem shellItem = new ShellItem(this.tab.CurrentIDL, false))
						{
							return from idl in ShellUtils.EnumerateIDLs(shellItem, SHCONTF.FOLDERS | SHCONTF.NONFOLDERS)
							select idl;
						}
					}
					return Enumerable.Empty<byte[]>();
				}
			}

			public IEnumerable<string> ItemPaths
			{
				get
				{
					if (this.tab != null)
					{
						using (ShellItem shellItem = new ShellItem(this.tab.CurrentIDL, false))
						{
							return ShellUtils.EnumeratePaths(shellItem, SHCONTF.FOLDERS | SHCONTF.NONFOLDERS);
						}
					}
					return Enumerable.Empty<string>();
				}
			}

			QTabItem tab;

			TabBarBase tabBar;

			ExplorerManager explorerManager;

			bool fVirtual;
		}
	}
}
