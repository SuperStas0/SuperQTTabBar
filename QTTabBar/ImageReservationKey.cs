using System;
using System.IO;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ImageReservationKey
	{
		ImageReservationKey(string key, int iReservedType)
		{
			this.reservedKey = key;
			this.iReservedType = iReservedType;
		}

		ImageReservationKey(string key, byte[] idl, int iReservedType)
		{
			this.reservedKey = key;
			this.iReservedType = iReservedType;
			this.idl = idl;
		}

		public static ImageReservationKey Reserve(IItemWithImage item, string path, string ext)
		{
			QMenuItem qmenuItem = item as QMenuItem;
			if (string.IsNullOrEmpty(path))
			{
				return new ImageReservationKey("noimage", 0);
			}
			if (string.Equals(path, "folder", StringComparison.OrdinalIgnoreCase))
			{
				return new ImageReservationKey("folder", 3);
			}
			if (ext != null)
			{
				ext = ext.ToLower();
				if (ext.Length == 0)
				{
					return new ImageReservationKey("noext", 0);
				}
				if (PathString.HasIcon(ext) && !PathString.IsNetwork(path))
				{
					return new ImageReservationKey(path, item.IDL, 2);
				}
				return new ImageReservationKey(ext, 1);
			}
			else if (PathString.IsNetwork(path))
			{
				if (qmenuItem != null && qmenuItem.Genre == MenuGenre.SubDirTip)
				{
					return new ImageReservationKey(path, item.IDL, 4);
				}
				if (qmenuItem != null && qmenuItem.Genre == MenuGenre.RecentlyClosedTab)
				{
					return new ImageReservationKey("::{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}", 4);
				}
				if (PathString.IsNetworkServer(path))
				{
					return new ImageReservationKey("::{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}", 4);
				}
				return new ImageReservationKey("folder", 3);
			}
			else
			{
				if (PathString.IsNamespace(path))
				{
					return new ImageReservationKey(path, item.IDL, 4);
				}
				if (PathString.IsInternetPath(path))
				{
					return new ImageReservationKey("folder", 3);
				}
				if (PathString.IsGodModesRoot(path))
				{
					return new ImageReservationKey(path, item.IDL, 4);
				}
				try
				{
					if (qmenuItem != null && qmenuItem.Exists)
					{
						if (qmenuItem.Target == MenuTarget.Folder)
						{
							if (qmenuItem.HasIcon)
							{
								return new ImageReservationKey(path, item.IDL, 4);
							}
							return new ImageReservationKey("folder", 3);
						}
						else if (qmenuItem.Target == MenuTarget.File)
						{
							ext = PathString.GetExtension(path).ToLower();
							if (ext.Length == 0)
							{
								return new ImageReservationKey("noext", 0);
							}
							if (PathString.HasIcon(ext))
							{
								return new ImageReservationKey(path, item.IDL, 2);
							}
							return new ImageReservationKey(ext, 1);
						}
					}
					if (qmenuItem != null && path.Contains("&") && !ShellMethods.IsIDLNullOrEmpty(item.IDL))
					{
						using (ShellItem shellItem = new ShellItem(item.IDL, false))
						{
							if (!shellItem.IsFileSystem)
							{
								qmenuItem.Text = qmenuItem.Text.Replace('&', ' ');
								return new ImageReservationKey("::{9343812E-1C37-4A49-A12E-4B2D810D956B}", item.IDL, 4);
							}
						}
					}
					DirectoryInfo directoryInfo = new DirectoryInfo(path);
					if (directoryInfo.Exists)
					{
						FileAttributes attributes = directoryInfo.Attributes;
						if ((attributes & FileAttributes.System) != (FileAttributes)0 || (attributes & FileAttributes.ReadOnly) != (FileAttributes)0)
						{
							return new ImageReservationKey(path, 4);
						}
						return new ImageReservationKey("folder", 3);
					}
					else if (File.Exists(path))
					{
						ext = PathString.GetExtension(path).ToLower();
						if (ext.Length == 0)
						{
							return new ImageReservationKey("noext", 0);
						}
						if (PathString.HasIcon(ext))
						{
							return new ImageReservationKey(path, 2);
						}
						return new ImageReservationKey(ext, 1);
					}
					else if (!ShellMethods.IsIDLNullOrEmpty(item.IDL))
					{
						return new ImageReservationKey(path + Graphic.GetIDLHashStr(item.IDL), item.IDL, 4);
					}
				}
				catch
				{
				}
				return new ImageReservationKey("noimage", 0);
			}
		}

		public static bool LoadReservedImage(ImageReservationKey irk)
		{
			if (irk.imageList.Images.ContainsKey(irk.ImageKey))
			{
				return false;
			}
			switch (irk.iReservedType)
			{
			case 0:
				if (irk.ImageKey == "noimage")
				{
					return false;
				}
				if (irk.ImageKey == "noext")
				{
					irk.imageList.Images.Add("noext", Graphic.GetIcon(string.Empty, true));
				}
				break;
			case 1:
				irk.imageList.Images.Add(irk.ImageKey, Graphic.GetIcon(irk.ImageKey, true));
				break;
			case 2:
				QConcurrent.ResolveImageKey(irk);
				return true;
			case 4:
				if (irk.IDL != null)
				{
					irk.imageList.Images.Add(irk.ImageKey, Graphic.GetIcon(null, irk.IDL, SHIL.SMALL));
				}
				else
				{
					irk.imageList.Images.Add(irk.ImageKey, Graphic.GetIcon(irk.ImageKey, false));
				}
				break;
			}
			return false;
		}

		public string ImageKey
		{
			get
			{
				return this.reservedKey;
			}
		}

		public ImageList ImageList
		{
			get
			{
				return this.imageList;
			}
			set
			{
				this.imageList = value;
			}
		}

		public byte[] IDL
		{
			get
			{
				return this.idl;
			}
		}

		public bool Resolved
		{
			get
			{
				return this.fResolved;
			}
			set
			{
				this.fResolved = value;
			}
		}

		public ToolStripItem ToolStripItem
		{
			get
			{
				return this.item;
			}
			set
			{
				this.item = value;
			}
		}

		public TreeNode TreeNode
		{
			get
			{
				return this.treeNode;
			}
			set
			{
				this.treeNode = value;
			}
		}

		public Control Control
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		public ListView ListView { get; set; }

		public ListViewItem ListViewItem { get; set; }

		string reservedKey;

		int iReservedType;

		byte[] idl;

		ImageList imageList;

		bool fResolved;

		ToolStripItem item;

		TreeNode treeNode;

		Control c;
	}
}
