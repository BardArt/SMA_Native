using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public class HistorialDeCollidersEnRadius : CustomUpdatedMonobehaviourBase
	{
		public class Resultado
		{
			public delegate bool PredicateConScore(Collider collider, out float score);

			private HashSetList<Collider> m_colliders = new HashSetList<Collider>();

			private HashSetList<Collider> m_triggers = new HashSetList<Collider>();

			private static List<(Collider, float)> m_TEMPCOLSCORE = new List<(Collider, float)>();

			private static Comparison<(Collider, float)> m_SORTDESCSCORE = ((Collider, float) x, (Collider, float) y) => y.Item2.CompareTo(x.Item2);

			public int Count => m_colliders.Count + m_triggers.Count;

			public HashSetList<Collider> colliders => m_colliders;

			public HashSetList<Collider> triggers => m_triggers;

			public void Add(Collider collider)
			{
				if (collider.isTrigger)
				{
					m_triggers.Add(collider);
				}
				else
				{
					m_colliders.Add(collider);
				}
			}

			public void ObtenerColliders(Predicate<Collider> predicate, IList<Collider> resultado, bool incluirColliders, bool incluirTriggers)
			{
				if (incluirColliders)
				{
					for (int i = 0; i < m_colliders.Count; i++)
					{
						Collider collider = m_colliders[i];
						if (predicate(collider))
						{
							resultado.Add(collider);
						}
					}
				}
				if (!incluirTriggers)
				{
					return;
				}
				for (int j = 0; j < m_triggers.Count; j++)
				{
					Collider collider2 = m_triggers[j];
					if (predicate(collider2))
					{
						resultado.Add(collider2);
					}
				}
			}

			public void ObtenerCollidersSortPorScoreDESC(PredicateConScore predicate, IList<Collider> resultado, bool incluirColliders, bool incluirTriggers)
			{
				try
				{
					if (incluirColliders)
					{
						for (int i = 0; i < m_colliders.Count; i++)
						{
							Collider collider = m_colliders[i];
							if (predicate(collider, out var score))
							{
								m_TEMPCOLSCORE.Add((collider, score));
							}
						}
					}
					if (incluirTriggers)
					{
						for (int j = 0; j < m_triggers.Count; j++)
						{
							Collider collider2 = m_triggers[j];
							if (predicate(collider2, out var score2))
							{
								m_TEMPCOLSCORE.Add((collider2, score2));
							}
						}
					}
					if (m_TEMPCOLSCORE.Count != 0)
					{
						m_TEMPCOLSCORE.Sort(m_SORTDESCSCORE);
						for (int k = 0; k < m_TEMPCOLSCORE.Count; k++)
						{
							resultado.Add(m_TEMPCOLSCORE[k].Item1);
						}
					}
				}
				finally
				{
					m_TEMPCOLSCORE.Clear();
				}
			}

			public void ObtenerCollidersEnLayer(LayerMask layerMask, IList<Collider> resultado, bool incluirTriggers)
			{
				for (int i = 0; i < m_colliders.Count; i++)
				{
					Collider collider = m_colliders[i];
					if (layerMask.Contains(collider.gameObject.layer))
					{
						resultado.Add(collider);
					}
				}
				if (!incluirTriggers)
				{
					return;
				}
				for (int j = 0; j < m_triggers.Count; j++)
				{
					Collider collider2 = m_triggers[j];
					if (layerMask.Contains(collider2.gameObject.layer))
					{
						resultado.Add(collider2);
					}
				}
			}

			public void ObtenerCollidersEnLayer(int layer, IList<Collider> resultado, bool incluirTriggers)
			{
				for (int i = 0; i < m_colliders.Count; i++)
				{
					Collider collider = m_colliders[i];
					if (collider.gameObject.layer == layer)
					{
						resultado.Add(collider);
					}
				}
				if (!incluirTriggers)
				{
					return;
				}
				for (int j = 0; j < m_triggers.Count; j++)
				{
					Collider collider2 = m_triggers[j];
					if (collider2.gameObject.layer == layer)
					{
						resultado.Add(collider2);
					}
				}
			}

			public void Clear()
			{
				m_colliders.Clear();
				m_triggers.Clear();
			}
		}

		[Serializable]
		public class Pedido
		{
			public LayerMask layerMask = 0;

			public float radius = 0.01f;

			public bool incluirTriggers;

			public QueryTriggerInteraction queryTriggerInteraction
			{
				get
				{
					if (incluirTriggers)
					{
						return QueryTriggerInteraction.Collide;
					}
					return QueryTriggerInteraction.Ignore;
				}
			}

			public void Clear()
			{
				layerMask = 0;
				radius = 1f;
				incluirTriggers = false;
			}

			public void Conbinar(Pedido other)
			{
				layerMask = layerMask.value | other.layerMask.value;
				radius = Math.Max(radius, other.radius);
				incluirTriggers = incluirTriggers || other.incluirTriggers;
			}
		}

		public enum Tipo
		{
			None,
			collider,
			trigger
		}

		public interface IListiner
		{
			Pedido pedido { get; }

			void HistorialUpdated(Resultado resultado);
		}

		[SerializeField]
		private GlobalUpdater.UpdateType m_UpdateType = GlobalUpdater.UpdateType.onAI0;

		private HashSetList<IListiner> m_listinersPermanentes = new HashSetList<IListiner>();

		private HashSetList<IListiner> m_listinersTemporales = new HashSetList<IListiner>();

		private Resultado m_lastResultado = new Resultado();

		[ReadOnlyUI]
		[SerializeField]
		private Pedido m_lastPedido = new Pedido();

		private Pedido m_pedidoPermanente = new Pedido();

		private Collider[] m_result = new Collider[300];

		public sealed override int updateEvent1Index => (int)m_UpdateType;

		public Resultado lastResultado => m_lastResultado;

		public void RegisterPermanentListiner(IListiner listiner)
		{
			if (m_listinersPermanentes.Add(listiner))
			{
				m_pedidoPermanente.Conbinar(listiner.pedido);
			}
		}

		public void RemovePermanentListiner(IListiner listiner)
		{
			if (m_listinersPermanentes.Remove(listiner))
			{
				m_pedidoPermanente.Clear();
				for (int i = 0; i < m_listinersPermanentes.Count; i++)
				{
					IListiner listiner2 = m_listinersPermanentes[i];
					m_pedidoPermanente.Conbinar(listiner2.pedido);
				}
			}
		}

		public bool ContainsListiner(IListiner listiner)
		{
			if (!m_listinersPermanentes.Contains(listiner))
			{
				return m_listinersTemporales.Contains(listiner);
			}
			return true;
		}

		public void RegisterListinerForNextUpdate(IListiner listiner)
		{
			m_listinersTemporales.Add(listiner);
		}

		public sealed override void OnUpdateEvent1()
		{
			int num = 0;
			try
			{
				if (m_lastResultado.Count > 0)
				{
					m_lastResultado.Clear();
				}
				if (m_listinersPermanentes.Count != 0 || m_listinersTemporales.Count != 0)
				{
					m_lastPedido.Clear();
					m_lastPedido.Conbinar(m_pedidoPermanente);
					for (int i = 0; i < m_listinersTemporales.Count; i++)
					{
						IListiner listiner = m_listinersTemporales[i];
						m_lastPedido.Conbinar(listiner.pedido);
					}
					num = Physics.OverlapSphereNonAlloc(base.transform.position, m_lastPedido.radius, m_result, m_lastPedido.layerMask, m_lastPedido.queryTriggerInteraction);
					for (int j = 0; j < num; j++)
					{
						m_lastResultado.Add(m_result[j]);
					}
					for (int k = 0; k < m_listinersPermanentes.Count; k++)
					{
						m_listinersPermanentes[k].HistorialUpdated(m_lastResultado);
					}
					for (int l = 0; l < m_listinersTemporales.Count; l++)
					{
						m_listinersTemporales[l].HistorialUpdated(m_lastResultado);
					}
				}
			}
			finally
			{
				if (m_listinersTemporales.Count > 0)
				{
					m_listinersTemporales.Clear();
				}
				if (num > 0)
				{
					Array.Clear(m_result, 0, num);
				}
			}
		}
	}
}
