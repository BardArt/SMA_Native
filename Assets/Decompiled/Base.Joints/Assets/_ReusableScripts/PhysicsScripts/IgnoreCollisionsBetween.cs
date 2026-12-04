using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public class IgnoreCollisionsBetween : MonoBehaviour
	{
		public bool apply;

		public bool applyConstant;

		public bool ignore = true;

		[SerializeField]
		private List<Collider> m_targets = new List<Collider>();

		private void Awake()
		{
		}

		private void Start()
		{
			for (int num = m_targets.Count - 1; num >= 0; num--)
			{
				Collider collider = m_targets[num];
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					Collider collider2 = m_targets[num2];
					Physics.IgnoreCollision(collider, collider2);
				}
			}
		}

		private void Update()
		{
			if (!apply && !applyConstant)
			{
				return;
			}
			apply = false;
			for (int num = m_targets.Count - 1; num >= 0; num--)
			{
				Collider collider = m_targets[num];
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					Collider collider2 = m_targets[num2];
					Physics.IgnoreCollision(collider, collider2, ignore);
				}
			}
		}
	}
}
