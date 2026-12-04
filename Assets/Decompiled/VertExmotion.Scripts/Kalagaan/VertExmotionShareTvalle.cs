using UnityEngine;

namespace Kalagaan
{
	public class VertExmotionShareTvalle : MonoBehaviour
	{
		public VertExmotion m_reference;

		public bool m_copyDeltaPosition = true;

		public bool m_copyRotation = true;

		private MeshRenderer m_meshRenderer;

		private SkinnedMeshRenderer m_skinMeshRenderer;

		private MaterialPropertyBlock m_matPropBlk;

		private Vector3 m_referenceLastPosition;

		private void Start()
		{
			if (m_reference == null)
			{
				Debug.LogError("VertExmotionShare need a VertExmotion instance as reference.");
				return;
			}
			m_meshRenderer = GetComponent<MeshRenderer>();
			if (m_meshRenderer != null && m_reference.GetComponent<MeshRenderer>() != null)
			{
				GetComponent<MeshFilter>().sharedMesh = m_reference.GetComponent<MeshFilter>().sharedMesh;
			}
			m_skinMeshRenderer = GetComponent<SkinnedMeshRenderer>();
			if (m_skinMeshRenderer != null && m_reference.GetComponent<SkinnedMeshRenderer>() != null)
			{
				m_skinMeshRenderer.sharedMesh = m_reference.GetComponent<SkinnedMeshRenderer>().sharedMesh;
			}
			m_referenceLastPosition = m_reference.transform.position;
		}

		private void LateUpdate()
		{
		}
	}
}
