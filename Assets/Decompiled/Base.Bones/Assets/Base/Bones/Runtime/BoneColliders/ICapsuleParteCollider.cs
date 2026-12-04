using UnityEngine;

namespace Assets.Base.Bones.Runtime.BoneColliders
{
	public interface ICapsuleParteCollider
	{
		Vector3 worldpoint0 { get; }

		Vector3 worldcenter { get; }

		Vector3 worldpoint1 { get; }

		float lastFollowEscale { get; }

		float radius { get; }

		float height { get; }
	}
}
