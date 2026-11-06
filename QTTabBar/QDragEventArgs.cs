using System;
using System.Drawing;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class QDragEventArgs : DragEventArgs
	{
		public QDragEventArgs(System.Runtime.InteropServices.ComTypes.IDataObject dataObject, int keyState, int x, int y, DragDropEffects allowedEffect, DragDropEffects effect) : base(null, 0, x, y, allowedEffect, effect)
		{
			this.dataObject = dataObject;
			this.KeyState = keyState;
		}

		public new System.Runtime.InteropServices.ComTypes.IDataObject Data
		{
			get
			{
				return this.dataObject;
			}
		}

		public new int KeyState { get; set; }

		public byte[] TargetIDL { get; set; }

		public bool Continue { get; set; }

		public int ItemCount { get; set; }

		public int FolderCount { get; set; }

		public Point Location
		{
			get
			{
				return new Point(base.X, base.Y);
			}
		}

		public void SetDescription(DROPDESCRIPTION dropDescription)
		{
			if (this.dataObject != null)
			{
				this.dataObject.SetDropDescription(dropDescription);
				this.DropDescriptionIsChanged = true;
			}
		}

		public bool DropDescriptionIsChanged { get; set; }

		public int Index { get; set; }

		public string DropDescription { get; set; }

		System.Runtime.InteropServices.ComTypes.IDataObject dataObject;
	}
}
