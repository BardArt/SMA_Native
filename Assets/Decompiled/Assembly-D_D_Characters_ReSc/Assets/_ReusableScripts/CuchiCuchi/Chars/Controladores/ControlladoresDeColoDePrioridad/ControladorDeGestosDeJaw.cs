using System;
using Assets._ReusableScripts.Controllers;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Controladores.ControlladoresDeColoDePrioridad
{
	[Obsolete("usar ControladorDeGestosDeBoca", true)]
	public class ControladorDeGestosDeJaw : ControllerColaDePrioridadBase<ControladorDeGestosDeJaw.Stado, ControladorDeGestosDeJaw.Orden, ControladorDeGestosDeJaw.Colas, ControladorDeGestosDeJaw, ControladorDeJawV2.Axis>
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public float velocidad;

			public float grados;

			private ModificadorDeFloat m_mod;

			public Orden(ControladorDeJawV2.Axis tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, float grados, float velocidad)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed: false)
			{
				this.velocidad = velocidad;
				this.grados = grados;
			}

			protected override void OnDetenidaPorUsuario(ControladorDeGestosDeJaw dataUpdate)
			{
			}

			protected override bool OnTerminando(ControladorDeGestosDeJaw dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				if (ordenEsperandoDetencion != null)
				{
					return true;
				}
				LerpTo(0f);
				return m_mod.valor.valor == 0f;
			}

			protected override void OnTerminada(ControladorDeGestosDeJaw dataUpdate, bool abruptamente)
			{
			}

			protected override void OnStart(ControladorDeGestosDeJaw dataUpdate)
			{
				switch (base.tipoId)
				{
				case ControladorDeJawV2.Axis.x:
					m_mod = dataUpdate.m_xModificador;
					break;
				case ControladorDeJawV2.Axis.y:
					m_mod = dataUpdate.m_yModificador;
					break;
				case ControladorDeJawV2.Axis.z:
					m_mod = dataUpdate.m_zModificador;
					break;
				default:
					throw new ArgumentOutOfRangeException(base.tipoId.ToString());
				}
			}

			private void LerpTo(float target)
			{
				float b = Mathf.InverseLerp(0f, 30f, Mathf.Abs(m_mod.valor.valor - target)).OutPow(3f);
				b = Mathf.Max(0.001f, b);
				m_mod.valor.valor = Mathf.MoveTowardsAngle(m_mod.valor.valor, target, velocidad * b * Time.deltaTime);
			}

			protected override bool UpdateOrden(ControladorDeGestosDeJaw dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				LerpTo(grados);
				return true;
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		public float defaultVelocidad = 132f;

		private ControladorDeJawV2 m_controlladorDeJaw;

		private ModificadorDeFloat m_xModificador;

		private ModificadorDeFloat m_yModificador;

		private ModificadorDeFloat m_zModificador;

		protected override int cantidadDeEstados => 3;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.lateUpdate3;

		public bool EstaAbriendoBoca
		{
			get
			{
				ModificadorDeFloat xModificador = m_xModificador;
				if (xModificador == null)
				{
					return false;
				}
				return xModificador.valor.valor > 0f;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_controlladorDeJaw = this.GetComponentEnRoot<ControladorDeJawV2>();
			if (m_controlladorDeJaw == null)
			{
				throw new ArgumentNullException("m_controlladorDeJaw", "m_controlladorDeJaw null reference.");
			}
			if (m_controlladorDeJaw.isStared)
			{
				throw new InvalidOperationException();
			}
			m_controlladorDeJaw.stared += M_controlladorDeJaw_stared;
		}

		private void M_controlladorDeJaw_stared(object obj)
		{
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID = m_controlladorDeJaw.ObtenerOrdenesDeID(0, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID2 = m_controlladorDeJaw.ObtenerOrdenesDeID(1, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			ControllerMultipleDirectoModificableDeUnSoloFloat.OrdenesDeID ordenesDeID3 = m_controlladorDeJaw.ObtenerOrdenesDeID(2, ControllerMultipleDirectoModificableDeUnSoloFloat.TipoDeOrden.obtenerMaximoAbsoluto);
			m_xModificador = ordenesDeID.modificable.ObtenerModificadorNotNull(this);
			m_yModificador = ordenesDeID2.modificable.ObtenerModificadorNotNull(this);
			m_zModificador = ordenesDeID3.modificable.ObtenerModificadorNotNull(this);
		}

		public bool CerrarJaw()
		{
			return base.currentStado.DetenerOrdenEnSlot(ControladorDeJawV2.Axis.x);
		}

		public bool AbrirJaw(float duracion, float grados, ControllerPrioridadConfig priConfig, int prioridad)
		{
			bool puedePonerEnCola = false;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, ControladorDeJawV2.Axis.x, prioridad, priConfig, out var entraraACola, ref puedePonerEnCola))
			{
				return false;
			}
			if (PuedeAcumularse(ordenOcupandoSlot, priConfig, ControladorDeJawV2.Axis.x))
			{
				ordenOcupandoSlot.velocidad = defaultVelocidad;
				ordenOcupandoSlot.grados = grados;
				AñadirTiempoAOrdenEjecutandose(ordenOcupandoSlot, duracion);
				return true;
			}
			if (!puedePonerEnCola && entraraACola)
			{
				return false;
			}
			Orden o = new Orden(ControladorDeJawV2.Axis.x, prioridad, duracion, priConfig, grados, defaultVelocidad);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_xModificador?.TryRemoverDeOwner();
			m_yModificador?.TryRemoverDeOwner();
			m_zModificador?.TryRemoverDeOwner();
		}

		public override ControladorDeJawV2.Axis ParseIndexToTipoId(int index)
		{
			return (ControladorDeJawV2.Axis)index;
		}

		public override int ParseTipoIdToindex(ControladorDeJawV2.Axis tipoId)
		{
			return (int)tipoId;
		}

		protected override ControladorDeGestosDeJaw ObtenerUpdateData()
		{
			return this;
		}
	}
}
