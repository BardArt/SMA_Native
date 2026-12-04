using System;
using UnityEngine;

[Serializable]
public class UnityHandHumanBones : HumanHandBones<HumanBodyBones>
{
	public static UnityHandHumanBones l => new UnityHandHumanBones
	{
		thumbProximal = HumanBodyBones.LeftThumbProximal,
		thumbIntermediate = HumanBodyBones.LeftThumbIntermediate,
		thumbDistal = HumanBodyBones.LeftThumbDistal,
		indexProximal = HumanBodyBones.LeftIndexProximal,
		indexIntermediate = HumanBodyBones.LeftIndexIntermediate,
		indexDistal = HumanBodyBones.LeftIndexDistal,
		middleProximal = HumanBodyBones.LeftMiddleProximal,
		middleIntermediate = HumanBodyBones.LeftMiddleIntermediate,
		middleDistal = HumanBodyBones.LeftMiddleDistal,
		ringProximal = HumanBodyBones.LeftRingProximal,
		ringIntermediate = HumanBodyBones.LeftRingIntermediate,
		ringDistal = HumanBodyBones.LeftRingDistal,
		littleProximal = HumanBodyBones.LeftLittleProximal,
		littleIntermediate = HumanBodyBones.LeftLittleIntermediate,
		littleDistal = HumanBodyBones.LeftLittleDistal
	};

	public static UnityHandHumanBones r => new UnityHandHumanBones
	{
		thumbProximal = HumanBodyBones.RightThumbProximal,
		thumbIntermediate = HumanBodyBones.RightThumbIntermediate,
		thumbDistal = HumanBodyBones.RightThumbDistal,
		indexProximal = HumanBodyBones.RightIndexProximal,
		indexIntermediate = HumanBodyBones.RightIndexIntermediate,
		indexDistal = HumanBodyBones.RightIndexDistal,
		middleProximal = HumanBodyBones.RightMiddleProximal,
		middleIntermediate = HumanBodyBones.RightMiddleIntermediate,
		middleDistal = HumanBodyBones.RightMiddleDistal,
		ringProximal = HumanBodyBones.RightRingProximal,
		ringIntermediate = HumanBodyBones.RightRingIntermediate,
		ringDistal = HumanBodyBones.RightRingDistal,
		littleProximal = HumanBodyBones.RightLittleProximal,
		littleIntermediate = HumanBodyBones.RightLittleIntermediate,
		littleDistal = HumanBodyBones.RightLittleDistal
	};
}
