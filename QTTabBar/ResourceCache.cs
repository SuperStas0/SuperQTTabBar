using System;
using System.Collections.Generic;
using System.Linq;

namespace QTTabBarLib
{
	sealed class ResourceCache<TKey, TResource> : IDisposable where TResource : IDisposable
	{
		public ResourceCache(Func<TKey, TResource> creator, bool fAllowNull = true)
		{
			this.creator = creator;
			this.AllowNull = fAllowNull;
		}

		public ResourceCache(Func<TKey, float, TResource> creator, bool fAllowNull = true)
		{
			this.creatorWithScaling = creator;
			this.AllowNull = fAllowNull;
		}

		public TResource this[TKey key]
		{
			get
			{
				if (this.creator == null)
				{
					throw new InvalidOperationException("Creator delegation is null.");
				}
				object obj = this.syncObj;
				TResource result;
				lock (obj)
				{
					TResource tresource;
					if (!this.dic.TryGetValue(key, out tresource))
					{
						tresource = this.creator(key);
						if (tresource != null || this.AllowNull)
						{
							this.dic[key] = tresource;
						}
					}
					result = tresource;
				}
				return result;
			}
		}

		public TResource this[TKey key, float scaling]
		{
			get
			{
				if (this.creatorWithScaling == null)
				{
					throw new InvalidOperationException("Creator delegation is null. (scaling)");
				}
				object obj = this.syncObj;
				TResource result;
				lock (obj)
				{
					Tuple<TKey, float> key2 = Tuple.Create<TKey, float>(key, scaling);
					TResource tresource;
					if (!this.dicScaled.TryGetValue(key2, out tresource))
					{
						tresource = this.creatorWithScaling(key, scaling);
						if (tresource != null || this.AllowNull)
						{
							this.dicScaled[key2] = tresource;
						}
					}
					result = tresource;
				}
				return result;
			}
		}

		public void RemoveByKey(Predicate<TKey> predicate)
		{
			object obj = this.syncObj;
			lock (obj)
			{
				foreach (TKey tkey in this.dic.Keys.ToArray<TKey>())
				{
					if (predicate(tkey))
					{
						TResource tresource = this.dic[tkey];
						if (tresource != null)
						{
							tresource.Dispose();
						}
						this.dic.Remove(tkey);
					}
				}
			}
		}

		public void RemoveByKey(Predicate<Tuple<TKey, float>> predicate)
		{
			object obj = this.syncObj;
			lock (obj)
			{
				foreach (Tuple<TKey, float> tuple in this.dicScaled.Keys.ToArray<Tuple<TKey, float>>())
				{
					if (predicate(tuple))
					{
						TResource tresource = this.dicScaled[tuple];
						if (tresource != null)
						{
							tresource.Dispose();
						}
						this.dicScaled.Remove(tuple);
					}
				}
			}
		}

		public void Dispose()
		{
			if (!this.disposed)
			{
				this.Clear();
				this.creator = null;
				this.creatorWithScaling = null;
				this.disposed = true;
			}
		}

		public void Clear()
		{
			object obj = this.syncObj;
			lock (obj)
			{
				foreach (TResource tresource in this.dic.Values)
				{
					if (tresource != null)
					{
						tresource.Dispose();
					}
				}
				this.dic.Clear();
				foreach (TResource tresource2 in this.dicScaled.Values)
				{
					if (tresource2 != null)
					{
						tresource2.Dispose();
					}
				}
				this.dicScaled.Clear();
			}
		}

		public bool AllowNull { get; set; }

		Func<TKey, TResource> creator;

		Func<TKey, float, TResource> creatorWithScaling;

		bool disposed;

		Dictionary<TKey, TResource> dic = new Dictionary<TKey, TResource>();

		Dictionary<Tuple<TKey, float>, TResource> dicScaled = new Dictionary<Tuple<TKey, float>, TResource>();

		object syncObj = new object();
	}
}
