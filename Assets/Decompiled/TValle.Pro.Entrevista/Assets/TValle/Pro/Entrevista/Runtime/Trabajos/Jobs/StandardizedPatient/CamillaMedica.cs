using System;
using Assets.Base.Behaviours.Runtime.Anims;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos.Jobs.StandardizedPatient
{
	public class CamillaMedica : CustomMonobehaviour
	{
		[SerializeField]
		private SillaGenerica m_mainSentadero;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_mainSentadero == null)
			{
				throw new ArgumentNullException("m_mainSentadero", "m_mainSentadero null reference.");
			}
		}
	}
}
