using System;
using System.Collections.Generic;

namespace Assets
{
	public class SimplePool<T> : SimplePool where T : class, new()
	{
		private static readonly Type m_poolType;

		private Action<T> m_ReturningAction;

		public int count;

		private Queue<T> m_pool = new Queue<T>();

		private HashSet<T> m_contenidos = new HashSet<T>();

		protected sealed override Type type => m_poolType;

		public event Action<SimplePool<T>, T> itemCreated;

		public event Action<SimplePool<T>, T> itemReturning;

		public event Action<SimplePool<T>, T> itemReturned;

		static SimplePool()
		{
			m_poolType = typeof(T);
		}

		public SimplePool()
		{
		}

		public SimplePool(Action<T> ReturningAction)
		{
			m_ReturningAction = ReturningAction;
		}

		public virtual T GetItem()
		{
			if (m_pool.Count == 0)
			{
				T val = new T();
				this.itemCreated?.Invoke(this, val);
				return val;
			}
			T val2 = m_pool.Dequeue();
			m_contenidos.Remove(val2);
			count = m_pool.Count;
			return val2;
		}

		public void ReturnItem(T item)
		{
			if (item != null)
			{
				this.itemReturning?.Invoke(this, item);
				ReturningItem(item);
				m_ReturningAction?.Invoke(item);
				if (m_contenidos.Add(item))
				{
					m_pool.Enqueue(item);
				}
				count = m_pool.Count;
				ReturnedItem(item);
				this.itemReturned?.Invoke(this, item);
			}
		}

		protected virtual void ReturningItem(T item)
		{
		}

		protected virtual void ReturnedItem(T item)
		{
		}
	}
	public abstract class SimplePool
	{
		private Guid m_id;

		private long m_deuda;

		private long m_deudaADeclarar = 100L;

		protected abstract Type type { get; }

		public SimplePool()
		{
		}

		public void IncrementarDeudaBy(long times)
		{
			m_deudaADeclarar *= times;
		}

		public void ignorarDeduda(long cantidad)
		{
			m_deuda -= cantidad;
		}

		protected void OnGetItem(object item)
		{
		}

		protected void OnReturnItem(object item)
		{
		}
	}
}
