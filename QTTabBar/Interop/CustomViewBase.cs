using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	abstract class CustomViewBase : IDisposable, IPreviewSourceWindow
	{
		public CustomViewBase()
		{
			this.previewDelayer = new PreviewDelayer(new Action<bool>(this.ShowPreviewCallback));
		}

		public event EventHandler<ExplorerBrowserNavigationEventArgs> NavigationComplete;

		public event EventHandler<ExplorerBrowserNavigationEventArgs> NavigationFailed;

		public event EventHandler<ExplorerBrowserEventArgs> ExplorerBrowserEvents;

		public event EventHandler<CustomViewEventArgs> CustomViewEvent;

		public event EventHandler<TipControlEventArgs> TipControlEvent;

		public event EventHandler<ViewScrollEventArgs> Scrolled;

		public virtual void OnContentEnumerationComplete()
		{
			this.ClearFilter();
		}

		public virtual void OnSelectionChanged()
		{
			if (this.CustomViewEvent != null)
			{
				this.CustomViewEvent(this, new CustomViewEventArgs
				{
					Kind = CustomViewEventKind.SelectionChanged
				});
			}
		}

		public virtual void OnSelectedItemChanged()
		{
		}

		public virtual void OnContentChanged()
		{
		}

		public virtual bool OnNavigationPending(IntPtr pidlFolder)
		{
			this.HidePreviewTip(true);
			bool flag = false;
			this.Navigating = !flag;
			return flag;
		}

		public virtual void OnNavigationComplete(IntPtr pidlFolder, string url = null)
		{
			this.Navigating = false;
			if (this.NavigationComplete != null)
			{
				using (ShellItem shellItem = new ShellItem(pidlFolder, false))
				{
					this.NavigationComplete(this, new ExplorerBrowserNavigationEventArgs(shellItem, 0, url));
				}
			}
			if (this.VistaLayout)
			{
				this.compatibleView.HideFocus(true);
			}
		}

		public virtual void OnNavigationFailed(IntPtr pidlFolder, int hr = 0, string url = null, object arg = null)
		{
			this.Navigating = false;
			if (this.NavigationFailed != null)
			{
				using (ShellItem shellItem = new ShellItem(pidlFolder, false))
				{
					this.NavigationFailed(this, new ExplorerBrowserNavigationEventArgs(shellItem, hr, url)
					{
						StatusCode = arg
					});
				}
			}
		}

		public virtual void OnExplorerBrowserEvents(ExplorerBrowserEventArgs e)
		{
			if (this.ExplorerBrowserEvents != null)
			{
				this.ExplorerBrowserEvents(this, e);
			}
		}

		public void OnBrowsingBack(bool fBack)
		{
			if (this.CustomViewEvent != null)
			{
				this.CustomViewEvent(this, new CustomViewEventArgs
				{
					Kind = (fBack ? CustomViewEventKind.BrowsingBack : CustomViewEventKind.BrowsingForward)
				});
			}
		}

		public void OnBeginDrag()
		{
			this.HideSubDirTip(true, false, false);
			this.HidePreviewTip(true);
		}

		protected virtual void OnDpiChanged(int v)
		{
		}

		public abstract void OnViewCreated(IShellView shellView);

		public virtual void OnSettingChanged()
		{
		}

		protected void Initialize()
		{
			this.subDirIndex = (this.itemIndexDROPHILITED = -1);
			this.rctUIItemHover = Rectangle.Empty;
			this.previewDelayer.Clear();
			this.HideSubDirTip(true, false, false);
			this.HidePreviewTip(true);
			this.scrollPosition = -1;
			this.compatibleView.Uninitialize();
			this.UnsubclassControlPanel();
			IncrementalSelector incrementalSelector = this.incrementalSelector;
			if (incrementalSelector != null)
			{
				incrementalSelector.Clear();
			}
			if (this.ListViewHandle != IntPtr.Zero)
			{
				if (this.listViewWindowSubclass == null || this.listViewWindowSubclass.Handle != this.ListViewHandle)
				{
					WindowSubclass windowSubclass = this.listViewWindowSubclass;
					if (windowSubclass != null)
					{
						windowSubclass.ReleaseHandle();
					}
					this.listViewWindowSubclass = new WindowSubclass(this.ListViewHandle, new WindowSubclass.SubclassingProcedure(this.listViewSubclassProc));
				}
				if (this.shellViewWindowSubclass == null || this.shellViewWindowSubclass.Handle != this.ShellViewHandle)
				{
					WindowSubclass windowSubclass2 = this.shellViewWindowSubclass;
					if (windowSubclass2 != null)
					{
						windowSubclass2.ReleaseHandle();
					}
					this.shellViewWindowSubclass = new WindowSubclass(this.ShellViewHandle, new WindowSubclass.SubclassingProcedure(this.shellViewSubclassProc));
				}
				if (this.VistaLayout)
				{
					IntPtr columnHeaderHandle = this.ColumnHeaderHandle;
					if (columnHeaderHandle != IntPtr.Zero && (this.headerWindowSubclass == null || this.headerWindowSubclass.Handle != columnHeaderHandle))
					{
						WindowSubclass windowSubclass3 = this.headerWindowSubclass;
						if (windowSubclass3 != null)
						{
							windowSubclass3.ReleaseHandle();
						}
						this.headerWindowSubclass = new WindowSubclass(columnHeaderHandle, new WindowSubclass.SubclassingProcedure(this.headerSubclassProc));
					}
				}
				this.TrackListViewMouseLeave();
				PInvoke.SetClassLongPtr(this.ListViewHandle, -26, PInvoke.Ptr_OP_OR(PInvoke.GetClassLongPtr(this.ListViewHandle, -26), 8U));
				if (this.VistaLayout)
				{
					this.compatibleView.Initialize(this.ListViewHandle, this.ShellBrowser);
					this.compatibleView.OnViewCreated();
					if (Config.Bool(Scts.ViewNoFullRowSelect))
					{
						this.compatibleView.FullRowSelect = false;
					}
					if (Config.Bool(Scts.ViewWatermarking) && this is DefaultView)
					{
						this.RefreshViewWatermark(false);
					}
					this.compatibleView.RefreshColumnWidth(false);
					if (QEnvironment.LaterThan7 && !Config.Bool(Scts.ViewNoFocusedBorder))
					{
						this.compatibleView.Style |= 8388608;
						PInvoke.SetWindowPos(this.compatibleView.Handle, IntPtr.Zero, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOACTIVATE | SWP.FRAMECHANGED);
					}
					this.compatibleView.HideFocus(true);
				}
				this.UpdateColors(this.ViewControlFocused, true);
				return;
			}
			if (this.listViewWindowSubclass != null)
			{
				this.listViewWindowSubclass.ReleaseHandle();
			}
			if (this.shellViewWindowSubclass != null)
			{
				this.shellViewWindowSubclass.ReleaseHandle();
			}
			if (this.headerWindowSubclass != null)
			{
				this.headerWindowSubclass.ReleaseHandle();
			}
			this.SubclassControlPanel();
		}

		void SubclassControlPanel()
		{
			if (this.controlPanelSubClass != null)
			{
				this.controlPanelSubClass.ReleaseHandle();
				this.controlPanelSubClass = null;
			}
			IntPtr controlPanelView = WindowUtil.GetControlPanelView(this.ShellBrowser);
			if (controlPanelView != IntPtr.Zero)
			{
				PInvoke.SetClassLongPtr(controlPanelView, -26, PInvoke.Ptr_OP_OR(PInvoke.GetClassLongPtr(controlPanelView, -26), 8U));
				this.controlPanelSubClass = new WindowSubclass(controlPanelView, new WindowSubclass.SubclassingProcedure(this.controlPanelSubclassProc));
			}
		}

		void UnsubclassControlPanel()
		{
			if (this.controlPanelSubClass != null)
			{
				this.controlPanelSubClass.ReleaseHandle();
				this.controlPanelSubClass = null;
			}
		}

		protected unsafe virtual bool listViewSubclassProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if (msg2 <= 32)
			{
				if (msg2 <= 11)
				{
					if (msg2 == 2)
					{
						this.compatibleView.Uninitialize();
						this.ListViewHandle = IntPtr.Zero;
						goto IL_B2B;
					}
					switch (msg2)
					{
					case 7:
						this.OnFocusChanged(true, msg.WParam);
						if (this.UpdateColors(true, true) && this.VistaLayout)
						{
							this.Invalidate();
						}
						if (this.VistaLayout)
						{
							this.compatibleView.HideFocus(true);
							goto IL_B2B;
						}
						goto IL_B2B;
					case 8:
						if (PreviewTip.IsEnabled)
						{
							this.HidePreviewTip(true);
						}
						this.HideNameDisplayTip();
						this.OnFocusChanged(false, msg.WParam);
						if (this.UpdateColors(false, true) && this.VistaLayout)
						{
							this.Invalidate();
						}
						if (this.VistaLayout)
						{
							this.compatibleView.HideFocus(true);
							goto IL_B2B;
						}
						goto IL_B2B;
					case 9:
					case 10:
						goto IL_B2B;
					case 11:
						if (this.fNowFiltering && msg.WParam != IntPtr.Zero)
						{
							return true;
						}
						if (this.VistaLayout && msg.WParam != IntPtr.Zero && !this.fNowFiltering && Config.Bool(Scts.ViewNoFullRowSelect))
						{
							this.listViewWindowSubclass.DefaultWindowProcedure(ref msg);
							this.compatibleView.FullRowSelect = false;
							return true;
						}
						goto IL_B2B;
					default:
						goto IL_B2B;
					}
				}
				else if (msg2 != 15)
				{
					if (msg2 == 20)
					{
						if (!this.VistaLayout && SubDirTip.DropHiliteMenuEnabled && WindowUtil.InDragDropProcess)
						{
							this.HandleDROPHILITED(false, -1, true);
						}
						this.UpdateColors(this.ViewControlFocused, false);
						goto IL_B2B;
					}
					if (msg2 != 32)
					{
						goto IL_B2B;
					}
					if (!this.IsViewSubFolderMenuVisible || Config.Bool(Scts.SubDirTipNoGhost))
					{
						goto IL_B2B;
					}
					try
					{
						Point mousePosition = Control.MousePosition;
						if (this.rctUIItemHover.Contains(mousePosition))
						{
							goto IL_B2B;
						}
						QHitTestInfo qhitTestInfo = new QHitTestInfo(msg.HWnd, this.ViewMode, mousePosition, false, false, this.VistaLayout);
						if (QUIAutomation.HitTestOnView(qhitTestInfo))
						{
							this.rctUIItemHover = qhitTestInfo.UIItemBounds;
							if (qhitTestInfo.index > -1 && this.subDirIndex != qhitTestInfo.index && this.ShowGhostTip(qhitTestInfo.index, qhitTestInfo.pnt))
							{
								goto IL_B2B;
							}
						}
						this.HideGhostTip();
						goto IL_B2B;
					}
					catch
					{
						goto IL_B2B;
					}
					finally
					{
						if (this.fTrackMouseEvent_Leave)
						{
							this.TrackListViewMouseLeave();
						}
					}
				}
				else
				{
					if (this.SyncLevel.HasFlag(ViewSynchronizationLevel.Scroll))
					{
						this.TriggerSyncScrollIn7View();
					}
					if (QEnvironment.LaterThan7 && !this.VistaLayout && !Config.Bool(Scts.ViewNoFocusedBorder))
					{
						this.listViewWindowSubclass.DefaultWindowProcedure(ref msg);
						this.DrawBorder(ref msg, false);
						return true;
					}
					goto IL_B2B;
				}
			}
			else if (msg2 <= 123)
			{
				if (msg2 != 33)
				{
					if (msg2 != 78)
					{
						if (msg2 != 123)
						{
							goto IL_B2B;
						}
						if (CustomViewBase.SuppressContextMenu)
						{
							CustomViewBase.SuppressContextMenu = false;
							return true;
						}
						goto IL_B2B;
					}
					else
					{
						int code = ((NMHDR*)((void*)msg.LParam))->code;
						if (code != -530)
						{
							if (code != -12)
							{
								goto IL_B2B;
							}
							NMCUSTOMDRAW* ptr = (NMCUSTOMDRAW*)((void*)msg.LParam);
							IntPtr columnHeaderHandle = this.ColumnHeaderHandle;
							if (!this.VistaLayout || !QEnvironment.InNightMode || !(columnHeaderHandle == ptr->hdr.hwndFrom))
							{
								goto IL_B2B;
							}
							int dwDrawStage = ptr->dwDrawStage;
							if (dwDrawStage == 1)
							{
								msg.Result = (IntPtr)32;
								return true;
							}
							if (dwDrawStage == 65537)
							{
								msg.Result = (IntPtr)16;
								return true;
							}
							if (dwDrawStage != 65538)
							{
								goto IL_B2B;
							}
							HDITEM* ptr2;
							float scalingForWindow;
							bool flag;
							Rectangle rct;
							checked
							{
								ptr2 = stackalloc HDITEM[unchecked((UIntPtr)1) * (UIntPtr)sizeof(HDITEM)];
								ptr2->mask = 6;
								ptr2->cchTextMax = 260;
								ptr2->pszText = Marshal.AllocCoTaskMem(520);
								PInvoke.SendMessage(columnHeaderHandle, 4619, (void*)ptr->dwItemSpec, (void*)ptr2);
								scalingForWindow = DpiManager.GetScalingForWindow(this.ListViewHandle);
								RECT* ptr3 = stackalloc RECT[unchecked((UIntPtr)1) * (UIntPtr)sizeof(RECT)];
								PInvoke.SendMessage(columnHeaderHandle, 4615, (void*)ptr->dwItemSpec, (void*)ptr3);
								PInvoke.MapWindowPoints(columnHeaderHandle, IntPtr.Zero, ptr3, 2);
								Rectangle rectangle = ptr3->ToRectangle();
								rectangle.Intersect(PInvoke.GetWindowRect(this.ListViewHandle));
								flag = rectangle.Contains(Control.MousePosition);
								rct = ptr->rc.ToRectangle();
								Graphic.FillRectangleRTL(ptr->hdc, flag ? ShellColors.ViewHeaderHilite : ShellColors.ViewBack, rct, QEnvironment.RightToLeft, false);
							}
							Graphic.DrawLineRTL(ptr->hdc, ShellColors.Border, new Point(rct.Right - 2, 0), new Point(rct.Right - 2, rct.Height));
							if ((ptr2->fmt & 16777216) != 0 && flag)
							{
								int num = Graphic.ScaleBy(scalingForWindow, 16);
								Rectangle rct2 = rct.ClipBy(Direction.Right, num, false);
								if (rct.Width > num)
								{
									using (Graphics graphics = Graphics.FromHdc(ptr->hdc))
									{
										Graphic.DrawArrow(graphics, rct2, ArrowDirection.Down, ShellColors.Text, 4, 0, scalingForWindow);
									}
									Graphic.DrawLineRTL(ptr->hdc, ShellColors.Border, new Point(rct2.X, 0), new Point(rct2.X, rct2.Height));
								}
							}
							TextFormatFlags textFormatFlags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.LeftAndRightPadding;
							if (QEnvironment.RightToLeft)
							{
								textFormatFlags |= TextFormatFlags.RightToLeft;
							}
							int num2 = Graphic.ScaleBy(scalingForWindow, 6);
							NMCUSTOMDRAW* ptr4 = ptr;
							ptr4->rc.left = ptr4->rc.left + num2;
							if (ptr2->pszText != IntPtr.Zero)
							{
								int crColor = PInvoke.SetTextColor(ptr->hdc, ColorTranslator.ToWin32(ShellColors.Text));
								int crColor2 = PInvoke.SetBkColor(ptr->hdc, ColorTranslator.ToWin32(flag ? ShellColors.ViewHeaderHilite : ShellColors.ViewBack));
								PInvoke.DrawTextExW(ptr->hdc, ptr2->pszText, -1, ref ptr->rc, (int)textFormatFlags, IntPtr.Zero);
								PInvoke.SetTextColor(ptr->hdc, crColor);
								PInvoke.SetBkColor(ptr->hdc, crColor2);
								Marshal.FreeCoTaskMem(ptr2->pszText);
							}
							return true;
						}
						else
						{
							if (PreviewTip.IsEnabled && !Config.Bool(Scts.PreviewStop) && (PreviewTip.IsVisibleFor(this.PreviewIDWindow) || PreviewTip.IsBusyFor(this.PreviewIDWindow) || this.previewDelayer.Pending || (this.timerSelectionChanged != null && this.timerSelectionChanged.Enabled && !Config.Bool(Scts.PreviewWithShiftKeyDown))))
							{
								return true;
							}
							goto IL_B2B;
						}
					}
				}
			}
			else
			{
				if (msg2 != 133)
				{
					switch (msg2)
					{
					case 256:
					{
						bool flag2 = WM.KeyMessageIsRepeat(msg.LParam);
						Keys keys = (Keys)((long)msg.WParam);
						if (!flag2 && PreviewTip.IsEnabled && (!Config.Bool(Scts.PreviewWithShiftKeyDown) || keys != Keys.ShiftKey))
						{
							this.HidePreviewTip(true);
						}
						switch (keys)
						{
						case Keys.Clear:
						case Keys.ControlKey:
						case Keys.Pause:
							break;
						case Keys.Return:
						{
							if (flag2 || this.CustomViewEvent == null)
							{
								goto IL_B2B;
							}
							CustomViewEventArgs customViewEventArgs = new CustomViewEventArgs
							{
								Kind = CustomViewEventKind.EnterKeyDown
							};
							this.CustomViewEvent(this, customViewEventArgs);
							if (customViewEventArgs.Handled)
							{
								return true;
							}
							goto IL_B2B;
						}
						case Keys.RButton | Keys.MButton | Keys.Back:
						case Keys.LButton | Keys.RButton | Keys.MButton | Keys.Back:
						case Keys.Menu:
							goto IL_B2B;
						case Keys.ShiftKey:
							if (!flag2)
							{
								this.ShowPreviewTipByShiftKey();
							}
							if (this.VistaLayout)
							{
								this.listViewWindowSubclass.DefaultWindowProcedure(ref msg);
								this.compatibleView.HideFocus(!flag2);
								return true;
							}
							goto IL_B2B;
						default:
							switch (keys)
							{
							case Keys.Escape:
							case Keys.Space:
							case Keys.Prior:
							case Keys.Next:
							case Keys.Snapshot:
							case Keys.Insert:
								break;
							case Keys.IMEConvert:
							case Keys.IMENonconvert:
							case Keys.IMEAccept:
							case Keys.IMEModeChange:
							case Keys.End:
							case Keys.Home:
							case Keys.Select:
							case Keys.Print:
							case Keys.Execute:
								goto IL_B2B;
							case Keys.Left:
							case Keys.Up:
							case Keys.Right:
							case Keys.Down:
								if (!flag2)
								{
									this.HideSubDirTip(false, false, false);
									this.HidePreviewTip(false);
								}
								if (Config.Bool(Scts.ViewCursorLoop) && this.HandleSelectionLoop(keys))
								{
									return true;
								}
								if (this.VistaLayout)
								{
									this.listViewWindowSubclass.DefaultWindowProcedure(ref msg);
									this.compatibleView.HideFocus(!flag2);
									return true;
								}
								goto IL_B2B;
							default:
								switch (keys)
								{
								case Keys.F7:
								case Keys.F8:
								case Keys.F9:
								case Keys.F12:
								case Keys.F13:
								case Keys.F14:
								case Keys.F15:
								case Keys.F16:
								case Keys.F17:
								case Keys.F18:
								case Keys.F19:
								case Keys.F20:
								case Keys.F21:
								case Keys.F22:
								case Keys.F23:
								case Keys.F24:
								case Keys.NumLock:
								case Keys.Scroll:
									break;
								case Keys.F10:
								case Keys.F11:
								case Keys.Back | Keys.F17:
								case Keys.LButton | Keys.Back | Keys.F17:
								case Keys.RButton | Keys.Back | Keys.F17:
								case Keys.LButton | Keys.RButton | Keys.Back | Keys.F17:
								case Keys.MButton | Keys.Back | Keys.F17:
								case Keys.LButton | Keys.MButton | Keys.Back | Keys.F17:
								case Keys.RButton | Keys.MButton | Keys.Back | Keys.F17:
								case Keys.LButton | Keys.RButton | Keys.MButton | Keys.Back | Keys.F17:
									goto IL_B2B;
								default:
									goto IL_B2B;
								}
								break;
							}
							break;
						}
						if (this.VistaLayout)
						{
							this.listViewWindowSubclass.DefaultWindowProcedure(ref msg);
							this.compatibleView.HideFocus(!flag2);
							return true;
						}
						goto IL_B2B;
					}
					case 257:
						try
						{
							Keys keys = (Keys)((long)msg.WParam);
							if (keys - Keys.Prior > 7)
							{
								goto IL_B2B;
							}
							if (this.timerSelectionChanged == null)
							{
								this.timerSelectionChanged = new Timer(this.components);
								this.timerSelectionChanged.Tick += this.timerSelectionChanged_Tick;
							}
							else
							{
								this.timerSelectionChanged.Enabled = false;
							}
							if (Control.ModifierKeys == Keys.None && ((keys != Keys.Left && keys != Keys.Right) || this.ViewMode != FOLDERVIEWMODE.FVM_DETAILS))
							{
								this.timerSelectionChanged.Interval = (PreviewTip.IsFullScreen ? 100 : 100);
								this.timerSelectionChanged.Enabled = true;
							}
							if (this.SyncLevel.HasFlag(ViewSynchronizationLevel.Scroll))
							{
								if (this.VistaLayout)
								{
									switch ((int)((long)msg.WParam))
									{
									case 35:
									case 36:
									case 38:
									case 40:
										this.listViewWindowSubclass.DefaultWindowProcedure(ref msg);
										this.TriggerSyncScrollInCompatibleView();
										return true;
									}
								}
								else
								{
									Keys keys2 = (Keys)((long)msg.WParam);
									if (keys2 == Keys.Prior || keys2 == Keys.Home || keys2 == Keys.Up)
									{
										this.listViewWindowSubclass.DefaultWindowProcedure(ref msg);
										this.TriggerSyncScrollIn7View();
										return true;
									}
								}
							}
							goto IL_B2B;
						}
						finally
						{
							if (this.VistaLayout)
							{
								this.compatibleView.HideFocus(true);
							}
						}
						break;
					case 258:
						break;
					case 259:
						goto IL_B2B;
					case 260:
						if (this.VistaLayout)
						{
							this.listViewWindowSubclass.DefaultWindowProcedure(ref msg);
							this.compatibleView.HideFocus(!WM.KeyMessageIsRepeat(msg.LParam));
							return true;
						}
						goto IL_B2B;
					default:
						if (msg2 != 736)
						{
							goto IL_B2B;
						}
						this.listViewWindowSubclass.DefaultWindowProcedure(ref msg);
						this.OnDpiChanged((int)((long)msg.WParam) & 65535);
						return true;
					}
					bool flag3 = WM.KeyMessageIsRepeat(msg.LParam);
					if (!this.SelectIncrementally((char)((int)msg.WParam), flag3))
					{
						this.listViewWindowSubclass.DefaultWindowProcedure(ref msg);
					}
					if (this.VistaLayout)
					{
						this.compatibleView.HideFocus(!flag3);
					}
					return true;
				}
				if (QEnvironment.LaterThan7 && this.VistaLayout && !Config.Bool(Scts.ViewNoFocusedBorder))
				{
					this.listViewWindowSubclass.DefaultWindowProcedure(ref msg);
					this.DrawBorder(ref msg, true);
					return true;
				}
				goto IL_B2B;
			}
			this.HideNameDisplayTip();
			IL_B2B:
			if (this.VistaLayout)
			{
				msg2 = msg.Msg;
				if (msg2 - 295 > 1)
				{
					if (msg2 == 297)
					{
						if (!Config.Bool(Scts.NoOriginalFocusRectangle))
						{
							msg.Result = (IntPtr)3;
							return true;
						}
					}
				}
				else
				{
					CustomViewBase.HandleUIStateMessages(ref msg);
				}
			}
			if (msg.Msg == RegisteredMessage.SelectItem)
			{
				this.SelectItem(msg.WParam, (SVSIF)((long)msg.LParam));
				return true;
			}
			return false;
		}

		protected unsafe bool shellViewSubclassProc(ref Message msg)
		{
			if (msg.Msg == 273)
			{
				ExplorerMenuCommand explorerMenuCommand = (ExplorerMenuCommand)((long)msg.WParam) & (ExplorerMenuCommand)65535;
				if (explorerMenuCommand <= ExplorerMenuCommand.Undo)
				{
					if (explorerMenuCommand != ExplorerMenuCommand.Delete)
					{
						if (explorerMenuCommand != ExplorerMenuCommand.Paste)
						{
							if (explorerMenuCommand != ExplorerMenuCommand.Undo)
							{
								goto IL_13B;
							}
							goto IL_11F;
						}
						else
						{
							using (this.ShellItem)
							{
								return FileOperationSnatcher.OnKeyDown((Keys)131158, this, OperationLogger.LogSite.Folder);
							}
						}
					}
					using (this.ShellItem)
					{
						return FileOperationSnatcher.OnKeyDown(Keys.Delete, this, OperationLogger.LogSite.Folder);
					}
					IL_11F:
					OperationLogger.Add(OperationLogger.LogOperation.Undo, OperationLogger.LogSite.Folder, 0, null, null, false, null);
				}
				else if (explorerMenuCommand != ExplorerMenuCommand.Redo)
				{
					if (explorerMenuCommand != ExplorerMenuCommand.ChooseDetails)
					{
						if (explorerMenuCommand == ExplorerMenuCommand.Refresh1)
						{
							if (this.CustomViewEvent != null)
							{
								this.CustomViewEvent(this, new CustomViewEventArgs
								{
									Kind = CustomViewEventKind.BrowserRefresh
								});
							}
						}
					}
					else if (this.CustomViewEvent != null)
					{
						this.CustomViewEvent(this, new CustomViewEventArgs
						{
							Kind = CustomViewEventKind.EnterModal
						});
						this.shellViewWindowSubclass.DefaultWindowProcedure(ref msg);
						this.CustomViewEvent(this, new CustomViewEventArgs
						{
							Kind = CustomViewEventKind.ExitModal
						});
						return true;
					}
				}
				else
				{
					OperationLogger.Add(OperationLogger.LogOperation.Redo, OperationLogger.LogSite.Folder, 0, null, null, false, null);
				}
			}
			IL_13B:
			if (this.VistaLayout)
			{
				int msg2 = msg.Msg;
				if (msg2 != 78)
				{
					if (msg2 - 295 > 1)
					{
						if (msg2 == 297)
						{
							if (!Config.Bool(Scts.NoOriginalFocusRectangle))
							{
								msg.Result = (IntPtr)3;
								return true;
							}
						}
					}
					else
					{
						CustomViewBase.HandleUIStateMessages(ref msg);
					}
				}
				else
				{
					NMHDR* ptr = (NMHDR*)((void*)msg.LParam);
					int code = ptr->code;
					if (code <= -115)
					{
						if (code != -181)
						{
							if (code != -158)
							{
								if (code == -115)
								{
									if (Config.Bool(Scts.ViewNoFullRowSelect))
									{
										NMLVODSTATECHANGE* ptr2 = (NMLVODSTATECHANGE*)((void*)msg.LParam);
										if (ptr2->uNewState.HasFlag(LVIS.SELECTED) && this.compatibleView.View == ListViewMode.Details)
										{
											this.compatibleView.RedrawItems(ptr2->iFrom, ptr2->iTo);
										}
									}
								}
							}
							else if (this.previewDelayer.Pending || (PreviewTip.IsVisibleFor(this.PreviewIDWindow) && !PreviewTip.IsFullScreen))
							{
								return true;
							}
						}
						else if (this.SyncLevel.HasFlag(ViewSynchronizationLevel.Scroll))
						{
							this.OnCompatibleViewEndScroll();
						}
					}
					else if (code != -103)
					{
						if (code != -101)
						{
							if (code == -12)
							{
								if (ptr->hwndFrom == this.ListViewHandle)
								{
									return this.compatibleView.OnCustomDraw(ref msg, new DefWndProc(this.shellViewWindowSubclass.DefaultWindowProcedure));
								}
							}
						}
						else
						{
							bool dropHiliteMenuEnabled = SubDirTip.DropHiliteMenuEnabled;
							bool flag = false;
							bool flag2 = Config.Bool(Scts.ViewNoFullRowSelect);
							bool flag3 = this.SyncLevel.HasFlag(ViewSynchronizationLevel.Scroll);
							if (dropHiliteMenuEnabled || flag || flag2 || flag3)
							{
								NMLISTVIEW* ptr3 = (NMLISTVIEW*)ptr;
								if ((ptr3->uChanged & 8) != 0)
								{
									if ((dropHiliteMenuEnabled || flag) && (ptr3->uNewState & LVIS.DROPHILITED) != (ptr3->uOldState & LVIS.DROPHILITED))
									{
										this.HandleDROPHILITED(true, ptr3->iItem, (ptr3->uNewState & LVIS.DROPHILITED) > (LVIS)0);
									}
									if (flag2 && ptr3->iItem != -1 && ((ptr3->uNewState & LVIS.SELECTED) != (ptr3->uOldState & LVIS.SELECTED) || (ptr3->uNewState & LVIS.DROPHILITED) != (ptr3->uOldState & LVIS.DROPHILITED) || (ptr3->uNewState & LVIS.CUT) != (ptr3->uOldState & LVIS.CUT)) && this.compatibleView.View == ListViewMode.Details)
									{
										this.compatibleView.RedrawItems(ptr3->iItem, ptr3->iItem);
									}
									if (flag3 && this.compatibleView.View == ListViewMode.Details)
									{
										this.OnCompatibleViewItemChanged();
									}
								}
							}
						}
					}
					else if (Config.Get(Scts.SubDirTip) > 0)
					{
						this.HideSubDirTip(true, false, false);
					}
				}
			}
			return false;
		}

		protected bool headerSubclassProc(ref Message msg)
		{
			if (msg.Msg == 15)
			{
				if (QEnvironment.InNightMode)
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
									using (SolidBrush solidBrush = new SolidBrush(ShellColors.ViewBack))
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
			return false;
		}

		protected virtual bool controlPanelSubclassProc(ref Message msg)
		{
			int msg2 = msg.Msg;
			if ((msg2 == 515 || msg2 == 520) && this.CustomViewEvent != null)
			{
				PInvoke.ReleaseCapture();
				Point pnt = MCR.GET_POINT_LPARAM(msg.LParam);
				PInvoke.MapWindowPoints(msg.HWnd, IntPtr.Zero, ref pnt, 1);
				if (QUIAutomation.HitTestOnControlPanel(msg.HWnd, pnt) != 0)
				{
					CustomViewEventArgs customViewEventArgs = new CustomViewEventArgs
					{
						Kind = ((msg.Msg == 515) ? CustomViewEventKind.ViewDoubleClicked : CustomViewEventKind.ViewMiddleClicked),
						Message = msg,
						IsControlPanel = true
					};
					this.CustomViewEvent(this, customViewEventArgs);
					return customViewEventArgs.Handled;
				}
			}
			return false;
		}

		void TrackListViewMouseLeave()
		{
			TRACKMOUSEEVENT structure = default(TRACKMOUSEEVENT);
			structure.cbSize = Marshal.SizeOf<TRACKMOUSEEVENT>(structure);
			structure.dwFlags = 2;
			structure.hwndTrack = this.ListViewHandle;
			PInvoke.TrackMouseEvent(ref structure);
			this.fTrackMouseEvent_Leave = false;
		}

		bool HandleSelectionLoop(Keys key)
		{
			if (this.ListViewHandle == PInvoke.GetFocus() && !MenuUtility.Visible && (Control.ModifierKeys & ~Keys.Control) == Keys.None)
			{
				IShellView shellView = null;
				IShellFolder shellFolder = null;
				IntPtr zero = IntPtr.Zero;
				IntPtr zero2 = IntPtr.Zero;
				IntPtr zero3 = IntPtr.Zero;
				bool flag = Control.ModifierKeys.HasFlag(Keys.Control);
				SVSIF svsif = flag ? (SVSIF.ENSUREVISIBLE | SVSIF.FOCUSED) : (SVSIF.SELECT | SVSIF.DESELECTOTHERS | SVSIF.ENSUREVISIBLE | SVSIF.FOCUSED);
				try
				{
					shellView = this.ShellView;
					if (shellView != null)
					{
						IFolderView folderView = shellView as IFolderView;
						if (folderView != null)
						{
							if (this.VistaLayout)
							{
								int nextItemByKey = this.compatibleView.GetNextItemByKey(key);
								if (nextItemByKey != -1)
								{
									if (flag)
									{
										if (this.compatibleView.IsItemSelected(nextItemByKey))
										{
											svsif |= SVSIF.SELECT;
										}
										folderView.SelectItem(nextItemByKey, svsif);
										PInvoke.InvalidateRect(this.compatibleView.Handle, IntPtr.Zero, true);
									}
									else
									{
										folderView.SelectItem(nextItemByKey, svsif);
										if (key == Keys.Left || key == Keys.Right)
										{
											PInvoke.InvalidateRect(this.compatibleView.Handle, IntPtr.Zero, true);
										}
									}
									return true;
								}
								return false;
							}
							else
							{
								int iItemIndex;
								int num;
								if (folderView.GetFocusedItem(out iItemIndex) != 0 || folderView.ItemCount(SVGIO.ALLVIEW, out num) != 0 || folderView.Item(iItemIndex, out zero) != 0)
								{
									return false;
								}
								if (num > 1)
								{
									FOLDERVIEWMODE folderviewmode = (FOLDERVIEWMODE)0;
									if (folderView.GetCurrentViewMode(ref folderviewmode) == 0 && (key == Keys.Up || key == Keys.Down || folderviewmode == FOLDERVIEWMODE.FVM_ICON || folderviewmode == FOLDERVIEWMODE.FVM_TILE || folderviewmode == FOLDERVIEWMODE.FVM_SMALLICON))
									{
										bool flag2 = key == Keys.Up || key == (QEnvironment.RightToLeft ? Keys.Right : Keys.Left);
										int iItemIndex2 = flag2 ? 0 : (num - 1);
										int num2 = flag2 ? (num - 1) : 0;
										if (folderView.Item(iItemIndex2, out zero2) == 0 && folderView.GetShellFolder(out shellFolder) == 0 && ShellMethods.CompareIDs(zero2, zero, shellFolder))
										{
											if (!flag)
											{
												return folderView.SelectItem(num2, svsif) == 0;
											}
											IFolderView2 folderView2 = folderView as IFolderView2;
											if (folderView2 != null && MCR.SUCCEEDED(folderView2.Item(num2, out zero3)))
											{
												SVSIF svsif2;
												folderView2.GetSelectionState(zero3, out svsif2);
												if (svsif2.HasFlag(SVSIF.SELECT))
												{
													svsif |= SVSIF.SELECT;
												}
												return folderView.SelectItem(num2, svsif) == 0;
											}
										}
									}
								}
							}
						}
					}
				}
				finally
				{
					if (this.ReleaseShellView && shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
					if (shellFolder != null)
					{
						Marshal.ReleaseComObject(shellFolder);
					}
					if (zero != IntPtr.Zero)
					{
						PInvoke.CoTaskMemFree(zero);
					}
					if (zero2 != IntPtr.Zero)
					{
						PInvoke.CoTaskMemFree(zero2);
					}
					if (zero3 != IntPtr.Zero)
					{
						PInvoke.CoTaskMemFree(zero3);
					}
				}
				return false;
			}
			return false;
		}

		protected virtual void OnLeftClick(Message msg)
		{
		}

		protected virtual bool OnMouseWheelWithControlKey(bool fForward)
		{
			return false;
		}

		public unsafe bool DispatchMouseMessage(MSG* m)
		{
			Message message = m->ToMessage();
			int message2 = m->message;
			switch (message2)
			{
			case 512:
			{
				if (message.WParam == this.wParamPreviousMouseMove && message.LParam == this.lParamPreviousMouseMove)
				{
					return false;
				}
				this.wParamPreviousMouseMove = message.WParam;
				this.lParamPreviousMouseMove = message.LParam;
				if (!(PInvoke.GetCapture() == IntPtr.Zero))
				{
					return false;
				}
				Point point = MCR.GET_POINT_LPARAM(message.LParam);
				PInvoke.MapWindowPoints(message.HWnd, IntPtr.Zero, ref point, 1);
				if (this.rctUIItemHover.Contains(point))
				{
					return false;
				}
				bool flag = PInvoke.GetForegroundWindow() == this.ExplorerHandle;
				bool flag2 = PreviewTip.IsEnabled && (Config.Bool(Scts.PreviewForInactiveWindow) || flag);
				bool flag3 = Config.Get(Scts.SubDirTip) > 0 && (Config.Bool(Scts.SubDirTipForInactiveWindow) || flag);
				bool flag4 = !Config.Bool(Scts.NoNameDisplayTipForDetailView);
				if (!flag2 && !flag3 && !flag4)
				{
					return false;
				}
				try
				{
					QHitTestInfo qhitTestInfo = new QHitTestInfo(message.HWnd, this.ViewMode, point, flag4, false, this.VistaLayout);
					if (QUIAutomation.HitTestOnView(qhitTestInfo))
					{
						if (!qhitTestInfo.UIItemBounds.Contains(Control.MousePosition) && qhitTestInfo.index > -1)
						{
							if (qhitTestInfo.index != this.previewDelayer.Index)
							{
								this.HidePreviewTip(false);
							}
							if (qhitTestInfo.index != this.subDirIndex)
							{
								this.HideSubDirTip(false, false, false);
							}
							this.HideNameDisplayTip();
						}
						else
						{
							this.rctUIItemHover = qhitTestInfo.UIItemBounds;
							if (flag4 && (qhitTestInfo.fvm == FOLDERVIEWMODE.FVM_DETAILS || (this.VistaLayout && qhitTestInfo.fvm == FOLDERVIEWMODE.FVM_LIST)))
							{
								if (!string.IsNullOrEmpty(qhitTestInfo.DisplayText))
								{
									this.ShowNameDisplayTip(qhitTestInfo);
								}
								else
								{
									this.HideNameDisplayTip();
								}
							}
							if (flag2)
							{
								if (!Config.Bool(Scts.PreviewWithShiftKeyDown) ^ (int)((long)message.WParam) == 4)
								{
									if (qhitTestInfo.index > -1 && this.ShowPreviewTip(qhitTestInfo, false, false))
									{
										if (string.IsNullOrEmpty(qhitTestInfo.Path) || !qhitTestInfo.Path.EndsWith(".QTTabGroup", StringComparison.OrdinalIgnoreCase))
										{
											return false;
										}
									}
									else
									{
										this.HidePreviewTip(false);
									}
								}
								else
								{
									this.HidePreviewTip(false);
								}
							}
							if (flag3)
							{
								if (Config.Get(Scts.SubDirTip) == 1 ^ (int)((long)message.WParam) == 4)
								{
									if (this.subDirIndex == qhitTestInfo.index)
									{
										return false;
									}
									this.subDirIndex = qhitTestInfo.index;
									if (qhitTestInfo.index > -1)
									{
										if (this.ShowSubDirTip(qhitTestInfo.index, qhitTestInfo.pnt, true, false))
										{
											return false;
										}
										this.subDirIndex = -1;
									}
								}
								this.HideSubDirTip(false, false, false);
							}
						}
					}
					return false;
				}
				finally
				{
					if (this.fTrackMouseEvent_Leave && (PreviewTip.IsVisibleFor(this.PreviewIDWindow) || (this.subDirTip != null && this.subDirTip.Visible)))
					{
						this.TrackListViewMouseLeave();
					}
				}
				break;
			}
			case 513:
				if (QEnvironment.SingleClickMode)
				{
					this.SuppressMouseUpAfterDoubleClickOnSingleClickMode = false;
				}
				this.OnLeftClick(message);
				if (this.VistaLayout)
				{
					this.compatibleView.HideFocus(true);
					return false;
				}
				return false;
			case 514:
			case 518:
			case 519:
			case 521:
				return false;
			case 515:
				if (this.timerSelectionChanged != null)
				{
					this.timerSelectionChanged.Enabled = false;
				}
				if (QEnvironment.SingleClickMode)
				{
					this.SuppressMouseUpAfterDoubleClickOnSingleClickMode = true;
				}
				if (this.CustomViewEvent != null)
				{
					PInvoke.ReleaseCapture();
					CustomViewEventArgs customViewEventArgs = new CustomViewEventArgs
					{
						Kind = CustomViewEventKind.ViewDoubleClicked,
						Message = message
					};
					this.CustomViewEvent(this, customViewEventArgs);
					return customViewEventArgs.Handled;
				}
				return false;
			case 516:
				this.MouseRightButtonPressed = true;
				return false;
			case 517:
				this.MouseRightButtonPressed = false;
				return false;
			case 520:
				if (this.timerSelectionChanged != null)
				{
					this.timerSelectionChanged.Enabled = false;
				}
				if (this.CustomViewEvent != null)
				{
					PInvoke.ReleaseCapture();
					CustomViewEventArgs customViewEventArgs2 = new CustomViewEventArgs
					{
						Kind = CustomViewEventKind.ViewMiddleClicked,
						Message = message
					};
					this.CustomViewEvent(this, customViewEventArgs2);
					return customViewEventArgs2.Handled;
				}
				return false;
			case 522:
				this.HideSubDirTip(true, true, false);
				this.HideNameDisplayTip();
				if ((MCR.LOWORD(message.WParam) & 8) != 0 && this.OnMouseWheelWithControlKey(MCR.HIWORD(message.WParam) >= 0))
				{
					return true;
				}
				if (Config.Bool(Scts.ViewHorizontalScroll) && (MCR.LOWORD(message.WParam) & 4) != 0)
				{
					this.Scroll(MCR.HIWORD(message.WParam) < 0, false);
					return true;
				}
				return false;
			case 523:
				if (this.CustomViewEvent != null)
				{
					CustomViewEventArgs customViewEventArgs3 = new CustomViewEventArgs
					{
						Kind = CustomViewEventKind.XButtonDown
					};
					this.CustomViewEvent(this, customViewEventArgs3);
					return customViewEventArgs3.Handled;
				}
				return false;
			case 524:
				if (this.CustomViewEvent != null)
				{
					CustomViewEventArgs customViewEventArgs4 = new CustomViewEventArgs
					{
						Kind = CustomViewEventKind.XButtonUp
					};
					this.CustomViewEvent(this, customViewEventArgs4);
					return customViewEventArgs4.Handled;
				}
				return true;
			default:
				if (message2 != 675)
				{
					return false;
				}
				break;
			}
			this.fTrackMouseEvent_Leave = true;
			if (PreviewTip.IsVisibleFor(this.PreviewIDWindow) && !PreviewTip.IsByKey(this.PreviewIDWindow))
			{
				this.HidePreviewTip(false);
				this.rctUIItemHover = Rectangle.Empty;
			}
			if (this.subDirTip != null && !this.subDirTip.GetMenuIsVisible(SubFolderTipSource.FolderView) && !this.subDirTip.MouseIsOnThis())
			{
				this.HideSubDirTip(false, false, false);
				this.rctUIItemHover = Rectangle.Empty;
			}
			else if (!this.MouseIsOnGhost() || (this.subDirTip != null && this.subDirTip.MouseIsOnThis()))
			{
				this.rctUIItemHover = Rectangle.Empty;
				this.HideGhostTip();
			}
			this.HideNameDisplayTip();
			return false;
		}

		public static void HandleUIStateMessages(ref Message msg)
		{
			if (!Config.Bool(Scts.NoOriginalFocusRectangle))
			{
				int l = MCR.LOWORD(msg.WParam);
				int num = MCR.HIWORD(msg.WParam);
				switch (l)
				{
				case 1:
					msg.WParam = MCR.MAKEWPARAM(l, (num | 1) & -5);
					break;
				case 2:
					msg.WParam = MCR.MAKEWPARAM(l, (num & -2) | 4);
					return;
				case 3:
					msg.WParam = MCR.MAKEWPARAM(l, num & -2);
					return;
				default:
					return;
				}
			}
		}

		public void Dispose()
		{
			this.Dispose(true);
		}

		protected virtual void Dispose(bool disposing)
		{
			if (this.components != null)
			{
				this.components.Dispose();
				this.components = null;
			}
			this.compatibleView.Uninitialize();
			if (this.listViewWindowSubclass != null)
			{
				this.listViewWindowSubclass.ReleaseHandle();
				this.listViewWindowSubclass = null;
			}
			if (this.shellViewWindowSubclass != null)
			{
				this.shellViewWindowSubclass.ReleaseHandle();
				this.shellViewWindowSubclass = null;
			}
			if (this.headerWindowSubclass != null)
			{
				this.headerWindowSubclass.ReleaseHandle();
				this.headerWindowSubclass = null;
			}
			this.UnsubclassControlPanel();
			if (this.subDirTip != null)
			{
				this.subDirTip.Dispose();
				this.subDirTip = null;
			}
			if (this.ghostTip != null)
			{
				this.ghostTip.Dispose();
				this.ghostTip = null;
			}
			if (this.nameDisplayTip != null)
			{
				this.nameDisplayTip.Dispose();
				this.nameDisplayTip = null;
			}
			if (this.previewDelayer != null)
			{
				this.previewDelayer.Dispose();
			}
			this.ShellBrowser = null;
			this.ClearFilter();
		}

		public TargetView TargetView { get; set; }

		public virtual IShellBrowser ShellBrowser { get; protected set; }

		public virtual IShellView ShellView { get; protected set; }

		public IntPtr ListViewHandle { get; protected set; }

		public IntPtr ShellViewHandle { get; protected set; }

		public IntPtr ShellTabWindowHandle
		{
			get
			{
				IntPtr result;
				this.ShellBrowser.GetWindow(out result);
				return result;
			}
		}

		public IntPtr ExplorerHandle { get; protected set; }

		public IntPtr ColumnHeaderHandle
		{
			get
			{
				return PInvoke.SendMessage(this.ListViewHandle, 4127, 0, 0);
			}
		}

		public bool VistaLayout { get; protected set; }

		public abstract bool ReleaseShellView { get; }

		public virtual ItemIDList ItemIDList
		{
			get
			{
				ItemIDList result;
				using (ShellItem shellItem = this.ShellItem)
				{
					result = (ItemIDList)shellItem.IDL;
				}
				return result;
			}
		}

		public string Path
		{
			get
			{
				string path;
				using (ShellItem shellItem = this.ShellItem)
				{
					path = shellItem.Path;
				}
				return path;
			}
		}

		public virtual ShellItem ShellItem
		{
			get
			{
				return new ShellItem(this.GetCurrentFolder(), true);
			}
		}

		public PerceivedType ViewPerceivedType
		{
			get
			{
				using (ShellItem shellItem = this.ShellItem)
				{
					if (shellItem.Available)
					{
						object obj = null;
						try
						{
							if (PInvoke.SHGetPropertyStoreFromIDList(shellItem, 0, COMGUIDS.IID_IPropertyStore, out obj) == 0)
							{
								IPropertyStore propertyStore = obj as IPropertyStore;
								if (propertyStore != null)
								{
									PROPERTYKEY propertykey = new PROPERTYKEY
									{
										fmtid = COMGUIDS.FMTID_ShellDetails,
										pid = 9
									};
									PROPVARIANT propvariant;
									if (propertyStore.GetValue(ref propertykey, out propvariant) == 0 && propvariant.vt == 3)
									{
										PerceivedType intVal = (PerceivedType)propvariant.intVal;
										PInvoke.PropVariantClear(ref propvariant);
										return intVal;
									}
								}
							}
						}
						finally
						{
							if (obj != null)
							{
								Marshal.ReleaseComObject(obj);
							}
						}
					}
				}
				return PerceivedType.Unknown;
			}
		}

		public FOLDERVIEWMODE ViewMode
		{
			get
			{
				IShellView shellView = this.ShellView;
				if (shellView != null)
				{
					try
					{
						FOLDERSETTINGS foldersettings = default(FOLDERSETTINGS);
						shellView.GetCurrentInfo(ref foldersettings);
						return foldersettings.ViewMode;
					}
					finally
					{
						if (this.ReleaseShellView)
						{
							Marshal.ReleaseComObject(shellView);
						}
					}
					return (FOLDERVIEWMODE)0;
				}
				return (FOLDERVIEWMODE)0;
			}
			set
			{
				IShellView shellView = this.ShellView;
				if (shellView != null)
				{
					try
					{
						IFolderView folderView = shellView as IFolderView;
						if (folderView != null)
						{
							folderView.SetCurrentViewMode(value);
						}
					}
					finally
					{
						if (this.ReleaseShellView)
						{
							Marshal.ReleaseComObject(shellView);
						}
					}
				}
			}
		}

		public bool SuppressMouseUpAfterDoubleClickOnSingleClickMode { get; set; }

		public void StopSelectionChangeTimer()
		{
			if (this.timerSelectionChanged != null)
			{
				this.timerSelectionChanged.Enabled = false;
			}
		}

		public bool Navigating { get; set; }

		public bool Renaming
		{
			get
			{
				if (this.VistaLayout)
				{
					return IntPtr.Zero != PInvoke.SendMessage(this.ListViewHandle, 4120, IntPtr.Zero, IntPtr.Zero);
				}
				IntPtr focus = PInvoke.GetFocus();
				return "Edit" == PInvoke.GetClassName(focus) && "SHELLDLL_DefView" == PInvoke.GetClassName(PInvoke.GetWindowLongPtr(PInvoke.GetWindowLongPtr(PInvoke.GetWindowLongPtr(focus, GWL.HWNDPARENT), GWL.HWNDPARENT), GWL.HWNDPARENT));
			}
		}

		public Rectangle Bounds
		{
			get
			{
				return PInvoke.GetWindowRect(this.ListViewHandle);
			}
		}

		public abstract NavigationPane NavigationPane { get; }

		public CompatibleView CompatibleView
		{
			get
			{
				return this.compatibleView;
			}
		}

		public abstract int BrowseTo(IntPtr pidl, bool fRelative = false, bool fNoSound = false, bool fNoFocus = false);

		public abstract int BrowseTo(ShellItem shellItem, SBSP flags = SBSP.SAMEBROWSER);

		public void Refresh()
		{
			IShellView shellView = this.ShellView;
			if (shellView != null)
			{
				try
				{
					shellView.Refresh();
					if (this.CustomViewEvent != null)
					{
						this.CustomViewEvent(this, new CustomViewEventArgs
						{
							Kind = CustomViewEventKind.BrowserRefresh
						});
					}
				}
				finally
				{
					if (this.ReleaseShellView)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
			}
		}

		public void Sort(string strColumn, int direction = 0)
		{
			IShellView shellView = this.ShellView;
			try
			{
				shellView.Sort(strColumn, direction);
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
		}

		public string GetSortString(int nameType)
		{
			if (nameType < 0 || 2 < nameType)
			{
				return null;
			}
			IShellView shellView = this.ShellView;
			string sortString;
			try
			{
				sortString = shellView.GetSortString(nameType);
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return sortString;
		}

		public int GetSortDirection()
		{
			IShellView shellView = this.ShellView;
			try
			{
				IFolderView2 folderView = shellView as IFolderView2;
				SORTCOLUMN[] array;
				if (folderView != null && MCR.SUCCEEDED(folderView.GetSortColumns(out array)) && array.Length != 0)
				{
					return (int)array[0].direction;
				}
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return 0;
		}

		public bool Scroll(bool fForward = true, bool fVertical = true)
		{
			if (this.VistaLayout)
			{
				return this.compatibleView.Scroll(fForward, fVertical);
			}
			return this.sevenView_Scroll(fForward, fVertical);
		}

		protected abstract void SetView(QFolderViewMode viewMode);

		public QFolderViewMode ExactViewMode
		{
			get
			{
				if (!this.VistaLayout)
				{
					return QUIAutomation.GetExactViewMode(this.ListViewHandle);
				}
				return this.compatibleView.ExactView;
			}
			set
			{
				this.SetView(value);
			}
		}

		public abstract void InvokeMenuCommand(ExplorerMenuCommand command);

		public void PasteIntoSelection()
		{
			if (ShellMethods.ClipboardContainsFileDropList(true, true))
			{
				IShellView shellView = this.ShellView;
				try
				{
					List<ShellItem> selection = shellView.GetSelection();
					if (selection.Count > 0)
					{
						FileOperationSound.Play(OperationSound.Paste, false, false);
						ShellUtils.PasteInto(from si in selection
						where si.Available
						select si.PIDL, this.ExplorerHandle);
						selection.ForEach(delegate(ShellItem si)
						{
							si.Dispose();
						});
					}
				}
				finally
				{
					if (this.ReleaseShellView && shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
			}
		}

		public bool SelectAboveCursor(bool fAbove = true)
		{
			IShellView shellView = this.ShellView;
			if (shellView != null)
			{
				try
				{
					IFolderView folderView = shellView as IFolderView;
					if (folderView != null)
					{
						IShellFolderView shellFolderView = shellView as IShellFolderView;
						if (shellFolderView != null)
						{
							shellFolderView.SetRedraw(false);
						}
						try
						{
							int num;
							int num2;
							if (MCR.SUCCEEDED(folderView.GetFocusedItem(out num)) && MCR.SUCCEEDED(folderView.ItemCount(SVGIO.ALLVIEW, out num2)))
							{
								if (fAbove)
								{
									bool flag = true;
									for (int i = 0; i < num + 1; i++)
									{
										folderView.SelectItem(i, ((num == i) ? SVSIF.FOCUSED : SVSIF.DESELECT) | (flag ? SVSIF.DESELECTOTHERS : SVSIF.DESELECT) | SVSIF.SELECT);
										flag = false;
									}
								}
								else
								{
									for (int j = num; j < num2; j++)
									{
										folderView.SelectItem(j, ((num == j) ? (SVSIF.DESELECTOTHERS | SVSIF.FOCUSED) : SVSIF.DESELECT) | SVSIF.SELECT);
									}
								}
								return true;
							}
						}
						finally
						{
							if (shellFolderView != null)
							{
								shellFolderView.SetRedraw(true);
							}
						}
					}
				}
				finally
				{
					if (this.ReleaseShellView)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
				return false;
			}
			return false;
		}

		public void Invalidate()
		{
			if (this.VistaLayout)
			{
				this.compatibleView.Invalidate();
				return;
			}
			PInvoke.InvalidateRect(this.ListViewHandle, IntPtr.Zero, true);
		}

		public void SelectItem(int index, SVSIF flags)
		{
			IShellView shellView = this.ShellView;
			try
			{
				IFolderView folderView = shellView as IFolderView;
				if (folderView != null)
				{
					int num;
					if (index == -1 && folderView.ItemCount(SVGIO.ALLVIEW, out num) == 0)
					{
						index = num - 1;
					}
					folderView.SelectItem(index, flags);
				}
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
		}

		public void SelectItem(IntPtr pidl, SVSIF flags)
		{
			IShellView shellView = this.ShellView;
			try
			{
				IntPtr pidlItem = PInvoke.ILFindLastID(pidl);
				shellView.SelectItem(pidlItem, flags);
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
		}

		public bool OnTabKeyWhileRenaming(IntPtr hwndEdit, bool fShift)
		{
			if (this.VistaLayout && hwndEdit == this.compatibleView.EditControlWindow)
			{
				int firstSelectedIndex = this.compatibleView.FirstSelectedIndex;
				int itemCount = this.compatibleView.ItemCount;
				if (itemCount < 2)
				{
					return true;
				}
				int iItemIndex = fShift ? ((firstSelectedIndex == 0) ? (itemCount - 1) : (firstSelectedIndex - 1)) : ((firstSelectedIndex == itemCount - 1) ? 0 : (firstSelectedIndex + 1));
				IShellView shellView = this.ShellView;
				try
				{
					IFolderView folderView = shellView as IFolderView;
					if (folderView != null)
					{
						IntPtr intPtr;
						folderView.Item(iItemIndex, out intPtr);
						PInvoke.SendMessage(this.compatibleView.Handle, 4214, -1, 0);
						if (fShift)
						{
							PInvoke.SetFocus(this.compatibleView.Handle);
							Application.DoEvents();
						}
						if (intPtr != IntPtr.Zero)
						{
							shellView.SelectItem(intPtr, (SVSIF)31);
							PInvoke.CoTaskMemFree(intPtr);
							return true;
						}
					}
				}
				finally
				{
					if (this.ReleaseShellView && shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
				return false;
			}
			return false;
		}

		public void Paste(OperationLogger.LogSite site)
		{
			using (ShellItem shellItem = this.ShellItem)
			{
				ShellFileOperation.PasteTo(shellItem, site, delegate(FileOperationVerb verb, int flags, int hresult, bool fFirst, IShellItem psiOld, IShellItem psiNew, object operationData)
				{
					using (ShellItem shellItem2 = new ShellItem(psiNew.GetIDList(), true))
					{
						PInvoke.SendMessage(this.ListViewHandle, RegisteredMessage.SelectItem, shellItem2, (IntPtr)(fFirst ? 21 : 1));
					}
				});
			}
		}

		public int IconSizeInPixel
		{
			get
			{
				IShellView shellView = this.ShellView;
				try
				{
					IFolderView2 folderView = shellView as IFolderView2;
					FOLDERVIEWMODE folderviewmode;
					int result;
					if (folderView != null && MCR.SUCCEEDED(folderView.GetViewModeAndIconSize(out folderviewmode, out result)))
					{
						return result;
					}
				}
				finally
				{
					if (this.ReleaseShellView && shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
				return 0;
			}
			set
			{
				if (16 <= value && value <= 256)
				{
					IShellView shellView = this.ShellView;
					try
					{
						IFolderView2 folderView = shellView as IFolderView2;
						FOLDERVIEWMODE uViewMode;
						int num;
						if (folderView != null && MCR.SUCCEEDED(folderView.GetViewModeAndIconSize(out uViewMode, out num)) && num != value)
						{
							folderView.SetViewModeAndIconSize(uViewMode, value);
							PInvoke.RedrawWindow(this.ListViewHandle, IntPtr.Zero, IntPtr.Zero, RDW.INVALIDATE | RDW.ERASE | RDW.ALLCHILDREN | RDW.FRAME);
						}
					}
					finally
					{
						if (this.ReleaseShellView && shellView != null)
						{
							Marshal.ReleaseComObject(shellView);
						}
					}
				}
			}
		}

		public int GetColumnWidth(string strColumn)
		{
			IShellView shellView = this.ShellView;
			int columnWidth;
			try
			{
				columnWidth = shellView.GetColumnWidth(strColumn);
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return columnWidth;
		}

		public void SetColumnWidth(string strColumn, int width)
		{
			IShellView shellView = this.ShellView;
			try
			{
				shellView.SetColumnWidth(strColumn, width);
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
		}

		protected abstract bool Browsable(ViewSyncAction action);

		public void Filter(Func<IShellFolder, IntPtr, bool> filter, string strFilter)
		{
			this.FilterString = strFilter;
			IShellView shellView = this.ShellView;
			IShellFolder shellFolder = null;
			try
			{
				if (shellView != null)
				{
					IFolderView folderView = shellView as IFolderView;
					IShellFolderView shellFolderView = shellView as IShellFolderView;
					if (folderView != null && shellFolderView != null)
					{
						int num;
						folderView.ItemCount(SVGIO.ALLVIEW, out num);
						if (folderView.GetShellFolder(out shellFolder) == 0)
						{
							this.HideTipWindows();
							this.fNowFiltering = true;
							shellFolderView.SetRedraw(false);
							try
							{
								List<IntPtr> list = new List<IntPtr>();
								for (int i = 0; i < num; i++)
								{
									IntPtr intPtr;
									if (folderView.Item(i, out intPtr) == 0)
									{
										if (filter(shellFolder, intPtr))
										{
											PInvoke.CoTaskMemFree(intPtr);
										}
										else
										{
											list.Add(intPtr);
											int num2;
											if (shellFolderView.RemoveObject(intPtr, out num2) == 0)
											{
												num--;
												i--;
											}
										}
									}
								}
								int num3 = this.pidlsFiltered.Count;
								for (int j = 0; j < num3; j++)
								{
									IntPtr intPtr2 = this.pidlsFiltered[j];
									if (filter(shellFolder, intPtr2))
									{
										this.pidlsFiltered.RemoveAt(j);
										num3--;
										j--;
										int num4;
										shellFolderView.AddObject(intPtr2, out num4);
										PInvoke.CoTaskMemFree(intPtr2);
									}
								}
								this.pidlsFiltered.AddRange(list);
							}
							finally
							{
								this.fNowFiltering = false;
								shellFolderView.SetRedraw(true);
							}
						}
					}
				}
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
			}
		}

		public bool Filtered
		{
			get
			{
				return this.pidlsFiltered.Count > 0;
			}
		}

		public void ClearFilter()
		{
			this.pidlsFiltered.FreePidls();
			this.pidlsFiltered.Clear();
			this.FilterString = null;
		}

		public string FilterString { get; set; }

		public ViewSynchronizationLevel SyncLevel { get; set; }

		public bool Sync(ShellItem si, ViewSyncAction action)
		{
			string displayName = si.DisplayName;
			bool result = true;
			IShellView shellView = this.ShellView;
			try
			{
				IFolderView folderView = shellView as IFolderView;
				if (folderView != null)
				{
					IShellFolder shellFolder = null;
					try
					{
						switch (action)
						{
						case ViewSyncAction.Navigation:
							if (MCR.SUCCEEDED(folderView.GetShellFolder(out shellFolder)))
							{
								IntPtr intPtr;
								if (shellFolder.ParseDisplayName(IntPtr.Zero, null, displayName, IntPtr.Zero, out intPtr, IntPtr.Zero) == 0 && intPtr != IntPtr.Zero)
								{
									this.BrowseTo(intPtr, true, true, true);
									Marshal.FreeCoTaskMem(intPtr);
									break;
								}
								IShellItemArray shellItemArray = null;
								bool flag = false;
								try
								{
									if (MCR.SUCCEEDED(folderView.GetShellItemArray(SVGIO.BACKGROUND, out shellItemArray)))
									{
										foreach (IntPtr pidl in shellItemArray.Items())
										{
											using (ShellItem shellItem = new ShellItem(pidl, true))
											{
												if (string.Equals(displayName, shellItem.DisplayName, StringComparison.OrdinalIgnoreCase))
												{
													this.BrowseTo(shellItem, false, true, true);
													flag = true;
													break;
												}
											}
										}
									}
								}
								finally
								{
									if (shellItemArray != null)
									{
										Marshal.ReleaseComObject(shellItemArray);
									}
								}
								if (flag)
								{
									break;
								}
								string path = si.Path;
								if (PathString.IsDrive(path) || PathString.IsNamespace(path))
								{
									this.BrowseTo(si, false, true, true);
									break;
								}
							}
							this.OnNavigationFailed(si, 0, null, null);
							result = false;
							break;
						case ViewSyncAction.GoingBack:
						case ViewSyncAction.GoingForward:
							if (this.CustomViewEvent != null)
							{
								if (this.Browsable(action))
								{
									this.CustomViewEvent(this, new CustomViewEventArgs
									{
										Kind = ((action == ViewSyncAction.GoingBack) ? CustomViewEventKind.BrowsingBackPending : CustomViewEventKind.BrowsingForwardPending)
									});
								}
								else
								{
									result = false;
								}
							}
							break;
						case ViewSyncAction.GoingUp:
							this.ShellBrowser.BrowseObject(IntPtr.Zero, SBSP.SAMEBROWSER | SBSP.PARENT | SBSP.ACTIVATE_NOFOCUS | SBSP.PLAYNOSOUND | SBSP.NOAUTOSELECT);
							break;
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
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return result;
		}

		unsafe void TriggerSyncScrollIn7View()
		{
			if (this.Scrolled != null)
			{
				IntPtr intPtr = this.Get7ScrollBar(this.ViewMode != FOLDERVIEWMODE.FVM_LIST);
				if (intPtr != IntPtr.Zero)
				{
					SCROLLINFO* ptr = stackalloc SCROLLINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(SCROLLINFO))];
					ptr->cbSize = sizeof(SCROLLINFO);
					ptr->fMask = 7;
					if (PInvoke.GetScrollInfo(intPtr, 2, ptr))
					{
						if (this.scrollPosition != ptr->nPos && !this.scrollPosSynchronizing)
						{
							int num = ptr->nMax - ptr->nMin - ptr->nPage + 1;
							if (num != 0)
							{
								double ratio = (double)ptr->nPos / (double)num;
								this.Scrolled(this, new ViewScrollEventArgs(ptr->nPos, ratio));
							}
						}
						this.scrollPosition = ptr->nPos;
						this.scrollPosSynchronizing = false;
					}
				}
			}
		}

		void TriggerSyncScrollInCompatibleView()
		{
			if (this.Scrolled != null)
			{
				int num = this.compatibleView.ScrollPosition;
				double scrollRatio = this.compatibleView.ScrollRatio;
				if (this.scrollPosition != num && !this.scrollPosSynchronizing)
				{
					this.Scrolled(this, new ViewScrollEventArgs(num, scrollRatio));
				}
				this.scrollPosition = num;
				this.scrollPosSynchronizing = false;
			}
		}

		public unsafe void SyncScroll(ViewScrollEventArgs e)
		{
			this.scrollPosSynchronizing = true;
			if (this.VistaLayout)
			{
				RECT* ptr = stackalloc RECT[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(RECT))];
				PInvoke.SendMessage(this.ListViewHandle, 4130, null, (void*)ptr);
				if (this.compatibleView.View != ListViewMode.List)
				{
					int num = (int)((double)(ptr->Height - this.compatibleView.Height) * e.Ratio);
					PInvoke.SendMessage(this.ListViewHandle, 4116, 0, num - this.compatibleView.ScrollPosition);
					return;
				}
				int num2 = (int)PInvoke.SendMessage(this.ListViewHandle, 4125, 0, 0);
				if (num2 > 0)
				{
					int num3 = (int)((double)(ptr->Width / num2) * e.Ratio);
					PInvoke.SendMessage(this.ListViewHandle, 4116, (num3 - this.compatibleView.ScrollPosition) * num2, 0);
					return;
				}
			}
			else
			{
				bool fVertical = this.ViewMode != FOLDERVIEWMODE.FVM_LIST;
				IntPtr intPtr = this.Get7ScrollBar(fVertical);
				if (intPtr != IntPtr.Zero)
				{
					SCROLLINFO* ptr2 = stackalloc SCROLLINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(SCROLLINFO))];
					ptr2->cbSize = sizeof(SCROLLINFO);
					ptr2->fMask = 7;
					int num4 = e.NewValue;
					if (PInvoke.GetScrollInfo(intPtr, 2, ptr2))
					{
						num4 = (int)((double)(ptr2->nMax - ptr2->nMin - ptr2->nPage) * e.Ratio);
					}
					ptr2->nPos = num4;
					ptr2->fMask = 4;
					PInvoke.SetScrollInfo(intPtr, 2, ptr2, true);
					IntPtr scrollBarParent = this.GetScrollBarParent(fVertical);
					PInvoke.SendMessage(scrollBarParent, 277, MCR.MAKELPARAM(5, num4), intPtr);
					PInvoke.SendMessage(scrollBarParent, 277, MCR.MAKELPARAM(4, num4), intPtr);
					PInvoke.SendMessage(scrollBarParent, 277, MCR.MAKELPARAM(8, 0), intPtr);
				}
			}
		}

		void OnCompatibleViewEndScroll()
		{
			this.TriggerSyncScrollInCompatibleView();
		}

		void OnCompatibleViewItemChanged()
		{
			this.TriggerSyncScrollInCompatibleView();
		}

		unsafe bool sevenView_Scroll(bool fForward, bool fVertical)
		{
			IntPtr scrollBarParent = this.GetScrollBarParent(fVertical);
			if (scrollBarParent != IntPtr.Zero && PInvoke.IsWindowVisible(scrollBarParent))
			{
				for (int i = 0; i < SystemInformation.MouseWheelScrollLines; i++)
				{
					PInvoke.SendMessage(scrollBarParent, fVertical ? 277 : 276, fForward ? 1 : 0, 0);
				}
				IntPtr intPtr = this.Get7ScrollBar(fVertical);
				if (intPtr != IntPtr.Zero)
				{
					SCROLLINFO* ptr = stackalloc SCROLLINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(SCROLLINFO))];
					ptr->cbSize = sizeof(SCROLLINFO);
					ptr->fMask = 7;
					if (PInvoke.GetScrollInfo(intPtr, 2, ptr))
					{
						if (fForward)
						{
							return ptr->nPos + ptr->nPage < ptr->nMax;
						}
						return ptr->nPos != 0;
					}
				}
			}
			return false;
		}

		IntPtr GetScrollBarParent(bool fVertical)
		{
			IntPtr result = IntPtr.Zero;
			IntPtr intPtr = PInvoke.FindWindowEx(this.ListViewHandle, IntPtr.Zero, "CtrlNotifySink", null);
			if (intPtr != IntPtr.Zero)
			{
				Rectangle windowRect = PInvoke.GetWindowRect(intPtr);
				if (fVertical ? (windowRect.Width < windowRect.Height) : (windowRect.Width > windowRect.Height))
				{
					result = intPtr;
				}
				else
				{
					intPtr = PInvoke.FindWindowEx(this.ListViewHandle, intPtr, "CtrlNotifySink", null);
					windowRect = PInvoke.GetWindowRect(intPtr);
					if (fVertical ? (windowRect.Width < windowRect.Height) : (windowRect.Width > windowRect.Height))
					{
						result = intPtr;
					}
				}
			}
			return result;
		}

		IntPtr Get7ScrollBar(bool fVertical)
		{
			IntPtr scrollBarParent = this.GetScrollBarParent(fVertical);
			if (scrollBarParent != IntPtr.Zero)
			{
				return PInvoke.FindWindowEx(scrollBarParent, IntPtr.Zero, "ScrollBar", null);
			}
			return IntPtr.Zero;
		}

		public void Focus()
		{
			PInvoke.SetFocus(this.ListViewHandle);
		}

		public void MoveFocusToNextItem()
		{
			this.compatibleView.MoveFocusToNextItem();
		}

		public abstract bool Focused { get; }

		public bool ViewControlFocused
		{
			get
			{
				if (!this.VistaLayout)
				{
					return PInvoke.GetFocus() == this.ListViewHandle;
				}
				return this.compatibleView.Focused;
			}
		}

		public virtual void OnFocusChanged(bool fGotFocus, IntPtr hwnd)
		{
			ExplorerManager.ThreadInstance.ViewFocusChanged(fGotFocus, hwnd, this.TargetView);
		}

		public bool CopySelectionTo(CustomViewBase viewTarget, FileOperationVerb verb)
		{
			bool result;
			using (ShellItem shellItem = viewTarget.ShellItem)
			{
				result = ShellFileOperation.CopySelection(this.ShellBrowser, shellItem, verb);
			}
			return result;
		}

		public void UpdateRecentFileFromSelection()
		{
			if (!Control.ModifierKeys.HasFlag(Keys.Alt))
			{
				IList<byte[]> selectionIDL = this.GetSelectionIDL(true);
				if (selectionIDL.Count > 0)
				{
					foreach (byte[] idl in selectionIDL)
					{
						using (ShellItem shellItem = new ShellItem(idl, false))
						{
							if (shellItem.IsFolder)
							{
								return;
							}
						}
					}
					RecentFileManager.UpdateRecentFileLog(selectionIDL);
				}
			}
		}

		Tuple<int, int, int> GetColors()
		{
			IShellView shellView = this.ShellView;
			try
			{
				if (shellView != null)
				{
					IVisualProperties visualProperties = shellView as IVisualProperties;
					if (visualProperties != null)
					{
						int item;
						visualProperties.GetColor(VPCOLORFLAGS.VPCF_BACKGROUND, out item);
						int item2;
						visualProperties.GetColor(VPCOLORFLAGS.VPCF_SORTCOLUMN, out item2);
						int item3;
						visualProperties.GetColor(VPCOLORFLAGS.VPCF_TEXT, out item3);
						return Tuple.Create<int, int, int>(item, item2, item3);
					}
				}
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return null;
		}

		bool SetColors(int colorBack, int colorSortColumn, int colorFore)
		{
			if (ViewColorManager.IsValidColor(colorBack) || ViewColorManager.IsValidColor(colorSortColumn) || ViewColorManager.IsValidColor(colorFore))
			{
				IShellView shellView = this.ShellView;
				try
				{
					if (shellView != null)
					{
						IVisualProperties visualProperties = shellView as IVisualProperties;
						if (visualProperties != null)
						{
							if (ViewColorManager.IsValidColor(colorBack))
							{
								visualProperties.SetColor(VPCOLORFLAGS.VPCF_BACKGROUND, colorBack);
							}
							if (ViewColorManager.IsValidColor(colorSortColumn))
							{
								visualProperties.SetColor(VPCOLORFLAGS.VPCF_SORTCOLUMN, colorSortColumn);
							}
							if (ViewColorManager.IsValidColor(colorFore))
							{
								visualProperties.SetColor(VPCOLORFLAGS.VPCF_TEXT, colorFore);
							}
							return true;
						}
					}
				}
				finally
				{
					if (this.ReleaseShellView && shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
				return false;
			}
			return false;
		}

		bool UpdateColors(bool fFocus, bool fForce = true)
		{
			int num = fFocus ? Config.ListViewFocusedBackColor : Config.ListViewBackColor;
			int num2 = fFocus ? Config.ListViewFocusedForeColor : Config.ListViewForeColor;
			int num3 = (this.VistaLayout && ViewColorManager.IsValidColor(Config.ListViewSortColumnColor)) ? Config.ListViewSortColumnColor : -1;
			if (this.VistaLayout && QEnvironment.InNightMode)
			{
				if (!ViewColorManager.IsValidColor(num))
				{
					num = ColorTranslator.ToWin32(ShellColors.ViewBack);
				}
				if (!ViewColorManager.IsValidColor(num2))
				{
					num2 = ColorTranslator.ToWin32(ShellColors.Text);
				}
				if (!ViewColorManager.IsValidColor(Config.ListViewSortColumnColor))
				{
					num3 = ColorTranslator.ToWin32(ShellColors.Light);
				}
			}
			if (!fForce)
			{
				Tuple<int, int, int> colors = this.GetColors();
				if (colors != null && (!ViewColorManager.IsValidColor(num) || num == colors.Item1) && (!ViewColorManager.IsValidColor(num3) || num3 == colors.Item2) && (!ViewColorManager.IsValidColor(num2) || num2 == colors.Item3))
				{
					return false;
				}
			}
			return this.SetColors(num, num3, num2);
		}

		public void RefreshColors()
		{
			int colorBack = QEnvironment.LaterThan7 ? 16777215 : 16579836;
			int colorFore = ColorTranslator.ToWin32(SystemColors.WindowText);
			int colorSortColumn = QEnvironment.LaterThan7 ? 16777215 : 16579836;
			if (ViewColorManager.IsBackColorSet)
			{
				colorBack = Config.ListViewBackColor;
			}
			else if (QEnvironment.InNightMode)
			{
				colorBack = ColorTranslator.ToWin32(ShellColors.ViewBack);
			}
			if (ViewColorManager.IsForeColorSet)
			{
				colorFore = Config.ListViewForeColor;
			}
			else if (QEnvironment.InNightMode)
			{
				colorFore = ColorTranslator.ToWin32(ShellColors.Text);
			}
			if (ViewColorManager.IsSortColumnColorSet)
			{
				colorSortColumn = Config.ListViewSortColumnColor;
			}
			this.SetColors(colorBack, colorSortColumn, colorFore);
		}

		protected internal virtual Color BorderColor
		{
			get
			{
				return this.borderColor;
			}
			set
			{
				if (this.borderColor != value)
				{
					this.borderColor = value;
					if (QEnvironment.LaterThan7 && this.VistaLayout)
					{
						this.compatibleView.RedrawWindow();
						return;
					}
					this.Invalidate();
				}
			}
		}

		void DrawBorder(ref Message msg, bool fNonClient)
		{
			IntPtr windowDC = PInvoke.GetWindowDC(msg.HWnd);
			try
			{
				Rectangle windowRect = PInvoke.GetWindowRect(msg.HWnd);
				using (Graphics graphics = Graphics.FromHdcInternal(windowDC))
				{
					using (Pen pen = new Pen(this.BorderColor))
					{
						if (this is DefaultView || this.TargetView == TargetView.Second)
						{
							if (QEnvironment.IsWindows10AndLater)
							{
								if (fNonClient)
								{
									graphics.DrawRectangle(pen, 0, 0, windowRect.Width - 1, windowRect.Height - 1);
									if (QEnvironment.RightToLeft)
									{
										graphics.DrawLine(SystemPens.Window, new Point(0, 1), new Point(0, windowRect.Height - 2));
									}
									else
									{
										graphics.DrawLine(SystemPens.Window, new Point(windowRect.Width - 1, 1), new Point(windowRect.Width - 1, windowRect.Height - 2));
									}
								}
								else
								{
									Point[] array2;
									if (!QEnvironment.RightToLeft)
									{
										Point[] array = new Point[4];
										array[0] = new Point(windowRect.Width - 1, 0);
										array[1] = new Point(0, 0);
										array[2] = new Point(0, windowRect.Height - 1);
										array2 = array;
										array[3] = new Point(windowRect.Width - 1, windowRect.Height - 1);
									}
									else
									{
										Point[] array3 = new Point[4];
										array3[0] = new Point(0, 0);
										array3[1] = new Point(windowRect.Width - 1, 0);
										array3[2] = new Point(windowRect.Width - 1, windowRect.Height - 1);
										array2 = array3;
										array3[3] = new Point(0, windowRect.Height - 1);
									}
									Point[] points = array2;
									graphics.DrawLines(pen, points);
								}
							}
							else if (QEnvironment.RightToLeft)
							{
								graphics.DrawRectangle(pen, 0, 0, windowRect.Width - 1, windowRect.Height - 1);
							}
							else
							{
								graphics.DrawRectangle(pen, 0, 0, windowRect.Width - 1, windowRect.Height - 1);
							}
						}
						else
						{
							graphics.DrawRectangle(pen, 0, 0, windowRect.Width - 1, windowRect.Height - 1);
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				PInvoke.ReleaseDC(msg.HWnd, windowDC);
			}
			msg.Result = IntPtr.Zero;
		}

		public void RefreshBorders()
		{
		}

		public void RefreshColumnWidth(bool fRefresh)
		{
			this.compatibleView.RefreshColumnWidth(fRefresh);
		}

		public ListViewMode View
		{
			get
			{
				return this.compatibleView.View;
			}
		}

		public bool FullRowSelect
		{
			get
			{
				return this.compatibleView.FullRowSelect;
			}
			set
			{
				this.compatibleView.FullRowSelect = value;
			}
		}

		public void RefreshViewWatermark(bool fClear)
		{
			if (this.VistaLayout)
			{
				if (Config.Bool(Scts.ViewWatermarking))
				{
					Bitmap waterMarkImage = null;
					switch (this.ViewPerceivedType)
					{
					case PerceivedType.Unknown:
						waterMarkImage = ExplorerManager.GetWatermarkImage(BmpCacheKey.Watermark_General);
						break;
					case PerceivedType.Image:
						waterMarkImage = ExplorerManager.GetWatermarkImage(BmpCacheKey.Watermark_Picture);
						break;
					case PerceivedType.Audio:
						waterMarkImage = ExplorerManager.GetWatermarkImage(BmpCacheKey.Watermark_Music);
						break;
					case PerceivedType.Video:
						waterMarkImage = ExplorerManager.GetWatermarkImage(BmpCacheKey.Watermark_Movie);
						break;
					case PerceivedType.Document:
						waterMarkImage = ExplorerManager.GetWatermarkImage(BmpCacheKey.Watermark_Document);
						break;
					}
					this.compatibleView.SetWaterMarkImage(waterMarkImage);
					return;
				}
				if (fClear)
				{
					this.compatibleView.SetWaterMarkImage(null);
				}
			}
		}

		void HideTipWindows()
		{
			this.HideSubDirTip(true, false, false);
			this.HideGhostTip();
			this.HidePreviewTip(true);
		}

		bool TryGetHotTrackPath(int iItem, out string path, out byte[] idl, out FOLDERVIEWMODE fvm)
		{
			path = null;
			idl = null;
			fvm = FOLDERVIEWMODE.FVM_AUTO;
			IShellView shellView = null;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr zero = IntPtr.Zero;
			IntPtr zero2 = IntPtr.Zero;
			try
			{
				shellView = this.ShellView;
				if (shellView != null)
				{
					IFolderView folderView = shellView as IFolderView;
					if (folderView != null && folderView.GetCurFolder(out zero2) == 0 && folderView.Item(iItem, out zero) == 0 && zero != IntPtr.Zero)
					{
						intPtr = PInvoke.ILCombine(zero2, zero);
						idl = ShellMethods.GetIDLData(intPtr);
						path = ShellMethods.GetDisplayName(intPtr, false);
						folderView.GetCurrentViewMode(ref fvm);
						if (!ShellMethods.IsIDLNullOrEmpty(idl))
						{
							return true;
						}
						path = null;
						idl = null;
					}
				}
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
				if (zero != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(zero);
				}
				if (intPtr != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(intPtr);
				}
				if (zero2 != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(zero2);
				}
			}
			return false;
		}

		bool ShowPreviewTip(QHitTestInfo hitTestInfo, bool fKey, bool fManual)
		{
			string path;
			byte[] idl;
			FOLDERVIEWMODE folderviewmode;
			if (this.TryGetHotTrackPath(hitTestInfo.index, out path, out idl, out folderviewmode))
			{
				if (PathString.IsNamespace(path) || (PathString.IsNetwork(path) && !Config.Bool(Scts.PreviewForFileInNetwork)))
				{
					return false;
				}
				if (folderviewmode == FOLDERVIEWMODE.FVM_DETAILS && hitTestInfo.AutomationId != "System.ItemNameDisplay")
				{
					return false;
				}
				string ext = PathString.GetExtension(path).ToLower();
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					if (shellItem.IsLink)
					{
						using (ShellItem shellItem2 = shellItem.ResolveLink(IntPtr.Zero, ResolveOption.Silent, fManual ? 3000 : 150))
						{
							if (!shellItem2.Available || !shellItem2.HasPath)
							{
								return false;
							}
							path = shellItem2.Path;
							ext = PathString.GetExtension(shellItem2.Path).ToLower();
						}
					}
				}
				if (!PreviewTip.ExtIsSupportedAndEnabled(ext))
				{
					this.HidePreviewTip(false);
					return false;
				}
				if (PreviewTip.IsByKey(this.PreviewIDWindow) && !fKey)
				{
					PreviewTip.fCurrentSourceByKey = false;
					return true;
				}
				hitTestInfo.Path = path;
				return this.previewDelayer.ShowPreview(hitTestInfo, fKey, fKey || PreviewTip.CurrentPreviewMode == PreviewWaitingMode.Waiting || PreviewTip.IsVisibleFor(this.PreviewIDWindow));
			}
			return false;
		}

		public void ShowPreviewTipForSelectedItem(bool fManual)
		{
			QHitTestInfo qhitTestInfo = new QHitTestInfo(this.ListViewHandle, this.ViewMode, Point.Empty, false, true, this.VistaLayout);
			if (QUIAutomation.GetSelectedItemBounds(qhitTestInfo))
			{
				if (qhitTestInfo.index == this.previewDelayer.Index && PreviewTip.IsVisibleFor(this.PreviewIDWindow))
				{
					return;
				}
				qhitTestInfo.AutomationId = "System.ItemNameDisplay";
				this.ShowPreviewTip(qhitTestInfo, true, fManual);
			}
		}

		public void HidePreviewTip(bool fForce = true)
		{
			try
			{
				if (fForce && PreviewTip.IsByKey(this.PreviewIDWindow))
				{
					PreviewTip.fCurrentSourceByKey = false;
				}
				this.StillWantPreview = false;
				if (PreviewTip.Hide(this.PreviewIDWindow, false))
				{
					this.previewDelayer.Clear();
				}
			}
			catch (Exception)
			{
			}
		}

		public void OnThumbnailMouseMove()
		{
			this.rctUIItemHover = Rectangle.Empty;
		}

		void timerSelectionChanged_Tick(object sender, EventArgs e)
		{
			this.timerSelectionChanged.Enabled = false;
			if (PInvoke.GetCapture() == IntPtr.Zero && PInvoke.GetForegroundWindow() == this.ExplorerHandle && PreviewTip.IsEnabled && !ShellFileOperation.NowDeleting && !Config.Bool(Scts.PreviewWithShiftKeyDown))
			{
				this.ShowPreviewTipForSelectedItem(false);
			}
			if (this.VistaLayout)
			{
				this.compatibleView.HideFocus(true);
			}
		}

		void ShowPreviewTipByShiftKey()
		{
			if (PInvoke.GetCapture() == IntPtr.Zero && PInvoke.GetForegroundWindow() == this.ExplorerHandle && PreviewTip.IsEnabled && !ShellFileOperation.NowDeleting && Config.Bool(Scts.PreviewWithShiftKeyDown))
			{
				this.ShowPreviewTipForSelectedItem(false);
			}
		}

		PreviewWindowBucket CreatePreviewWindowBucket()
		{
			return new PreviewWindowBucket(this.PreviewIDWindow, this.ListViewHandle, this.ExplorerHandle, ExplorerManager.ThreadInstance.Handle)
			{
				SourceWindow = this
			};
		}

		IntPtr PreviewIDWindow
		{
			get
			{
				return this.ListViewHandle;
			}
		}

		void ShowPreviewCallback(bool fNoDelay)
		{
			if (this.previewDelayer.Cleared)
			{
				return;
			}
			QHitTestInfo qhitTestInfo = new QHitTestInfo(this.previewDelayer.HitTestInfo.hwnd, this.ViewMode, Control.MousePosition, false, false, this.VistaLayout);
			if (fNoDelay || (QUIAutomation.HitTestOnView(qhitTestInfo) && qhitTestInfo.index == this.previewDelayer.HitTestInfo.index))
			{
				this.StillWantPreview = true;
				PreviewOptions previewOptions = this.previewDelayer.ByKey ? PreviewOptions.ByKey : PreviewOptions.None;
				PreviewTip.Show(this.previewDelayer.HitTestInfo.Path, this.previewDelayer.HitTestInfo.pntForThumbnail, this.previewDelayer.HitTestInfo.UIItemBounds.Location, this.previewDelayer.HitTestInfo.UIItemBounds, previewOptions, this.CreatePreviewWindowBucket());
			}
		}

		public bool StillWantPreview { get; set; }

		bool ShowSubDirTip(int iItem, Point pnt, bool fSkipForegroundCheck, bool fDropHilitedOpen)
		{
			if (!fSkipForegroundCheck && this.ExplorerHandle != PInvoke.GetForegroundWindow())
			{
				return false;
			}
			int tipSize = SubDirTip.GetTipSize(pnt);
			if (!fDropHilitedOpen && (PInvoke.WindowFromPoint(pnt) != this.ListViewHandle || PInvoke.WindowFromPoint(pnt + new Size(tipSize, tipSize)) != this.ListViewHandle))
			{
				return false;
			}
			string text;
			byte[] idl;
			FOLDERVIEWMODE folderviewmode;
			bool fQTG;
			if (this.TryGetHotTrackPath(iItem, out text, out idl, out folderviewmode) && ExplorerManager.TryMakeSubFolderTipPath(ref text, ref idl, false, false, out fQTG, this.ExplorerHandle))
			{
				this.CreateSubFolderTip();
				if (fDropHilitedOpen)
				{
					this.subDirTip.StartDropHilitedOpen();
				}
				this.subDirTip.OwnerListViewWindow = this.ListViewHandle;
				this.subDirTip.ShowSubDirTip(idl, pnt, fQTG, SubFolderTipSource.FolderView, this.TargetView);
				return true;
			}
			return false;
		}

		public void ShowAndClickSubDirTip()
		{
			IShellView shellView = null;
			IEnumIDList enumIDList = null;
			IntPtr zero = IntPtr.Zero;
			try
			{
				shellView = this.ShellView;
				if (shellView != null)
				{
					IFolderView folderView = shellView as IFolderView;
					int num;
					IntPtr intPtr;
					int num2;
					if (folderView != null && folderView.ItemCount(SVGIO.SELECTION, out num) == 0 && num == 1 && folderView.GetEnumIDList(SVGIO.SELECTION, out enumIDList) == 0 && enumIDList.Next(1, out intPtr, out num2) == 0 && intPtr != IntPtr.Zero)
					{
						try
						{
							if (folderView.GetCurFolder(out zero) == 0)
							{
								using (ShellItem shellItem = new ShellItem(zero, intPtr))
								{
									FOLDERVIEWMODE fvm = (FOLDERVIEWMODE)0;
									folderView.GetCurrentViewMode(ref fvm);
									QHitTestInfo qhitTestInfo = new QHitTestInfo(this.ListViewHandle, fvm, Point.Empty, false, true, this.VistaLayout);
									if (QUIAutomation.GetSelectedItemBounds(qhitTestInfo))
									{
										byte[] idl = shellItem.IDL;
										string path = shellItem.Path;
										bool fQTG;
										if (ExplorerManager.TryMakeSubFolderTipPath(ref path, ref idl, false, true, out fQTG, this.ExplorerHandle))
										{
											this.CreateSubFolderTip();
											this.subDirTip.OwnerListViewWindow = this.ListViewHandle;
											this.subDirTip.ShowSubDirTip(idl, qhitTestInfo.pnt, fQTG, SubFolderTipSource.FolderView, this.TargetView);
											this.subDirTip.PerformClickByKey();
											this.subDirIndex = qhitTestInfo.index;
										}
									}
								}
							}
						}
						finally
						{
							PInvoke.CoTaskMemFree(intPtr);
						}
					}
				}
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
				if (enumIDList != null)
				{
					Marshal.ReleaseComObject(enumIDList);
				}
				if (zero != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(zero);
				}
			}
		}

		public SubDirTip CreateSubFolderTip()
		{
			if (this.subDirTip == null)
			{
				this.subDirTip = new SubDirTip(this.ExplorerHandle, new RegexProvider(ExplorerManager.ThreadInstance.PluginManager));
				this.subDirTip.MenuItemClicked += this.subDirTip_MenuItemClicked;
				this.subDirTip.MenuItemRightClicked += this.subDirTip_MenuItemRightClicked;
				this.subDirTip.MenuClosed += this.subDirTip_MenuClosed;
				this.subDirTip.MouseLeaving += this.subDirTip_MouseLeaving;
				this.subDirTip.MouseWheelOnTip += this.subDirTip_MouseWheelEx;
			}
			return this.subDirTip;
		}

		void subDirTip_MenuItemClicked(object sender, ItemClickedEventArgs e)
		{
			if (this.TipControlEvent != null)
			{
				this.TipControlEvent(this, new TipControlEventArgs
				{
					Kind = TipControlEventKind.MenuItemClicked,
					InnerEventArgs = e,
					Source = this.subDirTip.Source,
					SourceTab = this.subDirTip.SourceTab,
					ExecutedGroups = this.subDirTip.ExecutedGroups,
					ExecutedIDLs = this.subDirTip.ExecutedIDLs,
					TargetView = this.subDirTip.CurrentTargetView
				});
			}
		}

		void subDirTip_MenuItemRightClicked(object sender, ItemRightClickedEventArgs e)
		{
			if (this.TipControlEvent != null)
			{
				this.TipControlEvent(this, new TipControlEventArgs
				{
					Kind = TipControlEventKind.MenuItemRightClicked,
					InnerEventArgs = e,
					Source = ((SubDirTip)sender).Source,
					TargetView = this.subDirTip.CurrentTargetView
				});
			}
		}

		void subDirTip_MenuClosed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			SubFolderTipSource source = ((SubDirTip)sender).Source;
			if (this.TipControlEvent != null)
			{
				this.TipControlEvent(this, new TipControlEventArgs
				{
					Kind = TipControlEventKind.MenuClosed,
					InnerEventArgs = e,
					Source = source
				});
			}
			if (source == SubFolderTipSource.FolderView)
			{
				this.rctUIItemHover = Rectangle.Empty;
				this.HideGhostTip();
			}
			if (this.timerDropHighlight != null)
			{
				this.timerDropHighlight.Index = -1;
			}
			MenuUtility.ExitMenuMode();
		}

		void subDirTip_MouseLeaving(object sender, EventArgs e)
		{
			SubFolderTipSource source = ((SubDirTip)sender).Source;
			if (this.TipControlEvent != null)
			{
				this.TipControlEvent(this, new TipControlEventArgs
				{
					Kind = TipControlEventKind.MouseLeaving,
					InnerEventArgs = e,
					Source = source
				});
			}
			if (source == SubFolderTipSource.FolderView && this.ListViewHandle != PInvoke.WindowFromPoint(Control.MousePosition))
			{
				this.HideSubDirTip(false, true, false);
			}
		}

		void subDirTip_MouseWheelEx(object sender, MouseEventArgs e)
		{
			SubFolderTipSource source = ((SubDirTip)sender).Source;
			if (this.TipControlEvent != null)
			{
				this.TipControlEvent(this, new TipControlEventArgs
				{
					Kind = TipControlEventKind.MouseWheelOnTip,
					InnerEventArgs = e,
					Source = source
				});
			}
		}

		public void HideSubDirTip(bool fForce = true, bool fClearRct = false, bool fExplorerInactivated = false)
		{
			if (fExplorerInactivated)
			{
				if (this.subDirTip != null && this.subDirTip.Visible)
				{
					this.subDirTip.OnExplorerInactivated();
					this.HideGhostTip();
				}
				return;
			}
			if (this.subDirTip != null && this.subDirTip.Visible && (fForce || !this.subDirTip.IsShownByKey))
			{
				this.subDirTip.HideSubDirTip(fForce);
				this.subDirIndex = -1;
			}
			this.itemIndexDROPHILITED = -1;
			this.HideGhostTip();
			if (fClearRct)
			{
				this.rctUIItemHover = Rectangle.Empty;
			}
		}

		public SubDirTip SubDirTip
		{
			get
			{
				return this.subDirTip;
			}
		}

		bool ShowGhostTip(int iItem, Point pnt)
		{
			string text;
			byte[] idl;
			FOLDERVIEWMODE folderviewmode;
			bool fQTG;
			if (this.TryGetHotTrackPath(iItem, out text, out idl, out folderviewmode) && ExplorerManager.TryMakeSubFolderTipPath(ref text, ref idl, false, false, out fQTG, this.ExplorerHandle))
			{
				this.GhostTip.Show(idl, pnt, fQTG, iItem);
				return true;
			}
			return false;
		}

		public GhostTip GhostTip
		{
			get
			{
				if (this.ghostTip == null)
				{
					this.ghostTip = new GhostTip();
					this.ghostTip.Click += this.ghostTip_Click;
				}
				return this.ghostTip;
			}
		}

		void ghostTip_Click(object sender, EventArgs e)
		{
			this.HideSubDirTip(true, false, false);
			this.subDirTip.OwnerListViewWindow = this.ListViewHandle;
			this.subDirTip.ShowSubDirTip(this.ghostTip.IDL, this.ghostTip.Location, this.ghostTip.QTG, SubFolderTipSource.FolderView, this.TargetView);
			this.subDirTip.PerformClickByKey();
			this.subDirIndex = this.ghostTip.Index;
		}

		bool MouseIsOnGhost()
		{
			return this.ghostTip != null && this.ghostTip.Visible && this.ghostTip.Bounds.Contains(Control.MousePosition);
		}

		public void HideGhostTip()
		{
			if (this.ghostTip != null)
			{
				this.ghostTip.Hide();
			}
		}

		bool HandleDROPHILITED(bool fSysListView, int index, bool fNewState)
		{
			if (QDragSourceHelper.NotFileDragDrop)
			{
				return false;
			}
			Control control = Control.FromHandle(PInvoke.WindowFromPoint(Control.MousePosition));
			if (control != null && control is FolderDropDownMenu)
			{
				return false;
			}
			if (this.subDirTip != null && this.subDirTip.IsMouseOnMenus)
			{
				return false;
			}
			QHitTestInfo qhitTestInfo = new QHitTestInfo(this.ListViewHandle, this.ViewMode, Control.MousePosition, false, false, this.VistaLayout);
			if (fSysListView)
			{
				qhitTestInfo.index = index;
			}
			else
			{
				QUIAutomation.HitTestOnView(qhitTestInfo);
			}
			this.itemIndexDROPHILITED = qhitTestInfo.index;
			int result = 0;
			if (SubDirTip.DropHiliteMenuEnabled)
			{
				if (qhitTestInfo.index == -1)
				{
					if (this.timerDropHighlight != null)
					{
						this.timerDropHighlight.Enabled = false;
						return result != 0;
					}
				}
				else
				{
					if (this.timerDropHighlight == null)
					{
						this.timerDropHighlight = new IndexedTimer(this.components);
						this.timerDropHighlight.Index = -1;
						this.timerDropHighlight.Tick += this.timerDropHighlight_Tick;
					}
					if (this.timerDropHighlight.Index != this.itemIndexDROPHILITED)
					{
						this.timerDropHighlight.Index = this.itemIndexDROPHILITED;
						this.timerDropHighlight.Interval = Config.HoverMenuDelay;
						this.timerDropHighlight.Restart();
					}
				}
			}
			return result != 0;
		}

		void timerDropHighlight_Tick(object sender, EventArgs e)
		{
			this.timerDropHighlight.Enabled = false;
			if (this.subDirTip != null && this.subDirTip.IsMouseOnMenus)
			{
				return;
			}
			if (WindowUtil.InDragDropProcess)
			{
				QHitTestInfo qhitTestInfo = new QHitTestInfo(this.ListViewHandle, this.ViewMode, Control.MousePosition, false, false, this.VistaLayout);
				if (QUIAutomation.HitTestOnView(qhitTestInfo))
				{
					if (this.itemIndexDROPHILITED == qhitTestInfo.index)
					{
						if (this.subDirTip != null)
						{
							this.subDirTip.HideMenu();
						}
						if (this.ShowSubDirTip(this.itemIndexDROPHILITED, qhitTestInfo.pnt, true, true))
						{
							WindowUtil.BringExplorerToFront(this.ExplorerHandle);
							this.subDirTip.ShowMenuForDropHilited(qhitTestInfo.iconSize, this.TargetView);
							return;
						}
					}
					if (this.subDirTip != null && this.subDirTip.IsMouseOnMenus)
					{
						this.itemIndexDROPHILITED = -1;
						return;
					}
				}
			}
			this.HideSubDirTip(false, false, false);
		}

		public bool IsViewSubFolderMenuVisible
		{
			get
			{
				return this.subDirTip != null && this.subDirTip.GetMenuIsVisible(SubFolderTipSource.FolderView);
			}
		}

		public bool IsSubFolderMenuVisible
		{
			get
			{
				return this.subDirTip != null && this.subDirTip.MenuIsVisible;
			}
		}

		public bool IsSubFolderTipAvailable
		{
			get
			{
				return this.subDirTip != null;
			}
		}

		public bool IsSubFolderTipVisible
		{
			get
			{
				return this.subDirTip != null && this.subDirTip.Visible;
			}
		}

		public void UpdateSubfolderTipEventInfo(SubFolderTipSource source, TargetView targetView)
		{
			if (this.subDirTip != null)
			{
				this.subDirTip.UpdateEventInfo(source, targetView);
			}
		}

		void ShowNameDisplayTip(QHitTestInfo hitTestInfo)
		{
			if (!string.IsNullOrEmpty(hitTestInfo.DisplayText))
			{
				int num = QEnvironment.LaterThan7 ? 4 : (this.VistaLayout ? 0 : 2);
				using (Font iconTitleFont = SystemFonts.IconTitleFont)
				{
					using (Font font = new Font(iconTitleFont.FontFamily, iconTitleFont.SizeInPoints * (float)DpiManager.GetDpiFromPoint(hitTestInfo.LabelBounds.Location) / (float)DpiManager.DefaultDpi))
					{
						Size size = TextRenderer.MeasureText(hitTestInfo.DisplayText, font, DrawingUtil.MaxSize, NameDisplayTip.TextFormatFlags);
						if (hitTestInfo.LabelBounds.Width < size.Width + num)
						{
							if (this.nameDisplayTip == null)
							{
								this.nameDisplayTip = new NameDisplayTip();
							}
							if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_LIST && !QEnvironment.LaterThan7)
							{
								int y = hitTestInfo.LabelBounds.Y;
								hitTestInfo.LabelBounds.Y = y - 1;
							}
							this.nameDisplayTip.Show(hitTestInfo.DisplayText, hitTestInfo.LabelBounds, size.Width);
							return;
						}
					}
				}
			}
			this.HideNameDisplayTip();
		}

		void HideNameDisplayTip()
		{
			if (this.nameDisplayTip != null && this.nameDisplayTip.Visible)
			{
				this.nameDisplayTip.HideTip();
			}
		}

		public IList<ShellItem> GetSelection()
		{
			IShellView shellView = this.ShellView;
			IList<ShellItem> selection;
			try
			{
				selection = shellView.GetSelection();
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return selection;
		}

		public IList<byte[]> GetSelectionIDL(bool fAbsolute = true)
		{
			IShellView shellView = this.ShellView;
			IList<byte[]> selectionIDL;
			try
			{
				byte[] array;
				selectionIDL = shellView.GetSelectionIDL(out array, fAbsolute);
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return selectionIDL;
		}

		public List<byte[]> GetSelectionIDL(out byte[] focused, out ItemIDList selectionMark, bool fAbsolute = true)
		{
			IShellView shellView = this.ShellView;
			List<byte[]> selectionIDL;
			try
			{
				selectionIDL = shellView.GetSelectionIDL(out focused, out selectionMark, fAbsolute);
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return selectionIDL;
		}

		public IList<ItemIDList> GetSelectionItemIDList(bool fAbsolute = true, Predicate<ShellItem> predicateAbs = null)
		{
			IShellView shellView = this.ShellView;
			IList<ItemIDList> selectionIDL;
			try
			{
				ItemIDList itemIDList;
				selectionIDL = shellView.GetSelectionIDL(out itemIDList, fAbsolute, predicateAbs);
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return selectionIDL;
		}

		public IShellItemArray GetSelectionArray()
		{
			IShellView shellView = this.ShellView;
			IShellItemArray selectionArray;
			try
			{
				selectionArray = shellView.GetSelectionArray();
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return selectionArray;
		}

		public IList<string> GetSelectionString(bool fDisplayName = false)
		{
			IShellView shellView = this.ShellView;
			IList<string> result;
			try
			{
				List<string> list = new List<string>();
				foreach (ShellItem shellItem in shellView.GetSelection())
				{
					list.Add(fDisplayName ? shellItem.DisplayName : shellItem.Path);
				}
				result = list;
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return result;
		}

		public int SelectedItemCount
		{
			get
			{
				IShellView shellView = this.ShellView;
				try
				{
					if (shellView != null)
					{
						IFolderView folderView = shellView as IFolderView;
						int result;
						if (folderView != null && folderView.ItemCount(SVGIO.SELECTION, out result) == 0)
						{
							return result;
						}
					}
				}
				finally
				{
					if (this.ReleaseShellView && shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
				return 0;
			}
		}

		public IntPtr GetCurrentFolder()
		{
			IShellView shellView = this.ShellView;
			IntPtr result;
			try
			{
				if (shellView != null)
				{
					result = shellView.GetCurFolder();
				}
				else
				{
					result = IntPtr.Zero;
				}
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return result;
		}

		public IntPtr GetItemFromIndex(int index)
		{
			IShellView shellView = this.ShellView;
			try
			{
				IFolderView folderView = shellView as IFolderView;
				if (folderView != null)
				{
					IntPtr zero = IntPtr.Zero;
					IntPtr zero2 = IntPtr.Zero;
					try
					{
						if (folderView.GetCurFolder(out zero) == 0 && folderView.Item(index, out zero2) == 0)
						{
							return PInvoke.ILCombine(zero, zero2);
						}
					}
					finally
					{
						if (zero != IntPtr.Zero)
						{
							PInvoke.CoTaskMemFree(zero);
						}
						if (zero2 != IntPtr.Zero)
						{
							PInvoke.CoTaskMemFree(zero2);
						}
					}
				}
			}
			finally
			{
				if (this.ReleaseShellView && shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return IntPtr.Zero;
		}

		public IntPtr GetPIDLFromMouseEvent(Message msg, out bool fMargin)
		{
			fMargin = false;
			Point pnt = MCR.GET_POINT_LPARAM(msg.LParam);
			PInvoke.MapWindowPoints(msg.HWnd, IntPtr.Zero, ref pnt, 1);
			QHitTestInfo qhitTestInfo = new QHitTestInfo(msg.HWnd, this.ViewMode, pnt, false, false, this.VistaLayout);
			if (QUIAutomation.HitTestOnView(qhitTestInfo))
			{
				if (qhitTestInfo.index != -1)
				{
					return this.GetItemFromIndex(qhitTestInfo.index);
				}
				fMargin = true;
			}
			return IntPtr.Zero;
		}

		public int ItemCount
		{
			get
			{
				IShellView shellView = this.ShellView;
				try
				{
					if (shellView != null)
					{
						IFolderView folderView = shellView as IFolderView;
						int result;
						if (folderView != null && folderView.ItemCount(SVGIO.ALLVIEW, out result) == 0)
						{
							return result;
						}
					}
				}
				finally
				{
					if (this.ReleaseShellView && shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
				return 0;
			}
		}

		public bool SelectIncrementally(char ch, bool fRepeat)
		{
			if (Config.Bool(Scts.IncrementalSearch) && Control.ModifierKeys == Keys.None)
			{
				if (this.incrementalSelector == null)
				{
					this.incrementalSelector = new IncrementalSelector(this.components, new RegexProvider(ExplorerManager.ThreadInstance.PluginManager));
				}
				using (ViewIncrementalSelectionCollection viewIncrementalSelectionCollection = new ViewIncrementalSelectionCollection(this.ShellView, this.ReleaseShellView))
				{
					return this.incrementalSelector.Select(viewIncrementalSelectionCollection, ch, fRepeat);
				}
				return false;
			}
			return false;
		}

		public void SelectIncrementallyPrevNext(bool fPrev)
		{
			if (this.incrementalSelector != null && Config.Bool(Scts.IncrementalSearch))
			{
				using (ViewIncrementalSelectionCollection viewIncrementalSelectionCollection = new ViewIncrementalSelectionCollection(this.ShellView, this.ReleaseShellView))
				{
					if (fPrev)
					{
						this.incrementalSelector.Previous(viewIncrementalSelectionCollection);
					}
					else
					{
						this.incrementalSelector.Next(viewIncrementalSelectionCollection);
					}
				}
			}
		}

		public void SelectIncrementallyAll()
		{
			if (this.incrementalSelector != null && Config.Bool(Scts.IncrementalSearch))
			{
				using (ViewIncrementalSelectionCollection viewIncrementalSelectionCollection = new ViewIncrementalSelectionCollection(this.ShellView, this.ReleaseShellView))
				{
					this.incrementalSelector.SelectAll(viewIncrementalSelectionCollection);
				}
			}
		}

		[Conditional("DEBUG")]
		public virtual void DebugBase()
		{
		}

		protected WindowSubclass listViewWindowSubclass;

		protected WindowSubclass shellViewWindowSubclass;

		protected WindowSubclass controlPanelSubClass;

		protected WindowSubclass headerWindowSubclass;

		protected CompatibleView compatibleView = new CompatibleView();

		protected IContainer components = new Container();

		IntPtr wParamPreviousMouseMove;

		IntPtr lParamPreviousMouseMove;

		Rectangle rctUIItemHover;

		bool fTrackMouseEvent_Leave;

		List<IntPtr> pidlsFiltered = new List<IntPtr>();

		bool fNowFiltering;

		protected IncrementalSelector incrementalSelector;

		public bool MouseRightButtonPressed;

		public static bool SuppressContextMenu;

		protected static readonly int[] IconSizeTable = new int[]
		{
			16,
			18,
			20,
			22,
			23,
			25,
			27,
			29,
			31,
			33,
			35,
			38,
			41,
			44,
			47,
			50,
			54,
			58,
			62,
			67,
			72,
			77,
			83,
			89,
			95,
			102,
			110,
			118,
			126,
			136,
			145,
			156,
			168,
			180,
			193,
			207,
			223,
			239,
			256
		};

		int scrollPosition;

		bool scrollPosSynchronizing;

		Color borderColor = SystemColors.Window;

		Timer timerSelectionChanged;

		PreviewDelayer previewDelayer;

		SubDirTip subDirTip;

		GhostTip ghostTip;

		int subDirIndex = -1;

		int itemIndexDROPHILITED = -1;

		IndexedTimer timerDropHighlight;

		NameDisplayTip nameDisplayTip;
	}
}
