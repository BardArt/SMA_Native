using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	[Serializable]
	public class InteraccionEstado
	{
		public interface InteractionCallBacks
		{
			void InteraccionComienza();

			void InteraccionTermina();
		}

		[Serializable]
		public class EstadoDeEffector
		{
			private IInteractionOrden m_currentOrder;

			[NonSerialized]
			private InteraccionEstado m_owner;

			private Action<IInteractionOrden> m_comenzadaCallBack;

			private Action<IInteractionOrden> m_terminadaCallBack;

			public bool terminada
			{
				get
				{
					if (m_currentOrder != null)
					{
						return m_currentOrder.Termino();
					}
					return true;
				}
			}

			public bool ejecutandose
			{
				get
				{
					if (m_currentOrder != null && comenzada)
					{
						return !m_currentOrder.Termino();
					}
					return false;
				}
			}

			public bool comenzada
			{
				get
				{
					if (m_currentOrder != null)
					{
						return m_currentOrder.stared;
					}
					return false;
				}
			}

			public bool esperandoEjecucion
			{
				get
				{
					if (m_currentOrder != null)
					{
						return !m_currentOrder.stared;
					}
					return false;
				}
			}

			public IInteractionOrden currentOrder => m_currentOrder;

			public float timerWeigth
			{
				get
				{
					if (m_currentOrder == null)
					{
						return 0f;
					}
					return m_currentOrder.timerWeigth;
				}
			}

			public Action<IInteractionOrden> comenzadaCallBack => m_comenzadaCallBack;

			public Action<IInteractionOrden> terminadaCallBack => m_terminadaCallBack;

			public void FlagToStop()
			{
				if (m_currentOrder != null)
				{
					m_currentOrder.flagToStop = true;
				}
			}

			public void Init(InteraccionEstado owner)
			{
				m_owner = owner;
				m_comenzadaCallBack = ComienzaOrden;
				m_terminadaCallBack = TerminaOrden;
			}

			private void ComienzaOrden(IInteractionOrden orden)
			{
				m_currentOrder = orden;
				m_owner.OnOrdenComienza(this, orden);
			}

			private void TerminaOrden(IInteractionOrden orden)
			{
				m_currentOrder = null;
				m_owner.OnOrdenTermina(this, orden);
			}
		}

		private Dictionary<EstadoDeEffector, InteraccionEffectorParInfo> m_ParDeEstado = new Dictionary<EstadoDeEffector, InteraccionEffectorParInfo>();

		private Dictionary<InteraccionEffectorParInfo, EstadoDeEffector> m_estadoDePar = new Dictionary<InteraccionEffectorParInfo, EstadoDeEffector>();

		[SerializeField]
		[ReadOnlyUI]
		private List<EstadoDeEffector> m_estados = new List<EstadoDeEffector>();

		public readonly InteraccionInfo info;

		private IInteraccion m_interaccion;

		private InteractionCallBacks m_interaccionCallBacks;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_Ejecutandose;

		public int interactionLayer;

		public bool detenerDelMismoLayer;

		public InteraccionStartParams parametros;

		public InteraccionStartParamsModificadores parametrosModificadores = InteraccionStartParamsModificadores.@default;

		public IReadOnlyList<EstadoDeEffector> estados => m_estados;

		public IInteraccion interaccion => m_interaccion;

		public bool ejecutandose => m_Ejecutandose;

		public InteraccionEstado(InteraccionInfo info, IInteraccion interaccion, InteractionCallBacks interaccionCallBacks)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info", "info null reference.");
			}
			if (interaccionCallBacks == null)
			{
				throw new ArgumentNullException("interaccion", "interaccion null reference.");
			}
			if (interaccion == null)
			{
				throw new ArgumentNullException("interaccion", "interaccion null reference.");
			}
			if (!info.isValid)
			{
				throw new InvalidOperationException();
			}
			this.info = info;
			m_interaccionCallBacks = interaccionCallBacks;
			m_interaccion = interaccion;
			foreach (InteraccionEffectorParInfo effectorsInteraction in info.effectorsInteractions)
			{
				EstadoDeEffector estadoDeEffector = new EstadoDeEffector();
				estadoDeEffector.Init(this);
				m_estados.Add(estadoDeEffector);
				m_estadoDePar.Add(effectorsInteraction, estadoDeEffector);
				m_ParDeEstado.Add(estadoDeEffector, effectorsInteraction);
			}
		}

		public InteraccionEffectorParInfo ParDeEstado(EstadoDeEffector estado)
		{
			if (estado == null)
			{
				return null;
			}
			if (m_ParDeEstado.TryGetValue(estado, out var value))
			{
				return value;
			}
			return null;
		}

		public void DetenerTodos()
		{
			for (int i = 0; i < m_estados.Count; i++)
			{
				m_estados[i].FlagToStop();
			}
		}

		public bool NingunaEjecutandose()
		{
			for (int i = 0; i < m_estados.Count; i++)
			{
				if (!m_estados[i].terminada)
				{
					return false;
				}
			}
			return true;
		}

		public bool AlgunaComenzo()
		{
			for (int i = 0; i < m_estados.Count; i++)
			{
				if (m_estados[i].comenzada)
				{
					return true;
				}
			}
			return false;
		}

		public float EstadosTimerWeigthPromedio(float defaultValue = 0f)
		{
			float num = 0f;
			if (m_estados.Count == 0)
			{
				Debug.LogError("no existen estados");
				return defaultValue;
			}
			for (int i = 0; i < m_estados.Count; i++)
			{
				EstadoDeEffector estadoDeEffector = m_estados[i];
				num = ((!estadoDeEffector.comenzada) ? (num + defaultValue) : (num + estadoDeEffector.timerWeigth));
			}
			return num / (float)m_estados.Count;
		}

		public bool EsperandoEjecucion()
		{
			for (int i = 0; i < m_estados.Count; i++)
			{
				EstadoDeEffector estadoDeEffector = m_estados[i];
				if (m_ParDeEstado[estadoDeEffector].activado && estadoDeEffector.esperandoEjecucion)
				{
					return true;
				}
			}
			return false;
		}

		private void OnOrdenComienza(EstadoDeEffector estado, IInteractionOrden orden)
		{
			for (int i = 0; i < m_estados.Count; i++)
			{
				if (m_ParDeEstado[m_estados[i]].activado && !m_estados[i].comenzada)
				{
					return;
				}
			}
			if (!m_Ejecutandose)
			{
				m_Ejecutandose = true;
				m_interaccionCallBacks.InteraccionComienza();
			}
		}

		private void OnOrdenTermina(EstadoDeEffector estado, IInteractionOrden orden)
		{
			DetenerTodos();
			if (m_Ejecutandose && NingunaEjecutandose())
			{
				m_Ejecutandose = false;
				m_interaccionCallBacks.InteraccionTermina();
			}
		}
	}
}
