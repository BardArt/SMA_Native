using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Assets.Scripts.MeshCalcules
{
	public static class SkeletonEXT
	{
		public static void GetAllBones(this ISkeletonGeneral skeleton, GameObject ROOT, ref Transform[] allBones, ref NativeArray<float4x4> allBindPoses, ref Dictionary<string, int> nameToIndex, ref Dictionary<Transform, int> boneToIndex)
		{
			IgnoreSkeleton[] ignoring = skeleton.skeletonRoot.GetComponentsInChildren<IgnoreSkeleton>();
			Transform[] array = (from t in skeleton.skeletonRoot.GetComponentsInChildren<Transform>()
				where ignoring.FirstOrDefault((IgnoreSkeleton igno) => t.IsChildOf(igno.transform)) == null
				select t).ToArray();
			Dictionary<string, Transform> dictionary = new Dictionary<string, Transform>(array.Length);
			foreach (Transform transform in array)
			{
				try
				{
					if (transform.gameObject.TryGetComponent<SkeletonBoneRealName>(out var component))
					{
						dictionary.Add(component.realName, transform);
					}
					else
					{
						dictionary.Add(transform.name, transform);
					}
				}
				catch (ArgumentException ex)
				{
					Debug.LogError("Lo mas probable es q el bone con nombre: " + transform.name + ". Este repetido", transform);
					throw ex;
				}
				catch (Exception ex2)
				{
					throw ex2;
				}
			}
			SkinnedMeshRenderer[] componentsInChildren = ROOT.GetComponentsInChildren<SkinnedMeshRenderer>();
			Dictionary<Transform, float4x4> dictionary2 = new Dictionary<Transform, float4x4>();
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
			{
				Transform[] bones = skinnedMeshRenderer.bones;
				Matrix4x4[] bindposes = skinnedMeshRenderer.sharedMesh.bindposes;
				for (int num3 = 0; num3 < bones.Length; num3++)
				{
					Transform transform2 = bones[num3];
					if (!dictionary2.ContainsKey(transform2))
					{
						dictionary2.Add(transform2, bindposes[num3]);
						continue;
					}
					float4x4 matrix = dictionary2[transform2];
					float4x4 matrix2 = bindposes[num3];
					if (math.distancesq(matrix.Posicion(), matrix2.Posicion()) > 1E-06f)
					{
						Debug.LogError("binde pose de bone " + transform2.name + " es diferente en mesh " + skinnedMeshRenderer.name + " en skeleton " + skeleton.name, transform2);
					}
					if (Quaternion.Angle(matrix.Rotacion(), matrix2.Rotacion()) > 0.01f)
					{
						Debug.LogError("binde pose de bone " + transform2.name + " es diferente en mesh " + skinnedMeshRenderer.name + " en skeleton " + skeleton.name, transform2);
					}
				}
			}
			nameToIndex = new Dictionary<string, int>(dictionary2.Count);
			boneToIndex = new Dictionary<Transform, int>(dictionary2.Count);
			allBones = new Transform[dictionary2.Count];
			allBindPoses = new NativeArray<float4x4>(dictionary2.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			int num4 = 0;
			foreach (KeyValuePair<Transform, float4x4> item in dictionary2)
			{
				if (nameToIndex.ContainsKey(item.Key.name))
				{
					Debug.LogError("Bone con nombre " + item.Key.name + ", esta repetido en skeleton " + ((UnityEngine.Object)skeleton).name, (UnityEngine.Object)skeleton);
					continue;
				}
				Transform transform3;
				try
				{
					transform3 = dictionary[item.Key.name];
				}
				catch (Exception)
				{
					Debug.LogError("Lo mas probable es q bone con nombre: " + item.Key.name + " no exista en skeleton");
					throw;
				}
				nameToIndex.Add(item.Key.name, num4);
				boneToIndex.Add(transform3, num4);
				allBones[num4] = transform3;
				allBindPoses[num4] = item.Value;
				num4++;
			}
		}

		[Obsolete("", true)]
		public static Transform[] GetDeformBones(this IDeformSkeleton skeleton, Transform[] bones, GameObject prefab, NativeHashMap<int, int> rendererIndexToDeformIndex, ref int[] deformBoneIndexToBoneIndex)
		{
			HashSet<int> hashSet = new HashSet<int>();
			Mesh[] array = (from r in prefab.GetComponentsInChildren<SkinnedMeshRenderer>()
				select r.sharedMesh).ToArray();
			foreach (Mesh obj in array)
			{
				NativeArray<BoneWeight1> allBoneWeights = obj.GetAllBoneWeights();
				NativeArray<byte> bonesPerVertex = obj.GetBonesPerVertex();
				int num2 = 0;
				for (int num3 = 0; num3 < bonesPerVertex.Length; num3++)
				{
					byte b = bonesPerVertex[num3];
					for (int num4 = 0; num4 < b; num4++)
					{
						BoneWeight1 boneWeight = allBoneWeights[num2];
						if (boneWeight.weight > 0f)
						{
							hashSet.Add(boneWeight.boneIndex);
						}
						num2++;
					}
				}
			}
			if (deformBoneIndexToBoneIndex == null || deformBoneIndexToBoneIndex.Length != hashSet.Count)
			{
				deformBoneIndexToBoneIndex = new int[hashSet.Count];
			}
			Transform[] array2 = new Transform[hashSet.Count];
			int num5 = 0;
			for (int num6 = 0; num6 < bones.Length; num6++)
			{
				if (hashSet.Contains(num6))
				{
					array2[num5] = bones[num6];
					deformBoneIndexToBoneIndex[num5] = num6;
					rendererIndexToDeformIndex.Add(num6, num5);
					num5++;
				}
			}
			return array2.ToArray();
		}
	}
}
