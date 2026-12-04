using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime.IK;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Clases;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using TValleCustomClases;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers
{
	public sealed class ManipuladorDeCustomPoseBones : CustomUpdatedMonobehaviourBase, IPuppetManipulator
	{
		public class ManipulandoRutinaDatos : IPuppetManipulatorData
		{
			public enum Tipo
			{
				None,
				rotate,
				move
			}

			public enum IkTipo
			{
				None,
				armsOrLegs,
				handFeet,
				elbowKnee,
				toPinBones
			}

			public ManipulablePorManipulador a;

			public ModificadorDeBool deshabilitadondoParaTocarMod;

			public Camera handMaleCamera;

			public PrepararCustomPoseOnEditMode prepararCustomPoseOnEditMode;

			public GizmosDeSkeleton skeletonGizmos;

			public HitSkinBasica tomandoSkin;

			public GizmoDeBoneRMInfo gizmo;

			public BoneGuiable boneGuiable;

			public LimbIKDeCustomPose[] limbIKDeCustomPoses;

			public Collider[] handColliders;

			[Obsolete("", true)]
			public int[] handCollidersDefaultLayers;

			public Muscle handMuscle;

			public FixedJoint handToGizmoJoin;

			public Tipo tipo;

			public IkTipo ikTipo;

			public bool puedeInteractuarDefecto;

			public bool puedeReaccionarDefecto;

			public bool flagToDrop;

			IPuppetManipulable IPuppetManipulatorData.manipulandoA => a;

			Camera IPuppetManipulatorData.handMaleCamera => handMaleCamera;

			GizmosDeSkeleton IPuppetManipulatorData.skeletonGizmos => skeletonGizmos;

			HitSkinBasica IPuppetManipulatorData.tomandoSkin => tomandoSkin;

			GizmoDeBoneRMInfo IPuppetManipulatorData.gizmo => gizmo;

			BoneGuiable IPuppetManipulatorData.boneGuiable => boneGuiable;

			LimbIKDeCustomPose[] IPuppetManipulatorData.limbIKDeCustomPoses => limbIKDeCustomPoses;

			Collider[] IPuppetManipulatorData.handColliders => handColliders;

			[Obsolete("", true)]
			int[] IPuppetManipulatorData.handCollidersDefaultLayers => handCollidersDefaultLayers;

			Muscle IPuppetManipulatorData.handMuscle => handMuscle;

			FixedJoint IPuppetManipulatorData.handToGizmoJoin => handToGizmoJoin;

			bool IPuppetManipulatorData.puedeInteractuarDefecto => puedeInteractuarDefecto;

			bool IPuppetManipulatorData.puedeReaccionarDefecto => puedeReaccionarDefecto;
		}

		private AnimatorCharacter m_AnimatorCharacter;

		private HandPickController m_HandPickController;

		private HandCameraControllerV2 m_HandCameraControllerV2;

		private HandUserController m_HandUserController;

		private GlobalUpdater.Corrutina m_activandoRutina;

		private GlobalUpdater.Corrutina<ManipulandoRutinaDatos> m_manipulandoRutina;

		private Vector3 m_lastTargetWorldPosition;

		private Quaternion m_lastTargetWorldRotation;

		[ReadOnlyUI]
		[SerializeField]
		private List<BodyPartEnum> m_manipulandoBodyParts = new List<BodyPartEnum>();

		private CoolDown m_grabCoolDown = new CoolDown();

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public bool manipulando
		{
			get
			{
				if (m_manipulandoRutina != null && m_manipulandoRutina.alive)
				{
					return m_manipulandoRutina.estado != null;
				}
				return false;
			}
		}

		public ManipulandoRutinaDatos manipulandoData => m_manipulandoRutina.estado;

		public ManipulablePorManipulador manipulandoDataA
		{
			get
			{
				if (!manipulando)
				{
					return null;
				}
				return m_manipulandoRutina.estado.a;
			}
		}

		bool IPuppetManipulator.manipulando => manipulando;

		IPuppetManipulatorData IPuppetManipulator.manipulandoData => manipulandoData;

		IPuppetManipulable IPuppetManipulator.manipulandoA => manipulandoDataA;

		public void Drop()
		{
			if (manipulando)
			{
				m_manipulandoRutina.estado.flagToDrop = true;
				m_grabCoolDown.ApplyNext(5f);
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_AnimatorCharacter = this.GetComponentEnRoot<AnimatorCharacter>();
			if (m_AnimatorCharacter == null)
			{
				throw new ArgumentNullException("m_AnimatorCharacter", "m_AnimatorCharacter null reference.");
			}
			m_HandPickController = this.GetComponentEnRoot<HandPickController>();
			if (m_HandPickController == null)
			{
				throw new ArgumentNullException("m_HandPickController", "m_HandPickController null reference.");
			}
			m_HandUserController = this.GetComponentEnRoot<HandUserController>();
			if (m_HandUserController == null)
			{
				throw new ArgumentNullException("m_HandUserController", "m_HandUserController null reference.");
			}
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (m_HandCameraControllerV2 == null)
			{
				m_HandCameraControllerV2 = this.GetComponentEnRoot<HandCameraControllerV2>();
				if (m_HandCameraControllerV2 == null)
				{
					yield return null;
				}
			}
			m_HandCameraControllerV2.updatingHandPosition += M_HandCameraControllerV2_updatingHandPosition;
			m_HandCameraControllerV2.updatingHandPositionPhysics += M_HandCameraControllerV2_updatingHandPosition;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				m_HandCameraControllerV2.updatingHandPosition += M_HandCameraControllerV2_updatingHandPosition;
				m_HandCameraControllerV2.updatingHandPositionPhysics += M_HandCameraControllerV2_updatingHandPosition;
			}
			m_HandUserController.updatingHandRotation += M_HandUserController_updatingHandRotation;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_HandCameraControllerV2 != null)
			{
				m_HandCameraControllerV2.updatingHandPosition -= M_HandCameraControllerV2_updatingHandPosition;
				m_HandCameraControllerV2.updatingHandPositionPhysics -= M_HandCameraControllerV2_updatingHandPosition;
			}
			if ((bool)m_HandUserController)
			{
				m_HandUserController.updatingHandRotation -= M_HandUserController_updatingHandRotation;
			}
		}

		public override void OnUpdateEvent1()
		{
			if ((m_activandoRutina != null && m_activandoRutina.ejecutandose) || !m_HandPickController.r.tomandoObjetoPhysico || !m_HandPickController.r.dedosCollisionandoContraObjetoPhysico || (m_manipulandoRutina != null && m_manipulandoRutina.alive) || m_grabCoolDown.isOn)
			{
				return;
			}
			Camera camera = Singleton<CurrentMainChar>.instance.camara?.camara;
			if (camera == null)
			{
				return;
			}
			(Collider, Vector3, Vector3, int) tuple = (from c in m_HandPickController.r.collidersTomando
				group c by c.tomando into grouping
				select (grouping.Key, grouping.FirstOrDefault().punto, grouping.FirstOrDefault().normal, grouping.Count()) into p
				orderby p.Item4 descending
				select p).FirstOrDefault();
			if (tuple.Item1 == null)
			{
				return;
			}
			HitSkinBasica hitSkinBasica = HitSkinBasica.ObtenerSkinDeCollider(tuple.Item1);
			if (hitSkinBasica == null)
			{
				return;
			}
			ManipulablePorManipulador componentEnRoot = hitSkinBasica.GetComponentEnRoot<ManipulablePorManipulador>();
			if (componentEnRoot == null)
			{
				return;
			}
			m_manipulandoBodyParts.Clear();
			if (!hitSkinBasica.TryCalcularPartesImpactadasDeCollision(tuple.Item2, -tuple.Item3, tuple.Item1, out var _, m_manipulandoBodyParts) || m_manipulandoBodyParts.Count == 0)
			{
				return;
			}
			HumanBodyBones humanBone = m_manipulandoBodyParts.First().ParseAHumanBodyBones();
			Character current = TargetChar.current;
			bool ejecutandose = false;
			PrepararCustomPoseOnEditMode prepararCustomPoseOnEditMode = null;
			GizmosDeSkeleton skeletonGizmos = null;
			CustomPosesDeFemaleCharacter customPosesDeFemaleCharacter = current?.GetComponentInChildren<CustomPosesDeFemaleCharacter>();
			customPosesDeFemaleCharacter?.ObtenerCurrent(out prepararCustomPoseOnEditMode, out skeletonGizmos, out ejecutandose);
			if (!ejecutandose)
			{
				if (customPosesDeFemaleCharacter.interacciones.ObtenerFirstEjecutandosePrimaria() == null && TargetEstaAhogada(current))
				{
					FemaleAnimController componentEnRoot2 = current.GetComponentEnRoot<FemaleAnimController>();
					if (!(componentEnRoot2 != null) || componentEnRoot2.animatedPoseID == FemaleAnimatedPoseIDs.None)
					{
						m_activandoRutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.lateUpdateCameraController, this, ActivandoRutina(current), ActivandoRutinaEnd);
					}
				}
				return;
			}
			if (!prepararCustomPoseOnEditMode.TryGetGizmoDeBoneRMInfo(esMusculo: true, isHumanBone: true, humanBone, out var g))
			{
				Debug.LogError("no se pudo consenguir GizmoDeBoneRMInfo de " + humanBone);
				return;
			}
			GizmoDeBoneRMInfo original = g;
			GizmoDeBoneRMInfo gizmoCorregido = CorrectorDeBoneGizmo(original, prepararCustomPoseOnEditMode);
			if (gizmoCorregido == null)
			{
				return;
			}
			ManipulandoRutinaDatos.Tipo tipoOriginal = ((gizmoCorregido.gizmoDeBone.boneMuscleConfig.puedeMover || gizmoCorregido.gizmoDeBone.boneMuscleConfig.puedeRotar) ? (gizmoCorregido.gizmoDeBone.boneMuscleConfig.puedeMover ? ManipulandoRutinaDatos.Tipo.move : (gizmoCorregido.gizmoDeBone.boneMuscleConfig.puedeRotar ? ManipulandoRutinaDatos.Tipo.rotate : ManipulandoRutinaDatos.Tipo.None)) : ManipulandoRutinaDatos.Tipo.None);
			tipoOriginal = CorrectorDeRotarMover(tipoOriginal, original, gizmoCorregido);
			if (tipoOriginal == ManipulandoRutinaDatos.Tipo.None)
			{
				return;
			}
			Muscle muscle = (m_HandPickController.r.currentHandler as HandPickHandler)?.targetMuscle;
			if (!(muscle?.rigidbody == null))
			{
				LimbIKDeCustomPose[] componentsInChildren = prepararCustomPoseOnEditMode.GetComponentsInChildren<LimbIKDeCustomPose>();
				LimbIKDeCustomPose limbIKDeCustomPose = componentsInChildren.FirstOrDefault((LimbIKDeCustomPose ik) => ik.armsOrLegs == gizmoCorregido.gizmoDeBone);
				LimbIKDeCustomPose limbIKDeCustomPose2 = componentsInChildren.FirstOrDefault((LimbIKDeCustomPose ik) => ik.elbowOrKnee == gizmoCorregido.gizmoDeBone);
				LimbIKDeCustomPose limbIKDeCustomPose3 = componentsInChildren.FirstOrDefault((LimbIKDeCustomPose ik) => ik.handOrFeet == gizmoCorregido.gizmoDeBone);
				LimbIKDeCustomPose[] array = componentsInChildren.Where((LimbIKDeCustomPose ik) => ik.pinOnBonesMove.Contains(gizmoCorregido.gizmoDeBone)).ToArray();
				LimbIKDeCustomPose[] limbIKDeCustomPoses;
				ManipulandoRutinaDatos.IkTipo ikTipo;
				if (limbIKDeCustomPose == null && limbIKDeCustomPose2 == null && limbIKDeCustomPose3 == null && array.Length == 0)
				{
					limbIKDeCustomPoses = null;
					ikTipo = ManipulandoRutinaDatos.IkTipo.None;
				}
				else if (array.Length != 0)
				{
					limbIKDeCustomPoses = array;
					ikTipo = ManipulandoRutinaDatos.IkTipo.toPinBones;
				}
				else if (limbIKDeCustomPose != null)
				{
					limbIKDeCustomPoses = new LimbIKDeCustomPose[1] { limbIKDeCustomPose };
					ikTipo = ManipulandoRutinaDatos.IkTipo.armsOrLegs;
				}
				else if (limbIKDeCustomPose2 != null)
				{
					limbIKDeCustomPoses = new LimbIKDeCustomPose[1] { limbIKDeCustomPose2 };
					ikTipo = ManipulandoRutinaDatos.IkTipo.elbowKnee;
				}
				else if (limbIKDeCustomPose3 != null)
				{
					limbIKDeCustomPoses = new LimbIKDeCustomPose[1] { limbIKDeCustomPose3 };
					ikTipo = ManipulandoRutinaDatos.IkTipo.handFeet;
				}
				else
				{
					limbIKDeCustomPoses = null;
					ikTipo = ManipulandoRutinaDatos.IkTipo.None;
				}
				ManipulandoRutinaDatos manipulandoRutinaDatos = new ManipulandoRutinaDatos();
				manipulandoRutinaDatos.a = componentEnRoot;
				manipulandoRutinaDatos.handMaleCamera = camera;
				manipulandoRutinaDatos.prepararCustomPoseOnEditMode = prepararCustomPoseOnEditMode;
				manipulandoRutinaDatos.skeletonGizmos = skeletonGizmos;
				manipulandoRutinaDatos.tomandoSkin = hitSkinBasica;
				manipulandoRutinaDatos.gizmo = gizmoCorregido;
				manipulandoRutinaDatos.handMuscle = muscle;
				manipulandoRutinaDatos.handColliders = muscle.rigidbody.GetComponentsInChildren<Collider>(includeInactive: true);
				manipulandoRutinaDatos.boneGuiable = gizmoCorregido.GetComponent<BoneGuiable>();
				manipulandoRutinaDatos.tipo = tipoOriginal;
				manipulandoRutinaDatos.limbIKDeCustomPoses = limbIKDeCustomPoses;
				manipulandoRutinaDatos.ikTipo = ikTipo;
				m_manipulandoRutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.lateUpdateCameraController, manipulandoRutinaDatos, this, ManipulandoRutina(manipulandoRutinaDatos), ManipulandoRutinaEnd);
			}
		}

		private ManipulandoRutinaDatos.Tipo CorrectorDeRotarMover(ManipulandoRutinaDatos.Tipo tipoOriginal, GizmoDeBoneRMInfo original, GizmoDeBoneRMInfo corregido)
		{
			if (tipoOriginal == ManipulandoRutinaDatos.Tipo.move && (original.humanBone == HumanBodyBones.LeftHand || original.humanBone == HumanBodyBones.RightHand || original.humanBone == HumanBodyBones.LeftFoot || original.humanBone == HumanBodyBones.RightFoot))
			{
				return ManipulandoRutinaDatos.Tipo.rotate;
			}
			return tipoOriginal;
		}

		private GizmoDeBoneRMInfo CorrectorDeBoneGizmo(GizmoDeBoneRMInfo original, PrepararCustomPoseOnEditMode prepararCustomPoseOnEditMode)
		{
			GizmoDeBoneRMInfo g;
			switch (original.humanBone)
			{
			case HumanBodyBones.Head:
				if (prepararCustomPoseOnEditMode.TryGetGizmoDeBoneRMInfo(esMusculo: true, isHumanBone: true, HumanBodyBones.Hips, out g))
				{
					return g;
				}
				break;
			case HumanBodyBones.LeftLowerArm:
				if (prepararCustomPoseOnEditMode.TryGetGizmoDeBoneRMInfo(esMusculo: true, isHumanBone: true, HumanBodyBones.LeftHand, out g))
				{
					return g;
				}
				break;
			case HumanBodyBones.RightLowerArm:
				if (prepararCustomPoseOnEditMode.TryGetGizmoDeBoneRMInfo(esMusculo: true, isHumanBone: true, HumanBodyBones.RightHand, out g))
				{
					return g;
				}
				break;
			case HumanBodyBones.LeftLowerLeg:
				if (prepararCustomPoseOnEditMode.TryGetGizmoDeBoneRMInfo(esMusculo: true, isHumanBone: true, HumanBodyBones.LeftFoot, out g))
				{
					return g;
				}
				break;
			case HumanBodyBones.RightLowerLeg:
				if (prepararCustomPoseOnEditMode.TryGetGizmoDeBoneRMInfo(esMusculo: true, isHumanBone: true, HumanBodyBones.RightFoot, out g))
				{
					return g;
				}
				break;
			}
			return original;
		}

		private void M_HandUserController_updatingHandRotation(ref Quaternion rotation, Quaternion beforeInputsRotation, HandUserController sender)
		{
			if (m_manipulandoRutina != null && m_manipulandoRutina.alive)
			{
				rotation = beforeInputsRotation;
			}
		}

		private void M_HandCameraControllerV2_updatingHandPosition(ref Vector3 targetWorldPosition, ref Quaternion targetWorldRotation, Transform handBone, Transform pose, HandCameraControllerV2 sender)
		{
			m_lastTargetWorldPosition = targetWorldPosition;
			m_lastTargetWorldRotation = targetWorldRotation;
		}

		private bool TargetEstaAhogada(Character target)
		{
			return target.GetComponentEnRoot<ICharacterRespirador>().ahogado;
		}

		private IEnumerator ActivandoRutina(Character targetChar)
		{
			if (!Singleton<SkeletonEditorMode>.instance.activado)
			{
				BoneGuiable.ActivateSkeletonEditorMode(targetChar, fastSwitch: true, invisibleMode: true);
			}
			yield return null;
			Singleton<SkeletonEditorMode>.instance.DesactivarParaTodos(fastSwitch: true);
			yield return null;
		}

		private void ActivandoRutinaEnd(MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			if (error != null)
			{
				Singleton<SkeletonEditorMode>.instance.DesactivarParaTodos(fastSwitch: false);
			}
		}

		private IEnumerator ManipulandoRutina(ManipulandoRutinaDatos datos)
		{
			_ = Time.time;
			datos.deshabilitadondoParaTocarMod = datos.handMuscle?.rigidbody?.GetComponent<TocanteObjeto>()?.deshabilitadoParaTocarOR?.ObtenerModificadorNotNull(this);
			if (datos.deshabilitadondoParaTocarMod != null)
			{
				datos.deshabilitadondoParaTocarMod.valor.valor = true;
			}
			else
			{
				Debug.LogError("No se encontro tocante de mano manipulante");
			}
			datos.puedeInteractuarDefecto = datos.gizmo.gizmoDeBone.boneMuscleConfig.puedeInteractuar;
			datos.puedeReaccionarDefecto = datos.gizmo.gizmoDeBone.boneMuscleConfig.puedeReaccionar;
			datos.gizmo.gizmoDeBone.boneMuscleConfig.puedeInteractuar = false;
			datos.gizmo.gizmoDeBone.boneMuscleConfig.puedeReaccionar = false;
			datos.gizmo.gizmoDeBone.OnActualizarEffectorConfig();
			Vector3 startWorldPos = m_lastTargetWorldPosition;
			Vector3 boneStartPos = datos.gizmo.gizmoDeBone.transform.position;
			Quaternion boneStartRot = datos.gizmo.gizmoDeBone.transform.rotation;
			Vector3 vector = startWorldPos - boneStartPos;
			Matrix4x4 gismoMatrix = datos.gizmo.gizmoDeBone.transform.worldToLocalMatrix;
			Vector3 interactionDirectionToStartLocal = gismoMatrix.MultiplyVector(vector);
			GameObject gameObject = datos.gizmo.gizmoDeBone.transform.CreateChild("JointToHand").gameObject;
			gameObject.AddComponent<Rigidbody>().isKinematic = true;
			datos.handToGizmoJoin = gameObject.AddComponent<FixedJoint>();
			datos.handToGizmoJoin.connectedBody = datos.handMuscle.rigidbody;
			while (true)
			{
				InputProxyFiringV2 fire = Singleton<PlayerInputProxy>.instance.fire1;
				if (datos.flagToDrop || Singleton<SkeletonEditorMode>.instance.activado || !fire.heldDown || !datos.prepararCustomPoseOnEditMode.activada || datos.tomandoSkin == null || datos.gizmo == null || datos.handMuscle?.rigidbody == null)
				{
					break;
				}
				switch (datos.tipo)
				{
				case ManipulandoRutinaDatos.Tipo.rotate:
				{
					Vector3 vector2 = m_lastTargetWorldPosition - boneStartPos;
					Vector3 toDirection = gismoMatrix.MultiplyVector(vector2);
					Quaternion quaternion = Quaternion.FromToRotation(interactionDirectionToStartLocal, toDirection);
					switch (datos.ikTipo)
					{
					case ManipulandoRutinaDatos.IkTipo.None:
						datos.gizmo.gizmoDeBone.transform.rotation = boneStartRot * quaternion;
						break;
					case ManipulandoRutinaDatos.IkTipo.toPinBones:
						datos.gizmo.gizmoDeBone.transform.rotation = boneStartRot * quaternion;
						datos.limbIKDeCustomPoses?.ForEach(delegate(LimbIKDeCustomPose ik)
						{
							ik.OnDraggingToPinBones(pinElbowOrKnee: true);
						});
						break;
					case ManipulandoRutinaDatos.IkTipo.armsOrLegs:
					case ManipulandoRutinaDatos.IkTipo.handFeet:
						datos.gizmo.gizmoDeBone.transform.rotation = boneStartRot * quaternion;
						datos.limbIKDeCustomPoses?.ForEach(delegate(LimbIKDeCustomPose ik)
						{
							ik.FollowBones();
						});
						break;
					}
					break;
				}
				case ManipulandoRutinaDatos.Tipo.move:
				{
					Vector3 offset = m_lastTargetWorldPosition - startWorldPos;
					switch (datos.ikTipo)
					{
					case ManipulandoRutinaDatos.IkTipo.None:
						datos.gizmo.gizmoDeBone.transform.position = boneStartPos + offset;
						break;
					case ManipulandoRutinaDatos.IkTipo.toPinBones:
						datos.gizmo.gizmoDeBone.transform.position = boneStartPos + offset;
						datos.limbIKDeCustomPoses?.ForEach(delegate(LimbIKDeCustomPose ik)
						{
							ik.OnDraggingToPinBones(pinElbowOrKnee: true);
						});
						break;
					case ManipulandoRutinaDatos.IkTipo.armsOrLegs:
						datos.gizmo.gizmoDeBone.transform.position = boneStartPos + offset;
						datos.limbIKDeCustomPoses?.ForEach(delegate(LimbIKDeCustomPose ik)
						{
							ik.FollowBones();
						});
						break;
					case ManipulandoRutinaDatos.IkTipo.handFeet:
						datos.limbIKDeCustomPoses?.ForEach(delegate(LimbIKDeCustomPose ik)
						{
							ik.target.position = boneStartPos + offset;
							ik.OnForceDragging();
						});
						break;
					case ManipulandoRutinaDatos.IkTipo.elbowKnee:
						datos.limbIKDeCustomPoses?.ForEach(delegate(LimbIKDeCustomPose ik)
						{
							ik.bendGoal.position = boneStartPos + offset;
							ik.OnForceDragging();
						});
						break;
					default:
						throw new ArgumentOutOfRangeException(datos.ikTipo.ToString());
					}
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(datos.tipo.ToString());
				}
				if (datos.a != null && datos.a.by != this)
				{
					datos.a.SetAsManipulated(this);
				}
				datos.boneGuiable?.poseQueExponePartesVestidas.StartOrStaySession();
				datos.boneGuiable?.RegistrarManipulandoBoneEnAI();
				yield return null;
			}
			datos.flagToDrop = false;
		}

		private void ManipulandoRutinaEnd(ManipulandoRutinaDatos datos, MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			if (!Singleton<SkeletonEditorMode>.instance.activado)
			{
				datos.skeletonGizmos.modo = GizmosDeSkeleton.ModoV2.inactivo;
			}
			datos.deshabilitadondoParaTocarMod?.TryRemoverDeOwner();
			datos.a.ClearAsManipulated();
			datos.boneGuiable?.poseQueExponePartesVestidas.TryEndSession(force: true);
			if (datos.gizmo?.gizmoDeBone != null)
			{
				datos.gizmo.gizmoDeBone.boneMuscleConfig.puedeInteractuar = datos.puedeInteractuarDefecto;
				datos.gizmo.gizmoDeBone.boneMuscleConfig.puedeReaccionar = datos.puedeReaccionarDefecto;
				datos.gizmo.gizmoDeBone.OnActualizarEffectorConfig();
			}
			if (datos.handToGizmoJoin?.gameObject != null)
			{
				UnityEngine.Object.Destroy(datos.handToGizmoJoin.gameObject);
			}
		}
	}
}
