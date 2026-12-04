using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	[RequireComponent(typeof(LookAtIK))]
	public class LookAtInitializador : CustomMonobehaviour
	{
		protected ICharacter m_Character;

		protected LookAtIK m_LookAtIK;

		protected Animator m_Animator;

		protected Transform m_head;

		protected Transform m_chest;

		protected Transform m_spine;

		protected Transform m_hips;

		public bool usarBonesDeCuello = true;

		public bool usarBonesDeSpine = true;

		public bool usarBonesDeOjos;

		private List<Transform> spineBones = new List<Transform>();

		public LookAtIK lookAtIK
		{
			get
			{
				if (m_LookAtIK == null)
				{
					m_LookAtIK = GetComponent<LookAtIK>();
					return m_LookAtIK;
				}
				return m_LookAtIK;
			}
		}

		public Transform head => m_head;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			SetDefaultCurve();
		}

		public void SetDefaultCurve()
		{
			LookAtIK lookAtIK = null;
			lookAtIK = ((!(m_LookAtIK == null)) ? m_LookAtIK : GetComponent<LookAtIK>());
			Keyframe[] array = new Keyframe[2]
			{
				new Keyframe(0f, 0.2f),
				new Keyframe(1f, 1f)
			};
			array[1].inTangent = 1f;
			lookAtIK.solver.spineWeightCurve = new AnimationCurve(array);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LookAtIK = GetComponent<LookAtIK>();
			m_LookAtIK.solver.IKPositionWeight = 0f;
			m_Character = GetComponentInParent<ICharacter>();
			m_LookAtIK.SetAnimator(m_Character.bodyAnimator);
			m_Character.stared += Cha_stared;
			m_Animator = m_Character.GetComponentInChildren<Animator>();
			m_hips = m_Animator.GetBoneTransform(HumanBodyBones.Hips);
			m_head = m_Animator.GetBoneTransform(HumanBodyBones.Head);
			m_spine = m_Animator.GetBoneTransform(HumanBodyBones.Spine);
			m_chest = m_Animator.GetBoneTransform(HumanBodyBones.Chest);
		}

		protected void Cha_stared(object obj)
		{
			if (usarBonesDeSpine)
			{
				TryAddBonesToSpine(Singleton<MapasDeHuesos>.instance.mapas.spineMap.columna.bone1);
				TryAddBonesToSpine(Singleton<MapasDeHuesos>.instance.mapas.spineMap.columna.bone2);
				TryAddBonesToSpine(Singleton<MapasDeHuesos>.instance.mapas.spineMap.columna.bone3);
			}
			if (usarBonesDeCuello)
			{
				TryAddBonesToSpine(Singleton<MapasDeHuesos>.instance.mapas.spineMap.cuello.bone1);
				TryAddBonesToSpine(Singleton<MapasDeHuesos>.instance.mapas.spineMap.cuello.bone2);
				TryAddBonesToSpine(Singleton<MapasDeHuesos>.instance.mapas.spineMap.cuello.bone3);
			}
			Transform boneTransform = m_Animator.GetBoneTransform(HumanBodyBones.RightEye);
			Transform boneTransform2 = m_Animator.GetBoneTransform(HumanBodyBones.LeftEye);
			if (!m_LookAtIK.solver.SetChain(spineBones.ToArray(), m_head, (!usarBonesDeOjos) ? null : new Transform[2] { boneTransform, boneTransform2 }, m_Animator.transform))
			{
				throw new InvalidOperationException();
			}
		}

		private void AddBonesToSpine(IList<string> boneNames)
		{
			foreach (string boneName in boneNames)
			{
				TryAddBonesToSpine(boneName);
			}
		}

		private void TryAddBonesToSpine(string boneName)
		{
			if (!string.IsNullOrEmpty(boneName))
			{
				Transform boneTransform = m_Animator.GetBoneTransform(boneName);
				if (!boneTransform)
				{
					throw new KeyNotFoundException(boneName);
				}
				spineBones.Add(boneTransform);
			}
		}
	}
}
