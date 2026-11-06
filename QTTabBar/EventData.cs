using System;

namespace QTTabBarLib
{
	sealed class EventData
	{
		public EventData(Tuple<SlotDataType, object> data, EventSource source, int keyState, TargetView targetView)
		{
			this.Data = data;
			this.Source = source;
			this.KeyState = keyState;
			this.TargetView = targetView;
		}

		public Tuple<SlotDataType, object> Data;

		public EventSource Source;

		public int KeyState;

		public TargetView TargetView;
	}
}
