using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class CompatibleView
	{
		public CompatibleView()
		{
		}

		public CompatibleView(IntPtr hwnd)
		{
			this.Initialize(hwnd, null);
		}

		public void Initialize(IntPtr hwnd, IShellBrowser shellBrowser)
		{
			this.Handle = hwnd;
			this.shellBrowser = shellBrowser;
		}

		public void Uninitialize()
		{
			this.Handle = IntPtr.Zero;
			this.shellBrowser = null;
		}

		public void OnViewCreated()
		{
			this.EnableDarkTheme();
		}

		public IntPtr Handle { get; set; }

		public ListViewMode View
		{
			get
			{
				return (ListViewMode)((int)PInvoke.SendMessage(this.Handle, 4239, 0, 0));
			}
		}

		public QFolderViewMode ExactView
		{
			get
			{
				if (this.shellBrowser != null)
				{
					switch (this.shellBrowser.GetCurrentViewMode())
					{
					case FOLDERVIEWMODE.FVM_ICON:
					{
						IntPtr intPtr = PInvoke.SendMessage(this.Handle, 4098, 0, 0);
						int num;
						int num2;
						if (intPtr != IntPtr.Zero && PInvoke.ImageList_GetIconSize(intPtr, out num, out num2))
						{
							if (num >= 256)
							{
								return QFolderViewMode.ExtraLargeIcon;
							}
							if (num >= 96)
							{
								return QFolderViewMode.LargeIcon;
							}
							if (num >= 48)
							{
								return QFolderViewMode.Icon;
							}
						}
						return QFolderViewMode.SmallIcon;
					}
					case FOLDERVIEWMODE.FVM_SMALLICON:
						return QFolderViewMode.SmallIcon;
					case FOLDERVIEWMODE.FVM_LIST:
						return QFolderViewMode.List;
					case FOLDERVIEWMODE.FVM_DETAILS:
						return QFolderViewMode.Details;
					case FOLDERVIEWMODE.FVM_TILE:
						return QFolderViewMode.Tile;
					case FOLDERVIEWMODE.FVM_CONTENT:
						return QFolderViewMode.Content;
					}
				}
				return QFolderViewMode.Icon;
			}
		}

		public bool FullRowSelect
		{
			get
			{
				return ((int)PInvoke.SendMessage(this.Handle, 4151, 0, 0) & 32) != 0;
			}
			set
			{
				PInvoke.SendMessage(this.Handle, 4150, 32, value ? 32 : 0);
			}
		}

		public Rectangle Bounds
		{
			get
			{
				return PInvoke.GetWindowRect(this.Handle);
			}
		}

		public int Width
		{
			get
			{
				return PInvoke.GetWindowRect(this.Handle).Width;
			}
		}

		public int Height
		{
			get
			{
				return PInvoke.GetWindowRect(this.Handle).Height;
			}
		}

		public bool Focused
		{
			get
			{
				return this.Handle != IntPtr.Zero && PInvoke.GetFocus() == this.Handle;
			}
		}

		public int Style
		{
			get
			{
				return (int)((long)PInvoke.GetWindowLongPtr(this.Handle, GWL.STYLE));
			}
			set
			{
				PInvoke.SetWindowLongPtr(this.Handle, GWL.STYLE, (IntPtr)value);
			}
		}

		public int ExStyle
		{
			get
			{
				return (int)((long)PInvoke.GetWindowLongPtr(this.Handle, GWL.EXSTYLE));
			}
			set
			{
				PInvoke.SetWindowLongPtr(this.Handle, GWL.EXSTYLE, (IntPtr)value);
			}
		}

		public IntPtr EditControlWindow
		{
			get
			{
				return PInvoke.SendMessage(this.Handle, 4120, 0, 0);
			}
		}

		public int FirstSelectedIndex
		{
			get
			{
				return (int)PInvoke.SendMessage(this.Handle, 4108, -1, 2);
			}
		}

		public int ItemCount
		{
			get
			{
				return (int)PInvoke.SendMessage(this.Handle, 4100, 0, 0);
			}
		}

		public IShellBrowser ShellBrowser
		{
			get
			{
				return this.shellBrowser;
			}
		}

		public bool IsDesktop { get; set; }

		public unsafe int HitTest(IntPtr lParam)
		{
			LVHITTESTINFO* ptr = stackalloc LVHITTESTINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(LVHITTESTINFO))];
			ptr->pt.x = MCR.GET_X_LPARAM(lParam);
			ptr->pt.y = MCR.GET_Y_LPARAM(lParam);
			return (int)PInvoke.SendMessage(this.Handle, 4114, null, (void*)ptr);
		}

		public unsafe int HitTest(Point pnt)
		{
			PInvoke.MapWindowPoints(IntPtr.Zero, this.Handle, ref pnt, 1);
			LVHITTESTINFO* ptr = stackalloc LVHITTESTINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(LVHITTESTINFO))];
			ptr->pt.x = pnt.X;
			ptr->pt.y = pnt.Y;
			return (int)PInvoke.SendMessage(this.Handle, 4114, null, (void*)ptr);
		}

		public unsafe int HitTestSubItem(Point pnt)
		{
			PInvoke.MapWindowPoints(IntPtr.Zero, this.Handle, ref pnt, 1);
			LVHITTESTINFO* ptr = stackalloc LVHITTESTINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(LVHITTESTINFO))];
			ptr->pt.x = pnt.X;
			ptr->pt.y = pnt.Y;
			PInvoke.SendMessage(this.Handle, 4153, null, (void*)ptr);
			return ptr->iSubItem;
		}

		public unsafe Rectangle GetItemBounds(int iItem, int iSubItem = 0, ListViewItemPortion portion = ListViewItemPortion.Bounds, bool fClientCoordinates = false)
		{
			RECT* ptr = stackalloc RECT[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(RECT))];
			ptr->left = (int)portion;
			ptr->top = iSubItem;
			if (iSubItem == 0)
			{
				if (IntPtr.Zero == PInvoke.SendMessage(this.Handle, 4110, iItem, (void*)ptr))
				{
					return Rectangle.Empty;
				}
			}
			else if (IntPtr.Zero == PInvoke.SendMessage(this.Handle, 4152, iItem, (void*)ptr))
			{
				return Rectangle.Empty;
			}
			if (!fClientCoordinates)
			{
				PInvoke.MapWindowPoints(this.Handle, IntPtr.Zero, ptr, 2);
			}
			return ptr->ToRectangle();
		}

		public unsafe int[] GetColumnOrder()
		{
			IntPtr intPtr = PInvoke.SendMessage(this.Handle, 4127, 0, 0);
			if (intPtr != IntPtr.Zero)
			{
				int num = (int)PInvoke.SendMessage(intPtr, 4608, 0, 0);
				int* ptr = stackalloc int[checked(unchecked((UIntPtr)num) * 4)];
				if (IntPtr.Zero != PInvoke.SendMessage(this.Handle, 4155, num, (void*)ptr))
				{
					int[] array = new int[num];
					for (int i = 0; i < num; i++)
					{
						array[i] = ptr[i];
					}
					return array;
				}
			}
			return new int[0];
		}

		public unsafe bool Scroll(bool fForward, bool fVertical)
		{
			PInvoke.SendMessage(this.Handle, 11, 0, 0);
			for (int i = 0; i < SystemInformation.MouseWheelScrollLines; i++)
			{
				PInvoke.SendMessage(this.Handle, fVertical ? 277 : 276, fForward ? 1 : 0, 0);
			}
			PInvoke.SendMessage(this.Handle, 11, 1, 0);
			PInvoke.InvalidateRect(this.Handle, IntPtr.Zero, true);
			SCROLLINFO* ptr = stackalloc SCROLLINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(SCROLLINFO))];
			ptr->cbSize = sizeof(SCROLLINFO);
			ptr->fMask = 7;
			if (!PInvoke.GetScrollInfo(this.Handle, fVertical ? 1 : 0, ptr))
			{
				return false;
			}
			if (fForward)
			{
				return ptr->nPos + ptr->nPage < ptr->nMax;
			}
			return ptr->nPos != 0;
		}

		public void RedrawItems(int iFrom, int iTo)
		{
			PInvoke.SendMessage(this.Handle, 4117, iFrom, iTo);
		}

		public void MoveFocusToNextItem()
		{
			int num = (int)PInvoke.SendMessage(this.Handle, 4108, -1, 1);
			if (num != -1 && (int)PInvoke.SendMessage(this.Handle, 4140, num, 2) != 0)
			{
				int num2 = num;
				while ((num2 = (int)PInvoke.SendMessage(this.Handle, 4108, num2, 0)) != -1)
				{
					if ((int)PInvoke.SendMessage(this.Handle, 4140, num2, 2) == 0)
					{
						this.SetFocus(num2);
						return;
					}
				}
				num2 = num;
				while ((num2 = (int)PInvoke.SendMessage(this.Handle, 4108, num2, 32)) != -1)
				{
					if ((int)PInvoke.SendMessage(this.Handle, 4140, num2, 2) == 0)
					{
						this.SetFocus(num2);
						return;
					}
				}
			}
		}

		unsafe void SetFocus(int index)
		{
			LVITEM* ptr = stackalloc LVITEM[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(LVITEM))];
			ptr->mask = 8U;
			ptr->stateMask = LVIS.FOCUSED;
			ptr->state = LVIS.FOCUSED;
			PInvoke.SendMessage(this.Handle, 4139, index, (void*)ptr);
		}

		public void HideFocus(bool fSendChangeUIState = true)
		{
			if (!Config.Bool(Scts.NoOriginalFocusRectangle))
			{
				if (fSendChangeUIState)
				{
					PInvoke.SendMessage(this.Handle, 295, MCR.MAKELONG(1, 1), 0);
				}
				PInvoke.SendMessage(this.Handle, 296, MCR.MAKELONG(1, 1), 0);
			}
		}

		public int GetNextItemByKey(Keys key)
		{
			Keys keys = QEnvironment.RightToLeft ? Keys.Right : Keys.Left;
			Keys keys2 = QEnvironment.RightToLeft ? Keys.Left : Keys.Right;
			int num = (int)PInvoke.SendMessage(this.Handle, 4108, -1, 1);
			int itemCount = this.ItemCount;
			if (num != -1 && itemCount > 1)
			{
				ListViewMode view = this.View;
				if (num == 0)
				{
					if (key == Keys.Up || (key == keys && view != ListViewMode.List))
					{
						return itemCount - 1;
					}
				}
				else if (num == itemCount - 1 && (key == Keys.Down || (key == keys2 && view != ListViewMode.List)))
				{
					return 0;
				}
				switch (view)
				{
				case ListViewMode.Details:
					return -1;
				case ListViewMode.List:
					if (key == Keys.Up || key == Keys.Down)
					{
						return -1;
					}
					break;
				}
				if (key == keys)
				{
					int num2 = (int)PInvoke.SendMessage(this.Handle, 4108, num, 1024);
					if (num2 == -1 || num2 == num)
					{
						return this.GetLastItemInGrid(num, key);
					}
					return num2;
				}
				else if (key == keys2)
				{
					int num3 = (int)PInvoke.SendMessage(this.Handle, 4108, num, 2048);
					if (num3 == -1 || num3 == num)
					{
						return this.GetLastItemInGrid(num, key);
					}
					return num3;
				}
				else
				{
					if (key == Keys.Up)
					{
						return (int)PInvoke.SendMessage(this.Handle, 4108, num, 256);
					}
					if (key == Keys.Down)
					{
						return (int)PInvoke.SendMessage(this.Handle, 4108, num, 512);
					}
				}
			}
			return -1;
		}

		unsafe int GetLastItemInGrid(int focused, Keys key)
		{
			POINT* ptr = stackalloc POINT[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(POINT))];
			List<KeyValuePair<int, POINT>> list = new List<KeyValuePair<int, POINT>>();
			POINT pntFocus = default(POINT);
			for (int i = 0; i < this.ItemCount; i++)
			{
				PInvoke.SendMessage(this.Handle, 4112, i, (void*)ptr);
				list.Add(new KeyValuePair<int, POINT>(i, *ptr));
				if (i == focused)
				{
					pntFocus = *ptr;
				}
			}
			bool flag = QEnvironment.RightToLeft ? (key == Keys.Left) : (key == Keys.Right);
			IEnumerable<IGrouping<int, KeyValuePair<int, POINT>>> source = from kv in list
			group kv by kv.Value.y;
			if (!flag)
			{
				IGrouping<int, KeyValuePair<int, POINT>> grouping = source.LastOrDefault((IGrouping<int, KeyValuePair<int, POINT>> ig) => ig.Key < pntFocus.y);
				if (grouping == null)
				{
					grouping = source.Last<IGrouping<int, KeyValuePair<int, POINT>>>();
				}
				return grouping.Max((KeyValuePair<int, POINT> kv) => kv.Key);
			}
			IGrouping<int, KeyValuePair<int, POINT>> grouping2 = source.FirstOrDefault((IGrouping<int, KeyValuePair<int, POINT>> ig) => ig.Key > pntFocus.y);
			if (grouping2 == null)
			{
				return 0;
			}
			return grouping2.Min((KeyValuePair<int, POINT> kv) => kv.Key);
		}

		public bool IsItemSelected(int index)
		{
			return 2 == (int)PInvoke.SendMessage(this.Handle, 4140, index, 2);
		}

		public unsafe void SetBackColor(int colorBack, int colorSortColumn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				Guid* ptr2 = stackalloc Guid[unchecked((UIntPtr)1) * (UIntPtr)sizeof(Guid)];
				*ptr2 = COMGUIDS.IID_IVisualProperties;
				PInvoke.SendMessage(this.Handle, 4285, (void*)ptr2, (void*)ptr);
				IntPtr intPtr = *ptr;
				if (intPtr != IntPtr.Zero)
				{
					try
					{
						IVisualProperties visualProperties = Marshal.GetObjectForIUnknown(intPtr) as IVisualProperties;
						if (visualProperties != null)
						{
							try
							{
								if (ViewColorManager.IsValidColor(colorBack))
								{
									visualProperties.SetColor(VPCOLORFLAGS.VPCF_BACKGROUND, colorBack);
								}
								if (ViewColorManager.IsValidColor(colorSortColumn))
								{
									visualProperties.SetColor(VPCOLORFLAGS.VPCF_SORTCOLUMN, colorSortColumn);
								}
							}
							finally
							{
								Marshal.ReleaseComObject(visualProperties);
							}
						}
					}
					finally
					{
						Marshal.Release(intPtr);
					}
				}
			}
		}

		public void Invalidate()
		{
			PInvoke.InvalidateRect(this.Handle, IntPtr.Zero, true);
		}

		public void RedrawWindow()
		{
			PInvoke.RedrawWindow(this.Handle, IntPtr.Zero, IntPtr.Zero, RDW.INVALIDATE | RDW.UPDATENOW | RDW.FRAME);
		}

		public unsafe void SetWaterMarkImage(Bitmap bmp)
		{
			checked
			{
				if (bmp != null)
				{
					LVBKIMAGE* ptr = stackalloc LVBKIMAGE[unchecked((UIntPtr)1) * (UIntPtr)sizeof(LVBKIMAGE)];
					ptr->ulFlags = 805306368;
					ptr->hbm = bmp.GetHbitmap(Color.Black);
					if (IntPtr.Zero == PInvoke.SendMessage(this.Handle, 4234, null, (void*)ptr) && ptr->hbm != IntPtr.Zero)
					{
						PInvoke.DeleteObject(ptr->hbm);
						return;
					}
				}
				else
				{
					LVBKIMAGE* ptr2 = stackalloc LVBKIMAGE[unchecked((UIntPtr)1) * (UIntPtr)sizeof(LVBKIMAGE)];
					ptr2->ulFlags = 268435456;
					PInvoke.SendMessage(this.Handle, 4234, null, (void*)ptr2);
				}
			}
		}

		public void RefreshColumnWidth(bool fRefresh)
		{
			if (ListViewMode.List == this.View)
			{
				if (Config.Bool(Scts.ViewFixWidthListColumn))
				{
					if (fRefresh)
					{
						IShellView shellView = null;
						try
						{
							if (this.shellBrowser.QueryActiveShellView(out shellView) == 0)
							{
								IFolderView folderView = shellView as IFolderView;
								if (folderView != null)
								{
									int num;
									folderView.ItemCount(SVGIO.ALLVIEW, out num);
									if (num > 0)
									{
										folderView.SelectItem(0, SVSIF.ENSUREVISIBLE);
									}
								}
							}
						}
						finally
						{
							if (shellView != null)
							{
								Marshal.ReleaseComObject(shellView);
							}
						}
					}
					if (Config.ViewColumnWidthList == (int)PInvoke.SendMessage(this.Handle, 4125, 0, 0))
					{
						PInvoke.SendMessage(this.Handle, 4126, 0, Config.ViewColumnWidthList + 1);
					}
					PInvoke.SendMessage(this.Handle, 4126, 0, Config.ViewColumnWidthList);
					return;
				}
				int num2 = (int)PInvoke.SendMessage(this.Handle, 4125, 0, 0);
				PInvoke.SendMessage(this.Handle, 4126, 0, num2 + 1);
				PInvoke.SendMessage(this.Handle, 4126, 0, num2);
			}
		}

		public int SelectedColumn
		{
			get
			{
				return (int)PInvoke.SendMessage(this.Handle, 4270, 0, 0);
			}
			set
			{
				PInvoke.SendMessage(this.Handle, 4236, value, 0);
			}
		}

		public unsafe void SetSortIcon(int columnIndex, SortOrder order)
		{
			IntPtr hWnd = PInvoke.SendMessage(this.Handle, 4127, 0, 0);
			int num = (int)PInvoke.SendMessage(hWnd, 4608, 0, 0);
			HDITEM* ptr = stackalloc HDITEM[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(HDITEM))];
			ptr->mask = 4;
			for (int i = 0; i < num; i++)
			{
				PInvoke.SendMessage(hWnd, 4619, i, (void*)ptr);
				if (order != SortOrder.None && i == columnIndex)
				{
					if (order == SortOrder.Ascending)
					{
						ptr->fmt &= -513;
						ptr->fmt |= 1024;
					}
					else if (order == SortOrder.Descending)
					{
						ptr->fmt &= -1025;
						ptr->fmt |= 512;
					}
				}
				else
				{
					ptr->fmt &= -1537;
				}
				PInvoke.SendMessage(hWnd, 4620, i, (void*)ptr);
			}
		}

		public unsafe int GetLastColumnFarPos(IntPtr hwndHeader)
		{
			if (hwndHeader != IntPtr.Zero)
			{
				HDITEM* ptr = stackalloc HDITEM[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(HDITEM))];
				ptr->mask = 1;
				int num = 0;
				int num2 = (int)PInvoke.SendMessage(hwndHeader, 4608, 0, 0);
				for (int i = 0; i < num2; i++)
				{
					PInvoke.SendMessage(hwndHeader, 4619, (IntPtr)i, (IntPtr)((void*)ptr));
					num += ptr->cxy;
				}
				return num;
			}
			return -1;
		}

		public unsafe int ScrollPosition
		{
			get
			{
				ListViewMode view = this.View;
				checked
				{
					if (view == ListViewMode.Details)
					{
						POINT* ptr = stackalloc POINT[unchecked((UIntPtr)1) * (UIntPtr)sizeof(POINT)];
						PInvoke.SendMessage(this.Handle, 4137, null, (void*)ptr);
						return ptr->y;
					}
					SCROLLINFO* ptr2 = stackalloc SCROLLINFO[unchecked((UIntPtr)1) * (UIntPtr)sizeof(SCROLLINFO)];
					ptr2->cbSize = sizeof(SCROLLINFO);
					ptr2->fMask = 4;
					if (PInvoke.GetScrollInfo(this.Handle, (view == ListViewMode.List) ? 0 : 1, ptr2))
					{
						return ptr2->nPos;
					}
					return 0;
				}
			}
		}

		public unsafe double ScrollRatio
		{
			get
			{
				SCROLLINFO* ptr = stackalloc SCROLLINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(SCROLLINFO))];
				ptr->cbSize = sizeof(SCROLLINFO);
				ptr->fMask = 7;
				if (PInvoke.GetScrollInfo(this.Handle, (this.View == ListViewMode.List) ? 0 : 1, ptr))
				{
					int num = ptr->nMax - ptr->nMin - ptr->nPage + 1;
					if (num != 0)
					{
						return (double)ptr->nPos / (double)num;
					}
				}
				return 0.0;
			}
		}

		public unsafe bool OnCustomDraw(ref Message msg, DefWndProc defWndProc)
		{
			if (this.View == ListViewMode.Details)
			{
				NMLVCUSTOMDRAW* ptr = (NMLVCUSTOMDRAW*)((void*)msg.LParam);
				int num = (int)ptr->nmcd.dwItemSpec;
				int num2 = num % 2;
				IntPtr hdc = ptr->nmcd.hdc;
				bool isWindows = QEnvironment.IsWindows7;
				int num3 = -1;
				int dwDrawStage = ptr->nmcd.dwDrawStage;
				if (dwDrawStage <= 2)
				{
					if (dwDrawStage != 1)
					{
						if (dwDrawStage == 2)
						{
							if ((!this.fCurrentItemSelected || QEnvironment.LaterThan7) && this.rctFocusedItem != Rectangle.Empty && this.cookieCD == this.currentIDCD)
							{
								CompatibleViewDrawHelper.DrawFocusRectangle(ptr->nmcd.hdc, this.rctFocusedItem, this.fFocusAndSelected);
							}
						}
					}
					else
					{
						ulong num4 = this.currentIDCD + 1UL;
						this.currentIDCD = num4;
						this.cookieCD = num4;
						this.selectedColumnCustomDraw = this.SelectedColumn;
						this.widthViewCustomDraw = PInvoke.GetWindowRect(this.Handle).Width;
						this.hotIndexCustomDraw = (int)PInvoke.SendMessage(this.Handle, 4157, 0, 0);
						this.scrollWidthCustomDraw = PInvoke.GetScrollPos(this.Handle, 0);
						this.columnOrder = this.GetColumnOrder();
						this.colorBackCustomDraw = -1;
						this.colorForeCustomDraw = -1;
						bool focused = this.Focused;
						this.customBackColorDependOnFocus = (focused ? Config.ListViewFocusedBackColor : Config.ListViewBackColor);
						this.customForeColorDependOnFocus = (focused ? Config.ListViewFocusedForeColor : Config.ListViewForeColor);
						this.fNoFullRowSelectCD = Config.Bool(Scts.ViewNoFullRowSelect);
						this.rctFocusedItem = Rectangle.Empty;
						this.columnFormatsCustomDraw = new List<int>();
						this.columnWidthCustomDraw = new List<int>();
						IntPtr intPtr = PInvoke.SendMessage(this.Handle, 4127, 0, 0);
						if (intPtr != IntPtr.Zero)
						{
							HDITEM* ptr2 = stackalloc HDITEM[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(HDITEM))];
							ptr2->mask = 5;
							int num5 = (int)PInvoke.SendMessage(intPtr, 4608, 0, 0);
							for (int i = 0; i < num5; i++)
							{
								PInvoke.SendMessage(intPtr, 4619, (IntPtr)i, (IntPtr)((void*)ptr2));
								this.columnFormatsCustomDraw.Add(ptr2->fmt);
								this.columnWidthCustomDraw.Add(ptr2->cxy);
							}
							RECT* ptr3 = stackalloc RECT[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(RECT))];
							PInvoke.SendMessage(intPtr, 4615, this.selectedColumnCustomDraw, (void*)ptr3);
							Rectangle itemBounds = this.GetItemBounds(0, 0, ListViewItemPortion.Bounds, true);
							this.rctSelectedColumn = new Rectangle(ptr3->left - this.scrollWidthCustomDraw, itemBounds.Y, ptr3->Width, itemBounds.Height);
						}
						msg.Result = (IntPtr)48;
					}
				}
				else
				{
					if (dwDrawStage != 65537)
					{
						if (dwDrawStage != 196609)
						{
							if (dwDrawStage != 196610)
							{
								return true;
							}
							LVITEM* ptr4 = stackalloc LVITEM[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(LVITEM))];
							void* value = stackalloc byte[(UIntPtr)520];
							ptr4->pszText = (IntPtr)value;
							ptr4->cchTextMax = 260;
							ptr4->iItem = num;
							ptr4->iSubItem = ptr->iSubItem;
							ptr4->mask = 9U;
							ptr4->stateMask = LVIS.FOCUSED;
							PInvoke.SendMessage(this.Handle, 4171, IntPtr.Zero, (IntPtr)((void*)ptr4));
							RECT rc = ptr->nmcd.rc;
							if (ptr->iSubItem == 0)
							{
								rc.left += Graphic.ScaleBy(ExplorerManager.WindowScaling, 16);
							}
							bool flag = false;
							bool flag2 = false;
							int num6;
							if (ViewColorManager.Enabled && ViewColorManager.IsValidColor(this.colorBackCustomDraw))
							{
								if (this.selectedColumnCustomDraw == ptr->iSubItem && ViewColorManager.IsSortColumnColorSet && Config.Bool(Scts.ViewSelClmnClrBlendExtClrs))
								{
									num6 = Graphic.BlendCMY(Config.ListViewSortColumnColor, this.colorBackCustomDraw);
									flag = true;
								}
								else
								{
									num6 = this.colorBackCustomDraw;
								}
								flag2 = true;
							}
							else if (ViewColorManager.IsBackColorSet)
							{
								num6 = this.customBackColorDependOnFocus;
								flag2 = true;
							}
							else
							{
								num6 = ptr->clrTextBk;
							}
							if (QEnvironment.InNightMode)
							{
								if (this.Focused)
								{
									num3 = ColorTranslator.ToWin32((this.fCurrentItemFocused || this.fCurrentItemHot || this.fCurrentItemDropHilited) ? ShellColors.ViewSelectionAndFocused : ShellColors.ViewSelection);
								}
								else
								{
									num3 = ColorTranslator.ToWin32((this.fCurrentItemFocused || this.fCurrentItemHot || this.fCurrentItemDropHilited) ? ShellColors.ViewSelectionAndFocused : ShellColors.ViewSelectionInactive);
								}
								num6 = (flag2 ? Graphic.BlendCMY(num6, num3) : num3);
							}
							if (QEnvironment.RightToLeft)
							{
								Graphic.FillRectangleRTL(hdc, ColorTranslator.FromWin32(num6), rc.ToRectangle());
							}
							else
							{
								using (Graphics graphics = Graphics.FromHdc(hdc))
								{
									using (SolidBrush solidBrush = new SolidBrush(ColorTranslator.FromWin32(num6)))
									{
										graphics.FillRectangle(solidBrush, rc.ToRectangle());
									}
								}
							}
							TextFormatFlags textFormatFlags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
							if (QEnvironment.RightToLeft)
							{
								textFormatFlags |= TextFormatFlags.RightToLeft;
							}
							if (this.columnFormatsCustomDraw.Count > ptr->iSubItem && (this.columnFormatsCustomDraw[ptr->iSubItem] & 1) == 1)
							{
								textFormatFlags |= TextFormatFlags.Right;
								rc.right -= 6;
							}
							else if (ptr->iSubItem == 0)
							{
								rc.left += 2;
								rc.right -= 2;
							}
							else
							{
								rc.left += 6;
								rc.right -= 6;
							}
							int num7;
							if ((ptr->clrText == QEnvironment.NTFSCompressionColor || ptr->clrText == QEnvironment.NTFSEncryptionColor) && !Config.Bool(Scts.ViewExtClrOverwritesNTFSClr))
							{
								num7 = ptr->clrText;
							}
							else if (ViewColorManager.Enabled && ViewColorManager.IsValidColor(this.colorForeCustomDraw))
							{
								num7 = this.colorForeCustomDraw;
							}
							else if (ViewColorManager.IsValidColor(this.customForeColorDependOnFocus))
							{
								num7 = this.customForeColorDependOnFocus;
							}
							else
							{
								num7 = ptr->clrText;
							}
							if (flag && !Graphic.DistinctColors(num7, num6))
							{
								num7 ^= 16777215;
							}
							int crColor = PInvoke.SetTextColor(hdc, num7);
							PInvoke.DrawTextExW(hdc, ptr4->pszText, -1, ref rc, (int)textFormatFlags, IntPtr.Zero);
							PInvoke.SetTextColor(hdc, crColor);
							return true;
						}
					}
					else
					{
						IFolderView folderView = null;
						try
						{
							this.fCurrentItemSelected = (IntPtr.Zero != PInvoke.SendMessage(this.Handle, 4140, num, 2));
							this.fCurrentItemHot = (num == this.hotIndexCustomDraw);
							this.fCurrentItemFocused = ((ptr->nmcd.uItemState & CDIS.FOCUS) > (CDIS)0);
							this.fCurrentItemDropHilited = ((ptr->nmcd.uItemState & CDIS.DROPHILITED) > (CDIS)0);
							this.fOriginalSelectionColors = (CompatibleView.UseOriginalSelectionColor && (this.fCurrentItemSelected || this.fCurrentItemDropHilited || this.fCurrentItemHot));
							bool flag3 = false;
							Rectangle rct = Rectangle.Empty;
							Rectangle rectangle = ptr->nmcd.rc.ToRectangle();
							if (this.fCurrentItemFocused)
							{
								this.rctFocusedItem = ((this.fCurrentItemSelected && isWindows) ? Rectangle.Empty : rectangle);
								this.fFocusAndSelected = this.fCurrentItemSelected;
								this.fSubItemPrePaintRequired = this.fNoFullRowSelectCD;
								flag3 = (this.fCurrentItemSelected && !this.fNoFullRowSelectCD);
							}
							else
							{
								this.fSubItemPrePaintRequired = false;
								this.fFocusAndSelected = false;
							}
							if (isWindows)
							{
								if (flag3)
								{
									CompatibleViewDrawHelper.DrawItemBackground(hdc, rectangle, this.FocusColorDetails, false);
									if (this.selectedColumnCustomDraw != -1 && ViewColorManager.IsSortColumnColorSet)
									{
										Rectangle rct2 = new Rectangle(this.rctSelectedColumn.X, ptr->nmcd.rc.top, this.rctSelectedColumn.Width, this.rctSelectedColumn.Height);
										CompatibleViewDrawHelper.DrawItemBackground(hdc, rct2, CompatibleView.MakeFocusAndSelectedBackColor(Config.ListViewSortColumnColor, this.FocusColorDetails), false);
									}
								}
								else if (this.fFocusAndSelected)
								{
									rct = this.GetItemBounds(num, 0, ListViewItemPortion.SelectBounds, true);
									DrawingUtil.ShrinkFar(ref rct, 3, QEnvironment.RightToLeft);
									int color = (this.selectedColumnCustomDraw == 0 && ViewColorManager.IsSortColumnColorSet) ? CompatibleView.MakeFocusAndSelectedBackColor(Config.ListViewSortColumnColor, this.FocusColorDetails) : this.FocusColorDetails;
									CompatibleViewDrawHelper.DrawItemBackground(hdc, rct, color, false);
								}
							}
							if (this.fOriginalSelectionColors && !this.fNoFullRowSelectCD)
							{
								num3 = this.MakeOriginalSelectionColors();
							}
							folderView = this.CreateObjectForCustomDraw();
							if (ViewColorManager.Enabled && ViewColorManager.TryGetColors(folderView, this.IsDesktop, num, FOLDERVIEWMODE.FVM_DETAILS, out this.colorForeCustomDraw, out this.colorBackCustomDraw) && ViewColorManager.IsValidColor(this.colorBackCustomDraw))
							{
								defWndProc(ref msg);
								Rectangle rct3 = ptr->nmcd.rc.ToRectangle();
								rct3.Width = this.widthViewCustomDraw;
								rct3.X = 0;
								CompatibleViewDrawHelper.DrawItemBackground(hdc, rct3, CompatibleView.MakeFocusAndSelectedBackColor(this.colorBackCustomDraw, num3), false);
								if (isWindows)
								{
									if (flag3)
									{
										CompatibleViewDrawHelper.DrawItemBackground(hdc, rectangle, CompatibleView.MakeFocusAndSelectedBackColor(this.colorBackCustomDraw, this.FocusColorDetails), false);
									}
									else if (this.fFocusAndSelected)
									{
										CompatibleViewDrawHelper.DrawItemBackground(hdc, rct, CompatibleView.MakeFocusAndSelectedBackColor(this.colorBackCustomDraw, this.FocusColorDetails), false);
									}
								}
								if (this.selectedColumnCustomDraw != -1 && ViewColorManager.IsSortColumnColorSet && (Config.Bool(Scts.ViewSelClmnClrOverExtClrs) || Config.Bool(Scts.ViewSelClmnClrBlendExtClrs)))
								{
									int num8 = Config.Bool(Scts.ViewSelClmnClrBlendExtClrs) ? Graphic.BlendCMY(Config.ListViewSortColumnColor, this.colorBackCustomDraw) : Config.ListViewSortColumnColor;
									num8 = CompatibleView.MakeFocusAndSelectedBackColor(num8, num3);
									if (isWindows && flag3)
									{
										num8 = CompatibleView.MakeFocusAndSelectedBackColor(num8, this.FocusColorDetails);
									}
									Rectangle rct4 = new Rectangle(this.rctSelectedColumn.X, ptr->nmcd.rc.top, this.rctSelectedColumn.Width, this.rctSelectedColumn.Height);
									CompatibleViewDrawHelper.DrawItemBackground(hdc, rct4, num8, false);
									if (isWindows && this.selectedColumnCustomDraw == 0 && this.fFocusAndSelected && this.fNoFullRowSelectCD)
									{
										CompatibleViewDrawHelper.DrawItemBackground(hdc, rct, CompatibleView.MakeFocusAndSelectedBackColor(num8, this.FocusColorDetails), false);
									}
								}
								Color color2 = QEnvironment.InNightMode ? ShellColors.Border : CompatibleViewDrawHelper.GridLineColor;
								if (QEnvironment.RightToLeft)
								{
									int num9 = -this.scrollWidthCustomDraw;
									for (int j = 0; j < this.columnOrder.Length; j++)
									{
										num9 += this.columnWidthCustomDraw[this.columnOrder[j]];
										Graphic.DrawLineRTL(hdc, Graphic.Blend(ColorTranslator.FromWin32(this.colorBackCustomDraw), color2), new Point(num9 - 1, ptr->nmcd.rc.top), new Point(num9 - 1, ptr->nmcd.rc.bottom - 1));
									}
								}
								else
								{
									using (Graphics graphics2 = Graphics.FromHdc(hdc))
									{
										using (Pen pen = new Pen(color2))
										{
											int num10 = -this.scrollWidthCustomDraw;
											for (int k = 0; k < this.columnOrder.Length; k++)
											{
												num10 += this.columnWidthCustomDraw[this.columnOrder[k]];
												graphics2.DrawLine(pen, num10 - 1, ptr->nmcd.rc.top, num10 - 1, ptr->nmcd.rc.bottom - 1);
											}
										}
									}
								}
								msg.Result = (IntPtr)32;
								this.fSubItemPrePaintRequired = false;
								return true;
							}
							if (ViewColorManager.IsBackColorSet)
							{
								defWndProc(ref msg);
								msg.Result = (IntPtr)32;
								this.fSubItemPrePaintRequired = false;
								return true;
							}
							if (ViewColorManager.IsValidColor(this.colorForeCustomDraw))
							{
								ptr->clrText = this.colorForeCustomDraw;
								if (num3 != -1)
								{
									defWndProc(ref msg);
									Rectangle rct5 = ptr->nmcd.rc.ToRectangle();
									rct5.Width = this.widthViewCustomDraw;
									rct5.X = 0;
									CompatibleViewDrawHelper.DrawItemBackground(hdc, rct5, num3, false);
									msg.Result = (IntPtr)34;
								}
								else if (this.fSubItemPrePaintRequired)
								{
									msg.Result = (IntPtr)34;
								}
								else
								{
									msg.Result = (IntPtr)2;
								}
								return true;
							}
							if (ViewColorManager.IsValidColor(this.customForeColorDependOnFocus))
							{
								ptr->clrText = this.customForeColorDependOnFocus;
								if (this.fSubItemPrePaintRequired)
								{
									msg.Result = (IntPtr)34;
								}
								else
								{
									msg.Result = (IntPtr)2;
								}
								return true;
							}
							if (this.fSubItemPrePaintRequired)
							{
								msg.Result = (IntPtr)32;
								return true;
							}
							if (this.fOriginalSelectionColors)
							{
								if (num3 != -1)
								{
									defWndProc(ref msg);
									Rectangle rct6 = ptr->nmcd.rc.ToRectangle();
									rct6.Width = this.widthViewCustomDraw;
									rct6.X = 0;
									CompatibleViewDrawHelper.DrawItemBackground(hdc, rct6, num3, false);
								}
								msg.Result = (IntPtr)32;
								return true;
							}
							msg.Result = (IntPtr)0;
							return false;
						}
						finally
						{
							if (folderView != null)
							{
								Marshal.ReleaseComObject(folderView);
							}
						}
					}
					if (ptr->iSubItem == 0)
					{
						this.fSubItemPrePaintRequired = false;
						if (this.fNoFullRowSelectCD && this.fCurrentItemFocused)
						{
							this.rctFocusedItem = ((this.fCurrentItemSelected && isWindows) ? Rectangle.Empty : ptr->nmcd.rc.ToRectangle());
							DrawingUtil.ShrinkLeft(ref this.rctFocusedItem, Graphic.ScaleBy(ExplorerManager.WindowScaling, 16));
						}
						else if (this.fSubItemPrePaintRequired)
						{
							return true;
						}
					}
					else if (this.fSubItemPrePaintRequired)
					{
						return true;
					}
					if ((this.fCurrentItemHot || this.fCurrentItemDropHilited || this.fCurrentItemSelected) && (!this.fNoFullRowSelectCD || ptr->iSubItem == 0))
					{
						if (this.fOriginalSelectionColors)
						{
							msg.Result = (IntPtr)16;
						}
						else if ((ptr->clrText == QEnvironment.NTFSCompressionColor || ptr->clrText == QEnvironment.NTFSEncryptionColor) && !Config.Bool(Scts.ViewExtClrOverwritesNTFSClr))
						{
							msg.Result = (IntPtr)0;
						}
						else if (ViewColorManager.Enabled && ViewColorManager.IsValidColor(this.colorForeCustomDraw))
						{
							ptr->clrText = this.colorForeCustomDraw;
							msg.Result = (IntPtr)2;
						}
						else if (ViewColorManager.IsValidColor(this.customForeColorDependOnFocus))
						{
							ptr->clrText = this.customForeColorDependOnFocus;
							msg.Result = (IntPtr)2;
						}
						else
						{
							msg.Result = (IntPtr)0;
						}
					}
					else if (ptr->iSubItem == this.selectedColumnCustomDraw && ViewColorManager.Enabled && ViewColorManager.IsValidColor(this.colorBackCustomDraw))
					{
						if (this.selectedColumnCustomDraw != -1 && ViewColorManager.IsSortColumnColorSet && Config.Bool(Scts.ViewSelClmnClrOverExtClrs))
						{
							if (ViewColorManager.IsValidColor(this.colorForeCustomDraw))
							{
								ptr->clrText = this.colorForeCustomDraw;
								msg.Result = (IntPtr)2;
							}
							else if (ViewColorManager.IsValidColor(this.customForeColorDependOnFocus))
							{
								ptr->clrText = this.customForeColorDependOnFocus;
								msg.Result = (IntPtr)2;
							}
							else
							{
								msg.Result = (IntPtr)0;
							}
						}
						else
						{
							msg.Result = (IntPtr)16;
						}
					}
					else
					{
						bool flag4 = false;
						if (ViewColorManager.Enabled)
						{
							if ((ptr->clrText != QEnvironment.NTFSCompressionColor && ptr->clrText != QEnvironment.NTFSEncryptionColor) || Config.Bool(Scts.ViewExtClrOverwritesNTFSClr))
							{
								if (ViewColorManager.IsValidColor(this.colorForeCustomDraw))
								{
									ptr->clrText = this.colorForeCustomDraw;
									flag4 = true;
								}
								else if (ViewColorManager.IsValidColor(this.customForeColorDependOnFocus))
								{
									ptr->clrText = this.customForeColorDependOnFocus;
									flag4 = true;
								}
							}
						}
						else if (ViewColorManager.IsValidColor(this.customForeColorDependOnFocus))
						{
							ptr->clrText = this.customForeColorDependOnFocus;
							flag4 = true;
						}
						if (ViewColorManager.Enabled && ViewColorManager.IsValidColor(this.colorBackCustomDraw))
						{
							ptr->clrTextBk = this.colorBackCustomDraw;
							flag4 = true;
						}
						else if (ViewColorManager.IsBackColorSet)
						{
							ptr->clrTextBk = this.customBackColorDependOnFocus;
							flag4 = true;
						}
						if (flag4)
						{
							msg.Result = (IntPtr)2;
						}
					}
				}
			}
			else
			{
				this.OnCustomDrawForViews(ref msg, defWndProc);
			}
			return true;
		}

		unsafe void OnCustomDrawForViews(ref Message msg, DefWndProc defWndProc)
		{
			NMLVCUSTOMDRAW* ptr = (NMLVCUSTOMDRAW*)((void*)msg.LParam);
			int num = (int)ptr->nmcd.dwItemSpec;
			bool flag = false;
			int dwDrawStage = ptr->nmcd.dwDrawStage;
			if (dwDrawStage <= 2)
			{
				if (dwDrawStage == 1)
				{
					ulong num2 = this.currentIDCD + 1UL;
					this.currentIDCD = num2;
					this.cookieCD = num2;
					this.currentViewCustomDraw = this.shellBrowser.GetCurrentViewMode();
					this.colorBackCustomDraw = -1;
					this.colorForeCustomDraw = -1;
					if (!this.IsDesktop)
					{
						bool focused = this.Focused;
						this.customBackColorDependOnFocus = (focused ? Config.ListViewFocusedBackColor : Config.ListViewBackColor);
						this.customForeColorDependOnFocus = (focused ? Config.ListViewFocusedForeColor : Config.ListViewForeColor);
					}
					this.rctFocusedItem = Rectangle.Empty;
					msg.Result = (IntPtr)48;
					return;
				}
				if (dwDrawStage != 2)
				{
					return;
				}
				if (this.CurrentViewIsTileOrContent)
				{
					int iItem = (int)PInvoke.SendMessage(this.Handle, 4108, -1, 1);
					this.rctFocusedItem = this.GetItemBounds(iItem, 0, ListViewItemPortion.Bounds, true);
				}
				if (this.rctFocusedItem != Rectangle.Empty && this.cookieCD == this.currentIDCD)
				{
					CompatibleViewDrawHelper.DrawFocusRectangle(ptr->nmcd.hdc, this.rctFocusedItem, false);
				}
			}
			else
			{
				if (dwDrawStage != 65537)
				{
					if (dwDrawStage != 196609)
					{
						return;
					}
				}
				else
				{
					IFolderView folderView = null;
					try
					{
						this.fSubItemPrePaintRequired = false;
						this.fCurrentItemSelected = (IntPtr.Zero != PInvoke.SendMessage(this.Handle, 4140, num, 2));
						int num3 = -1;
						if ((ptr->nmcd.uItemState & CDIS.FOCUS) != (CDIS)0)
						{
							this.rctFocusedItem = ptr->nmcd.rc.ToRectangle();
							if (this.fCurrentItemSelected && Graphic.IsVisualStyleEnabled)
							{
								num3 = this.FocusColor;
							}
						}
						if (num3 != -1)
						{
							Rectangle rct = ptr->nmcd.rc.ToRectangle();
							CompatibleViewDrawHelper.DrawItemBackground(ptr->nmcd.hdc, rct, num3, !QEnvironment.LaterThan7);
							ptr->clrFace = (ptr->clrTextBk = num3);
						}
						folderView = this.CreateObjectForCustomDraw();
						if (ViewColorManager.Enabled && ViewColorManager.TryGetColors(folderView, this.IsDesktop, num, this.currentViewCustomDraw, out this.colorForeCustomDraw, out this.colorBackCustomDraw))
						{
							if (ViewColorManager.IsValidColor(this.colorForeCustomDraw))
							{
								defWndProc(ref msg);
								if ((ptr->clrText != QEnvironment.NTFSCompressionColor && ptr->clrText != QEnvironment.NTFSEncryptionColor) || Config.Bool(Scts.ViewExtClrOverwritesNTFSClr))
								{
									ptr->clrText = this.colorForeCustomDraw;
								}
								flag = true;
							}
							else if (!this.IsDesktop && ViewColorManager.IsValidColor(this.customForeColorDependOnFocus))
							{
								defWndProc(ref msg);
								if ((ptr->clrText != QEnvironment.NTFSCompressionColor && ptr->clrText != QEnvironment.NTFSEncryptionColor) || Config.Bool(Scts.ViewExtClrOverwritesNTFSClr))
								{
									ptr->clrText = this.customForeColorDependOnFocus;
								}
								flag = true;
							}
							if (ViewColorManager.IsValidColor(this.colorBackCustomDraw))
							{
								if (num3 != -1)
								{
									CompatibleViewDrawHelper.DrawItemBackground(ptr->nmcd.hdc, ptr->nmcd.rc.ToRectangle(), num3, !QEnvironment.LaterThan7);
								}
								Rectangle rct2 = (this.currentViewCustomDraw == FOLDERVIEWMODE.FVM_ICON || this.currentViewCustomDraw == FOLDERVIEWMODE.FVM_SMALLICON) ? this.GetItemBounds(num, 0, ListViewItemPortion.Label, true) : ptr->nmcd.rc.ToRectangle();
								CompatibleViewDrawHelper.DrawItemBackground(ptr->nmcd.hdc, rct2, CompatibleView.MakeFocusAndSelectedBackColor(this.colorBackCustomDraw, num3), false);
								ptr->clrFace = (ptr->clrTextBk = this.colorBackCustomDraw);
								if (num3 != -1)
								{
									ptr->clrFace = (ptr->clrTextBk = Graphic.BlendCMY(num3, ptr->clrFace));
								}
								flag = true;
							}
						}
						else if (!this.IsDesktop && ViewColorManager.IsValidColor(this.customForeColorDependOnFocus))
						{
							defWndProc(ref msg);
							if ((ptr->clrText != QEnvironment.NTFSCompressionColor && ptr->clrText != QEnvironment.NTFSEncryptionColor) || Config.Bool(Scts.ViewExtClrOverwritesNTFSClr))
							{
								ptr->clrText = this.customForeColorDependOnFocus;
							}
							flag = true;
						}
						if (!this.IsDesktop && ViewColorManager.IsBackColorSet && (!flag || !ViewColorManager.IsValidColor(this.colorBackCustomDraw)))
						{
							if (num3 != -1)
							{
								CompatibleViewDrawHelper.DrawItemBackground(ptr->nmcd.hdc, ptr->nmcd.rc.ToRectangle(), Graphic.BlendCMY(num3, this.customBackColorDependOnFocus), false);
							}
							Rectangle rct3 = (this.currentViewCustomDraw == FOLDERVIEWMODE.FVM_ICON || this.currentViewCustomDraw == FOLDERVIEWMODE.FVM_SMALLICON) ? this.GetItemBounds(num, 0, ListViewItemPortion.Label, true) : ptr->nmcd.rc.ToRectangle();
							CompatibleViewDrawHelper.DrawItemBackground(ptr->nmcd.hdc, rct3, CompatibleView.MakeFocusAndSelectedBackColor(this.customBackColorDependOnFocus, num3), false);
							ptr->clrFace = (ptr->clrTextBk = this.customBackColorDependOnFocus);
							if (num3 != -1)
							{
								ptr->clrFace = (ptr->clrTextBk = Graphic.BlendCMY(num3, ptr->clrFace));
							}
							flag = true;
						}
						if (!flag)
						{
							msg.Result = (IntPtr)0;
							return;
						}
						if (this.CurrentViewIsTileOrContent)
						{
							msg.Result = (IntPtr)34;
							return;
						}
						msg.Result = (IntPtr)2;
						return;
					}
					finally
					{
						if (folderView != null)
						{
							Marshal.ReleaseComObject(folderView);
						}
					}
				}
				if (ViewColorManager.Enabled)
				{
					if (ViewColorManager.IsValidColor(this.colorForeCustomDraw))
					{
						ptr->clrText = this.colorForeCustomDraw;
						flag = true;
					}
					else if (!this.IsDesktop && ViewColorManager.IsValidColor(this.customForeColorDependOnFocus))
					{
						ptr->clrText = this.customForeColorDependOnFocus;
						flag = true;
					}
					if (ViewColorManager.IsValidColor(this.colorBackCustomDraw))
					{
						ptr->clrFace = (ptr->clrTextBk = this.colorBackCustomDraw);
						flag = true;
					}
				}
				else if (!this.IsDesktop && ViewColorManager.IsValidColor(this.customForeColorDependOnFocus))
				{
					ptr->clrText = this.customForeColorDependOnFocus;
					flag = true;
				}
				if (!this.IsDesktop && ViewColorManager.IsBackColorSet && (!flag || !ViewColorManager.IsValidColor(this.colorBackCustomDraw)))
				{
					ptr->clrFace = (ptr->clrTextBk = this.customBackColorDependOnFocus);
					flag = true;
				}
				if (flag)
				{
					msg.Result = (IntPtr)2;
					return;
				}
			}
		}

		IFolderView CreateObjectForCustomDraw()
		{
			IShellView shellView;
			if (ViewColorManager.Enabled && this.shellBrowser != null && this.shellBrowser != null && this.shellBrowser.QueryActiveShellView(out shellView) == 0 && shellView != null)
			{
				IFolderView folderView = shellView as IFolderView;
				if (folderView != null)
				{
					return folderView;
				}
				Marshal.ReleaseComObject(shellView);
			}
			return null;
		}

		static int MakeFocusAndSelectedBackColor(int baseColor, int colorFocusAndSelected)
		{
			if (colorFocusAndSelected != -1)
			{
				return Graphic.BlendCMY(baseColor, colorFocusAndSelected);
			}
			return baseColor;
		}

		int FocusColor
		{
			get
			{
				if (!QEnvironment.LaterThan7)
				{
					if (!this.IsDesktop)
					{
						return 16762779;
					}
					return 14483456;
				}
				else
				{
					if (this.IsDesktop)
					{
						return CompatibleView.COLOR_FOCUSANDSELECTED_DESKTOP_10;
					}
					if (!QEnvironment.InNightMode)
					{
						return 16773867;
					}
					return ColorTranslator.ToWin32(ShellColors.ViewSelectionAndFocused);
				}
			}
		}

		int FocusColorDetails
		{
			get
			{
				if (!QEnvironment.LaterThan7)
				{
					return 16769740;
				}
				return this.FocusColor;
			}
		}

		bool CurrentViewIsTileOrContent
		{
			get
			{
				return this.currentViewCustomDraw == FOLDERVIEWMODE.FVM_CONTENT || this.currentViewCustomDraw == FOLDERVIEWMODE.FVM_TILE;
			}
		}

		static int MakeDesktopFocusedColor()
		{
			if (!string.IsNullOrEmpty(QEnvironment.WallpaperPath))
			{
				return -1;
			}
			int colorRef = ViewColorManager.BackgroundColorCache.ColorRef;
			if (colorRef == -1)
			{
				return 16777215;
			}
			if (colorRef == 0)
			{
				return 1052688;
			}
			int[] array = new int[]
			{
				colorRef & 255,
				(colorRef & 65280) >> 8,
				(colorRef & 16711680) >> 16
			};
			for (int i = 0; i < 3; i++)
			{
				if (array[i] > 10)
				{
					array[i] -= 10;
				}
				else
				{
					array[i] = 0;
				}
			}
			return (int)((byte)array[0]) | (int)((byte)array[1]) << 8 | (int)((byte)array[2]) << 16;
		}

		public static void UpdateDesktopFocusedColor()
		{
			CompatibleView.COLOR_FOCUSANDSELECTED_DESKTOP_10 = CompatibleView.MakeDesktopFocusedColor();
		}

		int MakeOriginalSelectionColors()
		{
			if (this.Focused)
			{
				return ColorTranslator.ToWin32((this.fCurrentItemFocused || this.fCurrentItemDropHilited || this.fCurrentItemHot) ? ShellColors.ViewSelectionAndFocused : ShellColors.ViewSelection);
			}
			return ColorTranslator.ToWin32((this.fCurrentItemFocused || this.fCurrentItemDropHilited || this.fCurrentItemHot) ? ShellColors.ViewSelectionAndFocused : ShellColors.ViewSelectionInactive);
		}

		static bool UseOriginalSelectionColor
		{
			get
			{
				return QEnvironment.InNightMode;
			}
		}

		public void EnableDarkTheme()
		{
			if (QEnvironment.InNightMode)
			{
				PInvoke.SetWindowTheme(this.Handle, "DarkMode_Explorer", null);
				PInvoke.SetWindowTheme(PInvoke.SendMessage(this.Handle, 4127, 0, 0), "Explorer", null);
			}
		}

		IShellBrowser shellBrowser;

		const string DEBUGCATEGORY = "CompatibleView";

		int selectedColumnCustomDraw;

		int widthViewCustomDraw;

		int hotIndexCustomDraw;

		int scrollWidthCustomDraw;

		int colorForeCustomDraw;

		int colorBackCustomDraw;

		int customBackColorDependOnFocus;

		int customForeColorDependOnFocus;

		bool fNoFullRowSelectCD;

		bool fFocusAndSelected;

		bool fCurrentItemSelected;

		bool fCurrentItemFocused;

		bool fCurrentItemHot;

		bool fCurrentItemDropHilited;

		bool fOriginalSelectionColors;

		bool fSubItemPrePaintRequired;

		Rectangle rctSelectedColumn;

		Rectangle rctFocusedItem;

		int[] columnOrder;

		List<int> columnFormatsCustomDraw;

		List<int> columnWidthCustomDraw;

		FOLDERVIEWMODE currentViewCustomDraw;

		ulong cookieCD;

		ulong currentIDCD;

		const int COLOR_FOCUSANDSELECTED = 16762779;

		const int COLOR_FOCUSANDSELECTED_DETAILS = 16769740;

		const int COLOR_FOCUSANDSELECTED_DESKTOP = 14483456;

		const int COLOR_FOCUSANDSELECTED_10 = 16773867;

		static int COLOR_FOCUSANDSELECTED_DESKTOP_10 = CompatibleView.MakeDesktopFocusedColor();
	}
}
