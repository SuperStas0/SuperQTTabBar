using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace QTTabBarLib.Interop
{
	sealed class QDataObject : IDataObject, IDisposable
	{
		~QDataObject()
		{
			this.Dispose(false);
		}

		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		void Dispose(bool disposing)
		{
			this.ClearStorage(disposing);
		}

		void ClearStorage(bool disposing)
		{
			try
			{
				object obj = disposing ? this.syncObject : new object();
				lock (obj)
				{
					foreach (QDataObject.DataEntry dataEntry in this.storage)
					{
						PInvoke.ReleaseStgMedium(ref dataEntry.medium);
					}
					this.storage.Clear();
					this.connections.Clear();
				}
			}
			catch
			{
			}
		}

		public int EnumDAdvise(out IEnumSTATDATA enumAdvise)
		{
			enumAdvise = null;
			return -2147221501;
		}

		public int GetCanonicalFormatEtc(ref FORMATETC formatIn, out FORMATETC formatOut)
		{
			formatOut = formatIn;
			return -2147221404;
		}

		public void GetDataHere(ref FORMATETC format, ref STGMEDIUM medium)
		{
		}

		public IEnumFORMATETC EnumFormatEtc(DATADIR direction)
		{
			if (direction == DATADIR.DATADIR_GET)
			{
				object obj = this.syncObject;
				lock (obj)
				{
					return new QDataObject.EnumFORMATETC(this.storage);
				}
			}
			return new QDataObject.EnumFORMATETC(new List<QDataObject.DataEntry>());
		}

		public void GetData(ref FORMATETC format, out STGMEDIUM medium)
		{
			try
			{
				object obj = this.syncObject;
				lock (obj)
				{
					QDataObject.DataEntry dataEntry;
					if (this.TryGetCompatibleDataEntry(format, out dataEntry))
					{
						medium = QDataObject.CopyMedium(ref dataEntry.medium);
						return;
					}
				}
			}
			catch
			{
			}
			medium = default(STGMEDIUM);
		}

		public int QueryGetData(ref FORMATETC format)
		{
			if ((DVASPECT.DVASPECT_CONTENT & format.dwAspect) == (DVASPECT)0)
			{
				return -2147221397;
			}
			object obj = this.syncObject;
			int result;
			lock (obj)
			{
				int num = -2147221399;
				foreach (QDataObject.DataEntry dataEntry in this.storage)
				{
					if ((dataEntry.format.tymed & format.tymed) > TYMED.TYMED_NULL)
					{
						if (dataEntry.format.cfFormat == format.cfFormat)
						{
							return 0;
						}
						num = -2147221398;
					}
					else
					{
						num = -2147221399;
					}
				}
				result = num;
			}
			return result;
		}

		public void SetData(ref FORMATETC formatIn, ref STGMEDIUM mediumIn, bool release = true)
		{
			object obj = this.syncObject;
			lock (obj)
			{
				QDataObject.DataEntry dataEntry;
				if (this.TryGetCompatibleDataEntry(formatIn, out dataEntry))
				{
					PInvoke.ReleaseStgMedium(ref dataEntry.medium);
					this.storage.Remove(dataEntry);
				}
				STGMEDIUM medium = release ? mediumIn : QDataObject.CopyMedium(ref mediumIn);
				QDataObject.DataEntry dataEntry2 = new QDataObject.DataEntry
				{
					format = formatIn,
					medium = medium
				};
				this.storage.Add(dataEntry2);
				this.RaiseDataChanged(dataEntry2);
			}
		}

		public int DAdvise(ref FORMATETC pFormatetc, ADVF advf, IAdviseSink adviseSink, out int connection)
		{
			if ((advf & ~(ADVF.ADVF_NODATA | ADVF.ADVF_PRIMEFIRST | ADVF.ADVF_ONLYONCE)) != (ADVF)0)
			{
				connection = 0;
				return -2147221501;
			}
			object obj = this.syncObject;
			int num;
			lock (obj)
			{
				QDataObject.AdviseEntry adviseEntry = new QDataObject.AdviseEntry();
				adviseEntry.format = pFormatetc;
				adviseEntry.advf = advf;
				adviseEntry.sink = adviseSink;
				num = this.nextConnectionId;
				this.nextConnectionId = num + 1;
				adviseEntry.connectionToken = num;
				QDataObject.AdviseEntry adviseEntry2 = adviseEntry;
				this.connections[adviseEntry2.connectionToken] = adviseEntry2;
				connection = adviseEntry2.connectionToken;
				QDataObject.DataEntry dataEntry;
				if (advf.HasFlag(ADVF.ADVF_PRIMEFIRST) && this.TryGetCompatibleDataEntry(pFormatetc, out dataEntry))
				{
					this.RaiseDataChanged(adviseEntry2, dataEntry);
				}
				num = 0;
			}
			return num;
		}

		public void DUnadvise(int connection)
		{
			object obj = this.syncObject;
			lock (obj)
			{
				this.connections.Remove(connection);
			}
		}

		static STGMEDIUM CopyMedium(ref STGMEDIUM mediumSource)
		{
			STGMEDIUM result = default(STGMEDIUM);
			int num = PInvoke.CopyStgMedium(ref mediumSource, ref result);
			if (num != 0)
			{
				throw Marshal.GetExceptionForHR(num);
			}
			return result;
		}

		static bool IsFormatCompatible(ref FORMATETC format1, ref FORMATETC format2)
		{
			return (format1.tymed & format2.tymed) != TYMED.TYMED_NULL && format1.dwAspect == format2.dwAspect && format1.cfFormat == format2.cfFormat;
		}

		bool TryGetCompatibleDataEntry(FORMATETC format, out QDataObject.DataEntry dataEntry)
		{
			foreach (QDataObject.DataEntry dataEntry2 in this.storage)
			{
				if (QDataObject.IsFormatCompatible(ref format, ref dataEntry2.format))
				{
					dataEntry = dataEntry2;
					return true;
				}
			}
			dataEntry = null;
			return false;
		}

		void RaiseDataChanged(QDataObject.AdviseEntry adviseEntry, QDataObject.DataEntry dataEntry)
		{
			FORMATETC format = dataEntry.format;
			STGMEDIUM stgmedium;
			if (adviseEntry.advf.HasFlag(ADVF.ADVF_NODATA))
			{
				stgmedium = default(STGMEDIUM);
			}
			else
			{
				stgmedium = dataEntry.medium;
			}
			adviseEntry.sink.OnDataChange(ref format, ref stgmedium);
			if (adviseEntry.advf.HasFlag(ADVF.ADVF_ONLYONCE))
			{
				this.connections.Remove(adviseEntry.connectionToken);
			}
		}

		void RaiseDataChanged(QDataObject.DataEntry dataEntry)
		{
			foreach (QDataObject.AdviseEntry adviseEntry in this.connections.Values.ToArray<QDataObject.AdviseEntry>())
			{
				if (QDataObject.IsFormatCompatible(ref adviseEntry.format, ref dataEntry.format))
				{
					this.RaiseDataChanged(adviseEntry, dataEntry);
				}
			}
		}

		IList<QDataObject.DataEntry> storage = new List<QDataObject.DataEntry>();

		int nextConnectionId = 1;

		IDictionary<int, QDataObject.AdviseEntry> connections = new Dictionary<int, QDataObject.AdviseEntry>();

		const ADVF ADVF_ALLOWED = ADVF.ADVF_NODATA | ADVF.ADVF_PRIMEFIRST | ADVF.ADVF_ONLYONCE;

		object syncObject = new object();

		const int OLE_E_ADVISENOTSUPPORTED = -2147221501;

		const int DV_E_FORMATETC = -2147221404;

		const int DV_E_TYMED = -2147221399;

		const int DV_E_CLIPFORMAT = -2147221398;

		const int DV_E_DVASPECT = -2147221397;

		class DataEntry
		{
			public FORMATETC format;

			public STGMEDIUM medium;
		}

		class AdviseEntry
		{
			public FORMATETC format;

			public ADVF advf;

			public IAdviseSink sink;

			public int connectionToken;
		}

		class EnumFORMATETC : IEnumFORMATETC
		{
			internal EnumFORMATETC(IList<QDataObject.DataEntry> storage)
			{
				this.formats = (from entry in storage
				select entry.format).ToArray<FORMATETC>();
			}

			EnumFORMATETC(FORMATETC[] formats)
			{
				this.formats = new FORMATETC[formats.Length];
				formats.CopyTo(this.formats, 0);
			}

			public void Clone(out IEnumFORMATETC newEnum)
			{
				newEnum = new QDataObject.EnumFORMATETC(this.formats)
				{
					currentIndex = this.currentIndex
				};
			}

			public int Next(int celt, FORMATETC[] rgelt, int[] pceltFetched)
			{
				if (pceltFetched != null && pceltFetched.Length != 0)
				{
					pceltFetched[0] = 0;
				}
				int num = celt;
				if (celt <= 0 || rgelt == null || this.currentIndex >= this.formats.Length)
				{
					return 1;
				}
				if ((pceltFetched == null || pceltFetched.Length < 1) && celt != 1)
				{
					return 1;
				}
				if (rgelt.Length < celt)
				{
					throw new ArgumentException("The number of elements in the return array is less than the number of elements requested");
				}
				int num2 = 0;
				while (this.currentIndex < this.formats.Length && num > 0)
				{
					rgelt[num2] = this.formats[this.currentIndex];
					num2++;
					num--;
					this.currentIndex++;
				}
				if (pceltFetched != null && pceltFetched.Length != 0)
				{
					pceltFetched[0] = celt - num;
				}
				if (num != 0)
				{
					return 1;
				}
				return 0;
			}

			public int Reset()
			{
				this.currentIndex = 0;
				return 0;
			}

			public int Skip(int celt)
			{
				if (this.currentIndex + celt > this.formats.Length)
				{
					return 1;
				}
				this.currentIndex += celt;
				return 0;
			}

			FORMATETC[] formats;

			int currentIndex;
		}
	}
}
