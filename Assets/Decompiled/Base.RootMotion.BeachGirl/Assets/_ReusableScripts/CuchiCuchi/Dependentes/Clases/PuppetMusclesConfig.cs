using System;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Clases
{
	[Serializable]
	public class PuppetMusclesConfig : ConfiguracionParaTarget<PuppetMaster>
	{
		[Header("Spine")]
		public PuppetMuscleConfig hips = new PuppetMuscleConfig();

		public PuppetMuscleConfig spine1 = new PuppetMuscleConfig();

		public PuppetMuscleConfig spine2 = new PuppetMuscleConfig();

		public PuppetMuscleConfig neck = new PuppetMuscleConfig();

		public PuppetMuscleConfig head = new PuppetMuscleConfig();

		[Header("Legs")]
		public PuppetMuscleConfigPar thighs = new PuppetMuscleConfigPar();

		public PuppetMuscleConfigPar calfs = new PuppetMuscleConfigPar();

		public PuppetMuscleConfigPar feets = new PuppetMuscleConfigPar();

		[Header("Arms")]
		public PuppetMuscleConfigPar shoulders = new PuppetMuscleConfigPar();

		public PuppetMuscleConfigPar upperarms = new PuppetMuscleConfigPar();

		public PuppetMuscleConfigPar forearms = new PuppetMuscleConfigPar();

		public PuppetMuscleConfigPar hands = new PuppetMuscleConfigPar();

		protected override void OnAplicarOnFemale(PuppetMaster target, FemaleAnimController controller)
		{
			Animator targetAnimator = target.targetAnimator;
			Muscle target2 = Buscar(targetAnimator, target, HumanBodyBones.Hips);
			Muscle target3 = Buscar(targetAnimator, target, HumanBodyBones.Spine);
			Muscle target4 = Buscar(targetAnimator, target, HumanBodyBones.Chest);
			Muscle target5 = Buscar(targetAnimator, target, HumanBodyBones.Neck);
			Muscle target6 = Buscar(targetAnimator, target, HumanBodyBones.Head);
			Muscle target7 = Buscar(targetAnimator, target, HumanBodyBones.LeftShoulder);
			Muscle target8 = Buscar(targetAnimator, target, HumanBodyBones.RightShoulder);
			Muscle target9 = Buscar(targetAnimator, target, HumanBodyBones.LeftUpperArm);
			Muscle target10 = Buscar(targetAnimator, target, HumanBodyBones.RightUpperArm);
			Muscle target11 = Buscar(targetAnimator, target, HumanBodyBones.LeftLowerArm);
			Muscle target12 = Buscar(targetAnimator, target, HumanBodyBones.RightLowerArm);
			Muscle target13 = Buscar(targetAnimator, target, HumanBodyBones.LeftHand);
			Muscle target14 = Buscar(targetAnimator, target, HumanBodyBones.RightHand);
			Muscle target15 = Buscar(targetAnimator, target, HumanBodyBones.LeftUpperLeg);
			Muscle target16 = Buscar(targetAnimator, target, HumanBodyBones.RightUpperLeg);
			Muscle target17 = Buscar(targetAnimator, target, HumanBodyBones.LeftLowerLeg);
			Muscle target18 = Buscar(targetAnimator, target, HumanBodyBones.RightLowerLeg);
			Muscle target19 = Buscar(targetAnimator, target, HumanBodyBones.LeftFoot);
			Muscle target20 = Buscar(targetAnimator, target, HumanBodyBones.RightFoot);
			hips.AplicarOnFemale(target2, controller);
			spine1.AplicarOnFemale(target3, controller);
			spine2.AplicarOnFemale(target4, controller);
			neck.AplicarOnFemale(target5, controller);
			head.AplicarOnFemale(target6, controller);
			shoulders.l.AplicarOnFemale(target7, controller);
			upperarms.l.AplicarOnFemale(target9, controller);
			forearms.l.AplicarOnFemale(target11, controller);
			hands.l.AplicarOnFemale(target13, controller);
			thighs.l.AplicarOnFemale(target15, controller);
			calfs.l.AplicarOnFemale(target17, controller);
			feets.l.AplicarOnFemale(target19, controller);
			shoulders.l.AplicarOnFemale(target8, controller);
			upperarms.r.AplicarOnFemale(target10, controller);
			forearms.r.AplicarOnFemale(target12, controller);
			hands.r.AplicarOnFemale(target14, controller);
			thighs.r.AplicarOnFemale(target16, controller);
			calfs.r.AplicarOnFemale(target18, controller);
			feets.r.AplicarOnFemale(target20, controller);
		}

		public static Muscle Buscar(Animator animator, PuppetMaster target, HumanBodyBones bone)
		{
			Transform boneTransform = animator.GetBoneTransform(bone);
			if (boneTransform == null)
			{
				throw new ArgumentNullException("trans", "trans null reference.");
			}
			return Buscar(boneTransform, target) ?? throw new ArgumentNullException("muscle", "muscle null reference.");
		}

		public static Muscle Buscar(Transform trans, PuppetMaster target)
		{
			Muscle[] muscles = target.muscles;
			foreach (Muscle muscle in muscles)
			{
				if (muscle.target == trans)
				{
					return muscle;
				}
			}
			return null;
		}

		public static Muscle Buscar(string transName, PuppetMaster target)
		{
			Muscle[] muscles = target.muscles;
			foreach (Muscle muscle in muscles)
			{
				if (muscle.target.name == transName)
				{
					return muscle;
				}
			}
			return null;
		}

		public void CopiarDesde(PuppetMusclesConfig other)
		{
			hips.CopiarDesde(other.hips);
			spine1.CopiarDesde(other.spine1);
			spine2.CopiarDesde(other.spine2);
			neck.CopiarDesde(other.neck);
			head.CopiarDesde(other.head);
			thighs.CopiarDesde(other.thighs);
			calfs.CopiarDesde(other.calfs);
			feets.CopiarDesde(other.feets);
			shoulders.CopiarDesde(other.shoulders);
			upperarms.CopiarDesde(other.upperarms);
			forearms.CopiarDesde(other.forearms);
			hands.CopiarDesde(other.hands);
		}

		public PuppetMuscleConfig Buscar(Muscle.GroupCompleto grupo, Side side)
		{
			return grupo switch
			{
				Muscle.GroupCompleto.Hips => hips, 
				Muscle.GroupCompleto.Spine => spine1, 
				Muscle.GroupCompleto.Head => head, 
				Muscle.GroupCompleto.Arm => side switch
				{
					Side.L => upperarms.l, 
					Side.R => upperarms.r, 
					_ => throw new ArgumentOutOfRangeException(side.ToString()), 
				}, 
				Muscle.GroupCompleto.Hand => side switch
				{
					Side.L => hands.l, 
					Side.R => hands.r, 
					_ => throw new ArgumentOutOfRangeException(side.ToString()), 
				}, 
				Muscle.GroupCompleto.Leg => side switch
				{
					Side.L => thighs.l, 
					Side.R => thighs.r, 
					_ => throw new ArgumentOutOfRangeException(side.ToString()), 
				}, 
				Muscle.GroupCompleto.Foot => side switch
				{
					Side.L => feets.l, 
					Side.R => feets.r, 
					_ => throw new ArgumentOutOfRangeException(side.ToString()), 
				}, 
				Muscle.GroupCompleto.Neck => neck, 
				Muscle.GroupCompleto.Chest => spine2, 
				Muscle.GroupCompleto.ForeArm => side switch
				{
					Side.L => forearms.l, 
					Side.R => forearms.r, 
					_ => throw new ArgumentOutOfRangeException(side.ToString()), 
				}, 
				Muscle.GroupCompleto.Calf => side switch
				{
					Side.L => calfs.l, 
					Side.R => calfs.r, 
					_ => throw new ArgumentOutOfRangeException(side.ToString()), 
				}, 
				Muscle.GroupCompleto.Shoulder => side switch
				{
					Side.L => shoulders.l, 
					Side.R => shoulders.r, 
					_ => throw new ArgumentOutOfRangeException(side.ToString()), 
				}, 
				_ => throw new ArgumentOutOfRangeException(grupo.ToString()), 
			};
		}
	}
}
