using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public class TvalleUpdateNormalsKernel : TvalleGPUKernel
	{
		private SkinnedMeshRenderer m_smr;

		private GraphicsBuffer m_gb;

		private ComputeBuffer m_customNormalsBuffer;

		private int m_lastFrameCount;

		public TvalleUpdateNormalsKernel(SkinnedMeshRenderer renderer, string ComputeShaderPath, string KernelName)
		{
			m_smr = renderer;
			ComputeShader cs = UnityEngine.Object.Instantiate(Resources.Load<ComputeShader>(ComputeShaderPath));
			Init(cs, KernelName);
			Mesh sharedMesh = m_smr.sharedMesh;
			m_customNormalsBuffer = new ComputeBuffer(sharedMesh.vertexCount, Marshal.SizeOf(typeof(Vector3)));
			m_customNormalsBuffer.SetData(sharedMesh.normals);
			m_cs.SetInt("_VertexCount", sharedMesh.vertexCount);
			SetBuffer("_CustomNormals", m_customNormalsBuffer);
		}

		public void VBufferUpdate(NativeArray<float3> normals)
		{
			if (Application.isPlaying && Time.frameCount != m_lastFrameCount && !(m_cs == null))
			{
				m_lastFrameCount = Time.frameCount;
				int nbVertex = 0;
				GetVertexBuffer(ref m_gb, out nbVertex);
				if (m_gb != null)
				{
					SetBuffer("_VertexBuffer", m_gb);
					m_cs.SetInt("_VertexBufferStride", m_gb.stride);
					m_customNormalsBuffer.SetData(normals);
					Dispatch(nbVertex);
				}
			}
		}

		private void GetVertexBuffer(ref GraphicsBuffer vb, out int nbVertex)
		{
			nbVertex = 0;
			vb?.Dispose();
			if (m_smr != null)
			{
				vb = m_smr.GetVertexBuffer();
				nbVertex = m_smr.sharedMesh.vertexCount;
			}
		}

		public void Dispose()
		{
			ReleaseBuffer(ref m_customNormalsBuffer);
			ReleaseBuffer(ref m_gb);
		}

		private static void ReleaseBuffer(ref ComputeBuffer Buffer)
		{
			if (Buffer != null)
			{
				Buffer.Release();
			}
			Buffer = null;
		}

		private static void ReleaseBuffer(ref GraphicsBuffer Buffer)
		{
			if (Buffer != null)
			{
				Buffer.Release();
			}
			Buffer = null;
		}
	}
}
