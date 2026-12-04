using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Props
{
	public abstract class GrabbablePropFireActionWithPoser : GrabbablePropFireAction
	{
		[Serializable]
		public class BonePoseData
		{
			public Transform interactionBone;

			public Transform startPoseBone;

			public Transform endPoseBone;

			public void Init(Transform InteractionBone, Transform StartPoseBone, Transform EndPoseBone)
			{
				interactionBone = InteractionBone;
				startPoseBone = StartPoseBone;
				endPoseBone = EndPoseBone;
			}

			public void Lerp(float w)
			{
				interactionBone.localRotation = Quaternion.Slerp(startPoseBone.localRotation, endPoseBone.localRotation, w);
			}
		}

		[Header("Poser")]
		[SerializeField]
		private Transform m_interactionPoseRoot;

		[SerializeField]
		private Transform m_startPoseRoot;

		[SerializeField]
		private Transform m_endPoseRoot;

		[SerializeField]
		[ReadOnlyUI]
		private BonePoseData[] m_bonePoseData;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Dictionary<string, Transform> dictionary = (from t in m_interactionPoseRoot.GetComponentsInChildren<Transform>()
				where t != m_interactionPoseRoot
				select t).ToDictionary((Transform t) => t.name);
			Dictionary<string, Transform> dictionary2 = (from t in m_startPoseRoot.GetComponentsInChildren<Transform>()
				where t != m_startPoseRoot
				select t).ToDictionary((Transform t) => t.name);
			Dictionary<string, Transform> dictionary3 = (from t in m_endPoseRoot.GetComponentsInChildren<Transform>()
				where t != m_endPoseRoot
				select t).ToDictionary((Transform t) => t.name);
			List<BonePoseData> list = new List<BonePoseData>();
			foreach (KeyValuePair<string, Transform> item in dictionary)
			{
				BonePoseData bonePoseData = new BonePoseData();
				bonePoseData.Init(item.Value, dictionary2[item.Key], dictionary3[item.Key]);
				list.Add(bonePoseData);
			}
			m_bonePoseData = list.ToArray();
		}

		protected override void OnFireActionWeightUpdated(bool changed, bool increasing)
		{
			for (int i = 0; i < m_bonePoseData.Length; i++)
			{
				m_bonePoseData[i].Lerp(m_currentFireActionValue);
			}
		}
	}
}
