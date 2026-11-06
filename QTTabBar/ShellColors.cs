using System;
using System.Drawing;

namespace QTTabBarLib
{
	sealed class ShellColors
	{
		public static void Refresh()
		{
			ShellColors.colorSet = ShellColors.Create();
		}

		static ShellColors.ShellColorSet Create()
		{
			if (!QEnvironment.InNightMode)
			{
				return new ShellColors.ShellColorSet();
			}
			if (!QEnvironment.IsWindows11)
			{
				return new ShellColors.Windows10Dark();
			}
			return new ShellColors.Windows11Dark();
		}

		public static Color Default
		{
			get
			{
				return ShellColors.colorSet.Default;
			}
		}

		public static Color TreeViewBack
		{
			get
			{
				return ShellColors.colorSet.TreeViewBack;
			}
		}

		public static Color Light
		{
			get
			{
				return ShellColors.colorSet.Light;
			}
		}

		public static Color Text
		{
			get
			{
				return ShellColors.colorSet.Text;
			}
		}

		public static Color Border
		{
			get
			{
				return ShellColors.colorSet.Border;
			}
		}

		public static Color Separator
		{
			get
			{
				return ShellColors.colorSet.Separator;
			}
		}

		public static Color Disabled
		{
			get
			{
				return ShellColors.colorSet.Disabled;
			}
		}

		public static Color Tab
		{
			get
			{
				return ShellColors.colorSet.Tab;
			}
		}

		public static Color TextShadow
		{
			get
			{
				return ShellColors.colorSet.TextShadow;
			}
		}

		public static Color ViewBack
		{
			get
			{
				return ShellColors.colorSet.ViewBack;
			}
		}

		public static Color ViewSelection
		{
			get
			{
				return ShellColors.colorSet.ViewSelection;
			}
		}

		public static Color ViewSelectionInactive
		{
			get
			{
				return ShellColors.colorSet.ViewSelectionInactive;
			}
		}

		public static Color ViewSelectionAndFocused
		{
			get
			{
				return ShellColors.colorSet.ViewSelectionAndFocused;
			}
		}

		public static Color ViewSelectionAndHilite
		{
			get
			{
				return ShellColors.colorSet.ViewSelectionAndHilite;
			}
		}

		public static Color ViewSelectionAndHiliteInactive
		{
			get
			{
				return ShellColors.colorSet.ViewSelectionAndHiliteInactive;
			}
		}

		public static Color ViewHilite
		{
			get
			{
				return ShellColors.colorSet.ViewHilite;
			}
		}

		public static Color ViewHeaderHilite
		{
			get
			{
				return ShellColors.colorSet.ViewHeaderHilite;
			}
		}

		public static Color Option
		{
			get
			{
				return ShellColors.colorSet.Option;
			}
		}

		public static Color MenuSelection
		{
			get
			{
				return ShellColors.colorSet.MenuSelection;
			}
		}

		static ShellColors.ShellColorSet colorSet = ShellColors.Create();

		class ShellColorSet
		{
			public virtual Color Default
			{
				get
				{
					return Color.White;
				}
			}

			public virtual Color TreeViewBack
			{
				get
				{
					return Color.White;
				}
			}

			public virtual Color Light
			{
				get
				{
					return Color.FromArgb(242, 242, 242);
				}
			}

			public virtual Color Text
			{
				get
				{
					return Color.Black;
				}
			}

			public virtual Color Border
			{
				get
				{
					return Color.FromArgb(217, 217, 217);
				}
			}

			public virtual Color Separator
			{
				get
				{
					return SystemColors.GrayText;
				}
			}

			public virtual Color Disabled
			{
				get
				{
					return Color.Gray;
				}
			}

			public virtual Color Tab { get; }

			public virtual Color TextShadow { get; }

			public virtual Color ViewBack { get; }

			public virtual Color ViewSelection { get; }

			public virtual Color ViewSelectionInactive { get; }

			public virtual Color ViewSelectionAndFocused { get; }

			public virtual Color ViewSelectionAndHilite { get; }

			public virtual Color ViewSelectionAndHiliteInactive { get; }

			public virtual Color ViewHilite { get; }

			public virtual Color ViewHeaderHilite { get; }

			public virtual Color Option { get; }

			public virtual Color MenuSelection
			{
				get
				{
					return Color.FromArgb(217, 217, 217);
				}
			}
		}

		class Windows10Dark : ShellColors.ShellColorSet
		{
			public override Color Default
			{
				get
				{
					return Color.Black;
				}
			}

			public override Color TreeViewBack
			{
				get
				{
					return Color.FromArgb(25, 25, 25);
				}
			}

			public override Color Light
			{
				get
				{
					return Color.FromArgb(43, 43, 43);
				}
			}

			public override Color Text
			{
				get
				{
					return Color.White;
				}
			}

			public override Color Border
			{
				get
				{
					return Color.FromArgb(83, 83, 83);
				}
			}

			public override Color Separator
			{
				get
				{
					return this.Disabled;
				}
			}

			public override Color Disabled
			{
				get
				{
					return Color.FromArgb(140, 140, 140);
				}
			}

			public override Color Tab
			{
				get
				{
					return Color.FromArgb(217, 217, 217);
				}
			}

			public override Color TextShadow
			{
				get
				{
					return Color.Gray;
				}
			}

			public override Color ViewBack
			{
				get
				{
					return Color.FromArgb(32, 32, 32);
				}
			}

			public override Color ViewSelection
			{
				get
				{
					return Color.FromArgb(98, 98, 98);
				}
			}

			public override Color ViewSelectionInactive
			{
				get
				{
					return Color.FromArgb(51, 51, 51);
				}
			}

			public override Color ViewSelectionAndFocused
			{
				get
				{
					return Color.FromArgb(119, 119, 119);
				}
			}

			public override Color ViewSelectionAndHilite
			{
				get
				{
					return Color.FromArgb(119, 119, 119);
				}
			}

			public override Color ViewSelectionAndHiliteInactive
			{
				get
				{
					return Color.FromArgb(119, 119, 119);
				}
			}

			public override Color ViewHilite
			{
				get
				{
					return Color.FromArgb(77, 77, 77);
				}
			}

			public override Color ViewHeaderHilite
			{
				get
				{
					return Color.FromArgb(67, 67, 67);
				}
			}

			public override Color Option
			{
				get
				{
					return Color.FromArgb(44, 44, 44);
				}
			}

			public override Color MenuSelection
			{
				get
				{
					return Color.FromArgb(65, 65, 65);
				}
			}
		}

		class Windows11Dark : ShellColors.Windows10Dark
		{
			public override Color Default
			{
				get
				{
					return Color.FromArgb(30, 32, 35);
				}
			}

			public override Color TreeViewBack
			{
				get
				{
					return Color.FromArgb(25, 25, 25);
				}
			}

			public override Color Light
			{
				get
				{
					return Color.FromArgb(44, 44, 44);
				}
			}

			public override Color Border
			{
				get
				{
					return Color.FromArgb(62, 62, 62);
				}
			}

			public override Color Separator
			{
				get
				{
					return this.Border;
				}
			}

			public override Color Tab
			{
				get
				{
					return Color.FromArgb(169, 169, 169);
				}
			}

			public override Color MenuSelection
			{
				get
				{
					return Color.FromArgb(51, 51, 51);
				}
			}
		}
	}
}
