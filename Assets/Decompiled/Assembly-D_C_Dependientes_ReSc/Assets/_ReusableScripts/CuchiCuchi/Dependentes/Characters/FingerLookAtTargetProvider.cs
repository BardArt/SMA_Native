using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters
{
	public class FingerLookAtTargetProvider : CustomMonobehaviour, IFingerLookAtTargetProividor
	{
		private HandControllerV2 m_HandControllerV2;

		public Transform lookAtTarget
		{
			get
			{
				if (m_HandControllerV2.tipoDePose == HandTipoDePose.None)
				{
					return null;
				}
				return m_HandControllerV2.currentPoseIndex;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_HandControllerV2 = this.GetComponentEnRoot<HandControllerV2>();
			if (m_HandControllerV2 == null)
			{
				throw new ArgumentNullException("m_HandControllerV2", "m_HandControllerV2 null reference.");
			}
		}
	}
}
