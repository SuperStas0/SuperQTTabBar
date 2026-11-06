using System;

namespace QTTabBarLib.Interop
{
	struct PROPERTYKEY
	{
		public bool IsIdentical(ref PROPERTYKEY pk)
		{
			return this.fmtid == pk.fmtid && this.pid == pk.pid;
		}

		public Guid fmtid;

		public int pid;
	}
}
