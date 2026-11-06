using System;

namespace QTTabBarLib
{
	static class EnumValidator
	{
		public static bool IsValid<T>(object value) where T : struct, IConvertible
		{
			T t;
			if ((value is int || value is string || value is T) && Enum.TryParse<T>(value.ToString(), out t))
			{
				char c = t.ToString()[0];
				if (!char.IsDigit(c) && c != '-')
				{
					return true;
				}
			}
			throw new InvalidOperationException("the value " + ((value != null) ? value.ToString() : null) + " is not valid for " + typeof(T).Name);
		}

		public static T GetValueSafe<T>(object value, T defaultVal) where T : struct, IConvertible
		{
			T result;
			if ((value is int || value is string || value is T) && Enum.TryParse<T>(value.ToString(), out result))
			{
				char c = result.ToString()[0];
				if (!char.IsDigit(c) && c != '-')
				{
					return result;
				}
			}
			return defaultVal;
		}
	}
}
