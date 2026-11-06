using System;
using System.Drawing;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	static class WindowsFormsUtils
	{
		public static Rectangle ConstrainToScreenBounds(Rectangle bounds)
		{
			return WindowsFormsUtils.ConstrainToBounds(Screen.FromRectangle(bounds).Bounds, bounds);
		}

		public static Rectangle ConstrainToBounds(Rectangle constrainingBounds, Rectangle bounds)
		{
			if (!constrainingBounds.Contains(bounds))
			{
				bounds.Size = new Size(Math.Min(constrainingBounds.Width - 2, bounds.Width), Math.Min(constrainingBounds.Height - 2, bounds.Height));
				if (bounds.Right > constrainingBounds.Right)
				{
					bounds.X = constrainingBounds.Right - bounds.Width;
				}
				else if (bounds.Left < constrainingBounds.Left)
				{
					bounds.X = constrainingBounds.Left;
				}
				if (bounds.Bottom > constrainingBounds.Bottom)
				{
					bounds.Y = constrainingBounds.Bottom - 1 - bounds.Height;
					return bounds;
				}
				if (bounds.Top < constrainingBounds.Top)
				{
					bounds.Y = constrainingBounds.Top;
				}
			}
			return bounds;
		}

		public static void DisableCompatibleTextRenderings(Control root)
		{
			foreach (object obj in root.Controls)
			{
				ButtonBase buttonBase = obj as ButtonBase;
				if (buttonBase != null)
				{
					buttonBase.UseCompatibleTextRendering = false;
				}
				else
				{
					Label label = obj as Label;
					if (label != null)
					{
						label.UseCompatibleTextRendering = false;
					}
					else
					{
						CheckedListBox checkedListBox = obj as CheckedListBox;
						if (checkedListBox != null)
						{
							checkedListBox.UseCompatibleTextRendering = false;
						}
						else
						{
							GroupBox groupBox = obj as GroupBox;
							if (groupBox != null)
							{
								groupBox.UseCompatibleTextRendering = false;
								WindowsFormsUtils.DisableCompatibleTextRenderings(groupBox);
							}
							else
							{
								ContainerControl containerControl = obj as ContainerControl;
								if (containerControl != null)
								{
									WindowsFormsUtils.DisableCompatibleTextRenderings(containerControl);
								}
							}
						}
					}
				}
			}
		}

		public static Point GetLocationFromOwner(IWin32Window window, Size formSize)
		{
			return WindowsFormsUtils.GetLocationFromOwnerRect(PInvoke.GetWindowRect(window.Handle), formSize);
		}

		public static Point GetLocationFromOwnerRect(Rectangle rctWindow, Size formSize)
		{
			Point point = new Point(rctWindow.Left + rctWindow.Width / 2, rctWindow.Top + rctWindow.Height / 2);
			return new Point(point.X - formSize.Width / 2, point.Y - formSize.Height / 2);
		}
	}
}
