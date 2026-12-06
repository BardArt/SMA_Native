using System;
using System.Collections;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.Triangles.SkinningShaping
{
	public class SkinAndShapeTransformToTriangleSurfaceUser : MonoBehaviour, IUserDeSystemaLocal<LocalSystemSkinAndShapeTransformToTriangleSurface>, IUserDeSystema<LocalSystemSkinAndShapeTransformToTriangleSurface>, IUserDeSystema, IUserDeSystemaLocal
	{
		private EntityId m_instanceID;

		private bool m_isInit;

		[SerializeField]
		protected LocalSystemSkinAndShapeTransformToTriangleSurface m_sys;

		[SerializeField]
		protected Transform m_constrained;

		[SerializeField]
		protected int m_triangleIndex = -1;

		public Vector3 barycentricsCoordinates = Vector3.one * (1f / 3f);

		public Quaternion deltaRotation = Quaternion.identity;

		public Vector3 deltaPosition = Vector3.zero;

		public bool flagUpdateConfig;

		public Action<SkinAndShapeTransformToTriangleSurfaceUser> onFirstUpdated;

		public EntityId instanceID => m_instanceID;

		public bool initiated => m_isInit;

		public LocalSystemSkinAndShapeTransformToTriangleSurface system => m_sys;

		public Transform constrained => m_constrained;

		public int triangleIndex => m_triangleIndex;

		public event Action<SkinAndShapeTransformToTriangleSurfaceUser> onSystemaDisabled;

		public event Action<SkinAndShapeTransformToTriangleSurfaceUser> onSystemaReEnabled;

		public event Action<SkinAndShapeTransformToTriangleSurfaceUser> onSystemaDestroyed;

		private void OnValidate()
		{
			flagUpdateConfig = true;
		}

		private void Awake()
		{
			m_instanceID = GetEntityId();
		}

		private IEnumerator Start()
		{
			if (!m_isInit && m_sys != null && m_constrained != null && m_triangleIndex != -1)
			{
				while (!m_sys.initiated)
				{
					yield return null;
				}
				Init(m_sys, m_constrained, m_triangleIndex);
			}
		}

		private void AddToSystem()
		{
			if (m_isInit && m_sys != null)
			{
				m_sys.AddUser(this);
			}
		}

		private void OnEnable()
		{
			AddToSystem();
		}

		private void OnDisable()
		{
			if (m_sys != null)
			{
				m_sys.RemoveUser(this);
			}
		}

		public void Init(LocalSystemSkinAndShapeTransformToTriangleSurface sys, Transform constrained, int triangleIndex)
		{
			if (!m_isInit)
			{
				m_sys = sys;
				m_constrained = constrained;
				m_triangleIndex = triangleIndex;
				m_isInit = true;
				AddToSystem();
			}
		}

		void IUserDeSystema<LocalSystemSkinAndShapeTransformToTriangleSurface>.Scheduling(LocalSystemSkinAndShapeTransformToTriangleSurface system, bool firstSchedulingForUser)
		{
			if (firstSchedulingForUser)
			{
				system.UpdateUserInitialData(this, m_triangleIndex);
				system.UpdateUserTransforms(this, m_constrained);
			}
			if (firstSchedulingForUser || flagUpdateConfig)
			{
				system.UpdateUserData(this, barycentricsCoordinates, deltaRotation, deltaPosition);
				flagUpdateConfig = false;
			}
		}

		void IUserDeSystema<LocalSystemSkinAndShapeTransformToTriangleSurface>.Completed(LocalSystemSkinAndShapeTransformToTriangleSurface system)
		{
			onFirstUpdated?.Invoke(null);
			onFirstUpdated = null;
		}

		void IUserDeSystemaLocal.OnSystemaDisabled()
		{
			this.onSystemaDisabled?.Invoke(this);
		}

		void IUserDeSystemaLocal.OnSystemaReEnabled()
		{
			this.onSystemaReEnabled?.Invoke(this);
		}

		void IUserDeSystemaLocal.OnSystemaDestroyed()
		{
			this.onSystemaDestroyed?.Invoke(this);
		}

		bool IUserDeSystema.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

	}
}
