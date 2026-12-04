using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts.Testing
{
	[Obsolete("", true)]
	public class BakeMeshAndReplaceIt : MonoBehaviour
	{
		private class VertexWeightPar
		{
			public int index;

			public Vector3 position;

			public Vector3 normal;

			public float weight;

			public VertexWeightPar(int i, Vector3 p, Vector3 n, float w)
			{
				index = i;
				position = p;
				normal = n;
				weight = w;
			}
		}

		private class BoneWeights
		{
			public Transform transform;

			public List<VertexWeightPar> vertexWeightPares;

			public Matrix4x4 localToWorldMatrix;

			public BoneWeights()
			{
				vertexWeightPares = new List<VertexWeightPar>();
			}

			public void LoadLocalToWorldMatrix()
			{
				localToWorldMatrix = transform.localToWorldMatrix;
			}
		}

		private class VertexWeightParV3
		{
			public int index;

			public Vector3 position;

			public Vector3 normal;

			public Vector3 localPosition;

			public Vector3 localNormal;

			public float weight;

			public VertexWeightParV3(int i, Vector3 vertex, Vector3 normal, float w, Matrix4x4 bindpose)
			{
				localPosition = bindpose.MultiplyPoint3x4(vertex);
				localNormal = bindpose.MultiplyVector(normal);
				index = i;
				position = vertex;
				this.normal = normal;
				weight = w;
			}
		}

		private class BoneVertices
		{
			[Obsolete]
			public class NormalRecicler
			{
				private Vector3 lastBoneLossyScale;

				private Vector3 lastWorldNormal;

				public Vector3 GetWorldNormal(Vector3 localNormal, Transform bone)
				{
					Vector3 lossyScale = bone.lossyScale;
					if (!AlmostEqual(lossyScale, lastBoneLossyScale))
					{
						lastBoneLossyScale = lossyScale;
						lastWorldNormal = bone.TransformVector(localNormal);
						return lastWorldNormal;
					}
					return lastWorldNormal;
				}

				private static float abs(float v)
				{
					if (v < 0f)
					{
						return v * -1f;
					}
					return v;
				}

				private static bool AlmostEqual(Vector3 v1, Vector3 v2, float precision = 0.003f)
				{
					if (abs(v1.x - v2.x) > precision)
					{
						return false;
					}
					if (abs(v1.y - v2.y) > precision)
					{
						return false;
					}
					if (abs(v1.z - v2.z) > precision)
					{
						return false;
					}
					return true;
				}
			}

			public readonly Transform transform;

			public List<VertexWeightParV3> vertexWeightPares;

			[Obsolete]
			private Dictionary<int, NormalRecicler> m_recicladores;

			public BoneVertices(Transform bone)
			{
				vertexWeightPares = new List<VertexWeightParV3>();
				transform = bone;
			}

			public void AddPar(VertexWeightParV3 par)
			{
				vertexWeightPares.Add(par);
			}

			[Obsolete]
			public List<VertexWeightParV3> GetVertexWeightPares()
			{
				return vertexWeightPares;
			}

			[Obsolete]
			public void LoadLocalToWorldMatrix()
			{
			}

			[Obsolete]
			public Vector3 GetSkinnedNormal(Vector3 localNormal, int normalIndex)
			{
				return m_recicladores[normalIndex].GetWorldNormal(localNormal, transform);
			}
		}

		public SkinnedMeshRenderer skinned;

		public bool ClickToBake;

		public bool ClickToInstantiate;

		public bool ClickToRecalculeNormals;

		public bool ClickToNormalizeNormals;

		[HideInInspector]
		public bool ConstantBaking;

		[HideInInspector]
		public bool ConstantNormalizeNormals;

		public bool ClickToNormalizeNormalsV2;

		public bool ConstantNormalizeNormalsV2;

		public bool ClickToCompareMethods;

		public bool ClickToNormalizeNormalsV3;

		private Mesh baked;

		private Mesh Instantited;

		private Mesh original;

		public bool debug;

		private List<Vector3> bakedNormals;

		private List<Vector3> m_vertices;

		private List<Vector3> m_normals;

		private List<Matrix4x4> m_bindposes;

		private List<BoneWeight> m_boneWeights;

		private HashSet<int> m_NormalIndexSetted;

		private BoneWeights[] nodeWeights;

		private ReadOnlyCollection<Vector3> m_originalNormals;

		private List<Vector3> m_ModNormals;

		private Matrix4x4[] vertexMatrixes;

		private List<Vector3> m_calculedNormalsV3;

		private ReadOnlyCollection<Vector3> m_OriginalNormalsV3;

		private BoneVertices[] m_BoneVertices;

		private List<Vector3> m_ModNormalsV3;

		private void Awake()
		{
			original = skinned.sharedMesh;
			InitManualCalculeOfNormals(skinned);
			InitManualCalculeOfNormalsV2(skinned);
			InitManualCalculeOfNormalsV3(skinned);
		}

		private void Start()
		{
			InstanciateBake();
			Instanciate();
		}

		private void InstanciateBake()
		{
			baked = UnityEngine.Object.Instantiate(skinned.sharedMesh);
			baked.name = skinned.sharedMesh.name + "_Baked";
			baked.MarkDynamic();
		}

		private void Instanciate()
		{
			skinned.sharedMesh = original;
			if (Instantited != null)
			{
				UnityEngine.Object.DestroyImmediate(Instantited);
			}
			Instantited = UnityEngine.Object.Instantiate(skinned.sharedMesh);
			Instantited.name = skinned.sharedMesh.name + "_Instantited";
			Instantited.MarkDynamic();
			skinned.sharedMesh = Instantited;
		}

		private void RecalculeNormals()
		{
			Instantited.RecalculateNormals();
		}

		private void Bake()
		{
			skinned.BakeMesh(baked);
			bool flag = false;
			Vector3[] normals = baked.normals;
			for (int i = 0; i < normals.Length; i++)
			{
				Vector3 vector = normals[i];
				if (Mathf.Abs(vector.sqrMagnitude - 1f) > 0.001f)
				{
					vector = vector.normalized;
					normals[i] = vector;
					flag = true;
				}
			}
			if (flag)
			{
				baked.normals = normals;
				baked.UploadMeshData(markNoLongerReadable: false);
			}
			skinned.sharedMesh = baked;
			skinned.sharedMesh.RecalculateBounds();
		}

		private void COmpareMethos()
		{
			skinned.sharedMesh = original;
			InitManualCalculeOfNormalsV2(skinned);
			skinned.BakeMesh(baked);
			skinned.sharedMesh = Instantited;
			UpdateNormalsCalculingV2();
			Vector3[] normals = baked.normals;
			List<Vector3> normals2 = m_normals;
			for (int i = 0; i < normals.Length; i++)
			{
				Vector3 vector = normals[i];
				Vector3 vector2 = normals2[i];
				if (Mathf.Abs(vector.sqrMagnitude - vector2.sqrMagnitude) > 0.01f)
				{
					string[] obj = new string[6]
					{
						"MEthod V2 vertice ",
						i.ToString(),
						" dif calc: ",
						null,
						null,
						null
					};
					Vector3 vector3 = vector2;
					obj[3] = vector3.ToString();
					obj[4] = " back: ";
					vector3 = vector;
					obj[5] = vector3.ToString();
					MonoBehaviour.print(string.Concat(obj));
				}
			}
			UpdateNormalsCalculingV3();
			List<Vector3> calculedNormalsV = m_calculedNormalsV3;
			for (int j = 0; j < normals.Length; j++)
			{
				Vector3 vector4 = normals[j];
				Vector3 vector5 = calculedNormalsV[j];
				if (Mathf.Abs(vector4.sqrMagnitude - vector5.sqrMagnitude) > 0.01f)
				{
					string[] obj2 = new string[6]
					{
						"MEthod V3 vertice ",
						j.ToString(),
						" dif calc: ",
						null,
						null,
						null
					};
					Vector3 vector3 = vector5;
					obj2[3] = vector3.ToString();
					obj2[4] = " back: ";
					vector3 = vector4;
					obj2[5] = vector3.ToString();
					MonoBehaviour.print(string.Concat(obj2));
				}
			}
		}

		private void ConstantNormalizeNormalsFunc()
		{
			skinned.sharedMesh = original;
			skinned.BakeMesh(baked);
			skinned.sharedMesh = Instantited;
			Mesh sharedMesh = skinned.sharedMesh;
			bool flag = false;
			Vector3[] array = m_originalNormals.ToArray();
			Vector3[] normals = baked.normals;
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 vector = array[i];
				Vector3 vector2 = normals[i];
				vector /= vector2.magnitude;
				array[i] = vector;
				flag = true;
			}
			if (flag)
			{
				sharedMesh.normals = array;
				sharedMesh.UploadMeshData(markNoLongerReadable: false);
			}
		}

		private void ConstantNormalizeNormalsFuncV2()
		{
			UpdateNormalsCalculingV2();
			Mesh sharedMesh = skinned.sharedMesh;
			bool flag = false;
			ReadOnlyCollection<Vector3> originalNormals = m_originalNormals;
			List<Vector3> normals = m_normals;
			int num = 0;
			for (int i = 0; i < originalNormals.Count; i++)
			{
				Vector3 value = originalNormals[i];
				Vector3 vector = normals[i];
				_ = vector.sqrMagnitude;
				value /= vector.magnitude;
				m_ModNormals[i] = value;
				flag = true;
				num++;
			}
			if (flag)
			{
				sharedMesh.SetNormals(m_ModNormals);
				sharedMesh.UploadMeshData(markNoLongerReadable: false);
				MonoBehaviour.print(num);
			}
		}

		private void ConstantNormalizeNormalsFuncV3()
		{
			UpdateNormalsCalculingV3();
			Mesh sharedMesh = skinned.sharedMesh;
			bool flag = false;
			ReadOnlyCollection<Vector3> originalNormalsV = m_OriginalNormalsV3;
			List<Vector3> calculedNormalsV = m_calculedNormalsV3;
			int num = 0;
			for (int i = 0; i < originalNormalsV.Count; i++)
			{
				Vector3 value = originalNormalsV[i];
				Vector3 vector = calculedNormalsV[i];
				_ = vector.sqrMagnitude;
				value /= vector.magnitude;
				m_ModNormalsV3[i] = value;
				flag = true;
				num++;
			}
			if (flag)
			{
				sharedMesh.SetNormals(m_ModNormalsV3);
			}
		}

		private void Update()
		{
			if (ClickToBake)
			{
				ClickToBake = false;
				Bake();
			}
			if (ClickToInstantiate)
			{
				ClickToInstantiate = false;
				Instanciate();
			}
			if (ClickToRecalculeNormals)
			{
				ClickToRecalculeNormals = false;
				RecalculeNormals();
			}
			if (ClickToNormalizeNormals)
			{
				ClickToNormalizeNormals = false;
				ConstantNormalizeNormalsFunc();
			}
			if (ConstantBaking)
			{
				skinned.BakeMesh(baked);
			}
			if (ConstantNormalizeNormals)
			{
				ConstantNormalizeNormalsFunc();
			}
			if (ClickToNormalizeNormalsV2)
			{
				ClickToNormalizeNormalsV2 = false;
				ConstantNormalizeNormalsFuncV2();
			}
			if (ConstantNormalizeNormalsV2)
			{
				ConstantNormalizeNormalsFuncV2();
			}
			if (ClickToCompareMethods)
			{
				ClickToCompareMethods = false;
				COmpareMethos();
			}
			if (ClickToNormalizeNormalsV3)
			{
				ClickToNormalizeNormalsV3 = false;
				ConstantNormalizeNormalsFuncV3();
			}
		}

		private void InitManualCalculeOfNormals(SkinnedMeshRenderer skined)
		{
			Mesh sharedMesh = skined.sharedMesh;
			m_vertices = new List<Vector3>(sharedMesh.vertices);
			m_normals = new List<Vector3>(sharedMesh.normals);
			m_bindposes = new List<Matrix4x4>(sharedMesh.bindposes);
			m_boneWeights = new List<BoneWeight>(sharedMesh.boneWeights);
			m_NormalIndexSetted = new HashSet<int>();
			Transform[] bones = skined.bones;
			nodeWeights = new BoneWeights[bones.Length];
			for (int i = 0; i < bones.Length; i++)
			{
				nodeWeights[i] = new BoneWeights();
				nodeWeights[i].transform = bones[i];
			}
			for (int j = 0; j < m_vertices.Count; j++)
			{
				BoneWeight boneWeight = m_boneWeights[j];
				if (boneWeight.weight0 != 0f)
				{
					AddWeight(boneWeight.boneIndex0, boneWeight.weight0, j);
				}
				if (boneWeight.weight1 != 0f)
				{
					AddWeight(boneWeight.boneIndex1, boneWeight.weight1, j);
				}
				if (boneWeight.weight2 != 0f)
				{
					AddWeight(boneWeight.boneIndex2, boneWeight.weight2, j);
				}
				if (boneWeight.weight3 != 0f)
				{
					AddWeight(boneWeight.boneIndex3, boneWeight.weight3, j);
				}
			}
		}

		private void AddWeight(int boneindex, float weight, int vertindex)
		{
			Vector3 p = m_bindposes[boneindex].MultiplyPoint3x4(m_vertices[vertindex]);
			Vector3 n = m_bindposes[boneindex].MultiplyPoint3x4(m_normals[vertindex]);
			nodeWeights[boneindex].vertexWeightPares.Add(new VertexWeightPar(vertindex, p, n, weight));
		}

		private void UpdateNormalsCalculing()
		{
			for (int i = 0; i < m_normals.Count; i++)
			{
				m_normals[i] = Vector3.zero;
			}
			BoneWeights[] array = nodeWeights;
			foreach (BoneWeights obj in array)
			{
				Matrix4x4 localToWorldMatrix = obj.transform.localToWorldMatrix;
				List<VertexWeightPar> vertexWeightPares = obj.vertexWeightPares;
				for (int k = 0; k < vertexWeightPares.Count; k++)
				{
					VertexWeightPar vertexWeightPar = vertexWeightPares[k];
					float weight = vertexWeightPar.weight;
					int index = vertexWeightPar.index;
					Vector3 vector = localToWorldMatrix.MultiplyVector(vertexWeightPar.normal);
					Vector3 vector2;
					if (m_NormalIndexSetted.Contains(k))
					{
						vector2 = m_normals[index];
					}
					else
					{
						vector2 = Vector3.zero;
						m_NormalIndexSetted.Add(k);
					}
					m_normals[index] = vector2 + vector * weight;
				}
			}
			for (int l = 0; l < m_normals.Count; l++)
			{
				m_normals[l] = skinned.transform.InverseTransformDirection(m_normals[l]);
			}
			m_NormalIndexSetted.Clear();
		}

		private void InitManualCalculeOfNormalsV2(SkinnedMeshRenderer skined)
		{
			Mesh sharedMesh = skined.sharedMesh;
			Matrix4x4[] array = new Matrix4x4[skined.bones.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = skined.bones[i].localToWorldMatrix * sharedMesh.bindposes[i];
			}
			m_ModNormals = new List<Vector3>(sharedMesh.normals);
			m_originalNormals = new List<Vector3>(m_ModNormals).AsReadOnly();
			BoneWeight[] boneWeights = sharedMesh.boneWeights;
			vertexMatrixes = new Matrix4x4[sharedMesh.vertexCount];
			for (int j = 0; j < sharedMesh.vertexCount; j++)
			{
				BoneWeight boneWeight = boneWeights[j];
				Matrix4x4 matrix4x = array[boneWeight.boneIndex0];
				Matrix4x4 matrix4x2 = array[boneWeight.boneIndex1];
				Matrix4x4 matrix4x3 = array[boneWeight.boneIndex2];
				Matrix4x4 matrix4x4 = array[boneWeight.boneIndex3];
				Matrix4x4 matrix4x5 = default(Matrix4x4);
				for (int k = 0; k < 16; k++)
				{
					matrix4x5[k] = matrix4x[k] * boneWeight.weight0 + matrix4x2[k] * boneWeight.weight1 + matrix4x3[k] * boneWeight.weight2 + matrix4x4[k] * boneWeight.weight3;
				}
				vertexMatrixes[j] = matrix4x5;
			}
		}

		private void UpdateNormalsCalculingV2()
		{
			Mesh sharedMesh = skinned.sharedMesh;
			Vector3 lossyScale = skinned.rootBone.lossyScale;
			float num = (lossyScale.x + lossyScale.y + lossyScale.z) / 3f;
			for (int i = 0; i < sharedMesh.vertexCount; i++)
			{
				Matrix4x4 matrix4x = vertexMatrixes[i];
				m_normals[i] = matrix4x.MultiplyVector(m_originalNormals[i]) * num;
			}
		}

		private void InitManualCalculeOfNormalsV3(SkinnedMeshRenderer skined)
		{
			Mesh sharedMesh = skined.sharedMesh;
			m_calculedNormalsV3 = new List<Vector3>(sharedMesh.normals);
			m_OriginalNormalsV3 = new List<Vector3>(m_calculedNormalsV3).AsReadOnly();
			m_ModNormalsV3 = new List<Vector3>(m_calculedNormalsV3);
			Vector3[] vertices = sharedMesh.vertices;
			Transform[] bones = skined.bones;
			m_BoneVertices = new BoneVertices[bones.Length];
			BoneWeight[] boneWeights = sharedMesh.boneWeights;
			Matrix4x4[] bindposes = sharedMesh.bindposes;
			for (int i = 0; i < bones.Length; i++)
			{
				m_BoneVertices[i] = new BoneVertices(bones[i]);
			}
			for (int j = 0; j < m_OriginalNormalsV3.Count; j++)
			{
				BoneWeight boneWeight = boneWeights[j];
				Vector3 normal = m_OriginalNormalsV3[j];
				Vector3 vertex = vertices[j];
				if (boneWeight.weight0 != 0f)
				{
					int boneIndex = boneWeight.boneIndex0;
					m_BoneVertices[boneIndex].AddPar(new VertexWeightParV3(bindpose: bindposes[boneIndex], i: j, vertex: vertex, normal: normal, w: boneWeight.weight0));
				}
				if (boneWeight.weight1 != 0f)
				{
					int boneIndex2 = boneWeight.boneIndex1;
					m_BoneVertices[boneIndex2].AddPar(new VertexWeightParV3(bindpose: bindposes[boneIndex2], i: j, vertex: vertex, normal: normal, w: boneWeight.weight1));
				}
				if (boneWeight.weight2 != 0f)
				{
					int boneIndex3 = boneWeight.boneIndex2;
					m_BoneVertices[boneIndex3].AddPar(new VertexWeightParV3(bindpose: bindposes[boneIndex3], i: j, vertex: vertex, normal: normal, w: boneWeight.weight2));
				}
				if (boneWeight.weight3 != 0f)
				{
					int boneIndex4 = boneWeight.boneIndex3;
					m_BoneVertices[boneIndex4].AddPar(new VertexWeightParV3(bindpose: bindposes[boneIndex4], i: j, vertex: vertex, normal: normal, w: boneWeight.weight3));
				}
			}
		}

		private void UpdateNormalsCalculingV3()
		{
			for (int i = 0; i < m_calculedNormalsV3.Count; i++)
			{
				m_calculedNormalsV3[i] = Vector3.zero;
			}
			for (int j = 0; j < m_BoneVertices.Length; j++)
			{
				BoneVertices obj = m_BoneVertices[j];
				Matrix4x4 localToWorldMatrix = obj.transform.localToWorldMatrix;
				List<VertexWeightParV3> vertexWeightPares = obj.vertexWeightPares;
				for (int k = 0; k < vertexWeightPares.Count; k++)
				{
					VertexWeightParV3 vertexWeightParV = vertexWeightPares[k];
					float weight = vertexWeightParV.weight;
					int index = vertexWeightParV.index;
					Vector3 vector = localToWorldMatrix.MultiplyVector(vertexWeightParV.localNormal * weight);
					m_calculedNormalsV3[index] += vector;
				}
			}
			Transform rootBone = skinned.rootBone;
			for (int l = 0; l < m_calculedNormalsV3.Count; l++)
			{
				m_calculedNormalsV3[l] = rootBone.InverseTransformDirection(m_calculedNormalsV3[l]);
			}
		}
	}
}
