using System.Collections.Generic;
using System.Linq;
using Assets.SystemasConstraints._Abstract;
using UnityEngine;

namespace Assets.SystemasConstraints._Implementacion
{
	[RequireComponent(typeof(ConstrainedSkeleton))]
	public class ConstrainedSkeletonInitializer : MonoBehaviour
	{
		[Header("Solo uno de los dos es requerido")]
		[SerializeField]
		private Animator m_animator;

		[SerializeField]
		private SkinnedMeshRenderer[] m_Renderers;

		private ConstrainedSkeleton m_target;

		private void Awake()
		{
			m_target = GetComponent<ConstrainedSkeleton>();
			IEnumerable<SkinnedMeshRenderer> enumerable = m_Renderers.Distinct();
			int num = enumerable.Count();
			if (m_animator != null && num == 0)
			{
				enumerable = m_animator.GetComponentsInChildren<SkinnedMeshRenderer>();
				num = enumerable.Count();
			}
			if (num > 0 && !m_target.initiated)
			{
				m_target.Init(enumerable);
			}
		}
	}
}
