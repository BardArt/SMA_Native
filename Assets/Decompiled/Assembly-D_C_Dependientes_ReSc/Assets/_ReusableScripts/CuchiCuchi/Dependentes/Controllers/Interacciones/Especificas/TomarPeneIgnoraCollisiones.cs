using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Especificas
{
	[RequireComponent(typeof(InteractionObjectV2))]
	public class TomarPeneIgnoraCollisiones : InteraccionObjectCallBacksPauseOnHalfTime
	{
		public Side side;

		private InteractionObjectV2 m_InteractionObjectV2;

		public bool ignorarOtherHips;

		public bool ignorarOtherLegs;

		protected override void OnStaring(InteractionSystem interactionSystem)
		{
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractionObjectV2 = GetComponent<InteractionObjectV2>();
			m_InteractionObjectV2.stared += M_InteractionObjectV2_stared;
			m_InteractionObjectV2.stoped += M_InteractionObjectV2_stoped;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_InteractionObjectV2.stared -= M_InteractionObjectV2_stared;
			m_InteractionObjectV2.stoped -= M_InteractionObjectV2_stoped;
		}

		private void M_InteractionObjectV2_stared(InteractionObjectV2Base obj, InteractionSystem arg2)
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			if (MainChar.current == null)
			{
				throw new ArgumentNullException("MainChar.current", "MainChar.current null reference.");
			}
			MaleChar maleChar = MainChar.current as MaleChar;
			if (maleChar == null)
			{
				throw new ArgumentNullException("maleCharacter", "maleCharacter null reference.");
			}
			Penis pene = maleChar.pene;
			if (pene == null)
			{
				throw new ArgumentNullException("pene", "pene null reference.");
			}
			List<Collider> currentChildColliders = pene.penisLinearChain.currentChildColliders;
			Character componentInParent = GetComponentInParent<Character>();
			if (componentInParent == null)
			{
				throw new ArgumentNullException("character", "character null reference.");
			}
			switch (side)
			{
			default:
				throw new ArgumentOutOfRangeException(side.ToString());
			case Side.L:
			case Side.R:
			{
				componentInParent.IgnorarCollosionesConMano((IReadOnlyList<Collider>)currentChildColliders, side, ignore: true);
				if (!ignorarOtherHips && !ignorarOtherLegs)
				{
					break;
				}
				MalePuppetChar malePuppetChar = maleChar as MalePuppetChar;
				if (!(malePuppetChar != null))
				{
					break;
				}
				PuppetMaster puppetMaster = malePuppetChar.puppetMaster;
				if (ignorarOtherHips)
				{
					Muscle muscle = puppetMaster.GetMuscle(puppetMaster.targetAnimator, HumanBodyBones.Hips);
					if (muscle != null)
					{
						componentInParent.IgnorarCollosionesConMano((IList<Collider>)muscle.colliders, side, ignore: true);
					}
				}
				if (ignorarOtherLegs)
				{
					Muscle muscle2 = puppetMaster.GetMuscle(puppetMaster.targetAnimator, HumanBodyBones.RightUpperLeg);
					Muscle muscle3 = puppetMaster.GetMuscle(puppetMaster.targetAnimator, HumanBodyBones.LeftUpperLeg);
					if (muscle2 != null)
					{
						componentInParent.IgnorarCollosionesConMano((IList<Collider>)muscle2.colliders, side, ignore: true);
					}
					if (muscle3 != null)
					{
						componentInParent.IgnorarCollosionesConMano((IList<Collider>)muscle3.colliders, side, ignore: true);
					}
				}
				break;
			}
			}
		}

		private void M_InteractionObjectV2_stoped(InteractionObjectV2Base obj, InteractionSystem arg2)
		{
			if (!base.isActiveAndEnabled || MainChar.current == null)
			{
				return;
			}
			MaleChar maleChar = MainChar.current as MaleChar;
			if (maleChar == null)
			{
				return;
			}
			Penis pene = maleChar.pene;
			if (pene == null)
			{
				return;
			}
			List<Collider> currentChildColliders = pene.penisLinearChain.currentChildColliders;
			Character componentInParent = GetComponentInParent<Character>();
			if (componentInParent == null)
			{
				return;
			}
			switch (side)
			{
			default:
				throw new ArgumentOutOfRangeException(side.ToString());
			case Side.L:
			case Side.R:
			{
				componentInParent.IgnorarCollosionesConMano((IReadOnlyList<Collider>)currentChildColliders, side, ignore: false);
				MalePuppetChar malePuppetChar = maleChar as MalePuppetChar;
				if (malePuppetChar != null)
				{
					PuppetMaster puppetMaster = malePuppetChar.puppetMaster;
					Muscle muscle = puppetMaster.GetMuscle(puppetMaster.targetAnimator, HumanBodyBones.Hips);
					if (muscle != null)
					{
						componentInParent.IgnorarCollosionesConMano((IList<Collider>)muscle.colliders, side, ignore: false);
					}
					Muscle muscle2 = puppetMaster.GetMuscle(puppetMaster.targetAnimator, HumanBodyBones.RightUpperLeg);
					Muscle muscle3 = puppetMaster.GetMuscle(puppetMaster.targetAnimator, HumanBodyBones.LeftUpperLeg);
					if (muscle2 != null)
					{
						componentInParent.IgnorarCollosionesConMano((IList<Collider>)muscle2.colliders, side, ignore: false);
					}
					if (muscle3 != null)
					{
						componentInParent.IgnorarCollosionesConMano((IList<Collider>)muscle3.colliders, side, ignore: false);
					}
				}
				break;
			}
			}
		}

		public override void OnPause()
		{
		}

		public override void OnResume()
		{
		}
	}
}
