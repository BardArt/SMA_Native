using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Anuss
{
	public class Anus : CustomUpdatedMonobehaviourBase
	{
		[NonSerialized]
		[Obsolete("", true)]
		private int m_layer;

		private List<Collider> m_allColliders = new List<Collider>();

		private List<CustomUpdatedMonobehaviourBase> m_customMonos = new List<CustomUpdatedMonobehaviourBase>();

		private AnusHole m_hole;

		public List<Collider> allColliders => m_allColliders;

		public AnusHole hole
		{
			get
			{
				if (m_hole == null)
				{
					m_hole = GetComponentInChildren<AnusHole>();
				}
				return m_hole;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			GetComponentsInChildren(includeInactive: true, m_customMonos);
			m_customMonos.Remove(this);
			m_customMonos.ForEach(delegate(CustomUpdatedMonobehaviourBase c)
			{
				if (c.gameObject.activeInHierarchy && !c.customUpdatedConfig.yieldStart)
				{
					c.customUpdatedConfig.manualStart = true;
				}
			});
			m_hole = GetComponentInChildren<AnusHole>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Rigidbody componentInParent = GetComponentInParent<Rigidbody>();
			if (componentInParent != null && componentInParent.gameObject != base.gameObject)
			{
				Debug.LogWarning("anus tiene un rigid como padre, podrian haber errores. name: " + componentInParent.name, componentInParent);
			}
			m_customMonos.ForEach(delegate(CustomUpdatedMonobehaviourBase c)
			{
				if (c.gameObject.activeInHierarchy && !c.customUpdatedConfig.yieldStart)
				{
					c.ManualStart();
				}
			});
			GetComponentsInChildren(includeInactive: true, m_allColliders);
			IgnoreAllSelfCollisions();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				IgnoreAllSelfCollisions();
			}
		}

		public void IgnoreAllSelfCollisions()
		{
			m_allColliders.Colisionar(delegate(Collider a, Collider b)
			{
				Physics.IgnoreCollision(a, b);
			});
		}
	}
}
