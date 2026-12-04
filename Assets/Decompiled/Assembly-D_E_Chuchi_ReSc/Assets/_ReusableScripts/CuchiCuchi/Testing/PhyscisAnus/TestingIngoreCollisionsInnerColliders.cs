using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Testing.PhyscisAnus
{
	public class TestingIngoreCollisionsInnerColliders : MonoBehaviour
	{
		public List<Collider> colliders = new List<Collider>();

		private void Awake()
		{
			GetComponentsInChildren(includeInactive: true, colliders);
			ExtendedMonoBehaviour.CollideListItems(colliders, delegate(Collider a, Collider b)
			{
				Physics.IgnoreCollision(a, b);
			});
		}
	}
}
