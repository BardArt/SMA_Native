using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets
{
	public static class ___FullBodyBipedEffectorEXT
	{
		public static void GetBendGoal(this CustomBipedEffector effector, out FullBodyBipedEffector shoulderOrMuscle, out FullBodyBipedEffector handOrFeet)
		{
			switch (effector)
			{
			case CustomBipedEffector.codoIzquierdo:
				shoulderOrMuscle = FullBodyBipedEffector.LeftShoulder;
				handOrFeet = FullBodyBipedEffector.LeftHand;
				break;
			case CustomBipedEffector.codoDerecho:
				shoulderOrMuscle = FullBodyBipedEffector.RightShoulder;
				handOrFeet = FullBodyBipedEffector.RightHand;
				break;
			case CustomBipedEffector.rodillaIzquierdo:
				shoulderOrMuscle = FullBodyBipedEffector.LeftThigh;
				handOrFeet = FullBodyBipedEffector.LeftFoot;
				break;
			case CustomBipedEffector.rodillaDerecho:
				shoulderOrMuscle = FullBodyBipedEffector.RightThigh;
				handOrFeet = FullBodyBipedEffector.RightFoot;
				break;
			default:
				throw new ArgumentOutOfRangeException(effector.ToString());
			}
		}

		public static Side GetSide(this CustomBipedEffector effector)
		{
			switch (effector)
			{
			case CustomBipedEffector.head:
			case CustomBipedEffector.cuello1:
			case CustomBipedEffector.cuello2:
				return Side.none;
			case CustomBipedEffector.hombroIzquierdo:
			case CustomBipedEffector.toeIzquierdo:
				return Side.L;
			case CustomBipedEffector.hombroDerecho:
			case CustomBipedEffector.toeDerecho:
				return Side.R;
			default:
				throw new ArgumentOutOfRangeException(effector.ToString());
			}
		}

		public static HumanBodyBones ParceAHumanBone(this CustomBipedEffector effector)
		{
			return effector switch
			{
				CustomBipedEffector.head => HumanBodyBones.Head, 
				CustomBipedEffector.cuello1 => HumanBodyBones.Neck, 
				CustomBipedEffector.cuello2 => HumanBodyBones.Neck, 
				CustomBipedEffector.hombroIzquierdo => HumanBodyBones.LeftShoulder, 
				CustomBipedEffector.hombroDerecho => HumanBodyBones.RightShoulder, 
				CustomBipedEffector.toeIzquierdo => HumanBodyBones.LeftToes, 
				CustomBipedEffector.toeDerecho => HumanBodyBones.RightToes, 
				_ => throw new ArgumentOutOfRangeException(effector.ToString()), 
			};
		}
	}
}
