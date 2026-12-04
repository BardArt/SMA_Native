using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.MeshCalcules.AbstractLayer.Jobs;
using Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules;
using Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules.Jobs;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules.ImplementacionLayer.RecalculeNormals
{
	public class VertexGroupNormalRecalculator : MonoBehaviour, IVertexGroupNormalRecalculator
	{
		public bool multiplicarNormalesPorMainVertexGroupWeights;

		public bool fixSharingNormals = true;

		public List<string> vertexGroups;

		private IWorkingMeshSemiWritable m_IWorkingMesh;

		private IVertexGroupNormalRecalculatorLayoutProductor m_layoutProductor;

		public float offsetWeights = 1f;

		private bool m_initiated;

		private int m_cantidadDeFacesSinFantasmas;

		private JobHandle? m_toUpdateNormalsHandle;

		private JobHandle? m_toUpdateNormalsOffsetsHandle;

		private JobHandle? m_inyectWithLayoutHandle;

		private int[] m_boneIndexes;

		private NativeArray<Face> m_usandoFaces;

		private NativeArray<int> m_localIndexToMeshIndex;

		private NativeArray<float> m_capacidadDeOverrideNormalsOffsetsDeLocales;

		private NativeArray<int> m_sharingVertexCount;

		private NativeArray<int> m_sharingVertexIndexes;

		private NativeArray<float3> m_vertexGroup_Vertices;

		private NativeArray<float3> m_fantasmas_Vertices;

		private NativeArray<float> m_mainBoneWeights;

		private NativeArray<float> m_offsetWeights;

		private NativeArray<float3> m_vectexNormals1;

		private NativeArray<float3> m_vectexNormals2;

		private NativeArray<float3> m_vectexNormals3;

		private NativeArray<float3> m_vectexNormalsResult;

		private NativeArray<float3> m_faceNormalResultado;

		public bool initiated => m_initiated;

		public int vertexCount => m_vertexGroup_Vertices.Length;

		public int vertexWithFantasmasCount => m_vertexGroup_Vertices.Length + m_fantasmas_Vertices.Length;

		public int userBoneCount => m_boneIndexes.Length;

		public IReadOnlyList<int> vertexGroupsIndex => m_boneIndexes;

		public IVertexGroupNormalRecalculatorLayoutProductor layoutProductor => m_layoutProductor;

		float IVertexGroupNormalRecalculator.offsetWeights
		{
			get
			{
				return offsetWeights;
			}
			set
			{
				offsetWeights = value;
			}
		}

		private IEnumerator Start()
		{
			m_layoutProductor = GetComponent<IVertexGroupNormalRecalculatorLayoutProductor>();
			m_IWorkingMesh = GetComponentInParent<IWorkingMeshSemiWritable>();
			if (m_IWorkingMesh == null)
			{
				throw new ArgumentNullException("m_IWorkingMesh", "m_IWorkingMesh null reference.");
			}
			if (!m_IWorkingMesh.isInitiated)
			{
				m_IWorkingMesh.Initiate();
			}
			if (!m_IWorkingMesh.isInitiated)
			{
				throw new InvalidOperationException();
			}
			yield return Init();
		}

		private void OnDestroy()
		{
			m_capacidadDeOverrideNormalsOffsetsDeLocales.Dispose();
			m_localIndexToMeshIndex.Dispose();
			m_usandoFaces.Dispose();
			m_sharingVertexCount.Dispose();
			m_sharingVertexIndexes.Dispose();
			m_mainBoneWeights.Dispose();
			m_offsetWeights.Dispose();
			m_faceNormalResultado.Dispose();
			m_vectexNormalsResult.Dispose();
			m_vectexNormals1.Dispose();
			m_vectexNormals2.Dispose();
			m_vectexNormals3.Dispose();
			m_vertexGroup_Vertices.Dispose();
			m_fantasmas_Vertices.Dispose();
		}

		private IEnumerator Init()
		{
			if (m_initiated)
			{
				throw new InvalidOperationException();
			}
			if (vertexGroups.Count == 0)
			{
				throw new NotSupportedException();
			}
			List<int> list = new List<int>(vertexGroups.Count);
			for (int i = 0; i < vertexGroups.Count; i++)
			{
				list.Add(m_IWorkingMesh.meshSkeleton.IndexDeBone(vertexGroups[i]));
			}
			if (list.Count != vertexGroups.Count)
			{
				throw new InvalidOperationException();
			}
			m_boneIndexes = list.ToArray();
			HashSet<int> verticesEnVG = new HashSet<int>();
			Dictionary<int, float> mainVGWeights = new Dictionary<int, float>();
			for (int j = 0; j < m_IWorkingMesh.boneWeightsCount; j++)
			{
				BoneWeight8 boneWeight = m_IWorkingMesh.boneWeights[j];
				if (boneWeight.ContieneBoneAny(m_boneIndexes))
				{
					verticesEnVG.Add(j);
				}
				if (boneWeight.ContieneBone(m_boneIndexes[0], out var weight))
				{
					mainVGWeights.Add(j, weight);
				}
			}
			HashSet<int> hashSet = new HashSet<int>();
			List<Face> list2 = new List<Face>(verticesEnVG.Count);
			for (int k = 0; k < m_IWorkingMesh.trianglesCount; k += 3)
			{
				int num = m_IWorkingMesh.triangles[k];
				int num2 = m_IWorkingMesh.triangles[k + 1];
				int num3 = m_IWorkingMesh.triangles[k + 2];
				if (verticesEnVG.Contains(num) || verticesEnVG.Contains(num2) || verticesEnVG.Contains(num3))
				{
					bool flag = verticesEnVG.Contains(num) && verticesEnVG.Contains(num2) && verticesEnVG.Contains(num3);
					hashSet.Add(num);
					hashSet.Add(num2);
					hashSet.Add(num3);
					Face item = default(Face);
					item.index_ContieneFantasma = new int2(-1, (!flag) ? 1 : (-1));
					item.v1 = default(FaceVertex);
					item.v1.indicesIn_Mesh_VG_Fantasma.x = num;
					item.v2 = default(FaceVertex);
					item.v2.indicesIn_Mesh_VG_Fantasma.x = num2;
					item.v3 = default(FaceVertex);
					item.v3.indicesIn_Mesh_VG_Fantasma.x = num3;
					list2.Add(item);
				}
			}
			IEnumerable<Face> enumerable = list2.Where((Face f) => f.index_ContieneFantasma.y == -1);
			IEnumerable<Face> enumerable2 = list2.Where((Face f) => f.index_ContieneFantasma.y == 1);
			m_cantidadDeFacesSinFantasmas = list2.Count;
			Face[] faces = new Face[list2.Count];
			int num4 = 0;
			foreach (Face item2 in enumerable)
			{
				Face current = item2;
				current.index_ContieneFantasma.x = num4;
				faces[num4] = current;
				num4++;
			}
			foreach (Face item3 in enumerable2)
			{
				Face current2 = item3;
				current2.index_ContieneFantasma.x = num4;
				faces[num4] = current2;
				num4++;
			}
			HashSet<int> verticesFantasmas = new HashSet<int>(hashSet);
			verticesFantasmas.ExceptWith(verticesEnVG);
			yield return null;
			m_usandoFaces = new NativeArray<Face>(faces, Allocator.Persistent);
			m_vertexGroup_Vertices = new NativeArray<float3>(verticesEnVG.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_fantasmas_Vertices = new NativeArray<float3>(verticesFantasmas.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_localIndexToMeshIndex = new NativeArray<int>(verticesEnVG.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_mainBoneWeights = new NativeArray<float>(mainVGWeights.Count, Allocator.Persistent);
			Dictionary<int, int> m_meshIndexToLocalIndexVG = new Dictionary<int, int>(verticesEnVG.Count);
			if (m_layoutProductor == null)
			{
				int num5 = 0;
				foreach (int item4 in verticesEnVG)
				{
					m_meshIndexToLocalIndexVG.Add(item4, num5);
					m_localIndexToMeshIndex[num5] = item4;
					m_vertexGroup_Vertices[num5] = m_IWorkingMesh.verticesOriginales[item4];
					m_mainBoneWeights[num5] = mainVGWeights[item4];
					num5++;
				}
			}
			else
			{
				yield return m_layoutProductor.ProducirLayout(m_meshIndexToLocalIndexVG);
				if (m_meshIndexToLocalIndexVG.Count != verticesEnVG.Count)
				{
					throw new InvalidOperationException("Layout fallo en producirse.");
				}
				foreach (KeyValuePair<int, int> item5 in m_meshIndexToLocalIndexVG)
				{
					int key = item5.Key;
					int value = item5.Value;
					m_localIndexToMeshIndex[value] = key;
					m_vertexGroup_Vertices[value] = m_IWorkingMesh.verticesOriginales[key];
					m_mainBoneWeights[value] = mainVGWeights[key];
				}
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>(verticesFantasmas.Count);
			int num6 = 0;
			foreach (int item6 in verticesFantasmas)
			{
				dictionary.Add(item6, num6);
				m_fantasmas_Vertices[num6] = m_IWorkingMesh.verticesOriginales[item6];
				num6++;
			}
			m_capacidadDeOverrideNormalsOffsetsDeLocales = new NativeArray<float>(verticesEnVG.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_vectexNormalsResult = new NativeArray<float3>(verticesEnVG.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_offsetWeights = new NativeArray<float>(verticesEnVG.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_vectexNormals1 = new NativeArray<float3>(verticesEnVG.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_vectexNormals2 = new NativeArray<float3>(verticesEnVG.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_vectexNormals3 = new NativeArray<float3>(verticesEnVG.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			for (int num7 = 0; num7 < m_localIndexToMeshIndex.Length; num7++)
			{
				int index = m_localIndexToMeshIndex[num7];
				m_capacidadDeOverrideNormalsOffsetsDeLocales[num7] = m_IWorkingMesh.colores[index].r;
			}
			for (int num8 = 0; num8 < m_usandoFaces.Length; num8++)
			{
				Face value2 = m_usandoFaces[num8];
				value2.v1.indicesIn_Mesh_VG_Fantasma.y = (m_meshIndexToLocalIndexVG.ContainsKey(value2.v1.indicesIn_Mesh_VG_Fantasma.x) ? m_meshIndexToLocalIndexVG[value2.v1.indicesIn_Mesh_VG_Fantasma.x] : (-1));
				value2.v2.indicesIn_Mesh_VG_Fantasma.y = (m_meshIndexToLocalIndexVG.ContainsKey(value2.v2.indicesIn_Mesh_VG_Fantasma.x) ? m_meshIndexToLocalIndexVG[value2.v2.indicesIn_Mesh_VG_Fantasma.x] : (-1));
				value2.v3.indicesIn_Mesh_VG_Fantasma.y = (m_meshIndexToLocalIndexVG.ContainsKey(value2.v3.indicesIn_Mesh_VG_Fantasma.x) ? m_meshIndexToLocalIndexVG[value2.v3.indicesIn_Mesh_VG_Fantasma.x] : (-1));
				value2.v1.indicesIn_Mesh_VG_Fantasma.z = (dictionary.ContainsKey(value2.v1.indicesIn_Mesh_VG_Fantasma.x) ? dictionary[value2.v1.indicesIn_Mesh_VG_Fantasma.x] : (-1));
				value2.v2.indicesIn_Mesh_VG_Fantasma.z = (dictionary.ContainsKey(value2.v2.indicesIn_Mesh_VG_Fantasma.x) ? dictionary[value2.v2.indicesIn_Mesh_VG_Fantasma.x] : (-1));
				value2.v3.indicesIn_Mesh_VG_Fantasma.z = (dictionary.ContainsKey(value2.v3.indicesIn_Mesh_VG_Fantasma.x) ? dictionary[value2.v3.indicesIn_Mesh_VG_Fantasma.x] : (-1));
				m_usandoFaces[num8] = value2;
			}
			Dictionary<Vector3, HashSet<int>> dictionary2 = new Dictionary<Vector3, HashSet<int>>();
			for (int num9 = 0; num9 < m_usandoFaces.Length; num9++)
			{
				Face face = m_usandoFaces[num9];
				for (int num10 = 0; num10 < 3; num10++)
				{
					Vector3 key2;
					int y;
					switch (num10)
					{
					case 0:
						key2 = face.v1.Position(ref m_vertexGroup_Vertices, ref m_fantasmas_Vertices);
						y = face.v1.indicesIn_Mesh_VG_Fantasma.y;
						break;
					case 1:
						key2 = face.v2.Position(ref m_vertexGroup_Vertices, ref m_fantasmas_Vertices);
						y = face.v2.indicesIn_Mesh_VG_Fantasma.y;
						break;
					case 2:
						key2 = face.v3.Position(ref m_vertexGroup_Vertices, ref m_fantasmas_Vertices);
						y = face.v3.indicesIn_Mesh_VG_Fantasma.y;
						break;
					default:
						throw new ArgumentOutOfRangeException(num10.ToString());
					}
					if (y >= 0)
					{
						if (!dictionary2.TryGetValue(key2, out var value3))
						{
							value3 = new HashSet<int>();
							dictionary2.Add(key2, value3);
						}
						value3.Add(y);
					}
				}
			}
			List<int[]> list3 = new List<int[]>();
			int num11 = 0;
			foreach (KeyValuePair<Vector3, HashSet<int>> item7 in dictionary2)
			{
				if (item7.Value.Count > 1)
				{
					num11 += item7.Value.Count;
					list3.Add(item7.Value.ToArray());
				}
			}
			int[] array = new int[list3.Count];
			int[] array2 = new int[num11];
			int num12 = 0;
			for (int num13 = 0; num13 < list3.Count; num13++)
			{
				int[] array3 = list3[num13];
				array[num13] = array3.Length;
				for (int num14 = 0; num14 < array3.Length; num14++)
				{
					array2[num12] = array3[num14];
					num12++;
				}
			}
			m_sharingVertexCount = new NativeArray<int>(array, Allocator.Persistent);
			m_sharingVertexIndexes = new NativeArray<int>(array2, Allocator.Persistent);
			m_faceNormalResultado = new NativeArray<float3>(m_usandoFaces.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			yield return null;
			InitOffSets();
			m_initiated = true;
		}

		private void InitOffSets()
		{
			m_toUpdateNormalsOffsetsHandle = RecalculeNormalsJobed(null, default(JobHandle));
			m_toUpdateNormalsOffsetsHandle = m_IWorkingMesh.OverrideNormalesOffsets(ref m_localIndexToMeshIndex, ref m_vectexNormalsResult, m_toUpdateNormalsOffsetsHandle.Value);
		}

		public JobHandle InyectVertexWithLayout(ref NativeArray<float3> verticesConMismaLayout, JobHandle inputDeps)
		{
			if (!m_initiated)
			{
				Debug.LogException(new InvalidOperationException(), this);
				return inputDeps;
			}
			m_toUpdateNormalsOffsetsHandle?.Complete();
			m_toUpdateNormalsHandle?.Complete();
			m_inyectWithLayoutHandle?.Complete();
			m_toUpdateNormalsOffsetsHandle = null;
			m_toUpdateNormalsHandle = null;
			m_inyectWithLayoutHandle = null;
			m_inyectWithLayoutHandle = new JobNativeArrayCopyTo<float3>
			{
				source = verticesConMismaLayout,
				target = m_vertexGroup_Vertices
			}.Schedule(inputDeps);
			return m_inyectWithLayoutHandle.Value;
		}

		public JobHandle RecalculeAndInyect(JobHandle inputDeps)
		{
			if (!m_initiated)
			{
				Debug.LogException(new InvalidOperationException(), this);
				return inputDeps;
			}
			m_toUpdateNormalsOffsetsHandle?.Complete();
			m_toUpdateNormalsHandle?.Complete();
			m_toUpdateNormalsOffsetsHandle = null;
			m_toUpdateNormalsHandle = null;
			m_toUpdateNormalsHandle = RecalculeNormalsJobed(offsetWeights, inputDeps);
			m_toUpdateNormalsHandle = m_IWorkingMesh.InyectNormales(ref m_localIndexToMeshIndex, ref m_vectexNormalsResult, ref m_offsetWeights, m_toUpdateNormalsHandle.Value);
			return m_toUpdateNormalsHandle.Value;
		}

		private JobHandle RecalculeNormalsJobed(float? offsetWeightsToUse, JobHandle dependsOn)
		{
			JobHandle job = IJobParallelForExtensions.Schedule(new JobResetVertexNormals
			{
				vertexNormals = m_vectexNormals1
			}, m_vectexNormals1.Length, m_vectexNormals1.Length.BatchCountSUPERLIGHT());
			JobHandle job2 = IJobParallelForExtensions.Schedule(new JobResetVertexNormals
			{
				vertexNormals = m_vectexNormals2
			}, m_vectexNormals2.Length, m_vectexNormals2.Length.BatchCountSUPERLIGHT());
			JobHandle job3 = IJobParallelForExtensions.Schedule(new JobResetVertexNormals
			{
				vertexNormals = m_vectexNormals3
			}, m_vectexNormals3.Length, m_vectexNormals3.Length.BatchCountSUPERLIGHT());
			JobHandle job4 = JobHandle.CombineDependencies(job, job2, job3);
			JobHandle dependsOn2 = JobHandle.CombineDependencies(IJobParallelForExtensions.Schedule(new JobRecalculateFaceNormals
			{
				faces = m_usandoFaces,
				vgVertices = m_vertexGroup_Vertices,
				famVertices = m_fantasmas_Vertices,
				faceNormalResultado = m_faceNormalResultado
			}, m_usandoFaces.Length, m_usandoFaces.Length.BatchCountASYNC(), dependsOn), job4);
			JobHandle job5 = new JobJoinNormalsOfVertexVar2_Vertex1
			{
				faces = m_usandoFaces,
				faceNormals = m_faceNormalResultado,
				vectexNormals1 = m_vectexNormals1
			}.Schedule(dependsOn2);
			JobHandle job6 = new JobJoinNormalsOfVertexVar2_Vertex2
			{
				faces = m_usandoFaces,
				faceNormals = m_faceNormalResultado,
				vectexNormals2 = m_vectexNormals2
			}.Schedule(dependsOn2);
			JobHandle job7 = new JobJoinNormalsOfVertexVar2_Vertex3
			{
				faces = m_usandoFaces,
				faceNormals = m_faceNormalResultado,
				vectexNormals3 = m_vectexNormals3
			}.Schedule(dependsOn2);
			JobHandle dependsOn3 = JobHandle.CombineDependencies(job5, job6, job7);
			JobHandle dependsOn4 = IJobParallelForExtensions.Schedule(new JobJoinNormalsOfFaceVertex123
			{
				vectexNormals = m_vectexNormalsResult,
				vectexNormals1 = m_vectexNormals1,
				vectexNormals2 = m_vectexNormals2,
				vectexNormals3 = m_vectexNormals3
			}, m_vectexNormalsResult.Length, m_vectexNormalsResult.Length.BatchCountSUPERLIGHT(), dependsOn3);
			JobHandle jobHandle2;
			JobHandle jobHandle = (jobHandle2 = IJobParallelForExtensions.Schedule(new JobNormalizeNormalsOfVertex
			{
				vertexNormals = m_vectexNormalsResult
			}, m_vectexNormalsResult.Length, m_vectexNormalsResult.Length.BatchCountLIGHT(), dependsOn4));
			if (fixSharingNormals)
			{
				jobHandle2 = new JobFixSharingVertexNormals
				{
					sharingVertexCount = m_sharingVertexCount,
					sharingVertexIndexes = m_sharingVertexIndexes,
					vertexNormals = m_vectexNormalsResult
				}.Schedule(jobHandle2);
			}
			if (multiplicarNormalesPorMainVertexGroupWeights)
			{
				jobHandle2 = IJobParallelForExtensions.Schedule(new JobMultNormalsByBoneWeights
				{
					mainBoneWeights = m_mainBoneWeights,
					vertexNormals = m_vectexNormalsResult
				}, m_vectexNormalsResult.Length, m_vectexNormalsResult.Length.BatchCountLIGHT(), jobHandle2);
			}
			JobHandle jobHandle3 = jobHandle;
			if (offsetWeightsToUse.HasValue)
			{
				jobHandle3 = IJobParallelForExtensions.Schedule(new JobCalculeOffsetWeight
				{
					capacidadDeOverrideNormalsOffsetsDeLocales = m_capacidadDeOverrideNormalsOffsetsDeLocales,
					globalOffSetWeight = offsetWeightsToUse.Value,
					offsetWeights = m_offsetWeights
				}, m_offsetWeights.Length, m_offsetWeights.Length.BatchCountLIGHT(), jobHandle3);
			}
			return JobHandle.CombineDependencies(jobHandle2, jobHandle3);
		}
	}
}
