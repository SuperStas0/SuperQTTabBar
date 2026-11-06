using System;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class ItemIDList
	{
		ItemIDList(byte[] idl)
		{
			this.idl = idl;
		}

		public static implicit operator byte[](ItemIDList itemIDList)
		{
			if (itemIDList != null)
			{
				return itemIDList.idl ?? new byte[0];
			}
			return null;
		}

		public static explicit operator ItemIDList(byte[] idl)
		{
			return new ItemIDList(idl);
		}

		public bool IsValid
		{
			get
			{
				return !ShellMethods.IsIDLNullOrEmpty(this.idl);
			}
		}

		public static ItemIDList Root
		{
			get
			{
				return (ItemIDList)new byte[2];
			}
		}

		public bool IsRoot
		{
			get
			{
				return this.idl != null && this.idl.Length == 2 && this.idl[0] == 0 && this.idl[1] == 0;
			}
		}

		byte[] idl;
	}
}
