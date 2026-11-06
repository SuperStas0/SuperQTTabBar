using System;

namespace QTTabBarLib
{
	sealed class ValueSelector
	{
		public ValueSelector(int input, params int[] selector)
		{
			for (int i = 0; i < selector.Length; i++)
			{
				if (input == selector[i])
				{
					this.Index = i;
					return;
				}
			}
			throw new ArgumentException("input was not found in selector");
		}

		public ValueSelector(Enum input, params Enum[] selector)
		{
			for (int i = 0; i < selector.Length; i++)
			{
				if (input.Equals(selector[i]))
				{
					this.Index = i;
					return;
				}
			}
			throw new ArgumentException("input was not found in selector");
		}

		int Index { get; set; }

		public T Select<T>(params T[] values)
		{
			return values[this.Index];
		}
	}
}
