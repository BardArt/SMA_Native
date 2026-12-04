using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Base.Bones.Gizmos.Runtime;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets.CustomPoses
{
	public class CustomPoseTransformData : IDisposable
	{
		[Serializable]
		public struct PoseMatch
		{
			public int index;

			public float distance;

			public PoseMatch(int index, float distance)
			{
				this.index = index;
				this.distance = distance;
			}
		}

		public interface ISignaturedPoseHolder
		{
			PoseSignature signature { get; }
		}

		[Serializable]
		public struct PoseSignature
		{
			public Vector3 hipsPositionDelta;

			public Vector3 leftElbowDelta;

			public Vector3 leftHandDelta;

			public Vector3 rightElbowDelta;

			public Vector3 rightHandDelta;

			public Vector3 leftKneeDelta;

			public Vector3 leftFootDelta;

			public Vector3 rightKneeDelta;

			public Vector3 rightFootDelta;

			public Quaternion hipsRotationDelta;

			public Quaternion chestRotationDelta;

			public Quaternion headRotationDelta;

			private static List<PoseMatch> candidates_TEMP = new List<PoseMatch>();

			private static Comparison<PoseMatch> sortHandler = (PoseMatch a, PoseMatch b) => a.distance.CompareTo(b.distance);

			public static PoseMatch FindPoseWithProbability(PoseSignature target, IReadOnlyList<ISignaturedPoseHolder> poses, ICollection<int> poseHistory, float firstProbability, float probabilityIncrease)
			{
				try
				{
					for (int i = 0; i < poses.Count; i++)
					{
						if (poseHistory == null || !poseHistory.Contains(i))
						{
							float distance = ComparePoseSignatures(target, poses[i].signature);
							candidates_TEMP.Add(new PoseMatch(i, distance));
						}
					}
					if (candidates_TEMP.Count == 0)
					{
						return new PoseMatch(-1, float.MaxValue);
					}
					candidates_TEMP.Sort(sortHandler);
					float value = firstProbability;
					for (int j = 0; j < candidates_TEMP.Count; j++)
					{
						value = Mathf.Clamp01(value);
						if (UnityEngine.Random.value <= value)
						{
							return candidates_TEMP[j];
						}
						value += probabilityIncrease;
					}
					return candidates_TEMP[0];
				}
				finally
				{
					candidates_TEMP.Clear();
				}
			}

			public static float ComparePoseSignatures(PoseSignature a, PoseSignature b)
			{
				return 0f + (a.hipsPositionDelta - b.hipsPositionDelta).magnitude * 100f * 3f + (a.leftElbowDelta - b.leftElbowDelta).magnitude * 100f * 1.5f + (a.rightElbowDelta - b.rightElbowDelta).magnitude * 100f * 1.5f + (a.leftHandDelta - b.leftHandDelta).magnitude * 100f * 1.25f + (a.rightHandDelta - b.rightHandDelta).magnitude * 100f * 1.25f + (a.leftKneeDelta - b.leftKneeDelta).magnitude * 100f * 1.5f + (a.rightKneeDelta - b.rightKneeDelta).magnitude * 100f * 1.5f + (a.leftFootDelta - b.leftFootDelta).magnitude * 100f * 1.25f + (a.rightFootDelta - b.rightFootDelta).magnitude * 100f * 1.25f + Quaternion.Angle(a.hipsRotationDelta, b.hipsRotationDelta) * 3f + Quaternion.Angle(a.chestRotationDelta, b.chestRotationDelta) + Quaternion.Angle(a.headRotationDelta, b.headRotationDelta) * 0.1f;
			}
		}

		public List<string> nombres = new List<string>();

		public List<Vector3> posiciones = new List<Vector3>();

		public List<Quaternion> rotaciones = new List<Quaternion>();

		public event Action<Transform, GizmosDeSkeleton> onPoseSetToBone;

		public event Action<GizmosDeSkeleton> onPoseSetToSkeleton;

		public static CustomPoseTransformData BlendPoses(CustomPoseTransformData a, CustomPoseTransformData b, float blendAmountToB)
		{
			if (a.nombres.Count != b.nombres.Count)
			{
				throw new InvalidOperationException("Las poses tienen diferente cantidad de bones.");
			}
			int num = -1;
			int num2 = -1;
			for (int i = 0; i < a.nombres.Count; i++)
			{
				if (a.nombres[i] == "CC_Base_Hand.L")
				{
					num = i;
				}
				else if (a.nombres[i] == "CC_Base_Hand.R")
				{
					num2 = i;
				}
			}
			if (num == -1)
			{
				throw new InvalidOperationException("No se encontró CC_Base_Hand.L en la pose A.");
			}
			if (num2 == -1)
			{
				throw new InvalidOperationException("No se encontró CC_Base_Hand.R en la pose A.");
			}
			int num3 = -1;
			int num4 = -1;
			for (int j = 0; j < b.nombres.Count; j++)
			{
				if (b.nombres[j] == "CC_Base_Hand.L")
				{
					num3 = j;
				}
				else if (b.nombres[j] == "CC_Base_Hand.R")
				{
					num4 = j;
				}
			}
			if (num3 == -1)
			{
				throw new InvalidOperationException("No se encontró CC_Base_Hand.L en la pose B.");
			}
			if (num4 == -1)
			{
				throw new InvalidOperationException("No se encontró CC_Base_Hand.R en la pose B.");
			}
			Vector3 vector = Vector3.Lerp(a.posiciones[num], b.posiciones[num3], blendAmountToB);
			Quaternion quaternion = Quaternion.Slerp(a.rotaciones[num], b.rotaciones[num3], blendAmountToB);
			Vector3 vector2 = Vector3.Lerp(a.posiciones[num2], b.posiciones[num4], blendAmountToB);
			Quaternion quaternion2 = Quaternion.Slerp(a.rotaciones[num2], b.rotaciones[num4], blendAmountToB);
			CustomPoseTransformData customPoseTransformData = new CustomPoseTransformData();
			customPoseTransformData.nombres.AddRange(a.nombres);
			for (int k = 0; k < a.nombres.Count; k++)
			{
				string text = a.nombres[k];
				if (text.IndexOf("finger", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					bool num5 = text.IndexOf(".L", StringComparison.OrdinalIgnoreCase) >= 0;
					bool flag = text.IndexOf(".R", StringComparison.OrdinalIgnoreCase) >= 0;
					if (!num5 && !flag)
					{
						throw new InvalidOperationException("El bone parece ser un dedo pero no se pudo determinar si es izquierdo o derecho: " + text);
					}
					Vector3 vector3;
					Quaternion quaternion3;
					int index;
					if (num5)
					{
						vector3 = vector;
						quaternion3 = quaternion;
						index = num;
					}
					else
					{
						vector3 = vector2;
						quaternion3 = quaternion2;
						index = num2;
					}
					Vector3 vector4 = Quaternion.Inverse(a.rotaciones[index]) * (a.posiciones[k] - a.posiciones[index]);
					Quaternion quaternion4 = Quaternion.Inverse(a.rotaciones[index]) * a.rotaciones[k];
					Vector3 item = vector3 + quaternion3 * vector4;
					Quaternion item2 = quaternion3 * quaternion4;
					customPoseTransformData.posiciones.Add(item);
					customPoseTransformData.rotaciones.Add(item2);
				}
				else
				{
					customPoseTransformData.posiciones.Add(Vector3.Lerp(a.posiciones[k], b.posiciones[k], blendAmountToB));
					customPoseTransformData.rotaciones.Add(Quaternion.Slerp(a.rotaciones[k], b.rotaciones[k], blendAmountToB));
				}
			}
			return customPoseTransformData;
		}

		public void Dispose()
		{
			nombres = null;
			posiciones = null;
			rotaciones = null;
			this.onPoseSetToBone = null;
		}

		public void Generar(GizmosDeSkeleton skeleton, Transform currentGoto, Vector3 animatorRootBonePositionOffset, Quaternion animatorRootBoneRotationOffset, Vector3 nonRootWorldOffset = default(Vector3))
		{
			if (!skeleton.isAwaken)
			{
				skeleton.ManualAwake();
			}
			if (skeleton.mainBones.Count == 0)
			{
				throw new InvalidOperationException();
			}
			if (skeleton.mainBones[0] != skeleton.rootBone)
			{
				throw new NotSupportedException();
			}
			nombres.Clear();
			posiciones.Clear();
			rotaciones.Clear();
			nombres.Add(skeleton.rootBone.name);
			if (currentGoto != null)
			{
				posiciones.Add(currentGoto.InverseTransformPoint(skeleton.rootBone.position));
				rotaciones.Add(Quaternion.Inverse(currentGoto.rotation) * skeleton.rootBone.rotation);
			}
			else
			{
				posiciones.Add(animatorRootBonePositionOffset);
				rotaciones.Add(animatorRootBoneRotationOffset);
			}
			for (int i = 1; i < skeleton.mainBones.Count; i++)
			{
				Transform transform = skeleton.mainBones[i];
				nombres.Add(transform.name);
				posiciones.Add(skeleton.rootBone.InverseTransformPoint(transform.position + nonRootWorldOffset));
				rotaciones.Add(Quaternion.Inverse(skeleton.rootBone.rotation) * transform.rotation);
			}
			if (nombres.Count != posiciones.Count || nombres.Count != rotaciones.Count)
			{
				throw new InvalidOperationException();
			}
		}

		public void Generar(MemoriaJsonGenerica memoria)
		{
			IJsonMemoryNode obj = memoria.LeerDeep("root/Poses/") ?? throw new ArgumentNullException("memNode", "memNode null reference.");
			IJsonMemoryNode jsonMemoryNode = (IJsonMemoryNode)obj.FindChild("Names");
			IJsonMemoryNode jsonMemoryNode2 = (IJsonMemoryNode)obj.FindChild("Positions");
			IJsonMemoryNode jsonMemoryNode3 = (IJsonMemoryNode)obj.FindChild("Rotations");
			if (jsonMemoryNode == null)
			{
				throw new ArgumentNullException("nombresNode", "nombresNode null reference.");
			}
			if (jsonMemoryNode2 == null)
			{
				throw new ArgumentNullException("posicionesNode", "posicionesNode null reference.");
			}
			if (jsonMemoryNode3 == null)
			{
				throw new ArgumentNullException("rotacionesNode", "nombresNode null reference.");
			}
			List<(int, string)> list = new List<(int, string)>();
			List<(int, Vector3)> list2 = new List<(int, Vector3)>();
			List<(int, Quaternion)> list3 = new List<(int, Quaternion)>();
			foreach (string key in jsonMemoryNode.data.Keys)
			{
				list.Add((Convert.ToInt32(key, CultureInfo.InvariantCulture), jsonMemoryNode.FindData(key)));
			}
			foreach (IJsonMemoryNode child in jsonMemoryNode2.children)
			{
				float x = child.FindDataFloat("x", 0f);
				float y = child.FindDataFloat("y", 0f);
				float z = child.FindDataFloat("z", 0f);
				list2.Add((child.GetNodeID(), new Vector3(x, y, z)));
			}
			foreach (IJsonMemoryNode child2 in jsonMemoryNode3.children)
			{
				float x2 = child2.FindDataFloat("x", 0f);
				float y2 = child2.FindDataFloat("y", 0f);
				float z2 = child2.FindDataFloat("z", 0f);
				float w = child2.FindDataFloat("w", 1f);
				list3.Add((child2.GetNodeID(), new Quaternion(x2, y2, z2, w)));
			}
			list.Sort(((int, string) a, (int, string) b) => a.Item1.CompareTo(b.Item1));
			list2.Sort(((int, Vector3) a, (int, Vector3) b) => a.Item1.CompareTo(b.Item1));
			list3.Sort(((int, Quaternion) a, (int, Quaternion) b) => a.Item1.CompareTo(b.Item1));
			if (list.Count != list2.Count || list.Count != list3.Count)
			{
				Debug.LogError("CustomPose corrupta: cantidad de datos diferente. " + $"Nombres: {list.Count}, " + $"Posiciones: {list2.Count}, " + $"Rotaciones: {list3.Count}");
			}
			else
			{
				for (int num = 0; num < list.Count; num++)
				{
					int item = list[num].Item1;
					if (list2[num].Item1 != item || list3[num].Item1 != item)
					{
						Debug.LogError("CustomPose corrupta: índices desalineados en " + $"posición {num}. " + $"Nombre={item}, " + $"Posición={list2[num].Item1}, " + $"Rotación={list3[num].Item1}");
						break;
					}
				}
			}
			nombres = list.Select(((int, string) a) => a.Item2).ToList();
			posiciones = list2.Select(((int, Vector3) a) => a.Item2).ToList();
			rotaciones = list3.Select(((int, Quaternion) a) => a.Item2).ToList();
		}

		public void SetASkeleton(GizmosDeSkeleton skeleton, Transform currentGoto)
		{
			if (nombres[0].IndexOf("root", StringComparison.InvariantCultureIgnoreCase) < 0)
			{
				throw new InvalidOperationException("el primer nombre debe ser root");
			}
			if (nombres.Count != posiciones.Count || nombres.Count != rotaciones.Count)
			{
				throw new InvalidOperationException("toda la data debe ser del mismo tamaño");
			}
			Character componentEnRoot = skeleton.GetComponentEnRoot<Character>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("character", "character null reference.");
			}
			if (currentGoto != null)
			{
				skeleton.rootBone.position = currentGoto.TransformPoint(posiciones[0]);
				skeleton.rootBone.rotation = currentGoto.rotation * rotaciones[0];
			}
			else
			{
				skeleton.rootBone.position = componentEnRoot.animatorRootMotionTransform.TransformPoint(posiciones[0]);
				skeleton.rootBone.rotation = componentEnRoot.animatorRootMotionTransform.rotation * rotaciones[0];
			}
			for (int i = 1; i < nombres.Count; i++)
			{
				string text = nombres[i];
				if (!skeleton.mainBonesDicc.TryGetValue(text, out var value))
				{
					Debug.LogError("saved bone: " + text + " is not in custom interaction main bones", skeleton);
					continue;
				}
				value.SetPositionAndRotation(skeleton.rootBone.TransformPoint(posiciones[i]), skeleton.rootBone.rotation * rotaciones[i]);
				this.onPoseSetToBone?.Invoke(value, skeleton);
			}
			this.onPoseSetToSkeleton?.Invoke(skeleton);
		}

		public static PoseSignature GenerarSignature(Character character)
		{
			Transform animatorRootMotionTransform = character.animatorRootMotionTransform;
			if (animatorRootMotionTransform == null)
			{
				throw new InvalidOperationException("El character no tiene animatorRootMotionTransform.");
			}
			MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			Transform transform = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Root));
			Transform transform2 = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Hip));
			Transform transform3 = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Spine02));
			Transform transform4 = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Head));
			Transform transform5 = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Elbow_L));
			Transform transform6 = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Elbow_R));
			Transform transform7 = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Hand_L));
			Transform transform8 = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Hand_R));
			Transform transform9 = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Knee_L));
			Transform transform10 = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Knee_R));
			Transform transform11 = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Foot_L));
			Transform transform12 = animatorRootMotionTransform.FindDeepChild(instance.ObtenerNombreDeHueso(instance.Foot_R));
			PoseSignature result = new PoseSignature
			{
				hipsPositionDelta = transform.InverseTransformPoint(transform2.position),
				leftElbowDelta = transform.InverseTransformPoint(transform5.position),
				leftHandDelta = transform.InverseTransformPoint(transform7.position),
				rightElbowDelta = transform.InverseTransformPoint(transform6.position),
				rightHandDelta = transform.InverseTransformPoint(transform8.position),
				leftKneeDelta = transform.InverseTransformPoint(transform9.position),
				leftFootDelta = transform.InverseTransformPoint(transform11.position),
				rightKneeDelta = transform.InverseTransformPoint(transform10.position),
				rightFootDelta = transform.InverseTransformPoint(transform12.position)
			};
			Quaternion quaternion = Quaternion.Inverse(transform.rotation);
			Quaternion quaternion2 = quaternion * transform2.rotation;
			Quaternion quaternion3 = quaternion * transform3.rotation;
			Quaternion quaternion4 = quaternion * transform4.rotation;
			result.hipsRotationDelta = quaternion2;
			result.chestRotationDelta = Quaternion.Inverse(quaternion2) * quaternion3;
			result.headRotationDelta = Quaternion.Inverse(quaternion3) * quaternion4;
			return result;
		}

		public PoseSignature GenerarSignature()
		{
			PoseSignature result = default(PoseSignature);
			_ = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			int num = nombres.IndexOf("CC_Base_Hip");
			int num2 = nombres.IndexOf("CC_Base_Spine02");
			int num3 = nombres.IndexOf("CC_Base_Head");
			int num4 = nombres.IndexOf("Elbow.L");
			int num5 = nombres.IndexOf("Hand.L");
			int num6 = nombres.IndexOf("Elbow.R");
			int num7 = nombres.IndexOf("Hand.R");
			int num8 = nombres.IndexOf("Knee.L");
			int num9 = nombres.IndexOf("Feet.L");
			int num10 = nombres.IndexOf("Knee.R");
			int num11 = nombres.IndexOf("Feet.R");
			if (num < 0 || num2 < 0 || num3 < 0 || num4 < 0 || num5 < 0 || num6 < 0 || num7 < 0 || num8 < 0 || num9 < 0 || num10 < 0 || num11 < 0)
			{
				throw new InvalidOperationException("No se encontraron todos los bones necesarios para generar la PoseSignature.");
			}
			result.hipsPositionDelta = posiciones[num];
			result.leftElbowDelta = posiciones[num4];
			result.leftHandDelta = posiciones[num5];
			result.rightElbowDelta = posiciones[num6];
			result.rightHandDelta = posiciones[num7];
			result.leftKneeDelta = posiciones[num8];
			result.leftFootDelta = posiciones[num9];
			result.rightKneeDelta = posiciones[num10];
			result.rightFootDelta = posiciones[num11];
			result.hipsRotationDelta = rotaciones[num];
			result.chestRotationDelta = Quaternion.Inverse(rotaciones[num]) * rotaciones[num2];
			result.headRotationDelta = Quaternion.Inverse(rotaciones[num2]) * rotaciones[num3];
			return result;
		}

		private static void DebugPoseSignature(Transform root, Transform hips, Transform chest, Transform head, Transform leftElbow, Transform rightElbow, Transform leftHand, Transform rightHand, Transform leftKnee, Transform rightKnee, Transform leftFoot, Transform rightFoot)
		{
			Debug.DrawLine(hips.position, leftElbow.position, Color.red, 5f);
			Debug.DrawLine(leftElbow.position, leftHand.position, Color.red, 5f);
			Debug.DrawLine(hips.position, rightElbow.position, Color.blue, 5f);
			Debug.DrawLine(rightElbow.position, rightHand.position, Color.blue, 5f);
			Debug.DrawLine(hips.position, leftKnee.position, Color.green, 5f);
			Debug.DrawLine(leftKnee.position, leftFoot.position, Color.green, 5f);
			Debug.DrawLine(hips.position, rightKnee.position, Color.cyan, 5f);
			Debug.DrawLine(rightKnee.position, rightFoot.position, Color.cyan, 5f);
			Debug.DrawLine(hips.position, chest.position, Color.yellow, 5f);
			Debug.DrawLine(chest.position, head.position, Color.yellow, 5f);
			float num = 0.15f;
			Debug.DrawRay(hips.position, hips.right * num, Color.red, 5f);
			Debug.DrawRay(hips.position, hips.up * num, Color.green, 5f);
			Debug.DrawRay(hips.position, hips.forward * num, Color.blue, 5f);
			Debug.DrawRay(chest.position, chest.forward * num, Color.blue, 5f);
			Debug.DrawRay(head.position, head.forward * num, Color.blue, 5f);
			Debug.DrawRay(root.position, root.right * num, Color.red, 5f);
			Debug.DrawRay(root.position, root.up * num, Color.green, 5f);
			Debug.DrawRay(root.position, root.forward * num, Color.blue, 5f);
		}
	}
}
