using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	public class ShapeKey
	{
		private SkinnedMeshRenderer m_skinned;

		private int m_IndexInMesh;

		public float weight => m_skinned.GetBlendShapeWeight(m_IndexInMesh) / 100f;

		public ShapeKey(SkinnedMeshRenderer origen, string nombre)
		{
			m_IndexInMesh = origen.sharedMesh.GetBlendShapeIndex(nombre);
			m_skinned = origen;
		}
	}
}
