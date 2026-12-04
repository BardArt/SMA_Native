using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.Globales.Mapas;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk.SexoIKs
{
	[RequireComponent(typeof(LookAtIK))]
	public class OralIKInitializador : CustomMonobehaviour, IIKInitializador
	{
		public Vector3 axisEurleOffset;

		protected LookAtIK m_LookAtIK;

		protected ICharacter m_Character;

		protected IBocaHole m_boca;

		protected Transform m_LokingBone;

		protected Transform m_head;

		private List<Transform> spineBones = new List<Transform>();

		private bool m_initiated;

		Vector3 IIKInitializador.axisEurleOffset
		{
			get
			{
				return axisEurleOffset;
			}
			set
			{
				axisEurleOffset = value;
			}
		}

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

		public Transform lokingBone => m_LokingBone;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			SetDefaultCurve();
		}

		public void SetDefaultCurve()
		{
			LookAtIK lookAtIK = ((!(m_LookAtIK == null)) ? m_LookAtIK : GetComponent<LookAtIK>());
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
			m_boca = m_Character.GetComponentInChildren<IBocaHole>();
			m_LookAtIK.SetAnimator(m_Character.bodyAnimator);
			m_Character.stared += Cha_stared;
			m_boca.stared += M_boca_stared;
		}

		private void M_boca_stared(object sender)
		{
			if (m_Character.isStared)
			{
				SetChain();
			}
		}

		protected void Cha_stared(object obj)
		{
			if (m_boca.isStared)
			{
				SetChain();
			}
		}

		private void SetChain()
		{
			if (!m_initiated)
			{
				Animator componentInChildren = m_Character.GetComponentInChildren<Animator>();
				m_head = componentInChildren.GetBoneTransform(HumanBodyBones.Head);
				MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
				m_LokingBone = m_boca.entrada;
				TryAddBonesToSpine(instance.NeckTwist01, componentInChildren);
				TryAddBonesToSpine(instance.NeckTwist02, componentInChildren);
				if (!m_LookAtIK.solver.SetChain(spineBones.ToArray(), m_head, null, m_LokingBone))
				{
					throw new InvalidOperationException();
				}
				FixAxis(TipoDeSexIK.facial);
				m_initiated = true;
			}
		}

		public void FixAxis(TipoDeSexIK tipo)
		{
			if (tipo != TipoDeSexIK.facial)
			{
				throw new NotSupportedException();
			}
			Vector3 normalized = (m_LokingBone.position - m_head.position).normalized;
			m_LookAtIK.solver.head.axis = Quaternion.Inverse(m_LookAtIK.solver.head.transform.rotation) * Quaternion.Euler(axisEurleOffset) * normalized;
			for (int i = 0; i < m_LookAtIK.solver.spine.Length; i++)
			{
				IKSolverLookAt.LookAtBone obj = m_LookAtIK.solver.spine[i];
				obj.axis = Quaternion.Inverse(obj.transform.rotation) * Quaternion.Euler(axisEurleOffset) * normalized;
			}
		}

		private void TryAddBonesToSpine(string boneName, Animator Animator)
		{
			if (!string.IsNullOrEmpty(boneName))
			{
				Transform boneTransform = Animator.GetBoneTransform(boneName);
				if (!boneTransform)
				{
					throw new KeyNotFoundException(boneName);
				}
				spineBones.Add(boneTransform);
			}
		}
	}
}
