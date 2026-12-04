using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags
{
	public class Vagi : CustomUpdatedMonobehaviourBase
	{
		private int m_layer;

		private List<Collider> m_AllVagColliders = new List<Collider>();

		private List<CustomUpdatedMonobehaviourBase> m_customMonos = new List<CustomUpdatedMonobehaviourBase>();

		private VagHole m_hole;

		private VagLabia m_labia;

		private Clitoris m_Clitoris;

		public List<Collider> allVagColliders => m_AllVagColliders;

		public VagHole hole
		{
			get
			{
				if (m_hole == null)
				{
					m_hole = GetComponentInChildren<VagHole>();
				}
				return m_hole;
			}
		}

		public VagLabia labia
		{
			get
			{
				if (m_labia == null)
				{
					m_labia = GetComponentInChildren<VagLabia>();
				}
				return m_labia;
			}
		}

		public Clitoris clitoris
		{
			get
			{
				if (m_Clitoris == null)
				{
					m_Clitoris = GetComponentInChildren<Clitoris>();
				}
				return m_Clitoris;
			}
		}

		protected override void AwakeUnityEvent()
		{
			m_layer = Singleton<ConfiguracionGeneral>.instance.layers.holeExtras;
			base.AwakeUnityEvent();
			m_hole = GetComponentInChildren<VagHole>();
			m_labia = GetComponentInChildren<VagLabia>();
			m_Clitoris = GetComponentInChildren<Clitoris>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
			if (m_labia == null)
			{
				throw new ArgumentNullException("m_labia", "m_labia null reference.");
			}
			if (m_Clitoris == null)
			{
				throw new ArgumentNullException("m_Clitoris", "m_Clitoris null reference.");
			}
			GetComponentsInChildren(includeInactive: true, m_customMonos);
			m_customMonos.Remove(this);
			m_customMonos.RemoveAll((CustomUpdatedMonobehaviourBase item) => item.transform.IsChildOf(m_Clitoris.transform) && item != m_Clitoris);
			if (!base.enabled)
			{
				return;
			}
			m_customMonos.ForEach(delegate(CustomUpdatedMonobehaviourBase c)
			{
				if (c.gameObject.activeInHierarchy && !c.customUpdatedConfig.yieldStart)
				{
					c.customUpdatedConfig.manualStart = true;
				}
			});
		}

		protected override void StartUnityEvent()
		{
			base.transform.ExecDeepChild(delegate(Transform t)
			{
				t.gameObject.layer = m_layer;
			});
			base.StartUnityEvent();
			Rigidbody componentInParent = GetComponentInParent<Rigidbody>();
			if (componentInParent != null && componentInParent.gameObject != base.gameObject)
			{
				Debug.LogWarning("vagina tiene un rigid como padre, podrian haber errores. name: " + componentInParent.name, componentInParent);
			}
			m_customMonos.ForEach(delegate(CustomUpdatedMonobehaviourBase c)
			{
				if (c.gameObject.activeInHierarchy && !c.isStared && !c.customUpdatedConfig.yieldStart)
				{
					c.ManualStart();
				}
			});
			GetComponentsInChildren(includeInactive: true, m_AllVagColliders);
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
			m_AllVagColliders.Colisionar(delegate(Collider a, Collider b)
			{
				Physics.IgnoreCollision(a, b);
			});
		}
	}
}
