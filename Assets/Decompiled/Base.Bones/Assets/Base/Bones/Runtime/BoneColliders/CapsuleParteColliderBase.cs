using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets.Base.Bones.Runtime.BoneColliders
{
	public abstract class CapsuleParteColliderBase<Tcol> : BoneColliderGeneric<Tcol>, ICapsuleParteCollider where Tcol : Collider
	{
		public abstract Vector3 worldpoint0 { get; }

		public abstract Vector3 worldcenter { get; }

		public abstract Vector3 worldpoint1 { get; }

		public abstract float radius { get; }

		public abstract float height { get; }
	}
}
