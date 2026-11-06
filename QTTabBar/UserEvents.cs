using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class UserEvents
	{
		public static void Initialize()
		{
			try
			{
				UserEvents.EventValues = new int[UserEvents.EventNames.Length];
				UserEvents.InteractiveEventValues = new int[UserEvents.InteractiveEventNames.Length][];
				try
				{
					using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Events", false, false))
					{
						if (registryKey != null)
						{
							for (int i = 0; i < UserEvents.EventNames.Length; i++)
							{
								UserEvents.EventValues[i] = RegistryUtil.GetValueSafe<int>(registryKey, UserEvents.EventNames[i], 0);
							}
							using (RegistryKey registryKey2 = registryKey.OpenSubKey("Interactive", false))
							{
								if (registryKey2 != null)
								{
									for (int j = 0; j < UserEvents.InteractiveEventNames.Length; j++)
									{
										int[] array = RegistryUtil.ByteToInt32(RegistryUtil.GetValueSafe<byte[]>(registryKey2, UserEvents.InteractiveEventNames[j], null));
										if (array == null || array.Length != 8)
										{
											UserEvents.InteractiveEventValues[j] = UserEvents.makeDefaultValue(j);
										}
										else
										{
											UserEvents.InteractiveEventValues[j] = array;
										}
									}
									UserEvents.IncludeSelectionMiddleClick = RegistryUtil.ByteToBoolean(RegistryUtil.GetValueSafe<byte[]>(registryKey2, "IncludeSelectionMiddleClick", new byte[8]), 8);
								}
								else
								{
									for (int k = 0; k < UserEvents.InteractiveEventValues.Length; k++)
									{
										UserEvents.InteractiveEventValues[k] = UserEvents.makeFromOldValue(k);
									}
								}
							}
							return;
						}
					}
				}
				catch (Exception)
				{
				}
				for (int l = 0; l < UserEvents.InteractiveEventValues.Length; l++)
				{
					if (Config.Installed)
					{
						UserEvents.InteractiveEventValues[l] = UserEvents.makeFromOldValue(l);
					}
					else
					{
						UserEvents.InteractiveEventValues[l] = UserEvents.makeDefaultValue(l);
					}
				}
			}
			catch (Exception ex)
			{
				DebugUtil.AppendToCriticalExceptionLog(ex, "UserEvents.Initialize");
			}
		}

		static void Save()
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Events", true, true))
			{
				registryKey.DeleteAllValues();
				registryKey.DeleteAllSubKeyTrees();
				for (int i = 0; i < UserEvents.EventNames.Length; i++)
				{
					registryKey.SetValue(UserEvents.EventNames[i], UserEvents.EventValues[i]);
				}
				using (RegistryKey registryKey2 = registryKey.CreateSubKey("Interactive"))
				{
					for (int j = 0; j < UserEvents.InteractiveEventNames.Length; j++)
					{
						registryKey2.SetValue(UserEvents.InteractiveEventNames[j], RegistryUtil.Int32ToByte(UserEvents.InteractiveEventValues[j]));
					}
					registryKey2.SetValue("IncludeSelectionMiddleClick", RegistryUtil.BooleanToByte(UserEvents.IncludeSelectionMiddleClick));
				}
			}
		}

		public static void RefreshValues(int[][] newValues, int[] newDefValues, bool[] includeSelMiddleClick)
		{
			if (newValues != null)
			{
				List<int[]> list = new List<int[]>();
				for (int i = 0; i < UserEvents.InteractiveEventValues.Length; i++)
				{
					if (newValues[i].Length == 8)
					{
						int[] array = new int[8];
						for (int j = 0; j < 8; j++)
						{
							array[j] = newValues[i][j];
						}
						list.Add(array);
					}
					else
					{
						list.Add(UserEvents.makeDefaultValue(i));
					}
				}
				UserEvents.InteractiveEventValues = list.ToArray();
			}
			UserEvents.EventValues = ((newDefValues.Length == UserEvents.EventValues.Length) ? ((int[])newDefValues.Clone()) : new int[UserEvents.EventValues.Length]);
			if (includeSelMiddleClick != null)
			{
				UserEvents.IncludeSelectionMiddleClick = ((includeSelMiddleClick.Length == UserEvents.IncludeSelectionMiddleClick.Length) ? ((bool[])includeSelMiddleClick.Clone()) : new bool[8]);
			}
			else
			{
				UserEvents.IncludeSelectionMiddleClick = new bool[8];
			}
			UserEvents.Save();
		}

		public static object Fire(int persistentID, ICommandInvokerWindow commandInvokerWindow, object arg, EventSource source, TargetView targetViewEnvironment = TargetView.Default)
		{
			ExplorerManager explorerManager = commandInvokerWindow as ExplorerManager;
			CommandButtonInfo commandButtonInfo = CommandButtonManager.FindByPersistentID(persistentID);
			if (commandButtonInfo != null)
			{
				string text = null;
				QTabItem tabSource = null;
				Tuple<SlotDataType, object> data = null;
				if (arg != null)
				{
					string text2 = arg as string;
					if (text2 != null)
					{
						text = text2;
						data = Tuple.Create<SlotDataType, object>(SlotDataType.String, arg);
					}
					else
					{
						QTabItem qtabItem = arg as QTabItem;
						if (qtabItem != null && explorerManager != null)
						{
							text = qtabItem.CurrentPath;
							tabSource = qtabItem;
							data = Tuple.Create<SlotDataType, object>(SlotDataType.Tab, new object[]
							{
								qtabItem.ID,
								explorerManager.Handle,
								targetViewEnvironment
							});
						}
						else
						{
							IList<ItemIDList> list = arg as IList<ItemIDList>;
							if (list != null)
							{
								IEnumerable<string> enumerable = from s in list.Select(delegate(ItemIDList idl)
								{
									string path;
									using (ShellItem shellItem2 = new ShellItem(idl, false))
									{
										path = shellItem2.Path;
									}
									return path;
								})
								where !string.IsNullOrEmpty(s)
								select s;
								text = PathString.Concatenate(enumerable, ArgumentConcatenationOptions.CRLF);
								data = Tuple.Create<SlotDataType, object>(SlotDataType.Collection, enumerable.ToArray<string>());
							}
							else
							{
								byte[] idl2 = arg as byte[];
								if (!ShellMethods.IsIDLNullOrEmpty(idl2))
								{
									using (ShellItem shellItem = new ShellItem(idl2, false))
									{
										text = shellItem.Path;
										data = Tuple.Create<SlotDataType, object>(SlotDataType.String, text);
									}
								}
							}
						}
					}
				}
				int num = new Random(Environment.TickCount + UserEvents.seed++).Next(1, int.MaxValue);
				if (explorerManager != null)
				{
					explorerManager.SetUserEventData(num, data, source, UserEvents.IndexFromModifier(Control.ModifierKeys), targetViewEnvironment);
				}
				return new CommandInvoker(commandInvokerWindow, commandButtonInfo.TargetView, targetViewEnvironment, tabSource)
				{
					UserEventDataKey = num,
					UserEventDataStr = text
				}.Perform(commandButtonInfo, false, PopupMenuCommand.InvokedInEvent, MouseButtons.Left);
			}
			return null;
		}

		public static int[][] LoadClonedInteractiveValues()
		{
			List<int[]> list = new List<int[]>();
			for (int i = 0; i < UserEvents.InteractiveEventValues.Length; i++)
			{
				int[] array = new int[8];
				for (int j = 0; j < 8; j++)
				{
					array[j] = UserEvents.InteractiveEventValues[i][j];
				}
				list.Add(array);
			}
			return list.ToArray();
		}

		public static int[][] LoadDefaultInteractiveValues()
		{
			List<int[]> list = new List<int[]>();
			for (int i = 0; i < UserEvents.InteractiveEventValues.Length; i++)
			{
				list.Add(UserEvents.makeDefaultValue(i));
			}
			return list.ToArray();
		}

		public static int[] LoadDefaultInteractiveValueForSource(InteractiveEventSource source)
		{
			return UserEvents.makeDefaultValue((int)source);
		}

		public static int IndexFromModifier(Keys modifierKeys)
		{
			return (modifierKeys.HasFlag(Keys.Control) ? 1 : 0) | (modifierKeys.HasFlag(Keys.Shift) ? 2 : 0) | (modifierKeys.HasFlag(Keys.Alt) ? 4 : 0);
		}

		public static bool IsIndexPersistentID(int index)
		{
			return index > 65536;
		}

		public static int GetInteractiveValueFrom(MouseButtons mb, int[] valueLeft, int[] valueMiddle = null, int[] valueRight = null, int[] valueDoubleClick = null, bool fDoubleClick = false, bool fIgnoreModifiers = false)
		{
			return (fDoubleClick ? valueDoubleClick : ((mb == MouseButtons.Left) ? valueLeft : ((mb == MouseButtons.Middle) ? valueMiddle : valueRight)))[fIgnoreModifiers ? 0 : UserEvents.IndexFromModifier(Control.ModifierKeys)];
		}

		public static int GetInteractiveValueFromClick(EventClick click, int[] valueLeft, int[] valueMiddle = null, int[] valueRight = null, int[] valueDoubleClick = null, int[] valueEnterKey = null)
		{
			return ((click == EventClick.Enter) ? valueEnterKey : ((click == EventClick.LeftDouble) ? valueDoubleClick : ((click == EventClick.Left) ? valueLeft : ((click == EventClick.Middle) ? valueMiddle : valueRight))))[UserEvents.IndexFromModifier(Control.ModifierKeys)];
		}

		public static int GetInteractiveValue(int[] value)
		{
			return value[UserEvents.IndexFromModifier(Control.ModifierKeys)];
		}

		static int[] makeDefaultValue(int i)
		{
			switch (i)
			{
			case 0:
				return new int[]
				{
					-1,
					2,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 1:
				return new int[]
				{
					1,
					2,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 2:
				return new int[]
				{
					0,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 3:
				return new int[]
				{
					3,
					3,
					3,
					3,
					3,
					3,
					3,
					3
				};
			case 4:
				return new int[]
				{
					5,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 5:
				return new int[]
				{
					1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 6:
				return new int[]
				{
					4,
					4,
					4,
					4,
					4,
					4,
					4,
					4
				};
			case 7:
				return new int[]
				{
					2,
					0,
					1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 8:
				return new int[]
				{
					0,
					12,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 9:
				return new int[]
				{
					2,
					0,
					1,
					-1,
					3,
					-1,
					-1,
					-1
				};
			case 10:
				return new int[]
				{
					2,
					0,
					1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 11:
				return new int[]
				{
					0,
					12,
					1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 12:
				return new int[]
				{
					0,
					12,
					1,
					-1,
					5,
					-1,
					-1,
					-1
				};
			case 13:
				return new int[]
				{
					15,
					-1,
					-1,
					-1,
					13,
					-1,
					-1,
					-1
				};
			case 14:
				return new int[]
				{
					1,
					-1,
					1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 15:
				return new int[]
				{
					1,
					-1,
					3,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 16:
				return new int[]
				{
					0,
					12,
					1,
					-1,
					2,
					-1,
					-1,
					-1
				};
			case 17:
				return new int[]
				{
					2,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 18:
				return new int[]
				{
					-1,
					0,
					1,
					-1,
					16,
					-1,
					-1,
					-1
				};
			case 19:
				return new int[]
				{
					0,
					12,
					-1,
					1,
					-1,
					-1,
					-1,
					-1
				};
			case 20:
				return new int[]
				{
					0,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 21:
				return new int[]
				{
					9,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 22:
				return new int[]
				{
					2,
					12,
					1,
					16,
					0,
					0,
					0,
					0
				};
			case 23:
				return new int[]
				{
					0,
					12,
					1,
					16,
					0,
					0,
					0,
					0
				};
			case 24:
				return new int[]
				{
					-1,
					0,
					1,
					12,
					16,
					-1,
					-1,
					-1
				};
			case 25:
				return new int[]
				{
					0,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			case 26:
				return new int[]
				{
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
			default:
				throw new ArgumentOutOfRangeException("in makeDefaultValue");
			}
		}

		static int[] makeFromOldValue(int i)
		{
			switch (i)
			{
			case 0:
			{
				int[] array = new int[]
				{
					-1,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array[1] = UserEvents.fromSection(Scts.TabClickedWithCtrlKey);
				array[2] = UserEvents.fromSection(Scts.TabClickedWithShftKey);
				array[4] = UserEvents.fromSection(Scts.TabClickedWithAltKey);
				return array;
			}
			case 1:
			{
				int[] array2 = UserEvents.makeDefaultValue(i);
				array2[0] = UserEvents.fromSection(Scts.TabDoubleClicked);
				return array2;
			}
			case 2:
			{
				int[] array3 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array3[0] = UserEvents.fromSection(Scts.TabMiddleClicked);
				array3[1] = UserEvents.fromSection(Scts.TabMiddleClickedWithCtrlKey);
				array3[2] = UserEvents.fromSection(Scts.TabMiddleClickedWithShftKey);
				array3[4] = UserEvents.fromSection(Scts.TabMiddleClickedWithAltKey);
				return array3;
			}
			case 4:
			{
				int[] array4 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array4[0] = UserEvents.fromSection2(Scts.TabBarDoubleClicked);
				array4[1] = UserEvents.fromSection2(Scts.TabBarDoubleClickedWithCtrlKey);
				array4[2] = UserEvents.fromSection2(Scts.TabBarDoubleClickedWithShftKey);
				array4[4] = UserEvents.fromSection2(Scts.TabBarDoubleClickedWithAltKey);
				return array4;
			}
			case 5:
			{
				int[] array5 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array5[0] = UserEvents.fromSection2(Scts.TabBarMiddleClicked);
				array5[1] = UserEvents.fromSection2(Scts.TabBarMiddleClickedWithCtrlKey);
				array5[2] = UserEvents.fromSection2(Scts.TabBarMiddleClickedWithShftKey);
				array5[4] = UserEvents.fromSection2(Scts.TabBarMiddleClickedWithAltKey);
				return array5;
			}
			case 7:
			{
				int[] array6 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array6[0] = UserEvents.fromSection3(Scts.TreeItemClicked);
				array6[1] = UserEvents.fromSection3(Scts.TreeItemClickedCtrl);
				array6[2] = UserEvents.fromSection3(Scts.TreeItemClickedShft);
				array6[4] = UserEvents.fromSection3(Scts.TreeItemClickedAlt);
				return array6;
			}
			case 8:
			{
				int[] array7 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array7[0] = UserEvents.fromSection3(Scts.TreeItemMiddleClicked);
				array7[1] = UserEvents.fromSection3(Scts.TreeItemMiddleClickedCtrl);
				array7[2] = UserEvents.fromSection3(Scts.TreeItemMiddleClickedShft);
				array7[4] = UserEvents.fromSection3(Scts.TreeItemMiddleClickedAlt);
				return array7;
			}
			case 9:
			{
				int[] array8 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array8[0] = UserEvents.fromSection3(Scts.TreeItemEnterKeyDown);
				array8[1] = UserEvents.fromSection3(Scts.TreeItemEnterKeyDownCtrl);
				array8[2] = UserEvents.fromSection3(Scts.TreeItemEnterKeyDownShft);
				array8[4] = UserEvents.fromSection3(Scts.TreeItemEnterKeyDownAlt);
				return array8;
			}
			case 10:
			{
				int[] array9 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array9[0] = UserEvents.fromSection3(Scts.BreadcrumbsLeftClick);
				array9[1] = UserEvents.fromSection3(Scts.BreadcrumbsLeftClickCtrl);
				array9[2] = UserEvents.fromSection3(Scts.BreadcrumbsLeftClickShft);
				array9[4] = UserEvents.fromSection3(Scts.BreadcrumbsLeftClickAlt);
				return array9;
			}
			case 11:
			{
				int[] array10 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array10[0] = UserEvents.fromSection3(Scts.BreadcrumbsMiddleClick);
				array10[1] = UserEvents.fromSection3(Scts.BreadcrumbsMiddleClickCtrl);
				array10[2] = UserEvents.fromSection3(Scts.BreadcrumbsMiddleClickShft);
				array10[4] = UserEvents.fromSection3(Scts.BreadcrumbsMiddleClickAlt);
				return array10;
			}
			case 12:
			{
				int[] array11 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array11[0] = UserEvents.fromSection4(Scts.VersatileBarItemClick);
				array11[1] = UserEvents.fromSection4(Scts.VersatileBarItemClickCtrl);
				array11[2] = UserEvents.fromSection4(Scts.VersatileBarItemClickShft);
				array11[4] = UserEvents.fromSection4(Scts.VersatileBarItemClickAlt);
				return array11;
			}
			case 13:
			{
				int[] array12 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array12[0] = UserEvents.fromSection4(Scts.VersatileBarItemMiddleClick);
				array12[1] = UserEvents.fromSection4(Scts.VersatileBarItemMiddleClickCtrl);
				array12[2] = UserEvents.fromSection4(Scts.VersatileBarItemMiddleClickShft);
				array12[4] = UserEvents.fromSection4(Scts.VersatileBarItemMiddleClickAlt);
				return array12;
			}
			case 14:
			{
				int[] array13 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array13[0] = UserEvents.fromSection(Scts.WindowCloseButtonClicked);
				array13[1] = UserEvents.fromSection(Scts.WindowCloseButtonClickedCtrl);
				array13[2] = UserEvents.fromSection(Scts.WindowCloseButtonClickedShft);
				array13[4] = UserEvents.fromSection(Scts.WindowCloseButtonClickedAlt);
				return array13;
			}
			case 15:
			{
				int[] array14 = new int[]
				{
					0,
					0,
					0,
					-1,
					0,
					-1,
					-1,
					-1
				};
				array14[0] = UserEvents.fromSection(Scts.JumpListCloseExecuted);
				array14[1] = UserEvents.fromSection(Scts.JumpListCloseExecutedCtrl);
				array14[2] = UserEvents.fromSection(Scts.JumpListCloseExecutedShft);
				array14[4] = UserEvents.fromSection(Scts.JumpListCloseExecutedAlt);
				return array14;
			}
			case 19:
			{
				int[] array15 = new int[]
				{
					0,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
				array15[0] = UserEvents.fromSection5(Scts.ViewIconMiddleClicked);
				return array15;
			}
			case 20:
			{
				int[] array16 = new int[]
				{
					0,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
				array16[0] = UserEvents.fromSection(Scts.ViewBackgroundDoubleClicked);
				return array16;
			}
			case 21:
			{
				int[] array17 = new int[]
				{
					0,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1,
					-1
				};
				array17[0] = UserEvents.fromSection(Scts.ViewBackgroundMiddleClicked);
				return array17;
			}
			}
			return UserEvents.makeDefaultValue(i);
		}

		static int fromSection(BitVectorArray.Section section)
		{
			int num = Config.Get(section);
			if (num == (int)section.Mask)
			{
				return -1;
			}
			return num;
		}

		static int fromSection2(BitVectorArray.Section section)
		{
			int num = UserEvents.fromSection(section);
			if (num == 9 || num == 10)
			{
				return -1;
			}
			if (num == 11)
			{
				return 9;
			}
			return num;
		}

		static int fromSection3(BitVectorArray.Section section)
		{
			int num = Config.Get(section);
			if (num == (int)section.Mask)
			{
				return -1;
			}
			switch (num)
			{
			case 0:
				return 2;
			case 1:
				return 0;
			case 2:
				return 12;
			case 3:
				return 14;
			case 4:
				return 15;
			default:
				return -1;
			}
		}

		static int fromSection4(BitVectorArray.Section section)
		{
			switch (Config.Get(section))
			{
			case 0:
				return 2;
			case 1:
				return 0;
			case 2:
				return 12;
			case 3:
				return 13;
			case 4:
				return 14;
			case 5:
				return 1;
			case 6:
				return 15;
			default:
				return -1;
			}
		}

		static int fromSection5(BitVectorArray.Section section)
		{
			switch (Config.Get(section))
			{
			case 0:
				return 0;
			case 1:
				return 12;
			case 2:
				return 13;
			case 3:
				return 14;
			case 4:
				return 16;
			default:
				return -1;
			}
		}

		public static UserEventOption OptionFromConfig(int config)
		{
			switch (config)
			{
			case 0:
			case 3:
			case 6:
			case 9:
				return UserEventOption.NewTab;
			case 1:
			case 4:
			case 7:
			case 10:
				return UserEventOption.Background;
			case 2:
			case 5:
			case 8:
			case 11:
				return UserEventOption.InPlace;
			case 12:
				return UserEventOption.NewWindow;
			default:
				throw new ArgumentException();
			}
		}

		public static EventSource MakeTabClickEventSource(MouseButtons mb, bool fDoubleClick)
		{
			if (fDoubleClick)
			{
				return EventSource.TabDoubleClick;
			}
			if (mb == MouseButtons.Right)
			{
				return EventSource.TabRightClick;
			}
			if (mb == MouseButtons.Middle)
			{
				return EventSource.TabMiddleClick;
			}
			return EventSource.TabClick;
		}

		public static EventSource MakeTabBarClickEventSource(MouseButtons mb)
		{
			if (mb == MouseButtons.Right)
			{
				return EventSource.TabBarRightClick;
			}
			if (mb == MouseButtons.Middle)
			{
				return EventSource.TabBarMiddleClick;
			}
			return EventSource.TabBarDoubleClick;
		}

		public static bool IncludeSelectionForViewItemClick(EventClick click)
		{
			return click != EventClick.Middle || UserEvents.IncludeSelectionMiddleClick[UserEvents.IndexFromModifier(Control.ModifierKeys)];
		}

		public static EventSource MakeViewIconEventSource(EventClick click)
		{
			switch (click)
			{
			case EventClick.LeftDouble:
				return EventSource.ViewIconDoubleClick;
			case EventClick.Middle:
				return EventSource.ViewIconMiddleClick;
			case EventClick.Enter:
				return EventSource.ViewEnterKey;
			}
			throw new Exception();
		}

		public static EventSource MakeViewFileIconEventSource(EventClick click)
		{
			if (click == EventClick.Middle)
			{
				return EventSource.ViewFileIconMiddleClick;
			}
			throw new NotImplementedException();
		}

		public static int[] TabClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[0];
			}
		}

		public static int[] TabDoubleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[1];
			}
		}

		public static int[] TabMiddleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[2];
			}
		}

		public static int[] TabRightClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[3];
			}
		}

		public static int[] TabBarDoubleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[4];
			}
		}

		public static int[] TabBarMiddleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[5];
			}
		}

		public static int[] TabBarRightClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[6];
			}
		}

		public static int[] NavPaneClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[7];
			}
		}

		public static int[] NavPaneMiddleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[8];
			}
		}

		public static int[] NavPaneEnter
		{
			get
			{
				return UserEvents.InteractiveEventValues[9];
			}
		}

		public static int[] BreadcrumbsClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[10];
			}
		}

		public static int[] BreadcrumbsMiddleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[11];
			}
		}

		public static int[] CommandButtonClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[12];
			}
		}

		public static int[] CommandButtonMiddleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[13];
			}
		}

		public static int[] WindowCloseButton
		{
			get
			{
				return UserEvents.InteractiveEventValues[14];
			}
		}

		public static int[] JumpListCommand
		{
			get
			{
				return UserEvents.InteractiveEventValues[15];
			}
		}

		public static int[] GroupMenuClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[16];
			}
		}

		public static int[] GroupMenuMiddleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[17];
			}
		}

		public static int[] ViewIconDoubleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[18];
			}
		}

		public static int[] ViewIconMiddleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[19];
			}
		}

		public static int[] ViewFileIconMiddleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[26];
			}
		}

		public static int[] ViewBackgroundDoubleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[20];
			}
		}

		public static int[] ViewBackgroundMiddleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[21];
			}
		}

		public static int[] SubFolderMenuClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[22];
			}
		}

		public static int[] SubFolderMenuMiddleClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[23];
			}
		}

		public static int[] ViewEnterKey
		{
			get
			{
				return UserEvents.InteractiveEventValues[24];
			}
		}

		public static int[] PlusButtonClick
		{
			get
			{
				return UserEvents.InteractiveEventValues[25];
			}
		}

		public static int NavigationComplete
		{
			get
			{
				return UserEvents.EventValues[0];
			}
		}

		public static int NavigationFailed
		{
			get
			{
				return UserEvents.EventValues[1];
			}
		}

		public static int WindowOpened
		{
			get
			{
				return UserEvents.EventValues[2];
			}
		}

		public static int WindowClosing
		{
			get
			{
				return UserEvents.EventValues[3];
			}
		}

		public static int TabChanged
		{
			get
			{
				return UserEvents.EventValues[4];
			}
		}

		public const int COUNT = 8;

		public const string TokenStr = "%eventdata_str%";

		public const string TokenKey = "%eventdata_key%";

		public const int STATICEVENT_DEFVALUE = 0;

		public static int[] EventValues;

		public static int[][] InteractiveEventValues;

		public static string[] EventNames = new string[]
		{
			"NavigationComplete",
			"NavigationFailed",
			"WindowOpened",
			"WindowClosing",
			"TabChanged"
		};

		public static string[] InteractiveEventNames = new string[]
		{
			"TabClick",
			"TabDoubleClick",
			"TabMiddleClick",
			"TabRightClick",
			"TabBarDoubleClick",
			"TabBarMiddleClick",
			"TabBarRightClick",
			"NavPaneClick",
			"NavPaneMiddleClick",
			"NavPaneEnter",
			"BreadcrumbsClick",
			"BreadcrumbsMiddleClick",
			"CommandButtonClick",
			"CommandButtonMiddleClick",
			"WindowCloseButton",
			"JumpListCommand",
			"GroupMenuClick",
			"GroupMenuMiddleClick",
			"ViewIconDoubleClick",
			"ViewIconMiddleClick",
			"ViewBackgroundDoubleClick",
			"ViewBackgroundMiddleClick",
			"SubFolderMenuClick",
			"SubFolderMenuMiddleClick",
			"ViewEnterKey",
			"PlusButtonClick",
			"ViewFileIconMiddleClick"
		};

		public static bool[] IncludeSelectionMiddleClick = new bool[8];

		static volatile int seed;
	}
}
