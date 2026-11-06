using System;
using System.Drawing;

namespace QTTabBarLib
{
	abstract class PopupMenu
	{
		public abstract PopupMenuCommand Show(PopupMenuInfo info);

		protected static ResourceCache<BmpCacheKey, Bitmap> imageCache = new ResourceCache<BmpCacheKey, Bitmap>(new Func<BmpCacheKey, Bitmap>(KeyResourceConverters.ToBitmap), true);
	}
}
