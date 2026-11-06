using System;

namespace QTTabBarLib
{
	interface IIncrementalSelectionItem
	{
		string Text { get; }

		void Select(IncrementalSelectionModes modes = IncrementalSelectionModes.Normal);
	}
}
