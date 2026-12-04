using System;
using System.Collections;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	public abstract class EstimuledBy<T_InteracionEstimulanteBasica, T_Estimulante, T_Estimulado> : EstimuledBy where T_InteracionEstimulanteBasica : InteracionEstimulanteBasica, IClearable, new() where T_Estimulante : class where T_Estimulado : MonoBehaviour
	{
		private PoolDeInteraccionEstimulante<T_InteracionEstimulanteBasica> m_poolDeEstimulos;

		private float m_lastUpdateTime;

		private bool m_waitingUpdate;

		private HashSetList<T_Estimulante> m_IgnoringEstimulantes = new HashSetList<T_Estimulante>();

		private List<T_InteracionEstimulanteBasica> m_listaDeEstimulos = new List<T_InteracionEstimulanteBasica>();

		private Dictionary<T_Estimulante, T_InteracionEstimulanteBasica> m_estimulosDeEstimulante = new Dictionary<T_Estimulante, T_InteracionEstimulanteBasica>();

		private List<T_Estimulante> m_listDeEstimulantes = new List<T_Estimulante>();

		private List<T_Estimulante> m_tempEstimulantes = new List<T_Estimulante>();

		private HashSet<T_Estimulante> m_tempEstimulantesDublicadosChecker = new HashSet<T_Estimulante>();

		public T_Estimulado estimulado => (T_Estimulado)base.objetoEstimulado;

		public T_Estimulante this[int i]
		{
			get
			{
				if (m_listDeEstimulantes.Count > i)
				{
					return m_listDeEstimulantes[i];
				}
				return null;
			}
		}

		protected sealed override IList objetosEstimulantes => m_listDeEstimulantes;

		protected sealed override IList objetosEstimulos => m_listaDeEstimulos;

		protected sealed override IDictionary estimulosDeObjetosEstimulante => m_estimulosDeEstimulante;

		protected abstract bool syncUpdate { get; }

		protected abstract float maxTimeWaitingAsyncUpdate { get; }

		public sealed override int cantidadDeEstimulantes => m_listDeEstimulantes.Count;

		protected EstimuledBy(T_Estimulado estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
			: base(estimulado, PrioridadesDeObjetoEstimulado)
		{
			m_poolDeEstimulos = new PoolDeInteraccionEstimulante<T_InteracionEstimulanteBasica>();
		}

		protected sealed override object ObtenerEstimulante(int index)
		{
			return this[index];
		}

		protected T_InteracionEstimulanteBasica GetEstimuloDeEstimulante(T_Estimulante estimulante)
		{
			if (m_estimulosDeEstimulante.TryGetValue(estimulante, out var value))
			{
				return value;
			}
			return null;
		}

		public bool AddToIgnore(T_Estimulante estimulante)
		{
			if (estimulante == null)
			{
				return false;
			}
			return m_IgnoringEstimulantes.Add(estimulante);
		}

		public virtual bool EstaIgnorandoA(T_Estimulante estimulante)
		{
			if (m_IgnoringEstimulantes.Contains(estimulante))
			{
				return true;
			}
			return false;
		}

		protected sealed override void OnUpdate()
		{
			if (syncUpdate)
			{
				m_waitingUpdate = true;
				DoUpdate();
				return;
			}
			if (Time.time - m_lastUpdateTime > maxTimeWaitingAsyncUpdate)
			{
				m_waitingUpdate = false;
			}
			if (!m_waitingUpdate && AsyncUpdating())
			{
				m_waitingUpdate = true;
			}
		}

		protected void DoUpdate()
		{
			try
			{
				if (!m_waitingUpdate)
				{
					return;
				}
				m_lastUpdateTime = Time.time;
				if (soloUnCalculoPorFrame && m_id.IsCurrent())
				{
					return;
				}
				m_id = ForcedUpdateId.current;
				if (clearBeforeUpdating)
				{
					Clear();
				}
				if (!OnUpdating())
				{
					return;
				}
				LoadEstimulantes(m_tempEstimulantes);
				for (int i = 0; i < m_tempEstimulantes.Count; i++)
				{
					T_Estimulante val = m_tempEstimulantes[i];
					if (EstaIgnorandoA(val))
					{
						OnEstimulanteIgnorado(val);
					}
					else if (m_tempEstimulantesDublicadosChecker.Add(val))
					{
						if (EstimulanteCargadoEsValido(val, i))
						{
							m_listDeEstimulantes.Add(val);
						}
					}
					else
					{
						OnEstimulanteDuplicado(val, i);
					}
				}
				for (int num = m_listDeEstimulantes.Count - 1; num >= 0; num--)
				{
					T_Estimulante val2 = m_listDeEstimulantes[num];
					T_InteracionEstimulanteBasica itemDefault = m_poolDeEstimulos.GetItemDefault();
					PoblarEstimuloDeEstimulante(val2, itemDefault);
					if (itemDefault == null)
					{
						m_listDeEstimulantes.RemoveAt(num);
					}
					else
					{
						((IInteracionEstimulanteReutilizable)itemDefault).GenerateNewID();
						m_listaDeEstimulos.Add(itemDefault);
						m_estimulosDeEstimulante.Add(val2, itemDefault);
					}
				}
				OnUpdated();
			}
			finally
			{
				m_waitingUpdate = false;
				m_tempEstimulantes.Clear();
				m_tempEstimulantesDublicadosChecker.Clear();
				FinallyUpdated();
				OnFinallyUpdatedEvent();
			}
		}

		protected abstract bool AsyncUpdating();

		protected abstract void LoadEstimulantes(List<T_Estimulante> resultado);

		protected abstract bool EstimulanteCargadoEsValido(T_Estimulante estimulante, int index);

		protected abstract void OnEstimulanteDuplicado(T_Estimulante estimulante, int index);

		protected abstract void OnEstimulanteIgnorado(T_Estimulante estimulante);

		protected abstract void PoblarEstimuloDeEstimulante(T_Estimulante estimulante, T_InteracionEstimulanteBasica emptyEstimulo);

		protected abstract void FinallyUpdated();

		protected sealed override void Clear()
		{
			if (Clearing())
			{
				m_listDeEstimulantes.Clear();
				m_estimulosDeEstimulante.Clear();
				for (int i = 0; i < m_listaDeEstimulos.Count; i++)
				{
					m_poolDeEstimulos.ReturnItem(m_listaDeEstimulos[i]);
				}
				m_listaDeEstimulos.Clear();
				Cleared();
			}
		}
	}
	public abstract class EstimuledBy
	{
		protected IParteDelCuerpoHumanoPrioridades m_prioridadesDeObjetoEstimulado;

		private MonoBehaviour m_objetoEstimulado;

		protected ForcedUpdateId m_id;

		public MonoBehaviour objetoEstimulado => m_objetoEstimulado;

		public IParteDelCuerpoHumanoPrioridades prioridadesDeObjetoEstimulado => m_prioridadesDeObjetoEstimulado;

		public abstract int cantidadDeEstimulantes { get; }

		protected abstract IList objetosEstimulantes { get; }

		protected abstract IList objetosEstimulos { get; }

		protected abstract IDictionary estimulosDeObjetosEstimulante { get; }

		protected abstract bool soloUnCalculoPorFrame { get; }

		protected abstract bool clearBeforeUpdating { get; }

		public event Action<EstimuledBy> updating;

		public event Action<EstimuledBy> updated;

		public event Action<EstimuledBy> finallyUpdated;

		protected EstimuledBy(MonoBehaviour estimulado, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado)
		{
			if (estimulado == null)
			{
				throw new ArgumentNullException("estimulado", "estimulado null reference.");
			}
			if (PrioridadesDeObjetoEstimulado == null)
			{
				throw new ArgumentNullException("PrioridadesDeObjetoEstimulado", "PrioridadesDeObjetoEstimulado null reference.");
			}
			m_objetoEstimulado = estimulado;
			m_prioridadesDeObjetoEstimulado = PrioridadesDeObjetoEstimulado;
		}

		protected abstract object ObtenerEstimulante(int index);

		[Obsolete]
		public void UpdateIf()
		{
			Debug.Log("OBSOLETO");
		}

		public void Update_()
		{
			OnUpdate();
		}

		protected abstract void OnUpdate();

		protected virtual bool OnUpdating()
		{
			this.updating?.Invoke(this);
			return true;
		}

		protected void OnFinallyUpdatedEvent()
		{
			this.finallyUpdated?.Invoke(this);
		}

		protected virtual void OnUpdated()
		{
			this.updated?.Invoke(this);
		}

		protected abstract bool Clearing();

		protected abstract void Cleared();

		protected abstract void Clear();

		protected T_estimulo GetEstimuloDeObjetoEstimulante<T_estimulo>(object estimulante) where T_estimulo : InteracionEstimulanteBasica
		{
			if (estimulosDeObjetosEstimulante.Contains(estimulante))
			{
				return (T_estimulo)estimulosDeObjetosEstimulante[estimulante];
			}
			return null;
		}

		protected abstract object ParceEstimulante(object estimulante);

		public bool ContieneEstimulosV3<T_estimulo>(ICharacter estimulante, List<T_estimulo> estimulosResultado) where T_estimulo : InteracionEstimulanteBasica
		{
			if (estimulante != null && !estimulante.loaded)
			{
				return false;
			}
			return ContieneEstimulosV3((object)estimulante, estimulosResultado);
		}

		public bool ContieneEstimulosV3<T_estimulo>(IPertenecibleDeCharacter estimulante, List<T_estimulo> estimulosResultado) where T_estimulo : InteracionEstimulanteBasica
		{
			ICharacter character = estimulante?.GetRootOwner();
			if (character != null && !character.loaded)
			{
				return false;
			}
			return ContieneEstimulosV3((object)estimulante, estimulosResultado);
		}

		public bool ContieneEstimulosV3<T_estimulo>(object estimulante, List<T_estimulo> estimulosResultado) where T_estimulo : InteracionEstimulanteBasica
		{
			estimulante = ParceEstimulante(estimulante);
			if (estimulosDeObjetosEstimulante.Contains(estimulante))
			{
				T_estimulo val = (T_estimulo)estimulosDeObjetosEstimulante[estimulante];
				if (val != null)
				{
					estimulosResultado.Add(val);
					return true;
				}
			}
			return false;
		}

		public bool ContieneEstimuloV3<T_estimulo>(IPertenecibleDeCharacter estimulante, out T_estimulo estimulo) where T_estimulo : InteracionEstimulanteBasica
		{
			ICharacter character = estimulante?.GetRootOwner();
			if (character != null && !character.loaded)
			{
				estimulo = null;
				return false;
			}
			return ContieneEstimuloV3<T_estimulo>((object)estimulante, out estimulo);
		}

		public bool ContieneEstimuloV3<T_estimulo>(ICharacter estimulante, out T_estimulo estimulo) where T_estimulo : InteracionEstimulanteBasica
		{
			if (estimulante != null && !estimulante.loaded)
			{
				estimulo = null;
				return false;
			}
			return ContieneEstimuloV3<T_estimulo>((object)estimulante, out estimulo);
		}

		public bool ContieneEstimuloV3<T_estimulo>(object estimulante, out T_estimulo estimulo) where T_estimulo : InteracionEstimulanteBasica
		{
			estimulante = ParceEstimulante(estimulante);
			if (estimulante == null)
			{
				estimulo = null;
				return false;
			}
			if (estimulosDeObjetosEstimulante.Contains(estimulante))
			{
				estimulo = (T_estimulo)estimulosDeObjetosEstimulante[estimulante];
				return true;
			}
			estimulo = null;
			return false;
		}
	}
}
