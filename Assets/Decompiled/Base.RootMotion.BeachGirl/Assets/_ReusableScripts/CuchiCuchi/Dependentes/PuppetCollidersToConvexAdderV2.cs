using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	[RequireComponent(typeof(ICharacter))]
	public sealed class PuppetCollidersToConvexAdderV2 : BehaviourAdder
	{
		private List<PuppetColliderToConvexV2> m_added;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetColliderToConvexV2 m_HipsCollider;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetColliderToConvexV2 m_PiernaL;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetColliderToConvexV2 m_PiernaR;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetColliderToConvexV2 m_Spine;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetColliderToConvexV2 m_Chest;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetColliderToConvexV2 m_ArmL;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetColliderToConvexV2 m_ArmR;

		private PuppetMaster m_puppet;

		private Animator m_Animator;

		public sealed override object addedResult => m_added;

		public PuppetColliderToConvexV2 hipsCollider => m_HipsCollider;

		public PuppetColliderToConvexV2 piernaL => m_PiernaL;

		public PuppetColliderToConvexV2 piernaR => m_PiernaR;

		public PuppetColliderToConvexV2 spine => m_Spine;

		public PuppetColliderToConvexV2 chest => m_Chest;

		public PuppetColliderToConvexV2 armL => m_ArmL;

		public PuppetColliderToConvexV2 armR => m_ArmR;

		protected override AddType addType => AddType.afterStart;

		public override bool removerDespuesDeAñadir => false;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			ICharacter component = GetComponent<ICharacter>();
			m_Animator = component.GetComponentInChildren<Animator>();
			m_puppet = component.GetComponentInChildren<PuppetMaster>();
		}

		protected override void AddBehaviour()
		{
			Transform parent = m_Animator.transform.parent.CreateChild("ConvexColliders_Root");
			m_added = new List<PuppetColliderToConvexV2>();
			AddColliders(parent);
		}

		private void AddColliders(Transform parent)
		{
			AddHipsColliders(parent);
			AddPiernaColliders(ref m_PiernaL, parent, Side.L);
			AddPiernaColliders(ref m_PiernaR, parent, Side.R);
			AddGenericMuscleColliders(ref m_Spine, parent, HumanBodyBones.Spine);
			AddGenericMuscleColliders(ref m_Chest, parent, HumanBodyBones.Chest);
			AddGenericMuscleColliders(ref m_ArmL, parent, HumanBodyBones.LeftUpperArm);
			AddGenericMuscleColliders(ref m_ArmR, parent, HumanBodyBones.RightUpperArm);
		}

		private void AddGenericMuscleColliders(ref PuppetColliderToConvexV2 resultado, Transform parent, HumanBodyBones humanBone)
		{
			Muscle muscle = GetMuscle(m_Animator, m_puppet, humanBone);
			Transform transform = parent.CreateChild(muscle.name + "_ConvexCollider");
			resultado = transform.gameObject.AddComponent<PuppetColliderToConvexV2>();
			m_added.Add(resultado);
			resultado.Init(Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider, m_puppet, muscle, PuppetColliderToConvexV2.ToCopyFrom.muscle);
			resultado.transform.ExecDeepChild(delegate(Transform trans)
			{
				trans.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider;
			});
		}

		private void AddPiernaColliders(ref PuppetColliderToConvexV2 resultado, Transform parent, Side side)
		{
			Muscle muscle = side switch
			{
				Side.L => GetMuscle(m_Animator, m_puppet, HumanBodyBones.LeftUpperLeg), 
				Side.R => GetMuscle(m_Animator, m_puppet, HumanBodyBones.RightUpperLeg), 
				_ => throw new ArgumentOutOfRangeException(side.ToString()), 
			};
			Transform transform = parent.CreateChild(muscle.name + "_ConvexCollider");
			resultado = transform.gameObject.AddComponent<PuppetColliderToConvexV2>();
			m_added.Add(resultado);
			resultado.Init(Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider, m_puppet, muscle, PuppetColliderToConvexV2.ToCopyFrom.muscle);
			resultado.transform.ExecDeepChild(delegate(Transform trans)
			{
				trans.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider;
			});
		}

		private void AddHipsColliders(Transform parent)
		{
			PuppetMaster puppet = m_puppet;
			Muscle muscle = GetMuscle(m_Animator, puppet, HumanBodyBones.Hips);
			Transform transform = parent.CreateChild(muscle.name + "_ConvexCollider");
			m_HipsCollider = transform.gameObject.AddComponent<PuppetColliderToConvexV2>();
			m_added.Add(m_HipsCollider);
			m_HipsCollider.Init(Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider, puppet, muscle, PuppetColliderToConvexV2.ToCopyFrom.muscle);
			m_HipsCollider.transform.ExecDeepChild(delegate(Transform trans)
			{
				trans.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.toSkinConvexCollider;
			});
		}

		public static Muscle GetMuscle(Animator anim, PuppetMaster puppet, HumanBodyBones bone)
		{
			Transform boneTransform = anim.GetBoneTransform(bone);
			Muscle[] muscles = puppet.muscles;
			foreach (Muscle muscle in muscles)
			{
				if (muscle.target == boneTransform)
				{
					return muscle;
				}
			}
			return null;
		}
	}
}
