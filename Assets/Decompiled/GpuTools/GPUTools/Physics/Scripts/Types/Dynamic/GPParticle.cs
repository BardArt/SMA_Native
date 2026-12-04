using UnityEngine;

namespace GPUTools.Physics.Scripts.Types.Dynamic
{
	public struct GPParticle
	{
		public Vector3 Position;

		public Vector3 LastPosition;

		public Vector3 Correction;

		public float Radius;

		public GPParticle(Vector3 position, float radius)
		{
			Position = position;
			LastPosition = position;
			Correction = Vector3.zero;
			Radius = radius;
		}

		public static int Size()
		{
			return 40;
		}
	}
}
