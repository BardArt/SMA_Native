using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public abstract class ColisionEmuladaV2 : ColisionBasicaV2, IClearable
	{
		protected class OwnColisionEmuladaData : IColisionEmuladaData, IClearable
		{
			public Collider otherCollider { get; set; }

			public Collider ownCollider { get; set; }

			public IStepVelocitySaverEmulated ownSaver { get; set; }

			public void Clear()
			{
				otherCollider = null;
				ownCollider = null;
				ownSaver = null;
			}

			public void PoblarDesdeOtraData(IColisionEmuladaData otra)
			{
				if (otra == this)
				{
					throw new InvalidOperationException();
				}
				otherCollider = otra.otherCollider;
				ownCollider = otra.ownCollider;
				ownSaver = otra.ownSaver;
			}
		}

		protected OwnColisionEmuladaData m_data = new OwnColisionEmuladaData();

		public IColisionEmuladaData data => m_data;

		public override Collider colliderChocandonos
		{
			get
			{
				if (m_data == null)
				{
					return null;
				}
				return m_data.otherCollider;
			}
		}

		public override Rigidbody rigidbodyChocandonos
		{
			get
			{
				if (m_data == null || m_data.otherCollider == null)
				{
					return null;
				}
				return m_data.otherCollider.attachedRigidbody;
			}
		}

		public void PoblarDesdeData(IColisionEmuladaData data, Vector3 normal, Vector3 point, IStepVelocitySaverEmulated nosotrosSaver, Transform reference)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data", "data null reference.");
			}
			if (data.ownCollider == null)
			{
				throw new ArgumentNullException("ownCollider", "ownCollider null reference.");
			}
			if (data.otherCollider == null)
			{
				throw new ArgumentNullException("otherCollider", "otherCollider null reference.");
			}
			if (normal == Vector3.zero)
			{
				throw new InvalidOperationException();
			}
			m_data.PoblarDesdeOtraData(data);
			Poblar(reference, normal, point, nosotrosSaver);
		}

		protected override void OnClear()
		{
			m_data.Clear();
			OnClearEmulada();
		}

		protected abstract void OnClearEmulada();
	}
}
