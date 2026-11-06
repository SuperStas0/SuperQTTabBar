using System;
using System.Windows.Forms;

namespace QTTabBarLib
{
	sealed class QListViewItem : ListViewItem, IItemWithImage
	{
		public QListViewItem(string[] items, string path, ListView lv) : base(items)
		{
			this.Path = path;
			this.lv = lv;
		}

		public bool ImageIndexResolved { get; set; }

		public bool IDLResolved { get; set; }

		public string Path { get; set; }

		public void SetImageReservationKey(string path, string ext)
		{
			this.imageReservationKey = ImageReservationKey.Reserve(this, path, ext);
			base.ImageKey = this.imageReservationKey.ImageKey;
			this.imageReservationKey.ImageList = Graphic.ImageList;
		}

		public void ResolveImageKey()
		{
			this.ImageIndexResolved = true;
			if (this.imageReservationKey != null)
			{
				this.imageReservationKey.Control = (this.imageReservationKey.ListView = this.lv);
				this.imageReservationKey.ListViewItem = this;
				ImageReservationKey.LoadReservedImage(this.imageReservationKey);
			}
		}

		public byte[] IDL { get; set; }

		ListView lv;

		ImageReservationKey imageReservationKey;
	}
}
