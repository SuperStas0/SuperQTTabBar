using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using Microsoft.Win32;

namespace QTTabBarLib
{
	sealed class PersistenceReader
	{
		public PersistenceReader(XElement root)
		{
			this.root = root;
		}

		public PersistenceReader(RegistryKey rk)
		{
			this.rk = rk;
		}

		public int Read(string name, int defaultValue)
		{
			if (this.rk != null)
			{
				return RegistryUtil.GetValueSafe<int>(this.rk, name, defaultValue);
			}
			if (this.root != null)
			{
				XElement xelement = this.root.Element(name);
				if (xelement != null)
				{
					try
					{
						return (int)xelement;
					}
					catch
					{
					}
					return defaultValue;
				}
			}
			return defaultValue;
		}

		public string Read(string name, string defaultValue)
		{
			if (this.rk != null)
			{
				return RegistryUtil.GetValueSafe<string>(this.rk, name, defaultValue);
			}
			if (this.root != null)
			{
				XElement xelement = this.root.Element(name);
				if (xelement != null)
				{
					try
					{
						return xelement.Value ?? defaultValue;
					}
					catch
					{
					}
					return defaultValue;
				}
			}
			return defaultValue;
		}

		public byte[] Read(string name, byte[] defaultValue)
		{
			if (this.rk != null)
			{
				return (this.rk.GetValue(name, defaultValue) as byte[]) ?? defaultValue;
			}
			if (this.root != null)
			{
				XElement xelement = this.root.Element(name);
				if (xelement != null)
				{
					try
					{
						return PersistenceReader.ParseByteArray(xelement.Value);
					}
					catch
					{
					}
					return defaultValue;
				}
			}
			return defaultValue;
		}

		public static byte[] ParseByteArray(string str)
		{
			try
			{
				if (str != null)
				{
					List<byte> list = new List<byte>();
					for (int i = 0; i < str.Length; i += 2)
					{
						list.Add(byte.Parse(str.Substring(i, 2), NumberStyles.AllowHexSpecifier));
					}
					return list.ToArray();
				}
			}
			catch
			{
			}
			return null;
		}

		public static byte[] ParseByteArray(string str, int maxLen)
		{
			try
			{
				List<byte> list = new List<byte>();
				for (int i = 0; i < str.Length; i += 2)
				{
					list.Add(byte.Parse(str.Substring(i, 2), NumberStyles.AllowHexSpecifier));
				}
				if (list.Count <= maxLen)
				{
					return list.ToArray();
				}
			}
			catch
			{
			}
			return null;
		}

		XElement root;

		RegistryKey rk;
	}
}
