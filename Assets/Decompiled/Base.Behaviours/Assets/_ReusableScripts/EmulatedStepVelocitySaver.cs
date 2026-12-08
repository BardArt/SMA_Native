using System;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public sealed class EmulatedStepVelocitySaver : CustomUpdatedMonobehaviourBase, IStepVelocitySaverEmulated, IStepVelocitySaver
	{
		public bool debugLog;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_fixedUpdateVelocityMetrosPorSegundo;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_updateVelocity;

		private SmoothVectors m_updatePositions;

		private ForcedUpdateId lastUid;

		[Obsolete("", true)]
		private Vector3 m_fixedUpdateVelocity;

		[Obsolete("", true)]
		private SmoothVectors m_fixedUpdatePositions;

		[Obsolete("", true)]
		private ForcedFixedUpdateId lastFUid;

		private bool m_usaRigidBody;

		private Rigidbody m_rigid;

		private MassModifier m_MassModifier;

		public Vector3 velocidadEnDeltaTime
		{
			get
			{
				if (m_updatePositions.fulled && !lastUid.IsCurrent())
				{
					m_updateVelocity = m_updatePositions.velocidadPromedio;
					lastUid = ForcedUpdateId.current;
				}
				return m_updateVelocity;
			}
		}

		[Obsolete("", true)]
		public Vector3 velocidadEnFixedDeltaTime
		{
			get
			{
				if (m_fixedUpdatePositions.length >= 2 && !lastFUid.IsCurrent())
				{
					m_fixedUpdateVelocity = m_fixedUpdatePositions.velocidadPromedio;
					lastFUid = ForcedFixedUpdateId.current;
				}
				return m_fixedUpdateVelocity;
			}
		}

		public Vector3 metrosPorSegundo => velocidadEnDeltaTime / Time.deltaTime;

		public Vector3 physicsMetrosPorSegundo => (m_usaRigidBody && m_rigid != null) ? m_rigid.linearVelocity : m_fixedUpdateVelocityMetrosPorSegundo;

		public sealed override int updateEvent1Index => 48;

		public sealed override int updateEvent2Index => -1;

		public Rigidbody rigid => m_rigid;

		public bool usaRigidBody => m_usaRigidBody;

		public IMassModifier massModifier => m_MassModifier;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_updatePositions = new SmoothVectors(4);
			m_MassModifier = this.GetComponentNotNull<MassModifier>();
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_rigid = GetComponentInParent<Rigidbody>();
			m_usaRigidBody = m_rigid != null;
			if (m_usaRigidBody)
			{
				Vector3 velocity = m_rigid.linearVelocity;
				m_updateVelocity = velocity * Time.deltaTime;
			}
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_updatePositions.Clear();
			m_rigid = null;
		}

		public sealed override void OnUpdateEvent1()
		{
			m_updatePositions.Add(base.transform.position);
			if (!m_updatePositions.fulled && m_usaRigidBody)
			{
				m_updateVelocity = m_rigid.linearVelocity * Time.deltaTime;
			}
			if (debugLog)
			{
				Debug.Log("Update cur. vel: " + velocidadEnDeltaTime.magnitude + " m/s: " + metrosPorSegundo.magnitude, this);
			}
		}

		public sealed override void OnUpdateEvent2()
		{
			if (m_usaRigidBody)
			{
				m_fixedUpdateVelocityMetrosPorSegundo = m_rigid.linearVelocity;
			}
		}

		string IStepVelocitySaver.name => base.name;

		bool IStepVelocitySaver.enabled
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

		Transform IStepVelocitySaver.transform => base.transform;
	}
}
