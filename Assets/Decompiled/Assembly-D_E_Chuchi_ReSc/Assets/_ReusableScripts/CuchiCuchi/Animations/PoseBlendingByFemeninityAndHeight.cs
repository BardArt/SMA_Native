using System;
using Assets.Base.Behaviours.Runtime.Bones;
using InterfaceFields;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Animations
{
	public class PoseBlendingByFemeninityAndHeight : CustomMonobehaviour, IBlender
	{
		[ConstraintType(typeof(IPoseBlendingSource), true)]
		[SerializeField]
		private UnityEngine.Object m_normalVsSexy;

		[ConstraintType(typeof(IPoseBlendingSource), true)]
		[SerializeField]
		private UnityEngine.Object m_sexyEstatura;

		[ConstraintType(typeof(IPoseBlendingSource), true)]
		[SerializeField]
		private UnityEngine.Object m_normalEstatura;

		private IPoseBlendingSource normalVsSexy
		{
			get
			{
				return m_normalVsSexy as IPoseBlendingSource;
			}
			set
			{
				m_normalVsSexy = value as UnityEngine.Object;
			}
		}

		private IPoseBlendingSource sexyEstatura
		{
			get
			{
				return m_sexyEstatura as IPoseBlendingSource;
			}
			set
			{
				m_sexyEstatura = value as UnityEngine.Object;
			}
		}

		private IPoseBlendingSource normalEstatura
		{
			get
			{
				return m_normalEstatura as IPoseBlendingSource;
			}
			set
			{
				m_normalEstatura = value as UnityEngine.Object;
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (normalVsSexy == null)
			{
				throw new ArgumentNullException("normalVsSexy", "normalVsSexy null reference.");
			}
			if (sexyEstatura == null)
			{
				throw new ArgumentNullException("sexyEstatura", "sexyEstatura null reference.");
			}
			if (normalEstatura == null)
			{
				throw new ArgumentNullException("normalEstatura", "normalEstatura null reference.");
			}
		}

		public void Blend(ICharacter poseTo, IPoseTarget target, Transform GoTo = null)
		{
			if (GoTo != null)
			{
				base.transform.SetPositionAndRotation(GoTo.position, GoTo.rotation);
			}
			float t = poseTo.CalculeFemeninityFrom();
			float t2 = MathfExtension.InverseLerpConMedio(0.7777f, 1f, 1.2f, poseTo.escala);
			sexyEstatura.t = t2;
			normalEstatura.t = t2;
			normalVsSexy.t = t;
			normalVsSexy.GenerateBlending();
			target.LoadPose(normalVsSexy.rootPosition, normalVsSexy.rootRotation, normalVsSexy.hipsLocalPosition, normalVsSexy.feetLocalOffset, normalVsSexy.bonesRotations);
		}
	}
}
