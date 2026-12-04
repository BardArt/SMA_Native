using System;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones.MaleInteractions;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Inputs;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.IKInteractions
{
	[RequireComponent(typeof(Interaccion))]
	public class InteraccionPrimariaMaleDeshabilitante : CustomMonobehaviour
	{
		[Serializable]
		public class Config
		{
			[Header("Pelvis")]
			public float pelvisMinXMod = 1f;

			public float pelvisMaxXMod = 1f;

			public float pelvisMinYMod = 1f;

			public float pelvisMaxYMod = 1f;

			public float pelvisMinZMod = 1f;

			public float pelvisMaxZMod = 1f;

			[Header("Camera")]
			public CurrentMainChar.AnchorMode cameraAnchorMode;

			public bool limitarLookingDonwPitch;

			public float yawRMod = 1f;

			public float yawLMod = 1f;

			[Header("Hand")]
			public bool canGrabOwnPenis;

			public bool lockSegundaryLayerButHandR;

			public float handModificableDeMinProfundidad = 1f;

			public float handModificableDeMaxProfundidad = 1f;

			public float handMinX = -1f;

			public float handMaxX = 2f;

			public float handMinY = -1f;

			public float handMaxY = 2f;
		}

		[Serializable]
		public class CurrentUser
		{
			public PuppetMaster puppetMaster;

			public MotionAndActorControllerActivable motionAndActorControllerActivable;

			public ActorControllerOnRotationMode actorControllerOnRotationMode;

			public GuiaVisualDeGrabableByMale giaVisualDeGrabableByMale;

			public ControlManoPelvisSwitcher controlManoPelvisSwitcher;

			public ModificadorDeBool motionAndActorEstanDesactivos;

			public ModificadorDeFloat pelvisMinXMod;

			public ModificadorDeFloat pelvisMaxXMod;

			public ModificadorDeFloat pelvisMinYMod;

			public ModificadorDeFloat pelvisMaxYMod;

			public ModificadorDeFloat pelvisMinZMod;

			public ModificadorDeFloat pelvisMaxZMod;

			public ModificadorDeFloat yawRMod;

			public ModificadorDeFloat yawLMod;

			public ModificadorDeFloat handModificableDeMinProfundidad;

			public ModificadorDeFloat handModificableDeMaxProfundidad;

			public ModificadorDeFloat handMinX;

			public ModificadorDeFloat handMaxX;

			public ModificadorDeFloat handMinY;

			public ModificadorDeFloat handMaxY;

			private CurrentMainChar.AnchorMode m_defaultMode;

			private bool m_defaultlimitarPitchWithInteractedRootMotion;

			private bool m_flagDetenerLockInteraction;

			public UserFacePointOfView userFacePointOfView;

			public CharacterRotationMode characterRotationMode;

			public void Init(Interaccion inter, InteraccionPrimariaMaleDeshabilitante self)
			{
				giaVisualDeGrabableByMale = inter.owner.character.GetComponentInChildren<GuiaVisualDeGrabableByMale>();
				controlManoPelvisSwitcher = inter.owner.character.GetComponentInChildren<ControlManoPelvisSwitcher>();
				motionAndActorControllerActivable = inter.owner.character.GetComponentInChildren<MotionAndActorControllerActivable>();
				puppetMaster = inter.owner.character.GetComponentInChildren<PuppetMaster>();
				motionAndActorEstanDesactivos = motionAndActorControllerActivable.estanDesactivadosModificable.ObtenerModificadorNotNull(self);
				Config config = self.config;
				PelvisMovementController componentEnRoot = inter.owner.character.GetComponentEnRoot<PelvisMovementController>();
				componentEnRoot.ControlForze(Vector3.zero);
				pelvisMinXMod = componentEnRoot.xRange.minModificable.ObtenerModificadorNotNull(self);
				pelvisMaxXMod = componentEnRoot.xRange.maxModificable.ObtenerModificadorNotNull(self);
				pelvisMinYMod = componentEnRoot.yRange.minModificable.ObtenerModificadorNotNull(self);
				pelvisMaxYMod = componentEnRoot.yRange.maxModificable.ObtenerModificadorNotNull(self);
				pelvisMinZMod = componentEnRoot.zRange.minModificable.ObtenerModificadorNotNull(self);
				pelvisMaxZMod = componentEnRoot.zRange.maxModificable.ObtenerModificadorNotNull(self);
				actorControllerOnRotationMode = inter.owner.character.GetComponentEnRoot<ActorControllerOnRotationMode>();
				yawRMod = actorControllerOnRotationMode.yawRModificable.ObtenerModificadorNotNull(self);
				yawLMod = actorControllerOnRotationMode.yawLModificable.ObtenerModificadorNotNull(self);
				HandUserController componentEnRoot2 = inter.owner.character.GetComponentEnRoot<HandUserController>();
				handModificableDeMinProfundidad = componentEnRoot2.modificableDeMinProfundidad.ObtenerModificadorNotNull(self);
				handModificableDeMaxProfundidad = componentEnRoot2.modificableDeMaxProfundidad.ObtenerModificadorNotNull(self);
				handMinX = componentEnRoot2.mousePosition.minXLimitMousePosition.ObtenerModificadorNotNull(self);
				handMaxX = componentEnRoot2.mousePosition.maxXLimitMousePosition.ObtenerModificadorNotNull(self);
				handMinY = componentEnRoot2.mousePosition.minYLimitMousePosition.ObtenerModificadorNotNull(self);
				handMaxY = componentEnRoot2.mousePosition.maxYLimitMousePosition.ObtenerModificadorNotNull(self);
				pelvisMinXMod.valor.valor = config.pelvisMinXMod;
				pelvisMaxXMod.valor.valor = config.pelvisMaxXMod;
				pelvisMinYMod.valor.valor = config.pelvisMinYMod;
				pelvisMaxYMod.valor.valor = config.pelvisMaxYMod;
				pelvisMinZMod.valor.valor = config.pelvisMinZMod;
				pelvisMaxZMod.valor.valor = config.pelvisMaxZMod;
				yawRMod.valor.valor = config.yawRMod;
				yawLMod.valor.valor = config.yawLMod;
				if (Singleton<CurrentMainChar>.instance.camara != null)
				{
					m_defaultMode = Singleton<CurrentMainChar>.instance.camara.anchorMode;
					Singleton<CurrentMainChar>.instance.camara.anchorMode = config.cameraAnchorMode;
				}
				m_defaultlimitarPitchWithInteractedRootMotion = actorControllerOnRotationMode.limitarPitchWithInteractedRootMotion;
				actorControllerOnRotationMode.limitarPitchWithInteractedRootMotion = config.limitarLookingDonwPitch;
				handModificableDeMinProfundidad.valor.valor = config.handModificableDeMinProfundidad;
				handModificableDeMaxProfundidad.valor.valor = config.handModificableDeMaxProfundidad;
				handMinX.valor.valor = config.handMinX;
				handMaxX.valor.valor = config.handMaxX;
				handMinY.valor.valor = config.handMinY;
				handMaxY.valor.valor = config.handMaxY;
				if (config.lockSegundaryLayerButHandR)
				{
					InteraccionDeCharacter interaccionDeCharacter = self.m_Interaccion.owner.ObtenerBase(InteraccionesBasicasDeMale.InteraccionSegundariaName.LockShouldersAndBody.GetInteractionID());
					m_flagDetenerLockInteraction = !interaccionDeCharacter.instancia.ejecutandose;
					if (m_flagDetenerLockInteraction)
					{
						interaccionDeCharacter.instancia.ForzarEjecucion(-1f, 1f, 1f, 1f, terminarDeInmediatoEjecutandosen: false, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
					}
				}
				userFacePointOfView = inter.owner.character.GetComponentInChildren<UserFacePointOfView>();
				characterRotationMode = inter.owner.character.GetComponentInChildren<CharacterRotationMode>();
				userFacePointOfView.enabled = false;
				characterRotationMode.modo = CharacterRotationMode.Modo.headRotation;
				characterRotationMode.flagUpdateModo = true;
			}

			public void Finalizar(InteraccionPrimariaMaleDeshabilitante self)
			{
				pelvisMinXMod?.TryRemoverDeOwner();
				pelvisMaxXMod?.TryRemoverDeOwner();
				pelvisMinYMod?.TryRemoverDeOwner();
				pelvisMaxYMod?.TryRemoverDeOwner();
				pelvisMinZMod?.TryRemoverDeOwner();
				pelvisMaxZMod?.TryRemoverDeOwner();
				yawRMod?.TryRemoverDeOwner();
				yawLMod?.TryRemoverDeOwner();
				if (Singleton<CurrentMainChar>.IsInScene && Singleton<CurrentMainChar>.instance.camara != null)
				{
					Singleton<CurrentMainChar>.instance.camara.anchorMode = m_defaultMode;
				}
				if (actorControllerOnRotationMode != null)
				{
					actorControllerOnRotationMode.limitarPitchWithInteractedRootMotion = m_defaultlimitarPitchWithInteractedRootMotion;
				}
				motionAndActorEstanDesactivos.TryRemoverDeOwner();
				motionAndActorControllerActivable = null;
				motionAndActorEstanDesactivos = null;
				puppetMaster = null;
				handModificableDeMinProfundidad?.TryRemoverDeOwner();
				handModificableDeMaxProfundidad?.TryRemoverDeOwner();
				handMinX?.TryRemoverDeOwner();
				handMaxX?.TryRemoverDeOwner();
				handMinY?.TryRemoverDeOwner();
				handMaxY?.TryRemoverDeOwner();
				if (m_flagDetenerLockInteraction)
				{
					self.m_Interaccion.owner.ObtenerBase(InteraccionesBasicasDeMale.InteraccionSegundariaName.LockShouldersAndBody.GetInteractionID()).instancia.Detener();
				}
				userFacePointOfView.enabled = true;
				characterRotationMode.flagUpdateModo = true;
			}
		}

		[SerializeField]
		private Transform m_onPosition;

		[SerializeField]
		private Transform m_offPosition;

		private Interaccion m_Interaccion;

		public CurrentUser currentUser;

		public Config config = new Config();

		private bool m_controlledPuppetMode;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Interaccion = GetComponent<Interaccion>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_onPosition == null)
			{
				throw new ArgumentNullException("m_onPosition", "m_onPosition null reference.");
			}
			if (m_offPosition == null)
			{
				throw new ArgumentNullException("m_offPosition", "m_offPosition null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Interaccion.justAntesDeEjecutar += M_Interaccion_justAntesDeEjecutar;
			m_Interaccion.comenzada += M_Interaccion_comenzada;
			m_Interaccion.terminada += M_Interaccion_terminada;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Interaccion.justAntesDeEjecutar -= M_Interaccion_justAntesDeEjecutar;
			m_Interaccion.comenzada -= M_Interaccion_comenzada;
			m_Interaccion.terminada -= M_Interaccion_terminada;
		}

		private void M_Interaccion_justAntesDeEjecutar(Interaccion obj)
		{
			currentUser = new CurrentUser();
			currentUser.Init(obj, this);
			if (!config.canGrabOwnPenis)
			{
				currentUser.giaVisualDeGrabableByMale.enabled = false;
			}
			currentUser.controlManoPelvisSwitcher.moviendoMano = false;
			obj.owner.character.SetPositionAndRotation(m_onPosition);
			currentUser.motionAndActorEstanDesactivos.valor.valor = true;
			currentUser.motionAndActorControllerActivable.Actualizar();
			if (currentUser.puppetMaster.mode == PuppetMaster.Mode.Active)
			{
				currentUser.puppetMaster.KinimaticImmediately();
				m_controlledPuppetMode = true;
			}
		}

		private void M_Interaccion_comenzada(Interaccion obj)
		{
			if (m_controlledPuppetMode)
			{
				m_controlledPuppetMode = false;
				currentUser.puppetMaster.mode = PuppetMaster.Mode.Active;
			}
		}

		private void M_Interaccion_terminada(Interaccion obj)
		{
			currentUser.motionAndActorControllerActivable.actorController.State.IsGrounded = true;
			if (!config.canGrabOwnPenis)
			{
				currentUser.giaVisualDeGrabableByMale.enabled = true;
			}
			obj.owner.character.SetPositionAndRotation(m_offPosition);
			currentUser.motionAndActorControllerActivable.actorController.SetPosition(obj.owner.character.bodyAnimator.transform.position);
			currentUser.motionAndActorControllerActivable.actorController.SetRotation(obj.owner.character.bodyAnimator.transform.rotation);
			currentUser.motionAndActorControllerActivable.actorController.AccumulatedVelocity = Vector3.zero;
			currentUser.motionAndActorEstanDesactivos.valor.valor = false;
			currentUser.motionAndActorControllerActivable.Actualizar();
			currentUser.giaVisualDeGrabableByMale.enabled = true;
			currentUser?.Finalizar(this);
			currentUser = null;
		}
	}
}
