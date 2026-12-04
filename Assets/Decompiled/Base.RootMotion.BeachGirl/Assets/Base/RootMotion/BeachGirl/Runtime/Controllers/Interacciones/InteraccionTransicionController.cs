using System;
using System.Collections.Generic;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones
{
	public sealed class InteraccionTransicionController : ControllerColaDePrioridadBase<InteraccionTransicionController.Estado, InteraccionTransicionController.Orden, InteraccionTransicionController.Cola, InteraccionTransicionController, int>
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			private enum Estado
			{
				stopingAnyInteractionOn_Secondary,
				waitingInteractionToStopOn_Secondary,
				turningOn_Secondary,
				startingInteractionOn_Secondary,
				waitingInteractionToMaxUpOn_Secondary,
				stopingInteractionOn_Main,
				waitingInteractionToStopOn_Main,
				doIkSwitch,
				turningOff_Main,
				completed,
				abortar
			}

			private InteraccionEstado m_toExecute;

			private InteractionCallBackHandler m_toExecuteJustBeforeEjecucionCallBack;

			private FullBodyBipedIK m_current;

			private FullBodyBipedIK m_off;

			private InteractionEffectorControllerSlave m_controllerOfCurrent;

			private InteractionEffectorControllerSlave m_controllerOfOff;

			[SerializeField]
			[ReadOnlyUI]
			private Estado m_estadoActual;

			[SerializeField]
			[ReadOnlyUI]
			private bool m_hizoSwitch;

			[SerializeField]
			[ReadOnlyUI]
			private bool m_ejecutoInteraccion;

			[SerializeField]
			private float m_IKPositionWeightSpeed = 1f;

			[SerializeField]
			[ReadOnlyUI]
			private float m_tiempoQueComenzoStop;

			[NonSerialized]
			private InteraccionDeCharacter m_ejecutandoseEnCurrent;

			[NonSerialized]
			private InteraccionDeCharacter m_ejecutandoseEnOff;

			private static List<InteraccionDeCharacter> EjecutandoseTEMP = new List<InteraccionDeCharacter>();

			public Orden(InteraccionEstado toExecute, InteractionCallBackHandler toExecuteJustBeforeEjecucionCallBack, int tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, bool duracionEsFixed = false)
				: base(tipoId, prioridad, duracion, priConfig, duracionEsFixed)
			{
				if (toExecute == null)
				{
					throw new ArgumentNullException("toExecute", "toExecute null reference.");
				}
				m_toExecute = toExecute;
				m_toExecuteJustBeforeEjecucionCallBack = toExecuteJustBeforeEjecucionCallBack;
				m_IKPositionWeightSpeed = 3f;
			}

			protected override void OnStart(InteraccionTransicionController dataUpdate)
			{
				IReadOnlyList<Component> readOnlyList = dataUpdate.m_updater.SortedIKsDeLayer(base.tipoId);
				m_current = (FullBodyBipedIK)readOnlyList[0];
				m_off = (FullBodyBipedIK)readOnlyList[1];
				m_controllerOfCurrent = dataUpdate.m_InteraccionController.GetSlaveDeIK(m_current);
				m_controllerOfOff = dataUpdate.m_InteraccionController.GetSlaveDeIK(m_off);
				try
				{
					dataUpdate.m_InteraccionesDeCharacter.GetEjecutandose(base.tipoId, EjecutandoseTEMP);
					for (int i = 0; i < EjecutandoseTEMP.Count; i++)
					{
						InteraccionDeCharacter interaccionDeCharacter = EjecutandoseTEMP[i];
						Component iK = dataUpdate.m_updater.IKDeID(interaccionDeCharacter.instancia.lastInteractionSystemID);
						bool ultimoDeLayer;
						int num = dataUpdate.m_updater.IndexEnLayerDeIK(iK, out ultimoDeLayer);
						switch (num)
						{
						case 0:
							m_ejecutandoseEnCurrent = interaccionDeCharacter;
							break;
						case 1:
							m_ejecutandoseEnOff = interaccionDeCharacter;
							break;
						default:
							throw new ArgumentOutOfRangeException(num.ToString());
						}
					}
				}
				finally
				{
					EjecutandoseTEMP.Clear();
				}
				if (m_ejecutandoseEnCurrent == null)
				{
					Debug.LogError("transiciones entre interaciones solo es compatible si el main interaction system esta interactuando");
				}
			}

			protected override bool UpdateOrden(InteraccionTransicionController dataUpdate, bool esPrimerUpdate)
			{
				if (Termino())
				{
					return false;
				}
				if (esPrimerUpdate && m_ejecutandoseEnCurrent == null)
				{
					return false;
				}
				if (esPrimerUpdate && m_ejecutandoseEnCurrent?.instancia == m_toExecute.interaccion)
				{
					return false;
				}
				m_estadoActual = GetCurrentEstado(dataUpdate);
				Estado estadoActual = m_estadoActual;
				if ((uint)(estadoActual - 9) <= 1u)
				{
					return false;
				}
				return true;
			}

			protected override void OnDetenidaPorUsuario(InteraccionTransicionController dataUpdate)
			{
			}

			protected override bool OnTerminando(InteraccionTransicionController dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				if (primerUpdate)
				{
					m_tiempoQueComenzoStop = Time.time;
				}
				if (Time.time - m_tiempoQueComenzoStop > 5f)
				{
					Debug.LogError("orden de Transicion fue detenida a la fuerza por tiempo");
					return true;
				}
				bool flag;
				if (m_hizoSwitch)
				{
					m_off.solver.IKPositionWeight = Mathf.MoveTowards(m_off.solver.IKPositionWeight, 1f, base.estadoDeltaTime * m_IKPositionWeightSpeed);
					m_current.solver.IKPositionWeight = Mathf.MoveTowards(m_current.solver.IKPositionWeight, 0f, base.estadoDeltaTime * m_IKPositionWeightSpeed);
					flag = m_off.solver.IKPositionWeight == 1f && m_current.solver.IKPositionWeight == 0f;
				}
				else
				{
					m_off.solver.IKPositionWeight = Mathf.MoveTowards(m_off.solver.IKPositionWeight, 0f, base.estadoDeltaTime * m_IKPositionWeightSpeed);
					m_current.solver.IKPositionWeight = Mathf.MoveTowards(m_current.solver.IKPositionWeight, 1f, base.estadoDeltaTime * m_IKPositionWeightSpeed);
					flag = m_current.solver.IKPositionWeight == 1f && m_off.solver.IKPositionWeight == 0f;
				}
				bool flag2 = !m_ejecutoInteraccion || !m_toExecute.AlgunaComenzo() || m_toExecute.EstadosTimerWeigthPromedio(1f) >= 0.99f;
				return flag && flag2;
			}

			protected override void OnTerminada(InteraccionTransicionController dataUpdate, bool abruptamente)
			{
				if (m_hizoSwitch)
				{
					m_current.solver.IKPositionWeight = 0f;
					m_off.solver.IKPositionWeight = 1f;
				}
				else
				{
					m_current.solver.IKPositionWeight = 1f;
					m_off.solver.IKPositionWeight = 0f;
				}
			}

			private Estado GetCurrentEstado(InteraccionTransicionController dataUpdate)
			{
				switch (m_estadoActual)
				{
				case Estado.stopingAnyInteractionOn_Secondary:
					if (m_ejecutandoseEnOff != null)
					{
						m_ejecutandoseEnOff.instancia.Detener();
						m_ejecutandoseEnOff = null;
						return Estado.stopingAnyInteractionOn_Secondary;
					}
					if (m_controllerOfOff.AlgunaOrndeEjecutandose())
					{
						m_controllerOfOff.DetenerTodos(abruptamente: false);
						return Estado.stopingAnyInteractionOn_Secondary;
					}
					return Estado.waitingInteractionToStopOn_Secondary;
				case Estado.waitingInteractionToStopOn_Secondary:
					if (m_controllerOfOff.AlgunaOrndeDeteniendose())
					{
						return Estado.waitingInteractionToStopOn_Secondary;
					}
					if (!m_controllerOfOff.AlgunaOrndeEjecutandose())
					{
						return Estado.turningOn_Secondary;
					}
					goto case Estado.stopingAnyInteractionOn_Secondary;
				case Estado.turningOn_Secondary:
					m_off.solver.IKPositionWeight = Mathf.MoveTowards(m_off.solver.IKPositionWeight, 1f, base.estadoDeltaTime * m_IKPositionWeightSpeed);
					if (m_off.solver.IKPositionWeight >= 1f)
					{
						return Estado.startingInteractionOn_Secondary;
					}
					return Estado.turningOn_Secondary;
				case Estado.startingInteractionOn_Secondary:
					if (!m_controllerOfOff.InteractuarTodos(m_toExecute, terminarDeInmediato: false, m_toExecuteJustBeforeEjecucionCallBack))
					{
						return Estado.abortar;
					}
					m_ejecutoInteraccion = true;
					return Estado.waitingInteractionToMaxUpOn_Secondary;
				case Estado.waitingInteractionToMaxUpOn_Secondary:
					if (m_toExecute.EstadosTimerWeigthPromedio() < 0.99f)
					{
						return Estado.waitingInteractionToMaxUpOn_Secondary;
					}
					return Estado.stopingInteractionOn_Main;
				case Estado.stopingInteractionOn_Main:
					if (m_ejecutandoseEnCurrent != null)
					{
						(m_ejecutandoseEnCurrent.instancia as InteraccionPrimariaBase)?.FlagToDontRestorePoseOnStop();
						m_ejecutandoseEnCurrent.instancia.Detener();
						m_ejecutandoseEnCurrent = null;
						return Estado.stopingInteractionOn_Main;
					}
					if (m_controllerOfCurrent.AlgunaOrndeEjecutandose())
					{
						m_controllerOfCurrent.DetenerTodos(abruptamente: false);
						return Estado.stopingInteractionOn_Main;
					}
					return Estado.waitingInteractionToStopOn_Main;
				case Estado.waitingInteractionToStopOn_Main:
					if (m_controllerOfCurrent.AlgunaOrndeDeteniendose())
					{
						return Estado.waitingInteractionToStopOn_Main;
					}
					if (!m_controllerOfCurrent.AlgunaOrndeEjecutandose())
					{
						return Estado.doIkSwitch;
					}
					goto case Estado.stopingInteractionOn_Main;
				case Estado.doIkSwitch:
					dataUpdate.m_updater.SwitchLayerIks(base.tipoId);
					m_hizoSwitch = true;
					return Estado.turningOff_Main;
				case Estado.turningOff_Main:
					m_current.solver.IKPositionWeight = Mathf.MoveTowards(m_current.solver.IKPositionWeight, 0f, base.estadoDeltaTime * m_IKPositionWeightSpeed);
					if (m_current.solver.IKPositionWeight <= 0f)
					{
						return Estado.completed;
					}
					return Estado.turningOff_Main;
				case Estado.completed:
					return Estado.completed;
				case Estado.abortar:
					return Estado.abortar;
				default:
					throw new ArgumentOutOfRangeException(m_estadoActual.ToString());
				}
			}
		}

		public sealed class Estado : StadoBase
		{
		}

		public sealed class Cola : ColasBase
		{
		}

		private IIKUpdater m_updater;

		private InteraccionController m_InteraccionController;

		private IInteraccionesDeCharacter m_InteraccionesDeCharacter;

		protected override int cantidadDeEstados => m_updater.cantidadDeLayers;

		public override int cantidadMaximaEnCola => 10;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.lateUpdate2;

		protected override void AwakeUnityEvent()
		{
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			m_InteraccionController = this.GetComponentEnRoot<InteraccionController>();
			if (m_InteraccionController == null)
			{
				throw new ArgumentNullException("m_InteraccionController", "m_InteraccionController null reference.");
			}
			m_InteraccionesDeCharacter = this.GetComponentEnRoot<IInteraccionesDeCharacter>();
			if (m_InteraccionesDeCharacter == null)
			{
				throw new ArgumentNullException("m_InteraccionesDeCharacter", "m_InteraccionesDeCharacter null reference.");
			}
			base.AwakeUnityEvent();
		}

		public bool Transicionar(InteraccionEstado toExecute, InteractionCallBackHandler toExecuteJustBeforeEjecucionCallBack, int prioridad, ControllerPrioridadConfig priConfig, bool puedePonerEnCola)
		{
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, toExecute.interactionLayer, prioridad, priConfig, out var _, ref puedePonerEnCola))
			{
				return false;
			}
			Orden o = new Orden(toExecute, toExecuteJustBeforeEjecucionCallBack, toExecute.interactionLayer, prioridad, 30f, priConfig);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		protected override InteraccionTransicionController ObtenerUpdateData()
		{
			return this;
		}

		public override int ParseIndexToTipoId(int index)
		{
			return index;
		}

		public override int ParseTipoIdToindex(int tipoId)
		{
			return tipoId;
		}
	}
}
