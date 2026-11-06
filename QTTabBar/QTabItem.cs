using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	class QTabItem
	{
		public event EventHandler Closed;

		public QTabItem(string title, QTabControl owner)
		{
			this.NavigationLog = new NavigationLog();
			this.title = title;
			this.owner = owner;
			this.IsDirty = true;
			this.ID = QTabItem.serialNumber++;
		}

		public QTabItem(NavigationLog navigationLog, bool fLocked)
		{
			this.NavigationLog = navigationLog;
			using (ShellItem shellItem = new ShellItem(navigationLog.Current.IDL, false))
			{
				if (shellItem.Available)
				{
					this.title = shellItem.DisplayName;
				}
			}
			this.status |= (TabStatus.Loaded | TabStatus.Dropped);
			this.IsDirty = true;
			this.ID = QTabItem.serialNumber++;
			this.fLocked = fLocked;
		}

		protected void OnPathChanged()
		{
			this.SetImageKey(false);
		}

		public virtual void OnClose()
		{
			if (this.Closed != null)
			{
				this.Closed(null, EventArgs.Empty);
				this.Closed = null;
			}
			this.owner = null;
			this.fClosed = true;
		}

		public virtual QTabItem Duplicate(bool fDeep = false)
		{
			QTabItem qtabItem = new QTabItem(this.Text, this.owner);
			qtabItem.Bounds = this.Bounds;
			qtabItem.comment = this.Comment;
			qtabItem.tooltipText = this.tooltipText;
			qtabItem.tooltipText2 = this.tooltipText2;
			qtabItem.fNowSlowTip = this.fNowSlowTip;
			qtabItem.ImageKey = this.ImageKey;
			qtabItem.status = TabStatus.Cloned;
			if (fDeep)
			{
				qtabItem.fLocked = this.fLocked;
				qtabItem.Group = this.Group;
			}
			qtabItem.NavigationLog = this.NavigationLog.Clone();
			this.Hash = (qtabItem.Hash = this.GetHashCode());
			return qtabItem;
		}

		public static QTabItem FromWithView(QTabItemWithView t)
		{
			return new QTabItem(t.NavigationLog.Clone(), t.Locked)
			{
				title = t.title,
				Bounds = t.Bounds,
				comment = t.Comment,
				tooltipText = t.tooltipText,
				tooltipText2 = t.tooltipText2,
				fNowSlowTip = t.fNowSlowTip,
				ImageKey = t.ImageKey,
				status = TabStatus.Cloned
			};
		}

		public virtual void ResetOwner(QTabControl owner, bool fAdd)
		{
			if (owner != null && this.owner != owner)
			{
				if (this.Closed != null)
				{
					this.Closed(null, EventArgs.Empty);
					this.Closed = null;
				}
				this.owner = owner;
				if (fAdd)
				{
					this.owner.Tabs.Add(this);
				}
				this.fClosed = false;
				this.ID = QTabItem.serialNumber++;
			}
		}

		public string Text
		{
			get
			{
				return this.title ?? string.Empty;
			}
			set
			{
				if (this.title != value)
				{
					this.title = value;
					this.IsDirty = true;
					if (this.owner != null)
					{
						this.owner.Refresh();
					}
				}
			}
		}

		public string ToolTipText
		{
			get
			{
				bool flag = Control.ModifierKeys == Keys.Shift;
				if (this.fNowSlowTip ^ flag)
				{
					this.tooltipText2 = null;
				}
				if (this.tooltipText2 == null && !this.NavigationLog.Current.IsEmpty)
				{
					this.fNowSlowTip = flag;
					using (ShellItem shellItem = new ShellItem(this.NavigationLog.Current.IDL, IntPtr.Zero, ResolveOption.Silent, flag ? 3000 : 200, false))
					{
						if (shellItem.Available)
						{
							this.tooltipText2 = ShellMethods.GetShellInfoTipText(shellItem.PIDL, flag);
						}
					}
					if (this.tooltipText2 == null && !string.IsNullOrEmpty(this.NavigationLog.Current.Path) && !PathString.IsNetwork(this.NavigationLog.Current.Path))
					{
						this.tooltipText2 = ShellMethods.GetShellInfoTipText(this.NavigationLog.Current.Path, flag);
					}
				}
				return this.tooltipText + (string.IsNullOrEmpty(this.tooltipText) ? string.Empty : "\r\n") + this.tooltipText2;
			}
			set
			{
				this.fNowSlowTip = false;
				this.tooltipText2 = null;
				this.tooltipText = value;
			}
		}

		public string DriveLetter
		{
			get
			{
				string text = this.NavigationLog.Current.EnsurePath();
				if (text != null && text.Length > 3 && PathString.IsDrive(text.Substring(0, 3)))
				{
					return text.ToUpper()[0].ToString();
				}
				return string.Empty;
			}
		}

		public string Comment
		{
			get
			{
				return this.comment ?? string.Empty;
			}
			set
			{
				if (value != this.comment)
				{
					this.comment = value;
					this.IsDirty = true;
				}
			}
		}

		public string ImageKey
		{
			get
			{
				if (this.NavigationLog.PendingItemIDList != null && !this.FirstImageKeyRetrieved)
				{
					this.SetImageKey(false);
				}
				this.FirstImageKeyRetrieved = true;
				return this.imageKey;
			}
			set
			{
				this.imageKey = value;
			}
		}

		public string CurrentPath
		{
			get
			{
				return this.NavigationLog.Current.EnsurePath();
			}
		}

		public byte[] CurrentIDL
		{
			get
			{
				return this.NavigationLog.Current.IDL;
			}
		}

		public LogData CurrentLogData
		{
			get
			{
				if (this.NavigationLog.PendingItemIDList != null)
				{
					return new LogData(this.NavigationLog.PendingItemIDList);
				}
				return this.NavigationLog.Current;
			}
		}

		public virtual TabStatus Status
		{
			get
			{
				return this.status;
			}
			set
			{
				this.status = value;
				if (value == TabStatus.None)
				{
					this.iRollbacks = 0;
				}
			}
		}

		public int RollBacks
		{
			get
			{
				return this.iRollbacks;
			}
		}

		public bool IsStartUp
		{
			get
			{
				return this.UnderLine || this.Italic;
			}
		}

		public bool IsRestored { get; set; }

		public bool IsDefault { get; set; }

		public bool IsDirty { get; set; }

		public bool IsActive
		{
			get
			{
				if (this.owner != null)
				{
					int num = this.owner.Tabs.IndexOf(this);
					return num != -1 && num == this.owner.SelectedIndex;
				}
				return false;
			}
		}

		public Rectangle Bounds
		{
			get
			{
				return this.bounds;
			}
			set
			{
				this.bounds = value;
			}
		}

		public Rectangle ScrolledBounds
		{
			get
			{
				Rectangle result = this.Bounds;
				if (this.owner != null)
				{
					result.X += this.owner.TabOffset;
				}
				return result;
			}
		}

		public bool Locked
		{
			get
			{
				return this.fLocked;
			}
			set
			{
				if (this.fLocked != value)
				{
					this.fLocked = value;
					this.IsDirty = true;
					if (this.owner != null)
					{
						if (this.IsActive)
						{
							this.owner.OnTabLayoutChanged(TabLayoutChanges.TabLock);
						}
						this.owner.Refresh();
					}
				}
			}
		}

		public bool UnderLine { get; set; }

		public bool Italic { get; set; }

		public int Row { get; set; }

		public int Column { get; set; }

		public int Index { get; set; }

		public TabHorizontalPosition HorizontalPosition
		{
			get
			{
				return this.horizontalPosition;
			}
			set
			{
				this.horizontalPosition = value;
			}
		}

		public SizeF TitleTextSize
		{
			get
			{
				return this.sizeTitle;
			}
		}

		public SizeF SubTitleTextSize
		{
			get
			{
				return this.sizeSubTitle;
			}
		}

		public SizeF NumberTextSize
		{
			get
			{
				return this.sizeNumber;
			}
		}

		public bool IsClosed
		{
			get
			{
				return this.fClosed;
			}
		}

		public int Hash { get; protected set; }

		public int ID { get; set; }

		public int ActivationIndex { get; set; }

		public void IncrementActivationSequence()
		{
			this.ActivationIndex = ++QTabItem.activationSequence;
		}

		bool FirstImageKeyRetrieved { get; set; }

		public bool Fixed { get; set; }

		public GroupItemInfo Group { get; set; }

		public CustomViewBase AssociatedView
		{
			get
			{
				if (this.owner != null)
				{
					return this.owner.OwnerToolbar.GetViewFromTab(this);
				}
				return null;
			}
		}

		public virtual bool FirstNavigationComplete { get; set; }

		public virtual NavigationLog NavigationLog { get; protected set; }

		public void InitializeStartTab(byte[] idl, string path, bool fLocked)
		{
			this.NavigatedTo(path, idl);
			this.fLocked = fLocked;
		}

		public virtual bool NavigatedTo(string path, byte[] idl)
		{
			if (ShellMethods.IsIDLNullOrEmpty(idl))
			{
				idl = ShellMethods.GetIDLData(path);
			}
			if (!ShellMethods.IsIDLNullOrEmpty(idl))
			{
				if (new LogData(idl, path).Equals(this.NavigationLog.Current))
				{
					this.status |= TabStatus.Loaded;
				}
				else
				{
					this.NavigationLog.OnNavigationComplete(idl, path);
					this.status |= TabStatus.Loaded;
					this.OnPathChanged();
				}
				return true;
			}
			return false;
		}

		public virtual LogData GoBackward(int nCount = 1)
		{
			LogData result = this.NavigationLog.GoBackward(nCount);
			if (nCount == 1)
			{
				this.NotifyViewBrowsingBack(true);
			}
			this.OnPathChanged();
			return result;
		}

		public virtual LogData GoForward(int nCount = 1)
		{
			LogData result = this.NavigationLog.GoForward(nCount);
			if (nCount == 1)
			{
				this.NotifyViewBrowsingBack(false);
			}
			this.OnPathChanged();
			return result;
		}

		public LogData Go(bool fBack, int nCount = 1)
		{
			if (!fBack)
			{
				return this.GoForward(nCount);
			}
			return this.GoBackward(nCount);
		}

		void NotifyViewBrowsingBack(bool fBack)
		{
			CustomViewBase associatedView = this.AssociatedView;
			if (associatedView != null)
			{
				associatedView.OnBrowsingBack(fBack);
			}
		}

		public virtual List<byte[]> GetSelectedItems(out byte[] focused)
		{
			focused = this.NavigationLog.Current.FocusedItem;
			return this.NavigationLog.Current.SelectedItems;
		}

		public List<byte[]> GetSelectedItems(out byte[] focused, out ItemIDList selectionMark)
		{
			focused = this.NavigationLog.Current.FocusedItem;
			selectionMark = this.NavigationLog.Current.SelectionMark;
			return this.NavigationLog.Current.SelectedItems;
		}

		public virtual void SetSelectedItems(List<byte[]> selectedItems, byte[] focused)
		{
			this.NavigationLog.Current.SelectedItems = selectedItems;
			this.NavigationLog.Current.FocusedItem = focused;
		}

		public void SetSelectedItems(List<byte[]> selectedItems, byte[] focused, ItemIDList selectionMark)
		{
			this.NavigationLog.Current.SelectedItems = selectedItems;
			this.NavigationLog.Current.FocusedItem = focused;
			this.NavigationLog.Current.SelectionMark = selectionMark;
		}

		public virtual IList<ShellItem> GetSelection()
		{
			if (this.IsActive)
			{
				CustomViewBase associatedView = this.AssociatedView;
				if (associatedView != null)
				{
					return associatedView.GetSelection();
				}
			}
			else if (this.NavigationLog.Current.SelectedItems != null)
			{
				return (from idl in this.NavigationLog.Current.SelectedItems
				select new ShellItem((ItemIDList)this.CurrentIDL, (ItemIDList)idl)).ToList<ShellItem>();
			}
			return new List<ShellItem>();
		}

		public virtual IntPtr GetCurrentFolder()
		{
			if (!this.IsActive)
			{
				return ShellMethods.CreateIDL(this.CurrentIDL);
			}
			CustomViewBase associatedView = this.AssociatedView;
			if (associatedView != null)
			{
				return associatedView.GetCurrentFolder();
			}
			return IntPtr.Zero;
		}

		public void RefreshRectangle()
		{
			if (this.owner == null)
			{
				return;
			}
			TabDrawingHelper.PushScaling(this.owner.Scaling);
			using (Graphics graphics = this.owner.CreateGraphics())
			{
				float num = TabDrawingHelper.TAB_TEXT_SHRINK_LEFT + TabDrawingHelper.TAB_TEXT_FINALMARGIN_FAR;
				float tab_TEXT_MARGIN_HORIZONTAL = TabDrawingHelper.TAB_TEXT_MARGIN_HORIZONTAL;
				if (this.owner.DrawFolderImage)
				{
					num += (float)Graphic.GetSmallIconSize(this.owner.Scaling).Width + TabDrawingHelper.TAB_TEXT_ICON_SHRINK_LEFT;
				}
				else
				{
					num += TabDrawingHelper.TAB_TEXT_NOICON_SHRINK_LEFT;
					if (this.fLocked)
					{
						num += TabDrawingHelper.TAB_TEXT_LOCKICON_SHRINK_LEFT;
					}
				}
				if (this.owner.TabPaddingEnabled)
				{
					num += (float)this.owner.ScaledPadding.Horizontal;
				}
				if (this.owner.EnableCloseButton && !this.owner.TabCloseButtonOnHover && !this.owner.TabCloseButtonOnAlt)
				{
					num += (float)this.owner.CloseButtonSize.Width + tab_TEXT_MARGIN_HORIZONTAL;
				}
				this.sizeTitle = Graphic.MeasureText(this.Text, graphics, this.owner.GetTitleFontFor(this), this.owner.UseGDIRendering);
				this.sizeTitle.Width = this.sizeTitle.Width + 3f;
				num += this.sizeTitle.Width + tab_TEXT_MARGIN_HORIZONTAL;
				this.sizeSubTitle = SizeF.Empty;
				if (this.Comment.Length > 0)
				{
					this.sizeSubTitle = Graphic.MeasureText("@ " + this.Comment, graphics, this.owner.SubTextFont, this.owner.UseGDIRendering);
					num += this.sizeSubTitle.Width + tab_TEXT_MARGIN_HORIZONTAL;
				}
				if (this.owner.DrawNumber)
				{
					this.sizeNumber = Graphic.MeasureText("99:", graphics, this.owner.SubTextFont, this.owner.UseGDIRendering);
					num += this.sizeNumber.Width + tab_TEXT_MARGIN_HORIZONTAL;
				}
				if (!this.IsDirty && num > (float)this.owner.Width)
				{
					if (this.owner.Width > 40)
					{
						num = (float)(this.owner.Width - 40);
					}
					else
					{
						num = 32f;
					}
				}
				this.bounds = new Rectangle(this.bounds.X, this.bounds.Y, QMath.Round(num), this.owner.ScaledTabHeight);
				this.IsDirty = false;
				TabDrawingHelper.PopScaling();
			}
		}

		void SetImageKey(bool fRefresh)
		{
			if (this.owner != null && this.owner.DrawFolderImage)
			{
				string text = this.NavigationLog.Current.EnsurePath();
				byte[] idl = this.NavigationLog.Current.IDL;
				if (fRefresh && !string.IsNullOrEmpty(text))
				{
					using (ShellItem shellItem = new ShellItem(text))
					{
						if (shellItem.Available)
						{
							idl = shellItem.IDL;
						}
					}
				}
				this.ImageKey = Graphic.GetImageKey(text, idl, null, null, Graphic.ImageList, false);
			}
		}

		public void UpdateIcon(bool fRefreshIDL)
		{
			this.SetImageKey(fRefreshIDL);
		}

		public void Refresh()
		{
			if (this.owner != null)
			{
				this.owner.Refresh();
			}
		}

		public virtual bool Rename(IntPtr pidlOld, IntPtr pidlNew, out bool fCurrentRenamed)
		{
			bool flag = false;
			fCurrentRenamed = false;
			LogData logData = this.NavigationLog.Current;
			foreach (LogData logData2 in this.NavigationLog.GetLogBack())
			{
				bool flag2 = this.renameHistoryCore(pidlOld, pidlNew, logData2);
				if (logData2 == logData)
				{
					fCurrentRenamed = flag2;
				}
				flag = (flag || flag2);
			}
			foreach (LogData log in this.NavigationLog.GetLogForward())
			{
				flag |= this.renameHistoryCore(pidlOld, pidlNew, log);
			}
			if (fCurrentRenamed && this.owner != null)
			{
				this.owner.OnTabLayoutChanged(TabLayoutChanges.TabText);
			}
			return flag;
		}

		protected bool renameHistoryCore(IntPtr pidlOld, IntPtr pidlNew, LogData log)
		{
			using (ShellItem shellItem = new ShellItem(log.IDL, false))
			{
				if (shellItem.Available)
				{
					IntPtr intPtr = PInvoke.ILFindChild(pidlOld, shellItem.PIDL);
					if (intPtr != IntPtr.Zero)
					{
						using (ShellItem shellItem2 = new ShellItem(PInvoke.ILCombine(pidlNew, intPtr), true))
						{
							if (shellItem2.Available)
							{
								log.Rename(shellItem2.IDL);
								if (log.Equals(this.NavigationLog.Current))
								{
									this.Text = shellItem2.DisplayName;
									this.ToolTipText = shellItem2.Path;
								}
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		public QDataObject CreateDataObject()
		{
			int num;
			IntPtr intPtr = QTabItem.TabSerializer.Serialize(this, out num);
			if (intPtr != IntPtr.Zero)
			{
				byte[] array = new byte[num];
				Marshal.Copy(intPtr, array, 0, num);
				Marshal.FreeCoTaskMem(intPtr);
				IntPtr intPtr2 = PInvoke.GlobalAlloc(66U, (IntPtr)num);
				if (intPtr2 != IntPtr.Zero)
				{
					IntPtr destination = PInvoke.GlobalLock(intPtr2);
					Marshal.Copy(array, 0, destination, num);
					PInvoke.GlobalUnlock(intPtr2);
					FORMATETC formatetc = ClipboardFormats.CreateDefaultFormat(ClipboardFormats.Tab, TYMED.TYMED_HGLOBAL);
					STGMEDIUM stgmedium = new STGMEDIUM
					{
						tymed = TYMED.TYMED_HGLOBAL,
						unionmember = intPtr2
					};
					QDataObject qdataObject = new QDataObject();
					qdataObject.SetData(ref formatetc, ref stgmedium, true);
					return qdataObject;
				}
			}
			return null;
		}

		public IntPtr Serialize(out int size)
		{
			return QTabItem.TabSerializer.Serialize(this, out size);
		}

		public static QTabItem Deserialize(IntPtr p, bool fWithView = false, TargetView targetView = TargetView.Second)
		{
			return QTabItem.TabSerializer.Deserialize(p, fWithView, targetView);
		}

		public virtual void InitializeWith(QTabItem tab)
		{
			this.NavigationLog = tab.NavigationLog.Clone();
			this.title = tab.title;
		}

		public bool NavigateTo(ShellItem shellItem, BarCommandOptions opt = (BarCommandOptions)0)
		{
			return MCR.SUCCEEDED(this.owner.OwnerToolbar.OnNavigateTo(this, shellItem, opt));
		}

		public bool Travel(bool fBack, int n = 1, bool fNoViewActivate = false)
		{
			return this.owner.OwnerToolbar.OnTabTraveling(this, fBack, n, fNoViewActivate);
		}

		public bool Activate()
		{
			return this.owner.SelectTab(this);
		}

		public void Close(bool fDoNotCloseWindow = false)
		{
			this.owner.OwnerToolbar.OnTabClosing(this, fDoNotCloseWindow);
		}

		protected bool fNowSlowTip;

		protected TabStatus status = TabStatus.Created;

		protected int iRollbacks;

		protected string title;

		protected string comment;

		protected string tooltipText = string.Empty;

		protected string tooltipText2;

		protected string imageKey = "folder";

		protected bool fLocked;

		protected bool fClosed;

		TabHorizontalPosition horizontalPosition;

		Rectangle bounds;

		SizeF sizeTitle;

		SizeF sizeSubTitle;

		SizeF sizeNumber;

		static volatile int serialNumber = 1;

		public const string SEPARATOR_SUBTEXT = "@ ";

		public const string SEPARATOR_COMMENT = ": ";

		public const int MAX_TAB_TEXT = 64;

		protected QTabControl owner;

		static int activationSequence;

		static class TabSerializer
		{
			public static IntPtr Serialize(QTabItem tab, out int size)
			{
				size = 32;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				LogData[] logBack = tab.NavigationLog.GetLogBack();
				LogData[] logForward = tab.NavigationLog.GetLogForward();
				Array.Reverse(logBack);
				Array.Reverse(logForward);
				List<byte> list = new List<byte>();
				List<LogData> list2 = new List<LogData>(logBack);
				if (tab.NavigationLog.PendingItemIDList != null)
				{
					list2.Add(tab.NavigationLog.Current);
				}
				foreach (LogData logData in list2)
				{
					byte[] array = logData.Serialize();
					if (array != null)
					{
						list.AddRange(array);
						num++;
					}
				}
				LogData[] array2 = logForward;
				for (int i = 0; i < array2.Length; i++)
				{
					byte[] array3 = array2[i].Serialize();
					if (array3 != null)
					{
						list.AddRange(array3);
						num2++;
					}
				}
				array2 = tab.NavigationLog.Branches;
				for (int i = 0; i < array2.Length; i++)
				{
					byte[] array4 = array2[i].Serialize();
					if (array4 != null)
					{
						list.AddRange(array4);
						num3++;
					}
				}
				size += list.Count;
				IntPtr intPtr = Marshal.AllocCoTaskMem(size);
				if (intPtr != IntPtr.Zero)
				{
					Marshal.WriteInt32(intPtr, size);
					Marshal.WriteInt32(intPtr + 4, tab.ID);
					Marshal.WriteInt32(intPtr + 8, num);
					Marshal.WriteInt32(intPtr + 12, num2);
					Marshal.WriteInt32(intPtr + 16, num3);
					Marshal.WriteInt32(intPtr + 20, tab.Locked ? 1 : 0);
					Marshal.WriteInt32(intPtr + 24, 0);
					Marshal.WriteInt32(intPtr + 28, 0);
					Marshal.Copy(list.ToArray(), 0, intPtr + 32, list.Count);
					return intPtr;
				}
				return IntPtr.Zero;
			}

			public static QTabItem Deserialize(IntPtr p, bool fWithView = false, TargetView targetView = TargetView.Second)
			{
				if (p != IntPtr.Zero && Marshal.ReadInt32(p) >= 50)
				{
					Marshal.ReadInt32(p + 4);
					int num = Marshal.ReadInt32(p + 8);
					int num2 = Marshal.ReadInt32(p + 12);
					int num3 = Marshal.ReadInt32(p + 16);
					int num4 = Marshal.ReadInt32(p + 20);
					Stack<LogData> stack = new Stack<LogData>();
					Stack<LogData> stack2 = new Stack<LogData>();
					UniqueList<LogData> uniqueList = new UniqueList<LogData>();
					uniqueList.NoLimit = true;
					if (num > 0)
					{
						int num5 = 32;
						for (int i = 0; i < num; i++)
						{
							int num6;
							LogData logData = LogData.Deserialize(p + num5, out num6);
							if (logData != null)
							{
								stack.Push(logData);
							}
							num5 += num6;
						}
						for (int j = 0; j < num2; j++)
						{
							int num7;
							LogData logData2 = LogData.Deserialize(p + num5, out num7);
							if (logData2 != null)
							{
								stack2.Push(logData2);
							}
							num5 += num7;
						}
						for (int k = 0; k < num3; k++)
						{
							int num8;
							LogData logData3 = LogData.Deserialize(p + num5, out num8);
							if (logData3 != null)
							{
								uniqueList.Add(logData3);
							}
							num5 += num8;
						}
						if (stack.Count > 0)
						{
							if (!fWithView)
							{
								return new QTabItem(new NavigationLog(stack, stack2, uniqueList), (num4 & 1) != 0);
							}
							return QTabItemWithView.CreateFromLog(new NavigationLog(stack, stack2, uniqueList), (num4 & 1) != 0, targetView);
						}
					}
				}
				return null;
			}

			const int dataOffset = 32;

			const int minsize = 50;
		}
	}
}
