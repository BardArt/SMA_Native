using System;
using System.Collections.Generic;
using Assets.Scripts.MeshCalcules;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets.TValle.BeachGirl.Runtime.Characteres.Props;
using Assets.TValle.BeachGirl.Runtime.Skins.Physics;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.Triangles.SkinningShaping;
using Assets.TValle.Pro.Entrevista.Runtime.Penes.AI.ReactoresDeEstimulos;
using Assets.TValle.Pro.Entrevista.Runtime.Penes.Historiales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Props;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using Assets._ReusableScripts.PhysicsScripts.Historiales;
using RootMotion.Dynamics;
using TValleCustomClases;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Penes
{
	public class Jeringa : AplicableBehaviour, IPeneSimple, IPertenecibleDeCharacter, IComponentStartable, PedidoDePhyscisBakeDeSkin.IUser
	{
		private class CookExtradata
		{
			public Vector point;

			public Vector normal;

			public HitSkinBasica pinchada;

			public Transform dominateBone;

			public Rigidbody dominateRigid;

			public Collider chocandonos;

			public float distanceAdd;

			public float angleScore;

			public float pumpScore;

			public InyectorDeCalculoDePinchazoConJeringa.CollisionData collisionData;
		}

		public enum EstadoDeInyeccionPenetracion
		{
			None,
			contacto,
			penetrando,
			aplicando
		}

		[Header("General")]
		[SerializeField]
		private Transform m_tipBone;

		[SerializeField]
		private CapsuleCollider m_agujaCollider;

		[ReadOnlyUI]
		[SerializeField]
		private float m_worldScale;

		private GrabbableProp m_grabbableProp;

		private DummyCharacterParaProps m_character;

		private JeringaAction m_pumpAccion;

		private Vector3 m_handPositionFormTipBone;

		private Quaternion m_handRotationFormTipBone;

		[Header("Aplication")]
		[SerializeField]
		[ReadOnlyUI]
		private float m_aplicatingWeight;

		private BufferedCoolDown m_buffer = new BufferedCoolDown();

		[NonSerialized]
		private bool m_applicatedFrame;

		[NonSerialized]
		private float m_lastAplicatingWeight;

		[NonSerialized]
		private HitSkinBasica m_lastPenetrando;

		private static readonly HashSet<string> m_VG_Nalgas = new HashSet<string> { "DEF_Glute.L", "DEF_Glute.R" };

		private CapsuleCollider m_tipPenetratingCollider;

		private InyectorDeCalculoDePinchazoConJeringa m_InyectorDeCalculoDePinchazoConJeringa;

		private TocanteObjeto m_tipTocante;

		private EmulatedStepVelocitySaver m_velocitySaver;

		[Header("Penetration")]
		[SerializeField]
		[ReadOnlyUI]
		private EstadoDeInyeccionPenetracion m_estadoDeInyeccionPenetracion;

		[ReadOnlyUI]
		[SerializeField]
		private SkinAndShapeTransformToTriangleSurfaceUser m_TriangleAttachmentUser;

		[ReadOnlyUI]
		[SerializeField]
		private HitSkinBasica m_penetrando;

		[ReadOnlyUI]
		[SerializeField]
		private Collider m_penetrandoCollider;

		[ReadOnlyUI]
		[SerializeField]
		private Collider m_intentadoPenetrandoCollider;

		[ReadOnlyUI]
		[SerializeField]
		private ConfigurableJoint m_penetrationJoint;

		private const float AgujaHeightBonus = 1.5f;

		private const float AgujaHeightReduccion = 0.0027781278f;

		[SerializeField]
		[ReadOnly]
		private InyectorDeCalculoDePinchazoConJeringa.CollisionData m_lastCollisionData;

		private Vector3 m_initialConectorAnchor;

		private Action m_DelayedReEnableAgujaColliderDelegate;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public Transform root => m_grabbableProp.skeletonRoot;

		public float worldScale => m_worldScale;

		public float worldMaxWidth => m_agujaCollider.radius * 2f * m_worldScale;

		public ICharacter inmediateOwner => m_character.inmediateOwner;

		public Transform tipBone => m_tipBone;

		public bool isPenetrating => m_estadoDeInyeccionPenetracion == EstadoDeInyeccionPenetracion.aplicando;

		public EstadoDeInyeccionPenetracion estadoDeInyeccionPenetracion => m_estadoDeInyeccionPenetracion;

		public HitSkinBasica penetrando => m_penetrando;

		public TocanteObjeto tipTocante => m_tipTocante;

		public event Action<float, HitSkinBasica> OnAplicating;

		private void AwakePenetrationLogic()
		{
			m_DelayedReEnableAgujaColliderDelegate = DelayedReEnableAgujaCollider;
			m_InyectorDeCalculoDePinchazoConJeringa = GetComponent<InyectorDeCalculoDePinchazoConJeringa>();
			if (m_InyectorDeCalculoDePinchazoConJeringa == null)
			{
				throw new ArgumentNullException("m_InyectorDeCalculoDePinchazoConJeringa", "m_InyectorDeCalculoDePinchazoConJeringa null reference.");
			}
			m_tipPenetratingCollider = m_tipBone.CreateChild("SkinPenetration").gameObject.AddComponent<CapsuleCollider>();
			m_tipPenetratingCollider.gameObject.layer = ConfiguracionGlobal.layersStatic.toSkinCollider;
			m_tipPenetratingCollider.direction = 2;
			m_tipPenetratingCollider.radius = m_agujaCollider.radius * 0.5f;
			m_tipPenetratingCollider.height = m_agujaCollider.height * 1.5f;
			m_tipPenetratingCollider.center = new Vector3(0f, 0f, (0f - m_tipPenetratingCollider.height) * 0.5f);
			m_tipPenetratingCollider.isTrigger = true;
			m_tipPenetratingCollider.gameObject.AddComponent<Rigidbody>().isKinematic = true;
			PuntaDeJeringaColisionable puntaDeJeringaColisionable = m_tipPenetratingCollider.gameObject.AddComponent<PuntaDeJeringaColisionable>();
			m_velocitySaver = m_tipPenetratingCollider.gameObject.AddComponent<EmulatedStepVelocitySaver>();
			puntaDeJeringaColisionable.Init(m_velocitySaver, m_tipPenetratingCollider);
			HistorialDeCollisonesEmuladasDeRigidBodies historialDeCollisonesEmuladasDeRigidBodies = m_tipPenetratingCollider.gameObject.AddComponent<HistorialDeCollisonesEmuladasDeRigidBodies>();
			m_tipTocante = m_tipPenetratingCollider.gameObject.AddComponent<TocanteObjeto>();
			m_agujaCollider.height -= 0.0027781278f;
			historialDeCollisonesEmuladasDeRigidBodies.ManualStart();
			historialDeCollisonesEmuladasDeRigidBodies.historial.collisionEnterBase += Historial_collisionEnterBase;
			historialDeCollisonesEmuladasDeRigidBodies.historial.collisionStayBase += Historial_collisionStayBase;
			historialDeCollisonesEmuladasDeRigidBodies.historial.collisionExitBase += Historial_collisionExitBase;
		}

		private void AwakeAplicandoLogic()
		{
			m_pumpAccion.fireActionUpdated += M_pumpAccion_fireActionUpdated;
			((GrabbableDefinedPropConSensores)m_grabbableProp).updatingSensoresData += Jeringa_updatingSensoresData;
		}

		private void OnDisablePenetrationLogic()
		{
			Clear();
		}

		private void OnUpdateApplication()
		{
			m_lastPenetrando = ((penetrando != null) ? penetrando : m_lastPenetrando);
			try
			{
				if (!m_buffer.IsBuffered(!m_applicatedFrame, out var _) && m_aplicatingWeight > m_lastAplicatingWeight)
				{
					try
					{
						this.OnAplicating?.Invoke(m_aplicatingWeight, m_lastPenetrando);
						return;
					}
					finally
					{
						m_lastAplicatingWeight = m_aplicatingWeight;
					}
				}
			}
			finally
			{
				m_applicatedFrame = false;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_grabbableProp = GetComponent<GrabbableProp>();
			m_pumpAccion = GetComponent<JeringaAction>();
			if (m_grabbableProp == null)
			{
				throw new ArgumentNullException("m_grabbableProp", "m_grabbableProp null reference.");
			}
			m_character = GetComponent<DummyCharacterParaProps>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			if (m_tipBone == null)
			{
				throw new ArgumentNullException("m_tipBone", "m_tipBone null reference.");
			}
			if (m_pumpAccion == null)
			{
				throw new ArgumentNullException("m_tipBone", "m_tipBone null reference.");
			}
			if (!m_grabbableProp.isAwaken)
			{
				m_grabbableProp.ManualAwake();
			}
			m_handPositionFormTipBone = m_tipBone.InverseTransformPoint(m_grabbableProp.handRInteractionTarget.transform.position);
			m_handRotationFormTipBone = Quaternion.Inverse(m_tipBone.rotation) * m_grabbableProp.handRInteractionTarget.transform.rotation;
			AwakePenetrationLogic();
			AwakeAplicandoLogic();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			OnDisablePenetrationLogic();
		}

		public void GetColliders(List<Collider> todosResult)
		{
			for (int i = 0; i < m_character.colliders.Count; i++)
			{
				Collider collider = m_character.colliders[i];
				if (collider.gameObject.activeInHierarchy)
				{
					todosResult.Add(collider);
				}
			}
		}

		public override void OnUpdateEvent1()
		{
			if (root != null)
			{
				m_worldScale = root.lossyScale.Escala();
			}
			OnUpdateApplication();
		}

		public IPenetrable TryGetPenetratingObject()
		{
			return m_penetrando;
		}

		private void Jeringa_updatingSensoresData(EmulatedSphereTrigger[] arg1, GrabbableDefinedPropConSensores arg2)
		{
			if (arg1 == null || arg1.Length < 2)
			{
				return;
			}
			EmulatedSphereTrigger emulatedSphereTrigger = arg1[0];
			EmulatedSphereTrigger emulatedSphereTrigger2 = arg1[1];
			if (emulatedSphereTrigger2 == null || emulatedSphereTrigger == null)
			{
				return;
			}
			if (m_estadoDeInyeccionPenetracion != EstadoDeInyeccionPenetracion.aplicando || m_TriangleAttachmentUser == null || !m_TriangleAttachmentUser.initiated)
			{
				emulatedSphereTrigger2.radius = (emulatedSphereTrigger.radius = 1E-05f);
				emulatedSphereTrigger.transform.localPosition = new Vector3(0f, 0f, -0.0075f);
				emulatedSphereTrigger2.transform.localPosition = new Vector3(0f, 0f, 0.0075f);
				return;
			}
			Vector3 vector = m_tipBone.InverseTransformPoint(m_TriangleAttachmentUser.constrained.position);
			emulatedSphereTrigger.transform.localPosition = new Vector3(0f, 0f, -0.0075f + vector.z);
			emulatedSphereTrigger2.transform.localPosition = new Vector3(0f, 0f, 0.0075f + vector.z);
			float num = Mathf.Max(0.02f, m_lastCollisionData.collisionVelocityMag * 0.1f);
			Vector3 normalized = (m_lastCollisionData.agujaPos - m_lastCollisionData.skinPos).normalized;
			float num2 = Vector3.Dot(m_lastCollisionData.agujaVelocity - m_lastCollisionData.skinVelocity, normalized);
			float target = 1E-05f;
			float target2 = 1E-05f;
			float num3 = 1f;
			if (num2 < 0f - num)
			{
				target = 0.01f;
			}
			else if (num2 > num)
			{
				target2 = 0.01f;
			}
			else
			{
				num3 = 0.1f;
			}
			emulatedSphereTrigger.radius = Mathf.MoveTowards(emulatedSphereTrigger.radius, target, Time.deltaTime * 0.01f * 10f * num3);
			emulatedSphereTrigger2.radius = Mathf.MoveTowards(emulatedSphereTrigger2.radius, target2, Time.deltaTime * 0.01f * 10f * num3);
		}

		private void M_pumpAccion_fireActionUpdated(float lastValue, float currentValue, float changeVelocityPerSecond, bool changed, bool increasing, GrabbablePropFireAction sender)
		{
			if (m_estadoDeInyeccionPenetracion == EstadoDeInyeccionPenetracion.aplicando && increasing && currentValue > lastValue)
			{
				m_aplicatingWeight += currentValue - lastValue;
				m_applicatedFrame = true;
			}
		}

		private void Historial_collisionEnterBase(ColisionBasicaV2 obj)
		{
			if (m_estadoDeInyeccionPenetracion == EstadoDeInyeccionPenetracion.None)
			{
				TryStartPenetration_Grabbed(obj);
			}
		}

		private void Historial_collisionStayBase(ColisionBasicaV2 obj)
		{
			switch (m_estadoDeInyeccionPenetracion)
			{
			case EstadoDeInyeccionPenetracion.None:
				TryStartPenetration_Grabbed(obj);
				break;
			case EstadoDeInyeccionPenetracion.aplicando:
				if (m_penetrandoCollider == obj.colliderChocandonos)
				{
					TryUpdatePenetration_Grabbed(obj);
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(m_estadoDeInyeccionPenetracion.ToString());
			case EstadoDeInyeccionPenetracion.contacto:
			case EstadoDeInyeccionPenetracion.penetrando:
				break;
			}
		}

		private void Historial_collisionExitBase(ColisionBasicaV2 obj)
		{
			if (m_penetrandoCollider == obj.colliderChocandonos)
			{
				Clear();
			}
			else if (m_intentadoPenetrandoCollider == obj.colliderChocandonos)
			{
				Clear();
			}
		}

		private void TryUpdatePenetration_Grabbed(ColisionBasicaV2 obj)
		{
			m_lastCollisionData = default(InyectorDeCalculoDePinchazoConJeringa.CollisionData);
			m_lastCollisionData.collisionPoint = obj.point.ObtenerVectorGlobal();
			m_lastCollisionData.collisionNormal = obj.normalDeSuperficie.ObtenerVectorGlobal();
			m_lastCollisionData.collisionVelocity = obj.velocidadEmuladaRelativa;
			m_lastCollisionData.collisionVelocityMag = m_lastCollisionData.collisionVelocity.magnitude;
			m_lastCollisionData.agujaVelocity = (obj.nosotrosVelocitySaver?.metrosPorSegundo).GetValueOrDefault();
			m_lastCollisionData.skinVelocity = (obj.otherVelocitySaver?.metrosPorSegundo).GetValueOrDefault();
			m_lastCollisionData.agujaPos = m_tipPenetratingCollider.transform.position;
			m_lastCollisionData.skinPos = obj.colliderChocandonos.transform.position;
			float pumpScore = GetPumpScore();
			m_InyectorDeCalculoDePinchazoConJeringa.UpdatePinchazo(ref m_lastCollisionData, pumpScore);
			if (m_TriangleAttachmentUser != null && m_TriangleAttachmentUser.initiated && m_penetrationJoint != null)
			{
				Vector3 connectedAnchor = CalculeJointConnectedAnchor();
				ConfigJoint(m_penetrationJoint, m_tipPenetratingCollider, connectedAnchor);
			}
		}

		private void TryStartPenetration_Grabbed(ColisionBasicaV2 obj)
		{
			if (m_grabbableProp.estado != GrabbablePropEstado.Grabbed || m_grabbableProp.agarradoPor == null)
			{
				return;
			}
			Clear();
			HitSkinBasica hitSkinBasica = HitSkinBasica.ObtenerSkinDeCollider(obj.colliderChocandonos);
			if (hitSkinBasica == null || hitSkinBasica.owner?.character == null)
			{
				return;
			}
			float penetrationAngle = Vector3.Angle(-m_tipPenetratingCollider.transform.forward, obj.normalDeSuperficie.ObtenerVectorGlobal());
			if (m_InyectorDeCalculoDePinchazoConJeringa.IgnorarPinchazoPenetracionPorAngulo(penetrationAngle, out var angleScore))
			{
				return;
			}
			m_lastCollisionData = default(InyectorDeCalculoDePinchazoConJeringa.CollisionData);
			m_lastCollisionData.collisionPoint = obj.point.ObtenerVectorGlobal();
			m_lastCollisionData.collisionNormal = obj.normalDeSuperficie.ObtenerVectorGlobal();
			m_lastCollisionData.collisionVelocity = obj.velocidadEmuladaRelativa;
			m_lastCollisionData.collisionVelocityMag = m_lastCollisionData.collisionVelocity.magnitude;
			m_lastCollisionData.agujaVelocity = (obj.nosotrosVelocitySaver?.metrosPorSegundo).GetValueOrDefault();
			m_lastCollisionData.skinVelocity = (obj.otherVelocitySaver?.metrosPorSegundo).GetValueOrDefault();
			m_lastCollisionData.agujaPos = m_tipPenetratingCollider.transform.position;
			m_lastCollisionData.skinPos = obj.colliderChocandonos.transform.position;
			float pumpScore = GetPumpScore();
			if (angleScore <= 0f)
			{
				m_InyectorDeCalculoDePinchazoConJeringa.OneTimePinchazo(hitSkinBasica.owner.character, hitSkinBasica, obj.colliderChocandonos, ref m_lastCollisionData, angleScore, pumpScore, 1f);
				return;
			}
			if (hitSkinBasica.visualSkin == null || !hitSkinBasica.visualSkin.isCookable || !hitSkinBasica.visualSkin.CheckIfIsTriangleAttachable())
			{
				m_InyectorDeCalculoDePinchazoConJeringa.OneTimePinchazo(hitSkinBasica.owner.character, hitSkinBasica, obj.colliderChocandonos, ref m_lastCollisionData, angleScore, pumpScore, 0f);
				return;
			}
			Muscle muscle = m_grabbableProp.agarradoPor?.owner?.character?.GetComponentEnRoot<PuppetMaster>()?.GetMuscle(m_grabbableProp.grabbedBySide, Muscle.GroupCompleto.Hand);
			if (muscle == null)
			{
				Debug.LogError("no se pudo obtener el musculo de ");
				return;
			}
			CookExtradata cookExtradata = new CookExtradata();
			cookExtradata.point = obj.point;
			cookExtradata.normal = obj.normalDeSuperficie;
			cookExtradata.distanceAdd = m_tipPenetratingCollider.radius * m_worldScale;
			cookExtradata.angleScore = angleScore;
			cookExtradata.pumpScore = pumpScore;
			cookExtradata.dominateBone = muscle.target;
			cookExtradata.dominateRigid = muscle.rigidbody;
			cookExtradata.chocandonos = obj.colliderChocandonos;
			cookExtradata.collisionData = m_lastCollisionData;
			cookExtradata.pinchada = hitSkinBasica;
			m_intentadoPenetrandoCollider = obj.colliderChocandonos;
			hitSkinBasica.visualSkin.Cook(this, gpu: false, cookExtradata);
			ChangeEstadoDePenetracion(EstadoDeInyeccionPenetracion.contacto);
		}

		private Vector3 CalculeJointConnectedAnchor()
		{
			Vector3 position = m_TriangleAttachmentUser.transform.position;
			Quaternion rotation = m_TriangleAttachmentUser.transform.rotation;
			float magnitude = (Math3d.ProjectPointOnLine(position, rotation * Vector3.forward, m_tipBone.position) - position).magnitude;
			Vector3 lossyScale = m_tipBone.lossyScale;
			float num = lossyScale.Escala();
			float num2 = magnitude / num;
			Vector3 initialConectorAnchor = m_initialConectorAnchor;
			Vector3 vector = Matrix4x4.TRS(position, rotation, lossyScale).MultiplyPoint3x4(m_handPositionFormTipBone);
			Vector3 vector2 = Matrix4x4.TRS(q: rotation * m_handRotationFormTipBone, pos: vector + rotation * (Vector3.forward * num2), s: lossyScale).inverse.MultiplyPoint3x4(position);
			if (num2 < 0.0025f)
			{
				return initialConectorAnchor;
			}
			if (num2 < 0.01f)
			{
				float t = Mathf.InverseLerp(0.0025f, 0.01f, num2);
				return Vector3.Lerp(initialConectorAnchor, vector2, t);
			}
			return vector2;
		}

		private float GetPumpScore()
		{
			if (!(m_pumpAccion.currentFireActionSpeedPerSecond <= 0f))
			{
				return Mathf.InverseLerp(m_pumpAccion.fireInActionSpeed * 2f, m_pumpAccion.fireInActionSpeed * 0.5f, m_pumpAccion.currentFireActionSpeedPerSecond);
			}
			return 1f;
		}

		void PedidoDePhyscisBakeDeSkin.IUser.OnCooked(Mesh mesh, MeshCollider collider, object ExtraData, Skin cooked, PedidoDePhyscisBakeDeSkin sender)
		{
			if (m_estadoDeInyeccionPenetracion != EstadoDeInyeccionPenetracion.contacto)
			{
				return;
			}
			CookExtradata extraData = ExtraData as CookExtradata;
			if (!TryCastToCookedCollider(collider, extraData, sender, out var hit))
			{
				ChangeEstadoDePenetracion(EstadoDeInyeccionPenetracion.None);
				return;
			}
			Transform transform = m_tipPenetratingCollider.transform;
			Vector3 barycentricCoordinate = hit.barycentricCoordinate;
			sender.GetWorldVerticesOfTriangle(hit.triangleIndex, out var vertexIndex0, out var vertexIndex1, out var vertexIndex2, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var wNormal, out var wNormal2, out var wNormal3, out var wTangent, out var wTangent2, out var wTangent3);
			_ = Quaternion.Inverse(sender.owner.skinnedMeshRenderer.transform.rotation) * transform.rotation;
			Vector3 forward = wNormal * barycentricCoordinate.x + wNormal2 * barycentricCoordinate.y + wNormal3 * barycentricCoordinate.z;
			Vector3 upwards = wTangent * barycentricCoordinate.x + wTangent2 * barycentricCoordinate.y + wTangent3 * barycentricCoordinate.z;
			Quaternion rotation = Quaternion.LookRotation(forward, upwards);
			Transform transform2 = base.transform.CreateChild("InyeccionPoint");
			transform2.SetPositionAndRotation(hit.point, transform.rotation);
			m_TriangleAttachmentUser = transform2.gameObject.AddComponent<SkinAndShapeTransformToTriangleSurfaceUser>();
			m_TriangleAttachmentUser.onSystemaDisabled += M_TriangleAttachmentUser_onSystemaDisabled;
			m_TriangleAttachmentUser.onSystemaDestroyed += M_TriangleAttachmentUser_onSystemaDisabled;
			m_TriangleAttachmentUser.barycentricsCoordinates = barycentricCoordinate;
			m_TriangleAttachmentUser.deltaRotation = Quaternion.Inverse(rotation) * transform.rotation;
			m_TriangleAttachmentUser.deltaPosition = new Vector3(0f, 0f, 0f);
			m_TriangleAttachmentUser.Init(cooked.triangleAttachmentSystem, m_TriangleAttachmentUser.transform, hit.triangleIndex);
			ChangeEstadoDePenetracion(EstadoDeInyeccionPenetracion.penetrando);
			SkinAndShapeTransformToTriangleSurfaceUser triangleAttachmentUser = m_TriangleAttachmentUser;
			triangleAttachmentUser.onFirstUpdated = (Action<SkinAndShapeTransformToTriangleSurfaceUser>)Delegate.Combine(triangleAttachmentUser.onFirstUpdated, (Action<SkinAndShapeTransformToTriangleSurfaceUser>)delegate
			{
				if (m_estadoDeInyeccionPenetracion == EstadoDeInyeccionPenetracion.penetrando)
				{
					m_penetrando = extraData.pinchada;
					m_penetrandoCollider = extraData.chocandonos;
					m_intentadoPenetrandoCollider = null;
					m_penetrationJoint = CreateJoint(m_TriangleAttachmentUser.gameObject, extraData.dominateRigid);
					Matrix4x4 matrix4x = Matrix4x4.TRS(extraData.dominateBone.position, extraData.dominateBone.rotation, extraData.dominateBone.lossyScale);
					m_initialConectorAnchor = matrix4x.inverse.MultiplyPoint3x4(hit.point);
					ConfigJoint(m_penetrationJoint, m_tipPenetratingCollider, m_initialConectorAnchor);
					float x = ((!m_TriangleAttachmentUser.initiated) ? 1f : GetInyectionNalgasScore(m_TriangleAttachmentUser, new int3(vertexIndex0, vertexIndex1, vertexIndex2), barycentricCoordinate));
					x = x.OutPow(3f);
					ChangeEstadoDePenetracion(EstadoDeInyeccionPenetracion.aplicando);
					m_InyectorDeCalculoDePinchazoConJeringa.StartPinchazo(cooked.owner.character, extraData.pinchada, extraData.chocandonos, ref extraData.collisionData, extraData.angleScore, extraData.pumpScore, x);
				}
			});
		}

		private static float GetInyectionNalgasScore(SkinAndShapeTransformToTriangleSurfaceUser triangleAttachmentUser, int3 triangle, Vector3 bary)
		{
			IWorkingMesh workingMesh = triangleAttachmentUser.system?.meshData;
			IMeshSkeleton meshSkeleton = workingMesh?.meshSkeleton;
			if (meshSkeleton == null)
			{
				Debug.LogError("injection was not valid attached", triangleAttachmentUser);
				return 0f;
			}
			NativeParallelMultiHashMap<int, BoneWeight1> allBoneWeightsPerVertIndex = workingMesh.allBoneWeightsPerVertIndex;
			VertexHasNalgas(triangle.x, meshSkeleton, allBoneWeightsPerVertIndex, out var score);
			VertexHasNalgas(triangle.y, meshSkeleton, allBoneWeightsPerVertIndex, out var score2);
			VertexHasNalgas(triangle.z, meshSkeleton, allBoneWeightsPerVertIndex, out var score3);
			return score * bary.x + score2 * bary.y + score3 * bary.z;
		}

		private static bool VertexHasNalgas(int vertexIndex, IMeshSkeleton meshSkeleton, NativeParallelMultiHashMap<int, BoneWeight1> boneMap, out float score)
		{
			score = 0f;
			if (boneMap.TryGetFirstValue(vertexIndex, out var item, out var it))
			{
				do
				{
					string item2 = meshSkeleton.NameDeBone(item.boneIndex);
					if (m_VG_Nalgas.Contains(item2))
					{
						score = item.weight;
						return true;
					}
				}
				while (boneMap.TryGetNextValue(out item, ref it));
			}
			return false;
		}

		private static ConfigurableJoint CreateJoint(GameObject owner, Rigidbody target)
		{
			owner.GetComponentNotNull<Rigidbody>().isKinematic = true;
			ConfigurableJoint componentNotNull = owner.GetComponentNotNull<ConfigurableJoint>();
			componentNotNull.autoConfigureConnectedAnchor = false;
			componentNotNull.connectedBody = target;
			return componentNotNull;
		}

		private static void ConfigJoint(ConfigurableJoint joint, CapsuleCollider agujaCollider, Vector3 connectedAnchor)
		{
			joint.connectedAnchor = connectedAnchor;
			ConfigurableJointMotion configurableJointMotion = (joint.zMotion = ConfigurableJointMotion.Locked);
			ConfigurableJointMotion xMotion = (joint.yMotion = configurableJointMotion);
			joint.xMotion = xMotion;
			configurableJointMotion = (joint.angularZMotion = ConfigurableJointMotion.Locked);
			xMotion = (joint.angularYMotion = configurableJointMotion);
			joint.angularXMotion = xMotion;
			joint.zMotion = ConfigurableJointMotion.Limited;
			joint.linearLimit = new SoftJointLimit
			{
				limit = agujaCollider.height * agujaCollider.transform.lossyScale.Escala() * (2f / 3f) * 1.1f
			};
		}

		private void ChangeEstadoDePenetracion(EstadoDeInyeccionPenetracion newEstado)
		{
			GlobalUpdater.instancia.CancelarInvocacionPorDelegado(m_DelayedReEnableAgujaColliderDelegate);
			switch (newEstado)
			{
			case EstadoDeInyeccionPenetracion.None:
				GlobalUpdater.instancia.Invokar(m_DelayedReEnableAgujaColliderDelegate, 0.333f);
				m_grabbableProp.alwaysFollowHandBoneOnGrabbedOverride = null;
				break;
			case EstadoDeInyeccionPenetracion.contacto:
				m_agujaCollider.enabled = false;
				m_grabbableProp.alwaysFollowHandBoneOnGrabbedOverride = null;
				break;
			case EstadoDeInyeccionPenetracion.penetrando:
				m_agujaCollider.enabled = false;
				m_grabbableProp.alwaysFollowHandBoneOnGrabbedOverride = false;
				break;
			case EstadoDeInyeccionPenetracion.aplicando:
				m_agujaCollider.enabled = false;
				m_grabbableProp.alwaysFollowHandBoneOnGrabbedOverride = false;
				break;
			default:
				throw new ArgumentOutOfRangeException(newEstado.ToString());
			}
			m_estadoDeInyeccionPenetracion = newEstado;
		}

		private void DelayedReEnableAgujaCollider()
		{
			if (m_agujaCollider != null)
			{
				m_agujaCollider.enabled = true;
			}
		}

		private void Clear()
		{
			if (m_TriangleAttachmentUser?.gameObject != null)
			{
				UnityEngine.Object.Destroy(m_TriangleAttachmentUser.gameObject);
			}
			m_TriangleAttachmentUser = null;
			m_penetrationJoint = null;
			m_penetrando = null;
			m_penetrandoCollider = null;
			m_intentadoPenetrandoCollider = null;
			ChangeEstadoDePenetracion(EstadoDeInyeccionPenetracion.None);
			m_InyectorDeCalculoDePinchazoConJeringa?.DetenerPinchazo();
		}

		private static bool TryCastToCookedCollider(MeshCollider collider, CookExtradata extraData, PedidoDePhyscisBakeDeSkin pedido, out RaycastHit hit)
		{
			hit = default(RaycastHit);
			if (extraData == null)
			{
				return false;
			}
			Vector3 punto = extraData.point.ObtenerVectorGlobal();
			Vector3 vector = extraData.normal.ObtenerVectorGlobal();
			if (!ExtendedMonoBehaviour.TryGetHitFormCollider(collider, punto, -vector, castBothDirections: false, out hit, extraData.distanceAdd))
			{
				return false;
			}
			if (!pedido.TriangleIndexIsValid(hit.triangleIndex))
			{
				return false;
			}
			if (hit.distance <= 0f)
			{
				return false;
			}
			return true;
		}

		private void M_TriangleAttachmentUser_onSystemaDisabled(SkinAndShapeTransformToTriangleSurfaceUser obj)
		{
			Clear();
		}
	}
}
