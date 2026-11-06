using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class QUIAutomation
	{
		public static void StartMessageLoop()
		{
			Thread thread = new Thread(delegate()
			{
				QUIAutomation.c = new SyncControl();
				System.Windows.Forms.Application.Run();
			});
			thread.SetApartmentState(ApartmentState.STA);
			thread.IsBackground = true;
			thread.Start();
		}

		public static void Exit()
		{
			if (QUIAutomation.Alive)
			{
				QUIAutomation.c.Invoke(new Action(delegate()
				{
					QUIAutomation.c.Dispose();
					System.Windows.Forms.Application.ExitThread();
				}));
				QUIAutomation.c = null;
			}
		}

		static bool Alive
		{
			get
			{
				return QUIAutomation.c != null && QUIAutomation.c.IsHandleCreated;
			}
		}

		public static bool HitTestOnView(QHitTestInfo hitTestInfo)
		{
			if (hitTestInfo.fSysListView32)
			{
				QUIAutomation.HitTestSysListView32(hitTestInfo);
			}
			else if (PInvoke.GetWindowRect(hitTestInfo.hwnd).Contains(hitTestInfo.pnt) && !ShellFileOperation.NowDeleting && QUIAutomation.Alive)
			{
				QUIAutomation.c.BeginInvoke(new Action(delegate()
				{
					IntPtr zero = IntPtr.Zero;
					try
					{
						AutomationElement elementFromPoint = QUIAutomation.GetElementFromPoint(hitTestInfo.pnt, out zero);
						if (elementFromPoint != null)
						{
							QHitTestInfo hitTestInfo2 = hitTestInfo;
							AutomationElement.AutomationElementInformation automationElementInformation = elementFromPoint.Current;
							hitTestInfo2.AutomationId = automationElementInformation.AutomationId;
							QHitTestInfo hitTestInfo3 = hitTestInfo;
							automationElementInformation = elementFromPoint.Current;
							hitTestInfo3.ClassName = automationElementInformation.ClassName;
							if (hitTestInfo.ClassName == "UIItemsView" || hitTestInfo.ClassName == "UIGroupItem")
							{
								hitTestInfo.index = -1;
								hitTestInfo.fSuccess = true;
							}
							else if (hitTestInfo.ClassName == "UIItem")
							{
								hitTestInfo.index = QUIAutomation.GetIndexFromUIItem(elementFromPoint);
								QHitTestInfo hitTestInfo4 = hitTestInfo;
								automationElementInformation = elementFromPoint.Current;
								hitTestInfo4.UIItemBounds = QUIAutomation.RectToRectangle(automationElementInformation.BoundingRectangle);
								QUIAutomation.SetTipPoint(elementFromPoint, hitTestInfo);
								hitTestInfo.fSuccess = true;
							}
							else
							{
								AutomationElement parent = TreeWalker.ContentViewWalker.GetParent(elementFromPoint);
								if (parent != null)
								{
									automationElementInformation = parent.Current;
									if (automationElementInformation.ClassName == "UIItem")
									{
										hitTestInfo.index = QUIAutomation.GetIndexFromUIItem(parent);
										QHitTestInfo hitTestInfo5 = hitTestInfo;
										automationElementInformation = parent.Current;
										hitTestInfo5.UIItemBounds = QUIAutomation.RectToRectangle(automationElementInformation.BoundingRectangle);
										QUIAutomation.SetTipPoint(parent, hitTestInfo);
										hitTestInfo.fSuccess = true;
									}
								}
							}
						}
					}
					catch (ElementNotAvailableException)
					{
					}
					catch (Exception)
					{
					}
					finally
					{
						if (zero != IntPtr.Zero)
						{
							PInvoke.SetWindowPos(zero, W32.HWND_TOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOREDRAW | SWP.NOACTIVATE | SWP.NOSENDCHANGING | SWP.ASYNCWINDOWPOS);
						}
					}
				})).AsyncWaitHandle.WaitOne(1000);
			}
			return hitTestInfo.fSuccess;
		}

		public static bool GetSelectedItemBounds(QHitTestInfo hitTestInfo)
		{
			if (hitTestInfo.fSysListView32)
			{
				QUIAutomation.GetFirstSelectedItemSysListView32(hitTestInfo);
			}
			else if (QUIAutomation.Alive)
			{
				QUIAutomation.c.BeginInvoke(new Action(delegate()
				{
					try
					{
						if (hitTestInfo.hwnd != IntPtr.Zero)
						{
							AutomationElement automationElement = AutomationElement.FromHandle(hitTestInfo.hwnd);
							object obj;
							if (automationElement != null && automationElement.TryGetCurrentPattern(SelectionPattern.Pattern, out obj))
							{
								SelectionPattern.SelectionPatternInformation selectionPatternInformation = ((SelectionPattern)obj).Current;
								AutomationElement[] selection = selectionPatternInformation.GetSelection();
								if (selection.Length != 0)
								{
									AutomationElement automationElement2 = selection[0];
									if (hitTestInfo.fRetrieveIndex)
									{
										hitTestInfo.index = QUIAutomation.GetIndexFromUIItem(automationElement2);
									}
									QHitTestInfo hitTestInfo2 = hitTestInfo;
									AutomationElement.AutomationElementInformation automationElementInformation = automationElement2.Current;
									hitTestInfo2.UIItemBounds = QUIAutomation.RectToRectangle(automationElementInformation.BoundingRectangle);
									QUIAutomation.SetTipPoint(automationElement2, hitTestInfo);
									hitTestInfo.fSuccess = true;
								}
							}
						}
					}
					catch (ElementNotAvailableException)
					{
					}
					catch (Exception)
					{
					}
				})).AsyncWaitHandle.WaitOne(1000);
			}
			return hitTestInfo.fSuccess;
		}

		public static int GetFolderBandModuleInnerHeight(IntPtr hwndShellTab)
		{
			QHitTestInfo hitTestInfo = new QHitTestInfo();
			if (QUIAutomation.Alive)
			{
				QUIAutomation.c.BeginInvoke(new Action(delegate()
				{
					try
					{
						AutomationElement automationElement = AutomationElement.FromHandle(hwndShellTab);
						if (automationElement != null)
						{
							AutomationElement automationElement2 = automationElement.FindFirst(TreeScope.Children, new PropertyCondition(AutomationElement.ClassNameProperty, "DUIViewWndClassName"));
							if (automationElement2 != null)
							{
								AutomationElement automationElement3 = automationElement2.FindFirst(TreeScope.Children, new PropertyCondition(AutomationElement.ClassNameProperty, "FolderBandModuleInner"));
								if (automationElement3 != null)
								{
									QHitTestInfo hitTestInfo = hitTestInfo;
									AutomationElement.AutomationElementInformation automationElementInformation = automationElement3.Current;
									hitTestInfo.UIItemBounds = QUIAutomation.RectToRectangle(automationElementInformation.BoundingRectangle);
								}
							}
						}
					}
					catch
					{
					}
				})).AsyncWaitHandle.WaitOne(1000);
			}
			return hitTestInfo.UIItemBounds.Height;
		}

		public static int HitTestOnBreadcrumbsBar(IntPtr hwndBreadcrumbParent, System.Drawing.Point pnt)
		{
			if (hwndBreadcrumbParent != IntPtr.Zero)
			{
				int DROPDOWNBUTTON_WIDTH = Graphic.ScaleBy(DpiManager.GetScalingForWindow(hwndBreadcrumbParent), 17);
				if (QUIAutomation.Alive)
				{
					int retVal = -1;
					bool fDropDownButton = false;
					QUIAutomation.c.BeginInvoke(new Action(delegate()
					{
						try
						{
							AutomationElement automationElement = AutomationElement.FromHandle(hwndBreadcrumbParent);
							if (automationElement != null)
							{
								int num = -1;
								int num2 = 0;
								AutomationElement automationElement2 = TreeWalker.ContentViewWalker.GetLastChild(automationElement);
								if (automationElement2 != null)
								{
									for (;;)
									{
										if (automationElement2 != null)
										{
											AutomationElement.AutomationElementInformation automationElementInformation = automationElement2.Current;
											Rect boundingRectangle = automationElementInformation.BoundingRectangle;
											if (boundingRectangle.Contains(new System.Windows.Point((double)pnt.X, (double)pnt.Y)))
											{
												automationElementInformation = automationElement2.Current;
												if (automationElementInformation.ControlType == ControlType.SplitButton)
												{
													if (QEnvironment.RightToLeft)
													{
														if (boundingRectangle.X + (double)DROPDOWNBUTTON_WIDTH > (double)pnt.X)
														{
															break;
														}
													}
													else if (boundingRectangle.Right - (double)DROPDOWNBUTTON_WIDTH < (double)pnt.X)
													{
														goto Block_8;
													}
												}
												num = num2;
											}
											num2++;
										}
										if (!((automationElement2 = TreeWalker.ContentViewWalker.GetPreviousSibling(automationElement2)) != null))
										{
											goto IL_FE;
										}
									}
									fDropDownButton = true;
									goto IL_FE;
									Block_8:
									fDropDownButton = true;
								}
								IL_FE:
								if (fDropDownButton)
								{
									retVal = -3;
								}
								else if (num == num2 - 1 && num2 > 0)
								{
									retVal = -2;
								}
								else
								{
									retVal = num;
								}
							}
						}
						catch
						{
						}
					})).AsyncWaitHandle.WaitOne(1000);
					return retVal;
				}
			}
			return -1;
		}

		public static void SetSearchBoxText(IntPtr hwndSearchBox, string text)
		{
			if (QUIAutomation.Alive)
			{
				QUIAutomation.c.BeginInvoke(new Action(delegate()
				{
					try
					{
						AutomationElement automationElement = AutomationElement.FromHandle(hwndSearchBox);
						if (automationElement != null)
						{
							AutomationElement firstChild = TreeWalker.ControlViewWalker.GetFirstChild(automationElement);
							if (firstChild != null)
							{
								AutomationElement firstChild2 = TreeWalker.ControlViewWalker.GetFirstChild(firstChild);
								object obj;
								if (firstChild2 != null && firstChild2.TryGetCurrentPattern(ValuePattern.Pattern, out obj))
								{
									((ValuePattern)obj).SetValue(text);
								}
							}
						}
					}
					catch
					{
					}
				})).AsyncWaitHandle.WaitOne(1000);
			}
		}

		public static string GetSearchBoxText(IntPtr hwndSearchBox)
		{
			string str = string.Empty;
			if (QUIAutomation.Alive)
			{
				QUIAutomation.c.BeginInvoke(new Action(delegate()
				{
					try
					{
						AutomationElement automationElement = AutomationElement.FromHandle(hwndSearchBox);
						if (automationElement != null)
						{
							AutomationElement firstChild = TreeWalker.ControlViewWalker.GetFirstChild(automationElement);
							if (firstChild != null)
							{
								AutomationElement firstChild2 = TreeWalker.ControlViewWalker.GetFirstChild(firstChild);
								object obj;
								if (firstChild2 != null && firstChild2.TryGetCurrentPattern(ValuePattern.Pattern, out obj))
								{
									ValuePattern.ValuePatternInformation valuePatternInformation = ((ValuePattern)obj).Current;
									str = valuePatternInformation.Value;
								}
							}
						}
					}
					catch
					{
					}
				})).AsyncWaitHandle.WaitOne(1000);
			}
			return str;
		}

		public static QFolderViewMode GetExactViewMode(IntPtr hwndListView)
		{
			QFolderViewMode fvm = QFolderViewMode.Icon;
			if (QUIAutomation.Alive)
			{
				QUIAutomation.c.BeginInvoke(new Action(delegate()
				{
					try
					{
						AutomationElement automationElement = AutomationElement.FromHandle(hwndListView);
						object obj;
						if (automationElement != null && automationElement.TryGetCurrentPattern(MultipleViewPattern.Pattern, out obj))
						{
							MultipleViewPattern.MultipleViewPatternInformation multipleViewPatternInformation = ((MultipleViewPattern)obj).Current;
							fvm = (QFolderViewMode)multipleViewPatternInformation.CurrentView;
						}
					}
					catch
					{
					}
				})).AsyncWaitHandle.WaitOne(1000);
			}
			return fvm;
		}

		public static int HitTestOnControlPanel(IntPtr hwnd, System.Drawing.Point pnt)
		{
			int retval = 0;
			if (hwnd != IntPtr.Zero && QUIAutomation.Alive)
			{
				QUIAutomation.c.BeginInvoke(new Action(delegate()
				{
					IntPtr zero = IntPtr.Zero;
					try
					{
						AutomationElement elementFromPoint = QUIAutomation.GetElementFromPoint(pnt, out zero);
						if (elementFromPoint != null)
						{
							AutomationElement.AutomationElementInformation automationElementInformation = elementFromPoint.Current;
							string className = automationElementInformation.ClassName;
							int retval;
							if (className == "DUIViewWndClassName" || className == "XElement")
							{
								automationElementInformation = elementFromPoint.Current;
								if (automationElementInformation.ControlType == ControlType.Pane)
								{
									retval = 1;
									goto IL_60;
								}
							}
							retval = 0;
							IL_60:
							retval = retval;
						}
					}
					catch
					{
					}
					finally
					{
						if (zero != IntPtr.Zero)
						{
							PInvoke.SetWindowPos(zero, W32.HWND_TOPMOST, 0, 0, 0, 0, SWP.NOSIZE | SWP.NOMOVE | SWP.NOREDRAW | SWP.NOACTIVATE | SWP.NOSENDCHANGING | SWP.ASYNCWINDOWPOS);
						}
					}
				})).AsyncWaitHandle.WaitOne(1000);
			}
			return retval;
		}

		public static void PressToolbarButton(IntPtr hwnd, string automationID)
		{
			if (hwnd != IntPtr.Zero && QUIAutomation.Alive)
			{
				QUIAutomation.c.BeginInvoke(new Action(delegate()
				{
					AutomationElement automationElement = AutomationElement.FromHandle(hwnd);
					if (automationElement != null)
					{
						AutomationElement automationElement2 = automationElement.FindFirst(TreeScope.Children, new PropertyCondition(AutomationElement.AutomationIdProperty, automationID));
						if (automationElement2 != null)
						{
							AutomationElement.AutomationElementInformation automationElementInformation = automationElement2.Current;
							object obj;
							if (automationElementInformation.IsEnabled && automationElement2.TryGetCurrentPattern(InvokePattern.Pattern, out obj))
							{
								((InvokePattern)obj).Invoke();
							}
						}
					}
				})).AsyncWaitHandle.WaitOne(1000);
			}
		}

		static AutomationElement GetLastElementInPreviousGroup(AutomationElement aeListView, AutomationElement aeParent, bool fGrouped)
		{
			if (!fGrouped)
			{
				return TreeWalker.ContentViewWalker.GetLastChild(aeListView);
			}
			AutomationElement automationElement = TreeWalker.ContentViewWalker.GetPreviousSibling(aeParent);
			if (automationElement == null)
			{
				automationElement = TreeWalker.ContentViewWalker.GetLastChild(aeListView);
			}
			if (automationElement != null)
			{
				return TreeWalker.ContentViewWalker.GetLastChild(automationElement);
			}
			return null;
		}

		static AutomationElement GetFirstElementInNextGroup(AutomationElement aeListView, AutomationElement aeParent, bool fGrouped)
		{
			if (!fGrouped)
			{
				return TreeWalker.ContentViewWalker.GetFirstChild(aeListView);
			}
			AutomationElement automationElement = TreeWalker.ContentViewWalker.GetNextSibling(aeParent);
			if (automationElement == null)
			{
				automationElement = TreeWalker.ContentViewWalker.GetFirstChild(aeListView);
			}
			if (automationElement != null)
			{
				return TreeWalker.ContentViewWalker.GetFirstChild(automationElement);
			}
			return null;
		}

		static AutomationElement GetFirstSelectedElement(AutomationElement aeListView, out AutomationElement aeParent)
		{
			try
			{
				object obj;
				if (aeListView != null && aeListView.TryGetCurrentPattern(SelectionPattern.Pattern, out obj))
				{
					SelectionPattern.SelectionPatternInformation selectionPatternInformation = ((SelectionPattern)obj).Current;
					AutomationElement[] selection = selectionPatternInformation.GetSelection();
					if (selection.Length != 0)
					{
						aeParent = TreeWalker.ContentViewWalker.GetParent(selection[0]);
						return selection[0];
					}
				}
			}
			catch (ElementNotAvailableException)
			{
			}
			catch (Exception)
			{
			}
			aeParent = null;
			return null;
		}

		static AutomationElement GetGridItemInColumn(GridPattern gridPattern, int column, bool fUp)
		{
			GridPattern.GridPatternInformation gridPatternInformation = gridPattern.Current;
			if (gridPatternInformation.ColumnCount > column)
			{
				if (fUp)
				{
					for (int i = gridPatternInformation.RowCount - 1; i > -1; i--)
					{
						AutomationElement item = gridPattern.GetItem(i, column);
						if (!QUIAutomation.IsEmptryCell(item))
						{
							return item;
						}
					}
				}
				else
				{
					for (int j = 0; j < gridPatternInformation.RowCount; j++)
					{
						AutomationElement item2 = gridPattern.GetItem(j, column);
						if (!QUIAutomation.IsEmptryCell(item2))
						{
							return item2;
						}
					}
				}
			}
			return null;
		}

		static bool IsEmptryCell(AutomationElement cell)
		{
			AutomationElement.AutomationElementInformation automationElementInformation = cell.Current;
			return string.IsNullOrEmpty(automationElementInformation.Name);
		}

		static int GetIndexFromUIItem(AutomationElement ae)
		{
			Regex regexForItemIndex = QUIAutomation.RegexForItemIndex;
			AutomationElement.AutomationElementInformation automationElementInformation = ae.Current;
			Match match = regexForItemIndex.Match(automationElementInformation.ItemStatus);
			if (match.Success)
			{
				GroupCollection groups = match.Groups;
				int num;
				int val;
				if (groups.Count == 3 && int.TryParse(groups["Index"].Value, out num) && int.TryParse(groups["Total"].Value, out val))
				{
					num = Math.Min(num, val);
					return num - 1;
				}
			}
			return -1;
		}

		static Regex RegexForItemIndex
		{
			get
			{
				if (QUIAutomation.reItemStatus == null)
				{
					string text = StringResources.LoadIndirectString("@explorerframe.dll,-41237", null, false);
					if (text != null)
					{
						QUIAutomation.reItemStatus = new Regex(Regex.Escape(text).Replace("%1!d!", "(?<Index>\\d+)").Replace("%2!d!", "(?<Total>\\d+)"));
					}
					else
					{
						QUIAutomation.reItemStatus = new Regex("(?<Index>\\d+)[^0-9]+(?<Total>\\d+)");
					}
				}
				return QUIAutomation.reItemStatus;
			}
		}

		static void SetTipPoint(AutomationElement ae, QHitTestInfo hitTestInfo)
		{
			Rect r = default(Rect);
			int tipSize;
			if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_DETAILS)
			{
				AutomationElement automationElement = ae.FindFirst(TreeScope.Children, QUIAutomation.pcItemNameDisplay);
				if (automationElement != null)
				{
					AutomationElement.AutomationElementInformation automationElementInformation = automationElement.Current;
					r = automationElementInformation.BoundingRectangle;
					hitTestInfo.UIItemBounds = (hitTestInfo.LabelBounds = QUIAutomation.RectToRectangle(r));
					if (hitTestInfo.fRetrieveDisplayText)
					{
						automationElementInformation = ae.Current;
						hitTestInfo.DisplayText = automationElementInformation.Name;
					}
				}
				else
				{
					AutomationElement.AutomationElementInformation automationElementInformation = ae.Current;
					r = automationElementInformation.BoundingRectangle;
				}
				tipSize = SubDirTip.GetTipSize(QUIAutomation.RectToRectangle(r).Location);
				int num = (int)(r.Height - (double)tipSize) / 2;
				if (QEnvironment.RightToLeft)
				{
					hitTestInfo.pnt = new System.Drawing.Point((int)r.Left + 1, (int)r.Y + num + 1);
					hitTestInfo.pntForThumbnail = new System.Drawing.Point((int)r.Left, (int)r.Bottom + 1);
				}
				else
				{
					hitTestInfo.pnt = new System.Drawing.Point((int)r.Right - (tipSize + 1), (int)r.Y + num + 1);
					hitTestInfo.pntForThumbnail = new System.Drawing.Point((int)r.Right, (int)r.Bottom + 1);
				}
				hitTestInfo.iconSize = 16;
				return;
			}
			AutomationElement automationElement2 = ae.FindFirst(TreeScope.Children, QUIAutomation.pcUIImage);
			if (automationElement2 != null)
			{
				AutomationElement.AutomationElementInformation automationElementInformation = automationElement2.Current;
				r = automationElementInformation.BoundingRectangle;
				hitTestInfo.iconSize = (int)r.Width;
			}
			else
			{
				AutomationElement.AutomationElementInformation automationElementInformation = ae.Current;
				r = automationElementInformation.BoundingRectangle;
				hitTestInfo.iconSize = 32;
			}
			tipSize = SubDirTip.GetTipSize(QUIAutomation.RectToRectangle(r).Location);
			if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_LIST || hitTestInfo.fvm == FOLDERVIEWMODE.FVM_SMALLICON)
			{
				int num2 = (int)(r.Width - (double)tipSize) / 2;
				int num = (int)(r.Height - (double)tipSize) / 2;
				if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_SMALLICON)
				{
					num--;
				}
				hitTestInfo.pnt = new System.Drawing.Point((int)r.X + num2, (int)r.Y + num);
				AutomationElement.AutomationElementInformation automationElementInformation;
				if (QEnvironment.RightToLeft)
				{
					automationElementInformation = ae.Current;
					hitTestInfo.pntForThumbnail = new System.Drawing.Point((int)automationElementInformation.BoundingRectangle.Left - 8, (int)r.Y + num + 16);
					return;
				}
				automationElementInformation = ae.Current;
				hitTestInfo.pntForThumbnail = new System.Drawing.Point((int)automationElementInformation.BoundingRectangle.Right + 8, (int)r.Y + num + 16);
				return;
			}
			else
			{
				if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_CONTENT)
				{
					r.Height -= 16.0;
				}
				if (QEnvironment.RightToLeft)
				{
					hitTestInfo.pnt = new System.Drawing.Point((int)r.Left + 1, (int)r.Bottom - (tipSize + 1));
					if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_TILE)
					{
						AutomationElement.AutomationElementInformation automationElementInformation = ae.Current;
						hitTestInfo.pntForThumbnail = new System.Drawing.Point((int)automationElementInformation.BoundingRectangle.Left - 8, (int)r.Bottom);
						return;
					}
					if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_CONTENT)
					{
						hitTestInfo.pntForThumbnail = new System.Drawing.Point(hitTestInfo.UIItemBounds.Left - 8, (int)r.Bottom);
						return;
					}
					hitTestInfo.pntForThumbnail = new System.Drawing.Point((int)r.Left - 8, (int)r.Bottom);
					return;
				}
				else
				{
					hitTestInfo.pnt = new System.Drawing.Point((int)r.Right - (tipSize + 1), (int)r.Bottom - (tipSize + 1));
					if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_TILE)
					{
						AutomationElement.AutomationElementInformation automationElementInformation = ae.Current;
						hitTestInfo.pntForThumbnail = new System.Drawing.Point((int)automationElementInformation.BoundingRectangle.Right + 8, (int)r.Bottom);
						return;
					}
					if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_CONTENT)
					{
						hitTestInfo.pntForThumbnail = new System.Drawing.Point(hitTestInfo.UIItemBounds.Right + 8, (int)r.Bottom);
						return;
					}
					hitTestInfo.pntForThumbnail = new System.Drawing.Point((int)r.Right + 8, (int)r.Bottom);
					return;
				}
			}
		}

		static Rectangle RectToRectangle(Rect r)
		{
			return new Rectangle((int)r.X, (int)r.Y, (int)r.Width, (int)r.Height);
		}

		static void HitTestSysListView32(QHitTestInfo hitTestInfo)
		{
			hitTestInfo.index = new CompatibleView(hitTestInfo.hwnd).HitTest(hitTestInfo.pnt);
			hitTestInfo.fSuccess = true;
			QUIAutomation.SetTipPointForSysListView32(hitTestInfo);
		}

		static void GetFirstSelectedItemSysListView32(QHitTestInfo hitTestInfo)
		{
			int num = -1;
			hitTestInfo.index = -1;
			while ((num = (int)PInvoke.SendMessage(hitTestInfo.hwnd, 4108, num, 64)) != -1)
			{
				if (2 == (int)PInvoke.SendMessage(hitTestInfo.hwnd, 4140, num, 2))
				{
					hitTestInfo.index = num;
					break;
				}
			}
			hitTestInfo.fSuccess = true;
			QUIAutomation.SetTipPointForSysListView32(hitTestInfo);
		}

		unsafe static void SetTipPointForSysListView32(QHitTestInfo hitTestInfo)
		{
			if (hitTestInfo.index != -1)
			{
				CompatibleView compatibleView = new CompatibleView(hitTestInfo.hwnd);
				if ((hitTestInfo.fvm == FOLDERVIEWMODE.FVM_DETAILS || hitTestInfo.fvm == FOLDERVIEWMODE.FVM_LIST) && hitTestInfo.fRetrieveDisplayText)
				{
					IntPtr intPtr = Marshal.AllocCoTaskMem(520);
					LVITEM* ptr = stackalloc LVITEM[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(LVITEM))];
					ptr->iItem = hitTestInfo.index;
					ptr->pszText = intPtr;
					ptr->cchTextMax = 260;
					ptr->mask = 1U;
					PInvoke.SendMessage(hitTestInfo.hwnd, 4171, null, (void*)ptr);
					hitTestInfo.DisplayText = Marshal.PtrToStringUni(ptr->pszText);
					Marshal.FreeCoTaskMem(intPtr);
				}
				int tipSize;
				if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_DETAILS)
				{
					Rectangle rectangle = hitTestInfo.UIItemBounds = (hitTestInfo.LabelBounds = compatibleView.GetItemBounds(hitTestInfo.index, 0, ListViewItemPortion.Label, false));
					tipSize = SubDirTip.GetTipSize(rectangle.Location);
					int num = (rectangle.Height - tipSize) / 2;
					if (compatibleView.HitTestSubItem(hitTestInfo.pnt) == 0)
					{
						hitTestInfo.AutomationId = "System.ItemNameDisplay";
					}
					if (QEnvironment.RightToLeft)
					{
						hitTestInfo.pnt = new System.Drawing.Point(rectangle.Left + 1, rectangle.Y + num + 1);
						hitTestInfo.pntForThumbnail = new System.Drawing.Point(rectangle.Left, rectangle.Bottom + 1);
					}
					else
					{
						hitTestInfo.pnt = new System.Drawing.Point(rectangle.Right - (tipSize + 1), rectangle.Y + num + 1);
						hitTestInfo.pntForThumbnail = new System.Drawing.Point(rectangle.Right, rectangle.Bottom + 1);
					}
					hitTestInfo.iconSize = 16;
					return;
				}
				Rectangle itemBounds = compatibleView.GetItemBounds(hitTestInfo.index, 0, ListViewItemPortion.Bounds, false);
				Rectangle itemBounds2 = compatibleView.GetItemBounds(hitTestInfo.index, 0, ListViewItemPortion.Icon, false);
				hitTestInfo.UIItemBounds = itemBounds;
				hitTestInfo.iconSize = itemBounds2.Width;
				tipSize = SubDirTip.GetTipSize(itemBounds.Location);
				if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_LIST)
				{
					hitTestInfo.LabelBounds = compatibleView.GetItemBounds(hitTestInfo.index, 0, ListViewItemPortion.Label, false);
				}
				if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_LIST || hitTestInfo.fvm == FOLDERVIEWMODE.FVM_SMALLICON)
				{
					int num2 = (itemBounds2.Width - tipSize) / 2;
					int num = (itemBounds2.Height - tipSize) / 2;
					if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_SMALLICON)
					{
						num--;
					}
					hitTestInfo.pnt = new System.Drawing.Point(itemBounds2.X + num2, itemBounds2.Y + num);
					if (QEnvironment.RightToLeft)
					{
						hitTestInfo.pntForThumbnail = new System.Drawing.Point(itemBounds.Left - 8, itemBounds2.Y + num + 16);
						return;
					}
					hitTestInfo.pntForThumbnail = new System.Drawing.Point(itemBounds.Right + 8, itemBounds2.Y + num + 16);
					return;
				}
				else if (QEnvironment.RightToLeft)
				{
					hitTestInfo.pnt = new System.Drawing.Point(itemBounds2.Left + 1, itemBounds2.Bottom - (tipSize + 1));
					if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_TILE)
					{
						hitTestInfo.pntForThumbnail = new System.Drawing.Point(itemBounds.Left - 8, itemBounds2.Bottom);
						return;
					}
					hitTestInfo.pntForThumbnail = new System.Drawing.Point(itemBounds2.Left - 8, itemBounds2.Bottom);
					return;
				}
				else
				{
					hitTestInfo.pnt = new System.Drawing.Point(itemBounds2.Right - (tipSize + 1), itemBounds2.Bottom - (tipSize + 1));
					if (hitTestInfo.fvm == FOLDERVIEWMODE.FVM_TILE)
					{
						hitTestInfo.pntForThumbnail = new System.Drawing.Point(itemBounds.Right + 8, itemBounds2.Bottom);
						return;
					}
					hitTestInfo.pntForThumbnail = new System.Drawing.Point(itemBounds2.Right + 8, itemBounds2.Bottom);
				}
			}
		}

		static AutomationElement GetElementFromPoint(System.Drawing.Point pnt, out IntPtr hwndTop)
		{
			hwndTop = IntPtr.Zero;
			return AutomationElement.FromPoint(new System.Windows.Point((double)pnt.X, (double)pnt.Y));
		}

		static SyncControl c;

		static Regex reItemStatus;

		const int UITHREAD_TIMEOUT = 1000;

		static PropertyCondition pcItemNameDisplay = new PropertyCondition(AutomationElement.AutomationIdProperty, "System.ItemNameDisplay");

		static PropertyCondition pcUIImage = new PropertyCondition(AutomationElement.ClassNameProperty, "UIImage");
	}
}
