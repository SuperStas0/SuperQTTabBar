using System;
using System.Collections.Generic;

namespace QTTabBarLib
{
	abstract class ComparableObject<T> : IComparable<T>
	{
		static ComparableObject()
		{
			ComparableObject<T>.ascendings.Add(1);
		}

		public static bool SetSort(int index)
		{
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("sort");
			}
			ComparableObject<T>.EnsureCount(index);
			if (index == ComparableObject<T>.currentSort)
			{
				List<int> list = ComparableObject<T>.ascendings;
				int index2 = ComparableObject<T>.currentSort;
				list[index2] *= -1;
			}
			ComparableObject<T>.currentSort = index;
			return ComparableObject<T>.ascendings[ComparableObject<T>.currentSort] == 1;
		}

		public static Tuple<int, bool> GetSort()
		{
			return new Tuple<int, bool>(ComparableObject<T>.currentSort, ComparableObject<T>.ascendings[ComparableObject<T>.currentSort] == 1);
		}

		protected abstract int CompareCore(T other, int currentSort, int ascending);

		static void EnsureCount(int index)
		{
			while (ComparableObject<T>.ascendings.Count <= index)
			{
				ComparableObject<T>.ascendings.Add(1);
			}
		}

		public int CompareTo(T other)
		{
			return this.CompareCore(other, ComparableObject<T>.currentSort, ComparableObject<T>.ascendings[ComparableObject<T>.currentSort]);
		}

		static List<int> ascendings = new List<int>();

		static int currentSort;
	}
}
