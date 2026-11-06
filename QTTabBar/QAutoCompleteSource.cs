using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Microsoft.Win32;

namespace QTTabBarLib
{
	sealed class QAutoCompleteSource : AutoCompleteStringCollection
	{
		public event EventHandler Saved;

		public QAutoCompleteSource(string keyName, int maxItem)
		{
			this.keyName = keyName;
			this.maxItem = maxItem;
			this.Load();
			base.CollectionChanged += this.QAutoCompleteSource_CollectionChanged;
		}

		void QAutoCompleteSource_CollectionChanged(object sender, CollectionChangeEventArgs e)
		{
			if (!this.fChangingInternally)
			{
				if (this.maxItem > 0 && this.maxItem < base.Count)
				{
					this.fChangingInternally = true;
					try
					{
						while (this.maxItem < base.Count)
						{
							base.RemoveAt(0);
						}
					}
					finally
					{
						this.fChangingInternally = false;
					}
				}
				this.Save();
			}
		}

		public void Load()
		{
			this.fChangingInternally = true;
			try
			{
				base.Clear();
				using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\AutoCompleteSource\\" + this.keyName, false, false))
				{
					if (registryKey != null)
					{
						int num = 0;
						foreach (string name in registryKey.GetValueNames())
						{
							if (this.maxItem > 0 && ++num > this.maxItem)
							{
								break;
							}
							string value = registryKey.GetValue(name) as string;
							if (!string.IsNullOrEmpty(value))
							{
								base.Add(value);
							}
						}
					}
				}
			}
			finally
			{
				this.fChangingInternally = false;
			}
		}

		public void Save()
		{
			using (RegistryKey registryKey = RegistryUtil.OpenUserRoot("Volatile\\AutoCompleteSource\\" + this.keyName, true, true))
			{
				if (registryKey != null)
				{
					registryKey.DeleteAllValues();
					List<string> list = new List<string>();
					int num = 0;
					foreach (object obj in this)
					{
						string text = (string)obj;
						if (!list.Contains(text))
						{
							list.Add(text);
							registryKey.SetValue(num++.ToString(), PathString.LimitLength(text, 5120));
						}
					}
					if (this.Saved != null)
					{
						this.Saved(this, EventArgs.Empty);
					}
				}
			}
		}

		public string[] ToArray()
		{
			string[] array = new string[base.Count];
			for (int i = 0; i < base.Count; i++)
			{
				array[i] = base[i];
			}
			return array;
		}

		public List<string> ToList()
		{
			List<string> list = new List<string>();
			for (int i = 0; i < base.Count; i++)
			{
				list.Add(base[i]);
			}
			return list;
		}

		string keyName;

		int maxItem;

		bool fChangingInternally;
	}
}
