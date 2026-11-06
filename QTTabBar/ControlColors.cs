using System;
using System.Drawing;
using System.Windows.Forms;

namespace QTTabBarLib
{
	static class ControlColors
	{
		public static Color StripeBackground
		{
			get
			{
				if (ControlColors.stripeBackground == -1)
				{
					if (QEnvironment.InNightMode)
					{
						ControlColors.stripeBackground = ColorTranslator.ToWin32(ShellColors.Light);
					}
					else
					{
						ControlColors.stripeBackground = ViewColorManager.SetColorLuminosity(ViewColorManager.AccentColorCache.ColorRef, 0.98);
					}
				}
				return ColorTranslator.FromWin32(ControlColors.stripeBackground);
			}
		}

		public static void UpdateStripeColor()
		{
			ControlColors.stripeBackground = -1;
		}

		public static Color CreateParentBackColor(Control ctrl, Color backColor)
		{
			if (ControlColors.TabPageInAncestor(ctrl))
			{
				return backColor;
			}
			if (QEnvironment.InNightMode)
			{
				return ShellColors.ViewHeaderHilite;
			}
			if (ctrl.Parent == null)
			{
				return backColor;
			}
			return Graphic.BlendCMY(ctrl.Parent.BackColor, backColor);
		}

		public static bool TabPageInAncestor(Control c)
		{
			return c != null && (c.Parent is TabPage || ControlColors.TabPageInAncestor(c.Parent));
		}

		public const double LUMINOSITY_PANEL = 0.89;

		public const double LUMINOSITY_STRIPE = 0.98;

		public const double LUMINOSITY_ACTIVE = 0.8;

		static int stripeBackground = -1;

		public static readonly Color StripeBackground2 = Color.FromArgb(229, 243, 255);

		public const int StripeBackgroundW32 = 16774117;

		public static readonly Color DisabledColor = Color.FromArgb(248, 248, 248);
	}
}
