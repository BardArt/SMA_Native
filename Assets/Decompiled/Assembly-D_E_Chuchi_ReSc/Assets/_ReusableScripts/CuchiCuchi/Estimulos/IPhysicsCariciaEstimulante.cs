using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Estimulos
{
	[Obsolete]
	public interface IPhysicsCariciaEstimulante : IInteraccionEstimulante
	{
		List<Collider> colliders { get; }

		List<Rigidbody> rigids { get; }

		float maxMaxRelativeVelocity { get; }

		float maxTotalRelativeVelocity { get; }

		float maxMaxImpulse { get; }

		float maxTotalImpulse { get; }

		float maxMaxEmulatedRelativeStepVelocity { get; }

		float maxTotalEmulatedRelativeStepVelocity { get; }
	}
}
