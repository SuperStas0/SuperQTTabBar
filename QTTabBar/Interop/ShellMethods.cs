using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace QTTabBarLib.Interop
{
	static class ShellMethods
	{
		public static byte[] GetIDLData(IntPtr pidl)
		{
			int num = PInvoke.ILGetSize(pidl);
			if (num != 0)
			{
				byte[] array = new byte[num];
				Marshal.Copy(pidl, array, 0, num);
				return array;
			}
			return null;
		}

		public static byte[] GetIDLData(string path)
		{
			IntPtr intPtr;
			if (PInvoke.SHParseDisplayName(path, out intPtr) == 0 && intPtr != IntPtr.Zero)
			{
				byte[] idldata = ShellMethods.GetIDLData(intPtr);
				PInvoke.CoTaskMemFree(intPtr);
				return idldata;
			}
			return null;
		}

		public static IntPtr CreateIDL(byte[] idl)
		{
			if (!ShellMethods.IsIDLNullOrEmpty(idl))
			{
				IntPtr intPtr = Marshal.AllocCoTaskMem(idl.Length);
				Marshal.Copy(idl, 0, intPtr, idl.Length);
				return intPtr;
			}
			return IntPtr.Zero;
		}

		public static int CompareIDs(byte[] idl1, byte[] idl2, IShellFolder shellFolder)
		{
			bool flag = shellFolder == null;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			try
			{
				if (!flag || PInvoke.SHGetDesktopFolder(out shellFolder) == 0)
				{
					intPtr = ShellMethods.CreateIDL(idl1);
					intPtr2 = ShellMethods.CreateIDL(idl2);
					if (intPtr != IntPtr.Zero && intPtr2 != IntPtr.Zero)
					{
						return (int)((short)(65535 & shellFolder.CompareIDs((IntPtr)268435456, intPtr, intPtr2)));
					}
				}
			}
			finally
			{
				if (flag && shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
				if (intPtr != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(intPtr);
				}
				if (intPtr2 != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(intPtr2);
				}
			}
			return -1;
		}

		public static bool CompareIDs(IntPtr pidl1, IntPtr pidl2, IShellFolder shellFolder = null)
		{
			bool flag = shellFolder == null;
			try
			{
				if (!flag || PInvoke.SHGetDesktopFolder(out shellFolder) == 0)
				{
					return (65535 & shellFolder.CompareIDs((IntPtr)268435456, pidl1, pidl2)) == 0;
				}
			}
			finally
			{
				if (flag && shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
			}
			return false;
		}

		public static List<IntPtr> EliminateDuplicateIDLs(IEnumerable<ItemIDList> idls)
		{
			List<IntPtr> list = new List<IntPtr>();
			IShellFolder shellFolder = null;
			try
			{
				if (PInvoke.SHGetDesktopFolder(out shellFolder) == 0)
				{
					foreach (ItemIDList itemIDList in idls)
					{
						bool flag = false;
						IntPtr intPtr = ShellMethods.CreateIDL(itemIDList);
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
							list.Add(intPtr);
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
			return list;
		}

		public static IntPtr GetParentIDL(IntPtr pidl)
		{
			if (pidl == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			int num = PInvoke.ILGetSize(pidl);
			if (num == 2)
			{
				return PInvoke.ILClone(pidl);
			}
			int num2 = PInvoke.ILGetSize(PInvoke.ILFindLastID(pidl));
			int num3 = num - num2 + 2;
			IntPtr intPtr = Marshal.AllocCoTaskMem(num3);
			byte[] array = new byte[num3];
			Marshal.Copy(pidl, array, 0, num3 - 2);
			Marshal.Copy(array, 0, intPtr, num3);
			return intPtr;
		}

		public static IShellFolder GetFolder(IntPtr pidl)
		{
			object obj;
			if (pidl != IntPtr.Zero && PInvoke.SHBindToObject(null, pidl, IntPtr.Zero, COMGUIDS.IID_IShellFolder, out obj) == 0)
			{
				IShellFolder shellFolder = obj as IShellFolder;
				if (shellFolder != null)
				{
					return shellFolder;
				}
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
			}
			return null;
		}

		public static IShellFolder CreateDekstopShellFolder()
		{
			IShellFolder result;
			PInvoke.SHGetDesktopFolder(out result);
			return result;
		}

		public static bool TryGetAttributes(IntPtr pidl, ref SFGAO sfgao)
		{
			if (pidl == IntPtr.Zero)
			{
				return false;
			}
			IShellFolder shellFolder = null;
			try
			{
				IntPtr obj;
				if (ShellMethods.TryBindToParent(pidl, out shellFolder, out obj) && shellFolder.GetAttributesOf(1, obj.AsArray<IntPtr>(), ref sfgao) == 0)
				{
					return true;
				}
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
			}
			return false;
		}

		public static bool TryBindToParent(IntPtr pidl, out IShellFolder shellFolder, out IntPtr pidlLast)
		{
			shellFolder = null;
			pidlLast = IntPtr.Zero;
			object obj = null;
			try
			{
				if (MCR.SUCCEEDED(PInvoke.SHBindToParent(pidl, COMGUIDS.IID_IShellFolder, out obj, out pidlLast)))
				{
					shellFolder = (obj as IShellFolder);
					if (shellFolder != null)
					{
						return true;
					}
				}
			}
			catch
			{
			}
			QMarshal.ReleaseComObject(obj);
			return false;
		}

		public static bool TryBindToParent(IntPtr pidl, out IShellFolder shellFolder)
		{
			IntPtr intPtr;
			return ShellMethods.TryBindToParent(pidl, out shellFolder, out intPtr);
		}

		public static int ILCount(IntPtr pidl)
		{
			if (pidl != IntPtr.Zero)
			{
				int num = 0;
				for (;;)
				{
					IntPtr intPtr = PInvoke.ILGetNext(pidl);
					num++;
					if (intPtr == IntPtr.Zero || PInvoke.ILGetSize(intPtr) == 2)
					{
						break;
					}
					pidl = intPtr;
				}
				return num;
			}
			return 0;
		}

		public static string GetPath(IntPtr pidl)
		{
			if (!(pidl != IntPtr.Zero))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(260);
			if (PInvoke.SHGetPathFromIDList(pidl, stringBuilder))
			{
				return stringBuilder.ToString();
			}
			return ShellMethods.GetDisplayName(pidl, false);
		}

		public static string GetDisplayName(IntPtr pidl, bool fDisplayName)
		{
			IShellFolder shellFolder = null;
			try
			{
				IntPtr pidl2;
				string result;
				if (ShellMethods.TryBindToParent(pidl, out shellFolder, out pidl2) && shellFolder.GetDisplayNameOf(pidl2, fDisplayName ? SHGDNF.NORMAL : SHGDNF.FORPARSING, out result) == 0)
				{
					return result;
				}
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
			}
			return string.Empty;
		}

		public static string GetDisplayName(IShellFolder shellFolder, IntPtr pidl, bool fDisplayName)
		{
			string result;
			if (shellFolder.GetDisplayNameOf(pidl, fDisplayName ? SHGDNF.NORMAL : SHGDNF.FORPARSING, out result) == 0)
			{
				return result;
			}
			return string.Empty;
		}

		public static IntPtr GetLinkTarget(IntPtr pidl, IntPtr hwnd, ResolveOption resolveOption, int msecTimeout, out string path)
		{
			path = null;
			IShellItem shellItem = null;
			object obj = null;
			try
			{
				if (PInvoke.SHCreateItemFromIDList(pidl, out shellItem) == 0)
				{
					if (shellItem.BindToHandler(IntPtr.Zero, COMGUIDS.BHID_SFUIObject, COMGUIDS.IID_IShellLink, out obj) != 0)
					{
						return PInvoke.ILClone(pidl);
					}
					IShellLink shellLink = obj as IShellLink;
					if (shellLink != null)
					{
						if (resolveOption == ResolveOption.ModalUI)
						{
							using (ModalSetter.Activate(hwnd))
							{
								if (MCR.FAILED(shellLink.Resolve(hwnd, ShellLinkResolveFlags.SLR_UPDATE | ShellLinkResolveFlags.SLR_OFFER_DELETE_WITHOUT_FILE)))
								{
									return IntPtr.Zero;
								}
							}
						}
						IntPtr intPtr;
						if (shellLink.GetIDList(out intPtr) == 0)
						{
							if (resolveOption != ResolveOption.None)
							{
								using (Resolver resolver = new Resolver())
								{
									if (resolver.Do(intPtr, resolveOption, msecTimeout, hwnd, out path))
									{
										return intPtr;
									}
									if (intPtr != IntPtr.Zero)
									{
										PInvoke.CoTaskMemFree(intPtr);
									}
									return IntPtr.Zero;
								}
							}
							return intPtr;
						}
					}
				}
			}
			finally
			{
				if (shellItem != null)
				{
					Marshal.ReleaseComObject(shellItem);
				}
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
			}
			return IntPtr.Zero;
		}

		public static string GetShellInfoTipText(IntPtr pidl, bool fAllowSlow)
		{
			if (pidl != IntPtr.Zero)
			{
				IShellFolder shellFolder = null;
				IQueryInfo queryInfo = null;
				try
				{
					IntPtr intPtr;
					if (ShellMethods.TryBindToParent(pidl, out shellFolder, out intPtr))
					{
						IntPtr[] array = new IntPtr[]
						{
							intPtr
						};
						uint num = 0U;
						object obj = null;
						if (shellFolder.GetUIObjectOf(IntPtr.Zero, array.Length, array, COMGUIDS.IID_IQueryInfo, ref num, out obj) == 0)
						{
							queryInfo = (obj as IQueryInfo);
							string result;
							if (queryInfo != null && queryInfo.GetInfoTip(fAllowSlow ? 8 : 0, out result) == 0)
							{
								return result;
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
					QMarshal.ReleaseComObject(queryInfo);
				}
			}
			return null;
		}

		public static string GetShellInfoTipText(string path, bool fAllowSlow)
		{
			using (ShellItem shellItem = new ShellItem(path, IntPtr.Zero, ResolveOption.Silent, fAllowSlow ? Config.ResolverLongTimeout : 200))
			{
				if (shellItem.Available)
				{
					return ShellMethods.GetShellInfoTipText(shellItem.PIDL, fAllowSlow);
				}
			}
			return null;
		}

		public static bool IsTrashBin(byte[] idl)
		{
			if (!ShellMethods.IsIDLNullOrEmpty(idl))
			{
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					return ShellMethods.IsTrashBin(shellItem.PIDL);
				}
				return false;
			}
			return false;
		}

		public static bool IsTrashBin(IntPtr pidl)
		{
			return (ShellMethods.pidlRecycleBinFolder != IntPtr.Zero || PInvoke.SHGetKnownFolderIDList(COMGUIDS.FOLDERID_RecycleBinFolder, 0, IntPtr.Zero, out ShellMethods.pidlRecycleBinFolder) == 0) && ShellMethods.CompareIDs(pidl, ShellMethods.pidlRecycleBinFolder, null);
		}

		public static IntPtr GetSimpleIDListFromPath(string path, FileAttributes attributes)
		{
			IShellFolder shellFolder = null;
			IBindCtx bindCtx = null;
			try
			{
				if (PInvoke.CreateBindCtx(0, out bindCtx) == 0)
				{
					FileSystemBindData punk = new FileSystemBindData(path, attributes);
					bindCtx.RegisterObjectParam("File System Bind Data", punk);
					IntPtr result;
					if (PInvoke.SHGetDesktopFolder(out shellFolder) == 0 && shellFolder.ParseDisplayName(IntPtr.Zero, bindCtx, path, IntPtr.Zero, out result, IntPtr.Zero) == 0)
					{
						return result;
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
				if (bindCtx != null)
				{
					Marshal.ReleaseComObject(bindCtx);
				}
			}
			return IntPtr.Zero;
		}

		public static PopupMenuCommand PopUpContextMenu(ShellItem shellItem, Point pnt, ref IContextMenu2 pIContextMenu2, IntPtr hwndParent, PopupMenuCommand[] commands = null, Action actionBeforeCommand = null)
		{
			IShellFolder shellFolder = null;
			List<IntPtr> list = new List<IntPtr>();
			try
			{
				IntPtr obj;
				if (shellItem.Available && ShellMethods.TryBindToParent(shellItem, out shellFolder, out obj))
				{
					pIContextMenu2 = (shellFolder.GetUIObjectOf(obj.AsArray<IntPtr>(), COMGUIDS.IID_IContextMenu) as IContextMenu2);
				}
				using (ContextMenu contextMenu = new ContextMenu())
				{
					IntPtr handle = contextMenu.Handle;
					if (pIContextMenu2 != null)
					{
						CMF cmf = CMF.NORMAL;
						if (Control.ModifierKeys.HasFlag(Keys.Shift))
						{
							cmf |= CMF.EXTENDEDVERBS;
						}
						pIContextMenu2.QueryContextMenu(handle, 0, 1U, 65535U, cmf);
					}
					if (commands != null)
					{
						foreach (PopupMenuCommand popupMenuCommand in commands)
						{
							IntPtr intPtr = ShellMethods.makeCommandID(popupMenuCommand);
							if (popupMenuCommand <= PopupMenuCommand.Separator)
							{
								switch (popupMenuCommand)
								{
								case PopupMenuCommand.OpenInPlace:
									if (shellItem.IsFolder)
									{
										PInvoke.AppendMenu(handle, 0U, intPtr, StringResources.Global._Global[2]);
									}
									break;
								case PopupMenuCommand.OpenNewWindow:
								case PopupMenuCommand.ReplaceWithGroup:
								case PopupMenuCommand.ToggleTextLabel:
								case PopupMenuCommand.EditThis:
								case PopupMenuCommand.EditColor:
								case PopupMenuCommand.ClearColor:
								case PopupMenuCommand.CreateNewItem:
								case PopupMenuCommand.ExportThis:
									break;
								case PopupMenuCommand.OpenParent:
									PInvoke.AppendMenu(handle, (shellItem.Available && shellItem.IDL.Length > 2) ? 0U : 1U, intPtr, StringResources.Global.Menu[15]);
									break;
								case PopupMenuCommand.RemoveThis:
								{
									PInvoke.AppendMenu(handle, 0U, intPtr, StringResources.Global.Menu[14]);
									float scalingForWindow = DpiManager.GetScalingForWindow(hwndParent);
									IntPtr hbitmap = Graphic.ImageStripCache[Graphic.SelectValueByScaling<ImageStripKey>(scalingForWindow, ImageStripKey.FileOperations16, ImageStripKey.FileOperations24, ImageStripKey.FileOperations24)][4].GetHbitmap(Color.Black);
									if (hbitmap != IntPtr.Zero)
									{
										list.Add(hbitmap);
										PInvoke.SetMenuItemBitmaps(handle, (int)intPtr, 0U, hbitmap, IntPtr.Zero);
									}
									break;
								}
								case PopupMenuCommand.RenameItem:
									PInvoke.AppendMenu(handle, (shellItem.CanRename && shellItem.IsFileSystem) ? 0U : 1U, intPtr, StringResources.Global.Menu[26]);
									break;
								case PopupMenuCommand.SetIcon:
									PInvoke.AppendMenu(handle, 0U, intPtr, StringResources.Global.Menu[28]);
									break;
								case PopupMenuCommand.RemoveIcon:
									PInvoke.AppendMenu(handle, 0U, intPtr, StringResources.Global.Menu[29]);
									break;
								case PopupMenuCommand.OpenInNewTabDef:
									if (shellItem.IsFolder)
									{
										PInvoke.AppendMenu(handle, 0U, intPtr, StringResources.Global.Menu[34]);
									}
									break;
								case PopupMenuCommand.OpenInNewTab2nd:
									if (shellItem.IsFolder)
									{
										PInvoke.AppendMenu(handle, 0U, intPtr, StringResources.Global.Menu[32]);
									}
									break;
								case PopupMenuCommand.OpenInNewTab3rd:
									if (shellItem.IsFolder)
									{
										PInvoke.AppendMenu(handle, 0U, intPtr, StringResources.Global.Menu[33]);
									}
									break;
								default:
									if (popupMenuCommand == PopupMenuCommand.Separator)
									{
										PInvoke.AppendMenu(handle, 2048U, IntPtr.Zero, null);
									}
									break;
								}
							}
							else if (popupMenuCommand != PopupMenuCommand.RemoveIconDisabled)
							{
								if (popupMenuCommand == PopupMenuCommand.ForceRename)
								{
									PInvoke.AppendMenu(handle, 0U, ShellMethods.makeCommandID(PopupMenuCommand.RenameItem), StringResources.Global.Menu[26]);
								}
							}
							else
							{
								PInvoke.AppendMenu(handle, 1U, intPtr, StringResources.Global.Menu[29]);
							}
						}
					}
					uint uFlags = QEnvironment.RightToLeft ? 33032U : 256U;
					uint num = PInvoke.TrackPopupMenu(handle, uFlags, pnt.X, pnt.Y, 0, hwndParent, IntPtr.Zero);
					if (num == 0U)
					{
						return PopupMenuCommand.UserCancel;
					}
					if (num > 65536U)
					{
						return ShellMethods.makePopupCommand(num);
					}
					if (pIContextMenu2 != null)
					{
						if (actionBeforeCommand != null)
						{
							actionBeforeCommand();
						}
						CMINVOKECOMMANDINFO structure = default(CMINVOKECOMMANDINFO);
						structure.cbSize = Marshal.SizeOf<CMINVOKECOMMANDINFO>(structure);
						structure.fMask = 0;
						structure.hwnd = hwndParent;
						structure.lpVerb = (IntPtr)((long)((ulong)(num - 1U & 65535U)));
						structure.lpParameters = IntPtr.Zero;
						structure.lpDirectory = IntPtr.Zero;
						structure.nShow = 1;
						structure.dwHotKey = 0;
						structure.hIcon = IntPtr.Zero;
						pIContextMenu2.InvokeCommand(ref structure);
						return PopupMenuCommand.ShellContextMenuInvoked;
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
				if (pIContextMenu2 != null)
				{
					Marshal.ReleaseComObject(pIContextMenu2);
					pIContextMenu2 = null;
				}
				foreach (IntPtr hObject in list)
				{
					PInvoke.DeleteObject(hObject);
				}
			}
			return PopupMenuCommand.Error;
		}

		static IntPtr makeCommandID(PopupMenuCommand pmc)
		{
			return (IntPtr)((int)(65536 + pmc));
		}

		static PopupMenuCommand makePopupCommand(uint id)
		{
			return (PopupMenuCommand)(id - 65536U);
		}

		public static PopupMenuCommand PopUpContextMenu(List<byte[]> idls, Point pnt, ref IContextMenu2 pIContextMenu2, IntPtr hwndParent)
		{
			if (idls == null || idls.Count == 0)
			{
				return PopupMenuCommand.Error;
			}
			IShellFolder shellFolder = null;
			List<ShellItem> list = new List<ShellItem>();
			object obj = null;
			try
			{
				foreach (byte[] idl in idls)
				{
					ShellItem shellItem = new ShellItem(idl, false);
					if (shellItem.Available)
					{
						list.Add(shellItem);
					}
				}
				IntPtr[] array = (from si in list
				select si.LastPIDL into p
				where p != IntPtr.Zero
				select p).ToArray<IntPtr>();
				if (list.Count > 0 && array.Length != 0 && ShellMethods.TryBindToParent(list[0], out shellFolder))
				{
					uint num = 0U;
					if (shellFolder.GetUIObjectOf(IntPtr.Zero, array.Length, array, COMGUIDS.IID_IContextMenu, ref num, out obj) == 0)
					{
						pIContextMenu2 = (obj as IContextMenu2);
						if (pIContextMenu2 != null)
						{
							using (ContextMenu contextMenu = new ContextMenu())
							{
								CMF cmf = CMF.NORMAL;
								if (Control.ModifierKeys.HasFlag(Keys.Shift))
								{
									cmf |= CMF.EXTENDEDVERBS;
								}
								pIContextMenu2.QueryContextMenu(contextMenu.Handle, 0, 1U, 65535U, cmf);
								uint uFlags = QEnvironment.RightToLeft ? 33032U : 256U;
								uint num2 = PInvoke.TrackPopupMenu(contextMenu.Handle, uFlags, pnt.X, pnt.Y, 0, hwndParent, IntPtr.Zero);
								if (num2 == 0U)
								{
									return PopupMenuCommand.UserCancel;
								}
								CMINVOKECOMMANDINFO structure = default(CMINVOKECOMMANDINFO);
								structure.cbSize = Marshal.SizeOf<CMINVOKECOMMANDINFO>(structure);
								structure.fMask = 0;
								structure.hwnd = hwndParent;
								structure.lpVerb = (IntPtr)((long)((ulong)(num2 - 1U & 65535U)));
								structure.lpParameters = IntPtr.Zero;
								structure.lpDirectory = IntPtr.Zero;
								structure.nShow = 1;
								structure.dwHotKey = 0;
								structure.hIcon = IntPtr.Zero;
								pIContextMenu2.InvokeCommand(ref structure);
								return PopupMenuCommand.ShellContextMenuInvoked;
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
				foreach (ShellItem shellItem2 in list)
				{
					shellItem2.Dispose();
				}
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
				pIContextMenu2 = null;
			}
			return PopupMenuCommand.Error;
		}

		public static void DoDragDrop(byte[] idl, DragDropEffects allowedEffects = DragDropEffects.Copy | DragDropEffects.Move | DragDropEffects.Link, bool fValidate = true)
		{
			ShellMethods.DoDragDrop(new ShellItem(idl, fValidate), allowedEffects);
		}

		public static void DoDragDrop(ShellItem shellItem, DragDropEffects allowedEffects = DragDropEffects.Copy | DragDropEffects.Move | DragDropEffects.Link)
		{
			using (DataObjectFactory dataObjectFactory = new DataObjectFactory(shellItem))
			{
				System.Runtime.InteropServices.ComTypes.IDataObject dataObject = dataObjectFactory.Create();
				if (dataObject != null)
				{
					DragDropEffects allowedEffects2 = dataObjectFactory.GetAllowedEffects(allowedEffects);
					DragDropEffects dragDropEffects;
					PInvoke.SHDoDragDrop(IntPtr.Zero, dataObject, null, allowedEffects2, out dragDropEffects);
				}
			}
		}

		public static void DoDragDrop(IList<byte[]> lstIDLs)
		{
			if (lstIDLs == null || lstIDLs.Count == 0)
			{
				return;
			}
			IShellFolder shellFolder = null;
			object obj = null;
			List<IntPtr> list = new List<IntPtr>();
			IntPtr intPtr = IntPtr.Zero;
			try
			{
				for (int i = 0; i < lstIDLs.Count; i++)
				{
					if (i == 0)
					{
						intPtr = ShellMethods.CreateIDL(lstIDLs[0]);
					}
					using (ShellItem shellItem = new ShellItem(lstIDLs[i], true))
					{
						if (shellItem.Available)
						{
							IntPtr intPtr2 = PInvoke.ILClone(PInvoke.ILFindLastID(shellItem.PIDL));
							if (intPtr2 != IntPtr.Zero)
							{
								list.Add(intPtr2);
							}
						}
					}
				}
				IntPtr[] array = list.ToArray();
				if (array.Length != 0 && ShellMethods.TryBindToParent(intPtr, out shellFolder))
				{
					uint num = 0U;
					if (shellFolder.GetUIObjectOf(IntPtr.Zero, array.Length, array, COMGUIDS.IID_IDataObject, ref num, out obj) == 0 && obj != null)
					{
						SFGAO sfgao = SFGAO.CANCOPY | SFGAO.CANMOVE | SFGAO.CANLINK;
						if (shellFolder.GetAttributesOf(array.Length, array, ref sfgao) == 0)
						{
							sfgao &= (SFGAO.CANCOPY | SFGAO.CANMOVE | SFGAO.CANLINK);
							DragDropEffects dragDropEffects;
							PInvoke.SHDoDragDrop(IntPtr.Zero, (System.Runtime.InteropServices.ComTypes.IDataObject)obj, null, (DragDropEffects)sfgao, out dragDropEffects);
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
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
				if (intPtr != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(intPtr);
				}
				foreach (IntPtr intPtr3 in list)
				{
					if (intPtr3 != IntPtr.Zero)
					{
						PInvoke.CoTaskMemFree(intPtr3);
					}
				}
			}
		}

		public static bool SetClipboardFileDropPaths(List<string> lstPaths, bool fCut, IntPtr hwnd)
		{
			string text = ShellMethods.MakeZeroDelimitedStrings(lstPaths);
			if (hwnd != IntPtr.Zero && text.Length > 2 && PInvoke.OpenClipboard(hwnd))
			{
				try
				{
					if (PInvoke.EmptyClipboard())
					{
						DROPFILES structure = default(DROPFILES);
						structure.pFiles = Marshal.SizeOf<DROPFILES>(structure);
						structure.fWide = true;
						IntPtr intPtr = PInvoke.GlobalAlloc(66U, (IntPtr)(Marshal.SizeOf<DROPFILES>(structure) + text.Length * Marshal.SystemDefaultCharSize));
						if (intPtr != IntPtr.Zero)
						{
							IntPtr ptr = PInvoke.GlobalLock(intPtr);
							Marshal.StructureToPtr<DROPFILES>(structure, ptr, false);
							Marshal.Copy(text.ToCharArray(), 0, PInvoke.Ptr_Op_PLUS(ptr, Marshal.SizeOf<DROPFILES>(structure)), text.Length);
							PInvoke.GlobalUnlock(intPtr);
						}
						IntPtr intPtr2 = PInvoke.GlobalAlloc(66U, (IntPtr)4);
						if (intPtr2 != IntPtr.Zero)
						{
							IntPtr destination = PInvoke.GlobalLock(intPtr2);
							byte[] array = new byte[4];
							array[0] = (fCut ? 2 : 5);
							Marshal.Copy(array, 0, destination, 4);
							PInvoke.GlobalUnlock(intPtr2);
						}
						if (intPtr != IntPtr.Zero && intPtr2 != IntPtr.Zero)
						{
							PInvoke.SetClipboardData(15U, intPtr);
							PInvoke.SetClipboardData((uint)ClipboardFormats.PreferredDropEffect, intPtr2);
							return true;
						}
					}
				}
				finally
				{
					PInvoke.CloseClipboard();
				}
				return false;
			}
			return false;
		}

		public static bool SetClipboardFileDropPaths(IntPtr pidlParent, IntPtr[] apidl, bool fCut, IntPtr hwnd, bool fCopyPathText = false)
		{
			try
			{
				if (pidlParent != IntPtr.Zero && apidl != null && apidl.Length != 0 && hwnd != IntPtr.Zero)
				{
					System.Runtime.InteropServices.ComTypes.IDataObject dataObject = null;
					if (PInvoke.SHCreateDataObject(pidlParent, apidl, null, out dataObject) == 0)
					{
						try
						{
							FORMATETC formatetc = default(FORMATETC);
							formatetc.cfFormat = (short)ClipboardFormats.ShellIDList;
							formatetc.ptd = IntPtr.Zero;
							formatetc.dwAspect = DVASPECT.DVASPECT_CONTENT;
							formatetc.lindex = -1;
							formatetc.tymed = TYMED.TYMED_HGLOBAL;
							System.Runtime.InteropServices.ComTypes.IDataObject dataObject2 = dataObject;
							FORMATETC formatetc2 = formatetc;
							STGMEDIUM stgmedium;
							if (dataObject2.GetDataEx(ref formatetc2, out stgmedium) && stgmedium.unionmember != IntPtr.Zero && PInvoke.OpenClipboard(hwnd))
							{
								try
								{
									if (PInvoke.EmptyClipboard())
									{
										PInvoke.SetClipboardData((uint)ClipboardFormats.ShellIDList, stgmedium.unionmember);
										List<string> list = new List<string>();
										List<string> list2 = new List<string>();
										IShellFolder shellFolder = null;
										try
										{
											PInvoke.SHGetDesktopFolder(out shellFolder);
											for (int i = 0; i < apidl.Length; i++)
											{
												using (ShellItem shellItem = new ShellItem(pidlParent, apidl[i]))
												{
													string text;
													if (MCR.SUCCEEDED(shellFolder.GetDisplayNameOf(shellItem, SHGDNF.FORPARSING, out text)) && !string.IsNullOrEmpty(text))
													{
														list.Add(text);
														if (fCopyPathText)
														{
															if (PathString.IsNamespace(text))
															{
																string text2;
																if (MCR.SUCCEEDED(shellFolder.GetDisplayNameOf(shellItem, SHGDNF.FORADDRESSBAR, out text2)) && !string.IsNullOrEmpty(text2))
																{
																	list2.Add(text2);
																}
															}
															else
															{
																list2.Add(text);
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
										string text3 = ShellMethods.MakeZeroDelimitedStrings(list);
										if (text3.Length > 2)
										{
											DROPFILES structure = default(DROPFILES);
											structure.pFiles = Marshal.SizeOf<DROPFILES>(structure);
											structure.fWide = true;
											IntPtr intPtr = PInvoke.GlobalAlloc(66U, (IntPtr)(Marshal.SizeOf<DROPFILES>(structure) + text3.Length * Marshal.SystemDefaultCharSize));
											if (intPtr != IntPtr.Zero)
											{
												IntPtr ptr = PInvoke.GlobalLock(intPtr);
												Marshal.StructureToPtr<DROPFILES>(structure, ptr, false);
												Marshal.Copy(text3.ToCharArray(), 0, PInvoke.Ptr_Op_PLUS(ptr, Marshal.SizeOf<DROPFILES>(structure)), text3.Length);
												PInvoke.GlobalUnlock(intPtr);
												PInvoke.SetClipboardData(15U, intPtr);
											}
										}
										IntPtr intPtr2 = PInvoke.GlobalAlloc(66U, (IntPtr)4);
										if (intPtr2 != IntPtr.Zero)
										{
											IntPtr destination = PInvoke.GlobalLock(intPtr2);
											byte[] array = new byte[4];
											array[0] = (fCut ? 2 : 5);
											Marshal.Copy(array, 0, destination, 4);
											PInvoke.GlobalUnlock(intPtr2);
											PInvoke.SetClipboardData((uint)ClipboardFormats.PreferredDropEffect, intPtr2);
										}
										if (fCopyPathText && list2.Count > 0)
										{
											string text4 = string.Join("\r\n", list2);
											if (text4.Length > 0)
											{
												byte[] bytes = Encoding.Unicode.GetBytes(text4);
												byte[] bytes2 = Encoding.Default.GetBytes(text4);
												IntPtr intPtr3 = PInvoke.GlobalAlloc(bytes.Length + 2);
												if (intPtr3 != IntPtr.Zero)
												{
													IntPtr intPtr4 = PInvoke.GlobalLock(intPtr3);
													Marshal.Copy(bytes, 0, intPtr4, bytes.Length);
													Marshal.Copy(new byte[2], 0, intPtr4 + bytes.Length, 2);
													PInvoke.GlobalUnlock(intPtr3);
													PInvoke.SetClipboardData(13U, intPtr3);
												}
												IntPtr intPtr5 = PInvoke.GlobalAlloc(bytes2.Length + 1);
												if (intPtr5 != IntPtr.Zero)
												{
													IntPtr intPtr6 = PInvoke.GlobalLock(intPtr5);
													Marshal.Copy(bytes2, 0, intPtr6, bytes2.Length);
													Marshal.Copy(new byte[1], 0, intPtr6 + bytes2.Length, 1);
													PInvoke.GlobalUnlock(intPtr5);
													PInvoke.SetClipboardData(1U, intPtr5);
												}
											}
										}
										return true;
									}
								}
								finally
								{
									PInvoke.CloseClipboard();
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
			}
			catch (Exception)
			{
			}
			return false;
		}

		public static bool SetClipboardFileDropPaths(IList<ItemIDList> idls, bool fCut, IntPtr hwnd)
		{
			if (idls != null && idls.Count > 0)
			{
				using (ShellItem shellItem = new ShellItem(idls[0], false))
				{
					if (shellItem.Available)
					{
						using (ShellItem parent = shellItem.Parent)
						{
							if (parent.Available)
							{
								IEnumerable<IntPtr> enumerable = from idl in idls
								select ShellMethods.CreateIDL(idl) into p
								where p != IntPtr.Zero
								select p;
								try
								{
									return ShellMethods.SetClipboardFileDropPaths(parent, (from p in enumerable
									select PInvoke.ILFindLastID(p) into p
									where p != IntPtr.Zero
									select p).ToArray<IntPtr>(), fCut, hwnd, false);
								}
								finally
								{
									enumerable.FreePidls();
								}
							}
						}
					}
				}
				return false;
			}
			return false;
		}

		public static bool SetClipboardFileDropPaths(IShellView shellView, bool fCut, IntPtr hwnd)
		{
			IFolderView folderView = shellView as IFolderView;
			object obj;
			if (folderView != null && folderView.Items(SVGIO.SELECTION, COMGUIDS.IID_IDataObject, out obj) == 0)
			{
				System.Runtime.InteropServices.ComTypes.IDataObject dataObject = obj as System.Runtime.InteropServices.ComTypes.IDataObject;
				if (dataObject != null)
				{
					try
					{
						FORMATETC formatetc = default(FORMATETC);
						formatetc.cfFormat = (short)ClipboardFormats.ShellIDList;
						formatetc.ptd = IntPtr.Zero;
						formatetc.dwAspect = DVASPECT.DVASPECT_CONTENT;
						formatetc.lindex = -1;
						formatetc.tymed = TYMED.TYMED_HGLOBAL;
						System.Runtime.InteropServices.ComTypes.IDataObject dataObject2 = dataObject;
						FORMATETC formatetc2 = formatetc;
						STGMEDIUM stgmedium;
						if (dataObject2.GetDataEx(ref formatetc2, out stgmedium) && stgmedium.unionmember != IntPtr.Zero && PInvoke.OpenClipboard(hwnd))
						{
							try
							{
								if (PInvoke.EmptyClipboard())
								{
									PInvoke.SetClipboardData((uint)ClipboardFormats.ShellIDList, stgmedium.unionmember);
									List<IntPtr> list = dataObject.ExtractToPidl();
									if (list != null)
									{
										try
										{
											List<string> list2 = new List<string>();
											foreach (IntPtr pidl in list)
											{
												using (ShellItem shellItem = new ShellItem(pidl, false))
												{
													string path = shellItem.Path;
													if (!string.IsNullOrEmpty(path))
													{
														list2.Add(path);
													}
												}
											}
											if (list2.Count > 0)
											{
												string text = ShellMethods.MakeZeroDelimitedStrings(list2);
												if (text.Length > 2)
												{
													DROPFILES structure = default(DROPFILES);
													structure.pFiles = Marshal.SizeOf<DROPFILES>(structure);
													structure.fWide = true;
													IntPtr intPtr = PInvoke.GlobalAlloc(66U, (IntPtr)(Marshal.SizeOf<DROPFILES>(structure) + text.Length * Marshal.SystemDefaultCharSize));
													if (intPtr != IntPtr.Zero)
													{
														IntPtr intPtr2 = PInvoke.GlobalLock(intPtr);
														Marshal.StructureToPtr<DROPFILES>(structure, intPtr2, false);
														Marshal.Copy(text.ToCharArray(), 0, intPtr2 + Marshal.SizeOf<DROPFILES>(structure), text.Length);
														PInvoke.GlobalUnlock(intPtr);
														PInvoke.SetClipboardData(15U, intPtr);
													}
												}
											}
										}
										finally
										{
											list.FreePidls();
										}
									}
									IntPtr intPtr3 = PInvoke.GlobalAlloc(66U, (IntPtr)4);
									if (intPtr3 != IntPtr.Zero)
									{
										IntPtr destination = PInvoke.GlobalLock(intPtr3);
										byte[] array = new byte[4];
										array[0] = (fCut ? 2 : 5);
										Marshal.Copy(array, 0, destination, 4);
										PInvoke.GlobalUnlock(intPtr3);
										PInvoke.SetClipboardData((uint)ClipboardFormats.PreferredDropEffect, intPtr3);
									}
									return true;
								}
							}
							finally
							{
								PInvoke.CloseClipboard();
							}
						}
					}
					finally
					{
						Marshal.ReleaseComObject(dataObject);
					}
					return false;
				}
			}
			return false;
		}

		public unsafe static bool ClipboardContainsFileDropList(bool fHDrop = true, bool fIDLIST = true)
		{
			List<uint> list = new List<uint>();
			if (fIDLIST)
			{
				list.Add((uint)ClipboardFormats.ShellIDList);
			}
			if (fHDrop)
			{
				list.Add(15U);
			}
			if (list.Count > 0)
			{
				uint[] array = list.ToArray();
				uint[] array2;
				uint* paFormatPriorityList;
				if ((array2 = array) == null || array2.Length == 0)
				{
					paFormatPriorityList = null;
				}
				else
				{
					paFormatPriorityList = &array2[0];
				}
				int priorityClipboardFormat = PInvoke.GetPriorityClipboardFormat(paFormatPriorityList, array.Length);
				return priorityClipboardFormat == (int)ClipboardFormats.ShellIDList || priorityClipboardFormat == 15;
			}
			return false;
		}

		public static DragDropEffects GetPreferredDropEffectFromClipboard()
		{
			if (PInvoke.OpenClipboard(IntPtr.Zero))
			{
				try
				{
					IntPtr clipboardData = PInvoke.GetClipboardData((uint)ClipboardFormats.PreferredDropEffect);
					if (clipboardData != IntPtr.Zero)
					{
						IntPtr intPtr = PInvoke.GlobalLock(clipboardData);
						if (intPtr != IntPtr.Zero)
						{
							try
							{
								byte[] array = new byte[4];
								Marshal.Copy(intPtr, array, 0, 4);
								return ((array[0] & 2) != 0) ? DragDropEffects.Move : DragDropEffects.Copy;
							}
							finally
							{
								PInvoke.GlobalUnlock(clipboardData);
							}
						}
					}
				}
				finally
				{
					PInvoke.CloseClipboard();
				}
				return DragDropEffects.None;
			}
			return DragDropEffects.None;
		}

		public static void SetStringClipboard(string str, bool fSound = true)
		{
			try
			{
				Clipboard.SetDataObject(str, true);
				if (fSound)
				{
					SystemSounds.Asterisk.Play2();
				}
			}
			catch
			{
				SystemSounds.Hand.Play2();
			}
		}

		public static void SetStringClipboard(IEnumerable<string> strs, bool fSound = true)
		{
			string text = string.Empty;
			foreach (string str in strs)
			{
				text = text + ((text.Length == 0) ? string.Empty : "\r\n") + str;
			}
			try
			{
				Clipboard.SetDataObject(text, true);
				if (fSound)
				{
					SystemSounds.Asterisk.Play2();
				}
			}
			catch
			{
				SystemSounds.Hand.Play2();
			}
		}

		public static void ShowProperties(byte[] idl, IntPtr hwnd)
		{
			SHELLEXECUTEINFO shellexecuteinfo = default(SHELLEXECUTEINFO);
			shellexecuteinfo.cbSize = Marshal.SizeOf<SHELLEXECUTEINFO>(shellexecuteinfo);
			shellexecuteinfo.fMask = (SEEMASK)1036;
			shellexecuteinfo.hwnd = hwnd;
			shellexecuteinfo.lpVerb = Marshal.StringToCoTaskMemUni("properties");
			try
			{
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					if (shellItem.Available)
					{
						shellexecuteinfo.lpIDList = shellItem.PIDL;
						PInvoke.ShellExecuteEx(ref shellexecuteinfo);
					}
				}
			}
			finally
			{
				if (shellexecuteinfo.lpVerb != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(shellexecuteinfo.lpVerb);
				}
			}
		}

		public unsafe static void ShowProperties(IList<ItemIDList> idls, IntPtr hwnd)
		{
			IShellFolder shellFolder = null;
			object obj = null;
			IntPtr[] array;
			if (ShellUtils.BindToParent(idls, out shellFolder, out array))
			{
				try
				{
					uint num = 0U;
					if (MCR.SUCCEEDED(shellFolder.GetUIObjectOf(hwnd, array.Length, array, COMGUIDS.IID_IContextMenu, ref num, out obj)))
					{
						IContextMenu contextMenu = obj as IContextMenu;
						if (contextMenu != null)
						{
							CMINVOKECOMMANDINFO* ptr = stackalloc CMINVOKECOMMANDINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(CMINVOKECOMMANDINFO))];
							ptr->cbSize = Marshal.SizeOf(typeof(CMINVOKECOMMANDINFO));
							ptr->hwnd = hwnd;
							ptr->lpVerb = Marshal.StringToCoTaskMemAnsi("properties");
							ptr->nShow = 1;
							try
							{
								contextMenu.InvokeCommand((void*)ptr);
							}
							finally
							{
								if (ptr->lpVerb != IntPtr.Zero)
								{
									Marshal.FreeCoTaskMem(ptr->lpVerb);
								}
							}
						}
					}
				}
				finally
				{
					array.FreePidls();
					if (shellFolder != null)
					{
						Marshal.ReleaseComObject(shellFolder);
					}
					if (obj != null)
					{
						Marshal.ReleaseComObject(obj);
					}
				}
			}
		}

		public unsafe static void ShowProperties(IShellItemArray sia, IntPtr hwnd)
		{
			object obj = null;
			try
			{
				if (sia.BindToHandler(IntPtr.Zero, COMGUIDS.BHID_SFUIObject, COMGUIDS.IID_IContextMenu, out obj) == 0)
				{
					IContextMenu contextMenu = obj as IContextMenu;
					if (contextMenu != null)
					{
						CMINVOKECOMMANDINFO* ptr = default(CMINVOKECOMMANDINFO*);
						ptr->cbSize = Marshal.SizeOf(typeof(CMINVOKECOMMANDINFO));
						ptr->hwnd = hwnd;
						ptr->lpVerb = Marshal.StringToCoTaskMemAnsi("properties");
						ptr->nShow = 1;
						try
						{
							contextMenu.InvokeCommand((void*)ptr);
						}
						finally
						{
							if (ptr->lpVerb != IntPtr.Zero)
							{
								Marshal.FreeCoTaskMem(ptr->lpVerb);
							}
						}
					}
				}
			}
			finally
			{
				if (obj != null)
				{
					QMarshal.ReleaseComObject(obj);
				}
			}
		}

		public static void CreateShortcut(ShellItem si, ShellItem siTargetFolder)
		{
			object obj = null;
			try
			{
				if (si.Available && MCR.SUCCEEDED(PInvoke.CoCreateInstance(COMGUIDS.CLSID_ShellLink, IntPtr.Zero, CLSCTX.INPROC_SERVER, COMGUIDS.IID_IShellLink, out obj)))
				{
					IShellLink shellLink = obj as IShellLink;
					if (shellLink != null)
					{
						shellLink.SetIDList(si.PIDL);
						if (!si.IsFolder && si.IsFileSystem && si.HasPath)
						{
							shellLink.SetWorkingDirectory(Path.GetDirectoryName(si.Path));
						}
						IPersistFile persistFile = obj as IPersistFile;
						if (persistFile != null)
						{
							string text = PathString.GetFileName(si.Path);
							if (string.IsNullOrEmpty(text))
							{
								text = PathString.SanitizeNameString(si.DisplayName);
							}
							string pszFileName = ShellMethods.MakeUniqueFileName(siTargetFolder.Path, text, FileItemType.Link);
							persistFile.Save(pszFileName, false);
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
			}
		}

		public static bool Rename(byte[] idl, string newName, IntPtr hwnd, IFileOperationProgressSink progressSink = null, bool fRenameCollision = false)
		{
			IFileOperation fileOperation = null;
			try
			{
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					IShellItem comObject = shellItem.ComObject;
					if (comObject != null)
					{
						fileOperation = ShellMethods.CreateFileOperation();
						if (fileOperation != null)
						{
							FileOperationProgressSink fileOperationProgressSink = null;
							if (progressSink == null)
							{
								fileOperationProgressSink = new FileOperationProgressSink(true);
								progressSink = fileOperationProgressSink;
							}
							using (fileOperationProgressSink)
							{
								int dwCookie;
								fileOperation.Advise(progressSink, out dwCookie);
								try
								{
									if (fileOperation.RenameItem(comObject, newName, null) == 0)
									{
										if (hwnd != IntPtr.Zero)
										{
											fileOperation.SetOwnerWindow(hwnd);
										}
										fileOperation.SetOperationFlags(64 | (fRenameCollision ? 8 : 0));
										if (fileOperation.PerformOperations() == 0)
										{
											bool flag;
											fileOperation.GetAnyOperationsAborted(out flag);
											return !flag;
										}
									}
								}
								finally
								{
									fileOperation.Unadvise(dwCookie);
								}
							}
						}
					}
				}
			}
			finally
			{
				if (fileOperation != null)
				{
					Marshal.ReleaseComObject(fileOperation);
				}
			}
			return false;
		}

		public static void PromptRename(byte[] idl, IntPtr hwnd, string caption)
		{
			using (ShellItem shellItem = new ShellItem(idl, false))
			{
				if (shellItem.Available && shellItem.CanRename && shellItem.IsFileSystem && shellItem.HasPath && !PathString.IsDrive(shellItem.Path))
				{
					using (RenameDialog renameDialog = new RenameDialog())
					{
						renameDialog.Sanitize = true;
						if (DialogResult.OK == renameDialog.ShowDialog(hwnd, shellItem.DisplayName, caption))
						{
							string newName = renameDialog.NewName;
							if (newName.Length > 0)
							{
								ShellMethods.Rename(shellItem.IDL, newName, hwnd, null, false);
							}
							else
							{
								SystemSounds.Hand.Play2();
							}
						}
						return;
					}
				}
				SystemSounds.Beep.Play2();
			}
		}

		public static IntPtr CreateNewItem(IShellBrowser shellBrowser, ShellItem shellItemDestinationFolder, bool fFolder, IntPtr hwnd, string nameProposal)
		{
			IntPtr intPtr = IntPtr.Zero;
			if (!shellItemDestinationFolder.IsReadOnly)
			{
				IFileOperation fileOperation = null;
				IShellView shellView = null;
				try
				{
					IShellItem comObject = shellItemDestinationFolder.ComObject;
					if (comObject != null)
					{
						using (FileOperationProgressSink fileOperationProgressSink = new FileOperationProgressSink(true))
						{
							fileOperation = ShellMethods.CreateFileOperation();
							if (fileOperation != null)
							{
								if (!string.IsNullOrWhiteSpace(nameProposal))
								{
									nameProposal = PathString.LimitLength(PathString.SanitizeNameString(nameProposal), 255);
									if (nameProposal.Length == 0)
									{
										nameProposal = null;
									}
								}
								IFileOperation fileOperation2 = fileOperation;
								IShellItem psiDestinationFolder = comObject;
								int dwFileAttributes = fFolder ? 16 : 32;
								string pszName;
								if ((pszName = nameProposal) == null)
								{
									pszName = ShellMethods.MakeNewItemName(fFolder ? FileItemType.Folder : FileItemType.TextFile);
								}
								if (fileOperation2.NewItem(psiDestinationFolder, dwFileAttributes, pszName, null, fileOperationProgressSink) == 0)
								{
									if (hwnd != IntPtr.Zero)
									{
										fileOperation.SetOwnerWindow(hwnd);
									}
									if (fileOperation.PerformOperations() == 0)
									{
										bool flag = true;
										fileOperation.GetAnyOperationsAborted(out flag);
										if (!flag)
										{
											intPtr = PInvoke.ILClone(fileOperationProgressSink.PIDL);
										}
									}
								}
							}
						}
					}
					if (shellBrowser != null && intPtr != IntPtr.Zero && shellBrowser.QueryActiveShellView(out shellView) == 0)
					{
						shellView.Refresh();
						PInvoke.SetKeyboardState(new byte[256]);
						IOleWindow oleWindow = shellView as IOleWindow;
						if (oleWindow != null)
						{
							IntPtr focus;
							oleWindow.GetWindow(out focus);
							PInvoke.SetFocus(focus);
						}
						shellView.SelectItem(PInvoke.ILFindLastID(intPtr), (SVSIF)15);
					}
				}
				catch
				{
				}
				finally
				{
					if (fileOperation != null)
					{
						Marshal.ReleaseComObject(fileOperation);
					}
					if (shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
			}
			return intPtr;
		}

		public static void CreateShortcutFromSelection(IShellView shellView)
		{
			IShellItemArray shellItemArray = null;
			try
			{
				IFolderView folderView = shellView as IFolderView;
				if (folderView != null && folderView.GetShellItemArray(SVGIO.SELECTION, out shellItemArray) == 0)
				{
					int num;
					shellItemArray.GetCount(out num);
					if (num > 0)
					{
						using (ShellItem shellItem = new ShellItem(folderView))
						{
							if (shellItem.Available)
							{
								for (int i = 0; i < num; i++)
								{
									IShellItem comShellItem = null;
									try
									{
										if (MCR.SUCCEEDED(shellItemArray.GetItemAt(i, out comShellItem)))
										{
											using (ShellItem shellItem2 = new ShellItem(comShellItem, true))
											{
												ShellMethods.CreateShortcut(shellItem2, shellItem);
											}
										}
									}
									catch
									{
									}
								}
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
		}

		public static IFileOperation CreateFileOperation()
		{
			object obj = null;
			if (MCR.SUCCEEDED(PInvoke.CoCreateInstance(COMGUIDS.CLSID_FileOperation, IntPtr.Zero, CLSCTX.INPROC_SERVER, COMGUIDS.IID_IFileOperation, out obj)))
			{
				IFileOperation fileOperation = obj as IFileOperation;
				if (fileOperation != null)
				{
					return fileOperation;
				}
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
			}
			return null;
		}

		public static System.Runtime.InteropServices.ComTypes.IDataObject CreateDataObjectFrom(IntPtr pidl, IntPtr[] pidls)
		{
			System.Runtime.InteropServices.ComTypes.IDataObject result;
			if (pidl != IntPtr.Zero && pidls != null && pidls.Length != 0 && PInvoke.SHCreateDataObject(pidl, pidls, null, out result) == 0)
			{
				return result;
			}
			return null;
		}

		public static IShellItemArray CreateShellItemArray(IntPtr[] pidls)
		{
			IShellItemArray result;
			if (pidls != null && pidls.Length != 0 && PInvoke.SHCreateShellItemArrayFromIDLists(pidls.Length, pidls, out result) == 0)
			{
				return result;
			}
			return null;
		}

		public static bool CanDropTo(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, ShellItem siTarget, int keyState, DragDropEffects preferredEffects, out DragDropEffects lastEffects, bool fTest = true)
		{
			lastEffects = DragDropEffects.None;
			_IDropTarget dropTarget = siTarget.DropTarget;
			if (dropTarget != null)
			{
				DragDropEffects dragDropEffects = preferredEffects;
				POINT pt = new POINT(Control.MousePosition);
				if (dropTarget.OleDragEnter(dataObject, keyState, pt, ref dragDropEffects) == 0)
				{
					dragDropEffects = preferredEffects;
					if (dropTarget.OleDragOver(keyState, pt, ref dragDropEffects) == 0)
					{
						if (fTest)
						{
							dropTarget.OleDragLeave();
							lastEffects = dragDropEffects;
							return (dragDropEffects & preferredEffects) > DragDropEffects.None;
						}
						lastEffects = preferredEffects;
						return MCR.SUCCEEDED(dropTarget.OleDrop(dataObject, keyState, pt, ref lastEffects));
					}
				}
			}
			return false;
		}

		public static bool CanDropTo(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, ShellItem siTarget, DragDropEffects sourceAllowedEffects)
		{
			DragDropEffects dragDropEffects;
			return ShellMethods.CanDropTo(dataObject, siTarget, 0, sourceAllowedEffects, out dragDropEffects, true);
		}

		public static bool CanPasteTo(ShellItem siTarget)
		{
			if (ShellMethods.ClipboardContainsFileDropList(true, true))
			{
				DragDropEffects preferredDropEffectFromClipboard = ShellMethods.GetPreferredDropEffectFromClipboard();
				if (preferredDropEffectFromClipboard != DragDropEffects.None && siTarget.DropTarget != null)
				{
					System.Runtime.InteropServices.ComTypes.IDataObject dataObject = null;
					try
					{
						if (PInvoke.OleGetClipboard(out dataObject) == 0 && dataObject != null)
						{
							DragDropEffects dragDropEffects;
							ShellMethods.CanDropTo(dataObject, siTarget, 0, preferredDropEffectFromClipboard, out dragDropEffects, true);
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
			return false;
		}

		public static string StrFormatByteSize(long lSize)
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			PInvoke.StrFormatByteSizeW(lSize, stringBuilder, stringBuilder.Capacity);
			return stringBuilder.ToString();
		}

		static string MakeUniqueFileName(string path, string name, FileItemType fileItemType)
		{
			int num = 2;
			string text = name;
			switch (fileItemType)
			{
			case FileItemType.TextFile:
				text = name + ".txt";
				while (Directory.Exists(path + "\\" + text) || File.Exists(path + "\\" + text))
				{
					text = name + " (" + num++.ToString() + ").txt";
				}
				break;
			case FileItemType.Folder:
				while (Directory.Exists(path + "\\" + text) || File.Exists(path + "\\" + text))
				{
					text = name + " (" + num++.ToString() + ")";
				}
				break;
			case FileItemType.Link:
			{
				string str = StringResources.LoadIndirectString("@shell32.dll,-4153", "Shortcut", true);
				string format = StringResources.LoadIndirectString("@shell32.dll,-4154", "{0} - Shortcut ({1}).lnk", true).Replace("%s", "{0}").Replace("()", "({1})");
				text = name + " - " + str + ".lnk";
				while (Directory.Exists(path + "\\" + text) || File.Exists(path + "\\" + text))
				{
					try
					{
						text = string.Format(format, name, num++);
					}
					catch
					{
						text = "_" + text;
					}
				}
				break;
			}
			}
			return path + "\\" + text;
		}

		public static string MakeZeroDelimitedStrings(IEnumerable<string> strs)
		{
			string text = string.Join("\0", strs);
			if (text.Length == 0)
			{
				text = "\0\0";
			}
			return text + "\0\0";
		}

		public static string[] ExtractZeroDelimitedStrings(IntPtr p, int cbSize, bool fUnicode = true)
		{
			byte[] array = new byte[cbSize];
			Marshal.Copy(p, array, 0, cbSize);
			return (fUnicode ? Encoding.Unicode : Encoding.ASCII).GetString(array).Split(new char[1], StringSplitOptions.RemoveEmptyEntries);
		}

		public static bool IsIDLNullOrEmpty(byte[] idl)
		{
			return idl == null || idl.Length < 2;
		}

		public static string MakeNewItemName(FileItemType fileItemType)
		{
			switch (fileItemType)
			{
			case FileItemType.TextFile:
				return ShellMethods.MakeNewTextName();
			case FileItemType.Folder:
				return ShellMethods.MakeNewFolderName();
			case FileItemType.Link:
				return ShellMethods.MakeNewLinkName();
			default:
				return "New Item";
			}
		}

		static string MakeNewFolderName()
		{
			if (ShellMethods.strNewFolder == null)
			{
				string text = null;
				using (RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey("Folder\\ShellNew"))
				{
					if (registryKey != null)
					{
						text = (registryKey.GetValue("ItemName") as string);
					}
				}
				ShellMethods.strNewFolder = StringResources.LoadIndirectString(text ?? "@shell32.dll,-30396", "New folder", false);
			}
			return ShellMethods.strNewFolder;
		}

		static string MakeNewTextName()
		{
			if (ShellMethods.strNewText == null)
			{
				string text = null;
				using (RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey(".txt\\ShellNew"))
				{
					if (registryKey != null)
					{
						text = (registryKey.GetValue("ItemName") as string);
					}
				}
				ShellMethods.strNewText = StringResources.LoadIndirectString(text ?? "@%SystemRoot%\\system32\\notepad.exe,-470", "New Text Document", false) + ".txt";
			}
			return ShellMethods.strNewText;
		}

		static string MakeNewLinkName()
		{
			if (ShellMethods.strNewShortcut == null)
			{
				string text = null;
				using (RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey(".lnk\\ShellNew"))
				{
					if (registryKey != null)
					{
						text = (registryKey.GetValue("ItemName") as string);
					}
				}
				ShellMethods.strNewShortcut = StringResources.LoadIndirectString(text ?? "@shell32.dll,-30397", "New Shortcut", false);
			}
			return ShellMethods.strNewShortcut;
		}

		[Conditional("DEBUG")]
		public static void CreateShortcutToNotExist()
		{
			IntPtr simpleIDListFromPath = ShellMethods.GetSimpleIDListFromPath("C:\\Users\\Quizo\\Desktop\\Unko", FileAttributes.Directory);
			IShellFolder shellFolder = null;
			try
			{
				IntPtr obj;
				if (ShellMethods.TryBindToParent(simpleIDListFromPath, out shellFolder, out obj))
				{
					using (ShellItem desktop = ShellItem.Desktop)
					{
						System.Runtime.InteropServices.ComTypes.IDataObject dataObject = ShellMethods.CreateDataObjectFrom(desktop, obj.AsArray<IntPtr>());
						try
						{
							ShellFileOperation.Link(dataObject, desktop);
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
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
				if (simpleIDListFromPath != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(simpleIDListFromPath);
				}
			}
		}

		static IntPtr pidlRecycleBinFolder;

		static string strNewText;

		static string strNewFolder;

		static string strNewShortcut;
	}
}
