using System;
using UnityEngine;

namespace Assets
{
	public interface ICharacterNavegable
	{
		ICharacter self { get; }

		bool isNavigating { get; }

		bool isGoingToNavite { get; }

		void NavToTarget(Transform target, bool interrupt, float maxMagnitude, float cornerDistanceMod, bool OnlyStrafe, Vector3? finalOrientation = null, Action staredCallback = null, Action<bool> stoppedCallback = null);

		void TurnTo(Vector3 worldDirection, bool interrupt, float errorAngleMod = 1f, float startVelMod = 1f, float stopVelMod = 1f, Action staredCallback = null, Action<bool> stoppedCallback = null);
	}
}
