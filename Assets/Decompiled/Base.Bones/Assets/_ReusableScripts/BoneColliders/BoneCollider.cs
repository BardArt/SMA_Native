using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.BoneColliders
{
	public abstract class BoneCollider : AplicableBehaviour
	{
		public enum Mode
		{
			zAxis,
			yAxis
		}

		public GlobalUpdater.UpdateType updateEvent = GlobalUpdater.UpdateType.beforeDynamicColliders;

		[SerializeField]
		[ReadOnlyUI]
		protected Transform m_targetBone;

		protected Collider m_Collider;

		[SerializeField]
		[ReadOnlyUI]
		private MonoBehaviour m_owner;

		private bool m_isInit;

		public bool followRotation = true;

		public bool followPosition = true;

		public bool followScale = true;

		private float m_lastFollowEscale;

		public Vector3 sizeMod = Vector3.one;

		public Func<Vector3> sizeModDelegate;

		private Vector3 m_lastSizeMod = -Vector3.one;

		public sealed override int updateEvent1Index => (int)updateEvent;

		public Collider col => m_Collider;

		public MonoBehaviour owner => m_owner;

		public Transform targetBone => m_targetBone;

		public Transform transformCollider => m_Collider.transform;

		public float lastFollowEscale => m_lastFollowEscale;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetManualStart();
		}

		public void Init(MonoBehaviour owner)
		{
			if (m_isInit)
			{
				throw new InvalidOperationException();
			}
			if (owner == null)
			{
				throw new ArgumentNullException("owner", "owner null reference.");
			}
			m_owner = owner;
			m_isInit = true;
			ManualStart();
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (!m_isInit)
			{
				throw new InvalidOperationException();
			}
		}

		public void FollowTarget(bool force)
		{
			bool flag = force || followPosition;
			bool flag2 = force || followRotation;
			bool flag3 = force || followScale;
			if (flag && flag2)
			{
				base.transform.SetPositionAndRotation(m_targetBone.position, m_targetBone.rotation);
			}
			else if (flag)
			{
				base.transform.position = m_targetBone.position;
			}
			else if (flag2)
			{
				base.transform.rotation = m_targetBone.rotation;
			}
			if (flag3)
			{
				Vector3 lossyScale = m_targetBone.lossyScale;
				m_lastFollowEscale = lossyScale.Escala();
				base.transform.localScale = lossyScale;
			}
			else
			{
				m_lastFollowEscale = base.transform.lossyScale.Escala();
			}
			Vector3 vector = Vector3.Scale((sizeModDelegate?.Invoke()).GetValueOrDefault(Vector3.one), sizeMod);
			if ((vector != m_lastSizeMod || force) && m_Collider != null)
			{
				m_lastSizeMod = vector;
				SizeModChanged(m_lastSizeMod);
			}
		}

		public void ActualizarEvento()
		{
			ReSubscribeToGlobalUpdater();
		}

		protected abstract void SizeModChanged(Vector3 mod);

		protected virtual void Followed()
		{
		}

		public sealed override void OnUpdateEvent1()
		{
			FollowTarget(force: false);
			Followed();
		}

		protected sealed override void OnAplicar()
		{
			base.OnAplicar();
			ReSubscribeToGlobalUpdater();
		}
	}
}
