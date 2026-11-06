using System;
using System.Collections.Generic;
using System.Drawing;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class NavigationPane
	{
		public NavigationPane(IShellBrowser shellBrowser)
		{
			this.sb = shellBrowser;
			this.TargetView = TargetView.Default;
		}

		public NavigationPane(IntPtr hwndSysTreeView32)
		{
			this.hwnd = hwndSysTreeView32;
		}

		public IntPtr Handle
		{
			get
			{
				if (this.hwnd == IntPtr.Zero && this.sb != null)
				{
					this.hwnd = WindowUtil.GetTreeView(this.sb);
				}
				return this.hwnd;
			}
		}

		public bool Available
		{
			get
			{
				return this.Handle != IntPtr.Zero;
			}
		}

		public bool Focused
		{
			get
			{
				return this.Handle != IntPtr.Zero && this.Handle == PInvoke.GetFocus();
			}
		}

		public void Cleanup()
		{
			this.sb = null;
		}

		public void InitializeHandle()
		{
			this.hwnd = IntPtr.Zero;
		}

		public unsafe IntPtr HitTest(IntPtr lParam, out int flags)
		{
			TVHITTESTINFO* ptr = stackalloc TVHITTESTINFO[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(TVHITTESTINFO))];
			ptr->pt = new POINT(MCR.GET_POINT_LPARAM(lParam));
			IntPtr result = PInvoke.SendMessage(this.Handle, 4369, null, (void*)ptr);
			flags = ptr->flags;
			return result;
		}

		public void StartRename(IntPtr hitem)
		{
			PInvoke.SetFocus(this.Handle);
			PInvoke.SendMessage(this.Handle, 4417, IntPtr.Zero, hitem);
		}

		public IntPtr SelectedNode
		{
			get
			{
				return PInvoke.SendMessage(this.Handle, 4362, 9, 0);
			}
			set
			{
				PInvoke.SendMessage(this.Handle, 4363, (IntPtr)9, value);
			}
		}

		public void Focus()
		{
			PInvoke.SetFocus(this.Handle);
		}

		public Point DragStartPoint { get; set; }

		public IntPtr PreviousMouseDownItemHandle { get; set; }

		public unsafe ShellItem GetShellItemFromNode(IntPtr hitem)
		{
			IntPtr intPtr = IntPtr.Zero;
			Stack<IntPtr> stack = new Stack<IntPtr>();
			do
			{
				stack.Push(hitem);
			}
			while ((hitem = PInvoke.SendMessage(this.Handle, 4362, (IntPtr)3, hitem)) != IntPtr.Zero);
			TVITEM* ptr = stackalloc TVITEM[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(TVITEM))];
			ptr->mask = 4;
			int num = 0;
			while (stack.Count > 0)
			{
				ptr->hItem = stack.Pop();
				bool flag = num == 2 && stack.Count == 0 && ShellMethods.GetPath(intPtr) == "::{031E4825-7B94-4DC3-B131-E946B44C8DD5}";
				bool flag2 = num == 1 && stack.Count == 0 && ShellMethods.GetPath(intPtr) == "::{679F85CB-0220-4080-B29B-5540CC05AAB6}";
				if (!(IntPtr.Zero != PInvoke.SendMessage(this.Handle, 4414, null, (void*)ptr)))
				{
					return new ShellItem(IntPtr.Zero, true);
				}
				if (!(ptr->lParam != IntPtr.Zero))
				{
					return new ShellItem(IntPtr.Zero, true);
				}
				IntPtr intPtr2 = PInvoke.ILCombine(intPtr, *(*(IntPtr*)((void*)ptr->lParam)));
				if (intPtr != IntPtr.Zero)
				{
					PInvoke.CoTaskMemFree(intPtr);
				}
				if (flag || flag2)
				{
					string path = ShellMethods.GetPath(intPtr2);
					if (!string.IsNullOrEmpty(path))
					{
						PInvoke.SHParseDisplayName(path, out intPtr);
						if (intPtr2 != IntPtr.Zero)
						{
							PInvoke.CoTaskMemFree(intPtr2);
						}
					}
					else
					{
						intPtr = intPtr2;
					}
				}
				else
				{
					intPtr = intPtr2;
				}
				num++;
			}
			ShellItem shellItem = new ShellItem(intPtr, true);
			if (shellItem.IsLink)
			{
				using (shellItem)
				{
					return shellItem.ResolveLink(this.Handle, ResolveOption.ModalUI, Config.ResolverLongTimeout);
				}
				return shellItem;
			}
			return shellItem;
		}

		public TargetView TargetView { get; set; }

		public void UpdateColors(bool fFore, bool fBack)
		{
			if (QEnvironment.InNightMode)
			{
				PInvoke.SendMessage(this.Handle, 4382, 0, ColorTranslator.ToWin32(fFore ? Config.FolderTreeForeColor : ShellColors.Text));
				PInvoke.SendMessage(this.Handle, 4381, 0, ColorTranslator.ToWin32(fBack ? Config.FolderTreeBackColor : ShellColors.TreeViewBack));
				return;
			}
			PInvoke.SendMessage(this.Handle, 4382, 0, fFore ? ColorTranslator.ToWin32(Config.FolderTreeForeColor) : -1);
			PInvoke.SendMessage(this.Handle, 4381, 0, fBack ? ColorTranslator.ToWin32(Config.FolderTreeBackColor) : -1);
		}

		IShellBrowser sb;

		IntPtr hwnd;
	}
}
