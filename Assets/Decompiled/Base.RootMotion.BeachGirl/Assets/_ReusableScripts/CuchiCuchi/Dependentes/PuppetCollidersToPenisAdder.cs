using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	[RequireComponent(typeof(ICharacter))]
	public sealed class PuppetCollidersToPenisAdder : BehaviourAdder
	{
		private List<PuppetColliderToPene> m_added;

		[SerializeField]
		private float widhtMod = 0.85f;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetColliderToPene m_HipsCollider;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetColliderToPene m_PiernaL;

		[SerializeField]
		[ReadOnlyUI]
		private PuppetColliderToPene m_PiernaR;

		private PuppetMaster m_puppet;

		private Animator m_Animator;

		public sealed override object addedResult => m_added;

		public PuppetColliderToPene hipsCollider => m_HipsCollider;

		public PuppetColliderToPene piernaL => m_PiernaL;

		public PuppetColliderToPene piernaR => m_PiernaR;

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
			Transform parent = m_Animator.transform.parent.CreateChild("ToPenisColliders_Root");
			m_added = new List<PuppetColliderToPene>();
			AddColliders(parent);
		}

		private void AddColliders(Transform parent)
		{
			AddHipsColliders(parent);
			AddPiernaColliders(ref m_PiernaL, parent, Side.L);
			AddPiernaColliders(ref m_PiernaR, parent, Side.R);
		}

		private void AddPiernaColliders(ref PuppetColliderToPene resultado, Transform parent, Side side)
		{
			Muscle muscle = side switch
			{
				Side.L => GetMuscle(m_Animator, m_puppet, HumanBodyBones.LeftUpperLeg), 
				Side.R => GetMuscle(m_Animator, m_puppet, HumanBodyBones.RightUpperLeg), 
				_ => throw new ArgumentOutOfRangeException(side.ToString()), 
			};
			Transform transform = parent.CreateChild(muscle.name + "_ToPenisCollider");
			resultado = transform.gameObject.AddComponent<PuppetColliderToPene>();
			m_added.Add(resultado);
			resultado.Init(Singleton<ConfiguracionGeneral>.instance.layers.skinsHairRenders, m_puppet, muscle, PuppetColliderToPene.ToCopyFrom.muscle, widhtMod);
			resultado.transform.ExecDeepChild(delegate(Transform trans)
			{
				trans.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.skinsHairRenders;
			});
		}

		private void AddHipsColliders(Transform parent)
		{
			PuppetMaster puppet = m_puppet;
			Muscle muscle = GetMuscle(m_Animator, puppet, HumanBodyBones.Hips);
			Transform transform = parent.CreateChild(muscle.name + "_ToPenisCollider");
			m_HipsCollider = transform.gameObject.AddComponent<PuppetColliderToPene>();
			m_added.Add(m_HipsCollider);
			m_HipsCollider.Init(Singleton<ConfiguracionGeneral>.instance.layers.skinsHairRenders, puppet, muscle, PuppetColliderToPene.ToCopyFrom.muscle, widhtMod);
			m_HipsCollider.transform.ExecDeepChild(delegate(Transform trans)
			{
				trans.gameObject.layer = Singleton<ConfiguracionGeneral>.instance.layers.skinsHairRenders;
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
