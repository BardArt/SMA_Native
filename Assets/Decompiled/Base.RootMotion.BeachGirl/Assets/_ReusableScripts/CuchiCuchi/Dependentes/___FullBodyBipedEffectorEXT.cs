using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	public static class ___FullBodyBipedEffectorEXT
	{
		public static ParteDelCuerpoHumano ParceAParteHumama(this FullBodyBipedEffector effector)
		{
			return effector switch
			{
				FullBodyBipedEffector.Body => ParteDelCuerpoHumano.cintura, 
				FullBodyBipedEffector.LeftShoulder => ParteDelCuerpoHumano.brazos, 
				FullBodyBipedEffector.RightShoulder => ParteDelCuerpoHumano.brazos, 
				FullBodyBipedEffector.LeftThigh => ParteDelCuerpoHumano.piernas, 
				FullBodyBipedEffector.RightThigh => ParteDelCuerpoHumano.piernas, 
				FullBodyBipedEffector.LeftHand => ParteDelCuerpoHumano.manos, 
				FullBodyBipedEffector.RightHand => ParteDelCuerpoHumano.manos, 
				FullBodyBipedEffector.LeftFoot => ParteDelCuerpoHumano.pies, 
				FullBodyBipedEffector.RightFoot => ParteDelCuerpoHumano.pies, 
				_ => throw new ArgumentOutOfRangeException(effector.ToString()), 
			};
		}

		public static HumanBodyBones ParceAHumanBone(this FullBodyBipedEffector effector)
		{
			return effector switch
			{
				FullBodyBipedEffector.Body => HumanBodyBones.Spine, 
				FullBodyBipedEffector.LeftShoulder => HumanBodyBones.LeftUpperArm, 
				FullBodyBipedEffector.RightShoulder => HumanBodyBones.RightUpperArm, 
				FullBodyBipedEffector.LeftThigh => HumanBodyBones.LeftUpperLeg, 
				FullBodyBipedEffector.RightThigh => HumanBodyBones.RightUpperLeg, 
				FullBodyBipedEffector.LeftHand => HumanBodyBones.LeftHand, 
				FullBodyBipedEffector.RightHand => HumanBodyBones.RightHand, 
				FullBodyBipedEffector.LeftFoot => HumanBodyBones.LeftFoot, 
				FullBodyBipedEffector.RightFoot => HumanBodyBones.RightFoot, 
				_ => throw new ArgumentOutOfRangeException(effector.ToString()), 
			};
		}
	}
}
