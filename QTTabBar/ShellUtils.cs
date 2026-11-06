using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using QTTabBarLib.Interop;
using SHDocVw;

namespace QTTabBarLib
{
	static class ShellUtils
	{
		public static List<byte[]> ParseSelectionData(List<string> lstItems, byte[] idlFolder, IShellBrowser shellBrowser)
		{
			List<byte[]> list = new List<byte[]>();
			IShellFolder shellFolder = null;
			IShellView shellView = null;
			try
			{
				if (idlFolder != null)
				{
					using (ShellItem shellItem = new ShellItem(idlFolder, false))
					{
						shellFolder = shellItem.ShellFolder;
						goto IL_4B;
					}
				}
				if (shellBrowser != null && shellBrowser.QueryActiveShellView(out shellView) == 0)
				{
					IFolderView folderView = shellView as IFolderView;
					if (folderView != null)
					{
						folderView.GetShellFolder(out shellFolder);
					}
				}
				IL_4B:
				if (shellFolder != null)
				{
					foreach (string text in lstItems)
					{
						try
						{
							if (Path.IsPathRooted(text) && !PathString.IsDrive(text))
							{
								text = PathString.GetFileName(text);
							}
						}
						catch
						{
						}
						IntPtr pidl;
						if (shellFolder.ParseDisplayName(IntPtr.Zero, null, text, IntPtr.Zero, out pidl, IntPtr.Zero) == 0)
						{
							using (ShellItem shellItem2 = new ShellItem(pidl, true))
							{
								if (!ShellMethods.IsIDLNullOrEmpty(shellItem2.IDL))
								{
									list.Add(shellItem2.IDL);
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
				if (shellView != null)
				{
					Marshal.ReleaseComObject(shellView);
				}
			}
			return list;
		}

		public static void PasteInto(IEnumerable<IntPtr> pidls, IntPtr hwnd)
		{
			bool flag = DragDropEffects.Move == ShellMethods.GetPreferredDropEffectFromClipboard();
			foreach (IntPtr pidl in pidls)
			{
				using (ShellItem shellItem = new ShellItem(pidl, false))
				{
					shellItem.PasteInto(OperationLogger.LogSite.Unknown);
					if (flag)
					{
						break;
					}
				}
			}
		}

		public static void PasteInto(IEnumerable<ItemIDList> idls, IntPtr hwnd)
		{
			bool flag = DragDropEffects.Move == ShellMethods.GetPreferredDropEffectFromClipboard();
			foreach (ItemIDList itemIDList in idls)
			{
				using (ShellItem shellItem = new ShellItem(itemIDList, false))
				{
					shellItem.PasteInto(OperationLogger.LogSite.Unknown);
					if (flag)
					{
						break;
					}
				}
			}
		}

		public static IntPtr OpenCopyToDialog(string itemName, int c, bool fCopy, IntPtr hwndOwner)
		{
			using (FolderBrowserDialogEx folderBrowserDialogEx = new FolderBrowserDialogEx())
			{
				string strIndirect = fCopy ? "@shell32.dll,-30375" : "@shell32.dll,-30376";
				string strIndirect2 = fCopy ? "@shell32.dll,-30377" : "@shell32.dll,-30378";
				string defaultString = fCopy ? "Select the place where you want to copy '%1', then click the Copy button." : "Select the place where you want to move '%1', then click the Move button.";
				string defaultString2 = fCopy ? "Select the place where you want to copy these %1!d! items, then click the Copy button." : "Select the place where you want to move these %1!d! items, then click the Move button.";
				string strIndirect3 = fCopy ? "@shell32.dll,-30379" : "@shell32.dll,-30380";
				string defaultString3 = fCopy ? "Copy Items" : "Move Items";
				folderBrowserDialogEx.ShowNewFolderButton = true;
				folderBrowserDialogEx.ShowEditBox = true;
				if (c > 1)
				{
					folderBrowserDialogEx.Title = StringResources.LoadIndirectString(strIndirect2, defaultString2, true).Replace("%1!d!", c.ToString());
				}
				else
				{
					folderBrowserDialogEx.Title = StringResources.LoadIndirectString(strIndirect, defaultString, true).Replace("%1", itemName);
				}
				folderBrowserDialogEx.CaptionText = StringResources.LoadIndirectString(strIndirect3, defaultString3, true);
				if (DialogResult.OK == folderBrowserDialogEx.ShowDialog(hwndOwner))
				{
					return folderBrowserDialogEx.PIDL;
				}
			}
			return IntPtr.Zero;
		}

		public static bool TryGetPropertyKey(string str, out PROPERTYKEY key)
		{
			if (string.IsNullOrWhiteSpace(str))
			{
				key = default(PROPERTYKEY);
				return false;
			}
			if (ShellUtils.dicCanonicalName.TryGetValue(str, out key))
			{
				return true;
			}
			if (ShellUtils.dicDisplayName.TryGetValue(str, out key))
			{
				return true;
			}
			object obj = null;
			bool result;
			try
			{
				if (MCR.SUCCEEDED(PInvoke.PSGetPropertyDescriptionByName(str, COMGUIDS.IID_IPropertyDescription, out obj)))
				{
					IPropertyDescription propertyDescription = obj as IPropertyDescription;
					if (propertyDescription != null && MCR.SUCCEEDED(propertyDescription.GetPropertyKey(out key)))
					{
						ShellUtils.dicCanonicalName[str] = key;
						IntPtr intPtr;
						if (MCR.SUCCEEDED(propertyDescription.GetDisplayName(out intPtr)) && intPtr != IntPtr.Zero)
						{
							string text = Marshal.PtrToStringUni(intPtr);
							if (!string.IsNullOrEmpty(text))
							{
								ShellUtils.dicDisplayName[text] = key;
							}
							PInvoke.CoTaskMemFree(intPtr);
						}
						return true;
					}
				}
				if (ShellUtils.tryGetKeyFromDisplayName(str, out key))
				{
					ShellUtils.dicDisplayName[str] = key;
					result = true;
				}
				else
				{
					result = false;
				}
			}
			finally
			{
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
			}
			return result;
		}

		unsafe static bool tryGetKeyFromDisplayName(string str, out PROPERTYKEY key)
		{
			IShellFolder shellFolder = null;
			bool result;
			try
			{
				if (MCR.SUCCEEDED(PInvoke.SHGetDesktopFolder(out shellFolder)))
				{
					IShellFolder2 shellFolder2 = shellFolder as IShellFolder2;
					if (shellFolder2 != null)
					{
						SHELLDETAILS* ptr = stackalloc SHELLDETAILS[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(SHELLDETAILS))];
						StringBuilder stringBuilder = new StringBuilder(260);
						int num = 0;
						while (MCR.SUCCEEDED(shellFolder2.GetDetailsOf(IntPtr.Zero, num, ptr)) && num < 500)
						{
							PInvoke.StrRetToBuf(ref ptr->str, IntPtr.Zero, stringBuilder, stringBuilder.Capacity);
							if (string.Equals(str, stringBuilder.ToString(), StringComparison.OrdinalIgnoreCase) && MCR.SUCCEEDED(shellFolder2.MapColumnToSCID(num, out key)))
							{
								return true;
							}
							num++;
						}
					}
				}
				key = default(PROPERTYKEY);
				result = false;
			}
			finally
			{
				if (shellFolder != null)
				{
					Marshal.ReleaseComObject(shellFolder);
				}
			}
			return result;
		}

		public static void SaveDesktopIconPositions(IWin32Window window, string path = null)
		{
			IShellBrowser dekstopShellBrowser = ShellUtils.getDekstopShellBrowser();
			IShellView shellView = null;
			if (dekstopShellBrowser != null)
			{
				try
				{
					if (!MCR.SUCCEEDED(dekstopShellBrowser.QueryActiveShellView(out shellView)))
					{
						MessageBox.Show(window, "Failed to get desktop IShellView.", "QTTabBar");
						return;
					}
					IFolderView2 folderView = shellView as IFolderView2;
					if (folderView != null)
					{
						IList<Tuple<string, byte[], Point>> itemPositions = ShellUtils.getItemPositions(folderView);
						if (itemPositions.Count > 0)
						{
							using (SaveFileDialog saveFileDialog = new SaveFileDialog())
							{
								saveFileDialog.Title = StringResources.Option.Miscs[17];
								saveFileDialog.Filter = "XML file (*.xml)|*.xml";
								saveFileDialog.FileName = (path ?? "DesktopIconPositions.xml");
								if (path != null || DialogResult.OK == saveFileDialog.ShowDialog(window))
								{
									FOLDERVIEWMODE viewMode = FOLDERVIEWMODE.FVM_ICON;
									int iconSize = 48;
									folderView.GetViewModeAndIconSize(out viewMode, out iconSize);
									FOLDERFLAGS folderflags;
									folderView.GetCurrentFolderFlags(out folderflags);
									bool fSnapToGrid = folderflags.HasFlag(FOLDERFLAGS.FWF_SNAPTOGRID);
									ShellUtils.SerializeIconPositions(saveFileDialog.FileName, itemPositions, Screen.AllScreens, viewMode, iconSize, fSnapToGrid);
								}
								return;
							}
						}
						MessageBox.Show(window, "No items on the desktop or failed to get...", "QTTabBar");
						return;
					}
					MessageBox.Show(window, "Failed to get desktop IFolderView2.", "QTTabBar");
					return;
				}
				finally
				{
					if (shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
					if (dekstopShellBrowser != null)
					{
						Marshal.ReleaseComObject(dekstopShellBrowser);
					}
				}
			}
			MessageBox.Show(window, "Failed to get desktop IShellBrowser.", "QTTabBar");
		}

		static void SerializeIconPositions(string path, IList<Tuple<string, byte[], Point>> lst, Screen[] screens, FOLDERVIEWMODE viewMode, int iconSize, bool fSnapToGrid)
		{
			try
			{
				using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
				{
					RectangleConverter rectangleConverter = new RectangleConverter();
					PointConverter pointConverter = new PointConverter();
					XElement xelement = new XElement("DesktopIconPositions");
					XElement xelement2 = new XElement("Screens");
					for (int i = 0; i < screens.Length; i++)
					{
						xelement2.Add(new XElement("Screen", rectangleConverter.ConvertToString(screens[i].Bounds)));
					}
					xelement.Add(xelement2);
					xelement.Add(new XElement("IconSize", iconSize));
					xelement.Add(new XElement("ViewMode", (int)viewMode));
					xelement.Add(new XElement("SnapToGrid", fSnapToGrid));
					XElement xelement3 = new XElement("Items");
					foreach (Tuple<string, byte[], Point> tuple in lst)
					{
						string item = tuple.Item1;
						byte[] item2 = tuple.Item2;
						Point item3 = tuple.Item3;
						if (!ShellMethods.IsIDLNullOrEmpty(item2))
						{
							xelement3.Add(new XElement("Item", new object[]
							{
								new XAttribute("Name", item),
								new XElement("IDL", PersistenceWriter.ByteArrayToString(item2)),
								new XElement("Point", pointConverter.ConvertToString(item3))
							}));
						}
					}
					xelement.Add(xelement3);
					xelement.Save(fileStream);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), "Error");
			}
		}

		static IList<Tuple<string, byte[], Point>> getItemPositions(IFolderView2 folderView)
		{
			List<Tuple<string, byte[], Point>> list = new List<Tuple<string, byte[], Point>>();
			int num;
			folderView.ItemCount(SVGIO.ALLVIEW, out num);
			for (int i = 0; i < num; i++)
			{
				IntPtr pidl;
				if (MCR.SUCCEEDED(folderView.Item(i, out pidl)))
				{
					using (ShellItem shellItem = new ShellItem(pidl, true))
					{
						POINT point;
						if (shellItem.Available && MCR.SUCCEEDED(folderView.GetItemPosition(pidl, out point)))
						{
							list.Add(Tuple.Create<string, byte[], Point>(shellItem.DisplayName, shellItem.IDL, point.ToPoint()));
						}
					}
				}
			}
			return list;
		}

		public static void LoadDesktopIconPositions(IWin32Window window, string path = null)
		{
			using (OpenFileDialog openFileDialog = new OpenFileDialog())
			{
				openFileDialog.Title = StringResources.Option.Miscs[18];
				openFileDialog.Filter = "XML file (*.xml)|*.xml";
				openFileDialog.FileName = (path ?? "DesktopIconPositions.xml");
				if (path != null || DialogResult.OK == openFileDialog.ShowDialog(window))
				{
					FOLDERVIEWMODE folderviewmode;
					int num;
					bool flag;
					IList<Tuple<byte[], Point>> list = ShellUtils.DeserializeIconPositions(openFileDialog.FileName, Screen.AllScreens, out folderviewmode, out num, out flag);
					if (list != null)
					{
						if (list.Count > 0)
						{
							IShellBrowser dekstopShellBrowser = ShellUtils.getDekstopShellBrowser();
							IShellView shellView = null;
							if (dekstopShellBrowser != null)
							{
								try
								{
									if (MCR.SUCCEEDED(dekstopShellBrowser.QueryActiveShellView(out shellView)))
									{
										IFolderView2 folderView = shellView as IFolderView2;
										if (folderView != null)
										{
											List<IntPtr> list2 = new List<IntPtr>();
											List<POINT> list3 = new List<POINT>();
											foreach (Tuple<byte[], Point> tuple in list)
											{
												IntPtr intPtr = ShellMethods.CreateIDL(tuple.Item1);
												if (intPtr != IntPtr.Zero)
												{
													list2.Add(intPtr);
													list3.Add(new POINT(tuple.Item2));
												}
											}
											if (list2.Count > 0)
											{
												folderView.SetCurrentFolderFlags(FOLDERFLAGS.FWF_AUTOARRANGE | FOLDERFLAGS.FWF_SNAPTOGRID, FOLDERFLAGS.FWF_NONE);
												POINT[] apt = Enumerable.Repeat<POINT>(new POINT(9600, 9600), list3.Count).ToArray<POINT>();
												folderView.SelectAndPositionItems(list2.Count, list2.ToArray(), apt, int.MinValue);
												if (folderviewmode != FOLDERVIEWMODE.FVM_AUTO && num != -1)
												{
													folderView.SetViewModeAndIconSize(folderviewmode, Config.EnsureRange(num, 256, 16));
												}
												folderView.SelectAndPositionItems(list2.Count, list2.ToArray(), list3.ToArray(), int.MinValue);
												if (flag)
												{
													IntPtr intPtr2;
													shellView.GetWindow(out intPtr2);
													if (intPtr2 != IntPtr.Zero)
													{
														PInvoke.SendMessage(intPtr2, 273, (IntPtr)28788, IntPtr.Zero);
													}
												}
												list2.FreePidls();
											}
										}
										else
										{
											MessageBox.Show(window, "Failed to get desktop IFolderView2.", "QTTabBar");
										}
									}
									else
									{
										MessageBox.Show(window, "Failed to get desktop IShellView.", "QTTabBar");
									}
									return;
								}
								finally
								{
									if (shellView != null)
									{
										Marshal.ReleaseComObject(shellView);
									}
								}
							}
							MessageBox.Show(window, "Failed to get desktop IShellBrowser.", "QTTabBar");
						}
						else
						{
							MessageBox.Show(window, "Failed to get icon positions. XML file is invalid.", "QTTabBar");
						}
					}
				}
			}
		}

		static IList<Tuple<byte[], Point>> DeserializeIconPositions(string path, Screen[] screensCurrent, out FOLDERVIEWMODE viewMode, out int iconSize, out bool fSnapToGrid)
		{
			viewMode = FOLDERVIEWMODE.FVM_AUTO;
			iconSize = -1;
			fSnapToGrid = true;
			try
			{
				using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
				{
					RectangleConverter rectangleConverter = new RectangleConverter();
					PointConverter pointConverter = new PointConverter();
					XElement xelement = XElement.Load(fileStream);
					if (xelement != null)
					{
						XElement xelement2 = xelement.Element("Screens");
						List<Rectangle> list = new List<Rectangle>();
						if (xelement2 != null)
						{
							foreach (XElement xelement3 in xelement2.Elements("Screen"))
							{
								try
								{
									list.Add((Rectangle)rectangleConverter.ConvertFromString(xelement3.Value));
								}
								catch
								{
								}
							}
						}
						bool flag = false;
						if (screensCurrent.Length != list.Count)
						{
							flag = true;
						}
						else
						{
							for (int i = 0; i < list.Count; i++)
							{
								if (list[i] != screensCurrent[i].Bounds)
								{
									flag = true;
									break;
								}
							}
						}
						if (flag && DialogResult.Yes != MessageBox.Show("Screens unmatched. Icons might not be positioned correctly.\r\nDo you want to continue?", "QTTabBar", MessageBoxButtons.YesNo))
						{
							return null;
						}
						XElement xelement4 = xelement.Element("IconSize");
						if (xelement4 != null)
						{
							int.TryParse(xelement4.Value, out iconSize);
						}
						XElement xelement5 = xelement.Element("ViewMode");
						if (xelement5 != null)
						{
							viewMode = EnumValidator.GetValueSafe<FOLDERVIEWMODE>(xelement5.Value, FOLDERVIEWMODE.FVM_ICON);
						}
						XElement xelement6 = xelement.Element("SnapToGrid");
						if (xelement6 != null)
						{
							bool.TryParse(xelement6.Value, out fSnapToGrid);
						}
						List<Tuple<byte[], Point>> list2 = new List<Tuple<byte[], Point>>();
						XElement xelement7 = xelement.Element("Items");
						if (xelement7 != null)
						{
							foreach (XElement xelement8 in xelement7.Elements("Item"))
							{
								XElement xelement9 = xelement8.Element("IDL");
								XElement xelement10 = xelement8.Element("Point");
								if (xelement9 != null && xelement10 != null)
								{
									try
									{
										byte[] array = PersistenceReader.ParseByteArray(xelement9.Value);
										Point item = (Point)pointConverter.ConvertFromString(xelement10.Value);
										if (!ShellMethods.IsIDLNullOrEmpty(array))
										{
											list2.Add(Tuple.Create<byte[], Point>(array, item));
										}
									}
									catch
									{
									}
								}
							}
						}
						return list2;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString(), "Error");
			}
			return null;
		}

		static IShellBrowser getDekstopShellBrowser()
		{
			ShellWindows shellWindows = null;
			object obj = null;
			try
			{
				shellWindows = (ShellWindows)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("9BA05972-F6A8-11CF-A442-00A0C90A8F39")));
				object obj2 = null;
				object obj3 = null;
				int num;
				obj = shellWindows.FindWindowSW(ref obj2, ref obj3, 8, out num, 1);
				_IServiceProvider iserviceProvider = obj as _IServiceProvider;
				if (iserviceProvider != null)
				{
					object obj4;
					iserviceProvider.QueryService(COMGUIDS.SID_SShellBrowser, COMGUIDS.IID_IShellBrowser, out obj4);
					return obj4 as IShellBrowser;
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (shellWindows != null)
				{
					Marshal.ReleaseComObject(shellWindows);
				}
				if (obj != null)
				{
					Marshal.ReleaseComObject(obj);
				}
			}
			return null;
		}

		public static IList<ItemIDList> AggregateIDLs(ItemIDList idl, IList<ItemIDList> selection)
		{
			if (selection != null)
			{
				if (idl == null)
				{
					return new List<ItemIDList>(selection);
				}
				List<ItemIDList> list = new List<ItemIDList>
				{
					idl
				};
				if (selection.Count > 0)
				{
					list.AddRange(selection);
					List<IntPtr> list2 = ShellMethods.EliminateDuplicateIDLs(list);
					if (list2.Count != list.Count)
					{
						list.Clear();
						using (List<IntPtr>.Enumerator enumerator = list2.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								IntPtr pidl = enumerator.Current;
								using (ShellItem shellItem = new ShellItem(pidl, true))
								{
									list.Add(shellItem);
								}
							}
							return list;
						}
					}
					list2.FreePidls();
				}
				return list;
			}
			else
			{
				if (idl != null)
				{
					return new List<ItemIDList>
					{
						idl
					};
				}
				throw new ArgumentNullException();
			}
		}

		public static bool BindToParent(IList<ItemIDList> idls, out IShellFolder shellFolder, out IntPtr[] apidl)
		{
			apidl = null;
			shellFolder = null;
			List<IntPtr> list = new List<IntPtr>();
			foreach (ItemIDList itemIDList in idls)
			{
				using (ShellItem shellItem = new ShellItem(itemIDList, false))
				{
					if (shellItem.Available)
					{
						if (shellFolder == null)
						{
							ShellMethods.TryBindToParent(shellItem, out shellFolder);
						}
						IntPtr lastPIDL = shellItem.LastPIDL;
						if (lastPIDL != IntPtr.Zero)
						{
							list.Add(PInvoke.ILClone(lastPIDL));
						}
					}
				}
			}
			if (shellFolder != null && list.Count > 0)
			{
				apidl = list.ToArray();
				return true;
			}
			if (shellFolder != null)
			{
				Marshal.ReleaseComObject(shellFolder);
				shellFolder = null;
			}
			list.FreePidls();
			return false;
		}

		public static IEnumerable<ItemIDList> EnumerateIDLs(ShellItem shellItemFolder, SHCONTF shcontf)
		{
			IShellFolder sf = shellItemFolder.ShellFolder;
			IEnumIDList e = null;
			try
			{
				if (sf.EnumObjects(IntPtr.Zero, shcontf, out e) == 0)
				{
					IntPtr intPtr;
					while (e.Next(out intPtr))
					{
						if (intPtr != IntPtr.Zero)
						{
							byte[] idldata = ShellMethods.GetIDLData(intPtr);
							PInvoke.CoTaskMemFree(intPtr);
							yield return (ItemIDList)idldata;
						}
					}
				}
			}
			finally
			{
				if (e != null)
				{
					Marshal.ReleaseComObject(e);
				}
				if (sf != null)
				{
					Marshal.ReleaseComObject(sf);
				}
			}
			yield break;
			yield break;
		}

		public static IEnumerable<string> EnumeratePaths(ShellItem shellItemFolder, SHCONTF shcontf)
		{
			IShellFolder sf = shellItemFolder.ShellFolder;
			IEnumIDList e = null;
			try
			{
				if (sf.EnumObjects(IntPtr.Zero, shcontf, out e) == 0)
				{
					IntPtr intPtr;
					while (e.Next(out intPtr))
					{
						if (intPtr != IntPtr.Zero)
						{
							using (ShellItem si = new ShellItem(shellItemFolder, intPtr))
							{
								string path = si.Path;
								PInvoke.CoTaskMemFree(intPtr);
								yield return path;
							}
							ShellItem si = null;
						}
					}
				}
			}
			finally
			{
				if (e != null)
				{
					Marshal.ReleaseComObject(e);
				}
				if (sf != null)
				{
					Marshal.ReleaseComObject(sf);
				}
			}
			yield break;
			yield break;
		}

		static IDictionary<string, PROPERTYKEY> dicDisplayName = new Dictionary<string, PROPERTYKEY>(StringComparer.OrdinalIgnoreCase);

		static IDictionary<string, PROPERTYKEY> dicCanonicalName = new Dictionary<string, PROPERTYKEY>(StringComparer.OrdinalIgnoreCase);
	}
}
