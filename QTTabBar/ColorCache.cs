using System;
using System.Drawing;

namespace QTTabBarLib
{
	sealed class ColorCache
	{
		public ColorCache(int colorref, Func<int> retriver)
		{
			this.colorref = colorref;
			this.retriverInt = retriver;
		}

		public int ColorRef
		{
			get
			{
				if (this.colorref == -1)
				{
					this.colorref = this.retriverInt();
				}
				return this.colorref;
			}
			set
			{
				this.colorref = value;
			}
		}

		public Color Color
		{
			get
			{
				return ColorTranslator.FromWin32(this.ColorRef);
			}
		}

		public void Invalidate()
		{
			this.colorref = -1;
		}

		int colorref;

		Func<int> retriverInt;
	}
}
