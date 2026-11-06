using System;
using System.Runtime.InteropServices.ComTypes;

namespace QTTabBarLib.Interop
{
	sealed class DropDescriptionAdviseSink : IAdviseSink
	{
		public DropDescriptionAdviseSink(IDataObject dataObject)
		{
			this.dataObject = dataObject;
		}

		public int ConnectionToken { get; set; }

		public void OnDataChange(ref FORMATETC format, ref STGMEDIUM stgmedium)
		{
			QDragSourceHelper.OnDataChanged(this.dataObject);
		}

		public void OnClose()
		{
		}

		public void OnRename(IMoniker moniker)
		{
		}

		public void OnSave()
		{
		}

		public void OnViewChange(int aspect, int index)
		{
		}

		IDataObject dataObject;
	}
}
