using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using QTTabBarLib.Interop;

namespace QTTabBarLib
{
	sealed class LogData : IEquatable<LogData>
	{
		public LogData(byte[] idl)
		{
			this.idl = idl;
		}

		public LogData(byte[] idl, string path)
		{
			this.idl = idl;
			this.path = path;
		}

		public bool Equals(LogData other)
		{
			if (other == null)
			{
				return false;
			}
			if (this == other)
			{
				return true;
			}
			if (this.idl == null)
			{
				return other.idl == null;
			}
			if (other.idl == null)
			{
				return this.idl == null;
			}
			if (this.idl.Length == other.idl.Length)
			{
				bool flag = true;
				for (int i = 0; i < this.idl.Length; i++)
				{
					if (this.idl[i] != other.idl[i])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return true;
				}
			}
			return ShellMethods.CompareIDs(this.idl, other.idl, null) == 0;
		}

		public LogData Clone()
		{
			return new LogData(this.idl, this.path);
		}

		public string Path
		{
			get
			{
				return this.path;
			}
		}

		public byte[] IDL
		{
			get
			{
				return this.idl;
			}
		}

		public bool IsEmpty
		{
			get
			{
				return string.IsNullOrEmpty(this.path) && ShellMethods.IsIDLNullOrEmpty(this.idl);
			}
		}

		public string EnsurePath()
		{
			if (string.IsNullOrEmpty(this.path) && !this.pathResolved)
			{
				if (ShellMethods.IsIDLNullOrEmpty(this.idl))
				{
					return string.Empty;
				}
				using (ShellItem shellItem = new ShellItem(this.idl, false))
				{
					if (shellItem.HasPath)
					{
						this.path = shellItem.Path;
					}
					else
					{
						this.path = string.Empty;
					}
				}
				this.pathResolved = true;
			}
			return this.path;
		}

		public List<byte[]> SelectedItems
		{
			get
			{
				return this.lstSelectedItemIDLs;
			}
			set
			{
				this.lstSelectedItemIDLs = value;
			}
		}

		public byte[] FocusedItem
		{
			get
			{
				return this.focusedItemIDL;
			}
			set
			{
				this.focusedItemIDL = value;
			}
		}

		public ItemIDList SelectionMark { get; set; }

		public void Rename(byte[] idl)
		{
			this.idl = idl;
			this.path = null;
			this.pathResolved = false;
			this.lstSelectedItemIDLs = null;
			this.focusedItemIDL = null;
		}

		public bool Active { get; set; }

		public string SearchString { get; set; }

		public ItemIDList SearchLocation { get; set; }

		public DateTime DateTime { get; set; }

		public byte[] Serialize()
		{
			if (!ShellMethods.IsIDLNullOrEmpty(this.idl))
			{
				List<byte> list = new List<byte>();
				list.AddRange(new byte[4]);
				list.AddRange(new byte[4]);
				list.AddRange(new byte[4]);
				list.AddRange(new byte[4]);
				list.AddRange(this.idl);
				int num = 0;
				if (this.lstSelectedItemIDLs != null)
				{
					foreach (byte[] collection in this.lstSelectedItemIDLs)
					{
						if (!ShellMethods.IsIDLNullOrEmpty(collection))
						{
							list.AddRange(collection);
							num++;
						}
					}
				}
				if (!ShellMethods.IsIDLNullOrEmpty(this.focusedItemIDL))
				{
					list.AddRange(this.focusedItemIDL);
				}
				byte[] bytes = BitConverter.GetBytes(list.Count);
				for (int i = 0; i < 4; i++)
				{
					list[i] = bytes[i];
				}
				if (num > 0)
				{
					byte[] bytes2 = BitConverter.GetBytes(num);
					for (int j = 0; j < 4; j++)
					{
						list[j + 4] = bytes2[j];
					}
				}
				return list.ToArray();
			}
			return null;
		}

		public static LogData Deserialize(IntPtr p, out int size)
		{
			size = Marshal.ReadInt32(p);
			int num = Marshal.ReadInt32(p + 4);
			int num2 = 16;
			byte[] idldata = ShellMethods.GetIDLData(p + num2);
			if (!ShellMethods.IsIDLNullOrEmpty(idldata))
			{
				num2 += idldata.Length;
				LogData logData = new LogData(idldata);
				if (num > 0 && num2 < size)
				{
					List<byte[]> list = new List<byte[]>();
					for (int i = 0; i < num; i++)
					{
						if (num2 >= size)
						{
							list = null;
							break;
						}
						byte[] idldata2 = ShellMethods.GetIDLData(p + num2);
						if (ShellMethods.IsIDLNullOrEmpty(idldata2))
						{
							list = null;
							break;
						}
						num2 += idldata2.Length;
						list.Add(idldata2);
					}
					if (list != null)
					{
						logData.lstSelectedItemIDLs = list;
						if (num2 + 2 < size)
						{
							int num3 = PInvoke.ILGetSize(p + num2);
							if (num3 > 1)
							{
								logData.focusedItemIDL = ShellMethods.GetIDLData(p + num2);
								num2 += num3;
							}
						}
					}
				}
				return logData;
			}
			return null;
		}

		string path;

		bool pathResolved;

		byte[] idl;

		List<byte[]> lstSelectedItemIDLs;

		byte[] focusedItemIDL;

		public static LogData Empty = new LogData(null);

		const int dataOffset = 16;
	}
}
