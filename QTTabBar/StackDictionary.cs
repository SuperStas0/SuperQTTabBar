using System;
using System.Collections.Generic;

namespace QTTabBarLib
{
	sealed class StackDictionary<S, T>
	{
		public StackDictionary()
		{
			this.lstKeys = new List<S>();
			this.dictionary = new Dictionary<S, T>();
		}

		public void Push(S key, T value)
		{
			this.lstKeys.Remove(key);
			this.lstKeys.Add(key);
			this.dictionary[key] = value;
		}

		public T Pop()
		{
			S s;
			return this.popPeekInternal(true, out s);
		}

		public T Pop(out S key)
		{
			return this.popPeekInternal(true, out key);
		}

		public bool Remove(S key)
		{
			this.lstKeys.Remove(key);
			return this.dictionary.Remove(key);
		}

		public T Peek()
		{
			S s;
			return this.popPeekInternal(false, out s);
		}

		public T Peek(out S key)
		{
			return this.popPeekInternal(false, out key);
		}

		public bool TryGetValue(S key, out T value)
		{
			return this.dictionary.TryGetValue(key, out value);
		}

		T popPeekInternal(bool fPop, out S lastKey)
		{
			if (this.lstKeys.Count == 0)
			{
				throw new InvalidOperationException("This StackDictionary is empty.");
			}
			lastKey = this.lstKeys[this.lstKeys.Count - 1];
			T result = this.dictionary[lastKey];
			if (fPop)
			{
				this.lstKeys.RemoveAt(this.lstKeys.Count - 1);
				this.dictionary.Remove(lastKey);
			}
			return result;
		}

		public int Count
		{
			get
			{
				return this.lstKeys.Count;
			}
		}

		public ICollection<S> Keys
		{
			get
			{
				return this.dictionary.Keys;
			}
		}

		public ICollection<T> Values
		{
			get
			{
				return this.dictionary.Values;
			}
		}

		IList<S> lstKeys;

		IDictionary<S, T> dictionary;
	}
}
