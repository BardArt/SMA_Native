using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public sealed class InteractionEffectorControllerSlave : ControllerColaDePrioridadBase<InteractionEffectorControllerSlave.Estado, InteractionEffectorControllerSlave.Orden, InteractionEffectorControllerSlave.Cola, InteractionEffectorControllerSlave, FullBodyBipedEffector>
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador, IInteractionOrden, IOrdenDeController
		{
			[ReadOnlyUI]
			[SerializeField]
			private InteractionSystem m_system;

			[ReadOnlyUI]
			[SerializeField]
			private InteractionObjectV2Base m_interactionObject;

			[ReadOnlyUI]
			[SerializeField]
			private InteractionEffectorV2 m_InteractionEffector;

			[ReadOnlyUI]
			[SerializeField]
			private FullBodyBipedEffector m_effector;

			[SerializeField]
			private bool m_flagToStop;

			public bool fijaPorAnimacion;

			public bool puedeTrasladarse;

			public bool puedeApoyarse;

			public bool puedeApoyarseExt;

			[ReadOnlyUI]
			[SerializeField]
			private float m_initialVelocidadInMod = 1f;

			[ReadOnlyUI]
			[SerializeField]
			private float m_velocidadInMod = 1f;

			[ReadOnlyUI]
			[SerializeField]
			private float m_velocidadOutMod = 1f;

			public FullBodyBipedEffector effector => m_effector;

			public InteractionObjectV2Base interactionObject => m_interactionObject;

			public InteractionSystem system => m_system;

			public bool flagToStop
			{
				get
				{
					return m_flagToStop;
				}
				set
				{
					m_flagToStop = value;
				}
			}

			public float timerWeigth
			{
				get
				{
					if (!Termino())
					{
						if (!m_InteractionEffector.isPaused)
						{
							return MathfExtension.InverseLerpAlMedio(0f, m_interactionObject.firstPauseTime, m_interactionObject.length, m_InteractionEffector.tiempoEjecutandose);
						}
						return 1f;
					}
					return 0f;
				}
			}

			bool IInteractionOrden.fijaPorAnimacion
			{
				get
				{
					return fijaPorAnimacion;
				}
				set
				{
					fijaPorAnimacion = value;
				}
			}

			bool IInteractionOrden.puedeTrasladarse
			{
				get
				{
					return puedeTrasladarse;
				}
				set
				{
					puedeTrasladarse = value;
				}
			}

			bool IInteractionOrden.puedeApoyarse
			{
				get
				{
					return puedeApoyarse;
				}
				set
				{
					puedeApoyarse = value;
				}
			}

			bool IInteractionOrden.puedeApoyarseExt
			{
				get
				{
					return puedeApoyarseExt;
				}
				set
				{
					puedeApoyarseExt = value;
				}
			}

			public Orden(InteractionSystem system, InteractionObjectV2Base interactionObject, FullBodyBipedEffector tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, float initialVelocidadInMod, float velocidadInMod, float velocidadOutMod, bool fijaPorAnimacion, bool puedeTrasladarse, bool puedeApoyarse, bool puedeApoyarseExt, Action<Orden> comenzadaCallBack, Action<Orden> terminadaCallBack)
				: base(tipoId, prioridad, duracion, priConfig, comenzadaCallBack, terminadaCallBack)
			{
				if (interactionObject == null)
				{
					throw new ArgumentNullException("interactionObject", "interactionObject null reference.");
				}
				if (system == null)
				{
					throw new ArgumentNullException("system", "system null reference.");
				}
				m_initialVelocidadInMod = initialVelocidadInMod;
				m_velocidadInMod = velocidadInMod;
				m_velocidadOutMod = velocidadOutMod;
				m_system = system;
				m_interactionObject = interactionObject;
				this.fijaPorAnimacion = fijaPorAnimacion;
				this.puedeTrasladarse = puedeTrasladarse;
				this.puedeApoyarse = puedeApoyarse;
				this.puedeApoyarseExt = puedeApoyarseExt;
				m_effector = tipoId;
			}

			protected override void OnStart(InteractionEffectorControllerSlave dataUpdate)
			{
				m_interactionObject.speedInMod.moded = 1f;
				m_interactionObject.speedOutMod.moded = 1f;
				m_interactionObject.initialSpeedInMod.moded = m_initialVelocidadInMod;
				m_InteractionEffector = ((InteractionSystemV3)system).GetInteractionEffector(m_effector);
			}

			protected override bool UpdateOrden(InteractionEffectorControllerSlave dataUpdate, bool esPrimerUpdate)
			{
				if (Termino() || (!esPrimerUpdate && m_flagToStop))
				{
					m_flagToStop = false;
					return false;
				}
				if (!esPrimerUpdate)
				{
					m_interactionObject.speedInMod.moded = m_velocidadInMod;
					m_interactionObject.speedOutMod.moded = m_velocidadOutMod;
				}
				if (dataUpdate.m_owner.IsFijaPorAnimacionEnLayers(m_effector, (dataUpdate.m_InteractionSystemLayer + 1).IKLayerFromToLast(), OApoyando: false))
				{
					return false;
				}
				if (esPrimerUpdate)
				{
					system.StartInteraction(m_effector, m_interactionObject, interrupt: true);
					return true;
				}
				DisminuirPrioridadAcumulativaDelta(0.333f);
				return Ejecutandose(dataUpdate);
			}

			public bool Ejecutandose(InteractionEffectorControllerSlave dataUpdate)
			{
				return dataUpdate.EjecutandoseEnInteractionSystem(this);
			}

			protected override void OnDetenidaPorUsuario(InteractionEffectorControllerSlave dataUpdate)
			{
			}

			protected override bool OnTerminando(InteractionEffectorControllerSlave dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				return dataUpdate.TryStopOrden(this);
			}

			protected override void OnTerminada(InteractionEffectorControllerSlave dataUpdate, bool abruptamente)
			{
				dataUpdate.TryStopOrden(this);
				m_interactionObject.speedInMod.moded = 1f;
				m_interactionObject.speedOutMod.moded = 1f;
				m_interactionObject.SetDefaultSpeedIfNotInteracting();
				if (abruptamente)
				{
					dataUpdate.m_InteractionSystem.StopInmediatamente(effector);
				}
				m_flagToStop = false;
				m_interactionObject = null;
				m_system = null;
			}

			public override bool Termino()
			{
				if (!base.Termino() && !(m_interactionObject == null))
				{
					return system == null;
				}
				return true;
			}
		}

		public sealed class Estado : StadoBase
		{
		}

		public sealed class Cola : ColasBase
		{
		}

		private int? m_cantidadDeEstados;

		private InteractionSystemV3 m_InteractionSystem;

		private AtadurasDePuppetController m_AtadurasDePuppetController;

		[ReadOnlyUI]
		[SerializeField]
		private int m_InteractionSystemID;

		[ReadOnlyUI]
		[SerializeField]
		private int m_InteractionSystemLayer;

		[ReadOnlyUI]
		[SerializeField]
		private InteraccionController m_owner;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_puedeUsarAtadurasDePuppet;

		private List<Orden> m_TEmpInteractuarTodos1 = new List<Orden>();

		private List<bool> m_TEmpInteractuarTodos2 = new List<bool>();

		private List<InteraccionEstado.EstadoDeEffector> m_paresActivos = new List<InteraccionEstado.EstadoDeEffector>();

		public sealed override int cantidadMaximaEnCola => 0;

		protected override int cantidadDeEstados
		{
			get
			{
				if (!m_cantidadDeEstados.HasValue)
				{
					m_cantidadDeEstados = typeof(FullBodyBipedEffector).GetEnumCount();
				}
				return m_cantidadDeEstados.Value;
			}
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_AtadurasDePuppetController = this.GetComponentEnRoot<AtadurasDePuppetController>();
			m_puedeUsarAtadurasDePuppet = m_AtadurasDePuppetController != null;
			if (!m_puedeUsarAtadurasDePuppet && this.GetComponentEnRoot<ICharacter>()?.sexo == Sexo.femenino)
			{
				Debug.LogError("Controllador de effector slave No sera compatible con ataduras de puppet", this);
			}
			SetInicializable();
			SetManualStart();
		}

		public void Init(InteraccionController owner, FullBodyBipedIK IK, InteractionSystemV3 InteractionSystem)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			if (IK == null)
			{
				throw new ArgumentNullException("IK", "IK null reference.");
			}
			m_owner = owner;
			IIKUpdater componentEnRoot = this.GetComponentEnRoot<IIKUpdater>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("updater", "updater null reference.");
			}
			m_InteractionSystemID = componentEnRoot.IDDeIK(IK);
			m_InteractionSystemLayer = componentEnRoot.LayerDeIK(IK);
			if (InteractionSystem == null)
			{
				throw new ArgumentNullException("InteractionSystem", "InteractionSystem null reference.");
			}
			m_InteractionSystem = InteractionSystem;
			Initialize();
			ManualStart();
		}

		public void ActualizarControllador()
		{
			ActualizarControlladorManualmente(isFixedStep: false);
		}

		public bool AlgunaEstaInteractuando(InteraccionInfo interaction)
		{
			if (interaction == null)
			{
				return false;
			}
			for (int i = 0; i < interaction.effectorsInteractions.Count; i++)
			{
				InteraccionEffectorParInfo interaccionEffectorParInfo = interaction.effectorsInteractions[i];
				if (interaccionEffectorParInfo.activado && EstaInteractuando(interaccionEffectorParInfo.interactionObject, interaccionEffectorParInfo.fullBodyBipedEffector))
				{
					return true;
				}
			}
			return false;
		}

		public bool TryGetFreeNotLockedHand(out Side handSide, out FullBodyBipedEffector handEffector)
		{
			if (!Interactuando(FullBodyBipedEffector.RightHand))
			{
				handSide = Side.R;
				handEffector = FullBodyBipedEffector.RightHand;
				return true;
			}
			if (!Interactuando(FullBodyBipedEffector.LeftHand))
			{
				handSide = Side.L;
				handEffector = FullBodyBipedEffector.LeftHand;
				return true;
			}
			if (!IsFijaPorAnimacion(FullBodyBipedEffector.RightHand))
			{
				handSide = Side.R;
				handEffector = FullBodyBipedEffector.RightHand;
				return true;
			}
			if (!IsFijaPorAnimacion(FullBodyBipedEffector.LeftHand))
			{
				handSide = Side.L;
				handEffector = FullBodyBipedEffector.LeftHand;
				return true;
			}
			handSide = Side.L;
			handEffector = FullBodyBipedEffector.LeftHand;
			return false;
		}

		public bool PuedeApoyarse(FullBodyBipedEffector fullBodyBipedEffector, bool esExtencion)
		{
			if (!base.isActiveAndEnabled)
			{
				return true;
			}
			Orden orden = base.currentStado[fullBodyBipedEffector];
			if (orden != null && !orden.Termino())
			{
				if (esExtencion)
				{
					return orden.puedeApoyarseExt;
				}
				return orden.puedeApoyarse;
			}
			return true;
		}

		public bool PuedeInterrumpierse(FullBodyBipedEffector fullBodyBipedEffector)
		{
			if (!base.isActiveAndEnabled)
			{
				return false;
			}
			Orden orden = base.currentStado[fullBodyBipedEffector];
			if (orden != null && !orden.Termino())
			{
				return orden.priConfig != ControllerPrioridadConfig.interrumpir;
			}
			return true;
		}

		public bool PuedeTrasladarse(FullBodyBipedEffector fullBodyBipedEffector)
		{
			if (!base.isActiveAndEnabled)
			{
				return true;
			}
			if (IsFijaPorAnimacion(fullBodyBipedEffector))
			{
				return false;
			}
			Orden orden = base.currentStado[fullBodyBipedEffector];
			if (orden != null && !orden.Termino())
			{
				return orden.puedeTrasladarse;
			}
			return true;
		}

		public bool IsFijaPorAnimacion(FullBodyBipedEffector fullBodyBipedEffector, bool OApoyando = true)
		{
			if (!base.isActiveAndEnabled)
			{
				return false;
			}
			Orden orden = base.currentStado[fullBodyBipedEffector];
			if (orden != null && !orden.Termino() && orden.fijaPorAnimacion)
			{
				return true;
			}
			if (OApoyando)
			{
				return Apoyando(fullBodyBipedEffector);
			}
			return false;
		}

		private bool Apoyando(FullBodyBipedEffector fullBodyBipedEffector)
		{
			if (!m_puedeUsarAtadurasDePuppet)
			{
				return false;
			}
			switch (fullBodyBipedEffector)
			{
			case FullBodyBipedEffector.Body:
				return m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.hombroL) && m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.hombroR) && m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.caderaL) && m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.caderaR);
			case FullBodyBipedEffector.LeftShoulder:
				return m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.hombroL);
			case FullBodyBipedEffector.RightShoulder:
				return m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.hombroR);
			case FullBodyBipedEffector.LeftThigh:
				return m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.caderaL);
			case FullBodyBipedEffector.RightThigh:
				return m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.caderaR);
			case FullBodyBipedEffector.LeftHand:
				if (!m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.manoR) && !m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.codoR))
				{
					return m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.manoL) || m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.codoL);
				}
				return false;
			case FullBodyBipedEffector.RightHand:
				if (!m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.manoL) && !m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.codoL))
				{
					return m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.manoR) || m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.codoR);
				}
				return false;
			case FullBodyBipedEffector.LeftFoot:
				return m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.pieL) || m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.rodillaL);
			case FullBodyBipedEffector.RightFoot:
				return m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.pieR) || m_AtadurasDePuppetController.Apoyando(TipoDeAtaduraDePuppet.rodillaR);
			default:
				throw new ArgumentOutOfRangeException(fullBodyBipedEffector.ToString());
			}
		}

		public bool TryStopInteraccion(InteractionObjectV2Base interactionObject, FullBodyBipedEffector effector)
		{
			if (EstaInteractuando(interactionObject, effector))
			{
				base.currentStado.DetenerOrdenEnSlot(effector);
			}
			IReadOnlyList<Orden> readOnlyList = base.currentStado.ObtenerOrdenesDeteniendose(effector);
			if (readOnlyList == null || readOnlyList.Count == 0)
			{
				return true;
			}
			bool result = true;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				Orden orden = readOnlyList[i];
				if (orden.interactionObject == interactionObject && orden.effector == effector && !TryStopOrden(orden))
				{
					result = false;
				}
			}
			return result;
		}

		private bool TryStopOrden(Orden orden)
		{
			if (orden.system == null || orden.interactionObject == null)
			{
				return true;
			}
			if (!EjecutandoseEnInteractionSystem(orden))
			{
				return true;
			}
			FullBodyBipedEffector tipoId = orden.tipoId;
			if (orden.system.IsPaused(tipoId))
			{
				orden.system.ResumeInteraction(tipoId);
			}
			return false;
		}

		private bool EjecutandoseEnInteractionSystem(Orden orden)
		{
			InteractionSystem system = orden.system;
			FullBodyBipedEffector tipoId = orden.tipoId;
			InteractionObject interactionObject = system.GetInteractionObject(tipoId);
			if (interactionObject != null)
			{
				return interactionObject == orden.interactionObject;
			}
			return false;
		}

		private bool EjecutandoseEnInteractionSystem(InteractionObjectV2Base interactionObject, FullBodyBipedEffector effector)
		{
			InteractionObject interactionObject2 = GetSystem().GetInteractionObject(effector);
			if (interactionObject2 != null)
			{
				return interactionObject2 == interactionObject;
			}
			return false;
		}

		private InteractionSystem GetSystem()
		{
			return m_InteractionSystem;
		}

		public bool InteractuandoCualquiera()
		{
			return base.currentStado.AlgunaEjecutandose();
		}

		public bool Interactuando(FullBodyBipedEffector tipoId)
		{
			Orden orden = base.currentStado[tipoId];
			if (orden != null)
			{
				return !orden.Termino();
			}
			return false;
		}

		public bool EstaInteractuando(InteractionObjectV2Base interactionObject, FullBodyBipedEffector tipoId)
		{
			if (interactionObject == null)
			{
				return false;
			}
			Orden orden = base.currentStado[tipoId];
			if (orden != null && orden.interactionObject == interactionObject)
			{
				return !orden.Termino();
			}
			return false;
		}

		public HumanBodyBones ParseTipoIdToHumanBodyBones(FullBodyBipedEffector tipoId)
		{
			return tipoId switch
			{
				FullBodyBipedEffector.Body => HumanBodyBones.Hips, 
				FullBodyBipedEffector.LeftShoulder => HumanBodyBones.LeftUpperArm, 
				FullBodyBipedEffector.RightShoulder => HumanBodyBones.RightUpperArm, 
				FullBodyBipedEffector.LeftThigh => HumanBodyBones.LeftUpperLeg, 
				FullBodyBipedEffector.RightThigh => HumanBodyBones.RightUpperLeg, 
				FullBodyBipedEffector.LeftHand => HumanBodyBones.LeftHand, 
				FullBodyBipedEffector.RightHand => HumanBodyBones.RightHand, 
				FullBodyBipedEffector.LeftFoot => HumanBodyBones.LeftFoot, 
				FullBodyBipedEffector.RightFoot => HumanBodyBones.RightFoot, 
				_ => throw new ArgumentOutOfRangeException(tipoId.ToString()), 
			};
		}

		public bool InteractuarTodos(InteraccionEstado estado, bool terminarDeInmediato, InteractionCallBackHandler justBeforeEjecucionCallBack = null)
		{
			if (estado == null)
			{
				throw new ArgumentNullException("estado", "estado null reference.");
			}
			if (!estado.info.isValid)
			{
				return false;
			}
			return interactuarTodos(estado, terminarDeInmediato, justBeforeEjecucionCallBack);
		}

		private bool interactuarTodos(InteraccionEstado estado, bool terminarDeInmediato, InteractionCallBackHandler justBeforeEjecucionCallBack)
		{
			try
			{
				IReadOnlyList<InteraccionEffectorParInfo> effectorsInteractions = estado.info.effectorsInteractions;
				InteraccionStartParams parametros = estado.parametros.Modificado(estado.parametrosModificadores);
				for (int i = 0; i < effectorsInteractions.Count; i++)
				{
					InteraccionEstado.EstadoDeEffector estadoDeEffector = estado.estados[i];
					IInteractionObjectPar interactionObjectPar = estado.ParDeEstado(estadoDeEffector);
					if (interactionObjectPar == null)
					{
						return false;
					}
					if (interactionObjectPar.activado)
					{
						if (interactionObjectPar.interactionObject == null)
						{
							return false;
						}
						FullBodyBipedEffector effector = interactionObjectPar.effector;
						if (!PuedeInteractuar(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, interactionObjectPar.interactionObject, effector, parametros.prioridad, parametros.duracion, parametros.priConfig, parametros.velocidadInMod, parametros.velocidadOutMod))
						{
							return false;
						}
						m_TEmpInteractuarTodos1.Add(ordenOcupandoSlot);
						m_TEmpInteractuarTodos2.Add(librePorquePrioridadEsMayor);
						m_paresActivos.Add(estadoDeEffector);
					}
				}
				if (m_paresActivos.Count == 0)
				{
					return false;
				}
				if (estado.detenerDelMismoLayer && !estado.ejecutandose)
				{
					DetenerTodos(terminarDeInmediato);
				}
				justBeforeEjecucionCallBack?.Invoke(m_InteractionSystemID, m_InteractionSystemLayer, ref parametros);
				for (int j = 0; j < m_paresActivos.Count; j++)
				{
					InteraccionEstado.EstadoDeEffector estadoDeEffector2 = m_paresActivos[j];
					IInteractionObjectPar interactionObjectPar2 = estado.ParDeEstado(estadoDeEffector2);
					if (!interactionObjectPar2.activado)
					{
						throw new InvalidOperationException();
					}
					Orden ordenOcupandoSlot2 = m_TEmpInteractuarTodos1[j];
					bool librePorquePrioridadEsMayor2 = m_TEmpInteractuarTodos2[j];
					if (interactionObjectPar2.interactionObject == null)
					{
						throw new InvalidOperationException();
					}
					FullBodyBipedEffector effector2 = interactionObjectPar2.effector;
					Interactuar(ordenOcupandoSlot2, librePorquePrioridadEsMayor2, interactionObjectPar2.interactionObject, effector2, parametros.prioridad, parametros.duracion, parametros.priConfig, parametros.initialVelocidadInMod, parametros.velocidadInMod, parametros.velocidadOutMod, interactionObjectPar2.fijaPorAnimacion, interactionObjectPar2.puedeTrasladarse, interactionObjectPar2.puedeApoyarse, interactionObjectPar2.puedeApoyarseExtencion, terminarDeInmediato, estadoDeEffector2.comenzadaCallBack, estadoDeEffector2.terminadaCallBack);
				}
				return true;
			}
			finally
			{
				m_paresActivos.Clear();
				m_TEmpInteractuarTodos1.Clear();
				m_TEmpInteractuarTodos2.Clear();
			}
		}

		public void DetenerTodos(bool abruptamente)
		{
			for (int i = 0; i < base.currentStado.Count; i++)
			{
				Orden orden = base.currentStado[i];
				if (orden != null && !orden.TerminoTiempo())
				{
					if (!abruptamente)
					{
						base.currentStado.DetenerOrden(orden);
					}
					else
					{
						base.currentStado.DetenerOrdenAbrutamente(orden);
					}
				}
			}
			if (abruptamente)
			{
				m_InteractionSystem.StopInmediatamente();
			}
		}

		public bool DetenerInteraccion(InteraccionInfo info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("interaction", "interaction null reference.");
			}
			if (!info.isValid)
			{
				return true;
			}
			return DetenerTodos(info.effectorsInteractions);
		}

		private bool DetenerTodos(IReadOnlyList<IInteractionObjectPar> paresDeInteracciones)
		{
			bool result = true;
			for (int i = 0; i < paresDeInteracciones.Count; i++)
			{
				IInteractionObjectPar interactionObjectPar = paresDeInteracciones[i];
				if (interactionObjectPar != null && !(interactionObjectPar.interactionObject == null) && !TryStopInteraccion(interactionObjectPar.interactionObject, interactionObjectPar.effector))
				{
					result = false;
				}
			}
			return result;
		}

		private bool PuedeInteractuar(out Orden ordenOcupandoSlot, out bool librePorquePrioridadEsMayor, InteractionObjectV2Base interactionObject, FullBodyBipedEffector tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, float velocidadInMod, float velocidadOutMod)
		{
			ordenOcupandoSlot = null;
			librePorquePrioridadEsMayor = false;
			if (velocidadInMod <= 0f)
			{
				return false;
			}
			if (velocidadOutMod <= 0f)
			{
				return false;
			}
			if (m_owner.IsFijaPorAnimacionEnLayers(tipoId, (m_InteractionSystemLayer + 1).IKLayerFromToLast(), OApoyando: false))
			{
				return false;
			}
			if (OrdenAnuladaPorPrioridadBaja(priConfig, tipoId))
			{
				return false;
			}
			if (EstaOcupadoV2(priConfig, prioridad, tipoId, inclusive: false, out ordenOcupandoSlot, out librePorquePrioridadEsMayor))
			{
				return false;
			}
			if (EntraraACola(ordenOcupandoSlot, librePorquePrioridadEsMayor, priConfig) && !PuedePonerEnCola(tipoId))
			{
				return false;
			}
			return true;
		}

		private void Interactuar(Orden ordenOcupandoSlot, bool librePorquePrioridadEsMayor, InteractionObjectV2Base interactionObject, FullBodyBipedEffector tipoId, int prioridad, float duracion, ControllerPrioridadConfig priConfig, float initialVelocidadInMod, float velocidadInMod, float velocidadOutMod, bool fijaPorAnimacion, bool puedeTrasladarse, bool puedeApoyarse, bool puedeApoyarseExt, bool terminarDeInmediato, Action<Orden> comenzadaCallBack, Action<Orden> terminadaCallBack)
		{
			if (!terminarDeInmediato && PuedeAcumularse(ordenOcupandoSlot, priConfig, tipoId) && interactionObject == ordenOcupandoSlot.interactionObject && !ordenOcupandoSlot.flagToStop)
			{
				ordenOcupandoSlot.SetPrioridad(prioridad);
				ResusarOrden(ordenOcupandoSlot, duracion, prioridad, comenzadaCallBack, terminadaCallBack);
			}
			else
			{
				Orden o = new Orden(GetSystem(), interactionObject, tipoId, prioridad, duracion, priConfig, initialVelocidadInMod, velocidadInMod, velocidadOutMod, fijaPorAnimacion, puedeTrasladarse, puedeApoyarse, puedeApoyarseExt, comenzadaCallBack, terminadaCallBack);
				Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, priConfig, o, terminarDeInmediato);
			}
		}

		public override FullBodyBipedEffector ParseIndexToTipoId(int index)
		{
			return (FullBodyBipedEffector)index;
		}

		public override int ParseTipoIdToindex(FullBodyBipedEffector tipoId)
		{
			return (int)tipoId;
		}

		protected override InteractionEffectorControllerSlave ObtenerUpdateData()
		{
			return this;
		}
	}
}
