using System;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace QTTabBarLib
{
	static class DrawingUtil
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ShrinkLeft(ref Rectangle rct, int x)
		{
			rct.X += x;
			rct.Width -= x;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ShrinkLeft(ref RectangleF rct, float x)
		{
			rct.X += x;
			rct.Width -= x;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ShrinkRight(ref Rectangle rct, int x)
		{
			rct.Width -= x;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ShrinkRight(ref RectangleF rct, float x)
		{
			rct.Width -= x;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ShrinkNear(ref Rectangle rct, int x, bool rtl)
		{
			if (rtl)
			{
				DrawingUtil.ShrinkRight(ref rct, x);
				return;
			}
			DrawingUtil.ShrinkLeft(ref rct, x);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ShrinkFar(ref Rectangle rct, int x, bool rtl)
		{
			if (rtl)
			{
				DrawingUtil.ShrinkLeft(ref rct, x);
				return;
			}
			DrawingUtil.ShrinkRight(ref rct, x);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ShrinkFar(ref RectangleF rct, float x, bool rtl)
		{
			if (rtl)
			{
				DrawingUtil.ShrinkLeft(ref rct, x);
				return;
			}
			DrawingUtil.ShrinkRight(ref rct, x);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void ShrinkTop(ref Rectangle rct, int y)
		{
			rct.Y += y;
			rct.Height -= y;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void OffsetFar(ref Rectangle rct, int x, bool rtl)
		{
			if (rtl)
			{
				rct.X -= x;
				return;
			}
			rct.X += x;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void OffsetFar(ref RectangleF rct, float x, bool rtl)
		{
			if (rtl)
			{
				rct.X -= x;
				return;
			}
			rct.X += x;
		}

		public static Size MaxSize
		{
			get
			{
				return new Size(int.MaxValue, int.MaxValue);
			}
		}
	}
}
