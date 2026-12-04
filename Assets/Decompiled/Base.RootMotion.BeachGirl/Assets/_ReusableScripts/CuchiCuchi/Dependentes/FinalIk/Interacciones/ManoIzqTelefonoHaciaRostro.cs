using System;
using Assets.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.HandPoses;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	public class ManoIzqTelefonoHaciaRostro : CustomUpdatedMonobehaviourBase
	{
		public GameObject Prefab;

		public Transform lookAtTarget;

		private IIKUpdater m_IIKUpdater;

		[SerializeField]
		private Vector3 m_RotationOffset;

		[SerializeField]
		private Vector3 m_PositionOffset;

		private Vector3 m_lookAtTargetdeffLocalPosition;

		private GameObject clone;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if ((bool)lookAtTarget)
			{
				m_lookAtTargetdeffLocalPosition = lookAtTarget.localPosition;
			}
			if (Prefab == null)
			{
				throw new ArgumentNullException("Prefab", "Prefab null reference.");
			}
			Animator componentInChildren = GetComponentInParent<ICharacter>().GetComponentInChildren<Animator>();
			m_IIKUpdater = GetComponentInParent<IIKUpdater>();
			if (m_IIKUpdater == null)
			{
				throw new ArgumentNullException("m_IKBeforePhysicsV2", "m_IKBeforePhysicsV2 null reference.");
			}
			HandPoserByName handPoserByName = FinalIKUtils.InitHandPoser(componentInChildren, Side.L);
			handPoserByName.weight = 0f;
			clone = UnityEngine.Object.Instantiate(Prefab);
			clone.transform.parent = handPoserByName.transform;
			clone.transform.localPosition = m_PositionOffset;
			clone.transform.localRotation = Quaternion.identity;
			if (m_RotationOffset != Vector3.zero)
			{
				clone.transform.localRotation = Quaternion.Euler(m_RotationOffset);
			}
			clone.SetActive(value: false);
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
		}

		private void M_IKBeforePhysicsV2_lookAtIKsHeadUpdating(IIKUpdater obj)
		{
			if (!(lookAtTarget == null))
			{
				if (!clone.activeInHierarchy)
				{
					lookAtTarget.localPosition = m_lookAtTargetdeffLocalPosition;
				}
				else
				{
					lookAtTarget.position = Vector3.MoveTowards(lookAtTarget.position, clone.transform.position, Time.deltaTime * 5f);
				}
			}
		}

		private void OnDiezPorciento()
		{
			clone.SetActive(value: true);
		}

		private void OnNoventaPorciento()
		{
			clone.SetActive(value: false);
		}
	}
}
