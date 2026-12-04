using System;
using Assets.Productos.Juegos.Scripts.BeachGirl.VertExmotions;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers;
using Assets.TValle.BeachGirl.Runtime.Guias;
using Assets.TValle.BeachGirl.Runtime.Penes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.UserControllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands.GrabingScripts
{
	public class GrabOwnPenisPose : CustomMonobehaviour, IGrabPose
	{
		[Serializable]
		public class Config
		{
			public float timeToFinalPose = 0.5f;
		}

		[Obsolete("", true)]
		[HideInInspector]
		[SerializeField]
		private IKPass paraIk;

		[Obsolete("", true)]
		[HideInInspector]
		[SerializeField]
		private IKPass paraPass;

		[SerializeField]
		private IKLayer m_iKLayer;

		[SerializeField]
		private IKOrder m_iKOrder;

		[SerializeField]
		private IKPassOrder m_iKPassOrder;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_isGrabing;

		private IIKUpdater m_ikUpdater;

		private DedosIK m_DedosIK;

		[SerializeField]
		private HumanHandBones<Transform> m_poseBones = new HumanHandBones<Transform>();

		[SerializeField]
		private HumanHandBonesTargetsIK<Transform> m_targets = new HumanHandBonesTargetsIK<Transform>();

		private AnimatorCharacter m_character;

		private GuiasParaInteraccionesMaleHelper m_guiasDeInteraciones;

		private SensoresDeMaleCharacter m_SensoresDeMaleCharacter;

		private ControlManoPelvisSwitcher m_ControlManoPelvisSwitcher;

		[SerializeReference]
		private ModificadorDeFloat m_puppetHandMappingWeightMod;

		[SerializeReference]
		private ModificadorDeFloat m_puppetForearmMappingWeightMod;

		[SerializeReference]
		private ModificadorDeFloat m_puppetArmMappingWeightMod;

		public Config config = new Config();

		[SerializeReference]
		private ModificadorDeBool m_puedeTenerSensoresDeHand;

		[SerializeReference]
		private DedoTargetsIKHelper m_pulgarIKHelper;

		[SerializeReference]
		private DedoTargetsIKHelper m_indiceIKHelper;

		[SerializeReference]
		private ModificadorDeBool m_activePelvisControl;

		[SerializeReference]
		private ModificadorDeBool m_activePenisControl;

		public bool isGrabing => m_isGrabing;

		public event Action<IGrabPose> grabUpdated;

		public event Action<IGrabPose> grabStared;

		public event Action<IGrabPose> grabEnded;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ikUpdater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_ikUpdater == null)
			{
				throw new ArgumentNullException("m_ikUpdater", "m_ikUpdater null reference.");
			}
			m_DedosIK = GetComponentInChildren<DedosIK>();
			if (m_DedosIK == null)
			{
				throw new ArgumentNullException("m_DedosIK", "m_DedosIK null reference.");
			}
			m_SensoresDeMaleCharacter = this.GetComponentEnRoot<SensoresDeMaleCharacter>();
			if ((UnityEngine.Object)(object)m_SensoresDeMaleCharacter == null)
			{
				throw new ArgumentNullException("m_SensoresDeMaleCharacter", "m_SensoresDeMaleCharacter null reference.");
			}
			m_ControlManoPelvisSwitcher = this.GetComponentEnRoot<ControlManoPelvisSwitcher>();
			if (m_ControlManoPelvisSwitcher == null)
			{
				throw new ArgumentNullException("m_ControlManoPelvisSwitcher", "m_ControlManoPelvisSwitcher null reference.");
			}
			m_character = this.GetComponentEnRoot<AnimatorCharacter>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_guiasDeInteraciones = this.GetComponentEnRoot<GuiasParaInteraccionesMaleHelper>();
			if (m_guiasDeInteraciones == null)
			{
				throw new ArgumentNullException("m_guias", "m_guias null reference.");
			}
			PelvisMovementMouseUserController componentEnRoot = this.GetComponentEnRoot<PelvisMovementMouseUserController>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("m_PelvisMovementMouseUserController", "m_PelvisMovementMouseUserController null reference.");
			}
			PenisLocalRotationUserControl componentEnRoot2 = this.GetComponentEnRoot<PenisLocalRotationUserControl>();
			if (componentEnRoot2 == null)
			{
				throw new ArgumentNullException("m_PenisLocalRotationUserControl", "m_PenisLocalRotationUserControl null reference.");
			}
			m_activePelvisControl = componentEnRoot.activadoOR.ObtenerModificadorNotNull(this);
			m_activePenisControl = componentEnRoot2.activadoOR.ObtenerModificadorNotNull(this);
			m_pulgarIKHelper = new DedoTargetsIKHelper(m_poseBones.hand, m_poseBones.thumbProximal, m_targets.thumbNub, m_guiasDeInteraciones.guias.holdPenisHand, m_guiasDeInteraciones.guias.holdPenisPulgar);
			m_indiceIKHelper = new DedoTargetsIKHelper(m_poseBones.hand, m_poseBones.indexProximal, m_targets.indexNub, m_guiasDeInteraciones.guias.holdPenisHand, m_guiasDeInteraciones.guias.holdPenisIndice);
			if (!m_DedosIK.isAwaken)
			{
				m_DedosIK.ManualAwake();
			}
			m_DedosIK.enabled = false;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_activePelvisControl?.TryRemoverDeOwner();
			m_activePelvisControl = null;
			m_activePenisControl?.TryRemoverDeOwner();
			m_activePenisControl = null;
		}

		public void OnStart(out float timeToReachFinalPose)
		{
			m_activePelvisControl.valor.valor = true;
			m_activePenisControl.valor.valor = true;
			m_isGrabing = true;
			m_DedosIK.enabled = true;
			m_DedosIK.SetTargets(m_targets);
			m_ControlManoPelvisSwitcher.SwitchHandColliders(fingerCollidersEnabled: false);
			m_puedeTenerSensoresDeHand = m_SensoresDeMaleCharacter.puedeProducirSensoresParaManoAND.ObtenerModificadorNotNull(this);
			m_puedeTenerSensoresDeHand.valor.valor = false;
			PuppetMusclePropMods componentEnRoot = this.GetComponentEnRoot<PuppetMusclePropMods>();
			LoadModificadorDeMapping(componentEnRoot, HumanBodyBones.RightHand, this, ref m_puppetHandMappingWeightMod);
			LoadModificadorDeMapping(componentEnRoot, HumanBodyBones.RightLowerArm, this, ref m_puppetForearmMappingWeightMod);
			LoadModificadorDeMapping(componentEnRoot, HumanBodyBones.RightUpperArm, this, ref m_puppetArmMappingWeightMod);
			timeToReachFinalPose = config.timeToFinalPose;
			m_ikUpdater.onSingleIKUpdatingJustPass2 += M_ikUpdater_onSingleIKUpdatingJustPass2;
			this.grabStared?.Invoke(this);
		}

		private static void LoadModificadorDeMapping(PuppetMusclePropMods props, HumanBodyBones bone, MonoBehaviour grabPose, ref ModificadorDeFloat modificador)
		{
			modificador = (props?.Obtener(bone))?.modificables.mappingWeight.ObtenerModificadorNotNull(grabPose);
		}

		public void ObtenerPose(out HumanHandBones<Transform> pose)
		{
			pose = m_poseBones;
		}

		private void M_ikUpdater_onSingleIKUpdatingJustPass2(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (m_iKLayer.EsParaCurrentPass(m_iKOrder, ref IKEventData) && m_iKPassOrder.EsParaCurrentPassOrder(ref PassEventData))
			{
				_ = m_guiasDeInteraciones.guias;
				m_pulgarIKHelper.UpdateCurrentLocalPose();
				m_indiceIKHelper.UpdateCurrentLocalPose();
				m_pulgarIKHelper.UpdateHandPosition();
				float maxDelta = Time.deltaTime * (1f / Mathf.Clamp(config.timeToFinalPose, 0.001f, 100f)) * 4f;
				if (m_puppetHandMappingWeightMod != null)
				{
					m_puppetHandMappingWeightMod.valor.valor = Mathf.MoveTowards(m_puppetHandMappingWeightMod.valor.valor, 0f, maxDelta);
				}
				if (m_puppetForearmMappingWeightMod != null)
				{
					m_puppetForearmMappingWeightMod.valor.valor = Mathf.MoveTowards(m_puppetForearmMappingWeightMod.valor.valor, 0f, maxDelta);
				}
				if (m_puppetArmMappingWeightMod != null)
				{
					m_puppetArmMappingWeightMod.valor.valor = Mathf.MoveTowards(m_puppetArmMappingWeightMod.valor.valor, 0f, maxDelta);
				}
				m_pulgarIKHelper.ModificarPoseResultCasting(m_character.escala, ConfiguracionGlobal.layersStatic.layerDeteccionDePenes);
				m_indiceIKHelper.ModificarPoseResultCasting(m_character.escala, ConfiguracionGlobal.layersStatic.layerDeteccionDePenes);
				m_pulgarIKHelper.UpdatePoseToBones(maxDelta);
				m_indiceIKHelper.UpdatePoseToBones(maxDelta);
				this.grabUpdated?.Invoke(this);
			}
		}

		public void OnEnd()
		{
			m_activePelvisControl.valor.valor = false;
			m_activePenisControl.valor.valor = false;
			m_isGrabing = false;
			m_puedeTenerSensoresDeHand?.TryRemoverDeOwner();
			m_puedeTenerSensoresDeHand = null;
			m_DedosIK.enabled = false;
			m_DedosIK.ClearTargets();
			m_puppetHandMappingWeightMod?.TryRemoverDeOwner();
			m_puppetHandMappingWeightMod = null;
			m_puppetForearmMappingWeightMod?.TryRemoverDeOwner();
			m_puppetForearmMappingWeightMod = null;
			m_puppetArmMappingWeightMod?.TryRemoverDeOwner();
			m_puppetArmMappingWeightMod = null;
			if (m_ikUpdater != null)
			{
				m_ikUpdater.onSingleIKUpdatingJustPass2 -= M_ikUpdater_onSingleIKUpdatingJustPass2;
			}
			this.grabEnded?.Invoke(this);
		}
	}
}
