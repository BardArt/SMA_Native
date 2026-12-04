using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Colliders.Testing
{
	public class MeshColliderBaker : CustomUpdatedMonobehaviourBase
	{
		public SkinnedMeshRenderer m_skinned;

		public MeshCollider m_hit;

		private Mesh meshCalc;

		public bool reportProfiler = true;

		public bool bakeCollider = true;

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent = GlobalUpdater.UpdateType.lateUpdate3;

		private MeshFilter meshFilter;

		private MeshRenderer meshRenderer;

		public GlobalUpdater.UpdateType updateEvent
		{
			get
			{
				return m_UpdateEvent;
			}
			set
			{
				m_UpdateEvent = value;
			}
		}

		public sealed override int updateEvent1Index => (int)m_UpdateEvent;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			meshCalc = Object.Instantiate(m_skinned.sharedMesh);
			meshCalc.name = m_skinned.sharedMesh.name + "_calc";
			meshCalc.MarkDynamic();
			m_hit.sharedMesh = meshCalc;
			meshRenderer = base.gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterials = m_skinned.sharedMaterials;
			meshFilter = base.gameObject.AddComponent<MeshFilter>();
			meshFilter.sharedMesh = meshCalc;
			UpdateCollider();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			Object.Destroy(meshCalc);
		}

		public override void OnUpdateEvent1()
		{
			UpdateCollider();
		}

		public void UpdateCollider()
		{
			if (!(m_skinned == null))
			{
				_ = reportProfiler;
				m_skinned.BakeMesh(meshCalc);
				_ = reportProfiler;
				if (bakeCollider)
				{
					_ = reportProfiler;
					m_hit.enabled = false;
					m_hit.enabled = true;
					_ = reportProfiler;
				}
			}
		}
	}
}
