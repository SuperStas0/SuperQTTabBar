using System;
using System.Xml.Linq;
using Microsoft.Win32;

namespace QTTabBarLib
{
	sealed class PersistenceWriter
	{
		public PersistenceWriter(XElement root)
		{
			this.root = root;
		}

		public PersistenceWriter(RegistryKey rk)
		{
			this.rk = rk;
		}

		public void Write(string name, int value)
		{
			if (this.rk != null)
			{
				this.rk.SetValue(name, value);
				return;
			}
			this.root.Add(new XElement(name, value));
		}

		public void Write(string name, string value)
		{
			if (this.rk != null)
			{
				this.rk.SetValue(name, value ?? string.Empty);
				return;
			}
			this.root.Add(new XElement(name, value));
		}

		public void Write(string name, byte[] value)
		{
			if (this.rk != null)
			{
				this.rk.SetValue(name, value ?? new byte[0]);
				return;
			}
			this.root.Add(new XElement(name, PersistenceWriter.ByteArrayToString(value)));
		}

		public static string ByteArrayToString(byte[] buffer)
		{
			string text = string.Empty;
			if (buffer != null)
			{
				foreach (byte b in buffer)
				{
					text += b.ToString("X2");
				}
			}
			return text;
		}

		XElement root;

		RegistryKey rk;
	}
}
