using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public abstract class ColisionPhysicaV2 : ColisionBasicaV2, IClearable
	{
		[ReadOnlyUI]
		[SerializeField]
		private CollisionData m_data = new CollisionData();

		public sealed override bool usaPhyscisVelocidadRelativa => true;

		public sealed override Vector3 physcisVelocidadRelativa => m_data.relativeVelocity;

		public override Collider colliderChocandonos => m_data.collider;

		public override Rigidbody rigidbodyChocandonos => m_data.rigidbody;

		public CollisionData data => m_data;

		public void PoblarDesdeCollision(Collision collision, Vector3 normal, Vector3 point, IStepVelocitySaverEmulated nosotrosSaver, Transform reference)
		{
			if (collision == null)
			{
				throw new ArgumentNullException("collision", "collision null reference.");
			}
			m_data.Poblar(collision);
			Poblar(reference, normal, point, nosotrosSaver);
		}

		protected sealed override void OnClear()
		{
			m_data.Clear();
			OnClearPhysica();
		}

		protected abstract void OnClearPhysica();
	}
}
