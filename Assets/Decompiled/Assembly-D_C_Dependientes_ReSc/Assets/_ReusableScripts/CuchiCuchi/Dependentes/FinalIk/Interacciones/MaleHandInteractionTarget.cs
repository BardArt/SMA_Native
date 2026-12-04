using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	[RequireComponent(typeof(InteractionTarget))]
	public class MaleHandInteractionTarget : CustomMonobehaviour
	{
		private InteractionTarget m_InteractionTarget;

		[SerializeField]
		private Transform m_ProximalIndex;

		public InteractionTarget interactionTarget => m_InteractionTarget;

		public Transform proximalIndex => m_ProximalIndex;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractionTarget = GetComponent<InteractionTarget>();
			if (m_ProximalIndex == null)
			{
				throw new ArgumentNullException("m_ProximalIndex", "m_ProximalIndex null reference.");
			}
		}
	}
}
