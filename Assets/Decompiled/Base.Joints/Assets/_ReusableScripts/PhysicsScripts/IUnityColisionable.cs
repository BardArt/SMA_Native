using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IUnityColisionable
	{
		event Action<Collision> onCollisionEnter;

		event Action<Collision> onCollisionStay;

		event Action<Collision> onCollisionExit;
	}
}
