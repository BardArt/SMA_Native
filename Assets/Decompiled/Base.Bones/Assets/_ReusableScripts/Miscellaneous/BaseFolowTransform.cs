using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	public abstract class BaseFolowTransform : AplicableBehaviour
	{
		public enum InitType
		{
			awake,
			start,
			custom
		}

		[SerializeField]
		protected bool m_CustomUpdate;

		[SerializeField]
		protected GlobalUpdater.UpdateType m_Update = GlobalUpdater.UpdateType.afterAnimationConstraints;

		[SerializeField]
		protected InitType m_InitType = InitType.start;

		public Vector3 localOffset;

		public Vector3 localRotOffset;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_defaultLocalOffset;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_defaultLocalRotOffset;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_defaultLocalScale;

		[ReadOnlyUI]
		[SerializeField]
		private Transform m_target;

		public bool followPosition = true;

		public bool followScale = true;

		public bool followLossyScale = true;

		public bool followRotation = true;

		private Vector3 m_targetLastLossyScale;

		public Action<Transform> afterFollowedFixes;

		private BaseFolowTransform m_after;

		public override string aplicarButtonString => "Aplicar UpdateType";

		public sealed override int updateEvent1Index
		{
			get
			{
				if (!m_CustomUpdate)
				{
					return (int)m_Update;
				}
				return -1;
			}
		}

		protected event Action m_followedInternal;

		public void FollowAfter(BaseFolowTransform other)
		{
			StopFollowing();
			if (other == this)
			{
				throw new InvalidOperationException();
			}
			other.m_followedInternal += Other_m_followedInternal;
			m_after = other;
		}

		public void StopFollowing()
		{
			if (m_after != null)
			{
				m_after.m_followedInternal -= Other_m_followedInternal;
			}
		}

		private void Other_m_followedInternal()
		{
			Follow();
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_InitType == InitType.awake)
			{
				InitTransformTarget();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_InitType == InitType.start)
			{
				InitTransformTarget();
			}
		}

		public void ResetOffsets()
		{
			InitTransformTarget();
		}

		protected void InitTransformTarget()
		{
			m_target = GetTransformTarget();
			if (m_target == null)
			{
				throw new ArgumentNullException("m_target", "m_target null reference.");
			}
			m_defaultLocalOffset = m_target.InverseTransformPoint(base.transform.position);
			m_defaultLocalRotOffset = Quaternion.Inverse(m_target.rotation) * base.transform.rotation;
			m_defaultLocalScale = base.transform.localScale;
		}

		protected abstract Transform GetTransformTarget();

		protected abstract void Following();

		protected abstract void Followed();

		public override void OnUpdateEvent1()
		{
			Follow();
		}

		public void Follow()
		{
			if (m_target == null)
			{
				return;
			}
			Following();
			if (followPosition)
			{
				base.transform.position = m_target.TransformPoint(m_defaultLocalOffset + localOffset);
			}
			if (followRotation)
			{
				if (localRotOffset == Vector3.zero)
				{
					base.transform.rotation = m_target.rotation * m_defaultLocalRotOffset;
				}
				else
				{
					base.transform.rotation = m_target.rotation * (m_defaultLocalRotOffset * Quaternion.Euler(localRotOffset));
				}
			}
			if (followScale)
			{
				Vector3 vector = (followLossyScale ? m_target.lossyScale : m_target.localScale);
				if (m_targetLastLossyScale != vector)
				{
					m_targetLastLossyScale = vector;
					base.transform.localScale = Vector3.Scale(vector, m_defaultLocalScale);
				}
			}
			afterFollowedFixes?.Invoke(base.transform);
			Followed();
			this.m_followedInternal?.Invoke();
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			ReSubscribeToGlobalUpdater();
		}
	}
}
