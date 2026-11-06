using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class ComExtensionMethods
	{
		public static int GetCurFolder(this IShellFolder shellFolder, out IntPtr pidl)
		{
			pidl = IntPtr.Zero;
			IPersistFolder2 persistFolder = shellFolder as IPersistFolder2;
			if (persistFolder != null && persistFolder.GetCurFolder(out pidl) == 0 && pidl != IntPtr.Zero)
			{
				return 0;
			}
			return -2147467259;
		}

		public static int GetDisplayNameOf(this IShellFolder shellFolder, IntPtr pidl, SHGDNF uFlags, out string str)
		{
			StringBuilder stringBuilder = new StringBuilder(260);
			STRRET strret;
			if (shellFolder.GetDisplayNameOf(pidl, uFlags, out strret) == 0)
			{
				PInvoke.StrRetToBuf(ref strret, pidl, stringBuilder, stringBuilder.Capacity);
				str = stringBuilder.ToString();
				return 0;
			}
			str = null;
			return -2147467259;
		}

		public static bool GetDataObjectOf(this IShellFolder shellFolder, IntPtr[] apidl, out IDataObject ppv)
		{
			ppv = null;
			uint num = 0U;
			object obj;
			if (MCR.SUCCEEDED(shellFolder.GetUIObjectOf(IntPtr.Zero, apidl.Length, apidl, COMGUIDS.IID_IDataObject, ref num, out obj)))
			{
				IDataObject dataObject = obj as IDataObject;
				if (dataObject != null)
				{
					ppv = dataObject;
					return true;
				}
				if (obj != null)
				{
					QMarshal.ReleaseComObject(obj);
				}
			}
			return false;
		}

		public static object GetUIObjectOf(this IShellFolder shellFolder, IntPtr[] apidl, Guid riid)
		{
			uint num = 0U;
			object result;
			if (shellFolder.GetUIObjectOf(IntPtr.Zero, apidl.Length, apidl, riid, ref num, out result) == 0)
			{
				return result;
			}
			return null;
		}

		public static List<ShellItem> GetSelection(this IShellView shellView, out ShellItem siFocused, bool fGetFocused = true)
		{
			siFocused = null;
			List<ShellItem> list = new List<ShellItem>();
			IEnumIDList enumIDList = null;
			IntPtr zero = IntPtr.Zero;
			try
			{
				IFolderView folderView = shellView as IFolderView;
				if (folderView != null && MCR.SUCCEEDED(folderView.GetCurFolder(out zero)))
				{
					if (fGetFocused)
					{
						IntPtr zero2 = IntPtr.Zero;
						int iItemIndex;
						if (MCR.SUCCEEDED(folderView.GetFocusedItem(out iItemIndex)) && MCR.SUCCEEDED(folderView.Item(iItemIndex, out zero2)) && zero2 != IntPtr.Zero)
						{
							siFocused = new ShellItem(zero, zero2);
							PInvoke.CoTaskMemFree(zero2);
						}
					}
					if (folderView.GetEnumIDList(SVGIO.SELECTION, out enumIDList) == 0)
					{
						IntPtr intPtr;
						int num;
						while (enumIDList.Next(1, out intPtr, out num) == 0)
						{
							if (intPtr != IntPtr.Zero)
							{
								list.Add(new ShellItem(zero, intPtr));
								PInvoke.CoTaskMemFree(intPtr);
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (enumIDList != null)
				{
					Marshal.ReleaseComObject(enumIDList);
				}
				if (zero != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(zero);
				}
			}
			return list;
		}

		public static List<ShellItem> GetSelection(this IShellView shellView)
		{
			ShellItem shellItem;
			return shellView.GetSelection(out shellItem, false);
		}

		public static List<byte[]> GetSelectionIDL(this IShellView shellView, out byte[] focused, bool fAbsolute = true)
		{
			focused = null;
			List<byte[]> list = new List<byte[]>();
			IEnumIDList enumIDList = null;
			IntPtr zero = IntPtr.Zero;
			try
			{
				IFolderView folderView = shellView as IFolderView;
				if (folderView != null && (!fAbsolute || MCR.SUCCEEDED(folderView.GetCurFolder(out zero))))
				{
					IntPtr zero2 = IntPtr.Zero;
					int iItemIndex;
					if (MCR.SUCCEEDED(folderView.GetFocusedItem(out iItemIndex)) && MCR.SUCCEEDED(folderView.Item(iItemIndex, out zero2)) && zero2 != IntPtr.Zero)
					{
						if (fAbsolute)
						{
							using (ShellItem shellItem = new ShellItem(zero, zero2))
							{
								focused = shellItem.IDL;
								goto IL_95;
							}
						}
						focused = ShellMethods.GetIDLData(zero2);
						IL_95:
						PInvoke.CoTaskMemFree(zero2);
					}
					if (folderView.GetEnumIDList(SVGIO.SELECTION, out enumIDList) == 0)
					{
						IntPtr intPtr;
						int num;
						while (enumIDList.Next(1, out intPtr, out num) == 0)
						{
							if (intPtr != IntPtr.Zero)
							{
								try
								{
									if (fAbsolute)
									{
										using (ShellItem shellItem2 = new ShellItem(zero, intPtr))
										{
											if (!ShellMethods.IsIDLNullOrEmpty(shellItem2.IDL))
											{
												list.Add(shellItem2.IDL);
											}
											continue;
										}
									}
									byte[] idldata = ShellMethods.GetIDLData(intPtr);
									if (!ShellMethods.IsIDLNullOrEmpty(idldata))
									{
										list.Add(idldata);
									}
								}
								finally
								{
									PInvoke.CoTaskMemFree(intPtr);
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (enumIDList != null)
				{
					Marshal.ReleaseComObject(enumIDList);
				}
				if (zero != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(zero);
				}
			}
			return list;
		}

		public static List<byte[]> GetSelectionIDL(this IShellView shellView, out byte[] focused, out ItemIDList selectionMark, bool fAbsolute = true)
		{
			focused = null;
			selectionMark = null;
			List<byte[]> list = new List<byte[]>();
			IEnumIDList enumIDList = null;
			IntPtr zero = IntPtr.Zero;
			try
			{
				IFolderView folderView = shellView as IFolderView;
				if (folderView != null && (!fAbsolute || MCR.SUCCEEDED(folderView.GetCurFolder(out zero))))
				{
					IntPtr zero2 = IntPtr.Zero;
					int iItemIndex;
					if (MCR.SUCCEEDED(folderView.GetFocusedItem(out iItemIndex)) && MCR.SUCCEEDED(folderView.Item(iItemIndex, out zero2)) && zero2 != IntPtr.Zero)
					{
						if (fAbsolute)
						{
							using (ShellItem shellItem = new ShellItem(zero, zero2))
							{
								focused = shellItem.IDL;
								goto IL_98;
							}
						}
						focused = ShellMethods.GetIDLData(zero2);
						IL_98:
						PInvoke.CoTaskMemFree(zero2);
					}
					IntPtr zero3 = IntPtr.Zero;
					int iItemIndex2;
					if (MCR.SUCCEEDED(folderView.GetSelectionMarkedItem(out iItemIndex2)) && MCR.SUCCEEDED(folderView.Item(iItemIndex2, out zero3)) && zero3 != IntPtr.Zero)
					{
						if (fAbsolute)
						{
							using (ShellItem shellItem2 = new ShellItem(zero, zero3))
							{
								selectionMark = shellItem2.ItemIDList;
								goto IL_106;
							}
						}
						selectionMark = (ItemIDList)ShellMethods.GetIDLData(zero3);
						IL_106:
						PInvoke.CoTaskMemFree(zero3);
					}
					if (folderView.GetEnumIDList(SVGIO.SELECTION, out enumIDList) == 0)
					{
						IntPtr intPtr;
						int num;
						while (enumIDList.Next(1, out intPtr, out num) == 0)
						{
							if (intPtr != IntPtr.Zero)
							{
								try
								{
									if (fAbsolute)
									{
										using (ShellItem shellItem3 = new ShellItem(zero, intPtr))
										{
											if (!ShellMethods.IsIDLNullOrEmpty(shellItem3.IDL))
											{
												list.Add(shellItem3.IDL);
											}
											continue;
										}
									}
									byte[] idldata = ShellMethods.GetIDLData(intPtr);
									if (!ShellMethods.IsIDLNullOrEmpty(idldata))
									{
										list.Add(idldata);
									}
								}
								finally
								{
									PInvoke.CoTaskMemFree(intPtr);
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (enumIDList != null)
				{
					Marshal.ReleaseComObject(enumIDList);
				}
				if (zero != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(zero);
				}
			}
			return list;
		}

		public static IList<ItemIDList> GetSelectionIDL(this IShellView shellView, out ItemIDList focused, bool fAbsolute = true, Predicate<ShellItem> predicateAbs = null)
		{
			focused = null;
			List<ItemIDList> list = new List<ItemIDList>();
			IEnumIDList enumIDList = null;
			IntPtr zero = IntPtr.Zero;
			try
			{
				IFolderView folderView = shellView as IFolderView;
				if (folderView != null && (!fAbsolute || MCR.SUCCEEDED(folderView.GetCurFolder(out zero))))
				{
					IntPtr zero2 = IntPtr.Zero;
					int iItemIndex;
					if (MCR.SUCCEEDED(folderView.GetFocusedItem(out iItemIndex)) && MCR.SUCCEEDED(folderView.Item(iItemIndex, out zero2)) && zero2 != IntPtr.Zero)
					{
						if (fAbsolute)
						{
							using (ShellItem shellItem = new ShellItem(zero, zero2))
							{
								focused = shellItem;
								goto IL_9A;
							}
						}
						focused = (ItemIDList)ShellMethods.GetIDLData(zero2);
						IL_9A:
						PInvoke.CoTaskMemFree(zero2);
					}
					if (folderView.GetEnumIDList(SVGIO.SELECTION, out enumIDList) == 0)
					{
						IntPtr intPtr;
						int num;
						while (enumIDList.Next(1, out intPtr, out num) == 0)
						{
							if (intPtr != IntPtr.Zero)
							{
								try
								{
									if (fAbsolute)
									{
										using (ShellItem shellItem2 = new ShellItem(zero, intPtr))
										{
											if (shellItem2.ItemIDListAvailable && (predicateAbs == null || predicateAbs(shellItem2)))
											{
												list.Add(shellItem2);
											}
											continue;
										}
									}
									byte[] idldata = ShellMethods.GetIDLData(intPtr);
									if (!ShellMethods.IsIDLNullOrEmpty(idldata))
									{
										list.Add((ItemIDList)idldata);
									}
								}
								finally
								{
									PInvoke.CoTaskMemFree(intPtr);
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (enumIDList != null)
				{
					Marshal.ReleaseComObject(enumIDList);
				}
				if (zero != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(zero);
				}
			}
			return list;
		}

		public static IShellItemArray GetSelectionArray(this IShellView shellView)
		{
			IShellItemArray result = null;
			IFolderView folderView = shellView as IFolderView;
			if (folderView != null)
			{
				folderView.GetShellItemArray(SVGIO.SELECTION, out result);
			}
			return result;
		}

		public static IntPtr GetCurFolder(this IShellView shellView)
		{
			IFolderView folderView = shellView as IFolderView;
			if (folderView != null)
			{
				IntPtr result;
				folderView.GetCurFolder(out result);
				return result;
			}
			return IntPtr.Zero;
		}

		public unsafe static void Sort(this IShellView shellView, string strColumn, int direction = 0)
		{
			if (shellView != null)
			{
				int num;
				PROPERTYKEY propKey;
				if (int.TryParse(strColumn, out num))
				{
					IColumnManager columnManager = shellView as IColumnManager;
					if (columnManager != null)
					{
						int num2;
						columnManager.GetColumnCount(CM_ENUM_FLAGS.VISIBLE, out num2);
						if (num2 > num)
						{
							PROPERTYKEY* ptr = stackalloc PROPERTYKEY[checked(unchecked((UIntPtr)num2) * (UIntPtr)sizeof(PROPERTYKEY))];
							if (MCR.SUCCEEDED(columnManager.GetColumns(CM_ENUM_FLAGS.VISIBLE, ptr, num2)))
							{
								ComExtensionMethods.SortCore(shellView, ptr[num], direction);
								return;
							}
						}
					}
				}
				else if (ShellUtils.TryGetPropertyKey(strColumn, out propKey))
				{
					ComExtensionMethods.SortCore(shellView, propKey, direction);
				}
			}
		}

		static void SortCore(IShellView shellView, PROPERTYKEY propKey, int direction)
		{
			IFolderView2 folderView = shellView as IFolderView2;
			SORTCOLUMN[] array;
			if (folderView != null && MCR.SUCCEEDED(folderView.GetSortColumns(out array)))
			{
				bool flag = false;
				int i = 0;
				while (i < array.Length)
				{
					if (array[i].propkey.fmtid == propKey.fmtid && array[i].propkey.pid == propKey.pid)
					{
						if (array[i].direction == (SORTDIRECTION)direction)
						{
							return;
						}
						array[i].Reverse();
						flag = true;
						break;
					}
					else
					{
						i++;
					}
				}
				if (!flag)
				{
					array = new SORTCOLUMN
					{
						propkey = propKey,
						direction = (SORTDIRECTION)((direction == 0) ? 1 : direction)
					}.AsArray<SORTCOLUMN>();
				}
				folderView.SetSortColumns(array);
			}
		}

		public unsafe static string GetSortString(this IShellView shellView, int nameType)
		{
			IFolderView2 folderView = shellView as IFolderView2;
			SORTCOLUMN[] array;
			if (folderView != null && MCR.SUCCEEDED(folderView.GetSortColumns(out array)) && array.Length != 0)
			{
				if (nameType == 2)
				{
					IColumnManager columnManager = shellView as IColumnManager;
					if (columnManager != null)
					{
						int num;
						columnManager.GetColumnCount(CM_ENUM_FLAGS.VISIBLE, out num);
						PROPERTYKEY* ptr = stackalloc PROPERTYKEY[checked(unchecked((UIntPtr)num) * (UIntPtr)sizeof(PROPERTYKEY))];
						if (MCR.SUCCEEDED(columnManager.GetColumns(CM_ENUM_FLAGS.VISIBLE, ptr, num)))
						{
							for (int i = 0; i < num; i++)
							{
								if (ptr[i].IsIdentical(ref array[0].propkey))
								{
									return i.ToString();
								}
							}
						}
					}
				}
				else
				{
					object obj = null;
					try
					{
						if (MCR.SUCCEEDED(PInvoke.PSGetPropertyDescription(ref array[0].propkey, COMGUIDS.IID_IPropertyDescription, out obj)))
						{
							IPropertyDescription propertyDescription = obj as IPropertyDescription;
							if (propertyDescription != null)
							{
								IntPtr intPtr;
								if (nameType == 0)
								{
									propertyDescription.GetDisplayName(out intPtr);
								}
								else
								{
									propertyDescription.GetCanonicalName(out intPtr);
								}
								if (intPtr != IntPtr.Zero)
								{
									try
									{
										return Marshal.PtrToStringUni(intPtr);
									}
									finally
									{
										PInvoke.CoTaskMemFree(intPtr);
									}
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
			return null;
		}

		public unsafe static int GetColumnWidth(this IShellView shellView, string strColumn)
		{
			if (shellView != null)
			{
				IColumnManager columnManager = shellView as IColumnManager;
				if (columnManager != null)
				{
					CM_COLUMNINFO cm_COLUMNINFO = default(CM_COLUMNINFO);
					cm_COLUMNINFO.cbSize = Marshal.SizeOf<CM_COLUMNINFO>(cm_COLUMNINFO);
					cm_COLUMNINFO.dwMask = CM_MASK.CM_MASK_WIDTH;
					int num;
					PROPERTYKEY propertykey;
					if (int.TryParse(strColumn, out num))
					{
						int num2;
						columnManager.GetColumnCount(CM_ENUM_FLAGS.VISIBLE, out num2);
						if (-1 < num && num < num2)
						{
							PROPERTYKEY* ptr = stackalloc PROPERTYKEY[checked(unchecked((UIntPtr)num2) * (UIntPtr)sizeof(PROPERTYKEY))];
							if (MCR.SUCCEEDED(columnManager.GetColumns(CM_ENUM_FLAGS.VISIBLE, ptr, num2)))
							{
								int i = 0;
								while (i < num2)
								{
									if (num == i)
									{
										if (MCR.SUCCEEDED(columnManager.GetColumnInfo(ptr + i, ref cm_COLUMNINFO)))
										{
											return cm_COLUMNINFO.uWidth;
										}
										break;
									}
									else
									{
										i++;
									}
								}
							}
						}
					}
					else if (ShellUtils.TryGetPropertyKey(strColumn, out propertykey))
					{
						PROPERTYKEY* ptr2 = stackalloc PROPERTYKEY[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(PROPERTYKEY))];
						*ptr2 = propertykey;
						if (MCR.SUCCEEDED(columnManager.GetColumnInfo(ptr2, ref cm_COLUMNINFO)))
						{
							return cm_COLUMNINFO.uWidth;
						}
					}
				}
			}
			return 0;
		}

		public unsafe static void SetColumnWidth(this IShellView shellView, string strColumn, int width)
		{
			if (shellView != null && width > -3)
			{
				IColumnManager columnManager = shellView as IColumnManager;
				if (columnManager != null)
				{
					CM_COLUMNINFO structure = default(CM_COLUMNINFO);
					structure.cbSize = Marshal.SizeOf<CM_COLUMNINFO>(structure);
					structure.dwMask = CM_MASK.CM_MASK_WIDTH;
					structure.uWidth = width;
					int num;
					PROPERTYKEY propertykey;
					if (int.TryParse(strColumn, out num))
					{
						if (num > -2)
						{
							int num2;
							columnManager.GetColumnCount(CM_ENUM_FLAGS.VISIBLE, out num2);
							if ((num == -1 && num2 > 0) || num2 > num)
							{
								PROPERTYKEY* ptr = stackalloc PROPERTYKEY[checked(unchecked((UIntPtr)num2) * (UIntPtr)sizeof(PROPERTYKEY))];
								if (MCR.SUCCEEDED(columnManager.GetColumns(CM_ENUM_FLAGS.VISIBLE, ptr, num2)))
								{
									for (int i = 0; i < num2; i++)
									{
										if (num == -1 || num == i)
										{
											columnManager.SetColumnInfo(ptr + i, ref structure);
											if (num != -1)
											{
												return;
											}
										}
									}
									return;
								}
							}
						}
					}
					else if (ShellUtils.TryGetPropertyKey(strColumn, out propertykey))
					{
						PROPERTYKEY* ptr2 = stackalloc PROPERTYKEY[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(PROPERTYKEY))];
						*ptr2 = propertykey;
						columnManager.SetColumnInfo(ptr2, ref structure);
					}
				}
			}
		}

		public static void SetCutEffect(this IShellView sv)
		{
			try
			{
				IShellFolderView shellFolderView = sv as IShellFolderView;
				if (shellFolderView != null)
				{
					shellFolderView.SetClipboard(true);
				}
			}
			catch
			{
			}
		}

		public static int GetCurFolder(this IFolderView folderView, out IntPtr pidl)
		{
			pidl = IntPtr.Zero;
			object obj = null;
			try
			{
				if (folderView.GetFolder(COMGUIDS.IID_IPersistFolder2, out obj) == 0)
				{
					IPersistFolder2 persistFolder = obj as IPersistFolder2;
					if (persistFolder != null && persistFolder.GetCurFolder(out pidl) == 0 && pidl != IntPtr.Zero)
					{
						return 0;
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
			return -2147467259;
		}

		public static ShellItem GetCurFolder(this IFolderView folderView)
		{
			IntPtr zero = IntPtr.Zero;
			folderView.GetCurFolder(out zero);
			return new ShellItem(zero, true);
		}

		public static int GetShellFolder(this IFolderView folderView, out IShellFolder shellFolder)
		{
			shellFolder = null;
			object obj;
			if (folderView.GetFolder(COMGUIDS.IID_IShellFolder, out obj) == 0 && obj != null)
			{
				shellFolder = (obj as IShellFolder);
				if (shellFolder != null)
				{
					return 0;
				}
				Marshal.ReleaseComObject(obj);
			}
			return -2147467259;
		}

		public static int GetEnumIDList(this IFolderView folderView, SVGIO uFlags, out IEnumIDList enumIDList)
		{
			enumIDList = null;
			object obj;
			if (folderView.Items(uFlags, COMGUIDS.IID_IEnumIDList, out obj) == 0 && obj != null)
			{
				enumIDList = (obj as IEnumIDList);
				if (enumIDList != null)
				{
					return 0;
				}
				Marshal.ReleaseComObject(obj);
			}
			return -2147467259;
		}

		public static int GetShellItemArray(this IFolderView folderView, SVGIO uFlags, out IShellItemArray shellItemArray)
		{
			shellItemArray = null;
			object obj;
			if (folderView.Items(uFlags, COMGUIDS.IID_IShellItemArray, out obj) == 0 && obj != null)
			{
				shellItemArray = (obj as IShellItemArray);
				if (shellItemArray != null)
				{
					return 0;
				}
				Marshal.ReleaseComObject(obj);
			}
			return -2147467259;
		}

		public unsafe static int GetSortColumns(this IFolderView2 folderView2, out SORTCOLUMN[] sortColumns)
		{
			int num2;
			int num = folderView2.GetSortColumnCount(out num2);
			if (MCR.SUCCEEDED(num))
			{
				if (num2 <= 0)
				{
					sortColumns = new SORTCOLUMN[0];
					return 0;
				}
				SORTCOLUMN* rgSortColumns = stackalloc SORTCOLUMN[checked(unchecked((UIntPtr)num2) * (UIntPtr)sizeof(SORTCOLUMN))];
				num = folderView2.GetSortColumns(rgSortColumns, num2);
				if (MCR.SUCCEEDED(num))
				{
					List<SORTCOLUMN> list = new List<SORTCOLUMN>();
					for (int i = 0; i < num2; i++)
					{
						list.Add(*(rgSortColumns++));
					}
					sortColumns = list.ToArray();
					return num;
				}
			}
			sortColumns = null;
			return num;
		}

		public unsafe static int SetSortColumns(this IFolderView2 folderView2, SORTCOLUMN[] sortColumns)
		{
			if (sortColumns != null && sortColumns.Length != 0)
			{
				SORTCOLUMN* rgSortColumns;
				if (sortColumns == null || sortColumns.Length == 0)
				{
					rgSortColumns = null;
				}
				else
				{
					rgSortColumns = &sortColumns[0];
				}
				return folderView2.SetSortColumns(rgSortColumns, sortColumns.Length);
			}
			return -2147467259;
		}

		public static bool TrySetSelection(this IShellBrowser shellBrowser, List<byte[]> idls, byte[] idlToFocus, ItemIDList selectionMark = null)
		{
			if (idls == null)
			{
				return false;
			}
			IShellFolder shellFolder = null;
			IShellView shellView = null;
			IntPtr zero = IntPtr.Zero;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			try
			{
				if (shellBrowser.QueryActiveShellView(out shellView) == 0)
				{
					IFolderView folderView = shellView as IFolderView;
					if (folderView == null || folderView.GetCurFolder(out zero) != 0 || folderView.GetShellFolder(out shellFolder) != 0)
					{
						return false;
					}
					bool flag = true;
					bool flag2 = false;
					bool flag3 = !ShellMethods.IsIDLNullOrEmpty(idlToFocus);
					if (flag3)
					{
						intPtr = ShellMethods.CreateIDL(idlToFocus);
					}
					bool flag4 = false;
					bool flag5 = !ShellMethods.IsIDLNullOrEmpty(selectionMark);
					if (flag5)
					{
						intPtr2 = ShellMethods.CreateIDL(selectionMark);
					}
					folderView.SelectItem(0, SVSIF.DESELECTOTHERS);
					foreach (byte[] idl in idls)
					{
						IntPtr intPtr3 = ShellMethods.CreateIDL(idl);
						if (intPtr3 != IntPtr.Zero)
						{
							SVSIF svsif = SVSIF.SELECT | SVSIF.NOTAKEFOCUS;
							if (flag)
							{
								flag = false;
								svsif |= (SVSIF.DESELECTOTHERS | SVSIF.ENSUREVISIBLE);
								if (!flag3)
								{
									flag2 = true;
									svsif |= SVSIF.FOCUSED;
								}
							}
							if (!flag2 && flag3 && ShellMethods.CompareIDs(intPtr3, intPtr, shellFolder))
							{
								flag2 = true;
								svsif |= SVSIF.FOCUSED;
							}
							if (!flag4 && flag5 && ShellMethods.CompareIDs(intPtr3, intPtr2, shellFolder))
							{
								flag4 = true;
								svsif |= SVSIF.SELECTIONMARK;
							}
							shellView.SelectItem(intPtr3, svsif);
							Marshal.FreeCoTaskMem(intPtr3);
						}
					}
					if (!flag2 && flag3 && intPtr != IntPtr.Zero)
					{
						shellView.SelectItem(intPtr, SVSIF.ENSUREVISIBLE | SVSIF.FOCUSED | SVSIF.NOTAKEFOCUS);
					}
					if (!flag4 && flag5 && intPtr2 != IntPtr.Zero)
					{
						shellView.SelectItem(intPtr2, SVSIF.SELECTIONMARK | SVSIF.NOTAKEFOCUS);
					}
					return true;
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
				if (zero != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(zero);
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(intPtr);
				}
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(intPtr2);
				}
			}
			return false;
		}

		public static FOLDERVIEWMODE GetCurrentViewMode(this IShellBrowser shellBrowser)
		{
			IShellView shellView = null;
			try
			{
				if (shellBrowser.QueryActiveShellView(out shellView) == 0)
				{
					FOLDERSETTINGS foldersettings = default(FOLDERSETTINGS);
					shellView.GetCurrentInfo(ref foldersettings);
					return foldersettings.ViewMode;
				}
			}
			finally
			{
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return FOLDERVIEWMODE.FVM_ICON;
		}

		public static IntPtr GetIDList(this IShellItem shellItem)
		{
			IntPtr zero = IntPtr.Zero;
			IPersistIDList persistIDList = shellItem as IPersistIDList;
			if (persistIDList != null)
			{
				persistIDList.GetIDList(out zero);
			}
			return zero;
		}

		public static List<IntPtr> ExtractToPidl(this IShellItemArray shellItemArray)
		{
			List<IntPtr> list = new List<IntPtr>();
			int num;
			if (shellItemArray != null && shellItemArray.GetCount(out num) == 0)
			{
				for (int i = 0; i < num; i++)
				{
					IShellItem shellItem = null;
					try
					{
						if (shellItemArray.GetItemAt(i, out shellItem) == 0)
						{
							IntPtr idlist = shellItem.GetIDList();
							if (idlist != IntPtr.Zero)
							{
								list.Add(idlist);
							}
						}
					}
					finally
					{
						QMarshal.ReleaseComObject(shellItem);
					}
				}
			}
			return list;
		}

		public static IEnumerable<IntPtr> Items(this IShellItemArray shellItemArray)
		{
			int c;
			if (shellItemArray.GetCount(out c) == 0)
			{
				int num;
				for (int i = 0; i < c; i = num + 1)
				{
					IShellItem shellItem = null;
					try
					{
						if (shellItemArray.GetItemAt(i, out shellItem) == 0)
						{
							IntPtr idlist = shellItem.GetIDList();
							if (idlist != IntPtr.Zero)
							{
								yield return idlist;
							}
						}
					}
					finally
					{
						QMarshal.ReleaseComObject(shellItem);
					}
					shellItem = null;
					num = i;
				}
			}
			yield break;
			yield break;
		}

		public static List<string> GetPaths(this IShellItemArray shellItemArray, bool fDisplayName = false)
		{
			List<string> list = new List<string>();
			int num;
			if (shellItemArray.GetCount(out num) == 0)
			{
				for (int i = 0; i < num; i++)
				{
					IShellItem comShellItem = null;
					if (shellItemArray.GetItemAt(i, out comShellItem) == 0)
					{
						using (ShellItem shellItem = new ShellItem(comShellItem, true))
						{
							list.Add((fDisplayName ? shellItem.DisplayName : shellItem.Path) ?? string.Empty);
						}
					}
				}
			}
			return list;
		}

		public static IDataObject ToDataObject(this IShellItemArray shellItemArray)
		{
			object obj;
			if (shellItemArray.BindToHandler(IntPtr.Zero, COMGUIDS.BHID_DataObject, COMGUIDS.IID_IDataObject, out obj) == 0)
			{
				IDataObject dataObject = obj as IDataObject;
				if (dataObject != null)
				{
					return dataObject;
				}
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
			}
			return null;
		}

		public static bool Next(this IEnumIDList e, out IntPtr pidl)
		{
			int num;
			return e.Next(1, out pidl, out num) == 0;
		}

		public static GlobalMemoryObject Extract(this IDataObject dataObject, ushort cfFormat)
		{
			FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(cfFormat, TYMED.TYMED_HGLOBAL);
			if (dataObject.QueryGetData(ref formatetc) == 0)
			{
				try
				{
					STGMEDIUM stgmedium;
					if (dataObject.GetDataEx(ref formatetc, out stgmedium) && stgmedium.unionmember != IntPtr.Zero)
					{
						return new GlobalMemoryObject(stgmedium);
					}
				}
				catch (Exception)
				{
				}
			}
			return null;
		}

		public static List<IntPtr> ExtractToPidl(this IDataObject dataObject)
		{
			IShellItemArray shellItemArray = dataObject.ToShellItemArray();
			if (shellItemArray != null)
			{
				try
				{
					return shellItemArray.ExtractToPidl();
				}
				finally
				{
					Marshal.ReleaseComObject(shellItemArray);
				}
			}
			return null;
		}

		public static IList<string> ExtractToPaths(this IDataObject dataObject)
		{
			using (GlobalMemoryObject globalMemoryObject = dataObject.Extract(15))
			{
				if (globalMemoryObject != null)
				{
					int num = (int)PInvoke.DragQueryFile(globalMemoryObject.HGlobal, uint.MaxValue, null, 0);
					if (num > 0)
					{
						List<string> list = new List<string>();
						uint num2 = 0U;
						while ((ulong)num2 < (ulong)((long)num))
						{
							StringBuilder stringBuilder = new StringBuilder(260);
							PInvoke.DragQueryFile(globalMemoryObject.HGlobal, num2, stringBuilder, stringBuilder.Capacity);
							list.Add(stringBuilder.ToString());
							num2 += 1U;
						}
						return list;
					}
				}
			}
			return null;
		}

		public static bool QueryDataFormats(this IDataObject dataObject, IEnumerable<ushort> formats, out ushort availableFormat)
		{
			foreach (ushort num in formats)
			{
				FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(num, TYMED.TYMED_HGLOBAL);
				if (dataObject.QueryGetData(ref formatetc) == 0)
				{
					availableFormat = num;
					return true;
				}
			}
			availableFormat = 0;
			return false;
		}

		public static bool QueryAllDataFormats(this IDataObject dataObject, IEnumerable<ushort> formats, out ushort[] availableFormats)
		{
			List<ushort> list = new List<ushort>();
			foreach (ushort num in formats)
			{
				FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(num, TYMED.TYMED_HGLOBAL);
				if (dataObject.QueryGetData(ref formatetc) == 0)
				{
					list.Add(num);
				}
			}
			availableFormats = list.ToArray();
			return list.Count > 0;
		}

		public static bool QueryDataFormats(this IDataObject dataObject, ushort format)
		{
			FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(format, TYMED.TYMED_HGLOBAL);
			return dataObject.QueryGetData(ref formatetc) == 0;
		}

		public static void SetDataEx(this IDataObject dataObject, ref FORMATETC formatIn, ref STGMEDIUM medium, bool release)
		{
			try
			{
				dataObject.SetData(ref formatIn, ref medium, release);
			}
			catch
			{
				if (release && medium.tymed == TYMED.TYMED_HGLOBAL && medium.unionmember != IntPtr.Zero)
				{
					PInvoke.GlobalFree(medium.unionmember);
				}
			}
		}

		public static bool GetDataEx(this IDataObject dataObject, ref FORMATETC format, out STGMEDIUM medium)
		{
			bool result;
			try
			{
				dataObject.GetData(ref format, out medium);
				result = true;
			}
			catch
			{
				medium = default(STGMEDIUM);
				result = false;
			}
			return result;
		}

		public static void SetDropDescription(this IDataObject dataObject, DROPDESCRIPTION dropDescription)
		{
			IntPtr intPtr = PInvoke.GlobalAlloc(Marshal.SizeOf(typeof(DROPDESCRIPTION)));
			if (intPtr != IntPtr.Zero)
			{
				IntPtr ptr = PInvoke.GlobalLock(intPtr);
				Marshal.StructureToPtr<DROPDESCRIPTION>(dropDescription, ptr, false);
				PInvoke.GlobalUnlock(intPtr);
				FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.DropDescription, TYMED.TYMED_HGLOBAL);
				STGMEDIUM stgmedium = new STGMEDIUM
				{
					tymed = TYMED.TYMED_HGLOBAL,
					unionmember = intPtr
				};
				dataObject.SetDataEx(ref formatetc, ref stgmedium, true);
			}
		}

		public static bool TryGetDropDescription(this IDataObject dataObject, out DROPDESCRIPTION dropDescription)
		{
			FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.DropDescription, TYMED.TYMED_HGLOBAL);
			STGMEDIUM stgmedium;
			if (dataObject.GetDataEx(ref formatetc, out stgmedium))
			{
				try
				{
					if (stgmedium.unionmember != IntPtr.Zero)
					{
						dropDescription = PInvoke.PtrToStructure<DROPDESCRIPTION>(stgmedium.unionmember);
						return true;
					}
				}
				finally
				{
					PInvoke.ReleaseStgMedium(ref stgmedium);
				}
			}
			dropDescription = default(DROPDESCRIPTION);
			return false;
		}

		public static void InvalidateDragWindow(this IDataObject dataObject)
		{
			PInvoke.SendMessage(dataObject.GetDragWindow(), 1027, 0, 0);
		}

		public static IntPtr GetDragWindow(this IDataObject dataObject)
		{
			if (dataObject.QueryDataFormats(ClipboardFormats.DragWindow))
			{
				FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.DragWindow, TYMED.TYMED_HGLOBAL);
				STGMEDIUM stgmedium;
				if (dataObject.GetDataEx(ref formatetc, out stgmedium))
				{
					try
					{
						if (stgmedium.unionmember != IntPtr.Zero)
						{
							return (IntPtr)Marshal.ReadInt32(stgmedium.unionmember);
						}
					}
					finally
					{
						PInvoke.ReleaseStgMedium(ref stgmedium);
					}
				}
			}
			return IntPtr.Zero;
		}

		public static string[] ExtractGroupNames(this IDataObject dataObject)
		{
			string[] result = null;
			using (GlobalMemoryObject globalMemoryObject = dataObject.Extract(ClipboardFormats.Groups))
			{
				if (globalMemoryObject != null && globalMemoryObject.Pointer != IntPtr.Zero)
				{
					int cbSize = Marshal.ReadInt32(globalMemoryObject.Pointer);
					result = ShellMethods.ExtractZeroDelimitedStrings(globalMemoryObject.Pointer + 4, cbSize, true);
				}
			}
			return result;
		}

		public static IShellItemArray ToShellItemArray(this IDataObject dataObject)
		{
			object obj = null;
			if (MCR.SUCCEEDED(PInvoke.SHCreateShellItemArrayFromDataObject(dataObject, COMGUIDS.IID_IShellItemArray, out obj)))
			{
				IShellItemArray shellItemArray = obj as IShellItemArray;
				if (shellItemArray != null)
				{
					return shellItemArray;
				}
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
			}
			IList<string> list = dataObject.ExtractToPaths();
			if (list != null)
			{
				List<IntPtr> list2 = new List<IntPtr>();
				foreach (string pszName in list)
				{
					IntPtr intPtr;
					PInvoke.SHParseDisplayName(pszName, out intPtr);
					if (intPtr != IntPtr.Zero)
					{
						list2.Add(intPtr);
					}
				}
				if (list2.Count > 0)
				{
					IShellItemArray result;
					PInvoke.SHCreateShellItemArrayFromIDLists(list2.Count, list2.ToArray(), out result);
					list2.FreePidls();
					return result;
				}
			}
			return null;
		}
	}
}
