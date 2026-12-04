using System;
using Assets.Scripts.MeshCalcules;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Abstracts;
using Assets.TValle.MeshCalcules.Runtime.V2;
using Assets.TValle.Tools.Runtime.MeshNormalImporter;
using Unity.Collections;

namespace Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.WorkingMeshCalcules.Abstracts
{
	[Obsolete]
	public abstract class BaseWorkingMeshWithCustomNormals : BaseWorkingMesh, IWorkingMeshWithCustomNormals, IWorkingMesh, IMeshData, IMeshComponentInitializable, IMeshGetter, IMeshOriginalDataGetter, IMeshBoneWeightsDataGetter, IMeshBlendShapesDataGetter, IMeshSkinningDataGetter, IWorkingMeshMesh, IMeshOriginalWithCustomNormalsDataGetter
	{
		private MeshCustomNormals m_MeshCustomNormals;

		public NativeArray<Unity.Mathematics.float3>.ReadOnly calculedNormalesOriginales => m_MeshCustomNormals.calculedNormals;

		public NativeArray<Unity.Mathematics.float3>.ReadOnly customNormalesOffsets => m_MeshCustomNormals.customNormals;

		protected override void PreInitiating()
		{
			m_MeshCustomNormals = GetComponent<MeshCustomNormals>();
			if (m_MeshCustomNormals == null)
			{
				throw new ArgumentNullException("m_MeshCustomNormals", "m_MeshCustomNormals null reference.");
			}
			m_MeshCustomNormals.Awake();
		}

		protected override void Initiating()
		{
		}
	}
}
