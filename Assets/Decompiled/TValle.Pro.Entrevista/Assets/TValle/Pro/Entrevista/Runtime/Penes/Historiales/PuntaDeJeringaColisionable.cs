using System;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Penes.Historiales
{
	public class PuntaDeJeringaColisionable : CustomMonobehaviour, IEmualtedColisionable
	{
		public class ColisionEmuladaData : IColisionEmuladaPreQueryData, IColisionEmuladaData
		{
			public IStepVelocitySaverEmulated ownSaver { get; set; }

			public Collider ownCollider { get; set; }

			public Collider otherCollider { get; set; }

			public Vector3 point { get; set; }

			public Vector3 normal { get; set; }

			public void Clear()
			{
				ownSaver = null;
				ownCollider = null;
				otherCollider = null;
			}
		}

		private IStepVelocitySaverEmulated m_ownSaver;

		private CapsuleCollider m_agujaCollider;

		private ColisionEmuladaData m_eventArgs = new ColisionEmuladaData();

		public event Action<IColisionEmuladaData> onContact;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		public void Init(IStepVelocitySaverEmulated ownSaver, CapsuleCollider agujaCollider)
		{
			if (agujaCollider == null)
			{
				throw new ArgumentNullException("agujaCollider", "agujaCollider null reference.");
			}
			if (ownSaver == null)
			{
				throw new ArgumentNullException("ownSaver", "ownSaver null reference.");
			}
			m_ownSaver = ownSaver;
			m_agujaCollider = agujaCollider;
			Initialize();
			ManualStart();
		}

		private void OnTriggerEnter(Collider other)
		{
			OnTrigger(other);
		}

		private void OnTriggerStay(Collider other)
		{
			OnTrigger(other);
		}

		private void OnTrigger(Collider other)
		{
			try
			{
				Transform obj = m_agujaCollider.transform;
				float height = m_agujaCollider.height;
				Vector3 forward = obj.forward;
				Vector3 position = obj.position;
				Vector3 origin = position - forward * height;
				if (other.Raycast(new Ray(origin, forward), out var hitInfo, height * 1.01f) || other.Raycast(new Ray(position, -forward), out hitInfo, height * 1.01f))
				{
					m_eventArgs.otherCollider = other;
					m_eventArgs.ownCollider = m_agujaCollider;
					m_eventArgs.ownSaver = m_ownSaver;
					m_eventArgs.point = hitInfo.point;
					m_eventArgs.normal = hitInfo.normal;
					this.onContact?.Invoke(m_eventArgs);
				}
			}
			finally
			{
				m_eventArgs.Clear();
			}
		}
	}
}
