using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk
{
	public abstract class TValleEffectorOffsetSimple : TValleEffectorOffsetBase
	{
		private bool m_init;

		public void Init(IKLayerFlag IKLayer, IKOrderFlag IKOrder, IKPassOrderFlag IKPassOrder)
		{
			if (!m_init)
			{
				m_init = true;
				iKLayer = IKLayer;
				iKOrder = IKOrder;
				iKPassOrder = IKPassOrder;
				Subscribe(2);
				Initialize();
				ManualStart();
			}
		}

		[Obsolete("", true)]
		public void Init(Tipo Ik, Tipo pass)
		{
			if (!m_init)
			{
				m_init = true;
				updateOnPass = pass;
				updateOnIK = Ik;
				Subscribe(2);
				Initialize();
				ManualStart();
			}
		}

		protected void SetOffset(IKEffector effector, FullBodyBipedEffector fullBodyBipedEffector, Vector3 positionOffset)
		{
			if (base.isActiveAndEnabled && (m_IEffectorIsLooked == null || m_IEffectorIsLooked.PuedeTrasladarse(fullBodyBipedEffector)))
			{
				effector.positionOffset += positionOffset;
				_ = debugDraw;
			}
		}
	}
}
