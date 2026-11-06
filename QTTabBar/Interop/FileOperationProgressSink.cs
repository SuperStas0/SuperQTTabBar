using System;

namespace QTTabBarLib.Interop
{
	sealed class FileOperationProgressSink : IFileOperationProgressSink, IDisposable
	{
		public FileOperationProgressSink(bool fWantPidl = true)
		{
			this.fWantPidl = fWantPidl;
		}

		~FileOperationProgressSink()
		{
			this.Dispose(false);
		}

		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		void Dispose(bool disposing)
		{
			if (!this.disposed)
			{
				if (this.pidl != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(this.pidl);
					this.pidl = IntPtr.Zero;
				}
				this.PostOperation = null;
				this.disposed = true;
			}
		}

		public event FileOperationEventHandler PreOperation;

		public event FileOperationEventHandler PostOperation;

		public event FileOperationEventHandler OperationFailed;

		public event FileOperationFinishedEventHandler OperationsFinished;

		public IntPtr PIDL
		{
			get
			{
				return this.pidl;
			}
		}

		public void InitializeLog()
		{
			this.Success = (this.Failure = 0L);
		}

		public long Success { get; set; }

		public long Failure { get; set; }

		public long Skipped { get; set; }

		public void IncrementFailure()
		{
			long failure = this.Failure;
			this.Failure = failure + 1L;
		}

		public OperationLogger.LogSite Site { get; set; }

		public DateTime StartTime { get; set; }

		public object Operationdata { get; set; }

		public int StartOperations()
		{
			this.numberOfItem = 0L;
			return 0;
		}

		public int FinishOperations(int hrResult)
		{
			if (this.OperationsFinished != null)
			{
				this.OperationsFinished(this.Success, this.Skipped, this.numberOfItem, this.StartTime, this.Operationdata);
			}
			return 0;
		}

		public int PreRenameItem(int dwFlags, IShellItem psiItem, string pszNewName)
		{
			this.numberOfItem += 1L;
			return 0;
		}

		public int PostRenameItem(int dwFlags, IShellItem psiItem, string pszNewName, int hrRename, IShellItem psiNewlyCreated)
		{
			if (this.fWantPidl && psiNewlyCreated != null)
			{
				if (this.pidl != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(this.pidl);
					this.pidl = IntPtr.Zero;
				}
				this.pidl = psiNewlyCreated.GetIDList();
			}
			if (MCR.SUCCEEDED(hrRename))
			{
				if (hrRename != 2555909)
				{
					if (hrRename == 2555915)
					{
						long num = this.Failure;
						this.Failure = num + 1L;
					}
					else
					{
						long num = this.Success;
						this.Success = num + 1L;
					}
				}
				else
				{
					long num = this.Skipped;
					this.Skipped = num + 1L;
				}
			}
			else
			{
				long num = this.Failure;
				this.Failure = num + 1L;
			}
			return 0;
		}

		public int PreMoveItem(int dwFlags, IShellItem psiItem, IShellItem psiDestinationFolder, string pszNewName)
		{
			OperationLogger.Add(OperationLogger.LogOperation.Moving, this.Site, 0, psiItem, psiDestinationFolder, true, pszNewName);
			if (this.PreOperation != null)
			{
				try
				{
					this.PreOperation(FileOperationVerb.Move, dwFlags, 0, this.numberOfItem == 0L, psiItem, psiDestinationFolder, this.Operationdata);
				}
				catch (Exception)
				{
				}
			}
			this.numberOfItem += 1L;
			return 0;
		}

		public int PostMoveItem(int dwFlags, IShellItem psiItem, IShellItem psiDestinationFolder, string pszNewName, int hrMove, IShellItem psiNewlyCreated)
		{
			OperationLogger.Add(OperationLogger.LogOperation.Move, this.Site, hrMove, psiItem, psiNewlyCreated, false, pszNewName);
			long num;
			if (MCR.SUCCEEDED(hrMove))
			{
				if (hrMove != 2555909)
				{
					if (hrMove == 2555915)
					{
						num = this.Failure;
						this.Failure = num + 1L;
					}
					else
					{
						num = this.Success;
						this.Success = num + 1L;
					}
				}
				else
				{
					num = this.Skipped;
					this.Skipped = num + 1L;
				}
				if (this.PostOperation == null)
				{
					return 0;
				}
				try
				{
					this.PostOperation(FileOperationVerb.Move, dwFlags, hrMove, !this.fFirstOperationDone, psiItem, psiNewlyCreated, this.Operationdata);
					this.fFirstOperationDone = true;
					return 0;
				}
				catch (Exception)
				{
					return 0;
				}
			}
			num = this.Failure;
			this.Failure = num + 1L;
			if (this.OperationFailed != null)
			{
				try
				{
					this.OperationFailed(FileOperationVerb.Move, dwFlags, hrMove, false, psiItem, null, this.Operationdata);
				}
				catch (Exception)
				{
				}
			}
			return 0;
		}

