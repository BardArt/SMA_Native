using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.Bones.Gizmos.Runtime
{
	public class GizmosDeSkeleton : CustomMonobehaviour
	{
		public enum ModoV2
		{
			inactivo,
			gizmosShowing,
			editing
		}

		public ModoV2 modo;

		[SerializeField]
		private Transform m_rootBone;

		[ReadOnlyUI]
		[SerializeField]
		private Transform[] m_mainBones;

		private Dictionary<string, Transform> m_mainBonesDicc;

		private Dictionary<Transform, Transform> m_mainParentBonesDicc;

		public Transform rootBone => m_rootBone;

		public IReadOnlyList<Transform> mainBones => m_mainBones;

		public IReadOnlyDictionary<string, Transform> mainBonesDicc => m_mainBonesDicc;

		public IReadOnlyDictionary<Transform, Transform> mainParentBonesDicc => m_mainParentBonesDicc;

		public event Action onFastSwitch;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_rootBone == null)
			{
				throw new ArgumentNullException("m_pivotBone", "m_pivotBone null reference.");
			}
			List<Transform> list = new List<Transform>();
			m_mainParentBonesDicc = new Dictionary<Transform, Transform>();
			list.Add(m_rootBone);
			LoadBones(m_rootBone, list, m_mainParentBonesDicc);
			m_mainBones = list.ToArray();
			HashSet<string> hashSet = new HashSet<string>();
			m_mainBonesDicc = new Dictionary<string, Transform>(m_mainBones.Length);
			Transform[] array = m_mainBones;
			foreach (Transform transform in array)
			{
				if (!hashSet.Add(transform.name))
				{
					Debug.LogError("main bones de gizmos skeleton No puede tener nombres repetidos: " + transform.name, transform);
				}
				else
				{
					m_mainBonesDicc.Add(transform.name, transform);
				}
			}
		}

		public void FastSwitch(ModoV2 to)
		{
			modo = to;
			if (base.isActiveAndEnabled)
			{
				this.onFastSwitch?.Invoke();
			}
		}

		private static void LoadBones(Transform trans, List<Transform> resultado, Dictionary<Transform, Transform> resulktadoPArents)
		{
			for (int i = 0; i < trans.childCount; i++)
			{
				Transform child = trans.GetChild(i);
				resultado.Add(child);
				resulktadoPArents.Add(child, trans);
				LoadBones(child, resultado, resulktadoPArents);
			}
		}
	}
}
