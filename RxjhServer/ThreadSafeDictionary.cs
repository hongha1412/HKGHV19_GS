using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace RxjhServer
{
	[Serializable]
	public class ThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, IThreadSafeDictionary<TKey, TValue>, IDisposable
	{
		private IDictionary<TKey, TValue> dict = new Dictionary<TKey, TValue>();

		[NonSerialized]
		private ReaderWriterLockSlim dictionaryLock = Locks.GetLockInstance(LockRecursionPolicy.NoRecursion);

		public virtual TValue this[TKey gparam_0]
		{
			get
			{
				ReadOnlyLock readOnlyLock;
				readOnlyLock = new ReadOnlyLock(dictionaryLock);
				try
				{
					return dict[gparam_0];
				}
				finally
				{
					int num;
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						case 0:
							((IDisposable)readOnlyLock).Dispose();
							num = 1;
							continue;
						default:
							if (readOnlyLock != null)
							{
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
			set
			{
				WriteLock writeLock;
				writeLock = new WriteLock(dictionaryLock);
				try
				{
					dict[gparam_0] = value;
				}
				finally
				{
					int num;
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						case 0:
							((IDisposable)writeLock).Dispose();
							num = 1;
							continue;
						default:
							if (writeLock != null)
							{
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
		}

		public virtual ICollection<TKey> Keys
		{
			get
			{
				ReadOnlyLock readOnlyLock;
				readOnlyLock = new ReadOnlyLock(dictionaryLock);
				try
				{
					return new List<TKey>(dict.Keys);
				}
				finally
				{
					int num;
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							break;
						case 0:
							((IDisposable)readOnlyLock).Dispose();
							num = 1;
							continue;
						default:
							if (readOnlyLock != null)
							{
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
		}

		public virtual ICollection<TValue> Values
		{
			get
			{
				ReadOnlyLock readOnlyLock;
				readOnlyLock = new ReadOnlyLock(dictionaryLock);
				try
				{
					return new List<TValue>(dict.Values);
				}
				finally
				{
					int num;
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							break;
						case 1:
							((IDisposable)readOnlyLock).Dispose();
							num = 2;
							continue;
						default:
							if (readOnlyLock != null)
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
		}

		public virtual int Count
		{
			get
			{
				ReadOnlyLock readOnlyLock;
				readOnlyLock = new ReadOnlyLock(dictionaryLock);
				try
				{
					return dict.Count;
				}
				finally
				{
					int num;
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							break;
						case 1:
							((IDisposable)readOnlyLock).Dispose();
							num = 2;
							continue;
						default:
							if (readOnlyLock != null)
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
		}

		public virtual bool IsReadOnly
		{
			get
			{
				ReadOnlyLock readOnlyLock;
				readOnlyLock = new ReadOnlyLock(dictionaryLock);
				try
				{
					return dict.IsReadOnly;
				}
				finally
				{
					int num;
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							break;
						case 1:
							((IDisposable)readOnlyLock).Dispose();
							num = 2;
							continue;
						default:
							if (readOnlyLock != null)
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
		}

		public void Dispose()
		{
			if (dictionaryLock != null)
			{
				dictionaryLock.Dispose();
				dictionaryLock = null;
			}
			if (dict != null)
			{
				dict.Clear();
				dict = null;
			}
		}

		public void RemoveSafe(TKey gparam_0)
		{
			ReadLock readLock;
			readLock = new ReadLock(dictionaryLock);
			try
			{
				int num;
				num = 1;
				WriteLock writeLock;
				writeLock = null;
				int num2;
				num2 = 1;
				while (true)
				{
					switch ((!dict.ContainsKey(gparam_0)) ? 3 : 0)
					{
					case 3:
						return;
					case 0:
						writeLock = new WriteLock(dictionaryLock);
						num = 2;
						num2 = 2;
						break;
					default:
						continue;
					case 2:
						break;
					}
					break;
				}
				try
				{
					dict.Remove(gparam_0);
				}
				finally
				{
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							break;
						case 1:
							((IDisposable)writeLock).Dispose();
							num = 2;
							continue;
						default:
							if (writeLock != null)
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
			finally
			{
				int num3;
				num3 = 0;
				while (true)
				{
					switch (num3)
					{
					case 2:
						break;
					case 1:
						((IDisposable)readLock).Dispose();
						num3 = 2;
						continue;
					default:
						if (readLock != null)
						{
							num3 = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public void MergeSafe(TKey gparam_0, TValue newValue)
		{
			WriteLock writeLock;
			writeLock = new WriteLock(dictionaryLock);
			try
			{
				if (dict.ContainsKey(gparam_0))
				{
					dict.Remove(gparam_0);
				}
				dict.Add(gparam_0, newValue);
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						break;
					case 0:
						((IDisposable)writeLock).Dispose();
						num = 1;
						continue;
					default:
						if (writeLock != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public virtual bool Remove(TKey gparam_0)
		{
			WriteLock writeLock;
			writeLock = new WriteLock(dictionaryLock);
			try
			{
				return dict.Remove(gparam_0);
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						break;
					case 0:
						((IDisposable)writeLock).Dispose();
						num = 1;
						continue;
					default:
						if (writeLock != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public virtual bool ContainsKey(TKey gparam_0)
		{
			ReadOnlyLock readOnlyLock;
			readOnlyLock = new ReadOnlyLock(dictionaryLock);
			try
			{
				return dict.ContainsKey(gparam_0);
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						break;
					case 0:
						((IDisposable)readOnlyLock).Dispose();
						num = 1;
						continue;
					default:
						if (readOnlyLock != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public virtual bool TryGetValue(TKey gparam_0, out TValue value)
		{
			ReadOnlyLock readOnlyLock;
			readOnlyLock = new ReadOnlyLock(dictionaryLock);
			try
			{
				return dict.TryGetValue(gparam_0, out value);
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						break;
					case 0:
						((IDisposable)readOnlyLock).Dispose();
						num = 1;
						continue;
					default:
						if (readOnlyLock != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}

		public virtual void Clear()
		{
			WriteLock writeLock;
			writeLock = new WriteLock(dictionaryLock);
			try
			{
				dict.Clear();
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (writeLock != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)writeLock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public virtual bool Contains(KeyValuePair<TKey, TValue> item)
		{
			ReadOnlyLock readOnlyLock;
			readOnlyLock = new ReadOnlyLock(dictionaryLock);
			try
			{
				return dict.Contains(item);
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (readOnlyLock != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)readOnlyLock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public virtual void Add(KeyValuePair<TKey, TValue> item)
		{
			WriteLock writeLock;
			writeLock = new WriteLock(dictionaryLock);
			try
			{
				dict.Add(item);
			}
			finally
			{
				int num;
				num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						break;
					default:
						if (writeLock != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						((IDisposable)writeLock).Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		public virtual void Add(TKey gparam_0, TValue value)
		{
			WriteLock writeLock;
			writeLock = new WriteLock(dictionaryLock);
			try
			{
				dict.Add(gparam_0, value);
			}
			finally
			{
				int num;
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						break;
					default:
						if (writeLock != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)writeLock).Dispose();
						num = 1;
						continue;
					}
					break;
				}
			}
		}

		public virtual bool Remove(KeyValuePair<TKey, TValue> item)
		{
			WriteLock writeLock;
			writeLock = new WriteLock(dictionaryLock);
			try
			{
				return dict.Remove(item);
			}
			finally
			{
				int num;
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						break;
					default:
						if (writeLock != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)writeLock).Dispose();
						num = 1;
						continue;
					}
					break;
				}
			}
		}

		public virtual void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			ReadOnlyLock readOnlyLock;
			readOnlyLock = new ReadOnlyLock(dictionaryLock);
			try
			{
				dict.CopyTo(array, arrayIndex);
			}
			finally
			{
				int num;
				num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						break;
					default:
						if (readOnlyLock != null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						((IDisposable)readOnlyLock).Dispose();
						num = 1;
						continue;
					}
					break;
				}
			}
		}

		public virtual IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			throw new NotSupportedException("Cannot enumerate a threadsafe dictionary.  Instead, enumerate the keys or values collection");
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotSupportedException("Cannot enumerate a threadsafe dictionary.  Instead, enumerate the keys or values collection");
		}
	}
}
