using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones.TargetsDynamicos
{
	public class TargetDynamicoLimbVsGravityOnColliders : TargetDynamicoDeInteracionBase
	{
		public bool debugDraw;

		[Tooltip("opcional")]
		public Transform overrideRootBone;

		public Transform bone1;

		public Transform bone2;

		public Transform bone3;

		public LayerMask layerMask;

		public Vector3 gravity = Vector3.down;

		[SerializeField]
		[Range(0f, 1f)]
		private float m_maxLargoUsable = 1f;

		public float localCastRadius = 0.02f;

		public float localCastExtraDistance;

		private Vector3 m_defaultTargetLocalPosition;

		private Quaternion m_defaultTargetLocalRotation;

		[ReadOnlyUI]
		[SerializeField]
		private float m_limbLargo;

		private Transform m_target;

		private LimbIK m_IK;

		public Transform root
		{
			get
			{
				if (!(overrideRootBone == null))
				{
					return overrideRootBone;
				}
				return bone1.parent;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_defaultTargetLocalPosition = root.InverseTransformPoint(bone3.position);
			m_defaultTargetLocalRotation = Quaternion.Inverse(root.rotation) * bone3.rotation;
			m_limbLargo = Vector3.Distance(bone1.position, bone2.position) + Vector3.Distance(bone2.position, bone3.position);
			m_target = base.transform.CreateChild("Target");
			m_IK = base.gameObject.AddComponent<LimbIK>();
			if (!m_IK.solver.SetChain(bone1, bone2, bone3, root))
			{
				Debug.LogError("Chain is invalid", this);
			}
			m_IK.fixTransforms = false;
			m_IK.solver.target = m_target;
			m_IK.enabled = false;
			m_IK.solver.bendModifier = IKSolverLimb.BendModifier.Target;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Object.Destroy(m_target);
			m_target = null;
		}

		protected virtual float GetExtraCastDistance(ICharacter para, float scala, Vector3 castOrigin, float castDistance, Vector3 castDirection)
		{
			return localCastExtraDistance * scala;
		}

		protected override void actualizar(ICharacter para)
		{
			float num = para?.escala ?? 1f;
			Vector3 vector = root.TransformPoint(m_defaultTargetLocalPosition);
			Vector3 vector2 = Math3d.ProjectPointOnPlane(gravity, bone1.position, vector);
			Vector3 vector3 = vector - vector2;
			float num2 = m_limbLargo * m_maxLargoUsable * num;
			float extraCastDistance = GetExtraCastDistance(para, num, vector2, num2, vector3);
			num2 += extraCastDistance;
			float num3 = localCastRadius * num;
			if (Physics.SphereCast(vector2, num3, vector3, out var hitInfo, num2, layerMask, QueryTriggerInteraction.Ignore) && hitInfo.distance > 0f)
			{
				hitInfo.point = hitInfo.point - vector3.normalized * num3 - vector3.normalized * extraCastDistance;
				m_target.SetPositionAndRotation(hitInfo.point, root.rotation * m_defaultTargetLocalRotation);
				m_IK.solver.Update();
			}
			else
			{
				ResetTarget();
			}
			_ = debugDraw;
		}

		private void SetTargetToDefault()
		{
			if (m_target != null)
			{
				m_target.SetPositionAndRotation(root.TransformPoint(m_defaultTargetLocalPosition), root.rotation * m_defaultTargetLocalRotation);
			}
		}

		public override void ResetTarget()
		{
			if (m_IK != null)
			{
				m_IK.FixTransformsTValle();
			}
			SetTargetToDefault();
		}

		private void OnDrawGizmosSelected()
		{
			if (bone3 != null)
			{
				Vector3 end = bone3.position + gravity.normalized * localCastExtraDistance;
				Debug.DrawLine(bone3.position, end, Color.green, 0f, depthTest: false);
			}
		}
	}
}
