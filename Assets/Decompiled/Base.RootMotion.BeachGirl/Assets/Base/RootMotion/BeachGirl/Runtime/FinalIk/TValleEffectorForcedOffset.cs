using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk
{
	public abstract class TValleEffectorForcedOffset : TValleEffectorOffsetBase
	{
		public float bodyOverridenWeight;

		public float leftShoulderOverridenWeight;

		public float rightShoulderOverridenWeight;

		public float leftThighOverridenWeight;

		public float rightThighOverridenWeight;

		public float leftHandOverridenWeight;

		public float rightHandOverridenWeight;

		public float leftFootOverridenWeight;

		public float rightFootOverridenWeight;

		private bool m_init;

		private Dictionary<FullBodyBipedIK, TValleEffectorForcer> m_forcerDeIK = new Dictionary<FullBodyBipedIK, TValleEffectorForcer>();

		public void Init(IKLayerFlag IKLayer, IKOrderFlag IKOrder, IKPassOrderFlag IKPassOrder)
		{
			if (!m_init)
			{
				m_init = true;
				iKLayer = IKLayer;
				iKOrder = IKOrder;
				iKPassOrder = IKPassOrder;
				Subscribe(1);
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
				Subscribe(1);
				Initialize();
				ManualStart();
			}
		}

		protected TValleEffectorForcer ObtenerForcer(FullBodyBipedIK ik)
		{
			if (!m_forcerDeIK.TryGetValue(ik, out var value))
			{
				value = ik.GetComponentNotNull<TValleEffectorForcer>();
				m_forcerDeIK.Add(ik, value);
			}
			return value;
		}

		protected void SetOffset(TValleEffectorForcer forcer, ref Vector3 forcingPositionOffset, ref float forcingPositionOffsetWeigth, IKEffector effector, FullBodyBipedEffector fullBodyBipedEffector, Vector3 positionOffset, float positionOffsetWeigth)
		{
			if (base.isActiveAndEnabled && (m_IEffectorIsLooked == null || m_IEffectorIsLooked.PuedeTrasladarse(fullBodyBipedEffector)))
			{
				_ = debugDraw;
				forcingPositionOffset += positionOffset;
				forcingPositionOffsetWeigth = Mathf.Max(forcingPositionOffsetWeigth, positionOffsetWeigth * weight);
			}
		}
	}
}
