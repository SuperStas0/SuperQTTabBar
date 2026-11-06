using System;

namespace QTTabBarLib.Interop
{
	struct DEV_BROADCAST_VOLUME
	{
		public int dbcv_size;

		public int dbcv_devicetype;

		public int dbcv_reserved;

		public int dbcv_unitmask;

		public short dbcv_flags;
	}
}
