using System;
using Assets.TValle.BeachGirl.Runtime.Males;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	[RequireComponent(typeof(Character))]
	public sealed class PuppetFingerPenisAdder : CharacterFingerPenisAdder
	{
		public BufferDeFuerzasConfig bufferDeFuerzasConfig = new BufferDeFuerzasConfig
		{
			inverse = true,
			modificador = 0.1f,
			time = 0.333f
		};

		private PuppetMaster m_PuppetMaster;

		private Muscle hand;

		private Muscle forearm;

		private Muscle arm;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (base.enabled)
			{
				m_PuppetMaster = m_Character.GetComponentInChildren<PuppetMaster>();
				if (m_PuppetMaster == null)
				{
					throw new ArgumentNullException("m_PuppetMaster", "m_PuppetMaster null reference.");
				}
			}
		}

		protected override void BeforeStartPenis()
		{
			base.BeforeStartPenis();
			hand = m_PuppetMaster.GetMuscle(m_Character.bodyAnimator, HumanBodyBones.RightHand);
			forearm = m_PuppetMaster.GetMuscle(m_Character.bodyAnimator, HumanBodyBones.RightLowerArm);
			arm = m_PuppetMaster.GetMuscle(m_Character.bodyAnimator, HumanBodyBones.RightUpperArm);
			Collider[] colliders = hand.colliders;
			m_PenisLinearChain.collidersParaIgnorar.AddRange(colliders);
			m_PenisLinearChain.collidersParaIgnorar.AddRange(forearm.colliders);
			m_PenisLinearChain.collidersParaIgnorar.AddRange(arm.colliders);
			m_PenisLinearChain.rootPointEsKinematico = false;
			m_PenisLinearChain.correctChainScaleOnScaleChange = false;
			m_Penis.GetComponentNotNull<FingerLookAtTargetProvider>();
		}

		protected override void AfterStaredPenis()
		{
			base.AfterStaredPenis();
			FingerPhyscisController componentNotNull = m_holderForPhyscis.GetComponentNotNull<FingerPhyscisController>();
			componentNotNull.side = Side.R;
			componentNotNull.handMuscle = hand;
			componentNotNull.forearmMuscle = forearm;
			componentNotNull.armMuscle = arm;
			componentNotNull.bufferDeFuerzasConfig = bufferDeFuerzasConfig;
			componentNotNull.baseTransform = m_baseDelDedoParaPhyscis;
			componentNotNull.rootTransform = m_RootDelDedoParaPhyscis;
			componentNotNull.rootToHandFollower = m_RootToHandFollower;
			componentNotNull.armatureRotationOffset = m_rotationOffset;
			componentNotNull.animator = m_holderForPhyscis.parent.GetComponent<Animator>();
			componentNotNull.SetManualStart();
			componentNotNull.ManualStart();
			componentNotNull.enabled = false;
			componentNotNull.enabled = true;
			componentNotNull.enabled = false;
		}

		public override Func<float> PelvisMassGetter()
		{
			Muscle hand = m_PuppetMaster.GetMuscle(m_Character.bodyAnimator, HumanBodyBones.RightHand);
			return () => hand.rigidbody.mass;
		}

		protected override bool Waiting()
		{
			m_PuppetMaster.ForceInitiate();
			return !m_PuppetMaster.initiated;
		}
	}
}
