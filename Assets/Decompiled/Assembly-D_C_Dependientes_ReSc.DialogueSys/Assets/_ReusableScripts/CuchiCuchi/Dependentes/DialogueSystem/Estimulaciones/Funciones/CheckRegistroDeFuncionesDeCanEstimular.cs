using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Estimulaciones.Funciones
{
	public class CheckRegistroDeFuncionesDeCanEstimular : CheckRegistroDeFunciones<RegistroDeFuncionesDeCanEstimular>
	{
		[ConversationPopup(false)]
		[SerializeField]
		private string m_conversationDeMultipleCanI;

		protected override void OnAdded(RegistroDeFuncionesDeCanEstimular registroDeFunciones)
		{
			base.OnAdded(registroDeFunciones);
			registroDeFunciones.conversationDeMultipleCanI = m_conversationDeMultipleCanI;
		}
	}
}
