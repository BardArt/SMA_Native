using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Males;
using Assets.TValle.BeachGirl.Runtime.Constraints.Penes;
using Assets.TValle.BeachGirl.Runtime.Semens;
using Assets._ReusableScripts.CuchiCuchi.Particulas;
using Assets._ReusableScripts.CuchiCuchi.Skins.Semen;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	[RequireComponent(typeof(Character))]
	public sealed class PuppetPenisAdder : CharacterPenisAdder
	{
		private PuppetMaster m_PuppetMaster;

		private SemenParaPene m_Semen;

		private EmisorDeSemenChain m_SemenEmisor;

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
				m_Semen = this.GetComponentEnRoot<SemenParaPene>();
				if (m_Semen == null)
				{
					m_Semen = base.transform.CreateChild("SemenParaPene").GetComponentNotNull<SemenParaPene>();
				}
			}
		}

		protected override void BeforeStartPenis()
		{
			base.BeforeStartPenis();
			PeneMaleConstraintsAdder componentEnRoot = this.GetComponentEnRoot<PeneMaleConstraintsAdder>();
			if (componentEnRoot != null && !componentEnRoot.areConstraintsAdded)
			{
				Debug.LogError("El constraint de pene root, debe estar ya añadido antes de añadir el pene");
			}
			Collider[] colliders = m_PuppetMaster.GetMuscle(m_Character.bodyAnimator, HumanBodyBones.Hips).colliders;
			Muscle muscle = m_PuppetMaster.GetMuscle(m_Character.bodyAnimator, HumanBodyBones.LeftUpperLeg);
			Muscle muscle2 = m_PuppetMaster.GetMuscle(m_Character.bodyAnimator, HumanBodyBones.RightUpperLeg);
			m_PenisLinearChain.collidersParaIgnorar.AddRange(colliders);
			m_PenisLinearChain.collidersParaIgnorar.AddRange(muscle.colliders);
			m_PenisLinearChain.collidersParaIgnorar.AddRange(muscle2.colliders);
		}

		protected override void AfterStaredPenis()
		{
			base.AfterStaredPenis();
			m_SemenEmisor = UnityEngine.Object.Instantiate(Singleton<ColleccionDeParticulas>.instance.emisorParaPenePrefab, m_Penis.tipPhysics.position, m_Penis.tipPhysics.rotation * Quaternion.AngleAxis(180f, Vector3.up), m_Penis.tipPhysics);
			if (m_SemenEmisor == null)
			{
				throw new ArgumentNullException("m_SemenEmisor", "m_SemenEmisor null reference.");
			}
			m_SemenEmisor.GetComponentNotNull<EmisorDeSemenChainSetContraSkinComponents>();
			m_Semen.Init(m_Penis, m_SemenEmisor);
		}

		public override Func<float> PelvisMassGetter()
		{
			Muscle pelvis = m_PuppetMaster.GetMuscle(m_Character.bodyAnimator, HumanBodyBones.Hips);
			return () => pelvis.rigidbody.mass;
		}

		protected override bool Waiting()
		{
			m_PuppetMaster.ForceInitiate();
			return !m_PuppetMaster.initiated;
		}
	}
}
