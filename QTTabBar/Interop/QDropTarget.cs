using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	sealed class QDropTarget : _IDropTarget, IDisposable
	{
		public event EventHandler<QDragEventArgs> DragEnter;

		public event EventHandler<QDragEventArgs> DragOver;

		public event EventHandler DragLeave;

		public event EventHandler<QDragEventArgs> Drop;

		public event EventHandler<QDragEventArgs> AfterDrop;

		public QDropTarget(Control ctrl, bool fUseDropTargetHelper = false)
		{
			this.hwnd = ctrl.Handle;
			this.fUseHelper = fUseDropTargetHelper;
			PInvoke.RegisterDragDrop(this.hwnd, this);
		}

		~QDropTarget()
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
				this.disposed = true;
				if (this.hwnd != IntPtr.Zero)
				{
					PInvoke.RevokeDragDrop(this.hwnd);
					this.hwnd = IntPtr.Zero;
				}
			}
		}

		public int OleDragEnter(System.Runtime.InteropServices.ComTypes.IDataObject pDataObj, int grfKeyState, POINT pt, ref DragDropEffects pdwEffect)
		{
			if (this.fUseHelper)
			{
				try
				{
					if (this.dragDropHelper == null)
					{
						this.dragDropHelper = new QDragDropHelper();
					}
					POINT point = new POINT(pt.x, pt.y);
					this.dragDropHelper.DropTargetHelper.DragEnter(this.hwnd, pDataObj, ref point, pdwEffect);
				}
				catch (Exception)
				{
				}
			}
			this.dataObject = pDataObj;
			this.nItemCount = (this.nFolderCount = -1);
			this.fDescriptionChanged = false;
			if (this.DragEnter != null)
			{
				try
				{
					QDragEventArgs qdragEventArgs = new QDragEventArgs(pDataObj, grfKeyState, pt.x, pt.y, pdwEffect, DragDropEffects.None);
					this.DragEnter(this, qdragEventArgs);
					pdwEffect = qdragEventArgs.Effect;
					this.lastEffect = qdragEventArgs.Effect;
					ushort format;
					if (qdragEventArgs.Continue && pDataObj.QueryDataFormats(new ushort[]
					{
						ClipboardFormats.ShellIDList,
						15,
						ClipboardFormats.Tab,
						ClipboardFormats.TabInternal
					}, out format))
					{
						QDropTarget.GetSourceInfo(pDataObj, format, qdragEventArgs);
						this.nItemCount = qdragEventArgs.ItemCount;
						this.nFolderCount = qdragEventArgs.FolderCount;
					}
					return 0;
				}
				catch (Exception)
				{
					return 0;
				}
			}
			pdwEffect = DragDropEffects.Link;
			return 0;
		}

		public int OleDragOver(int grfKeyState, POINT pt, ref DragDropEffects pdwEffect)
		{
			try
			{
				if (this.fUseHelper)
				{
					POINT point = new POINT(pt.x, pt.y);
					this.dragDropHelper.DropTargetHelper.DragOver(ref point, pdwEffect);
				}
			}
			catch (Exception)
			{
			}
			this.lastKeyState = grfKeyState;
			if (this.DragOver != null)
			{
				try
				{
					QDragEventArgs qdragEventArgs = new QDragEventArgs(this.dataObject, grfKeyState, pt.x, pt.y, pdwEffect, this.lastEffect);
					qdragEventArgs.ItemCount = this.nItemCount;
					qdragEventArgs.FolderCount = this.nFolderCount;
					this.DragOver(this, qdragEventArgs);
					pdwEffect = qdragEventArgs.Effect;
					this.lastEffect = qdragEventArgs.Effect;
					this.fDescriptionChanged = qdragEventArgs.DropDescriptionIsChanged;
					return 0;
				}
				catch (Exception)
				{
					return 0;
				}
			}
			pdwEffect = this.lastEffect;
			return 0;
		}

		public int OleDragLeave()
		{
			if (this.fUseHelper)
			{
				try
				{
					if (this.dragDropHelper.DropTargetHelper != null)
					{
						this.dragDropHelper.DropTargetHelper.DragLeave();
					}
					this.dragDropHelper.Dispose();
					this.dragDropHelper = null;
				}
				catch (Exception)
				{
				}
			}
			if (this.DragLeave != null)
			{
				try
				{
					this.DragLeave(this, EventArgs.Empty);
				}
				catch (Exception)
				{
				}
			}
			if (this.fDescriptionChanged)
			{
				this.dataObject.SetDropDescription(new DROPDESCRIPTION
				{
					type = DROPIMAGETYPE.INVALID
				});
			}
			QMarshal.FinalReleaseComObject(this.dataObject);
			this.dataObject = null;
			this.lastKeyState = 0;
			this.lastEffect = DragDropEffects.None;
			this.nItemCount = -1;
			this.nFolderCount = -1;
			this.fDescriptionChanged = false;
			return 0;
		}

		public int OleDrop(System.Runtime.InteropServices.ComTypes.IDataObject pDataObj, int grfKeyState, POINT pt, ref DragDropEffects pdwEffect)
		{
			if (this.fUseHelper)
			{
				try
				{
					POINT point = new POINT(pt.x, pt.y);
					if (this.dragDropHelper.DropTargetHelper != null)
					{
						this.dragDropHelper.DropTargetHelper.Drop(pDataObj, ref point, pdwEffect);
					}
					this.dragDropHelper.Dispose();
					this.dragDropHelper = null;
				}
				catch (Exception)
				{
				}
			}
			try
			{
				if (pdwEffect != DragDropEffects.None && this.Drop != null)
				{
					QDragEventArgs qdragEventArgs = new QDragEventArgs(pDataObj, grfKeyState | (this.lastKeyState & 19), pt.x, pt.y, pdwEffect, this.lastEffect);
					try
					{
						qdragEventArgs.ItemCount = this.nItemCount;
						qdragEventArgs.FolderCount = this.nFolderCount;
						this.Drop(this, qdragEventArgs);
					}
					catch (Exception)
					{
					}
					if (qdragEventArgs.Continue)
					{
						try
						{
							using (ShellItem shellItem = new ShellItem(qdragEventArgs.TargetIDL, false))
							{
								if (shellItem.Available && shellItem.IsDropTarget)
								{
									if (shellItem.IsFolder && shellItem.IsFileSystem && (Config.Bool(Scts.CopyCreationTime) || Config.Bool(Scts.LogFileOperations)))
									{
										DragDropEffects dragDropEffects;
										ShellMethods.CanDropTo(pDataObj, shellItem, qdragEventArgs.KeyState, qdragEventArgs.AllowedEffect, out dragDropEffects, true);
										pdwEffect = DragDropEffects.None;
										if (dragDropEffects == DragDropEffects.Link)
										{
											if (ShellMethods.CanDropTo(pDataObj, shellItem, qdragEventArgs.KeyState, qdragEventArgs.AllowedEffect, out dragDropEffects, false))
											{
												pdwEffect = DragDropEffects.Link;
												goto IL_1E4;
											}
											goto IL_1E4;
										}
										else
										{
											IShellItemArray shellItemArray = pDataObj.ToShellItemArray();
											try
											{
												ShellFileOperation.Copy(shellItemArray, shellItem, new ShellFileOperationArgs(dragDropEffects == DragDropEffects.Copy, ShellFileOperation.DefaultPostOperationsCallback, null, OperationLogger.LogSite.DragDrop, FileOperationCollision.Default));
												pdwEffect = dragDropEffects;
												goto IL_1E4;
											}
											finally
											{
												if (shellItemArray != null)
												{
													Marshal.ReleaseComObject(shellItemArray);
												}
											}
										}
									}
									_IDropTarget dropTarget = shellItem.DropTarget;
									if (dropTarget != null)
									{
										DragDropEffects dragDropEffects2 = pdwEffect;
										if (dropTarget.OleDragEnter(pDataObj, qdragEventArgs.KeyState, pt, ref dragDropEffects2) == 0)
										{
											dragDropEffects2 = pdwEffect;
											if (dropTarget.OleDragOver(qdragEventArgs.KeyState, pt, ref dragDropEffects2) == 0)
											{
												return dropTarget.OleDrop(pDataObj, qdragEventArgs.KeyState & 44, pt, ref pdwEffect);
											}
										}
									}
								}
								IL_1E4:;
							}
							return 0;
						}
						catch (Exception)
						{
							return 0;
						}
						finally
						{
							if (this.AfterDrop != null)
							{
								this.AfterDrop(this, new QDragEventArgs(null, grfKeyState, pt.x, pt.y, DragDropEffects.None, pdwEffect));
							}
						}
					}
					pdwEffect = qdragEventArgs.Effect;
				}
			}
			finally
			{
				QMarshal.FinalReleaseComObject(pDataObj);
				if (this.dataObject != null)
				{
					QMarshal.ReleaseComObject(this.dataObject);
					this.dataObject = null;
				}
				this.lastKeyState = 0;
				this.lastEffect = DragDropEffects.None;
				this.nItemCount = -1;
				this.nFolderCount = -1;
			}
			return 0;
		}

		static void GetSourceInfo(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, ushort format, QDragEventArgs e)
		{
			if (format == ClipboardFormats.ShellIDList || format == 15)
			{
				object obj = null;
				try
				{
					if (PInvoke.SHCreateShellItemArrayFromDataObject(dataObject, COMGUIDS.IID_IShellItemArray, out obj) == 0)
					{
						IShellItemArray shellItemArray = obj as IShellItemArray;
						int num;
						if (shellItemArray != null && shellItemArray.GetCount(out num) == 0)
						{
							e.ItemCount = num;
							for (int i = 0; i < num; i++)
							{
								IShellItem shellItem = null;
								try
								{
									SFGAO sfgao;
									if (shellItemArray.GetItemAt(i, out shellItem) == 0 && MCR.SUCCEEDED(shellItem.GetAttributes(SFGAO.LINK | SFGAO.FOLDER, out sfgao)))
									{
										if (sfgao.HasFlag(SFGAO.FOLDER))
										{
											int folderCount = e.FolderCount;
											e.FolderCount = folderCount + 1;
										}
										else if (sfgao.HasFlag(SFGAO.LINK))
										{
											using (ShellItem shellItem2 = new ShellItem(shellItem.GetIDList(), true))
											{
												using (ShellItem shellItem3 = shellItem2.ResolveLink(IntPtr.Zero, ResolveOption.Silent, 200))
												{
													if (shellItem3.IsFolder)
													{
														int folderCount = e.FolderCount;
														e.FolderCount = folderCount + 1;
													}
												}
											}
										}
									}
								}
								finally
								{
									QMarshal.ReleaseComObject(shellItem);
								}
							}
						}
					}
					return;
				}
				finally
				{
					QMarshal.ReleaseComObject(obj);
				}
			}
			if (format == ClipboardFormats.Tab || format == ClipboardFormats.TabInternal)
			{
				e.ItemCount = (e.FolderCount = 1);
				return;
			}
			e.ItemCount = 1;
			e.FolderCount = 0;
		}

		public bool UseHelper
		{
			get
			{
				return this.fUseHelper;
			}
			set
			{
				this.fUseHelper = value;
			}
		}

		IntPtr hwnd;

		bool disposed;

		System.Runtime.InteropServices.ComTypes.IDataObject dataObject;

		DragDropEffects lastEffect;

		int lastKeyState;

		int nFolderCount;

		int nItemCount;

		public const string GROUP_PREFIX = "QTTabBarGroup:";

		QDragDropHelper dragDropHelper;

		bool fUseHelper;

		bool fDescriptionChanged;
	}
}
