using UnityEngine;

namespace Assets.TValle.BeachGirl
{
	public interface IHitSkin
	{
		Rigidbody rigid { get; }

		bool PointIsInside(Vector3 worldPoint);
	}
}
