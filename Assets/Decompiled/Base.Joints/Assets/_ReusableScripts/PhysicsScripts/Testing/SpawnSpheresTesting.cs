using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts.Testing
{
	public class SpawnSpheresTesting : MonoBehaviour
	{
		public Transform muzzle;

		public Collider collider;

		public Vector3 scale = Vector3.one;

		public float mass = 1f;

		public float initialVelocity = 10f;

		public int layer;

		private static Rigidbody prefab;

		private void Awake()
		{
			if (prefab == null)
			{
				prefab = GameObject.CreatePrimitive(PrimitiveType.Sphere).AddComponent<Rigidbody>();
				prefab.mass = mass;
				prefab.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
				prefab.transform.localScale = scale;
				prefab.gameObject.SetActive(value: false);
			}
		}

		private void Update()
		{
			if (Input.GetMouseButtonDown(0))
			{
				Rigidbody rigidbody = Object.Instantiate(prefab, muzzle.position, muzzle.rotation);
				rigidbody.gameObject.SetActive(value: true);
				if ((bool)collider)
				{
					Physics.IgnoreCollision(collider, rigidbody.GetComponent<Collider>());
				}
				rigidbody.gameObject.layer = layer;
				rigidbody.AddForce(muzzle.forward * initialVelocity * mass, ForceMode.Impulse);
			}
		}
	}
}
