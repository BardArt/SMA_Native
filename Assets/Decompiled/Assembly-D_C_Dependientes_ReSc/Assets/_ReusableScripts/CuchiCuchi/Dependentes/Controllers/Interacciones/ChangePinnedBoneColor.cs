using Assets.Base.Bones.Gizmos.BeachGirl.Runtime.IK;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	[RequireComponent(typeof(LimbIKDeCustomPose))]
	public class ChangePinnedBoneColor : CustomUpdatedMonobehaviourBase
	{
		private LimbIKDeCustomPose m_LimbIKDeCustomPose;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LimbIKDeCustomPose = GetComponent<LimbIKDeCustomPose>();
		}

		public override void OnUpdateEvent1()
		{
			if (m_LimbIKDeCustomPose.handOrFeet.gizmosDeSkeleton.modo != GizmosDeSkeleton.ModoV2.inactivo)
			{
				bool flag = !Singleton<GeneralInputProxy>.instance.toolMovement.goingDown;
				m_LimbIKDeCustomPose.pinHandOrFeet = flag;
				for (int i = 0; i < m_LimbIKDeCustomPose.handOrFeet.pinableGizmosDeBone.Count; i++)
				{
					m_LimbIKDeCustomPose.handOrFeet.pinableGizmosDeBone[i].SetPinState(flag);
				}
			}
		}
	}
}
