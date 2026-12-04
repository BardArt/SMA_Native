using System;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Alteradores;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	public static class ___HolderDeAlteradores__EXT
	{
		public static AlteradorDeScalaDeBoneDeParte ProducirParte(this HolderDeAlteradores holder, PuppetMaster puppet, Animator anim, Side side, string nameBase, Func<Side, string> getter, Vector3 min, Vector3 max, HumanBodyBones boneEnum, float mod = 1f, bool cambiarAlturaDeCollider = false)
		{
			string name = getter(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			Muscle musculo = puppet?.GetMuscle(anim, boneEnum);
			return new AlteradorDeScalaDeBoneDeParte(nameBase, holder, boneTransform, musculo, mod, min, max)
			{
				cambiarAlturaDeCollider = cambiarAlturaDeCollider
			};
		}

		public static AlteradorDeScalaDeBoneDeParte ProducirParte(this HolderDeAlteradores holder, PuppetMaster puppet, Animator anim, Side side, string nameBase, Vector3 min, Vector3 max, HumanBodyBones boneEnum, float mod = 1f)
		{
			Transform boneTransform = anim.GetBoneTransform(boneEnum);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			Muscle musculo = puppet?.GetMuscle(anim, boneEnum);
			return new AlteradorDeScalaDeBoneDeParte(nameBase, holder, boneTransform, musculo, mod, min, max);
		}

		public static AlteradorDeScalaDeBoneDualDeParte ProducirDualParte(this HolderDeAlteradores holder, PuppetMaster puppet, Animator anim, Side side, string nameBase, Func<Side, string> getterPrimario, Func<Side, string> getterSegundario, Vector3 min, Vector3 max, Vector3 mods, HumanBodyBones boneEnum, float mod = 1f)
		{
			string name = getterPrimario(side);
			string name2 = getterSegundario(side);
			Transform boneTransform = anim.GetBoneTransform(name);
			Transform boneTransform2 = anim.GetBoneTransform(name2);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("bonePRi", "bonePRi null reference.");
			}
			if (boneTransform2 == null)
			{
				throw new ArgumentNullException("boneSeg", "boneSeg null reference.");
			}
			Muscle musculo = puppet?.GetMuscle(anim, boneEnum);
			return new AlteradorDeScalaDeBoneDualDeParte(nameBase, holder, boneTransform, musculo, mod, min, max, boneTransform2, mods);
		}
	}
}
