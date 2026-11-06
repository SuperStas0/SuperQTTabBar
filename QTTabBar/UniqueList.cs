using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace QTTabBarLib
{
	sealed class UniqueList<T> : Collection<T>
	{
		public UniqueList()
		{
			this.maxCapacity = 16;
		}

		public UniqueList(IEqualityComparer<T> equalityComparer, int maxCapacity)
		{
			this.equalityComparer = equalityComparer;
			this.maxCapacity = maxCapacity;
			if (maxCapacity <= 0)
			{
				this.fNoLimit = true;
			}
		}

		public UniqueList(UniqueList<T> ul)
		{
			this.equalityComparer = ul.equalityComparer;
			this.fNoLimit = ul.fNoLimit;
			this.maxCapacity = ul.maxCapacity;
			foreach (T item in ul)
			{
				base.Add(item);
			}
		}

		protected override void InsertItem(int index, T item)
		{
			int num = this.ensureUnique(item);
			if (num != -1 && num < index)
			{
				index--;
			}
			base.InsertItem(index, item);
			this.ensureCount();
			this.fIsDirty = true;
		}

		public void AddRange(IEnumerable<T> items)
		{
			foreach (T item in items)
			{
				base.Add(item);
			}
		}

		public new bool Remove(T item)
		{
			IEqualityComparer<T> equalityComparer;
			if (this.equalityComparer == null)
			{
				IEqualityComparer<T> @default = EqualityComparer<T>.Default;
				equalityComparer = @default;
			}
			else
			{
				equalityComparer = this.equalityComparer;
			}
			IEqualityComparer<T> equalityComparer2 = equalityComparer;
			for (int i = 0; i < base.Count; i++)
			{
				if (equalityComparer2.Equals(item, base[i]))
				{
					base.RemoveItem(i);
					this.fIsDirty = true;
					return true;
				}
			}
			return false;
		}

		protected override void ClearItems()
		{
			if (base.Items.Count > 0)
			{
				this.fIsDirty = true;
			}
			base.ClearItems();
		}

		public new T this[int index]
		{
			get
			{
				return base[index];
			}
		}

		public T[] ToArray()
		{
			T[] array = new T[base.Count];
			for (int i = 0; i < base.Count; i++)
			{
				array[i] = base[i];
			}
			return array;
		}

		public int MaxCapacity
		{
			get
			{
				return this.maxCapacity;
			}
			set
			{
				int num = Math.Max(1, value);
				if (num < this.maxCapacity)
				{
					this.fIsDirty = true;
				}
				this.maxCapacity = num;
				this.ensureCount();
			}
		}

		public IEqualityComparer<T> Comparer
		{
			get
			{
				return this.equalityComparer;
			}
			set
			{
				this.equalityComparer = value;
			}
		}

		public bool NoLimit
		{
			get
			{
				return this.fNoLimit;
			}
			set
			{
				this.fNoLimit = value;
			}
		}

		public bool NoUnique { get; set; }

		public bool IsDirty
		{
			get
			{
				return this.fIsDirty;
			}
			set
			{
				this.fIsDirty = value;
			}
		}

		int ensureUnique(T item)
		{
			if (!this.NoUnique)
			{
				IEqualityComparer<T> equalityComparer;
				if (this.equalityComparer == null)
				{
					IEqualityComparer<T> @default = EqualityComparer<T>.Default;
					equalityComparer = @default;
				}
				else
				{
					equalityComparer = this.equalityComparer;
				}
				IEqualityComparer<T> equalityComparer2 = equalityComparer;
				for (int i = 0; i < base.Count; i++)
				{
					if (equalityComparer2.Equals(item, base[i]))
					{
						this.RemoveItem(i);
						return i;
					}
				}
			}
			return -1;
		}

		void ensureCount()
		{
			if (!this.fNoLimit)
			{
				while (base.Count > this.maxCapacity)
				{
					this.RemoveItem(0);
				}
			}
		}

		bool fNoLimit;

		int maxCapacity;

		IEqualityComparer<T> equalityComparer;

		volatile bool fIsDirty;
	}
}
