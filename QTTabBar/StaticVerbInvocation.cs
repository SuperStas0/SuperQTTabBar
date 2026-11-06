using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	[ComVisible(true)]
	[Guid("6D07A5B5-E874-4F60-A3DF-2741D9D4384A")]
	public class StaticVerbInvocation : IObjectWithSite, IInitializeCommand, _IDropTarget
	{
		int OnVerbInvoked(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, Point pt)
		{
			string a = this.verb;
			if (a == "QTTabBar.openInTab" || a == "QTTabBar.openNewTab" || a == "QTTabBar.openInView")
			{
				return this.OnVerbInvokedCore(dataObject, pt);
			}
			if (a == "QTTabBar.editColor")
			{
				return ViewColorManager.OnVerbInvoked(dataObject);
			}
			if (!(a == "opennewwindow"))
			{
				return 0;
			}
			return this.OnOpenNewWindowInvoked(dataObject, pt);
		}

		VerbSource Source { get; set; }

		int OnVerbInvokedCore(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, Point pt)
		{
			object obj = null;
			try
			{
				IExplorerBrowser explorerBrowser = null;
				try
				{
					if (this.site != null)
					{
						_IServiceProvider iserviceProvider = this.site as _IServiceProvider;
						if (iserviceProvider != null && MCR.SUCCEEDED(iserviceProvider.QueryService(COMGUIDS.SID_SShellBrowser, COMGUIDS.IID_IShellBrowser, out obj)))
						{
							explorerBrowser = (obj as IExplorerBrowser);
						}
					}
				}
				catch (Exception)
				{
				}
				List<IntPtr> list = dataObject.ExtractToPidl();
				if (list != null && list.Count > 0)
				{
					if (explorerBrowser != null)
					{
						IOleWindow oleWindow = explorerBrowser as IOleWindow;
						if (oleWindow != null)
						{
							IntPtr intPtr;
							oleWindow.GetWindow(out intPtr);
							if (intPtr != IntPtr.Zero)
							{
								TargetView targetView = (TargetView)((int)PInvoke.SendMessage(intPtr, RegisteredMessage.AreYouExtraView, 0, 0));
								if (targetView != TargetView.Default)
								{
									IntPtr intPtr2 = PInvoke.SendMessage(intPtr, RegisteredMessage.GetExplorerManagerWindow, 0, 0);
									if (intPtr2 != IntPtr.Zero)
									{
										if (list.Count == 1 && this.verb == "QTTabBar.openInTab")
										{
											using (ShellItem shellItem = new ShellItem(list[0], false))
											{
												if (IntPtr.Zero != InterProcessCommunication.SendSerializedData<byte>(intPtr2, IntPtr.Zero, 18, shellItem.IDL, 1024, (int)targetView, 0))
												{
													list.FreePidls();
													return 0;
												}
												goto IL_19B;
											}
										}
										List<ItemIDList> list2 = this.PreprocessSourcePidls(list);
										if (list2.Count > 0)
										{
											if (this.verb == "QTTabBar.openInView")
											{
												targetView = TargetView.Default;
											}
											InterProcessCommunication.SendSerializedData<byte[]>(intPtr2, IntPtr.Zero, 16, list2.ToByteArray(), 1024, (int)targetView, 0);
											return 0;
										}
										return 1;
									}
								}
							}
						}
						IL_19B:
						explorerBrowser.BrowseToIDList(list[0], 0);
						list.FreePidls();
						return 0;
					}
					List<ItemIDList> idls = this.PreprocessSourcePidls(list);
					list.Clear();
					if (this.Source == VerbSource.Tree)
					{
						StaticVerbInvocation.PreprocessForTree(idls);
					}
					if (idls.Count == 0)
					{
						return 0;
					}
					BarCommandOptions barCommandOptions = (BarCommandOptions)0;
					if ((this.Source == VerbSource.Desktop || this.Source == VerbSource.Tree) && this.verb == "QTTabBar.openInView")
					{
						barCommandOptions |= BarCommandOptions.OtherView;
					}
					if (InstanceManager.CurrentHandle != IntPtr.Zero)
					{
						if (this.Source == VerbSource.DefaultView)
						{
							ExplorerManager explorereManager = InstanceManager.ExplorerManagerFromThreadID(this.threadID);
							if (explorereManager != null && explorereManager.IsAlive)
							{
								explorereManager.Invoke(new Action(delegate
								{
									explorereManager.OnVerbInvoked(idls, this.verb);
								}), null);
								return 0;
							}
						}
						TargetView targetView2 = TargetView.None;
						if (this.verb == "QTTabBar.openInView" && (this.Source != VerbSource.Desktop || Config.Get(Scts.CapturingView) == 0))
						{
							targetView2 = TargetView.Other;
						}
						if (ExplorerOpener.Delegate(idls, pt.IsEmpty ? Control.MousePosition : pt, targetView2, barCommandOptions))
						{
							ShellExtHelper.BroadCastShellFileOpened();
							return 0;
						}
					}
					Config.Initialize(false);
					Point pntScreen = Config.Bool(Scts.MoveCaptorWindow) ? (pt.IsEmpty ? Control.MousePosition : pt) : Point.Empty;
					if (ExplorerOpener.Delegate(idls, pntScreen, TargetView.None, barCommandOptions))
					{
						ShellExtHelper.BroadCastShellFileOpened();
						return 0;
					}
					if (this.Source == VerbSource.DefaultView)
					{
						return StaticVerbInvocation.fallBack(obj, dataObject);
					}
					if (Config.Bool(Scts.OpenFolderInCurrentMonitor))
					{
						WindowUtil.SetNextWindowScreen(pt.IsEmpty ? Control.MousePosition : pt);
					}
					TargetView targetView3 = TargetView.None;
					if (barCommandOptions.HasFlag(BarCommandOptions.OtherView))
					{
						if (Config.Get(Scts.CapturingView) == 0)
						{
							targetView3 = (Config.Bool(Scts.ExtraViewPriority) ? TargetView.Third : TargetView.Second);
						}
						else
						{
							targetView3 = TargetView.Default;
						}
					}
					ExplorerOpener.Perform(idls, targetView3, null, 0, false, false);
					return 0;
				}
			}
			catch (Exception)
			{
				return StaticVerbInvocation.fallBack(obj, dataObject);
			}
			finally
			{
				try
				{
					QMarshal.ReleaseComObject(obj);
				}
				catch (Exception)
				{
				}
			}
			return 0;
		}

		int OnOpenNewWindowInvoked(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, Point pt)
		{
			Config.Initialize(false);
			if (this.Source == VerbSource.StartMenu && Config.Bool(Scts.CaptureWindow))
			{
				return this.OnVerbInvokedCore(dataObject, pt);
			}
			List<IntPtr> list = dataObject.ExtractToPidl();
			if (list != null && list.Count > 0)
			{
				List<ItemIDList> list2 = this.PreprocessSourcePidls(list);
				list.Clear();
				if (list2.Count > 0)
				{
					ExplorerOpener.Perform(list2, TargetView.Default, null, 0, false, true);
				}
			}
			return 0;
		}

		List<ItemIDList> PreprocessSourcePidls(IList<IntPtr> pidls)
		{
			List<ItemIDList> list = new List<ItemIDList>();
			foreach (IntPtr pidl in pidls)
			{
				using (ShellItem shellItem = new ShellItem(pidl, true))
				{
					if (shellItem.IsFolder)
					{
						if (StaticVerbInvocation.IsSourceOutOfWindow(this.Source) && WindowCaptureManager.IsExcluded(shellItem))
						{
							if (this.verb != "opennewwindow" && this.verb != "QTTabBar.openNewWindow")
							{
								WindowUtil.OpenExplorerWithVerb(shellItem, FolderVerb.OpenNewWindow, true);
							}
							else
							{
								list.Add(shellItem);
							}
						}
						else
						{
							list.Add(shellItem);
						}
					}
					else if (this.Source == VerbSource.Tree && pidls.Count == 1)
					{
						list.Add(shellItem);
					}
				}
			}
			return list;
		}

		static int fallBack(object unk, System.Runtime.InteropServices.ComTypes.IDataObject dataObject)
		{
			try
			{
				IShellBrowser shellBrowser = unk as IShellBrowser;
				if (shellBrowser != null)
				{
					List<IntPtr> list = dataObject.ExtractToPidl();
					if (list != null && list.Count > 0)
					{
						try
						{
							return shellBrowser.BrowseObject(list[0], SBSP.SAMEBROWSER);
						}
						finally
						{
							list.FreePidls();
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return -2147467259;
		}

		static void PreprocessForTree(List<ItemIDList> idls)
		{
			if (idls.Count > 0)
			{
				using (ShellItem shellItem = new ShellItem(idls[0], false))
				{
					if (shellItem.Available && ShellMethods.ILCount(shellItem) == 2 && PathString.IsUnderLibrary(shellItem.Path))
					{
						using (ShellItem shellItem2 = new ShellItem(shellItem.Path))
						{
							idls[0] = shellItem2.ItemIDList;
						}
					}
				}
			}
		}

		static bool IsSourceOutOfWindow(VerbSource source)
		{
			return source != VerbSource.DefaultView && source != VerbSource.ExtraView && source != VerbSource.Tree;
		}

		public int Initialize(string pszCommandName, IntPtr ppb)
		{
			this.verb = pszCommandName;
			return 0;
		}

		public int SetSite(object pUnkSite)
		{
			try
			{
				if (this.site != null && pUnkSite == null)
				{
					QMarshal.ReleaseComObject(this.site);
					this.site = null;
				}
				else
				{
					this.site = pUnkSite;
					IOleWindow oleWindow = this.site as IOleWindow;
					if (oleWindow != null)
					{
						IntPtr intPtr;
						oleWindow.GetWindow(out intPtr);
						if (intPtr != IntPtr.Zero)
						{
							this.threadID = PInvoke.GetWindowThreadID(intPtr);
							this.Source = ShellExtHelper.MakeSourceFromClassName(intPtr);
						}
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			return 0;
		}

		public int GetSite(Guid riid, out IntPtr ppvSite)
		{
			try
			{
				if (this.site != null)
				{
					ppvSite = Marshal.GetIUnknownForObject(this.site);
					return 0;
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			ppvSite = IntPtr.Zero;
			return -2147467259;
		}

		public int OleDragEnter(System.Runtime.InteropServices.ComTypes.IDataObject pDataObj, int grfKeyState, POINT pt, ref DragDropEffects pdwEffect)
		{
			return 0;
		}

		public int OleDragOver(int grfKeyState, POINT pt, ref DragDropEffects pdwEffect)
		{
			return 0;
		}

		public int OleDragLeave()
		{
			return 0;
		}

		public int OleDrop(System.Runtime.InteropServices.ComTypes.IDataObject pDataObj, int grfKeyState, POINT pt, ref DragDropEffects pdwEffect)
		{
			try
			{
				return this.OnVerbInvoked(pDataObj, pt.ToPoint());
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			finally
			{
				QMarshal.FinalReleaseComObject(pDataObj);
				pdwEffect = DragDropEffects.None;
			}
			return -2147418113;
		}

		object site;

		string verb;

		int threadID;
	}
}
