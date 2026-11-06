using System;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ViewIncrementalSelectionCollection : IIncrementalSelectionCollection, IDisposable
	{
		public ViewIncrementalSelectionCollection(IShellView sv, bool fRelease)
		{
			this.fv = (sv as IFolderView);
			if (this.fv != null)
			{
				this.siFolder = this.fv.GetCurFolder();
			}
			this.fRelease = fRelease;
		}

		public int Count
		{
			get
			{
				int result = 0;
				if (this.fv != null)
				{
					this.fv.ItemCount(SVGIO.ALLVIEW, out result);
				}
				return result;
			}
		}

		public int FocusedItem
		{
			get
			{
				int result = 0;
				if (this.fv != null)
				{
					this.fv.GetFocusedItem(out result);
				}
				return result;
			}
		}

		public IIncrementalSelectionItem Item(int index)
		{
			if (this.siFolder != null && this.fv != null)
			{
				return new ViewIncrementalSelectionCollection.ViewIIncrementalSelectionItem(this, index);
			}
			return null;
		}

		public void ClearSelection()
		{
			if (this.fv != null)
			{
				this.fv.SelectItem(0, SVSIF.DESELECTOTHERS);
			}
		}

		public void Dispose()
		{
			if (this.fRelease && this.fv != null)
			{
				Marshal.ReleaseComObject(this.fv);
				this.fv = null;
			}
			if (this.siFolder != null)
			{
				this.siFolder.Dispose();
				this.siFolder = null;
			}
		}

		IFolderView fv;

		ShellItem siFolder;

		bool fRelease;

		sealed class ViewIIncrementalSelectionItem : IIncrementalSelectionItem
		{
			public ViewIIncrementalSelectionItem(ViewIncrementalSelectionCollection parent, int index)
			{
				this.parent = parent;
				this.index = index;
			}

			public string Text
			{
				get
				{
					IntPtr intPtr;
					this.parent.fv.Item(this.index, out intPtr);
					if (intPtr != IntPtr.Zero)
					{
						using (ShellItem shellItem = this.parent.siFolder.BindToChild(intPtr, true))
						{
							if (shellItem.Available)
							{
								return shellItem.DisplayName;
							}
						}
					}
					return null;
				}
			}

			public void Select(IncrementalSelectionModes modes)
			{
				if (!modes.HasFlag(IncrementalSelectionModes.All))
				{
					this.parent.fv.SelectItem(this.index, SVSIF.SELECT | SVSIF.DESELECTOTHERS | SVSIF.ENSUREVISIBLE | SVSIF.FOCUSED);
					return;
				}
				if (modes.HasFlag(IncrementalSelectionModes.First))
				{
					this.parent.fv.SelectItem(this.index, SVSIF.SELECT | SVSIF.ENSUREVISIBLE | SVSIF.FOCUSED);
					return;
				}
				this.parent.fv.SelectItem(this.index, SVSIF.SELECT);
			}

			ViewIncrementalSelectionCollection parent;

			int index;
		}
	}
}
