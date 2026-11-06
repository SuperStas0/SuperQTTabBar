using System;
using System.Collections.Generic;
using System.Threading;

namespace QTTabBarLib
{
	static class CommandDataSlot
	{
		public static Tuple<SlotDataType, object> GetSlotdata(int slot)
		{
			using (new Locker(CommandDataSlot.rwLock, false))
			{
				Tuple<SlotDataType, object> result;
				if (CommandDataSlot.scriptingDataSlot.TryGetValue(slot, out result))
				{
					return result;
				}
			}
			return null;
		}

		public static void SetSlotData(int slot, SlotDataType type, object data)
		{
			using (new Locker(CommandDataSlot.rwLock, true))
			{
				CommandDataSlot.scriptingDataSlot[slot] = Tuple.Create<SlotDataType, object>(type, data);
			}
		}

		public static object GetReturn(int pid)
		{
			using (new Locker(CommandDataSlot.rwLock, false))
			{
				Tuple<SlotDataType, object> tuple;
				if (CommandDataSlot.scriptingRetunValues.TryGetValue(pid, out tuple))
				{
					CommandDataSlot.scriptingRetunValues.Remove(pid);
					object result;
					if (tuple != null && ScriptingHelper.TryDeserializeData(tuple.Item2, tuple.Item1, out result))
					{
						return result;
					}
				}
			}
			return null;
		}

		public static void SetReturn(int pid, SlotDataType type, object data)
		{
			using (new Locker(CommandDataSlot.rwLock, true))
			{
				CommandDataSlot.scriptingRetunValues[pid] = Tuple.Create<SlotDataType, object>(type, data);
			}
		}

		static ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();

		static Dictionary<int, Tuple<SlotDataType, object>> scriptingDataSlot = new Dictionary<int, Tuple<SlotDataType, object>>();

		static Dictionary<int, Tuple<SlotDataType, object>> scriptingRetunValues = new Dictionary<int, Tuple<SlotDataType, object>>();
	}
}
