using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	static class CommandBarConstants
	{
		public static readonly Padding ItemPadding = new Padding(1, 0, 1, 0);

		public static readonly Padding ItemPaddingV = Graphic.Translate(new Padding(1, 1, 0, 0));

		public static readonly Padding ItemMargin = Padding.Empty;

		public static readonly Padding ItemMarginV = Graphic.Translate(new Padding(2, 0, 0, 0));

		public static readonly Padding BarPadding = new Padding(1, 0, 0, 1);

		public static readonly Padding BarPaddingV = Graphic.Translate(new Padding(2, 0, 0, 0));

		public const int BarPropping = 11;

		public const int BarProppingV = 13;

		public static readonly int MaxTextWidth = Graphic.ScaleByMax(256);

		public static readonly int MaxTextHeight = Graphic.ScaleByMax(256);
	}
}
