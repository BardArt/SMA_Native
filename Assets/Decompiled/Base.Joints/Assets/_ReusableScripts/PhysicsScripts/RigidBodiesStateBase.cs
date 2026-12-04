using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public abstract class RigidBodiesStateBase<TColision, TData> : IState<TColision, TData, Rigidbody>, IState<TColision, TData> where TColision : ColisionBasicaV2, IClearable, new()
	{
		[ReadOnlyUI]
		[SerializeField]
		protected List<TColision> m_Collisions = new List<TColision>();

		protected HashSet<Rigidbody> m_rigidbodySet = new HashSet<Rigidbody>();

		public IReadOnlyList<TColision> collisions => m_Collisions;

		public int count => m_rigidbodySet.Count;

		public TColision Get(Rigidbody r)
		{
			if (r == null)
			{
				return null;
			}
			for (int i = 0; i < m_Collisions.Count; i++)
			{
				TColision val = m_Collisions[i];
				Rigidbody rigidbodyChocandonos = val.rigidbodyChocandonos;
				if (!(rigidbodyChocandonos == null) && rigidbodyChocandonos == r)
				{
					return val;
				}
			}
			throw new IndexOutOfRangeException();
		}

		public abstract TColision GetCollision(Rigidbody item);

		public abstract TColision GetFromData(TData data);

		public bool Contains(Rigidbody col)
		{
			if (col == null)
			{
				return false;
			}
			return m_rigidbodySet.Contains(col);
		}

		public abstract bool Contains(TData data);

		public bool Contains(TColision collision)
		{
			if (collision == null)
			{
				return false;
			}
			Rigidbody rigidbodyChocandonos = collision.rigidbodyChocandonos;
			if (rigidbodyChocandonos == null)
			{
				return false;
			}
			return m_rigidbodySet.Contains(rigidbodyChocandonos);
		}

		public bool RigidbodiesContains<T>(Func<T, bool> evaluator = null, bool buscarEnPadres = true) where T : Component
		{
			int num = m_Collisions.Count;
			for (int i = 0; i < num; i++)
			{
				Rigidbody rigidbodyChocandonos = m_Collisions[i].rigidbodyChocandonos;
				if (!(rigidbodyChocandonos == null))
				{
					T val = ((!buscarEnPadres) ? rigidbodyChocandonos.GetComponent<T>() : rigidbodyChocandonos.GetComponentInParent<T>());
					if (val != null && (evaluator == null || evaluator(val)))
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool RigidbodiesContains<T, Tp>(Func<T, Tp, bool> evaluator, Tp param, bool buscarEnPadres = true) where T : Component
		{
			int num = m_Collisions.Count;
			if (evaluator == null)
			{
				throw new ArgumentNullException("evaluator", "evaluator null reference.");
			}
			for (int i = 0; i < num; i++)
			{
				Rigidbody rigidbodyChocandonos = m_Collisions[i].rigidbodyChocandonos;
				if (!(rigidbodyChocandonos == null))
				{
					T val = ((!buscarEnPadres) ? rigidbodyChocandonos.GetComponent<T>() : rigidbodyChocandonos.GetComponentInParent<T>());
					if (val != null && evaluator(val, param))
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool ContainsEnColliders<T, Tp>(Func<T, Tp, bool> evaluator, Tp param, bool buscarEnPadres = true) where T : Component
		{
			int num = m_Collisions.Count;
			if (evaluator == null)
			{
				throw new ArgumentNullException("evaluator", "evaluator null reference.");
			}
			for (int i = 0; i < num; i++)
			{
				Collider colliderChocandonos = m_Collisions[i].colliderChocandonos;
				T val = ((!buscarEnPadres) ? colliderChocandonos.GetComponent<T>() : colliderChocandonos.GetComponentInParent<T>());
				if (val != null && evaluator(val, param))
				{
					return true;
				}
			}
			return false;
		}

		public void GetByEnColliders<T>(IList<T> result, bool buscarEnPadres = true, bool buscarEnRigids = false, IList<TColision> resultCollision = null)
		{
			int num = m_Collisions.Count;
			for (int i = 0; i < num; i++)
			{
				TColision val = m_Collisions[i];
				Component component = ((!buscarEnRigids) ? ((Component)val.colliderChocandonos) : ((Component)val.rigidbodyChocandonos));
				if (!(component == null))
				{
					T val2 = ((!buscarEnPadres) ? component.GetComponent<T>() : component.GetComponentInParent<T>());
					if (val2 != null)
					{
						resultCollision?.Add(val);
						result.Add(val2);
					}
				}
			}
		}

		public bool Add(TColision collision)
		{
			if (collision == null)
			{
				return false;
			}
			Rigidbody rigidbodyChocandonos = collision.rigidbodyChocandonos;
			if (rigidbodyChocandonos == null)
			{
				return false;
			}
			if (m_rigidbodySet.Add(rigidbodyChocandonos))
			{
				m_Collisions.Add(collision);
				return true;
			}
			return false;
		}

		public void RetornarAPool(SimplePoolDeClearables<TColision> pool)
		{
			for (int i = 0; i < m_Collisions.Count; i++)
			{
				pool.ReturnItem(m_Collisions[i]);
			}
		}

		public void Clear()
		{
			m_Collisions.Clear();
			m_rigidbodySet.Clear();
		}

		public void Copy(RigidBodiesStateBase<TColision, TData> other)
		{
			Clear();
			for (int i = 0; i < other.m_Collisions.Count; i++)
			{
				Add(other.m_Collisions[i]);
			}
		}

		public void LoadNuevos(RigidBodiesStateBase<TColision, TData> last, List<TColision> result)
		{
			for (int i = 0; i < m_Collisions.Count; i++)
			{
				TColision val = m_Collisions[i];
				if (!last.Contains(val))
				{
					result.Add(val);
				}
			}
		}

		public void LoadRecurrentes(RigidBodiesStateBase<TColision, TData> last, List<TColision> result)
		{
			for (int i = 0; i < m_Collisions.Count; i++)
			{
				TColision val = m_Collisions[i];
				if (last.Contains(val))
				{
					result.Add(val);
				}
			}
		}

		public void LoadIdos(RigidBodiesStateBase<TColision, TData> last, List<TColision> result)
		{
			for (int i = 0; i < last.m_Collisions.Count; i++)
			{
				TColision val = last.m_Collisions[i];
				if (!Contains(val))
				{
					result.Add(val);
				}
			}
		}

		public void LoadNuevos(IState<TColision, TData> last, List<TColision> result)
		{
			LoadNuevos((RigidBodiesStateBase<TColision, TData>)last, result);
		}

		public void LoadRecurrentes(IState<TColision, TData> last, List<TColision> result)
		{
			LoadRecurrentes((RigidBodiesStateBase<TColision, TData>)last, result);
		}

		public void LoadIdos(IState<TColision, TData> last, List<TColision> result)
		{
			LoadIdos((RigidBodiesStateBase<TColision, TData>)last, result);
		}

		public void Copy(IState<TColision, TData> other)
		{
			Copy((RigidBodiesStateBase<TColision, TData>)other);
		}
	}
}
