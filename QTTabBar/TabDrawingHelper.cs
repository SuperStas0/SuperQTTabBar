using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	static class TabDrawingHelper
	{
		public static void PushScaling(float scaling)
		{
			TabDrawingHelper.scaling = scaling;
		}

		public static void PopScaling()
		{
			TabDrawingHelper.scaling = 1f;
		}

		public static float SELECTEDTAB_SHRINK_FAR
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, -4f);
			}
		}

		public static int SELECTEDTAB_TEXT_SHRINK_HEIGHT
		{
			get
			{
				return 1;
			}
		}

		public static float TAB_TEXT_SHRINK_LEFT
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 2f);
			}
		}

		public static float UNSELECTEDTAB_OFFSET_FAR
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 2f);
			}
		}

		public static int UNSELECTEDTAB_OFFSET_Y
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 2);
			}
		}

		public static float UNSELECTEDTAB_LAST_TEXT_SHRINK_FAR
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 2f);
			}
		}

		public static float SELECTEDTAB_ICON_OFFSET_X
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 7f);
			}
		}

		public static float UNSELECTEDTAB_ICON_OFFSET_X
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 5f);
			}
		}

		public static float TAB_TEXT_ICON_SHRINK_LEFT
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 12f);
			}
		}

		public static float TAB_TEXT_NOICON_SHRINK_LEFT
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 6f);
			}
		}

		public static float TAB_TEXT_LOCKICON_SHRINK_LEFT
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 12f);
			}
		}

		public static float TAB_TEXT_MARGIN_HORIZONTAL
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 2f);
			}
		}

		public static float TAB_TEXT_FINALMARGIN_FAR
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 8f);
			}
		}

		public static float LOCKICON_OFFSET_X
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 4f);
			}
		}

		public static float LOCKICON_OFFSET_Y
		{
			get
			{
				return Graphic.ScaleBy(TabDrawingHelper.scaling, 2f);
			}
		}

		public static TextFormatFlags GDITextFormatFlags
		{
			get
			{
				return TextFormatFlags.Bottom | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
			}
		}

		[ThreadStatic]
		static float scaling;
	}
}
