using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.NormalsFixers
{
	public class NormalFixer : MonoBehaviour
	{
		public SkinnedMeshRenderer m_renderer;

		private Mesh m_baked;

		private Mesh m_working;

		private Mesh m_original;

		private Vector3[] m_originalNormals;

		private List<Vector3> m_DrawingNormals;

		private List<Vector3> m_BakedNormals;

		private void Start()
		{
			m_original = m_renderer.sharedMesh;
			m_working = Object.Instantiate(m_original);
			m_working.MarkDynamic();
			m_baked = Object.Instantiate(m_original);
			m_baked.MarkDynamic();
			m_renderer.sharedMesh = m_working;
			m_originalNormals = m_original.normals;
			m_DrawingNormals = new List<Vector3>(m_originalNormals);
			m_BakedNormals = new List<Vector3>(m_originalNormals.Length);
		}

		private void LateUpdate()
		{
			m_renderer.sharedMesh = m_original;
			m_renderer.BakeMesh(m_baked);
			m_renderer.sharedMesh = m_working;
			m_baked.GetNormals(m_BakedNormals);
			for (int i = 0; i < m_originalNormals.Length; i++)
			{
				m_DrawingNormals[i] = m_originalNormals[i] / m_BakedNormals[i].magnitude;
			}
			m_working.SetNormals(m_DrawingNormals);
		}

		private void OnDestroy()
		{
			m_renderer.sharedMesh = m_original;
			Object.Destroy(m_baked);
			Object.Destroy(m_working);
		}
	}
}
