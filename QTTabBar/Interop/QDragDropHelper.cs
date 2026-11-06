using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;

namespace QTTabBarLib.Interop
{
	sealed class QDragDropHelper : IDisposable
	{
		public QDragDropHelper()
		{
			this.dragDropHelper = new DragDropHelper();
		}

		public QDragDropHelper(Bitmap bmpDragImage) : this()
		{
			this.bmp = bmpDragImage;
		}

		public IDropTargetHelper DropTargetHelper
		{
			get
			{
				if (this.dropTargetHelper == null)
				{
					this.dropTargetHelper = (this.dragDropHelper as IDropTargetHelper);
				}
				return this.dropTargetHelper;
			}
		}

		public bool InitializeFromBitmap(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, Point pntOffSet, int colorKey, IntPtr hwnd)
		{
			try
			{
				if (this.bmp != null)
				{
					this.CreateSourceHelper();
					if (this.dragSourceHelper != null)
					{
						SHDRAGIMAGE shdragimage = default(SHDRAGIMAGE);
						shdragimage.sizeDragImage = this.bmp.Size;
						shdragimage.ptOffset = pntOffSet;
						shdragimage.hbmpDragImage = QDragDropHelper.CreateHBitmap(this.bmp, hwnd);
						shdragimage.crColorKey = -1;
						if (this.dragSourceHelper.InitializeFromBitmap(ref shdragimage, dataObject) != 0)
						{
							if (shdragimage.hbmpDragImage != IntPtr.Zero)
							{
								PInvoke.DeleteObject(shdragimage.hbmpDragImage);
							}
							return false;
						}
						return true;
					}
				}
			}
			catch (Exception)
			{
			}
			return false;
		}

		static IntPtr CreateHBitmap(Bitmap bmp, IntPtr hwnd)
		{
			IntPtr dc = PInvoke.GetDC(hwnd);
			IntPtr intPtr = PInvoke.CreateCompatibleDC(dc);
			IntPtr intPtr2 = PInvoke.CreateCompatibleBitmap(dc, bmp.Width, bmp.Height);
			IntPtr hgdiobj = PInvoke.SelectObject(intPtr, intPtr2);
			using (Graphics graphics = Graphics.FromHdc(intPtr))
			{
				graphics.DrawImage(bmp, Point.Empty);
			}
			PInvoke.SelectObject(intPtr, hgdiobj);
			PInvoke.DeleteDC(intPtr);
			PInvoke.ReleaseDC(hwnd, dc);
			return intPtr2;
		}

		public void EnableDescription()
		{
			this.CreateSourceHelper();
			if (this.dragSourceHelper != null)
			{
				this.dragSourceHelper.SetFlags(1);
			}
		}

		public static DROPDESCRIPTION CreateFileDropDescription(ItemIDList idlTarget, DragDropEffects effects)
		{
			DROPDESCRIPTION result = default(DROPDESCRIPTION);
			using (ShellItem shellItem = new ShellItem(idlTarget, false))
			{
				DragDropEffects type = effects;
				switch (type)
				{
				default:
					result.szMessage = StringResources.CopyTo;
					break;
				case DragDropEffects.Move:
					result.szMessage = StringResources.MoveTo;
					break;
				case DragDropEffects.Link:
					result.szMessage = StringResources.LinkIn;
					break;
				case DragDropEffects.Copy | DragDropEffects.Link:
					if (shellItem.HasPath && PathString.IsPureExecutable(PathString.GetExtension(shellItem.Path)) && !shellItem.IsFolder)
					{
						result.szMessage = StringResources.OpenWith;
					}
					else
					{
						result.szMessage = StringResources.CopyTo;
					}
					type = DragDropEffects.Copy;
					break;
				}
				result.type = (DROPIMAGETYPE)type;
				result.szInsert = shellItem.DisplayName;
			}
			return result;
		}

		void CreateSourceHelper()
		{
			if (this.dragSourceHelper == null)
			{
				this.dragSourceHelper = (this.dragDropHelper as IDragSourceHelper2);
			}
		}

		~QDragDropHelper()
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
				if (this.bmp != null)
				{
					this.bmp.Dispose();
					this.bmp = null;
				}
				if (this.dragDropHelper != null)
				{
					Marshal.ReleaseComObject(this.dragDropHelper);
					this.dragDropHelper = null;
				}
				if (this.dropTargetHelper != null)
				{
					Marshal.ReleaseComObject(this.dropTargetHelper);
					this.dropTargetHelper = null;
				}
				if (this.dragSourceHelper != null)
				{
					Marshal.ReleaseComObject(this.dragSourceHelper);
					this.dragSourceHelper = null;
				}
			}
		}

		public static DragOverPart MakeVerticalDragOverPart(Rectangle rct, int y)
		{
			if (rct.Bottom - y <= rct.Height / 5)
			{
				return DragOverPart.Far;
			}
			if (y - rct.Top >= rct.Height / 5)
			{
				return DragOverPart.Center;
			}
			return DragOverPart.Near;
		}

		public static DragOverPart MakeHorizontalDragOverPart(Rectangle rct, int x)
		{
			if (QEnvironment.RightToLeft)
			{
				if (rct.Right - x <= rct.Width / 5)
				{
					return DragOverPart.Near;
				}
				if (x - rct.Left >= rct.Width / 5)
				{
					return DragOverPart.Center;
				}
				return DragOverPart.Far;
			}
			else
			{
				if (rct.Right - x <= rct.Width / 5)
				{
					return DragOverPart.Far;
				}
				if (x - rct.Left >= rct.Width / 5)
				{
					return DragOverPart.Center;
				}
				return DragOverPart.Near;
			}
		}

		public static DragOverPart MakeDragOverPart(Rectangle rct, Point pnt, bool fVertical)
		{
			if (!fVertical)
			{
				return QDragDropHelper.MakeHorizontalDragOverPart(rct, pnt.X);
			}
			return QDragDropHelper.MakeVerticalDragOverPart(rct, pnt.Y);
		}

		public static DragOverPart MakeDragOverPartNoCenter(Rectangle rct, Point pnt, bool fVertival)
		{
			if (fVertival)
			{
				if (rct.Bottom - pnt.Y > rct.Height / 2)
				{
					return DragOverPart.Near;
				}
				return DragOverPart.Far;
			}
			else if (QEnvironment.RightToLeft)
			{
				if (rct.Right - pnt.X > rct.Width / 2)
				{
					return DragOverPart.Far;
				}
				return DragOverPart.Near;
			}
			else
			{
				if (rct.Right - pnt.X > rct.Width / 2)
				{
					return DragOverPart.Near;
				}
				return DragOverPart.Far;
			}
		}

		DragDropHelper dragDropHelper;

		IDropTargetHelper dropTargetHelper;

		IDragSourceHelper2 dragSourceHelper;

		Bitmap bmp;

		bool disposed;
	}
}
