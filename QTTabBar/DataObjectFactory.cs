using System;
using System.Runtime.InteropServices.ComTypes;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class DataObjectFactory : ShellObjectFactory
	{
		public DataObjectFactory(ShellItem shellItem) : base(shellItem)
		{
		}

		public IDataObject Create()
		{
			base.BindToParent();
			if (base.Bound && this.shellFolder.GetDataObjectOf(this.pidl.AsArray<IntPtr>(), out this.dataObject))
			{
				return this.dataObject;
			}
			return null;
		}

		protected override void ReleaseObjects()
		{
			if (this.dataObject != null)
			{
				QMarshal.ReleaseComObject(this.dataObject);
				this.dataObject = null;
			}
		}

		IDataObject dataObject;
	}
}
