using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IColisionEmuladaPreQueryData : IColisionEmuladaData
	{
		Vector3 point { get; }

		Vector3 normal { get; }
	}
}
