using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts
{
	public sealed class ForcedFixedJoint : CustomUpdatedMonobehaviourBase
	{
		public Rigidbody connectedBody;

		public float connectedMassScale = 1f;

		public bool noForceOffsets;

		private FixedJoint m_fixedJoint;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_positionOffset = Vector3.zero;

		[ReadOnlyUI]
		[SerializeField]
		private Quaternion m_rotationOffset = Quaternion.identity;

		private bool m_haGuardadoAtributos;

		private Vector3 m_lastPosition = Vector3.zero;

		private Quaternion m_lastRotation = Quaternion.identity;

		private SphereCollider m_dummyCollider;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.afterFixedUpdates1;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.beforeFixedUpdates3;

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				if (connectedBody == null)
				{
					throw new ArgumentNullException("connectedBody", "connectedBody null reference.");
				}
				m_fixedJoint = base.gameObject.AddComponent<FixedJoint>();
				m_fixedJoint.connectedBody = connectedBody;
				m_fixedJoint.connectedMassScale = connectedMassScale;
				m_dummyCollider = base.transform.CreateChild("DummyCollider").gameObject.AddComponent<SphereCollider>();
				m_dummyCollider.radius = 0.01f;
				m_dummyCollider.gameObject.layer = 31;
				m_positionOffset = Matrix4x4.TRS(connectedBody.transform.position, connectedBody.transform.rotation, Vector3.one).inverse.MultiplyPoint3x4(base.transform.position);
				m_rotationOffset = Quaternion.Inverse(connectedBody.rotation) * base.transform.rotation;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_fixedJoint)
			{
				UnityEngine.Object.Destroy(m_fixedJoint);
			}
			if ((bool)m_dummyCollider)
			{
				UnityEngine.Object.Destroy(m_dummyCollider.gameObject);
			}
			m_fixedJoint = null;
			m_positionOffset = Vector3.zero;
			m_rotationOffset = Quaternion.identity;
			m_haGuardadoAtributos = false;
		}

		public override void OnUpdateEvent1()
		{
			if (!noForceOffsets)
			{
				m_haGuardadoAtributos = true;
				m_lastPosition = connectedBody.position;
				m_lastRotation = connectedBody.rotation;
				Vector3 position = connectedBody.position + connectedBody.rotation * m_positionOffset;
				Quaternion rotation = connectedBody.rotation * m_rotationOffset;
				base.transform.SetPositionAndRotation(position, rotation);
			}
		}

		public override void OnUpdateEvent2()
		{
			if (m_haGuardadoAtributos)
			{
				connectedBody.transform.SetPositionAndRotation(m_lastPosition, m_lastRotation);
			}
			m_haGuardadoAtributos = false;
		}

		private void OnDrawGizmosSelected()
		{
			if (Application.isPlaying && base.isActiveAndEnabled && !(connectedBody == null))
			{
				Vector3 position = connectedBody.position + connectedBody.rotation * m_positionOffset;
				Quaternion quaternion = connectedBody.rotation * m_rotationOffset;
				DebugExtension.DrawArrow(position, quaternion * Vector3.forward * 0.1f, Color.blue);
				DebugExtension.DrawArrow(position, quaternion * Vector3.up * 0.1f, Color.green);
				DebugExtension.DrawArrow(position, quaternion * Vector3.right * 0.1f, Color.red);
			}
		}
	}
}
