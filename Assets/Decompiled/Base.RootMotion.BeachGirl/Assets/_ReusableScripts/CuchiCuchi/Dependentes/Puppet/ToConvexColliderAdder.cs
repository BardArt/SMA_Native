using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	public abstract class ToConvexColliderAdder<T> : BehaviourAdder where T : Component
	{
		public float tryingTime = 5f;

		private float? m_currentTryingTime;

		private List<T> m_added;

		private List<PuppetColliderToConvexV2> m_toConvex = new List<PuppetColliderToConvexV2>();

		public sealed override object addedResult => m_added;

		protected override AddType addType => AddType.custom;

		public override int updateEvent1Index => 0;

		public override void OnUpdateEvent1()
		{
			if (!m_currentTryingTime.HasValue)
			{
				m_currentTryingTime = 0f;
			}
			TryAdd();
			m_currentTryingTime += Time.deltaTime;
			if (m_currentTryingTime >= tryingTime)
			{
				Debug.LogError("no se pudo añadir " + typeof(T).Name + ", a to convex colliders");
				base.enabled = false;
			}
		}

		private void TryAdd()
		{
			this.GetComponentsEnRoot(includeInactive: false, m_toConvex);
			if (m_toConvex != null && m_toConvex.Count != 0)
			{
				m_added = new List<T>();
				for (int i = 0; i < m_toConvex.Count; i++)
				{
					T componentNotNull = m_toConvex[i].dynamic.GetComponentNotNull<T>();
					m_added.Add(componentNotNull);
				}
				OnAddBehaviour();
			}
		}

		protected override void AddBehaviour()
		{
		}
	}
}
