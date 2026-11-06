using System;
using System.Collections.Generic;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class TrashBinItemComparer : IComparer<QMenuItem>, IDisposable
	{
		public TrashBinItemComparer(IShellFolder2 shellFolder2)
		{
			this.sf = shellFolder2;
			this.pkey = new PROPERTYKEY
			{
				fmtid = this.PSGUID_DISPLACED,
				pid = 3
			};
		}

		public unsafe int Compare(QMenuItem x, QMenuItem y)
		{
			checked
			{
				if (this.sf != null)
				{
					VARIANT* ptr = stackalloc VARIANT[unchecked((UIntPtr)1) * (UIntPtr)sizeof(VARIANT)];
					VARIANT* ptr2 = stackalloc VARIANT[unchecked((UIntPtr)1) * (UIntPtr)sizeof(VARIANT)];
					IntPtr intPtr = ShellMethods.CreateIDL(x.IDLRealative);
					IntPtr intPtr2 = ShellMethods.CreateIDL(y.IDLRealative);
					try
					{
						if (MCR.SUCCEEDED(this.sf.GetDetailsEx(intPtr, ref this.pkey, ptr)) && ptr->vt == 7 && MCR.SUCCEEDED(this.sf.GetDetailsEx(intPtr2, ref this.pkey, ptr2)) && ptr2->vt == 7)
						{
							DateTime t = DateTime.FromOADate(ptr->dValue);
							DateTime t2 = DateTime.FromOADate(ptr2->dValue);
							PInvoke.VariantClear(ptr);
							PInvoke.VariantClear(ptr2);
							return DateTime.Compare(t2, t);
						}
					}
					finally
					{
						PInvoke.CoTaskMemFree(intPtr);
						PInvoke.CoTaskMemFree(intPtr2);
					}
					return 0;
				}
				return 0;
			}
		}

		public void Dispose()
		{
			this.sf = null;
		}

		IShellFolder2 sf;

		PROPERTYKEY pkey;

		readonly Guid PSGUID_DISPLACED = new Guid(2601995059U, 16639, 4562, 162, 126, 0, 192, 79, 195, 8, 113);

		const int PID_DISPLACED_DATE = 3;

		const short VT_DATE = 7;
	}
}
