using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class OperationLogger
	{
		static OperationLogger()
		{
			string str = string.Empty;
			try
			{
				using (WindowsIdentity current = WindowsIdentity.GetCurrent())
				{
					str = current.User.Value;
				}
			}
			catch
			{
			}
			OperationLogger.passWord = "QTTabBarFileOperationLog" + str;
			OperationLogger.Deserialize();
		}

		public static void Add(OperationLogger.LogOperation op, OperationLogger.LogSite site, int hresult, IShellItem psi1, IShellItem psi2, bool fPre = false, string name = null)
		{
			try
			{
				if (Config.Bool(Scts.LogFileOperations))
				{
					using (ShellItem shellItem = new ShellItem((psi1 == null) ? IntPtr.Zero : psi1.GetIDList(), true))
					{
						using (ShellItem shellItem2 = new ShellItem((psi2 == null) ? IntPtr.Zero : psi2.GetIDList(), true))
						{
							OperationLogItem operationLogItem = new OperationLogItem
							{
								Operation = op,
								Site = site,
								DateTime = DateTime.Now,
								HRESULT = hresult
							};
							switch (op)
							{
							case OperationLogger.LogOperation.Copying:
							case OperationLogger.LogOperation.Copy:
							case OperationLogger.LogOperation.Moving:
							case OperationLogger.LogOperation.Move:
								operationLogItem.Path1 = shellItem.Path;
								operationLogItem.Path2 = shellItem2.Path;
								break;
							case OperationLogger.LogOperation.Deleting:
								operationLogItem.Path1 = shellItem.Path;
								break;
							case OperationLogger.LogOperation.Delete:
								operationLogItem.Path1 = shellItem.Path;
								if (psi2 == null && hresult == 2555912)
								{
									operationLogItem.Operation = OperationLogger.LogOperation.DeleteNuke;
								}
								break;
							case OperationLogger.LogOperation.Rename:
								operationLogItem.Path1 = shellItem.Path;
								operationLogItem.Path2 = shellItem2.Path;
								if (operationLogItem.Path1 == operationLogItem.Path2)
								{
									return;
								}
								break;
							case OperationLogger.LogOperation.New:
								operationLogItem.Path1 = shellItem2.Path;
								break;
							}
							if (OperationLogger.rwLock.TryEnterWriteLock(1000))
							{
								try
								{
									OperationLogger.lst.Add(operationLogItem);
									OperationLogger.Dispatch();
								}
								finally
								{
									OperationLogger.rwLock.ExitWriteLock();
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

		public static void Clear()
		{
			OperationLogger.rwLock.EnterWriteLock();
			try
			{
				OperationLogItem.ClearCounter();
				OperationLogger.lst.Clear();
				OperationLogger.Dispatch();
				File.Delete(OperationLogger.exportFolderPath + "\\" + OperationLogger.exportFileName);
			}
			catch
			{
			}
			finally
			{
				OperationLogger.rwLock.ExitWriteLock();
			}
		}

		public static void Filter(DataGridView dgv, string str)
		{
			OperationLogger.rwLock.EnterReadLock();
			try
			{
				if (OperationLogger.subscriber == dgv)
				{
					BindingSource bindingSource = (BindingSource)dgv.DataSource;
					bindingSource.RaiseListChangedEvents = false;
					bindingSource.SuspendBinding();
					if (string.IsNullOrEmpty(str))
					{
						bindingSource.DataSource = OperationLogger.lst;
					}
					else
					{
						List<OperationLogItem> list = (from oli in OperationLogger.lst
						where (oli.Path1 != null && oli.Path1.IndexOf(str, StringComparison.OrdinalIgnoreCase) != -1) || (oli.Path2 != null && oli.Path2.IndexOf(str, StringComparison.OrdinalIgnoreCase) != -1) || oli.Operation.ToString().IndexOf(str, StringComparison.OrdinalIgnoreCase) != -1
						select oli).ToList<OperationLogItem>();
						if (list.Count == 0)
						{
							bindingSource.Clear();
						}
						else
						{
							bindingSource.DataSource = list;
						}
					}
					bindingSource.RaiseListChangedEvents = true;
					bindingSource.ResumeBinding();
					bindingSource.ResetBindings(false);
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
			finally
			{
				OperationLogger.rwLock.ExitReadLock();
			}
		}

		static void Dispatch()
		{
			try
			{
				if (OperationLogger.subscriber != null && OperationLogger.subscriber.IsHandleCreated && !OperationLogger.subscriber.IsDisposed)
				{
					OperationLogger.subscriber.BeginInvoke(new Action(delegate()
					{
						((BindingSource)OperationLogger.subscriber.DataSource).ResetBindings(false);
					}));
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, null);
			}
		}

		public static void Subscribe(DataGridView dgv)
		{
			BindingSource bindingSource = new BindingSource();
			bindingSource.RaiseListChangedEvents = false;
			bindingSource.SuspendBinding();
			bindingSource.DataSource = OperationLogger.lst;
			bindingSource.RaiseListChangedEvents = true;
			bindingSource.ResumeBinding();
			dgv.DataSource = bindingSource;
			OperationLogger.subscriber = dgv;
		}

		public static void Unsubscribe()
		{
			OperationLogger.rwLock.EnterWriteLock();
			try
			{
				OperationLogger.subscriber = null;
			}
			finally
			{
				OperationLogger.rwLock.ExitWriteLock();
			}
		}

		static string LogFilePath
		{
			get
			{
				return OperationLogger.exportFolderPath + "\\" + OperationLogger.exportFileName;
			}
		}

		public static void Serialize()
		{
			try
			{
				Directory.CreateDirectory(OperationLogger.exportFolderPath);
				using (MemoryStream memoryStream = new MemoryStream())
				{
					XElement xelement = new XElement("QTTabBarLogFile");
					XElement xelement2 = new XElement("Items");
					foreach (OperationLogItem operationLogItem in OperationLogger.lst)
					{
						XElement xelement3 = new XElement("Item");
						xelement3.Add(new XElement("Operation", operationLogItem.Operation));
						xelement3.Add(new XElement("Path1", operationLogItem.Path1));
						xelement3.Add(new XElement("Path2", operationLogItem.Path2));
						xelement3.Add(new XElement("DateTime", operationLogItem.DateTime));
						xelement3.Add(new XElement("Site", operationLogItem.Site));
						xelement3.Add(new XElement("HRESULT", operationLogItem.HRESULT));
						xelement2.Add(xelement3);
					}
					xelement.Add(xelement2);
					xelement.Save(memoryStream);
					using (FileStream fileStream = new FileStream(OperationLogger.LogFilePath, FileMode.Create))
					{
						CasualEncryptor.EncryptStream(memoryStream, fileStream, OperationLogger.passWord);
					}
				}
			}
			catch (Exception)
			{
			}
		}

		static void Deserialize()
		{
			try
			{
				if (File.Exists(OperationLogger.LogFilePath))
				{
					using (FileStream fileStream = new FileStream(OperationLogger.LogFilePath, FileMode.Open))
					{
						if (fileStream.Length > 0L)
						{
							using (MemoryStream memoryStream = new MemoryStream())
							{
								CasualEncryptor.DecryptStream(fileStream, memoryStream, OperationLogger.passWord);
								XElement xelement = XElement.Load(memoryStream).Element("Items");
								if (xelement != null)
								{
									List<OperationLogItem> list = new List<OperationLogItem>();
									foreach (XElement xelement2 in xelement.Elements("Item"))
									{
										try
										{
											OperationLogItem operationLogItem = new OperationLogItem();
											XElement xelement3 = xelement2.Element("Operation");
											if (xelement3 != null)
											{
												OperationLogger.LogOperation operation;
												if (!Enum.TryParse<OperationLogger.LogOperation>(xelement3.Value, out operation))
												{
													continue;
												}
												operationLogItem.Operation = operation;
											}
											XElement xelement4 = xelement2.Element("Path1");
											if (xelement4 != null)
											{
												operationLogItem.Path1 = xelement4.Value;
											}
											xelement4 = xelement2.Element("Path2");
											if (xelement4 != null)
											{
												operationLogItem.Path2 = xelement4.Value;
											}
											xelement4 = xelement2.Element("DateTime");
											if (xelement4 != null)
											{
												operationLogItem.DateTime = DateTime.Parse(xelement4.Value);
											}
											xelement4 = xelement2.Element("Site");
											OperationLogger.LogSite site;
											if (Enum.TryParse<OperationLogger.LogSite>(xelement4.Value, out site))
											{
												operationLogItem.Site = site;
											}
											xelement4 = xelement2.Element("HRESULT");
											if (xelement4 != null)
											{
												operationLogItem.HRESULT = (int)xelement4;
												list.Add(operationLogItem);
											}
										}
										catch
										{
										}
									}
									OperationLogger.lst = list;
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		static DataGridView subscriber;

		static ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();

		static List<OperationLogItem> lst = new List<OperationLogItem>();

		static string exportFolderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\Quizo\\QTTabBar";

		static string exportFileName = "FileOperationLog.dat";

		static readonly string passWord;

		public enum LogOperation
		{
			Copying,
			Copy,
			Moving,
			Move,
			Linking,
			Link,
			Deleting,
			Delete,
			DeleteNuke,
			Rename,
			New,
			Undo,
			Redo
		}

		public enum LogSite
		{
			Unknown,
			Folder,
			Desktop,
			Renamer,
			SubFolderMenu,
			DragDrop
		}
	}
}
