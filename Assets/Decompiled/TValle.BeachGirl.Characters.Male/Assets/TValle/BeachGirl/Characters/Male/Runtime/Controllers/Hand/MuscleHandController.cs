using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using Assets._ReusableScripts.Globales.Mapas;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers.Hand
{
	public sealed class MuscleHandController : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class MuscleState
		{
			public Vector3 localPosition;

			public Quaternion localRotation;

			public Vector3 localScale;

			public void Save(Muscle mucle)
			{
				Transform transform = mucle.rigidbody.transform;
				localPosition = transform.localPosition;
				localRotation = transform.localRotation;
				localScale = transform.localScale;
			}

			public void Load(Muscle mucle)
			{
				Transform transform = mucle.rigidbody.transform;
				transform.localPosition = localPosition;
				transform.localRotation = localRotation;
				transform.localScale = localScale;
			}
		}

		[Serializable]
		public class ArmsState<T>
		{
			public T arms;

			public T forearms;

			public T hands;
		}

		[Serializable]
		public struct PropState
		{
			[Range(0f, 1f)]
			public float mappingWeight;

			[Range(0f, 1f)]
			public float pinWeight;

			[Range(0f, 1f)]
			public float muscleWeight;

			[Range(0f, 1f)]
			public float muscleDamper;

			public void LoadFrom(Muscle.Props prop)
			{
				mappingWeight = prop.mappingWeight;
				pinWeight = prop.pinWeight;
				muscleWeight = prop.muscleWeight;
				muscleDamper = prop.muscleDamper;
			}

			public void SaveTo(Muscle.Props prop)
			{
				prop.mappingWeight = mappingWeight;
				prop.pinWeight = pinWeight;
				prop.muscleWeight = muscleWeight;
				prop.muscleDamper = muscleDamper;
			}
		}

		[Serializable]
		public class MusclesConfig
		{
			public float maxArmsMappingWeight = 0.9f;

			public float massMod = 0.1f;

			public float maxDepenetrationVelocity = 2f;

			public float contactOffsetMod = 1f;

			public float armSpring = 6.125f;

			public float forearmSpring = 6.125f;

			public float handSpring = 1.225f;

			public float armDamper = 15f;

			public float forearmDamper = 15f;

			public float handDamper = 1f;

			public float contactMassMod = 1f;
		}

		[Serializable]
		public class Config
		{
			[NonSerialized]
			[Obsolete("", true)]
			public float maxDepenetrationVelocity = 2f;
		}

		[ReadOnlyUI]
		public MusclesConfig currentMusclesConfig;

		[Header("TODO: Parar estos config a mapa")]
		[SerializeField]
		private MusclesConfig m_massageConfig = new MusclesConfig();

		[SerializeField]
		private MusclesConfig m_fingerConfig = new MusclesConfig
		{
			maxArmsMappingWeight = 1f,
			massMod = 0.0333f,
			armSpring = 60f,
			forearmSpring = 60f,
			handSpring = 10f,
			armDamper = 6f,
			forearmDamper = 6f,
			handDamper = 1f
		};

		[SerializeField]
		private MusclesConfig m_cameraConfig = new MusclesConfig
		{
			maxArmsMappingWeight = 1f,
			massMod = 1f,
			armSpring = 1f,
			forearmSpring = 1f,
			handSpring = 1f,
			armDamper = 1f,
			forearmDamper = 1f,
			handDamper = 1f
		};

		[SerializeField]
		private MusclesConfig m_pickConfig = new MusclesConfig
		{
			maxArmsMappingWeight = 1f,
			massMod = 0.0333f,
			maxDepenetrationVelocity = 0.75f,
			armSpring = 15f,
			forearmSpring = 15f,
			handSpring = 50f,
			armDamper = 10f,
			forearmDamper = 10f,
			handDamper = 20f,
			contactOffsetMod = 1f
		};

		[SerializeField]
		private MusclesConfig m_massageConfigV10 = new MusclesConfig
		{
			maxDepenetrationVelocity = 3f,
			maxArmsMappingWeight = 1f,
			massMod = 1f,
			armSpring = 200f,
			forearmSpring = 200f,
			handSpring = 33.333f,
			armDamper = 100f,
			forearmDamper = 100f,
			handDamper = 16.666f,
			contactMassMod = 0.05f
		};

		[SerializeField]
		private MusclesConfig m_fingerConfigV10 = new MusclesConfig
		{
			maxDepenetrationVelocity = 3f,
			maxArmsMappingWeight = 1f,
			massMod = 1f,
			armSpring = 400f,
			forearmSpring = 400f,
			handSpring = 66.666f,
			armDamper = 200f,
			forearmDamper = 200f,
			handDamper = 33.333f,
			contactMassMod = 0.05f
		};

		[SerializeField]
		private MusclesConfig m_cameraConfigV10 = new MusclesConfig
		{
			maxArmsMappingWeight = 1f,
			massMod = 1f,
			armSpring = 60f,
			forearmSpring = 60f,
			handSpring = 10f,
			armDamper = 6f,
			forearmDamper = 6f,
			handDamper = 1f,
			contactMassMod = 0.05f
		};

		[Space]
		[Space]
		[Space]
		public Side side;

		public Config config = new Config();

		public bool usandoManoConstante;

		public bool usandoManoFlag;

		private bool? m_lastState;

		private PuppetMaster m_PuppetMaster;

		private PuppetMusclePropMods m_PuppetMusclePropMods;

		private Rigidbody kinematicoCopiaDeSpine2;

		[SerializeField]
		private ArmsState<float> defualtMasas = new ArmsState<float>();

		[SerializeField]
		private ArmsState<float> defualtDepenetration = new ArmsState<float>();

		[SerializeField]
		private ArmsState<List<float>> defualtContactOffset = new ArmsState<List<float>>();

		[SerializeField]
		private ArmsState<int> defaultLayer = new ArmsState<int>();

		[SerializeField]
		private ArmsState<PropState> m_beforeShowingState = new ArmsState<PropState>();

		private Muscle m_spine2Muscle;

		private Muscle m_armsMuscle;

		private Muscle m_forearmsMuscle;

		private Muscle m_handMuscle;

		private Character m_character;

		private MuscleState m_handInitialState = new MuscleState();

		private MuscleState m_forearmInitialState = new MuscleState();

		private MuscleState m_armInitialState = new MuscleState();

		private MuscleState m_spine2InitialState = new MuscleState();

		private MuscleState m_handCurrentState = new MuscleState();

		private MuscleState m_forearmCurrentState = new MuscleState();

		private MuscleState m_armCurrentState = new MuscleState();

		private MuscleState m_spine2CurrentState = new MuscleState();

		private ModificadorDeFloat m_transferToSkinMassModHand;

		private ModificadorDeFloat m_transferToSkinMassModForeArm;

		private ModificadorDeFloat m_transferToSkinMassModArm;

		private ModificadorDeFloat m_physcisMassModHand;

		private ModificadorDeFloat m_physcisMassModForeArm;

		private ModificadorDeFloat m_physcisMassModArm;

		private ModificadorDeFloat m_springModHand;

		private ModificadorDeFloat m_springModForeArm;

		private ModificadorDeFloat m_springModArm;

		private ModificadorDeFloat m_damperModHand;

		private ModificadorDeFloat m_damperModForeArm;

		private ModificadorDeFloat m_damperModArm;

		private ModificadorDeFloat m_mappingMaxHand;

		private ModificadorDeFloat m_mappingMaxForeArm;

		private ModificadorDeFloat m_mappingMaxArm;

		private ModificadorDeFloat m_pinMinHand;

		private HandControllerV2 m_HandController;

		private PuppetExtraColliders m_PuppetExtraColliders;

		private CreadorDeCollidersParaManos m_boneColliders;

		private ModificadorDeMasaDeContactosUser m_contactsMassHand;

		private ModificadorDeMasaDeContactosUser m_contactsMassForeArm;

		private ModificadorDeMasaDeContactosUser m_contactsMassArm;

		private ModificadorDeFloat m_contactsMassModHand;

		private ModificadorDeFloat m_contactsMassModForeArm;

		private ModificadorDeFloat m_contactsMassModArm;

		public override int updateEvent1Index => 81;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_PuppetMaster = m_character.GetComponentInChildren<PuppetMaster>();
			if (m_PuppetMaster == null)
			{
				throw new ArgumentNullException("m_PuppetMaster", "m_PuppetMaster null reference.");
			}
			m_PuppetMusclePropMods = m_character.GetComponentInChildren<PuppetMusclePropMods>();
			if (m_PuppetMusclePropMods == null)
			{
				throw new ArgumentNullException("m_PuppetMusclePropMods", "m_PuppetMusclePropMods null reference.");
			}
			m_PuppetExtraColliders = m_character.GetComponentInChildren<PuppetExtraColliders>();
			if (m_PuppetExtraColliders == null)
			{
				throw new ArgumentNullException("m_PuppetExtraColliders", "m_PuppetExtraColliders null reference.");
			}
			m_HandController = GetComponentInChildren<HandControllerV2>();
			if (m_HandController == null)
			{
				throw new ArgumentNullException("m_HandController", "m_HandController null reference.");
			}
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPostInitiatePuppet));
			m_PuppetExtraColliders.stared += M_PuppetExtraColliders_stared;
			SetManualStart();
		}

		private void M_PuppetExtraColliders_stared(object sender)
		{
			if (m_PuppetMaster.initiated)
			{
				Init();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			LoadDefaultsMuscleStates();
		}

		private void OnPostInitiatePuppet()
		{
			if (m_PuppetExtraColliders.isStared)
			{
				Init();
			}
		}

		private void Init()
		{
			if (base.isStared)
			{
				throw new NotSupportedException();
			}
			PuppetMaster puppetMaster = m_PuppetMaster;
			puppetMaster.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(puppetMaster.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPostInitiatePuppet));
			HumanBodyBones bone;
			HumanBodyBones bone2;
			HumanBodyBones bone3;
			switch (side)
			{
			case Side.L:
				bone = HumanBodyBones.LeftHand;
				bone2 = HumanBodyBones.LeftLowerArm;
				bone3 = HumanBodyBones.LeftUpperArm;
				m_boneColliders = m_PuppetExtraColliders.CreadorDeCollidersParaManosL;
				break;
			case Side.R:
				bone = HumanBodyBones.RightHand;
				bone2 = HumanBodyBones.RightLowerArm;
				bone3 = HumanBodyBones.RightUpperArm;
				m_boneColliders = m_PuppetExtraColliders.CreadorDeCollidersParaManosR;
				break;
			case Side.none:
			case Side.F:
			case Side.B:
				throw new NotSupportedException();
			default:
				throw new ArgumentOutOfRangeException();
			}
			m_spine2Muscle = m_PuppetMaster.GetMuscle(m_character.bodyAnimator, HumanBodyBones.Chest);
			m_armsMuscle = m_PuppetMaster.GetMuscle(m_character.bodyAnimator, bone3);
			m_forearmsMuscle = m_PuppetMaster.GetMuscle(m_character.bodyAnimator, bone2);
			m_handMuscle = m_PuppetMaster.GetMuscle(m_character.bodyAnimator, bone);
			kinematicoCopiaDeSpine2 = m_spine2Muscle.rigidbody.transform.CreateChild("Kinematic_" + m_spine2Muscle.name).gameObject.AddComponent<Rigidbody>();
			kinematicoCopiaDeSpine2.useGravity = false;
			kinematicoCopiaDeSpine2.isKinematic = true;
			kinematicoCopiaDeSpine2.gameObject.layer = MapaSingleton<ConfiguracionGlobal>.instance.layers.ignoreAll;
			m_spine2InitialState.Save(m_spine2Muscle);
			m_armInitialState.Save(m_armsMuscle);
			m_forearmInitialState.Save(m_forearmsMuscle);
			m_handInitialState.Save(m_handMuscle);
			m_transferToSkinMassModHand = m_handMuscle.rigidbody.GetComponentNotNull<MassModifier>().modificable.ObtenerModificadorNotNull(this);
			m_transferToSkinMassModForeArm = m_forearmsMuscle.rigidbody.GetComponentNotNull<MassModifier>().modificable.ObtenerModificadorNotNull(this);
			m_transferToSkinMassModArm = m_armsMuscle.rigidbody.GetComponentNotNull<MassModifier>().modificable.ObtenerModificadorNotNull(this);
			PuppetMusclePropMods.PropModificables propModificables = m_PuppetMusclePropMods.Obtener(m_armsMuscle);
			PuppetMusclePropMods.PropModificables propModificables2 = m_PuppetMusclePropMods.Obtener(m_forearmsMuscle);
			PuppetMusclePropMods.PropModificables propModificables3 = m_PuppetMusclePropMods.Obtener(m_handMuscle);
			m_physcisMassModHand = propModificables3.modificables.muscleMass.ObtenerModificadorNotNull(this);
			m_physcisMassModForeArm = propModificables2.modificables.muscleMass.ObtenerModificadorNotNull(this);
			m_physcisMassModArm = propModificables.modificables.muscleMass.ObtenerModificadorNotNull(this);
			m_springModHand = propModificables3.modificables.muscleWeight.ObtenerModificadorNotNull(this);
			m_springModForeArm = propModificables2.modificables.muscleWeight.ObtenerModificadorNotNull(this);
			m_springModArm = propModificables.modificables.muscleWeight.ObtenerModificadorNotNull(this);
			m_damperModHand = propModificables3.modificables.muscleDamper.ObtenerModificadorNotNull(this);
			m_damperModForeArm = propModificables2.modificables.muscleDamper.ObtenerModificadorNotNull(this);
			m_damperModArm = propModificables.modificables.muscleDamper.ObtenerModificadorNotNull(this);
			m_mappingMaxHand = propModificables3.valoresMaximos.mappingWeight.ObtenerModificadorNotNull(this);
			m_mappingMaxForeArm = propModificables2.valoresMaximos.mappingWeight.ObtenerModificadorNotNull(this);
			m_mappingMaxArm = propModificables.valoresMaximos.mappingWeight.ObtenerModificadorNotNull(this);
			m_pinMinHand = propModificables3.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
			m_contactsMassHand = m_boneColliders.rootToColliders.GetComponentNotNull<ModificadorDeMasaDeContactosUser>();
			m_contactsMassForeArm = m_forearmsMuscle.rigidbody.GetComponentNotNull<ModificadorDeMasaDeContactosUser>();
			m_contactsMassArm = m_armsMuscle.rigidbody.GetComponentNotNull<ModificadorDeMasaDeContactosUser>();
			if (!m_contactsMassHand.isInitiated)
			{
				m_contactsMassHand.InitializedIgnoring();
			}
			if (!m_contactsMassForeArm.isInitiated)
			{
				m_contactsMassForeArm.InitializedIgnoring();
			}
			if (!m_contactsMassArm.isInitiated)
			{
				m_contactsMassArm.InitializedIgnoring();
			}
			m_contactsMassModHand = m_contactsMassHand.massScaleModificable.ObtenerModificadorNotNull(this);
			m_contactsMassModForeArm = m_contactsMassForeArm.massScaleModificable.ObtenerModificadorNotNull(this);
			m_contactsMassModArm = m_contactsMassArm.massScaleModificable.ObtenerModificadorNotNull(this);
			ManualStart();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_lastState = null;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_transferToSkinMassModHand?.TryRemoverDeOwner();
			m_transferToSkinMassModForeArm?.TryRemoverDeOwner();
			m_transferToSkinMassModArm?.TryRemoverDeOwner();
			m_physcisMassModHand?.TryRemoverDeOwner();
			m_physcisMassModForeArm?.TryRemoverDeOwner();
			m_physcisMassModArm?.TryRemoverDeOwner();
			m_springModHand?.TryRemoverDeOwner();
			m_springModForeArm?.TryRemoverDeOwner();
			m_springModArm?.TryRemoverDeOwner();
			m_damperModHand?.TryRemoverDeOwner();
			m_damperModForeArm?.TryRemoverDeOwner();
			m_damperModArm?.TryRemoverDeOwner();
			m_mappingMaxHand?.TryRemoverDeOwner();
			m_mappingMaxForeArm?.TryRemoverDeOwner();
			m_mappingMaxArm?.TryRemoverDeOwner();
			m_pinMinHand?.TryRemoverDeOwner();
			m_contactsMassModHand?.TryRemoverDeOwner();
			m_contactsMassModForeArm?.TryRemoverDeOwner();
			m_contactsMassModArm?.TryRemoverDeOwner();
		}

		public void LoadDefaultsMuscleStates()
		{
			defualtMasas.arms = m_armsMuscle.rigidbody.mass;
			defualtMasas.forearms = m_forearmsMuscle.rigidbody.mass;
			defualtMasas.hands = m_handMuscle.rigidbody.mass;
			defualtDepenetration.arms = m_armsMuscle.rigidbody.maxDepenetrationVelocity;
			defualtDepenetration.forearms = m_forearmsMuscle.rigidbody.maxDepenetrationVelocity;
			defualtDepenetration.hands = m_handMuscle.rigidbody.maxDepenetrationVelocity;
			defualtContactOffset.arms = (from c in m_armsMuscle.rigidbody.GetComponentsInChildren<Collider>()
				select c.contactOffset).ToList();
			defualtContactOffset.forearms = (from c in m_forearmsMuscle.rigidbody.GetComponentsInChildren<Collider>()
				select c.contactOffset).ToList();
			defualtContactOffset.hands = (from c in m_handMuscle.rigidbody.GetComponentsInChildren<Collider>()
				select c.contactOffset).ToList();
			defaultLayer.arms = m_armsMuscle.rigidbody.gameObject.layer;
			defaultLayer.forearms = m_forearmsMuscle.rigidbody.gameObject.layer;
			defaultLayer.hands = m_handMuscle.rigidbody.gameObject.layer;
			m_beforeShowingState.arms.LoadFrom(m_armsMuscle.props);
			m_beforeShowingState.forearms.LoadFrom(m_forearmsMuscle.props);
			m_beforeShowingState.hands.LoadFrom(m_handMuscle.props);
		}

		public void ClearLastState()
		{
			m_lastState = null;
		}

		public override void OnUpdateEvent1()
		{
			bool flag = usandoManoFlag || usandoManoConstante;
			try
			{
				if (m_lastState.HasValue && flag == m_lastState.Value)
				{
					return;
				}
				IgnorarCollisionesDeMusculos(m_handMuscle, !flag);
				IgnorarCollisionesDeMusculos(m_armsMuscle, !flag);
				IgnorarCollisionesDeMusculos(m_forearmsMuscle, !flag);
				m_spine2CurrentState.Save(m_spine2Muscle);
				m_armCurrentState.Save(m_armsMuscle);
				m_forearmCurrentState.Save(m_forearmsMuscle);
				m_handCurrentState.Save(m_handMuscle);
				m_spine2InitialState.Load(m_spine2Muscle);
				m_armInitialState.Load(m_armsMuscle);
				m_forearmInitialState.Load(m_forearmsMuscle);
				m_handInitialState.Load(m_handMuscle);
				if (flag)
				{
					switch (m_HandController.tipoDePose)
					{
					case HandTipoDePose.massage:
					case HandTipoDePose.grab:
						currentMusclesConfig = m_massageConfigV10;
						break;
					case HandTipoDePose.finger:
						currentMusclesConfig = m_fingerConfigV10;
						break;
					case HandTipoDePose.phoneCam:
					case HandTipoDePose.camera:
						currentMusclesConfig = m_cameraConfigV10;
						break;
					default:
						throw new ArgumentOutOfRangeException(m_HandController.tipoDePose.ToString());
					}
					float num = defualtMasas.hands + defualtMasas.arms + defualtMasas.forearms;
					float num2 = 1f / currentMusclesConfig.massMod;
					m_transferToSkinMassModHand.valor.valor = num2 * (num / defualtMasas.hands * 0.25f);
					m_transferToSkinMassModForeArm.valor.valor = num2;
					m_transferToSkinMassModArm.valor.valor = num2;
					float muscleSpring = m_PuppetMaster.muscleSpring;
					float muscleDamper = m_PuppetMaster.muscleDamper;
					m_physcisMassModArm.valor.valor = (m_physcisMassModForeArm.valor.valor = (m_physcisMassModHand.valor.valor = currentMusclesConfig.massMod));
					double num3 = m_character.escala;
					num3 = num3 * num3 * num3;
					float num4 = Mathf.Lerp(1f, (float)num3, 0.8f);
					m_springModHand.valor.valor = currentMusclesConfig.handSpring / muscleSpring * num4;
					m_springModForeArm.valor.valor = currentMusclesConfig.forearmSpring / muscleSpring * num4;
					m_springModArm.valor.valor = currentMusclesConfig.armSpring / muscleSpring * num4;
					m_damperModHand.valor.valor = currentMusclesConfig.handDamper / muscleDamper * num4;
					m_damperModForeArm.valor.valor = currentMusclesConfig.forearmDamper / muscleDamper * num4;
					m_damperModArm.valor.valor = currentMusclesConfig.armDamper / muscleDamper * num4;
					m_mappingMaxHand.valor.valor = (m_mappingMaxForeArm.valor.valor = (m_mappingMaxArm.valor.valor = currentMusclesConfig.maxArmsMappingWeight));
					m_pinMinHand.valor.valor = 1f;
					Rigidbody rigidbody = m_armsMuscle.rigidbody;
					Rigidbody rigidbody2 = m_forearmsMuscle.rigidbody;
					float num5 = (m_handMuscle.rigidbody.maxDepenetrationVelocity = currentMusclesConfig.maxDepenetrationVelocity);
					float maxDepenetrationVelocity2 = (rigidbody2.maxDepenetrationVelocity = num5);
					rigidbody.maxDepenetrationVelocity = maxDepenetrationVelocity2;
					m_handMuscle.rigidbody.transform.ExecDeepChild(delegate(Transform t)
					{
						if (t.gameObject.tag == "Untagged" && t.gameObject.layer == defaultLayer.hands)
						{
							t.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.touchingHand;
						}
					});
					m_forearmsMuscle.rigidbody.transform.ExecDeepChild(delegate(Transform t)
					{
						if (t.gameObject.tag == "Untagged" && t.gameObject.layer == defaultLayer.forearms)
						{
							t.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.touchingHand;
						}
					});
					m_armsMuscle.rigidbody.transform.ExecDeepChild(delegate(Transform t)
					{
						if (t.gameObject.tag == "Untagged" && t.gameObject.layer == defaultLayer.arms)
						{
							t.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.touchingHand;
						}
					});
					Rigidbody rigidbody3 = m_armsMuscle.rigidbody;
					Rigidbody rigidbody4 = m_forearmsMuscle.rigidbody;
					int num7 = (m_handMuscle.rigidbody.solverIterations = m_PuppetMaster.solverIterationCount);
					int solverIterations = (rigidbody4.solverIterations = num7);
					rigidbody3.solverIterations = solverIterations;
					SetContactOffset(m_armsMuscle.rigidbody, defualtContactOffset.arms, currentMusclesConfig.contactOffsetMod);
					SetContactOffset(m_forearmsMuscle.rigidbody, defualtContactOffset.forearms, currentMusclesConfig.contactOffsetMod);
					SetContactOffset(m_handMuscle.rigidbody, defualtContactOffset.hands, currentMusclesConfig.contactOffsetMod);
					Rigidbody rigidbody5 = m_handMuscle.rigidbody;
					Rigidbody rigidbody6 = m_armsMuscle.rigidbody;
					bool flag2 = (m_forearmsMuscle.rigidbody.useGravity = false);
					bool useGravity = (rigidbody6.useGravity = flag2);
					rigidbody5.useGravity = useGravity;
					m_armsMuscle.joint.connectedBody = kinematicoCopiaDeSpine2;
					m_contactsMassModHand.valor.valor = (m_contactsMassModForeArm.valor.valor = (m_contactsMassModArm.valor.valor = currentMusclesConfig.contactMassMod));
				}
				else
				{
					m_transferToSkinMassModHand.valor.valor = 1f;
					m_transferToSkinMassModForeArm.valor.valor = 1f;
					m_transferToSkinMassModArm.valor.valor = 1f;
					m_physcisMassModArm.valor.valor = (m_physcisMassModForeArm.valor.valor = (m_physcisMassModHand.valor.valor = 1f));
					m_springModArm.valor.valor = (m_springModForeArm.valor.valor = (m_springModHand.valor.valor = 1f));
					m_damperModArm.valor.valor = (m_damperModForeArm.valor.valor = (m_damperModHand.valor.valor = 1f));
					m_mappingMaxHand.valor.valor = (m_mappingMaxForeArm.valor.valor = (m_mappingMaxArm.valor.valor = 1f));
					m_pinMinHand.valor.valor = 0f;
					m_armsMuscle.rigidbody.maxDepenetrationVelocity = defualtDepenetration.arms;
					m_forearmsMuscle.rigidbody.maxDepenetrationVelocity = defualtDepenetration.forearms;
					m_handMuscle.rigidbody.maxDepenetrationVelocity = defualtDepenetration.hands;
					SetContactOffset(m_armsMuscle.rigidbody, defualtContactOffset.arms, 1f);
					SetContactOffset(m_forearmsMuscle.rigidbody, defualtContactOffset.forearms, 1f);
					SetContactOffset(m_handMuscle.rigidbody, defualtContactOffset.hands, 1f);
					m_handMuscle.rigidbody.transform.ExecDeepChild(delegate(Transform t)
					{
						if (t.gameObject.tag == "Untagged" && t.gameObject.layer == Singleton<ConfiguracionGeneral>.instance.layers.touchingHand)
						{
							t.gameObject.layer = defaultLayer.hands;
						}
					});
					m_forearmsMuscle.rigidbody.transform.ExecDeepChild(delegate(Transform t)
					{
						if (t.gameObject.tag == "Untagged" && t.gameObject.layer == Singleton<ConfiguracionGeneral>.instance.layers.touchingHand)
						{
							t.gameObject.layer = defaultLayer.forearms;
						}
					});
					m_armsMuscle.rigidbody.transform.ExecDeepChild(delegate(Transform t)
					{
						if (t.gameObject.tag == "Untagged" && t.gameObject.layer == Singleton<ConfiguracionGeneral>.instance.layers.touchingHand)
						{
							t.gameObject.layer = defaultLayer.arms;
						}
					});
					Rigidbody rigidbody7 = m_armsMuscle.rigidbody;
					Rigidbody rigidbody8 = m_forearmsMuscle.rigidbody;
					int num7 = (m_handMuscle.rigidbody.solverIterations = m_PuppetMaster.solverIterationCount);
					int solverIterations = (rigidbody8.solverIterations = num7);
					rigidbody7.solverIterations = solverIterations;
					Rigidbody rigidbody9 = m_handMuscle.rigidbody;
					Rigidbody rigidbody10 = m_armsMuscle.rigidbody;
					bool flag2 = (m_forearmsMuscle.rigidbody.useGravity = true);
					bool useGravity = (rigidbody10.useGravity = flag2);
					rigidbody9.useGravity = useGravity;
					m_armsMuscle.joint.connectedBody = m_spine2Muscle.rigidbody;
					m_contactsMassModHand.valor.valor = (m_contactsMassModForeArm.valor.valor = (m_contactsMassModArm.valor.valor = 1f));
				}
				m_handMuscle.rigidbody.ResetCenterOfMass();
				m_handMuscle.rigidbody.ResetInertiaTensor();
				m_spine2CurrentState.Load(m_spine2Muscle);
				m_armCurrentState.Load(m_armsMuscle);
				m_forearmCurrentState.Load(m_forearmsMuscle);
				m_handCurrentState.Load(m_handMuscle);
			}
			finally
			{
				usandoManoFlag = false;
				m_lastState = flag;
			}
		}

		private static void SetContactOffset(Rigidbody rigid, List<float> defaults, float mod)
		{
			Collider[] componentsInChildren = rigid.GetComponentsInChildren<Collider>();
			int num = Mathf.Min(componentsInChildren.Length, defaults.Count);
			for (int i = 0; i < num; i++)
			{
				componentsInChildren[i].contactOffset = defaults[i] * mod;
			}
		}

		private void IgnorarCollisionesDeMusculos(Muscle mus, bool ignorar)
		{
			for (int i = 0; i < m_PuppetMaster.muscles.Length; i++)
			{
				Muscle muscle = m_PuppetMaster.muscles[i];
				if (muscle != mus)
				{
					muscle.IgnoreCollisions(mus, ignorar);
				}
			}
		}
	}
}
