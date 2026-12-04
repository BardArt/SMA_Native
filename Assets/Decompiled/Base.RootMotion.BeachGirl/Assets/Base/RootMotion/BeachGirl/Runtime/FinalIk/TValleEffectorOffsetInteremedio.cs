using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk
{
	public abstract class TValleEffectorOffsetInteremedio : TValleEffectorOffsetBase
	{
		public float power = 3f;

		private bool m_init;

		private Queue<(IKEffector, Vector3)> effectorsPositionChanges = new Queue<(IKEffector, Vector3)>();

		public void Init(IKLayerFlag IKLayer, IKOrderFlag IKOrder, IKPassOrderFlag IKPassOrder)
		{
			if (!m_init)
			{
				m_init = true;
				iKLayer = IKLayer;
				iKOrder = IKOrder;
				iKPassOrder = IKPassOrder;
				Subscribe(3);
				Initialize();
				ManualStart();
			}
		}

		[Obsolete("", true)]
		public void Init(Tipo Ik, Tipo pasando)
		{
			if (!m_init)
			{
				m_init = true;
				updateOnPass = pasando;
				updateOnIK = Ik;
				Subscribe(3);
				Initialize();
				ManualStart();
			}
		}

		protected void SetOffset(IKEffector effector, FullBodyBipedEffector fullBodyBipedEffector, Vector3 positionOffset)
		{
			if (base.isActiveAndEnabled)
			{
				_ = effector.position;
				effector.positionOffset += positionOffset;
				_ = debugDraw;
				if (!(effector.positionWeight <= 0f) && (m_IEffectorIsLooked == null || m_IEffectorIsLooked.PuedeTrasladarse(fullBodyBipedEffector)))
				{
					Vector3 vector = Vector3.Lerp(Vector3.zero, positionOffset, effector.positionWeight.OutPow(power));
					(IKEffector, Vector3) item = (effector, vector);
					effectorsPositionChanges.Enqueue(item);
					effector.position += vector;
					_ = debugDraw;
				}
			}
		}

		protected override void IKUpdated(FullBodyBipedIK ik)
		{
			while (effectorsPositionChanges.Count > 0)
			{
				(IKEffector, Vector3) tuple = effectorsPositionChanges.Dequeue();
				tuple.Item1.position -= tuple.Item2;
			}
		}
	}
}
