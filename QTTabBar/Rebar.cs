using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class Rebar
	{
		public Rebar(IBandSite site, IntPtr hwndRebar)
		{
			this.site = site;
			this.Handle = hwndRebar;
		}

		public void Uninitialize()
		{
			this.Handle = IntPtr.Zero;
			this.site = null;
		}

		public IntPtr Handle { get; set; }

		public int IDToIndex(int id)
		{
			return (int)PInvoke.SendMessage(this.Handle, 1040, id, 0);
		}

		public unsafe int GetBandWidth(int index)
		{
			REBARBANDINFO* ptr = stackalloc REBARBANDINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(REBARBANDINFO))];
			ptr->cbSize = sizeof(REBARBANDINFO);
			ptr->fMask = 64;
			PInvoke.SendMessage(this.Handle, 1052, index, (void*)ptr);
			return ptr->cx;
		}

		public void SetBandWidth(int index, int width)
		{
			PInvoke.SendMessage(this.Handle, 1068, index, width);
		}

		public Rectangle Bounds
		{
			get
			{
				return PInvoke.GetWindowRect(this.Handle);
			}
		}

		public unsafe int GetBorderWidth(int index)
		{
			RECT* ptr = stackalloc RECT[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(RECT))];
			PInvoke.SendMessage(this.Handle, 1058, index, (void*)ptr);
			return ptr->left;
		}

		public unsafe Padding GetMargins()
		{
			MARGINS* ptr = stackalloc MARGINS[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(MARGINS))];
			PInvoke.SendMessage(this.Handle, 1064, null, (void*)ptr);
			return new Padding(ptr->cxLeftWidth, ptr->cyTopHeight, ptr->cxRightWidth, ptr->cyBottomHeight);
		}

		public unsafe int GetTailingWidthOfBand(int index)
		{
			RECT* ptr = stackalloc RECT[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(RECT))];
			PInvoke.SendMessage(this.Handle, 1033, index, (void*)ptr);
			return this.Bounds.Width - ptr->right;
		}

		IBandSite site;
	}
}
