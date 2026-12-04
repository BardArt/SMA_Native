using Assets;
using RootMotion.Dynamics;
using UnityEngine;

public static class PuppetExt
{
	public static Muscle GetMuscle(this PuppetMaster puppet, Transform bone)
	{
		if (puppet == null)
		{
			return null;
		}
		Muscle[] muscles = puppet.muscles;
		foreach (Muscle muscle in muscles)
		{
			if (muscle.target == bone)
			{
				return muscle;
			}
		}
		return null;
	}

	public static Muscle GetMuscle(this PuppetMaster puppet, string bone)
	{
		Muscle[] muscles = puppet.muscles;
		foreach (Muscle muscle in muscles)
		{
			if (muscle.target.name == bone)
			{
				return muscle;
			}
		}
		return null;
	}

	public static Muscle GetMuscle(this PuppetMaster puppet, Animator anim, HumanBodyBones bone)
	{
		Transform boneTransform = anim.GetBoneTransform(bone);
		if (boneTransform == null)
		{
			return null;
		}
		return GetMuscle(puppet, boneTransform);
	}

	public static Muscle GetMuscle(this PuppetMaster puppet, HumanBodyBones bone)
	{
		Transform transform = puppet.targetAnimator?.GetBoneTransform(bone);
		if (transform == null)
		{
			return null;
		}
		return GetMuscle(puppet, transform);
	}

	public static Muscle GetMuscle(this PuppetMaster puppet, Side side, Muscle.GroupCompleto muscle)
	{
		for (int i = 0; i < puppet.muscles.Length; i++)
		{
			Muscle muscle2 = puppet.muscles[i];
			if (muscle2.grupo != muscle)
			{
				continue;
			}
			switch (side)
			{
			case Side.none:
				if (muscle2.side == Muscle.MuscleSide.None)
				{
					return muscle2;
				}
				break;
			case Side.L:
				if (muscle2.side == Muscle.MuscleSide.L)
				{
					return muscle2;
				}
				break;
			case Side.R:
				if (muscle2.side == Muscle.MuscleSide.R)
				{
					return muscle2;
				}
				break;
			}
		}
		return null;
	}
}
