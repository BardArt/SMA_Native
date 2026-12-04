using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[RequireComponent(typeof(Rigidbody))]
	public class GenericUnityColisionable : CustomUpdatedMonobehaviourBase, IUnityColisionable
	{
		public event Action<Collision> onCollisionEnter;

		public event Action<Collision> onCollisionExit;

		public event Action<Collision> onCollisionStay;

		private void OnCollisionEnter(Collision collision)
		{
			this.onCollisionEnter?.Invoke(collision);
		}

		private void OnCollisionStay(Collision collision)
		{
			this.onCollisionStay?.Invoke(collision);
		}

		private void OnCollisionExit(Collision collision)
		{
			this.onCollisionExit?.Invoke(collision);
		}
	}
}
