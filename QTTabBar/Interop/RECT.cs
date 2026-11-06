using System;
using System.Drawing;

namespace QTTabBarLib.Interop
{
	public struct RECT
	{
		public RECT(Rectangle r)
		{
			this.left = r.X;
			this.top = r.Y;
			this.right = r.Right;
			this.bottom = r.Bottom;
		}

		public int Width
		{
			get
			{
				return Math.Abs(this.right - this.left);
			}
		}

		public int Height
		{
			get
			{
				return this.bottom - this.top;
			}
		}

		public Rectangle ToRectangle()
		{
			return new Rectangle(this.left, this.top, Math.Abs(this.right - this.left), this.bottom - this.top);
		}

		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{l:",
				this.left.ToString(),
				", t:",
				this.top.ToString(),
				", r:",
				this.right.ToString(),
				", b:",
				this.bottom.ToString(),
				"}"
			});
		}

		public int left;

		public int top;

		public int right;

		public int bottom;
	}
}
