using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	public interface IColisionEmuladaPreCasteadaData : IColisionEmuladaPreQueryData, IColisionEmuladaData
	{
		Vector3 barycentricCoordinate { get; }

		int triangleIndex { get; }
	}
}
