using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands;
using Assets._ReusableScripts.UI.Interacciones.Donas;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Modelaje.DialogueSystem
{
	public class HandjobActionIsGrayOut : CustomMonobehaviour, ICheckerIsGreyOut
	{
		private HandJobController m_HandJobController;

		[SerializeField]
		private bool m_isGreyOutWhenThereIsNoOrder;

		public bool isGreyOut
		{
			get
			{
				if (m_HandJobController == null)
				{
					return true;
				}
				if (m_HandJobController.currentStado.FirstOrDefaultEjecutandose() == null)
				{
					return m_isGreyOutWhenThereIsNoOrder;
				}
				return !m_isGreyOutWhenThereIsNoOrder;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_HandJobController = this.GetComponentEnRoot<HandJobController>();
			if (m_HandJobController == null)
			{
				throw new ArgumentNullException("m_HandJobController", "m_HandJobController null reference.");
			}
		}
	}
}
