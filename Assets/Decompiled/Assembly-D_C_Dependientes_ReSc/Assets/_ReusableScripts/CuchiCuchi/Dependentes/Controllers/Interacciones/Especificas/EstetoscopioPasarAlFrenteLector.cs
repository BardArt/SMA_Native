using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Followers;
using Assets._ReusableScripts.CuchiCuchi.TransFollowers;
using Assets._ReusableScripts.Miscellaneous;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Especificas
{
	[RequireComponent(typeof(InteractionObjectV2))]
	public class EstetoscopioPasarAlFrenteLector : InteraccionObjectCallBacksPauseOnHalfTime
	{
		public Transform unionBone;

		public Transform pivot;

		private Vector3 m_localPositionFromUnionBone;

		private Quaternion m_localRotationFromUnionBone;

		[ReadOnlyUI]
		[SerializeField]
		private FollowInterObjAnimatorBone m_follower;

		private InteractionObjectV2 m_InteractionObjectV2;

		protected override void OnStaring(InteractionSystem interactionSystem)
		{
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractionObjectV2 = GetComponent<InteractionObjectV2>();
			m_InteractionObjectV2.stared += M_InteractionObjectV2_stared;
			m_InteractionObjectV2.stoped += M_InteractionObjectV2_stoped;
			m_localPositionFromUnionBone = unionBone.InverseTransformPoint(pivot.position);
			m_localRotationFromUnionBone = Quaternion.Inverse(unionBone.rotation) * pivot.rotation;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_InteractionObjectV2.stared -= M_InteractionObjectV2_stared;
			m_InteractionObjectV2.stoped -= M_InteractionObjectV2_stoped;
		}

		private void DestroyFollower()
		{
			if ((bool)m_follower)
			{
				Object.Destroy(m_follower);
			}
			m_follower = null;
		}

		private void M_InteractionObjectV2_stared(InteractionObjectV2Base obj, InteractionSystem arg2)
		{
			DestroyFollower();
			pivot.position = unionBone.TransformPoint(m_localPositionFromUnionBone);
			pivot.rotation = unionBone.rotation * m_localRotationFromUnionBone;
			m_follower = pivot.gameObject.AddComponent<FollowInterObjAnimatorBone>();
			m_follower.bone = HumanBodyBones.Chest;
			m_follower.pass = IKPassMatrixFollower.Pass.primero;
			m_follower.postPhysicsIKWeight = 0f;
			m_follower.initType = MatrixFollowerBase.InitType.custom;
			m_follower.Init();
		}

		private void M_InteractionObjectV2_stoped(InteractionObjectV2Base obj, InteractionSystem arg2)
		{
			DestroyFollower();
		}

		public override void OnPause()
		{
		}

		public override void OnResume()
		{
		}
	}
}
