using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Followers;
using Assets._ReusableScripts.CuchiCuchi.TransFollowers;
using Assets._ReusableScripts.Miscellaneous;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Especificas
{
	[RequireComponent(typeof(InteractionObjectV2))]
	public sealed class EstetoscopioHacerLectura : CustomUpdatedMonobehaviourBase
	{
		public ProyectorDePuntos proyector;

		public Transform pivot;

		public float distanceMod = 1f;

		private InteractionObjectV2 m_InteractionObjectV2;

		public Vector3 localMaleChestPositionOffset = new Vector3(0f, 0.1f, 0f);

		private FollowInterObjAnimatorBone m_follower;

		private DatosDeHumanBone m_currentUserChest;

		private Transform m_pivotDePivot;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractionObjectV2 = GetComponent<InteractionObjectV2>();
			m_InteractionObjectV2.stared += M_InteractionObjectV2_stared1;
			m_InteractionObjectV2.stoped += M_InteractionObjectV2_stoped1;
		}

		private void M_InteractionObjectV2_stared1(InteractionObjectV2Base arg1, InteractionSystem arg2)
		{
			DestroyComponents();
			AnimatorCharacter componentEnRoot = arg1.lastUsedInteractionSystem.GetComponentEnRoot<AnimatorCharacter>();
			m_currentUserChest = componentEnRoot.bones.chest;
			DatosDeHumanBone chest = ((AnimatorCharacter)MainChar.current).bones.chest;
			Vector3 vector = chest.transform.position + chest.currentWorldRotation * localMaleChestPositionOffset - m_currentUserChest.transform.position;
			float y = Math3d.InverseTransformDirectionMath(m_currentUserChest.currentWorldRotation, vector).y;
			pivot.SetPositionAndRotation(m_currentUserChest.transform.position + Math3d.TransformDirectionMath(m_currentUserChest.currentWorldRotation, new Vector3(0f, y, 0f)), m_currentUserChest.currentWorldRotation);
			m_follower = pivot.gameObject.AddComponent<FollowInterObjAnimatorBone>();
			m_follower.bone = HumanBodyBones.Chest;
			m_follower.pass = IKPassMatrixFollower.Pass.ultimo;
			m_follower.postPhysicsIKWeight = 0f;
			m_follower.initType = MatrixFollowerBase.InitType.custom;
			m_follower.Init();
			m_follower.followed += M_follower_followed;
		}

		private void M_InteractionObjectV2_stoped1(InteractionObjectV2Base arg1, InteractionSystem arg2)
		{
			DestroyComponents();
			proyector.Clear();
			m_currentUserChest = null;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_InteractionObjectV2.stared -= M_InteractionObjectV2_stared1;
			m_InteractionObjectV2.stoped -= M_InteractionObjectV2_stoped1;
		}

		private void DestroyComponents()
		{
			if ((bool)m_follower)
			{
				Object.Destroy(m_follower);
			}
			m_follower = null;
		}

		private void M_follower_followed(MatrixFollowerBase obj)
		{
			proyector.worldDirectionToProyect = m_currentUserChest.currentForward;
			FBIKChain chain = m_InteractionObjectV2.lastUsedInteractionSystem.ik.solver.GetChain(FullBodyBipedChain.RightArm);
			float num = 0f;
			for (int i = 0; i < chain.nodes.Length; i++)
			{
				num += chain.nodes[i].length;
			}
			proyector.rotationOffSet = new Vector3(0f, 0f, 0f);
			proyector.maxDistance = num * distanceMod;
			proyector.backwardsDistanceMod = 0f;
			proyector.Actualizar();
		}
	}
}
