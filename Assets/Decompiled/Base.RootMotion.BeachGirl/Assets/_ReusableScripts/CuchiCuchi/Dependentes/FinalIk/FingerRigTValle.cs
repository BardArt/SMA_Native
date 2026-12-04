using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomIKs;
using RootMotion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public class FingerRigTValle : SolverManager
	{
		[Serializable]
		public struct FingersBendNormals
		{
			public Vector3 pulgar;

			public Vector3 indice;

			public Vector3 corazon;

			public Vector3 angular;

			public Vector3 menique;

			public Vector3 this[int index] => index switch
			{
				0 => pulgar, 
				1 => indice, 
				2 => corazon, 
				3 => angular, 
				4 => menique, 
				_ => throw new ArgumentOutOfRangeException(index.ToString()), 
			};
		}

		[Serializable]
		public class Finger
		{
			[Tooltip("Master Weight for the finger.")]
			[Range(0f, 1f)]
			public float weight = 1f;

			[Tooltip("The first bone of the finger.")]
			public Transform bone1;

			[Tooltip("The second bone of the finger.")]
			public Transform bone2;

			[Tooltip("The (optional) third bone of the finger. This can be ignored for thumbs.")]
			public Transform bone3;

			[Tooltip("The fingertip object. If your character doesn't have tip bones, you can create an empty GameObject and parent it to the last bone in the finger. Place it to the tip of the finger.")]
			public Transform tip;

			[Tooltip("The IK target (optional, can use IKPosition and IKRotation directly).")]
			public Transform target;

			[HideInInspector]
			public IKSolverLimbTValle solver;

			private Quaternion bone3RelativeToTarget;

			private Vector3 bone3DefaultLocalPosition;

			private Quaternion bone3DefaultLocalRotation;

			public bool initiated { get; private set; }

			public Vector3 IKPosition
			{
				get
				{
					return solver.IKPosition;
				}
				set
				{
					solver.IKPosition = value;
				}
			}

			public Quaternion IKRotation
			{
				get
				{
					return solver.IKRotation;
				}
				set
				{
					solver.IKRotation = value;
				}
			}

			public bool IsValid(ref string errorMessage)
			{
				if (bone1 == null || bone2 == null || tip == null)
				{
					errorMessage = "One of the bones in the Finger Rig is null, can not initiate solvers.";
					return false;
				}
				return true;
			}

			public void Initiate(Transform hand, int index, Vector3 bonesLocalForward, Vector3 localBendNormal)
			{
				if (bonesLocalForward == Vector3.zero)
				{
					throw new InvalidProgramException();
				}
				if (localBendNormal == Vector3.zero)
				{
					throw new InvalidProgramException();
				}
				initiated = false;
				string errorMessage = string.Empty;
				if (!IsValid(ref errorMessage))
				{
					Warning.Log(errorMessage, hand);
					return;
				}
				solver = new IKSolverLimbTValle();
				solver.IKPositionWeight = weight;
				solver.bendModifier = IKSolverLimbTValle.BendModifier.Parent;
				solver.ignoreDefaultPose = true;
				solver.ignoreDefaultPoseBone2 = false;
				solver.overrideBendNormal = false;
				solver.inicilizarBendNormalComoLocalDeBone2 = true;
				solver.bonesLocalForward = bonesLocalForward;
				solver.bendNormal = localBendNormal;
				solver.bendModifierWeight = 1f;
				IKPosition = tip.position;
				IKRotation = tip.rotation;
				if (bone3 != null)
				{
					bone3RelativeToTarget = Quaternion.Inverse(IKRotation) * bone3.rotation;
					bone3DefaultLocalPosition = bone3.localPosition;
					bone3DefaultLocalRotation = bone3.localRotation;
				}
				solver.SetChain(bone1, bone2, tip, hand);
				initiated = true;
			}

			public void FixTransforms()
			{
				if (initiated)
				{
					solver.FixTransforms();
					if (bone3 != null)
					{
						bone3.localPosition = bone3DefaultLocalPosition;
						bone3.localRotation = bone3DefaultLocalRotation;
					}
				}
			}

			public void Update(float masterWeight, float masterRotationWeight, bool debugDraw)
			{
				if (!initiated)
				{
					return;
				}
				solver.bone1.debugDraw = debugDraw;
				solver.bone2.debugDraw = debugDraw;
				solver.bone3.debugDraw = debugDraw;
				float num = weight * masterWeight;
				if (num <= 0f)
				{
					return;
				}
				solver.target = target;
				if (target != null)
				{
					IKPosition = target.position;
					IKRotation = target.rotation;
				}
				if (bone3 != null)
				{
					if (num >= 1f)
					{
						bone3.rotation = IKRotation * bone3RelativeToTarget;
					}
					else
					{
						bone3.rotation = Quaternion.Lerp(bone3.rotation, IKRotation * bone3RelativeToTarget, num);
					}
				}
				solver.IKPositionWeight = num;
				solver.IKRotationWeight = weight * masterRotationWeight;
				solver.Update();
			}
		}

		public bool debugDrawBendDirections;

		[Tooltip("The master weight for all fingers.")]
		[Range(0f, 1f)]
		public float weight = 1f;

		[Tooltip("The master weight for all fingers.")]
		[Range(0f, 1f)]
		public float rotationWeight;

		public Vector3 bonesLocalForward;

		public FingersBendNormals localBendNormals;

		public Finger[] fingers = new Finger[0];

		public bool initiated { get; private set; }

		public bool IsValid(ref string errorMessage)
		{
			Finger[] array = fingers;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].IsValid(ref errorMessage))
				{
					return false;
				}
			}
			return true;
		}

		[ContextMenu("Auto-detect")]
		public void AutoDetect()
		{
			fingers = new Finger[0];
			for (int i = 0; i < base.transform.childCount; i++)
			{
				Transform[] array = new Transform[0];
				AddChildrenRecursive(base.transform.GetChild(i), ref array);
				if (array.Length == 3 || array.Length == 4)
				{
					Finger finger = new Finger();
					finger.bone1 = array[0];
					finger.bone2 = array[1];
					if (array.Length == 3)
					{
						finger.tip = array[2];
					}
					else
					{
						finger.bone3 = array[2];
						finger.tip = array[3];
					}
					finger.weight = 1f;
					Array.Resize(ref fingers, fingers.Length + 1);
					fingers[fingers.Length - 1] = finger;
				}
			}
		}

		public void RemoveFinger(int index)
		{
			if ((float)index < 0f || index >= fingers.Length)
			{
				Warning.Log("RemoveFinger index out of bounds.", base.transform);
				return;
			}
			if (fingers.Length == 1)
			{
				fingers = new Finger[0];
				return;
			}
			Finger[] array = new Finger[fingers.Length - 1];
			int num = 0;
			for (int i = 0; i < fingers.Length; i++)
			{
				if (i != index)
				{
					array[num] = fingers[i];
					num++;
				}
			}
			fingers = array;
		}

		private void AddChildrenRecursive(Transform parent, ref Transform[] array)
		{
			Array.Resize(ref array, array.Length + 1);
			array[array.Length - 1] = parent;
			if (parent.childCount == 1)
			{
				AddChildrenRecursive(parent.GetChild(0), ref array);
			}
		}

		protected override void InitiateSolver()
		{
			initiated = true;
			for (int i = 0; i < fingers.Length; i++)
			{
				fingers[i].Initiate(base.transform, i, bonesLocalForward, localBendNormals[i]);
				if (!fingers[i].initiated)
				{
					initiated = false;
				}
			}
		}

		public void UpdateFingerSolvers()
		{
			if (!(weight <= 0f))
			{
				Finger[] array = fingers;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Update(weight, rotationWeight, debugDrawBendDirections);
				}
			}
		}

		public void FixFingerTransforms()
		{
			Finger[] array = fingers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].FixTransforms();
			}
		}

		protected override void UpdateSolver()
		{
			UpdateFingerSolvers();
		}

		protected override void FixTransforms()
		{
			FixFingerTransforms();
		}
	}
}
