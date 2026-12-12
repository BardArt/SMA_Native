using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags
{
	public class VagLabiaPoint : ChainPointStretcherJoint
	{
		[Serializable]
		public class VagLabiaPointConfiguracion
		{
			public bool useMinDistance = true;

			[Tooltip("distancia que se conserva desde el joint al body, para mejorar el aspecto visual")]
			public float localMinDistance = 0.009f;

			public Vector3 vagRootLocalRight = -Vector3.right;

			public Vector3 vagRootLocalForward = -Vector3.up;

			public VagLabiaPointConfiguracion Clone()
			{
				return (VagLabiaPointConfiguracion)MemberwiseClone();
			}
		}

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent2 = GlobalUpdater.UpdateType.yieldFixedUpdate3;

		public VagLabiaPointConfiguracion vagLabiaPointConfiguracion = new VagLabiaPointConfiguracion();

		public float densityMod = 1f;

		public float driversMod = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private float m_maxLocalLimit = float.MaxValue;

		private VagLabiaPointColliders m_VagLabiaPointColliders;

		public VagLabiaPointColliders.Configuracion colliderConfig = new VagLabiaPointColliders.Configuracion();

		public VagLabia vagLabia;

		public Side side;

		private Vector3 m_LocaljointOriginalPos;

		private Vector3 m_LocalotherBodyOriginalPos;

		private Vector3 m_LocalOriginalDirBodyToJoint;

		private Vector3 m_LocalMaxPosition;

		private float m_LocalOriginalDirBodyToJointMag;

		private Vector3 LocalSurfaceNormal;

		public new GlobalUpdater.UpdateType updateEvent2
		{
			get
			{
				return m_UpdateEvent2;
			}
			set
			{
				m_UpdateEvent2 = value;
			}
		}

		public sealed override int updateEvent2Index => (int)m_UpdateEvent2;

		public VagLabiaPointColliders vagLabiaPointColliders => m_VagLabiaPointColliders;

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

		protected Transform root => vagLabia.transform;

		protected override void StartUnityEvent()
		{
			m_LocaljointOriginalPos = root.InverseTransformPoint(m_joint.transform.position);
			m_LocalotherBodyOriginalPos = root.InverseTransformPoint(base.otherBody.transform.position);
			m_LocalOriginalDirBodyToJoint = m_LocaljointOriginalPos - m_LocalotherBodyOriginalPos;
			m_LocalOriginalDirBodyToJointMag = m_LocalOriginalDirBodyToJoint.magnitude;
			m_LocalOriginalDirBodyToJoint = m_LocalOriginalDirBodyToJoint.normalized;
			LocalSurfaceNormal = Vector3.Cross(vagLabiaPointConfiguracion.vagRootLocalRight, vagLabiaPointConfiguracion.vagRootLocalForward).normalized;
			FixLimit();
			m_LocalMaxPosition = CalculeLocalMaxPosition();
			m_JointDistancesAdmin.maxLocalLimit = maxLocalLimit;
			base.StartUnityEvent();
			if (vagLabia == null)
			{
				throw new ArgumentNullException("vagLabia", "vagLabia null reference.");
			}
			AddCollider();
			m_JointOtherbodyAdmin.densityMod = densityMod;
			m_JointDrivesAdmin.AñadirModificador("Mod de VagLabiaPoint").SetAllTo(driversMod);
			m_JointOtherbodyAdmin.Fix();
			m_JointDrivesAdmin.FixDrivers();
		}

		private void FixLimit()
		{
			float localMinDistance = vagLabiaPointConfiguracion.localMinDistance;
			if (maxLocalLimit < m_LocalOriginalDirBodyToJointMag && maxLocalLimit > m_LocalOriginalDirBodyToJointMag - localMinDistance)
			{
				maxLocalLimit = m_LocalOriginalDirBodyToJointMag - localMinDistance;
			}
		}

		private Vector3 CalculeLocalMaxPosition()
		{
			if (maxLocalLimit < m_LocalOriginalDirBodyToJointMag)
			{
				return m_LocaljointOriginalPos;
			}
			if (m_LocalOriginalDirBodyToJointMag * 2f < maxLocalLimit)
			{
				return m_LocaljointOriginalPos + m_LocalOriginalDirBodyToJoint * m_LocalOriginalDirBodyToJointMag;
			}
			return m_LocaljointOriginalPos + m_LocalOriginalDirBodyToJoint * (maxLocalLimit - m_LocalOriginalDirBodyToJointMag);
		}

		public bool IsTouchedByAny()
		{
			return m_VagLabiaPointColliders.IsTouchedByAny();
		}

		private void AddCollider()
		{
			Transform transform = base.otherBody.transform;
			m_VagLabiaPointColliders = transform.GetComponentNotNull<VagLabiaPointColliders>();
			m_VagLabiaPointColliders.SetManualStart();
			m_VagLabiaPointColliders.configuracion = colliderConfig;
			Vector3 normalized = transform.InverseTransformDirection(root.TransformDirection(vagLabiaPointConfiguracion.vagRootLocalRight)).normalized;
			Vector3 normalized2 = transform.InverseTransformDirection(root.TransformDirection(vagLabiaPointConfiguracion.vagRootLocalForward)).normalized;
			switch (side)
			{
			case Side.none:
			case Side.F:
				throw new InvalidOperationException();
			case Side.L:
				m_VagLabiaPointColliders.centerOffsetDirection = -normalized;
				break;
			case Side.R:
				m_VagLabiaPointColliders.centerOffsetDirection = normalized;
				break;
			case Side.B:
				m_VagLabiaPointColliders.centerOffsetDirection = (-normalized2 + Vector3.Cross(normalized2, normalized) * 0.5f).normalized;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			m_VagLabiaPointColliders.ManualStart();
		}

		public override void OnUpdateEvent2()
		{
			if (!vagLabiaPointConfiguracion.useMinDistance)
			{
				return;
			}
			Vector3 zero = Vector3.zero;
			Vector3 point = (zero = root.InverseTransformPoint(m_joint.transform.position));
			Vector3 point2 = root.InverseTransformPoint(otherBody.transform.position);
			Vector3 linePoint = m_LocaljointOriginalPos + m_LocalOriginalDirBodyToJoint * 100f;
			point = Math3d.ProjectPointOnLineSegment(m_LocalotherBodyOriginalPos, linePoint, point);
			point2 = Math3d.ProjectPointOnLineSegment(m_LocalotherBodyOriginalPos, linePoint, point2);
			if (JointPosPasoDePosicionOriginal(point))
			{
				VolverAPosOriginal();
				return;
			}
			if (JointPosFueraDeCarril(point, zero))
			{
				m_joint.transform.position = root.TransformPoint(point);
			}
			float num = Vector3.Distance(point, point2);
			if (num > vagLabiaPointConfiguracion.localMinDistance)
			{
				if (Vector3.Distance(point, m_LocaljointOriginalPos) > 1E-05f)
				{
					point = MantenerDistancia(point2);
				}
			}
			else if (num < vagLabiaPointConfiguracion.localMinDistance)
			{
				point = MantenerDistancia(point2);
			}
			if (MaxDistanciaSuperada(point, m_LocaljointOriginalPos))
			{
				m_joint.transform.position = root.TransformPoint(m_LocalMaxPosition);
			}
		}

		internal void LimitSurfaceDepth(Transform Root)
		{
			var body = otherBody;
			if (body.isKinematic)
			{
				return;
			}

			var bodyTransform = body.transform;
			var localPosition = Root.InverseTransformPoint(bodyTransform.position);
			float depth = Vector3.Dot(localPosition - m_LocalotherBodyOriginalPos, LocalSurfaceNormal);
			float correction = Mathf.Clamp(depth, -colliderConfig.initialRadius * 0.5f, m_LocalOriginalDirBodyToJointMag) - depth;
			if (Mathf.Abs(correction) <= 1E-05f)
			{
				return;
			}

			var position = Root.TransformPoint(localPosition + LocalSurfaceNormal * correction);
			body.position = position;
			bodyTransform.position = position;
			var worldNormal = Root.TransformDirection(LocalSurfaceNormal);
			float normalSpeed = Vector3.Dot(body.linearVelocity, worldNormal);
			if (normalSpeed * correction < 0f)
			{
				body.linearVelocity -= worldNormal * normalSpeed;
			}
		}

		private bool MaxDistanciaSuperada(Vector3 localPointKinematicPos, Vector3 localOriginal)
		{
			if ((localPointKinematicPos - m_LocalotherBodyOriginalPos).magnitude >= maxLocalLimit + vagLabiaPointConfiguracion.localMinDistance)
			{
				return true;
			}
			if ((localPointKinematicPos - localOriginal).magnitude >= m_LocalOriginalDirBodyToJointMag)
			{
				return true;
			}
			return false;
		}

		private Vector3 MantenerDistancia(Vector3 localPointDynamicPos)
		{
			float localMinDistance = vagLabiaPointConfiguracion.localMinDistance;
			Vector3 vector = localPointDynamicPos + m_LocalOriginalDirBodyToJoint * localMinDistance;
			Vector3 vector2 = root.TransformPoint(vector);
			if (Vector3.Distance(vector2, m_joint.transform.position) > 1E-06f)
			{
				m_joint.transform.position = vector2;
			}
			return vector;
		}

		private bool JointPosPasoDePosicionOriginal(Vector3 localPointKinematicPos)
		{
			return Vector3.Dot((localPointKinematicPos - m_LocaljointOriginalPos).normalized, m_LocalOriginalDirBodyToJoint) < 0f;
		}

		private bool JointPosFueraDeCarril(Vector3 ProyectedlocalPointKinematicPos, Vector3 CurrentlocalPointKinematicPos)
		{
			return (ProyectedlocalPointKinematicPos - CurrentlocalPointKinematicPos).sqrMagnitude > 2.5E-07f;
		}

		private void VolverAPosOriginal()
		{
			m_joint.transform.position = root.TransformPoint(m_LocaljointOriginalPos);
		}

		[Obsolete]
		private void AcercarAPosOriginal(float distanceToInitial, float distanceToDynamic, Vector3 localPointKinematicPos, Vector3 localPointDynamicPos)
		{
		}
	}
}
