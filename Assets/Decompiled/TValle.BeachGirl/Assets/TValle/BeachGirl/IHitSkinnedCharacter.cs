using System.Collections.Generic;
using UnityEngine;

namespace Assets.TValle.BeachGirl
{
	public interface IHitSkinnedCharacter : ISkinnedCharacter, IComponentStartable, IComponentAwakeable
	{
		bool usesHitSkins { get; }

		bool enableHitSkins { get; }

		IReadOnlyList<IHitSkin> hitSkins { get; }

		void ReIgnoreSkinSelfCollisions();

		void IgnoreSkinCollisionsVersus(Collider other, bool ignore = true);

		void GetConvexColliders(List<MeshCollider> convexCollidersResult);
	}
}
