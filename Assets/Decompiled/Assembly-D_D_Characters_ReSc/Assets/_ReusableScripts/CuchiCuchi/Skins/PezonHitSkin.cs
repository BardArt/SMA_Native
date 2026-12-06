using System;
using Assets.Base.BeachGirl.Mapas.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Guias;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.SkinningShaping.SystemasLocales;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.CuchiCuchi.Chars.Controladores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Tetas;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.Skins.Colliders;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Skins
{
	public sealed class PezonHitSkin : NonSkinnedHitSkin<PezonHitSkin.Colliders>, IJoinedHitSkin, IManualCollisionable
	{
		[Serializable]
		public class Colliders : BaseColliders
		{
			public PezonCollider pezonCollider;
		}

		public bool flagUpdatePezonCollider;

		[SerializeField]
		private PezonJoint m_Joint;

		[SerializeField]
		private IKBoneCopiador m_TrasnFormFollower;

		[SerializeField]
		private BaseDeTetaSkin m_baseSkin;

		public bool activarCollisionesManuales = true;

		[SerializeField]
		private ManualCollision m_collisionesManuales;

		private CollecionDeGuiasSlaveChildOf m_guiasSlaves;

		private SysLocSkinShapeVertexTransforms m_guias;

		private ScaleChangedBroadcaster m_ScaleChangedBroadcaster;

		[ReadOnlyUI]
		[SerializeField]
		private Side m_side;

		[SerializeField]
		[ReadOnlyUI]
		private string m_guiaNameForward;

		[SerializeField]
		[ReadOnlyUI]
		private string m_guiaNameEdge;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_defaultLocalPositionDePuntaPezon;

		private ControlladorDeFemalePiel m_ControlladorDeFemalePiel;

		private ModificadorDeShapesDeFemaleSegunRopa m_ModificadorDeShapesDeFemaleSegunRopa;

		public sealed override int updateEvent5Index => 29;

		public sealed override int updateEvent3Index => 57;

		public PezonJoint joint => m_Joint;

		public ManualCollision manualCollision => m_collisionesManuales;

		public override BodyPartEnum parte => m_side switch
		{
			Side.none => throw new InvalidOperationException(), 
			Side.L => BodyPartEnum.pezon_L, 
			Side.R => BodyPartEnum.pezon_R, 
			Side.F => throw new InvalidOperationException(), 
			Side.B => throw new InvalidOperationException(), 
			_ => throw new ArgumentOutOfRangeException(), 
		};

		public RecalculableJointBase recalculableJoint => joint;

		public override Side side => m_side;

		public IKBoneCopiador boneFollower => m_TrasnFormFollower;

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (GetComponentInParent<Character>() == null)
			{
				throw new ArgumentNullException("cha", "cha null reference.");
			}
			m_collisionesManuales = new ManualCollision(rigid, new ManualCollision.Configuracion
			{
				maxAcceleration = 50f,
				penetrationToMaxAcceleration = 0.00333f,
				velocityMultiplicador = 0.1f,
				modAccPower = 0.555f,
				modVelPower = 1f,
				smoothAcc = ManualCollision.SmoothTipo.positivo,
				smoothContactDirectionSpeed = 50f,
				smoothAccSpeed = 20f
			}, () => joint.scalerBone.lossyScale.Escala());
			m_ControlladorDeFemalePiel = this.GetComponentEnRoot<ControlladorDeFemalePiel>();
			m_ModificadorDeShapesDeFemaleSegunRopa = this.GetComponentEnRoot<ModificadorDeShapesDeFemaleSegunRopa>();
			if ((bool)m_ControlladorDeFemalePiel)
			{
				m_ControlladorDeFemalePiel.pezonesTextureUpdated += M_ControlladorDeFemalePiel_pezonesTextureUpdated;
			}
			if ((bool)m_ModificadorDeShapesDeFemaleSegunRopa)
			{
				m_ModificadorDeShapesDeFemaleSegunRopa.pezonesUpdated += M_ModificadorDeShapesDeFemaleSegunRopa_pezonesUpdated;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_ControlladorDeFemalePiel)
			{
				m_ControlladorDeFemalePiel.pezonesTextureUpdated -= M_ControlladorDeFemalePiel_pezonesTextureUpdated;
			}
			if ((bool)m_ModificadorDeShapesDeFemaleSegunRopa)
			{
				m_ModificadorDeShapesDeFemaleSegunRopa.pezonesUpdated -= M_ModificadorDeShapesDeFemaleSegunRopa_pezonesUpdated;
			}
		}

		private void M_ModificadorDeShapesDeFemaleSegunRopa_pezonesUpdated(ModificadorDeShapesDeFemaleSegunRopa obj)
		{
			flagUpdatePezonCollider = true;
		}

		private void M_ControlladorDeFemalePiel_pezonesTextureUpdated(ControlladorDeFemalePiel obj)
		{
			flagUpdatePezonCollider = true;
		}

		public void Init(Side Side, Transform SkinsJointsParent, Skin VisualSkin, BaseDeTetaSkin baseSkin, MedioDeTetaSkin MedioSkin, PezonJoint.Configuracion config)
		{
			if (MedioSkin == null)
			{
				throw new ArgumentNullException("MedioSkin", "MedioSkin null reference.");
			}
			if (baseSkin == null)
			{
				throw new ArgumentNullException("baseSkin", "baseSkin null reference.");
			}
			if (SkinsJointsParent == null)
			{
				throw new ArgumentNullException("SkinsJointsParent", "SkinsJointsParent null reference.");
			}
			TetasBonesMap tetasBonesMap = Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap;
			m_baseSkin = baseSkin;
			Transform transform;
			HitPartEnum hitPartEnum;
			Side side;
			switch (Side)
			{
			case Side.none:
				throw new InvalidOperationException();
			case Side.L:
				transform = base.owner.animator.transform.FindDeepChild(tetasBonesMap.pezon.physcis.l);
				hitPartEnum = HitPartEnum.seno001_L;
				side = Side.L;
				m_guiaNameForward = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.pezon_Punta_L;
				m_guiaNameEdge = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.pezon_Lado_L;
				break;
			case Side.R:
				transform = base.owner.animator.transform.FindDeepChild(tetasBonesMap.pezon.physcis.r);
				hitPartEnum = HitPartEnum.seno001_R;
				side = Side.R;
				m_guiaNameForward = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.pezon_Punta_R;
				m_guiaNameEdge = MapaSingleton<MapaSingletonDeFemaleGuiasBody>.instance.pezon_Lado_R;
				break;
			case Side.F:
				throw new InvalidOperationException();
			case Side.B:
				throw new InvalidOperationException();
			default:
				throw new ArgumentOutOfRangeException();
			}
			base.autoFollowTarget = false;
			m_side = Side;
			Transform transform2 = SkinsJointsParent.CreateChild("PezonJoint_" + side);
			Transform transform3 = base.owner.animator.transform.FindDeepChild(tetasBonesMap.pezon.physcis.Get_FullName(side));
			m_TrasnFormFollower = transform3.GetComponentNotNull<IKBoneCopiador>();
			m_TrasnFormFollower.Init(GlobalUpdater.UpdateType.yieldFixedUpdate2, rigid.transform, followScale: false);
			m_Joint = transform2.gameObject.AddComponent<PezonJoint>();
			m_Joint.Init(this, config, rigid.transform, MedioSkin.rigid, baseSkin, transform3);
			m_Joint.stared += M_Joint_stared;
			base.colliders.pezonCollider = PezonCollider.Crear<PezonCollider>(this, m_TrasnFormFollower.transform, base.transform);
			base.colliders.pezonCollider.followPosition = false;
			base.colliders.pezonCollider.followRotation = false;
			base.colliders.pezonCollider.followScale = false;
			Animator bodyAnimator = this.GetRoot().bodyAnimator;
			Renderer renderer = MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerRenderer(bodyAnimator, MapaSingleton<MapaSingletonDeMainSkins>.instance.body);
			m_guias = renderer.GetComponentInChildren<SysLocSkinShapeVertexTransforms>();
			if (m_guias == null)
			{
				throw new ArgumentNullException("m_guias", "m_guias null reference.");
			}
			if (!m_guias.initiated)
			{
				m_guias.Initiate();
			}
			m_guiasSlaves = renderer.GetComponentInChildren<CollecionDeGuiasSlaveChildOf>();
			if (m_guiasSlaves == null)
			{
				throw new ArgumentNullException("m_gum_guiasSlavesias", "m_guiasSlaves null reference.");
			}
			if (!m_guiasSlaves.guiasPorNombreDeMaestro.TryGetValue(m_guiaNameForward, out var value))
			{
				throw new InvalidOperationException("no se encontro guia maestra: " + m_guiaNameForward);
			}
			Transform transform4 = (Transform)value;
			if (!m_guias.transPorNombre.TryGetValue(m_guiaNameForward, out var value2))
			{
				throw new InvalidOperationException("no se encontro guia: " + m_guiaNameForward);
			}
			m_defaultLocalPositionDePuntaPezon = transform4.InverseTransformPoint(value2.position);
			Transform scaler = base.owner.animator.transform.FindDeepChild(tetasBonesMap.pezon.def.Get_FullName(side));
			LoadBroadcasters(scaler);
			Init(hitPartEnum, transform, VisualSkin);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				if (!joint.gameObject.activeSelf)
				{
					joint.gameObject.SetActive(value: true);
				}
				if (!joint.enabled)
				{
					joint.enabled = true;
				}
				m_TrasnFormFollower.enabled = true;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (!quitting)
			{
				if (joint.gameObject.activeSelf)
				{
					joint.gameObject.SetActive(value: false);
				}
				if (joint.enabled)
				{
					joint.enabled = false;
				}
				m_TrasnFormFollower.enabled = false;
			}
		}

		private void LoadBroadcasters(Transform scaler)
		{
			m_ScaleChangedBroadcaster = this.GetComponentNotNull<ScaleChangedBroadcaster>();
			m_ScaleChangedBroadcaster.AddTarget(scaler);
			m_ScaleChangedBroadcaster.updateEvent = GlobalUpdater.UpdateType.update1;
			m_ScaleChangedBroadcaster.ScaleChanged += M_ScaleChangedBroadcaster_ScaleChanged;
		}

		private void M_ScaleChangedBroadcaster_ScaleChanged(ScaleChangedBroadcaster.Target target)
		{
			flagUpdatePezonCollider = true;
		}

		protected override PhysicsMaterial ObtenerClonePhysicMaterial()
		{
			return UnityEngine.Object.Instantiate(Singleton<ColecionDePhysicsMaterials>.instance.pezones);
		}

		protected sealed override void OnEnter(Colision collision)
		{
			base.OnEnter(collision);
			if (activarCollisionesManuales)
			{
				m_collisionesManuales.OnCollision(collision.rigidbodyChocandonos, collision.colliderChocandonos, collision.data.impulse, collision.point.ObtenerVectorGlobal());
			}
		}

		protected sealed override void OnStay(Colision collision)
		{
			base.OnStay(collision);
			if (activarCollisionesManuales)
			{
				m_collisionesManuales.OnCollision(collision.rigidbodyChocandonos, collision.colliderChocandonos, collision.data.impulse, collision.point.ObtenerVectorGlobal());
			}
		}

		public sealed override void OnUpdateEvent5()
		{
			if (activarCollisionesManuales)
			{
				m_collisionesManuales.AfterCollisions();
			}
		}

		public sealed override void OnUpdateEvent3()
		{
			if (flagUpdatePezonCollider)
			{
				flagUpdatePezonCollider = false;
				UpdateCollider();
			}
		}

		public void UpdateCollider()
		{
			if (!m_guias.transPorNombre.TryGetValue(m_guiaNameForward, out var value))
			{
				throw new InvalidOperationException();
			}
			if (!m_guias.transPorNombre.TryGetValue(m_guiaNameEdge, out var value2))
			{
				throw new InvalidOperationException();
			}
			Vector3 forward = value.forward;
			Vector3 position = value.position;
			Vector3 position2 = value2.position;
			Vector3 a = Math3d.ProjectPointOnLine(position, forward, position2);
			float radiusAsMod = Mathf.Max(Vector3.Distance(a, position2), Vector3.Distance(a, position));
			base.colliders.pezonCollider.SetRadiusAsMod(radiusAsMod);
			if (!m_guiasSlaves.guiasPorNombreDeMaestro.TryGetValue(m_guiaNameForward, out var value3))
			{
				throw new InvalidOperationException();
			}
			Transform transform = (Transform)value3;
			base.colliders.pezonCollider.transform.position = base.boneTarget.TransformPoint(m_defaultLocalPositionDePuntaPezon) + (transform.position - base.boneTarget.position);
			joint.SetCenterOffMass();
		}

		private void M_Joint_stared(object obj)
		{
			base.colliders.pezonCollider.FollowTarget(force: true);
			m_baseSkin.UpdateBraState();
		}

		public void Suavizar(float springVal, float damperVal, bool silence, UnityEngine.Object sourceObj)
		{
			if (!recalculableJoint.isStared)
			{
				throw new NotSupportedException("Joint no ha comenzado");
			}
			recalculableJoint.suavizaciones.suavisable.ObtenerModificadorNotNull(sourceObj).SetAllTo(springVal, damperVal, silence);
		}

		public void DejarDeSuavizar(UnityEngine.Object sourceObj)
		{
			if (!recalculableJoint.isStared)
			{
				throw new NotSupportedException("Joint no ha comenzado");
			}
			recalculableJoint.suavizaciones.suavisable.RemoverModificador(sourceObj);
		}

		public void Distanciar(float pezonDistanceMod, bool silence, UnityEngine.Object sourceObj)
		{
			if (!recalculableJoint.isStared)
			{
				throw new NotSupportedException("Joint no ha comenzado");
			}
			recalculableJoint.estiraciones.estirable.ObtenerModificadorNotNull(sourceObj).SetZTargetPositionTo(pezonDistanceMod, silence);
		}

		public void DejarDeDistanciar(UnityEngine.Object sourceObj)
		{
			if (!recalculableJoint.isStared)
			{
				throw new NotSupportedException("Joint no ha comenzado");
			}
			recalculableJoint.estiraciones.estirable.RemoverModificador(sourceObj);
		}
	}
}
