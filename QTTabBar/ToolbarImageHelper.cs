using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ToolbarImageHelper : IDisposable
	{
		public void Dispose()
		{
			if (!this.disposed)
			{
				this.disposed = true;
				this.ClearBitmaps();
			}
		}

		void ClearBitmaps()
		{
			if (this.bmpRebar != null)
			{
				this.bmpRebar.Dispose();
				this.bmpRebar = null;
			}
			if (this.textureBrushRebar != null)
			{
				this.textureBrushRebar.Dispose();
				this.textureBrushRebar = null;
			}
		}

		public void CreateRebarImage()
		{
			this.ClearBitmaps();
			try
			{
				if (File.Exists(Config.Path_RebarImage))
				{
					using (Bitmap bitmap = new Bitmap(Config.Path_RebarImage))
					{
						this.bmpRebar = new Bitmap(bitmap, bitmap.Size);
						this.textureBrushRebar = new TextureBrush(this.bmpRebar);
						if (string.Equals(PathString.GetExtension(Config.Path_RebarImage), ".bmp", StringComparison.OrdinalIgnoreCase))
						{
							this.bmpRebar.MakeTransparent(Color.Magenta);
						}
					}
				}
			}
			catch
			{
			}
		}

		public unsafe bool Draw(Graphics g, Rectangle rectangle, ref Message msg, DefWndProc processByDefaultProc, Color backColor)
		{
			if (this.bmpRebar == null)
			{
				this.CreateRebarImage();
			}
			if (this.bmpRebar != null)
			{
				if (backColor != Color.Transparent)
				{
					using (SolidBrush solidBrush = new SolidBrush(backColor))
					{
						g.FillRectangle(solidBrush, rectangle);
						goto IL_4F;
					}
				}
				if (processByDefaultProc != null)
				{
					processByDefaultProc(ref msg);
				}
				IL_4F:
				switch (Config.Get(Scts.RebarBackgroundImageMode))
				{
				case 0:
					if (this.textureBrushRebar == null)
					{
						this.textureBrushRebar = new TextureBrush(this.bmpRebar);
					}
					g.FillRectangle(this.textureBrushRebar, rectangle);
					return true;
				case 1:
				{
					Rectangle rectangle2 = new Rectangle(Point.Empty, this.bmpRebar.Size);
					g.DrawImage(this.bmpRebar, rectangle2, rectangle2, GraphicsUnit.Pixel);
					return true;
				}
				case 3:
				{
					g.PixelOffsetMode = PixelOffsetMode.HighQuality;
					int num = (int)PInvoke.SendMessage(msg.HWnd, 1036, IntPtr.Zero, IntPtr.Zero);
					RECT* ptr;
					RECT* ptr2;
					REBARBANDINFO* ptr3;
					checked
					{
						ptr = stackalloc RECT[unchecked((UIntPtr)1) * (UIntPtr)sizeof(RECT)];
						ptr2 = stackalloc RECT[unchecked((UIntPtr)1) * (UIntPtr)sizeof(RECT)];
						ptr3 = stackalloc REBARBANDINFO[unchecked((UIntPtr)1) * (UIntPtr)sizeof(REBARBANDINFO)];
						ptr3->cbSize = sizeof(REBARBANDINFO);
						ptr3->fMask = 1;
					}
					for (int i = 0; i < num; i++)
					{
						PInvoke.SendMessage(msg.HWnd, 1052, i, (void*)ptr3);
						if ((ptr3->fStyle & 8) == 0 && IntPtr.Zero != PInvoke.SendMessage(msg.HWnd, 1033, i, (void*)ptr))
						{
							PInvoke.SendMessage(msg.HWnd, 1058, i, (void*)ptr2);
							ptr->left -= ptr2->left;
							g.DrawImage(this.bmpRebar, ptr->ToRectangle());
						}
					}
					return true;
				}
				}
				g.PixelOffsetMode = PixelOffsetMode.HighQuality;
				g.DrawImage(this.bmpRebar, rectangle);
				return true;
			}
			return false;
		}

		Bitmap bmpRebar;

		TextureBrush textureBrushRebar;

		bool disposed;
	}
}
