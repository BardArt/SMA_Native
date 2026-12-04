using System;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Skinner.Scripts.Abstract;
using UnityEngine;

namespace GPUTools.Skinner.Scripts.Providers
{
	[Serializable]
	public class StaticMeshProvider : IMeshProvider
	{
		[SerializeField]
		public MeshFilter MeshFilter;

		private GpuBuffer<Matrix4x4> toWorldMatricesBuffer;

		private GpuBuffer<Matrix4x4> oldToWorldMatricesBuffer;

		public Transform rootBone => MeshFilter.transform;

		public Matrix4x4 ToWorldMatrix => MeshFilter.transform.localToWorldMatrix;

		public GpuBuffer<Matrix4x4> ToWorldMatricesBuffer
		{
			get
			{
				UpdateToWorldMatrices();
				return toWorldMatricesBuffer;
			}
		}

		public Mesh Mesh => MeshFilter.sharedMesh;

		public bool Validate(bool log)
		{
			return MeshFilter != null;
		}

		private void UpdateToWorldMatrices()
		{
			if (toWorldMatricesBuffer == null)
			{
				toWorldMatricesBuffer = new GpuBuffer<Matrix4x4>(1, 64);
			}
			toWorldMatricesBuffer.Data[0] = MeshFilter.transform.localToWorldMatrix;
			toWorldMatricesBuffer.PushData();
		}

		public void Dispatch()
		{
			UpdateToWorldMatrices();
		}

		public void Dispose()
		{
			if (toWorldMatricesBuffer != null)
			{
				toWorldMatricesBuffer.Dispose();
			}
		}
	}
}