		public int PreCopyItem(int dwFlags, IShellItem psiItem, IShellItem psiDestinationFolder, string pszNewName)
		{
			OperationLogger.Add(OperationLogger.LogOperation.Copying, this.Site, 0, psiItem, psiDestinationFolder, true, pszNewName);
			if (this.PreOperation != null)
			{
				try
				{
					this.PreOperation(FileOperationVerb.Copy, dwFlags, 0, this.numberOfItem == 0L, psiItem, psiDestinationFolder, this.Operationdata);
				}
				catch (Exception)
				{
				}
			}
			this.numberOfItem += 1L;
			return 0;
		}

		public int PostCopyItem(int dwFlags, IShellItem psiItem, IShellItem psiDestinationFolder, string pszNewName, int hrCopy, IShellItem psiNewlyCreated)
		{
			OperationLogger.Add(OperationLogger.LogOperation.Copy, this.Site, hrCopy, psiItem, psiNewlyCreated, false, pszNewName);
			long num;
			if (MCR.SUCCEEDED(hrCopy))
			{
				if (hrCopy != 2555909)
				{
					if (hrCopy == 2555915)
					{
						num = this.Failure;
						this.Failure = num + 1L;
					}
					else
					{
						num = this.Success;
						this.Success = num + 1L;
					}
				}
				else
				{
					num = this.Skipped;
					this.Skipped = num + 1L;
				}
				if (this.PostOperation == null)
				{
					return 0;
				}
				try
				{
					this.PostOperation(FileOperationVerb.Copy, dwFlags, hrCopy, !this.fFirstOperationDone, psiItem, psiNewlyCreated, this.Operationdata);
					this.fFirstOperationDone = true;
					return 0;
				}
				catch (Exception)
				{
					return 0;
				}
			}
			num = this.Failure;
			this.Failure = num + 1L;
			if (this.OperationFailed != null)
			{
				try
				{
					this.OperationFailed(FileOperationVerb.Copy, dwFlags, hrCopy, false, psiItem, null, this.Operationdata);
				}
				catch (Exception)
				{
				}
			}
			return 0;
		}

		public int PreDeleteItem(int dwFlags, IShellItem psiItem)
		{
			OperationLogger.Add(OperationLogger.LogOperation.Deleting, this.Site, 0, psiItem, null, true, null);
			this.numberOfItem += 1L;
			return 0;
		}

		public int PostDeleteItem(int dwFlags, IShellItem psiItem, int hrDelete, IShellItem psiNewlyCreated)
		{
			OperationLogger.Add(OperationLogger.LogOperation.Delete, this.Site, hrDelete, psiItem, psiNewlyCreated, false, null);
			if (MCR.SUCCEEDED(hrDelete))
			{
				if (hrDelete != 2555909)
				{
					if (hrDelete == 2555915)
					{
						long num = this.Failure;
						this.Failure = num + 1L;
					}
					else
					{
						long num = this.Success;
						this.Success = num + 1L;
					}
				}
				else
				{
					long num = this.Skipped;
					this.Skipped = num + 1L;
				}
			}
			else
			{
				long num = this.Failure;
				this.Failure = num + 1L;
			}
			return 0;
		}

		public int PreNewItem(int dwFlags, IShellItem psiDestinationFolder, string pszNewName)
		{
			this.numberOfItem += 1L;
			return 0;
		}

		public int PostNewItem(int dwFlags, IShellItem psiDestinationFolder, string pszNewName, string pszTemplateName, int dwFileAttributes, int hrNew, IShellItem psiNewItem)
		{
			OperationLogger.Add(OperationLogger.LogOperation.New, this.Site, hrNew, psiDestinationFolder, psiNewItem, false, pszNewName);
			if (MCR.SUCCEEDED(hrNew))
			{
				long success = this.Success;
				this.Success = success + 1L;
			}
			if (this.fWantPidl && psiNewItem != null)
			{
				if (this.pidl != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(this.pidl);
					this.pidl = IntPtr.Zero;
				}
				this.pidl = psiNewItem.GetIDList();
			}
			return 0;
		}

		public int UpdateProgress(int iWorkTotal, int iWorkSoFar)
		{
			return 0;
		}

		public int ResetTimer()
		{
			return 0;
		}

		public int PauseTimer()
		{
			return 0;
		}

		public int ResumeTimer()
		{
			return 0;
		}

		bool disposed;

		IntPtr pidl;

		bool fWantPidl;

		bool fFirstOperationDone;

		long numberOfItem;
	}
}
