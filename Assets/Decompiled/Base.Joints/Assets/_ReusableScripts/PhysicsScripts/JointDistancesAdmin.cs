using System;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts.JointAdmins;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public sealed class JointDistancesAdmin : BaseJointAdminOneUpdateEvent<JointDistancesAdmin.Configuracion>, IJointEstirable, IFixableEstirableJointAdmin, IFixableJointAdmin
	{
		private struct FixingInitialTransforms
		{
			public Vector3 position;

			public Quaternion rotation;

			public static FixingInitialTransforms LocalScape(Rigidbody me, Rigidbody other)
			{
				return new FixingInitialTransforms
				{
					position = other.transform.InverseTransformPoint(me.position),
					rotation = Quaternion.Inverse(other.rotation) * me.rotation
				};
			}

			public static FixingInitialTransforms WorldScape(Rigidbody me)
			{
				return new FixingInitialTransforms
				{
					position = me.position,
					rotation = me.rotation
				};
			}

			public static FixingInitialTransforms LocalScape(Transform me, Transform other)
			{
				return new FixingInitialTransforms
				{
					position = other.InverseTransformPoint(me.position),
					rotation = Quaternion.Inverse(other.rotation) * me.rotation
				};
			}

			public static FixingInitialTransforms WorldScape(Transform me)
			{
				return new FixingInitialTransforms
				{
					position = me.position,
					rotation = me.rotation
				};
			}

			public void RestoreLocal(Transform me, Transform other)
			{
				Vector3 vector = other.TransformPoint(position);
				Quaternion quaternion = ((!(rotation != Quaternion.identity)) ? other.rotation : (other.rotation * rotation));
				me.SetPositionAndRotation(vector, quaternion);
			}

			public void RestoreWorld(Transform me)
			{
				me.SetPositionAndRotation(position, rotation);
			}

			public void RestoreLocal(Rigidbody me, Rigidbody other)
			{
				Vector3 vector = other.transform.TransformPoint(position);
				Quaternion quaternion = ((!(rotation != Quaternion.identity)) ? other.rotation : (other.rotation * rotation));
				me.position = vector;
				me.rotation = quaternion;
			}

			public void RestoreWorld(Rigidbody me)
			{
				me.position = position;
				me.rotation = rotation;
			}
		}

		[Serializable]
		public enum TargetPositionMode
		{
			_default,
			[Tooltip("no va a funcionar correctamente si los cuerpos tienen scalas diferentes")]
			maxZLinearMovementAtInitalPoint_ConnectionAtHalfTrack,
			maxZLinearMovementAtInitalPoint_ConnectionAtInitialTrack,
			customTrackOnZ,
			porcentajeZ,
			freeTrack
		}

		[Serializable]
		public enum TargetPositionAnchorTipo
		{
			[Tooltip("con este los joint invertidos quedan como si fueran joint normales")]
			anchor,
			[Tooltip("con este el jonit invertido se vueve en los ejes x y z con tan solo motions de rotaciones y los otros lockeados")]
			connectedAnchor
		}

		[Serializable]
		public class Configuracion : BaseConfig
		{
			[Serializable]
			public class TargetPosition
			{
				[Serializable]
				public class PorcentajeOptions
				{
					public float PorcentajeDistance;

					public float PorcentajeTarget;

					[Range(0f, 2f)]
					public float PorcentajeTargetMod = 1f;
				}

				[Serializable]
				public class FreeTargetOptions
				{
					[Range(-10f, 1f)]
					public float minDistanceMod;

					[Range(1f, 10f)]
					public float maxDistanceMod = 1f;
				}

				public TargetPositionMode mode;

				public float offsetEnZMod = 1f;

				public TargetPositionAnchorTipo anchorTipo;

				[Range(-2f, 2f)]
				public float customTrackMod = 0.5f;

				public PorcentajeOptions porcentajeOptions = new PorcentajeOptions();

				public FreeTargetOptions freeTrackOptions = new FreeTargetOptions();
			}

			[Serializable]
			public class FixigOptions
			{
				public bool fixOtherPosition = true;

				public bool fixOwnPosition = true;
			}

			public bool applyConnectedAnchor = true;

			public bool invertirConnectedAnchorPorAnchor;

			public bool isInverted = true;

			public FixigOptions fixigOptions = new FixigOptions();

			public TargetPosition targetPosition = new TargetPosition();

			[Tooltip("solo funciona para target mode default")]
			public float worldLinearLimit;

			[Range(0f, 6f)]
			public float finalDistanceLimitMod = 1f;

			[Range(-2f, 2f)]
			public float finalTagetPoistionMod = 1f;

			public bool RestoreLocalSpaceAfterFix;

			public bool RestoreWithRigidbodiesAfterFix;

			public bool RestoreJointPositionAndRotationAfterFix;

			public bool RestoreOtherBodyPositionAndRotationAfterFix = true;

			public bool turnOffJointProjection;
		}

		[SerializeField]
		private GlobalUpdater.UpdateType m_UpdateEvent1 = GlobalUpdater.UpdateType.yieldFixedUpdate1;

		[SerializeField]
		private DistanciasDeJointModificable m_DistanciasDeJointModificable;

		private Quaternion jointNotInvertedRotation;

		[SerializeField]
		[ReadOnlyUI]
		private Quaternion selfLocalRelativeRotation;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_selfLocalRelativePosition;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 otherLocalRelativePosition;

		[SerializeField]
		[ReadOnlyUI]
		private Quaternion otherLocalRelativeRotation;

		[SerializeField]
		[ReadOnlyUI]
		private float linearLimit;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 targetPos;

		[SerializeField]
		[ReadOnlyUI]
		private float m_maxLocalLimit = float.MaxValue;

		[Obsolete("testear q este correcto, ademas esto no pertenece a distance admin")]
		private Quaternion m_InitialConnectedBodyRotation;

		[Obsolete("testear q este correcto, ademas esto no pertenece a distance admin")]
		private Quaternion m_InitialLocalConnectedBodyRotation;

		[Obsolete("testear q este correcto, ademas esto no pertenece a distance admin")]
		private Vector3 m_lastAxis;

		[Obsolete("testear q este correcto, ademas esto no pertenece a distance admin")]
		private Vector3 m_lastSecondaryAxis;

		public override GlobalUpdater.UpdateType updateEvent1
		{
			get
			{
				return m_UpdateEvent1;
			}
			set
			{
				m_UpdateEvent1 = value;
			}
		}

		public override int updateEvent1Index => -1;

		public DistanciasDeJointModificable estirable => m_DistanciasDeJointModificable;

		public float maxLocalLimit
		{
			get
			{
				return m_maxLocalLimit;
			}
			set
			{
				m_maxLocalLimit = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DistanciasDeJointModificable = new DistanciasDeJointModificable(this);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			CalculeRelativePositions();
			jointNotInvertedRotation = Quaternion.Inverse(base.joint.connectedBody.transform.rotation) * base.ownTransform.rotation;
		}

		public void CalculeRelativePositions()
		{
			if (base.joint.connectedBody == null)
			{
				throw new NotSupportedException("no se ha desarrollado compatibilidad con connecion a world space (osea no connectedBody)");
			}
			try
			{
				UpdateConnectedBodyInitialRotation();
				if (base.configuracion.isInverted)
				{
					m_selfLocalRelativePosition = base.ownTransform.localPosition;
					selfLocalRelativeRotation = base.ownTransform.localRotation;
					otherLocalRelativePosition = base.ownTransform.InverseTransformPoint(base.joint.connectedBody.transform.position);
					otherLocalRelativeRotation = Quaternion.Inverse(base.ownTransform.rotation) * base.joint.connectedBody.transform.rotation;
				}
				else
				{
					Transform transform = base.joint.connectedBody.transform;
					m_selfLocalRelativePosition = transform.InverseTransformPoint(base.ownTransform.position);
					selfLocalRelativeRotation = Quaternion.Inverse(transform.rotation) * base.ownTransform.rotation;
					otherLocalRelativePosition = transform.localPosition;
					otherLocalRelativeRotation = transform.localRotation;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		public void ResetConnectedPosition()
		{
			base.joint.connectedBody.transform.position = base.joint.transform.TransformPoint(otherLocalRelativePosition);
		}

		public void ResetJointTransformPosition()
		{
			base.joint.transform.position = base.joint.connectedBody.transform.TransformPoint(m_selfLocalRelativePosition);
		}

		public float ScaleToOtherBody()
		{
			if (!base.configuracion.isInverted)
			{
				throw new NotSupportedException();
			}
			Vector3 vector = ObtenerDefaultTargetedPositionDeConnectedBody();
			Vector3 vector2 = base.joint.transform.InverseTransformPoint(vector);
			float num = Vector3.Distance(vector, base.joint.transform.position);
			float magnitude = vector2.magnitude;
			if (magnitude == 0f)
			{
				return 0f;
			}
			return num / magnitude;
		}

		public Vector3 ObtenerDefaultLocalTargetedPositionDeConnectedBody()
		{
			return base.joint.transform.InverseTransformPoint(ObtenerDefaultTargetedPositionDeConnectedBody());
		}

		public Vector3 ObtenerDefaultTargetedPositionDeConnectedBody()
		{
			if (base.joint.targetRotation != Quaternion.identity)
			{
				Debug.Log("TODO: hacer lo mismo q en ObtenerDefaultTargetedPositionDeJoint");
			}
			Transform transform = base.joint.connectedBody.transform;
			Matrix4x4 matrix4x = default(Matrix4x4);
			matrix4x.SetTRS(base.joint.transform.position, transform.rotation, transform.lossyScale);
			Vector3 position = matrix4x.MultiplyPoint3x4(base.joint.connectedAnchor);
			Vector3 vector = base.joint.transform.InverseTransformPoint(position);
			Vector3 position2 = base.joint.anchor - vector + base.joint.targetPosition;
			return base.joint.transform.TransformPoint(position2);
		}

		public Matrix4x4 ObtenerJointNotInvertedLocalToWolrdMatrix()
		{
			Quaternion quaternion = Quaternion.LookRotation(Vector3.Cross(base.joint.axis, base.joint.secondaryAxis).normalized, base.joint.secondaryAxis);
			Vector3 pos = ObtenerDefaultPositionDeJoint();
			Quaternion rotation = base.joint.connectedBody.transform.rotation;
			Quaternion quaternion2 = jointNotInvertedRotation * quaternion * Quaternion.Inverse(base.joint.targetRotation.normalized);
			rotation *= quaternion2;
			Matrix4x4 result = default(Matrix4x4);
			result.SetTRS(pos, rotation, Vector3.one);
			return result;
		}

		public Vector3 ObtenerDefaultTargetedPositionDeJoint()
		{
			return ObtenerJointNotInvertedLocalToWolrdMatrix().MultiplyPoint3x4(-base.joint.targetPosition);
		}

		public Vector3 ObtenerDefaultPositionDeJoint()
		{
			Transform transform = base.joint.connectedBody.transform;
			Transform transform2 = base.joint.transform;
			Matrix4x4 matrix4x = default(Matrix4x4);
			matrix4x.SetTRS(transform.position, transform2.rotation, Vector3.one);
			Vector3 point = matrix4x.MultiplyPoint3x4(base.joint.anchor);
			Matrix4x4 matrix4x2 = default(Matrix4x4);
			matrix4x2.SetTRS(transform.position, transform.rotation, Vector3.one);
			Vector3 vector = matrix4x2.inverse.MultiplyPoint3x4(point);
			Vector3 point2 = base.joint.connectedAnchor - vector;
			return matrix4x2.MultiplyPoint3x4(point2);
		}

		public void FixTransforms(Rigidbody otherRigid = null)
		{
			if (otherRigid == null)
			{
				otherRigid = base.joint.connectedBody;
			}
			if (otherRigid == null)
			{
				return;
			}
			Transform transform = otherRigid.transform;
			if (base.configuracion.isInverted)
			{
				if (base.configuracion.fixigOptions.fixOwnPosition)
				{
					base.ownTransform.localPosition = m_selfLocalRelativePosition;
					base.ownTransform.localRotation = selfLocalRelativeRotation;
				}
				if (base.configuracion.fixigOptions.fixOtherPosition)
				{
					Vector3 position = base.ownTransform.TransformPoint(otherLocalRelativePosition);
					Quaternion rotation = base.ownTransform.rotation * otherLocalRelativeRotation;
					transform.position = position;
					transform.rotation = rotation;
				}
			}
			else
			{
				if (base.configuracion.fixigOptions.fixOwnPosition)
				{
					base.ownTransform.position = transform.TransformPoint(m_selfLocalRelativePosition);
					base.ownTransform.rotation = transform.rotation * selfLocalRelativeRotation;
				}
				if (base.configuracion.fixigOptions.fixOtherPosition)
				{
					transform.localPosition = otherLocalRelativePosition;
					transform.localRotation = otherLocalRelativeRotation;
				}
			}
		}

		private void FixLimit(float limiteLinear, Vector3 targetPosition)
		{
			float num;
			if (limiteLinear == 0f)
			{
				num = 0f;
			}
			else
			{
				switch (base.configuracion.targetPosition.mode)
				{
				case TargetPositionMode._default:
				{
					Vector3 position = new Vector3(0f, 0f, limiteLinear);
					if (base.configuracion.isInverted)
					{
						num = (base.ownTransform.position - base.ownTransform.TransformPoint(position)).magnitude;
						break;
					}
					Transform transform = base.joint.connectedBody.transform;
					num = (transform.position - transform.TransformPoint(position)).magnitude;
					break;
				}
				case TargetPositionMode.maxZLinearMovementAtInitalPoint_ConnectionAtHalfTrack:
				case TargetPositionMode.maxZLinearMovementAtInitalPoint_ConnectionAtInitialTrack:
				case TargetPositionMode.customTrackOnZ:
				case TargetPositionMode.porcentajeZ:
				case TargetPositionMode.freeTrack:
					num = limiteLinear;
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
			float currentlinearLimit = num;
			Vector3 currentTargetPos = targetPosition;
			AplicarModsDeModificadores(ref currentlinearLimit, ref currentTargetPos);
			base.joint.linearLimit = GetLimit(currentlinearLimit * base.configuracion.finalDistanceLimitMod);
			base.joint.targetPosition = currentTargetPos * base.configuracion.finalTagetPoistionMod;
		}

		protected override void OnFix()
		{
			FixDistances();
		}

		private void AplicarModsDeModificadores(ref float currentlinearLimit, ref Vector3 currentTargetPos)
		{
			if (m_DistanciasDeJointModificable.Count != 0)
			{
				ModificadorDeDistanciasDeJoint.Data valor = ModificadorDeDistanciasDeJoint.Data.@default;
				m_DistanciasDeJointModificable.ModificarValor(ref valor);
				currentlinearLimit *= valor.linearLimit;
				float t = Mathf.InverseLerp(0f, 2f, valor.zTargetPosition);
				float z = Mathf.Lerp(0f - currentlinearLimit, currentlinearLimit, t);
				currentTargetPos += new Vector3(0f, 0f, z);
			}
		}

		void IFixableEstirableJointAdmin.FixEstiracion()
		{
			UpdateDistaceAndTargetMods();
		}

		public void UpdateDistaceAndTargetMods()
		{
			float currentlinearLimit = linearLimit;
			Vector3 currentTargetPos = targetPos;
			AplicarModsDeModificadores(ref currentlinearLimit, ref currentTargetPos);
			base.joint.linearLimit = GetLimit(currentlinearLimit * base.configuracion.finalDistanceLimitMod);
			base.joint.targetPosition = currentTargetPos * base.configuracion.finalTagetPoistionMod;
		}

		public void FixDistances()
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			base.joint.projectionMode = ((!base.configuracion.turnOffJointProjection) ? JointProjectionMode.PositionAndRotation : JointProjectionMode.None);
			Rigidbody rigidbody = base.joint.connectedBody;
			if (rigidbody == null)
			{
				return;
			}
			FixingInitialTransforms fixingInitialTransforms;
			FixingInitialTransforms fixingInitialTransforms2;
			if (base.configuracion.RestoreLocalSpaceAfterFix)
			{
				fixingInitialTransforms = FixingInitialTransforms.LocalScape(base.joint.transform, rigidbody.transform);
				fixingInitialTransforms2 = FixingInitialTransforms.LocalScape(rigidbody.transform, base.joint.transform);
			}
			else
			{
				fixingInitialTransforms = FixingInitialTransforms.WorldScape(base.joint.transform);
				fixingInitialTransforms2 = FixingInitialTransforms.WorldScape(rigidbody.transform);
			}
			Transform transform = rigidbody.transform;
			if (base.configuracion.applyConnectedAnchor)
			{
				base.joint.autoConfigureConnectedAnchor = false;
				base.joint.connectedAnchor = Vector3.zero;
				base.joint.anchor = Vector3.zero;
				base.joint.connectedBody = null;
				FixTransforms(rigidbody);
				base.joint.connectedBody = rigidbody;
				Vector3 connectedAnchor = transform.worldToLocalMatrix.MultiplyPoint(base.ownTransform.position);
				base.joint.connectedAnchor = connectedAnchor;
				base.joint.autoConfigureConnectedAnchor = false;
				if (base.configuracion.invertirConnectedAnchorPorAnchor)
				{
					Vector3 connectedAnchor2 = base.joint.connectedAnchor;
					base.joint.connectedAnchor = Vector3.zero;
					base.joint.anchor = -connectedAnchor2;
				}
			}
			switch (base.configuracion.targetPosition.mode)
			{
			case TargetPositionMode._default:
				linearLimit = base.configuracion.worldLinearLimit;
				break;
			case TargetPositionMode.maxZLinearMovementAtInitalPoint_ConnectionAtHalfTrack:
			{
				base.joint.anchor = Vector3.zero;
				Vector3 normalized = Vector3.Cross(base.joint.axis, base.joint.secondaryAxis).normalized;
				Vector3 vector = Vector3.Project(otherLocalRelativePosition, normalized);
				vector *= base.configuracion.targetPosition.offsetEnZMod;
				Vector3 position = base.ownTransform.TransformPoint(vector / 2f);
				Vector3 connectedAnchor4 = transform.InverseTransformPoint(position);
				linearLimit = Vector3.Distance(transform.position, base.ownTransform.position) * 0.5f;
				base.joint.connectedAnchor = connectedAnchor4;
				targetPos = new Vector3(0f, 0f, linearLimit);
				break;
			}
			case TargetPositionMode.maxZLinearMovementAtInitalPoint_ConnectionAtInitialTrack:
				base.joint.anchor = Vector3.zero;
				linearLimit = Vector3.Distance(transform.position, base.ownTransform.position) * base.configuracion.targetPosition.offsetEnZMod;
				base.joint.connectedAnchor = Vector3.zero;
				targetPos = new Vector3(0f, 0f, linearLimit);
				break;
			case TargetPositionMode.customTrackOnZ:
			{
				ConfigurableJoint configurableJoint = base.joint;
				Vector3 connectedAnchor5 = (base.joint.anchor = Vector3.zero);
				configurableJoint.connectedAnchor = connectedAnchor5;
				Vector3 vector2 = base.ownTransform.InverseTransformPoint(transform.position);
				Vector3 normalized2 = Vector3.Cross(base.joint.axis, base.joint.secondaryAxis).normalized;
				vector2 = Vector3.Project(vector2, normalized2);
				Vector3 vector3 = vector2;
				vector3 *= base.configuracion.targetPosition.offsetEnZMod * base.configuracion.targetPosition.customTrackMod;
				Vector3 vector4 = vector3 - vector2;
				if (vector4.magnitude * 2f > maxLocalLimit)
				{
					vector3 = vector2 + vector4.normalized * (maxLocalLimit * 0.5f);
				}
				Vector3 vector5 = base.joint.transform.TransformPoint(vector3);
				linearLimit = Vector3.Distance(vector5, transform.position);
				targetPos = new Vector3(0f, 0f, linearLimit);
				switch (base.configuracion.targetPosition.anchorTipo)
				{
				case TargetPositionAnchorTipo.anchor:
					base.joint.anchor = vector3;
					break;
				case TargetPositionAnchorTipo.connectedAnchor:
					if (base.configuracion.isInverted)
					{
						base.joint.connectedAnchor = -transform.InverseTransformPoint(vector5);
					}
					else
					{
						base.joint.connectedAnchor = transform.InverseTransformPoint(vector5);
					}
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
				break;
			}
			case TargetPositionMode.porcentajeZ:
			{
				float num = Vector3.Distance(base.joint.transform.position, base.joint.connectedBody.transform.position);
				linearLimit = num * (base.configuracion.targetPosition.porcentajeOptions.PorcentajeDistance / 100f);
				float num2 = base.configuracion.targetPosition.porcentajeOptions.PorcentajeTarget / 100f;
				float t = Mathf.InverseLerp(0f, 2f, base.configuracion.targetPosition.porcentajeOptions.PorcentajeTargetMod);
				float num3 = Mathf.Lerp(0f - num, num, t);
				if (num2 == 0f && num3 == 0f)
				{
					targetPos = new Vector3(0f, 0f, 0f);
				}
				else if (num2 != 0f && num3 != 0f)
				{
					targetPos = new Vector3(0f, 0f, num * num2 + num3);
				}
				else if (num2 != 0f)
				{
					targetPos = new Vector3(0f, 0f, num * num2);
				}
				else if (num3 != 0f)
				{
					targetPos = new Vector3(0f, 0f, num3);
				}
				break;
			}
			case TargetPositionMode.freeTrack:
			{
				CalculeLinearLimitTargetFreeTrack(base.joint.transform, transform.position, base.joint.axis, base.joint.secondaryAxis, base.configuracion.targetPosition.freeTrackOptions, base.configuracion.targetPosition.anchorTipo, out linearLimit, out targetPos, out var anchor, out var connectedAnchor3);
				base.joint.connectedAnchor = connectedAnchor3;
				base.joint.anchor = anchor;
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
			if (linearLimit != 0f)
			{
				linearLimit = Mathf.Max(0.001f, linearLimit);
			}
			FixLimit(linearLimit, targetPos);
			if (base.configuracion.RestoreJointPositionAndRotationAfterFix)
			{
				if (base.configuracion.RestoreLocalSpaceAfterFix)
				{
					fixingInitialTransforms.RestoreLocal(base.joint.transform, rigidbody.transform);
				}
				else
				{
					fixingInitialTransforms.RestoreWorld(base.joint.transform);
				}
			}
			if (base.configuracion.RestoreOtherBodyPositionAndRotationAfterFix)
			{
				if (base.configuracion.RestoreLocalSpaceAfterFix)
				{
					fixingInitialTransforms2.RestoreLocal(rigidbody.transform, base.joint.transform);
				}
				else
				{
					fixingInitialTransforms2.RestoreWorld(rigidbody.transform);
				}
			}
		}

		private static SoftJointLimit GetLimit(float limit)
		{
			return new SoftJointLimit
			{
				limit = limit,
				contactDistance = Mathf.Abs(limit * 0.5f)
			};
		}

		public override void OnUpdateEvent1()
		{
		}

		[Obsolete("testear q este correcto, ademas esto no pertenece a distance admin")]
		public void UpdateConnectedBodyInitialRotation()
		{
			m_InitialConnectedBodyRotation = Quaternion.Inverse(base.joint.transform.rotation * JointRotation()) * base.joint.connectedBody.transform.rotation;
			m_InitialLocalConnectedBodyRotation = Quaternion.Inverse(base.joint.transform.rotation) * base.joint.connectedBody.transform.rotation;
		}

		private void OnDrawGizmosSelected()
		{
			if (!(base.joint == null) && !(base.joint.connectedBody == null))
			{
				Transform transform = base.joint.transform;
				float magnitude = (base.joint.connectedBody.transform.position - transform.position).magnitude;
				Vector3 position = WorldSpaceAnchorPoint();
				Quaternion quaternion = WorldSpaceJointRotation();
				DebugExtension.DrawArrow(position, quaternion * Vector3.up * (magnitude * 0.2f + 0.001f), Color.Lerp(Color.green, Color.white, 0.333f));
				DebugExtension.DrawArrow(position, quaternion * Vector3.right * (magnitude * 0.2f + 0.001f), Color.Lerp(Color.red, Color.white, 0.333f));
				DebugExtension.DrawArrow(position, quaternion * Vector3.forward * (magnitude * 0.2f + 0.001f), Color.Lerp(Color.blue, Color.white, 0.333f));
				Vector3 position2 = WorldSpaceConnectedAnchorPoint();
				Quaternion quaternion2 = WorldSpaceConnectedAnchorRotation();
				DebugExtension.DrawArrow(position2, quaternion2 * Vector3.up * (magnitude * 0.1f + 0.001f), Color.Lerp(Color.green, Color.white, 0.666f));
				DebugExtension.DrawArrow(position2, quaternion2 * Vector3.right * (magnitude * 0.1f + 0.001f), Color.Lerp(Color.red, Color.white, 0.666f));
				DebugExtension.DrawArrow(position2, quaternion2 * Vector3.forward * (magnitude * 0.1f + 0.001f), Color.Lerp(Color.blue, Color.white, 0.666f));
				Vector3 position3 = WorldSpaceJointTargetPoint();
				Quaternion quaternion3 = WorldSpaceJointTargetRotation();
				DebugExtension.DrawArrow(position3, quaternion3 * Vector3.up * (magnitude * 0.25f + 0.001f), Color.green);
				DebugExtension.DrawArrow(position3, quaternion3 * Vector3.right * (magnitude * 0.25f + 0.001f), Color.red);
				DebugExtension.DrawArrow(position3, quaternion3 * Vector3.forward * (magnitude * 0.25f + 0.001f), Color.blue);
			}
		}

		public Vector3 WorldSpaceAnchorPoint()
		{
			return base.joint.transform.TransformPoint(base.joint.anchor);
		}

		public Quaternion JointRotation()
		{
			return Quaternion.LookRotation(base.joint.axis, base.joint.secondaryAxis) * Quaternion.AngleAxis(90f, -Vector3.up);
		}

		public Quaternion WorldSpaceJointRotation()
		{
			if (base.joint.configuredInWorldSpace)
			{
				return JointRotation();
			}
			return base.joint.transform.rotation * JointRotation();
		}

		public Vector3 ConnectedAnchor()
		{
			Vector3 position = base.joint.connectedBody.transform.TransformPoint(base.joint.connectedAnchor);
			return base.joint.transform.InverseTransformPoint(position);
		}

		public Vector3 WorldSpaceConnectedAnchorPoint()
		{
			return base.joint.transform.TransformPoint(ConnectedAnchor());
		}

		public Quaternion WorldSpaceConnectedAnchorRotation()
		{
			if (base.joint.configuredInWorldSpace)
			{
				return JointRotation();
			}
			return base.joint.transform.rotation * JointRotation();
		}

		public Vector3 WorldSpaceJointTargetPoint()
		{
			return base.joint.transform.TransformPoint(JointTargetPoint());
		}

		public Vector3 JointTargetPoint()
		{
			Matrix4x4 identity = Matrix4x4.identity;
			identity.SetTRS(base.joint.transform.position, base.joint.connectedBody.transform.rotation, base.joint.connectedBody.transform.lossyScale);
			Vector3 position = identity.MultiplyPoint3x4(base.joint.connectedAnchor);
			Vector3 vector = base.joint.transform.InverseTransformPoint(position);
			Vector3 anchor = base.joint.anchor;
			Vector3 vector2 = Vector3.zero;
			if (base.joint.targetPosition != Vector3.zero)
			{
				Matrix4x4 identity2 = Matrix4x4.identity;
				identity2.SetTRS(base.joint.transform.position, base.joint.transform.rotation * JointRotation(), Vector3.one);
				Vector3 position2 = identity2.MultiplyPoint3x4(base.joint.targetPosition);
				vector2 = base.joint.transform.InverseTransformPoint(position2);
			}
			return anchor - vector + vector2;
		}

		[Obsolete("testear q este correcto, ademas esto no pertenece a distance admin")]
		public Quaternion WorldSpaceJointTargetRotation()
		{
			if (base.joint.configuredInWorldSpace)
			{
				throw new NotSupportedException("requiere testing");
			}
			return base.joint.transform.rotation * JointTargetRotation();
		}

		[Obsolete("testear q este correcto, ademas esto no pertenece a distance admin")]
		public Quaternion JointTargetRotation()
		{
			if (base.joint.targetRotation == Quaternion.identity)
			{
				return m_InitialLocalConnectedBodyRotation;
			}
			Quaternion quaternion = JointRotation() * base.joint.targetRotation;
			Quaternion quaternion2 = base.joint.transform.rotation * quaternion * (Quaternion.Inverse(JointRotation()) * m_InitialLocalConnectedBodyRotation);
			return Quaternion.Inverse(base.joint.transform.rotation) * quaternion2;
		}

		private static void CalculeLinearLimitTargetFreeTrack(Transform joint, Vector3 worldTargetPostion, Vector3 jointAxis, Vector3 jointSecAxis, Configuracion.TargetPosition.FreeTargetOptions config, TargetPositionAnchorTipo anchorTipo, out float limiteLinear, out Vector3 targetPosition, out Vector3 anchor, out Vector3 connectedAnchor)
		{
			if (anchorTipo == TargetPositionAnchorTipo.connectedAnchor)
			{
				throw new NotImplementedException("Aun no esta desarrollado ni testeado, pero se puede hacer igual en CustomTrackZ");
			}
			connectedAnchor = Vector3.zero;
			jointAxis = jointAxis.normalized;
			jointSecAxis = jointSecAxis.normalized;
			Vector3 vector = joint.InverseTransformPoint(worldTargetPostion);
			Vector3 normalized = Vector3.Cross(jointAxis, jointSecAxis).normalized;
			Vector3 vector2 = vector * config.minDistanceMod;
			Vector3 vector3 = vector * config.maxDistanceMod;
			anchor = (vector2 + vector3) / 2f;
			Vector3 forward = joint.TransformDirection(normalized);
			Vector3 upwards = joint.TransformDirection(jointSecAxis);
			Vector3 pos = joint.TransformPoint(anchor);
			Vector3 point = joint.TransformPoint(vector3);
			Matrix4x4 inverse = Matrix4x4.TRS(pos, Quaternion.LookRotation(forward, upwards), Vector3.one).inverse;
			targetPosition = inverse.MultiplyPoint3x4(worldTargetPostion);
			limiteLinear = inverse.MultiplyPoint3x4(point).magnitude;
		}

		public void SetJointTargetPosition(Transform target)
		{
			if (!(target == null))
			{
				SetJointTargetPosition(target.position);
			}
		}

		public void SetJointTargetPosition(Vector3 worldTargetPostion)
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			switch (base.configuracion.targetPosition.mode)
			{
			case TargetPositionMode.freeTrack:
			{
				CalculeLinearLimitTargetFreeTrack(base.joint.transform, worldTargetPostion, base.joint.axis, base.joint.secondaryAxis, base.configuracion.targetPosition.freeTrackOptions, base.configuracion.targetPosition.anchorTipo, out linearLimit, out targetPos, out var anchor, out var connectedAnchor);
				base.joint.connectedAnchor = connectedAnchor;
				base.joint.anchor = anchor;
				if (linearLimit != 0f)
				{
					linearLimit = Mathf.Max(0.001f, linearLimit);
				}
				FixLimit(linearLimit, targetPos);
				break;
			}
			case TargetPositionMode.porcentajeZ:
				throw new NotSupportedException("este tipo de target NO permite modificar el target del joint");
			default:
				throw new NotSupportedException("Por ahora solo es compatible con TargetPositionMode.freeTrack, para no dañar las implementaciones viejas");
			}
		}
	}
}
