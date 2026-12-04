using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.TValle.Tools.Runtime.MeshNormalImporter
{
	public class MeshCustomNormals : MonoBehaviour, IMeshCustomNormalsImporter
	{
		[SerializeField]
		[HideInInspector]
		private float3[] m_calculedNormalsFromImporter;

		[SerializeField]
		[HideInInspector]
		private float3[] m_customNormalsFromImporter;

		private NativeArray<float3> m_calculedNormals;

		private NativeArray<float3> m_customNormals;

		public NativeArray<float3>.ReadOnly calculedNormals => m_calculedNormals.AsReadOnly();

		public NativeArray<float3>.ReadOnly customNormals => m_customNormals.AsReadOnly();

		void IMeshCustomNormalsImporter.Import(NativeArray<float3>.ReadOnly CalculedNormals, NativeArray<float3>.ReadOnly CustomNormals)
		{
			m_calculedNormalsFromImporter = CalculedNormals.ToArray();
			m_customNormalsFromImporter = CustomNormals.ToArray();
		}

		public void Awake()
		{
			if (!m_calculedNormals.IsCreated)
			{
				m_calculedNormals = new NativeArray<float3>(m_calculedNormalsFromImporter, Allocator.Persistent);
			}
			if (!m_customNormals.IsCreated)
			{
				m_customNormals = new NativeArray<float3>(m_customNormalsFromImporter, Allocator.Persistent);
			}
		}

		private void OnDestroy()
		{
			m_calculedNormals.Dispose();
			m_customNormals.Dispose();
		}
	}
}
