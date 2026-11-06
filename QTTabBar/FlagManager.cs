using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace QTTabBarLib
{
	sealed class FlagManager
	{
		public bool GetFlag(object key)
		{
			bool result = true;
			bool flag;
			if (this.dic.TryGetValue(key, out flag))
			{
				result = flag;
			}
			else
			{
				IComponent component = key as IComponent;
				if (component != null)
				{
					component.Disposed += this.KeyDisposed;
				}
			}
			this.dic[key] = false;
			return result;
		}

		public void SetFlag(object key)
		{
			if (!this.dic.ContainsKey(key))
			{
				IComponent component = key as IComponent;
				if (component != null)
				{
					component.Disposed += this.KeyDisposed;
				}
			}
			this.dic[key] = true;
		}

		public void SetFlags()
		{
			if (this.dic.Keys.Count > 0)
			{
				object[] array = new object[this.dic.Keys.Count];
				this.dic.Keys.CopyTo(array, 0);
				foreach (object key in array)
				{
					this.dic[key] = true;
				}
			}
		}

		public void Unset(object key)
		{
			this.GetFlag(key);
		}

		public bool Cleared
		{
			get
			{
				return this.dic.Values.All((bool val) => !val);
			}
		}

		public void Clear()
		{
			foreach (object obj in this.dic.Keys)
			{
				IComponent component = obj as IComponent;
				if (component != null)
				{
					component.Disposed -= this.KeyDisposed;
				}
			}
			this.dic.Clear();
		}

		void KeyDisposed(object sender, EventArgs e)
		{
			this.dic.Remove(sender);
		}

		Dictionary<object, bool> dic = new Dictionary<object, bool>();
	}
}
