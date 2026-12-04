using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Especificas
{
	[RequireComponent(typeof(InteractionObjectV2))]
	[RequireComponent(typeof(AddProbToInteractionSimple))]
	public class ApuntarProbAUretra : CustomUpdatedMonobehaviourBase
	{
		public Transform prob;

		public Transform uretra;

		private AddProbToInteractionSimple m_probAdder;

		private InteractionObjectV2 m_InteractionObjectV2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (prob == null)
			{
				throw new ArgumentNullException("prob", "prob null reference.");
			}
			m_InteractionObjectV2 = GetComponent<InteractionObjectV2>();
			m_probAdder = GetComponent<AddProbToInteractionSimple>();
			m_probAdder.comenzada += M_probAdder_comenzada;
			m_probAdder.terminada += M_probAdder_terminada;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_probAdder.comenzada -= M_probAdder_comenzada;
			m_probAdder.terminada -= M_probAdder_terminada;
		}

		private void M_probAdder_comenzada(InteraccionObjectComienzaTerminaCallBacks obj)
		{
			m_probAdder.follower.followed += Follower_followed;
		}

		private void M_probAdder_terminada(InteraccionObjectComienzaTerminaCallBacks obj)
		{
			if ((bool)m_probAdder.follower)
			{
				m_probAdder.follower.followed -= Follower_followed;
			}
		}

		private void Follower_followed(MatrixFollowerBase obj)
		{
			if (!(prob == null) && !(uretra == null))
			{
				prob.LookAt(uretra);
			}
		}
	}
}
