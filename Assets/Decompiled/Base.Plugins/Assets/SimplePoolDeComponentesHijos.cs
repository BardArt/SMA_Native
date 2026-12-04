using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public class SimplePoolDeComponentesHijos<T> : SimplePool where T : Behaviour
	{
		private static readonly Type m_poolType;

		private Transform m_parent;

		private Action<T> m_InstantiatedAction;

		private Action<T> m_ClearingAction;

		public int count;

		private Queue<T> m_pool = new Queue<T>();

		private HashSet<T> m_contenidos = new HashSet<T>();

		private int m_total;

		protected sealed override Type type => m_poolType;

		public event Action<SimplePoolDeComponentesHijos<T>, T> itemCreated;

		public event Action<SimplePoolDeComponentesHijos<T>, T> itemReturning;

		public event Action<SimplePoolDeComponentesHijos<T>, T> itemReturned;

		static SimplePoolDeComponentesHijos()
		{
			m_poolType = typeof(T);
		}

		public SimplePoolDeComponentesHijos(Transform Parent)
		{
			m_parent = Parent;
		}

		public SimplePoolDeComponentesHijos(Transform Parent, Action<T> InstantiatedAction, Action<T> ClearingAction)
			: this(Parent)
		{
			m_InstantiatedAction = InstantiatedAction;
			m_ClearingAction = ClearingAction;
		}

		public virtual T GetItem()
		{
			if (m_pool.Count == 0)
			{
				m_total++;
				T val = m_parent.CreateChild(m_parent.parent.name + " " + m_total).gameObject.AddComponent<T>();
				this.itemCreated?.Invoke(this, val);
				m_InstantiatedAction?.Invoke(val);
				return val;
			}
			T val2 = m_pool.Dequeue();
			m_contenidos.Remove(val2);
			count = m_pool.Count;
			return val2;
		}

		public void ReturnItem(T item)
		{
			if (!(item == null))
			{
				this.itemReturning?.Invoke(this, item);
				ReturningItem(item);
				m_ClearingAction?.Invoke(item);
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

		public void Destroy()
		{
			foreach (T contenido in m_contenidos)
			{
				UnityEngine.Object.Destroy(contenido.gameObject);
			}
		}
	}
}
