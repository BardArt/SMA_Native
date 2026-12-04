using System;
using System.Collections.Generic;
using Assets.Base.Joints.Runtime.Historiales;
using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public abstract class HandPickHandlerBase : AplicableCustomMonobehaviour
	{
		[Serializable]
		public class Config
		{
			public float outPowerPosicion = 1f;

			public float outPowerRotacion = 2f;
		}

		[Serializable]
		public class Par
		{
			[ReadOnlyUI]
			[SerializeField]
			private HandPickHandlerBase m_parent;

			[ReadOnlyUI]
			[SerializeField]
			private float m_wP;

			[ReadOnlyUI]
			[SerializeField]
			private float m_wR;

			public Transform handStart;

			public Transform bone3Start;

			public Transform tipStart;

			[Tooltip("Optional")]
			public Transform tipMed;

			public Transform tipEnd;

			public Transform tipTarget;

			public float retrocederOffset;

			[ReadOnlyUI]
			[SerializeField]
			private Transform m_boneHand;

			[ReadOnlyUI]
			[SerializeField]
			private RecopiladorDeDatosDeCurrentCollisionesDeColliders m_recopilador;

			public HumanBodyBones bone1;

			public HumanBodyBones bone2;

			public HumanBodyBones bone3;

			private Vector3 m_localDirectionToBone3;

			private bool m_usaMedTip;

			private Collider[] m_FingerColliders;

			private HashSet<Collider> m_FingerCollidersSet;

			private static RaycastHit[] m_HitsTemp = new RaycastHit[100];

			public bool isValid
			{
				get
				{
					if (m_boneHand != null)
					{
						return m_recopilador != null;
					}
					return false;
				}
			}

			public void Init(HandPickHandlerBase parent)
			{
				if (tipStart == null)
				{
					throw new ArgumentNullException("tipStart", "tipStart null reference.");
				}
				if (tipEnd == null)
				{
					throw new ArgumentNullException("tipEnd", "tipEnd null reference.");
				}
				if (bone3Start == null)
				{
					throw new ArgumentNullException("bone3Start", "bone3Start null reference.");
				}
				m_parent = parent;
				if (m_parent == null)
				{
					throw new ArgumentNullException("m_parent", "m_parent null reference.");
				}
				m_usaMedTip = tipMed != null;
				m_localDirectionToBone3 = tipStart.InverseTransformDirection(bone3Start.position - tipStart.position).normalized;
			}

			public void SetUser(Transform BoneHand, Rigidbody rigidbodyHandUser, CreadorDeCollidersParaManos colliders)
			{
				ClearUser();
				m_boneHand = BoneHand;
				if (m_boneHand == null)
				{
					throw new ArgumentNullException("interactionHand", "interactionHand null reference.");
				}
				if (handStart == m_boneHand)
				{
					throw new InvalidOperationException();
				}
				AnimatorDedoParteCollider animatorCollider = colliders.colliders.GetAnimatorCollider(bone1);
				AnimatorDedoParteCollider animatorCollider2 = colliders.colliders.GetAnimatorCollider(bone2);
				AnimatorDedoParteCollider animatorCollider3 = colliders.colliders.GetAnimatorCollider(bone3);
				m_FingerColliders = new Collider[3] { animatorCollider.col, animatorCollider2.col, animatorCollider3.col };
				m_FingerCollidersSet = new HashSet<Collider>(m_FingerColliders);
				m_recopilador = rigidbodyHandUser.gameObject.AddComponent<RecopiladorDeDatosDeCurrentCollisionesDeColliders>();
				m_recopilador.Init(m_FingerColliders);
			}

			public void ClearUser()
			{
				if (m_recopilador != null)
				{
					UnityEngine.Object.Destroy(m_recopilador);
				}
				m_recopilador = null;
				m_boneHand = null;
			}

			public void CurrentPose(float wP, float wR, float outPowP, float outPowR, out Vector3 posicion, out Quaternion rotacion)
			{
				if (!m_usaMedTip)
				{
					posicion = Vector3.Slerp(tipStart.position, tipEnd.position, wP.OutPow(outPowP));
					rotacion = Quaternion.Slerp(tipStart.rotation, tipEnd.rotation, wR.OutPow(outPowR));
				}
				else
				{
					posicion = MathfExtension.SlerpConMedio(tipStart.position, tipMed.position, tipEnd.position, wP, outPowP);
					rotacion = MathfExtension.SlerpConMedio(tipStart.rotation, tipMed.rotation, tipEnd.rotation, wR, outPowR);
				}
			}

			private float CalculeWFromDistance(Vector3 startPosition, Vector3 medPosition, Vector3 endPosition, float distance)
			{
				float b = (m_usaMedTip ? (Vector3.Distance(startPosition, medPosition) + Vector3.Distance(medPosition, endPosition)) : Vector3.Distance(startPosition, endPosition));
				return Mathf.InverseLerp(0f, b, distance);
			}

			public void MoveTowardsPose(LayerMask? doCastTo, float wP, float wR, float? forzedW, float outPowP, float outPowR, float vPosition, float vRotation, out Vector3 posicion, out Quaternion rotacion)
			{
				if (!forzedW.HasValue)
				{
					m_wP = Mathf.MoveTowards(m_wP, wP, Time.deltaTime * vPosition);
					m_wR = Mathf.MoveTowards(m_wR, wR, Time.deltaTime * vRotation);
				}
				else
				{
					m_wP = Mathf.MoveTowards(m_wP, forzedW.Value, Time.deltaTime * vPosition * 0.5f);
					m_wR = Mathf.MoveTowards(m_wR, forzedW.Value, Time.deltaTime * vRotation * 0.5f);
				}
				CurrentPose(m_wP, m_wR, outPowP, outPowR, out posicion, out rotacion);
				posicion = Vector3.MoveTowards(tipTarget.position, posicion, Time.deltaTime * vPosition);
				rotacion = Quaternion.RotateTowards(tipTarget.rotation, rotacion, Time.deltaTime * vRotation);
			}

			public void MoveTowardsPosePhysics(float wP, float wR, float outPowP, float outPowR, bool apretando, LayerMask? doCastTo, float handWScale, out bool collisionando, out Vector3 currentWorldPresionPoint, float vPosition, float vRotation, out Vector3 handSpacePosicion, out Quaternion handSpaceRotacion, out Collider chocando, out Vector3 collisionPoint, out Vector3 collisionNormal, out float fingerW)
			{
				chocando = null;
				collisionPoint = default(Vector3);
				collisionNormal = default(Vector3);
				collisionando = false;
				float wP2 = m_wP;
				float wR2 = m_wR;
				currentWorldPresionPoint = m_boneHand.TransformPoint(handStart.InverseTransformPoint(tipTarget.position));
				Vector3 startPosition = m_boneHand.TransformPoint(handStart.InverseTransformPoint(tipStart.position));
				Vector3 medPosition = (m_usaMedTip ? m_boneHand.TransformPoint(handStart.InverseTransformPoint(tipMed.position)) : Vector3.zero);
				Vector3 vector = m_boneHand.TransformPoint(handStart.InverseTransformPoint(tipEnd.position));
				float? forzedW = null;
				if (doCastTo.HasValue)
				{
					float worldFingerRadius = 0.004f * handWScale;
					collisionando = RayCastRecorrido(worldFingerRadius, startPosition, medPosition, vector, doCastTo.Value, out chocando, out collisionPoint, out collisionNormal, out var distanciaRecorrida);
					if (collisionando)
					{
						float num = retrocederOffset * handWScale;
						forzedW = CalculeWFromDistance(startPosition, medPosition, vector, distanciaRecorrida - num);
					}
					else if (wP >= 1f)
					{
						collisionando = RayCastRecorridoExtra(worldFingerRadius, startPosition, medPosition, vector, doCastTo.Value, handWScale, out chocando, out collisionPoint, out collisionNormal, out distanciaRecorrida);
					}
				}
				MoveTowardsPose(doCastTo, wP, wR, forzedW, outPowP, outPowR, vPosition, vRotation, out handSpacePosicion, out handSpaceRotacion);
				fingerW = (forzedW.HasValue ? forzedW.Value : m_wP);
				if (!doCastTo.HasValue)
				{
					collisionando = m_recopilador.CollisisonandoHacia(vector, m_parent.m_toleranciaEnGrados, out chocando, out collisionPoint, out collisionNormal);
					if (collisionando)
					{
						m_wP = wP2;
						m_wR = wR2;
						handSpacePosicion = tipTarget.position;
						handSpaceRotacion = tipTarget.rotation;
					}
				}
			}

			[Obsolete("usar sphere cast por presicion")]
			private static bool RayCastHitHacia(Vector3 startPoistion, Vector3 endPoistion, LayerMask layer, out Collider chocando, out Vector3 collisionPoint, out Vector3 collisionNormal)
			{
				chocando = null;
				collisionPoint = default(Vector3);
				collisionNormal = default(Vector3);
				Vector3 direction = endPoistion - startPoistion;
				float magnitude = direction.magnitude;
				RaycastHit hitInfo;
				bool num = Physics.Raycast(startPoistion, direction, out hitInfo, magnitude, layer, QueryTriggerInteraction.Ignore);
				if (num)
				{
					collisionPoint = hitInfo.point;
					collisionNormal = hitInfo.normal;
					chocando = hitInfo.collider;
				}
				return num;
			}

			private bool RayCastRecorridoExtra(float worldFingerRadius, Vector3 startPosition, Vector3 medPosition, Vector3 endPosition, LayerMask layer, float handWScale, out Collider chocando, out Vector3 collisionPoint, out Vector3 collisionNormal, out float distanciaRecorrida)
			{
				Vector3 vector = (m_usaMedTip ? (endPosition - medPosition) : (endPosition - startPosition));
				float num = 0.02f * handWScale;
				Vector3 endPosition2 = endPosition + vector.normalized * num;
				return RayCastRecorrido(worldFingerRadius, endPosition, endPosition2, layer, m_parent, out chocando, out collisionPoint, out collisionNormal, out distanciaRecorrida);
			}

			private bool RayCastRecorrido(float worldFingerRadius, Vector3 startPosition, Vector3 medPosition, Vector3 endPosition, LayerMask layer, out Collider chocando, out Vector3 collisionPoint, out Vector3 collisionNormal, out float distanciaRecorrida)
			{
				distanciaRecorrida = 0f;
				if (!m_usaMedTip)
				{
					return RayCastRecorrido(worldFingerRadius, startPosition, endPosition, layer, m_parent, out chocando, out collisionPoint, out collisionNormal, out distanciaRecorrida);
				}
				if (RayCastRecorrido(worldFingerRadius, startPosition, medPosition, layer, m_parent, out chocando, out collisionPoint, out collisionNormal, out distanciaRecorrida))
				{
					return true;
				}
				bool result = RayCastRecorrido(worldFingerRadius, medPosition, endPosition, layer, m_parent, out chocando, out collisionPoint, out collisionNormal, out distanciaRecorrida);
				distanciaRecorrida += Vector3.Distance(startPosition, medPosition);
				return result;
			}

			private static bool RayCastRecorrido(float worldFingerRadius, Vector3 startPosition, Vector3 endPosition, LayerMask layer, HandPickHandlerBase picker, out Collider chocando, out Vector3 collisionPoint, out Vector3 collisionNormal, out float distanciaRecorrida)
			{
				int num = 0;
				try
				{
					chocando = null;
					collisionPoint = default(Vector3);
					collisionNormal = default(Vector3);
					Vector3 vector = endPosition - startPosition;
					Vector3 normalized = vector.normalized;
					startPosition -= normalized * worldFingerRadius;
					distanciaRecorrida = vector.magnitude;
					num = Physics.SphereCastNonAlloc(startPosition, worldFingerRadius, normalized, m_HitsTemp, distanciaRecorrida, layer, QueryTriggerInteraction.Ignore);
					RaycastHit raycastHit = default(RaycastHit);
					float num2 = float.MaxValue;
					bool flag = false;
					for (int i = 0; i < num; i++)
					{
						RaycastHit raycastHit2 = m_HitsTemp[i];
						if (!picker.pulgar.m_FingerCollidersSet.Contains(raycastHit2.collider) && !picker.indice.m_FingerCollidersSet.Contains(raycastHit2.collider) && !picker.medio.m_FingerCollidersSet.Contains(raycastHit2.collider) && !picker.angular.m_FingerCollidersSet.Contains(raycastHit2.collider) && !picker.menique.m_FingerCollidersSet.Contains(raycastHit2.collider))
						{
							float distance = raycastHit2.distance;
							if (distance < num2)
							{
								raycastHit = raycastHit2;
								flag = true;
								num2 = distance;
							}
						}
					}
					if (flag)
					{
						collisionPoint = raycastHit.point;
						collisionNormal = raycastHit.normal;
						chocando = raycastHit.collider;
						distanciaRecorrida = raycastHit.distance;
					}
					return flag;
				}
				finally
				{
					Array.Clear(m_HitsTemp, 0, num);
				}
			}
		}

		[Serializable]
		internal class EditorAutoFill
		{
			public Side side;

			public Transform initialPose;

			[Tooltip("Optional")]
			public Transform medPose;

			public Transform endPose;

			public Transform targets;

			public Animator animator;

			public void Set(HandPickHandlerBase owner)
			{
				HumanBodyBones humanBoneId;
				switch (side)
				{
				case Side.L:
					humanBoneId = HumanBodyBones.LeftHand;
					owner.pulgar.bone1 = HumanBodyBones.LeftThumbProximal;
					owner.pulgar.bone2 = HumanBodyBones.LeftThumbIntermediate;
					owner.pulgar.bone3 = HumanBodyBones.LeftThumbDistal;
					owner.indice.bone1 = HumanBodyBones.LeftIndexProximal;
					owner.indice.bone2 = HumanBodyBones.LeftIndexIntermediate;
					owner.indice.bone3 = HumanBodyBones.LeftIndexDistal;
					owner.medio.bone1 = HumanBodyBones.LeftMiddleProximal;
					owner.medio.bone2 = HumanBodyBones.LeftMiddleIntermediate;
					owner.medio.bone3 = HumanBodyBones.LeftMiddleDistal;
					owner.angular.bone1 = HumanBodyBones.LeftRingProximal;
					owner.angular.bone2 = HumanBodyBones.LeftRingIntermediate;
					owner.angular.bone3 = HumanBodyBones.LeftRingDistal;
					owner.menique.bone1 = HumanBodyBones.LeftLittleProximal;
					owner.menique.bone2 = HumanBodyBones.LeftLittleIntermediate;
					owner.menique.bone3 = HumanBodyBones.LeftLittleDistal;
					break;
				case Side.R:
					humanBoneId = HumanBodyBones.RightHand;
					owner.pulgar.bone1 = HumanBodyBones.RightThumbProximal;
					owner.pulgar.bone2 = HumanBodyBones.RightThumbIntermediate;
					owner.pulgar.bone3 = HumanBodyBones.RightThumbDistal;
					owner.indice.bone1 = HumanBodyBones.RightIndexProximal;
					owner.indice.bone2 = HumanBodyBones.RightIndexIntermediate;
					owner.indice.bone3 = HumanBodyBones.RightIndexDistal;
					owner.medio.bone1 = HumanBodyBones.RightMiddleProximal;
					owner.medio.bone2 = HumanBodyBones.RightMiddleIntermediate;
					owner.medio.bone3 = HumanBodyBones.RightMiddleDistal;
					owner.angular.bone1 = HumanBodyBones.RightRingProximal;
					owner.angular.bone2 = HumanBodyBones.RightRingIntermediate;
					owner.angular.bone3 = HumanBodyBones.RightRingDistal;
					owner.menique.bone1 = HumanBodyBones.RightLittleProximal;
					owner.menique.bone2 = HumanBodyBones.RightLittleIntermediate;
					owner.menique.bone3 = HumanBodyBones.RightLittleDistal;
					break;
				default:
					throw new ArgumentOutOfRangeException(side.ToString());
				}
				Transform boneTransform = animator.GetBoneTransform(humanBoneId);
				Transform boneTransform2 = animator.GetBoneTransform(owner.pulgar.bone3);
				Transform boneTransform3 = animator.GetBoneTransform(owner.indice.bone3);
				Transform boneTransform4 = animator.GetBoneTransform(owner.medio.bone3);
				Transform boneTransform5 = animator.GetBoneTransform(owner.angular.bone3);
				Transform boneTransform6 = animator.GetBoneTransform(owner.menique.bone3);
				Set(owner.pulgar, boneTransform, boneTransform2, 0.0125f);
				Set(owner.indice, boneTransform, boneTransform3, 0.001f);
				Set(owner.medio, boneTransform, boneTransform4, 0.001f);
				Set(owner.angular, boneTransform, boneTransform5, 0.001f);
				Set(owner.menique, boneTransform, boneTransform6, 0.001f);
				initialPose = null;
				endPose = null;
				medPose = null;
				targets = null;
				animator = null;
				TValleEditorTools.SetDirty(owner);
			}

			private void Set(Par par, Transform handBone, Transform Bone3, float retrocederOffset)
			{
				par.handStart = initialPose.FindDeepChild(handBone.name);
				par.bone3Start = initialPose.FindDeepChild(Bone3.name);
				par.tipStart = initialPose.FindDeepChild(Bone3.GetChild(0).name);
				par.tipMed = ((medPose != null) ? medPose.FindDeepChild(par.tipStart.name) : null);
				par.tipEnd = endPose.FindDeepChild(par.tipStart.name);
				par.tipTarget = targets.FindDeepChild(par.tipStart.name);
				par.retrocederOffset = retrocederOffset;
			}
		}

		public Config config;

		public Par pulgar;

		public Par indice;

		public Par medio;

		public Par angular;

		public Par menique;

		[SerializeField]
		private float m_toleranciaEnGrados = 75f;

		[SerializeField]
		protected Side m_side;

		[Header("EDITOR")]
		[SerializeField]
		private EditorAutoFill m_EditorAutoFill;

		public bool isValid
		{
			get
			{
				if (pulgar.isValid)
				{
					return indice.isValid;
				}
				return false;
			}
		}

		public Side side => m_side;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Side side = m_side;
			if ((uint)(side - 1) > 1u)
			{
				throw new ArgumentOutOfRangeException(m_side.ToString());
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Auto Fill",
				confirmar = true,
				playTimeVisible = false
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			m_EditorAutoFill.Set(this);
		}

		protected void InitFingers()
		{
			pulgar.Init(this);
			indice.Init(this);
			medio.Init(this);
			angular.Init(this);
			menique.Init(this);
		}

		public abstract CreadorDeCollidersParaManos GetHandColliders();

		protected void SetUser(Transform InteractionHand, Rigidbody rigidbodyHandUser, CreadorDeCollidersParaManos colliders)
		{
			pulgar.SetUser(InteractionHand, rigidbodyHandUser, colliders);
			indice.SetUser(InteractionHand, rigidbodyHandUser, colliders);
			medio.SetUser(InteractionHand, rigidbodyHandUser, colliders);
			angular.SetUser(InteractionHand, rigidbodyHandUser, colliders);
			menique.SetUser(InteractionHand, rigidbodyHandUser, colliders);
		}

		protected void ClearUser()
		{
			pulgar.ClearUser();
			indice.ClearUser();
			medio.ClearUser();
			angular.ClearUser();
			menique.ClearUser();
		}
	}
}
