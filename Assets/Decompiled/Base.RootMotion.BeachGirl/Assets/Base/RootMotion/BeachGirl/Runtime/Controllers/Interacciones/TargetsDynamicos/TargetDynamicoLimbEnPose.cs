using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones.TargetsDynamicos
{
	public class TargetDynamicoLimbEnPose : TargetDynamicoDeInteracionBase
	{
		public Transform posePivot;

		public Transform pose;

		[Tooltip("opcional")]
		public Transform overrideRootBone;

		public Transform bone1;

		public Transform bone2;

		public Transform bone3;

		private Vector3 m_defaultTargetLocalPosition;

		private Quaternion m_defaultTargetLocalRotation;

		[ReadOnlyUI]
		[SerializeField]
		private float m_limbLargo;

		private Transform m_target;

		private LimbIK m_IK;

		public Transform root => overrideRootBone ?? bone1.parent;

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

		protected override void actualizar(ICharacter para)
		{
			float num = para?.escala ?? 1f;
			posePivot.localScale = Vector3.one * num;
			m_target.SetPositionAndRotation(pose.position, pose.rotation);
			m_IK.solver.Update();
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
	}
}
