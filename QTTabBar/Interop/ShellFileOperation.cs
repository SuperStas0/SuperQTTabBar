using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Schedulers;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	static class ShellFileOperation
	{
		public static void Copy(IShellItemArray sia, ShellItem siTarget, ShellFileOperationArgs arg)
		{
			if (arg == null)
			{
				throw new ArgumentNullException("arg");
			}
			List<IntPtr> pidls = sia.ExtractToPidl();
			IntPtr pidlTarget = PInvoke.ILClone(siTarget);
			Task.Factory.StartNew(delegate()
			{
				IShellItemArray shellItemArray;
				PInvoke.SHCreateShellItemArrayFromIDLists(pidls.Count, pidls.ToArray(), out shellItemArray);
				if (shellItemArray != null)
				{
					using (ShellItem shellItem = new ShellItem(pidlTarget, true))
					{
						IFileOperation fileOperation = null;
						try
						{
							fileOperation = ShellMethods.CreateFileOperation();
							if (fileOperation != null)
							{
								using (FileOperationProgressSink fileOperationProgressSink = new FileOperationProgressSink(true))
								{
									fileOperationProgressSink.Site = arg.Site;
									fileOperationProgressSink.StartTime = arg.StartTime;
									fileOperationProgressSink.Operationdata = arg.OperationData;
									fileOperationProgressSink.PreOperation += arg.PreOperation;
									fileOperationProgressSink.PostOperation += arg.PostOperation;
									fileOperationProgressSink.OperationsFinished += ShellFileOperation.operationFinishCallback;
									int dwCookie;
									fileOperation.Advise(fileOperationProgressSink, out dwCookie);
									int hresult;
									if (arg.Copy)
									{
										hresult = fileOperation.CopyItems(shellItemArray, shellItem.ComObject);
									}
									else
									{
										hresult = fileOperation.MoveItems(shellItemArray, shellItem.ComObject);
									}
									if (arg.Collision == FileOperationCollision.Rename)
									{
										fileOperation.SetOperationFlags(584);
									}
									try
									{
										if (MCR.SUCCEEDED(hresult))
										{
											fileOperation.PerformOperations();
										}
									}
									finally
									{
										fileOperation.Unadvise(dwCookie);
									}
								}
							}
						}
						catch (Exception ex)
						{
							MessageBox.Show(ex.ToString());
						}
						finally
						{
							if (fileOperation != null)
							{
								Marshal.ReleaseComObject(fileOperation);
							}
							pidls.FreePidls();
							if (shellItemArray != null)
							{
								Marshal.ReleaseComObject(shellItemArray);
							}
						}
					}
				}
			}, CancellationToken.None, TaskCreationOptions.None, new StaTaskScheduler(Environment.ProcessorCount));
		}

		public static bool Link(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, ShellItem siTarget)
		{
			DragDropEffects dragDropEffects;
			return ShellMethods.CanDropTo(dataObject, siTarget, 0, DragDropEffects.Link, out dragDropEffects, false);
		}

		public static bool PasteTo(ShellItem siTarget, OperationLogger.LogSite site, FileOperationEventHandler postOperation)
		{
			if (ShellMethods.ClipboardContainsFileDropList(true, true))
			{
				postOperation = (FileOperationEventHandler)Delegate.Combine(postOperation, ShellFileOperation.DefaultPostOperationsCallback);
				DragDropEffects preferredDropEffectFromClipboard = ShellMethods.GetPreferredDropEffectFromClipboard();
				if (preferredDropEffectFromClipboard != DragDropEffects.None)
				{
					bool flag = preferredDropEffectFromClipboard == DragDropEffects.Copy;
					System.Runtime.InteropServices.ComTypes.IDataObject dataObject = null;
					IShellItemArray shellItemArray = null;
					try
					{
						if (PInvoke.OleGetClipboard(out dataObject) == 0 && dataObject != null)
						{
							if (flag)
							{
								List<IntPtr> list = dataObject.ExtractToPidl();
								try
								{
									List<IntPtr> list2 = new List<IntPtr>();
									List<IntPtr> list3 = new List<IntPtr>();
									foreach (IntPtr intPtr in list)
									{
										if (PInvoke.ILIsParent(siTarget, intPtr, true))
										{
											list2.Add(intPtr);
										}
										else
										{
											list3.Add(intPtr);
										}
									}
									if (list2.Count > 0)
									{
										IShellItemArray shellItemArray2 = null;
										IShellItemArray shellItemArray3 = null;
										try
										{
											PInvoke.SHCreateShellItemArrayFromIDLists(list2.Count, list2.ToArray(), out shellItemArray2);
											if (shellItemArray2 != null)
											{
												ShellFileOperation.Copy(shellItemArray2, siTarget, new ShellFileOperationArgs(flag, postOperation, null, site, FileOperationCollision.Rename));
											}
											PInvoke.SHCreateShellItemArrayFromIDLists(list3.Count, list3.ToArray(), out shellItemArray3);
											if (shellItemArray3 != null)
											{
												ShellFileOperation.Copy(shellItemArray3, siTarget, new ShellFileOperationArgs(flag, postOperation, null, site, FileOperationCollision.Default));
											}
											return true;
										}
										finally
										{
											if (shellItemArray2 != null)
											{
												Marshal.ReleaseComObject(shellItemArray2);
											}
											if (shellItemArray3 != null)
											{
												Marshal.ReleaseComObject(shellItemArray3);
											}
										}
									}
								}
								finally
								{
									list.FreePidls();
								}
							}
							shellItemArray = dataObject.ToShellItemArray();
							if (shellItemArray != null)
							{
								ShellFileOperation.Copy(shellItemArray, siTarget, new ShellFileOperationArgs(flag, postOperation, null, site, FileOperationCollision.Default));
								return true;
							}
						}
					}
					finally
					{
						if (shellItemArray != null)
						{
							QMarshal.ReleaseComObject(shellItemArray);
						}
						if (dataObject != null)
						{
							QMarshal.ReleaseComObject(dataObject);
						}
					}
					return false;
				}
			}
			return false;
		}

		public static bool PasteShortcutsTo(ShellItem siTarget)
		{
			if (ShellMethods.ClipboardContainsFileDropList(true, true) && siTarget != null && siTarget.Available && !siTarget.IsReadOnly)
			{
				System.Runtime.InteropServices.ComTypes.IDataObject dataObject = null;
				try
				{
					if (PInvoke.OleGetClipboard(out dataObject) == 0)
					{
						List<IntPtr> list = dataObject.ExtractToPidl();
						if (list != null && list.Count > 0)
						{
							try
							{
								foreach (IntPtr pidl in list)
								{
									using (ShellItem shellItem = new ShellItem(pidl, false))
									{
										ShellMethods.CreateShortcut(shellItem, siTarget);
									}
								}
								return true;
							}
							finally
							{
								list.FreePidls();
							}
						}
					}
				}
				finally
				{
					if (dataObject != null)
					{
						QMarshal.ReleaseComObject(dataObject);
					}
				}
				return false;
			}
			return false;
		}

		public static bool Delete(IShellItemArray sia, IntPtr hwnd, FileOperationOptions opt, OperationLogger.LogSite site = OperationLogger.LogSite.Unknown)
		{
			if (!ShellFileOperation.NowDeleting)
			{
				IFileOperation fileOperation = null;
				ShellFileOperation.NowDeleting = true;
				try
				{
					if (sia != null)
					{
						fileOperation = ShellMethods.CreateFileOperation();
						if (fileOperation != null)
						{
							using (FileOperationProgressSink fileOperationProgressSink = new FileOperationProgressSink(true))
							{
								fileOperationProgressSink.Site = site;
								int dwCookie = 0;
								fileOperation.Advise(fileOperationProgressSink, out dwCookie);
								try
								{
									if (fileOperation.DeleteItems(sia) == 0)
									{
										if (opt.HasFlag(FileOperationOptions.Nuke))
										{
											fileOperation.SetOperationFlags(16384 | (opt.HasFlag(FileOperationOptions.Silent) ? 4 : 0));
										}
										else if (opt.HasFlag(FileOperationOptions.Silent))
										{
											fileOperation.SetOperationFlags(68);
										}
										if (hwnd != IntPtr.Zero)
										{
											fileOperation.SetOwnerWindow(hwnd);
										}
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
				finally
				{
					if (fileOperation != null)
					{
						Marshal.ReleaseComObject(fileOperation);
					}
					ShellFileOperation.NowDeleting = false;
				}
				return false;
			}
			return false;
		}

		public static void CopyFrom(ShellItem siTarget, IntPtr hwnd, FileOperationVerb verb, ShellItem shellItemInitial = null, string[] strRes = null)
		{
			if (!siTarget.IsReadOnly && siTarget.IsFileSystem && siTarget.HasPath)
			{
				using (FileOpenDialogEx fileOpenDialogEx = new FileOpenDialogEx(true))
				{
					if (shellItemInitial != null)
					{
						fileOpenDialogEx.SetFolder(shellItemInitial);
					}
					if (strRes == null || strRes.Length == 0)
					{
						strRes = StringResources.Dialogs.CopyMove;
					}
					string displayName = siTarget.DisplayName;
					switch (verb)
					{
					case FileOperationVerb.Copy:
						fileOpenDialogEx.Title = strRes[0] + string.Format(strRes[4], displayName);
						break;
					case FileOperationVerb.Move:
						fileOpenDialogEx.Title = strRes[1] + string.Format(strRes[5], displayName);
						break;
					case FileOperationVerb.Link:
						fileOpenDialogEx.Title = strRes[2] + string.Format(strRes[6], displayName);
						break;
					}
					try
					{
						if (fileOpenDialogEx.ShowDialog(hwnd) == DialogResult.OK)
						{
							IShellItemArray shellItemArray = fileOpenDialogEx.ShellItemArray;
							if (shellItemArray != null)
							{
								try
								{
									if (verb == FileOperationVerb.Link)
									{
										System.Runtime.InteropServices.ComTypes.IDataObject dataObject = shellItemArray.ToDataObject();
										if (dataObject == null)
										{
											goto IL_105;
										}
										try
										{
											ShellFileOperation.Link(dataObject, siTarget);
											goto IL_105;
										}
										finally
										{
											if (dataObject != null)
											{
												Marshal.ReleaseComObject(dataObject);
											}
										}
									}
									ShellFileOperation.Copy(shellItemArray, siTarget, new ShellFileOperationArgs(verb == FileOperationVerb.Copy, ShellFileOperation.DefaultPostOperationsCallback, null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default));
									IL_105:;
								}
								finally
								{
									Marshal.ReleaseComObject(shellItemArray);
								}
							}
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}

		public static bool CopySelection(IShellBrowser shellBrowser, ShellItem siTarget, FileOperationVerb verb)
		{
			if (siTarget != null && siTarget.Available)
			{
				IShellView shellView = null;
				try
				{
					if (shellBrowser.QueryActiveShellView(out shellView) == 0)
					{
						IFolderView folderView = shellView as IFolderView;
						if (folderView != null)
						{
							object obj;
							if (verb == FileOperationVerb.Link)
							{
								if (folderView.Items(SVGIO.SELECTION, COMGUIDS.IID_IDataObject, out obj) != 0)
								{
									goto IL_9B;
								}
								System.Runtime.InteropServices.ComTypes.IDataObject dataObject = obj as System.Runtime.InteropServices.ComTypes.IDataObject;
								if (dataObject == null)
								{
									goto IL_9B;
								}
								try
								{
									return ShellFileOperation.Link(dataObject, siTarget);
								}
								finally
								{
									Marshal.ReleaseComObject(dataObject);
								}
							}
							if (folderView.Items(SVGIO.SELECTION, COMGUIDS.IID_IShellItemArray, out obj) == 0)
							{
								IShellItemArray shellItemArray = obj as IShellItemArray;
								if (shellItemArray != null)
								{
									try
									{
										ShellFileOperation.Copy(shellItemArray, siTarget, new ShellFileOperationArgs(verb == FileOperationVerb.Copy, ShellFileOperation.DefaultPostOperationsCallback, null, OperationLogger.LogSite.Unknown, FileOperationCollision.Default));
										return true;
									}
									finally
									{
										Marshal.ReleaseComObject(shellItemArray);
									}
								}
							}
						}
					}
					IL_9B:;
				}
				finally
				{
					if (shellView != null)
					{
						Marshal.ReleaseComObject(shellView);
					}
				}
				return false;
			}
			return false;
		}

		public static FileOperationEventHandler DefaultPostOperationsCallback
		{
			get
			{
				return (FileOperationEventHandler)Delegate.Combine(ShellFileOperation.CopyCreationTimeCallback, ShellFileOperation.CheckHashOnPostOperationCallback);
			}
		}

		public static FileOperationEventHandler CopyCreationTimeCallback
		{
			get
			{
				if (!Config.Bool(Scts.CopyCreationTime))
				{
					return null;
				}
				return new FileOperationEventHandler(ShellFileOperation.copyCreationTimeCallback);
			}
		}

		public static FileOperationEventHandler ExplicitCopyCreationTimeCallback
		{
			get
			{
				return new FileOperationEventHandler(ShellFileOperation.copyCreationTimeCallback);
			}
		}

		static void copyCreationTimeCallback(FileOperationVerb verb, int flag, int hresult, bool fFirst, IShellItem psiOld, IShellItem psiNew, object operationData)
		{
			try
			{
				if (verb == FileOperationVerb.Copy)
				{
					using (ShellItem shellItem = new ShellItem(psiOld, false))
					{
						if (shellItem.IsFileSystem && shellItem.HasPath)
						{
							DateTime creationTime = File.GetCreationTime(shellItem.Path);
							using (ShellItem shellItem2 = new ShellItem(psiNew, false))
							{
								if (shellItem2.IsFileSystem && shellItem2.HasPath)
								{
									if (shellItem2.IsFileSystemFile)
									{
										FileInfo fileInfo = new FileInfo(shellItem2.Path);
										bool isReadOnly = fileInfo.IsReadOnly;
										if (isReadOnly)
										{
											fileInfo.IsReadOnly = false;
										}
										File.SetCreationTime(shellItem2.Path, creationTime);
										if (isReadOnly)
										{
											fileInfo.IsReadOnly = true;
										}
									}
									else
									{
										Directory.SetCreationTime(shellItem2.Path, creationTime);
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public static FileOperationEventHandler CheckHashOnPreMoveCallback
		{
			get
			{
				return null;
			}
		}

		public static FileOperationEventHandler ExplicitCheckHashOnPreMoveCallback
		{
			get
			{
				return null;
			}
		}

		public static FileOperationEventHandler CheckHashOnPostOperationCallback
		{
			get
			{
				return null;
			}
		}

		public static FileOperationEventHandler ExplicitCheckHashOnPostOperationCallback
		{
			get
			{
				return null;
			}
		}

		static void verifyPreMoveCallback(FileOperationVerb verb, int flags, int hresult, bool fFirst, IShellItem psiOld, IShellItem psiNew, object operationData)
		{
			if (verb == FileOperationVerb.Move)
			{
				OperationHashBag operationHashBag = operationData as OperationHashBag;
				if (operationHashBag != null)
				{
					using (ShellItem siSource = new ShellItem(psiOld, false))
					{
						if (siSource.HasPath && !operationHashBag.Paths.Exists((OperationHashBag.PathAndHash pah) => string.Equals(pah.OldPath, siSource.Path, StringComparison.OrdinalIgnoreCase)))
						{
							if (siSource.IsFileSystemFile)
							{
								string forPathAndReportSync = QHash.GetForPathAndReportSync(siSource.Path, PathString.GetFileName(siSource.Path), StringResources.Dialogs.FileHashComputer[17], 0, 52428800L);
								operationHashBag.Paths.Add(new OperationHashBag.PathAndHash
								{
									OldPath = siSource.Path,
									OldHash = forPathAndReportSync
								});
							}
							else if (siSource.IsFileSystemDirectory)
							{
								IList<Tuple<string, string>> forPathAndReportSyncRecursive = QHash.GetForPathAndReportSyncRecursive(siSource.Path, PathString.GetFileName(siSource.Path), StringResources.Dialogs.FileHashComputer[17], 0, 52428800L);
								operationHashBag.Paths.AddRange(from ph in forPathAndReportSyncRecursive
								select new OperationHashBag.PathAndHash
								{
									OldPath = ph.Item1,
									OldHash = ph.Item2
								});
							}
						}
					}
				}
			}
		}

		static void verifyPostOperationCallback(FileOperationVerb verb, int flags, int hresult, bool fFirst, IShellItem psiOld, IShellItem psiNew, object operationData)
		{
			if (MCR.FAILED(hresult))
			{
				return;
			}
			if (!ShellFileOperation.CopyEngineSuccess(hresult))
			{
				return;
			}
			OperationHashBag bag = operationData as OperationHashBag;
			if (bag != null)
			{
				using (ShellItem siSource = new ShellItem(psiOld, false))
				{
					if (verb == FileOperationVerb.Copy)
					{
						if (siSource.HasPath)
						{
							if (siSource.IsFileSystemFile)
							{
								string forPathAndReportSync = QHash.GetForPathAndReportSync(siSource.Path, PathString.GetFileName(siSource.Path), StringResources.Dialogs.FileHashComputer[15], 0, 52428800L);
								bag.Paths.Add(new OperationHashBag.PathAndHash
								{
									OldPath = siSource.Path,
									OldHash = forPathAndReportSync
								});
								goto IL_13F;
							}
							if (siSource.IsFileSystemDirectory)
							{
								IList<Tuple<string, string>> forPathAndReportSyncRecursive = QHash.GetForPathAndReportSyncRecursive(siSource.Path, PathString.GetFileName(siSource.Path), StringResources.Dialogs.FileHashComputer[15], 0, 52428800L);
								bag.Paths.AddRange(from ph in forPathAndReportSyncRecursive
								select new OperationHashBag.PathAndHash
								{
									OldPath = ph.Item1,
									OldHash = ph.Item2
								});
								goto IL_13F;
							}
						}
						return;
					}
					IL_13F:
					using (ShellItem shellItem = new ShellItem(psiNew, false))
					{
						if (shellItem.HasPath)
						{
							if (shellItem.IsFileSystemFile)
							{
								string forPathAndReportSync2 = QHash.GetForPathAndReportSync(shellItem.Path, PathString.GetFileName(shellItem.Path), StringResources.Dialogs.FileHashComputer[(verb == FileOperationVerb.Copy) ? 16 : 18], 0, 52428800L);
								OperationHashBag.PathAndHash pathAndHash = bag.Paths.Find((OperationHashBag.PathAndHash pah) => string.Equals(pah.OldPath, siSource.Path, StringComparison.OrdinalIgnoreCase));
								if (pathAndHash != null)
								{
									if (!string.Equals(pathAndHash.OldHash, forPathAndReportSync2, StringComparison.OrdinalIgnoreCase))
									{
										bag.Errors.Add(new OperationHashBag.PathAndHash
										{
											OldPath = pathAndHash.OldPath,
											OldHash = pathAndHash.OldHash,
											NewPath = shellItem.Path,
											NewHash = forPathAndReportSync2
										});
									}
								}
								else
								{
									bag.Errors.Add(new OperationHashBag.PathAndHash
									{
										OldPath = siSource.Path,
										OldHash = "Source hash failure.",
										NewPath = shellItem.Path,
										NewHash = forPathAndReportSync2
									});
								}
							}
							else if (shellItem.IsFileSystemDirectory)
							{
								QHash.GetForPathAndReportSyncRecursive(shellItem.Path, PathString.GetFileName(shellItem.Path), StringResources.Dialogs.FileHashComputer[(verb == FileOperationVerb.Copy) ? 16 : 18], 0, 52428800L).ForEach(delegate(Tuple<string, string> pahD)
								{
									OperationHashBag.PathAndHash pathAndHash2 = bag.Paths.Find((OperationHashBag.PathAndHash pahS) => string.Equals(pahS.OldPath, "xxxxxxxxxx", StringComparison.OrdinalIgnoreCase));
									if (pathAndHash2 != null)
									{
										if (!string.Equals(pathAndHash2.OldHash, pahD.Item2, StringComparison.OrdinalIgnoreCase))
										{
											bag.Errors.Add(new OperationHashBag.PathAndHash
											{
												OldPath = pathAndHash2.OldPath,
												OldHash = pathAndHash2.OldHash,
												NewPath = pahD.Item1,
												NewHash = pahD.Item2
											});
											return;
										}
									}
									else
									{
										bag.Errors.Add(new OperationHashBag.PathAndHash
										{
											OldPath = "N/A",
											OldHash = "N/A",
											NewPath = pahD.Item1,
											NewHash = pahD.Item2
										});
									}
								});
							}
						}
					}
				}
			}
		}

		static void operationFinishCallback(long success, long skipped, long numberOfItems, DateTime startTime, object operationData)
		{
			if ((DateTime.Now - startTime).TotalSeconds > 6.0)
			{
				FileOperationSound.Play(OperationSound.OperationFinished, false, false);
			}
			OperationHashBag operationHashBag = operationData as OperationHashBag;
			if (operationHashBag != null && operationHashBag.Errors.Count > 0)
			{
				ShellFileOperation.OnHashError(operationHashBag.Errors);
			}
		}

		static void OnHashError(IList<OperationHashBag.PathAndHash> pah)
		{
			string str = "";
			pah.ForEach(delegate(OperationHashBag.PathAndHash e)
			{
				str = string.Concat(new string[]
				{
					str,
					"Source:\t",
					e.OldPath,
					"\nHash:\t",
					e.OldHash,
					"\nDestination:\t",
					e.NewPath,
					"\nHash:\t",
					e.NewHash,
					"\n\n"
				});
			});
			MessageBox.Show(StringResources.Dialogs.FileHashComputer[19] + "\n\n" + str, "QTTabBar");
		}

		static bool CopyEngineSuccess(int hresult)
		{
			return hresult != 2555909 && hresult != 2555915;
		}

		const int THRESHOLD_PLAYSOUND_SECOND = 6;

		const long THRESHOLD_SHOWFORM = 52428800L;

		public static volatile bool NowDeleting;
	}
}
