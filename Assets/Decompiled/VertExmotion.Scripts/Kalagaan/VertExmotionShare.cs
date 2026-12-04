using UnityEngine;

namespace Kalagaan
{
	public class VertExmotionShare : MonoBehaviour
	{
		public VertExmotion m_reference;

		public bool m_copyDeltaPosition = true;

		public bool m_copyRotation = true;

		private MeshRenderer m_meshRenderer;

		private SkinnedMeshRenderer m_skinMeshRenderer;

		private MaterialPropertyBlock m_matPropBlk;

		private Vector3 m_referenceLastPosition;

		private Vector4[] newSensorsPos = new Vector4[VertExmotionBase.MAX_SENSOR];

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
				m_meshRenderer.sharedMaterial = m_reference.GetComponent<MeshRenderer>().material;
				GetComponent<MeshFilter>().sharedMesh = m_reference.GetComponent<MeshFilter>().sharedMesh;
			}
			m_skinMeshRenderer = GetComponent<SkinnedMeshRenderer>();
			if (m_skinMeshRenderer != null && m_reference.GetComponent<SkinnedMeshRenderer>() != null)
			{
				m_skinMeshRenderer.sharedMaterial = m_reference.GetComponent<SkinnedMeshRenderer>().material;
				m_skinMeshRenderer.sharedMesh = m_reference.GetComponent<SkinnedMeshRenderer>().sharedMesh;
			}
			m_referenceLastPosition = m_reference.transform.position;
		}

		private void LateUpdate()
		{
			if (!(m_reference == null) && (!(m_meshRenderer == null) || !(m_skinMeshRenderer == null)))
			{
				m_matPropBlk = m_reference.m_matPropBlk;
				if (newSensorsPos.Length != m_reference.m_shaderSensorPos.Length)
				{
					newSensorsPos = new Vector4[m_reference.m_shaderSensorPos.Length];
				}
				for (int i = 0; i < m_reference.m_shaderSensorPos.Length; i++)
				{
					newSensorsPos[i] = base.transform.TransformPoint(m_reference.transform.InverseTransformPoint(m_reference.m_shaderSensorPos[i]));
				}
				m_matPropBlk.SetVectorArray("KVM_SensorPosition", newSensorsPos);
				if (m_meshRenderer != null)
				{
					m_meshRenderer.SetPropertyBlock(m_reference.m_matPropBlk);
				}
				if (m_skinMeshRenderer != null)
				{
					m_skinMeshRenderer.SetPropertyBlock(m_reference.m_matPropBlk);
				}
				m_matPropBlk.SetVectorArray("KVM_SensorPosition", m_reference.m_shaderSensorPos);
				if (m_copyDeltaPosition)
				{
					base.transform.position += m_reference.transform.position - m_referenceLastPosition;
				}
				if (m_copyRotation)
				{
					base.transform.rotation = m_reference.transform.rotation;
				}
				m_referenceLastPosition = m_reference.transform.position;
			}
		}
	}
}
