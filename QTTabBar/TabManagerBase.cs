using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	abstract class TabManagerBase
	{
		public TabManagerBase(QTabControl tabControl)
		{
			this.tabControl = tabControl;
		}

		public int Count
		{
			get
			{
				return this.tabControl.TabCount;
			}
		}

		public int SelectedIndex
		{
			get
			{
				return this.tabControl.SelectedIndex;
			}
			set
			{
				this.tabControl.SelectedIndex = value;
			}
		}

		public IEnumerable<QTabItem> Items
		{
			get
			{
				return this.tabControl.Tabs;
			}
		}

		public bool TabExists(byte[] idl, IShellFolder shellFolder, out QTabItem tab)
		{
			bool flag = shellFolder == null;
			tab = null;
			try
			{
				using (ShellItem shellItem = new ShellItem(idl, false))
				{
					if (!flag || PInvoke.SHGetDesktopFolder(out shellFolder) == 0)
					{
						if (this.IsActiveTabAvailable)
						{
							using (ShellItem shellItem2 = new ShellItem(this.tabControl.SelectedTab.CurrentIDL, false))
							{
								if (ShellMethods.CompareIDs(shellItem.PIDL, shellItem2.PIDL, shellFolder))
								{
									tab = this.tabControl.SelectedTab;
									return true;
								}
							}
						}
						foreach (QTabItem qtabItem in this.tabControl.Tabs)
						{
							ShellItem shellItem3 = null;
							if (!ShellMethods.IsIDLNullOrEmpty(qtabItem.CurrentIDL))
							{
								shellItem3 = new ShellItem(qtabItem.CurrentIDL, false);
							}
							else if (!string.IsNullOrEmpty(qtabItem.CurrentPath))
							{
								shellItem3 = new ShellItem(qtabItem.CurrentPath);
							}
							if (shellItem3 != null)
							{
								using (shellItem3)
								{
									if (ShellMethods.CompareIDs(shellItem.PIDL, shellItem3.PIDL, shellFolder))
									{
										tab = qtabItem;
										return true;
									}
								}
							}
						}
					}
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

		public void Reorder(int order, bool fDescending)
		{
			this.tabControl.SuspendTabLayout(false);
			try
			{
				if (order == 3)
				{
					if (this.tabControl.TabCount > 1)
					{
						int i = 0;
						int num = this.tabControl.TabCount - 1;
						while (i < num)
						{
							this.tabControl.Tabs.Swap(i, num);
							this.tabControl.Tabs.Swap(num - 1, i);
							i++;
							num--;
						}
					}
				}
				else
				{
					int num2 = fDescending ? -1 : 1;
					for (int j = 0; j < this.tabControl.TabCount - 1; j++)
					{
						for (int k = this.tabControl.TabCount - 1; k > j; k--)
						{
							if (order == 2)
							{
								if ((this.tabControl.Tabs[j].ActivationIndex - this.tabControl.Tabs[k].ActivationIndex) * num2 < 0)
								{
									this.tabControl.Tabs.Swap(j, k);
								}
							}
							else if (order == 4)
							{
								STORAGE_DEVICE_NUMBER deviceNumbers = DeviceHelper.GetDeviceNumbers(this.tabControl.Tabs[j].CurrentPath);
								int num3 = (deviceNumbers.DeviceNumber & 255) << 8 | (deviceNumbers.PartitionNumber & 255);
								STORAGE_DEVICE_NUMBER deviceNumbers2 = DeviceHelper.GetDeviceNumbers(this.tabControl.Tabs[k].CurrentPath);
								int num4 = (deviceNumbers2.DeviceNumber & 255) << 8 | (deviceNumbers2.PartitionNumber & 255);
								if (num3 == num4)
								{
									if (string.Compare(this.tabControl.Tabs[j].CurrentPath, this.tabControl.Tabs[k].CurrentPath) * num2 > 0)
									{
										this.tabControl.Tabs.Swap(j, k);
									}
								}
								else if ((num3 - num4) * num2 > 0)
								{
									this.tabControl.Tabs.Swap(j, k);
								}
							}
							else
							{
								string strA = string.Empty;
								string strB = string.Empty;
								if (order == 0)
								{
									strA = this.tabControl.Tabs[j].Text;
									strB = this.tabControl.Tabs[k].Text;
								}
								else if (order == 1)
								{
									strA = this.tabControl.Tabs[j].CurrentPath;
									strB = this.tabControl.Tabs[k].CurrentPath;
								}
								if (string.Compare(strA, strB) * num2 > 0)
								{
									this.tabControl.Tabs.Swap(j, k);
								}
							}
						}
					}
				}
				this.tabControl.EnsureVisible(this.tabControl.SelectedTab);
			}
			finally
			{
				this.tabControl.ResumeTabLayout();
			}
		}

		public void PushOntoStack(Tuple<QTabItem[], int> closedTabs)
		{
			this.stckClosedTabs.Push(closedTabs);
		}

		public int StackCount
		{
			get
			{
				return this.stckClosedTabs.Count;
			}
		}

		public int ReopenLastClosedTabSet(bool fWindow)
		{
			if (this.stckClosedTabs.Count > 0)
			{
				if (fWindow)
				{
					ExplorerOpener.Perform((from t in this.stckClosedTabs.Peek().Item1
					select (ItemIDList)t.CurrentIDL).ToList<ItemIDList>(), TargetView.None, null, 0, false, false);
					return -1;
				}
				Tuple<QTabItem[], int> tuple = this.stckClosedTabs.Pop();
				QTabItem[] item = tuple.Item1;
				int item2 = tuple.Item2;
				this.tabControl.SuspendTabLayout(true);
				this.tabControl.SetSequentialEstimate(item.Length);
				try
				{
					QTabItem qtabItem = item[0];
					qtabItem.Status = TabStatus.Loaded;
					qtabItem.ResetOwner(this.tabControl, false);
					qtabItem.RefreshRectangle();
					this.Add(qtabItem);
					if (item2 == 0)
					{
						this.tabControl.SelectTab(qtabItem);
					}
					for (int i = 1; i < item.Length; i++)
					{
						QTabItem qtabItem2 = item[i];
						qtabItem2.Status = TabStatus.Loaded;
						qtabItem2.ResetOwner(this.tabControl, false);
						qtabItem2.RefreshRectangle();
						this.Add(qtabItem2);
					}
					return qtabItem.ID;
				}
				finally
				{
					this.tabControl.ResumeTabLayout();
				}
			}
			if (Config.Get(Scts.SaveRecentTabWhen) == 0)
			{
				Stack<LogData> stack;
				using (RecentTabManager.ReadLocker)
				{
					stack = new Stack<LogData>(RecentTabManager.Items);
					goto IL_1A4;
				}
				IL_143:
				LogData logData = stack.Pop();
				QTabItem qtabItem3;
				if (!this.TabExists(logData.IDL, null, out qtabItem3))
				{
					using (ShellItem shellItem = new ShellItem(logData.IDL, true))
					{
						if (shellItem.Available)
						{
							if (fWindow)
							{
								this.OpenWindow(shellItem);
								return -1;
							}
							return this.OpenNewTab(shellItem, false, false, -1, null);
						}
					}
				}
				IL_1A4:
				if (stack.Count > 0)
				{
					goto IL_143;
				}
			}
			return -1;
		}

		public int RestoreTabs()
		{
			int num = -1;
			int num2;
			List<RestorationData> list = RestorationData.Get(false, out num2, this.TargetView);
			if (list.Count > 0)
			{
				bool flag = -1 < num2 && num2 < list.Count;
				int value = Config.Get(Scts.NewTabLocation);
				Config.Set(Scts.NewTabLocation, 0);
				this.tabControl.SuspendTabLayout(true);
				this.tabControl.SetSequentialEstimate(list.Count);
				try
				{
					for (int i = 0; i < list.Count; i++)
					{
						using (ShellItem shellItem = new ShellItem(list[i].IDL, false))
						{
							GroupItemInfo gi = null;
							if (!string.IsNullOrEmpty(list[i].GroupName))
							{
								GroupManager.TryGet(list[i].GroupName, out gi);
							}
							int num3 = this.OpenNewTab(shellItem, !flag || i != num2, false, -1, gi);
							if (num == -1)
							{
								num = num3;
							}
						}
					}
				}
				finally
				{
					Config.Set(Scts.NewTabLocation, value);
					this.tabControl.ResumeTabLayout();
				}
			}
			return num;
		}

		public void RestoreTabsOnStartUp()
		{
			int num;
			List<RestorationData> list = RestorationData.Get(false, out num, this.TargetView);
			if (list.Count > 0)
			{
				int num2;
				if (-1 < num && num < list.Count)
				{
					num2 = num;
				}
				else
				{
					num2 = 0;
				}
				bool isActiveTabAvailable = this.IsActiveTabAvailable;
				if (isActiveTabAvailable && this.TargetView == TargetView.Default)
				{
					if (list[num2].Locked)
					{
						this.ActiveTab.Locked = true;
					}
					GroupItemInfo group;
					if (!string.IsNullOrEmpty(list[num2].GroupName) && GroupManager.TryGet(list[num2].GroupName, out group))
					{
						this.ActiveTab.Group = group;
					}
					list.RemoveAt(num2);
				}
				bool flag = (this.TargetView == TargetView.Default) ? (this.tabControl.TabCount == 1 && isActiveTabAvailable) : (this.tabControl.TabCount == 0);
				QTabItem qtabItem = null;
				this.tabControl.SuspendTabLayout(false);
				try
				{
					for (int i = 0; i < list.Count; i++)
					{
						int insertPos;
						if (flag)
						{
							if (i < num2)
							{
								insertPos = this.tabControl.SelectedIndex;
							}
							else
							{
								insertPos = this.tabControl.TabCount;
							}
						}
						else
						{
							insertPos = this.tabControl.TabCount;
						}
						using (ShellItem shellItem = new ShellItem(list[i].IDL, false))
						{
							if (shellItem.Available)
							{
								QTabItem qtabItem2 = this.Open(shellItem, insertPos);
								qtabItem2.Locked = list[i].Locked;
								qtabItem2.IsRestored = true;
								if (i == num2)
								{
									qtabItem = qtabItem2;
								}
								GroupItemInfo group2;
								if (!string.IsNullOrEmpty(list[i].GroupName) && GroupManager.TryGet(list[i].GroupName, out group2))
								{
									qtabItem2.Group = group2;
								}
							}
						}
					}
					if (!isActiveTabAvailable && qtabItem != null)
					{
						this.ActiveTab = qtabItem;
					}
				}
				finally
				{
					this.tabControl.ResumeTabLayout();
				}
			}
		}

		protected void AddCoreStartUp(QTabItem tab)
		{
			if (Config.Get(Scts.GroupStartUpTabLocation) != 0)
			{
				for (int i = 0; i < this.tabControl.TabCount; i++)
				{
					QTabItem qtabItem = this.tabControl.Tabs[i];
					if (!qtabItem.IsStartUp)
					{
						switch (Config.Get(Scts.NewTabLocation))
						{
						case 0:
							if (qtabItem != this.ActiveTab && qtabItem.IsRestored)
							{
								this.tabControl.Tabs.Insert(i, tab);
								return;
							}
							break;
						case 1:
							this.tabControl.Tabs.Insert(i, tab);
							return;
						case 2:
							if (qtabItem == this.ActiveTab)
							{
								this.tabControl.Tabs.Insert(i + 1, tab);
								return;
							}
							break;
						case 3:
							if (qtabItem == this.ActiveTab)
							{
								this.tabControl.Tabs.Insert(i, tab);
								return;
							}
							break;
						}
					}
				}
				this.tabControl.Tabs.Add(tab);
				return;
			}
			if (Config.Get(Scts.NewTabLocation) == 1)
			{
				this.tabControl.Tabs.Insert(0, tab);
				return;
			}
			for (int j = this.tabControl.TabCount - 1; j > -1; j--)
			{
				QTabItem qtabItem2 = this.tabControl.Tabs[j];
				if (!qtabItem2.IsStartUp)
				{
					switch (Config.Get(Scts.NewTabLocation))
					{
					default:
						if (!qtabItem2.IsRestored)
						{
							this.tabControl.Tabs.Insert(j + 1, tab);
							return;
						}
						break;
					case 2:
						if (qtabItem2 == this.ActiveTab)
						{
							this.tabControl.Tabs.Insert(j + 1, tab);
							return;
						}
						break;
					case 3:
						if (qtabItem2 == this.ActiveTab)
						{
							this.tabControl.Tabs.Insert(j, tab);
							return;
						}
						break;
					}
				}
			}
			this.tabControl.Tabs.Insert(0, tab);
		}

		protected void AddCore(QTabItem tab)
		{
			if (this.tabControl.TabCount <= 0)
			{
				this.tabControl.Tabs.Add(tab);
				return;
			}
			switch (Config.Get(Scts.NewTabLocation))
			{
			default:
				this.tabControl.Tabs.Add(tab);
				return;
			case 1:
				this.tabControl.Tabs.Insert(0, tab);
				return;
			case 2:
				this.tabControl.Tabs.Insert(this.tabControl.SelectedIndex + 1, tab);
				return;
			case 3:
				this.tabControl.Tabs.Insert(this.tabControl.SelectedIndex, tab);
				return;
			}
		}

		public QTabItem GetNextTab(int index)
		{
			if (this.tabControl.TabCount == 0)
			{
				return null;
			}
			int num = Config.Get(Scts.NextActiveTab);
			if (index < 0)
			{
				num = 4;
			}
			switch (num)
			{
			case 0:
				return this.tabControl.Tabs[this.tabControl.TabCount - 1];
			case 1:
				return this.tabControl.Tabs[0];
			case 2:
				if (index > this.tabControl.TabCount - 1)
				{
					return this.tabControl.Tabs[this.tabControl.TabCount - 1];
				}
				if (index < 0)
				{
					return this.tabControl.Tabs[0];
				}
				return this.tabControl.Tabs[index];
			case 3:
				if (index < 1)
				{
					return this.tabControl.Tabs[0];
				}
				if (index > this.tabControl.TabCount - 1)
				{
					return this.tabControl.Tabs[this.tabControl.TabCount - 1];
				}
				return this.tabControl.Tabs[index - 1];
			}
			return this.LastActivatedTab;
		}

		public QTabItem LastActivatedTab
		{
			get
			{
				if (this.Count <= 0)
				{
					return null;
				}
				List<QTabItem> tabs = this.Items.ToList<QTabItem>();
				if (this.ActiveTab != null)
				{
					tabs.Remove(this.ActiveTab);
				}
				if (tabs.Count > 0)
				{
					return tabs.FirstOrDefault((QTabItem t1) => t1.ActivationIndex == tabs.Max((QTabItem t2) => t2.ActivationIndex));
				}
				return this.tabControl.Tabs[0];
			}
		}

		public bool IsActiveTabAvailable
		{
			get
			{
				return this.tabControl.SelectedTab != null;
			}
		}

		public abstract QTabItem Open(ShellItem shellItem, int insertPos = -1);

		public int OpenNewTab(ShellItem shellItem, bool fNoActivate = false, bool fForceNew = false, int insertPos = -1, GroupItemInfo gi = null)
		{
			if (shellItem == null || !shellItem.Available || shellItem.IsDeadLink(IntPtr.Zero, ResolveOption.Silent))
			{
				return -1;
			}
			QTabItem qtabItem;
			if (!fForceNew && Config.Bool(Scts.NoSameTab) && this.TabExists(shellItem.IDL, null, out qtabItem))
			{
				qtabItem.Group = gi;
				if (!fNoActivate && Config.Bool(Scts.ActivateNewTab))
				{
					this.tabControl.SelectTab(qtabItem);
				}
				return qtabItem.ID;
			}
			if ((!fNoActivate && Config.Bool(Scts.ActivateNewTab)) || this.tabControl.TabCount == 0)
			{
				this.tabControl.SuspendTabLayout(false);
				try
				{
					QTabItem qtabItem2 = this.Open(shellItem, insertPos);
					qtabItem2.Group = gi;
					this.tabControl.SelectTab(qtabItem2);
					return qtabItem2.ID;
				}
				finally
				{
					this.tabControl.ResumeTabLayout();
				}
			}
			QTabItem qtabItem3 = this.Open(shellItem, insertPos);
			qtabItem3.Group = gi;
			return qtabItem3.ID;
		}

		public abstract void OpenWindow(ShellItem shellItem);

		public void OpenMultipleTabs(IList<IntPtr> lstPIDLs, bool fBlockSelecting = false, bool fForceNew = false, bool fNewWindow = false, int insertPos = -1, GroupItemInfo gi = null)
		{
			List<byte[]> list = new List<byte[]>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			bool flag = false;
			string text = null;
			List<int> list4 = (from t in this.tabControl.Tabs
			select t.ID).ToList<int>();
			this.tabControl.SuspendTabLayout(true);
			try
			{
				int num = insertPos;
				foreach (IntPtr pidl in lstPIDLs)
				{
					try
					{
						using (ShellItem shellItem = new ShellItem(pidl, true))
						{
							if (shellItem.Available)
							{
								if (shellItem.IsLink)
								{
									using (ShellItem shellItem2 = shellItem.ResolveLink(this.DialogParentWindow, ResolveOption.ModalUI, Config.ResolverLongTimeout))
									{
										if (shellItem2.Available)
										{
											if (shellItem2.IsFolder && shellItem2.IsReadyIfDrive)
											{
												ShellItem shellItem3 = shellItem.IsFolder ? shellItem : shellItem2;
												if (fNewWindow)
												{
													list.Add(shellItem3.IDL);
												}
												else if (insertPos != -1)
												{
													int item = this.OpenNewTab(shellItem3, fBlockSelecting, fForceNew, num, null);
													if (!list4.Contains(item))
													{
														list4.Add(item);
														num++;
													}
													fBlockSelecting = true;
												}
												else
												{
													this.OpenNewTab(shellItem3, fBlockSelecting, fForceNew, -1, null);
													fBlockSelecting = true;
												}
												flag = true;
											}
											else if (shellItem.HasPath)
											{
												list2.Add(shellItem.Path);
											}
										}
										else
										{
											list3.Add(shellItem.DisplayName);
											text = shellItem.TargetPath;
										}
										continue;
									}
								}
								if (shellItem.IsFolder && shellItem.IsReadyIfDrive)
								{
									if (fNewWindow)
									{
										list.Add(shellItem.IDL);
									}
									else if (insertPos != -1)
									{
										int item2 = this.OpenNewTab(shellItem, fBlockSelecting, fForceNew, num, null);
										if (!list4.Contains(item2))
										{
											list4.Add(item2);
											num++;
										}
										fBlockSelecting = true;
									}
									else
									{
										this.OpenNewTab(shellItem, fBlockSelecting, fForceNew, -1, null);
										fBlockSelecting = true;
									}
									flag = true;
								}
								else if (shellItem.HasPath)
								{
									list2.Add(shellItem.Path);
								}
							}
						}
					}
					catch
					{
					}
				}
			}
			finally
			{
				this.tabControl.ResumeTabLayout();
			}
			if (list3.Count > 0)
			{
				string str = (list3.Count > 1) ? StringResources.PluralizeWithFormat(StringResources.Global._Global[0], list3.Count) : ("'" + list3[0] + "'");
				string strOptinal = (list3.Count == 1) ? text : null;
				ErrorDialog.Show(ErrorKind.DeadLink, this.DialogParentWindow, str, "QTTabBar", strOptinal);
				if (lstPIDLs.Count == list3.Count)
				{
					return;
				}
			}
			if (fNewWindow)
			{
				if (list.Count > 0)
				{
					ExplorerOpener.Perform(list.ToItemIDList(), TargetView.None, null, 0, false, false);
					return;
				}
			}
			else if (!flag)
			{
				int count = list2.Count;
			}
		}

		public abstract void Add(QTabItem tab);

		public abstract void Insert(int index, QTabItem tab);

		public abstract bool Close(QTabItem tabClosing, bool fIgnoreLock = false, bool fNoSaveSync = false, bool fNoAddToStack = false, bool fNoCloseLast = false);

		public abstract QTabItem Clone(QTabItem tab, byte[] idl = null, bool fSelect = true, int insertPos = -1);

		public abstract QTabItem ActiveTab { get; set; }

		protected abstract TargetView TargetView { get; }

		protected abstract IntPtr DialogParentWindow { get; }

		public void SwapCurrentWithNext(bool fLeft)
		{
			int selectedIndex = this.tabControl.SelectedIndex;
			if (selectedIndex != -1 && ((fLeft && 0 < selectedIndex) || (!fLeft && selectedIndex < this.tabControl.TabCount - 1)))
			{
				this.tabControl.Tabs.Swap(selectedIndex, fLeft ? (selectedIndex - 1) : (selectedIndex + 1));
				this.tabControl.EnsureVisible(this.tabControl.SelectedTab);
			}
		}

		public void SetPseudoHotIndex(int index)
		{
			this.tabControl.SetPseudoHotIndex(index);
		}

		public abstract ShellItem CreateDefaultLocation();

		protected QTabControl tabControl;

		protected Stack<Tuple<QTabItem[], int>> stckClosedTabs = new Stack<Tuple<QTabItem[], int>>();
	}
}
