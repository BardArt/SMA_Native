using System;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores.Holes;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.Holes.AI
{
	[RequireComponent(typeof(ControlladorDeAperturaYProfundidadVirtualDeHole))]
	public abstract class CambioDeAperturaYProfundidadVirtualPorAI : CustomUpdatedMonobehaviourBase
	{
		protected CalculoDeEstimuloPorPenetracionRecibidaComplete calculadorDolor;

		protected CalculoDeEstimuloPorPenetracionRecibidaComplete calculadorPlacer;

		private ControlladorDeAperturaYProfundidadVirtualDeHole m_controller;

		[SerializeField]
		private ModificadorDeFloat m_motion;

		[SerializeField]
		private ModificadorDeFloat m_apertura;

		[Obsolete("profunidad ya no es controlada por ai, si no por physcis", true)]
		private ModificadorDeFloat m_profundidad;

		private CoolDown m_updateCoolDown = new CoolDown(0.2f);

		public override int updateEvent1Index => 1;

		protected abstract FemalePenetracionTipo tipoDePenetracion { get; }

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_controller = GetComponent<ControlladorDeAperturaYProfundidadVirtualDeHole>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_controller == null)
			{
				throw new ArgumentNullException("hole", "hole null reference.");
			}
			calculadorDolor = this.GetComponentEnRoot<Dolor>()?.GetComponentInChildren<DolorPorPenetracion>();
			calculadorPlacer = this.GetComponentEnRoot<Placer>()?.GetComponentInChildren<PlacerPorPenetraciones>();
			if (calculadorDolor == null)
			{
				throw new ArgumentNullException("calculadorDolor", "calculadorDolor null reference.");
			}
			if (calculadorPlacer == null)
			{
				throw new ArgumentNullException("calculadorPlacer", "calculadorPlacer null reference.");
			}
			m_motion = m_controller.promedioDeMotion.ObtenerModificadorNotNull(this);
			m_apertura = m_controller.promedioDeAnchura.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_apertura?.TryRemoverDeOwner();
			m_motion?.TryRemoverDeOwner();
		}

		public override void OnUpdateEvent1()
		{
			if (!m_updateCoolDown.isOn)
			{
				m_updateCoolDown.Apply();
				EmocionesFemeninasValues emocionesValoresMods = default(EmocionesFemeninasValues);
				RangeValueV2 rangeValueV = calculadorPlacer.ObtenerRangoDeMotion(tipoDePenetracion, ref emocionesValoresMods);
				RangeValueV2 rangeValueV2 = calculadorPlacer.ObtenerRangoDeAnchura_Incompleto(tipoDePenetracion, ref emocionesValoresMods);
				m_motion.valor.valor = rangeValueV.max;
				m_apertura.valor.valor = rangeValueV2.max;
			}
		}
	}
}
