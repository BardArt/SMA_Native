using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public class IgnoreAllCollisionsOnChildren : MonoBehaviour
	{
		private void Start()
		{
			GetComponentsInChildren<Collider>().Colisionar(delegate(Collider a, Collider b)
			{
				Physics.IgnoreCollision(a, b);
			});
		}
	}
}
