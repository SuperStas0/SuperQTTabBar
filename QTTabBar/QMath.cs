using System;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace QTTabBarLib
{
	static class QMath
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Round(float f)
		{
			return (int)(f + ((f > 0f) ? 0.5f : -0.5f));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int Round(double d)
		{
			return (int)(d + (double)((d > 0.0) ? 0.5f : -0.5f));
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Rectangle RectangleRound(RectangleF r)
		{
			return new Rectangle(QMath.Round((double)r.X), QMath.Round((double)r.Y), QMath.Round((double)r.Width), QMath.Round((double)r.Height));
		}
	}
}
