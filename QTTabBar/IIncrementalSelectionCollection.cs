using System;

namespace QTTabBarLib
{
	interface IIncrementalSelectionCollection
	{
		int Count { get; }

		IIncrementalSelectionItem Item(int index);

		int FocusedItem { get; }

		void ClearSelection();
	}
}
