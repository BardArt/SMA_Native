using System;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Sonidos;
using Assets._ReusableScripts.Sonidos.Blends.Genericos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Holes.Sonidos
{
	[RequireComponent(typeof(ReproductorGenericoDeSonidosBlendingConstantes))]
	public class ReporductorDeSonidosConstantesDeHolePenetracion : CustomUpdatedMonobehaviourBase, IReproductorDeSonidos
	{
		public delegate void CambiosDeBlendingWeightHanlder(SonidoBlendingExtraData data, SonidoProductor productor, ReporductorDeSonidosConstantesDeHolePenetracion sender);

		public enum EstadoTipo
		{
			entrandoSaliendo,
			entrando,
			saliendo
		}

		public enum VelocidadTipo
		{
			hole,
			pene
		}

		private HolePointsDataCollector m_collector;

		private ReproductorGenericoDeSonidosBlendingConstantes m_reproductor;

		private SonidoBlendingExtraData m_dataTemp = new SonidoBlendingExtraData();

		public EstadoTipo paraEstado;

		public VelocidadTipo usarVelodidad = VelocidadTipo.pene;

		public sealed override int updateEvent1Index => 48;

		public HolePointsDataCollector collector => m_collector;

		public ReproductorGenericoDeSonidosBlendingConstantes reproductor => m_reproductor;

		public event CambiosDeBlendingWeightHanlder calculandoBlendingWeight;

		public event CambiosDeBlendingWeightHanlder modificandoBlendingWeight;

		void IReproductorDeSonidos.RegistrarPedido(SonidoProductor other, Vector3 point, float input, SonidoMods mods, object extraData, bool ignorarChecks)
		{
			((IReproductorDeSonidos)m_reproductor).RegistrarPedido(other, point, input, mods, extraData, ignorarChecks);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_reproductor = GetComponent<ReproductorGenericoDeSonidosBlendingConstantes>();
			m_reproductor.preparandoSlotDeSonido += M_reproductor_preparandoSlotDeSonido;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_reproductor.enabled = true;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_reproductor.enabled = false;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_reproductor.preparandoSlotDeSonido -= M_reproductor_preparandoSlotDeSonido;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			BoneStretchedChain componentInParent = GetComponentInParent<BoneStretchedChain>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("hole", "hole null reference.");
			}
			m_collector = componentInParent.GetComponentNotNull<HolePointsDataCollector>();
		}

		public override void OnUpdateEvent1()
		{
			try
			{
				if (!m_collector.hole.isPenetrated)
				{
					return;
				}
				if (paraEstado != EstadoTipo.entrandoSaliendo)
				{
					bool entrando = collector.stepData.entrando;
					bool flag = paraEstado == EstadoTipo.entrando;
					if (entrando != flag)
					{
						return;
					}
				}
				SonidoProductor component = m_collector.hole.penetraciones.currentHits.primero.penis.punta.physicBone.GetComponent<SonidoProductor>();
				if (!(component == null))
				{
					float velocidad = usarVelodidad switch
					{
						VelocidadTipo.hole => m_collector.stepData.localHoleDeepVelocity, 
						VelocidadTipo.pene => m_collector.stepData.localPenisDeepVelocityV2, 
						_ => throw new ArgumentOutOfRangeException(usarVelodidad.ToString()), 
					};
					Vector3 point = m_collector.hole.ObtenerCentroDePuntosGlobal();
					this.calculandoBlendingWeight?.Invoke(m_dataTemp, component, this);
					this.modificandoBlendingWeight?.Invoke(m_dataTemp, component, this);
					m_reproductor.Registrar(component, point, velocidad, SonidoMods.@default, m_dataTemp.blendWeight.GetValueOrDefault());
				}
			}
			finally
			{
				((IClearable)m_dataTemp).Clear();
				m_reproductor.PostRegistro();
				m_reproductor.ActualizarSlots(force: false);
			}
		}

		private void M_reproductor_preparandoSlotDeSonido(ref ReproductorDeSonidos.PedidoDeReporduccion pedido, ISonido slot, object sender)
		{
			slot.invertido = !collector.stepData.entrando;
		}
	}
}
