using System;
using GPUTools.Common.Scripts.PL.Tools;
using GPUTools.Skinner.Scripts.Abstract;
using UnityEngine;

namespace GPUTools.Skinner.Scripts.Providers
{
	[Serializable]
	public class MeshProvider : IMeshProvider
	{
		public ScalpMeshType Type;

		[SerializeField]
		public SkinnedMeshProvider SkinnedProvider = new SkinnedMeshProvider();

		[SerializeField]
		public StaticMeshProvider StaticProvider = new StaticMeshProvider();

		public Transform rootBone => Type switch
		{
			ScalpMeshType.Static => StaticProvider.rootBone, 
			ScalpMeshType.Skinned => SkinnedProvider.rootBone, 
			_ => throw new ArgumentOutOfRangeException(Type.ToString()), 
		};

		public Matrix4x4 ToWorldMatrix => GetCurrentProvider().ToWorldMatrix;

		public GpuBuffer<Matrix4x4> ToWorldMatricesBuffer => GetCurrentProvider().ToWorldMatricesBuffer;

		public Mesh Mesh => GetCurrentProvider().Mesh;

		public bool Validate(bool log)
		{
			return GetCurrentProvider().Validate(log);
		}

		public void Dispatch()
		{
			GetCurrentProvider().Dispatch();
		}

		public void Dispose()
		{
			GetCurrentProvider().Dispose();
		}

		private IMeshProvider GetCurrentProvider()
		{
			if (Type == ScalpMeshType.Static)
			{
				return StaticProvider;
			}
			return SkinnedProvider;
		}
	}
}
